# Neriak Third Gate (`neriakc`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 90 | 86 |
| Path grids | 16 (251 waypoints) | 16 |
| Same place within 5 units | 78 | |
| Groups with several entries | 0 of 84 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 10 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 36, named 22, trainer 17, mob 6, guard 5, questNpc 2, invisibleTrigger 2.

Respawn seconds in TAKP: 1200 (72), 640 ± 32 (14), 235 (1), 320 (1), 600 (1), 259200 ± 43200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 90 of 90 TAKP points. The next best convention supports 10. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 90 have geometry overhead, and 90 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/neriak) (original date not shown, page edited by its current maintainer Aug 18th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Neriak_Third_Gate) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 24:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Hutyn L`Lozz | 42001 | 40 | 747, -1293, -81 | - |
| Petra D`Dbth | 42005 | 40 | 1363, -1715, -97 | - |
| Ash C`Luzz | 42008 | 40 | 916, -1350, -53 | - |
| Drisi J`Axx | 42009 | 40 | 915, -1277, -53 | - |
| Misar D`Dbth | 42010 | 40 | 913, -1351, -67 | - |
| Mizr N`Mar | 42011 | 40 | 913, -1313, -67 | - |
| Jusar V`Lask | 42012 | 40 | 913, -1277, -67 | - |
| Medron Y`Lask | 42014 | 40 | 769, -1309, -81 | - |
| Jys D`Bious | 42022 | 40 | 1320, -1263, -81 | - |
| Camor V`Retta | 42023 | 40 | 1334, -1276, -81 | - |
| Gasia N`Mare | 42024 | 40 | 1279, -1273, -53 | - |
| Rizyra F`Lok | 42025 | 40 | 1336, -1213, -81 | - |
| Olak N`Mar | 42026 | 40 | 1335, -1227, -81 | - |
| Vissa D`Dbth | 42028 | 40 | 1320, -1239, -81 | - |
| Myris N`Tan | 42029 | 40 | 400, -853, -53 | - |
| Lyniv S`Kor | 42030 | 40 | 409, -860, -53 | - |
| Friz Punox | 42031 | 40 | 412, -790, -53 | - |
| Svlia C`Luzz | 42032 | 40 | 400, -785, -53 | - |
| Issia H`Rugla | 42033 | 40 | 404, -765, -53 | - |
| Trik N`Tan | 42034 | 40 | 413, -760, -53 | - |
| Sol Punox | 42035 | 40 | 400, -836, -53 | - |
| Cecile K`Jartan | 42053 | 20 | 910, -1412, -81 | - |
| Yally G`Noir | 42054 | 40 | 763, -1511, -81 | - |
| Telnor D`Unnar | 42055 | 40 | 807, -1418, -81 | - |
| Grazis L`Crit | 42056 | 40 | 703, -1471, -67 | - |
| Katara L`Crit | 42057 | 40 | 701, -1473, -81 | - |
| Cazum N`Tan | 42059 | 28 | 1335, -1268, -81 | - |
| Xantis Ixtax | 42060 | 25 | 1335, -1235, -81 | - |
| Jerris W`Selo | 42071 | 25 | 630, -1401, -95 | - |
| Kanthu M`Rekkor | 42075 | 28 | 621, -1350, -95 | - |
| Tzanso S`Tai | 42079 | 24 | 408, -835, -53 | - |
| Draan N`Ryt | 42086 | 50 | 694, -1779, -88 | - |
| Krystiana N`Ryt | 42087 | 45 | 857, -1499, -81 | - |
| Dvis Zexus | 42089 | 40 | 453, -815, -52 | - |
| Belyea K`Jartan | 42101 | 30 | 864, -1423, -109 | - |
| Misal S`Kor | 42108 | 40 | 1335, -1239, -81 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Tani N`Mar | 42000 | 45 | 666, -1311, -102 | - |
| Noxhil V`Sek | 42041 | 61 | 1303, -1254, -39 | - |
| Loveal S`Nez | 42042 | 61 | 1255, -1269, -53 | - |
| Ithvol K`Jasn | 42043 | 61 | 447, -847, 3 | - |
| Kerton R`Dev | 42044 | 61 | 448, -774, 3 | - |
| Hekzin G`Zule | 42045 | 61 | 654, -1360, -109 | - |
| Frizin Q`Tentu | 42061 | 61 | 1261, -1274, -53 | - |
| Glazin K`Jartan | 42062 | 61 | 1253, -1219, -81 | - |
| Xon Quexill | 42063 | 61 | 1282, -1252, -79 | - |
| Ulraz S`Lon | 42064 | 61 | 1247, -1284, -81 | - |
| Tralon Din`a | 42065 | 61 | 1276, -1268, -81 | - |
| Nezzka Tolax | 42066 | 61 | 1276, -1234, -81 | - |
| Eolorn J`Axx | 42072 | 61 | 628, -1318, -76 | - |
| Pazin Punox | 42073 | 61 | 677, -1361, -109 | - |
| Ulazia W`Selo | 42080 | 61 | 413, -810, -11 | - |
| Perrir Zexus | 42081 | 61 | 408, -788, -53 | - |
| Selzar L`Crit | 42085 | 61 | 640, -1294, -81 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard V`Lask | 42094 | 40 | 831, -1433, -81 | - |
| Guard K`Jartan | 42095 | 40 | 909, -1729, -67 | 21 |
| Guard Din`a | 42100 | 40 | 783, -1195, -81 | - |
| Guard L`Crit | 42110 | 40 | 742, -1195, -81 | - |
| Guard D`Bious | 42114 | 40 | 736, -1213, -39 | 17 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Ratraz | 42002 | 19 | 890, -1423, -79 | 16 |
| High Priestess Alexandria | 42019 | 61 | 407, -819, -53 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a ghoul | mob | 42067 | 13-20 | 6 |

