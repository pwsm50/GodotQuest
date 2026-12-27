# Cabilis East (`cabeast`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 148 | 177 |
| Path grids | 8 (151 waypoints) | 58 |
| Same place within 5 units | 123 | |
| Groups with several entries | 1 of 114 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 7 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 51, animal 34, questNpc 26, trainer 18, named 13, mob 3, banker 2, invisibleTrigger 1.

Respawn seconds in TAKP: 1200 (112), 360 (35), 259200 ± 43200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 146 of 148 TAKP points. The next best convention supports 27. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

3 points are in water, 128 have geometry overhead, and 134 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/cabilis.html) (text 12/23/01, map 12/23/01). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Grazik Plaguebringer | 106014 | 30 | 1126, -259, -24 | - |
| Lord Vizaroth | 106016 | 50 | 1134, -96, -24 | - |
| Klok Toren | 106018 | 30 | 190, -302, 2 | - |
| Klok Gritchit | 106019 | 30 | 593, 158, 6 | - |
| Klok Sweetzie | 106020 | 30 | 551, 159, 6 | - |
| Klok Wartol | 106021 | 30 | 93, -297, 2 | - |
| Granthrow | 106032 | 30 | -507, -310, 32 | - |
| Rastok | 106033 | 30 | 348, 11, 5 | - |
| Klok Grots | 106034 | 30 | 239, -274, 2 | - |
| Klok Nalgoz | 106035 | 30 | 239, -289, 2 | - |
| Klok Stitch | 106036 | 30 | 128, -8, 2 | - |
| War Historian Kobl | 106037 | 30 | -595, -241, 4 | - |
| Smithy Vyx | 106038 | 30 | -426, -214, 4 | - |
| Weaponsmith Grugl | 106039 | 30 | -431, -32, 4 | - |
| Smithy Bashdyn | 106040 | 30 | -526, 37, 60 | - |
| Smithy Qag | 106041 | 30 | -524, -6, 60 | - |
| Smithy Ygen | 106042 | 30 | -619, -27, 4 | - |
| Smithy Phlegyl | 106043 | 30 | -638, -6, 4 | - |
| Klok Oxmod | 106044 | 30 | 638, 157, 6 | - |
| Klok Ixmid | 106045 | 30 | 659, 156, 6 | - |
| Klok Gogon | 106046 | 30 | 143, -203, 2 | - |
| Klok Foxmyr | 106047 | 30 | 123, -200, 2 | - |
| Klok Ephmir | 106048 | 30 | 129, -126, 2 | - |
| Klok Dytar | 106049 | 30 | 51, -196, 2 | - |
| Klok Vednir | 106050 | 30 | 58, -7, 2 | - |
| Klok Tempar | 106051 | 30 | 142, -18, 2 | - |
| Klok Scaznar | 106052 | 30 | 53, -132, 2 | - |
| Klok Hoga | 106053 | 30 | 253, -201, 2 | - |
| Klok Wyga | 106054 | 30 | 450, -468, 3 | - |
| Klok Poklon | 106055 | 30 | 913, -84, 19 | - |
| Klok Margar | 106056 | 30 | 708, 45, -10 | - |
| Klok Rakra | 106057 | 30 | 707, 64, -10 | - |
| Klok Unlar | 106058 | 30 | 531, 162, 6 | - |
| Klok Mugruk | 106059 | 30 | 386, -214, 6 | - |
| Vessel Spirit Companion | 106081 | 30 | 1149, -292, -24 | - |
| Squire Gristle | 106082 | 30 | 1000, -104, 46 | - |
| Squire Rygle | 106083 | 30 | 1000, -265, 46 | - |
| Vessel Kirtokk | 106086 | 30 | 1039, -215, 19 | - |
| Vessel Drekk | 106087 | 30 | 1025, -216, 19 | - |
| Vessel Migron | 106088 | 30 | 1031, -158, 19 | - |
| Vessel Mortyr | 106089 | 30 | 1050, -158, 19 | - |
| Vessel Grymm | 106090 | 30 | 1016, -160, 19 | - |
| Vessel Grott | 106091 | 30 | 1050, -215, 19 | - |
| Vessel Kabda | 106092 | 30 | 1011, -219, 19 | - |
| the Court Chronicler | 106093 | 30 | 351, 48, 5 | - |
| Klok Sass | 106095 | 30 | 667, -37, 2 | - |
| Brewer Prixal | 106096 | 30 | 678, -25, 2 | - |
| Gaxl the scribe | 106105 | 30 | 1029, -107, -10 | - |
| Smithy Zern | 106110 | 30 | -511, 8, 60 | - |
| Smithy Xzatik | 106111 | 30 | -540, 21, 60 | - |
| Smithy Krikt | 106112 | 30 | -436, -201, 4 | - |
| Slithreina | 106116 | 45 | 1024, -187, 46 | - |
| Zreezas | 106119 | 45 | 1026, -188, 60 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Drill Master Kyg | 106077 | 61 | -424, -316, 32 | - |
| Drill Master Vygan | 106078 | 61 | -454, 30, 60 | - |
| Drill Master Dal | 106079 | 61 | -247, -123, 32 | - |
| War Baron Eator | 106080 | 61 | -657, -124, 21 | - |
| Prime Patriarch Vuzx | 106084 | 61 | 1059, -204, 46 | - |
| Master Niska | 106097 | 61 | 458, 37, 5 | - |
| Master Raska | 106098 | 61 | 387, 122, 8 | - |
| Master Bain | 106099 | 61 | 285, -50, 5 | - |
| Grand Master Glox | 106100 | 61 | 420, -29, 7 | - |
| Hierophant Dexl | 106101 | 61 | 1081, -46, -23 | - |
| Hierophant Zand | 106102 | 61 | 1055, -199, 21 | - |
| Hierophant Oxyn | 106103 | 61 | 1054, -176, 21 | - |
| Prime Hierophant Vek | 106104 | 61 | 1044, -188, 22 | - |
| Lord Qyzar | 106106 | 61 | 1005, -150, 46 | - |
| Lord Korzin | 106107 | 61 | 1062, -172, 46 | - |
| Lord Gikzic | 106108 | 61 | 1044, -173, 74 | - |
| Arch Duke Xog | 106109 | 61 | 1014, -188, 74 | - |
| Hierophant Granix | 106114 | 61 | 783, -194, 18 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Grype | 106004 | 30 | 876, -74, 18 | - |
| Sirtha Scarscale | 106010 | 50 | 999, -273, -24 | - |
| Sarth Scarscale | 106011 | 50 | 1013, -256, -24 | - |
| Shezlie Furscale | 106012 | 50 | 834, -366, 19 | - |
| Zazlan Furscale | 106013 | 50 | 826, -331, 18 | - |
| Himart Kichith | 106017 | 50 | 1039, -435, -24 | - |
| Half Elf Maiden | 106023 | 25 | 418, -239, 17 | - |
| Crusader Zixo | 106024 | 50 | -436, -34, 4 | 46 |
| Haggle Baron Klok | 106060 | 30 | 385, -354, 18 | - |
| Librarian Zimor | 106061 | 61 | 1037, -205, 74 | - |
| Trooper Fryp | 106062 | 50 | -226, -87, 4 | - |
| Trooper Nagraz | 106063 | 50 | -648, -114, 18 | - |
| The Toilmaster | 106066 | 40 | 889, -71, 5 | 53 |
| Trooper Azalin | 106067 | 50 | 677, 37, -6 | - |
| Trooper Begzei | 106068 | 50 | 1211, -427, 4 | - |
| Trooper Shestar | 106069 | 50 | 1213, -398, 4 | - |
| Trooper Feglesh | 106070 | 50 | 22, -288, 4 | - |
| Trooper Rofylin | 106071 | 50 | -10, -287, 4 | - |
| Trooper Nishnish | 106072 | 50 | -102, -479, 2 | - |
| Trooper Ishlin | 106073 | 50 | -73, -452, 2 | - |
| Trooper Keplar | 106074 | 50 | -82, -444, 2 | - |
| Trooper Byzin | 106075 | 50 | 1143, -469, 4 | - |
| Trooper Googin | 106076 | 50 | 1169, -471, 4 | - |
| Soulbinder Shakar | 106117 | 1 | 720, -26, 4 | - |
| Master Glox | 106120 | 40 | 1121, -211, -25 | - |
| Clerk Doval | 106122 | 30 | 876, -74, 18 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a mosquito | animal | 106000 | 1-1 | 32 |
| decaying skeleton | mob | 106001 | 1-1 | 32 |
| a scorpion | animal | 106002 | 2-2 | 32 |
| a swamp leech | mob | 106003 | 1-1 | 32 |
| an Iksar outcast | mob | 106008 | 3-3 | 32 |
| a giant swamp leech | mob | 106009 | 2-4 | 32 |
| a froglok slave | mob | 106005 | 2-2 | 3 |
| a pygmy barracuda | animal | 106006 | 2-2 | 2 |

