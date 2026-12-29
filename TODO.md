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

- About 4,000 trees in the Swamp of No Hope begin above the ground, so one can walk under them. Perhaps the extractor loses the offset of their bone; this needs a look into the zone's archive. See [solid trees](docs/reference/solid-trees.md#known-gap).
- Everfrost: flickering lines where two ice surfaces overlap. The place is in docs/reference/graphics.md.
- **Quest leftovers.** 12 trades want something that EverQuest's data gives no source for. See [quests](docs/reference/quests.md#what-quests-need).
- **Later zone leftovers.** A few creatures have no body or place. See [later zones](docs/reference/later-zones.md#known-gaps).
- **An evil eye has no body.** One of the kinds in the Gorge of King Xorbb (type 16000) is drawn with the invisible man, so only its name shows. See [shadowmen](docs/reference/shadowmen.md#creatures-without-a-body).
- **A few gear looks are missing.** 14 hand-written items have no match in EverQuest. See [equipment looks](docs/reference/equipment-looks.md#not-matched).
- **Item catalog leftovers.** See [item catalog](docs/reference/item-catalog.md#known-gaps).
- **Door leftovers.** Creatures ride the lifts of Kelethin and Mistmoore, but not yet those of Paineel, the Acrylia Caverns, Echo Caverns and the Plane of Knowledge, which have to be measured. The speed of doors and lifts is an estimate. See [doors](docs/reference/doors.md#where-the-game-differs-or-guesses).
- **One raid debuff does nothing.** Balance of Zebuxoruk should change how much healing its target receives (effect 120), which the game does not know yet. So it does not appear among the debuffs either.
- **Eleven zone line volumes lead nowhere.** No source names their destination. See [the research](docs/research/zone-lines/README.md#volumes-without-a-known-destination).
- **Group travel spells take no test players.** Real players in the group come along. See [zone lines](docs/reference/zone-lines.md#travel-spells).
- **Failing checks.** Run `.\run.cmd selftest` to see the current ones. The terrain check was replaced on 2026-12-27; whether the icon and swimming sound checks still fail was not looked at. Fix the cause and do not remove the checks.
- **Not yet looked at on screen:** the zone populations, the raid fights, the mob abilities, the quests, crafting, and most of the later expansions. They were only checked without a display, so play them and fix what looks wrong.

## Where to read more

- [Quests](docs/reference/quests.md)
- [Loot tables](docs/reference/loot-tables.md)
- [Item effects](docs/reference/item-effects.md)
- [Item catalog](docs/reference/item-catalog.md)
- [Merchants](docs/reference/merchants.md)
- [Class spells](docs/reference/class-spells.md), [class skills](docs/reference/class-skills.md) and [melee](docs/reference/melee.md)
- [Mob classes and abilities](docs/reference/mob-classes.md)
- [Raid bosses](docs/reference/raid-bosses.md)
- [Equipment looks](docs/reference/equipment-looks.md)
- [Character select](docs/reference/character-select.md)
- [Doors, levers and lifts](docs/reference/doors.md)
- [Plane of Sky travel](docs/reference/plane-of-sky.md)
- [Zone lines and travel spells](docs/reference/zone-lines.md)
- [Ships and ferries](docs/reference/boats.md)
- [Model sizes](docs/reference/model-sizes.md)
- [Zone populations](docs/reference/zone-populations.md) and [later zones](docs/reference/later-zones.md)
- [Expansions](docs/reference/expansions.md)
- [Tradeskills](docs/reference/tradeskills.md), [foraging and fishing](docs/reference/gathering.md)
- [Host a server](docs/hosting.md) and [online play](docs/reference/online.md)
- [Icons](docs/reference/icons.md)
- [Research and sources](docs/research/)
