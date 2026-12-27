# Firiona Vie · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

The historical target is the original settlement. Keep city defenders and the surrounding frontier separate. A later change of ownership should not be imported into the opening roster.

## Evidence comparison

120 of 379 TAKP points have a ProjectEQ position within five units. ProjectEQ has 491 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 86 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/firionavie.html) has a text date of 06/04/01. The roster comparison found 5 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — An Ancient Jasarth.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Maidens Voyage | takp:g222748 | fixed | 1 | 100 | — |
| goblin plaguebringer | takp:g84240 | roamingPlaceholder | 4 | 11 | goblin blightcaller ×11, goblin spirit caller ×11, goblin pillager ×11, a goblin warrior ×11, goblin marauder ×11, goblin raider ×11, goblin battlemaster ×11, goblin adept ×12 |
| Tracker Azeal | takp:g84028 | fixed | 1 | 100 | — |
| Tracker Azeal | takp:g222751 | fixed | 1 | 100 | — |
| Red Eye Jack | takp:g222765 | roamingPlaceholder | 1 | 25 | froglok tsu shaman ×25, froglok nok shaman ×25, froglok tal shaman ×25 |
| Kwinn the Outlander | takp:g222767 | roamingPlaceholder | 1 | 25 | halfling swashbuckler ×5, froglok tsu shaman ×24, froglok nok shaman ×23, froglok tal shaman ×23 |
| Private Goldtouch | takp:g84006 | fixed | 1 | 100 | — |
| Sergeant Daelione | takp:g223457 | fixed | 1 | 100 | — |
| Private Blackbark | takp:g84011 | fixed | 1 | 100 | — |
| goblin blightcaller | takp:g84240 | roamingPlaceholder | 4 | 11 | goblin plaguebringer ×11, goblin spirit caller ×11, goblin pillager ×11, a goblin warrior ×11, goblin marauder ×11, goblin raider ×11, goblin battlemaster ×11, goblin adept ×12 |
| halfling swashbuckler | takp:g222767 | roamingPlaceholder | 1 | 5 | Kwinn the Outlander ×25, froglok tsu shaman ×24, froglok nok shaman ×23, froglok tal shaman ×23 |
| Lady Chromoire | takp:g84244 | roamingPlaceholder | 8 | 2 | Firiona drixie ×16, Firiona drixie ×16, Firiona drixie ×16, Firiona drixie ×16, Firiona drixie ×17, Firiona drixie ×17 |
| Lady Chromoire | takp:g222764 | roamingPlaceholder | 27 | 1 | Firiona drixie ×16, Firiona drixie ×16, Firiona drixie ×16, Firiona drixie ×17, Firiona drixie ×17, Firiona drixie ×17 |
| a pirate destroyer | takp:g222769 | roamingPlaceholder | 4 | 6 | a pirate ×6, a pirate ×6, a pirate cartographer ×6, a pirate ×6, a pilgrim ×6, a pilgrim ×7, a pirate ×7, a pirate ×7, a pirate ×7, a pilgrim ×1, a pilgrim ×7, a pilgrim ×7, a pilgrim ×7, a pilgrim ×7, a pilgrim ×7 |
| a pirate cartographer | takp:g222769 | roamingPlaceholder | 4 | 6 | a pirate ×6, a pirate ×6, a pirate destroyer ×6, a pirate ×6, a pilgrim ×6, a pilgrim ×7, a pirate ×7, a pirate ×7, a pirate ×7, a pilgrim ×1, a pilgrim ×7, a pilgrim ×7, a pilgrim ×7, a pilgrim ×7, a pilgrim ×7 |
| goblin spirit caller | takp:g84240 | roamingPlaceholder | 4 | 11 | goblin plaguebringer ×11, goblin blightcaller ×11, goblin pillager ×11, a goblin warrior ×11, goblin marauder ×11, goblin raider ×11, goblin battlemaster ×11, goblin adept ×12 |
| Mister Fizzle | takp:g448150 | fixed | 1 | 100 | — |
| a forest giant verdant | takp:g84376 | stationaryPlaceholder | 3 | 10 | a forest giant arbor ×90 |
| Gracie F`Liler | takp:g84175 | fixed | 1 | 100 | — |
| Fieldsurgeon Trom | takp:g84204 | fixed | 1 | 100 | — |
| goblin battlemaster | takp:g84240 | roamingPlaceholder | 4 | 11 | goblin plaguebringer ×11, goblin blightcaller ×11, goblin spirit caller ×11, goblin pillager ×11, a goblin warrior ×11, goblin marauder ×11, goblin raider ×11, goblin adept ×12 |
| goblin adept | takp:g84240 | roamingPlaceholder | 4 | 12 | goblin plaguebringer ×11, goblin blightcaller ×11, goblin spirit caller ×11, goblin pillager ×11, a goblin warrior ×11, goblin marauder ×11, goblin raider ×11, goblin battlemaster ×11 |
| Firiona drixie | takp:g84244 | roamingPlaceholder | 8 | 98 | Lady Chromoire ×2 |
| Firiona drixie | takp:g222764 | roamingPlaceholder | 27 | 99 | Lady Chromoire ×1 |
| an ancient Jarsath | takp:g223621 | roamingPlaceholder | 1 | 10 | a drolvarg growler ×20, a drolvarg snarler ×30, a drolvarg savage ×20, a drolvarg scavenger ×20 |
| Vrionele | takp:g84287 | fixed | 1 | 100 | — |
| Shieldbearer Relios | takp:g84288 | fixed | 1 | 100 | — |
| Shieldbearer Buerd | takp:g84290 | fixed | 1 | 100 | — |
| Fyrefly | takp:g84299 | fixed | 1 | 100 | — |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Squire Fuzzmin · [firiona/#Sir_Hobble.lua L4](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/%23Sir_Hobble.lua#L4) · unique_spawn · grid 23
- Hero Goxnok · [firiona/Hero_Goxnok.lua L14](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Hero_Goxnok.lua#L14) · spawn2 · grid 0
- Sir Hobble · [firiona/Lenka_Stoutheart.lua L20](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Lenka_Stoutheart.lua#L20) · unique_spawn · grid 22
- Vekis · [firiona/Sergeant_Daelione.lua L8](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Sergeant_Daelione.lua#L8) · unique_spawn · grid 0
- Hero Goxnok · [firiona/Tracker_Azeal_.lua L11](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Tracker_Azeal_.lua#L11) · spawn2 · grid 0
- a drachnid spy · [firiona/Tracker_Azeal_.lua L12](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Tracker_Azeal_.lua#L12) · spawn2 · grid 0
- Commander Streaven · [firiona/Vekis.lua L10](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Vekis.lua#L10) · unique_spawn · grid 26
- Frode · [firiona/Vekis.lua L11](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/firiona/Vekis.lua#L11) · unique_spawn · grid 0
- Hero Goxnok · [firiona/Hero_Goxnok.pl L19](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/firiona/Hero_Goxnok.pl#L19) · spawn2 · grid 0
- 84312 · [firiona/Sir_Hobble.pl L8](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/firiona/Sir_Hobble.pl#L8) · unique_spawn · grid 0
- Tracker Azeal · [firiona/Tracker_Azeal.pl L19](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/firiona/Tracker_Azeal.pl#L19) · unique_spawn · grid 0
- Hero Goxnok · [firiona/Tracker_Azeal_.pl L17](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/firiona/Tracker_Azeal_.pl#L17) · unique_spawn · grid 0
- a drachnid spy · [firiona/Tracker_Azeal_.pl L18](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/firiona/Tracker_Azeal_.pl#L18) · unique_spawn · grid 0
- 84277 · [firiona/Tracker_Azeal_.pl L31](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/firiona/Tracker_Azeal_.pl#L31) · unique_spawn · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 30 | random | 16 | 49 | 3228.63, -1267.19, -66.94 | 384 |
| 27 | random | 8 | 199 | -1512.15, -904.63, 9.73 | 2325 |
| 32 | random | 31 | 61 | -908.26, 2464.36, 20.69 | 5066 |
| 28 | random | 56 | 334 | -3492.09, -2303.12, 18.7 | 1299 |
| 31 | random | 27 | 36 | 3053.47, 2752.05, -65.36 | 1094 |
| 21 | random | 19 | 22 | -2663, 1818, 130.8 | 1479 |
| 29 | random | 5 | 228 | -1512.15, -904.63, 9.73 | 4426 |
| 15 | patrol | 1 | 12 | 2742, -3496, -76.5 | 278 |
| 17 | patrol | 1 | 8 | 2399, -3529, -77.1 | 202 |
| 13 | patrol | 1 | 5 | 2786, -3257, -76.1 | 235 |
| 24 | patrol | 1 | 10 | 2910, -3483, -76.1 | 367 |
| 16 | patrol | 1 | 7 | 2465, -3619, -76.7 | 235 |
| 14 | patrol | 1 | 10 | 2742, -3496, -76.1 | 274 |
| 33 | random | 6 | 20 | -3627.1, -1655.18, 345.18 | 1011 |
| 10 | circular | 1 | 107 | 6030, 283, -76.55 | 1020 |
| 11 | circular | 1 | 97 | 6038, 291, -75 | 1018 |
| 12 | circular | 1 | 103 | 3462, -1362, -2.28 | 1021 |
| 1 | circular | 1 | 17 | 3558, -1902.9, -85 | 1025 |
| 2 | circular | 1 | 9 | 1289, -3975, -103.01 | 448 |
| 3 | circular | 1 | 14 | 2182, -2973, -77.15 | 433 |
| 4 | circular | 1 | 42 | 3095, 3500, -115.61 | 1366 |
| 5 | circular | 1 | 11 | 3450, -3631, -93 | 584 |
| 6 | circular | 1 | 11 | 3471, -3541, -93.37 | 511 |
| 7 | circular | 1 | 5 | 1740, -2912, -93.37 | 165 |
| 8 | circular | 1 | 5 | 1735.9, -3038.9, -93.01 | 424 |
| 19 | oneWayRepop | 1 | 8 | 2268, -2828, -75 | 986 |
| 20 | patrol | 1 | 10 | -2131, 676, 175.8 | 980 |
| 9 | circular | 1 | 13 | 2252.88, -1674.38, -70.1 | 3069 |
| 18 | oneWayDepop | 1 | 19 | 4421, -5685, -143 | 1307 |
| 25 | oneWayRepop | 1 | 29 | 2945, -3811, -49.4 | 2365 |
| 34 | patrol | 1 | 21 | 1962, -1782, -33.3 | 499 |

Check 12 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — floorMismatch 10, duplicatePoint 1.
