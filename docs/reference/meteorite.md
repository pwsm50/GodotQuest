# The meteorite in the Burning Woods

The rock in the deep crater smolders. Code: `Meteorite.cs`, `Shaders/meteorite.gdshader` (the rock), `meteorite_scorch.gdshader` (the ground), `meteorite_embers.gdshader`, `meteorite.gdshaderinc` (shared). The colors of the glow and the pattern of plates come from [lava](water.md#lava), the smoke and the hot air from [smoke](smoke.md).

- `Meteorite` takes the material `met1` out of the zone when it loads, only in `burningdread`, which has the Burning Woods, and hangs its own node into the `ZoneRenderer`. So it works for the whole zone and for the piece of it at character select, and no new bake is needed.
- **Rock:** EverQuest's dome has 80 flat faces. `Shape` feels its way over them, rounds the edges and adds lumps. What one stands on is still the old dome, at most 0.6 m above and 0.7 m below what one sees. It goes on 5 m into the ground.
- **Glow:** dark crust in plates over glowing cracks, hottest near the ground and in patches that wander. EverQuest's own picture makes the fine veins. The glow swells and sinks slowly, and the light with it (`Meteorite.Swell`).
- **Ground:** a copy of the zone's triangles within 15 m of the rock, burnt black, with glowing cracks close to it.
- **Light:** one orange lamp over the rock. It is weaker by day, but less so than torches. The crater climbs away on all sides, so a lamp inside the rock would light nothing.
- **Air:** one great plume and six small ones, lit from below (`under_glow` in `smoke.gdshader`, 0 for all other smoke), 420 embers that the graphics card moves alone, and shimmer. Smoke is drawn within 420 m, embers and shimmer within 170 m.
- **Only a look:** it hurts nobody. Each player's own game draws it, and the server knows nothing of it.
- The same picture is in Skyfire and the Temple of Veeshan, and other pictures named `met1` are in the Eastern Wastes and Shadow Haven. All of them stay as EverQuest has them.
- `CAMP_CHECK_FEEL_ONLY=meteorite` with `--self-test` checks it, takes pictures and prints the GPU time. Run it with `--zone burningdread` and the real files; in any other `--zone` it checks that there is none. `CAMP_CHECK_HOUR=0` does it at midnight, `CAMP_CHECK_VIEWS=front,near` picks views (`front`, `side`, `near`, `ground`, `above`, `far`), `CAMP_CHECK_NO_TIMING=1` skips the timing. `CAMP_CHECK_METEORITE_CLIP=60` with `--fixed-fps 12` saves that many frames for a clip. `CAMP_CHECK_ONLINE_ONLY=meteorite` with `--zone burningwood` does it on a server.
- What it costs on a real graphics card was not measured yet.
