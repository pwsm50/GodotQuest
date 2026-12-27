# Rivervale (`rivervale`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 125 | 111 |
| Path grids | 8 (389 waypoints) | 14 |
| Same place within 5 units | 97 | |
| Groups with several entries | 17 of 109 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 19 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 43, guard 19, mob 19, trainer 18, named 17, questNpc 7, invisibleTrigger 1, banker 1.

Respawn seconds in TAKP: 1200 (114), 240 (10), 10800 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 115 of 125 TAKP points. The next best convention supports 31. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

10 points are in water, 82 have geometry overhead, and 122 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/rivervale.html) (text 04/10/02, map 04/26/02). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Rivervale) zone page timer: 22:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 22:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Fralith Thornbush | 19017 | 45 | -47, -379, -12 | - |
| Slim Waterman | 19020 | 45 | -229, -386, -14 | - |
| Misty Valefriend | 19021 | 35 | -224, -379, -18 | - |
| Alice Sweetoven | 19022 | 35 | -229, -420, -14 | - |
| Blippo Stumbletoe | 19023 | 45 | -205, -415, -14 | - |
| Frappy Slimfinger | 19024 | 45 | -208, -359, -14 | - |
| Gilth Harvester | 19025 | 35 | -207, -349, -14 | - |
| Altha Shadowjumper | 19026 | 35 | -245, -359, -14 | - |
| Torth Largefoot | 19027 | 45 | -29, -383, -12 | - |
| Staria Longhair | 19028 | 35 | -60, -407, -12 | - |
| Bumpy Quickfinger | 19029 | 45 | -74, -408, -12 | - |
| Teelie Meegles | 19031 | 25 | 32, -122, 2 | - |
| Uma Sweetcookie | 19033 | 30 | -181, -150, -10 | - |
| Joana Jinklebelly | 19034 | 30 | -232, -81, -22 | - |
| Gerb Jinklebelly | 19035 | 30 | -210, -76, -22 | - |
| Frankle Ironhair | 19036 | 30 | -250, -106, -18 | - |
| Betty Brickbaker | 19037 | 30 | -228, -203, -2 | - |
| Yola Sweetcookie | 19038 | 30 | -219, -188, -2 | - |
| Burtle Barrelbelly | 19039 | 30 | -36, -173, 14 | - |
| Marta Claytoe | 19040 | 30 | -159, -89, -10 | - |
| Bipdo Hargin | 19041 | 35 | -221, -67, -22 | - |
| Jimji Bottletoe | 19042 | 35 | -260, -117, -18 | - |
| Bartle Barnick | 19043 | 35 | -141, -357, -10 | - |
| Kevlin Diggs | 19049 | 35 | -155, -226, 5 | 30 |
| Twippie Diggs | 19050 | 30 | -115, -210, 2 | - |
| Meeka Diggs | 19051 | 31 | -17, -242, 2 | - |
| Kizzie Mintopp | 19066 | 35 | -228, -216, -2 | - |
| Byl Babbinsbort | 19067 | 35 | -145, -113, -10 | - |
| Bimble Babbinsbort | 19068 | 35 | -161, -117, -22 | - |
| Donlo Goobler | 19069 | 20 | 86, -172, 4 | - |
| Gaffin Deeppockets | 19070 | 45 | -52, -177, 40 | - |
| Crista Tagglefoot | 19072 | 45 | -68, -381, -12 | - |
| Bodbin Gimple | 19074 | 35 | -79, -369, -10 | - |
| Pipple Purpleroot | 19077 | 45 | -245, -350, -14 | - |
| Daleen Leafsway | 19079 | 35 | -86, -342, -10 | - |
| bag merchant | 19080 | 35 | 208, -213, 2 | - |
| Wibble Bramblebush | 19081 | 30 | 6, -328, -4 | - |
| dock merchant | 19082 | 35 | 203, -215, 2 | - |
| Fiddy Bobick | 19083 | 35 | 18, -417, -6 | 27 |
| Mac Deeppockets | 19087 | 30 | -63, -187, 2 | - |
| Flyndia Deeppockets | 19089 | 30 | -48, -206, 2 | - |
| Ilscent Tagglefoot | 19102 | 50 | -28, -418, -12 | - |
| Rantho Goobler | 19105 | 37 | 85, -139, 4 | - |
| Charlotte Diggs | 19106 | 35 | -182, -233, 2 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Beek Guinders | 19016 | 61 | -223, -386, -12 | - |
| Hendi Mrubble | 19019 | 61 | -230, -379, -18 | - |
| Gapeers Johhanis | 19030 | 61 | -237, -421, -14 | - |
| Kaya Cloudfoot | 19044 | 61 | -264, -312, -10 | - |
| Megosh Thistlethorn | 19045 | 61 | -27, -439, -12 | - |
| Reebo Leafsway | 19052 | 61 | -85, -353, -10 | 29 |
| Uner Gnarltrunk | 19053 | 61 | -124, -393, -10 | - |
| Hibbs Rootenpaw | 19054 | 61 | -36, -424, -12 | - |
| Marshal Anrey | 19055 | 61 | 99, -136, 38 | - |
| Marshal Ghobber | 19056 | 61 | 126, -204, 4 | - |
| Marshal Lanena | 19057 | 61 | 90, -173, 38 | - |
| Sheriff Roglio | 19058 | 61 | 92, -152, 46 | - |
| Toelia Snuckery | 19059 | 61 | -27, -197, 14 | - |
| Rueppy Kutpurse | 19060 | 61 | -86, -203, 2 | - |
| Hebber Druneny | 19061 | 61 | -91, -200, 14 | - |
| Lendel Deeppockets | 19062 | 61 | -50, -188, 40 | - |
| Hendi Mrubble | 19063 | 61 | -230, -379, -18 | - |
| Thekela Meepup | 19064 | 61 | -251, -332, -10 | - |
| Gapeers Johhanis | 19065 | 61 | -237, -421, -14 | - |
| Uner Gnarltrunk | 19071 | 61 | -124, -393, -10 | - |
| Reebo Leafsway | 19075 | 61 | -85, -353, -10 | 29 |
| Jano Jinglebelly | 19076 | 61 | -218, -329, -14 | - |
| Hibbs Rootenpaw | 19086 | 61 | -36, -424, -12 | - |
| Thekela Meepup | 19092 | 61 | -251, -332, -10 | - |
| Rueppy Kutpurse | 19096 | 61 | -86, -203, 2 | - |
| Hebber Druneny | 19097 | 61 | -91, -200, 14 | - |
| Toelia Snuckery | 19099 | 61 | -27, -197, 14 | - |
| Lendel Deeppockets | 19100 | 61 | -50, -188, 40 | - |
| Beek Guinders | 19112 | 61 | -223, -386, -12 | - |
| Marshal Ghobber | 19114 | 61 | 126, -204, 4 | - |
| Marshal Lanena | 19117 | 61 | 90, -173, 38 | - |
| Marshal Anrey | 19119 | 61 | 99, -136, 38 | - |
| Sheriff Roglio | 19120 | 61 | 92, -152, 46 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Deputy Raynin | 19002 | 30 | -208, -295, -10 | 4 |
| Deputy Kapop | 19003 | 31 | 255, -318, 2 | 5 |
| Deputy Chopo | 19004 | 22 | -275, -343, -10 | - |
| Deputy Quillto | 19005 | 21 | -81, -258, 2 | - |
| Deputy Leeot | 19006 | 30 | 124, -220, 2 | - |
| Deputy Rollin | 19007 | 38 | -142, -171, 2 | - |
| Deputy Banto | 19008 | 25 | 247, -201, 2 | - |
| Deputy Regno | 19009 | 29 | 85, -171, 40 | - |
| Deputy Antana | 19010 | 28 | 58, -160, -2 | - |
| Deputy Sertlin | 19011 | 20 | 58, -148, -2 | - |
| Deputy Percin | 19012 | 37 | 162, -148, 5 | - |
| Deputy Higrin | 19013 | 35 | -8, -46, 2 | - |
| Deputy Goltin | 19014 | 32 | 46, -51, 2 | - |
| Deputy Dopkin | 19073 | 33 | -235, -329, -14 | - |
| Deputy Millin | 19107 | 25 | 105, -146, 4 | - |
| Deputy Higley | 19108 | 9 | 317, -342, 2 | - |
| Deputy Shelmy | 19109 | 22 | -248, -134, -14 | - |
| Deputy Tonlo | 19110 | 19 | 90, -135, 40 | - |
| Deputy Lowmot | 19111 | 37 | 130, -146, 4 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Dalorio Blistbobble | 19018 | 61 | 112, -203, 4 | - |
| Soulbinder Hoggle Grubbytoe | 19032 | 1 | 160, -99, 2 | - |
| Shakey Scarecrow | 19046 | 30 | -139, -409, -7 | - |
| Blinza Toepopal | 19088 | 10 | -48, -176, 2 | - |
| Ace Slighthand | 19090 | 15 | -59, -190, 14 | - |
| Mayor Gubbin | 19104 | 50 | 95, -161, 46 | - |
| Silna Songsmith | 19113 | 25 | 150, -149, 3 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a trout | mob | 19047 | 1-1 | 10 |
| a large piranha | animal | 19118 | 4-6 | 7 |
| a young halfling | mob | 19101, 19181 | 1-1 | 6 |
| a sage apprentice | mob | 19085 | 38-42 | 2 |
| a tavern patron | mob | 19093 | 9-11 | 2 |
| a halfling mother | mob | 19095 | 4-6 | 2 |
| a shady halfling | mob | 19078 | 9-11 | 1 |
| a halfling grandpa | mob | 19098 | 3-5 | 1 |
| a halfling grandma | mob | 19134 | 3-5 | 1 |
| a halfling acolyte | mob | 19139 | 9-11 | 1 |

