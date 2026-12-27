# Chardok (`chardok`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 598 | 370 |
| Path grids | 36 (719 waypoints) | 16 |
| Same place within 5 units | 443 | |
| Groups with several entries | 157 of 197 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 376 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 465, guard 99, invisibleTrigger 15, named 11, empty 4, questNpc 2, banker 1, merchant 1.

Respawn seconds in TAKP: 1168 (479), 1558 (75), 934 (24), 1800 (6), 60 (5), 300 (5), 7200 (3), 935 (1). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 597 of 598 TAKP points. The next best convention supports 54. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 598 have geometry overhead, and 598 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/chardok.html) (text 04/24/02, map 01/01/03). Listed types with no name match in either database: none. Listed notable NPCs with no match: Grand Advisor Zum'ull, Grand Herbalist Makha, The Wraith of a Fallen Di'zok Hero.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Merchants and bankers

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Vault Master Shu`zo | 103099 | 4 | -62, -123, -253 | - |
| Haggle Baron Dry`dn | 103100 | 40 | -92, 351, -294 | - |

## Guards

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| a Treasury Guard | 103044 | 51 | -15, -168, -254; -58, -225, -254; -14, -219, -254 and 5 more | - |
| Di`zok royal guard | 103063 | 52-54 | -777, 882, -203; -777, 930, -203; -903, 915, -203 and 49 more | 17, 18, 16, 14 |
| Captain Di`ouz | 103064 | 53 | 167, 378, 76; -201, -14, -133 | - |
| a Royal Library Guard | 103074 | 55 | -787, 984, -214; -847, 1081, -213; -883, 983, -174 and 1 more | - |
| Di`zok elite guard | 103090 | 55 | -578, 685, -133; -476, 674, -133; -534, 684, -133 | - |
| a Slaveblock Guard | 103115 | 51 | -227, -77, -274 | - |
| Di`zok royal guard | 103201 | 49-51 | -363, 340, -115; -535, 684, -136; -428, 815, -136 and 19 more | 32 |
| Di`zok royal guard | 103202 | 52-54 | -531, 855, -136; -633, 977, -136; -410, 995, -136 and 63 more | 33, 34, 35, 37 |
| Di`zok royal guard | 103246 | 48-52 | -577, 1244, -154; -410, 995, -134; -534, 975, -154 and 3 more | - |

## Quest and dialogue NPCs

