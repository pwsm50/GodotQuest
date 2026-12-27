# Northern Plains of Karana (`northkarana`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 177 | 156 |
| Path grids | 6 (63 waypoints) | 105 |
| Same place within 5 units | 39 | |
| Groups with several entries | 12 of 45 | |
| Linked pools | 1 | not in export |
| Points gated to a later expansion | 8 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 74, animal 67, merchant 10, questNpc 9, guard 7, named 6, invisibleTrigger 3, trainer 1.

Respawn seconds in TAKP: 100 (139), 360 (26), 7200 (5), 280 (3), 240 (1), 1200 (1), 1440 (1), 1680 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 169 of 177 TAKP points. The next best convention supports 70. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 9 have geometry overhead, and 177 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/northernkarana.html) (text 08/12/02, map 09/01/01). Listed types with no name match in either database: Lion Matriarchs, Lion Patriarchs, Shadow Wolves, Wintermist Wolves, Werewolves, Griffenes, Griffins. Listed notable NPCs with no match: the Fangbreakers, Druid Trainer.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Northern_Plains_of_Karana) zone page timer: 6:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 100 s. Notables with no match: the Fangbreakers, Druid Trainer.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Tak Whistler | 13057 | 45 | -2734, -1467, -7 | - |
| Romi | 13066 | 35 | -617, -200, -7 | - |
| Mrysila | 13067 | 35 | -685, -156, -7 | - |
| Roule | 13068 | 35 | -644, -220, -7 | - |
| Romella | 13069 | 35 | -681, -200, -7 | - |
| Barkeep Milo | 13071 | 45 | 432, 2248, 1 | - |
| Barkeep Jeny | 13072 | 45 | 416, 2222, 1 | - |
| Innkeep Disda | 13073 | 30 | 118, 1382, 0 | - |
| Innkeep James | 13074 | 30 | 156, 1379, 0 | - |
| Bilbis Briar | 13075 | 45 | -4148, 1201, 17 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Briana Treewhisper | 13070 | 61 | -2623, -1383, -8 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Lieutenant Midraim | 13002 | 14 | -167, 1501, -9; -1326, 1662, 16; -2761, 1744, -1 and 7 more | - |
| Guard Shilster | 13021 | 17 | 1380, -2763, -4 | 5 |
| Guard Stanard | 13034 | 30 | -1226, 103, 67 | - |
| Guard Bartley | 13035 | 30 | -1244, 102, 68 | - |
| Guard Fredrick | 13041 | 30 | -4169, 1190, 66 | 2 |
| Guard Oystin | 13054 | 30 | -4216, 1229, -31 | - |
| Guard Westyn | 13055 | 30 | -4215, 1190, -31 | - |
| Watchman Dexlin | 13112 | 35 | -4148, 1201, 17 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Cordelia Minster | 13037 | 18-22 | 497, 2276, -8 | 1 |
| Brother Nallin | 13049 | 31 | -4137, 1211, 17 | - |
| Capt Linarius | 13053 | 45 | -4138, 1218, 66 | - |
| Xanuusus | 13061 | 50 | 1354, 499, 20 | - |
| Bunu Stoutheart | 13062 | 31 | 1218, -1936, 1 | - |
| Fixxin Followig | 13063 | 30 | 1219, -1969, -2 | - |
| Cory Bumbleye | 13064 | 29 | 1218, -1952, -1 | - |
| Nul Aleswiller | 13065 | 35 | 1231, -1943, 0 | - |
| Ezmirella | 13097 | 30 | -613, -131, -7 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a willowisp | mob | 13025 | 9-11 | 77 |
| a silvermist wolf | animal | 13007 | 8-10 | 67 |
| a pincer beetle | animal | 13009 | 10-12 | 67 |
| a lion | animal | 13018 | 8-10 | 67 |
| a lioness | animal | 13107 | 6-8 | 67 |
| a griffawn | mob | 13003 | 13-17 | 35 |
| a borer beetle | animal | 13004 | 14-16 | 35 |
| a grizzly bear | animal | 13020 | 9-11 | 35 |
| a scythe beetle | animal | 13039 | 17-19 | 35 |
| a highland lion | animal | 13031 | 13-15 | 32 |
| a griffon | mob | 13005 | 33-37 | 12 |
| a skeleton | mob | 13056 | 4-6 | 12 |
| a zombie | mob | 13156 | 6-10 | 12 |
| a griffenne | mob | 13029 | 23-26 | 10 |
| a hill giant | mob | 13267 | 33-37 | 10 |
| a raider | mob | 13090, 13271, 13272, 13273, 13276, 13277 | 9-12 | 7 |
| a ghoul | mob | 13278 | 13-17 | 7 |
| a farmer | mob | 13014, 13027 | 4-6 | 5 |
| a druid | mob | 13001, 13008, 13010, 13011, 13012, 13013, 13048, 13269 | 23-26 | 4 |
| a treant | mob | 13052 | 23-27 | 4 |
| withered treant | mob | 13274 | 60-60 | 1 |

