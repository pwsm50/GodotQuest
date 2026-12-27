# Ak'Anon (`akanon`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 235 | 212 |
| Path grids | 37 (2451 waypoints) | 37 |
| Same place within 5 units | 202 | |
| Groups with several entries | 8 of 201 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 23 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 87, named 44, mob 38, trainer 27, questNpc 23, animal 8, guard 4, banker 2, invisibleTrigger 1, empty 1.

Respawn seconds in TAKP: 1200 (198), 360 (35), 270 (1), 7200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 233 of 235 TAKP points. The next best convention supports 15. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 233 have geometry overhead, and 235 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/akanon) (original date not shown, page edited by its current maintainer Aug 26th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Ak%27Anon) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Clockwork Merchant | 55013 | 40 | 2098, -410, -182 | - |
| Clockwork SmithXIII | 55021 | 40 | 2163, -539, -182 | - |
| Rylin Coil | 55027 | 30 | 1469, -189, -110 | - |
| Clockwork Merchant | 55079 | 40 | 2044, -411, -182 | - |
| a clockwork merchant | 55080 | 30 | 2083, -391, -182 | - |
| a clockwork merchant | 55097 | 40 | 733, 153, -26 | - |
| a clockwork alchemist | 55098 | 40 | 891, -300, -30 | - |
| a clockwork jeweler | 55100 | 40 | 1347, -951, -30 | - |
| a clockwork grocer | 55101 | 40 | 904, -283, -20 | - |
| a clockwork bowyer | 55102 | 40 | 1250, -878, -30 | - |
| a clockwork weaponsmith | 55104 | 40 | 1253, -714, -26 | - |
| a clockwork barkeep | 55105 | 40 | 1252, -945, -30 | - |
| a clockwork cobbler | 55106 | 40 | 1174, -758, -26 | - |
| a clockwork tanner | 55110 | 40 | 954, -36, -38; 977, -36, -38 | - |
| a clockwork rogue | 55114 | 40 | 1182, -557, -54 | - |
| a clockwork priest | 55115 | 40 | 1200, -550, -40 | - |
| Drekon Vebnebber | 55116 | 20 | 866, -474, -30 | - |
| a clockwork baker | 55140 | 35 | 886, -298, -20 | - |
| a clockwork armorer | 55141 | 40 | 1208, -713, -26 | - |
| a clockwork merchant | 55142 | 40 | 1170, -744, -26 | - |
| a clockwork potter | 55143 | 35 | 750, -172, -30 | - |
| a clockwork tailor | 55144 | 40 | 1314, -914, -30 | - |
| a clockwork brewmaster | 55147 | 40 | 1265, -923, -30 | - |
| a clockwork sketcher | 55148 | 40 | 762, -139, -14 | - |
| a clockwork miner | 55149 | 40 | 762, -154, -14 | - |
| Zenrel Ottonoggin | 55150 | 25 | 1313, -710, -26 | - |
| a clockwork banker | 55220 | 40 | 1348, -861, -30; 1348, -851, -30 | - |
| a clockwork merchant | 55301 | 30 | 1045, -1010, 30 | - |
| a clockwork merchant | 55302 | 30 | 1053, -1012, 30 | - |
| Clockwork Merchant | 55303 | 40 | 2111, -425, -182 | - |
| Clockwork Merchant | 55304 | 40 | 1102, -981, 30 | - |
| Clockwork Merchant | 55305 | 40 | 2112, -443, -182 | - |
| Clockwork Merchant | 55306 | 40 | 1108, -988, 30 | - |
| Clockwork Merchant | 55307 | 40 | 1108, -992, 30 | - |
| Clockwork Merchant | 55308 | 40 | 1120, -1039, 31 | - |
| Clockwork Merchant | 55309 | 40 | 1073, -1002, 30 | - |
| Clockwork Merchant | 55310 | 40 | 1107, -1022, 30 | - |
| Clockwork Merchant | 55311 | 40 | 1103, -1029, 30 | - |
| Clockwork Merchant | 55312 | 40 | 1099, -1032, 30 | - |
| Clockwork Merchant | 55313 | 40 | 1094, -1035, 30 | - |
| Clockwork Merchant | 55314 | 40 | 1090, -1030, 30 | - |
| Clockwork Merchant | 55315 | 40 | 1073, -1038, 30 | - |
| Clockwork Merchant | 55316 | 40 | 1050, -983, 30 | - |
| Clockwork Merchant | 55317 | 40 | 1055, -979, 30 | - |
| Clockwork Merchant | 55318 | 40 | 1060, -975, 30 | - |
| a clockwork merchant | 55319 | 30 | 1074, -1041, 30 | - |
| Clockwork Merchant | 55320 | 40 | 1221, -538, -40 | - |
| Clockwork Merchant | 55321 | 40 | 1221, -547, -40 | - |
| Clockwork Merchant | 55322 | 40 | 1240, -547, -40 | - |
| Clockwork Merchant | 55323 | 40 | 1240, -538, -40 | - |
| Clockwork Merchant | 55324 | 40 | 1182, -560, -40 | - |
| Clockwork Merchant | 55325 | 40 | 1199, -560, -40 | - |
| a clockwork merchant | 55326 | 40 | 484, -114, -26 | - |
| a clockwork merchant | 55327 | 40 | 1285, -885, -30 | - |
| a clockwork merchant | 55328 | 40 | 1265, -776, -26 | - |
| a clockwork merchant | 55329 | 40 | 2083, -370, -182 | - |
| Clockwork Merchant | 55330 | 40 | 2149, -373, -182 | - |
| Clockwork Merchant | 55331 | 40 | 2102, -398, -182 | - |
| Clockwork Merchant | 55332 | 40 | 2081, -395, -182 | - |
| Clockwork Merchant | 55333 | 40 | 1093, -975, 30 | - |
| a clockwork jeweler | 55351 | 40 | 1332, -916, -30 | - |
| a clockwork weaponsmith | 55353 | 40 | 1315, -883, -30 | - |
| a clockwork barkeep | 55355 | 40 | 1245, -945, -30 | - |
| a clockwork armorer | 55357 | 40 | 1210, -707, -26 | - |
| a clockwork tailor | 55359 | 40 | 963, -62, -22 | - |
| Clockwork Merchant | 55369 | 40 | 2101, -393, -182 | - |
| Clockwork Merchant | 55370 | 40 | 2081, -412, -182 | - |
| a clockwork armorer | 55371 | 40 | 1228, -705, -26 | - |
| a clockwork armorer | 55372 | 40 | 1223, -719, -26 | - |
| a clockwork armorer | 55373 | 35 | 1325, -739, -26 | - |
| a clockwork armorer | 55374 | 35 | 1221, -704, -26 | - |
| a clockwork jeweler | 55375 | 40 | 1348, -883, -30 | - |
| a clockwork merchant | 55376 | 30 | 1078, -1011, 30 | - |
| a clockwork merchant | 55377 | 40 | 2148, -443, -182 | - |
| a clockwork tailor | 55378 | 40 | 987, -51, -22 | - |
| a clockwork tailor | 55379 | 40 | 771, 172, -26 | - |
| a clockwork tailor | 55380 | 35 | 761, 146, -26 | - |
| a clockwork weaponsmith | 55381 | 40 | 1324, -748, -26 | - |
| a clockwork weaponsmith | 55382 | 40 | 1329, -761, -26 | - |
| a clockwork weaponsmith | 55383 | 40 | 1331, -706, -26 | - |
| Clockwork Merchant | 55385 | 40 | 2137, -359, -182 | - |
| Clockwork Merchant | 55386 | 40 | 2156, -366, -182 | - |
| Clockwork Merchant | 55387 | 40 | 2149, -355, -182 | - |
| Clockwork Merchant | 55388 | 40 | 1105, -983, 30 | - |
| a clockwork merchant | 55389 | 40 | 1328, -777, -26 | - |
| a clockwork merchant | 55390 | 40 | 1242, -774, -26 | - |
| a clockwork merchant | 55391 | 40 | 1285, -913, -30 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Welno Tanboots | 55008 | 61 | 1235, -580, -41 | - |
| Xalirilan Zarinokosalio | 55015 | 61 | 1081, -1038, 30 | - |
| Derthix Gibblix | 55020 | 61 | 2061, -453, -182 | - |
| Larkon Theardor | 55056 | 61 | 1029, -977, 31 | - |
| Narron Jenork | 55117 | 61 | 847, -440, -30 | - |
| Manik Compolten | 55118 | 61 | 902, -469, -30 | - |
| Velena Corgtec | 55119 | 61 | 2031, -594, -182 | - |
| Naygog Mitope | 55120 | 61 | 2108, -502, -182 | - |
| Rilgor Plegnog | 55121 | 61 | 2024, -578, -182 | - |
| Kaxon Frennor | 55122 | 61 | 2069, -508, -182 | - |
| Vaenor Husga | 55123 | 61 | 2022, -589, -182 | - |
| Evah Xokez | 55124 | 61 | 2100, -387, -182 | - |
| Dewis Caneal | 55125 | 61 | 2082, -387, -182 | - |
| Eonis Mournunder | 55126 | 61 | 2101, -406, -182 | - |
| Lobal Postugger | 55127 | 61 | 1169, -614, -54 | - |
| Useah Harnbock | 55129 | 61 | 1046, -1007, 30 | - |
| Tobon Starpyre | 55130 | 61 | 1049, -989, 30 | - |
| Nonnie Texaker | 55131 | 61 | 1076, -1009, 30 | - |
| Juline Urncaller | 55132 | 61 | 1096, -978, 30 | - |
| Tergon Brenclog | 55133 | 61 | 1082, -1033, 30 | - |
| Wuggan Azusphere | 55134 | 61 | 1108, -1025, 30 | - |
| Jarah Reskan | 55135 | 61 | 836, -468, -30 | - |
| Baxok Curhunter | 55136 | 61 | 848, -430, -30 | - |
| Digetha Chogaller | 55138 | 61 | 1183, -537, -40 | - |
| Iony Gredlong | 55139 | 61 | 1191, -576, -33 | - |
| Garret Zethkog | 55145 | 61 | 2147, -427, -182 | - |
| Lewis Reldnok | 55146 | 61 | 1231, -531, -38 | - |
| Welno Tanlonikan | 55347 | 61 | 1235, -580, -41 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Watchman Dool | 55042 | 35 | 788, -210, -54 | - |
| Watchman Qiz | 55058 | 35 | 827, -143, -70 | - |
| Watchman Hodl | 55059 | 35 | 827, -171, -70 | - |
| Watchman Lyl | 55069 | 35 | 812, -138, -70 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Silox Azrix | 55006 | 60 | 2009, -261, -194 | - |
| Clockwork VIIX | 55017 | 55 | 2027, -516, -182 | - |
| Glerbella Gibblix | 55022 | 35 | 2158, -581, -182 | - |
| Rebbie Romblerum | 55023 | 35 | 2162, -595, -182 | - |
| Mimtia Zethkog | 55024 | 35 | 2171, -591, -182 | - |
| Windlebeck Tobokog | 55025 | 35 | 2163, -595, -182 | - |
| Tilkzog Mournunder | 55026 | 35 | 2073, -453, -182 | - |
| Sanfyrd Featherhead | 55090 | 25 | 2020, -230, -194 | - |
| Kimble Nogflop | 55137 | 40 | 1336, -814, -62 | - |
| Zapho the Ancient | 55151 | 61 | 484, -125, -26 | - |
| Soulbinder Toglonoit | 55152 | 1 | 500, 38, -26 | - |
| Lyra Lyrestringer | 55155 | 25 | 1254, -769, -25 | - |
| Drigaz Grumblegrowl | 55157 | 34 | 1239, -914, -29 | - |
| Guide VI | 55176 | 28-32 | 230, 7, -26 | - |
| Guide IV | 55177 | 28-32 | 662, 144, -26 | - |
| Guide V | 55178 | 28-32 | 602, -373, -26 | - |
| Guide I | 55179 | 28-32 | 789, -384, -26 | - |
| Guide III | 55180 | 28-32 | 1310, -734, -26 | - |
| Guide II | 55181 | 28-32 | 1392, -524, -81 | - |
| Clockwork XXVIIC | 55185 | 42 | 1974, -242, -124 | 15 |
| Clockwork XIIC | 55196 | 42 | 1314, -379, -80 | - |
| Clockwork XXVIC | 55201 | 38 | 763, -174, -54 | - |
| Clockwork XVIIC | 55222 | 38 | 2045, -353, -180 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a decaying gnome skeleton | mob | 55007 | 1-1 | 17 |
| a rock spider | animal | 55012 | 2-2 | 15 |
| a mechanic | mob | 55218, 55361 | 23-27 | 10 |
| obsolete model | mob | 55002, 55003, 55004, 55005, 55225, 55363, 55364, 55365 | 1-3 | 9 |
| clockwork scrubber | mob | 55010, 55035, 55349 | 4-8 | 5 |
| a rock snake | animal | 55011 | 1-1 | 5 |
| clockwork cleaner | mob | 55014 | 8-10 | 2 |
| clockwork sweeper | mob | 55009 | 14-17 | 1 |
| a lesser minotaur | mob | 55081 | 9-11 | 1 |
| a tiger | animal | 55082 | 7-7 | 1 |
| a brown bear | animal | 55083 | 3-5 | 1 |
| a clockwork receptionist | mob | 55087 | 40-40 | 1 |
| a clockwork torturer | mob | 55089 | 40-40 | 1 |

