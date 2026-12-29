# Pathfinding

How creatures get around walls, trees, fences and water. Code: `ZonePaths.cs` (finds ways), `GameplaySession.Pursuit.cs` (chases, guards, walks home, pets of creatures, test players), `ContentRuntime.Population.cs` (patrols and quest errands).

## Rules

- **Who.** Everyone who walks or swims. Creatures that fly keep going straight.
- **Straight first.** When nothing is in the way, a creature goes straight, as before.
- **Ways.** Otherwise it takes a way through doorways, up stairs and ramps, over bridges and through water. A step is at most 1.25 m high (four EverQuest units). It keeps a little away from walls. It climbs over something low, such as a fence, only when the way around is about 15 m longer, and avoids lava.
- **Drops.** A chase may jump down up to 40 m when the way around is longer. Patrols never do.
- **Fish** find ways too, but only through water.
- **Moving targets.** A chaser asks again when its target has moved about a meter, or an eighth of the distance when it is far away, at most three times a second.
- **No way at all**: it takes a [lift](doors.md) if one leads to that height. Otherwise it goes as close as it can, then follows the steps of the player, and only then walks through what is in the way. It asks again after 0.6 seconds, later after up to 8.
- **Patrols** follow EverQuest's own routes. Only where a leg leads through something solid do they walk around it. If the way around is longer than five times the leg plus 30 m, they stay on EverQuest's line. A route point inside a tree or a pillar counts as reached from beside it.
- **Roamers** without a route pick a random place and turn back at walls. They look ahead before every 0.35 m.
- **Unchanged:** creatures still stack, chase at the same speed, and give up only as [combat movement](combat-movement.md) says. Fleeing creatures run away from the player without a plan. Closed doors never stop a creature.

## How it works

- The ground is a grid of 0.6 m squares with up to 31 floors above each other. It is worked out from the zone's collision mesh with its [solid trees](solid-trees.md), square by square, when somebody needs a way there. So there are no files to prepare, and `server-files.cmd` and the setup file need nothing new.
- Neighbouring squares that are connected form areas of at most 9.6 m. A search first plans from area to area, which also shows quickly when no way exists, and then runs an A* over the squares of the areas on that plan and next to it. The result is pulled straight wherever a body 0.7 m wide fits.
- Searches run on a thread of their own, one at a time for each zone, chases before patrols: a patrol's search stops and starts over when a chase needs a way. The game never waits for them. A creature stands for at most a quarter of a second until its first way is known.
- Whoever moves a creature finds its way: the server for a shared zone, the game for a private world. Nothing about ways is sent, so players see only where creatures are.

## Checks

With `--self-test`:

| Variable | Covers |
| --- | --- |
| `CAMP_CHECK_PATHS=1` | Made-up rooms: a doorway, a dead end, stairs, a ledge, a closed room. Needs no zones |
| `CAMP_CHECK_PATHS=zone,zone` | Converted zones, run as a server does: ten minutes of patrols and up to 40 chases. Counts steps through walls |
| `CAMP_CHECK_NO_PATHS=1` | Together with any other check: switches the path finder off, to compare |

## Ladders

A ladder is one more step between two places, for chases, walks home and pets. Patrols leave ladders alone. A flat ladder (65 degrees or less) is run up at chase speed, without the climbing pose. Climbing counts about twice as long as walking, so creatures take a near staircase first. On the way down they usually jump, as they do from any ledge.

- `Scripts/Game/Content/Climbers.json` lists the creature models that climb, one per line. Add or take away a line to change it. Pets always climb.
- `GameplaySession.Climbing.cs` moves a creature along the ladder at the speed of players. Whoever owns the creature does it: the server in a shared zone, the owner's game for a pet.
- Every game shows the climbing pose by itself for whoever hangs on a ladder, so nothing extra is sent.
- When a creature dies on a ladder, its body lies at the closer end.

`CAMP_CHECK_PATHS=zone:ladders` sends creatures up and down a made-up ladder and all ladders of a prepared zone.

## Cost

Searches run on one background thread that gives way to the game. What is known about the ground sits in a few long lists per square instead of an object per spot, because .NET stops every thread while it moves small objects.

`ShortPauses` runs in every frame of the game and the server, and cleans up memory each time 16 MB of new objects have piled up. It asks for that on a thread of its own: whoever asks also waits for a clean-up of old objects that is still going on, which held up the picture for up to a tenth of a second. Left alone, .NET waits for about 256 MB. In the cloud's stand-in Greater Faydark that froze the game for 321 ms a few seconds after entering and for 225 ms later on. Now the longest stop after loading is 12 ms. After a zone was left it also looks at the old objects once, on another thread, so that the zone does not stay in memory.