## Do not render

Norrath Scion (13087, race 127, body type 66), The Norrath Spires (13106, race 127, body type 66), A Mystic Voice (13114, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Swiftclaw | 12-12 | roamingPlaceholder | g222503: 342589, 342590, 342593 and 9 more | a griffawn 24, a borer beetle 24, a grizzly bear 24, a scythe beetle 24, Ashenpaw 1, Bristletoe 1 and 1 more | 1 | 0.07 | 100 | - | partly corroborated, low |
| Lieutenant Midraim | 14-14 | roamingPlaceholder | g13025: 342623, 342633, 342637 and 7 more | a griffon 20, a willowisp 20, a griffenne 20, a highland lion 15, GrimFeather 5, Timbur the Tiny 2 and 1 more | 2.11 | 0.12 | 100 | - | partly corroborated, low |
| Zahal the Vile | 30-30 | linkedPool (later era) | g13078: 342655, 369129, 369130 and 1 more |  | 100 | 0 | 7200 | 6 | partly corroborated, low |
| Guard Shilster | 17-17 | fixed (later era) | g13021: 342649 |  | 100 | 0 | 1440 | 5 | emulator data only, low |
| Guard Stanard | 30-30 | fixed | g13034: 359413 |  | 100 | 0.59 | 360 | - | emulator data only, low |
| Guard Bartley | 30-30 | fixed | g13035: 342570 |  | 100 | 0.59 | 360 | - | emulator data only, low |
| Cordelia Minster | 18-22 | fixed | g13037: 342635 |  | 100 | 0.59 | 360 | 1 | emulator data only, low |
| Shiel Glimmerspindle | 40-40 | fixed | g13038: 342693 |  | 100 | 0.59 | 1680 | - | emulator data only, low |
| Guard Fredrick | 30-30 | fixed | g13041: 342724 |  | 100 | 0.59 | 360 | 2 | emulator data only, low |
| a treant | 23-27 | roamingPlaceholder | g13048: 342606, 342700, 342701 and 1 more | a druid 8, a druid 8, a druid 8, a druid 8, a druid 8, a druid 8 and 2 more | 36 | 0.85 | 280, 100 | 7, 3 | emulator data only, low |
| Capt Linarius | 45-45 | fixed | g13053: 342692 |  | 100 | 0.59 | 360 | - | emulator data only, low |
| Guard Oystin | 30-30 | fixed | g13054: 342725 |  | 100 | 0.59 | 360 | - | emulator data only, low |
| Guard Westyn | 30-30 | fixed | g13055: 342726 |  | 100 | 0.59 | 360 | - | emulator data only, low |
| Nexus Scion | 66-66 | fixed (later era) | g13060: 342645 |  | 100 | 0 | 100 | - | emulator data only, low |
| Xanuusus | 50-50 | fixed | g13061: 342650 |  | 100 | 0.59 | 7200 | - | partly corroborated, low |
| Bunu Stoutheart | 31-31 | fixed | g13062: 342651 |  | 100 | 0.59 | 360 | - | emulator data only, low |
| Fixxin Followig | 30-30 | fixed | g13063: 342652 |  | 100 | 0.59 | 360 | - | emulator data only, low |
| Cory Bumbleye | 29-29 | fixed | g13064: 342653 |  | 100 | 0.59 | 360 | - | emulator data only, low |
| Nul Aleswiller | 35-35 | fixed | g13065: 342654 |  | 100 | 0.59 | 360 | - | emulator data only, low |
| Ezmirella | 30-30 | fixed | g13097: 342698 |  | 100 | 0.59 | 360 | - | emulator data only, low |
| Ashenpaw | 11-12 | roamingPlaceholder | g222503: 342589, 342590, 342593 and 9 more | Swiftclaw 1, a griffawn 24, a borer beetle 24, a grizzly bear 24, a scythe beetle 24, Bristletoe 1 and 1 more | 1 | 0.07 | 100 | - | partly corroborated, low |
| The Silver Griffon | 40-40 | roamingPlaceholder (later era) | g448206: 11449066 | a griffon 75 | 25 | 0 | 1200 | 6 | partly corroborated, low |
| GrimFeather | 37-37 | roamingPlaceholder (later era) | g13025: 342623, 342633, 342637 and 7 more | Lieutenant Midraim 2, a griffon 20, a willowisp 20, a griffenne 20, a highland lion 15, Timbur the Tiny 2 and 1 more | 5 | 0.3 | 100 | - | emulator data only, low |
| Bristletoe | 13-13 | roamingPlaceholder | g222503: 342589, 342590, 342593 and 9 more | Swiftclaw 1, a griffawn 24, a borer beetle 24, a grizzly bear 24, a scythe beetle 24, Ashenpaw 1 and 1 more | 1 | 0.07 | 100 | - | emulator data only, low |
| Watchman Dexlin | 35-35 | fixed | g13075: 342568 |  | 100 | 0.59 | 360 | - | emulator data only, low |
| Korvik the Cursed | 15-15 | roamingPlaceholder | g222238: 367994 | a griffawn 10, a borer beetle 10, a griffon 3, a silvermist wolf 12, a pincer beetle 12, a lion 8 and 5 more | 1-7h: 0; 8-19h: 8; 20-24h: 0 |  | 100 | - | emulator data only, low |
| Callowwing | 18-18 | roamingPlaceholder | g222503: 342589, 342590, 342593 and 9 more | Swiftclaw 1, a griffawn 24, a borer beetle 24, a grizzly bear 24, a scythe beetle 24, Ashenpaw 1 and 1 more | 1 | 0.07 | 100 | - | emulator data only, low |
| Timbur the Tiny | 20-20 | roamingPlaceholder | g13025: 342623, 342633, 342637 and 7 more | Lieutenant Midraim 2, a griffon 20, a willowisp 20, a griffenne 20, a highland lion 15, GrimFeather 5 and 1 more | 2.11 | 0.12 | 100 | - | emulator data only, low |
| Grimtooth | 22-22 | roamingPlaceholder | g222238: 367994 | a griffawn 10, a borer beetle 10, a griffon 3, a silvermist wolf 12, a pincer beetle 12, a lion 8 and 5 more | 1-7h: 8; 8-19h: 0; 20-24h: 8 |  | 100 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: northkarana/Watchman_Dexlin.lua:51 | a tiny skeleton (13120) | -1839, 829, 18 | 4 |
| takp-quests: northkarana/Watchman_Dexlin.lua:52 | a tiny skeleton (13120) | -2149, 10351, 18 | 4 |
| takp-quests: northkarana/Watchman_Dexlin.lua:53 | a tiny skeleton (13120) | -1713, 1075, 17 | 4 |
| takp-quests: northkarana/Watchman_Dexlin.lua:54 | a tiny skeleton (13120) | -1690, 363, -7 | 4 |
| takp-quests: northkarana/Watchman_Dexlin.lua:55 | a tiny skeleton (13120) | -2604, 222, -44 | 4 |
| takp-quests: northkarana/Zahal_the_Vile.lua:4 | Regis the Reverent (13042) | -1560, 1450, 50 | 0 |
| peq-quests: northkarana/a_dire_griffon.lua:21 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: northkarana/player.lua:6 | unresolved (13123) | 0, 0, -8 | 109 |
| peq-quests: northkarana/Watchman_Dexlin.lua:34 | a tiny skeleton (13120) | -1839, 829, 18 | 106 |
| peq-quests: northkarana/Watchman_Dexlin.lua:35 | a tiny skeleton (13120) | -2149, 10351, 18 | 106 |
| peq-quests: northkarana/Watchman_Dexlin.lua:36 | a tiny skeleton (13120) | -1713, 1075, 17 | 106 |
| peq-quests: northkarana/Watchman_Dexlin.lua:37 | a tiny skeleton (13120) | -1690, 363, -7 | 106 |
| peq-quests: northkarana/Watchman_Dexlin.lua:38 | a tiny skeleton (13120) | -2604, 222, -44 | 106 |
| peq-quests: northkarana/Xanuusus.lua:58 | unresolved (13131) | 345.57, 1290, 22.87 | 0 |
| peq-quests: northkarana/Zahal_the_Vile.lua:4 | Regis the Reverent (13042) | -1560, 1450, 50 | 0 |

## Conditions and clock

Condition 1 NKaranaNightMobs; Condition 2 NKaranaDayMobs. Enable Day: hour 7, sets condition 2 to 1; Disable Day: hour 21, sets condition 2 to 0; Enable Night: hour 21, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 7 | circular | after the last waypoint it goes to the first | 4 | 114 | none | 2 |
| 1 | circular | after the last waypoint it goes to the first | 12 | 4448 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 5 | 6671 | none | 1 |
| 6 | random | picks any other waypoint | 21 | 4958 | none | 5 |
| 3 | circular | after the last waypoint it goes to the first | 16 | 179 | 1, 2, 3, 4, 5, 6, 7, 8 and 8 more | 2 |
| 2 | circular | after the last waypoint it goes to the first | 5 | 622 | none | 1 |

## Problems found

floorMismatch 14. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
