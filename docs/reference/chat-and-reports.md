# Chat and mob reports

Press Enter to type, or / to begin a command. Enter submits, Escape cancels and Up/Down recall previous input. Click a channel button to choose where to speak. Social messages stay on this machine. There is no network transport, remote player list or private delivery.

## Reporting a mob

Select an NPC or mob and type `/moblog standing below the lift instead of on the deck`. The note is optional. Each report appends one JSON object to `user://logs/mob-reports.jsonl` across all zones, characters and sessions. Report fields include timestamp, observer, note, spawn and occupant IDs where available, weighted choices, definition, quest credit, stats, effects, combat AI, current and home coordinates, nearby actors, closest floor, route and current waypoint, visible model, animation state, camera and line of sight. Local asset paths may include your Windows username.

- `/logs` shows the actual report and character log paths. In a default Windows installation, look under `%APPDATA%\Godot\app_userdata\Camp Check\logs`. The folder keeps the game's earlier name so that saves and settings stay where they are.
- `/moblogclear` moves the complete current report file to a unique UTC-stamped file under `logs/archive`. The next report creates a fresh active file. No time-based rotation or deletion. To archive manually, move the active report to a new, unused name in that archive folder. Never truncate it.
- `/clear` only clears the selected window's view. Filters, closing a window and clearing the view never affect files.
- Every roster character has one append-only text log in `logs/characters/<save-id>.log`, including timestamps, character name, zone and channel. Each message is logged once regardless of routing. Test sessions use isolated folders. The lines on screen, the input history, a half-typed line and how far each window is scrolled last until the player logs out to character select or quits. Every zone builds new chat windows, and `UI/ChatUI.Talk.cs` hands all of it to them in `BindChat`, also after a death, in private raid copies and after a lost connection. Test: `CAMP_CHECK_SELECT_ONLY=chat` and `CAMP_CHECK_ONLINE_ONLY=chat`.

## Windows and commands

Use + to open a window with ready filters: Combat, Talk, Group and raid, Loot and quests, System, or an empty one. `/newchat Combat` does the same, and any other name gives a window that shows everything. The new window takes its lines out of the one it was made from, unless that one shows nothing else. Closing it gives them back, except what you had switched off in it. The list is `ChatUI.ReadyWindows`.

Right-click a line to hide all lines like it, to hide its kind in this window, or to move its kind to a window of its own or to another open one. Two lines are alike when only names and numbers differ (`ChatLines.Sort`). Of blows and heals, only those of the same spell or attack are alike. Hidden lines lists one of each sort, and a click brings it back.

Each window shows Everything, Normal or Quiet, set under Filters. This only concerns Combat and System. Changes of a standing have a kind of their own, Faction, in green, and always show. Normal is where every window starts, and leaves out routine lines such as sitting down. Quiet also leaves out single blows, heals and what did not work. The patterns are in `UI/ChatLines.cs`. **A new line that comes all the time belongs in one of them.**

Show labels under Filters takes away the "[Combat]" in front of each line, for that window. The color still tells the kinds apart.

The Chat tab of the settings has the color of each kind of line and of item links. Default brings one back, Reset All Colors brings back all. They are saved with the character's chat windows, so `/ui` and the default for new characters take them along. Only chosen colors are written, by the name of the kind. The code is in `UI/ChatUI.Colors.cs`. **A new kind in `ChatKind` needs a color there**, and is then in the settings by itself.

Damage, heals and misses name what did it, how much and to whom: "Chords of Dissonance - 13 damage to orc centurion", "orc oracle's Light Healing - 31 healing to orc centurion", "Kick missed orc centurion." An ordinary swing has the name of its weapon skill. Creatures and pets go by their own names, and what another player does starts with theirs: "Kessa's Lifetap", "Kessa's pet Gabarab". `CombatEngine.Blows.cs` writes these lines, so new kinds of damage go through `Show` with a source. On a server the name of the source travels with the blow (`Wire.WriteSource`).

The same line within 30 seconds counts on, "(×3)", instead of standing there again. Speech and lines with numbers only do so when they follow each other directly.

Drop a window on another and both become tabs. A tab with something new is underlined in the color of that line. Pull a tab away to get its window back.

All of this only changes what is on screen. The log file gets every line, and the kinds of `Say` stay as they are. It is on the player's own computer, the same alone and on a server.

