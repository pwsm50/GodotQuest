# Lower Guk (`gukbottom`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 278 | 228 |
| Path grids | 63 (2341 waypoints) | 56 |
| Same place within 5 units | 163 | |
| Groups with several entries | 44 of 51 | |
| Linked pools | 1 | not in export |
| Points gated to a later expansion | 0 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 265, animal 13.

Respawn seconds in TAKP: 1714 (278). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 274 of 278 TAKP points. The next best convention supports 31. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

9 points are in water, 277 have geometry overhead, and 277 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/lowerguk.html) (text 07/17/00, map 01/10/01). Listed types with no name match in either database: Frogloks of all types, including: Shin, and Guk in different varieties, including  Knights. Listed notable NPCs with no match: Brother Raster, Froglok Priest.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Lower_Guk) zone page timer: 9:27. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 9:27, and warns that it is unreliable. TAKP's most common timer is 1714 s.

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| an urd ghoul wizard | mob | 66089 | 33-37 | 80 |
| a wan ghoul knight | mob | 66020 | 33-37 | 79 |
| a zol ghoul knight | mob | 66018 | 36-40 | 72 |
| a yun ghoul wizard | mob | 66064 | 36-40 | 70 |
| a froglok vis knight | mob | 66059 | 30-33 | 65 |
| a froglok tal shaman | mob | 66123 | 30-34 | 52 |
| a tal ghoul wizard | mob | 66106 | 30-34 | 50 |
| a vis ghoul knight | mob | 66094 | 30-34 | 49 |
| a basilisk | mob | 66062 | 28-32 | 44 |
| a froglok urd shaman | mob | 66178 | 33-37 | 43 |
| a dar ghoul knight | mob | 66003 | 39-43 | 41 |
| a froglok wan knight | mob | 66060 | 33-37 | 41 |
| a kor ghoul wizard | mob | 66144 | 39-43 | 40 |
| a froglok shin knight | mob | 66047 | 27-31 | 29 |
| a froglok tsu shaman | mob | 66104 | 27-31 | 29 |
| a froglok nok shaman | mob | 66006 | 24-28 | 22 |
| a froglok shin warrior | mob | 66240 | 24-28 | 22 |
| a froglok yun shaman | mob | 66083 | 36-40 | 21 |
| a froglok zol knight | mob | 66053 | 36-40 | 20 |
| a greater minotaur | mob | 66050 | 32-36 | 18 |
| a tsu ghoul wizard | mob | 66009 | 27-31 | 14 |
| a shin ghoul knight | mob | 66088 | 27-31 | 14 |
| a froglok slave | mob | 66038 | 2-4 | 12 |
| a froglok dar knight | mob | 66075 | 39-43 | 12 |
| a nok ghoul wizard | mob | 66007 | 24-28 | 11 |
| a shin ghoul warrior | mob | 66098 | 24-28 | 11 |
| a froglok kor shaman | mob | 66069 | 39-43 | 9 |
| a deadly black widow | animal | 66041 | 30-32 | 8 |
| a vampire bat | animal | 66002, 66115 | 27-31 | 5 |
| a greater ice bones | mob | 66004, 66045 | 30-34 | 5 |
| a clay gargoyle | mob | 66028 | 27-31 | 5 |
| a basalt gargoyle | mob | 66129 | 30-34 | 5 |
| a jin ghoul wizard | mob | 66001 | 40-44 | 4 |
| a froglok jin shaman | mob | 66067 | 42-46 | 4 |
| a frenzied ghoul | mob | 66146 | 42-42 | 3 |
| a bloodthirsty ghoul | mob | 66147 | 38-42 | 3 |
| a bok ghoul knight | mob | 66244 | 42-46 | 3 |
| a guk ghoul knight | mob | 66245 | 45-49 | 3 |
| a froglok guk knight | mob | 66246 | 45-49 | 3 |
| a froglok bok knight | mob | 66071 | 42-46 | 2 |
| a minotaur elder | mob | 66000 | 33-33 | 1 |
| the ghoul lord | mob | 66005 | 47-47 | 1 |
| the ghoul arch magi | mob | 66008 | 45-45 | 1 |
| a ghoul supplier | mob | 66021 | 36-36 | 1 |
| a ghoul executioner | mob | 66092 | 35-35 | 1 |
| a ghoul savant | mob | 66100 | 35-35 | 1 |
| a ghoul ritualist | mob | 66108 | 34-34 | 1 |
| a froglok yun priest | mob | 66120 | 38-38 | 1 |
| a froglok tactician | mob | 66121 | 45-45 | 1 |
| a huge water elemental | mob | 66132 | 35-39 | 1 |
| an evil eye | mob | 66135 | 34-36 | 1 |
| a granite gargoyle | mob | 66136 | 38-42 | 1 |
| a froglok guk shaman | mob | 66139 | 45-49 | 1 |
| a reanimated hand | mob | 66151 | 39-41 | 1 |
| a froglok crusader | mob | 66153 | 42-42 | 1 |
| the ghoul arch magus | mob | 66156 | 45-45 | 1 |
| a guk ghoul wizard | mob | 66158 | 45-49 | 1 |
| the froglok king | mob | 66159 | 47-47 | 1 |
| a froglok herbalist | mob | 66160 | 43-43 | 1 |
| a ghoul sentinel | mob | 66163 | 42-42 | 1 |
| a ghoul sage | mob | 66165 | 37-37 | 1 |
| a ghoul cavalier | mob | 66169 | 36-36 | 1 |
| a ghoul scribe | mob | 66170 | 35-35 | 1 |
| a ghoul assassin | mob | 66171 | 34-34 | 1 |
| a froglok noble | mob | 66175 | 39-39 | 1 |
| a minotaur patriarch | mob | 66219 | 34-34 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a minotaur elder | 33-33 | roamingPlaceholder | g222290: 335787 | a greater minotaur 50, a froglok vis knight 25 | 25 | 0.11 | 1714 | 19 | partly corroborated, low |
| a jin ghoul wizard | 40-44 | stationaryPlaceholder | g66244: 335621 | a dar ghoul knight 10, a kor ghoul wizard 5, a bok ghoul knight 65, a guk ghoul knight 15 | 5 | 0.02 | 1714 | - | emulator data only, low |
| a jin ghoul wizard | 40-44 | stationaryPlaceholder | g222549: 335622 | a dar ghoul knight 10, a bok ghoul knight 60, a guk ghoul knight 10 | 20 | 0.09 | 1714 | - | emulator data only, low |
| a jin ghoul wizard | 40-44 | stationaryPlaceholder | g66158: 335623 | a dar ghoul knight 5, the ghoul lord 25, a kor ghoul wizard 5, a guk ghoul wizard 15, a bok ghoul knight 5, a guk ghoul knight 40 | 5 | 0.02 | 1714 | - | emulator data only, low |
| a jin ghoul wizard | 40-44 | stationaryPlaceholder | g66144: 335632 | the ghoul arch magi 25, a yun ghoul wizard 10, a kor ghoul wizard 50, the ghoul arch magus 25 | 15 | 0.06 | 1714 | - | emulator data only, low |
| the ghoul lord | 47-47 | stationaryPlaceholder | g66158: 335623 | a jin ghoul wizard 5, a dar ghoul knight 5, a kor ghoul wizard 5, a guk ghoul wizard 15, a bok ghoul knight 5, a guk ghoul knight 40 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| the ghoul arch magi | 45-45 | stationaryPlaceholder | g66144: 335632 | a jin ghoul wizard 15, a yun ghoul wizard 10, a kor ghoul wizard 50, the ghoul arch magus 25 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| a ghoul supplier | 36-36 | stationaryPlaceholder | g222198: 335594 | a wan ghoul knight 75 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| a froglok jin shaman | 42-46 | stationaryPlaceholder | g448345: 335737 | a froglok kor shaman 70, a froglok yun shaman 15 | 15 | 0.06 | 1714 | - | emulator data only, low |
| a froglok jin shaman | 42-46 | stationaryPlaceholder | g222289: 335738 | a froglok kor shaman 25, a froglok dar knight 25, a froglok tactician 25 | 25 | 0.11 | 1714 | - | emulator data only, low |
| a froglok jin shaman | 42-46 | stationaryPlaceholder | g66139: 335741 | a froglok guk shaman 25, the froglok king 25, a froglok guk knight 45 | 5 | 0.02 | 1714 | - | emulator data only, low |
| a froglok jin shaman | 42-46 | stationaryPlaceholder | g66160: 335743 | a froglok dar knight 25, a froglok herbalist 25 | 50 | 0.21 | 1714 | - | emulator data only, low |
| a ghoul executioner | 35-35 | stationaryPlaceholder | g222194: 335585 | a zol ghoul knight 15, a wan ghoul knight 45, an urd ghoul wizard 5, a vis ghoul knight 10 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| a ghoul savant | 35-35 | stationaryPlaceholder | g222197: 335591 | a wan ghoul knight 60, a vis ghoul knight 15 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| a ghoul ritualist | 34-34 | stationaryPlaceholder | g222195: 335598 | an urd ghoul wizard 10, a tal ghoul wizard 65 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| a froglok yun priest | 38-38 | stationaryPlaceholder | g222286: 335765 | a froglok zol knight 60, a froglok yun shaman 10, a froglok urd shaman 5 | 25 | 0.11 | 1714 | - | emulator data only, low |
| a froglok tactician | 45-45 | stationaryPlaceholder | g222289: 335738 | a froglok jin shaman 25, a froglok kor shaman 25, a froglok dar knight 25 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| an evil eye | 34-36 | stationaryPlaceholder | g66135: 335778 | a froglok tal shaman 15, a froglok urd shaman 60 | 25 | 0.11 | 1714 | - | emulator data only, low |
| a froglok guk shaman | 45-49 | stationaryPlaceholder | g66139: 335741 | a froglok jin shaman 5, the froglok king 25, a froglok guk knight 45 | 25 | 0.11 | 1714 | - | emulator data only, low |
| Slaythe the Slayer | 32-32 | stationaryPlaceholder (later era) | g222322: 335584 | a greater minotaur 50, a froglok vis knight 30 | 20 | 0.09 | 1714 | - | partly corroborated, low |
| a frenzied ghoul | 42-42 | stationaryPlaceholder | g66147: 335652, 335653, 335654 | a dar ghoul knight 15, a zol ghoul knight 10, a wan ghoul knight 5, a yun ghoul wizard 5, an urd ghoul wizard 5, a kor ghoul wizard 5 and 1 more | 5 | 0.06 | 1714 | - | partly corroborated, low |
| a bloodthirsty ghoul | 38-42 | stationaryPlaceholder | g66147: 335652, 335653, 335654 | a dar ghoul knight 15, a zol ghoul knight 10, a wan ghoul knight 5, a yun ghoul wizard 5, an urd ghoul wizard 5, a kor ghoul wizard 5 and 1 more | 50 | 0.64 | 1714 | - | emulator data only, low |
| a froglok crusader | 42-42 | stationaryPlaceholder | g222287: 335758 | a froglok dar knight 75 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| the ghoul arch magus | 45-45 | stationaryPlaceholder (later era) | g66144: 335632 | a jin ghoul wizard 15, the ghoul arch magi 25, a yun ghoul wizard 10, a kor ghoul wizard 50 | 20 | 0.09 | 1714 | - | emulator data only, low |
| a guk ghoul wizard | 45-49 | stationaryPlaceholder | g66158: 335623 | a jin ghoul wizard 5, a dar ghoul knight 5, the ghoul lord 25, a kor ghoul wizard 5, a bok ghoul knight 5, a guk ghoul knight 40 | 15 | 0.06 | 1714 | - | emulator data only, low |
| the froglok king | 47-47 | stationaryPlaceholder | g66139: 335741 | a froglok jin shaman 5, a froglok guk shaman 25, a froglok guk knight 45 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| a froglok herbalist | 43-43 | stationaryPlaceholder | g66160: 335743 | a froglok jin shaman 50, a froglok dar knight 25 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| a ghoul sentinel | 42-42 | stationaryPlaceholder | g222192: 335646 | a dar ghoul knight 50, a zol ghoul knight 25 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| a ghoul sage | 37-37 | stationaryPlaceholder | g222196: 335687 | a zol ghoul knight 10, a wan ghoul knight 40, a yun ghoul wizard 5, an urd ghoul wizard 10, a vis ghoul knight 10 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| a ghoul cavalier | 36-36 | stationaryPlaceholder | g66169: 335696 | a wan ghoul knight 55, an urd ghoul wizard 5, a vis ghoul knight 15 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| a ghoul scribe | 35-35 | stationaryPlaceholder | g66170: 335689 | a zol ghoul knight 15, a wan ghoul knight 20, a yun ghoul wizard 5, an urd ghoul wizard 10, a vis ghoul knight 25 | 25 | 0.11 | 1714 | - | partly corroborated, low |
| a ghoul assassin | 34-34 | roamingPlaceholder | g222193: 335707 | a zol ghoul knight 25, a wan ghoul knight 50 | 25 | 0.11 | 1714 | 61 | partly corroborated, low |
| Raster of Guk | 35-35 | stationaryPlaceholder | g222285: 335583 | a greater minotaur 49, a froglok vis knight 49 | 2 | 0.01 | 1714 | - | emulator data only, low |
| a froglok noble | 39-39 | roamingPlaceholder | g222288: 335757 | a froglok zol knight 30, a froglok wan knight 25, a froglok yun shaman 10, a froglok urd shaman 10 | 25 | 0.11 | 1714 | 15 | partly corroborated, low |
| a minotaur patriarch | 34-34 | roamingPlaceholder | g66219: 335795 | a greater minotaur 40, a froglok vis knight 35 | 25 | 0.11 | 1714 | 4 | partly corroborated, low |
| a bok ghoul knight | 42-46 | stationaryPlaceholder | g66244: 335621 | a jin ghoul wizard 5, a dar ghoul knight 10, a kor ghoul wizard 5, a guk ghoul knight 15 | 65 | 0.28 | 1714 | - | emulator data only, low |
| a bok ghoul knight | 42-46 | stationaryPlaceholder | g222549: 335622 | a jin ghoul wizard 20, a dar ghoul knight 10, a guk ghoul knight 10 | 60 | 0.26 | 1714 | - | emulator data only, low |
| a bok ghoul knight | 42-46 | stationaryPlaceholder | g66158: 335623 | a jin ghoul wizard 5, a dar ghoul knight 5, the ghoul lord 25, a kor ghoul wizard 5, a guk ghoul wizard 15, a guk ghoul knight 40 | 5 | 0.02 | 1714 | - | emulator data only, low |
| a guk ghoul knight | 45-49 | stationaryPlaceholder | g66244: 335621 | a jin ghoul wizard 5, a dar ghoul knight 10, a kor ghoul wizard 5, a bok ghoul knight 65 | 15 | 0.06 | 1714 | - | emulator data only, low |
| a guk ghoul knight | 45-49 | stationaryPlaceholder | g222549: 335622 | a jin ghoul wizard 20, a dar ghoul knight 10, a bok ghoul knight 60 | 10 | 0.04 | 1714 | - | emulator data only, low |
| a guk ghoul knight | 45-49 | stationaryPlaceholder | g66158: 335623 | a jin ghoul wizard 5, a dar ghoul knight 5, the ghoul lord 25, a kor ghoul wizard 5, a guk ghoul wizard 15, a bok ghoul knight 5 | 40 | 0.17 | 1714 | - | emulator data only, low |
| a froglok guk knight | 45-49 | stationaryPlaceholder | g66071: 335739, 335740 | a froglok bok knight 90, a froglok dar knight 5 | 5 | 0.04 | 1714 | - | emulator data only, low |
| a froglok guk knight | 45-49 | stationaryPlaceholder | g66139: 335741 | a froglok jin shaman 5, a froglok guk shaman 25, the froglok king 25 | 45 | 0.19 | 1714 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| peq-quests: gukbottom/#a_corrupted_gnome_explorer.pl:13 | unresolved (66174) | ?, ?, ? | 0 |

