# The Howling Stones (`charasis`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 246 | 227 |
| Path grids | 81 (810 waypoints) | 76 |
| Same place within 5 units | 154 | |
| Groups with several entries | 48 of 71 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 2 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 238, invisibleTrigger 4, named 2, questNpc 2.

Respawn seconds in TAKP: 1750 (244), 7200 (1), 259200 ± 5400 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 246 of 246 TAKP points. The next best convention supports 70. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 244 have geometry overhead, and 246 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/howlingstones.html) (text 02/10/01, map undated). Listed types with no name match in either database: none. Listed notable NPCs with no match: none.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| An Iksar Apparition | 105112 | 50 | -565, 28, 6 | - |
| Gandan Tailfist | 105154 | 52 | 287, -26, -176 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a sepulcher skeleton | mob | 105013, 105014, 105061 | 42-50 | 140 |
| a bile golem | mob | 105015, 105062 | 43-50 | 81 |
| elementalbone skeleton | mob | 105073 | 46-50 | 77 |
| a helot skeleton | mob | 105161 | 46-50 | 74 |
| a helot spectre | mob | 105041 | 46-50 | 73 |
| an undertaker skeleton | mob | 105012 | 51-51 | 61 |
| an undead oblation | mob | 105078 | 42-46 | 39 |
| a pyre golem | mob | 105016, 105059 | 42-49 | 28 |
| a mortiferous golem | mob | 105121 | 49-54 | 26 |
| a bottomless devourer | mob | 105148 | 45-49 | 24 |
| hexbone skeleton | mob | 105017 | 51-51 | 23 |
| a bottomless gnawer | mob | 105129 | 39-41 | 23 |
| a hamal skeleton | mob | 105140 | 51-51 | 23 |
| a howling spectre | mob | 105006 | 54-54 | 14 |
| a helot spirit | mob | 105010 | 49-50 | 14 |
| reanimated plaguebone | mob | 105008 | 52-54 | 13 |
| greater war boned skeleton | mob | 105096 | 43-45 | 13 |
| a bottomless feaster | mob | 105117 | 42-44 | 11 |
| greater plaguebone | mob | 105234 | 39-41 | 7 |
| the Crypt Feaster | mob | 105000 | 50-50 | 6 |
| a sepulcher spectre | mob | 105130 | 44-45 | 5 |
| the Golem Master | mob | 105009 | 50-50 | 4 |
| a Crypt Spectre | mob | 105020 | 50-50 | 4 |
| embalming fluid | mob | 105064 | 50-50 | 4 |
| the Spectre Sepulcher | mob | 105093 | 50-50 | 4 |
| a skeletal watchman | mob | 105179 | 46-46 | 4 |
| the Crypt Excavator | mob | 105245 | 52-52 | 3 |
| a crypt wurm | mob | 105001 | 48-48 | 2 |
| a bile sentient | mob | 105019 | 48-48 | 2 |
| the Skeleton Sepulcher | mob | 105063 | 50-50 | 2 |
| pulsating bile | mob | 105164 | 48-48 | 2 |
| a crypt golem | mob | 105168 | 46-46 | 2 |
| a crypt guardian | mob | 105169 | 52-52 | 2 |
| a lost apparition | mob | 105174 | 47-48 | 2 |
| a skeletal guardian | mob | 105247 | 51-51 | 2 |
| the Spectre Spirtualist | mob | 105005 | 51-51 | 1 |
| the Crypt Keeper | mob | 105011 | 50-50 | 1 |
| the Undertaker Lord | mob | 105026 | 52-52 | 1 |
| swirling goo | mob | 105166 | 50-50 | 1 |
| a sentinel golem | mob | 105246 | 50-50 | 1 |

## Do not render