Right-click its background or click Filters for channel routing, timestamps, locking and closing. Each window can display any combination. Keep one window open. Drag the background to move and any corner to resize. Layouts are saved per character in `logs/layout`. Use `/renamechat Battles` in a window to rename it.

- Speech and emotes include `/say`, `/s`, `/em`, `/me`, `/shout`, `/ooc`, `/auction`, `/g`, `/gu` and `/tell name message`. Use %t for the target's name. `/hail` invokes local NPC interaction.
- Targeting includes `/target name`, `/tar self`, `/consider`, `/con` and local `/assist`. Use `/attack on` or `/attack off`.
- `/cast` and `/doability` accept a first-hotbar slot or learned name. Additional actions include `/stopsong`, `/sit`, `/stand`, `/duck`, `/book`, `/inventory`, `/skills` ([skills](skill-training.md)), `/language` ([languages](languages.md)), `/journal`, `/map` and `/camp`.
- `/who` shows the local player, `/time` uses local time, `/loc` displays zone coordinates where supported and `/random 1 100` rolls inclusive bounds. `/help` opens the help window. This is a subset of [classic commands](https://wiki.project1999.com/Commands).

## Command suggestions

Type / to browse commands. Keep typing to filter by prefix, including numeric first-bar shortcuts /1 through /12. Arrow keys, Page Up/Down or the wheel navigate results. Tab or a click completes a suggestion. Enter sends the text you typed. Use /macro followed by a space to search saved names.

With Debug Mode on, /give followed by part of an item name searches every item. Any words of the name will do, in any order. Enter fills in the highlighted name if the text does not yet point to one item, and gives the item if it does. A number after the name is the count, up to 1000.

## Macros

Press L or type /macros. Choose New macro, enter a name and add one action per line. The dropdown lists learned abilities, spells and songs. Save, then drag the saved name onto any hotbar. Run via the hotbar, Save & run or /macro followed by the name. /stopmacro cancels remaining steps. One sequence runs at a time. Starting another replaces it. Death stops the sequence and zone changes discard running steps and timers.

The picture beside the name opens all icons to choose from: spells, items, creatures, races and classes, places, guild crests, signs and symbols, with a search. See [icons](icons.md#icons-for-macros).

The text box suggests commands like the chat, plus /pause and /timer, but not /macro, which a macro can't run. Up and Down, Page Up and Page Down or the wheel choose. Tab or a click fills in the command, and so does Enter once another entry than the first was chosen, or while an item or creature name is unfinished. Otherwise Enter starts the next line. Escape closes the list. `SuggestionList.cs` is the list of both, `ChatUI.MatchMacro` says what fits a line.

Duplicate saves a copy of the open macro with its icon and selects its name for typing over. Changes that were not saved yet go to the copy only. A name that is taken gets "copy", then "copy 2".

Test: `CAMP_CHECK_MACROTEXT_ONLY=1` with `--self-test`, `CAMP_CHECK_ONLINE_ONLY=macrotext` on a server. Macros belong to each player's own computer, so a server knows nothing of them and only gets the commands they run.

Example using the first ability on the first hotbar

```text
/say Pulling %t
/cast 1
/pause 2.5
/attack on
/timer 12 Check target
```

Use /cast or /doability with a learned name or first-bar slot. The next cast waits for active casting to finish. Range, resource costs and cooldown rules still apply. A failed ability is not retried. /pause waits in seconds. /timer starts a separate countdown in seconds and posts a completion message. Reusing a timer label restarts that timer. Stopping a sequence leaves existing timers running.

Enter any in-game slash command, including numeric shortcuts like `/1`. Chat checks commands and permissions when each step runs. For example, you can save `/kill` anytime. Running it requires Debug Mode and a living, attackable mob target. Unknown commands report the usual chat error when run. The editor validates pauses and timers and prevents nested macros and simulated input.

Each roster character has a separate library at `user://logs/macros/<save-id>.json`. Hotbars reference a stable ID so renaming an entry preserves assigned slots.

## Developer handoff

GameplaySession.Chat.cs owns routing and snapshots. ChatLog.cs appends text and JSONL or moves the active report. ChatUI.cs owns input, windows and local filters. BindChat runs after roster entry and travel. Under CAMP_CHECK_CHAT_ONLY=1 the headless --self-test checks slash focus, log separation, append behavior, Unicode notes, archive integrity and multiple saved windows without writing live logs.
