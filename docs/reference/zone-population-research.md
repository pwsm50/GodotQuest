# Zone population research: quest NPCs and mobs

Research only (no code yet). Goal: put real EQ NPCs and mobs in the per-zone dimensions at their real locations, with real spawn points, respawn timers and roam paths.

**Data source:** public ProjectEQ database dump, 2026-08-29 (same dump as `zone_points.json`), tables `zone`, `spawn2`, `spawngroup`, `spawnentry`, `npc_types`, `grid`, `grid_entries`. All coordinates below are `spawn2` values: **x, y, z in EQ game/server order** (same order as `zone_points` x/y), heading in EQ heading units (512 per turn). EQ's own `/loc` prints **y, x, z**, so guides that show two numbers (for example `(-115, 4734)`) read y first. PEQ `version = 0` rows only. Respawn is `respawntime` in seconds. `pathgrid` links to `grid_entries(zoneid, gridid)`.

**Coordinate note:** PEQ x/y may need an axis swap or mirror against the region map's `toScene`. `ZoneLines` already detects this per zone (8 conventions; Cauldron matched 7/7 with x/y swapped, convention 4). Reuse that logic for spawns and grids.

**Zone short names (checked in `data/rpgmmo/dimension/zone/`):** `freportn` = North Freeport, `freportw` = West Freeport, `freporte` = East Freeport (there is **no** `freportse`). `qeynos` = **South** Qeynos, `qeynos2` = **North** Qeynos, `qeytoqrg` = The Qeynos Hills, `qrg` = The Surefall Glade, `qey2hh1` = The Western Plains of Karana. PEQ also has post-revamp zones `freeportwest`, `freeporteast`, `commonlands`, `oldcommons` with the same NPC names (e.g. Kalatrina id 383002); ignore those, the 107 dimensions use the classic names.

## 1. Existing quest NPCs: real EQ homes