## Do not render

_ (55334, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| King Akanon | 60-60 | fixed | g55000: 325071 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Silox Azrix | 60-60 | fixed (later era) | g55006: 325075 |  | 100 | 0 | 7200 | - | emulator data only, low |
| Zigg Flin | 25-25 | fixed | g55018: 325096 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XVIIA | 18-18 | fixed | g55039: 325170 |  | 100 | 0.47 | 1200 | 23 | emulator data only, low |
| Clockwork XXIVD | 34-34 | fixed | g55040: 325171 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XVIIIE | 32-32 | fixed | g55041: 325172 |  | 100 | 0.47 | 1200 | 14 | emulator data only, low |
| Clockwork XIIIB | 29-29 | fixed | g55043: 325173 |  | 100 | 0.47 | 1200 | 12 | emulator data only, low |
| Clockwork XVIIIB | 31-31 | fixed | g55046: 325176 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXIB | 31-31 | fixed | g55055: 325185 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork MX | 45-45 | fixed | g55057: 325074 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XIB | 30-30 | fixed | g55067: 325191 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XIVE | 28-28 | fixed | g55071: 325195 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XE | 32-32 | fixed | g55076: 325200 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XVE | 31-31 | fixed | g55077: 325201 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork IIZ | 30-30 | fixed | g55086: 325210 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Priest of Discord | 50-50 | fixed | g55158: 325302 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Cleaner X | 5-6 | roamingPlaceholder | g222135: 367940 | Duster V 33, Scrubber IV 34 | 33 | 0.16 | 270 | 2 | emulator data only, low |
| Duster V | 6-6 | roamingPlaceholder | g222135: 367940 | Cleaner X 33, Scrubber IV 34 | 33 | 0.16 | 270 | 2 | emulator data only, low |
| Red V | 3-5 | roamingPlaceholder | g222407: 368054 | obsolete model 5, obsolete model 5, obsolete model 5, obsolete model 5, obsolete model 15, obsolete model 15 and 2 more | 20 | 0.09 | 360 | 38 | emulator data only, low |
| Clockwork XIIE | 29-29 | fixed | g55171: 325179 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XIXA | 19-19 | fixed | g55172: 325180 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXIIB | 31-31 | fixed | g55186: 325169 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXIIIA | 9-9 | fixed | g55190: 325174 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXA | 19-19 | fixed | g55191: 325175 |  | 100 | 0.47 | 1200 | 11 | emulator data only, low |
| Clockwork XVIE | 32-32 | fixed | g55192: 325177 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXVIIB | 31-31 | fixed | g55193: 325083 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXVIIIB | 29-29 | fixed | g55194: 325163 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXIXB | 29-29 | fixed | g55195: 325084 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork IVB | 32-32 | fixed | g55197: 325182 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXVD | 37-37 | fixed | g55198: 325183 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXB | 28-28 | fixed | g55199: 325184 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXVA | 20-20 | fixed | g55200: 325188 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXIA | 7-11 | fixed | g55202: 325189 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XVIB | 31-31 | fixed | g55203: 325076 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XVIIB | 30-30 | fixed | g55204: 325077 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XVA | 21-21 | fixed | g55205: 325078 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XIIB | 32-32 | fixed | g55206: 325190 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXXD | 35-35 | fixed | g55207: 325192 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXE | 29-29 | fixed | g55208: 325194 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XVID | 37-37 | fixed | g55209: 325196 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XIE | 28-28 | fixed | g55210: 325197 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXID | 34-34 | fixed | g55211: 325198 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XVD | 35-35 | fixed | g55212: 325199 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork XXD | 34-34 | fixed | g55213: 325202 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork IIIZ | 29-32 | fixed | g55215: 325208 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Clockwork IZ | 31-32 | fixed | g55216: 325209 |  | 100 | 0.47 | 1200 | - | emulator data only, low |
| Scrubber IV | 8-11 | roamingPlaceholder | g222135: 367940 | Cleaner X 33, Duster V 33 | 34 | 0.16 | 270 | 2 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: akanon/Clockwork_IVB.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_IVB.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_IVB.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_MX.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_MX.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_MX.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIB.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIB.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIB.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIIB.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIIB.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIIB.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIIC.lua:5 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIIC.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIIC.lua:9 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIIIB.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIIIB.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIIIB.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIXA.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIXA.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XIXA.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVA.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVA.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVA.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIB.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIB.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIB.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIIA.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIIA.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIIA.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIIB.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIIB.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIIB.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIIC.lua:5 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIIC.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIIC.lua:9 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIIIB.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIIIB.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XVIIIB.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXA.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXA.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXA.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXB.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXB.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXB.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIA.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIA.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIA.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIB.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIB.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIB.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIIB.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIIB.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIIB.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIIIA.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIIIA.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIIIA.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIXB.lua:4 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIXB.lua:7 | Clockwork MM (55392) | ?, ?, ? | 0 |
| takp-quests: akanon/Clockwork_XXIXB.lua:8 | Clockwork MM (55392) | ?, ?, ? | 0 |

16 more are in checks.json.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 4 | circular | after the last waypoint it goes to the first | 24 | 110 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 149 | 165 | none | 1 |
| 32 | circular | after the last waypoint it goes to the first | 19 | 76 | none | 1 |
| 33 | circular | after the last waypoint it goes to the first | 12 | 79 | none | 1 |
| 34 | circular | after the last waypoint it goes to the first | 30 | 166 | none | 1 |
| 31 | circular | after the last waypoint it goes to the first | 40 | 41 | none | 1 |
| 35 | circular | after the last waypoint it goes to the first | 10 | 96 | none | 1 |
| 36 | circular | after the last waypoint it goes to the first | 3 | 52 | none | 1 |
| 37 | circular | after the last waypoint it goes to the first | 17 | 62 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 7 | 39 | none | 1 |
| 26 | circular | after the last waypoint it goes to the first | 16 | 121 | none | 2 |
| 6 | circular | after the last waypoint it goes to the first | 12 | 86 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 11 | 112 | none | 2 |
| 7 | circular | after the last waypoint it goes to the first | 20 | 80 | none | 1 |
| 28 | circular | after the last waypoint it goes to the first | 9 | 163 | none | 1 |
| 18 | circular | after the last waypoint it goes to the first | 6 | 141 | none | 1 |
| 19 | circular | after the last waypoint it goes to the first | 10 | 53 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 13 | 78 | none | 1 |
| 20 | circular | after the last waypoint it goes to the first | 41 | 91 | none | 1 |
| 30 | circular | after the last waypoint it goes to the first | 15 | 65 | none | 1 |
| 21 | circular | after the last waypoint it goes to the first | 25 | 76 | none | 1 |
| 22 | circular | after the last waypoint it goes to the first | 39 | 97 | none | 1 |
| 24 | circular | after the last waypoint it goes to the first | 229 | 165 | none | 1 |
| 25 | circular | after the last waypoint it goes to the first | 220 | 398 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 329 | 185 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 299 | 177 | none | 1 |
| 16 | circular | after the last waypoint it goes to the first | 239 | 406 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 336 | 342 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 56 | 69 | none | 1 |
| 23 | circular | after the last waypoint it goes to the first | 20 | 102 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 38 | 64 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 43 | 110 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 24 | 320 | none | 1 |
| 9 | random | picks any other waypoint | 9 | 21 | none | 1 |
| 8 | random | picks any other waypoint | 9 | 24 | none | 1 |
| 2 | oneWayRepop | despawns at the end and starts its respawn timer | 70 | 298 | none | 1 |
| 38 | patrol | reverses at each end | 2 | 120 | none | 1 |

## Problems found

missingGroup 1, weightSum 2, missingGrid 1, floorMismatch 3. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
