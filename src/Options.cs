using System;
using System.IO;
using BepInEx.Configuration;
using UnityEngine;

namespace SaltyProximityVoiceChat
{
    public sealed partial class Plugin
    {
        ConfigEntry<KeyCode> talkKey, menuKey, muteKey, deafKey, shoutKey;
        ConfigEntry<string> selectedDevice;
        ConfigEntry<Mode> transmit;
        ConfigEntry<float> rangeSetting, fullSetting, volumeSetting, gainSetting, thresholdSetting;
        ConfigEntry<float> wallStrengthSetting, roomMixSetting;
        ConfigEntry<int> bufferSetting, tailSetting, suppressionSetting, textSizeSetting;
        int suppression, textSize;
        ConfigEntry<bool> neuralSetting;
        ConfigEntry<bool> focusSetting;
        ConfigEntry<int> strictSetting;
        bool focusEnabled, enrolling, previewFocus, focusFailed;
        int strictness;
        VoiceFocus focus;
        string FocusDirectory => Path.Combine(Path.GetDirectoryName(Info.Location), "Focus");
        string ProfilePath => Path.Combine(BepInEx.Paths.BepInExRootPath, "SaltyVoicePrivate", FocusModel.ProfileName);
        bool neural;
        ConfigEntry<bool> wallSetting, reverbSetting, hudSetting, markerSetting, muteSetting, deafSetting, autoLevelSetting;
        Mode mode;
        float fullRange, gain, threshold, micRetry;
        float wallStrength, roomMix;
        int tail, testSeq, binding = -1, bindFrame;
        bool muted, deaf, switched, testing, walls, reverb, showHud, markers, optionsOpen;
        bool openedMenu, micFailed, autoLevel;
        Speaker monitor;
        string[] devices = Array.Empty<string>();
        ConfigEntry<KeyCode>[] keys;
        string noteKey;
        float calibratedThreshold;

        void BindOptions()
        {
            talkKey = Config.Bind("Voice", "PushToTalk", KeyCode.V, "Talk or toggle");
            menuKey = Config.Bind("Controls", "Options", KeyCode.F8, "Open voice settings");
            muteKey = Config.Bind("Controls", "Mute", KeyCode.F9, "Mute your microphone");
            deafKey = Config.Bind("Controls", "Deafen", KeyCode.F10, "Mute incoming audio");
            shoutKey = Config.Bind("Controls", "Shout", KeyCode.B, "Hold to call all players for up to 10 seconds, once a minute");
            keys = new[] { talkKey, menuKey, muteKey, deafKey, shoutKey };
            for (int i = 0; i < keys.Length - 1; i++)
                if (keys[i].Value == shoutKey.Value) shoutKey.Value = KeyCode.None;
            selectedDevice = Config.Bind("Voice", "Microphone", "", "Blank uses the default input");
            transmit = Config.Bind("Voice", "Mode", Mode.Open, "Hold, Toggle, Voice, Open (automatically transmits to nearby listeners)");
            rangeSetting = Config.Bind("Voice", "Radius", VoiceRange.Default, "Metres, 3 to 240");
            fullSetting = Config.Bind("Voice", "FullVolumeMeters", 3f, "Distance before attenuation");
            volumeSetting = Config.Bind("Voice", "Volume", 1f, "Incoming volume, 0 to 3");
            bufferSetting = Config.Bind("Voice", "BufferMs", 30, "10 to 80 ms, steps of 10");
            gainSetting = Config.Bind("Voice", "Gain", 4f, "Input multiplier");
            autoLevelSetting = Config.Bind("Voice", "AutoLevel", true, "Lift soft speech and control microphone peaks before encoding");
            suppressionSetting = Config.Bind("Voice", "NoiseSuppression", 60, "Microphone noise reduction, 0 (off) to 100 percent");
            if (FocusModel.HasNeuralFilter)
            {
                neuralSetting = Config.Bind("Voice", "RNNoise", true, "Use local RNNoise (20 ms) instead of the spectral filter (5 ms)");
                neural = neuralSetting.Value;
            }
            focusSetting = Config.Bind("Voice", "VoiceIsolation", false, "Experimental local voice isolation. Requires a personal profile in F8.");
            strictSetting = Config.Bind("Voice", "VoiceStrictness", 60, "Speaker verification, 0 (most permissive) to 100 percent");
            focusEnabled = focusSetting.Value;
            strictness = Mathf.Clamp(strictSetting.Value, 0, 100);
            textSizeSetting = Config.Bind("Voice", "TextSize", 100, "Voice UI text size in percent, 90 to 120");
            thresholdSetting = Config.Bind("Voice", "ThresholdDb", -41f, "Activation threshold, dBFS");
            tailSetting = Config.Bind("Voice", "TailMs", 250, "Voice activation release");
            wallSetting = Config.Bind("Voice", "Walls", true, "Muffle through solid objects");
            reverbSetting = Config.Bind("Voice", "Reverb", true, "Room and dungeon reflections");
            wallStrengthSetting = Config.Bind("Voice", "WallStrength", 1f, "Occlusion strength from 0 to 1");
            roomMixSetting = Config.Bind("Voice", "RoomMix", .8f, "Reflection strength from 0 to 1");
            hudSetting = Config.Bind("Voice", "Hud", true, "Microphone status");
            markerSetting = Config.Bind("Voice", "Markers", true, "Speaker markers");
            muteSetting = Config.Bind("Voice", "SelfMute", false, "Disable transmission");
            deafSetting = Config.Bind("Voice", "Deafen", false, "Silence incoming speech");
            key = talkKey.Value;
            device = selectedDevice.Value;
            mode = transmit.Value;
            radius = Mathf.Clamp(rangeSetting.Value, VoiceRange.Minimum, VoiceRange.Maximum);
            fullRange = Mathf.Clamp(fullSetting.Value, 0, radius - 1);
            volume = Mathf.Clamp(volumeSetting.Value, 0, 3);
            autoLevel = autoLevelSetting.Value;
            suppression = Mathf.Clamp(suppressionSetting.Value, 0, 100);
            textSize = Mathf.Clamp(textSizeSetting.Value, 90, 120);
            buffer = Mathf.Clamp(bufferSetting.Value, 10, 80);
            gain = Mathf.Clamp(gainSetting.Value, .1f, 4);
            threshold = Mathf.Clamp(thresholdSetting.Value, -65, -10);
            tail = Mathf.Clamp(tailSetting.Value, 50, 1000);
            walls = wallSetting.Value; reverb = reverbSetting.Value;
            wallStrength = Mathf.Clamp01(wallStrengthSetting.Value);
            roomMix = Mathf.Clamp01(roomMixSetting.Value);
            showHud = hudSetting.Value; markers = markerSetting.Value;
            muted = muteSetting.Value; deaf = deafSetting.Value;
        }

