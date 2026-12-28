using System;

namespace SaltyProximityVoiceChat
{
    // Two 5 ms hops per 24 kHz Opus frame. Sine analysis/synthesis windows
    // sum to unity when squared and overlapped, with one hop of delay.
    internal sealed class NoiseSuppressor
    {
        const int Hop = 120, Size = 256, Half = Size / 2;
        static readonly float[] window = new float[Hop], cos = new float[Half], sin = new float[Half];
        static readonly int[] reverse = new int[Size];
        readonly float[] history = new float[Hop], overlap = new float[Hop];
        readonly float[] real = new float[Size], imag = new float[Size];
        readonly float[] power = new float[Half + 1], smooth = new float[Half + 1];
        readonly float[] minimum = new float[Half + 1], previous = new float[Half + 1];
        readonly float[] noise = new float[Half + 1], gain = new float[Half + 1];
        readonly float[] maximum = new float[Half + 1], previousMax = new float[Half + 1];
        float hp1, hp2;
        int age;

        static NoiseSuppressor()
        {
            for (int i = 0; i < Hop; i++) window[i] = (float)Math.Sin((i + .5) * Math.PI / (2 * Hop));
            for (int i = 0; i < Half; i++)
            {
                cos[i] = (float)Math.Cos(i * 2 * Math.PI / Size);
                sin[i] = (float)Math.Sin(i * 2 * Math.PI / Size);
            }
            for (int i = 1; i < Size; i++) reverse[i] = (reverse[i >> 1] >> 1) | ((i & 1) * Half);
        }

        internal void Reset()
        {
            age = 0;
            hp1 = hp2 = 0;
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
            float floor = (float)Math.Pow(10, -1.2 * percent / 100);
            for (int offset = 0; offset < 2 * Hop; offset += Hop)
            {
                for (int i = 0; i < Hop; i++)
                {
                    // 70 Hz Butterworth high-pass for rumble and DC.
                    float x = samples[offset + i];
                    float y = .987125f * x + hp1;
                    hp1 = -1.97425f * x + 1.974084f * y + hp2;
                    hp2 = .987125f * x - .974416f * y;
                    real[i] = history[i] * window[i];
                    history[i] = y;
                    real[Hop + i] = y * window[Hop - 1 - i];
                }
                Array.Clear(real, 2 * Hop, Size - 2 * Hop);
                Array.Clear(imag, 0, Size);
                Transform(false);
                Filter(floor);
                Transform(true);
                for (int i = 0; i < Hop; i++)
                {
                    samples[offset + i] = overlap[i] + real[i] * window[i] / Size;
                    overlap[i] = real[Hop + i] * window[Hop - 1 - i] / Size;
                }
            }
        }

        void Filter(float floor)
        {
            for (int k = 0; k <= Half; k++) power[k] = real[k] * real[k] + imag[k] * imag[k];
            // Track the range of smoothed power over two consecutive spans.
            // A word can raise instantaneous power without becoming the new floor.
            const int span = 80; // 400 ms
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
                noise[k] += (estimate < noise[k] ? .16f : modulated ? .001f : .035f) * (estimate - noise[k]);

                float signal = .72f * smooth[k] + .28f * p;
                float excess = Math.Max(0, signal - 1.45f * noise[k]);
                float target = floor + (1 - floor) * excess / (excess + 1.7f * noise[k] + 1e-12f);
                // Open quickly on consonants; release and smooth across bins
                // to avoid isolated tones and rapid changes in the noise bed.
                gain[k] += (target > gain[k] ? .85f : .15f) * (target - gain[k]);
            }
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

        // In-place radix-2 FFT. Scaling is folded into the synthesis window.
        void Transform(bool inverse)
        {
            for (int i = 0; i < Size; i++)
            {
                int j = reverse[i];
                if (j <= i) continue;
                float r = real[i], im = imag[i];
                real[i] = real[j]; imag[i] = imag[j];
                real[j] = r; imag[j] = im;
            }
            for (int half = 1; half < Size; half *= 2)
            {
                int step = Half / half;
                for (int start = 0; start < Size; start += 2 * half)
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
