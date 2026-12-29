# How textures are drawn

Escape → Graphics → Textures. The choice belongs to each player's own game, also online. A server draws nothing and does none of this work.

EverQuest's pictures are small: a gnome's face has 64 × 64 pixels, a wall about 256 × 256. Armor and helmets used to show their bare pixels, and everything else was only blended by the graphics card.

| Look | What it does |
| --- | --- |
| Redrawn (default) | Enlarges the picture, blends colors along every line in it and pushes them apart across it. Curves are smooth and edges stay sharp. Coherence-enhancing shock filtering (J. Weickert, 2003), three rounds. |
| Crisp | Enlarges with curves through every pixel (Catmull-Rom). |
| Soft | Enlarges with curves that pass by the pixels softly (B-spline). |
| Classic smooth | No enlarging, only the graphics card's blending. Costs nothing. |
| Original pixels | Every pixel as a square. |

## How it works

- `Scripts/World/TextureScaler.cs` is the arithmetic. Pictures up to 64 pixels grow 8 times, up to 128 4 times, up to 256 twice. Larger ones stay as they are.
- `Scripts/World/WorldTextures.cs` applies the look. A picture first shows as it is. One to three threads of the lowest priority enlarge it, bodies before places, and the main thread swaps it into the same texture, at most one per thread and frame. Loading never waits. Changing the setting does the same to everything in use.
- Nothing is saved on disk and nothing is in the repository, except the small face portraits of the creation page, which are kept once for each look.
- Enlarged pictures are packed (S3TC). A 256 × 256 picture takes less memory than before, enlarged and packed. Faces are not packed, because packing leaves faint blotches on skin.
- See-through parts take on the color next to them before enlarging. Otherwise their hidden color, often black or magenta, would show as a rim.
- A picture is treated as repeating only where its opposite edges fit together. The edges are compared piece by piece.

## Ground laid out of single pictures

Paths, shores and the borders of grass and rock are pictures that are shown once per patch of ground. The graphics card repeats every picture and blends over its edge, so a hair of the opposite edge appeared where such a patch ended: a thin line of sand across the grass. It looks like a gap in the ground but isn't one, and it is older than the [rounded ground](ground-rounding.md).

`Scripts/World/TileEdges.cs` finds pictures whose opposite edges differ and, while the game joins the ground, gives the triangles that show such a picture once a copy of the material that does not repeat. Triangles that show it several times one way, such as along a shore, keep the material, and their corners move 1/128 inside the picture the other way. Nothing in the prepared zone changes, and see-through materials are left alone. In the 18 zones where these pictures were compared, 1% of that ground shows a picture several times both ways and stays as it was. The Ocean of Tears gets 655 surfaces instead of 496, with the same number of triangles and corners.

## Rules for new code

- Give a new EverQuest texture to `WorldTextures.Follow` with a function that reads the picture anew. Models from `EqGltfLoader.LoadScene` and materials from `TextureFactory.CreateMaterial` already have this.
- A model that will be saved to disk needs `follow: false`, and `WorldTextures.FollowModel` after saving. Otherwise the enlarged pictures are saved with it.
- Never set nearest filtering on a material. "Original pixels" is made by enlarging too, so that one filter fits every look.

Not covered: water, lava, flames, moving pictures such as waterfalls of the planes, spell particles, and icons. They have shaders or drawing of their own and were never pixelated.

## Sheets back to back

- EverQuest draws every surface from its front only, so a banner, a fence or a see-through pool is two sheets in one place, back to back. The game shows pictures with holes from both sides, because many have no second sheet. Where there was one, both were drawn in the same spot, each with its own light, and they flickered through each other: the fringes of the banners in Chardok, for example.
- `Scripts/World/TwoSides.cs` finds such pairs in every zone while the game joins the ground, and gives them a copy of their material that shows the front only. No zone has to be prepared again. Trees that sway are left alone, as their shader lights both sides alike.
- Leaves take the light of the ground, but the fringe of a banner goes on from solid cloth and takes the light of its own side, or the two would differ in color.
- It is only a picture, made by each player's own game, so nothing changes for a server.
- `CAMP_CHECK_FEEL_ONLY=banners` with `--self-test` checks the rules and, with a display, takes pictures of the banners in the real `chardok`. The self-test checks the rules too.

Check: `CAMP_CHECK_FEEL_ONLY=textures` with `--self-test --zone`. With a display it measures and takes pictures of a face in each look (`CAMP_CHECK_TEXTURE_RACE=elf` for another model).

## Measured

2026-12-28, RTX 3070 Laptop, 3440 × 1440, real files, each look after a change during the game:

| Look | Greater Faydark: graphics card per frame, texture memory, until all is changed | West Freeport |
|---|---|---|
| Redrawn | 7.2 ms, 636 MB, 17 s | 5.5 ms, 672 MB, 25 s |
| Crisp | 7.0 ms, 636 MB, 3.7 s | 5.4 ms, 672 MB, 4.9 s |
| Soft | 6.8 ms, 636 MB, 3.9 s | 5.4 ms, 672 MB, 4.9 s |
| Classic smooth | 6.8 ms, 608 MB, 1.2 s | 5.3 ms, 632 MB, 1.8 s |
| Original pixels | 7.1 ms, 711 MB, 4.2 s | 5.4 ms, 766 MB, 5.4 s |

The game goes on while pictures change. The longest frame meanwhile was 137 ms (Redrawn, Greater Faydark, once), otherwise 64 ms at most. Both views were indoors: leaves and fences have not been looked at in a real zone.
