# Plane of Fear (`fearplane`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Era: opened 1999-07-26, revamped 2001-03-14 (medium confidence). Initial release after launch. Revamp date from the Firionia Vie Project wiki, supported by the Project 1999 timeline (March 2001), both as search extracts.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 170 | 7 |
| Path grids | 34 (2841 waypoints) | 3 |
| Same place within 5 units | 5 | |
| Groups with several entries | 16 of 54 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 10 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 123, named 37, animal 8, questNpc 2.

Respawn seconds in TAKP: 43200 ± 2160 (161), 259200 ± 21600 (3), 604800 ± 21600 (2), 259200 ± 900 (1), 604800 ± 2160 (1), 64800 ± 3240 (1), 43200 ± 216 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 162 of 170 TAKP points. The next best convention supports 53. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 44 have geometry overhead, and 170 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

No EQ Atlas page was found.

[EQL Wiki](https://eqlwiki.com/Plane_of_Fear) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 8:00:00, and warns that it is unreliable. TAKP's most common timer is 43200 s.

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Cazic Thule | 72003 | 70 | 1278, -335, 65 | 33 |
| Cazic Thule | 72005 | 55 | 1278, -335, 65 | 33 |
| Irak Altil | 72078 | 51 | 411, -704, 2 | 1 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a worry wraith | mob | 72022 | 48-52 | 19 |
| a fetid fiend | mob | 72001, 72065 | 48-52 | 15 |
| a glare lord | mob | 72076 | 48-52 | 15 |
| phoboplasm | mob | 72082 | 48-52 | 13 |
| a scareling | mob | 72094 | 48-52 | 13 |
| a gorgon | mob | 72031 | 48-52 | 12 |
| a frightfinger | mob | 72081 | 48-51 | 12 |
| a phantasm | mob | 72102 | 48-52 | 10 |
| a nightmare | mob | 72198 | 48-50 | 10 |
| a decrepit warder | mob | 72103 | 48-52 | 9 |
| a samhain | mob | 72052 | 48-52 | 8 |
| a spinechiller spider | animal | 72058 | 48-52 | 8 |
| a shiverback | mob | 72067 | 48-52 | 8 |
| a boogeyman | mob | 72036 | 48-52 | 7 |
| a tentacle tormentor | mob | 72061 | 48-52 | 7 |
| a turmoil toad | mob | 72055 | 48-52 | 5 |
| a dracoliche | mob | 72006, 72090 | 53-58 | 1 |
| a broken golem | mob | 72074 | 20-20 | 1 |
| a thought bleeder | mob | 72199 | 45-45 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Dread | 51-55 | fixed | g72000: 364569 |  | 100 | 0.63 | 259200 ± 21600 | - | emulator data only, low |
| Terror | 52-55 | fixed | g72002: 364568 |  | 100 | 0.63 | 259200 ± 21600 | - | emulator data only, low |
| Cazic Thule | 55-70 | fixed | g72003: 364559 |  | 100 | 0.63 | 604800 ± 21600 | 33 | emulator data only, low |
| Fright | 50-55 | fixed | g72004: 364564 |  | 100 | 0.63 | 259200 ± 21600 | - | emulator data only, low |
| a dracoliche | 53-58 | fixed | g222291: 368005 |  | 100 | 0.63 | 604800 ± 21600 | 17 | emulator data only, low |
| The Tempest Reaver | 55-55 | fixed (later era) | g72012: 364584 |  | 100 | 0 | 43200 ± 2160 | - | emulator data only, low |
| Amygdalan warrior | 48-52 | fixed | g72015: 364445, 364453, 364455 and 7 more |  | 100 | 6.25 | 43200 ± 2160 | - | emulator data only, low |
| Amygdalan warrior | 48-52 | fixed | g222418: 364544, 364560 |  | 100 | 1.25 | 43200 ± 2160 | 12 | emulator data only, low |
| Amygdalan warrior | 48-52 | fixed | g222417: 364587, 368064 |  | 100 | 1.25 | 43200 ± 2160 | 11 | emulator data only, low |
| Amygdalan knight | 48-52 | fixed | g72029: 364412, 364418, 364421 and 13 more |  | 100 | 10 | 43200 ± 2160 | - | emulator data only, low |
| Amygdalan knight | 48-52 | fixed | g222416: 364422, 368063 |  | 100 | 1.25 | 43200 ± 2160 | 10 | emulator data only, low |
| Wraith of a Shissir | 55-55 | fixed (later era) | g72107: 364552 |  | 100 | 0 | 604800 ± 2160 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: fearplane/a_broken_golem.lua:7 | an enraged golem (72106) | ?, ?, ? | 0 |
| takp-quests: fearplane/Dread.lua:12 | Iksar broodling (72105) | ?, ?, ? | 0 |
| takp-quests: fearplane/Fright.lua:12 | Iksar broodling (72105) | ?, ?, ? | 0 |
| takp-quests: fearplane/Terror.lua:12 | Iksar broodling (72105) | ?, ?, ? | 0 |
| peq-quests: fearplane/a_broken_golem.lua:8 | an enraged golem (72106) | ?, ?, ? | 0 |
| peq-quests: fearplane/a_scareling.lua:21 | unresolved (72108) | ?, ?, ? | 0 |
| peq-quests: fearplane/Dread.lua:18 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: fearplane/Enraged_Imp.lua:3 | unresolved (72069) | ?, ?, ? | 0 |
| peq-quests: fearplane/Fright.lua:18 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: fearplane/Ireblind_Imp.lua:16 | unresolved (72068) | ?, ?, ? | 0 |
| peq-quests: fearplane/Ireblind_Imp.lua:17 | unresolved (72068) | ?, ?, ? | 0 |
| peq-quests: fearplane/Ireblind_Imp.lua:18 | unresolved (72068) | ?, ?, ? | 0 |
| peq-quests: fearplane/Ireblind_Imp.lua:24 | unresolved (72068) | ?, ?, ? | 0 |
| peq-quests: fearplane/Ireblind_Imp.lua:25 | unresolved (72068) | ?, ?, ? | 0 |
| peq-quests: fearplane/Ireblind_Imp.lua:26 | unresolved (72068) | ?, ?, ? | 0 |
| peq-quests: fearplane/Ireblind_Imp.lua:32 | unresolved (72068) | ?, ?, ? | 0 |
| peq-quests: fearplane/Ireblind_Imp.lua:33 | unresolved (72068) | ?, ?, ? | 0 |
| peq-quests: fearplane/Ireblind_Imp.lua:34 | unresolved (72068) | ?, ?, ? | 0 |
| peq-quests: fearplane/Terror.lua:18 | unresolved (computed) | ?, ?, ? | 0 |

## Conditions and clock

Condition 1 Cazic_Spawned. .

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 13 | random | picks any other waypoint | 90 | 1542 | none | 4 |
| 20 | random | picks any other waypoint | 96 | 759 | none | 4 |
| 23 | random | picks any other waypoint | 175 | 767 | none | 2 |
| 16 | random | picks any other waypoint | 80 | 678 | none | 3 |
| 34 | random | picks any other waypoint | 149 | 1185 | 123 | 10 |
| 10 | random | picks any other waypoint | 103 | 756 | none | 2 |
| 14 | random | picks any other waypoint | 186 | 149 | none | 9 |
| 32 | random | picks any other waypoint | 91 | 756 | none | 8 |
| 21 | random | picks any other waypoint | 107 | 715 | none | 4 |
| 25 | random | picks any other waypoint | 188 | 1842 | 118 | 5 |
| 18 | random | picks any other waypoint | 115 | 1526 | none | 4 |
| 22 | random | picks any other waypoint | 173 | 992 | none | 10 |
| 26 | random | picks any other waypoint | 80 | 962 | none | 1 |
| 27 | random | picks any other waypoint | 156 | 2768 | 27, 130 | 11 |
| 7 | patrol | reverses at each end | 5 | 241 | none | 1 |
| 6 | patrol | reverses at each end | 5 | 240 | none | 1 |
| 30 | random | picks any other waypoint | 86 | 269 | 49 | 4 |
| 3 | patrol | reverses at each end | 6 | 512 | none | 1 |
| 8 | patrol | reverses at each end | 3 | 509 | none | 1 |
| 4 | patrol | reverses at each end | 5 | 240 | none | 1 |
| 24 | random | picks any other waypoint | 209 | 1485 | none | 1 |
| 12 | random | picks any other waypoint | 79 | 1206 | none | 2 |
| 5 | patrol | reverses at each end | 5 | 239 | none | 1 |
| 33 | random | picks any other waypoint | 42 | 979 | 1, 2, 3, 4, 5, 6, 7, 8 and 34 more | 1 |
| 1 | circular | after the last waypoint it goes to the first | 3 | 530 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 14 | 751 | none | 1 |
| 29 | random | picks any other waypoint | 112 | 887 | none | 4 |
| 11 | random | picks any other waypoint | 130 | 571 | none | 2 |
| 31 | random | picks any other waypoint | 95 | 1493 | 47 | 1 |
| 19 | random | picks any other waypoint | 61 | 807 | none | 1 |
| 17 | random | picks any other waypoint | 37 | 1068 | none | 1 |
| 9 | patrol | reverses at each end | 9 | 472 | none | 1 |
| 15 | random | picks any other waypoint | 78 | 956 | 5 | 1 |
| 28 | random | picks any other waypoint | 68 | 195 | none | 1 |

## Problems found

weightSum 5, floorMismatch 10, duplicatePoint 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
