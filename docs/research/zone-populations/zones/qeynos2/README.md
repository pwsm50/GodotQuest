# North Qeynos (`qeynos2`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 184 | 149 |
| Path grids | 30 (844 waypoints) | 84 |
| Same place within 5 units | 91 | |
| Groups with several entries | 12 of 106 | |
| Linked pools | 1 | not in export |
| Points gated to a later expansion | 11 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 60, merchant 26, invisibleTrigger 22, trainer 20, questNpc 19, guard 18, named 17, mob 2.

Respawn seconds in TAKP: 600 ± 30 (90), 36 ± 30 (47), 600 (11), 360 ± 30 (10), 1440 ± 30 (9), 1440 (8), 1200 (4), 300 (2), 180 (1), 9000 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 184 of 184 TAKP points. The next best convention supports 111. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

2 points are in water, 184 have geometry overhead, and 184 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/qeynos.html) (text 06/18/02, map 12/23/01). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/North_Qeynos) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 600 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Tyokan Mekase | 2004 | 25 | -160, -145, 4 | - |
| Nerissa Clothspinner | 2036 | 15 | 83, 347, 4 | 77 |
| Balhallia | 2044 | 45 | -131, -748, -10 | - |
| Ladia Qursii | 2045 | 45 | -227, -239, 4 | - |
| Enpero Mesog | 2046 | 45 | -220, -227, 4 | - |
| Mellisa Purgor | 2047 | 45 | -160, -130, 4 | - |
| Kragie Rolana | 2048 | 45 | -143, -124, 4 | - |
| Henlom Visrek | 2054 | 34 | -136, -120, 4 | - |
| Berane Constarg | 2055 | 38 | -160, -160, 4 | - |
| Tubal Weaver | 2062 | 14 | 217, 94, 4 | 82 |
| Crow | 2063 | 47 | 91, 358, 4 | - |
| Rodgar the Tall | 2064 | 45 | -88, -6, 18 | - |
| Gerault Takenmaul | 2065 | 45 | -63, 19, 4 | - |
| Tanlyn Galliway | 2066 | 45 | 125, 204, 4 | - |
| Sneed Galliway | 2067 | 45 | 132, 243, 4 | - |
| Svena Ironforge | 2068 | 18 | 60, 34, 4 | - |
| Ziska Ironforge | 2069 | 7 | 59, 52, 4 | - |
| Dren Ironforge | 2070 | 11 | 20, 50, 4 | - |
| Rendallen Ironforge | 2071 | 25 | 50, 86, 4 | - |
| Pelshia Thuxpire | 2073 | 23 | 69, 160, -29 | - |
| Shenro Kazpur | 2076 | 27 | 257, 302, 18 | - |
| Ania Klephia | 2082 | 45 | 115, 359, 4 | - |
| Sabnie Blagard | 2083 | 10 | 82, 368, 3 | 86 |
| Ghil Starn | 2084 | 37 | 158, 196, -29 | 87 |
| Connie Link | 2098 | 45 | -22, 24, 4 | - |
| Whysia Flock | 2111 | 25 | -160, -145, 4 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Kane Bayle | 2006 | 61 | 270, 202, 4 | - |
| Renux Herkanor | 2033 | 61 | 18, 160, -30 | 107 |
| Filian Weagleross | 2042 | 61 | -108, -678, -10 | - |
| Davloran Girionlis | 2043 | 61 | -227, -424, 24 | - |
| Reldin Harkolis | 2056 | 61 | 140, 206, -29 | - |
| Suuspa Clanim | 2058 | 61 | -142, -700, -11 | - |
| Roesager Thusten | 2059 | 61 | -127, -115, 4 | - |
| Knargon Lanenda | 2072 | 61 | 73, 185, -29 | 84 |
| Hanns Krieghor | 2074 | 61 | 31, 149, -27 | - |
| Phin Esrinap | 2075 | 61 | 261, 275, 18 | - |
| LuSun | 2077 | 61 | 342, 301, 4 | - |
| Priestess Jahnda | 2078 | 61 | -58, -677, -10 | - |
| Zannsin Resdinet | 2085 | 61 | 144, 163, -29 | 106 |
| Seta Bakindo | 2086 | 61 | 257, 313, 18 | - |
| Togahn Sorast | 2087 | 61 | 290, 393, 4 | 88 |
| Nomsoe Jusagta | 2088 | 61 | -232, -260, 4 | - |
| Tonmerk Plorsin | 2089 | 61 | -155, -692, -11 | - |
| Priestess Caulria | 2090 | 61 | -132, -603, -10 | - |
| Camlend Serbold | 2092 | 61 | -205, -676, -10 | - |
| Astaed Wemor | 2100 | 61 | -174, -470, 34 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Hewet | 2007 | 10 | 364, 200, 2 | 3 |
| Guard Rashik | 2008 | 10 | 217, 136, 3 | 4 |
| Guard Wefnin | 2012 | 35 | -82, 37, 4 | - |
| Guard Drath | 2013 | 15 | 309, 165, 48 | - |
| Guard Buce | 2016 | 10 | 155, 304, 2 | 7 |
| Lieutenant Dagarok | 2020 | 50 | 165, 254, 3 | 30 |
| Guard Weleth | 2079 | 13 | 217, 207, 4 | 85 |
| Guard Elron | 2080 | 35 | 290, 56, 48 | - |
| Guard Gehnus | 2093 | 50 | 311, 130, 4 | - |
| Guard Hezlan | 2094 | 50 | 310, 101, 4 | - |
| Guard Obyn | 2106 | 8 | 251, 65, 4 | - |
| Guard Treitan | 2110 | 35 | 270, 202, 4 | - |
| Guard Imkar | 2113 | 5 | 155, 304, 2 | 7 |
| Guard Vaskif | 2115 | 10 | 309, 165, 48 | - |
| Guard Furithane | 2116 | 8 | 251, 65, 4 | - |
| Guard Deregan | 2117 | 10 | -82, 37, 4 | - |
| Guard Erabb | 2120 | 5 | 165, 254, 3 | 30 |
| Guard Aerryn | 2121 | 5 | -128, -36, 2 | 5 |
| Guard Liben | 2122 | 5 | 364, 200, 2 | 3 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Quinon Hulleaf | 2027 | 21 | 304, 127, 48 | - |
| Jracol Brestiage | 2029 | 12 | 1271, -1020, 3 | 109 |
| Tomer Instogle | 2030 | 1 | 907, 724, 4 | 75 |
| Lashun Novashine | 2032 | 5 | 243, 314, 17 | 76 |
| Hurrieta Ironforge | 2038 | 5 | 130, -93, 4 | 78 |
| Enic Ruklin | 2039 | 30 | -34, -374, 5 | 79 |
| Moodoro Finharn | 2040 | 13 | 165, 338, 3 | 80 |
| Rineval Talyas | 2041 | 39 | 160, -347, 4 | - |
| Vegalys Keldrane | 2051 | 60 | 310, 200, 48 | - |
| Jaylia the Faithful | 2053 | 61 | 105, 415, 3 | - |
| Brohan Ironforge | 2057 | 29 | 107, -3, 20 | - |
| Felodius Sworddancer | 2060 | 55 | -105, -255, 2 | - |
| Nax Ghruna | 2061 | 20 | 77, 267, -16 | 81 |
| Flynn Merrington | 2091 | 15 | 39, 333, 2 | - |
| Dranom Ghenson | 2095 | 42 | -87, -73, 4 | - |
| Aenia Ghenson | 2096 | 13 | -88, -67, 6 | - |
| Corporal Lancot | 2097 | 50 | -236, -503, 4 | 91 |
| Leanon Ruksey | 2123 | 14 | 304, 127, 47 | - |
| Faldor Hendrys | 2140 | 18-20 | 38, 300, 3 | 104 |
| Umvera Dekash | 2154 | 50 | 36, 365, 4 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a gnoll pup | mob | 2002 | 1-1 | 49 |
| a decaying skeleton | mob | 2104 | 1-1 | 48 |
| a grass snake | animal | 2003 | 1-1 | 47 |
| a large rat | animal | 2011 | 1-1 | 47 |
| a brown myotis bat | animal | 2017 | 1-1 | 47 |
| a bat | animal | 2023 | 1-1 | 47 |
| a whiskered bat | animal | 2028 | 2-4 | 47 |
| a snake | animal | 2049 | 1-1 | 47 |
| a gopher snake | animal | 2101 | 1-1 | 47 |
| a klicnik worker | mob | 2014 | 2-4 | 10 |
| a klicnik warrior | mob | 2015 | 5-7 | 10 |
| a klicnik noble | mob | 2018 | 7-9 | 10 |
| a klicnik drone | mob | 2021 | 2-2 | 10 |
| a fire beetle | animal | 2024 | 2-2 | 10 |
| a Koalindl | animal | 2005 | 1-1 | 2 |
| a skeleton | mob | 2025 | 4-6 | 1 |
| a zombie | mob | 2031 | 6-10 | 1 |
| a mangy rat | animal | 2149 | 1-1 | 1 |
| a sewer rat | animal | 2175 | 1-3 | 1 |
| a beggar | mob | 2178 | 10-12 | 1 |

