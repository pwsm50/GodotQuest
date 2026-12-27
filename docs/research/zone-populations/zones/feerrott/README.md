# The Feerrott (`feerrott`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 363 | 398 |
| Path grids | 8 (222 waypoints) | 231 |
| Same place within 5 units | 118 | |
| Groups with several entries | 27 of 64 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 58 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 261, animal 78, merchant 9, questNpc 8, named 6, invisibleTrigger 1.

Respawn seconds in TAKP: 150 (241), 700 (62), 360 (50), 1200 (4), 1440 (4), 3600 (1), 172800 ± 86400 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 348 of 363 TAKP points. The next best convention supports 105. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

23 points are in water, 23 have geometry overhead, and 363 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/feerott.html) (text 04/24/02, map 04/24/02). Listed types with no name match in either database: Lizard Man Forager, Lizard Man Mystics, Lizard Man Scouts, Lizard Man Watcher, Zombies, Tae Ew Scout. Listed notable NPCs with no match: Dark Assassin, Evil Enchantress, Roror (Lizard  Man, priest of Cazic-Thule), Thal Tae Ew Cenobite.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/The_Feerrott) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 150 s. Notables with no match: Dark Assassin, Roror (Lizard Man, priest of Cazic-Thule).

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Fugla | 47138 | 5 | 975, 1267, -13 | - |
| Mugu | 47139 | 5 | 972, 1236, -13 | - |
| Murg | 47140 | 5 | 1005, 1234, -13 | - |
| Bup | 47143 | 5 | 1182, 117, 1 | - |
| Innkeep Gub | 47144 | 40 | 1144, 1444, -13 | - |
| Innkeep Morpa | 47145 | 40 | 1144, -144, 6 | - |
| Murga | 47149 | 40 | 1129, -137, 6 | - |
| Kogg | 47151 | 5 | 1045, 1462, -19 | - |
| Klob Pulp | 47348 | 25 | 1000, 840, 27 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Bouncer Flerb | 47076 | 37 | -731, 797, -21 | 1 |
| Oknoggin Stonesmacker | 47126 | 55 | 803, 1149, -13 | - |
| Spanner Scrapsnatcher | 47130 | 25 | -1443, 1055, 10 | - |
| Eleann Morkul | 47131 | 25 | -1460, 1063, 14 | - |
| Aqaar Aluram | 47132 | 25 | -1459, 1046, 16 | - |
| Drizda Tunesinger | 47152 | 25 | -1127, -2922, -11 | - |
| Annaelia Wylassi | 47154 | 61 | -2418, 2797, 2 | - |
| Roror | 47183 | 49 | -959, 2826, -6; -750, 1463, -8; -781, 2034, 5 and 26 more | - |
| Scout Ahlikal | 47197 | 15 | 364, -2440, -37 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a froglok tad | mob | 47057 | 1-1 | 146 |
| lizard man broodling | mob | 47064 | 1-1 | 146 |
| a bat | animal | 47071 | 1-1 | 146 |
| a snake | animal | 47072 | 1-1 | 146 |
| a lesser scarab | mob | 47073 | 2-2 | 146 |
| a jungle spiderling | animal | 47075 | 1-3 | 146 |
| a green snake | animal | 47080 | 1-1 | 146 |
| a jungle spider | animal | 47051 | 3-5 | 126 |
| a lizardman scout | mob | 47000 | 2-4 | 116 |
| a marsh bear | animal | 47001 | 9-11 | 105 |
| a minor scarab | mob | 47002 | 4-6 | 105 |
| a tree snake | animal | 47050 | 4-6 | 105 |
| a lizardman watcher | mob | 47098 | 4-6 | 105 |
| a giant bat | animal | 47113 | 5-7 | 105 |
| a marsh bear cub | animal | 47067 | 3-5 | 92 |
| a skeleton | mob | 47351 | 4-6 | 74 |
| a hatchling | mob | 47065 | 1-1 | 68 |
| a swamp alligator | animal | 47117 | 4-6 | 54 |
| lizardman mystic | mob | 47174, 47350 | 3-11 | 34 |
| a large piranha | animal | 47062 | 3-5 | 23 |
| a Tae Ew herald | mob | 47137 | 26-27 | 21 |
| a Tae Ew fanatic | mob | 47122 | 30-32 | 19 |
| a lizard man warrior | mob | 47006, 47024 | 6-11 | 18 |
| a Tae Ew judicator | mob | 47169 | 32-34 | 17 |
| a lizardman forager | mob | 47188 | 3-5 | 16 |
| a Tae Ew justicar | mob | 47136 | 29-31 | 15 |
| a zombie | mob | 47129 | 6-10 | 14 |
| a Tae Ew crusader | mob | 47202 | 30-32 | 12 |
| a Tae Ew defender | mob | 47084 | 21-23 | 11 |
| a Tae Ew probationer | mob | 47218 | 20-22 | 9 |
| a Tae Ew disciple | mob | 47355 | 17-19 | 9 |
| a Tae Ew protector | mob | 47081 | 27-29 | 8 |
| a Tae Ew warder | mob | 47164 | 18-20 | 8 |
| a spectre | mob | 47055 | 33-37 | 7 |
| a dry bones skeleton | mob | 47106 | 15-19 | 3 |
| a Tae Ew sentinel | mob | 47116 | 24-26 | 3 |
| a Tae Ew zealot | mob | 47099 | 33-34 | 2 |
| an alligator | animal | 47108 | 22-24 | 2 |
| a large gorilla | animal | 47184 | 21-21 | 2 |
| a gorilla | animal | 47185 | 18-18 | 2 |
| a Silverflank guardian | mob | 47199 | 30-30 | 2 |
| a silvered Tae Ew observer | mob | 47092 | 26-26 | 1 |
| a Tae Ew page | mob | 47134 | 23-23 | 1 |
| a Tae Ew Spiritualist | mob | 47182 | 30-30 | 1 |

