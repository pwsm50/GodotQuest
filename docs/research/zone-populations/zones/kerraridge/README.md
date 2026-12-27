# Kerra Isle (`kerraridge`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Era: opened 1999-03-16, revamped 2000-04-10 (medium confidence). Completely revamped on 2000-04-10 with new quests and faction. Later databases describe the revamp, so the launch population is not represented.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 155 | 155 |
| Path grids | 4 (579 waypoints) | 11 |
| Same place within 5 units | 143 | |
| Groups with several entries | 12 of 59 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 2 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 108, animal 24, questNpc 13, named 6, merchant 3, guard 1.

Respawn seconds in TAKP: 1200 (133), 480 (21), 138600 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 150 of 155 TAKP points. The next best convention supports 20. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

5 points are in water, 84 have geometry overhead, and 148 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/kerraisle.html) (text 05/27/01, map 04/12/00). Listed types with no name match in either database: All types of Kerrans, Ghazi and Ghazi Shaman, Ademzada and  Ademzada Shaman. Listed notable NPCs with no match: Lord Gonga, Sharptooth, Jojo, Kerran Missal, Donla Starfire, Kerran Mirrah.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Kerra_Isle) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 17:45, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Roary Fishpouncer | 74069 | 13 | 632, -680, 17 | - |
| Raarrk | 74070 | 35 | 108, 131, 3 | - |
| Melixis | 74076 | 20 | 519, 179, 17 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| a gorilla guard | 74090 | 16-18 | 508, 462, 4 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Kirran Mirrah | 74000 | 14-16 | 392, -647, 22 | - |
| Marl Kastane | 74001 | 60 | 565, 63, 18 | - |
| Wislen Mamluk | 74005 | 14 | -203, -86, 9 | - |
| Urkath Greyface | 74022 | 18 | 309, 127, 9 | - |
| Iffrir Soulcaller | 74023 | 18 | 85, 118, 4 | - |
| Erfer Longclaw | 74024 | 18 | 93, 132, 3 | - |
| Feren | 74028 | 14 | -737, -195, 3 | - |
| Falthrik Lothoro | 74030 | 20 | 210, 25, 3 | - |
| Shazda Asad | 74032 | 23 | 398, -276, 4 | - |
| Errrak Thickshank | 74055 | 17 | -95, 282, 5 | - |
| Graalf Sharpclaw | 74057 | 14 | -78, 281, 5 | - |
| Feskr Drinkmaker | 74058 | 15 | 109, 42, 19 | - |
| Allix | 74073 | 13 | -148, 273, 3 | - |
| Thalith Mamluk | 74074 | 14 | -174, 106, 9 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a kerran mamluk | mob | 74006 | 11-13 | 12 |
| a kerran pasdar | mob | 74059, 74121 | 17-19 | 12 |
| a kerran ghulam | mob | 74062 | 14-17 | 11 |
| a kerran ghazi shaman | mob | 74012 | 17-19 | 9 |
| a kerran awrat | mob | 74008 | 11-13 | 8 |
| a kerran mujahed | mob | 74026 | 19-21 | 7 |
| a kerra puma | animal | 74065 | 15-17 | 7 |
| a kerran pazdar shaman | mob | 74038 | 17-21 | 6 |
| a kobold prisoner | mob | 74079 | 3-5 | 6 |
| a venomous spikefish | mob | 74002 | 13-15 | 5 |
| a kerran pazdar | mob | 74050 | 17-19 | 5 |
| a kerran `amir | mob | 74086 | 19-21 | 5 |
| a kerran ispusar | mob | 74111 | 14-16 | 4 |
| a kerran gorilla | animal | 74019 | 16-18 | 3 |
| a wild tiger | animal | 74056 | 15-17 | 3 |
| wharf rat | animal | 74068 | 11-15 | 3 |
| a Kerran ghazi | mob | 74078 | 17-19 | 3 |
| fang tooth | mob | 74122 | 15-15 | 3 |
| a kerran amira priestess | mob | 74123 | 21-23 | 3 |
| kerran tseq | mob | 74004, 74119 | 12-12 | 2 |
| a kerran pazhal | mob | 74061 | 16-18 | 2 |
| a kerra lion | animal | 74085 | 19-21 | 2 |
| a gorilla protector | animal | 74091 | 16-18 | 2 |
| a kerran amira protector | mob | 74093 | 19-21 | 2 |
| a kerran amira guardian | mob | 74094 | 19-21 | 2 |
| a kerran ghazi`amir | mob | 74097 | 19-21 | 2 |
| a kerran ademzada | mob | 74109 | 17-19 | 2 |
| kerran tiger spahi | animal | 74033 | 22-22 | 1 |
| a patrolling tiger | animal | 74036 | 15-17 | 1 |
| a banished kerran | mob | 74040 | 20-20 | 1 |
| a tiger | animal | 74060 | 15-17 | 1 |
| drunken ghulam | mob | 74066 | 17-17 | 1 |
| a Kerran puzhal | mob | 74075 | 17-18 | 1 |
| dozing ghulam | mob | 74082 | 17-17 | 1 |
| a kerran ademzada`amir | mob | 74098 | 20-21 | 1 |
| a kerran ahmad shaman | mob | 74099 | 20-21 | 1 |
| a Kerran ademzada shaman | mob | 74108 | 17-19 | 1 |
| a kerran gorilla shaman | animal | 74110 | 17-18 | 1 |
| a catfisher | mob | 74112 | 1-3 | 1 |
| a kerran sha`rr apprentice | mob | 74117 | 21-23 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Kirran Mirrah | 14-16 | stationaryPlaceholder | g222392: 338950 | a kerran awrat 75 | 25 | 0.16 | 1200 | - | emulator data only, low |
| Marl Kastane | 60-60 | fixed (later era) | g223443: 368299 |  | 100 | 0 | 138600 | - | emulator data only, low |
| High Princess Mitty | 23-23 | stationaryPlaceholder | g74116: 338870 | Khonza Mitty of Kerra 25, a kerran amira priestess 75 | 25 | 0.16 | 1200 | - | emulator data only, low |
| The Kerran Sha`rr | 22-22 | stationaryPlaceholder | g74117: 338911 | a kerran sha`rr apprentice 80 | 20 | 0.13 | 1200 | - | emulator data only, low |
| Spikefish | 13-13 | stationaryPlaceholder | g74029: 338961, 338974, 338999 and 2 more | a venomous spikefish 10, Razortooth 5 | 94.44 | 3.09 | 480 | - | emulator data only, low |
| Maugarim | 25-25 | fixed (later era) | g74041: 338864 |  | 100 | 0 | 1200 | - | partly corroborated, low |
| a kerran amira protector | 19-21 | stationaryPlaceholder | g225880: 338871, 338872 | a kerran amira guardian 34, a kerran amira priestess 33 | 33 | 0.43 | 1200 | - | emulator data only, low |
| a kerran amira guardian | 19-21 | stationaryPlaceholder | g225880: 338871, 338872 | a kerran amira protector 33, a kerran amira priestess 33 | 34 | 0.44 | 1200 | - | emulator data only, low |
| Jo Jo | 18-18 | stationaryPlaceholder | g74060: 338921 | a tiger 80 | 20 | 0.13 | 1200 | - | emulator data only, low |
| Alrik Pasdar | 21-21 | stationaryPlaceholder | g448310: 338971 | a kerran ghulam 98 | 2 | 0.01 | 1200 | - | emulator data only, low |
| Hamed Grarr | 21-21 | stationaryPlaceholder | g74099: 338878 | a kerran ahmad shaman 75 | 25 | 0.16 | 1200 | - | emulator data only, low |
| Lord Gongo | 20-20 | stationaryPlaceholder | g74110: 338927 | a kerran gorilla shaman 70 | 30 | 0.2 | 1200 | - | emulator data only, low |
| Khonza Mitty of Kerra | 23-23 | stationaryPlaceholder (later era) | g74116: 338870 | High Princess Mitty 25, a kerran amira priestess 75 | 20 | 0.13 | 1200 | - | partly corroborated, low |
| Razortooth | 15-15 | stationaryPlaceholder | g74029: 338961, 338974, 338999 and 2 more | a venomous spikefish 10, Spikefish 85 | 5.56 | 0.18 | 480 | - | emulator data only, low |
| fang tooth | 15-15 | roamingPlaceholder | g74068: 338958, 338959, 338960 | wharf rat 90 | 10 | 0.2 | 480 | 12, 14, 13 | emulator data only, low |
| a kerran amira priestess | 21-23 | stationaryPlaceholder | g74116: 338870 | High Princess Mitty 25, Khonza Mitty of Kerra 25 | 75 | 0.49 | 1200 | - | emulator data only, low |
| a kerran amira priestess | 21-23 | stationaryPlaceholder | g225880: 338871, 338872 | a kerran amira protector 33, a kerran amira guardian 34 | 33 | 0.43 | 1200 | - | emulator data only, low |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 5 | circular | after the last waypoint it goes to the first | 548 | 94 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 12 | 68 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 12 | 214 | none | 1 |
| 13 | patrol | reverses at each end | 7 | 78 | none | 1 |

## Problems found

weightSum 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
