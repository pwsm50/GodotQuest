# Daylight inside

How much of the open sky reaches a spot, from 1 under the sky to 0 deep in a tunnel or a closed house. It is part of each player's own picture. Nothing is sent, a server does not work it out, and creatures do not go by it.

## How it works

- `DaylightGrid` divides 192 by 192 m around the camera, 64 m high, into cells of 1 m. Between two cells there is a wall when a triangle of the zone crosses the line between their middles, so thin walls count and doors stay open. Everything above the highest surface has all of the sky. From there it spreads through the air as warmth would: each cell takes the middle of its neighbors, and walls swallow a little. So the size of an opening counts, not only the way to it. A canopy with open sides stays light, a house with an open door is dark, a tunnel darkens over 10 to 15 m.
- `Daylight` makes a new grid on another thread when the camera has moved 13 m. Cells lie on whole meters of the zone, so nothing jumps then.
- From 60 to 76 m away (18 to 26 m up or down) it goes over to a map of the highest surfaces of the whole zone: light above them and near an edge, dark well below them. Each cell of the map keeps the lowest of the highest surfaces inside it, looked up every 1.25 m or less, minus a margin for the slope. With one height per cell the lower halves of slopes counted as covered in large zones, which showed as dark triangles.
- It uses the opaque surfaces that are drawn (`ZoneWalls`). Invisible ceilings, leaves, bars, water, and trees that sway do not count, and neither do doors.
- Zones that lie indoors as a whole have none and count as 1, because their light has no sky in it.

## The light

The engine's light of the sky knows no walls and is as bright in a tunnel as outside. So it is taken away again:

- `ZoneSky.Inside.cs` draws `daylight_sheet.gdshader` over the picture, after all that is solid and before all that is see-through. It works out what sky, sun and the 16 nearest lamps add to a spot, and leaves only what a roof does not keep out. So torches keep their full light, and flames, names and spells are not touched.
- Deep inside, 15% of a bright day's light is left by day (up to 70% of the night's little light at night), and more for infravision and ultravision. These numbers are at the top of the file.
- Light passes through the back of a surface, and many ceilings have only an underside. `Daylight.Ceil` makes unseen copies of ceilings and covered walls that throw the sun's shadow to both sides.
- `FireLights.StrengthAt(place)`: torches and lamps, dim by day outside, are strong inside. `LightShadows` and weapons that shine go by it too.

## For new code

- In C#: `Daylight.At(place)`, cheap enough for every frame.
- In shaders: `#include "res://Shaders/daylight.gdshaderinc"` and `daylight(place)`, with a place in the world. On a surface, ask half a meter to a meter in front of it, or a thin wall gets some of the light of its other side.
- A shader that copies the screen gets the picture without the sheet. It includes `inside.gdshaderinc` and multiplies the copy by `inside_light(...)`, as water, ice, heat and the crystal orb do.
- A solid surface that glows by itself sets `stencil_mode write, compare_always, 2;`, as lava does, or it is darkened. The value 1 belongs to small boats.
- A lamp that is carried goes through `LightShadows.Carry`, a fixed one through `FireLights`. Any other lamp is not counted, and its light is dimmed by day inside.
- Set a global shader parameter that is a picture only when it is another picture, never in every frame, and put new content into the same one. Each time Godot looks again at every piece in the zone whose shader reads it, seen or not. With 4,000 pieces of water this cost 7 ms in every frame.
- Rain, storms, light and sounds go by this one test. Don't add another one for "inside".

## Checks

`CAMP_CHECK_FEEL_ONLY=daylight` with `--self-test --zone`. `CAMP_CHECK_DAYLIGHT=scout` lists the darkest places of a zone, `CAMP_CHECK_DAYLIGHT=off` shows the light as it was before. `CAMP_CHECK_ONLINE_ONLY=daylight` runs the same on a server. With a display the check also prints what a picture costs with and without the light.

## Gaps

- The cost on a real graphics card is not measured.
- The light of the wisp guide and of the dragon egg is not counted among the lamps.
