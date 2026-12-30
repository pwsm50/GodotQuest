# The Breastplate of the Sleeper

Paul, 2026-12-29: the Sleeper drops one single item, once on each server, ever. It is a breastplate whose click turns the wearer prismatic. It can be traded, so whoever has it may sell it. Its worth lies in its looks, not in its numbers. Paul chose the tenth of ten breastplates.

How it drops, and how a server remembers that it has dropped, is in [Sleeper's Tomb](sleepers-tomb.md).

## The item

Number 90020 in `RaidGear.json`, id `sleepers_breastplate`. [Mythical](tooltips.md#mythical-items), Magic and Lore, not No Drop, for every class and race. 20 armor, 50 health, 50 mana, 10 magic resistance. The numbers are Claude's choice. It has no price, so no merchant takes it by mistake.

It looks like EverQuest's leather tunic (material 1), nearly black, with cracks of light in all colors (`Shaders/prism_armor.gdshader`). Every race and gender shows it, and so does the ground when it lies there.

## The click

It works from the bags as well as worn (Paul). Spell 90020, "Dream of the Sleeper", lasts 20 minutes and can be used again at any time. It ends when the player no longer has the breastplate anywhere: worn, carried or in the bank (`CharacterState.KeepLight`). The description does not mention the shadow, nor that there is only one (Paul). Four things belong to it:

| Part | How |
|---|---|
| A thin film of color over the whole body, gear and mount | `PrismBody` in `PrismLook.cs`, `prism_body.gdshader`. The breastplate keeps its own light when it is worn |
| Sunshine through ice crystals in the air | `PrismLook.Air`: a halo with beams (`prism_air`) and sparks (`prism_dust`) |
| Kerafyrm's shadow in place of the wearer's own | `PrismShadow.cs`, `prism_shadow.gdshader` |
| Footprints of frost that melt within 6 seconds | `PrismaticLook.Print`, `prism_step.gdshader` |

`PrismaticLook` keeps the four together. It stands beside the body, not in it.

### The shadow

The model of Kerafyrm (`pri`) is seen from above by a small camera of its own, and that picture is laid over the ground, away from the sun or the moon. The model has no animations, so the code moves its wings. The shadow is fainter and violet at night and indoors. It falls on ground and not on walls, up to 70 m from the eye. None falls while the wearer swims or is more than 3.5 m over the ground.

Without the files of `pri` the wearer keeps their own shadow. The model is read on another thread when it is first needed.

### Together with other looks

- [Invisible](ghost-look.md), the wearer shows nothing of it: no light, no shadow and no prints. Afterwards it comes back.
- An illusion and a mount get the film too.
- Prints come only from walking on firm ground, not from swimming, floating or riding.

## Online

The player's game tells the server that they are prismatic with their look (`PlayerLook.Prismatic`). The server passes it on only while that character has the breastplate by the last save (`GameServer.MayShine`), and looks again at every save (`Reshine`). Every game draws the rest by itself; no print or shadow is sent.

## Rules for new code

`GhostLook` and `PrismBody` both swap the materials of a body and share `BodyCover`. Code that changes the materials of a player's body calls `BodyCover.Lift` before and `Cover` after, as `ArmorTextures.Apply` does. A material that has to know its true picture under both is asked through `PrismLook.Under`.

## Checks

- `CAMP_CHECK_FEEL_ONLY=prism`: alone, with changes of gear, invisibility, an illusion and a mount. Pictures `prism-world-*`.
- `CAMP_CHECK_ONLINE_ONLY=prism`: a second player on a server.
- `CAMP_CHECK_LOOKS=prism`, with `CAMP_CHECK_PRISM_RACES="hum huf"` for some: pictures of every race and gender.

Not tried: the cost on a real graphics card, and stairs and narrow halls of real dungeons, where the shadow is cut off by walls.
