# Bestiary

The window (**Y**, `/bestiary`) is a book of all creatures of all zones. Paul's wish of 2026-12-28: every last thing the game knows about a creature. All of it is open from the start.

It never shows where a creature is at the moment. That stays with those who track ([tracking](tracking.md)).

## Where the facts come from

`Bestiary.cs` gathers them from the same data that the zones are made of, so the book follows every change of that data by itself. Nothing is written down twice.

| Fact | Source |
| --- | --- |
| Creatures, levels | `MobCatalog`, as for `/summonmob` |
| Places, placeholders, times, limits, hours, events | `ZonePopulation`, and the zone's own records in Greater Faydark ([zone populations](zone-populations.md)) |
| Loot | `LootTables.Odds`, the rules of `LootTables.Roll` worked out instead of rolled ([loot tables](loot-tables.md)) |
| Class, spells, abilities, resistances | `MobClassDatabase`, `RaidMobs`, `GuardBook` |
| Faction, quests, goods | `FactionTable`, the quest scripts tried out as when somebody talks to the creature, `MerchantStock` |

Most respawn times and drop chances come from later databases, not from 1999. The pages of each source say how sure they are. The book shows what this game does.

**Placeholder** chances count per roll of the place. Where a creature comes only at some hours, the page gives the lowest and the highest chance. A closed expansion takes its creatures out of the roll, and the row says which one it waits for.

**Rare** is a creature that is up less than half of the time anywhere in its zone: its places times their chances add up to less than 0.5. **Named** goes by the capital letter of the name, as in EverQuest.

About 1,600 creatures have no known place. Only a quest or an event brings them, if anything does, and the page says so.

## The map

A zone that this computer has converted shows its terrain. That happens on the first visit. Any other zone shows a plain sheet with all its spawn places as faint dots, to scale. The three last maps stay in memory.

A chosen place shows only its own route. The waypoint works only in the zone where the player is.

## Online

The book is the same on a server and in a private world. It asks the server for nothing. Only the open expansions come from there, and an open window follows them. Trades depend on what the own character has done so far.

## Code

- `Scripts/Game/Content/Bestiary.cs`: the facts. `Bestiary.Read` takes a few seconds and runs on another thread when the window first opens.
- `Scripts/UI/Bestiary/`: the window, its pages, the model, the map and the drawn lists.
- `Scripts/Game/GameplaySession.Bestiary.cs`: key, command, trades, waypoint.
- A control that is drawn by hand and wants clicks has to be named in `WindowGesture._Input`. Otherwise a click on it moves the window.

## Checks

`CAMP_CHECK_BESTIARY_ONLY=1` opens every creature, compares the drop chances of 60 of them with 20,000 kills each, and then uses the window. `CAMP_CHECK_BESTIARY_PART=data` or `window` runs one half, and `models` takes pictures of an orc and a dragon where the real models are there. `CAMP_CHECK_ONLINE_ONLY=bestiary` uses the window on a server.
