# Field of Bone · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Treat the pit rim, pit floor and Kurn approach separately. For a rare with several potential locations compare the group limit with the number of candidate points before estimating availability. The Iksar manslayer death callback spawns type 78211 at the death coordinates and preserves heading. Its successor is not a second permanent camp.

## Evidence comparison

38 of 351 TAKP points have a ProjectEQ position within five units. ProjectEQ has 366 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 37 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/fieldofbone.html) has a text date of 03/07/01. The roster comparison found 8 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Jairnel Mafury.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Iksar Dakoit | takp:g222728 | linkedPool | 3 | 1 | emerald fencer ×20, a heartsting scorpion ×20, an Iksar manslayer ×20, greater skeleton ×20, lesser charbone skeleton ×19 |
| Scourgetail Scorpion | takp:g222782 | fixed | 1 | 100 | — |
| a rogue shaman | takp:g222783 | roamingPlaceholder | 1 | 30 | an iksar bandit ×35, an Iksar bandit ×35 |
| a scaled prowler | takp:g222784 | roamingPlaceholder | 1 | 2 | a giant scorpion ×16, a scaled wolf stalker ×16, scalebone skeleton ×16, carrion shredder ×16, a large scorpion ×17, skeleton ×17 |
| Trooper Taer | takp:g222443 | fixed | 1 | 100 | — |
| Oracle Qulin | takp:g78064 | fixed | 1 | 100 | — |
| Trooper Gummin | takp:g78069 | fixed | 1 | 100 | — |
| Crusader Bodli | takp:g78071 | fixed | 1 | 100 | — |
| Crusader Quarg | takp:g78072 | fixed | 1 | 100 | — |
| Trooper Chikzik | takp:g78073 | fixed | 1 | 100 | — |
| Trooper Harpin | takp:g78074 | fixed | 1 | 100 | — |
| Trooper Grouko | takp:g78075 | fixed | 1 | 100 | — |
| Trooper Mozo | takp:g78076 | fixed | 1 | 100 | — |
| Warlord Zyzz | takp:g78077 | fixed | 1 | 100 | — |
| Gharg Oberbord | takp:g78090 | fixed | 1 | 100 | — |
| Pendle Dashinger | takp:g78102 | fixed | 1 | 100 | — |
| Kerosh Blackhand | takp:g78132 | stationaryPlaceholder | 1 | 30 | an Iksar marauder ×70 |
| Jairnel Marfury | takp:g78134 | fixed | 1 | 100 | — |
| Sythrax guardian | takp:g78154 | fixed | 3 | 100 | — |
| Servant of Sythrax | takp:g78312 | stationaryPlaceholder | 8 | 33 | servant of Sythrax ×33, servant of Sythrax ×34 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- a lesser spirit · [fieldofbone/an_Iksar_manslayer.lua L3](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/an_Iksar_manslayer.lua#L3) · spawn2 · grid 0
- An Arisen Iksar · [fieldofbone/Oracle_Qulin.lua L12](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/fieldofbone/Oracle_Qulin.lua#L12) · spawn2 · grid 0
- a lesser spirit · [fieldofbone/#an_iksar_manslayer.pl L8](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/fieldofbone/%23an_iksar_manslayer.pl#L8) · spawn2 · grid 0
- 78212 · [fieldofbone/Mardic_Crimsonsteel.lua L23](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/fieldofbone/Mardic_Crimsonsteel.lua#L23) · spawn2 · grid 0
- 78213 · [fieldofbone/Mardic_Crimsonsteel.lua L30](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/fieldofbone/Mardic_Crimsonsteel.lua#L30) · spawn2 · grid 0
- bonecrawler · [fieldofbone/Oracle_Qulin.lua L13](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/fieldofbone/Oracle_Qulin.lua#L13) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 15 | random | 36 | 89 | 1534.4, -3023.03, 106.5 | 431 |
| 9 | random | 5 | 25 | 2431, -557, -91 | 62 |
| 16 | random | 27 | 73 | 2220.87, -1347.77, -49.37 | 286 |
| 5 | circular | 1 | 17 | 3131, -2109, 46.98 | 462 |
| 10 | random | 2 | 13 | 2485, -448, -91 | 60 |
| 3 | patrol | 2 | 21 | -892, 2818, -100 | 779 |
| 11 | random | 4 | 27 | 2246, -288, -91 | 42 |
| 6 | circular | 1 | 24 | 3138, -2548, 7.99 | 601 |
| 12 | random | 4 | 26 | 2403, -159, -88 | 31 |
| 7 | patrol | 1 | 17 | 2674, -294, 14 | 203 |
| 1 | patrol | 1 | 4 | 3200, 1563, -151 | 95 |
| 4 | circular | 1 | 15 | 2920.88, 3454.13, -126.25 | 478 |
| 8 | patrol | 1 | 19 | 2414, -293, -91 | 180 |
| 2 | circular | 1 | 14 | 3594, -2633, 7.84 | 510 |
| 13 | oneWayRepop | 1 | 11 | 432, -1969, -50.4 | 1609 |
| 14 | circular | 1 | 21 | 233, -386, -52.5 | 2067 |
| 17 | patrol | 1 | 6 | -119, -1438, -51 | 277 |

Check 18 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — floorMismatch 5.
