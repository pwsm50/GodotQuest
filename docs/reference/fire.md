# Fire

Code: `FireVolumes.cs`, `Shaders/fire.gdshader` (torches, braziers, campfires), `Shaders/fire_wall.gdshader` (the Plane of Fear ring), `Shaders/fire.gdshaderinc` (shared colour and depth).

- Zone materials are matched by texture name when the zone loads, so no new bake is needed. `fire1` is orange, `bfire1` blue, `gfire1` green and `rfire1` red. The later zones add `blueflame01` (blue), `pflame01` (purple, Veksar) and `crystalsurf01` (green, Skyshrine). `thule00` is the Plane of Fear ring. All glowing textures of the 102 extracted zones were looked at. Lava, coals, smoke and glowing stone keep their textures. New zones may need a name added in `FireVolumes`.
- The fire cards are not drawn. Touching cards are grouped, and each group gives one flame its place, size and direction. A group wider than 30 m whose points lie on a circle becomes a ring.
- `gbfire1` (Highpass), `hearth1` (Runnyeye) and `grobbfp1` (Grobb) are walls with a fire painted in. The painted flames are darkened to soot and a real flame stands in front.
- Both shaders march a ray through moving 3D noise and stop at whatever is drawn in front or inside. The step count falls with distance. The camera can be inside the fire.
- Hot air over every flame bends what stands behind it, with the shimmer of [steam](smoke.md) (`heat.gdshader`, `heat_wall.gdshader` for the ring). Each flame has its own node, and `HotAirs` switches on only those near the camera. Hundreds that are merely out of range cost 1 to 3.5 ms a frame in cities, although none was drawn; Godot charges for each that is visible. Do not use `VisibilityRangeEnd` for such crowds. The copy of the screen that the first one in view needs costs about 0.2 ms.
- A held torch uses the same flame through `HeldFlame`.
- `FireLights.cs` gives fires a light. Flames of one color within 1 m share one. Farther apart, a torch could share with another on the back of its wall, and its own side stayed dark. It flickers, is a quarter as strong in full daylight, and fades out from about 60 m, so far fires cost nothing. A held torch and a burning weapon carry a light too, for everyone who holds one.
- Only fires within 110 m are looked at, and only the 28 nearest in view shine, those without a wall in front first, which matters in Mistmoore with its 200 torches.
- `ZoneNormals.cs` turns the normals of a zone the way its surfaces face when it loads. The extracted files have them in other axes, so walls beside a torch stayed dark and the outside of a hut glowed. Sun and moon use them too. Leaves and other cutout pictures face up instead, because a crown of a few flat cards would split into a bright and a dark half.
- Only the nearest lights have [shadows](#shadows). The light of the others can still reach the floor behind a wall.
- **Lamps without a flame**, and the coal braziers of the Temple of Solusek Ro, shine from their glowing surface (`Glows` in `FireVolumes`), in the color of its brightest pixels and without a flicker. Surfaces larger than 4 m are taken for walls and get no light. New zones may need a name added.
- **Lamps, torches and braziers of Luclin and the Planes of Power** hang on a whole skeleton and burn with particles instead of cards. The extractor used to leave them out, 7,345 objects in 53 zones. It now writes them into the zone, and where their particles rise to `<zone>_emitters.json` beside it, see [the extractor](eq-extractor.md#lamps-and-their-flames). `FireVolumes.ReadEmitters` makes a flame of each. Their pictures are `geng00` (red-orange), `geng10` (blue), `geng501`, `genpop00` (yellower) and `genpop01` (green); names with fire, flame, torch, candle or brazier count too. The size comes from the size of the picture and how far it flies. Flames inside a lantern stay small (`Closed`, by the name of the lamp). A few fires rise well above their bowl or have to fill a wide one; `Bowls` says how. Other particles, such as smoke, are not shown; the fire check lists them. A zone extracted before this has neither the lamps nor the file, and plays as before.
- The ring's flames reach up to 1.5 times the height of its cards and sway a little out of it. Each tongue has its own height, and tips and sides thin out before they reach the box they are drawn in. Until 2026-12-29 the noise grew faster than the flame thinned, so the box cut the tips off in a straight line. `RingTop` and `RingSway` in `FireVolumes` must match `TOP` and `SWAY` in the shader.
- Fire does no damage, except the ring in the Plane of Fear, where one also swims, and a pane in North Freeport, see [lava](water.md#lava).
- `CAMP_CHECK_FEEL_ONLY=fire` with `--zone` checks a zone, takes pictures and prints the GPU time of the fire, of the shimmer and of the light at 3440x1440. `CAMP_CHECK_HOUR=0` does it at midnight. `CAMP_CHECK_NO_HEAT=1` hides the shimmer. `CAMP_CHECK_NO_TIMING=1` skips the timing.

## Carried light

- Lightstones, lanterns, glowing shields and some 550 other items shine on whoever has them. `tools/build-item-lights.cjs` takes the kind of light of each from the TAKP database into `ItemLights.json`; `ItemLight.cs` knows the 15 kinds, their strengths and colors.
- The rules are EverQuest's, as the EQEmu project found them. Whatever is worn shines, except in the ammunition slot. Out of the pack only light globes, lightstones, greater lightstones, fire beetle eyes and coldlights shine, and only from its own slots, not out of a bag. Only the strongest counts.
- Lightstones are white, fire beetle eyes red, coldlights blue, and candles and lanterns shine like fire and flicker. How far each reaches (6 to 16 m) and how bright it is are estimates. As with torches, the light is a quarter as strong by day.
- A torch in the hand has the light of its flame, so it gets no second one. In the pack it stays dark.
- Online, each game tells the others which light its player has (`PlayerLook.Light`), so everybody sees it. The server only passes it on. Test players shine too. Creatures don't: the data has nothing about them.
- `CAMP_CHECK_FEEL_ONLY=looks` checks it, and the online check looks at it from both sides.

## Shadows

- `LightShadows.cs` gives the lights nearest to the camera a shadow: fires, lamps, held torches and carried lights, also those of other players. The rest shine through walls as before. The glow of epic weapons and the wisp of the waypoints have none.
- Escape, Settings, Graphics, Light Shadows sets how many at once, 0 to 8. Four at first. Measured on 2026-12-28 at 3440x1440, at the busiest fires: in Crushbone 2 cost about 1 ms a frame, 4 cost 1.4 and 8 cost 2.5; in the Plane of Knowledge and Shar Vahl all of them less than 1. It is saved in `settings.cfg` and concerns only one's own picture.
- A light within 38 m counts. One that has a shadow keeps it until another is 5 m nearer, and shadows fade in and out over half a second. By day fires are too weak for them, so there are none under the open sky.
- Whoever carries a light throws no shadow from it, or they would walk in their own.
- A zone is drawn in blocks of 512 m, too much to draw six times for a lamp. So `ZoneWalls` keeps the opaque surfaces in the 64 m cells of the cache, on a render layer of their own that only these lights look at (`WallLayer`). A cell becomes a mesh when a light first needs it. The sun looks at the zone itself.
- Around each fire the lamp's own triangles are left out, or a lantern would keep its light in. Leaves and bars (cutout pictures) throw no shadow from a lamp.
- A lamp that sits inside a wall or behind the face of one gets no shadow, because its room would turn dark (`ZoneWalls.Holds`).
- While nothing moves near a fire, the graphics card keeps its shadow. Creatures nearby and carried lights make it draw again.
- `CAMP_CHECK_FEEL_ONLY=shadows` with `--zone` checks it. With a display it takes pictures at the busiest fire and prints what flames, shimmer, lights and 2, 4 and 8 shadows cost there.
