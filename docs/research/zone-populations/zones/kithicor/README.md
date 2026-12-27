# Kithicor Forest (`kithicor`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Era: opened 1999-03-16 (medium confidence). The night undead population is not dated. TAKP ties 309 points to one content flag and 131 to its opposite.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 482 | 231 |
| Path grids | 10 (1398 waypoints) | 136 |
| Same place within 5 units | 83 | |
| Groups with several entries | 19 of 56 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 148 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 401, animal 42, named 15, merchant 13, guard 5, questNpc 3, trainer 2, invisibleTrigger 1.

Respawn seconds in TAKP: 320 (470), 17200 ± 450 (6), 1200 (2), 360 (1), 1500 (1), 3600 (1), 28800 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 459 of 482 TAKP points. The next best convention supports 46. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

20 points are in water, 59 have geometry overhead, and 482 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/kithicor.html) (text 02/07/01, map 11/01/00). Listed types with no name match in either database: Bixies, Zombies, Giant Pirahnas, Orc Pawns, Decayed  Knight, Deceased  Deserter, Failed Experiment Pet. Listed notable NPCs with no match: Renkil Gan'Shralok, Eennot, Regis, Kobb, Dark Elf NPC's.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Kithicor_Forest) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 320 s. Notables with no match: and the other Shralok Orcs, Eenot, Kobb.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Innkeep Morgan | 20069 | 30 | 1441, 2386, 300 | - |
| Innkeep Min | 20070 | 30 | 1465, 2383, 300 | - |
| Mune Woodchopper | 20072 | 45 | 1458, 2263, 299 | - |
| Elsbyth | 20075 | 35 | -775, 3083, 475 | - |
| Innkeep Lynnie | 20076 | 30 | -306, 3794, 496 | - |
| Innkeep Jurn | 20077 | 30 | -280, 3821, 495 | - |
| Lena Leatherspinner | 20078 | 45 | -263, 4001, 499 | - |
| Krile Arrowsmith | 20079 | 45 | -329, 3874, 500 | - |
| Jeena Firechaser | 20080 | 30 | -215, 3807, 496 | - |
| Innkeep Grace | 20082 | 30 | 1095, -683, -40 | - |
| Innkeep Darvon | 20083 | 30 | 1138, -672, -40 | - |
| Eithne Walker | 20084 | 45 | 1427, -824, -44 | - |
| Clomen Walker | 20089 | 45 | 1443, -839, -44 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Morin Shadowbane | 20071 | 61 | 1522, 2315, 300 | - |
| Kithicor | 20074 | 61 | -569, 1961, 227 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| skeleton guard | 20204 | 32-34 | 816, 2299, 274 | - |
| zombie guard | 20434 | 35-36 | 773, 2304, 274; 840, 2333, 280; 827, 2309, 276 and 1 more | - |
| Captain Shralok | 20511 | 16-18 | -740, 4536, 609 | 3 |
| Skeletal guard | 20522 | 35-37 | 773, 2304, 274; 840, 2333, 280; 827, 2309, 276 and 1 more | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Leaf Falldim | 20066 | 35 | 1394, 2288, 298 | - |
| Ged Twigborn | 20081 | 25 | 700, 4421, 655 | - |
| Gandari | 20085 | 35 | 1471, 2421, 300 | - |
| Grim Oakfist | 20220 | 30 | 1148, -679, -40 | - |
| Brollus Hoost | 20502 | 17 | 1148, -679, -40 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a bixie drone | mob | 20004 | 2-2 | 262 |
| a bixie | mob | 20015 | 1-1 | 262 |
| a goblin worker | mob | 20020 | 1-1 | 262 |
| a black wolf | animal | 20051 | 1-5 | 262 |
| a skeleton | mob | 20096 | 4-6 | 239 |
| a ghoul | mob | 20025 | 13-17 | 157 |
| a giant spider | animal | 20013 | 7-9 | 156 |
| a zombie | mob | 20026, 20169 | 6-10 | 156 |
| a young kodiak | mob | 20031 | 9-11 | 156 |
| a darkweed snake | animal | 20035 | 8-10 | 156 |
| an orc warrior | mob | 20048 | 6-10 | 156 |
| a giant scarab | mob | 20093 | 7-9 | 156 |
| an orc raider | mob | 20115 | 3-5 | 156 |
| a goblin | mob | 20172 | 4-8 | 156 |
| enraged dread wolf | animal | 20050 | 40-40 | 141 |
| decaying healer | mob | 20154 | 35-37 | 141 |
| dreaded wolf | animal | 20226 | 33-33 | 141 |
| tortured healer | mob | 20263 | 29-31 | 141 |
| dread wolf | animal | 20274 | 29-31 | 141 |
| undead cleric | mob | 20409 | 32-34 | 141 |
| zombie trooper | mob | 20489 | 29-31 | 141 |
| skeleton trooper | mob | 20223 | 30-32 | 125 |
| a shadow wolf | animal | 20022 | 3-5 | 78 |
| a tree snake | animal | 20030 | 4-6 | 78 |
| a black bear | animal | 20092 | 3-5 | 78 |
| a willowisp | mob | 20116 | 9-11 | 78 |
| an orc scout | mob | 20171 | 1-3 | 78 |
| skeleton squad leader | mob | 20113 | 33-35 | 67 |
| skeleton officer | mob | 20200 | 35-37 | 67 |
| zombie commander | mob | 20212 | 35-37 | 67 |
| a skeletal warrior | mob | 20252 | 32-32 | 67 |
| infected officer | mob | 20008 | 18-22 | 58 |
| undead advisor | mob | 20011 | 29-31 | 58 |
| rotted tactician | mob | 20213 | 36-38 | 58 |
| zombie infantry | mob | 20229 | 29-31 | 58 |
| skeleton advisor | mob | 20234 | 36-38 | 58 |
| undead mendicant | mob | 20247 | 33-35 | 58 |
| rotting officer | mob | 20260 | 35-35 | 58 |
| zombie advisor | mob | 20278 | 36-37 | 58 |
| revenging knight | mob | 20404 | 35-37 | 58 |
| skeleton infantry | mob | 20464 | 30-35 | 58 |
| a fire beetle | animal | 20032 | 2-2 | 29 |
| a Klaknak drone | mob | 20018 | 2-2 | 28 |
| a Klaknak warrior | mob | 20019 | 2-2 | 28 |
| a mangy rat | animal | 20021 | 1-3 | 28 |
| a bat | animal | 20034 | 1-1 | 28 |
| a moss snake | animal | 20039 | 1-1 | 28 |
| a large rat | animal | 20049 | 1-1 | 28 |
| a spiderling | animal | 20167 | 1-3 | 28 |
| a werewolf | mob | 20503 | 18-22 | 28 |
| decaying officer | mob | 20003, 20023 | 33-35 | 16 |
| risen commander | mob | 20006 | 35-37 | 16 |
| decaying commander | mob | 20135 | 36-38 | 16 |
| rotting knight | mob | 20141 | 35-37 | 16 |
| wandering warrior | mob | 20218 | 35-35 | 16 |
| decaying footman | mob | 20221 | 32-34 | 16 |
| tormented corporal | mob | 20239 | 30-30 | 16 |
| decaying trooper | mob | 20253 | 30-32 | 16 |
| fallen warrior | mob | 20257 | 32-34 | 16 |
| decaying warrior | mob | 20499 | 30-32 | 16 |
| a large piranha | animal | 20191 | 10-13 | 12 |
| a shadowed man | mob | 20001, 20033, 20501 | 24-26 | 5 |
| a lesser mummy | mob | 20017 | 10-12 | 5 |
| fallen advisor | mob | 20007 | 30-32 | 4 |
| risen corporal | mob | 20009 | 35-37 | 4 |
| decayed soldier | mob | 20250 | 32-34 | 4 |
| tainted swordsman | mob | 20005 | 29-31 | 3 |
| decaying swordsman | mob | 20209 | 35-35 | 3 |
| rotting priest | mob | 20433 | 35-37 | 3 |
| a giant bat | animal | 20012 | 9-11 | 2 |
| a cliff spider | animal | 20201 | 7-9 | 2 |
| risen squad leader | mob | 20389 | 36-38 | 2 |
| a gray wolf | animal | 20014 | 5-7 | 1 |
| a grizzly bear | animal | 20016 | 9-11 | 1 |
| a teir`dal assassin | mob | 20056 | 12-12 | 1 |
| decayed footman | mob | 20110 | 30-32 | 1 |
| skeleton private | mob | 20151 | 29-31 | 1 |

## Do not render

_ (20024, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| tainted swordsman | 29-31 | stationaryPlaceholder | g20209: 358982, 358983, 359187 | decaying swordsman 75 | 25 | 0.22 | 320 | - | emulator data only, low |
| fallen advisor | 30-32 | stationaryPlaceholder | g20250: 358976, 358977, 359118 and 1 more | risen corporal 15, decayed soldier 70 | 15 | 0.18 | 320 | - | emulator data only, low |
| risen corporal | 35-37 | stationaryPlaceholder | g20250: 358976, 358977, 359118 and 1 more | fallen advisor 15, decayed soldier 70 | 15 | 0.18 | 320 | - | emulator data only, low |
| Laarthik K`Shin | 45-45 | stationaryPlaceholder | g448151: 339079 | a ghoul 75 | 25 | 0.07 | 320 | - | emulator data only, low |
| a giant bat | 9-11 | roamingPlaceholder | g20090: 339174 | a grizzly bear 10, Bashil Shralok 10, Captain Shralok 10, Unked Shralok 10, Wrek Shralok 10 | 50 | 0.15 | 320 | 3 | emulator data only, low |
| a giant bat | 9-11 | roamingPlaceholder | g225871: 369641 | a cliff spider 10, Barg Shralok 10, Tulonk Shralok 10, Vehgar Shralok 10, Wrom Shralok 10 | 50 | 0.15 | 320 | 13 | emulator data only, low |
| a gray wolf | 5-7 | roamingPlaceholder | g20215: 339030 | a fire beetle 10, a cliff spider 10, Bevlok Shralok 15, Curkur Shralok 15, Grigga Shralok 15, Talok Shralok 15 and 1 more | 10 | 0.03 | 320 | 2 | emulator data only, low |
| a grizzly bear | 9-11 | roamingPlaceholder | g20090: 339174 | a giant bat 50, Bashil Shralok 10, Captain Shralok 10, Unked Shralok 10, Wrek Shralok 10 | 10 | 0.03 | 320 | 3 | emulator data only, low |
| Irin Lunis | 25-25 | fixed | g20053: 339012 |  | 100 | 0.3 | 320 | - | partly corroborated, low |
| Coercer Q`ioul | 58-58 | fixed (later era) | g20054: 339017 |  | 100 | 0 | 17200 ± 450 | - | emulator data only, low |
| Advisor C`zatl | 55-55 | fixed (later era) | g20055: 339016 |  | 100 | 0 | 28800 | - | emulator data only, low |
| Giz X`Tin | 50-50 | fixed (later era) | g20058: 339175 |  | 100 | 0 | 3600 | 7 | partly corroborated, low |
| Chief Gan`Shralok | 19-19 | fixed | g20059: 339023 |  | 100 | 0.3 | 320 | 1 | partly corroborated, low |
| Brigadier G`tav | 58-58 | fixed (later era) | g20061: 339022 |  | 100 | 0 | 17200 ± 450 | - | emulator data only, low |
| Ioltos V`ghera | 54-54 | fixed (later era) | g20062: 339020 |  | 100 | 0 | 17200 ± 450 | - | emulator data only, low |
| Tasi V`ghera | 56-56 | fixed (later era) | g20063: 339018 |  | 100 | 0 | 17200 ± 450 | - | emulator data only, low |
| War Priestess T`zan | 59-59 | fixed (later era) | g20064: 339014 |  | 100 | 0 | 17200 ± 450 | - | emulator data only, low |
| Adjutant D`kan | 53-53 | fixed (later era) | g20065: 339021 |  | 100 | 0 | 17200 ± 450 | - | emulator data only, low |
| Tallyn Starwatch | 30-30 | stationaryPlaceholder | g20067: 339160 | Grim Oakfist 10, Brollus Hoost 25 | 65 | 0.19 | 1500 | - | emulator data only, low |
| Thumper | 35-35 | fixed | g20073: 339181 |  | 100 | 0.3 | 320 | - | partly corroborated, low |
| Bashil Shralok | 14-16 | roamingPlaceholder | g20090: 339174 | a giant bat 50, a grizzly bear 10, Captain Shralok 10, Unked Shralok 10, Wrek Shralok 10 | 10 | 0.03 | 320 | 3 | emulator data only, low |
| Nura Starwatcher | 30-30 | stationaryPlaceholder | g20161: 339176 | Mildin Whistler 50 | 50 | 0.15 | 360 | - | emulator data only, low |
| Vopuk Shralok | 13-15 | roamingPlaceholder | g20182: 339173 | Rok Shralok 10, C`Habrel Shralok 10, Hagnis Shralok 15, Hargvex Shralok 15, Kornek Shralok 15, Recfek Shralok 10 and 1 more | 15 | 0.04 | 320 | 9 | emulator data only, low |
| a cliff spider | 7-9 | roamingPlaceholder | g20215: 339030 | a gray wolf 10, a fire beetle 10, Bevlok Shralok 15, Curkur Shralok 15, Grigga Shralok 15, Talok Shralok 15 and 1 more | 10 | 0.03 | 320 | 2 | emulator data only, low |
| a cliff spider | 7-9 | roamingPlaceholder | g225871: 369641 | a giant bat 50, Barg Shralok 10, Tulonk Shralok 10, Vehgar Shralok 10, Wrom Shralok 10 | 10 | 0.03 | 320 | 13 | emulator data only, low |
| Bevlok Shralok | 11-13 | roamingPlaceholder | g20215: 339030 | a gray wolf 10, a fire beetle 10, a cliff spider 10, Curkur Shralok 15, Grigga Shralok 15, Talok Shralok 15 and 1 more | 15 | 0.04 | 320 | 2 | emulator data only, low |
| Grim Oakfist | 30-30 | stationaryPlaceholder | g20067: 339160 | Tallyn Starwatch 65, Brollus Hoost 25 | 10 | 0.03 | 1500 | - | emulator data only, low |
| zombie guard | 35-36 | stationaryPlaceholder | g20434: 359161, 359162, 359164 and 1 more | Skeletal guard 50 | 50 | 0.6 | 320 | - | emulator data only, low |
| Brollus Hoost | 17-17 | stationaryPlaceholder | g20067: 339160 | Tallyn Starwatch 65, Grim Oakfist 10 | 25 | 0.07 | 1500 | - | emulator data only, low |
| Rok Shralok | 12-14 | roamingPlaceholder | g20182: 339173 | Vopuk Shralok 15, C`Habrel Shralok 10, Hagnis Shralok 15, Hargvex Shralok 15, Kornek Shralok 15, Recfek Shralok 10 and 1 more | 10 | 0.03 | 320 | 9 | emulator data only, low |
| C`Habrel Shralok | 16-18 | roamingPlaceholder | g20182: 339173 | Vopuk Shralok 15, Rok Shralok 10, Hagnis Shralok 15, Hargvex Shralok 15, Kornek Shralok 15, Recfek Shralok 10 and 1 more | 10 | 0.03 | 320 | 9 | emulator data only, low |
| Hagnis Shralok | 13-15 | roamingPlaceholder | g20182: 339173 | Vopuk Shralok 15, Rok Shralok 10, C`Habrel Shralok 10, Hargvex Shralok 15, Kornek Shralok 15, Recfek Shralok 10 and 1 more | 15 | 0.04 | 320 | 9 | emulator data only, low |
| Hargvex Shralok | 16-18 | roamingPlaceholder | g20182: 339173 | Vopuk Shralok 15, Rok Shralok 10, C`Habrel Shralok 10, Hagnis Shralok 15, Kornek Shralok 15, Recfek Shralok 10 and 1 more | 15 | 0.04 | 320 | 9 | emulator data only, low |
| Kornek Shralok | 11-13 | roamingPlaceholder | g20182: 339173 | Vopuk Shralok 15, Rok Shralok 10, C`Habrel Shralok 10, Hagnis Shralok 15, Hargvex Shralok 15, Recfek Shralok 10 and 1 more | 15 | 0.04 | 320 | 9 | emulator data only, low |
| Recfek Shralok | 12-14 | roamingPlaceholder | g20182: 339173 | Vopuk Shralok 15, Rok Shralok 10, C`Habrel Shralok 10, Hagnis Shralok 15, Hargvex Shralok 15, Kornek Shralok 15 and 1 more | 10 | 0.03 | 320 | 9 | emulator data only, low |
| Renkil Shralok | 11-13 | roamingPlaceholder | g20182: 339173 | Vopuk Shralok 15, Rok Shralok 10, C`Habrel Shralok 10, Hagnis Shralok 15, Hargvex Shralok 15, Kornek Shralok 15 and 1 more | 10 | 0.03 | 320 | 9 | emulator data only, low |
| Captain Shralok | 16-18 | roamingPlaceholder | g20090: 339174 | a giant bat 50, a grizzly bear 10, Bashil Shralok 10, Unked Shralok 10, Wrek Shralok 10 | 10 | 0.03 | 320 | 3 | emulator data only, low |
| Unked Shralok | 14-16 | roamingPlaceholder | g20090: 339174 | a giant bat 50, a grizzly bear 10, Bashil Shralok 10, Captain Shralok 10, Wrek Shralok 10 | 10 | 0.03 | 320 | 3 | emulator data only, low |
| Wrek Shralok | 11-13 | roamingPlaceholder | g20090: 339174 | a giant bat 50, a grizzly bear 10, Bashil Shralok 10, Captain Shralok 10, Unked Shralok 10 | 10 | 0.03 | 320 | 3 | emulator data only, low |
| Curkur Shralok | 14-16 | roamingPlaceholder | g20215: 339030 | a gray wolf 10, a fire beetle 10, a cliff spider 10, Bevlok Shralok 15, Grigga Shralok 15, Talok Shralok 15 and 1 more | 15 | 0.04 | 320 | 2 | emulator data only, low |
| Grigga Shralok | 13-15 | roamingPlaceholder | g20215: 339030 | a gray wolf 10, a fire beetle 10, a cliff spider 10, Bevlok Shralok 15, Curkur Shralok 15, Talok Shralok 15 and 1 more | 15 | 0.04 | 320 | 2 | emulator data only, low |
| Talok Shralok | 12-14 | roamingPlaceholder | g20215: 339030 | a gray wolf 10, a fire beetle 10, a cliff spider 10, Bevlok Shralok 15, Curkur Shralok 15, Grigga Shralok 15 and 1 more | 15 | 0.04 | 320 | 2 | emulator data only, low |
| Kladnog Shralok | 12-14 | roamingPlaceholder | g20215: 339030 | a gray wolf 10, a fire beetle 10, a cliff spider 10, Bevlok Shralok 15, Curkur Shralok 15, Grigga Shralok 15 and 1 more | 10 | 0.03 | 320 | 2 | emulator data only, low |
| Barg Shralok | 12-14 | roamingPlaceholder | g225871: 369641 | a giant bat 50, a cliff spider 10, Tulonk Shralok 10, Vehgar Shralok 10, Wrom Shralok 10 | 10 | 0.03 | 320 | 13 | emulator data only, low |
| Tulonk Shralok | 12-14 | roamingPlaceholder | g225871: 369641 | a giant bat 50, a cliff spider 10, Barg Shralok 10, Vehgar Shralok 10, Wrom Shralok 10 | 10 | 0.03 | 320 | 13 | emulator data only, low |
| Vehgar Shralok | 12-14 | roamingPlaceholder | g225871: 369641 | a giant bat 50, a cliff spider 10, Barg Shralok 10, Tulonk Shralok 10, Wrom Shralok 10 | 10 | 0.03 | 320 | 13 | emulator data only, low |
| Wrom Shralok | 12-14 | roamingPlaceholder | g225871: 369641 | a giant bat 50, a cliff spider 10, Barg Shralok 10, Tulonk Shralok 10, Vehgar Shralok 10 | 10 | 0.03 | 320 | 13 | emulator data only, low |
| Skeletal guard | 35-37 | stationaryPlaceholder | g20434: 359161, 359162, 359164 and 1 more | zombie guard 50 | 50 | 0.6 | 320 | - | emulator data only, low |
| Mildin Whistler | 30-30 | stationaryPlaceholder | g20161: 339176 | Nura Starwatcher 50 | 50 | 0.15 | 360 | - | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: kithicor/#Adjutant_D-kan.lua:12 | General V`ghera (20205) | 2297, 827, 275 | 0 |
| takp-quests: kithicor/#Advisor_C-zatl.lua:12 | General V`ghera (20205) | 2297, 827, 275 | 0 |
| takp-quests: kithicor/#Brigadier_G-tav.lua:12 | General V`ghera (20205) | 2297, 827, 275 | 0 |
| takp-quests: kithicor/#Coercer_Q-ioul.lua:12 | General V`ghera (20205) | 2297, 827, 275 | 0 |
| takp-quests: kithicor/#Ioltos_V-ghera.lua:12 | General V`ghera (20205) | 2297, 827, 275 | 0 |
| takp-quests: kithicor/#Tasi_V-ghera.lua:12 | General V`ghera (20205) | 2297, 827, 275 | 0 |
| takp-quests: kithicor/#War_Priestess_T-zan.lua:12 | General V`ghera (20205) | 2297, 827, 275 | 0 |
| takp-quests: kithicor/Giz_X-Tin.lua:7 | Teir`Dal Reaver (20190) | ?, ?, ? | 0 |
| takp-quests: kithicor/Grim_Oakfist.lua:75 | Eenot (20276) | ?, ?, ? | 0 |
| takp-quests: kithicor/Grim_Oakfist.lua:76 | Reggit (20277) | ?, ?, ? | 10 |
| takp-quests: kithicor/Grim_Oakfist.lua:77 | Kobb (20000) | ?, ?, ? | 11 |
| peq-quests: kithicor/##Jack_Lanturn.lua:46 | unresolved (20266) | -151, 976, 9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:47 | unresolved (20266) | -161, 976, 10 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:48 | unresolved (20266) | -131, 976, 8 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:49 | unresolved (20266) | -121, 976, 7 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:50 | unresolved (20267) | -151, 986, 9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:51 | unresolved (20267) | -161, 986, 9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:52 | unresolved (20267) | -131, 986, 7 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:53 | unresolved (20267) | -121, 986, 6 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:54 | fallen warrior (20257) | -141, 976, 9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:94 | unresolved (20269) | -243, 1500, -12 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:95 | unresolved (20269) | -233, 1500, -13 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:96 | unresolved (20269) | -263, 1500, -10 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:97 | unresolved (20269) | -273, 1500, -8 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:98 | unresolved (20268) | -243, 1510, -13 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:99 | unresolved (20268) | -233, 1510, -14 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:100 | unresolved (20268) | -263, 1510, -10 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:101 | unresolved (20268) | -273, 1510, -9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:102 | unresolved (20256) | -233, 1500, -13 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:106 | unresolved (20265) | -151, 976, 9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:107 | unresolved (20265) | -161, 976, 10 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:108 | unresolved (20265) | -131, 976, 8 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:109 | unresolved (20265) | -121, 976, 7 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:110 | unresolved (20264) | -151, 986, 9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:111 | unresolved (20264) | -161, 986, 9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:112 | unresolved (20264) | -131, 986, 7 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:113 | unresolved (20264) | -121, 986, 6 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:114 | unresolved (20255) | -141, 976, 9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:118 | unresolved (20272) | -151, 976, 9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:119 | unresolved (20272) | -161, 976, 10 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:120 | unresolved (20272) | -131, 976, 8 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:121 | unresolved (20272) | -121, 976, 7 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:122 | unresolved (20273) | -151, 986, 9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:123 | unresolved (20273) | -161, 986, 9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:124 | unresolved (20273) | -131, 986, 7 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:125 | unresolved (20273) | -121, 986, 6 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:126 | unresolved (20261) | -141, 976, 9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:130 | unresolved (20270) | -243, 1500, -12 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:131 | unresolved (20270) | -233, 1500, -13 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:132 | unresolved (20270) | -263, 1500, -10 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:133 | unresolved (20270) | -273, 1500, -8 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:134 | unresolved (20271) | -243, 1510, -13 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:135 | unresolved (20271) | -233, 1510, -14 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:136 | unresolved (20271) | -263, 1510, -10 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:137 | unresolved (20271) | -273, 1510, -9 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:138 | unresolved (20258) | -233, 1500, -13 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:142 | dread wolf (20274) | -243, 1500, -12 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:143 | dread wolf (20274) | -233, 1500, -13 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:144 | dread wolf (20274) | -263, 1500, -10 | 0 |
| peq-quests: kithicor/##Jack_Lanturn.lua:145 | dread wolf (20274) | -273, 1500, -8 | 0 |

37 more are in checks.json.

## Conditions and clock

Condition 1 KithicorNight; Condition 2 KithicorDay. Enable Day: hour 5, sets condition 2 to 1; Disable Day: hour 18, sets condition 2 to 0; Enable Night: hour 19, sets condition 1 to 1; Disable Night: hour 4, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 17 | random | picks any other waypoint | 183 | 339 | 32 | 106 |
| 14 | random | picks any other waypoint | 389 | 141 | 103 | 45 |
| 1 | circular | after the last waypoint it goes to the first | 3 | 95 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 6 | 281 | none | 1 |
| 15 | random | picks any other waypoint | 490 | 176 | 26, 31, 124, 133, 238, 335 | 145 |
| 16 | random | picks any other waypoint | 304 | 359 | 51 | 108 |
| 9 | circular | after the last waypoint it goes to the first | 2 | 129 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 5 | 209 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 10 | 644 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 6 | 713 | none | 1 |

## Problems found

duplicatePoint 13, floorMismatch 3. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
