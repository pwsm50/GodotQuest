# Northern Felwithe (`felwithea`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 69 | 60 |
| Path grids | 7 (334 waypoints) | 7 |
| Same place within 5 units | 57 | |
| Groups with several entries | 0 of 68 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 14 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 39, guard 14, questNpc 8, trainer 3, invisibleTrigger 2, banker 2, named 1.

Respawn seconds in TAKP: 1200 (54), 1440 (14), 10800 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 69 of 69 TAKP points. The next best convention supports 42. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 51 have geometry overhead, and 69 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/felwithe) (original date not shown, page edited by its current maintainer Aug 26th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Northern_Felwithe) zone page timer: 24:00. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 24:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Elytan Rantas | 61010 | 40 | 41, -672, -10 | - |
| Seria Woodwind | 61015 | 40 | -14, -196, -18 | - |
| Seleni Treekeeper | 61016 | 40 | -5, -254, 4 | - |
| Terren Starwatcher | 61017 | 40 | 15, -426, 0 | - |
| Terri Woodshape | 61018 | 40 | 0, -456, 0 | - |
| Allia Moondancer | 61019 | 40 | 0, -444, 0 | - |
| Celest Palestream | 61020 | 40 | 26, -444, 0 | - |
| Wellin Brookleap | 61021 | 40 | 26, -456, 0 | - |
| Assa Leafwind | 61022 | 40 | 28, -466, 0 | - |
| Bedida Claygrinder | 61028 | 40 | 104, -422, 17 | - |
| Serenica Greenfinger | 61029 | 40 | 147, -454, 4 | - |
| Alladria Skyetcher | 61030 | 40 | 129, -413, 4 | - |
| Feraniel Leafsway | 61031 | 40 | 80, -345, 4 | - |
| Nerrisia Irontree | 61032 | 50 | -87, -394, 18 | - |
| Tanalin Silverkale | 61033 | 50 | 117, -413, 18 | - |
| Tam Slyspan | 61040 | 40 | 245, -702, -20 | - |
| Fishmonger Jassa | 61041 | 40 | 162, -587, -10 | - |
| Rolyn Longwalker | 61042 | 40 | 4, -383, 4 | - |
| Merchant Silspin | 61043 | 40 | 242, -605, -10 | - |
| Merchant Tyslin | 61044 | 40 | 107, -438, 18 | - |
| Merchant Issynal | 61045 | 40 | 147, -411, 18 | - |
| Merchant Longarrow | 61046 | 40 | -69, -341, 4 | - |
| Merchant Dantree | 61047 | 40 | -69, -412, 4 | - |
| Opal Leganyn | 61048 | 40 | -79, -412, 4 | - |
| Tolis Fearnone | 61049 | 40 | -104, -338, 4 | - |
| Inkeeper Freegraze | 61050 | 40 | 147, -373, 4 | - |
| Fishmonger Issa | 61051 | 40 | 258, -625, -10 | - |
| Wela Muselender | 61052 | 40 | 102, -342, 4 | - |
| Tyle Songwhisper | 61053 | 40 | 76, -367, 4 | - |
| Merchant Sorintal | 61054 | 40 | 136, -414, 4 | - |
| Merchant Deerchaser | 61055 | 40 | 148, -455, 18 | - |
| Merchant Tearlan | 61056 | 40 | -78, -384, 4 | - |
| Merchant Irontree | 61057 | 40 | -105, -383, 4 | - |
| Merchant Silverkale | 61058 | 40 | -89, -435, 4 | - |
| Merchant Tissan | 61059 | 40 | -121, -358, 4 | - |
| Merchant Silvenspin | 61060 | 40 | 106, -453, 4 | - |
| Banker Rylisan | 61061 | 40 | -33, -440, 4 | - |
| Banker Tintal | 61062 | 40 | -49, -452, 4 | - |
| Tylar Windspirit | 61063 | 40 | 7, -255, 4 | - |
| Isyna Firspanyl | 61064 | 40 | 2, -467, 0 | - |
| Laernian Caelael | 61065 | 25 | 38, -5, 4 | - |

## Trainers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Tynkale | 61024 | 61 | 11, -327, 12 | - |
| Yeolarn Bronzeleaf | 61025 | 61 | 13, -434, 0 | - |
| General Jyleel | 61026 | 61 | 17, -197, -18 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Allmayn | 61005 | 38-42 | 27, -162, 4 | - |
| Guard Kiston | 61072 | 38-42 | -117, -216, -7 | 17 |
| Guard Hutian | 61074 | 38-42 | 8, -569, 4 | 1 |
| Guard Wisnyw | 61075 | 38-42 | 14, -46, 3 | - |
| Guard Crucorn | 61077 | 38-42 | -49, -439, 4 | - |
| Guard Evital | 61078 | 38-42 | -63, -443, 4 | - |
| Guard Legver | 61079 | 38-42 | 0, -41, 4 | 4 |
| Guard Lovayn | 61081 | 38-42 | 55, -155, 32 | 15 |
| Guard Trerun | 61082 | 38-42 | -7, -644, 46 | 16 |
| Guard Mystan | 61083 | 38-42 | 1, -186, 4 | 3 |
| Guard Meadom | 61084 | 38-42 | -13, -46, 3 | - |
| Lieutenant Rosaed | 61085 | 41-43 | 163, -139, 60 | - |
| Guard Settine | 61086 | 38-42 | -23, -162, 4 | - |
| Guard Jassong | 61087 | 38-42 | 95, -304, 4 | 2 |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Tolkar Parlone | 61011 | 35 | -63, -690, -10 | - |
| Challice | 61012 | 30 | -13, -261, -12 | - |
| Elia the Pure | 61013 | 55 | 247, -712, -21 | - |
| Arrias Arcanum | 61027 | 40 | 21, -291, -12 | - |
| Merchant Nora | 61034 | 35 | 144, -413, 4 | - |
| Lord Nethryn | 61066 | 61 | 155, -341, 4 | - |
| Soulbinder Elendalira | 61067 | 1 | 0, -224, 4 | - |
| Tacar Tissleplay | 61069 | 25 | -89, -325, 3 | - |

## Do not render

_ (61008, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Arrias Arcanum | 40-40 | fixed (later era) | g61027: 331520 |  | 100 | 0 | 10800 | - | emulator data only, low |
| Priest of Discord | 50-50 | fixed | g61071: 331567 |  | 100 | 1.82 | 1200 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: felwithea/Inkeeper_Freegraze.lua:6 | Tolon Nurbyte (61095) | -343, 155, 17 | 0 |
| peq-quests: felwithea/Inkeeper_Freegraze.lua:4 | Tolon Nurbyte (61095) | -343, 155, 17 | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 4 | circular | after the last waypoint it goes to the first | 77 | 194 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 30 | 217 | none | 1 |
| 2 | circular | after the last waypoint it goes to the first | 27 | 95 | none | 1 |
| 15 | patrol | reverses at each end | 54 | 198 | none | 1 |
| 16 | patrol | reverses at each end | 76 | 386 | none | 1 |
| 17 | patrol | reverses at each end | 47 | 156 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 23 | 100 | none | 1 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
