using UnityEngine;

namespace SaltyProximityVoiceChat
{
    // A death is observed on the actual character, never inferred from an
    // unloaded model, a historical tombstone or a missing character ID.
    internal sealed class VoicePoint
    {
        internal Vector3 Position { get; private set; }
        internal Vector3 Head { get; private set; }
        internal bool Grave { get; private set; }
        internal bool Available { get; private set; }
        Player live;
        bool submerged, interior, sheltered, observed;
        float confirmedUntil, graveUntil;
        bool confirmed;
        internal bool Submerged => live ? live.InWater() && Head.y < live.GetLiquidLevel() : submerged;
        internal bool Interior => live ? live.InInterior() : interior;
        internal bool Sheltered => live ? live.InShelter() : sheltered;

        void Observe(Player player, float now)
        {
            observed = Available = true;
            if (player.IsDead())
            {
                if (Grave) return;
                Grave = true;
                // Allow the first presence packet to arrive without cutting an
                // ongoing sentence at the exact frame of death.
                graveUntil = now + 1.25f;
                Position = player.transform.position;
                Head = player.GetCenterPoint(); // initial tombstone position, even on an empty inventory
                submerged = player.InWater() && Head.y < player.GetLiquidLevel();
                interior = player.InInterior();
                sheltered = player.InShelter();
                live = null;
                return;
            }
            Grave = false;
            live = player;
            Position = player.transform.position;
            Head = player.GetHeadPoint();
        }

        internal bool Local(Player player, bool waiting)
        {
            // During _RequestRespawn the old Unity object can survive until
            // end of frame with its ZDO already gone (IsDead returns false).
            if (waiting || !player) return Available = waiting && Grave;
            Observe(player, 0);
            return true;
        }

        internal void Confirm(byte kind, float now)
        {
            confirmedUntil = kind == Wire.ByGrave ? now + 1.25f : 0;
            graveUntil = kind == Wire.AtGrave ? now + 1.25f : 0;
            if (confirmed && kind != Wire.ByGrave) Available = false;
        }

        // Only a player still speaking from this grave can receive local audio
        // there. A normal hello on respawn revokes it before the roster catches up.
        internal bool CanTalk(float now) => Available && (!Grave || now < graveUntil);

        internal void Remote(Player player, bool loadingAtGrave, float now, Vector3? publicPosition = null)
        {
            confirmed = false;
            if (player && player.GetZDOID() != ZDOID.None) Observe(player, now);
            else if (!Grave && !loadingAtGrave && publicPosition.HasValue)
            {
                // A 240 m radius can extend beyond the loaded character area.
                // Only use a position the player already shares via Valheim.
                // A map entry must never serve as evidence of a death.
                live = null;
                observed = submerged = interior = sheltered = false;
                Position = publicPosition.Value;
                Head = new Vector3(Position.x, Position.y + 1.7f, Position.z);
                Available = true;
            }
            else
            {
                live = null;
                // While the bed loads, nearby living players can unload too.
                // Only retain an already observed position on fresh confirmation.
                confirmed = !Grave && observed && loadingAtGrave && now < confirmedUntil;
                Available = Grave || confirmed;
            }
        }

        internal void Reset()
        {
            live = null;
            observed = Available = Grave = confirmed = false;
            confirmedUntil = graveUntil = 0;
        }
    }
}
