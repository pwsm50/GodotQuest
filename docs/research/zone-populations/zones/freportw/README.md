# West Freeport (`freportw`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 154 | 187 |
| Path grids | 44 (3980 waypoints) | 64 |
| Same place within 5 units | 113 | |
| Groups with several entries | 7 of 123 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 12 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 37, trainer 25, guard 24, mob 23, questNpc 16, animal 16, named 10, invisibleTrigger 3.

Respawn seconds in TAKP: 640 (119), 36 (30), 360 (4), 14400 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 154 of 154 TAKP points. The next best convention supports 81. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

4 points are in water, 98 have geometry overhead, and 114 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/freeport) (original date not shown, page edited by its current maintainer Aug 25th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/West_Freeport) zone page timer: 24:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 24:00, and warns that it is unreliable. TAKP's most common timer is 640 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Linadian | 9011 | 40 | 56, -298, -25 | - |
| Chardo Ahdelia | 9038 | 45 | 146, -734, 32 | - |
| Charia Betou | 9039 | 45 | 132, -742, 32 | - |
| Mirpa Arana | 9040 | 45 | 142, -759, 32 | - |
| Jonbe Kressi | 9041 | 45 | 139, -752, 4 | - |
| Cronte Deloru | 9042 | 45 | 111, -721, 4 | - |
| Odemi Partun | 9043 | 45 | 105, -738, 4 | - |
| Tharma Jaremi | 9044 | 45 | 108, -756, 4 | - |
| Trepo Merrop | 9045 | 45 | 136, -762, 4 | - |
| Jarel Ranin | 9046 | 45 | 158, -733, -23 | - |
| Yarina Zarampo | 9047 | 45 | 133, -762, -23 | - |
| Lasiris Oncre | 9048 | 45 | 113, -771, -23 | - |
| Atvo Siro | 9049 | 45 | 108, -733, -23 | - |
| Remon Zarga | 9050 | 45 | 138, -710, -23 | - |
| Monat D`Larme | 9051 | 45 | 124, -772, -23 | - |
| Xinari Anara | 9052 | 45 | 136, -754, -10 | - |
| Krystin Charcoal | 9059 | 45 | 102, 9, -10 | - |
| Dulia Jestes | 9061 | 28 | 19, -816, -52 | - |
| Voglan Dransed | 9062 | 31 | 155, -761, -23 | - |
| Asnod Marnoc | 9064 | 30 | -282, -797, -24 | - |
| Lysa Truegreen | 9066 | 45 | 117, -718, 4 | - |
| Zasrin Blueflame | 9070 | 45 | 148, -762, 18 | - |
| Mekoma Buma | 9074 | 26 | 145, -760, 4 | - |
| Lysin Smokkan | 9075 | 45 | 134, -749, -10 | - |
| Torlig Mudel | 9082 | 45 | 82, -916, -24 | - |
| Fania Esruc | 9083 | 25 | -250, -819, -24 | - |
| Pincia Brownloe | 9088 | 45 | -275, -697, -24 | - |
| Ran Brownloe | 9089 | 45 | -242, -709, -24 | - |
| Tyeg Envil | 9090 | 35 | -245, -40, -24 | - |
| Drona Whystlethin | 9102 | 45 | -119, -472, -24 | - |
| Swin Blackeye | 9103 | 20 | -157, -526, -24 | - |
| Jynsa Smithson | 9104 | 45 | -177, -338, -24 | - |
| Gurb Smithson | 9105 | 45 | -182, -328, -24 | - |
| Toxdil | 9123 | 40 | 631, 200, -39 | - |
| Boomba the Big | 9126 | 20 | -23, -31, -22 | - |
| Ping Fuzzlecutter | 9133 | 33 | -268, 535, -26 | - |
| Olyna Midel | 9145 | 45 | 83, -903, -24 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Sir Lucan D`Lere | 9018 | 48 | 29, -177, -24 | - |
| Nusk Treton | 9063 | 61 | 72, -648, -52 | - |
| Velan Torresk | 9065 | 61 | -279, -834, -10 | - |
| Glyssa Sonshaw | 9067 | 61 | 164, -650, -52 | - |
| Shana Liskia | 9068 | 61 | 125, -774, 4 | - |
| Romiak Jusathorn | 9069 | 61 | 75, -791, -53 | - |
| Hemia Skemner | 9071 | 61 | 133, -753, 32 | - |
| Palon Deskeb | 9072 | 61 | 110, -773, 4 | - |
| Opal Darkbriar | 9073 | 61 | 153, -710, 18 | - |
| Dooly Jonkers | 9076 | 61 | 108, -643, -40 | - |
| Tara Neklene | 9077 | 61 | 112, -719, -23 | - |
| Lorme Tredore | 9078 | 61 | 151, -758, 32 | - |
| Reyia Beslin | 9084 | 61 | -186, -834, -24 | - |
| Klom Jysun | 9085 | 61 | -229, -831, -24 | - |
| Puab Closk | 9086 | 61 | -240, -793, -10 | - |
| Toala Nehron | 9091 | 61 | -246, -192, -10 | - |
| Cain Darkmoore | 9092 | 61 | -321, -41, -8 | - |
| Brena Donyld | 9094 | 61 | -310, -28, -24 | - |
| Brina Foxtripper | 9096 | 61 | -316, 45, -10 | - |
| Arinna Trueblade | 9100 | 61 | -245, -230, -10 | - |
| Captain Hazran | 9109 | 61 | -132, -33, -10 | - |
| Besklor Tyrenson | 9110 | 61 | 156, -708, -23 | - |
| Respin Yawg | 9111 | 61 | 145, -719, 32 | - |
| Plagus Ladeson | 9112 | 61 | -233, 77, -24 | - |
| Larn Brugal | 9113 | 61 | -312, 62, -10 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Kroon | 9014 | 40 | 0, -118, -22 | 80 |
| Guard Mizraen | 9015 | 35 | -270, -589, -25 | 43 |
| Guard Inofus | 9016 | 40 | 61, -973, -24 | 44 |
| Guard Imillin | 9017 | 35 | -364, -703, -24 | - |
| Guard Hrakin | 9019 | 30 | -430, -107, -24 | 45 |
| Guard Greedin | 9021 | 37 | -49, -201, -24 | - |
| Guard Ogo | 9022 | 35 | -32, -193, -24 | 46 |
| Guard Fikus | 9023 | 37 | -49, -104, -24 | - |
| Guard Drazden | 9025 | 40 | 3, -199, -24 | - |
| Guard Ledshin | 9029 | 27 | 6, -2, -24 | 62 |
| Guard Effel | 9030 | 36 | 136, -47, -10 | 79 |
| Guard Hiron | 9031 | 35 | -82, -148, -10 | - |
| Guard Fralldo | 9032 | 35 | -34, -126, -24 | - |
| Guard Jup | 9033 | 30 | -79, -157, 4 | - |
| Guard Bonlo | 9034 | 50 | -21, 90, -24 | - |
| Guard Jendl | 9037 | 37 | 244, -593, -24 | - |
| Guard Lithnon | 9106 | 30 | -180, 0, -24 | - |
| Guard Gollus | 9107 | 37 | -63, -106, -10 | - |
| Guard Doolin | 9108 | 50 | 5, 33, -24 | - |
| Guard Munden | 9124 | 50 | 64, 94, -24 | - |
| Guard Jacsen | 9125 | 50 | 8, 98, -24 | - |
| Guard Cozak | 9134 | 32-34 | -53, -955, -24 | - |
| Guard Corpillius | 9140 | 34 | -21, 90, 4 | - |
| Guard Alayle | 9141 | 8-10 | -106, -88, -24 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Armorer Dellin | 9007 | 40 | -86, -134, 4 | 7 |
| Jyle Windshot | 9008 | 30 | -158, -531, -10 | - |
| Driana Poxsbourne | 9013 | 25 | 1372, -329, -20 | - |
| Shintl Lowbrew | 9056 | 7 | -107, -448, -11 | 64 |
| Pandos Flintside | 9057 | 28 | -203, -497, -11 | - |
| Lady Shae | 9058 | 12 | -143, -451, -24 | 65 |
| Hyrill Pon | 9060 | 8 | -172, -540, -24 | - |
| Joffin Sinclay | 9093 | 35 | -244, -34, -24 | - |
| Monia Oakstone | 9097 | 35 | -233, -221, -38 | - |
| Rebby Willend | 9115 | 27 | -155, -719, -26 | - |
| Janam Rekish | 9116 | 14 | -155, -724, -24 | - |
| Yovik Splegle | 9117 | 11 | 1295, -388, -26 | - |
| Raenna Griff | 9118 | 11 | 1263, -379, -26 | - |
| Ulia Yovar | 9119 | 11 | 1292, -379, -26 | - |
| Tarsa Yovar | 9120 | 11 | 1245, -386, -26 | - |
| Joshua | 9121 | 5 | -245, -705, -25 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a bat | animal | 9000 | 1-1 | 30 |
| a large rat | animal | 9004 | 1-1 | 30 |
| a myotis bat | animal | 9005 | 1-1 | 30 |
| a decaying skeleton | mob | 9006 | 1-1 | 30 |
| a snake | animal | 9010 | 1-1 | 30 |
| a wolf | animal | 9020 | 3-5 | 21 |
| a deathfist pawn | mob | 9001 | 1-2 | 16 |
| a fire beetle | animal | 9002 | 2-2 | 16 |
| a drowned citizen | mob | 9012 | 9-11 | 4 |
| a sewer rat | animal | 9028 | 2-4 | 2 |
| orc legionnaire | mob | 9009 | 11-15 | 1 |
| peasant woman | mob | 9122 | 20-20 | 1 |
| a prisoner | mob | 9138 | 6-8 | 1 |

