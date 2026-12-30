# Corpse, loot and inventory handoff

Planning checkpoint before implementation. Start from main at e4ce23a plus the local worktree. The remote planning commit alone does not include the outstanding local chat, spawn, save and UI changes. Preserve those changes and the unrelated staged gitlink. Check git status and the files below before resuming. Build with dotnet build CampCheckGodot.csproj --no-restore. Play with .\run.cmd game. Prefer small headless checks with isolated saves.

## 1. Death and corpse lifecycle

Trace CombatEngine.HandleMobDeath through GameplaySession and ContentRuntime into ContentWorldRenderer. Currently dead holders are hidden immediately. Detach a distinct corpse per kill so a respawn or weighted replacement can coexist with pending loot. Play a non-looping death clip once and hold its final pose. Provide a fall animation for rigs without a usable clip. Keep corpses out of targeting and AI. Release visuals on collection or zone unload. Check rapid kills, respawns and restored corpses.

## 2. Zone loot and rules

Replace automatic kill coin credit with one pending record per kill, including a stable identity, source, position, coin and item quantities. Retain XP and quest credit on death. Open a single movable dark loot window automatically, append kills, allow individual and bulk collection anywhere in this zone and provide a reopen command. Never discard overflow. Save pending records per character and zone. Reopening or loading must not duplicate rewards.

Support manual, auto-loot, auto-sell at half the item value and auto-destroy by item key. Default to manual. Provide a rules button with a searchable catalog and editable selections. Rules first applied to new drops only. Since 2026-12-28 they also apply at once to what waits (Paul). No historical drop tables assumed. Document any provisional drops.

## 3. Inventory and bags

