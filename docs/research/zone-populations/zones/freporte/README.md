# East Freeport (`freporte`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 161 | 182 |
| Path grids | 28 (488 waypoints) | 16 |
| Same place within 5 units | 119 | |
| Groups with several entries | 7 of 136 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 12 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 51, questNpc 23, trainer 22, guard 20, mob 17, animal 14, named 12, invisibleTrigger 2.

Respawn seconds in TAKP: 640 (104), 360 (49), 1200 (2), 360 ± 30 (2), 640 ± 15 (2), 640 ± 30 (1), 3600 ± 180 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 158 of 161 TAKP points. The next best convention supports 57. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

4 points are in water, 100 have geometry overhead, and 112 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/freeport) (original date not shown, page edited by its current maintainer Aug 25th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/East_Freeport) zone page timer: 24:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 24:00, and warns that it is unreliable. TAKP's most common timer is 640 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Lunce Nasin | 10011 | 20 | -232, -862, -38 | - |
| Tagus Wunne | 10030 | 45 | -100, -255, -94 | - |
| Sermio Capret | 10031 | 45 | -67, -257, -94 | - |
| Itzia Vunpe | 10032 | 45 | -159, -254, -107 | - |
| Ainla Yurimar | 10033 | 45 | -159, -271, -107 | - |
| Hundle Quatvel | 10034 | 45 | -186, -232, -108 | - |
| Peku Croxe | 10035 | 45 | -203, -243, -108 | - |
| Mika Fugas | 10036 | 45 | -198, -266, -108 | - |
| Innkeep Paggie | 10042 | 45 | -6, -231, -52 | - |
| Innkeep Rastle | 10043 | 45 | -21, -284, -52 | - |
| Jenna Smith | 10046 | 45 | -165, -170, -66 | - |
| Klan Smith | 10047 | 45 | -183, -163, -80 | - |
| Gord Smith | 10048 | 45 | -183, -137, -80 | - |
| Lynda Tapper | 10049 | 45 | -295, -212, -66 | - |
| Nesin Tapper | 10051 | 20 | -279, -204, -80 | - |
| Harg Tonicka | 10052 | 25 | -40, -492, -52 | - |
| Tohsan Hallard | 10053 | 45 | -85, -456, -52 | - |
| Innkeep Nasumi | 10058 | 45 | -76, -719, -52 | - |
| Innkeep Hunter | 10059 | 45 | -76, -698, -52 | - |
| Jaleel Hoglomp | 10061 | 45 | 44, -745, -51 | - |
| Winda Lylil | 10062 | 20 | 44, -728, -51 | - |
| Tanlok Harson | 10065 | 45 | 87, -849, -38 | - |
| Iseba Gargurd | 10066 | 45 | 61, -881, -52 | - |
| Tarker Gargurd | 10067 | 45 | 61, -889, -52 | - |
| Sissin Tanner | 10068 | 45 | 44, -549, -38 | - |
| Sanhan Tanner | 10069 | 45 | 72, -567, -52 | - |
| Winsa Tanner | 10070 | 45 | 38, -538, -52 | - |
| Winlar Tanner | 10071 | 45 | 38, -560, -52 | - |
| Ston O`Donner | 10072 | 45 | 101, -416, -38 | - |
| Myrissa O`Donner | 10073 | 45 | 83, -434, -52 | - |
| Slan ODonner | 10074 | 45 | 76, -334, -52 | - |
| Monita O`Donner | 10075 | 45 | 106, -377, -52 | - |
| Cloud Alemaker | 10076 | 45 | 116, -266, -24 | - |
| Tislan | 10077 | 45 | 134, -297, -52 | - |
| River Alemaker | 10078 | 45 | 127, -269, -52 | - |
| Sun Alemaker | 10079 | 45 | 127, -253, -52 | - |
| Valentin Fireheart | 10080 | 45 | 54, -166, -38 | - |
| Ikthar Fireheart | 10081 | 45 | 42, -200, -52 | - |
| Sir Ranlon | 10082 | 45 | 63, -216, -52 | - |
| Kif | 10083 | 45 | 42, -182, -52 | - |
| Jillian Dayson | 10086 | 45 | 158, -370, -52 | - |
| Issilyn Ristan | 10087 | 45 | 72, -213, -52 | - |
| Celanie Xtoria | 10088 | 30 | -204, -311, -108 | - |
| Banor Raglesin | 10089 | 28 | -225, -231, -108 | - |
| Prasen Rusgor | 10090 | 24 | -63, -274, -94 | - |
| Tenni Kohern | 10104 | 47 | -222, -885, -10 | - |
| Daria Smith | 10131 | 45 | 46, -225, -38 | - |
| Gregor Nasin | 10171 | 20 | -237, -834, -52 | - |
| Henna Treghost | 10172 | 18-22 | -256, -864, -52 | - |
| Rolfic Gohar | 10184 | 30 | -189, -277, -80 | - |
| Roghur Muleson | 10190 | 45 | -24, -492, -67 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Thuzin Kaver | 10091 | 61 | -39, -188, -94 | - |
| Mheno Raveus | 10092 | 61 | -237, -235, -108 | - |
| Xelha Nevagon | 10093 | 61 | -167, -234, -108 | - |
| Opal Darkbriar | 10094 | 61 | -59, -184, -95 | - |
| Zhem Xecia | 10095 | 61 | -64, -217, -94 | - |
| Brek Stolrus | 10096 | 61 | -67, -174, -94 | - |
| Vesagar Nekio | 10097 | 61 | -175, -229, -108 | - |
| Venox Tarkog | 10098 | 61 | -17, -197, -94 | - |
| Gunex Eklar | 10099 | 61 | -72, -206, -94 | - |
| Raltur Caliskon | 10100 | 61 | -17, -249, -94 | - |
| Netuk Phenzon | 10101 | 61 | -72, -286, -94 | - |
| Pietro Zarn | 10102 | 61 | -206, -302, -108 | - |
| Nestral TGaza | 10105 | 61 | -193, -835, -95 | - |
| Beur Tenlah | 10106 | 61 | -331, -835, -109 | - |
| Harkin Duskfoot | 10107 | 61 | -334, -837, -111 | - |
| Elisi Nasin | 10108 | 61 | -328, -860, -108 | - |
| Brutol Rhaksen | 10118 | 61 | -21, -230, -93 | - |
| Nexvok Thirod | 10119 | 61 | -50, -247, -94 | - |
| Konious Eranon | 10120 | 61 | -25, -260, -94 | - |
| Heneva Jexsped | 10121 | 61 | -41, -263, -94 | - |
| Marv Orilis | 10124 | 61 | -246, -248, -108 | - |
| Caskin Marsheart | 10152 | 61 | -230, -872, -52 | - |
| Tovan Tenlah | 10154 | 61 | -182, -845, -94 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Hirazen | 10015 | 40 | 153, -650, -52 | 25 |
| Guard Zeph | 10018 | 37 | 129, -634, -52 | - |
| Guard Xyxax | 10020 | 30 | 132, -722, -52 | - |
| Guard Yandellen | 10022 | 30 | 157, -812, -52 | - |
| Guard Goemin | 10024 | 36 | -254, -688, -52 | 27 |
| Guard Zintrin | 10027 | 37 | 384, -315, -24 | - |
| Guard Wytiffin | 10054 | 50 | -143, -697, -52 | - |
| Guard Ullindin | 10055 | 50 | -143, -672, -52 | - |
| Guard Topplo | 10056 | 50 | -351, -701, -52 | - |
| Guard Sheg | 10057 | 50 | -351, -670, -52 | - |
| Guard Fentallin | 10084 | 16 | 181, -616, -52 | 26 |
| Guard Nekropo | 10085 | 35 | -53, -371, -52 | 24 |
| Guard Ranlan | 10103 | 48 | -279, -223, -80 | 21 |
| Guard Drake | 10110 | 30 | 0, -744, -52 | - |
| Guard Orpheen | 10142 | 28 | 129, -609, -52 | - |
| Guard Quallith | 10143 | 36 | 137, -812, -52 | - |
| Guard Dreikin | 10148 | 31 | 114, -356, -52 | 22 |
| Guard Nlool | 10151 | 29 | 32, -737, -52 | - |
| Guard Popal | 10168 | 36 | 158, -720, -52 | - |
| Guard Bittmin | 10174 | 27 | -13, -746, -52 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Imxil Tbrow | 10012 | 10 | -210, -884, -51 | - |
| Olunea Miltin | 10016 | 8 | -1, -1041, -52 | - |
| Palatos Kynarn | 10112 | 22 | -287, -214, -80 | - |
| Fabian | 10114 | 25 | 14, -748, -49 | - |
| Wenden Blackhammer | 10116 | 50 | -210, -563, -53 | - |
| Kargek Redblade | 10117 | 50 | -238, -566, -52 | - |
| Gren Frikniller | 10122 | 14 | -326, -865, -110 | - |
| Quan Nektogo | 10125 | 30 | -174, -302, -80 | - |
| Jerra Renlock | 10126 | 30 | -304, -335, -52 | - |
| Grendig | 10127 | 12 | -12, -676, -39 | - |
| Rigg Nostra | 10128 | 15 | -467, -182, -52 | - |
| Verona Rankin | 10129 | 35 | -283, -892, -109 | - |
| Jheron Felkis | 10130 | 50 | 67, -470, -24 | - |
| Bronto Thudfoot | 10135 | 30 | -226, -824, -54 | - |
| Lenka Stoutheart | 10136 | 35 | -226, -819, -52 | - |
| Trolon Lightleer | 10141 | 15 | -230, -872, -52 | - |
| Zenita DRin | 10153 | 8-10 | -285, -453, -81 | - |
| Lozani | 10156 | 30 | -235, -854, -54 | - |
| Tykar Renlin | 10157 | 19-21 | -235, -854, -54 | - |
| Branis Noolright | 10158 | 20 | -230, -872, -52 | - |
| Biggle Limbokker | 10160 | 19-21 | -235, -854, -54 | - |
| Plnorrick Spinecracker | 10163 | 30 | -235, -854, -54 | - |
| Palana Willin | 10165 | 25 | -230, -872, -52 | - |
| Brunar Rankin | 10173 | 8-12 | -189, -961, -63 | 28 |
| Jyle Windshot | 10175 | 3-5 | -205, -881, -38 | - |
| Giz Dinree | 10177 | 13-17 | -360, -1099, -66 | - |
| Talym Shoontar | 10182 | 14-16 | -210, -884, -51 | - |
| Saxarivza Zexus | 10185 | 40 | -92, -174, -95 | - |
| Tlin Bowfright | 10186 | 30 | -235, -854, -54 | - |
| Soulbinder Grunson | 10191 | 1 | -34, -649, -51 | - |
| Lyda Nasin | 10193 | 2-4 | -232, -862, -38 | - |
| Groflah Steadirt | 10195 | 20 | -210, -884, -51 | - |
| Sir Edwin Motte | 10199 | 33 | -210, -884, -51 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a large rat | animal | 10005 | 1-1 | 19 |
| a deathfist pawn | mob | 10002 | 1-2 | 13 |
| a wolf | animal | 10010 | 3-5 | 13 |
| a stonesnake | mob | 10134 | 1-1 | 13 |
| a bat | animal | 10001 | 1-1 | 9 |
| a decaying skeleton | mob | 10004 | 1-1 | 4 |
| a fire beetle | animal | 10006 | 2-2 | 4 |
| orc centurion | mob | 10166 | 3-6 | 3 |
| a shark | animal | 10167 | 3-5 | 1 |

## Do not render

water lily (10188, race 127, body type 66), Freeport Harbormaster (10192, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Stormbreaker | 50-50 | fixed | g222306: 368009 |  | 100 | 0.67 | 1200 | 23 | emulator data only, low |
| SirensBane | 50-50 | fixed | g222307: 368010 |  | 100 | 0.67 | 1200 | 23 | emulator data only, low |
| Orc Centurion | 3-6 | roamingPlaceholder | g10134: 332326, 332361, 332363 | a deathfist pawn 25, Deathfist Pawn 15, Orc Apprentice 15, a wolf 5, a stonesnake 50, orc centurion 25 | 15 | 0.3 | 360 | 4, 12, 17 | emulator data only, low |
| Deathfist Pawn | 1-2 | roamingPlaceholder | g10134: 332326, 332361, 332363 | Orc Centurion 15, a deathfist pawn 25, Orc Apprentice 15, a wolf 5, a stonesnake 50, orc centurion 25 | 15 | 0.3 | 360 | 4, 12, 17 | emulator data only, low |
| Deathfist Pawn | 1-2 | roamingPlaceholder | g10005: 332330, 332331, 332337 and 7 more | a deathfist pawn 35, a large rat 35, a wolf 5, a stonesnake 30 | 30 | 2.01 | 360 | 1, 6, 8, 15, 16, 17, 18, 19, 20, 4 | emulator data only, low |
| Orc Apprentice | 1-3 | roamingPlaceholder | g10134: 332326, 332361, 332363 | Orc Centurion 15, a deathfist pawn 25, Deathfist Pawn 15, a wolf 5, a stonesnake 50, orc centurion 25 | 15 | 0.3 | 360 | 4, 12, 17 | emulator data only, low |
| Scar | 18-18 | fixed | g10009: 332355 |  | 100 | 0.67 | 640 | - | emulator data only, low |
| Imxil Tbrow | 10-10 | stationaryPlaceholder | g10182: 332360 | Talym Shoontar 30, Groflah Steadirt 10, Sir Edwin Motte 30 | 30 | 0.2 | 640 | - | emulator data only, low |
| Tarn Bearcrusher | 35-35 | fixed | g10044: 332377 |  | 100 | 0.67 | 640 | - | emulator data only, low |
| Canlan Talespinner | 15-15 | fixed | g10050: 332383 |  | 100 | 0.67 | 640 | - | emulator data only, low |
| Runthar | 30-30 | fixed | g10060: 332394 |  | 100 | 0.67 | 640 | - | emulator data only, low |
| Priest of Discord | 50-50 | fixed | g10132: 332479 |  | 100 | 0.67 | 640 | - | emulator data only, low |
| Bait Masterson | 25-25 | stationaryPlaceholder | g10177: 332358 | Giz Dinree 100 | 1-4h: 0; 5-18h: 100; 19-24h: 0 |  | 640 ± 15 | - | emulator data only, low |
| Trolon Lightleer | 15-15 | stationaryPlaceholder | g10165: 332329 | Caskin Marsheart 25, Branis Noolright 25, Palana Willin 25 | 25 | 0.17 | 640 ± 15 | - | emulator data only, low |
| Jak Sindin | 6-6 | fixed | g10150: 332378 |  | 100 | 0.67 | 640 | - | emulator data only, low |
| Lozani | 30-30 | stationaryPlaceholder | g214598: 365112 | Tykar Renlin 20, Biggle Limbokker 20, Plnorrick Spinecracker 20, Tlin Bowfright 20 | 20 | 0.13 | 640 | - | emulator data only, low |
| Tykar Renlin | 19-21 | stationaryPlaceholder | g214598: 365112 | Lozani 20, Biggle Limbokker 20, Plnorrick Spinecracker 20, Tlin Bowfright 20 | 20 | 0.13 | 640 | - | emulator data only, low |
| Branis Noolright | 20-20 | stationaryPlaceholder | g10165: 332329 | Trolon Lightleer 25, Caskin Marsheart 25, Palana Willin 25 | 25 | 0.17 | 640 ± 15 | - | emulator data only, low |
| Biggle Limbokker | 19-21 | stationaryPlaceholder | g214598: 365112 | Lozani 20, Tykar Renlin 20, Plnorrick Spinecracker 20, Tlin Bowfright 20 | 20 | 0.13 | 640 | - | emulator data only, low |
| Lydl the Great | 2-4 | fixed | g222522: 368132 |  | 100 | 0.67 | 3600 ± 180 | - | emulator data only, low |
| Plnorrick Spinecracker | 30-30 | stationaryPlaceholder | g214598: 365112 | Lozani 20, Tykar Renlin 20, Biggle Limbokker 20, Tlin Bowfright 20 | 20 | 0.13 | 640 | - | emulator data only, low |
| Palana Willin | 25-25 | stationaryPlaceholder | g10165: 332329 | Trolon Lightleer 25, Caskin Marsheart 25, Branis Noolright 25 | 25 | 0.17 | 640 ± 15 | - | emulator data only, low |
| orc centurion | 3-6 | roamingPlaceholder (later era) | g10134: 332326, 332361, 332363 | Orc Centurion 15, a deathfist pawn 25, Deathfist Pawn 15, Orc Apprentice 15, a wolf 5, a stonesnake 50 | 16.67 | 0.34 | 360 | 4, 12, 17 | emulator data only, low |
| Rin Distlemor | 4-6 | fixed | g10170: 332419 |  | 100 | 0.67 | 640 | - | emulator data only, low |
| Swiftfingers | 15-17 | fixed | g214600: 365113 |  | 100 | 0.67 | 640 | - | emulator data only, low |
| Giz Dinree | 13-17 | stationaryPlaceholder | g10177: 332358 | Bait Masterson 100 | 1-4h: 100; 5-18h: 0; 19-24h: 100 |  | 640 ± 15 | - | emulator data only, low |
| Talym Shoontar | 14-16 | stationaryPlaceholder | g10182: 332360 | Imxil Tbrow 30, Groflah Steadirt 10, Sir Edwin Motte 30 | 30 | 0.2 | 640 | - | emulator data only, low |
| Tlin Bowfright | 30-30 | stationaryPlaceholder | g214598: 365112 | Lozani 20, Tykar Renlin 20, Biggle Limbokker 20, Plnorrick Spinecracker 20 | 20 | 0.13 | 640 | - | emulator data only, low |
| Groflah Steadirt | 20-20 | stationaryPlaceholder | g10182: 332360 | Imxil Tbrow 30, Talym Shoontar 30, Sir Edwin Motte 30 | 10 | 0.07 | 640 | - | emulator data only, low |
| Sir Edwin Motte | 33-33 | stationaryPlaceholder | g10182: 332360 | Imxil Tbrow 30, Talym Shoontar 30, Groflah Steadirt 10 | 30 | 0.2 | 640 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: freporte/Groflah_Steadirt.lua:22 | Laken Boorheez (10003) | -920, -210, -52.1 | 0 |
| takp-quests: freporte/Rigg_Nostra.lua:17 | Orc Centurion (10000) | -144, -456, -52 | 0 |
| peq-quests: freporte/Rigg_Nostra.lua:19 | Orc Centurion (10000) | -144, -456, -52 | 0 |

## Conditions and clock

Condition 1 BarFreeportNight; Condition 2 BarFreeportDay; Condition 3 Stormbreaker; Condition 4 SirensBane. Enable Day: hour 9, sets condition 2 to 1; Disable Day: hour 23, sets condition 2 to 0; Enable Night: hour 23, sets condition 1 to 1; Disable Night: hour 9, sets condition 1 to 0; EnableStorm: hour 19, sets condition 3 to 1; DisableStorm: hour 15, sets condition 3 to 0; EnableSirens: hour 15, sets condition 4 to 1; DisableSirens: hour 19, sets condition 4 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 25 | circular | after the last waypoint it goes to the first | 44 | 166 | none | 1 |
| 4 | random | picks any other waypoint | 14 | 420 | none | 3 |
| 28 | circular | after the last waypoint it goes to the first | 60 | 234 | none | 1 |
| 11 | random | picks any other waypoint | 13 | 361 | none | 1 |
| 1 | random | picks any other waypoint | 13 | 657 | none | 2 |
| 6 | random | picks any other waypoint | 10 | 288 | none | 1 |
| 12 | random | picks any other waypoint | 10 | 470 | none | 2 |
| 5 | random | picks any other waypoint | 13 | 572 | none | 2 |
| 2 | random | picks any other waypoint | 10 | 311 | none | 1 |
| 3 | random | picks any other waypoint | 12 | 369 | none | 1 |
| 8 | random | picks any other waypoint | 13 | 271 | none | 1 |
| 13 | random | picks any other waypoint | 10 | 334 | none | 2 |
| 15 | random | picks any other waypoint | 13 | 343 | none | 2 |
| 16 | random | picks any other waypoint | 12 | 334 | none | 1 |
| 7 | random | picks any other waypoint | 13 | 334 | none | 2 |
| 17 | random | picks any other waypoint | 15 | 319 | none | 2 |
| 9 | random | picks any other waypoint | 13 | 452 | none | 1 |
| 10 | random | picks any other waypoint | 12 | 467 | none | 1 |
| 20 | random | picks any other waypoint | 14 | 373 | none | 2 |
| 18 | random | picks any other waypoint | 11 | 427 | none | 1 |
| 19 | random | picks any other waypoint | 14 | 272 | none | 1 |
| 14 | random | picks any other waypoint | 12 | 352 | none | 1 |
| 22 | circular | after the last waypoint it goes to the first | 25 | 166 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 34 | 280 | none | 1 |
| 26 | circular | after the last waypoint it goes to the first | 29 | 293 | none | 1 |
| 24 | circular | after the last waypoint it goes to the first | 26 | 188 | none | 1 |
| 21 | circular | after the last waypoint it goes to the first | 13 | 131 | none | 1 |
| 23 | oneWayDepop | despawns at the end | 10 | 424 | 1, 2, 3, 4, 5, 6, 7, 8 and 2 more | 2 |

## Problems found

weightSum 2. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
