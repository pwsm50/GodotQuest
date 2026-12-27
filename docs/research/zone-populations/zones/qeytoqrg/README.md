# Qeynos Hills (`qeytoqrg`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 187 | 180 |
| Path grids | 18 (247 waypoints) | 94 |
| Same place within 5 units | 64 | |
| Groups with several entries | 21 of 62 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 8 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 71, mob 57, invisibleTrigger 30, questNpc 14, guard 10, named 3, merchant 2.

Respawn seconds in TAKP: 360 (176), 10 (2), 180 (2), 350 (2), 225 (1), 1200 (1), 360 ± 16 (1), 21600 ± 108 (1), 1800 ± 250 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 186 of 187 TAKP points. The next best convention supports 70. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

2 points are in water, 10 have geometry overhead, and 187 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/qeynoshills) (original date not shown, page edited by its current maintainer Aug 16th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Grey Wolves, Will O' Wisps, Bandit Runners, (Loathsome  Individuals). Listed notable NPCs with no match: Chandra Miller, Defiled Grizzly, Pyzjin.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Qeynos_Hills) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 360 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Gornolin | 4003 | 20 | 1432, -2239, 1 | 12 |
| Mira Sayer | 4064 | 30 | 1404, 307, 8 | - |
| Marton Sayer | 4065 | 30 | 1381, 278, 8 | - |
| Wyle Bimlin | 4073 | 20 | 1432, -2239, 1 | 12 |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Westyn | 4033 | 30 | 1432, -2239, 1 | 12 |
| Guard Yalroen | 4048 | 12 | 1386, 350, 0 | - |
| Guard Sironan | 4049 | 14 | 1424, 349, 3 | - |
| Guard Beris | 4053 | 15 | 3583, 1074, -18 | - |
| Guard Leopold | 4061 | 38 | 574, 94, -1 | 7 |
| Guard Philbin | 4062 | 25 | 5064, 185, -4 | - |
| Guard Bixby | 4063 | 22 | 5065, 206, -4 | - |
| Guard Nash | 4066 | 40 | 493, 93, -2 | 8 |
| Guard Monroe | 4068 | 27 | 1056, -848, 34 | - |
| Guard Cheslin | 4081 | 2-4 | 1037, -873, 34 | 15 |
| Guard Chrighton | 4180 | 40 | 1052, -904, 35 | - |
| Guard Miles | 4207 | 38 | 1056, -848, 34 | - |
| Guard Kellot | 4208 | 20 | 1052, -904, 35 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Lars McMannus | 4000 | 20 | 1432, -2239, 1 | 12 |
| Pyzjn | 4015 | 13 | 4690, -780, 31; 4943, -556, 4 | 26 |
| Tovax Vmar | 4020 | 10 | 886, -1051, 14 | 13 |
| Misty Storyswapper | 4023 | 13-17 | 1432, -2239, 1 | 12 |
| Neclo Rheslar | 4032 | 16 | 1041, -680, 17 | 2 |
| Rephas | 4037 | 28 | 3944, 952, -20 | - |
| Axe Broadsmith | 4038 | 20 | 3773, 962, -18 | - |
| Chanda Miller | 4052 | 25 | 4995, 105, -4 | 5 |
| Rilca Leafrunner | 4054 | 35 | 4984, 120, -4 | - |
| Baobob Miller | 4055 | 25 | 5002, 116, -4 | 9 |
| Holly Windstalker | 4057 | 27 | 3023, 354, 41 | 6 |
| Niclaus Ressinn | 4060 | 33 | 111, 1098, -4 | 10 |
| Konem Matse | 4072 | 28 | 1440, 328, 6 | 11 |
| Sir Edwin Motte | 4077 | 33 | 1432, -2239, 1 | 12 |
| Isabella Cellus | 4096 | 39 | 1432, -2239, 1 | 12 |
| Hefax Tinmar | 4142 | 20 | 1040, -847, 36 | - |
| Talym Shoontar | 4157 | 14-16 | 1432, -2239, 1 | 12 |
| Apprentice of Saxuus | 4170 | 30 | 2709, 385, 49 | 18 |
| Varsoon | 4171 | 25 | 4690, -780, 31; 4943, -556, 4 | 26 |
| Gnasher Furgutt | 4181 | 9-11 | 1092, 518, 40 | 14 |
| Hadden | 4189 | 28 | 3797, 985, -19 | - |
| Barn Bloodstone | 4203 | 20 | 1432, -2239, 1 | 12 |
| Buzzlin Bornahm | 4204 | 24 | 1432, -2239, 1 | 12 |
| Tol Nicelot | 4205 | 20 | 1432, -2239, 1 | 12 |
| Crumpy Irontoe | 4206 | 11-13 | 1432, -2239, 1 | 12 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a decaying skeleton | mob | 4010 | 1-1 | 69 |
| a fire beetle | animal | 4026 | 2-2 | 63 |
| a gray wolf | animal | 4034 | 2-4 | 63 |
| a large field rat | animal | 4007 | 1-3 | 51 |
| a bat | animal | 4011 | 1-1 | 48 |
| a whiskered bat | animal | 4014 | 2-4 | 48 |
| a willowisp | mob | 4154 | 9-11 | 44 |
| a brown bear | animal | 4005 | 3-5 | 42 |
| a giant rat | animal | 4009, 4036 | 2-6 | 42 |
| a large bat | animal | 4012 | 3-5 | 42 |
| a large whiskered bat | animal | 4051 | 3-6 | 42 |
| a large myotis bat | animal | 4074 | 3-6 | 42 |
| a giant whiskered bat | animal | 4002 | 7-10 | 39 |
| a giant bat | animal | 4013 | 5-7 | 39 |
| a giant myotis bat | animal | 4042 | 6-8 | 39 |
| a snake | animal | 4016 | 1-1 | 37 |
| a king snake | animal | 4017 | 1-1 | 37 |
| a gnoll pup | mob | 4079 | 1-1 | 37 |
| a giant field rat | animal | 4080 | 4-6 | 34 |
| a large rat | animal | 4008 | 1-1 | 23 |
| a rabid wolf | animal | 4019 | 3-5 | 23 |
| a gnoll scout | mob | 4147 | 2-4 | 23 |
| a rabid grizzly | mob | 4136 | 8-10 | 20 |
| a putrid skeleton | mob | 4148 | 5-7 | 19 |
| a large king snake | animal | 4018 | 3-5 | 17 |
| a large snake | animal | 4021 | 3-5 | 17 |
| a skeleton | mob | 4022, 4188 | 2-6 | 13 |
| a restless skeleton | mob | 4150 | 2-6 | 13 |
| a dread corpse | mob | 4045 | 8-10 | 9 |
| a gnoll watcher | mob | 4028 | 3-5 | 6 |
| a giant king snake | animal | 4044 | 6-8 | 6 |
| a gnoll | mob | 4006 | 3-5 | 4 |
| a grizzly bear | animal | 4030 | 9-11 | 3 |
| a mangy rat | animal | 4078 | 1-3 | 3 |
| erudite traveler | mob | 4056 | 20-20 | 1 |
| a boat | mob | 4058 | 1-1 | 1 |
| a row boat | mob | 4059 | 50-50 | 1 |
| a gnoll hunter | mob | 4191 | 4-7 | 1 |

## Do not render

JPEInvisGnollSpawna (4159, race 127, body type 67), A shrieking (4163, race 127, body type 67), JPEInvisRngSpawn (4166, race 127, body type 67), JPEInvisGnollSpawn (4167, race 127, body type 67), JPEApprenticeCounter (4173, race 127, body type 66), JPEInvisGnollShoutSpawn (4178, race 127, body type 67), Utility Listener (4182, race 127, body type 66), JPEInvisKantorn (4183, race 127, body type 67), JPEInvisJaynen (4187, race 127, body type 67).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Lars McMannus | 20-20 | roamingPlaceholder | g4077: 359884 | Gornolin 8, Misty Storyswapper 8, Guard Westyn 8, Wyle Bimlin 8, Sir Edwin Motte 8, Isabella Cellus 8 and 5 more | 8 | 0.04 | 360 | 12 | emulator data only, low |
| Mogan Delfin | 25-25 | stationaryPlaceholder | g4142: 348179 | Hefax Tinmar 50 | 50 | 0.28 | 360 | - | emulator data only, low |
| Cros Treewind | 30-30 | fixed | g448163: 11448842 |  | 100 | 0.56 | 1200 | 6 | emulator data only, low |
| Pyzjn | 13-13 | roamingPlaceholder | g214589: 365106, 368105 | a brown bear 5, a large field rat 30, a large rat 30, a giant rat 20, a decaying skeleton 5, a skeleton 15 and 10 more | 1-4h: 7; 5-18h: 0; 19-24h: 7 |  | 180 | 26 | emulator data only, low |
| Tovax Vmar | 10-10 | roamingPlaceholder | g4155: 348182 | Scruffy 50 | 1-6h: 100; 7-18h: 0; 19-24h: 100 |  | 225 | 13 | emulator data only, low |
| Misty Storyswapper | 13-17 | roamingPlaceholder | g4077: 359884 | Lars McMannus 8, Gornolin 8, Guard Westyn 8, Wyle Bimlin 8, Sir Edwin Motte 8, Isabella Cellus 8 and 5 more | 8 | 0.04 | 360 | 12 | emulator data only, low |
| a grizzly bear | 9-11 | roamingPlaceholder | g4078: 348180 | a large field rat 30, a large rat 30, a giant rat 35, a fire beetle 7, a gray wolf 20, a giant rat 35 and 1 more | 5 | 0.03 | 360 | 27 | emulator data only, low |
| a grizzly bear | 9-11 | roamingPlaceholder | g214589: 365106, 368105 | a brown bear 5, a large field rat 30, a large rat 30, a giant rat 20, a decaying skeleton 5, Pyzjn 7 and 10 more | 1-4h: 0; 5-18h: 15; 19-24h: 0 |  | 180 | 26 | emulator data only, low |
| Guard Westyn | 30-30 | roamingPlaceholder | g4077: 359884 | Lars McMannus 8, Gornolin 8, Misty Storyswapper 8, Wyle Bimlin 8, Sir Edwin Motte 8, Isabella Cellus 8 and 5 more | 8 | 0.04 | 360 | 12 | emulator data only, low |
| Yollis Jenkins | 12-12 | fixed (later era) | g4046: 348280 |  | 100 | 0 | 360 | 4 | emulator data only, low |
| Guard Monroe | 27-27 | stationaryPlaceholder | g4068: 348149 | Guard Miles 50 | 50 | 0.28 | 360 | - | emulator data only, low |
| Sir Edwin Motte | 33-33 | roamingPlaceholder | g4077: 359884 | Lars McMannus 8, Gornolin 8, Misty Storyswapper 8, Guard Westyn 8, Wyle Bimlin 8, Isabella Cellus 8 and 5 more | 8 | 0.04 | 360 | 12 | emulator data only, low |
| a mangy rat | 1-3 | roamingPlaceholder | g4078: 348180 | a large field rat 30, a large rat 30, a giant rat 35, a fire beetle 7, a grizzly bear 5, a gray wolf 20 and 1 more | 3 | 0.02 | 360 | 27 | emulator data only, low |
| a mangy rat | 1-3 | roamingPlaceholder | g214589: 365106, 368105 | a brown bear 5, a large field rat 30, a large rat 30, a giant rat 20, a decaying skeleton 5, Pyzjn 7 and 10 more | 1-4h: 0; 5-18h: 3; 19-24h: 0 |  | 180 | 26 | emulator data only, low |
| Isabella Cellus | 39-39 | roamingPlaceholder | g4077: 359884 | Lars McMannus 8, Gornolin 8, Misty Storyswapper 8, Guard Westyn 8, Wyle Bimlin 8, Sir Edwin Motte 8 and 5 more | 8 | 0.04 | 360 | 12 | emulator data only, low |
| Hefax Tinmar | 20-20 | stationaryPlaceholder | g4142: 348179 | Mogan Delfin 50 | 50 | 0.28 | 360 | - | emulator data only, low |
| Scruffy | 1-1 | roamingPlaceholder | g4155: 348182 | Tovax Vmar 50 | 1-6h: 0; 7-18h: 100; 19-24h: 0 |  | 225 | 13 | emulator data only, low |
| Talym Shoontar | 14-16 | roamingPlaceholder | g4077: 359884 | Lars McMannus 8, Gornolin 8, Misty Storyswapper 8, Guard Westyn 8, Wyle Bimlin 8, Sir Edwin Motte 8 and 5 more | 8 | 0.04 | 360 | 12 | emulator data only, low |
| Varsoon | 25-25 | roamingPlaceholder | g214589: 365106, 368105 | a brown bear 5, a large field rat 30, a large rat 30, a giant rat 20, a decaying skeleton 5, Pyzjn 7 and 10 more | 1-4h: 3; 5-18h: 0; 19-24h: 3 |  | 180 | 26 | emulator data only, low |
| Guard Chrighton | 40-40 | stationaryPlaceholder | g4180: 348289 | Guard Kellot 50 | 50 | 0.28 | 360 | - | emulator data only, low |
| Gnasher Furgutt | 9-11 | fixed | g214590: 365107 |  | 100 | 0.56 | 1800 ± 250 | 14 | emulator data only, low |
| Hadden | 28-28 | fixed | g4189: 348284 |  | 100 | 0.56 | 21600 ± 108 | - | emulator data only, low |
| a gnoll hunter | 4-7 | roamingPlaceholder | g222521: 368131 | a brown bear 16, a rabid wolf 16, a fire beetle 16, a gray wolf 16, a gnoll pup 16, a rabid grizzly 16 | 4 | 0.02 | 360 | - | emulator data only, low |
| Barn Bloodstone | 20-20 | roamingPlaceholder | g4077: 359884 | Lars McMannus 8, Gornolin 8, Misty Storyswapper 8, Guard Westyn 8, Wyle Bimlin 8, Sir Edwin Motte 8 and 5 more | 9 | 0.05 | 360 | 12 | emulator data only, low |
| Buzzlin Bornahm | 24-24 | roamingPlaceholder | g4077: 359884 | Lars McMannus 8, Gornolin 8, Misty Storyswapper 8, Guard Westyn 8, Wyle Bimlin 8, Sir Edwin Motte 8 and 5 more | 9 | 0.05 | 360 | 12 | emulator data only, low |
| Tol Nicelot | 20-20 | roamingPlaceholder | g4077: 359884 | Lars McMannus 8, Gornolin 8, Misty Storyswapper 8, Guard Westyn 8, Wyle Bimlin 8, Sir Edwin Motte 8 and 5 more | 9 | 0.05 | 360 | 12 | emulator data only, low |
| Crumpy Irontoe | 11-13 | roamingPlaceholder | g4077: 359884 | Lars McMannus 8, Gornolin 8, Misty Storyswapper 8, Guard Westyn 8, Wyle Bimlin 8, Sir Edwin Motte 8 and 5 more | 9 | 0.05 | 360 | 12 | emulator data only, low |
| Guard Miles | 38-38 | stationaryPlaceholder | g4068: 348149 | Guard Monroe 50 | 50 | 0.28 | 360 | - | emulator data only, low |
| Guard Kellot | 20-20 | stationaryPlaceholder | g4180: 348289 | Guard Chrighton 50 | 50 | 0.28 | 360 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: qeytoqrg/Axe_Broadsmith.lua:14 | a strange skeleton (4192) | 1055, 3858, -19 | 0 |
| takp-quests: qeytoqrg/Varsoon.lua:40 | Varsoon the Undying (4190) | ?, ?, ? | 26 |
| peq-quests: qeytoqrg/Axe_Broadsmith.lua:15 | a strange skeleton (4192) | 1055, 3858, -19 | 0 |
| peq-quests: qeytoqrg/Varsoon.lua:7 | Varsoon the Undying (4190) | ?, ?, ? | 105 |

## Conditions and clock

Condition 1 QeynosHillNight; Condition 2 QeynosHillDay. Enable Day: hour 7, sets condition 2 to 1; Disable Day: hour 21, sets condition 2 to 0; Enable Night: hour 21, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 5 | circular | after the last waypoint it goes to the first | 13 | 756 | none | 1 |
| 27 | random | picks any other waypoint | 50 | 1034 | none | 26 |
| 10 | circular | after the last waypoint it goes to the first | 13 | 4999 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 13 | 3506 | none | 2 |
| 2 | circular | after the last waypoint it goes to the first | 4 | 188 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 4 | 1853 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 14 | 3877 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 3 | 316 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 18 | 974 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 8 | 1519 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 4 | 634 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 15 | 2529 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 9 | 1017 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 6 | 1763 | none | 1 |
| 12 | oneWayRepop | despawns at the end and starts its respawn timer | 9 | 721 | none | 1 |
| 18 | random | picks any other waypoint | 11 | 1389 | none | 1 |
| 26 | centerPoint | alternates between waypoint 1 and a random waypoint | 41 | 727 | none | 2 |
| 14 | circular | after the last waypoint it goes to the first | 12 | 763 | none | 1 |

## Problems found

weightSum 26, duplicatePoint 24, floorMismatch 4. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
