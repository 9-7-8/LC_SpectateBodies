# Changelog

## 0.1.2
- Code clean-up; no change in behaviour.

## 0.1.1
- With Spectate Enemies installed, no more short hitch the first time a dead player presses next-player: its state is found in its own file instead of by searching every type of every loaded mod. Nothing else changes.

## 0.1.0
- First version: while you're dead and spectating, the next-player button also goes to bodies, your own first and then the crew's, after the living players. The camera orbits the body like a player and follows it when it's carried or in the ship; the spectating line says "(Spectating: name's body)". Bodies that are gone or taken away are skipped. Works next to Spectate Enemies (its enemy mode and settings window take over while they're on). Setting `General / Enabled` (on), in LethalConfig too. Client-side.
