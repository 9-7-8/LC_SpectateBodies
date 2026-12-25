using System.Collections.Generic;
using GameNetcodeStuff;
using UnityEngine;

namespace SpectateBodiesMod
{
    /// <summary>The spectate cycle with bodies in it, and the body being watched now.
    /// Cycle order: the living players (in the game's own order), then your own body, then the crew's bodies.
    /// While a body is watched, the game's <c>spectatedPlayerScript</c> is null (as Spectate Enemies does for enemies; the
    /// game's code checks for null everywhere) and <see cref="Current"/> holds the body.</summary>
    internal static class Bodies
    {
        /// <summary>The body being watched, or null when the game's own spectating is in charge.</summary>
        internal static DeadBodyInfo Current;
        static bool? lastInside;

        const float SpectateFieldOfView = 66f;   // the spectate camera's view angle while a body is watched
        const float InteriorBelowY = -80f;       // facility interiors sit far below the moon's surface

        internal static bool Active => Current != null;

        internal static void Clear()
        {
            Current = null;
            lastInside = null;
        }

        /// <summary>A body worth watching: the owner's current body, still in the world, not taken away.</summary>
        internal static bool Valid(DeadBodyInfo b)
        {
            if (b == null || b.deactivated || !b.gameObject.activeInHierarchy) return false;
            if (b.bodyParts == null || b.bodyParts.Length == 0 || b.bodyParts[0] == null) return false;
            var owner = b.playerScript;
            return owner != null && owner.isPlayerDead && owner.deadBody == b;
        }

        struct Target
        {
            public PlayerControllerB Player;
            public DeadBodyInfo Body;
        }

        static List<Target> Cycle(PlayerControllerB me)
        {
            var list = new List<Target>();
            var all = StartOfRound.Instance.allPlayerScripts;
            foreach (var p in all)
                if (p != null && p != me && !p.isPlayerDead && p.isPlayerControlled) list.Add(new Target { Player = p });
            if (Valid(me.deadBody)) list.Add(new Target { Body = me.deadBody });
            foreach (var p in all)
                if (p != null && p != me && Valid(p.deadBody)) list.Add(new Target { Body = p.deadBody });
            return list;
        }

        /// <summary>Moves to the next target in the cycle. False if there is nothing to watch (the game then does its own thing).</summary>
        internal static bool Next(PlayerControllerB me)
        {
            var list = Cycle(me);
            if (list.Count == 0) return false;
            int at = -1;
            for (int i = 0; i < list.Count; i++)
                if (Current != null ? list[i].Body == Current : (me.spectatedPlayerScript != null && list[i].Player == me.spectatedPlayerScript)) { at = i; break; }
            var next = list[(at + 1) % list.Count];
            if (next.Player != null)
            {
                // exactly what the game does when it switches to a player
                Clear();
                me.spectatedPlayerScript = next.Player;
                StartOfRound.Instance.SetPlayerSafeInShip();
                me.SetSpectatedPlayerEffects();
            }
            else Watch(me, next.Body);
            return true;
        }

        static void Watch(PlayerControllerB me, DeadBodyInfo body)
        {
            Current = body;
            lastInside = null;
            me.spectatedPlayerScript = null;
            HUDManager.Instance.spectatingPlayerText.text = "(Spectating: " + body.playerScript.playerUsername + "'s body)";
            Follow(me);
        }

        /// <summary>Each frame while a body is watched: the camera pivot on the body, the game's own orbit and wall check.</summary>
        internal static void Follow(PlayerControllerB me)
        {
            var at = Current.bodyParts[0].position;
            StartOfRound.Instance.spectateCamera.fieldOfView = SpectateFieldOfView;
            me.spectateCameraPivot.position = at;
            me.RaycastSpectateCameraAroundPivot();
            UpdateLighting(at);
        }

        /// <summary>Inside or outside lighting to match where the body is (the game does this for a watched player), set again
        /// only when the body moves between the two.</summary>
        static void UpdateLighting(Vector3 at)
        {
            var tod = TimeOfDay.Instance;
            if (tod == null) return;
            var ship = StartOfRound.Instance.shipInnerRoomBounds;
            bool inShip = ship != null && ship.bounds.Contains(at);
            bool inside = inShip || at.y < InteriorBelowY;
            if (lastInside == inside) return;
            lastInside = inside;
            tod.insideLighting = inside;
            tod.SetInsideLightingDimness(doNotLerp: true, setValueTo: inside);
        }
    }
}