        void SaveOptions()
        {
            bool auto = Config.SaveOnConfigSet;
            try
            {
                Config.SaveOnConfigSet = false;
                selectedDevice.Value = device; transmit.Value = mode;
                rangeSetting.Value = radius; fullSetting.Value = fullRange;
                volumeSetting.Value = volume; gainSetting.Value = gain;
                autoLevelSetting.Value = autoLevel;
                suppressionSetting.Value = suppression; textSizeSetting.Value = textSize;
                if (neuralSetting != null) neuralSetting.Value = neural;
                focusSetting.Value = focusEnabled; strictSetting.Value = strictness;
                bufferSetting.Value = buffer; thresholdSetting.Value = threshold; tailSetting.Value = tail;
                wallSetting.Value = walls; reverbSetting.Value = reverb;
                wallStrengthSetting.Value = wallStrength; roomMixSetting.Value = roomMix;
                hudSetting.Value = showHud; markerSetting.Value = markers;
                Config.Save();
            }
            finally { Config.SaveOnConfigSet = auto; }
            log?.Log("options", 0, (int)mode, (int)(gain * 100), (int)threshold, tail, buffer, (int)radius);
            foreach (var peer in peers.Values) peer.HelloAt = 0;
        }

        void SetMute()
        {
            muted = muteSetting.Value = !muted;
            switched = false;
            StopTest();
        }

        void SetDeaf() => deaf = deafSetting.Value = !deaf;

        void HandleKeys()
        {
            if (optionsOpen && (!Menu.instance || !Menu.instance.m_root.gameObject.activeSelf))
            {
                CloseOptions();
                return;
            }
            if (!Application.isFocused) { if (testing) StopTest(); return; }
            if (Console.IsVisible() || (Chat.instance && Chat.instance.HasFocus())) return;
            if (binding >= 0)
            {
                if (Time.frameCount <= bindFrame || !Input.anyKeyDown) return;
                foreach (KeyCode candidate in Enum.GetValues(typeof(KeyCode)))
                {
                    if (candidate == KeyCode.None || candidate == KeyCode.Escape || !Input.GetKeyDown(candidate)) continue;
                    if (Array.Exists(keys, k => k.Value == candidate && k != keys[binding]))
                    { noteKey = "Conflict"; refreshAt = 0; return; }
                    keys[binding].Value = candidate;
                    key = talkKey.Value;
                    binding = -1; noteKey = null; refreshAt = 0;
                    return;
                }
                return;
            }
            if (Input.GetKeyDown(menuKey.Value))
            {
                if (optionsOpen) CloseOptions();
                else if (Menu.instance && !InventoryGui.IsVisible() && (!Menu.IsVisible() || CanShowShortcut())) OpenOptions();
                return;
            }
            if (Input.GetKeyDown(muteKey.Value)) SetMute();
            if (Input.GetKeyDown(deafKey.Value)) SetDeaf();
        }

