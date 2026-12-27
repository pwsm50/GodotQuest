# Steam and smoke

Code: `SmokeVolumes.cs`, `Shaders/smoke.gdshader` (plumes and columns), `Shaders/mist.gdshader` (banks), `Shaders/heat.gdshader` (the shimmer), `Shaders/smoke.gdshaderinc` (shared colours). It follows [fire](fire.md) and shares its noise and depth code.

- Zone materials are matched by texture name when the zone loads, so no new bake is needed. `smke1` is the steam and smoke of 30 zones through Velious, and `smoky1` is the six columns in the Tower of Frozen Shadow. All see-through textures of the extracted zones, later eras included, were looked at.
- Left alone: `fog1` in the City of Mist is a ramp up to the castle, not mist. `tmcloud01` (Plane of Time) and `postrmcld500` (Plane of Storms) are clouds.
- The painted cards are not drawn. Cards that cross at the same middle become one plume with their place and size. Where the picture runs on across a wall or floor, the smoke fills the space evenly: a tall one is a column, a wide one a bank.
- Many zones store this smoke as a cutout, which hid it completely. It shows now.
- The shimmer is drawn before water, fire and smoke, because the screen texture it bends holds only solid things. So lava bends, water does not. Banks and columns have no shimmer.
- `CAMP_CHECK_FEEL_ONLY=smoke` with `--self-test --zone` checks a zone and takes pictures. `CAMP_CHECK_PAINTED_SMOKE=1` keeps the painted smoke for comparison and prints the GPU time of both at 3440x1440, measured in turns. `CAMP_CHECK_NO_TIMING=1` skips the timing. Set `CAMP_CHECK_OFFSCREEN=1` to keep the window off the screen.
