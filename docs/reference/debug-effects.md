# Buffs and debuffs in debug mode

**F8 → Effects** puts any lasting effect on your own character at once, without a cast, mana or a resist. "Remove all" ends everything except what worn items give.

- The list holds every spell, song and discipline of the classes, and every spell of items and creatures, that leaves something on a player: about 1,800. Several entries of the same name show the number of their spell. Debuffs are red.
- The search looks through names, classes and what an effect does, such as `invisible` or `run speed`.
- Filters: buffs or debuffs, type, and who casts it (a class, items or creatures).
- An effect has the strength of your level, or of the level where the first class learns it if that is higher. It lasts as long as usual.
- The usual rules hold: at most 15 effects, a stronger one of the same kind stays, and one illusion replaces another.
- Left out: spells for pets only, and Bind Sight and the like, which need somebody to look through.

## Online

Each game owns its character's effects, so nothing new goes through the server. Others see invisibility, illusions and mounts as after a real cast. Like all debug tools it does nothing on a server until the host types `debug <name>`.

## Code

`Scripts/Game/Combat/EffectSearch.cs` makes the list from the spell data, so new spells show up by themselves. `CombatEngine.Endow` puts an effect on, and `Scripts/UI/DebugWindow.Effects.cs` is the tab.

Checks: `CAMP_CHECK_EFFECTS_ONLY=1` with `--self-test` puts every effect on the player and drives the tab. `CAMP_CHECK_ONLINE_ONLY=effects` does it on a server with a second player.
