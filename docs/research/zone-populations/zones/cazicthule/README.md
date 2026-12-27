# Temple of Cazic-Thule (`cazicthule`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Era: opened 1999-03-16 (medium confidence). Later high-level revamp, date unconfirmed. TAKP splits points by expansion.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 524 | 285 |
| Path grids | 173 (7363 waypoints) | 81 |
| Same place within 5 units | 276 | |
| Groups with several entries | 131 of 178 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 318 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 404, animal 80, invisibleTrigger 32, guard 5, named 2, questNpc 1.

Respawn seconds in TAKP: 1200 (512), 1209600 (5), 518400 ± 43200 (2), 1320 (1), 3600 (1), 7200 (1), 259200 ± 21600 (1), 2820 ± 300 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 478 of 524 TAKP points. The next best convention supports 67. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

95 points are in water, 510 have geometry overhead, and 516 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/cazicthule.html) (text 06/18/02, map 06/18/02). Listed types with no name match in either database: Amygadalan Protector, Crystalline Mass, Tae Ew (various types):  Bloodcaller. Listed notable NPCs with no match: none.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Lost_Temple_of_Cazic-Thule) zone page timer: 7:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 22:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| a silvered guard | 48005 | 25-27 | 946, 569, 4; 946, 609, 4 | - |
| a lizard guard | 48017 | 15-17 | 274, 13, 3; 217, -49, 18; 20, 12, 4 and 13 more | 101 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Gimlik Cogboggle | 48040 | 1 | 254, -468, 19 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a lizard protector | mob | 48021 | 27-29 | 74 |
| a Tae Ew defender | mob | 48079, 48384 | 53-55 | 74 |
| a lizard sentinel | mob | 48018 | 24-26 | 73 |
| a lizard herald | mob | 48020 | 26-28 | 62 |
| a swirling ooze | mob | 48041, 48303 | 55-56 | 59 |
| a Tae Ew justicar | mob | 48000, 48300 | 53-55 | 58 |
| a Tae Ew bloodcaller | mob | 48201, 48319 | 53-55 | 58 |
| a Tae Ew zealot | mob | 48049, 48305 | 53-55 | 54 |
| a lizard fanatic | mob | 48022 | 30-32 | 53 |
| a lizard warder | mob | 48047 | 18-20 | 52 |
| a lizard defender | mob | 48013 | 21-23 | 50 |
| an alligator | animal | 48029, 48051, 48052, 48053 | 20-33 | 48 |
| a Tae Ew warder | mob | 48060 | 54-54 | 48 |
| a lizard zealot | mob | 48009 | 32-34 | 47 |
| a lizard justicar | mob | 48023 | 29-31 | 46 |
| a Tae Ew warrior | mob | 48058 | 53-53 | 44 |
| a Tae Ew protector | mob | 48102, 48313 | 54-57 | 44 |
| a lizard judicator | mob | 48006 | 32-34 | 41 |
| a Tae Ew disciple | mob | 48071, 48311 | 54-54 | 41 |
| a pool of slime | mob | 48064 | 57-57 | 39 |
| a Tae Ew proselyte | mob | 48070, 48309 | 53-53 | 39 |
| a lizard crusader | mob | 48004 | 30-32 | 38 |
| a Tae Ew lifedrinker | mob | 48067 | 54-54 | 36 |
| a Thul Tae Ew defender | mob | 48083, 48385 | 56-58 | 34 |
| a Tae Ew spiritcaller | mob | 48100 | 53-53 | 34 |
| a Tae Ew lifestealer | mob | 48002, 48098 | 54-57 | 33 |
| a Tae Ew judicator | mob | 48113, 48317 | 54-57 | 32 |
| a Thul Tae Ew justicar | mob | 48084, 48386 | 56-58 | 29 |
| a Tae Ew fanatic | mob | 48087, 48322 | 54-57 | 29 |
| a Thul Tae Ew bloodcaller | mob | 48103, 48315 | 56-58 | 27 |
| a Thul Tae Ew zealot | mob | 48089, 48387 | 56-58 | 25 |
| an ooze | mob | 48066 | 53-53 | 18 |
| a lizard broodling | mob | 48031 | 9-11 | 17 |
| a fierce jungle raptor | mob | 48069 | 56-56 | 17 |
| a lizard warrior | mob | 48008 | 12-14 | 15 |
| a lizard proselyte | mob | 48042 | 14-16 | 15 |
| a lizard page | mob | 48039 | 23-25 | 14 |
| a frenzied tiger raptor | animal | 48077 | 58-58 | 13 |
| a lizard disciple | mob | 48015 | 17-19 | 12 |
| a greenblood piranha | animal | 48038 | 52-53 | 12 |
| a frenzied jungle raptor | mob | 48107 | 58-58 | 11 |
| a jungle stalker | mob | 48073 | 54-54 | 10 |
| a fierce tiger raptor | animal | 48090 | 56-56 | 10 |
| a tiger raptor | animal | 48059, 48307 | 52-54 | 9 |
| a large greenblood piranha | animal | 48074 | 54-54 | 9 |
| a Thul Tae Ew protector | mob | 48398 | 60-60 | 9 |
| a lizard probationer | mob | 48016 | 20-22 | 8 |
| a Thul Tae Ew judicator | mob | 48054 | 60-60 | 7 |
| a lifestealer mosquito | animal | 48065, 48347, 48348 | 53-58 | 7 |
| a Thul Tae Ew lifestealer | mob | 48106 | 60-60 | 7 |
| a jungle raptor | mob | 48062, 48399 | 52-54 | 6 |
| a Thul Tae Ew fanatic | mob | 48109 | 60-60 | 6 |
| an enraged Tae Ew fanatic | mob | 48094 | 51-51 | 5 |
| a jungle hunter | mob | 48116 | 53-53 | 5 |
| a large hunter | mob | 48117 | 56-56 | 5 |
| a Tae Ew Justicar | mob | 48001 | 13-13 | 4 |
| an Amygdalan protector | mob | 48081 | 56-56 | 4 |
| a Thul Tae Ew Warder | mob | 48099 | 60-60 | 4 |
| a shiverback | mob | 48110 | 54-54 | 4 |
| a crystaline mass | mob | 48336 | 59-59 | 3 |
| a silverflank shiverback | mob | 48367 | 56-56 | 3 |
| a frenzied shiverback | mob | 48368 | 56-56 | 3 |
| a rotting horror | mob | 48369 | 55-55 | 3 |
| a rotting shiverback | mob | 48370 | 55-55 | 3 |
| an enraged shiverback | mob | 48372 | 56-56 | 3 |
| a lizard champion | mob | 48007 | 35-35 | 2 |
| a hulking gorilla | animal | 48027 | 24-28 | 2 |
| a Tae Ew aggressor | mob | 48323 | 56-56 | 2 |
| a Tae Ew convert | mob | 48325 | 56-56 | 2 |
| a Tae Ew warlord | mob | 48329 | 56-56 | 2 |
| a Tae Ew warmaster | mob | 48330 | 57-57 | 2 |
| a swirling black mass | mob | 48331 | 59-59 | 2 |
| a swirling red mass | mob | 48332 | 59-59 | 2 |
| a swirling green mass | mob | 48333 | 59-59 | 2 |
| a razor fin piranha | animal | 48358 | 53-53 | 2 |
| a dwarven merc | mob | 48014 | 1-1 | 1 |
| a clay golem | mob | 48019 | 23-25 | 1 |
| a stone golem | mob | 48024 | 29-31 | 1 |
| a steel golem | mob | 48026 | 35-37 | 1 |
| a lizard ritualist | mob | 48028 | 30-32 | 1 |
| a gnomish mage | mob | 48045 | 1-1 | 1 |
| a Thul Tae Ew High Priest | mob | 48093 | 60-60 | 1 |
| a living void | mob | 48095 | 1-1 | 1 |
| an envenomed hunter | mob | 48097 | 54-54 | 1 |
|  | mob | 48104 | 60-60 | 1 |
| an enraged jungle raptor | mob | 48177 | 56-56 | 1 |
| an enraged tiger raptor | animal | 48182 | 56-56 | 1 |
| a Tae Ew prophet | mob | 48274 | 56-56 | 1 |
| an enraged Amygdalan | mob | 48320 | 56-56 | 1 |
| an enraged disciple | mob | 48321 | 57-57 | 1 |
| a Tae Ew trapper | mob | 48324 | 56-56 | 1 |
| a Tae Ew bloodfiend | mob | 48326 | 56-56 | 1 |
| a Tae Ew hunter | mob | 48327 | 56-56 | 1 |
| a Tae Ew spear fisher | mob | 48328 | 56-56 | 1 |
| a quivering mass | mob | 48334 | 55-55 | 1 |
| a gyrating mass | mob | 48335 | 55-55 | 1 |
| a gelatinous mass | mob | 48337 | 55-55 | 1 |
| a Thul Tae Ew adept | mob | 48338 | 60-60 | 1 |
| a Thul Tae Ew crusader | mob | 48339 | 60-60 | 1 |
| a Thul Tae Ew despoiler | mob | 48340 | 60-60 | 1 |
| a Thul Tae Ew ritualist | mob | 48341 | 60-60 | 1 |
| a Thul Tae Ew spirtcaller | mob | 48342 | 60-60 | 1 |
| a Thul Tae Ew torturer | mob | 48343 | 60-60 | 1 |
| a disciple of Thule | mob | 48344 | 56-56 | 1 |
| a blood claw raptor | mob | 48345 | 56-56 | 1 |
| a virulent mosquito | animal | 48346 | 58-58 | 1 |
| a graystriped mosquito | animal | 48349 | 58-58 | 1 |
| a diseased mosquito | animal | 48350 | 58-58 | 1 |
| a razor tooth piranha | animal | 48359 | 53-53 | 1 |
| a blood fin piranha | animal | 48360 | 53-53 | 1 |
| a diamond scale piranha | animal | 48361 | 56-56 | 1 |
| a barbed scale piranha | animal | 48362 | 56-56 | 1 |
| an ooze covered ritualist | mob | 48363 | 56-56 | 1 |
| a toxic jungle hunter | mob | 48364 | 56-56 | 1 |
| a poisonstrand hunter | mob | 48365 | 56-56 | 1 |
| a noxious jungle spider | animal | 48366 | 54-54 | 1 |
| a Thulian High Ritualist | mob | 48381 | 60-60 | 1 |