## Do not render

A sharp (47201, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Radiant | 22-24 | stationaryPlaceholder (later era) | g47092: 331468 | a silvered Tae Ew observer 60, a Tae Ew Spiritualist 15 | 25 | 0 | 700 | - | partly corroborated, low |
| Bouncer Flerb | 37-37 | fixed | g47076: 331478 |  | 100 | 0.33 | 1440 | 1 | emulator data only, low |
| Bouncer Hurd | 37-37 | fixed | g47077: 331477 |  | 100 | 0.33 | 1440 | 2 | emulator data only, low |
| Cyndreela | 40-40 | fixed | g47105: 331314 |  | 100 | 0.33 | 360 | - | partly corroborated, low |
| Oknoggin Stonesmacker | 55-55 | fixed (later era) | g47126: 331385 |  | 100 | 0 | 3600 | - | partly corroborated, low |
| Bouncer Fug | 50-50 | fixed | g47127: 331401 |  | 100 | 0.33 | 1440 | - | emulator data only, low |
| Bouncer Prud | 50-50 | fixed | g47128: 331402 |  | 100 | 0.33 | 1440 | - | emulator data only, low |
| Spanner Scrapsnatcher | 25-25 | fixed (later era) | g47130: 331417 |  | 100 | 0 | 1200 | - | partly corroborated, low |
| Eleann Morkul | 25-25 | fixed (later era) | g47131: 331418 |  | 100 | 0 | 1200 | - | partly corroborated, low |
| Aqaar Aluram | 25-25 | fixed (later era) | g47132: 331399 |  | 100 | 0 | 1200 | - | partly corroborated, low |
| Grak | 5-5 | fixed | g47141: 331432 |  | 100 | 0.33 | 150 | - | emulator data only, low |
| Duga | 5-5 | fixed | g47142: 331427 |  | 100 | 0.33 | 150 | - | emulator data only, low |
| Drizda Tunesinger | 25-25 | fixed | g47152: 331493 |  | 100 | 0.33 | 360 | - | emulator data only, low |
| Annaelia Wylassi | 61-61 | fixed (later era) | g47154: 331498 |  | 100 | 0 | 1200 | - | partly corroborated, low |
| a Tae Ew Spiritualist | 30-30 | stationaryPlaceholder (later era) | g47092: 331468 | Radiant 25, a silvered Tae Ew observer 60 | 15 | 0 | 700 | - | emulator data only, low |
| Roror | 49-49 | roamingPlaceholder | g47113: 331174, 331179, 331182 and 26 more | a lizardman scout 12, a marsh bear 12, a minor scarab 12, a tree snake 12, a jungle spider 12, a lizardman watcher 12 and 2 more | 4 | 0.38 | 150 | - | emulator data only, low |
| a large gorilla | 21-21 | stationaryPlaceholder (later era) | g47185: 331316 | a gorilla 45, a Silverflank guardian 10 | 45 | 0 | 700 | - | emulator data only, low |
| a large gorilla | 21-21 | stationaryPlaceholder (later era) | g47184: 331318 | a gorilla 45, a Silverflank guardian 10 | 45 | 0 | 700 | - | emulator data only, low |
| a gorilla | 18-18 | stationaryPlaceholder (later era) | g47185: 331316 | a large gorilla 45, a Silverflank guardian 10 | 45 | 0 | 700 | - | emulator data only, low |
| a gorilla | 18-18 | stationaryPlaceholder (later era) | g47184: 331318 | a large gorilla 45, a Silverflank guardian 10 | 45 | 0 | 700 | - | emulator data only, low |
| Thul Tae Ew Cenobite | 36-36 | stationaryPlaceholder (later era) | g222373: 331157 | a Tae Ew judicator 93 | 7 | 0 | 700 | - | emulator data only, low |
| Scout Ahlikal | 15-15 | fixed (later era) | g47197: 331243 |  | 100 | 0 | 172800 ± 86400 | - | emulator data only, low |
| Tae Ew Templar | 30-30 | stationaryPlaceholder (later era) | g222351: 331151, 331153, 331207 and 3 more | a Tae Ew defender 16, a Tae Ew fanatic 16, a Tae Ew herald 16, a Tae Ew warder 17, a Tae Ew probationer 17, a Tae Ew disciple 16 | 2 | 0 | 700 | - | emulator data only, low |
| a Silverflank guardian | 30-30 | stationaryPlaceholder (later era) | g47185: 331316 | a large gorilla 45, a gorilla 45 | 10 | 0 | 700 | - | emulator data only, low |
| a Silverflank guardian | 30-30 | stationaryPlaceholder (later era) | g47184: 331318 | a large gorilla 45, a gorilla 45 | 10 | 0 | 700 | - | emulator data only, low |
| Tae Ew Diviner | 28-28 | stationaryPlaceholder (later era) | g222372: 331218 | a Tae Ew judicator 90 | 10 | 0 | 700 | - | partly corroborated, low |
| Tae Ew Archon | 34-34 | stationaryPlaceholder (later era) | g222374: 331356 | a Tae Ew zealot 90 | 10 | 0 | 700 | - | partly corroborated, low |
| Greenblood zombie | 8-8 | roamingPlaceholder (later era) | g222261: 331160, 331161, 331162 and 15 more | a large piranha 45, a swamp alligator 50 | 5 | 0.3 | 150 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: feerrott/#The_Spirit_of_Decay.lua:27 | Yekan the Weaver (47005) | ?, ?, ? | 0 |
| takp-quests: feerrott/Scout_Ahlikal.lua:12 | The Spirit of Decay (47205) | -2857, 1133, 1 | 0 |
| takp-quests: feerrott/Scout_Ahlikal.lua:13 | Scout Ahlikal (47004) | ?, ?, ? | 0 |
| peq-quests: feerrott/#druid_epic_trap.pl:45 | unresolved (47208) | -93, -442, -82 | 0 |
| peq-quests: feerrott/#Emissary_Shinsere.pl:10 | unresolved (47206) | -235.64, -374.79, -17.91 | 0 |
| peq-quests: feerrott/Scout_Ahlikal.lua:14 | The Spirit of Decay (47205) | -2750, 1065, -2 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 6 | circular | after the last waypoint it goes to the first | 9 | 182 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 9 | 177 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 8 | 179 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 33 | 177 | none | 1 |
| 3 | patrol | reverses at each end | 15 | 1800 | 4, 6, 11, 12 | 1 |
| 2 | circular | after the last waypoint it goes to the first | 75 | 1404 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 48 | 539 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 25 | 221 | none | 1 |

## Problems found

weightSum 39, impossibleWaypoint 1, floorMismatch 12. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
