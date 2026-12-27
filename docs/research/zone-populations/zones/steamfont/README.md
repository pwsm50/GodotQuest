# Steamfont Mountains (`steamfont`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 309 | 308 |
| Path grids | 24 (1038 waypoints) | 176 |
| Same place within 5 units | 86 | |
| Groups with several entries | 26 of 76 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 27 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 187, animal 70, named 21, merchant 12, questNpc 11, guard 7, invisibleTrigger 1.

Respawn seconds in TAKP: 270 (242), 341 (49), 1440 (5), 570 (4), 360 (3), 300 (1), 600 (1), 900 (1), 1150 (1), 1320 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 308 of 309 TAKP points. The next best convention supports 107. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 39 have geometry overhead, and 309 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/steamfont) (original date not shown, page edited by its current maintainer Aug 26th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Snakes, Clockwork Spiders, Giant Clockwork Spiders, Minotaur Hero. Listed notable NPCs with no match: several by the Windmills, Minotaur Hero.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Steamfont_Mountains) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 270 s. Notables with no match: Minotaur Hero, Renux Herkanor.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Crisyn | 56093 | 45 | -1749, 1655, -108 | - |
| Torodrane Frompwaddle | 56111 | 30 | -1601, -1840, -109 | - |
| Finkel Rardobaen | 56112 | 30 | -1514, -1843, -109 | - |
| Fodin Frugrin | 56117 | 25 | -1787, 666, -108 | - |
| Godbin Strumharp | 56119 | 30 | 43, -617, -107 | - |
| Bom Knotwood | 56120 | 30 | 175, -874, -109 | - |
| Oren Furdenbline | 56121 | 30 | -1622, 429, -109 | - |
| Glen Garginburr | 56122 | 30 | -1785, 337, -109 | - |
| Freed Fimplefur | 56123 | 30 | -1695, 829, -109 | - |
| a clockwork fletcher | 56127 | 35 | 79, -660, -107 | - |
| Ennixy Frennor | 56131 | 50 | 1371, -835, -110 | - |
| a clockwork bowyer | 56275 | 35 | 100, -659, -107 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Minotaur Guard | 56015 | 37-38 | 1737, -2168, -97; 1716, -2164, -97 | - |
| Watchman Mylz | 56107 | 35 | -158, -512, -99 | 3 |
| Watchman Prenn | 56124 | 50 | -1860, 545, -110 | - |
| Watchman Dreeb | 56125 | 50 | -1377, 556, -110 | - |
| Watchman Prynn | 56126 | 50 | -1860, 570, -110 | - |
| Watchman Halv | 56155 | 35 | -825, 528, -122 | - |
| Minotaur Guard | 56313 | 23-27 | 1737, -2168, -97; 1716, -2164, -97 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Yendar Starpyre | 56012 | 65 | -498, -262, -114 | 1 |
| Zondo Hyzill | 56106 | 25 | -1782, 693, -110 | - |
| Jogl Doobraugh | 56109 | 32 | -150, -504, -106 | 4 |
| Frugo Prigdish | 56113 | 30 | 107, -874, -109 | - |
| Brona Frugrin | 56114 | 35 | 1869, -196, -110 | - |
| Phiz Frugrin | 56115 | 25 | -1568, -1820, -109 | - |
| Tindo Frugrin | 56116 | 30 | 1871, -278, -109 | - |
| Forpar Fizfla | 56130 | 51 | 133, -605, -107 | - |
| Nilit Druzlit | 56132 | 35 | 1891, -308, -111 | - |
| Byrola Bendil | 56133 | 3 | -136, -468, -109 | - |
| Genda Minyte | 56134 | 2-3 | -1529, -1832, -110 | - |
| Feddi Dooger | 56330 | 11 | -8, -1987, -32 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a gnome skeleton | mob | 56056, 56328 | 1-10 | 97 |
| a spiderling | animal | 56074 | 1-3 | 64 |
| a kobold scout | mob | 56046 | 3-5 | 57 |
| a runaway clockwork | mob | 56081, 56326 | 1-5 | 49 |
| a giant rat | animal | 56057 | 7-9 | 48 |
| a krag chick | mob | 56311 | 3-5 | 48 |
| a decaying gnome skeleton | mob | 56029 | 1-1 | 47 |
| a large yellow recluse | mob | 56000 | 5-7 | 44 |
| a kobold shaman | mob | 56192 | 4-6 | 44 |
| a young ebon drake | mob | 56329 | 6-8 | 44 |
| a brittle skeleton | mob | 56073 | 7-9 | 43 |
| a large plague rat | animal | 56063 | 8-10 | 42 |
| a lesser ebon drake | mob | 56008 | 8-10 | 37 |
| an infected rat | animal | 56028 | 2-2 | 37 |
| an ebon drakeling | mob | 56320 | 3-5 | 35 |
| a large rat | animal | 56007 | 1-1 | 33 |
| a kobold runt | mob | 56013 | 1-1 | 33 |
| rogue clockwork | mob | 56037, 56324 | 3-8 | 33 |
| a kobold | mob | 56011 | 3-5 | 32 |
| a grikbar kobold | mob | 56019 | 3-5 | 32 |
| a grikbar shaman | mob | 56031 | 4-4 | 32 |
| a krag warrior | mob | 56061 | 8-10 | 29 |
| runaway clockwork | mob | 56071 | 1-1 | 29 |
| a female rat | animal | 56082 | 5-7 | 28 |
| rogue cleaner | mob | 56104 | 2-4 | 24 |
| a puma | animal | 56010 | 7-9 | 20 |
| a skeleton | mob | 56048 | 8-10 | 19 |
| minotaur slaver | mob | 56317 | 9-11 | 15 |
| a giant yellow recluse | mob | 56001 | 8-10 | 14 |
| a kobold missionary | mob | 56002 | 25-26 | 14 |
| a giant diseased rat | animal | 56016 | 8-10 | 14 |
| a steam elemental | mob | 56033 | 8-10 | 14 |
| a harpy | mob | 56068 | 9-11 | 14 |
| a mountain brownie | mob | 56080 | 9-11 | 14 |
| an earth elemental | mob | 56296 | 8-10 | 14 |
| a krag elder | mob | 56310 | 11-13 | 14 |
| a decaying skeleton | mob | 56060 | 8-10 | 13 |
| a minotaur slaver | mob | 56024 | 9-11 | 11 |
| a small coyote | mob | 56039 | 3-5 | 11 |
| a small mountain lion | animal | 56084 | 3-5 | 11 |
| a rebel clockwork | mob | 56004, 56322 | 8-9 | 9 |
| a gnome slave | mob | 56102 | 2-4 | 5 |

