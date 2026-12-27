# Merchants

1,024 of the 1,037 merchants in the 73 launch zones and Greater Faydark sell what their EverQuest counterparts sold. Target one and press H. Those without lines of their own open their wares at once.

## Source

- Stock, prices and greed come from the same TAKP database dump of 2026-11-18 as the [loot](loot-tables.md). It is a later rebuild. **No stock list from March 2000 was looked for, so none is confirmed from the period.**
- The state is March 2000, with the same rules as the loot. Goods that the database marks as Kunark or later are left out.
- Greater Faydark's creatures have numbers from another database, so its merchants are matched by name.

## Prices

- The listed price is the item's price times its sell rate, both from the database.
- Charisma changes it with the emulator's formula: 1.25 times the listed price at 75 charisma, never under 1.05. A few merchants are greedier. The emulator's authors call the formula a fit to recorded prices, because the real one is unknown.
- Two keys in the Plane of Sky have prices from 2000 instead: 420 platinum for the Key of Swords and 200 for the Key of the Misplaced, taken as what a player with 75 charisma paid. See [Plane of Sky](plane-of-sky.md).
- Guild scroll sellers use the listed prices too, where a scroll of that name exists. The others keep the older price by level.
- Selling works as before, from the inventory, for the full value and without a merchant. No item can be sold for more than it costs.

## Scrolls

Level 1 to 20 spells are still learned for free, and a scroll above that teaches its spell when bought. Scrolls that would teach the buyer nothing are listed, but cannot be bought: those of other classes, those already known, and those whose spell the game does not have. Merchants sell 657 different scrolls, and 637 of them have their spell. The other 20 are for [spells left out of the game](class-spells.md#not-in-the-game). A scroll works by itself once an ability with its name exists.

Guild scroll sellers offer every spell of their class above level 20, 570 in all. 498 of those are also on some merchant's own list. The other 72 came from drops or research in EverQuest and are only sold because the game has neither for them.

## Known gaps

- **13 merchants are empty.** Six sell only goods from later expansions: Valentin Fireheart, Kif, Liln Sedder, Mar Sedder, Tortuk Everhot and Rezslog. Seven have no stock in the database: Elytan Rantas, Tam Slyspan, Falia Frikniller, Agryn Moonfield, Jail Clerk Maryl, Dealer Shonta and Treasurer Lynn.
- **Merchant Vaelias** in Greater Faydark is not in the database. The general goods there are copied from the neighbors, which is a guess.
- Merchants refuse characters their faction dislikes. See [factions](factions.md).
- Food, drink, light, containers for tradeskills and similar goods can be bought, but most have no use in the game yet.
- Stock never runs out, and what the player sells does not appear at a merchant.

## In the game

- `Scripts/Game/Content/Merchants.json` holds the lists and `Loot.items.json` the items. Both are written by `tools/import-loot.cjs` ([how to run it](loot-tables.md#import-again)). In `Loot.items.json`, what only merchants sell comes after everything that drops, so that the ids of dropped items never change.
- `MerchantStock` finds a merchant's stock and works out prices. `SpellVendorUI` is the window.
- `CAMP_CHECK_CHAT_ONLY=1` with `--self-test` checks every merchant's stock, prices and icons, and buys from one.
