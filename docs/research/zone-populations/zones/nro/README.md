# Northern Desert of Ro (`nro`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 146 | 164 |
| Path grids | 3 (21 waypoints) | 95 |
| Same place within 5 units | 25 | |
| Groups with several entries | 10 of 23 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 2 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 96, mob 37, merchant 7, guard 3, named 2, invisibleTrigger 1.

Respawn seconds in TAKP: 150 (120), 360 (24), 2 (1), 1200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 144 of 146 TAKP points. The next best convention supports 50. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 5 have geometry overhead, and 146 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/northro) (original date not shown, page edited by its current maintainer Aug 18th, 2020, so it is not firm period evidence). Listed types with no name match in either database: none. Listed notable NPCs with no match: Widow Mite.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Northern_Desert_of_Ro) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 150 s. Notables with no match: Widow Mite.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Murissa Sandwhisper | 34050 | 45 | 3712, 127, -24; 4027, 564, -24 | - |
| Spoolie Gee | 34051 | 45 | 3372, 489, -23 | - |
| Innkeep Tozie | 34052 | 45 | 3466, 489, -23 | - |
| Innkeep Valon | 34053 | 30 | 3415, 503, -23 | - |
| Juni Sandfisher | 34054 | 45 | 2185, -753, 9 | - |
| Tira Sandfisher | 34055 | 45 | 2294, -789, 4 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Brendyl | 34042 | 40 | 2876, 291, -25 | 1 |
| Guard Fintran | 34043 | 40 | 3458, 464, -25 | - |
| Guard Stoutman | 34045 | 40 | 3381, 460, -25 | 2 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a spiderling | animal | 34011 | 1-3 | 69 |
| a sand scarab hatchling | mob | 34048 | 4-6 | 69 |
| a gilla monster hatchling | mob | 34109 | 5-6 | 69 |
| a rattlesnake | animal | 34133 | 3-5 | 69 |
| a large rattlesnake | animal | 34022 | 5-7 | 64 |
| a sand scarab | mob | 34020 | 9-11 | 58 |
| an orc raider | mob | 34076 | 3-5 | 58 |
| a dune spiderling | animal | 34035 | 4-6 | 37 |
| a desert tarantula | animal | 34058 | 7-9 | 37 |
| a young gilla monster | mob | 34144 | 8-8 | 37 |
| a coyote | mob | 34001 | 1-3 | 32 |
| a decaying skeleton | mob | 34002 | 1-1 | 32 |
| a jackal | mob | 34013 | 3-5 | 32 |
| a desert spiderling | animal | 34028 | 1-3 | 32 |
| an armadillo | animal | 34069 | 2-2 | 32 |
| a young puma | animal | 34071 | 3-5 | 32 |
| a fire beetle | animal | 34072 | 2-2 | 32 |
| a moss snake | animal | 34075 | 1-1 | 32 |
| an asp | animal | 34009 | 7-11 | 27 |
| a giant rattlesnake | animal | 34031 | 7-11 | 27 |
| a brown asp | animal | 34044 | 11-11 | 27 |
| an orc warrior | mob | 34010 | 6-10 | 21 |
| a madman | mob | 34012 | 8-12 | 21 |
| a puma | animal | 34025 | 5-7 | 21 |
| a dune tarantula | animal | 34060 | 11-13 | 21 |
| a gilla monster | mob | 34116 | 9-11 | 21 |
| a deathfist warrior | mob | 34143 | 8-9 | 21 |
| a crypt mummy | mob | 34014 | 13-15 | 20 |
| a Dervish Cutthroat | mob | 34095, 34145, 34146, 34147, 34148, 34149, 34150, 34151 | 9-15 | 11 |
| a lesser mummy | mob | 34000 | 10-12 | 4 |
| a ghoul | mob | 34004 | 13-17 | 4 |
| a zombie | mob | 34005, 34015 | 6-10 | 4 |
| a skeleton | mob | 34008 | 4-6 | 4 |
| a sand giant | mob | 34006 | 33-37 | 2 |
| pirate runners skiff | mob | 843 | 60-60 | 1 |
| a Dervish Thug | mob | 34003 | 14-18 | 1 |

