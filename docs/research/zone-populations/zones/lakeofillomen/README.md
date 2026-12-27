# Lake of Ill Omen (`lakeofillomen`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 343 | 409 |
| Path grids | 81 (2542 waypoints) | 237 |
| Same place within 5 units | 123 | |
| Groups with several entries | 27 of 69 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 13 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 306, questNpc 11, named 10, animal 10, merchant 6.

Respawn seconds in TAKP: 640 (100), 360 (94), 1200 (72), 850 (61), 86400 (6), 40 (5), 60 (1), 2250 (1), 6600 (1), 14400 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 334 of 343 TAKP points. The next best convention supports 70. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

29 points are in water, 119 have geometry overhead, and 343 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/lakeofillomen.html) (text 11/23/01, map 10/27/00). Listed types with no name match in either database: Goblin Agressor, Sabretooth Kitten, Sabretooth Cub, Sabretooth Kit, Sabretooth Cat, Sabretooth Grimalkin, Sabretooth Tigress, Sabretooth Tiger, Sarnak Adherant. Listed notable NPCs with no match: Chancellor Di'Zok.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Nubs Blackgranite | 85139 | 40 | -2519, -2930, 118 | - |
| Klok Sargin | 85140 | 30 | 6022, -6337, 78 | - |
| Klok Foob | 85141 | 30 | 6133, -6453, 73 | - |
| Klok Gnask | 85142 | 30 | 6392, -6349, 79 | - |
| Klok Vydl | 85143 | 30 | 6265, -6229, 79 | - |
| Astral Projection | 85153 | 50 | -806, -541, 79 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Trooper Selbat | 85001 | 50 | 6202, -6101, 39 | - |
| Trooper Larrin | 85007 | 50 | 6202, -6101, 39 | - |
| Professor Akabao | 85138 | 59 | -2539, -2995, 119 | - |
| Trooper Curlish | 85146 | 50 | 5957, -6287, 39 | - |
| Trooper Eshzik | 85147 | 50 | 6308, -6231, 39 | - |
| Trooper Kylpog | 85148 | 50 | 6079, -6417, 39 | - |
| Trooper Frogzin | 85149 | 50 | 6333, -6657, 39 | - |
| Trooper Digdul | 85150 | 50 | 6371, -6622, 39 | - |
| Trooper Hegwez | 85151 | 50 | 5940, -6594, 39 | - |
| Warlord Geot | 85152 | 51 | 5980, -6581, 74 | - |
| Trooper Vaurk | 85158 | 40 | 4566, -3086, 77 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a sarnak recruit | mob | 85032 | 21-25 | 52 |
| a goblin warrior | mob | 85071 | 17-22 | 41 |
| a goblin scout | mob | 85389 | 2-4 | 39 |
| decaying skeleton | mob | 85064 | 1-1 | 37 |
| a goblin whelp | mob | 85075 | 1-1 | 37 |
| a sabertooth kitten | mob | 85077 | 2-2 | 37 |
| skeleton | mob | 85040 | 4-6 | 34 |
| greater scalebone | mob | 85015 | 13-15 | 28 |
| greater skeleton | mob | 85044 | 11-13 | 28 |
| a goblin skirmisher | mob | 85166 | 11-13 | 28 |
| a goblin battlemaster | mob | 85163 | 14-16 | 27 |
| a Sarnak hatchling | mob | 85000 | 2-4 | 22 |
| a goblin hunter | mob | 85094 | 8-10 | 21 |
| an Iksar footpad | mob | 85117 | 5-7 | 21 |
| scalebone skeleton | mob | 85119 | 7-9 | 21 |
| an Iksar bandit | mob | 85165 | 9-9 | 21 |
| a goblin outrider | mob | 85005 | 5-7 | 18 |
| a sabertooth kit | mob | 85129 | 6-8 | 18 |
| icebone skeleton | mob | 85046 | 22-24 | 16 |
| charbone skeleton | mob | 85054 | 23-27 | 16 |
| war boned skeleton | mob | 85127 | 20-22 | 16 |
| a Sarnak adherent | mob | 85116 | 21-25 | 15 |
| a goblin watcher | mob | 85108 | 3-5 | 14 |
| a sabertooth cub | animal | 85115 | 3-5 | 14 |
| a sabertooth grimalkin | mob | 85014 | 22-24 | 12 |
| a bloodgill goblin | mob | 85053 | 35-39 | 12 |
| goblin warlord | mob | 85021 | 22-26 | 11 |
| a goblin soothsayer | mob | 85100 | 19-21 | 10 |
| an Iksar brigand | mob | 85103 | 11-13 | 9 |
| an Iksar marauder | mob | 85173 | 14-16 | 8 |
| a deepwater barracuda | animal | 85194 | 35-39 | 8 |
| a Sarnak flunkie | mob | 85025 | 14-16 | 7 |
| an explorer | mob | 85162, 85391, 85392 | 17-19 | 7 |
| a Sarnak broodling | mob | 85255 | 6-8 | 7 |
| a Sarnak youth | mob | 85008 | 10-12 | 6 |
| a Sarnak legionnaire | mob | 85087 | 21-25 | 6 |
| a Sarnak dragoon | mob | 85099 | 25-29 | 6 |
| pond sturgeon | mob | 85105 | 14-18 | 6 |
| a Sarnak revenant | mob | 85164 | 24-26 | 6 |
| a bloodgill barracuda | animal | 85068 | 40-44 | 5 |
| greater icebone | mob | 85002 | 29-33 | 4 |
| goblin spirit caller | mob | 85073 | 21-25 | 4 |
| a sabertooth tigress | mob | 85030 | 14-16 | 3 |
| an imperial escort | mob | 85121 | 40-40 | 3 |
| tainted barracuda | animal | 85212, 85217 | 37-46 | 3 |
| a Sarnak courier | mob | 85227 | 12-14 | 2 |
| a sabertooth cat | mob | 85393 | 10-12 | 2 |
| a goblin brawler | mob | 85394 | 15-15 | 2 |
| lesser icebone skeleton | mob | 85003 | 16-18 | 1 |
| a sabertooth tiger | animal | 85018 | 18-20 | 1 |
| a Sarnak gem oracle | mob | 85038 | 26-28 | 1 |
| lesser charbone skeleton | mob | 85072 | 17-19 | 1 |
| a lead explorer | mob | 85090 | 21-25 | 1 |
| a stuffed barracuda | animal | 85106 | 10-10 | 1 |
| a Sarnak conscript | mob | 85172 | 18-20 | 1 |
| a bloodgill marauder | mob | 85180 | 40-40 | 1 |
| a Sarnak revealer | mob | 85184 | 25-29 | 1 |
| an Iksar manslayer | mob | 85292 | 17-19 | 1 |
| a goblin aggressor | mob | 85347 | 17-19 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| greater icebone | 29-33 | stationaryPlaceholder | g85127: 339799, 339800, 339801 and 1 more | icebone skeleton 38, charbone skeleton 38, war boned skeleton 20 | 4 | 0.05 | 640 | - | emulator data only, low |
| lesser icebone skeleton | 16-18 | roamingPlaceholder | g85030: 368404 | a sabertooth tiger 18, a Sarnak flunkie 7, a sabertooth tigress 14, lesser charbone skeleton 8, a goblin battlemaster 10, a Sarnak conscript 10 and 3 more | 7 | 0.02 | 86400 | - | emulator data only, low |
| a sabertooth tiger | 18-20 | roamingPlaceholder | g85030: 368404 | lesser icebone skeleton 7, a Sarnak flunkie 7, a sabertooth tigress 14, lesser charbone skeleton 8, a goblin battlemaster 10, a Sarnak conscript 10 and 3 more | 18 | 0.05 | 86400 | - | emulator data only, low |
| Sarnak crypt raider | 10-10 | roamingPlaceholder | g85025: 339477, 339488, 339754 and 1 more | a Sarnak youth 20, a Sarnak flunkie 20, an Iksar brigand 20, an Iksar marauder 20 | 20 | 0.24 | 360, 1200 | - | emulator data only, low |
| a sabertooth tigress | 14-16 | roamingPlaceholder | g85166: 339714 | a Sarnak youth 10, greater scalebone 10, a Sarnak flunkie 5, greater skeleton 9, an Iksar brigand 5, a goblin skirmisher 20 and 4 more | 3 | 0.01 | 86400 | - | emulator data only, low |
| a sabertooth tigress | 14-16 | roamingPlaceholder | g85030: 368404 | lesser icebone skeleton 7, a sabertooth tiger 18, a Sarnak flunkie 7, lesser charbone skeleton 8, a goblin battlemaster 10, a Sarnak conscript 10 and 3 more | 14 | 0.04 | 86400 | - | emulator data only, low |
| a sabertooth tigress | 14-16 | roamingPlaceholder | g85292: 368411 | a Sarnak youth 10, greater scalebone 10, a Sarnak flunkie 5, greater skeleton 9, an Iksar brigand 5, a goblin skirmisher 20 and 4 more | 3 | 0.01 | 86400 | - | emulator data only, low |
| Chancellor of Di`zok | 40-40 | fixed | g85062: 339611 |  | 100 | 0.3 | 6600 | - | emulator data only, low |
| Iksar pariah | 19-21 | roamingPlaceholder | g222557: 339535, 339691 | Iksar exile 75 | 25 | 0.15 | 640 | - | emulator data only, low |
| Iksar pariah | 19-21 | roamingPlaceholder | g222558: 339686 | Iksar exile 75 | 25 | 0.08 | 640 | - | emulator data only, low |
| Iksar pariah | 19-21 | roamingPlaceholder | g85385: 339703 | Iksar exile 50 | 50 | 0.15 | 86400 | - | emulator data only, low |
| lesser charbone skeleton | 17-19 | roamingPlaceholder | g85030: 368404 | lesser icebone skeleton 7, a sabertooth tiger 18, a Sarnak flunkie 7, a sabertooth tigress 14, a goblin battlemaster 10, a Sarnak conscript 10 and 3 more | 8 | 0.02 | 86400 | - | emulator data only, low |
| a lead explorer | 21-25 | stationaryPlaceholder (later era) | g222568: 339854 | an explorer 25, an explorer 25, an explorer 25 | 25 | 0 | 360 | - | emulator data only, low |
| Advisor Sh`Orok | 30-32 | stationaryPlaceholder | g222551: 339625 | a Sarnak adherent 65 | 35 | 0.11 | 2250 | - | partly corroborated, low |
| Lord Gorelik | 40-40 | fixed | g85125: 339605 |  | 100 | 0.3 | 1200 | 15 | partly corroborated, low |
| Crusader Swype | 50-50 | fixed | g85144: 339826 |  | 100 | 0.3 | 1200 | 2 | emulator data only, low |
| Crusader Deezin | 50-50 | fixed | g85145: 339827 |  | 100 | 0.3 | 1200 | 1 | emulator data only, low |
| a Sarnak conscript | 18-20 | roamingPlaceholder | g85030: 368404 | lesser icebone skeleton 7, a sabertooth tiger 18, a Sarnak flunkie 7, a sabertooth tigress 14, lesser charbone skeleton 8, a goblin battlemaster 10 and 3 more | 10 | 0.03 | 86400 | - | emulator data only, low |
| Weaponsmith Ko`zirr | 45-45 | fixed (later era) | g85188: 339839 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Fullic D`Vinn | 50-50 | fixed (later era) | g85220: 339841 |  | 100 | 0 | 1200 | - | emulator data only, low |
| a Sarnak courier | 12-14 | roamingPlaceholder | g85166: 339714 | a Sarnak youth 10, greater scalebone 10, a Sarnak flunkie 5, a sabertooth tigress 3, greater skeleton 9, an Iksar brigand 5 and 4 more | 6 | 0.02 | 86400 | - | partly corroborated, low |
| a Sarnak courier | 12-14 | roamingPlaceholder | g85292: 368411 | a Sarnak youth 10, greater scalebone 10, a Sarnak flunkie 5, a sabertooth tigress 3, greater skeleton 9, an Iksar brigand 5 and 4 more | 6 | 0.02 | 86400 | - | partly corroborated, low |
| an Iksar manslayer | 17-19 | roamingPlaceholder | g85030: 368404 | lesser icebone skeleton 7, a sabertooth tiger 18, a Sarnak flunkie 7, a sabertooth tigress 14, lesser charbone skeleton 8, a goblin battlemaster 10 and 3 more | 6 | 0.02 | 86400 | - | emulator data only, low |
| a goblin aggressor | 17-19 | roamingPlaceholder | g85030: 368404 | lesser icebone skeleton 7, a sabertooth tiger 18, a Sarnak flunkie 7, a sabertooth tigress 14, lesser charbone skeleton 8, a goblin battlemaster 10 and 3 more | 13 | 0.04 | 86400 | - | emulator data only, low |
| Iksar exile | 22-25 | roamingPlaceholder | g222557: 339535, 339691 | Iksar pariah 25 | 75 | 0.45 | 640 | - | emulator data only, low |
| Iksar exile | 22-25 | roamingPlaceholder | g222558: 339686 | Iksar pariah 25 | 75 | 0.23 | 640 | - | emulator data only, low |
| Iksar exile | 22-25 | roamingPlaceholder | g85385: 339703 | Iksar pariah 50 | 50 | 0.15 | 86400 | - | emulator data only, low |
| a sabertooth cat | 10-12 | roamingPlaceholder | g85166: 339714 | a Sarnak youth 10, greater scalebone 10, a Sarnak flunkie 5, a sabertooth tigress 3, greater skeleton 9, an Iksar brigand 5 and 4 more | 15 | 0.05 | 86400 | - | emulator data only, low |
| a sabertooth cat | 10-12 | roamingPlaceholder | g85292: 368411 | a Sarnak youth 10, greater scalebone 10, a Sarnak flunkie 5, a sabertooth tigress 3, greater skeleton 9, an Iksar brigand 5 and 4 more | 15 | 0.05 | 86400 | - | emulator data only, low |
| a goblin brawler | 15-15 | roamingPlaceholder | g85166: 339714 | a Sarnak youth 10, greater scalebone 10, a Sarnak flunkie 5, a sabertooth tigress 3, greater skeleton 9, an Iksar brigand 5 and 4 more | 14 | 0.04 | 86400 | - | emulator data only, low |
| a goblin brawler | 15-15 | roamingPlaceholder | g85292: 368411 | a Sarnak youth 10, greater scalebone 10, a Sarnak flunkie 5, a sabertooth tigress 3, greater skeleton 9, an Iksar brigand 5 and 4 more | 14 | 0.04 | 86400 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: lakeofillomen/#tainted_barracuda.lua:2 | corrupted barracuda (85224) | ?, ?, ? | 0 |
| takp-quests: lakeofillomen/Astral_Projection.lua:14 | Vorash (85211) | ?, ?, ? | 0 |
| takp-quests: lakeofillomen/Astral_Projection.lua:16 | Deep (85223) | ?, ?, ? | 0 |
| takp-quests: lakeofillomen/Klok_Sargin.lua:18 | Bruiser Noz (85226) | ?, ?, ? | 0 |
| takp-quests: lakeofillomen/Vorash.lua:5 | Xenevorash (85208) | -542, -807, 79.12 | 0 |
| peq-quests: lakeofillomen/#tainted_barracuda.pl:11 | corrupted barracuda (85224) | ?, ?, ? | 0 |
| peq-quests: lakeofillomen/#_.pl:29 | unresolved (85240) | 4949.8014, -2423.8932, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:30 | unresolved (85240) | 4905.3961, -2404.0442, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:31 | unresolved (85240) | 4859.649, -2420.5676, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:32 | unresolved (85240) | 4838.1767, -2464.2111, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:33 | unresolved (85240) | 4853.0025, -2510.5362, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:34 | unresolved (85240) | 4895.8248, -2533.6028, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:35 | unresolved (85240) | 4942.6649, -2520.4946, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:36 | unresolved (85240) | 4967.2944, -2478.5517, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:37 | unresolved (85240) | 4955.9218, -2431.2603, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:38 | unresolved (85240) | 4914.9153, -2405.1014, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:39 | unresolved (85240) | 4867.2368, -2414.723, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:40 | unresolved (85240) | 4839.5841, -2454.7374, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:41 | unresolved (85240) | 4847.4416, -2502.7382, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:42 | unresolved (85240) | 4886.4094, -2531.847, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:43 | unresolved (85240) | 4934.6672, -2525.7643, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:44 | unresolved (85240) | 4965.1928, -2487.896, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:45 | unresolved (85240) | 4960.8931, -2439.4468, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:46 | unresolved (85240) | 4924.1758, -2407.5461, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:47 | unresolved (85240) | 4875.601, -2410.0569, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:48 | unresolved (85240) | 4842.3684, -2445.5733, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:49 | unresolved (85240) | 4843.0869, -2494.2076, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:50 | unresolved (85240) | 4877.3541, -2528.7268, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:51 | unresolved (85240) | 4925.9819, -2529.8016, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:52 | unresolved (85240) | 4961.7408, -2496.8301, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:53 | unresolved (85240) | 4964.6074, -2448.275, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:54 | unresolved (85240) | 4932.9765, -2411.325, 225 | 0 |
| peq-quests: lakeofillomen/#_.pl:55 | unresolved (85240) | 4884.5601, -2406.6705, 225 | 0 |
| peq-quests: lakeofillomen/Astral_Projection.pl:17 | Vorash (85211) | ?, ?, ? | 0 |
| peq-quests: lakeofillomen/Astral_Projection.pl:19 | Deep (85223) | ?, ?, ? | 0 |
| peq-quests: lakeofillomen/Klok_Sargin.lua:16 | Bruiser Noz (85226) | ?, ?, ? | 0 |
| peq-quests: lakeofillomen/Lingering_Axefall.pl:26 | unresolved (85225) | 2158, 70, 102 | 0 |
| peq-quests: lakeofillomen/player.lua:5 | unresolved (85234) | -547, -734, -90 | 0 |
| peq-quests: lakeofillomen/player.lua:6 | unresolved (85235) | -563, -734, -90 | 0 |
| peq-quests: lakeofillomen/player.lua:7 | unresolved (85235) | -531, -734, -90 | 0 |

