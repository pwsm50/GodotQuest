# Veeshan's Peak · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

The pinned comparison export has no record for this zone. Retain each dragon timer, any variance and the original heading. Do not substitute the later revamped raid layout.

## Evidence comparison

The pinned ProjectEQ export lacks this zone. Keep TAKP placements provisional.
Quarm differences are recorded by point ID. 0 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/veeshanspeak.html) has a text date of 05/17/03. The roster comparison found 6 notable labels. All matched at least loosely by name.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Silverwing | takp:g108509 | fixed | 1 | 100 | — |
| Phara Dar | takp:g108510 | fixed | 1 | 100 | — |
| Xygoz | takp:g108511 | fixed | 1 | 100 | — |
| Druushk | takp:g108512 | fixed | 1 | 100 | — |
| Nexona | takp:g108513 | fixed | 1 | 100 | — |
| Hoshkar | takp:g108517 | fixed | 1 | 100 | — |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Dynamic actor · [veeshan/guardian_wurm.lua L30](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/veeshan/guardian_wurm.lua#L30) · spawn2 · grid unknown
- Dynamic actor · [veeshan/guardian_wurm.lua L33](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/veeshan/guardian_wurm.lua#L33) · spawn2 · grid unknown
- lava drake · [veeshan/108048.pl L10](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L10) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L11](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L11) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L14](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L14) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L15](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L15) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L16](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L16) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L19](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L19) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L20](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L20) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L21](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L21) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L22](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L22) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L25](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L25) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L26](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L26) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L27](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L27) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L28](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L28) · spawn2 · grid 0
- lava drake · [veeshan/108048.pl L29](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veeshan/108048.pl#L29) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 90 | circular | 1 | 6 | -117, 1735, 680.2 | 133 |
| 84 | patrol | 1 | 6 | -61, 840, 442 | 225 |
| 97 | patrol | 1 | 9 | -1099, -760, 282 | 184 |
| 96 | patrol | 1 | 7 | -1315, -405, 322 | 275 |
| 73 | circular | 1 | 74 | -194, 319, 442 | 836 |
| 95 | circular | 1 | 11 | 1441, 1304, 761.8 | 195 |
| 94 | patrol | 1 | 5 | 1060, 1734, 681.9 | 187 |
| 93 | patrol | 1 | 7 | 81, 1503, 442 | 134 |
| 92 | patrol | 1 | 8 | -567, 1178, 670.5 | 176 |
| 89 | patrol | 1 | 8 | 415, 1339, 591.9 | 227 |
| 91 | patrol | 1 | 8 | 325, 1330, 595.9 | 216 |
| 88 | patrol | 1 | 7 | 650, 1691, 591.9 | 176 |
| 86 | circular | 1 | 7 | 601, 890, 521.9 | 242 |
| 87 | circular | 1 | 7 | 640, 1259, 591.9 | 262 |
| 85 | circular | 1 | 7 | 40, 840, 442 | 239 |
| 98 | random | 1 | 17 | -459, 685, 443.5 | 67 |
| 83 | patrol | 1 | 7 | -767, 840, 442 | 196 |
| 82 | circular | 1 | 9 | -716, -255, 442 | 310 |
| 81 | circular | 1 | 7 | -47, -481, 422 | 292 |
| 79 | circular | 1 | 11 | 52, 486, 361 | 291 |
| 78 | circular | 1 | 9 | 1067, 520, 202 | 310 |
| 74 | random | 1 | 6 | 466, 1188, 269.2 | 133 |
| 75 | patrol | 1 | 3 | 795, 1092, 242 | 262 |
| 77 | circular | 1 | 17 | 900, 798, 202 | 213 |
| 76 | random | 1 | 5 | 1497, 800, 73.4 | 220 |
| 80 | circular | 1 | 6 | 365, -80, 361 | 157 |
| 71 | random | 1 | 6 | 1703, 707, 59.9 | 779 |
| 72 | circular | 1 | 74 | 562, 1463, 272 | 836 |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — floorMismatch 29.
