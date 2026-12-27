# Ocean of Tears (`oot`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 156 | 186 |
| Path grids | 13 (245 waypoints) | 73 |
| Same place within 5 units | 89 | |
| Groups with several entries | 20 of 72 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 6 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 91, named 27, animal 16, questNpc 13, merchant 6, invisibleTrigger 2, trainer 1.

Respawn seconds in TAKP: 360 (118), 1200 (16), 10 (14), 340 (3), 2580 (1), 4320 (1), 23400 (1), 86400 (1), 7200 ± 1800 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 126 of 156 TAKP points. The next best convention supports 3. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

16 points are in water, 18 have geometry overhead, and 156 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/oot.html) (text 04/24/02, map 04/24/02). Listed types with no name match in either database: Sisters of Erollisi. Listed notable NPCs with no match: Captain Surestout, Sentry Xyrinn, Soaring Brightfeather.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Ocean_of_Tears) zone page timer: 6:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:00, and warns that it is unreliable. TAKP's most common timer is 360 s. Notables with no match: Sentry Xyrin.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Elesseryl Terussar | 69073 | 40 | 1309, -7874, 129 | - |
| Doran Vargnus | 69074 | 45 | 1287, -9243, 42 | - |
| Craven Jonsbrow | 69077 | 25 | -2254, 7595, -14 | - |
| Endan Halson | 69082 | 14 | -2210, 7721, 10 | - |
| Sanian Shearsin | 69084 | 25 | -2101, 7798, 10 | - |
| Cleonae Kalen | 69110 | 22-26 | 504, -9251, 12 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Styria Fearnon | 69008 | 61 | 579, -9357, 15 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Nyuae the Cruel | 69010 | 42 | -3482, -1190, 129 | - |
| Sister of Erollisi | 69012 | 9-13 | 627, -9744, 60; 667, -9607, 138; 1254, -9946, 48 and 3 more | - |
| Tegea Prendyn | 69017 | 25 | 261, -9191, 3 | - |
| Euboea Delewyn | 69022 | 25 | 461, -9201, 8 | - |
| Antinime | 69026 | 22-24 | 360, -9375, -13 | - |
| Sister of Erollisi | 69043 | 7 | 627, -9744, 60; 667, -9607, 138; 1254, -9946, 48 and 3 more | - |
| Denken Strongpick | 69061 | 55 | 1589, 4035, 118 | - |
| Fendlemend Figlefop | 69062 | 55 | 2214, 3608, 3 | - |
| Nerbilik | 69064 | 20 | 740, 8712, 5 | 33 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| an aqua goblin | mob | 69003 | 6-10 | 15 |
| a reef shark | animal | 69054 | 4-6 | 15 |
| a shark | animal | 69069 | 13-17 | 14 |
| an aviak quetzel | mob | 69112 | 21-23 | 14 |
| an aviak turaco | mob | 69037 | 13-15 | 13 |
| a boat | mob | 69063 | 50-50 | 13 |
| an aviak starling | mob | 69072 | 9-11 | 13 |
| an aviak tanager | mob | 69113 | 17-19 | 13 |
| an isle goblin | mob | 69036 | 14-20 | 10 |
| an alluring siren | mob | 69002, 69016 | 12-13 | 8 |
| a seafury cyclops | mob | 69091 | 38-42 | 8 |
| tainted seafury cyclops | mob | 69096 | 46-46 | 8 |
| a gargoyle | mob | 69007 | 18-20 | 5 |
| a greater skeleton | mob | 69011 | 11-13 | 5 |
| an isle goblin shaman | mob | 69059 | 9-11 | 5 |
| a spectre | mob | 69099 | 33-37 | 4 |
| an isle goblin headhunter | mob | 69045 | 22-24 | 3 |
| an isle goblin warrior | mob | 69114 | 20-22 | 2 |
| isle goblin chieftan | mob | 69001 | 24-26 | 1 |
| an island goblin headhunter | mob | 69027 | 22-24 | 1 |
| a buccaneer | mob | 69097 | 25-27 | 1 |
| an isle goblin wizard | mob | 69117 | 14-16 | 1 |
| a cyclops | mob | 69128 | 38-42 | 1 |
| a pirate | mob | 69147 | 21-23 | 1 |
| an ancient cyclops | mob | 69150 | 40-42 | 1 |
| a goblin headmaster | mob | 69151 | 24-26 | 1 |
| aqua goblin sacrifice | mob | 69152 | 7-9 | 1 |

## Do not render

