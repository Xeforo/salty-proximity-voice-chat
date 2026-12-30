using System;
using SaltyProximityVoiceChat;
using UnityEngine;

// Small game doubles for the period when Valheim destroys a character,
// clears its ZDO and streams in the bed's surroundings.
namespace UnityEngine
{
    readonly record struct Vector3(float x, float y, float z);
}

enum ZDOID { None, Character }
sealed class Player
{
    internal bool Dead, InLiquid;
    internal ZDOID Id = ZDOID.Character;
    internal Vector3 position;
    internal Player transform => this;
    internal ZDOID GetZDOID() => Id;
    internal bool IsDead() => Dead && Id != ZDOID.None;
    internal Vector3 GetCenterPoint() => position with { y = position.y + 1 };
    internal Vector3 GetHeadPoint() => position with { y = position.y + 1.7f };
    internal bool InWater() => InLiquid;
    internal float GetLiquidLevel() => 3;
    internal bool InInterior() => false;
    internal bool InShelter() => true;
    public static implicit operator bool(Player player) => player != null;
}

static class GraveTests
{
    static void Check(bool result, string scenario)
    {
        if (!result) throw new Exception(scenario);
    }

    internal static void Run()
    {
        var a = new VoicePoint(); var b = new VoicePoint();
        var seenA = new VoicePoint(); var seenB = new VoicePoint();
        var first = new Player { position = new Vector3(2, 0, 0), InLiquid = true };
        var other = new Player { position = new Vector3(7, 0, 0) };
        Check(!a.Local(null, true) && !a.Local(null, false), "Initial load opened microphone");
        Check(a.Local(first, false) && b.Local(other, false), "Live characters");
        seenA.Remote(first, false, 0); seenB.Remote(other, false, 0);
        seenB.Remote(null, false, .1f);
        Check(!seenB.Available, "Unloading a living peer created a grave");
        var mapPosition = new Vector3(205, 0, 0);
        seenB.Remote(null, false, .12f, mapPosition);
        Check(seenB.CanTalk(.12f) && !seenB.Grave && seenB.Position == mapPosition, "Missing public position at 205 m");
        seenB.Remote(null, false, .14f);
        Check(!seenB.Available, "Hidden map position remained available");
        seenB.Remote(other, false, .16f, mapPosition);
        Check(seenB.Position == other.position, "Map position overrode live player");
        seenB.Remote(other, false, .2f);
        first.Dead = true;
        Check(a.Local(first, false), "Death stopped local voice");
        seenA.Remote(first, false, 1);
        var grave = first.GetCenterPoint();
        seenA.Remote(null, false, 1.1f, mapPosition);
        Check(seenA.Grave && seenA.Head == grave, "A public map marker moved the grave");
        first.position = new Vector3(200, 0, 0);
        a.Local(first, false); seenA.Remote(first, false, 2);
        Check(a.Grave && seenA.Grave && a.Head == grave && seenA.Head == grave, "Grave followed moving body");
        Check(a.Submerged && a.Sheltered && !a.Interior, "Lost grave acoustics");
        bool Exchange(float now, float range)
        {
            var da = Math.Abs(a.Position.x - seenB.Position.x);
            var db = Math.Abs(b.Position.x - seenA.Position.x);
            seenA.Confirm(Wire.Presence(a.Grave, seenB.Grave, seenB.Available && da < range), now);
            seenB.Confirm(Wire.Presence(b.Grave, seenA.Grave, seenA.Available && db < range), now);
            return seenA.CanTalk(now) && seenB.CanTalk(now) &&
                Wire.InRange(false, Acoustics.Falloff(da, 2, range), now + 8, now) &&
                Wire.InRange(false, Acoustics.Falloff(db, 2, range), now + 8, now);
        }
        Check(Exchange(3, 60) && !Exchange(4, 5), "Radius boundary");
        Check(Exchange(10, 60), "Peer at grave");
        first.Id = ZDOID.None;
        Check(a.Local(first, true) && a.Local(null, true) && a.Head == grave, "Lost grave during respawn");
        for (int i = 1; i <= 25; i++)
        {
            float now = 10 + i * .4f;
            seenA.Remote(null, false, now); seenB.Remote(null, true, now);
            Check(Exchange(now, 60), "Loading near a distant bed broke conversation");
        }
        other.position = new Vector3(62, 0, 0); b.Local(other, false);
        Check(!Exchange(20.1f, 60) && !seenB.CanTalk(20.1f), "Leaving the grave did not revoke proximity");
        seenB.Confirm(Wire.ByGrave, 21); seenB.Remote(null, true, 21.1f);
        Check(seenB.CanTalk(21.1f), "Fresh confirmation ignored");
        seenB.Remote(null, true, 22.3f);
        Check(!seenA.CanTalk(22.3f) && !seenB.CanTalk(22.3f), "Stale voice survived heartbeat loss");
        other.position = new Vector3(7, 0, 0); other.Dead = true;
        b.Local(other, false); seenB.Remote(other, true, 23);
        Check(Exchange(23, 60) && b.Local(null, true), "Two nearby graves");
        seenA.Remote(null, true, 23.4f); seenB.Remote(null, true, 23.4f);
        Check(Exchange(23.4f, 60), "Simultaneous respawn wait");
        var respawn = new Player { position = new Vector3(800, 0, 0) };
        Check(a.Local(respawn, false) && !a.Grave && a.Head == respawn.GetHeadPoint(), "Respawn did not move listener");
        Check(!Exchange(23.5f, 60) && !seenA.CanTalk(23.5f), "Old grave remained audible after respawn");
        seenA.Reset(); seenA.Confirm(Wire.ByGrave, 24); seenA.Remote(null, true, 24);
        Check(!seenA.Available, "Unobserved peer supplied a position");
        b.Reset(); Check(!b.Local(null, true), "Grave leaked into next world");
        foreach (byte kind in new[]{Wire.AtGrave, Wire.ByGrave})
        {
            var hello = new byte[] {83,80,67,kind,60,0};
            Check(Wire.Valid(hello, 5) && !Wire.Valid(hello, 6), "Invalid grave presence length");
            hello[4] = 240; Check(Wire.Valid(hello, 5), "Extended grave radius");
            hello[4] = 241; Check(!Wire.Valid(hello, 5), "Invalid grave radius");
        }
        Console.WriteLine("OK: simulated grave conversation, range, character unload, expiry, two deaths, respawn and logout");
    }
}
