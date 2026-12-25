using System;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine.InputSystem;

namespace SpectateBodiesMod
{
    /// <summary>The game methods patched. All of them only act for your own dead player, with the setting on, while
    /// Spectate Enemies (if installed) is not in its enemy mode or settings window.</summary>
    [HarmonyPatch]
    internal static class Patches
    {
        /// <summary>Set while the game's Interact (E) handler runs with Spectate Enemies installed: E is its swap key, so
        /// a next-player call from there is left exactly as it was.</summary>
        static bool fromInteract;

        static bool MyDeadPlayer(PlayerControllerB p) =>
            p != null && p.IsOwner && p.isPlayerDead && (!p.IsServer || p.isHostPlayerObject);

        /// <param name="input">A key or click: also not while Spectate Enemies' settings window is open (it takes clicks then).</param>
        static bool Allowed(PlayerControllerB p, bool input = true) =>
            Plugin.Enabled.Value && MyDeadPlayer(p) && StartOfRound.Instance != null && !StartOfRound.Instance.allPlayersDead &&
            !StartOfRound.Instance.overrideSpectateCamera && !SpectateEnemiesBridge.InEnemyMode && !(input && SpectateEnemiesBridge.MenuOpen);

        /// <summary>The next-player button: the cycle with bodies in it. Calls that look for the closest player (after the
        /// watched player died) stay the game's own.</summary>
        [HarmonyPatch(typeof(PlayerControllerB), nameof(PlayerControllerB.SpectateNextPlayer)), HarmonyPrefix]
        static bool SpectateNextPlayer(PlayerControllerB __instance, bool getClosest, bool __runOriginal)
        {
            if (!__runOriginal) return false;   // another mod (Spectate Enemies in enemy mode) already stopped it
            if (getClosest) { if (MyDeadPlayer(__instance)) Bodies.Clear(); return true; }
            if (fromInteract || !Allowed(__instance)) return true;
            return !Bodies.Next(__instance);
        }

        /// <summary>Each frame while dead: while a body is watched, the camera stays on it instead of the game looking for a player.</summary>
        [HarmonyPatch(typeof(PlayerControllerB), nameof(PlayerControllerB.SetWhoToSpectate)), HarmonyPrefix]
        static bool SetWhoToSpectate(PlayerControllerB __instance)
        {
            if (!Bodies.Active) return true;
            if (!Allowed(__instance, input: false) || __instance.isInGameOverAnimation > 0f || !Bodies.Valid(Bodies.Current))
            {
                // the body went away (or something else took over): the game picks the closest living player
                Bodies.Clear();
                return true;
            }
            Bodies.Follow(__instance);
            return false;
        }

        /// <summary>Left click while watching a body: the game only moves on from a living player, so the click is taken here.</summary>
        [HarmonyPatch(typeof(PlayerControllerB), nameof(PlayerControllerB.ActivateItem_performed)), HarmonyPrefix]
        static bool ActivateItem(PlayerControllerB __instance, InputAction.CallbackContext context, bool __runOriginal)
        {
            if (!__runOriginal) return false;
            if (!Bodies.Active || !context.performed || __instance.inSpecialMenu || !Allowed(__instance)) return true;
            Bodies.Next(__instance);
            return false;
        }

        /// <summary>E: the same as the click without Spectate Enemies; with it, E is its swap key and is left alone.</summary>
        [HarmonyPatch(typeof(PlayerControllerB), nameof(PlayerControllerB.Interact_performed)), HarmonyPrefix]
        static bool Interact(PlayerControllerB __instance, InputAction.CallbackContext context, bool __runOriginal)
        {
            if (!__runOriginal) return false;
            if (SpectateEnemiesBridge.Loaded) { fromInteract = true; return true; }
            if (!Bodies.Active || !context.performed || !Allowed(__instance)) return true;
            Bodies.Next(__instance);
            return false;
        }

        /// <summary>After the game's E handler, also when it threw: the flag set in <see cref="Interact"/> never outlives the call.</summary>
        [HarmonyPatch(typeof(PlayerControllerB), nameof(PlayerControllerB.Interact_performed)), HarmonyFinalizer]
        static Exception InteractDone(Exception __exception)
        {
            fromInteract = false;
            return __exception;
        }

        /// <summary>A new day: everyone is alive again and the bodies are gone, so back to the game's own spectating.</summary>
        [HarmonyPatch(typeof(StartOfRound), nameof(StartOfRound.ReviveDeadPlayers)), HarmonyPostfix]
        static void Revived() => Bodies.Clear();

        /// <summary>The ship leaving: the game takes the spectate camera over, so the watched body is let go.</summary>
        [HarmonyPatch(typeof(StartOfRound), nameof(StartOfRound.ShipLeave)), HarmonyPostfix]
        static void ShipLeft() => Bodies.Clear();
    }
}
