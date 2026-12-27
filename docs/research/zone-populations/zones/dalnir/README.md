# The Crypt of Dalnir (`dalnir`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 151 | 152 |
| Path grids | 40 (701 waypoints) | 68 |
| Same place within 5 units | 102 | |
| Groups with several entries | 19 of 29 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 1 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 150, invisibleTrigger 1.

Respawn seconds in TAKP: 640 (151). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 149 of 151 TAKP points. The next best convention supports 40. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 149 have geometry overhead, and 151 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/dalnir.html) (text 04/24/02, map 03/03/01). Listed types with no name match in either database: Dwarves, Tier'Dal. Listed notable NPCs with no match: Overseer of Kly.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| gyrating goo | mob | 104006 | 25-27 | 96 |
| smoldering goo | mob | 104032 | 25-29 | 96 |
| a ravenous nibbler | mob | 104031 | 25-29 | 91 |
| a coerced Teir`Dal | mob | 104016, 104048, 104145 | 25-29 | 89 |
| a coerced gnome | mob | 104042, 104139, 104140 | 25-28 | 89 |
| a coerced dwarf | mob | 104045, 104142, 104143 | 25-29 | 89 |
| a coerced iksar | mob | 104059 | 25-29 | 89 |
| a coerced goblin | mob | 104067, 104149 | 25-29 | 89 |
| a coerced Erudite | mob | 104095, 104151 | 25-29 | 89 |
| a coerced Iiksar | mob | 104033 | 26-29 | 88 |
| a coerced Iksar | mob | 104147 | 25-29 | 88 |
| a kly follower | mob | 104003 | 25-29 | 72 |
| a kly evoker | mob | 104137 | 25-29 | 68 |
| a kly cohort | mob | 104063 | 29-32 | 66 |
| a kly believer | mob | 104035 | 29-33 | 62 |
| a kly invoker | mob | 104013 | 29-33 | 58 |
| a kly acolyte | mob | 104055 | 25-29 | 58 |
| a kly imprecator | mob | 104004, 104014, 104015 | 33-33 | 3 |
| lumpy goo | mob | 104000, 104002 | 25-29 | 2 |
| a coerced crusader | mob | 104005 | 25-29 | 2 |
| a coerced penkeeper | mob | 104008 | 28-28 | 2 |
| a coerced channeler | mob | 104001 | 26-29 | 1 |
| an undead blacksmith | mob | 104007 | 25-26 | 1 |
| a spectral crusader | mob | 104009 | 24-24 | 1 |
| a coerced revenant | mob | 104010 | 28-30 | 1 |
| a coerced smith | mob | 104011 | 27-27 | 1 |
| the Kly Overseer | mob | 104012 | 35-35 | 1 |
| an Iksar prisoner | mob | 104053 | 28-28 | 1 |
| a tormented tradesman | mob | 104062 | 26-26 | 1 |

## Do not render

The undead entity (104072, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| lumpy goo | 25-29 | stationaryPlaceholder | g222732: 328303 | gyrating goo 80 | 20 | 0.13 | 640 | - | partly corroborated, low |
| lumpy goo | 25-29 | stationaryPlaceholder | g222733: 328312 | smoldering goo 80 | 20 | 0.13 | 640 | - | partly corroborated, low |
| a coerced channeler | 26-29 | stationaryPlaceholder | g104001: 328258 | a kly follower 5, gyrating goo 5, smoldering goo 5, a kly believer 5, a coerced gnome 5, a coerced dwarf 5 and 4 more | 50 | 0.33 | 640 | - | partly corroborated, low |
| a kly imprecator | 33-33 | stationaryPlaceholder | g222746: 328342 | a kly follower 14, a kly invoker 14, a kly believer 14, a kly acolyte 14, a kly cohort 15, a kly evoker 15 | 14 | 0.09 | 640 | - | partly corroborated, low |
| a kly imprecator | 33-33 | stationaryPlaceholder | g222747: 328406 | a kly follower 16, a kly invoker 16, a kly believer 16, a kly acolyte 16, a kly cohort 15, a kly evoker 16 | 5 | 0.03 | 640 | - | partly corroborated, low |
| a kly imprecator | 33-33 | stationaryPlaceholder | g222735: 328410 | a kly follower 14, a kly invoker 14, a kly believer 14, a kly acolyte 14, a kly cohort 15, a kly evoker 15 | 14 | 0.09 | 640 | - | partly corroborated, low |
| a coerced crusader | 25-29 | roamingPlaceholder | g222736: 328328 | a kly follower 3, gyrating goo 3, a kly invoker 3, a coerced Teir`Dal 4, a ravenous nibbler 4, smoldering goo 4 and 19 more | 3 | 0.02 | 640 | 21 | partly corroborated, low |
| a coerced crusader | 25-29 | roamingPlaceholder | g222742: 328380 | a kly follower 32, a kly invoker 32, a ravenous nibbler 31 | 5 | 0.03 | 640 | 32 | partly corroborated, low |
| an undead blacksmith | 25-26 | stationaryPlaceholder | g222739: 328259 | a kly follower 70, a coerced penkeeper 5 | 26.32 | 0.18 | 640 | - | partly corroborated, low |
| a coerced penkeeper | 28-28 | stationaryPlaceholder (later era) | g222739: 328259 | a kly follower 70, an undead blacksmith 25 | 5 | 0.03 | 640 | - | partly corroborated, low |
| a coerced penkeeper | 28-28 | stationaryPlaceholder (later era) | g222741: 328383 | a kly follower 45, a spectral crusader 20, a coerced revenant 10 | 25 | 0.17 | 640 | - | partly corroborated, low |
| a spectral crusader | 24-24 | stationaryPlaceholder | g222741: 328383 | a kly follower 45, a coerced penkeeper 25, a coerced revenant 10 | 26.67 | 0.18 | 640 | - | partly corroborated, low |
| a coerced revenant | 28-30 | stationaryPlaceholder | g222741: 328383 | a kly follower 45, a coerced penkeeper 25, a spectral crusader 20 | 13.33 | 0.09 | 640 | - | partly corroborated, low |
| The Kly | 40-42 | stationaryPlaceholder | g104086: 328343 | the Kly Overseer 95 | 5 | 0.03 | 640 | - | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: dalnir/a_tormented_tradesman.lua:13 | Haggle Baron Dalnir (104075) | ?, ?, ? | 0 |
| takp-quests: dalnir/a_tormented_tradesman.lua:19 | Haggle Baron Dalnir (104075) | ?, ?, ? | 0 |
| peq-quests: dalnir/a_tormented_tradesman.pl:13 | Haggle Baron Dalnir (104075) | ?, ?, ? | 0 |
| peq-quests: dalnir/a_tormented_tradesman.pl:23 | Haggle Baron Dalnir (104075) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 6 | patrol | reverses at each end | 21 | 135 | none | 1 |
| 2 | patrol | reverses at each end | 70 | 152 | none | 1 |
| 1 | patrol | reverses at each end | 91 | 133 | none | 1 |
| 3 | patrol | reverses at each end | 70 | 88 | none | 1 |
| 7 | patrol | reverses at each end | 16 | 113 | none | 1 |
| 16 | random | picks any other waypoint | 5 | 66 | none | 1 |
| 26 | patrol | reverses at each end | 14 | 55 | none | 1 |
| 28 | patrol | reverses at each end | 16 | 106 | none | 1 |
| 27 | patrol | reverses at each end | 13 | 59 | none | 1 |
| 15 | patrol | reverses at each end | 6 | 133 | none | 1 |
| 9 | patrol | reverses at each end | 8 | 59 | none | 1 |
| 8 | random | picks any other waypoint | 6 | 87 | none | 1 |
| 12 | patrol | reverses at each end | 11 | 70 | none | 1 |
| 14 | patrol | reverses at each end | 8 | 64 | none | 1 |
| 10 | random | picks any other waypoint | 5 | 16 | none | 1 |
| 13 | patrol | reverses at each end | 11 | 62 | none | 1 |
| 11 | random | picks any other waypoint | 6 | 15 | none | 1 |
| 17 | patrol | reverses at each end | 12 | 40 | none | 1 |
| 19 | patrol | reverses at each end | 18 | 31 | none | 1 |
| 5 | patrol | reverses at each end | 9 | 70 | none | 1 |
| 21 | patrol | reverses at each end | 30 | 53 | none | 1 |
| 29 | patrol | reverses at each end | 9 | 45 | none | 1 |
| 24 | random | picks any other waypoint | 13 | 21 | none | 1 |
| 25 | patrol | reverses at each end | 19 | 112 | none | 1 |
| 20 | patrol | reverses at each end | 13 | 69 | none | 1 |
| 23 | patrol | reverses at each end | 23 | 122 | none | 1 |
| 22 | patrol | reverses at each end | 40 | 125 | none | 1 |
| 18 | patrol | reverses at each end | 12 | 17 | none | 1 |
| 30 | patrol | reverses at each end | 6 | 50 | none | 1 |
| 31 | patrol | reverses at each end | 14 | 48 | none | 1 |
| 32 | patrol | reverses at each end | 11 | 75 | none | 1 |
| 33 | patrol | reverses at each end | 14 | 35 | none | 1 |
| 39 | circular | after the last waypoint it goes to the first | 13 | 70 | none | 1 |
| 38 | patrol | reverses at each end | 20 | 86 | none | 1 |
| 37 | patrol | reverses at each end | 16 | 46 | none | 1 |
| 35 | random | picks any other waypoint | 3 | 49 | none | 1 |
| 36 | random | picks any other waypoint | 8 | 213 | 2 | 1 |
| 34 | random | picks any other waypoint | 3 | 51 | none | 1 |
| 4 | patrol | reverses at each end | 10 | 56 | none | 1 |
| 40 | patrol | reverses at each end | 8 | 50 | none | 1 |

## Problems found

weightSum 1, floorMismatch 2. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
