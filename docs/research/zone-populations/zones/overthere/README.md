# The Overthere (`overthere`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 423 | 433 |
| Path grids | 36 (386 waypoints) | 274 |
| Same place within 5 units | 121 | |
| Groups with several entries | 18 of 121 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 4 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 349, merchant 22, named 21, questNpc 14, animal 8, invisibleTrigger 4, trainer 2, banker 2, guard 1.

Respawn seconds in TAKP: 350 (417), 1410 (2), 600 (1), 2400 (1), 14400 (1), 302400 ± 21600 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 415 of 423 TAKP points. The next best convention supports 115. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

2 points are in water, 81 have geometry overhead, and 423 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/overthere) (original date not shown, page edited by its current maintainer at an unknown date, so it is not firm period evidence). Listed types with no name match in either database: Flunkies, and Berserkers, Succulent Cactuses, Clay Golems. Listed notable NPCs with no match: General D'Veers.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Utandar Rizndown | 93112 | 40 | 2793, 2370, -50 | - |
| Grubmar Hartblak | 93117 | 40 | 2744, 2350, -48 | - |
| Kelsi Q`Grinol | 93118 | 40 | 2819, 2365, -50 | - |
| Finlay Kitoran | 93119 | 40 | 2769, 2365, -49 | - |
| Tyrin F`Linz | 93120 | 40 | 2814, 2406, -50 | - |
| Vizra L`Nizlon | 93121 | 40 | 2788, 2429, -50 | - |
| Kuglaz Grot | 93122 | 40 | 2757, 2424, -48 | - |
| Lissa T`Born | 93123 | 40 | 2735, 2396, -50 | - |
| Tin Banker II | 93127 | 40 | 2642, 2168, -51 | - |
| Tin Banker I | 93128 | 40 | 2628, 2157, -51 | - |
| Tin Merchant XI | 93129 | 40 | 2663, 2548, -51 | - |
| Tin Merchant X | 93130 | 40 | 2697, 2620, -51 | - |
| Tin Merchant IX | 93131 | 40 | 2658, 2615, -51 | - |
| Tin Merchant VIII | 93132 | 40 | 2615, 2616, -51 | - |
| Tin Merchant VII | 93133 | 40 | 2617, 2587, -51 | - |
| Tin Merchant VI | 93134 | 40 | 2614, 2557, -51 | - |
| Tin Merchant V | 93135 | 40 | 2612, 2527, -51 | - |
| Tin Merchant IV | 93136 | 40 | 2647, 2525, -51 | - |
| Tin Merchant III | 93137 | 40 | 2678, 2565, -51 | - |
| Tin Merchant II | 93138 | 40 | 2694, 2583, -51 | - |
| Tin Merchant I | 93139 | 40 | 2733, 2582, -51 | - |
| Klok G`rshai | 93146 | 40 | 2212, -2911, -27 | - |
| Dom K`Perl | 93148 | 30 | 3017, 2193, -50 | - |
| Astral Projection | 93154 | 50 | 767, 858, -495 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Dyth X`Teria | 93116 | 61 | 3140, 2250, -50 | - |
| Uggrig Skullchomper | 93152 | 61 | 2515, 2730, -47 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Captain Rottgrime | 93085 | 55 | 2452, 2163, -49 | 3 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Dragoon TVem | 93024 | 50 | 2527, 2390, -50 | - |
| Nekexin Virulence | 93043 | 60 | 3670, -794, -152 | - |
| Alchemist Granika | 93075 | 25 | 2488, 1930, -49 | - |
| Kurron Ni | 93083 | 54 | 3248, 2203, -58 | - |
| Xlixinar Arcut | 93090 | 50 | -1406, -1396, -46 | - |
| Drixiv Arcut | 93091 | 50 | -1391, -1431, -46 | - |
| Bukuku Wolffeetz | 93111 | 49 | 2768, 2392, -47 | - |
| Vaean the Night | 93113 | 49 | 2767, 2332, -50 | - |
| Brinaa Darkpact | 93114 | 49 | 2796, 2333, -50 | - |
| Tektite | 93143 | 50 | 2361, 2431, -39 | - |
| Galdon Vok Nir | 93147 | 15 | 3149, 2039, -49 | - |
| Impaler Tzilug | 93149 | 50 | -26, 1360, -571 | - |
| Gogu the Smasher | 93155 | 61 | 2962, 2214, -48 | - |
| Soulbinder Kardin | 93156 | 1 | 3070, 2775, -153 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a scorpikis | mob | 93039 | 32-36 | 59 |
| a kunark rhino | mob | 93033 | 31-35 | 49 |
| a Sarnak knight | mob | 93027 | 33-37 | 48 |
| a Sarnak berzerker | mob | 93081 | 29-33 | 48 |
| sabretooth tigress | mob | 93029 | 30-34 | 42 |
| a stoneleer cockatrice | mob | 93013 | 29-33 | 41 |
| a thorny succulent | mob | 93045 | 29-33 | 40 |
| a spiked succulent | mob | 93034 | 32-36 | 36 |
| a stonegazer cockatrice | mob | 93068 | 33-37 | 36 |
| a sabertooth tigress | mob | 93064 | 14-16 | 34 |
| sabretooth tiger | animal | 93032 | 35-39 | 32 |
| a Sarnak flunkie | mob | 93079 | 14-16 | 27 |
| a bristly succulent | mob | 93092 | 12-14 | 23 |
| a prickly succulent | mob | 93046 | 15-17 | 20 |
| a sabertooth tiger | animal | 93049 | 18-20 | 20 |
| a stonepeep cockatrice | mob | 93071 | 15-17 | 20 |
| a sabertooth cat | mob | 93099 | 10-12 | 20 |
| a Sarnak youth | mob | 93100 | 10-12 | 19 |
| a Sarnak gem oracle | mob | 93007 | 26-28 | 18 |
| a Sarnak partisan | mob | 93051 | 29-33 | 18 |
| a stoneglint cockatrice | mob | 93062 | 18-20 | 18 |
| a barbed succulent | mob | 93161 | 18-20 | 18 |
| a Sarnak enthusiast | mob | 93178 | 33-37 | 18 |
| a Kunark rhino | mob | 93190 | 16-20 | 16 |
| a Sarnak conscript | mob | 93000 | 18-20 | 8 |
| an undead marine | mob | 93126 | 50-50 | 8 |
| a scorpikis scrounger | mob | 93181 | 32-36 | 8 |
| a skeleton worker | mob | 93078, 93182 | 29-33 | 4 |
| a cliff golem | mob | 93077 | 58-58 | 2 |
| an undead foreman | mob | 93082 | 50-50 | 1 |
| an undead herald | mob | 93175 | 29-31 | 1 |

## Do not render

The sounds (93187, race 127, body type 66), Varg Stonebelly (93188, race 127, body type 66), DragoonDay (93304, race 127, body type 66), DragoonNight (93305, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Bloated Belly | 50-50 | fixed | g222785: 368242 |  | 100 | 0.24 | 350 | 15 | emulator data only, low |
| Modani Qu`Loni | 55-55 | roamingPlaceholder | g222822: 343753 | a scorpikis 60 | 40 | 0.1 | 2400 | 24 | emulator data only, low |
| Zorash | 32-35 | stationaryPlaceholder | g222816: 343348, 343349, 343350 and 15 more | a Sarnak gem oracle 3, a Sarnak knight 28, a Sarnak partisan 25, a Sarnak berzerker 29, a Sarnak enthusiast 10 | 5 | 0.21 | 350 | - | emulator data only, low |
| Kurron Ni | 54-54 | fixed | g222659: 368207 |  | 100 | 0.24 | 302400 ± 21600 | - | emulator data only, low |
| Dragoon T`Vex | 50-50 | fixed | g93084: 343432 |  | 100 | 0.24 | 350 | - | emulator data only, low |
| Dragoon V`Resh | 50-50 | fixed | g93086: 343707 |  | 100 | 0.24 | 350 | - | emulator data only, low |
| General V`Deers | 58-58 | fixed | g93087: 343710 |  | 100 | 0.24 | 350 | - | emulator data only, low |
| Iron Sentinel | 50-50 | fixed | g93089: 343741, 343742, 343743 |  | 100 | 0.72 | 350 | - | emulator data only, low |
| Scorpikis Guardian | 43-47 | fixed | g93094: 343402, 343501, 343502 and 2 more |  | 100 | 1.19 | 350 | 30 | emulator data only, low |
| Siladdarae N`Riese | 49-49 | fixed | g93109: 343690 |  | 100 | 0.24 | 350 | - | emulator data only, low |
| Slicia J`Singe | 49-49 | fixed | g93110: 343691 |  | 100 | 0.24 | 350 | - | emulator data only, low |
| Dragoon Barber W`Selo | 50-50 | fixed | g93124: 343482 |  | 100 | 0.24 | 350 | - | emulator data only, low |
| Dragoon V`Lask | 50-50 | fixed | g93125: 343706 |  | 100 | 0.24 | 350 | - | emulator data only, low |
| Iron Guardian | 50-50 | fixed | g93141: 343740 |  | 100 | 0.24 | 350 | - | emulator data only, low |
| Stishovite | 50-50 | fixed | g93142: 343744 |  | 100 | 0.24 | 350 | - | emulator data only, low |
| Tourmaline | 50-50 | fixed | g93144: 343746 |  | 100 | 0.24 | 350 | - | emulator data only, low |
| Corundium | 50-50 | fixed | g93145: 343747 |  | 100 | 0.24 | 350 | - | emulator data only, low |
| Admiral Tylix | 59-59 | fixed | g93159: 343421 |  | 100 | 0.24 | 350 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: overthere/Alchemist_Granika.lua:19 | a glowing cliff golem (93002) | 2240, 2764, -49 | 46 |
| takp-quests: overthere/Alchemist_Granika.lua:20 | Watch Sergeant Grolj (93005) | 2240, 2698, -49 | 5 |
| takp-quests: overthere/Alchemist_Granika.lua:21 | an undead marine (93004) | 2260, 2794, -49 | 47 |
| takp-quests: overthere/Alchemist_Granika.lua:22 | an undead marine (93004) | 2260, 2698, -49 | 48 |
| takp-quests: overthere/Alchemist_Granika.lua:23 | an undead marine (93004) | 2280, 2794, -49 | 49 |
| takp-quests: overthere/Alchemist_Granika.lua:24 | an undead marine (93004) | 2280, 2698, -49 | 50 |
| takp-quests: overthere/Kurron_Ni.lua:28 | Kurron Ni (93006) | ?, ?, ? | 0 |
| peq-quests: overthere/Alchemist_Granika.pl:20 | a Kunark rhino (93190) | 1955, 2825, -49 | 0 |
| peq-quests: overthere/Alchemist_Granika.pl:21 | unresolved (93303) | 1955, 2794, -49 | 0 |
| peq-quests: overthere/Alchemist_Granika.pl:22 | unresolved (93303) | 1954, 2855, -49 | 0 |
| peq-quests: overthere/Alchemist_Granika.pl:23 | unresolved (93303) | 1915, 2825, -49 | 0 |
| peq-quests: overthere/Ixpacan.pl:41 | unresolved (93189) | ?, ?, ? | 0 |
| peq-quests: overthere/player.pl:6 | unresolved (93306) | -2000, 3905, -181.7 | 0 |

## Conditions and clock

Condition 1 DragoonNight; Condition 2 DragoonDay; Condition 3 Bloated_belly. Enable Day: hour 5, sets condition 2 to 1; Disable Day: hour 19, sets condition 2 to 0; Enable Night: hour 19, sets condition 1 to 1; Disable Night: hour 5, sets condition 1 to 0; EnableBloated: hour 18, sets condition 3 to 1; DisableBloated: hour 15, sets condition 3 to 0.

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 39 | random | picks any other waypoint | 4 | 213 | none | 1 |
| 38 | random | picks any other waypoint | 5 | 293 | none | 1 |
| 37 | random | picks any other waypoint | 4 | 354 | none | 1 |
| 36 | patrol | reverses at each end | 6 | 244 | none | 1 |
| 40 | patrol | reverses at each end | 10 | 142 | none | 1 |
| 41 | patrol | reverses at each end | 7 | 438 | none | 1 |
| 35 | patrol | reverses at each end | 6 | 232 | none | 1 |
| 32 | patrol | reverses at each end | 19 | 202 | none | 1 |
| 30 | patrol | reverses at each end | 14 | 172 | none | 1 |
| 31 | patrol | reverses at each end | 24 | 153 | none | 1 |
| 34 | patrol | reverses at each end | 14 | 101 | none | 1 |
| 33 | patrol | reverses at each end | 11 | 403 | none | 1 |
| 27 | patrol | reverses at each end | 25 | 151 | none | 1 |
| 28 | patrol | reverses at each end | 17 | 175 | none | 1 |
| 29 | patrol | reverses at each end | 8 | 195 | none | 1 |
| 42 | patrol | reverses at each end | 4 | 261 | none | 1 |
| 43 | patrol | reverses at each end | 3 | 236 | none | 1 |
| 44 | patrol | reverses at each end | 7 | 228 | none | 1 |
| 23 | patrol | reverses at each end | 27 | 96 | none | 1 |
| 22 | random | picks any other waypoint | 6 | 41 | none | 1 |
| 25 | random | picks any other waypoint | 7 | 37 | none | 1 |
| 21 | patrol | reverses at each end | 6 | 118 | none | 1 |
| 26 | patrol | reverses at each end | 12 | 152 | none | 1 |
| 45 | patrol | reverses at each end | 14 | 179 | none | 1 |
| 19 | patrol | reverses at each end | 5 | 104 | none | 1 |
| 20 | patrol | reverses at each end | 8 | 215 | none | 1 |
| 16 | random | picks any other waypoint | 11 | 596 | none | 1 |
| 17 | patrol | reverses at each end | 18 | 193 | none | 1 |
| 18 | patrol | reverses at each end | 6 | 282 | none | 1 |
| 7 | patrol | reverses at each end | 5 | 322 | none | 1 |
| 6 | patrol | reverses at each end | 2 | 249 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 4 | 38 | none | 1 |
| 2 | patrol | reverses at each end | 4 | 216 | 1 | 1 |
| 1 | patrol | reverses at each end | 4 | 97 | none | 1 |
| 24 | patrol | reverses at each end | 29 | 154 | none | 1 |
| 15 | oneWayDepop | despawns at the end | 30 | 796 | 1, 2, 3, 4, 5, 6, 7, 8 and 22 more | 1 |

## Problems found

floorMismatch 13, duplicatePoint 5. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