## Do not render

_ (19179, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Large Piranha | 4-6 | roamingPlaceholder | g222412: 368059, 368060, 368061 and 4 more | Chomper 5, a trout 45, a large piranha 50 | 50 | 3.3 | 240 | 31 | emulator data only, low |
| Chomper | 1-3 | roamingPlaceholder | g222412: 368059, 368060, 368061 and 4 more | Large Piranha 50, a trout 45, a large piranha 50 | 5 | 0.33 | 240 | 31 | emulator data only, low |
| Nillipuss | 15-15 | fixed | g19015: 358942 |  | 100 | 0.94 | 10800 | 11 | emulator data only, low |
| Shayde Higginsbot | 15-15 | fixed | g19048: 348621 |  | 100 | 0.94 | 1200 | 25 | emulator data only, low |
| Innkeep | 40-40 | fixed | g19084: 348657 |  | 100 | 0.94 | 1200 | - | emulator data only, low |
| Bouncer Bigboot | 31-31 | fixed | g19091: 348664 |  | 100 | 0.94 | 1200 | - | emulator data only, low |
| Bouncer Bogglebin | 30-30 | fixed | g19094: 348667 |  | 100 | 0.94 | 1200 | - | emulator data only, low |
| Hobb Tagglefoot | 15-15 | fixed | g19103: 348680 |  | 100 | 0.94 | 1200 | - | emulator data only, low |
| Mangler | 2-2 | fixed | g19115: 348575 |  | 100 | 0.94 | 1200 | - | emulator data only, low |
| Priest of Discord | 50-50 | fixed | g19116: 348691 |  | 100 | 0.94 | 1200 | - | emulator data only, low |
| Shutter Silentstep | 18-22 | fixed | g19137: 348644 |  | 100 | 0.94 | 1200 | - | emulator data only, low |
| Nyla Gubbin | 4-6 | fixed | g19143: 348672 |  | 100 | 0.94 | 1200 | - | emulator data only, low |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 5 | circular | after the last waypoint it goes to the first | 80 | 48 | none | 1 |
| 4 | circular | after the last waypoint it goes to the first | 56 | 48 | none | 1 |
| 31 | circular | after the last waypoint it goes to the first | 25 | 155 | 1, 2, 3, 4, 5, 6, 7, 8 and 17 more | 10 |
| 25 | circular | after the last waypoint it goes to the first | 29 | 25 | none | 1 |
| 30 | circular | after the last waypoint it goes to the first | 16 | 34 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 134 | 57 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 7 | 44 | none | 1 |
| 11 | randomPath | picks a random waypoint and follows the list to it | 42 | 124 | none | 1 |

## Problems found

weightSum 17, duplicatePoint 4. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
