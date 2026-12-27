# Veksar · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

[Veksar opened in June 2003](https://www.bonzz.com/loyach.htm), after the target expansion. TAKP has no placement evidence. Treat the entire ProjectEQ roster as later comparison only. An empty TAKP table does not establish that the zone existed without inhabitants.

Use the ProjectEQ file only for a future-era comparison. The standard expansion filter is not a historical test for this zone. Do not invent baseline timers from later encounters.

## Evidence comparison

0 of 0 TAKP points have a ProjectEQ position within five units. ProjectEQ has 207 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 0 points carry a difference marker. Absence of a marker does not confirm a match.
No period roster was available for this comparison.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| No TAKP candidates | — | — | — | — | — |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- 109093 · [veksar/#a_bloodgill_warrior.pl L14](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veksar/%23a_bloodgill_warrior.pl#L14) · spawn2 · grid 0
- 109107 · [veksar/#Spirit_of_Garudon.pl L13](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veksar/%23Spirit_of_Garudon.pl#L13) · spawn2 · grid 0
- 109093 · [veksar/a_bloodgill_shaman.pl L16](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veksar/a_bloodgill_shaman.pl#L16) · spawn2 · grid 0
- 109093 · [veksar/a_bloodgill_warrior.pl L16](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veksar/a_bloodgill_warrior.pl#L16) · spawn2 · grid 0
- 109906 · [veksar/player.lua L14](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veksar/player.lua#L14) · spawn2 · grid 0
- 109907 · [veksar/player.lua L19](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/veksar/player.lua#L19) · unique_spawn · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| No TAKP routes | — | — | — | — | — |

Check 0 groups with roaming boxes independently of grid movement. No transform is verified. Do not place these actors automatically.

Review flags by count — none.
