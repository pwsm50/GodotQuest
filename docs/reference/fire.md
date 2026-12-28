# Fire

Code: `FireVolumes.cs`, `Shaders/fire.gdshader` (torches, braziers, campfires), `Shaders/fire_wall.gdshader` (the Plane of Fear ring), `Shaders/fire.gdshaderinc` (shared colour and depth).

- Zone materials are matched by texture name when the zone loads, so no new bake is needed. `fire1` is orange, `bfire1` blue, `gfire1` green and `rfire1` red. The later zones add `blueflame01` (blue), `pflame01` (purple, Veksar) and `crystalsurf01` (green, Skyshrine). `thule00` is the Plane of Fear ring. All glowing textures of the 102 extracted zones were looked at. Lava, coals, smoke and glowing stone keep their textures. New zones may need a name added in `FireVolumes`.
- The fire cards are not drawn. Touching cards are grouped, and each group gives one flame its place, size and direction. A group wider than 30 m whose points lie on a circle becomes a ring.
- `gbfire1` (Highpass), `hearth1` (Runnyeye) and `grobbfp1` (Grobb) are walls with a fire painted in. The painted flames are darkened to soot and a real flame stands in front.
- Both shaders march a ray through moving 3D noise and stop at whatever is drawn in front or inside. The step count falls with distance. The camera can be inside the fire.
- Hot air over every flame bends what stands behind it, with the shimmer of [steam](smoke.md) (`heat.gdshader`, `heat_wall.gdshader` for the ring). Each flame has its own node that is drawn only near by, because the first one in view costs a copy of the screen, about 1 ms at 3440x1440.
- A held torch uses the same flame through `HeldFlame`.
- `FireLights.cs` gives fires a light. Flames of one color within 1 m share one. Farther apart, a torch could share with another on the back of its wall, and its own side stayed dark. It flickers, is a quarter as strong in full daylight, and fades out from about 60 m, so far fires cost nothing. A held torch and a burning weapon carry a light too, for everyone who holds one.
- Only the 28 nearest in view shine, those without a wall in front first, which matters in Mistmoore with its 200 torches.
- `ZoneNormals.cs` turns the normals of a zone the way its surfaces face when it loads. The extracted files have them in other axes, so walls beside a torch stayed dark and the outside of a hut glowed. Sun and moon use them too. Leaves and other cutout pictures face up instead, because a crown of a few flat cards would split into a bright and a dark half.
- These lights have no shadows, which would cost far more. So the light of a torch can still reach the floor behind a wall. Lamps have none either.
- **Lamps without a flame**, and the coal braziers of the Temple of Solusek Ro, shine from their glowing surface (`Glows` in `FireVolumes`), in the color of its brightest pixels and without a flicker. Surfaces larger than 4 m are taken for walls and get no light. New zones may need a name added.
- About 5,900 lamps, torches and braziers of Luclin and the Planes of Power have a place in `object_instances.txt` but no model in the prepared zone, so neither they nor their light show. The extractor seems to leave them out.
- Fire does no damage.
- `CAMP_CHECK_FEEL_ONLY=fire` with `--zone` checks a zone, takes pictures and prints the GPU time of the fire, of the shimmer and of the light at 3440x1440. `CAMP_CHECK_HOUR=0` does it at midnight. `CAMP_CHECK_NO_HEAT=1` hides the shimmer. `CAMP_CHECK_NO_TIMING=1` skips the timing.
