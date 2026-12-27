# West Commonlands (`commons`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 151 | 139 |
| Path grids | 6 (42 waypoints) | 81 |
| Same place within 5 units | 43 | |
| Groups with several entries | 12 of 42 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 9 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 66, mob 58, merchant 13, questNpc 8, named 3, guard 2, invisibleTrigger 1.

Respawn seconds in TAKP: 360 (150), 3600 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 143 of 151 TAKP points. The next best convention supports 75. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

6 points are in water, 12 have geometry overhead, and 151 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/commons) (original date not shown, page edited by its current maintainer Aug 15th, 2020, so it is not firm period evidence). Listed types with no name match in either database: Giant Scarabs, Zombies, Cutthroat Dervish, Will O' Wisps, Large Pihranas. Listed notable NPCs with no match: Dragoon Zytl, named Barbarians, Apprentice I'Kalyn, Captain D'Irth, Evocationist Bir'Jeir, Lieutenant Ixev'a, Lieutenant  N'Xyr, Priestess A'Tzae, Priestess Sha'Har.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/West_Commonlands) zone page timer: 6:40. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:40, and warns that it is unreliable. TAKP's most common timer is 360 s. Notables with no match: Dragoon Zytl, Apprentice I'Kalyn, Captain D'Irth, Evocationist Bir'Jeir, Lieutenant Ixev'a, Lieutenant N'Xyr, Priestess A'Tzae, Priestess Sha'Har.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Slea Pinewhisper | 21053 | 45 | 450, 1384, -51 | - |
| Parus the Strong | 21055 | 45 | -278, 534, -48 | - |
| Sorsha Hobbitfriend | 21059 | 45 | -195, 468, -48 | - |
| Innkeep Seke | 21060 | 45 | -103, 466, -48 | - |
| Innkeep Roster | 21061 | 30 | -148, 452, -48 | - |
| Ruby Boxcrafter | 21062 | 45 | -211, 592, -49 | - |
| Peron ThreadSpinner | 21063 | 45 | -399, 2666, -51 | - |
| Innkeep Redthorn | 21064 | 45 | -400, 2763, -51 | - |
| Innkeep Olissa | 21065 | 30 | -383, 2714, -51 | - |
| Ranon Strongarm | 21066 | 45 | -462, 2827, -48 | - |
| Opal Woodchopper | 21067 | 45 | -514, 2576, -49 | - |
| Maula Fishcatcher | 21068 | 45 | 405, 2409, -47 | - |
| Noresa Sparkle | 21069 | 16 | -700, 267, -51 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Valon | 21109 | 30 | -12, 69, -51 | 1 |
| Guard Colin | 21117 | 30 | 37, 60, -51 | 2 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Kizdean Gix | 21006 | 19 | -161, 262, -52 | 6 |
| Simon Aldicott | 21011 | 65 | 268, 2906, -51 | - |
| Timtok Tonsmith | 21040 | 29 | -165, 493, -52 | - |
| Ranvigoz Tonsmith | 21041 | 29 | -173, 498, -52 | - |
| Jahsohn Aksot | 21043 | 29 | -327, 3277, -21 | 3 |
| Wallin Slyfoot | 21049 | 25 | 5, 3400, -53 | 4 |
| Skipynn Stoneheart | 21056 | 6 | -303, 2773, -62 | - |
| Mojax Hikspin | 21120 | 2 | -306, 2770, -62 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| orc pawn | mob | 21005 | 1-1 | 96 |
| a giant spider | animal | 21010 | 7-9 | 95 |
| a willowisp | mob | 21018 | 9-11 | 76 |
| a skeleton | mob | 21035 | 4-6 | 76 |
| a black bear | animal | 21009 | 3-5 | 68 |
| a young kodiak | mob | 21013 | 9-11 | 68 |
| a rattlesnake | animal | 21044 | 5-7 | 66 |
| a zombie | mob | 21008, 21094 | 6-10 | 59 |
| a hill giant | mob | 21106 | 33-37 | 59 |
| a plains cat | mob | 21016 | 6-10 | 48 |
| a kodiak | mob | 21098 | 14-16 | 32 |
| an asp | animal | 21048 | 7-9 | 31 |
| a darkweed snake | animal | 21052 | 8-10 | 30 |
| a puma | animal | 21027 | 5-7 | 29 |
| a ghoul | mob | 21127 | 13-17 | 29 |
| a large piranha | animal | 21058 | 10-14 | 6 |
| a Dervish Cutthroat | mob | 21080, 21156, 21157, 21158, 21159, 21160, 21161, 21162 | 10-15 | 6 |
| orc centurion | mob | 21097 | 8-10 | 6 |
| a shadowed man | mob | 21000, 21001, 21002, 21033 | 24-26 | 4 |
| a griffin | mob | 21004 | 33-37 | 2 |
| a mist wolf | animal | 21007 | 3-5 | 2 |
| orc apprentice | mob | 21039 | 1-3 | 2 |
| a lesser mummy | mob | 21155 | 10-12 | 2 |
| a Dervish Thug | mob | 21015 | 14-18 | 1 |
| an orc centurion | mob | 21102 | 7-9 | 1 |
| an orc legionnaire | mob | 21107 | 11-15 | 1 |
| a werewolf | mob | 21146 | 18-22 | 1 |
| a nightfall giant | mob | 21163 | 33-37 | 1 |

