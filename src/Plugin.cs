using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using BepInEx;
using BepInEx.Configuration;
using Steamworks;
using UnityEngine;

namespace SaltyProximityVoiceChat
{
    // Keep the original GUID so BepInEx reuses existing client and server settings.
    [BepInPlugin("salty.proximitychat", "SaltyProximityVoiceChat", Release.Version)]
    public sealed partial class Plugin : BaseUnityPlugin
    {
        const int Channel = 27413;
        const int MaxPacket = 256;
        readonly ServerRules rules = new ServerRules();
        readonly VoicePoint listener = new VoicePoint();
        ZNet world;
        bool dedicated;
        float EffectiveRadius => rules.Limit(radius);
        sealed class Peer
        {
            internal Player Player;
            internal ZDOID Character;
            internal readonly VoicePoint Point = new VoicePoint();
            internal byte Presence;
            internal SteamNetworkingIdentity Identity;
            internal string Name;
            internal Speaker Speaker, Call;
            internal readonly IncomingShout Window = new IncomingShout();
            internal Vector3 Origin;
            internal Vector3 Mouth => Point.Available ? Point.Head : Origin;
            internal float ReadyUntil, HelloAt, Gain, LastVoice, LastCall;
            internal int Range = VoiceRange.LegacyMaximum;
            internal Vector3? PublicPosition;
            internal bool Found;
            internal int Id, State = -1;
            internal float Distance;
            internal ConfigEntry<float> Level;
            internal ConfigEntry<bool> Muted;
            internal float LevelGain => Muted.Value ? 0 : Mathf.Clamp(Level.Value, 0, 2);
            internal float Mix => Gain * LevelGain;
            internal float UpdateRange(float local, float near, float now)
            {
                float range = Mathf.Min(local, Range);
                Gain = Point.CanTalk(now) ? Acoustics.Falloff(Distance, Mathf.Min(near, range - 1), range) : 0;
                return range;
            }
            internal void Silence() { Speaker?.Destroy(); Speaker = null; }
            internal void StopCall() { Call?.Destroy(); Call = null; }
        }

        readonly Dictionary<ulong, Peer> peers = new Dictionary<ulong, Peer>();
        readonly List<ulong> removed = new List<ulong>();
        readonly byte[] outgoing = new byte[MaxPacket], incoming = new byte[MaxPacket];
        readonly IntPtr[] messages = new IntPtr[128];
        Callback<SteamNetworkingMessagesSessionRequest_t> request;
        MicrophoneInput mic;
        IntPtr memory;
        KeyCode key;
        string device;
        float radius, volume, scanAt, retryAt, errorAt;
        int buffer, seq, listeners, worldListeners;
        readonly ShoutWindow shout = new ShoutWindow();
        bool micShouting;
        bool held;
        Diagnostics log;
        int nextId, lastInput = -1, lastListeners = -1, previousGc;
        float sampleAt;
        long lastUpdate;
        string state;
        bool reportedFailure, noNetworkStats, noSteamClock;

        void Awake()
        {
            // BepInEx can load before the first ZNet instance exists.
            dedicated = Application.isBatchMode || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null ||
                Application.dataPath.EndsWith("/valheim_server_Data", StringComparison.OrdinalIgnoreCase) ||
                (ZNet.instance && ZNet.instance.IsDedicated());
            if (dedicated)
            {
                rules.Configure(Config.Bind("Server", "MaxRadius", VoiceRange.Maximum, "Maximum talking distance in metres (3-240)").Value,
                    Config.Bind("Server", "AllowShout", true, "Allow world-wide calls").Value);
                Logger.LogInfo($"Dedicated server: MaxRadius={rules.Radius}, AllowShout={rules.AllowShout}. Voice stays peer-to-peer.");
                return;
            }
            StartClient();
        }

