# North Kaladim (`kaladimb`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 58 | 53 |
| Path grids | 9 (317 waypoints) | 10 |
| Same place within 5 units | 44 | |
| Groups with several entries | 1 of 57 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 8 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 29, trainer 15, guard 6, named 4, questNpc 3, banker 1.

Respawn seconds in TAKP: 1200 (54), 5 (1), 150 (1), 300 (1), 3600 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 58 of 58 TAKP points. The next best convention supports 2. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 58 have geometry overhead, and 58 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/kaladim) (original date not shown, page edited by its current maintainer Aug 15th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/North_Kaladim) zone page timer: 24:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Storn Trueblade | 67008 | 40 | 946, 121, 27 | - |
| Duppa Pickstone | 67012 | 38 | 746, 126, 3 | - |
| Myre | 67016 | 30 | 570, 224, -33 | - |
| Busey Nehart | 67020 | 34 | 1284, 74, 39 | - |
| Tempia Lauley | 67025 | 38 | 1314, 107, 39 | - |
| Ragunk Everhot | 67032 | 38-42 | 364, -206, 1 | - |
| Bloarn Norkhitter | 67039 | 50 | 727, 213, -65 | - |
| Banaf Norkhitter | 67042 | 41 | 699, 426, -65 | 9 |
| Aanina Rockfinder | 67043 | 38-42 | 401, -155, 15 | - |
| Serenk Greybloom | 67044 | 42 | 692, -167, 3 | - |
| Bndainy Everhot | 67045 | 41 | 401, -163, 15 | - |
| Kafia Ratsbone | 67053 | 41 | 594, 238, -22 | - |
| Darthur Nightseer | 67054 | 40 | 947, 143, 27 | - |
| Harnoff Splitrock | 67057 | 1 | 726, 188, -65 | - |
| Marsha Stonepenner | 67058 | 25 | 489, 246, -33 | - |
| Axa Stormshield | 67063 | 39 | 939, 124, 27 | - |
| Fettar Steelwield | 67064 | 42 | 784, 109, 3 | - |
| Poriss Splitrock | 67065 | 41 | 746, 138, 3 | - |
| Dorlita Splitshield | 67066 | 41 | 736, 138, 3 | - |
| Zeffan Holdsman | 67067 | 39 | 736, 126, 3 | - |
| Gralpa Axeheft | 67068 | 39 | 765, 119, 3 | - |
| Krako Stonesplitter | 67069 | 38 | 788, 153, 3 | - |
| Tissin Greybloom | 67070 | 39 | 693, -162, 3 | - |
| Murlond Everhot | 67079 | 42 | 367, -172, 15 | - |
| Tortuk Everhot | 67080 | 42 | 350, -205, 1 | - |
| Dindaek Everhot | 67081 | 42 | 392, -173, 3 | - |
| Kadek Norkhitter | 67083 | 38 | 583, 238, -33 | - |
| Doramafi Ratsbone | 67084 | 40 | 710, 88, 3 | - |
| Donnel Ratsbome | 67085 | 41 | 610, 186, -33 | - |
| Baleki Nightseer | 67086 | 38 | 779, 158, 3 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Founy Jestands | 67000 | 45 | 534, 316, -33 | - |
| Crovsar Dirkbringer | 67003 | 61 | 533, 265, -33 | - |
| Brenthalion Aleslammer | 67004 | 61 | 1331, 132, 37 | - |
| Haldorak Foamymugs | 67005 | 61 | 800, 131, 6 | - |
| Diggins | 67017 | 61 | 659, 305, -53 | 12 |
| Jeet | 67018 | 61 | 563, 194, -33 | - |
| Mater | 67019 | 61 | 564, 203, -33 | - |
| Phell Gronback | 67021 | 61 | 809, 114, 6 | - |
| Resron Silvern | 67022 | 61 | 777, 115, 3 | - |
| Nultal Malfoot | 67023 | 61 | 799, 149, 3 | - |
| Priestess Ghalea | 67024 | 61 | 787, 134, 3 | - |
| Bumle Reminjar | 67026 | 61 | 1383, 132, 39 | - |
| Dunony Chestire | 67027 | 61 | 1213, 118, 39 | - |
| Gunlok Jure | 67028 | 61 | 1315, 158, 39 | - |
| Datur Nightseer | 67029 | 61 | 1337, 132, 46 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Ainamar | 67034 | 38-42 | 1322, 80, 39 | 16 |
| Guard Kaldolar | 67036 | 38-42 | 845, 133, 3 | 14 |
| Guard Dalthur | 67038 | 38-42 | 449, -38, 3 | 15 |
| Guard Kanuf | 67047 | 38-42 | 618, 194, -33 | - |
| Guard Dalammer | 67072 | 38-42 | 1139, 130, 32 | 13 |
| Guard Doradek | 67074 | 38-42 | 363, -236, 3 | 17 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Kinlo Strongarm | 67030 | 50 | 347, -177, 3 | - |
| Trantor Everhot | 67033 | 35 | 451, -155, 3 | - |
| Jark | 67056 | 50 | 701, 223, -65 | - |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Kinlo Strongarm | 50-50 | fixed (later era) | g67030: 338250 |  | 100 | 0 | 3600 | - | emulator data only, low |
| Atheki Norkhitter | 11-11 | fixed | g67076: 338260 |  | 100 | 2 | 1200 | - | emulator data only, low |
| Kalamin Norkhitter | 10-10 | fixed | g67077: 338261 |  | 100 | 2 | 1200 | - | emulator data only, low |
| Cleaner VII | 4-6 | roamingPlaceholder | g67094: 338223, 369640 | Infected Rat 30, Giant Rat 65 | 5 | 0.2 | 150, 300 | 4, 20 | emulator data only, low |
| Infected Rat | 2-2 | roamingPlaceholder | g67094: 338223, 369640 | Cleaner VII 5, Giant Rat 65 | 30 | 1.2 | 150, 300 | 4, 20 | emulator data only, low |
| Giant Rat | 2-4 | roamingPlaceholder | g67094: 338223, 369640 | Cleaner VII 5, Infected Rat 30 | 65 | 2.6 | 150, 300 | 4, 20 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: kaladimb/Jark.lua:18 | Nella Stonebraids (67090) | 178.5, 708.9, 3.4 | 0 |
| takp-quests: kaladimb/Kinlo_Strongarm.lua:46 | Usbak the Old (67089) | -189.5, 346.8, 1.8 | 0 |
| peq-quests: kaladimb/Jark.pl:15 | Nella Stonebraids (67090) | 178.5, 708.9, 3.4 | 0 |
| peq-quests: kaladimb/Kinlo_Strongarm.pl:58 | Usbak the Old (67089) | -189.5, 346.8, 1.8 | 0 |

## Conditions and clock

Condition 1 FounySpawn. FounyDown: hour 19, sets condition 1 to 0; FounyUp: hour 21, sets condition 1 to 1.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 4 | oneWayRepop | despawns at the end and starts its respawn timer | 82 | 114 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 16 | 42 | none | 1 |
| 16 | circular | after the last waypoint it goes to the first | 32 | 99 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 31 | 141 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 12 | 85 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 48 | 53 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 65 | 82 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 24 | 55 | none | 1 |
| 20 | circular | after the last waypoint it goes to the first | 7 | 168 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
