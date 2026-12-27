# Firiona Vie (`firiona`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 379 | 491 |
| Path grids | 31 (1522 waypoints) | 213 |
| Same place within 5 units | 120 | |
| Groups with several entries | 29 of 129 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 6 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 244, named 45, merchant 31, questNpc 24, guard 23, trainer 8, banker 2, invisibleTrigger 2.

Respawn seconds in TAKP: 350 (375), 1200 (2), 3600 (1), 7200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 374 of 379 TAKP points. The next best convention supports 42. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

1 points are in water, 65 have geometry overhead, and 378 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/firionavie.html) (text 06/04/01, map 12/23/01). Listed types with no name match in either database: Goblin Battlecasters. Listed notable NPCs with no match: An Ancient Jasarth.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Wella Fargin | 84127 | 40 | -3326, 2661, -76 | - |
| Wellford Fargin | 84128 | 40 | -3326, 2632, -76 | - |
| Frothy | 84163 | 40 | -2978, 2973, -78 | - |
| Dran Hieth | 84164 | 40 | -3131, 2953, -76 | - |
| Brisha Fyrestone | 84165 | 40 | -3614, 2405, -77 | - |
| Erica Swiftweave | 84166 | 40 | -3649, 2013, -102 | - |
| Rafron Brandin | 84167 | 40 | -3832, 1671, -102 | - |
| Broawn Goshart | 84168 | 40 | -3862, 1673, -102 | - |
| Dorg McMerin | 84169 | 40 | -3865, 1641, -102 | - |
| Jessica Winter | 84170 | 45 | -3425, 3310, -102 | - |
| Fleceal Summer | 84171 | 45 | -3425, 3327, -102 | - |
| Arial Fern | 84178 | 45 | -3238, 2257, -102 | - |
| Nertith Gracon | 84179 | 45 | -3994, 2612, -77 | - |
| Brackin Nartoise | 84180 | 45 | -3977, 2612, -79 | - |
| Selien Nartoise | 84181 | 45 | -3978, 2627, -77 | - |
| Shelae Wolfkin | 84182 | 45 | -3816, 1639, -102 | - |
| Clarissa Heartweaver | 84183 | 45 | -3865, 2976, -49 | - |
| Drizel Maxton | 84184 | 45 | -3863, 2925, -51 | - |
| Raciel Sanherb | 84185 | 45 | -3396, 3308, -102 | - |
| Balik Wolftrot | 84186 | 45 | -3009, 2966, -78 | - |
| Dionin Needlespin | 84190 | 40 | -3641, 1985, -102 | - |
| Gearin Gaxx | 84191 | 40 | -2843, 2753, -76 | - |
| Marlyn McMerin | 84192 | 40 | -3812, 1669, -102 | - |
| Shrub Marwood | 84193 | 40 | -3252, 2267, -103 | - |
| Brak Daggermist | 84194 | 40 | -3607, 2359, -77 | - |
| Leala Swiftarrow | 84195 | 40 | -3298, 3338, -104 | - |
| Quizan Gaxx | 84196 | 40 | -2872, 2733, -76 | - |
| Kaydin Gaxx | 84197 | 40 | -2823, 2744, -76 | - |
| Dom Pathfinder | 84198 | 40 | -2817, 2686, -77 | - |
| Glinya Sweetpie | 84199 | 40 | -2749, 2550, -78 | - |
| Samson | 84200 | 40 | -2951, 2977, -78 | - |
| Basil the skinner | 84269 | 40 | -3366, 2616, -77 | - |
| Drake Mountainstorm | 84301 | 40 | -3633, 2404, -77 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Captain Keatar | 84156 | 61 | -3444, 3319, -102 | - |
| Captain Nealith | 84157 | 61 | -3919, 2614, -78 | - |
| Lieutenant Darakor | 84158 | 61 | -3891, 2951, -49 | - |
| Despondo | 84187 | 61 | -4006, 2620, -77 | - |
| Luminare Pasinia | 84188 | 61 | -3957, 2631, -77 | - |
| Bricaro Summonar | 84189 | 61 | -3957, 2611, -77 | - |
| Quegmor O`Cranic | 84202 | 61 | -2873, 2310, -75 | - |
| Lieutenant Feardeep | 84271 | 61 | -3628, 2348, -77 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Sergeant Daelione | 84008 | 26 | -3812, 2945, -49 | 25 |
| Guard Figwynn | 84135 | 50 | -3784, 2604, -76 | - |
| Guard Eldarn | 84136 | 50 | -3169, 2893, -76 | - |
| Guard Degada | 84137 | 50 | -4048, 2864, -49 | - |
| Guard Ashmod | 84138 | 50 | -4064, 3038, -49 | - |
| Guard Razear | 84139 | 50 | -4221, 2257, -93 | - |
| Guard Hemyr | 84140 | 50 | -3631, 3449, -93 | 5 |
| Guard Frandan | 84141 | 50 | -3544, 3473, -93 | 6 |
| Guard Sigryr | 84142 | 50 | -2912, 1740, -93 | 7 |
| Guard Nidmire | 84143 | 50 | -3042, 1736, -93 | 8 |
| Guard Opano | 84144 | 50 | -2615, 1969, -93 | - |
| Guard Winis | 84145 | 50 | -2480, 2271, -93 | - |
| Guard Meyana | 84146 | 50 | -3708, 2967, -49 | - |
| Guard Lithomin | 84147 | 50 | -3706, 2924, -49 | - |
| Guard Yeolin | 84148 | 50 | -4396, 1440, -103 | - |
| Guard Rysis | 84149 | 50 | -4389, 1374, -103 | - |
| Guard Grizma | 84150 | 50 | -2643, 3064, -93 | - |
| Guard Legolin | 84151 | 50 | -2605, 3014, -93 | - |
| Guard Andile | 84152 | 50 | -2808, 2221, -78 | - |
| Guard Ivak | 84153 | 50 | -2774, 2273, -78 | - |
| Guard Tobiah | 84154 | 50 | -2327, 1935, -88 | - |
| Guard Vitar | 84155 | 50 | -2267, 2052, -75 | - |
| Sergeant Greenblade | 84214 | 35 | 283, 6030, -77 | 10 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Tracker Azeal | 84001 | 45 | -2828, 2268, -75 | - |
| Kwinn the Outlander | 84003 | 30 | 2579, -868, 28 | - |
| Tracker Azeal | 84028 | 45 | -2828, 2268, -75 | 19 |
| Mister Fizzle | 84032 | 30 | -1774, 2012, -40 | 34 |
| Nadia Starfeast | 84116 | 55 | -3871, 2525, -76 | - |
| Bronto Thudfoot | 84129 | 40 | -2956, 2996, -75 | - |
| Lenka Stoutheart | 84130 | 45 | -2977, 3000, -77 | - |
| Scout Bowfist | 84131 | 45 | -1902, 3559, -86 | 1 |
| Scout Tallstump | 84132 | 45 | -3974, 1290, -104 | 2 |
| Scout Bladethorn | 84133 | 45 | -2973, 2182, -77 | 3 |
| Scout Treekill | 84134 | 45 | 3500, 3095, -120 | 4 |
| Tiblner Milnik | 84160 | 61 | -1674, 2252, -70 | 9 |
| Realla Segoan | 84161 | 50 | -3152, 2664, -77 | - |
| Noilgin Mindtune | 84162 | 30 | -4017, 1862, -103 | - |
| Barnal Flamehand | 84172 | 49 | -3268, 3077, -76 | - |
| Alex McDarnin | 84173 | 49 | -3796, 1654, -102 | - |
| Hiptal Frizzleboth | 84174 | 49 | -3408, 2929, -78 | - |
| Samitha Lightheart | 84176 | 49 | -3228, 2291, -103 | - |
| Frist Furtun | 84177 | 49 | -3550, 3056, -77 | - |
| Ailerina the Gentle | 84205 | 61 | -4185, 2904, -49 | - |
| Soulbinder Tardon | 84206 | 1 | -3949, 1235, -103 | - |
| Foloal Stormforest | 84207 | 50 | -3395, 3479, -94 | - |
| Allaria Sneakyfeet | 84209 | 45 | -3402, 2878, -78 | - |
| Dune | 84270 | 30 | -2315, 3421, -180 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a drolvarg growler | mob | 84004 | 29-33 | 79 |
| a drolvarg scavenger | mob | 84010, 84370 | 26-30 | 79 |
| a drolvarg snarler | mob | 84055 | 32-36 | 79 |
| a drolvarg savage | mob | 84087 | 23-27 | 76 |
| froglok tsu shaman | mob | 84100 | 28-32 | 69 |
| froglok nok shaman | mob | 84108 | 25-29 | 69 |
| froglok tal shaman | mob | 84374 | 31-35 | 69 |
| froglok shin knight | mob | 84033 | 31-35 | 68 |
| a frenzied leech | mob | 84024 | 31-35 | 67 |
| froglok ton knight | mob | 84047 | 25-29 | 67 |
| venomous lamprey | mob | 84025 | 22-26 | 58 |
| froglok shin warrior | mob | 84105 | 28-32 | 57 |
| a drachnid weblurker | mob | 84009 | 27-31 | 49 |
| a drachnid silklurker | mob | 84013 | 27-31 | 49 |
| a drachnid webstrander | mob | 84027 | 30-34 | 48 |
| froglok ton warrior | mob | 84031 | 22-26 | 48 |
| a drachnid silkstrander | mob | 84050 | 30-34 | 48 |
| a drachnid webspinner | mob | 84073 | 24-28 | 48 |
| a drachnid silkspinner | mob | 84220 | 24-28 | 48 |
| a pilgrim | mob | 84036, 84037, 84233, 84378, 84379, 84380, 84381, 84382 | 26-30 | 39 |
| diseased forest giant | mob | 84041 | 26-28 | 7 |
| goblin pillager | mob | 84034 | 28-32 | 5 |
| a goblin warrior | mob | 84042 | 20-22 | 5 |
| goblin marauder | mob | 84077 | 20-22 | 5 |
| goblin raider | mob | 84201 | 25-29 | 5 |
| goblin plaguebringer | mob | 84000 | 27-31 | 4 |
| goblin blightcaller | mob | 84012 | 31-35 | 4 |
| a pirate | mob | 84016, 84018, 84021, 84038, 84039, 84040 | 26-30 | 4 |
| a pirate destroyer | mob | 84019 | 30-32 | 4 |
| a pirate cartographer | mob | 84020 | 27-29 | 4 |
| goblin spirit caller | mob | 84030 | 21-25 | 4 |
| goblin battlemaster | mob | 84223 | 31-35 | 4 |
| goblin adept | mob | 84240 | 33-37 | 4 |
| a forest giant verdant | mob | 84035 | 38-42 | 3 |
| a forest giant arbor | mob | 84376 | 34-38 | 3 |
| halfling swashbuckler | mob | 84014 | 25-25 | 1 |
| an explorer | mob | 84022, 84023, 84121 | 26-30 | 1 |
| an ancient Jarsath | mob | 84256 | 42-42 | 1 |

## Do not render

Tai Glimmershawl (84304, race 127, body type 66), _ (84359, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Maidens Voyage | 50-50 | fixed | g222748: 368224 |  | 100 | 0.27 | 350 | 18 | emulator data only, low |
| goblin plaguebringer | 27-31 | roamingPlaceholder | g84240: 332085, 332153, 332157 and 1 more | goblin blightcaller 11, goblin spirit caller 11, goblin pillager 11, a goblin warrior 11, goblin marauder 11, goblin raider 11 and 2 more | 11 | 0.12 | 350 | - | emulator data only, low |
| Tracker Azeal | 45-45 | fixed | g84028: 332239 |  | 100 | 0.27 | 1200 | 19 | emulator data only, low |
| Tracker Azeal | 45-45 | fixed | g222751: 368225 |  | 100 | 0.27 | 1200 | - | emulator data only, low |
| Red Eye Jack | 28-32 | roamingPlaceholder | g222765: 368226 | froglok tsu shaman 25, froglok nok shaman 25, froglok tal shaman 25 | 25 | 0.07 | 350 | - | partly corroborated, low |
| Kwinn the Outlander | 30-30 | roamingPlaceholder | g222767: 368228 | halfling swashbuckler 5, froglok tsu shaman 24, froglok nok shaman 23, froglok tal shaman 23 | 25 | 0.07 | 350 | - | emulator data only, low |
| Private Goldtouch | 30-30 | fixed | g84006: 332068 |  | 100 | 0.27 | 350 | 11 | emulator data only, low |
| Sergeant Daelione | 26-26 | fixed | g223457: 368308 |  | 100 | 0.27 | 7200 | 25 | emulator data only, low |
| Private Blackbark | 30-30 | fixed | g84011: 332105 |  | 100 | 0.27 | 350 | 12 | emulator data only, low |
| goblin blightcaller | 31-35 | roamingPlaceholder | g84240: 332085, 332153, 332157 and 1 more | goblin plaguebringer 11, goblin spirit caller 11, goblin pillager 11, a goblin warrior 11, goblin marauder 11, goblin raider 11 and 2 more | 11 | 0.12 | 350 | - | emulator data only, low |
| halfling swashbuckler | 25-25 | roamingPlaceholder | g222767: 368228 | Kwinn the Outlander 25, froglok tsu shaman 24, froglok nok shaman 23, froglok tal shaman 23 | 5 | 0.01 | 350 | - | emulator data only, low |
| Lady Chromoire | 23-25 | roamingPlaceholder | g84244: 331957, 331961, 332006 and 5 more | Firiona drixie 16, Firiona drixie 16, Firiona drixie 16, Firiona drixie 16, Firiona drixie 17, Firiona drixie 17 | 2 | 0.04 | 350 | 27 | emulator data only, low |
| Lady Chromoire | 23-25 | roamingPlaceholder | g222764: 331995, 332000, 332007 and 24 more | Firiona drixie 16, Firiona drixie 16, Firiona drixie 16, Firiona drixie 17, Firiona drixie 17, Firiona drixie 17 | 1 | 0.07 | 350 | 28 | emulator data only, low |
| a pirate destroyer | 30-32 | roamingPlaceholder | g222769: 368230, 368231, 368232 and 1 more | a pirate 6, a pirate 6, a pirate cartographer 6, a pirate 6, a pilgrim 6, a pilgrim 7 and 9 more | 6 | 0.06 | 350 | 28 | partly corroborated, low |
| a pirate cartographer | 27-29 | roamingPlaceholder | g222769: 368230, 368231, 368232 and 1 more | a pirate 6, a pirate 6, a pirate destroyer 6, a pirate 6, a pilgrim 6, a pilgrim 7 and 9 more | 6 | 0.06 | 350 | 28 | partly corroborated, low |
| goblin spirit caller | 21-25 | roamingPlaceholder | g84240: 332085, 332153, 332157 and 1 more | goblin plaguebringer 11, goblin blightcaller 11, goblin pillager 11, a goblin warrior 11, goblin marauder 11, goblin raider 11 and 2 more | 11 | 0.12 | 350 | - | emulator data only, low |
| Mister Fizzle | 30-30 | fixed | g448150: 11448773 |  | 100 | 0.27 | 3600 | 34 | emulator data only, low |
| a forest giant verdant | 38-42 | stationaryPlaceholder | g84376: 332244, 332249, 332250 | a forest giant arbor 90 | 10 | 0.08 | 350 | - | emulator data only, low |
| Gracie F`Liler | 49-49 | fixed | g84175: 332286 |  | 100 | 0.27 | 350 | - | emulator data only, low |
| Fieldsurgeon Trom | 25-25 | fixed | g84204: 332317 |  | 100 | 0.27 | 350 | - | emulator data only, low |
| goblin battlemaster | 31-35 | roamingPlaceholder | g84240: 332085, 332153, 332157 and 1 more | goblin plaguebringer 11, goblin blightcaller 11, goblin spirit caller 11, goblin pillager 11, a goblin warrior 11, goblin marauder 11 and 2 more | 11 | 0.12 | 350 | - | emulator data only, low |
| goblin adept | 33-37 | roamingPlaceholder | g84240: 332085, 332153, 332157 and 1 more | goblin plaguebringer 11, goblin blightcaller 11, goblin spirit caller 11, goblin pillager 11, a goblin warrior 11, goblin marauder 11 and 2 more | 12 | 0.13 | 350 | - | emulator data only, low |
| Firiona drixie | 28-32 | roamingPlaceholder | g84244: 331957, 331961, 332006 and 5 more | Lady Chromoire 2 | 98 | 2.1 | 350 | 27 | emulator data only, low |
| Firiona drixie | 28-32 | roamingPlaceholder | g222764: 331995, 332000, 332007 and 24 more | Lady Chromoire 1 | 99 | 7.17 | 350 | 28 | emulator data only, low |
| an ancient Jarsath | 42-42 | roamingPlaceholder | g223621: 368327 | a drolvarg growler 20, a drolvarg snarler 30, a drolvarg savage 20, a drolvarg scavenger 20 | 10 | 0.03 | 350 | 32 | emulator data only, low |
| Vrionele | 23-25 | fixed | g84287: 332316 |  | 100 | 0.27 | 350 | - | emulator data only, low |
| Shieldbearer Relios | 25-25 | fixed | g84288: 332319 |  | 100 | 0.27 | 350 | - | emulator data only, low |
| Shieldbearer Buerd | 25-25 | fixed | g84290: 332318 |  | 100 | 0.27 | 350 | - | emulator data only, low |
| Fyrefly | 30-30 | fixed | g84299: 332045 |  | 100 | 0.27 | 350 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: firiona/#Sir_Hobble.lua:4 | Squire Fuzzmin (84007) | 2884, -3028, -77 | 23 |
| takp-quests: firiona/Hero_Goxnok.lua:14 | Hero Goxnok (84401) | ?, ?, ? | 0 |
| takp-quests: firiona/Lenka_Stoutheart.lua:20 | Sir Hobble (84005) | -3148, -1305, 256 | 22 |
| takp-quests: firiona/Sergeant_Daelione.lua:8 | Vekis (84017) | 2490, -518, -24 | 0 |
| takp-quests: firiona/Tracker_Azeal_.lua:11 | Hero Goxnok (84319) | ?, ?, ? | 0 |
| takp-quests: firiona/Tracker_Azeal_.lua:12 | a drachnid spy (84311) | -1822, 617, 142.5 | 0 |
| takp-quests: firiona/Vekis.lua:10 | Commander Streaven (84026) | 2945, -3812, -49 | 26 |
| takp-quests: firiona/Vekis.lua:11 | Frode (84029) | 2140, -2589, -78 | 0 |
| peq-quests: firiona/Hero_Goxnok.pl:19 | Hero Goxnok (84401) | ?, ?, ? | 0 |
| peq-quests: firiona/Sir_Hobble.pl:8 | unresolved (84312) | 1985, -2243, -75 | 0 |
| peq-quests: firiona/Tracker_Azeal.pl:19 | Tracker Azeal (84028) | ?, ?, ? | 0 |
| peq-quests: firiona/Tracker_Azeal_.pl:17 | Hero Goxnok (84319) | ?, ?, ? | 0 |
| peq-quests: firiona/Tracker_Azeal_.pl:18 | a drachnid spy (84311) | -1822, 617, 142.5 | 0 |
| peq-quests: firiona/Tracker_Azeal_.pl:31 | unresolved (84277) | 2268, -2828, -74.8 | 0 |

