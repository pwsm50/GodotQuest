# Erudin (`erudnext`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 110 | 101 |
| Path grids | 11 (290 waypoints) | 20 |
| Same place within 5 units | 83 | |
| Groups with several entries | 4 of 92 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 5 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 40, animal 21, trainer 17, guard 14, questNpc 10, named 5, invisibleTrigger 3.

Respawn seconds in TAKP: 1200 (108), 150 (1), 380 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 95 of 110 TAKP points. The next best convention supports 10. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

24 points are in water, 60 have geometry overhead, and 62 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/erudin.html) (text 03/28/00, map 12/23/01). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Erudin) zone page timer: 24:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40 sharks, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Chembla Ellent | 24014 | 35 | -1047, -243, 84 | - |
| Ignacia Rellasp | 24015 | 24 | -1092, -222, 84 | - |
| Qualtis Weslent | 24016 | 24 | -1110, -252, 84 | - |
| Weltria Ostriss | 24017 | 35 | -1110, -241, 84 | - |
| Sornita Eltern | 24018 | 35 | -1108, -229, 84 | - |
| Altrusan Belstince | 24019 | 24 | -1104, -212, 52 | - |
| Tollari Mistell | 24020 | 24 | -1068, -257, 52 | - |
| Raine Beteria | 24021 | 35 | -1049, -211, 68 | - |
| Issibla Belstince | 24022 | 35 | -1030, -373, 68 | - |
| Kathar Varselli | 24023 | 24 | -1065, -416, 52 | - |
| Selint Chency | 24024 | 24 | -635, -45, 68 | - |
| Junice Weslent | 24025 | 35 | -697, -53, 68 | - |
| Alysa Eltern | 24026 | 35 | -708, -55, 68 | - |
| Stolace Printell | 24027 | 24 | -719, -56, 68 | - |
| Mertitt Phentilly | 24028 | 24 | -742, -53, 68 | - |
| Syra Printell | 24029 | 35 | -735, -45, 68 | - |
| Lissa Respelti | 24030 | 35 | -650, -43, 68 | - |
| Gayle Weaven | 24040 | 45 | 245, 88, 20 | - |
| Shinan Orefinder | 24041 | 45 | -682, -245, 53 | - |
| Ayth Niphiria | 24042 | 22 | -621, -82, 68 | - |
| Fhania Aserdon | 24049 | 28 | -1093, -469, 52 | - |
| Beth Breadmaker | 24059 | 45 | 136, 109, 20 | - |
| Palus Weaponsmith | 24060 | 45 | -1022, -93, 52 | - |
| Nerth Sailwind | 24061 | 45 | 232, 96, 20 | - |
| Monita Weaver | 24062 | 45 | -898, -158, 52 | - |
| Ghemna Nyjuss | 24066 | 26 | -1069, -397, 52 | - |
| Helia BlueHawk | 24067 | 20 | -1185, -332, 52 | - |
| Geoard BlueHawk | 24068 | 25 | -1175, -329, 52 | - |
| Luren Renthalis | 24070 | 45 | -1155, -60, 68 | - |
| Teria Finleather | 24071 | 45 | -955, -97, 52 | - |
| Borge Finleather | 24072 | 45 | -993, -77, 52 | - |
| Reihan Wilhemson | 24074 | 45 | -905, -87, 52 | - |
| Galbasi Weaver | 24075 | 45 | -753, -105, 53 | - |
| Demicla Tanner | 24076 | 45 | -688, -100, 53 | - |
| Jagen Kindlor | 24078 | 45 | -708, -285, 52 | - |
| Dunore Steelfinger | 24079 | 45 | -724, -285, 52 | - |
| Stella Breezemoon | 24080 | 28 | -620, -76, 68 | - |
| Kisrin Breezeshadow | 24084 | 45 | 230, -4, 20 | - |
| Reko Saltamer | 24085 | 45 | 207, -4, 20 | - |
| Rem Knarjon | 24114 | 25 | -623, -71, 68 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Nolusia Finharn | 24003 | 61 | -1098, -103, 68 | - |
| Jras Solsier | 24043 | 61 | -601, -134, 68 | - |
| Reklon Gnallen | 24044 | 61 | -723, -88, 68 | - |
| Vynon Estaliun | 24045 | 61 | -754, -111, 53 | - |
| Cipse Tospyr | 24046 | 61 | -681, -70, 68 | - |
| Lumi Stergnon | 24047 | 61 | -645, -89, 68 | - |
| Rarnan Lapice | 24048 | 61 | -731, -86, 68 | - |
| Dleria Mausrel | 24050 | 61 | -1063, -421, 68 | - |
| Zure Bavuior | 24051 | 61 | -1121, -427, 52 | - |
| Mikeana Tolstaub | 24052 | 61 | -1114, -368, 68 | - |
| Tiam Khonsir | 24053 | 61 | -1122, -417, 52 | - |
| Laoni Reista | 24054 | 61 | -1108, -398, 52 | - |
| Breya Nostulia | 24055 | 61 | -1061, -386, 68 | - |
| Gans Paust | 24063 | 61 | -1044, -383, 73 | - |
| Depnar Bulrious | 24064 | 61 | -649, -41, 68 | - |
| Weligon Steelherder | 24065 | 61 | -1040, -394, 52 | - |
| Leraena Shelyrak | 24081 | 61 | -648, -90, 68 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Sentinel Venci | 24069 | 30 | -1223, -315, 52 | - |
| Sentinel Demitri | 24073 | 30 | -1001, -152, 52 | - |
| Sentinel Phylos | 24077 | 30 | -729, -261, 52 | - |
| Sentinel Polix | 24082 | 30 | -54, -21, 26 | - |
| Sentinel Silvis | 24083 | 30 | -54, 6, 26 | - |
| Sentinel Gressio | 24086 | 30 | 264, 55, 20 | - |
| Sentinel Tybal | 24087 | 30 | -948, -319, 68 | 12 |
| Sentinel Malvol | 24088 | 30 | -753, -252, 53 | 13 |
| Sentinel Cymbelin | 24089 | 30 | -730, -234, 53 | 14 |
| Sentinel Ursulo | 24090 | 30 | -391, 57, 32 | 15 |
| Sentinel Aegeo | 24091 | 30 | -81, -43, 40 | 16 |
| Sentinel Mercutil | 24092 | 30 | 18, -5, 20 | 17 |
| Sentinel Belario | 24093 | 30 | 147, -48, 7 | 18 |
| Sentinel Adrial | 24094 | 30 | 166, -330, 20 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Camin | 24004 | 50 | -1165, -12, 84 | - |
| Stofo Olan | 24013 | 50 | -1108, -69, 84 | - |
| Tomekeeper Danl | 24034 | 35 | -1092, -242, 68 | - |
| Soulbinder Altira Mamar | 24035 | 1 | -114, -54, 40 | - |
| Illithi Nollith | 24036 | 20 | -1073, -216, 52 | - |
| Tol Nicelot | 24037 | 20 | -1096, -232, 84 | 9 |
| Sinnkin Highbrow | 24038 | 4 | -1052, -254, 84 | - |
| Phloatin Highbrow | 24039 | 17 | -1182, -317, 52 | - |
| Ticar Lorestring | 24097 | 25 | -627, -227, 67 | - |
| Collier | 24102 | 35 | -1169, -71, 84 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a fish | animal | 24011, 24116 | 1-1 | 14 |
| a sand shark | animal | 24058 | 3-5 | 4 |
| a diseased shark | animal | 24120 | 8-12 | 4 |
| a giant piranha | animal | 24009 | 6-9 | 2 |
| a shark | animal | 24105 | 13-17 | 1 |

