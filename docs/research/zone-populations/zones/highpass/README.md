# Highpass Hold (`highpass`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 135 | 110 |
| Path grids | 16 (416 waypoints) | 17 |
| Same place within 5 units | 91 | |
| Groups with several entries | 15 of 63 | |
| Linked pools | 6 | not in export |
| Points gated to a later expansion | 6 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 76, merchant 20, questNpc 13, named 13, guard 11, trainer 2.

Respawn seconds in TAKP: 1200 (74), 360 (41), 150 (8), 720 (5), 540 (2), 180 (1), 810 (1), 815 (1), 838 (1), 25200 ± 1800 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 135 of 135 TAKP points. The next best convention supports 28. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 135 have geometry overhead, and 135 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/highpasshold.html) (text 07/11/00, map 02/26/02). Listed types with no name match in either database: Gnolls of various types, Orc Shamans. Listed notable NPCs with no match: Dyllin Starshine, Hagnis Shralock (named Orc), many named NPC's in towns.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Highpass_Hold) zone page timer: 5:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 5:00 orcs and gnolls, 22:00 named, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Gornolin | 5006 | 20 | 396, -230, 18 | - |
| Marlin Shirtov | 5016 | 17 | 396, -230, 18 | - |
| Min Greyeagle | 5057 | 45 | 197, 461, 32 | - |
| Maigin Greyeagle | 5058 | 45 | 179, 483, 32 | - |
| Winn Greenbane | 5059 | 45 | -363, -123, 18 | - |
| Mardon Smith | 5060 | 45 | -377, -111, 4 | - |
| Dovik Greenbane | 5061 | 45 | -317, -112, 4 | - |
| Lyla Whistlewood | 5063 | 45 | 388, -168, 18 | - |
| Tami Whistlewood | 5064 | 45 | 395, -183, 18 | - |
| Dyona Rossook | 5065 | 45 | -247, 135, 4 | - |
| Sernn Rossook | 5066 | 45 | -217, 154, 4 | - |
| Lyn Tarburner | 5067 | 45 | -145, 493, 4 | - |
| Dyn Tarburner | 5068 | 45 | -60, 477, 24 | - |
| Bartender | 5069 | 45 | 403, -164, 4; 393, -186, 4; -110, 466, 10 | - |
| Paulina | 5070 | 45 | -231, 7, 18 | - |
| Bartholemew | 5071 | 45 | -211, 11, 4 | - |
| a dealer | 5072 | 45 | 340, -243, 4; 423, -267, 4 | - |
| Bartender | 5136 | 45 | 403, -164, 4; 393, -186, 4; -110, 466, 10 | - |
| Wyle Bimlin | 5141 | 20 | 396, -230, 18 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Anson McBale | 5037 | 61 | 5, 325, 46 | - |
| Cyrla Shadowstepper | 5107 | 61 | 84, 325, 46 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Ranlem | 5000 | 37 | -26, 396, 4 | 1 |
| a guard | 5007 | 25-27 | -22, -43, 4; -5, -47, 4; 26, -35, 18 and 1 more | - |
| a guard | 5008 | 34-36 | -134, 328, 32; 183, 131, 4; -313, 339, 29 | 5, 6 |
| Captain Ashlan | 5013 | 27 | -567, 226, 34 | 2 |
| Captain Orben | 5036 | 29 | 552, 124, 37 | 8 |
| a guard | 5122 | 20-24 | -22, -43, 4; -5, -47, 4; 26, -35, 18 and 1 more | - |
| Commander Thafer | 5132 | 37 | -15, -9, 4 | 7 |
| Guard Becker | 5149 | 23 | -26, 396, 4 | 1 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Volunteer Renlor | 5003 | 5 | 479, 118, 4 | - |
| Volunteer Delharn | 5004 | 4 | -532, 193, 4 | - |
| Cytodl Krish | 5005 | 25 | 389, -258, 17 | - |
| Dyllin Starsine | 5015 | 16 | 39, 126, 36 | 19 |
| Falyn Farreach | 5024 | 23 | 178, 421, 32 | - |
| Mutt Rootlit | 5026 | 5 | 422, -59, 4 | - |
| Barn Bloodstone | 5031 | 20 | 425, -53, 4 | - |
| Vranol Blackguard | 5039 | 50 | 383, -232, 18 | - |
| Alhareen the Just | 5040 | 61 | -59, 434, 10 | - |
| Jovan | 5049 | 35 | -228, 32, 18 | 9 |
| Prak | 5054 | 27 | 329, -253, 4 | 12 |
| Beef | 5055 | 40 | -230, 91, 22 | - |
| Bryan McGee | 5056 | 40 | -240, 90, 20 | - |
| Sir Edwin Motte | 5144 | 33 | 389, -258, 17 | - |
| Cordelia Minster | 5145 | 18-22 | 389, -258, 17 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| an orc warrior | mob | 5002 | 14-16 | 34 |
| an orc scout | mob | 5082 | 15-17 | 34 |
| an orc medic | mob | 5012 | 16-18 | 24 |
| an orc soldier | mob | 5014 | 11-13 | 24 |
| an orc conscript | mob | 5089 | 12-14 | 24 |
| an orc acolyte | mob | 5130 | 13-15 | 24 |
| a Highpass citizen | mob | 5105, 5138, 5139, 5140 | 17-25 | 21 |
| an orc fanatic | mob | 5001 | 19-21 | 17 |
| an orc berserker | mob | 5084 | 11-13 | 17 |
| an orc mercenary | mob | 5085 | 18-20 | 17 |
| a smuggler | mob | 5019, 5038 | 14-45 | 11 |
| a gnoll soothsayer | mob | 5075 | 14-16 | 7 |
| a gnoll brawler | mob | 5076 | 13-15 | 7 |
| a gnoll flamepaw | mob | 5113 | 17-19 | 7 |
| a gnoll | mob | 5081 | 8-10 | 6 |
| a gnoll champion | mob | 5124 | 16-18 | 4 |
| a gnoll shaman | mob | 5110 | 11-13 | 3 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Guard Ranlem | 37-37 | roamingPlaceholder | g5000: 336276 | Guard Becker 50 | 50 | 0.51 | 810 | 1 | emulator data only, low |
| Cytodl Krish | 25-25 | stationaryPlaceholder | g5005: 336269 | Sir Edwin Motte 33, Cordelia Minster 33 | 1-7h: 0; 8-19h: 100; 20-24h: 0 |  | 180 | - | emulator data only, low |
| Dalishea | 17-17 | fixed | g5009: 336283 |  | 100 | 1.02 | 720 | - | emulator data only, low |
| Greth Truksorn | 15-15 | fixed | g5010: 336285 |  | 100 | 1.02 | 720 | - | emulator data only, low |
| Brenon | 11-11 | fixed | g5011: 336286 |  | 100 | 1.02 | 720 | - | emulator data only, low |
| Dyllin Starsine | 16-16 | fixed | g5015: 336311 |  | 100 | 1.02 | 25200 ± 1800 | 19 | emulator data only, low |
| Malik Zaren | 16-16 | fixed | g5043: 336304 |  | 100 | 1.02 | 1200 | - | emulator data only, low |
| Kaden Gron | 31-31 | fixed | g5050: 336323 |  | 100 | 1.02 | 1200 | 10 | emulator data only, low |
| Breck Damison | 22-22 | fixed | g5051: 336324 |  | 100 | 1.02 | 1200 | 11 | emulator data only, low |
| Wres Corber | 34-34 | fixed | g5052: 336325 |  | 100 | 1.02 | 1200 | - | emulator data only, low |
| Crenn Salbet | 38-38 | fixed | g5053: 336326 |  | 100 | 1.02 | 1200 | - | emulator data only, low |
| Gublink Furnhorn | 35-35 | fixed | g5062: 336336 |  | 100 | 1.02 | 1200 | - | emulator data only, low |
| a gnoll shaman | 11-13 | roamingPlaceholder | g222363: 368034, 368095, 368614 | a gnoll soothsayer 10, a gnoll brawler 20, a gnoll 30, a gnoll flamepaw 10 | 30 | 0.92 | 360, 540 | 15 | emulator data only, low |
| a gnoll champion | 16-18 | roamingPlaceholder | g224135: 368615 | a gnoll soothsayer 25, a gnoll brawler 25, a gnoll flamepaw 20, Grenix Mucktail 5, Vexven Mucktail 5 | 20 | 0.2 | 360 | 20 | emulator data only, low |
| a gnoll champion | 16-18 | roamingPlaceholder | g224134: 368616, 368617, 368618 | a gnoll soothsayer 35, a gnoll brawler 35, a gnoll 10, a gnoll flamepaw 10 | 10 | 0.31 | 360, 540 | 20 | emulator data only, low |
| Vopuk Shralok | 22-22 | linkedPool | g5082: 336267, 11449505, 11449506 | an orc fanatic 28, an orc berserker 29, an orc mercenary 28, Recfek Shralok 5, Hagnis Shralok 5 | 5 | 0.05 | 838, 360 | 14 | emulator data only, low |
| Grenix Mucktail | 20-20 | roamingPlaceholder | g224135: 368615 | a gnoll soothsayer 25, a gnoll brawler 25, a gnoll flamepaw 20, a gnoll champion 20, Vexven Mucktail 5 | 5 | 0.05 | 360 | 20 | partly corroborated, low |
| Scar | 18-18 | fixed | g225857: 369631 |  | 100 | 1.02 | 1200 | - | emulator data only, low |
| Recfek Shralok | 21-21 | linkedPool | g5082: 336267, 11449505, 11449506 | an orc fanatic 28, an orc berserker 29, an orc mercenary 28, Vopuk Shralok 5, Hagnis Shralok 5 | 5 | 0.05 | 838, 360 | 14 | emulator data only, low |
| Hagnis Shralok | 21-21 | linkedPool | g5082: 336267, 11449505, 11449506 | an orc fanatic 28, an orc berserker 29, an orc mercenary 28, Vopuk Shralok 5, Recfek Shralok 5 | 5 | 0.05 | 838, 360 | 14 | emulator data only, low |
| Vexven Mucktail | 21-21 | roamingPlaceholder | g224135: 368615 | a gnoll soothsayer 25, a gnoll brawler 25, a gnoll flamepaw 20, a gnoll champion 20, Grenix Mucktail 5 | 5 | 0.05 | 360 | 20 | partly corroborated, low |
| Sir Edwin Motte | 33-33 | stationaryPlaceholder | g5005: 336269 | Cytodl Krish 34, Cordelia Minster 33 | 1-7h: 50; 8-19h: 0; 20-24h: 50 |  | 180 | - | emulator data only, low |
| Cordelia Minster | 18-22 | stationaryPlaceholder | g5005: 336269 | Cytodl Krish 34, Sir Edwin Motte 33 | 1-7h: 50; 8-19h: 0; 20-24h: 50 |  | 180 | - | emulator data only, low |
| Burgek | 16-18 | fixed | g225855: 369629 |  | 100 | 1.02 | 720 | - | emulator data only, low |
| Lylea | 16-18 | fixed | g225856: 369630 |  | 100 | 1.02 | 720 | - | emulator data only, low |
| Swiftfingers | 15-17 | fixed | g5134: 336270 |  | 100 | 1.02 | 1200 | - | emulator data only, low |
| Guard Becker | 23-23 | roamingPlaceholder | g5000: 336276 | Guard Ranlem 50 | 50 | 0.51 | 810 | 1 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: highpass/Anson_McBale.lua:11 | Stanos Herkanor (5088) | 336, 10, 45 | 0 |
| takp-quests: highpass/Anson_McBale.lua:55 | Stanos Herkanor (5088) | 336, 10, 45 | 0 |
| takp-quests: highpass/Prak.lua:29 | Guard Stald (5119) | 464, 127, 31.75 | 0 |
| peq-quests: highpass/Anson_McBale.lua:12 | Stanos Herkanor (5088) | 336, 10, 45 | 0 |
| peq-quests: highpass/Anson_McBale.lua:32 | Stanos Herkanor (5088) | 336, 10, 45 | 0 |

