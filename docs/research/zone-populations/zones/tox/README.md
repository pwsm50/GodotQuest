# Toxxulia Forest (`tox`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 227 | 347 |
| Path grids | 8 (75 waypoints) | 202 |
| Same place within 5 units | 47 | |
| Groups with several entries | 14 of 47 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 12 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 100, animal 94, questNpc 9, merchant 9, pet 5, named 4, invisibleTrigger 3, guard 3.

Respawn seconds in TAKP: 150 (220), 10 (2), 900 (1), 1150 (1), 1200 (1), 1800 (1), 14400 ± 3600 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 212 of 227 TAKP points. The next best convention supports 47. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

22 points are in water, 20 have geometry overhead, and 227 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/toxxuliaforest.html) (text 08/12/02, map 07/04/00). Listed types with no name match in either database: Snakes of all types, Giant Pirhana, Elementals. Listed notable NPCs with no match: Talrigar Eklorin with pet, Paladin  NPC.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Toxxulia_Forest) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 150 s. Notables with no match: Talrigar Eklorin with pet, Paladin NPC.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Stylla Parsini | 38024 | 45 | 2105, 404, -39 | - |
| Tran Lilspin | 38036 | 26 | 1761, -735, -70 | - |
| Martyn Firechaser | 38063 | 45 | 1043, -360, -53 | - |
| Cyria Lorewhisper | 38069 | 45 | 1800, -718, -70 | - |
| Quana Rainsparkle | 38070 | 45 | 2171, -1110, -13 | - |
| Xylania Rainsparkle | 38071 | 28 | 2202, -1127, -13 | - |
| Win Karnam | 38072 | 45 | 2247, 979, -28 | - |
| Islan Hetston | 38073 | 24 | 2251, 1008, -28 | - |
| Emil Parsini | 38074 | 25 | 2119, 423, -39 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Sentinel Creot | 38053 | 30 | 167, 1102, -47 | 2 |
| Sentinel Flavius | 38075 | 50 | 2382, 190, -45 | - |
| Sentinel Drom | 38076 | 50 | 2383, 222, -45 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Veisha Fathomwalker | 38021 | 25 | -631, 954, -47 | 4 |
| Aglthin Dasmore | 38038 | 8 | 473, -460, -53 | - |
| Knarthenne Skurl | 38058 | 50 | -3, 1149, -26 | - |
| Elial Brook | 38061 | 7 | 162, 1164, -55 | - |
| Lanivon Baxer | 38064 | 50 | -1529, -670, -44 | - |
| Jalen Goldsinger | 38066 | 40 | 1526, -839, -46 | - |
| Shintar Vinlail | 38067 | 4 | -267, -840, -40 | 3 |
| Phaeril Nightshire | 38081 | 25 | 107, 857, -47 | 5 |
| Ilanics skeleton | 38150 | 4-6 | -2052, 497, -44 | 6 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a kobold sentry | mob | 38001 | 3-5 | 98 |
| a kobold shaman | mob | 38005 | 3-5 | 98 |
| a kobold watcher | mob | 38008 | 3-3 | 98 |
| a fire beetle | animal | 38003 | 2-2 | 93 |
| a skunk | mob | 38006 | 2-2 | 93 |
| a widow hatchling | animal | 38015 | 2-2 | 93 |
| an infected rat | animal | 38014 | 2-2 | 91 |
| a kobold runt | mob | 38004 | 1-1 | 90 |
| a spiderling | animal | 38011 | 1-3 | 90 |
| a decaying skeleton | mob | 38013 | 1-1 | 90 |
| a thistle snake | animal | 38000 | 1-1 | 88 |
| a briar snake | animal | 38022 | 3-5 | 68 |
| a kobold scout | mob | 38035 | 2-2 | 56 |
| a moss snake | animal | 38007 | 1-1 | 52 |
| a pixie | mob | 38211 | 13-17 | 52 |
| a giant fire beetle | animal | 38025 | 9-11 | 42 |
| a giant widow | animal | 38029 | 9-11 | 42 |
| a giant briar snake | animal | 38039 | 7-9 | 42 |
| a large thistle snake | animal | 38046 | 5-7 | 42 |
| a large briar snake | animal | 38050 | 5-7 | 42 |
| a giant thistle snake | animal | 38223 | 7-9 | 42 |
| a large widow | animal | 38224 | 4-6 | 42 |
| a large fire beetle | animal | 38228 | 6-8 | 42 |
| a willowisp | mob | 38234 | 9-11 | 35 |
| a fish | animal | 38055 | 1-1 | 22 |
| a piranha | animal | 38057 | 2-2 | 22 |
| a giant piranha | animal | 38235 | 6-10 | 22 |
| abandoned heretic pet | pet | 38012, 38139 | 7-9 | 5 |
| a skeleton | mob | 38009, 38010, 38217 | 5-10 | 3 |
| a boat | mob | 38068 | 50-50 | 2 |
| an Erudin Emissary | mob | 38225, 38227 | 20-22 | 2 |
| a fading spectre | mob | 38002 | 8-8 | 1 |
| a heretic prophet | mob | 38236, 38237 | 3-5 | 1 |
| a large skunk | mob | 38238 | 2-2 | 1 |

