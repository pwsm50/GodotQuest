# Target highlight and Escape-to-clear (0.78.0)

Paul asked for a highlight on the current target: a glowing ring at the mob's feet or a glowing outline around it, chosen and adjusted in the Esc menu. Also: Esc with a target clears the target first and does not open the pause menu until Esc is pressed again with no target.

## Settings (Esc -> Target Highlight...)

Saved in `config/rpgmmo-target-highlight.json`; every slider/button applies and saves at once.

| Key | Values | Default | Meaning |
|---|---|---|---|
| `mode` | `RING` / `OUTLINE` | `RING` | Ring at the feet, or outline around the mob |
| `red`, `green`, `blue` | 0..255 | 255, 205, 80 (gold) | Highlight color |
| `strength` | 0.2..2.0 | 1.0 | Glow strength: ring opacity/brightness; outline brightness |
| `ringSize` | 0.5..2.0 | 1.0 | Ring radius multiplier (base radius = `max(0.55, mob width * 0.65)` blocks) |
| `ringThickness` | 0.05..0.6 | 0.22 | Ring band width as a share of the radius |

Gut calls: ring is the default; gold default color; outline line width is fixed by Minecraft (glow strength changes brightness only); ring strength is clamped to 1.18 for the alpha peak so values above 1 mainly brighten the color.

## Ring

`TargetHighlight.renderRing` on `LevelRenderEvents.COLLECT_SUBMITS`: a camera-relative emissive translucent band around `target.getPosition(partial)` at feet + 0.06, 56 segments, 3 radial bands, both windings, using the vanilla white concrete texture as flat fill, `FULL_BRIGHT`, `NO_OVERLAY`. Alpha fades from 0 at the inner edge to a peak in the middle and back to 0 at the outer edge. Works for every living target (EverQuest model or vanilla mob). In ring mode the target gets no vanilla glow.

## Outline

- Vanilla mobs: `Minecraft.shouldEntityAppearGlowing` returns true for the target only in OUTLINE mode; `Entity.getTeamColor` returns the configured color (opaque, brightness scaled by strength), which vanilla passes to its outline post-effect.
- EverQuest models draw their own skinned triangles, which vanilla's glow path never sees. `EqModelOutlineMixin` redirects the `EqPlayerModels.draw(...)` call inside `EqModelRenderer.submit`, and `TargetHighlight.outlineEqModel` resubmits the same `Map<texture, float[]> skinned triangles` into `RenderTypes.outline(texture)` with the configured color and the original UVs. Verified from MC 26.4 bytecode that the outline pipeline uses `DefaultVertexFormat.POSITION_TEX_COLOR`, so `addVertex(x,y,z).setColor(color).setUv(u,v)` fills every vertex element. The entity id for the check comes from `EqModelStateAccessor` (`EqModelRenderer$State.id`).

## Escape clears the target first

`KeyboardHandlerMixin` redirects `Minecraft.pauseGame(Z)V` inside `KeyboardHandler.keyPress` to `TargetHighlight.consumeEscape(mc)`. If a screen is open, or there is no living target, it falls through to vanilla (pause menu opens). With a living target and no screen: it sends `RpgNetwork.SetTarget(-1)` over the existing target packet, swallows that Esc, and sets a `pendingClear` flag. The next Esc opens the pause menu: normally the server's target-clear already arrived (target id changed, `tick` cleared the flag) so `ClientCombat.target()` is null; if it has not arrived yet, the second press within 1.5 s consumes the flag and opens the menu. The flag also clears on disconnect and after 1.5 s.

## Not checked in game here

No EQ assets or display in the cloud: compile, unit tests and server start only. In-game behavior (ring visibility, outline rendering for EQ models, Esc timing, sliders) needs Paul's test.

## Hover highlight (0.80.1)

Paul asked for a very subtle highlight on a mob or corpse under the mouse pointer, with an adjustable intensity slider in the Esc menu.

- **Picking:** `FreeCursor.tick` picks the entity under the live mouse cursor each client tick with the same ray test as click targeting (`pickAt(mc, xpos, ypos, 60)`): solid blocks block it, dead EverQuest models use the posed death-model triangles (`EqModelRenderer.clipModel`), vanilla lying corpses use the lying-corpse box. Only non-player `LivingEntity` mobs and corpses are tracked (`FreeCursor.hoveredEntityId()`); while a button is held, a screen is open, or Adventure mode is off it is -1 (no highlight). The cursor position comes from `MouseHandler.xpos/ypos` (live when the mouse is free), not the saved press position.
- **Rendering:** `HoverHighlight` reuses the vanilla glow-outline path. `Minecraft.shouldEntityAppearGlowing` returns true for the hovered entity; `Entity.getTeamColor` returns the hover color; `EqModelOutlineMixin` also calls `HoverHighlight.outlineEqModel` so EverQuest models (including corpses) get outline triangles like the target outline. Target outline takes priority when the target is in OUTLINE mode (`TargetHighlight.isOutlineTargetById`); in RING mode a hovered target can still get the faint hover glow. Other vanilla glowing entities are untouched.
- **Intensity:** one slider directly in the Esc pause screen ("Hover highlight: 25%", x=4, y=148, width 150), below the Target Highlight... button. Saved in `config/rpgmmo-hover-highlight.json` as `intensity` 0..1; default 0.25. 0% turns it off. Gut calls: any nonzero value starts at 35% brightness (`0.35 + 0.65 * intensity`) so the lowest setting is still faintly visible; max 100% is full pale warm-white (255, 238, 196) brightness; hover color is neutral warm white instead of the target highlight color.
- **Not checked in game here:** compile, unit tests and server start only; hover look and slider feel need Paul's test.
