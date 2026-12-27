# Lair of the Splitpaw (`paw`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Era: opened 1999-03-16, revamped 2000-04-10 (high confidence). Launch version is the low-level one with Grisok, Phido and Ghanex Drah. The patch of 2000-04-10 brought the Mas and Val gnolls. A second revamp is reported for 2005-01-26. In TAKP, points switched off by OldPlane_Hate_Sky are the launch version.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 308 | 172 |
| Path grids | 18 (552 waypoints) | 9 |
| Same place within 5 units | 201 | |
| Groups with several entries | 18 of 47 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 170 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 260, guard 20, animal 18, named 9, questNpc 1.

Respawn seconds in TAKP: 1200 (306), 300 (1), 360 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 303 of 308 TAKP points. The next best convention supports 63. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

7 points are in water, 308 have geometry overhead, and 308 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/splitpaw.html) (text 05/27/01, map 01/06/01). Listed types with no name match in either database: Gnoll Ranks (least to most powerful): Mas, Val; Gnoll Classes:  Lteth--Rogues, Tesch--Warriors, Nisch--Shaman/Cleric. Listed notable NPCs with no match: Ischva Mal.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Splitpaw_Lair) zone page timer: 6:30. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 22:00 gnolls, 28:00 the Ishva Mal, and warns that it is unreliable. TAKP's most common timer is 1200 s. Notables with no match: a Lteth Val Deviant, a Tesch Val Brute, Apprentice Ishva Mas.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| a Splitpaw guard | 18014 | 6-10 | 561, 135, 12; 624, 173, 6; 633, 86, 4 and 14 more | - |
| a Tesch Val Guard | 18063 | 38 | 727, -425, 4; 667, -420, 4 | - |
| a Nisch Val Guard | 18097 | 37 | 666, -454, 4 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Brother Hayle | 18071 | 24 | 382, 329, 16 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a Splitpaw gnoll | mob | 18015, 18028 | 4-8 | 48 |
| a Tesch Mal Gnoll | mob | 18020 | 29-33 | 29 |
| a Tesch Val Gnoll | mob | 18074 | 32-35 | 23 |
| a Tesch Mas Gnoll | mob | 18039 | 25-29 | 21 |
| a Splitpaw noble | mob | 18011 | 10-12 | 15 |
| a Splitpaw shaman | mob | 18012 | 8-10 | 13 |
| a giant snake | animal | 18022 | 7-9 | 13 |
| a large snake | animal | 18023 | 4-6 | 13 |
| a Lteth Val Gnoll | mob | 18044, 18119 | 23-25 | 13 |
| a gnoll | mob | 18016, 18024 | 4-9 | 11 |
| a gnoll prisoner | mob | 18059 | 19-21 | 11 |
| a Nisch Mas Gnoll | mob | 18079, 18121 | 27-31 | 11 |
| a Nisch Val Gnoll | mob | 18029 | 33-35 | 8 |
| a Rosch Mas gnoll | mob | 18080 | 25-29 | 8 |
| a Rosch Mas Gnoll | mob | 18123, 18124 | 25-29 | 8 |
| a Lteth Mal Gnoll | mob | 18008 | 19-22 | 7 |
| a gaduladian widemouth | mob | 18066 | 30-34 | 7 |
| a Rosch Val Gnoll | mob | 18092, 18129, 18131 | 33-35 | 6 |
| a Rosch Val gnoll | mob | 18130 | 33-35 | 6 |
| a bat | animal | 18025 | 1-1 | 5 |
| a Rosch Mal gnoll | mob | 18033, 18091, 18126 | 29-33 | 5 |
| a Nisch Mal Gnoll | mob | 18040 | 31-33 | 5 |
| a Rosch Mal Gnoll | mob | 18127 | 29-33 | 5 |
| a hiding gnoll | mob | 18064 | 19-21 | 4 |
| a Splitpaw commander | mob | 18007 | 12-14 | 3 |
| a gnoll shaman | mob | 18013 | 7-9 | 3 |
| a Lteth Mas Gnoll | mob | 18031 | 20-23 | 3 |
| gnoll prisoner | mob | 18017 | 2-4 | 2 |
| a zombie | mob | 18019 | 6-8 | 2 |
| a skeleton | mob | 18021 | 4-6 | 2 |
| a Splitpaw captain | mob | 18009 | 15-17 | 1 |
| a gnoll high shaman | mob | 18030 | 10-12 | 1 |
| a Lteth Val Scribe | mob | 18076 | 30-30 | 1 |
| a Ishva Lteth gnoll | mob | 18083 | 35-35 | 1 |
| a one eyed gnoll | mob | 18101 | 35-35 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| The Ishva Mal | 40-40 | stationaryPlaceholder (later era) | g18083: 344386 | a Ishva Lteth gnoll 50 | 50 | 0 | 1200 | - | emulator data only, low |
| Nisch Val Torash Mashk | 37-39 | stationaryPlaceholder (later era) | g222324: 344405 | a Nisch Val Gnoll 65 | 35 | 0 | 1200 | - | partly corroborated, low |
| High Shaman Grisok | 17-19 | stationaryPlaceholder | g448121: 11448600 | Shaman Lenrel 20, a Splitpaw shaman 70 | 10 | 0.07 | 1200 | - | emulator data only, low |
| High Shaman Phido | 17-19 | stationaryPlaceholder | g448120: 11448653 | Shaman Ren`Rex 20, a Splitpaw shaman 70 | 10 | 0.07 | 1200 | - | emulator data only, low |
| Shaman Lenrel | 14-16 | stationaryPlaceholder | g448121: 11448600 | High Shaman Grisok 10, a Splitpaw shaman 70 | 20 | 0.14 | 1200 | - | emulator data only, low |
| Shaman Ren`Rex | 15-17 | stationaryPlaceholder | g448120: 11448653 | High Shaman Phido 10, a Splitpaw shaman 70 | 20 | 0.14 | 1200 | - | emulator data only, low |
| Ghanex Drah | 15-17 | fixed | g448114: 11448608 |  | 100 | 0.72 | 1200 | - | emulator data only, low |
| Verishe Mal Executioner | 33-33 | fixed (later era) | g18010: 344356 |  | 100 | 0 | 1200 | - | emulator data only, low |
| a gnoll shaman | 7-9 | fixed | g448108: 11448567, 11448603 |  | 100 | 1.45 | 1200 | - | emulator data only, low |
| a gnoll shaman | 7-9 | stationaryPlaceholder | g448118: 11448634 | Kurrpok Splitpaw 50, a gnoll high shaman 25 | 25 | 0.18 | 1200 | - | emulator data only, low |
| Gelatinous Cube | 12-14 | roamingPlaceholder | g448105: 11448551, 11448668, 11448670 and 2 more | a bat 80 | 20 | 0.72 | 1200 | 10, 11, 13, 16, 17 | emulator data only, low |
| Kurrpok Splitpaw | 17-17 | fixed (later era) | g222325: 368019 |  | 100 | 0 | 300 | - | partly corroborated, low |
| Kurrpok Splitpaw | 17-17 | stationaryPlaceholder | g448118: 11448634 | a gnoll shaman 25, a gnoll high shaman 25 | 50 | 0.36 | 1200 | - | partly corroborated, low |
| a gnoll high shaman | 10-12 | stationaryPlaceholder | g448118: 11448634 | a gnoll shaman 25, Kurrpok Splitpaw 50 | 25 | 0.18 | 1200 | - | emulator data only, low |
| a Lteth Val Scribe | 30-30 | stationaryPlaceholder (later era) | g18076: 344525 | a Lteth Val Gnoll 40, a Lteth Val Gnoll 40 | 20 | 0 | 360 | - | emulator data only, low |
| a Ishva Lteth gnoll | 35-35 | stationaryPlaceholder (later era) | g18083: 344386 | The Ishva Mal 50 | 50 | 0 | 1200 | - | emulator data only, low |
| Brother Gruff | 14-16 | fixed | g18089: 344489 |  | 100 | 0.72 | 1200 | - | emulator data only, low |
| a one eyed gnoll | 35-35 | stationaryPlaceholder (later era) | g222323: 344526 | a Nisch Mas Gnoll 70 | 30 | 0 | 1200 | - | emulator data only, low |
| Tesch Val Deval`Nmak | 39-39 | stationaryPlaceholder (later era) | g18103: 344442 | a Tesch Val Gnoll 65 | 35 | 0 | 1200 | - | partly corroborated, low |
| Rosch Val L`Vlor | 37-39 | stationaryPlaceholder (later era) | g222326: 344434 | a Rosch Val Gnoll 25, a Rosch Val Gnoll 25, a Rosch Val gnoll 25 | 25 | 0 | 1200 | - | partly corroborated, low |
| Tesch Val Kadvem | 39-39 | stationaryPlaceholder (later era) | g222327: 344359 | a Tesch Val Gnoll 65 | 35 | 0 | 1200 | - | partly corroborated, low |
| Verishe Mal Judge | 32-35 | fixed (later era) | g18117: 344465, 344466, 344467 |  | 100 | 0 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: paw/#Kurrpok_Splitpaw.lua:2 | Zixx Nenix (18026) | -189, 623, 4.95 | 15 |
| takp-quests: paw/Ghanex_Drah.lua:2 | Ghanex the Resurrected (18032) | -172, 1263, 2.7 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 9 | circular | after the last waypoint it goes to the first | 337 | 152 | 147, 148, 151, 152, 164, 167, 168, 236 and 3 more | 1 |
| 1 | circular | after the last waypoint it goes to the first | 21 | 86 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 21 | 55 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 10 | 48 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 12 | 68 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 16 | 78 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 15 | 67 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 11 | 65 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 25 | 128 | none | 1 |
| 10 | patrol | reverses at each end | 6 | 111 | none | 1 |
| 11 | patrol | reverses at each end | 5 | 81 | none | 1 |
| 12 | patrol | reverses at each end | 6 | 135 | none | 1 |
| 13 | patrol | reverses at each end | 13 | 98 | none | 1 |
| 14 | patrol | reverses at each end | 9 | 95 | none | 1 |
| 18 | patrol | reverses at each end | 11 | 81 | none | 1 |
| 19 | patrol | reverses at each end | 8 | 95 | none | 1 |
| 16 | patrol | reverses at each end | 11 | 65 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 15 | 98 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