        void StartClient()
        {
            BindOptions();
            outgoing[0] = 83; outgoing[1] = 80; outgoing[2] = 67;
            if (Config.Bind("Diagnostics", "Enabled", true, "Write local voice performance logs (no audio)").Value)
            {
                try
                {
                    log = new Diagnostics(Path.Combine(Paths.BepInExRootPath, "SaltyProximityVoiceChatLogs"));
                    AudioSettings.GetDSPBufferSize(out int length, out int blocks);
                    log.Log("config", 0, (int)(radius * 100), (int)(volume * 100), buffer, AudioSettings.outputSampleRate,
                        length, blocks, Release.Version + "/" + Application.unityVersion + "/" + Application.platform + "/" + key);
                    log.Log("output", detail: AudioSettings.speakerMode.ToString());
                    Logger.LogInfo("Voice diagnostics: " + log.DirectoryPath);
                }
                catch (Exception ex) { Logger.LogWarning("Diagnostics: " + ex.Message); log?.Dispose(); log = null; }
            }
        }

        void SetState(string value)
        {
            if (state == value) return;
            state = value;
            log?.Log("state", detail: value);
        }

        void Update()
        {
            float now = Time.realtimeSinceStartup;
            if (dedicated)
            {
                if (now < retryAt) return;
                try { rules.Host(ZNet.instance, now); }
                catch (Exception ex) { Logger.LogWarning(ex); retryAt = now + 5; }
                return;
            }
            UpdateClient(now);
        }

