# High Keep (`highkeep`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 113 | 110 |
| Path grids | 9 (170 waypoints) | 9 |
| Same place within 5 units | 107 | |
| Groups with several entries | 13 of 87 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 5 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: guard 51, mob 29, merchant 13, questNpc 10, named 8, trainer 1, banker 1.

Respawn seconds in TAKP: 1410 (42), 1200 (38), 750 (14), 360 (10), 1790 (4), 960 (3), 600 (1), 1880 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 113 of 113 TAKP points. The next best convention supports 57. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 113 have geometry overhead, and 113 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/highkeep.html) (text 09/01/01, map 02/10/01). Listed types with no name match in either database: none. Listed notable NPCs with no match: Oven.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/High_Keep) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 10:00 goblins, 18:00 guards and bards, 24:00 entrance guards, 6:00 nobles, and warns that it is unreliable. TAKP's most common timer is 1410 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Baker Jena | 6049 | 40 | 46, -259, 30 | - |
| Merchant Dominik | 6050 | 40 | 37, 31, -2 | - |
| Grahm Embersmith | 6052 | 40 | 29, -266, -10 | - |
| Jail Clerk Maryl | 6058 | 40 | 3, -363, -10 | - |
| Bank Clerk Jaylin | 6059 | 25 | -28, -337, -10 | - |
| Miner Harton | 6060 | 45 | 42, -272, -10 | - |
| Tarn Visilin | 6061 | 45 | 65, -222, 4 | - |
| Justin Ryhmes | 6062 | 45 | 62, -220, 4 | - |
| Dealer Shonta | 6064 | 20 | -53, -323, 30 | - |
| Merchant Edina | 6065 | 40 | -96, -293, 4 | - |
| a clerk | 6075 | 45 | -76, -186, 4 | - |
| a dealer | 6076 | 45 | -69, -354, 30; -100, -325, 30 | - |
| Treasurer Lynn | 6077 | 30 | -69, -374, -10 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Ran Flamespinner | 6066 | 61 | -41, -356, 4 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Blayle | 6002 | 20 | -10, -97, 4 | - |
| a body guard | 6003 | 45 | -89, -305, 54 | - |
| a guard | 6014 | 23-27 | -91, -190, 30; -63, -84, 66; 80, -326, 74 and 4 more | - |
| Guard Gechop | 6023 | 27-31 | 105, -184, 74 | 1 |
| Guard Chin | 6031 | 28-32 | -2, -512, -10 | - |
| Captain Bosec | 6034 | 34 | 31, -306, -10 | 5 |
| Captain Boshinko | 6042 | 40 | -63, -62, 18 | - |
| Guard Jaxon | 6099 | 26-30 | 13, -182, 74 | - |
| Guard Bonner | 6101 | 23-27 | -31, -220, 54 | - |
| Guard Yeltin | 6104 | 23-27 | 18, -181, 30 | - |
| Guard Folton | 6105 | 20-24 | 66, -327, 4 | - |
| Guard Heltch | 6106 | 23-27 | 6, -326, 30 | - |
| Guard Golgon | 6107 | 23-27 | 5, -350, 30 | - |
| Guard Drugan | 6112 | 23-27 | -43, -321, 4 | - |
| Guard Lorton | 6113 | 25-29 | 39, -348, 4 | 8 |
| Guard Bach | 6114 | 23-27 | 32, -293, 30 | - |
| Guard Sintra | 6121 | 28-32 | 140, -190, 74 | - |
| Guard Kovan | 6123 | 23-27 | -103, -319, 30 | - |
| Guard Onto | 6127 | 23-27 | -4, -592, -10 | - |
| Guard Ruan | 6129 | 21-25 | -50, -45, 18 | - |
| Guard Diff | 6145 | 23-27 | 4, -207, 30 | - |
| Guard Duras | 6151 | 25-29 | -27, 48, 4 | - |
| Guard Rance | 6152 | 27-31 | 0, 47, 4 | - |
| Guard Lancel | 6154 | 23-27 | 10, -137, 4 | - |
| Guard Bolton | 6155 | 23-27 | 18, -277, -10 | - |
| a Pickclaw guard | 6156 | 25 | -39, -316, -77; -22, -302, -77; -62, -313, -77 and 9 more | - |
| Guard Sydl | 6158 | 28-32 | -133, -219, 74 | - |
| Guard Mytin | 6159 | 28-32 | 33, -110, 66 | - |
| Guard Dwight | 6160 | 28-32 | -89, -306, 74 | - |
| Guard Clyzen | 6161 | 23-27 | -16, -268, 54 | - |
| Guard Antilles | 6162 | 27-31 | 10, -210, 74 | - |
| Guard Anleal | 6163 | 28-32 | -76, -304, 74 | - |
| Guard Chopin | 6164 | 23-27 | 6, -298, 30 | - |
| Guard Dister | 6165 | 22-26 | 43, -203, 4 | - |
| Guard Qanyl | 6166 | 26-30 | 9, -171, 66 | - |
| Guard Kheb | 6170 | 28-32 | 8, -306, 74 | - |
| Guard Handy | 6171 | 28-32 | 91, -398, -10 | 3 |
| Guard Wextr | 6177 | 23-27 | -41, -190, 30 | - |
| Guard Xantar | 6178 | 23-27 | 20, -204, 30 | 7 |
| Guard Queztin | 6179 | 23-27 | -41, -288, 54; 6, -198, 54 | 2 |
| Guard Bicker | 6188 | 23-27 | -13, -202, 4 | 9 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Princess Lenya | 6006 | 25 | 84, -203, 74 | - |
| Tearon Bleanix | 6008 | 30 | 9, 54, 4 | - |
| Lozani | 6029 | 30 | 10, -309, 52 | - |
| Lislia Goldtune | 6036 | 25 | 9, -45, -2 | - |
| Rodrick Marslett | 6056 | 13 | 145, -308, -11 | - |
| Lady McCabe | 6067 | 37 | 21, -80, 66 | - |
| Mistress Anna | 6068 | 35 | -77, -86, 66 | - |
| Tearon Bleanix | 6078 | 30 | -18, -295, 54 | - |
| Lucky the Beggar | 6157 | 4-6 | -75, -16, -2 | - |
| Isabella Cellus | 6167 | 38-42 | -59, -305, 30 | 4 |
| Princess Lenia | 6172 | 18-22 | 176, -491, -10 | - |
| Carson McCabe | 6181 | 40 | -63, -84, 66 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a pickclaw cabalist | mob | 6138 | 23-25 | 12 |
| a pickclaw visionary | mob | 6000 | 25-26 | 8 |
| a Pickclaw warrior | mob | 6009, 6041 | 28-33 | 8 |
| a prisoner | mob | 6053 | 8-12 | 6 |
| a pickclaw lookout | mob | 6091 | 22-24 | 6 |
| a pickclaw spiritist | mob | 6193 | 20-22 | 6 |
| a goblin thief | mob | 6040 | 23-25 | 3 |
| a Pickclaw seer | mob | 6084 | 29-31 | 3 |
| a goblin | mob | 6087 | 25-25 | 3 |
| a noble | mob | 6096, 6190 | 38-42 | 3 |
| a crazed goblin | mob | 6116 | 24-26 | 3 |
| a pickclaw raider | mob | 6120 | 31-33 | 3 |
| a kitchen drudge | mob | 6137, 6192 | 8-12 | 3 |
| a lady in waiting | mob | 6020 | 8-12 | 2 |
| an accountant | mob | 6001 | 45-45 | 1 |
| a raider | mob | 6004 | 35-35 | 1 |
| a smuggler | mob | 6005 | 14-14 | 1 |
| a maid | mob | 6168 | 9-11 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a raider | 35-35 | stationaryPlaceholder | g448168: 11448848 | a smuggler 50 | 50 | 0.46 | 1200 | - | emulator data only, low |
| a smuggler | 14-14 | stationaryPlaceholder | g448168: 11448848 | a raider 50 | 50 | 0.46 | 1200 | - | emulator data only, low |
| a guard | 23-27 | stationaryPlaceholder | g222339: 336167 | Tsaria Jnarus 10 | 90 | 0.83 | 1410 | - | emulator data only, low |
| a guard | 23-27 | stationaryPlaceholder | g222338: 336173 | Carson McCabe 15 | 85 | 0.79 | 1410 | - | emulator data only, low |
| a guard | 23-27 | fixed | g6014: 336204, 336205, 336206 and 2 more |  | 100 | 4.63 | 1410 | - | emulator data only, low |
| Lozani | 30-30 | stationaryPlaceholder | g6029: 336157 | a noble 25, a noble 25 | 50 | 0.46 | 360 | - | emulator data only, low |
| a goblin thief | 23-25 | stationaryPlaceholder (later era) | g6116: 336261, 336262, 336263 | a goblin 25, a crazed goblin 65 | 10 | 0 | 960 | - | emulator data only, low |
| Flayer Hopkins | 25-25 | fixed | g6048: 336183 |  | 100 | 0.93 | 1200 | - | emulator data only, low |
| Osargen | 22-22 | fixed | g6051: 336259 |  | 100 | 0.93 | 360 | - | emulator data only, low |
| Aeris Greymalkyn | 37-37 | fixed | g6063: 336166 |  | 100 | 0.93 | 1200 | - | emulator data only, low |
| Lady McCabe | 37-37 | stationaryPlaceholder | g6168: 336174 | a maid 85 | 15 | 0.14 | 1200 | - | emulator data only, low |
| Purchin Oddsbot | 33-35 | fixed | g6074: 336185 |  | 100 | 0.93 | 1200 | - | emulator data only, low |
| a Pickclaw seer | 29-31 | stationaryPlaceholder | g223776: 336239, 336240, 336241 | a pickclaw visionary 7, a Pickclaw warrior 19, a pickclaw raider 45, a pickclaw cabalist 2, a Pickclaw guard 2 | 25 | 0.69 | 750 | - | emulator data only, low |
| a goblin | 25-25 | stationaryPlaceholder (later era) | g6116: 336261, 336262, 336263 | a goblin thief 10, a crazed goblin 65 | 25 | 0 | 960 | - | emulator data only, low |
| a pickclaw raider | 31-33 | stationaryPlaceholder | g223776: 336239, 336240, 336241 | a pickclaw visionary 7, a Pickclaw warrior 19, a Pickclaw seer 25, a pickclaw cabalist 2, a Pickclaw guard 2 | 45 | 1.25 | 750 | - | emulator data only, low |
| Tyrana Slil | 31-32 | fixed | g6132: 336211 |  | 100 | 0.93 | 1200 | 6 | emulator data only, low |
| Dyrna Nlith | 38-42 | fixed | g6134: 336184 |  | 100 | 0.93 | 360 | - | emulator data only, low |
| Starr DreamSpinner | 40-40 | fixed | g6140: 336178 |  | 100 | 0.93 | 1790 | - | emulator data only, low |
| Storm Dragonchaser | 40-40 | fixed | g6141: 336179 |  | 100 | 0.93 | 1790 | - | emulator data only, low |
| a Pickclaw guard | 25-25 | stationaryPlaceholder | g223776: 336239, 336240, 336241 | a pickclaw visionary 7, a Pickclaw warrior 19, a Pickclaw seer 25, a pickclaw raider 45, a pickclaw cabalist 2 | 2 | 0.06 | 750 | - | emulator data only, low |
| a Pickclaw guard | 25-25 | stationaryPlaceholder | g223777: 336242, 336243, 336244 and 2 more | a pickclaw visionary 13, a Pickclaw warrior 60, a pickclaw cabalist 7 | 20 | 0.93 | 750 | - | emulator data only, low |
| a Pickclaw guard | 25-25 | stationaryPlaceholder | g6156: 336247, 336248, 336249 and 1 more | a pickclaw lookout 20, a pickclaw cabalist 25, a pickclaw spiritist 5 | 50 | 1.85 | 750 | - | emulator data only, low |
| Dulcyna Blackhand | 45-45 | stationaryPlaceholder | g222548: 336177 | a lady in waiting 90 | 10 | 0.09 | 1200 | - | emulator data only, low |
| Carson McCabe | 40-40 | stationaryPlaceholder | g222338: 336173 | a guard 85 | 15 | 0.14 | 1410 | - | emulator data only, low |
| Tsaria Jnarus | 43-43 | stationaryPlaceholder | g222339: 336167 | a guard 90 | 10 | 0.09 | 1410 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: highkeep/#Tearon_Bleanix.lua:32 | Princess Lenya (6007) | 52, 13, 3.7 | 0 |
| takp-quests: highkeep/Fenn_Kaedrick.lua:27 | Xentil Herkanon (6185) | -258, -102, 4 | 0 |
| takp-quests: highkeep/Fenn_Kaedrick.lua:28 | Lartin (6186) | -259, -78, 4 | 0 |
| takp-quests: highkeep/Fenn_Kaedrick.lua:29 | Grex (6187) | -240, -78, 4 | 0 |
| takp-quests: highkeep/Rodrick_Marslett.lua:19 | Fenn Kaedrick (6184) | -89.59, -24.55, 83.1 | 0 |
| peq-quests: highkeep/Fenn_Kaedrick.pl:12 | Xentil Herkanon (6185) | -258, -102, 4 | 0 |
| peq-quests: highkeep/Fenn_Kaedrick.pl:13 | Lartin (6186) | -259, -78, 4 | 0 |
| peq-quests: highkeep/Fenn_Kaedrick.pl:14 | Grex (6187) | -240, -78, 4 | 0 |
| peq-quests: highkeep/Rodrick_Marslett.lua:10 | Fenn Kaedrick (6184) | -87, 2, 66 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 4 | circular | after the last waypoint it goes to the first | 17 | 61 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 7 | 145 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 16 | 112 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 9 | 151 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 32 | 131 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 23 | 95 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 27 | 98 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 13 | 57 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 26 | 101 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
