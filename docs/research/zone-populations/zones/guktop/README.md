# Upper Guk (`guktop`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 249 | 240 |
| Path grids | 42 (1188 waypoints) | 48 |
| Same place within 5 units | 192 | |
| Groups with several entries | 99 of 114 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 1 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 204, animal 31, guard 12, named 1, invisibleTrigger 1.

Respawn seconds in TAKP: 990 (249). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 244 of 249 TAKP points. The next best convention supports 35. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

13 points are in water, 249 have geometry overhead, and 249 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/upperguk.html) (text 04/17/00, map 04/26/02). Listed types with no name match in either database: Frogloks of all types, including Tads, Sentries at the front  end, then to more advanced frogloks, including Warrior, and  Knight types, named (weakest to strongest) Tuk, Tonta Knight; Swamp Alligators, Saltwater Crocodiles. Listed notable NPCs with no match: Froglok Squire.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Upper_Guk) zone page timer: 8:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 8:00, and warns that it is unreliable. TAKP's most common timer is 990 s. Notables with no match: an ancient croc.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| a froglok guard | 65047 | 9-11 | 482, -298, -66; 107, -355, -10; 115, -330, -10 and 25 more | 6, 8, 4 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a froglok ton warrior | mob | 65011 | 18-22 | 78 |
| a froglok gaz warrior | mob | 65042 | 15-17 | 78 |
| a froglok gaz knight | mob | 65039 | 17-19 | 72 |
| a froglok ton knight | mob | 65012 | 21-25 | 66 |
| a froglok ton shaman | mob | 65019 | 17-19 | 64 |
| a froglok gaz shaman | mob | 65044 | 15-17 | 58 |
| a froglok vis shaman | mob | 65071 | 21-25 | 53 |
| a froglok shin shaman | mob | 65096 | 18-22 | 52 |
| a froglok shin warrior | mob | 65061 | 24-28 | 39 |
| a froglok tuk knight | mob | 65052 | 13-15 | 35 |
| a froglok tuk shaman | mob | 65119 | 13-15 | 34 |
| a froglok sentinel | mob | 65048 | 7-9 | 29 |
| a froglok tuk warrior | mob | 65000 | 11-13 | 26 |
| a froglok sentry | mob | 65087 | 5-7 | 24 |
| a froglok apprentice | mob | 65123 | 5-7 | 23 |
| a froglok novice | mob | 65085 | 7-9 | 21 |
| a froglok neophyte | mob | 65090 | 9-11 | 18 |
| a froglok witch doctor | mob | 65030 | 11-13 | 17 |
| a froglok shin knight | mob | 65106 | 27-31 | 17 |
| a swampwater crocodile | animal | 65133 | 7-15 | 17 |
| a froglok nok shaman | mob | 65248 | 24-28 | 15 |
| a heart spider | animal | 65026, 65254 | 11-17 | 14 |
| a froglok tad | mob | 65027 | 3-5 | 11 |
| a froglok tsu shaman | mob | 65059 | 27-31 | 10 |
| a fungus soldier | mob | 65135, 65252, 65253 | 14-24 | 7 |
| a fungus drone | mob | 65004, 65018, 65250 | 14-24 | 6 |
| a fungus breeder | mob | 65005, 65006, 65007 | 15-24 | 6 |
| a fungus ancient | mob | 65008 | 25-26 | 3 |
| a troll prisoner | mob | 65078 | 9-11 | 3 |
| a froglok summoner | mob | 65125 | 28-28 | 2 |
| a large heart spider | animal | 65001 | 17-21 | 1 |
| an old froglok | mob | 65002 | 35-35 | 1 |
| a skeleton monk | mob | 65003 | 23-25 | 1 |
| a froglok tal shaman | mob | 65009 | 29-31 | 1 |
| a fungus mutant | mob | 65037 | 23-23 | 1 |
| a froglok outlander | mob | 65095 | 19-19 | 1 |
| the froglok warden | mob | 65104 | 25-25 | 1 |
| a froglok realist | mob | 65105 | 22-22 | 1 |
| a froglok priest | mob | 65108 | 21-25 | 1 |
| a froglok shinta warrior | mob | 65112 | 24-28 | 1 |
| a froglok nokta shaman | mob | 65113 | 24-28 | 1 |
| the froglok shin lord | mob | 65128 | 30-30 | 1 |
| a froglok necromancer | mob | 65131 | 9-11 | 1 |
| a froglok gaz squire | mob | 65140 | 17-17 | 1 |
| a froglok tonta knight | mob | 65145 | 24-28 | 1 |
| a giant heart spider | animal | 65146 | 18-18 | 1 |
| a froglok scryer | mob | 65148 | 21-21 | 1 |
| a froglok idealist | mob | 65149 | 20-20 | 1 |

