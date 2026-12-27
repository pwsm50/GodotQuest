# Corpse, loot and inventory handoff

Planning checkpoint before implementation. Start from main at e4ce23a plus the local worktree. The remote planning commit alone does not include the outstanding local chat, spawn, save and UI changes. Preserve those changes and the unrelated staged gitlink. Check git status and the files below before resuming. Build with dotnet build CampCheckGodot.csproj --no-restore. Play with .\run.cmd game. Prefer small headless checks with isolated saves.

## 1. Death and corpse lifecycle

Trace CombatEngine.HandleMobDeath through GameplaySession and ContentRuntime into ContentWorldRenderer. Currently dead holders are hidden immediately. Detach a distinct corpse per kill so a respawn or weighted replacement can coexist with pending loot. Play a non-looping death clip once and hold its final pose. Provide a fall animation for rigs without a usable clip. Keep corpses out of targeting and AI. Release visuals on collection or zone unload. Check rapid kills, respawns and restored corpses.

## 2. Zone loot and rules

Replace automatic kill coin credit with one pending record per kill, including a stable identity, source, position, coin and item quantities. Retain XP and quest credit on death. Open a single movable dark loot window automatically, append kills, allow individual and bulk collection anywhere in this zone and provide a reopen command. Never discard overflow. Save pending records per character and zone. Reopening or loading must not duplicate rewards.

Support manual, auto-loot, auto-sell at item value and auto-destroy by item key. Default to manual. Provide a rules button with a searchable catalog and editable selections. Apply rules to new drops only so reviewing rules cannot destroy old loot. No historical drop tables assumed. Document any provisional drops.

## 3. Inventory and bags

Inspect CharacterSheetUI, its Sheet/CharacterBag partial, equipment, vendors and CharacterSave. Replace Active Effects with twelve initially empty base slots. Model individual unstackables, quantity caps, splits across available slots and bags with their own contents. Allow bags inside bags without cycles. Preserve old saves, equipped items and bag contents. Check full inventory, nested containers, item transfer, equipment and save round trips.

## 4. Currency

Keep CombatEngine.CoinsCopper as the single wallet balance. Use ten copper per silver, ten silver per gold and ten gold per platinum. Display denominations in ascending order with c, s, g, p. Use the same conversions for loot, prices, rewards, sale proceeds and the character sheet. Verify carry, spending and reload.

## Local implementation status

The planning checkpoint was pushed as 1e334b7. The implementation below is in the local worktree at C:\Projects\GodotQuest. This documentation push deliberately excludes game code. A fresh remote checkout will need the worktree changes, including untracked partial classes, before these features can run. Do not reset the worktree.

### Death

- GameplaySession subscribes to Content.NpcKilled. CombatEngine no longer directly credits kill currency. Keep the existing immediate XP, kill credit and respawn handling.
- ContentWorldRenderer.BuildActor is shared by SpawnActor and ContentWorldRenderer.Corpses.cs. The latter builds an independent actor from the recorded model, name, height, position and yaw. It never joins the AI or target lists. Each native death player seeks to the clip end and pauses. Missing clips use a pivot fall. Early collection delays visual removal to let the animation finish. Loading recreates the final pose directly.
- There is no corpse expiry. Large numbers of unclaimed kills can accumulate render nodes. If optimizing, preserve records and recreate distant visuals lazily.

### Loot

- Scripts/Game/Items/Loot.cs contains LootLedger, Remains and LootRule. Each kill gets a GUID. CharacterSave.ZoneLoot indexes remaining items and copper by zone. LootRules follows the character. On travel Capture updates only the departing zone. Restore reads the destination. The world save separately tracks the live spawn slot and respawn time.
- Scripts/UI/LootWindow.cs uses FloatingPanel. The character sheet Loot button and /loot reopen the current zone. Click an item or coin amount, drag an item to a slot, or use Loot all. Full inventory leaves the remainder on the corpse. Closing the window changes nothing. A window opened by a kill closes itself once nothing is left. One the player opened stays.
- /lootrules or Item rules opens the searchable, paginated catalog. Assigned only filters to nonmanual rules. Auto-loot, auto-sell and auto-destroy apply to future drops. Changing a rule never removes something already pending. Coins are manual or part of Loot all.
- **Provisional economy.** Kill coin amounts still use the NPC definition. Each mob supplies one material by name heuristic (Bone Chip, Silk Thread, Hide Scrap or Worn Token) plus a 10% chance for a six-slot Field Pouch. These are gameplay defaults, not researched drops. Replace the generator in LootLedger.Kill with authored tables later. Preserve saved rolls.

### Inventory and wallet

- Scripts/Game/Items/Inventory.cs stores twelve base slots with recursively contained items. ItemDefs.cs sets StackLimit and BagSlots. Materials stack to 20. Equipment and bags occupy one slot each. Move guards against cycles and limits storage to ten item levels including the root slots to stay within JSON depth limits.
- Scripts/UI/Sheet/CharacterBag.cs draws the twelve base slots. Items move by clicking or dragging (Scripts/UI/ItemDrag.cs), between slots, bags and worn equipment. Drops in the loot window can be dragged out, and a click there collects them. A click puts an item on the cursor and the next click drops it. The item stays in its slot, dimmed, until then, so nothing is lost on a save, and Escape puts it back. Dropping on another item swaps the two, except that stacks of the same item merge. Shift-click unequips worn gear into an empty slot, or equips inventory gear when its slot is empty. Ctrl-click on a stack asks how many to take (Scripts/UI/AmountPrompt.cs). Holding Shift while dropping a drag splits off one. A dragged item dropped outside every slot stays where it was. While an inventory item is carried, Sell then Confirm sells it. Nonempty bags cannot be sold.
- Right-click a bag to open or close its own window (Scripts/UI/BagWindow.cs). It uses the hotbar gestures: drag the title or an empty slot to move, drag an edge to rewrap the slots, right-click a slot or the frame for position lock and icon size. InventoryItem.Window keeps the layout with the bag in the character save. Bags stay open when the character sheet closes, and Escape closes the top one.
- CharacterSave.Pack and ClassLoadout.Pack store the tree. Bag is a flattened migration field. Old saves with only Bag are packed on load. Guaranteed rewards or old items beyond capacity wait in Overflow and recover when space opens. Debug class changes retain separate loadouts.
- Currency.Format displays c, s, g, p in ascending order. Wallet shows all four. Other prices omit zero units. Conversions use the existing copper balance, including the vendor and journal.

### Verification

Build passed with zero errors and warnings. CAMP_CHECK_CHAT_ONLY runs Scripts/Diagnostics/LootChecks.cs through ChatChecks using a temporary save. The headless check observed two native death clips held at the end, combined kills, reopened rules, coin credit once, all three automatic actions, inventory capacity, nested bag movement, cycle prevention, saved contents and restored pending records. No screenshots or manual UI tests. The synthetic fall, visual placement on slopes, large corpse counts, manual sale confirmation and travel between actual zones still need playtesting.

CAMP_CHECK_INVENTORY_ONLY=1 with --self-test runs Scripts/Diagnostics/InventoryChecks.cs, which drives bag windows and every kind of drag with pointer events. With a display it also saves two pictures.
