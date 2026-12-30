# Keys and views

## Keys

Code: `Scripts/UI/Settings/KeyBindings.cs` (the actions and their keys), `EscapeMenuUI.Controls.cs` (the Controls tab).

- Escape, Controls: click a key, press the new one. Right-click removes a key. Every action has room for two. Ctrl, Alt and Shift combinations, the middle button and the side buttons of the mouse work too.
- A key does one thing. Giving it to another action takes it from the first, and the line under the list says so.
- Escape, left and right mouse, and the wheel stay as they are.
- The search at the top finds a line by its key or by what it does. One letter or sign is only a key, so `m` finds the map and not everything with an m. `f1` does not find F10, `ctrl` finds combinations too. A key changed while searching stays in view until something else is typed. Escape empties the search first. Rules: `KeyBindings.Matches`.
- Changes are saved in `settings.cfg` under `[keys]`, for all characters of the computer. Only what differs from the defaults is written.
- Keys are remembered by their place on the keyboard, so WASD stays together on other layouts. Labels show what is printed there.

For new code:

- Never test for a key. Add an action to `GameAction` and a line to `KeyBindings.All`, and it appears in the menu by itself.
- `KeyBindings.Held(action)` is for what is held down, such as walking. `KeyBindings.Pressed(event)` gives the action of a key press. `GameplaySession.Do` runs most of them.
- `KeyBindings.Name(action)` is the key for a text that names a key.
- An entry marked `Alone` does not react while Ctrl or Alt is down. The others do, because Ctrl and Shift are held to strafe and walk.
- Do not rename an action. Its name is in the saved settings.

## Targets

| Key | Target |
| --- | --- |
| F1 | Yourself |
| F2 to F6 | The others in your group, in the order of the group window |
| F7 | The nearest player or test player within 70 m. Again takes the next one further out |
| F10 | The nearest merchant, guard or other villager, in the same way |
| R | Begins an answer to whoever sent you the last tell. Alt+R opens the factions |
| T | The target before this one. Again swaps the two |
| Tab | The next creature in front of you, up to 140 m away. A fight within 70 m goes first |

- Tab, F7 and F10 only find whom the camera or your character can see. Walls, ground and closed doors hide who is behind them, except in debug mode, which on a server takes the host's word. A target you have stays when it goes behind a wall, and T, F2 to F6 and the commands with a name still reach it.
- An invisible barrier in the zone's own data hides creatures from Tab as it already stops spells. Leaves without collision do not hide anybody.
- T skips whoever has died, left the zone or can no longer be seen. The last eight targets are remembered until you change zones.
- Targets belong to each player's own game, on a server too. A group member in another zone cannot be targeted.
- Code: `Scripts/Game/GameplaySession.Targets.cs`.

## Volumes, brightness and text size

Escape, Settings. All of it is saved in `settings.cfg` for all characters of the computer, and none of it reaches other players.

