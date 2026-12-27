# Ruins of Sebilis · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Keep the Trakanon encounter and triggered epic actors distinct. Check the lower waterways, crypt and upper rooms by elevation. A similar name in a script does not independently establish another spawn. An Undead Bard starts unarmed for the trigger. Handing over the Mystical Lute Body (20536) sets the event flag. Only a flagged death calls type 89039 at server (-693, -2103, -140.62) and adds the killer to hate.

## Evidence comparison

197 of 260 TAKP points have a ProjectEQ position within five units. ProjectEQ has 248 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 3 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/sebilis.html) has a text date of 12/23/01. The roster comparison found 23 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Arch Heirophant Galek, Heirophant Prime Grekal.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Tolapumj | takp:g89000 | fixed | 1 | 100 | — |
| froglok dar wizard | takp:g89178 | stationaryPlaceholder | 1 | 27 | frenzied pox scarab ×10, a pox scarab ×36, froglok dar shaman ×27 |
| froglok armsman | takp:g89006 | stationaryPlaceholder | 1 | 20 | froglok krup shaman ×15, froglok krup knight ×25, froglok krup wizard ×20, froglok bok shaman ×10, froglok bok wizard ×10 |
| froglok bartender | takp:g223039 | stationaryPlaceholder | 1 | 20 | froglok krup shaman ×40, froglok krup wizard ×40 |
| froglok reet shaman | takp:g223053 | stationaryPlaceholder | 1 | 50 | froglok reet knight ×50 |
| crypt caretaker | takp:g223063 | roamingPlaceholder | 1 | 33 | dar ghoul knight ×33, krup ghoul knight ×34 |
| skeletal warlord | takp:g89140 | stationaryPlaceholder | 4 | 10 | spectral commander ×5, spectral revenant ×5, skeletal crusader ×37, skeletal champion ×38, spectral duke ×5 |
| spectral commander | takp:g89140 | stationaryPlaceholder | 4 | 5 | skeletal warlord ×10, spectral revenant ×5, skeletal crusader ×37, skeletal champion ×38, spectral duke ×5 |
| Brogg | takp:g223092 | stationaryPlaceholder | 1 | 20 | a sebilite golem ×80 |
| Arch Duke Iatol | takp:g223094 | stationaryPlaceholder | 1 | 10 | skeletal duke ×90 |
| blood of chottal | takp:g89083 | stationaryPlaceholder | 1 | 20 | skeletal duke ×80 |
| myconid spore king | takp:g223106 | stationaryPlaceholder | 1 | 20 | myconid reaver ×80 |
| gangrenous scarab | takp:g89165 | stationaryPlaceholder | 1 | 20 | leprous scarab ×80 |
| a necrosis scarab | takp:g223528 | stationaryPlaceholder | 1 | 5 | a sepsis scarab ×95 |
| a necrosis scarab | takp:g89111 | stationaryPlaceholder | 1 | 5 | a sepsis scarab ×95 |
| a necrosis scarab | takp:g223529 | stationaryPlaceholder | 1 | 5 | a sepsis scarab ×95 |
| Froggy | takp:g223071 | stationaryPlaceholder | 1 | 20 | froglok krup shaman ×15, froglok krup knight ×20, froglok krup wizard ×15, froglok bok shaman ×15, froglok bok wizard ×15 |
| sebilite guardian | takp:g89162 | stationaryPlaceholder | 1 | 20 | sebilite golem ×80 |
| frenzied pox scarab | takp:g89178 | stationaryPlaceholder | 1 | 10 | froglok dar wizard ×27, a pox scarab ×36, froglok dar shaman ×27 |
| froglok chef | takp:g223041 | stationaryPlaceholder | 1 | 22.22 | froglok krup shaman ×10, froglok krup knight ×15, froglok krup wizard ×15, froglok bok shaman ×15, froglok bok wizard ×15, froglok krup enchanter ×10 |
| froglok commander | takp:g223107 | roamingPlaceholder | 1 | 20 | froglok ilis knight ×80 |
| Harbinger Freglor | takp:g89088 | stationaryPlaceholder | 1 | 10 | skeletal harbinger ×90 |
| Hierophant Prime Grekal | takp:g89089 | stationaryPlaceholder | 1 | 10 | skeletal hierophant ×90 |
| Baron Yosig | takp:g89097 | stationaryPlaceholder | 1 | 10 | skeletal baron ×90 |
| Gruplinort | takp:g89025 | stationaryPlaceholder | 1 | 20 | froglok ilis wizard ×60, froglok ilis acolyte ×20 |
| froglok repairer | takp:g223033 | stationaryPlaceholder | 1 | 25 | froglok krup shaman ×20, froglok krup knight ×20, froglok krup wizard ×20, froglok krup enchanter ×20 |
| froglok ostiary | takp:g223027 | roamingPlaceholder | 1 | 20 | froglok dar knight ×80 |
| Imperial Crypt Guardian | takp:g89086 | fixed | 2 | 100 | — |
| a sepsis scarab | takp:g223528 | stationaryPlaceholder | 1 | 95 | a necrosis scarab ×5 |
| a sepsis scarab | takp:g89111 | stationaryPlaceholder | 1 | 95 | a necrosis scarab ×5 |
| a sepsis scarab | takp:g223529 | stationaryPlaceholder | 1 | 95 | a necrosis scarab ×5 |
| a sepsis scarab | takp:g223087 | stationaryPlaceholder | 1 | 50 | a leprous scarab ×50 |
| spectral revenant | takp:g89140 | stationaryPlaceholder | 4 | 5 | skeletal warlord ×10, spectral commander ×5, skeletal crusader ×37, skeletal champion ×38, spectral duke ×5 |
| skeletal crusader | takp:g89140 | stationaryPlaceholder | 4 | 37 | skeletal warlord ×10, spectral commander ×5, spectral revenant ×5, skeletal champion ×38, spectral duke ×5 |
| Emperor Chottal | takp:g89144 | stationaryPlaceholder | 1 | 20 | spectral harbinger ×80 |
| Trakanon | takp:g214316 | fixed | 1 | 100 | — |
| froglok pickler | takp:g89171 | stationaryPlaceholder | 1 | 20 | froglok dar knight ×80 |
| froglok dar shaman | takp:g89178 | stationaryPlaceholder | 1 | 27 | froglok dar wizard ×27, frenzied pox scarab ×10, a pox scarab ×36 |
| froglok armorer | takp:g89180 | stationaryPlaceholder | 1 | 22.22 | froglok krup shaman ×15, froglok krup knight ×25, froglok krup wizard ×20, froglok bok shaman ×5, froglok bok wizard ×5, froglok krup enchanter ×10 |
| spectral duke | takp:g89140 | stationaryPlaceholder | 4 | 5 | skeletal warlord ×10, spectral commander ×5, spectral revenant ×5, skeletal crusader ×37, skeletal champion ×38 |
| a Sebilite golem | takp:g223108 | roamingPlaceholder | 3 | 5 | a leprous scarab ×5, froglok jin shaman ×30, froglok bok knight ×25, froglok dar knight ×30, a pox scarab ×5 |
| a Sebilite golem | takp:g225682 | roamingPlaceholder | 1 | 33 | a leprous scarab ×34, a pox scarab ×33 |
| froglok ilis acolyte | takp:g89025 | stationaryPlaceholder | 1 | 20 | froglok ilis wizard ×60, Gruplinort ×20 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Trakanon · [sebilis/An_Undead_Bard.lua L39](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/An_Undead_Bard.lua#L39) · spawn2 · grid 0
- a fallen iksar master · [sebilis/a_fallen_monk.lua L12](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/a_fallen_monk.lua#L12) · spawn2 · grid 0
- 89182 · [sebilis/#froglok_krup_knight.pl L4](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/sebilis/%23froglok_krup_knight.pl#L4) · spawn2 · grid 0
- 89181 · [sebilis/An_Undead_Bard.pl L47](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/sebilis/An_Undead_Bard.pl#L47) · spawn2 · grid 0
- a fallen iksar master · [sebilis/a_fallen_monk.pl L17](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/sebilis/a_fallen_monk.pl#L17) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 12 | randomPath | 1 | 23 | 139, -252, -32 | 90 |
| 17 | randomPath | 1 | 22 | 662, -514, -71 | 42 |
| 1 | patrol | 1 | 21 | -367, -546, -71.6 | 185 |
| 3 | patrol | 1 | 22 | -285, -467, -50.2 | 189 |
| 2 | patrol | 1 | 24 | -208, -422, -39.2 | 190 |
| 13 | patrol | 1 | 7 | 210, -1002, -94.2 | 110 |
| 16 | random | 1 | 7 | 135, -1324, -122.1 | 195 |
| 15 | patrol | 1 | 12 | 113, -1192, -104.2 | 115 |
| 14 | patrol | 1 | 31 | 74, -1185, -98 | 227 |
| 48 | random | 1 | 5 | -527, -2079, -140.8 | 84 |
| 47 | random | 1 | 4 | -552, -2079, -139.5 | 84 |
| 45 | patrol | 1 | 24 | -418, -1575, -177 | 104 |
| 44 | patrol | 1 | 22 | -308, -1581, -176.2 | 80 |
| 46 | patrol | 1 | 20 | -422, -1793, -175.4 | 120 |
| 42 | patrol | 1 | 20 | -390, -1476, -175.9 | 68 |
| 43 | patrol | 1 | 14 | -361, -1518, -175.5 | 62 |
| 41 | random | 1 | 6 | -161, -1600, -175.5 | 24 |
| 40 | patrol | 1 | 7 | -25, -1555, -175.5 | 230 |
| 39 | random | 1 | 6 | 63, -1465, -184.8 | 46 |
| 38 | random | 1 | 5 | 133, -1355, -175.5 | 76 |
| 33 | patrol | 1 | 31 | 138, -1233, -170.6 | 100 |
| 30 | patrol | 1 | 11 | -19, -1182, -174.9 | 123 |
| 28 | patrol | 1 | 22 | 61, -769, -174.9 | 97 |
| 32 | patrol | 1 | 29 | 11, -909, -176.8 | 104 |
| 36 | patrol | 1 | 32 | -15, -965, -174.9 | 102 |
| 37 | patrol | 1 | 23 | 169, -1022, -174.9 | 93 |
| 35 | random | 1 | 4 | 11, -1062, -174.9 | 46 |
| 29 | patrol | 1 | 11 | -110, -1239, -174.9 | 50 |
| 31 | patrol | 1 | 35 | 215, -1322, -174.8 | 115 |
| 34 | random | 1 | 3 | 152, -1140, -174.9 | 23 |
| 27 | patrol | 1 | 11 | 80, -699, -176.1 | 74 |
| 26 | patrol | 1 | 9 | 165, -625, -176.8 | 48 |
| 25 | random | 3 | 12 | 100, -457, -176.8 | 41 |
| 22 | patrol | 1 | 15 | 316, -259, -176.1 | 69 |
| 24 | patrol | 1 | 5 | -7, -437, -176.1 | 52 |
| 23 | patrol | 1 | 11 | -62, -289, -176.1 | 53 |
| 11 | patrol | 1 | 8 | -438, -1176, -104.2 | 90 |
| 50 | patrol | 1 | 21 | -673, -1076, -125.7 | 37 |
| 10 | patrol | 1 | 16 | -665, -1104, -104.3 | 58 |
| 9 | patrol | 1 | 11 | -457, -1104, -104.2 | 37 |
| 8 | random | 1 | 6 | -386, -1157, -104.8 | 57 |
| 5 | patrol | 1 | 12 | -419, -728, -68.2 | 47 |
| 7 | patrol | 1 | 16 | -420, -924, -104.2 | 59 |
| 6 | patrol | 1 | 25 | -420, -820, -92.2 | 74 |
| 4 | random | 1 | 7 | -391, -594, -86.2 | 46 |
| 21 | patrol | 1 | 14 | 785, -924, -68.2 | 49 |
| 20 | randomPath | 1 | 37 | 707, -767, -70 | 42 |
| 19 | patrol | 1 | 30 | 799, -636, -68.2 | 126 |
| 18 | randomPath | 1 | 13 | 708, -767, -70 | 41 |
| 49 | circular | 1 | 2 | -667, -2106, -141.7 | 129 |
| 51 | randomPath | 2 | 19 | 324, -1434, -112.3 | 94 |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — weightSum 23, floorMismatch 4.