## Do not render

betabstgmspawner (106126, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Vessel Drozlin | 60-60 | fixed | g223446: 368304 |  | 100 | 0.71 | 259200 ± 43200 | - | emulator data only, low |
| Gondola | 50-50 | fixed | g106015: 326620 |  | 100 | 0.71 | 1200 | - | emulator data only, low |
| Crusader Hitol | 50-50 | fixed | g106025: 326661 |  | 100 | 0.71 | 1200 | 47 | emulator data only, low |
| Crusader Reidak | 50-50 | fixed | g106026: 326662 |  | 100 | 0.71 | 1200 | 48 | emulator data only, low |
| Crusader Olos | 50-50 | fixed | g106027: 326663 |  | 100 | 0.71 | 1200 | - | emulator data only, low |
| Crusader Cotat | 50-50 | fixed | g106028: 326664 |  | 100 | 0.71 | 1200 | 49 | emulator data only, low |
| Crusader Golia | 50-50 | fixed | g106029: 326665 |  | 100 | 0.71 | 1200 | 50 | emulator data only, low |
| Crusader Daehod | 50-50 | fixed | g106030: 326666 |  | 100 | 0.71 | 1200 | 51 | emulator data only, low |
| Crusader Wonku | 50-50 | fixed | g106031: 326667 |  | 100 | 0.71 | 1200 | 52 | emulator data only, low |
| Trooper Iggmin | 50-50 | fixed | g106064: 326700 |  | 100 | 0.71 | 1200 | - | emulator data only, low |
| Trooper Zishrin | 50-50 | fixed | g106065: 326701 |  | 100 | 0.71 | 1200 | - | emulator data only, low |
| Frizazz | 15-15 | fixed | g106085: 326721 |  | 100 | 0.71 | 1200 | - | emulator data only, low |
| Jozter | 15-15 | fixed | g106094: 326730 |  | 100 | 0.71 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: cabeast/Klok_Unlar.lua:27 | Bugrin the Gatherer (106302) | 120, 563, 4 | 0 |
| takp-quests: cabeast/Lord_Qyzar.lua:29 | an Iksar crusader (106301) | -113, 1000, -23.9 | 0 |
| peq-quests: cabeast/Lord_Qyzar.pl:22 | an Iksar crusader (106301) | -113, 1000, -23.9 | 0 |

## Conditions and clock

Condition 1 CabeastNight; Condition 2 CabeastDay. EnableDay: hour 8, sets condition 2 to 1; Disable Day: hour 19, sets condition 2 to 0; Enable Night: hour 20, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 46 | circular | after the last waypoint it goes to the first | 9 | 185 | none | 1 |
| 47 | circular | after the last waypoint it goes to the first | 23 | 168 | none | 1 |
| 48 | circular | after the last waypoint it goes to the first | 19 | 315 | none | 1 |
| 49 | circular | after the last waypoint it goes to the first | 33 | 194 | none | 1 |
| 50 | circular | after the last waypoint it goes to the first | 11 | 190 | none | 1 |
| 51 | circular | after the last waypoint it goes to the first | 9 | 179 | none | 1 |
| 52 | circular | after the last waypoint it goes to the first | 28 | 251 | none | 1 |
| 53 | circular | after the last waypoint it goes to the first | 19 | 225 | none | 1 |

## Problems found

floorMismatch 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