## Do not render

a flower (2131, race 127, body type 66), a pebble (2136, race 127, body type 66), gnoll dung (2138, race 127, body type 66), Puzzle Trigger (2142, race 127, body type 66), Port Authority Officer (2143, race 127, body type 66), Marker (2147, race 127, body type 66), _ (2173, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Guard Hewet | 10-10 | fixed | g214583: 365100 |  | 100 | 0.61 | 1440 | 3 | emulator data only, low |
| Guard Rashik | 10-10 | fixed | g2008: 348025 |  | 100 | 0.61 | 1440 ± 30 | 4 | emulator data only, low |
| Guard Wefnin | 35-35 | fixed | g214586: 365103 |  | 100 | 0.61 | 1440 | - | emulator data only, low |
| Guard Drath | 15-15 | fixed | g214585: 365102 |  | 100 | 0.61 | 1440 | - | emulator data only, low |
| Guard Buce | 10-10 | roamingPlaceholder | g214296: 361450 | Guard Imkar 50 | 50 | 0.3 | 1440 ± 30 | 7 | emulator data only, low |
| a skeleton | 4-6 | stationaryPlaceholder | g2124: 348138 | a zombie 15, Kraxz Darkpaw 10, Djerr Darkpaw 40 | 1-4h: 70; 5-18h: 0; 19-24h: 70 |  | 600 ± 30 | - | emulator data only, low |
| Prince Klicnik | 2-2 | roamingPlaceholder | g2105: 348002 | Princess Klicnik 40, Queen Klicnik 20 | 40 | 0.24 | 600 ± 30 | 111 | emulator data only, low |
| Jracol Brestiage | 12-12 | roamingPlaceholder | g214577: 365094 | a gnoll pup 65 | 35 | 0.21 | 300 | 109 | emulator data only, low |
| a zombie | 6-10 | stationaryPlaceholder | g2124: 348138 | a skeleton 35, Kraxz Darkpaw 10, Djerr Darkpaw 40 | 1-4h: 30; 5-18h: 0; 19-24h: 30 |  | 600 ± 30 | - | emulator data only, low |
| Priest of Discord | 50-50 | fixed | g2034: 348142 |  | 100 | 0.61 | 600 ± 30 | - | emulator data only, low |
| Grennet Stormhand | 12-12 | fixed (later era) | g2035: 348107 |  | 100 | 0 | 600 ± 30 | - | emulator data only, low |
| Rolon Banari | 12-12 | fixed (later era) | g214580: 365097 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Velarte Selire | 50-50 | fixed (later era) | g2052: 348088 |  | 100 | 0 | 2160 ± 30 | - | emulator data only, low |
| Guard Weleth | 13-13 | fixed | g2079: 348056 |  | 100 | 0.61 | 1440 ± 30 | 85 | emulator data only, low |
| Guard Elron | 35-35 | fixed | g2080: 348118 |  | 100 | 0.61 | 1440 ± 30 | - | emulator data only, low |
| Segran Rajhar | 35-35 | fixed | g2081: 348119 |  | 100 | 0.61 | 600 ± 30 | - | emulator data only, low |
| Guard Gehnus | 50-50 | fixed | g2093: 348134 |  | 100 | 0.61 | 1440 ± 30 | - | emulator data only, low |
| Guard Hezlan | 50-50 | fixed | g2094: 348135 |  | 100 | 0.61 | 1440 ± 30 | - | emulator data only, low |
| Kraxz Darkpaw | 5-7 | stationaryPlaceholder | g2124: 348138 | a skeleton 35, a zombie 15, Djerr Darkpaw 40 | 1-4h: 0; 5-18h: 20; 19-24h: 0 |  | 600 ± 30 | - | emulator data only, low |
| Grarrax Darkpaw | 9-10 | linkedPool | g214295: 361449, 368632, 368633 and 7 more | Nixx Darkpaw 7, Fippy Darkpaw 89, Holinix Darkpaw 2 | 2 | 0.01 | 600 ± 30 | 103, 110 | emulator data only, low |
| Princess Klicnik | 2-2 | roamingPlaceholder | g2105: 348002 | Prince Klicnik 40, Queen Klicnik 20 | 40 | 0.24 | 600 ± 30 | 111 | emulator data only, low |
| Guard Obyn | 8-8 | fixed | g214582: 365099 |  | 100 | 0.61 | 1440 | - | emulator data only, low |
| Queen Klicnik | 8-10 | roamingPlaceholder | g2105: 348002 | Prince Klicnik 40, Princess Klicnik 40 | 20 | 0.12 | 600 ± 30 | 111 | emulator data only, low |
| Guard Treitan | 35-35 | fixed | g214578: 365095 |  | 100 | 0.61 | 1440 | - | emulator data only, low |
| Guard Imkar | 5-5 | roamingPlaceholder | g214296: 361450 | Guard Buce 50 | 50 | 0.3 | 1440 ± 30 | 7 | emulator data only, low |
| Guard Vaskif | 10-10 | fixed | g214574: 365091 |  | 100 | 0.61 | 1440 | - | emulator data only, low |
| Guard Furithane | 8-8 | fixed | g214575: 365092 |  | 100 | 0.61 | 1440 | - | emulator data only, low |
| Guard Deregan | 10-10 | fixed | g214576: 365093 |  | 100 | 0.61 | 1440 | - | emulator data only, low |
| Guard Erabb | 5-5 | fixed | g214587: 365104 |  | 100 | 0.61 | 1440 ± 30 | 30 | emulator data only, low |
| Guard Aerryn | 5-5 | fixed | g2121: 348026 |  | 100 | 0.61 | 1440 ± 30 | 5 | emulator data only, low |
| Guard Liben | 5-5 | fixed | g2007: 348027 |  | 100 | 0.61 | 1440 ± 30 | 3 | emulator data only, low |
| Djerr Darkpaw | 3-5 | stationaryPlaceholder | g2124: 348138 | a skeleton 35, a zombie 15, Kraxz Darkpaw 10 | 1-4h: 0; 5-18h: 80; 19-24h: 0 |  | 600 ± 30 | - | emulator data only, low |
| Nixx Darkpaw | 5-6 | linkedPool | g214295: 361449, 368632, 368633 and 7 more | Grarrax Darkpaw 2, Fippy Darkpaw 89, Holinix Darkpaw 2 | 7 | 0.04 | 600 ± 30 | 103, 110 | emulator data only, low |
| Faldor Hendrys | 18-20 | roamingPlaceholder | g222516: 368124 | a beggar 50 | 50 | 0.3 | 9000 | 104 | emulator data only, low |
| a mangy rat | 1-1 | roamingPlaceholder | g2149: 347992 | a sewer rat 50 | 50 | 0.3 | 180 | 108 | emulator data only, low |
| Fippy Darkpaw | 3-5 | linkedPool | g214295: 361449, 368632, 368633 and 7 more | Grarrax Darkpaw 2, Nixx Darkpaw 7, Holinix Darkpaw 2 | 89 | 0.54 | 600 ± 30 | 103, 110 | emulator data only, low |
| a sewer rat | 1-3 | roamingPlaceholder | g2149: 347992 | a mangy rat 50 | 50 | 0.3 | 180 | 108 | emulator data only, low |
| Holinix Darkpaw | 8-10 | linkedPool | g214295: 361449, 368632, 368633 and 7 more | Grarrax Darkpaw 2, Nixx Darkpaw 7, Fippy Darkpaw 89 | 2 | 0.01 | 600 ± 30 | 103, 110 | emulator data only, low |
| a beggar | 10-12 | roamingPlaceholder | g222516: 368124 | Faldor Hendrys 50 | 50 | 0.3 | 9000 | 104 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: qeynos2/Queen_Klicnik.lua:4 | a fire hatchling (2176) | ?, ?, ? | 0 |
| takp-quests: qeynos2/Queen_Klicnik.lua:7 | a fire hatchling (2176) | ?, ?, ? | 0 |
| takp-quests: qeynos2/Queen_Klicnik.lua:8 | a fire hatchling (2176) | ?, ?, ? | 0 |
| takp-quests: qeynos2/Queen_Klicnik.lua:11 | a fire hatchling (2176) | ?, ?, ? | 0 |
| takp-quests: qeynos2/Queen_Klicnik.lua:12 | a fire hatchling (2176) | ?, ?, ? | 0 |
| takp-quests: qeynos2/Queen_Klicnik.lua:13 | a fire hatchling (2176) | ?, ?, ? | 0 |
| takp-quests: qeynos2/Queen_Klicnik.lua:16 | a fire hatchling (2176) | ?, ?, ? | 0 |
| takp-quests: qeynos2/Queen_Klicnik.lua:17 | a fire hatchling (2176) | ?, ?, ? | 0 |
| takp-quests: qeynos2/Queen_Klicnik.lua:18 | a fire hatchling (2176) | ?, ?, ? | 0 |
| takp-quests: qeynos2/Queen_Klicnik.lua:19 | a fire hatchling (2176) | ?, ?, ? | 0 |
| peq-quests: qeynos2/a_gruff_voice.lua:33 | a zombie (2031) | 119, 635, 3 | 108 |
| peq-quests: qeynos2/a_gruff_voice.lua:34 | unresolved (2126) | 17, -116, 3 | 109 |
| peq-quests: qeynos2/a_gruff_voice.lua:35 | unresolved (2160) | 69, 542, 3 | 0 |
| peq-quests: qeynos2/a_gruff_voice.lua:36 | unresolved (2161) | 342, 147, 3 | 110 |
| peq-quests: qeynos2/a_gruff_voice.lua:37 | unresolved (2125) | -84, 425, 3 | 0 |
| peq-quests: qeynos2/a_gruff_voice.lua:38 | unresolved (2162) | 343, 146, 3 | 111 |
| peq-quests: qeynos2/a_gruff_voice.lua:39 | unresolved (2128) | 203, 16, 3 | 112 |
| peq-quests: qeynos2/a_gruff_voice.lua:40 | unresolved (2129) | 293, 286, 17 | 113 |
| peq-quests: qeynos2/a_gruff_voice.lua:41 | unresolved (2130) | 326, 422, 3 | 0 |
| peq-quests: qeynos2/a_gruff_voice.lua:42 | unresolved (2132) | 358, 78, 3 | 114 |

## Conditions and clock

Condition 1 NorthQeynosNight; Condition 2 NorthQeynosDay. Enable Day: hour 8, sets condition 2 to 1; Disable Day: hour 19, sets condition 2 to 0; Enable Night: hour 20, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 31 | random | picks any other waypoint | 175 | 2081 | none | 58 |
| 108 | circular | after the last waypoint it goes to the first | 20 | 41 | none | 1 |
| 1 | patrol | reverses at each end | 7 | 150 | none | 1 |
| 75 | circular | after the last waypoint it goes to the first | 3 | 353 | none | 1 |
| 111 | circular | after the last waypoint it goes to the first | 8 | 16 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 34 | 132 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 49 | 156 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 34 | 205 | none | 2 |
| 107 | oneWayRepop | despawns at the end and starts its respawn timer | 5 | 35 | none | 1 |
| 30 | circular | after the last waypoint it goes to the first | 19 | 117 | none | 2 |
| 77 | circular | after the last waypoint it goes to the first | 44 | 1003 | none | 1 |
| 76 | circular | after the last waypoint it goes to the first | 58 | 763 | none | 1 |
| 85 | circular | after the last waypoint it goes to the first | 13 | 174 | none | 1 |
| 78 | circular | after the last waypoint it goes to the first | 23 | 54 | none | 1 |
| 81 | circular | after the last waypoint it goes to the first | 22 | 71 | none | 1 |
| 82 | circular | after the last waypoint it goes to the first | 39 | 128 | none | 1 |
| 84 | circular | after the last waypoint it goes to the first | 26 | 45 | none | 1 |
| 86 | circular | after the last waypoint it goes to the first | 19 | 43 | none | 1 |
| 87 | circular | after the last waypoint it goes to the first | 19 | 46 | none | 1 |
| 79 | circular | after the last waypoint it goes to the first | 26 | 162 | none | 1 |
| 106 | circular | after the last waypoint it goes to the first | 21 | 45 | none | 1 |
| 88 | circular | after the last waypoint it goes to the first | 21 | 53 | none | 1 |
| 80 | circular | after the last waypoint it goes to the first | 15 | 64 | none | 1 |
| 91 | circular | after the last waypoint it goes to the first | 46 | 168 | none | 1 |
| 103 | oneWayRepop | despawns at the end and starts its respawn timer | 18 | 346 | none | 5 |
| 7 | circular | after the last waypoint it goes to the first | 44 | 101 | none | 1 |
| 109 | circular | after the last waypoint it goes to the first | 3 | 435 | none | 1 |
| 104 | oneWayRepop | despawns at the end and starts its respawn timer | 12 | 1232 | none | 1 |
| 2 | patrol | reverses at each end | 3 | 87 | none | 1 |
| 110 | oneWayRepop | despawns at the end and starts its respawn timer | 18 | 346 | none | 5 |

## Problems found

weightSum 3, duplicatePoint 15. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
