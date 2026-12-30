# Graphics settings and effects

Escape, Settings, Graphics. All of it concerns only the picture of the player at this computer, also online. A server draws nothing.

## Presets

`GraphicsPreset.cs` holds the four mixes. A new player, and "Reset Graphics Defaults", get High. Once any part is changed by hand, no preset is lit and the row says "Your own mix".

| | Low | Medium | High | Best |
|---|---|---|---|---|
| Render Scale | 75% | 100% | 100% | 100% |
| View Distance | 900 m | 1400 m | 1800 m | 1800 m |
| Animation Distance | 120 m | 140 m | 140 m | 200 m |
| Textures | Classic smooth | Redrawn | Redrawn | Redrawn |
| Edge Smoothing | Fast (FXAA) | Fast | Fine (SMAA) | Finest (4x MSAA and SMAA) |
| Sun Shadows | Off | Near, 110 m | Far, 200 m | Finest, 320 m |
| Light Shadows | Off | 2 | 4 | 8 |
| Bloom, Sun Rays | Off | 50% | 50% | 50% |
| Waves | yes | yes | yes | yes |
| Storm Detail | Low | Medium | High | High |
| Rich Colors | | yes | yes | yes |
| Contact Shading, Water Reflections | | | yes | yes |
| Bounced Light, Light in the Air | | | | yes |

Fullscreen, V-Sync, field of view, brightness, interface size and frame cap are matters of taste or of the screen, so no preset touches them.

## Effects

`WorldEffects` is what the player chose. `ZoneSky.Effects.cs` applies it to the zone on screen, also behind character select. The moods of the zones stay as they are: the effects only add to them.

