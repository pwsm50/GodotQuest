# Character select

The chosen character stands where they logged out, in their own zone and wearing their gear. Creatures, doors and boats are not there, nothing moves on, and choosing characters writes no file. A character without a place, such as after a death, stands at their guild hall or the zone's arrival point.

- Click a character or use the up and down arrows. Enter or **Enter World** starts the game.
- Drag to look around. Scroll to move closer, up to the face.
- A zone that is not converted yet is prepared first, with a note above the button.

## How it works

- A stage is a `WorldSession` from `BuildSceneAsync`: scenery, collision and the player's body, but no gameplay session. `CampCheckApp.Select.cs` keeps up to three stages, so going back to a character is quick. Only the one on screen is in the scene tree.
- Entering calls `PopulateAsync` on the same session. `GameplaySession.Start` does its work in parts with frames between them. `WorldEntrance` fades panels and nearby creatures in.
- `CharacterShot` is the camera. It looks for a clear angle near the front of the face, and its swing ends exactly at the `CameraRig` view, around the side with more room.
- While a stage is on screen, `WorldSession.WarmUp` loads the zone's creature models on another thread.
- Leaving the game calls `Depopulate` and keeps the zone.
- Travel between zones in the game still uses the loading screen.

## Checks

`CAMP_CHECK_SELECT_ONLY=1` with `--self-test` switches, enters, leaves and enters again with made-up characters in a temporary folder, and prints how long each step took. `new` instead of `1` covers a new character and a death. `CAMP_CHECK_SELECT_PICTURES=1` also saves pictures, which slows the swing.
