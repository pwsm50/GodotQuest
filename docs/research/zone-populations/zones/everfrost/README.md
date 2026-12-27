# Everfrost Peaks (`everfrost`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 253 | 13 |
| Path grids | 73 (2937 waypoints) | 9 |
| Same place within 5 units | 3 | |
| Groups with several entries | 16 of 48 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 6 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 166, animal 59, questNpc 11, named 8, guard 4, merchant 3, trainer 1, invisibleTrigger 1.

Respawn seconds in TAKP: 360 (103), 150 (67), 1200 (35), 350 (15), 190 (10), 410 (6), 635 (5), 365 (4), 380 (3), 27000 ± 1800 (2). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 244 of 253 TAKP points. The next best convention supports 26. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

4 points are in water, 37 have geometry overhead, and 253 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/everfrost) (original date not shown, page edited by its current maintainer Aug 16th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Snow Spiderlings, Snow Spiders (Large and Giant), Ice Goblin Shamans, Snow Orc Mountaineers, Mammoth Calves, Woolly Mammoth  Calves, Woolly Mammoths, Corrupt Mammoths, Tainted Mammoths. Listed notable NPCs with no match: several barbarians involved in quests.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Everfrost_Peaks) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 360 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Starn Bearjumper | 30070 | 45 | 2871, -3430, -36 | - |
| Seria O`Danos | 30077 | 45 | 3608, 701, 5 | - |
| Dansie McVicker | 30078 | 45 | 3638, 697, 4 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Sulon McMoor | 30071 | 61 | 4776, -3188, -97 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| a scrawny gnoll guard | 30013 | 3-5 | -2611, -325, -11; -2542, -264, 4; -2378, -328, 2 and 1 more | - |
| a gnoll guard | 30221 | 3-5 | -2611, -325, -11; -2542, -264, 4; -2378, -328, 2 and 1 more | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Snowflake | 30049 | 7-9 | 2022, -1160, -62 | - |
| Bryndin McMill | 30059 | 2-4 | 2038, -1153, -59 | - |
| Arnis McLish | 30060 | 2-4 | -1599, -168, -59 | 76 |
| Tundra Jack | 30061 | 47 | 2057, -3837, -59 | 153 |
| Iceberg | 30062 | 35 | 2033, -3840, -59 | - |
| Eichvul | 30064 | 22 | 2816, -6277, -56 | - |
| Sulgar | 30065 | 50 | 3032, -2394, -60 | - |
| Trankia | 30068 | 47 | 3031, -2380, -59 | - |
| Lich of Miragul | 30093 | 45 | 4228, -4477, -98 | 204 |
| Megan OReilly | 30097 | 2-4 | 2062, -3872, -59 | 91 |
| Karg IceBear | 30100 | 35 | 2096, -4553, -62 | 205 |
| Talin ODonal | 30108 | 2-4 | 3618, 669, 4 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a snow leopard | animal | 30010 | 7-9 | 118 |
| a snow orc trooper | mob | 30031 | 7-9 | 118 |
| a wooly mammoth | mob | 30091, 30243 | 22-26 | 109 |
| ice boned skeleton | mob | 30051 | 12-14 | 80 |
| a snow orc shaman | mob | 30018 | 15-15 | 71 |
| a giant wooly spider | animal | 30054 | 7-9 | 70 |
| a wooly mammoth calf | animal | 30080 | 10-14 | 70 |
| an orcish mountaineer | mob | 30240 | 11-15 | 70 |
| an ice goblin whelp | mob | 30003 | 1-1 | 69 |
| a polar bear cub | animal | 30009 | 2-2 | 61 |
| a decaying skeleton | mob | 30000 | 1-1 | 59 |
| a wooly spiderling | animal | 30017 | 1-3 | 59 |
| a white wolf | animal | 30032 | 2-2 | 59 |
| a gnoll pup | mob | 30102 | 1-1 | 59 |
| a polar bear | animal | 30047 | 5-9 | 45 |
| a large wooly spider | animal | 30039 | 2-4 | 44 |
| a snow wolf | animal | 30014 | 2-2 | 43 |
| a skeleton | mob | 30041 | 4-6 | 43 |
| a mammoth calf | animal | 30045 | 10-14 | 43 |
| an ice goblin scout | mob | 30016 | 3-3 | 10 |
| tainted wooly mammoth | mob | 30002 | 25-25 | 8 |
| an icy orc | mob | 30036, 30242 | 25-26 | 4 |
| ice goblin diver | mob | 30050 | 3-3 | 4 |
| an ice giant | mob | 30079 | 38-41 | 3 |
| a goblin caster | mob | 30001 | 2-2 | 2 |
| a glacier bear | animal | 30012 | 25-29 | 2 |
| vengeful composer | mob | 30043 | 8-8 | 1 |
| goblin diver | mob | 30063 | 3-3 | 1 |
| vengeful lyricist | mob | 30095 | 10-10 | 1 |
| vengeful soloist | mob | 30096 | 12-12 | 1 |
| ice goblin caster | mob | 30099 | 4-4 | 1 |

## Do not render

_ (30238, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a goblin caster | 2-2 | stationaryPlaceholder | g222513: 331140, 331141 | an ice goblin scout 80 | 20 | 0.16 | 190 | - | emulator data only, low |
| a glacier bear | 25-29 | roamingPlaceholder (later era) | g30093: 330989, 331027 | ice boned skeleton 75 | 25 | 0.2 | 27000 ± 1800 | 78, 77 | emulator data only, low |
| a scrawny gnoll guard | 3-5 | stationaryPlaceholder | g30221: 331117, 331118, 331123 and 1 more | a gnoll guard 50 | 50 | 0.81 | 365 | - | emulator data only, low |
| Martar IceBear | 32-32 | roamingPlaceholder (later era) | g222141: 367944 | an ice goblin whelp 10, a polar bear cub 10, a snow leopard 10, an ice goblin scout 10, a snow orc shaman 10, a snow orc trooper 10 and 3 more | 10 | 0.04 | 360 | 205 | emulator data only, low |
| Dark Assassin | 50-50 | roamingPlaceholder | g222142: 367945 | a snow leopard 40, a snow orc trooper 40 | 20 | 0.08 | 1200 | 70 | emulator data only, low |
| Redwind | 27-27 | fixed (later era) | g30037: 331014 |  | 100 | 0 | 635 | - | emulator data only, low |
| vengeful composer | 8-8 | roamingPlaceholder | g30096: 331102 | vengeful lyricist 33, vengeful soloist 34 | 33 | 0.13 | 600 ± 30 | 90 | emulator data only, low |
| Arnis McLish | 2-4 | fixed | g30060: 331122 |  | 100 | 0.4 | 1200 | 76 | emulator data only, low |
| Tundra Jack | 47-47 | fixed | g30061: 331001 |  | 100 | 0.4 | 1200 | 153 | emulator data only, low |
| Iceberg | 35-35 | fixed | g30062: 331000 |  | 100 | 0.4 | 1200 | - | emulator data only, low |
| Eichvul | 22-22 | fixed (later era) | g30064: 331030 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Sulgar | 50-50 | fixed | g30065: 330991 |  | 100 | 0.4 | 1200 | - | emulator data only, low |
| Ristia | 47-49 | fixed | g30067: 330992 |  | 100 | 0.4 | 1200 | - | emulator data only, low |
| Trankia | 47-47 | fixed | g30068: 330993 |  | 100 | 0.4 | 1200 | - | emulator data only, low |
| Lish McMarrin | 40-40 | fixed | g30069: 331022 |  | 100 | 0.4 | 410 | - | emulator data only, low |
| Bandl McMarrin | 40-40 | fixed | g30073: 331020 |  | 100 | 0.4 | 410 | - | emulator data only, low |
| Dom McMarrin | 40-40 | fixed | g30074: 331021 |  | 100 | 0.4 | 410 | - | emulator data only, low |
| Garn McMarrin | 50-50 | fixed | g30075: 331023 |  | 100 | 0.4 | 410 | - | emulator data only, low |
| Bonn McMarrin | 50-50 | fixed | g30076: 331016 |  | 100 | 0.4 | 410 | - | emulator data only, low |
| Lich of Miragul | 45-45 | fixed | g222676: 368209 |  | 100 | 0.4 | 604800 ± 3600 | 204 | emulator data only, low |
| vengeful lyricist | 10-10 | roamingPlaceholder | g30096: 331102 | vengeful composer 33, vengeful soloist 34 | 33 | 0.13 | 600 ± 30 | 90 | emulator data only, low |
| vengeful soloist | 12-12 | roamingPlaceholder | g30096: 331102 | vengeful composer 33, vengeful lyricist 33 | 34 | 0.14 | 600 ± 30 | 90 | emulator data only, low |
| Megan OReilly | 2-4 | fixed | g30097: 331092 |  | 100 | 0.4 | 1200 | 91 | emulator data only, low |
| Karg IceBear | 35-35 | roamingPlaceholder | g30100: 331058 | an ice goblin whelp 10, a polar bear cub 10, a snow leopard 10, an ice goblin scout 10, a snow orc trooper 10, a large wooly spider 10 and 3 more | 10 | 0.04 | 360 | 205 | emulator data only, low |
| Granin O`Gill | 3-3 | fixed | g222144: 367946 |  | 100 | 0.4 | 2400 ± 120 | 155 | emulator data only, low |
| Talin ODonal | 2-4 | fixed | g30108: 331004 |  | 100 | 0.4 | 1200 | - | emulator data only, low |
| a gnoll guard | 3-5 | stationaryPlaceholder | g30221: 331117, 331118, 331123 and 1 more | a scrawny gnoll guard 50 | 50 | 0.81 | 365 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: everfrost/Eichvul.lua:3 | goblin lackey (30004) | -6302, 2842, -53 | 0 |
| takp-quests: everfrost/Lich_of_Miragul.lua:12 | Miragul (30094) | ?, ?, ? | 0 |
| takp-quests: everfrost/tainted_wooly_mammoth.lua:2 | corrupted wooly mammoth (30090) | ?, ?, ? | 0 |
| peq-quests: everfrost/Lich_of_Miragul.lua:12 | Miragul (30094) | ?, ?, ? | 0 |
| peq-quests: everfrost/tainted_wooly_mammoth.lua:2 | corrupted wooly mammoth (30090) | ?, ?, ? | 0 |