        void UpdateClient(float now)
        {
            if (!reportedFailure && log?.Failure != null)
            {
                Logger.LogWarning("Voice diagnostics stopped: " + log.Failure);
                reportedFailure = true;
            }
            if (now < retryAt) return;
            long start = Diagnostics.Tick;
            string stage = "init";
            try
            {
                var net = ZNet.instance;
                if (request != null && world != net) Cleanup();
                rules.Connect(net && !net.IsServer() ? net.GetServerPeer()?.m_rpc : null, now);
                var me = Player.m_localPlayer;
                var game = Game.instance;
                bool connected = net && game && !game.IsShuttingDown() && ZNet.GetConnectionStatus() == ZNet.ConnectionStatus.Connected;
                bool waiting = connected && game.WaitingForRespawn();
                bool wasDead = listener.Grave;
                if (!connected || !SteamManager.Initialized || !listener.Local(me, waiting))
                {
                    SetState(!connected ? "no_world" : !SteamManager.Initialized ? "no_steam" : "no_player");
                    Cleanup();
                    return;
                }
                if (request == null)
                {
                    world = net;
                    request = Callback<SteamNetworkingMessagesSessionRequest_t>.Create(OnSession);
                    memory = Marshal.AllocHGlobal(MaxPacket);
                    mic = new MicrophoneInput(log);
                    try { mic.LoadFilter(Path.GetDirectoryName(Info.Location)); }
                    catch (Exception ex)
                    {
                        Logger.LogWarning("RNNoise unavailable; using built-in filter. " + ex.Message);
                        log?.Error("rnnoise_load", ex);
                    }
                    previousGc = GC.CollectionCount(0);
                    log?.Log("devices", a: Microphone.devices.Length);
                    Logger.LogInfo("Steam voice ready. Inputs: " + string.Join(", ", Microphone.devices));
                }
                SetState(listener.Grave ? "grave" : "active");
                if (wasDead && !listener.Grave)
                {
                    // Never carry buffered speech across the teleport to a bed.
                    mic.Stop();
                    switched = false;
                    shout.Stop();
                    scanAt = 0;
                    foreach (var peer in peers.Values)
                    {
                        peer.Silence(); peer.StopCall(); peer.HelloAt = 0;
                        peer.Point.Confirm(Wire.Hello, now);
                    }
                }
                stage = "scan";
                HandleKeys();
                bool sample = log != null && now >= sampleAt;
                if (sample)
                {
                    sampleAt = now + 1;
                    monitor?.Report();
                    int gc = GC.CollectionCount(0);
                    log.Log("game", 0, ZNet.instance.GetPlayerList().Count, Player.GetAllPlayers().Count,
                        peers.Count, gc - previousGc, GC.GetTotalMemory(false), AudioSettings.outputSampleRate);
                    previousGc = gc;
                }
                if (now >= scanAt) { Scan(me); scanAt = now + .25f; }
                stage = "peers";
                listeners = worldListeners = 0;
                foreach (var peer in peers.Values)
                {
                    peer.Point.Remote(peer.Player, waiting, now, peer.PublicPosition);
                    float distance = peer.Point.Available ? Vector3.Distance(listener.Position, peer.Point.Position) : float.PositiveInfinity;
                    peer.Distance = distance;
                    float range = peer.UpdateRange(EffectiveRadius, fullRange, now);
                    byte presence = Wire.Presence(listener.Grave, peer.Point.Grave, distance < range);
                    if (now >= peer.HelloAt || presence != peer.Presence)
                    {
                        peer.Presence = outgoing[3] = presence;
                        int advertised = Mathf.RoundToInt(EffectiveRadius);
                        // Pre-0.11 peers reject the whole hello above 60 m. Send
                        // them a compatible presence before the full range.
                        if (advertised > VoiceRange.LegacyMaximum && peer.Range <= VoiceRange.LegacyMaximum)
                        {
                            outgoing[4] = VoiceRange.LegacyMaximum;
                            Marshal.Copy(outgoing, 0, memory, Wire.HelloSize);
                            Send(peer, Wire.HelloSize);
                        }
                        outgoing[4] = (byte)advertised;
                        Marshal.Copy(outgoing, 0, memory, Wire.HelloSize);
                        Send(peer, Wire.HelloSize);
                        peer.HelloAt = now + (presence != Wire.Hello ? .4f : peer.ReadyUntil > now ? 3 : 1);
                    }
                    bool silent = peer.LevelGain <= 0 || deaf || volume == 0;
                    if (silent || now - peer.LastVoice > 1) peer.Silence();
                    else if (peer.Gain <= 0) peer.Speaker?.FadeOut();
                    else peer.Speaker?.Move(listener, peer.Point, range, peer.Mix * volume, walls, reverb, wallStrength, roomMix);
                    if (silent || !rules.AllowShout || now - peer.LastCall > 2.5f) peer.StopCall();
                    else if (peer.Call != null) peer.Call.MoveShout(listener.Head, peer.Mouth, peer.LevelGain * volume);
                    if (peer.ReadyUntil > now)
                    {
                        worldListeners++;
                        if (peer.Gain > 0) listeners++;
                    }
                    if (log != null)
                    {
                        int flags = (peer.Gain > 0 ? 1 : 0) | (peer.ReadyUntil > now ? 2 : 0);
                        if (sample || flags != peer.State)
                            log.Log("peer", peer.Id, flags, float.IsInfinity(distance) ? -1 : (int)(distance * 100), (int)(peer.Mix * volume * 1000), (int)(range * 100));
                        peer.State = flags;
                        if (sample)
                        {
                            peer.Speaker?.Report();
                            peer.Call?.Report();
                            if (!noNetworkStats && (distance < radius + 10 || peer.Call != null || shout.Active)) NetworkStats(peer);
                        }
                    }
                }
                long rx = Diagnostics.Tick;
                stage = "receive";
                Receive(now);
                long input = Diagnostics.Tick;
                stage = "ptt";
                int bits = (Input.GetKey(key) ? 1 : 0) | (Application.isFocused ? 2 : 0) |
                    (Console.IsVisible() ? 4 : 0) | (Chat.instance && Chat.instance.HasFocus() ? 8 : 0);
                bool allowed = (bits & 14) == 2 && !optionsOpen && !Menu.IsVisible();
                if (!allowed || muted || listeners == 0) switched = false;
                else if (mode == Mode.Toggle && Input.GetKeyDown(key)) switched = !switched;
                bool wasShouting = shout.Active;
                bool calling = shout.Update(now, ShoutPressed(), shoutKey.Value != KeyCode.None && Input.GetKeyDown(shoutKey.Value),
                    rules.AllowShout && allowed && !muted && !uiFault && !testing && worldListeners > 0 && now >= micRetry);
                if (calling != wasShouting) log?.Log(calling ? "shout_start" : "shout_stop", 0, worldListeners, shout.Frames);
                held = calling || Speech.WantsMic(mode, (bits & 1) != 0, switched, allowed, muted || (uiFault && mode != Mode.Hold), listeners);
                if (bits != lastInput || lastListeners != listeners)
                    log?.Log("ptt", 0, bits, listeners, held ? 1 : 0);
                lastInput = bits;
                lastListeners = listeners;
                stage = "mic";
                UpdateMic(now);
                log?.Log("update", 0, lastUpdate == 0 ? 0 : Diagnostics.Us(start - lastUpdate), Diagnostics.Since(start),
                    Diagnostics.Us(rx - start), Diagnostics.Us(input - rx), Diagnostics.Since(input), mic.Active ? 1 : 0);
                lastUpdate = start;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                log?.Error(stage, ex);
                SetState("retry_5s");
                Cleanup();
                retryAt = now + 5;
            }
        }

