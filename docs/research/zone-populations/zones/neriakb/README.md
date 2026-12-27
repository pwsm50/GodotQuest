# Neriak Commons (`neriakb`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 102 | 96 |
| Path grids | 19 (186 waypoints) | 18 |
| Same place within 5 units | 92 | |
| Groups with several entries | 1 of 94 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 12 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 49, guard 20, trainer 17, named 10, invisibleTrigger 4, banker 1, questNpc 1.

Respawn seconds in TAKP: 1200 (94), 640 ± 32 (5), 150 (1), 590 (1), 259200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 102 of 102 TAKP points. The next best convention supports 35. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

1 points are in water, 102 have geometry overhead, and 102 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/neriak) (original date not shown, page edited by its current maintainer Aug 18th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Neriak_Commons) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 24:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Mignar Mi`Draskch | 41003 | 40 | 148, -951, -39 | - |
| Kis K`Jartan | 41006 | 40 | 172, -873, -39 | - |
| Dissa C`Luzz | 41007 | 40 | 167, -897, -39 | - |
| Mak Ixtaz | 41008 | 40 | 172, -895, -39 | 14 |
| Ranza S`lon | 41009 | 40 | 121, -923, -39 | - |
| Pisna H`Rugla | 41010 | 40 | 133, -910, -39 | - |
| Mys S`Tai | 41011 | 40 | 164, -954, -25 | - |
| Riv N`Mar | 41012 | 40 | 141, -976, -39 | - |
| Cizzar J`Axx | 41013 | 40 | 134, -923, -39 | - |
| Tizzy C`Luzz | 41014 | 40 | 175, -911, -39 | - |
| Kizya D`Dbth | 41015 | 40 | 176, -924, -39 | - |
| Litz B`Div | 41016 | 40 | 130, -954, -25 | - |
| Tal G`Noir | 41017 | 40 | 156, -975, -39 | - |
| Lizza D`Unnar | 41018 | 40 | 166, -923, -39 | - |
| Syrn L`Crit | 41019 | 40 | 139, -899, 17 | - |
| Tkaz H`Rugla | 41020 | 40 | 162, -969, -26 | - |
| Lynsalai T`Nyal | 41021 | 25 | 93, -970, -39 | - |
| Veca S`Karn | 41022 | 27 | 178, -918, -39 | - |
| Genzal R`Jyen | 41023 | 30 | 119, -918, -39 | - |
| Antian F`Lok | 41039 | 40 | 46, -917, -53 | - |
| Marza T`Kix | 41040 | 40 | 20, -874, -53 | - |
| Dunred M`Trik | 41041 | 40 | 71, -865, -53 | - |
| Rysva To`Biath | 41042 | 40 | 11, -847, -67 | 22 |
| Marenkor To`Biath | 41043 | 40 | 9, -836, -53 | - |
| Zanotix Ixtaz | 41044 | 40 | 81, -867, -39 | - |
| Opal H`Rugla | 41045 | 40 | 60, -865, -39 | - |
| Krivn S`Tai | 41046 | 40 | 63, -885, -39 | 23 |
| Felok N`Tan | 41047 | 40 | 34, -914, -39 | - |
| Mirzna N`Mar | 41048 | 23 | 167, -874, -39 | - |
| Mikaela S`Kor | 41058 | 40 | -4, -1001, -39 | - |
| Volkoon D`Dbth | 41059 | 40 | -42, -1029, -39 | - |
| Myrva N`Tan | 41060 | 40 | -96, -1217, -11 | - |
| Lysanda S`Kor | 41061 | 40 | 40, -1217, -11 | - |
| Frivsa Punox | 41062 | 40 | 35, -1237, 3 | - |
| Svlis C`Luzz | 41063 | 40 | -89, -1238, 3 | - |
| Issva H`Rugla | 41064 | 37 | -73, -1122, -53 | - |
| Dianax C`Luzz | 41068 | 40 | -146, -1063, -38 | - |
| Mariz Ixtaz | 41069 | 40 | -162, -937, -39 | - |
| Rista S`lon | 41070 | 40 | -151, -1010, -25 | - |
| Tenso H`Rugla | 41071 | 40 | -152, -1041, -39 | - |
| Halvn B`Div | 41084 | 40 | -131, -985, -25 | - |
| Sivy G`Noir | 41085 | 40 | 61, -798, -66 | - |
| Glazn D`Unnar | 41086 | 40 | 46, -795, -66 | - |
| Niz L`Crit | 41087 | 40 | 82, -883, -53 | - |
| Zartox Ru`Soe | 41090 | 40 | 82, -900, -25 | - |
| Nekola N`Ryt | 41091 | 40 | 81, -930, -25 | - |
| Treven Ru`Soe | 41092 | 40 | 52, -903, -39 | - |
| Trista N`Ryt | 41093 | 40 | 70, -856, -39 | - |
| Garren D`Vek | 41094 | 40 | -3, -995, -39 | - |
| Andara C`Luzz | 41095 | 40 | -134, -1061, -38 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Opizel G`Efia | 41024 | 61 | 174, -883, -39 | 15 |
| Shanez X`Teria | 41025 | 61 | 160, -924, -25 | 16 |
| Belux J`Ver | 41026 | 61 | 128, -925, -39 | 17 |
| Utvex D`Jerna | 41027 | 61 | 169, -911, -39 | 18 |
| Ryoz K`Tarn | 41028 | 61 | 151, -901, 17 | 19 |
| Yegek B`Larin | 41029 | 61 | -50, -1216, -25 | - |
| Narex T`Vem | 41030 | 61 | -35, -1143, -53 | - |
| Drizm J`Axx | 41049 | 61 | 133, -937, -25 | 24 |
| Asyln C`Luzz | 41050 | 61 | 132, -899, 17 | 25 |
| Mavin D`Dbth | 41051 | 61 | 163, -942, -25 | 26 |
| Camia V`Retta | 41052 | 61 | 156, -962, -39 | 27 |
| Gath N`Mare | 41053 | 61 | 142, -962, -39 | 28 |
| Jayna D`Bious | 41054 | 61 | 149, -968, -39 | 29 |
| Jucra V`Lask | 41055 | 61 | 133, -875, 17 | 30 |
| Trizam N`Tan | 41065 | 61 | -20, -1142, -53 | - |
| Seloxia Punox | 41066 | 61 | 24, -1126, -49 | 32 |
| Jarrex N`Ryt | 41082 | 61 | -27, -1150, -53 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Q`Tentu | 41033 | 40 | -21, -627, -25 | - |
| Guard S`Tai | 41073 | 40 | -20, -905, -11 | - |
| Guard N`Mar | 41074 | 40 | -77, -905, -11 | - |
| Guard S`Lon | 41075 | 40 | -37, -848, -38 | - |
| Guard Tolax | 41076 | 40 | -78, -628, -25 | - |
| Guard Quexill | 41077 | 40 | -14, -635, -25; -49, -667, -23 | 34 |
| Guard Zexus | 41078 | 40 | 125, -818, -39; 164, -804, -39 | 21 |
| Guard F`Lok | 41080 | 40 | -70, -629, -25 | - |
| Guard G`Noir | 41101 | 40 | -30, -726, -11; 154, -846, -39; 50, -929, -53 | - |
| Guard D`Bious | 41103 | 40 | -27, -638, -25 | - |
| Guard V`Lask | 41110 | 40 | -65, -726, -11; 164, -817, -39 | - |
| Guard T`Kix | 41111 | 40 | -58, -848, -38; -219, -1003, -39 | 20 |
| Guard N`Mar | 41116 | 40 | -48, -931, -39; 153, -776, -39 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Vorshar the Despised | 41081 | 61 | -153, -985, -39 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a fish | animal | 41114 | 1-1 | 1 |

