# Nektulos Forest (`nektulos`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 275 | 447 |
| Path grids | 19 (145 waypoints) | 88 |
| Same place within 5 units | 67 | |
| Groups with several entries | 31 of 51 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 61 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 119, mob 84, named 50, invisibleTrigger 12, guard 6, questNpc 4.

Respawn seconds in TAKP: 150 (185), 350 (46), 180 (12), 360 (12), 1200 (8), 230 (4), 720 (3), 900 (2), 1260 (1), 3600 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 262 of 275 TAKP points. The next best convention supports 52. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

11 points are in water, 1 have geometry overhead, and 275 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/nektulos) (original date not shown, page edited by its current maintainer Aug 18th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Snakes of all types, Halflings of various types, Dark Elf Dragoons and Guards, Shadow Men. Listed notable NPCs with no match: Deputy Leatherfoot.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Nektulos_Forest) zone page timer: 6:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 150 s.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard E`tru | 25010 | 50 | 2325, -989, -4 | - |
| Captain N`Farre | 25026 | 50 | 2289, -991, -5 | - |
| Guard Gvarr | 25050 | 13-17 | 2633, 658, -17 | - |
| Sergeant C`Orm | 25115 | 50 | 2325, -989, -4 | - |
| Guard T`Quetal | 25117 | 13-17 | -1085, -65, -7 | - |
| Guard N`Lan | 25406 | 13-17 | -1085, -15, -7 | - |
| Guard V`Lex | 25438 | 13-17 | -1085, -15, -7 | - |
| Guard T`Aba | 25439 | 13-17 | -817, -20, -7 | - |
| Guard F`Losta | 25440 | 13-17 | -817, -74, -7 | - |
| Guard E`Brona | 25442 | 13-17 | -817, -20, -7 | - |
| Guard X`Onnu | 25443 | 13-17 | -1085, -65, -7 | - |
| Guard Z`Den | 25444 | 13-17 | 2633, 658, -17 | - |
| Guard V`Ehn | 25445 | 13-17 | 2633, 658, -17 | - |
| Guard D`Zel | 25446 | 13-17 | 2633, 658, -17 | - |
| Sergeant J`Narus | 25449 | 23-27 | -817, -74, -7 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Leatherfoot Deputy | 25012 | 20 | -812, 1184, -6 | 7 |
| Leatherfoot Deputy | 25013 | 30 | -812, 1184, -6 | 7 |
| Leatherfoot Deputy | 25014 | 10 | -812, 1184, -6 | 7 |
| Travis Two Tone | 25063 | 25 | -2230, -306, -5 | - |
| Venenzi Oberzendi | 25113 | 50 | -1073, -685, -6 | - |
| Kirak Vil | 25301 | 56 | 1300, -596, -8 | 6 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a tree snake | animal | 25328 | 4-6 | 83 |
| a shadow wolf | animal | 25339 | 3-5 | 74 |
| a black bear | animal | 25327 | 3-5 | 69 |
| a large spider | animal | 25018 | 2-4 | 68 |
| a large araneidae | mob | 25329 | 2-4 | 68 |
| a black mamba | mob | 25333 | 7-9 | 66 |
| a skeleton | mob | 25325 | 4-6 | 60 |
| a moss snake | animal | 25314 | 1-1 | 57 |
| a decaying skeleton | mob | 25322 | 1-1 | 54 |
| a black wolf | animal | 25311 | 1-1 | 49 |
| a fire beetle | animal | 25020 | 2-2 | 47 |
| a pyre beetle | animal | 25315 | 2-2 | 47 |
| a garter snake | animal | 25316 | 1-3 | 47 |
| an araneidae spiderling | animal | 25003 | 1-3 | 39 |
| a spiderling | animal | 25017 | 1-3 | 39 |
| a willowisp | mob | 25342 | 9-11 | 38 |
| a deathfist legionnaire | mob | 25379 | 7-9 | 23 |
| a deathfist scout | mob | 25004 | 4-6 | 17 |
| a deathfist templar | mob | 25061 | 8-10 | 17 |
| a young kodiak | mob | 25019 | 9-11 | 14 |
| a basilisk hatchling | mob | 25326 | 8-10 | 14 |
| a darkwater piranha | animal | 25102 | 11-15 | 11 |
| a large piranha | animal | 25397 | 10-14 | 11 |
| a stone guardian | mob | 25021 | 13-17 | 8 |
| an iron guardian | mob | 25022 | 18-22 | 8 |
| an ash drakeling | mob | 25198 | 3-5 | 8 |
| a shadowed man | mob | 25000, 25001, 25008, 25431 | 24-26 | 6 |
| a decaying councilman | mob | 25346 | 7-9 | 5 |
| a decaying initiate | mob | 25354 | 7-9 | 5 |
| a calcified skeleton | mob | 25031 | 4-6 | 4 |
| a rotting citizen | mob | 25124, 25434 | 7-11 | 4 |
| a zombie | mob | 25432 | 6-10 | 2 |
| a bixie | mob | 25024 | 1-1 | 1 |
| orc runner | mob | 25025 | 7-9 | 1 |
| a lesser mummy | mob | 25048 | 10-12 | 1 |
| a greater skeleton | mob | 25355 | 7-9 | 1 |

