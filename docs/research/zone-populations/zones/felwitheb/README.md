# Southern Felwithe (`felwitheb`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 38 | 35 |
| Path grids | 8 (72 waypoints) | 7 |
| Same place within 5 units | 34 | |
| Groups with several entries | 0 of 38 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 5 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 23, guard 7, trainer 4, questNpc 3, invisibleTrigger 1.

Respawn seconds in TAKP: 1200 (31), 1440 (7). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 38 of 38 TAKP points. The next best convention supports 5. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 35 have geometry overhead, and 35 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/felwithe) (original date not shown, page edited by its current maintainer Aug 26th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Southern_Felwithe) zone page timer: 24:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 24:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Nestess Branchtop | 62001 | 40 | 496, -928, 4 | - |
| Est Treewalker | 62002 | 40 | 593, -910, 4 | - |
| Seren the Swift | 62003 | 40 | 511, -909, 4 | - |
| Porra | 62004 | 40 | 579, -797, 4 | - |
| Xista Finder | 62005 | 40 | 527, -799, 4 | - |
| Berill Gladeleaper | 62006 | 40 | 531, -868, 4 | - |
| Celent Newmist | 62007 | 40 | 450, -339, 4 | - |
| Serri Moonwatcher | 62008 | 40 | 437, -450, 4 | - |
| Stormy | 62009 | 40 | 462, -458, 4 | - |
| Quiss Stormseeker | 62010 | 40 | 465, -438, 4 | - |
| Reff Truewood | 62011 | 40 | 692, -488, -8 | - |
| Osisa Goldenspear | 62012 | 40 | 664, -527, -8 | 1 |
| Elle Leafdancer | 62013 | 40 | 664, -513, -8 | - |
| Griff Candleflame | 62014 | 40 | 720, -513, -8 | - |
| Vellera Wintergreen | 62015 | 40 | 719, -527, -8 | - |
| Srell Tumblebrook | 62016 | 40 | 448, -810, -4 | - |
| Alicia Starshimmer | 62022 | 40 | 607, -934, 4 | - |
| Merchant Tyslin | 62026 | 40 | 450, -774, -4 | - |
| Merchant Moonthread | 62027 | 40 | 436, -871, -4 | - |
| Merchant Yisasan | 62028 | 40 | 448, -804, -4 | 7 |
| Merchant Lyssia | 62029 | 43 | 580, -871, 4 | - |
| Merchant Jewyln | 62030 | 38 | 567, -608, -14 | - |
| Merchant Earlyn | 62031 | 40 | 464, -347, 4 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Tarker Blazetoss | 62019 | 61 | 507, -408, 0 | - |
| Kinool Goldsinger | 62020 | 61 | 556, -838, 4 | 4 |
| Niola Impholder | 62021 | 61 | 795, -598, 4 | - |
| Yuin Starchaser | 62036 | 61 | 462, -600, 20 | 12 |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Mystan | 62023 | 38-42 | 408, -600, 32 | 5 |
| Guard Tynthal | 62024 | 38-42 | 410, -603, 18 | 6 |
| Guard Psape | 62025 | 38-42 | 410, -593, 18 | - |
| Guard Plage | 62032 | 38-42 | 299, -583, -10 | 8 |
| Guard Tistan | 62033 | 38-42 | 494, -892, 4 | 9 |
| Guard Spioko | 62034 | 38-42 | 694, -531, -9 | 10 |
| Guard Golyn | 62035 | 38-42 | 503, -365, 4 | 11 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Joren Nobleheart | 62000 | 60 | 736, -657, 4 | - |
| Elishia Leafrunner | 62017 | 55 | 367, -866, -4 | 2 |
| Farios Elianos | 62018 | 50 | 375, -845, -4 | 3 |

## Do not render

_ (62038, race 127, body type 66).

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 4 | 0 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 13 | 130 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 21 | 116 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 12 | 113 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 16 | 63 | none | 1 |

## Problems found

missingGrid 7. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
