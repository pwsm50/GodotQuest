# Southern Plains of Karana (`southkarana`)

Status: **pilot researched, launch rates unresolved**. The rare cycles are traced in the emulator data and compared with player reports. No source gives 1999 server weights, so every rate stays separate from history.

Hand-written findings: [research.md](research.md).

Hand-written findings: [quillmane.md](quillmane.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 297 | 228 |
| Path grids | 16 (307 waypoints) | 32 |
| Same place within 5 units | 77 | |
| Groups with several entries | 36 of 62 | |
| Linked pools | 4 | not in export |
| Points gated to a later expansion | 13 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 143, animal 139, questNpc 7, invisibleTrigger 5, merchant 2, guard 1.

Respawn seconds in TAKP: 36 (151), 360 (79), 78 (58), 240 (2), 180 (1), 920 (1), 1200 (1), 7200 (1), 12000 (1), 172800 ± 43200 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 284 of 297 TAKP points. The next best convention supports 119. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

1 points are in water, 33 have geometry overhead, and 297 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/southernkarana.html) (text 04/24/02, map 06/14/00). Listed types with no name match in either database: Grey Wolves, Zombies. Listed notable NPCs with no match: Grgaraxx.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Southern_Karana) zone page timer: 6:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 6:00, and warns that it is unreliable. TAKP's most common timer is 36 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Ulan Meadowgreen | 14073 | 29-31 | 126, -2176, 2 | - |
| Krak Windchaser | 14104 | 28-30 | -6587, 1069, 165 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Brother Qwinn | 14054 | 61 | 23, 3119, 72 | 16 |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Sentry Alechin | 14036 | 30 | 1221, 7, 57 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Baenar Swiftsong | 14046 | 50 | -18, 97, 0 | - |
| Ryleen Bladespur | 14051 | 32 | -6164, 3225, 65 | - |
| Vhalen Nostrolo | 14058 | 31 | -49, -117, 0 | - |
| Shakrn Meadowgreen | 14075 | 29-31 | 98, -2206, 2 | - |
| Yeka Ias | 14078 | 60 | 2336, -2349, -63 | - |
| Kelkim Menkia | 14082 | 51 | -245, -3670, -1 | - |
| Brother Drash | 14089 | 2-4 | -2539, 1364, 3 | - |
| Lord Grimrot | 14134 | 29-30 | 1380, 1170, 41 | - |
| Lord Grimrot | 14143 | 35-36 | 1380, 1170, 41 | - |
| Zrithsadioun | 14145 | 50 | 1551, -1627, 46; 1524, 1339, 44; 1194, -391, 79 and 12 more | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| centaur sheltie | mob | 14088 | 17-19 | 138 |
| aviak egret | mob | 14034 | 13-15 | 130 |
| centaur foal | mob | 14056 | 14-16 | 129 |
| a lion | animal | 14014 | 8-10 | 128 |
| a lioness | animal | 14003, 14004 | 6-8 | 125 |
| centaur charger | mob | 14231 | 29-31 | 125 |
| aviak harrier | mob | 14043 | 24-26 | 123 |
| a mist wolf | animal | 14001 | 3-5 | 105 |
| an elephant | animal | 14044 | 14-18 | 105 |
| an escaped Splitpaw gnoll | mob | 14012 | 4-6 | 100 |
| centaur archer | mob | 14008 | 21-23 | 88 |
| aviak avocet | mob | 14025 | 28-30 | 83 |
| a cyclops | mob | 14162 | 28-32 | 83 |
| a shadow wolf | animal | 14038 | 3-4 | 74 |
| aviak rook | mob | 14005 | 20-22 | 73 |
| aviak darter | mob | 14009 | 16-18 | 70 |
| an elephant calf | animal | 14006, 14027 | 10-14 | 63 |
| centaur courser | mob | 14076 | 25-27 | 63 |
| a bull elephant | animal | 14015 | 18-22 | 43 |
| a treant | mob | 14086 | 23-27 | 40 |
| an undead cyclops | mob | 14220 | 31-35 | 25 |
| a Splitpaw gnoll | mob | 14242 | 4-6 | 9 |
| a putrid skeleton | mob | 14007, 14093, 14236, 14237, 14238, 14239, 14240, 14241 | 8-12 | 8 |
| a Tesch Mas Gnoll | mob | 14085 | 25-29 | 8 |
| a skeleton | mob | 14019 | 4-6 | 6 |
| a raider | mob | 14108, 14226, 14227, 14233, 14234, 14235 | 9-12 | 6 |
| a zombie | mob | 14195 | 6-10 | 5 |
| a shadowed man | mob | 14000, 14224, 14229, 14230 | 24-26 | 4 |
| a dwarf skeleton | mob | 14002 | 5-7 | 1 |
| an interrogator | mob | 14050 | 25-25 | 1 |
| a hermit | mob | 14064 | 20-20 | 1 |
| a werewolf | mob | 14157 | 27-31 | 1 |

