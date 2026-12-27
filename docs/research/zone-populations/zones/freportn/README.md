# North Freeport (`freportn`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 114 | 108 |
| Path grids | 12 (606 waypoints) | 12 |
| Same place within 5 units | 104 | |
| Groups with several entries | 0 of 111 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 8 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 47, questNpc 25, trainer 22, guard 7, named 4, invisibleTrigger 3, mob 2, animal 2, banker 2.

Respawn seconds in TAKP: 640 (114). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 114 of 114 TAKP points. The next best convention supports 35. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

4 points are in water, 114 have geometry overhead, and 114 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/freeport) (original date not shown, page edited by its current maintainer Aug 25th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/North_Freeport) zone page timer: 24:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 24:00, and warns that it is unreliable. TAKP's most common timer is 640 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Groflah Steadirt | 8001 | 20 | -15, 529, 17 | - |
| Rashinda Elore | 8002 | 50 | 290, 302, 4 | - |
| Gern Tassel | 8014 | 45 | 70, -56, 18 | - |
| Inisis Trimpet | 8018 | 45 | -118, 579, 18 | - |
| Orex Nolus | 8019 | 45 | 220, -119, -10 | - |
| Egasia Reenix | 8020 | 45 | 119, 301, 60 | - |
| Nosspri Andrika | 8021 | 45 | 100, 390, -24 | - |
| Perep Chen | 8022 | 45 | 105, 313, -24 | - |
| Locarme Zennix | 8023 | 45 | 104, 284, -10 | - |
| Amata D`Lavi | 8024 | 45 | 102, 313, -10 | - |
| Direlee Furme | 8025 | 45 | 101, 388, -10 | - |
| Geep Tresoj | 8026 | 45 | 92, 429, -10 | - |
| Aimie Moonspin | 8029 | 45 | -53, -245, 4 | - |
| Kyrin Steelbone | 8030 | 45 | -20, 470, 4 | - |
| Winoyn | 8031 | 45 | -109, -176, 4 | - |
| Mevah Toklius | 8033 | 28 | 89, 397, -24 | - |
| Lysric Loresinger | 8041 | 22 | -144, 579, 4 | - |
| Hulos Ghenar | 8047 | 31 | 88, 269, -10 | - |
| Markin Ironwhite | 8048 | 26 | 194, -115, 4 | - |
| Amber | 8064 | 45 | -183, 202, 18 | - |
| Jekel Enhied | 8065 | 28 | -116, 556, 4 | - |
| Rhensa Steadirt | 8069 | 45 | -9, 534, 3 | - |
| Ardiflah Steadirt | 8070 | 45 | -26, 482, 3 | - |
| Gibbon Morfield | 8072 | 45 | 287, 284, -10 | - |
| Yellus Gravien | 8073 | 45 | 301, 273, -10 | - |
| Jusia Vapious | 8078 | 28 | 244, -132, 4 | - |
| Tradesman Lyna | 8084 | 45 | -102, 191, 4 | - |
| Tradesman Tulan | 8085 | 45 | -130, 209, 4 | - |
| Innkeep Palola | 8086 | 45 | -186, -62, 4 | - |
| Galio | 8087 | 45 | -186, -40, 4 | - |
| Bran Greenglade | 8088 | 45 | -108, -127, 3 | - |
| Alec Greenglade | 8089 | 45 | -93, -127, 3 | - |
| Wahnig Nooz | 8090 | 45 | -83, -183, 18 | - |
| Jallen Nooz | 8091 | 45 | -103, -198, 4 | - |
| Soris Silverfield | 8092 | 45 | -33, -229, 4 | - |
| Peran Silverfield | 8093 | 45 | -33, -215, 4 | - |
| Lystyn Wyspin | 8094 | 45 | 27, -138, 2 | - |
| Svinal Wyspin | 8095 | 45 | 64, -153, 2 | - |
| Judicla Riverfield | 8097 | 45 | 70, -33, 4 | - |
| Shania Tassel | 8098 | 45 | 85, -33, 4 | - |
| Innkeep Rille | 8099 | 45 | 72, 72, 4 | - |
| Innkeep Evelona | 8100 | 45 | 71, 57, 4 | - |
| Falia Frikniller | 8103 | 23 | -106, 78, 2 | - |
| Jade | 8105 | 45 | -170, 201, 4 | - |
| Valla Strongbranch | 8106 | 45 | -75, -39, 3 | - |
| Timor Strongbranch | 8107 | 45 | -103, -56, 4 | - |
| Trudie Steelbone | 8108 | 45 | -33, 470, 4 | - |
| Donala Baris | 8112 | 45 | 212, -130, 18 | - |
| Lindie Rains | 8123 | 25 | 8, -159, 4 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Edwardian Holyblade | 8015 | 61 | 259, -188, 4 | - |
| Salinsa Delfdosan | 8016 | 61 | -24, 332, -9 | - |
| Nashia Lanseb | 8032 | 61 | -90, 584, 5 | - |
| Arem Ulosia | 8034 | 61 | 75, 414, 4 | - |
| Lanis Herion | 8035 | 61 | 67, 342, 4 | - |
| Thurion Desius | 8036 | 61 | 132, 393, 60 | - |
| Gygus Remnara | 8037 | 61 | 139, 339, -24 | - |
| Serna Tasknon | 8038 | 61 | 46, 352, 60 | - |
| Ghonic Erharn | 8039 | 61 | 84, 297, 4 | - |
| Plur Etinu | 8040 | 61 | 67, 358, 46 | - |
| Celsar Vestagon | 8042 | 61 | 75, 348, 18 | - |
| Palious Jarten | 8043 | 61 | 92, 305, -24 | - |
| Merko Quetalis | 8044 | 61 | 214, -187, -10 | - |
| Jemoz Lerkarson | 8049 | 61 | 60, 350, -26 | - |
| Eestyana Naestra | 8050 | 61 | 186, -125, 18 | - |
| Tholius Quey | 8051 | 61 | 140, 351, 74 | - |
| Marus Kemson | 8066 | 61 | -112, 529, 4 | - |
| Sten Harnak | 8067 | 61 | -73, 567, 4 | - |
| Caskin Marsheart | 8068 | 61 | -145, 572, 18 | - |
| Theron Rolius | 8075 | 61 | 239, -141, 4 | - |
| Kalatrina Plossen | 8076 | 61 | 185, -45, 4 | - |
| Valeron Dushire | 8077 | 61 | 229, -182, 4 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Sentry Warren | 8052 | 35 | 86, 414, 3 | 8 |
| Sentry Theo | 8053 | 37 | 76, 371, 60 | 9 |
| Sentry Meighan | 8054 | 34 | 37, 359, -9 | - |
| Sentry Gallius | 8055 | 35 | 38, 340, -9 | - |
| Sentry Janeal | 8056 | 30 | 147, 364, -24 | - |
| Sentry Boris | 8057 | 33 | 147, 335, -24 | - |
| Sentry Andlin | 8058 | 35 | -91, 337, 4 | 10 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Bondl Felligan | 8003 | 45 | 472, 589, -15 | - |
| Sir Hallis | 8004 | 30 | -188, 563, 4 | 1 |
| Sir Arlin | 8005 | 30 | -9, -11, 4 | 2 |
| Sir Lishmin | 8006 | 30 | 306, 382, -10 | 3 |
| Sir Shalint | 8007 | 35 | -220, 392, 4 | 4 |
| Sir Drolfis | 8009 | 41 | 18, -219, 1 | - |
| Sir Costkin | 8010 | 30 | -63, -244, 4 | - |
| Sir Breel | 8011 | 30 | -30, -189, 4 | - |
| Sir Ackmin | 8045 | 30 | 153, 64, 4 | 6 |
| Sir Xantille | 8046 | 35 | -34, -56, 4 | 7 |
| Sir Phallin | 8059 | 30 | -183, 314, 4 | - |
| Sir Rophol | 8060 | 30 | -161, 314, 4 | - |
| Sir Penan | 8061 | 30 | -174, 360, 4 | - |
| Sir Ollin | 8062 | 30 | -172, 341, 18 | - |
| Sir Noshon | 8063 | 30 | -185, 366, 18 | - |
| Sir Mollin | 8071 | 26 | 302, 341, -10 | - |
| Sir Artanis | 8074 | 30 | 213, -20, -9 | 11 |
| Sir Iot | 8079 | 35 | 220, -75, -10 | - |
| Sir Fosco | 8080 | 25 | 200, -75, -10 | - |
| Sir Hogo | 8081 | 30 | 212, -78, -10 | 12 |
| Sir Glimmon | 8082 | 30 | 207, -128, -10 | - |
| Sir Folon | 8083 | 30 | 190, -128, 4 | - |
| Ton Twostring | 8101 | 25 | -76, 580, 4 | - |
| Felisity Starbright | 8102 | 25 | -107, 551, 4 | - |
| Onytir Seavin | 8109 | 15 | 80, 5, 2 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a minnow | mob | 8000 | 1-1 | 2 |
| a piranha | animal | 8012 | 2-2 | 2 |

## Do not render

Freeport Harbormaster (8114, race 127, body type 66), _ (8158, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Sir Willam | 40-40 | fixed | g8008: 332542 |  | 100 | 0.94 | 640 | 5 | emulator data only, low |
| Zigg Flin | 25-25 | fixed | g8013: 332544 |  | 100 | 0.94 | 640 | - | emulator data only, low |
| Dunore Moorwing | 11-11 | fixed | g8113: 332580 |  | 100 | 0.94 | 640 | - | emulator data only, low |
| Laken Boorheez | 10-10 | fixed | g8116: 332482 |  | 100 | 0.94 | 640 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: freportn/a_greater_spirit.lua:13 | a greater spirit (8118) | 67, 103, 32.1 | 0 |
| takp-quests: freportn/a_greater_spirit.lua:16 | a greater spirit (8118) | 67, 103, 32.1 | 0 |
| takp-quests: freportn/a_greater_spirit.lua:19 | a greater spirit (8118) | 67, 103, 32.1 | 0 |
| takp-quests: freportn/Bondl_Felligan.lua:8 | a greater spirit (8117) | 62, 66, 32.1 | 0 |
| takp-quests: freportn/Merko_Quetalis.lua:65 | Guard Willia (8110) | -257, 132, -17 | 0 |
| peq-quests: freportn/#Elder_Spirit_of_Enlightenment.lua:162 | unresolved (8119) | 41, 73, 17.13 | 0 |
| peq-quests: freportn/#Elder_Spirit_of_Enlightenment.lua:163 | unresolved (8120) | 50.65, 72.66, 17.13 | 0 |
| peq-quests: freportn/#Elder_Spirit_of_Enlightenment.lua:164 | unresolved (8121) | 57.8, 67.3, 17.13 | 0 |
| peq-quests: freportn/#Elder_Spirit_of_Enlightenment.lua:165 | unresolved (8122) | 56.7, 59.5, 17.13 | 0 |
| peq-quests: freportn/#Elder_Spirit_of_Enlightenment.lua:166 | Lindie Rains (8123) | 46.3, 55, 17.13 | 0 |
| peq-quests: freportn/#Elder_Spirit_of_Enlightenment.lua:203 | unresolved (8125) | 45.15, 61.72, 17.13 | 0 |
| peq-quests: freportn/#Elder_Spirit_of_Enlightenment.lua:208 | unresolved (8126) | 45.1, 67.5, 17.13 | 0 |
| peq-quests: freportn/#Elder_Spirit_of_Enlightenment.lua:221 | unresolved (8124) | 50.25, 64, 17.13 | 0 |
| peq-quests: freportn/Bondl_Felligan.lua:18 | a greater spirit (8117) | 62, 66, 32.1 | 0 |
| peq-quests: freportn/Bondl_Felligan.lua:19 | a greater spirit (8118) | 67, 103, 32.1 | 0 |
| peq-quests: freportn/Merko_Quetalis.lua:36 | Guard Willia (8110) | -257, 132, -17 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 6 | circular | after the last waypoint it goes to the first | 69 | 145 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 17 | 77 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 42 | 125 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 47 | 197 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 23 | 97 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 53 | 81 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 37 | 82 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 8 | 125 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 22 | 64 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 226 | 151 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 37 | 96 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 25 | 82 | none | 1 |

## Problems found

weightSum 2. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
