# Mines of Droga · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Use the pre-revamp goblin population as the target. Keep any higher-level ProjectEQ replacements separate and verify the dungeon level before assigning goblin placeholders.

## Evidence comparison

466 of 467 TAKP points have a ProjectEQ position within five units. ProjectEQ has 464 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 3 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/templeofdroga.html) has a text date of 05/27/01. The roster comparison found 6 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Chief RukGus, Stitcher.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Chief RokGus | takp:g223159 | stationaryPlaceholder | 1 | 40 | a goblin cavehunter ×10, a goblin taskmaster ×15, a goblin depredator ×6, a goblin adept ×7, a goblin boneslaver ×5, a goblin legate ×7, a goblin dirtscriber ×5, a goblin flamedrowser ×5 |
| Soothsayer Dregzak | takp:g223160 | stationaryPlaceholder | 1 | 35 | a goblin cavehunter ×10, a goblin taskmaster ×15, a goblin depredator ×10, a goblin adept ×10, a goblin legate ×10, a goblin flamedrowser ×10 |
| a maddened Burynai | takp:g223161 | roamingPlaceholder | 3 | 20 | a goblin cavehunter ×10, a goblin bodyguard ×5, a goblin taskmaster ×15, a goblin depredator ×10, a goblin adept ×10, a goblin boneslaver ×5, a goblin legate ×10, a goblin dirtscriber ×5, a goblin flamedrowser ×10 |
| an Iksar slave | takp:g81003 | stationaryPlaceholder | 1 | 25 | a crazed iksar slave ×75 |
| an Iksar slave | takp:g223162 | stationaryPlaceholder | 1 | 50 | an enslaved iksar ×50 |
| a goblin bodyguard | takp:g223161 | roamingPlaceholder | 3 | 5 | a maddened Burynai ×20, a goblin cavehunter ×10, a goblin taskmaster ×15, a goblin depredator ×10, a goblin adept ×10, a goblin boneslaver ×5, a goblin legate ×10, a goblin dirtscriber ×5, a goblin flamedrowser ×10 |
| a goblin penkeeper | takp:g223167 | stationaryPlaceholder | 1 | 25 | a goblin cavehunter ×25, a goblin taskmaster ×25, a goblin depredator ×25 |
| an enslaved iksar | takp:g223162 | stationaryPlaceholder | 1 | 50 | an Iksar slave ×50 |
| a goblin penmaster | takp:g223168 | stationaryPlaceholder | 1 | 25 | a goblin cavehunter ×25, a goblin taskmaster ×25, a goblin depredator ×25 |
| Overseer Dlubish | takp:g81449 | roamingPlaceholder | 2 | 28 | a goblin dirttracer ×9, a goblin slavedriver ×9, a goblin stonechanter ×9, a goblin flashdrowser ×9, a goblin blightcaller ×9, a goblin boneseer ×9, a goblin stalagknight ×9, a goblin backbiter ×9 |
| a goblin canyoneer | takp:g225848 | roamingPlaceholder | 2 | 10 | a goblin dirttracer ×10, a goblin slavedriver ×10, a goblin stonechanter ×10, a goblin flashdrowser ×25, a goblin blightcaller ×10, a goblin stalagknight ×10, a goblin backbiter ×15 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Warlord Skargus · [droga/an_angry_goblin.lua L29](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/droga/an_angry_goblin.lua#L29) · unique_spawn · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 56 | patrol | 1 | 12 | -239, 310, -171.4 | 45 |
| 95 | patrol | 1 | 19 | 2086, 41, -306.4 | 67 |
| 97 | patrol | 1 | 11 | 2101, -272, -331.4 | 105 |
| 98 | patrol | 1 | 19 | 2147, -566, -333.3 | 130 |
| 5 | patrol | 1 | 17 | 482, 259, -187.5 | 135 |
| 96 | patrol | 1 | 18 | 2065, -138, -329.8 | 76 |
| 86 | patrol | 1 | 27 | 2070, 293, -283.4 | 188 |
| 85 | patrol | 1 | 39 | 1740, 187, -251.4 | 183 |
| 81 | patrol | 1 | 21 | 1596, 253, -251.5 | 75 |
| 82 | patrol | 1 | 16 | 1655, 80, -251.4 | 111 |
| 83 | patrol | 1 | 14 | 1763, -15, -267.5 | 79 |
| 84 | patrol | 1 | 21 | 1482, 110, -246.7 | 93 |
| 79 | patrol | 1 | 12 | 967, 145, -219.5 | 169 |
| 80 | patrol | 1 | 22 | 1256, 127, -219.5 | 200 |
| 78 | patrol | 1 | 18 | 880, 57, -219.4 | 180 |
| 77 | patrol | 1 | 24 | 152, 1283, 4.3 | 103 |
| 75 | patrol | 1 | 28 | 0, 930, -47 | 141 |
| 76 | patrol | 1 | 29 | 0, 1133, 3.7 | 142 |
| 74 | patrol | 1 | 32 | -3, 689, -75.5 | 104 |
| 73 | patrol | 1 | 37 | -125, 689, -120.6 | 117 |
| 57 | patrol | 1 | 6 | -131, 378, -171.5 | 47 |
| 58 | patrol | 1 | 18 | -237, 415, -138.5 | 208 |
| 59 | patrol | 1 | 16 | -339, 398, -139.5 | 235 |
| 60 | patrol | 1 | 17 | -489, 104, -139.5 | 98 |
| 61 | patrol | 1 | 9 | -519, 83, -139.5 | 99 |
| 62 | patrol | 1 | 10 | -530, 52, -139.4 | 191 |
| 63 | patrol | 1 | 12 | -425, 14, -145 | 182 |
| 66 | patrol | 1 | 16 | -870, 156, -171.5 | 171 |
| 67 | patrol | 1 | 13 | -1068, -155, -171.5 | 101 |
| 68 | patrol | 1 | 11 | -1151, -454, -171.5 | 131 |
| 69 | random | 1 | 5 | -991, -407, -171.4 | 64 |
| 71 | random | 1 | 4 | -1382, -352, -171.5 | 43 |
| 70 | patrol | 1 | 11 | -1382, -350, -171.4 | 202 |
| 72 | random | 1 | 6 | -1168, -649, -172.8 | 24 |
| 14 | patrol | 1 | 15 | -940, -1159, -171.5 | 130 |
| 19 | random | 1 | 5 | -902, -578, -171.4 | 53 |
| 17 | patrol | 1 | 14 | -726, -357, -171.5 | 115 |
| 20 | patrol | 1 | 25 | -750, -101, -171.5 | 149 |
| 21 | patrol | 1 | 27 | -922, -753, -172.8 | 188 |
| 18 | patrol | 1 | 11 | -746, -142, -171.5 | 124 |
| 22 | patrol | 1 | 22 | -746, -64, -171.5 | 140 |
| 16 | patrol | 1 | 27 | -738, -50, -171.5 | 172 |
| 15 | random | 1 | 5 | -624, -847, -171.3 | 31 |
| 12 | patrol | 1 | 7 | -134, 314, -172.8 | 51 |
| 48 | patrol | 1 | 7 | -73, 369, -172.8 | 29 |
| 13 | patrol | 1 | 7 | -132, 345, -171.5 | 61 |
| 23 | patrol | 1 | 30 | 117, -383, -171.5 | 136 |
| 24 | patrol | 1 | 24 | -125, -470, -171.4 | 130 |
| 25 | patrol | 1 | 19 | -155, -528, -171.5 | 181 |
| 26 | patrol | 1 | 14 | -126, -529, -171.5 | 270 |
| 27 | patrol | 1 | 11 | -140, -556, -171.4 | 105 |
| 28 | patrol | 1 | 5 | -334, -817, -188.8 | 101 |
| 29 | patrol | 1 | 10 | -49, -777, -187.4 | 162 |
| 31 | patrol | 1 | 13 | 162, -737, -187.4 | 142 |
| 30 | patrol | 1 | 11 | 163, -734, -187.5 | 170 |
| 39 | patrol | 1 | 8 | 182, -937, -187.5 | 97 |
| 38 | patrol | 1 | 16 | 198, -1087, -186.5 | 131 |
| 32 | random | 1 | 8 | 1037, -849, -187.5 | 51 |
| 33 | random | 1 | 6 | 1037, -834, -187.5 | 233 |
| 34 | patrol | 1 | 10 | 943, -816, -187.5 | 176 |
| 41 | random | 1 | 5 | 398, -240, -203.5 | 26 |
| 40 | patrol | 1 | 10 | 293, -431, -203.4 | 79 |
| 35 | patrol | 1 | 14 | 835, -607, -187.5 | 505 |
| 37 | patrol | 1 | 23 | 340, -860, -187.5 | 205 |
| 36 | patrol | 1 | 13 | 810, -656, -187.4 | 234 |
| 42 | patrol | 1 | 12 | 1089, -184, -139.5 | 119 |
| 43 | patrol | 1 | 8 | 1076, -328, -188.3 | 105 |
| 44 | patrol | 1 | 25 | 819, -182, -201.7 | 100 |
| 45 | patrol | 1 | 12 | 752, -44, -203.4 | 124 |
| 46 | patrol | 1 | 13 | 547, -274, -203.5 | 110 |
| 47 | patrol | 1 | 16 | 718, 15, -203.5 | 103 |
| 9 | patrol | 1 | 11 | 299, 167, -187.5 | 93 |
| 6 | patrol | 1 | 21 | 386, 358, -171.5 | 85 |
| 7 | patrol | 1 | 11 | 361, 163, -187.5 | 260 |
| 8 | patrol | 1 | 6 | 324, 162, -187.4 | 238 |
| 4 | patrol | 1 | 11 | 383, 541, -203.3 | 108 |
| 3 | patrol | 1 | 27 | 491, 1061, -75.5 | 182 |
| 2 | patrol | 1 | 18 | 410, 1075, -59.5 | 122 |
| 1 | patrol | 1 | 18 | 368, 1455, 4.38 | 51 |
| 52 | patrol | 1 | 15 | 1391, 582, -251.5 | 184 |
| 51 | patrol | 1 | 9 | 1436, 275, -245.1 | 248 |
| 50 | patrol | 1 | 14 | 1370, 193, -224.8 | 137 |
| 49 | patrol | 1 | 13 | 1371, -56, -230.4 | 101 |
| 11 | random | 1 | 5 | 82, -214, -172.8 | 104 |
| 10 | patrol | 1 | 6 | 180, 86, -187.5 | 65 |
| 91 | random | 1 | 4 | 1944, 581, -218.5 | 92 |
| 93 | patrol | 1 | 8 | 1992, 465, -247.5 | 55 |
| 94 | patrol | 1 | 13 | 1993, 465, -247.5 | 45 |
| 88 | patrol | 1 | 5 | 1969, 575, -263.5 | 83 |
| 87 | patrol | 1 | 16 | 2000, 513, -267.5 | 39 |
| 90 | patrol | 1 | 15 | 1877, 726, -219.5 | 143 |
| 92 | patrol | 1 | 14 | 2043, 651, -251.5 | 123 |
| 89 | patrol | 1 | 17 | 1799, 551, -251.5 | 119 |
| 55 | patrol | 1 | 27 | 240, -168, -181.4 | 237 |
| 54 | patrol | 1 | 47 | 239, -175, -181.1 | 250 |
| 53 | patrol | 1 | 30 | 346, 67, -187.5 | 181 |
| 65 | patrol | 1 | 7 | -358, -68, -171.5 | 82 |
| 64 | random | 1 | 6 | -374, 23, -171.5 | 36 |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — missingGroup 1, weightSum 1, duplicatePoint 1.
