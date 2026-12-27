# Kurn's Tower · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

The tower and basement overlap horizontally. Keep the burynai and skeleton pools tied to their own floors and preserve the vertical component of each waypoint.

## Evidence comparison

170 of 270 TAKP points have a ProjectEQ position within five units. ProjectEQ has 251 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 0 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/kurnstower.html) has a text date of 12/20/00. The roster comparison found 8 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Skeleton Cook.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| fingered skeleton | takp:g222695 | roamingPlaceholder | 1 | 15 | Burynai excavator ×10, thick boned skeleton ×45, Burynai excavator ×10, Burynai excavator ×10, Burynai excavator ×10 |
| a skeletal cook | takp:g222211 | stationaryPlaceholder | 1 | 20 | thick boned skeleton ×80 |
| an undead jester | takp:g222698 | roamingPlaceholder | 1 | 20 | lesser icebone skeleton ×30, thick boned skeleton ×50 |
| Burynai Forager | takp:g222699 | roamingPlaceholder | 1 | 20 | Burynai burrower ×20, Burynai burrower ×20, Burynai burrower ×20, Burynai burrower ×20 |
| Bargynn | takp:g222703 | stationaryPlaceholder | 1 | 20 | Burynai sapper ×20, Burynai sapper ×20, Burynai Sapper ×20, Burynai sapper ×20 |
| Burynai excavator | takp:g222690 | roamingPlaceholder | 21 | 50 | greater skeleton ×25, greater scalebone ×25 |
| Burynai excavator | takp:g97055 | fixed | 78 | 100 | — |
| Burynai excavator | takp:g222689 | roamingPlaceholder | 3 | 49 | Burynai burrower ×12, Burynai burrower ×13, Burynai burrower ×13, Burynai burrower ×13 |
| Burynai excavator | takp:g222691 | roamingPlaceholder | 3 | 58 | greater skeleton ×14, scalebone skeleton ×14, greater scalebone ×14 |
| Burynai excavator | takp:g222694 | roamingPlaceholder | 4 | 50 | greater scalebone ×25, lesser icebone skeleton ×25 |
| Burynai excavator | takp:g222697 | roamingPlaceholder | 6 | 50 | lesser icebone skeleton ×25, lesser charbone skeleton ×25 |
| Burynai excavator | takp:g222686 | stationaryPlaceholder | 1 | 25 | greater skeleton ×25, scalebone skeleton ×25, lesser icebone skeleton ×25 |
| Burynai excavator | takp:g222701 | stationaryPlaceholder | 4 | 49 | Burynai sapper ×12, Burynai sapper ×13, Burynai Sapper ×13, Burynai sapper ×13 |
| Burynai excavator | takp:g222696 | roamingPlaceholder | 2 | 32 | Burynai burrower ×8, Burynai sapper ×8, Burynai burrower ×8, Burynai burrower ×8, Burynai burrower ×9, Burynai sapper ×9, Burynai Sapper ×9, Burynai sapper ×9 |
| Burynai excavator | takp:g222695 | roamingPlaceholder | 1 | 40 | fingered skeleton ×15, thick boned skeleton ×45 |
| Burynai burrower | takp:g222689 | roamingPlaceholder | 3 | 51 | Burynai excavator ×12, Burynai excavator ×12, Burynai excavator ×12, Burynai excavator ×13 |
| Burynai burrower | takp:g222692 | stationaryPlaceholder | 3 | 50 | greater skeleton ×25, greater scalebone ×25 |
| Burynai burrower | takp:g97058 | fixed | 5 | 100 | — |
| Burynai burrower | takp:g222696 | roamingPlaceholder | 2 | 33 | Burynai excavator ×8, Burynai sapper ×8, Burynai excavator ×8, Burynai excavator ×8, Burynai excavator ×8, Burynai sapper ×9, Burynai Sapper ×9, Burynai sapper ×9 |
| Burynai burrower | takp:g222699 | roamingPlaceholder | 1 | 80 | Burynai Forager ×20 |
| thick boned skeleton | takp:g222698 | roamingPlaceholder | 1 | 50 | an undead jester ×20, lesser icebone skeleton ×30 |
| thick boned skeleton | takp:g222211 | stationaryPlaceholder | 1 | 80 | a skeletal cook ×20 |
| thick boned skeleton | takp:g222695 | roamingPlaceholder | 1 | 45 | fingered skeleton ×15, Burynai excavator ×10, Burynai excavator ×10, Burynai excavator ×10, Burynai excavator ×10 |
| Burynai sapper | takp:g97068 | roamingPlaceholder | 9 | 75 | Burynai Sapper ×25 |
| Burynai sapper | takp:g222703 | stationaryPlaceholder | 1 | 60 | Bargynn ×20, Burynai Sapper ×20 |
| Burynai sapper | takp:g222701 | stationaryPlaceholder | 4 | 38 | Burynai excavator ×12, Burynai excavator ×12, Burynai excavator ×12, Burynai excavator ×13, Burynai Sapper ×13 |
| Burynai sapper | takp:g222696 | roamingPlaceholder | 2 | 26 | Burynai excavator ×8, Burynai burrower ×8, Burynai excavator ×8, Burynai excavator ×8, Burynai excavator ×8, Burynai burrower ×8, Burynai burrower ×8, Burynai burrower ×9, Burynai Sapper ×9 |
| Burynai sapper | takp:g222700 | roamingPlaceholder | 1 | 38 | greater scalebone ×50, Burynai Sapper ×12 |
| undead crusader | takp:g222704 | roamingPlaceholder | 3 | 10 | greater skeleton ×30, greater scalebone ×30, lesser icebone skeleton ×30 |
| Burynai Sapper | takp:g97068 | roamingPlaceholder | 9 | 25 | Burynai sapper ×25, Burynai sapper ×25, Burynai sapper ×25 |
| Burynai Sapper | takp:g222703 | stationaryPlaceholder | 1 | 20 | Bargynn ×20, Burynai sapper ×20, Burynai sapper ×20, Burynai sapper ×20 |
| Burynai Sapper | takp:g222701 | stationaryPlaceholder | 4 | 13 | Burynai excavator ×12, Burynai sapper ×12, Burynai excavator ×12, Burynai excavator ×12, Burynai excavator ×13, Burynai sapper ×13, Burynai sapper ×13 |
| Burynai Sapper | takp:g222696 | roamingPlaceholder | 2 | 9 | Burynai excavator ×8, Burynai burrower ×8, Burynai sapper ×8, Burynai excavator ×8, Burynai excavator ×8, Burynai excavator ×8, Burynai burrower ×8, Burynai burrower ×8, Burynai burrower ×9, Burynai sapper ×9, Burynai sapper ×9 |
| Burynai Sapper | takp:g222700 | roamingPlaceholder | 1 | 12 | greater scalebone ×50, Burynai sapper ×13, Burynai sapper ×12, Burynai sapper ×13 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

