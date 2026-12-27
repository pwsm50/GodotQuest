# Rainbows

Code: `RainbowVolumes.cs`, `Shaders/rainbow.gdshader` (the band of light), `Shaders/rainbow_glint.gdshader` (the sparkles). It shares the noise and depth code of [fire](fire.md).

- One picture, `poarnbow501`, is the only rainbow of all eras. It hangs three times in the Plane of Air: the great arc, 136 m wide, and two teleporters, 25 m wide. The teleporters are doors, so `DoorModels` finds theirs. The textures of all extracted zones and of the object archives in both EverQuest installations were searched by colour.
- The arc is not a circle. `Trace` measures the picture when the zone loads: for each direction from between the feet, where the band begins and ends, and the colours across it. The band is drawn from those numbers, so it stays smooth at any size and follows any tilt or stretch. No EverQuest art is stored in the repository.
- The shader marches a ray through a box around the picture and stops at whatever is drawn in front or inside. The camera can be inside the band. It fades with the zone's light and haze.
- The sparkles are 900 small quads for each rainbow, in one draw call, spread through the depth of the band. They drift along the arc and light up now and then.
- Collision, the teleporters' click areas and where they lead are untouched.
- `CAMP_CHECK_FEEL_ONLY=rainbow` with `--self-test --zone poair` checks this, compares arc and colours with the picture, and takes pictures. `CAMP_CHECK_PAINTED_RAINBOW=1` adds the painted ones for comparison, in pictures and GPU time. `CAMP_CHECK_NO_TIMING=1` skips the timing, `CAMP_CHECK_RAINBOW_VIEWS=ground,near` takes only those views, and `CAMP_CHECK_RAINBOW_CLIP=1` saves 60 frames in a row. Set `CAMP_CHECK_OFFSCREEN=full` for times at 3440x1440.
