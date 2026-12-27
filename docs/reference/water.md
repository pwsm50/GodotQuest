# Water

Code: `WaterSurface.cs` and `Shaders/water.gdshader` (surface), `UnderwaterView.cs` and `Shaders/underwater.gdshader` (view under water), `WaterRegions.cs` (volumes), `PlayerController.cs` (swimming).

- Zone materials are matched by texture name when the zone loads, so no new bake is needed. Lava, slime, blood and stone keep their textures. New zones may need a name added in `WaterSurface.Classify`.
- The shader works in world space: moving ripples, refraction, colour that deepens with distance through the water, sky reflection and foam where water meets something. The colour comes from the average of the painted texture, so each zone keeps its hue.
- Under water the fog thickens and a full-screen shader moves the picture by about 0.2% to 0.3% of its size. Interface panels are not affected.
- Swimming starts with water at 70% of body height. The controls match debug flying without the double tap: level movement, Space up, Shift down. Speed is 70% of normal, and Shift does not slow the swimmer. Space stops with only the head above the surface, and stands up where the bottom is within reach.
- `WaterSplashes.cs` makes the splashes for the player and for mobs within 70 m. Entering water faster than 2.5 m/s makes a big one sized by speed and body. Moving through water shallower than 72% of body height makes a small one for each stride. Sounds are `waterin` and `wattrd_1/2`. Every wading step is heard, quietly and with random pitch, volume, spacing and spray so no two sound or look alike, but swimming at the surface sounds only every 2.4 s.
- A fall never carries the player more than about 3 m under, whatever the height (`PlungeSpeed`).
- Water sounds play on the `Environment` audio bus, which has its own slider in the audio settings. `GameSettings.Apply` creates the bus.
