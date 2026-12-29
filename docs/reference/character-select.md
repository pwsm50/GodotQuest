# Character select

The chosen character stands where they logged out, in their own zone and wearing their gear. Creatures, doors and boats are not there, nothing moves on, and choosing characters writes no file. A character without a place, such as after a death, stands at their guild hall or the zone's arrival point.

- Click a character or use the up and down arrows. Enter or **Enter World** starts the game.
- Drag to look around. Scroll to move closer, up to the face.
- A zone that is not converted yet is prepared first, with a note above the button.
- Someone who logged out in water, slime or lava swims there. `UnderwaterView` leaves only a light tint of the liquid, and a lava surface lets the body show through (`molten_veil.gdshader`). The thick view comes back as the camera swings into the game.

## Create a character

A new character stands where EverQuest starts that race, class and deity. Only the surroundings are there, and mist hides the rest from about 46 m. Another race or class moves them; the same spot only changes the body and keeps the camera. On entering, the rest of the zone appears behind the mist, which then spreads out until it is gone.

- **Starting gear** (`StartingGear.cs`): EverQuest's own first weapons, which cannot be sold or traded, and a cloth shirt in the size of the race. Warriors, paladins, rangers, shadow knights and bards get the short sword, clerics, druids, shamans and monks the club, the others the dagger. Nothing else is worn. In the bags are the guild note, and food and drink. `Kit` lists it all, and a server refuses a new character with anything more.
- **Preview Equipment** (`PreviewGear.cs`) shows the figure in other gear. It opens on Adventurer.

  | Button | Shown |
  | --- | --- |
  | Newcomer | The starting gear |
  | Adventurer | The basic set of the [test players](test-players.md#gear-levels) |
  | Veteran | Their medium set at level 50 |
  | Champion | Their best classic set, with the planar armor of the class |
  | Legend | The best that the open expansions have. Closed in the classic game |

  The choice is no part of `CharacterDraft`, so it cannot reach a save or a server. The figure wears the gear of a stand-in, the character who enters is another one, and `WorldSession.Recast` takes the preview off at the click on Create Character.
- Any race can be picked. If it cannot be the chosen class, `CharacterCreationRules.GetDefaultClass` gives the race's usual one.
- The start table is in `StartLocations.cs`. `WorldSession.Home` turns it into a place on the closest floor and a facing. Some deities have their guild in another city, such as a human cleric of Rodcet Nife in Qeynos, and start there. Characters made before that keep their home (`CharacterDraft.DeityHome`). Somebody who would look at a wall is turned to the nearest open side. Two West Freeport rows had x and y swapped in the source and are corrected there.
- `FaceGallery` draws each face button from the race's own model, once. The pictures are kept in `user://faces`. The models have eight faces, and seven for human and dwarf women.
- Helmets stay off here (`PlayerEquipmentVisuals.Bareheaded`), so that the face can be seen. `GameplaySession.Attach` puts them on when the game begins.
- `ClassPicture` plays EverQuest's own class images from `<assets>\classes`. The converter's `--class-art` copies them from the local install, and no image is stored in git. Without them the drawn symbols are used. `run.ps1` copies them again when the Beastlord's, the fifteenth, is missing.
- The starting zones that are not converted yet are prepared one after the other while the screen is open, about 2 seconds each.

## How it works

- A set (`WorldSession.Set.cs`) holds the triangles of the zone within 50 m of a starting place (64 m where a wormhole arrives). The first time a zone is needed, `WorldSession.Starts` reads it once, cuts all its starting places and keeps them in `<cache>/<zone>/starts`. Later only those small files are read. They are cut again when the zone was converted anew; raise the version in `Starts` when the cutting changes.
- `StageLibrary` builds the sets and the dressed characters ahead on two to four low-priority threads. On the create screen it goes races first, then the other gender, faces and classes. A race that the player clicks before it is ready moves to the front, at a higher priority. Showing a ready one takes a frame, plus the short dip to black.
- The races are also made ahead behind the character select (`PrepareRacesAsync`), on one thread, or two with eight cores or more, about a second and a half after the selected character stands there. This pauses while the player enters or switches characters, and everything is let go on entering the world. The portraits follow after the races.
- Long work on other threads calls `EngineWork.StopIfClosing()` between steps, so that quitting never waits for it. New work of that kind has to do the same.
- `FaceGallery` loads a race's model once and swaps the face pictures for the portraits.
- `WorldSession.CompleteAsync` turns a set into the whole zone. It is loaded ahead once somebody lingers for 2.5 seconds.
- `Mist` is drawn over the finished picture by distance from the character. It is pale under open sky and dim in caves.
- All copies of a model share their animations. Never change one while others may play it, see `NearMobTemplate.ConfigureClip`.
- A stage is a `WorldSession` from `BuildSceneAsync`: scenery, collision and the player's body, but no gameplay session. `CampCheckApp.Select.cs` keeps up to three stages, so going back to a character is quick. Only the one on screen is in the scene tree.
- Entering calls `PopulateAsync` on the same session. `GameplaySession.Prepare` loads on another thread and `Attach` adds the result in parts with frames between them. `Prepare` must never run on the main thread: its parallel parts wait for the main thread to answer the engine, so the game would freeze. `WorldEntrance` fades panels and nearby creatures in.
- Windows are built on that thread too, while the main thread deletes at the end of each frame. Take a part out of its window before `QueueFree`, best with `Folio.Discard`. Otherwise both threads change the same parent and the game crashes now and then. `CAMP_CHECK_WINDOW_THREADS=1` with `--self-test` provokes it within a minute.
- Never dispose an `Image` on that thread once a texture was made of it. Use `EngineWork.Texture`. Without a graphics card, as on a server and in the cloud, the renderer still holds the picture then, and Godot 4.8 reads it after letting go of it (`godotsharp_internal_refcounted_disposed`). `CAMP_CHECK_WINDOW_THREADS=pictures` provokes only this.
- Quitting (`CampCheckApp.Leave`) saves, waits for other threads and then deletes every node outside the scene tree (`GameEnd.FreeStrays`), such as the stages that are not on screen. Godot does not do that itself. It prints "Leaked instance dependency" for each mesh, light and material left over, with its window frozen. If Godot takes longer than 8 seconds after that, `GameEnd.Watch` ends the program. The server ends the same way.
- `CharacterShot` is the camera. The swing starts on the click and lasts until the game is ready, at least 2.4 seconds. It looks for a clear angle near the front of the face, and its swing ends exactly at the `CameraRig` view, around the side with more room.
- While a stage is on screen, `WorldSession.WarmUp` loads the zone's creature models on another thread.
- Leaving the game calls `Depopulate` and keeps the zone.
- Walking or sailing to another zone still uses the loading screen. Teleports lead through a [wormhole](wormhole.md).

## Checks

`CAMP_CHECK_SELECT_ONLY=1` with `--self-test` switches, enters, leaves and enters again with made-up characters in a temporary folder, and prints how long each step took. `new` instead of `1` covers a new character with every equipment preview, what they really start with, and a death, `create` checks every race, class and starting place, `races` only the usual class of each race, `CAMP_CHECK_SELECT_RACE=VahShir` narrows both down to one race, `liquid` characters who logged out in lava and slime (needs `lavastorm`, `soldungb` and `guktop` converted), `portal` one before the [portal to the Plane of Fear](fear-portal.md) (needs `feerrott`), `ladders` a character who enters beside a ladder in `crushbone`, `delete` deletes characters (in `gfaydark`, or the zone in `CAMP_CHECK_SELECT_ZONE`), `switch` measures how long another race, gender, class or face takes, `casts` how long each race takes to make, `ahead` races made behind the character select with first and second visits, frame times and memory (`CAMP_CHECK_SWITCH_AFTER` = seconds to wait before the create screen opens, `CAMP_CHECK_SWITCH_PACE` = seconds to look at each race), and `speed` measures frame times. `quit` quits while a new character loads, `quitahead` while races load behind the character select, `quitparked` with a second zone in memory, and `quithang` with an engine that never ends. None of the four may print "leaked" at the end, which needs a display. `CAMP_CHECK_SELECT_PICTURES=1` also saves pictures, which slows the swing.
