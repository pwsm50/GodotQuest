# Temple of Solusek Ro (`soltemple`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Era: opened 1999-10-13 (high confidence). Patch note says the zone is available through the optional patch. One line of the same fan timeline sits near a September entry, so the October patch date is preferred.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 48 | 48 |
| Path grids | 6 (118 waypoints) | 6 |
| Same place within 5 units | 45 | |
| Groups with several entries | 2 of 28 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 5 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 26, questNpc 19, named 2, merchant 1.

Respawn seconds in TAKP: 1200 (47), 3600 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 48 of 48 TAKP points. The next best convention supports 29. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 48 have geometry overhead, and 48 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/templesro) (original date not shown, page edited by its current maintainer Aug 18th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Temple_of_Solusek_Ro) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 5:00 rough, and warns that it is unreliable. TAKP's most common timer is 1200 s. Notables with no match: See Below.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Terblyn Zelbus | 80039 | 34 | 444, -72, 16 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Lord Searfire | 80003 | 40 | 482, 88, 31 | - |
| Lon the Redeemed | 80007 | 45 | 553, -16, 19 | - |
| Walthin Fireweaver | 80011 | 34-36 | 430, -53, 3 | - |
| Cryssia Stardreamer | 80012 | 34-36 | 417, -43, 3 | - |
| Ostorm | 80013 | 34-36 | 437, -78, 32 | - |
| Vilissia | 80014 | 34-36 | 434, -79, 18 | - |
| Vira | 80015 | 34-36 | 411, 91, 16 | - |
| Vurgo | 80016 | 34-36 | 356, 91, 18 | - |
| Syllina | 80017 | 34-36 | 319, 79, 17 | - |
| Tazgar | 80022 | 44 | 500, 7, -35 | - |
| Solomen | 80023 | 35 | 426, 80, 32 | - |
| Genni | 80024 | 34-36 | 434, -64, 32 | - |
| Sultin | 80025 | 34-36 | 385, 77, 17 | - |
| Romar Sunto | 80026 | 34-36 | 393, 90, 18 | - |
| Blaize the Radiant | 80030 | 40 | 417, -22, 4 | - |
| Gavel the Temperant | 80031 | 40 | 417, 36, 3 | - |
| Gardern | 80034 | 34-36 | 433, -60, 18 | - |
| Joyce | 80035 | 34-36 | 433, 77, 18 | - |
| Lord Lyfyx of Burwood | 80038 | 45 | 437, 89, 18 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a keeper | mob | 80032, 80043, 80044, 80045, 80046, 80047, 80048 | 34-36 | 11 |
| a seeker | mob | 80002, 80028, 80041 | 34-36 | 7 |
| a ward of ro | mob | 80004 | 34-36 | 6 |
| an undead knight | mob | 80000, 80001 | 35-40 | 2 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Torzan Searfire | 35-35 | fixed (later era) | g80010: 351729 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Moltak | 1-1 | fixed (later era) | g80027: 351755 |  | 100 | 0 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: soltemple/80002.lua:13 | a plasmatic priest (80042) | ?, ?, ? | 0 |
| takp-quests: soltemple/an_incarnate.lua:5 | an incarnate (80005) | ?, ?, ? | 0 |
| takp-quests: soltemple/an_incarnate.lua:7 | an incarnate (80005) | ?, ?, ? | 0 |
| takp-quests: soltemple/an_incarnate.lua:8 | an incarnate (80005) | ?, ?, ? | 0 |
| takp-quests: soltemple/a_keeper.lua:2 | a blazing elemental (80040) | ?, ?, ? | 0 |
| takp-quests: soltemple/a_ward_of_ro.lua:5 | an incarnate (80005) | ?, ?, ? | 0 |
| takp-quests: soltemple/a_ward_of_ro.lua:7 | an incarnate (80005) | ?, ?, ? | 0 |
| takp-quests: soltemple/a_ward_of_ro.lua:8 | an incarnate (80005) | ?, ?, ? | 0 |
| peq-quests: soltemple/80002.lua:48 | a plasmatic priest (80042) | ?, ?, ? | 0 |
| peq-quests: soltemple/an_incarnate.lua:6 | a keeper (80043) | ?, ?, ? | 0 |
| peq-quests: soltemple/an_incarnate.lua:8 | a keeper (80043) | ?, ?, ? | 0 |
| peq-quests: soltemple/an_incarnate.lua:9 | a keeper (80043) | ?, ?, ? | 0 |
| peq-quests: soltemple/a_keeper.lua:2 | a blazing elemental (80040) | ?, ?, ? | 0 |
| peq-quests: soltemple/a_ward_of_ro.lua:4 | a keeper (80043) | ?, ?, ? | 0 |
| peq-quests: soltemple/a_ward_of_ro.lua:6 | a keeper (80043) | ?, ?, ? | 0 |
| peq-quests: soltemple/a_ward_of_ro.lua:7 | a keeper (80043) | ?, ?, ? | 0 |

## Conditions and clock

Condition 1 SolTNight; Condition 2 SolTDay. EnableDay: hour 9, sets condition 2 to 1; DisableDay: hour 21, sets condition 2 to 0; EnableNight: hour 21, sets condition 1 to 1; DisableNight: hour 9, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 2 | patrol | reverses at each end | 28 | 44 | none | 1 |
| 3 | patrol | reverses at each end | 18 | 44 | none | 1 |
| 6 | patrol | reverses at each end | 10 | 35 | none | 1 |
| 5 | patrol | reverses at each end | 9 | 46 | none | 1 |
| 4 | patrol | reverses at each end | 23 | 52 | none | 1 |
| 1 | patrol | reverses at each end | 30 | 48 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