No additional literal spawn calls identified by the scanner. This leaves dynamic and nested encounter scripts unresolved.

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 34 | patrol | 1 | 34 | -211, 104, -22.2 | 130 |
| 32 | patrol | 1 | 42 | -358, -4, -22.2 | 214 |
| 41 | patrol | 1 | 7 | -328, -160, -22.8 | 41 |
| 40 | patrol | 1 | 13 | -260, -85, -22.2 | 153 |
| 43 | random | 1 | 4 | -246, -216, -26.8 | 50 |
| 83 | random | 1 | 5 | -189, 134, -101.2 | 83 |
| 49 | random | 1 | 6 | -125, -6, -22.2 | 24 |
| 47 | patrol | 1 | 18 | -146, -110, -22.2 | 114 |
| 76 | patrol | 1 | 11 | 175, 46, -115.1 | 141 |
| 39 | patrol | 1 | 8 | -219, 71, -23.2 | 34 |
| 38 | patrol | 1 | 8 | -175, 125, -22.2 | 24 |
| 61 | patrol | 1 | 8 | 157, 134, -38.2 | 33 |
| 80 | patrol | 1 | 11 | 196, -119, -120.8 | 52 |
| 62 | patrol | 1 | 13 | 60, 50, -38.2 | 195 |
| 78 | random | 1 | 5 | 9, 169, -118.7 | 42 |
| 69 | random | 1 | 7 | 185, 39, -48.2 | 33 |
| 57 | random | 1 | 9 | 63, -11, -38.2 | 23 |
| 77 | patrol | 1 | 9 | 82, 171, -117.1 | 87 |
| 5 | random | 2 | 13 | 57, -82, 3.7 | 168 |
| 11 | patrol | 1 | 48 | 192, 97, 33.7 | 136 |
| 28 | random | 1 | 6 | -139, 117, 3.7 | 149 |
| 6 | random | 1 | 20 | -1, -20, 3.1 | 94 |
| 2 | patrol | 1 | 31 | 167, -37, 3.7 | 58 |
| 1 | patrol | 1 | 17 | 38, -162, 3.7 | 134 |
| 8 | random | 1 | 20 | 93, 45, 3.7 | 121 |
| 10 | random | 1 | 22 | -94, 41, 3.7 | 56 |
| 3 | patrol | 1 | 27 | 284, 48, -7.2 | 130 |
| 4 | patrol | 1 | 63 | -10, -68, 3.7 | 272 |
| 81 | patrol | 1 | 11 | 249, -134, -119.1 | 35 |
| 79 | patrol | 1 | 11 | 191, -117, -120.1 | 58 |
| 82 | patrol | 1 | 8 | -182, 158, -101.2 | 111 |
| 75 | patrol | 1 | 7 | -95, 42, -106.2 | 119 |
| 84 | random | 1 | 5 | -271, 31, -98.2 | 39 |
| 85 | patrol | 1 | 5 | -239, 85, -98.2 | 114 |
| 29 | patrol | 1 | 12 | -251, 111, 3.1 | 97 |
| 13 | patrol | 1 | 36 | 100, 1, 45.7 | 160 |
| 74 | random | 1 | 5 | -45, -81, -106.2 | 23 |
| 73 | patrol | 1 | 31 | -104, -21, -104.8 | 56 |
| 9 | random | 1 | 22 | -54, 115, 3.7 | 60 |
| 55 | patrol | 1 | 12 | 134, -155, -38.2 | 77 |
| 71 | patrol | 1 | 8 | 251, -71, -66.2 | 55 |
| 70 | random | 1 | 10 | 320, -79, -67.2 | 23 |
| 72 | patrol | 1 | 8 | 315, -29, -58.1 | 67 |
| 59 | patrol | 1 | 16 | 15, 113, -38.2 | 54 |
| 68 | random | 1 | 6 | 196, -33, -48.2 | 35 |
| 65 | patrol | 1 | 8 | 222, 85, -38.8 | 39 |
| 64 | patrol | 1 | 9 | 275, 108, -39.2 | 68 |
| 67 | patrol | 1 | 20 | 285, -32, -48.8 | 189 |
| 66 | patrol | 1 | 20 | 257, 41, -48.2 | 185 |
| 60 | random | 1 | 7 | 144, 188, -38.2 | 56 |
| 7 | random | 1 | 19 | 12, -2, 3.7 | 118 |
| 19 | patrol | 1 | 27 | -223, 30, 87.7 | 80 |
| 16 | patrol | 1 | 49 | -98, -50, 45.7 | 196 |
| 58 | patrol | 1 | 16 | 111, 82, -38.2 | 57 |
| 63 | patrol | 1 | 13 | 70, 188, -38.8 | 139 |
| 18 | patrol | 1 | 14 | -240, -3, 87.7 | 93 |
| 56 | patrol | 1 | 10 | 69, -82, -38.2 | 44 |
| 14 | patrol | 1 | 23 | 98, 166, 45.7 | 221 |
| 53 | patrol | 1 | 10 | 74, -123, -38.2 | 21 |
| 52 | patrol | 1 | 13 | 33, -132, -38.2 | 156 |
| 54 | patrol | 1 | 16 | 97, -127, -38.2 | 55 |
| 15 | patrol | 1 | 19 | -99, 46, 45.7 | 225 |
| 17 | patrol | 1 | 24 | -118, 56, 45.7 | 164 |
| 51 | patrol | 1 | 11 | 39, -222, -22.2 | 45 |
| 50 | random | 2 | 24 | -41, -140, -22.8 | 28 |
| 46 | patrol | 1 | 10 | -62, -61, -29.2 | 46 |
| 45 | patrol | 1 | 18 | -82, -33, -29.2 | 71 |
| 12 | patrol | 1 | 54 | 121, -18, 45.7 | 63 |
| 37 | patrol | 1 | 11 | -63, 156, -23.2 | 74 |
| 36 | patrol | 1 | 18 | -148, 132, -22.2 | 120 |
| 35 | patrol | 1 | 24 | -242, 181, -22.2 | 97 |
| 20 | random | 1 | 10 | -47, 106, 103.7 | 63 |
| 21 | patrol | 1 | 20 | -14, -84, 103.7 | 142 |
| 48 | patrol | 1 | 9 | -147, -113, -22.2 | 135 |
| 44 | patrol | 1 | 16 | -251, -119, -22.2 | 59 |
| 23 | patrol | 1 | 11 | -228, 91, 122.6 | 51 |
| 22 | patrol | 1 | 19 | 62, -61, 103.7 | 152 |
| 26 | patrol | 1 | 19 | -216, -30, 131.6 | 51 |
| 25 | random | 1 | 9 | -119, 30, 130.6 | 79 |
| 24 | random | 1 | 5 | -60, -25, 129.6 | 134 |
| 42 | patrol | 1 | 27 | -134, -219, -22.2 | 213 |
| 33 | patrol | 1 | 37 | -355, 99, -22.2 | 130 |
| 30 | patrol | 1 | 14 | -293, -17, -21.2 | 62 |
| 31 | patrol | 1 | 11 | -252, 77, 3.7 | 94 |
| 27 | patrol | 1 | 2 | -94, 93, 129.19 | 85 |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — none.