- Audio: Music, Combat (swings, hits, cries, spells and songs) and Environment (footsteps, doors, water, weather, birds), each on top of the master volume. Clicks of buttons and the sound of a new level follow only the master volume. Before music had its own slider it followed Environment, so the first start after the update takes that value over.
- Graphics, Brightness: 50 to 150%. It changes the exposure of the world (`EnvironmentBuilder.Exposure`), so windows and texts stay as they are and it costs nothing.
- Graphics, Light Shadows: how many fires, lamps and carried lights throw [shadows](fire.md#shadows) at once, 0 to 8.
- Graphics, Chat Text Size: 10 to 28, 14 at first, for all chat windows. The line to type in grows with it.
- For new sounds: use `GameSettings.MusicBus`, `CombatBus` or `EnvironmentBus`.

## Help window

F11, `/help` or Escape, Help: first steps, all keys as they are now, and all chat commands. The keys come from `KeyBindings.All` and the commands from `ChatSuggestions.cs`, so a new command needs only its name and a hint there. Code: `Scripts/UI/HelpWindow.cs`.

## Keys on the hotbar

The keys 1 to = work on one hotbar, the main one. Page Up and Page Down choose it. Only the main hotbar shows its keys, in the top right corner of each slot, and among several hotbars its frame is golden.

- The labels are the keys as they are set now, and change with Escape, Controls. A slot without a key has no label.
- Combinations and long names are short: `C1` is Ctrl+1, `A` stands for Alt, `S` for Shift, `M4` for Mouse 4, `N5` for the 5 of the number pad (`KeyChord.Short`). The tooltip has the whole name.
- A long wait, such as 144:00, needs the room of the label, which comes back when the time is shorter.
- The main hotbar is saved with the character (`HotbarSave.Main`), on a server too. Until 29 December 2026 it was the first one again in every zone. Trying on another character's interface does not change it.
- Code: `Scripts/UI/KeyLabel.cs`, `ActionBarUI.MarkMain`. Test: `CAMP_CHECK_INVENTORY_ONLY=hotbars` with `--self-test`, `CAMP_CHECK_ONLINE_ONLY=waits` on a server. That it stays the main one is part of the [settings check](settings.md#check).

## Cooldowns on the hotbar

A spell, song, skill, discipline or bought ability that has to wait is covered by a shade. The shade draws back from the bottom to the top with a hard edge, and the time left stands in the top left corner as minutes and seconds, 144:00 for the longest. The bottom right corner belongs to the number on a stack.

- Abilities that share a timer, such as all disciplines, show the same wait. It is the length of the one that was used.
- A picture that is dark all over and has no time is something else: an ability the character does not know, an item that is used up, or an order without a pet.
- Using something before it is ready does nothing and writes nothing in the chat, also `/shield`, which has no place on the hotbar.
- Items have no wait of their own in the game, so they never show one.
- Each player's game counts its own waits, on a server too. `CharacterSave.CooldownLengths` keeps how long each was, next to what is left. In a save from before, a running wait begins with a full shade.
- Code: `Scripts/UI/CooldownShade.cs`, `CombatEngine.GetCooldownShare`. Start a wait only through `CombatEngine.BeginCooldown`.
- Test: `CAMP_CHECK_INVENTORY_ONLY=1` with `--self-test`, `CAMP_CHECK_ONLINE_ONLY=waits` on a server.

## Options button

The gear on the screen (`Scripts/UI/OptionsButton.cs`) opens the Escape menu at once. Target and open windows stay as they are, and an item on the pointer goes back first. It is moved, resized and hidden like the rest of the HUD. The menu never pauses the game, alone or on a server.

## Turn radius

Escape, Controls, Turn Radius: how wide a circle the turn keys make while running, from 1 to 100. The start is 11. Code: `PlayerController.TurnRadiusMeters` and `TurnRate`.

| Setting | Circle at normal running speed | Full turn |
| --- | --- | --- |
| 1 | 0.25 m | 0.3 s |
| 11 | 0.5 m | 0.6 s |
| 31 | 2 m, as it was before the setting | 2.3 s |
| 60 | 15 m | 17 s |
| 100 | 250 m | 4.7 min |

- `/turnradius 20` sets the same value, also from a macro on a hotbar. `/turnradius` alone tells the value.
- Every 10 steps double the circle, so the whole slider is of use.
- The setting fixes how fast the keys turn, not the metres. A key press turns as far on foot, in the water and on a mount. The circle grows with the speed: wider with haste or on a mount, smaller while walking or swimming.
- On the spot, the keys turn at the same rate, but never slower than 2.8 rad/s (2.2 s for a full turn), so that a high setting does not leave anyone stuck facing one way.
- The mouse, `/follow`, fear and the flying eye do not use it.
- It is saved in `settings.cfg` as `turn_radius`, for all characters of the computer.
- Online it belongs to each player's game. The server passes on where a player faces, ten times a second. `GameplaySession.TurnBetween` keeps a fast spin going the right way round for others when a message is late or lost.

## First person

- F9, or zooming in all the way. F9 or zooming out leads back. The game remembers the view.
- The eyes are at 90% of the character's height, so an ogre looks down on a gnome. Sitting and crouching lower them.
- The view turns with the character. Dragging with the left mouse button looks around, and moving forward looks ahead again.
- One's own body and gear are not drawn, but their shadow is (`PlayerController.HideBody`). Someone dead sees their body from outside.
- Damage to yourself shows in the lower middle of the screen, and your own spell effects appear a step ahead.

## Check

`CAMP_CHECK_CONTROLS_ONLY=1` with `--self-test` changes keys with real key events, measures the circles of the turn radius and tries both views. `CAMP_CHECK_ONLINE_ONLY=social` checks that another player sees the turn. With a display it also takes pictures.
