# Western Plains of Karana (`qey2hh1`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 287 | 295 |
| Path grids | 16 (137 waypoints) | 180 |
| Same place within 5 units | 97 | |
| Groups with several entries | 17 of 80 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 16 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 150, mob 71, questNpc 22, merchant 20, guard 11, named 10, invisibleTrigger 2, trainer 1.

Respawn seconds in TAKP: 160 (149), 400 (126), 520 (4), 30 (1), 250 (1), 360 (1), 1040 (1), 1200 (1), 1800 (1), 1880 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 286 of 287 TAKP points. The next best convention supports 19. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 34 have geometry overhead, and 287 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/westernkarana.html) (text 11/29/00, map 11/29/00). Listed types with no name match in either database: Grey Wolves, Giant Scarabs, Will-o-Wisps, Priestesses, Zombies. Listed notable NPCs with no match: Qeynos guards, Brothers Trintle, the Miller  family, Froon and Choon, Gindlin Tox Fodder, Thracken Grifton.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Western_Plains_of_Karana) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 160 s. Notables with no match: the Miller family, Thrackin Griften.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Gindlin Toxfodder | 12011 | 40 | -2985, -13397, 38 | - |
| Carlan the Young | 12022 | 45 | 972, -1867, -6 | - |
| Minya Coldtoes | 12024 | 45 | 855, -1830, -22 | - |
| Henina Miller | 12026 | 15 | -2854, -5840, 1 | 2 |
| Cleet Miller Jr | 12029 | 6 | -2267, -5548, 1 | 13 |
| Chrislin Baker | 12074 | 45 | 1048, -1988, 1 | - |
| Analya | 12086 | 45 | -4033, -2488, -62 | - |
| Misla McMannus | 12094 | 25 | -4022, -2343, -47 | - |
| Sera McMannus | 12095 | 25 | -4010, -2221, -48 | - |
| Brenzl McMannus | 12096 | 25 | -1972, -8960, 5; -3685, -2001, 25 | - |
| Spinner | 12097 | 45 | -1452, -12836, 12 | - |
| Ollysa Bladefinder | 12098 | 27 | 488, -4222, 9 | - |
| Alysa | 12099 | 45 | 427, -4357, 10 | - |
| Innkeep Danin | 12102 | 30 | -1513, -13004, 17 | - |
| Innkeep Rislarn | 12103 | 30 | 326, -4421, 2 | - |
| Tarnar | 12104 | 30 | 1008, -2086, 3 | - |
| Cleet Miller | 12108 | 32 | -2265, -5547, 1 | 7 |
| Silna Weaver | 12125 | 45 | 855, -1830, -22 | - |
| Maldin the Old | 12138 | 45 | 972, -1867, -6 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Chief Goonda | 12068 | 34 | -658, -9127, 53 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| an ogre guard | 12067 | 19-23 | -655, -9190, 52; -590, -9081, 55; -698, -9037, 59 and 1 more | - |
| Guard McCluskey | 12090 | 34-38 | -2926, -2026, 44 | - |
| Guard Pryde | 12110 | 30 | -757, -4221, 43 | - |
| Guard Kilson | 12111 | 30 | -743, -4230, 41 | - |
| Guard Ason | 12112 | 30 | -472, -2417, 42 | - |
| Guard Justyn | 12113 | 35 | -479, -2401, 42 | - |
| Guard Gregor | 12116 | 12 | 955, -1908, -14 | - |
| Guard Donlan | 12147 | 29-31 | -2912, -2042, 44 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Yiz Pon | 12006 | 5 | 1341, -15075, 86 | - |
| Vilnius the Small | 12019 | 46 | 167, -6695, 264 | - |
| Renux Herkanor | 12032 | 50 | -2988, -13401, 37 | - |
| Furball Miller | 12041 | 7 | -2252, -4129, 0 | 10 |
| Brother Estle | 12043 | 4-6 | 3, -1538, 0 | 3 |
| Brother Trintle | 12057 | 4-6 | -3616, -2039, 28 | 4 |
| Maligar | 12076 | 40 | 1249, -10904, 210 | - |
| Lempeck Hargrin | 12080 | 20 | -3892, -5571, -5 | - |
| Ryshon Hunsti | 12081 | 23 | -4239, -15169, -64 | - |
| Tukk | 12085 | 5-7 | -3685, -7675, 2 | - |
| Linaya Sowlin | 12088 | 5-7 | -3746, -7638, 2 | - |
| Einhorst McMannus | 12091 | 35 | -3802, -2095, 7 | - |
| Ulrich McMannus | 12092 | 30 | -3793, -2353, 9 | 6 |
| Lars McMannus | 12093 | 20 | -4111, -2207, -65 | - |
| Misty Storyswapper | 12100 | 13-17 | 849, -1905, -15 | - |
| Junth McMannus | 12101 | 20 | -3602, -2169, 32 | - |
| Rongol | 12107 | 4-6 | -3705, -9289, 0 | - |
| Konia Swiftfoot | 12117 | 40 | -525, -2438, 43 | - |
| Mistrana Two Notes | 12118 | 25 | -3667, -2000, 24 | - |
| Habastash Gikin | 12124 | 4-6 | -47, -68, 0 | 9 |
| Grebin Sneztop | 12130 | 4-6 | -47, -68, 0 | 9 |
| Brother Chintle | 12144 | 4-6 | -3616, -2039, 28 | 4 |
| Minda | 12151 | 4-6 | -3736, -7692, 1 | - |
| Frostbite | 12154 | 10-12 | -3531, -2235, 34 | - |
| Gomo Limerin | 12155 | 4-6 | -47, -68, 0 | 9 |
| Kyle Rinlin | 12159 | 4-6 | -47, -68, 0 | 9 |
| Tolony Marle | 12162 | 4-6 | -47, -68, 0 | 9 |
| Quegin Hadder | 12164 | 4-6 | -47, -68, 0 | 9 |
| Kobot Dellin | 12165 | 4-6 | -47, -68, 0 | 9 |
| Lander Billkin | 12166 | 4-6 | -47, -68, 0 | 9 |
| Ronly Jogmill | 12170 | 4-6 | -47, -68, 0 | 9 |
| Parcil Vinder | 12171 | 4-6 | -47, -68, 0 | 9 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a lion | animal | 12131 | 8-10 | 102 |
| a giant spider | animal | 12025 | 7-9 | 94 |
| a giant beetle | animal | 12013 | 6-8 | 93 |
| a lioness | animal | 12014 | 6-8 | 93 |
| a grizzly bear | animal | 12023 | 9-11 | 93 |
| a plains lioness | animal | 12028 | 6-8 | 93 |
| a giant fire beetle | animal | 12045 | 6-8 | 93 |
| a fire beetle | animal | 12012 | 2-2 | 56 |
| a brown bear | animal | 12031 | 3-5 | 56 |
| a plains lion | animal | 12128 | 8-10 | 56 |
| a black wolf | animal | 12143 | 3-5 | 56 |
| a mist wolf | animal | 12000 | 3-5 | 55 |
| a willowisp | mob | 12036 | 9-11 | 55 |
| a shadow wolf | animal | 12038 | 3-5 | 55 |
| a large fire beetle | animal | 12172 | 6-7 | 55 |
| a spiderling | animal | 12030 | 2-4 | 50 |
| a young plains lioness | animal | 12004 | 3-5 | 47 |
| a young lion | animal | 12016 | 4-6 | 47 |
| a young lioness | animal | 12017 | 3-5 | 47 |
| a bandit | mob | 12062, 12182, 12183, 12184, 12185, 12186 | 9-12 | 47 |
| a young plains lion | animal | 12120 | 4-6 | 47 |
| a farmer | mob | 12018, 12020, 12058, 12180 | 4-6 | 7 |
| a ghoul | mob | 12007 | 13-17 | 6 |
| a zombie | mob | 12009 | 6-10 | 6 |
| a skeleton | mob | 12010 | 4-6 | 6 |
| a skeletal soldier | mob | 12061 | 4-6 | 6 |
| a ghoul yeoman | mob | 12149 | 13-17 | 6 |
| a zombie yeoman | mob | 12150 | 7-9 | 6 |
| a werewolf | mob | 12178 | 22-25 | 6 |
| a scarecrow | mob | 12015 | 13-17 | 4 |
| an animated scarecrow | mob | 12121 | 13-17 | 4 |
| a brigand | mob | 12123 | 14-16 | 4 |
| a hill giant | mob | 12127 | 33-37 | 3 |
| an ogre shaman | mob | 12133 | 23-25 | 2 |
| an ogre shamaness | mob | 12160 | 23-27 | 2 |
| a cyclops | mob | 12050 | 29-29 | 1 |
| a treant | mob | 12063 | 23-27 | 1 |
| a wandering spirit | mob | 12083 | 25-25 | 1 |
| an ogre priestess | mob | 12163 | 28-30 | 1 |

