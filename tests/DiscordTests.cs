using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Threading;
using Concentus.Structs;
using SaltyProximityVoiceChat;

static class DiscordTests
{
    // Use real loopback datagrams and advance only the bridge clock. The
    // separate Node fixture checks interoperability with the shipped bot.
    sealed class Bridge : IDisposable
    {
        readonly UdpClient sender = new UdpClient(AddressFamily.InterNetwork);
        readonly byte[] key = RandomNumberGenerator.GetBytes(32);
        internal readonly DiscordInput Input;
        internal long Now = 10000000;

        internal Bridge()
        {
            Input = new DiscordInput(key, 0, () => Now);
            sender.Connect(IPAddress.Loopback, Input.Port);
        }

        internal void Send(bool tone = false, bool heartbeat = false)
        {
            var data = new byte[heartbeat ? 44 : 524];
            BinaryPrimitives.WriteInt64LittleEndian(data, ++Now);
            (tone ? "TST2"u8 : "PCM2"u8).CopyTo(data.AsSpan(8));
            if (!heartbeat)
                for (int i = 0; i < 240; i++)
                    BinaryPrimitives.WriteInt16LittleEndian(data.AsSpan(12 + 2*i),
                        (short)(1966 * Math.Sin(i * (tone ? Math.PI/20 : .09))));
            HMACSHA256.HashData(key, data.AsSpan(0, data.Length-32), data.AsSpan(data.Length-32));
            sender.Send(data, data.Length);
        }

        public void Dispose() { sender.Dispose(); Input.Dispose(); }
    }

    internal static void Run()
    {
        using var bridge = new Bridge();
        var frame = new float[240];
        bool Read(bool isolate, bool enrolling = false)
        {
            int budget = 32;
            return bridge.Input.ReadAudio(frame, ref budget, true, enrolling, isolate, out _);
        }
        bridge.Send(heartbeat: true);
        if (Read(true) || !bridge.Input.Connected || !bridge.Input.Silent) throw new Exception("Heartbeat counted as speech");
        foreach (bool isolate in new[] { false, true })
        {
            bridge.Send();
            if (!Read(isolate) || frame.Max() < .05f) throw new Exception("Lost Discord onset");
            bridge.Now += 49999;
            if (Read(isolate)) throw new Exception("Inserted a gap in speech");
            bridge.Now++;
            for (int i = 0; i < (isolate ? 36 : 3); i++)
            {
                if (!Read(isolate) || frame.Any(x => x != 0) || Read(isolate)) throw new Exception("Incorrect silence cadence");
                bridge.Now += 10000;
            }
            bridge.Now += 1000000;
            if (Read(isolate) || !bridge.Input.Silent) throw new Exception("Unbounded audio after Discord stopped");
        }
        var mic = new MicrophoneInput(null) { Sample = new VoiceSample(), AutoLevel = true, Gated = false };
        mic.Start(bridge.Input);
        var packet = new byte[256];
        void Fail(int _) => throw new Exception("Discord sample or test tone escaped its route");
        bridge.Send(tone: true);
        bridge.Send();
        bridge.Send(heartbeat: true);
        mic.Pump(packet, Wire.LocalSize, Fail, Fail);
        bridge.Now += 500000;
        mic.Pump(packet, Wire.LocalSize, Fail, Fail);
        if (mic.Sample.Count != 160 || mic.Sample.Recording.Max() < .05f) throw new Exception("Invalid Discord enrollment");
        mic.Sample = null;
        mic.ChangeRoute();
        bridge.Send(tone: true);
        mic.Pump(packet, Wire.LocalSize, Fail, null);
        for (int i = 0; i < 17; i++) bridge.Send();
        int frames = 0;
        mic.Pump(packet, Wire.LocalSize, _ => frames++, null);
        if (frames != 16) throw new Exception("Discord capture batch limit");
        mic.ChangeRoute();
        bridge.Now += 80000;
        mic.Pump(packet, Wire.ShoutSize, Fail, null);
        mic.Stop();
        Console.WriteLine("OK: Discord pauses, bounded silence, clean enrollment, 160 ms batches and route reset");
    }

    internal static void WithFilters(VoiceFocus focus, string directory)
    {
        using var bridge = new Bridge();
        var mic = new MicrophoneInput(null) { Focus = focus, Strictness = 60, Suppression = 100, UseNeural = true };
        mic.LoadFilter(Path.GetDirectoryName(directory));
        mic.Start(bridge.Input);
        try
        {
            var packet = new byte[256];
            var pcm = new short[240];
            var decoder = OpusDecoder.Create(24000, 1);
            int frames = 0, peak = 0;
            void Receive(int size)
            {
                if (decoder.Decode(packet, Wire.LocalSize, size-Wire.LocalSize, pcm, 0, 240, false) != 240)
                    throw new Exception("Invalid Discord Opus frame");
                peak = Math.Max(peak, pcm.Max());
                frames++;
            }
            void Fail(int _) => throw new Exception("Preview leaked into outgoing audio");
            for (int i = 0; i < 4; i++) bridge.Send(tone: true);
            mic.Pump(packet, Wire.LocalSize, Fail, Receive);
            if (frames != 4 || peak < 1000) throw new Exception("Filters suppressed diagnostic tone");
            bridge.Now += 500000;
            mic.Pump(packet, Wire.LocalSize, Fail, Fail);
            mic.ChangeRoute();
            decoder.ResetState();
            frames = peak = 0;
            mic.Suppression = 60;
            for (int i = 0; i < 3; i++) bridge.Send();
            mic.Pump(packet, Wire.LocalSize, Receive, null);
            if (frames != 0) throw new Exception("Unexpected partial block");
            // A 30 ms utterance is shorter than one 40 ms isolation block.
            // Complete it and drain nine blocks, including the lookahead.
            bridge.Now += 50000;
            for (int block = 1; block <= 9; block++)
            {
                if (!SpinWait.SpinUntil(() => {
                    if (focus.Failure != null) throw focus.Failure;
                    mic.Pump(packet, Wire.LocalSize, Receive, null);
                    return frames == block*4;
                }, 3000)) throw new Exception("Short Discord phrase stranded in isolation");
                bridge.Now += 40000;
            }
            mic.Pump(packet, Wire.LocalSize, Receive, null);
            if (frames != 36 || focus.Dropped != 0) throw new Exception("Lost Discord audio after pause");
#if MANAGED
            if (peak < 100) throw new Exception("Lost Discord phrase after lookahead");
#endif
            Console.WriteLine("OK: local test tones bypass isolation and denoising; short Discord phrase drains through Opus");
        }
        finally { mic.Stop(); mic.Filter?.Dispose(); }
    }
}