## Conditions and clock

Condition 1 EverfrostNight; Condition 2 EverfrostDay. Enable Day: hour 7, sets condition 2 to 1; Disable Day: hour 21, sets condition 2 to 0; Enable Night: hour 21, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 80 | patrol | reverses at each end | 7 | 474 | none | 1 |
| 45 | patrol | reverses at each end | 50 | 551 | none | 1 |
| 7 | patrol | reverses at each end | 52 | 580 | none | 1 |
| 59 | patrol | reverses at each end | 49 | 575 | none | 1 |
| 31 | patrol | reverses at each end | 53 | 699 | none | 1 |
| 23 | patrol | reverses at each end | 49 | 681 | none | 1 |
| 81 | patrol | reverses at each end | 29 | 1802 | 18 | 1 |
| 16 | patrol | reverses at each end | 53 | 686 | none | 1 |
| 21 | patrol | reverses at each end | 50 | 685 | none | 1 |
| 8 | patrol | reverses at each end | 25 | 682 | none | 1 |
| 85 | patrol | reverses at each end | 34 | 686 | none | 1 |
| 36 | patrol | reverses at each end | 48 | 678 | none | 1 |
| 9 | patrol | reverses at each end | 20 | 611 | none | 1 |
| 40 | patrol | reverses at each end | 48 | 704 | none | 1 |
| 1 | patrol | reverses at each end | 48 | 488 | none | 1 |
| 50 | patrol | reverses at each end | 46 | 638 | none | 1 |
| 37 | patrol | reverses at each end | 47 | 639 | none | 1 |
| 15 | patrol | reverses at each end | 59 | 728 | none | 1 |
| 34 | patrol | reverses at each end | 49 | 695 | none | 1 |
| 89 | patrol | reverses at each end | 42 | 488 | none | 1 |
| 28 | patrol | reverses at each end | 46 | 636 | none | 1 |
| 83 | patrol | reverses at each end | 40 | 672 | none | 1 |
| 88 | patrol | reverses at each end | 40 | 619 | none | 1 |
| 26 | patrol | reverses at each end | 39 | 574 | none | 1 |
| 35 | patrol | reverses at each end | 8 | 548 | none | 1 |
| 43 | patrol | reverses at each end | 32 | 470 | none | 1 |
| 39 | circular | after the last waypoint it goes to the first | 7 | 195 | none | 1 |
| 42 | patrol | reverses at each end | 52 | 614 | none | 1 |
| 30 | patrol | reverses at each end | 45 | 708 | none | 1 |
| 130 | random | picks any other waypoint | 9 | 1176 | none | 1 |
| 5 | patrol | reverses at each end | 15 | 688 | none | 2 |
| 78 | circular | after the last waypoint it goes to the first | 50 | 359 | none | 1 |
| 153 | circular | after the last waypoint it goes to the first | 61 | 549 | none | 1 |
| 84 | patrol | reverses at each end | 39 | 474 | none | 1 |
| 77 | circular | after the last waypoint it goes to the first | 52 | 359 | none | 1 |
| 27 | patrol | reverses at each end | 45 | 640 | none | 1 |
| 41 | patrol | reverses at each end | 50 | 660 | none | 1 |
| 131 | random | picks any other waypoint | 9 | 1082 | none | 1 |
| 2 | patrol | reverses at each end | 39 | 601 | none | 1 |
| 205 | random | picks any other waypoint | 489 | 1681 | 116, 247, 361 | 2 |
| 44 | patrol | reverses at each end | 29 | 530 | none | 1 |
| 152 | random | picks any other waypoint | 5 | 1499 | none | 1 |
| 146 | random | picks any other waypoint | 5 | 914 | none | 1 |
| 22 | patrol | reverses at each end | 6 | 353 | none | 1 |
| 91 | circular | after the last waypoint it goes to the first | 7 | 359 | none | 1 |
| 10 | patrol | reverses at each end | 44 | 559 | none | 1 |
| 32 | patrol | reverses at each end | 50 | 660 | none | 1 |
| 82 | patrol | reverses at each end | 36 | 674 | none | 1 |
| 79 | patrol | reverses at each end | 24 | 582 | none | 1 |
| 11 | patrol | reverses at each end | 12 | 487 | none | 1 |
| 12 | patrol | reverses at each end | 18 | 545 | none | 1 |
| 86 | patrol | reverses at each end | 30 | 735 | none | 1 |
| 90 | patrol | reverses at each end | 64 | 650 | none | 1 |
| 47 | patrol | reverses at each end | 38 | 578 | none | 1 |
| 17 | patrol | reverses at each end | 28 | 571 | none | 1 |
| 3 | patrol | reverses at each end | 38 | 724 | none | 1 |
| 18 | patrol | reverses at each end | 20 | 593 | none | 1 |
| 33 | patrol | reverses at each end | 27 | 695 | none | 1 |
| 38 | patrol | reverses at each end | 47 | 717 | none | 1 |
| 19 | patrol | reverses at each end | 32 | 574 | none | 1 |
| 76 | circular | after the last waypoint it goes to the first | 14 | 412 | none | 1 |
| 48 | patrol | reverses at each end | 47 | 557 | none | 1 |
| 20 | patrol | reverses at each end | 50 | 506 | none | 1 |
| 24 | patrol | reverses at each end | 25 | 747 | none | 1 |
| 174 | random | picks any other waypoint | 10 | 1236 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 4 | 150 | none | 1 |
| 4 | patrol | reverses at each end | 43 | 475 | none | 1 |
| 25 | patrol | reverses at each end | 29 | 750 | none | 1 |
| 46 | patrol | reverses at each end | 44 | 707 | none | 1 |
| 6 | patrol | reverses at each end | 34 | 464 | none | 1 |
| 70 | circular | after the last waypoint it goes to the first | 4 | 1174 | none | 1 |
| 155 | circular | after the last waypoint it goes to the first | 21 | 912 | none | 1 |
| 204 | patrol | reverses at each end | 27 | 424 | none | 1 |

## Problems found

floorMismatch 9. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
