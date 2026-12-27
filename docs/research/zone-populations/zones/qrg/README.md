# Surefall Glade (`qrg`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 60 | 55 |
| Path grids | 12 (921 waypoints) | 18 |
| Same place within 5 units | 41 | |
| Groups with several entries | 5 of 40 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 9 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 27, merchant 12, questNpc 11, trainer 9, mob 1.

Respawn seconds in TAKP: 1200 (41), 520 (17), 320 (1), 520 ± 16 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 54 of 60 TAKP points. The next best convention supports 16. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

9 points are in water, 45 have geometry overhead, and 60 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/surefallglade.html) (text 07/19/00, map 07/24/02). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Surefall_Glade) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Durvinna Barkkis | 3007 | 45 | 105, -113, 4 | - |
| Raken | 3008 | 45 | 105, -92, 4 | - |
| Arrivae Valleren | 3009 | 45 | -159, -300, 4 | - |
| Sallah | 3010 | 45 | -155, -286, 4 | - |
| Qomber Roblen | 3011 | 45 | -105, -258, 4 | - |
| Tonsia | 3019 | 45 | 125, -110, 4 | - |
| Frannie | 3020 | 45 | -42, 12, 4 | - |
| Sequea Erthinon | 3033 | 45 | -154, -292, 4 | - |
| Grathin Nilm | 3036 | 24 | 104, -85, 4 | - |
| Bukem Breewood | 3039 | 39 | 106, -78, 4 | - |
| Livam T`Lant | 3040 | 42 | -107, -270, 4 | - |
| Jarse Kedison | 3043 | 45 | 105, 105, 4 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Merona Castekin | 3023 | 61 | 138, -105, 4 | - |
| Larsk Juton | 3024 | 61 | 244, -17, 1 | 14 |
| Gillarian Naelev | 3025 | 61 | 179, -35, 4 | - |
| Hager Sureshot | 3032 | 61 | 108, 84, 3 | - |
| Gerael Woodone | 3034 | 61 | -176, -395, 4 | - |
| Salmekia Treherth | 3037 | 61 | -219, -436, 7 | - |
| Vesteri Nomanoi | 3038 | 61 | -121, -301, 4 | - |
| Errin Pinewhisper | 3041 | 61 | 177, -6, 4 | - |
| Te`Anara | 3049 | 61 | -208, -440, 7 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Ran Walker | 3005 | 30 | -36, 147, 3 | - |
| Sivina Lutewhisper | 3006 | 25 | 118, -63, 4 | - |
| Gurrin Nitestorm | 3014 | 50 | 269, -56, 2 | - |
| Jhaya Wyndrunner | 3015 | 60 | -320, -476, 4 | - |
| Lerian Wyndrunner | 3016 | 65 | -12, -341, 4 | - |
| Merdan Fleetfoot | 3017 | 38 | 243, -69, 1 | - |
| Niera Farbreeze | 3018 | 40 | 107, -192, 2 | - |
| Frenway Marthank | 3021 | 31 | -102, -302, 4 | - |
| Corun Finisc | 3022 | 6 | 68, -192, 4 | 12 |
| Krystal Aspen | 3026 | 30 | 79, 76, 4 | 15 |
| Bren Treeclimber | 3027 | 7 | 664, -222, 19 | 16 |
| Poacher | 3045 | 6-8 | 220, -179, 2 | 26 |
| Talym Shoontar | 3047 | 14-16 | 143, -419, 19 | 25 |
| Mammoth | 3050 | 20 | 220, -179, 2 | 26 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a bear cub | animal | 3000 | 2-2 | 19 |
| a brown bear | animal | 3028 | 3-5 | 17 |
| a grizzly bear | animal | 3030 | 9-11 | 17 |
| a fish | animal | 3002 | 1-1 | 5 |
| a piranha | animal | 3001 | 2-2 | 3 |
| a bloodsaber defiler | mob | 3004 | 12-12 | 1 |
| a poacher | mob | 3044 | 7-8 | 1 |
| a skulking gnoll | mob | 3055 | 2-2 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a poacher | 7-8 | roamingPlaceholder | g214300: 364389 | a bear cub 42, Gnoll Poacher 15, Talym Shoontar 3, a skulking gnoll 10 | 30 | 0.59 | 320 | 25 | emulator data only, low |
| Poacher | 6-8 | roamingPlaceholder | g214299: 364388 | a bear cub 50, Mammoth 10 | 40 | 0.78 | 520 ± 16 | 26 | emulator data only, low |
| Gnoll Poacher | 4-5 | roamingPlaceholder | g214300: 364389 | a bear cub 42, a poacher 30, Talym Shoontar 3, a skulking gnoll 10 | 15 | 0.29 | 320 | 25 | emulator data only, low |
| Talym Shoontar | 14-16 | roamingPlaceholder | g214300: 364389 | a bear cub 42, a poacher 30, Gnoll Poacher 15, a skulking gnoll 10 | 3 | 0.06 | 320 | 25 | emulator data only, low |
| Mammoth | 20-20 | roamingPlaceholder | g214299: 364388 | a bear cub 50, Poacher 40 | 10 | 0.2 | 520 ± 16 | 26 | emulator data only, low |
| a skulking gnoll | 2-2 | roamingPlaceholder | g214300: 364389 | a bear cub 42, a poacher 30, Gnoll Poacher 15, Talym Shoontar 3 | 10 | 0.2 | 320 | 25 | emulator data only, low |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 2 | circular | after the last waypoint it goes to the first | 84 | 47 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 65 | 48 | none | 1 |
| 18 | circular | after the last waypoint it goes to the first | 6 | 20 | none | 1 |
| 1 | patrol | reverses at each end | 4 | 54 | none | 1 |
| 19 | circular | after the last waypoint it goes to the first | 7 | 19 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 183 | 94 | 37 | 1 |
| 4 | circular | after the last waypoint it goes to the first | 99 | 95 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 30 | 152 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 23 | 157 | none | 1 |
| 16 | circular | after the last waypoint it goes to the first | 260 | 214 | 160 | 1 |
| 26 | oneWayRepop | despawns at the end and starts its respawn timer | 54 | 76 | none | 1 |
| 25 | oneWayRepop | despawns at the end and starts its respawn timer | 106 | 37 | none | 1 |

## Problems found

missingGrid 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