## Conditions and clock

Condition 1 Raster. RasterSpawn: hour 5, sets condition 1 to 1; RasterDespawn: hour 8, sets condition 1 to 0; RasterSpawn: hour 10, sets condition 1 to 1; RasterSpawn: hour 19, sets condition 1 to 1.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 57 | patrol | reverses at each end | 11 | 27 | none | 1 |
| 48 | patrol | reverses at each end | 10 | 37 | none | 1 |
| 55 | patrol | reverses at each end | 13 | 81 | none | 1 |
| 56 | patrol | reverses at each end | 14 | 57 | none | 1 |
| 64 | circular | after the last waypoint it goes to the first | 11 | 19 | none | 1 |
| 54 | patrol | reverses at each end | 30 | 92 | none | 1 |
| 58 | patrol | reverses at each end | 55 | 84 | none | 1 |
| 53 | patrol | reverses at each end | 42 | 55 | none | 1 |
| 41 | patrol | reverses at each end | 35 | 84 | none | 1 |
| 42 | patrol | reverses at each end | 16 | 151 | none | 1 |
| 44 | random | picks any other waypoint | 10 | 51 | none | 1 |
| 43 | patrol | reverses at each end | 16 | 56 | none | 1 |
| 45 | patrol | reverses at each end | 63 | 72 | none | 1 |
| 49 | random | picks any other waypoint | 7 | 47 | none | 1 |
| 47 | patrol | reverses at each end | 11 | 49 | none | 1 |
| 50 | patrol | reverses at each end | 15 | 82 | none | 1 |
| 51 | patrol | reverses at each end | 20 | 85 | none | 1 |
| 46 | patrol | reverses at each end | 13 | 22 | none | 1 |
| 59 | patrol | reverses at each end | 27 | 58 | none | 1 |
| 38 | patrol | reverses at each end | 15 | 27 | none | 1 |
| 39 | patrol | reverses at each end | 26 | 51 | none | 1 |
| 60 | patrol | reverses at each end | 41 | 54 | none | 1 |
| 37 | patrol | reverses at each end | 74 | 58 | none | 1 |
| 40 | patrol | reverses at each end | 74 | 98 | none | 1 |
| 36 | patrol | reverses at each end | 12 | 84 | none | 1 |
| 35 | patrol | reverses at each end | 15 | 81 | none | 1 |
| 61 | circular | after the last waypoint it goes to the first | 12 | 24 | none | 1 |
| 34 | patrol | reverses at each end | 17 | 76 | none | 1 |
| 62 | circular | after the last waypoint it goes to the first | 18 | 26 | none | 1 |
| 33 | patrol | reverses at each end | 29 | 132 | none | 1 |
| 32 | patrol | reverses at each end | 23 | 126 | none | 1 |
| 18 | patrol | reverses at each end | 30 | 115 | none | 1 |
| 17 | patrol | reverses at each end | 10 | 41 | none | 1 |
| 16 | patrol | reverses at each end | 22 | 82 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 17 | 59 | none | 1 |
| 10 | patrol | reverses at each end | 31 | 42 | none | 1 |
| 11 | patrol | reverses at each end | 11 | 35 | none | 1 |
| 14 | patrol | reverses at each end | 15 | 121 | none | 1 |
| 13 | patrol | reverses at each end | 27 | 134 | none | 1 |
| 9 | patrol | reverses at each end | 68 | 110 | none | 1 |
| 12 | patrol | reverses at each end | 23 | 93 | none | 1 |
| 8 | patrol | reverses at each end | 59 | 150 | none | 1 |
| 7 | patrol | reverses at each end | 61 | 132 | none | 1 |
| 20 | circular | after the last waypoint it goes to the first | 86 | 151 | none | 1 |
| 6 | patrol | reverses at each end | 9 | 57 | none | 1 |
| 5 | patrol | reverses at each end | 14 | 85 | none | 1 |
| 19 | patrol | reverses at each end | 10 | 19 | none | 1 |
| 4 | patrol | reverses at each end | 71 | 83 | none | 1 |
| 23 | patrol | reverses at each end | 112 | 158 | none | 1 |
| 31 | patrol | reverses at each end | 57 | 93 | none | 1 |
| 21 | patrol | reverses at each end | 116 | 137 | none | 1 |
| 25 | patrol | reverses at each end | 111 | 121 | none | 1 |
| 24 | patrol | reverses at each end | 65 | 117 | none | 1 |
| 22 | patrol | reverses at each end | 123 | 133 | none | 1 |
| 26 | patrol | reverses at each end | 50 | 139 | none | 1 |
| 63 | circular | after the last waypoint it goes to the first | 6 | 32 | none | 1 |
| 2 | patrol | reverses at each end | 20 | 57 | none | 1 |
| 3 | patrol | reverses at each end | 11 | 65 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 36 | 108 | none | 1 |
| 30 | patrol | reverses at each end | 106 | 136 | none | 1 |
| 28 | patrol | reverses at each end | 92 | 117 | none | 1 |
| 29 | patrol | reverses at each end | 66 | 122 | none | 1 |
| 1 | patrol | reverses at each end | 31 | 74 | none | 1 |

## Problems found

weightSum 3, missingGrid 1, offMesh 1, floorMismatch 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
