# Mines of Nurga (`nurga`)

Status: **extracted, machine-checked and researched; launch-era rates unresolved**. The tables describe later emulator databases. They are not proof of April 2000 behaviour.

Era: opened Kunark era (medium confidence). See research.md for dating limits.

Hand-written findings: [research.md](research.md).

Files: [takp.json](takp.json), [peq.json](peq.json), [rares.json](rares.json), [checks.json](checks.json), [landmarks.json](landmarks.json). Field meanings are in [SCHEMA.md](../../SCHEMA.md).

## Counts

| | TAKP 2026-11-18 | ProjectEQ export 2026-08-29 |
| --- | --- | --- |
| Spawn points | 92 | 92 |
| Path grids | 0 (0 waypoints) | 0 |
| Same place within 5 units | 92 | |
| Groups with several entries | 11 of 12 | |
| Linked pools | 0 | not in export |
| Points gated to a later expansion | 0 | filtered by exporter |
| Points needing a content flag | 0 | |

TAKP points by most likely occupant: mob 92.

Respawn seconds in TAKP: 1050 (92). Variance is a total width: the server rolls from half below to half above.

## Coordinates

Verified against the local collision mesh: scene horizontal axes `-y, x` support 92 of 92 TAKP points. The next best convention supports 4. Recommended metres: `(-y, z, x) * 0.3048`, using server X and Y.

0 points are in water, 92 have geometry overhead, and 92 sit where more than one surface exists. For those, use the nearest surface to the recorded Z, never the highest hit.

## Player roster check

[EQ Atlas](https://eqatlas.ca/minesofnurga.html) (text 12/22/02, map 02/10/01). Listed types with no name match in either database: Mosstroopers, Whipcrackers, Slinkers, Plaguebringers, Rockchanters, Bonechanters, Dirtcallers, Firedrowsers, Bristleweb, Briarweb, and Strathbone Spiders. Listed notable NPCs with no match: none.

The comparison is by name. Spelling, plurals and pages covering several zones can cause false misses.

## Creatures

Points counts every place where the type can appear, including shared points. Identically named types stay separate in the JSON.

| Name | Kind | Type IDs | Levels | Points |
| --- | --- | --- | --- | --- |
| a goblin dirttracer | mob | 107006 | 31-33 | 76 |
| a goblin boneseer | mob | 107047 | 31-33 | 74 |
| a goblin flashdrowser | mob | 107057 | 31-33 | 74 |
| a goblin stonechanter | mob | 107077 | 31-33 | 73 |
| a goblin blightcaller | mob | 107058 | 31-33 | 72 |
| a goblin slavedriver | mob | 107003 | 31-33 | 69 |
| a goblin stalagknight | mob | 107009 | 31-33 | 66 |
| a goblin backbiter | mob | 107013 | 31-33 | 66 |
| a goblin warder | mob | 107030 | 32-34 | 66 |
| a Sarnak slave | mob | 107078 | 32-32 | 10 |
| an Iksar slave | mob | 107079, 107136 | 30-32 | 10 |
| a Burynai slave | mob | 107134 | 32-32 | 10 |
| a tortured slave | mob | 107081, 107138 | 32-32 | 3 |
| a fatigued slave | mob | 107118 | 32-32 | 3 |
| a sleeping ogre | mob | 107101 | 30-30 | 1 |

## Named and rare

Roll chance applies when a qualifying point or pool rolls. Random-kill chance assumes a full zone and a uniformly random victim. Both come from TAKP weights. Full variants, what advances each cycle, replacement placement, coexistence and test plans are in rares.json. "Partly corroborated" means a dated EQ Atlas page lists the name, or a hand-written note applies; it does not support the rate.

| Named | Levels | Class | Qualifying group and point IDs | Other occupants | Roll % | Random kill % | Respawn s | Grids | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Overseer Dlubish | 30-30 | stationaryPlaceholder | g107003: 342870, 342871, 342872 and 22 more | a goblin slavedriver 27, a goblin dirttracer 8, a goblin stalagknight 24, a goblin backbiter 13, a goblin warder 2, a goblin boneseer 4 and 3 more | 10 | 2.72 | 1050 | - | partly corroborated, low |
| Overseer Dlubish | 30-30 | stationaryPlaceholder | g107013: 342874, 342881, 342882 and 11 more | a goblin slavedriver 30, a goblin dirttracer 6, a goblin stalagknight 26, a goblin backbiter 17, a goblin warder 1, a goblin boneseer 4 and 3 more | 4 | 0.61 | 1050 | - | partly corroborated, low |
| Overseer Dlubish | 30-30 | stationaryPlaceholder | g107009: 342878, 342880, 342884 and 17 more | a goblin slavedriver 27, a goblin dirttracer 8, a goblin stalagknight 24, a goblin backbiter 13, a goblin warder 2, a goblin boneseer 4 and 3 more | 10 | 2.17 | 1050 | - | partly corroborated, low |
| a fatigued slave | 32-32 | stationaryPlaceholder | g107081: 342950, 342951, 342957 | a tortured slave 40, a tortured slave 40 | 20 | 0.65 | 1050 | - | emulator data only, low |

## Scripted spawns

| Script | Spawns | Server X, Y, Z | Grid |
| --- | --- | --- | --- |
| takp-quests: nurga/a_sleeping_ogre.lua:22 | Trunt (107000) | ?, ?, ? | 0 |
| peq-quests: nurga/a_sleeping_ogre.lua:22 | unresolved (107161) | ?, ?, ? | 0 |

## Problems found

None.

## Still unknown

- Launch-day weights, timers and exact points. No April 2000 server data was found.
- Which entries were added by patches between March April 2000 and the emulator target date.
