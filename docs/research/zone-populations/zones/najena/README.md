# Najena (`najena`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 114 | 109 |
| Path grids | 10 (166 waypoints) | 5 |
| Same place within 5 units | 96 | |
| Groups with several entries | 19 of 37 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 7 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 86, guard 13, named 9, animal 4, questNpc 2.

Respawn seconds in TAKP: 1080 (107), 480 (4), 360 (2), 7200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 113 of 114 TAKP points. The next best convention supports 30. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

1 points are in water, 114 have geometry overhead, and 114 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/najena) (original date not shown, page edited by its current maintainer Aug 18th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Undead Knight. Listed notable NPCs with no match: Linare Parlone, Widow Mistress.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Najena) zone page timer: 4:24. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 18:30, and warns that it is unreliable. TAKP's most common timer is 1080 s. Notables with no match: Lost Crusader, The Blood Artist, The Tenderizer, Unbound Flame.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| an ogre guard | 44031 | 13-17 | -131, -181, -22; -6, -103, 6; 60, -81, 5 and 5 more | 17, 13, 12, 10 |
| an ogre guard | 44040 | 16-20 | 119, 219, -22; 54, 203, -22; 119, 249, -22 and 2 more | 11 |
| an ogre guard | 44053 | 10-14 | -131, -181, -22; -6, -103, 6; 60, -81, 5 and 5 more | 17, 13, 12, 10 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Linara Parlone | 44057 | 25 | -18, -105, -25 | - |
| Akksstaff | 44063 | 31 | 359, 34, 3 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a greater skeleton | mob | 44051 | 11-13 | 18 |
| an earth elemental | mob | 44035, 44136 | 9-17 | 17 |
| a mist elemental | mob | 44048, 44138 | 9-17 | 17 |
| a fire elemental | mob | 44066, 44140 | 9-17 | 17 |
| a large skeleton | mob | 44062 | 8-10 | 14 |
| a magician | mob | 44088, 44089, 44142, 44143, 44144 | 9-24 | 12 |
| a goblin magician | mob | 44086 | 17-19 | 10 |
| a goblin warrior | mob | 44049 | 15-17 | 9 |
| a minotaur | mob | 44141 | 20-20 | 9 |
| dark-boned skeleton | mob | 44002 | 15-19 | 5 |
| a necromancer | mob | 44006, 44145 | 15-24 | 5 |
| a skeleton | mob | 44025 | 21-25 | 4 |
| a giant black widow | animal | 44071 | 18-22 | 4 |
| a guard officer | mob | 44032 | 21-25 | 3 |
| the guard captain | mob | 44033 | 27-27 | 1 |
| an injured halfling | mob | 44052 | 20-20 | 1 |
| a froglok ghoul | mob | 44064 | 20-20 | 1 |
| a visiting priestess | mob | 44107 | 30-30 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Trazdon | 25-25 | stationaryPlaceholder | g222163: 341634 | a magician 50 | 50 | 0.47 | 1080 | - | emulator data only, low |
| an ogre guard | 10-20 | fixed | g222628: 341608, 341638, 341645 and 1 more |  | 100 | 3.74 | 1080 | 11 | emulator data only, low |
| an ogre guard | 10-20 | stationaryPlaceholder | g222176: 341609 | a visiting priestess 5 | 95 | 0.89 | 1080 | - | emulator data only, low |
| an ogre guard | 10-20 | fixed | g222627: 341614, 341628, 341650 and 2 more |  | 100 | 4.67 | 1080 | 17, 12, 10 | emulator data only, low |
| an ogre guard | 10-20 | fixed | g44053: 341617, 341655, 341656 |  | 100 | 2.8 | 1080 | 13, 9 | emulator data only, low |
| Rathyl | 25-25 | stationaryPlaceholder | g44055: 341613 | a magician 50 | 50 | 0.47 | 1080 | - | emulator data only, low |
| Akksstaff | 31-31 | fixed (later era) | g44063: 341565 |  | 100 | 0 | 7200 | - | emulator data only, low |
| Officer Grush | 27-27 | stationaryPlaceholder | g44083: 341641 | a guard officer 85 | 15 | 0.14 | 1080 | - | emulator data only, low |
| Moosh | 20-20 | fixed | g44084: 341610 |  | 100 | 0.93 | 1080 | 18 | emulator data only, low |
| Drelzna | 25-25 | stationaryPlaceholder | g222161: 341664 | a necromancer 55, a necromancer 20 | 25 | 0.23 | 1080 | - | emulator data only, low |
| BoneCracker | 23-25 | fixed | g44095: 341646 |  | 100 | 0.93 | 1080 | - | emulator data only, low |
| Najena | 28-28 | stationaryPlaceholder | g222162: 341683 | an earth elemental 25, a mist elemental 25, a fire elemental 25 | 25 | 0.23 | 1080 | - | emulator data only, low |
| Ekeros | 20-20 | stationaryPlaceholder | g222164: 341611 | a magician 75 | 25 | 0.23 | 1080 | - | emulator data only, low |
| The Widowmistress | 36-36 | stationaryPlaceholder (later era) | g44103: 341571 | a giant black widow 60 | 40 | 0 | 1080 | - | emulator data only, low |
| a visiting priestess | 30-30 | stationaryPlaceholder | g222176: 341609 | an ogre guard 95 | 5 | 0.05 | 1080 | - | emulator data only, low |
| Tentacle Terror | 18-22 | stationaryPlaceholder | g222534: 341559, 341629 | a large skeleton 25 | 75 | 1.4 | 1080 | - | emulator data only, low |
| Tentacle Terror | 18-22 | fixed | g44134: 341653, 341654 |  | 100 | 1.87 | 1080 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: najena/Rathyl.lua:2 | Rathyl reincarnate (44104) | ?, ?, ? | 0 |
| peq-quests: najena/#Rathyl.lua:2 | Rathyl reincarnate (44104) | ?, ?, ? | 0 |
| peq-quests: najena/44108.lua:14 | unresolved (44109) | ?, ?, ? | 0 |
| peq-quests: najena/Akksstaff.lua:17 | unresolved (44108) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 16 | circular | after the last waypoint it goes to the first | 8 | 72 | none | 1 |
| 18 | circular | after the last waypoint it goes to the first | 11 | 63 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 22 | 98 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 30 | 180 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 7 | 50 | 1, 2, 4, 6 | 1 |
| 15 | circular | after the last waypoint it goes to the first | 14 | 157 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 22 | 120 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 15 | 71 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 16 | 85 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 21 | 100 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
