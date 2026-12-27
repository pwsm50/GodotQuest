# The Arena (`arena`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 1 | 5 |
| Path grids | 0 (0 waypoints) | 0 |
| Same place within 5 units | 0 | |
| Groups with several entries | 0 of 1 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 1 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: questNpc 1.

Respawn seconds in TAKP: 1200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Not verified against the local collision mesh: scene horizontal axes `-y, x` support 1 of 1 TAKP points. The next best convention supports 1. No game transform is recommended.

## Player roster check

[EQ Atlas](https://eqatlas.ca/arena.html) (text 10/29/99, map 07/23/00). Listed types with no name match in either database: none. Listed notable NPCs with no match: none.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/The_Arena) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says nothing, and warns that it is unreliable. TAKP's most common timer is 1200 s. Notables with no match: Overseer Rael.

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Soulbinder Gendal | 77000 | 65 | -55, 1266, 3 | - |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
