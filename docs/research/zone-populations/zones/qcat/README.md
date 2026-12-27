# Qeynos Aqueduct System (`qcat`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 175 | 152 |
| Path grids | 52 (1507 waypoints) | 71 |
| Same place within 5 units | 94 | |
| Groups with several entries | 25 of 86 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 11 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: animal 90, mob 29, trainer 17, merchant 15, questNpc 10, named 6, invisibleTrigger 6, guard 1, banker 1.

Respawn seconds in TAKP: 270 (96), 1200 (39), 20 (30), 150 (8), 10 (1), 30 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 173 of 175 TAKP points. The next best convention supports 23. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

46 points are in water, 175 have geometry overhead, and 175 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/qeynoscatacombs.html) (text 05/27/01, map 07/24/00). Listed types with no name match in either database: Giant Bats, Septic  Rats, Necromancers, Decaying Sentry, Rotting Sentry. Listed notable NPCs with no match: Drosco.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Qeynos_Aqueducts) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 12:00 Argyn Shieldstan, 24:00 spectres, and warns that it is unreliable. TAKP's most common timer is 270 s. Notables with no match: Drosco.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Fellweni the Kraven | 45048 | 45 | 399, -323, -38 | - |
| Dallisen Xalladyr | 45049 | 45 | 400, -309, -38 | - |
| Vidurlyn Aeminee | 45050 | 45 | 310, -306, -38 | - |
| Gyrna Porrin | 45051 | 45 | 290, -324, -38 | - |
| Banker Javen | 45054 | 40 | 425, -321, -38 | - |
| Senst Ereek | 45055 | 50 | 338, -413, -38 | - |
| Naes Ereek | 45056 | 50 | 338, -428, -38 | - |
| Tessia Sowtsui | 45057 | 50 | 338, -435, -38 | - |
| Leon Ereek | 45058 | 50 | 375, -433, -38 | - |
| Likka Sowtsui | 45059 | 50 | 376, -415, -38 | - |
| Dranot Harbin | 45061 | 30 | 396, -430, -38 | - |
| Kubder Restona | 45062 | 30 | 277, -385, -38 | - |
| Felia Milltorn | 45063 | 30 | 412, -438, -38 | - |
| Pakeg Aspet | 45077 | 41 | 311, -318, -38 | - |
| Jexun Elsorg | 45078 | 38 | 402, -417, -38 | - |
| Gehnon Dejartes | 45079 | 40 | 419, -438, -38 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Commander Kane | 45012 | 61 | 311, -386, -36 | 1 |
| Bruax Grengar | 45064 | 61 | 283, -421, -38 | - |
| Nulima Opalis | 45065 | 61 | 292, -312, -38 | - |
| Kurne Rextula | 45066 | 61 | 296, -297, -38 | - |
| Unmuz Tukore | 45067 | 61 | 431, -421, -38 | - |
| Zaen Kalystir | 45068 | 61 | 442, -370, -38 | - |
| Garuc Anehm | 45069 | 61 | 357, -654, -35 | - |
| Rocthar Bekesna | 45080 | 61 | 320, -386, -38 | - |
| Trenon Callust | 45081 | 61 | 319, -353, -38 | - |
| Reania Jukle | 45082 | 61 | 393, -388, -38 | - |
| Perkon Malok | 45083 | 61 | 393, -354, -38 | - |
| Nomaria Doseniar | 45086 | 61 | 347, -613, -35 | - |
| Rihtur Fullome | 45087 | 61 | 356, -456, -38 | - |
| Phes Gestolk | 45088 | 61 | 356, -533, -38 | - |
| Xeture Demiagar | 45089 | 61 | 356, -614, -35 | - |
| Lyris Moonbane | 45090 | 61 | 301, -444, -38 | - |
| Sragg Bloodheart | 45091 | 61 | 418, -302, -38 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| an exhausted guard | 45046 | 4 | -48, 136, -38 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Malka Rale | 45002 | 48 | 365, -204, -80 | - |
| Omorb | 45004 | 20 | 704, 49, -80 | - |
| Argyn Shieldstan | 45015 | 30 | 328, -50, -38 | 2 |
| Teydar | 45044 | 60 | 338, -408, -38 | - |
| Torin Krentar | 45074 | 35 | 283, -353, -38 | - |
| Wellis Pestule | 45075 | 35 | 374, -533, -38 | - |
| Illie Roln | 45076 | 35 | 336, -534, -38 | - |
| Neab | 45084 | 10 | 699, 75, -80 | - |
| Riggin Vix | 45085 | 17 | 704, 49, -80 | - |
| Bait Masterson | 45094 | 25 | 877, 91, -38 | - |
| Vin Moltor | 45111 | 24 | 679, -92, -38 | 3 |
| Beggar Wyllin | 45115 | 5 | 551, -103, -80 | - |
| Timvu | 45205 | 35 | 699, 75, -80 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a giant sewer rat | animal | 45026 | 4-6 | 42 |
| a giant rat | animal | 45034 | 2-4 | 42 |
| a sewer rat | animal | 45039, 45200 | 1-3 | 42 |
| a sludge spiderling | animal | 45017 | 1-3 | 39 |
| a gelatinous cube | mob | 45183 | 4-6 | 39 |
| a large spider | animal | 45016 | 2-4 | 38 |
| a green snake | animal | 45020 | 1-1 | 37 |
| a large piranha | animal | 45022 | 4-6 | 37 |
| a fish | animal | 45023, 45196 | 1-1 | 37 |
| a fire beetle | animal | 45025 | 2-2 | 37 |
| a large snake | animal | 45047 | 3-5 | 37 |
| a snake | animal | 45092 | 1-1 | 37 |
| a gopher snake | animal | 45189 | 1-1 | 37 |
| a piranha | animal | 45206 | 2-2 | 37 |
| a decaying skeleton | mob | 45095 | 1-1 | 36 |
| a mossy skeleton | mob | 45024 | 1-1 | 35 |
| a beggar | mob | 45021 | 5-5 | 33 |
| a bat | animal | 45073 | 1-1 | 33 |
| a cave myotis bat | animal | 45184 | 1-1 | 33 |
| a ring leader | mob | 45037 | 12-12 | 6 |
| a skeleton | mob | 45060, 45096 | 4-6 | 6 |
| a smuggler | mob | 45194, 45202, 45203, 45209 | 9-11 | 6 |
| a large rat | animal | 45028 | 1-1 | 5 |
| a spectre | mob | 45013 | 33-37 | 4 |
| a froglok | mob | 45032 | 4-6 | 3 |
| a shark | animal | 45018 | 13-17 | 2 |
| a clockwork rat | animal | 45029 | 3-5 | 2 |
| a mercenary | mob | 45030, 45041, 45042, 45043, 45045, 45052 | 1-3 | 2 |
| a troll | mob | 45033 | 11-11 | 2 |
| a thug leader | mob | 45035 | 6-8 | 2 |
| a thug | mob | 45036, 45198, 45207, 45208 | 6-8 | 2 |
| a sewer sentinel | mob | 45053 | 8-8 | 2 |
| an injured rat | animal | 45123 | 2-2 | 2 |
| a shady mercenary | mob | 45125 | 4-6 | 2 |
| an undead knight | mob | 45000 | 3-3 | 1 |
| a courier | mob | 45001 | 6-6 | 1 |
| a mangy rat | animal | 45014 | 1-3 | 1 |
| a small alligator | animal | 45019 | 1-1 | 1 |
| an injured brigand | mob | 45038 | 6-6 | 1 |
| an investigator | mob | 45093 | 1-1 | 1 |
| a nesting rat | animal | 45121 | 5-5 | 1 |
| a zombie | mob | 45126 | 6-8 | 1 |
| a dread corpse | mob | 45190 | 8-10 | 1 |
| a bloated alligator | animal | 45204 | 2-2 | 1 |