## Do not render

croc trigger (65150, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a large heart spider | 17-21 | stationaryPlaceholder | g65146: 336001 | a giant heart spider 25, a heart spider 35 | 40 | 0.16 | 990 | - | emulator data only, low |
| an old froglok | 35-35 | stationaryPlaceholder (later era) | g224096: 335828 | a froglok ton shaman 75 | 25 | 0 | 990 | - | emulator data only, low |
| a fungus ancient | 25-26 | roamingPlaceholder | g65135: 335964, 335965, 335966 | a fungus drone 16, a fungus breeder 5, a fungus breeder 5, a fungus breeder 5, a fungus drone 16, a fungus soldier 12 and 3 more | 1 | 0.01 | 990 | 19 | emulator data only, low |
| a froglok tal shaman | 29-31 | stationaryPlaceholder | g222188: 335927 | a froglok shin warrior 20, a froglok shin shaman 10, a froglok shin knight 50, the froglok shin lord 15 | 5 | 0.02 | 990 | - | emulator data only, low |
| a fungus mutant | 23-23 | stationaryPlaceholder (later era) | g65037: 335830 | a fungus soldier 100 | 50 | 0.2 | 990 | - | emulator data only, low |
| a froglok guard | 9-11 | stationaryPlaceholder | g448250: 335831 | a froglok tuk warrior 33, a froglok witch doctor 33 | 34 | 0.14 | 990 | - | emulator data only, low |
| a froglok guard | 9-11 | stationaryPlaceholder | g448234: 335991, 335992, 335993 | a froglok tuk warrior 14, a froglok ton shaman 14, a froglok witch doctor 14, a froglok gaz warrior 14, a froglok tuk knight 15, a froglok tuk shaman 15 | 14 | 0.17 | 990 | - | emulator data only, low |
| a froglok guard | 9-11 | stationaryPlaceholder | g448240: 336014, 336054, 336056 and 2 more | a froglok sentinel 20, a froglok novice 20, a froglok sentry 20, a froglok apprentice 20 | 20 | 0.4 | 990 | - | emulator data only, low |
| a froglok guard | 9-11 | stationaryPlaceholder | g448248: 336028, 336029 | a froglok tuk warrior 12, a froglok gaz knight 12, a froglok gaz warrior 12, a froglok gaz shaman 12, a froglok tuk knight 13, a froglok neophyte 13 and 1 more | 13 | 0.1 | 990 | - | emulator data only, low |
| a froglok guard | 9-11 | stationaryPlaceholder | g448247: 336030, 336032 | a froglok tuk warrior 25, a froglok witch doctor 25, a froglok tuk shaman 25 | 25 | 0.2 | 990 | - | emulator data only, low |
| a froglok guard | 9-11 | roamingPlaceholder | g448245: 336031, 336034, 336045 | a froglok tuk warrior 20, a froglok witch doctor 20, a froglok tuk knight 20, a froglok neophyte 20 | 20 | 0.24 | 990 | 8 | emulator data only, low |
| a froglok guard | 9-11 | stationaryPlaceholder | g448249: 336033, 336036 | a froglok tuk warrior 20, a froglok sentinel 20, a froglok novice 20, a froglok neophyte 20 | 20 | 0.16 | 990 | - | emulator data only, low |
| a froglok guard | 9-11 | roamingPlaceholder | g448239: 336035, 336048, 336053 | a froglok sentinel 25, a froglok neophyte 25 | 50 | 0.6 | 990 | 6 | emulator data only, low |
| a froglok guard | 9-11 | stationaryPlaceholder | g448244: 336046 | a froglok tuk warrior 20, a froglok witch doctor 20, a froglok tuk knight 20, a froglok tuk shaman 20 | 20 | 0.08 | 990 | - | emulator data only, low |
| a froglok guard | 9-11 | stationaryPlaceholder | g448243: 336047 | a froglok sentinel 25, a froglok novice 25, a froglok neophyte 25 | 25 | 0.1 | 990 | - | emulator data only, low |
| a froglok guard | 9-11 | stationaryPlaceholder | g448241: 336049, 336050, 336051 | a froglok tuk warrior 14, a froglok witch doctor 14, a froglok sentinel 14, a froglok novice 14, a froglok sentry 15, a froglok neophyte 15 | 14 | 0.17 | 990 | - | emulator data only, low |
| a froglok guard | 9-11 | roamingPlaceholder | g448246: 336052 | a froglok tuk warrior 14, a froglok witch doctor 14, a froglok sentinel 14, a froglok novice 14, a froglok neophyte 15, a froglok apprentice 15 | 14 | 0.06 | 990 | 4 | emulator data only, low |
| a froglok guard | 9-11 | stationaryPlaceholder | g448238: 336055 | a froglok tad 10, a froglok sentinel 25, a froglok sentry 30, a froglok apprentice 25 | 10 | 0.04 | 990 | - | emulator data only, low |
| a froglok outlander | 19-19 | roamingPlaceholder (later era) | g65095: 335921 | a froglok gaz warrior 95 | 5 | 0.02 | 990 | 17 | emulator data only, low |
| the froglok warden | 25-25 | stationaryPlaceholder | g222190: 335951 | a froglok ton knight 35, a froglok shin warrior 40 | 25 | 0.1 | 990 | - | emulator data only, low |
| a froglok realist | 22-22 | stationaryPlaceholder | g222282: 336016 | a froglok ton warrior 25, a froglok ton knight 30, a froglok shin warrior 25 | 20 | 0.08 | 990 | - | emulator data only, low |
| Tempus | 24-26 | fixed | g65109: 335852 |  | 100 | 0.4 | 990 | - | emulator data only, low |
| a froglok shinta warrior | 24-28 | stationaryPlaceholder | g65112: 335837 | a froglok shin warrior 80 | 20 | 0.08 | 990 | - | emulator data only, low |
| a froglok nokta shaman | 24-28 | stationaryPlaceholder | g65113: 335870 | a froglok vis shaman 75 | 25 | 0.1 | 990 | - | emulator data only, low |
| a froglok summoner | 28-28 | stationaryPlaceholder | g222283: 335908, 335909 | a froglok tsu shaman 50, a froglok shin knight 35 | 15 | 0.12 | 990 | - | emulator data only, low |
| the froglok shin lord | 30-30 | stationaryPlaceholder | g222188: 335927 | a froglok tal shaman 5, a froglok shin warrior 20, a froglok shin shaman 10, a froglok shin knight 50 | 15 | 0.06 | 990 | - | emulator data only, low |
| a froglok gaz squire | 17-17 | stationaryPlaceholder | g222189: 336013 | a froglok ton warrior 30, a froglok gaz knight 25, a froglok gaz warrior 30 | 15 | 0.06 | 990 | - | emulator data only, low |
| a froglok tonta knight | 24-28 | stationaryPlaceholder | g65145: 336041 | a froglok ton knight 50 | 50 | 0.2 | 990 | - | emulator data only, low |
| a giant heart spider | 18-18 | stationaryPlaceholder | g65146: 336001 | a large heart spider 40, a heart spider 35 | 25 | 0.1 | 990 | - | emulator data only, low |
| a froglok scryer | 21-21 | stationaryPlaceholder | g222281: 335985 | a froglok gaz shaman 20, a froglok vis shaman 20, a froglok shin shaman 20, a froglok tuk shaman 15 | 25 | 0.1 | 990 | - | emulator data only, low |
| a froglok idealist | 20-20 | stationaryPlaceholder | g222284: 336039 | a froglok ton warrior 20, a froglok ton knight 10, a froglok ton shaman 10, a froglok gaz knight 10, a froglok gaz warrior 10, a froglok gaz shaman 10 and 1 more | 20 | 0.08 | 990 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: guktop/croc_trigger.lua:13 | unresolved (computed) | 470, 1661, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:14 | unresolved (computed) | 462, 1653, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:17 | unresolved (computed) | 470, 1661, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:18 | unresolved (computed) | 462, 1653, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:19 | unresolved (computed) | 450, 1661, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:22 | unresolved (computed) | 470, 1661, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:25 | an ancient croc (65139) | 462, 1653, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:28 | unresolved (computed) | 470, 1661, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:29 | unresolved (computed) | 462, 1653, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:30 | unresolved (computed) | 450, 1661, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:31 | unresolved (computed) | 459, 1671, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:34 | unresolved (computed) | 470, 1661, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:35 | unresolved (computed) | 462, 1653, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:36 | unresolved (computed) | 450, 1661, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:37 | unresolved (computed) | 459, 1671, -70 | 0 |
| takp-quests: guktop/croc_trigger.lua:38 | unresolved (computed) | 480, 1667, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:13 | unresolved (computed) | 470, 1661, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:14 | unresolved (computed) | 462, 1653, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:17 | unresolved (computed) | 470, 1661, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:18 | unresolved (computed) | 462, 1653, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:19 | unresolved (computed) | 450, 1661, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:22 | unresolved (computed) | 470, 1661, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:25 | an ancient croc (65139) | 462, 1653, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:28 | unresolved (computed) | 470, 1661, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:29 | unresolved (computed) | 462, 1653, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:30 | unresolved (computed) | 450, 1661, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:31 | unresolved (computed) | 459, 1671, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:34 | unresolved (computed) | 470, 1661, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:35 | unresolved (computed) | 462, 1653, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:36 | unresolved (computed) | 450, 1661, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:37 | unresolved (computed) | 459, 1671, -70 | 0 |
| peq-quests: guktop/croc_trigger.lua:38 | unresolved (computed) | 480, 1667, -70 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 28 | circular | after the last waypoint it goes to the first | 8 | 58 | none | 1 |
| 29 | patrol | reverses at each end | 11 | 83 | none | 1 |
| 32 | patrol | reverses at each end | 97 | 153 | none | 1 |
| 34 | circular | after the last waypoint it goes to the first | 78 | 156 | none | 1 |
| 35 | patrol | reverses at each end | 107 | 130 | none | 1 |
| 33 | patrol | reverses at each end | 98 | 153 | none | 1 |
| 31 | patrol | reverses at each end | 71 | 185 | none | 1 |
| 37 | patrol | reverses at each end | 59 | 164 | none | 1 |
| 36 | patrol | reverses at each end | 66 | 110 | none | 1 |
| 41 | patrol | reverses at each end | 23 | 117 | none | 1 |
| 40 | patrol | reverses at each end | 26 | 130 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 25 | 96 | none | 1 |
| 38 | patrol | reverses at each end | 8 | 68 | 6 | 1 |
| 39 | patrol | reverses at each end | 8 | 71 | 3, 5, 6, 7 | 1 |
| 14 | random | picks any other waypoint | 9 | 41 | none | 1 |
| 15 | patrol | reverses at each end | 7 | 80 | none | 1 |
| 30 | patrol | reverses at each end | 122 | 156 | none | 1 |
| 16 | patrol | reverses at each end | 5 | 61 | none | 1 |
| 17 | patrol | reverses at each end | 7 | 126 | none | 1 |
| 18 | patrol | reverses at each end | 15 | 59 | none | 1 |
| 22 | patrol | reverses at each end | 13 | 31 | none | 1 |
| 21 | patrol | reverses at each end | 15 | 97 | none | 1 |
| 11 | patrol | reverses at each end | 6 | 142 | none | 1 |
| 23 | circular | after the last waypoint it goes to the first | 25 | 86 | none | 1 |
| 42 | patrol | reverses at each end | 7 | 134 | 1, 5 | 1 |
| 43 | patrol | reverses at each end | 28 | 159 | none | 1 |
| 13 | patrol | reverses at each end | 5 | 158 | none | 1 |
| 19 | random | picks any other waypoint | 61 | 116 | none | 3 |
| 12 | circular | after the last waypoint it goes to the first | 30 | 166 | none | 1 |
| 26 | patrol | reverses at each end | 12 | 62 | none | 1 |
| 25 | patrol | reverses at each end | 8 | 79 | none | 1 |
| 24 | patrol | reverses at each end | 4 | 65 | none | 1 |
| 10 | patrol | reverses at each end | 2 | 119 | none | 1 |
| 3 | patrol | reverses at each end | 8 | 71 | none | 1 |
| 6 | random | picks any other waypoint | 7 | 68 | none | 1 |
| 9 | patrol | reverses at each end | 8 | 51 | none | 1 |
| 7 | patrol | reverses at each end | 7 | 29 | none | 1 |
| 8 | random | picks any other waypoint | 7 | 34 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 20 | 68 | none | 1 |
| 5 | patrol | reverses at each end | 12 | 73 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 36 | 31 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 17 | 68 | none | 1 |

## Problems found

weightSum 1, floorMismatch 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
