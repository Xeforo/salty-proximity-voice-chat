using System;
using UnityEngine;

namespace SaltyProximityVoiceChat
{
    // One producer on the game thread, one consumer on Unity's mixer thread.
    public sealed class Playback : MonoBehaviour
    {
        // 80 ms maximum prebuffer, 20 ms adaptive headroom and up to
        // four 40 ms isolation blocks delivered by one game update.
        const int Burst = 160 * 24, Capacity = 100 * 24 + Burst;
        readonly short[] samples = new short[Capacity];
        int head, count, startup, waited;
        int target, fade, fadeLength;
        RoomSound sound;
        StereoVoice stereo;
        float side, rear;
        int outputChannels, rendered;
        double powerL, powerR, powerWet;
        bool primed;
        double step, phase;
        bool playing;
        internal volatile float Gain = 1;
        float currentGain, gainStep, goal = -1;
        int ramp, rampLength, outputPeak;
        bool measure, isShout;
        long firstPush, drainedAt, lastMix, maxInterval, maxCost, maxStart;
        int high, discarded, restarts, drains, starts, callbacks, frames, peak;

        internal void Configure(int outputRate, int delayMs, bool diagnostics = false, bool shout = false)
        {
            measure = diagnostics;
            isShout = shout;
            step = 24000.0 / outputRate;
            startup = delayMs * 24;
            target = startup;
            fadeLength = Math.Max(1, outputRate / 500);
            rampLength = Math.Max(1, outputRate / 40);
            sound = new RoomSound(outputRate, shout);
            stereo = new StereoVoice(outputRate);
        }

        internal void Environment(float cutoff, float room, float pan, float behind)
        {
            lock (samples) { side = pan; rear = Math.Max(0, behind); }
            sound.Set(cutoff, room);
        }

        int Rms(double sum) => rendered == 0 ? 0 : (int)(32768 * Math.Sqrt(sum / rendered));

        internal void Push(short[] frame, bool reset)
        {
            lock (samples)
            {
                if (reset) { playing = false; count = 0; phase = 0; drainedAt = 0; target = startup; }
                if (count == 0)
                {
                    waited = 0;
                    if (measure) firstPush = Diagnostics.Tick;
                }
                // Allow a capture batch without raising the startup delay.
                // Trim stale audio after a longer game or network stall.
                if (count + frame.Length > Math.Min(Capacity, target + Burst))
                {
                    // Dropping straight to the startup threshold used to trigger repeated
                    // starvation when microphone frames arrived in 40–60 ms bursts.
                    int keep = target + 720;
                    discarded += count - keep;
                    head = (head + count - keep) % Capacity;
                    count = keep;
                    fade = fadeLength;
                }
                foreach (short value in frame)
                    samples[(head + count++) % Capacity] = value;
                high = Math.Max(high, count);
            }
        }

