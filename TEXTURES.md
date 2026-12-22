# Camp Check texture pipeline

## What the game loads

The project reads local runtime assets from `%APPDATA%\CampCheck\eq-assets` by default. The existing audit at `%APPDATA%\CampCheck\godot-cache\asset-audit.txt` is dated 2026-12-21 14:52 UTC. These are its manifest counts, not a fresh scan of the installed game.

| Source | Content | Format and count |
| --- | --- | --- |
| Local asset root, manifest.json | Race models | 28 distinct glTFs with referenced images |
| Same manifest | NPCs | 492 distinct glTFs |
| Same manifest | Held weapons, shields and props | 480 equipment entries |
| World manifest and zone data | Terrain, materials and collision | 102 zone entries with collision. One zone baked locally |
| Local spell data | Icon textures | 549 loose PNGs. Four of five data files found |
| Godot cache | Greater Faydark | 165 textures loaded in the headless test with zero fallback textures |
| Project source | UI | One tracked SVG application icon. Menu ornaments and equipment symbols are drawn from SVG paths in Scripts/UI/CourtTheme.cs |

A separate file count under the configured asset root found the following existing loose assets. File totals include secondary models and shared resources. They do not correspond one-to-one to manifest entries.

| Subfolder | PNG | glTF | OBJ |
| --- | ---: | ---: | ---: |
| lantern | 3,963 | 616 | 0 |
| world | 28,683 | 853 | 102 |
| spells | 549 | 0 | 0 |

The count of race models includes data beyond the playable character creation choices. Held item models and body textures are different sources. The asset root and generated caches stay outside version control. The installed game and its archives are outside this inventory.

## Equipped appearance

The private Minecraft project at revision `5e1fa29` has three relevant classes. `ArmLook.java` determines worn materials, `EqPlayerModels.java` selects images by body region and `EqAssets.java` recolors them. The small inventory icons are separate from the worn appearance.

In Godot, `EqGltfLoader` associates each imported glTF material with its base color source. `ArmorTextures` uses that information on the live avatar and in the character preview. It restores original materials before each change, selects variants for the equipped slots, preserves alpha and uses the item's color with the reference renderer's brightness adjustment. The first wrist takes priority, then the second. The face is independent. Jewelry and helmets do not have separate surfaces in this mapping.

The Godot material families use leather, chain and plate variants. Cloth currently shares the light armor variant. Missing variants retain the original material. The diagnostics report includes applied and missing surface counts. Reopen the game after changing local images. Race scene cache version 4 retains the material information and populates automatically.

## Bringing original artwork into Godot

Use glTF with a base color texture and UV coordinates for a character. Keep the PNGs and any external buffers beside their model with relative references intact. Export DDS or BMP source art as PNG for this pipeline and check the alpha channel. The runtime importer resolves glTF image references using the model folder, texture folders and manifest. A file copied into the project alone does not register an equipment item.

Use nearest filtering with mipmaps for body textures. For cutouts, preserve the alpha mask. The zone renderer uses alpha scissor at 0.5 for cutouts and alpha blending for translucent materials. It generates mipmaps and currently uses anisotropic linear filtering for terrain. UI illustrations can use lossless PNG or SVG.

## Checking a change

`.\run.cmd game` builds and starts the local game. Use **E** to inspect the character and **Escape → Debug Tools** to compare gear sets. Development captures from `.\run.cmd visual` are written to `BenchmarkResults/visual`. Compare the character, outfit and world images. Check that bare skin stays lit, the face remains unchanged and the player and preview report matching surface counts.
