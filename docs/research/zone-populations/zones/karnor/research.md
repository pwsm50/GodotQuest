# Karnor's Castle · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Separate the castle interior, moat and exterior. Do not merge a jail or tower inhabitant with a courtyard point based on horizontal distance alone.

## Evidence comparison

112 of 137 TAKP points have a ProjectEQ position within five units. ProjectEQ has 136 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 6 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/karnorscastle.html) has a text date of 11/23/01. The roster comparison found 23 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Skeletal Berzerker, Skeletal Jailor, Undead Jailor, Wulfwere Bodyguard.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| a Drolvarg warlord | takp:g102020 | stationaryPlaceholder | 3 | 15 | a drolvarg bodyguard ×85 |
| a Drolvarg warlord | takp:g223362 | stationaryPlaceholder | 1 | 15 | a drolvarg pawbuster ×5, a drolvarg bodyguard ×80 |
| Verix Kyloxs remains | takp:g102088 | stationaryPlaceholder | 1 | 10 | decayed kylong Iksar ×90 |
| a drolvarg pawbuster | takp:g223362 | stationaryPlaceholder | 1 | 5 | a Drolvarg warlord ×15, a drolvarg bodyguard ×80 |
| skeletal captain | takp:g102095 | stationaryPlaceholder | 4 | 10 | skeletal watcher ×22, skeletal watcher ×22, skeletal lookout ×23, skeletal lookout ×23 |
| Venril Sathir | takp:g223384 | fixed | 1 | 100 | — |
| Construct of Sathir | takp:g223372 | stationaryPlaceholder | 4 | 10 | a cursed hand ×60, a construct ×30 |
| Knight of Sathir | takp:g223376 | stationaryPlaceholder | 1 | 10 | skeletal protector ×23, skeletal protector ×23, spectral protector ×22, spectral protector ×22 |
| Knight of Sathir | takp:g223374 | stationaryPlaceholder | 6 | 15 | spectral knight ×26, spectral protector ×18, spectral knight ×23, spectral protector ×18 |
| skeletal protector | takp:g223376 | stationaryPlaceholder | 1 | 46 | Knight of Sathir ×10, spectral protector ×22, spectral protector ×22 |
| Hangnail | takp:g223377 | stationaryPlaceholder | 1 | 15 | a cursed hand ×60, a construct ×25 |
| a human skeleton | takp:g102026 | stationaryPlaceholder | 1 | 20 | a drolvarg sentry ×30, skeletal warlord ×10, skeletal guardian ×20, skeletal guardian ×20 |
| sentry of Sathir | takp:g223382 | stationaryPlaceholder | 5 | 15 | a drolvarg sentry ×55, skeletal guardian ×30 |
| caller of Sathir | takp:g223385 | roamingPlaceholder | 1 | 20 | spectral curate ×20, a drolvarg sentry ×10, spectral caller ×20, skeletal guardian ×10, a drolvarg sentry ×10, skeletal guardian ×10 |
| caller of Sathir | takp:g223383 | roamingPlaceholder | 1 | 15 | spectral curate ×45, spectral caller ×40 |
| Venril Sathirs remains | takp:g102099 | fixed | 1 | 100 | — |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Venril Sathir · [karnor/Spirit_of_Venril_Sathir.lua L17](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/karnor/Spirit_of_Venril_Sathir.lua#L17) · spawn2 · grid 0
- Spirit of Venril Sathir · [karnor/Venril_Sathirs_remains.lua L18](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/karnor/Venril_Sathirs_remains.lua#L18) · spawn2 · grid 0
- 102126 · [karnor/Spirit_of_Venril_Sathir.pl L27](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/karnor/Spirit_of_Venril_Sathir.pl#L27) · spawn2 · grid 0
- decayed soldier · [karnor/Venril_Sathirs_remains.pl L23](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/karnor/Venril_Sathirs_remains.pl#L23) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 1 | patrol | 1 | 94 | 15, -82, 35.2 | 246 |
| 5 | patrol | 1 | 27 | 50, 128, 31.1 | 185 |
| 3 | patrol | 1 | 31 | 49, 81, 34.2 | 159 |
| 4 | patrol | 1 | 19 | 46, 125, 34.2 | 183 |
| 2 | patrol | 1 | 37 | -105, 41, 36.2 | 191 |
| 14 | patrol | 1 | 49 | -399, 55, 45.7 | 217 |
| 6 | patrol | 1 | 43 | -310, 111, 5.6 | 164 |
| 7 | patrol | 1 | 73 | -300, 162, 3.7 | 174 |
| 8 | patrol | 1 | 61 | -314, 164, 3.7 | 141 |
| 13 | patrol | 1 | 52 | -344, 175, 45.7 | 210 |
| 22 | patrol | 1 | 9 | -456, 13, -36.2 | 70 |
| 16 | patrol | 1 | 28 | -184, -185, -16.5 | 254 |
| 11 | patrol | 1 | 50 | -408, 189, 47.5 | 208 |
| 23 | circular | 1 | 15 | -507, -24, -32.3 | 187 |
| 12 | patrol | 1 | 40 | -531, 190, 38.7 | 178 |
| 15 | patrol | 1 | 55 | -428, -142, -23.2 | 267 |
| 17 | patrol | 1 | 26 | -424, -72, -50.2 | 178 |
| 20 | patrol | 1 | 10 | -135, 220, -24.2 | 111 |
| 21 | patrol | 1 | 42 | 108, -175, -24.2 | 271 |
| 9 | patrol | 1 | 14 | -558, -76, 19.6 | 35 |
| 19 | patrol | 1 | 25 | -149, 83, -24.2 | 220 |
| 18 | patrol | 1 | 21 | -128, -195, -22.3 | 290 |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — weightSum 22, duplicatePoint 1.
