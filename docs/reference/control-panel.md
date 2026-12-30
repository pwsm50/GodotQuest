# The control panel

`panel.cmd` opens a window to run the [hosted server](hosted-server.md) from your own computer. It needs no Claude: it builds updates itself and talks straight to Amazon. It needs the project folder, like `play.cmd`.

## The first time

1. Double-click `panel.cmd`.
2. The window has a link to the user `eq-panel` at Amazon. Sign in there and press **Create access key**, choose **Other**, then **Next** and **Create access key**.
3. Copy both parts into the window.

The key stays on that computer (`%APPDATA%\CampCheck\panel-key.bin`), readable only for that Windows account. For a lost or stolen computer, delete the key on the same page at Amazon. A second computer gets a key of its own; there can be two.

## What it does

| Page | |
| --- | --- |
| Server | Start, restart, close, restart or turn off the machine, a message to everybody, the greeting, the server's name, how busy it is, the credit left at Amazon |
| Players | Who is online. Write to them, heal, call back to the corpse, give back an item, make a game master, mute, freeze, send away, suspend, ban, history and notes |
| Player history | How many played over the last day, week, month, quarter or year, how many different people, and at which hours |
| Accounts | Everybody with their characters. New password, debug tools, and the same measures |
| World settings | [Expansions](expansions.md), server password, recovery, [player killing](player-killing.md), private raids, zones, weather |
| Petitions and GMs, Cheating | As on the server's [settings page](../hosting.md) |
| Backups | Back up now, go back to a backup with the whole world or one character, reset the world |
| Updates | What is new on GitHub, update, run an earlier version |
| Command line | The server's log and every command |

**Waiting.** Restart, close, update, going back and reset can warn the players up to 30 minutes ahead. The countdown can be called off. With nobody online it is skipped.

**Going back.** Characters, guilds, raid waits, petitions and reports become what they were. Accounts made since are gone. Settings, passwords, bans and the game masters' log stay as they are now. A backup of the present is made first.

**One character** can go back while the server runs, also one that was deleted. What it has given to others since then exists twice, because the others keep it.

**Reset** deletes all characters, guilds and what belongs to them, or all accounts too. It asks for the word RESET and makes a backup first.

**Updates.** The panel takes what is on GitHub's `main`, never what lies in the folder. It needs 3 GB of free space for a few minutes and deletes everything afterwards. A version that does not start within 90 seconds is replaced by the one before. The page says when players need the new game too.

## How it reaches the server

The machine has no door for this. The panel gives Amazon a signed order (Systems Manager), and Amazon's program on the machine runs `eq-control` (`tools/hosting/eq-control.py`) with one word from a fixed list and its data in base64. There is no way to pass a shell command.

- `eq-panel` may give that order to that machine, turn the machine on and off, put builds under `panel-builds/`, and read the credit. It cannot open ports, read the storage or rent anything. It can read the results of other orders of the last 30 days, because Amazon has no finer right for that.
- Of a build from the panel only the game is used, which runs as a user without rights. The service, the firewall and `eq-control` come only with `server.sh deploy`.
- Whatever `eq-control` does with the game's files, it does as the game's user.
- The page listens on this computer only, and only the window that `panel.cmd` opened has the word for it.
- Amazon keeps orders and answers for 30 days in the account. So [private tells](game-masters.md#private-tells) cannot be opened here, only in the game. New passwords for players are in that history too, so players should change them.

`tools/hosting/panel-access.sh` makes the order and the user, from a cloud session. Nobody but the host makes the key.

## Player history

While the server is open, it writes the most and the average number of players to `playercounts.csv` in its folder every five minutes, and once an hour a scrambled mark for each account that played. The marks tell people apart and name nobody. Test players do not count. Lines stay for 800 days, and survive going back and a reset. Time in which the server was closed is a gap in the chart, not a zero. Days are those of the computer that the panel runs on. The code is `GameServer.Counts.cs`, and `history` in `eq-control.py`.

## Backups

`eq-backup.timer` runs `eq-control hourly`. The machine keeps all of two days and the last of each day for 30 days in `/srv/eq/backups`, and a copy of each goes to the storage. The zones (`world`) and shared tells are never in them.

## In the code

`tools/CampCheck.Panel`: `Desk` asks the server every 4 seconds while somebody looks, `Machine` gives the orders, `Builder` makes updates, `panel.html` is the page. World settings, petitions and cheating are the server's own `HostPage.html`. On the server, `GameServer.Panel.cs` answers `/panel` (players, accounts) and `/command`. A host command must answer with `Print`, not `GD.Print`, or the panel does not show it.

A new action on the server needs a verb in `eq-control.py`, in `Desk.Verbs` and in `panel-access.sh`.

## Checks

`CAMP_CHECK_EXPANSIONS_ONLY=1` has the requests. `EQ_PANEL_LOCAL="script|folder"` lets the panel use an `eq-control` on the same computer, with `EQ_ROOT` and `EQ_RUN` for its folders and stand-ins for `systemctl`, `journalctl` and `systemd-run`.
