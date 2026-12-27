# Trakanon's Teeth (`trakanon`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 275 | 273 |
| Path grids | 21 (1811 waypoints) | 201 |
| Same place within 5 units | 49 | |
| Groups with several entries | 16 of 36 | |
| Linked pools | 2 | not in export |
| Points gated to a later expansion | 1 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 204, named 68, questNpc 3.

Respawn seconds in TAKP: 450 (252), 1 (20), 1200 (1), 7200 (1), 405 ± 15 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 250 of 275 TAKP points. The next best convention supports 28. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 26 have geometry overhead, and 275 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/trakanonsteeth.html) (text 10/29/00, map 10/29/00). Listed types with no name match in either database: Iksar Treaure Hunters, Sabertooth Tigers and Tigresses, Guardians. Listed notable NPCs with no match: Kremmit.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Commander Sils | 95006 | 45 | 2584, 3133, -357; 1170, 3484, -299; 3057, 2727, -254 and 7 more | 2, 1, 3, 4 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Emperor Ganak | 95034 | 60 | -3331, 2649, -368 | - |
| Kaiaren | 95105 | 52 | -1617, -2650, -355 | 15 |
| Crusader Vragor | 95106 | 60 | -2797, 2782, -338 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a stonegazer cockatrice | mob | 95055, 95148 | 33-40 | 67 |
| a trakanasaur | mob | 95053 | 31-33 | 64 |
| sabretooth tigress | mob | 95070 | 30-34 | 64 |
| froglok shin knight | mob | 95003 | 31-35 | 62 |
| froglok shin warrior | mob | 95023 | 28-32 | 62 |
| froglok tal shaman | mob | 95054 | 31-35 | 62 |
| froglok tsu shaman | mob | 95061 | 28-32 | 62 |
| petrifier cockatrice | mob | 95095 | 37-40 | 58 |
| froglok urd shaman | mob | 95044 | 34-38 | 55 |
| froglok vis knight | mob | 95045 | 34-38 | 55 |
| froglok wan knight | mob | 95048 | 37-41 | 55 |
| froglok yun shaman | mob | 95049 | 37-41 | 55 |
| a trakaraptor | mob | 95091 | 36-40 | 55 |
| sabretooth tiger | animal | 95097 | 35-39 | 55 |
| spectral keeper | mob | 95007 | 36-40 | 53 |
| undead keeper | mob | 95073 | 36-40 | 35 |
| fallen Iksar | mob | 95104 | 33-37 | 35 |
| spectral champion | mob | 95001 | 39-43 | 12 |
| froglok hunter | mob | 95000 | 45-45 | 11 |
| froglok forager | mob | 95004 | 45-45 | 11 |
| spectral legionnaire | mob | 95026 | 33-37 | 6 |
| spectral partisan | mob | 95047 | 30-34 | 6 |
| spectral footman | mob | 95046 | 33-37 | 4 |
| a Nightclaw Raptor | mob | 95050 | 50-50 | 3 |
| a stoneleer cockatrice | mob | 95144 | 37-37 | 3 |
| spectral commander | mob | 95012 | 42-46 | 2 |
| pained soul | mob | 95043 | 43-43 | 1 |
| a human skeleton | mob | 95146 | 40-43 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Bloodeye | 47-47 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dragontail 1, Dreadlord Fanrik 2 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Champion Arlek | 45-45 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Commander Sils 2, Crusader Zoglic 2, Dragontail 1, Dreadlord Fanrik 2 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Commander Sils | 45-45 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Crusader Zoglic 2, Dragontail 1, Dreadlord Fanrik 2 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Crusader Zoglic | 45-45 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Dragontail 1, Dreadlord Fanrik 2 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Doom | 55-55 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2, Hierophant Ixyl 1 and 10 more | 1 | 0 | 1 | 8, 7, 9, 10, 11, 12 | partly corroborated, low |
| Dragontail | 47-47 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dreadlord Fanrik 2 and 10 more | 1 | 0 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Dreadlord Dekir | 50-50 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2, Hierophant Ixyl 1 and 10 more | 2 | 0.01 | 1 | 8, 7, 9, 10, 11, 12 | emulator data only, low |
| Dreadlord Fanrik | 50-50 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dragontail 1 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Ebon lotus | 50-50 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ffroaak 2, Harbinger Josk 2, Hierophant Ixyl 1 and 10 more | 2 | 0.01 | 1 | 8, 7, 9, 10, 11, 12 | partly corroborated, low |
| Ffroaak | 50-50 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Harbinger Josk 2, Hierophant Ixyl 1 and 10 more | 2 | 0.01 | 1 | 8, 7, 9, 10, 11, 12 | partly corroborated, low |
| Flayhte | 45-45 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dragontail 1 and 10 more | 1 | 0 | 1 | 2, 1, 3, 4, 5, 6 | emulator data only, low |
| Erollisi man-trap | 32-36 | roamingPlaceholder | g95003: 356529, 356532, 356542 and 20 more | froglok shin knight 12, froglok shin warrior 12, a trakanasaur 12, froglok tal shaman 13, a stonegazer cockatrice 13, froglok tsu shaman 13 and 1 more | 12 | 1.08 | 450 | 16 | emulator data only, low |
| Erollisi man-trap | 32-36 | roamingPlaceholder | g222995: 356575, 356597, 356598 and 27 more | froglok shin knight 12, froglok shin warrior 12, a trakanasaur 12, froglok tal shaman 13, a stonegazer cockatrice 13, froglok tsu shaman 13 and 1 more | 12 | 1.41 | 450 | 17 | emulator data only, low |
| Erollisi man-trap | 32-36 | roamingPlaceholder | g222996: 356592, 356599, 356619 and 6 more | froglok shin knight 12, froglok shin warrior 12, a trakanasaur 12, froglok tal shaman 13, a stonegazer cockatrice 13, froglok tsu shaman 13 and 1 more | 12 | 0.42 | 450 | 18 | emulator data only, low |
| Erollisi man-trap | 32-36 | roamingPlaceholder | g222993: 368271 | froglok hunter 20, a trakanasaur 20, a stonegazer cockatrice 20, sabretooth tigress 20 | 20 | 0.08 | 450 | 13 | emulator data only, low |
| Erollisi man-trap | 32-36 | roamingPlaceholder | g222994: 368272 | froglok forager 20, a trakanasaur 20, a stonegazer cockatrice 20, sabretooth tigress 20 | 20 | 0.08 | 450 | 14 | emulator data only, low |
| Hangman | 48-48 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dragontail 1 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Harbinger Dronik | 50-50 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dragontail 1 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Harbinger Josk | 48-48 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Hierophant Ixyl 1 and 10 more | 2 | 0.01 | 1 | 8, 7, 9, 10, 11, 12 | partly corroborated, low |
| Hierophant Ixyl | 48-48 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2 and 10 more | 1 | 0 | 1 | 8, 7, 9, 10, 11, 12 | emulator data only, low |
| Keeper Lasnik | 45-45 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dragontail 1 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | emulator data only, low |
| Keeper Sepsis | 45-45 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2 and 10 more | 2 | 0.01 | 1 | 8, 7, 9, 10, 11, 12 | emulator data only, low |
| Klok Denris | 48-48 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dragontail 1 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Knight Dragol | 45-45 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2 and 10 more | 2 | 0.01 | 1 | 8, 7, 9, 10, 11, 12 | partly corroborated, low |
| Master Fasliw | 45-45 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2 and 10 more | 2 | 0.01 | 1 | 8, 7, 9, 10, 11, 12 | emulator data only, low |
| Oracle Froskil | 45-45 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2 and 10 more | 1 | 0 | 1 | 8, 7, 9, 10, 11, 12 | emulator data only, low |
| Sigra | 48-48 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2 and 10 more | 2 | 0.01 | 1 | 8, 7, 9, 10, 11, 12 | partly corroborated, low |
| Silvermane | 50-50 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dragontail 1 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Throkkok | 48-48 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2 and 10 more | 1 | 0 | 1 | 8, 7, 9, 10, 11, 12 | partly corroborated, low |
| Thruke | 45-45 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dragontail 1 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Trakanasaurus Rex | 50-50 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2 and 10 more | 2 | 0.01 | 1 | 8, 7, 9, 10, 11, 12 | partly corroborated, low |
| Vessel Fryn | 45-45 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2 and 10 more | 2 | 0.01 | 1 | 8, 7, 9, 10, 11, 12 | partly corroborated, low |
| Titail Sinok | 45-45 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dragontail 1 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Partisan Yinlen | 45-45 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2 and 10 more | 2 | 0.01 | 1 | 8, 7, 9, 10, 11, 12 | emulator data only, low |
| Squire Glik | 45-45 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dragontail 1 and 10 more | 2 | 0.01 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |
| Iksar treasure hunter | 31-35 | fixed | g95041: 356614, 356625, 356627 and 9 more |  | 100 | 4.69 | 450 | - | emulator data only, low |
| Stonebeak | 50-50 | linkedPool | g95000: 356772, 368266, 368267 and 7 more | froglok hunter 73, Doom 1, Dreadlord Dekir 2, Ebon lotus 2, Ffroaak 2, Harbinger Josk 2 and 10 more | 1 | 0 | 1 | 8, 7, 9, 10, 11, 12 | partly corroborated, low |
| pained soul | 43-43 | stationaryPlaceholder | g223004: 356655 | spectral champion 32, spectral keeper 32, spectral partisan 31 | 5 | 0.02 | 405 ± 15 | - | partly corroborated, low |
| a Nightclaw Raptor | 50-50 | roamingPlaceholder | g223008: 356613, 356738, 356745 | spectral champion 99 | 1 | 0.01 | 450 | - | emulator data only, low |
| Erollisi bloodthorn | 37-41 | roamingPlaceholder | g222999: 356531, 356535, 356537 and 12 more | froglok urd shaman 5, froglok vis knight 5, froglok wan knight 5, froglok yun shaman 5, a trakaraptor 20, petrifier cockatrice 20 and 1 more | 20 | 1.17 | 450 | 21 | emulator data only, low |
| Erollisi bloodthorn | 37-41 | roamingPlaceholder | g222997: 356536, 356541, 356544 and 23 more | froglok urd shaman 5, froglok vis knight 5, froglok wan knight 5, froglok yun shaman 5, a trakaraptor 20, petrifier cockatrice 20 and 1 more | 20 | 2.03 | 450 | 19 | emulator data only, low |
| Erollisi bloodthorn | 37-41 | roamingPlaceholder | g222998: 356538, 356539, 356548 and 11 more | froglok urd shaman 5, froglok vis knight 5, froglok wan knight 5, froglok yun shaman 5, a trakaraptor 20, petrifier cockatrice 20 and 1 more | 20 | 1.09 | 450 | 20 | emulator data only, low |
| Kaiaren | 52-52 | fixed | g95105: 356806 |  | 100 | 0.39 | 1200 | 15 | emulator data only, low |
| Crusader Vragor | 60-60 | fixed (later era) | g95106: 356807 |  | 100 | 0 | 7200 | - | emulator data only, low |
| Iksar mercenary | 35-38 | fixed | g95142: 356632 |  | 100 | 0.39 | 450 | - | emulator data only, low |
| a stoneleer cockatrice | 37-37 | stationaryPlaceholder | g95055: 356648, 356656, 356657 | petrifier cockatrice 33, a stonegazer cockatrice 34 | 33 | 0.39 | 450 | - | emulator data only, low |
| Champion Thenrin | 50-50 | linkedPool | g95004: 356805, 368261, 368262 and 7 more | Bloodeye 2, froglok forager 71, Champion Arlek 2, Commander Sils 2, Crusader Zoglic 2, Dragontail 1 and 10 more | 1 | 0 | 1 | 2, 1, 3, 4, 5, 6 | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: trakanon/Crusader_Vragor.lua:16 | Zhaoku (95184) | -1801, -2260, -365 | 0 |
| takp-quests: trakanon/Kaiaren.lua:18 | Kaiaren (95040) | 2470, 306, -339 | 0 |
| peq-quests: trakanon/Bloodeye.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Champion_Arlek.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Champion_Thenrin.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Commander_Sils.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Crusader_Vragor.pl:20 | Zhaoku (95184) | -1801, -2260, -365 | 0 |
| peq-quests: trakanon/Crusader_Zoglic.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Doom.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Dragontail.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Dreadlord_Dekir.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Dreadlord_Fanrik.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Ebon_lotus.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Ffroaak.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Flayhte.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Hangman.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Harbinger_Dronik.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Harbinger_Josk.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Hierophant_Ixyl.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Keeper_Lasnik.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Keeper_Sepsis.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Klok_Denris.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Knight_Dragol.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Master_Fasliw.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Oracle_Froskil.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Partisan_Yinlen.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Sigra.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Silvermane.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Squire_Glik.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Throkkok.pl:30 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Thruke.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Titail_Sinok.pl:40 | unresolved (computed) | ?, ?, ? | 0 |
| peq-quests: trakanon/Vessel_Fryn.pl:30 | unresolved (computed) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 16 | random | picks any other waypoint | 172 | 588 | 86, 117, 161 | 23 |
| 21 | random | picks any other waypoint | 93 | 314 | 56 | 25 |
| 20 | random | picks any other waypoint | 102 | 357 | 5 | 24 |
| 19 | random | picks any other waypoint | 161 | 306 | none | 41 |
| 17 | random | picks any other waypoint | 138 | 326 | none | 30 |
| 18 | random | picks any other waypoint | 55 | 239 | none | 9 |
| 8 | patrol | reverses at each end | 99 | 819 | none | 2 |
| 2 | patrol | reverses at each end | 67 | 510 | none | 2 |
| 15 | patrol | reverses at each end | 5 | 334 | none | 1 |
| 1 | patrol | reverses at each end | 84 | 1118 | none | 2 |
| 3 | patrol | reverses at each end | 97 | 471 | none | 2 |
| 4 | patrol | reverses at each end | 97 | 415 | none | 2 |
| 5 | patrol | reverses at each end | 158 | 668 | none | 1 |
| 6 | patrol | reverses at each end | 117 | 364 | none | 1 |
| 7 | patrol | reverses at each end | 80 | 691 | none | 2 |
| 9 | patrol | reverses at each end | 59 | 612 | none | 1 |
| 10 | patrol | reverses at each end | 65 | 567 | none | 2 |
| 11 | patrol | reverses at each end | 56 | 476 | none | 2 |
| 12 | patrol | reverses at each end | 70 | 967 | none | 1 |
| 13 | random | picks any other waypoint | 18 | 1423 | none | 1 |
| 14 | random | picks any other waypoint | 18 | 945 | none | 1 |

## Problems found

weightSum 9, floorMismatch 28, duplicatePoint 6. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
