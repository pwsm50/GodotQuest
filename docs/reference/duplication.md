# Items and coins exist once

Nothing may come out twice when somebody pulls a cable, kills the game, walks into another zone at the wrong moment or logs in twice, or when the server crashes. Nothing may get lost either.

The server owns the world and each game owns its character ([online play](../online-play.md)). So every trade, drop and hand-in crosses from one to the other, and the two are saved at different times. Two rules hold them together.

## What the server gives

The server owes it: `GameServer.Owe`.

1. It writes the message with a number to `ledgers/<character>.json`, then sends it as `Msg.Due`.
2. The game takes each number once. `Till.Settled` holds the last one and is saved with the character (`CharacterSave.Settled`).
3. When the server has stored a character with that number, it forgets the message.
4. Whoever comes into a zone gets everything that is still open, and then `Msg.Ledger`.

While the game changes zones it takes nothing (`OnlineClient.Till` is null), because its character has been noted already. The same things come again in the next zone. A handler must therefore not pass over a message while `OnlineClient.Owed` is true.

This goes for finished trades, sold and bought stall goods, shared coin, spoils of player killing, things picked up, free corpses, quest rewards, and gifts that a creature gives back.

## What a player gives

- **Drops, hand-ins, gifts to a charmed creature, and spoils** go through `GameplaySession.GiveAway`. It takes the item off the character, notes it in the save under a number, sends that save, and then the message. After a lost connection `Msg.Ledger` says how far the server has got, and what never arrived goes back into the bags.
- **Trades and stalls** need both players, so the goods are set aside in the save first (`SaveFirst`). Until the server has said how it ended, the game does not hand them back.

## What the server keeps

A zone is saved in the same frame in which something is dropped, picked up or taken from a free corpse. After a sale to a merchant or the death of a creature it is saved within a second, so a crash does not bring back a boss with its loot. Players lose at most 15 seconds of anything else.

## Smaller rules

- Spent charges stay spent: when an item does not fit into the bags, is sold and bought back, or is handed to somebody who returns it. A merchant keeps a used item apart from new ones.
- What lies in the window for giving things to a creature is still the player's. It is in the save and comes back after a lost connection. What the creature then keeps for a quest is saved with the zone in the same frame.
- An item click needs the item in the bags at its start and at its end. The bank, an open trade and a satchel on sale do not count.
- Coin stops at 2,147,483,647 copper and does not wrap around.
- In a zone that the server has no files for, nothing can be dropped, and merchants do not keep what players sell.
- The server gives nobody anything that lies more than 15 m away.
- Of the [Breastplate of the Sleeper](sleepers-tomb.md#the-one-breastplate) a server gives out a single one, ever. The same goes for every other [mythical item](mythical-items.md).
- Debug tools do nothing on a server unless the host types `debug name`, for an account or one of its characters. The same again takes them back.

## What this does not stop

A player who changes their own copy of the game can still write items into their own character, because each game owns its character. The host gets a [report](anti-cheat.md) about items that nothing explains, and can undo them. That is why a server is for people you invite. The server does refuse what it can see: a second hand-in under the same number, reaching from afar, debug requests, and [closed zones](expansions.md#how-it-stays-closed).

A sale to a merchant that breaks off with the connection can lose what the merchant would have shown on the shelf. The seller keeps the coin.

## New code

- Something for a player that must arrive: `Owe` in `GameServer`. If it comes out of a zone, add its message to `GameServer.Brings`. `Earnings.Hear` has to read it too, or the server takes what it brings for cheating.
- An item that a raid bids for belongs to nobody until it is confirmed: `GameServer.Deliver`, see [DKP](dkp.md).
- Something a player gives away: `GiveAway`, and add the message to `GameServer.TakeGift`.
- Something that goes from hand to hand on the ground of a zone: set `GameplaySession.Changed`.

## Checks

- `CAMP_CHECK_ONLINE_ONLY=dupes` with `--self-test`, best with `--zone gfaydark`: a real server and two players. It pulls the cable before the server hears something and before the answer arrives, changes zones in the middle, kills the server, and counts afterwards. The code is `DupeChecks.Online`.
- `CAMP_CHECK_INVENTORY_ONLY=1` has the rules for charges, shops and closed zones in a private world.
