#if DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;

namespace SpectateBodiesMod
{
    /// <summary>Game test (Debug builds only; the Release build leaves this folder out). Runs only with --sb-test on the
    /// command line. Once landed it waits up to 8 s for the player to die (the harness may kill them), then kills them itself
    /// (KillPlayer, bludgeoning, body spawned). The moment the player is dead with a body, it cycles spectating through
    /// SpectateNextPlayer (the call the click makes) and checks: own body first, camera pivot on the ragdoll, wrap with one
    /// body, then (with a second, local-only ragdoll given to an empty player slot) the next body and the wrap back.
    /// Solo, the game sets allPlayersDead when you die, and the mod rightly stays out of the game-over view; so the cycle
    /// checks clear allPlayersDead and overrideSpectateCamera for the few calls (all within one frame) and put them back.
    /// Lines start "SB FACT" / "SB PASS|FAIL", then one "SB RESULT".</summary>
    internal static class SelfTest
    {
        internal static void Start()
        {
            if (!Environment.GetCommandLineArgs().Contains("--sb-test")) return;
            var go = new GameObject("SpectateBodiesSelfTest") { hideFlags = HideFlags.HideAndDontSave };
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.AddComponent<Runner>();
            Plugin.Log.LogInfo("SB game test armed");
        }

        static int fails, checks;
        static string firstFail;
        static void Fact(string key, object value) => Plugin.Log.LogInfo($"SB FACT {key} = {value}");
        static void Check(string key, bool ok, string detail)
        {
            checks++;
            if (!ok) { fails++; if (firstFail == null) firstFail = $"{key}: {detail}"; }
            Plugin.Log.LogInfo($"SB {(ok ? "PASS" : "FAIL")} {key}: {detail}");
        }

        static string Name(DeadBodyInfo b) => b == null ? "nothing" : $"body of player {b.playerObjectId}";
        static string V(Vector3 v) => $"({v.x:F1},{v.y:F1},{v.z:F1})";

        class Runner : MonoBehaviour
        {
            void Start() => StartCoroutine(Run());

            IEnumerator Run()
            {
                while (true)
                {
                    var sor = StartOfRound.Instance;
                    var p = GameNetworkManager.Instance?.localPlayerController;
                    if (sor != null && p != null && sor.shipHasLanded && !sor.inShipPhase && RoundManager.Instance != null) break;
                    yield return new WaitForSeconds(0.5f);
                }
                var me = GameNetworkManager.Instance.localPlayerController;
                Fact("moon", StartOfRound.Instance.currentLevel.PlanetName);
                Fact("enabled", Plugin.Enabled.Value);

                // dead already (the harness), or dead within 8 s, or killed here
                float waited = 0f;
                while (!me.isPlayerDead && waited < 8f) { waited += Time.deltaTime; yield return null; }
                if (me.isPlayerDead) Fact("death", $"the player was already dead (cause {me.causeOfDeath}); not killed by the test");
                else
                {
                    Fact("death", "killing the player: KillPlayer(bludgeoning, body spawned)");
                    me.KillPlayer(Vector3.zero, spawnBody: true, causeOfDeath: CauseOfDeath.Bludgeoning);
                    if (!me.isPlayerDead)
                    {
                        Finish($"KillPlayer did not kill (allowLocalPlayerDeath {StartOfRound.Instance.allowLocalPlayerDeath}, shipDoorsEnabled {StartOfRound.Instance.shipDoorsEnabled})");
                        yield break;
                    }
                }

                // the ragdoll's Start sets its playerScript, which a valid body needs: wait for it (a frame or two)
                float t = 0f;
                while ((me.deadBody == null || me.deadBody.playerScript == null) && t < 3f) { t += Time.deltaTime; yield return null; }
                Check("own_body_exists", Bodies.Valid(me.deadBody),
                    me.deadBody == null ? "no ragdoll: the death left no body (cycling bodies needs one)" : $"{Name(me.deadBody)} at {V(me.deadBody.bodyParts[0].position)}, valid {Bodies.Valid(me.deadBody)}");
                if (!Bodies.Valid(me.deadBody)) { Finish(null); yield break; }

                try { Cycle(me); }
                catch (Exception e) { Check("run", false, e.ToString()); }
                Finish(null);
            }

