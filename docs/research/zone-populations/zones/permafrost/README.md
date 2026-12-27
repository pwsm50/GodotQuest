# Permafrost Caverns (`permafrost`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 219 | 231 |
| Path grids | 4 (63 waypoints) | 6 |
| Same place within 5 units | 199 | |
| Groups with several entries | 20 of 41 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 3 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 176, animal 32, guard 4, named 4, invisibleTrigger 2, questNpc 1.

Respawn seconds in TAKP: 1200 (201), 14400 (15), 5112 (1), 604800 ± 21600 (1), 172800 ± 86400 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 202 of 219 TAKP points. The next best convention supports 44. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 219 have geometry overhead, and 219 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/permafrost) (original date not shown, page edited by its current maintainer Aug 16th, 2020, so it is not firm period evidence). Listed types with no name match in either database: none. Listed notable NPCs with no match: Goblin Jail Master.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Permafrost_Keep) zone page timer: 7:05. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 22:00, and warns that it is unreliable. TAKP's most common timer is 1200 s. Notables with no match: Goblin Jail Master.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| an elite goblin guard | 73003 | 25-29 | 602, -294, -16; 636, -227, -38; 660, -314, -38 and 2 more | - |
| an elite honor guard | 73004 | 30 | 602, -294, -16; 636, -227, -38; 660, -314, -38 and 2 more | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Scout Janomin | 73083 | 15 | -232, -24, 4 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| an ice goblin | mob | 73001, 73002, 73019, 73223 | 10-24 | 142 |
| a goblin diviner | mob | 73203, 73226 | 12-17 | 138 |
| a goblin mendicant | mob | 73016, 73225 | 13-18 | 136 |
| a goblin evoker | mob | 73026, 73224 | 16-22 | 126 |
| a goblin priest | mob | 73028 | 18-22 | 100 |
| a goblin wizard | mob | 73044 | 22-26 | 98 |
| a goblin prelate | mob | 73071 | 23-25 | 97 |
| an ice giant | mob | 73069, 73217, 73218 | 32-50 | 12 |
| a giant polar bear | animal | 73050 | 43-47 | 11 |
| an ice giant priest | mob | 73056 | 49-50 | 7 |
| an ice giant magus | mob | 73062, 73219 | 42-51 | 7 |
| an icy terror | mob | 73033 | 48-50 | 6 |
| a dire pup | mob | 73048 | 12-13 | 6 |
| a dire wolf | animal | 73036 | 17-21 | 5 |
| a young dire wolf | animal | 73088 | 14-18 | 5 |
| a giant dire wolf | animal | 73094 | 43-47 | 5 |
| giant wooly spider | animal | 73065 | 43-47 | 4 |
| a goblin champion | mob | 73000 | 35-35 | 3 |
| an ice giant youth | mob | 73079 | 33-33 | 3 |
| a large dire wolf | animal | 73216 | 21-22 | 2 |
| a goblin warlock | mob | 73221, 73222 | 20-29 | 2 |
| the goblin sage | mob | 73013 | 28-28 | 1 |
| a goblin scryer | mob | 73022 | 24-25 | 1 |
| an injured polar bear | animal | 73023 | 46-46 | 1 |
| an icy goblin | mob | 73032 | 24-26 | 1 |
| a priest of Nagafen | mob | 73058 | 49-49 | 1 |
| an ice giant diplomat | mob | 73061 | 35-35 | 1 |
| a goblin preacher | mob | 73068 | 24-24 | 1 |
| a goblin patriarch | mob | 73102 | 30-30 | 1 |
| a goblin jailmaster | mob | 73104 | 20-20 | 1 |
| a goblin alchemist | mob | 73105 | 23-25 | 1 |
| a goblin archeologist | mob | 73106 | 21-21 | 1 |

## Do not render

