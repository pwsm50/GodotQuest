# Veeshan's Peak (`veeshan`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 75 | none |
| Path grids | 28 (354 waypoints) | 0 |
| Same place within 5 units | 0 | |
| Groups with several entries | 3 of 11 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 0 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 69, named 6.

Respawn seconds in TAKP: 144 (56), 900 (10), 604800 ± 21600 (6), 1200 (3). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 46 of 75 TAKP points. The next best convention supports 6. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 67 have geometry overhead, and 75 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/veeshanspeak.html) (text 05/17/03, map undated). Listed types with no name match in either database: Raptors. Listed notable NPCs with no match: none.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a racnar | mob | 108500 | 60-60 | 30 |
| guardian wurm | mob | 108506, 108520, 108521, 108522, 108523, 108524 | 60-60 | 26 |
| lava drake | mob | 108505, 108518, 108519 | 60-60 | 10 |
| elven dancer | mob | 108067 | 24-26 | 3 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Silverwing | 65-65 | fixed | g108509: 364598 |  | 100 | 1.33 | 604800 ± 21600 | 73 | partly corroborated, low |
| Phara Dar | 65-65 | fixed | g108510: 364623 |  | 100 | 1.33 | 604800 ± 21600 | - | partly corroborated, low |
| Xygoz | 65-65 | fixed | g108511: 364631 |  | 100 | 1.33 | 604800 ± 21600 | - | partly corroborated, low |
| Druushk | 65-65 | fixed | g108512: 364639 |  | 100 | 1.33 | 604800 ± 21600 | - | partly corroborated, low |
| Nexona | 65-65 | fixed | g108513: 364645 |  | 100 | 1.33 | 604800 ± 21600 | - | partly corroborated, low |
| Hoshkar | 65-65 | fixed | g108517: 364659 |  | 100 | 1.33 | 604800 ± 21600 | 72 | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: veeshan/guardian_wurm.lua:30 | unresolved (computed) | ?, ?, ? | - |
| takp-quests: veeshan/guardian_wurm.lua:33 | unresolved (computed) | ?, ?, ? | - |
| peq-quests: veeshan/108048.pl:10 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:11 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:14 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:15 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:16 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:19 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:20 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:21 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:22 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:25 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:26 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:27 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:28 | lava drake (108518) | ?, ?, ? | 0 |
| peq-quests: veeshan/108048.pl:29 | lava drake (108518) | ?, ?, ? | 0 |

## Conditions and clock

Condition 1 VeeshanOld; Condition 2 VeeshanNew. .

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 90 | circular | after the last waypoint it goes to the first | 6 | 133 | none | 1 |
| 84 | patrol | reverses at each end | 6 | 225 | none | 1 |
| 97 | patrol | reverses at each end | 9 | 184 | none | 1 |
| 96 | patrol | reverses at each end | 7 | 275 | none | 1 |
| 73 | circular | after the last waypoint it goes to the first | 74 | 836 | none | 1 |
| 95 | circular | after the last waypoint it goes to the first | 11 | 195 | none | 1 |
| 94 | patrol | reverses at each end | 5 | 187 | none | 1 |
| 93 | patrol | reverses at each end | 7 | 134 | none | 1 |
| 92 | patrol | reverses at each end | 8 | 176 | none | 1 |
| 89 | patrol | reverses at each end | 8 | 227 | none | 1 |
| 91 | patrol | reverses at each end | 8 | 216 | none | 1 |
| 88 | patrol | reverses at each end | 7 | 176 | none | 1 |
| 86 | circular | after the last waypoint it goes to the first | 7 | 242 | none | 1 |
| 87 | circular | after the last waypoint it goes to the first | 7 | 262 | none | 1 |
| 85 | circular | after the last waypoint it goes to the first | 7 | 239 | none | 1 |
| 98 | random | picks any other waypoint | 17 | 67 | none | 1 |
| 83 | patrol | reverses at each end | 7 | 196 | none | 1 |
| 82 | circular | after the last waypoint it goes to the first | 9 | 310 | none | 1 |
| 81 | circular | after the last waypoint it goes to the first | 7 | 292 | none | 1 |
| 79 | circular | after the last waypoint it goes to the first | 11 | 291 | none | 1 |
| 78 | circular | after the last waypoint it goes to the first | 9 | 310 | none | 1 |
| 74 | random | picks any other waypoint | 6 | 133 | none | 1 |
| 75 | patrol | reverses at each end | 3 | 262 | none | 1 |
| 77 | circular | after the last waypoint it goes to the first | 17 | 213 | none | 1 |
| 76 | random | picks any other waypoint | 5 | 220 | none | 1 |
| 80 | circular | after the last waypoint it goes to the first | 6 | 157 | none | 1 |
| 71 | random | picks any other waypoint | 6 | 779 | 1 | 1 |
| 72 | circular | after the last waypoint it goes to the first | 74 | 836 | none | 1 |

## Problems found

floorMismatch 29. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
