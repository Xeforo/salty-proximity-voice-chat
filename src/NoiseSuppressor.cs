using System;

namespace SaltyProximityVoiceChat
{
    // Two 5 ms hops per 24 kHz Opus frame. Sine analysis/synthesis windows
    // sum to unity when squared and overlapped, with one hop of delay.
    internal sealed class NoiseSuppressor
    {
        const int Hop = 120, Size = 256, Half = Size / 2, VoiceBins = 24;
        static readonly float[] window = new float[Hop];
        static readonly AudioFft transform = new AudioFft(Size);
        readonly float[] history = new float[Hop], overlap = new float[Hop];
        readonly float[] real = new float[Size], imag = new float[Size];
        readonly float[] power = new float[Half + 1], smooth = new float[Half + 1];
        readonly float[] signal = new float[Half + 1];
        readonly float[] minimum = new float[Half + 1], previous = new float[Half + 1];
        readonly float[] noise = new float[Half + 1], gain = new float[Half + 1];
        readonly float[] maximum = new float[Half + 1], previousMax = new float[Half + 1];
        float hp1, hp2, lastSample, recentPower, clickGain = 1, presence;
        int clickHops, age, voicedHops;
        bool trained;

        static NoiseSuppressor()
        {
            for (int i = 0; i < Hop; i++) window[i] = (float)Math.Sin((i + .5) * Math.PI / (2 * Hop));
        }

        internal void Reset()
        {
            age = 0;
            hp1 = hp2 = 0;
            lastSample = recentPower = presence = 0;
            clickHops = voicedHops = 0;
            trained = false;
            clickGain = 1;
            Array.Clear(history, 0, Hop);
            Array.Clear(overlap, 0, Hop);
        }

        internal void Process(float[] samples, int percent)
        {
            if (percent <= 0)
            {
                if (age != 0) Reset();
                return;
            }
            // Up to 32 dB attenuation in pauses. Speech gets a softer mask.
            float floor = (float)Math.Pow(10, -1.6 * percent / 100);
            for (int offset = 0; offset < 2 * Hop; offset += Hop)
            {
                float energy = 0, differences = 0;
                for (int i = 0; i < Hop; i++)
                {
                    // 70 Hz Butterworth high-pass for rumble and DC.
                    float x = samples[offset + i];
                    float y = .987125f * x + hp1;
                    hp1 = -1.97425f * x + 1.974084f * y + hp2;
                    hp2 = .987125f * x - .974416f * y;
                    real[i] = history[i] * window[i];
                    history[i] = y;
                    float diff = y - lastSample;
                    lastSample = y;
                    energy += y * y;
                    differences += diff * diff;
                }
                LimitClick(energy, differences, floor);
                for (int i = 0; i < Hop; i++) real[Hop + i] = history[i] * window[Hop - 1 - i];
                Array.Clear(real, 2 * Hop, Size - 2 * Hop);
                Array.Clear(imag, 0, Size);
                transform.Run(real, imag, false);
                Filter(floor);
                transform.Run(real, imag, true);
                for (int i = 0; i < Hop; i++)
                {
                    samples[offset + i] = overlap[i] + real[i] * window[i] / Size;
                    overlap[i] = real[Hop + i] * window[Hop - 1 - i] / Size;
                }
            }
        }

        // A sudden rise rich in high frequencies can be a key strike. Limit
        // for up to 20 ms, then ramp back over one hop. Apply the same samples
        // to both overlapping windows, without extra lookahead.
        void LimitClick(float energy, float differences, float floor)
        {
            if (age >= 4 && energy > 8 * recentPower + .001f && differences > energy * 1.15f)
                clickHops = 4;
            recentPower += (energy > recentPower ? .35f : .18f) * (energy - recentPower);
            if (clickHops == 0 && clickGain == 1) return;
            float target = clickHops > 0 && differences > energy * .7f ? floor : 1;
            if (clickHops > 0) clickHops--;
            clickGain = Math.Min(clickGain, target);
            float step = (target - clickGain) / Hop;
            for (int i = 0; i < Hop; i++)
            {
                clickGain += step;
                history[i] *= clickGain;
            }
            clickGain = target;
        }

        // A sustained vowel can outlast both noise windows. Look for multiple
        // separated peaks above the learned background in the first 2.25 kHz.
        bool SustainedVoice()
        {
            if (!trained) return false;
            int peaks = 0, lastPeak = -3;
            float peakPower = 0, bandPower = 0;
            for (int k = 1; k <= VoiceBins; k++)
            {
                bandPower += power[k];
                if (k - lastPeak < 3 || power[k] <= 16 * noise[k] + .003f ||
                    power[k] <= power[k - 1] + power[k + 1]) continue;
                peakPower += power[k];
                peaks++;
                lastPeak = k;
            }
            // After two seconds of continuous peaks let the filter adapt again.
            bool tonal = peaks >= 2 && peakPower > .45f * bandPower;
            voicedHops = tonal ? Math.Min(400, voicedHops + 1) : Math.Max(0, voicedHops - 4);
            return voicedHops >= 4 && voicedHops < 400;
        }

