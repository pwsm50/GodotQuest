# Player traders in the Bazaar

On a server with The Shadows of Luclin open, players sell to each other in the Bazaar, as in EverQuest. In a private world there is nobody to sell to, so only the zone's merchants trade there.

## Selling

1. Buy a Trader's Satchel from Merchant Tekrama in the Bazaar. It has ten places.
2. Put the goods into it. The satchel itself has to lie in the inventory, not in another bag. Any number of satchels works, up to 80 different goods.
3. Type `/trader`, give each thing a price for one, such as `12p 5g`, and press Begin trading.

- Whatever has no price is not sold. No Drop items and bags with something in them cannot be. Prices are remembered for each item.
- Others see "(Trader)" behind your name. Each sale is a line in the chat, and the coins come at once.
- What is in the satchels stays there while you trade. You cannot move, eat, sell or combine it.
- Moving, dying, leaving the zone or logging out ends it. So does selling the last thing.

## Buying

- `/bazaar` lists what all traders in the zone sell. Search by item or trader, choose a kind, or show only what you can wear. Pointing at an icon shows the item.
- Right-click a trader, or choose See their goods in the menu of the target frame, to see only theirs. A trader's name in the list targets them.
- You have to stand within 10 m to buy.

## Known gaps

- EverQuest's search also has fields for race, stats and prices. Here there is the name, the kind and the order by price.
- A trader can still float with a levitation spell. EverQuest takes it off.
- Prices cannot be changed while the stall is open.
- If the seller's connection breaks in the same moment as a sale, the goods can end up with both. Trades between players have the same gap.

## In the code

| File | What |
| --- | --- |
| `Net/Stalls.cs` | One row of a stall, and what a stall may have |
| `Net/GameServer.Stalls.cs` | The server's list. What it says is sold is sold |
| `Game/GameplaySession.Stalls.cs` | The player's side: opening, buying, taking goods out |
| `Game/Items/Inventory.Stall.cs` | Satchels, their lock, the prices |
| `UI/BazaarWindow.cs` | The window |

The seller's game sends its list once and locks the satchels until the server says that the stall is closed. A buyer's coins lie in `Inventory.Pledge` until the server answers. A save keeps them, and loading gives them back.

## Tests

`CAMP_CHECK_ONLINE_ONLY=bazaar` with `--self-test` trades both ways between two players on a real server. It needs the zone `bazaar` in the local EverQuest files.
