# Butcherblock Mountains (`butcher`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 339 | 392 |
| Path grids | 16 (733 waypoints) | 221 |
| Same place within 5 units | 127 | |
| Groups with several entries | 22 of 116 | |
| Linked pools | 1 | not in export |
| Points gated to a later expansion | 41 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 224, named 35, invisibleTrigger 27, guard 21, merchant 14, questNpc 12, animal 6.

Respawn seconds in TAKP: 350 (118), 570 (101), 150 (66), 720 (33), 360 (7), 1200 (6), 1450 (4), 960 (3), 180 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 309 of 339 TAKP points. The next best convention supports 93. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

11 points are in water, 65 have geometry overhead, and 67 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/butcher) (original date not shown, page edited by its current maintainer Aug 15th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Decaying Skeletons, Aviak Chicks, Krag Aviaks, Royal Aviaks, Aviak Lord, Dwarf Bandits, Giant Skunks. Listed notable NPCs with no match: Glubsink.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Butcherblock_Mountains) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 10:00, 14:00 and 22:00, and warns that it is unreliable. TAKP's most common timer is 350 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Alga Bruntbuckler | 68053 | 41 | -1184, -1956, 0 | - |
| Izbal Brightblaze | 68058 | 41 | -1286, -1971, -1 | - |
| Inudul Dumirgun | 68093 | 40 | 2837, -681, 0 | - |
| Urazun Thranon | 68094 | 41 | 2794, -882, 0 | - |
| Iglan Thranon | 68095 | 32 | 2806, -903, -1 | - |
| Nalda Griststone | 68096 | 39 | 2717, -963, 0 | - |
| Gamin Griststone | 68097 | 41 | 2718, -940, -1 | - |
| Gand Truelink | 68099 | 40 | -1308, -1993, 0 | - |
| Parn Gylwyn | 68106 | 40 | 1465, 2817, 0 | - |
| Fugan Mumfur | 68108 | 32 | -1499, 2876, -1 | - |
| Ellona | 68111 | 45 | -2085, 2016, -1 | - |
| Felen Razdal | 68116 | 40 | 129, 2383, 0 | - |
| Kaila Rucksack | 68175 | 40 | 2795, -696, 0 | - |
| Ayen  Rundlor | 68249 | 38-42 | 2824, -676, 0 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Kizzburr | 68025 | 25 | 1068, -339, -1 | 14 |
| Guard Belg | 68028 | 40 | -104, 127, 0 | - |
| Guard Haldin | 68031 | 40 | -136, 137, -1 | 15 |
| Guard Srinn | 68047 | 40 | 1035, -333, 0 | - |
| Guard Norin | 68067 | 40 | 2073, 407, -1 | - |
| Guard Sornn | 68068 | 40 | 2072, 397, -1 | - |
| Guard Hartt | 68069 | 40 | 1105, 1447, 0 | 173 |
| Guard Dunil | 68074 | 45 | 1346, 2505, -1 | 2 |
| Guard Dunn | 68088 | 45 | 2072, -794, -1 | - |
| Guard Rundul | 68101 | 45 | 1105, 1477, -1 | - |
| Guard Clendin | 68107 | 45 | 1374, 2503, -1 | - |
| Guard Gabel | 68110 | 40 | 2072, -783, -1 | - |
| Guard Armandin | 68117 | 50 | 3041, -223, 2 | - |
| Guard Grae | 68118 | 50 | 3039, -203, 2 | - |
| Guard Haendar | 68119 | 50 | 2890, -239, -1 | - |
| Guard Burr | 68120 | 50 | 2885, -179, -1 | - |
| Guard Mandin | 68165 | 40 | -964, 1, -1 | - |
| Guard Rylin | 68182 | 39 | 1270, 2065, 0 | - |
| Guard Kyte | 68209 | 26 | 83, 2462, -1 | - |
| Guard Gonin | 68217 | 26 | 83, 2443, -1 | - |
| Guard Zyburr | 68256 | 40 | -965, 11, -1 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Glorin Binfurr | 68054 | 35 | 1360, 3263, 10 | - |
| Kanthuk Ogrebane | 68066 | 23 | 2185, 2995, -9 | - |
| Siltria Marwind | 68075 | 25 | 1424, 2712, 2 | - |
| Atwin Keladryn | 68076 | 35 | 1429, 2783, 0 | - |
| Walnan | 68087 | 47 | 1938, 1759, 119 | 3 |
| Dapper Blackhammer | 68089 | 45 | 2053, -814, -1 | - |
| Gibi Bilgum | 68090 | 35 | 2792, -684, 0 | - |
| Alun Bilgum | 68091 | 35 | 2806, -693, 0 | - |
| Dru Razbind | 68098 | 35 | 1606, 2979, 2 | - |
| Kandin Firepot | 68109 | 54 | -1494, 2840, -1 | - |
| Durkis Battlemore | 68113 | 50 | 2042, 402, 0 | - |
| Vedico Windwisper | 68115 | 45 | 1009, 3008, 12 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a large skunk | mob | 68010 | 2-2 | 157 |
| a goblin whelp | mob | 68001 | 1-1 | 143 |
| a decaying dwarf skeleton | mob | 68002 | 1-1 | 141 |
| a Krag chick | mob | 68024 | 3-5 | 141 |
| a rock spiderling | animal | 68007 | 2-2 | 138 |
| a snake | animal | 68005 | 1-1 | 131 |
| a worker scarab | mob | 68004 | 2-2 | 126 |
| a bat | animal | 68008 | 1-1 | 122 |
| a goblin | mob | 68023, 68139 | 4-30 | 76 |
| a giant scarab | mob | 68026 | 7-9 | 71 |
| a dwarf skeleton | mob | 68041 | 5-7 | 66 |
| a large snake | animal | 68000 | 3-5 | 59 |
| a lowland basilisk | mob | 68014 | 7-9 | 58 |
| a large spider | animal | 68057 | 2-4 | 58 |
| an emerald drake | mob | 68335 | 8-10 | 58 |
| a giant bat | animal | 68337 | 5-7 | 52 |
| a Krag elder | mob | 68339 | 8-10 | 52 |
| a goblin grunt | mob | 68081 | 2-4 | 33 |
| a goblin shaman | mob | 68152 | 8-11 | 20 |
| aqua goblin marauder | mob | 68060 | 5-7 | 12 |
| an aqua goblin wizard | mob | 68009 | 13-17 | 6 |
| an aqua goblin | mob | 68140 | 6-10 | 6 |
| an aqua goblin shaman | mob | 68338 | 9-11 | 6 |
| an undead rook | mob | 68151 | 9-11 | 5 |
| an undead pawn | mob | 68158 | 9-11 | 5 |
| an undead bishop | mob | 68199 | 9-11 | 5 |
| an undead knight | mob | 68210 | 9-11 | 5 |
| an undead king | mob | 68250 | 14-16 | 5 |
| a dismal rage initiate | mob | 68172 | 5-7 | 4 |
| a towering brute | mob | 68064 | 11-13 | 3 |
| a goblin warrior | mob | 68141 | 6-8 | 3 |
| an enraged goblin | mob | 68163 | 13-15 | 3 |
| a wandering greenblood | mob | 68183 | 8-11 | 3 |
| a crazed goblin | mob | 68193 | 28-28 | 3 |
| a goblin wizard | mob | 68224 | 9-11 | 3 |
| an orc oracle | mob | 68055 | 11-13 | 2 |
| orc pawn | mob | 68003 | 1-1 | 1 |
| a greedy beggar | mob | 68006 | 1-1 | 1 |
| orc centurion | mob | 68190 | 3-5 | 1 |
| an orc scoutsman | mob | 68200 | 12-12 | 1 |
| orc runner | mob | 68223 | 7-9 | 1 |

