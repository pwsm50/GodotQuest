# Nagafen's Lair (`soldungb`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 119 | 114 |
| Path grids | 25 (752 waypoints) | 24 |
| Same place within 5 units | 86 | |
| Groups with several entries | 16 of 27 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 5 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 81, animal 24, named 12, merchant 1, invisibleTrigger 1.

Respawn seconds in TAKP: 1150 (95), 43200 (20), 1200 (1), 604800 ± 21600 (1), 43200 ± 900 (1), 86400 ± 21600 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 96 of 119 TAKP points. The next best convention supports 11. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 118 have geometry overhead, and 119 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/nagafenslair) (original date not shown, page edited by its current maintainer Aug 18th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Fire Giant Magi. Listed notable NPCs with no match: Midghh the Dark (?).

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Nagafen%27s_Lair) zone page timer: 8:50. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 8:50, and warns that it is unreliable. TAKP's most common timer is 1150 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Zordak Ragefire | 32038 | 60 | -1369, -345, -42 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Targin the Rock | 32067 | 35 | -532, -355, -58 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| greater kobold | mob | 32006 | 33-37 | 43 |
| greater kobold shaman | mob | 32011 | 33-36 | 37 |
| fire giant warrior | mob | 32002 | 47-51 | 17 |
| fire giant wizard | mob | 32054 | 47-51 | 17 |
| sonic bat | animal | 32042 | 38-42 | 16 |
| lava guardian | mob | 32033 | 43-45 | 14 |
| imp protector | mob | 32035 | 44-48 | 14 |
| lava duct crawler | mob | 32028 | 43-45 | 9 |
| lava beetle | animal | 32024 | 38-42 | 8 |
| a kobold advisor | mob | 32010 | 40-40 | 1 |
| noxious spider | animal | 32015 | 43-45 | 1 |
| a kobold guardian | mob | 32043 | 40-40 | 1 |
| kobold champion | mob | 32045 | 39-39 | 1 |
| stone spider | animal | 32057 | 44-46 | 1 |
| kobold priest | mob | 32059 | 40-40 | 1 |
| a greater kobold | mob | 32060 | 32-34 | 1 |
| kobold noble | mob | 32063 | 38-38 | 1 |
| guano harvester | mob | 32068 | 17-17 | 1 |
| death beetle | animal | 32083 | 40-42 | 1 |

## Do not render