## Do not render

Timer (42109, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Ambassador Rylan | 24-26 | fixed | g225758: 369556 |  | 100 | 1.25 | 235 | 32 | emulator data only, low |
| Kszan Punox | 40-40 | fixed | g42006: 342416 |  | 100 | 1.25 | 640 ± 32 | 18 | emulator data only, low |
| Yaz Tolax | 38-39 | fixed | g42015: 342409 |  | 100 | 1.25 | 1200 | - | emulator data only, low |
| Talorial D`Estalian | 61-61 | fixed (later era) | g42020: 342348 |  | 100 | 0 | 1200 | - | emulator data only, low |
| DeGarran Kixl | 38-38 | fixed | g42037: 342369 |  | 100 | 1.25 | 640 ± 32 | 19 | emulator data only, low |
| Spice | 20-20 | fixed | g42040: 342383 |  | 100 | 1.25 | 320 | 20 | emulator data only, low |
| Lisvan X`Lottl | 40-40 | fixed | g42047: 342379 |  | 100 | 1.25 | 640 ± 32 | 22 | emulator data only, low |
| Evin X`Lottl | 40-40 | fixed | g42048: 342380 |  | 100 | 1.25 | 640 ± 32 | 23 | emulator data only, low |
| Krizin J`Narus | 40-40 | fixed | g42049: 342381 |  | 100 | 1.25 | 640 ± 32 | 24 | emulator data only, low |
| Dizra To`Biath | 11-11 | fixed | g42050: 342382 |  | 100 | 1.25 | 1200 | - | emulator data only, low |
| Mare X`Lottl | 20-20 | fixed | g42051: 342372 |  | 100 | 1.25 | 1200 | - | emulator data only, low |
| Nallar Q`Tentu | 42-42 | fixed | g42058: 342392 |  | 100 | 1.25 | 1200 | - | emulator data only, low |
| Sazan K`Jartan | 24-26 | fixed | g42076: 342412 |  | 100 | 1.25 | 1200 | - | emulator data only, low |
| Jabon T`Kix | 40-40 | fixed | g42077: 342417 |  | 100 | 1.25 | 1200 | 27 | emulator data only, low |
| Krizon G`Noir | 40-40 | fixed | g42078: 342418 |  | 100 | 1.25 | 640 ± 32 | 28 | emulator data only, low |
| Eruvin T`Kix | 40-40 | fixed | g42082: 342422 |  | 100 | 1.25 | 1200 | - | emulator data only, low |
| Jacum C`Luzz | 40-40 | fixed | g42083: 342423 |  | 100 | 1.25 | 1200 | - | emulator data only, low |
| Jsvan Zexus | 40-40 | fixed | g42084: 342424 |  | 100 | 1.25 | 640 ± 32 | 29 | emulator data only, low |
| Molon T`plth | 14-15 | fixed | g42097: 342371 |  | 100 | 1.25 | 1200 | - | emulator data only, low |
| Vivish S`Lon | 34-34 | fixed | g42103: 342410 |  | 100 | 1.25 | 1200 | - | emulator data only, low |
| Lokar To`Biath | 11-11 | fixed | g42106: 342368 |  | 100 | 1.25 | 1200 | - | emulator data only, low |
| Verina Tomb | 60-60 | fixed (later era) | g42112: 342345 |  | 100 | 0 | 259200 ± 43200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| peq-quests: neriakc/#Gribnor_the_Small.pl:13 | unresolved (42115) | ?, ?, ? | 0 |

## Conditions and clock

Condition 1 TaniSpawn. TaniDown: hour 19, sets condition 1 to 0; TaniUp: hour 21, sets condition 1 to 1.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 16 | circular | after the last waypoint it goes to the first | 26 | 85 | none | 1 |
| 19 | circular | after the last waypoint it goes to the first | 7 | 168 | none | 1 |
| 26 | circular | after the last waypoint it goes to the first | 9 | 183 | none | 1 |
| 21 | circular | after the last waypoint it goes to the first | 10 | 95 | none | 1 |
| 22 | circular | after the last waypoint it goes to the first | 13 | 66 | none | 1 |
| 23 | circular | after the last waypoint it goes to the first | 26 | 106 | none | 1 |
| 24 | circular | after the last waypoint it goes to the first | 25 | 57 | none | 1 |
| 20 | circular | after the last waypoint it goes to the first | 15 | 37 | none | 1 |
| 25 | circular | after the last waypoint it goes to the first | 13 | 168 | none | 1 |
| 31 | circular | after the last waypoint it goes to the first | 7 | 168 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 14 | 82 | none | 1 |
| 18 | circular | after the last waypoint it goes to the first | 24 | 215 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 25 | 62 | none | 1 |
| 28 | circular | after the last waypoint it goes to the first | 12 | 99 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 16 | 113 | none | 1 |
| 32 | oneWayRepop | despawns at the end and starts its respawn timer | 9 | 37 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
