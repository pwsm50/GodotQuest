# The Dreadlands (`dreadlands`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 262 | 276 |
| Path grids | 11 (1313 waypoints) | 187 |
| Same place within 5 units | 49 | |
| Groups with several entries | 34 of 53 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 8 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 213, animal 41, invisibleTrigger 3, questNpc 2, named 2, merchant 1.

Respawn seconds in TAKP: 1168 (253), 535 (7), 390 (1), 302400 ± 43200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 182 of 262 TAKP points. The next best convention supports 35. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 37 have geometry overhead, and 262 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/dreadlands.html) (text 02/16/02, map 03/03/01). Listed types with no name match in either database: Silkmistresses. Listed notable NPCs with no match: Gorgul Paclock, Treeflayer, Wulfare Lonewolf.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Klok F`tshai | 86088 | 40 | 780, 9140, 1065 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Veltar | 86092 | 61 | 394, -4382, 43 | - |
| Baldric Slezaf | 86097 | 55 | 773, 9657, 1068 | - |
| Brother Balatin | 86136 | 28-32 | 973, 9055, 1102 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a drachnid webmaster | mob | 86023 | 33-37 | 121 |
| a drachnid silkmistress | mob | 86043 | 33-37 | 118 |
| a stonegazer cockatrice | mob | 86045 | 33-37 | 94 |
| a drachnid silkstrander | mob | 86090 | 30-34 | 78 |
| a drachnid webstrander | mob | 86253 | 30-34 | 78 |
| a drolvarg growler | mob | 86062 | 29-33 | 77 |
| a drolvarg snarler | mob | 86095 | 32-36 | 77 |
| a tundra yeti | mob | 86028 | 31-35 | 71 |
| a stoneleer cockatrice | mob | 86078 | 29-33 | 68 |
| a drachnid widow | animal | 86002 | 36-40 | 64 |
| a drachnid recluse | mob | 86086 | 36-40 | 64 |
| mountain giant brae | mob | 86025 | 30-34 | 55 |
| mountain giant craig | mob | 86081 | 33-37 | 55 |
| a drolvarg rager | mob | 86011 | 37-41 | 54 |
| a drolvarg gnasher | mob | 86016 | 34-38 | 50 |
| a petrifier cockatrice | mob | 86008 | 37-41 | 39 |
| a mountain giant craig | mob | 86067 | 33-37 | 35 |
| a petrafier cockatrice | mob | 86069 | 37-41 | 35 |
| a mountain giant steep | mob | 86010 | 36-40 | 29 |
| a wulfware lonewolf | mob | 86258 | 35-36 | 22 |
| a voracious brute | mob | 86033 | 36-40 | 21 |
| a mountain giant patriarch | mob | 86144 | 43-47 | 19 |
| a mountain giant brae | mob | 86128 | 30-34 | 18 |
| a ravishing drolvarg | mob | 86017 | 40-44 | 11 |
| greater plaguebone | mob | 86005 | 39-43 | 8 |
| plaguebone skeleton | mob | 86055 | 33-37 | 7 |
| greater spurbone | mob | 86149 | 36-40 | 7 |
| a dread widow | animal | 86003 | 47-49 | 6 |
| a glacier yeti | mob | 86075 | 36-40 | 6 |
| a plaguebone thief | mob | 86108 | 36-40 | 6 |
| wraithbone champion | mob | 86207 | 41-45 | 3 |
| rotting skeleton | mob | 86001 | 43-45 | 1 |
| gem cutter skeleton | mob | 86119 | 23-27 | 1 |

## Do not render

The Norrath Spires (86151, race 127, body type 66), A Mystic Voice (86153, race 127, body type 66), Norrath Scion (86255, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Gorenaire | 60-60 | fixed | g223114: 368281 |  | 100 | 0.39 | 302400 ± 43200 | 1 | partly corroborated, low |
| rotting skeleton | 43-45 | stationaryPlaceholder | g223327: 328659 | greater plaguebone 25, plaguebone skeleton 73 | 2 | 0.01 | 390 | - | emulator data only, low |
| Nexus Scion | 66-66 | fixed (later era) | g86098: 328913 |  | 100 | 0 | 1168 | - | emulator data only, low |
| Brother Balatin | 28-32 | stationaryPlaceholder | g86136: 328664 | plaguebone skeleton 50 | 50 | 0.2 | 535 | - | emulator data only, low |
| wraithbone champion | 41-45 | stationaryPlaceholder | g86149: 328671, 328866, 328877 | greater plaguebone 20, greater spurbone 60 | 20 | 0.24 | 1168 | - | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: dreadlands/Brother_Balatin.lua:21 | Brother Balatin (86004) | ?, ?, ? | 0 |
| peq-quests: dreadlands/#mage_trap.lua:13 | unresolved (86174) | 8877, 363.5, 1158 | 0 |
| peq-quests: dreadlands/Brother_Balatin.pl:34 | unresolved (86155) | ?, ?, ? | 0 |
| peq-quests: dreadlands/player.lua:11 | unresolved (86172) | 9699, 1107, 2332 | 0 |
| peq-quests: dreadlands/player.lua:39 | unresolved (893) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 10 | circular | after the last waypoint it goes to the first | 222 | 686 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 98 | 1434 | none | 1 |
| 6 | patrol | reverses at each end | 102 | 119 | none | 1 |
| 5 | patrol | reverses at each end | 111 | 144 | none | 1 |
| 4 | patrol | reverses at each end | 25 | 105 | none | 1 |
| 3 | patrol | reverses at each end | 86 | 148 | none | 1 |
| 7 | patrol | reverses at each end | 101 | 134 | none | 1 |
| 2 | random | picks any other waypoint | 17 | 178 | none | 2 |
| 1 | circular | after the last waypoint it goes to the first | 242 | 308 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 266 | 2119 | none | 1 |
| 12 | patrol | reverses at each end | 43 | 177 | none | 1 |

## Problems found

weightSum 1, floorMismatch 117, duplicatePoint 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