| Mod id | Real zone | spawn2 x, y, z | Heading | Respawn | Roam | Level / race | Real place and notes |
|---|---|---|---|---|---|---|---|
| `kalatrina` | `freportn` | -46.0, 185.0, 3.8 | 438.0 | 640 s | none | 61 human (1) | Kalatrina Plossen, Paladin Guildmaster, Hall of Truth (North Freeport). P99/eqlwiki confirm start zone North Freeport. |
| `valeron` | `freportn` | -183.0, 229.0, 3.8 | 253.0 | 640 s | none | 61 human (1) | Valeron Dushire, Paladin Guildmaster, Hall of Truth. |
| `merko` | `freportn` | -188.0, 214.0, -10.1 | 200.0 | 640 s | none | 61 human (1) | Merko Quetalis, Paladin Guildmaster, Hall of Truth (lower level). Some guides say West Freeport; that is the revamp row (`freeportwest`); classic row is North Freeport. |
| `altunic` | `ecommons` | 4731.0, -117.0, -50.9 | 0.0 | 640 s | grid 116 (4 pts, x 1090..4861, y -117..1042) | 20 Qeynos Citizen (71), merchant | Altunic Jartin, traveling merchant in East Commonlands. eqlwiki: (-115, 4734) in /loc order = x 4734, y -115. |
| `tykar` | `freporte` | -855.0, -236.0, -52.0 | 130.0 | 300 s (5 min) | none | 19 and 21 (two ids: 10164, 10157), race 55 | Tykar Renlin, East Freeport beggar. Shares spawn group 5764 with Lozani, Biggle Limbokker, Plnorrick Spinecracker, Tlin Bowfright (7 entries, 14-16% each). |
| `ariska` | `freportw` | -273.0, -175.0, -38.1 | 203.0 | 640 s | none | 7 and 8 (ids 9138, 9035), race 55 | No PEQ NPC is named Ariska Zimel. Classic EQ has **a prisoner** in the West Freeport arena prison (both ids stand at this spot). P99/fvproject: West Freeport Arena prison; fvproject lists a prisoner at -183, -260, -38. |
| `runethar` | `qeynos` | -520.0, -150.0, 6.8 | 126.0 | 640 s | none | 61 human (1) | Runethar Hamest, Paladin Guildmaster, South Qeynos. |
| `tillin` | `qeynos` | -512.0, 37.0, 31.8 | 130.0 | 640 s | none | 61 Qeynos Citizen (71) | Captain Tillin, Warrior Guildmaster, South Qeynos. |
| `frenway` | `qrg` | -303.0, -103.0, 3.8 | 200.0 | 640 s | none | 31 human (1) | Frenway Marthank, Surefall Glade. |
| `shakey` | `rivervale` | -410.0, -140.0, -7.1 | 54.0 | 640 s | none | 30 scarecrow (82) | Shakey Scarecrow, Rivervale. |
| `cleet` | `qey2hh1` | -4127.9, -2252.9, 0.0 | 0.0 | 640 s | grid 170 (8 pts, x -5547..-4128, y -3437..-2253) | 32 Qeynos Citizen (71), merchant | Cleet Miller, Western Plains of Karana. |
| `nomsoe` | `qeynos2` | -261.0, -232.9, 3.8 | 8.0 | 640 s | none | 61 human (1) | Nomsoe Jusagta, Cleric Guildmaster, North Qeynos (Temple of Life). |
| `roror` | `feerrott` | six spawns: 2505.9, -731.9, -27.4 (h 439.5); 1908.0, 1263.8, -30.1; 222.4, -222.1, -35.0; 1335.0, -168.0, -2.4; 1095.8, 501.4, -35.1; 2593.9, -1259.9, -20.0 | various | 640 s | grids 232-238 (e.g. 232: 6 pts, 233: 44 pts) | 49 lizard man (51), shaman | PEQ name `#Roror`. Lizard Man shaman / High Priest of Cazic-Thule in The Feerrott, roams the zone (EQ Atlas area 8, Oggok side). |
| `marton` | `qeytoqrg` | 278.0, 1381.0, 7.8 | 130.0 | 640 s | none | 30 Qeynos Citizen (71), merchant | Marton Sayer, The Qeynos Hills. |
| `buford` | `firiona` | 2631.0, -3307.0, -76.4 | 258.0 | 640 s | none | 40 half-elf (7) | Assistant Buford, inside the Firiona Vie bank (Kunark). eqlwiki: (-3307, 2631). |
| `banker` | `freportn` | Soris Silverfield: -230.0, -34.0, 3.8; Peran Silverfield: -216.0, -34.0, 3.8 | 259.0 | 640 s | none | 45 human (1), lastname "Banker" | North Freeport bank (P99 Banks: (-34, -216) and (-34, -230) in /loc order). South Qeynos bank instead: Sorn Copperhold (-439, 319, 3.8) and Kendall Copperhold (-439, 339, 3.8). |

## 2. Existing quest mobs: real EQ homes

