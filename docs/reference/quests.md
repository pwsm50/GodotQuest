# Quests

EverQuest's quests through Planes of Power run from their original server scripts. A creature says, takes and gives what its script says. Quests in zones that cannot be entered yet are included and start working when the zone opens. Where a script asks which expansion is open, it gets [the host's choice](expansions.md).

| | |
| --- | --- |
| Scripts | 5,548 in `Quests/`, unchanged, from [EQMacEmu/quests](https://github.com/EQMacEmu/quests) (commit 32a97f18) |
| Creatures with a script | 6,729 in 173 zones |
| Trades that give something | 1,777 |
| Items on the ground | 453 spawn places |

**Source.** This is the script collection of The Al`Kabor Project, an emulator of the Planes of Power era. It is a later reconstruction, not Verant's own code, and it may differ from March 2000. No complete period source was found. [The quest research](../research/quests/README.md) indexes the same 5,548 scripts by zone, person and item, and compares them with two other servers.

**Licence.** The scripts are under the GPLv3 (`Quests/LICENSE`). That matters if the game is ever published.

## In the game

- **Talk** with H or a click. The dialog window shows what the creature said, with the responses below, and is as tall as they need. Text that does not fit on the screen scrolls. Words in `[brackets]` that lead to an answer appear as responses, up to six. You can also type them in `/say`.
- **Hand over.** When you carry what a creature wants, a "Give" response appears. For anything else there is the [window for giving](#giving-and-multiquesting).
- **Journal** (J). A trade is noted when its creature talks to you or when someone gives you an item for someone else.
- **Tracker.** "Track quest" in the journal puts a quest in the list below the minimap, as many as you like. Each shows its name and what is still missing, or who it is ready for. Click one to read it in the journal, drag the list to move it. It is saved with the character, and finished quests leave it.
- **Items on the ground** show their [own model](equipment-looks.md#on-the-ground) and a name. Click one within 6 m.
- **New characters** carry their guild note. The journal and the tracker name the guild master who takes it and the zone, because a city can have several of one class: in North Freeport, Valeron Dushire takes the paladin note of Mithaniel Marr and Gygus Remnara the one of Erollisi Marr. Another guild master gives it back and the game says whose it is. Characters made before this existed do not get a note, and one whose note was for another city's guild gets the right one when the game loads.
- **Creatures that say nothing** when greeted still offer "Give" when you carry what they want. Trades that earn only words, faction or a spell are offered and completed like the others.
- **Rewards** give items, money, experience and faction. One reward gives at most a quarter of a level, as in EverQuest, unless the script gives a percentage.
- **Binding** through a script changes where Gate and death lead. It is saved.
- The hand-written dialog of a creature gives way to its script. The hand-written kill quests stay as extra responses. They are not from EverQuest.
- The keys and platforms of the [Plane of Sky](plane-of-sky.md) and the [raid conversations](raid-bosses.md#conversations) keep their own code.
- 287 quest givers and 183 things on the ground came to older zones with a later expansion. They appear within seconds when the host opens that expansion, and go when it is closed. Until 2026-12-28 they were there from the start.
- A trade that a script takes and then does nothing about, such as two equal scrolls where it wants two different ones, gives everything back.

## Giving and multiquesting

Pick up an item and click any creature with it. A window opens with four places, coins, Give and Cancel. "I have something for you." in a talk, "Give items" in the menu of the target frame and `/trade` open it too.

- Every item can be tried, also No Drop ones. A place takes one piece of a stack. Count several pieces out first, with Ctrl-click or Shift and the wheel, to put them in at once.
- What the creature has no use for goes straight back into the inventory. If that is full, it waits there for a free place. A bag with something in it comes back unopened.
- The window closes, with everything back in the bags, on Cancel or Escape, at 15 m, when the creature starts to fight or dies, and when the player dies.
- **Multiquesting.** A creature keeps what one of its quests still needs. Anybody can bring the rest, and whoever completes the set gets the whole reward, with their own faction and level deciding whether the creature deals with them.
- What it holds is shown as small pictures under its name, for everyone near, and with names in the window.
- Whoever hands over a whole set at once uses up only their own items. The "Give" response in a talk asks only for what is missing.
- It never holds coins, and no more pieces than a quest needs. A second one of the same comes back.
- It holds them through zone changes, a game that ends and a server that restarts. They are gone when it dies or leaves. Creatures that a script calls for a while are not saved.
- Some scripts take a set from one hand only, and then an incomplete one comes back.

**Sources.** Players in 2002: ["He turns his in first, you turn yours in second, completing the quest and you get the item"](https://groups.google.com/g/alt.games.everquest/c/wcrvKAz1hGM). The last one gets the reward, there can be more than two, and faction counts for each ([Allakhazam](https://everquest.allakhazam.com/forums/post/106796490019347)). In EverQuest a reset of the zone cleared what a creature held ([EQEmu forum](https://www.eqemulator.org/forums/showthread.php?p=198760)), and nobody could see it. Keeping it over a restart and showing it are choices for this game. What became of it when the creature died was not found, so that rule is a guess.

**In the code.** The scripts call `check_turn_in` and `count_handed_item` from the emulator's `items.lua`. `QuestEngine.Lua.cs` answers both itself, because the originals lose pieces. The items are in `SpawnedNpc.Holding`. The window is `GiveWindow`, its rules are in `GameplaySession.Giving.cs`, and what lies in it is in `Inventory.Handing`, which a save keeps and loading gives back. The server owns what a creature holds and tells everyone with `Msg.Holding`.

## How it works

`QuestEngine` runs the Lua with MoonSharp and offers the emulator's interface: `eq.*` in `QuestEngine.Eq.cs`, creatures and players in `QuestThings.cs`. `QuestWorld` is what a script can see and change. `GameplaySession.Quests.cs` connects it to the running game.

A second engine rehearses. It runs a creature's script against a pretend world to learn which words it answers and what it takes from you now. Nothing changes in the real game.

- A creature whose name has a mark in the server's data, such as `#Guard_Sylus`, runs the script of that exact name, or none. `Data/_scripts.json` lists the 190 whose plain name would lead elsewhere.
- Scripts name creatures by TAKP number. Greater Faydark uses ProjectEQ's numbers, so its creatures are matched by name.
- Script positions are server coordinates. Script headings run to 256 and player headings to 512.
- A creature that a script removes for good comes back after an hour. This stands in for a server restart.
- `event_slay` runs when a creature kills a player.
- Creatures a script created are not saved. Marks, notes and the bind point are saved with the character.

## Rebuilding

```
node tools/import-quests.cjs <EQMacEmu quests folder> <TAKP database dump .sql>
```

With `-` for the folder, only the data is built again and the scripts stay.

`node tools/import-words.cjs <dump .sql>` rebuilds the [creatures' lines](mob-classes.md#how-they-fight).

It writes `Quests/` and `Scripts/Game/Quests/Data/` (creatures, routes, ground items, starting notes). Do not edit either by hand.

## Checking

`CAMP_CHECK_QUESTS_ONLY` with `--self-test`:

- `1` loads every script, talks to every creature, tries every trade and plays a few known quests.
- `give` plays the window and a set brought in two parts. `CAMP_CHECK_GIVE_PICTURES=<folder>` takes pictures of it on a display. With two players it is part of `CAMP_CHECK_ONLINE_ONLY=quests`, and with broken connections of `dupes`.
- A zone code talks to and trades with everyone in that zone in the running game, picks up an item, saves and lets two minutes pass.

Six zones passed on a made-up map: Greater Faydark, Rathe Mountains, West Freeport, North Qeynos, Neriak Third Gate and the Plane of Sky. Nobody has played the quests with the real zones yet.

## Scripted battles

Armies that a script brings walk, meet and fight until one side is gone, whether or not a player is near, alone and on a server. They move at EverQuest's own speed, because the scripts time their waves by it. Some battles are lost unless players help.

`CAMP_CHECK_BATTLES_ONLY=<zone>` with `--self-test` plays one from its first words to its end. `:help` behind the zone lets the players do their part, `:server` runs it on a server with two players in the zone, and both can be combined.

| Zone | Battle | Without help | With help |
| --- | --- | --- | --- |
| `greatdivide` | The tenth Coldain ring | The dwarves lose after about 7 minutes, and [Thurgadin falls](#events-that-reach-another-zone) | Narandi comes after an hour and a half, and the Seneschal has the reward |
| `eastwastes` | The eighth ring, against the Ry`Gorr | Garadain falls | The chief falls and Garadain lives |
| `wakening` | The squad that attacks the village | The defenders come and most of the squad falls | |
| `hollowshade` | The war for the moor | A lost attack leaves the map as it was | The side they help wins it all, and its leader comes |
| `grimling` | The march into Grimling Forest | The four leaders fall | They win |
| `jaggedpine` | The gnoll raid | The village falls | The sergeant wins after about two and a half hours |

These were played on made-up flat maps. Nobody has played them by hand in the real zones.

A script can also switch groups of a zone's creatures off and on, such as the usual inhabitants of the Great Divide during the ring war. That now lasts until the script changes it again or the zone starts over.

## Events that reach another zone

EverQuest's data sends no giants into Thurgadin when the last ring war is lost. Instead everybody in Thurgadin and Icewell Keep is dead: 268 people are gone and 101 bodies lie in the halls. After two hours both cities are back to normal.

- It works for a zone where players are and for one that sleeps. `ZoneOrders.cs` keeps what happened in `orders.json` beside the saved zones, and the zone catches up when somebody enters.
- In EverQuest an empty city shows nothing of the lost war. Here it does, because in a world of one's own nobody could be there to see it.
- The two hours are real time, also while the game is closed.
- On a server the server decides, and everybody sees the same.

The [awakening of the Sleeper](sleepers-tomb.md#the-awakening) reaches Skyshrine in the same way, once in a world.

## Creatures that change

- Scripts change a creature's race, gender, color, head and size. The islanders of the Plane of Sky come up in the right shape, Maareq the Prophet grows into a monster, the Triumvirates of Soil turn to dust, and Quarm loses his heads. It lasts until the creature comes up again.
- Scripts also let creatures sit, kneel and lie down. 982 places in 83 zones have somebody who sits, kneels or lies from the start. They get up to walk or fight.
- `CreatureLooks.json` holds the models of the races and those places. Do not edit it. Write it again with `node tools/build-creature-looks.cjs <TAKP database dump .sql>`.

`CAMP_CHECK_SHAPES_ONLY=<zone>` with `--self-test` checks both, alone and on a server: `airplane`, `potorment`, `poeartha` and `potimeb` for the changes, `thurgadina` and `thurgadinb` for the lost war. All six pass on made-up maps. How it looks with the real models has not been seen yet.

## What quests need

The [populations](zone-populations.md) and [loot tables](loot-tables.md) show each zone as of its own expansion, but many quests want a drop or a creature that a later expansion added. Those come when the host opens that expansion, and go again when it is closed. Only what a quest wants is added, or what goes into something a quest wants. The rest of a zone stays as it was.

- `Scripts/Game/Content/QuestSupply.json` holds them, with two sources that only Project Quarm's data has (rope from a haunted seachest in Cobalt Scar, planking on the ground in Iceclad): later drops of 2,197 creatures, and 151 kinds of creatures who come later to 56 zones. Do not edit it. Write it again after the loot, populations or scripts change:

```
node tools/build-quest-supply.cjs <TAKP database dump .sql>
```

- A newcomer takes turns with whoever stands at the same place already.
- The Sarnak couriers of the Lake of Ill Omen and the Storm Mistress of the Plane of Sky are switched off in the source. They are on here, because the first Shackle quests and an elemental sphere depend on them.
- The server decides who stands where. Both sides work out the loot from the same number, so every player sees the same.

`CAMP_CHECK_QUESTS_ONLY=supply` with `--self-test` lists every trade that wants something without a source: no drop, merchant, ground spawn, forage, recipe, spell or other quest gives it. `supply:0` counts for a world where only Classic is open. `later:<zone>` opens every expansion while a zone runs, alone and on a server, and looks at who comes and what they carry.

| Open | Trades | Blocked |
| --- | --- | --- |
| Everything | 3,274 | 12 (343 without these additions) |
| Only Classic | 1,303 | 180, because they want something from a later expansion |

Trades of quest givers whose expansion is closed are not counted.

## Copies and profit

`CAMP_CHECK_QUESTS_ONLY=trades` with `--self-test` makes every trade of every zone once and reports those that take something for nothing, fail or name an item that does not exist. `trades:0` does it with only Classic open. The last run made 3,605 trades and heard 939 gifts for mere words, without a problem beyond the few listed in `QuestTradeChecks.Harmless`.

`CAMP_CHECK_QUESTS_ONLY=loops` lists the quests and recipes that give more coins or experience than they cost, however often they are repeated. It fails when a recipe earns 20 platinum or more from bought goods; none does. These quests come from the original scripts and were left alone:

- Milea Clothspinner's letter run costs nothing and gives a coif worth 114 platinum in one of nine cases.
- Trep Thilcan pays 60 platinum for a crate of goods that costs 26.
- Mail runs pay 6 to 15 gold, and a few people give experience for words alone, up to 1,000 points.

## Known gaps

- Creatures that a script led along a route do not gate away from a battle, as EverQuest's casters may.
- With every expansion open, 12 of 3,274 trades still want something that EverQuest's data gives no source for, see [what quests need](#what-quests-need). Among them are the Essence Emerald (2 trades, and through them Cazic Thule's Satchel), and Vkjor's dragon claws. The Jack-O-Lantern belongs to Halloween.
- Ten scripts belong to creatures that the server data does not have, and five Greater Faydark quest givers (Aliafya Mistrunner, Josylyn Greenblade, Samatansyn Flamecaller, Sarialiyn Tranquilsong, Tilania Shadowwalker) are not placed there. Nobody can take their items.
