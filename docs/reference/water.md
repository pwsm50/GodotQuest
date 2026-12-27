# Water

Code: `WaterSurface.cs` and `Shaders/water.gdshader` (surface), `UnderwaterView.cs` and `Shaders/underwater.gdshader` (view under water), `WaterRegions.cs` (volumes), `PlayerController.cs` (swimming).

- Zone materials are matched by texture name when the zone loads, so no new bake is needed. Lava, slime, blood and stone keep their textures. New zones may need a name added in `WaterSurface.Classify`.
- The shader works in world space: moving ripples, refraction, colour that deepens with distance through the water, sky reflection and foam where water meets something. The colour comes from the average of the painted texture, so each zone keeps its hue.
- Under water the fog thickens and a full-screen shader moves the picture by about 0.2% to 0.3% of its size. Interface panels are not affected.
- Swimming starts with water at 70% of body height. Forward follows the camera's tilt, Space rises, and speed is 70% of normal. The swimmer floats at the surface instead of leaping out.
