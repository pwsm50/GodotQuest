# Misty Thicket (`misty`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 230 | 246 |
| Path grids | 7 (83 waypoints) | 156 |
| Same place within 5 units | 75 | |
| Groups with several entries | 17 of 52 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 37 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 152, mob 47, named 9, guard 9, questNpc 8, merchant 5.

Respawn seconds in TAKP: 145 (151), 360 (35), 350 (32), 900 (11), 1800 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 230 of 230 TAKP points. The next best convention supports 59. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 14 have geometry overhead, and 230 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/mistythicket.html) (text 04/10/02, map 04/10/02). Listed types with no name match in either database: Bixies, Goblin Wizard. Listed notable NPCs with no match: Slaythe.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Misty_Thicket) zone page timer: 4:50. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, wall guards about 20:00, and warns that it is unreliable. TAKP's most common timer is 145 s. Notables with no match: Slaythe.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Hanga Wiskin | 33085 | 30 | 332, -2270, -6 | - |
| Topper Drodo | 33086 | 30 | 585, -2356, -6 | - |
| Tipa Lighten | 33087 | 30 | 581, -2201, -6 | - |
| Sonsa Fromp | 33088 | 25 | 672, -2210, -6 | - |
| Bim Buskin | 33089 | 30 | 905, -2344, -6 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Deputy Looh | 33067 | 27 | -789, -461, 55 | - |
| Deputy Budo | 33068 | 39 | -235, -145, 17 | - |
| Deputy Drebo | 33069 | 29 | -242, -129, 17 | - |
| Deputy Eigon | 33070 | 30 | -126, -23, 4 | 4 |
| Deputy Asler | 33071 | 30 | -93, -40, 2 | - |
| Deputy Felp | 33072 | 25 | 359, -61, 7 | - |
| Deputy Keld | 33073 | 25 | -108, -40, 3 | - |
| Deputy Tagil | 33090 | 50 | 481, -2482, -7 | - |
| Deputy Vastin | 33091 | 50 | 501, -2483, -7 | - |
| Deputy Poolt | 33151 | 20 | -126, -23, 4 | 4 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Blixkin Entopop | 33066 | 27 | -297, -1123, -1 | 3 |
| Bidils the Quickhand | 33076 | 61 | 330, -1994, -14 | - |
| Ella Foodcrafter | 33077 | 50 | -655, -643, 3 | 5 |
| Bronin Higginsbot | 33079 | 9-11 | -755, -470, 112 | - |
| Fajio Knejo | 33092 | 55 | -129, -53, 4 | - |
| Lil Honeybugger | 33129 | 1-3 | -852, -2271, 2 | - |
| Joogl Honeybugger | 33134 | 9-11 | -851, -2263, 2 | - |
| Gunrich | 33135 | 5 | -246, 798, 5 | 2 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a large bat | animal | 33048 | 3-5 | 66 |
| a fire beetle | animal | 33024 | 2-2 | 63 |
| a large thicket rat | animal | 33030 | 3-5 | 60 |
| a bat | animal | 33028 | 1-1 | 59 |
| a black wolf | animal | 33031 | 1-1 | 59 |
| a bixie | mob | 33099, 33233 | 1-2 | 52 |
| a mangy rat | animal | 33239 | 1-3 | 51 |
| a large fruit bat | animal | 33025 | 4-6 | 50 |
| a large rat | animal | 33005 | 1-1 | 48 |
| a large yellowjacket | mob | 33050 | 3-5 | 48 |
| a giant bat | animal | 33001 | 5-7 | 47 |
| a giant fruit bat | animal | 33020 | 7-9 | 47 |
| a bixie drone | mob | 33019 | 2-2 | 45 |
| a goblin warrior | mob | 33012 | 4-8 | 33 |
| a goblin worker | mob | 33237 | 1-1 | 32 |
| a goblin whelp | mob | 33238 | 1-1 | 32 |
| a large wood spider | animal | 33040 | 3-5 | 31 |
| orc centurion | mob | 33037 | 8-10 | 29 |
| a spiderling | animal | 33021 | 1-3 | 27 |
| a moss snake | animal | 33017 | 1-1 | 21 |
| an orc lumberjack | mob | 33002 | 8-10 | 18 |
| a giant wasp | animal | 33003 | 7-9 | 18 |
| a diseased rat | animal | 33004, 33044 | 3-5 | 18 |
| a tree snake | animal | 33011 | 4-6 | 18 |
| a shadow wolf | animal | 33032 | 3-5 | 18 |
| orc pawn | mob | 33034 | 1-1 | 18 |
| a giant yellowjacket | mob | 33226 | 7-9 | 18 |
| a young kodiak | mob | 33228 | 9-11 | 18 |
| a black bear | animal | 33000 | 3-5 | 16 |
| a giant rat | animal | 33007 | 2-4 | 16 |
| a giant thicket rat | animal | 33039 | 7-9 | 16 |
| a giant spider | animal | 33013 | 7-9 | 12 |
| a giant scarab | mob | 33023 | 9-11 | 12 |
| a giant wood spider | animal | 33152 | 7-9 | 12 |
| a halfling skeleton | mob | 33006, 33056 | 4-6 | 11 |
| orc oracle | mob | 33064 | 8-10 | 11 |
| orc apprentice | mob | 33113 | 1-3 | 11 |
| orc legionnaire | mob | 33245 | 11-15 | 11 |
| a shadowed assassin | mob | 33063, 33231 | 3-7 | 5 |
| a thorn drakeling | mob | 33097 | 3-5 | 4 |
| a Klaknak drone | mob | 33156 | 2-2 | 4 |
| a Klaknak warrior | mob | 33243 | 2-2 | 4 |
| a lesser mummy | mob | 33008 | 10-12 | 2 |
| a skeleton | mob | 33229 | 4-6 | 2 |
| a dread corpse | mob | 33236 | 8-10 | 2 |
| a zombie | mob | 33244 | 6-10 | 2 |
| a bixie queen | mob | 33149 | 3-5 | 1 |
| a goblin shaman | mob | 33234 | 7-11 | 1 |
| a goblin alchemist | mob | 33235 | 15-17 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a lesser mummy | 10-12 | stationaryPlaceholder | g33229: 341117, 341118 | a skeleton 40, a dread corpse 15, a zombie 20 | 25 | 0.26 | 350 | - | emulator data only, low |
| Ember | 1-1 | fixed | g33065: 341173 |  | 100 | 0.52 | 360 | - | emulator data only, low |
| Blixkin Entopop | 27-27 | fixed | g33066: 341174 |  | 100 | 0.52 | 360 | 3 | emulator data only, low |
| Deputy Looh | 27-27 | fixed | g33067: 341301 |  | 100 | 0.52 | 900 | - | emulator data only, low |
| Deputy Budo | 39-39 | fixed | g33068: 341302 |  | 100 | 0.52 | 900 | - | emulator data only, low |
| Deputy Drebo | 29-29 | fixed | g33069: 341303 |  | 100 | 0.52 | 900 | - | emulator data only, low |
| Deputy Eigon | 30-30 | roamingPlaceholder | g33151: 341307 | Deputy Poolt 50 | 50 | 0.26 | 900 | 4 | emulator data only, low |
| Deputy Asler | 30-30 | fixed | g33071: 341281 |  | 100 | 0.52 | 900 | - | emulator data only, low |
| Deputy Felp | 25-25 | fixed | g33072: 341300 |  | 100 | 0.52 | 900 | - | emulator data only, low |
| Deputy Keld | 25-25 | fixed | g33073: 341282 |  | 100 | 0.52 | 900 | - | emulator data only, low |
| Ella Foodcrafter | 50-50 | fixed (later era) | g33077: 341172 |  | 100 | 0 | 900 | 5 | emulator data only, low |
| Bronin Higginsbot | 9-11 | fixed | g33079: 341176 |  | 100 | 0.52 | 360 | - | emulator data only, low |
| Old Gourdhead | 1-1 | fixed (later era) | g33080: 341196 |  | 100 | 0 | 145 | - | partly corroborated, low |
| Relia Wastein | 15-15 | fixed | g33082: 341279 |  | 100 | 0.52 | 360 | 6 | emulator data only, low |
| Faano Windmaker | 15-15 | fixed | g33083: 341280 |  | 100 | 0.52 | 360 | 7 | emulator data only, low |
| Deputy Tagil | 50-50 | fixed | g33090: 341298 |  | 100 | 0.52 | 900 | - | emulator data only, low |
| Deputy Vastin | 50-50 | fixed | g33091: 341299 |  | 100 | 0.52 | 900 | - | emulator data only, low |
| Fajio Knejo | 55-55 | fixed (later era) | g33092: 341306 |  | 100 | 0 | 900 | - | emulator data only, low |
| Rusbek the Inhospitable | 11-11 | fixed (later era) | g33093: 341315 |  | 100 | 0 | 360 | - | emulator data only, low |
| a thorn drakeling | 3-5 | roamingPlaceholder (later era) | g222408: 368055 | a large thicket rat 33, a large yellowjacket 33 | 34 | 0 | 145 | - | emulator data only, low |
| a thorn drakeling | 3-5 | roamingPlaceholder (later era) | g222409: 368056, 368057 | a moss snake 12, a spiderling 12, a fire beetle 12, a bat 12, a large thicket rat 13, a black wolf 13 and 1 more | 13 | 0.13 | 145 | - | emulator data only, low |
| a thorn drakeling | 3-5 | roamingPlaceholder (later era) | g222411: 368058 | a large yellowjacket 50 | 50 | 0 | 145 | - | emulator data only, low |
| Mooto | 9-11 | roamingPlaceholder | g33104: 341139 | a goblin warrior 30, a goblin shaman 28, a goblin alchemist 2 | 40 | 0.21 | 360 | 1 | partly corroborated, low |
| Cozy | 7-9 | fixed (later era) | g33118: 341313 |  | 100 | 0 | 360 | - | emulator data only, low |
| Rufus | 7-9 | fixed (later era) | g33119: 341314 |  | 100 | 0 | 360 | - | emulator data only, low |
| Brock Brawlbottom | 11-13 | fixed | g33128: 341175 |  | 100 | 0.52 | 360 | - | emulator data only, low |
| Lil Honeybugger | 1-3 | fixed | g33129: 341278 |  | 100 | 0.52 | 360 | - | emulator data only, low |
| Joogl Honeybugger | 9-11 | fixed | g33134: 341292 |  | 100 | 0.52 | 360 | - | emulator data only, low |
| Gunrich | 5-5 | fixed | g33135: 341316 |  | 100 | 0.52 | 1800 | 2 | partly corroborated, low |
| a bixie queen | 3-5 | stationaryPlaceholder | g33149: 361410 | a bixie 67 | 33 | 0.17 | 145 | - | partly corroborated, low |
| Deputy Poolt | 20-20 | roamingPlaceholder | g33151: 341307 | Deputy Eigon 50 | 50 | 0.26 | 900 | 4 | emulator data only, low |
| a Klaknak drone | 2-2 | roamingPlaceholder | g225872: 341215, 341216, 341217 and 1 more | a fire beetle 66, Prince Klaknak 4, Queen Klaknak 4, Princess Klaknak 4, a Klaknak warrior 4 | 18 | 0.37 | 145 | - | emulator data only, low |
| a skeleton | 4-6 | stationaryPlaceholder | g33229: 341117, 341118 | a lesser mummy 25, a dread corpse 15, a zombie 20 | 40 | 0.41 | 350 | - | emulator data only, low |
| a goblin shaman | 7-11 | roamingPlaceholder | g33104: 341139 | a goblin warrior 30, Mooto 40, a goblin alchemist 2 | 28 | 0.15 | 360 | 1 | emulator data only, low |
| a goblin alchemist | 15-17 | roamingPlaceholder | g33104: 341139 | a goblin warrior 30, Mooto 40, a goblin shaman 28 | 2 | 0.01 | 360 | 1 | emulator data only, low |
| a dread corpse | 8-10 | stationaryPlaceholder | g33229: 341117, 341118 | a lesser mummy 25, a skeleton 40, a zombie 20 | 15 | 0.16 | 350 | - | emulator data only, low |
| Prince Klaknak | 2-2 | roamingPlaceholder | g225872: 341215, 341216, 341217 and 1 more | a fire beetle 66, a Klaknak drone 18, Queen Klaknak 4, Princess Klaknak 4, a Klaknak warrior 4 | 4 | 0.08 | 145 | - | emulator data only, low |
| Queen Klaknak | 8-10 | roamingPlaceholder | g225872: 341215, 341216, 341217 and 1 more | a fire beetle 66, a Klaknak drone 18, Prince Klaknak 4, Princess Klaknak 4, a Klaknak warrior 4 | 4 | 0.08 | 145 | - | partly corroborated, low |
| Princess Klaknak | 2-2 | roamingPlaceholder | g225872: 341215, 341216, 341217 and 1 more | a fire beetle 66, a Klaknak drone 18, Prince Klaknak 4, Queen Klaknak 4, a Klaknak warrior 4 | 4 | 0.08 | 145 | - | emulator data only, low |
| a Klaknak warrior | 2-2 | roamingPlaceholder | g225872: 341215, 341216, 341217 and 1 more | a fire beetle 66, a Klaknak drone 18, Prince Klaknak 4, Queen Klaknak 4, Princess Klaknak 4 | 4 | 0.08 | 145 | - | emulator data only, low |
| a zombie | 6-10 | stationaryPlaceholder | g33229: 341117, 341118 | a lesser mummy 25, a skeleton 40, a dread corpse 15 | 20 | 0.21 | 350 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: misty/Bronin_Higginsbot.lua:10 | Slaythe (33146) | 893, 664, -34.73 | 0 |
| peq-quests: misty/#a_tired_farmer.pl:26 | unresolved (33159) | -1152, -362, 1.19 | 0 |
| peq-quests: misty/Bronin_Higginsbot.pl:16 | Slaythe (33146) | 893, 664, -34.73 | 0 |
| peq-quests: misty/Crysta_Tagglefoot.lua:35 | unresolved (357010) | ?, ?, ? | 0 |
| peq-quests: misty/Crysta_Tagglefoot.lua:48 | unresolved (33165) | -2395.99, 757.44, -2 | 0 |
| peq-quests: misty/Crysta_Tagglefoot.lua:49 | unresolved (33161) | -2395.84, 496.42, -453 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | circular | after the last waypoint it goes to the first | 16 | 2031 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 20 | 1213 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 28 | 1702 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 7 | 20 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 2 | 10 | none | 1 |
| 2 | patrol | reverses at each end | 7 | 1216 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 3 | 102 | none | 1 |

## Problems found

weightSum 4, missingGrid 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
