# Clan Runnyeye (`runnyeye`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Era: opened 1999-03-16 (medium confidence). Later revamp reported, date unconfirmed. TAKP splits points by expansion.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 349 | 151 |
| Path grids | 74 (3252 waypoints) | 42 |
| Same place within 5 units | 134 | |
| Groups with several entries | 16 of 64 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 173 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 201, guard 95, invisibleTrigger 35, questNpc 7, merchant 4, animal 4, banker 2, named 1.

Respawn seconds in TAKP: 1200 (303), 600 (14), 2400 (11), 14400 ± 1800 (7), 1800 ± 90 (5), 600 ± 30 (4), 3600 ± 180 (3), 60 (1), 7200 ± 900 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 349 of 349 TAKP points. The next best convention supports 153. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

12 points are in water, 349 have geometry overhead, and 349 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/runnyeye.html) (text 05/31/01, map 06/05/01). Listed types with no name match in either database: Sporelings. Listed notable NPCs with no match: none.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Runnyeye_Citadel) zone page timer: 22:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 22:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| a goblin bartender | 11117 | 14-18 | 76, 93, -128 | - |
| a goblin merchant | 11135 | 14-18 | 60, 139, -128; 8, 130, -128; 90, 83, -128 | - |
| a goblin banker | 11144 | 14-18 | 14, 84, -128; 13, 58, -128 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| goblin elite guard | 11001 | 18-20 | 96, -58, -128; 108, -47, -128; 118, -60, -128 and 11 more | 43 |
| dazed goblin guard | 11011 | 20-22 | 187, 65, -44; 179, 59, -42; 141, 85, -44 and 31 more | 58, 56, 57, 55 |
| goblin elite guard | 11021 | 16-18 | 108, -47, -128; 118, -60, -128; 79, -117, -127 and 8 more | - |
| a goblin guard | 11022 | 8-10 | -146, -127, -129; -129, -150, -129; -93, -98, -129 and 7 more | 69, 70 |
| a goblin guard | 11023 | 16-18 | 39, -168, -128; 63, -157, -128; 63, -138, -128 and 34 more | 53, 52, 51, 49 |
| a goblin guard | 11024 | 14-16 | 39, -168, -128; 63, -157, -128; 63, -138, -128 and 34 more | 53, 52, 51, 49 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Lord Pickclaw | 11017 | 32 | -207, -90, -126; -41, -175, -126; 164, -91, -126 and 4 more | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a goblin | mob | 11032, 11033, 11034 | 4-10 | 47 |
| a goblin worker | mob | 11002, 11003 | 4-8 | 42 |
| a goblin wizard | mob | 11025 | 9-11 | 34 |
| dazed goblin shaman | mob | 11013 | 18-22 | 33 |
| a goblin overseer | mob | 11029, 11030 | 4-11 | 24 |
| a Pickclaw Destroyer | mob | 11085 | 19-23 | 11 |
| a Pickclaw Foeslicer | mob | 11010 | 17-21 | 10 |
| a Pickclaw Foechopper | mob | 11020 | 18-22 | 10 |
| a Pickclaw Foeseeker | mob | 11052 | 20-24 | 10 |
| a Sporali Defender | mob | 11019 | 19-23 | 8 |
| a Runnyeye conscript | mob | 11028 | 4-8 | 8 |
| a goblin shaman | mob | 11026, 11027 | 9-13 | 7 |
| a Pickclaw Ambushbaiter | mob | 11049 | 16-20 | 7 |
| a sludge guppy | mob | 11172 | 13-17 | 7 |
| dazed goblin miner | mob | 11012 | 17-20 | 6 |
| a Pickclaw Zekspeaker | mob | 11096 | 19-23 | 6 |
| a Sporali Scavenger | mob | 11128 | 17-21 | 6 |
| a Pickclaw Bladestopper | mob | 11063 | 12-16 | 5 |
| a Pickclaw Fleshburner | mob | 11069 | 16-20 | 5 |
| a goblin peon | mob | 11090 | 6-9 | 5 |
| a giant snake | animal | 11016 | 7-9 | 4 |
| a Sporali gatherer | mob | 11064 | 16-20 | 4 |
| a Pickclaw Arroweater | mob | 11078 | 14-18 | 4 |
| a Sporali Miner | mob | 11106 | 17-21 | 4 |
| a Pickclaw Slayspell | mob | 11007 | 21-25 | 3 |
| an evil eye | mob | 11009 | 27-31 | 2 |
| a goblin scavenger | mob | 11042 | 7-10 | 2 |
| a Pickclaw bonemender | mob | 11043 | 14-18 | 2 |
| a Pickclaw Thoughtshaper | mob | 11056 | 10-14 | 2 |
| a Sporali worker | mob | 11061 | 17-21 | 2 |
| an ooze crawler | mob | 11082 | 23-23 | 2 |
| an Evil Eye prisoner | mob | 11100 | 27-29 | 2 |
| a goblin trainee | mob | 11137 | 7-10 | 2 |
| a goblin warlord | mob | 11005 | 22-24 | 1 |
| dazed goblin knight | mob | 11006 | 22-24 | 1 |
| the Goblin King | mob | 11008 | 24-26 | 1 |
| a gelatinous cube | mob | 11014 | 20-20 | 1 |
| a goblin captain | mob | 11018 | 20-20 | 1 |
| a slime elemental | mob | 11031 | 23-27 | 1 |
| a Pickclaw Crusader | mob | 11037 | 22-22 | 1 |
| goblin janitor | mob | 11044 | 6-8 | 1 |
| a mimic | mob | 11072 | 1-1 | 1 |
| a goblin neophyte | mob | 11095 | 10-13 | 1 |
| a Pickclaw mindripper | mob | 11113 | 15-19 | 1 |
| a goblin runt | mob | 11121 | 8-11 | 1 |
| a Pickclaw veteran | mob | 11131 | 20-24 | 1 |
| a Runnyeye Trustee | mob | 11134 | 8-12 | 1 |
| a Runnyeye Conscript | mob | 11174 | 4-8 | 1 |

