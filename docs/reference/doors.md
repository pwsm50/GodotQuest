# Doors, levers and lifts

Every door, lever and lift that EverQuest's server places in a zone stands in the game, with EverQuest's own model. [Which zone has what](../research/doors/zones.md), and [where the data comes from](../research/doors/README.md).

## Playing

- Click a door, lever, lift or teleporter from within 8 m. **U** uses the nearest door or lever within 4 m.
- Some teleporters (open type 57) need no click: walk into one and it takes you. The entrance of the Temple of Solusek Ro is an unseen one. They are not solid.
- Doors shut again by themselves after 5 seconds. A click on an open door shuts it.
- A locked door opens for whoever has its key on the [keyring](keyring.md), or wears it. The key stays. Rogues can pick many locks with Lockpicks in the inventory and enough Pick Lock skill. Otherwise it says "It's locked and you're not holding the key."
- Creatures open the unlocked doors that they walk up to.
- Kelethin has three lifts. Each waits at the top and comes down when somebody pulls the lever at either end, or clicks the lift. It goes back up after 20 seconds.
- Paineel's lift waits at the bottom. The rocks at both ends work it.

## Where the game differs, or guesses

- Nobody wrote down how fast things move. A lift moves 10 EverQuest units (3 m) a second, a door swings for 1 second, slides for 1.5 seconds and a drawbridge falls for 3. These are estimates.
- The lifts of the City of Mist, Mistmoore and Acrylia have no time of their own in the data. They stay for 20 seconds, like Kelethin's.
- A moving door passes through the player, and a lift coming down passes through whoever stands below. In that way nobody is pushed into a wall.
- Closed doors stop the player, but not creatures, their sight or spells.
- A lift that presses a player against a ceiling, or comes to rest around them, moves them up or down to the nearest place to stand (`ZoneDoors.FreePlayer`). The arms of Kelethin's lifts are hollow, so players used to get stuck inside. A player who logs in inside a lift gets out the same way.
- Creatures take a lift when no way leads to their goal on foot: after you, or on their way home. They call it, step on and step off like you do, and give up after about 45 seconds of waiting. They do not use locked ones, such as the lift of the City of Mist.
- Lockpicks work from the inventory. In EverQuest they had to be on the pointer.
- Traps such as spears, pendulums and falling blocks are drawn. The pendulums swing and the blocks fall. The barrier in Sleeper's Tomb, which the data lists as a trap, harms nobody. What they do to those who touch them is in [class skills](class-skills.md).
- 10 locks can neither be picked nor opened with a key in the data. They stay shut.

## Code

- `tools/import-doors.cjs <takp dump>` writes `Scripts/Game/Content/Doors/<zone>.json` and [zones.md](../research/doors/zones.md). Change the script, not the files. `from` names the expansion that adds an object to an older zone, and `outOfEra` marks what never belongs there: not in March 2000, nor at the opening of a later zone's own expansion.
- `ZoneDoorData` reads those files. `EqObjectModels` reads the models from the EverQuest installation that the zone was extracted from while the zone loads, then from the others, and nothing is copied. The keys of the Tower of Frozen Shadow work its mirrors, which the server does with a script. `DoorModels` turns them into meshes and collision.
- `DoorBook` knows what is open and when it shuts, without any models. `ZoneDoors` places and moves everything. `GameplaySession.Doors.cs` decides who may use it.
- `GameplaySession.Lifts.cs` lets creatures ride. Whoever owns the creatures runs it: the game in a private world, the server in a shared zone, where `IZoneEar.LiftAt` tells how high a lift is. `LiftSpots.json` says where to stand on each lift and beside it, because a server has no models. `CAMP_CHECK_DOORS_ONLY=gfaydark:spots` measures that.
- `CAMP_CHECK_LIFTS=gfaydark,paineel` lets creatures ride as on a server, `butcher:made` with a made-up lift, and `CAMP_CHECK_DOORS_ONLY=gfaydark:riders` in a private world.
- Doors have physics layers of their own: `SolidLayer` stops the player and the camera, `PickLayer` is what the mouse sees.
- A clicked object that leads to another zone calls `GameplaySession.Travel` with the destination in `DoorDef.To`. See [zone lines](zone-lines.md).
- `CAMP_CHECK_DOORS_ONLY=gfaydark:-69` rides that lift up and down from everywhere on it and below it, and fails when somebody ends up caught. `:-1` does it for every lift of the zone.
- `CAMP_CHECK_ONLINE_ONLY=lifts` with `--self-test --zone gfaydark` catches a player on a server, with a second player watching and the watch for cheats on.
- `CAMP_CHECK_DOORS_ONLY=1` with `--self-test` checks the data. A zone code opens every door of that zone and rides its lifts, and `gfaydark:69` rides only that lift. `models` looks for the door models of every zone. A zone needs its EverQuest files.
