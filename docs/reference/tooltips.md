# Tooltips

Items, spells, songs, abilities and buffs all use the same card beside the pointer, in every window.

- `HoverCard.Attach(control, () => cards)` is all a window has to do (`Scripts/UI/HoverCard.cs`). The function runs when the pointer arrives. An empty list shows nothing. The cards follow the pointer, turn to its other side at the edge of the screen, and go away when the control does. Do not set `TooltipText` on the same control.
- `ItemCards.For(who, item, stack, compare)` makes the cards for an item, `AbilityCards.For(who, ability)` those for a spell, song or ability, and `AbilityCards.For(effect, ...)` the one for a buff. The hotbar, the spell book and merchants share them, so they cannot differ.
- `Card.Hint(text)` is a card with only a few words, for a button that does not explain itself.
- `who` is always the player at this computer. Everything comes from data that the player's own game has, so nothing goes over the network. Another player's gear or goods are compared with the player's own.
- `ItemCards` reads the fields of `ItemDef`. `ItemDef.Description` only appears for items that EverQuest does not have. A new field on an item needs a line in `Describe`, and one in `Effects` when it is something the item does.

## Comparison

One more card for each worn piece that the item would replace: both rings, both ears, both wrists, or both hands for a weapon that can go in either. A two-handed weapon is compared with everything in both hands together, and an off-hand item with a worn two-handed weapon. Empty slots and worn gear itself have no comparison.

- The sign tells more (+) or less (−). The color tells better (green) or worse (red). Less delay, less weight and a lower ratio are better.
- Numbers are what the player gets at their level, after a recommended level took its share.
- Combat, click, worn and focus effects count as gained or lost.

## Tests

`CAMP_CHECK_INVENTORY_ONLY=hover` moves the pointer over every kind of window in a private world, `CAMP_CHECK_ONLINE_ONLY=hover` does so on a server, and `CAMP_CHECK_ONLINE_ONLY=social` compares what another player wears. `CAMP_CHECK_INVENTORY_ONLY=hoverall` makes the card of every item and ability and looks for text that does not fit.