        bool ShoutPressed()
        {
            if (shoutKey.Value == KeyCode.None || !Input.GetKey(shoutKey.Value) || !Application.isFocused) return false;
            var me = Player.m_localPlayer;
            return (listener.Grave || (me && !me.InCutscene() && !me.IsTeleporting())) && !InventoryGui.IsVisible() && !Console.IsVisible() &&
                !(Chat.instance && Chat.instance.HasFocus()) && !Minimap.IsOpen() && !TextInput.IsVisible() &&
                !StoreGui.IsVisible() && !(TextViewer.instance && TextViewer.instance.IsVisible()) &&
                !PlayerCustomizaton.IsBarberGuiVisible() && !(Hud.instance && Hud.instance.m_buildUi && Hud.instance.m_buildUi.SearchFieldFocused);
        }

        void NetworkStats(Peer peer)
        {
            try
            {
                var connection = SteamNetworkingMessages.GetSessionConnectionInfo(ref peer.Identity, out var info, out var stats);
                log.Log("steam", peer.Id, (int)connection, stats.m_nPing, stats.m_usecQueueTime.m_SteamNetworkingMicroseconds,
                    stats.m_cbPendingUnreliable, (int)(stats.m_flConnectionQualityLocal * 1000), (int)(stats.m_flConnectionQualityRemote * 1000));
                log.Log("transport", peer.Id, info.m_nFlags, info.m_eEndReason, (int)stats.m_flOutBytesPerSec,
                    (int)stats.m_flInBytesPerSec, stats.m_nSendRateBytesPerSecond);
            }
            catch (Exception ex) { noNetworkStats = true; log.Error("stats", ex, peer.Id); }
        }

        void Scan(Player me)
        {
            int noCharacter = 0, notSteam = 0, unloaded = 0;
            foreach (var peer in peers.Values) peer.Found = false;
            foreach (var info in ZNet.instance.GetPlayerList())
            {
                var user = info.m_userInfo.m_id;
                if (!string.Equals(user.m_platform.ToString(), "Steam", StringComparison.OrdinalIgnoreCase)
                    || !user.TryParseAsUInt64(out ulong id) || id == 0) { notSteam++; continue; }
                if (id == SteamUser.GetSteamID().m_SteamID) continue;
                peers.TryGetValue(id, out var peer);
                if (info.m_characterID == ZDOID.None)
                {
                    noCharacter++;
                    // A connected player loses the character ID while respawning.
                    // Keep only an observed death, never a generic missing avatar.
                    if (peer != null && peer.Point.Grave)
                    {
                        peer.Found = true;
                        peer.Player = null;
                        peer.PublicPosition = null;
                    }
                    continue;
                }
                if (peer == null)
                {
                    peer = new Peer { Id = ++nextId, Name = info.m_name,
                        Level = Config.Bind("Players", "Volume_" + id, 1f, "Individual playback volume"),
                        Muted = Config.Bind("Players", "Muted_" + id, false, "Mute this player") };
                    peer.Identity.SetSteamID64(id);
                    peers.Add(id, peer);
                    rosterVersion++;
                    log?.Log("join", peer.Id);
                }
                if (peer.Character != info.m_characterID)
                {
                    peer.Character = info.m_characterID;
                    peer.Point.Reset();
                    peer.Silence(); peer.StopCall();
                }
                peer.Found = true;
                peer.PublicPosition = info.m_publicPosition ? info.m_position : (Vector3?)null;
                peer.Player = null;
                unloaded++;
                foreach (var player in Player.GetAllPlayers())
                {
                    if (!player || player == me || player.GetZDOID() != info.m_characterID) continue;
                    peer.Player = player;
                    unloaded--;
                    break;
                }
            }
            removed.Clear();
            foreach (var item in peers) if (!item.Value.Found) removed.Add(item.Key);
            foreach (var id in removed) { Close(peers[id]); peers.Remove(id); }
            log?.Log("scan", 0, peers.Count, noCharacter, notSteam, unloaded);
        }

