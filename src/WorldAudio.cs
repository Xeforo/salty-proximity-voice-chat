using UnityEngine;

namespace SaltyProximityVoiceChat
{
    // Physics is only accessed on the game thread. No per-query array allocation.
    internal sealed class WorldAudio
    {
        static int mask, terrain;
        readonly RaycastHit[] hits = new RaycastHit[16];
        readonly int[] bodies = new int[16];
        float nextProbe, nextLog, strength, level = 1, room;
        static int enclosureFrame = -1;
        static float enclosure, nextEnclosure;
        bool first = true, submerged;
        Vector3 bend, targetBend;
        int barriers, openings;
        internal float Cutoff { get; private set; } = 20000;
        internal float Room => room;
        internal float Gain => level;
        internal Vector3 Direction { get; private set; }
        internal bool Hidden => barriers > 0 && openings == 0;

        static float Material(Collider collider, WearNTear part)
        {
            if (collider.gameObject.layer == terrain) return .09f;
            if (!part) return .42f;
            switch (part.m_materialType)
            {
                case WearNTear.MaterialType.Wood: return .53f;
                case WearNTear.MaterialType.HardWood: return .44f;
                case WearNTear.MaterialType.Iron: return .32f;
                default: return .22f;
            }
        }

        float Transmission(Vector3 from, Vector3 direction, float distance, out Vector3 nearest)
        {
            int n = Physics.RaycastNonAlloc(from, direction, hits, distance, mask, QueryTriggerInteraction.Ignore);
            float through = 1, closest = distance;
            nearest = from;
            barriers = 0;
            for (int i = 0; i < n; i++)
            {
                var c = hits[i].collider;
                if (!c || c.GetComponentInParent<Character>()) continue;
                if (hits[i].distance < closest) { closest = hits[i].distance; nearest = hits[i].point; }
                var part = c.GetComponentInParent<WearNTear>();
                int id = part ? part.GetInstanceID() : c.GetInstanceID();
                int j = 0;
                while (j < barriers && bodies[j] != id) j++;
                if (j != barriers) continue;
                bodies[barriers++] = id;
                through *= Material(c, part);
            }
            return Mathf.Max(.055f, through);
        }

        // Share the listener's six short room probes across all nearby speakers.
        static float Enclosure(Vector3 ear, float now)
        {
            if (enclosureFrame == Time.frameCount || now < nextEnclosure) return enclosure;
            enclosureFrame = Time.frameCount;
            nextEnclosure = now + .25f;
            int surfaces = 0;
            for (int i = 0; i < 6; i++)
            {
                float angle = i * Mathf.PI / 3;
                var ray = new Vector3(Mathf.Cos(angle), .08f, Mathf.Sin(angle));
                if (Physics.Raycast(ear, ray, 10, mask, QueryTriggerInteraction.Ignore)) surfaces++;
            }
            enclosure = surfaces / 6f;
            return enclosure;
        }

        void Probe(Vector3 ear, Vector3 mouth, bool walls, float weight)
        {
            barriers = openings = 0;
            strength = 0;
            targetBend = Vector3.zero;
            float distance = Vector3.Distance(ear, mouth);
            if (mask == 0)
            {
                mask = LayerMask.GetMask("terrain", "piece", "static_solid", "Default", "Default_small", "vehicle", "viewblock");
                terrain = LayerMask.NameToLayer("terrain");
            }
            if (!walls || weight <= 0 || distance < .15f) return;
            Vector3 direction = (mouth - ear) / distance;
            float through = Transmission(ear, direction, distance, out var hit);
            if (barriers == 0) return;

            // Look for a short visible path around an edge or through a nearby opening.
            // Check both legs from the heads, so a waypoint inside a solid is rejected.
            Vector3 side = Vector3.Cross(Vector3.up, direction);
            if (side.sqrMagnitude < .01f) side = Vector3.right;
            else side.Normalize();
            Vector3 up = Vector3.Cross(direction, side);
            float extra = float.MaxValue;
            Vector3 shift = Vector3.zero;
            for (int i = 0; i < 6; i++)
            {
                Vector3 offset = i == 0 ? side * .52f : i == 1 ? -side * .52f :
                    i == 2 ? up * .65f : i == 3 ? -up * .48f : i == 4 ? side * 1.65f : -side * 1.65f;
                Vector3 via = hit + offset;
                if (Physics.Linecast(ear, via, mask, QueryTriggerInteraction.Ignore) ||
                    Physics.Linecast(mouth, via, mask, QueryTriggerInteraction.Ignore)) continue;
                float detour = Vector3.Distance(ear, via) + Vector3.Distance(via, mouth) - distance;
                if (detour < extra) extra = Mathf.Max(0, detour);
                shift += (via - ear).normalized - direction;
                openings++;
            }
            if (openings > 0) targetBend = shift * (.56f * distance * weight / openings);
            strength = Mathf.Clamp01(Acoustics.Obstruction(through, openings, extra) * weight);
        }

        internal void Update(VoicePoint me, VoicePoint player, float range, bool walls, bool reverb, float weight, float roomMix, Diagnostics log, int peer)
        {
            float now = Time.realtimeSinceStartup;
            Vector3 ear = me.Head, mouth = player.Head;
            float distance = Vector3.Distance(ear, mouth);
            if (now >= nextProbe)
            {
                long tick = Diagnostics.Tick;
                nextProbe = now + .11f + (peer % 5) * .007f;
                // Keep the last acoustic probe if Valheim unloaded the grave's area.
                if (!me.Grave || !ZoneSystem.instance || ZoneSystem.instance.IsZoneLoaded(ear))
                {
                    Probe(ear, mouth, walls, weight);
                    submerged = me.Submerged || player.Submerged;
                    room = reverb ? Acoustics.Reflections(me.Interior, me.Sheltered, Enclosure(ear, now), distance, roomMix) : 0;
                }
                if (log != null && now >= nextLog)
                {
                    nextLog = now + .5f;
                    log.Log("environment", peer, barriers, openings, (int)(strength * 1000),
                        (int)(room * 1000), submerged ? 1 : 0, Diagnostics.Since(tick));
                }
            }
            float blend = first ? 1 : 1 - Mathf.Exp(-Time.unscaledDeltaTime * 13f);
            first = false;
            bend = Vector3.Lerp(bend, targetBend, blend);
            level = Mathf.Lerp(level, Acoustics.Gain(strength, submerged), blend);
            Cutoff = Acoustics.Cutoff(strength, distance, submerged, range);
            Direction = mouth - ear + bend;
        }
    }
}
