# The Emerald Jungle (`emeraldjungle`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 264 | 264 |
| Path grids | 10 (1054 waypoints) | 220 |
| Same place within 5 units | 13 | |
| Groups with several entries | 39 of 102 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 1 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 144, animal 96, named 20, questNpc 3, invisibleTrigger 1.

Respawn seconds in TAKP: 360 (222), 1200 (40), 172800 ± 86400 (1), 302400 ± 43200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 253 of 264 TAKP points. The next best convention supports 74. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

3 points are in water, 1 have geometry overhead, and 264 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/emeraldjungle.html) (text 08/13/00, map 06/03/01). Listed types with no name match in either database: Giant Leeches, Plaguedbone Skeleton. Listed notable NPCs with no match: Totem Fiendling.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Scout Vyrak | 94001 | 15 | 240, 4214, 31 | - |
| Spirit Sentinel | 94013 | 1 | 3680, -639, -407 | - |
| Spirit Sentinel | 94052 | 1 | 1235, 283, -342 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a trakaraptor | mob | 94036 | 36-40 | 44 |
| a raging gorilla | animal | 94045 | 35-39 | 34 |
| a tottering gorilla | animal | 94005 | 37-41 | 33 |
| a soulsipper | mob | 94067 | 35-39 | 30 |
| greater spurbone | mob | 94034 | 36-40 | 28 |
| a raging tiger | animal | 94053 | 36-40 | 28 |
| plaguebone skeleton | mob | 94062 | 33-37 | 23 |
| a giant frenzied leech | mob | 94055 | 36-40 | 18 |
| a frenzied leech | mob | 94084 | 31-35 | 15 |
| a frenzied tiger | animal | 94014 | 31-35 | 12 |
| a tatterback ape | mob | 94079 | 34-38 | 11 |
| giant scourgewing mosquito | animal | 94105 | 30-34 | 11 |
| a moldering ape | mob | 94225 | 31-35 | 10 |
| an Iksar picaroon | mob | 94087 | 31-35 | 9 |
| a trakanasaur | mob | 94010 | 31-35 | 8 |
| greater charbone | mob | 94000 | 29-33 | 7 |
| an Iksar abductor | mob | 94044 | 35-39 | 7 |
| spurbone skeleton | mob | 94232 | 31-34 | 7 |
| a frenzied gorilla | animal | 94082 | 30-34 | 6 |
| an Iksar anchorite | mob | 94088 | 36-40 | 6 |
| a tottering ape | mob | 94047 | 28-32 | 5 |
| engorged soulsipper | mob | 94009 | 37-38 | 4 |
| tainted gorilla | animal | 94006, 94007 | 40-44 | 3 |
| an Iksar anchoret | mob | 94004 | 32-36 | 2 |
| nekrasaur | mob | 94011 | 35-35 | 2 |
| an Iksar tomb raider | mob | 94003 | 34-37 | 1 |

## Do not render

