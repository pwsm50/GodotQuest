# Grobb (`grobb`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 90 | 97 |
| Path grids | 5 (128 waypoints) | 6 |
| Same place within 5 units | 79 | |
| Groups with several entries | 1 of 85 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 10 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 37, questNpc 30, trainer 13, mob 7, invisibleTrigger 1, banker 1, named 1.

Respawn seconds in TAKP: 1200 (90). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 90 of 90 TAKP points. The next best convention supports 17. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 57 have geometry overhead, and 81 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/grobb.html) (text 12/21/01, map 12/21/01). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Grobb) zone page timer: 24:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 24:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Grabah | 52000 | 40 | 410, -417, 5 | - |
| Barsk | 52001 | 40 | 301, -414, 5 | - |
| Beztopi | 52021 | 40 | 366, -237, -5 | - |
| Bimuk | 52022 | 40 | 515, -220, -5 | - |
| Chamt | 52025 | 40 | 16, -429, 55 | - |
| Cralk | 52026 | 40 | 284, -420, 5 | - |
| Crilt | 52027 | 40 | 522, -620, 15 | - |
| Gartonka | 52028 | 40 | 141, -306, 9 | - |
| Gluku | 52029 | 40 | 443, -1007, 15 | - |
| Grabah | 52030 | 40 | 410, -417, 5 | - |
| Graktak | 52031 | 40 | 50, -396, 9 | - |
| Hartok | 52033 | 40 | 433, -201, -5 | - |
| Hoart | 52035 | 40 | 326, -405, 5 | - |
| Iskopa | 52037 | 40 | 510, -235, -5 | - |
| Jarlok | 52038 | 40 | 390, -301, -5 | - |
| Kagbkek | 52040 | 40 | 210, -213, 5 | - |
| Kramf | 52043 | 40 | 490, -630, 15 | - |
| Okun | 52044 | 40 | 683, -412, -5 | - |
| Ootok | 52045 | 40 | 233, -31, 5 | - |
| Raztara | 52049 | 40 | 441, -391, -5 | - |
| Rezslog | 52050 | 40 | 455, -178, -5 | - |
| Sanfik | 52052 | 40 | 590, -436, -5 | - |
| Spinkit | 52057 | 40 | 454, -557, 15 | - |
| Tangiz | 52058 | 40 | 433, -239, -5 | - |
| Tokun | 52059 | 40 | 347, -397, 5 | - |
| Trusk | 52061 | 40 | 517, -633, 15 | - |
| Uzak | 52063 | 40 | 563, -318, -5 | - |
| Wista | 52065 | 40 | 131, -373, 9 | - |
| Zatok | 52066 | 40 | 155, -280, 9 | - |
| Zazhar | 52067 | 40 | 441, -271, -5 | - |
| Vynugga | 52069 | 40 | 439, -172, -5 | - |
| Blergagg | 52073 | 40 | 414, -428, 5 | - |
| Garklog | 52075 | 40 | 504, -206, -5 | - |
| Grordoz | 52086 | 40 | 425, -445, 5 | - |
| Terkuzz | 52089 | 40 | 368, -391, 5 | - |
| Korff | 52090 | 40 | 300, -440, 5 | - |
| Zumzal | 52092 | 40 | 332, -493, 5 | - |
| Bukton | 52093 | 40 | 369, -196, -5 | - |
| Chopper Blerga | 52124 | 40 | 238, -274, 5 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Bregna | 52023 | 61 | -67, -462, 75 | - |
| Gralok | 52032 | 61 | 222, -224, 5 | - |
| Hergor | 52034 | 61 | 311, -119, 5 | - |
| Hukulk | 52036 | 61 | 511, -959, 15 | - |
| Jokca | 52039 | 61 | 331, -476, 5 | - |
| Kaglari | 52041 | 61 | 16, -488, 55 | - |
| Kragia | 52042 | 61 | 260, -122, 7 | - |
| Ranjor | 52048 | 61 | 305, -168, 27 | - |
| Rohga | 52051 | 61 | 615, -633, 15 | - |
| Treskar | 52060 | 61 | 485, -906, 15 | - |
| Urako | 52062 | 61 | -4, -494, 75 | - |
| Vergad | 52064 | 61 | 443, -1027, 15 | - |
| Gardunk | 52121 | 61 | -2, -420, 75 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Basher Avisk | 52002 | 38-40 | 232, 101, -5 | 11 |
| Basher Banzuk | 52003 | 38-40 | 451, -410, -5 | - |
| Basher Bibeka | 52004 | 38-40 | 202, 137, -5 | - |
| Basher Bugak | 52005 | 33-37 | 603, -491, -5 | - |
| Basher Gamuk | 52006 | 38-40 | 275, -474, 15 | - |
| Basher Glaum | 52007 | 37-39 | -12, -433, 75 | - |
| Basher Gobzin | 52008 | 38-40 | 468, -545, 15 | - |
| Basher Kankuk | 52009 | 33-37 | 82, -97, 5 | - |
| Basher Kumek | 52010 | 38-40 | 240, 137, -5 | - |
| Basher Nagkuma | 52011 | 33-37 | 435, -219, 23 | - |
| Basher Nanrum | 52012 | 45 | -7, -67, 5 | - |
| Basher Rakguk | 52013 | 33-37 | 312, -29, 5 | - |
| Basher Razbaz | 52014 | 38-40 | 72, 80, 5 | - |
| Basher Roruma | 52015 | 37-39 | -12, -483, 75 | - |
| Basher Stizik | 52016 | 34-38 | 437, -543, 15 | - |
| Basher Sutok | 52017 | 38-40 | 147, -73, 5 | 12 |
| Basher Uvgin | 52018 | 42 | 583, -640, 15 | - |
| Basher Wisthak | 52019 | 33-37 | 668, -643, 5 | - |
| Basher Zabaak | 52020 | 33-37 | 135, -31, 15 | - |
| Carver Cagrek | 52024 | 40 | 379, -456, 11 | - |
| Savarixsa Zexus | 52055 | 40 | -57, -427, 73 | - |
| Soulbinder Snog | 52068 | 1 | 405, -404, 5 | - |
| Rasrok the Blotched | 52071 | 61 | 614, -565, -5 | - |
| Gargh | 52076 | 50 | 421, -437, 5 | - |
| Basher Zazluk | 52091 | 33-37 | 275, -443, 15 | - |
| Basher Gubaku | 52112 | 33-37 | -124, -466, 81 | - |
| Basher Kigak | 52114 | 33-37 | 209, -459, 19 | 13 |
| Basher Scintok | 52115 | 33-37 | 671, -330, -5 | 14 |
| Basher Thintan | 52116 | 33-37 | 672, -342, -5 | 15 |
| Basher Ganbaku | 52123 | 33-37 | 198, -93, 48 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a froglok prisoner | mob | 52110 | 4-6 | 6 |
| a prisoner | mob | 52047 | 10-10 | 1 |

## Do not render

betabstgmspawner (52119, race 127, body type 11).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Priest of Discord | 50-50 | fixed | g52046: 335233 |  | 100 | 1.25 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: grobb/Basher_Avisk.lua:6 | a skeleton (52126) | -107, 194, 46.6 | 0 |
| takp-quests: grobb/Basher_Nanrum.lua:10 | a skeleton (52125) | -466, 361, 9.8 | 0 |
| takp-quests: grobb/Urako.lua:25 | a skeleton (52056) | -265, 156, 8 | 0 |
| peq-quests: grobb/Basher_Avisk.lua:6 | betabstgmspawner (52119) | -182, 313, 26.7 | 0 |
| peq-quests: grobb/Basher_Nanrum.lua:14 | unresolved (52118) | -459, 359, 10 | 0 |
| peq-quests: grobb/Urako.lua:21 | a skeleton (52056) | -266, 153, 11 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 13 | circular | after the last waypoint it goes to the first | 46 | 79 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 29 | 170 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 12 | 114 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 28 | 146 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 13 | 132 | none | 1 |

## Problems found

weightSum 1, floorMismatch 10. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
