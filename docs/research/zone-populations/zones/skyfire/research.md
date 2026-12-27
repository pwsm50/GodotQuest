# Skyfire Mountains · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Separate triggered epic encounters from wandering wurms and dragons. Review any large grid jumps as a random path or relocation candidate before attempting straight-line travel. Zordak Ragefire

## Evidence comparison

6 of 252 TAKP points have a ProjectEQ position within five units. ProjectEQ has 238 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 246 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/skyfiremtns.html) has a text date of 03/13/01. The roster comparison found 13 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Talendar, Zordakilicus Ragefire.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Guardian of Felia | takp:g91099 | roamingPlaceholder | 4 | 12 | a shadow drake ×12, a wandering wurm ×12, a wurm spirit ×12, Faerie of Dismay ×12, Felia Goldenwing ×3, a lava walker ×12, a soul devourer ×12, Black Scar ×13 |
| a shadow drake | takp:g91099 | roamingPlaceholder | 4 | 12 | Guardian of Felia ×12, a wandering wurm ×12, a wurm spirit ×12, Faerie of Dismay ×12, Felia Goldenwing ×3, a lava walker ×12, a soul devourer ×12, Black Scar ×13 |
| a wandering wurm | takp:g91099 | roamingPlaceholder | 4 | 12 | Guardian of Felia ×12, a shadow drake ×12, a wurm spirit ×12, Faerie of Dismay ×12, Felia Goldenwing ×3, a lava walker ×12, a soul devourer ×12, Black Scar ×13 |
| Jennus Lyklobar | takp:g223388 | fixed | 1 | 100 | — |
| Eldrig the Old | takp:g223444 | linkedPool | 2 | 12 | a wurm ×12, a mature chromadrac ×12, a skyash drake ×12, a mature wurm ×13, a chromadrac ×13, a skycinder drake ×13, a bottomless devourer ×13 |
| a wurm spirit | takp:g91099 | roamingPlaceholder | 4 | 12 | Guardian of Felia ×12, a shadow drake ×12, a wandering wurm ×12, Faerie of Dismay ×12, Felia Goldenwing ×3, a lava walker ×12, a soul devourer ×12, Black Scar ×13 |
| Faerie of Dismay | takp:g91099 | roamingPlaceholder | 4 | 12 | Guardian of Felia ×12, a shadow drake ×12, a wandering wurm ×12, a wurm spirit ×12, Felia Goldenwing ×3, a lava walker ×12, a soul devourer ×12, Black Scar ×13 |
| Felia Goldenwing | takp:g91099 | roamingPlaceholder | 4 | 3 | Guardian of Felia ×12, a shadow drake ×12, a wandering wurm ×12, a wurm spirit ×12, Faerie of Dismay ×12, a lava walker ×12, a soul devourer ×12, Black Scar ×13 |
| Talendor | takp:g214308 | fixed | 1 | 100 | — |
| a lava walker | takp:g91099 | roamingPlaceholder | 4 | 12 | Guardian of Felia ×12, a shadow drake ×12, a wandering wurm ×12, a wurm spirit ×12, Faerie of Dismay ×12, Felia Goldenwing ×3, a soul devourer ×12, Black Scar ×13 |
| a soul devourer | takp:g91099 | roamingPlaceholder | 4 | 12 | Guardian of Felia ×12, a shadow drake ×12, a wandering wurm ×12, a wurm spirit ×12, Faerie of Dismay ×12, Felia Goldenwing ×3, a lava walker ×12, Black Scar ×13 |
| Black Scar | takp:g91099 | roamingPlaceholder | 4 | 13 | Guardian of Felia ×12, a shadow drake ×12, a wandering wurm ×12, a wurm spirit ×12, Faerie of Dismay ×12, Felia Goldenwing ×3, a lava walker ×12, a soul devourer ×12 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Zordak Ragefire · [skyfire/Warder_Cecilia.lua L13](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyfire/Warder_Cecilia.lua#L13) · unique_spawn · grid 0
- Zordakalicus Ragefire · [skyfire/Zordak_Ragefire.lua L3](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyfire/Zordak_Ragefire.lua#L3) · spawn2 · grid 0
- 91097 · [skyfire/#Dragon_Trigger.pl L14](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/skyfire/%23Dragon_Trigger.pl#L14) · spawn2 · grid 0
- 91193 · [skyfire/Dry_Sapara.pl L8](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/skyfire/Dry_Sapara.pl#L8) · spawn2 · grid 0
- 91096 · [skyfire/Warder_Cecilia.pl L18](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/skyfire/Warder_Cecilia.pl#L18) · unique_spawn · grid 0
- 91090 · [skyfire/Zordak_Ragefire.pl L8](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/skyfire/Zordak_Ragefire.pl#L8) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 6 | random | 42 | 66 | -3461.21, -567.95, -157.68 | 996 |
| 5 | random | 59 | 130 | 2970.94, -783.05, -123.87 | 1803 |
| 3 | random | 67 | 110 | 116.13, 1260.54, -163 | 2337 |
| 7 | random | 25 | 79 | 4047.43, 1471.01, -178.29 | 670 |
| 4 | random | 42 | 98 | -3441.72, 3159.96, -163 | 1033 |
| 1 | random | 7 | 279 | 3020.61, 2302.62, -81.35 | 1214 |
| 8 | random | 5 | 83 | 643.16, -2586.33, -146.18 | 309 |
| 2 | patrol | 1 | 40 | 1825, 3288, -124.8 | 1709 |

Check 0 groups with roaming boxes independently of grid movement. No transform is verified. Do not place these actors automatically.

Review flags by count — none.
