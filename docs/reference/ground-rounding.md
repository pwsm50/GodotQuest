# Rounded ground

The sharp edges in the ground of the outdoor zones are rounded over about 3 m when a zone is converted (`tools/CampCheck.Converter/GroundRounding.cs`). Which zones these are is in `Shared/OutdoorZones.cs`. Dungeons, zones without open ground and cities stay as they were: Rivervale, North Qeynos and Freeport were tried, and there was almost nothing to round between their walls.

- **One change for everything.** What is drawn and what is solid are split and moved together, before the zone is cut into cells. The game, the server, the paths of creatures and the maps read the same converted zone.
- **What stays:** anything that is not land, slopes over 72 degrees, loose edges, caves, water and what lies under it, and the ground within about 2 m of walls, objects, trees and shores. From there the change grows over 6 m. No place moves more than 2.5 m, because creatures look for their floor within that distance. Folds that would change by less than 20 cm are left alone.
- **No gaps:** triangles are only split along edges they share, always on both sides. The converter prints the number of open edges before and after, and that number must not grow noticeably. "Loose edges moved" and "folded triangles" must be 0.
- **No ridges:** EverQuest's ground has many triangles that are nearly a line. Their three corners move almost alike, otherwise they stand up as thin dark lines. "Steep slivers" counts what is left and must stay near 0.
- **What is solid but not seen** is no ground: EverQuest shuts its zones in a box, and in some of them its lid touches the land. What is seen but not solid is water.

## Converting again

`zone.json` holds a `groundVersion` beside the format version. `CacheLayout.IsCacheCurrent` compares both, so an outdoor zone from before is converted once more when it is needed next, in the place of the old one. All other zones stay valid.

**After a change to the rounding raise `OutdoorZones.GroundVersion`, and `Wire.Protocol` with it.** Otherwise a player and the server could stand on different ground. A server that got its zones from `server-files.cmd` needs that run again. It says at its start how many zones are too old.

Somebody who logged out on the old ground, or left a corpse there, could be below the new one. `WorldSession.AboveNewGround` lifts them.

## Trying other settings

`--round-ground 4` sets another width, `3,down` only takes ground away, `light` only changes the light, and `off` leaves the ground alone. The game takes a zone made with `off` for an old one.

## Checks

- The converter's own numbers, see above.
- `CAMP_CHECK_ZONELINES_ONLY=first` and `CAMP_CHECK_ONLINE_ONLY=zoning`: a zone with the old ground is prepared again on the next visit. Both need a `--cache` of their own.
- `CAMP_CHECK_PATHS=zone,zone` and `CAMP_CHECK_HEIGHTS=zone,zone`, for creatures.
- `CAMP_CHECK_ONLINE_ONLY=ground`: two players on a server in the Oasis and Butcherblock, and characters saved on the old ground.
- `CAMP_CHECK_GRAPHICS_AT=name:hour,eyeX,Y,Z,towardX,Y,Z;...` with `CAMP_CHECK_FEEL_ONLY=graphics` for pictures of the same spot before and after.
