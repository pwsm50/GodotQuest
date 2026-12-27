# Skyfire Mountains (`skyfire`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 252 | 238 |
| Path grids | 8 (885 waypoints) | 153 |
| Same place within 5 units | 6 | |
| Groups with several entries | 7 of 49 | |
| Linked pools | 1 | not in export |
| Points gated to a later expansion | 1 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 245, named 5, merchant 1, questNpc 1.

Respawn seconds in TAKP: 1200 (244), 30 (4), 780 (2), 172800 (1), 302400 ± 43200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Not verified against the local collision mesh: scene horizontal axes `-y, x` support 96 of 252 TAKP points. The next best convention supports 27. No game transform is recommended.

## Player roster check

[EQ Atlas](https://eqatlas.ca/skyfiremtns.html) (text 03/13/01, map 02/26/01). Listed types with no name match in either database: Martial Wurm, Mature Chromodrac, Gnasher. Listed notable NPCs with no match: Talendar, Zordakilicus Ragefire.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Warder Cecilia | 91037 | 65 | 3011, -3225, -148 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Jennus Lyklobar | 91007 | 61 | -422, 3965, -54 | 1 |
| Felia Goldenwing | 91081 | 45 | -328, 4194, 280; 86, -1370, -141; -3128, 3036, -168 and 1 more | 1 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a skycinder drake | mob | 91057 | 43-47 | 30 |
| a mature wurm | mob | 91033 | 43-47 | 28 |
| a bottomless devourer | mob | 91059 | 45-49 | 27 |
| a mature wyvern | mob | 91034 | 44-48 | 25 |
| an elder wyvern | mob | 91047 | 48-52 | 25 |
| a guardian wurm | mob | 91191 | 60-60 | 25 |
| a wyvern | mob | 91000 | 40-44 | 21 |
| a chromadrac | mob | 91039 | 41-45 | 20 |
| a wurm | mob | 91001 | 40-44 | 19 |
| an old wurm | mob | 91019 | 46-50 | 18 |
| a bottomless gnawer | mob | 91036 | 39-43 | 17 |
| a mature chromadrac | mob | 91010 | 45-49 | 15 |
| a skyash drake | mob | 91017 | 39-43 | 15 |
| an ancient wyvern | mob | 91008 | 60-60 | 13 |
| a skyfire drake | mob | 91038 | 47-51 | 12 |
| a bottomless feaster | mob | 91058 | 42-46 | 10 |
| a shadow drake | mob | 91003 | 49-49 | 4 |
| a wandering wurm | mob | 91004 | 47-47 | 4 |
| a wurm spirit | mob | 91011 | 44-46 | 4 |
| a lava walker | mob | 91099 | 48-52 | 4 |
| a soul devourer | mob | 91100 | 42-42 | 4 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Guardian of Felia | 44-48 | roamingPlaceholder | g91099: 351084, 351085, 351086 and 1 more | a shadow drake 12, a wandering wurm 12, a wurm spirit 12, Faerie of Dismay 12, Felia Goldenwing 3, a lava walker 12 and 2 more | 12 | 0.19 | 30 | 1 | partly corroborated, low |
| a shadow drake | 49-49 | roamingPlaceholder | g91099: 351084, 351085, 351086 and 1 more | Guardian of Felia 12, a wandering wurm 12, a wurm spirit 12, Faerie of Dismay 12, Felia Goldenwing 3, a lava walker 12 and 2 more | 12 | 0.19 | 30 | 1 | partly corroborated, low |
| a wandering wurm | 47-47 | roamingPlaceholder | g91099: 351084, 351085, 351086 and 1 more | Guardian of Felia 12, a shadow drake 12, a wurm spirit 12, Faerie of Dismay 12, Felia Goldenwing 3, a lava walker 12 and 2 more | 12 | 0.19 | 30 | 1 | partly corroborated, low |
| Jennus Lyklobar | 61-61 | fixed | g223388: 368295 |  | 100 | 0.4 | 172800 | 1 | partly corroborated, low |
| Eldrig the Old | 51-51 | linkedPool | g223444: 368300, 368316 | a wurm 12, a mature chromadrac 12, a skyash drake 12, a mature wurm 13, a chromadrac 13, a skycinder drake 13 and 1 more | 12 | 0.05 | 780 | 1 | partly corroborated, low |
| a wurm spirit | 44-46 | roamingPlaceholder | g91099: 351084, 351085, 351086 and 1 more | Guardian of Felia 12, a shadow drake 12, a wandering wurm 12, Faerie of Dismay 12, Felia Goldenwing 3, a lava walker 12 and 2 more | 12 | 0.19 | 30 | 1 | partly corroborated, low |
| Faerie of Dismay | 47-49 | roamingPlaceholder | g91099: 351084, 351085, 351086 and 1 more | Guardian of Felia 12, a shadow drake 12, a wandering wurm 12, a wurm spirit 12, Felia Goldenwing 3, a lava walker 12 and 2 more | 12 | 0.19 | 30 | 1 | partly corroborated, low |
| Felia Goldenwing | 45-45 | roamingPlaceholder | g91099: 351084, 351085, 351086 and 1 more | Guardian of Felia 12, a shadow drake 12, a wandering wurm 12, a wurm spirit 12, Faerie of Dismay 12, a lava walker 12 and 2 more | 3 | 0.05 | 30 | 1 | partly corroborated, low |
| Talendor | 60-60 | fixed | g214308: 364396 |  | 100 | 0.4 | 302400 ± 43200 | 2 | emulator data only, low |
| a lava walker | 48-52 | roamingPlaceholder | g91099: 351084, 351085, 351086 and 1 more | Guardian of Felia 12, a shadow drake 12, a wandering wurm 12, a wurm spirit 12, Faerie of Dismay 12, Felia Goldenwing 3 and 2 more | 12 | 0.19 | 30 | 1 | partly corroborated, low |
| a soul devourer | 42-42 | roamingPlaceholder | g91099: 351084, 351085, 351086 and 1 more | Guardian of Felia 12, a shadow drake 12, a wandering wurm 12, a wurm spirit 12, Faerie of Dismay 12, Felia Goldenwing 3 and 2 more | 12 | 0.19 | 30 | 1 | partly corroborated, low |
| Black Scar | 47-47 | roamingPlaceholder | g91099: 351084, 351085, 351086 and 1 more | Guardian of Felia 12, a shadow drake 12, a wandering wurm 12, a wurm spirit 12, Faerie of Dismay 12, Felia Goldenwing 3 and 2 more | 13 | 0.21 | 30 | 1 | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: skyfire/Warder_Cecilia.lua:13 | Zordak Ragefire (91005) | ?, ?, ? | 0 |
| takp-quests: skyfire/Zordak_Ragefire.lua:3 | Zordakalicus Ragefire (91006) | ?, ?, ? | 0 |
| peq-quests: skyfire/#Dragon_Trigger.pl:14 | unresolved (91097) | 921.7, 936.8, -172.7 | 0 |
| peq-quests: skyfire/Dry_Sapara.pl:8 | unresolved (91193) | 2696, 2377, -95 | 0 |
| peq-quests: skyfire/Warder_Cecilia.pl:18 | unresolved (91096) | ?, ?, ? | 0 |
| peq-quests: skyfire/Zordak_Ragefire.pl:8 | unresolved (91090) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 6 | random | picks any other waypoint | 66 | 996 | not checked | 42 |
| 5 | random | picks any other waypoint | 130 | 1803 | not checked | 59 |
| 3 | random | picks any other waypoint | 110 | 2337 | not checked | 67 |
| 7 | random | picks any other waypoint | 79 | 670 | not checked | 25 |
| 4 | random | picks any other waypoint | 98 | 1033 | not checked | 42 |
| 1 | random | picks any other waypoint | 279 | 1214 | not checked | 7 |
| 8 | random | picks any other waypoint | 83 | 309 | not checked | 5 |
| 2 | patrol | reverses at each end | 40 | 1709 | not checked | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