## Do not render

DlgFour (48120, race 127, body type 66), DlgTwo (48123, race 127, body type 66), DlgSeven (48126, race 127, body type 66), InterpreterZero (48129, race 127, body type 66), DlgEight (48131, race 127, body type 66), an unseen force (48132, race 127, body type 11), RaidStopper (48133, race 127, body type 67), DlgTwelve (48135, race 127, body type 66), DlgNineteen (48138, race 127, body type 66), DlgSix (48140, race 127, body type 66), DlgEighteen (48142, race 127, body type 66), DlgEleven (48144, race 127, body type 66), DlgFive (48146, race 127, body type 66), DlgSeventeen (48154, race 127, body type 66), DlgFifteen (48157, race 127, body type 66), DlgThirteen (48163, race 127, body type 66), Mazeman (48164, race 127, body type 66), DlgSixteen (48173, race 127, body type 66), DlgTen (48187, race 127, body type 66), DlgZero (48188, race 127, body type 66), __ (48194, race 127, body type 67), DlgNine (48196, race 127, body type 66), DlgOne (48197, race 127, body type 66), DlgThree (48199, race 127, body type 66), DlgFourteen (48208, race 127, body type 66), _ (48298, race 127, body type 67), a swirling ooze (48302, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Avatar of Fear | 39-39 | stationaryPlaceholder | g448062: 11448436 | a lizard judicator 25, a lizard champion 25, a lizard zealot 25 | 25 | 0.12 | 1320 | - | emulator data only, low |
| a silvered guard | 25-27 | stationaryPlaceholder (later era) | g448102: 11448544, 11448545 | a lizard defender 100 | 100 | 0.97 | 1200 | - | emulator data only, low |
| a lizard champion | 35-35 | stationaryPlaceholder | g448062: 11448436 | Avatar of Fear 25, a lizard judicator 25, a lizard zealot 25 | 25 | 0.12 | 1320 | - | emulator data only, low |
| a lizard champion | 35-35 | stationaryPlaceholder | g448100: 11448541 | a lizard judicator 25, a lizard zealot 25, a steel golem 25 | 25 | 0.12 | 1200 | - | emulator data only, low |
| Tae Ew Diviner | 28-28 | stationaryPlaceholder | g448097: 11448538 | a lizard judicator 25, a lizard protector 25, a lizard fanatic 25 | 25 | 0.12 | 1200 | - | emulator data only, low |
| Tae Ew Templar | 30-30 | stationaryPlaceholder | g448098: 11448539 | a lizard crusader 16, a lizard herald 17, a lizard protector 17, a lizard fanatic 17, a lizard justicar 17 | 16 | 0.08 | 1200 | - | emulator data only, low |
| Tae Ew Archon | 34-34 | roamingPlaceholder | g448099: 11448540 | a lizard crusader 25, a lizard zealot 25, a lizard fanatic 25 | 25 | 0.12 | 1200 | 168 | emulator data only, low |
| a dwarven merc | 1-1 | stationaryPlaceholder | g448082: 11448473 | a gnomish mage 50 | 50 | 0.24 | 1200 | - | emulator data only, low |
| a lizard guard | 15-17 | stationaryPlaceholder | g448065: 11448438, 11448445, 11448446 and 3 more | a lizard warrior 25, a lizard broodling 25, a lizard proselyte 25 | 25 | 0.73 | 1200 | - | emulator data only, low |
| a lizard guard | 15-17 | stationaryPlaceholder | g448103: 11448441, 11448442, 11448448 and 1 more | a lizard warrior 33, a lizard broodling 34 | 33 | 0.64 | 1200 | - | emulator data only, low |
| a lizard guard | 15-17 | stationaryPlaceholder | g448076: 11448443, 11448455, 11448459 | a lizard disciple 25, a lizard proselyte 25, a lizard warder 25 | 25 | 0.36 | 1200 | - | emulator data only, low |
| a lizard guard | 15-17 | stationaryPlaceholder | g448073: 11448456 | a lizard warder 50 | 50 | 0.24 | 1200 | - | emulator data only, low |
| a lizard guard | 15-17 | roamingPlaceholder | g448141: 11448692, 11448693 | a lizard proselyte 50 | 50 | 0.49 | 1200 | 101 | emulator data only, low |
| a clay golem | 23-25 | roamingPlaceholder | g448152: 11448769 | a lizard defender 30, a lizard probationer 10, a lizard sentinel 25, a lizard page 10, a lizard warder 15 | 10 | 0.05 | 1200 | 156 | emulator data only, low |
| a stone golem | 29-31 | stationaryPlaceholder | g448089: 11448508 | a lizard judicator 16, a lizard zealot 16, a lizard herald 17, a lizard protector 17, a lizard justicar 17 | 17 | 0.08 | 1200 | - | emulator data only, low |
| Cazic Cenobite | 36-36 | roamingPlaceholder | g448160: 11448823 | a lizard judicator 16, a lizard zealot 16, a lizard herald 17, a lizard fanatic 17, a lizard justicar 17 | 17 | 0.08 | 1200 | 192 | emulator data only, low |
| a steel golem | 35-37 | stationaryPlaceholder | g448100: 11448541 | a lizard judicator 25, a lizard champion 25, a lizard zealot 25 | 25 | 0.12 | 1200 | - | emulator data only, low |
| Radiant | 21-23 | roamingPlaceholder | g448083: 11448735, 11448736, 11448737 and 34 more | a lizard defender 50, a lizard sentinel 30, a lizard warder 15 | 5 | 0.9 | 1200 | 125, 126, 127, 128, 129, 130, 131, 132, 133, 134, 135, 136, 137, 138, 139, 140, 141, 142, 143, 144, 147, 146, 145, 148, 149, 150, 151, 152, 153, 154, 155, 157, 158, 159, 160, 161, 162 | emulator data only, low |
| Gimlik Cogboggle | 1-1 | fixed (later era) | g48040: 326935 |  | 100 | 0 | 7200 | - | emulator data only, low |
| a gnomish mage | 1-1 | stationaryPlaceholder | g448082: 11448473 | a dwarven merc 50 | 50 | 0.24 | 1200 | - | emulator data only, low |
| Tahia Felwah | 40-40 | fixed (later era) | g48057: 326900 |  | 100 | 0 | 1209600 | - | emulator data only, low |
| an envenomed hunter | 54-54 | stationaryPlaceholder (later era) | g48097: 326992 | a jungle stalker 69, a large hunter 25 | 6 | 0 | 1200 | - | emulator data only, low |
| a shiverback | 54-54 | fixed (later era) | g225284: 327190 |  | 100 | 0 | 1200 | 2 | emulator data only, low |
| a shiverback | 54-54 | roamingPlaceholder (later era) | g48110: 327191, 327196, 327197 | Dismay 1, a silverflank shiverback 2, a frenzied shiverback 2, a rotting horror 3, a rotting shiverback 2, an enraged shiverback 40 | 50 | 0 | 1200 | 3 | emulator data only, low |
| an enraged jungle raptor | 56-56 | roamingPlaceholder (later era) | g48177: 326970 | a tiger raptor 25, a fierce jungle raptor 69 | 6 | 0 | 1200 | 12 | emulator data only, low |
| an enraged tiger raptor | 56-56 | stationaryPlaceholder (later era) | g48182: 326981 | a tiger raptor 64, a fierce jungle raptor 30 | 6 | 0 | 1200 | - | emulator data only, low |
| a Tae Ew prophet | 56-56 | stationaryPlaceholder (later era) | g48274: 327169 | a Tae Ew lifedrinker 34, a Tae Ew disciple 30, a Tae Ew disciple 30 | 6 | 0 | 1200 | - | emulator data only, low |
| an enraged Amygdalan | 56-56 | stationaryPlaceholder (later era) | g225282: 326932 | an Amygdalan protector 94 | 6 | 0 | 1200 | - | emulator data only, low |
| an enraged disciple | 57-57 | stationaryPlaceholder (later era) | g225283: 327178 | a Tae Ew justicar 94 | 6 | 0 | 1200 | - | emulator data only, low |
| a Tae Ew aggressor | 56-56 | stationaryPlaceholder (later era) | g225316: 327200, 327204 | a Tae Ew warrior 57, a Tae Ew warder 40 | 3 | 0 | 1200 | - | emulator data only, low |
| a Tae Ew trapper | 56-56 | stationaryPlaceholder (later era) | g225317: 326998 | a Tae Ew warder 34, a Tae Ew proselyte 30, a Tae Ew proselyte 30 | 6 | 0 | 1200 | - | emulator data only, low |
| a Tae Ew convert | 56-56 | stationaryPlaceholder (later era) | g225318: 326999, 327203 | a Tae Ew proselyte 24, a Tae Ew disciple 24, a Tae Ew proselyte 24, a Tae Ew disciple 23 | 5 | 0 | 1200 | - | emulator data only, low |
| a Tae Ew bloodfiend | 56-56 | stationaryPlaceholder (later era) | g225319: 326997 | a Tae Ew warder 40, a Tae Ew disciple 27, a Tae Ew disciple 27 | 6 | 0 | 1200 | - | emulator data only, low |
| a Tae Ew hunter | 56-56 | stationaryPlaceholder (later era) | g225320: 326984 | a Tae Ew defender 94 | 6 | 0 | 1200 | - | emulator data only, low |
| a Tae Ew spear fisher | 56-56 | stationaryPlaceholder (later era) | g225321: 327020 | a Tae Ew warder 40, a Tae Ew disciple 27, a Tae Ew disciple 27 | 6 | 0 | 1200 | - | emulator data only, low |
| a Tae Ew warlord | 56-56 | stationaryPlaceholder (later era) | g225322: 327173, 327174 | a Tae Ew defender 40, a Tae Ew protector 55, a Tae Ew warmaster 2 | 3 | 0 | 1200 | - | emulator data only, low |
| a Tae Ew warmaster | 57-57 | stationaryPlaceholder (later era) | g225322: 327173, 327174 | a Tae Ew defender 40, a Tae Ew protector 55, a Tae Ew warlord 3 | 2 | 0 | 1200 | - | emulator data only, low |
| a swirling black mass | 59-59 | stationaryPlaceholder (later era) | g225323: 327040, 327045 | a pool of slime 48, a swirling ooze 50 | 2 | 0 | 1200 | - | emulator data only, low |
| a swirling red mass | 59-59 | stationaryPlaceholder (later era) | g225324: 327021, 327023 | a pool of slime 48, a swirling ooze 50 | 2 | 0 | 1200 | - | emulator data only, low |
| a swirling green mass | 59-59 | stationaryPlaceholder (later era) | g225325: 327025, 327030 | a pool of slime 47, a swirling ooze 50 | 3 | 0 | 1200 | - | emulator data only, low |
| a quivering mass | 55-55 | stationaryPlaceholder (later era) | g225326: 327121 | a pool of slime 44, a swirling ooze 50 | 6 | 0 | 1200 | - | emulator data only, low |
| a gyrating mass | 55-55 | stationaryPlaceholder (later era) | g225327: 327118 | a pool of slime 44, a swirling ooze 50 | 6 | 0 | 1200 | - | emulator data only, low |
| a crystaline mass | 59-59 | roamingPlaceholder (later era) | g225328: 327027, 327047, 327051 | a pool of slime 47, a swirling ooze 47 | 6 | 0 | 1200 | 63 | emulator data only, low |
| a gelatinous mass | 55-55 | stationaryPlaceholder (later era) | g225329: 327115 | a pool of slime 44, a swirling ooze 50 | 6 | 0 | 1200 | - | emulator data only, low |
| a Thul Tae Ew adept | 60-60 | stationaryPlaceholder (later era) | g225330: 327107 | a Thul Tae Ew defender 50, a Thul Tae Ew justicar 44 | 6 | 0 | 1200 | - | emulator data only, low |
| a Thul Tae Ew crusader | 60-60 | roamingPlaceholder (later era) | g225289: 326952 | a Thul Tae Ew justicar 95 | 5 | 0 | 1200 | 13 | emulator data only, low |
| a Thul Tae Ew despoiler | 60-60 | stationaryPlaceholder (later era) | g225331: 327156 | a Thul Tae Ew defender 95 | 5 | 0 | 1200 | - | emulator data only, low |
| a Thul Tae Ew ritualist | 60-60 | stationaryPlaceholder (later era) | g225332: 327101 | a Thul Tae Ew justicar 94 | 6 | 0 | 1200 | - | emulator data only, low |
| a Thul Tae Ew spirtcaller | 60-60 | roamingPlaceholder (later era) | g225333: 327086 | a Thul Tae Ew zealot 95 | 5 | 0 | 1200 | 23 | emulator data only, low |
| a Thul Tae Ew torturer | 60-60 | roamingPlaceholder (later era) | g225334: 327080 | a Thul Tae Ew defender 95 | 5 | 0 | 1200 | 31 | emulator data only, low |
| a disciple of Thule | 56-56 | stationaryPlaceholder (later era) | g225335: 327183 | a Tae Ew justicar 94 | 6 | 0 | 1200 | - | emulator data only, low |
| a blood claw raptor | 56-56 | roamingPlaceholder (later era) | g225288: 326949 | a tiger raptor 44, a fierce jungle raptor 50 | 6 | 0 | 1200 | 5 | emulator data only, low |
| a virulent mosquito | 58-58 | stationaryPlaceholder (later era) | g225336: 327034 | a lifestealer mosquito 45, a lifestealer mosquito 50 | 5 | 0 | 1200 | - | emulator data only, low |
| a graystriped mosquito | 58-58 | stationaryPlaceholder (later era) | g225337: 327032 | a lifestealer mosquito 45, a lifestealer mosquito 50 | 5 | 0 | 1200 | - | emulator data only, low |
| a diseased mosquito | 58-58 | stationaryPlaceholder (later era) | g225338: 327031 | a lifestealer mosquito 45, a lifestealer mosquito 50 | 5 | 0 | 1200 | - | emulator data only, low |
| Dreadfang | 58-58 | stationaryPlaceholder (later era) | g225339: 326980 | a fierce jungle raptor 44, a frenzied tiger raptor 50 | 6 | 0 | 1200 | - | emulator data only, low |
| Dismay | 58-58 | roamingPlaceholder (later era) | g48110: 327191, 327196, 327197 | a shiverback 50, a silverflank shiverback 2, a frenzied shiverback 2, a rotting horror 3, a rotting shiverback 2, an enraged shiverback 40 | 1 | 0 | 1200 | 3 | emulator data only, low |
| Frightchaser | 58-58 | stationaryPlaceholder (later era) | g225340: 326946 | a fierce jungle raptor 48, a frenzied tiger raptor 49 | 3 | 0 | 1200 | - | emulator data only, low |
| Silverfang | 56-56 | roamingPlaceholder (later era) | g225313: 327138 | a large greenblood piranha 97 | 3 | 0 | 1200 | 75 | emulator data only, low |
| Soul Siphon | 62-62 | stationaryPlaceholder (later era) | g225341: 327037 | a lifestealer mosquito 45, a lifestealer mosquito 50 | 5 | 0 | 1200 | - | emulator data only, low |
| Terrorclaw | 58-58 | roamingPlaceholder (later era) | g48077: 327011 | a fierce jungle raptor 50, a frenzied tiger raptor 45 | 5 | 0 | 1200 | 15 | emulator data only, low |
| Toxiferious | 57-57 | stationaryPlaceholder (later era) | g225342: 326968 | a jungle stalker 70, a large hunter 25 | 5 | 0 | 1200 | - | emulator data only, low |
| a razor fin piranha | 53-53 | roamingPlaceholder (later era) | g225311: 327017 | a greenblood piranha 45, a large greenblood piranha 50 | 5 | 0 | 1200 | 69 | emulator data only, low |
| a razor fin piranha | 53-53 | roamingPlaceholder (later era) | g48074: 327136 | a greenblood piranha 45, a large greenblood piranha 50 | 5 | 0 | 1200 | 76 | emulator data only, low |
| a razor tooth piranha | 53-53 | roamingPlaceholder (later era) | g225315: 327134 | a greenblood piranha 45, a large greenblood piranha 50 | 5 | 0 | 1200 | 79 | emulator data only, low |
| a blood fin piranha | 53-53 | roamingPlaceholder (later era) | g225314: 327141 | a large greenblood piranha 95 | 5 | 0 | 1200 | 74 | emulator data only, low |
| a diamond scale piranha | 56-56 | roamingPlaceholder (later era) | g225310: 327015 | a greenblood piranha 45, a large greenblood piranha 50 | 5 | 0 | 1200 | 68 | emulator data only, low |
| a barbed scale piranha | 56-56 | roamingPlaceholder (later era) | g225312: 327018 | a greenblood piranha 45, a large greenblood piranha 50 | 5 | 0 | 1200 | 70 | emulator data only, low |
| an ooze covered ritualist | 56-56 | roamingPlaceholder (later era) | g225343: 327125 | a swirling ooze 95 | 5 | 0 | 1200 | 57 | emulator data only, low |
| a toxic jungle hunter | 56-56 | stationaryPlaceholder (later era) | g225344: 326978 | a jungle stalker 70, a large hunter 24 | 6 | 0 | 1200 | - | emulator data only, low |
| a poisonstrand hunter | 56-56 | stationaryPlaceholder (later era) | g225345: 326971 | a jungle stalker 69, a large hunter 25 | 6 | 0 | 1200 | - | emulator data only, low |
| a noxious jungle spider | 54-54 | stationaryPlaceholder (later era) | g225346: 326995 | a jungle stalker 69, a large hunter 25 | 6 | 0 | 1200 | - | emulator data only, low |
| a silverflank shiverback | 56-56 | roamingPlaceholder (later era) | g48110: 327191, 327196, 327197 | a shiverback 50, Dismay 1, a frenzied shiverback 2, a rotting horror 3, a rotting shiverback 2, an enraged shiverback 40 | 2 | 0 | 1200 | 3 | emulator data only, low |
| a frenzied shiverback | 56-56 | roamingPlaceholder (later era) | g48110: 327191, 327196, 327197 | a shiverback 50, Dismay 1, a silverflank shiverback 2, a rotting horror 3, a rotting shiverback 2, an enraged shiverback 40 | 2 | 0 | 1200 | 3 | emulator data only, low |
| a rotting horror | 55-55 | roamingPlaceholder (later era) | g48110: 327191, 327196, 327197 | a shiverback 50, Dismay 1, a silverflank shiverback 2, a frenzied shiverback 2, a rotting shiverback 2, an enraged shiverback 40 | 3 | 0 | 1200 | 3 | emulator data only, low |
| a rotting shiverback | 55-55 | roamingPlaceholder (later era) | g48110: 327191, 327196, 327197 | a shiverback 50, Dismay 1, a silverflank shiverback 2, a frenzied shiverback 2, a rotting horror 3, an enraged shiverback 40 | 2 | 0 | 1200 | 3 | emulator data only, low |
| an enraged shiverback | 56-56 | roamingPlaceholder (later era) | g48110: 327191, 327196, 327197 | a shiverback 50, Dismay 1, a silverflank shiverback 2, a frenzied shiverback 2, a rotting horror 3, a rotting shiverback 2 | 40 | 0 | 1200 | 3 | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: cazicthule/a_living_void.lua:6 | a horror construct (48376) | ?, ?, ? | 0 |
| takp-quests: cazicthule/Gimlik_Cogboggle.lua:5 | Gimlik Cogboggle (48402) | ?, ?, ? | 0 |
| peq-quests: cazicthule/#an_acidic_mass.pl:22 | a lizard crusader (48004) | ?, ?, ? | 0 |
| peq-quests: cazicthule/#an_acidic_mass.pl:30 | a Tae Ew Justicar (48001) | ?, ?, ? | 0 |
| peq-quests: cazicthule/#an_acidic_mass.pl:31 | a Tae Ew Justicar (48001) | ?, ?, ? | 0 |
| peq-quests: cazicthule/#an_unstable_rift.pl:10 | unresolved (computed) | 587, 1090, -94 | 86 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:22 | unresolved (48237) | 625, 1090, -94 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:27 | unresolved (48239) | 587, 1128, -94 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:32 | unresolved (48240) | 550, 1090, -94 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:61 | unresolved (computed) | 547, 1135, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:62 | unresolved (computed) | 630, 1090, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:63 | unresolved (computed) | 630, 1135, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:64 | unresolved (computed) | 590, 1150, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:65 | unresolved (computed) | 530, 1090, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:66 | unresolved (computed) | 630, 1050, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:67 | unresolved (computed) | 547, 1050, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:68 | unresolved (computed) | 590, 1035, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:70 | unresolved (computed) | 566, 1088, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:71 | unresolved (computed) | 587, 1114, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:72 | unresolved (computed) | 608, 1091, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:73 | unresolved (computed) | 590, 1092, -97 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:74 | unresolved (computed) | 588, 1067, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:76 | unresolved (computed) | 608, 1090, -92 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:77 | unresolved (computed) | 565, 1090, -92 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:78 | unresolved (computed) | 600, 1107, -92 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:79 | unresolved (computed) | 580, 1073, -92 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:80 | unresolved (computed) | 600, 1073, -92 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:82 | unresolved (computed) | 623, 1130, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:83 | unresolved (computed) | 590, 1130, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:84 | unresolved (computed) | 638, 1093, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:85 | unresolved (computed) | 552, 1130, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:86 | unresolved (computed) | 537, 1097, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:88 | unresolved (computed) | 590, 1150, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:89 | unresolved (computed) | 565, 1015, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:90 | unresolved (computed) | 610, 1015, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:92 | unresolved (computed) | 580, 1055, -91.7 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:93 | unresolved (computed) | 595, 1055, -91.7 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:94 | unresolved (computed) | 565, 1055, -91.7 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:95 | unresolved (computed) | 610, 1055, -91.7 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:97 | unresolved (computed) | 645, 1090, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:98 | unresolved (computed) | 540, 1090, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:99 | unresolved (computed) | 590, 1150, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:101 | unresolved (computed) | 629, 1132, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:102 | unresolved (computed) | 543, 1132, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:103 | unresolved (computed) | 546, 1050, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:104 | unresolved (computed) | 590, 1025, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:105 | unresolved (computed) | 632, 1050, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:107 | unresolved (computed) | 630, 1050, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:108 | unresolved (computed) | 547, 1050, -93 | 0 |
| peq-quests: cazicthule/#Avatar_of_Fear.lua:109 | unresolved (computed) | 590, 1035, -93 | 0 |
| peq-quests: cazicthule/#a_boiling_ooze.pl:13 | unresolved (48210) | ?, ?, ? | 0 |
| peq-quests: cazicthule/#a_bubbling_ooze.pl:13 | unresolved (48211) | ?, ?, ? | 0 |
| peq-quests: cazicthule/#a_swirling_ooze.pl:13 | unresolved (48212) | ?, ?, ? | 0 |
| peq-quests: cazicthule/#a_Thul_Tae_Ew_High_Priest.lua:11 | unresolved (48250) | 595, 960, -84 | 0 |
| peq-quests: cazicthule/#a_Thul_Tae_Ew_High_Priest.lua:15 | unresolved (48249) | 595, 932, -65 | 0 |
| peq-quests: cazicthule/#a_Thul_Tae_Ew_High_Priest.lua:19 | unresolved (48251) | 595, 916, -60 | 0 |
| peq-quests: cazicthule/#a_Thul_Tae_Ew_High_Priest.lua:24 | Tahia Felwah (48057) | 589, 1071, -93 | 0 |
| peq-quests: cazicthule/#a_Thul_Tae_Ew_High_Priest.lua:25 | an alligator (48029) | 587, 1055, -94 | 0 |
| peq-quests: cazicthule/#a_Thul_Tae_Ew_High_Priest.lua:26 | an alligator (48029) | 550, 1090, -94 | 0 |
| peq-quests: cazicthule/#a_Thul_Tae_Ew_High_Priest.lua:27 | an alligator (48029) | 587, 1128, -94 | 0 |

47 more are in checks.json.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 5 | circular | after the last waypoint it goes to the first | 2 | 92 | none | 1 |
| 1 | patrol | reverses at each end | 3 | 128 | none | 1 |
| 13 | circular | after the last waypoint it goes to the first | 10 | 288 | none | 1 |
| 14 | circular | after the last waypoint it goes to the first | 22 | 361 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 9 | 360 | none | 1 |
| 22 | circular | after the last waypoint it goes to the first | 6 | 417 | none | 1 |
| 21 | circular | after the last waypoint it goes to the first | 6 | 414 | none | 1 |
| 19 | patrol | reverses at each end | 7 | 408 | none | 1 |
| 20 | circular | after the last waypoint it goes to the first | 15 | 399 | none | 1 |
| 18 | patrol | reverses at each end | 3 | 348 | none | 1 |
| 15 | patrol | reverses at each end | 4 | 333 | none | 1 |
| 16 | patrol | reverses at each end | 5 | 345 | none | 1 |
| 17 | patrol | reverses at each end | 4 | 176 | none | 1 |
| 66 | circular | after the last waypoint it goes to the first | 2 | 39 | 1, 2 | 1 |
| 68 | patrol | reverses at each end | 4 | 33 | 2, 3, 4 | 1 |
| 67 | patrol | reverses at each end | 4 | 21 | 1, 2, 3, 4 | 1 |
| 69 | patrol | reverses at each end | 5 | 56 | 5 | 1 |
| 70 | patrol | reverses at each end | 6 | 69 | 4, 5, 6 | 1 |
| 55 | circular | after the last waypoint it goes to the first | 2 | 188 | none | 1 |
| 61 | patrol | reverses at each end | 4 | 45 | 2, 3 | 1 |
| 63 | patrol | reverses at each end | 4 | 92 | 2, 3, 4 | 1 |
| 62 | patrol | reverses at each end | 4 | 70 | 2, 3 | 1 |
| 59 | patrol | reverses at each end | 4 | 100 | 1, 2, 3, 4 | 1 |
| 65 | patrol | reverses at each end | 3 | 28 | 2, 3 | 1 |
| 64 | patrol | reverses at each end | 4 | 46 | 2, 3 | 1 |
| 60 | patrol | reverses at each end | 4 | 87 | 1, 2, 3 | 1 |
| 51 | circular | after the last waypoint it goes to the first | 2 | 68 | none | 1 |
| 52 | circular | after the last waypoint it goes to the first | 2 | 103 | none | 1 |
| 53 | circular | after the last waypoint it goes to the first | 2 | 66 | none | 1 |
| 54 | circular | after the last waypoint it goes to the first | 2 | 105 | none | 1 |
| 47 | circular | after the last waypoint it goes to the first | 2 | 72 | none | 1 |
| 48 | circular | after the last waypoint it goes to the first | 2 | 100 | none | 1 |
| 49 | circular | after the last waypoint it goes to the first | 2 | 84 | none | 1 |
| 50 | circular | after the last waypoint it goes to the first | 2 | 84 | none | 1 |
| 43 | circular | after the last waypoint it goes to the first | 2 | 90 | none | 1 |
| 42 | circular | after the last waypoint it goes to the first | 2 | 164 | none | 1 |
| 44 | circular | after the last waypoint it goes to the first | 2 | 98 | none | 1 |
| 45 | circular | after the last waypoint it goes to the first | 2 | 101 | none | 1 |
| 46 | circular | after the last waypoint it goes to the first | 2 | 107 | none | 1 |
| 41 | circular | after the last waypoint it goes to the first | 2 | 93 | none | 1 |
| 40 | circular | after the last waypoint it goes to the first | 2 | 90 | none | 1 |
| 39 | circular | after the last waypoint it goes to the first | 2 | 107 | none | 1 |
| 33 | circular | after the last waypoint it goes to the first | 2 | 108 | none | 1 |
| 34 | circular | after the last waypoint it goes to the first | 2 | 141 | none | 1 |
| 35 | circular | after the last waypoint it goes to the first | 2 | 118 | none | 1 |
| 36 | circular | after the last waypoint it goes to the first | 2 | 136 | none | 1 |
| 37 | circular | after the last waypoint it goes to the first | 2 | 142 | none | 1 |
| 38 | circular | after the last waypoint it goes to the first | 2 | 108 | none | 1 |
| 32 | circular | after the last waypoint it goes to the first | 2 | 93 | none | 1 |
| 31 | circular | after the last waypoint it goes to the first | 2 | 126 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 2 | 133 | none | 1 |
| 28 | circular | after the last waypoint it goes to the first | 2 | 151 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 2 | 136 | none | 1 |
| 30 | circular | after the last waypoint it goes to the first | 2 | 148 | none | 1 |
| 24 | circular | after the last waypoint it goes to the first | 2 | 152 | none | 1 |
| 23 | circular | after the last waypoint it goes to the first | 2 | 133 | none | 1 |
| 26 | circular | after the last waypoint it goes to the first | 2 | 116 | none | 1 |
| 25 | circular | after the last waypoint it goes to the first | 2 | 158 | none | 1 |
| 57 | patrol | reverses at each end | 5 | 71 | none | 1 |
| 56 | circular | after the last waypoint it goes to the first | 10 | 101 | none | 1 |
| 77 | patrol | reverses at each end | 3 | 66 | 1, 2, 3 | 1 |
| 79 | patrol | reverses at each end | 3 | 57 | 1, 2, 3 | 1 |
| 78 | patrol | reverses at each end | 3 | 61 | 1, 2, 3 | 1 |
| 76 | circular | after the last waypoint it goes to the first | 2 | 84 | 1, 2 | 1 |
| 80 | patrol | reverses at each end | 3 | 63 | 1, 2, 3 | 1 |
| 75 | circular | after the last waypoint it goes to the first | 2 | 46 | 1, 2 | 1 |
| 72 | patrol | reverses at each end | 3 | 118 | 2, 3 | 1 |
| 73 | patrol | reverses at each end | 3 | 99 | 1, 2 | 1 |
| 74 | patrol | reverses at each end | 3 | 73 | 1, 2, 3 | 1 |
| 71 | patrol | reverses at each end | 3 | 137 | 2, 3 | 1 |
| 10 | circular | after the last waypoint it goes to the first | 3 | 204 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 3 | 122 | none | 1 |
| 8 | circular | after the last waypoint it goes to the first | 3 | 132 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 3 | 115 | none | 1 |
| 11 | circular | after the last waypoint it goes to the first | 3 | 106 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 9 | 114 | none | 1 |
| 4 | patrol | reverses at each end | 6 | 70 | none | 1 |
| 58 | circular | after the last waypoint it goes to the first | 14 | 147 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 4 | 58 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 4 | 64 | none | 1 |
| 168 | randomPath | picks a random waypoint and follows the list to it | 152 | 26 | none | 6 |
| 100 | randomPath | picks a random waypoint and follows the list to it | 58 | 33 | none | 1 |
| 99 | randomPath | picks a random waypoint and follows the list to it | 11 | 34 | none | 1 |
| 101 | randomPath | picks a random waypoint and follows the list to it | 48 | 71 | none | 2 |
| 102 | random | picks any other waypoint | 47 | 37 | none | 1 |
| 106 | random | picks any other waypoint | 49 | 43 | none | 1 |
| 104 | randomPath | picks a random waypoint and follows the list to it | 76 | 43 | none | 1 |
| 105 | random | picks any other waypoint | 34 | 178 | none | 1 |
| 103 | randomPath | picks a random waypoint and follows the list to it | 11 | 16 | 5, 6 | 1 |
| 107 | randomPath | picks a random waypoint and follows the list to it | 59 | 92 | none | 3 |
| 108 | randomPath | picks a random waypoint and follows the list to it | 73 | 43 | none | 1 |
| 109 | randomPath | picks a random waypoint and follows the list to it | 31 | 39 | none | 1 |
| 110 | random | picks any other waypoint | 50 | 47 | none | 1 |
| 112 | randomPath | picks a random waypoint and follows the list to it | 19 | 29 | none | 1 |
| 113 | randomPath | picks a random waypoint and follows the list to it | 59 | 32 | none | 1 |
| 114 | random | picks any other waypoint | 20 | 44 | none | 2 |
| 115 | random | picks any other waypoint | 26 | 69 | 1, 2, 3, 4, 5, 6, 7, 8 and 18 more | 8 |
| 119 | random | picks any other waypoint | 23 | 34 | 1, 13, 14, 15, 16, 17, 18, 19 and 4 more | 1 |
| 120 | random | picks any other waypoint | 24 | 43 | 5, 6, 7, 8, 9, 10, 11, 12 and 12 more | 2 |
| 117 | randomPath | picks a random waypoint and follows the list to it | 12 | 53 | 1, 2, 3, 4, 5, 6, 7, 8 and 4 more | 2 |
| 118 | random | picks any other waypoint | 20 | 45 | 1, 2, 3, 4, 5, 6, 7, 8 and 10 more | 1 |
| 116 | randomPath | picks a random waypoint and follows the list to it | 25 | 49 | none | 3 |
| 121 | random | picks any other waypoint | 34 | 29 | 1, 2, 3, 4, 5, 6, 7, 8 and 26 more | 5 |
| 122 | random | picks any other waypoint | 34 | 40 | 1, 2, 3, 4, 5, 6, 7, 8 and 26 more | 2 |
| 123 | random | picks any other waypoint | 7 | 27 | 1, 2, 3, 4, 5, 6, 7 | 1 |
| 124 | random | picks any other waypoint | 35 | 36 | 1, 2, 3, 4, 5, 6, 7, 8 and 23 more | 1 |
| 125 | randomPath | picks a random waypoint and follows the list to it | 56 | 21 | none | 1 |
| 126 | randomPath | picks a random waypoint and follows the list to it | 60 | 25 | none | 1 |
| 127 | randomPath | picks a random waypoint and follows the list to it | 66 | 26 | none | 1 |
| 128 | randomPath | picks a random waypoint and follows the list to it | 79 | 21 | none | 1 |
| 129 | randomPath | picks a random waypoint and follows the list to it | 86 | 17 | none | 1 |
| 130 | randomPath | picks a random waypoint and follows the list to it | 79 | 27 | none | 1 |
| 131 | randomPath | picks a random waypoint and follows the list to it | 109 | 24 | none | 1 |
| 132 | randomPath | picks a random waypoint and follows the list to it | 87 | 28 | none | 1 |
| 133 | randomPath | picks a random waypoint and follows the list to it | 113 | 20 | none | 1 |
| 134 | randomPath | picks a random waypoint and follows the list to it | 89 | 35 | none | 1 |
| 135 | randomPath | picks a random waypoint and follows the list to it | 39 | 25 | none | 1 |
| 136 | randomPath | picks a random waypoint and follows the list to it | 54 | 28 | none | 1 |
| 137 | randomPath | picks a random waypoint and follows the list to it | 59 | 27 | none | 1 |
| 138 | randomPath | picks a random waypoint and follows the list to it | 93 | 22 | none | 1 |
| 139 | randomPath | picks a random waypoint and follows the list to it | 84 | 23 | none | 1 |
| 140 | randomPath | picks a random waypoint and follows the list to it | 83 | 23 | none | 1 |
| 141 | randomPath | picks a random waypoint and follows the list to it | 138 | 28 | none | 1 |
| 142 | randomPath | picks a random waypoint and follows the list to it | 161 | 23 | none | 1 |
| 143 | randomPath | picks a random waypoint and follows the list to it | 123 | 22 | none | 1 |
| 144 | randomPath | picks a random waypoint and follows the list to it | 82 | 24 | none | 1 |
| 147 | randomPath | picks a random waypoint and follows the list to it | 151 | 27 | none | 1 |
| 146 | randomPath | picks a random waypoint and follows the list to it | 57 | 26 | none | 1 |
| 145 | randomPath | picks a random waypoint and follows the list to it | 117 | 24 | none | 1 |
| 148 | randomPath | picks a random waypoint and follows the list to it | 86 | 26 | none | 1 |
| 149 | randomPath | picks a random waypoint and follows the list to it | 175 | 24 | none | 1 |
| 150 | randomPath | picks a random waypoint and follows the list to it | 110 | 26 | none | 1 |
| 151 | randomPath | picks a random waypoint and follows the list to it | 71 | 21 | none | 1 |
| 152 | randomPath | picks a random waypoint and follows the list to it | 221 | 31 | none | 1 |
| 153 | randomPath | picks a random waypoint and follows the list to it | 103 | 22 | none | 1 |
| 154 | randomPath | picks a random waypoint and follows the list to it | 137 | 25 | none | 1 |
| 155 | randomPath | picks a random waypoint and follows the list to it | 148 | 30 | none | 1 |
| 157 | randomPath | picks a random waypoint and follows the list to it | 101 | 24 | none | 1 |
| 158 | randomPath | picks a random waypoint and follows the list to it | 85 | 23 | none | 1 |
| 159 | randomPath | picks a random waypoint and follows the list to it | 101 | 27 | none | 1 |
| 156 | randomPath | picks a random waypoint and follows the list to it | 106 | 29 | none | 1 |
| 160 | randomPath | picks a random waypoint and follows the list to it | 110 | 23 | none | 1 |
| 161 | randomPath | picks a random waypoint and follows the list to it | 139 | 24 | none | 1 |
| 162 | randomPath | picks a random waypoint and follows the list to it | 105 | 23 | none | 1 |
| 166 | randomPath | picks a random waypoint and follows the list to it | 151 | 27 | none | 2 |
| 167 | randomPath | picks a random waypoint and follows the list to it | 120 | 27 | none | 2 |
| 164 | randomPath | picks a random waypoint and follows the list to it | 203 | 31 | none | 3 |
| 165 | randomPath | picks a random waypoint and follows the list to it | 178 | 38 | none | 1 |
| 163 | randomPath | picks a random waypoint and follows the list to it | 187 | 31 | none | 3 |
| 169 | randomPath | picks a random waypoint and follows the list to it | 25 | 82 | 1, 2, 3, 4, 5, 6, 7, 8 and 15 more | 2 |
| 170 | centerPoint | alternates between waypoint 1 and a random waypoint | 36 | 50 | 1, 2, 3, 4, 5, 6, 12, 13 and 17 more | 1 |
| 172 | centerPoint | alternates between waypoint 1 and a random waypoint | 26 | 75 | 3, 4, 5, 8, 9, 10, 25, 26 | 2 |
| 171 | centerPoint | alternates between waypoint 1 and a random waypoint | 28 | 42 | 4, 5, 6, 7, 11, 12, 27, 28 | 1 |
| 173 | randomPath | picks a random waypoint and follows the list to it | 54 | 20 | none | 2 |
| 174 | centerPoint | alternates between waypoint 1 and a random waypoint | 45 | 109 | none | 1 |
| 175 | centerPoint | alternates between waypoint 1 and a random waypoint | 37 | 130 | none | 1 |
| 177 | centerPoint | alternates between waypoint 1 and a random waypoint | 42 | 114 | none | 1 |
| 176 | centerPoint | alternates between waypoint 1 and a random waypoint | 47 | 133 | none | 1 |
| 178 | random | picks any other waypoint | 89 | 34 | none | 2 |
| 179 | random | picks any other waypoint | 76 | 16 | none | 2 |
| 184 | randomPath | picks a random waypoint and follows the list to it | 101 | 25 | none | 1 |
| 181 | randomPath | picks a random waypoint and follows the list to it | 113 | 24 | none | 1 |
| 187 | centerPoint | alternates between waypoint 1 and a random waypoint | 47 | 111 | none | 1 |
| 180 | centerPoint | alternates between waypoint 1 and a random waypoint | 48 | 104 | none | 1 |
| 182 | randomPath | picks a random waypoint and follows the list to it | 31 | 24 | none | 1 |
| 183 | random | picks any other waypoint | 15 | 19 | none | 1 |
| 186 | randomPath | picks a random waypoint and follows the list to it | 20 | 19 | none | 1 |
| 185 | randomPath | picks a random waypoint and follows the list to it | 9 | 27 | none | 1 |
| 188 | random | picks any other waypoint | 86 | 15 | none | 3 |
| 189 | random | picks any other waypoint | 88 | 16 | none | 1 |
| 190 | random | picks any other waypoint | 119 | 26 | none | 2 |
| 191 | random | picks any other waypoint | 127 | 25 | none | 2 |
| 192 | random | picks any other waypoint | 10 | 16 | none | 1 |

## Problems found

weightSum 3, floorMismatch 3, duplicatePoint 4. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
