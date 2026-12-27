# Period player maps

Source: [Steve Prutz's EQ Map Preserve](https://www.steveprutz.com/eq/), read 2026-12-26. It hosts several hundred old player maps. The maps are not copied here.

## How far to trust them

- **Everlore maps carry a year stamp**, 1999 on most and 2000 on Fear, Kedge Keep and the Gorge of King Xorbb. The stamp is a copyright year. It is not a survey date, but something drawn on a 1999 map was very probably known by the end of 1999.
- **The Qeynos aqueducts map is the best dated:** drawn by Quix, copyright 1999, with spawn notes added by Invectus Stormborn on 2000-01-15.
- The Lord Khan, Kuan, Zealott, Draelon and other maps have no date. Several mix creatures from different patches. They show that a creature existed in the early years, not when it arrived.
- Not every map in the archive was opened. The ones cited in this project were.

## Creatures on dated maps

| Zone | Shown | Stamp |
| --- | --- | --- |
| Infected Paw | Ghanex Drah, Ren'Rex, a high shaman, guards, nobles | 1999 |
| Najena | Najena, Drelzna, BoneCracker, an ogre captain, an injured halfling, goblin camp | 1999 |
| Rathe Mountains | Findlegrob, Bindlegrob, Thindlegrob, Ankhefenmut, Zazamoukh, hill giants, skeletons | 1999 |
| Ocean of Tears | Allizewsaur, Boog Mudtoe, Oracle of K'Arnon, Gornit's and Zachariah Reigh's islands, spectres, aviaks | 1999 |
| Befallen | an elf skeleton, a skeleton lord, a shadow knight, troll and ogre shadow knights | 1999 |
| Estate of Unrest | gnome spelunker, bartender and nobles on floor 2, hag, knight and hand on floor 3 | 1999 |
| Solusek's Eye | fire goblin captain, reckless efreeti, lava elemental, Captain Bipnubble, Gabbie Mardoddle, CWG Model EXG, Marfen Binkdirple, Kindle, Singe, foreman, predator, torturer, bartender, drunkard, high shaman, goblin king | 1999 |
| Permafrost | Lady Vox, preacher, archeologist, alchemist, ice giant diplomat, king's room | 1999 |
| Kithicor | Thumper, haunted stone ring, orcs | 1999 |
| Butcherblock | Zarchoomi, dwarven bandits, goblin camps | 1999 |
| Qeynos aqueducts | Cuburt, Drosco, a nursing rat, smugglers, thugs, froglok, plague bringers, an exhausted guard, a baby alligator, a very hard named shadow knight | 1999 and 2000-01-15 |
| Gorge of King Xorbb | King Xorbb, evil eyes | 2000 |
| Plane of Fear | four temples, graveyard, Frightfinger and Fetid Fiend houses | 2000 |

## What the TAKP flag `Classic_OldWorldDrops` means

TAKP switches some creatures off with this flag. This project calls them absent from the classic state. The maps show that this should be read as **"not in TAKP's launch state", not "not in 1999"**:

- Findlegrob and Bindlegrob are switched off by it, yet both are on the 1999 Rathe Mountains map.
- Hasten Bootstrutter and the South Ro and Ocean of Tears ancient cyclopes are switched off by it. They serve the Journeyman's Boots quest, which search extracts of the patch notes date to 1999-10-13.

So the flag appears to mark additions made after launch, some of them within 1999. The files keep `classicEligible: false` for these, which suits a launch-day build. For a late 1999 build, consider each one. Others it switches off that appear on undated maps are Froon, Choon and the ghoul messenger (West Karana), GrimFeather (North Karana), Broon (East Karana), Redwind and Martar IceBear (Everfrost), Ortallius (South Ro), Meldrath (Steamfont, one entry), Sludge Dankmire (Runnyeye) and the silvered guards (Cazic-Thule).

## Named on maps but not in TAKP

Celissa Starbright (Qeynos Hills), Caninel, Paglin, Basil and a Splitpaw assassin (West Karana), Jairn and Bahkluna (East Karana), Squire Narl (East Commonlands), a minotaur hero (Steamfont), a warbone knight and a skeletal warrior (Lavastorm), a swirlspine guardian (Kedge Keep), restless magi (Unrest), Drosco and the plague bringers (Qeynos aqueducts). Close spellings were searched first. No timers or weights are known for them, so they stay out of the data.

## Landmarks taken from the maps

[tools/period-maps.tsv](tools/period-maps.tsv) holds the positions, as Y, X, with the image name. `~` means the position was read off the map's grid and is rough. `!` means the printed number was corrected:

- North Karana's gypsy camp is printed as Y -6550. The gypsies stand near -650, so a digit was taken as a misprint.
- North Ro's northern dervish camp is printed as Y -1300. The dervishes stand at +1300.

The Lavastorm gypsy camp, Caninel and the West Karana poison vendor were dropped because nothing in the data stood near their printed positions. Across the 51 printed positions kept, the nearest creature is typically about 40 units away, which supports the coordinate order used here.
