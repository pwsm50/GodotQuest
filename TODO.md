# To-do list

Known gaps to tackle later, for Paul, ChatGPT, Claude or anyone else picking up work. Written and last checked 2026-12-27. When an item is finished, remove it here and note it in [CHANGELOG.md](CHANGELOG.md).

For the wide view of everything EverQuest had that this game does not, see the [roadmap](docs/roadmap.md).

## Rules for any LLM working here

- Work directly on `main` until v1 is released. No branches or pull requests.
- Commit and push when finished. Paul starts the game with `play.cmd`, which pulls `main` from GitHub first.
- Several assistants may share the same local folder. Commit only your own files and leave other uncommitted work alone.
- Everything up to and including Planes of Power is in scope. The host opens each [expansion](docs/reference/expansions.md), and new content asks `Expansions` whether it is open. Classic zones keep their creatures of March 2000, and removed classic items (Manastone, Guise of the Deceiver, Rubicite and the like) keep dropping.
- Prefer sources from the period. Where only a later source exists, use it and mark the value as coming from a later source.
- Some data files are generated. Change the generator, not its output. The reference docs below say which.

## Priorities, in this order


### 6. Correct size for all models, especially dragons

- **Now:** every creature and race has its EverQuest size, and Lord Nagafen and Lady Vox are 9.7 m tall. Paul has not seen them in the game yet.
- **Done when:** Paul has seen them in the game.
- **Start at:** [model sizes](docs/reference/model-sizes.md).

## Smaller gaps, not yet prioritized

Reported by earlier work. Paul has not ranked these.

- **Quest leftovers.** Nobody joins a scripted duel, so larger battles may not play out in full. Crafting, foraging and fishing work now, so the list of blocked turn-ins needs a new count. See [quests](docs/reference/quests.md#known-gaps).
- **Later zone leftovers.** About 95 raid bosses fight without their special parts, 15 boats are left out, and a few creatures have no body or place. See [later zones](docs/reference/later-zones.md#known-gaps).
- **Class spell leftovers.** 16 early spells such as Bind Sight, Summon Corpse and Shrink and a number of later ones such as Call of the Hero are left out, and the hand-written spells up to level 20 do not have EverQuest's numbers yet. See [class spells](docs/reference/class-spells.md).
- **An evil eye has no body.** One of the kinds in the Gorge of King Xorbb (type 16000) is drawn with the invisible man, so only its name shows. See [shadowmen](docs/reference/shadowmen.md#creatures-without-a-body).
- **A few gear looks are missing.** 14 hand-written items have no match in EverQuest, and townspeople do not wear robes or hold weapons from the item data. See [equipment looks](docs/reference/equipment-looks.md#not-matched).
- **Bows, throwing weapons and arrows cannot be fired.** They can be worn and their stats count, but the game has no ranged attack. Arrow damage is not in `Loot.items.json`, because the importer only keeps damage that comes with a delay. See [gear slots](docs/reference/loot-and-inventory.md#gear-slots).
- **Bard mobs have no songs.** The source data gives them none, so a list has to be found or chosen. See [mob classes](docs/reference/mob-classes.md#where-the-game-differs).
- **Item catalog leftovers.** 128 items cast something the game does not have, such as horses, resurrection or size changes, and spell scrolls are not used to learn spells. See [item catalog](docs/reference/item-catalog.md#known-gaps).
- **Item effect leftovers.** The Eye of Zomm does nothing. Items cannot go on the hotbar. See [item effects](docs/reference/item-effects.md#known-gaps).
- **Door leftovers.** Traps such as spears and falling blocks do no harm, creatures do not ride lifts, and the speed of doors and lifts is an estimate. See [doors](docs/reference/doors.md#where-the-game-differs-or-guesses).
- **Boats do not sail.** They lie at their piers and a click takes you to the next one. Real moving boats need passengers to stand on them and cross zones together. See [zone lines](docs/reference/zone-lines.md#where-the-game-differs).
- **Eleven zone line volumes lead nowhere.** No source names their destination. See [the research](docs/research/zone-lines/README.md#volumes-without-a-known-destination).
- **Group travel spells take no test players.** Real players in the group come along. See [zone lines](docs/reference/zone-lines.md#travel-spells).
- **Falling does no damage.** This also makes the Plane of Sky's Gravity Flux, which throws the player upward, weaker than it should be. See [raid bosses](docs/reference/raid-bosses.md#not-in-the-game-yet).
- **18 skills have no real icon.** Paul can choose them in the game: debug mode, then F8, then Pick icons. Picks are saved in `%APPDATA%\CampCheck\icon-choices.json` on Paul's computer. Someone then has to copy them into `Scripts/Game/Content/Icons.json`. See [icons](docs/reference/icons.md#picking-icons-by-hand) for the steps and a format limit.
- **Fires do not light their surroundings.** Ask Paul first; Paul has not said whether they want this. See [fire](docs/reference/fire.md).
- **Failing checks.** Run `.\run.cmd selftest` to see the current ones. The terrain check was replaced on 2026-12-27; whether the icon and swimming sound checks still fail was not looked at. Fix the cause and do not remove the checks.
- **Not yet looked at on screen:** the zone populations, the raid fights, the mob abilities, the quests, crafting, and most of the later expansions. They were only checked without a display, so play them and fix what looks wrong.

## Where to read more

- [Quests](docs/reference/quests.md)
- [Loot tables](docs/reference/loot-tables.md)
- [Item effects](docs/reference/item-effects.md)
- [Item catalog](docs/reference/item-catalog.md)
- [Merchants](docs/reference/merchants.md)
- [Class spells](docs/reference/class-spells.md)
- [Mob classes and abilities](docs/reference/mob-classes.md)
- [Raid bosses](docs/reference/raid-bosses.md)
- [Equipment looks](docs/reference/equipment-looks.md)
- [Character select](docs/reference/character-select.md)
- [Doors, levers and lifts](docs/reference/doors.md)
- [Plane of Sky travel](docs/reference/plane-of-sky.md)
- [Zone lines, boats and travel spells](docs/reference/zone-lines.md)
- [Model sizes](docs/reference/model-sizes.md)
- [Zone populations](docs/reference/zone-populations.md) and [later zones](docs/reference/later-zones.md)
- [Expansions](docs/reference/expansions.md)
- [Tradeskills](docs/reference/tradeskills.md), [foraging and fishing](docs/reference/gathering.md)
- [Host a server](docs/hosting.md) and [online play](docs/reference/online.md)
- [Icons](docs/reference/icons.md)
- [Research and sources](docs/research/)