- **Bloom:** Godot's glow. How bright something has to be follows the hour (`Dazzling`): by day 1.5, so that sand and snow stay below it, at night and in dungeons 0.7, so that torches are above.
- **Sun Rays** (`sun_rays.gdshader`): each pixel looks along the way to the sun on the screen and gathers the open sky it finds. Things close by get little, because no lit air lies before them. Clouds before the sun dim them, by the same function that draws the clouds (`clouds.gdshaderinc`). The moon has faint ones. Zones with a closed sky show no sun, so they have none, and there are none under water. With the sun behind the camera nothing is drawn.
- **Contact Shading:** Godot's SSAO. **Bounced Light:** SSIL.
- **Light in the Air:** Godot's volumetric fog, so thin that it hides nothing. Fires glow in it, and the sun throws shafts where something shades it. It covers the sky as well, or far trees would stand out from the sky in the color of the air. The sun and the moon count only at 0.12, because they light all of the air at once.
- **Water Reflections:** the water shader follows the mirrored ray through the picture. It mirrors only what is on the screen. Past the border the blurred color of the border goes on, and otherwise the sky shows as before. Not on waterfalls, lava or slime. The global shader value `water_mirror` turns it off.
- **Waves:** large waters move, see [waves](waves.md). On in every preset.
- **Storms, Lightning Flashes, Storm Detail:** see [great storms](storms.md#settings). No preset changes the first two.
- **Rich Colors:** saturation 1.12, contrast 1.04.
- **Swaying Trees:** trees bend in the wind, see [wind](wind.md).

## Animation distance

Creatures, players and mounts further from the camera than this (40 to 500 m) hold their pose and glide. `ContentWorldRenderer.AnimationMeters` holds it. The target, blows and the flying dragons move at any distance. The smallest creatures are not drawn beyond 140 m, and a human not beyond about 490 m, so more than 500 m would show next to nothing. It costs time on the processor, not on the graphics card, and grows with the number of creatures within. That was not measured with the real models. It is part of each player's own picture: a server sends every creature of the zone regardless.

What is [behind walls](wall-culling.md) is not drawn. Within that distance, whoever is out of the camera's view or behind a wall holds still too (`ContentWorldRenderer.Unseen.cs`). A step that runs after everything else tests a sphere around each body against the camera's view. In the very frame in which it comes into view, the body plays what it has missed, so its pose is the one it would have had. These always move: the target, blows until half a second after they end, flying dragons, Terrorantula and others with a spider's legs, riders with their mounts, bearers of weapons that shine, and everybody whose shadow, from the sun or from a lamp with a shadow, could fall into view. New code that starts a clip on a creature calls `CatchUp` first. Check: `CAMP_CHECK_FEEL_ONLY=unseen`, best with a display, and `CAMP_CHECK_ONLINE_ONLY=unseen`. Its skeleton rests as well: Godot works out a skeleton with a modifier such as `ClipLayer` in every frame, moved or not, so `Animate` sets it to manual until the body moves again. `CAMP_CHECK_FEEL_ONLY=zonecost` measures what a frame is spent on in any zone.

Settings without `animation_distance_meters` get the distance of the preset that fits everything else, so an older choice of preset stays lit.

Check: `CAMP_CHECK_FEEL_ONLY=animations`, and `CAMP_CHECK_ONLINE_ONLY=animations` on a server.

## Cost

Graphics card time per frame on 2026-12-28 (RTX 3070 Laptop, 3440x1440), in six views of gfaydark, commons and crushbone: Low 0.8 to 1.7 ms, Medium 2.9 to 5.1, High 3.6 to 8.3, Best 7.4 to 13.9.

| Effect | Adds |
|---|---|
| Finest sun shadows | 1.5 to 5.3 ms |
| Water reflections | 3 ms with water all over the picture, else nothing. Since then they are left out where one looks down on the water. |
| Bounced light | 1.1 to 1.6 ms |
| Bloom | 0.6 to 1.05 ms |
| Sun rays | 0.9 ms looking toward the sun, else nothing |
| 4x MSAA with SMAA | 0.75 to 1.25 ms |
| Contact shading | 0.4 to 0.6 ms |
| Far shadows, SMAA | up to 0.9 and 0.5 ms |
| Light in the air, rich colors, FXAA | 0.3 ms at most |

## Open

- Reflections can still show a faint edge at the side of the picture where the mirrored shore lies outside of it.
- Everfrost: horizontal lines on the ice near (-948.7, -30.4, -1757.6), looking toward -z at 3 PM. None of the effects changes them. Probably two surfaces at nearly the same height; not proven.

## Rules for new code

- Drawing can have a thread of its own (`driver/threads/thread_model=2`, experimental in Godot 4.8). It is off: with it the game froze once and crashed once while a zone loaded. `play.cmd -DrawThread` starts with it, `--render-thread separate` does the same for a check. On Neptune it took The Wilds of Faydwer from 65 to 100 fps.
- Never ask the renderer anything during play (`RenderingServer.…Get…`, `InstancesCull…`, `SurfaceGetArrays`, pictures of viewports). Each question waits until the other thread has finished its picture. Godot warns with "causing RenderingServer synchronizations" when that happens in several frames in a row. Shapes of models come from `BodyShape`.
- A new effect gets a field in `WorldEffects`, a control in `EscapeMenuUI.Graphics.cs`, a line in load and save of `GameSettings`, and a place in the presets.
- Settings are saved only where they differ from High, so a better default reaches everybody who chose nothing.
- The benchmark and checks without settings draw the plain picture, so they compare with older ones.
- Set shadows of the sun through `WorldEffects.Shade`.

## Check

`CAMP_CHECK_FEEL_ONLY=graphics` with `--self-test --zone` checks presets, saving and switches. With a display it takes views toward the sun, over open land, of a fire at night and of a shore, with each preset. `CAMP_CHECK_GRAPHICS=effects` takes them with each effect alone, `=timing` measures presets and effects (with `CAMP_CHECK_OFFSCREEN=full` and `--disable-vsync`). `CAMP_CHECK_GRAPHICS_VIEWS=sun,fire` and `CAMP_CHECK_GRAPHICS_ONLY=High,Best` pick some. Without EverQuest files, `CAMP_CHECK_GRAPHICS_STAGE=1` puts up trees and a pond.
