# Castle Mistmoore (`mistmoore`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 163 | 173 |
| Path grids | 17 (516 waypoints) | 8 |
| Same place within 5 units | 141 | |
| Groups with several entries | 33 of 48 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 9 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 125, pet 26, guard 4, animal 4, questNpc 2, named 1, invisibleTrigger 1.

Respawn seconds in TAKP: 1400 (158), 2800 (2), 14400 (2), 389 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 162 of 163 TAKP points. The next best convention supports 51. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 108 have geometry overhead, and 108 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/mistmoore) (original date not shown, page edited by its current maintainer Aug 26th, 2020, so it is not firm period evidence). Listed types with no name match in either database: none. Listed notable NPCs with no match: Mayong Mistmoore.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Castle_Mistmoore) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 22:00, vampires reset at 6 AM and 8 PM, and warns that it is unreliable. TAKP's most common timer is 1400 s.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| a Mistmoore guard | 59017 | 15-17 | -190, 92, -155 | - |
| a glyphed guard | 59077 | 25-27 | 237, 222, -277; 192, 389, -235; -15, 458, -235 and 4 more | 16 |
| a glyphed guard | 59118 | 25-27 | 237, 222, -277; 192, 389, -235; -15, 458, -235 and 4 more | 16 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Black Dire | 59129 | 45 | 90, -165, -221 | - |
| Ssynthi | 59154 | 24-26 | -60, 373, -234 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a will sapper | mob | 59106, 59170, 59171 | 29-31 | 60 |
| a deathly herald | mob | 59012, 59167 | 31-33 | 59 |
| a deathly usher | mob | 59002, 59169 | 29-31 | 58 |
| a dark ritualist | mob | 59091, 59168 | 33-35 | 57 |
| a will pillager | mob | 59141 | 31-33 | 57 |
| a soul seductress | mob | 59095, 59166 | 31-33 | 56 |
| a dark sacrificer | mob | 59090, 59173 | 31-33 | 54 |
| a thought corruptor | mob | 59149, 59172 | 31-33 | 53 |
| a deathly harbinger | mob | 59122 | 33-35 | 52 |
| a shadowy scribe | mob | 59022 | 31-33 | 50 |
| a dark offerer | mob | 59005 | 29-31 | 49 |
| a soul inveigling | mob | 59060 | 33-35 | 49 |
| a shadowy sage | mob | 59120 | 33-35 | 48 |
| a soul temptress | mob | 59137 | 29-31 | 48 |
| a shadowy scrivener | mob | 59007 | 29-31 | 47 |
| a thought defiler | mob | 59104 | 33-35 | 47 |
| a will ravisher | mob | 59108 | 33-35 | 47 |
| a thought spoiler | mob | 59131 | 29-31 | 47 |
| an initiate familiar | pet | 59000, 59003, 59004, 59132 | 21-23 | 25 |
| a pledge familiar | pet | 59001, 59074 | 19-21 | 25 |
| a ghoulish ancille | mob | 59051 | 29-31 | 15 |
| a vampiric ancille | mob | 59065 | 33-35 | 15 |
| a ghastish ancille | mob | 59068 | 31-33 | 15 |
| a glyphed ghoul | mob | 59133 | 27-27 | 15 |
| a wightish ancille | mob | 59050 | 29-31 | 14 |
| a spectral ancille | mob | 59053 | 31-32 | 14 |
| a spiritish ancille | mob | 59114 | 29-31 | 14 |
| a ghostly ancille | mob | 59126 | 33-35 | 14 |
| a wraithish ancille | mob | 59181 | 31-33 | 14 |
| a glyphed familiar | pet | 59006, 59138 | 23-25 | 12 |
| a leering gargoyle | mob | 59057 | 34-36 | 12 |
| a flouting gargoyle | mob | 59080 | 31-33 | 12 |
| a glyphed sentry | mob | 59098, 59177 | 27-29 | 7 |
| a werewolf | mob | 59111, 59182 | 27-32 | 5 |
| a glyphed aegis | mob | 59044, 59165 | 29-31 | 4 |
| a blood wolf | animal | 59066 | 38-38 | 4 |
| a glyphed custodian | mob | 59163 | 27-29 | 4 |
| a gypsy musician | mob | 59015 | 29-31 | 3 |
| a jeering gargoyle | mob | 59063 | 28-30 | 3 |
| an imp familiar | pet | 59153 | 29-29 | 3 |
| a grinning gargoyle | mob | 59033 | 22-24 | 2 |
| an ancille cook | mob | 59088 | 35-37 | 2 |
| a sneering gargoyle | mob | 59121 | 25-27 | 2 |
| a glyphed warder | mob | 59139, 59178 | 25-27 | 2 |
| a dark librarian | mob | 59008 | 32-33 | 1 |
| a vampire oracle | mob | 59009 | 32-32 | 1 |
| a vampire noble | mob | 59010 | 31-33 | 1 |
| an avenging caitiff | mob | 59020 | 30-30 | 1 |
| a fallen noble | mob | 59040 | 28-28 | 1 |
| a dark elf noble | mob | 59046 | 31-33 | 1 |
| an advisor | mob | 59055 | 35-35 | 1 |
| a gypsy ambassador | mob | 59092 | 29-31 | 1 |
| a cloaked dhampyre | mob | 59102 | 33-33 | 1 |
| a negotiator | mob | 59117 | 31-33 | 1 |
| a dark ass`t librarian | mob | 59130 | 32-32 | 1 |
| a gypsy dancer | mob | 59144 | 24-26 | 1 |
| a hemo enologist | mob | 59147 | 31-33 | 1 |

## Do not render

fountpush (59174, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a dark librarian | 32-33 | stationaryPlaceholder (later era) | g223456: 340961 | a deathly usher 25, a deathly herald 25, a deathly harbinger 25 | 25 | 0 | 1400 | - | emulator data only, low |
| a vampire oracle | 32-32 | stationaryPlaceholder | g59117: 340981 | a negotiator 100 | 1-4h: 100; 5-18h: 0; 19-24h: 100 |  | 1400 | - | emulator data only, low |
| a vampire noble | 31-33 | stationaryPlaceholder | g59046: 340972 | a dark elf noble 100 | 1-4h: 100; 5-18h: 0; 19-24h: 100 |  | 1400 | - | emulator data only, low |
| a gypsy musician | 29-31 | stationaryPlaceholder | g59015: 340953, 340968 | a werewolf 100 | 1-4h: 0; 5-18h: 100; 19-24h: 0 |  | 1400 | - | emulator data only, low |
| a gypsy musician | 29-31 | stationaryPlaceholder | g222151: 340954 | a werewolf 85, Mynthi Davissi 15, a werewolf 15 | 1-4h: 0; 5-18h: 85; 19-24h: 0 |  | 1400 | - | emulator data only, low |
| a Mistmoore guard | 15-17 | stationaryPlaceholder | g59017: 340931 | Xicotl 15 | 85 | 0.55 | 1400 | - | emulator data only, low |
| an avenging caitiff | 30-30 | roamingPlaceholder | g59141: 341006 | a deathly usher 25, a deathly herald 20, a dark sacrificer 20, a dark ritualist 20, a soul seductress 20, a will sapper 25 and 2 more | 15 | 0.1 | 1400 | 10 | emulator data only, low |
| Dark Huntress | 36-39 | stationaryPlaceholder (later era) | g59095: 341026, 341028 | a deathly usher 12, a dark offerer 12, a deathly herald 12, a dark ritualist 13, a soul seductress 13, a will sapper 13 and 1 more | 1-4h: 23.53; 5-18h: 0; 19-24h: 23.53 |  | 1400 | - | emulator data only, low |
| a fallen noble | 28-28 | stationaryPlaceholder | g222148: 340940 | a deathly usher 16, a deathly herald 16, a soul seductress 17, a will sapper 17, a will pillager 17 | 1-4h: 0; 5-18h: 34.69; 19-24h: 0 |  | 1400 | - | emulator data only, low |
| a dark elf noble | 31-33 | stationaryPlaceholder | g59046: 340972 | a vampire noble 100 | 1-4h: 0; 5-18h: 100; 19-24h: 0 |  | 1400 | - | emulator data only, low |
| Enynti | 25-27 | fixed | g59064: 341070 |  | 100 | 0.65 | 1400 | - | emulator data only, low |
| a glyphed guard | 25-27 | stationaryPlaceholder | g222649: 341049, 341054 | a glyphed sentry 20, a glyphed custodian 20, a glyphed sentry 20 | 40 | 0.52 | 1400 | - | emulator data only, low |
| a glyphed guard | 25-27 | fixed | g59118: 341050 |  | 100 | 0.65 | 1400 | 16 | emulator data only, low |
| a glyphed guard | 25-27 | stationaryPlaceholder | g59098: 341052 | a glyphed aegis 16, a glyphed sentry 17, a glyphed aegis 17, a glyphed sentry 17 | 33 | 0.21 | 1400 | - | emulator data only, low |
| a glyphed guard | 25-27 | stationaryPlaceholder | g222648: 341053 | a glyphed aegis 12, a glyphed sentry 12, an imp familiar 13, a glyphed custodian 13, a glyphed aegis 13, a glyphed sentry 13 | 24 | 0.16 | 1400 | - | emulator data only, low |
| a glyphed guard | 25-27 | stationaryPlaceholder | g59044: 341055 | a glyphed aegis 11, a glyphed sentry 11, a glyphed warder 11, an imp familiar 11, a glyphed aegis 11, a glyphed sentry 11 and 1 more | 22 | 0.14 | 1400 | - | emulator data only, low |
| a glyphed guard | 25-27 | stationaryPlaceholder | g222150: 341056 | a glyphed aegis 12, a glyphed sentry 12, a glyphed warder 13, a glyphed aegis 13, a glyphed sentry 13, a glyphed warder 13 | 24 | 0.16 | 1400 | - | emulator data only, low |
| Lasna Cheroon | 36-36 | stationaryPlaceholder | g222365: 340986 | a shadowy scribe 17, a dark sacrificer 24, a dark ritualist 24, a soul seductress 24, a will sapper 24, a deathly harbinger 20 and 2 more | 15 | 0.1 | 1400 | - | emulator data only, low |
| a gypsy ambassador | 29-31 | stationaryPlaceholder | g59092: 340952 | a werewolf 100 | 1-4h: 0; 5-18h: 100; 19-24h: 0 |  | 1400 | - | emulator data only, low |
| a cloaked dhampyre | 33-33 | stationaryPlaceholder | g222364: 340944 | a deathly usher 25, a deathly herald 20, a soul inveigling 25, a dark sacrificer 20, a dark ritualist 20, a soul seductress 20 and 2 more | 15 | 0.1 | 1400 | - | emulator data only, low |
| Maid Issis | 34-34 | stationaryPlaceholder | g59115: 340966 | a deathly herald 40, a will sapper 40, a shadowy sage 45, a will pillager 45 | 15 | 0.1 | 1400 | - | emulator data only, low |
| Butler Syncall | 32-32 | stationaryPlaceholder | g59116: 340941 | a deathly usher 40, a deathly herald 45, a will sapper 40, a will pillager 45 | 15 | 0.1 | 1400 | - | emulator data only, low |
| a negotiator | 31-33 | stationaryPlaceholder | g59117: 340981 | a vampire oracle 100 | 1-4h: 0; 5-18h: 100; 19-24h: 0 |  | 1400 | - | emulator data only, low |
| Black Dire | 45-45 | fixed (later era) | g223451: 368305 |  | 100 | 0 | 14400 | - | emulator data only, low |
| a dark ass`t librarian | 32-32 | stationaryPlaceholder (later era) | g59130: 340977 | a deathly usher 47, a dark sacrificer 33 | 20 | 0 | 1400 | - | emulator data only, low |
| a glyphed warder | 25-27 | stationaryPlaceholder | g59044: 341055 | a glyphed aegis 11, a glyphed guard 11, a glyphed sentry 11, a glyphed guard 11, an imp familiar 11, a glyphed aegis 11 and 1 more | 23 | 0.15 | 1400 | - | emulator data only, low |
| a glyphed warder | 25-27 | stationaryPlaceholder | g222150: 341056 | a glyphed aegis 12, a glyphed guard 12, a glyphed sentry 12, a glyphed guard 12, a glyphed aegis 13, a glyphed sentry 13 | 26 | 0.17 | 1400 | - | emulator data only, low |
| a gypsy dancer | 24-26 | roamingPlaceholder | g59144: 341027 | a werewolf 100 | 1-4h: 0; 5-18h: 100; 19-24h: 0 |  | 1400 | 17 | emulator data only, low |
| Mynthi Davissi | 32-32 | stationaryPlaceholder | g222151: 340954 | a gypsy musician 85, a werewolf 85, a werewolf 15 | 1-4h: 0; 5-18h: 15; 19-24h: 0 |  | 1400 | - | emulator data only, low |
| Garton Viswin | 37-37 | stationaryPlaceholder | g59151: 340992 | a shadowy scribe 30, a dark ritualist 30, a will sapper 30, a deathly harbinger 25, a will pillager 30, a thought corruptor 25 | 15 | 0.1 | 1400 | - | emulator data only, low |
| Xicotl | 39-41 | stationaryPlaceholder | g59017: 340931 | a Mistmoore guard 85 | 15 | 0.1 | 1400 | - | emulator data only, low |
| Princess Cherista | 35-35 | stationaryPlaceholder | g222384: 340943 | a deathly herald 20, a shadowy scribe 20, a soul inveigling 25, a dark ritualist 20, a will sapper 20, a deathly harbinger 25 and 2 more | 15 | 0.1 | 1400 | - | emulator data only, low |
| a glyphed custodian | 27-29 | fixed | g59163: 341048 |  | 100 | 0.65 | 1400 | 6 | emulator data only, low |
| a glyphed custodian | 27-29 | stationaryPlaceholder | g222649: 341049, 341054 | a glyphed guard 20, a glyphed sentry 20, a glyphed guard 20, a glyphed sentry 20 | 20 | 0.26 | 1400 | - | emulator data only, low |
| a glyphed custodian | 27-29 | stationaryPlaceholder | g222648: 341053 | a glyphed aegis 12, a glyphed guard 12, a glyphed sentry 12, a glyphed guard 12, an imp familiar 13, a glyphed aegis 13 and 1 more | 13 | 0.08 | 1400 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: mistmoore/an_advisor.lua:9 | Black Dire (59129) | -165, 90, -221 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 11 | circular | after the last waypoint it goes to the first | 14 | 39 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 8 | 129 | none | 1 |
| 15 | patrol | reverses at each end | 15 | 96 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 8 | 39 | none | 1 |
| 13 | random | picks any other waypoint | 6 | 33 | none | 1 |
| 10 | patrol | reverses at each end | 25 | 119 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 13 | 126 | none | 1 |
| 17 | patrol | reverses at each end | 3 | 19 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 10 | 77 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 93 | 155 | none | 1 |
| 16 | patrol | reverses at each end | 77 | 115 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 147 | 152 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 4 | 57 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 54 | 150 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 18 | 97 | none | 1 |
| 1 | patrol | reverses at each end | 7 | 142 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 14 | 104 | none | 1 |

## Problems found

floorMismatch 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