__ (32005, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Magi Rokyl | 51-51 | roamingPlaceholder | g32041: 351655 | Magus Rokyl 100 | 100 | 0.88 | 43200 | 24 | emulator data only, low |
| Solusek kobold | 36-38 | roamingPlaceholder | g32009: 351607, 351611, 351703 and 2 more | greater kobold 15, Solusek kobold shaman 10 | 75 | 3.29 | 1150 | 5 | emulator data only, low |
| Solusek kobold | 36-38 | stationaryPlaceholder | g32045: 351608 | kobold champion 25 | 75 | 0.66 | 1150 | - | emulator data only, low |
| Solusek kobold | 36-38 | stationaryPlaceholder | g222300: 351612 | greater kobold shaman 25, Solusek kobold shaman 25, kobold priest 25 | 25 | 0.22 | 1150 | - | emulator data only, low |
| Solusek kobold | 36-38 | stationaryPlaceholder | g32063: 351693 | greater kobold 38, kobold noble 25 | 37 | 0.32 | 1150 | - | emulator data only, low |
| noxious spider | 43-45 | roamingPlaceholder | g222301: 351648 | lava duct crawler 75 | 25 | 0.22 | 1150 | 18 | emulator data only, low |
| Warlord Skarlon | 53-53 | fixed | g32020: 351686 |  | 100 | 0.88 | 43200 | - | emulator data only, low |
| King Tranix | 52-52 | fixed | g32022: 351663 |  | 100 | 0.88 | 43200 | - | emulator data only, low |
| Lord Nagafen | 55-55 | fixed | g32040: 351685 |  | 100 | 0.88 | 604800 ± 21600 | - | emulator data only, low |
| Magus Rokyl | 51-51 | roamingPlaceholder (later era) | g32041: 351655 | Magi Rokyl 100 | 50 | 0.44 | 43200 | 24 | emulator data only, low |
| Solusek kobold shaman | 36-38 | roamingPlaceholder | g32009: 351607, 351611, 351703 and 2 more | greater kobold 15, Solusek kobold 75 | 10 | 0.44 | 1150 | 5 | emulator data only, low |
| Solusek kobold shaman | 36-38 | stationaryPlaceholder | g222300: 351612 | Solusek kobold 25, greater kobold shaman 25, kobold priest 25 | 25 | 0.22 | 1150 | - | emulator data only, low |
| Solusek kobold shaman | 36-38 | stationaryPlaceholder | g222303: 351681, 351719, 351722 | greater kobold 80, greater kobold shaman 10 | 10 | 0.26 | 1150 | - | emulator data only, low |
| Solusek kobold shaman | 36-38 | stationaryPlaceholder | g222169: 351720 | greater kobold 38, Solusek kobold king 25 | 37 | 0.32 | 1150 | - | emulator data only, low |
| kobold champion | 39-39 | stationaryPlaceholder | g32045: 351608 | Solusek kobold 75 | 25 | 0.22 | 1150 | - | emulator data only, low |
| Neiroth | 52-52 | fixed (later era) | g222166: 367976 |  | 100 | 0 | 43200 ± 900 | - | emulator data only, low |
| stone spider | 44-46 | stationaryPlaceholder | g222168: 351674 | lava duct crawler 75 | 25 | 0.22 | 1150 | - | emulator data only, low |
| kobold priest | 40-40 | stationaryPlaceholder | g222300: 351612 | Solusek kobold 25, greater kobold shaman 25, Solusek kobold shaman 25 | 25 | 0.22 | 1150 | - | emulator data only, low |
| Efreeti Lord Djarn | 50-50 | stationaryPlaceholder | g222165: 351636 | lava guardian 15, imp protector 60 | 25 | 0.22 | 1150 | - | emulator data only, low |
| kobold noble | 38-38 | stationaryPlaceholder | g32063: 351693 | greater kobold 38, Solusek kobold 37 | 25 | 0.22 | 1150 | - | emulator data only, low |
| Solusek kobold king | 42-42 | stationaryPlaceholder | g222169: 351720 | greater kobold 38, Solusek kobold shaman 37 | 25 | 0.22 | 1150 | - | emulator data only, low |
| Targin the Rock | 35-35 | stationaryPlaceholder | g32060: 351638 | a greater kobold 95 | 5 | 0.04 | 1150 | - | emulator data only, low |
| guano harvester | 17-17 | roamingPlaceholder | g222302: 351699 | sonic bat 93 | 7 | 0.06 | 1150 | 13 | emulator data only, low |
| death beetle | 40-42 | roamingPlaceholder | g223882: 351626 | lava beetle 75 | 25 | 0.22 | 1150 | 11 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: soldungb/##Zordak_Ragefire.lua:3 | Zordakalicus Ragefire (32001) | ?, ?, ? | 0 |
| takp-quests: soldungb/#Zordak_Ragefire.lua:19 | Zordak Ragefire (32004) | ?, ?, ? | 0 |
| takp-quests: soldungb/32005.lua:9 | Zordak Ragefire (32003) | -825, -1448, 89 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 12 | random | picks any other waypoint | 4 | 26 | none | 1 |
| 10 | patrol | reverses at each end | 38 | 113 | none | 1 |
| 11 | patrol | reverses at each end | 14 | 63 | none | 1 |
| 21 | patrol | reverses at each end | 15 | 35 | none | 1 |
| 14 | patrol | reverses at each end | 10 | 63 | none | 1 |
| 19 | patrol | reverses at each end | 17 | 91 | none | 1 |
| 15 | patrol | reverses at each end | 10 | 39 | none | 1 |
| 17 | patrol | reverses at each end | 23 | 55 | none | 1 |
| 18 | patrol | reverses at each end | 8 | 65 | none | 1 |
| 16 | patrol | reverses at each end | 44 | 55 | none | 1 |
| 6 | patrol | reverses at each end | 73 | 63 | none | 1 |
| 24 | random | picks any other waypoint | 6 | 110 | 1 | 1 |
| 23 | patrol | reverses at each end | 33 | 220 | none | 1 |
| 7 | patrol | reverses at each end | 8 | 33 | none | 1 |
| 22 | patrol | reverses at each end | 11 | 90 | none | 1 |
| 8 | patrol | reverses at each end | 20 | 37 | none | 1 |
| 20 | patrol | reverses at each end | 19 | 77 | none | 1 |
| 4 | patrol | reverses at each end | 43 | 66 | none | 1 |
| 2 | patrol | reverses at each end | 132 | 69 | none | 1 |
| 25 | patrol | reverses at each end | 31 | 80 | none | 1 |
| 13 | patrol | reverses at each end | 40 | 115 | none | 1 |
| 9 | patrol | reverses at each end | 28 | 100 | none | 1 |
| 1 | patrol | reverses at each end | 33 | 44 | none | 1 |
| 3 | patrol | reverses at each end | 65 | 69 | none | 1 |
| 5 | patrol | reverses at each end | 27 | 77 | none | 1 |

## Problems found

weightSum 1, duplicatePoint 3, floorMismatch 45. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