Several roars (73101, race 127, body type 66), no lev (73220, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a goblin champion | 35-35 | stationaryPlaceholder | g222319: 344536, 344610 | a goblin priest 60, a goblin prelate 30 | 10 | 0.09 | 1200 | - | emulator data only, low |
| a goblin champion | 35-35 | stationaryPlaceholder | g222318: 344604 | an elite goblin guard 80, an elite honor guard 5 | 15 | 0.07 | 1200 | - | emulator data only, low |
| an elite goblin guard | 25-29 | stationaryPlaceholder | g73003: 344530, 344605 | an elite honor guard 5 | 95 | 0.88 | 1200 | - | emulator data only, low |
| an elite goblin guard | 25-29 | stationaryPlaceholder | g222318: 344604 | a goblin champion 15, an elite honor guard 5 | 80 | 0.37 | 1200 | - | emulator data only, low |
| an elite goblin guard | 25-29 | stationaryPlaceholder | g222146: 344606 | an elite honor guard 5, King Thex`Ka IV 20 | 75 | 0.35 | 1200 | - | emulator data only, low |
| an elite goblin guard | 25-29 | stationaryPlaceholder | g225909: 344621 | an ice goblin 50, an elite honor guard 10, a goblin mendicant 5, a goblin priest 5, a goblin wizard 15, a goblin prelate 5 | 10 | 0.05 | 1200 | - | emulator data only, low |
| an elite honor guard | 30-30 | stationaryPlaceholder | g73003: 344530, 344605 | an elite goblin guard 95 | 5 | 0.05 | 1200 | - | emulator data only, low |
| an elite honor guard | 30-30 | stationaryPlaceholder | g222318: 344604 | a goblin champion 15, an elite goblin guard 80 | 5 | 0.02 | 1200 | - | emulator data only, low |
| an elite honor guard | 30-30 | stationaryPlaceholder | g222146: 344606 | an elite goblin guard 75, King Thex`Ka IV 20 | 5 | 0.02 | 1200 | - | emulator data only, low |
| an elite honor guard | 30-30 | stationaryPlaceholder | g225909: 344621 | an ice goblin 50, an elite goblin guard 10, a goblin mendicant 5, a goblin priest 5, a goblin wizard 15, a goblin prelate 5 | 10 | 0.05 | 1200 | - | emulator data only, low |
| High Priest Zaharn | 30-30 | stationaryPlaceholder | g73006: 344607 | a goblin patriarch 75 | 25 | 0.12 | 1200 | - | emulator data only, low |
| Deye Coolbreeze | 20-20 | fixed | g448204: 11449063 |  | 100 | 0.46 | 1200 | - | emulator data only, low |
| a goblin scryer | 24-25 | stationaryPlaceholder | g222315: 344617 | an ice goblin 25, a goblin evoker 25, a goblin priest 25 | 25 | 0.12 | 1200 | - | emulator data only, low |
| an injured polar bear | 46-46 | stationaryPlaceholder | g73023: 344550 | a giant polar bear 75 | 25 | 0.12 | 1200 | - | emulator data only, low |
| an icy goblin | 24-26 | stationaryPlaceholder | g222514: 344612 | a goblin wizard 50 | 50 | 0.23 | 1200 | - | emulator data only, low |
| The Ice Witch | 50-50 | fixed (later era) | g73039: 344740 |  | 100 | 0 | 5112 | - | emulator data only, low |
| Lady Vox | 55-55 | fixed | g73057: 344582 |  | 100 | 0.46 | 604800 ± 21600 | - | emulator data only, low |
| a goblin preacher | 24-24 | stationaryPlaceholder | g73068: 344708 | an ice goblin 15, a goblin evoker 15, a goblin priest 15, a goblin wizard 15, a goblin prelate 15 | 25 | 0.12 | 1200 | - | emulator data only, low |
| an ice giant youth | 33-33 | stationaryPlaceholder | g73079: 344596, 344598, 344599 | an ice giant 66 | 34 | 0.47 | 14400 | - | emulator data only, low |
| Scout Janomin | 15-15 | fixed (later era) | g222145: 367947 |  | 100 | 0 | 172800 ± 86400 | - | emulator data only, low |
| Greshvoule | 35-35 | fixed (later era) | g73090: 344741 |  | 100 | 0 | 1200 | - | emulator data only, low |
| King Thex`Ka IV | 30-31 | stationaryPlaceholder | g222146: 344606 | an elite goblin guard 75, an elite honor guard 5 | 20 | 0.09 | 1200 | - | emulator data only, low |
| a goblin jailmaster | 20-20 | stationaryPlaceholder | g222317: 344602 | a goblin evoker 15, a goblin priest 15, a goblin diviner 20, an ice goblin 25 | 25 | 0.12 | 1200 | - | emulator data only, low |
| a goblin alchemist | 23-25 | stationaryPlaceholder | g222316: 344646 | a goblin evoker 20, a goblin priest 15, a goblin diviner 20, an ice goblin 20 | 25 | 0.12 | 1200 | - | emulator data only, low |
| a goblin archeologist | 21-21 | stationaryPlaceholder | g73106: 344699 | a goblin evoker 25, a goblin diviner 25, an ice goblin 25 | 25 | 0.12 | 1200 | - | emulator data only, low |
| a goblin warlock | 20-29 | stationaryPlaceholder | g225907: 344531 | a goblin wizard 60 | 40 | 0.19 | 1200 | - | emulator data only, low |
| a goblin warlock | 20-29 | stationaryPlaceholder | g225908: 344691 | an ice goblin 50, a goblin wizard 25 | 25 | 0.12 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: permafrost/#The_Icebound_Spirit.lua:27 | Zehkes the Great Storm (73007) | ?, ?, ? | 0 |
| takp-quests: permafrost/Scout_Janomin.lua:11 | The Icebound Spirit (73107) | -135, 973, -105 | 0 |
| takp-quests: permafrost/Scout_Janomin.lua:12 | Scout Janomin (73005) | ?, ?, ? | 0 |
| peq-quests: permafrost/Scout_Janomin.pl:11 | The Icebound Spirit (73107) | -275, 700, -38 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 11 | circular | after the last waypoint it goes to the first | 10 | 101 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 8 | 77 | none | 1 |
| 13 | random10 | picks one of the 10 nearest waypoints | 4 | 72 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 41 | 198 | 1, 2, 3, 4, 5, 6, 7, 8 and 33 more | 1 |

## Problems found

floorMismatch 31, duplicatePoint 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
