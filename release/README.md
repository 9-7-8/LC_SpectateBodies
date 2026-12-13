# Spectate Bodies

![Lethal Company: made for v81](https://img.shields.io/badge/Lethal%20Company-made%20for%20v81-3f9b57?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-3f9b57?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
![status: pre-release](https://img.shields.io/badge/status-pre--release-3f9b57?style=flat-square&labelColor=1d1f24)
[![licence: GPL-3.0](https://img.shields.io/badge/licence-GPL--3.0-3f9b57?style=flat-square&labelColor=1d1f24)](https://github.com/9-7-8/LC_SpectateBodies/blob/HEAD/LICENSE)

**Want to see what happened to you, or keep an eye on your own corpse while the crew drags it home?** Spectate Bodies
puts the bodies of the dead into the spectator cycle.

## What it does

- **Bodies join the cycle.** While you're dead, the next-player button (left click) goes through the living players as
  usual, then **your own body**, then **the crew's bodies**, and round again.
- **The camera orbits the body** the same way it orbits a player, and follows it when someone carries it or it's in the
  ship. The spectating line reads `(Spectating: name's body)`.
- **Gone bodies are skipped.** A body that was taken away or destroyed drops out of the cycle; if you were watching it,
  the camera goes back to the closest living player.
- **Works with Spectate Enemies.** Its swap key, enemy mode and settings window work as before; while you're watching
  enemies, bodies stay out of the way. Swap back and bodies are in the player cycle again.

## Setting

| Setting | Default | What it does |
|---|---|---|
| `General / Enabled` | on | Off = the game's own spectating. Works straight away. |

With [LethalConfig](https://thunderstore.io/c/lethal-company/p/AinaVT/LethalConfig/) installed, it's in its menu.

## Multiplayer

**Client-side.** Only your own spectator camera changes; nothing goes over the network, and players without it are
unaffected.
