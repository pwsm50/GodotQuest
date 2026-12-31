# Leaving out what is behind walls

Godot only skips what lies outside of the camera's view. The game also skips what is in view but behind walls, floors or hills: ground, buildings, trees and creatures. So from inside a building most of the zone outside is not drawn, except through its doors and windows. There is no setting. Nothing visible may ever be missing, so in doubt it draws.

## How it works

- `WallView` draws the nearest opaque walls of the zone into a small depth picture on the processor, in tiles of 8 by 8 pixels of a picture half the size of the window. A tile only counts as covered when the walls cover all of it, and keeps their farthest depth. A box is hidden when every tile that it touches is covered by something nearer than the box.
- `WallCulling` does this in every frame after the camera has moved, so nothing comes late through a door or around a corner. A thing is shown at once and left out only after it was hidden for 0.3 s.
- The zone's blocks of 512 m stay whole while all of a block is in view. When some of it is hidden, smaller parts of 64 m, or 128 m in large zones, take its place. A block in parts becomes whole again only after that has been better for half a second, because each change costs time. The parts are cut from the zone's present files 1.5 s after it appears, so no zone has to be prepared again.
- What is hidden is asked about in every frame, what is drawn only in every seventh. So nothing appears late, and most frames cost little. Two seconds after the camera has come to rest nothing is asked at all, until it moves or `Wake` is called.
- Creatures are asked for with all that belongs to them, the name too. The target is never left out. Who is hidden also holds still, unless their shadow could be seen (see [graphics](graphics.md)).
- Shadows stay: what is hidden goes to `WallCulling.HiddenLayer`, which the camera leaves out and lights do not.
- The walls that covered something in the view before come first (`Again`), up to about 1,600 triangles in each of the six bands of the picture. They are drawn anew for each view, so they never cover too much. Then come the others, those that fill most of the view first (`Arrange`, on another thread), from where the last view stopped. After 0.3 ms the ones that are left over wait for the next frame. They are taken up as soon as the camera stands still. Until then it leaves out less.
- A part is known by up to eight boxes around what is in it, and only what of them is in the view counts. What Godot draws beside the view, because its own test takes a large box near a corner for one in view, is left out too.

Nothing is hidden by doors, lifts, leaves, bars, water, glass, or anything that moves or can be seen through.

## Rules for new code

- A camera or light with shadows that shows the zone needs `HiddenLayer` in its mask, or none of what walls hide will be there. If a camera other than the player's looks at the same world, call `WallCulling.Pause` and later `Resume`.
- Code that changes `Layers` on a creature's parts and puts them back must call `Unwall` first.
- A new material of the zone that can be seen through must not be an opaque `StandardMaterial3D`, or it hides what is behind it.

## Online

Each game decides for its own picture. Nothing is sent, and the server does not take part.

## Checks

`CAMP_CHECK_FEEL_ONLY=walls` with `--self-test --zone`, and `CAMP_CHECK_ONLINE_ONLY=walls` on a server. For each view it draws every triangle of the zone and every creature point by point and fails if one that shows was left out. With a display it also compares pictures with and without. `CAMP_CHECK_WALLS_SPOTS` sets the number of places, `CAMP_CHECK_WALLS_AT="x,y,z;…"` names them. `CAMP_CHECK_WALLS_LOC="north,west;…"` names them as the map does. It also counts what is drawn needlessly and why, with `CAMP_CHECK_WALLS_SAY=1` piece by piece. `CAMP_CHECK_FEEL_ONLY=wallgain` measures the frame time with and without, at the same places, also only searching without hiding, and without remembering walls. `CAMP_CHECK_WALLGAIN_WAYS=026` picks some of its ways, `CAMP_CHECK_WALLS_LIMIT`, `CAMP_CHECK_WALLS_KNOWN` and `CAMP_CHECK_WALLS_PIECES` try other limits.

[The detached camera](detached-camera.md) shows it in play.
