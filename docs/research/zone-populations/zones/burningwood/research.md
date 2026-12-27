# The Burning Wood · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Gullerback has two weighted entries. Together they carry 35 of 100 in g223225, sharing the roll with Azdalin and two gorilla types. Keep Phurzikon and Nezekezena on the separate g223230 cycle. Review Ixiblat Fer through the script calls below.

## Evidence comparison

54 of 255 TAKP points have a ProjectEQ position within five units. ProjectEQ has 247 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 18 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/burningwood.html) has a text date of 04/26/02. The roster comparison found 13 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Azdalan, Gorgul Packlok, Gyltin, Ixiblat Fer, Xyfl.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Korasal Klyseer | takp:g223210 | roamingPlaceholder | 8 | 10 | a Sarnak extremist ×15, a Sarnak avenger ×15, a Sarnak champion ×15, a Sarnak knight ×15, a Sarnak enthusiast ×15, a Sarnak zealot ×15 |
| Korasal Klyseer | takp:g223194 | stationaryPlaceholder | 25 | 2 | a Sarnak extremist ×16, a Sarnak avenger ×13, a Sarnak champion ×21, a Sarnak knight ×19, a Sarnak enthusiast ×16, a Sarnak zealot ×13 |
| Korasal Klyseer | takp:g223207 | stationaryPlaceholder | 1 | 15 | a Sarnak extremist ×85 |
| Naxot Deepwater | takp:g87002 | fixed | 1 | 100 | — |
| Entalon | takp:g87070 | roamingPlaceholder | 1 | 65 | Gylton ×35 |
| Gullerback | takp:g223225 | linkedPool | 4 | 35 | Azdalin ×25, a moldering gorilla ×20, a tatterback gorilla ×20 |
| Azdalin | takp:g223225 | linkedPool | 4 | 25 | Gullerback ×25, Gullerback ×10, a moldering gorilla ×20, a tatterback gorilla ×20 |
| Nezekezena | takp:g223230 | roamingPlaceholder | 1 | 5 | a tatterback ape ×5, Phurzikon ×10, a forest giant ancient ×5, a forest giant verdant ×10, a moldering gorilla ×10, wurm ×10, a Sarnak avenger ×5, a Sarnak champion ×10, an ember hornet ×5, greater war boned skeleton ×10, a scoriae hornet ×5, a Sarnak zealot ×10 |
| Gorgul Paclock | takp:g223170 | stationaryPlaceholder | 6 | 10 | a forest giant ancient ×30, a forest giant verdant ×30, a forest giant arbor ×30 |
| Carpenter Grundo | takp:g223205 | stationaryPlaceholder | 1 | 3 | a forest giant ancient ×60, a forest giant verdant ×37 |
| Phurzikon | takp:g223230 | roamingPlaceholder | 1 | 10 | Nezekezena ×5, a tatterback ape ×5, a forest giant ancient ×5, a forest giant verdant ×10, a moldering gorilla ×10, wurm ×10, a Sarnak avenger ×5, a Sarnak champion ×10, an ember hornet ×5, greater war boned skeleton ×10, a scoriae hornet ×5, a Sarnak zealot ×10 |
| Slixin Klex | takp:g87047 | fixed | 1 | 100 | — |
| Gylton | takp:g87070 | roamingPlaceholder | 1 | 35 | Entalon ×65 |
| Telin Darkforest | takp:g87082 | fixed | 1 | 100 | — |
| Atheling Plague | takp:g87101 | fixed | 1 | 100 | — |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Clerk Doval · [burningwood/Atheling_Plague.lua L19](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Atheling_Plague.lua#L19) · unique_spawn · grid 0
- Ixiblat Fer · [burningwood/Naxot_Deepwater.lua L12](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Naxot_Deepwater.lua#L12) · unique_spawn · grid 0
- Faelin Bloodbriar · [burningwood/Telin_Darkforest.lua L37](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua#L37) · spawn2 · grid 0
- Clerk Doval · [burningwood/Atheling_Plague.lua L24](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/burningwood/Atheling_Plague.lua#L24) · unique_spawn · grid 0
- 87151 · [burningwood/Naxot_Deepwater.lua L14](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/burningwood/Naxot_Deepwater.lua#L14) · unique_spawn · grid 0
- 87155 · [burningwood/player.lua L5](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/burningwood/player.lua#L5) · unique_spawn · grid 0
- Faelin Bloodbriar · [burningwood/Telin_Darkforest.lua L51](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/burningwood/Telin_Darkforest.lua#L51) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 1 | random | 4 | 62 | 2561, -1324, -375.41 | 752 |
| 3 | patrol | 1 | 88 | -2546, -469, -371.84 | 1944 |
| 2 | patrol | 1 | 94 | -2468, 3428, -175.27 | 854 |

Check 30 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — weightSum 10, missingGrid 1, floorMismatch 65.
