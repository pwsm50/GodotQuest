# Paineel (`paineel`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Era: opened 2000-02-17 (high confidence). Patch note for the City of Paineel.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 156 | 127 |
| Path grids | 9 (565 waypoints) | 15 |
| Same place within 5 units | 105 | |
| Groups with several entries | 2 of 111 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 12 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 37, guard 33, merchant 33, questNpc 16, named 12, animal 12, trainer 11, banker 2.

Respawn seconds in TAKP: 1200 (107), 36 (46), 259200 (2), 360 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 155 of 156 TAKP points. The next best convention supports 4. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 92 have geometry overhead, and 97 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/paineel.html) (text 02/20/00, map 12/23/01). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Paineel) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 10:30, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Faratain | 75046 | 50 | 938, 421, -120 | - |
| Jenkin Fleetmore | 75062 | 50 | 1097, 439, -38 | - |
| Kervis Ackblor | 75063 | 50 | 1097, 428, -38 | - |
| Ishen Lelelan | 75064 | 50 | 1212, 523, -38 | - |
| Tenralus Brackmar | 75065 | 50 | 1225, 523, -38 | - |
| Erelin Verisue | 75066 | 50 | 1225, 549, -38 | - |
| Lillean Han Oni | 75067 | 50 | 1213, 549, -38 | - |
| Oren Calferdo | 75068 | 50 | 1123, 427, -38 | - |
| Zarnlel Apridor | 75069 | 50 | 1123, 440, -38 | - |
| Dannis Faleet | 75078 | 50 | 1092, 722, -37 | - |
| Rallia Hapera | 75079 | 50 | 941, 770, -79 | - |
| Geomar Hapera | 75080 | 50 | 953, 757, -79 | - |
| Yvonne Ani | 75081 | 50 | 944, 753, -50 | - |
| Linnleu Brackmar | 75082 | 50 | 734, 820, -22 | - |
| Keletha Nightweaver | 75083 | 50 | 734, 861, -22 | - |
| Nedorl Ipabrun | 75084 | 50 | 674, 807, -54 | - |
| Leovre Kieqmarn | 75085 | 50 | 665, 807, -54 | - |
| Devinious Natasu | 75086 | 50 | 675, 885, -54 | - |
| Kilevra Natasu | 75087 | 50 | 690, 868, -54 | - |
| Danus Kelmun | 75088 | 50 | 690, 856, -54 | - |
| Taralani Rahnta | 75095 | 50 | 934, 805, -80 | - |
| Tentus Brackmar | 75096 | 50 | 995, 810, -79 | - |
| Evus Doracmal | 75097 | 50 | 996, 817, -79 | - |
| Taria Clayspinner | 75098 | 50 | 994, 804, -79 | - |
| Nadara Reloclen | 75099 | 50 | 1035, 740, -79 | - |
| Marsa Folor | 75100 | 50 | 1035, 716, -79 | - |
| Winnla Crestus | 75101 | 50 | 944, 689, -66 | - |
| Pardas Nalue | 75102 | 50 | 944, 678, -66 | - |
| Gorng Alusnein | 75103 | 50 | 984, 636, -66 | - |
| Iva Tersala | 75104 | 50 | 970, 649, -66 | - |
| Dilche Orlezcha | 75105 | 50 | 900, 470, -120 | - |
| Brettas Norval | 75106 | 50 | 889, 470, -120 | - |
| Sheras Milaku | 75107 | 50 | 889, 441, -120 | - |
| Dovan Sires | 75108 | 50 | 900, 441, -120 | - |
| Henly Nictropus | 75113 | 25 | 987, 703, -80 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Shwara Volerno | 75015 | 61 | 762, 840, -80 | - |
| Sadorno Chomosh | 75016 | 61 | 1153, 537, -38 | - |
| Miadera Shadowfyre | 75070 | 61 | 1131, 536, -35 | - |
| Nivold Predd | 75071 | 61 | 1116, 519, -35 | - |
| Sern Adolia | 75072 | 61 | 1130, 522, -35 | - |
| Antus Shelbra | 75089 | 61 | 762, 829, -22 | - |
| Auhrik Siet`ka | 75090 | 61 | 762, 849, -22 | - |
| Coriante Verisue | 75091 | 61 | 797, 839, -23 | - |
| Shevra Kollintar | 75109 | 61 | 863, 470, -120 | - |
| Davorre Bloodthorn | 75110 | 61 | 863, 444, -120 | - |
| Mandaril Dark Knife | 75111 | 61 | 849, 456, -117 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Kellolonren | 75008 | 15 | 885, 600, -122 | - |
| Guard Lelton | 75009 | 18 | 864, 598, -122 | - |
| Guard Captain Latorl | 75024 | 40 | 1050, 770, -38 | 12 |
| Guard Polzdurn | 75032 | 23-27 | 996, 764, -80 | 14 |
| Guard Hetorzuz | 75034 | 23-27 | 880, 808, -80 | - |
| Guard Abbilash | 75037 | 18 | 842, 506, -122 | - |
| Guard Rireboln | 75038 | 15 | 908, 506, -122 | - |
| Guard Lecknar | 75040 | 15 | 613, 497, -94 | - |
| Guard Korlack | 75041 | 15 | 643, 497, -94 | - |
| Guard Menbuknar | 75047 | 10 | 946, -92, 4 | - |
| Guard Heridion | 75048 | 10 | 891, -133, 4 | - |
| Guard Lesunra | 75053 | 14-16 | 1257, 754, -38 | - |
| Royal Guard Sheltuin | 75073 | 50 | 1308, 685, -38 | - |
| Royal Guard Lilkus | 75074 | 50 | 1308, 686, -22 | - |
| Guard Pomnares | 75128 | 14-16 | 1282, 611, -38 | - |
| Guard Lehlufa | 75129 | 16 | 1256, 618, -38 | - |
| Guard Potren | 75135 | 33-35 | 1228, 683, -38 | - |
| Guard Ackin | 75138 | 34-36 | 1168, 632, -38 | - |
| Guard Notzxatl | 75140 | 23-27 | 1075, 855, -38 | - |
| Guard Abrebla | 75142 | 33-36 | 1038, 601, -38 | - |
| Guard Lidozarnn | 75143 | 24-26 | 879, 828, -80 | - |
| Guard Yerlash | 75145 | 23-27 | 910, 721, -80 | - |
| Guard Pendleir | 75146 | 23-26 | 875, 478, -120 | - |
| Guard Buldoral | 75147 | 24-25 | 727, 838, -72 | 13 |
| Guard Nextloxtl | 75150 | 24-27 | 1060, 758, -38 | - |
| Guard Exclorpt | 75151 | 23-24 | 1038, 757, -38 | - |
| Guard Ezrothe | 75152 | 23-26 | 1135, 796, -38 | - |
| Guard Lomanres | 75153 | 14-16 | 1124, 685, -38 | - |
| Guard Perelin | 75154 | 14-16 | 1283, 757, -38 | - |
| Guard Ishvlor | 75155 | 34-37 | 1168, 738, -38 | - |
| Guard Sheltuin | 75156 | 33-37 | 1140, 738, -38 | - |
| Guard Mertanor | 75157 | 34-36 | 1140, 632, -38 | - |
| Guard Tynaryn | 75158 | 24-27 | 664, 542, -94 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Noclin Saah | 75000 | 15 | 983, -100, 4 | - |
| Duriek Bloodpool | 75003 | 55 | 906, -98, 20 | - |
| Gerot Kastane | 75004 | 50 | 799, 671, -122 | - |
| Azzar Habbib | 75011 | 25 | 872, -128, 19 | - |
| Dzan Amo | 75018 | 35 | 1160, 476, -38 | - |
| Atdehim Sqonci | 75019 | 45 | 1177, 488, -38 | - |
| Elia Athrex | 75020 | 5 | 1096, 817, -38 | - |
| Ernax the Scholar | 75029 | 35 | 1136, 899, -38 | - |
| Tormented Soul | 75030 | 50 | 734, 824, -54 | - |
| Keeshla Levlora | 75044 | 14 | 835, 721, -122 | - |
| Velana Kelmuza | 75045 | 12 | 819, 721, -122 | - |
| Librarian Kesler | 75076 | 50 | 1146, 866, -16 | - |
| Talloth Vara | 75077 | 50 | 1167, 848, -38 | - |
| Tatalros the Cruel | 75114 | 61 | 957, 625, -66 | - |
| Soulbinder Tomas | 75115 | 1 | 665, 563, -94 | - |
| Sejako Mujan | 75117 | 40 | 958, 924, -66 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a decaying skeleton | mob | 75001 | 1-1 | 46 |
| a pack rat | animal | 75002 | 1-1 | 34 |
| a moss snake | animal | 75007 | 1-1 | 34 |
| a fire beetle | animal | 75010 | 2-2 | 34 |
| an undead rat | animal | 75193 | 2-4 | 34 |
| a black bat | animal | 75005, 75014 | 1-3 | 12 |
| Noclins Pet | pet | 75006 | 1-1 | 12 |
| Noclin`s Pet | pet | 75159 | 3-5 | 12 |
| a spirit chanter | mob | 75021 | 45-45 | 2 |
| library assistant | mob | 75017 | 24-24 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Duriek Bloodpool | 55-55 | fixed (later era) | g223441: 368297 |  | 100 | 0 | 259200 | - | emulator data only, low |
| Gerot Kastane | 50-50 | fixed (later era) | g223442: 368298 |  | 100 | 0 | 259200 | - | emulator data only, low |
| Medoris Flalzm | 35-35 | fixed | g75022: 343784 |  | 100 | 0.69 | 1200 | 10 | emulator data only, low |
| Ninna Flalzm | 35-35 | fixed | g75023: 343785 |  | 100 | 0.69 | 1200 | 11 | emulator data only, low |
| Loleluz | 50-50 | fixed | g75035: 343797 |  | 100 | 0.69 | 1200 | - | emulator data only, low |
| Archenm | 50-50 | fixed | g75036: 343798 |  | 100 | 0.69 | 1200 | - | emulator data only, low |
| Derena Leflor | 11-11 | fixed | g75039: 343804 |  | 100 | 0.69 | 1200 | 15 | emulator data only, low |
| Telan Buvare | 13-13 | fixed | g75042: 343807 |  | 100 | 0.69 | 1200 | - | emulator data only, low |
| Verolk Kishneal | 11-11 | fixed | g75043: 343808 |  | 100 | 0.69 | 1200 | - | emulator data only, low |
| Overlord Virate Manaar | 55-55 | fixed | g75075: 343879 |  | 100 | 0.69 | 1200 | - | emulator data only, low |
| Lolenton | 50-50 | fixed | g75092: 343896 |  | 100 | 0.69 | 1200 | - | emulator data only, low |
| Gernatis | 50-50 | fixed | g75093: 343897 |  | 100 | 0.69 | 1200 | - | emulator data only, low |
| Kelkarn | 50-50 | fixed | g75094: 343898 |  | 100 | 0.69 | 1200 | - | emulator data only, low |
| Alaria Mujan | 40-40 | fixed (later era) | g75118: 343920 |  | 100 | 0 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: paineel/Miadera_Shadowfyre.lua:27 | avatar of terror (75195) | 421, 1182, -37 | 0 |
| takp-quests: paineel/Nivold_Predd.lua:41 | avatar of dread (75194) | 474, 1230, -37 | 0 |
| peq-quests: paineel/Nivold_Predd.lua:26 | unresolved (75164) | 474, 1230, -37 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 18 | random | picks any other waypoint | 256 | 100 | 14, 30, 31 | 34 |
| 9 | circular | after the last waypoint it goes to the first | 4 | 23 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 16 | 97 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 12 | 89 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 68 | 120 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 57 | 100 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 22 | 66 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 53 | 76 | none | 1 |
| 17 | random | picks any other waypoint | 77 | 413 | none | 12 |

## Problems found

weightSum 1, floorMismatch 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
