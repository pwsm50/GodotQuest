# To-do list

Known gaps to tackle later, for Paul, ChatGPT, Claude or anyone else picking up work. Written 2026-12-27; nothing here has been started. When an item is finished, remove it here and note it in [CHANGELOG.md](CHANGELOG.md).

## Rules for any LLM working here

- Work directly on `main` until v1 is released. No branches or pull requests.
- Commit and push when finished. Paul starts the game with `play.cmd`, which pulls `main` from GitHub first.
- Several assistants may share the same local folder. Commit only your own files and leave other uncommitted work alone.
- Match EverQuest as of March 2000, just before Kunark. Exception: classic items that had been removed by then (Manastone, Guise of the Deceiver, Rubicite and the like) keep dropping.
- Prefer sources from the period. Where only a later source exists, use it and mark the value as coming from a later source.
- Some data files are generated. Change the generator, not its output. The reference docs below say which.

## Priorities, in this order

### 1. Missing gear slots

- **Now:** shoulder, back, off-hand (including shields), range and ammo items drop and can be sold, but cannot be worn. The game has no such slots.
- **Done when:** those items can be equipped and unequipped, their stats count, they appear on the character sheet, and existing saves still load.
- **Start at:** `EquipSlot` in `Scripts/Game/Items/ItemDefs.cs` and the loot importer `tools/import-loot.cjs`. See [loot tables](docs/reference/loot-tables.md#known-gaps) and [loot and inventory](docs/reference/loot-and-inventory.md).

### 2. Item effects

- **Now:** click effects, procs and worn effects are only text in the item description. The Manastone gives no mana and the Guise of the Deceiver does not change the player's race.
- **Done when:** clicking an item casts its effect, weapon procs fire in combat, and worn effects apply while the item is on.
- **Start at:** [loot tables](docs/reference/loot-tables.md#known-gaps) for the item data and [mob classes](docs/reference/mob-classes.md) for the spell system. The Guise also needs working illusions (see below).

### 3. Merchant stock

- **Now:** most of the merchants added with the zone populations stand in place but have nothing to sell.
- **Done when:** they sell what their EverQuest counterparts sold, and buying works.
- **Start at:** [zone populations](docs/reference/zone-populations.md) and `tools/build-populations.cjs`.

### 4. Plane of Sky travel

- **Now:** Sirran the Lunatic does not trade trinkets for island keys, and the runed platforms that teleport between islands do not exist.
- **Done when:** the player can trade for each key and use it to reach the next island.
- **Start at:** [raid bosses](docs/reference/raid-bosses.md#not-in-the-game-yet), [Plane of Sky research](docs/research/raid-mobs/sky.md) and `Scripts/Game/Content/CreatureTalk.cs`, which holds Sirran's existing lines.

### 5. Equipment models and textures

- **Now:** it has not been checked that each item looks as it should when worn or held. Jewelry and helmets have no worn surface, cloth shares the light armor texture, and an item without a model uses a stand-in.
- **Done when:** every weapon, shield and piece of armor shows the model, texture and color it has in EverQuest, on every playable race and both genders. Items that cannot be matched are listed.
- **Start at:** [the texture guide](TEXTURES.md). The models and textures are only on Paul's computer, in `%APPDATA%\CampCheck\eq-assets`. Shields need the off-hand slot from item 1.

### 6. Correct size for all models, especially dragons

- **Now:** some models are the wrong size. Dragons matter most to Paul.
- **Done when:** every creature and playable race has its EverQuest size compared with the player and the zone, with dragons checked first (Lord Nagafen and Lady Vox), and Paul has seen them in the game.
- **Start at:** `Scripts/World/Animations/EqRaceHeights.cs`. The rule is 1 EverQuest foot = 0.36 m. See [race heights](docs/reference/race-heights.md), written for the earlier Minecraft version, and [world scale](docs/research/world-scale-items.md).

## Smaller gaps, not yet prioritized

Reported by earlier work. Paul has not ranked these.

- **Two creatures never appear.** Gkzzallk (Plane of Sky) needs a payment of gold that is not written. Hollish Tnoops waits for the death of Shintl Lowbrew, who cannot be attacked. See [zone populations](docs/reference/zone-populations.md#not-in-the-game).
- **Journeyman's Boots quest.** The quest is not in the game, although its pieces drop.
- **Bard mobs have no songs.** The source data gives them none, so a list has to be found or chosen. See [mob classes](docs/reference/mob-classes.md#where-the-game-differs).
- **Illusion, levitation and invisibility spells do nothing.** See [mob classes](docs/reference/mob-classes.md#where-the-game-differs).
- **Falling does no damage.** This also makes the Plane of Sky's Gravity Flux, which throws the player upward, weaker than it should be. See [raid bosses](docs/reference/raid-bosses.md#not-in-the-game-yet).
- **18 skills have no real icon.** Paul can choose them in the game: debug mode, then F8, then Pick icons. Picks are saved in `%APPDATA%\CampCheck\icon-choices.json` on Paul's computer. Someone then has to copy them into `Scripts/Game/Content/Icons.json`. See [icons](docs/reference/icons.md#picking-icons-by-hand) for the steps and a format limit.
- **Fires do not light their surroundings.** Ask Paul first; Paul has not said whether they want this. See [fire](docs/reference/fire.md).
- **Five checks fail:** three for terrain detail, one for icons and one for a swimming sound. Run `.\run.cmd selftest` to see the current failures. Fix the cause and do not remove the checks.
- **Not yet looked at on screen:** the new zone populations, the raid fights and the mob abilities. They were only checked without a display, so play them and fix what looks wrong.

## Where to read more

- [Loot tables](docs/reference/loot-tables.md)
- [Mob classes and abilities](docs/reference/mob-classes.md)
- [Raid bosses](docs/reference/raid-bosses.md)
- [Zone populations](docs/reference/zone-populations.md)
- [Icons](docs/reference/icons.md)
- [Research and sources](docs/research/)
