# Questions before something happens

One window asks "are you sure" for everything: `ConfirmPrompt` (`Scripts/UI/ConfirmPrompt.cs`). Every question has a box "Never ask again". Each kind is remembered by itself, in the settings of this computer, and Options, Gameplay lists all of them to turn them on again.

- The box only counts together with a yes. After a no the question comes again.
- Once a kind is off, the thing happens at once.
- Escape, or a click beside the window, means no.
- On a server nothing changes: the server checks what the player does as before. It does not know whether the game asked.

## A new question

1. Add a kind to `Question`, and its line for the options to `ConfirmPrompt.All`.
2. Call `_sure.Ask(kind, title, detail, yes, no, done)` in `GameplaySession`. Windows get the prompt as a function, as `GuildWindow` and `MacroWindow` do. `refused` runs after a no, and `still` takes the question away when its reason is gone.

Do not build another window for this, and do not write "for good" questions into a button.

## What does not belong here

- Wishes of other players: invitations to groups, raids and guilds, trades, duels, resurrections, Translocate and Sacrifice. They use `InvitePrompt` and always ask.
- Deleting a character. The player types the character's name, and nothing turns that off, because it takes everything the character has.

## Tests

`CAMP_CHECK_INVENTORY_ONLY=1` checks the box, the options and macros, and `CAMP_CHECK_ONLINE_ONLY=guilds` the questions of the guild window on a server.