BraGob (69009, race 127, body type 66), Tagea Prendyn (69144, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Stormbreaker | 50-50 | fixed | g222310: 368013 |  | 100 | 0.67 | 1200 | 61 | emulator data only, low |
| Stormbreaker | 50-50 | fixed | g222312: 368015 |  | 100 | 0.67 | 1200 | 60 | emulator data only, low |
| SirensBane | 50-50 | fixed | g222311: 368014 |  | 100 | 0.67 | 1200 | 60 | emulator data only, low |
| SirensBane | 50-50 | fixed | g222313: 368016 |  | 100 | 0.67 | 1200 | 61 | emulator data only, low |
| Soarin Brightfeather | 30-34 | roamingPlaceholder | g222354: 343276 | an aviak quetzel 95 | 5 | 0.03 | 360 | 67 | emulator data only, low |
| isle goblin chieftan | 24-26 | stationaryPlaceholder | g69117: 343308 | an isle goblin wizard 75 | 25 | 0.17 | 360 | - | emulator data only, low |
| Brawn | 22-22 | stationaryPlaceholder | g222527: 368137 | an alluring siren 50 | 1-6h: 100; 7-19h: 0; 20-24h: 100 |  | 360 | - | partly corroborated, low |
| Dragoon Artellin | 21-21 | stationaryPlaceholder | g222528: 368138 | an alluring siren 50 | 1-6h: 100; 7-19h: 0; 20-24h: 100 |  | 360 | - | emulator data only, low |
| Dragoon Darl | 20-20 | stationaryPlaceholder | g222529: 368139 | an alluring siren 50 | 1-6h: 100; 7-19h: 0; 20-24h: 100 |  | 360 | - | emulator data only, low |
| Nyuae the Cruel | 42-42 | fixed (later era) | g224789: 369127 |  | 100 | 0 | 86400 | - | emulator data only, low |
| Sister of Erollisi | 7-13 | stationaryPlaceholder | g69043: 343208, 343210, 343211 and 3 more | Naya Driftwood 10 | 90 | 3.6 | 360 | - | emulator data only, low |
| Larisa Gelrith | 25-25 | fixed | g69014: 343217 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Ascania Halvbin | 23-25 | fixed | g69015: 343216 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Allizewsaur | 50-50 | roamingPlaceholder | g69018: 343231 | aqua goblin sacrifice 65 | 35 | 0.23 | 360 | 4 | partly corroborated, low |
| Glendl Vargnus | 25-25 | fixed | g69019: 343232 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Hugan Tunbrin | 25-25 | fixed | g69020: 343233 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Dixl Drool | 20-20 | fixed | g69024: 343206 |  | 100 | 0.67 | 340 | - | emulator data only, low |
| Elona Tunbrin | 24-24 | fixed | g69025: 343235 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Antinime | 22-24 | fixed | g69026: 343218 |  | 100 | 0.67 | 1200 | - | emulator data only, low |
| Paeonia Purnn | 25-25 | fixed | g69030: 343214 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Gull Skytalon | 35-35 | fixed (later era) | g69034: 343236 |  | 100 | 0 | 2580 | 14 | partly corroborated, low |
| Oracle of K`Arnon | 34-36 | fixed | g69044: 343209 |  | 100 | 0.67 | 23400 | - | partly corroborated, low |
| Phocaea Hapspenn | 25-25 | fixed | g69053: 343213 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Seplawishinl Bladeblight | 60-60 | fixed (later era) | g69060: 343229 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Denken Strongpick | 55-55 | fixed (later era) | g69061: 343243 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Zachariah Reigh | 25-25 | fixed | g69078: 343339 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Ran Aldorne | 25-25 | fixed | g69079: 343340 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Valaryn Elben | 25-25 | fixed | g69080: 343341 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Donoven Blurr | 25-25 | fixed | g69081: 343342 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Lorna Shearsin | 25-25 | fixed | g69083: 343344 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Dunvan Mercwinn | 25-25 | fixed | g69085: 343346 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Boog Mudtoe | 18-18 | roamingPlaceholder | g69128: 343265 | an aqua goblin 10, a cyclops 60, a pirate 15, an ancient cyclops 5 | 10.53 | 0.07 | 360 | 66 | emulator data only, low |
| Zyle Bensmill | 13-15 | roamingPlaceholder | g69092: 343234 | Dayle Jornin 50 | 50 | 0.33 | 360 | 1 | emulator data only, low |
| Quag Maelstrom | 45-45 | roamingPlaceholder (later era) | g69091: 343223, 343224, 343225 and 5 more | a seafury cyclops 93, tainted seafury cyclops 1 | 6 | 0.32 | 360 | 2 | partly corroborated, low |
| Guardian of K`Arnon | 38-42 | fixed | g69106: 343295 |  | 100 | 0.67 | 1200 | - | emulator data only, low |
| Toko Binlittle | 15-17 | fixed | g69121: 343207 |  | 100 | 0.67 | 340 | - | emulator data only, low |
| Goob Mudtoe | 22-22 | fixed | g222515: 368123 |  | 100 | 0.67 | 7200 ± 1800 | 63 | emulator data only, low |
| Gornit | 33-37 | fixed | g69129: 343195 |  | 100 | 0.67 | 360 | - | emulator data only, low |
| Capt Surestout | 18-22 | fixed | g69130: 343337 |  | 100 | 0.67 | 340 | - | emulator data only, low |
| Wiltin Windwalker | 31-33 | stationaryPlaceholder (later era) | g69097: 343283 | a buccaneer 80 | 20 | 0 | 4320 | - | partly corroborated, low |
| a pirate | 21-23 | roamingPlaceholder | g69128: 343265 | an aqua goblin 10, Boog Mudtoe 10, a cyclops 60, an ancient cyclops 5 | 15.79 | 0.11 | 360 | 66 | emulator data only, low |
| an ancient cyclops | 40-42 | roamingPlaceholder (later era) | g69128: 343265 | an aqua goblin 10, Boog Mudtoe 10, a cyclops 60, a pirate 15 | 5 | 0.03 | 360 | 66 | partly corroborated, low |
| a goblin headmaster | 24-26 | stationaryPlaceholder (later era) | g69027: 343319 | an island goblin headhunter 75 | 25 | 0.17 | 360 | - | emulator data only, low |
| Dayle Jornin | 14-16 | roamingPlaceholder | g69092: 343234 | Zyle Bensmill 50 | 50 | 0.33 | 360 | 1 | emulator data only, low |
| Naya Driftwood | 15-17 | stationaryPlaceholder | g69043: 343208, 343210, 343211 and 3 more | Sister of Erollisi 70, Sister of Erollisi 20 | 10 | 0.4 | 360 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: oot/Capt_Surestout.lua:17 | a lesser spirit (69149) | ?, ?, ? | 0 |
| takp-quests: oot/Styria_Fearnon.lua:10 | Sentry Xyrin (69132) | -7332, -612, 1 | 0 |
| takp-quests: oot/tainted_seafury_cyclops.lua:2 | corrupted seafury cyclops (69142) | ?, ?, ? | 0 |
| peq-quests: oot/#Kaiaren.lua:102 | unresolved (893) | ?, ?, ? | 0 |
| peq-quests: oot/Capt_Surestout.pl:8 | a lesser spirit (69149) | ?, ?, ? | 0 |
| peq-quests: oot/player.pl:13 | unresolved (69141) | -9169, 265, -20.5 | 0 |
| peq-quests: oot/Styria_Fearnon.lua:11 | Sentry Xyrin (69132) | -7332, -612, 1 | 0 |
| peq-quests: oot/tainted_seafury_cyclops.pl:11 | corrupted seafury cyclops (69142) | ?, ?, ? | 0 |

## Conditions and clock

Condition 1 StormSirens; Condition 2 SirensStorm. EnableStorm-Sirens: hour 20, sets condition 1 to 1; DisableStorm-Sirens: hour 16, sets condition 1 to 0; EnableSirens-Storm: hour 16, sets condition 2 to 1; DisableSirens-Storm: hour 20, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 64 | random | picks any other waypoint | 3 | 373 | 1, 2, 3 | 2 |
| 65 | random | picks any other waypoint | 42 | 277 | 18, 36, 40 | 5 |
| 2 | random | picks any other waypoint | 65 | 315 | 53 | 8 |
| 4 | circular | after the last waypoint it goes to the first | 10 | 678 | 1, 2, 3, 4, 5, 6, 7, 8 and 2 more | 1 |
| 1 | circular | after the last waypoint it goes to the first | 5 | 606 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 15 | 882 | none | 1 |
| 68 | random | picks any other waypoint | 47 | 635 | none | 6 |
| 33 | circular | after the last waypoint it goes to the first | 4 | 882 | none | 1 |
| 66 | circular | after the last waypoint it goes to the first | 5 | 384 | 2, 3, 4, 5 | 1 |
| 67 | patrol | reverses at each end | 9 | 189 | none | 1 |
| 61 | oneWayDepop | despawns at the end | 17 | 6328 | 1, 2, 3, 4, 5, 6, 7, 8 and 9 more | 2 |
| 60 | oneWayDepop | despawns at the end | 19 | 7375 | 1, 2, 3, 4, 5, 6, 7, 8 and 11 more | 2 |
| 63 | oneWayRepop | despawns at the end and starts its respawn timer | 4 | 268 | none | 1 |

## Problems found

floorMismatch 22. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
