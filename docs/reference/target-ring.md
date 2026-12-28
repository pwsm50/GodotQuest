# The ring around the target

The ring bends with the ground: up slopes, over steps, up walls and down edges. `Scripts/World/TargetRing.cs`.

- **Drawn on the zone itself.** The triangles that reach near the target are copied from `ZoneWalls` into a small mesh, and the shader draws the line on them, 2.5 cm or more closer to the eye so that nothing flickers. They are collected again after the target moves 1.5 m.
- **Distance is measured through the air**, from the ground below the target. On a slope this makes a circle on the slope itself. The width of the line is measured along the surface.
- **Visible ground above the solid one:** where a creature sinks into the grass, the ring lies on the grass, up to 1.2 m above its feet.
- **Left out:** ceilings, the far side of walls, and floors more than 0.6 of the radius above the target.
- **Level at the feet, as before:** on lifts, doors and ships, in deep water, with no ground within 5 m below, and on ground that only glass, water or cut-out pictures show (these are not in `ZoneWalls`).
- **Jumping:** the ring stays on the ground.
- **Online:** each player's game draws it from what it already knows. Nothing is sent.

Not solved: a ring that reaches through a thin wall also shows on the floor behind it, and the free side of a staircase above the target's feet stays empty.

Tests: `CAMP_CHECK_FEEL_ONLY=ring` (a made-up landscape, with a display also pictures) and `CAMP_CHECK_ONLINE_ONLY=ring`.
