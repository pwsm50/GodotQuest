# Halas (`halas`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 79 | 69 |
| Path grids | 5 (178 waypoints) | 5 |
| Same place within 5 units | 66 | |
| Groups with several entries | 0 of 78 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 12 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 42, questNpc 14, trainer 13, named 5, invisibleTrigger 2, mob 2, banker 1.

Respawn seconds in TAKP: 1200 (79). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 78 of 79 TAKP points. The next best convention supports 31. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

1 points are in water, 53 have geometry overhead, and 79 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/halas) (original date not shown, page edited by its current maintainer Aug 16th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Halas) zone page timer: 24:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 24:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Dargon | 29000 | 45 | 354, 356, 4 | - |
| Toralia | 29001 | 45 | 340, 480, -20 | - |
| Bolace | 29002 | 45 | 326, 482, -20 | - |
| Telvina | 29003 | 45 | 313, 453, -20 | - |
| Boraskor | 29004 | 45 | 356, 449, -20 | - |
| Tukanta | 29005 | 45 | 356, 423, -20 | - |
| Corak | 29006 | 45 | 309, 424, -20 | - |
| Greta O`Reilly | 29014 | 45 | 78, -244, 4 | - |
| Becka McGuzzlin | 29015 | 45 | 198, -143, 4 | - |
| Spirita | 29017 | 45 | 348, 343, 4 | - |
| Lynda McDobbs | 29018 | 45 | 364, -294, 25 | - |
| Ambril McRohrer | 29019 | 45 | 316, -306, 25 | - |
| April | 29020 | 45 | 173, -305, 4 | - |
| Sissia | 29021 | 45 | 368, -328, 25 | - |
| Skoni | 29022 | 45 | 6, -41, 4 | - |
| Holana Oleary | 29027 | 45 | 137, -336, 4 | - |
| Merin | 29029 | 45 | 260, 273, 4 | - |
| Dok | 29030 | 45 | 212, 275, 4 | - |
| Teria O`Danos | 29035 | 30 | -5, -32, 4 | - |
| Greta Terrilon | 29036 | 45 | 280, -326, 4 | - |
| Rose McDowell | 29037 | 45 | 397, 165, 4 | - |
| Hetie McDonald | 29038 | 45 | 240, -153, 4 | - |
| Brandyn McDonald | 29039 | 45 | 182, -156, 4 | - |
| Brin McQuaid | 29041 | 45 | 93, -215, 4 | - |
| Donald McQuaid | 29042 | 45 | 93, -205, 4 | - |
| Murtog MacYee | 29043 | 35 | 124, -363, 4 | - |
| Rain | 29044 | 45 | 175, -295, 4 | - |
| Maggie Shawnasy | 29045 | 45 | 222, -298, 4 | - |
| Guthan Shawnasy | 29046 | 45 | 196, -323, 4 | - |
| Kevan McPherson | 29047 | 45 | 210, -323, 4 | - |
| Jil McDaniel | 29049 | 45 | 325, -288, 25 | - |
| Scon McDaniel | 29051 | 45 | 345, -346, 4 | 8 |
| Cindl | 29052 | 45 | 270, -170, 4 | - |
| Mac | 29053 | 45 | 308, -178, 4 | - |
| Kar O`Dansin | 29054 | 45 | 510, -504, 4 | 9 |
| Rosin MacGrove | 29061 | 45 | 164, 406, 4 | - |
| Jac MacGrove | 29062 | 45 | 198, 407, 4 | - |
| Leopok Terrilon | 29063 | 45 | 205, 151, 6 | - |
| Kevon McTarnigal | 29066 | 45 | 199, 112, 6 | 14 |
| Elona McMahon | 29067 | 45 | 212, 184, 30 | - |
| Quillion O`Zinn | 29074 | 45 | -14, 66, 4 | - |
| Jenkis O`Malley | 29075 | 35 | 340, 325, 4 | 16 |
| Shenigan Mc`Macky | 29082 | 35 | 654, 232, 4 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Field Priest Keven | 29016 | 61 | 596, 184, 4 | - |
| Jinkus Felligan | 29023 | 61 | 312, 444, -20 | - |
| Renth McLanis | 29024 | 61 | 367, -277, 4 | - |
| Dargon McPherson | 29055 | 61 | 471, -449, 4 | - |
| Lysbith McNaff | 29056 | 61 | 567, -410, -18 | - |
| Kylan O`Danos | 29057 | 61 | 561, -492, -18 | - |
| Waltor Felligan | 29058 | 61 | 288, 374, 4 | 10 |
| Margyn McCann | 29059 | 61 | 334, 485, -20 | - |
| Shamus Felligan | 29060 | 61 | 333, 358, 4 | 11 |
| Elyn Connoy | 29068 | 61 | 276, 181, 9 | - |
| Dun McDowell | 29069 | 61 | 277, 165, 9 | - |
| Ysanna MacGibbon | 29070 | 61 | 183, 155, 30 | 15 |
| Cappi McTarnigal | 29071 | 61 | 205, 172, 30 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Lakgara the Righteous | 29009 | 61 | 369, -285, 4 | - |
| Hoyce MacTaegan | 29011 | 50 | 540, 333, 4 | 1 |
| Gorth Bearsoul | 29012 | 40 | 128, 390, 4 | - |
| Thadres Thyme | 29013 | 5 | 105, -201, 4 | - |
| Alec McMarrin | 29031 | 40 | 489, 231, 3 | 3 |
| Andres McMarrin | 29032 | 40 | 549, 59, 3 | 4 |
| Cian McMarrin | 29033 | 40 | 488, 231, 4 | 5 |
| Adon McMarrin | 29034 | 40 | 640, -460, 4 | 6 |
| Clovan McMarrin | 29064 | 40 | 214, 110, 6 | 12 |
| Nal McMarrin | 29065 | 40 | 193, 109, 6 | 13 |
| Oli McMarrin | 29072 | 40 | 6, -19, 4 | - |
| Mils McMarrin | 29073 | 40 | 13, 17, 4 | - |
| Soulbinder Jarle | 29076 | 1 | 295, 340, 4 | - |
| Marton Stringsinger | 29077 | 25 | 212, 166, 8 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a Sled Dog | mob | 29026 | 3-5 | 2 |

## Do not render

_ (29008, race 127, body type 66), betabstgmspawner (29086, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| The Gwenavyne | 1-1 | fixed | g29028: 336105 |  | 100 | 1.49 | 1200 | 17 | emulator data only, low |
| Conner O`Cooper | 35-35 | fixed | g29040: 336116 |  | 100 | 1.49 | 1200 | - | emulator data only, low |
| Raven | 35-35 | fixed | g29048: 336124 |  | 100 | 1.49 | 1200 | - | emulator data only, low |
| Cet Hydorn | 35-35 | fixed | g29050: 336126 |  | 100 | 1.49 | 1200 | 7 | emulator data only, low |
| Priest of Discord | 50-50 | fixed | g29085: 336155 |  | 100 | 1.49 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: halas/Dargon.lua:11 | Arantir Karondor (29089) | ?, ?, ? | 0 |
| takp-quests: halas/Dargon.lua:16 | Arantir Karondor (29089) | ?, ?, ? | 0 |
| takp-quests: halas/Dargon.lua:21 | Arantir Karondor (29089) | ?, ?, ? | 0 |
| peq-quests: halas/Dargon.lua:12 | Arantir Karondor (29089) | ?, ?, ? | 0 |
| peq-quests: halas/Dargon.lua:16 | Arantir Karondor (29089) | ?, ?, ? | 0 |
| peq-quests: halas/Dargon.lua:21 | Arantir Karondor (29089) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 3 | circular | after the last waypoint it goes to the first | 60 | 204 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 2 | 341 | 1, 2 | 1 |
| 4 | circular | after the last waypoint it goes to the first | 45 | 160 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 58 | 194 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 13 | 63 | none | 1 |

## Problems found

missingGrid 19. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
