# Kaesora (`kaesora`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 112 | 114 |
| Path grids | 45 (1223 waypoints) | 46 |
| Same place within 5 units | 72 | |
| Groups with several entries | 30 of 36 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 1 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 93, animal 18, named 1.

Respawn seconds in TAKP: 990 (110), 360 (1), 1440 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 112 of 112 TAKP points. The next best convention supports 22. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 112 have geometry overhead, and 112 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/kaesora.html) (text 05/27/01, map 12/20/00). Listed types with no name match in either database: Frenzied Spiders. Listed notable NPCs with no match: none.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| minion of Xalgoz | mob | 88075, 88120 | 31-35 | 34 |
| skeletal minion | mob | 88051, 88116 | 29-33 | 26 |
| spectral guardian | mob | 88027, 88114 | 31-35 | 23 |
| strathbone spider | animal | 88003 | 30-34 | 17 |
| briarweb spider | animal | 88008 | 32-36 | 13 |
| guardian of Xalgoz | mob | 88079, 88122, 88123 | 34-38 | 13 |
| strathbone healer | mob | 88006 | 30-30 | 11 |
| bristleweb spider | animal | 88023 | 28-32 | 10 |
| skeletal warder | mob | 88028 | 29-33 | 9 |
| skeletal guardian | mob | 88067, 88118 | 34-34 | 8 |
| ravener | mob | 88076 | 29-33 | 8 |
| warder of Xalgoz | mob | 88002 | 34-34 | 5 |
| a frenzied gnawer | mob | 88112 | 30-30 | 4 |
| famished ravener | mob | 88021 | 33-34 | 3 |
| spectral librarian | mob | 88000 | 35-35 | 1 |
| tortured librarian | mob | 88001 | 35-35 | 1 |
| gorged ravener | mob | 88004 | 33-33 | 1 |
| reaver of Xalgoz | mob | 88005 | 37-37 | 1 |
| frenzied strathbone | mob | 88007 | 36-36 | 1 |
| strathbone runelord | mob | 88009 | 37-37 | 1 |
| an iksar spectre | mob | 88011 | 33-36 | 1 |
| a tome keeper | mob | 88047 | 40-40 | 1 |
| enraged ravener | mob | 88080 | 36-36 | 1 |
| failed crypt raider | mob | 88092 | 34-34 | 1 |
| hungered ravener | mob | 88094 | 35-35 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| spectral librarian | 35-35 | roamingPlaceholder | g222715: 338152 | minion of Xalgoz 33, minion of Xalgoz 34 | 33 | 0.3 | 990 | 5 | partly corroborated, low |
| tortured librarian | 35-35 | roamingPlaceholder | g222716: 338151 | skeletal minion 17, minion of Xalgoz 17, skeletal minion 16, minion of Xalgoz 16 | 34 | 0.31 | 990 | 6 | partly corroborated, low |
| gorged ravener | 33-33 | roamingPlaceholder | g88094: 338145 | hungered ravener 33, skeletal minion 34 | 33 | 0.3 | 990 | 16 | emulator data only, low |
| reaver of Xalgoz | 37-37 | stationaryPlaceholder | g222719: 338136 | spectral guardian 40, spectral guardian 40 | 20 | 0.18 | 990 | - | partly corroborated, low |
| frenzied strathbone | 36-36 | stationaryPlaceholder | g222720: 338064 | strathbone spider 75 | 25 | 0.23 | 990 | - | partly corroborated, low |
| strathbone runelord | 37-37 | stationaryPlaceholder | g222722: 338118 | briarweb spider 70 | 30 | 0.27 | 990 | - | partly corroborated, low |
| Xalgoz | 40-40 | stationaryPlaceholder | g222726: 338095 | guardian of Xalgoz 25, guardian of Xalgoz 25, guardian of Xalgoz 25 | 25 | 0.23 | 1440 | - | partly corroborated, low |
| an iksar spectre | 33-36 | stationaryPlaceholder (later era) | g88047: 338172 | a tome keeper 50 | 50 | 0 | 360 | - | emulator data only, low |
| a tome keeper | 40-40 | stationaryPlaceholder (later era) | g88047: 338172 | an iksar spectre 50 | 50 | 0 | 360 | - | emulator data only, low |
| failed crypt raider | 34-34 | roamingPlaceholder | g88092: 338061 | spectral guardian 20, skeletal minion 20, spectral guardian 20, skeletal minion 20 | 20 | 0.18 | 990 | 7 | partly corroborated, low |
| hungered ravener | 35-35 | roamingPlaceholder | g88094: 338145 | gorged ravener 33, skeletal minion 34 | 33 | 0.3 | 990 | 16 | partly corroborated, low |
| a frenzied gnawer | 30-30 | roamingPlaceholder | g222706: 338072 | strathbone healer 75 | 25 | 0.23 | 990 | 3 | emulator data only, low |
| a frenzied gnawer | 30-30 | roamingPlaceholder | g88112: 338082, 338088, 338089 | famished ravener 80 | 20 | 0.54 | 990 | 30, 24, 32 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: kaesora/enraged_spectral_librarian.lua:11 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:12 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:14 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:15 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:16 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:18 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:19 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:20 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:21 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:23 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:24 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:25 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:26 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:27 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:29 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:30 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:31 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:32 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:33 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/enraged_spectral_librarian.lua:34 | a freed soul (88093) | ?, ?, ? | 0 |
| takp-quests: kaesora/spectral_librarian.lua:8 | enraged spectral librarian (88087) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:11 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:12 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:14 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:15 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:16 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:18 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:19 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:20 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:21 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:23 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:24 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:25 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:26 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:27 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:29 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:30 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:31 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:32 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:33 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/enraged_spectral_librarian.lua:34 | a freed soul (88093) | ?, ?, ? | 0 |
| peq-quests: kaesora/spectral_librarian.pl:24 | enraged spectral librarian (88087) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 7 | patrol | reverses at each end | 8 | 53 | none | 1 |
| 8 | patrol | reverses at each end | 5 | 38 | none | 1 |
| 23 | random | picks any other waypoint | 7 | 131 | none | 1 |
| 44 | patrol | reverses at each end | 61 | 85 | none | 1 |
| 45 | patrol | reverses at each end | 77 | 105 | none | 1 |
| 43 | patrol | reverses at each end | 19 | 56 | none | 1 |
| 41 | circular | after the last waypoint it goes to the first | 10 | 51 | none | 1 |
| 34 | random | picks any other waypoint | 5 | 22 | none | 1 |
| 22 | random | picks any other waypoint | 5 | 30 | none | 1 |
| 1 | patrol | reverses at each end | 13 | 50 | none | 1 |
| 3 | random | picks any other waypoint | 5 | 33 | none | 1 |
| 2 | patrol | reverses at each end | 14 | 113 | none | 1 |
| 39 | patrol | reverses at each end | 7 | 57 | none | 1 |
| 38 | patrol | reverses at each end | 8 | 44 | none | 1 |
| 37 | patrol | reverses at each end | 28 | 63 | none | 1 |
| 35 | patrol | reverses at each end | 51 | 83 | none | 1 |
| 42 | patrol | reverses at each end | 50 | 85 | none | 1 |
| 40 | patrol | reverses at each end | 64 | 62 | none | 1 |
| 36 | patrol | reverses at each end | 38 | 64 | none | 1 |
| 31 | patrol | reverses at each end | 22 | 107 | none | 1 |
| 30 | patrol | reverses at each end | 29 | 116 | none | 1 |
| 29 | patrol | reverses at each end | 26 | 113 | none | 1 |
| 28 | random | picks any other waypoint | 6 | 29 | none | 1 |
| 27 | patrol | reverses at each end | 26 | 141 | none | 1 |
| 26 | patrol | reverses at each end | 76 | 115 | none | 1 |
| 25 | patrol | reverses at each end | 82 | 115 | none | 1 |
| 24 | patrol | reverses at each end | 124 | 125 | none | 1 |
| 32 | random | picks any other waypoint | 7 | 26 | none | 1 |
| 33 | patrol | reverses at each end | 35 | 73 | none | 1 |
| 21 | patrol | reverses at each end | 15 | 110 | none | 1 |
| 20 | patrol | reverses at each end | 12 | 128 | none | 1 |
| 18 | patrol | reverses at each end | 6 | 51 | none | 1 |
| 19 | patrol | reverses at each end | 10 | 78 | none | 1 |
| 17 | patrol | reverses at each end | 11 | 65 | none | 1 |
| 16 | patrol | reverses at each end | 5 | 40 | none | 1 |
| 15 | patrol | reverses at each end | 9 | 34 | none | 1 |
| 13 | randomPath | picks a random waypoint and follows the list to it | 13 | 49 | none | 1 |
| 14 | randomPath | picks a random waypoint and follows the list to it | 13 | 49 | none | 1 |
| 6 | patrol | reverses at each end | 14 | 79 | none | 1 |
| 5 | patrol | reverses at each end | 19 | 79 | none | 1 |
| 10 | patrol | reverses at each end | 25 | 72 | none | 1 |
| 11 | patrol | reverses at each end | 11 | 79 | none | 1 |
| 9 | patrol | reverses at each end | 64 | 156 | none | 1 |
| 4 | randomPath | picks a random waypoint and follows the list to it | 41 | 97 | none | 1 |
| 12 | patrol | reverses at each end | 47 | 156 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