## Do not render

an invis placeholder (25361, race 127, body type 66), The ashen ground (25363, race 127, body type 67).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Master Whoopal | 13-13 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Quester Dunden 8, Initiate Hart 8, Initiate Guanin 8, Initiate Pool 8, Initiate Umbra 8, Initiate Rambel 8 and 6 more | 8 | 0.26 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |
| High Chief Deroslan | 11-13 | stationaryPlaceholder (later era) | g223459: 342048, 342066 | a deathfist legionnaire 90 | 10 | 0 | 350 | - | emulator data only, low |
| High Chief Ferilsars | 11-13 | stationaryPlaceholder (later era) | g223460: 342056, 342073 | a deathfist legionnaire 90 | 10 | 0 | 350 | - | emulator data only, low |
| High Chief Wasolors | 11-13 | stationaryPlaceholder (later era) | g223461: 342126, 342167 | a deathfist legionnaire 90 | 10 | 0 | 350 | - | emulator data only, low |
| Dragoon J`len | 50-50 | stationaryPlaceholder | g25026: 341951 | Captain N`Farre 50 | 50 | 0.23 | 150 | - | emulator data only, low |
| Guard E`tru | 50-50 | stationaryPlaceholder | g25115: 342180 | Sergeant C`Orm 34, Dragoon TSanne 33 | 33 | 0.15 | 150 | - | emulator data only, low |
| An Undead Annalkeeper | 10-12 | roamingPlaceholder (later era) | g223885: 341999, 342046, 342060 and 2 more | An Undead Steward 20, a decaying skeleton 20, a decaying councilman 20, a decaying initiate 20 | 20 | 0 | 150 | - | emulator data only, low |
| Leatherfoot Deputy | 10-30 | roamingPlaceholder | g25087: 342011 | Leatherfoot medic 10, Leatherfoot medic 20 | 70 | 0.33 | 360 | 7 | emulator data only, low |
| Leatherfoot medic | 15-20 | roamingPlaceholder | g25087: 342011 | Leatherfoot Deputy 20, Leatherfoot Deputy 30, Leatherfoot Deputy 20 | 30 | 0.14 | 360 | 7 | emulator data only, low |
| Jossle | 8-10 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Himmel 8, Gollee 7, Snitch 7, Forley 7, Hamer 7, Bink 7 and 7 more | 8 | 0.19 | 350 | - | emulator data only, low |
| An Undead Steward | 10-12 | roamingPlaceholder (later era) | g223885: 341999, 342046, 342060 and 2 more | An Undead Annalkeeper 20, a decaying skeleton 20, a decaying councilman 20, a decaying initiate 20 | 20 | 0 | 150 | - | emulator data only, low |
| orc runner | 7-9 | roamingPlaceholder | g448177: 11448873 | a bixie 75 | 25 | 0.12 | 3600 | 20 | emulator data only, low |
| Captain N`Farre | 50-50 | stationaryPlaceholder | g25026: 341951 | Dragoon J`len 50 | 50 | 0.23 | 150 | - | emulator data only, low |
| a calcified skeleton | 4-6 | stationaryPlaceholder (later era) | g25031: 341952, 341979, 342064 and 1 more | a skeleton 100 | 50 | 0.93 | 150 | - | emulator data only, low |
| Initiate of Rodcet | 2-4 | fixed (later era) | g25039: 341960, 342067 |  | 100 | 0 | 180 | - | emulator data only, low |
| An Arcane Shapeshifter | 8-10 | fixed (later era) | g25047: 341968, 342133 |  | 100 | 0 | 180 | - | emulator data only, low |
| Guard Gvarr | 13-17 | stationaryPlaceholder | g25050: 342034 | Guard Z`Den 25, Guard V`Ehn 25, Guard D`Zel 25 | 25 | 0.12 | 360 | - | emulator data only, low |
| Travis Two Tone | 25-25 | fixed | g25063: 342182 |  | 100 | 0.47 | 1260 | - | emulator data only, low |
| Quester Dunden | 9-11 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Master Whoopal 8, Initiate Hart 8, Initiate Guanin 8, Initiate Pool 8, Initiate Umbra 8, Initiate Rambel 8 and 6 more | 8 | 0.26 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |
| Himmel | 8-10 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Gollee 7, Snitch 7, Forley 7, Hamer 7, Bink 7 and 7 more | 8 | 0.19 | 350 | - | emulator data only, low |
| Leatherfoot Corporal | 2-4 | fixed | g25084: 342141, 342145, 342162 |  | 100 | 1.4 | 360 | - | emulator data only, low |
| Gollee | 6-10 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Himmel 8, Snitch 7, Forley 7, Hamer 7, Bink 7 and 7 more | 7 | 0.16 | 350 | - | emulator data only, low |
| Snitch | 6-10 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Himmel 8, Gollee 7, Forley 7, Hamer 7, Bink 7 and 7 more | 7 | 0.16 | 350 | - | emulator data only, low |
| Slarin K`Vekn | 15-15 | fixed (later era) | g25101: 342149 |  | 100 | 0 | 150 | - | emulator data only, low |
| Hetha V`Syph | 15-15 | fixed (later era) | g25112: 342142 |  | 100 | 0 | 150 | - | emulator data only, low |
| Sergeant C`Orm | 50-50 | stationaryPlaceholder | g25115: 342180 | Guard E`tru 33, Dragoon TSanne 33 | 34 | 0.16 | 150 | - | emulator data only, low |
| Guard T`Quetal | 13-17 | stationaryPlaceholder | g25117: 342039 | Corporal J`Rais 20, Guard X`Onnu 40 | 40 | 0.19 | 360 | - | emulator data only, low |
| Corporal D`Abth | 18-22 | stationaryPlaceholder | g25123: 342022 | Dragoon X`Lottl 10, Guard F`Losta 40, Sergeant J`Narus 20 | 30 | 0.14 | 360 | - | emulator data only, low |
| An Arcane Incantator | 2-4 | fixed (later era) | g25160: 342081, 342086, 342173 |  | 100 | 0 | 180 | - | emulator data only, low |
| Missionary of Rodcet | 8-10 | fixed (later era) | g25169: 342090, 342091 |  | 100 | 0 | 180 | - | emulator data only, low |
| Leatherfoot Sergeant | 8-10 | fixed | g25229: 342150, 342157 |  | 100 | 0.93 | 720 | - | emulator data only, low |
| Kirak Vil | 56-56 | fixed (later era) | g25301: 342177 |  | 100 | 0 | 604800 ± 21600 | 6 | emulator data only, low |
| Leatherfoot Scout | 1-3 | fixed | g25341: 342051, 342087, 342125 and 2 more |  | 100 | 2.34 | 900, 360 | 8 | emulator data only, low |
| Leatherfoot Captain | 10-10 | fixed | g25352: 342179 |  | 100 | 0.47 | 720 | - | emulator data only, low |
| a greater skeleton | 7-9 | stationaryPlaceholder (later era) | g25355: 342063 | a zombie 100 | 50 | 0.23 | 150 | - | emulator data only, low |
| An Arcane Elementalist | 5-9 | fixed (later era) | g25362: 342062, 342082, 342151 |  | 100 | 0 | 180 | - | emulator data only, low |
| Disciple of Rodcet | 4-6 | fixed (later era) | g25374: 341950, 342094 |  | 100 | 0 | 150 | - | emulator data only, low |
| Initiate Hart | 5-5 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Master Whoopal 8, Quester Dunden 8, Initiate Guanin 8, Initiate Pool 8, Initiate Umbra 8, Initiate Rambel 8 and 6 more | 8 | 0.26 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |
| Initiate Guanin | 6-10 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Master Whoopal 8, Quester Dunden 8, Initiate Hart 8, Initiate Pool 8, Initiate Umbra 8, Initiate Rambel 8 and 6 more | 8 | 0.26 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |
| Initiate Pool | 6-10 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Master Whoopal 8, Quester Dunden 8, Initiate Hart 8, Initiate Guanin 8, Initiate Umbra 8, Initiate Rambel 8 and 6 more | 8 | 0.26 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |
| Initiate Umbra | 6-10 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Master Whoopal 8, Quester Dunden 8, Initiate Hart 8, Initiate Guanin 8, Initiate Pool 8, Initiate Rambel 8 and 6 more | 8 | 0.26 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |
| Initiate Rambel | 5-5 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Master Whoopal 8, Quester Dunden 8, Initiate Hart 8, Initiate Guanin 8, Initiate Pool 8, Initiate Umbra 8 and 6 more | 8 | 0.26 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |
| Initiate Abber | 5-5 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Master Whoopal 8, Quester Dunden 8, Initiate Hart 8, Initiate Guanin 8, Initiate Pool 8, Initiate Umbra 8 and 6 more | 8 | 0.26 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |
| Guard N`Lan | 13-17 | stationaryPlaceholder | g25406: 342044 | Dragoon V`tai 10, Guard V`Lex 35, Corporal X`Tis 20 | 35 | 0.16 | 360 | - | emulator data only, low |
| Forley | 8-10 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Himmel 8, Gollee 7, Snitch 7, Hamer 7, Bink 7 and 7 more | 7 | 0.16 | 350 | - | emulator data only, low |
| Hamer | 8-10 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Himmel 8, Gollee 7, Snitch 7, Forley 7, Bink 7 and 7 more | 7 | 0.16 | 350 | - | emulator data only, low |
| a zombie | 6-10 | stationaryPlaceholder | g25355: 342063 | a greater skeleton 100 | 100 | 0.47 | 150 | - | emulator data only, low |
| a zombie | 6-10 | fixed | g25432: 342117 |  | 100 | 0.47 | 230 | - | emulator data only, low |
| Dragoon TSanne | 50-50 | stationaryPlaceholder | g25115: 342180 | Guard E`tru 33, Sergeant C`Orm 34 | 33 | 0.15 | 150 | - | emulator data only, low |
| Dragoon X`Lottl | 33-37 | stationaryPlaceholder | g25123: 342022 | Corporal D`Abth 30, Guard F`Losta 40, Sergeant J`Narus 20 | 10 | 0.05 | 360 | - | emulator data only, low |
| Dragoon V`tai | 35-35 | stationaryPlaceholder | g25406: 342044 | Guard N`Lan 35, Guard V`Lex 35, Corporal X`Tis 20 | 10 | 0.05 | 360 | - | emulator data only, low |
| Guard V`Lex | 13-17 | stationaryPlaceholder | g25406: 342044 | Guard N`Lan 35, Dragoon V`tai 10, Corporal X`Tis 20 | 35 | 0.16 | 360 | - | emulator data only, low |
| Guard T`Aba | 13-17 | stationaryPlaceholder | g225865: 369636 | Guard E`Brona 40, Corporal X`Horn 20 | 40 | 0.19 | 360 | - | emulator data only, low |
| Guard F`Losta | 13-17 | stationaryPlaceholder | g25123: 342022 | Corporal D`Abth 30, Dragoon X`Lottl 10, Sergeant J`Narus 20 | 40 | 0.19 | 360 | - | emulator data only, low |
| Corporal J`Rais | 18-22 | stationaryPlaceholder | g25117: 342039 | Guard T`Quetal 40, Guard X`Onnu 40 | 20 | 0.09 | 360 | - | emulator data only, low |
| Guard E`Brona | 13-17 | stationaryPlaceholder | g225865: 369636 | Guard T`Aba 40, Corporal X`Horn 20 | 40 | 0.19 | 360 | - | emulator data only, low |
| Guard X`Onnu | 13-17 | stationaryPlaceholder | g25117: 342039 | Guard T`Quetal 40, Corporal J`Rais 20 | 40 | 0.19 | 360 | - | emulator data only, low |
| Guard Z`Den | 13-17 | stationaryPlaceholder | g25050: 342034 | Guard Gvarr 25, Guard V`Ehn 25, Guard D`Zel 25 | 25 | 0.12 | 360 | - | emulator data only, low |
| Guard V`Ehn | 13-17 | stationaryPlaceholder | g25050: 342034 | Guard Gvarr 25, Guard Z`Den 25, Guard D`Zel 25 | 25 | 0.12 | 360 | - | emulator data only, low |
| Guard D`Zel | 13-17 | stationaryPlaceholder | g25050: 342034 | Guard Gvarr 25, Guard Z`Den 25, Guard V`Ehn 25 | 25 | 0.12 | 360 | - | emulator data only, low |
| Corporal X`Horn | 18-22 | stationaryPlaceholder | g225865: 369636 | Guard T`Aba 40, Guard E`Brona 40 | 20 | 0.09 | 360 | - | emulator data only, low |
| Corporal X`Tis | 18-22 | stationaryPlaceholder | g25406: 342044 | Guard N`Lan 35, Dragoon V`tai 10, Guard V`Lex 35 | 20 | 0.09 | 360 | - | emulator data only, low |
| Sergeant J`Narus | 23-27 | stationaryPlaceholder | g25123: 342022 | Corporal D`Abth 30, Dragoon X`Lottl 10, Guard F`Losta 40 | 20 | 0.09 | 360 | - | emulator data only, low |
| Neophyte Halle | 4-6 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Master Whoopal 8, Quester Dunden 8, Initiate Hart 8, Initiate Guanin 8, Initiate Pool 8, Initiate Umbra 8 and 6 more | 8 | 0.26 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |
| Neophyte Edel | 4-6 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Master Whoopal 8, Quester Dunden 8, Initiate Hart 8, Initiate Guanin 8, Initiate Pool 8, Initiate Umbra 8 and 6 more | 7 | 0.23 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |
| Neophyte Hazel | 4-6 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Master Whoopal 8, Quester Dunden 8, Initiate Hart 8, Initiate Guanin 8, Initiate Pool 8, Initiate Umbra 8 and 6 more | 7 | 0.23 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |
| Bink | 8-10 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Himmel 8, Gollee 7, Snitch 7, Forley 7, Hamer 7 and 7 more | 7 | 0.16 | 350 | - | emulator data only, low |
| Cannix | 8-10 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Himmel 8, Gollee 7, Snitch 7, Forley 7, Hamer 7 and 7 more | 7 | 0.16 | 350 | - | emulator data only, low |
| Foley | 8-10 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Himmel 8, Gollee 7, Snitch 7, Forley 7, Hamer 7 and 7 more | 7 | 0.16 | 350 | - | emulator data only, low |
| Gammer | 9-11 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Himmel 8, Gollee 7, Snitch 7, Forley 7, Hamer 7 and 7 more | 7 | 0.16 | 350 | - | emulator data only, low |
| Klimmer | 9-11 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Himmel 8, Gollee 7, Snitch 7, Forley 7, Hamer 7 and 7 more | 7 | 0.16 | 350 | - | emulator data only, low |
| Mardoon | 6-8 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Himmel 8, Gollee 7, Snitch 7, Forley 7, Hamer 7 and 7 more | 7 | 0.16 | 350 | - | emulator data only, low |
| Rauner | 8-10 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Himmel 8, Gollee 7, Snitch 7, Forley 7, Hamer 7 and 7 more | 7 | 0.16 | 350 | - | emulator data only, low |
| Rollis | 8-10 | stationaryPlaceholder | g25421: 342007, 342021, 342068 and 7 more | Jossle 8, Himmel 8, Gollee 7, Snitch 7, Forley 7, Hamer 7 and 7 more | 7 | 0.16 | 350 | - | emulator data only, low |
| Quester Hannil | 9-11 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Master Whoopal 8, Quester Dunden 8, Initiate Hart 8, Initiate Guanin 8, Initiate Pool 8, Initiate Umbra 8 and 6 more | 7 | 0.23 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |
| Quester Hannin | 9-11 | roamingPlaceholder | g25393: 342032, 342035, 342037 and 4 more | Master Whoopal 8, Quester Dunden 8, Initiate Hart 8, Initiate Guanin 8, Initiate Pool 8, Initiate Umbra 8 and 6 more | 7 | 0.23 | 350 | 2, 4, 1, 5, 3 | emulator data only, low |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 7 | randomCenterPoint | alternates between centre-flagged and other waypoints | 9 | 1426 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 5 | 164 | 1, 2, 4, 5 | 1 |
| 4 | circular | after the last waypoint it goes to the first | 4 | 68 | 1, 2, 3 | 1 |
| 1 | circular | after the last waypoint it goes to the first | 9 | 108 | 3, 4, 5, 6, 7, 8 | 1 |
| 8 | patrol | reverses at each end | 3 | 573 | 3 | 2 |
| 9 | circular | after the last waypoint it goes to the first | 6 | 360 | 1, 2, 3, 4, 5, 6 | 1 |
| 5 | circular | after the last waypoint it goes to the first | 4 | 164 | 1, 4 | 1 |
| 3 | circular | after the last waypoint it goes to the first | 6 | 107 | 2, 3, 4, 5, 6 | 1 |
| 10 | circular | after the last waypoint it goes to the first | 12 | 242 | 1, 2, 3, 4, 5, 6, 7, 8 and 4 more | 1 |
| 16 | circular | after the last waypoint it goes to the first | 9 | 220 | 1, 2, 3, 4, 5, 6, 7, 8 and 1 more | 1 |
| 15 | circular | after the last waypoint it goes to the first | 9 | 225 | 1, 2, 3, 4, 5, 6, 7, 8 and 1 more | 1 |
| 17 | circular | after the last waypoint it goes to the first | 7 | 255 | 1, 2, 3, 4, 5, 6, 7 | 1 |
| 11 | circular | after the last waypoint it goes to the first | 8 | 200 | 1, 2, 3, 4, 5, 6, 7, 8 | 1 |
| 12 | circular | after the last waypoint it goes to the first | 12 | 192 | 1, 2, 3, 4, 5, 6, 7, 8 and 4 more | 1 |
| 19 | circular | after the last waypoint it goes to the first | 4 | 169 | 1, 2, 3, 4 | 1 |
| 14 | circular | after the last waypoint it goes to the first | 8 | 276 | 1, 2, 3, 4, 5, 6, 7, 8 | 1 |
| 13 | circular | after the last waypoint it goes to the first | 6 | 173 | 1, 2, 3, 4, 5, 6 | 1 |
| 18 | circular | after the last waypoint it goes to the first | 4 | 212 | 1, 2, 3, 4 | 1 |
| 20 | oneWayRepop | despawns at the end and starts its respawn timer | 20 | 329 | none | 1 |

## Problems found

weightSum 14, missingGrid 1, duplicatePoint 4, floorMismatch 3. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
