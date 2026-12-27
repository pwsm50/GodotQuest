# Cabilis West (`cabwest`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 66 | 68 |
| Path grids | 4 (299 waypoints) | 22 |
| Same place within 5 units | 39 | |
| Groups with several entries | 0 of 49 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 3 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: questNpc 21, animal 18, merchant 18, trainer 5, named 4.

Respawn seconds in TAKP: 1200 (66). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 65 of 66 TAKP points. The next best convention supports 6. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

1 points are in water, 63 have geometry overhead, and 63 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/cabilis.html) (text 12/23/01, map 12/23/01). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Lithriss Frizen | 82002 | 40 | 173, 654, 4 | - |
| Keeper Suffering | 82003 | 50 | -380, 270, 3 | - |
| Visar Glolith | 82004 | 40 | 330, 753, 46 | - |
| a forbidden scribe | 82007 | 30 | -396, -38, -80 | - |
| Zotalz | 82008 | 30 | 344, 526, 4 | - |
| Jaxxtz | 82011 | 30 | -40, 513, 2 | - |
| a mortician | 82012 | 30 | 161, 667, 17 | - |
| Gryzil | 82013 | 30 | 393, 516, 4 | - |
| Mohin | 82014 | 30 | 428, 591, 4 | - |
| Lybar | 82015 | 30 | 292, 523, -9 | - |
| Kamzar | 82016 | 30 | 184, 544, -9 | - |
| Jondin | 82017 | 30 | -35, 508, 2 | - |
| Keeper Pain | 82034 | 30 | -452, 253, 4 | - |
| Keeper Rott | 82035 | 30 | -441, 234, 4 | - |
| Keeper Pestilence | 82036 | 30 | -411, 229, 4 | - |
| Keeper Plight | 82037 | 30 | -390, 232, 4 | - |
| Keeper Bile | 82038 | 30 | -378, 253, 3 | - |
| Klok Scaleroot | 82039 | 45 | 407, 511, 4 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| an Iksar hermit | 82040 | 61 | -727, 502, 4 | - |
| Master Kyvix | 82041 | 61 | 291, 783, 18 | - |
| Master Rixiz | 82042 | 61 | 289, 786, 46 | - |
| Master Xydoz | 82043 | 61 | 342, 812, 67 | - |
| Harbinger Glosk | 82044 | 61 | 317, 778, 77 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Exterminator Jaliss | 82000 | 30 | 465, 808, 3 | - |
| Izarod Fristan | 82005 | 50 | 325, 790, 46 | - |
| Trooper Dagnav | 82018 | 50 | -343, 345, 4 | - |
| Trooper Yegmesh | 82019 | 50 | -347, 408, 4 | - |
| Trooper Moggoz | 82020 | 50 | -667, 458, 4 | - |
| Trooper Shyzin | 82021 | 50 | -667, 419, 4 | - |
| Trooper Ogmire | 82022 | 50 | -809, 590, 2 | - |
| Trooper Gryfkyz | 82023 | 50 | -765, 614, 4 | - |
| Trooper Xaxxot | 82024 | 50 | -835, 550, 4 | - |
| Trooper Gegren | 82025 | 50 | 134, 681, 4 | - |
| Nihilist Zeegarn | 82026 | 50 | 263, 768, 18 | - |
| Nihilist Yeegarn | 82027 | 50 | 263, 800, 18 | - |
| Trooper Hylpik | 82028 | 50 | 137, 750, 4 | - |
| Trooper Egrephit | 82029 | 50 | 138, 885, 4 | - |
| Trooper Ryzee | 82030 | 50 | 528, 973, 2 | - |
| Trooper Tygar | 82031 | 50 | 525, 956, 2 | - |
| Trooper Ozlot | 82032 | 50 | 691, 1148, 2 | - |
| Trooper Eglo | 82033 | 50 | 653, 1170, 4 | - |
| Sartar the Unrivaled | 82046 | 61 | -87, 536, -9 | - |
| Trooper Neozite | 82047 | 50 | 718, 1107, 4 | - |
| Marthor | 82048 | 61 | -342, -117, -52 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a young scaled wolf | animal | 82045 | 1-1 | 18 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Gondola | 50-50 | fixed | g82001: 326757 |  | 100 | 1.59 | 1200 | 1 | emulator data only, low |
| Crusader Ezrogz | 50-50 | fixed | g82006: 326762 |  | 100 | 1.59 | 1200 | 2 | emulator data only, low |
| Crusader Axmo | 50-50 | fixed | g82009: 326765 |  | 100 | 1.59 | 1200 | 3 | emulator data only, low |
| Crusader Mocdi | 50-50 | fixed | g82010: 326766 |  | 100 | 1.59 | 1200 | 4 | emulator data only, low |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | circular | after the last waypoint it goes to the first | 204 | 104 | 1, 2, 3, 4, 5, 6, 7, 8 and 196 more | 1 |
| 2 | circular | after the last waypoint it goes to the first | 42 | 199 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 28 | 376 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 25 | 166 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