| Mod id | Real zone | spawn2 x, y, z | Heading | Respawn | Roam | Level / race | Real place and notes |
|---|---|---|---|---|---|---|---|
| `guard_willia` | `freportn` | **no spawn2 row** | - | - | - | 6, race 44 (id 8110) | Quest-spawned by Merko's turn-in in the Hall of Truth basement cell / sewer (North Freeport). Guides give about x +855, y -220 (bonzz.com: "p855, n215"). Keep her triggered, but in `freportn` near the Hall of Truth. |
| `sir_lucan` | `freportw` | -178.0, 29.0, -24.1 | 490.0 | 14400 s (4 h) | none | 48 human (44), Warrior Guildmaster | Sir Lucan D`Lere, West Freeport militia house. Revamp row `freeporteast` (id 382202) is not a classic dimension. |
| `sir_lucan_undead` | `freportw` | **no spawn2 row** | - | - | - | 48, race 367 (id 9147 `#Sir_Lucan_D\`Lere`) | Scripted / triggered form (no static spawn). |
| `xicotl` | `mistmoore` | 92.0, -191.0, -154.8 | 461.0 | 1720 s (~28.7 min) | none | 39, race 9 | Castle Mistmoore. Spawn group: `a_Mistmoore_guard` 80%, Xicotl 20% (placeholder). |
| `lord_elgnub` | `blackburrow` | 146.0, 196.0, -54.0 | 400.0 | 300 s (5 min) | none | 22 and 23 (ids 17029, 17032), gnoll (39) | Blackburrow. Group: `a_gnoll` 80%, Lord Elgnub 10% + 10%. |
| `one_eyed_gnoll` | `paw` and `southkarana` | paw: -11.0, 602.0, -59.9 (h 308.0); South Karana: 20 spawns, x -3684..3259, y 342..2076 | - | paw 1200 s; South Karana 640 s (one 1200 s) | South Karana spawns have no grid | 35, gnoll (39) | `a_one_eyed_gnoll` ids 18150 (Splitpaw) and 14177 (South Karana). Use the Splitpaw spawn for the Gnoll Slayer camp. |
| `lteth_val_scribe` | `paw` | -25.0, 374.0, -60.2 | 520.1 | 360 s (6 min) | none | 30, gnoll (39) | Lair of the Splitpaw. Group: two `a_Lteth_Val_Gnoll` 40% each, `a_Lteth_Val_Scribe` 20%. |
| `mammoth` | `qrg` | -179.0, 220.0, 2.0 | 180.0 | 320 s | grid 26 (54 pts, x -430..-179, y 214..503) | 20 bear (43) | Surefall Glade. Group: `a_bear_cub` 40%, `Poacher` 40%, Mammoth 20%. |
| `brother_hayle` | `paw` | 329.0, 382.0, 16.4 | 424.2 | 1200 s (20 min) | none | 24 human (1), expansion 1..8 | Brother Hayle, Lair of the Splitpaw (Kunark). Solo 100% spawn. |
| `drosco` | `qcat` | **no PEQ NPC of that name.** Placeholder `a_gelatinous_cube` spawn 716: -24.0, 414.0, -37.0 | 130.0 | 640 s (placeholder); eqlwiki: 20 min | grid 23 (8 pts, x -48..345, y 343..455) | cube L5-6 (race 31); Drosco ~8-10 | Qeynos Aqueducts. eqlwiki: Drosco (or its cube placeholder) spawns at (412, -24) [/loc: y 412, x -24] and roams west to the nesting-rat room, then the shady-mercenary room. Spawn group 716 = `a_gelatinous_cube` + `#a_zombie`. |

**Flags:** Ariska Zimel, Drosco, Guard Willia and undead Lucan are not static `spawn2` rows (script-spawned or renamed in PEQ). Everything else was matched by exact NPC name, and only the classic-zone rows are listed.

## 3. First batch zone plan

Counts are `version = 0` rows after dropping later-expansion (`min_expansion` > 1), holiday `content_flags`, and conditional (`_condition` != 0) spawns.

| Zone | Long name | Spawns raw / kept | Unique NPCs | Roam spawns (grids) | Merchant entries | Notes |
|---|---|---|---|---|---|---|
| `freportn` | North Freeport | 116 / 108 | 107 | 12 (12) | 46 | 19 guildmaster entries: Paladin, Cleric, Bard. Bank. Hall of Truth. |
| `freportw` | West Freeport | 213 / 188 | 133 | 64 (64) | 40 | 22 guildmaster entries: Monk, Wizard, Magician, Enchanter, Warrior (incl. Lucan). Arena + prison. |
| `freporte` | East Freeport | 204 / 182 | 182 | 16 (16) | 55 | 21 guildmaster entries: Rogue, Necromancer, Shadow Knight, Cleric, others. Docks. |
| `ecommons` | East Commonlands | 238 / 213 | - | 122 | few | Attached zone: Altunic Jartin wanders here. Mostly roaming animals / orcs. |
| `qeynos` | South Qeynos | 200 / 136 | 149 | 21 (21) | 62 | 24 guildmaster entries: Paladin, Cleric, Wizard, Enchanter, Bard, Magician, Warrior. Bank. 24 conditional rows dropped. |
| `qeynos2` | North Qeynos | 190 / 149 | 125 | 84 (84) | 25 | 15 guildmaster entries: Paladin, Rogue, Monk, Cleric. Fippy Darkpaw. |
| `qeytoqrg` | The Qeynos Hills | 194 / 186 | 109 | 94 (94) | 3 | Connected: Marton Sayer, Hadden, Holly Windstalker, Gnasher Furgutt. |
| `qrg` | The Surefall Glade | 68 / 55 | 45 | 18 (18) | 12 | Connected: Frenway Marthank, Mammoth, druid/ranger guilds. |
| `qey2hh1` | Western Plains of Karana | 303 / 293 | - | 183 | - | Connected: Cleet Miller (grid 170). Wide open, mostly roamers. |

