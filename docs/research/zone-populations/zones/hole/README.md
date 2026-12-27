# The Hole (`hole`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Era: opened 2000-06 (medium confidence). Opened after Ruins of Kunark. Month only.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 370 | 521 |
| Path grids | 52 (1940 waypoints) | 57 |
| Same place within 5 units | 274 | |
| Groups with several entries | 19 of 61 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 10 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 357, named 8, questNpc 5.

Respawn seconds in TAKP: 1024 (361), 14400 (3), 21600 (1), 86400 (1), 432000 (1), 604800 (1), 259200 ± 1296 (1), 604800 ± 21600 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 370 of 370 TAKP points. The next best convention supports 46. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 363 have geometry overhead, and 366 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/hole.html) (text 05/27/01, map 03/29/01). Listed types with no name match in either database: Ratman Adherent. Listed notable NPCs with no match: none.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/The_Hole) zone page timer: 7:48. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 7:48, and warns that it is unreliable. TAKP's most common timer is 1024 s.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Commander Yarik | 39009 | 51 | 777, 548, -660; 744, 422, -654; 800, 488, -654 and 7 more | - |
| a ratman guard | 39011 | 55 | 372, -87, -213 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Jaeil the Wretched | 39041 | 55 | 238, 873, -469 | - |
| Ghost of Glohnor | 39054 | 50 | 839, 471, -653; 762, 450, -654; 783, 466, -675 and 5 more | - |
| Polzin Mrid | 39063 | 55 | 216, -62, -345 | - |
| Caradon | 39069 | 55 | 421, -188, -213 | - |
| Kejar the Mighty | 39131 | 41-44 | -34, 219, -240 | - |
| High Scale Kirn | 39161 | 53 | 903, 525, -570 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a rock golem | mob | 39207 | 48-54 | 91 |
| an elemental crusader | mob | 39001, 39183 | 41-47 | 48 |
| a revenant | mob | 39007, 39008, 39034, 39370 | 49-54 | 27 |
| an elemental harvester | mob | 39136 | 43-47 | 26 |
| an elemental channeler | mob | 39000, 39074 | 38-43 | 25 |
| an elemental warrior | mob | 39005 | 38-42 | 24 |
| an elemental capturer | mob | 39093 | 43-47 | 21 |
| an elemental deceiver | mob | 39002, 39326 | 39-44 | 17 |
| an elemental visier | mob | 39003, 39128 | 38-44 | 16 |
| a flighty fiend | mob | 39171 | 41-45 | 15 |
| an elemental wizard | mob | 39276 | 43-47 | 14 |
| a wanderer | mob | 39061, 39372 | 51-54 | 12 |
| a ratman warrior | mob | 39004, 39017 | 45-50 | 8 |
| a fallen erudite | mob | 39164 | 43-47 | 8 |
| a mimic | mob | 39022 | 43-47 | 3 |
| bejeweled elemental | mob | 39158 | 49-49 | 2 |
| the Ghost of Kindle | mob | 39080 | 50-50 | 1 |
| muck covered elemental | mob | 39151 | 49-49 | 1 |
|  | mob | 39368 | 50-50 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Tzitzi the Crazed | 52-52 | fixed (later era) | g39006: 336367 |  | 100 | 0 | 1024 | 42 | emulator data only, low |
| Commander Yarik | 51-51 | stationaryPlaceholder | g223430: 336403, 336404, 336405 and 7 more | a wanderer 47, a wanderer 47 | 6 | 0.17 | 1024 | - | partly corroborated, low |
| Slizik the Mighty | 54-54 | stationaryPlaceholder | g223440: 336373 | a ratman warrior 30, a ratman guard 25, a ratman warrior 25 | 20 | 0.06 | 1024 | - | emulator data only, low |
| a ratman guard | 55-55 | stationaryPlaceholder | g223440: 336373 | a ratman warrior 30, Slizik the Mighty 20, a ratman warrior 25 | 25 | 0.07 | 1024 | - | partly corroborated, low |
| Retseth Tretse | 53-53 | stationaryPlaceholder | g225512: 336570 | a rock golem 90 | 10 | 0.03 | 1024 | - | emulator data only, low |
| Niltoth the Unholy | 51-51 | stationaryPlaceholder | g448173: 336380 | a revenant 20, a revenant 20, a revenant 20, a revenant 20 | 20 | 0.06 | 1024 | - | partly corroborated, low |
| Ikurenm the Sly | 51-51 | fixed (later era) | g39037: 336368 |  | 100 | 0 | 1024 | - | emulator data only, low |
| Jaeil the Wretched | 55-55 | fixed (later era) | g39041: 336722 |  | 100 | 0 | 21600 | - | partly corroborated, low |
| Ghost of Glohnor | 50-50 | stationaryPlaceholder | g223426: 336407, 336408, 336410 and 5 more | a fallen erudite 97 | 3 | 0.07 | 1024 | - | partly corroborated, low |
| Polzin Mrid | 55-55 | fixed (later era) | g39063: 336365 |  | 100 | 0 | 14400 | - | partly corroborated, low |
| Caradon | 55-55 | fixed (later era) | g222203: 367982 |  | 100 | 0 | 259200 ± 1296 | - | partly corroborated, low |
| Urwenae the Cold | 55-55 | fixed (later era) | g39070: 336366 |  | 100 | 0 | 14400 | - | emulator data only, low |
| Keeper of the Tombs | 55-55 | fixed (later era) | g39116: 336720 |  | 100 | 0 | 432000 | - | partly corroborated, low |
| Stonesoul the Unmoving | 49-49 | roamingPlaceholder | g222209: 336358, 336559, 336606 | an elemental harvester 80 | 20 | 0.17 | 1024 | 35 | partly corroborated, low |
| Rocksoul | 49-49 | roamingPlaceholder | g223417: 336448, 336505, 336653 | an elemental capturer 80 | 20 | 0.17 | 1024 | 5 | partly corroborated, low |
| Master Yael | 56-56 | fixed | g222206: 367983 |  | 100 | 0.28 | 604800 ± 21600 | - | partly corroborated, low |
| Gibartik | 49-49 | stationaryPlaceholder | g223439: 336581, 336690 | an elemental crusader 40, an elemental crusader 40 | 20 | 0.11 | 1024 | - | partly corroborated, low |
| Nortlav the Scalekeeper | 51-51 | fixed (later era) | g39148: 336724 |  | 100 | 0 | 604800 | - | partly corroborated, low |
| Initiate Sirlis | 51-51 | stationaryPlaceholder | g222205: 336381 | a revenant 20, a revenant 20, a revenant 20, a revenant 20 | 20 | 0.06 | 1024 | - | partly corroborated, low |
| muck covered elemental | 49-49 | stationaryPlaceholder | g222210: 336532 | an elemental capturer 80 | 20 | 0.06 | 1024 | - | emulator data only, low |
| Ulrik the Devout | 51-51 | stationaryPlaceholder | g39152: 336401 | a wanderer 40, a wanderer 40 | 20 | 0.06 | 1024 | - | partly corroborated, low |
| Stonegrinder Minion | 49-49 | stationaryPlaceholder | g222208: 336443, 336535, 336705 | an elemental crusader 40, an elemental crusader 40 | 20 | 0.17 | 1024 | - | partly corroborated, low |
| bejeweled elemental | 49-49 | stationaryPlaceholder | g39158: 336601, 336661 | an elemental wizard 80 | 20 | 0.11 | 1024 | - | partly corroborated, low |
| Dartain the Lost | 55-55 | fixed | g39159: 336409 |  | 100 | 0.28 | 86400 | - | partly corroborated, low |
| Schnozz the Flighty | 41-44 | fixed | g39160: 336548 |  | 100 | 0.28 | 1024 | - | partly corroborated, low |
| High Scale Kirn | 53-53 | fixed (later era) | g39083: 336723 |  | 100 | 0 | 14400 | - | partly corroborated, low |
| Irslak the Wretched | 51-51 | roamingPlaceholder | g222204: 336393, 368296 | a revenant 20, a revenant 20, a revenant 20, a revenant 20 | 20 | 0.11 | 1024 | 34 | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: hole/#High_Scale_Kirn_.lua:8 | High Scale Kirn (39083) | ?, ?, ? | 0 |
| takp-quests: hole/Caradon.lua:18 | Kyrenna (39155) | -195.8, 426.6, -213.9 | 0 |
| takp-quests: hole/Ghost_of_Glohnor.lua:5 | Mummy of Glohnor (39165) | 464.4, 819, -678 | 0 |
| takp-quests: hole/Jaeil_the_Wretched.lua:26 | Jaeil the Insane (39154) | ?, ?, ? | 0 |
| peq-quests: hole/#Ghost_of_Glohnor.pl:6 | Mummy of Glohnor (39165) | 464.4, 819, -678 | 0 |
| peq-quests: hole/#High_Scale_Kirn_.pl:10 | High Scale Kirn (39083) | ?, ?, ? | 0 |
| peq-quests: hole/Caradon.pl:23 | Kyrenna (39155) | -195.8, 426.6, -213.9 | 0 |
| peq-quests: hole/Jaeil_the_Wretched.pl:41 | Jaeil the Insane (39154) | ?, ?, ? | 0 |
| peq-quests: hole/player.lua:4 | unresolved (39168) | 420, 110, -347 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 33 | patrol | reverses at each end | 48 | 168 | none | 1 |
| 23 | patrol | reverses at each end | 12 | 94 | none | 1 |
| 27 | patrol | reverses at each end | 41 | 162 | none | 1 |
| 28 | patrol | reverses at each end | 106 | 148 | none | 1 |
| 35 | patrol | reverses at each end | 124 | 176 | none | 1 |
| 32 | patrol | reverses at each end | 55 | 121 | none | 1 |
| 37 | patrol | reverses at each end | 58 | 150 | none | 1 |
| 48 | random | picks any other waypoint | 11 | 90 | none | 1 |
| 49 | patrol | reverses at each end | 7 | 41 | none | 1 |
| 42 | patrol | reverses at each end | 29 | 89 | none | 1 |
| 13 | patrol | reverses at each end | 26 | 101 | none | 1 |
| 52 | patrol | reverses at each end | 14 | 64 | none | 1 |
| 51 | patrol | reverses at each end | 19 | 44 | none | 1 |
| 26 | patrol | reverses at each end | 6 | 47 | none | 1 |
| 50 | random | picks any other waypoint | 6 | 33 | none | 1 |
| 39 | patrol | reverses at each end | 28 | 92 | none | 1 |
| 44 | patrol | reverses at each end | 47 | 70 | none | 1 |
| 47 | patrol | reverses at each end | 47 | 78 | none | 1 |
| 46 | patrol | reverses at each end | 34 | 70 | none | 1 |
| 45 | patrol | reverses at each end | 54 | 78 | none | 1 |
| 43 | patrol | reverses at each end | 22 | 92 | none | 1 |
| 41 | patrol | reverses at each end | 21 | 94 | none | 1 |
| 38 | patrol | reverses at each end | 31 | 68 | none | 1 |
| 29 | patrol | reverses at each end | 99 | 164 | none | 1 |
| 30 | patrol | reverses at each end | 112 | 154 | none | 1 |
| 31 | patrol | reverses at each end | 58 | 242 | none | 1 |
| 36 | patrol | reverses at each end | 124 | 145 | none | 1 |
| 16 | patrol | reverses at each end | 41 | 64 | none | 1 |
| 3 | random | picks any other waypoint | 65 | 30 | none | 2 |
| 15 | patrol | reverses at each end | 123 | 59 | none | 1 |
| 22 | patrol | reverses at each end | 16 | 88 | none | 1 |
| 19 | patrol | reverses at each end | 9 | 44 | none | 1 |
| 21 | patrol | reverses at each end | 23 | 93 | none | 1 |
| 25 | random | picks any other waypoint | 8 | 61 | none | 1 |
| 24 | patrol | reverses at each end | 20 | 94 | none | 1 |
| 18 | patrol | reverses at each end | 10 | 82 | none | 1 |
| 40 | random | picks any other waypoint | 6 | 43 | none | 1 |
| 17 | patrol | reverses at each end | 32 | 148 | none | 1 |
| 2 | patrol | reverses at each end | 29 | 85 | none | 1 |
| 5 | random | picks any other waypoint | 8 | 25 | none | 1 |
| 20 | patrol | reverses at each end | 18 | 67 | none | 1 |
| 14 | patrol | reverses at each end | 46 | 131 | none | 1 |
| 4 | patrol | reverses at each end | 17 | 82 | none | 1 |
| 12 | patrol | reverses at each end | 12 | 75 | none | 1 |
| 11 | patrol | reverses at each end | 16 | 58 | none | 1 |
| 10 | patrol | reverses at each end | 20 | 65 | none | 1 |
| 9 | patrol | reverses at each end | 10 | 61 | none | 1 |
| 7 | patrol | reverses at each end | 12 | 86 | none | 1 |
| 8 | patrol | reverses at each end | 14 | 60 | none | 1 |
| 6 | patrol | reverses at each end | 42 | 211 | none | 1 |
| 1 | patrol | reverses at each end | 52 | 105 | none | 1 |
| 34 | patrol | reverses at each end | 52 | 104 | none | 1 |

## Problems found

floorMismatch 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
