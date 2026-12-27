# Lake Rathetear (`lakerathe`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 138 | 125 |
| Path grids | 3 (68 waypoints) | 30 |
| Same place within 5 units | 89 | |
| Groups with several entries | 11 of 57 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 13 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 58, animal 32, questNpc 18, named 14, guard 12, merchant 4.

Respawn seconds in TAKP: 360 (109), 1200 (18), 10 (7), 1680 (2), 10800 (1), 28800 ± 900 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 104 of 138 TAKP points. The next best convention supports 7. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

48 points are in water, 32 have geometry overhead, and 138 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/lakerathetear.html) (text 04/19/01, map 11/01/00). Listed types with no name match in either database: Gnoll  Nobles, Aviak Rooks, Reef Sharks. Listed notable NPCs with no match: Prince Kyrmit Keroppi, Megaladon, Turgen the Reliant, Lord Bergugle.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Lake_Rathetear) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 360 s. Notables with no match: Prince Kyrmt Keroppi, Natasha Whitewater.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Dreana | 51068 | 35 | -423, 450, 54 | - |
| Abrod | 51069 | 35 | -432, 657, 54 | - |
| Srynda | 51070 | 35 | -506, 637, 54 | - |
| Turga | 51074 | 25 | 3126, -1814, 56 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| an aviak guard | 51026 | 16-20 | 734, 878, 74; 755, 874, 74; 210, -920, 72 and 7 more | - |
| Guard Rianna | 51054 | 15 | 3746, 2116, -16 | - |
| Guard Treal | 51055 | 15 | 3797, 2112, -17 | - |
| a gnoll guard | 51100 | 16-18 | 3686, 1241, -35; 3658, 1315, -38; 3907, 1274, 8 and 6 more | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Brother Drash | 51000 | 3-5 | 3686, 1241, -35; 3658, 1315, -38; 3907, 1274, 8 and 6 more | - |
| Eldreth | 51003 | 20 | 2623, -550, 12 | - |
| Shmendrik Lavawalker | 51012 | 30 | 3614, 0, 59 | - |
| Eldreth | 51025 | 49 | 2623, -550, 12 | - |
| Deep | 51044 | 58 | 2778, 160, -371 | - |
| Rykas | 51045 | 37 | 960, -652, -21 | - |
| Derg | 51046 | 35 | 3012, -1840, 56 | - |
| Emkel Kabae | 51047 | 55 | 256, -1459, 55 | - |
| Kazen Fecae | 51048 | 59 | 342, -1588, 55 | - |
| Misty Tekcihta | 51052 | 51 | 2430, 2587, 99 | - |
| Kyralynn | 51058 | 35 | 249, 2215, 54 | - |
| Vrynn | 51059 | 35 | 188, 2145, 57 | - |
| Trug | 51071 | 35 | 3053, -1784, 56 | - |
| Punga | 51072 | 35 | 3080, -1794, 56 | - |
| Grud | 51073 | 35 | 3065, -1832, 56 | - |
| Turgan | 51092 | 10 | 3644, 153, 55 | - |
| Cyanelle | 51093 | 22 | 2597, -563, 12 | - |
| Taia Lyfol | 51095 | 37 | 2580, -889, -34 | - |
| Kanthurn | 51096 | 37 | 2760, -679, -27 | - |
| Rondel | 51109 | 9-11 | 607, 2406, 54 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| an aqua goblin | mob | 51031 | 8-12 | 26 |
| a freshwater shark | animal | 51022 | 13-17 | 21 |
| a crocodile | animal | 51035 | 12-16 | 20 |
| an algae snake | animal | 51001 | 4-6 | 19 |
| a piranha | animal | 51030 | 2-2 | 16 |
| a fish | animal | 51010 | 1-1 | 15 |
| a goblin net master | mob | 51027 | 30-32 | 15 |
| a froglok | mob | 51183 | 4-6 | 15 |
| an alligator | animal | 51184 | 3-5 | 15 |
| a bandit | mob | 51106, 51168, 51169, 51170, 51171, 51181 | 9-12 | 14 |
| a brigand | mob | 51180 | 14-16 | 14 |
| a gnoll | mob | 51005 | 15-17 | 9 |
| a gnoll shaman | mob | 51007 | 14-16 | 9 |
| a gnoll high shaman | mob | 51130 | 17-19 | 9 |
| an exhumed gnoll | mob | 51136 | 19-21 | 9 |
| a greater zombie | mob | 51140 | 18-22 | 9 |
| a gnoll embalmer | mob | 51163 | 15-17 | 9 |
| a dry bone skeleton | mob | 51178 | 20-22 | 9 |
| a skeleton | mob | 51179 | 13-15 | 9 |
| a boat | mob | 51053 | 50-50 | 7 |
| a deepwater goblin | mob | 51103, 51165, 51166 | 33-37 | 6 |
| an aviak | mob | 51024 | 8-12 | 5 |
| an orc warrior | mob | 51088 | 11-15 | 4 |
| a water snake | animal | 51149 | 7-9 | 4 |
| an orc priest | mob | 51182 | 13-15 | 4 |
| an aqua goblin shaman | mob | 51017 | 10-12 | 3 |
| a stone skeleton | mob | 51097 | 23-25 | 2 |
| a royal fish | animal | 51011 | 20-20 | 1 |
| tainted aquagoblin | mob | 51137, 51151 | 34-36 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Brother Drash | 3-5 | stationaryPlaceholder | g51005: 339862, 339863, 339866 and 6 more | a gnoll 25, a gnoll shaman 20, a gnoll guard 25, a gnoll high shaman 20, an exhumed gnoll 25, a greater zombie 25 and 3 more | 1-4h: 0; 5-18h: 5; 19-24h: 0 |  | 360 | - | emulator data only, low |
| Eldreth | 20-49 | fixed | g51025: 339992 |  | 100 | 0.8 | 28800 ± 900 | - | emulator data only, low |
| Shmendrik Lavawalker | 30-30 | fixed (later era) | g51012: 339936 |  | 100 | 0 | 10800 | - | emulator data only, low |
| an aqua goblin shaman | 10-12 | roamingPlaceholder | g222677: 339871 | an aqua goblin 60, Webclaw Murkwave 10 | 30 | 0.24 | 360 | 31 | emulator data only, low |
| an aqua goblin shaman | 10-12 | stationaryPlaceholder | g222678: 339927, 339932 | an aqua goblin 65 | 35 | 0.56 | 1200 | - | emulator data only, low |
| Tralinda | 14-16 | fixed | g51056: 339940 |  | 100 | 0.8 | 360 | - | emulator data only, low |
| Lorud | 13-15 | fixed | g51057: 339941 |  | 100 | 0.8 | 360 | - | emulator data only, low |
| Brundar | 5-7 | fixed | g51065: 339949 |  | 100 | 0.8 | 360 | - | emulator data only, low |
| Jonah Brucker | 15-15 | fixed | g51066: 339959 |  | 100 | 0.8 | 360 | - | partly corroborated, low |
| Dunndrylla | 30-30 | fixed | g51067: 339912 |  | 100 | 0.8 | 360 | - | emulator data only, low |
| Deillia | 12-16 | fixed | g51084: 339982 |  | 100 | 0.8 | 1200 | - | emulator data only, low |
| Jorna | 10-10 | fixed | g51091: 339990 |  | 100 | 0.8 | 360 | - | emulator data only, low |
| a gnoll guard | 16-18 | stationaryPlaceholder | g51005: 339862, 339863, 339866 and 6 more | Brother Drash 5, a gnoll 25, a gnoll shaman 20, a gnoll high shaman 20, an exhumed gnoll 25, a greater zombie 25 and 3 more | 1-4h: 0; 5-18h: 25; 19-24h: 0 |  | 360 | - | emulator data only, low |
| Tabitha | 10-12 | fixed | g51122: 339944 |  | 100 | 0.8 | 360 | - | emulator data only, low |
| Aija | 8-10 | fixed | g51123: 339946 |  | 100 | 0.8 | 360 | - | emulator data only, low |
| Hruthgar | 7-9 | fixed | g51124: 339947 |  | 100 | 0.8 | 360 | - | emulator data only, low |
| Grinda | 5-7 | fixed | g51125: 339948 |  | 100 | 0.8 | 360 | - | emulator data only, low |
| Lenklo | 7-9 | fixed | g51126: 339983 |  | 100 | 0.8 | 360 | - | emulator data only, low |
| Groethar | 7-9 | fixed | g51127: 339984 |  | 100 | 0.8 | 360 | - | emulator data only, low |
| Hulga | 7-9 | fixed | g51128: 339985 |  | 100 | 0.8 | 360 | - | emulator data only, low |
| tainted aquagoblin | 34-36 | stationaryPlaceholder (later era) | g51137: 339996 | a deepwater goblin 20, a deepwater goblin 20, a deepwater goblin 20 | 40 | 0.32 | 360 | - | emulator data only, low |
| Webclaw Murkwave | 25-25 | roamingPlaceholder | g222677: 339871 | an aqua goblin shaman 30, an aqua goblin 60 | 10 | 0.08 | 360 | 31 | partly corroborated, low |
| Lord Bergurgle | 40-40 | stationaryPlaceholder (later era) | g222202: 339937 | a deepwater goblin 95 | 5 | 0.04 | 1680 | - | emulator data only, low |
| a water snake | 7-9 | stationaryPlaceholder | g51149: 339881, 339905, 359261 and 1 more | an algae snake 50 | 50 | 1.6 | 360 | - | emulator data only, low |
| an orc priest | 13-15 | stationaryPlaceholder | g51088: 339986, 339987, 339988 and 1 more | an orc warrior 75 | 21.05 | 0.67 | 360 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: lakerathe/#tainted_aquagoblin.lua:2 | corrupted shaman (51002) | ?, ?, ? | 0 |
| takp-quests: lakerathe/a_bone_golem.lua:5 | a failed apprentice (51152) | -1518.9, 347.6, 53 | 0 |
| takp-quests: lakerathe/a_failed_apprentice.lua:4 | a tortured soul (51144) | -1518.9, 347.6, 53 | 0 |
| takp-quests: lakerathe/a_royal_fish.lua:11 | Princess Lenya Thex (51176) | ?, ?, ? | 0 |
| takp-quests: lakerathe/Kazen_Fecae.lua:33 | a bone golem (51153) | -1498.9, 283.8, 58.4 | 0 |
| takp-quests: lakerathe/Shmendrik_Lavawalker.lua:15 | Natasha Whitewater (51138) | 160, 3630.3, 51 | 32 |
| takp-quests: lakerathe/Shmendrik_Lavawalker.lua:30 | a spirit of flame (51145) | ?, ?, ? | 0 |
| peq-quests: lakerathe/#Egonis.pl:9 | unresolved (51155) | 1010, 2690, -23 | 0 |
| peq-quests: lakerathe/#Egonis.pl:21 | unresolved (51155) | 1010, 2690, -23 | 0 |
| peq-quests: lakerathe/#Guja_Master_Therik.pl:33 | a bandit (51171) | 1613, 156, -224 | 0 |
| peq-quests: lakerathe/#Kimm_McShannel.lua:10 | unresolved (51160) | 2812, -771, -199 | 0 |
| peq-quests: lakerathe/#Ronaiar_Skullmoore.pl:23 | unresolved (51156) | 1005, 3000, -72 | 0 |
| peq-quests: lakerathe/#tainted_aquagoblin.pl:6 | a water snake (51149) | ?, ?, ? | 0 |
| peq-quests: lakerathe/#Worboli.pl:11 | unresolved (51157) | 950, 2260, -16 | 0 |
| peq-quests: lakerathe/#Worboli.pl:24 | unresolved (51158) | ?, ?, ? | 0 |
| peq-quests: lakerathe/51138.pl:35 | a spirit of flame (51145) | 33, 3619, 51 | 0 |
| peq-quests: lakerathe/a_bone_golem.pl:6 | a failed apprentice (51152) | -1518.9, 347.6, 53 | 0 |
| peq-quests: lakerathe/a_failed_apprentice.pl:6 | a tortured soul (51144) | -921, 210, 72.3 | 0 |
| peq-quests: lakerathe/a_fallen_student.pl:48 | unresolved (203433) | ?, ?, ? | 0 |
| peq-quests: lakerathe/a_royal_fish.pl:11 | Princess Lenya Thex (51176) | ?, ?, ? | 0 |
| peq-quests: lakerathe/Kazen_Fecae.pl:56 | a bone golem (51153) | -1498.9, 283.8, 58.4 | 0 |
| peq-quests: lakerathe/Kimm_McShannel.pl:9 | unresolved (51160) | 2812, -771, -199 | 0 |
| peq-quests: lakerathe/player.lua:6 | unresolved (283157) | ?, ?, ? | 0 |
| peq-quests: lakerathe/Shmendrik_Lavawalker.pl:22 | Natasha Whitewater (51138) | 111, 3627.3, 51 | 0 |

## Conditions and clock

Condition 1 RatheNightMobs; Condition 2 RatheDayMobs. Enable Day: hour 7, sets condition 2 to 1; Disable Day: hour 21, sets condition 2 to 0; Enable Night: hour 21, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 31 | circular | after the last waypoint it goes to the first | 59 | 961 | 1, 2, 3, 4, 5, 6, 7, 8 and 46 more | 1 |
| 2 | circular | after the last waypoint it goes to the first | 4 | 1842 | 1, 2, 3, 4 | 1 |
| 34 | circular | after the last waypoint it goes to the first | 5 | 392 | 1, 2, 3, 4, 5 | 1 |

## Problems found

weightSum 3, floorMismatch 8. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
