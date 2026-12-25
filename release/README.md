# Spectate Bodies

![Lethal Company: made for v81](https://img.shields.io/badge/Lethal%20Company-made%20for%20v81-3f9b57?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-3f9b57?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
![status: pre-release](https://img.shields.io/badge/status-pre--release-3f9b57?style=flat-square&labelColor=1d1f24)
[![licence: GPL-3.0](https://img.shields.io/badge/licence-GPL--3.0-3f9b57?style=flat-square&labelColor=1d1f24)](https://github.com/9-7-8/LC_SpectateBodies/blob/HEAD/LICENSE)

**Want to see what happened to you, or keep an eye on your own corpse while the crew drags it home?** Spectate Bodies
puts the bodies of the dead into the spectator cycle.

## What you get

- **Bodies join the spectator cycle.** While you're dead, the next-player button (left click) goes through the living
  players as usual, then **your own body**, then **the crew's bodies**, and round again.
- **The camera orbits the body** the same way it orbits a player, and follows it when someone carries it or it's in the
  ship. The spectating line reads `(Spectating: name's body)`.
- **Gone bodies are skipped.** A body that was taken away or destroyed drops out of the cycle. If you were watching it,
  the camera goes back to the closest living player.
- **Works with Spectate Enemies.** Its swap key, enemy mode and settings window work as before. While you're watching
  enemies, bodies stay out of the way. Swap back and bodies are in the player cycle again.

## What it needs

- Lethal Company v81 and [BepInEx 5](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/).
- **Client-side.** Only your own spectator camera changes. Nothing goes over the network, and players without the mod
  are unaffected.
- Optional: [LethalConfig](https://thunderstore.io/c/lethal-company/p/AinaVT/LethalConfig/) for the in-game settings
  menu, and [Spectate Enemies](https://thunderstore.io/c/lethal-company/p/AllToasters/SpectateEnemies/) by AllToasters.

## Settings

One setting, in the BepInEx config (`nine78.spectatebodies.cfg`) or LethalConfig's menu: `General / Enabled` (on by
default). Off gives you the game's own spectating, and it works straight away.

## Install

Download the zip from the [releases page](https://github.com/9-7-8/LC_SpectateBodies/releases) and import it in your mod
manager (r2modman or Gale: import local mod), or copy the zip's `BepInEx` folder into the game folder.

## Known limits

- Bodies are only in the cycle while they exist: a body that was taken away or destroyed can't be watched.
- When the whole crew is dead, the game's own end-of-day view takes over.

## Testing

Built against Lethal Company v81. It has not been played in the game yet, alone or with a second player.

## Licence

[GPL-3.0](https://github.com/9-7-8/LC_SpectateBodies/blob/HEAD/LICENSE). Spectate Enemies is AllToasters' mod; Spectate
Bodies only reads its state and ships none of it.

Developers: see [DEVELOPERS.md](https://github.com/9-7-8/LC_SpectateBodies/blob/HEAD/DEVELOPERS.md).
