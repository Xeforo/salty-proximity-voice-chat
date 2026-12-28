using System;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using Concentus.Structs;

namespace SaltyProximityVoiceChat
{
    // Loopback datagram: UTC microseconds (LE), Discord Opus or empty heartbeat, HMAC-SHA256.
    internal sealed class DiscordInput : IDisposable
    {
        readonly Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        readonly byte[] packet = new byte[2048];
        readonly short[] samples = new short[2880];
        readonly OpusDecoder decoder = OpusDecoder.Create(24000, 1);
        readonly HMACSHA256 mac;
        long last, lastAudio, lastSeen;
        int cursor, end;
        static long Now => (DateTime.UtcNow.Ticks - 621355968000000000L) / 10;
        internal bool Connected => Now - lastSeen < 1200000;
        internal int Port => ((IPEndPoint)socket.LocalEndPoint).Port;
        internal bool Silent => Now - lastAudio > 150000;

        internal DiscordInput(byte[] key, int port = 27414)
        {
            try
            {
                if (key.Length != 32) throw new ArgumentException("Invalid Discord bridge key");
                mac = new HMACSHA256(key);
                socket.ExclusiveAddressUse = true;
                socket.Bind(new IPEndPoint(IPAddress.Loopback, port));
                socket.Blocking = false;
                Reset();
            }
            catch { Dispose(); throw; }
        }

        internal void Reset()
        {
            // Invalidate queued speech on PTT, preview and local/world route changes.
            last = Now;
            lastAudio = cursor = end = 0;
            decoder.ResetState();
        }

        internal bool Read(float[] frame, ref int budget)
        {
            while (cursor >= end)
            {
                if (budget-- <= 0 || !socket.Poll(0, SelectMode.SelectRead)) return false;
                int size;
                try { size = socket.Receive(packet); }
                catch (SocketException e) when (e.SocketErrorCode == SocketError.WouldBlock || e.SocketErrorCode == SocketError.MessageSize) { return false; }
                if (size < 40 || size > 1315) continue;
                long stamp = BitConverter.ToInt64(packet, 0), age = Now - stamp;
                if (stamp <= last || age > 120000 || age < -10000) continue;
                byte[] tag = mac.ComputeHash(packet, 0, size - 32);
                int mismatch = 0;
                for (int i = 0; i < tag.Length; ++i) mismatch |= tag[i] ^ packet[size - 32 + i];
                if (mismatch != 0) continue;
                lastSeen = last = stamp;
                if (size == 40) continue;
                if (Silent) decoder.ResetState();
                int count;
                try { count = decoder.Decode(packet, 8, size - 40, samples, 0, samples.Length, false); }
                catch (Concentus.OpusException) { decoder.ResetState(); continue; }
                if (count <= 0 || count % 240 != 0) continue;
                lastAudio = stamp;
                cursor = 0;
                end = count;
            }
            for (int i = 0; i < 240; ++i) frame[i] = samples[cursor++] / 32768f;
            return true;
        }

        public void Dispose() { socket.Dispose(); mac?.Dispose(); }
    }
}