## Do not render

Renux Spawner (12161, race 127, body type 67), GuardTrig (12192, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Froon | 30-30 | fixed (later era) | g222235: 367992 |  | 100 | 0 | 1040 ± 32 | - | emulator data only, low |
| Ghoul Messenger | 27-27 | roamingPlaceholder (later era) | g222844: 347564, 347587 | a spiderling 33, a hill giant 34 | 33 | 0.24 | 400 | - | partly corroborated, low |
| Yiz Pon | 5-5 | fixed | g222843: 368251 |  | 100 | 0.37 | 1200 | - | emulator data only, low |
| Oobnopterbevny Biddilets | 40-40 | fixed (later era) | g12008: 347697 |  | 100 | 0 | 400 | 1 | emulator data only, low |
| a scarecrow | 13-17 | roamingPlaceholder | g12121: 359721, 359726, 359757 and 1 more | an animated scarecrow 100 | 100 | 1.48 | 520 | - | emulator data only, low |
| Vilnius the Small | 46-46 | fixed (later era) | g12019: 359712 |  | 100 | 0 | 400 | - | emulator data only, low |
| Renux Herkanor | 50-50 | fixed (later era) | g12032: 359735 |  | 100 | 0 | 400 | - | emulator data only, low |
| Choon | 30-30 | fixed (later era) | g222236: 367993 |  | 100 | 0 | 1040 | - | emulator data only, low |
| Furball Miller | 7-7 | fixed | g12041: 347688 |  | 100 | 0.37 | 400 | 10 | emulator data only, low |
| Brother Estle | 4-6 | fixed | g12043: 347779 |  | 100 | 0.37 | 400 | 3 | emulator data only, low |
| a cyclops | 29-29 | stationaryPlaceholder | g12050: 347611 | a fire beetle 20, a giant spider 15, a spiderling 15, a brown bear 15, a hill giant 10, a black wolf 15 | 10 | 0.04 | 160 | - | emulator data only, low |
| Brother Trintle | 4-6 | roamingPlaceholder | g12144: 347595 | Brother Chintle 50 | 50 | 0.18 | 400 | 4 | emulator data only, low |
| an ogre guard | 19-23 | fixed | g12067: 347607, 347610, 347623 and 1 more |  | 100 | 1.48 | 400 | - | emulator data only, low |
| Maligar | 40-40 | fixed (later era) | g12076: 347833 |  | 100 | 0 | 400 | - | emulator data only, low |
| Thurgen Thunderhead | 25-25 | fixed (later era) | g12077: 347813 |  | 100 | 0 | 400 | - | emulator data only, low |
| Nenika Lightfoot | 25-25 | fixed (later era) | g12078: 347831 |  | 100 | 0 | 400 | - | emulator data only, low |
| Alzekar Kerda | 25-25 | fixed (later era) | g12079: 347832 |  | 100 | 0 | 400 | - | emulator data only, low |
| Lempeck Hargrin | 20-20 | fixed | g12080: 347816 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Ryshon Hunsti | 23-23 | fixed (later era) | g12081: 347762 |  | 100 | 0 | 400 | - | emulator data only, low |
| Tukk | 5-7 | fixed | g12085: 347748 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Linaya Sowlin | 5-7 | fixed | g12088: 347660 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Guard McCluskey | 34-38 | fixed | g12090: 347774 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Einhorst McMannus | 35-35 | fixed | g12091: 347776 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Ulrich McMannus | 30-30 | fixed | g12092: 347777 |  | 100 | 0.37 | 400 | 6 | emulator data only, low |
| Lars McMannus | 20-20 | fixed | g12093: 347788 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Misty Storyswapper | 13-17 | fixed | g12100: 347803 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Junth McMannus | 20-20 | fixed | g12101: 347804 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Rongol | 4-6 | fixed | g12107: 347635 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Tiny Miller | 37-37 | fixed | g12109: 347821 |  | 100 | 0.37 | 400 | 8 | emulator data only, low |
| Guard Pryde | 30-30 | fixed | g12110: 347822 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Guard Kilson | 30-30 | fixed | g12111: 347823 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Guard Ason | 30-30 | fixed | g12112: 347824 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Guard Justyn | 35-35 | fixed | g12113: 347569 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Lukas Hergo | 12-12 | fixed (later era) | g12114: 347826 |  | 100 | 0 | 400 | - | emulator data only, low |
| Larkin Tolman | 12-12 | fixed (later era) | g12115: 347827 |  | 100 | 0 | 400 | - | emulator data only, low |
| Guard Gregor | 12-12 | fixed (later era) | g12116: 347818 |  | 100 | 0 | 400 | - | emulator data only, low |
| Konia Swiftfoot | 40-40 | fixed (later era) | g12117: 347825 |  | 100 | 0 | 400 | - | emulator data only, low |
| Mistrana Two Notes | 25-25 | fixed | g12118: 347836 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| an animated scarecrow | 13-17 | roamingPlaceholder (later era) | g12121: 359721, 359726, 359757 and 1 more | a scarecrow 100 | 50 | 0.74 | 520 | - | emulator data only, low |
| a brigand | 14-16 | stationaryPlaceholder | g12123: 347565, 347838, 359576 | a bandit 20, a bandit 20, a bandit 5, a bandit 5, a bandit 15, a bandit 15 | 20 | 0.22 | 400 | - | emulator data only, low |
| a brigand | 14-16 | fixed (later era) | g225851: 347702 |  | 100 | 0 | 400 | - | emulator data only, low |
| Habastash Gikin | 4-6 | roamingPlaceholder | g12155: 359715 | Grebin Sneztop 10, Gomo Limerin 10, Kyle Rinlin 10, Tolony Marle 10, Quegin Hadder 10, Kobot Dellin 10 and 3 more | 10 | 0.04 | 250 | 9 | emulator data only, low |
| a hill giant | 33-37 | roamingPlaceholder | g222844: 347564, 347587 | Ghoul Messenger 33, a spiderling 33 | 50.75 | 0.37 | 400 | - | emulator data only, low |
| a hill giant | 33-37 | stationaryPlaceholder | g12050: 347611 | a fire beetle 20, a giant spider 15, a spiderling 15, a brown bear 15, a cyclops 10, a black wolf 15 | 10 | 0.04 | 160 | - | emulator data only, low |
| Grebin Sneztop | 4-6 | roamingPlaceholder | g12155: 359715 | Habastash Gikin 10, Gomo Limerin 10, Kyle Rinlin 10, Tolony Marle 10, Quegin Hadder 10, Kobot Dellin 10 and 3 more | 10 | 0.04 | 250 | 9 | emulator data only, low |
| an ogre shaman | 23-25 | stationaryPlaceholder | g222237: 347601 | an ogre shamaness 45, an ogre priestess 10 | 45 | 0.17 | 400 | - | emulator data only, low |
| an ogre shaman | 23-25 | stationaryPlaceholder | g12133: 347604 | an ogre shamaness 20 | 80 | 0.3 | 400 | - | emulator data only, low |
| Brother Chintle | 4-6 | roamingPlaceholder | g12144: 347595 | Brother Trintle 50 | 50 | 0.18 | 400 | 4 | emulator data only, low |
| Guard Donlan | 29-31 | fixed | g12147: 347773 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Minda | 4-6 | fixed | g12151: 347747 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Anderia | 4-6 | fixed | g12152: 347634 |  | 100 | 0.37 | 400 | - | emulator data only, low |
| Frostbite | 10-12 | fixed | g12154: 347584 |  | 100 | 0.37 | 360 | - | partly corroborated, low |
| Gomo Limerin | 4-6 | roamingPlaceholder | g12155: 359715 | Habastash Gikin 10, Grebin Sneztop 10, Kyle Rinlin 10, Tolony Marle 10, Quegin Hadder 10, Kobot Dellin 10 and 3 more | 10 | 0.04 | 250 | 9 | emulator data only, low |
| Kyle Rinlin | 4-6 | roamingPlaceholder | g12155: 359715 | Habastash Gikin 10, Grebin Sneztop 10, Gomo Limerin 10, Tolony Marle 10, Quegin Hadder 10, Kobot Dellin 10 and 3 more | 10 | 0.04 | 250 | 9 | emulator data only, low |
| an ogre shamaness | 23-27 | stationaryPlaceholder | g222237: 347601 | an ogre shaman 45, an ogre priestess 10 | 45 | 0.17 | 400 | - | emulator data only, low |
| an ogre shamaness | 23-27 | stationaryPlaceholder | g12133: 347604 | an ogre shaman 80 | 20 | 0.07 | 400 | - | emulator data only, low |
| Tolony Marle | 4-6 | roamingPlaceholder | g12155: 359715 | Habastash Gikin 10, Grebin Sneztop 10, Gomo Limerin 10, Kyle Rinlin 10, Quegin Hadder 10, Kobot Dellin 10 and 3 more | 10 | 0.04 | 250 | 9 | emulator data only, low |
| an ogre priestess | 28-30 | stationaryPlaceholder | g222237: 347601 | an ogre shaman 45, an ogre shamaness 45 | 10 | 0.04 | 400 | - | emulator data only, low |
| Quegin Hadder | 4-6 | roamingPlaceholder | g12155: 359715 | Habastash Gikin 10, Grebin Sneztop 10, Gomo Limerin 10, Kyle Rinlin 10, Tolony Marle 10, Kobot Dellin 10 and 3 more | 10 | 0.04 | 250 | 9 | emulator data only, low |
| Kobot Dellin | 4-6 | roamingPlaceholder | g12155: 359715 | Habastash Gikin 10, Grebin Sneztop 10, Gomo Limerin 10, Kyle Rinlin 10, Tolony Marle 10, Quegin Hadder 10 and 3 more | 10 | 0.04 | 250 | 9 | emulator data only, low |
| Lander Billkin | 4-6 | roamingPlaceholder | g12155: 359715 | Habastash Gikin 10, Grebin Sneztop 10, Gomo Limerin 10, Kyle Rinlin 10, Tolony Marle 10, Quegin Hadder 10 and 3 more | 10 | 0.04 | 250 | 9 | emulator data only, low |
| Ronly Jogmill | 4-6 | roamingPlaceholder | g12155: 359715 | Habastash Gikin 10, Grebin Sneztop 10, Gomo Limerin 10, Kyle Rinlin 10, Tolony Marle 10, Quegin Hadder 10 and 3 more | 10 | 0.04 | 250 | 9 | emulator data only, low |
| Parcil Vinder | 4-6 | roamingPlaceholder | g12155: 359715 | Habastash Gikin 10, Grebin Sneztop 10, Gomo Limerin 10, Kyle Rinlin 10, Tolony Marle 10, Quegin Hadder 10 and 3 more | 10 | 0.04 | 250 | 9 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: qey2hh1/Chrislin_Baker.lua:20 | Thrackin Griften (12001) | -11512, 763, 16 | 0 |
| takp-quests: qey2hh1/Frostbite.lua:34 | unresolved (computed) | ?, ?, 10 | 11 |
| takp-quests: qey2hh1/Linaya_Sowlin.lua:34 | Draze Slashyn (12181) | -8000, -3400, 23 | 0 |
| takp-quests: qey2hh1/Maligar.lua:8 | Maligars Enraged Doppleganger (12173) | ?, ?, ? | 0 |
| takp-quests: qey2hh1/Yiz_Pon.lua:11 | a Splitpaw assassin (12005) | -15467, 1118, 21 | 0 |
| peq-quests: qey2hh1/#Yuanda.lua:20 | a bandit (12183) | ?, ?, ? | 0 |
| peq-quests: qey2hh1/#Yuanda.lua:21 | a bandit (12183) | ?, ?, ? | 0 |
| peq-quests: qey2hh1/#Yuanda.lua:22 | a bandit (12183) | ?, ?, ? | 0 |
| peq-quests: qey2hh1/#Yuanda.lua:23 | a bandit (12183) | ?, ?, ? | 0 |
| peq-quests: qey2hh1/#Yuanda.lua:24 | a bandit (12184) | ?, ?, ? | 0 |
| peq-quests: qey2hh1/12183.pl:15 | a bandit (12185) | -11080, -2920, 38 | 186 |
| peq-quests: qey2hh1/12184.pl:13 | a bandit (12185) | -11080, -2920, 38 | 186 |
| peq-quests: qey2hh1/Chrislin_Baker.lua:21 | a large fire beetle (12172) | -11570, 878, 14 | 0 |
| peq-quests: qey2hh1/Frostbite.lua:25 | unresolved (computed) | ?, ?, 10 | 188 |
| peq-quests: qey2hh1/Linaya_Sowlin.lua:36 | Draze Slashyn (12181) | -8000, -3400, 23 | 0 |
| peq-quests: qey2hh1/Maligar.pl:12 | Maligars Enraged Doppleganger (12173) | -10909, 1260, 209 | 0 |
| peq-quests: qey2hh1/Yiz_Pon.lua:14 | a bandit (12182) | -15188.57, 1270.43, 68.72 | 0 |

## Conditions and clock

Condition 1 WKaranaNightMobs; Condition 2 WKaranaDayMobs; Condition 3 WKaranaGuardTrigger. Enable Day: hour 7, sets condition 2 to 1; Disable Day: hour 20, sets condition 2 to 0; Enable Night: hour 20, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0; GuardTrigOn: hour 17, sets condition 3 to 1; GuardTrigOff: hour 18, sets condition 3 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 12 | circular | after the last waypoint it goes to the first | 4 | 1003 | none | 2 |
| 14 | circular | after the last waypoint it goes to the first | 6 | 899 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 36 | 3513 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 4 | 505 | none | 1 |
| 16 | circular | after the last waypoint it goes to the first | 4 | 706 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 6 | 1841 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 13 | 1823 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 5 | 1742 | none | 1 |
| 1 | oneWayRepop | despawns at the end and starts its respawn timer | 4 | 7365 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 3 | 3071 | 1, 2, 3 | 1 |
| 17 | circular | after the last waypoint it goes to the first | 4 | 1221 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 3 | 504 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 6 | 1121 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 9 | 1419 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 15 | 1759 | none | 1 |
| 9 | oneWayRepop | despawns at the end and starts its respawn timer | 15 | 2938 | none | 2 |

## Problems found

weightSum 7, floorMismatch 2. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
