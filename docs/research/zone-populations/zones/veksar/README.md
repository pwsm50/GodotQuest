# Veksar (`veksar`)

Status: **extracted, machine-checked and researched; post-PoP comparison only**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened 2003-06-11 (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 0 | 207 |
| Path grids | 0 (0 waypoints) | 13 |
| Same place within 5 units | 0 | |
| Groups with several entries | 0 of 0 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 0 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: .

Respawn seconds in TAKP: . Variance is a total width: the server rolls from half below to half above.

## Coordinates

No local mesh was available, so no transform is recommended.

## Player roster check

No EQ Atlas page was found.

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| peq-quests: veksar/#a_bloodgill_warrior.pl:14 | unresolved (109093) | ?, ?, ? | 0 |
| peq-quests: veksar/#Spirit_of_Garudon.pl:13 | unresolved (109107) | -245, -115, -14 | 0 |
| peq-quests: veksar/a_bloodgill_shaman.pl:16 | unresolved (109093) | ?, ?, ? | 0 |
| peq-quests: veksar/a_bloodgill_warrior.pl:16 | unresolved (109093) | ?, ?, ? | 0 |
| peq-quests: veksar/player.lua:14 | unresolved (109906) | -437, 291, -22.9 | 0 |
| peq-quests: veksar/player.lua:19 | unresolved (109907) | -347.25, -549.5, -17.15 | 0 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
