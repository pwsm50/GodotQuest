# Oggok (`oggok`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 82 | 74 |
| Path grids | 5 (317 waypoints) | 7 |
| Same place within 5 units | 66 | |
| Groups with several entries | 1 of 80 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 17 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 42, questNpc 20, trainer 13, animal 2, named 2, pet 1, invisibleTrigger 1, banker 1.

Respawn seconds in TAKP: 1200 (81), 1800 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 82 of 82 TAKP points. The next best convention supports 17. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 75 have geometry overhead, and 82 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/oggok.html) (text 12/23/01, map 04/24/02). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Oggok) zone page timer: 24:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 24:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Garakbar | 49001 | 40 | 287, -388, 6 | - |
| Angrog | 49016 | 40 | -242, -1, 6 | - |
| Cikoona | 49019 | 40 | 446, 476, 6 | - |
| Praak | 49020 | 40 | -328, 496, 48 | - |
| Crilt | 49025 | 40 | 272, -5, 6 | - |
| Trusk | 49026 | 40 | 397, 4, 6 | - |
| Kramf | 49027 | 40 | 380, 20, 6 | - |
| Chamt | 49028 | 40 | 611, 1083, 82 | - |
| Korff | 49029 | 40 | 672, 1067, 82 | - |
| Cralk | 49030 | 40 | 628, 1006, 82 | - |
| Barsk | 49031 | 40 | 669, 1049, 82 | - |
| Hoart | 49032 | 40 | 669, 1090, 82 | - |
| Tokun | 49033 | 40 | 634, 1096, 82 | - |
| Garakbar | 49048 | 40 | 287, -388, 6 | - |
| Clurg | 49049 | 40 | 262, -248, 6 | - |
| Uoola | 49051 | 40 | 659, 684, 6 | - |
| Puglala | 49053 | 40 | 95, 846, 41 | - |
| Bubbgrib | 49054 | 50 | 288, -210, 6 | - |
| Varrok Neckchopper | 49055 | 40 | 324, -211, 6 | - |
| Squeea | 49056 | 40 | 647, 977, 82 | - |
| Hrak | 49057 | 40 | 821, 849, 41 | - |
| Brana | 49058 | 40 | 75, 881, 41 | - |
| Sinsaal | 49059 | 40 | 267, 677, 6 | - |
| Grop | 49060 | 40 | 512, 490, 6 | - |
| Brokk Boxtripper | 49061 | 40 | 220, 378, 62 | - |
| Chef Dooga | 49062 | 35 | 201, -242, 6 | - |
| Crunga | 49063 | 40 | 548, -175, 6 | - |
| Erung | 49064 | 40 | 512, -182, 6 | - |
| Ungral Silverstomp | 49065 | 40 | -10, -260, -5 | - |
| Zarg Knightbane | 49066 | 40 | 242, -197, 6 | - |
| Lopuka | 49067 | 40 | 250, -137, 6 | - |
| Juk Hidebeater | 49068 | 40 | 368, -201, 6 | - |
| Duuga Tearstopper | 49069 | 40 | 363, -132, 6 | - |
| Rora Dirtstamp | 49070 | 40 | 212, -371, 6 | - |
| Iksob Darkchaser | 49071 | 40 | 273, 11, 6 | - |
| Snarg Bonesmacker | 49072 | 40 | 83, 1, -25 | - |
| Korgarg Swillchugger | 49076 | 40 | 182, -234, 6 | - |
| Gretamog | 49077 | 40 | 627, 693, 6 | - |
| Helgara Dirtcarver | 49078 | 40 | 225, 743, 6 | - |
| Kerplooe Dirtcarver | 49079 | 40 | 238, 756, 6 | - |
| Blergerda | 49080 | 40 | 191, 915, 41 | - |
| Rognok | 49081 | 50 | 323, 1075, 82 | - |
| Pordopa | 49088 | 40 | 281, -363, 6 | - |
| Brogdog | 49089 | 50 | 263, 1062, 82 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Ruksa | 49035 | 61 | 313, -46, 18 | - |
| Bonlarg | 49036 | 61 | 349, -43, 18 | - |
| Grevak | 49037 | 61 | 318, 26, 7 | - |
| Soonog | 49038 | 61 | 335, -41, 18 | - |
| Fuga | 49039 | 61 | 732, 806, 41 | - |
| Jargo | 49040 | 61 | 747, 878, 41 | - |
| Marda | 49041 | 61 | 648, 1086, 82 | - |
| Zulort | 49042 | 61 | 630, 983, 81 | - |
| Lork | 49043 | 61 | 36, -65, -25 | - |
| Kogna | 49044 | 61 | -70, -25, -25 | - |
| Horgus | 49045 | 61 | -67, 38, -25 | - |
| Guntrik | 49046 | 61 | 26, 74, -25 | - |
| Bordag | 49052 | 61 | 254, 1162, 82 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Bouncer Gronk | 49000 | 29-31 | 352, 1140, 82 | - |
| Bouncer Scaar | 49003 | 33-37 | -285, 5, 6 | 2 |
| Bouncer Mrang | 49012 | 33-37 | -68, 69, -25 | 5 |
| Bouncer Raan | 49014 | 33-37 | 659, 770, 6; 417, 424, 65 | - |
| Bozlum Blossom | 49023 | 60 | 540, 1166, 82 | - |
| Grapok | 49047 | 50 | 431, 1140, 82 | - |
| Bouncer Krik | 49050 | 33-37 | 260, -264, 6 | - |
| Kizrak the Tyrant | 49074 | 61 | 598, -9, 23 | - |
| Soulbinder Trurg | 49082 | 1 | 500, 655, 6 | - |
| Bouncer Xak | 49094 | 33-37 | 136, 863, 41 | 3 |
| Bouncer Thrang | 49099 | 33-37 | -173, 394, 6 | 1 |
| Bouncer Praag | 49105 | 33-37 | 7, 312, 66 | 4 |
| Bouncer Skon | 49110 | 33-37 | -197, 367, 69 | - |
| Bouncer Wrok | 49116 | 33-37 | 14, -266, -5 | - |
| Bouncer Haraan | 49119 | 33-37 | -219, 350, 69 | - |
| Bouncer Tazak | 49120 | 33-37 | -349, 476, 48 | - |
| Bouncer Bak | 49122 | 33-37 | -232, 357, 16 | - |
| Bouncer Skuk | 49123 | 33-37 | 490, 39, 6 | - |
| Bouncer Druk | 49124 | 33-37 | 490, 77, 6 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| an armadillo | animal | 49013 | 2-2 | 2 |
| Bozlum Blossom pet | pet | 49022 | 40-40 | 1 |

## Do not render

betabstgmspawner (49126, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Priest of Discord | 50-50 | fixed | g49015: 343194 |  | 100 | 1.54 | 1200 | - | emulator data only, low |
| Ambassador K`Ryn | 24-26 | fixed | g222321: 368018 |  | 100 | 1.54 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: oggok/Marda.lua:15 | Emissary Glib (49127) | 383, -205.3, 66.1 | 0 |
| peq-quests: oggok/Marda.pl:11 | Emissary Glib (49127) | 383, -205.3, 66.1 | 0 |

## Conditions and clock

Condition 1 Gronk; Condition 2 Ryn . Enable Ryn: hour 8, sets condition 2 to 1; Disable Ryn: hour 19, sets condition 2 to 0; Enable Gronk: hour 20, sets condition 1 to 1; Disable Gronk: hour 7, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | circular | after the last waypoint it goes to the first | 52 | 376 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 46 | 207 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 83 | 323 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 80 | 272 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 56 | 195 | none | 1 |

## Problems found

weightSum 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