Several large (94133, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Scout Vyrak | 15-15 | fixed (later era) | g222871: 368255 |  | 100 | 0 | 172800 ± 86400 | - | emulator data only, low |
| Severilous | 60-60 | fixed | g222872: 368256 |  | 100 | 0.38 | 302400 ± 43200 | 1 | partly corroborated, low |
| an Iksar tomb raider | 34-37 | roamingPlaceholder (later era) | g222874: 330583 | greater charbone 30, plaguebone skeleton 30, spurbone skeleton 30 | 10 | 0.04 | 360 | 2 | emulator data only, low |
| an Iksar anchoret | 32-36 | stationaryPlaceholder | g222877: 330349 | an Iksar abductor 33, an Iksar anchorite 34 | 33 | 0.13 | 1200 | - | emulator data only, low |
| an Iksar anchoret | 32-36 | stationaryPlaceholder | g222879: 330352 | an Iksar picaroon 50 | 50 | 0.19 | 1200 | - | emulator data only, low |
| engorged soulsipper | 37-38 | roamingPlaceholder | g222946: 330480 | Erollisi bloodthorn 33, plaguebone skeleton 31, a soulsipper 31 | 5 | 0.02 | 360 | - | partly corroborated, low |
| engorged soulsipper | 37-38 | roamingPlaceholder | g222948: 330512, 330516, 330520 | Erollisi bloodthorn 33, plaguebone skeleton 33, a soulsipper 32 | 2 | 0.02 | 360 | - | partly corroborated, low |
| nekrasaur | 35-35 | roamingPlaceholder | g222922: 330392, 330398 | a trakaraptor 99 | 1 | 0.01 | 360 | - | emulator data only, low |
| Erollisi Thornslinger | 36-36 | roamingPlaceholder | g222930: 330503 | Erollisi bloodthorn 99 | 1 | 0 | 360 | - | emulator data only, low |
| Spirit Sentinel | 1-1 | fixed | g223452: 330602 |  | 100 | 0.38 | 1200 | - | emulator data only, low |
| Spirit Sentinel | 1-1 | fixed | g94052: 330603 |  | 100 | 0.38 | 1200 | - | emulator data only, low |
| Erollisi bloodthorn | 37-41 | fixed | g222927: 330361, 330399, 330413 and 1 more |  | 100 | 1.52 | 360 | - | emulator data only, low |
| Erollisi bloodthorn | 37-41 | roamingPlaceholder | g94005: 330375, 330379 | a giant frenzied leech 33, a soulsipper 34 | 33 | 0.25 | 360 | 4, 3 | emulator data only, low |
| Erollisi bloodthorn | 37-41 | fixed | g222928: 330384, 330391, 330393 and 1 more |  | 100 | 1.52 | 360 | - | emulator data only, low |
| Erollisi bloodthorn | 37-41 | fixed | g222929: 330410, 330466, 330471 and 2 more |  | 100 | 1.9 | 360 | - | emulator data only, low |
| Erollisi bloodthorn | 37-41 | roamingPlaceholder | g222947: 330470, 330481, 330485 and 1 more | plaguebone skeleton 33, a soulsipper 34 | 33 | 0.5 | 360 | - | emulator data only, low |
| Erollisi bloodthorn | 37-41 | roamingPlaceholder | g222946: 330480 | engorged soulsipper 5, plaguebone skeleton 31, a soulsipper 31 | 33 | 0.13 | 360 | - | emulator data only, low |
| Erollisi bloodthorn | 37-41 | roamingPlaceholder | g222930: 330503 | Erollisi Thornslinger 1 | 99 | 0.38 | 360 | - | emulator data only, low |
| Erollisi bloodthorn | 37-41 | roamingPlaceholder | g222948: 330512, 330516, 330520 | engorged soulsipper 2, plaguebone skeleton 33, a soulsipper 32 | 33 | 0.38 | 360 | - | emulator data only, low |
| Erollisi bloodthorn | 37-41 | fixed | g94020: 330537 |  | 100 | 0.38 | 360 | - | emulator data only, low |
| Erollisi bloodthorn | 37-41 | roamingPlaceholder | g94067: 330552, 330558, 330559 | plaguebone skeleton 33, a soulsipper 34 | 33 | 0.38 | 360 | - | emulator data only, low |
| Erollisi mantrap | 32-36 | roamingPlaceholder | g94014: 330342, 330571, 330579 and 3 more | a trakanasaur 10, a frenzied tiger 10, a frenzied leech 30, giant scourgewing mosquito 35, a moldering ape 10 | 5 | 0.11 | 360 | - | emulator data only, low |
| Erollisi mantrap | 32-36 | roamingPlaceholder | g94225: 330567, 330578, 330585 and 1 more | a tottering ape 25, a frenzied leech 25, a moldering ape 25 | 25 | 0.38 | 360 | 10 | emulator data only, low |
| Erollisi mantrap | 32-36 | stationaryPlaceholder | g94236: 330568 | giant scourgewing mosquito 50 | 50 | 0.19 | 360 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: emeraldjungle/#tainted_gorilla.lua:2 | corrupted gorilla (94008) | ?, ?, ? | 0 |
| takp-quests: emeraldjungle/#The_Spirit_of_Rage.lua:27 | Omakin the Stalker (94017) | ?, ?, ? | 0 |
| takp-quests: emeraldjungle/Scout_Vyrak.lua:12 | The Spirit of Rage (94126) | 4054, -690, -44 | 0 |
| takp-quests: emeraldjungle/Scout_Vyrak.lua:13 | Scout Vyrak (94015) | ?, ?, ? | 0 |
| peq-quests: emeraldjungle/#tainted_gorilla.pl:11 | unresolved (94140) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 2 | random | picks any other waypoint | 165 | 2391 | none | 10 |
| 5 | patrol | reverses at each end | 64 | 5046 | none | 1 |
| 4 | patrol | reverses at each end | 138 | 4493 | none | 1 |
| 8 | patrol | reverses at each end | 116 | 4899 | none | 1 |
| 3 | patrol | reverses at each end | 138 | 4487 | none | 1 |
| 6 | patrol | reverses at each end | 147 | 4972 | none | 1 |
| 7 | patrol | reverses at each end | 64 | 4232 | none | 1 |
| 10 | random | picks any other waypoint | 86 | 247 | none | 9 |
| 9 | patrol | reverses at each end | 132 | 3214 | none | 1 |
| 1 | random | picks any other waypoint | 4 | 2035 | 1 | 1 |

## Problems found

floorMismatch 14. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
