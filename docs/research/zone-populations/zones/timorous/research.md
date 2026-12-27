# Timorous Deep · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Check distant islands as separate areas. Distinguish scripted epic appearances and travel actors from permanent spawns. Long legs over open water need a transport or swimming explanation. Omat's 18170 + 28017 exchange requests a unique Natasha Whitewater at server (-2198, -11601, 76). The 28019 exchange instead requests Jhassad Oceanson at (-1781, -11959, 14.3). Keep each unique across repeated hand-ins.

## Evidence comparison

94 of 243 TAKP points have a ProjectEQ position within five units. ProjectEQ has 301 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 148 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/timorousdeep) has no parsed text date. The roster comparison found 6 notable labels. All matched at least loosely by name.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Maidens Voyage | takp:g96365 | fixed | 1 | 100 | — |
| Bloated Belly | takp:g222786 | fixed | 1 | 100 | — |
| Barrel Barge | takp:g96003 | fixed | 1 | 100 | — |
| Muckskimmer | takp:g223211 | fixed | 1 | 100 | — |
| Captains Skiff | takp:g96364 | fixed | 1 | 100 | — |
| Shuttle I | takp:g68244 | fixed | 1 | 100 | — |
| Shuttle II | takp:g448052 | fixed | 1 | 100 | — |
| Shuttle III | takp:g448053 | fixed | 1 | 100 | — |
| Shuttle IV | takp:g448054 | fixed | 1 | 100 | — |
| Scout Sihmoj | takp:g222770 | fixed | 1 | 100 | — |
| a bandit leader | takp:g222771 | stationaryPlaceholder | 1 | 33 | a bandit ×33, a bandit ×34 |
| Raider Watchman | takp:g96006 | stationaryPlaceholder | 2 | 90 | Ugrak da Raider ×10 |
| Halara | takp:g96026 | stationaryPlaceholder | 3 | 15 | a hulking golra ×85 |
| Dinus | takp:g96021 | stationaryPlaceholder | 3 | 5 | a Vicious Raptor ×95 |
| Ugrak da Raider | takp:g96006 | stationaryPlaceholder | 2 | 10 | Raider Watchman ×90 |
| Ugrak da Raider | takp:g96363 | stationaryPlaceholder | 8 | 2 | Ogre Wise One ×49, an Ogre Raider ×49 |
| an Elven overseer | takp:g96215 | stationaryPlaceholder | 3 | 5 | an elven war scout ×95 |
| Dolgin Codslayer | takp:g96018 | fixed | 1 | 100 | — |
| Fire Gator | takp:g96060 | fixed | 19 | 100 | — |
| Island Shuttle | takp:g96075 | fixed | 1 | 100 | — |
| Faydedar | takp:g222777 | fixed | 1 | 100 | — |
| Ogre Wise One | takp:g96363 | stationaryPlaceholder | 8 | 49 | Ugrak da Raider ×2, an Ogre Raider ×49 |
| a Spiroc Lightbringer | takp:g223527 | stationaryPlaceholder | 2 | 5 | a Spiroc Warrior ×95 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Grandmaster Rinmark · [timorous/an_Iksar_master.lua L24](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L24) · unique_spawn · grid 0
- Faydedar · [timorous/Dolgin_Codslayer.lua L18](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Dolgin_Codslayer.lua#L18) · spawn2 · grid 0
- Draz Nurakks Image · [timorous/Draz_Nurakk.lua L23](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Draz_Nurakk.lua#L23) · spawn2 · grid 0
- Draz Nurakks Image · [timorous/Draz_Nurakk.lua L24](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Draz_Nurakk.lua#L24) · spawn2 · grid 0
- Draz Nurakks Image · [timorous/Draz_Nurakk.lua L25](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Draz_Nurakk.lua#L25) · spawn2 · grid 0
- Draz Nurakks Image · [timorous/Draz_Nurakk.lua L26](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Draz_Nurakk.lua#L26) · spawn2 · grid 0
- Draz Nurakks Image · [timorous/Draz_Nurakk.lua L27](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Draz_Nurakk.lua#L27) · spawn2 · grid 0
- Draz Nurakks Image · [timorous/Draz_Nurakk.lua L28](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Draz_Nurakk.lua#L28) · spawn2 · grid 0
- Master Rinmark · [timorous/Grandmaster_Rinmark.lua L9](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Grandmaster_Rinmark.lua#L9) · unique_spawn · grid 0
- Avatar of Water · [timorous/Jhassad_Oceanson.lua L8](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Jhassad_Oceanson.lua#L8) · unique_spawn · grid 21
- Rinmark · [timorous/Master_Rinmark.lua L9](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Master_Rinmark.lua#L9) · unique_spawn · grid 0
- Natasha Whitewater · [timorous/Omat_Vastsea.lua L22](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Omat_Vastsea.lua#L22) · unique_spawn · grid 0
- Natasha Whitewater · [timorous/Omat_Vastsea.lua L26](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Omat_Vastsea.lua#L26) · unique_spawn · grid 0
- Jhassad Oceanson · [timorous/Omat_Vastsea.lua L30](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Omat_Vastsea.lua#L30) · unique_spawn · grid 0
- Draz Nurakk · [timorous/Scout_Sihmoj.lua L12](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Scout_Sihmoj.lua#L12) · spawn2 · grid 0
- Scout Sihmoj · [timorous/Scout_Sihmoj.lua L13](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Scout_Sihmoj.lua#L13) · unique_spawn · grid 0
- a dancing skeleton · [timorous/The_Great_Oowomp.lua L22](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/The_Great_Oowomp.lua#L22) · unique_spawn · grid 0
- 96369 · [timorous/96368.lua L27](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/96368.lua#L27) · spawn2 · grid 0
- 96369 · [timorous/96368.lua L28](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/96368.lua#L28) · spawn2 · grid 0
- 96369 · [timorous/96368.lua L34](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/96368.lua#L34) · spawn2 · grid 0
- 96369 · [timorous/96368.lua L35](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/96368.lua#L35) · spawn2 · grid 0
- 96369 · [timorous/96368.lua L36](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/96368.lua#L36) · spawn2 · grid 0
- 96369 · [timorous/96368.lua L46](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/96368.lua#L46) · spawn2 · grid 0
- 96369 · [timorous/96368.lua L47](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/96368.lua#L47) · spawn2 · grid 0
- 96369 · [timorous/96368.lua L48](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/96368.lua#L48) · spawn2 · grid 0
- Grandmaster Rinmark · [timorous/an_Iksar_master.pl L35](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/an_Iksar_master.pl#L35) · spawn2 · grid 0
- Faydedar · [timorous/Dolgin_Codslayer.pl L18](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/Dolgin_Codslayer.pl#L18) · spawn2 · grid 0
- Master Rinmark · [timorous/Grandmaster_Rinmark.pl L14](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/Grandmaster_Rinmark.pl#L14) · spawn2 · grid 0
- Avatar of Water · [timorous/Jhassad_Oceanson.pl L9](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/Jhassad_Oceanson.pl#L9) · unique_spawn · grid 21
- Rinmark · [timorous/Master_Rinmark.pl L22](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/Master_Rinmark.pl#L22) · spawn2 · grid 0
- Jhassad Oceanson · [timorous/Omat_Vastsea.pl L6](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/Omat_Vastsea.pl#L6) · unique_spawn · grid 0
- Natasha Whitewater · [timorous/Omat_Vastsea.pl L42](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/Omat_Vastsea.pl#L42) · unique_spawn · grid 0
- Natasha Whitewater · [timorous/Omat_Vastsea.pl L48](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/Omat_Vastsea.pl#L48) · unique_spawn · grid 0
- Jhassad Oceanson · [timorous/Omat_Vastsea.pl L54](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/Omat_Vastsea.pl#L54) · unique_spawn · grid 0
- a Spiroc Lightbringer · [timorous/Omat_Vastsea.pl L64](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/Omat_Vastsea.pl#L64) · spawn2 · grid 0
- 893 · [timorous/player.lua L6](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/player.lua#L6) · spawn2 · grid 0
- Dynamic actor · [timorous/The_Great_Oowomp.pl L54](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/timorous/The_Great_Oowomp.pl#L54) · spawn2 · grid unknown

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 2 | oneWayDepop | 1 | 31 | -2098, -2260, -21 | 4718 |
| 5 | oneWayDepop | 2 | 50 | 5359, 7581, -2 | 206 |
| 1 | circular | 1 | 15 | 2831, -6359, 6.75 | 360 |
| 6 | circular | 1 | 8 | -4778, -5526, 11.9 | 870 |
| 7 | circular | 1 | 21 | -4236, -5194, 3.6 | 593 |
| 8 | circular | 1 | 9 | 2351, -9590, 4.6 | 492 |
| 9 | circular | 1 | 6 | 3428, -9532, 16.5 | 396 |
| 10 | circular | 1 | 6 | 3319, -9110, 3.1 | 476 |
| 11 | circular | 1 | 7 | 2709, 6418, 9.3 | 878 |
| 12 | circular | 1 | 3 | 1040, 6181, 22.3 | 901 |
| 13 | circular | 1 | 7 | 1637, 5543, 13.1 | 2877 |
| 14 | random | 1 | 6 | 4974, -13010, -134 | 1573 |
| 15 | oneWayDepop | 1 | 66 | 1159, -1479, -2 | 4511 |

Check 3 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — floorMismatch 15, duplicatePoint 1.
