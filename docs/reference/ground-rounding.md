# Rounding sharp ground

A trial from 2026-12-29, not used by the game. `--round-ground 3` makes the converter round the edges of open ground over about 3 m (`tools/CampCheck.Converter/GroundRounding.cs`). `3,down` only takes ground away, `light` only changes the light.

- **One change for both grounds.** What is drawn and what is solid are split and moved together, before the zone is cut into cells. Everything that reads the converted zone, the server too, gets the same ground.
- **What stays:** anything that is not land, slopes over 72 degrees, loose edges, caves, and the ground within about 2 m of walls, objects, trees and shores. From there the change grows over 6 m. No place moves more than 2.5 m, because creatures look for their floor within that distance.
- **Gaps:** triangles are only split along edges they share, always on both sides. The converter prints the number of open edges before and after, and they must be equal.
- **Before it could be used:** every player and the server need zones converted with the same setting, and nothing compares that yet. Only Oasis was tried.

Oasis: 26,403 to 127,377 drawn triangles, 23,687 to 124,519 solid ones, down at most 2.12 m, up at most 2.35 m. Checked with `CAMP_CHECK_PATHS=oasis` and `CAMP_CHECK_HEIGHTS=oasis`.
