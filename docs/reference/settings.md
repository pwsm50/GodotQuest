# Settings stay as they are

No setting may change unless the player changes it: not in another zone, however they get there, not by dying, reconnecting or logging out, and not when the game is started again.

## Where things are kept

| What | Where | Belongs to |
| --- | --- | --- |
| Everything in the Escape menu, keys, first person, camera zoom, `/tellsound`, `/hidecorpses`, "Never ask again" | `GameSettings`, in `settings.cfg` | the computer |
| Window places, frames, maps | see [window layout](window-layout.md) | the character |
| Tabs, filters and sort orders of windows, map zoom | `KeptChoices`, in the file of the window places | the character |
| Chat windows, filters and colors | `logs/layout/<character>.json` | the character |
| Hotbars and which one is the main one, bags, Melody, helmet, loot rules, "Not for sale" marks, debug mode with its protections | the character's save | the character |

All of it stays with the player, on a server too. The server keeps only what is in the character's save.

A search text is not a setting: it is empty again in the next zone. Neither is which creature, item or quest is open.

## Rules for code

- **There is one `GameSettings`, `GameSettings.Mine`.** It is read once, when the game starts. Every zone uses the same object, so there is no older copy that could come back. Never make another one in the game.
- A new setting is a property there, with a line in `Load` and one in `Save`. If something in the zone needs its value, set it in `GameplaySession.ApplySettings`, which runs in every new zone and after every change.
- **Whatever listens to something that outlives the zone** (`KeyBindings.Changed`, `Gauge.LookChanged`, `Expansions.Changed`) begins in `_EnterTree` and stops in `_ExitTree`, never in the constructor. A zone that was [loaded ahead](zone-lines.md#loading-ahead) may be dropped without ever being in the scene.
- **A tab, filter or order in a window belongs in `KeptChoices`.** Name each one at the end of the constructor, after `Hide`, and call `Read` there, `Keep` after every redraw, and `Read` again in `ILook.ReadLook`. When the game itself opens the window at something and clears the filters for that, do it in `Meanwhile`, and call `Back` when the player opens the window: they find it as they left it.
- Files with choices are saved with `SaveSafely`. It writes a new file beside the old one and then swaps them, and keeps the one before as `.bak`. A damaged `settings.cfg` is read from there.
- `GameSettings.Version` counts changes. A zone that was loaded ahead with an older one is loaded again.

## Two versions at once

On the host's computer a [released game](releases.md) and a newer one share these files, and players go from one version to the next. So:

- A file is never written anew from what this version knows. `KeptChoices` and the window places read the file before they change their lines, `settings.cfg` and the layout use `KeepUnknown`. A setting that is left out on purpose, because it has its first value, goes into the list `left` in `GameSettings.SaveView`, or it would come back.
- Never give an existing key another meaning or type. Take a new name, and read the old one where the new one is missing.
- A new value in a list of choices is read by an older game as its nearest one.

## What went wrong before

Until 29 December 2026 each zone read `settings.cfg` anew. The help window of a zone that was loaded ahead and then dropped went on listening for changed keys. Reading the keys called it, it was gone, and the error ended the reading there. The 21 settings that come after the keys, turn radius among them, fell back to their first values, and the next change of any setting saved them like that.

## Check

`CAMP_CHECK_SELECT_ONLY=settings` with `--self-test` alone and `CAMP_CHECK_ONLINE_ONLY=settings` on a server (`SettingsKeepChecks`), with the zones gfaydark and butcher. It gives every setting another value and compares the game and the file after turning back from a zone line, crossing it, coming back, the loading screen, a teleport, death, and logging out and in. With the stand-in zones feerrott and fearplane it also enters and leaves a private raid. Every window is moved a little first, and has to stay there. **It finds new properties of `GameSettings` and new choices in `KeptChoices` by itself.** A tab that is in neither is not found, so put it there. Debug mode is only checked alone, since a server has none.

`CAMP_CHECK_SELECT_ONLY=restart` (`RestartChecks`) closes the game completely and starts it again. It starts the game twice as programs of their own. The first changes everything, turns the wheel and closes at once, and the second compares. On a server this is the end of `CAMP_CHECK_ONLINE_ONLY=settings`, and with `CAMP_CHECK_SETTINGS=restart` all of it.
