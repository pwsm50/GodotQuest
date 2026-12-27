# Field of Bone (`fieldofbone`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 351 | 366 |
| Path grids | 17 (422 waypoints) | 258 |
| Same place within 5 units | 38 | |
| Groups with several entries | 23 of 52 | |
| Linked pools | 1 | not in export |
| Points gated to a later expansion | 3 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 211, animal 117, questNpc 10, named 7, merchant 4, invisibleTrigger 1, trainer 1.

Respawn seconds in TAKP: 36 (197), 360 (111), 1200 (36), 15 (2), 600 ± 30 (2), 1320 (1), 72000 ± 7200 (1), 86400 ± 32400 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 347 of 351 TAKP points. The next best convention supports 86. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 52 have geometry overhead, and 351 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/fieldofbone.html) (text 03/07/01, map 08/22/01). Listed types with no name match in either database: none. Listed notable NPCs with no match: Jairnel Mafury.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Klok Canip | 78078 | 30 | -2260, 3305, 48 | - |
| Klok Tugin | 78079 | 30 | -2360, 3351, 42 | - |
| Klok Acet | 78080 | 30 | -2462, 2984, 48 | - |
| Klok Naman | 78081 | 30 | -2651, 3294, 48 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Oracle Vauris | 78082 | 61 | -1379, -363, -52 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Trooper Taer | 78020 | 50 | -2633, 3594, 8 | 2 |
| Oracle Qulin | 78064 | 40 | 1969, 1197, -155 | - |
| Trooper Gummin | 78069 | 50 | -2203, 3184, 8 | - |
| Crusader Quarg | 78072 | 50 | -2548, 3138, 8 | 6 |
| Trooper Chikzik | 78073 | 50 | -2551, 3133, 8 | - |
| Trooper Harpin | 78074 | 50 | -2300, 3312, 8 | - |
| Trooper Grouko | 78075 | 50 | -2606, 3523, 8 | - |
| Trooper Mozo | 78076 | 50 | -2558, 3566, 8 | - |
| Warlord Zyzz | 78077 | 51 | -2486, 3187, 48 | - |
| Pendle Dashinger | 78102 | 30 | -1941, 262, -53 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a large scorpion | animal | 78052 | 4-6 | 120 |
| decaying skeleton | mob | 78036 | 1-1 | 105 |
| a scorpion | animal | 78002 | 2-2 | 97 |
| carrion beetle hatchling | animal | 78042 | 1-3 | 97 |
| greater scalebone | mob | 78109 | 13-15 | 93 |
| a scaled wolf pup | animal | 78004 | 1-1 | 92 |
| a heartsting scorpion | animal | 78021 | 12-14 | 90 |
| emerald fencer | mob | 78001 | 12-14 | 88 |
| a bonebinder | mob | 78006 | 12-14 | 87 |
| bonecrawler | mob | 78215 | 5-7 | 82 |
| greater skeleton | mob | 78242 | 11-13 | 75 |
| carrion shredder | mob | 78051 | 5-7 | 73 |
| skeleton | mob | 78116 | 4-6 | 73 |
| an Iksar footpad | mob | 78108 | 5-7 | 72 |
| a scaled wolf stalker | animal | 78011 | 13-15 | 64 |
| a giant scorpion | animal | 78010 | 8-10 | 60 |
| scalebone skeleton | mob | 78045 | 7-9 | 60 |
| lesser charbone skeleton | mob | 78353 | 17-19 | 59 |
| lesser icebone skeleton | mob | 78194 | 16-18 | 56 |
| large heartsting scorpion | animal | 78289 | 16-18 | 56 |
| emerald scarab | mob | 78163 | 1-3 | 54 |
| bonebinder hatchling | mob | 78038 | 2-4 | 52 |
| bonecrawler hatchling | mob | 78354 | 2-4 | 51 |
| an iksar bandit | mob | 78046 | 8-10 | 46 |
| a scaled wolf hunter | animal | 78111 | 9-11 | 45 |
| a scaled wolf tracker | animal | 78110 | 17-19 | 43 |
| a Burynai excavator | mob | 78024 | 13-15 | 34 |
| a burynai burrower | mob | 78032 | 10-12 | 34 |
| an Iksar bandit | mob | 78356 | 8-10 | 33 |
| an Iksar marauder | mob | 78099 | 14-16 | 29 |
| a scaled wolf cub | animal | 78106 | 2-4 | 22 |
| carrion queen | mob | 78005 | 12-14 | 20 |
| a scaled wolf | animal | 78060 | 5-7 | 20 |
| an Iksar brigand | mob | 78118 | 11-13 | 18 |
| an Iksar manslayer | mob | 78066 | 17-19 | 17 |
| burynaibane spider | animal | 78349 | 2-4 | 17 |
| servant of Sythrax | mob | 78312, 78359 | 25-29 | 8 |
| a burynai sapper | mob | 78007 | 16-18 | 5 |
| a burynai cutter | mob | 78008 | 20-22 | 5 |
| a militia skeleton | mob | 78173 | 4-6 | 3 |
| a rogue shaman | mob | 78012 | 8-10 | 1 |
| a scaled prowler | mob | 78013 | 8-10 | 1 |
| targishin | mob | 78014 | 31-35 | 1 |
| the tangrin | mob | 78070 | 54-54 | 1 |
| skeletal jester | mob | 78185 | 28-30 | 1 |

## Do not render