PriestThree (105170, race 127, body type 66), PriestOne (105172, race 127, body type 66), PriestTwo (105175, race 127, body type 66), PriestFour (105177, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| a crypt wurm | 48-48 | stationaryPlaceholder | g105168: 364077 | a bile sentient 20, the Spectre Sepulcher 20, pulsating bile 20, a crypt golem 20 | 20 | 0.08 | 1750 | - | emulator data only, low |
| a crypt wurm | 48-48 | stationaryPlaceholder | g105164: 364078 | a bile sentient 20, the Spectre Sepulcher 20, pulsating bile 20, a crypt golem 20 | 20 | 0.08 | 1750 | - | emulator data only, low |
| Drusella Sathir | 53-53 | fixed | g222824: 368250 |  | 100 | 0.41 | 259200 ± 5400 | 79 | partly corroborated, low |
| Mortiferous Protector | 55-55 | stationaryPlaceholder | g222826: 364019 | a helot spirit 30, an undertaker skeleton 17, the Undertaker Lord 5, a mortiferous golem 17, a hamal skeleton 17 | 14 | 0.06 | 1750 | - | emulator data only, low |
| Mortiferous Protector | 55-55 | stationaryPlaceholder | g222867: 364027 | a howling spectre 10, reanimated plaguebone 10, an undertaker skeleton 10, a sepulcher skeleton 10, hexbone skeleton 10, a helot spectre 10 and 3 more | 10 | 0.04 | 1750 | - | emulator data only, low |
| Mortiferous Protector | 55-55 | stationaryPlaceholder | g222825: 364102 | a mortiferous golem 75 | 25 | 0.1 | 1750 | - | emulator data only, low |
| the Spectre Spirtualist | 51-51 | stationaryPlaceholder | g222827: 364129 | a bile golem 25, a mortiferous golem 25, a helot skeleton 25 | 25 | 0.1 | 1750 | - | emulator data only, low |
| the Golem Master | 50-50 | stationaryPlaceholder | g222830: 364184, 364207, 364216 and 1 more | a pyre golem 80 | 20 | 0.33 | 1750 | - | partly corroborated, low |
| the Crypt Keeper | 50-50 | stationaryPlaceholder | g222831: 364211 | a sepulcher skeleton 20, a pyre golem 20, a bile golem 20, an undead oblation 20 | 20 | 0.08 | 1750 | - | partly corroborated, low |
| a bile sentient | 48-48 | stationaryPlaceholder | g105168: 364077 | a crypt wurm 20, the Spectre Sepulcher 20, pulsating bile 20, a crypt golem 20 | 20 | 0.08 | 1750 | - | emulator data only, low |
| a bile sentient | 48-48 | stationaryPlaceholder | g105164: 364078 | a crypt wurm 20, the Spectre Sepulcher 20, pulsating bile 20, a crypt golem 20 | 20 | 0.08 | 1750 | - | emulator data only, low |
| a Crypt Spectre | 50-50 | stationaryPlaceholder | g105063: 364071 | the Skeleton Sepulcher 16, embalming fluid 16, a skeletal watchman 52 | 16 | 0.07 | 1750 | - | emulator data only, low |
| a Crypt Spectre | 50-50 | stationaryPlaceholder | g105064: 364072 | the Skeleton Sepulcher 16, embalming fluid 16, a skeletal watchman 52 | 16 | 0.07 | 1750 | - | emulator data only, low |
| a Crypt Spectre | 50-50 | stationaryPlaceholder | g105169: 364073 | the Crypt Feaster 15, embalming fluid 15, a crypt guardian 15, a skeletal watchman 40 | 15 | 0.06 | 1750 | - | emulator data only, low |
| a Crypt Spectre | 50-50 | stationaryPlaceholder | g105179: 364074 | embalming fluid 25, a crypt guardian 25, a skeletal watchman 52 | 19.69 | 0.08 | 1750 | - | emulator data only, low |
| the Undertaker Lord | 52-52 | stationaryPlaceholder | g222826: 364019 | Mortiferous Protector 14, a helot spirit 30, an undertaker skeleton 17, a mortiferous golem 17, a hamal skeleton 17 | 5 | 0.02 | 1750 | - | emulator data only, low |
| the Skeleton Sepulcher | 50-50 | stationaryPlaceholder | g105063: 364071 | a Crypt Spectre 16, embalming fluid 16, a skeletal watchman 52 | 16 | 0.07 | 1750 | - | partly corroborated, low |
| the Skeleton Sepulcher | 50-50 | stationaryPlaceholder | g105064: 364072 | a Crypt Spectre 16, embalming fluid 16, a skeletal watchman 52 | 16 | 0.07 | 1750 | - | partly corroborated, low |
| embalming fluid | 50-50 | stationaryPlaceholder | g105063: 364071 | a Crypt Spectre 16, the Skeleton Sepulcher 16, a skeletal watchman 52 | 16 | 0.07 | 1750 | - | partly corroborated, low |
| embalming fluid | 50-50 | stationaryPlaceholder | g105064: 364072 | a Crypt Spectre 16, the Skeleton Sepulcher 16, a skeletal watchman 52 | 16 | 0.07 | 1750 | - | partly corroborated, low |
| embalming fluid | 50-50 | stationaryPlaceholder | g105169: 364073 | the Crypt Feaster 15, a Crypt Spectre 15, a crypt guardian 15, a skeletal watchman 40 | 15 | 0.06 | 1750 | - | partly corroborated, low |
| embalming fluid | 50-50 | stationaryPlaceholder | g105179: 364074 | a Crypt Spectre 25, a crypt guardian 25, a skeletal watchman 52 | 19.69 | 0.08 | 1750 | - | partly corroborated, low |
| Skeletal Procurator | 49-49 | stationaryPlaceholder | g105071: 364079 | a sepulcher skeleton 50 | 50 | 0.2 | 1750 | - | partly corroborated, low |
| the Spectre Sepulcher | 50-50 | stationaryPlaceholder | g105174: 364075 | a lost apparition 75 | 25 | 0.1 | 1750 | - | emulator data only, low |
| the Spectre Sepulcher | 50-50 | stationaryPlaceholder | g105168: 364077 | a crypt wurm 20, a bile sentient 20, pulsating bile 20, a crypt golem 20 | 20 | 0.08 | 1750 | - | emulator data only, low |
| the Spectre Sepulcher | 50-50 | stationaryPlaceholder | g105164: 364078 | a crypt wurm 20, a bile sentient 20, pulsating bile 20, a crypt golem 20 | 20 | 0.08 | 1750 | - | emulator data only, low |
| the Spectre Sepulcher | 50-50 | stationaryPlaceholder | g222870: 364194 | a sepulcher spectre 75 | 25 | 0.1 | 1750 | - | emulator data only, low |
| An Iksar Apparition | 50-50 | fixed (later era) | g105112: 364251 |  | 100 | 0 | 7200 | - | emulator data only, low |
| pulsating bile | 48-48 | stationaryPlaceholder | g105168: 364077 | a crypt wurm 20, a bile sentient 20, the Spectre Sepulcher 20, a crypt golem 20 | 20 | 0.08 | 1750 | - | emulator data only, low |
| pulsating bile | 48-48 | stationaryPlaceholder | g105164: 364078 | a crypt wurm 20, a bile sentient 20, the Spectre Sepulcher 20, a crypt golem 20 | 20 | 0.08 | 1750 | - | emulator data only, low |
| swirling goo | 50-50 | stationaryPlaceholder | g105166: 364076 | a lost apparition 50 | 50 | 0.2 | 1750 | - | emulator data only, low |
| a crypt golem | 46-46 | stationaryPlaceholder | g105168: 364077 | a crypt wurm 20, a bile sentient 20, the Spectre Sepulcher 20, pulsating bile 20 | 20 | 0.08 | 1750 | - | emulator data only, low |
| a crypt golem | 46-46 | stationaryPlaceholder | g105164: 364078 | a crypt wurm 20, a bile sentient 20, the Spectre Sepulcher 20, pulsating bile 20 | 20 | 0.08 | 1750 | - | emulator data only, low |
| a crypt guardian | 52-52 | stationaryPlaceholder | g105169: 364073 | the Crypt Feaster 15, a Crypt Spectre 15, embalming fluid 15, a skeletal watchman 40 | 15 | 0.06 | 1750 | - | emulator data only, low |
| a crypt guardian | 52-52 | stationaryPlaceholder | g105179: 364074 | a Crypt Spectre 25, embalming fluid 25, a skeletal watchman 52 | 19.69 | 0.08 | 1750 | - | emulator data only, low |
| a lost apparition | 47-48 | stationaryPlaceholder | g105174: 364075 | the Spectre Sepulcher 25 | 75 | 0.31 | 1750 | - | emulator data only, low |
| a lost apparition | 47-48 | stationaryPlaceholder | g105166: 364076 | swirling goo 50 | 50 | 0.2 | 1750 | - | emulator data only, low |
| a skeletal watchman | 46-46 | stationaryPlaceholder | g105063: 364071 | a Crypt Spectre 16, the Skeleton Sepulcher 16, embalming fluid 16 | 52 | 0.21 | 1750 | - | emulator data only, low |
| a skeletal watchman | 46-46 | stationaryPlaceholder | g105064: 364072 | a Crypt Spectre 16, the Skeleton Sepulcher 16, embalming fluid 16 | 52 | 0.21 | 1750 | - | emulator data only, low |
| a skeletal watchman | 46-46 | stationaryPlaceholder | g105169: 364073 | the Crypt Feaster 15, a Crypt Spectre 15, embalming fluid 15, a crypt guardian 15 | 40 | 0.16 | 1750 | - | emulator data only, low |
| a skeletal watchman | 46-46 | stationaryPlaceholder | g105179: 364074 | a Crypt Spectre 25, embalming fluid 25, a crypt guardian 25 | 40.94 | 0.17 | 1750 | - | emulator data only, low |
| the Crypt Excavator | 52-52 | roamingPlaceholder | g222865: 364010, 364030 | an undertaker skeleton 12, a sepulcher skeleton 12, hexbone skeleton 12, a helot spectre 12, elementalbone skeleton 13, a hamal skeleton 13 and 1 more | 13 | 0.11 | 1750 | 75, 66 | partly corroborated, low |
| the Crypt Excavator | 52-52 | roamingPlaceholder | g105245: 364069 | reanimated plaguebone 20, an undertaker skeleton 20, hexbone skeleton 20, a hamal skeleton 20 | 20 | 0.08 | 1750 | 81 | partly corroborated, low |
| a skeletal guardian | 51-51 | roamingPlaceholder | g105247: 364070 | the Crypt Feaster 5, hexbone skeleton 32, a bottomless devourer 32 | 31 | 0.13 | 1750 | 62 | emulator data only, low |
| a skeletal guardian | 51-51 | stationaryPlaceholder | g222862: 364111 | a sepulcher skeleton 50 | 50 | 0.2 | 1750 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: charasis/#Venril_Sathir.lua:2 | the spirit of Rile (105187) | 0, -673, 8 | 0 |
| takp-quests: charasis/An_Iksar_Apparition.lua:6 | Vauris Sathir (105007) | ?, ?, ? | 82 |
| takp-quests: charasis/An_Iksar_Apparition.lua:7 | an Arisen Disciple (105186) | -13, -658, 8 | 0 |
| takp-quests: charasis/An_Iksar_Apparition.lua:8 | an Arisen Priest (105183) | 13, -658, 8 | 0 |
| takp-quests: charasis/An_Iksar_Apparition.lua:9 | an Arisen Necromancer (105184) | 13, -690, 8 | 0 |
| takp-quests: charasis/An_Iksar_Apparition.lua:10 | an Arisen Acolyte (105185) | -13, -690, 8 | 0 |
| takp-quests: charasis/A_Swirling_Bone_Mass.lua:7 | Venril Sathir (105021) | -5, -670, 8 | 0 |
| takp-quests: charasis/A_Swirling_Bone_Mass.lua:8 | Rile Sathir (105004) | 5, -670, 8 | 0 |
| takp-quests: charasis/Vauris_Sathir.lua:3 | A Swirling Bone Mass (105018) | ?, ?, ? | 0 |
| takp-quests: charasis/Venril_Sathir.lua:15 | Venril Sathir (105182) | ?, ?, ? | 0 |
| takp-quests: charasis/Venril_Sathir.lua:16 | an Arisen Disciple (105022) | -13, -658, 8 | 0 |
| takp-quests: charasis/Venril_Sathir.lua:17 | an Arisen Priest (105023) | 13, -658, 8 | 0 |
| takp-quests: charasis/Venril_Sathir.lua:18 | an Arisen Necromancer (105024) | 13, -690, 8 | 0 |
| takp-quests: charasis/Venril_Sathir.lua:19 | an Arisen Acolyte (105025) | -13, -690, 8 | 0 |
| peq-quests: charasis/An_Iksar_Apparition.lua:7 | Venril Sathir (105182) | ?, ?, ? | 0 |
| peq-quests: charasis/An_Iksar_Apparition.lua:8 | an Arisen Disciple (105186) | -13, -658, 8 | 0 |
| peq-quests: charasis/An_Iksar_Apparition.lua:9 | an Arisen Priest (105183) | 13, -658, 8 | 0 |
| peq-quests: charasis/An_Iksar_Apparition.lua:10 | an Arisen Necromancer (105184) | 13, -690, 8 | 0 |
| peq-quests: charasis/An_Iksar_Apparition.lua:11 | an Arisen Acolyte (105185) | -13, -690, 8 | 0 |
| peq-quests: charasis/player.pl:87 | unresolved (105290) | 121, 546, 3 | 0 |
| peq-quests: charasis/Venril_Sathir.pl:2 | the spirit of Rile (105187) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 74 | patrol | reverses at each end | 15 | 163 | none | 1 |
| 1 | patrol | reverses at each end | 14 | 88 | none | 1 |
| 75 | patrol | reverses at each end | 20 | 166 | none | 1 |
| 65 | random | picks any other waypoint | 7 | 36 | none | 1 |
| 77 | patrol | reverses at each end | 11 | 329 | none | 1 |
| 78 | patrol | reverses at each end | 14 | 382 | none | 1 |
| 72 | patrol | reverses at each end | 23 | 37 | none | 1 |
| 71 | patrol | reverses at each end | 6 | 28 | none | 1 |
| 73 | patrol | reverses at each end | 19 | 173 | none | 1 |
| 68 | patrol | reverses at each end | 15 | 82 | none | 1 |
| 67 | patrol | reverses at each end | 11 | 128 | none | 1 |
| 70 | patrol | reverses at each end | 17 | 67 | none | 1 |
| 69 | patrol | reverses at each end | 12 | 124 | none | 1 |
| 66 | patrol | reverses at each end | 11 | 75 | none | 1 |
| 2 | patrol | reverses at each end | 14 | 90 | none | 1 |
| 38 | patrol | reverses at each end | 15 | 145 | none | 1 |
| 15 | random | picks any other waypoint | 10 | 77 | none | 1 |
| 14 | patrol | reverses at each end | 11 | 90 | none | 1 |
| 13 | random | picks any other waypoint | 5 | 34 | none | 1 |
| 12 | random | picks any other waypoint | 6 | 34 | none | 1 |
| 39 | patrol | reverses at each end | 16 | 144 | none | 1 |
| 55 | patrol | reverses at each end | 15 | 114 | none | 1 |
| 16 | patrol | reverses at each end | 16 | 55 | none | 1 |
| 18 | patrol | reverses at each end | 14 | 119 | none | 1 |
| 11 | patrol | reverses at each end | 11 | 189 | none | 1 |
| 3 | patrol | reverses at each end | 5 | 46 | none | 1 |
| 4 | patrol | reverses at each end | 9 | 40 | none | 1 |
| 5 | patrol | reverses at each end | 19 | 168 | none | 1 |
| 81 | patrol | reverses at each end | 11 | 107 | none | 1 |
| 62 | random | picks any other waypoint | 6 | 28 | none | 1 |
| 9 | random | picks any other waypoint | 5 | 30 | none | 1 |
| 10 | patrol | reverses at each end | 28 | 159 | none | 1 |
| 6 | patrol | reverses at each end | 6 | 41 | none | 1 |
| 7 | random | picks any other waypoint | 5 | 116 | none | 1 |
| 8 | random | picks any other waypoint | 11 | 35 | none | 1 |
| 17 | patrol | reverses at each end | 15 | 119 | none | 1 |
| 80 | patrol | reverses at each end | 10 | 68 | none | 1 |
| 76 | patrol | reverses at each end | 8 | 71 | none | 1 |
| 64 | random | picks any other waypoint | 10 | 43 | none | 1 |
| 63 | random | picks any other waypoint | 7 | 47 | none | 1 |
| 58 | patrol | reverses at each end | 6 | 72 | none | 1 |
| 59 | patrol | reverses at each end | 5 | 57 | none | 1 |
| 61 | patrol | reverses at each end | 6 | 322 | none | 1 |
| 60 | patrol | reverses at each end | 9 | 162 | none | 1 |
| 56 | random | picks any other waypoint | 5 | 18 | none | 1 |
| 57 | random | picks any other waypoint | 8 | 32 | none | 1 |
| 54 | patrol | reverses at each end | 10 | 58 | none | 1 |
| 50 | random | picks any other waypoint | 4 | 33 | none | 1 |
| 44 | patrol | reverses at each end | 7 | 200 | none | 1 |
| 52 | patrol | reverses at each end | 19 | 88 | none | 1 |
| 51 | patrol | reverses at each end | 12 | 78 | none | 1 |
| 53 | patrol | reverses at each end | 8 | 31 | none | 1 |
| 49 | patrol | reverses at each end | 5 | 182 | none | 1 |
| 48 | patrol | reverses at each end | 9 | 51 | none | 1 |
| 47 | patrol | reverses at each end | 10 | 57 | none | 1 |
| 46 | random | picks any other waypoint | 3 | 25 | none | 1 |
| 45 | patrol | reverses at each end | 15 | 91 | none | 1 |
| 43 | random | picks any other waypoint | 9 | 28 | none | 1 |
| 42 | random | picks any other waypoint | 4 | 27 | none | 1 |
| 41 | random | picks any other waypoint | 4 | 16 | none | 1 |
| 40 | random | picks any other waypoint | 3 | 32 | none | 1 |
| 37 | patrol | reverses at each end | 5 | 20 | none | 1 |
| 34 | random | picks any other waypoint | 5 | 17 | none | 1 |
| 36 | patrol | reverses at each end | 7 | 100 | none | 1 |
| 35 | patrol | reverses at each end | 6 | 124 | none | 1 |
| 33 | random | picks any other waypoint | 9 | 43 | 9 | 1 |
| 31 | patrol | reverses at each end | 4 | 43 | none | 1 |
| 30 | patrol | reverses at each end | 9 | 131 | none | 1 |
| 32 | patrol | reverses at each end | 15 | 159 | none | 1 |
| 29 | patrol | reverses at each end | 22 | 165 | none | 1 |
| 28 | random | picks any other waypoint | 4 | 52 | none | 1 |
| 27 | patrol | reverses at each end | 7 | 71 | none | 1 |
| 26 | patrol | reverses at each end | 6 | 47 | none | 1 |
| 23 | patrol | reverses at each end | 10 | 97 | none | 1 |
| 25 | random | picks any other waypoint | 6 | 45 | none | 1 |
| 24 | patrol | reverses at each end | 3 | 32 | none | 1 |
| 20 | patrol | reverses at each end | 14 | 145 | none | 1 |
| 21 | patrol | reverses at each end | 9 | 146 | none | 1 |
| 22 | patrol | reverses at each end | 11 | 146 | none | 1 |
| 19 | patrol | reverses at each end | 9 | 108 | none | 1 |
| 79 | random | picks any other waypoint | 5 | 22 | none | 1 |

## Problems found

weightSum 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
