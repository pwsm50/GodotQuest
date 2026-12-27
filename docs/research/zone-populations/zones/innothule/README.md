# Innothule Swamp (`innothule`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 225 | 183 |
| Path grids | 6 (107 waypoints) | 130 |
| Same place within 5 units | 19 | |
| Groups with several entries | 11 of 21 | |
| Linked pools | 1 | not in export |
| Points gated to a later expansion | 4 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 211, named 7, questNpc 3, guard 2, animal 1, merchant 1.

Respawn seconds in TAKP: 145 (207), 30 (6), 360 (5), 1440 (4), 1200 (1), 43200 ± 32400 (1), 145 ± 20 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 206 of 225 TAKP points. The next best convention supports 95. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

53 points are in water, 12 have geometry overhead, and 225 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/innothule.html) (text 02/08/03, map 02/08/03). Listed types with no name match in either database: Zombies, Large Snakes, Burly Kobolds, Larval Bleeder, Feral Bleeder, Tough Skinned  Larvae. Listed notable NPCs with no match: Bunk Oden, Jyle Windstrider, ? Kinsle, Jojounga, Troll Captain.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Innothule_Swamp) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 145 s. Notables with no match: Jojoojojgogogoguna.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Stragak | 46036 | 45 | 1168, 539, 21 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| a froglok guard | 46051 | 4-6 | 180, -766, -8; 156, -768, -8 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Basher Sklama | 46002 | 50 | -2568, -321, -16 | - |
| Dark Deathsinger | 46007 | 25 | -2590, 176, -24 | - |
| Lynuga | 46028 | 32 | -2533, -652, -16 | 6 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a froglok tad | mob | 46014 | 1-1 | 163 |
| a froglok | mob | 46089 | 2-4 | 137 |
| a decaying skeleton | mob | 46008 | 1-1 | 127 |
| a lesser kobold | mob | 46026 | 2-2 | 103 |
| a water moccasin | animal | 46041 | 4-6 | 102 |
| a fungus spore | mob | 46017 | 1-1 | 101 |
| a giant rat | animal | 46218 | 2-4 | 101 |
| giant water moccasin | animal | 46019 | 7-9 | 94 |
| a swamp alligator | animal | 46065 | 3-5 | 94 |
| fungus man tracker | mob | 46072 | 4-6 | 94 |
| a froglok fisherman | mob | 46046 | 4-6 | 38 |
| a bull alligator | animal | 46005 | 8-10 | 35 |
| a froglok forager | mob | 46013 | 5-7 | 35 |
| a large rat | animal | 46025 | 1-1 | 34 |
| a young water moccasin | animal | 46042 | 1-1 | 33 |
| a snake | animal | 46035 | 1-1 | 32 |
| a kobold hunter | mob | 46219 | 6-8 | 29 |
| a fat alligator | animal | 46010 | 8-10 | 6 |
| a shadowed man | mob | 46000, 46032, 46033, 46189 | 24-26 | 4 |
| a lesser mummy | mob | 46012 | 10-12 | 2 |
| a zombie | mob | 46045 | 8-10 | 2 |
| a skeleton | mob | 46154 | 4-6 | 2 |
| a troll slayer | mob | 46040 | 7-11 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Basher Oggrik | 50-50 | fixed | g46001: 337411 |  | 100 | 0.46 | 1440 | - | emulator data only, low |
| Basher Sklama | 50-50 | fixed | g46002: 337410 |  | 100 | 0.46 | 1440 | - | emulator data only, low |
| Basher Smag | 50-50 | fixed | g46003: 337412 |  | 100 | 0.46 | 1440 | - | emulator data only, low |
| Basher Trak | 50-50 | fixed | g46004: 337413 |  | 100 | 0.46 | 1440 | - | emulator data only, low |
| Tann Cellus | 13-13 | roamingPlaceholder | g46038: 337283 | Rell Ostodl 6, Gwynn Marthank 6, Bunk Odon 6, Sylp Tyanathin 6, Zepin Winsle 14, Peltin Funter 7 and 7 more | 6 | 0.03 | 1200 | 3 | emulator data only, low |
| Dark Deathsinger | 25-25 | fixed | g46007: 337414 |  | 100 | 0.46 | 360 | - | emulator data only, low |
| Rell Ostodl | 14-14 | roamingPlaceholder | g46038: 337283 | Tann Cellus 6, Gwynn Marthank 6, Bunk Odon 6, Sylp Tyanathin 6, Zepin Winsle 14, Peltin Funter 7 and 7 more | 6 | 0.03 | 1200 | 3 | emulator data only, low |
| Forager Grikk | 2-4 | fixed | g222185: 367980 |  | 100 | 0.46 | 145 ± 20 | 1 | emulator data only, low |
| a lesser mummy | 10-12 | stationaryPlaceholder | g46154: 337351, 337407 | a zombie 40, a skeleton 40 | 20 | 0.18 | 145 | - | emulator data only, low |
| Gwynn Marthank | 11-11 | roamingPlaceholder | g46038: 337283 | Tann Cellus 6, Rell Ostodl 6, Bunk Odon 6, Sylp Tyanathin 6, Zepin Winsle 14, Peltin Funter 7 and 7 more | 6 | 0.03 | 1200 | 3 | emulator data only, low |
| Bunk Odon | 13-13 | roamingPlaceholder | g46038: 337283 | Tann Cellus 6, Rell Ostodl 6, Gwynn Marthank 6, Sylp Tyanathin 6, Zepin Winsle 14, Peltin Funter 7 and 7 more | 6 | 0.03 | 1200 | 3 | emulator data only, low |
| Sylp Tyanathin | 13-13 | roamingPlaceholder | g46038: 337283 | Tann Cellus 6, Rell Ostodl 6, Gwynn Marthank 6, Bunk Odon 6, Zepin Winsle 14, Peltin Funter 7 and 7 more | 6 | 0.03 | 1200 | 3 | emulator data only, low |
| Zepin Winsle | 9-9 | roamingPlaceholder | g46038: 337283 | Tann Cellus 6, Rell Ostodl 6, Gwynn Marthank 6, Bunk Odon 6, Sylp Tyanathin 6, Peltin Funter 7 and 7 more | 14 | 0.06 | 1200 | 3 | emulator data only, low |
| Peltin Funter | 13-13 | roamingPlaceholder | g46038: 337283 | Tann Cellus 6, Rell Ostodl 6, Gwynn Marthank 6, Bunk Odon 6, Sylp Tyanathin 6, Zepin Winsle 14 and 7 more | 7 | 0.03 | 1200 | 3 | emulator data only, low |
| Jars Legola | 11-11 | roamingPlaceholder | g46038: 337283 | Tann Cellus 6, Rell Ostodl 6, Gwynn Marthank 6, Bunk Odon 6, Sylp Tyanathin 6, Zepin Winsle 14 and 7 more | 7 | 0.03 | 1200 | 3 | emulator data only, low |
| Fandl Arathin | 11-11 | roamingPlaceholder | g46038: 337283 | Tann Cellus 6, Rell Ostodl 6, Gwynn Marthank 6, Bunk Odon 6, Sylp Tyanathin 6, Zepin Winsle 14 and 7 more | 7 | 0.03 | 1200 | 3 | emulator data only, low |
| Hogus Durmas | 12-13 | roamingPlaceholder | g46038: 337283 | Tann Cellus 6, Rell Ostodl 6, Gwynn Marthank 6, Bunk Odon 6, Sylp Tyanathin 6, Zepin Winsle 14 and 7 more | 7 | 0.03 | 1200 | 3 | emulator data only, low |
| Jyle Windstorm | 8-8 | roamingPlaceholder | g46038: 337283 | Tann Cellus 6, Rell Ostodl 6, Gwynn Marthank 6, Bunk Odon 6, Sylp Tyanathin 6, Zepin Winsle 14 and 7 more | 7 | 0.03 | 1200 | 3 | emulator data only, low |
| Lynuga | 32-32 | fixed | g222184: 367979 |  | 100 | 0.46 | 43200 ± 32400 | 6 | partly corroborated, low |
| Slayer Captain | 14-16 | roamingPlaceholder | g222273: 368003 | a decaying skeleton 16, a lesser kobold 16, a water moccasin 17, a young water moccasin 17, a giant rat 17 | 17 | 0.08 | 145 | 5 | emulator data only, low |
| Tal Godin | 14-14 | roamingPlaceholder | g46038: 337283 | Tann Cellus 6, Rell Ostodl 6, Gwynn Marthank 6, Bunk Odon 6, Sylp Tyanathin 6, Zepin Winsle 14 and 7 more | 7 | 0.03 | 1200 | 3 | emulator data only, low |
| a troll slayer | 7-11 | roamingPlaceholder | g222187: 337361 | a large rat 20, a lesser kobold 20, a water moccasin 20, a froglok fisherman 20 | 20 | 0.09 | 145 | 4 | partly corroborated, low |
| Zimbittle | 9-11 | fixed | g46044: 337403 |  | 100 | 0.46 | 145 | 2 | partly corroborated, low |
| a zombie | 8-10 | stationaryPlaceholder | g46154: 337351, 337407 | a lesser mummy 20, a skeleton 40 | 40 | 0.37 | 145 | - | emulator data only, low |
| Jojongua | 18-18 | linkedPool | g222186: 337213, 337216, 369193 and 3 more | a bull alligator 10, a fat alligator 5, a froglok forager 15, a lesser kobold 12, a water moccasin 15, a froglok 15 and 1 more | 13 | 0.12 | 30 | - | emulator data only, low |
| Spore Guardian | 10-10 | roamingPlaceholder | g46017: 337217, 337265, 337322 and 4 more | a fungus spore 90 | 10 | 0.32 | 145 | - | partly corroborated, low |
| a skeleton | 4-6 | stationaryPlaceholder | g46154: 337351, 337407 | a lesser mummy 20, a zombie 40 | 40 | 0.37 | 145 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: innothule/Basher_Sklama.lua:6 | a skeleton (52125) | 216, -1757, -19.8 | 0 |
| peq-quests: innothule/Basher_Sklama.lua:6 | unresolved (46108) | -6.7, -1422, -12.25 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 3 | oneWayRepop | despawns at the end and starts its respawn timer | 31 | 1123 | 6, 10, 19, 26 | 1 |
| 4 | oneWayRepop | despawns at the end and starts its respawn timer | 21 | 2054 | 1 | 1 |
| 2 | circular | after the last waypoint it goes to the first | 3 | 483 | 2 | 1 |
| 6 | oneWayRepop | despawns at the end and starts its respawn timer | 15 | 1018 | 13, 15 | 1 |
| 1 | circular | after the last waypoint it goes to the first | 16 | 883 | none | 1 |
| 5 | oneWayRepop | despawns at the end and starts its respawn timer | 21 | 1355 | 1 | 1 |

## Problems found

weightSum 3, missingGrid 1, floorMismatch 18, offMesh 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
