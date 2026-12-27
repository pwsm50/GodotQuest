# Mines of Droga (`droga`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 467 | 464 |
| Path grids | 98 (1492 waypoints) | 98 |
| Same place within 5 units | 466 | |
| Groups with several entries | 14 of 20 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 4 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 460, named 4, empty 1, questNpc 1, invisibleTrigger 1.

Respawn seconds in TAKP: 1050 (465), 259200 ± 1296 (1), 9000 ± 900 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 467 of 467 TAKP points. The next best convention supports 50. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 467 have geometry overhead, and 467 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/templeofdroga.html) (text 05/27/01, map 04/24/02). Listed types with no name match in either database: Deredators. Listed notable NPCs with no match: Chief RukGus, Stitcher.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Jeren Manri | 81116 | 35 | 472, 1745, -252 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a goblin plaguebringer | mob | 81215 | 29-31 | 215 |
| a goblin slinker | mob | 81217 | 29-31 | 215 |
| a goblin whipcracker | mob | 81223 | 29-31 | 215 |
| a goblin dirtcaller | mob | 81224 | 29-31 | 215 |
| a goblin mosstrooper | mob | 81226 | 29-31 | 215 |
| a goblin rockchanter | mob | 81249 | 29-31 | 215 |
| a goblin firedrowser | mob | 81343 | 29-31 | 215 |
| a goblin bonecharmer | mob | 81388 | 29-31 | 215 |
| a goblin cavehunter | mob | 81004 | 33-35 | 140 |
| a goblin taskmaster | mob | 81010 | 33-35 | 140 |
| a goblin depredator | mob | 81012 | 33-35 | 140 |
| a goblin adept | mob | 81015 | 33-35 | 138 |
| a goblin legate | mob | 81017 | 33-35 | 138 |
| a goblin flamedrowser | mob | 81060 | 33-35 | 138 |
| a goblin boneslaver | mob | 81016 | 33-35 | 137 |
| a goblin dirtscriber | mob | 81035 | 33-35 | 137 |
| a goblin dirttracer | mob | 81123 | 31-33 | 104 |
| a goblin slavedriver | mob | 81131 | 31-33 | 104 |
| a goblin stalagknight | mob | 81466 | 31-33 | 104 |
| a goblin backbiter | mob | 81467 | 31-33 | 104 |
| a goblin stonechanter | mob | 81140 | 31-33 | 98 |
| a goblin flashdrowser | mob | 81149 | 31-33 | 98 |
| a goblin blightcaller | mob | 81161 | 31-33 | 98 |
| a goblin boneseer | mob | 81198 | 31-33 | 96 |
| a goblin fanatic | mob | 81011 | 34-34 | 12 |
| a goblin soothsayer | mob | 81013 | 31-33 | 12 |
| a goblin warder | mob | 81137 | 32-34 | 6 |
| a maddened Burynai | mob | 81002 | 37-37 | 3 |
| a goblin bodyguard | mob | 81005 | 36-36 | 3 |
| an Iksar slave | mob | 81003, 81469 | 23-30 | 2 |
| a goblin canyoneer | mob | 81470 | 35-35 | 2 |
| a goblin penkeeper | mob | 81007 | 33-35 | 1 |
| an enslaved iksar | mob | 81008 | 30-30 | 1 |
| a goblin penmaster | mob | 81009 | 33-35 | 1 |
| a crazed iksar slave | mob | 81014 | 19-22 | 1 |
| a goblin interrogator | mob | 81074 | 33-35 | 1 |
| a goblin traitor | mob | 81117 | 40-40 | 1 |
| an angry goblin | mob | 81464 | 40-40 | 1 |

## Do not render

