# Erudin Palace (`erudnint`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 77 | 72 |
| Path grids | 10 (178 waypoints) | 9 |
| Same place within 5 units | 70 | |
| Groups with several entries | 0 of 77 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 6 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 32, guard 22, trainer 12, questNpc 6, banker 3, named 1, invisibleTrigger 1.

Respawn seconds in TAKP: 1200 (77). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 77 of 77 TAKP points. The next best convention supports 32. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 77 have geometry overhead, and 77 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/erudin.html) (text 03/28/00, map 12/23/01). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Erudin_Palace) zone page timer: 24:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 25:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Barstall Methinon | 23002 | 24 | 916, 757, 52 | - |
| Effunic Korett | 23003 | 24 | 921, 724, 52 | - |
| Gissa Brist | 23004 | 35 | 892, 742, 52 | - |
| Wistcona | 23005 | 35 | 705, 950, 84 | - |
| Tuballi Stellari | 23006 | 24 | 731, 918, 52 | - |
| Kestall Tulenci | 23007 | 24 | 728, 954, 52 | - |
| Onyssa Vroce | 23008 | 35 | 696, 955, 52 | - |
| Killi Frillep | 23009 | 35 | 694, 921, 52 | - |
| Elentar Bealtarik | 23010 | 24 | 505, 745, 84 | - |
| Horacia Garnellia | 23011 | 24 | 533, 727, 52 | - |
| Estra Nancer | 23012 | 35 | 535, 762, 52 | - |
| Danilla Delucic | 23013 | 35 | 502, 762, 52 | - |
| Vellenon Harrance | 23014 | 24 | 505, 725, 52 | - |
| Pinilla | 23015 | 35 | 566, 736, 68 | - |
| Telor Beteria | 23016 | 35 | 703, 804, 36 | - |
| Sparlus Penfold | 23017 | 25 | 745, 780, -12 | - |
| Jeliala Glimmercharm | 23028 | 45 | 507, 765, 84 | - |
| Frena Runeflash | 23029 | 45 | 732, 953, 84 | - |
| Tika Shockstep | 23030 | 45 | 917, 721, 84 | - |
| Gwynora Armista | 23032 | 28 | 555, 749, 68 | - |
| Harban Ranflash | 23036 | 26 | 707, 902, 68 | - |
| Andane Starinen | 23040 | 24 | 864, 737, 68 | - |
| Sothure Gemcutter | 23046 | 45 | 731, 552, -12 | - |
| Anite Gemcutter | 23047 | 45 | 784, 598, -12 | - |
| Sharin Denuen | 23049 | 45 | 661, 539, -12 | - |
| Glysin Denuen | 23050 | 45 | 631, 574, -12 | - |
| Myrcin Denuen | 23051 | 45 | 697, 597, -12 | - |
| Elbsin Denuen | 23052 | 45 | 667, 574, -12 | - |
| Vall Stonewisp | 23054 | 45 | 590, 832, -12 | - |
| Tan Monosty | 23055 | 45 | 667, 829, -12 | - |
| Judge Monosty | 23056 | 45 | 689, 829, -12 | - |
| Tyrena Monosty | 23062 | 45 | 726, 856, -12 | - |
| Wick Ashfield | 23063 | 25 | 783, 834, -12 | - |
| Sahana Heartlyn | 23064 | 25 | 764, 834, -12 | - |
| Agryn Moonfield | 23065 | 30 | 728, 833, -12 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Nolusia Finharn | 23000 | 61 | 695, 652, 4 | 1 |
| Nikina Sparlek | 23033 | 61 | 509, 744, 52 | - |
| Lanken Rjarn | 23034 | 61 | 537, 776, 85 | - |
| Markus Jaevins | 23037 | 61 | 744, 919, 85 | - |
| Reba Garus | 23038 | 61 | 742, 912, 85 | - |
| Raskena Djor | 23041 | 61 | 718, 804, 36 | - |
| Ghanlin Skyphire | 23042 | 61 | 887, 712, 85 | - |
| Whes Nareya | 23071 | 61 | 810, 777, 36 | - |
| Josper Kenshed | 23072 | 61 | 917, 744, 52 | - |
| Toresian Fhabel | 23073 | 61 | 727, 805, 36 | - |
| Vasile Jahnir | 23074 | 61 | 713, 904, 68 | - |
| Dalles Cekus | 23075 | 61 | 711, 921, 52 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Sentinel Hylin | 23023 | 30 | 713, 646, 36 | 3 |
| Sentinel Lixen | 23024 | 30 | 710, 822, 36 | 4 |
| Sentinel Balthar | 23025 | 30 | 716, 628, 4 | 5 |
| Sentinel Desde | 23026 | 30 | 625, 730, -12 | 6 |
| Sentinel Laphis | 23027 | 30 | 716, 648, -12 | 7 |
| Sentinel Jeast | 23031 | 30 | 535, 724, 84 | - |
| Sentinel Edan | 23035 | 30 | 691, 922, 84 | - |
| Sentinel Dadil | 23039 | 30 | 877, 763, 84 | - |
| Sentinel Charin | 23043 | 30 | 514, 751, 68 | 2 |
| Sentinel Golas | 23044 | 30 | 716, 898, 84 | 8 |
| Sentinel Thron | 23045 | 30 | 858, 741, 36 | 9 |
| Sentinel Ogen | 23048 | 30 | 725, 584, -12 | - |
| Sentinel Cholis | 23057 | 30 | 635, 850, -29 | - |
| Sentinel Wren | 23058 | 30 | 568, 864, -30 | - |
| Sentinel Rysin | 23059 | 30 | 544, 862, -30 | - |
| Sentinel Vanil | 23060 | 30 | 618, 867, -12 | - |
| Sentinel Colm | 23061 | 30 | 696, 795, -12 | - |
| Sentinel Knox | 23066 | 30 | 751, 864, -12 | - |
| Sentinel Phis | 23067 | 30 | 723, 793, -12 | - |
| Sentinel Nolbain | 23068 | 30 | 800, 795, -12 | - |
| Sentinel Tigonus | 23069 | 30 | 716, 776, 20 | 10 |
| Sentinel Corin | 23070 | 30 | 712, 825, 20 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Mairee Silentone | 23019 | 60 | 761, 556, -12 | - |
| Trilani Parlone | 23020 | 45 | 531, 722, 68 | - |
| Shondo Billin | 23021 | 11 | 603, 814, -31 | - |
| Warden Lius | 23022 | 25 | 558, 862, -30 | - |
| Chief Adair | 23053 | 37 | 742, 927, 85 | - |
| Akbaq Salid | 23077 | 35 | 892, 761, 52 | - |

## Do not render

Reko Saltamer (23076, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Syreth the Fathomkeeper | 61-61 | fixed (later era) | g23018: 330729 |  | 100 | 0 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: erudnint/Toresian_Fhabel.lua:9 | unresolved (computed) | ?, ?, ? | 23001 |
| peq-quests: erudnint/Toresian_Fhabel.lua:10 | unresolved (computed) | ?, ?, ? | 23001 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | circular | after the last waypoint it goes to the first | 16 | 90 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 15 | 59 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 15 | 59 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 23 | 58 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 14 | 120 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 15 | 122 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 22 | 64 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 17 | 60 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 22 | 64 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 19 | 73 | none | 1 |

## Problems found

weightSum 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
