# Merchants

1,024 of the 1,037 merchants in the 73 launch zones and Greater Faydark sell what their EverQuest counterparts sold. With the [later zones](later-zones.md) it is 1,741 of 1,754. Right-click one within 14 m to open the shop. Hailing (target one and press H) works too: those without lines of their own open their wares at once, the others offer them in the conversation.

## Source

- Stock, prices and greed come from the same TAKP database dump of 2026-11-18 as the [loot](loot-tables.md). It is a later rebuild. **No stock list from March 2000 was looked for, so none is confirmed from the period.**
- The state is March 2000, with the same rules as the loot. Goods that the database marks for a later expansion are kept apart (`additions`) and appear when the [expansion](expansions.md) is open. A scroll whose spell belongs to a closed expansion is not offered.
- Greater Faydark's creatures have numbers from another database, so its merchants are matched by name.

## Prices

- The listed price is the item's price times its sell rate, both from the database.
- Charisma changes it with the emulator's formula: 1.25 times the listed price at 75 charisma, never under 1.05. A few merchants are greedier. The emulator's authors call the formula a fit to recorded prices, because the real one is unknown.
- Two keys in the Plane of Sky have prices from 2000 instead: 420 platinum for the Key of Swords and 200 for the Key of the Misplaced, taken as what a player with 75 charisma paid. See [Plane of Sky](plane-of-sky.md).
- Guild scroll sellers use the listed prices too, where a scroll of that name exists. The others keep the older price by level.
- The Sell tab pays the item's price divided by the same markup, as the emulator does: 80% at 75 charisma, 95% at best. Charisma, faction and greed count as they do for buying.
- The Sell tab lists everything in the bags, one piece or a whole stack at a time. No Drop items, worthless items and bags that hold something are shown but refused. Worn gear is not listed.
- Merchants are the only buyers since 2026-12-27; the Sell button in the inventory is gone. The auto-sell loot rule pays half the value anywhere, whatever the charisma or faction (Paul: "so there still a reason to seek out merchants"). It leaves No Drop items on the corpse. Tubal Weaver, Noresa Sparkle and Sonsa Fromp are so greedy that they pay less than half (about 44%) at 75 charisma.
- No item can be sold for more than it costs.

## Scrolls

Level 1 to 20 spells are still learned for free, and a scroll above that teaches its spell when bought. Scrolls that would teach the buyer nothing are listed, but cannot be bought: those of other classes, those already known, and those whose spell the game does not have. Merchants sell 657 different scrolls, and 637 of them have their spell. The other 20 are for [spells left out of the game](class-spells.md#not-in-the-game). A scroll works by itself once an ability with its name exists.

Guild scroll sellers offer every spell of their class above level 20, 570 in all. 498 of those are also on some merchant's own list. The other 72 came from drops or research in EverQuest and are only sold because the game has neither for them.

## Known gaps

- **Seven merchants have nothing to sell.** They still buy. Six others sell only goods from later expansions: Valentin Fireheart, Kif, Liln Sedder, Mar Sedder, Tortuk Everhot and Rezslog. The seven have no stock in the database: Elytan Rantas, Tam Slyspan, Falia Frikniller, Agryn Moonfield, Jail Clerk Maryl, Dealer Shonta and Treasurer Lynn.
- **Merchant Vaelias** in Greater Faydark is not in the database. The general goods there are copied from the neighbors, which is a guess.
- Merchants refuse characters their faction dislikes. See [factions](factions.md).
- Food, drink, light, containers for tradeskills and similar goods can be bought, but most have no use in the game yet.
- Stock never runs out, and what the player sells does not appear at a merchant.

## In the game

- `Scripts/Game/Content/Merchants.json` holds the lists and `Loot.items.json` the items. Both are written by `tools/import-loot.cjs` ([how to run it](loot-tables.md#import-again)). In `Loot.items.json`, what only merchants sell comes after everything that drops, so that the ids of dropped items never change.
- `MerchantStock` finds a merchant's stock and works out prices. `SpellVendorUI` is the window, with the Sell tab in `SpellVendorUI.Sell.cs`. `CameraRig.RightClicked` tells a short right-click from turning the camera.
- `CAMP_CHECK_CHAT_ONLY=1` with `--self-test` checks every merchant's stock, prices and icons, buys from one, sells to it and right-clicks it.
