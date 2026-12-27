# Frontier Mountains (`frontiermtns`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 327 | 332 |
| Path grids | 27 (246 waypoints) | 247 |
| Same place within 5 units | 70 | |
| Groups with several entries | 22 of 72 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 3 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 321, named 3, questNpc 2, invisibleTrigger 1.

Respawn seconds in TAKP: 640 (326), 1200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 220 of 327 TAKP points. The next best convention supports 29. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 61 have geometry overhead, and 327 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/frontiermtns.html) (text 03/06/01, map 03/06/01). Listed types with no name match in either database: Boneseekers, Dragoons. Listed notable NPCs with no match: Goblin Herb Collector, Goblin Trail Blazer, Goblin Chieftain, Goblin Headhunter, Goblin Dustscryer, Wandering Stonehealer, Overseer Miklik, Diseased Brute, Drake Tamer, Sarnak Bloodbinder, Sarnak Rebel, Eldrak Howlingbear.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Finrin Talister | 92109 | 61 | -2212, 1484, -411 | - |
| Mentrax Mountainbone | 92148 | 50 | 389, 459, -305 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a burynai digmaster | mob | 92049 | 28-32 | 72 |
| a burynai miner | mob | 92090 | 24-28 | 56 |
| a goblin whipcracker | mob | 92005 | 29-31 | 55 |
| a burynai cenobite | mob | 92051 | 32-36 | 51 |
| a burynai rockshaper | mob | 92061 | 32-36 | 50 |
| a goblin bonecharmer | mob | 92164 | 29-31 | 49 |
| a goblin plaguebringer | mob | 92116 | 29-31 | 47 |
| a goblin rockchanter | mob | 92006 | 29-31 | 46 |
| a mountain giant hillock | mob | 92076 | 24-28 | 34 |
| a goblin slavedriver | mob | 92092 | 31-33 | 34 |
| a gorging brute | mob | 92071 | 26-30 | 29 |
| a goblin taskmaster | mob | 92019 | 33-35 | 28 |
| goblin raider | mob | 92027 | 25-29 | 28 |
| a goblin boneseer | mob | 92016 | 31-33 | 27 |
| a mountain giant tump | mob | 92032 | 27-31 | 27 |
| a goblin blightcaller | mob | 92125 | 31-33 | 26 |
| a goblin stonechanter | mob | 92196 | 31-33 | 26 |
| a goblin adept | mob | 92000 | 33-35 | 25 |
| a goblin boneslaver | mob | 92064 | 33-35 | 25 |
| a goblin legate | mob | 92134 | 33-35 | 25 |
| a goblin dirtcaller | mob | 92132 | 29-31 | 22 |
| a ravenous brute | mob | 92080 | 31-35 | 20 |
| a mountain giant brae | mob | 92099 | 30-34 | 18 |
| a mountain giant craig | mob | 92052 | 33-37 | 17 |
| a Sarnak knight | mob | 92001 | 33-37 | 9 |
| a Sarnak enthusiast | mob | 92088 | 33-37 | 9 |
| a Sarnak partisan | mob | 92096 | 29-33 | 9 |
| a sarnak berzerker | mob | 92119 | 29-33 | 9 |
| a goblin dirttracer | mob | 92058 | 31-33 | 1 |
| a human skeleton | mob | 92084 | 40-40 | 1 |
| a sarnak spy | mob | 92107 | 40-40 | 1 |

## Do not render

_ (92042, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Eldak Howlingbear | 50-50 | fixed | g92043: 332836 |  | 100 | 0.31 | 640 | - | emulator data only, low |
| a goblin dirttracer | 31-33 | roamingPlaceholder | g223125: 332908 | a goblin whipcracker 33, a goblin dirtcaller 34 | 33 | 0.1 | 640 | 7 | emulator data only, low |
| Thuuga Dengible | 50-50 | fixed (later era) | g92081: 332835 |  | 100 | 0 | 640 | - | emulator data only, low |
| Snaorf | 35-37 | fixed | g92133: 333072 |  | 100 | 0.31 | 640 | - | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| peq-quests: frontiermtns/#a_goblin_whipcracker.lua:7 | unresolved (92198) | 2436, 3546, 320 | 0 |
| peq-quests: frontiermtns/#a_goblin_whipcracker.lua:8 | unresolved (92199) | 2404, 3541, 322 | 0 |
| peq-quests: frontiermtns/#a_goblin_whipcracker.lua:9 | unresolved (92200) | 2470, 3551, 313 | 0 |
| peq-quests: frontiermtns/an_angry_goblin.pl:23 | unresolved (92185) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 19 | random | picks any other waypoint | 3 | 66 | none | 1 |
| 23 | random | picks any other waypoint | 4 | 171 | none | 1 |
| 30 | random | picks any other waypoint | 10 | 2112 | none | 1 |
| 5 | patrol | reverses at each end | 14 | 82 | none | 1 |
| 4 | random | picks any other waypoint | 5 | 49 | none | 1 |
| 3 | patrol | reverses at each end | 8 | 110 | none | 1 |
| 2 | random | picks any other waypoint | 5 | 61 | none | 1 |
| 1 | random | picks any other waypoint | 7 | 67 | none | 1 |
| 7 | patrol | reverses at each end | 20 | 275 | none | 1 |
| 6 | patrol | reverses at each end | 7 | 227 | none | 1 |
| 8 | random | picks any other waypoint | 4 | 74 | none | 1 |
| 9 | patrol | reverses at each end | 10 | 87 | none | 1 |
| 13 | random | picks any other waypoint | 5 | 28 | none | 1 |
| 12 | patrol | reverses at each end | 9 | 67 | none | 1 |
| 14 | patrol | reverses at each end | 10 | 98 | none | 1 |
| 10 | random | picks any other waypoint | 6 | 140 | none | 1 |
| 15 | patrol | reverses at each end | 25 | 399 | none | 1 |
| 16 | patrol | reverses at each end | 16 | 380 | none | 1 |
| 21 | patrol | reverses at each end | 10 | 342 | none | 1 |
| 22 | random | picks any other waypoint | 6 | 365 | none | 1 |
| 26 | patrol | reverses at each end | 18 | 466 | none | 1 |
| 24 | patrol | reverses at each end | 7 | 473 | none | 1 |
| 20 | random | picks any other waypoint | 3 | 61 | none | 1 |
| 25 | patrol | reverses at each end | 7 | 306 | none | 1 |
| 18 | random | picks any other waypoint | 4 | 27 | none | 1 |
| 17 | random | picks any other waypoint | 3 | 78 | none | 1 |
| 11 | patrol | reverses at each end | 20 | 83 | none | 1 |

## Problems found

weightSum 3, floorMismatch 215. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
