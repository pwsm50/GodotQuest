# The Emerald Jungle · spawn and route review

[Population report](README.md) · [Checks](checks.json) · [Map anchors](landmarks.json) · [Source revisions](../../tools/sources.json)

Use the [April 2000 expansion](https://help.daybreakgames.com/hc/en-us/articles/230631687-Where-can-I-find-a-list-of-EverQuest-launch-expansion-dates) as the research baseline. The Mac and Quarm databases are later reconstructions. Here the schema’s classic eligibility fields screen expansion 1 and the existing content flags. They do not establish an opening-day roster. A null gate needs review.

Separate the dragon encounter from the ordinary jungle roaming pools. Review vertical differences near the cliff and the City of Mist approach before joining spawn records. The tainted gorilla death callback places type 94008 at the death position with the previous heading and no grid.

## Evidence comparison

13 of 264 TAKP points have a ProjectEQ position within five units. ProjectEQ has 264 points. Proximity alone cannot confirm an occupant, timer or path.
Quarm differences are recorded by point ID. 2 points carry a difference marker. Absence of a marker does not confirm a match.
[EQ Atlas](https://eqatlas.ca/emeraldjungle.html) has a text date of 08/13/00. The roster comparison found 3 notable labels. Review these possible aliases, event actors or missing entries before adding new spawns — Totem Fiendling.

## Named and shared rolls

These are database candidates. A fixed location can have several possible occupants. Apply point conditions, vacancies, global limits and time windows before rolling. Rates below describe an eligible group roll. A dash needs the hourly or scripted conditions in [rares.json](rares.json). The final column lists raw weights for alternate occupants, including gated variants.

| Candidate | Group | Pattern | Points | Eligible % | Other entries and weights |
|---|---|---|---:|---:|---|
| Scout Vyrak | takp:g222871 | fixed | 1 | 100 | — |
| Severilous | takp:g222872 | fixed | 1 | 100 | — |
| an Iksar tomb raider | takp:g222874 | roamingPlaceholder | 1 | 10 | greater charbone ×30, plaguebone skeleton ×30, spurbone skeleton ×30 |
| an Iksar anchoret | takp:g222877 | stationaryPlaceholder | 1 | 33 | an Iksar abductor ×33, an Iksar anchorite ×34 |
| an Iksar anchoret | takp:g222879 | stationaryPlaceholder | 1 | 50 | an Iksar picaroon ×50 |
| engorged soulsipper | takp:g222946 | roamingPlaceholder | 1 | 5 | Erollisi bloodthorn ×33, plaguebone skeleton ×31, a soulsipper ×31 |
| engorged soulsipper | takp:g222948 | roamingPlaceholder | 3 | 2 | Erollisi bloodthorn ×33, plaguebone skeleton ×33, a soulsipper ×32 |
| nekrasaur | takp:g222922 | roamingPlaceholder | 2 | 1 | a trakaraptor ×99 |
| Erollisi Thornslinger | takp:g222930 | roamingPlaceholder | 1 | 1 | Erollisi bloodthorn ×99 |
| Spirit Sentinel | takp:g223452 | fixed | 1 | 100 | — |
| Spirit Sentinel | takp:g94052 | fixed | 1 | 100 | — |
| Erollisi bloodthorn | takp:g222927 | fixed | 4 | 100 | — |
| Erollisi bloodthorn | takp:g94005 | roamingPlaceholder | 2 | 33 | a giant frenzied leech ×33, a soulsipper ×34 |
| Erollisi bloodthorn | takp:g222928 | fixed | 4 | 100 | — |
| Erollisi bloodthorn | takp:g222929 | fixed | 5 | 100 | — |
| Erollisi bloodthorn | takp:g222947 | roamingPlaceholder | 4 | 33 | plaguebone skeleton ×33, a soulsipper ×34 |
| Erollisi bloodthorn | takp:g222946 | roamingPlaceholder | 1 | 33 | engorged soulsipper ×5, plaguebone skeleton ×31, a soulsipper ×31 |
| Erollisi bloodthorn | takp:g222930 | roamingPlaceholder | 1 | 99 | Erollisi Thornslinger ×1 |
| Erollisi bloodthorn | takp:g222948 | roamingPlaceholder | 3 | 33 | engorged soulsipper ×2, plaguebone skeleton ×33, a soulsipper ×32 |
| Erollisi bloodthorn | takp:g94020 | fixed | 1 | 100 | — |
| Erollisi bloodthorn | takp:g94067 | roamingPlaceholder | 3 | 33 | plaguebone skeleton ×33, a soulsipper ×34 |
| Erollisi mantrap | takp:g94014 | roamingPlaceholder | 6 | 5 | a trakanasaur ×10, a frenzied tiger ×10, a frenzied leech ×30, giant scourgewing mosquito ×35, a moldering ape ×10 |
| Erollisi mantrap | takp:g94225 | roamingPlaceholder | 4 | 25 | a tottering ape ×25, a frenzied leech ×25, a moldering ape ×25 |
| Erollisi mantrap | takp:g94236 | stationaryPlaceholder | 1 | 50 | giant scourgewing mosquito ×50 |

## Trigger evidence

Literal calls require their event conditions. Repeated calls in different source trees are comparisons. Dynamic arguments need manual tracing.

- corrupted gorilla · [emeraldjungle/#tainted_gorilla.lua L2](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/%23tainted_gorilla.lua#L2) · spawn2 · grid 0
- Omakin the Stalker · [emeraldjungle/#The_Spirit_of_Rage.lua L27](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/%23The_Spirit_of_Rage.lua#L27) · unique_spawn · grid 0
- The Spirit of Rage · [emeraldjungle/Scout_Vyrak.lua L12](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Scout_Vyrak.lua#L12) · spawn2 · grid 0
- Scout Vyrak · [emeraldjungle/Scout_Vyrak.lua L13](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/emeraldjungle/Scout_Vyrak.lua#L13) · unique_spawn · grid 0
- 94140 · [emeraldjungle/#tainted_gorilla.pl L11](https://github.com/ProjectEQ/projecteqquests/blob/9ba36e4641b695b0120d08357808a683fb3e3995/emeraldjungle/%23tainted_gorilla.pl#L11) · spawn2 · grid 0

## Route audit

Server X, Y, Z below. Preserve waypoint order, pauses and return rules in [the full dataset](takp.json). Long legs are review candidates, especially for random grids and vertically stacked rooms. A missing grid does not establish a stationary spawn.

| Grid | Mode | Referencing points | Nodes | First waypoint | Longest leg |
|---|---|---:|---:|---|---:|
| 2 | random | 10 | 165 | 3812, 3080, -34.8 | 2391 |
| 5 | patrol | 1 | 64 | 3119, 3787, -12 | 5046 |
| 4 | patrol | 1 | 138 | 3404, 3781, -42 | 4493 |
| 8 | patrol | 1 | 116 | 572, -211, -206.2 | 4899 |
| 3 | patrol | 1 | 138 | 4037, 3705, -53.4 | 4487 |
| 6 | patrol | 1 | 147 | 3268, 3891, -51.3 | 4972 |
| 7 | patrol | 1 | 64 | 1127, -426, -320.9 | 4232 |
| 10 | random | 9 | 86 | 2431.03, 3078.08, -64.69 | 247 |
| 9 | patrol | 1 | 132 | -99, -3008, -341.3 | 3214 |
| 1 | random | 1 | 4 | 4011, 3703, -35 | 2035 |

Check 74 groups with roaming boxes independently of grid movement. The mesh-supported transform is (-y, z, x) * 0.3048. Keep the source elevation when resolving overlapping floors.

Review flags by count — floorMismatch 14.
