# East Commonlands (`ecommons`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 202 | 213 |
| Path grids | 147 (1898 waypoints) | 120 |
| Same place within 5 units | 50 | |
| Groups with several entries | 19 of 74 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 16 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 89, mob 71, merchant 24, guard 9, named 5, trainer 2, questNpc 1, invisibleTrigger 1.

Respawn seconds in TAKP: 350 (148), 640 (53), 640 ± 30 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 202 of 202 TAKP points. The next best convention supports 82. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 35 have geometry overhead, and 202 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/ecommons) (original date not shown, page edited by its current maintainer Aug 15th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Brown Bears, Lionesses, Zombies. Listed notable NPCs with no match: Altunic Jarten, Squire Narl, wandering merchants.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/East_Commonlands) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 350 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Bubar | 22033 | 45 | -1514, -115, 4 | - |
| Altunic Jartin | 22069 | 20 | -114, 4734, -51 | 116 |
| Parthar | 22072 | 30 | -118, 240, -49 | - |
| Rushka Deklamoor | 22073 | 60 | -1668, -3, 4 | - |
| Pardor the Blessed | 22074 | 30 | -120, -779, -49 | - |
| Ponila Quickfingers | 22075 | 30 | 192, -854, -51 | - |
| Innkeep Harold | 22076 | 30 | -186, 117, -50 | - |
| Merra Clayfinger | 22077 | 45 | -134, 21, -51 | - |
| Innkeep Dolman | 22079 | 30 | 1028, 3682, -50 | - |
| Romya | 22080 | 35 | 347, 4055, -49 | - |
| A Shady Swashbuckler | 22089 | 45 | -1676, -140, 4 | - |
| Joryd Longarms | 22091 | 45 | 985, 3765, -49 | - |
| Katha Firespinner | 22092 | 30 | 234, 4731, -49 | - |
| Lyth Spellstar | 22093 | 30 | 269, 4915, -49 | - |
| Loric Weaver | 22094 | 45 | -317, 3073, -51 | - |
| Innkeep Leo | 22095 | 45 | -318, 2977, -51 | - |
| Innkeep Juna | 22096 | 30 | -325, 3023, -49 | - |
| Jelda Needlefinger | 22097 | 45 | -181, 162, -50 | - |
| Innkeep Elora | 22098 | 45 | -183, 71, -50 | - |
| Germe Threadspinner | 22099 | 45 | 1021, 3635, -50 | - |
| Innkeep Fenia | 22100 | 45 | 1021, 3731, -50 | - |
| Dena Loommistress | 22101 | 45 | 317, 4797, -49 | - |
| Innkeep Calen | 22102 | 45 | 315, 4890, -49 | - |
| Innkeep Blaise | 22103 | 30 | 332, 4842, -49 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Rinna Lightshadow | 22090 | 61 | -188, -842, -49 | - |
| Initiate Firansad | 22161 | 13 | 572, 904, -49 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Tolus | 22035 | 25 | -289, 3016, -51 | - |
| Guard Reskin | 22066 | 25 | -143, 159, -51 | - |
| Sergeant Slate | 22067 | 41 | -267, 3025, -51 | 115 |
| Guard Eridals | 22146 | 13 | -165, -771, -51 | - |
| Guard Deisnak | 22159 | 12 | 575, 1024, -51 | - |
| Guard Walorinags | 22160 | 11 | -111, -737, -51 | - |
| Guard Fefslan | 22166 | 13 | -93, -812, -51 | - |
| Guard Gnoosals | 22177 | 11 | -74, -771, -51 | - |
| Guard Teridsan | 22178 | 12 | 562, 969, -49 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Jimble Woodentoe | 22014 | 12 | 9, 5041, -73 | 25 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| orc pawn | mob | 22005 | 1-1 | 15 |
| a decaying skeleton | mob | 22003 | 1-1 | 14 |
| a giant scarab | mob | 22010 | 7-9 | 14 |
| a black wolf | animal | 22002 | 1-1 | 12 |
| an asp | animal | 22009 | 7-11 | 12 |
| a giant rattlesnake | animal | 22042 | 7-11 | 12 |
| an air elemental | mob | 22056 | 7-11 | 12 |
| a fire beetle | animal | 22000 | 2-2 | 11 |
| orc centurion | mob | 22053 | 8-10 | 11 |
| a leaf scarab | mob | 22004 | 3-5 | 10 |
| a moss snake | animal | 22015 | 1-1 | 10 |
| a large leaf scarab | mob | 22019 | 6-8 | 10 |
| a giant leaf scarab | mob | 22207 | 9-11 | 10 |
| orc oracle | mob | 22052 | 8-10 | 9 |
| orc apprentice | mob | 22149 | 1-3 | 9 |
| a bixie | mob | 22208 | 1-1 | 9 |
| a lion | animal | 22012 | 8-10 | 8 |
| a woodland lion | animal | 22202 | 8-10 | 8 |
| a willowisp | mob | 22037 | 9-11 | 7 |
| a puma | animal | 22044 | 5-7 | 7 |
| a spiderling | animal | 22023 | 1-3 | 6 |
| a large spider | animal | 22029 | 2-4 | 6 |
| a young plains cat | mob | 22011 | 3-5 | 5 |
| a giant fire beetle | animal | 22007 | 9-11 | 4 |
| a giant spider | animal | 22064 | 7-9 | 4 |
| a black bear | animal | 22001 | 3-5 | 3 |
| a lioness | animal | 22013 | 6-8 | 3 |
| a rattlesnake | animal | 22016 | 5-7 | 3 |
| a large rattlesnake | animal | 22048 | 5-7 | 3 |
| a darkweed snake | animal | 22054 | 8-10 | 3 |
| a woodland lioness | animal | 22083 | 6-8 | 3 |
| a parched zombie | mob | 22018, 22197 | 6-8 | 2 |
| a shadow wolf | animal | 22034 | 3-5 | 2 |
| a young kodiak | mob | 22125 | 9-11 | 2 |
| a zombie | mob | 22017, 22175 | 6-10 | 1 |
| a large fire beetle | animal | 22021 | 6-8 | 1 |
| a young puma | animal | 22039 | 3-5 | 1 |
| a sand scarab hatchling | mob | 22045 | 4-6 | 1 |
| a lesser mummy | mob | 22135 | 10-12 | 1 |
| a skeleton | mob | 22140 | 4-6 | 1 |
| orc weaponsmith | mob | 22155 | 10-10 | 1 |
| orc legionnaire | mob | 22172 | 11-15 | 1 |
| a ghoul | mob | 22184 | 13-17 | 1 |
| a griffin | mob | 22187 | 33-37 | 1 |