## Do not render

You are (11148, race 127, body type 67), a slime mold (11150, race 127, body type 66), The constant (11152, race 127, body type 67), a pile of mold (11154, race 127, body type 67), a sporelit (11155, race 127, body type 66), a herald of mischief (11157, race 127, body type 66), If the (11158, race 127, body type 67), Perhaps (11160, race 127, body type 67), You feel (11161, race 127, body type 67), Thoughts (11163, race 127, body type 67), Progressing (11175, race 127, body type 67), A sharp rock (11176, race 127, body type 67).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| goblin elite guard | 16-20 | roamingPlaceholder | g448186: 11448894 | a goblin captain 25 | 75 | 0.43 | 1200 | 43 | emulator data only, low |
| goblin elite guard | 16-20 | fixed | g448185: 11448895, 11448896, 11448898 and 8 more |  | 100 | 6.25 | 1200 | - | emulator data only, low |
| goblin elite guard | 16-20 | stationaryPlaceholder | g448187: 11448897 | the Goblin King 20 | 80 | 0.45 | 1200 | - | emulator data only, low |
| goblin elite guard | 16-20 | stationaryPlaceholder | g448188: 11448902 | a goblin warlord 20 | 80 | 0.45 | 1200 | - | emulator data only, low |
| Borxx | 24-24 | roamingPlaceholder | g448183: 11448884 | a goblin worker 98 | 2 | 0.01 | 60 | 44 | emulator data only, low |
| a goblin warlord | 22-24 | stationaryPlaceholder | g448188: 11448902 | goblin elite guard 80 | 20 | 0.11 | 1200 | - | emulator data only, low |
| dazed goblin knight | 22-24 | stationaryPlaceholder | g448192: 11448951 | dazed goblin guard 80 | 20 | 0.11 | 1200 | - | emulator data only, low |
| a Pickclaw Slayspell | 21-25 | fixed (later era) | g11007: 348770, 348798 |  | 100 | 0 | 1200 | - | emulator data only, low |
| a Pickclaw Slayspell | 21-25 | stationaryPlaceholder (later era) | g11131: 348787 | a Pickclaw Foeslicer 23, a Pickclaw Foeseeker 23, a Pickclaw Zekspeaker 23, a Pickclaw veteran 8 | 23 | 0 | 1200 | - | emulator data only, low |
| the Goblin King | 24-26 | stationaryPlaceholder | g448187: 11448897 | goblin elite guard 80 | 20 | 0.11 | 1200 | - | emulator data only, low |
| dazed goblin guard | 20-22 | roamingPlaceholder | g448190: 11448907, 11448908, 11448909 and 30 more | dazed goblin shaman 50 | 50 | 9.38 | 1200 | 58, 56, 57, 55, 54 | emulator data only, low |
| dazed goblin guard | 20-22 | stationaryPlaceholder | g448192: 11448951 | dazed goblin knight 20 | 80 | 0.45 | 1200 | - | emulator data only, low |
| Battlelord Paluk | 28-28 | stationaryPlaceholder (later era) | g11085: 348692, 348693, 348694 and 8 more | a Pickclaw Destroyer 90, Battlewizard Unak 5 | 5 | 0 | 2400 | - | emulator data only, low |
| Lord Pickclaw | 32-32 | fixed (later era) | g222341: 368028, 368125, 368126 and 4 more |  | 100 | 0 | 14400 ± 1800 | - | partly corroborated, low |
| a goblin captain | 20-20 | roamingPlaceholder | g448186: 11448894 | goblin elite guard 75 | 25 | 0.14 | 1200 | 43 | emulator data only, low |
| a Pickclaw Crusader | 22-22 | stationaryPlaceholder (later era) | g11037: 348760 | a Pickclaw Bladestopper 45, a Pickclaw Fleshburner 45 | 10 | 0 | 1200 | - | emulator data only, low |
| Sludge Dankmire | 25-25 | fixed (later era) | g11067: 348731 |  | 100 | 0 | 7200 ± 900 | - | partly corroborated, low |
| Battlewizard Unak | 30-30 | stationaryPlaceholder (later era) | g11085: 348692, 348693, 348694 and 8 more | Battlelord Paluk 5, a Pickclaw Destroyer 90 | 5 | 0 | 2400 | - | emulator data only, low |
| The Sporali Moldmaster | 25-25 | roamingPlaceholder (later era) | g11124: 348726, 348856, 348861 | a Sporali Defender 95 | 5 | 0 | 3600 ± 180 | 28 | partly corroborated, low |
| a Pickclaw veteran | 20-24 | stationaryPlaceholder (later era) | g11131: 348787 | a Pickclaw Slayspell 23, a Pickclaw Foeslicer 23, a Pickclaw Foeseeker 23, a Pickclaw Zekspeaker 23 | 8 | 0 | 1200 | - | emulator data only, low |
| a Runnyeye Trustee | 8-12 | roamingPlaceholder (later era) | g11134: 348716 | a Runnyeye Conscript 50 | 50 | 0 | 1200 | 4 | emulator data only, low |
| a Runnyeye Conscript | 4-8 | roamingPlaceholder (later era) | g11134: 348716 | a Runnyeye Trustee 50 | 50 | 0 | 1200 | 4 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: runnyeye/#The_Sporali_Moldmaster.lua:2 | a sporeling (11000) | ?, ?, ? | 0 |
| takp-quests: runnyeye/a_pile_of_mold.lua:10 | a sporeling (11000) | ?, ?, ? | 0 |
| peq-quests: runnyeye/#The_Sporali_Moldmaster.lua:8 | unresolved (11164) | ?, ?, ? | 0 |
| peq-quests: runnyeye/a_pile_of_mold.lua:6 | unresolved (11164) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 4 | oneWayRepop | despawns at the end and starts its respawn timer | 206 | 112 | none | 1 |
| 2 | patrol | reverses at each end | 25 | 91 | none | 1 |
| 32 | circular | after the last waypoint it goes to the first | 17 | 109 | none | 1 |
| 31 | circular | after the last waypoint it goes to the first | 20 | 51 | none | 1 |
| 30 | circular | after the last waypoint it goes to the first | 21 | 92 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 222 | 110 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 32 | 94 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 14 | 92 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 35 | 101 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 64 | 110 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 53 | 99 | none | 1 |
| 12 | patrol | reverses at each end | 21 | 105 | none | 1 |
| 11 | patrol | reverses at each end | 28 | 112 | none | 1 |
| 18 | patrol | reverses at each end | 35 | 167 | none | 1 |
| 24 | circular | after the last waypoint it goes to the first | 75 | 122 | none | 1 |
| 26 | patrol | reverses at each end | 112 | 131 | none | 1 |
| 19 | patrol | reverses at each end | 63 | 166 | none | 1 |
| 16 | circular | after the last waypoint it goes to the first | 32 | 62 | none | 1 |
| 17 | patrol | reverses at each end | 79 | 63 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 16 | 72 | none | 1 |
| 38 | patrol | reverses at each end | 16 | 42 | none | 1 |
| 42 | patrol | reverses at each end | 17 | 72 | none | 1 |
| 41 | patrol | reverses at each end | 14 | 56 | none | 1 |
| 40 | patrol | reverses at each end | 16 | 51 | none | 1 |
| 39 | patrol | reverses at each end | 8 | 48 | none | 1 |
| 23 | patrol | reverses at each end | 11 | 116 | none | 1 |
| 21 | circular | after the last waypoint it goes to the first | 22 | 142 | none | 1 |
| 22 | patrol | reverses at each end | 12 | 76 | none | 1 |
| 20 | circular | after the last waypoint it goes to the first | 29 | 153 | none | 1 |
| 5 | patrol | reverses at each end | 31 | 84 | none | 1 |
| 3 | patrol | reverses at each end | 29 | 100 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 65 | 102 | none | 1 |
| 6 | patrol | reverses at each end | 98 | 124 | none | 1 |
| 25 | patrol | reverses at each end | 181 | 110 | none | 1 |
| 33 | circular | after the last waypoint it goes to the first | 46 | 90 | none | 1 |
| 35 | patrol | reverses at each end | 19 | 51 | none | 1 |
| 36 | circular | after the last waypoint it goes to the first | 135 | 112 | none | 1 |
| 34 | patrol | reverses at each end | 10 | 54 | none | 1 |
| 37 | circular | after the last waypoint it goes to the first | 40 | 91 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 91 | 84 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 67 | 94 | none | 1 |
| 28 | patrol | reverses at each end | 68 | 65 | none | 1 |
| 44 | oneWayRepop | despawns at the end and starts its respawn timer | 311 | 123 | none | 1 |
| 43 | patrol | reverses at each end | 11 | 87 | none | 1 |
| 58 | circular | after the last waypoint it goes to the first | 36 | 46 | none | 1 |
| 56 | circular | after the last waypoint it goes to the first | 30 | 48 | none | 1 |
| 57 | circular | after the last waypoint it goes to the first | 35 | 66 | none | 1 |
| 55 | circular | after the last waypoint it goes to the first | 24 | 51 | none | 1 |
| 54 | circular | after the last waypoint it goes to the first | 20 | 109 | none | 1 |
| 64 | patrol | reverses at each end | 20 | 62 | none | 1 |
| 63 | circular | after the last waypoint it goes to the first | 26 | 49 | none | 1 |
| 61 | circular | after the last waypoint it goes to the first | 18 | 63 | none | 1 |
| 53 | circular | after the last waypoint it goes to the first | 37 | 100 | none | 1 |
| 52 | patrol | reverses at each end | 11 | 140 | none | 1 |
| 51 | patrol | reverses at each end | 25 | 133 | none | 1 |
| 49 | patrol | reverses at each end | 19 | 75 | none | 1 |
| 48 | circular | after the last waypoint it goes to the first | 36 | 85 | none | 2 |
| 50 | patrol | reverses at each end | 25 | 64 | none | 1 |
| 59 | patrol | reverses at each end | 17 | 33 | none | 1 |
| 60 | circular | after the last waypoint it goes to the first | 37 | 59 | none | 1 |
| 62 | circular | after the last waypoint it goes to the first | 28 | 57 | none | 1 |
| 65 | patrol | reverses at each end | 17 | 64 | none | 1 |
| 66 | patrol | reverses at each end | 14 | 65 | none | 1 |
| 67 | circular | after the last waypoint it goes to the first | 29 | 124 | none | 1 |
| 69 | circular | after the last waypoint it goes to the first | 13 | 46 | none | 1 |
| 68 | circular | after the last waypoint it goes to the first | 51 | 115 | none | 1 |
| 70 | circular | after the last waypoint it goes to the first | 23 | 38 | none | 1 |
| 71 | circular | after the last waypoint it goes to the first | 17 | 72 | none | 1 |
| 72 | circular | after the last waypoint it goes to the first | 22 | 34 | none | 1 |
| 73 | circular | after the last waypoint it goes to the first | 26 | 48 | none | 1 |
| 74 | circular | after the last waypoint it goes to the first | 14 | 38 | none | 1 |
| 75 | circular | after the last waypoint it goes to the first | 15 | 57 | none | 1 |
| 76 | circular | after the last waypoint it goes to the first | 24 | 61 | none | 1 |
| 77 | circular | after the last waypoint it goes to the first | 26 | 102 | none | 1 |

## Problems found

duplicatePoint 2. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
