# Clan Crushbone (`crushbone`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 101 | 103 |
| Path grids | 7 (174 waypoints) | 8 |
| Same place within 5 units | 95 | |
| Groups with several entries | 21 of 38 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 3 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 96, named 3, questNpc 1, guard 1.

Respawn seconds in TAKP: 600 ± 30 (99), 1200 (1), 3600 ± 30 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 101 of 101 TAKP points. The next best convention supports 27. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 43 have geometry overhead, and 101 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/crushbone) (original date not shown, page edited by its current maintainer Aug 18th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Emporer Crush. Listed notable NPCs with no match: Ambassador D'Vinn, Retion Brenclog.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Crushbone) zone page timer: 9:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 9:00, and warns that it is unreliable. TAKP's most common timer is 600 s. Notables with no match: Bloodgurgler, Bonefire, Chokehold, Marrowbane.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| royal guard | 58030 | 15 | 102, -30, 32 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Retlon Brenclog | 58017 | 16 | 274, -135, -26 | - |
| Kelynn | 58060 | 9 | 3, 387, -14 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| orc centurion | mob | 58009, 58061, 58062, 58064 | 3-9 | 62 |
| orc pawn | mob | 58001 | 1-1 | 42 |
| orc legionnaire | mob | 58036, 58063 | 8-12 | 35 |
| an elven slave | mob | 58049, 58052, 58053, 58054 | 1-3 | 9 |
| orc slaver | mob | 58029, 58065 | 5-12 | 6 |
| orc oracle | mob | 58038 | 12-14 | 4 |
| orc emissary | mob | 58041 | 11-15 | 3 |
| a dwarven smith | mob | 58018 | 3-5 | 2 |
| a dwarven slave | mob | 58050, 58056 | 3-3 | 2 |
| orc warlord | mob | 58002 | 14-16 | 1 |
| an elven priest | mob | 58019 | 5-5 | 1 |
| orc trainer | mob | 58035 | 9-13 | 1 |
| orc taskmaster | mob | 58040 | 12-14 | 1 |
| an orc thaumaturgist | mob | 58043 | 12-12 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| orc warlord | 14-16 | roamingPlaceholder | g58002: 328083 | orc emissary 75 | 25 | 0.26 | 600 ± 30 | 8 | emulator data only, low |
| Rondo Dunfire | 9-10 | stationaryPlaceholder | g214291: 361443 | orc slaver 16, an elven slave 17, an elven slave 17, an elven slave 17, an elven slave 17 | 16 | 0.16 | 600 ± 30 | - | emulator data only, low |
| Lord Darish | 14-14 | stationaryPlaceholder | g58028: 328073 | orc legionnaire 65 | 35 | 0.36 | 600 ± 30 | - | emulator data only, low |
| The Prophet | 17-18 | stationaryPlaceholder | g214287: 361412 | orc oracle 65 | 35 | 0.36 | 600 ± 30 | - | emulator data only, low |
| Emperor Crush | 18-18 | fixed | g58032: 328072 |  | 100 | 1.02 | 600 ± 30 | - | emulator data only, low |
| orc taskmaster | 12-14 | stationaryPlaceholder | g58040: 328033 | orc legionnaire 40, orc centurion 35 | 25 | 0.26 | 600 ± 30 | - | emulator data only, low |
| Orc Scoutsman | 12-12 | fixed (later era) | g58042: 328029 |  | 100 | 0 | 600 ± 30 | - | emulator data only, low |
| Orc Warden | 14-14 | fixed (later era) | g58047: 328030 |  | 100 | 0 | 600 ± 30 | - | emulator data only, low |
| Ambassador DVinn | 19-21 | stationaryPlaceholder | g214290: 361442 | orc centurion 75 | 25 | 0.26 | 600 ± 30 | - | emulator data only, low |
| Kelynn | 9-9 | stationaryPlaceholder | g222469: 328026 | an elven slave 20, an elven slave 20, an elven slave 20, an elven slave 20 | 20 | 0.2 | 600 ± 30 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| peq-quests: crushbone/player.lua:6 | Kelynn (58060) | 166.4, 153.3, 18.2 | 21 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 8 | patrol | reverses at each end | 17 | 70 | none | 1 |
| 5 | randomPath | picks a random waypoint and follows the list to it | 32 | 93 | none | 2 |
| 7 | randomPath | picks a random waypoint and follows the list to it | 23 | 28 | none | 1 |
| 4 | randomPath | picks a random waypoint and follows the list to it | 10 | 31 | none | 1 |
| 2 | randomPath | picks a random waypoint and follows the list to it | 15 | 35 | none | 1 |
| 1 | randomPath | picks a random waypoint and follows the list to it | 42 | 75 | none | 1 |
| 3 | randomPath | picks a random waypoint and follows the list to it | 35 | 74 | none | 1 |

## Problems found

weightSum 2. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