## Do not render

gnoll dung (14114, race 127, body type 66), Skel Spawn (14117, race 127, body type 66), a cool breeze (14120, race 127, body type 66), a nice breeze (14130, race 127, body type 66), a wraith (14212, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Sentry Alechin | 30-30 | fixed (later era) | g222249: 367997 |  | 100 | 0 | 172800 ± 43200 | - | partly corroborated, low |
| Baenar Swiftsong | 50-50 | fixed (later era) | g14046: 351995 |  | 100 | 0 | 360 | - | partly corroborated, low |
| Ryleen Bladespur | 32-32 | fixed (later era) | g14051: 351793 |  | 100 | 0 | 360 | - | emulator data only, low |
| Vhalen Nostrolo | 31-31 | fixed | g14058: 351949 |  | 100 | 0.45 | 360 | - | partly corroborated, low |
| Shakrn Meadowgreen | 29-31 | fixed (later era) | g14075: 351826 |  | 100 | 0 | 360 | - | emulator data only, low |
| Yeka Ias | 60-60 | fixed (later era) | g14078: 351994 |  | 100 | 0 | 7200 | - | emulator data only, low |
| Kelkim Menkia | 51-51 | fixed (later era) | g14082: 351997 |  | 100 | 0 | 360 | - | emulator data only, low |
| Brother Drash | 2-4 | fixed | g14089: 351948 |  | 100 | 0.45 | 360 | - | partly corroborated, low |
| Ghanex Drah | 15-15 | stationaryPlaceholder (later era) | g222495: 359992 | a putrid skeleton 90 | 10 | 0 | 1200 | - | partly corroborated, medium |
| Cracktusk | 24-24 | roamingPlaceholder | g222494: 368100 | a lioness 14, an elephant calf 19, a lion 14, a bull elephant 14, an elephant calf 9, an elephant 15 | 15 | 0.07 | 36 | 12 | partly corroborated, medium |
| Shaman Ren`Rex | 17-17 | roamingPlaceholder (later era) | g222247: 351780, 351791, 351836 | a mist wolf 20, an escaped Splitpaw gnoll 18, aviak harrier 18, an elephant 20, a cyclops 2, an undead cyclops 2 | 20 | 0.27 | 36 | - | emulator data only, low |
| Sir Nandruar | 52-52 | roamingPlaceholder (later era) | g14044: 351792, 351900, 351901 and 17 more | a lioness 3, a lioness 4, aviak rook 10, an elephant calf 5, centaur archer 10, aviak darter 10 and 6 more | 8 | 0.72 | 36 | - | emulator data only, low |
| Coloth Meadowgreen | 33-36 | linkedPool | g225874: 368369, 369658, 369659 | a mist wolf 5, a lioness 5, aviak rook 5, centaur archer 5, an escaped Splitpaw gnoll 30, a lion 10 and 6 more | 5 | 0.02 | 36 | 16 | partly corroborated, low |
| Synger Foxfyre | 26-28 | linkedPool | g225874: 368369, 369658, 369659 | a mist wolf 5, a lioness 5, aviak rook 5, centaur archer 5, an escaped Splitpaw gnoll 30, a lion 10 and 6 more | 5 | 0.02 | 36 | 16 | partly corroborated, low |
| Gnawfang | 15-15 | roamingPlaceholder | g222497: 368101 | a lioness 13, a lioness 32, a lion 45 | 10 | 0.05 | 36 | 13 | partly corroborated, low |
| Gnashmaw | 14-18 | roamingPlaceholder | g222496: 351934, 351935 | a bull elephant 70, a cyclops 5, an undead cyclops 5, centaur charger 15 | 5 | 0.05 | 36 | - | partly corroborated, low |
| Marik Clubthorn | 16-20 | roamingPlaceholder | g225873: 368370 | a mist wolf 10, a lioness 10, a lion 10, aviak avocet 10, a shadow wolf 10, an elephant 10 and 3 more | 10 | 0.05 | 36 | 16 | partly corroborated, low |
| Shaman Lenrel | 16-16 | roamingPlaceholder (later era) | g222498: 351855 | a treant 50, a cyclops 5, an undead cyclops 5 | 40 | 0.18 | 36 | - | emulator data only, low |
| Lord Grimrot | 29-36 | stationaryPlaceholder | g222499: 368102 | a putrid skeleton 75 | 25 | 0.11 | 12000 | - | partly corroborated, medium |
| Groi Gutblade | 24-26 | roamingPlaceholder | g222490: 368098 | a mist wolf 24, a lioness 10, a lioness 14, an elephant calf 12, a lion 24, an elephant calf 12 | 4 | 0.02 | 36 | 10 | partly corroborated, low |
| Mroon | 20-20 | roamingPlaceholder | g222502: 368104 | an elephant calf 35, a bull elephant 20, an elephant calf 10, a cyclops 15, an undead cyclops 15 | 5 | 0.02 | 36 | 15 | partly corroborated, low |
| Knari Morawk | 17-21 | roamingPlaceholder | g222491: 368099 | aviak rook 25, aviak darter 30, aviak avocet 20, aviak harrier 20 | 5 | 0.02 | 36 | 11 | partly corroborated, low |
| Quillmane | 30-30 | linkedPool | g223791: 368363, 368364, 368365 and 55 more | a mist wolf 8, a lioness 14, an escaped Splitpaw gnoll 13, a lion 23, aviak egret 3, a shadow wolf 3 and 6 more | 18 | 0.08 | 78 | 1, 2, 3 | disputed, medium |
| Grizzleknot | 28-28 | linkedPool | g222356: 368031, 368371, 368372 | a mist wolf 20, a lioness 10, a lioness 10, an elephant 20, a treant 20 | 20 | 0.09 | 36 | 9 | partly corroborated, medium |
| Narra Tanith | 22-22 | roamingPlaceholder | g223792: 351851 | a mist wolf 5, a lioness 10, an escaped Splitpaw gnoll 15, a lion 10, Brother Qwinn 10, centaur foal 5 and 4 more | 10 | 0.05 | 36 | 16 | partly corroborated, low |
| Zrithsadioun | 50-50 | roamingPlaceholder (later era) | g222244: 351860, 351861, 351863 and 12 more | a lioness 5, a lioness 26, centaur archer 8, a lion 29, centaur foal 8, centaur courser 8 and 2 more | 5 | 0.34 | 36 | - | emulator data only, low |
| a werewolf | 27-31 | roamingPlaceholder (later era) | g222523: 368133 | a mist wolf 20, an elephant calf 10, an escaped Splitpaw gnoll 20, a lion 20, an elephant calf 10 | 20 | 0.09 | 36 ± 18 | - | emulator data only, low |
| Kroldir Thunderhoof | 18-18 | linkedPool | g224100: 368501, 368502, 368503 | centaur archer 19, centaur foal 19, centaur courser 19, centaur sheltie 19, centaur charger 19 | 5 | 0.02 | 36 | 17 | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: southkarana/#Shaman_Lenrel.lua:3 | High Shaman Phido (14124) | 2038, -4821, 20 | 0 |
| takp-quests: southkarana/#Shaman_Lenrel.lua:5 | High Shaman Phido (14124) | 2050, -1545, 0 | 0 |
| takp-quests: southkarana/#Shaman_Ren-Rex.lua:3 | High Shaman Grisok (14011) | -2482, -7426, 53 | 0 |
| takp-quests: southkarana/#Shaman_Ren-Rex.lua:5 | High Shaman Grisok (14011) | -258, -6483, 3 | 0 |
| takp-quests: southkarana/an_interrogator.lua:50 | Theodore Exanthem (14146) | -2680, -5465, 0 | 0 |
| takp-quests: southkarana/an_interrogator.lua:54 | Morley Murrain (14147) | -3287, -6040, 0 | 0 |
| takp-quests: southkarana/an_interrogator.lua:55 | Markus Cachexia (14127) | -3280, -6050, 0 | 0 |
| takp-quests: southkarana/an_interrogator.lua:56 | Skeletal Servant (14140) | -3285, -6075, 0 | 0 |
| takp-quests: southkarana/an_interrogator.lua:57 | Skeletal Servant (14140) | -3333, -6055, 0 | 0 |
| takp-quests: southkarana/an_interrogator.lua:58 | Ghoul (14148) | -3306, -6056, 0 | 0 |
| takp-quests: southkarana/a_hermit.lua:19 | Jale Phlintoes (14172) | -3723, -5561, 0 | 16 |
| peq-quests: southkarana/#an_elephant_calf.lua:12 | unresolved (computed) | 3210, -6821.6, 38.3 | 101 |
| peq-quests: southkarana/#an_elephant_calf.lua:14 | unresolved (computed) | -2761.8, -6076, 0.7 | 102 |
| peq-quests: southkarana/#an_elephant_calf.lua:16 | unresolved (computed) | -2333.8, 1296.5, 38.7 | 103 |
| peq-quests: southkarana/#a_lioness.lua:12 | unresolved (computed) | 3210, -6821.6, 38.3 | 101 |
| peq-quests: southkarana/#a_lioness.lua:14 | unresolved (computed) | -2761.8, -6076, 0.7 | 102 |
| peq-quests: southkarana/#a_lioness.lua:16 | unresolved (computed) | -2333.8, 1296.5, 38.7 | 103 |
| peq-quests: southkarana/an_elephant_calf.lua:12 | unresolved (computed) | 3210, -6821.6, 38.3 | 101 |
| peq-quests: southkarana/an_elephant_calf.lua:14 | unresolved (computed) | -2761.8, -6076, 0.7 | 102 |
| peq-quests: southkarana/an_elephant_calf.lua:16 | unresolved (computed) | -2333.8, 1296.5, 38.7 | 103 |
| peq-quests: southkarana/an_interrogator.lua:54 | Theodore Exanthem (14146) | -2680, -5465, 0 | 0 |
| peq-quests: southkarana/an_interrogator.lua:58 | Morley Murrain (14147) | -3287, -6040, 0 | 0 |
| peq-quests: southkarana/an_interrogator.lua:59 | Markus Cachexia (14127) | -3280, -6050, 0 | 0 |
| peq-quests: southkarana/an_interrogator.lua:60 | Skeletal Servant (14140) | -3285, -6075, 0 | 0 |
| peq-quests: southkarana/an_interrogator.lua:61 | Skeletal Servant (14140) | -3333, -6055, 0 | 0 |
| peq-quests: southkarana/an_interrogator.lua:62 | Ghoul (14148) | -3306, -6056, 0 | 0 |
| peq-quests: southkarana/a_hermit.lua:17 | Jale Phlintoes (14172) | -3723, -5561, 0 | 109 |
| peq-quests: southkarana/a_lioness.lua:12 | unresolved (computed) | 3210, -6821.6, 38.3 | 101 |
| peq-quests: southkarana/a_lioness.lua:14 | unresolved (computed) | -2761.8, -6076, 0.7 | 102 |
| peq-quests: southkarana/a_lioness.lua:16 | unresolved (computed) | -2333.8, 1296.5, 38.7 | 103 |

## Conditions and clock

Condition 1 SKWerewolfNight; Condition 2 SKSentryDay. Enable Day: hour 7, sets condition 2 to 1; Disable Day: hour 21, sets condition 2 to 0; Enable Night: hour 21, sets condition 1 to 1; Disable Night: hour 7, sets condition 1 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 7 | circular | after the last waypoint it goes to the first | 5 | 1289 | none | 1 |
| 16 | patrol | reverses at each end | 22 | 5982 | none | 5 |
| 5 | circular | after the last waypoint it goes to the first | 14 | 1156 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 7 | 444 | none | 1 |
| 8 | patrol | reverses at each end | 2 | 3117 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 24 | 5787 | none | 3 |
| 10 | patrol | reverses at each end | 13 | 8252 | none | 1 |
| 11 | patrol | reverses at each end | 29 | 3461 | none | 1 |
| 12 | patrol | reverses at each end | 21 | 6649 | none | 1 |
| 13 | patrol | reverses at each end | 12 | 3648 | none | 1 |
| 14 | patrol | reverses at each end | 18 | 4280 | none | 1 |
| 15 | patrol | reverses at each end | 14 | 3999 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 42 | 5836 | none | 20 |
| 2 | patrol | reverses at each end | 10 | 5133 | none | 19 |
| 3 | circular | after the last waypoint it goes to the first | 38 | 5828 | none | 19 |
| 17 | circular | after the last waypoint it goes to the first | 36 | 6520 | none | 3 |

## Problems found

weightSum 24, floorMismatch 20, duplicatePoint 1. Each one is listed in checks.json.

## Still unknown

- Whether the 78 second Quillmane pool and its weights existed in 1999. The earliest detailed account found is from 2005.
- Launch-day weights, timers and exact points for every other cycle. No 1999 server data was found.
- Whether Grgaraxx, listed by EQ Atlas in 2002, was a separate named. Neither database has it.
- Which of the later-era named, including Sir Nandruar and Zrithsadioun, were added by which patch.
