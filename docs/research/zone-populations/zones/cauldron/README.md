# Dagnor's Cauldron (`cauldron`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 95 | 70 |
| Path grids | 1 (326 waypoints) | 36 |
| Same place within 5 units | 16 | |
| Groups with several entries | 7 of 21 | |
| Linked pools | 1 | not in export |
| Points gated to a later expansion | 2 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 86, questNpc 6, merchant 1, named 1, invisibleTrigger 1.

Respawn seconds in TAKP: 360 (92), 10 (2), 1080 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 46 of 95 TAKP points. The next best convention supports 4. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

46 points are in water, 2 have geometry overhead, and 95 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/dagnor.html) (text 06/03/01, map 11/2/99). Listed types with no name match in either database: none. Listed notable NPCs with no match: Gundalthar Izuran, Corium Darkblade.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Dagnor%27s_Cauldron) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says nothing, and warns that it is unreliable. TAKP's most common timer is 360 s. Notables with no match: Captain Klunga.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Conium Darkblade | 70002 | 40 | -235, -825, 243 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Elmion Hendrys | 70005 | 20 | 446, 90, 75 | - |
| Nyrien Lyrdarniel | 70006 | 20 | 419, 87, 76 | - |
| Ghilanbiddle Nylwadil | 70007 | 20 | 413, 98, 75 | - |
| Sigan Ilbirkun | 70008 | 20 | 427, 116, 76 | - |
| Jinalis Andir | 70028 | 61 | -466, -2025, 59 | - |
| Llara | 70043 | 32 | -1749, -939, 149 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| an undertow skeleton | mob | 70029, 70062 | 13-15 | 76 |
| a cauldron rat | animal | 70050, 70063 | 4-6 | 76 |
| aqua goblin mariner | mob | 70000, 70004, 70020 | 12-14 | 73 |
| aqua goblin shaman | mob | 70013, 70061 | 15-17 | 71 |
| a shoal serpent | mob | 70018 | 5-9 | 71 |
| aqua goblin tidal lord | mob | 70027 | 22-24 | 71 |
| a sandbar serpent | mob | 70077 | 10-14 | 70 |
| aqua goblin bosun | mob | 70014 | 17-19 | 66 |
| a scalded rat | animal | 70066 | 8-10 | 65 |
| an orc scout | mob | 70011 | 10-12 | 4 |
| a boat | mob | 70030 | 50-50 | 2 |
| an exiled legionnaire | mob | 70001 | 20-20 | 1 |

## Do not render

