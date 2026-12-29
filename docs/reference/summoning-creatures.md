# Summoning creatures by name

Debug mode can bring up any creature the game has data for, anywhere: everything in the classic zones, and the quest creatures of later zones up to the Planes of Power. Use **F8 → Creatures** or `/summonmob name [count]`, up to 20 at a time.

## What it is

A summoned creature is made from the same data as its own zone, not from a model with guessed numbers:

- level (rolled within its range), hit points, damage and attack speed
- class, spells, abilities and pets, and [raid rules](raid-bosses.md) for bosses
- [faction](factions.md): whether it attacks you on sight, who helps it, and what its death does to your standings
- [loot and coins](loot-tables.md), experience and quest credit
- a merchant's stock
- scripted follow-ups: Varsoon's death brings Varsoon the Undying, a diseased shark leaves three young ones

Names shared by several creatures show their zone and level range, and the creature's number where that is still not enough. Those of the current zone come first, and in chat a bare shared name means the local one. A zone's name in the search narrows it: `blackburrow gnoll`.

## What differs from meeting it at home

- It stands where it was summoned and returns there. It does not walk its route or roam.
- It does not come back after it dies.
- Follow-ups with fixed places appear there only in the creature's own zone. Elsewhere they appear at the body. A delayed one, such as the Keeper of Souls, is lost when you leave the zone.
- Groups that return together or call each other back only do so at home.
- Quest characters talk and take trades anywhere, but scripted scenes around them only run in their own zone.
- Quest creatures of zones after the classic ones may have no loot yet, because the loot tables cover the classic zones.

## Bringing back a whole zone

`/repop` in debug mode fills every place whose creature is dead, without waiting for its timer.

- Whoever lives stays as they are, also in a fight. Corpses and their loot stay.
- Each place rolls anew who comes, with the usual chances. A rare one may come back as its placeholder. Raid bosses with a place of their own always come back.
- Creatures that only come at certain hours, or that another death, words or a script bring, still come only that way. Summoned ones do not come back.
- Raid lockouts stay. In a [private copy](raid-copies.md) the dead bosses come back too.
- On a server the game sends `Msg.Repop`, and the server does it if the host has given that player the debug tools (`debug <name>`). Everyone in the zone sees it.

The code is `ContentRuntime.Repopulate`. Checks: `CAMP_CHECK_REPOP_ONLY=<zone>` in a private world, `CAMP_CHECK_ONLINE_ONLY=repop` with two players.

## Code

- `Scripts/Game/Content/MobCatalog.cs` builds the list from `ZonePopulation.Census` of every zone, about 7,500 entries from 161 zones, in half a second on another thread when debug mode is turned on. New creatures in the data show up by themselves.
- `NpcDef.SummonedAs` ("zone/number") marks a summoned creature. `HomeZone` comes from it. Anything that looks up data by zone must use `HomeZone` before the current zone, because Greater Faydark and the other zones number their creatures differently.
- Saves keep that entry, the level and the place. The rest is read from the data again.
- `Scripts/Game/GameplaySession.Summon.cs` places them, and `ContentRuntime.Arrivals.cs` handles follow-ups away from home.
- `Scripts/Game/NameSearch.cs` is the search behind this and the item giver.

`CAMP_CHECK_SUMMON_ONLY=1` with `--self-test` checks all of it in Greater Faydark. A zone code instead of 1 runs it there.
