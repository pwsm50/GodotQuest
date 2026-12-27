# Blackburrow (`blackburrow`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 123 | 119 |
| Path grids | 17 (315 waypoints) | 12 |
| Same place within 5 units | 94 | |
| Groups with several entries | 6 of 21 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 4 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 100, guard 11, animal 10, questNpc 1, invisibleTrigger 1.

Respawn seconds in TAKP: 600 ± 30 (103), 600 (9), 1200 (7), 230 (1), 1080 (1), 1500 (1), 1560 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 119 of 123 TAKP points. The next best convention supports 36. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

4 points are in water, 111 have geometry overhead, and 119 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/blackburrow) (original date not shown, page edited by its current maintainer Aug 16th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Gnoll Elite Guards, Splitpaw Refugee. Listed notable NPCs with no match: Trannix Darkpaw.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Blackburrow) zone page timer: 3:55. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 22:00, and warns that it is unreliable. TAKP's most common timer is 600 s. Notables with no match: Sabertooth Clan Necromancer, Sabertooth Overseer, Splitpaw Explorer, Splitpaw Sentry, Splitpaw Sharpshooter.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| an elite gnoll guard | 17022 | 11-13 | 52, -319, -20; 15, -338, -20; 254, 366, -124 and 8 more | - |
| an elite gnoll guard | 17112 | 11-13 | 196, 146, -56 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Scout Malityn | 17028 | 10 | -101, -51, -50 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a gnoll | mob | 17003, 17008 | 5-7 | 33 |
| a scrawny gnoll | mob | 17015 | 3-5 | 29 |
| a gnoll guardsman | mob | 17016, 17111 | 5-11 | 16 |
| a patrolling gnoll | mob | 17004 | 5-7 | 14 |
| a giant snake | animal | 17013 | 7-9 | 10 |
| a razorgill | mob | 17000 | 4-8 | 4 |
| a gnoll shaman | mob | 17002 | 7-11 | 4 |
| a gnoll commander | mob | 17037 | 13-15 | 4 |
| a burly gnoll | mob | 17033 | 7-9 | 3 |
| a gnoll pup | mob | 17014 | 1-1 | 2 |
| a grizzly bear | animal | 17001 | 9-11 | 1 |
| a gnoll scout | mob | 17007 | 2-4 | 1 |
| a brown bear | animal | 17011 | 3-5 | 1 |
| a gnoll courier | mob | 17030 | 30-30 | 1 |
| a gnoll brewer | mob | 17036 | 10-12 | 1 |
| a gnoll tactician | mob | 17038 | 13-15 | 1 |
| the gnoll high shaman | mob | 17042 | 13-13 | 1 |
| a giant plague rat | animal | 17109 | 13-15 | 1 |

## Do not render