## Conditions and clock

Condition 1 LoioNight; Condition 2 LoioDay. EnableNight: hour 21, sets condition 1 to 1; DisableNight: hour 7, sets condition 1 to 0; EnableDay: hour 7, sets condition 2 to 1; DisableDay: hour 21, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 52 | patrol | reverses at each end | 16 | 531 | none | 1 |
| 79 | oneWayRepop | despawns at the end and starts its respawn timer | 70 | 451 | none | 1 |
| 32 | patrol | reverses at each end | 12 | 143 | none | 1 |
| 51 | patrol | reverses at each end | 20 | 605 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 468 | 716 | none | 1 |
| 80 | patrol | reverses at each end | 46 | 253 | none | 1 |
| 4 | patrol | reverses at each end | 116 | 449 | none | 1 |
| 5 | patrol | reverses at each end | 176 | 1750 | none | 1 |
| 33 | patrol | reverses at each end | 15 | 133 | none | 1 |
| 25 | patrol | reverses at each end | 8 | 135 | none | 1 |
| 24 | patrol | reverses at each end | 12 | 156 | none | 1 |
| 22 | patrol | reverses at each end | 24 | 158 | none | 1 |
| 23 | patrol | reverses at each end | 21 | 163 | none | 1 |
| 28 | patrol | reverses at each end | 14 | 158 | none | 1 |
| 26 | patrol | reverses at each end | 26 | 124 | none | 1 |
| 27 | patrol | reverses at each end | 28 | 182 | none | 1 |
| 30 | patrol | reverses at each end | 21 | 161 | none | 1 |
| 21 | patrol | reverses at each end | 16 | 156 | none | 1 |
| 29 | patrol | reverses at each end | 11 | 123 | none | 1 |
| 20 | patrol | reverses at each end | 33 | 178 | none | 1 |
| 31 | patrol | reverses at each end | 26 | 179 | none | 1 |
| 16 | patrol | reverses at each end | 30 | 158 | none | 1 |
| 17 | patrol | reverses at each end | 26 | 162 | none | 1 |
| 19 | patrol | reverses at each end | 31 | 200 | none | 1 |
| 14 | patrol | reverses at each end | 7 | 200 | none | 1 |
| 13 | random | picks any other waypoint | 8 | 111 | none | 1 |
| 9 | patrol | reverses at each end | 83 | 121 | none | 1 |
| 12 | patrol | reverses at each end | 22 | 183 | none | 1 |
| 10 | patrol | reverses at each end | 49 | 183 | none | 1 |
| 8 | patrol | reverses at each end | 60 | 181 | none | 1 |
| 11 | patrol | reverses at each end | 16 | 112 | none | 1 |
| 15 | patrol | reverses at each end | 49 | 265 | none | 1 |
| 7 | patrol | reverses at each end | 12 | 496 | none | 1 |
| 6 | patrol | reverses at each end | 14 | 509 | none | 1 |
| 74 | patrol | reverses at each end | 11 | 260 | none | 1 |
| 73 | random | picks any other waypoint | 5 | 75 | none | 1 |
| 72 | random | picks any other waypoint | 22 | 261 | none | 7 |
| 76 | patrol | reverses at each end | 19 | 253 | none | 1 |
| 77 | patrol | reverses at each end | 25 | 236 | none | 1 |
| 75 | patrol | reverses at each end | 10 | 216 | none | 1 |
| 56 | patrol | reverses at each end | 9 | 126 | none | 1 |
| 54 | patrol | reverses at each end | 13 | 141 | none | 1 |
| 55 | patrol | reverses at each end | 11 | 119 | none | 1 |
| 78 | oneWayRepop | despawns at the end and starts its respawn timer | 98 | 668 | none | 1 |
| 57 | patrol | reverses at each end | 28 | 296 | none | 1 |
| 59 | patrol | reverses at each end | 9 | 325 | none | 1 |
| 70 | patrol | reverses at each end | 12 | 381 | none | 1 |
| 50 | patrol | reverses at each end | 23 | 649 | none | 1 |
| 34 | patrol | reverses at each end | 34 | 289 | none | 1 |
| 35 | patrol | reverses at each end | 18 | 204 | none | 1 |
| 69 | patrol | reverses at each end | 19 | 502 | none | 1 |
| 68 | patrol | reverses at each end | 11 | 280 | none | 1 |
| 66 | patrol | reverses at each end | 7 | 382 | none | 1 |
| 67 | patrol | reverses at each end | 10 | 557 | none | 1 |
| 62 | random | picks any other waypoint | 5 | 196 | none | 1 |
| 61 | patrol | reverses at each end | 10 | 147 | none | 1 |
| 60 | patrol | reverses at each end | 8 | 129 | none | 1 |
| 63 | patrol | reverses at each end | 9 | 129 | none | 1 |
| 65 | random | picks any other waypoint | 4 | 149 | none | 1 |
| 48 | patrol | reverses at each end | 22 | 228 | none | 1 |
| 49 | patrol | reverses at each end | 16 | 269 | none | 1 |
| 38 | patrol | reverses at each end | 11 | 150 | none | 1 |
| 37 | patrol | reverses at each end | 13 | 142 | none | 1 |
| 46 | random | picks any other waypoint | 8 | 178 | none | 2 |
| 47 | patrol | reverses at each end | 7 | 334 | none | 1 |
| 36 | patrol | reverses at each end | 21 | 242 | none | 1 |
| 45 | patrol | reverses at each end | 15 | 134 | none | 1 |
| 42 | patrol | reverses at each end | 15 | 148 | none | 1 |
| 43 | patrol | reverses at each end | 11 | 174 | none | 1 |
| 41 | patrol | reverses at each end | 23 | 186 | none | 1 |
| 44 | patrol | reverses at each end | 11 | 271 | none | 1 |
| 39 | patrol | reverses at each end | 23 | 119 | none | 1 |
| 40 | patrol | reverses at each end | 18 | 144 | none | 1 |
| 53 | patrol | reverses at each end | 27 | 311 | none | 1 |
| 18 | patrol | reverses at each end | 26 | 262 | none | 1 |
| 71 | patrol | reverses at each end | 9 | 546 | none | 1 |
| 58 | patrol | reverses at each end | 9 | 281 | none | 1 |
| 64 | patrol | reverses at each end | 8 | 114 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 26 | 368 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 29 | 534 | none | 1 |
| 81 | random | picks any other waypoint | 178 | 62 | 1, 124, 125, 126, 127, 128, 129, 130 and 32 more | 6 |

## Problems found

floorMismatch 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
