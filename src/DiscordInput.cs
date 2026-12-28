using System;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;

namespace SaltyProximityVoiceChat
{
    // UTC microseconds, PCM2/TST2, optional 10 ms mono PCM16 LE, HMAC-SHA256.
    internal sealed class DiscordInput : IDisposable
    {
        readonly Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        readonly byte[] packet = new byte[2048];
        readonly HMACSHA256 mac;
        long last, lastAudio, lastSeen;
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
            lastAudio = 0;
        }

        internal bool Read(float[] frame, ref int budget, bool preview = false)
        {
            while (true)
            {
                if (budget-- <= 0 || !socket.Poll(0, SelectMode.SelectRead)) return false;
                int size;
                try { size = socket.Receive(packet); }
                catch (SocketException e) when (e.SocketErrorCode == SocketError.WouldBlock || e.SocketErrorCode == SocketError.MessageSize) { return false; }
                if (size != 44 && size != 524) continue;
                uint type = BitConverter.ToUInt32(packet, 8);
                if (type != 0x324D4350 && !(preview && type == 0x32545354)) continue;
                long stamp = BitConverter.ToInt64(packet, 0), age = Now - stamp;
                if (stamp <= last || age > 120000 || age < -10000) continue;
                byte[] tag = mac.ComputeHash(packet, 0, size - 32);
                int mismatch = 0;
                for (int i = 0; i < tag.Length; ++i) mismatch |= tag[i] ^ packet[size - 32 + i];
                if (mismatch != 0) continue;
                lastSeen = last = stamp;
                if (size == 44) continue;
                lastAudio = stamp;
                for (int i = 0; i < 240; ++i) frame[i] = BitConverter.ToInt16(packet, 12 + 2*i) / 32768f;
                return true;
            }
        }

        public void Dispose() { socket.Dispose(); mac?.Dispose(); }
    }
}
