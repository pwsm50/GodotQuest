# The Burning Wood (`burningwood`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 255 | 247 |
| Path grids | 3 (244 waypoints) | 158 |
| Same place within 5 units | 54 | |
| Groups with several entries | 41 of 54 | |
| Linked pools | 1 | not in export |
| Points gated to a later expansion | 1 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 224, animal 19, questNpc 5, named 5, invisibleTrigger 2.

Respawn seconds in TAKP: 50 (182), 349 (54), 1200 (16), 80 (1), 4320 (1), 259200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 216 of 255 TAKP points. The next best convention supports 47. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 34 have geometry overhead, and 255 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/burningwood.html) (text 04/26/02, map 11/01/00). Listed types with no name match in either database: Mountain Verdant Giant, Mountain Giant Ancients, Greater Warbone Skeletons. Listed notable NPCs with no match: Azdalan, Gorgul Packlok, Gyltin, Ixiblat Fer, Xyfl.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Naxot Deepwater | 87002 | 25 | 3389, -2122, -213 | - |
| Entalon | 87004 | 40-44 | 3428, -2468, -170 | 2 |
| Slixin Klex | 87047 | 50 | -677, -1128, -560 | - |
| Telin Darkforest | 87082 | 55 | 3239, 2862, -157 | - |
| Atheling Plague | 87101 | 35-37 | 6246, -4046, -51 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a Sarnak champion | mob | 87042 | 37-41 | 62 |
| a moldering gorilla | animal | 87022 | 40-44 | 52 |
| a scoriae hornet | mob | 87131 | 42-46 | 51 |
| greater barbed skeleton | mob | 87008 | 36-40 | 50 |
| plaguebone skeleton | mob | 87010 | 36-37 | 50 |
| an ember hornet | mob | 87097 | 39-43 | 50 |
| a cinder hornet | mob | 87024 | 36-40 | 49 |
| a tatterback gorilla | animal | 87043 | 43-46 | 49 |
| an ash hornet | mob | 87079 | 33-37 | 49 |
| a Sarnak knight | mob | 87091 | 33-37 | 48 |
| greater plague skeleton | mob | 87003 | 39-43 | 46 |
| a Sarnak extremist | mob | 87029 | 37-41 | 46 |
| a Sarnak avenger | mob | 87041 | 41-45 | 46 |
| a Sarnak zealot | mob | 87135 | 41-45 | 46 |
| a tatterback ape | mob | 87011 | 34-38 | 45 |
| a tottering gorilla | animal | 87108 | 37-41 | 42 |
| greater war boned skeleton | mob | 87100 | 42-46 | 39 |
| a Sarnak enthusiast | mob | 87114 | 33-37 | 33 |
| great plague skeleton | mob | 87128 | 40-43 | 27 |
| a forest giant verdant | mob | 87016 | 38-42 | 25 |
| a forest giant ancient | mob | 87015 | 42-46 | 16 |
| a forest giant arbor | mob | 87103 | 34-38 | 14 |
| wurm | mob | 87017, 87031 | 37-47 | 12 |
| plague bone skeleton | mob | 87074 | 33-37 | 10 |
| a sarnak imitator | mob | 87001 | 55-55 | 1 |

## Do not render