## Do not render

Timer (41099, race 127, body type 66), NerDay (41117, race 127, body type 11), NerNight (41118, race 127, body type 11).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Footman M`oze | 25-25 | fixed | g41000: 342257 |  | 100 | 1.11 | 1200 | - | emulator data only, low |
| Leatherfoot Deputy | 12-12 | roamingPlaceholder | g41114: 342287 | a fish 100 | 1-4h: 0; 5-16h: 100; 17-24h: 0 |  | 150 | 37 | emulator data only, low |
| Morgalanth Tal`Raeloen | 61-61 | fixed (later era) | g41004: 342259 |  | 100 | 0 | 1200 | 13 | emulator data only, low |
| Isvan S`Lon | 10-10 | fixed | g41034: 342290 |  | 100 | 1.11 | 1200 | - | emulator data only, low |
| Razran F`Lok | 40-40 | fixed | g41056: 342313 |  | 100 | 1.11 | 1200 | 31 | emulator data only, low |
| Olavn N`Mar | 40-40 | fixed | g41057: 342314 |  | 100 | 1.11 | 1200 | - | emulator data only, low |
| Klan K`Jartan | 40-40 | fixed | g41067: 342324 |  | 100 | 1.11 | 640 ± 32 | 33 | emulator data only, low |
| Dragoon V`Retta | 45-45 | fixed | g41079: 342243 |  | 100 | 1.11 | 640 ± 32 | - | emulator data only, low |
| Vorshar the Despised | 61-61 | fixed (later era) | g41081: 342329 |  | 100 | 0 | 259200 | - | emulator data only, low |
| Draxiz N`Ryt | 54-54 | fixed (later era) | g41083: 342331 |  | 100 | 0 | 590 | - | emulator data only, low |
| Priest of Discord | 50-50 | fixed | g41096: 342342 |  | 100 | 1.11 | 1200 | - | emulator data only, low |
| a fish | 1-1 | roamingPlaceholder | g41114: 342287 | Leatherfoot Deputy 100 | 1-4h: 100; 5-16h: 0; 17-24h: 100 |  | 150 | 37 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: neriakb/Draxiz_N-Ryt.lua:14 | a leatherfoot spy (41104) | -560, -180, -55 | 0 |
| takp-quests: neriakb/Yegek_B-Larin.lua:36 | TeirDal coward (41119) | -1218, -25, -25 | 0 |
| takp-quests: neriakb/Zanotix_Ixtaz.lua:19 | vengeful spirit (41106) | -867, 70, -35 | 0 |
| peq-quests: neriakb/Draxiz_N-Ryt.pl:15 | a leatherfoot spy (41104) | -560, -180, -55 | 0 |

