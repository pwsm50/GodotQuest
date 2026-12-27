# The Dreadlands · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Check the gap between the spires, the Karnor perimeter and the elevated approach. For long roaming legs inspect the path mode and the group limit before treating a named as a fixed camp.

## Evidence comparison

49 of 262 TAKP points have a ProjectEQ position within five units. ProjectEQ has 276 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 259 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/dreadlands.html) has a text date of 02/16/02. The roster comparison found 6 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Gorgul Paclock, Treeflayer, Wulfare Lonewolf.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Gorenaire | takp:g223114 | fixed | 1 | 100 | — |
| rotting skeleton | takp:g223327 | stationaryPlaceholder | 1 | 2 | greater plaguebone ×25, plaguebone skeleton ×73 |
| Nexus Scion | takp:g86098 | fixed | 1 | 100 | — |
| Brother Balatin | takp:g86136 | stationaryPlaceholder | 1 | 50 | plaguebone skeleton ×50 |
| wraithbone champion | takp:g86149 | stationaryPlaceholder | 3 | 20 | greater plaguebone ×20, greater spurbone ×60 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Brother Balatin · [dreadlands/Brother_Balatin.lua L21](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dreadlands/Brother_Balatin.lua#L21) · spawn2 · grid 0
- 86174 · [dreadlands/#mage_trap.lua L13](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/dreadlands/%23mage_trap.lua#L13) · spawn2 · grid 0
- 86155 · [dreadlands/Brother_Balatin.pl L34](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/dreadlands/Brother_Balatin.pl#L34) · spawn2 · grid 0
- 86172 · [dreadlands/player.lua L11](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/dreadlands/player.lua#L11) · spawn2 · grid 0
- 893 · [dreadlands/player.lua L39](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/dreadlands/player.lua#L39) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 10 | circular | 1 | 222 | -5736.09, -209.71, 138.18 | 686 |
| 9 | circular | 1 | 98 | -6070.12, 378.24, 288.71 | 1434 |
| 6 | patrol | 1 | 102 | 3458, -415, 385.8 | 119 |
| 5 | patrol | 1 | 111 | 3500, -381, 385.1 | 144 |
| 4 | patrol | 1 | 25 | 3714, -2803, 720.3 | 105 |
| 3 | patrol | 1 | 86 | 3717, -2885, 720.3 | 148 |
| 7 | patrol | 1 | 101 | 4877, 2395, 1053.3 | 134 |
| 2 | random | 2 | 17 | 2032, -606, 311.5 | 178 |
| 1 | circular | 1 | 242 | 5410, 180, 1153.69 | 308 |
| 8 | circular | 1 | 266 | -5893, 380, 159.07 | 2119 |
| 12 | patrol | 1 | 43 | 5604, 135, 1219 | 177 |

Check 24 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — weightSum 1, floorMismatch 117, duplicatePoint 1.
