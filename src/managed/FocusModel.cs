using System;
using System.IO;
using static SaltyProximityVoiceChat.SpeakerFeatures;

namespace SaltyProximityVoiceChat
{
    // Thunderstore edition. Compare voiced frames with a bank of the player's
    // own vowels. This attenuates competing turns; it cannot unmix two voices.
    internal sealed partial class FocusModel
    {
        internal const string ProfileName = "speaker-v1.bin";
        internal static bool HasNeuralFilter => false;
        internal static INoiseFilter CreateFilter(string directory) => null;

        const int Capacity = 600, Minimum = 65, Bytes = (Capacity * Width + 1) * sizeof(float);
        const int Block = 640, Lookahead = 2 * Block;
        readonly SpeakerFeatures analysis = new SpeakerFeatures();
        readonly float[] reference = new float[Capacity * Width], current = new float[Width];
        readonly float[] weights = new float[Cepstra];
        readonly float[] history = new float[Lookahead + Block], distances = new float[40];
        int count, next, quiet, misses, hold;
        float gain, pitchCenter;
        bool rejected;

        internal FocusModel(string directory) { }

        void WriteProfile(float[] recording, float[] levels, byte[] bytes)
        {
            count = 0;
            for (int i = 0; i + Size <= recording.Length; i += Hop)
                if (levels[i/320] >= .0025f && analysis.Extract(recording, i, reference, count * Width)) count++;
            if (count < Minimum) throw new InvalidDataException();
            PrepareProfile();
            BitConverter.GetBytes(count).CopyTo(bytes, 0);
            Buffer.BlockCopy(reference, 0, bytes, 4, count * Width * sizeof(float));
        }

        void ReadProfile(byte[] bytes)
        {
            count = BitConverter.ToInt32(bytes, 0);
            if (count < Minimum || count > Capacity) throw new InvalidDataException();
            Buffer.BlockCopy(bytes, 4, reference, 0, count * Width * sizeof(float));
            for (int i = 0; i < count * Width; i++)
                if (float.IsNaN(reference[i]) || Math.Abs(reference[i]) > 120) throw new InvalidDataException();
            PrepareProfile();
        }

        void PrepareProfile()
        {
            var pitches = new float[count];
            for (int i = 0; i < count; i++) pitches[i] = reference[i*Width+Cepstra];
            Array.Sort(pitches);
            pitchCenter = pitches[count/2];
            // Give less weight to features that vary a lot across this
            // speaker's own vowels. Limit the effect of a near-constant sample.
            for (int j = 0; j < Cepstra; j++)
            {
                double sum = 0, squares = 0;
                for (int i = j; i < count * Width; i += Width)
                {
                    double v = reference[i];
                    sum += v; squares += v*v;
                }
                double variance = Math.Max(0, (squares - sum*sum/count) / count);
                weights[j] = (float)Math.Min(1.7, 1.9 / (.4 + Math.Sqrt(variance)));
            }
        }

        float Distance()
        {
            // Average the four nearest examples so that a single coincidental
            // match or a pitch tracking error cannot determine the result.
            float a = float.MaxValue, b = a, c = a, d = a;
            for (int i = 0; i < count * Width; i += Width)
            {
                float pitch = Math.Abs(reference[i+Cepstra] - current[Cepstra]);
                pitch = Math.Min(pitch, Math.Abs(pitch-12) + 2); // octave errors
                pitch = Math.Min(5, Math.Max(0, pitch - 1));
                float sum = .12f * Cepstra * pitch * pitch;
                for (int j = 0; j < Cepstra; j++)
                {
                    float x = weights[j] * (reference[i+j] - current[j]);
                    sum += x*x;
                }
                if (sum >= d) continue;
                if (sum < a) { d = c; c = b; b = a; a = sum; }
                else if (sum < b) { d = c; c = b; b = sum; }
                else if (sum < c) { d = c; c = sum; }
                else d = sum;
            }
            float offset = Math.Abs(pitchCenter - current[Cepstra]);
            // A different register is supporting evidence, not a veto on
            // animated speech or an occasional pitch-tracking glitch.
            return (float)Math.Sqrt((a+b+c+d) / (4 * Cepstra)) + .085f * Math.Min(7, Math.Max(0, offset - 5));
        }

        void NewPhrase()
        {
            next = quiet = misses = hold = 0;
            rejected = false;
            for (int i = 0; i < distances.Length; i++) distances[i] = -1;
        }

        internal float Process(float[] input, float[] output, bool reset, int strict)
        {
            if (input.Length != Block || output.Length != Block || count < Minimum)
                throw new InvalidOperationException("Speaker verification");
            if (reset)
            {
                NewPhrase();
                Array.Clear(history, 0, history.Length);
                gain = 1;
            }
            Array.Copy(history, Block, history, 0, Lookahead);
            input.CopyTo(history, Lookahead);
            float score = -2;
            for (int end = Lookahead + Hop; end <= history.Length; end += Hop)
            {
                bool voiced = analysis.Extract(history, end-Size, current, 0);
                // A fan or a keyboard can keep RMS high through an entire
                // pause. Forget the last speaker after a gap in voiced frames.
                if (voiced) quiet = 0;
                else if (++quiet >= 28) NewPhrase();
                distances[next] = voiced ? Distance() : -1;
                next = (next+1) % distances.Length;
                if (hold > 0) hold--;
                if (!voiced) continue;

                float sum = 0, recent = 0;
                int n = 0, shortCount = 0;
                for (int k = 1; k <= distances.Length; k++)
                {
                    float value = distances[(next + distances.Length - k) % distances.Length];
                    if (value < 0) continue;
                    sum += value; n++;
                    if (k <= 10) { recent += value; shortCount++; }
                }
                // Weak or unvoiced segments cannot revoke a good match. Look
                // back 400 ms for rejection but only 100 ms to reopen quickly.
                float limit = 2.0f - .0075f * strict;
                if (shortCount >= 4 && recent / shortCount < limit - .18f)
                {
                    misses = 0;
                    if (rejected)
                    {
                        // Discard the previous speaker's evidence on recovery.
                        NewPhrase();
                    }
                    hold = 18;
                    continue;
                }
                if (n < 8) continue;
                score = limit - sum / n;
                if (score >= .05f) { misses = 0; rejected = false; hold = 16; }
                else if (score < 0 && hold == 0 && !rejected && ++misses >= 6) rejected = true;
            }

            // Look ahead two blocks to retain initial consonants on a change
            // of speaker. Ramp on the original samples, never resynthesize them.
            float target = rejected ? .01f : 1;
            for (int i = 0; i < Block; i++)
                output[i] = history[i] * (gain + (target - gain) * (i+1) / Block);
            gain = target;
            return score;
        }

        public void Dispose()
        {
            Array.Clear(reference, 0, reference.Length);
            Array.Clear(history, 0, history.Length);
            count = 0;
        }
    }
}
