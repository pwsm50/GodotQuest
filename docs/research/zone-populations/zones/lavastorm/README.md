# Lavastorm Mountains (`lavastorm`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 107 | 107 |
| Path grids | 85 (4476 waypoints) | 85 |
| Same place within 5 units | 107 | |
| Groups with several entries | 7 of 22 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 9 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 97, merchant 4, questNpc 2, invisibleTrigger 2, animal 1, named 1.

Respawn seconds in TAKP: 350 (89), 1200 (11), 600 (5), 360 (1), 21600 ± 1080 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 107 of 107 TAKP points. The next best convention supports 14. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 2 have geometry overhead, and 107 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/lavastorm) (original date not shown, page edited by its current maintainer Aug 18th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Thoughteater. Listed notable NPCs with no match: Gypsies at camp, Druid merchant, Eejag.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Lavastorm_Mountains) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 350 s. Notables with no match: Eejag.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Jengo Smirt | 27016 | 35 | -359, 951, 4 | - |
| Cyspeth Romtai | 27017 | 35 | -408, 929, 3 | - |
| Jenah Wheelspinner | 27019 | 35 | -372, 923, 1 | - |
| Tisiana | 27062 | 45 | 982, 1367, 126 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Tizina | 27018 | 30 | -327, 939, 0 | - |
| Ruathey | 27063 | 32 | -1519, 280, 12 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a fire drake | mob | 27008 | 9-11 | 33 |
| a rock dervish | mob | 27004 | 12-14 | 17 |
| a lava crawler | mob | 27041 | 13-17 | 13 |
| a warbone monk | mob | 27001 | 12-14 | 11 |
| a warbone spearman | mob | 27005 | 12-14 | 11 |
| a lava basilisk | mob | 27034, 27126 | 11-15 | 11 |
| a lesser nightmare | mob | 27132 | 15-15 | 11 |
| a fire imp | mob | 27000 | 11-13 | 8 |
| a fire elemental | mob | 27055, 27128 | 10-16 | 8 |
| a thought bleeder | mob | 27131 | 4-4 | 8 |
| a fire goblin wizard | mob | 27007 | 11-13 | 7 |
| a fire goblin scout | mob | 27027 | 9-11 | 7 |
| a shadowed man | mob | 27038, 27120, 27122, 27130 | 24-26 | 5 |
| goblin warrior | mob | 27002 | 9-11 | 3 |
| goblin scout | mob | 27003 | 9-11 | 1 |
| a fire goblin | mob | 27009 | 9-11 | 1 |
| a firescale crocodile | animal | 27050 | 26-30 | 1 |
| a fire sprite | mob | 27113 | 15-15 | 1 |
| goblin runner | mob | 27129 | 4-6 | 1 |

## Do not render