Skel Inv Spawn (87149, race 127, body type 66), camp spawner (87243, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Korasal Klyseer | 46-48 | roamingPlaceholder | g223210: 326146, 326147, 326148 and 5 more | a Sarnak extremist 15, a Sarnak avenger 15, a Sarnak champion 15, a Sarnak knight 15, a Sarnak enthusiast 15, a Sarnak zealot 15 | 10 | 0.32 | 50 | - | partly corroborated, low |
| Korasal Klyseer | 46-48 | stationaryPlaceholder | g223194: 326226, 326227, 326228 and 22 more | a Sarnak extremist 16, a Sarnak avenger 13, a Sarnak champion 21, a Sarnak knight 19, a Sarnak enthusiast 16, a Sarnak zealot 13 | 2 | 0.2 | 349 | - | partly corroborated, low |
| Korasal Klyseer | 46-48 | stationaryPlaceholder | g223207: 326253 | a Sarnak extremist 85 | 15 | 0.06 | 349 | - | partly corroborated, low |
| Naxot Deepwater | 25-25 | fixed | g87002: 326030 |  | 100 | 0.4 | 4320 | - | emulator data only, low |
| Entalon | 40-44 | roamingPlaceholder | g87070: 326107 | Gylton 35 | 65 | 0.26 | 349 | 2 | partly corroborated, low |
| Gullerback | 47-51 | linkedPool | g223225: 326062, 368286, 368287 and 1 more | Azdalin 25, a moldering gorilla 20, a tatterback gorilla 20 | 35 | 0.14 | 50 | 1 | partly corroborated, low |
| Azdalin | 41-42 | linkedPool | g223225: 326062, 368286, 368287 and 1 more | Gullerback 25, Gullerback 10, a moldering gorilla 20, a tatterback gorilla 20 | 25 | 0.1 | 50 | 1 | emulator data only, low |
| Nezekezena | 47-51 | roamingPlaceholder | g223230: 326069 | a tatterback ape 5, Phurzikon 10, a forest giant ancient 5, a forest giant verdant 10, a moldering gorilla 10, wurm 10 and 6 more | 5 | 0.02 | 80 | 3 | partly corroborated, low |
| Gorgul Paclock | 46-50 | stationaryPlaceholder | g223170: 326275, 326276, 326277 and 3 more | a forest giant ancient 30, a forest giant verdant 30, a forest giant arbor 30 | 10 | 0.24 | 349 | - | emulator data only, low |
| Carpenter Grundo | 46-49 | stationaryPlaceholder (later era) | g223205: 326273 | a forest giant ancient 60, a forest giant verdant 37 | 3 | 0.01 | 349 | - | emulator data only, low |
| Phurzikon | 47-47 | roamingPlaceholder | g223230: 326069 | Nezekezena 5, a tatterback ape 5, a forest giant ancient 5, a forest giant verdant 10, a moldering gorilla 10, wurm 10 and 6 more | 10 | 0.04 | 80 | 3 | partly corroborated, low |
| Slixin Klex | 50-50 | fixed | g87047: 326036 |  | 100 | 0.4 | 1200 | - | partly corroborated, low |
| Gylton | 40-44 | roamingPlaceholder | g87070: 326107 | Entalon 65 | 35 | 0.14 | 349 | 2 | emulator data only, low |
| Telin Darkforest | 55-55 | fixed | g87082: 326035 |  | 100 | 0.4 | 1200 | - | emulator data only, low |
| Atheling Plague | 35-37 | fixed (later era) | g87101: 326272 |  | 100 | 0 | 1200 | - | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: burningwood/Atheling_Plague.lua:19 | Clerk Doval (87154) | ?, ?, ? | 0 |
| takp-quests: burningwood/Naxot_Deepwater.lua:12 | Ixiblat Fer (87014) | 1500, -2000, -300 | 0 |
| takp-quests: burningwood/Telin_Darkforest.lua:37 | Faelin Bloodbriar (87019) | 2852, 3239, -155 | 0 |
| peq-quests: burningwood/Atheling_Plague.lua:24 | Clerk Doval (87154) | -4067, 6351, -53 | 0 |
| peq-quests: burningwood/Naxot_Deepwater.lua:14 | unresolved (87151) | 1500, -2000, -375 | 0 |
| peq-quests: burningwood/player.lua:5 | unresolved (87155) | 0, 3000, -259 | 0 |
| peq-quests: burningwood/Telin_Darkforest.lua:51 | Faelin Bloodbriar (54237) | 2852, 3239, -155 | 0 |

## Conditions and clock

Condition 2 Naxot. Naxot Spawn: hour 13, sets condition 2 to 1; Naxot Depsawn: hour 1, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | random | picks any other waypoint | 62 | 752 | none | 4 |
| 3 | patrol | reverses at each end | 88 | 1944 | 31, 68 | 1 |
| 2 | patrol | reverses at each end | 94 | 854 | none | 1 |

## Problems found

weightSum 10, missingGrid 1, floorMismatch 65. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
