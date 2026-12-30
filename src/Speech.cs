using System;

namespace SaltyProximityVoiceChat
{
    internal enum Mode { Hold, Toggle, Voice, Open }

    internal interface INoiseFilter : IDisposable
    {
        void Reset();
        void Process(float[] input, int percent);
    }

    // Work on the 10 ms block already captured for Opus, before quantization.
    // Both calibration and the voice gate see the filtered signal before auto gain.
    internal sealed class MicLeveler
    {
        float current;
        readonly NoiseSuppressor suppressor = new NoiseSuppressor();
        internal INoiseFilter Neural;
        internal float InputRms { get; private set; }
        internal float FilteredRms { get; private set; }
        internal float OutputRms { get; private set; }
        internal int Peak { get; private set; }
        internal int Over { get; private set; }
        internal float Multiplier => current;
        internal void Reset()
        {
            current = 0;
            suppressor.Reset();
            Neural?.Reset();
        }

        internal void Process(float[] input, short[] pcm, float gain, bool automatic, int suppression = 0)
        {
            Filter(input, suppression);
            Level(input, pcm, gain, automatic);
        }

        internal void Filter(float[] input, int suppression)
        {
            Downmix(input, Neural == null || suppression <= 0);
            Suppress(input, suppression);
        }

        // Enrollment and speaker recognition need the same unmasked spectrum.
        // With isolation active, suppress noise only on the separated audio.
        internal void Downmix(float[] input, bool writeMono = true)
        {
            int stride = input.Length / 240;
            double energy = 0;
            for (int i = 0, k = 0; i < 240; i++)
            {
                float sum = 0;
                for (int c = 0; c < stride; c++) sum += input[k++];
                float sample = sum / stride;
                if (writeMono) input[i] = sample;
                energy += sample * sample;
            }
            InputRms = (float)Math.Sqrt(energy / 240);
        }

        internal void Suppress(float[] input, int suppression)
        {
            if (Neural != null && suppression > 0) Neural.Process(input, suppression);
            else
            {
                Neural?.Reset();
                suppressor.Process(input, suppression);
            }
        }

        internal void Level(float[] input, short[] pcm, float gain, bool automatic)
        {
            float peak = 0;
            double energy = 0;
            for (int i = 0; i < pcm.Length; i++)
            {
                energy += input[i] * input[i];
                peak = Math.Max(peak, Math.Abs(input[i]));
            }
            FilteredRms = (float)Math.Sqrt(energy / pcm.Length);
            float target = gain;
            if (automatic)
            {
                // Avoid lifting a quiet open mic to speech level. Fade the boost
                // in between -52 and -42 dBFS, capped at 8x extra and 12x total.
                float activity = Math.Min(1, Math.Max(0, (FilteredRms - .0025f) / .005f));
                float ceiling = Math.Min(12, gain * 8);
                float desired = Math.Min(ceiling, .15f / Math.Max(.0001f, FilteredRms));
                target += activity * (desired - gain);
                float safe = .88f / Math.Max(.0001f, peak);
                if (current > 0)
                {
                    float speed = target < current ? .45f : current < gain ? .09f : .16f;
                    target = current + (target - current) * speed;
                }
                target = Math.Min(target, safe);
            }
            if (!automatic || current == 0) current = target;
            // Reach peak protection before the first large sample. Ramp normal
            // changes over the entire block so gain steps don't click.
            int ramp = pcm.Length;
            if (target < current && current * peak > .88f)
                for (int i = 0; i < pcm.Length; i++)
                    if (Math.Abs(input[i]) * current > .88f) { ramp = i + 1; break; }
            float step = (target - current) / ramp;
            Peak = Over = 0;
            energy = 0;
            for (int i = 0; i < pcm.Length; i++)
            {
                current = i + 1 >= ramp ? target : current + step;
                float sample = input[i] * current;
                if (Math.Abs(sample) >= 1) Over++;
                pcm[i] = (short)(Acoustics.Limit(sample) * 32767);
                int value = Math.Abs((int)pcm[i]);
                energy += value * value;
                Peak = Math.Max(Peak, value);
            }
            OutputRms = (float)Math.Sqrt(energy / pcm.Length);
        }
    }

    // Called once per 10 ms frame, including when several frames arrive in one Update.
    internal sealed class Speech
    {
        int remaining;
        internal float Level { get; private set; } = -80;
        internal bool Open { get; private set; }
        internal void Reset() { remaining = 0; Level = -80; Open = false; }
        internal bool Evaluate(double rms, bool gated, float threshold, int tailMs)
        {
            float db = (float)(20 * Math.Log10(Math.Max(.0001, rms)));
            Level = Math.Max(db, Level - 2f);
            if (!gated) return Open = true;
            if (db >= threshold - (Open ? 3 : 0))
            {
                remaining = tailMs / 10;
                return Open = true;
            }
            if (remaining <= 0) return Open = false;
            remaining--;
            return Open = true;
        }

        internal static bool WantsMic(Mode mode, bool pressed, bool switched, bool allowed, bool muted, int listeners)
            => allowed && !muted && listeners > 0 && (mode == Mode.Hold ? pressed : mode == Mode.Toggle ? switched : mode == Mode.Voice || mode == Mode.Open);
    }

    // Measure a short room-noise sample locally. A single loud click should not raise the threshold.
    internal sealed class Calibration
    {
        readonly int[] histogram = new int[81];
        int measured;
        int frames;
        internal int Remaining => 250 - frames;
        internal void Add(double rms, bool filtered = false)
        {
            if (Remaining <= 0) return;
            // Count down as usual, but let the adaptive filter learn the room
            // before measuring its residual noise. Keep 1.5 s of observations.
            frames++;
            if (filtered && frames <= 100) return;
            int db = (int)Math.Round(20 * Math.Log10(Math.Max(.0001, Math.Min(rms, 1))));
            histogram[db + 80]++;
            measured++;
        }
        internal int Threshold()
        {
            int count = 0;
            for (int i = 0; i < histogram.Length; i++)
            {
                count += histogram[i];
                if (count >= measured * .9) return Math.Max(-60, Math.Min(-20, i - 80 + 10));
            }
            return -42;
        }
    }
}