        void StopTest()
        {
            previewFocus = false;
            if (mic?.Sample != null)
            {
                Array.Clear(mic.Sample.Recording, 0, mic.Sample.Recording.Length);
                mic.Sample = null;
            }
            if (testing) log?.Log("test_stop");
            if (mic != null) mic.Calibration = null;
            if (testing) mic?.Stop();
            testing = false;
            monitor?.Destroy();
            monitor = null;
        }

        void ReleaseFocus()
        {
            if (mic != null) mic.Focus = null;
            focus?.Dispose(); focus = null;
            enrolling = focusFailed = false;
        }

        void UpdateFocus()
        {
            if (focus?.Failure != null && !focusFailed)
            {
                log?.Error("focus", focus.Failure);
                bool rejected = enrolling && focus.Failure is InvalidDataException;
                StopTest(); mic.Stop(); ReleaseFocus();
                focusFailed = !rejected;
                noteKey = rejected ? "RetryVoice" : "FocusError";
            }
            if (enrolling && focus.Ready)
            {
                enrolling = false; noteKey = "VoiceReady";
                if (!focusEnabled) ReleaseFocus();
            }
            if (focusEnabled && !focusFailed && focus == null)
                focus = new VoiceFocus(FocusDirectory, ProfilePath);
            if (!focusEnabled && !enrolling && !previewFocus && focus != null) ReleaseFocus();
        }

        void UpdateMic(float now)
        {
            if (now < micRetry) return;
            try
            {
                UpdateFocus();
                if (!held && !testing) { mic.Stop(); return; }
                bool isolate = (focusEnabled || previewFocus) && mic.Sample == null && mic.Calibration == null;
                if (isolate && (focusFailed || enrolling || focus == null || !focus.Ready)) { mic.Stop(); return; }
                mic.Focus = isolate ? focus : null;
                mic.Strictness = strictness;
                if (testing && !mic.Active) log?.Log(mic.Calibration != null ? "calibration_start" : "test_start");
                mic.Gain = gain; mic.Threshold = threshold; mic.Tail = tail;
                mic.AutoLevel = autoLevel;
                mic.Suppression = suppression;
                mic.UseNeural = neural;
                bool call = shout.Active && !testing;
                mic.Gated = !call && mode == Mode.Voice;
                if (!mic.Active) mic.Start(device);
                else if (micShouting != call) mic.ChangeRoute();
                micShouting = call;
                mic.Pump(outgoing, call ? Wire.ShoutSize : Wire.LocalSize, Broadcast);
                if (mic.Sample?.Complete == true)
                {
                    var recording = mic.Sample.Recording;
                    mic.Sample = null;
                    StopTest(); ReleaseFocus();
                    focus = new VoiceFocus(FocusDirectory, ProfilePath, recording);
                    enrolling = true;
                }
                if (testing && tab == 1 && monitor != null)
                {
                    int step = PreviewStep;
                    monitor.Preview(step == 0 ? -1 : step == 2 ? 1 : 0, step == 3 ? 1 : 0,
                        reverb ? Acoustics.Reflections(false, true, 1, 3, roomMix) : 0);
                }
                micFailed = false;
                if (mic.Calibration?.Remaining == 0)
                {
                    threshold = mic.Calibration.Threshold();
                    StopTest();
                    calibratedThreshold = threshold;
                    noteKey = "Result";
                    BuildPage();
                }
            }
            catch (Exception ex)
            {
                // A missing input must not tear down the receive channel.
                if (mic.Sample != null) StopTest();
                micFailed = true;
                shout.Stop();
                micRetry = now + 2;
                log?.Error("mic", ex);
                Logger.LogWarning("Microphone retry: " + ex.Message);
                try { mic.Stop(); } catch (Exception stop) { log?.Error("mic_stop", stop); }
            }
        }
    }
}