## Do not render

The Norrath Spires (38149, race 127, body type 66), A Mystic Voice (38163, race 127, body type 66), Norrath Scion (38221, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a fading spectre | 8-8 | roamingPlaceholder (later era) | g223758: 368337 | a skeleton 65 | 35 | 0.16 | 1200 | - | emulator data only, low |
| Terago Omath | 12-12 | fixed (later era) | g38062: 356340 |  | 100 | 0 | 150 | - | emulator data only, low |
| Nexus Scion | 66-66 | fixed (later era) | g38065: 356378 |  | 100 | 0 | 150 | - | emulator data only, low |
| Phaeril Nightshire | 25-25 | fixed | g38081: 356513 |  | 100 | 0.47 | 14400 ± 3600 | 5 | emulator data only, low |
| Rungupp | 3-5 | fixed | g38134: 356351 |  | 100 | 0.47 | 150 | 1 | partly corroborated, low |
| Ilanics skeleton | 4-6 | fixed | g224140: 368631 |  | 100 | 0.47 | 1800 | 6 | emulator data only, low |
| Fittorn Bladespur | 32-32 | fixed (later era) | g38151: 356335 |  | 100 | 0 | 150 | - | emulator data only, low |
| Poacher Hill | 2-4 | roamingPlaceholder | g38158: 356401 | Poacher Dell 10, Poacher Topi 10, Poacher Shelli 10, Poacher Unil 10, Poacher Willa 10, a heretic prophet 10 and 2 more | 10 | 0.05 | 900 | 8 | emulator data only, low |
| Poacher Dell | 2-4 | roamingPlaceholder | g38158: 356401 | Poacher Hill 10, Poacher Topi 10, Poacher Shelli 10, Poacher Unil 10, Poacher Willa 10, a heretic prophet 10 and 2 more | 10 | 0.05 | 900 | 8 | emulator data only, low |
| Poacher Topi | 2-4 | roamingPlaceholder | g38158: 356401 | Poacher Hill 10, Poacher Dell 10, Poacher Shelli 10, Poacher Unil 10, Poacher Willa 10, a heretic prophet 10 and 2 more | 10 | 0.05 | 900 | 8 | emulator data only, low |
| Poacher Shelli | 3-5 | roamingPlaceholder | g38158: 356401 | Poacher Hill 10, Poacher Dell 10, Poacher Topi 10, Poacher Unil 10, Poacher Willa 10, a heretic prophet 10 and 2 more | 10 | 0.05 | 900 | 8 | emulator data only, low |
| Poacher Unil | 2-4 | roamingPlaceholder | g38158: 356401 | Poacher Hill 10, Poacher Dell 10, Poacher Topi 10, Poacher Shelli 10, Poacher Willa 10, a heretic prophet 10 and 2 more | 10 | 0.05 | 900 | 8 | emulator data only, low |
| Poacher Willa | 3-5 | roamingPlaceholder | g38158: 356401 | Poacher Hill 10, Poacher Dell 10, Poacher Topi 10, Poacher Shelli 10, Poacher Unil 10, a heretic prophet 10 and 2 more | 10 | 0.05 | 900 | 8 | emulator data only, low |
| a heretic prophet | 3-5 | roamingPlaceholder | g38158: 356401 | Poacher Hill 10, Poacher Dell 10, Poacher Topi 10, Poacher Shelli 10, Poacher Unil 10, Poacher Willa 10 and 1 more | 20 | 0.09 | 900 | 8 | emulator data only, low |
| a large skunk | 2-2 | roamingPlaceholder | g38158: 356401 | Poacher Hill 10, Poacher Dell 10, Poacher Topi 10, Poacher Shelli 10, Poacher Unil 10, Poacher Willa 10 and 2 more | 20 | 0.09 | 900 | 8 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: tox/Ilanics_skeleton.lua:11 | kobold caster (38172) | ?, ?, ? | 0 |
| peq-quests: tox/Assistant_T-os.pl:4 | unresolved (38173) | 1630, 2137, -54 | 0 |
| peq-quests: tox/Assistant_T-os.pl:9 | unresolved (38173) | 1630, 2137, -54 | 0 |
| peq-quests: tox/Ilanics_skeleton.lua:8 | kobold caster (38172) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | oneWayRepop | despawns at the end and starts its respawn timer | 6 | 2848 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 5 | 2028 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 5 | 1292 | none | 1 |
| 8 | randomPath | picks a random waypoint and follows the list to it | 37 | 212 | none | 1 |
| 4 | oneWayRepop | despawns at the end and starts its respawn timer | 5 | 4314 | none | 1 |
| 5 | oneWayRepop | despawns at the end and starts its respawn timer | 4 | 4484 | 4 | 1 |
| 6 | patrol | reverses at each end | 4 | 847 | none | 1 |
| 7 | oneWayRepop | despawns at the end and starts its respawn timer | 9 | 2062 | none | 1 |

## Problems found

weightSum 16, floorMismatch 15, duplicatePoint 13. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
