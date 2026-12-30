using System;

namespace SaltyProximityVoiceChat
{
    // Separate packet types keep an ordinary microphone frame from being interpreted
    // as a world-wide call. Coordinates only travel in an explicit shout.
    internal static class Wire
    {
        internal const byte Hello = 2, Local = 3, Shout = 4, ByGrave = 5, AtGrave = 6;
        internal const int HelloSize = 5, LocalSize = 6, ShoutSize = 14;

        // Same payload as Hello: just the configured radius, no grave coordinates.
        internal static bool IsHello(byte kind) => kind == Hello || kind == ByGrave || kind == AtGrave;

        internal static byte Presence(bool dead, bool otherDead, bool nearby)
            => !nearby ? Hello : dead ? AtGrave : otherDead ? ByGrave : Hello;

        internal static bool InRange(bool call, float localGain, float readyUntil, float now)
            => readyUntil > now && (call || localGain > 0);

        internal static bool Valid(byte[] data, int size)
        {
            if (size < 5 || size > data.Length || data[0] != 83 || data[1] != 80 || data[2] != 67) return false;
            if (IsHello(data[3])) return size == HelloSize && data[4] >= 3 && data[4] <= 60;
            switch (data[3])
            {
                case Local: return size > LocalSize;
                case Shout: return size > ShoutSize && Read(data, 6) < ShoutWindow.MaxFrames;
                default: return false;
            }
        }

        internal static int Read(byte[] data, int i) => data[i] | data[i + 1] << 8;
        internal static void Write(byte[] data, int i, int value)
        {
            data[i] = (byte)value;
            data[i + 1] = (byte)(value >> 8);
        }
        internal static void Position(byte[] data, int i, float metres) => Write(data, i, (int)Math.Round(metres / 8));
        internal static float Position(byte[] data, int i) => (short)Read(data, i) * 8f;
    }

    internal sealed class ShoutWindow
    {
        internal const int Duration = 10, Cooldown = 60, MaxFrames = 1000;
        internal float ReadyAt { get; private set; }
        internal float EndsAt => ReadyAt - Cooldown + Duration;
        internal int Frames { get; private set; }
        internal bool Active { get; private set; }

        internal bool Update(float now, bool pressed, bool down, bool allowed)
        {
            if (!pressed || !allowed || now >= EndsAt || Frames >= MaxFrames) Active = false;
            if (pressed && down && allowed && now >= ReadyAt)
            {
                Active = true;
                ReadyAt = now + Cooldown;
                Frames = 0;
            }
            return Active;
        }

        internal bool TakeFrame(float now)
        {
            if (!Active || now >= EndsAt || Frames >= MaxFrames) return false;
            Frames++;
            return true;
        }

        internal void Stop() => Active = false;
    }

    internal sealed class IncomingShout
    {
        int first = -1, lastFrame;
        float started;

        // Frame index makes the start identifiable even after packet loss, including
        // across the 16-bit sequence wrap. Leave a small margin for network jitter.
        internal bool Accept(float now, int seq, int frame)
        {
            if (frame < 0 || frame >= ShoutWindow.MaxFrames) return false;
            int id = (seq - frame) & 65535;
            float origin = now - frame * .01f;
            if (first < 0 || origin >= started + ShoutWindow.Cooldown - .25f)
            {
                first = id;
                started = origin;
                lastFrame = -1;
            }
            if (first != id || frame <= lastFrame || now >= started + ShoutWindow.Duration + .25f) return false;
            lastFrame = frame;
            return true;
        }
    }
}