_ (27043, race 127, body type 66), Ruathcom (27103, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| goblin warrior | 9-11 | fixed | g27002: 340001, 365157 |  | 100 | 2.04 | 350 | - | emulator data only, low |
| goblin warrior | 9-11 | stationaryPlaceholder | g27124: 340013 | Hykallen 50 | 50 | 0.51 | 1200 | - | emulator data only, low |
| goblin scout | 9-11 | roamingPlaceholder | g27003: 340002 | goblin runner 50 | 50 | 0.51 | 350 | 82 | emulator data only, low |
| Tisella | 12-14 | roamingPlaceholder | g222506: 368107 | a rock dervish 20, a fire drake 30, a fire goblin 18, a lava crawler 30 | 2 | 0.02 | 360 | 85 | emulator data only, low |
| a fire goblin | 9-11 | roamingPlaceholder | g222506: 368107 | a rock dervish 20, Tisella 2, a fire drake 30, a lava crawler 30 | 18 | 0.18 | 360 | 85 | emulator data only, low |
| Tizina | 30-30 | fixed (later era) | g27018: 340021 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Ruathey | 32-32 | fixed (later era) | g27063: 340103 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Hykallen | 14-16 | stationaryPlaceholder | g27124: 340013 | goblin warrior 50 | 50 | 0.51 | 1200 | - | emulator data only, low |
| Sir Lindeal | 10-14 | fixed | g221040: 365158 |  | 100 | 1.02 | 21600 ± 1080 | 84 | emulator data only, low |
| goblin runner | 4-6 | roamingPlaceholder | g27003: 340002 | goblin scout 50 | 50 | 0.51 | 350 | 82 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: lavastorm/a_fire_sprite.lua:5 | Eejag (27119) | 298, 1037, -60 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 83 | circular | after the last waypoint it goes to the first | 36 | 191 | none | 1 |
| 82 | oneWayRepop | despawns at the end and starts its respawn timer | 29 | 417 | none | 1 |
| 33 | circular | after the last waypoint it goes to the first | 42 | 214 | none | 1 |
| 64 | circular | after the last waypoint it goes to the first | 49 | 194 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 46 | 186 | 9, 13 | 1 |
| 2 | circular | after the last waypoint it goes to the first | 27 | 246 | none | 1 |
| 52 | circular | after the last waypoint it goes to the first | 59 | 180 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 54 | 205 | none | 1 |
| 53 | circular | after the last waypoint it goes to the first | 52 | 212 | none | 1 |
| 34 | circular | after the last waypoint it goes to the first | 61 | 207 | none | 1 |
| 35 | circular | after the last waypoint it goes to the first | 45 | 224 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 56 | 287 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 89 | 201 | 83 | 1 |
| 41 | circular | after the last waypoint it goes to the first | 47 | 298 | none | 1 |
| 54 | circular | after the last waypoint it goes to the first | 84 | 205 | none | 1 |
| 36 | circular | after the last waypoint it goes to the first | 49 | 198 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 57 | 294 | none | 1 |
| 37 | circular | after the last waypoint it goes to the first | 82 | 212 | none | 1 |
| 65 | circular | after the last waypoint it goes to the first | 33 | 343 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 70 | 188 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 38 | 244 | none | 1 |
| 55 | circular | after the last waypoint it goes to the first | 92 | 176 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 50 | 206 | 9 | 1 |
| 10 | circular | after the last waypoint it goes to the first | 30 | 271 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 49 | 156 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 34 | 262 | none | 1 |
| 56 | circular | after the last waypoint it goes to the first | 37 | 214 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 33 | 239 | none | 1 |
| 38 | circular | after the last waypoint it goes to the first | 63 | 258 | 12 | 1 |
| 57 | circular | after the last waypoint it goes to the first | 36 | 151 | none | 1 |
| 42 | circular | after the last waypoint it goes to the first | 36 | 181 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 27 | 225 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 20 | 277 | none | 1 |
| 16 | circular | after the last waypoint it goes to the first | 48 | 273 | 37 | 1 |
| 17 | circular | after the last waypoint it goes to the first | 82 | 203 | none | 1 |
| 66 | circular | after the last waypoint it goes to the first | 29 | 161 | none | 1 |
| 43 | circular | after the last waypoint it goes to the first | 68 | 216 | none | 1 |
| 44 | circular | after the last waypoint it goes to the first | 27 | 170 | none | 1 |
| 45 | circular | after the last waypoint it goes to the first | 29 | 256 | none | 1 |
| 67 | circular | after the last waypoint it goes to the first | 97 | 290 | none | 1 |
| 68 | circular | after the last waypoint it goes to the first | 105 | 282 | none | 1 |
| 69 | circular | after the last waypoint it goes to the first | 32 | 203 | none | 1 |
| 39 | circular | after the last waypoint it goes to the first | 70 | 217 | none | 1 |
| 18 | circular | after the last waypoint it goes to the first | 32 | 198 | none | 1 |
| 19 | circular | after the last waypoint it goes to the first | 73 | 274 | none | 1 |
| 20 | circular | after the last waypoint it goes to the first | 26 | 143 | none | 1 |
| 21 | circular | after the last waypoint it goes to the first | 31 | 241 | none | 1 |
| 22 | circular | after the last waypoint it goes to the first | 59 | 190 | none | 1 |
| 23 | circular | after the last waypoint it goes to the first | 132 | 267 | 59 | 1 |
| 70 | circular | after the last waypoint it goes to the first | 47 | 166 | none | 1 |
| 24 | circular | after the last waypoint it goes to the first | 32 | 179 | none | 1 |
| 46 | circular | after the last waypoint it goes to the first | 50 | 218 | none | 1 |
| 47 | circular | after the last waypoint it goes to the first | 40 | 305 | none | 1 |
| 58 | circular | after the last waypoint it goes to the first | 54 | 245 | none | 1 |
| 25 | circular | after the last waypoint it goes to the first | 46 | 216 | none | 1 |
| 40 | circular | after the last waypoint it goes to the first | 36 | 112 | none | 1 |
| 71 | circular | after the last waypoint it goes to the first | 69 | 290 | none | 1 |
| 26 | circular | after the last waypoint it goes to the first | 37 | 191 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 42 | 146 | none | 1 |
| 28 | circular | after the last waypoint it goes to the first | 52 | 185 | none | 1 |
| 48 | circular | after the last waypoint it goes to the first | 70 | 226 | none | 1 |
| 49 | circular | after the last waypoint it goes to the first | 70 | 278 | none | 1 |
| 72 | circular | after the last waypoint it goes to the first | 58 | 181 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 65 | 166 | none | 1 |
| 50 | circular | after the last waypoint it goes to the first | 61 | 307 | none | 1 |
| 73 | circular | after the last waypoint it goes to the first | 53 | 226 | none | 1 |
| 74 | circular | after the last waypoint it goes to the first | 69 | 204 | none | 1 |
| 59 | circular | after the last waypoint it goes to the first | 59 | 205 | none | 1 |
| 75 | circular | after the last waypoint it goes to the first | 65 | 233 | none | 1 |
| 76 | circular | after the last waypoint it goes to the first | 74 | 216 | none | 1 |
| 60 | circular | after the last waypoint it goes to the first | 52 | 308 | none | 1 |
| 61 | circular | after the last waypoint it goes to the first | 50 | 216 | none | 1 |
| 62 | circular | after the last waypoint it goes to the first | 55 | 210 | none | 1 |
| 51 | circular | after the last waypoint it goes to the first | 59 | 229 | none | 1 |
| 63 | circular | after the last waypoint it goes to the first | 82 | 228 | none | 1 |
| 77 | circular | after the last waypoint it goes to the first | 44 | 195 | none | 1 |
| 78 | circular | after the last waypoint it goes to the first | 30 | 177 | none | 1 |
| 30 | circular | after the last waypoint it goes to the first | 83 | 315 | 29 | 1 |
| 31 | circular | after the last waypoint it goes to the first | 42 | 296 | none | 1 |
| 32 | circular | after the last waypoint it goes to the first | 101 | 192 | 46 | 1 |
| 79 | circular | after the last waypoint it goes to the first | 49 | 231 | none | 1 |
| 81 | circular | after the last waypoint it goes to the first | 21 | 210 | none | 1 |
| 80 | circular | after the last waypoint it goes to the first | 29 | 210 | none | 1 |
| 84 | oneWayRepop | despawns at the end and starts its respawn timer | 74 | 270 | none | 1 |
| 85 | patrol | reverses at each end | 4 | 654 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
