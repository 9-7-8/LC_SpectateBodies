# Spectate Bodies: developer notes

Lethal Company v81 mod. GUID `nine78.spectatebodies`. The player page is [README.md](README.md); the Thunderstore page is
[release/README.md](release/README.md); the version history is [release/CHANGELOG.md](release/CHANGELOG.md).

## How it works

Vanilla `PlayerControllerB.SpectateNextPlayer` only cycles living players; `SetWhoToSpectate` (each `LateUpdate` while
dead) puts `spectateCameraPivot` on the watched player and calls `RaycastSpectateCameraAroundPivot`; mouse look rotates the
pivot. Bodies are `DeadBodyInfo` ragdolls (`player.deadBody`); their positions are already the same on every screen (the
host's `SyncBodyPositionWithClients`, and a carried body hangs off its carrier), so nothing is networked.

- `Bodies`: the cycle (living players in the game's order, your body, the crew's bodies) and the watched body. While a
  body is watched, `spectatedPlayerScript` is null, as Spectate Enemies does for enemies; every vanilla use checks for null.
  A body is valid while its owner is dead, it is the owner's current `deadBody`, and it is active and not `deactivated`.
- `SpectateNextPlayer` prefix: the button press moves through that cycle. Calls with `getClosest` (the watched player died)
  stay vanilla.
- `SetWhoToSpectate` prefix: while a body is watched, the pivot goes to `bodyParts[0]` (as vanilla does for your own body)
  and the vanilla orbit/wall raycast runs; inside/outside lighting follows the body (ship bounds, or below y -80 = facility).
  If the body becomes invalid, all players die, or the game-over view starts, it lets go and vanilla picks the closest player.
- `ActivateItem_performed` / `Interact_performed` prefixes: vanilla ignores the button unless a living player is watched,
  so the press is taken here while a body is watched. With Spectate Enemies loaded, E is left to it; a finalizer on
  `Interact_performed` clears the "this call came from E" flag, also when the game's handler threw.
- `ReviveDeadPlayers` / `ShipLeave` postfixes: let go.

### Spectate Enemies (AllToasters, 2.9.1)

Read from its code: its swap key (E) toggles `SpectatingEnemies`; while on, its own `LateUpdate` moves the pivot and its
`SpectateNextPlayer` prefix returns false; its `ActivateItem_performed` prefix cycles enemies, or returns false while its
settings window is open. Spectate Bodies reads `SpectatingEnemies` and `IsMenuOpen()` by reflection (soft dependency; the
class `SpectateEnemy.SpectateEnemies` is taken from its plugin's own assembly, found through `Chainloader.PluginInfos`, on
first use, not with `AccessTools.TypeByName`, which lists every type of every loaded mod) and
does nothing while either is true, lets go of a watched body when enemy mode starts, honours `__runOriginal`, and leaves a
next-player call that comes from vanilla's E handler (E is Spectate Enemies' key) exactly as before.

## Build

`dotnet build -c Release src/SpectateBodies` (paths in the csproj, overridable with `-p:GameManaged=... -p:BepInExCore=...
-p:LethalConfigDll=...`), then `python -I tools/package_release.py`. `PathMap` keeps build paths out of the DLL.

## Checked

Built against v81's Assembly-CSharp. Not run in the game yet. To check it: one `--sb-test` run with Spectate Enemies in the
profile, and no "Spectate Enemies is installed but its state couldn't be read" warning in the log.

## Game test (Debug builds only)

`dotnet build -c Debug src/SpectateBodies` builds `SelfTest/SelfTest.cs` in; Release leaves it out. Launch with `--sb-test`.
Once landed it waits up to 8 s for the player to die (a harness may kill them), else kills them itself (`KillPlayer`,
bludgeoning, body spawned). Then, within one frame, it calls `SpectateNextPlayer` (what the click calls) and checks: own
body first, pivot on the ragdoll and camera within 1.5 m, the HUD text, the wrap with one body, then the next body (a
local-only stand-in ragdoll given to an empty player slot) and the wrap back. Solo, dying sets `allPlayersDead` and the
mod rightly leaves the game-over view alone (checked first); the cycle checks clear `allPlayersDead` and
`overrideSpectateCamera` for those calls and put everything back. Lines: `SB FACT`, `SB PASS|FAIL <check>`, then
`SB RESULT PASSED` or `SB RESULT FAILED: <reason>`. Not covered: the click on a watched body (`ActivateItem_performed`
needs a real performed input context), and frame-by-frame following (solo, the game-over view takes over).
