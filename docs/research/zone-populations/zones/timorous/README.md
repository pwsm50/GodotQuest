# Timorous Deep (`timorous`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 243 | 301 |
| Path grids | 13 (235 waypoints) | 22 |
| Same place within 5 units | 94 | |
| Groups with several entries | 9 of 45 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 2 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 185, named 39, questNpc 10, invisibleTrigger 5, merchant 3, trainer 1.

Respawn seconds in TAKP: 1200 (145), 575 (61), 580 (13), 640 (12), 570 (4), 30 (2), 60 (1), 360 (1), 2400 (1), 40500 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 229 of 243 TAKP points. The next best convention supports 131. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

128 points are in water, 31 have geometry overhead, and 243 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/timorousdeep) (original date not shown, page edited by its current maintainer at an unknown date, so it is not firm period evidence). Listed types with no name match in either database: none. Listed notable NPCs with no match: none.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Portik Grolam | 96036 | 35 | -11591, -2274, 74 | - |
| Seloris Windweaver | 96066 | 25 | -4866, -3438, 19 | - |
| Micus Vloren | 96069 | 35 | -5194, -4334, 5 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| an Iksar master | 96002 | 61 | -5060, 2799, 290 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Scout Sihmoj | 96000 | 15 | -8970, 2977, 259 | - |
| Lheao | 96001 | 50 | -11629, -2209, 71 | - |
| The Great Oowomp | 96004 | 34 | 5724, 3119, 9 | - |
| Dolgin Codslayer | 96018 | 10 | -11820, -1854, 0 | - |
| Alrik Farsight | 96032 | 50 | -6359, 2831, 7 | 1 |
| Omat Vastsea | 96033 | 60 | -11564, -2234, 71 | - |
| Drendico Metalbones | 96034 | 56 | 6476, 3837, 276 | - |
| Xiblin Fizzlebik | 96035 | 30 | -5777, 2943, 1 | - |
| Cursed Traveler | 96056 | 1 | -12257, 4338, -279 | - |
| Faydedar | 96089 | 55 | -13010, 4977, -100 | 14 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a streamer | mob | 96028 | 10-14 | 105 |
| a Spiroc Watcher | mob | 96012 | 37-39 | 23 |
| a Spiroc Lightfoot | mob | 96013 | 35-37 | 23 |
| a Spiroc Proven | mob | 96016 | 39-41 | 23 |
| a Raptor | mob | 96170 | 40-44 | 12 |
| a golra | mob | 96027 | 25-29 | 10 |
| a fallen Iksar | mob | 96052 | 12-16 | 9 |
| an Ogre Raider | mob | 96363 | 16-20 | 8 |
| an elven scout | mob | 96038 | 15-17 | 6 |
| an elven ranger | mob | 96064 | 16-18 | 6 |
| an Elven overseer | mob | 96014 | 24-25 | 3 |
| a Vicious Raptor | mob | 96021 | 43-45 | 3 |
| a hulking golra | mob | 96026 | 33-35 | 3 |
| a bandit | mob | 96049, 96367 | 14-18 | 3 |
| an elven war scout | mob | 96215 | 17-21 | 3 |
| a Spiroc Warrior | mob | 96150 | 41-43 | 2 |
| a Spiroc Lightbringer | mob | 96368 | 50-50 | 2 |
| a bandit leader | mob | 96005 | 18-20 | 1 |

## Do not render

