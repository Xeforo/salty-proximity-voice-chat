using System;

namespace SaltyProximityVoiceChat
{
    // Perceptual tuning, not measured transmission coefficients. One unit = one metre.
    internal static class Acoustics
    {
        // Stretch the original attenuation and air absorption curves together.
        // Keep real distances for routing, direction and obstruction tests.
        static float AcousticDistance(float metres, float range) => range > VoiceRange.LegacyMaximum
            ? metres * VoiceRange.LegacyMaximum / range : metres;

        internal static float Falloff(float distance, float near, float range)
        {
            if (distance >= range) return 0;
            if (distance <= near) return 1;
            float beyond = distance - near;
            float t = beyond / (range - near);
            // Ease the last third down to silence with zero slope at the boundary.
            float edge = Math.Min(1, (1 - t) * 3);
            return (1 - t * t) / (1 + .057f * AcousticDistance(beyond, range)) * edge * edge * (3 - 2 * edge);
        }

        internal static float ShoutDistance(float metres) => metres / (metres + 250);

        internal static float Reflections(bool interior, bool sheltered, float enclosure, float distance, float mix)
        {
            float space = interior ? .56f : sheltered ? .32f + .10f * enclosure : .075f + .26f * enclosure;
            return mix * (space + .09f * Math.Min(1, distance / 25));
        }

        // A nearby gap carries a second, less muffled path. Bounded even for a thin post.
        internal static float Obstruction(float transmission, int openPaths, float shortestDetour)
        {
            if (openPaths == 0) return 1 - transmission;
            float relief = Math.Min(.91f, .40f + .115f * openPaths) / (1 + .21f * shortestDetour);
            return (1 - transmission) * (1 - relief);
        }

        internal static float Gain(float obstruction, bool submerged)
            // Stacked pieces should sound muffled but still carry a conversation.
            => (1 - .52f * obstruction) * (submerged ? .52f : 1);

        internal static float Cutoff(float obstruction, float distance, bool submerged, float range = VoiceRange.LegacyMaximum)
        {
            // Add wall filtering to air loss without multiplying the two losses.
            distance = AcousticDistance(distance, range);
            float hz = 20000 / (1 + .00092f * distance * distance + 5.5f * obstruction);
            return Math.Max(550, submerged ? Math.Min(850, hz) : hz);
        }

        internal static float Limit(float value)
        {
            float a = Math.Abs(value);
            if (a <= .82f) return value;
            float soft = 1 - .0324f / (a - .64f);
            return value < 0 ? -soft : soft;
        }
    }

    // Keep reflections separate from the direct path so they can spread across both ears.
    internal sealed class RoomSound
    {
        readonly float[] history;
        readonly int early, late, tail, earlyR, lateR, tailR;
        readonly float slew, radians;
        readonly bool shout;
        int cursor;
        float lp, reflection, reflectionR, damped, coeff = 1, wet;
        volatile float targetCoeff = 1, targetWet;
        internal RoomSound(int rate, bool shout = false)
        {
            this.shout = shout;
            early = Math.Max(1, rate * (shout ? 163 : 13) / 1000);
            late = Math.Max(1, rate * (shout ? 297 : 31) / 1000);
            tail = Math.Max(1, rate * (shout ? 479 : 67) / 1000);
            earlyR = early + rate * (shout ? 3 : 6) / 1000;
            lateR = late + rate * (shout ? 7 : 12) / 1000;
            tailR = tail + rate * (shout ? 11 : 16) / 1000;
            history = new float[tailR + 1];
            slew = 1f / (.025f * rate);
            radians = (float)(-2 * Math.PI / rate);
        }

        internal void Set(float cutoff, float room)
        {
            targetCoeff = cutoff >= 18000 ? 1 : (float)(1 - Math.Exp(radians * cutoff));
            targetWet = room;
        }

        float Tap(int delay)
        {
            int i = cursor - delay;
            return history[i < 0 ? i + history.Length : i];
        }

        internal float Process(float input, out float left, out float right)
        {
            coeff += (targetCoeff - coeff) * slew;
            wet += (targetWet - wet) * slew;
            lp += coeff * (input - lp);
            damped += coeff * (lp - damped);
            float echo = .49f * Tap(early) + .32f * Tap(late) + .19f * Tap(tail);
            float echoR = .46f * Tap(earlyR) + .33f * Tap(lateR) + .21f * Tap(tailR);
            reflection += (shout ? .28f : .45f) * (echo - reflection);
            reflectionR += (shout ? .28f : .45f) * (echoR - reflectionR);
            if (Math.Abs(reflection) < 1e-12f) reflection = 0;
            if (Math.Abs(reflectionR) < 1e-12f) reflectionR = 0;
            float feedback = shout ? .48f : Math.Min(.68f, wet * 1.25f);
            history[cursor] = damped + (reflection + reflectionR) * (.5f * feedback);
            if (++cursor == history.Length) cursor = 0;
            left = reflection * wet;
            right = reflectionR * wet;
            return damped * (1 - .22f * wet);
        }
    }

    // Approximate head shadow and interaural time difference. Only the far ear
    // is delayed. Direction is interpolated per sample, including during turns.
    internal sealed class StereoVoice
    {
        readonly float[] history;
        readonly float maxDelay, slew, shadowCoeff, rearCoeff;
        int cursor;
        float shadow, rearLow;
        internal float Side { get; private set; }
        internal float Rear { get; private set; }
        float sideTarget, rearTarget;

        internal StereoVoice(int rate)
        {
            maxDelay = rate * .00063f;
            history = new float[(int)maxDelay + 3];
            slew = Math.Min(1, 1f / (.006f * rate));
            shadowCoeff = (float)(1 - Math.Exp(-2 * Math.PI * 1850 / rate));
            rearCoeff = (float)(1 - Math.Exp(-2 * Math.PI * 2900 / rate));
        }

        internal void Aim(float side, float rear, bool initial)
        {
            sideTarget = Math.Max(-1, Math.Min(1, side));
            rearTarget = Math.Max(0, Math.Min(1, rear));
            if (initial) { Side = sideTarget; Rear = rearTarget; }
        }

        internal void Pan(float direct, out float left, out float right)
        {
            Side += (sideTarget - Side) * slew;
            Rear += (rearTarget - Rear) * slew;
            rearLow += (direct - rearLow) * rearCoeff;
            direct += (.88f * rearLow - direct) * Rear;
            history[cursor] = direct;
            float amount = Math.Abs(Side);
            float delay = amount * maxDelay;
            int whole = (int)delay, a = cursor - whole;
            if (a < 0) a += history.Length;
            int b = a == 0 ? history.Length - 1 : a - 1;
            float delayed = history[a] + (history[b] - history[a]) * (delay - whole);
            if (++cursor == history.Length) cursor = 0;
            shadow += (delayed - shadow) * shadowCoeff;
            float far = (delayed + (shadow - delayed) * (.73f * amount)) * (1 - .67f * amount);
            float near = direct * (1 + .13f * amount);
            left = Side > 0 ? far : near;
            right = Side > 0 ? near : far;
        }
    }
}
