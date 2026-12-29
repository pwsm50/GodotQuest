# The detached camera

A debug tool that shows what the main camera skips. In debug mode press **F12**, or F8 and "Detach camera". The same key goes back. Both keys can be changed under Escape, Controls.

- A second camera flies freely: the movement keys, jump and walk for up and down, a held mouse button to look around, the wheel for its speed (2 to 400 m/s).
- The game goes on for the main camera. Yellow lines are the edges of its view, with cross sections at 10, 50, 100, 250, 500 and 1,000 m. The small picture is what it sees.
- What [walls hide](wall-culling.md) counts as skipped too. The first line of the counts says how many pieces that is.
- **Skipped**: hidden, red or shown. Hidden pieces still throw their shadow, because that can fall into the view.
- **Boxes** draws what Godot tests, green for drawn and red for skipped.
- **Shift+F12** switches the keys between this camera and the character. The character stands still while the camera has them, but autorun goes on.
- It has no fog and none of the dark air at treetops, which would hide the zone from above.

## How it works

Godot culls for whichever camera draws, and does not tell what it left out. So `CullWatch` decides again with Godot's own rule: a piece is skipped when its box is outside of one side of the view, or beyond `VisibilityRangeEnd`. The box of a body follows its bones, as in the renderer. `DetachedCamera` then tells only the renderer to hide or color these pieces. The nodes keep what the game gave them, and all of it is put back at the end.

The main camera stays the camera of the window, whose own picture is switched off meanwhile. So sounds, fires, animations and everything else that follows the camera behave as in play. The free camera draws into a viewport of its own, so with it the game draws two pictures and its frame rate says nothing.

- The moving sheet of waves lies around whichever camera draws, so it follows the free one.
- Clicks into the world do nothing while it is out, because they aim from the main camera.

## Online

It is only a picture in one's own game, and nothing is sent. But it lets a player look around freely, so like all debug tools it needs the host's word, `debug <name>`, and goes back when the host takes that away.

## Checks

`CAMP_CHECK_FEEL_ONLY=cull` with `--self-test --zone`, `CAMP_CHECK_ONLINE_ONLY=cull` on a server. With a display it also compares the count with that of Godot's renderer in 24 directions, and takes pictures.