## Do not render

spider (21137, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Sil Silverstar | 30-30 | stationaryPlaceholder | g21090: 327915 | Shadow Treebright 50 | 50 | 0.35 | 360 | - | emulator data only, low |
| a griffin | 33-37 | roamingPlaceholder | g448172: 11448863, 11448864 | a mist wolf 30, a black bear 20, a young kodiak 15, an asp 15, a kodiak 15 | 5 | 0.07 | 360 | - | emulator data only, low |
| a mist wolf | 3-5 | roamingPlaceholder | g448172: 11448863, 11448864 | a griffin 5, a black bear 20, a young kodiak 15, an asp 15, a kodiak 15 | 30 | 0.42 | 360 | - | emulator data only, low |
| Simon Aldicott | 65-65 | fixed (later era) | g21011: 327998 |  | 100 | 0 | 3600 | - | emulator data only, low |
| a Dervish Thug | 14-18 | stationaryPlaceholder | g222178: 327966 | a Dervish Cutthroat 13, a Dervish Cutthroat 10, a Dervish Cutthroat 10, a Dervish Cutthroat 8, a Dervish Cutthroat 8, a Dervish Cutthroat 7 and 2 more | 13 | 0.09 | 360 | - | emulator data only, low |
| Ceel Moonwhisper | 30-30 | stationaryPlaceholder | g21029: 327916 | Cei Sunjumper 50 | 50 | 0.35 | 360 | - | emulator data only, low |
| orc apprentice | 1-3 | stationaryPlaceholder | g222179: 327940, 327943 | orc centurion 50 | 50 | 0.7 | 360 | - | emulator data only, low |
| Shadow Treebright | 30-30 | stationaryPlaceholder | g21090: 327915 | Sil Silverstar 50 | 50 | 0.35 | 360 | - | emulator data only, low |
| Modren Fishcatcher | 5-7 | fixed | g21095: 327929 |  | 100 | 0.7 | 360 | - | emulator data only, low |
| Cei Sunjumper | 30-30 | stationaryPlaceholder | g21029: 327916 | Ceel Moonwhisper 50 | 50 | 0.35 | 360 | - | emulator data only, low |
| a werewolf | 18-22 | roamingPlaceholder | g222507: 368108 | orc pawn 20, a zombie 5, a plains cat 20, a darkweed snake 20, a zombie 5, a kodiak 20 and 2 more | 1-5h: 12.5; 6-20h: 0; 21-24h: 12.5 |  | 360 | - | emulator data only, low |
| a nightfall giant | 33-37 | roamingPlaceholder (later era) | g222507: 368108 | orc pawn 20, a zombie 5, a plains cat 20, a darkweed snake 20, a zombie 5, a kodiak 20 and 2 more | 1-5h: 20; 6-20h: 0; 21-24h: 20 |  | 360 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: commons/Kizdean_Gix.lua:22 | Dragoon Zytl (21141) | 3036, -706, -39 | 0 |
| takp-quests: commons/Mojax_Hikspin.lua:31 | Duggin Scumber (21136) | 2720, -520, -51 | 8 |
| takp-quests: commons/Simon_Aldicott.lua:16 | a Tortured Revenant (21031) | 2901, 259.7, -51 | 0 |
| peq-quests: commons/Mojax_Hikspin.pl:25 | Duggin Scumber (21136) | 2750, -307, -62 | 0 |
| peq-quests: commons/Simon_Aldicott.pl:17 | a Tortured Revenant (21031) | 2901, 259.7, -51 | 0 |

## Conditions and clock

Condition 1 CommonsNightMobs; Condition 2 CommonsDayMobs. Enable Day: hour 7, sets condition 2 to 1; Disable Day: hour 21, sets condition 2 to 0; Enable Night: hour 21, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | circular | after the last waypoint it goes to the first | 11 | 171 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 10 | 195 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 8 | 1498 | none | 1 |
| 7 | patrol | reverses at each end | 3 | 277 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 6 | 844 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 4 | 1507 | none | 1 |

## Problems found

floorMismatch 2. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