## Do not render

Freeport Harbormaster (9149, race 127, body type 66), _ (9155, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Deathfist Pawn | 1-2 | roamingPlaceholder | g9006: 332597, 332605, 332608 and 4 more | a bat 15, a deathfist pawn 10, a fire beetle 10, a large rat 19, a myotis bat 19, a decaying skeleton 20 and 3 more | 10 | 0.49 | 36 | 81, 75, 76, 77, 78, 35, 36 | emulator data only, low |
| Deathfist Pawn | 1-2 | roamingPlaceholder | g9010: 332614, 332617, 332621 and 6 more | a bat 19, a deathfist pawn 10, a fire beetle 10, a large rat 19, a myotis bat 19, a decaying skeleton 20 and 2 more | 10 | 0.63 | 36 | 36, 37, 38, 39, 40, 41, 42, 4, 72 | emulator data only, low |
| Brother Jentry | 40-40 | fixed | g9024: 332739 |  | 100 | 0.7 | 640 | - | emulator data only, low |
| Revesa Temosa | 35-35 | stationaryPlaceholder | g9080: 332676 | Lynce Renardo 50 | 50 | 0.35 | 640 | - | emulator data only, low |
| Ran`un | 35-35 | fixed | g9027: 332626 |  | 100 | 0.7 | 640 | - | emulator data only, low |
| Tyrsa Henic | 35-35 | stationaryPlaceholder | g9132: 332675 | Bello Fruegnos 50 | 50 | 0.35 | 640 | - | emulator data only, low |
| Trissa Whistlesong | 15-35 | fixed | g9101: 332697 |  | 100 | 0.7 | 360 | - | emulator data only, low |
| Malloy the Songbird | 61-61 | fixed (later era) | g9054: 332651 |  | 100 | 0 | 640 | - | emulator data only, low |
| Lynce Renardo | 35-35 | stationaryPlaceholder | g9080: 332676 | Revesa Temosa 50 | 50 | 0.35 | 640 | - | emulator data only, low |
| Thena Lonnes | 35-35 | fixed | g9087: 332683 |  | 100 | 0.7 | 640 | - | emulator data only, low |
| Vun Winstone | 35-35 | fixed | g9095: 332691 |  | 100 | 0.7 | 640 | 66 | emulator data only, low |
| Trancil Clearpond | 35-35 | fixed | g9098: 332694 |  | 100 | 0.7 | 640 | - | emulator data only, low |
| Jakom Herolon | 35-35 | fixed | g9099: 332695 |  | 100 | 0.7 | 640 | 68 | emulator data only, low |
| Orc Centurion | 3-6 | roamingPlaceholder | g9006: 332597, 332605, 332608 and 4 more | a bat 15, a deathfist pawn 10, a fire beetle 10, Deathfist Pawn 10, a large rat 19, a myotis bat 19 and 3 more | 3 | 0.15 | 36 | 81, 75, 76, 77, 78, 35, 36 | emulator data only, low |
| Orc Centurion | 3-6 | roamingPlaceholder | g9010: 332614, 332617, 332621 and 6 more | a bat 19, a deathfist pawn 10, a fire beetle 10, Deathfist Pawn 10, a large rat 19, a myotis bat 19 and 2 more | 3 | 0.19 | 36 | 36, 37, 38, 39, 40, 41, 42, 4, 72 | emulator data only, low |
| Bello Fruegnos | 35-35 | stationaryPlaceholder | g9132: 332675 | Tyrsa Henic 50 | 50 | 0.35 | 640 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: freportw/Guard_Alayle.lua:20 | Krazen Loosh (9143) | -154, -55, -10 | 87 |
| takp-quests: freportw/Shintl_Lowbrew.lua:21 | Hollish Tnoops (9144) | 704, -554, -24 | 86 |
| takp-quests: freportw/Sir_Lucan_D-Lere.lua:10 | Sir Lucan D`Lere (9147) | ?, ?, ? | 0 |
| peq-quests: freportw/Guard_Alayle.lua:23 | Krazen Loosh (9143) | -154, -55, -10 | 87 |
| peq-quests: freportw/Lythe_Songbird.lua:26 | unresolved (computed) | ?, ?, ? | 382256 |
| peq-quests: freportw/Sir_Lucan_D-Lere.lua:11 | Sir Lucan D`Lere (9147) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 7 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 81 | circular | after the last waypoint it goes to the first | 186 | 655 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 189 | 939 | none | 1 |
| 28 | circular | after the last waypoint it goes to the first | 164 | 532 | none | 1 |
| 83 | circular | after the last waypoint it goes to the first | 16 | 129 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 162 | 680 | none | 1 |
| 30 | circular | after the last waypoint it goes to the first | 183 | 536 | none | 1 |
| 84 | circular | after the last waypoint it goes to the first | 9 | 143 | none | 1 |
| 31 | circular | after the last waypoint it goes to the first | 169 | 655 | none | 1 |
| 75 | circular | after the last waypoint it goes to the first | 61 | 322 | none | 1 |
| 32 | circular | after the last waypoint it goes to the first | 180 | 880 | none | 1 |
| 82 | circular | after the last waypoint it goes to the first | 24 | 299 | none | 1 |
| 76 | circular | after the last waypoint it goes to the first | 142 | 723 | none | 1 |
| 77 | circular | after the last waypoint it goes to the first | 3 | 107 | none | 1 |
| 33 | circular | after the last waypoint it goes to the first | 176 | 582 | none | 1 |
| 34 | circular | after the last waypoint it goes to the first | 153 | 612 | none | 1 |
| 78 | circular | after the last waypoint it goes to the first | 11 | 164 | none | 1 |
| 35 | circular | after the last waypoint it goes to the first | 190 | 444 | none | 1 |
| 36 | circular | after the last waypoint it goes to the first | 183 | 581 | none | 2 |
| 5 | circular | after the last waypoint it goes to the first | 193 | 393 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 160 | 719 | none | 1 |
| 37 | circular | after the last waypoint it goes to the first | 149 | 781 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 178 | 647 | none | 1 |
| 38 | circular | after the last waypoint it goes to the first | 140 | 655 | none | 1 |
| 39 | circular | after the last waypoint it goes to the first | 63 | 383 | none | 1 |
| 40 | circular | after the last waypoint it goes to the first | 182 | 509 | none | 1 |
| 41 | circular | after the last waypoint it goes to the first | 168 | 798 | none | 1 |
| 42 | circular | after the last waypoint it goes to the first | 64 | 227 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 199 | 584 | none | 1 |
| 72 | circular | after the last waypoint it goes to the first | 23 | 200 | none | 1 |
| 64 | circular | after the last waypoint it goes to the first | 15 | 59 | none | 1 |
| 65 | circular | after the last waypoint it goes to the first | 21 | 62 | none | 1 |
| 66 | circular | after the last waypoint it goes to the first | 23 | 92 | none | 1 |
| 68 | circular | after the last waypoint it goes to the first | 17 | 112 | none | 1 |
| 46 | circular | after the last waypoint it goes to the first | 36 | 101 | none | 1 |
| 44 | circular | after the last waypoint it goes to the first | 22 | 215 | none | 1 |
| 45 | circular | after the last waypoint it goes to the first | 31 | 223 | none | 1 |
| 43 | circular | after the last waypoint it goes to the first | 18 | 372 | none | 1 |
| 62 | circular | after the last waypoint it goes to the first | 26 | 181 | none | 1 |
| 80 | circular | after the last waypoint it goes to the first | 14 | 120 | none | 1 |
| 79 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 87 | random | picks any other waypoint | 12 | 54 | none | 1 |
| 89 | patrol | reverses at each end | 14 | 226 | none | 1 |
| 88 | patrol | reverses at each end | 7 | 116 | none | 1 |

## Problems found

weightSum 5. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
