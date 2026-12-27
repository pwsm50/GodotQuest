# Character select

The chosen character stands where they logged out, in their own zone and wearing their gear. Creatures, doors and boats are not there, nothing moves on, and choosing characters writes no file. A character without a place, such as after a death, stands at their guild hall or the zone's arrival point.

- Click a character or use the up and down arrows. Enter or **Enter World** starts the game.
- Drag to look around. Scroll to move closer, up to the face.
- A zone that is not converted yet is prepared first, with a note above the button.

## Create a character

A new character stands where EverQuest starts that race, class and deity, on the same kind of stage. Another race or class moves them there; the same spot only changes the body.

- Any race can be picked. If it cannot be the chosen class, `CharacterCreationRules.GetDefaultClass` gives the race's usual one.
- The start table is in `StartLocations.cs`. Some deities have their guild in another city, such as a human cleric of Rodcet Nife in Qeynos, and start there. Characters made before that keep their home (`CharacterDraft.DeityHome`). `WorldSession.Home` turns it into a place on the closest floor and a facing. Two West Freeport rows had x and y swapped in the source and are corrected there.
- `FaceGallery` draws each face button from the race's own model. The models have eight faces, and seven for human and dwarf women.
- `ClassPicture` plays EverQuest's own class images from `<assets>\classes`. The converter's `--class-art` copies them from the local install, and no image is stored in git. Without them the drawn symbols are used.
- The starting zones that are not converted yet are prepared one after the other while the screen is open, about 2 seconds each.

## How it works

- A stage is a `WorldSession` from `BuildSceneAsync`: scenery, collision and the player's body, but no gameplay session. `CampCheckApp.Select.cs` keeps up to three stages, so going back to a character is quick. Only the one on screen is in the scene tree.
- Entering calls `PopulateAsync` on the same session. `GameplaySession.Prepare` loads on another thread and `Attach` adds the result in parts with frames between them. `Prepare` must never run on the main thread: its parallel parts wait for the main thread to answer the engine, so the game would freeze. `WorldEntrance` fades panels and nearby creatures in.
- `CharacterShot` is the camera. The swing starts on the click and lasts until the game is ready, at least 2.4 seconds. It looks for a clear angle near the front of the face, and its swing ends exactly at the `CameraRig` view, around the side with more room.
- While a stage is on screen, `WorldSession.WarmUp` loads the zone's creature models on another thread.
- Leaving the game calls `Depopulate` and keeps the zone.
- Travel between zones in the game still uses the loading screen.

## Checks

`CAMP_CHECK_SELECT_ONLY=1` with `--self-test` switches, enters, leaves and enters again with made-up characters in a temporary folder, and prints how long each step took. `new` instead of `1` covers a new character and a death, `create` checks every race, class and starting place, and `speed` measures frame times. `CAMP_CHECK_SELECT_PICTURES=1` also saves pictures, which slows the swing.