| NPC | Type ID | Level | Places (/loc Y, X, Z) | Grid |
| --- | --- | --- | --- | --- |
| Herald Telcha | 103027 | 4 | -30, 860, 103 | - |
| Niblek | 103125 | 10 | 506, -106, -290 | - |

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a chardoki golem | mob | 103086, 103186 | 45-52 | 131 |
| a sarnak janissary | mob | 103192, 103244 | 45-49 | 121 |
| a sarnak aruspex | mob | 103177 | 45-49 | 119 |
| a sarnak aruspice | mob | 103180 | 48-52 | 119 |
| a sarnak caedosaur | mob | 103182 | 45-49 | 119 |
| a sarnak myrmidon | mob | 103183 | 48-52 | 119 |
| a sarnak templar | mob | 103184 | 45-49 | 119 |
| a sarnak accoucheur | mob | 103191 | 48-52 | 119 |
| a chokidai mangler | mob | 103127, 103204 | 44-48 | 112 |
| judicator of Di`zok | mob | 103072, 103198 | 49-54 | 111 |
| sorcerer of Di`zok | mob | 103151, 103197 | 48-54 | 110 |
| a chokidai lacerator | mob | 103203 | 47-51 | 110 |
| a Reanimated Partisan | mob | 103034 | 49-49 | 31 |
| a Sarnak Slavedriver | mob | 103013 | 51-51 | 28 |
| a Chokidai Mangler | mob | 103014 | 51-51 | 25 |
| a Reanimated Conscript | mob | 103018 | 47-47 | 24 |
| a Di`zok Partisan | mob | 103019 | 49-49 | 22 |
| a Shai`din Soultrapper | mob | 103030 | 44-44 | 18 |
| a Chokidai Whelp | mob | 103032 | 42-42 | 18 |
| a Di`zok Recruit | mob | 103033 | 45-45 | 18 |
| a Chokidai Sniffer | mob | 103035 | 45-45 | 18 |
| a Di`zok Underling | mob | 103036 | 43-43 | 18 |
| a Di`zok Conscript | mob | 103021 | 47-47 | 17 |
| a muddy slave | mob | 103042 | 8-8 | 15 |
| a soggy slave | mob | 103101 | 8-8 | 15 |
| an unhappy slave | mob | 103102 | 8-8 | 15 |
| a tired slave | mob | 103104 | 8-8 | 15 |
| a grumpy slave | mob | 103105 | 8-8 | 15 |
| a droopy slave | mob | 103106 | 8-8 | 15 |
| an enraged slave | mob | 103114 | 8-8 | 15 |
| a dirty slave | mob | 103123 | 8-8 | 15 |
| a skinny slave | mob | 103128 | 8-8 | 15 |
| a terrified slave | mob | 103131 | 8-8 | 15 |
| a sad slave | mob | 103139 | 8-8 | 15 |
| an insane slave | mob | 103140 | 8-8 | 15 |
| a gruff slave | mob | 103143 | 8-8 | 15 |
| an angry slave | mob | 103164 | 8-8 | 15 |
| a shivering slave | mob | 103167 | 8-8 | 15 |
| a miserable slave | mob | 103185 | 8-8 | 15 |
| a Sarnak Herb Collector | mob | 103012 | 55-55 | 14 |
| a Sarnak Slavemaster | mob | 103020 | 53-53 | 14 |
| a Chokidai Growler | mob | 103022 | 44-44 | 14 |
| a Chokidai Rootdigger | mob | 103002 | 55-55 | 13 |
| an Apprentice Herbalist | mob | 103004 | 53-53 | 13 |
| a Chokidai Herbsniffer | mob | 103152 | 55-55 | 13 |
| a chokidai sunderfiend | mob | 103166 | 52-52 | 13 |
| a Tortured Iksar Miner | mob | 103001 | 56-56 | 11 |
| an off duty Pitboss | mob | 103120, 103250 | 55-55 | 11 |
| a Sarnak pitboss | mob | 103007 | 55-55 | 10 |
| a Chokidai Bloodhound | mob | 103015 | 53-53 | 10 |
| a Shai`din Nightfear | mob | 103025 | 49-49 | 9 |
| a Sarnak Foreman | mob | 103010 | 56-56 | 8 |
| a Shai`din Partisan | mob | 103031 | 49-49 | 8 |
| a Di`zok Legionnaire | mob | 103048 | 49-49 | 8 |
| a Chokidai Fleshripper | mob | 103054 | 49-49 | 8 |
| a Di`zok Invoker | mob | 103083 | 44-44 | 8 |
| an off duty Slavemaster | mob | 103119 | 53-53 | 8 |
| an Enslaved Iksar Miner | mob | 103135 | 55-55 | 8 |
| a Di`zok Dragoon | mob | 103029 | 53-53 | 7 |
| a Di`zok Guardian | mob | 103061 | 55-55 | 7 |
| a Di`zok Sage | mob | 103078 | 55-55 | 7 |
| an Ancient Guardian | mob | 103129 | 56-56 | 7 |
| a Greater Guardian | mob | 103130 | 55-55 | 7 |
| a Di`zok Channeler | mob | 103026 | 49-49 | 6 |
| an off duty Researcher | mob | 103038 | 53-53 | 6 |
| a Di`zok Soldier | mob | 103039 | 47-47 | 6 |
| a Chokidai Wardog | mob | 103047 | 53-53 | 6 |
| a Reanimated Dragoon | mob | 103088 | 53-53 | 6 |
| a Reanimated Berserker | mob | 103093 | 55-55 | 6 |
| a Di`zok Cryptmaster | mob | 103094 | 53-53 | 6 |
| a Di`zok Gravebinder | mob | 103095 | 51-51 | 6 |
| an off duty Scribe | mob | 103118 | 55-55 | 6 |
| an off duty Overseer | mob | 103121 | 55-55 | 6 |
| a Chokidai Tearer | mob | 103024 | 49-49 | 5 |
| a Shai`din Bonecollector | mob | 103045 | 47-47 | 5 |
| a Shai`din Savant | mob | 103076 | 55-55 | 5 |
| an escaped slave | mob | 103097, 103122, 103248 | 8-8 | 5 |
| a Sarnak Dog Handler | mob | 103112 | 55-55 | 5 |
| an off duty Accountant | mob | 103117 | 56-56 | 5 |
| a Reanimated Champion | mob | 103144 | 51-51 | 5 |
| an Imperial Defender | mob | 103079 | 55-55 | 4 |
| a Shai`din Hemlock | mob | 103087 | 49-49 | 4 |
| a Chokidai Mauler | mob | 103108 | 56-56 | 4 |
| a Chokidai Pitfighter | mob | 103109 | 55-55 | 4 |
| a Sarnak Whipcracker | mob | 103147 | 55-55 | 4 |
| a Shai`din Conscript | mob | 103150 | 44-44 | 4 |
| a Shai`din Soldier | mob | 103181 | 47-47 | 4 |
| a Sarnak Overseer | mob | 103016 | 55-55 | 3 |
| a Chokidai Bonesnapper | mob | 103043 | 55-55 | 3 |
| a Di`zok Librarian | mob | 103077 | 55-55 | 3 |
| an imperial construct | mob | 103091 | 55-55 | 3 |
| a Chokidai Lasher | mob | 103098 | 55-55 | 3 |
| a ratman slave | mob | 103172 | 6-8 | 3 |
| a Shai`din Follower | mob | 103049 | 49-49 | 2 |
| a Lesser Guardian | mob | 103062 | 53-53 | 2 |
| a Dizok Researcher | mob | 103075 | 55-55 | 2 |
| a Di`zok Follower | mob | 103085 | 49-49 | 2 |
| a Di`zok Seer | mob | 103092 | 53-53 | 2 |
| a Shai`din Bloodomen | mob | 103096 | 55-55 | 2 |
| a Di`zok Myrmidon | mob | 103132 | 55-55 | 2 |
| a Di`zok Revealer | mob | 103146 | 51-51 | 2 |
| a Sarnak Physician | mob | 103153 | 55-55 | 2 |
| a Chokidai Sunderfiend | mob | 103154 | 56-56 | 2 |
| a Chokidai Terror | mob | 103155 | 55-55 | 2 |
| a froglok slave | mob | 103170 | 6-8 | 2 |
| an iksar slave | mob | 103171 | 6-8 | 2 |
| an iksar betrayer | mob | 103193 | 56-56 | 2 |
| a Dizok Sergeant | mob | 103000 | 53-53 | 1 |
| an apprentice lorekeeper | mob | 103003 | 56-56 | 1 |
| a Veteran Underboss | mob | 103005 | 56-56 | 1 |
| an Imperial Gravemaster | mob | 103006 | 53-53 | 1 |
| a Dizok Herbalist | mob | 103009 | 55-55 | 1 |
| an Imperial Inspector | mob | 103011 | 57-57 | 1 |
| a Di`zok Captain | mob | 103017 | 55-55 | 1 |
| a Veteran Drillmaster | mob | 103028 | 55-55 | 1 |
| a Wizened Herb Collector | mob | 103050 | 56-56 | 1 |
| an Imperial Courier | mob | 103057 | 56-56 | 1 |
| a Di`zok Jannisary | mob | 103058 | 55-55 | 1 |
| a Di`zok Warlord | mob | 103059 | 56-56 | 1 |
| a Alchemist`s Acolyte | mob | 103068 | 56-56 | 1 |
| an Imperial Advisor | mob | 103081 | 55-55 | 1 |
| a Sarnak myrmidon | mob | 103084 | 48-52 | 1 |
| a Shai`din Warlord | mob | 103103 | 56-56 | 1 |
| an apprentice kennelmaster | mob | 103107 | 56-56 | 1 |
| an Imperial Wardog | mob | 103110 | 56-56 | 1 |
| a Shai`din Jannisary | mob | 103111 | 55-55 | 1 |
| a Sarnak Manager | mob | 103113 | 55-55 | 1 |
| a Block Foreman | mob | 103116 | 55-55 | 1 |
| a Sarnak accoucheur | mob | 103124 | 48-52 | 1 |
| a Sarnak aruspex | mob | 103126 | 45-49 | 1 |
| an Imperial Interrogator | mob | 103133 | 56-56 | 1 |
| an Imperial Officer | mob | 103134 | 57-57 | 1 |
| an iksar collaborator | mob | 103136 | 55-55 | 1 |
| a Sarnak Underboss | mob | 103137 | 55-55 | 1 |
| an accused traitor | mob | 103138 | 30-30 | 1 |
| a crystal shard golem | mob | 103141 | 57-57 | 1 |
| a Dizok Observer | mob | 103142 | 55-55 | 1 |
| a Veteran Overseer | mob | 103149 | 56-56 | 1 |
| a Scarred Overseer | mob | 103156 | 55-55 | 1 |
| a sarnak arbiter | mob | 103175 | 52-52 | 1 |
| a Di`zok Aruspex | mob | 103188 | 55-55 | 1 |

## Do not render

The cries (103160, race 127, body type 67), The clang (103161, race 127, body type 67), The musty (103168, race 127, body type 67), The thick (103174, race 127, body type 67), The sounds (103176, race 127, body type 67), The earth (103178, race 127, body type 67), The stench (103187, race 127, body type 67), Clanging sounds (103196, race 127, body type 67), A mix (103210, race 127, body type 67), Your feet splash (103213, race 127, body type 67).

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Korucust`s Courier | 56-56 | stationaryPlaceholder (later era) | g103057: 327468 | an Imperial Courier 90 | 10 | 0 | 1168 | - | emulator data only, low |
| a Sarnak Overseer | 55-55 | stationaryPlaceholder (later era) | g103016: 327318 | a Chokidai Mangler 33, a Sarnak Slavemaster 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Sarnak Overseer | 55-55 | stationaryPlaceholder (later era) | g223293: 327367, 327371 | a Sarnak Slavedriver 33, a Chokidai Mangler 33 | 34 | 0 | 1168 | - | emulator data only, low |
| Interrogator Gi`mok | 55-55 | stationaryPlaceholder (later era) | g103133: 327467 | an Imperial Interrogator 75 | 25 | 0 | 1168 | - | emulator data only, low |
| Korocust | 56-62 | stationaryPlaceholder (later era) | g103134: 327474 | an Imperial Officer 90 | 10 | 0 | 1168 | - | partly corroborated, low |
| Korocust | 56-62 | fixed | g448207: 11449067 |  | 100 | 0.45 | 1168 | - | partly corroborated, low |
| Deathfang | 56-56 | stationaryPlaceholder (later era) | g103110: 327311 | an Imperial Wardog 75 | 25 | 0 | 1168 | - | emulator data only, low |
| Kennel Master Al`ele | 56-56 | stationaryPlaceholder (later era) | g103107: 327305 | an apprentice kennelmaster 80 | 20 | 0 | 1168 | - | emulator data only, low |
| a Chokidai Bonesnapper | 55-55 | stationaryPlaceholder (later era) | g103043: 327319 | a Chokidai Mangler 50 | 50 | 0 | 1168 | - | emulator data only, low |
| a Chokidai Bonesnapper | 55-55 | stationaryPlaceholder (later era) | g223302: 327323, 327330 | a Sarnak Slavedriver 25, a Chokidai Mangler 25, a Sarnak Slavemaster 25 | 25 | 0 | 1168 | - | emulator data only, low |
| Grand Advisor Zum`uul | 55-55 | stationaryPlaceholder (later era) | g103081: 327228 | an Imperial Advisor 80 | 20 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Follower | 49-49 | stationaryPlaceholder (later era) | g103049: 327494 | a Shai`din Hemlock 50 | 50 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Follower | 49-49 | stationaryPlaceholder (later era) | g223265: 327495 | a Reanimated Conscript 33, a Shai`din Hemlock 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Wizened Herb Collector | 56-56 | stationaryPlaceholder (later era) | g223236: 327531 | a Sarnak Herb Collector 50, a Alchemist`s Acolyte 25 | 25 | 0 | 1168 | - | emulator data only, low |
| Grand Herbalist Mak`ha | 56-56 | stationaryPlaceholder (later era) | g103009: 327520 | a Dizok Herbalist 75 | 25 | 0 | 1168 | - | emulator data only, low |
| Foreman Mirt`akk | 56-56 | stationaryPlaceholder (later era) | g103137: 327549 | a Sarnak Underboss 75 | 25 | 0 | 1168 | - | emulator data only, low |
| Foreman Ku`lul | 57-57 | stationaryPlaceholder (later era) | g103116: 327328 | a Block Foreman 75 | 25 | 0 | 1168 | - | partly corroborated, low |
| Queen Velazul Di`zok | 62-62 | fixed | g103055: 327388 |  | 100 | 0.45 | 7200 | - | partly corroborated, low |
| Overking Bathezid | 65-65 | fixed | g103056: 327389 |  | 100 | 0.45 | 7200 | - | partly corroborated, low |
| a Di`zok Jannisary | 55-55 | stationaryPlaceholder (later era) | g103058: 327464 | a Di`zok Myrmidon 50 | 50 | 0 | 1168 | - | emulator data only, low |
| a Di`zok Warlord | 56-56 | stationaryPlaceholder (later era) | g103059: 327463 | a Di`zok Seer 33, a Shai`din Jannisary 34 | 33 | 0 | 1168 | - | emulator data only, low |
| Drill Master Dih`roul | 54-54 | roamingPlaceholder (later era) | g103028: 327324 | a Veteran Drillmaster 70 | 30 | 0 | 1168 | 8 | partly corroborated, low |
| Di`zok royal guard | 48-54 | roamingPlaceholder (later era) | g223290: 327390, 327391, 327392 and 26 more | judicator of Di`zok 33, sorcerer of Di`zok 34 | 33 | 0 | 1558 | 17, 18, 16, 14, 15, 13, 12 | emulator data only, low |
| Di`zok royal guard | 48-54 | roamingPlaceholder (later era) | g223325: 327401, 327419, 327422 | sorcerer of Di`zok 50 | 50 | 0 | 1558 | 11 | emulator data only, low |
| Di`zok royal guard | 48-54 | fixed (later era) | g103063: 327404, 327416, 327418 and 8 more |  | 100 | 0 | 1558 | - | emulator data only, low |
| Di`zok royal guard | 48-54 | fixed (later era) | g223287: 327409 |  | 100 | 0 | 1558 | - | emulator data only, low |
| Di`zok royal guard | 48-54 | stationaryPlaceholder (later era) | g223286: 327423, 327443, 327449 and 1 more | judicator of Di`zok 50 | 50 | 0 | 1558 | - | emulator data only, low |
| Di`zok royal guard | 48-54 | stationaryPlaceholder (later era) | g223291: 327445 | judicator of Di`zok 33 | 67 | 0 | 1558 | - | emulator data only, low |
| Di`zok royal guard | 48-54 | stationaryPlaceholder (later era) | g223292: 368289, 368290, 368291 and 1 more | judicator of Di`zok 33, sorcerer of Di`zok 33 | 34 | 0 | 1558 | - | emulator data only, low |
| Di`zok royal guard | 48-54 | roamingPlaceholder | g448212: 11449091, 11449092, 11449093 and 63 more | sorcerer of Di`zok 25, judicator of Di`zok 15 | 60 | 17.84 | 1168 | 33, 34, 35, 37 | emulator data only, low |
| Di`zok royal guard | 48-54 | roamingPlaceholder | g448217: 11449138, 11449139, 11449140 and 19 more | a sarnak aruspex 12, a sarnak aruspice 12, a sarnak caedosaur 12, a sarnak myrmidon 12, a sarnak templar 11, a chardoki golem 5 and 2 more | 12 | 1.19 | 1168 | 32 | emulator data only, low |
| Captain Di`ouz | 53-53 | stationaryPlaceholder (later era) | g103000: 327226 | a Dizok Sergeant 60, Watch Sergeant Riz`oul 15 | 25 | 0 | 1168 | - | emulator data only, low |
| Captain Di`ouz | 53-53 | stationaryPlaceholder (later era) | g103017: 327473 | a Di`zok Captain 70, Watch Captain Hir`roul 20 | 10 | 0 | 1168 | - | emulator data only, low |
| Watch Sergeant Riz`oul | 52-52 | stationaryPlaceholder (later era) | g103000: 327226 | a Dizok Sergeant 60, Captain Di`ouz 25 | 15 | 0 | 1168 | - | emulator data only, low |
| Sarnak Collective Auditor | 56-56 | stationaryPlaceholder (later era) | g103113: 327325 | a Sarnak Manager 65 | 35 | 0 | 1168 | - | partly corroborated, low |
| Battle Master Ska`tu | 54-54 | stationaryPlaceholder (later era) | g223237: 327374 | Wraith of a Di`zok Hero 40, a Reanimated Berserker 40 | 20 | 0 | 1168 | - | emulator data only, low |
| a Alchemist`s Acolyte | 56-56 | stationaryPlaceholder (later era) | g223236: 327531 | a Sarnak Herb Collector 50, a Wizened Herb Collector 25 | 25 | 0 | 1168 | - | emulator data only, low |
| Underboss Myli`ki | 57-57 | stationaryPlaceholder (later era) | g103005: 327294 | a Veteran Underboss 70 | 30 | 0 | 1168 | - | partly corroborated, low |
| Wraith of a Di`zok Hero | 53-53 | stationaryPlaceholder (later era) | g223237: 327374 | Battle Master Ska`tu 20, a Reanimated Berserker 40 | 40 | 0 | 1168 | - | emulator data only, low |
| Watch Captain Hir`roul | 54-54 | stationaryPlaceholder (later era) | g103017: 327473 | a Di`zok Captain 70, Captain Di`ouz 10 | 20 | 0 | 1168 | - | partly corroborated, low |
| Observer Aq`touz | 52-52 | stationaryPlaceholder (later era) | g103142: 327500 | a Dizok Observer 70 | 30 | 0 | 1168 | - | partly corroborated, low |
| a Royal Library Guard | 55-55 | stationaryPlaceholder (later era) | g103076: 327235 | a Shai`din Savant 50 | 50 | 0 | 1168 | - | emulator data only, low |
| a Royal Library Guard | 55-55 | stationaryPlaceholder (later era) | g223323: 327237, 327242 | a Di`zok Librarian 33, a Di`zok Sage 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Royal Library Guard | 55-55 | stationaryPlaceholder (later era) | g223324: 327240 | a Dizok Researcher 33, a Di`zok Sage 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Dizok Researcher | 55-55 | stationaryPlaceholder (later era) | g103075: 327233 | a Shai`din Savant 50 | 50 | 0 | 1168 | - | emulator data only, low |
| a Dizok Researcher | 55-55 | stationaryPlaceholder (later era) | g223324: 327240 | a Royal Library Guard 33, a Di`zok Sage 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Di`zok Librarian | 55-55 | stationaryPlaceholder (later era) | g223323: 327237, 327242 | a Royal Library Guard 33, a Di`zok Sage 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Di`zok Librarian | 55-55 | stationaryPlaceholder (later era) | g103077: 327239 | a Di`zok Sage 50 | 50 | 0 | 1168 | - | emulator data only, low |
| Prince Selrach Di`zok | 61-61 | fixed | g103080: 327387 |  | 100 | 0.45 | 7200 | - | partly corroborated, low |
| Loremaster Piza`tak | 58-58 | stationaryPlaceholder (later era) | g103200: 327234 | an apprentice lorekeeper 65, Grand Lorekeeper Kino Shai`din 10 | 25 | 0 | 1168 | - | emulator data only, low |
| a Sarnak myrmidon | 48-52 | stationaryPlaceholder (later era) | g103084: 327458 | a chardoki golem 33, a chokidai mangler 34 | 33 | 0 | 1558 | - | emulator data only, low |
| a Di`zok Follower | 49-49 | stationaryPlaceholder (later era) | g103024: 327492 | a Reanimated Conscript 25, a Chokidai Tearer 25, a Di`zok Soldier 25 | 25 | 0 | 1168 | - | emulator data only, low |
| a Di`zok Follower | 49-49 | stationaryPlaceholder (later era) | g103146: 327497 | a Di`zok Soldier 25, a Shai`din Bonecollector 25, a Di`zok Revealer 25 | 25 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Hemlock | 49-49 | stationaryPlaceholder (later era) | g223259: 327488 | a Reanimated Partisan 20, a Di`zok Soldier 20, a Shai`din Bonecollector 20, a Shai`din Soldier 20 | 20 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Hemlock | 49-49 | stationaryPlaceholder (later era) | g103049: 327494 | a Shai`din Follower 50 | 50 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Hemlock | 49-49 | stationaryPlaceholder (later era) | g223265: 327495 | a Reanimated Conscript 33, a Shai`din Follower 33 | 34 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Hemlock | 49-49 | stationaryPlaceholder (later era) | g223264: 327496 | a Reanimated Conscript 25, a Chokidai Tearer 25, a Reanimated Partisan 25 | 25 | 0 | 1168 | - | emulator data only, low |
| Ancient Guardian | 57-57 | roamingPlaceholder (later era) | g103195: 327476 | The Bridge Keeper 30 | 70 | 0 | 1168 | 5 | partly corroborated, low |
| an imperial construct | 55-55 | roamingPlaceholder (later era) | g103141: 327587 | a crystal shard golem 50 | 50 | 0 | 1558 | 7 | emulator data only, low |
| an imperial construct | 55-55 | fixed (later era) | g103091: 327588, 327589 |  | 100 | 0 | 1558 | - | emulator data only, low |
| a Di`zok Seer | 53-53 | stationaryPlaceholder (later era) | g103059: 327463 | a Di`zok Warlord 33, a Shai`din Jannisary 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Di`zok Seer | 53-53 | stationaryPlaceholder (later era) | g103188: 327466 | a Shai`din Bloodomen 33, a Di`zok Aruspex 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Bloodomen | 55-55 | stationaryPlaceholder (later era) | g103188: 327466 | a Di`zok Seer 33, a Di`zok Aruspex 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Bloodomen | 55-55 | stationaryPlaceholder (later era) | g103132: 327469 | a Shai`din Warlord 33, a Di`zok Myrmidon 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Chokidai Lasher | 55-55 | stationaryPlaceholder (later era) | g103098: 327299 | a Sarnak pitboss 33, a Sarnak Whipcracker 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Chokidai Lasher | 55-55 | stationaryPlaceholder (later era) | g223320: 327300, 327303 | a Sarnak pitboss 33, a Sarnak Foreman 33 | 34 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Warlord | 56-56 | stationaryPlaceholder (later era) | g103132: 327469 | a Shai`din Bloodomen 33, a Di`zok Myrmidon 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Chokidai Mauler | 56-56 | stationaryPlaceholder (later era) | g223316: 327308, 327309, 327310 and 1 more | a Chokidai Pitfighter 50 | 50 | 0 | 1168 | - | emulator data only, low |
| a Chokidai Pitfighter | 55-55 | stationaryPlaceholder (later era) | g223316: 327308, 327309, 327310 and 1 more | a Chokidai Mauler 50 | 50 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Jannisary | 55-55 | stationaryPlaceholder (later era) | g103059: 327463 | a Di`zok Warlord 33, a Di`zok Seer 33 | 34 | 0 | 1168 | - | emulator data only, low |
| a Sarnak accoucheur | 48-52 | stationaryPlaceholder (later era) | g223289: 327455 | a Sarnak aruspex 33, a sarnak janissary 34 | 33 | 0 | 1558 | - | emulator data only, low |
| a Sarnak aruspex | 45-49 | stationaryPlaceholder (later era) | g223289: 327455 | a Sarnak accoucheur 33, a sarnak janissary 34 | 33 | 0 | 1558 | - | emulator data only, low |
| a Di`zok Myrmidon | 55-55 | stationaryPlaceholder (later era) | g103058: 327464 | a Di`zok Jannisary 50 | 50 | 0 | 1168 | - | emulator data only, low |
| a Di`zok Myrmidon | 55-55 | stationaryPlaceholder (later era) | g103132: 327469 | a Shai`din Bloodomen 33, a Shai`din Warlord 33 | 34 | 0 | 1168 | - | emulator data only, low |
| a crystal shard golem | 57-57 | roamingPlaceholder (later era) | g103141: 327587 | an imperial construct 50 | 50 | 0 | 1558 | 7 | emulator data only, low |
| An Iksar Trustee | 56-56 | stationaryPlaceholder (later era) | g103136: 327538 | an iksar collaborator 75 | 25 | 0 | 1168 | - | emulator data only, low |
| a Di`zok Revealer | 51-51 | stationaryPlaceholder (later era) | g103146: 327497 | a Di`zok Soldier 25, a Shai`din Bonecollector 25, a Di`zok Follower 25 | 25 | 0 | 1168 | - | emulator data only, low |
| a Di`zok Revealer | 51-51 | stationaryPlaceholder (later era) | g223263: 327499 | a Reanimated Conscript 25, a Di`zok Soldier 25, a Shai`din Bonecollector 25 | 25 | 0 | 1168 | - | emulator data only, low |
| a Sarnak Whipcracker | 55-55 | stationaryPlaceholder (later era) | g103147: 327297 | a Sarnak pitboss 33, a Chokidai Sunderfiend 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Sarnak Whipcracker | 55-55 | stationaryPlaceholder (later era) | g103098: 327299 | a Sarnak pitboss 33, a Chokidai Lasher 33 | 34 | 0 | 1168 | - | emulator data only, low |
| a Sarnak Whipcracker | 55-55 | stationaryPlaceholder (later era) | g223318: 327304 | a Sarnak pitboss 50 | 50 | 0 | 1168 | - | emulator data only, low |
| a Sarnak Whipcracker | 55-55 | stationaryPlaceholder (later era) | g223317: 327306 | a Sarnak pitboss 33, a Sarnak Foreman 33 | 34 | 0 | 1168 | - | emulator data only, low |
| a Veteran Overseer | 56-56 | stationaryPlaceholder (later era) | g103149: 327298 | a Scarred Overseer 33, Overseer Dal`guur 34 | 33 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Conscript | 44-44 | stationaryPlaceholder (later era) | g103150: 327506 | a Shai`din Nightfear 25, a Shai`din Soultrapper 25, a Di`zok Invoker 25 | 25 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Conscript | 44-44 | stationaryPlaceholder (later era) | g103019: 327513 | a Di`zok Partisan 33, a Shai`din Soultrapper 33 | 34 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Conscript | 44-44 | stationaryPlaceholder (later era) | g223258: 327516 | a Reanimated Conscript 25, a Di`zok Partisan 25, a Reanimated Partisan 25 | 25 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Conscript | 44-44 | stationaryPlaceholder (later era) | g223248: 327519 | a Di`zok Conscript 25, a Di`zok Channeler 25, a Reanimated Partisan 25 | 25 | 0 | 1168 | - | emulator data only, low |
| a Sarnak Physician | 55-55 | stationaryPlaceholder (later era) | g223315: 327316, 327317 | a Sarnak Dog Handler 50 | 50 | 0 | 1168 | - | emulator data only, low |
| a Chokidai Sunderfiend | 56-56 | stationaryPlaceholder (later era) | g103147: 327297 | a Sarnak pitboss 33, a Sarnak Whipcracker 33 | 34 | 0 | 1168 | - | emulator data only, low |
| a Chokidai Sunderfiend | 56-56 | stationaryPlaceholder (later era) | g223319: 327302 | a Sarnak pitboss 33, a Sarnak Foreman 33 | 34 | 0 | 1168 | - | emulator data only, low |
| a Chokidai Terror | 55-55 | stationaryPlaceholder (later era) | g223321: 327296, 327301 | a Sarnak Foreman 50 | 50 | 0 | 1168 | - | emulator data only, low |
| a Scarred Overseer | 55-55 | stationaryPlaceholder (later era) | g103149: 327298 | a Veteran Overseer 33, Overseer Dal`guur 34 | 33 | 0 | 1168 | - | emulator data only, low |
| Overseer Dal`guur | 57-57 | stationaryPlaceholder (later era) | g103149: 327298 | a Veteran Overseer 33, a Scarred Overseer 33 | 34 | 0 | 1168 | - | emulator data only, low |
| You hear | 60-60 | stationaryPlaceholder (later era) | g103179: 327217, 327218, 327219 | Your mind 25, Your shin 25, You seem 25 | 25 | 0 | 1168 | - | emulator data only, low |
| Your mind | 60-60 | stationaryPlaceholder (later era) | g103179: 327217, 327218, 327219 | You hear 25, Your shin 25, You seem 25 | 25 | 0 | 1168 | - | emulator data only, low |
| Grave Master Zo`lun | 54-54 | stationaryPlaceholder (later era) | g103169: 327380 | an Imperial Gravemaster 60 | 40 | 0 | 1168 | - | partly corroborated, low |
| Your shin | 60-60 | stationaryPlaceholder (later era) | g103179: 327217, 327218, 327219 | You hear 25, Your mind 25, You seem 25 | 25 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Soldier | 47-47 | stationaryPlaceholder (later era) | g223259: 327488 | a Reanimated Partisan 20, a Di`zok Soldier 20, a Shai`din Bonecollector 20, a Shai`din Hemlock 20 | 20 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Soldier | 47-47 | roamingPlaceholder (later era) | g103045: 327489 | a Reanimated Conscript 25, a Reanimated Partisan 25, a Shai`din Bonecollector 25 | 25 | 0 | 1168 | 3 | emulator data only, low |
| a Shai`din Soldier | 47-47 | stationaryPlaceholder (later era) | g103181: 327490 | a Reanimated Conscript 33, a Chokidai Tearer 33 | 34 | 0 | 1168 | - | emulator data only, low |
| a Shai`din Soldier | 47-47 | stationaryPlaceholder (later era) | g223266: 327493 | a Chokidai Tearer 33, a Reanimated Partisan 33 | 34 | 0 | 1168 | - | emulator data only, low |
| a Di`zok Aruspex | 55-55 | stationaryPlaceholder (later era) | g103188: 327466 | a Di`zok Seer 33, a Shai`din Bloodomen 33 | 34 | 0 | 1168 | - | emulator data only, low |
| Herbalist Apprentice | 53-53 | roamingPlaceholder | g448219: 11449269 | Royal Sarnak Herbalist 25 | 75 | 0.34 | 1168 | 36 | emulator data only, low |
| Royal Sarnak Herbalist | 58-58 | roamingPlaceholder | g448219: 11449269 | Herbalist Apprentice 75 | 25 | 0.11 | 1168 | 36 | emulator data only, low |
| an iksar betrayer | 56-56 | stationaryPlaceholder (later era) | g103193: 327471 | a Di`zok Dragoon 35, a Di`zok Legionnaire 20, a Chokidai Fleshripper 20, a Reanimated Dragoon 20 | 5 | 0 | 934 | - | emulator data only, low |
| an iksar betrayer | 56-56 | roamingPlaceholder | g448210: 11449076 | a chardoki golem 95 | 5 | 0.02 | 1168 | 20 | emulator data only, low |
| You seem | 60-60 | stationaryPlaceholder (later era) | g103179: 327217, 327218, 327219 | You hear 25, Your mind 25, Your shin 25 | 25 | 0 | 1168 | - | emulator data only, low |
| The Bridge Keeper | 57-57 | roamingPlaceholder (later era) | g103195: 327476 | Ancient Guardian 70 | 30 | 0 | 1168 | 5 | partly corroborated, low |
| Grand Lorekeeper Kino Shai`din | 58-58 | stationaryPlaceholder (later era) | g103200: 327234 | an apprentice lorekeeper 65, Loremaster Piza`tak 25 | 10 | 0 | 1168 | - | emulator data only, low |
| Arch Inspector Nibi`zi | 56-56 | stationaryPlaceholder (later era) | g103206: 327465 | an Imperial Inspector 80 | 20 | 0 | 1168 | - | partly corroborated, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: chardok/The_earth.lua:10 | unresolved (computed) | ?, ?, ? | 103158 |
| peq-quests: chardok/#Tani_Cogswin.pl:14 | unresolved (103217) | 1291.27, -559.92, -159.75 | 0 |
| peq-quests: chardok/The_earth.lua:7 | a Reanimated Berserker (103093) | ?, ?, ? | 0 |

## Pathing

Wander types come from TAKP. The first waypoint is not necessarily the spawn point. Unsupported waypoints have no mesh surface near their Z and may be lifts, bridges, water or bad data.

| Grid | Type | At the end | Waypoints | Longest leg | Unsupported waypoints | Points using it |
| --- | --- | --- | --- | --- | --- | --- |
| 8 | circular | after the last waypoint it goes to the first | 22 | 80 | none | 1 |
| 10 | circular | after the last waypoint it goes to the first | 9 | 308 | none | 1 |
| 6 | circular | after the last waypoint it goes to the first | 24 | 81 | none | 1 |
| 17 | circular | after the last waypoint it goes to the first | 8 | 128 | none | 1 |
| 18 | circular | after the last waypoint it goes to the first | 9 | 81 | none | 1 |
| 16 | circular | after the last waypoint it goes to the first | 9 | 101 | none | 1 |
| 14 | patrol | reverses at each end | 14 | 132 | none | 1 |
| 15 | circular | after the last waypoint it goes to the first | 12 | 134 | none | 1 |
| 13 | patrol | reverses at each end | 14 | 52 | none | 1 |
| 12 | circular | after the last waypoint it goes to the first | 30 | 54 | none | 1 |
| 11 | patrol | reverses at each end | 34 | 98 | none | 1 |
| 5 | circular | after the last waypoint it goes to the first | 5 | 45 | none | 1 |
| 3 | circular | after the last waypoint it goes to the first | 26 | 84 | none | 1 |
| 9 | circular | after the last waypoint it goes to the first | 13 | 76 | none | 1 |
| 1 | patrol | reverses at each end | 5 | 67 | none | 1 |
| 2 | patrol | reverses at each end | 40 | 154 | none | 1 |
| 7 | circular | after the last waypoint it goes to the first | 3 | 101 | none | 1 |
| 19 | circular | after the last waypoint it goes to the first | 6 | 70 | none | 1 |
| 20 | circular | after the last waypoint it goes to the first | 38 | 94 | none | 1 |
| 21 | random | picks any other waypoint | 5 | 86 | none | 1 |
| 22 | circular | after the last waypoint it goes to the first | 41 | 104 | none | 1 |
| 23 | circular | after the last waypoint it goes to the first | 32 | 141 | none | 1 |
| 24 | circular | after the last waypoint it goes to the first | 23 | 150 | none | 1 |
| 25 | circular | after the last waypoint it goes to the first | 18 | 83 | none | 1 |
| 26 | circular | after the last waypoint it goes to the first | 6 | 87 | none | 1 |
| 27 | circular | after the last waypoint it goes to the first | 57 | 85 | none | 1 |
| 31 | circular | after the last waypoint it goes to the first | 35 | 78 | none | 1 |
| 28 | circular | after the last waypoint it goes to the first | 26 | 68 | none | 1 |
| 29 | circular | after the last waypoint it goes to the first | 25 | 126 | none | 1 |
| 30 | circular | after the last waypoint it goes to the first | 22 | 80 | none | 1 |
| 32 | circular | after the last waypoint it goes to the first | 30 | 117 | none | 1 |
| 33 | patrol | reverses at each end | 4 | 50 | none | 1 |
| 34 | circular | after the last waypoint it goes to the first | 11 | 160 | none | 1 |
| 35 | circular | after the last waypoint it goes to the first | 22 | 53 | none | 1 |
| 36 | circular | after the last waypoint it goes to the first | 32 | 32 | none | 1 |
| 37 | patrol | reverses at each end | 9 | 122 | none | 1 |

## Problems found

missingGroup 1, weightSum 2, floorMismatch 2. Each one is listed in checks.json.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