Cudgel Ping (78190, race 127, body type 11).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Iksar Dakoit | 16-18 | linkedPool | g222728: 331815, 368221, 368222 | emerald fencer 20, a heartsting scorpion 20, an Iksar manslayer 20, greater skeleton 20, lesser charbone skeleton 19 | 1 | 0 | 36 | - | emulator data only, low |
| Scourgetail Scorpion | 14-15 | fixed | g222782: 368240 |  | 100 | 0.29 | 86400 ± 32400 | 13 | partly corroborated, low |
| a rogue shaman | 8-10 | roamingPlaceholder | g222783: 368241 | an iksar bandit 35, an Iksar bandit 35 | 30 | 0.09 | 1200 | 14 | emulator data only, low |
| a scaled prowler | 8-10 | roamingPlaceholder | g222784: 331639 | a giant scorpion 16, a scaled wolf stalker 16, scalebone skeleton 16, carrion shredder 16, a large scorpion 17, skeleton 17 | 2 | 0.01 | 36 | - | emulator data only, low |
| Trooper Taer | 50-50 | fixed | g222443: 368074 |  | 100 | 0.29 | 1200 | 2 | emulator data only, low |
| Oracle Qulin | 40-40 | fixed (later era) | g78064: 331694 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Trooper Gummin | 50-50 | fixed | g78069: 331700 |  | 100 | 0.29 | 1200 | - | emulator data only, low |
| Crusader Bodli | 50-50 | fixed | g78071: 331676 |  | 100 | 0.29 | 600 ± 30 | 5 | emulator data only, low |
| Crusader Quarg | 50-50 | fixed | g78072: 331723 |  | 100 | 0.29 | 600 ± 30 | 6 | emulator data only, low |
| Trooper Chikzik | 50-50 | fixed | g78073: 331725 |  | 100 | 0.29 | 1200 | - | emulator data only, low |
| Trooper Harpin | 50-50 | fixed | g78074: 331665 |  | 100 | 0.29 | 1200 | - | emulator data only, low |
| Trooper Grouko | 50-50 | fixed | g78075: 331727 |  | 100 | 0.29 | 1200 | - | emulator data only, low |
| Trooper Mozo | 50-50 | fixed | g78076: 331706 |  | 100 | 0.29 | 1200 | - | emulator data only, low |
| Warlord Zyzz | 51-51 | fixed | g78077: 331718 |  | 100 | 0.29 | 1200 | - | emulator data only, low |
| Gharg Oberbord | 31-31 | fixed | g78090: 331924 |  | 100 | 0.29 | 1200 | - | partly corroborated, low |
| Pendle Dashinger | 30-30 | fixed (later era) | g78102: 331954 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Kerosh Blackhand | 33-33 | stationaryPlaceholder | g78132: 331953 | an Iksar marauder 70 | 30 | 0.09 | 360 | - | partly corroborated, low |
| Jairnel Marfury | 30-30 | fixed | g78134: 331711 |  | 100 | 0.29 | 15 | 3 | emulator data only, low |
| Sythrax guardian | 28-30 | fixed | g78154: 331925, 331928, 331929 |  | 100 | 0.87 | 360 | - | emulator data only, low |
| Servant of Sythrax | 25-29 | stationaryPlaceholder | g78312: 331918, 331919, 331922 and 5 more | servant of Sythrax 33, servant of Sythrax 34 | 33 | 0.76 | 360 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: fieldofbone/an_Iksar_manslayer.lua:3 | a lesser spirit (78211) | ?, ?, ? | 0 |
| takp-quests: fieldofbone/Oracle_Qulin.lua:12 | An Arisen Iksar (78000) | ?, ?, ? | 0 |
| peq-quests: fieldofbone/#an_iksar_manslayer.pl:8 | a lesser spirit (78211) | ?, ?, ? | 0 |
| peq-quests: fieldofbone/Mardic_Crimsonsteel.lua:23 | unresolved (78212) | 920, 518, 175 | 0 |
| peq-quests: fieldofbone/Mardic_Crimsonsteel.lua:30 | unresolved (78213) | 985, 520, 175 | 0 |
| peq-quests: fieldofbone/Oracle_Qulin.lua:13 | bonecrawler (78215) | ?, ?, ? | 0 |

## Conditions and clock

Condition 1 FoBNight; Condition 2 FoBDay. EnableNight: hour 21, sets condition 1 to 1; DisableNight: hour 7, sets condition 1 to 0; EnableDay: hour 7, sets condition 2 to 1; DisableDay: hour 21, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 15 | random | picks any other waypoint | 89 | 431 | none | 36 |
| 9 | random | picks any other waypoint | 25 | 62 | none | 5 |
| 16 | random | picks any other waypoint | 73 | 286 | none | 27 |
| 5 | circular | after the last waypoint it goes to the first | 17 | 462 | none | 1 |
| 10 | random | picks any other waypoint | 13 | 60 | none | 2 |
| 3 | patrol | reverses at each end | 21 | 779 | none | 2 |
| 11 | random | picks any other waypoint | 27 | 42 | none | 4 |
| 6 | circular | after the last waypoint it goes to the first | 24 | 601 | none | 1 |
| 12 | random | picks any other waypoint | 26 | 31 | none | 4 |
| 7 | patrol | reverses at each end | 17 | 203 | none | 1 |
| 1 | patrol | reverses at each end | 4 | 95 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 15 | 478 | 1, 2, 3, 4, 5, 6, 7, 8 and 7 more | 1 |
| 8 | patrol | reverses at each end | 19 | 180 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 14 | 510 | none | 1 |
| 13 | oneWayRepop | despawns at the end and starts its respawn timer | 11 | 1609 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 21 | 2067 | none | 1 |
| 17 | patrol | reverses at each end | 6 | 277 | none | 1 |

## Problems found

floorMismatch 5. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
