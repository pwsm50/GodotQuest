# Plane of Hate (`hateplane`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Era: opened 1999-10-31, revamped 2001-03-14 (medium confidence). Patch message dated 1999-11-03, opening four days earlier. Revamp date from the Firionia Vie Project wiki, supported by the Project 1999 timeline (March 2001), both as search extracts.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 389 | 211 |
| Path grids | 53 (1323 waypoints) | 47 |
| Same place within 5 units | 117 | |
| Groups with several entries | 39 of 73 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 14 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 270, named 72, invisibleTrigger 28, animal 19.

Respawn seconds in TAKP: 43200 (336), 1200 (23), 2700 (12), 259200 ± 21600 (12), 1800 (3), 604800 ± 21600 (2), 86400 ± 3600 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 388 of 389 TAKP points. The next best convention supports 292. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 389 have geometry overhead, and 389 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

No EQ Atlas page was found.

[EQL Wiki](https://eqlwiki.com/Plane_of_Hate) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 8:00:00, and warns that it is unreliable. TAKP's most common timer is 43200 s.

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a spite golem | mob | 76014, 76393 | 51-51 | 57 |
| a forsaken revenant | mob | 76004, 76005 | 49-51 | 52 |
| an ire ghast | mob | 76384 | 49-51 | 47 |
| a scorn banshee | mob | 76302 | 49-51 | 41 |
| an Agent of Innoruuk | mob | 76383 | 53-55 | 40 |
| a revultant rat | animal | 76012 | 49-49 | 38 |
| an abhorrent | mob | 76001 | 49-49 | 37 |
| a loathling lich | mob | 76040 | 51-51 | 34 |
| a kiraikuei | mob | 76193 | 48-52 | 33 |
| a Knight of Innoruuk | mob | 76021 | 51-55 | 30 |
| a Champion of Innoruuk | mob | 76087 | 54-56 | 29 |
| a Disciple of Innoruuk | mob | 76215 | 54-56 | 26 |
| a Sage of Innoruuk | mob | 76346 | 53-56 | 26 |
| an ashenbone drake | mob | 76002 | 51-51 | 18 |
| an elite dragoon | mob | 76025 | 55-56 | 11 |
| a haunted chest | mob | 76170 | 48-52 | 9 |
| a Greenblood Emissary | mob | 76036 | 54-56 | 3 |
| an Elite Dragoon | mob | 76000 | 55-55 | 1 |
| an Evangelist of Hate | mob | 76026 | 56-56 | 1 |
| a Seeker of the Dark Truth | mob | 76028 | 55-55 | 1 |
| a Heretic of Odus | mob | 76029 | 54-54 | 1 |
| a Steel Warrior | mob | 76030 | 55-55 | 1 |
| a Dismal Rager | mob | 76031 | 54-54 | 1 |
| a Greenmist Diplomat | mob | 76032 | 55-55 | 1 |
| a Nightkeep Warder | mob | 76033 | 54-54 | 1 |
| a Craknek Emissary | mob | 76035 | 56-56 | 1 |
| a Kotiz Ambassador | mob | 76037 | 54-54 | 1 |
| a Basher captain | mob | 76055 | 54-54 | 1 |
| a Minister of Bertoxxulous | mob | 76062 | 54-54 | 1 |

## Do not render

A blood (76046, race 127, body type 67), ShowEQ Users Are Lame (76048, race 127, body type 67), Little eggs of evil (76049, race 127, body type 67), Innoruuk`s Advisor (76050, race 127, body type 66), Filled (76053, race 127, body type 67), You would (76058, race 127, body type 67), A wise (76061, race 127, body type 67), You really (76389, race 127, body type 67), The stench (76390, race 127, body type 67), Suddenly (76391, race 127, body type 67).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Innoruuk | 55-70 | fixed (later era) | g76385: 365159 |  | 100 | 0 | 604800 ± 21600 | - | emulator data only, low |
| Innoruuk | 55-70 | fixed | g448131: 11448686 |  | 100 | 0.27 | 604800 ± 21600 | 102 | emulator data only, low |
| Maestro of Rancor | 53-56 | fixed | g76011: 363632 |  | 100 | 0.27 | 43200 | - | emulator data only, low |
| Corrupter of Life | 60-60 | fixed (later era) | g76015: 363630 |  | 100 | 0 | 86400 ± 3600 | - | emulator data only, low |
| Lord of Loathing | 56-56 | stationaryPlaceholder (later era) | g76326: 363940, 363941, 363944 and 7 more | Mistress of Scorn 10, Coercer T`vala 10, Ashenbone Broodmaster 10, Lord of Ire 10, Magi P`tasa 10, Avatar of Abhorrence 10 and 3 more | 10 | 0 | 259200 ± 21600 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | stationaryPlaceholder | g222572: 363637, 363638, 363642 and 1 more | a spite golem 50 | 50 | 0.53 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g76040: 363668, 363719, 363720 and 6 more | an abhorrent 10, a forsaken revenant 10, a forsaken revenant 10, a revultant rat 10, a spite golem 10, a loathling lich 10 and 3 more | 10 | 0.24 | 43200 | 69, 66, 68, 72, 74, 70, 71, 67, 73 | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222594: 363669, 363781, 363826 and 2 more | a revultant rat 25, an ire ghast 25, a spite golem 25 | 25 | 0.33 | 43200 | 63, 61, 64, 75, 65 | emulator data only, low |
| Cleric of Innoruuk | 49-51 | fixed | g76039: 363670, 363700, 363714 and 9 more |  | 100 | 3.2 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222610: 363687 | a forsaken revenant 10, a forsaken revenant 10, a revultant rat 20, a spite golem 40 | 20 | 0.05 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222583: 363708, 363839 | a spite golem 50 | 50 | 0.27 | 43200 | 49, 60 | emulator data only, low |
| Cleric of Innoruuk | 49-51 | stationaryPlaceholder | g76014: 363715, 363747, 363766 and 2 more | an abhorrent 12, a forsaken revenant 12, a forsaken revenant 12, a spite golem 12, a kiraikuei 13, a scorn banshee 13 and 1 more | 13 | 0.17 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222607: 363716 | a forsaken revenant 10, a forsaken revenant 10, a revultant rat 10, a spite golem 50, a loathling lich 10 | 10 | 0.03 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222615: 363718, 363743 | an abhorrent 14, an ashenbone drake 14, a forsaken revenant 14, a forsaken revenant 14, a spite golem 14, a scorn banshee 15 | 15 | 0.08 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222600: 363726, 363859 | an ashenbone drake 20, a revultant rat 20, a spite golem 20, a loathling lich 20 | 20 | 0.11 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222598: 363733, 363804 | a forsaken revenant 33, a spite golem 34 | 33 | 0.18 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222616: 363741, 363748, 363768 and 1 more | an abhorrent 13, an ashenbone drake 13, a forsaken revenant 12, a forsaken revenant 12, a spite golem 12, a scorn banshee 13 | 25 | 0.27 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222618: 363742, 363754 | an abhorrent 12, an ashenbone drake 12, a forsaken revenant 12, a forsaken revenant 12, a spite golem 12, a scorn banshee 12 | 28 | 0.15 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222605: 363745 | a forsaken revenant 12, a forsaken revenant 12, a revultant rat 12, a spite golem 12, a loathling lich 13, a kiraikuei 13 and 1 more | 13 | 0.03 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222617: 363746 | an abhorrent 12, an ashenbone drake 12, a forsaken revenant 12, a forsaken revenant 12, a spite golem 12, a scorn banshee 28 | 12 | 0.03 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222614: 363749 | an ashenbone drake 16, a forsaken revenant 16, a forsaken revenant 17, a spite golem 17, a scorn banshee 17 | 17 | 0.05 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222599: 363789 | a forsaken revenant 25, a spite golem 50 | 25 | 0.07 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222601: 363822 | a spite golem 34, an ire ghast 33 | 33 | 0.09 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | roamingPlaceholder | g222609: 363860 | a spite golem 50 | 50 | 0.13 | 43200 | - | emulator data only, low |
| Cleric of Innoruuk | 49-51 | fixed | g222595: 363923 |  | 100 | 0.27 | 43200 | - | emulator data only, low |
| Innoruuk`s Chosen | 53-56 | fixed (later era) | g76042: 363649, 363650, 363652 and 24 more |  | 100 | 7.2 | 43200 | - | emulator data only, low |
| Mistress of Scorn | 56-56 | stationaryPlaceholder (later era) | g76326: 363940, 363941, 363944 and 7 more | Lord of Loathing 10, Coercer T`vala 10, Ashenbone Broodmaster 10, Lord of Ire 10, Magi P`tasa 10, Avatar of Abhorrence 10 and 3 more | 10 | 0 | 259200 ± 21600 | - | emulator data only, low |
| Coercer T`vala | 56-56 | stationaryPlaceholder (later era) | g76326: 363940, 363941, 363944 and 7 more | Lord of Loathing 10, Mistress of Scorn 10, Ashenbone Broodmaster 10, Lord of Ire 10, Magi P`tasa 10, Avatar of Abhorrence 10 and 3 more | 10 | 0 | 259200 ± 21600 | - | emulator data only, low |
| Ashenbone Broodmaster | 56-56 | stationaryPlaceholder (later era) | g76326: 363940, 363941, 363944 and 7 more | Lord of Loathing 10, Mistress of Scorn 10, Coercer T`vala 10, Lord of Ire 10, Magi P`tasa 10, Avatar of Abhorrence 10 and 3 more | 10 | 0 | 259200 ± 21600 | - | emulator data only, low |
| The Deathrot Knight | 65-65 | fixed (later era) | g76057: 363651 |  | 100 | 0 | 259200 ± 21600 | - | emulator data only, low |
| Lord of Ire | 56-56 | stationaryPlaceholder (later era) | g76326: 363940, 363941, 363944 and 7 more | Lord of Loathing 10, Mistress of Scorn 10, Coercer T`vala 10, Ashenbone Broodmaster 10, Magi P`tasa 10, Avatar of Abhorrence 10 and 3 more | 10 | 0 | 259200 ± 21600 | - | emulator data only, low |
| Magi P`tasa | 56-56 | stationaryPlaceholder (later era) | g76326: 363940, 363941, 363944 and 7 more | Lord of Loathing 10, Mistress of Scorn 10, Coercer T`vala 10, Ashenbone Broodmaster 10, Lord of Ire 10, Avatar of Abhorrence 10 and 3 more | 10 | 0 | 259200 ± 21600 | - | emulator data only, low |
| Avatar of Abhorrence | 56-56 | stationaryPlaceholder (later era) | g76326: 363940, 363941, 363944 and 7 more | Lord of Loathing 10, Mistress of Scorn 10, Coercer T`vala 10, Ashenbone Broodmaster 10, Lord of Ire 10, Magi P`tasa 10 and 3 more | 10 | 0 | 259200 ± 21600 | - | emulator data only, low |
| Master of Spite | 56-56 | stationaryPlaceholder (later era) | g76326: 363940, 363941, 363944 and 7 more | Lord of Loathing 10, Mistress of Scorn 10, Coercer T`vala 10, Ashenbone Broodmaster 10, Lord of Ire 10, Magi P`tasa 10 and 3 more | 10 | 0 | 259200 ± 21600 | - | emulator data only, low |
| Grandmaster R`tal | 56-56 | stationaryPlaceholder (later era) | g76326: 363940, 363941, 363944 and 7 more | Lord of Loathing 10, Mistress of Scorn 10, Coercer T`vala 10, Ashenbone Broodmaster 10, Lord of Ire 10, Magi P`tasa 10 and 3 more | 10 | 0 | 259200 ± 21600 | - | emulator data only, low |
| Hand of the Maestro | 17-17 | fixed (later era) | g76382: 363641 |  | 100 | 0 | 259200 ± 21600 | - | emulator data only, low |
| High Priest M`kari | 56-56 | stationaryPlaceholder (later era) | g76326: 363940, 363941, 363944 and 7 more | Lord of Loathing 10, Mistress of Scorn 10, Coercer T`vala 10, Ashenbone Broodmaster 10, Lord of Ire 10, Magi P`tasa 10 and 3 more | 10 | 0 | 259200 ± 21600 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: hateplane/#Hand_of_the_Maestro.lua:4 | A Very Unpleasant Hand (76388) | ?, ?, ? | 0 |
| takp-quests: hateplane/a_scorn_banshee.lua:5 | thought destroyer (76387) | ?, ?, ? | 0 |
| takp-quests: hateplane/Maestro_of_Rancor.lua:3 | Hand of the Maestro (76382) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 97 | circular | after the last waypoint it goes to the first | 3 | 1151 | none | 1 |
| 69 | circular | after the last waypoint it goes to the first | 8 | 325 | none | 1 |
| 63 | circular | after the last waypoint it goes to the first | 133 | 204 | none | 1 |
| 49 | circular | after the last waypoint it goes to the first | 28 | 841 | none | 1 |
| 66 | circular | after the last waypoint it goes to the first | 8 | 101 | none | 1 |
| 68 | circular | after the last waypoint it goes to the first | 7 | 187 | none | 1 |
| 72 | circular | after the last waypoint it goes to the first | 5 | 203 | none | 1 |
| 61 | circular | after the last waypoint it goes to the first | 124 | 717 | none | 1 |
| 74 | circular | after the last waypoint it goes to the first | 7 | 276 | none | 1 |
| 64 | circular | after the last waypoint it goes to the first | 133 | 204 | none | 1 |
| 70 | circular | after the last waypoint it goes to the first | 9 | 276 | none | 1 |
| 60 | circular | after the last waypoint it goes to the first | 26 | 947 | none | 1 |
| 75 | circular | after the last waypoint it goes to the first | 124 | 717 | none | 1 |
| 71 | circular | after the last waypoint it goes to the first | 6 | 154 | none | 1 |
| 67 | circular | after the last waypoint it goes to the first | 9 | 220 | none | 1 |
| 73 | circular | after the last waypoint it goes to the first | 9 | 222 | none | 1 |
| 52 | circular | after the last waypoint it goes to the first | 13 | 162 | none | 1 |
| 51 | circular | after the last waypoint it goes to the first | 13 | 159 | none | 1 |
| 57 | circular | after the last waypoint it goes to the first | 19 | 281 | none | 1 |
| 56 | circular | after the last waypoint it goes to the first | 19 | 277 | none | 1 |
| 58 | circular | after the last waypoint it goes to the first | 19 | 281 | none | 1 |
| 92 | circular | after the last waypoint it goes to the first | 18 | 963 | none | 1 |
| 76 | circular | after the last waypoint it goes to the first | 20 | 626 | none | 1 |
| 91 | circular | after the last waypoint it goes to the first | 16 | 420 | none | 1 |
| 86 | circular | after the last waypoint it goes to the first | 3 | 1258 | none | 1 |
| 83 | circular | after the last waypoint it goes to the first | 14 | 1271 | none | 1 |
| 88 | circular | after the last waypoint it goes to the first | 3 | 1239 | none | 1 |
| 78 | circular | after the last waypoint it goes to the first | 11 | 1119 | none | 1 |
| 90 | circular | after the last waypoint it goes to the first | 31 | 443 | none | 1 |
| 89 | circular | after the last waypoint it goes to the first | 26 | 370 | none | 1 |
| 101 | circular | after the last waypoint it goes to the first | 17 | 448 | none | 1 |
| 98 | circular | after the last waypoint it goes to the first | 3 | 1137 | none | 1 |
| 100 | circular | after the last waypoint it goes to the first | 9 | 352 | none | 1 |
| 80 | circular | after the last waypoint it goes to the first | 3 | 1125 | none | 1 |
| 81 | circular | after the last waypoint it goes to the first | 35 | 660 | none | 1 |
| 82 | circular | after the last waypoint it goes to the first | 28 | 551 | none | 1 |
| 96 | circular | after the last waypoint it goes to the first | 3 | 358 | none | 1 |
| 84 | circular | after the last waypoint it goes to the first | 21 | 243 | none | 1 |
| 77 | circular | after the last waypoint it goes to the first | 5 | 849 | none | 1 |
| 79 | circular | after the last waypoint it goes to the first | 13 | 495 | none | 1 |
| 87 | circular | after the last waypoint it goes to the first | 3 | 1246 | none | 1 |
| 93 | circular | after the last waypoint it goes to the first | 3 | 1158 | none | 1 |
| 99 | circular | after the last waypoint it goes to the first | 7 | 1159 | none | 1 |
| 94 | circular | after the last waypoint it goes to the first | 12 | 424 | none | 1 |
| 48 | circular | after the last waypoint it goes to the first | 13 | 159 | none | 2 |
| 50 | circular | after the last waypoint it goes to the first | 13 | 162 | none | 1 |
| 59 | circular | after the last waypoint it goes to the first | 19 | 281 | none | 1 |
| 54 | circular | after the last waypoint it goes to the first | 19 | 277 | none | 1 |
| 55 | circular | after the last waypoint it goes to the first | 19 | 277 | none | 1 |
| 53 | circular | after the last waypoint it goes to the first | 19 | 277 | none | 1 |
| 85 | circular | after the last waypoint it goes to the first | 3 | 1268 | none | 1 |
| 65 | circular | after the last waypoint it goes to the first | 133 | 204 | none | 1 |
| 102 | randomCenterPoint | alternates between centre-flagged and other waypoints | 59 | 131 | none | 1 |

## Problems found

weightSum 1, floorMismatch 3, offMesh 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
