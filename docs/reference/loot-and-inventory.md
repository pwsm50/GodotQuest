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

## Completion

Record actual entry points, commands, save schema, checks and remaining limitations here. Do not mark a planned feature complete based on this file alone.
