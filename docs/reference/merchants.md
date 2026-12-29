# Merchants

1,024 of the 1,037 merchants in the 73 launch zones and Greater Faydark sell what their EverQuest counterparts sold. With the [later zones](later-zones.md) it is 1,741 of 1,754. Right-click one within 14 m to open the shop. It closes 15 m away, like conversations, banks and lessons (GameplaySession.LeaveBusiness). Hailing (target one and press H) works too: those without lines of their own open their wares at once, the others offer them in the conversation.

The merchants of [Sunset Home](sunset-home.md) are for game masters only and have lists of their own.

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
- Each row has only the name, the price and the buttons, and for spells the level. Numbers and descriptions are in the tooltip. What is about the offer stays in the row: how many are left, and what a player sold.
- The Sell tab lists everything in the bags, one piece or a whole stack at a time. No Drop items, worthless items and bags that hold something are shown but refused. Worn gear is not listed.
- **Not for sale** on a row of the Sell tab marks that kind of item, every stack and later ones too. No merchant buys it until the mark is taken off, and auto-sell leaves it on the corpse. The player's own stall in the Bazaar, trading and destroying ignore the mark. It belongs to the character (`CharacterState.NotForSale`, saved in `CharacterSave`), so a server keeps it as well. `CAMP_CHECK_SELECT_ONLY=marks` and `CAMP_CHECK_ONLINE_ONLY=marks` check it, both with `--cache` holding gfaydark and butcher.
- Merchants are the only buyers since 2026-12-27; the Sell button in the inventory is gone. The auto-sell loot rule pays half the value anywhere, whatever the charisma or faction (Paul: "so there still a reason to seek out merchants"). It leaves No Drop items on the corpse. Tubal Weaver, Noresa Sparkle and Sonsa Fromp are so greedy that they pay less than half (about 44%) at 75 charisma.
- No item can be sold for more than it costs.

## Scrolls

Every scroll can be bought, also those of other classes, to give away. It goes to the bags and is [scribed](skill-training.md#spells-and-scrolls) from there. Scrolls whose spell the game does not have cannot be bought.

Guild scroll sellers offer every spell of their class. Of the 570 above level 20, 498 are also on some merchant's own list. The other 72 came from drops or research in EverQuest and are only sold because the game has neither for them.

## Shelves

- A merchant keeps what players sell and offers it at the item's full price with the usual markup. A wand keeps its spent charges. Each merchant has room for 80 kinds and 500 of one. After that, what lay there longest goes.
- What a merchant always sells, and No Rent items, are taken and paid for but not put on the shelf.
- 15 goods run out, at merchants on seven lists: 20 peridots, 20 bone chips, 20 of Crow's Special Brew, high quality ore bricks (300, 150 and 75), and the rest in later zones. Selling some back fills the shelf up. All of it returns 72 minutes after the first one was bought, one day in Norrath. The emulator refills when the merchant appears anew, which here would almost never happen, so that time is a choice.
- In a private world the shelves are saved with the zone. **On a server the zone owns them, and everyone in it shares them.** Whoever has the shop open sees changes at once. Buying something that can run out asks the server first, so two players never get the same thing. Prices and coin stay with each player's game, and the server only checks that the buyer is within 30 m.
- Goods sold by the auto-sell loot rule go nowhere.

`Shops` holds the shelves. `GameplaySession.Shops.cs` is the game's side and `SharedZone.Shops.cs` the server's. `CAMP_CHECK_ONLINE_ONLY=shops` tries it with two players.

## Known gaps

- 27 merchants of later expansions stood in their zones without a shop until 2026-12-28. Their stock is from TAKP. **The rate and greed they ask with were not at hand, so 42 of their goods use the usual rates: once the item's price, five times for scrolls.** The next import from the database replaces them.
- **Seven merchants have nothing to sell.** They still buy. Six others sell only goods from later expansions: Valentin Fireheart, Kif, Liln Sedder, Mar Sedder, Tortuk Everhot and Rezslog. The seven have no stock in the database: Elytan Rantas, Tam Slyspan, Falia Frikniller, Agryn Moonfield, Jail Clerk Maryl, Dealer Shonta and Treasurer Lynn.
- **Merchant Vaelias** in Greater Faydark is not in the database. The general goods there are copied from the neighbors, which is a guess.
- Merchants refuse characters their faction dislikes. See [factions](factions.md).
- Food and drink are used, see [survival](survival.md). Light sources can be bought but have no use yet.

## In the game

- `Scripts/Game/Content/Merchants.json` holds the lists and `Loot.items.json` the items. Both are written by `tools/import-loot.cjs` ([how to run it](loot-tables.md#import-again)). In `Loot.items.json`, what only merchants sell comes after everything that drops, so that the ids of dropped items never change.
- `MerchantStock` finds a merchant's stock and works out prices. `SpellVendorUI` is the window, with the Sell tab in `SpellVendorUI.Sell.cs`. `CameraRig.RightClicked` tells a short right-click from turning the camera.
- `CAMP_CHECK_CHAT_ONLY=1` with `--self-test` checks every merchant's stock, prices and icons, buys from one, sells to it and right-clicks it.
