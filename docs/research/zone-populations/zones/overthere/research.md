# The Overthere · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Separate the outpost guard population from the field roamers. Compare the cliff approach, docks and ramps by elevation and preserve any time restrictions before estimating availability.

## Evidence comparison

121 of 423 TAKP points have a ProjectEQ position within five units. ProjectEQ has 433 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 3 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/overthere) has no parsed text date. The roster comparison found 8 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — General D'Veers.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Bloated Belly | takp:g222785 | fixed | 1 | 100 | — |
| Modani Qu`Loni | takp:g222822 | roamingPlaceholder | 1 | 40 | a scorpikis ×60 |
| Zorash | takp:g222816 | stationaryPlaceholder | 18 | 5 | a Sarnak gem oracle ×3, a Sarnak knight ×28, a Sarnak partisan ×25, a Sarnak berzerker ×29, a Sarnak enthusiast ×10 |
| Kurron Ni | takp:g222659 | fixed | 1 | 100 | — |
| Dragoon T`Vex | takp:g93084 | fixed | 1 | 100 | — |
| Dragoon V`Resh | takp:g93086 | fixed | 1 | 100 | — |
| General V`Deers | takp:g93087 | fixed | 1 | 100 | — |
| Iron Sentinel | takp:g93089 | fixed | 3 | 100 | — |
| Scorpikis Guardian | takp:g93094 | fixed | 5 | 100 | — |
| Siladdarae N`Riese | takp:g93109 | fixed | 1 | 100 | — |
| Slicia J`Singe | takp:g93110 | fixed | 1 | 100 | — |
| Dragoon Barber W`Selo | takp:g93124 | fixed | 1 | 100 | — |
| Dragoon V`Lask | takp:g93125 | fixed | 1 | 100 | — |
| Iron Guardian | takp:g93141 | fixed | 1 | 100 | — |
| Stishovite | takp:g93142 | fixed | 1 | 100 | — |
| Tourmaline | takp:g93144 | fixed | 1 | 100 | — |
| Corundium | takp:g93145 | fixed | 1 | 100 | — |
| Admiral Tylix | takp:g93159 | fixed | 1 | 100 | — |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- a glowing cliff golem · [overthere/Alchemist_Granika.lua L19](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Alchemist_Granika.lua#L19) · spawn2 · grid 46
- Watch Sergeant Grolj · [overthere/Alchemist_Granika.lua L20](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Alchemist_Granika.lua#L20) · spawn2 · grid 5
- an undead marine · [overthere/Alchemist_Granika.lua L21](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Alchemist_Granika.lua#L21) · spawn2 · grid 47
- an undead marine · [overthere/Alchemist_Granika.lua L22](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Alchemist_Granika.lua#L22) · spawn2 · grid 48
- an undead marine · [overthere/Alchemist_Granika.lua L23](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Alchemist_Granika.lua#L23) · spawn2 · grid 49
- an undead marine · [overthere/Alchemist_Granika.lua L24](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Alchemist_Granika.lua#L24) · spawn2 · grid 50
- Kurron Ni · [overthere/Kurron_Ni.lua L28](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Kurron_Ni.lua#L28) · unique_spawn · grid 0
- a Kunark rhino · [overthere/Alchemist_Granika.pl L20](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/overthere/Alchemist_Granika.pl#L20) · spawn2 · grid 0
- 93303 · [overthere/Alchemist_Granika.pl L21](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/overthere/Alchemist_Granika.pl#L21) · spawn2 · grid 0
- 93303 · [overthere/Alchemist_Granika.pl L22](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/overthere/Alchemist_Granika.pl#L22) · spawn2 · grid 0
- 93303 · [overthere/Alchemist_Granika.pl L23](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/overthere/Alchemist_Granika.pl#L23) · spawn2 · grid 0
- 93189 · [overthere/Ixpacan.pl L41](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/overthere/Ixpacan.pl#L41) · spawn2 · grid 0
- 93306 · [overthere/player.pl L6](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/overthere/player.pl#L6) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 39 | random | 1 | 4 | 780, 711, -508.7 | 213 |
| 38 | random | 1 | 5 | 866, 1051, -430.2 | 293 |
| 37 | random | 1 | 4 | 1041, 719, -511.6 | 354 |
| 36 | patrol | 1 | 6 | 645, 689, -505.8 | 244 |
| 40 | patrol | 1 | 10 | 326, 935, -460.3 | 142 |
| 41 | patrol | 1 | 7 | -176, 933, -468.1 | 438 |
| 35 | patrol | 1 | 6 | 416, 430, -533 | 232 |
| 32 | patrol | 1 | 19 | 1325, 297, -625.4 | 202 |
| 30 | patrol | 1 | 14 | 1341, -95, -570.7 | 172 |
| 31 | patrol | 1 | 24 | 1025, 182, -500.6 | 153 |
| 34 | patrol | 1 | 14 | 663, 148, -529.6 | 101 |
| 33 | patrol | 1 | 11 | 517, 221, -549.3 | 403 |
| 27 | patrol | 1 | 25 | -243, 439, -508.9 | 151 |
| 28 | patrol | 1 | 17 | 229, 98, -518.4 | 175 |
| 29 | patrol | 1 | 8 | 336, -20, -518.5 | 195 |
| 42 | patrol | 1 | 4 | 293, 424, -526.5 | 261 |
| 43 | patrol | 1 | 3 | 62, 148, -545.9 | 236 |
| 44 | patrol | 1 | 7 | -3, 134, -546.8 | 228 |
| 23 | patrol | 1 | 27 | -840, 355, -519 | 96 |
| 22 | random | 1 | 6 | -751, 174, -553.7 | 41 |
| 25 | random | 1 | 7 | -632, 370, -519 | 37 |
| 21 | patrol | 1 | 6 | -972, 107, -551.2 | 118 |
| 26 | patrol | 1 | 12 | -417, -6, -524.9 | 152 |
| 45 | patrol | 1 | 14 | -207, -4, -523.3 | 179 |
| 19 | patrol | 1 | 5 | -81, -855, -355 | 104 |
| 20 | patrol | 1 | 8 | -194, -376, -487 | 215 |
| 16 | random | 1 | 11 | -839, -881, -346.3 | 596 |
| 17 | patrol | 1 | 18 | -776, -867, -347.2 | 193 |
| 18 | patrol | 1 | 6 | -89, -949, -318.2 | 282 |
| 7 | patrol | 1 | 5 | 2978, 2910, -168 | 322 |
| 6 | patrol | 1 | 2 | 3137, 3023, -157 | 249 |
| 3 | circular | 1 | 4 | 2162.88, 2452, -49.25 | 38 |
| 2 | patrol | 1 | 4 | 3097, 2276, -45 | 216 |
| 1 | patrol | 1 | 4 | 1961, 2722, -45 | 97 |
| 24 | patrol | 1 | 29 | -866, 408, -519 | 154 |
| 15 | oneWayDepop | 1 | 30 | 1589, 4846, -181 | 796 |

Check 51 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — floorMismatch 13, duplicatePoint 5.
