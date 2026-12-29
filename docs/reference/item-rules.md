# Item rules

Which items a character may own, wear and keep. The marks come from the same TAKP database as the items (`tools/item-rows.cjs`), and the rules follow its server.

| Mark | Rule |
| --- | --- |
| Lore | A character owns at most one: worn, in the bags, offered in a trade and in their own bank all count. A second one stays on the corpse, in the shop or with the other player. A quest that gives one that you have gives nothing. |
| No Rent | Gone when its owner has been away for more than 30 minutes, whether worn, in the bags or in their own bank. What was in such a bag is kept. |
| No Drop | Cannot be sold, traded or put in the shared bank places. |
| Races, classes | Only these can wear it. An illusion does not change that. |
| Deity | About 1,190 items are for the followers of certain gods. |

- The class and race lists name Iksar, Vah Shir and Beastlords too. They were left out before, so Beastlords could not wear about 2,150 items that are theirs.
- New characters start in the size of their race, such as a Small Cloth Shirt for a dwarf. The debug gear sets do the same, and wear one of a Lore item instead of two.
- What a character wore before these rules stays on until they take it off. Doubles of a Lore item from older saves stay as well. Gear always goes back on from one's own corpse.
- Items in the two shared bank places do not count for Lore and do not expire.
- A few summoned weapons and the Shadowed weapons have no race at all in the source. Only creatures carry them.

## Sizes

- Every item is tiny, small, medium, large or giant, and every bag has the largest size that it takes. Both come from the source (`size` and `bagsize`). The slots of the inventory, the bank and a trade take everything.
- What lay in a bag that is too small before there were sizes stays there. It can be moved within that bag and taken out, also through a trade or a corpse, but not put back in.
- New things go to the first free place that is large enough. When there is none, purchases and loot stay where they are, and what a quest or a trade gives waits for a place.
- Tradeskill kits and stations ignore sizes, because recipes take their parts from all bags.
- `Inventory.Takes` is the rule. Test: `SizeChecks.cs`.

## Bags in bags

- Only an empty bag goes into a bag, in the inventory and in the bank. There it cannot be opened, and nothing goes into it, also not by itself when loot or purchases look for a place.
- A filled bag needs one of the inventory's own slots, or one in the bank or a trade.
- Saves from before this rule stay as they are. The inner bag comes out with everything in it and opens again. Until then recipes and quests still find what is in it.
- A bag that still holds a filled one can neither be dropped nor traded. A server hands a dropped one back and ends such a trade, and both players keep their things.
- `Inventory.Nests`, `IsInner` and `HoldsFilled` are the rule. New code that puts things into bags uses `Store`, `StoreAt` or `Move`. Tests: `SizeChecks.cs`, and `LootChecks.cs` for refusing without losing or doubling anything.

## Reagents

- 185 class spells use up their components, such as bone chips for a necromancer's pet, and 10 only need theirs carried or worn, such as a Fire Beetle Eye. The tooltips on the hotbar and in the spell book name them.
- They are checked when the cast begins and again when it ends, and used up at the end. A fizzle or a broken cast costs none. Focus items of the Conservation kind spare a piece now and then, except Essence Emeralds.
- Not needed: a bard's instrument, which the song checks by itself, and the focus items that only make a pet stronger, see [pets](pets.md#items-that-strengthen-pets). Small Portal Fragments for Translocate are not asked for, because nothing here gives them.
- Test players and the debug option for all spells need no reagents. Neither do clicks on items.

`SpellReagents.json` comes from `tools/import-reagents.cjs`. The rules are in `CombatEngine.Reagents.cs`.

## Online

Bags and gear belong to each player's game, so these rules and the reagents run there, the same way on a server and in a private world. A trade is refused before it is accepted when it would bring a second Lore item. The server does not check any of it, except for a filled bag in a bag that is dropped or traded.

## Code

`Inventory.Gain`, `GainAt` and `Grant` bring in new items and check Lore. `Store`, `StoreAt` and `Keep` move or give back what the owner had, and do not. `CharacterState.CannotEquip` has the limits for wearing. `CharacterState.Expire` clears No Rent items, called by `CharacterSave` after a long absence. Test: `CAMP_CHECK_INVENTORY_ONLY=1` with `--self-test`.