Thousands of (96072, race 127, body type 66), Glairb Stonebelly (96079, race 127, body type 66), a pebble (96084, race 127, body type 66), Oasis (96085, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Maidens Voyage | 50-50 | fixed | g96365: 356076 |  | 100 | 0.41 | 60 | 2 | emulator data only, low |
| Bloated Belly | 50-50 | fixed | g222786: 368243 |  | 100 | 0.41 | 1200 | 15 | emulator data only, low |
| Barrel Barge | 50-50 | fixed | g96003: 356078 |  | 100 | 0.41 | 30 | 5 | emulator data only, low |
| Muckskimmer | 50-50 | fixed | g223211: 368285 |  | 100 | 0.41 | 30 | 5 | emulator data only, low |
| Captains Skiff | 50-50 | fixed | g96364: 356079 |  | 100 | 0.41 | 1200 | - | emulator data only, low |
| Shuttle I | 50-50 | fixed | g68244: 11448430 |  | 100 | 0.41 | 570 | - | emulator data only, low |
| Shuttle II | 50-50 | fixed | g448052: 11448431 |  | 100 | 0.41 | 570 | - | emulator data only, low |
| Shuttle III | 50-50 | fixed | g448053: 11448432 |  | 100 | 0.41 | 570 | - | emulator data only, low |
| Shuttle IV | 50-50 | fixed | g448054: 11448433 |  | 100 | 0.41 | 570 | - | emulator data only, low |
| Scout Sihmoj | 15-15 | fixed (later era) | g222770: 368234 |  | 100 | 0 | 172800 ± 86400 | - | emulator data only, low |
| a bandit leader | 18-20 | stationaryPlaceholder | g222771: 356202 | a bandit 33, a bandit 34 | 33 | 0.14 | 1200 | - | emulator data only, low |
| Raider Watchman | 19-21 | stationaryPlaceholder | g96006: 356214, 356215 | Ugrak da Raider 10 | 90 | 0.75 | 575 | - | emulator data only, low |
| Halara | 40-40 | stationaryPlaceholder | g96026: 356263, 356268, 356270 | a hulking golra 85 | 15 | 0.19 | 580 | - | emulator data only, low |
| Dinus | 47-47 | stationaryPlaceholder | g96021: 356248, 356252, 356255 | a Vicious Raptor 95 | 5 | 0.06 | 575 | - | emulator data only, low |
| Ugrak da Raider | 24-24 | stationaryPlaceholder | g96006: 356214, 356215 | Raider Watchman 90 | 10 | 0.08 | 575 | - | emulator data only, low |
| Ugrak da Raider | 24-24 | stationaryPlaceholder | g96363: 356216, 356217, 356218 and 5 more | Ogre Wise One 49, an Ogre Raider 49 | 2 | 0.07 | 575 | - | emulator data only, low |
| an Elven overseer | 24-25 | stationaryPlaceholder | g96215: 356290, 356297, 356303 | an elven war scout 95 | 5 | 0.06 | 1200 | - | emulator data only, low |
| Dolgin Codslayer | 10-10 | fixed (later era) | g96018: 356082 |  | 100 | 0 | 40500 | - | emulator data only, low |
| Fire Gator | 23-27 | fixed | g96060: 356271, 356272, 356273 and 16 more |  | 100 | 7.88 | 1200 | - | emulator data only, low |
| Island Shuttle | 50-50 | fixed | g96075: 356308 |  | 100 | 0.41 | 1200 | - | emulator data only, low |
| Faydedar | 55-55 | fixed | g222777: 368238 |  | 100 | 0.41 | 302400 ± 43200 | 14 | emulator data only, low |
| Ogre Wise One | 17-19 | stationaryPlaceholder | g96363: 356216, 356217, 356218 and 5 more | Ugrak da Raider 2, an Ogre Raider 49 | 49 | 1.63 | 575 | - | emulator data only, low |
| a Spiroc Lightbringer | 50-50 | stationaryPlaceholder | g223527: 356224, 356225 | a Spiroc Warrior 95 | 5 | 0.04 | 575 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: timorous/an_Iksar_master.lua:24 | Grandmaster Rinmark (96318) | ?, ?, ? | 0 |
| takp-quests: timorous/Dolgin_Codslayer.lua:18 | Faydedar (96073) | -2178, -11745, -0.63 | 0 |
| takp-quests: timorous/Draz_Nurakk.lua:23 | Draz Nurakks Image (96010) | 1985, -9170, 10 | 0 |
| takp-quests: timorous/Draz_Nurakk.lua:24 | Draz Nurakks Image (96010) | 1986, -9204, 10 | 0 |
| takp-quests: timorous/Draz_Nurakk.lua:25 | Draz Nurakks Image (96010) | 1958, -9204, 10 | 0 |
| takp-quests: timorous/Draz_Nurakk.lua:26 | Draz Nurakks Image (96010) | 1975, -9218, 10 | 0 |
| takp-quests: timorous/Draz_Nurakk.lua:27 | Draz Nurakks Image (96010) | 2009, -9214, 11 | 0 |
| takp-quests: timorous/Draz_Nurakk.lua:28 | Draz Nurakks Image (96010) | 2004, -9181, 10 | 0 |
| takp-quests: timorous/Grandmaster_Rinmark.lua:9 | Master Rinmark (96319) | ?, ?, ? | 0 |
| takp-quests: timorous/Jhassad_Oceanson.lua:8 | Avatar of Water (96086) | -1886, -11661, 1 | 21 |
| takp-quests: timorous/Master_Rinmark.lua:9 | Rinmark (96320) | ?, ?, ? | 0 |
| takp-quests: timorous/Omat_Vastsea.lua:22 | Natasha Whitewater (96080) | -2198, -11601, 76 | 0 |
| takp-quests: timorous/Omat_Vastsea.lua:26 | Natasha Whitewater (96080) | -2198, -11601, 76 | 0 |
| takp-quests: timorous/Omat_Vastsea.lua:30 | Jhassad Oceanson (96074) | -1781, -11959, 14.3 | 0 |
| takp-quests: timorous/Scout_Sihmoj.lua:12 | Draz Nurakk (96003) | 1988, -9203, 10 | 0 |
| takp-quests: timorous/Scout_Sihmoj.lua:13 | Scout Sihmoj (96011) | ?, ?, ? | 0 |
| takp-quests: timorous/The_Great_Oowomp.lua:22 | a dancing skeleton (96088) | 3122.8, 5725.2, 7.9 | 0 |
| peq-quests: timorous/96368.lua:27 | unresolved (96369) | ?, ?, ? | 0 |
| peq-quests: timorous/96368.lua:28 | unresolved (96369) | ?, ?, ? | 0 |
| peq-quests: timorous/96368.lua:34 | unresolved (96369) | ?, ?, ? | 0 |
| peq-quests: timorous/96368.lua:35 | unresolved (96369) | ?, ?, ? | 0 |
| peq-quests: timorous/96368.lua:36 | unresolved (96369) | ?, ?, ? | 0 |
| peq-quests: timorous/96368.lua:46 | unresolved (96369) | ?, ?, ? | 0 |
| peq-quests: timorous/96368.lua:47 | unresolved (96369) | ?, ?, ? | 0 |
| peq-quests: timorous/96368.lua:48 | unresolved (96369) | ?, ?, ? | 0 |
| peq-quests: timorous/an_Iksar_master.pl:35 | Grandmaster Rinmark (96318) | ?, ?, ? | 0 |
| peq-quests: timorous/Dolgin_Codslayer.pl:18 | Faydedar (96073) | -2178, -11745, -0.63 | 0 |
| peq-quests: timorous/Grandmaster_Rinmark.pl:14 | Master Rinmark (96319) | ?, ?, ? | 0 |
| peq-quests: timorous/Jhassad_Oceanson.pl:9 | Avatar of Water (96086) | -1886, -11661, 1 | 21 |
| peq-quests: timorous/Master_Rinmark.pl:22 | Rinmark (96320) | ?, ?, ? | 0 |
| peq-quests: timorous/Omat_Vastsea.pl:6 | Jhassad Oceanson (96074) | -1781, -11959, 14.3 | 0 |
| peq-quests: timorous/Omat_Vastsea.pl:42 | Natasha Whitewater (96080) | -2198, -11601, 76 | 0 |
| peq-quests: timorous/Omat_Vastsea.pl:48 | Natasha Whitewater (96080) | -2198, -11601, 76 | 0 |
| peq-quests: timorous/Omat_Vastsea.pl:54 | Jhassad Oceanson (96074) | -1781, -11959, 14.3 | 0 |
| peq-quests: timorous/Omat_Vastsea.pl:64 | a Spiroc Lightbringer (96368) | ?, ?, ? | 0 |
| peq-quests: timorous/player.lua:6 | unresolved (893) | ?, ?, ? | 0 |
| peq-quests: timorous/The_Great_Oowomp.pl:54 | unresolved (computed) | ?, ?, ? | - |

## Conditions and clock

Condition 1 Maidens; Condition 2 Barrel_Barge; Condition 3 Muckskimmer; Condition 4 Bloated_Belly; Condition 5 Shuttle_I; Condition 6 Shuttle_II; Condition 7 Shuttle_III; Condition 8 Shuttle_IV. EnableMaidens: hour 15, sets condition 1 to 1; DisableMaidens: hour 18, sets condition 1 to 0; EnableBarrel: hour 15, sets condition 2 to 1; DisableBarrel: hour 18, sets condition 2 to 0; EnableMuck: hour 18, sets condition 3 to 1; DisableMuck: hour 15, sets condition 3 to 0; EnableBloated: hour 15, sets condition 4 to 1; DisableBloated: hour 18, sets condition 4 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 2 | oneWayDepop | despawns at the end | 31 | 4718 | 1, 2, 3, 4, 5, 6, 7, 8 and 23 more | 1 |
| 5 | oneWayDepop | despawns at the end | 50 | 206 | 1, 2, 3, 4, 5, 6, 7, 8 and 36 more | 2 |
| 1 | circular | after the last waypoint it goes to the first | 15 | 360 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 8 | 870 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 21 | 593 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 9 | 492 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 6 | 396 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 6 | 476 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 7 | 878 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 3 | 901 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 7 | 2877 | none | 1 |
| 14 | random | picks any other waypoint | 6 | 1573 | none | 1 |
| 15 | oneWayDepop | despawns at the end | 66 | 4511 | 1, 2, 3, 4, 5, 6, 7, 8 and 58 more | 1 |

## Problems found

floorMismatch 15, duplicatePoint 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