## Do not render

Harbormaster Ironbeard (68233, race 127, body type 66), Glisse Bluesea (68236, race 127, body type 66), Emeraldman (68237, race 127, body type 66), Kancompan (68245, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Stormbreaker | 50-50 | fixed | g222308: 368011 |  | 100 | 0.34 | 1200 | 11 | emulator data only, low |
| SirensBane | 50-50 | fixed | g222309: 368012 |  | 100 | 0.34 | 1200 | 11 | emulator data only, low |
| Captains Skiff | 50-50 | fixed (later era) | g222156: 367975 |  | 100 | 0 | 570 | - | emulator data only, low |
| Shuttle I | 50-50 | fixed (later era) | g68244: 326532 |  | 100 | 0 | 570 | - | emulator data only, low |
| Shuttle II | 50-50 | fixed (later era) | g448052: 326528 |  | 100 | 0 | 570 | - | emulator data only, low |
| Shuttle III | 50-50 | fixed (later era) | g448053: 326527 |  | 100 | 0 | 570 | - | emulator data only, low |
| Shuttle IV | 50-50 | fixed (later era) | g448054: 326525 |  | 100 | 0 | 570 | - | emulator data only, low |
| orc pawn | 1-1 | roamingPlaceholder | g222214: 367985 | orc centurion 27, orc runner 46 | 27 | 0.09 | 180 | 4 | emulator data only, low |
| Signus Boran | 35-35 | fixed | g68048: 326441, 326467 |  | 100 | 0.67 | 570 | - | emulator data only, low |
| Delin Ironblend | 35-35 | fixed | g68049: 326546 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Qued | 9-11 | fixed | g222213: 367984 |  | 100 | 0.34 | 720 | 1 | emulator data only, low |
| Doran Glosglen | 35-35 | fixed | g68070: 326571 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Gann Dunbull | 35-35 | fixed | g68071: 326423 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Balen Kalgunn | 35-35 | fixed | g68072: 326316 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Deldryn Splendyr | 25-25 | fixed | g68073: 326587 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Thar Kelgand | 35-35 | fixed | g68078: 326415 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Happ Findlefinn | 35-35 | fixed | g68079: 326450 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Tagnis Ginfarr | 35-35 | fixed | g68082: 326438 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Den Ironblend | 35-35 | fixed | g68083: 326597 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Dalbar Tarbrind | 35-35 | fixed | g68084: 326594 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Lann Dabldrin | 35-35 | fixed | g68085: 326593 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Magnus Boran | 35-35 | fixed | g68102: 326543 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Nyzil Bloodforge | 45-45 | fixed | g68103: 326436 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Darm Dundam | 35-35 | fixed | g68104: 326581 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Ganbar Dundam | 35-35 | fixed | g68105: 326574 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Glubbsink | 15-15 | roamingPlaceholder | g222473: 368090 | an aqua goblin wizard 20, an aqua goblin 50, an aqua goblin shaman 20 | 10 | 0.03 | 360 | 12 | emulator data only, low |
| Corflunk | 7-7 | roamingPlaceholder | g68146: 326510 | a large snake 30, a goblin 65 | 5 | 0.02 | 1200 | 5 | emulator data only, low |
| Zarchoomi | 10-10 | roamingPlaceholder (later era) | g68183: 326357, 326409, 326429 | a goblin shaman 25, a wandering greenblood 70 | 5 | 0 | 720 | 9, 8, 10 | emulator data only, low |
| Zarchoomi | 10-10 | linkedPool | g448179: 11448879, 11448880 | a goblin shaman 95 | 5 | 0.02 | 720 | 9, 10 | emulator data only, low |
| orc centurion | 3-5 | roamingPlaceholder | g222214: 367985 | orc pawn 27, orc runner 46 | 27 | 0.09 | 180 | 4 | emulator data only, low |
| Keldyn Dunfire | 6-8 | fixed | g68191: 326535 |  | 100 | 0.34 | 720 | - | emulator data only, low |
| a crazed goblin | 28-28 | stationaryPlaceholder (later era) | g222155: 326388, 326497, 367974 | a goblin 50 | 50 | 0 | 960 | - | emulator data only, low |
| Peg Leg | 13-15 | fixed | g68201: 326454 |  | 100 | 0.34 | 720 | - | emulator data only, low |
| Margyl Darklin | 9-11 | fixed | g68202: 326376 |  | 100 | 0.34 | 720 | 6 | emulator data only, low |
| Gundl | 9-11 | fixed | g68204: 326477 |  | 100 | 0.34 | 570 | - | emulator data only, low |
| Stump Rundl | 11-13 | fixed | g68211: 326373 |  | 100 | 0.34 | 720 | - | emulator data only, low |
| Crytil Dunfire | 9-11 | fixed | g68212: 326371 |  | 100 | 0.34 | 720 | - | emulator data only, low |
| Glynda Smeltpot | 9-11 | fixed | g68213: 326470 |  | 100 | 0.34 | 720 | 58 | emulator data only, low |
| Glynn Smeltpot | 9-11 | fixed | g68214: 326463 |  | 100 | 0.34 | 720 | - | emulator data only, low |
| Barma Dunfire | 9-11 | fixed | g68215: 326474 |  | 100 | 0.34 | 720 | 60 | emulator data only, low |
| orc runner | 7-9 | roamingPlaceholder | g222214: 367985 | orc pawn 27, orc centurion 27 | 46 | 0.15 | 180 | 4 | emulator data only, low |
| a goblin wizard | 9-11 | stationaryPlaceholder | g68224: 326344, 326377, 326378 | a goblin whelp 10, a goblin 50, a goblin shaman 20 | 20 | 0.2 | 350 | - | emulator data only, low |
| Blyle Bundin | 5-7 | fixed | g68226: 326303 |  | 100 | 0.34 | 570 | 7 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: butcher/Guard_Haldin.lua:5 | a dwarven bandit (68011) | -510, 1094, 8 | 13 |
| takp-quests: butcher/Guard_Kizzburr.lua:5 | a dwarven bandit (68011) | -510, 1094, 8 | 13 |
| takp-quests: butcher/Peg_Leg.lua:3 | a lesser spirit (68251) | ?, ?, ? | 0 |
| peq-quests: butcher/Guard_Haldin.lua:5 | unresolved (68235) | -510, 1094, 8 | 13 |
| peq-quests: butcher/Peg_Leg.lua:2 | a lesser spirit (68251) | ?, ?, ? | 0 |
| peq-quests: butcher/Signus_Boran.lua:28 | unresolved (68266) | ?, ?, ? | 0 |

## Conditions and clock

Condition 1 Stormbreaker; Condition 2 SirensBane; Condition 3 Shuttle_I; Condition 4 Shuttle_II; Condition 5 Shuttle_III; Condition 6 Shuttle_IV. EnableStorm: hour 15, sets condition 1 to 1; DisableStorm: hour 19, sets condition 1 to 0; EnableSirens: hour 19, sets condition 2 to 1; DisableSirens: hour 15, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 7 | circular | after the last waypoint it goes to the first | 9 | 1364 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 243 | 702 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 40 | 1171 | none | 2 |
| 6 | circular | after the last waypoint it goes to the first | 14 | 397 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 7 | 1755 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 11 | 463 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 7 | 1755 | none | 2 |
| 5 | circular | after the last waypoint it goes to the first | 67 | 177 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 3 | 75 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 3 | 79 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 30 | 652 | none | 1 |
| 4 | oneWayRepop | despawns at the end and starts its respawn timer | 209 | 797 | none | 1 |
| 11 | oneWayDepop | despawns at the end | 8 | 1364 | 1, 2, 3, 4, 5, 6, 7, 8 | 2 |
| 12 | oneWayRepop | despawns at the end and starts its respawn timer | 16 | 1461 | none | 1 |
| 24 | circular | after the last waypoint it goes to the first | 32 | 396 | 2 | 3 |
| 25 | circular | after the last waypoint it goes to the first | 34 | 427 | 1, 2, 3 | 2 |

## Problems found

missingGrid 4, impossibleCoordinate 2, floorMismatch 29, duplicatePoint 2. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
