# Tooltips

Items, spells, songs, abilities and buffs all use the same card beside the pointer, in every window.

- `HoverCard.Attach(control, () => cards)` is all a window has to do (`Scripts/UI/HoverCard.cs`). The function runs when the pointer arrives. An empty list shows nothing. The cards follow the pointer, turn to its other side at the edge of the screen, and go away when the control does. Do not set `TooltipText` on the same control.
- `ItemCards.For(who, item, stack, compare)` makes the cards for an item, `AbilityCards.For(who, ability)` those for a spell, song or ability, and `AbilityCards.For(effect, ...)` the one for a buff. The hotbar, the spell book and merchants share them, so they cannot differ.
- `Card.Hint(text)` is a card with only a few words, for a button that does not explain itself.
- `who` is always the player at this computer. Everything comes from data that the player's own game has, so nothing goes over the network. Another player's gear or goods are compared with the player's own.
- `ItemCards` reads the fields of `ItemDef`. `ItemDef.Description` only appears for items that EverQuest does not have. A new field on an item needs a line in `Describe`, and one in `Effects` when it is something the item does.
- Numbers are exact, never a range over levels (Paul, 2026-12-30). `AbilityCards.Does` gives what a spell or song does for this player now: at their level, with the instrument in hand, a lasting discipline and learned abilities. A spell that is still too high has the numbers of the level that teaches it. The card is made when the pointer arrives, so it follows a new level or instrument by itself. A buff only shows the numbers it really has. Two exceptions are true ranges: a strength that is rolled with every cast (Shock of Magic), and creatures of several levels in the Bestiary. `CAMP_CHECK_SPELLS_ONLY=1` compares the words with a real cast.
- `CharacterSheetUI.EffectEffectParts` has the words for everything a buff or debuff does. A new property of `ActiveEffect` needs a line there, and a new kind of spell effect one in `ClassSpells.Describe`. `CAMP_CHECK_ITEMFX_ONLY=texts` goes through all properties and all spells and fails when something has no words. It takes a few seconds and needs no zone. `CAMP_CHECK_EFFECTS_ONLY=1` and `CAMP_CHECK_ONLINE_ONLY=effects` also check that the view returns however blindness ends.

## Colors

`Card.Facts`, `Card.Text` and `Card.Part` color by themselves: what begins with + is green, what begins with − is red, up to the next comma or full stop. Write gains and losses with a sign ("+15 strength", "−30% run speed"), not as "more" or "less". Only the comparison below colors by better and worse.

## Numbers on the character sheet

`CharacterState.GetAttributeLines` (`CharacterState.Sheet.cs`) lists each number with its parts, and the sheet makes a card of them. The parts that count add up to the total. Something new that changes a number needs its part there. A part named "The most there can be" or "The least there can be" where there is no such limit means that one is missing.

## Comparison

One more card for each worn piece that the item would replace: both rings, both ears, both wrists, or both hands for a weapon that can go in either. A two-handed weapon is compared with everything in both hands together, and an off-hand item with a worn two-handed weapon. Empty slots and worn gear itself have no comparison.

- The sign tells more (+) or less (−). The color tells better (green) or worse (red). Less delay, less weight and a lower ratio are better.
- Numbers are what the player gets at their level, after a recommended level took its share.
- Combat, click, worn and focus effects count as gained or lost.

## Mythical items

The rarest class of items (Paul, 2026-12-29). The word `Mythical` in an item's `flags` in `RaidGear.json` makes one (`ItemDef.IsMythical`). So far there is one, the [Breastplate of the Sleeper](sleepers-breastplate.md). Only those who took part in the kill [may loot them](mythical-items.md).

- The description and the window say **Mythical** in bold purple right under the name. The color stays in every theme.
- Their border sparkles: `MythicalBorder.cs`, `mythical_border.gdshader`. In a window it goes around the whole window.
- They tell who first looted the item, and the day and time on this computer's clock. The [record of the world](sleepers-tomb.md#the-one-breastplate) knows that, not the item, so it stays through every trade and nobody can fake it. `CharacterState.FirstLooted` answers by item id. An item from the debug tools has no such line until somebody has looted one in that world.

## Item windows

A right-click on an item opens a window with everything its description says (Paul, 2026-12-28). Any number can be open, and each moves and resizes on its own.

- It works wherever `HoverCard.Attach` shows an item: bags, worn gear, bank, merchants, loot, trades, the Bazaar, crafting, quest rewards and `/inspect`, and also on links in the chat and in the debug item list. A new window gets it without doing anything.
- **Use, Read, Scribe, Eat or Drink** is a button in the window of the player's own items. It uses the item where it is now, also after it was moved or worn. It is off while the item is in the bank or a trade, or when none is left.
- **Compare** hides or shows the worn gear beside it. The last choice counts for windows opened later.
- A right-click on a bag still opens the bag, and on a hotbar slot it still clears the slot. Shift and a right-click open a bag's own description. With an item on the pointer, a right-click on something that identifies tells about it as before.
- Escape closes the one in front. Closing the character sheet leaves them open. Entering another zone closes them.
- The first, second and further windows each remember their own place.

Code: `Scripts/UI/ItemWindows.cs`. `Card.Sight` says which item a description is about. Everything is in the player's own game, so nothing goes over the network. Using an item goes the same way as before.

## Tests

`CAMP_CHECK_INVENTORY_ONLY=windows` checks the item windows in a private world, and `CAMP_CHECK_ONLINE_ONLY=hover` also does on a server.


`CAMP_CHECK_INVENTORY_ONLY=hover` moves the pointer over every kind of window in a private world, `CAMP_CHECK_ONLINE_ONLY=hover` does so on a server, and `CAMP_CHECK_ONLINE_ONLY=social` compares what another player wears. `CAMP_CHECK_INVENTORY_ONLY=hoverall` makes the card of every item and ability and looks for text that does not fit.