Courier Spawner (17046, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a grizzly bear | 9-11 | roamingPlaceholder | g17109: 326026 | a gnoll shaman 15, a gnoll scout 15, a gnoll 20, a brown bear 5, a gnoll guardsman 15, a burly gnoll 15 and 2 more | 5 | 0.04 | 600 | 1 | emulator data only, low |
| a gnoll shaman | 7-11 | stationaryPlaceholder | g214593: 325923, 325949, 325975 | an elite gnoll guard 30, Refugee Splitpaw 15, Splitpaw Commander 25, a gnoll commander 20 | 16.67 | 0.42 | 600 ± 30 | - | emulator data only, low |
| a gnoll shaman | 7-11 | roamingPlaceholder | g17109: 326026 | a grizzly bear 5, a gnoll scout 15, a gnoll 20, a brown bear 5, a gnoll guardsman 15, a burly gnoll 15 and 2 more | 15 | 0.13 | 600 | 1 | emulator data only, low |
| a gnoll scout | 2-4 | roamingPlaceholder | g17109: 326026 | a grizzly bear 5, a gnoll shaman 15, a gnoll 20, a brown bear 5, a gnoll guardsman 15, a burly gnoll 15 and 2 more | 15 | 0.13 | 600 | 1 | emulator data only, low |
| a brown bear | 3-5 | roamingPlaceholder | g17109: 326026 | a grizzly bear 5, a gnoll shaman 15, a gnoll scout 15, a gnoll 20, a gnoll guardsman 15, a burly gnoll 15 and 2 more | 5 | 0.04 | 600 | 1 | emulator data only, low |
| an elite gnoll guard | 11-13 | stationaryPlaceholder | g214593: 325923, 325949, 325975 | a gnoll shaman 10, Refugee Splitpaw 15, Splitpaw Commander 25, a gnoll commander 20 | 50 | 1.26 | 600 ± 30 | - | emulator data only, low |
| an elite gnoll guard | 11-13 | fixed | g17022: 325924, 325926, 325933 and 4 more |  | 100 | 5.88 | 600 ± 30 | - | emulator data only, low |
| an elite gnoll guard | 11-13 | stationaryPlaceholder (later era) | g214594: 365110 | a gnoll 90, Lord Elgnub 5 | 5 | 0 | 230 | - | emulator data only, low |
| an elite gnoll guard | 11-13 | stationaryPlaceholder | g214596: 365111 | the gnoll high shaman 15, Socho Darkpaw 20, Mannan of the Sabertooth 5 | 80 | 0.67 | 1200 | - | emulator data only, low |
| Refugee Splitpaw | 13-15 | stationaryPlaceholder (later era) | g214593: 325923, 325949, 325975 | a gnoll shaman 10, an elite gnoll guard 30, Splitpaw Commander 25, a gnoll commander 20 | 15 | 0.38 | 600 ± 30 | - | emulator data only, low |
| Scout Malityn | 10-10 | fixed (later era) | g17028: 325986 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Lord Elgnub | 21-23 | stationaryPlaceholder (later era) | g214594: 365110 | a gnoll 90, an elite gnoll guard 5 | 5 | 0 | 230 | - | emulator data only, low |
| a burly gnoll | 7-9 | fixed | g17033: 325954, 325960 |  | 100 | 1.68 | 600 ± 30 | - | emulator data only, low |
| a burly gnoll | 7-9 | roamingPlaceholder | g17109: 326026 | a grizzly bear 5, a gnoll shaman 15, a gnoll scout 15, a gnoll 20, a brown bear 5, a gnoll guardsman 15 and 2 more | 15 | 0.13 | 600 | 1 | emulator data only, low |
| Splitpaw Commander | 13-15 | stationaryPlaceholder (later era) | g214593: 325923, 325949, 325975 | a gnoll shaman 10, an elite gnoll guard 30, Refugee Splitpaw 15, a gnoll commander 20 | 25 | 0.63 | 600 ± 30 | - | emulator data only, low |
| a gnoll brewer | 10-12 | roamingPlaceholder | g214591: 365108 | Master Brewer 5, a gnoll guardsman 85 | 10 | 0.08 | 1080 | 16 | emulator data only, low |
| a gnoll commander | 13-15 | stationaryPlaceholder | g214593: 325923, 325949, 325975 | a gnoll shaman 10, an elite gnoll guard 30, Refugee Splitpaw 15, Splitpaw Commander 25 | 33.33 | 0.84 | 600 ± 30 | - | emulator data only, low |
| a gnoll commander | 13-15 | fixed | g17037: 325925 |  | 100 | 0.84 | 600 ± 30 | - | emulator data only, low |
| the gnoll high shaman | 13-13 | stationaryPlaceholder | g214596: 365111 | an elite gnoll guard 60, Socho Darkpaw 20, Mannan of the Sabertooth 5 | 20 | 0.17 | 1200 | - | emulator data only, low |
| Socho Darkpaw | 13-15 | stationaryPlaceholder (later era) | g214596: 365111 | an elite gnoll guard 60, the gnoll high shaman 15, Mannan of the Sabertooth 5 | 20 | 0.17 | 1200 | - | emulator data only, low |
| Master Brewer | 13-15 | roamingPlaceholder | g214591: 365108 | a gnoll brewer 10, a gnoll guardsman 85 | 5 | 0.04 | 1080 | 16 | emulator data only, low |
| Mannan of the Sabertooth | 13-16 | stationaryPlaceholder (later era) | g214596: 365111 | an elite gnoll guard 60, the gnoll high shaman 15, Socho Darkpaw 20 | 5 | 0.04 | 1200 | - | emulator data only, low |
| Tranixx Darkpaw | 17-17 | roamingPlaceholder | g17109: 326026 | a grizzly bear 5, a gnoll shaman 15, a gnoll scout 15, a gnoll 20, a brown bear 5, a gnoll guardsman 15 and 2 more | 5 | 0.04 | 600 | 1 | emulator data only, low |
| a giant plague rat | 13-15 | roamingPlaceholder | g17109: 326026 | a grizzly bear 5, a gnoll shaman 15, a gnoll scout 15, a gnoll 20, a brown bear 5, a gnoll guardsman 15 and 2 more | 5 | 0.04 | 600 | 1 | emulator data only, low |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 2 | circular | after the last waypoint it goes to the first | 20 | 129 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 17 | 87 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 15 | 97 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 27 | 69 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 30 | 147 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 18 | 57 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 20 | 79 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 23 | 118 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 9 | 43 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 9 | 43 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 20 | 98 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 12 | 131 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 9 | 43 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 16 | 152 | none | 1 |
| 1 | patrol | reverses at each end | 18 | 175 | none | 1 |
| 16 | circular | after the last waypoint it goes to the first | 19 | 114 | none | 1 |
| 17 | oneWayRepop | despawns at the end and starts its respawn timer | 33 | 153 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