## Conditions and clock

Condition 1 NeriakBNight; Condition 2 NeriakBDay. Enable Day: hour 7, sets condition 2 to 1; Disable Day: hour 21, sets condition 2 to 0; Enable Night: hour 21, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 34 | circular | after the last waypoint it goes to the first | 9 | 123 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 4 | 0 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 18 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 19 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 37 | circular | after the last waypoint it goes to the first | 21 | 118 | 2, 3, 5, 6, 7, 8, 9, 10 and 7 more | 1 |
| 20 | circular | after the last waypoint it goes to the first | 24 | 81 | none | 1 |
| 21 | circular | after the last waypoint it goes to the first | 31 | 86 | none | 1 |
| 22 | circular | after the last waypoint it goes to the first | 4 | 0 | none | 1 |
| 23 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 25 | circular | after the last waypoint it goes to the first | 4 | 0 | none | 1 |
| 26 | circular | after the last waypoint it goes to the first | 6 | 0 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 30 | circular | after the last waypoint it goes to the first | 2 | 0 | none | 1 |
| 31 | circular | after the last waypoint it goes to the first | 35 | 131 | none | 1 |
| 32 | patrol | reverses at each end | 4 | 70 | none | 1 |
| 33 | circular | after the last waypoint it goes to the first | 28 | 61 | none | 1 |

## Problems found

missingGrid 4. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
