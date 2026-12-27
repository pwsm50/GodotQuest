# Kedge Keep (`kedge`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Era: opened 1999-10-28 (low confidence). Disputed. One search extract says the zone opened on this date. Another calls the date a revamp, which would make Kedge Keep a launch zone. Confirm against a period patch note.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 113 | 111 |
| Path grids | 57 (972 waypoints) | 63 |
| Same place within 5 units | 56 | |
| Groups with several entries | 22 of 36 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 2 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 68, animal 39, named 6.

Respawn seconds in TAKP: 1200 (104), 1080 (4), 21600 (2), 28800 (1), 216000 ± 360 (1), 43200 ± 10800 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 56 of 113 TAKP points. The next best convention supports 17. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

113 points are in water, 111 have geometry overhead, and 113 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/kedgekeep.html) (text 07/16/00, map 07/17/00). Listed types with no name match in either database: Swirlspine Guardians. Listed notable NPCs with no match: none.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Kedge_Keep) zone page timer: 14:30. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 22:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| an emerald sailfin | mob | 64019 | 1-1 | 32 |
| a crimson sailfin | mob | 64017 | 1-1 | 31 |
| a cobalt sailfin | mob | 64028 | 1-1 | 31 |
| a shimmering sailfin | mob | 64075 | 5-5 | 28 |
| a cerulean sailfin | mob | 64018 | 1-1 | 26 |
| a stingtooth piranha | animal | 64005 | 35-37 | 19 |
| a gloomstalker mermaid | mob | 64064 | 38-46 | 11 |
| a cauldron shark | animal | 64025, 64081 | 34-42 | 10 |
| a cauldron hammerhead | mob | 64014 | 37-45 | 8 |
| tainted seahorse | mob | 64048 | 51-51 | 7 |
| a lancer swordfish | animal | 64000 | 28-32 | 6 |
| a stiletto tooth piranha | animal | 64040 | 38-40 | 6 |
| a gloomwater mermaid | mob | 64062 | 38-45 | 6 |
| a swirlspine seahorse | mob | 64049 | 49-51 | 5 |
| a spinereef seahorse | mob | 64055, 64103, 64104 | 39-45 | 5 |
| a stiletto fang piranha | animal | 64041 | 41-45 | 4 |
| a soothebrine seahorse | mob | 64080, 64106 | 39-44 | 4 |
| a squallsurge seahorse | mob | 64042 | 39-41 | 3 |
| aqua goblin prisoner | mob | 64083 | 8-12 | 3 |
| a piercer swordfish | animal | 64063 | 33-36 | 2 |
| an impaler swordfish | animal | 64101 | 38-42 | 2 |
| a ravenous stiletto fang | mob | 64109 | 44-46 | 2 |
| a seahorse patriarch | mob | 64003 | 47-47 | 1 |
| a fierce impaler | mob | 64020 | 42-42 | 1 |
| a mermaid | mob | 64054 | 38-38 | 1 |
| a bull shark | animal | 64085 | 35-36 | 1 |
| a frenzied bull shark | animal | 64091 | 32-32 | 1 |
| a golden haired mermaid | mob | 64096 | 40-40 | 1 |
| a ferocious hammerhead | mob | 64100 | 45-45 | 1 |
| a seahorse matriarch | mob | 64105 | 47-47 | 1 |
| a frenzied cauldron shark | animal | 64108 | 42-46 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Phinigel Autropos | 53-53 | fixed | g64001: 338827 |  | 100 | 0.9 | 43200 ± 10800 | 2 | partly corroborated, low |
| a seahorse patriarch | 47-47 | roamingPlaceholder | g222546: 338822 | a squallsurge seahorse 25, tainted seahorse 10, a spinereef seahorse 25, a soothebrine seahorse 20 | 22.22 | 0.2 | 1200 | 77 | partly corroborated, low |
| Estrella of gloomwater | 51-51 | fixed | g64013: 338809 |  | 100 | 0.9 | 216000 ± 360 | - | partly corroborated, low |
| a fierce impaler | 42-42 | roamingPlaceholder | g222159: 338842 | a piercer swordfish 75 | 25 | 0.23 | 1200 | 7 | partly corroborated, low |
| Nyrein the Beguiled | 52-52 | fixed (later era) | g64027: 338742 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Priestess Auraia | 52-52 | fixed (later era) | g64029: 338741 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Auraline | 50-50 | roamingPlaceholder (later era) | g64064: 338739, 338775, 338795 and 7 more | a gloomstalker mermaid 99 | 1 | 0.09 | 1200 | 98 | emulator data only, low |
| Auraline | 50-50 | stationaryPlaceholder (later era) | g64062: 338740, 338798, 338802 and 3 more | a gloomwater mermaid 95, Shellara Ebbhunter 4 | 1 | 0.05 | 1200 | - | emulator data only, low |
| a stiletto fang piranha | 41-45 | stationaryPlaceholder | g64041: 338828, 338829 | a stiletto tooth piranha 25 | 75 | 1.35 | 1200 | - | emulator data only, low |
| a stiletto fang piranha | 41-45 | stationaryPlaceholder | g225882: 338839, 338840 | a stiletto tooth piranha 45, a ravenous stiletto fang 10 | 45 | 0.81 | 1200 | - | emulator data only, low |
| a squallsurge seahorse | 39-41 | fixed | g64042: 338780, 338782 |  | 100 | 1.8 | 1200 | 3, 95 | emulator data only, low |
| a squallsurge seahorse | 39-41 | roamingPlaceholder | g222546: 338822 | a seahorse patriarch 20, tainted seahorse 10, a spinereef seahorse 25, a soothebrine seahorse 20 | 27.78 | 0.25 | 1200 | 77 | emulator data only, low |
| a mermaid | 38-38 | stationaryPlaceholder | g222479: 338735 | a stiletto tooth piranha 40, a golden haired mermaid 20 | 40 | 0.36 | 1200 | - | emulator data only, low |
| aqua goblin prisoner | 8-12 | stationaryPlaceholder | g222157: 338810, 338811, 338812 | a crimson sailfin 25, an emerald sailfin 25, a cobalt sailfin 25 | 25 | 0.68 | 1200 | - | emulator data only, low |
| Undertow | 49-49 | stationaryPlaceholder | g222158: 338793 | a swirlspine seahorse 70 | 30 | 0.27 | 28800 | - | emulator data only, low |
| Cauldronboil | 49-49 | roamingPlaceholder | g64089: 338767 | a cauldron hammerhead 33, a cauldron shark 33 | 34 | 0.31 | 21600 | 71 | partly corroborated, low |
| a frenzied bull shark | 32-32 | stationaryPlaceholder (later era) | g64085: 338743 | a bull shark 95 | 5 | 0.05 | 1200 | - | emulator data only, low |
| Shellara Ebbhunter | 46-46 | stationaryPlaceholder | g64062: 338740, 338798, 338802 and 3 more | Auraline 1, a gloomwater mermaid 95 | 4.04 | 0.22 | 1200 | - | partly corroborated, low |
| Cauldronbubble | 49-49 | roamingPlaceholder | g64094: 338744 | a cauldron hammerhead 33, a cauldron shark 33 | 34 | 0.31 | 21600 | 11 | partly corroborated, low |
| a golden haired mermaid | 40-40 | stationaryPlaceholder | g222479: 338735 | a stiletto tooth piranha 40, a mermaid 40 | 20 | 0.18 | 1200 | - | partly corroborated, low |
| a ferocious hammerhead | 45-45 | roamingPlaceholder | g222550: 338818 | a cauldron hammerhead 90 | 10 | 0.09 | 1200 | 78 | emulator data only, low |
| a seahorse matriarch | 47-47 | stationaryPlaceholder | g222370: 338783 | a spinereef seahorse 80 | 20 | 0.18 | 1200 | - | partly corroborated, low |
| Coralyn Kelpmaiden | 46-46 | stationaryPlaceholder | g222369: 338787 | a gloomstalker mermaid 80 | 20 | 0.18 | 1200 | - | partly corroborated, low |
| a frenzied cauldron shark | 42-46 | roamingPlaceholder | g222631: 338777 | a cauldron shark 80 | 20 | 0.18 | 1200 | 73 | partly corroborated, low |
| a ravenous stiletto fang | 44-46 | stationaryPlaceholder | g225882: 338839, 338840 | a stiletto tooth piranha 45, a stiletto fang piranha 45 | 10 | 0.18 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: kedge/a_swirlspine_seahorse.lua:3 | Swirlspine Guardian (64092) | 133, -22, -283 | 0 |
| takp-quests: kedge/tainted_seahorse.lua:2 | corrupted seahorse (64050) | ?, ?, ? | 0 |
| peq-quests: kedge/a_swirlspine_seahorse.lua:3 | Swirlspine Guardian (64092) | 133, -22, -283 | 0 |
| peq-quests: kedge/tainted_seahorse.lua:2 | corrupted seahorse (64050) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 17 | circular | after the last waypoint it goes to the first | 31 | 119 | 1, 3, 6, 7, 8, 9, 11, 12 and 7 more | 1 |
| 91 | circular | after the last waypoint it goes to the first | 9 | 103 | 3, 6, 8 | 1 |
| 102 | circular | after the last waypoint it goes to the first | 21 | 99 | 3, 5, 9, 11, 12, 13, 14, 16 and 2 more | 1 |
| 11 | circular | after the last waypoint it goes to the first | 32 | 55 | 1, 2, 3, 4, 5, 6, 7, 9 and 17 more | 1 |
| 69 | circular | after the last waypoint it goes to the first | 4 | 48 | none | 1 |
| 88 | circular | after the last waypoint it goes to the first | 9 | 114 | 1, 2, 3, 4, 5, 6, 7, 8 and 1 more | 1 |
| 87 | circular | after the last waypoint it goes to the first | 9 | 91 | 2, 3, 4, 5, 6, 7, 8, 9 | 1 |
| 85 | circular | after the last waypoint it goes to the first | 12 | 109 | 1, 2, 3, 4, 5, 6, 7, 8 and 4 more | 1 |
| 84 | circular | after the last waypoint it goes to the first | 10 | 90 | 1, 2, 3, 4, 5, 6, 7, 8 and 2 more | 1 |
| 86 | circular | after the last waypoint it goes to the first | 8 | 85 | 1, 2, 3, 4, 5, 6, 7, 8 | 1 |
| 83 | circular | after the last waypoint it goes to the first | 11 | 57 | 3, 5, 9 | 1 |
| 89 | patrol | reverses at each end | 13 | 278 | 2, 4, 8, 11 | 1 |
| 81 | circular | after the last waypoint it goes to the first | 4 | 59 | 1 | 1 |
| 82 | circular | after the last waypoint it goes to the first | 10 | 98 | 2, 3, 5 | 1 |
| 15 | circular | after the last waypoint it goes to the first | 27 | 160 | 4, 9, 11, 13, 15, 20, 24 | 1 |
| 12 | circular | after the last waypoint it goes to the first | 29 | 163 | 3, 8, 12, 14, 23, 29 | 1 |
| 99 | circular | after the last waypoint it goes to the first | 15 | 135 | 2, 4, 5, 7, 8, 9, 11, 13 | 1 |
| 14 | circular | after the last waypoint it goes to the first | 24 | 169 | 1, 2, 8, 10, 11, 18, 19, 20 and 2 more | 1 |
| 101 | circular | after the last waypoint it goes to the first | 7 | 140 | 1, 3, 6, 7 | 1 |
| 100 | circular | after the last waypoint it goes to the first | 18 | 142 | 2, 4, 9, 10, 14, 15 | 1 |
| 92 | circular | after the last waypoint it goes to the first | 12 | 75 | 6, 11, 12 | 1 |
| 103 | circular | after the last waypoint it goes to the first | 6 | 37 | 4 | 2 |
| 71 | random | picks any other waypoint | 12 | 59 | 1, 2, 3, 6, 7, 8, 9, 10 and 2 more | 4 |
| 96 | circular | after the last waypoint it goes to the first | 12 | 84 | 6, 7, 10 | 1 |
| 97 | circular | after the last waypoint it goes to the first | 13 | 81 | 6, 7 | 1 |
| 13 | circular | after the last waypoint it goes to the first | 31 | 143 | 1, 2, 3, 4, 5, 6, 10, 11 and 10 more | 1 |
| 98 | circular | after the last waypoint it goes to the first | 7 | 138 | 1, 2, 4, 7 | 1 |
| 104 | circular | after the last waypoint it goes to the first | 7 | 139 | 1, 2, 4, 5, 6, 7 | 1 |
| 73 | circular | after the last waypoint it goes to the first | 12 | 46 | 1, 2, 3, 4, 5, 6, 7, 12 | 1 |
| 90 | circular | after the last waypoint it goes to the first | 8 | 112 | 1, 2, 3, 4, 5, 6, 7, 8 | 1 |
| 4 | circular | after the last waypoint it goes to the first | 31 | 56 | 1, 2, 3, 4, 5, 6, 7, 8 and 23 more | 1 |
| 3 | circular | after the last waypoint it goes to the first | 29 | 58 | 1, 2, 3, 4, 5, 6, 7, 8 and 21 more | 1 |
| 95 | circular | after the last waypoint it goes to the first | 33 | 61 | 2, 4, 7, 10, 12, 15, 19, 21 and 6 more | 1 |
| 93 | patrol | reverses at each end | 6 | 34 | 2, 3, 5, 6 | 1 |
| 94 | circular | after the last waypoint it goes to the first | 23 | 77 | 3, 5, 6, 8, 10, 13, 16, 18 and 5 more | 1 |
| 75 | circular | after the last waypoint it goes to the first | 15 | 35 | none | 1 |
| 72 | circular | after the last waypoint it goes to the first | 13 | 46 | 2, 3, 4, 5, 9, 11, 12, 13 | 1 |
| 76 | circular | after the last waypoint it goes to the first | 8 | 37 | 3, 4, 5, 6, 7, 8 | 1 |
| 74 | circular | after the last waypoint it goes to the first | 6 | 62 | 1, 2, 3, 4, 5, 6 | 1 |
| 78 | circular | after the last waypoint it goes to the first | 9 | 101 | 2, 3, 4, 5, 6 | 1 |
| 80 | circular | after the last waypoint it goes to the first | 17 | 68 | 7, 14, 16, 17 | 1 |
| 77 | random | picks any other waypoint | 10 | 41 | 1, 2, 3, 4, 5, 6, 7, 8 and 2 more | 2 |
| 79 | circular | after the last waypoint it goes to the first | 14 | 49 | 10, 11 | 1 |
| 2 | circular | after the last waypoint it goes to the first | 27 | 155 | 1, 2, 3, 4, 5, 6, 7, 8 and 19 more | 1 |
| 70 | circular | after the last waypoint it goes to the first | 5 | 73 | 2, 3, 4, 5 | 1 |
| 64 | patrol | reverses at each end | 4 | 64 | 1, 2, 3, 4 | 1 |
| 66 | circular | after the last waypoint it goes to the first | 5 | 70 | 1, 2, 3, 4, 5 | 1 |
| 67 | circular | after the last waypoint it goes to the first | 6 | 57 | 1, 2, 3, 4, 5, 6 | 1 |
| 68 | circular | after the last waypoint it goes to the first | 8 | 54 | 1, 2, 3, 4, 5, 6, 7, 8 | 1 |
| 65 | circular | after the last waypoint it goes to the first | 5 | 85 | 1, 2, 3, 4, 5 | 1 |
| 10 | circular | after the last waypoint it goes to the first | 58 | 69 | 1, 2, 3, 7, 9, 10, 11, 12 and 31 more | 1 |
| 7 | circular | after the last waypoint it goes to the first | 19 | 58 | 1, 2, 3, 4, 5, 6, 7, 8 and 11 more | 1 |
| 9 | circular | after the last waypoint it goes to the first | 19 | 58 | 1, 2, 3, 4, 5, 6, 7, 8 and 11 more | 1 |
| 8 | circular | after the last waypoint it goes to the first | 29 | 60 | 1, 2, 3, 4, 5, 6, 7, 8 and 21 more | 1 |
| 5 | circular | after the last waypoint it goes to the first | 28 | 60 | 1, 2, 3, 4, 5, 6, 7, 8 and 20 more | 1 |
| 6 | circular | after the last waypoint it goes to the first | 84 | 58 | 1, 3, 4, 5, 6, 7, 9, 10 and 58 more | 1 |
| 1 | circular | after the last waypoint it goes to the first | 38 | 60 | 1, 4, 5, 6, 7, 8, 9, 10 and 19 more | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
