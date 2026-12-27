# Warsliks Woods (`warslikswood`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 457 | 380 |
| Path grids | 18 (470 waypoints) | 77 |
| Same place within 5 units | 140 | |
| Groups with several entries | 35 of 67 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 1 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 411, animal 20, questNpc 11, named 9, merchant 5, guard 1.

Respawn seconds in TAKP: 360 (188), 1200 (160), 700 (60), 690 (48), 86400 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 418 of 457 TAKP points. The next best convention supports 48. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

6 points are in water, 52 have geometry overhead, and 457 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/warslikswoods.html) (text 05/26/01, map 05/26/01). Listed types with no name match in either database: Goblin Aggressor. Listed notable NPCs with no match: Elerabeth, Ssolet Draas, Goblin Trainer, Iksar Lord.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Klok Gragin | 79093 | 30 | -1650, -706, 307 | - |
| Klok Kogrin | 79094 | 30 | -1709, -894, 307 | - |
| Klok Rogalin | 79095 | 30 | -1881, -599, 305 | - |
| Klok Ryre | 79096 | 30 | -2414, -640, 305 | - |
| Klok Nogolin | 79097 | 30 | -2418, -564, 305 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Captain Gideen | 79083 | 50 | -2205, -582, 301 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Warlord Vyzer | 79078 | 51 | -1862, -884, 306 | - |
| Trooper Agash | 79084 | 50 | -2393, -613, 267 | - |
| Trooper Lunmiz | 79085 | 50 | -2003, -980, 267 | - |
| Trooper Olon | 79086 | 50 | -1605, -728, 307 | - |
| Trooper Gepwyz | 79087 | 50 | -1681, -836, 307 | - |
| Trooper Syldon | 79088 | 50 | -2358, -997, 267 | - |
| Trooper Melzok | 79089 | 50 | -1484, -1144, 279 | - |
| Trooper Roklon | 79090 | 50 | -1708, -580, 276 | - |
| Trooper Walrun | 79091 | 50 | -2539, -405, 267 | - |
| Trooper Kroniz | 79092 | 50 | -2270, -903, 267 | - |
| Ssolet Dnaas | 79098 | 50 | 4014, 402, -209 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a goblin battlemaster | mob | 79013 | 14-16 | 96 |
| decaying skeleton | mob | 79001 | 1-1 | 91 |
| a scaled wolf cub | animal | 79005 | 2-4 | 91 |
| a scaled wolf pup | animal | 79006 | 1-1 | 91 |
| a goblin whelp | mob | 79029 | 1-1 | 91 |
| a goblin witchdoctor | mob | 79011 | 13-15 | 81 |
| a goblin watcher | mob | 79060 | 3-5 | 78 |
| a goblin soothsayer | mob | 79051 | 19-21 | 68 |
| a goblin agressor | mob | 79019 | 17-19 | 66 |
| a goblin bloodtracer | mob | 79031 | 16-18 | 60 |
| a goblin scout | mob | 79035 | 2-4 | 54 |
| a goblin hunter | mob | 79038 | 8-10 | 45 |
| a goblin thief | mob | 79004 | 2-4 | 38 |
| a goblin skirmisher | mob | 79077 | 11-13 | 37 |
| a forest giant sapling | mob | 79119 | 15-19 | 37 |
| a goblin warrior | mob | 79014 | 20-22 | 36 |
| a goblin bonecaster | mob | 79067 | 10-12 | 36 |
| a goblin brawler | mob | 79003 | 14-16 | 28 |
| a forest giant greenwood | mob | 79002 | 19-23 | 27 |
| a scaled wolf tracker | animal | 79010 | 17-19 | 27 |
| an Iksar manslayer | mob | 79079 | 17-19 | 27 |
| a forest giant evergreen | mob | 79454 | 23-27 | 26 |
| an Iksar footpad | mob | 79062 | 5-7 | 24 |
| a goblin outrider | mob | 79459 | 5-7 | 24 |
| an Iksar bandit | mob | 79064 | 8-10 | 21 |
| a scaled wolf hunter | animal | 79008 | 9-11 | 20 |
| a skulking brute | mob | 79032 | 21-25 | 20 |
| skeleton | mob | 79021 | 4-6 | 15 |
| a scaled wolf elder | animal | 79012 | 21-23 | 13 |
| goblin spirit caller | mob | 79046 | 21-25 | 13 |
| goblin warlord | mob | 79283 | 22-26 | 13 |
| a scaled wolf stalker | animal | 79009 | 13-15 | 11 |
| a skulking brutling | mob | 79323 | 12-14 | 11 |
| a scaled wolf | animal | 79007 | 5-7 | 9 |
| a skulking runtling | mob | 79073 | 7-9 | 9 |
| a pygmy skulking brute | mob | 79101 | 17-19 | 9 |
| an Iksar brigand | mob | 79110 | 11-13 | 9 |
| an Iksar marauder | mob | 79068 | 14-16 | 8 |
| a goblin hextracer | mob | 79070 | 7-9 | 8 |
| a rogue shaman | mob | 79000 | 8-9 | 3 |
| a goblin pit fighter | mob | 79016 | 14-15 | 3 |
| a shady goblin | mob | 79056 | 40-40 | 1 |
| an Iksar knight | mob | 79112 | 21-21 | 1 |
| a forest giant | mob | 79113 | 20-20 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a rogue shaman | 8-9 | stationaryPlaceholder | g223453: 358311, 358355, 358356 | an Iksar bandit 45, an Iksar brigand 45 | 10 | 0.07 | 360 | - | emulator data only, low |
| a goblin pit fighter | 14-15 | stationaryPlaceholder | g222640: 358312, 358313, 358324 | a goblin witchdoctor 30, a goblin battlemaster 30, a goblin agressor 30 | 10 | 0.07 | 700 | - | emulator data only, low |
| Iksar pariah | 19-22 | roamingPlaceholder | g222638: 358424, 358454, 358459 and 1 more | Iksar exile 50 | 50 | 0.44 | 1200 | - | emulator data only, low |
| Iksar pariah | 19-22 | stationaryPlaceholder | g448226: 358709 | an Iksar manslayer 75 | 25 | 0.05 | 690 | - | emulator data only, low |
| Iksar pariah | 19-22 | stationaryPlaceholder | g79418: 358718, 358719, 358720 | Iksar Bandit Lord 20, Iksar exile 40 | 40 | 0.26 | 1200 | - | emulator data only, low |
| Warlord Vyzer | 51-51 | fixed | g79078: 358529 |  | 100 | 0.22 | 1200 | - | emulator data only, low |
| Crusader Myxl | 50-50 | fixed | g79081: 358560 |  | 100 | 0.22 | 1200 | 1 | emulator data only, low |
| Crusader Eaxl | 50-50 | fixed | g79082: 358561 |  | 100 | 0.22 | 1200 | 2 | emulator data only, low |
| Captain Gideen | 50-50 | fixed | g79083: 358562 |  | 100 | 0.22 | 1200 | - | emulator data only, low |
| Trooper Agash | 50-50 | fixed | g79084: 358563 |  | 100 | 0.22 | 1200 | - | emulator data only, low |
| Trooper Lunmiz | 50-50 | fixed | g79085: 358564 |  | 100 | 0.22 | 1200 | - | emulator data only, low |
| Trooper Olon | 50-50 | fixed | g79086: 358565 |  | 100 | 0.22 | 1200 | - | emulator data only, low |
| Trooper Gepwyz | 50-50 | fixed | g79087: 358566 |  | 100 | 0.22 | 1200 | - | emulator data only, low |
| Trooper Syldon | 50-50 | fixed | g79088: 358567 |  | 100 | 0.22 | 1200 | - | emulator data only, low |
| Trooper Melzok | 50-50 | fixed | g79089: 358568 |  | 100 | 0.22 | 1200 | - | emulator data only, low |
| Trooper Roklon | 50-50 | fixed | g79090: 358569 |  | 100 | 0.22 | 1200 | - | emulator data only, low |
| Trooper Walrun | 50-50 | fixed | g79091: 358570 |  | 100 | 0.22 | 1200 | - | emulator data only, low |
| Trooper Kroniz | 50-50 | fixed | g79092: 358571 |  | 100 | 0.22 | 1200 | - | emulator data only, low |
| Ssolet Dnaas | 50-50 | fixed | g79098: 358577 |  | 100 | 0.22 | 1200 | - | emulator data only, low |
| a forest giant | 20-20 | stationaryPlaceholder | g79113: 358303 | a forest giant greenwood 70 | 30 | 0.07 | 360 | - | emulator data only, low |
| Iksar Bandit Lord | 30-34 | stationaryPlaceholder | g79418: 358718, 358719, 358720 | Iksar pariah 40, Iksar exile 40 | 20 | 0.13 | 1200 | - | emulator data only, low |
| Pit Fighter Dob | 30-33 | stationaryPlaceholder | g222639: 358339 | a goblin witchdoctor 16, a goblin battlemaster 16, a goblin agressor 17, a goblin bloodtracer 17, a goblin soothsayer 17 | 17 | 0.04 | 700 | - | partly corroborated, low |
| Iksar exile | 22-25 | roamingPlaceholder | g222638: 358424, 358454, 358459 and 1 more | Iksar pariah 50 | 50 | 0.44 | 1200 | - | emulator data only, low |
| Iksar exile | 22-25 | stationaryPlaceholder | g79418: 358718, 358719, 358720 | Iksar pariah 40, Iksar Bandit Lord 20 | 40 | 0.26 | 1200 | - | emulator data only, low |
| Grachnist the Destroyer | 31-33 | roamingPlaceholder | g79458: 358318, 358319, 358320 and 34 more | a goblin witchdoctor 15, a goblin battlemaster 30, a goblin agressor 25, a goblin bloodtracer 15, a goblin soothsayer 10 | 5 | 0.41 | 700, 360 | 5, 7, 8, 6 | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| peq-quests: warslikswood/79127.pl:69 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:70 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:71 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:72 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:73 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:79 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:80 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:81 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:82 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:83 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:89 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:90 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:91 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:92 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:93 | unresolved (79129) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:99 | unresolved (79128) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:100 | unresolved (79128) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:101 | unresolved (79128) | ?, ?, ? | 0 |
| peq-quests: warslikswood/79127.pl:108 | unresolved (79126) | ?, ?, ? | 0 |
| peq-quests: warslikswood/Lurking_Hopeful.pl:39 | unresolved (79127) | 395.2, 888.8, -212 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 16 | patrol | reverses at each end | 83 | 170 | none | 1 |
| 17 | patrol | reverses at each end | 45 | 259 | none | 1 |
| 5 | patrol | reverses at each end | 46 | 323 | none | 1 |
| 7 | random | picks any other waypoint | 7 | 142 | none | 1 |
| 8 | random | picks any other waypoint | 7 | 153 | none | 1 |
| 6 | patrol | reverses at each end | 29 | 328 | none | 1 |
| 15 | patrol | reverses at each end | 31 | 137 | none | 1 |
| 18 | circular | after the last waypoint it goes to the first | 13 | 150 | 11 | 1 |
| 3 | patrol | reverses at each end | 12 | 306 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 38 | 266 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 27 | 333 | none | 1 |
| 10 | patrol | reverses at each end | 27 | 827 | none | 1 |
| 9 | patrol | reverses at each end | 33 | 747 | none | 1 |
| 11 | patrol | reverses at each end | 26 | 439 | none | 1 |
| 14 | patrol | reverses at each end | 15 | 205 | none | 1 |
| 12 | patrol | reverses at each end | 16 | 205 | none | 1 |
| 13 | random | picks any other waypoint | 7 | 81 | none | 1 |
| 4 | patrol | reverses at each end | 8 | 323 | none | 1 |

## Problems found

weightSum 17, floorMismatch 75. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
