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
        AudioClip clip;
        float[] input;
        int cursor;
        string device;
        float lastProgress, nextLevelLog;
        int lastPosition;
        internal readonly Speech Speech = new Speech();
        readonly MicLeveler leveler = new MicLeveler();
        internal INoiseFilter Filter { get; private set; }
        internal bool UseNeural;
        internal bool AutoLevel;
        internal int Suppression;
        internal float Gain = 1, Threshold = -42;
        internal int Tail = 250;
        internal bool Gated;
        internal Calibration Calibration;
        internal VoiceSample Sample;
        internal VoiceFocus Focus;
        internal int Strictness;
        readonly float[] isolated = new float[240];
        readonly Diagnostics log;
        long requested;
        bool first;
        internal bool Active => clip != null;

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

        internal void Start(string name)
        {
            device = string.IsNullOrWhiteSpace(name) ? null : name;
            requested = Diagnostics.Tick;
            first = true;
            encoder.ResetState();
            leveler.Neural = UseNeural ? Filter : null;
            log?.Log("mic_filter", a: Suppression, b: leveler.Neural != null && Suppression > 0 ? 20 : Suppression > 0 ? 5 : 0);
            log?.Log("mic_request", a: device == null ? 0 : 1);
            clip = Microphone.Start(device, true, 1, 48000);
            if (!clip) throw new InvalidOperationException("Microphone.Start failed");
            input = new float[480 * clip.channels];
            cursor = 0;
            lastPosition = 0;
            lastProgress = Time.realtimeSinceStartup;
            leveler.Reset();
            Speech.Reset();
            log?.Log("mic_start", 0, Diagnostics.Since(requested), clip.frequency, clip.channels, clip.samples);
        }

        internal void Stop()
        {
            if (clip) Focus?.Reset();
            if (!clip) return;
            log?.Log("mic_stop", 0, Diagnostics.Since(requested), first ? 1 : 0);
            Speech.Reset();
            leveler.Reset();
            try { Microphone.End(device); }
            finally { UnityEngine.Object.Destroy(clip); clip = null; }
        }

        internal void ChangeRoute()
        {
            Focus?.Reset();
            // Never send queued local speech or codec history to the whole world.
            int position = Microphone.GetPosition(device);
            if (position < 0) throw new InvalidOperationException("No microphone samples");
            cursor = position;
            encoder.ResetState();
            leveler.Reset();
            Speech.Reset();
        }

        internal void Pump(byte[] packet, int offset, Action<int> send)
        {
            int position = Microphone.GetPosition(device);
            if (position != lastPosition) { lastProgress = Time.realtimeSinceStartup; lastPosition = position; }
            if (position < 0 || Time.realtimeSinceStartup - lastProgress > 2)
                throw new InvalidOperationException("No microphone samples");
            int available = (position - cursor + clip.samples) % clip.samples;
            // A short Unity hitch must not reset the separator in mid-word.
            int limit = Focus != null || Sample != null ? 7680 : 2880;
            if (available > limit)
            {
                log?.Log("capture_skip", a: available - limit);
                Focus?.Reset();
                leveler.Reset();
                available = limit;
                cursor = (position - available + clip.samples) % clip.samples;
            }
            while (available >= 480)
            {
                long read = Diagnostics.Tick;
                if (first) { log?.Log("mic_first", a: Diagnostics.Since(requested)); first = false; }
                if (!clip.GetData(input, cursor)) throw new InvalidOperationException("Microphone read failed");
                cursor = (cursor + 480) % clip.samples;
                available -= 480;
                if (Sample != null || (Focus != null && Calibration == null))
                {
                    leveler.Downmix(input);
                    if (Sample != null) Sample.Add(input);
                    else Focus.Push(input, Strictness);
                    continue;
                }
                leveler.Filter(input, Suppression);
                Encode(input, packet, offset, send, read, available);
            }
            if (Sample != null || Calibration != null || Focus == null) return;
            while (Focus.Pop(isolated))
            {
                leveler.Suppress(isolated, Suppression);
                Encode(isolated, packet, offset, send, Diagnostics.Tick, 0);
            }
        }

        void Encode(float[] frame, byte[] packet, int offset, Action<int> send, long read, int available)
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
            if (Calibration != null)
            {
                Calibration.Add(gateRms, Suppression > 0);
                return;
            }
            if (!Speech.Evaluate(gateRms, Gated, Threshold, Tail))
            {
                log?.Log("gate_closed", a: (int)(gateRms * 32767));
                return;
            }
            long encode = Diagnostics.Tick;
            int size = encoder.Encode(pcm, 0, pcm.Length, packet, offset, packet.Length - offset) + offset;
            log?.Log("capture", 0, Diagnostics.Us(encode - read), Diagnostics.Since(encode), available,
                (int)leveler.OutputRms, leveler.Peak, leveler.Over);
            send(size);
        }
    }

    internal sealed class Speaker
    {
        readonly OpusDecoder decoder = OpusDecoder.Create(24000, 1);
        readonly short[] pcm = new short[240];
        readonly Playback playback;
        readonly AudioSource source;
        readonly AudioClip carrier;
        readonly WorldAudio environment = new WorldAudio();
        internal bool Hidden => environment.Hidden;
        int last;
        float received = -10;
        internal float LastSpeech { get; private set; } = -10;
        readonly Diagnostics log;
        readonly int peer;

        internal Speaker(int buffer, Diagnostics diagnostics, int id, bool monitor = false, bool shout = false)
        {
            log = diagnostics;
            peer = id;
            var go = new GameObject("SaltyVoice");
            source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            // Preserve our L/R mix all the way through Unity. No second 3D panner.
            carrier = AudioClip.Create("Voice", 4096, 2, AudioSettings.outputSampleRate, false);
            source.clip = carrier;
            source.spatialBlend = 0;
            source.panStereo = 0;
            source.ignoreListenerPause = monitor;
            source.bypassReverbZones = true;
            source.dopplerLevel = 0;
            playback = go.AddComponent<Playback>();
            playback.Configure(AudioSettings.outputSampleRate, buffer, log != null, shout);
            source.Play();
        }

        void Orient(Vector3 delta, float cutoff, float room)
        {
            // Camera yaw gives screen left/right even with a steep downward pitch.
            // Use the player's head as the origin so zoom cannot reverse front/back.
            Vector3 right = GameCamera.instance ? GameCamera.instance.transform.right :
                Player.m_localPlayer ? Player.m_localPlayer.transform.right : Vector3.right;
            right.y = 0;
            right.Normalize();
            Vector3 forward = Vector3.Cross(right, Vector3.up);
            Vector3 direction = delta / Mathf.Max(.15f, delta.magnitude);
            playback.Environment(cutoff, room, Vector3.Dot(direction, right), -Vector3.Dot(direction, forward));
        }

        internal void Preview(float pan, float rear, float room) => playback.Environment(20000, room, pan, rear);

        internal void Move(VoicePoint listener, VoicePoint player, float range, float gain, bool walls, bool reverb, float weight, float roomMix)
        {
            environment.Update(listener, player, range, walls, reverb, weight, roomMix, log, peer);
            Orient(environment.Direction, environment.Cutoff, environment.Room);
            playback.Gain = gain * environment.Gain;
        }

        internal void FadeOut() => playback.Gain = 0;

        internal void MoveShout(Vector3 ear, Vector3 mouth, float gain)
        {
            Vector3 delta = mouth - ear;
            float far = Acoustics.ShoutDistance(delta.magnitude);
            Orient(delta, 4900 - 2100 * far, .55f + .2f * far);
            playback.Gain = gain * (.82f - .23f * far);
        }

        internal void Receive(byte[] packet, int size, float now, int offset = Wire.LocalSize)
        {
            long start = Diagnostics.Tick;
            int seq = Wire.Read(packet, 4);
            int gap = (seq - last) & 65535;
            bool reset = now - received > 0.25f;
            if (!reset && (gap == 0 || gap >= 32768))
            {
                log?.Log(gap == 0 ? "duplicate" : "late", peer, seq, last);
                return;
            }
            int missing = reset ? 0 : gap - 1;
            reset |= gap > 3;
            if (reset) decoder.ResetState();
            else for (int i = 1; i < gap; i++)
            {
                decoder.Decode(null, 0, 0, pcm, 0, 240, false);
                playback.Push(pcm, false);
            }
            int length = decoder.Decode(packet, offset, size - offset, pcm, 0, 240, false);
            if (length != 240) { log?.Log("invalid_frame", peer, seq, length); return; }
            long decoded = Diagnostics.Tick;
            long energy = 0;
            for (int i = 0; i < pcm.Length; i++) energy += pcm[i] * pcm[i];
            if (energy > 240L * 130 * 130) LastSpeech = now;
            playback.Push(pcm, reset);
            log?.Log(peer == 0 ? "preview_decode" : "decode", peer, seq, Diagnostics.Us(decoded - start), Diagnostics.Since(decoded), missing,
                reset ? 0 : missing, reset ? 1 : 0);
            last = seq;
            received = now;
        }

        internal void Report() => playback.Report(log, peer);

        internal void Destroy()
        {
            Report();
            log?.Log("speaker_stop", peer);
            if (source) UnityEngine.Object.Destroy(source.gameObject);
            if (carrier) UnityEngine.Object.Destroy(carrier);
        }
    }
}
