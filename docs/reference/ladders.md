# Ladders

Every ladder that EverQuest placed upright can be climbed: 118 in 30 zones, up to Planes of Power.

## Playing

- Walk or swim into a ladder to take hold of it. Keep moving toward it to climb, move back to climb down, let go of the keys to hang still. The body faces the ladder, wherever you look.
- Ladders of 65 degrees or flatter are run up and down like a hill, without climbing: seven, in Permafrost, both parts of Guk and Ak'Anon. That is the steepest ground that everyone runs up at full speed. The next ladder has 70 degrees. A body too wide for the hatch at the top, such as an ogre's in Ak'Anon, climbs the last bit.
- At the top you step off onto the floor by yourself. From above, walk over the edge toward the ladder to climb down.
- Jump lets go. So does reaching the ground or deep water. Time on a ladder does not count as a fall.
- The hands reach a ladder that ends up to 2.6 m above the feet, more for tall races. Someone who falls faster than 12 m/s cannot catch one.
- Climbing goes at 3 m/s, and changes with run speed between 40% and 160% of that. No source gives EverQuest's number, so this is set by feel (`ClimbSpeed`).
- Nobody climbs on a mount.

## Ladders without a way off

- Eleven lead nowhere, and one stops at their top end. Eight of those are in the towers of East Cabilis, where the ceiling above them is closed in EverQuest's own model.
- Three ladders lie on the ground and are left out, two of them in the Scarlet Desert.

## How it works

- `tools/build-ladders.cjs` finds the ladders in the extracted zones, picks the side with room to climb, looks for the nearest floor at the top where a body of an ogre's width can stand, and writes `Scripts/Game/Content/Ladders.json`. Never edit that file by hand. `LADDER_REPORT=1` prints what it found.
- `Ladder.In(zone)` in `Scripts/World/Ladder.cs` reads it, in meters. `PlayerController.Ladder.cs` moves the player along that line without collision, so a narrow hatch holds nobody up.
- `Ladder.IsRamp` picks the flat ones. Only their rungs are solid, so `Ladder.WithRamps` lays a smooth surface over them when the ground of a zone is read, on the server too. Creatures and pets run over it as well.
- **Online:** each player's game moves its own character, as with walking. The pose goes along with the position (`AvatarAnimState.Climb`), so there is no new message and no new protocol version.
- Pets and creatures: see [pathfinding](pathfinding.md#ladders).

## Checks

With `--self-test`:

| Variable | What it does |
| --- | --- |
| `CAMP_CHECK_LADDERS=zone,zone` | Climbs every ladder of these converted zones up and down, then up again with the real W and Space keys: plain, with the debug tools on and levitating. Ladders under water are also climbed from the surface. Then it hangs, lets go and catches it again |
| `CAMP_CHECK_LADDERS_RACE=Ogre` | Together with it: another body. Gnome, wood elf and ogre were tried |
| `CAMP_CHECK_ONLINE_ONLY=ladders` | On a server, with a made-up ladder: each of two players sees the other climb, also with the debug tools on |
