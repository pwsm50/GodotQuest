# The City of Mist (`citymist`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 152 | 152 |
| Path grids | 36 (433 waypoints) | 36 |
| Same place within 5 units | 152 | |
| Groups with several entries | 46 of 54 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 0 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 151, questNpc 1.

Respawn seconds in TAKP: 1440 (145), 7200 (6), 604800 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 152 of 152 TAKP points. The next best convention supports 87. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 119 have geometry overhead, and 152 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/cityofmist.html) (text 02/16/02, map 02/22/02). Listed types with no name match in either database: Misty Golem, Ghosts, Greater Warboned Skeleton. Listed notable NPCs with no match: Lord Ghiosk, Lord Kizaul, Lord Rak'Ashiir, Mardon, Neh'Ashiir.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Captain of the Guard | 90001 | 33 | 253, 403, -6; 116, -1, 4; 225, -425, 42 and 21 more | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Lhranc | 90002 | 60 | 1, 85, 8 | - |
| Wraith of Jaxion | 90004 | 45 | 190, 172, 274 | 31 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| greater plaguebone | mob | 90154, 90185 | 39-43 | 34 |
| gyrating goo | mob | 90003, 90006, 90100 | 36-47 | 31 |
| a fog golem | mob | 90127 | 39-43 | 27 |
| a phantom | mob | 90048, 90177 | 39-44 | 25 |
| a shadow | mob | 90044, 90175 | 33-38 | 21 |
| greater spurbone | mob | 90101, 90183 | 36-40 | 19 |
| a vapor golem | mob | 90023 | 36-40 | 18 |
| an apparition | mob | 90091, 90181 | 36-40 | 15 |
| a wraith | mob | 90083, 90179 | 43-46 | 13 |
| a mist golem | mob | 90056 | 42-46 | 12 |
| plaguebone skeleton | mob | 90173, 90187 | 33-37 | 12 |
| a haze golem | mob | 90133 | 33-36 | 11 |
| greater war boned skeleton | mob | 90143 | 42-45 | 10 |
| an army behemoth | mob | 90146 | 42-42 | 9 |
| spurbone skeleton | mob | 90017 | 31-34 | 7 |
| a black reaver | mob | 90005, 90007, 90008, 90009 | 50-52 | 6 |
| spectral courier | mob | 90165 | 35-35 | 3 |
| a human skeleton | mob | 90000 | 41-41 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a human skeleton | 41-41 | stationaryPlaceholder | g90146: 327639 | a mist golem 25, a fog golem 30, an army behemoth 20 | 25 | 0.16 | 1440 | - | partly corroborated, low |
| Captain of the Guard | 33-33 | stationaryPlaceholder | g222968: 327687, 327715 | an apparition 24, plaguebone skeleton 24, an apparition 24, plaguebone skeleton 24 | 4 | 0.05 | 1440 | - | partly corroborated, low |
| Captain of the Guard | 33-33 | stationaryPlaceholder | g222974: 327692 | greater spurbone 24, plaguebone skeleton 24, greater spurbone 24, plaguebone skeleton 24 | 4 | 0.03 | 1440 | - | partly corroborated, low |
| Captain of the Guard | 33-33 | stationaryPlaceholder | g222960: 327722 | a shadow 24, an apparition 24, a shadow 24, an apparition 24 | 4 | 0.03 | 1440 | - | partly corroborated, low |
| Captain of the Guard | 33-33 | stationaryPlaceholder | g222958: 327724, 327725, 327726 and 4 more | a shadow 24, a haze golem 49, a shadow 24 | 3 | 0.14 | 1440 | - | partly corroborated, low |
| Captain of the Guard | 33-33 | stationaryPlaceholder | g222956: 327728, 327736, 327741 and 1 more | spurbone skeleton 15, a shadow 20, plaguebone skeleton 20, a shadow 20, plaguebone skeleton 20 | 5 | 0.13 | 1440 | - | partly corroborated, low |
| Captain of the Guard | 33-33 | stationaryPlaceholder | g222955: 327729, 327732, 327737 and 3 more | a shadow 48, a shadow 48 | 4 | 0.16 | 1440 | - | partly corroborated, low |
| Captain of the Guard | 33-33 | stationaryPlaceholder | g222959: 327731 | a vapor golem 48, plaguebone skeleton 23, plaguebone skeleton 23 | 6 | 0.04 | 1440 | - | partly corroborated, low |
| Captain of the Guard | 33-33 | stationaryPlaceholder | g90173: 327735 | plaguebone skeleton 48, plaguebone skeleton 48 | 4 | 0.03 | 1440 | - | partly corroborated, low |
| Captain of the Guard | 33-33 | stationaryPlaceholder | g222957: 327742 | a vapor golem 49, a haze golem 49 | 2 | 0.01 | 1440 | - | partly corroborated, low |
| Lhranc | 60-60 | fixed | g222954: 368260 |  | 100 | 0.66 | 604800 | - | partly corroborated, low |
| Wraith of Jaxion | 45-45 | roamingPlaceholder | g222991: 327600 | gyrating goo 75 | 25 | 0.16 | 1440 | 31 | partly corroborated, low |
| spectral courier | 35-35 | stationaryPlaceholder | g90165: 327594, 327595, 327727 | spurbone skeleton 15, a shadow 15, a haze golem 15, plaguebone skeleton 15, a shadow 15, plaguebone skeleton 15 | 10 | 0.2 | 1440 | - | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: citymist/#Lhranc.lua:7 | Marl Kastane (90016) | 28.1, 1.4, 7 | 0 |
| takp-quests: citymist/#Lord_Rak-Ashiir.lua:25 | Lord Rak`Ashiir (90014) | ?, ?, ? | 0 |
| takp-quests: citymist/#Neh-Ashiir.lua:8 | Neh`Ashiir (90012) | ?, ?, ? | 0 |
| takp-quests: citymist/90005.lua:5 | a black reaver (90005) | ?, ?, ? | 0 |
| takp-quests: citymist/90005.lua:7 | unresolved (computed) | 90179, 90091, 90181 | 90177 |
| takp-quests: citymist/90007.lua:5 | a black reaver (90007) | ?, ?, ? | 0 |
| takp-quests: citymist/90007.lua:7 | Lord Ghiosk (90010) | ?, ?, ? | 0 |
| takp-quests: citymist/90008.lua:5 | a black reaver (90008) | ?, ?, ? | 0 |
| takp-quests: citymist/90008.lua:7 | Neh`Ashiir (90011) | ?, ?, ? | 0 |
| takp-quests: citymist/90009.lua:5 | a black reaver (90009) | ?, ?, ? | 0 |
| takp-quests: citymist/90009.lua:7 | Lord Rak`Ashiir (90013) | ?, ?, ? | 0 |
| takp-quests: citymist/Lhranc.lua:23 | Lhranc (90015) | 85.1, 0.9, 7.8 | 0 |
| peq-quests: citymist/#Lhranc.lua:7 | unresolved (90189) | 28.1, 1.4, 7 | 0 |
| peq-quests: citymist/#Lord_Rak-Ashiir.lua:25 | greater spurbone (90183) | ?, ?, ? | 0 |
| peq-quests: citymist/#Neh-Ashiir.lua:8 | an apparition (90181) | ?, ?, ? | 0 |
| peq-quests: citymist/Lhranc.lua:23 | plaguebone skeleton (90187) | 85.1, 0.9, 7.8 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 34 | patrol | reverses at each end | 12 | 44 | none | 1 |
| 33 | patrol | reverses at each end | 17 | 37 | none | 1 |
| 31 | patrol | reverses at each end | 13 | 41 | none | 1 |
| 32 | patrol | reverses at each end | 16 | 38 | none | 1 |
| 29 | patrol | reverses at each end | 12 | 110 | none | 1 |
| 30 | patrol | reverses at each end | 10 | 111 | none | 1 |
| 27 | random | picks any other waypoint | 6 | 43 | none | 1 |
| 28 | patrol | reverses at each end | 21 | 101 | none | 1 |
| 25 | patrol | reverses at each end | 6 | 241 | none | 1 |
| 26 | patrol | reverses at each end | 8 | 223 | none | 1 |
| 22 | random | picks any other waypoint | 3 | 114 | none | 1 |
| 23 | patrol | reverses at each end | 16 | 70 | none | 1 |
| 21 | patrol | reverses at each end | 16 | 73 | none | 1 |
| 20 | patrol | reverses at each end | 18 | 69 | none | 1 |
| 19 | patrol | reverses at each end | 5 | 209 | none | 1 |
| 24 | patrol | reverses at each end | 8 | 118 | none | 1 |
| 35 | random | picks any other waypoint | 4 | 15 | none | 1 |
| 36 | patrol | reverses at each end | 9 | 36 | none | 1 |
| 9 | patrol | reverses at each end | 11 | 270 | none | 1 |
| 8 | patrol | reverses at each end | 11 | 281 | none | 1 |
| 7 | patrol | reverses at each end | 8 | 188 | none | 1 |
| 6 | random | picks any other waypoint | 4 | 34 | none | 1 |
| 14 | random | picks any other waypoint | 6 | 20 | none | 1 |
| 12 | random | picks any other waypoint | 7 | 90 | none | 1 |
| 17 | patrol | reverses at each end | 22 | 311 | none | 1 |
| 16 | patrol | reverses at each end | 23 | 231 | none | 1 |
| 15 | patrol | reverses at each end | 8 | 295 | none | 1 |
| 11 | patrol | reverses at each end | 8 | 244 | none | 1 |
| 10 | patrol | reverses at each end | 18 | 244 | none | 1 |
| 13 | patrol | reverses at each end | 7 | 249 | none | 1 |
| 3 | random | picks any other waypoint | 13 | 77 | none | 2 |
| 5 | patrol | reverses at each end | 20 | 524 | none | 1 |
| 1 | random | picks any other waypoint | 9 | 93 | none | 1 |
| 2 | random | picks any other waypoint | 11 | 115 | none | 2 |
| 4 | patrol | reverses at each end | 20 | 536 | none | 1 |
| 18 | patrol | reverses at each end | 27 | 295 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
