# The wind up to the Plane of Sky

Around the lone rock in the bay of East Freeport a faint wind rises. Paul wants it subtle and low: the first one was four times as high and far more solid. Whoever swims, sails or falls into it is on the way to the Plane of Sky.

- **The way** is a portal with `atOnce` in `ZoneLines.json`: 28 units (8.5 m) around (-1212, -418), from the bottom of the bay to 24 m above the water. The rock is the only one that comes out of the water, its top is 7 m above it. Passengers of the big ship pass it at 20 m, and nobody aboard is taken.
- **The picture** is `SkyDraft.cs`. It stands where the portal's row says and hangs in the `ZoneRenderer`, so character select has it too.
  - `Shaders/updraft.gdshader`: the wind, marched through a box like the smoke of the fires. Faint bands wind upwards around an almost empty middle. It has no edge at the water, at the top or at the sides, and only little light of its own at night.
  - `Shaders/updraft_motes.gdshader`: 60 faint specks of light, moved by the shader alone.
- **The sound:** the zone's own wind grows louder within 70 m (`ZoneAmbience.Blow`).
- **Online** it is only a picture, and each game draws its own. The way itself works like a zone line.
- `CAMP_CHECK_FEEL_ONLY=copies CAMP_CHECK_COPIES=ways` with `--self-test` walks into this and into the flame in Oasis, at level 45 and 46. With a window it takes pictures of the wind. It needs the real `oasis`, `freporte`, `hateplane` and `airplane`. `CAMP_CHECK_WAYS=freporte` looks at one of them.