## Conditions and clock

Condition 1 Night; Condition 2 Day. EnableNight: hour 21, sets condition 1 to 1; DisableNight: hour 8, sets condition 1 to 0; EnableDay: hour 9, sets condition 2 to 1; DisableDay: hour 20, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 14 | oneWayRepop | despawns at the end and starts its respawn timer | 56 | 104 | none | 37 |
| 2 | patrol | reverses at each end | 60 | 113 | none | 1 |
| 1 | patrol | reverses at each end | 23 | 50 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 27 | 30 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 51 | 92 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 88 | 81 | none | 1 |
| 13 | patrol | reverses at each end | 21 | 44 | none | 1 |
| 19 | patrol | reverses at each end | 6 | 90 | none | 1 |
| 9 | patrol | reverses at each end | 7 | 32 | none | 1 |
| 10 | patrol | reverses at each end | 3 | 24 | none | 1 |
| 11 | patrol | reverses at each end | 5 | 23 | none | 1 |
| 12 | patrol | reverses at each end | 9 | 51 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 15 | 48 | none | 1 |
| 4 | patrol | reverses at each end | 16 | 63 | none | 1 |
| 15 | oneWayRepop | despawns at the end and starts its respawn timer | 15 | 37 | none | 3 |
| 20 | oneWayRepop | despawns at the end and starts its respawn timer | 14 | 26 | none | 4 |

## Problems found

missingGrid 1, offMesh 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
