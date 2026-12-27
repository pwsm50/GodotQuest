# Swamp of No Hope (`swampofnohope`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 469 | 457 |
| Path grids | 29 (1344 waypoints) | 301 |
| Same place within 5 units | 149 | |
| Groups with several entries | 50 of 94 | |
| Linked pools | 4 | not in export |
| Points gated to a later expansion | 18 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 384, animal 47, named 17, questNpc 15, merchant 4, invisibleTrigger 1, guard 1.

Respawn seconds in TAKP: 1200 (288), 605 (146), 900 (15), 30 (10), 6 (5), 60 (3), 43200 (1), 172800 ± 86400 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 448 of 469 TAKP points. The next best convention supports 86. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

69 points are in water, 100 have geometry overhead, and 469 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/swampofnohope.html) (text 12/22/02, map 04/24/00). Listed types with no name match in either database: Frogloks of all Types, including: Tad, Heartblood Plant, Black Avengers. Listed notable NPCs with no match: Vissisx, Umpill.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Klok Bygle | 83069 | 30 | 2714, 2816, 44 | - |
| Klok Gokrok | 83070 | 30 | 2648, 2727, 43 | - |
| Klok Migo | 83071 | 30 | 2467, 2911, 44 | - |
| Klok Roshin | 83072 | 30 | 2428, 2951, 44 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Captain Nedar | 83034 | 50 | 2645, 3031, 44 | - |
| froglok krup guard | 83044 | 22-24 | -1533, -1479, 28; -1209, -1536, 43; -1576, -1395, 28 and 6 more | 17, 16, 18, 10 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Ulump Pujluk | 83030 | 55 | -110, -1759, -17 | - |
| Mystic Dovan | 83036 | 35 | 2645, 3031, 44 | - |
| Scout Eyru | 83037 | 15 | -3655, 2325, 41 | - |
| Trooper Fodcod | 83061 | 50 | 2779, 2821, 4 | - |
| Trooper Nilzik | 83062 | 50 | 2962, 3097, 4 | - |
| Trooper Inkin | 83063 | 50 | 2996, 3055, 4 | - |
| Trooper Keat | 83064 | 50 | 2699, 3157, 4 | - |
| Trooper Harkee | 83065 | 50 | 2571, 3029, 4 | - |
| Trooper Lorgen | 83066 | 50 | 2442, 2922, 4 | - |
| Warlord Hikyg | 83067 | 51 | 2632, 2989, 44 | - |
| Ssessthrass | 83074 | 55 | 3796, 1596, 73 | - |
| Dugroz | 83149 | 30 | 420, -4035, 199; -262, -1776, -9 | - |
| Footman Moglok | 83172 | 11-13 | 2810, 2884, 4 | - |
| Grik the Exile | 83221 | 45 | 1405, -1361, -5 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| froglok gaz knight | mob | 83146 | 19-23 | 82 |
| froglok tuk knight | mob | 83010 | 14-16 | 78 |
| froglok gaz warrior | mob | 83002 | 17-19 | 77 |
| froglok ton shaman | mob | 83101 | 17-19 | 67 |
| froglok gaz shaman | mob | 83004 | 14-16 | 64 |
| a froglok fisher | mob | 83015 | 5-7 | 48 |
| a froglok skipper | mob | 83053 | 3-5 | 41 |
| a giant marsh leech | mob | 83140 | 8-10 | 36 |
| man eating fern | mob | 83026 | 10-12 | 32 |
| an insatiable nibbler | mob | 83045 | 13-15 | 32 |
| a giant mosquito | animal | 83136 | 7-9 | 32 |
| greater scalebone | mob | 83186 | 13-15 | 32 |
| a mosquito | animal | 83018 | 1-1 | 31 |
| decaying skeleton | mob | 83020 | 1-1 | 31 |
| a froglok tad | mob | 83033 | 2-2 | 31 |
| a marsh leech | mob | 83113 | 5-7 | 31 |
| a froglok bounder | mob | 83038 | 8-10 | 28 |
| a giant swamp leech | mob | 83040 | 2-4 | 28 |
| a large mosquito | animal | 83050 | 3-5 | 28 |
| venomous lamprey | mob | 83093 | 22-26 | 28 |
| a swamp leech | mob | 83000 | 1-1 | 27 |
| an insatiable gnawer | mob | 83103 | 17-19 | 27 |
| man eating vine | mob | 83022 | 22-26 | 26 |
| man eating shrub | mob | 83049 | 6-8 | 26 |
| war boned skeleton | mob | 83091 | 20-22 | 26 |
| a scourgewing mosquito | animal | 83080 | 22-26 | 25 |
| a mire leech | mob | 83116 | 11-13 | 25 |
| a bloodvein mosquito | animal | 83120 | 11-13 | 25 |
| an insatiable devourer | mob | 83279 | 23-24 | 25 |
| a giant morass leech | mob | 83454 | 20-22 | 25 |
| skeleton | mob | 83031 | 4-6 | 23 |
| an Iksar marauder | mob | 83190 | 14-16 | 22 |
| scalebone skeleton | mob | 83134 | 7-9 | 21 |
| an Iksar brigand | mob | 83153 | 11-13 | 21 |
| froglok shin shaman | mob | 83094 | 19-23 | 19 |
| large bloodvein mosquito | animal | 83187 | 15-17 | 19 |
| froglok tuk shaman | mob | 83052 | 11-13 | 18 |
| froglok tuk warrior | mob | 83124 | 11-13 | 18 |
| escaped froglok slave | mob | 83048 | 3-5 | 16 |
| a giant mire leech | mob | 83129 | 14-16 | 16 |
| an Iksar manslayer | mob | 83108 | 17-19 | 15 |
| A black ravenger | mob | 83154 | 55-55 | 15 |
| man eating creeper | mob | 83111 | 14-16 | 12 |
| greater skeleton | mob | 83127 | 11-13 | 11 |
| a morass leech | mob | 83035 | 17-19 | 9 |
| an escaped froglok | mob | 83047 | 3-5 | 9 |
|  | mob | 83155 | 1-1 | 9 |
| a froglok repairer | mob | 83041 | 18-22 | 8 |
| icebone skeleton | mob | 83151 | 22-24 | 6 |
| charbone skeleton | mob | 83202 | 23-27 | 6 |
| lesser charbone skeleton | mob | 83054 | 17-19 | 5 |
| lesser icebone skeleton | mob | 83114 | 16-18 | 5 |
| froglok tuk warder | mob | 83013 | 14-16 | 4 |
| froglok gaz warder | mob | 83051 | 16-18 | 4 |
| a froglok escort | mob | 83243 | 3-5 | 4 |
| giant bloodvein mosquito | animal | 83278 | 18-22 | 4 |
| froglok raider | mob | 83021 | 9-11 | 3 |
| man eating plant | mob | 83110 | 18-20 | 3 |
| a froglok outlander | mob | 83039, 83042 | 20-22 | 2 |
| an Iksar footpad | mob | 83142 | 5-7 | 2 |
| a froglok gaz knight | mob | 83043 | 17-19 | 1 |
| an Iksar bandit | mob | 83055 | 8-10 | 1 |
| froglok ton warrior | mob | 83099 | 22-26 | 1 |
| a froglok ton shaman | mob | 83171 | 17-19 | 1 |
| an Iksar outcast | mob | 83192 | 3-3 | 1 |