        void OnSession(SteamNetworkingMessagesSessionRequest_t e)
        {
            if (peers.TryGetValue(e.m_identityRemote.GetSteamID64(), out var peer))
            {
                bool ok = SteamNetworkingMessages.AcceptSessionWithUser(ref e.m_identityRemote);
                log?.Log("session", peer.Id, ok ? 1 : 0);
            }
            else log?.Log("unknown_session");
        }

        void Broadcast(int size)
        {
            if (testing)
            {
                if (monitor == null) monitor = new Speaker(buffer, log, 0, true);
                outgoing[4] = (byte)testSeq;
                outgoing[5] = (byte)(testSeq++ >> 8);
                monitor.Receive(outgoing, size, Time.realtimeSinceStartup);
                return;
            }
            if (!held || optionsOpen || muted) return;
            float now = Time.realtimeSinceStartup;
            if (micShouting)
            {
                if (!shout.TakeFrame(now)) return;
                var mouth = listener.Head;
                Wire.Write(outgoing, 6, shout.Frames - 1);
                Wire.Position(outgoing, 8, mouth.x);
                Wire.Position(outgoing, 10, mouth.y);
                Wire.Position(outgoing, 12, mouth.z);
            }
            outgoing[3] = micShouting ? Wire.Shout : Wire.Local;
            Wire.Write(outgoing, 4, seq++);
            Marshal.Copy(outgoing, 0, memory, size);
            foreach (var peer in peers.Values)
                if (Wire.InRange(micShouting, peer.Gain, peer.ReadyUntil, now)) Send(peer, size);
        }

        void Send(Peer peer, int size)
        {
            bool hello = Wire.IsHello(outgoing[3]);
            int flags = hello ? Constants.k_nSteamNetworkingSend_UnreliableNoNagle : Constants.k_nSteamNetworkingSend_UnreliableNoDelay;
            long start = Diagnostics.Tick;
            var result = SteamNetworkingMessages.SendMessageToUser(ref peer.Identity, memory, (uint)size,
                flags | Constants.k_nSteamNetworkingSend_AutoRestartBrokenSession, Channel);
            log?.Log(hello ? "hello_tx" : "tx", peer.Id, hello ? -1 : (seq - 1) & 65535,
                size, (int)result, Diagnostics.Since(start), outgoing[3] == Wire.Shout ? 1 : 0);
            if (result != EResult.k_EResultOK && Time.realtimeSinceStartup >= errorAt)
            {
                Logger.LogWarning("Steam voice send: " + result);
                errorAt = Time.realtimeSinceStartup + 5;
            }
        }

