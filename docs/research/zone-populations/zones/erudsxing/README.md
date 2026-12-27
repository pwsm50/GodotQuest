# Erud's Crossing (`erudsxing`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 110 | 87 |
| Path grids | 37 (1064 waypoints) | 57 |
| Same place within 5 units | 17 | |
| Groups with several entries | 9 of 36 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 5 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 72, mob 20, named 13, questNpc 3, guard 1, merchant 1.

Respawn seconds in TAKP: 1200 (65), 360 (32), 60 (6), 300 (2), 10 (1), 600 (1), 6000 (1), 7200 (1), 7200 ± 360 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 46 of 110 TAKP points. The next best convention supports 8. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

70 points are in water, 3 have geometry overhead, and 106 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/erudscrossing.html) (text 06/03/01, map 07/23/00). Listed types with no name match in either database: Kerra Isle Spiders, Will o' Wisps, various named Kerrans, Mermaid, Giant Pirhanas, Hammerhead  Sharks. Listed notable NPCs with no match: Oogla, necro bat.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Erud%27s_Crossing) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Renna | 98038 | 16 | -1478, 857, 14 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Captain Vekeros | 98027 | 9-11 | -1217, 3351, -292 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Ooglyn | 98009 | 45 | -919, 1635, 58 | - |
| Nifta | 98037 | 15-17 | -1601, 966, 34 | - |
| Yelesom Paust | 98044 | 20 | -1174, 1240, 56 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a shark | animal | 98007 | 13-17 | 50 |
| a piranha | animal | 98105 | 2-2 | 48 |
| a killer shark | animal | 98003 | 38-42 | 47 |
| a fish | animal | 98014 | 1-1 | 42 |
| a zombie sailor | mob | 98013, 98112 | 9-11 | 21 |
| a kerra snake | animal | 98017 | 7-9 | 20 |
| a kerra spider | animal | 98018 | 10-12 | 20 |
| a vampire bat | animal | 98020, 98115 | 8-11 | 20 |
| a skeleton sailor | mob | 98117 | 9-11 | 18 |
| a willowisp | mob | 98042 | 9-11 | 6 |
| a giant piranha | animal | 98090 | 2-4 | 6 |
|  | mob | 98000, 98103 | 60-60 | 5 |
| a seahorse | mob | 98032 | 7-9 | 3 |
| a thought bleeder | mob | 98116 | 4-4 | 2 |
| a frantic kerran | mob | 98022 | 19-19 | 1 |
| a plague shark | animal | 98028 | 33-35 | 1 |
| a row boat | mob | 98102 | 50-50 | 1 |
| an island madman | mob | 98109 | 8-12 | 1 |
| an erudite madman | mob | 98110 | 16-18 | 1 |
| a fire elemental | mob | 98111, 98114 | 9-18 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Sea King | 50-50 | fixed | g222330: 368022 |  | 100 | 0.95 | 1200 | 5 | emulator data only, low |
| Sea King | 50-50 | fixed | g222332: 368024 |  | 100 | 0.95 | 1200 | 7 | emulator data only, low |
| Golden Maiden | 50-50 | fixed | g222331: 368023 |  | 100 | 0.95 | 1200 | 5 | emulator data only, low |
| Golden Maiden | 50-50 | fixed | g222333: 368025 |  | 100 | 0.95 | 1200 | 7 | emulator data only, low |
| Nomala | 3-5 | fixed | g98004: 330890 |  | 100 | 0.95 | 7200 | 1 | emulator data only, low |
| Ooglyn | 45-45 | fixed (later era) | g98009: 330793 |  | 100 | 0 | 7200 ± 360 | - | emulator data only, low |
| Kerra Isle beetle | 2-2 | roamingPlaceholder | g98017: 330797, 330798, 330799 and 15 more | a zombie sailor 8, a kerra snake 25, a kerra spider 25, a vampire bat 37, a vampire bat 3, a skeleton sailor 2 | 1-4h: 0; 5-18h: 10; 19-24h: 0 |  | 360 | 18, 19, 20, 9, 21, 23, 10, 11, 22, 12, 13, 14, 24, 25, 15, 16, 26, 27 | emulator data only, low |
| Hojo | 14-16 | fixed | g98034: 330882 |  | 100 | 0.95 | 360 | 2 | emulator data only, low |
| Milla | 13-15 | fixed | g98035: 330883 |  | 100 | 0.95 | 360 | 3 | emulator data only, low |
| Monala | 15-17 | fixed | g98036: 330884 |  | 100 | 0.95 | 360 | - | emulator data only, low |
| Kala | 14-16 | fixed | g98039: 330887 |  | 100 | 0.95 | 360 | - | emulator data only, low |
| Jarra | 13-15 | fixed | g98040: 330888 |  | 100 | 0.95 | 360 | - | emulator data only, low |
| Tolo | 15-17 | fixed | g98041: 330889 |  | 100 | 0.95 | 360 | - | emulator data only, low |
| Zombie Sailor | 9-11 | fixed | g98108: 330811, 330812 |  | 100 | 1.9 | 1200 | - | emulator data only, low |
| an island madman | 8-12 | roamingPlaceholder | g222480: 330822 | a kerra snake 25, a kerra spider 25, a vampire bat 23, an erudite madman 5, a thought bleeder 2 | 20 | 0.19 | 360 | 8 | emulator data only, low |
| an erudite madman | 16-18 | roamingPlaceholder | g222480: 330822 | a kerra snake 25, a kerra spider 25, a vampire bat 23, an island madman 20, a thought bleeder 2 | 5 | 0.05 | 360 | 8 | emulator data only, low |
| a fire elemental | 9-18 | roamingPlaceholder | g222481: 330796 | a kerra snake 20, a kerra spider 20, a vampire bat 20, a thought bleeder 5 | 35 | 0.33 | 360 | 17 | emulator data only, low |
| Hastashi | 16-20 | roamingPlaceholder | g225827: 330843 | a seahorse 75 | 25 | 0.24 | 600 | 37 | emulator data only, low |
| a thought bleeder | 4-4 | roamingPlaceholder | g222481: 330796 | a kerra snake 20, a kerra spider 20, a vampire bat 20, a fire elemental 25, a fire elemental 10 | 5 | 0.05 | 360 | 17 | emulator data only, low |
| a thought bleeder | 4-4 | roamingPlaceholder | g222480: 330822 | a kerra snake 25, a kerra spider 25, a vampire bat 23, an island madman 20, an erudite madman 5 | 2 | 0.02 | 360 | 8 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: erudsxing/Abe_the_Abandoned.lua:36 | a greater spirit (98052) | 4175, -1587, -280 | 0 |
| takp-quests: erudsxing/Froham_the_Forgotten.lua:33 | Abe the Abandoned (98050) | 4169, -1585, -284 | 0 |
| takp-quests: erudsxing/Ooglyn.lua:28 | Srafen the Soaked (98046) | 4196, -1586, -280 | 0 |
| takp-quests: erudsxing/Srafen_the_Soaked.lua:38 | Dillon the Drowned (98051) | 4186, -1562, -280 | 0 |
| takp-quests: erudsxing/Srafen_the_Soaked.lua:47 | Froham the Forgotten (98047) | 4170, -1584, -286 | 0 |
| peq-quests: erudsxing/Abe_the_Abandoned.lua:37 | a greater spirit (98052) | 4176.4, -1563.6, -291.4 | 0 |
| peq-quests: erudsxing/Froham_the_Forgotten.lua:33 | Abe the Abandoned (98050) | 4209.4, -1575.5, -289.4 | 0 |
| peq-quests: erudsxing/Ooglyn.lua:30 | Srafen the Soaked (98046) | 4209.4, -1575.5, -289.4 | 0 |
| peq-quests: erudsxing/Srafen_the_Soaked.lua:38 | Dillon the Drowned (98051) | 4198.4, -1563.4, -291.5 | 0 |
| peq-quests: erudsxing/Srafen_the_Soaked.lua:47 | Froham the Forgotten (98047) | 4208.8, -1588.6, -291.7 | 0 |