## Do not render

A huge (83230, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Ichorspike | 23-23 | linkedPool | g222675: 354383, 11449064 | Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1, Bloodskull 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Weeping Mantrap | 25-25 | linkedPool | g222679: 368210, 368211, 11449065 | Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1, Blackbone 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | emulator data only, low |
| Bloodgorge | 23-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1, Blackbone 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | partly corroborated, low |
| Ebon Bloodrose | 22-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1, Blackbone 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | emulator data only, low |
| Grimewurm | 22-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Venomwing 1, Heartblood Fern 1, Blackbone 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | partly corroborated, low |
| Venomwing | 25-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Heartblood Fern 1, Blackbone 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | partly corroborated, low |
| Heartblood Fern | 24-26 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Blackbone 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | emulator data only, low |
| Blackbone | 23-24 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | emulator data only, low |
| Bloodvein | 25-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | emulator data only, low |
| Two Tails | 25-27 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | partly corroborated, low |
| Grizshnok | 22-24 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | partly corroborated, low |
| Bulsgor | 22-26 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1, Bloodskull 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| froglok raider | 9-11 | roamingPlaceholder | g222772: 368235, 368236, 368237 | man eating vine 20, venomous lamprey 20, a giant marsh leech 20, large bloodvein mosquito 20 | 20 | 0.14 | 60 | 29 | emulator data only, low |
| Fakraa the Forsaken | 25-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | partly corroborated, low |
| Deadeye | 26-26 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | partly corroborated, low |
| Froglok berserker | 25-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 81 | 0.37 | 6 | 26, 27, 28 | emulator data only, low |
| Dreesix Ghoultongue | 25-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | partly corroborated, low |
| Froglok Impaler | 25-25 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Woggir 1, Blackwing 1, Bleeder 1, Bloodskull 1 and 13 more | 81 | 0.18 | 6 | 24, 25 | emulator data only, low |
| Soblohg | 25-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | partly corroborated, low |
| Ulump Pujluk | 55-55 | fixed | g83030: 354136 |  | 100 | 0.23 | 43200 | - | partly corroborated, low |
| Frayk | 25-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | partly corroborated, low |
| Scout Eyru | 15-15 | fixed (later era) | g222685: 368219 |  | 100 | 0 | 172800 ± 86400 | - | emulator data only, low |
| a froglok outlander | 20-22 | stationaryPlaceholder | g83108: 354222 | an Iksar manslayer 20 | 80 | 0.18 | 1200 | - | emulator data only, low |
| a froglok outlander | 20-22 | stationaryPlaceholder | g83171: 354223 | a froglok gaz knight 70, a froglok ton shaman 25 | 5 | 0.01 | 1200 | - | emulator data only, low |
| froglok krup guard | 22-24 | roamingPlaceholder | g223463: 354334, 354344, 354399 and 2 more | froglok gaz warrior 16, froglok gaz shaman 16, froglok tuk knight 16, froglok shin shaman 16, froglok ton shaman 16, froglok gaz knight 15 | 5 | 0.06 | 605 | 22, 23 | emulator data only, low |
| froglok krup guard | 22-24 | roamingPlaceholder | g223462: 354372, 354373, 354374 and 1 more | froglok gaz warrior 14, froglok gaz shaman 14, froglok tuk knight 14, a froglok repairer 10, froglok shin shaman 15, froglok ton shaman 14 and 1 more | 5 | 0.05 | 605 | 17, 16, 18, 10 | emulator data only, low |
| froglok gaz warder | 16-18 | stationaryPlaceholder | g83013: 354117, 354143, 354427 and 1 more | froglok tuk warder 95 | 5 | 0.05 | 605 | - | emulator data only, low |
| an Iksar bandit | 8-10 | stationaryPlaceholder | g448149: 354441 | an Iksar brigand 90 | 10 | 0.02 | 1200 | - | emulator data only, low |
| Woggir | 25-25 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Blackwing 1, Bleeder 1, Bloodskull 1 and 13 more | 1 | 0 | 6 | 24, 25 | partly corroborated, low |
| Crusader Savot | 50-50 | fixed | g83058: 354220 |  | 100 | 0.23 | 1200 | 1 | emulator data only, low |
| Crusader Litia | 50-50 | fixed | g83059: 354221 |  | 100 | 0.23 | 1200 | 2 | emulator data only, low |
| Farik the Vile | 25-27 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | emulator data only, low |
| Froszik the Impaler | 25-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | partly corroborated, low |
| Kaggy Krup | 55-55 | fixed (later era) | g83073: 354236 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Blackwing | 24-24 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Bleeder 1, Bloodskull 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Bleeder | 22-22 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bloodskull 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Bloodskull | 23-24 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Crackclaw | 22-22 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Crookspine | 23-24 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Dred | 23-24 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Fisherman Grik | 25-25 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Galeech | 22-24 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Gluttik | 24-25 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Gorge | 24-25 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Horkak the Dead | 22-24 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Old Hangman | 24-24 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Scalek | 24-24 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Thirgus | 22-22 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Torgis | 22-24 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Iksar pariah | 19-23 | roamingPlaceholder | g83235: 354024, 354027, 354089 and 2 more | Iksar exile 50 | 50 | 0.57 | 1200 | - | emulator data only, low |
| Iksar pariah | 19-23 | roamingPlaceholder | g222774: 354076, 354239, 354244 | Iksar exile 50 | 50 | 0.34 | 1200 | - | emulator data only, low |
| Iksar pariah | 19-23 | roamingPlaceholder | g222773: 354105 | Iksar exile 50 | 50 | 0.11 | 1200 | 29 | emulator data only, low |
| man eating plant | 18-20 | roamingPlaceholder | g222666: 354156, 354298 | giant bloodvein mosquito 50 | 50 | 0.23 | 1200 | - | emulator data only, low |
| man eating plant | 18-20 | roamingPlaceholder | g222665: 354260 | giant bloodvein mosquito 50 | 50 | 0.11 | 1200 | - | emulator data only, low |
| a froglok ton shaman | 17-19 | stationaryPlaceholder | g83171: 354223 | a froglok outlander 5, a froglok gaz knight 70 | 25 | 0.06 | 1200 | - | emulator data only, low |
| Vissix | 25-25 | linkedPool | g222675: 354383, 11449064 | Ichorspike 1, Bulsgor 1, Froglok Impaler 81, Woggir 1, Blackwing 1, Bleeder 1 and 13 more | 1 | 0 | 6 | 24, 25 | emulator data only, low |
| Iksar exile | 22-25 | roamingPlaceholder | g83235: 354024, 354027, 354089 and 2 more | Iksar pariah 50 | 50 | 0.57 | 1200 | - | emulator data only, low |
| Iksar exile | 22-25 | roamingPlaceholder | g222774: 354076, 354239, 354244 | Iksar pariah 50 | 50 | 0.34 | 1200 | - | emulator data only, low |
| Iksar exile | 22-25 | roamingPlaceholder | g222773: 354105 | Iksar pariah 50 | 50 | 0.11 | 1200 | 29 | emulator data only, low |
| Fangor | 24-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | partly corroborated, low |
| a froglok escort | 3-5 | linkedPool | g83243: 354086, 368199, 368200 and 1 more | a froglok fisher 35, escaped froglok slave 5, a froglok skipper 40 | 20 | 0.05 | 1200 | - | emulator data only, low |
| giant bloodvein mosquito | 18-22 | fixed | g83278: 354128 |  | 100 | 0.23 | 1200 | - | emulator data only, low |
| giant bloodvein mosquito | 18-22 | roamingPlaceholder | g222666: 354156, 354298 | man eating plant 50 | 50 | 0.23 | 1200 | - | emulator data only, low |
| giant bloodvein mosquito | 18-22 | roamingPlaceholder | g222665: 354260 | man eating plant 50 | 50 | 0.11 | 1200 | - | emulator data only, low |
| Zagran the Mad | 25-25 | linkedPool | g222679: 368210, 368211, 11449065 | Weeping Mantrap 1, Bloodgorge 1, Ebon Bloodrose 1, Grimewurm 1, Venomwing 1, Heartblood Fern 1 and 13 more | 1 | 0 | 6 | 26, 27, 28 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: swampofnohope/#The_Spirit_of_Sorrow.lua:27 | Herikol the Lurker (83056) | ?, ?, ? | 0 |
| takp-quests: swampofnohope/Scout_Eyru.lua:11 | The Spirit of Sorrow (83244) | 2170, -2903, 4 | 0 |
| takp-quests: swampofnohope/Scout_Eyru.lua:12 | Scout Eyru (83046) | ?, ?, ? | 0 |
| peq-quests: swampofnohope/a_dire_leech.lua:21 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: swampofnohope/player.pl:4 | unresolved (83245) | 0, 0, -14 | 302 |

## Conditions and clock

Condition 1 MysticDovan; Condition 2 CaptainNedar. MysticDovanSpawn: hour 20, sets condition 1 to 1; MysticDovanDespawn: hour 7, sets condition 1 to 0; CaptainNedarSpawn: hour 12, sets condition 2 to 1; CaptainNedarDespawn: hour 19, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 29 | random | picks any other waypoint | 146 | 177 | none | 18 |
| 3 | random | picks any other waypoint | 7 | 3094 | 2, 6 | 1 |
| 1 | circular | after the last waypoint it goes to the first | 21 | 330 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 20 | 486 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 37 | 3571 | 9, 29 | 1 |
| 17 | circular | after the last waypoint it goes to the first | 49 | 120 | none | 1 |
| 16 | circular | after the last waypoint it goes to the first | 33 | 131 | none | 1 |
| 18 | circular | after the last waypoint it goes to the first | 25 | 75 | none | 1 |
| 24 | random | picks any other waypoint | 109 | 322 | 1, 2, 3, 10, 11, 12, 13, 14 and 12 more | 1 |
| 15 | circular | after the last waypoint it goes to the first | 55 | 119 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 48 | 99 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 45 | 103 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 39 | 229 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 34 | 154 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 29 | 127 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 27 | 187 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 33 | 263 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 20 | 118 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 25 | 112 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 12 | 92 | none | 1 |
| 26 | random | picks any other waypoint | 72 | 186 | 51, 52, 53, 54, 55, 56, 57, 58 and 6 more | 1 |
| 27 | random | picks any other waypoint | 93 | 163 | 20, 21, 22, 23, 24, 25, 26, 27 and 11 more | 1 |
| 19 | circular | after the last waypoint it goes to the first | 10 | 215 | none | 1 |
| 20 | circular | after the last waypoint it goes to the first | 10 | 170 | none | 1 |
| 21 | circular | after the last waypoint it goes to the first | 9 | 199 | none | 1 |
| 22 | circular | after the last waypoint it goes to the first | 33 | 130 | none | 1 |
| 23 | circular | after the last waypoint it goes to the first | 20 | 99 | none | 1 |
| 25 | random | picks any other waypoint | 184 | 188 | 89, 115, 116, 117, 118, 119, 120, 121 and 8 more | 1 |
| 28 | random | picks any other waypoint | 99 | 211 | 5, 6, 7, 8, 9, 18, 84, 85 | 1 |

## Problems found

floorMismatch 11, duplicatePoint 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
