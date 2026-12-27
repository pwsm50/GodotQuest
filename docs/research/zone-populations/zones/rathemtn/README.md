# Rathe Mountains (`rathemtn`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 236 | 395 |
| Path grids | 5 (203 waypoints) | 148 |
| Same place within 5 units | 85 | |
| Groups with several entries | 22 of 96 | |
| Linked pools | 5 | not in export |
| Points gated to a later expansion | 17 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 132, animal 39, named 27, merchant 15, questNpc 14, guard 8, trainer 1.

Respawn seconds in TAKP: 360 (224), 720 (6), 1200 (2), 30 (1), 600 (1), 10800 ± 900 (1), 7200 ± 900 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 199 of 236 TAKP points. The next best convention supports 37. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 30 have geometry overhead, and 236 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/rathemtns.html) (text 04/24/02, map 07/13/00). Listed types with no name match in either database: Orc Oracles, Zombies. Listed notable NPCs with no match: Grazhak the Berserker.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Rathe_Mountains) zone page timer: 3:30. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 360 s. Notables with no match: Grazhak the Berserker.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guzzla | 50215 | 40 | 1761, 1288, 4 | - |
| Ukla | 50216 | 40 | 1732, 1289, 3 | - |
| Chizzlik | 50217 | 40 | 1719, 1310, 3 | - |
| Viira Bali | 50221 | 35 | 1644, -874, 2 | - |
| Roshmael | 50222 | 35 | 1592, -887, 3 | - |
| Philicia Drinn | 50224 | 14-16 | 4002, -1358, 3 | - |
| Sven Drinn | 50225 | 21 | 3992, -1382, 3 | - |
| Susanna | 50239 | 35 | 2908, -768, 119 | - |
| Innkeep Troy | 50253 | 30 | 4283, 842, 6 | - |
| Innkeep Serge | 50254 | 30 | 4294, 831, 6 | - |
| Tarikh Korula | 50260 | 35 | 3974, 1422, 2 | - |
| Chandra Kali | 50261 | 35 | 3922, 1390, 2 | - |
| Lianna Ferasa | 50262 | 10 | 3989, 1477, 2 | - |
| Karam Dragonforge | 50269 | 45 | 4109, 918, 2 | - |
| Darfumpel Zirubbel | 50270 | 40 | 4093, 896, 2 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Thomas | 50236 | 61 | 2939, -828, 118 | - |
| Brother Zephyl | 50321 | 61 | 194, 1333, 137 | 1 |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Carnita | 50021 | 15 | 125, 1225, 125 | - |
| Guard Fernaldo | 50024 | 15 | 136, 1199, 126 | - |
| a lizard man guard | 50055 | 12 | -46, -715, 2; 80, 101, -1 | - |
| Guard Gruilka | 50068 | 35 | 1541, 1811, 16 | - |
| Guard Shiznak | 50069 | 35 | 1555, 1725, 9 | - |
| Guard Dykalin | 50214 | 19-20 | 3968, -1281, 2 | - |
| Sentry Joanna | 50235 | 22 | 2971, -761, 119 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Glaron the Wicked | 50053 | 32 | 2870, -1904, 2 | - |
| Nicholas | 50075 | 19-21 | 3070, -762, 112 | - |
| Marianna | 50076 | 26 | 2890, -846, 117 | - |
| Tibrinn Ember | 50197 | 45 | 5251, 1637, 130 | - |
| Zazamoukh | 50230 | 40 | -1742, 1319, 142 | - |
| Ankhefenmut | 50231 | 40 | 3476, -3303, 29 | - |
| David | 50232 | 26 | 2971, -822, 118 | - |
| Elisabeth | 50233 | 20 | 2913, -761, 119 | - |
| Abigail | 50237 | 28 | 2944, -828, 118 | - |
| Delila | 50256 | 10 | 4342, 844, 6 | - |
| Cynthia | 50268 | 30 | 3960, 1427, 2 | - |
| Xenyari Lisariel | 50271 | 40 | 4837, 1784, 123 | - |
| Tabien the Goodly | 50276 | 32 | 6325, 1570, 4 | - |
| Sir Edwin Motte | 50300 | 33 | 3943, -1365, 3 | - |
| Hasten Bootstrutter | 50320 | 40 | 194, 1333, 137 | 1 |
| Solvedi Aldeberan | 50333 | 45 | 5096, 1726, 128 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a lizard man warrior | mob | 50023 | 6-11 | 71 |
| a lizard man mystic | mob | 50020 | 9-10 | 52 |
| a basilisk | mob | 50022 | 13-17 | 52 |
| a giant skeleton | mob | 50012, 50059 | 22-30 | 51 |
| a fire beetle | animal | 50037 | 2-2 | 42 |
| a kodiak bear | animal | 50201 | 14-16 | 35 |
| a skeleton | mob | 50166 | 4-6 | 31 |
| a cyclops | mob | 50305 | 28-32 | 31 |
| a hill giant | mob | 50314 | 33-37 | 22 |
| a grizzly bear | animal | 50066 | 9-11 | 21 |
| a brown bear | animal | 50200 | 3-5 | 21 |
| a black bear | animal | 50202 | 5-7 | 21 |
| a lizard man scout | mob | 50359 | 2-4 | 18 |
| an ebon drake | mob | 50095 | 18-22 | 16 |
| an obsidian drake | mob | 50096 | 8-12 | 16 |
| an onyx drake | mob | 50098 | 8-12 | 16 |
| a basalt drake | mob | 50210 | 23-27 | 16 |
| unkempt preserver | mob | 50005, 50013, 50349 | 15-23 | 12 |
| an orc warrior | mob | 50034 | 11-15 | 12 |
| dry bone skeleton | mob | 50240 | 15-19 | 11 |
| a zombie | mob | 50002, 50003 | 6-10 | 10 |
| ice bone skeleton | mob | 50241 | 12-14 | 10 |
| a skeletal monk | mob | 50263 | 23-25 | 10 |
| tainted hill giant | mob | 50304 | 35-37 | 5 |
| a bandit | mob | 50000, 50001, 50315, 50352, 50356, 50357 | 9-12 | 4 |
| a brigand | mob | 50358 | 14-16 | 4 |
| lizardman mystic | mob | 50347 | 9-11 | 3 |
| a barbed bone skeleton | mob | 50317 | 24-26 | 2 |
| an unkempt fanatic | mob | 50194 | 52-52 | 1 |
| an orc priest | mob | 50211 | 13-15 | 1 |
| a drake | mob | 50288 | 25-25 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Quid Rilstone | 34-34 | roamingPlaceholder | g50037: 348355, 348365, 348368 and 15 more | a fire beetle 65, a skeleton 9, a lizard man scout 25 | 1 | 0.09 | 360 | - | partly corroborated, low |
| Tann Cellus | 13-13 | stationaryPlaceholder | g50296: 348356 | Tal Godin 7, Rell Ostodl 7, Gwynn Marthank 7, Bunk Odon 8, Sylp Tyanathin 8, Jars Legola 8 and 6 more | 7 | 0.03 | 30 | - | emulator data only, low |
| Tarskuk | 33-35 | roamingPlaceholder (later era) | g222200: 348372, 348392, 348423 and 6 more | a lizard man warrior 20, a giant skeleton 35, a kodiak bear 13, a cyclops 27 | 5 | 0.22 | 360 | - | partly corroborated, low |
| Shardwing | 40-42 | roamingPlaceholder | g222362: 348407 | a basilisk 17, a lizard man warrior 16, an ebon drake 16, an obsidian drake 16, an onyx drake 16, a basalt drake 16 | 3 | 0.01 | 360 | - | partly corroborated, low |
| Maldyn the Unkempt | 33-33 | roamingPlaceholder (later era) | g50288: 348352 | a drake 55, Hasten Bootstrutter 25, Brother Zephyl 5 | 15 | 0.07 | 600 | 1 | partly corroborated, low |
| Tal Godin | 14-14 | stationaryPlaceholder | g50296: 348356 | Tann Cellus 7, Rell Ostodl 7, Gwynn Marthank 7, Bunk Odon 8, Sylp Tyanathin 8, Jars Legola 8 and 6 more | 7 | 0.03 | 30 | - | emulator data only, low |
| Petrifin | 40-40 | linkedPool | g222562: 368165, 368166, 368167 and 3 more | a lizard man mystic 10, a basilisk 69, a lizard man warrior 10, a fire beetle 10 | 1 | 0 | 360 | - | partly corroborated, low |
| Petrifin | 40-40 | linkedPool | g222563: 368171, 368172, 368173 | a lizard man mystic 14, a basilisk 15, a lizard man warrior 14, an ebon drake 14, an obsidian drake 14, an onyx drake 14 and 1 more | 1 | 0 | 360 | - | partly corroborated, low |
| Oculys Ogrefiend | 44-44 | linkedPool (later era) | g224162: 348389, 368649, 368650 | a giant skeleton 49, a cyclops 50 | 1 | 0 | 720 | - | partly corroborated, low |
| Oculys Ogrefiend | 44-44 | linkedPool (later era) | g224163: 348391, 368651, 368652 | a giant skeleton 49, a cyclops 50 | 1 | 0 | 720 | - | partly corroborated, low |
| Theodast Wuggmump | 40-40 | roamingPlaceholder | g222263: 348400, 348401, 348408 and 9 more | unkempt preserver 3, unkempt preserver 3, Unkempt preserver 6, Unkempt preserver 3, a grizzly bear 19, a brown bear 19 and 4 more | 2 | 0.12 | 360 | - | emulator data only, low |
| Unkempt preserver | 15-27 | roamingPlaceholder | g222263: 348400, 348401, 348408 and 9 more | unkempt preserver 3, unkempt preserver 3, Theodast Wuggmump 2, a grizzly bear 19, a brown bear 19, a kodiak bear 19 and 2 more | 12 | 0.7 | 360 | - | emulator data only, low |
| Rharzar | 55-55 | roamingPlaceholder (later era) | g50095: 348398, 348406, 348443 and 9 more | a lizard man mystic 10, a basilisk 14, a lizard man warrior 10, an ebon drake 15, an obsidian drake 15, an onyx drake 15 and 2 more | 2 | 0.12 | 360 | - | partly corroborated, low |
| Guard Carnita | 15-15 | fixed | g223454: 368306 |  | 100 | 0.49 | 1200 | - | emulator data only, low |
| Guard Fernaldo | 15-15 | fixed | g223455: 368307 |  | 100 | 0.49 | 1200 | - | emulator data only, low |
| Ankhnesmerira | 7-9 | fixed | g50044: 348538 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Glaron the Wicked | 32-32 | fixed (later era) | g50053: 348573 |  | 100 | 0 | 10800 ± 900 | - | emulator data only, low |
| Blinde the Cutpurse | 20-20 | fixed (later era) | g50058: 348551 |  | 100 | 0 | 360 | - | emulator data only, low |
| Drayen Blackguard | 50-50 | fixed (later era) | g50193: 348394 |  | 100 | 0 | 360 | - | emulator data only, low |
| Tholia Fastbond | 50-50 | fixed | g50196: 348396 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Zazamaharet | 7-9 | fixed | g50218: 348480 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Zazamenhu | 7-9 | fixed | g50219: 348481 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Zazaphenebti | 7-9 | fixed | g50220: 348482 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Kindra Farseer | 30-30 | fixed | g50223: 348490 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Lysandra | 10-10 | fixed | g50226: 348496 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Brill | 10-10 | fixed | g50227: 348497 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Meridith Tindle | 8-10 | fixed | g50228: 348498 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Kedryll Tindle | 9-12 | fixed | g50229: 348499 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Zazamoukh | 40-40 | fixed | g50230: 348500 |  | 100 | 0.49 | 360 | - | partly corroborated, low |
| Ankhefenmut | 40-40 | fixed | g50231: 348501 |  | 100 | 0.49 | 360 | - | partly corroborated, low |
| Nancine | 14-14 | fixed | g50234: 348504 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Tomas | 18-18 | fixed | g50238: 348510 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Sindlegrob | 25-25 | fixed (later era) | g50248: 348527 |  | 100 | 0 | 360 | - | partly corroborated, low |
| Bindlegrob | 25-25 | fixed (later era) | g50249: 348528 |  | 100 | 0 | 360 | - | emulator data only, low |
| Ankhesenaten | 7-9 | fixed | g50251: 348539 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Ankhetperure | 7-9 | fixed | g50252: 348540 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Meelana | 10-10 | fixed | g50255: 348543 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Kathryn | 10-10 | fixed | g50257: 348545 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Sheldon | 10-10 | fixed | g50258: 348546 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Findlegrob | 25-25 | fixed (later era) | g50264: 348559 |  | 100 | 0 | 360 | - | partly corroborated, low |
| Nola Thistleborn | 15-15 | fixed | g50266: 348564 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Albain Tinderbrand | 16-16 | fixed | g50267: 348565 |  | 100 | 0.49 | 360 | - | emulator data only, low |
| Kazzel D`Leryt | 50-50 | fixed (later era) | g50272: 348572 |  | 100 | 0 | 360 | 2 | emulator data only, low |
| Tabien the Goodly | 32-32 | fixed (later era) | g50276: 348574 |  | 100 | 0 | 7200 ± 900 | - | emulator data only, low |
| Rell Ostodl | 14-14 | stationaryPlaceholder | g50296: 348356 | Tann Cellus 7, Tal Godin 7, Gwynn Marthank 7, Bunk Odon 8, Sylp Tyanathin 8, Jars Legola 8 and 6 more | 7 | 0.03 | 30 | - | emulator data only, low |
| Gwynn Marthank | 11-11 | stationaryPlaceholder | g50296: 348356 | Tann Cellus 7, Tal Godin 7, Rell Ostodl 7, Bunk Odon 8, Sylp Tyanathin 8, Jars Legola 8 and 6 more | 7 | 0.03 | 30 | - | emulator data only, low |
| Bunk Odon | 13-13 | stationaryPlaceholder | g50296: 348356 | Tann Cellus 7, Tal Godin 7, Rell Ostodl 7, Gwynn Marthank 7, Sylp Tyanathin 8, Jars Legola 8 and 6 more | 8 | 0.04 | 30 | - | emulator data only, low |
| Sylp Tyanathin | 13-13 | stationaryPlaceholder | g50296: 348356 | Tann Cellus 7, Tal Godin 7, Rell Ostodl 7, Gwynn Marthank 7, Bunk Odon 8, Jars Legola 8 and 6 more | 8 | 0.04 | 30 | - | emulator data only, low |
| Jars Legola | 11-11 | stationaryPlaceholder | g50296: 348356 | Tann Cellus 7, Tal Godin 7, Rell Ostodl 7, Gwynn Marthank 7, Bunk Odon 8, Sylp Tyanathin 8 and 6 more | 8 | 0.04 | 30 | - | emulator data only, low |
| Zepin Winsle | 9-9 | stationaryPlaceholder | g50296: 348356 | Tann Cellus 7, Tal Godin 7, Rell Ostodl 7, Gwynn Marthank 7, Bunk Odon 8, Sylp Tyanathin 8 and 6 more | 8 | 0.04 | 30 | - | emulator data only, low |
| Peltin Funter | 13-13 | stationaryPlaceholder | g50296: 348356 | Tann Cellus 7, Tal Godin 7, Rell Ostodl 7, Gwynn Marthank 7, Bunk Odon 8, Sylp Tyanathin 8 and 6 more | 8 | 0.04 | 30 | - | emulator data only, low |
| Fandl Arathin | 11-11 | stationaryPlaceholder | g50296: 348356 | Tann Cellus 7, Tal Godin 7, Rell Ostodl 7, Gwynn Marthank 7, Bunk Odon 8, Sylp Tyanathin 8 and 6 more | 8 | 0.04 | 30 | - | emulator data only, low |
| Hogus Durmas | 12-12 | stationaryPlaceholder | g50296: 348356 | Tann Cellus 7, Tal Godin 7, Rell Ostodl 7, Gwynn Marthank 7, Bunk Odon 8, Sylp Tyanathin 8 and 6 more | 8 | 0.04 | 30 | - | emulator data only, low |
| Sir Edwin Motte | 33-33 | stationaryPlaceholder | g50296: 348356 | Tann Cellus 7, Tal Godin 7, Rell Ostodl 7, Gwynn Marthank 7, Bunk Odon 8, Sylp Tyanathin 8 and 6 more | 8 | 0.04 | 30 | - | emulator data only, low |
| Jyle Windstorm | 8-8 | stationaryPlaceholder | g50296: 348356 | Tann Cellus 7, Tal Godin 7, Rell Ostodl 7, Gwynn Marthank 7, Bunk Odon 8, Sylp Tyanathin 8 and 6 more | 8 | 0.04 | 30 | - | emulator data only, low |
| Hasten Bootstrutter | 40-40 | roamingPlaceholder (later era) | g50288: 348352 | Maldyn the Unkempt 15, a drake 55, Brother Zephyl 5 | 25 | 0.12 | 600 | 1 | partly corroborated, low |
| Blackwing | 35-35 | roamingPlaceholder (later era) | g50095: 348398, 348406, 348443 and 9 more | Rharzar 2, a lizard man mystic 10, a basilisk 14, a lizard man warrior 10, an ebon drake 15, an obsidian drake 15 and 2 more | 4 | 0.23 | 360 | - | partly corroborated, low |
| Grazhak the Berzerker | 32-32 | stationaryPlaceholder | g222478: 348493 | an orc warrior 99 | 1 | 0 | 360 | - | emulator data only, low |
| Ytyrs the Reborn | 30-30 | fixed (later era) | g50340: 348566 |  | 100 | 0 | 360 | - | emulator data only, low |
| Mortificator Syythrak | 38-40 | roamingPlaceholder | g222489: 368094 | a lizard man mystic 30, a basilisk 15, a lizard man warrior 33, a giant skeleton 20 | 2 | 0.01 | 360 | 5 | partly corroborated, low |
| Broog Bloodbeard | 46-46 | linkedPool | g222625: 348357, 348373, 368185 and 2 more | a giant skeleton 35, tainted hill giant 20, a hill giant 40 | 6.25 | 0.06 | 360 | - | partly corroborated, low |
| a brigand | 14-16 | stationaryPlaceholder | g50315: 348353, 348530, 348560 and 1 more | a bandit 10, a bandit 10, a bandit 30, a bandit 30, a bandit 10, a bandit 5 | 5 | 0.1 | 360 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: rathemtn/Blinde_the_Cutpurse.lua:5 | a lesser spirit (50306) | ?, ?, ? | 0 |
| takp-quests: rathemtn/Kazzel_D-Leryt.lua:30 | a monstrous zombie (50335) | ?, ?, ? | 0 |
| takp-quests: rathemtn/tainted_hill_giant.lua:2 | corrupted hill giant (50322) | ?, ?, ? | 0 |
| takp-quests: rathemtn/Ytyrs_the_Reborn.lua:2 | Ytyrs Reborn (50353) | ?, ?, ? | 0 |
| peq-quests: rathemtn/#a_pile_of_froglok_remains.pl:29 | unresolved (50329) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Ankhefenmut.pl:68 | unresolved (50327) | -3304, 3476, 28 | 0 |
| peq-quests: rathemtn/Blinde_the_Cutpurse.pl:8 | a lesser spirit (50306) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Kazzel_D-Leryt.pl:63 | a monstrous zombie (50335) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Master_Scribe_Uklo.pl:84 | unresolved (50328) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Rambling_Sphinx_Spiritservant.pl:7 | Zazamoukh (50230) | -3241, 3550, 39 | 0 |
| peq-quests: rathemtn/Raving_Sphinx_Spiritservant.pl:7 | Ankhefenmut (50231) | -3304, 3476, 28 | 0 |
| peq-quests: rathemtn/tainted_hill_giant.pl:11 | corrupted hill giant (50322) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Troll_Captain_Krignok.pl:23 | unresolved (50332) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Troll_Captain_Krignok.pl:24 | unresolved (50332) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Troll_Captain_Krignok.pl:25 | unresolved (50332) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Troll_Captain_Krignok.pl:29 | unresolved (50332) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Troll_Captain_Krignok.pl:30 | unresolved (50332) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Troll_Captain_Krignok.pl:31 | unresolved (50332) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Troll_Captain_Krignok.pl:35 | unresolved (50332) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Troll_Captain_Krignok.pl:36 | unresolved (50332) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Troll_Captain_Krignok.pl:37 | unresolved (50332) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Warrior_Spirit_Chalex.pl:29 | unresolved (50331) | -1960.1, 2713.3, 3.3 | 0 |
| peq-quests: rathemtn/Warrior_Spirit_Chalex.pl:51 | unresolved (50330) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Ytyrs_the_Reborn.lua:2 | unresolved (50346) | ?, ?, ? | 0 |
| peq-quests: rathemtn/Zazamoukh.pl:16 | unresolved (50326) | -3241, 3550, 39 | 0 |

## Conditions and clock

Condition 1 Zephyl; Condition 2 Hasten. Enable Hasten: hour 7, sets condition 2 to 1; Disable Hasten: hour 21, sets condition 2 to 0; Enable Zephyl: hour 21, sets condition 1 to 1; Disable Zephyl: hour 7, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | oneWayRepop | despawns at the end and starts its respawn timer | 77 | 1439 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 39 | 898 | none | 1 |
| 3 | patrol | reverses at each end | 7 | 1160 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 4 | 1050 | none | 1 |
| 5 | oneWayRepop | despawns at the end and starts its respawn timer | 76 | 2037 | none | 1 |

## Problems found

weightSum 7, floorMismatch 50. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
