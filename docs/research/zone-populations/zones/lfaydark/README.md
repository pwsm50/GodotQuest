# Lesser Faydark (`lfaydark`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 223 | 218 |
| Path grids | 17 (779 waypoints) | 83 |
| Same place within 5 units | 77 | |
| Groups with several entries | 28 of 64 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 23 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 90, mob 89, named 24, questNpc 8, guard 7, merchant 4, invisibleTrigger 1.

Respawn seconds in TAKP: 360 (207), 600 (5), 900 (4), 1020 (2), 21600 ± 1080 (2), 480 (1), 1320 (1), 172800 ± 86400 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 221 of 223 TAKP points. The next best convention supports 54. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 30 have geometry overhead, and 223 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/lfaydark) (original date not shown, page edited by its current maintainer Aug 26th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Elite Tier'Dal Guard, Tier'Dal Dragoon, Tainted  Brownies, Corrupted Brownies, Tortured Unicorn. Listed notable NPCs with no match: Whimsey Larktwitter, Tier'Dal  Prophet, Tier'Dal Princess.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Lesser_Faydark) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:30, and warns that it is unreliable. TAKP's most common timer is 360 s. Notables with no match: A dark elf courier.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| a brownie merchant | 57048 | 30 | 1768, 3109, -4; 1814, 3119, -4; 1790, 3088, -4 | - |
| Anelia Thrywiel | 57083 | 35 | -312, 1249, -1 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| a faerie guard | 57008 | 15-17 | -77, -1765, -1; 620, -1071, -2 | 41 |
| a brownie guard | 57044 | 45 | 1792, 3153, -4; 1773, 3151, -4 | - |
| a faerie royal guard | 57061 | 21-23 | 1077, 3531, 8; 1053, 3619, -2; 1070, 3668, -4 and 2 more | - |
| a faerie guard | 57101 | 24-26 | 1077, 3531, 8; 1053, 3619, -2; 1070, 3668, -4 and 2 more | - |
| a fairy guard | 57123 | 24-26 | 1094, 3618, -3 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Princess Joleena | 57010 | 24-26 | 1094, 3618, -3 | - |
| Gearheart | 57054 | 26 | 1090, 3619, -2 | - |
| Glidara Myllar | 57058 | 25 | 63, 2557, -7 | - |
| Dragoon Szorn | 57063 | 45 | -901, 1185, -2 | - |
| Bryn Fynndel | 57075 | 25 | -319, 1280, -2 | 33 |
| Grynnaf Einoom | 57102 | 18 | 1051, -1618, 1 | - |
| Trudo Frugrin | 57103 | 19-21 | 1069, -1674, -1 | - |
| Scout Rahjiq | 57112 | 15 | 192, -1893, -50 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| orc centurion | mob | 57056, 57236 | 5-10 | 110 |
| a fae drake | mob | 57011 | 5-7 | 101 |
| a faerie maiden | mob | 57070 | 6-8 | 100 |
| a giant spider | animal | 57017 | 7-9 | 92 |
| a mist wolf | animal | 57234 | 3-5 | 92 |
| a wasp soldier | animal | 57004 | 2-4 | 91 |
| a faerie courtier | mob | 57227 | 9-11 | 87 |
| a fae drake hatchling | mob | 57036 | 2-2 | 86 |
| a pixie prankster | mob | 57031 | 3-5 | 84 |
| a skeleton | mob | 57034 | 6-10 | 76 |
| a wasp sentinel | animal | 57038 | 4-6 | 68 |
| a monarch fae drake | mob | 57062 | 8-12 | 37 |
| a pixie | mob | 57235 | 2-2 | 23 |
| an emperor fae drake | mob | 57104 | 14-16 | 14 |
| a mummy | mob | 57033 | 10-12 | 13 |
| a pixie trickster | mob | 57019 | 2-2 | 11 |
| a pixie jongleur | mob | 57095 | 15-17 | 8 |
| a shadowed man | mob | 57001, 57003, 57018, 57229 | 24-26 | 5 |
| a rancorous ghast | mob | 57032 | 9-11 | 5 |
| a faerie | mob | 57100 | 15-17 | 5 |
| a faerie noble | mob | 57237 | 12-14 | 5 |
| a faerie duchess | mob | 57238 | 18-20 | 5 |
| a brownie | mob | 57047 | 15-15 | 3 |
| a bandit | mob | 57067, 57231 | 9-13 | 3 |
| tainted brownie | mob | 57096 | 45-45 | 3 |
| ghoul boss | mob | 57107 | 32-34 | 3 |
| brownie scout | mob | 57225 | 37-41 | 3 |
| a spiderling | animal | 57136 | 9-11 | 2 |
| a brownie outcast | mob | 57137 | 31-33 | 2 |
| pained unicorn | mob | 57035 | 60-60 | 1 |
| a brownie farmer | mob | 57046 | 15-15 | 1 |
| orc legionnaire | mob | 57049 | 18-22 | 1 |
| orc chief | mob | 57085 | 18-22 | 1 |
| orc oracle | mob | 57090 | 6-10 | 1 |

