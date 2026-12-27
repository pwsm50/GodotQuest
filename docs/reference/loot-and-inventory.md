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
- Scripts/UI/LootWindow.cs uses FloatingPanel. The character sheet Loot button and /loot reopen the current zone. Click an item or coin amount, or use Loot all. Full inventory leaves the remainder on the corpse. Closing the window changes nothing.
- /lootrules or Item rules opens the searchable, paginated catalog. Assigned only filters to nonmanual rules. Auto-loot, auto-sell and auto-destroy apply to future drops. Changing a rule never removes something already pending. Coins are manual or part of Loot all.
- **Provisional economy.** Kill coin amounts still use the NPC definition. Each mob supplies one material by name heuristic (Bone Chip, Silk Thread, Hide Scrap or Worn Token) plus a 10% chance for a six-slot Field Pouch. These are gameplay defaults, not researched drops. Replace the generator in LootLedger.Kill with authored tables later. Preserve saved rolls.

### Inventory and wallet

- Scripts/Game/Items/Inventory.cs stores twelve base slots with recursively contained items. ItemDefs.cs sets StackLimit and BagSlots. Materials stack to 20. Equipment and bags occupy one slot each. Move guards against cycles and limits storage to ten item levels including the root slots to stay within JSON depth limits.
- Scripts/UI/Sheet/CharacterBag.cs replaces the old bag and sheet effects area. Left-click source then destination to swap or merge. Shift-click an empty destination to split off one. Right-click to open a pouch or equip gear. Use Back while carrying a selection to move outward. Right-click equipped gear to return it to inventory. Select a stack and click Sell then Confirm to sell it. Nonempty bags cannot be sold. Full packs block unequipping.
- CharacterSave.Pack and ClassLoadout.Pack store the tree. Bag is a flattened migration field. Old saves with only Bag are packed on load. Guaranteed rewards or old items beyond capacity wait in Overflow and recover when space opens. Debug class changes retain separate loadouts.
- Currency.Format displays c, s, g, p in ascending order. Wallet shows all four. Other prices omit zero units. Conversions use the existing copper balance, including the vendor and journal.

### Verification

Build passed with zero errors and warnings. CAMP_CHECK_CHAT_ONLY runs Scripts/Diagnostics/LootChecks.cs through ChatChecks using a temporary save. The headless check observed two native death clips held at the end, combined kills, reopened rules, coin credit once, all three automatic actions, inventory capacity, nested bag movement, cycle prevention, saved contents and restored pending records. No screenshots or manual UI tests. The synthetic fall, visual placement on slopes, large corpse counts, manual sale confirmation and travel between actual zones still need playtesting.
