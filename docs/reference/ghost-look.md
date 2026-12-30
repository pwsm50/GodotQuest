# The ghostly look under invisibility

Paul, 2026-12-29: whoever is invisible gets "a bit of the shadowman treatment, but far more opaque and still very much recognizable as the player". It applies to every kind: invisibility, invisibility to the undead, invisibility to animals, and the Hide skill.

## Who looks like it

`CombatEngine.IsGhostly` decides. It changes looks only, not who can see whom:

| Under | Own game | Other players |
|---|---|---|
| Invisibility, Hide | a ghost | unseen, or a ghost to whoever sees the invisible |
| Invisibility to undead or animals | a ghost | a ghost, because everybody sees them |

Each player's game tells the server with every step (`PlayerMove.Ghostly`), and the server passes it on. Test players are covered too. Invisible creatures keep their own look.

## How it is drawn

`Scripts/World/GhostLook.cs` swaps every EverQuest material of the body, gear, weapons and mount for `Shaders/ghost.gdshader` with the same picture, and gives them back afterwards. It fades for half a second. Flames and glows on weapons stay as they are.

- About three quarters of the body stays. The colors are paler, with a cool edge and slow wisps. The values are at the top of the shader.
- `Shaders/ghost_depth.gdshader` goes first and only marks the nearest part of the body. Without it the far arm shows through the chest.
- A ghost casts no shadow.
- On land the body is drawn before flames and smoke. In water it is drawn after the surface, or everything under the surface would vanish (`GhostLook.Order`).

## Rules for new code

- Code that changes the materials of a player's body calls `BodyCover.Lift` before and `BodyCover.Cover` after, as `ArmorTextures.Apply` does. Parts that are added are found within a tenth of a second.
- `body_image` and `worn_image` are also on the ghostly materials.

## Gaps

- Water behind a ghost on the shore shows its bed through the body, not its surface.
- The outline of the target shows a little through things that cover a ghost.
- Somebody on land who is looked at through a surface of water is not drawn there.

## Checks

`CAMP_CHECK_FEEL_ONLY=ghost` with `--self-test --zone commons` checks each kind, changes of gear and a test player. With a display it saves pictures named `ghost-*`. `CAMP_CHECK_ONLINE_ONLY=ghost` checks it with a second player on a server.