## Do not render

cargo trigger (56327, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Meldrath The Malignant | 24-35 | fixed | g56006: 353244 |  | 100 | 0.35 | 1320 | - | emulator data only, low |
| Cargo Clockwork | 30-30 | fixed | g56105: 353473 |  | 100 | 0.35 | 270 | - | emulator data only, low |
| Yendar Starpyre | 65-65 | fixed (later era) | g56012: 353452 |  | 100 | 0 | 21600 | 1 | emulator data only, low |
| Minotaur Guard | 23-38 | stationaryPlaceholder | g56313: 353245, 353500 | Minotaur Sentry 1 | 99 | 0.7 | 341 | - | emulator data only, low |
| Nilit`s contraption | 21-21 | roamingPlaceholder | g222136: 353449 | a kobold scout 85 | 15 | 0.05 | 270 | 2 | emulator data only, low |
| Legyn Sarawyn | 7-9 | fixed | g56079: 353486 |  | 100 | 0.35 | 270 | - | emulator data only, low |
| Halorniop | 8-8 | fixed (later era) | g56087: 353424 |  | 100 | 0 | 270 | - | emulator data only, low |
| Fearonoliop | 11-11 | fixed (later era) | g56088: 353466 |  | 100 | 0 | 270 | - | emulator data only, low |
| Diloperia | 9-9 | fixed (later era) | g56089: 353380 |  | 100 | 0 | 270 | - | emulator data only, low |
| Dirolensab | 10-10 | fixed (later era) | g56090: 353467 |  | 100 | 0 | 270 | - | emulator data only, low |
| Faeeron | 9-9 | fixed (later era) | g56091: 353455 |  | 100 | 0 | 270 | - | emulator data only, low |
| Galorin | 7-7 | fixed (later era) | g56092: 353458 |  | 100 | 0 | 270 | - | emulator data only, low |
| Winex Kloktik | 12-12 | fixed (later era) | g56095: 353326 |  | 100 | 0 | 270 | - | emulator data only, low |
| Vyntok Bonkle | 11-11 | fixed (later era) | g56096: 353343 |  | 100 | 0 | 270 | - | emulator data only, low |
| Jibble Blexnik | 10-10 | fixed (later era) | g56097: 353320 |  | 100 | 0 | 270 | - | emulator data only, low |
| Donlix Bonkle | 10-10 | fixed (later era) | g56098: 353321 |  | 100 | 0 | 270 | - | emulator data only, low |
| Yulcabis | 13-13 | fixed (later era) | g56099: 353346 |  | 100 | 0 | 270 | - | emulator data only, low |
| Watchman Mylz | 35-35 | fixed | g56107: 353440 |  | 100 | 0.35 | 1440 | 3 | emulator data only, low |
| Charlotte | 35-35 | fixed | g56108: 353330 |  | 100 | 0.35 | 270 | - | emulator data only, low |
| Dimlore Stormhammer | 7-9 | fixed | g56110: 353490 |  | 100 | 0.35 | 270 | - | emulator data only, low |
| Tindo Frugrin | 30-30 | fixed | g56116: 353506 |  | 100 | 0.35 | 1150 | - | emulator data only, low |
| Frebin Tinderhue | 25-25 | fixed | g56118: 353504 |  | 100 | 0.35 | 270 | - | emulator data only, low |
| Watchman Prenn | 50-50 | fixed | g56124: 353525 |  | 100 | 0.35 | 1440 | - | emulator data only, low |
| Watchman Dreeb | 50-50 | fixed | g56125: 353494 |  | 100 | 0.35 | 1440 | - | emulator data only, low |
| Watchman Prynn | 50-50 | fixed | g56126: 353503 |  | 100 | 0.35 | 1440 | - | emulator data only, low |
| Gorehorn | 14-14 | fixed (later era) | g56139: 353480 |  | 100 | 0 | 270 | - | emulator data only, low |
| Minotaur Sentry | 28-30 | roamingPlaceholder | g222623: 353236, 353266, 353512 and 1 more | a minotaur slaver 35, Minotaur Lord 9, minotaur slaver 55 | 1 | 0.01 | 341 | 16, 12, 13, 10 | emulator data only, low |
| Minotaur Sentry | 28-30 | stationaryPlaceholder | g56313: 353245, 353500 | Minotaur Guard 99, Minotaur Guard 99 | 1 | 0.01 | 341 | - | emulator data only, low |
| Watchman Halv | 35-35 | fixed | g56155: 353533 |  | 100 | 0.35 | 1440 | - | emulator data only, low |
| Bugglegupp | 9-14 | roamingPlaceholder | g222488: 368093 | a decaying gnome skeleton 30, a runaway clockwork 20, a kobold shaman 35 | 15 | 0.05 | 360 | 8 | emulator data only, low |
| Berinsan | 8-8 | fixed (later era) | g56159: 353414 |  | 100 | 0 | 270 | - | emulator data only, low |
| Minotaur Lord | 29-30 | roamingPlaceholder | g222623: 353236, 353266, 353512 and 1 more | a minotaur slaver 35, Minotaur Sentry 1, minotaur slaver 55 | 9 | 0.13 | 341 | 16, 12, 13, 10 | emulator data only, low |
| Feddi Dooger | 11-11 | stationaryPlaceholder | g225868: 369639 | a kobold scout 75 | 25 | 0.09 | 600 | - | emulator data only, low |
| Lodrand Dindlenod | 7-9 | fixed | g225905: 369654 |  | 100 | 0.35 | 360 | - | emulator data only, low |
| Thetherthag Wakintrob | 7-9 | fixed | g225904: 369653 |  | 100 | 0.35 | 360 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: steamfont/#Cargo_Clockwork.lua:2 | Driver Bryggin (56005) | ?, ?, ? | 0 |
| takp-quests: steamfont/a_female_rat.lua:8 | a diseased female rat (56003) | ?, ?, ? | 0 |
| takp-quests: steamfont/a_minotaur_slaver.lua:6 | Minotaur Hero (56152) | -1294, 1360, -103 | 28 |
| takp-quests: steamfont/Cargo_Clockwork.lua:30 | Hector the highway bandit (56178) | 30, -700, -109 | 0 |
| takp-quests: steamfont/Cargo_Clockwork.lua:31 | Renaldo the highway bandit (56179) | 95, -732, -108 | 0 |
| takp-quests: steamfont/Cargo_Clockwork.lua:32 | Jerald the highway bandit (56180) | 53, -615, -107 | 0 |
| takp-quests: steamfont/diseased_female_rat.lua:4 | a young plague rat (56086) | ?, ?, ? | 0 |
| takp-quests: steamfont/diseased_female_rat.lua:5 | a young plague rat (56086) | ?, ?, ? | 0 |
| takp-quests: steamfont/diseased_female_rat.lua:6 | a young plague rat (56086) | ?, ?, ? | 0 |
| takp-quests: steamfont/diseased_female_rat.lua:7 | a young plague rat (56086) | ?, ?, ? | 0 |
| takp-quests: steamfont/diseased_female_rat.lua:8 | a young plague rat (56086) | ?, ?, ? | 0 |
| takp-quests: steamfont/Ennixy_Frennor.lua:23 | Crusader Swiftmoon (56150) | -836, 1385, -110 | 0 |
| takp-quests: steamfont/minotaur_slaver.lua:6 | Minotaur Hero (56152) | -1294, 1360, -103 | 28 |
| takp-quests: steamfont/Yendar_Starpyre.lua:26 | Renux Herkanor (56172) | ?, ?, ? | 0 |
| peq-quests: steamfont/#Findleznax_Grimblewimbus.lua:12 | unresolved (448203) | ?, ?, ? | 0 |
| peq-quests: steamfont/#Meldraths_Paige.pl:15 | unresolved (56173) | 700, -1224.3, -107.9 | 0 |
| peq-quests: steamfont/#Meldraths_Paige.pl:16 | unresolved (56173) | 650, -1224.3, -108.9 | 0 |
| peq-quests: steamfont/#Meldraths_Paige.pl:17 | unresolved (56173) | 600, -1224.3, -108.9 | 0 |
| peq-quests: steamfont/#Meldraths_Paige.pl:18 | unresolved (56173) | 550, -1224.3, -107.9 | 0 |
| peq-quests: steamfont/#Meldraths_Paige.pl:19 | unresolved (56173) | 500, -1224.3, -107.9 | 0 |
| peq-quests: steamfont/#Meldraths_Paige.pl:20 | unresolved (56173) | 450, -1224.3, -107.9 | 0 |
| peq-quests: steamfont/#Meldraths_Paige.pl:28 | unresolved (56174) | 700, -1224.3, -107.9 | 0 |
| peq-quests: steamfont/#Meldraths_Paige.pl:29 | unresolved (56174) | 600, -1224.3, -108.9 | 0 |
| peq-quests: steamfont/#Meldraths_Paige.pl:30 | unresolved (56174) | 450, -1224.3, -107.9 | 0 |
| peq-quests: steamfont/#Meldraths_Paige.pl:38 | unresolved (56175) | 600, -1224.3, -108.9 | 0 |
| peq-quests: steamfont/a_decomposing_body.lua:6 | unresolved (448200) | ?, ?, ? | 0 |
| peq-quests: steamfont/a_female_rat.pl:13 | diseased female rat (56148) | ?, ?, ? | 0 |
| peq-quests: steamfont/a_minotaur_slaver.pl:10 | Minotaur Hero (56152) | -1294, 1360, -103 | 177 |
| peq-quests: steamfont/Cargo_Clockwork.pl:39 | unresolved (computed) | 30, -700, -109 | 0 |
| peq-quests: steamfont/Cargo_Clockwork.pl:44 | unresolved (computed) | 95, -732, -108 | 0 |
| peq-quests: steamfont/Cargo_Clockwork.pl:49 | unresolved (computed) | 53, -615, -107 | 0 |
| peq-quests: steamfont/diseased_female_rat.pl:4 | a young plague rat (56086) | ?, ?, ? | 0 |
| peq-quests: steamfont/diseased_female_rat.pl:5 | a young plague rat (56086) | ?, ?, ? | 0 |
| peq-quests: steamfont/diseased_female_rat.pl:6 | a young plague rat (56086) | ?, ?, ? | 0 |
| peq-quests: steamfont/diseased_female_rat.pl:7 | a young plague rat (56086) | ?, ?, ? | 0 |
| peq-quests: steamfont/diseased_female_rat.pl:8 | a young plague rat (56086) | ?, ?, ? | 0 |
| peq-quests: steamfont/Ennixy_Frennor.pl:11 | Crusader Swiftmoon (56150) | -836, 1385, -110 | 0 |
| peq-quests: steamfont/minotaur_slaver.pl:10 | Minotaur Hero (56152) | -1294, 1360, -103 | 177 |
| peq-quests: steamfont/minotaur_slaver.pl:13 | Minotaur Lord (56161) | -2179, 1319, -101.2 | 0 |
| peq-quests: steamfont/player.lua:5 | unresolved (283157) | ?, ?, ? | 0 |
| peq-quests: steamfont/Yendar_Starpyre.pl:41 | Renux Herkanor (56172) | ?, ?, ? | 0 |

## Conditions and clock

Condition 1 Cargo. EnableCargo: hour 7, sets condition 1 to 1; DisbleCargo: hour 21, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 21 | random | picks any other waypoint | 157 | 1692 | 39 | 26 |
| 20 | random | picks any other waypoint | 49 | 245 | 10, 23 | 16 |
| 22 | random | picks any other waypoint | 74 | 844 | 45, 55, 73 | 14 |
| 16 | patrol | reverses at each end | 15 | 118 | none | 1 |
| 19 | random | picks any other waypoint | 108 | 1349 | none | 25 |
| 24 | random | picks any other waypoint | 98 | 1225 | none | 47 |
| 14 | patrol | reverses at each end | 23 | 107 | none | 1 |
| 26 | random | picks any other waypoint | 77 | 1455 | none | 9 |
| 17 | random | picks any other waypoint | 46 | 904 | none | 14 |
| 27 | random | picks any other waypoint | 46 | 206 | 23 | 4 |
| 12 | random | picks any other waypoint | 5 | 76 | none | 1 |
| 25 | random | picks any other waypoint | 68 | 934 | none | 27 |
| 18 | random | picks any other waypoint | 65 | 132 | 6 | 10 |
| 15 | patrol | reverses at each end | 6 | 102 | none | 1 |
| 11 | patrol | reverses at each end | 9 | 97 | none | 1 |
| 9 | patrol | reverses at each end | 9 | 160 | none | 1 |
| 23 | random | picks any other waypoint | 44 | 681 | none | 6 |
| 3 | circular | after the last waypoint it goes to the first | 16 | 471 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 38 | 1192 | 31, 32, 33 | 1 |
| 1 | patrol | reverses at each end | 6 | 1987 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 19 | 203 | none | 1 |
| 13 | patrol | reverses at each end | 15 | 121 | none | 1 |
| 10 | patrol | reverses at each end | 31 | 120 | none | 1 |
| 8 | patrol | reverses at each end | 14 | 935 | none | 1 |

## Problems found

weightSum 7, floorMismatch 2, duplicatePoint 2. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
