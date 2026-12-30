using System;

namespace SaltyProximityVoiceChat
{
    // Mono, 16 kHz. Use exactly the same front end during enrollment and
    // streaming. Unvoiced consonants are audio, but not speaker evidence.
    internal sealed class SpeakerFeatures
    {
        internal const int Size = 512, Hop = 160, Cepstra = 14, Width = Cepstra + 1;
        const int Bands = 26, MaxLag = 240;
        readonly AudioFft fft = new AudioFft(Size);
        readonly float[] real = new float[Size], imag = new float[Size], window = new float[Size];
        readonly float[] mel = new float[Size / 2], bands = new float[Bands], dct = new float[Cepstra * Bands];
        readonly float[] correlation = new float[MaxLag];

        internal SpeakerFeatures()
        {
            for (int i = 0; i < Size; i++) window[i] = (float)(.5 - .5 * Math.Cos(2 * Math.PI * i / (Size - 1)));
            // Triangular mel bands from 80 to 7400 Hz.
            for (int i = 0; i < mel.Length; i++)
                mel[i] = (float)((Bands+1) * Math.Log((700 + i * 31.25) / 780) / Math.Log(8100.0 / 780));
            for (int c = 1; c <= Cepstra; c++)
            {
                // De-emphasize the broad spectral tilt (microphone, distance).
                double weight = Math.Sqrt(2.0 / Bands) * (c == 1 ? .5 : c <= 3 ? .7 : 1);
                for (int b = 0; b < Bands; b++)
                    dct[(c-1)*Bands+b] = (float)(weight * Math.Cos(Math.PI * c * (b + .5) / Bands));
            }
        }

        internal bool Extract(float[] samples, int offset, float[] features, int index)
        {
            float mean = 0, power = 0;
            for (int i = 0; i < Size; i++) mean += samples[offset+i];
            mean /= Size;
            for (int i = 0; i < Size; i++)
            {
                float x = real[i] = samples[offset+i] - mean;
                power += x * x;
            }
            if (power < Size * .0008f * .0008f) return false;

            // Normalized autocorrelation, 67–380 Hz. Take a local maximum
            // with a small preference for the shortest convincing period.
            // Near the noise floor, weakly periodic fan noise can otherwise
            // count as a different speaker throughout a pause.
            float minimum = power < Size * .0025f * .0025f ? .7f : .5f;
            float energy = 2 * power, best = 0;
            int period = 0;
            for (int lag = 1; lag < MaxLag; lag++)
            {
                energy -= real[lag-1]*real[lag-1] + real[Size-lag]*real[Size-lag];
                if (lag < 41) continue;
                float sum = 0;
                for (int i = lag; i < Size; i++) sum += real[i] * real[i-lag];
                correlation[lag] = 2 * sum / Math.Max(1e-10f, energy);
                if (lag < 43) continue;
                float q = correlation[lag-1];
                if (q < minimum || q < correlation[lag-2] || q < correlation[lag]) continue;
                float rank = q - .001f * (lag-1);
                if (rank > best) { best = rank; period = lag-1; }
            }
            if (period == 0) return false;
            features[index+Cepstra] = (float)(12 * Math.Log(160.0 / period, 2));

            // Mel-frequency cepstral coefficients, excluding the energy term
            // so that a quiet version of the same word still matches.
            for (int i = 0; i < Size; i++) real[i] *= window[i];
            Array.Clear(imag, 0, Size);
            fft.Run(real, imag, false);
            Array.Clear(bands, 0, Bands);
            float peak = 0;
            for (int i = 0; i < mel.Length; i++)
            {
                if (mel[i] <= 0 || mel[i] >= Bands+1) continue;
                int k = (int)mel[i];
                float f = mel[i]-k, p = real[i]*real[i] + imag[i]*imag[i];
                if (k > 0) bands[k-1] += p * (1-f);
                if (k < Bands) bands[k] += p * f;
            }
            for (int b = 0; b < Bands; b++) peak = Math.Max(peak, bands[b]);
            for (int b = 0; b < Bands; b++) bands[b] = (float)Math.Log(bands[b] + peak * .00001f + 1e-14f);
            for (int c = 0; c < Cepstra; c++)
            {
                float value = 0;
                for (int b = 0; b < Bands; b++) value += dct[c*Bands+b] * bands[b];
                features[index+c] = value;
            }
            return true;
        }
    }
}
