# Cabilis West · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

The Atlas describes both halves of Cabilis together. Treat unmatched names as cross-zone candidates first. Check the west bank and canal elevations separately before identifying duplicate patrols.

## Evidence comparison

39 of 66 TAKP points have a ProjectEQ position within five units. ProjectEQ has 68 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 2 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/cabilis.html) has a text date of 12/23/01. No reliable notable-name list was parsed.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Gondola | takp:g82001 | fixed | 1 | 100 | — |
| Crusader Ezrogz | takp:g82006 | fixed | 1 | 100 | — |
| Crusader Axmo | takp:g82009 | fixed | 1 | 100 | — |
| Crusader Mocdi | takp:g82010 | fixed | 1 | 100 | — |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

No additional literal spawn calls identified by the scanner. This leaves dynamic and nested encounter scripts unresolved.

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 1 | circular | 1 | 204 | 665.88, 34.25, -14 | 104 |
| 2 | circular | 1 | 42 | 833, 62, 3.64 | 199 |
| 3 | circular | 1 | 28 | 569, -792, 3 | 376 |
| 4 | circular | 1 | 25 | 878, 93, 3.13 | 166 |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — none.
