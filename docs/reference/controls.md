# Keys and views

## Keys

Code: `Scripts/UI/Settings/KeyBindings.cs` (the actions and their keys), `EscapeMenuUI.Controls.cs` (the Controls tab).

- Escape, Controls: click a key, press the new one. Right-click removes a key. Every action has room for two. Ctrl, Alt and Shift combinations, the middle button and the side buttons of the mouse work too.
- A key does one thing. Giving it to another action takes it from the first, and the line under the list says so.
- Escape, left and right mouse, and the wheel stay as they are.
- Changes are saved in `settings.cfg` under `[keys]`, for all characters of the computer. Only what differs from the defaults is written.
- Keys are remembered by their place on the keyboard, so WASD stays together on other layouts. Labels show what is printed there.

For new code:

- Never test for a key. Add an action to `GameAction` and a line to `KeyBindings.All`, and it appears in the menu by itself.
- `KeyBindings.Held(action)` is for what is held down, such as walking. `KeyBindings.Pressed(event)` gives the action of a key press. `GameplaySession.Do` runs most of them.
- `KeyBindings.Name(action)` is the key for a text such as "Press J to open your journal".
- An entry marked `Alone` does not react while Ctrl or Alt is down. The others do, because Ctrl and Shift are held to strafe and walk.
- Do not rename an action. Its name is in the saved settings.

## First person

- F9, or zooming in all the way. F9 or zooming out leads back. The game remembers the view.
- The eyes are at 90% of the character's height, so an ogre looks down on a gnome. Sitting and crouching lower them.
- The view turns with the character. Dragging with the left mouse button looks around, and moving forward looks ahead again.
- One's own body and gear are not drawn, but their shadow is (`PlayerController.HideBody`). Someone dead sees their body from outside.
- Damage to yourself shows in the lower middle of the screen, and your own spell effects appear a step ahead.

## Check

`CAMP_CHECK_CONTROLS_ONLY=1` with `--self-test` changes keys with real key events and tries both views. With a display it also takes pictures.
