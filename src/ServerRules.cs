using System;
using System.Collections.Generic;

namespace SaltyProximityVoiceChat
{
    // Only the two settings below go through the game's authenticated server
    // connection. Voice data continues to travel directly between Steam players.
    internal sealed class ServerRules
    {
        // These are wire identifiers shared with 0.7.0, independent of the display name.
        const string Request = "SaltyProximityChat.RequestRules.v1";
        const string Reply = "SaltyProximityChat.Rules.v1";
        readonly Dictionary<ZRpc, float> clients = new Dictionary<ZRpc, float>();
        readonly List<ZRpc> stale = new List<ZRpc>();
        ZRpc server;
        float retry, nextScan;
        int attempts;
        internal int Radius { get; private set; } = 60;
        internal bool AllowShout { get; private set; } = true;
        internal bool Received { get; private set; }
        internal float Limit(float local) => Math.Min(local, Radius);

        internal void Configure(int radius, bool shout)
        {
            Radius = Math.Max(3, Math.Min(radius, 60));
            AllowShout = shout;
        }

        internal void Host(ZNet net, float now)
        {
            if (now < nextScan) return;
            nextScan = now + .25f;
            stale.Clear();
            foreach (var rpc in clients.Keys) stale.Add(rpc);
            if (net != null && net.IsServer())
                foreach (var peer in net.GetPeers())
                {
                    var rpc = peer.m_rpc;
                    if (rpc == null || !peer.IsReady()) continue;
                    stale.Remove(rpc);
                    if (clients.ContainsKey(rpc)) continue;
                    rpc.Register<int>(Request, Respond);
                    clients.Add(rpc, 0);
                }
            foreach (var rpc in stale)
            {
                rpc.Unregister(Request);
                clients.Remove(rpc);
            }
        }

        void Respond(ZRpc rpc, int version)
        {
            float now = UnityEngine.Time.realtimeSinceStartup;
            if (version != 1 || !clients.TryGetValue(rpc, out var after) || now < after) return;
            clients[rpc] = now + 1;
            rpc.Invoke(Reply, Radius, AllowShout ? 1 : 0);
        }

        internal void Connect(ZRpc rpc, float now)
        {
            if (rpc != server)
            {
                server?.Unregister(Reply);
                server = rpc;
                Configure(60, true);
                Received = false;
                attempts = 0;
                retry = now;
                server?.Register<int, int>(Reply, Apply);
            }
            // Unmodified servers ignore unknown RPCs. Retry if the first request
            // preceded server registration, then leave ordinary P2P untouched.
            if (server == null || Received || attempts >= 3 || now < retry) return;
            attempts++;
            retry = now + 2;
            server.Invoke(Request, 1);
        }

        void Apply(ZRpc rpc, int radius, int shout)
        {
            if (rpc != server || radius < 3 || radius > 60 || (shout != 0 && shout != 1)) return;
            Configure(radius, shout == 1);
            Received = true;
        }

        internal void Stop()
        {
            Connect(null, 0);
            foreach (var rpc in clients.Keys) rpc.Unregister(Request);
            clients.Clear();
            stale.Clear();
            nextScan = 0;
        }
    }
}
