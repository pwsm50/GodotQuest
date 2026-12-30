# The skylights of the Hole

Light falls in through the six skylights of the Hole. Code: `Skylights.cs`, `Shaders/skylight.gdshader` (the opening), `skylight_beam.gdshader` (lit air), `skylight_dust.gdshader` (specks), `skylight.gdshaderinc` (shared).

- EverQuest hung a painted blue funnel (`paglow1`) under a dark lid. `Skylights` takes the funnels out of the zone when it loads and uses their narrow upper end as the opening, so no zone has to be prepared again.
- **Opening:** bright sky with thin clouds that drift over it.
- **Beam:** from the opening to the floor, square at the top, rounder and softer the deeper it falls, with streaks and drifting dust. `Fall` works out what each part of it meets, so it ends on roofs and ledges and nothing below them is lit. The specks are drawn around the camera only.
- **Light:** two lamps for each skylight, one straight down to the floor and one for the rock around the opening. They have no shadows, end a little below the floor, and fade out 110 to 140 m away. The rest is hidden from 260 m.
- It does not follow the hour. The light inside of the Hole does not either.
- The light is made by itself and is no daylight: `Daylight` does not know of it and must not dim it.
- Only a picture. Each player's own game draws it, and the server knows nothing of it.
- Paineel has two of the same funnels, but they stand outside of the city where nobody gets. They stay as they are. Of the zone textures searched by name, no other is a painted beam of light. The list was cut off after 20,000 names, so later zones may have some.
- `CAMP_CHECK_FEEL_ONLY=skylights` with `--self-test` checks it together with the [beds of pools](water.md#beds), and takes pictures. `CAMP_CHECK_VIEWS=0-opening,pool` picks views, `CAMP_CHECK_SKYLIGHTS_CLIP=36` with `--fixed-fps 10` saves frames for a clip, `CAMP_CHECK_NO_TIMING=1` skips the timing. `CAMP_CHECK_ONLINE_ONLY=skylights` with `--zone hole` does it on a server. Both need the real `hole`.
- What it costs on a real graphics card was not measured yet.