nothing (81135, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Chief RokGus | 38-38 | stationaryPlaceholder | g223159: 328932 | a goblin cavehunter 10, a goblin taskmaster 15, a goblin depredator 6, a goblin adept 7, a goblin boneslaver 5, a goblin legate 7 and 2 more | 40 | 0.09 | 1050 | - | emulator data only, low |
| Soothsayer Dregzak | 35-35 | stationaryPlaceholder | g223160: 329340 | a goblin cavehunter 10, a goblin taskmaster 15, a goblin depredator 10, a goblin adept 10, a goblin legate 10, a goblin flamedrowser 10 | 35 | 0.08 | 1050 | - | partly corroborated, low |
| a maddened Burynai | 37-37 | roamingPlaceholder | g223161: 328930, 328931, 329361 | a goblin cavehunter 10, a goblin bodyguard 5, a goblin taskmaster 15, a goblin depredator 10, a goblin adept 10, a goblin boneslaver 5 and 3 more | 20 | 0.13 | 1050 | 98 | partly corroborated, low |
| an Iksar slave | 23-30 | stationaryPlaceholder | g81003: 328921 | a crazed iksar slave 75 | 25 | 0.05 | 1050 | - | emulator data only, low |
| an Iksar slave | 23-30 | stationaryPlaceholder | g223162: 328923 | an enslaved iksar 50 | 50 | 0.11 | 1050 | - | emulator data only, low |
| a goblin bodyguard | 36-36 | roamingPlaceholder | g223161: 328930, 328931, 329361 | a maddened Burynai 20, a goblin cavehunter 10, a goblin taskmaster 15, a goblin depredator 10, a goblin adept 10, a goblin boneslaver 5 and 3 more | 5 | 0.03 | 1050 | 98 | emulator data only, low |
| a goblin penkeeper | 33-35 | stationaryPlaceholder | g223167: 328991 | a goblin cavehunter 25, a goblin taskmaster 25, a goblin depredator 25 | 25 | 0.05 | 1050 | - | emulator data only, low |
| an enslaved iksar | 30-30 | stationaryPlaceholder | g223162: 328923 | an Iksar slave 50 | 50 | 0.11 | 1050 | - | emulator data only, low |
| a goblin penmaster | 33-35 | stationaryPlaceholder | g223168: 328919 | a goblin cavehunter 25, a goblin taskmaster 25, a goblin depredator 25 | 25 | 0.05 | 1050 | - | emulator data only, low |
| Overseer Dlubish | 29-29 | roamingPlaceholder | g81449: 329365, 329367 | a goblin dirttracer 9, a goblin slavedriver 9, a goblin stonechanter 9, a goblin flashdrowser 9, a goblin blightcaller 9, a goblin boneseer 9 and 2 more | 28 | 0.12 | 1050 | 53 | emulator data only, low |
| a goblin canyoneer | 35-35 | roamingPlaceholder | g225848: 328920, 329112 | a goblin dirttracer 10, a goblin slavedriver 10, a goblin stonechanter 10, a goblin flashdrowser 25, a goblin blightcaller 10, a goblin stalagknight 10 and 1 more | 10 | 0.04 | 1050 | 56, 70 | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: droga/an_angry_goblin.lua:29 | Warlord Skargus (81006) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 56 | patrol | reverses at each end | 12 | 45 | none | 1 |
| 95 | patrol | reverses at each end | 19 | 67 | none | 1 |
| 97 | patrol | reverses at each end | 11 | 105 | none | 1 |
| 98 | patrol | reverses at each end | 19 | 130 | none | 1 |
| 5 | patrol | reverses at each end | 17 | 135 | none | 1 |
| 96 | patrol | reverses at each end | 18 | 76 | none | 1 |
| 86 | patrol | reverses at each end | 27 | 188 | none | 1 |
| 85 | patrol | reverses at each end | 39 | 183 | none | 1 |
| 81 | patrol | reverses at each end | 21 | 75 | none | 1 |
| 82 | patrol | reverses at each end | 16 | 111 | none | 1 |
| 83 | patrol | reverses at each end | 14 | 79 | none | 1 |
| 84 | patrol | reverses at each end | 21 | 93 | none | 1 |
| 79 | patrol | reverses at each end | 12 | 169 | none | 1 |
| 80 | patrol | reverses at each end | 22 | 200 | none | 1 |
| 78 | patrol | reverses at each end | 18 | 180 | none | 1 |
| 77 | patrol | reverses at each end | 24 | 103 | none | 1 |
| 75 | patrol | reverses at each end | 28 | 141 | none | 1 |
| 76 | patrol | reverses at each end | 29 | 142 | none | 1 |
| 74 | patrol | reverses at each end | 32 | 104 | none | 1 |
| 73 | patrol | reverses at each end | 37 | 117 | none | 1 |
| 57 | patrol | reverses at each end | 6 | 47 | none | 1 |
| 58 | patrol | reverses at each end | 18 | 208 | none | 1 |
| 59 | patrol | reverses at each end | 16 | 235 | none | 1 |
| 60 | patrol | reverses at each end | 17 | 98 | none | 1 |
| 61 | patrol | reverses at each end | 9 | 99 | none | 1 |
| 62 | patrol | reverses at each end | 10 | 191 | none | 1 |
| 63 | patrol | reverses at each end | 12 | 182 | none | 1 |
| 66 | patrol | reverses at each end | 16 | 171 | none | 1 |
| 67 | patrol | reverses at each end | 13 | 101 | none | 1 |
| 68 | patrol | reverses at each end | 11 | 131 | none | 1 |
| 69 | random | picks any other waypoint | 5 | 64 | none | 1 |
| 71 | random | picks any other waypoint | 4 | 43 | none | 1 |
| 70 | patrol | reverses at each end | 11 | 202 | none | 1 |
| 72 | random | picks any other waypoint | 6 | 24 | none | 1 |
| 14 | patrol | reverses at each end | 15 | 130 | none | 1 |
| 19 | random | picks any other waypoint | 5 | 53 | none | 1 |
| 17 | patrol | reverses at each end | 14 | 115 | none | 1 |
| 20 | patrol | reverses at each end | 25 | 149 | none | 1 |
| 21 | patrol | reverses at each end | 27 | 188 | none | 1 |
| 18 | patrol | reverses at each end | 11 | 124 | none | 1 |
| 22 | patrol | reverses at each end | 22 | 140 | none | 1 |
| 16 | patrol | reverses at each end | 27 | 172 | none | 1 |
| 15 | random | picks any other waypoint | 5 | 31 | none | 1 |
| 12 | patrol | reverses at each end | 7 | 51 | none | 1 |
| 48 | patrol | reverses at each end | 7 | 29 | none | 1 |
| 13 | patrol | reverses at each end | 7 | 61 | none | 1 |
| 23 | patrol | reverses at each end | 30 | 136 | none | 1 |
| 24 | patrol | reverses at each end | 24 | 130 | none | 1 |
| 25 | patrol | reverses at each end | 19 | 181 | none | 1 |
| 26 | patrol | reverses at each end | 14 | 270 | none | 1 |
| 27 | patrol | reverses at each end | 11 | 105 | none | 1 |
| 28 | patrol | reverses at each end | 5 | 101 | none | 1 |
| 29 | patrol | reverses at each end | 10 | 162 | none | 1 |
| 31 | patrol | reverses at each end | 13 | 142 | none | 1 |
| 30 | patrol | reverses at each end | 11 | 170 | none | 1 |
| 39 | patrol | reverses at each end | 8 | 97 | none | 1 |
| 38 | patrol | reverses at each end | 16 | 131 | none | 1 |
| 32 | random | picks any other waypoint | 8 | 51 | none | 1 |
| 33 | random | picks any other waypoint | 6 | 233 | none | 1 |
| 34 | patrol | reverses at each end | 10 | 176 | none | 1 |
| 41 | random | picks any other waypoint | 5 | 26 | none | 1 |
| 40 | patrol | reverses at each end | 10 | 79 | none | 1 |
| 35 | patrol | reverses at each end | 14 | 505 | none | 1 |
| 37 | patrol | reverses at each end | 23 | 205 | none | 1 |
| 36 | patrol | reverses at each end | 13 | 234 | none | 1 |
| 42 | patrol | reverses at each end | 12 | 119 | none | 1 |
| 43 | patrol | reverses at each end | 8 | 105 | none | 1 |
| 44 | patrol | reverses at each end | 25 | 100 | none | 1 |
| 45 | patrol | reverses at each end | 12 | 124 | none | 1 |
| 46 | patrol | reverses at each end | 13 | 110 | none | 1 |
| 47 | patrol | reverses at each end | 16 | 103 | none | 1 |
| 9 | patrol | reverses at each end | 11 | 93 | none | 1 |
| 6 | patrol | reverses at each end | 21 | 85 | none | 1 |
| 7 | patrol | reverses at each end | 11 | 260 | none | 1 |
| 8 | patrol | reverses at each end | 6 | 238 | none | 1 |
| 4 | patrol | reverses at each end | 11 | 108 | none | 1 |
| 3 | patrol | reverses at each end | 27 | 182 | none | 1 |
| 2 | patrol | reverses at each end | 18 | 122 | none | 1 |
| 1 | patrol | reverses at each end | 18 | 51 | none | 1 |
| 52 | patrol | reverses at each end | 15 | 184 | none | 1 |
| 51 | patrol | reverses at each end | 9 | 248 | none | 1 |
| 50 | patrol | reverses at each end | 14 | 137 | none | 1 |
| 49 | patrol | reverses at each end | 13 | 101 | none | 1 |
| 11 | random | picks any other waypoint | 5 | 104 | none | 1 |
| 10 | patrol | reverses at each end | 6 | 65 | none | 1 |
| 91 | random | picks any other waypoint | 4 | 92 | none | 1 |
| 93 | patrol | reverses at each end | 8 | 55 | none | 1 |
| 94 | patrol | reverses at each end | 13 | 45 | none | 1 |
| 88 | patrol | reverses at each end | 5 | 83 | none | 1 |
| 87 | patrol | reverses at each end | 16 | 39 | none | 1 |
| 90 | patrol | reverses at each end | 15 | 143 | none | 1 |
| 92 | patrol | reverses at each end | 14 | 123 | none | 1 |
| 89 | patrol | reverses at each end | 17 | 119 | none | 1 |
| 55 | patrol | reverses at each end | 27 | 237 | none | 1 |
| 54 | patrol | reverses at each end | 47 | 250 | none | 1 |
| 53 | patrol | reverses at each end | 30 | 181 | none | 1 |
| 65 | patrol | reverses at each end | 7 | 82 | none | 1 |
| 64 | random | picks any other waypoint | 6 | 36 | none | 1 |

## Problems found

missingGroup 1, weightSum 1, duplicatePoint 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
