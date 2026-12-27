# South Qeynos (`qeynos`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 170 | 135 |
| Path grids | 28 (1044 waypoints) | 21 |
| Same place within 5 units | 122 | |
| Groups with several entries | 4 of 170 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 8 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 66, questNpc 37, trainer 32, guard 21, invisibleTrigger 6, named 4, banker 2, mob 1, animal 1.

Respawn seconds in TAKP: 600 ± 30 (152), 1200 (8), 600 (4), 10 (2), 180 (2), 7200 ± 360 (1), 160 ± 8 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 165 of 170 TAKP points. The next best convention supports 61. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

5 points are in water, 168 have geometry overhead, and 168 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/qeynos.html) (text 06/18/02, map 12/23/01). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/South_Qeynos) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 600 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Meera Lylon | 1004 | 10 | 190, -313, 4 | - |
| Topala Xenem | 1008 | 45 | 552, -135, 4 | - |
| Oriyame Nelafre | 1009 | 45 | -257, -539, 4 | - |
| Fesse Bontex | 1010 | 45 | -255, -510, 4 | - |
| Trisco Qental | 1011 | 45 | 300, -665, 5 | - |
| Dumisa D`Enetti | 1012 | 45 | 315, -679, 4 | - |
| Rosdaria Sepria | 1013 | 45 | 327, -670, 4 | - |
| Sinon Loarpe | 1014 | 45 | 298, -580, 4 | - |
| Gende Reldari | 1015 | 45 | 308, -577, 4 | - |
| Headara Ponido | 1016 | 45 | 320, -578, 4 | - |
| Ingaria Dinego | 1017 | 45 | 323, -585, 4 | - |
| Tsuden Korinte | 1018 | 45 | 324, -594, 4 | - |
| Moreo O`Meek | 1019 | 45 | 300, -636, 3 | - |
| Isobelle Losiwoo | 1020 | 45 | 326, -633, 3 | - |
| Corrao Duperame | 1021 | 45 | 300, -559, 4 | - |
| Gero Yopetu | 1022 | 45 | 315, -551, 4 | - |
| Celamari Marre | 1023 | 45 | 330, -624, 4 | - |
| Pai Berenis | 1024 | 45 | 311, -608, 4 | - |
| Yakem Oreslinger | 1030 | 10 | 541, -80, 18 | - |
| Ren Pinemyer | 1032 | 25 | 290, -396, 3 | - |
| Lysric Loresinger | 1035 | 22 | 555, -158, 4 | - |
| Chalea Volesga | 1036 | 28 | 513, -132, 4 | - |
| Chalios Bensted | 1037 | 36 | 326, -619, 4 | - |
| Neapha Vesturo | 1038 | 41 | 315, -552, 4 | - |
| Khensol Undesta | 1039 | 38 | 288, -622, 4 | - |
| Bogen Chazel | 1040 | 32 | -258, -516, 4 | - |
| Lisdon Trekka | 1041 | 35 | -238, -482, 4 | - |
| Drawna Opimsor | 1051 | 27 | 303, -549, 4 | - |
| Hanlore Escaval | 1052 | 24 | 303, -568, 4 | - |
| Heidi Grainsifter | 1065 | 45 | -168, -277, 4 | - |
| Sunsa Jocub | 1074 | 45 | -304, -275, 4 | - |
| Danon Fletcher | 1077 | 45 | 414, -258, 4 | - |
| Moran Smith | 1078 | 45 | -46, -275, 4 | - |
| Solani Dayadil | 1094 | 45 | -34, -250, 4 | - |
| Bassanio Weekin | 1095 | 45 | -32, -252, 4 | - |
| Stan Cloven | 1097 | 45 | 427, -264, 4 | - |
| Nesiff Tallaherd | 1098 | 20 | 440, -242, 4 | - |
| McNeal Jocub | 1099 | 20 | -244, -261, 4 | 34 |
| Fish Ranamer | 1100 | 45 | -291, -268, 4 | - |
| Captain Rohand | 1101 | 50 | 15, -39, 4 | - |
| Rucio Divella | 1102 | 20 | 330, -506, 4 | - |
| Sissy Huntlan | 1103 | 45 | 231, -128, 4 | - |
| Tasya Huntlan | 1104 | 45 | 259, -68, 4 | - |
| Nug Rellash | 1105 | 15 | 256, -169, 4 | - |
| Earron Huntlan | 1106 | 13 | 254, -190, 4 | - |
| Sorn Copperhold | 1107 | 45 | 319, -438, 4 | - |
| Kendall Copperhold | 1108 | 45 | 339, -438, 4 | - |
| Fhara Semhart | 1109 | 45 | 399, -79, 4 | - |
| Karn Tassen | 1110 | 10 | -164, -254, 4 | - |
| Voleen Tassen | 1111 | 11 | -191, -265, 4 | - |
| Liln Sedder | 1112 | 45 | 537, -44, 18 | - |
| Mar Sedder | 1113 | 45 | 536, -86, 4 | - |
| Rane Sedder | 1114 | 45 | 526, -32, 4 | - |
| Barthal | 1115 | 37 | -38, -282, 4 | - |
| Fellesha Varshen | 1116 | 45 | 487, -309, 4 | - |
| Raheim Varshen | 1117 | 45 | 543, -262, 4 | - |
| Caleah Herblender | 1118 | 28 | 313, -558, 4 | - |
| Ton Firepride | 1119 | 30 | 173, -326, 4 | - |
| Gahna Salbeen | 1120 | 30 | -24, -260, 4 | - |
| Sansa Nusk | 1124 | 27 | 557, -145, 4 | - |
| Bisdlo Ravtahm | 1126 | 26 | -257, -524, 4 | - |
| Rabley Trumend | 1129 | 34 | 35, -549, 4 | - |
| Wrin Liltin | 1139 | 45 | 92, -208, 3 | - |
| Byjan Timbokker | 1140 | 45 | 197, -172, 3 | - |
| Iala Lenard | 1141 | 45 | 177, -147, 3 | - |
| Ghul Rustem | 1146 | 34 | -306, -27, 4 | 41 |
| Lanhern Firepride | 1155 | 20 | 190, -313, 4 | - |
| Raffy Conticede | 1163 | 22 | -281, -490, 4 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Miltiades Tal`Azroth | 1007 | 61 | -176, -429, 6 | - |
| D`mitrious Irska | 1028 | 61 | 285, -604, 4 | - |
| Wolten Grafe | 1043 | 61 | -188, -552, 4 | 24 |
| Chesgard Sydwen | 1044 | 61 | -281, -494, 4 | - |
| Kasine Paegra | 1045 | 61 | -245, -476, 4 | - |
| Renic Losaren | 1046 | 61 | -149, -440, 7 | - |
| Jusean Evanesque | 1049 | 61 | 554, -123, 4 | 55 |
| Sollari Bekines | 1050 | 61 | 524, -157, 4 | - |
| Daenor Casthopur | 1053 | 61 | 282, -631, 3 | - |
| Kazlo Naedra | 1054 | 61 | 337, -632, 3 | 25 |
| Gahlith Wrannstad | 1055 | 61 | 314, -669, 4 | - |
| Basten Ghunret | 1056 | 61 | 361, -614, 4 | - |
| Unsar Koldhagon | 1057 | 61 | 286, -683, 3 | - |
| Esdia Moeba | 1058 | 61 | 287, -614, 4 | - |
| Mespha Tevalian | 1059 | 61 | 320, -663, 5 | - |
| Yestura Rhamrey | 1060 | 61 | 319, -591, 4 | - |
| Juegile Sohgohm | 1061 | 61 | 330, -644, 3 | - |
| Tinshen Brinth | 1062 | 61 | 301, -624, 4 | - |
| Brin Stolunger | 1063 | 61 | 81, -586, 32 | - |
| Grahan Rothkar | 1064 | 61 | -30, -465, -24 | - |
| Daedet Losaren | 1067 | 61 | -175, -543, 4 | - |
| Captain Tillin | 1068 | 61 | 37, -511, 32 | - |
| Gehna Solbenya | 1076 | 61 | -200, -427, 4 | - |
| Tabure Ahendle | 1088 | 61 | 65, -506, 5 | - |
| Nostahla Westfend | 1121 | 61 | 36, -102, 4 | 37 |
| Kinloc Flamepaw | 1122 | 61 | 308, -663, 5 | - |
| Joffrey Clay | 1123 | 61 | 546, -141, 4 | 54 |
| Belious Naliedin | 1125 | 61 | 509, -140, 4 | - |
| Vansted Rohenga | 1127 | 61 | -191, -448, 6 | - |
| Runethar Hamest | 1128 | 61 | -149, -519, 7 | - |
| Ebon Strongbear | 1130 | 61 | 75, -510, 32 | - |
| Ginleen Harltop | 1136 | 61 | 7, -439, 32 | 38 |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Mezzt | 1001 | 5 | 74, -83, 4 | - |
| Guard Jerith | 1002 | 7 | 406, -401, 4 | - |
| Guard Cyrillian | 1006 | 5 | 41, -116, 4 | - |
| Lieutenant Arathur | 1085 | 50 | 42, -86, 4 | 30 |
| Guard Beren | 1090 | 15 | -247, -145, 5 | 51 |
| Guard Corshin | 1091 | 10 | -199, -144, 5 | - |
| Guard Wenbie | 1147 | 6 | 77, -19, 6 | 42 |
| Guard Relam | 1148 | 5 | 553, -52, 4 | 43 |
| Guard Calik | 1149 | 9 | -251, -32, 6 | 44 |
| Guard Lasen | 1150 | 10 | 126, -653, 6 | 45 |
| Guard Kwint | 1151 | 8 | 76, -18, 4 | 46 |
| Guard Naret | 1152 | 5 | 183, -66, 4 | 47 |
| Guard Forbly | 1174 | 5 | 41, -117, 4 | - |
| Guard Dunix | 1181 | 6 | 406, -402, 4 | - |
| Guard Phaeton | 1189 | 5 | 74, -82, 4 | - |
| Guard Urius | 1200 | 7 | 77, -19, 6 | 42 |
| Guard Augos | 1306 | 5 | 183, -66, 3 | 47 |
| Guard Oleph | 1307 | 9 | 126, -653, 6 | 45 |
| Guard Perin | 1308 | 5 | 76, -18, 4 | 46 |
| Guard Quedal | 1309 | 10 | -251, -32, 6 | 44 |
| Guard Tyrak | 1310 | 5 | 553, -52, 4 | 43 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Behroe Dlexon | 1000 | 18 | 120, -119, 4 | 1 |
| Marlin Bizmite | 1003 | 25 | 12, 62, -16 | - |
| Xantomo Salmor | 1027 | 50 | 161, -444, 4 | - |
| Lord Mrallon | 1029 | 60 | -144, -454, 5 | - |
| Soulbinder Novalu | 1033 | 1 | 287, -469, 3 | - |
| Trumpy Irontoe | 1042 | 5 | -308, -260, 3 | 23 |
| Vicus Nonad | 1047 | 26 | 288, -285, 20 | - |
| Kazu Kolden | 1048 | 10 | 267, -178, 4 | - |
| Danaria Hollin | 1066 | 20 | -237, -9, 4 | 26 |
| Dionna | 1069 | 25 | 406, -345, 3 | - |
| Miles Gordy | 1070 | 10 | 267, -178, 4 | - |
| Klieb Torne | 1071 | 10 | -300, -258, 4 | - |
| Micc Koter | 1072 | 10 | -315, -267, 4 | - |
| Cras Snyder | 1073 | 10 | 267, -178, 4 | - |
| Bruno Barstomper | 1075 | 35 | -262, -229, 4 | - |
| Zamel | 1079 | 10 | 149, -394, 4 | - |
| Endric | 1080 | 10 | 363, -514, 4 | - |
| Gharin | 1081 | 5 | 465, -317, 3 | 29 |
| Indaria | 1082 | 5 | 312, -487, 4 | - |
| Ellisha | 1083 | 25 | 363, -110, 4 | - |
| Lylanthian | 1084 | 25 | 365, -117, 3 | - |
| Eracon Krengon | 1086 | 45 | 312, -447, 4 | - |
| Dun | 1087 | 45 | 304, -444, 4 | - |
| Raz The Rat Misk | 1089 | 5 | -344, 38, -13 | - |
| Madame Serena | 1092 | 10 | -38, -64, 4 | - |
| Hansl Bigroon | 1096 | 25 | 282, -352, 4 | 33 |
| Eve Marsinger | 1131 | 25 | 527, -123, 4 | - |
| Tralyn Marsinger | 1132 | 25 | 519, -123, 4 | - |
| Edvard Tommels | 1134 | 35 | 383, -496, 4 | 53 |
| Wylin Dodmil | 1137 | 35 | 78, -441, -24 | - |
| Gash Flockwalker | 1138 | 8 | 369, -86, 3 | 39 |
| Menkes Tabolet | 1142 | 14 | -324, -84, 5 | 40 |
| Den Magason | 1153 | 3 | 20, -48, 17 | 52 |
| Morty Prysmith | 1154 | 5 | -231, -277, 4 | - |
| Anehan Treol | 1158 | 23 | 120, -119, 4 | 1 |
| Faren | 1159 | 3 | -172, 120, 4 | - |
| Cassius Messus | 1160 | 19-21 | 517, -146, 3 | - |
| Talym Shoontar | 1166 | 14-16 | -231, -277, 4 | - |
| Dan Wallin | 1171 | 10 | 267, -178, 4 | - |
| Largon Welsh | 1177 | 25 | 12, 62, -16 | - |
| Lomarc | 1190 | 3 | 20, -48, 17 | 52 |
| Graeme Revall | 1199 | 10 | 267, -178, 4 | - |
| Lanhern Firepride | 1305 | 10 | -231, -277, 4 | - |
| Nindle Hogster | 1315 | 25 | 12, 62, -16 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| an investigator | mob | 1031 | 10-10 | 1 |
| a sewer rat | animal | 1145 | 1-3 | 1 |