            /// <summary>All in one frame: nothing in between is drawn or simulated, and everything is put back at the end.</summary>
            static void Cycle(PlayerControllerB me)
            {
                var sor = StartOfRound.Instance;
                bool allDead = sor.allPlayersDead, overrideCam = sor.overrideSpectateCamera;
                var spectated = me.spectatedPlayerScript;
                string hudText = HUDManager.Instance.spectatingPlayerText.text;
                Fact("state", $"allPlayersDead {allDead}, overrideSpectateCamera {overrideCam}, spectating {(spectated == null ? "nobody" : spectated.playerUsername)}, watched body {Name(Bodies.Current)}");

                if (allDead)
                {
                    // the real solo state: the mod must leave the game-over view to the game
                    Bodies.Clear();
                    me.SpectateNextPlayer();
                    Check("solo_game_over_left_alone", !Bodies.Active, $"with every player dead the click watched {Name(Bodies.Current)} (expected nothing)");
                    Bodies.Clear();
                }

                PlayerControllerB fakeOwner = null;
                bool fakeWasDead = false; DeadBodyInfo fakeOldBody = null; GameObject fake = null;
                try
                {
                    sor.allPlayersDead = false;
                    sor.overrideSpectateCamera = false;
                    Bodies.Clear();
                    me.spectatedPlayerScript = null;

                    var living = sor.allPlayerScripts.Where(q => q != null && q != me && !q.isPlayerDead && q.isPlayerControlled).ToList();
                    var otherBodies = sor.allPlayerScripts.Where(q => q != null && q != me && Bodies.Valid(q.deadBody)).Select(q => q.deadBody).ToList();
                    Fact("cycle_before", $"{living.Count} living players, own body, {otherBodies.Count} other bodies");

                    // past the living players (none solo) to the first body
                    for (int i = 0; i < living.Count; i++) me.SpectateNextPlayer();
                    me.SpectateNextPlayer();
                    Check("own_body_first", Bodies.Current == me.deadBody,
                        $"after {living.Count} living player(s) the click watched {Name(Bodies.Current)}, expected {Name(me.deadBody)}");
                    CheckCamera(me, me.deadBody, "own");
                    string text = HUDManager.Instance.spectatingPlayerText.text;
                    Check("hud_text", text.Contains("'s body") && text.Contains(me.playerUsername ?? "?"), $"\"{text}\"");

                    if (living.Count == 0 && otherBodies.Count == 0)
                    {
                        me.SpectateNextPlayer();
                        Check("wraps_one_body", Bodies.Current == me.deadBody, $"with one body the next click watched {Name(Bodies.Current)} (expected the same body)");
                    }

                    // a second body: a local ragdoll given to an empty player slot, gone again at the end of this frame
                    fakeOwner = sor.allPlayerScripts.FirstOrDefault(q => q != null && q != me && !q.isPlayerControlled && !q.isPlayerDead);
                    if (fakeOwner == null)
                    {
                        Fact("second_body", "no empty player slot for a stand-in body; the next-body check needs two players");
                    }
                    else
                    {
                        var at = me.deadBody.bodyParts[0].position + Vector3.right * 3f;
                        fake = UnityEngine.Object.Instantiate(sor.playerRagdolls[0], at, Quaternion.identity);
                        var fb = fake.GetComponent<DeadBodyInfo>();
                        fb.overrideSpawnPosition = true;
                        fb.playerObjectId = (int)fakeOwner.playerClientId;
                        fb.playerScript = fakeOwner;     // what its Start would set; it never runs (destroyed this frame)
                        fakeWasDead = fakeOwner.isPlayerDead; fakeOldBody = fakeOwner.deadBody;
                        fakeOwner.isPlayerDead = true;
                        fakeOwner.deadBody = fb;
                        Fact("second_body", $"stand-in {Name(fb)} at {V(fb.bodyParts[0].position)}, valid {Bodies.Valid(fb)}");

                        // from the own body: the bodies of players after it, so the stand-in is the first other body unless a real one comes before it
                        var expectedNext = sor.allPlayerScripts.Where(q => q != null && q != me && Bodies.Valid(q.deadBody)).Select(q => q.deadBody).First();
                        me.SpectateNextPlayer();
                        Check("next_body", Bodies.Current == expectedNext, $"after the own body the click watched {Name(Bodies.Current)}, expected {Name(expectedNext)}");
                        if (Bodies.Current == fb) CheckCamera(me, fb, "second");

                        // on through the rest of the cycle and back round to the first target
                        int total = living.Count + 1 + otherBodies.Count + 1, steps = 0;
                        while (Bodies.Current != null && Bodies.Current != me.deadBody && steps < total) { me.SpectateNextPlayer(); steps++; if (Bodies.Current == null) break; }
                        bool wrapped = living.Count == 0 ? Bodies.Current == me.deadBody : me.spectatedPlayerScript == living[0];
                        Check("wraps", wrapped, $"after {steps} more click(s) the cycle came back to {(Bodies.Current != null ? Name(Bodies.Current) : me.spectatedPlayerScript?.playerUsername ?? "nothing")}");
                    }
                }
                finally
                {
                    if (fakeOwner != null) { fakeOwner.isPlayerDead = fakeWasDead; fakeOwner.deadBody = fakeOldBody; }
                    if (fake != null) UnityEngine.Object.Destroy(fake);
                    Bodies.Clear();
                    me.spectatedPlayerScript = spectated;
                    sor.allPlayersDead = allDead;
                    sor.overrideSpectateCamera = overrideCam;
                    HUDManager.Instance.spectatingPlayerText.text = hudText;
                    Fact("restored", "allPlayersDead, overrideSpectateCamera, the watched player and the HUD text are back as they were");
                }
            }

            static void CheckCamera(PlayerControllerB me, DeadBodyInfo body, string which)
            {
                var at = body.bodyParts[0].position;
                float pivot = Vector3.Distance(me.spectateCameraPivot.position, at);
                Check($"pivot_on_{which}_body", pivot < 0.05f, $"pivot {V(me.spectateCameraPivot.position)}, ragdoll {V(at)}, {pivot:F2} m apart");
                float cam = Vector3.Distance(StartOfRound.Instance.spectateCamera.transform.position, at);
                Check($"camera_near_{which}_body", cam <= 1.5f, $"camera {cam:F2} m from the ragdoll (the game's orbit is 1.3 m or less)");
            }

            static void Finish(string fatal)
            {
                if (fatal != null) { fails++; if (firstFail == null) firstFail = fatal; Plugin.Log.LogInfo($"SB FAIL setup: {fatal}"); }
                Plugin.Log.LogInfo(fails == 0 && checks > 0 ? "SB RESULT PASSED" : $"SB RESULT FAILED: {firstFail ?? "no checks ran"}");
            }
        }
    }
}
#endif
