# Plane of Sky (`airplane`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Era: opened 2000-01-20 (medium confidence). Plane of Sky.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 120 | 115 |
| Path grids | 48 (458 waypoints) | 47 |
| Same place within 5 units | 59 | |
| Groups with several entries | 1 of 55 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 4 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 89, questNpc 16, named 9, guard 5, merchant 1.

Respawn seconds in TAKP: 43200 ± 3600 (54), 28800 ± 900 (26), 1200 (17), 14400 ± 32 (17), 86400 (2), 7200 (1), 23400 (1), 604800 ± 43200 (1), 14400 ± 150 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 75 of 120 TAKP points. The next best convention supports 3. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 27 have geometry overhead, and 120 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

No EQ Atlas page was found.

[EQL Wiki](https://eqlwiki.com/Plane_of_Sky) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 8:00:00, and warns that it is unreliable. TAKP's most common timer is 43200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Key Master | 71056 | 55 | 1385, 601, -654 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| a watchful guard | 71035 | 54-56 | 434, 511, -39; 391, 222, -67; 838, 560, 31 and 2 more | 2, 1, 3, 12 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Gorgalosk | 71021 | 60 | 608, 290, -54 | - |
| Dason Goldblade | 71037 | 55 | 1340, 564, -766 | - |
| Cilin Spellsinger | 71042 | 55 | 1380, 660, -766 | - |
| Strandar Pinemist | 71043 | 55 | 1320, 564, -766 | - |
| Medicine Man Veetra | 71044 | 55 | 1400, 640, -766 | - |
| Torgon Blademaster | 71045 | 55 | 1400, 564, -766 | - |
| Holwin | 71046 | 55 | 1325, 660, -766 | - |
| Wizard Schrock | 71047 | 55 | 1305, 580, -766 | - |
| Sarkis Ebonblade | 71048 | 55 | 1360, 564, -766 | - |
| Enchanter Jolas | 71049 | 55 | 1305, 630, -766 | - |
| Magus Frinon | 71050 | 55 | 1305, 605, -766 | - |
| Thalik Silenthand | 71051 | 55 | 1380, 564, -766 | - |
| Josin Faithbringer | 71052 | 55 | 1350, 660, -766 | - |
| Drakis Bloodcaster | 71053 | 55 | 1305, 655, -766 | - |
| Ranger Spirit | 71054 | 55 | 1400, 610, -766 | - |
| Kihun Solstin | 71055 | 61 | 1467, 654, -765 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| an azarack | mob | 71031, 71111 | 53-53 | 9 |
| an undine spirit | mob | 71000 | 53-53 | 8 |
| a heartsbane drake | mob | 71004 | 56-56 | 8 |
| a thunder spirit | mob | 71033 | 50-50 | 8 |
| a greater sphinx | mob | 71001 | 54-54 | 7 |
| a fatestealer drake | mob | 71003 | 58-58 | 6 |
| a shimmering meteor | mob | 71041 | 55-55 | 5 |
| a windrider drake | mob | 71002 | 60-60 | 4 |
| a sprited harpie | mob | 71024 | 54-56 | 4 |
| a gorgalask | mob | 71030 | 54-56 | 4 |
| a spiroc vanquisher | mob | 71009, 71020, 71022 | 58-58 | 3 |
| a soul carrier | mob | 71017 | 52-52 | 3 |
| an essence harvester | mob | 71018 | 52-52 | 3 |
| a crystaline cloud | mob | 71062 | 53-53 | 3 |
| a gust of wind | mob | 71028 | 53-53 | 2 |
| a blade storm | mob | 71038 | 59-60 | 2 |
| a spiroc banisher | mob | 71007 | 52-52 | 1 |
| a spiroc arbiter | mob | 71008 | 52-52 | 1 |
| a spiroc revolter | mob | 71010 | 52-52 | 1 |
| a spiroc expulser | mob | 71011 | 52-52 | 1 |
| a spiroc walker | mob | 71014 | 52-52 | 1 |
| a spiroc caller | mob | 71015 | 52-52 | 1 |
| heart harpie | mob | 71019 | 58-58 | 1 |
| an avenging gazer | mob | 71027 | 59-59 | 1 |
| a thunder spirit princess | mob | 71032 | 53-53 | 1 |
| a presence | mob | 71066 | 50-50 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Bzzazzt | 50-50 | fixed | g71105: 364312 |  | 100 | 0.86 | 43200 ± 3600 | - | emulator data only, low |
| Bzzazzt | 50-50 | fixed | g222519: 364327 |  | 100 | 0.86 | 43200 ± 3600 | - | emulator data only, low |
| Bzzazzt | 50-50 | fixed | g222518: 364329 |  | 100 | 0.86 | 43200 ± 3600 | - | emulator data only, low |
| The Spiroc Lord | 63-63 | fixed | g71012: 364318 |  | 100 | 0.86 | 43200 ± 3600 | - | emulator data only, low |
| The Spiroc Guardian | 60-60 | fixed | g71013: 364319 |  | 100 | 0.86 | 43200 ± 3600 | - | emulator data only, low |
| The Gale Caller | 55-55 | fixed (later era) | g71016: 364313 |  | 100 | 0 | 43200 ± 3600 | 24 | emulator data only, low |
| The Storm Mistress | 55-55 | fixed (later era) | g71039: 364385 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Noble Dojorn | 63-63 | fixed | g71057: 364256 |  | 100 | 0.86 | 604800 ± 43200 | - | emulator data only, low |
| Eye of Veeshan | 70-70 | fixed | g71065: 364362 |  | 100 | 0.86 | 23400 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: airplane/71005.lua:2 | Bazzzazzt (71103) | ?, ?, ? | 0 |
| takp-quests: airplane/71005.lua:3 | Bazzzazzt (71103) | ?, ?, ? | 0 |
| takp-quests: airplane/71006.lua:2 | Bazzzazzt (71106) | ?, ?, ? | 0 |
| takp-quests: airplane/71006.lua:3 | Bazzzazzt (71106) | ?, ?, ? | 0 |
| takp-quests: airplane/71006.lua:4 | Bazzzazzt (71106) | ?, ?, ? | 0 |
| takp-quests: airplane/71103.lua:2 | Bizazzzt (71102) | ?, ?, ? | 0 |
| takp-quests: airplane/71105.lua:2 | Bazzzazzt (71107) | ?, ?, ? | 0 |
| takp-quests: airplane/71107.lua:2 | Bzzzt (71101) | ?, ?, ? | 0 |
| takp-quests: airplane/an_azarack.lua:3 | Protector of Sky (71059) | -386, -236, -317 | 0 |
| takp-quests: airplane/an_essence_carrier.lua:2 | an essence tamer (71071) | ?, ?, ? | 0 |
| takp-quests: airplane/an_essence_harvester.lua:2 | a soul harvester (71110) | ?, ?, ? | 0 |
| takp-quests: airplane/an_essence_harvester.lua:3 | a soul harvester (71110) | ?, ?, ? | 0 |
| takp-quests: airplane/a_presence.lua:6 | Gwan (71069) | ?, ?, ? | 0 |
| takp-quests: airplane/a_soul_carrier.lua:3 | an essence carrier (71070) | ?, ?, ? | 0 |
| takp-quests: airplane/a_soul_carrier.lua:4 | an essence carrier (71070) | ?, ?, ? | 0 |
| takp-quests: airplane/a_soul_harvester.lua:2 | a soul tamer (71100) | ?, ?, ? | 0 |
| takp-quests: airplane/a_thunder_spirit_princess.lua:15 | Gkzzallk (71073) | 287.9, 662.5, -54.1 | 0 |
| takp-quests: airplane/Bzzzt.lua:2 | Bazzt Zzzt (71072) | ?, ?, ? | 0 |
| takp-quests: airplane/Cilin_Spellsinger.lua:19 | Clarisa Spiritsong (71081) | 660.7, 1388.9, -766.9 | 0 |
| takp-quests: airplane/Cilin_Spellsinger.lua:23 | Denise Songweaver (71082) | 660.7, 1368.4, -766.9 | 0 |
| takp-quests: airplane/Dason_Goldblade.lua:19 | Gregori Lightbringer (71089) | 563, 1331.1, -766.9 | 0 |
| takp-quests: airplane/Dason_Goldblade.lua:23 | Dirkog Steelhand (71077) | 563, 1331.1, -766.9 | 0 |
| takp-quests: airplane/Dirkog_Steelhand.lua:28 | Inte Akera (71091) | -586, 767, 176 | 0 |
| takp-quests: airplane/Drakis_Bloodcaster.lua:20 | Jzil GSix (71074) | 654.9, 1305, -762.2 | 0 |
| takp-quests: airplane/Drakis_Bloodcaster.lua:24 | Dugaas Helpyre (71084) | 661.6, 1305, -762.2 | 0 |
| takp-quests: airplane/Enchanter_Jolas.lua:19 | Enderbite (71085) | 640, 1303.2, -766.9 | 0 |
| takp-quests: airplane/Enchanter_Jolas.lua:23 | Lelulean (71104) | 640, 1303.2, -766.9 | 0 |
| takp-quests: airplane/Holwin.lua:19 | Wu the Enlightened (71097) | 660, 1332.3, -766.9 | 0 |
| takp-quests: airplane/Holwin.lua:23 | Ton Po (71096) | 660, 1315, -766.9 | 0 |
| takp-quests: airplane/Josin_Faithbringer.lua:20 | Alan Harten (71080) | 660.7, 1361.6, -766.9 | 0 |
| takp-quests: airplane/Josin_Faithbringer.lua:24 | Deric Lennox (71083) | 660.7, 1338, -766.9 | 0 |
| takp-quests: airplane/Key_Master.lua:24 | Keeper of Souls (71075) | -1484, 720, 146 | 0 |
| takp-quests: airplane/Kihun_Solstin.lua:7 | Master of Elements (71040) | 604.5, 1346.3, -766 | 0 |
| takp-quests: airplane/Kihun_Solstin.lua:16 | Master of Elements (71040) | 604.5, 1346.3, -766 | 0 |
| takp-quests: airplane/Magus_Frinon.lua:19 | Frederic Calermin (71088) | 614.5, 1304.1, -766.9 | 0 |
| takp-quests: airplane/Magus_Frinon.lua:23 | Roanis Elindar (71094) | 614.5, 1304.1, -766.9 | 0 |
| takp-quests: airplane/Medicine_Man_Veetra.lua:19 | Gina McStargan (71087) | 631.9, 1401.9, -766.9 | 0 |
| takp-quests: airplane/Medicine_Man_Veetra.lua:23 | Ooga (71093) | 653.4, 1399, -766.9 | 0 |
| takp-quests: airplane/Noble_Dojorn.lua:2 | Overseer of Air (71034) | -540.6, 767.1, 174.1 | 0 |
| takp-quests: airplane/Overseer_of_Air.lua:17 | the Hand of Veeshan (71060) | -1462.2, -270.1, 1250.9 | 48 |
| takp-quests: airplane/Ranger_Spirit.lua:19 | Relinin Skyrunner (71095) | 617.1, 1399.5, -766.9 | 0 |
| takp-quests: airplane/Ranger_Spirit.lua:23 | Gordon Treecaller (71090) | 592.8, 1400.1, -766.9 | 0 |
| takp-quests: airplane/Sarkis_Ebonblade.lua:20 | Gragrot (71063) | 563.3, 1351.9, -766.9 | 0 |
| takp-quests: airplane/Sarkis_Ebonblade.lua:24 | Tynicon DLin (71098) | 563.3, 1351.9, -766.9 | 0 |
| takp-quests: airplane/Strandar_Pinemist.lua:20 | Will Treewalker (71099) | 563, 1311.4, -766.9 | 0 |
| takp-quests: airplane/Strandar_Pinemist.lua:24 | Fenalla Moonshadow (71086) | 562.5, 1329.3, -766.9 | 0 |
| takp-quests: airplane/Thalik_Silenthand.lua:20 | Rayne (71061) | 563.3, 1372.6, -766.9 | 0 |
| takp-quests: airplane/Thalik_Silenthand.lua:24 | Kendrick (71068) | 563.3, 1372.6, -766.9 | 0 |
| takp-quests: airplane/Torgon_Blademaster.lua:20 | Falorn (71067) | 563.3, 1392.4, -766.9 | 0 |
| takp-quests: airplane/Torgon_Blademaster.lua:24 | Ogog (71064) | 563.3, 1392.4, -766.9 | 0 |
| takp-quests: airplane/Wizard_Schrock.lua:20 | Neasin Leornic (71092) | 585, 1304.3, -766.9 | 0 |
| takp-quests: airplane/Wizard_Schrock.lua:24 | Abec Ianor (71079) | 585, 1304.3, -766.9 | 0 |
| peq-quests: airplane/#Sister_of_the_Spire.lua:3 | Sirran the Lunatic (71058) | -960, -1037, 1093 | 0 |
| peq-quests: airplane/71005.lua:2 | Bazzzazzt (71103) | ?, ?, ? | 0 |
| peq-quests: airplane/71005.lua:3 | Bazzzazzt (71103) | ?, ?, ? | 0 |
| peq-quests: airplane/71006.lua:2 | Bazzzazzt (71106) | ?, ?, ? | 0 |
| peq-quests: airplane/71006.lua:3 | Bazzzazzt (71106) | ?, ?, ? | 0 |
| peq-quests: airplane/71006.lua:4 | Bazzzazzt (71106) | ?, ?, ? | 0 |
| peq-quests: airplane/71103.lua:2 | Bizazzzt (71102) | ?, ?, ? | 0 |
| peq-quests: airplane/71105.lua:2 | Bazzzazzt (71107) | ?, ?, ? | 0 |

54 more are in checks.json.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 23 | random | picks any other waypoint | 63 | 387 | 1, 2, 3, 4, 5, 6, 7, 8 and 51 more | 9 |
| 37 | circular | after the last waypoint it goes to the first | 9 | 368 | none | 1 |
| 38 | circular | after the last waypoint it goes to the first | 12 | 329 | none | 1 |
| 39 | circular | after the last waypoint it goes to the first | 7 | 379 | none | 1 |
| 40 | circular | after the last waypoint it goes to the first | 8 | 315 | none | 1 |
| 45 | circular | after the last waypoint it goes to the first | 12 | 245 | none | 2 |
| 31 | circular | after the last waypoint it goes to the first | 12 | 278 | none | 1 |
| 46 | circular | after the last waypoint it goes to the first | 10 | 371 | none | 1 |
| 41 | circular | after the last waypoint it goes to the first | 18 | 268 | none | 1 |
| 32 | circular | after the last waypoint it goes to the first | 5 | 401 | none | 1 |
| 42 | circular | after the last waypoint it goes to the first | 7 | 305 | none | 1 |
| 33 | circular | after the last waypoint it goes to the first | 9 | 256 | none | 1 |
| 43 | circular | after the last waypoint it goes to the first | 12 | 246 | none | 1 |
| 34 | circular | after the last waypoint it goes to the first | 6 | 399 | none | 1 |
| 35 | circular | after the last waypoint it goes to the first | 8 | 343 | none | 1 |
| 44 | circular | after the last waypoint it goes to the first | 8 | 258 | none | 1 |
| 47 | circular | after the last waypoint it goes to the first | 10 | 256 | none | 1 |
| 36 | circular | after the last waypoint it goes to the first | 7 | 260 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 3 | 148 | none | 1 |
| 16 | circular | after the last waypoint it goes to the first | 3 | 187 | none | 1 |
| 20 | circular | after the last waypoint it goes to the first | 3 | 298 | none | 1 |
| 24 | circular | after the last waypoint it goes to the first | 8 | 354 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 3 | 130 | 1 | 1 |
| 14 | circular | after the last waypoint it goes to the first | 3 | 134 | 3 | 1 |
| 21 | circular | after the last waypoint it goes to the first | 2 | 395 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 12 | 399 | none | 1 |
| 19 | circular | after the last waypoint it goes to the first | 3 | 159 | none | 1 |
| 18 | circular | after the last waypoint it goes to the first | 3 | 172 | none | 1 |
| 22 | circular | after the last waypoint it goes to the first | 4 | 521 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 11 | 306 | 1 | 1 |
| 28 | circular | after the last waypoint it goes to the first | 9 | 427 | none | 1 |
| 25 | circular | after the last waypoint it goes to the first | 11 | 586 | 1 | 1 |
| 26 | circular | after the last waypoint it goes to the first | 11 | 411 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 6 | 304 | none | 1 |
| 2 | random | picks any other waypoint | 8 | 589 | none | 1 |
| 1 | random | picks any other waypoint | 11 | 396 | none | 1 |
| 8 | random | picks any other waypoint | 10 | 427 | none | 1 |
| 49 | circular | after the last waypoint it goes to the first | 17 | 106 | 2, 5, 8, 11, 12, 15 | 2 |
| 3 | random | picks any other waypoint | 11 | 442 | none | 1 |
| 4 | random | picks any other waypoint | 10 | 844 | none | 1 |
| 12 | random | picks any other waypoint | 10 | 416 | none | 1 |
| 9 | random | picks any other waypoint | 10 | 612 | none | 1 |
| 7 | random | picks any other waypoint | 9 | 406 | none | 1 |
| 11 | random | picks any other waypoint | 8 | 515 | none | 1 |
| 30 | patrol | reverses at each end | 5 | 124 | none | 1 |
| 10 | random | picks any other waypoint | 11 | 530 | none | 1 |
| 6 | random | picks any other waypoint | 10 | 511 | none | 1 |
| 5 | random | picks any other waypoint | 10 | 496 | none | 1 |

## Problems found

floorMismatch 60. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
