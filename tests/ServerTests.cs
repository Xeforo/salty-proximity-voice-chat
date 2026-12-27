using System;
using System.Collections.Generic;
using SaltyProximityVoiceChat;

// Paired game RPC endpoints, including the no-handler behaviour of vanilla Valheim.
class ZRpc
{
    internal ZRpc Remote;
    internal readonly Dictionary<string, Delegate> Handlers = new();
    internal int Sent;
    internal void Register<T>(string name, Action<ZRpc,T> fn) => Handlers.Add(name, fn);
    internal void Register<T,U>(string name, Action<ZRpc,T,U> fn) => Handlers.Add(name, fn);
    internal void Unregister(string name) => Handlers.Remove(name);
    internal void Invoke(string name, params object[] args)
    {
        Sent++;
        if (!Remote.Handlers.TryGetValue(name, out var fn)) return;
        var call = new List<object> { Remote };
        call.AddRange(args);
        fn.DynamicInvoke(call.ToArray());
    }
}

class ZNetPeer
{
    internal ZRpc m_rpc;
    internal bool Ready;
    internal bool IsReady() => Ready;
}

class ZNet
{
    internal readonly List<ZNetPeer> Peers = new();
    internal bool IsServer() => true;
    internal List<ZNetPeer> GetPeers() => Peers;
}

namespace UnityEngine { static class Time { internal static float realtimeSinceStartup; } }

static class ServerTests
{
    internal static void Run()
    {
        var host = new ServerRules();
        var client = new ServerRules();
        var net = new ZNet();
        var a = new ZRpc();
        var b = new ZRpc { Remote = a };
        a.Remote = b;
        var peer = new ZNetPeer { m_rpc = b };
        net.Peers.Add(peer);
        host.Configure(27, false);
        host.Host(net, 0);
        client.Connect(a, 0);
        if (client.Received || !client.AllowShout || client.Limit(55) != 55 || b.Sent != 0) throw new Exception("Not ready");
        peer.Ready = true;
        UnityEngine.Time.realtimeSinceStartup = 2;
        host.Host(net, 2);
        client.Connect(a, 2);
        if (!client.Received || client.AllowShout || client.Limit(55) != 27 || client.Limit(12) != 12) throw new Exception("Server rules");
        a.Invoke("SaltyProximityChat.RequestRules.v1", 1);
        if (b.Sent != 1) throw new Exception("Unbounded replies");
        b.Invoke("SaltyProximityChat.Rules.v1", 61, 1);
        b.Invoke("SaltyProximityChat.Rules.v1", 10, 2);
        if (client.AllowShout || client.Radius != 27) throw new Exception("Invalid server rules accepted");
        net.Peers.Clear();
        host.Host(net, 3);
        client.Connect(null, 3);
        if (a.Handlers.Count + b.Handlers.Count != 0 || !client.AllowShout || client.Received || client.Radius != 60)
            throw new Exception("Server rules leaked into other worlds");
        int sent = a.Sent;
        for (int i = 0; i < 30; i++) client.Connect(a, 4+i);
        if (a.Sent - sent != 3 || client.Received || !client.AllowShout) throw new Exception("Vanilla fallback");
        host.Configure(100, false);
        if (host.Radius != 60) throw new Exception("Upper radius");
        host.Configure(1, true);
        if (host.Radius != 3) throw new Exception("Lower radius");
        client.Stop(); host.Stop();
        if (a.Handlers.Count != 0) throw new Exception("Unregister");
        Console.WriteLine("OK: simulated dedicated server RPC, limits, retries, vanilla fallback and disconnect");
    }
}
