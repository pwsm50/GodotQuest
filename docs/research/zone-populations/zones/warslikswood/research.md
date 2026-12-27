# Warsliks Woods · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Separate the giant fort from the surrounding woods. Compare named goblin and giant alternatives by group and limit, then check paths around the elevation changes near the Cabilis approaches.

## Evidence comparison

140 of 457 TAKP points have a ProjectEQ position within five units. ProjectEQ has 380 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 161 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/warslikswoods.html) has a text date of 05/26/01. The roster comparison found 8 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Elerabeth, Ssolet Draas, Goblin Trainer, Iksar Lord.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| a rogue shaman | takp:g223453 | stationaryPlaceholder | 3 | 10 | an Iksar bandit ×45, an Iksar brigand ×45 |
| a goblin pit fighter | takp:g222640 | stationaryPlaceholder | 3 | 10 | a goblin witchdoctor ×30, a goblin battlemaster ×30, a goblin agressor ×30 |
| Iksar pariah | takp:g222638 | roamingPlaceholder | 4 | 50 | Iksar exile ×50 |
| Iksar pariah | takp:g448226 | stationaryPlaceholder | 1 | 25 | an Iksar manslayer ×75 |
| Iksar pariah | takp:g79418 | stationaryPlaceholder | 3 | 40 | Iksar Bandit Lord ×20, Iksar exile ×40 |
| Warlord Vyzer | takp:g79078 | fixed | 1 | 100 | — |
| Crusader Myxl | takp:g79081 | fixed | 1 | 100 | — |
| Crusader Eaxl | takp:g79082 | fixed | 1 | 100 | — |
| Captain Gideen | takp:g79083 | fixed | 1 | 100 | — |
| Trooper Agash | takp:g79084 | fixed | 1 | 100 | — |
| Trooper Lunmiz | takp:g79085 | fixed | 1 | 100 | — |
| Trooper Olon | takp:g79086 | fixed | 1 | 100 | — |
| Trooper Gepwyz | takp:g79087 | fixed | 1 | 100 | — |
| Trooper Syldon | takp:g79088 | fixed | 1 | 100 | — |
| Trooper Melzok | takp:g79089 | fixed | 1 | 100 | — |
| Trooper Roklon | takp:g79090 | fixed | 1 | 100 | — |
| Trooper Walrun | takp:g79091 | fixed | 1 | 100 | — |
| Trooper Kroniz | takp:g79092 | fixed | 1 | 100 | — |
| Ssolet Dnaas | takp:g79098 | fixed | 1 | 100 | — |
| a forest giant | takp:g79113 | stationaryPlaceholder | 1 | 30 | a forest giant greenwood ×70 |
| Iksar Bandit Lord | takp:g79418 | stationaryPlaceholder | 3 | 20 | Iksar pariah ×40, Iksar exile ×40 |
| Pit Fighter Dob | takp:g222639 | stationaryPlaceholder | 1 | 17 | a goblin witchdoctor ×16, a goblin battlemaster ×16, a goblin agressor ×17, a goblin bloodtracer ×17, a goblin soothsayer ×17 |
| Iksar exile | takp:g222638 | roamingPlaceholder | 4 | 50 | Iksar pariah ×50 |
| Iksar exile | takp:g79418 | stationaryPlaceholder | 3 | 40 | Iksar pariah ×40, Iksar Bandit Lord ×20 |
| Grachnist the Destroyer | takp:g79458 | roamingPlaceholder | 37 | 5 | a goblin witchdoctor ×15, a goblin battlemaster ×30, a goblin agressor ×25, a goblin bloodtracer ×15, a goblin soothsayer ×10 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- 79129 · [warslikswood/79127.pl L69](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L69) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L70](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L70) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L71](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L71) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L72](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L72) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L73](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L73) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L79](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L79) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L80](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L80) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L81](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L81) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L82](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L82) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L83](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L83) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L89](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L89) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L90](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L90) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L91](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L91) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L92](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L92) · spawn2 · grid 0
- 79129 · [warslikswood/79127.pl L93](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L93) · spawn2 · grid 0
- 79128 · [warslikswood/79127.pl L99](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L99) · spawn2 · grid 0
- 79128 · [warslikswood/79127.pl L100](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L100) · spawn2 · grid 0
- 79128 · [warslikswood/79127.pl L101](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L101) · spawn2 · grid 0
- 79126 · [warslikswood/79127.pl L108](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/79127.pl#L108) · spawn2 · grid 0
- 79127 · [warslikswood/Lurking_Hopeful.pl L39](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/warslikswood/Lurking_Hopeful.pl#L39) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 16 | patrol | 1 | 83 | 1237, -2805, 9.5 | 170 |
| 17 | patrol | 1 | 45 | 1787, -3712, -39.1 | 259 |
| 5 | patrol | 1 | 46 | -63, 2871, -18.8 | 323 |
| 7 | random | 1 | 7 | 132, 3216, -18.8 | 142 |
| 8 | random | 1 | 7 | 129, 3212, -18.3 | 153 |
| 6 | patrol | 1 | 29 | 135, 3088, -18.9 | 328 |
| 15 | patrol | 1 | 31 | 1466, -2444, 95.2 | 137 |
| 18 | circular | 1 | 13 | 1146, -3673, 53.2 | 150 |
| 3 | patrol | 1 | 12 | 3974, 2992, -188 | 306 |
| 1 | circular | 1 | 38 | -1016, -2348, 266 | 266 |
| 2 | circular | 1 | 27 | -742, -1642, 266 | 333 |
| 10 | patrol | 1 | 27 | 1622, -1131, 57.9 | 827 |
| 9 | patrol | 1 | 33 | 1635, -945, 52.3 | 747 |
| 11 | patrol | 1 | 26 | 958, -908, -20.1 | 439 |
| 14 | patrol | 1 | 15 | 1121, -1077, -14.7 | 205 |
| 12 | patrol | 1 | 16 | 1267, -752, -18.5 | 205 |
| 13 | random | 1 | 7 | 784, -675, -19.2 | 81 |
| 4 | patrol | 1 | 8 | 4058, 2681, -181 | 323 |

Check 26 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — weightSum 17, floorMismatch 75.
