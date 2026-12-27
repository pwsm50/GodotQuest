# Loot tables

Every creature in the 73 launch zones and Greater Faydark drops what its own table says, raid bosses included. The [per-zone pages](../research/loot/README.md) list the items and the chance of each per kill.

## Source

- The numbers come from the EQMacEmu (TAKP) database dump of 2026-11-18. It is a later rebuild of early EverQuest. **No percentages from 1999 were found, so no rate here is confirmed launch data.** The period evidence below supports some of them.
- A second database from the same family (Project Quarm, dump of 2026-10-25) was only compared. Of 3,543 creatures with a table in both, 2,855 have the same items. Of 85,771 shared drops, 85,075 have a chance within 10%. The two share ancestors, so this does not prove the numbers.
- Three items drop here that Quarm holds back until later: Ichor (giant wooly spider), Torn burnt book (Lord Nagafen) and Imbued Granite Spauldors (the Hole).

## Period evidence

The [eq-archives](https://github.com/dbsanfte/eq-archives) collection was searched on 2026-12-27: the pages captured in 1999, the newsgroup posts from before December 2000, and one early and one late copy of every bestiary page.

- **Lower Guk, October 1999.** A list on gameznet.com (captured 1999-10-12) names one common and one rare item for 22 creatures. The database has both items for 20 of them, and stores all 20 as 75% and 25% in the same order.
- **Guise of the Deceiver** is the common item of the ghoul assassin on that list. The database has its later replacement, Mask of Deception, at 75%, so the Guise takes that place.
- **Manastone** is the rare item of the evil eye, next to the Bag of Sewn Evil-Eye. It gets 25% and the bag 75%, by the same pattern. A site reported on 1999-11-01 that Manastones had been taken out of the drop table, so they did drop at launch.
- **Bestiary pages from 2000 and 2001** list 1,171 items for creatures in these zones. The tables have 829 of them. The rest were not added: the pages give no rates, and many of those items arrived after launch.
- **Raid creatures.** Caster's Realm (2000) rates some raid items as rarer than others, where the database has flat chances. It gives no numbers and rests on few kills, so nothing was changed.
- Verant changed the drop rates in the planes of Fear and Hate in the patch of 2000-01-20. The database does not separate the state before and after.

## Era

The tables are those of the launch version, March to October 1999. Drops that a later expansion added are left out. So are the quest pieces that arrived with the Temple of Solusek Ro on 1999-10-13, and items that were removed that day drop. The planes of Fear, Hate and Sky opened after launch and use their first version. The `FLAGS` constant in `tools/import-loot.cjs` holds this choice.

## Known gaps

- The rates of Manastone and Guise of the Deceiver are worked out from the pattern above, not stored in the source (`LAUNCH_DROPS` in the importer). Their click effects do nothing yet.
- A creature without a table in the source drops nothing. These are mostly merchants, boats and clockworks. The zone pages list them.
- Loot that a quest script hands out at death is not imported. One script in the launch zones does this (Bronin Higginsbot, Misty Thicket).
- The game has no shoulder, back, off-hand, range or ammo slot. Those items drop and can be sold, and their description shows their numbers, but they cannot be worn. Race limits are shown and not enforced. Procs, clicks and worn effects are text only.

## In the game

- `Scripts/Game/Content/Loot.tables.json` holds the tables and `Loot.items.json` the 2,291 items. Both are written by the importer, so do not edit them by hand.
- `LootTables.Find` picks the table by the creature's type number in the source, never by `NpcDef.Id`. Greater Faydark has numbers from another database, and older hand-written NPCs have none. Those go by name and nearest level in the zone, then by the same name in any zone within three levels. A creature that is still unknown gives its own coin and no items.
- `LootTables.Roll` follows the emulator's rules. A table has coin and several lists. Each list is tried a number of times at a probability. A list without limits rolls every item on its own. A list with a limit or minimum picks items by weight, and the minimum picks always succeed.
- `DroppedItems` turns the item rows into game items. A hand-written item with the same name and slot keeps its id and look, and takes the sourced stats, damage, delay, classes, magic flag and sell value. Dropped items carry their own EverQuest icon number.
- `CAMP_CHECK_CHAT_ONLY=1` with `--self-test` checks the tables, items and icon numbers, measures some rates over 20,000 kills, and prints every attackable spawn that found no table.

## Import again

Put the two extracted SQL dumps anywhere outside the project, then run:

`node tools/import-loot.cjs <takp.sql> [quarm.sql]`

It rewrites both JSON files and the zone pages.
