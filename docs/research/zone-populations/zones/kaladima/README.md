# South Kaladim (`kaladima`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 49 | 45 |
| Path grids | 10 (896 waypoints) | 10 |
| Same place within 5 units | 43 | |
| Groups with several entries | 0 of 49 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 5 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: guard 20, merchant 16, trainer 6, questNpc 5, invisibleTrigger 1, named 1.

Respawn seconds in TAKP: 1200 (49). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 49 of 49 TAKP points. The next best convention supports 19. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 49 have geometry overhead, and 49 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/kaladim) (original date not shown, page edited by its current maintainer Aug 15th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/South_Kaladim) zone page timer: 24:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Gretta Mottle | 60000 | 35 | 196, 299, 3 | - |
| Tumpy Irontoe | 60011 | 42 | 178, 313, 3 | - |
| Vacto Molunel | 60019 | 35 | 33, 408, 9 | - |
| Hindaek Stormhammer | 60037 | 39 | 139, 371, 3 | - |
| Bindolmera Greybloom | 60042 | 42 | 125, 399, 3 | - |
| Dooni | 60050 | 38 | 224, -253, 14 | - |
| Baldoleky Rockfinder | 60069 | 38 | 254, -185, 3 | - |
| Aarina Ratsbone | 60070 | 42 | 183, -137, 3 | - |
| Alanury Stormhammer | 60071 | 38 | 137, 232, 3 | - |
| Didek Stormhammer | 60073 | 40 | 136, 221, 3 | - |
| Dura Darkfoam | 60074 | 40 | 99, 236, 3 | - |
| Hanamaf Darkfoam | 60075 | 42 | 90, 229, 5 | - |
| Hanek Ogerbane | 60076 | 38 | 221, -254, 3 | - |
| Kalameky Darkfoam | 60078 | 42 | 173, 389, 3 | - |
| Gurtha Yaptongue | 60079 | 42 | 230, -252, 3 | - |
| Handaaf Orcslicer | 60080 | 39 | -41, 428, 3 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Dirjadak Barbrawler | 60018 | 61 | 43, 365, 15 | - |
| Canloe Nusback | 60020 | 61 | -15, 536, 3 | - |
| Hogunk Ventille | 60021 | 61 | 142, 306, 4 | - |
| Beno Targnarle | 60022 | 61 | 83, 404, 15 | - |
| Furtog Ogrebane | 60023 | 61 | 73, 300, 15 | - |
| Byzar Bloodforge | 60024 | 61 | -38, 400, 3 | 9 |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Tantan | 60003 | 38-42 | -95, -377, 11 | - |
| Guard Ninadek | 60009 | 38-42 | 27, -377, 31 | 3 |
| Guard Badmer | 60010 | 38-42 | 70, 34, 23 | 4 |
| Guard Kindor | 60013 | 38-42 | 44, -367, 11 | 5 |
| Guard Adolar | 60017 | 38-42 | 45, -352, 11 | 8 |
| Guard Hinolmer | 60028 | 38-42 | -33, 467, 3 | 10 |
| Guard Kathur | 60052 | 38-42 | 113, 181, 3 | 7 |
| Guard Dinamin | 60053 | 38-42 | -159, -343, 11 | 2 |
| Guard Adolmer | 60054 | 38-42 | -109, -304, 11 | 1 |
| Guard Koranin | 60056 | 38-42 | 145, -4, 3 | 6 |
| Guard Bobbin | 60058 | 38-42 | -95, -340, 11 | - |
| Guard Didek | 60059 | 38-42 | -64, -350, 11 | - |
| Guard Ninaf | 60060 | 38-42 | -64, -368, 11 | - |
| Guard Humphet | 60061 | 38-42 | 41, -372, 31 | - |
| Guard Anathur | 60063 | 38-42 | 64, -29, 23 | - |
| Guard Dinler | 60064 | 38-42 | 64, 29, 23 | - |
| Guard Humkor | 60065 | 38-42 | 135, -12, 3 | - |
| Guard Gabbles | 60066 | 38-42 | 135, 13, 3 | - |
| Guard Stump | 60067 | 38-42 | 63, -11, 3 | - |
| Guard Cardaff | 60068 | 38-42 | 63, 14, 3 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Kilam Oresinger | 60001 | 25 | 105, 222, 3 | - |
| Bronlor Lightblade | 60026 | 61 | -87, 416, 3 | - |
| Barrith the Brave | 60046 | 61 | 137, 339, 2 | - |
| Soulbinder Torvald | 60047 | 1 | 210, 215, 3 | - |
| Priest of Discord | 60049 | 50 | 46, 48, 4 | - |

## Do not render

_ (60002, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| King Kazon Stormhammer | 50-50 | fixed | g60007: 338204 |  | 100 | 2.27 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: kaladima/King_Kazon_Stormhammer.lua:2 | a Bloodforge Captain (60004) | -360, -200, 11.5 | 0 |
| takp-quests: kaladima/King_Kazon_Stormhammer.lua:3 | Bloodforge Brigade (60005) | -360, -200, 11.5 | 0 |

## Conditions and clock

Condition 1 KaladimNight; Condition 2 KaladimDay. Enable Night: hour 20, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0; Enable Day: hour 8, sets condition 2 to 1; Disable Day: hour 19, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 9 | circular | after the last waypoint it goes to the first | 13 | 35 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 53 | 156 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 41 | 90 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 30 | 33 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 15 | 63 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 37 | 149 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 45 | 57 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 20 | 141 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 371 | 159 | 327, 330 | 1 |
| 5 | circular | after the last waypoint it goes to the first | 271 | 153 | 247 | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
