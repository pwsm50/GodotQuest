# Gorge of King Xorbb (`beholder`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 44 | 45 |
| Path grids | 32 (796 waypoints) | 28 |
| Same place within 5 units | 14 | |
| Groups with several entries | 11 of 13 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 3 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 42, questNpc 1, named 1.

Respawn seconds in TAKP: 360 (40), 1200 (2), 3480 (1), 25200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 43 of 44 TAKP points. The next best convention supports 6. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 0 have geometry overhead, and 2 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/gxorbb.html) (text 09/17/00, map 09/23/99). Listed types with no name match in either database: none. Listed notable NPCs with no match: Lord Syrtil, Lord Soptyver, Brahm.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Gorge_of_King_Xorbb) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:00, and warns that it is unreliable. TAKP's most common timer is 360 s.

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Diggs Duggun | 16013 | 61 | 1262, -544, 5 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a goblin lookout | mob | 16003, 16014 | 6-8 | 37 |
| an evil eye | mob | 16000, 16001, 16010, 16024 | 17-19 | 34 |
| a chasm minotaur | mob | 16002, 16019 | 18-20 | 34 |
| a gorge minotaur | mob | 16008, 16018 | 14-16 | 34 |
| a muddite elder | mob | 16006, 16011 | 14-16 | 32 |
| a muddite minor | mob | 16007, 16012 | 10-12 | 32 |
| a goblin sentry | mob | 16004, 16027 | 8-10 | 31 |
| a goblin veteran | mob | 16005, 16044 | 9-11 | 13 |
| a muddite recordkeeper | mob | 16016 | 10-12 | 1 |
| a goblin alchemist | mob | 16040 | 16-16 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Lord Syrkl | 20-22 | stationaryPlaceholder | g16024: 325904 | an evil eye 50, an evil eye 50 | 50 | 1.22 | 360 | - | emulator data only, low |
| Diggs Duggun | 61-61 | fixed (later era) | g16013: 325879 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Brahhm | 14-14 | roamingPlaceholder | g16018: 325884, 325890, 325896 and 5 more | an evil eye 1, an evil eye 10, a chasm minotaur 14, a goblin lookout 5, a goblin sentry 5, a goblin veteran 1 and 13 more | 1 | 0.2 | 360 | 22, 8, 26, 1, 23, 20, 28, 27 | emulator data only, low |
| Lord Soptyvr | 30-30 | fixed (later era) | g16031: 325880 |  | 100 | 0 | 25200 | - | emulator data only, low |
| Lord Sviir | 20-22 | stationaryPlaceholder | g16029: 325903 | an evil eye 50, an evil eye 50 | 50 | 1.22 | 360 | - | partly corroborated, low |
| Qlei | 18-18 | roamingPlaceholder | g16006: 325877, 325888, 325892 and 4 more | an evil eye 1, an evil eye 10, a chasm minotaur 10, a goblin lookout 2, a goblin sentry 1, a muddite elder 20 and 10 more | 1 | 0.17 | 360 | 14, 18, 25, 11, 17, 15, 6 | partly corroborated, low |
| King Xorbb | 25-25 | roamingPlaceholder | g225242: 325882, 325886, 325908 and 1 more | an evil eye 1, an evil eye 11, a chasm minotaur 10, a goblin lookout 2, a goblin sentry 1, a muddite elder 25 and 10 more | 1 | 0.1 | 360 | 24, 19, 16, 10 | partly corroborated, low |
| Spinflint | 12-12 | roamingPlaceholder | g16007: 325887, 325891, 325900 and 4 more | an evil eye 1, an evil eye 10, a chasm minotaur 10, a goblin lookout 2, a goblin sentry 1, a muddite elder 20 and 10 more | 1 | 0.17 | 360 | 31, 30, 12, 7, 2, 3, 13 | partly corroborated, low |
| a goblin alchemist | 16-16 | roamingPlaceholder | g16014: 325875 | a goblin lookout 30, a goblin sentry 30, a goblin veteran 30, a goblin lookout 30, a goblin sentry 30, a goblin veteran 30 | 10 | 0.24 | 3480 | 32 | partly corroborated, low |
| Yymp the Infernal | 16-16 | roamingPlaceholder | g16018: 325884, 325890, 325896 and 5 more | an evil eye 1, an evil eye 10, a chasm minotaur 14, a goblin lookout 5, a goblin sentry 5, a goblin veteran 1 and 14 more | 1 | 0.2 | 360 | 22, 8, 26, 1, 23, 20, 28, 27 | partly corroborated, low |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 32 | circular | after the last waypoint it goes to the first | 39 | 365 | none | 1 |
| 14 | patrol | reverses at each end | 28 | 283 | none | 1 |
| 21 | patrol | reverses at each end | 11 | 294 | none | 1 |
| 24 | patrol | reverses at each end | 20 | 401 | none | 1 |
| 22 | patrol | reverses at each end | 38 | 308 | none | 1 |
| 9 | patrol | reverses at each end | 6 | 178 | none | 1 |
| 19 | patrol | reverses at each end | 40 | 359 | none | 1 |
| 31 | circular | after the last waypoint it goes to the first | 65 | 347 | none | 1 |
| 18 | patrol | reverses at each end | 11 | 197 | none | 1 |
| 5 | patrol | reverses at each end | 5 | 216 | none | 2 |
| 8 | patrol | reverses at each end | 28 | 247 | none | 1 |
| 30 | patrol | reverses at each end | 29 | 446 | none | 1 |
| 25 | patrol | reverses at each end | 13 | 162 | none | 1 |
| 4 | patrol | reverses at each end | 4 | 244 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 51 | 396 | none | 1 |
| 11 | patrol | reverses at each end | 27 | 371 | none | 1 |
| 26 | patrol | reverses at each end | 21 | 202 | none | 1 |
| 1 | patrol | reverses at each end | 18 | 365 | none | 1 |
| 17 | patrol | reverses at each end | 31 | 680 | none | 1 |
| 15 | patrol | reverses at each end | 11 | 342 | none | 1 |
| 12 | patrol | reverses at each end | 17 | 242 | none | 1 |
| 23 | patrol | reverses at each end | 11 | 233 | none | 1 |
| 20 | patrol | reverses at each end | 25 | 370 | none | 1 |
| 28 | patrol | reverses at each end | 31 | 294 | none | 1 |
| 16 | patrol | reverses at each end | 33 | 359 | none | 1 |
| 7 | patrol | reverses at each end | 24 | 206 | none | 1 |
| 27 | patrol | reverses at each end | 39 | 237 | none | 1 |
| 2 | patrol | reverses at each end | 25 | 382 | none | 1 |
| 10 | patrol | reverses at each end | 22 | 707 | none | 1 |
| 3 | patrol | reverses at each end | 18 | 241 | none | 1 |
| 6 | patrol | reverses at each end | 24 | 370 | none | 1 |
| 13 | patrol | reverses at each end | 31 | 281 | none | 1 |

## Problems found

weightSum 15, impossibleCoordinate 1, floorMismatch 1, offMesh 3. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