## Do not render

campday (1025, race 127, body type 66), campnight (1026, race 127, body type 66), a barnacle (1178, race 127, body type 66), a broken bottle (1180, race 127, body type 66), Port Authority Officer (1194, race 127, body type 66), _ (1196, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Sea King | 50-50 | fixed | g222334: 368026 |  | 100 | 0.62 | 1200 | 49 | emulator data only, low |
| Golden Maiden | 50-50 | fixed | g222335: 368027 |  | 100 | 0.62 | 1200 | 49 | emulator data only, low |
| Marlin Bizmite | 25-25 | stationaryPlaceholder | g214560: 365077 | Largon Welsh 33, Nindle Hogster 33 | 34 | 0.21 | 1200 | - | emulator data only, low |
| Arthon Spiritsight | 30-30 | roamingPlaceholder | g1161: 347918 | Ian Silverbright 50 | 50 | 0.31 | 600 ± 30 | 27 | emulator data only, low |
| Kazu Kolden | 10-10 | stationaryPlaceholder | g1171: 347919 | Miles Gordy 14, Cras Snyder 14, Karl Verhey 14, Brian Willman 14, Dan Wallin 15, Graeme Revall 15 | 14 | 0.09 | 600 ± 30 | - | emulator data only, low |
| Miles Gordy | 10-10 | stationaryPlaceholder | g1171: 347919 | Kazu Kolden 14, Cras Snyder 14, Karl Verhey 14, Brian Willman 14, Dan Wallin 15, Graeme Revall 15 | 14 | 0.09 | 600 ± 30 | - | emulator data only, low |
| Cras Snyder | 10-10 | stationaryPlaceholder | g1171: 347919 | Kazu Kolden 14, Miles Gordy 14, Karl Verhey 14, Brian Willman 14, Dan Wallin 15, Graeme Revall 15 | 14 | 0.09 | 600 ± 30 | - | emulator data only, low |
| Tomas Zelnik | 35-35 | fixed | g1093: 347939 |  | 100 | 0.62 | 600 ± 30 | - | emulator data only, low |
| Karl Verhey | 10-10 | stationaryPlaceholder | g1171: 347919 | Kazu Kolden 14, Miles Gordy 14, Cras Snyder 14, Brian Willman 14, Dan Wallin 15, Graeme Revall 15 | 14 | 0.09 | 600 ± 30 | - | emulator data only, low |
| Brian Willman | 10-10 | stationaryPlaceholder | g1171: 347919 | Kazu Kolden 14, Miles Gordy 14, Cras Snyder 14, Karl Verhey 14, Dan Wallin 15, Graeme Revall 15 | 14 | 0.09 | 600 ± 30 | - | emulator data only, low |
| Morty Prysmith | 5-5 | stationaryPlaceholder | g214561: 365078 | Talym Shoontar 25 | 75 | 0.46 | 1200 | - | emulator data only, low |
| Ian Silverbright | 30-30 | roamingPlaceholder | g1161: 347918 | Arthon Spiritsight 50 | 50 | 0.31 | 600 ± 30 | 27 | emulator data only, low |
| Talym Shoontar | 14-16 | stationaryPlaceholder | g214561: 365078 | Morty Prysmith 75 | 25 | 0.15 | 1200 | - | emulator data only, low |
| Dan Wallin | 10-10 | stationaryPlaceholder | g1171: 347919 | Kazu Kolden 14, Miles Gordy 14, Cras Snyder 14, Karl Verhey 14, Brian Willman 14, Graeme Revall 15 | 15 | 0.09 | 600 ± 30 | - | emulator data only, low |
| Largon Welsh | 25-25 | stationaryPlaceholder | g214560: 365077 | Marlin Bizmite 34, Nindle Hogster 33 | 33 | 0.2 | 1200 | - | emulator data only, low |
| Graeme Revall | 10-10 | stationaryPlaceholder | g1171: 347919 | Kazu Kolden 14, Miles Gordy 14, Cras Snyder 14, Karl Verhey 14, Brian Willman 14, Dan Wallin 15 | 15 | 0.09 | 600 ± 30 | - | emulator data only, low |
| Lanhern Firepride | 10-10 | fixed | g214562: 365079 |  | 100 | 0.62 | 1200 | - | emulator data only, low |
| Guard Augos | 5-5 | fixed | g214564: 365081 |  | 100 | 0.62 | 1200 | 47 | emulator data only, low |
| Nindle Hogster | 25-25 | stationaryPlaceholder | g214560: 365077 | Marlin Bizmite 34, Largon Welsh 33 | 33 | 0.2 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: qeynos/#Riley_Shplots.lua:16 | Willie Garrote (1201) | -414, -11, -25 | 0 |
| takp-quests: qeynos/#Willie_Garrote.lua:18 | Donally Stultz (1197) | 55, -341, -16 | 0 |
| takp-quests: qeynos/an_investigator.lua:16 | Guard Sylus (1314) | -413, 50, -24 | 66 |
| takp-quests: qeynos/an_investigator.lua:19 | Guard Sylus (1182) | -246, 145, 3 | 64 |
| takp-quests: qeynos/an_investigator.lua:35 | Riley Shplots (1183) | -324, 200, 6 | 0 |
| takp-quests: qeynos/Captain_Tillin.lua:44 | Executioner (1202) | -412, 75, -24 | 62 |
| takp-quests: qeynos/Captain_Tillin.lua:54 | Raffel Minnmorn (1179) | -100, 222, 3 | 0 |
| takp-quests: qeynos/Grahan_Rothkar.lua:55 | a young lion (1005) | -520, -120, -24.5 | 0 |
| peq-quests: qeynos/#Riley_Shplots.lua:17 | Willie Garrote (1201) | -414, -11, -25 | 0 |
| peq-quests: qeynos/#Willie_Garrote.lua:19 | Donally Stultz (1197) | 55, -341, -16 | 0 |
| peq-quests: qeynos/an_investigator.lua:17 | Guard Sylus (1314) | -413, 50, -24 | 66 |
| peq-quests: qeynos/an_investigator.lua:20 | Guard Sylus (1182) | -246, 145, 3 | 64 |
| peq-quests: qeynos/an_investigator.lua:36 | Riley Shplots (1183) | -324, 200, 6 | 0 |
| peq-quests: qeynos/Captain_Tillin.lua:73 | Executioner (1202) | -412, 75, -24 | 62 |
| peq-quests: qeynos/Gash_Flockwalker.lua:6 | Raffel Minnmorn (1179) | -100, 222, 3 | 0 |
| peq-quests: qeynos/Grahan_Rothkar.lua:54 | unresolved (1303) | -520, -120, -24.5 | 0 |

## Conditions and clock

Condition 1 QeynosNight; Condition 2 QeynosDay; Condition 3 Sea_King; Condition 4 Golden_Maiden. Enable Day: hour 8, sets condition 2 to 1; Disable Day: hour 19, sets condition 2 to 0; Enable Night: hour 20, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0; EnableSea: hour 15, sets condition 3 to 1; DisableSea: hour 19, sets condition 3 to 0; EnableGolden: hour 19, sets condition 4 to 1; DisableGolden: hour 15, sets condition 4 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 51 | circular | after the last waypoint it goes to the first | 11 | 133 | none | 1 |
| 1 | oneWayRepop | despawns at the end and starts its respawn timer | 47 | 192 | none | 2 |
| 43 | circular | after the last waypoint it goes to the first | 55 | 254 | none | 2 |
| 42 | circular | after the last waypoint it goes to the first | 47 | 278 | none | 2 |
| 41 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 47 | circular | after the last waypoint it goes to the first | 64 | 194 | none | 2 |
| 45 | circular | after the last waypoint it goes to the first | 72 | 284 | none | 2 |
| 52 | oneWayRepop | despawns at the end and starts its respawn timer | 82 | 171 | none | 2 |
| 23 | circular | after the last waypoint it goes to the first | 24 | 140 | none | 1 |
| 24 | circular | after the last waypoint it goes to the first | 28 | 115 | none | 1 |
| 55 | circular | after the last waypoint it goes to the first | 8 | 57 | none | 1 |
| 25 | circular | after the last waypoint it goes to the first | 40 | 206 | none | 1 |
| 26 | circular | after the last waypoint it goes to the first | 46 | 206 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 22 | 31 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 89 | 101 | none | 1 |
| 30 | circular | after the last waypoint it goes to the first | 39 | 195 | none | 1 |
| 33 | circular | after the last waypoint it goes to the first | 40 | 201 | none | 1 |
| 34 | patrol | reverses at each end | 10 | 23 | none | 1 |
| 37 | circular | after the last waypoint it goes to the first | 40 | 250 | none | 1 |
| 54 | circular | after the last waypoint it goes to the first | 4 | 40 | none | 1 |
| 53 | circular | after the last waypoint it goes to the first | 49 | 200 | none | 1 |
| 38 | circular | after the last waypoint it goes to the first | 5 | 126 | none | 1 |
| 39 | circular | after the last waypoint it goes to the first | 55 | 176 | none | 1 |
| 40 | circular | after the last waypoint it goes to the first | 28 | 200 | none | 1 |
| 44 | circular | after the last waypoint it goes to the first | 66 | 280 | none | 2 |
| 46 | circular | after the last waypoint it goes to the first | 43 | 197 | none | 2 |
| 50 | circular | after the last waypoint it goes to the first | 15 | 100 | none | 1 |
| 49 | oneWayDepop | despawns at the end | 13 | 258 | 1, 2, 3, 4, 5, 6, 7, 8 and 5 more | 2 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
