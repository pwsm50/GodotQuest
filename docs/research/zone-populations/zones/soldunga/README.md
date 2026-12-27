# Solusek's Eye (`soldunga`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 186 | 184 |
| Path grids | 23 (1121 waypoints) | 31 |
| Same place within 5 units | 159 | |
| Groups with several entries | 43 of 58 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 0 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 129, named 54, merchant 2, guard 1.

Respawn seconds in TAKP: 930 (184), 1140 (1), 1200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 186 of 186 TAKP points. The next best convention supports 21. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 186 have geometry overhead, and 186 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/solusekseye) (original date not shown, page edited by its current maintainer Aug 18th, 2020, so it is not firm period evidence). Listed types with no name match in either database: and Conjurers; CWG Models CA, and XC; CWG Spider. Listed notable NPCs with no match: Captain Bipnupple.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Solusek%27s_Eye) zone page timer: 18:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 18:00, and warns that it is unreliable. TAKP's most common timer is 930 s. Notables with no match: CWG Model SX.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| goblin merchant | 31047 | 27 | -752, -436, 58 | - |
| Marfen Binkdirple | 31080 | 31 | -305, -1071, 35 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Captain Bipnubble | 31004 | 35 | -295, -1097, 49 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| fire goblin | mob | 31040, 31149 | 24-26 | 55 |
| inferno goblin | mob | 31019, 31145 | 26-28 | 41 |
| flame goblin | mob | 31046, 31151 | 22-24 | 38 |
| gnomish miner | mob | 31050, 31153 | 29-33 | 32 |
| cinder goblin | mob | 31028, 31147 | 20-22 | 26 |
| flame goblin shaman | mob | 31044 | 22-24 | 20 |
| flame goblin wizard | mob | 31109 | 22-24 | 20 |
| fire goblin shaman | mob | 31104 | 26-27 | 17 |
| young goblin | mob | 31114, 31157 | 18-20 | 17 |
| fire goblin wizard | mob | 31021 | 25-26 | 16 |
| gnomish curator | mob | 31093, 31155 | 29-33 | 15 |
| gnomish conjurer | mob | 31122, 31159 | 29-33 | 13 |
| inferno goblin wizard | mob | 31111 | 26-28 | 9 |
| inferno goblin shaman | mob | 31045 | 26-28 | 8 |
| cinder goblin wizard | mob | 31162 | 20-22 | 5 |
| blazing elemental | mob | 31006 | 25-25 | 3 |
| young goblin shaman | mob | 31026 | 18-20 | 2 |
| young goblin wizard | mob | 31087 | 18-20 | 2 |
| fire goblin bartender | mob | 31000 | 25-25 | 1 |
| kobold predator | mob | 31002 | 25-25 | 1 |
| cinder goblin shaman | mob | 31003 | 20-22 | 1 |
| goblin high shaman | mob | 31022 | 29-29 | 1 |
| reckless efreeti | mob | 31085 | 26-26 | 1 |
| flame goblin foreman | mob | 31124 | 24-24 | 1 |
| inferno goblin captain | mob | 31134 | 29-29 | 1 |
| goblin drunkard | mob | 31135 | 26-26 | 1 |
| lava elemental | mob | 31143 | 35-35 | 1 |
| inferno goblin torturer | mob | 31144 | 27-27 | 1 |
| large fire goblin | mob | 31161 | 26-28 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| fire goblin bartender | 25-25 | stationaryPlaceholder | g222173: 351532 | fire goblin 25, inferno goblin wizard 25, fire goblin 25 | 25 | 0.13 | 930 | - | emulator data only, low |
| Lynada the exiled | 29-29 | fixed | g31001: 351419 |  | 100 | 0.54 | 930 | - | emulator data only, low |
| kobold predator | 25-25 | roamingPlaceholder | g222294: 351418 | cinder goblin 20, flame goblin shaman 20, flame goblin wizard 15, cinder goblin 20 | 25 | 0.13 | 930 | 17 | emulator data only, low |
| cinder goblin shaman | 20-22 | stationaryPlaceholder | g223537: 351594 | cinder goblin 20, flame goblin 20, cinder goblin 20, flame goblin 20, cinder goblin wizard 10 | 10 | 0.05 | 930 | - | emulator data only, low |
| Captain Bipnubble | 35-35 | stationaryPlaceholder | g222296: 351475 | gnomish miner 20, gnomish conjurer 20, gnomish miner 15, gnomish conjurer 20 | 25 | 0.13 | 930 | - | emulator data only, low |
| goblin high shaman | 29-29 | stationaryPlaceholder | g222472: 351512 | Solusek goblin 20, Solusek champion 20, Solusek mage 20, Solusek priest 15 | 25 | 0.13 | 930 | - | emulator data only, low |
| young goblin shaman | 18-20 | fixed | g31026: 351593 |  | 100 | 0.54 | 930 | - | emulator data only, low |
| young goblin shaman | 18-20 | stationaryPlaceholder | g222172: 351598 | young goblin wizard 50 | 50 | 0.27 | 930 | - | emulator data only, low |
| CWG Model CX | 31-31 | fixed | g31048: 351420 |  | 100 | 0.54 | 930 | - | emulator data only, low |
| CWG Model MB | 30-32 | stationaryPlaceholder | g222170: 351426 | CWG Model CC 50 | 50 | 0.27 | 930 | - | emulator data only, low |
| CWG Model MB | 30-32 | fixed | g31052: 351438, 351487 |  | 100 | 1.08 | 930 | - | emulator data only, low |
| CWG Model MB | 30-32 | roamingPlaceholder | g31143: 351454 | CWG Model MA 13, CWG Model XA 13, CWG Model XC 12, CWG Model MC 12, CWG Model XB 12, lava elemental 25 | 13 | 0.07 | 930 | 23 | emulator data only, low |
| CWG Model MA | 30-32 | fixed | g31056: 351429, 351431, 351433 and 11 more |  | 100 | 7.53 | 930 | - | emulator data only, low |
| CWG Model MA | 30-32 | roamingPlaceholder | g31143: 351454 | CWG Model MB 13, CWG Model XA 13, CWG Model XC 12, CWG Model MC 12, CWG Model XB 12, lava elemental 25 | 13 | 0.07 | 930 | 23 | emulator data only, low |
| CWG Model MA | 30-32 | stationaryPlaceholder | g222174: 351485 | Gabbie Mardoddle 25 | 75 | 0.4 | 930 | - | emulator data only, low |
| CWG Model MA | 30-32 | roamingPlaceholder | g222171: 351489 | CWG Model EXG 25, CWS Model SX 45 | 30 | 0.16 | 930 | 15 | emulator data only, low |
| CWG Model XA | 32-34 | fixed | g31057: 351451, 351453, 351456 and 2 more |  | 100 | 2.69 | 930 | 14 | emulator data only, low |
| CWG Model XA | 32-34 | roamingPlaceholder | g31143: 351454 | CWG Model MB 13, CWG Model MA 13, CWG Model XC 12, CWG Model MC 12, CWG Model XB 12, lava elemental 25 | 13 | 0.07 | 930 | 23 | emulator data only, low |
| CWG Model CA | 28-30 | fixed | g31061: 351425, 351427, 351430 and 7 more |  | 100 | 5.38 | 930 | - | emulator data only, low |
| CWG Model XC | 32-34 | roamingPlaceholder | g31143: 351454 | CWG Model MB 13, CWG Model MA 13, CWG Model XA 13, CWG Model MC 12, CWG Model XB 12, lava elemental 25 | 12 | 0.06 | 930 | 23 | emulator data only, low |
| CWG Model XC | 32-34 | fixed | g31065: 351457, 351477 |  | 100 | 1.08 | 930 | - | emulator data only, low |
| CWG Model CB | 28-30 | fixed | g31066: 351484 |  | 100 | 0.54 | 930 | 13 | emulator data only, low |
| CWG Model CC | 28-30 | stationaryPlaceholder | g222170: 351426 | CWG Model MB 50 | 50 | 0.27 | 930 | - | emulator data only, low |
| CWG Model MC | 30-32 | roamingPlaceholder | g31143: 351454 | CWG Model MB 13, CWG Model MA 13, CWG Model XA 13, CWG Model XC 12, CWG Model XB 12, lava elemental 25 | 12 | 0.06 | 930 | 23 | emulator data only, low |
| CWG Model MC | 30-32 | fixed | g31083: 351478 |  | 100 | 0.54 | 930 | - | emulator data only, low |
| reckless efreeti | 26-26 | stationaryPlaceholder | g31085: 351548 | blazing elemental 75 | 25 | 0.13 | 1200 | - | emulator data only, low |
| young goblin wizard | 18-20 | roamingPlaceholder | g222293: 351579 | cinder goblin 12, flame goblin 12, young goblin 12, Singe 13, cinder goblin 13, flame goblin 13 and 1 more | 12 | 0.06 | 930 | 16 | emulator data only, low |
| young goblin wizard | 18-20 | stationaryPlaceholder | g222172: 351598 | young goblin shaman 50 | 50 | 0.27 | 930 | - | emulator data only, low |
| Solusek goblin | 28-30 | stationaryPlaceholder | g222298: 351497 | Solusek champion 37, Solusek goblin king 25 | 38 | 0.2 | 930 | - | emulator data only, low |
| Solusek goblin | 28-30 | roamingPlaceholder | g31091: 351498, 351499, 351500 and 4 more | Solusek champion 25, Solusek mage 25, Solusek priest 25 | 25 | 0.94 | 930 | 11 | emulator data only, low |
| Solusek goblin | 28-30 | stationaryPlaceholder | g222472: 351512 | goblin high shaman 25, Solusek champion 20, Solusek mage 20, Solusek priest 15 | 20 | 0.11 | 930 | - | emulator data only, low |
| Solusek goblin | 28-30 | stationaryPlaceholder | g223548: 351516 | inferno goblin 8, fire goblin wizard 8, fire goblin 8, inferno goblin shaman 8, Solusek champion 8, Solusek mage 8 and 5 more | 8 | 0.04 | 930 | - | emulator data only, low |
| Solusek goblin | 28-30 | stationaryPlaceholder | g223547: 351521 | inferno goblin 12, inferno goblin shaman 12, Solusek champion 12, Solusek mage 13, Solusek priest 13, inferno goblin wizard 13 and 1 more | 12 | 0.06 | 930 | - | emulator data only, low |
| Solusek goblin | 28-30 | stationaryPlaceholder | g223545: 351522 | inferno goblin 16, fire goblin 16, Solusek priest 17, inferno goblin 17, fire goblin 17 | 17 | 0.09 | 930 | - | emulator data only, low |
| Solusek champion | 28-30 | fixed | g31099: 351496, 351515 |  | 100 | 1.08 | 930 | 6 | emulator data only, low |
| Solusek champion | 28-30 | stationaryPlaceholder | g222298: 351497 | Solusek goblin 38, Solusek goblin king 25 | 37 | 0.2 | 930 | - | emulator data only, low |
| Solusek champion | 28-30 | roamingPlaceholder | g31091: 351498, 351499, 351500 and 4 more | Solusek goblin 25, Solusek mage 25, Solusek priest 25 | 25 | 0.94 | 930 | 11 | emulator data only, low |
| Solusek champion | 28-30 | stationaryPlaceholder | g222472: 351512 | goblin high shaman 25, Solusek goblin 20, Solusek mage 20, Solusek priest 15 | 20 | 0.11 | 930 | - | emulator data only, low |
| Solusek champion | 28-30 | stationaryPlaceholder | g223548: 351516 | inferno goblin 8, fire goblin wizard 8, fire goblin 8, inferno goblin shaman 8, Solusek goblin 8, Solusek mage 8 and 5 more | 8 | 0.04 | 930 | - | emulator data only, low |
| Solusek champion | 28-30 | stationaryPlaceholder | g223547: 351521 | inferno goblin 12, inferno goblin shaman 12, Solusek goblin 12, Solusek mage 13, Solusek priest 13, inferno goblin wizard 13 and 1 more | 12 | 0.06 | 930 | - | emulator data only, low |
| Solusek mage | 28-30 | roamingPlaceholder | g31091: 351498, 351499, 351500 and 4 more | Solusek goblin 25, Solusek champion 25, Solusek priest 25 | 25 | 0.94 | 930 | 11 | emulator data only, low |
| Solusek mage | 28-30 | stationaryPlaceholder | g222472: 351512 | goblin high shaman 25, Solusek goblin 20, Solusek champion 20, Solusek priest 15 | 20 | 0.11 | 930 | - | emulator data only, low |
| Solusek mage | 28-30 | stationaryPlaceholder | g223548: 351516 | inferno goblin 8, fire goblin wizard 8, fire goblin 8, inferno goblin shaman 8, Solusek goblin 8, Solusek champion 8 and 5 more | 8 | 0.04 | 930 | - | emulator data only, low |
| Solusek mage | 28-30 | stationaryPlaceholder | g223547: 351521 | inferno goblin 12, inferno goblin shaman 12, Solusek goblin 12, Solusek champion 12, Solusek priest 13, inferno goblin wizard 13 and 1 more | 13 | 0.07 | 930 | - | emulator data only, low |
| Solusek priest | 28-30 | roamingPlaceholder | g31091: 351498, 351499, 351500 and 4 more | Solusek goblin 25, Solusek champion 25, Solusek mage 25 | 25 | 0.94 | 930 | 11 | emulator data only, low |
| Solusek priest | 28-30 | stationaryPlaceholder | g222472: 351512 | goblin high shaman 25, Solusek goblin 20, Solusek champion 20, Solusek mage 20 | 15 | 0.08 | 930 | - | emulator data only, low |
| Solusek priest | 28-30 | stationaryPlaceholder | g223548: 351516 | inferno goblin 8, fire goblin wizard 8, fire goblin 8, inferno goblin shaman 8, Solusek goblin 8, Solusek champion 8 and 5 more | 8 | 0.04 | 930 | - | emulator data only, low |
| Solusek priest | 28-30 | stationaryPlaceholder | g223547: 351521 | inferno goblin 12, inferno goblin shaman 12, Solusek goblin 12, Solusek champion 12, Solusek mage 13, inferno goblin wizard 13 and 1 more | 13 | 0.07 | 930 | - | emulator data only, low |
| Solusek priest | 28-30 | stationaryPlaceholder | g223545: 351522 | inferno goblin 16, fire goblin 16, Solusek goblin 17, inferno goblin 17, fire goblin 17 | 17 | 0.09 | 930 | - | emulator data only, low |
| CWG Model XB | 32-34 | roamingPlaceholder | g31143: 351454 | CWG Model MB 13, CWG Model MA 13, CWG Model XA 13, CWG Model XC 12, CWG Model MC 12, lava elemental 25 | 12 | 0.06 | 930 | 23 | emulator data only, low |
| CWG Model XB | 32-34 | fixed | g31107: 351461 |  | 100 | 0.54 | 930 | - | emulator data only, low |
| CWG Model EXG | 30-30 | roamingPlaceholder | g222171: 351489 | CWG Model MA 30, CWS Model SX 45 | 25 | 0.13 | 930 | 15 | emulator data only, low |
| flame goblin foreman | 24-24 | stationaryPlaceholder | g222297: 351580 | cinder goblin 25, flame goblin 25, young goblin 25 | 25 | 0.13 | 930 | - | emulator data only, low |
| Lord Gimblox | 30-30 | stationaryPlaceholder (later era) | g222377: 351501 | fire goblin shaman 50, large fire goblin 45 | 5 | 0.03 | 1140 | - | emulator data only, low |
| Singe | 28-28 | roamingPlaceholder | g222293: 351579 | cinder goblin 12, flame goblin 12, young goblin wizard 12, young goblin 12, cinder goblin 13, flame goblin 13 and 1 more | 13 | 0.07 | 930 | 16 | emulator data only, low |
| Solusek goblin king | 30-30 | stationaryPlaceholder | g222298: 351497 | Solusek goblin 38, Solusek champion 37 | 25 | 0.13 | 930 | - | emulator data only, low |
| Gabbie Mardoddle | 32-32 | stationaryPlaceholder | g222174: 351485 | CWG Model MA 75 | 25 | 0.13 | 930 | - | emulator data only, low |
| inferno goblin captain | 29-29 | stationaryPlaceholder | g31134: 351560 | inferno goblin 25, fire goblin 25, flame goblin 25 | 25 | 0.13 | 930 | - | emulator data only, low |
| goblin drunkard | 26-26 | stationaryPlaceholder | g222175: 351528 | fire goblin 25, inferno goblin 25, fire goblin 25 | 25 | 0.13 | 930 | - | emulator data only, low |
| Kindle | 27-27 | roamingPlaceholder | g222474: 351573 | inferno goblin 75 | 25 | 0.13 | 930 | 18 | emulator data only, low |
| lava elemental | 35-35 | roamingPlaceholder | g31143: 351454 | CWG Model MB 13, CWG Model MA 13, CWG Model XA 13, CWG Model XC 12, CWG Model MC 12, CWG Model XB 12 | 25 | 0.13 | 930 | 23 | emulator data only, low |
| inferno goblin torturer | 27-27 | stationaryPlaceholder | g222299: 351505 | flame goblin 25, inferno goblin 25, fire goblin 25 | 25 | 0.13 | 930 | - | emulator data only, low |
| CWS Model SX | 29-31 | roamingPlaceholder | g222171: 351489 | CWG Model MA 30, CWG Model EXG 25 | 45 | 0.24 | 930 | 15 | emulator data only, low |
| large fire goblin | 26-28 | stationaryPlaceholder | g222377: 351501 | fire goblin shaman 50, Lord Gimblox 5 | 47.37 | 0.25 | 1140 | - | emulator data only, low |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 17 | patrol | reverses at each end | 20 | 52 | none | 1 |
| 14 | patrol | reverses at each end | 121 | 246 | none | 1 |
| 23 | patrol | reverses at each end | 5 | 32 | none | 1 |
| 13 | patrol | reverses at each end | 21 | 43 | none | 1 |
| 15 | patrol | reverses at each end | 80 | 96 | none | 1 |
| 6 | patrol | reverses at each end | 42 | 112 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 76 | 74 | none | 1 |
| 11 | patrol | reverses at each end | 11 | 26 | none | 1 |
| 10 | patrol | reverses at each end | 62 | 78 | none | 1 |
| 12 | patrol | reverses at each end | 28 | 86 | none | 1 |
| 8 | patrol | reverses at each end | 16 | 60 | none | 1 |
| 9 | patrol | reverses at each end | 22 | 34 | none | 1 |
| 7 | patrol | reverses at each end | 30 | 30 | none | 1 |
| 4 | patrol | reverses at each end | 21 | 54 | none | 1 |
| 19 | patrol | reverses at each end | 16 | 37 | none | 1 |
| 22 | patrol | reverses at each end | 7 | 34 | none | 1 |
| 21 | patrol | reverses at each end | 10 | 23 | none | 1 |
| 20 | patrol | reverses at each end | 36 | 52 | none | 1 |
| 18 | patrol | reverses at each end | 68 | 60 | none | 1 |
| 16 | randomPath | picks a random waypoint and follows the list to it | 88 | 55 | none | 1 |
| 3 | patrol | reverses at each end | 109 | 75 | none | 1 |
| 1 | patrol | reverses at each end | 109 | 55 | none | 1 |
| 2 | patrol | reverses at each end | 123 | 48 | none | 1 |

## Problems found

offMesh 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