## Do not render

_ (24109, race 127, body type 66), Reko Saltamer (24118, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Sea King | 50-50 | fixed | g222328: 368020 |  | 100 | 0.95 | 1200 | 22 | emulator data only, low |
| Golden Maiden | 50-50 | fixed | g222329: 368021 |  | 100 | 0.95 | 1200 | 22 | emulator data only, low |
| Buzzlin Bornahm | 24-24 | stationaryPlaceholder | g24000: 330604 | Grendin Maze 50 | 50 | 0.48 | 1200 | - | emulator data only, low |
| Zip Fendil | 2-3 | roamingPlaceholder | g24105: 330619 | Megan Tiglin 10, a shark 50, Genna Lostin 10, Taler Bilge 10, Lenya Wisk 10 | 10 | 0.1 | 150 | 20 | emulator data only, low |
| Grendin Maze | 10-11 | stationaryPlaceholder | g24000: 330604 | Buzzlin Bornahm 50 | 50 | 0.48 | 1200 | - | emulator data only, low |
| Sabrina | 1-1 | fixed | g24056: 330663 |  | 100 | 0.95 | 1200 | - | emulator data only, low |
| Priest of Discord | 50-50 | fixed | g24103: 330711 |  | 100 | 0.95 | 1200 | - | emulator data only, low |
| Megan Tiglin | 2-3 | roamingPlaceholder | g24105: 330619 | Zip Fendil 10, a shark 50, Genna Lostin 10, Taler Bilge 10, Lenya Wisk 10 | 10 | 0.1 | 150 | 20 | emulator data only, low |
| a shark | 13-17 | roamingPlaceholder | g24105: 330619 | Zip Fendil 10, Megan Tiglin 10, Genna Lostin 10, Taler Bilge 10, Lenya Wisk 10 | 50 | 0.48 | 150 | 20 | emulator data only, low |
| Genna Lostin | 2-3 | roamingPlaceholder | g24105: 330619 | Zip Fendil 10, Megan Tiglin 10, a shark 50, Taler Bilge 10, Lenya Wisk 10 | 10 | 0.1 | 150 | 20 | emulator data only, low |
| Taler Bilge | 2-3 | roamingPlaceholder | g24105: 330619 | Zip Fendil 10, Megan Tiglin 10, a shark 50, Genna Lostin 10, Lenya Wisk 10 | 10 | 0.1 | 150 | 20 | emulator data only, low |
| Lenya Wisk | 1-3 | roamingPlaceholder | g24105: 330619 | Zip Fendil 10, Megan Tiglin 10, a shark 50, Genna Lostin 10, Taler Bilge 10 | 10 | 0.1 | 150 | 20 | emulator data only, low |
| a diseased shark | 8-12 | stationaryPlaceholder | g24058: 330610, 330611, 330664 and 1 more | a sand shark 95 | 5 | 0.19 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: erudnext/a_diseased_shark.lua:3 | a young shark (24121) | ?, ?, ? | 0 |
| takp-quests: erudnext/a_diseased_shark.lua:4 | a young shark (24121) | ?, ?, ? | 0 |
| takp-quests: erudnext/a_diseased_shark.lua:5 | a young shark (24121) | ?, ?, ? | 0 |
| peq-quests: erudnext/a_diseased_shark.pl:14 | unresolved (24110) | ?, ?, ? | 15 |
| peq-quests: erudnext/a_diseased_shark.pl:17 | unresolved (24110) | ?, ?, ? | 15 |

## Conditions and clock

Condition 1 Sea_King; Condition 2 Golden_Maiden. EnableSea: hour 19, sets condition 1 to 1; DisableSea: hour 15, sets condition 1 to 0; EnableGolden: hour 15, sets condition 2 to 1; DisableGolden: hour 19, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 23 | random | picks any other waypoint | 30 | 116 | 23, 24, 25, 26, 28, 30 | 6 |
| 20 | oneWayRepop | despawns at the end and starts its respawn timer | 23 | 159 | 2, 3, 4, 5, 6, 7, 8, 9 and 14 more | 1 |
| 9 | circular | after the last waypoint it goes to the first | 32 | 48 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 28 | 78 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 33 | 94 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 30 | 64 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 12 | 293 | none | 1 |
| 16 | circular | after the last waypoint it goes to the first | 14 | 291 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 43 | 210 | none | 1 |
| 18 | circular | after the last waypoint it goes to the first | 34 | 178 | none | 1 |
| 22 | oneWayDepop | despawns at the end | 11 | 567 | 1, 2, 3, 4, 5, 6, 7, 8 and 3 more | 2 |

## Problems found

floorMismatch 3. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