        void Receive(float now)
        {
            int count = SteamNetworkingMessages.ReceiveMessagesOnChannel(Channel, messages, messages.Length);
            if (count != 0) log?.Log("batch", a: count);
            for (int i = 0; i < count; i++)
            {
                int peerId = 0;
                try
                {
                    var msg = SteamNetworkingMessage_t.FromIntPtr(messages[i]);
                    int size = msg.m_cbSize;
                    if (size < 4 || size > MaxPacket) { log?.Log("bad_size", a: size); continue; }
                    if (!peers.TryGetValue(msg.m_identityPeer.GetSteamID64(), out var peer)) { log?.Log("unknown_peer"); continue; }
                    peerId = peer.Id;
                    Marshal.Copy(msg.m_pData, incoming, 0, size);
                    if (!Wire.Valid(incoming, size))
                    { log?.Log("bad_header", peer.Id); continue; }
                    if (Wire.IsHello(incoming[3]))
                    {
                        log?.Log("hello_rx", peer.Id, incoming[4]);
                        peer.Point.Confirm(incoming[3], now);
                        peer.Range = incoming[4];
                        peer.UpdateRange(EffectiveRadius, fullRange, now);
                        peer.ReadyUntil = now + 8;
                        continue;
                    }
                    bool call = incoming[3] == Wire.Shout;
                    if (log != null)
                    {
                        long received = msg.m_usecTimeReceived.m_SteamNetworkingMicroseconds;
                        long wait = -1;
                        if (!noSteamClock)
                        {
                            try { wait = SteamNetworkingUtils.GetLocalTimestamp().m_SteamNetworkingMicroseconds - received; }
                            catch (Exception ex) { noSteamClock = true; log.Error("steam_clock", ex, peer.Id); }
                        }
                        log.Log("rx", peer.Id, Wire.Read(incoming, 4), size, wait, received, call ? 1 : 0);
                    }
                    if (!Wire.InRange(call, peer.Gain, peer.ReadyUntil, now) || peer.LevelGain <= 0 || volume == 0 || deaf)
                    {
                        log?.Log("filtered", peer.Id, detail: !call && peer.Gain <= 0 ? "distance" : peer.ReadyUntil <= now ? "handshake" : deaf || peer.Muted.Value ? "mute" : "volume");
                        continue;
                    }
                    if (call)
                    {
                        if (!rules.AllowShout) { log?.Log("filtered", peer.Id, detail: "server_shout_disabled"); continue; }
                        if (!peer.Window.Accept(now, Wire.Read(incoming, 4), Wire.Read(incoming, 6)))
                        { log?.Log("filtered", peer.Id, detail: "shout_limit"); continue; }
                        peer.Origin = new Vector3(Wire.Position(incoming, 8), Wire.Position(incoming, 10), Wire.Position(incoming, 12));
                        if (peer.Call == null)
                        {
                            peer.Call = new Speaker(buffer, log, peer.Id, shout: true);
                            peer.Call.MoveShout(listener.Head, peer.Mouth, peer.LevelGain * volume);
                            log?.Log("shout_rx", peer.Id, peer.Player ? 1 : 0);
                        }
                        peer.LastCall = now;
                        peer.Call.Receive(incoming, size, now, Wire.ShoutSize);
                        continue;
                    }
                    if (peer.Speaker == null)
                    {
                        long start = Diagnostics.Tick;
                        peer.Speaker = new Speaker(buffer, log, peer.Id);
                        log?.Log("speaker_start", peer.Id, Diagnostics.Since(start));
                        peer.Speaker.Move(listener, peer.Point, Mathf.Min(EffectiveRadius, peer.Range), peer.Mix * volume, walls, reverb, wallStrength, roomMix);
                    }
                    peer.LastVoice = now;
                    peer.Speaker.Receive(incoming, size, now);
                }
                catch (Exception ex)
                {
                    log?.Error("packet", ex, peerId);
                    if (now >= errorAt) { Logger.LogWarning(ex); errorAt = now + 5; }
                }
                finally { SteamNetworkingMessage_t.Release(messages[i]); }
            }
        }

        void Close(Peer peer)
        {
            rosterVersion++;
            if (badges.TryGetValue(peer.Id, out var badge))
            {
                if (badge) Destroy(badge.gameObject);
                badges.Remove(peer.Id);
            }
            peer.Silence();
            peer.StopCall();
            log?.Log("leave", peer.Id);
            if (SteamManager.Initialized) SteamNetworkingMessages.CloseChannelWithUser(ref peer.Identity, Channel);
        }

        void OnDisable()
        {
            rules.Stop();
            if (dedicated) return;
            SetState("disabled");
            Cleanup();
        }
        void OnDestroy()
        {
            log?.Dispose();
            if (!reportedFailure && log?.Failure != null) Logger.LogWarning(log.Failure);
        }
        void Cleanup()
        {
            world = null;
            listener.Reset();
            scanAt = 0;
            if (optionsOpen || uiRoot) DestroyUI();
            switched = false;
            shout.Stop();
            held = false;
            lastInput = -1;
            lastUpdate = 0;
            mic?.Stop();
            ReleaseFocus();
            mic?.Filter?.Dispose();
            mic = null;
            request?.Dispose();
            request = null;
            if (memory != IntPtr.Zero) Marshal.FreeHGlobal(memory);
            memory = IntPtr.Zero;
            foreach (var peer in peers.Values) Close(peer);
            peers.Clear();
        }
    }
}