## Conditions and clock

Condition 1 TrackerDay; Condition 2 TrackerNight; Condition 3 Maidens. TrackerDay: hour 7, sets condition 1 to 1; TrackerDaydepop: hour 21, sets condition 1 to 0; TrackerNight: hour 21, sets condition 2 to 1; TrackerNightDepop: hour 6, sets condition 2 to 0; EnableMaidens: hour 18, sets condition 3 to 1; DisableMaidens: hour 15, sets condition 3 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 30 | random | picks any other waypoint | 49 | 384 | none | 16 |
| 27 | random | picks any other waypoint | 199 | 2325 | none | 8 |
| 32 | random | picks any other waypoint | 61 | 5066 | none | 31 |
| 28 | random | picks any other waypoint | 334 | 1299 | 299 | 56 |
| 31 | random | picks any other waypoint | 36 | 1094 | none | 27 |
| 21 | random | picks any other waypoint | 22 | 1479 | none | 19 |
| 29 | random | picks any other waypoint | 228 | 4426 | none | 5 |
| 15 | patrol | reverses at each end | 12 | 278 | none | 1 |
| 17 | patrol | reverses at each end | 8 | 202 | none | 1 |
| 13 | patrol | reverses at each end | 5 | 235 | none | 1 |
| 24 | patrol | reverses at each end | 10 | 367 | none | 1 |
| 16 | patrol | reverses at each end | 7 | 235 | none | 1 |
| 14 | patrol | reverses at each end | 10 | 274 | none | 1 |
| 33 | random | picks any other waypoint | 20 | 1011 | none | 6 |
| 10 | circular | after the last waypoint it goes to the first | 107 | 1020 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 97 | 1018 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 103 | 1021 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 17 | 1025 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 9 | 448 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 14 | 433 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 42 | 1366 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 11 | 584 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 11 | 511 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 5 | 165 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 5 | 424 | none | 1 |
| 19 | oneWayRepop | despawns at the end and starts its respawn timer | 8 | 986 | none | 1 |
| 20 | patrol | reverses at each end | 10 | 980 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 13 | 3069 | none | 1 |
| 18 | oneWayDepop | despawns at the end | 19 | 1307 | none | 1 |
| 25 | oneWayRepop | despawns at the end and starts its respawn timer | 29 | 2365 | none | 1 |
| 34 | patrol | reverses at each end | 21 | 499 | none | 1 |

## Problems found

floorMismatch 10, duplicatePoint 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
