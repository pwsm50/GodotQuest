# Oasis of Marr (`oasis`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 165 | 156 |
| Path grids | 2 (239 waypoints) | 99 |
| Same place within 5 units | 42 | |
| Groups with several entries | 11 of 28 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 4 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 76, animal 74, merchant 7, named 6, trainer 1, invisibleTrigger 1.

Respawn seconds in TAKP: 280 (145), 180 (8), 972 (5), 10 (3), 935 (2), 1012 (1), 27000 ± 9900 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 148 of 165 TAKP points. The next best convention supports 37. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

14 points are in water, 17 have geometry overhead, and 165 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/oasis) (original date not shown, page edited by its current maintainer Aug 25th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Lesser Mummies, Dry Bone Skeletons. Listed notable NPCs with no match: none.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Oasis_of_Marr) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 16:30, and warns that it is unreliable. TAKP's most common timer is 280 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Isslana | 37046 | 35 | 512, 71, 6 | - |
| Tran | 37056 | 35 | 542, -42, 6 | - |
| Transan | 37057 | 35 | 613, 51, 6 | - |
| Innkeep Tizzy | 37058 | 45 | -1306, -305, 8 | - |
| Innkeep Marnan | 37059 | 30 | -1320, -260, 8 | - |
| Gadallion | 37060 | 45 | 493, 0, 6 | - |
| Synthan | 37065 | 35 | 597, -5, 6 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Taldrik Stumpystout | 37061 | 61 | -1787, 1347, 63 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a puma | animal | 37022 | 5-7 | 94 |
| a desert madman | mob | 37024, 37166, 37167, 37168 | 8-12 | 77 |
| a orc warrior | mob | 37007 | 20-20 | 74 |
| an orc warrior | mob | 37018, 37035 | 11-20 | 74 |
| a sand giant | mob | 37000 | 33-37 | 68 |
| a sand scarab | mob | 37004 | 9-11 | 68 |
| a cistern asp | animal | 37048 | 9-13 | 68 |
| a dune tarantula | animal | 37006 | 11-13 | 57 |
| dry bones skeleton | mob | 37039 | 15-19 | 57 |
| an asp | animal | 37001 | 7-11 | 40 |
| an orc priest | mob | 37069 | 13-15 | 34 |
| a caiman | animal | 37027 | 11-13 | 23 |
| a crocodile | animal | 37042 | 13-15 | 23 |
| a deepwater crocodile | animal | 37108 | 17-21 | 23 |
| a deepwater caiman | animal | 37130 | 15-17 | 23 |
| a zombie | mob | 37003, 37005 | 6-10 | 11 |
| a ghoul | mob | 37107 | 13-17 | 11 |
| a shriveled mummy | mob | 37172 | 10-12 | 11 |
| a crypt mummy | mob | 37173 | 13-15 | 11 |
| a deepwater goblin | mob | 37002, 37146, 37170, 37171 | 33-37 | 8 |
| a spectre | mob | 37021 | 33-37 | 8 |
| a Dervish Cutthroat | mob | 37145, 37158, 37159, 37160, 37161, 37162, 37163, 37164 | 9-15 | 6 |
| a row boat | mob | 37064 | 50-50 | 3 |
| a Dervish Thug | mob | 37044 | 14-18 | 1 |
| a young ronin | mob | 37115 | 14-16 | 1 |

## Do not render

Rack Stonebelly (37149, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Barrel Barge | 50-50 | fixed (later era) | g37070: 343044 |  | 100 | 0 | 280 | 1 | emulator data only, low |
| Muckskimmer | 50-50 | fixed (later era) | g37095: 343043 |  | 100 | 0 | 280 | 1 | emulator data only, low |
| a Dervish Thug | 14-18 | stationaryPlaceholder | g222183: 343006 | a Dervish Cutthroat 20, a Dervish Cutthroat 20, a Dervish Cutthroat 20, a Dervish Cutthroat 20 | 20 | 0.12 | 280 | - | emulator data only, low |
| Mantrek Needlebender | 7-9 | fixed | g37092: 343055 |  | 100 | 0.62 | 280 | - | emulator data only, low |
| Lockjaw | 25-25 | roamingPlaceholder | g37027: 342962, 342966, 342967 and 12 more | a caiman 35, a crocodile 21, a deepwater crocodile 22, a deepwater caiman 21 | 1 | 0.09 | 280 | - | emulator data only, low |
| Lockjaw | 25-25 | roamingPlaceholder | g448314: 11449436, 11449437, 11449438 and 5 more | a caiman 24, a crocodile 25, a deepwater crocodile 25, a deepwater caiman 25 | 1 | 0.05 | 180 | - | emulator data only, low |
| Ranzall Netcaster | 7-9 | fixed | g37112: 343057 |  | 100 | 0.62 | 280 | - | emulator data only, low |
| a young ronin | 14-16 | stationaryPlaceholder (later era) | g37115: 343007 | a Dervish Cutthroat 13, a Dervish Cutthroat 13, a Dervish Cutthroat 7, a Dervish Cutthroat 7, a Dervish Cutthroat 9, a Dervish Cutthroat 6 and 2 more | 14 | 0.09 | 280 | - | emulator data only, low |
| Hurgo Felcind | 7-9 | fixed | g37137: 343052 |  | 100 | 0.62 | 280 | - | emulator data only, low |
| Hatar | 21-23 | roamingPlaceholder | g37048: 342969, 343000, 343004 and 14 more | a sand giant 3, a sand scarab 37, a dune tarantula 7, a puma 17, dry bones skeleton 22, a cistern asp 13 | 1 | 0.11 | 280 | - | emulator data only, low |
| Cazel | 51-51 | fixed (later era) | g37157: 343024 |  | 100 | 0 | 27000 ± 9900 | - | emulator data only, low |

## Conditions and clock

Condition 1 Barrel_Barge; Condition 2 Muckskimmer. EnableBarrel: hour 18, sets condition 1 to 1; DisableBarrel: hour 15, sets condition 1 to 0; EnableMuck: hour 15, sets condition 2 to 1; DisableMuck: hour 18, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 2 | random | picks any other waypoint | 227 | 1332 | none | 26 |
| 1 | oneWayDepop | despawns at the end | 12 | 559 | 1, 2, 3, 4, 5, 6, 7, 8 and 4 more | 2 |

## Problems found

weightSum 3, floorMismatch 15. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
