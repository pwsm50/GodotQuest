# Daylight inside

How much of the open sky reaches a spot, from 1 under the sky to 0 deep in a tunnel or a closed house. It is part of each player's own picture. Nothing is sent, a server does not work it out, and creatures do not go by it.

## How it works

- `DaylightGrid` divides 192 by 192 m around the camera, 64 m high, into cells of 1 m. Between two cells there is a wall when a triangle of the zone crosses the line between their middles, so thin walls count and doors stay open. Everything above the highest surface has all of the sky. From there it spreads through the air as warmth would: each cell takes the middle of its neighbors, and walls swallow a little. So the size of an opening counts, not only the way to it. A canopy with open sides stays light, a house with an open door is dark, a tunnel darkens over 10 to 15 m.
- `Daylight` makes a new grid on another thread when the camera has moved 13 m. Cells lie on whole meters of the zone, so nothing jumps then.
- From 60 to 76 m away (18 to 26 m up or down) it goes over to a map of the highest surfaces of the whole zone: light above them and near an edge, dark well below them.
- It uses the opaque surfaces that are drawn (`ZoneWalls`). Invisible ceilings, leaves, bars, water, and trees that sway do not count, and neither do doors.
- Zones that lie indoors as a whole have none and count as 1, because their light has no sky in it.

## For new code

- In C#: `Daylight.At(place)`, cheap enough for every frame.
- In shaders: `#include "res://Shaders/daylight.gdshaderinc"` and `daylight(place)`, with a place in the world. On a surface, ask half a meter to a meter in front of it, or a thin wall gets some of the light of its other side.
- Rain, storms, light and sounds go by this one test. Don't add another one for "inside".

## Checks

`CAMP_CHECK_FEEL_ONLY=daylight` with `--self-test --zone`. `CAMP_CHECK_DAYLIGHT=scout` lists the darkest places of a zone.
