# Estate of Unrest (`unrest`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 124 | 121 |
| Path grids | 20 (855 waypoints) | 37 |
| Same place within 5 units | 77 | |
| Groups with several entries | 27 of 39 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 8 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 84, animal 36, questNpc 2, named 1, invisibleTrigger 1.

Respawn seconds in TAKP: 960 (87), 360 (36), 3210 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 124 of 124 TAKP points. The next best convention supports 89. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

2 points are in water, 91 have geometry overhead, and 95 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/unrest.html) (text 09/05/01, map 02/19/01). Listed types with no name match in either database: Dry Bones Skeletons. Listed notable NPCs with no match: Shadowpincer (?), Khrix's Abomination.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Estate_of_Unrest) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 22:00, and warns that it is unreliable. TAKP's most common timer is 960 s.

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Serra | 63029 | 1 | 688, -282, 3 | - |
| Khrix Fritchoff | 63082 | 35 | 595, 61, 18 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a ghoul | mob | 63011 | 13-17 | 62 |
| a death beetle | animal | 63021 | 10-12 | 36 |
| a jack o lantern | mob | 63023 | 12-14 | 35 |
| tormented dead | mob | 63032, 63095 | 10-14 | 35 |
| a greater skeleton | mob | 63055 | 11-13 | 35 |
| a werebat | mob | 63085 | 24-28 | 35 |
| a barbed bone skeleton | mob | 63030 | 24-26 | 33 |
| a large wisp | mob | 63112 | 13-15 | 33 |
| a skeletal monk | mob | 63039 | 23-25 | 31 |
| dark boned skeleton | mob | 63046 | 15-19 | 24 |
| a lurking mummy | mob | 63058 | 18-20 | 24 |
| a festering hag | mob | 63074 | 28-30 | 24 |
| a dry bone skeleton | mob | 63009 | 20-22 | 22 |
| a carrion ghoul | mob | 63048 | 22-24 | 22 |
| a greater dark bone | mob | 63035 | 26-29 | 21 |
| mortuary fungus | mob | 63068 | 26-28 | 6 |
| a dark terror | mob | 63113 | 29-33 | 6 |
| a crazed ghoul | mob | 63002 | 25-26 | 3 |
| a tentacle terror | mob | 63043 | 29-31 | 3 |
| zombie of an Unrest noble | mob | 63001, 63079 | 24-26 | 2 |
| a dusty werebat | mob | 63089 | 28-28 | 2 |
| reclusive ghoul magi | mob | 63000 | 23-23 | 1 |
| an undead knight of Unrest | mob | 63003 | 28-28 | 1 |
| an undead barkeep | mob | 63010 | 25-25 | 1 |
| an undead brewer | mob | 63017 | 18-18 | 1 |
| a gnomish spelunker | mob | 63028 | 20-20 | 1 |
| a priest of najena | mob | 63052 | 29-31 | 1 |
| a reanimated hand | mob | 63075 | 21-21 | 1 |
| reclusive ghoul magus | mob | 63086 | 23-23 | 1 |
| lesser blade fiend | mob | 63092 | 15-20 | 1 |

## Do not render