## Do not render

the ground (22198, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Vali Greenwhisper | 30-30 | stationaryPlaceholder | g22152: 330312 | Voli Greenwhisper 25, Vuli Greenwhisper 25, Veli Greenwhisper 25 | 25 | 0.13 | 640 | - | emulator data only, low |
| a giant fire beetle | 9-11 | roamingPlaceholder (later era) | g22007: 330141, 330250, 330256 and 1 more | a giant scarab 100 | 50 | 1.08 | 350 | 45, 46, 47, 48 | emulator data only, low |
| Mith Wintersong | 30-30 | stationaryPlaceholder | g22169: 330311 | Mytha Wintersong 25, Metha Wintersong 25, Math Wintersong 25 | 25 | 0.13 | 640 | - | emulator data only, low |
| a lioness | 6-8 | roamingPlaceholder | g22083: 330224, 330244, 330324 | a woodland lioness 100 | 100 | 1.61 | 350 | 114, 118, 119 | emulator data only, low |
| a rattlesnake | 5-7 | roamingPlaceholder | g22048: 330146, 330148, 330267 | a large rattlesnake 100 | 100 | 1.61 | 350 | 75, 76, 77 | emulator data only, low |
| a zombie | 6-10 | stationaryPlaceholder | g22175: 330268 | a lesser mummy 50 | 50 | 0.27 | 350 | - | emulator data only, low |
| a young puma | 3-5 | roamingPlaceholder (later era) | g22039: 330278 | a puma 100 | 50 | 0.27 | 350 | 127 | emulator data only, low |
| a large rattlesnake | 5-7 | roamingPlaceholder (later era) | g22048: 330146, 330148, 330267 | a rattlesnake 100 | 50 | 0.81 | 350 | 75, 76, 77 | emulator data only, low |
| a woodland lioness | 6-8 | roamingPlaceholder (later era) | g22083: 330224, 330244, 330324 | a lioness 100 | 50 | 0.81 | 350 | 114, 118, 119 | emulator data only, low |
| a lesser mummy | 10-12 | stationaryPlaceholder | g22175: 330268 | a zombie 25, a zombie 25 | 50 | 0.27 | 350 | - | emulator data only, low |
| a skeleton | 4-6 | stationaryPlaceholder | g22140: 330269 | a ghoul 50 | 50 | 0.27 | 350 | - | emulator data only, low |
| Voli Greenwhisper | 30-30 | stationaryPlaceholder | g22152: 330312 | Vali Greenwhisper 25, Vuli Greenwhisper 25, Veli Greenwhisper 25 | 25 | 0.13 | 640 | - | emulator data only, low |
| orc weaponsmith | 10-10 | stationaryPlaceholder | g22172: 330179 | orc legionnaire 72, Lord Shin Ree 2 | 26 | 0.14 | 350 | - | emulator data only, low |
| High Chief Diedridans | 12-12 | fixed (later era) | g22167: 330144 |  | 100 | 0 | 350 | - | emulator data only, low |
| Mytha Wintersong | 30-30 | stationaryPlaceholder | g22169: 330311 | Mith Wintersong 25, Metha Wintersong 25, Math Wintersong 25 | 25 | 0.13 | 640 | - | emulator data only, low |
| High Chief Fosloas | 13-13 | fixed (later era) | g22173: 330204 |  | 100 | 0 | 350 | - | emulator data only, low |
| a ghoul | 13-17 | stationaryPlaceholder | g22140: 330269 | a skeleton 50 | 50 | 0.27 | 350 | - | emulator data only, low |
| High Chief Kellerus | 12-12 | fixed (later era) | g22185: 330260 |  | 100 | 0 | 350 | - | emulator data only, low |
| a griffin | 33-37 | roamingPlaceholder | g222398: 368046 | a large spider 25, a bixie 60 | 15 | 0.08 | 350 | - | emulator data only, low |
| Vuli Greenwhisper | 30-30 | stationaryPlaceholder | g22152: 330312 | Vali Greenwhisper 25, Voli Greenwhisper 25, Veli Greenwhisper 25 | 25 | 0.13 | 640 | - | emulator data only, low |
| Metha Wintersong | 30-30 | stationaryPlaceholder | g22169: 330311 | Mith Wintersong 25, Mytha Wintersong 25, Math Wintersong 25 | 25 | 0.13 | 640 | - | emulator data only, low |
| Veli Greenwhisper | 30-30 | stationaryPlaceholder | g22152: 330312 | Vali Greenwhisper 25, Voli Greenwhisper 25, Vuli Greenwhisper 25 | 25 | 0.13 | 640 | - | emulator data only, low |
| Math Wintersong | 30-30 | stationaryPlaceholder | g22169: 330311 | Mith Wintersong 25, Mytha Wintersong 25, Metha Wintersong 25 | 25 | 0.13 | 640 | - | emulator data only, low |
| Lord Shin Ree | 17-21 | stationaryPlaceholder | g22172: 330179 | orc weaponsmith 26, orc legionnaire 72 | 2 | 0.01 | 350 | - | emulator data only, low |
| Lord Shin Ree | 17-21 | stationaryPlaceholder | g448059: 330263 | orc oracle 15, orc centurion 67, orc apprentice 15 | 3 | 0.02 | 350 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: ecommons/Altunic_Jartin.lua:16 | Squire Narl (22196) | 4707.63, -105.49, -51.47 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 45 | random | picks any other waypoint | 14 | 799 | none | 1 |
| 96 | random | picks any other waypoint | 14 | 1035 | 3 | 1 |
| 100 | random | picks any other waypoint | 6 | 820 | none | 1 |
| 55 | random | picks any other waypoint | 23 | 681 | none | 1 |
| 75 | random | picks any other waypoint | 21 | 1094 | none | 1 |
| 76 | random | picks any other waypoint | 9 | 1540 | none | 1 |
| 101 | unknown | unknown | 2 | 5035 | none | 1 |
| 56 | random | picks any other waypoint | 11 | 938 | none | 1 |
| 107 | random | picks any other waypoint | 8 | 680 | none | 1 |
| 57 | random | picks any other waypoint | 8 | 1994 | none | 1 |
| 58 | random | picks any other waypoint | 13 | 1142 | none | 2 |
| 83 | random | picks any other waypoint | 16 | 543 | none | 1 |
| 4 | random | picks any other waypoint | 9 | 612 | none | 1 |
| 122 | random | picks any other waypoint | 16 | 686 | none | 1 |
| 130 | random | picks any other waypoint | 24 | 946 | none | 1 |
| 145 | random | picks any other waypoint | 15 | 566 | none | 1 |
| 5 | random | picks any other waypoint | 9 | 638 | none | 1 |
| 108 | random | picks any other waypoint | 11 | 1082 | none | 1 |
| 123 | random | picks any other waypoint | 13 | 804 | none | 1 |
| 131 | random | picks any other waypoint | 30 | 1147 | none | 1 |
| 19 | random | picks any other waypoint | 10 | 1199 | none | 1 |
| 20 | random | picks any other waypoint | 8 | 1040 | none | 1 |
| 84 | random | picks any other waypoint | 6 | 671 | none | 1 |
| 34 | random | picks any other waypoint | 11 | 770 | none | 1 |
| 35 | random | picks any other waypoint | 13 | 1018 | none | 1 |
| 132 | random | picks any other waypoint | 11 | 607 | none | 1 |
| 146 | random | picks any other waypoint | 7 | 784 | none | 1 |
| 147 | random | picks any other waypoint | 10 | 733 | none | 1 |
| 21 | random | picks any other waypoint | 8 | 888 | none | 1 |
| 22 | random | picks any other waypoint | 10 | 863 | none | 1 |
| 6 | random | picks any other waypoint | 12 | 797 | none | 1 |
| 23 | random | picks any other waypoint | 7 | 1236 | none | 1 |
| 36 | random | picks any other waypoint | 9 | 641 | none | 1 |
| 78 | random | picks any other waypoint | 12 | 799 | none | 2 |
| 25 | oneWayRepop | despawns at the end and starts its respawn timer | 25 | 1207 | none | 1 |
| 24 | random | picks any other waypoint | 9 | 1337 | none | 1 |
| 133 | random | picks any other waypoint | 30 | 1065 | 18 | 1 |
| 97 | random | picks any other waypoint | 5 | 927 | none | 1 |
| 26 | random | picks any other waypoint | 13 | 786 | none | 1 |
| 27 | random | picks any other waypoint | 10 | 1198 | none | 1 |
| 79 | random | picks any other waypoint | 12 | 702 | none | 2 |
| 148 | random | picks any other waypoint | 7 | 726 | none | 1 |
| 7 | random | picks any other waypoint | 7 | 1524 | none | 1 |
| 149 | random | picks any other waypoint | 8 | 976 | none | 1 |
| 8 | random | picks any other waypoint | 14 | 743 | none | 1 |
| 134 | random | picks any other waypoint | 5 | 2536 | none | 1 |
| 37 | random | picks any other waypoint | 5 | 627 | none | 1 |
| 38 | random | picks any other waypoint | 17 | 701 | none | 1 |
| 16 | random | picks any other waypoint | 18 | 982 | none | 1 |
| 124 | random | picks any other waypoint | 12 | 1031 | none | 1 |
| 85 | random | picks any other waypoint | 24 | 869 | none | 1 |
| 39 | random | picks any other waypoint | 11 | 789 | none | 1 |
| 120 | random | picks any other waypoint | 11 | 758 | none | 1 |
| 28 | random | picks any other waypoint | 28 | 905 | none | 1 |
| 9 | random | picks any other waypoint | 15 | 416 | none | 1 |
| 70 | random | picks any other waypoint | 5 | 1056 | none | 1 |
| 86 | random | picks any other waypoint | 12 | 2189 | none | 1 |
| 71 | random | picks any other waypoint | 7 | 1274 | none | 1 |
| 109 | random | picks any other waypoint | 7 | 1327 | none | 1 |
| 66 | random | picks any other waypoint | 12 | 709 | none | 1 |
| 17 | random | picks any other waypoint | 15 | 934 | none | 1 |
| 1 | random | picks any other waypoint | 14 | 399 | none | 1 |
| 135 | random | picks any other waypoint | 16 | 888 | none | 1 |
| 10 | random | picks any other waypoint | 7 | 560 | none | 1 |
| 29 | random | picks any other waypoint | 9 | 604 | none | 1 |
| 11 | random | picks any other waypoint | 11 | 870 | none | 1 |
| 12 | random | picks any other waypoint | 6 | 1025 | none | 1 |
| 87 | random | picks any other waypoint | 6 | 663 | none | 1 |
| 98 | random | picks any other waypoint | 8 | 972 | none | 1 |
| 136 | random | picks any other waypoint | 8 | 814 | none | 1 |
| 81 | random | picks any other waypoint | 5 | 1561 | none | 1 |
| 40 | random | picks any other waypoint | 24 | 1231 | none | 1 |
| 41 | random | picks any other waypoint | 8 | 1729 | none | 1 |
| 125 | random | picks any other waypoint | 22 | 833 | none | 1 |
| 18 | random | picks any other waypoint | 14 | 532 | none | 1 |
| 126 | random | picks any other waypoint | 17 | 1238 | none | 1 |
| 67 | random | picks any other waypoint | 10 | 974 | none | 1 |
| 13 | random | picks any other waypoint | 8 | 720 | none | 1 |
| 114 | random | picks any other waypoint | 12 | 697 | none | 1 |
| 88 | random | picks any other waypoint | 14 | 800 | none | 1 |
| 72 | random | picks any other waypoint | 16 | 699 | none | 1 |
| 14 | random | picks any other waypoint | 25 | 699 | none | 1 |
| 73 | random | picks any other waypoint | 14 | 798 | none | 1 |
| 102 | random | picks any other waypoint | 17 | 431 | none | 1 |
| 89 | random | picks any other waypoint | 13 | 559 | none | 1 |
| 150 | random | picks any other waypoint | 18 | 822 | none | 1 |
| 30 | random | picks any other waypoint | 23 | 934 | none | 1 |
| 31 | random | picks any other waypoint | 19 | 1380 | none | 1 |
| 137 | random | picks any other waypoint | 12 | 709 | none | 1 |
| 32 | random | picks any other waypoint | 24 | 737 | none | 1 |
| 15 | random | picks any other waypoint | 7 | 644 | none | 1 |
| 49 | random | picks any other waypoint | 12 | 1044 | none | 1 |
| 42 | random | picks any other waypoint | 21 | 919 | none | 1 |
| 50 | random | picks any other waypoint | 11 | 658 | none | 1 |
| 90 | random | picks any other waypoint | 10 | 717 | none | 1 |
| 91 | random | picks any other waypoint | 7 | 739 | none | 1 |
| 118 | random | picks any other waypoint | 7 | 907 | none | 1 |
| 51 | random | picks any other waypoint | 11 | 698 | none | 1 |
| 52 | random | picks any other waypoint | 20 | 820 | none | 1 |
| 33 | random | picks any other waypoint | 24 | 753 | none | 1 |
| 43 | random | picks any other waypoint | 15 | 1058 | none | 1 |
| 93 | random | picks any other waypoint | 19 | 901 | 18 | 1 |
| 46 | random | picks any other waypoint | 12 | 650 | none | 1 |
| 59 | random | picks any other waypoint | 9 | 1362 | none | 1 |
| 92 | random | picks any other waypoint | 10 | 806 | none | 1 |
| 60 | random | picks any other waypoint | 17 | 862 | none | 1 |
| 44 | random | picks any other waypoint | 7 | 1961 | none | 1 |
| 110 | random | picks any other waypoint | 13 | 648 | none | 1 |
| 47 | random | picks any other waypoint | 9 | 841 | none | 1 |
| 74 | random | picks any other waypoint | 7 | 2712 | none | 1 |
| 61 | random | picks any other waypoint | 11 | 1622 | none | 1 |
| 121 | random | picks any other waypoint | 11 | 1238 | none | 1 |
| 103 | random | picks any other waypoint | 20 | 832 | none | 1 |
| 104 | random | picks any other waypoint | 4 | 1639 | none | 1 |
| 62 | random | picks any other waypoint | 24 | 774 | none | 1 |
| 53 | random | picks any other waypoint | 14 | 800 | none | 1 |
| 105 | random | picks any other waypoint | 7 | 896 | none | 1 |
| 77 | random | picks any other waypoint | 14 | 840 | none | 1 |
| 63 | random | picks any other waypoint | 9 | 2285 | 5 | 1 |
| 64 | random | picks any other waypoint | 2 | 4763 | none | 1 |
| 111 | random | picks any other waypoint | 13 | 667 | none | 1 |
| 68 | random | picks any other waypoint | 16 | 723 | none | 1 |
| 106 | random | picks any other waypoint | 13 | 777 | none | 1 |
| 127 | random | picks any other waypoint | 30 | 829 | none | 1 |
| 138 | random | picks any other waypoint | 20 | 757 | none | 1 |
| 54 | random | picks any other waypoint | 14 | 913 | none | 1 |
| 2 | random | picks any other waypoint | 20 | 872 | none | 1 |
| 112 | unknown | unknown | 11 | 928 | none | 1 |
| 69 | random | picks any other waypoint | 9 | 760 | none | 1 |
| 117 | random | picks any other waypoint | 15 | 739 | none | 1 |
| 3 | random | picks any other waypoint | 5 | 844 | none | 1 |
| 139 | random | picks any other waypoint | 32 | 738 | none | 1 |
| 99 | random | picks any other waypoint | 4 | 2025 | none | 1 |
| 140 | random | picks any other waypoint | 20 | 673 | none | 1 |
| 65 | random | picks any other waypoint | 11 | 563 | none | 1 |
| 128 | circular | after the last waypoint it goes to the first | 4 | 643 | none | 1 |
| 48 | random | picks any other waypoint | 7 | 954 | none | 1 |
| 115 | circular | after the last waypoint it goes to the first | 8 | 3829 | none | 1 |
| 141 | random | picks any other waypoint | 24 | 774 | none | 1 |
| 142 | random | picks any other waypoint | 17 | 994 | none | 1 |
| 113 | random | picks any other waypoint | 13 | 903 | none | 1 |
| 119 | random | picks any other waypoint | 7 | 1428 | none | 1 |
| 95 | random | picks any other waypoint | 21 | 766 | none | 1 |
| 143 | random | picks any other waypoint | 19 | 1132 | none | 1 |
| 144 | random | picks any other waypoint | 16 | 1668 | none | 1 |
| 94 | random | picks any other waypoint | 11 | 851 | none | 1 |
| 116 | circular | after the last waypoint it goes to the first | 4 | 3808 | none | 1 |

## Problems found

weightSum 8, missingGrid 2. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
