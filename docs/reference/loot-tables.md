# Loot tables

Every creature in the 73 launch zones and Greater Faydark drops what its own table says, raid bosses included. The [per-zone pages](../research/loot/README.md) list the items and the chance of each per kill.

## Source

- The numbers come from the EQMacEmu (TAKP) database dump of 2026-11-18. It is a later rebuild of early EverQuest. **No table of 1999 drop rates was found, so no rate here is confirmed launch data.**
- A second database from the same family (Project Quarm, dump of 2026-10-25) was only compared. Of 3,543 creatures with a table in both, 2,855 have the same items. Of 85,771 shared drops, 85,075 have a chance within 10%. The two share ancestors, so this does not prove the numbers.
- Four items drop here that Quarm holds back until later: Ichor (giant wooly spider), Torn burnt book (Lord Nagafen), Imbued Granite Spauldors (the Hole) and Mask of Deception (ghoul assassin).

## Era

The tables are those of the launch version, March to October 1999. Drops that a later expansion added are left out. So are the quest pieces that arrived with the Temple of Solusek Ro on 1999-10-13, and items that were removed that day drop. The planes of Fear, Hate and Sky opened after launch and use their first version. The `FLAGS` constant in `tools/import-loot.cjs` holds this choice.

## Known gaps

- Manastone and Guise of the Deceiver do not drop. The source has no drop for them, and Quarm's is its own invention.
- A creature without a table in the source drops nothing. These are mostly merchants, boats and clockworks. The zone pages list them.
- Loot that a quest script hands out at death is not imported. One script in the launch zones does this (Bronin Higginsbot, Misty Thicket).
- The game has no shoulder, back, off-hand, range or ammo slot. Those items drop and can be sold, and their description shows their numbers, but they cannot be worn. Race limits are shown and not enforced. Procs, clicks and worn effects are text only.

## In the game

- `Scripts/Game/Content/Loot.tables.json` holds the tables and `Loot.items.json` the 2,291 items. Both are written by the importer, so do not edit them by hand.
- `LootTables.Find` picks the table by the creature's type number in the source, never by `NpcDef.Id`. Greater Faydark has numbers from another database, and older hand-written NPCs have none. Those go by name and nearest level in the zone, then by the same name in any zone within three levels. A creature that is still unknown gives its own coin and no items.
- `LootTables.Roll` follows the emulator's rules. A table has coin and several lists. Each list is tried a number of times at a probability. A list without limits rolls every item on its own. A list with a limit or minimum picks items by weight, and the minimum picks always succeed.
- `DroppedItems` turns the item rows into game items. A hand-written item with the same name and slot keeps its id and look, and takes the sourced stats, damage, delay, classes and sell value. Dropped items carry their own EverQuest icon number.
- `CAMP_CHECK_CHAT_ONLY=1` with `--self-test` checks the tables, items and icon numbers, measures some rates over 20,000 kills, and prints every attackable spawn that found no table.

## Import again

Put the two extracted SQL dumps anywhere outside the project, then run:

`node tools/import-loot.cjs <takp.sql> [quarm.sql]`

It rewrites both JSON files and the zone pages.
