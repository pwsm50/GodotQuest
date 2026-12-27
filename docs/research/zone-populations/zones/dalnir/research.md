# The Crypt of Dalnir · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Review the Kly encounters by dungeon level and distinguish the coerced occupants from their shared alternatives. Keep drop-offs separate from patrolling return legs.

## Evidence comparison

102 of 151 TAKP points have a ProjectEQ position within five units. ProjectEQ has 152 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 1 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/dalnir.html) has a text date of 04/24/02. The roster comparison found 11 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Overseer of Kly.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| lumpy goo | takp:g222732 | stationaryPlaceholder | 1 | 20 | gyrating goo ×80 |
| lumpy goo | takp:g222733 | stationaryPlaceholder | 1 | 20 | smoldering goo ×80 |
| a coerced channeler | takp:g104001 | stationaryPlaceholder | 1 | 50 | a kly follower ×5, gyrating goo ×5, smoldering goo ×5, a kly believer ×5, a coerced gnome ×5, a coerced dwarf ×5, a coerced iksar ×5, a coerced goblin ×5, a coerced Erudite ×5, a coerced Teir`Dal ×5 |
| a kly imprecator | takp:g222746 | stationaryPlaceholder | 1 | 14 | a kly follower ×14, a kly invoker ×14, a kly believer ×14, a kly acolyte ×14, a kly cohort ×15, a kly evoker ×15 |
| a kly imprecator | takp:g222747 | stationaryPlaceholder | 1 | 5 | a kly follower ×16, a kly invoker ×16, a kly believer ×16, a kly acolyte ×16, a kly cohort ×15, a kly evoker ×16 |
| a kly imprecator | takp:g222735 | stationaryPlaceholder | 1 | 14 | a kly follower ×14, a kly invoker ×14, a kly believer ×14, a kly acolyte ×14, a kly cohort ×15, a kly evoker ×15 |
| a coerced crusader | takp:g222736 | roamingPlaceholder | 1 | 3 | a kly follower ×3, gyrating goo ×3, a kly invoker ×3, a coerced Teir`Dal ×4, a ravenous nibbler ×4, smoldering goo ×4, a coerced Iiksar ×4, a kly believer ×4, a coerced gnome ×4, a coerced dwarf ×4, a coerced Teir`Dal ×4, a kly acolyte ×4, a coerced iksar ×4, a kly cohort ×4, a coerced goblin ×4, a coerced Erudite ×4, a kly evoker ×4, a coerced gnome ×4, a coerced gnome ×4, a coerced dwarf ×4, a coerced dwarf ×4, a coerced Teir`Dal ×4, a coerced Iksar ×4, a coerced goblin ×4, a coerced Erudite ×4 |
| a coerced crusader | takp:g222742 | roamingPlaceholder | 1 | 5 | a kly follower ×32, a kly invoker ×32, a ravenous nibbler ×31 |
| an undead blacksmith | takp:g222739 | stationaryPlaceholder | 1 | 26.32 | a kly follower ×70, a coerced penkeeper ×5 |
| a coerced penkeeper | takp:g222739 | stationaryPlaceholder | 1 | 5 | a kly follower ×70, an undead blacksmith ×25 |
| a coerced penkeeper | takp:g222741 | stationaryPlaceholder | 1 | 25 | a kly follower ×45, a spectral crusader ×20, a coerced revenant ×10 |
| a spectral crusader | takp:g222741 | stationaryPlaceholder | 1 | 26.67 | a kly follower ×45, a coerced penkeeper ×25, a coerced revenant ×10 |
| a coerced revenant | takp:g222741 | stationaryPlaceholder | 1 | 13.33 | a kly follower ×45, a coerced penkeeper ×25, a spectral crusader ×20 |
| The Kly | takp:g104086 | stationaryPlaceholder | 1 | 5 | the Kly Overseer ×95 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Haggle Baron Dalnir · [dalnir/a_tormented_tradesman.lua L13](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_tormented_tradesman.lua#L13) · spawn2 · grid 0
- Haggle Baron Dalnir · [dalnir/a_tormented_tradesman.lua L19](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/dalnir/a_tormented_tradesman.lua#L19) · spawn2 · grid 0
- Haggle Baron Dalnir · [dalnir/a_tormented_tradesman.pl L13](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/dalnir/a_tormented_tradesman.pl#L13) · spawn2 · grid 0
- Haggle Baron Dalnir · [dalnir/a_tormented_tradesman.pl L23](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/dalnir/a_tormented_tradesman.pl#L23) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 6 | patrol | 1 | 21 | -540, 253, 3.1 | 135 |
| 2 | patrol | 1 | 70 | -224, 63, 3.1 | 152 |
| 1 | patrol | 1 | 91 | -153, 9, 3.1 | 133 |
| 3 | patrol | 1 | 70 | -242, 79, 3.1 | 88 |
| 7 | patrol | 1 | 16 | -325, 105, 4.3 | 113 |
| 16 | random | 1 | 5 | -727, 61, -78.5 | 66 |
| 26 | patrol | 1 | 14 | -803, 32, -192.7 | 55 |
| 28 | patrol | 1 | 16 | -742, -7, -189.3 | 106 |
| 27 | patrol | 1 | 13 | -779, 49, -192.7 | 59 |
| 15 | patrol | 1 | 6 | -770, 76, -79.5 | 133 |
| 9 | patrol | 1 | 8 | -638, 110, 17.1 | 59 |
| 8 | random | 1 | 6 | -398, 126, 3.1 | 87 |
| 12 | patrol | 1 | 11 | -718, 61, 3.1 | 70 |
| 14 | patrol | 1 | 8 | -734, 27, 3.1 | 64 |
| 10 | random | 1 | 5 | -628, 98, 6.2 | 16 |
| 13 | patrol | 1 | 11 | -719, 95, 6.2 | 62 |
| 11 | random | 1 | 6 | -673, 97, 3.1 | 15 |
| 17 | patrol | 1 | 12 | -884, 91, -80.5 | 40 |
| 19 | patrol | 1 | 18 | -911, 0, -78.3 | 31 |
| 5 | patrol | 1 | 9 | -295, -118, 4.3 | 70 |
| 21 | patrol | 1 | 30 | -900, 175, -80.8 | 53 |
| 29 | patrol | 1 | 9 | -606, 37, -192.7 | 45 |
| 24 | random | 1 | 13 | -694, -88, -192.7 | 21 |
| 25 | patrol | 1 | 19 | -735, -115, -190.2 | 112 |
| 20 | patrol | 1 | 13 | -998, 151, -79.5 | 69 |
| 23 | patrol | 1 | 23 | -706, 191, -80.3 | 122 |
| 22 | patrol | 1 | 40 | -928, 172, -80.2 | 125 |
| 18 | patrol | 1 | 12 | -867, 57, -78.3 | 17 |
| 30 | patrol | 1 | 6 | -416, -17, -192.7 | 50 |
| 31 | patrol | 1 | 14 | -377, -3, -178.8 | 48 |
| 32 | patrol | 1 | 11 | -356, 152, -178.8 | 75 |
| 33 | patrol | 1 | 14 | -358, 236, -181.8 | 35 |
| 39 | circular | 1 | 13 | -4, -190, -178.8 | 70 |
| 38 | patrol | 1 | 20 | -134, -81, -178.8 | 86 |
| 37 | patrol | 1 | 16 | -93, -74, -178.8 | 46 |
| 35 | random | 1 | 3 | -27, 77, -178.4 | 49 |
| 36 | random | 1 | 8 | -76, 94, -176.3 | 213 |
| 34 | random | 1 | 3 | -123, 105, -178.3 | 51 |
| 4 | patrol | 1 | 10 | -370, -61, 3.1 | 56 |
| 40 | patrol | 1 | 8 | -261, 384, -176 | 50 |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — weightSum 1, floorMismatch 2.
