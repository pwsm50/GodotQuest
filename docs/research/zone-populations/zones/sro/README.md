# Southern Desert of Ro (`sro`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 141 | 234 |
| Path grids | 2 (39 waypoints) | 138 |
| Same place within 5 units | 43 | |
| Groups with several entries | 9 of 22 | |
| Linked pools | 1 | not in export |
| Points gated to a later expansion | 5 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 78, animal 55, merchant 4, named 2, questNpc 2.

Respawn seconds in TAKP: 280 (96), 350 (35), 1840 (8), 360 (1), 1500 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 138 of 141 TAKP points. The next best convention supports 36. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 8 have geometry overhead, and 141 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/southro) (original date not shown, page edited by its current maintainer Aug 26th, 2020, so it is not firm period evidence). Listed types with no name match in either database: multiple other types of snakes, Giant Tarantulas, Zombies, Lesser Mummies, Cutthroat Dervishes, Orc Priests. Listed notable NPCs with no match: Young Ronin.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Southern_Desert_of_Ro) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 280 s. Notables with no match: Young Ronin.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Merchant Ulyssa | 35031 | 40 | 128, 495, -24 | - |
| Smith Tv`ysa | 35032 | 40 | 93, 488, -24 | - |
| Rathmana Allin | 35056 | 49 | 1210, 1402, 13 | - |
| Artist Passia | 35093 | 40 | 160, 444, -24 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Andad Filla | 35030 | 51 | -3044, 1211, -23 | - |
| Ortallius | 35036 | 30 | 1147, 1378, 21 | 1 |
| Obretl | 35176 | 22 | -370, -229, -74 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| an orc warrior | mob | 35007, 35043 | 6-15 | 98 |
| a desert tarantula | animal | 35002 | 7-9 | 83 |
| a sand scarab | mob | 35038 | 9-11 | 83 |
| a skeleton | mob | 35034 | 4-6 | 81 |
| a tree snake | animal | 35023 | 4-6 | 49 |
| a coyote | mob | 35026 | 1-3 | 49 |
| a fire beetle | animal | 35029 | 2-2 | 49 |
| a jackal | mob | 35045 | 3-5 | 49 |
| a moss snake | animal | 35053 | 1-1 | 49 |
| a darkweed snake | animal | 35089 | 8-10 | 49 |
| a desert madman | mob | 35004, 35163, 35172, 35173 | 8-11 | 42 |
| a sand giant | mob | 35005, 35162 | 33-37 | 41 |
| a dune tarantula | animal | 35086 | 11-13 | 34 |
| an asp | animal | 35000 | 7-11 | 33 |
| a puma | animal | 35001 | 5-7 | 33 |
| dry bones skeleton | mob | 35110 | 15-19 | 33 |
| a ghoul | mob | 35127 | 13-17 | 33 |
| a crypt mummy | mob | 35006 | 13-15 | 32 |
| a zombie | mob | 35010, 35020 | 6-10 | 32 |
| a cistern asp | animal | 35021 | 9-13 | 28 |
| a giant rattlesnake | animal | 35046 | 7-11 | 28 |
| a madman | mob | 35128 | 8-12 | 28 |
| a Dervish Cutthroat | mob | 35136, 35164, 35165, 35166, 35167, 35168, 35169, 35170 | 9-15 | 9 |
| a mummy | mob | 35003 | 15-15 | 8 |
| a dervish cutthroat | mob | 35009 | 10-14 | 8 |
| an ancient cyclops | mob | 35139 | 30-32 | 8 |
| a sand mummy | mob | 35179 | 14-16 | 4 |
| orc oracle | mob | 35109 | 8-10 | 3 |
| an orc cleric | mob | 35008 | 8-10 | 2 |
| an orc centurion | mob | 35052 | 7-9 | 1 |
| a shriveled mummy | mob | 35079 | 10-12 | 1 |
| crypt mummy | mob | 35123 | 15-15 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Anumnan Dathry | 50-50 | fixed (later era) | g35037: 352035 |  | 100 | 0 | 280 | 2 | emulator data only, low |
| crypt mummy | 15-15 | stationaryPlaceholder | g35123: 352036 | dry bones skeleton 20, a ghoul 20, Obretl 10 | 55.56 | 0.43 | 1500 | - | emulator data only, low |
| Sandgiant Husam | 27-29 | roamingPlaceholder | g222635: 351999, 352006, 352016 and 1 more | a crypt mummy 15, a zombie 7, a zombie 8, a skeleton 16, dry bones skeleton 16, a ghoul 16 and 2 more | 3 | 0.09 | 280 | - | emulator data only, low |
| Saeko L`Vinec | 65-65 | fixed (later era) | g35131: 352129 |  | 100 | 0 | 280 | - | emulator data only, low |
| Terrorantula | 37-37 | roamingPlaceholder | g222280: 368004 | a desert tarantula 30, a sand scarab 30, a dune tarantula 30 | 10 | 0.08 | 280 | - | emulator data only, low |
| Obretl | 22-22 | stationaryPlaceholder (later era) | g35123: 352036 | dry bones skeleton 20, crypt mummy 50, a ghoul 20 | 10 | 0.08 | 1500 | - | emulator data only, low |
| Erg Bluntbruiser | 10-10 | roamingPlaceholder | g222387: 352001, 352002, 352004 and 2 more | an asp 15, a puma 17, a desert tarantula 17, a sand scarab 15, a dune tarantula 17, a desert madman 5 and 3 more | 2 | 0.08 | 280 | - | emulator data only, low |
| Scrounge | 8-8 | roamingPlaceholder | g222387: 352001, 352002, 352004 and 2 more | an asp 15, a puma 17, a desert tarantula 17, a sand scarab 15, a dune tarantula 17, a desert madman 5 and 3 more | 2 | 0.08 | 280 | - | emulator data only, low |
| a sand mummy | 14-16 | roamingPlaceholder | g222635: 351999, 352006, 352016 and 1 more | a crypt mummy 15, a zombie 7, a zombie 8, a skeleton 16, dry bones skeleton 16, Sandgiant Husam 3 and 2 more | 3 | 0.09 | 280 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: sro/Terrorantula.lua:8 | a terrorantuling (35069) | ?, ?, ? | 15 |
| takp-quests: sro/Terrorantula.lua:9 | a terrorantuling (35069) | ?, ?, ? | 15 |
| takp-quests: sro/Terrorantula.lua:10 | a terrorantuling (35069) | ?, ?, ? | 15 |
| takp-quests: sro/Terrorantula.lua:11 | a terrorantuling (35069) | ?, ?, ? | 15 |
| peq-quests: sro/#Saeko_L-Vinec.pl:6 | unresolved (35146) | 544, 233, -21 | 0 |
| peq-quests: sro/Terrorantula.lua:8 | a terrorantuling (35069) | ?, ?, ? | 15 |
| peq-quests: sro/Terrorantula.lua:9 | a terrorantuling (35069) | ?, ?, ? | 15 |
| peq-quests: sro/Terrorantula.lua:10 | a terrorantuling (35069) | ?, ?, ? | 15 |
| peq-quests: sro/Terrorantula.lua:11 | a terrorantuling (35069) | ?, ?, ? | 15 |

## Conditions and clock

Condition 1 SouthRoNight; Condition 2 SouthRoDay. Enable Day: hour 7, sets condition 2 to 1; Disable Day: hour 20, sets condition 2 to 0; Enable Night: hour 21, sets condition 1 to 1; Disable Night: hour 6, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 2 | circular | after the last waypoint it goes to the first | 35 | 1792 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 4 | 252 | none | 1 |

## Problems found

weightSum 8, floorMismatch 4. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