### `freportn` (North Freeport)
- **Quest NPCs here:** Kalatrina Plossen (-46, 185, 3.8), Valeron Dushire (-183, 229, 3.8), Merko Quetalis (-188, 214, -10.1), Banker (Soris Silverfield -230, -34, 3.8; Peran Silverfield -216, -34, 3.8). Guard Willia spawns here on Merko's turn-in.
- **Notable:** Hall of Truth paladin/cleric guildmasters (Edwardian Holyblade, Salinsa Delfdosan, Arem Ulosia, Serna Tasknon, ...); bard guild (Nashia Lanseb, Marus Kemson, Sten Harnak, Caskin Marsheart); merchants for baking, smithing, pottery, jewelry, bard songs and spells (Groflah Steadirt, Rashinda Elore, ...). Guards: Sentry Warren / Theo / Andlin on grids 8-10, 4 more sentries static. Sir knights patrol on grids 1-6 (17-226 points; Sir Willam's grid 5 has 226 points).
- **Roam:** 12 patrol spawns, 12 grids (courtyard/street loops).

### `freportw` (West Freeport)
- **Quest NPCs/mobs here:** `ariska` ("a prisoner", -273, -175, -38.1), `sir_lucan` (-178, 29, -24.1, 4 h), `sir_lucan_undead` (triggered).
- **Notable:** Freeport Militia House (Lucan); arena and its basement prison; monk guild (Puab Closk, Reyia Beslin, Klom Jysun, ...), wizard/magician/enchanter guilds; Armorer Dellin (grid 7, 2 pts). Guards: Guard Corpillius, Cozak, Bonlo, Doolin, Drazden etc.; 64 roam spawns, the largest patrol grids in the city (about 150-200 points: `a_fire_beetle` grid 1 = 187, `a_deathfist_pawn` grid 4 = 199, `a_decaying_skeleton` grid 5 = 193, `a_myotis_bat` grid 8 = 178).
- **Respawn:** 184 of 188 at 640 s; special timers for Lucan (14400 s) and a few others.
- **Note:** some low-level wildlife (fire beetles, rats, bats, deathfist pawns) is on long street grids here; treat as ambient, not quest content.

### `freporte` (East Freeport)
- **Quest NPCs here:** `tykar` Tykar Renlin (-855, -236, -52, 5 min, shared spawn group).
- **Notable:** docks and Seafarers Roost (merchants Gregor Nasin, Innkeep Paggie, Rastle, Nasumi, Hunter, ...), rogue guild (Beur Tenlah, Elisi Nasin, Harkin Duskfoot, Nestral TGaza, Tovan Tenlah), necromancer / shadow knight / cleric guilds; guards on grids 21-27 (Guard Hirazen grid 25 = 44 pts, Guard Dreikin grid 22 = 25 pts, Guard Goemin grid 27 = 34 pts, Guard Nekropo grid 24, ...). 16 roam spawns / 16 grids. 55 merchant entries.
- **Respawn:** 177 at 640 s, a few 300-400 s, one 15 s.

### `qeynos` (South Qeynos)
- **Quest NPCs here:** `runethar` Runethar Hamest (-520, -150, 6.8), `tillin` Captain Tillin (-512, 37, 31.8). Bank: Sorn Copperhold (-439, 319, 3.8), Kendall Copperhold (-439, 339, 3.8).
- **Notable:** paladin guild (Runethar, Wolten Grafe, Chesgard Sydwen, Kasine Paegra, ...), cleric guild (Brin Stolunger, Daedet Losaren, Gehna Solbenya, ...), wizard/enchanter/bard/magician guilds; 62 merchant entries. Patrol: Guard Beren (grid 51, 2 pts) and Guard Corshin; 21 roam spawns. 24 conditional rows dropped (night/day or event spawns in South Qeynos).
- **Respawn:** mostly 640 s, a few 320-1200 s.

### `qeynos2` (North Qeynos)
- **Quest NPCs here:** `nomsoe` Nomsoe Jusagta (-261, -232.9, 3.8).
- **Notable:** Temple of Life clerics (Nomsoe, Priestess Jahnda, Priestess Caulria, Tonmerk Plorsin, ...); paladin guild (Astaed Wemor, Camlend Serbold, Roesager Thusten, Suuspa Clanim); rogue guild (Renux Herkanor, Hanns Krieghor, Knargon Lanenda, Zannsin Resdinet); monk guild (LuSun, Phin Esrinap, Togahn Sorast); Fippy Darkpaw (L3-5, several spawns; placeholders Djerr Darkpaw, Nixx Darkpaw, Kraxz Darkpaw, Grarrax Darkpaw, Holinix Darkpaw), Moodoro Finharn (L13), Koalindl (L55). 84 roam spawns / 84 grids (guards and citizens on grids 3-7, 85, 105 with 30-775 points); 25 merchant entries.
- **Respawn:** 143 at 640 s, three at 1200 s, two at 60 s, one 25200 s.

### Connected Qeynos zones (same quest arcs)
- **`qeytoqrg` (Qeynos Hills):** 186 kept, 94 roam spawns; Marton Sayer (278, 1381, 7.8; static L30); Hadden (L28), Holly Windstalker (L27), Gnasher Furgutt (L10), Sir Edwin Motte (L33), guards Guard Leopold / Nash / Cheslin on grids 83, 84, 97. 3 merchant entries. Mostly guards and wildlife patrolling.
- **`qrg` (Surefall Glade):** 55 kept, 18 roam spawns, 12 merchant entries; Frenway Marthank (-303, -103, 3.8, static); Mammoth (-179, 220, 2.0, grid 26 = 54 pts, x -430..-179, y 214..503); druid guild (Gerael Woodone, TeAnara, Vesteri Nomanoi) and ranger guild (Gillarian Naelev, Hager Sureshot, Larsk Juton, Merona Castekin); poachers / wildlife.
- **`qey2hh1` (Western Plains of Karana):** 293 kept, 183 roam spawns; Cleet Miller (-4127.9, -2252.9, 0.0, grid 170 = 8 pts). Mostly roaming animals and centaurs.
- **`ecommons` (East Commonlands):** 213 kept, 122 roam spawns; Altunic Jartin (4731, -117, -50.9, grid 116 = 4 pts).

**Filter junk rows:** several zones include script or ambient NPCs in `spawn2` (names starting `#`, `JPE*`, `JPETimer`, `Marker`, `Puzzle Trigger`, `Spawner`, and sentence fragments in `qeytoqrg` / `qrg`: "The trees", "You hear", "A shrieking", "For a brief", "From afar", "Amid the", "Scruffy"). Drop these. Also drop `spawn2` rows whose `zone` is not one of the 107 dimension names (they use revamp names) and rows from `version` > 0.

## 4. Where the current mod differs from real EQ

- **Story NPCs:** the mod puts every story NPC in the overworld Freeport city (`QuestNpcs.CITY`, `City.spot` keys). Real homes: Kalatrina / Valeron / Merko -> `freportn`; Altunic -> `ecommons` (wanders); Tykar -> `freporte`; Ariska -> `freportw` arena prison; Runethar / Tillin -> `qeynos`; Nomsoe -> `qeynos2`; Frenway -> `qrg`; Cleet -> `qey2hh1`; Marton -> `qeytoqrg`; Shakey -> `rivervale`; Roror -> `feerrott` (not outside Freeport's south gate); Buford -> `firiona` bank (not the Freeport bank).
- **Banker:** the mod's City "banker" -> North Freeport bank (`freportn`, Soris/Peran Silverfield).
- **Named quest mobs:** the mod uses vanilla stand-ins at generic spots: Xicotl is a mineshaft zombie (real: `mistmoore`, 92, -191, -154.8); Lord Elgnub is at a pillager outpost (real: `blackburrow`, 146, 196, -54); one-eyed gnoll and Lteth Val scribe are at a pillager outpost (real: `paw`; one-eyed gnoll also roams `southkarana`); Mammoth is outside Freeport's west gate (real: `qrg`, roams grid 26); Sir Lucan is at the overworld Freeport militia spot (real: `freportw` militia house); Brother Hayle and Drosco stand in a mineshaft (real: `paw` and `qcat`).
- **Models:** the mod uses vanilla mobs for these NPCs. Real EQ races are in `npc_types.race` (1 human, 71 Qeynos Citizen, 39 gnoll, 43 bear, 44 Freeport guard, 51 lizard man, 55 prisoner/beggar, 71, 82 scarecrow, 367 undead Lucan, ...) and can drive the EQ model lookup.
- **Roaming:** the mod's story NPCs stand still. Real EQ has Altunic (grid 116), Cleet (grid 170), Mammoth (grid 26), Roror (grids 232-238) roaming, and city guards / Sentries / Sir knights and many creatures on patrol grids. Tykar is static but rotates in a 7-entry spawn group every 5 min.

## 5. Data notes for the spawn loader

- Keep `spawn2` rows with `version = 0`, `zone` in the 107 dimensions, `min_expansion` in {-1, 0, 1}, `max_expansion` empty or >= 0, no `content_flags`, `_condition = 0`.
- `spawnentry.chance` is the percent weight inside a group. Sums are not always 100; roll among the entries by weight, and roll once per respawn (this naturally gives placeholders: Xicotl 20%, Lord Elgnub 10+10%, Mammoth 20%, Lteth Val scribe 20%, Tykar 14-16% each).
- Grids: `grid_entries` keyed by `(zoneid, gridid)`, ordered by `number`. `heading = -1` means face the travel direction. `pause` marks a wait at that point. Grid sizes range from 2 points to about 225 in the Freeport/Qeynos cities.
- `start_zones` and `zone.safe_*` could later replace the current `/zone` landing spot (the zone's middle).
- PEQ respawn values in this dump are 640 s for almost everything in cities, 300-360 s for some quest nameds, 1720 s for Xicotl, 1200 s for Hayle and the Splitpaw gnoll, 14400 s for Lucan.

## Roaming vs static: PEQ's own rules (Paul's 0.77.0 test fix)

Paul, after testing 0.77.0: "some mobs who should remain static and not roam, are indeed roaming. Like guards for
example and like the orcs that spawn in Greater Faydark outside the tunnel leading to Crushbone. ... Please research
the mobs again and make sure we're not having mobs that should be static roaming and make sure mobs that should be
roaming aren't static."

### What the PEQ data shows

EverQuest (and EQEmu/PEQ) moves an NPC in exactly two data-driven ways; everything else is stationary:

1. **Path grid**: `spawn2.pathgrid > 0` points at a `grid_entries` route; the NPC walks it. About 7,896 of the
   20,065 kept spawns in the 103 zone files have a pathgrid (7,881 with usable waypoints).
2. **Roam box**: when `pathgrid` is 0, the **spawngroup** can carry an EQEmu roambox (`spawngroup.dist > 0` plus
   `min_x`/`max_x`/`min_y`/`max_y` bounds; `delay`/`mindelay` are waits in milliseconds). The NPC picks random
   offsets up to `dist` inside the box (South Karana wildlife, East Freeport vermin, etc.). In the kept data 174
   spawns carry a roambox; 153 of them have pathgrid 0 (87 `southkarana`, 42 `freporte`, 12 `burningwood`,
   12 `lakeofillomen`); the other 21 have pathgrid > 0, where the grid wins.
3. **Neither = stationary** ("stationary mobs don't have any waypoint assigned to them"; EQEmu docs: a spawn is
   assigned to a grid with `#gassign`, and grid 0 / no roambox does not wander). `spawngroup.wp_spawns` is unused
   in this dump (1 spawn in the whole database), and `path_when_zone_idle` only applies while a zone is empty, so
   neither matters here.

GFaydark examples (bundled `gfaydark.json`: 382 spawns, 234 with a grid, 148 without):

- **Guards**: 25 proper-named `Guard ...` spawn points. 11 have pathgrid 0 (Guard Brookrock 9447, Guard Orcflayer
  9366, Crystalwind, Highmoon, Fayfear, Rainstrider, Fireblight, Sunweaver, Pineshade, Pinebramble, Streamtree):
  in EQ they stand at their posts. 14 are on real EQ patrol grids (Guard Dayblaze 204, Sunblaze 205, Treestrider
  212 ... Moonwind 225; 13-90 waypoints): those walk the Kelethin walkways in EQ. (30 spawn points also match the
  loose name test because it catches `a faerie guard` / `a faerie royal guard`, which are on grids 105/106.)
- **Orcs outside the Crushbone tunnel**: the orc camps at (428,1889) and (412,1872) (spawns 9154/9155) and the
  cluster around (-137..132, 2373..2404) near the Crushbone zone point at (-55, 2600) (spawns 9526, 9527, 9528,
  9538, 9548, 9549, 9551) are all **pathgrid 0** with 3-9 orcs each: static camp guards in EQ. The many *other*
  GFaydark orcs that roam have real grids (e.g., 9254-9302, 9321, 9322, 9515, 9519, 9537, 9546, 9547, 9550,
  9552, 38061).

### Why 0.76.0 roamed them

`ZoneSpawns.Live` had `canWander = merchant == 0 && !quest` and generated a `customPath` loop (3-9 block ring)
for every non-merchant, non-quest NPC without a grid. That invented roaming made gridless guards, citizens and
camp monsters (like the Crushbone-entrance orcs) pace around, while real EQ roamers with grids already walked
their grids.

### New rule (0.76.x)

- `spawn2.pathgrid > 0` with usable grid waypoints: walk the PEQ grid (unchanged).
- Else if the spawn group has a PEQ roambox: roam at random inside the box (new, EQEmu roambox semantics).
- Else: stand at the spawn point and face the EQ heading. No generated/invented patrol loops at all.
- Merchants and quest NPCs follow the same rule (so Cleet Miller, Altunic Jartin and Roror still roam their
  real grids; gridless merchants stand still).

Totals after the change: 7,881 spawns roam by grid, 153 by roambox, 12,016 are static; 15 spawns whose pathgrid
points at a missing or empty grid stay static (PEQ data gap, unchanged from 0.75.0).

Implementation (`extract.py`, `zone_spawns/*.json`, `ZoneSpawns`):
- `extract.py` keeps each group's roambox raw as an optional 10th spawn element
  `[dist, min_x, max_x, min_y, max_y, delay_ms, mindelay_ms]`; all 103 zone files were regenerated (only
  `southkarana`, `freporte`, `burningwood` and `lakeofillomen` gained the new field; every other file is
  byte-identical to before).
- `ZoneSpawns.build` converts the EQ-space roambox to a world box with the zone's chosen axis convention and
  placement matrix, and converts `dist` to blocks through the same transform.

Judgment calls:
- **Roambox movement**: EQEmu picks a random offset in `[-dist, dist]` on each axis clamped into the box, then
  waits `mindelay..delay` ms before the next move. Our zone dimensions are Minecraft-scale and NPCs spawn only
  within 80 blocks of a player and despawn at 120, so a roambox roamer is kept inside the real box within **24
  blocks of the box point nearest its spawn** and picks a new spot within `dist` (also capped by that 24-block
  radius) that has mesh
  ground within 2 blocks of the spawn height; it stops/retries if there is no ground ahead (Kelethin-style edge
  safety) or if it makes no progress for 6 s. Pauses are EQ's `mindelay..delay` clamped to **2-15 seconds** so
  roamers visibly move. A spawn point just outside its data box (mostly `freporte`, 35 of 153) first walks to the
  nearest point inside the box and roams around that.
- **Guards on real PEQ patrol grids still patrol** (14 GFaydark guards, Freeport Sentries/Sir knights, Qeynos
  guards): that is real EQ behavior and the PEQ data marks them as roamers; only gridless guards now stay put.
- **Grid wander types** are not differentiated: our grid walker always cycles waypoints in spawn order, while PEQ
  grids are mostly type 0 (circular; 7,787 used), with some 3 (patrol/backtrack, 215), 2 (random, 115) and 4
  (one-way, 28); the rest are type 0 or have no grid row. Not changed here (out of scope).
- Walkable-mesh checks only run when the zone has a collision mesh; in barrier-block mode roambox NPCs still roam
  inside their box and rely on collision + the 6-second stuck skip.