Llaracom (70058, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| an exiled legionnaire | 20-20 | stationaryPlaceholder | g224160: 326838 | an orc scout 90 | 10 | 0.11 | 1080 | - | partly corroborated, low |
| Dwigus Lowater | 36-36 | roamingPlaceholder (later era) | g222215: 326821, 326834, 326840 and 2 more | aqua goblin tidal lord 20, an undertow skeleton 20, Barnacle Bones 4, a cauldron rat 20, Flotsam 4, Squallslither 4 and 2 more | 4 | 0.23 | 360 | 1 | partly corroborated, low |
| Barnacle Bones | 16-16 | roamingPlaceholder | g222215: 326821, 326834, 326840 and 2 more | Dwigus Lowater 4, aqua goblin tidal lord 20, an undertow skeleton 20, a cauldron rat 20, Flotsam 4, Squallslither 4 and 2 more | 4.17 | 0.24 | 360 | 1 | partly corroborated, low |
| Gundalthur Izuran | 38-42 | fixed | g70048: 326884 |  | 100 | 1.14 | 360 | - | emulator data only, low |
| Flotsam | 10-10 | roamingPlaceholder | g222215: 326821, 326834, 326840 and 2 more | Dwigus Lowater 4, aqua goblin tidal lord 20, an undertow skeleton 20, Barnacle Bones 4, a cauldron rat 20, Squallslither 4 and 2 more | 4.17 | 0.24 | 360 | 1 | partly corroborated, low |
| Squallslither | 14-14 | roamingPlaceholder | g222215: 326821, 326834, 326840 and 2 more | Dwigus Lowater 4, aqua goblin tidal lord 20, an undertow skeleton 20, Barnacle Bones 4, a cauldron rat 20, Flotsam 4 and 2 more | 4.17 | 0.24 | 360 | 1 | partly corroborated, low |
| Jetsam | 12-12 | roamingPlaceholder | g222215: 326821, 326834, 326840 and 2 more | Dwigus Lowater 4, aqua goblin tidal lord 20, an undertow skeleton 20, Barnacle Bones 4, a cauldron rat 20, Flotsam 4 and 2 more | 4.17 | 0.24 | 360 | 1 | partly corroborated, low |
| Bilge Farfathom | 30-30 | linkedPool | g222547: 368148, 368149, 368150 and 3 more | aqua goblin mariner 19, a shoal serpent 18, aqua goblin shaman 18, an undertow skeleton 19, a cauldron rat 18 | 8 | 0.09 | 360 | 1 | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: cauldron/Ghilanbiddle_Nylwadil.lua:32 | Captain Klunga (70072) | -2133, -726, 156 | 0 |
| peq-quests: cauldron/#an_undertow_skeleton.pl:11 | unresolved (computed) | -974.5, 436.4, -343.8 | 6 |
| peq-quests: cauldron/#an_undertow_skeleton.pl:15 | unresolved (computed) | -1123.3, -1194.57, -98.32 | 4 |
| peq-quests: cauldron/#aqua_goblin_mariner.pl:12 | unresolved (computed) | -296.37, -122.31, -349.32 | 5 |
| peq-quests: cauldron/#aqua_goblin_shaman.pl:12 | unresolved (computed) | -974.5, 436.4, -343.8 | 6 |
| peq-quests: cauldron/#aqua_goblin_shaman.pl:15 | unresolved (computed) | -974.5, 436.4, -343.8 | 6 |
| peq-quests: cauldron/#aqua_goblin_shaman.pl:19 | unresolved (computed) | -1123.3, -1194.57, -98.32 | 4 |
| peq-quests: cauldron/#a_cauldron_rat.pl:13 | unresolved (computed) | -974.5, 436.4, -343.8 | 6 |
| peq-quests: cauldron/#a_cauldron_rat.pl:16 | unresolved (computed) | -974.5, 436.4, -343.8 | 6 |
| peq-quests: cauldron/#a_cauldron_rat.pl:20 | unresolved (computed) | -1123.3, -1194.57, -98.32 | 4 |
| peq-quests: cauldron/#Bilge_Farfathom.pl:15 | unresolved (computed) | -296.37, -122.31, -349.32 | 5 |
| peq-quests: cauldron/#Bilge_Farfathom.pl:18 | unresolved (computed) | -974.5, 436.4, -343.8 | 6 |
| peq-quests: cauldron/#Bilge_Farfathom.pl:21 | unresolved (computed) | -848.3, -184.8, 216.3 | 7 |
| peq-quests: cauldron/#Bilge_Farfathom.pl:24 | unresolved (computed) | 612.6, 625.2, 209 | 8 |
| peq-quests: cauldron/#The_Fabled_Bilge_Farfathom.pl:15 | unresolved (computed) | -296.37, -122.31, -349.32 | 5 |
| peq-quests: cauldron/#The_Fabled_Bilge_Farfathom.pl:18 | unresolved (computed) | -974.5, 436.4, -343.8 | 6 |
| peq-quests: cauldron/#The_Fabled_Bilge_Farfathom.pl:21 | unresolved (computed) | -848.3, -184.8, 216.3 | 7 |
| peq-quests: cauldron/#The_Fabled_Bilge_Farfathom.pl:24 | unresolved (computed) | 612.6, 625.2, 209 | 8 |
| peq-quests: cauldron/an_aqua_goblin_mariner.pl:12 | unresolved (computed) | -974.5, 436.4, -343.8 | 6 |
| peq-quests: cauldron/an_aqua_goblin_mariner.pl:15 | unresolved (computed) | -974.5, 436.4, -343.8 | 6 |
| peq-quests: cauldron/an_aqua_goblin_mariner.pl:19 | unresolved (computed) | -1123.3, -1194.57, -98.32 | 4 |
| peq-quests: cauldron/Ghilanbiddle_Nylwadil.lua:38 | Captain Klunga (70072) | -2133.49, -727.05, 154.86 | 0 |
| peq-quests: cauldron/Grimpl_Rustedcog.pl:11 | unresolved (70071) | -1416, -1486, 52 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | random | picks any other waypoint | 326 | 1087 | 9, 10, 11, 12, 13, 14, 48, 49 and 202 more | 76 |

## Problems found

floorMismatch 4, duplicatePoint 12. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