        void Filter(float floor)
        {
            for (int k = 0; k <= Half; k++) power[k] = real[k] * real[k] + imag[k] * imag[k];
            bool voiced = SustainedVoice();
            // Track the range of smoothed power over two consecutive spans.
            // A word can raise instantaneous power without becoming the new floor.
            const int span = 80; // 400 ms
            float speech = 0;
            for (int k = 0; k <= Half; k++)
            {
                float p = .5f * power[k] + .25f * (power[Math.Max(0, k - 1)] + power[Math.Min(Half, k + 1)]);
                if (age == 0)
                {
                    smooth[k] = minimum[k] = previous[k] = maximum[k] = previousMax[k] = p;
                    noise[k] = Math.Min(.0005f, p);
                    gain[k] = 1;
                }
                smooth[k] += .12f * (p - smooth[k]);
                if (age == span)
                {
                    previous[k] = minimum[k];
                    previousMax[k] = maximum[k];
                    minimum[k] = smooth[k];
                    maximum[k] = smooth[k];
                }
                minimum[k] = Math.Min(minimum[k], smooth[k]);
                maximum[k] = Math.Max(maximum[k], smooth[k]);
                float low = Math.Min(minimum[k], previous[k]);
                float high = Math.Max(maximum[k], previousMax[k]);
                float estimate = 1.6f * low;
                // Start conservatively in case the user is already speaking.
                if (age < span) estimate = Math.Min(.001f, smooth[k]);
                // A strongly modulated band probably contains speech. Let the
                // floor fall quickly in pauses, but avoid learning the vowels.
                bool modulated = high > 9 * low;
                if (voiced && k <= VoiceBins && p > 6 * noise[k]) estimate = Math.Min(estimate, noise[k]);
                noise[k] += (estimate < noise[k] ? .16f : modulated ? .001f : .035f) * (estimate - noise[k]);

                signal[k] = .15f * smooth[k] + .85f * p;
                if (k > 0 && k < 64) speech += Math.Min(1, Math.Max(0, signal[k] / (noise[k] + 1e-8f) - 5));
            }
            // Several active bins suggest speech. Relax suppression through
            // syllables, while keeping the lowest fan/rumble bands attenuated.
            presence = Math.Max(presence * .97f, Math.Min(1, speech / 5));
            float threshold = 2.8f - presence * 1.35f;
            float slope = 2.5f - presence * .8f;
            float speechFloor = floor + (1 - floor) * presence * .34f;
            for (int k = 0; k <= Half; k++)
            {
                float excess = Math.Max(0, signal[k] - threshold * noise[k]);
                float lower = k < 3 ? floor : speechFloor;
                float target = lower + (1 - lower) * excess / (excess + slope * noise[k] + 1e-12f);
                // Open quickly on consonants; release and smooth across bins
                // to avoid isolated tones and rapid changes in the noise bed.
                gain[k] += (target > gain[k] ? .85f : .15f) * (target - gain[k]);
            }
            if (age == 2 * span - 1) trained = true;
            age = age == 2 * span - 1 ? span : age + 1;
            for (int k = 0; k <= Half; k++)
            {
                float g = .6f * gain[k] + .2f * (gain[Math.Max(0, k - 1)] + gain[Math.Min(Half, k + 1)]);
                real[k] *= g;
                imag[k] *= g;
                if (k == 0 || k == Half) continue;
                real[Size - k] = real[k];
                imag[Size - k] = -imag[k];
            }
        }
    }

    // In-place radix-2 FFT. Scaling is left to the caller.
    internal sealed class AudioFft
    {
        readonly float[] cos, sin;
        readonly int[] reverse;

        internal AudioFft(int size)
        {
            cos = new float[size/2]; sin = new float[size/2]; reverse = new int[size];
            for (int i = 0; i < size/2; i++)
            {
                cos[i] = (float)Math.Cos(i * 2 * Math.PI / size);
                sin[i] = (float)Math.Sin(i * 2 * Math.PI / size);
            }
            for (int i = 1; i < size; i++) reverse[i] = (reverse[i >> 1] >> 1) | ((i & 1) * (size/2));
        }

        internal void Run(float[] real, float[] imag, bool inverse)
        {
            int size = reverse.Length;
            for (int i = 0; i < size; i++)
            {
                int j = reverse[i];
                if (j <= i) continue;
                float r = real[i], im = imag[i];
                real[i] = real[j]; imag[i] = imag[j];
                real[j] = r; imag[j] = im;
            }
            for (int half = 1; half < size; half *= 2)
            {
                int step = size / (2 * half);
                for (int start = 0; start < size; start += 2 * half)
                for (int i = start, k = 0; i < start + half; i++, k += step)
                {
                    int j = i + half;
                    float c = cos[k], s = inverse ? sin[k] : -sin[k];
                    float r = c * real[j] - s * imag[j], im = c * imag[j] + s * real[j];
                    real[j] = real[i] - r; imag[j] = imag[i] - im;
                    real[i] += r; imag[i] += im;
                }
            }
        }
    }
}
