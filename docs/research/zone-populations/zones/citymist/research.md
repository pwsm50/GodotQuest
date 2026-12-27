# The City of Mist · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Compare undead at the same horizontal position by floor. Keep the upper walkways and the courtyard separate. Treat scripted reavers and follow-up appearances as event evidence rather than extra permanent inhabitants.

## Evidence comparison

152 of 152 TAKP points have a ProjectEQ position within five units. ProjectEQ has 152 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 152 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/cityofmist.html) has a text date of 02/16/02. The roster comparison found 11 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Lord Ghiosk, Lord Kizaul, Lord Rak'Ashiir, Mardon, Neh'Ashiir.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| a human skeleton | takp:g90146 | stationaryPlaceholder | 1 | 25 | a mist golem ×25, a fog golem ×30, an army behemoth ×20 |
| Captain of the Guard | takp:g222968 | stationaryPlaceholder | 2 | 4 | an apparition ×24, plaguebone skeleton ×24, an apparition ×24, plaguebone skeleton ×24 |
| Captain of the Guard | takp:g222974 | stationaryPlaceholder | 1 | 4 | greater spurbone ×24, plaguebone skeleton ×24, greater spurbone ×24, plaguebone skeleton ×24 |
| Captain of the Guard | takp:g222960 | stationaryPlaceholder | 1 | 4 | a shadow ×24, an apparition ×24, a shadow ×24, an apparition ×24 |
| Captain of the Guard | takp:g222958 | stationaryPlaceholder | 7 | 3 | a shadow ×24, a haze golem ×49, a shadow ×24 |
| Captain of the Guard | takp:g222956 | stationaryPlaceholder | 4 | 5 | spurbone skeleton ×15, a shadow ×20, plaguebone skeleton ×20, a shadow ×20, plaguebone skeleton ×20 |
| Captain of the Guard | takp:g222955 | stationaryPlaceholder | 6 | 4 | a shadow ×48, a shadow ×48 |
| Captain of the Guard | takp:g222959 | stationaryPlaceholder | 1 | 6 | a vapor golem ×48, plaguebone skeleton ×23, plaguebone skeleton ×23 |
| Captain of the Guard | takp:g90173 | stationaryPlaceholder | 1 | 4 | plaguebone skeleton ×48, plaguebone skeleton ×48 |
| Captain of the Guard | takp:g222957 | stationaryPlaceholder | 1 | 2 | a vapor golem ×49, a haze golem ×49 |
| Lhranc | takp:g222954 | fixed | 1 | 100 | — |
| Wraith of Jaxion | takp:g222991 | roamingPlaceholder | 1 | 25 | gyrating goo ×75 |
| spectral courier | takp:g90165 | stationaryPlaceholder | 3 | 10 | spurbone skeleton ×15, a shadow ×15, a haze golem ×15, plaguebone skeleton ×15, a shadow ×15, plaguebone skeleton ×15 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Marl Kastane · [citymist/#Lhranc.lua L7](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Lhranc.lua#L7) · spawn2 · grid 0
- Lord Rak`Ashiir · [citymist/#Lord_Rak-Ashiir.lua L25](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Lord_Rak-Ashiir.lua#L25) · spawn2 · grid 0
- Neh`Ashiir · [citymist/#Neh-Ashiir.lua L8](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Neh-Ashiir.lua#L8) · spawn2 · grid 0
- a black reaver · [citymist/90005.lua L5](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/90005.lua#L5) · spawn2 · grid 0
- Dynamic actor · [citymist/90005.lua L7](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/90005.lua#L7) · spawn2 · grid 90177
- a black reaver · [citymist/90007.lua L5](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/90007.lua#L5) · spawn2 · grid 0
- Lord Ghiosk · [citymist/90007.lua L7](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/90007.lua#L7) · unique_spawn · grid 0
- a black reaver · [citymist/90008.lua L5](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/90008.lua#L5) · spawn2 · grid 0
- Neh`Ashiir · [citymist/90008.lua L7](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/90008.lua#L7) · unique_spawn · grid 0
- a black reaver · [citymist/90009.lua L5](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/90009.lua#L5) · spawn2 · grid 0
- Lord Rak`Ashiir · [citymist/90009.lua L7](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/90009.lua#L7) · unique_spawn · grid 0
- Lhranc · [citymist/Lhranc.lua L23](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/Lhranc.lua#L23) · spawn2 · grid 0
- 90189 · [citymist/#Lhranc.lua L7](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/citymist/%23Lhranc.lua#L7) · spawn2 · grid 0
- greater spurbone · [citymist/#Lord_Rak-Ashiir.lua L25](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/citymist/%23Lord_Rak-Ashiir.lua#L25) · spawn2 · grid 0
- an apparition · [citymist/#Neh-Ashiir.lua L8](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/citymist/%23Neh-Ashiir.lua#L8) · spawn2 · grid 0
- plaguebone skeleton · [citymist/Lhranc.lua L23](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/citymist/Lhranc.lua#L23) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 34 | patrol | 1 | 12 | 158, 142, 273.6 | 44 |
| 33 | patrol | 1 | 17 | 152, 144, 275.5 | 37 |
| 31 | patrol | 1 | 13 | 172, 190, 273.6 | 41 |
| 32 | patrol | 1 | 16 | 181, 190, 274.3 | 38 |
| 29 | patrol | 1 | 12 | -28, 80, 273.6 | 110 |
| 30 | patrol | 1 | 10 | 19, 139, 273.6 | 111 |
| 27 | random | 1 | 6 | -58, -187, 291.6 | 43 |
| 28 | patrol | 1 | 21 | -75, -189, 292.2 | 101 |
| 25 | patrol | 1 | 6 | -340, -149, 263.6 | 241 |
| 26 | patrol | 1 | 8 | -241, -162, 273.6 | 223 |
| 22 | random | 1 | 3 | -333, 147, 273.6 | 114 |
| 23 | patrol | 1 | 16 | -391, 124, 255.6 | 70 |
| 21 | patrol | 1 | 16 | -396, 102, 255.6 | 73 |
| 20 | patrol | 1 | 18 | -257, 150, 255.6 | 69 |
| 19 | patrol | 1 | 5 | -367, 259, 255 | 209 |
| 24 | patrol | 1 | 8 | -367, 259, 255 | 118 |
| 35 | random | 1 | 4 | 372, 0, 94.3 | 15 |
| 36 | patrol | 1 | 9 | 371, -27, 93 | 36 |
| 9 | patrol | 1 | 11 | -603, 279, 75.7 | 270 |
| 8 | patrol | 1 | 11 | -635, 279, 75.7 | 281 |
| 7 | patrol | 1 | 8 | -347, 279, 75.7 | 188 |
| 6 | random | 1 | 4 | -307, 261, 75 | 34 |
| 14 | random | 1 | 6 | -308, -172, 75.7 | 20 |
| 12 | random | 1 | 7 | -323, 61, 75.7 | 90 |
| 17 | patrol | 1 | 22 | -639, -116, 77.5 | 311 |
| 16 | patrol | 1 | 23 | -521, -260, 75.7 | 231 |
| 15 | patrol | 1 | 8 | -518, -259, 75.7 | 295 |
| 11 | patrol | 1 | 8 | -321, 117, 75 | 244 |
| 10 | patrol | 1 | 18 | -453, -114, 75.7 | 244 |
| 13 | patrol | 1 | 7 | -459, -114, 75.7 | 249 |
| 3 | random | 2 | 13 | 441, 279, 3.1 | 77 |
| 5 | patrol | 1 | 20 | 441, -243, 3.7 | 524 |
| 1 | random | 1 | 9 | 441, -257, 3.1 | 93 |
| 2 | random | 2 | 11 | -258, -259, 75 | 115 |
| 4 | patrol | 1 | 20 | 203, -258, 41.6 | 536 |
| 18 | patrol | 1 | 27 | -656, -129, 75.7 | 295 |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — none.
