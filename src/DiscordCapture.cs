using System;
using Concentus.Enums;
using Concentus.Structs;
using UnityEngine;

namespace SaltyProximityVoiceChat
{
    internal sealed class MicrophoneInput
    {
        readonly OpusEncoder encoder = OpusEncoder.Create(24000, 1, OpusApplication.OPUS_APPLICATION_RESTRICTED_LOWDELAY);
        readonly short[] pcm = new short[240];
        DiscordInput discord;
        readonly float[] input = new float[240];
        float nextLevelLog;
        internal readonly Speech Speech = new Speech();
        readonly MicLeveler leveler = new MicLeveler();
        internal INoiseFilter Filter { get; private set; }
        internal bool UseNeural;
        internal bool AutoLevel;
        internal int Suppression;
        internal float Gain = 1, Threshold = -42;
        internal int Tail = 250;
        internal bool Gated;
        internal VoiceSample Sample;
        internal VoiceFocus Focus;
        internal int Strictness;
        readonly float[] isolated = new float[240];
        readonly Diagnostics log;
        long requested;
        bool first;
        internal bool Active => discord != null;
        internal bool Offline => Active && !discord.Connected && Diagnostics.Since(requested) > 500000;

        internal MicrophoneInput(Diagnostics diagnostics)
        {
            log = diagnostics;
            encoder.Bitrate = 40000;
            encoder.Complexity = 5;
        }

        internal void LoadFilter(string directory)
        {
            Filter = FocusModel.CreateFilter(directory);
            if (Filter != null) log?.Log("rnnoise_ready");
        }

        internal void Start(DiscordInput source)
        {
            discord = source;
            requested = Diagnostics.Tick;
            first = true;
            encoder.ResetState();
            leveler.Neural = UseNeural ? Filter : null;
            log?.Log("mic_filter", a: Suppression, b: leveler.Neural != null && Suppression > 0 ? 20 : Suppression > 0 ? 5 : 0);
            leveler.Reset();
            Speech.Reset();
            log?.Log("mic_start", 0, Diagnostics.Since(requested), 24000, 1, 240);
        }

        internal void Stop()
        {
            if (!Active) return;
            Focus?.Reset();
            log?.Log("mic_stop", 0, Diagnostics.Since(requested), first ? 1 : 0);
            Speech.Reset();
            discord.Dispose();
            discord = null;
            leveler.Reset();
        }

        internal void ChangeRoute()
        {
            Focus?.Reset();
            // Never send queued local speech or codec history to the whole world.
            discord.Reset();
            encoder.ResetState();
            leveler.Reset();
            Speech.Reset();
        }

        internal void Pump(byte[] packet, int offset, Action<int> send, Action<int> preview)
        {
            int budget = 32;
            if (discord.Silent) Speech.Reset();
            // Discord supplies 10 ms of mono at 24 kHz. Keep both the packet
            // budget and the 160 ms capture limit across a single Unity update.
            for (int i = 0; i < 16; i++)
            {
                if (!discord.ReadAudio(input, ref budget, preview != null, Sample != null, Focus != null, out bool tone)) break;
                long read = Diagnostics.Tick;
                if (first) { log?.Log("mic_first", a: Diagnostics.Since(requested)); first = false; }
                if (tone)
                {
                    // A diagnostic tone is not a voice. Keep it out of both
                    // filters, enrollment and the network callback.
                    leveler.Downmix(input);
                    Encode(input, packet, offset, preview, read);
                    continue;
                }
                if (Sample != null || Focus != null)
                {
                    leveler.Downmix(input);
                    if (Sample != null) Sample.Add(input);
                    else Focus.Push(input, Strictness);
                    continue;
                }
                leveler.Filter(input, Suppression);
                Encode(input, packet, offset, preview ?? send, read);
            }
            if (Sample != null || Focus == null) return;
            while (Focus.Pop(isolated))
            {
                leveler.Suppress(isolated, Suppression);
                Encode(isolated, packet, offset, preview ?? send, Diagnostics.Tick);
            }
        }

        void Encode(float[] frame, byte[] packet, int offset, Action<int> send, long read)
        {
            leveler.Level(frame, pcm, Gain, AutoLevel);
            float gateRms = Math.Min(1, leveler.FilteredRms * Gain);
            if (log != null && Time.realtimeSinceStartup >= nextLevelLog)
            {
                nextLevelLog = Time.realtimeSinceStartup + .1f;
                if (Focus != null) log.Log("mic_focus", a: Focus.LastUs, b: Focus.Dropped);
                log.Log("mic_level", 0, (int)(leveler.InputRms * 32767), (int)leveler.OutputRms,
                    (int)(Gain * 100), (int)(leveler.Multiplier * 100), AutoLevel ? 1 : 0, (int)(leveler.FilteredRms * 32767));
            }
            if (!Speech.Evaluate(gateRms, Gated, Threshold, Tail))
            {
                log?.Log("gate_closed", a: (int)(gateRms * 32767));
                return;
            }
            long encode = Diagnostics.Tick;
            int size = encoder.Encode(pcm, 0, pcm.Length, packet, offset, packet.Length - offset) + offset;
            log?.Log("capture", 0, Diagnostics.Us(encode - read), Diagnostics.Since(encode), 0,
                (int)leveler.OutputRms, leveler.Peak, leveler.Over);
            send(size);
        }
    }
}