## Do not render

The mist (57116, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Whimsy Larktwitter | 16-16 | roamingPlaceholder | g57002: 340561 | a fae drake 10, a pixie trickster 20, a pixie prankster 20, a fae drake hatchling 10, a monarch fae drake 10, a faerie maiden 15 and 1 more | 5 | 0.03 | 360 | 41 | emulator data only, low |
| Equestrielle | 40-40 | roamingPlaceholder | g57091: 340375 | Equestrielle the Corrupted 100 | 100 | 0.5 | 21600 ± 1080 | 4 | emulator data only, low |
| a faerie guard | 15-26 | stationaryPlaceholder | g225879: 340411, 340412, 340413 and 2 more | a faerie royal guard 15, a faerie maiden 5, a faerie courtier 5, a faerie noble 5, a faerie duchess 5 | 65 | 1.63 | 360 | - | emulator data only, low |
| a faerie guard | 15-26 | roamingPlaceholder | g225878: 340516 | a wasp soldier 10, a fae drake 10, a giant spider 20, a skeleton 10, a fae drake hatchling 10, a wasp sentinel 10 and 3 more | 5 | 0.03 | 360 | 41 | emulator data only, low |
| a faerie guard | 15-26 | roamingPlaceholder | g225877: 340529 | a fae drake 10, a giant spider 10, a pixie prankster 5, a skeleton 15, a fae drake hatchling 15, a wasp sentinel 10 and 3 more | 5 | 0.03 | 360 | 41 | emulator data only, low |
| Jayla Nybright | 8-15 | fixed | g57087: 340410 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Princess Joleena | 24-26 | stationaryPlaceholder | g57123: 340363 | a fairy guard 50 | 1-4h: 0; 5-18h: 50; 19-24h: 0 |  | 360 | - | emulator data only, low |
| Kayla Nybright | 8-15 | fixed | g57089: 340408 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Shayla Nybright | 8-15 | fixed | g57088: 340409 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Thistle Underbrush | 25-25 | roamingPlaceholder | g225876: 340422 | a wasp soldier 10, a giant spider 18, a skeleton 20, a wasp sentinel 10, Bracken Underbrush 2, a mist wolf 10 and 1 more | 15 | 0.08 | 360 | 41 | emulator data only, low |
| Happ Dremblenod | 35-35 | fixed | g57024: 340544 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Saben Tucross | 20-22 | fixed | g57025: 340370 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Cognoggin | 13-13 | fixed | g57028: 340545 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| a brownie guard | 45-45 | fixed | g57044: 340462, 340463 |  | 100 | 1 | 1020 | - | emulator data only, low |
| orc legionnaire | 18-22 | stationaryPlaceholder (later era) | g57085: 340348 | orc chief 50 | 50 | 0 | 360 | - | emulator data only, low |
| Teir`Dal Elite | 30-30 | fixed (later era) | g57057: 340394, 340398, 340399 and 1 more |  | 100 | 0 | 360 | - | emulator data only, low |
| Glyndur Tindel | 25-25 | fixed | g57060: 340533 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| a faerie royal guard | 21-23 | stationaryPlaceholder | g225879: 340411, 340412, 340413 and 2 more | a faerie maiden 5, a faerie guard 65, a faerie courtier 5, a faerie noble 5, a faerie duchess 5 | 15 | 0.38 | 360 | - | emulator data only, low |
| Bin Fiddlekins | 30-30 | fixed | g57064: 340546 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Teir`Dal Prophet | 30-30 | fixed (later era) | g57066: 340396, 340400 |  | 100 | 0 | 360 | - | emulator data only, low |
| Priestess Llandra | 45-45 | fixed (later era) | g57071: 340397 |  | 100 | 0 | 360 | - | emulator data only, low |
| Galwyn Geldin | 25-25 | fixed | g57072: 340543 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Gundel Elorion | 25-25 | fixed | g57073: 340539 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Cylas Delbrin | 25-25 | fixed | g57074: 340540 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Faril Elvebryn | 25-25 | fixed | g57076: 340542 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Mywyn Tinendel | 25-25 | fixed | g57077: 340541 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Sarawyn Amorfin | 25-25 | fixed | g57078: 340535 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Vynn Thrildur | 25-25 | fixed | g57079: 340536 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| orc chief | 18-22 | stationaryPlaceholder (later era) | g57085: 340348 | orc legionnaire 50 | 50 | 0 | 360 | - | emulator data only, low |
| Tayla Nybright | 9-13 | fixed | g57086: 340407 |  | 100 | 0.5 | 360 | - | emulator data only, low |
| Equestrielle the Corrupted | 40-40 | roamingPlaceholder (later era) | g57091: 340375 | Equestrielle 100 | 100 | 0.5 | 21600 ± 1080 | 4 | emulator data only, low |
| tainted brownie | 45-45 | roamingPlaceholder (later era) | g57225: 340439, 340440, 340537 | brownie scout 95 | 5 | 0 | 900 | 35, 34, 36 | emulator data only, low |
| Crookstinger | 8-10 | roamingPlaceholder | g57017: 340369 | a wasp soldier 15, a fae drake 15, a giant spider 25, a wasp sentinel 20, a mist wolf 20 | 5 | 0.03 | 360 | 41 | emulator data only, low |
| ghoul boss | 32-34 | stationaryPlaceholder (later era) | g57034: 340424, 340429, 340436 | a mummy 48, a skeleton 48 | 4 | 0.06 | 360 | - | emulator data only, low |
| Old Dimshimmer | 12-12 | roamingPlaceholder | g222630: 368188 | a wasp soldier 10, a fae drake 40, a giant spider 10, a fae drake hatchling 20, a mist wolf 15 | 5 | 0.03 | 360 | 41 | emulator data only, low |
| Kalayia Woodwhisper | 22-22 | roamingPlaceholder (later era) | g222399: 368047 | a wasp soldier 5, a fae drake 15, a giant spider 5, a pixie prankster 5, a fae drake hatchling 10, a mist wolf 10 and 2 more | 5 | 0.03 | 360 | 43 | emulator data only, low |
| Shadowman Leader | 31-31 | roamingPlaceholder (later era) | g222396: 340360 | a shadowed man 88 | 12 | 0 | 1320 | 38 | emulator data only, low |
| Scout Rahjiq | 15-15 | fixed (later era) | g57112: 340379 |  | 100 | 0 | 172800 ± 86400 | - | emulator data only, low |
| Ivie Bramblefoot | 20-20 | roamingPlaceholder | g57113: 340386 | orc centurion 90 | 10 | 0.05 | 480 | 40 | emulator data only, low |
| Larik Z`Vole | 17-17 | stationaryPlaceholder (later era) | g222360: 368033 | a skeleton 70 | 1-7h: 30; 8-20h: 0; 21-24h: 30 |  | 900 | - | emulator data only, low |
| Bracken Underbrush | 18-18 | roamingPlaceholder | g225876: 340422 | a wasp soldier 10, Thistle Underbrush 15, a giant spider 18, a skeleton 20, a wasp sentinel 10, a mist wolf 10 and 1 more | 2 | 0.01 | 360 | 41 | emulator data only, low |
| a fairy guard | 24-26 | stationaryPlaceholder | g57123: 340363 | Princess Joleena 50 | 1-4h: 100; 5-18h: 50; 19-24h: 100 |  | 360 | - | emulator data only, low |
| a brownie outcast | 31-33 | roamingPlaceholder (later era) | g222383: 340374, 340442 | a pixie trickster 80 | 20 | 0.2 | 360 | 39 | emulator data only, low |
| Mina Glimmerwing | 20-20 | roamingPlaceholder | g225877: 340529 | a faerie guard 5, a fae drake 10, a giant spider 10, a pixie prankster 5, a skeleton 15, a fae drake hatchling 15 and 3 more | 5 | 0.03 | 360 | 41 | emulator data only, low |
| Queen Nasheeji | 10-10 | roamingPlaceholder | g225878: 340516 | a wasp soldier 10, a faerie guard 5, a fae drake 10, a giant spider 20, a skeleton 10, a fae drake hatchling 10 and 3 more | 5 | 0.03 | 360 | 41 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: lfaydark/#The_Spirit_of_Malevolence.lua:27 | Khaliz the Mistrunner (57006) | ?, ?, ? | 0 |
| takp-quests: lfaydark/Larik_Z-Vole.lua:7 | a dark elf courier (57000) | -1150, 1930, 0 | 37 |
| takp-quests: lfaydark/Scout_Rahjiq.lua:12 | The Spirit of Malevolence (57119) | -1632, -349, 11 | 0 |
| takp-quests: lfaydark/Scout_Rahjiq.lua:13 | Scout Rahjiq (57005) | ?, ?, ? | 0 |
| takp-quests: lfaydark/tainted_brownie.lua:2 | corrupted brownie (57117) | ?, ?, ? | 0 |
| peq-quests: lfaydark/Larik_Z-Vole.pl:6 | unresolved (59159) | -1150, 1930, 0 | 83 |
| peq-quests: lfaydark/player.lua:18 | unresolved (283157) | ?, ?, ? | 0 |
| peq-quests: lfaydark/tainted_brownie.pl:2 | corrupted brownie (57117) | ?, ?, ? | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:13 | unresolved (57153) | 3430, -13.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:14 | unresolved (57153) | 3425, -25, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:15 | unresolved (57153) | 3430, -33.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:16 | unresolved (57153) | 3443, -25.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:17 | unresolved (57153) | 3440, -33.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:18 | unresolved (57153) | 3443, -15.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:26 | unresolved (57152) | 3430, -13.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:27 | unresolved (57152) | 3425, -25, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:28 | unresolved (57152) | 3430, -33.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:29 | unresolved (57152) | 3443, -25.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:30 | unresolved (57152) | 3440, -33.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:31 | unresolved (57152) | 3443, -15.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:37 | unresolved (57151) | 3420, -33.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:38 | unresolved (57154) | 3430, -13.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:39 | unresolved (57154) | 3425, -25, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:40 | unresolved (57154) | 3430, -33.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:41 | unresolved (57155) | 3443, -25.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:42 | unresolved (57155) | 3440, -33.5, -1.9 | 0 |
| peq-quests: lfaydark/Taskmaster_Mirot.lua:43 | unresolved (57155) | 3443, -15.5, -1.9 | 0 |

## Conditions and clock

Condition 1 lfaydarkNightMobs; Condition 2 lfaydarkday. Enable Night: hour 21, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0; enable_day: hour 7, sets condition 2 to 1; disableday: hour 21, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 43 | random | picks any other waypoint | 149 | 1941 | 76 | 23 |
| 42 | random | picks any other waypoint | 105 | 1297 | none | 20 |
| 46 | random | picks any other waypoint | 271 | 1548 | 141 | 49 |
| 38 | circular | after the last waypoint it goes to the first | 10 | 2220 | none | 1 |
| 41 | random | picks any other waypoint | 85 | 3464 | 8 | 6 |
| 39 | random | picks any other waypoint | 14 | 198 | none | 2 |
| 4 | circular | after the last waypoint it goes to the first | 59 | 4149 | none | 1 |
| 40 | patrol | reverses at each end | 7 | 1413 | none | 1 |
| 33 | circular | after the last waypoint it goes to the first | 7 | 1198 | none | 2 |
| 15 | random | picks any other waypoint | 8 | 704 | none | 1 |
| 16 | random | picks any other waypoint | 7 | 797 | none | 1 |
| 21 | circular | after the last waypoint it goes to the first | 12 | 3183 | none | 1 |
| 35 | circular | after the last waypoint it goes to the first | 10 | 1245 | none | 1 |
| 34 | circular | after the last waypoint it goes to the first | 7 | 1637 | none | 1 |
| 45 | random | picks any other waypoint | 11 | 298 | none | 7 |
| 17 | random | picks any other waypoint | 8 | 616 | none | 1 |
| 36 | circular | after the last waypoint it goes to the first | 9 | 1703 | none | 1 |

## Problems found

weightSum 4, floorMismatch 3. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