a herald of mischief (63093, race 127, body type 11).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| reclusive ghoul magi | 23-23 | stationaryPlaceholder | g222228: 357358 | a skeletal monk 70, reclusive ghoul magus 30 | 30 | 0.26 | 960 | - | emulator data only, low |
| zombie of an Unrest noble | 24-26 | stationaryPlaceholder | g63079: 357356, 357357 | a dry bone skeleton 15, a carrion ghoul 25 | 60 | 1.03 | 960 | - | emulator data only, low |
| a crazed ghoul | 25-26 | fixed (later era) | g63002: 357470, 357472 |  | 100 | 0 | 960 | - | emulator data only, low |
| a crazed ghoul | 25-26 | stationaryPlaceholder (later era) | g224011: 357471 | a ghoul 50 | 50 | 0 | 960 | - | emulator data only, low |
| an undead knight of Unrest | 28-28 | stationaryPlaceholder | g222226: 357415 | a barbed bone skeleton 15, a greater dark bone 20, a festering hag 15, a werebat 15 | 35 | 0.3 | 960 | - | emulator data only, low |
| an undead barkeep | 25-25 | stationaryPlaceholder | g222223: 357425 | a barbed bone skeleton 32, a werebat 33 | 35 | 0.3 | 960 | - | emulator data only, low |
| a tentacle terror | 29-31 | stationaryPlaceholder | g448159: 357394 | a festering hag 25 | 75 | 0.65 | 960 | - | emulator data only, low |
| a tentacle terror | 29-31 | fixed | g63043: 357395 |  | 100 | 0.86 | 960 | - | emulator data only, low |
| a tentacle terror | 29-31 | roamingPlaceholder | g448158: 357446 | a barbed bone skeleton 12, a greater dark bone 12, mortuary fungus 12, a festering hag 13, a werebat 13, a dusty werebat 13 and 1 more | 13.79 | 0.12 | 960 | 19 | emulator data only, low |
| Torklar Battlemaster | 20-20 | fixed (later era) | g63045: 357374 |  | 100 | 0 | 960 | - | partly corroborated, low |
| a priest of najena | 29-31 | stationaryPlaceholder (later era) | g222227: 357353 | a ghoul 90 | 10 | 0 | 3210 | - | partly corroborated, low |
| Garanel Rucksif | 35-35 | stationaryPlaceholder | g63062: 357393 | a festering hag 65 | 35 | 0.3 | 960 | - | partly corroborated, low |
| a reanimated hand | 21-21 | stationaryPlaceholder | g222224: 357420 | a dry bone skeleton 20, a barbed bone skeleton 15, a skeletal monk 15, a carrion ghoul 15 | 35 | 0.3 | 960 | - | emulator data only, low |
| reclusive ghoul magus | 23-23 | stationaryPlaceholder (later era) | g222228: 357358 | reclusive ghoul magi 30, a skeletal monk 70 | 23.08 | 0.2 | 960 | - | emulator data only, low |
| a dusty werebat | 28-28 | stationaryPlaceholder (later era) | g63089: 357411 | a werebat 100 | 100 | 0.86 | 960 | - | emulator data only, low |
| a dusty werebat | 28-28 | roamingPlaceholder (later era) | g448158: 357446 | a barbed bone skeleton 12, a greater dark bone 12, a tentacle terror 12, mortuary fungus 12, a festering hag 13, a werebat 13 and 1 more | 13 | 0.11 | 960 | 19 | emulator data only, low |
| lesser blade fiend | 15-20 | roamingPlaceholder | g222567: 357441 | a ghoul 32, dark boned skeleton 32, a lurking mummy 33 | 3 | 0.03 | 960 | 17 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: unrest/Khrix_Fritchoff.lua:14 | Khrixs Abomination (63111) | 60, 622, 20 | 0 |
| peq-quests: unrest/Casper.pl:7 | unresolved (63103) | -65, 703, 11.7 | 0 |
| peq-quests: unrest/Evilerer_Brain_Eater.pl:7 | unresolved (63106) | -274, 502, 15.1 | 0 |
| peq-quests: unrest/Eviler_Brain_Eater.pl:7 | unresolved (63105) | -75, 700, 55.1 | 0 |
| peq-quests: unrest/Evil_Brain_Eater.pl:7 | unresolved (63104) | 65, 531, 19.1 | 0 |
| peq-quests: unrest/Halloween_Trigger.pl:2 | unresolved (63099) | -281, 696, 20.8 | 0 |
| peq-quests: unrest/Halloween_Trigger.pl:6 | unresolved (63098) | -1, 75, 3.1 | 0 |
| peq-quests: unrest/Imp-ossible.pl:7 | unresolved (63101) | 17, 579, 3.1 | 0 |
| peq-quests: unrest/Jack_o_Lantern.pl:12 | unresolved (63100) | 206, 850, 3.1 | 0 |
| peq-quests: unrest/Khrix_Fritchoff.lua:16 | Khrixs Abomination (63111) | 60, 622, 20 | 0 |
| peq-quests: unrest/Not_So_Evil_Brain_Eater.pl:7 | unresolved (63107) | 1, 151, 3.1 | 0 |
| peq-quests: unrest/Super_Ghoul_of_Unlimited_Power.pl:7 | unresolved (63108) | 33, 384, 3.1 | 0 |
| peq-quests: unrest/Werewolf_of_DOOOOOOOM.pl:7 | unresolved (63102) | 68, 493, 5.1 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 9 | random | picks any other waypoint | 175 | 371 | none | 11 |
| 5 | randomPath | picks a random waypoint and follows the list to it | 9 | 41 | none | 1 |
| 2 | random | picks any other waypoint | 82 | 68 | 6 | 1 |
| 7 | random | picks any other waypoint | 75 | 404 | none | 1 |
| 3 | random | picks any other waypoint | 64 | 69 | none | 2 |
| 8 | random | picks any other waypoint | 50 | 237 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 26 | 387 | none | 1 |
| 24 | random | picks any other waypoint | 28 | 85 | none | 2 |
| 4 | random | picks any other waypoint | 135 | 254 | none | 6 |
| 6 | random | picks any other waypoint | 11 | 26 | none | 1 |
| 23 | randomPath | picks a random waypoint and follows the list to it | 22 | 66 | none | 1 |
| 20 | circular | after the last waypoint it goes to the first | 4 | 52 | none | 1 |
| 21 | random | picks any other waypoint | 9 | 70 | none | 1 |
| 22 | randomPath | picks a random waypoint and follows the list to it | 13 | 38 | none | 1 |
| 16 | randomPath | picks a random waypoint and follows the list to it | 26 | 44 | none | 1 |
| 18 | randomPath | picks a random waypoint and follows the list to it | 9 | 30 | none | 3 |
| 17 | randomPath | picks a random waypoint and follows the list to it | 23 | 45 | none | 1 |
| 25 | random | picks any other waypoint | 40 | 68 | none | 3 |
| 19 | randomPath | picks a random waypoint and follows the list to it | 28 | 46 | none | 1 |
| 26 | randomPath | picks a random waypoint and follows the list to it | 26 | 44 | none | 1 |

## Problems found

weightSum 4, floorMismatch 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