## Do not render

Coord Inv (45099, race 127, body type 66), Nec pop (45107, race 127, body type 66), Rat popb (45108, race 127, body type 66), Azi pop (45109, race 127, body type 66), Rat popa (45110, race 127, body type 66), Zom pop (45122, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| an undead knight | 3-3 | stationaryPlaceholder | g222512: 347438 | a large piranha 10, a fish 20, a decaying skeleton 10, a fish 25, a piranha 10 | 25 | 0.15 | 270 | - | partly corroborated, low |
| Malka Rale | 48-48 | fixed (later era) | g223464: 368310 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Lahn Whinstone | 30-30 | fixed | g45003: 347451 |  | 100 | 0.61 | 1200 | 1 | emulator data only, low |
| Omorb | 20-20 | stationaryPlaceholder | g45085: 347554 | Riggin Vix 50 | 50 | 0.3 | 270 | - | emulator data only, low |
| a spectre | 33-37 | stationaryPlaceholder (later era) | g45013: 347430, 347431, 347432 and 1 more | a skeleton 100 | 50 | 1.22 | 270 | - | emulator data only, low |
| a mangy rat | 1-3 | roamingPlaceholder | g222378: 347444 | a sewer rat 30, Cuburt 10, a gelatinous cube 30 | 30 | 0.18 | 30 | 20 | emulator data only, low |
| Argyn Shieldstan | 30-30 | fixed | g45015: 347530 |  | 100 | 0.61 | 1200 | 2 | emulator data only, low |
| Gelatinous Cube | 12-14 | roamingPlaceholder | g45111: 347552 | Vin Moltor 10 | 90 | 0.55 | 270 | 3 | emulator data only, low |
| a clockwork rat | 3-5 | roamingPlaceholder | g45103: 347454, 347455 | a mossy skeleton 20, a giant sewer rat 15, Mon`Sarna 5, a troll 4, a giant rat 20, a decaying skeleton 20 and 3 more | 5.88 | 0.07 | 150 | 30, 28 | emulator data only, low |
| Mon`Sarna | 2-4 | roamingPlaceholder | g45103: 347454, 347455 | a mossy skeleton 20, a giant sewer rat 15, a clockwork rat 5, a troll 4, a giant rat 20, a decaying skeleton 20 and 3 more | 5.88 | 0.07 | 150 | 30, 28 | partly corroborated, low |
| a troll | 11-11 | roamingPlaceholder | g45103: 347454, 347455 | a mossy skeleton 20, a giant sewer rat 15, a clockwork rat 5, Mon`Sarna 5, a giant rat 20, a decaying skeleton 20 and 3 more | 4.71 | 0.06 | 150 | 30, 28 | emulator data only, low |
| a thug leader | 6-8 | stationaryPlaceholder | g45036: 347408, 347409 | a thug 25, a thug 25, a thug 20, a thug 20 | 10 | 0.12 | 270 | - | emulator data only, low |
| Teydar | 60-60 | fixed (later era) | g45044: 347421 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Vun Shatblack | 30-30 | roamingPlaceholder | g45070: 347531 | Van Shatblack 50 | 50 | 0.3 | 270 | 5 | emulator data only, low |
| Marn Darkson | 30-30 | stationaryPlaceholder | g45100: 347534 | Morn Darkson 50 | 50 | 0.3 | 1200 | - | emulator data only, low |
| Krytn Redstepp | 30-30 | stationaryPlaceholder | g45097: 347533 | Kron Redstepp 50 | 50 | 0.3 | 1200 | - | emulator data only, low |
| Illie Roln | 35-35 | fixed (later era) | g45076: 347544 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Neab | 10-10 | stationaryPlaceholder | g45084: 347553 | Timvu 50 | 50 | 0.3 | 1200 | - | emulator data only, low |
| Riggin Vix | 17-17 | stationaryPlaceholder | g45085: 347554 | Omorb 50 | 50 | 0.3 | 270 | - | emulator data only, low |
| Kron Redstepp | 30-30 | stationaryPlaceholder | g45097: 347533 | Krytn Redstepp 50 | 50 | 0.3 | 1200 | - | emulator data only, low |
| Morn Darkson | 30-30 | stationaryPlaceholder | g45100: 347534 | Marn Darkson 50 | 50 | 0.3 | 1200 | - | emulator data only, low |
| Chan Whinstone | 30-30 | stationaryPlaceholder | g45102: 347532 | Chou Whinstone 50 | 50 | 0.3 | 1200 | - | emulator data only, low |
| Thumpy | 9-10 | roamingPlaceholder | g45103: 347454, 347455 | a mossy skeleton 20, a giant sewer rat 15, a clockwork rat 5, Mon`Sarna 5, a troll 4, a giant rat 20 and 3 more | 11.76 | 0.14 | 150 | 30, 28 | emulator data only, low |
| Vin Moltor | 24-24 | roamingPlaceholder | g45111: 347552 | Gelatinous Cube 90 | 10 | 0.06 | 270 | 3 | partly corroborated, low |
| Cuburt | 4-4 | roamingPlaceholder | g222378: 347444 | a mangy rat 30, a sewer rat 30, a gelatinous cube 30 | 10 | 0.06 | 30 | 20 | partly corroborated, low |
| a nesting rat | 5-5 | stationaryPlaceholder | g222394: 347526 | a large rat 75 | 25 | 0.15 | 270 | - | partly corroborated, low |
| an injured rat | 2-2 | stationaryPlaceholder | g222511: 347411, 347420 | a large rat 90 | 10 | 0.12 | 270 | - | partly corroborated, low |
| Ronn Castekin | 1-1 | roamingPlaceholder | g45190: 347406 | a dread corpse 75 | 25 | 0.15 | 1200 | 25 | partly corroborated, low |
| a shady mercenary | 4-6 | stationaryPlaceholder | g45030: 347423, 347424 | a mercenary 14, a mercenary 14, a mercenary 14, a mercenary 14, a mercenary 14, a mercenary 15 | 15 | 0.18 | 270 | - | partly corroborated, low |
| a zombie | 6-8 | roamingPlaceholder | g222393: 347446 | a gelatinous cube 75 | 25 | 0.15 | 270 | 11 | emulator data only, low |
| Krynta Darkdagger | 9-11 | roamingPlaceholder | g45103: 347454, 347455 | a mossy skeleton 20, a giant sewer rat 15, a clockwork rat 5, Mon`Sarna 5, a troll 4, a giant rat 20 and 3 more | 1.18 | 0.01 | 150 | 30, 28 | partly corroborated, low |
| a bloated alligator | 2-2 | stationaryPlaceholder | g45019: 347418 | a small alligator 65 | 35 | 0.21 | 270 | - | partly corroborated, low |
| Timvu | 35-35 | stationaryPlaceholder | g45084: 347553 | Neab 50 | 50 | 0.3 | 1200 | - | emulator data only, low |
| Van Shatblack | 30-30 | roamingPlaceholder | g45070: 347531 | Vun Shatblack 50 | 50 | 0.3 | 270 | 5 | emulator data only, low |
| Chou Whinstone | 30-30 | stationaryPlaceholder | g45102: 347532 | Chan Whinstone 50 | 50 | 0.3 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: qcat/#Corrupt_Guard_Helminth.lua:2 | a sepsis rat (45009) | -130, 425, -36 | 0 |
| takp-quests: qcat/#Corrupt_Guard_Helminth.lua:3 | sepsis rat (45010) | -130, 455, -36 | 0 |
| takp-quests: qcat/#Corrupt_Guard_Helminth.lua:4 | Azibelle Spavin (45011) | -270, 441, -38 | 0 |
| takp-quests: qcat/#Guard_Helminth.lua:9 | Corrupt Guard Helminth (45006) | ?, ?, ? | 0 |
| takp-quests: qcat/#Guard_Helminth.lua:10 | a necromancer (45007) | -49, 410, -38 | 0 |
| takp-quests: qcat/#Guard_Helminth.lua:11 | a rotting sentry (45008) | -49, 330, -38 | 0 |
| takp-quests: qcat/an_investigator.lua:15 | Guard Helminth (45005) | -49, 378, -39 | 0 |
| takp-quests: qcat/Sragg_Bloodheart.lua:25 | Tovax Vmar (45040) | -321, 415, -38 | 0 |
| peq-quests: qcat/an_investigator.lua:16 | unresolved (45131) | -49, 378, -39 | 0 |
| peq-quests: qcat/Corrupt_Guard_Helminth.lua:2 | unresolved (45104) | -130, 425, -36 | 0 |
| peq-quests: qcat/Corrupt_Guard_Helminth.lua:3 | unresolved (45113) | -130, 455, -36 | 0 |
| peq-quests: qcat/Corrupt_Guard_Helminth.lua:4 | unresolved (45119) | -270, 441, -38 | 0 |
| peq-quests: qcat/Guard_Helminth.lua:10 | unresolved (45130) | ?, ?, ? | 0 |
| peq-quests: qcat/Guard_Helminth.lua:11 | unresolved (45106) | -49, 410, -38 | 0 |
| peq-quests: qcat/Guard_Helminth.lua:12 | unresolved (45118) | -49, 330, -38 | 0 |

## Conditions and clock

Condition 1 CourierSpawn; Condition 2 MalkaSpawn. CourierUp: hour 7, sets condition 1 to 1; CourierDown: hour 20, sets condition 1 to 0; MalkaUp: hour 21, sets condition 2 to 1; MalkaDown: hour 6, sets condition 2 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 42 | randomPath | picks a random waypoint and follows the list to it | 12 | 28 | none | 2 |
| 19 | randomPath | picks a random waypoint and follows the list to it | 38 | 42 | none | 3 |
| 6 | randomPath | picks a random waypoint and follows the list to it | 16 | 20 | none | 2 |
| 33 | circular | after the last waypoint it goes to the first | 23 | 111 | none | 1 |
| 50 | randomPath | picks a random waypoint and follows the list to it | 7 | 26 | none | 1 |
| 49 | randomPath | picks a random waypoint and follows the list to it | 18 | 45 | none | 2 |
| 10 | randomPath | picks a random waypoint and follows the list to it | 23 | 23 | none | 3 |
| 4 | randomPath | picks a random waypoint and follows the list to it | 13 | 20 | none | 1 |
| 24 | randomPath | picks a random waypoint and follows the list to it | 35 | 30 | none | 2 |
| 51 | randomPath | picks a random waypoint and follows the list to it | 9 | 30 | none | 1 |
| 25 | circular | after the last waypoint it goes to the first | 120 | 139 | none | 1 |
| 31 | circular | after the last waypoint it goes to the first | 45 | 154 | none | 1 |
| 26 | randomPath | picks a random waypoint and follows the list to it | 23 | 38 | none | 2 |
| 27 | randomPath | picks a random waypoint and follows the list to it | 29 | 28 | 6 | 2 |
| 32 | circular | after the last waypoint it goes to the first | 23 | 154 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 23 | 254 | 22 | 1 |
| 37 | randomPath | picks a random waypoint and follows the list to it | 105 | 43 | 6, 43, 105 | 5 |
| 15 | randomPath | picks a random waypoint and follows the list to it | 8 | 17 | none | 1 |
| 34 | circular | after the last waypoint it goes to the first | 26 | 111 | none | 1 |
| 35 | circular | after the last waypoint it goes to the first | 17 | 173 | 8 | 1 |
| 43 | randomPath | picks a random waypoint and follows the list to it | 9 | 30 | none | 1 |
| 48 | randomPath | picks a random waypoint and follows the list to it | 14 | 42 | 3, 11, 14 | 1 |
| 20 | circular | after the last waypoint it goes to the first | 24 | 113 | none | 1 |
| 11 | oneWayRepop | despawns at the end and starts its respawn timer | 22 | 238 | none | 1 |
| 45 | randomPath | picks a random waypoint and follows the list to it | 15 | 31 | 5 | 2 |
| 1 | circular | after the last waypoint it goes to the first | 26 | 81 | none | 2 |
| 22 | randomPath | picks a random waypoint and follows the list to it | 18 | 21 | none | 2 |
| 30 | circular | after the last waypoint it goes to the first | 28 | 154 | none | 1 |
| 28 | circular | after the last waypoint it goes to the first | 34 | 155 | none | 1 |
| 40 | randomPath | picks a random waypoint and follows the list to it | 12 | 18 | none | 1 |
| 38 | randomPath | picks a random waypoint and follows the list to it | 105 | 43 | 6, 43, 105 | 7 |
| 36 | randomPath | picks a random waypoint and follows the list to it | 5 | 24 | none | 1 |
| 46 | randomPath | picks a random waypoint and follows the list to it | 12 | 29 | none | 1 |
| 47 | randomPath | picks a random waypoint and follows the list to it | 5 | 15 | 4, 5 | 1 |
| 41 | randomPath | picks a random waypoint and follows the list to it | 8 | 46 | none | 2 |
| 39 | randomPath | picks a random waypoint and follows the list to it | 105 | 43 | 6, 43, 105 | 6 |
| 29 | circular | after the last waypoint it goes to the first | 28 | 155 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 29 | 110 | none | 1 |
| 44 | randomPath | picks a random waypoint and follows the list to it | 11 | 24 | 9 | 1 |
| 13 | circular | after the last waypoint it goes to the first | 27 | 113 | none | 1 |
| 16 | randomPath | picks a random waypoint and follows the list to it | 4 | 21 | none | 1 |
| 17 | random | picks any other waypoint | 4 | 23 | none | 1 |
| 18 | randomPath | picks a random waypoint and follows the list to it | 4 | 15 | none | 1 |
| 9 | randomPath | picks a random waypoint and follows the list to it | 22 | 55 | none | 1 |
| 7 | randomPath | picks a random waypoint and follows the list to it | 65 | 32 | none | 2 |
| 12 | circular | after the last waypoint it goes to the first | 55 | 197 | none | 1 |
| 21 | randomPath | picks a random waypoint and follows the list to it | 14 | 28 | 3, 13 | 1 |
| 2 | circular | after the last waypoint it goes to the first | 33 | 255 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 46 | 61 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 92 | 84 | none | 1 |
| 23 | randomPath | picks a random waypoint and follows the list to it | 5 | 18 | none | 1 |
| 52 | randomPath | picks a random waypoint and follows the list to it | 13 | 31 | none | 2 |

## Problems found

weightSum 6, floorMismatch 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
