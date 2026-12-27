# Mines of Nurga · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Check the level and group identity of the original goblin camps before using a later ProjectEQ match. The Nurga and Droga populations require separate comparisons.

## Evidence comparison

92 of 92 TAKP points have a ProjectEQ position within five units. ProjectEQ has 92 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 1 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/minesofnurga.html) has a text date of 12/22/02. The roster comparison found 3 notable labels. All matched at least loosely by name.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Overseer Dlubish | takp:g107003 | stationaryPlaceholder | 25 | 10 | a goblin slavedriver ×27, a goblin dirttracer ×8, a goblin stalagknight ×24, a goblin backbiter ×13, a goblin warder ×2, a goblin boneseer ×4, a goblin flashdrowser ×4, a goblin blightcaller ×4, a goblin stonechanter ×4 |
| Overseer Dlubish | takp:g107013 | stationaryPlaceholder | 14 | 4 | a goblin slavedriver ×30, a goblin dirttracer ×6, a goblin stalagknight ×26, a goblin backbiter ×17, a goblin warder ×1, a goblin boneseer ×4, a goblin flashdrowser ×4, a goblin blightcaller ×4, a goblin stonechanter ×4 |
| Overseer Dlubish | takp:g107009 | stationaryPlaceholder | 20 | 10 | a goblin slavedriver ×27, a goblin dirttracer ×8, a goblin stalagknight ×24, a goblin backbiter ×13, a goblin warder ×2, a goblin boneseer ×4, a goblin flashdrowser ×4, a goblin blightcaller ×4, a goblin stonechanter ×4 |
| a fatigued slave | takp:g107081 | stationaryPlaceholder | 3 | 20 | a tortured slave ×40, a tortured slave ×40 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Trunt · [nurga/a_sleeping_ogre.lua L22](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nurga/a_sleeping_ogre.lua#L22) · spawn2 · grid 0
- 107161 · [nurga/a_sleeping_ogre.lua L22](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/nurga/a_sleeping_ogre.lua#L22) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| No TAKP routes | — | — | — | — | — |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — none.
