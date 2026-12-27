# Cabilis East · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

At the Cabilis boundary, distinguish a guard route from a separate West Cabilis spawn with a similar name. Use the east zone ID for merchants and check elevated paths against the canal floor.

## Evidence comparison

123 of 148 TAKP points have a ProjectEQ position within five units. ProjectEQ has 177 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 8 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/cabilis.html) has a text date of 12/23/01. No reliable notable-name list was parsed.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Vessel Drozlin | takp:g223446 | fixed | 1 | 100 | — |
| Gondola | takp:g106015 | fixed | 1 | 100 | — |
| Crusader Hitol | takp:g106025 | fixed | 1 | 100 | — |
| Crusader Reidak | takp:g106026 | fixed | 1 | 100 | — |
| Crusader Olos | takp:g106027 | fixed | 1 | 100 | — |
| Crusader Cotat | takp:g106028 | fixed | 1 | 100 | — |
| Crusader Golia | takp:g106029 | fixed | 1 | 100 | — |
| Crusader Daehod | takp:g106030 | fixed | 1 | 100 | — |
| Crusader Wonku | takp:g106031 | fixed | 1 | 100 | — |
| Trooper Iggmin | takp:g106064 | fixed | 1 | 100 | — |
| Trooper Zishrin | takp:g106065 | fixed | 1 | 100 | — |
| Frizazz | takp:g106085 | fixed | 1 | 100 | — |
| Jozter | takp:g106094 | fixed | 1 | 100 | — |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- Bugrin the Gatherer · [cabeast/Klok_Unlar.lua L27](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Klok_Unlar.lua#L27) · unique_spawn · grid 0
- an Iksar crusader · [cabeast/Lord_Qyzar.lua L29](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabeast/Lord_Qyzar.lua#L29) · unique_spawn · grid 0
- an Iksar crusader · [cabeast/Lord_Qyzar.pl L22](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/cabeast/Lord_Qyzar.pl#L22) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 46 | circular | 1 | 9 | -34, -436, 3.75 | 185 |
| 47 | circular | 1 | 23 | -49, -509, 61 | 168 |
| 48 | circular | 1 | 19 | -239, 348, 4.99 | 315 |
| 49 | circular | 1 | 33 | -419, 1154, 2.97 | 194 |
| 50 | circular | 1 | 11 | -412, 555, 3.97 | 190 |
| 51 | circular | 1 | 9 | 15, 175, 3.75 | 179 |
| 52 | circular | 1 | 28 | -334, 310, 3.75 | 251 |
| 53 | circular | 1 | 19 | -71, 889, 3.75 | 225 |

Check 0 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — floorMismatch 1.