Inspect CharacterSheetUI, its Sheet/CharacterBag partial, equipment, vendors and CharacterSave. Replace Active Effects with twelve initially empty base slots. Model individual unstackables, quantity caps, splits across available slots and bags with their own contents. Bags inside bags: see [item rules](item-rules.md#bags-in-bags). Preserve old saves, equipped items and bag contents. Check full inventory, nested containers, item transfer, equipment and save round trips.

## 4. Currency

Keep CombatEngine.CoinsCopper as the single wallet balance. Use ten copper per silver, ten silver per gold and ten gold per platinum. Display denominations in the order p, g, s, c (Paul, 2026-12-28). Use the same conversions for loot, prices, rewards, sale proceeds and the character sheet. Verify carry, spending and reload.

## Local implementation status

The planning checkpoint was pushed as 1e334b7. The implementation below is in the local worktree at C:\Projects\GodotQuest. This documentation push deliberately excludes game code. A fresh remote checkout will need the worktree changes, including untracked partial classes, before these features can run. Do not reset the worktree.

### Death

- GameplaySession subscribes to Content.NpcKilled. CombatEngine no longer directly credits kill currency. Keep the existing immediate XP, kill credit and respawn handling.
- ContentWorldRenderer.BuildActor is shared by SpawnActor and ContentWorldRenderer.Corpses.cs. The latter builds an independent actor from the recorded model, name, height, position and yaw. It never joins the AI or target lists. Each native death player seeks to the clip end and pauses. Missing clips use a pivot fall. Early collection delays visual removal to let the animation finish. Loading recreates the final pose directly.
- There is no corpse expiry. Large numbers of unclaimed kills can accumulate render nodes. If optimizing, preserve records and recreate distant visuals lazily.

### Loot

- Scripts/Game/Items/Loot.cs contains LootLedger, Remains and LootRule. Each kill gets a GUID. CharacterSave.ZoneLoot indexes remaining items and copper by zone. LootRules follows the character. On travel Capture updates only the departing zone. Restore reads the destination. The world save separately tracks the live spawn slot and respawn time.
- Scripts/UI/LootWindow.cs uses FloatingPanel. The character sheet Loot button, /loot and a right-click on a corpse reopen it for the current zone. Click an item or coin amount, drag an item to a slot, or use Loot all. Full inventory leaves the remainder on the corpse. Closing the window changes nothing. A window opened by a kill closes itself once nothing is left. One the player opened stays.
- /lootrules or Item rules opens the searchable, paginated catalog. Assigned only filters to nonmanual rules. Auto-loot, auto-sell and auto-destroy apply at once to all of that item in the loot window, and to future drops. They never touch what the player carries. Each is a button on the item's row, and a click on the lit one turns it off. For 0.2 seconds after a click the others do nothing, because the next item moves under the mouse. What a raid leader still has to assign is left alone. Coins are credited at the kill, or shown as one row when they wait.
- The window has one row for each item with its number (`LootLedger.Piles`), however many corpses it lies on. A click takes it from all of them, Ctrl-click asks how many. A raid leader's kills are also listed one by one above the items, because whole corpses are assigned. When the raid bids for its loot, the items stand on top with a field for a bid, see [DKP](dkp.md).
- With the mouse on an item, a list beside the window names the corpses that have it, the nearest first (Scripts/UI/LootWindow.Sources.cs). A click on a name makes that corpse glow, also through walls, with a shaft of light above it (Scripts/World/CorpseBeacon.cs). It ends after a minute, when the corpse is gone, or with a second click. Only that player sees it.
- A right-click on a corpse is picked against its posed model, and whatever is closest to the camera wins, so merchants keep working. A right-drag still turns the camera. On the player's own corpse it takes everything back, as a left-click does.
- On a server, free corpses count too. Taking from one, or a rule that applies to it, first asks the server, and the first to ask gets the whole corpse. Another player's kill that is not free yet shows only its body.
- `CAMP_CHECK_FEEL_ONLY=loot` checks all this, `CAMP_CHECK_ONLINE_ONLY=loot` on a server with a second player.
- Coin and items come from each creature's own table. See [loot tables](loot-tables.md). Saved rolls from before are kept, so old Field Pouches and materials stay.

### Inventory and wallet

- Scripts/Game/Items/Inventory.cs stores twelve base slots with recursively contained items. ItemDefs.cs sets StackLimit and BagSlots. Materials stack to 20. Equipment and bags occupy one slot each. Move guards against cycles and limits storage to ten item levels including the root slots to stay within JSON depth limits.
- Scripts/UI/LootWindow.cs only builds the rows in view and keeps those that have not changed, since every kill refreshes it and hundreds of items can wait. Whatever a row shows has to be part of its key. `CAMP_CHECK_FEEL_ONLY=kill` times kills and scrolls through a long list.
- Scripts/UI/Sheet/CharacterBag.cs draws the twelve base slots. Items move by clicking or dragging (Scripts/UI/ItemDrag.cs), between slots, bags and worn equipment. Drops in the loot window can be dragged out, and a click there collects them. A click puts an item on the cursor and the next click drops it. The item stays in its slot, dimmed, until then, so nothing is lost on a save, and Escape puts it back. Dropping on another item swaps the two, except that stacks of the same item merge. Dropping on a container puts it inside: onto stacks of the same item first, then into free places, and what does not fit stays where it was. It swaps with the container only when nothing can go in, because it is full or too small. This also goes for containers in the bank, worn gear and loot (`CharacterSheetUI.PutInside`). Alt-click writes a link to the item in chat. Shift-click unequips worn gear into an empty slot, or equips inventory gear when its slot is empty. Ctrl-click on a stack asks how many to take (Scripts/UI/AmountPrompt.cs). Shift and the mouse wheel over a stack count: down takes one more on the pointer, also from another stack of the same, and up puts one back or into an empty slot, in the inventory, bags and bank. What the wheel took lies in `Inventory.Hand`, as things [from the ground](ground-items.md#picking-up) do, and Escape returns it to its stack. Holding Shift while dropping a drag splits off one. A dragged item dropped on another window stays where it was, and one dropped on the world goes to the [ground](ground-items.md). Items are sold at [merchants](merchants.md), not from the inventory.
- Right-click an item for [a window of its own](tooltips.md#item-windows), with a button to use it. A number such as "2 left" shows its charges. See [item effects](item-effects.md).
- B opens every bag of the inventory, or closes them when all are open (`CharacterSheetUI.ToggleAllBags`). A bag that opens for the first time takes a free place beside the others, from the lower right corner on.
- Right-click a bag to open or close its own window (Scripts/UI/BagWindow.cs). It uses the hotbar gestures: drag the title or an empty slot to move, drag an edge to rewrap the slots, right-click a slot or the frame for position lock and icon size. InventoryItem.Window keeps the layout with the bag in the character save. Bags stay open when the character sheet closes, and Escape closes the top one.
- CharacterSave.Pack and ClassLoadout.Pack store the tree. Bag is a flattened migration field. Old saves with only Bag are packed on load. Guaranteed rewards or old items beyond capacity wait in Overflow and recover when space opens. Debug class changes retain separate loadouts.
- Currency.Format displays c, s, g, p in ascending order. Wallet shows all four. Other prices omit zero units. Conversions use the existing copper balance, including the vendor and journal.

### Coins

- Every amount of money on the screen has a small coin in the color of its metal before it, also in chat, on buttons and in quest texts. `Scripts/UI/Coins.cs` puts it there: `Coins.Of(copper)` for an amount, `Coins.In(text)` for a text that may hold some. Chat and descriptions beside the pointer already go through `Coins.In`.
- The coins are four characters of a small colored font, `Textures/coins.ttf`, drawn by `python3 tools/build-coins.py`. Every font of the game falls back to it, so a new font has to go through `Coins.Teach`.
- Amounts always go platinum, gold, silver, copper. Only the ids of saved quest notes keep the old order (`QuestRecord.IdOf`).
- The pointer over the money in the character window, or over "With you" in the bank, tells what those coins weigh (`Coins.Weights`), by the same rule as the [load](survival.md#weight).
- A click on that money, or on either amount in the bank, asks how much to take (`CoinPrompt`), and the coins hang on the pointer. A click puts them on the ground, into a trade, to a creature or into the bank, and on the inventory or with Escape they go back.
- Coins on the pointer are only an amount (`Scripts/UI/Sheet/CarriedCoins.cs`). The purse or the bank has them until they are put somewhere, so nothing can lose or double them when a connection breaks. Coins from the bank go only to the purse or back.
- Windows in which players type an amount use `CoinFields`.
- Saves, messages to the server and log files keep the plain text of `Currency.Format`. Put coins in only where a text goes on the screen, and take them out of input fields with `Coins.Without`.
- `Coins.In` also finds what players and creatures write, such as "75pp" or "20 gold pieces". A lone "5s" counts as silver unless it follows "in", "every", "after" or "lasts".
- `CAMP_CHECK_INVENTORY_ONLY=coins` with `--self-test` checks this, and `=carry` the coins on the pointer. With a display both save pictures. `CAMP_CHECK_ONLINE_ONLY=trades`, `=drops` and `=dupes` cover coins between players.

### Gear slots

There are 21 slots. Shoulders, Back, OffHand, Range and Ammo came last, and saves store slots by name.

- ItemDef.Slot is the usual slot of an item and OtherSlots the rest. ItemDef.Fits answers for one slot. Ears, wrists and fingers always come in pairs. DroppedItems reads the slots from the EverQuest slot bits in Loot.items.json. A container cannot be worn, because worn gear cannot hold items.
- CharacterState.CannotEquip holds the rules and the reason shown to the player. A two-handed weapon and an off-hand item exclude each other. A weapon in the off hand needs the Dual Wield skill: monks from level 1, warriors and rogues from 13, rangers and bards from 17. These levels are from memory of the classic class tables, so check them.
- The number on a stack is Scripts/UI/StackBadge.cs in every window. Create it on the slot or picture and call Count; one alone shows nothing.
- Bows and throwing weapons go in Range and arrows in Ammo. Only Ammo and throwing weapons stack while worn. CharacterSave.GearCounts keeps the number. How they are fired: [melee](melee.md#bows-and-throwing).
- An off-hand weapon swings on its own delay. Each time, (Dual Wield skill + level) / 400 decides whether it strikes. It gets no level damage bonus. See [combat research](../research/combat-and-leveling.md). A monk's empty off hand does not strike.
- An instrument strengthens songs from either hand or the range slot.
- Of worn haste items only the strongest counts. Before these slots, worn haste was shown but had no effect.
- In older saves, bows and off-hand instruments sit in the main hand. RestoreSave moves them to their own slot, or to the inventory when that is taken.

### Verification

Build passed with zero errors and warnings. CAMP_CHECK_CHAT_ONLY runs Scripts/Diagnostics/LootChecks.cs through ChatChecks using a temporary save. The headless check observed two native death clips held at the end, combined kills, reopened rules, coin credit once, all three automatic actions, inventory capacity, nested bag movement, cycle prevention, saved contents and restored pending records. No screenshots or manual UI tests. The synthetic fall, visual placement on slopes, large corpse counts, manual sale confirmation and travel between actual zones still need playtesting.

CAMP_CHECK_INVENTORY_ONLY=1 with --self-test runs Scripts/Diagnostics/InventoryChecks.cs, which drives bag windows and every kind of drag with pointer events. It first runs Scripts/Diagnostics/GearSlotChecks.cs, which checks the gear slots, their stats and old saves. With a display it also saves pictures.
