# Ruins of Sebilis (`sebilis`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 260 | 248 |
| Path grids | 51 (803 waypoints) | 45 |
| Same place within 5 units | 197 | |
| Groups with several entries | 117 of 134 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 2 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 251, guard 4, named 4, merchant 1.

Respawn seconds in TAKP: 1560 (256), 10800 ± 300 (2), 64800 ± 10800 (1), 237600 ± 32400 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 258 of 260 TAKP points. The next best convention supports 29. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 260 have geometry overhead, and 260 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/sebilis.html) (text 12/23/01, map 12/23/01). Listed types with no name match in either database: and Heirophant. Listed notable NPCs with no match: Arch Heirophant Galek, Heirophant Prime Grekal.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| An Undead Bard | 89168 | 57 | -2079, -699, -140 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| skeletal guard | 89103 | 51 | -1835, 205, -122; -1835, 246, -122; -1861, 208, -122 and 1 more | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| froglok dar knight | mob | 89040, 89046 | 43-50 | 56 |
| froglok krup knight | mob | 89012 | 48-52 | 49 |
| froglok krup shaman | mob | 89008 | 48-52 | 42 |
| froglok jin shaman | mob | 89037 | 43-47 | 41 |
| froglok bok shaman | mob | 89052 | 46-50 | 33 |
| froglok krup wizard | mob | 89019 | 48-52 | 32 |
| froglok zol knight | mob | 89060 | 42-44 | 32 |
| froglok kor shaman | mob | 89157 | 40-43 | 32 |
| myconid warrior | mob | 89023 | 50-54 | 26 |
| froglok bok knight | mob | 89041 | 46-49 | 24 |
| froglok bok wizard | mob | 89101 | 46-50 | 23 |
| myconid reaver | mob | 89013 | 52-56 | 22 |
| froglok jin wizard | mob | 89109 | 44-47 | 20 |
| myconid priest | mob | 89026 | 50-54 | 19 |
| sebilite juggernaut | mob | 89184 | 57-57 | 19 |
| skeletal champion | mob | 89152, 89186 | 42-50 | 18 |
| froglok ilis knight | mob | 89027 | 53-53 | 15 |
| dar ghoul knight | mob | 89080 | 47-47 | 15 |
| krup ghoul knight | mob | 89081 | 47-47 | 15 |
| froglok reet knight | mob | 89003 | 55-55 | 11 |
| froglok ilis shaman | mob | 89032 | 53-53 | 11 |
| myconid adept | mob | 89161 | 52-56 | 10 |
| froglok krup enchanter | mob | 89104 | 50-52 | 9 |
| froglok reet wizard | mob | 89004 | 55-55 | 8 |
| a leprous scarab | mob | 89020 | 47-48 | 7 |
| froglok ilis wizard | mob | 89025 | 53-53 | 7 |
| a sebilite golem | mob | 89074 | 45-49 | 7 |
| a pox scarab | mob | 89110 | 46-46 | 7 |
| froglok krup mage | mob | 89005 | 48-52 | 5 |
| an Iksar necromancer | mob | 89156 | 46-50 | 5 |
| skeletal warlord | mob | 89011 | 51-51 | 4 |
| spectral commander | mob | 89015 | 44-48 | 4 |
| a sepsis scarab | mob | 89111 | 49-51 | 4 |
| spectral revenant | mob | 89127 | 51-53 | 4 |
| skeletal crusader | mob | 89140 | 48-50 | 4 |
| spectral duke | mob | 89185 | 50-50 | 4 |
| a Sebilite golem | mob | 89187 | 45-49 | 4 |
| a necrosis scarab | mob | 89024 | 53-53 | 3 |
| skeletal duke | mob | 89083 | 51-51 | 2 |
| sebilite protector | mob | 89001 | 60-60 | 1 |
| froglok dar wizard | mob | 89002 | 46-46 | 1 |
| froglok armsman | mob | 89006 | 52-52 | 1 |
| froglok bartender | mob | 89007 | 52-52 | 1 |
| froglok reet shaman | mob | 89009 | 55-55 | 1 |
| crypt caretaker | mob | 89010 | 53-53 | 1 |
| spectral harbinger | mob | 89014 | 50-54 | 1 |
| blood of chottal | mob | 89018 | 55-55 | 1 |
| myconid spore king | mob | 89021 | 56-56 | 1 |
| gangrenous scarab | mob | 89022 | 52-52 | 1 |
| sebilite guardian | mob | 89029 | 53-53 | 1 |
| frenzied pox scarab | mob | 89030 | 50-50 | 1 |
| froglok chef | mob | 89031 | 52-52 | 1 |
| froglok commander | mob | 89033 | 55-55 | 1 |
| froglok repairer | mob | 89042 | 52-52 | 1 |
| froglok ostiary | mob | 89057 | 50-50 | 1 |
| skeletal harbinger | mob | 89088 | 51-51 | 1 |
| skeletal hierophant | mob | 89089 | 51-51 | 1 |
| skeletal baron | mob | 89097 | 51-51 | 1 |
| a fallen monk | mob | 89102 | 52-52 | 1 |
| sebilite golem | mob | 89162 | 48-52 | 1 |
| leprous scarab | mob | 89165 | 49-49 | 1 |
| froglok pickler | mob | 89171 | 53-53 | 1 |
| froglok dar shaman | mob | 89178 | 50-50 | 1 |
| froglok armorer | mob | 89180 | 52-52 | 1 |
| froglok ilis acolyte | mob | 89188 | 48-52 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Tolapumj | 60-60 | fixed | g89000: 349366 |  | 100 | 0.39 | 10800 ± 300 | - | partly corroborated, low |
| froglok dar wizard | 46-46 | stationaryPlaceholder | g89178: 349479 | frenzied pox scarab 10, a pox scarab 36, froglok dar shaman 27 | 27 | 0.1 | 1560 | - | emulator data only, low |
| froglok armsman | 52-52 | stationaryPlaceholder | g89006: 349530 | froglok krup shaman 15, froglok krup knight 25, froglok krup wizard 20, froglok bok shaman 10, froglok bok wizard 10 | 20 | 0.08 | 1560 | - | partly corroborated, low |
| froglok bartender | 52-52 | stationaryPlaceholder | g223039: 349537 | froglok krup shaman 40, froglok krup wizard 40 | 20 | 0.08 | 1560 | - | emulator data only, low |
| froglok reet shaman | 55-55 | stationaryPlaceholder | g223053: 349370 | froglok reet knight 50 | 50 | 0.19 | 1560 | - | emulator data only, low |
| crypt caretaker | 53-53 | roamingPlaceholder | g223063: 349346 | dar ghoul knight 33, krup ghoul knight 34 | 33 | 0.13 | 1560 | 16 | partly corroborated, low |
| skeletal warlord | 51-51 | stationaryPlaceholder | g89140: 349305, 349306, 349509 and 1 more | spectral commander 5, spectral revenant 5, skeletal crusader 37, skeletal champion 38, spectral duke 5 | 10 | 0.16 | 1560 | - | emulator data only, low |
| spectral commander | 44-48 | stationaryPlaceholder | g89140: 349305, 349306, 349509 and 1 more | skeletal warlord 10, spectral revenant 5, skeletal crusader 37, skeletal champion 38, spectral duke 5 | 5 | 0.08 | 1560 | - | emulator data only, low |
| Brogg | 55-55 | stationaryPlaceholder | g223092: 349459 | a sebilite golem 80 | 20 | 0.08 | 1560 | - | partly corroborated, low |
| Arch Duke Iatol | 55-55 | stationaryPlaceholder | g223094: 349513 | skeletal duke 90 | 10 | 0.04 | 1560 | - | partly corroborated, low |
| blood of chottal | 55-55 | stationaryPlaceholder | g89083: 349511 | skeletal duke 80 | 20 | 0.08 | 1560 | - | partly corroborated, low |
| myconid spore king | 56-56 | stationaryPlaceholder | g223106: 349424 | myconid reaver 80 | 20 | 0.08 | 1560 | - | partly corroborated, low |
| gangrenous scarab | 52-52 | stationaryPlaceholder | g89165: 349549 | leprous scarab 80 | 20 | 0.08 | 1560 | - | partly corroborated, low |
| a necrosis scarab | 53-53 | stationaryPlaceholder | g223528: 349314 | a sepsis scarab 95 | 5 | 0.02 | 1560 | - | emulator data only, low |
| a necrosis scarab | 53-53 | stationaryPlaceholder | g89111: 349315 | a sepsis scarab 95 | 5 | 0.02 | 1560 | - | emulator data only, low |
| a necrosis scarab | 53-53 | stationaryPlaceholder | g223529: 349316 | a sepsis scarab 95 | 5 | 0.02 | 1560 | - | emulator data only, low |
| Froggy | 52-52 | stationaryPlaceholder | g223071: 349505 | froglok krup shaman 15, froglok krup knight 20, froglok krup wizard 15, froglok bok shaman 15, froglok bok wizard 15 | 20 | 0.08 | 1560 | - | partly corroborated, low |
| sebilite guardian | 53-53 | stationaryPlaceholder | g89162: 349308 | sebilite golem 80 | 20 | 0.08 | 1560 | - | emulator data only, low |
| frenzied pox scarab | 50-50 | stationaryPlaceholder | g89178: 349479 | froglok dar wizard 27, a pox scarab 36, froglok dar shaman 27 | 10 | 0.04 | 1560 | - | partly corroborated, low |
| froglok chef | 52-52 | stationaryPlaceholder | g223041: 349523 | froglok krup shaman 10, froglok krup knight 15, froglok krup wizard 15, froglok bok shaman 15, froglok bok wizard 15, froglok krup enchanter 10 | 22.22 | 0.09 | 1560 | - | partly corroborated, low |
| froglok commander | 55-55 | roamingPlaceholder | g223107: 349450 | froglok ilis knight 80 | 20 | 0.08 | 1560 | 11 | partly corroborated, low |
| Harbinger Freglor | 55-55 | stationaryPlaceholder | g89088: 349514 | skeletal harbinger 90 | 10 | 0.04 | 1560 | - | partly corroborated, low |
| Hierophant Prime Grekal | 55-55 | stationaryPlaceholder | g89089: 349516 | skeletal hierophant 90 | 10 | 0.04 | 1560 | - | emulator data only, low |
| Baron Yosig | 55-55 | stationaryPlaceholder | g89097: 349515 | skeletal baron 90 | 10 | 0.04 | 1560 | - | partly corroborated, low |
| Gruplinort | 53-53 | stationaryPlaceholder | g89025: 349483 | froglok ilis wizard 60, froglok ilis acolyte 20 | 20 | 0.08 | 1560 | - | partly corroborated, low |
| froglok repairer | 52-52 | stationaryPlaceholder | g223033: 349506 | froglok krup shaman 20, froglok krup knight 20, froglok krup wizard 20, froglok krup enchanter 20 | 25 | 0.1 | 1560 | - | emulator data only, low |
| froglok ostiary | 50-50 | roamingPlaceholder | g223027: 349486 | froglok dar knight 80 | 20 | 0.08 | 1560 | 7 | partly corroborated, low |
| Imperial Crypt Guardian | 53-53 | fixed | g89086: 349358, 349359 |  | 100 | 0.78 | 1560 | - | emulator data only, low |
| a sepsis scarab | 49-51 | stationaryPlaceholder | g223528: 349314 | a necrosis scarab 5 | 95 | 0.37 | 1560 | - | emulator data only, low |
| a sepsis scarab | 49-51 | stationaryPlaceholder | g89111: 349315 | a necrosis scarab 5 | 95 | 0.37 | 1560 | - | emulator data only, low |
| a sepsis scarab | 49-51 | stationaryPlaceholder | g223529: 349316 | a necrosis scarab 5 | 95 | 0.37 | 1560 | - | emulator data only, low |
| a sepsis scarab | 49-51 | stationaryPlaceholder | g223087: 349495 | a leprous scarab 50 | 50 | 0.19 | 1560 | - | emulator data only, low |
| spectral revenant | 51-53 | stationaryPlaceholder | g89140: 349305, 349306, 349509 and 1 more | skeletal warlord 10, spectral commander 5, skeletal crusader 37, skeletal champion 38, spectral duke 5 | 5 | 0.08 | 1560 | - | emulator data only, low |
| skeletal crusader | 48-50 | stationaryPlaceholder | g89140: 349305, 349306, 349509 and 1 more | skeletal warlord 10, spectral commander 5, spectral revenant 5, skeletal champion 38, spectral duke 5 | 37 | 0.57 | 1560 | - | emulator data only, low |
| Emperor Chottal | 60-60 | stationaryPlaceholder | g89144: 349508 | spectral harbinger 80 | 20 | 0.08 | 1560 | - | partly corroborated, low |
| Trakanon | 65-65 | fixed | g214316: 364404 |  | 100 | 0.39 | 237600 ± 32400 | 49 | partly corroborated, low |
| froglok pickler | 53-53 | stationaryPlaceholder | g89171: 349456 | froglok dar knight 80 | 20 | 0.08 | 1560 | - | partly corroborated, low |
| froglok dar shaman | 50-50 | stationaryPlaceholder | g89178: 349479 | froglok dar wizard 27, frenzied pox scarab 10, a pox scarab 36 | 27 | 0.1 | 1560 | - | emulator data only, low |
| froglok armorer | 52-52 | stationaryPlaceholder | g89180: 349507 | froglok krup shaman 15, froglok krup knight 25, froglok krup wizard 20, froglok bok shaman 5, froglok bok wizard 5, froglok krup enchanter 10 | 22.22 | 0.09 | 1560 | - | partly corroborated, low |
| spectral duke | 50-50 | stationaryPlaceholder | g89140: 349305, 349306, 349509 and 1 more | skeletal warlord 10, spectral commander 5, spectral revenant 5, skeletal crusader 37, skeletal champion 38 | 5 | 0.08 | 1560 | - | emulator data only, low |
| a Sebilite golem | 45-49 | roamingPlaceholder | g223108: 349562, 349563, 349564 | a leprous scarab 5, froglok jin shaman 30, froglok bok knight 25, froglok dar knight 30, a pox scarab 5 | 5 | 0.06 | 1560 | 21, 20, 19 | emulator data only, low |
| a Sebilite golem | 45-49 | roamingPlaceholder | g225682: 349565 | a leprous scarab 34, a pox scarab 33 | 33 | 0.13 | 1560 | 18 | emulator data only, low |
| froglok ilis acolyte | 48-52 | stationaryPlaceholder | g89025: 349483 | froglok ilis wizard 60, Gruplinort 20 | 20 | 0.08 | 1560 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: sebilis/An_Undead_Bard.lua:39 | Trakanon (89039) | -693, -2103, -140.62 | 0 |
| takp-quests: sebilis/a_fallen_monk.lua:12 | a fallen iksar master (89183) | ?, ?, ? | 0 |
| peq-quests: sebilis/#froglok_krup_knight.pl:4 | unresolved (89182) | 546, -592, -50 | 0 |
| peq-quests: sebilis/An_Undead_Bard.pl:47 | unresolved (89181) | -693, -2103, -140.62 | 0 |
| peq-quests: sebilis/a_fallen_monk.pl:17 | a fallen iksar master (89183) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 12 | randomPath | picks a random waypoint and follows the list to it | 23 | 90 | none | 1 |
| 17 | randomPath | picks a random waypoint and follows the list to it | 22 | 42 | none | 1 |
| 1 | patrol | reverses at each end | 21 | 185 | none | 1 |
| 3 | patrol | reverses at each end | 22 | 189 | none | 1 |
| 2 | patrol | reverses at each end | 24 | 190 | none | 1 |
| 13 | patrol | reverses at each end | 7 | 110 | none | 1 |
| 16 | random | picks any other waypoint | 7 | 195 | none | 1 |
| 15 | patrol | reverses at each end | 12 | 115 | none | 1 |
| 14 | patrol | reverses at each end | 31 | 227 | none | 1 |
| 48 | random | picks any other waypoint | 5 | 84 | none | 1 |
| 47 | random | picks any other waypoint | 4 | 84 | none | 1 |
| 45 | patrol | reverses at each end | 24 | 104 | none | 1 |
| 44 | patrol | reverses at each end | 22 | 80 | none | 1 |
| 46 | patrol | reverses at each end | 20 | 120 | none | 1 |
| 42 | patrol | reverses at each end | 20 | 68 | none | 1 |
| 43 | patrol | reverses at each end | 14 | 62 | none | 1 |
| 41 | random | picks any other waypoint | 6 | 24 | none | 1 |
| 40 | patrol | reverses at each end | 7 | 230 | none | 1 |
| 39 | random | picks any other waypoint | 6 | 46 | none | 1 |
| 38 | random | picks any other waypoint | 5 | 76 | none | 1 |
| 33 | patrol | reverses at each end | 31 | 100 | none | 1 |
| 30 | patrol | reverses at each end | 11 | 123 | none | 1 |
| 28 | patrol | reverses at each end | 22 | 97 | none | 1 |
| 32 | patrol | reverses at each end | 29 | 104 | none | 1 |
| 36 | patrol | reverses at each end | 32 | 102 | none | 1 |
| 37 | patrol | reverses at each end | 23 | 93 | none | 1 |
| 35 | random | picks any other waypoint | 4 | 46 | none | 1 |
| 29 | patrol | reverses at each end | 11 | 50 | none | 1 |
| 31 | patrol | reverses at each end | 35 | 115 | none | 1 |
| 34 | random | picks any other waypoint | 3 | 23 | none | 1 |
| 27 | patrol | reverses at each end | 11 | 74 | none | 1 |
| 26 | patrol | reverses at each end | 9 | 48 | none | 1 |
| 25 | random | picks any other waypoint | 12 | 41 | none | 3 |
| 22 | patrol | reverses at each end | 15 | 69 | none | 1 |
| 24 | patrol | reverses at each end | 5 | 52 | none | 1 |
| 23 | patrol | reverses at each end | 11 | 53 | none | 1 |
| 11 | patrol | reverses at each end | 8 | 90 | none | 1 |
| 50 | patrol | reverses at each end | 21 | 37 | none | 1 |
| 10 | patrol | reverses at each end | 16 | 58 | none | 1 |
| 9 | patrol | reverses at each end | 11 | 37 | none | 1 |
| 8 | random | picks any other waypoint | 6 | 57 | none | 1 |
| 5 | patrol | reverses at each end | 12 | 47 | none | 1 |
| 7 | patrol | reverses at each end | 16 | 59 | none | 1 |
| 6 | patrol | reverses at each end | 25 | 74 | none | 1 |
| 4 | random | picks any other waypoint | 7 | 46 | none | 1 |
| 21 | patrol | reverses at each end | 14 | 49 | none | 1 |
| 20 | randomPath | picks a random waypoint and follows the list to it | 37 | 42 | none | 1 |
| 19 | patrol | reverses at each end | 30 | 126 | none | 1 |
| 18 | randomPath | picks a random waypoint and follows the list to it | 13 | 41 | none | 1 |
| 49 | circular | after the last waypoint it goes to the first | 2 | 129 | none | 1 |
| 51 | randomPath | picks a random waypoint and follows the list to it | 19 | 94 | none | 2 |

## Problems found

weightSum 23, floorMismatch 4. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