## Do not render

trees need no money (34121, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a lesser mummy | 10-12 | stationaryPlaceholder | g34008: 342730, 342731, 342809 and 1 more | a ghoul 25, a zombie 15, a skeleton 25, a zombie 10 | 25 | 0.69 | 360 | - | emulator data only, low |
| a Dervish Thug | 14-18 | stationaryPlaceholder | g222181: 342760 | a Dervish Cutthroat 12, a Dervish Cutthroat 12, a Dervish Cutthroat 7, a Dervish Cutthroat 7, a Dervish Cutthroat 9, a Dervish Cutthroat 7 and 2 more | 14 | 0.1 | 360 | - | emulator data only, low |
| a ghoul | 13-17 | stationaryPlaceholder | g34008: 342730, 342731, 342809 and 1 more | a lesser mummy 25, a zombie 15, a skeleton 25, a zombie 10 | 25 | 0.69 | 360 | - | emulator data only, low |
| a sand giant | 33-37 | roamingPlaceholder | g222533: 342766, 342782 | an asp 64, a large rattlesnake 32, a giant rattlesnake 32, a brown asp 32 | 4 | 0.06 | 150 | - | emulator data only, low |
| Dunedigger | 12-14 | roamingPlaceholder | g222504: 368106 | an orc warrior 16, a madman 16, a sand scarab 16, a puma 16, a dune tarantula 16, an orc raider 16 and 3 more | 1 | 0.01 | 360 | - | emulator data only, low |
| a skeleton | 4-6 | stationaryPlaceholder | g34008: 342730, 342731, 342809 and 1 more | a lesser mummy 25, a ghoul 25, a zombie 15, a zombie 10 | 25 | 0.69 | 360 | - | emulator data only, low |
| Puntar Sandfisher | 5-7 | fixed | g34033: 342866 |  | 100 | 0.69 | 360 | - | emulator data only, low |
| Guard Brendyl | 40-40 | fixed | g34042: 342858 |  | 100 | 0.69 | 360 | 1 | emulator data only, low |
| Guard Fintran | 40-40 | fixed | g34043: 342854 |  | 100 | 0.69 | 360 | - | emulator data only, low |
| Guard Stoutman | 40-40 | fixed | g34045: 342857 |  | 100 | 0.69 | 360 | 2 | emulator data only, low |
| Dorn B`Dynn | 15-16 | fixed | g34082: 342734 |  | 100 | 0.69 | 360 | - | emulator data only, low |
| Rahotep | 16-16 | roamingPlaceholder | g222504: 368106 | Dunedigger 1, an orc warrior 16, a madman 16, a sand scarab 16, a puma 16, a dune tarantula 16 and 3 more | 3 | 0.02 | 360 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| peq-quests: nro/#a_madman.lua:32 | unresolved (392104) | ?, ?, ? | 0 |
| peq-quests: nro/a_guardian_tormentor.lua:2 | unresolved (392107) | ?, ?, ? | 0 |
| peq-quests: nro/a_haunt.lua:2 | unresolved (392105) | ?, ?, ? | 0 |
| peq-quests: nro/a_spirit.lua:2 | unresolved (392106) | ?, ?, ? | 0 |

## Conditions and clock

Condition 1 pirate_runners_skiff. pirate_runners_skiff: hour 14, sets condition 1 to 1; pirate_runners_skiff_disable: hour 16, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 2 | circular | after the last waypoint it goes to the first | 2 | 14 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 5 | 63 | none | 1 |
| 3 | oneWayDepop | despawns at the end | 14 | 496 | 1, 2, 3, 4, 5, 6, 7, 8 and 6 more | 1 |

## Problems found

weightSum 7, floorMismatch 5. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
