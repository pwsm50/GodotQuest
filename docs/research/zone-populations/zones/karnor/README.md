# Karnor's Castle (`karnor`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 137 | 136 |
| Path grids | 22 (821 waypoints) | 23 |
| Same place within 5 units | 112 | |
| Groups with several entries | 33 of 35 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 1 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 135, questNpc 1, named 1.

Respawn seconds in TAKP: 1558 (135), 95000 (1), 259200 ± 21600 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 132 of 137 TAKP points. The next best convention supports 47. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

8 points are in water, 105 have geometry overhead, and 107 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/karnorscastle.html) (text 11/23/01, map 11/23/01). Listed types with no name match in either database: Ragers. Listed notable NPCs with no match: Skeletal Berzerker, Skeletal Jailor, Undead Jailor, Wulfwere Bodyguard.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| sentry of Sathir | 102017 | 45-48 | 73, -256, 4; -20, -314, 4; -18, -254, 4 and 2 more | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Venril Sathirs remains | 102099 | 50 | -77, -559, 20 | 9 |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a drolvarg sentry | mob | 102023, 102077, 102127 | 39-44 | 71 |
| skeletal guardian | mob | 102098, 102133 | 41-46 | 40 |
| decayed prisoner | mob | 102093, 102129 | 41-46 | 36 |
| decayed soldier | mob | 102053, 102123 | 45-50 | 35 |
| spectral curate | mob | 102002 | 39-43 | 28 |
| spectral caller | mob | 102040 | 40-44 | 22 |
| a drolvarg guardian | mob | 102111 | 43-47 | 17 |
| spectral turnkey | mob | 102009 | 47-47 | 16 |
| skeletal warlord | mob | 102026 | 40-44 | 13 |
| skeletal scryer | mob | 102047 | 47-47 | 12 |
| spectral protector | mob | 102109, 102135 | 45-50 | 11 |
| a drolvarg captain | mob | 102000 | 48-48 | 10 |
| undead jailer | mob | 102005 | 50-52 | 10 |
| skeletal caretaker | mob | 102121 | 49-49 | 9 |
| spectral knight | mob | 102067, 102125 | 48-52 | 6 |
| skeletal berserker | mob | 102120 | 48-48 | 6 |
| a cursed hand | mob | 102022 | 44-48 | 5 |
| a construct | mob | 102117 | 47-51 | 5 |
| a Drolvarg warlord | mob | 102001 | 50-54 | 4 |
| skeletal watcher | mob | 102006, 102007 | 45-50 | 4 |
| skeletal captain | mob | 102008 | 47-47 | 4 |
| a drolvarg bodyguard | mob | 102020 | 48-52 | 4 |
| skeletal lookout | mob | 102095, 102131 | 41-46 | 4 |
| caller of Sathir | mob | 102018 | 46-48 | 2 |
| a drolvarg pawbuster | mob | 102004 | 51-51 | 1 |
| skeletal protector | mob | 102013, 102014 | 41-46 | 1 |
| a human skeleton | mob | 102016 | 39-43 | 1 |
| decayed kylong Iksar | mob | 102088 | 46-50 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a Drolvarg warlord | 50-54 | stationaryPlaceholder | g102020: 338362, 338363, 338365 | a drolvarg bodyguard 85 | 15 | 0.33 | 1558 | - | partly corroborated, low |
| a Drolvarg warlord | 50-54 | stationaryPlaceholder | g223362: 338364 | a drolvarg pawbuster 5, a drolvarg bodyguard 80 | 15 | 0.11 | 1558 | - | partly corroborated, low |
| Verix Kyloxs remains | 52-52 | stationaryPlaceholder | g102088: 338323 | decayed kylong Iksar 90 | 10 | 0.07 | 1558 | - | partly corroborated, low |
| a drolvarg pawbuster | 51-51 | stationaryPlaceholder | g223362: 338364 | a Drolvarg warlord 15, a drolvarg bodyguard 80 | 5 | 0.04 | 1558 | - | partly corroborated, low |
| skeletal captain | 47-47 | stationaryPlaceholder | g102095: 338397, 338398, 338399 and 1 more | skeletal watcher 22, skeletal watcher 22, skeletal lookout 23, skeletal lookout 23 | 10 | 0.29 | 1558 | - | partly corroborated, low |
| Venril Sathir | 55-55 | fixed | g223384: 368294 |  | 100 | 0.74 | 259200 ± 21600 | - | partly corroborated, low |
| Construct of Sathir | 52-52 | stationaryPlaceholder | g223372: 338386, 338393, 338394 and 1 more | a cursed hand 60, a construct 30 | 10 | 0.29 | 1558 | - | partly corroborated, low |
| Knight of Sathir | 51-51 | stationaryPlaceholder | g223376: 338312 | skeletal protector 23, skeletal protector 23, spectral protector 22, spectral protector 22 | 10 | 0.07 | 1558 | - | partly corroborated, low |
| Knight of Sathir | 51-51 | stationaryPlaceholder | g223374: 338380, 338381, 338382 and 3 more | spectral knight 26, spectral protector 18, spectral knight 23, spectral protector 18 | 15 | 0.66 | 1558 | - | partly corroborated, low |
| skeletal protector | 41-46 | stationaryPlaceholder | g223376: 338312 | Knight of Sathir 10, spectral protector 22, spectral protector 22 | 46 | 0.34 | 1558 | - | emulator data only, low |
| Hangnail | 50-50 | stationaryPlaceholder | g223377: 338395 | a cursed hand 60, a construct 25 | 15 | 0.11 | 1558 | - | partly corroborated, low |
| a human skeleton | 39-43 | stationaryPlaceholder | g102026: 338286 | a drolvarg sentry 30, skeletal warlord 10, skeletal guardian 20, skeletal guardian 20 | 20 | 0.15 | 1558 | - | partly corroborated, low |
| sentry of Sathir | 45-48 | stationaryPlaceholder | g223382: 338307, 338414, 338415 and 2 more | a drolvarg sentry 55, skeletal guardian 30 | 15 | 0.55 | 1558 | - | partly corroborated, low |
| caller of Sathir | 46-48 | roamingPlaceholder | g223385: 338299 | spectral curate 20, a drolvarg sentry 10, spectral caller 20, skeletal guardian 10, a drolvarg sentry 10, skeletal guardian 10 | 20 | 0.15 | 1558 | 14 | partly corroborated, low |
| caller of Sathir | 46-48 | roamingPlaceholder | g223383: 338319 | spectral curate 45, spectral caller 40 | 15 | 0.11 | 1558 | 6 | partly corroborated, low |
| Venril Sathirs remains | 50-50 | fixed (later era) | g102099: 338334 |  | 100 | 0 | 95000 | 9 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: karnor/Spirit_of_Venril_Sathir.lua:17 | Venril Sathir (102021) | ?, ?, ? | 0 |
| takp-quests: karnor/Venril_Sathirs_remains.lua:18 | Spirit of Venril Sathir (102019) | ?, ?, ? | 0 |
| peq-quests: karnor/Spirit_of_Venril_Sathir.pl:27 | unresolved (102126) | ?, ?, ? | 0 |
| peq-quests: karnor/Venril_Sathirs_remains.pl:23 | decayed soldier (102123) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | patrol | reverses at each end | 94 | 246 | none | 1 |
| 5 | patrol | reverses at each end | 27 | 185 | none | 1 |
| 3 | patrol | reverses at each end | 31 | 159 | none | 1 |
| 4 | patrol | reverses at each end | 19 | 183 | none | 1 |
| 2 | patrol | reverses at each end | 37 | 191 | none | 1 |
| 14 | patrol | reverses at each end | 49 | 217 | none | 1 |
| 6 | patrol | reverses at each end | 43 | 164 | none | 1 |
| 7 | patrol | reverses at each end | 73 | 174 | none | 1 |
| 8 | patrol | reverses at each end | 61 | 141 | none | 1 |
| 13 | patrol | reverses at each end | 52 | 210 | none | 1 |
| 22 | patrol | reverses at each end | 9 | 70 | 8, 9 | 1 |
| 16 | patrol | reverses at each end | 28 | 254 | 1, 4, 6, 23 | 1 |
| 11 | patrol | reverses at each end | 50 | 208 | none | 1 |
| 23 | circular | after the last waypoint it goes to the first | 15 | 187 | 11 | 1 |
| 12 | patrol | reverses at each end | 40 | 178 | none | 1 |
| 15 | patrol | reverses at each end | 55 | 267 | 2, 9, 27, 31 | 1 |
| 17 | patrol | reverses at each end | 26 | 178 | 13, 16 | 1 |
| 20 | patrol | reverses at each end | 10 | 111 | none | 1 |
| 21 | patrol | reverses at each end | 42 | 271 | 20, 21, 22, 23, 24, 25, 26, 27 and 15 more | 1 |
| 9 | patrol | reverses at each end | 14 | 35 | none | 1 |
| 19 | patrol | reverses at each end | 25 | 220 | 21, 22, 23, 24, 25 | 1 |
| 18 | patrol | reverses at each end | 21 | 290 | 20, 21 | 1 |

## Problems found

weightSum 22, duplicatePoint 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
