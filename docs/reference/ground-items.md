# Dropping and deleting items

## Dropping

Pick up an item and click the ground, or drag it out of its window onto the world. A split stack drops only that part, and Shift while dragging drops one. Worn gear works too, and a bag goes with everything in it. It lands a step ahead of the player, beside whatever lies there already.

- A question comes first, unless "Ask before dropping items" is turned off in Options, Gameplay. `GameSettings.ConfirmDrop` holds that for this computer.
- Anybody can pick it up with a click. After 30 minutes it is gone, also while nobody is in the zone. EverQuest's emulator takes 5 minutes. The longer time is a choice, `DroppedThing.Minutes`.
- No Drop items stay with their owner, and so does a bag that holds one.
- Nothing can be dropped on a ship, from the bank, from a trade or from a trader's stall. A swimmer's item sinks to the bottom.
- A Lore item that the player already has cannot be picked up, also when it is inside a bag.

## Deleting

The Delete button in the character window takes the item under the pointer, or one dragged onto it, after a question that cannot be turned off. This works for No Drop items as well.

## How it works

- `Scripts/Game/GameplaySession.Dropped.cs` has the rules, `DroppedThing` is one thing with its contents, and `ConfirmPrompt` asks. `DraggedItem.Out` takes an item away from the player.
- They are apart from the things that quests put on the ground, but `GroundItems` draws both.
- `WorldSave.Dropped` keeps them with the zone.
- In a zone that a server runs, they lie on the server. A game sends `LayDown` before it saves the character without the item, and `TakeDropped` to reach for one. The server answers with `Dropped`: what lies there, what is gone, and what the player got. Others see name and amount, not what is in a bag. The first to reach for a thing gets it.
- The server puts nothing down far from the player, hands nothing out from more than 15 m away, and keeps 300 things a zone. What does not fit goes back to its owner.
- In a zone that the server does not share, they lie only in the game of whoever dropped them.
- `CAMP_CHECK_INVENTORY_ONLY=1` checks windows and rules, `CAMP_CHECK_ONLINE_ONLY=drops` two players on a server.
