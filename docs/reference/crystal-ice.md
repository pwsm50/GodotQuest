# Dense ice

Crystals, icicles, blocks and cave walls that EverQuest painted as ice look like ice: blue and cloudy, with depth, cracks, rime on the edges and a sheen. It is the dense brother of the clear blocks (`IceBlocks.cs`, `ice.gdshader`) in Permafrost and other places. Code: `CrystalIce.cs`, `Shaders/crystal_ice.gdshader`.

## Where

| Painted material | What it is | Zones |
| --- | --- | --- |
| `veliumshine01` | crystals, statues | Crystal Caverns, Great Divide, Western Wastes, Thurgadin, Siren's Grotto |
| `iced3` | hanging columns | Iceclad Ocean, Eastern Wastes |
| `veliumicicle`, `veliumicycle` | icicles | Velketor's Labyrinth, Thurgadin |
| `efsnow` | blocks | Dreadlands |
| `iced` | cave walls, the frozen lake | Dreadlands |

- What hangs together over more than 80 m keeps its picture, except what is painted with `iced`. Pieces of that which lie flat are the frozen lake.
- Left as they were: snow, floors, other frozen lakes, the boulders of Everfrost (painted like its snow), the blue walkways of the Crystal Caverns, the green and blue towers of Velketor's Labyrinth, and the crystals of the Sleeper.

## How it works

- Nothing shows through it. So it stays solid scenery: it hides what is behind it, throws shadows, costs one draw for a whole block of the zone, and is still seen through hot air and water. The clear ice needs a picture of what stands behind it, which would be too much for 3,300 crystals.
- The shader bends the view where it enters and follows it through clouds and cracks in five steps, three far away. What is left ends in streaks that swim as one walks past.
- **Cost:** in a cave the ice fills the whole picture, so every look at a texture counts. The first version took about 50 for each pixel, without smaller copies for far away, and made a frame in the Dreadlands up to 54 ms longer on an RTX 3070 laptop at 3440x1440. Now it takes 10 to 14. Measured there without a frame cap, ice against the old paint: caves 6.0 to 7.3 ms a frame against 4.1 to 4.6, the lake 6.2 to 7.5 against 4.8, blocks and the Crystal Caverns the same within half a millisecond. `IceNoise.cs` works out clouds, cracks, dents and wear once per game (0.3 s in the background, 8 MB on the graphics card) and packs four of them into each number block, with smaller copies. Before adding a look at a texture, see if one that is already there will do.
- `CrystalIce.Measure` runs while a zone loads (0.1 to 1.6 s of background work in the cloud). Each corner gets four numbers: the way to the three edges of its triangle (50 is an edge that is not seen) and how thick the crystal is there. No zone has to be prepared again.
- Walls keep their round light and have no edges. The shader makes them a heap of blocks frozen together, by place and not by picture, so nothing repeats.
- The frozen lake is one smooth sheet with long cracks. `ShoreOf` draws a map of the ground that rises out of it while the zone loads, so that snow drifts onto the ice from its shore and hides the hard edge.
- `size` makes everything coarser on large pieces.
- Another painted ice: add its name to `Names` or `WallNames`. Check first that no ground of the zone has the same picture, because the converter joins equal pictures into one material.

It is only a picture in each player's own game. Collision is unchanged, nothing is sent, and the server knows nothing of it.

## Checks

`CAMP_CHECK_FEEL_ONLY=crystals` with `--self-test --zone crystal` (or another zone of the table) tests the numbers, takes pictures with the old paint and the ice, and prints the time of the graphics card. `CAMP_CHECK_CRYSTAL_VIEWS=n` sets how many, `CAMP_CHECK_CRYSTAL_WALLS=1` looks at the caves of `dreadlands`, `=lake` at its lake. `CAMP_CHECK_ONLINE_ONLY=crystals` does the same on a server with a second player. Both need the real zones.

Tried in the cloud with Crystal Caverns, Dreadlands, Thurgadin, Western Wastes and Iceclad. Not looked at: Great Divide, Siren's Grotto, Velketor's Labyrinth and the Eastern Wastes, which have the same shapes. The cheaper version was looked at in the Dreadlands only (walls, lake, blocks). The check measures at full speed: with a limit on frames the graphics card slows its clock down, and everything seems to take longer.
