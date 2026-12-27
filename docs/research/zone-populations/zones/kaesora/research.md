# Kaesora · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Check the library, church and drop-down paths as separate elevations. A route crossing a shaft needs support checks before treating it as a bidirectional patrol.

## Evidence comparison

72 of 112 TAKP points have a ProjectEQ position within five units. ProjectEQ has 114 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 1 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/kaesora.html) has a text date of 05/27/01. The roster comparison found 8 notable labels. All matched at least loosely by name.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| spectral librarian | takp:g222715 | roamingPlaceholder | 1 | 33 | minion of Xalgoz ×33, minion of Xalgoz ×34 |
| tortured librarian | takp:g222716 | roamingPlaceholder | 1 | 34 | skeletal minion ×17, minion of Xalgoz ×17, skeletal minion ×16, minion of Xalgoz ×16 |
| gorged ravener | takp:g88094 | roamingPlaceholder | 1 | 33 | hungered ravener ×33, skeletal minion ×34 |
| reaver of Xalgoz | takp:g222719 | stationaryPlaceholder | 1 | 20 | spectral guardian ×40, spectral guardian ×40 |
| frenzied strathbone | takp:g222720 | stationaryPlaceholder | 1 | 25 | strathbone spider ×75 |
| strathbone runelord | takp:g222722 | stationaryPlaceholder | 1 | 30 | briarweb spider ×70 |
| Xalgoz | takp:g222726 | stationaryPlaceholder | 1 | 25 | guardian of Xalgoz ×25, guardian of Xalgoz ×25, guardian of Xalgoz ×25 |
| an iksar spectre | takp:g88047 | stationaryPlaceholder | 1 | 50 | a tome keeper ×50 |
| a tome keeper | takp:g88047 | stationaryPlaceholder | 1 | 50 | an iksar spectre ×50 |
| failed crypt raider | takp:g88092 | roamingPlaceholder | 1 | 20 | spectral guardian ×20, skeletal minion ×20, spectral guardian ×20, skeletal minion ×20 |
| hungered ravener | takp:g88094 | roamingPlaceholder | 1 | 33 | gorged ravener ×33, skeletal minion ×34 |
| a frenzied gnawer | takp:g222706 | roamingPlaceholder | 1 | 25 | strathbone healer ×75 |
| a frenzied gnawer | takp:g88112 | roamingPlaceholder | 3 | 20 | famished ravener ×80 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- a freed soul · [kaesora/enraged_spectral_librarian.lua L11](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L11) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L12](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L12) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L14](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L14) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L15](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L15) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L16](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L16) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L18](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L18) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L19](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L19) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L20](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L20) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L21](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L21) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L23](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L23) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L24](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L24) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L25](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L25) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L26](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L26) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L27](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L27) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L29](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L29) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L30](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L30) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L31](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L31) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L32](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L32) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L33](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L33) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L34](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/enraged_spectral_librarian.lua#L34) · spawn2 · grid 0
- enraged spectral librarian · [kaesora/spectral_librarian.lua L8](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaesora/spectral_librarian.lua#L8) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L11](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L11) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L12](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L12) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L14](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L14) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L15](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L15) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L16](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L16) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L18](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L18) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L19](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L19) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L20](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L20) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L21](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L21) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L23](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L23) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L24](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L24) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L25](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L25) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L26](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L26) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L27](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L27) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L29](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L29) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L30](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L30) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L31](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L31) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L32](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L32) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L33](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L33) · spawn2 · grid 0
- a freed soul · [kaesora/enraged_spectral_librarian.lua L34](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/enraged_spectral_librarian.lua#L34) · spawn2 · grid 0
- enraged spectral librarian · [kaesora/spectral_librarian.pl L24](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/kaesora/spectral_librarian.pl#L24) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 7 | patrol | 1 | 8 | -395, 116, -100.2 | 53 |
| 8 | patrol | 1 | 5 | -392, 97, -100.2 | 38 |
| 23 | random | 1 | 7 | 39, 358, 89.9 | 131 |
| 44 | patrol | 1 | 61 | 607, -178, -241.9 | 85 |
| 45 | patrol | 1 | 77 | 671, -172, -298.2 | 105 |
| 43 | patrol | 1 | 19 | 689, -256, -164.4 | 56 |
| 41 | circular | 1 | 10 | 582, -6, -148.8 | 51 |
| 34 | random | 1 | 5 | 120, 89, 35.1 | 22 |
| 22 | random | 1 | 5 | 53, 55, 3.7 | 30 |
| 1 | patrol | 1 | 13 | -64, 335, 3.7 | 50 |
| 3 | random | 1 | 5 | -73, 264, 3.7 | 33 |
| 2 | patrol | 1 | 14 | -168, 200, 3.7 | 113 |
| 39 | patrol | 1 | 7 | 556, -107, -153.6 | 57 |
| 38 | patrol | 1 | 8 | 516, -125, -157.1 | 44 |
| 37 | patrol | 1 | 28 | 419, -208, -173 | 63 |
| 35 | patrol | 1 | 51 | 471, -101, -157.6 | 83 |
| 42 | patrol | 1 | 50 | 509, 34, -138.1 | 85 |
| 40 | patrol | 1 | 64 | 482, 23, -140.2 | 62 |
| 36 | patrol | 1 | 38 | 451, -271, -186 | 64 |
| 31 | patrol | 1 | 22 | 338, 182, -135.3 | 107 |
| 30 | patrol | 1 | 29 | 243, 229, -97 | 116 |
| 29 | patrol | 1 | 26 | 343, 48, -140.8 | 113 |
| 28 | random | 1 | 6 | 394, 137, -172.1 | 29 |
| 27 | patrol | 1 | 26 | 249, 15, -156.1 | 141 |
| 26 | patrol | 1 | 76 | 128, 20, -60.2 | 115 |
| 25 | patrol | 1 | 82 | 272, -112, -143.2 | 115 |
| 24 | patrol | 1 | 124 | 135, -2, -61 | 125 |
| 32 | random | 1 | 7 | 287, -203, -104.9 | 26 |
| 33 | patrol | 1 | 35 | 279, -131, -29.4 | 73 |
| 21 | patrol | 1 | 15 | -112, 298, -147.1 | 110 |
| 20 | patrol | 1 | 12 | -146, 297, -122.3 | 128 |
| 18 | patrol | 1 | 6 | -228, 217, -108.8 | 51 |
| 19 | patrol | 1 | 10 | -83, 199, -124.1 | 78 |
| 17 | patrol | 1 | 11 | -234, 248, -108.2 | 65 |
| 16 | patrol | 1 | 5 | -641, 181, -105.9 | 40 |
| 15 | patrol | 1 | 9 | -644, 167, -107.2 | 34 |
| 13 | randomPath | 1 | 13 | -643, 204, -110 | 49 |
| 14 | randomPath | 1 | 13 | -615, 201, -110 | 49 |
| 6 | patrol | 1 | 14 | -439, 117, -100.8 | 79 |
| 5 | patrol | 1 | 19 | -418, 77, -100.8 | 79 |
| 10 | patrol | 1 | 25 | -313, 181, -108.2 | 72 |
| 11 | patrol | 1 | 11 | -444, 210, -108.2 | 79 |
| 9 | patrol | 1 | 64 | -356, 10, -100.2 | 156 |
| 4 | randomPath | 1 | 41 | -86, 56, 2 | 97 |
| 12 | patrol | 1 | 47 | -352, -56, -108.2 | 156 |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — none.
