# Befallen (`befallen`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 131 | 131 |
| Path grids | 1 (135 waypoints) | 1 |
| Same place within 5 units | 130 | |
| Groups with several entries | 15 of 19 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 5 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 89, animal 40, invisibleTrigger 1, named 1.

Respawn seconds in TAKP: 1200 (129), 360 (1), 420 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 131 of 131 TAKP points. The next best convention supports 62. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 129 have geometry overhead, and 131 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/befallen.html) (text 07/19/01, map 07/19/01). Listed types with no name match in either database: Will O' Wisps, Necromancer Apprentices. Listed notable NPCs with no match: Commander Windstream, Gynok Moltar.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Befallen) zone page timer: 4:30. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 19:00, and warns that it is unreliable. TAKP's most common timer is 1200 s. Notables with no match: Asaka_L`Rei, Baron Telyx V`Zher, Footman of V`Zher, Kahaptra_Z`Taj, Knight V`Tal, Korven Nisere, Soldier of V`Zher.

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a greater skeleton | mob | 36037 | 11-13 | 76 |
| a dread bone | mob | 36048 | 8-10 | 76 |
| a lesser mummy | mob | 36054 | 10-12 | 74 |
| a burnt zombie | mob | 36085 | 11-13 | 74 |
| a necro apprentice | mob | 36083, 36156, 36166 | 13-15 | 73 |
| a necro acolyte | mob | 36090, 36158, 36159 | 15-17 | 73 |
| a ghoul | mob | 36038 | 13-17 | 48 |
| ice boned skeleton | mob | 36031 | 12-14 | 46 |
| a willowisp | mob | 36033 | 9-11 | 45 |
| a necro theurgist | mob | 36061, 36164, 36165 | 17-19 | 45 |
| a plague rat | animal | 36022 | 4-6 | 41 |
| a giant rat | animal | 36020 | 2-4 | 40 |
| a putrid skeleton | mob | 36030 | 5-7 | 39 |
| a cracked skeleton | mob | 36043 | 4-6 | 38 |
| a large plague rat | animal | 36005 | 8-10 | 36 |
| a skeleton | mob | 36008 | 4-6 | 36 |
| a decaying skeleton | mob | 36006 | 1-1 | 35 |
| a necro neophyte | mob | 36023, 36151, 36152, 36153, 36154 | 7-9 | 35 |
| a large skeleton | mob | 36007 | 7-9 | 29 |
| a sturdy skeleton | mob | 36078 | 7-9 | 29 |
| a zombie | mob | 36095 | 6-8 | 29 |
| a necro initiate | mob | 36163 | 9-11 | 29 |
| a shadowknight | mob | 36002, 36051, 36149, 36161, 36162 | 5-16 | 5 |
| a skeletal excavator | mob | 36004 | 7-9 | 4 |
| a wimpy skeleton | mob | 36003 | 1-1 | 3 |
| an elf skeleton | mob | 36062 | 17-19 | 1 |
| skeleton Lrodd | mob | 36064 | 11-13 | 1 |
| the thaumaturgist | mob | 36097 | 17-19 | 1 |

## Do not render

ariam depoper (36094, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Boondin Babbinsbort | 25-25 | fixed (later era) | g36000: 325859 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Priest Amiaz | 16-17 | stationaryPlaceholder | g222343: 325864 | a ghoul 80 | 20 | 0.16 | 1200 | - | partly corroborated, low |
| a wimpy skeleton | 1-1 | stationaryPlaceholder | g448174: 325747, 325748, 325751 | a putrid skeleton 50, a cracked skeleton 50 | 50 | 1.19 | 1200 | - | emulator data only, low |
| an elf skeleton | 17-19 | stationaryPlaceholder | g222349: 325862 | a dread bone 50 | 50 | 0.4 | 360 | - | partly corroborated, low |
| the thaumaturgist | 17-19 | stationaryPlaceholder | g36097: 325863 | a ghoul 33, a necro theurgist 33 | 34 | 0.27 | 1200 | - | emulator data only, low |
| Gynok Moltor | 21-23 | roamingPlaceholder | g222342: 325737 | a giant rat 24, a plague rat 24, a putrid skeleton 24, a greater skeleton 23 | 5 | 0.04 | 1200 | 1 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: befallen/#a_skeletal_foreman.lua:2 | Sir Ariam Arcanum (36091) | ?, ?, ? | 0 |
| takp-quests: befallen/a_skeletal_excavator.lua:4 | a skeletal foreman (36092) | -43.5, -339.8, -10.9 | 0 |
| takp-quests: befallen/skeleton_Lrodd.lua:6 | Cmdr Windstream (36096) | -88, -637, -66 | 0 |
| peq-quests: befallen/#a_skeletal_foreman.lua:13 | Sir Ariam Arcanum (36091) | -43.5, -339.8, -10.9 | 0 |
| peq-quests: befallen/a_skeletal_excavator.lua:4 | a skeletal foreman (36092) | -43.5, -339.8, -10.9 | 0 |
| peq-quests: befallen/player.lua:4 | unresolved (36102) | 165, -170, -10 | 2 |
| peq-quests: befallen/skeleton_Lrodd.lua:6 | Cmdr Windstream (36096) | -88, -637, -66 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | oneWayRepop | despawns at the end and starts its respawn timer | 135 | 121 | none | 1 |

## Problems found

weightSum 3. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