## Conditions and clock

Condition 1 Sea-Golden; Condition 2 Golden-Sea. EnableSea-Golden: hour 20, sets condition 1 to 1; DisableSea-Golden: hour 16, sets condition 1 to 0; EnableGolden-Sea: hour 16, sets condition 2 to 1; DisableGolden-Sea: hour 20, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 40 | random | picks any other waypoint | 200 | 1780 | 1, 2, 3, 4, 5, 6, 7, 8 and 190 more | 5 |
| 17 | patrol | reverses at each end | 27 | 397 | none | 1 |
| 18 | patrol | reverses at each end | 13 | 407 | none | 1 |
| 19 | patrol | reverses at each end | 12 | 250 | none | 1 |
| 20 | patrol | reverses at each end | 10 | 361 | none | 1 |
| 9 | patrol | reverses at each end | 9 | 200 | none | 1 |
| 21 | patrol | reverses at each end | 11 | 355 | none | 1 |
| 23 | patrol | reverses at each end | 23 | 384 | none | 1 |
| 10 | patrol | reverses at each end | 14 | 290 | none | 1 |
| 11 | patrol | reverses at each end | 14 | 576 | none | 1 |
| 22 | patrol | reverses at each end | 16 | 354 | none | 1 |
| 12 | patrol | reverses at each end | 15 | 338 | none | 1 |
| 13 | patrol | reverses at each end | 21 | 377 | none | 1 |
| 28 | patrol | reverses at each end | 28 | 668 | 9 | 1 |
| 29 | patrol | reverses at each end | 13 | 982 | none | 1 |
| 30 | patrol | reverses at each end | 9 | 896 | 5 | 1 |
| 31 | patrol | reverses at each end | 9 | 512 | none | 1 |
| 32 | patrol | reverses at each end | 7 | 346 | none | 1 |
| 8 | patrol | reverses at each end | 23 | 605 | none | 1 |
| 35 | random | picks any other waypoint | 11 | 314 | none | 1 |
| 14 | patrol | reverses at each end | 8 | 346 | none | 1 |
| 24 | patrol | reverses at each end | 15 | 377 | none | 1 |
| 25 | patrol | reverses at each end | 18 | 461 | none | 1 |
| 15 | patrol | reverses at each end | 7 | 426 | none | 1 |
| 36 | random | picks any other waypoint | 2 | 335 | 1, 2 | 3 |
| 41 | random | picks any other waypoint | 200 | 707 | 1, 2, 3, 4, 5, 6, 7, 8 and 192 more | 5 |
| 37 | random | picks any other waypoint | 4 | 79 | none | 1 |
| 38 | centerPoint | alternates between waypoint 1 and a random waypoint | 5 | 79 | 1 | 1 |
| 39 | centerPoint | alternates between waypoint 1 and a random waypoint | 5 | 78 | 1 | 1 |
| 16 | patrol | reverses at each end | 11 | 400 | none | 1 |
| 26 | patrol | reverses at each end | 14 | 386 | none | 1 |
| 27 | patrol | reverses at each end | 14 | 367 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 112 | 143 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 111 | 429 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 28 | 144 | none | 1 |
| 5 | oneWayDepop | despawns at the end | 4 | 1637 | 1, 2, 3, 4 | 2 |
| 7 | oneWayDepop | despawns at the end | 21 | 647 | 1, 2, 3, 4, 5, 6, 7, 8 and 13 more | 2 |

## Problems found

floorMismatch 5, duplicatePoint 2. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
