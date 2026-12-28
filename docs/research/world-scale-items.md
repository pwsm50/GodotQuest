# Classic EverQuest world scale, zones, roaming, dialog and items (research)

Scope: classic EverQuest (1999-2001). This file complements `docs/reference/race-heights.md`, `docs/reference/start-zones.md`, `docs/reference/zone-population-research.md`, `docs/reference/eq-test-space.md` and `docs/reference/target-highlight.md`; it does not repeat their full tables.

## 1. Model scale: why the models looked massive

**Out of date since 2026-12-28:** characters now use the same units as the zones, see `docs/reference/model-sizes.md`. What follows is the earlier rule.

Proven reference: `docs/reference/race-heights.md` (mod 0.77.0). The approved rule was:

- **Zones**: one EQ foot = **0.3048 m** (real-world foot). Extractor zone glTF is in scene units where **1 scene unit = 10 EQ units/feet** (zone node scale 0.1), so the converter scale is **3.048 m per raw scene unit**, not 0.3. The old Godot converter derived its unit scale from the raw `hum` glTF bounds; skinned character glTF bounds are in mesh units and do not represent zone units, so that produced a wrong zone scale (zone too small) while characters were separately normalized to 1.8 m -> **models looked huge against the zone**.
- **Characters and NPCs**: one EQ foot = **0.36 m**, deliberately 18% larger than raw zone geometry so a 5-ft Wood Elf is 1.80 m (the mod's approved Kelethin guard height) and walkways read well. Height = `eq_height_ft * 0.36`; normalize each model's rest-pose height to that target (male/female equal).
- **Near, far LOD, and player must share the same height**.

| Race / NPC | EQ height (ft) | Height at 0.36 m/ft |
|---|---:|---:|
| Gnome | 3.0 | 1.08 m |
| Halfling | 3.5 | 1.26 m |
| Dwarf | 4.0 | 1.44 m |
| Wood Elf / Fayguard (0112) | 5.0 | 1.80 m |
| Dark Elf | 5.0 | 1.80 m |
| Half-Elf | 5.5 | 1.98 m |
| Human | 6.0 | 2.16 m |
| Erudite | 6.0 | 2.16 m |
| High Elf / Felguard (0106) | 6.0 | 2.16 m |
| Barbarian | 7.0 | 2.52 m |
| Troll | 8.0 | 2.88 m |
| Ogre | 9.0 | 3.24 m |

Sources: `docs/reference/race-heights.md`; EQEmu race height table https://raw.githubusercontent.com/EQEmu/EQEmu/master/common/races.cpp ; EQEmu race list https://docs.eqemu.dev/server/npc/race-list ; P99 race pages (Wood Elf, Troll, Iksar, Fayguard, Felguard) and SOE/2002 EQ RPG Handbook race chapters archived at libraryoferudin.com. Mod extractor notes (`docs/reference/eq-test-space.md`): "Zone glTF: placed objects are separate nodes... 1 scene unit = 10 EQ units; blocks per unit comes from the human model (about 3.2)" and placement scale `s = 0.3048 / zone glTF node scale`.

Reference images for height comparison:
- EverQuest racial anatomy comparison (10th Anniversary book, hosted on P99 wiki): https://wiki.project1999.com/File:Eq_racial_anatomy_comparisons_005.jpg
- Classic Wood Elf model: https://static.wikia.nocookie.net/everquest/images/8/89/1243776-race_woodelf2_super.jpg (page https://everquest.fandom.com/wiki/Wood_Elf)
- Classic Human model photo: https://wiki.project1999.com/File:NakedHUM.jpg (page https://wiki.project1999.com/Human)
- Original EQ manual character creation / scale screenshots: https://projectreturnhome.americommerce.com/books/eq_manual.pdf and https://www.4gamer.net/specials/eq1guide/01/index2.shtml

Implementation implications:
- Use canonical zone scale 3.048 m/scene unit unless `--scale` is passed; do not infer from character model bounds.
- Cache metadata from older bakes (`unitScale` near 0.3) is stale; warn and re-bake. Fixture/test zones with hand-authored geometry need the same consistent rule.
- Character capsule/eye height and camera pivot should scale with race height (human 2.16 m, ogre 3.24 m), not stay fixed at 1.8 m; step height may stay 1.0 m or scale modestly.
- The screenshot from the user's test (player and near mobs about the same size, world geometry looking small) is consistent with a bad zone-to-character ratio; log both zone scale and target mob height at load and compare against `unitScale` and race table.

## 2. Classic starter zones and guild halls

Canonical starter zones per race/class from PEQ `start_zones` are in `docs/reference/start-zones.md` and `start_zones.json`. Key list (valid classic combos only; see `character-creation.md`):

| Race | Class -> city (zone) |
|---|---|
| Human | Warrior -> West Freeport (`freportw`); Cleric/Paladin -> North Freeport (`freportn`, Hall of Truth); Shadow Knight/Rogue/Necromancer -> East Freeport (`freporte`); Wizard/Magician/Enchanter -> West Freeport; Monk -> North Qeynos (`qeynos2`); Ranger/Druid -> Surefall Glade (`qrg`); Bard -> North Freeport |
| Barbarian | Warrior/Rogue/Shaman -> Halas (`halas`) |
| Erudite | Cleric/Paladin -> Erudin (`erudnext`); Enchanter/Magician/Wizard -> Erudin Palace (`erudnint`); Shadow Knight/Necromancer -> Paineel (`paineel`) |
| Wood Elf | Warrior/Ranger/Druid/Bard/Rogue -> Greater Faydark / Kelethin (`gfaydark`) |
| High Elf | Cleric/Paladin -> Northern Felwithe (`felwithea`); Wizard/Magician/Enchanter -> Southern Felwithe (`felwitheb`) |
| Dark Elf | Warrior/Wizard/Magician/Enchanter -> Neriak Commons (`neriakb`); Cleric/Shadow Knight/Rogue/Necromancer -> Neriak Third Gate (`neriakc`) |
| Half-Elf | Warrior -> West Freeport; Paladin/Bard -> North Freeport; Rogue -> East Freeport; Ranger/Druid -> Surefall Glade (`qrg`) |
| Dwarf | Warrior -> South Kaladim (`kaladima`); Cleric/Paladin/Rogue -> North Kaladim (`kaladimb`) |
| Troll | Shadow Knight/Shaman/Warrior -> Grobb (`grobb`) |
| Ogre | Shadow Knight/Shaman/Warrior -> Oggok (`oggok`) |
| Halfling | Cleric/Druid/Rogue/Warrior -> Rivervale (`rivervale`) |
| Gnome | Cleric/Enchanter/Magician/Necromancer/Rogue/Warrior/Wizard -> Ak'Anon (`akanon`) |

Note: `start-zones.md` lists extra combos (e.g. Troll Cleric/Paladin/Wizard, Gnome Shadow Knight) only as generic fallbacks because the mod allowed all pairs; those are **not** classic-valid. Use the valid combo table in `character-creation.md`.

Kelethin guild halls (Wood Elf; Greater Faydark): the city sits in the trees in the south/central part of Greater Faydark. Guilds (fvproject / P99 Kelethin):
- Bards' Guild (Songweavers), entrance approx EQ loc `-210, 222, 77`; guildmasters Sylia Windlehands, Sarialiyn Tranquilsong; spell vendors Beleth Streamfoot, Serilia Whistlewind, Astar Leafsinger; general vendor Merchant Tenra.
- Druid Guild (Soldiers of Tunare), entrance `-595, 224, 77`; Heartwood Master, Aliafya Mistrunner; spell vendors Horth Evergreen, Uleen Laughingwater, Zelli Starsfire; general Merchant Milania.
- Ranger Guild (Faydark's Champions), entrance `-377, 445, 117`; Maesyn Trueshot, Samatansyn Flamecaller, Dill Fireshine, Ran Sunfire; spell vendors Cerila Windrider, Verth Mistwielder, Aleena Lightleaf; general Merchant Tuluvdar.
- Rogue Guild (Scouts of Tunare), entrance `-476, -236, 161`; Tylfon, Tilania Shadowwalker, Expin; spell vendors N/A (rogues have no spells).
- Warrior guild (Emerald Warriors): guildmaster/location not yet verified from a citable source; confirm before placing the guildmaster. (fvproject page snippet cut off after Rogue; check the page.)

Sources: https://fvproject.com/index.php?mobileaction=toggle_view_desktop&title=The_Greater_Faydark ; https://wiki.project1999.com/Kelethin ; https://eqlwiki.com/Kelethin ; RedGuides starting-zone/guildmaster overview (for cross-check; includes later classes): https://www.redguides.com/community/resources/overview-startingzones-and-guildmasters-based-upon-race-class-and-deity.1614 . EQ `/loc` order is Y, X, Z when printed in game; the fvproject coordinates above are listed as "x, y, z" on the page; treat them as approximate entrance anchors and map through the zone's region transform before use.

## 3. Zone lines for classic starting regions

Greater Faydark (`gfaydark`, Kelethin):
- **Northern Felwithe (`felwithea`)**: road from Kelethin to the southeastern corner of Greater Faydark; Felwithe lies there. Northern Felwithe connects to Southern Felwithe (`felwitheb`) inside the city.
- **Lesser Faydark (`lfaydark`)**: about two-thirds of the way across the southern edge of Greater Faydark; path continues to Steamfont (`steamfont`) and Castle Mistmoore (`mistmoore`).
- **Butcherblock Mountains (`butcher`)**: follow the southern path west to the western wall/end of the path.
- **Crushbone (`crushbone`)**: to the north of Greater Faydark, near the orc camps/tunnel; the orc camps near the tunnel are static, other orc groups roam.
- Zone map/reference: https://www.eqarchives.com/zones/view/gfaydark ; http://everquest.allakhazam.com/db/zone/56 ; https://wiki.project1999.com/Greater_faydark ; https://eqlbase.com/zones/gfaydark . The mod's `zone_points.json` (107 zones, 268 points from public PEQ `zone_points` joined to `zone`) is the authoritative source for coordinates/targets; `_regions.json` gives the zone-line trigger leaves in each zone.

Other classic connections (from P99/EQ Archives/Allakhazam zone pages; verify exact trigger coordinates with PEQ `zone_points.json` and `_regions.json` before wiring):

| Region | Zone | Leads to |
|---|---|---|
| Faydwer | Greater Faydark (`gfaydark`) | Northern Felwithe, Lesser Faydark, Butcherblock, Crushbone |
| | Northern Felwithe (`felwithea`) | Greater Faydark, Southern Felwithe |
| | Southern Felwithe (`felwitheb`) | Northern Felwithe |
| | Butcherblock (`butcher`) | Greater Faydark, South Kaladim (`kaladima`), docks/boat to Ocean of Tears; likely Steamfont via pass (verify) |
| | South Kaladim (`kaladima`) | Butcherblock, North Kaladim (`kaladimb`) |
| | North Kaladim (`kaladimb`) | South Kaladim |
| | Steamfont (`steamfont`) | Ak'Anon (`akanon`), Lesser Faydark, (verify Butcherblock) |
| | Ak'Anon (`akanon`) | Steamfont |
| | Lesser Faydark (`lfaydark`) | Greater Faydark, Steamfont, Castle Mistmoore |
| | Crushbone (`crushbone`) | Greater Faydark |
| Antonica (west) | North Qeynos (`qeynos2`) | Qeynos Hills (`qeytoqrg`), South Qeynos (`qeynos`), Qeynos Catacombs (verify) |
| | South Qeynos (`qeynos`) | North Qeynos, Qeynos Catacombs, docks (Erud's Crossing boat to Erudin/Toxxulia) |
| | Qeynos Hills (`qeytoqrg`) | North Qeynos, Blackburrow, Surefall Glade (`qrg`), Western Plains of Karana (`qey2hh1`) |
| | Surefall Glade (`qrg`) | Qeynos Hills, Western Plains of Karana |
| | Blackburrow (`blackburrow`) | Qeynos Hills, Everfrost Peaks (`everfrost`) |
| | Halas (`halas`) | Everfrost Peaks |
| | Everfrost Peaks (`everfrost`) | Halas, Blackburrow, Permafrost |
| Antonica (east) | West Freeport (`freportw`) | East Commonlands (`ecommons`), North Freeport (`freportn`), East Freeport (`freporte`) |
| | North Freeport (`freportn`) | West Freeport, East Freeport (verify) |
| | East Freeport (`freporte`) | West Freeport, East Commonlands? (verify), docks/boat to Ocean of Tears and Erud's Crossing (verify) |
| | East Commonlands (`ecommons`) | West Freeport, West Commonlands (`commons`), Nektulos Forest (`nektulos`), Northern Desert of Ro (`northro`), Befallen? (Befallen is in West Commonlands; verify) |
| | West Commonlands (`commons`) | East Commonlands, Kithicor Forest (`kithicor`), Befallen |
| | Kithicor Forest (`kithicor`) | West Commonlands, Highpass Hold (`highpass`), Misty Thicket (`misty`) (verify) |
| | Rivervale (`rivervale`) | Misty Thicket (`misty`) |
| | Misty Thicket (`misty`) | Rivervale, Runnyeye, Kithicor (verify) |
| | Grobb (`grobb`) | Innothule Swamp (`innothule`) |
| | Oggok (`oggok`) | The Feerrott (`feerrott`) |
| | Innothule Swamp (`innothule`) | Grobb, Upper Guk, The Feerrott, (verify South Ro) |
| | The Feerrott (`feerrott`) | Oggok, Innothule Swamp, Cazic-Thule |
| Odus | Toxxulia Forest (`tox`) | Erudin (`erudnext`), Paineel (`paineel`), Kerra Island (swim west), Erud's Crossing (boat from Erudin docks) |
| | Erudin (`erudnext`) | Toxxulia Forest, Erudin Palace (`erudnint`) |
| | Erudin Palace (`erudnint`) | Erudin |
| | Paineel (`paineel`) | Toxxulia Forest, The Warrens, The Hole |
| Neriak | Nektulos Forest (`nektulos`) | Neriak Foreign Quarter (`neriaka`), East Commonlands, Lavastorm Mountains (`lavastorm`) |
| | Neriak Foreign Quarter (`neriaka`) | Nektulos Forest, Neriak Commons (`neriakb`) |
| | Neriak Commons (`neriakb`) | Neriak Foreign Quarter, Neriak Third Gate (`neriakc`) |
| | Neriak Third Gate (`neriakc`) | Neriak Commons (and Palace `neriakd` later/verify) |

Sources: P99 zone pages (for example https://wiki.project1999.com/Greater_faydark , https://wiki.project1999.com/Qeynos_Hills , https://wiki.project1999.com/Neriak , https://wiki.project1999.com/East_Commonlands , https://wiki.project1999.com/Toxxulia_Forest , https://wiki.project1999.com/Paineel , https://wiki.project1999.com/Everfrost_Peaks ), https://en.wikibooks.org/wiki/EverQuest/Zones , EQ Archives zone map https://eqarchives.com/zones , `docs/reference/eq-test-space.md` zone-lines section. **Caveat**: the table above is directional/topological and has several "verify" flags; exact locations must come from PEQ `zone_points.json` + `_regions.json` (the mod already bundles 268 classic/Kunark points across 89 zones). Do not treat this table as coordinate-accurate.

## 4. Roaming mobs and static spawns

The mod's PEQ research (`docs/reference/zone-population-research.md`) is the strongest source:
- EQ/PEQ moves an NPC in only two data-driven ways: (1) **path grid**: `spawn2.pathgrid > 0` -> walk `grid_entries` waypoints (3 s or grid-specified pause at `pause` points; `heading = -1` faces travel direction); (2) **roam box**: pathgrid 0 and spawngroup has `dist > 0` + `min_x/max_x/min_y/max_y` -> pick random points inside box. Neither -> **stationary** (guards, shopkeepers, camp guards, most city NPCs).
- Data scale in the kept PEQ dump: 20,065 spawns across 103 zone files; 7,896 have a path grid, 174 have a roambox (153 with no grid; 87 South Karana, 42 East Freeport, 12 Burning Wood, 12 Lake of Ill Omen).
- Greater Faydark example: 382 spawns, 234 with a grid, 148 without. 25 named `Guard ...` spawns: 11 static (Guard Brookrock, Orcflayer, Crystalwind, Highmoon, Fayfear, Rainstrider, Fireblight, Sunweaver, Pineshade, Pinebramble, Streamtree); 14 patrol Kelethin walkways (Guard Dayblaze 204, Sunblaze 205, Treestrider 212 ... Moonwind 225; 13-90 waypoints). Faerie guards also patrol grids 105/106.
- Orcs outside the Crushbone tunnel: camp clusters around EQ loc `(428, 1889)`, `(412, 1872)`, and `(-137..132, 2373..2404)` near the Crushbone zone point `(-55, 2600)` are **static camp guards** (spawns 9526-9555 etc., pathgrid 0); many other GFaydark orcs roam on real grids (e.g. 9254-9302, 9321-9322, 9515, 9519, 9537, 9546-9547, 9550, 9552, 38061).
- Spawn groups: `spawnentry.chance` is a weight inside a group; roll once per respawn (placeholders: Xicotl 20%, Lord Elgnub 10+10%, Mammoth 20%, Lteth Val scribe 20%, Tykar 14-16% per entry). Respawn times: ~640 s for most city spawns, 300-360 s some quest nameds, 1720 s Xicotl, 1200 s Hayle, 14400 s Lucan.
- Mod rule: pathgrid > 0 with usable waypoints -> walk grid; else roambox -> random roaming; else stand still. Do not invent ring roaming for gridless NPCs (that was the 0.76.0 bug Paul reported: static guards and Crushbone-entrance orcs roamed).

Classic starting-zone roamer examples to include in data:
- GFaydark: roaming orc pawns/centurions/oracles/shamans on grids between Crushbone/Orc Hill and Kelethin; static camps near Crushbone tunnel; static guards + Kelethin walkway patrols; bats, wolves, spiders, wasps, faeries, pixies, brownie scouts, decaying skeletons, bandits (bandit camp approx `(-1260, -706)` on P99 map; Orc Camps marker on P99 map).
- Qeynos Hills: gnolls (Blackburrow entrance), rabid wolves/bears, scarecrows; Blackburrow patrols.
- Commonlands: orc/gnoll camps, roaming griffon (rare), undead near Befallen/Kithicor.
- North/South Ro, Innothule, Feerrott, Toxxulia, Steamfont, Butcherblock, Misty Thicket: classic newbie wildlife with PEQ grids/roamboxes; use PEQ data where available.
- Respawns and placeholders as above; do not respawn unique quest nameds without their placeholder graph.

## 5. NPC dialog and quests

Classic dialog behavior:
- Target an NPC and press **H** (Hail) to start dialog; H is the classic hail key (P99/User Interface Guide lists H = Hail, though classic also used keywords). Dialog text appears in the chat window in classic; the port's requested UI is a black semi-transparent box at the bottom that fades to fully transparent at the top, with the NPC's text on the right and selectable player options on the left.
- Classic quests use keyword triggers and item turn-ins ("give X to Y"), often with faction checks and faction hits; many have no dialog tree. The port can present those as dialog options/quest steps while keeping the classic text style ("Hail, traveler", bracketed keywords, "What do you have for sale?" for merchants).
- Quest examples around Kelethin/GFaydark (P99/EQL wiki lists): Orc Hatchets (Kelethin), Pixie Dust (Kelethin Ranger and Rogue variants), Scout Blade, Scouts Cape, Scouts Leggings, Trueshot Longbow, Spiderling Silks, Emerald Warriors' Items, Orc Vest, Call of Flame, Kilij's Plans, Rain Caller (higher level), plus roaming Orc Runner (Kelethin). Use original wording for the port, not copied long text.
- Other classic starting-city quests: Qeynos Gnoll Bounty / Moonstones / Rabid Wolves (Qeynos Hills); Rivervale's Shakey's Stuffing (Nostrolo Tambourine); Freeport's SoulFire (Paladin, multi-step quest with Kalatrina Plossen/Valeron Dushire in North Freeport, Altunic Jartin in East Commonlands, Tykar Renlin in East Freeport, Ariska Zimel, Xicotl in Mistmoore, Sir Lucan D'Lere, Brother Hayle in Splitpaw); Freeport story NPCs and homes listed in `docs/reference/zone-population-research.md`.
- Merchant dialog: "What do you have for sale?" opens vendor window; class guild merchants sell spells/songs. In this port levels 21-50 scrolls are sold by class guild merchants; classic actually sold spells from level 1, so note the difference.

Sources: https://wiki.project1999.com/Greater_faydark , http://eqlwiki.com/Greater_Faydark , `docs/reference/questing-proposal.md` (SoulFire detail and classic quest design), `docs/reference/zone-population-research.md`, EQL wiki UI guide http://eqlwiki.com/User_Interface_Guide .

## 6. Classic items, weapons and armor visuals

Armor families in classic (names/stats are facts; descriptions should be original):
- **Cloth** (all classes, caster starter), **Leather** (druid/monk/rogue/ranger/shaman starter), **Raw Silk** (caster upgrades), **Studded Leather**, **Silk**, **Banded Mail** (crafted plate-ish for cleric/paladin/warrior/SK, bronze-brown), **Chainmail**, **Ringmail**, **Scale**, **Bronze** (common melee upgrade), **Crafted** (dwarven/gnome cultural), **Mithril** (rare), **Rubicite** (iconic red classic plate from Cazic-Thule/Fear), plus planar class sets: **Indicolite** (Warrior), **Ethereal Mist** (Cleric), **Valorium** (Paladin), **Thorny Vine** (Ranger), **Umbral Platemail** (Shadow Knight), **Vermiculated** (Shaman), **Shiverback-Hide** (Monk), **Imbrued** (Bard), **Woven Shadow** (Rogue), **Rune Etched** (Necromancer), **Blighted** (Wizard), **Carmine** (Magician), **Apothic** (Enchanter), **Insidious** (Rogue? verify; planar sets from Fear/Hate/Sky).
- Slot families: Head, Neck, Ear (x2), Face, Chest, Arms, Wrist (x2), Hands, Finger (x2), Waist, Legs, Feet, Main Hand/Offhand/Range. Stats on classic gear: STR/STA/AGI/DEX/WIS/INT/CHA, HP, MANA, AC, resists, +ATK, haste %, run speed %.
- Class armor restrictions: small/medium/large sizes; robe classes (monks, barbarians, dwarves, halflings, ogres, trolls, wood elves, half-elves cannot wear robes in classic per P99 Choosing a Race); plate classes restricted by race (e.g. Iksar cannot wear plate; not classic 12).
- Iconic classic items for debug tiers (see `Scripts/Game/Items` for the port's 323-item database and 42 gear sets):
  - Starter/newbie: cloth tunic/robe, leather tunic, small/medium/large newbie armor, Rusty Short Sword/Long Sword, Rusty Dagger, Splintered Club, Short Bow, newbie shield/note; stats low, AC 1-5.
  - Medium (15-25): Banded Armor set (crafted plate-ish, AC ~3-5 per piece), Bronze armor, Chainmail, Scale, Fine Steel weapons (Fine Steel Long Sword 6/28, Fine Steel Rapier 5/23, Fine Steel Dagger, Fine Steel Warhammer, Fine Steel Great Staff), Jewelry (Collar of Undead Protection? etc.), Lamentation (9/19? classic), Dagas, Bloodmoon, Staff of Writhing? (verify classic era), Shining Star of Light? Keep researched facts in the item data.
  - Best-in-slot classic (50 raid): Rubicite Breastplate (AC 19), Rubicite Boots (AC 10), Rubicite Collar (AC 8, DEX +5), Cobalt armor (Kunark-era? Cobalt is classic Plane of Fear? Cobalt drops from Cazic-Thule/Fear; mark era accurately), planar class sets above, Fine Steel, weapons such as Earthshaker (2H, from Cazic-Thule? classic), Short Sword of the Ykesha (Lower Guk, classic era), Fanged Skull Stiletto, Wu's Fist of Mastery (Monk), Theurgist's Star (Wizard), Aldryn (Bard? verify), etc.

Weapon models and armor texture/tint:
- Classic client: each weapon item points to a **weapon model/graphic** in the client files (EQ uses simple low-poly meshes for sword/axe/mace/staff/bow/dagger/spear/fist styles; the same base model is reused with texture/tint and scale). Public wikis do not publish a clean item->model-code table for every item; verified exact EQ model codes per item are hard to obtain without client data. Practical port approach: give each item a stable `ModelKey`/style (sword, long_sword, short_sword, dagger, mace, warhammer, staff, great_staff, spear, axe, bow, fist, instrument) + length/grip/tint; resolve to an extracted weapon glTF if a matching local asset exists, otherwise build a simple procedural mesh in that style. Mark `EqModelCode` as a hint, not guaranteed.
- Classic armor visuals: the client swaps **per-slot armor textures** on the race model (chest, legs, arms, feet, wrists, head/helm) from the global character texture archive; each armor family has a distinct texture look (cloth, leather, chain links, plate, robe) and many items add a tint/dye color (Rubicite = red, bronze = brown, fine steel = steel grey, cobalt = blue). Exact internal texture file names (e.g. `plate01`, `chain01`) are client-file details not reliably documented publicly; use family texture keys + tint hex (e.g. `plate01` + `#b03a2e` for Rubicite) and swap material albedo/tint on equipped slots. Research the actual extracted armor textures in the local EQ asset extractor output when available; never commit EQ assets.
- Reference pages for item looks: P99 armor set category https://wiki.project1999.com/Category:Armor_Sets (e.g. Rubicite set page https://wiki.project1999.com/Rubicite_Armor_Set ), P99 item pages include icons and screenshots; Allakhazam item pages e.g. Fine Steel Long Sword; EQ Archives item pages; classic model sheet from Shendare http://www.shendare.com/EQ/Emu/EQRI/RoF2_EQZones.htm (lists race model texture/head/face ranges and zone NPC models). For weapon/armor visuals, in-game screenshots and the local extractor's texture/models are the best authority.
- Visual resolver contract in the port: per equipped slot, resolve `ArmorVisual { TextureKey, TintHex, Material }` or `WeaponVisual { ModelKey, LengthMeters, GripOffset, TintHex, IsTwoHanded, IsRanged, Style }`; apply tint to the race model's armor material regions and attach the weapon mesh to the hand bone.

Sources: `Scripts/Game/Items` (ItemsCore agent's classic item database: 323 items, 42 gear sets), P99 wiki Rubicite Armor Set and Fine Steel pages, P99 forum on classic armor texture regions ("separate textures for different parts of the model is what allowed classic armor textures to work"): https://www.project1999.com/forums/showthread.php?t=218475 , Shendare client inventory, Allakhazam: https://everquest.allakhazam.com/ . Treat exact model codes/texture names as unverified unless checked against the user's local EQ assets.

## 7. What the game data should cover (practical scope)

17 user requests ask for content that in classic EQ spans 100+ zones and thousands of NPCs/items/spells. A realistic first pass:
- Full classic race/class/deity/start-location rules and 12 races x valid classes; 14 classes with 1-20 auto abilities and 21-50 vendor scrolls (at least core kit per class).
- Greater Faydark / Kelethin as the richly populated zone (guild halls, guards, merchants, Orc Hill/Crushbone orcs, wildlife, roaming grids, quests, zone lines to Felwithe/Lesser Faydark/Butcherblock/Crushbone).
- One guild hall + starter quest + local wildlife + zone lines for each other starting city (Freeport N/W/E, Qeynos 2, Surefall Glade, Halas, Erudin/Paineel, Felwithe A/B, Neriak B/C, Kaladim A/B, Grobb, Oggok, Rivervale, Ak'Anon).
- Zone line data for those zones; the mod's PEQ `zone_points.json` + `_regions.json` is the source of truth for coordinates and destinations.
- Item/visual data for all 16 slots x 14 classes x 3 debug tiers; named classic items and families; procedural fallbacks for missing local weapon/armor assets.

## Key corrections / things the code should use

1. Zone scale = **3.048 m per raw scene unit** (0.3048 m per EQ foot x 10 scene units); characters = **0.36 m per EQ foot**: Wood Elf 1.80, Human 2.16, Ogre 3.24, Gnome 1.08, etc. Never derive zone scale from human mesh bounds. Re-bake stale caches (unitScale ~0.3).
2. Only valid classic race/class combos should exist; ignore the generic fallback rows in `start-zones.md` for non-classic pairs.
3. GFaydark connections: Northern Felwithe (SE road), Lesser Faydark (~2/3 across S edge), Butcherblock (W wall/path), Crushbone (N, orc camps). Use PEQ `zone_points.json`/`_regions.json` for exact triggers, not this table's approximate directions.
4. Roaming: only pathgrid > 0 or roambox > 0 NPCs roam; static guards/camp mobs must stay still. GFaydark: static orcs at the Crushbone tunnel, roaming orc grids elsewhere, Kelethin guard patrols, most city NPCs static.
5. Dialog: H hails targeted NPC; bottom black fading-top box; NPC text right, selectable options left; merchants open vendor; guildmasters offer quests and (level 21+) spell scrolls for their class.
6. Armor visuals: per-slot texture family swap + tint hex; weapons: model key/style + length/grip/tint, using local extracted assets when present, procedural fallback otherwise. Exact EQ texture/model names and item tables need local asset verification.
