# Kurn's Tower (`kurn`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 270 | 251 |
| Path grids | 85 (1394 waypoints) | 78 |
| Same place within 5 units | 170 | |
| Groups with several entries | 22 of 28 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 0 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 164, named 106.

Respawn seconds in TAKP: 880 (269), 3600 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 270 of 270 TAKP points. The next best convention supports 130. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 270 have geometry overhead, and 270 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/kurnstower.html) (text 12/20/00, map 12/20/00). Listed types with no name match in either database: Ice Bone Skeletons, Greater Scarbone Skeletons. Listed notable NPCs with no match: Skeleton Cook.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| greater skeleton | mob | 97001 | 11-13 | 98 |
| greater scalebone | mob | 97010 | 13-15 | 63 |
| scalebone skeleton | mob | 97008 | 7-9 | 45 |
| lesser icebone skeleton | mob | 97019 | 16-18 | 31 |
| lesser charbone skeleton | mob | 97028 | 17-19 | 10 |
| thick boned skeleton | mob | 97061 | 14-16 | 3 |
| undead crusader | mob | 97077 | 13-15 | 3 |
| fingered skeleton | mob | 97000 | 11-13 | 1 |
| a skeletal cook | mob | 97002 | 13-15 | 1 |
| an undead jester | mob | 97003 | 14-14 | 1 |
| an odd mole | mob | 97009 | 20-20 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| fingered skeleton | 11-13 | roamingPlaceholder | g222695: 339373 | Burynai excavator 10, thick boned skeleton 45, Burynai excavator 10, Burynai excavator 10, Burynai excavator 10 | 15 | 0.06 | 880 | 52 | partly corroborated, low |
| a skeletal cook | 13-15 | stationaryPlaceholder | g222211: 339245 | thick boned skeleton 80 | 20 | 0.07 | 880 | - | emulator data only, low |
| an undead jester | 14-14 | roamingPlaceholder | g222698: 339241 | lesser icebone skeleton 30, thick boned skeleton 50 | 20 | 0.07 | 880 | 62 | partly corroborated, low |
| Burynai Forager | 18-20 | roamingPlaceholder | g222699: 339365 | Burynai burrower 20, Burynai burrower 20, Burynai burrower 20, Burynai burrower 20 | 20 | 0.07 | 880 | 63 | partly corroborated, low |
| Bargynn | 20-20 | stationaryPlaceholder | g222703: 339255 | Burynai sapper 20, Burynai sapper 20, Burynai Sapper 20, Burynai sapper 20 | 20 | 0.07 | 880 | - | partly corroborated, low |
| Burynai excavator | 12-16 | roamingPlaceholder | g222690: 339203, 339209, 339210 and 18 more | greater skeleton 25, greater scalebone 25 | 50 | 3.89 | 880 | 43, 47, 50, 44 | emulator data only, low |
| Burynai excavator | 12-16 | fixed | g97055: 339204, 339205, 339206 and 75 more |  | 100 | 28.89 | 880 | 49, 76, 39, 38, 61, 81, 82, 75, 85, 74, 55, 71, 64, 66, 60, 53, 54, 51, 50, 46, 45, 36, 35 | emulator data only, low |
| Burynai excavator | 12-16 | roamingPlaceholder | g222689: 339211, 339407, 339428 | Burynai burrower 12, Burynai burrower 13, Burynai burrower 13, Burynai burrower 13 | 49 | 0.54 | 880 | 40, 37, 48 | emulator data only, low |
| Burynai excavator | 12-16 | roamingPlaceholder | g222691: 339226, 339250, 339378 | greater skeleton 14, scalebone skeleton 14, greater scalebone 14 | 58 | 0.64 | 880 | 69 | emulator data only, low |
| Burynai excavator | 12-16 | roamingPlaceholder | g222694: 339230, 339298, 339344 and 1 more | greater scalebone 25, lesser icebone skeleton 25 | 50 | 0.74 | 880 | 68 | emulator data only, low |
| Burynai excavator | 12-16 | roamingPlaceholder | g222697: 339253, 339297, 339318 and 3 more | lesser icebone skeleton 25, lesser charbone skeleton 25 | 50 | 1.11 | 880 | 57, 73, 70 | emulator data only, low |
| Burynai excavator | 12-16 | stationaryPlaceholder | g222686: 339275 | greater skeleton 25, scalebone skeleton 25, lesser icebone skeleton 25 | 25 | 0.09 | 880 | - | emulator data only, low |
| Burynai excavator | 12-16 | stationaryPlaceholder | g222701: 339301, 339324, 339325 and 1 more | Burynai sapper 12, Burynai sapper 13, Burynai Sapper 13, Burynai sapper 13 | 49 | 0.73 | 880 | - | emulator data only, low |
| Burynai excavator | 12-16 | roamingPlaceholder | g222696: 339340, 339368 | Burynai burrower 8, Burynai sapper 8, Burynai burrower 8, Burynai burrower 8, Burynai burrower 9, Burynai sapper 9 and 2 more | 32 | 0.24 | 880 | 72, 56 | emulator data only, low |
| Burynai excavator | 12-16 | roamingPlaceholder | g222695: 339373 | fingered skeleton 15, thick boned skeleton 45 | 40 | 0.15 | 880 | 52 | emulator data only, low |
| Burynai burrower | 10-12 | roamingPlaceholder | g222689: 339211, 339407, 339428 | Burynai excavator 12, Burynai excavator 12, Burynai excavator 12, Burynai excavator 13 | 51 | 0.57 | 880 | 40, 37, 48 | emulator data only, low |
| Burynai burrower | 10-12 | stationaryPlaceholder | g222692: 339219, 339343, 339388 | greater skeleton 25, greater scalebone 25 | 50 | 0.56 | 880 | - | emulator data only, low |
| Burynai burrower | 10-12 | fixed | g97058: 339225, 339338, 339348 and 2 more |  | 100 | 1.85 | 880 | - | emulator data only, low |
| Burynai burrower | 10-12 | roamingPlaceholder | g222696: 339340, 339368 | Burynai excavator 8, Burynai sapper 8, Burynai excavator 8, Burynai excavator 8, Burynai excavator 8, Burynai sapper 9 and 2 more | 33 | 0.24 | 880 | 72, 56 | emulator data only, low |
| Burynai burrower | 10-12 | roamingPlaceholder | g222699: 339365 | Burynai Forager 20 | 80 | 0.3 | 880 | 63 | emulator data only, low |
| thick boned skeleton | 14-16 | roamingPlaceholder | g222698: 339241 | an undead jester 20, lesser icebone skeleton 30 | 50 | 0.19 | 880 | 62 | partly corroborated, low |
| thick boned skeleton | 14-16 | stationaryPlaceholder | g222211: 339245 | a skeletal cook 20 | 80 | 0.3 | 880 | - | partly corroborated, low |
| thick boned skeleton | 14-16 | roamingPlaceholder | g222695: 339373 | fingered skeleton 15, Burynai excavator 10, Burynai excavator 10, Burynai excavator 10, Burynai excavator 10 | 45 | 0.17 | 880 | 52 | partly corroborated, low |
| Burynai sapper | 16-18 | roamingPlaceholder | g97068: 339215, 339238, 339244 and 6 more | Burynai Sapper 25 | 75 | 2.5 | 880 | 83, 77 | emulator data only, low |
| Burynai sapper | 16-18 | stationaryPlaceholder | g222703: 339255 | Bargynn 20, Burynai Sapper 20 | 60 | 0.22 | 880 | - | emulator data only, low |
| Burynai sapper | 16-18 | stationaryPlaceholder | g222701: 339301, 339324, 339325 and 1 more | Burynai excavator 12, Burynai excavator 12, Burynai excavator 12, Burynai excavator 13, Burynai Sapper 13 | 38 | 0.56 | 880 | - | emulator data only, low |
| Burynai sapper | 16-18 | roamingPlaceholder | g222696: 339340, 339368 | Burynai excavator 8, Burynai burrower 8, Burynai excavator 8, Burynai excavator 8, Burynai excavator 8, Burynai burrower 8 and 3 more | 26 | 0.19 | 880 | 72, 56 | emulator data only, low |
| Burynai sapper | 16-18 | roamingPlaceholder | g222700: 339352 | greater scalebone 50, Burynai Sapper 12 | 38 | 0.14 | 880 | 65 | emulator data only, low |
| undead crusader | 13-15 | roamingPlaceholder | g222704: 339359, 339366, 339444 | greater skeleton 30, greater scalebone 30, lesser icebone skeleton 30 | 10 | 0.11 | 880 | 19, 18, 26 | partly corroborated, low |
| Burynai Sapper | 16-18 | roamingPlaceholder | g97068: 339215, 339238, 339244 and 6 more | Burynai sapper 25, Burynai sapper 25, Burynai sapper 25 | 25 | 0.83 | 880 | 83, 77 | emulator data only, low |
| Burynai Sapper | 16-18 | stationaryPlaceholder | g222703: 339255 | Bargynn 20, Burynai sapper 20, Burynai sapper 20, Burynai sapper 20 | 20 | 0.07 | 880 | - | emulator data only, low |
| Burynai Sapper | 16-18 | stationaryPlaceholder | g222701: 339301, 339324, 339325 and 1 more | Burynai excavator 12, Burynai sapper 12, Burynai excavator 12, Burynai excavator 12, Burynai excavator 13, Burynai sapper 13 and 1 more | 13 | 0.19 | 880 | - | emulator data only, low |
| Burynai Sapper | 16-18 | roamingPlaceholder | g222696: 339340, 339368 | Burynai excavator 8, Burynai burrower 8, Burynai sapper 8, Burynai excavator 8, Burynai excavator 8, Burynai excavator 8 and 5 more | 9 | 0.07 | 880 | 72, 56 | emulator data only, low |
| Burynai Sapper | 16-18 | roamingPlaceholder | g222700: 339352 | greater scalebone 50, Burynai sapper 13, Burynai sapper 12, Burynai sapper 13 | 12 | 0.04 | 880 | 65 | emulator data only, low |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 34 | patrol | reverses at each end | 34 | 130 | none | 1 |
| 32 | patrol | reverses at each end | 42 | 214 | none | 1 |
| 41 | patrol | reverses at each end | 7 | 41 | none | 1 |
| 40 | patrol | reverses at each end | 13 | 153 | none | 1 |
| 43 | random | picks any other waypoint | 4 | 50 | none | 1 |
| 83 | random | picks any other waypoint | 5 | 83 | none | 1 |
| 49 | random | picks any other waypoint | 6 | 24 | none | 1 |
| 47 | patrol | reverses at each end | 18 | 114 | none | 1 |
| 76 | patrol | reverses at each end | 11 | 141 | none | 1 |
| 39 | patrol | reverses at each end | 8 | 34 | none | 1 |
| 38 | patrol | reverses at each end | 8 | 24 | none | 1 |
| 61 | patrol | reverses at each end | 8 | 33 | none | 1 |
| 80 | patrol | reverses at each end | 11 | 52 | none | 1 |
| 62 | patrol | reverses at each end | 13 | 195 | none | 1 |
| 78 | random | picks any other waypoint | 5 | 42 | none | 1 |
| 69 | random | picks any other waypoint | 7 | 33 | none | 1 |
| 57 | random | picks any other waypoint | 9 | 23 | none | 1 |
| 77 | patrol | reverses at each end | 9 | 87 | none | 1 |
| 5 | random | picks any other waypoint | 13 | 168 | none | 2 |
| 11 | patrol | reverses at each end | 48 | 136 | none | 1 |
| 28 | random | picks any other waypoint | 6 | 149 | none | 1 |
| 6 | random | picks any other waypoint | 20 | 94 | none | 1 |
| 2 | patrol | reverses at each end | 31 | 58 | none | 1 |
| 1 | patrol | reverses at each end | 17 | 134 | none | 1 |
| 8 | random | picks any other waypoint | 20 | 121 | none | 1 |
| 10 | random | picks any other waypoint | 22 | 56 | none | 1 |
| 3 | patrol | reverses at each end | 27 | 130 | none | 1 |
| 4 | patrol | reverses at each end | 63 | 272 | none | 1 |
| 81 | patrol | reverses at each end | 11 | 35 | none | 1 |
| 79 | patrol | reverses at each end | 11 | 58 | none | 1 |
| 82 | patrol | reverses at each end | 8 | 111 | none | 1 |
| 75 | patrol | reverses at each end | 7 | 119 | none | 1 |
| 84 | random | picks any other waypoint | 5 | 39 | none | 1 |
| 85 | patrol | reverses at each end | 5 | 114 | none | 1 |
| 29 | patrol | reverses at each end | 12 | 97 | none | 1 |
| 13 | patrol | reverses at each end | 36 | 160 | none | 1 |
| 74 | random | picks any other waypoint | 5 | 23 | none | 1 |
| 73 | patrol | reverses at each end | 31 | 56 | none | 1 |
| 9 | random | picks any other waypoint | 22 | 60 | none | 1 |
| 55 | patrol | reverses at each end | 12 | 77 | none | 1 |
| 71 | patrol | reverses at each end | 8 | 55 | none | 1 |
| 70 | random | picks any other waypoint | 10 | 23 | none | 1 |
| 72 | patrol | reverses at each end | 8 | 67 | none | 1 |
| 59 | patrol | reverses at each end | 16 | 54 | none | 1 |
| 68 | random | picks any other waypoint | 6 | 35 | none | 1 |
| 65 | patrol | reverses at each end | 8 | 39 | none | 1 |
| 64 | patrol | reverses at each end | 9 | 68 | none | 1 |
| 67 | patrol | reverses at each end | 20 | 189 | none | 1 |
| 66 | patrol | reverses at each end | 20 | 185 | none | 1 |
| 60 | random | picks any other waypoint | 7 | 56 | none | 1 |
| 7 | random | picks any other waypoint | 19 | 118 | none | 1 |
| 19 | patrol | reverses at each end | 27 | 80 | none | 1 |
| 16 | patrol | reverses at each end | 49 | 196 | none | 1 |
| 58 | patrol | reverses at each end | 16 | 57 | none | 1 |
| 63 | patrol | reverses at each end | 13 | 139 | none | 1 |
| 18 | patrol | reverses at each end | 14 | 93 | none | 1 |
| 56 | patrol | reverses at each end | 10 | 44 | none | 1 |
| 14 | patrol | reverses at each end | 23 | 221 | none | 1 |
| 53 | patrol | reverses at each end | 10 | 21 | none | 1 |
| 52 | patrol | reverses at each end | 13 | 156 | none | 1 |
| 54 | patrol | reverses at each end | 16 | 55 | none | 1 |
| 15 | patrol | reverses at each end | 19 | 225 | none | 1 |
| 17 | patrol | reverses at each end | 24 | 164 | none | 1 |
| 51 | patrol | reverses at each end | 11 | 45 | none | 1 |
| 50 | random | picks any other waypoint | 24 | 28 | none | 2 |
| 46 | patrol | reverses at each end | 10 | 46 | none | 1 |
| 45 | patrol | reverses at each end | 18 | 71 | none | 1 |
| 12 | patrol | reverses at each end | 54 | 63 | none | 1 |
| 37 | patrol | reverses at each end | 11 | 74 | none | 1 |
| 36 | patrol | reverses at each end | 18 | 120 | none | 1 |
| 35 | patrol | reverses at each end | 24 | 97 | none | 1 |
| 20 | random | picks any other waypoint | 10 | 63 | none | 1 |
| 21 | patrol | reverses at each end | 20 | 142 | none | 1 |
| 48 | patrol | reverses at each end | 9 | 135 | none | 1 |
| 44 | patrol | reverses at each end | 16 | 59 | none | 1 |
| 23 | patrol | reverses at each end | 11 | 51 | none | 1 |
| 22 | patrol | reverses at each end | 19 | 152 | none | 1 |
| 26 | patrol | reverses at each end | 19 | 51 | none | 1 |
| 25 | random | picks any other waypoint | 9 | 79 | none | 1 |
| 24 | random | picks any other waypoint | 5 | 134 | none | 1 |
| 42 | patrol | reverses at each end | 27 | 213 | none | 1 |
| 33 | patrol | reverses at each end | 37 | 130 | none | 1 |
| 30 | patrol | reverses at each end | 14 | 62 | none | 1 |
| 31 | patrol | reverses at each end | 11 | 94 | none | 1 |
| 27 | patrol | reverses at each end | 2 | 85 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
