# Neriak Foreign Quarter (`neriaka`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of 1999 behaviour.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 58 | 59 |
| Path grids | 11 (267 waypoints) | 11 |
| Same place within 5 units | 55 | |
| Groups with several entries | 1 of 58 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 4 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: merchant 32, named 14, guard 8, invisibleTrigger 2, questNpc 2.

Respawn seconds in TAKP: 1200 (43), 640 ± 32 (10), 400 (5). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 58 of 58 TAKP points. The next best convention supports 22. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 58 have geometry overhead, and 58 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/neriak) (original date not shown, page edited by its current maintainer Aug 18th, 2020, so it is not firm period evidence). The type list could not be read. 

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

[EQL Wiki](https://eqlwiki.com/Neriak_Foreign_Quarter) zone page timer: not given. The same wiki's [timer table](https://eqlwiki.com/Zone_Spawn_Timers) says 24:00, and warns that it is unreliable. TAKP's most common timer is 1200 s.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Putad | 40000 | 40 | -212, -294, 20 | - |
| Ungia | 40008 | 40 | -203, -278, 20 | - |
| Mordant Tather | 40027 | 40 | 130, -174, 4 | - |
| Jasma Tather | 40028 | 40 | 147, -186, 4 | - |
| Canarie | 40029 | 40 | -267, -171, 5 | - |
| Kruna | 40033 | 40 | -307, -455, 21 | - |
| Smaka | 40034 | 40 | -334, -106, 6 | - |
| Vala Tanbor | 40037 | 40 | 210, -214, 3 | - |
| ChonChon | 40038 | 40 | 147, -91, 5 | - |
| The Gobbler | 40040 | 40 | -322, -124, 6 | - |
| Tal Drana | 40042 | 40 | 106, -250, 4 | - |
| Putad | 40043 | 40 | -212, -294, 20 | - |
| Damar Nislan | 40048 | 40 | 177, -195, 18 | - |
| Bull Crusher | 40049 | 40 | -389, -251, 6 | - |
| Wiska | 40050 | 40 | 159, -103, 20 | - |
| Palais Derekor | 40053 | 40 | 206, -110, 4 | - |
| Tala Felton | 40054 | 40 | 136, -97, 18 | - |
| Darien Felton | 40055 | 40 | 136, -92, 3 | - |
| Gambel Quick | 40056 | 40 | 253, -59, 18 | - |
| Tanai Tanbor | 40057 | 40 | 215, -241, 31 | - |
| Sera Buelle | 40058 | 40 | 255, -262, 32 | 23 |
| Uawn Betell | 40059 | 40 | 246, -227, 17 | 24 |
| Yala Thiss | 40060 | 40 | 242, -264, 3 | 25 |
| Dran `slug` Rembor | 40061 | 40 | 210, -243, 3 | - |
| Farlain Stonethrower | 40062 | 40 | 200, -56, 2 | - |
| Slunga | 40065 | 40 | -335, -193, 5 | - |
| Sal Drana | 40066 | 40 | 106, -237, 4 | - |
| Jarvah | 40068 | 40 | -221, -365, 8 | - |
| Bronk | 40069 | 40 | -241, -387, 8 | - |
| Relgor | 40089 | 37 | -330, -352, 23 | - |
| Ghrag | 40098 | 36 | -259, -260, 6 | - |
| Thrack | 40100 | 40 | -291, -455, 21 | - |
| Namarg | 40102 | 32 | -277, -425, 20 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Guard Swang | 40046 | 35 | -253, -289, 20 | 20 |
| Guard Quexill | 40047 | 35 | -112, -24, 45 | 17 |
| Guard Q`Tentu | 40051 | 35 | -3, -60, 3 | 19 |
| Guard Tolax | 40063 | 35 | 0, -109, 3 | 21 |
| Guard Lumpin | 40067 | 18 | -558, -417, 23 | 26 |
| Guard F`Lok | 40081 | 35 | -189, -121, 32 | 18 |
| Guard N`Mar | 40085 | 35 | -14, 0, 3 | - |
| Guard To`Biath | 40116 | 35 | 15, 0, 3 | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Uglan | 40030 | 50 | -371, -316, 6 | - |
| Pungla | 40088 | 15 | -336, -339, 3 | 22 |

## Do not render

TimerTwo (40092, race 127, body type 66), TimerOne (40093, race 127, body type 66).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| X`Ta Timpi | 40-40 | fixed (later era) | g40001: 342240 |  | 100 | 0 | 1200 | - | emulator data only, low |
| X`Ta Tompi | 40-40 | fixed (later era) | g40002: 342241 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Rolynn B`Div | 10-10 | fixed | g40003: 342195 |  | 100 | 1.85 | 640 ± 32 | 1 | emulator data only, low |
| Soulbinder Nola Z`Ret | 1-1 | fixed (later era) | g40007: 342242 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Capee | 50-50 | fixed | g40031: 342204 |  | 100 | 1.85 | 400 | - | emulator data only, low |
| Divn L`Crit | 45-45 | fixed | g40032: 342231 |  | 100 | 1.85 | 1200 | - | emulator data only, low |
| Svunsa | 50-50 | fixed | g40035: 342203 |  | 100 | 1.85 | 400 | - | emulator data only, low |
| X`Ta Tempi | 40-40 | fixed (later era) | g40044: 342239 |  | 100 | 0 | 1200 | - | emulator data only, low |
| Psal G`Noir | 40-40 | fixed | g40052: 342229 |  | 100 | 1.85 | 1200 | - | emulator data only, low |
| Lisv D`Unnar | 40-40 | fixed | g40064: 342230 |  | 100 | 1.85 | 1200 | - | emulator data only, low |
| Oosa Shadowthumper | 42-42 | fixed | g40090: 342196 |  | 100 | 1.85 | 1200 | - | emulator data only, low |
| Jacker | 44-44 | fixed | g40094: 342197 |  | 100 | 1.85 | 1200 | - | emulator data only, low |
| Karnan | 47-47 | fixed | g40097: 342198 |  | 100 | 1.85 | 400 | - | emulator data only, low |
| Mrak | 48-48 | fixed | g40103: 342212 |  | 100 | 1.85 | 400 | - | emulator data only, low |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 26 | circular | after the last waypoint it goes to the first | 26 | 69 | none | 1 |
| 1 | circular | after the last waypoint it goes to the first | 33 | 60 | none | 1 |
| 22 | circular | after the last waypoint it goes to the first | 12 | 56 | none | 1 |
| 25 | circular | after the last waypoint it goes to the first | 17 | 23 | none | 1 |
| 24 | circular | after the last waypoint it goes to the first | 13 | 32 | none | 1 |
| 23 | circular | after the last waypoint it goes to the first | 13 | 33 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 33 | 46 | none | 1 |
| 21 | circular | after the last waypoint it goes to the first | 28 | 98 | none | 1 |
| 20 | circular | after the last waypoint it goes to the first | 25 | 116 | none | 1 |
| 18 | circular | after the last waypoint it goes to the first | 35 | 156 | none | 1 |
| 19 | circular | after the last waypoint it goes to the first | 32 | 65 | none | 1 |

## Problems found

weightSum 1. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No 1999 server data was found.
- Which entries were added by patches between March 1999 and the emulator target date.
