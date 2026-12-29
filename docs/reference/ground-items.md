# Dropping and destroying items

## Dropping

Pick up an item and click the ground, or drag it out of its window onto the world. A split stack drops only that part, and Shift while dragging drops one. Worn gear works too, and a bag goes with everything in it. It lands a step ahead of the player, beside whatever lies there already.

- A question comes first, unless the player has [turned it off](questions.md).
- Whatever it is, it lies there as the same small bag. Nothing says what is inside, not a name, not a refusal ("You cannot carry what is in that bag"), and on a server not even the messages to the other games. Whoever picks it up finds out. Things that quests put on the ground keep their own look and name.
- Anybody can pick it up with a click. After 30 minutes it is gone, also while nobody is in the zone. EverQuest's emulator takes 5 minutes. The longer time is a choice, `DroppedThing.Minutes`.
- No Drop items stay with their owner, and so does a bag that holds one, or that holds a [filled bag](item-rules.md#bags-in-bags).
- Nothing can be dropped on a ship, from the bank, from a trade or from a trader's stall. A swimmer's item sinks to the bottom.
- A Lore item that the player already has cannot be picked up, also when it is inside a bag.
- Coins from the pointer can be dropped too. They lie in the same bag, and nothing says that it holds coins.

## Picking up

What is picked up comes on the pointer, not into the inventory. This goes for bags and for what quests put on the ground.

- A click on a slot puts it there, on another item it swaps, and on the ground it drops again. Escape puts it into the bags, and with full bags it stays on the pointer. So full bags do not stop anybody from picking something up.
- It is part of the character (`Inventory.Hand`): it has weight, counts for Lore and for quests, and is saved. After a zone change, a new login or a lost connection it is on the pointer again. Whoever dies leaves it on their corpse with the rest.
- When the pointer gets something else before the server answers, what arrives goes into the bags instead.
- Coins go into the purse at once, and that amount hangs on the pointer.

## Destroying

The Destroy button above the inventory slots in the character window takes the item or the coins under the pointer, or one dragged onto it, after a [question](questions.md). This works for No Drop items as well.

## How it works

- `Scripts/Game/GameplaySession.Dropped.cs` has the rules, `DroppedThing` is one thing with its contents, and `ConfirmPrompt` asks. `DraggedItem.Out` takes an item away from the player.
- They are apart from the things that quests put on the ground, but `GroundItems` draws both.
- `WorldSave.Dropped` keeps them with the zone.
- In a zone that a server runs, they lie on the server. A game sends `LayDown` before it saves the character without the item, and `TakeDropped` to reach for one. The server answers with `Dropped`: what lies there, what is gone, and what the player got. `LayDown` and that last answer carry an amount of copper and an item, and with copper there is no item. The others get only a number and a place. So the game of whoever reaches for something finds out only afterwards that it is a Lore item they have already, and then puts it back where it lay. The first to reach for a thing gets it.
- The server puts nothing down far from the player, hands nothing out from more than 15 m away, and keeps 300 things a zone. What does not fit goes back to its owner.
- In a zone that the server does not share, they lie only in the game of whoever dropped them.
- `CAMP_CHECK_INVENTORY_ONLY=1` checks windows and rules, `CAMP_CHECK_ONLINE_ONLY=drops` two players on a server.