        internal void Report(Diagnostics log, int peer)
        {
            if (!measure) return;
            lock (samples)
            {
                log.Log("buffer", peer, count, high, discarded, drains, restarts, starts);
                log.Log("mix", peer, callbacks, frames, peak, maxInterval, maxCost, maxStart);
                log.Log("playout", peer, startup / 24, target / 24, outputPeak, (int)(Gain * 10000), isShout ? 1 : 0);
                log.Log("stereo", peer, outputChannels, (int)(side * 1000), (int)(rear * 1000),
                    Rms(powerL), Rms(powerR), Rms(powerWet), isShout ? "shout" : peer == 0 ? "preview" : "local");
                rendered = 0;
                powerL = powerR = powerWet = 0;
                outputPeak = 0;
                high = count;
                discarded = drains = restarts = starts = callbacks = frames = peak = 0;
                maxInterval = maxCost = maxStart = 0;
            }
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            long begin = measure ? Diagnostics.Tick : 0;
            float gain = Gain;
            if (gain != goal)
            {
                if (!primed) currentGain = gain;
                goal = gain;
                ramp = rampLength;
                gainStep = (goal - currentGain) / ramp;
            }
            int i = 0;
            lock (samples)
            {
                stereo.Aim(side, rear, !primed);
                if (measure)
                {
                    outputChannels = channels;
                    callbacks++;
                    if (lastMix != 0) maxInterval = Math.Max(maxInterval, Diagnostics.Us(begin - lastMix));
                    lastMix = begin;
                }
                // A short final burst can be smaller than the prebuffer. Play
                // it once the normal wait has elapsed even if no more arrives.
                if (!playing && count > 0 && (count >= target || waited * step >= target))
                {
                    playing = true;
                    primed = true;
                    fade = fadeLength;
                    if (measure)
                    {
                        starts++;
                        if (drainedAt != 0 && Diagnostics.Since(drainedAt) < 250000) restarts++;
                        maxStart = Math.Max(maxStart, Diagnostics.Since(firstPush));
                    }
                }
                if (!playing && count > 0) waited += data.Length / channels;
                while (playing && i < data.Length)
                {
                    int a = samples[head], b = count > 1 ? samples[(head + 1) % Capacity] : a;
                    if (measure) peak = Math.Max(peak, Math.Abs(a));
                    float value = (float)((a + (b - a) * phase) / 32768.0);
                    if (fade > 0) value *= 1f - (float)fade-- / fadeLength;
                    if (count < 48) value *= count / 48f;
                    data[i] = value;
                    i += channels;
                    phase += step;
                    int advance = Math.Min((int)phase, count);
                    phase -= advance;
                    head = (head + advance) % Capacity;
                    count -= advance;
                    if (count == 0)
                    {
                        playing = false; phase = 0;
                        // Only a mid-callback starvation earns extra headroom, capped at
                        // 20 ms over the selected delay. A new utterance resets it.
                        if (i < data.Length) target = Math.Min(startup + 480, target + 240);
                        if (measure) { drains++; drainedAt = Diagnostics.Tick; }
                    }
                }
                if (measure) frames += i / channels;
            }
            if (!primed) { Array.Clear(data, 0, data.Length); return; }

            // The ring is unlocked while applying effects. Render the tail even
            // when the decoded input ended part way through this block.
            double l = 0, r = 0, wet = 0;
            float highest = 0;
            for (int j = 0; j < data.Length; j += channels)
            {
                if (ramp > 0) currentGain = --ramp == 0 ? goal : currentGain + gainStep;
                float dry = sound.Process(j < i ? data[j] : 0, out float echoL, out float echoR);
                stereo.Pan(dry, out float left, out float right);
                if (channels == 1)
                    left = right = Acoustics.Limit((dry + .5f * (echoL + echoR)) * currentGain);
                else
                {
                    left = (left + echoL) * currentGain;
                    right = (right + echoR) * currentGain;
                    // A shared limiter preserves lateral balance at high listening volumes.
                    float peakChannel = Math.Max(Math.Abs(left), Math.Abs(right));
                    if (peakChannel > .82f)
                    {
                        float scale = Acoustics.Limit(peakChannel) / peakChannel;
                        left *= scale; right *= scale;
                    }
                    data[j + 1] = right;
                    for (int c = 2; c < channels; c++) data[j + c] = 0;
                }
                data[j] = left;
                if (measure)
                {
                    highest = Math.Max(highest, Math.Max(Math.Abs(left), Math.Abs(right)));
                    l += left * left;
                    r += right * right;
                    wet += .5f * (echoL * echoL + echoR * echoR) * currentGain * currentGain;
                }
            }
            if (measure) lock (samples)
            {
                outputPeak = Math.Max(outputPeak, (int)(highest * 32768));
                powerL += l; powerR += r; powerWet += wet;
                rendered += data.Length / channels;
                maxCost = Math.Max(maxCost, Diagnostics.Since(begin));
            }
        }
    }
}
