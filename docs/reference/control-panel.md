# The control panel

`panel.cmd` opens a window to run the [hosted server](hosted-server.md) from your own computer. It needs no Claude: it builds [releases](releases.md) itself and talks straight to Amazon. It needs the project folder, like `play.cmd`.

## The first time

1. Double-click `panel.cmd`.
2. The window has a link to the user `eq-panel` at Amazon. Sign in there and press **Create access key**, choose **Other**, then **Next** and **Create access key**.
3. Copy both parts into the window.

The key stays on that computer (`%APPDATA%\CampCheck\panel-key.bin`), readable only for that Windows account. For a lost or stolen computer, delete the key on the same page at Amazon. A second computer gets a key of its own; there can be two.

## What it does

| Page | |
| --- | --- |
| Server | Start, restart, close, restart or turn off the machine, a message to everybody, the greeting, the server's name, how busy it is, whether it needs a [bigger machine](#when-it-needs-a-bigger-machine), the credit left at Amazon |
| Players | Who is online. Write to them, heal, call back to the corpse, give back an item, make a game master, mute, freeze, send away, suspend, ban, history and notes |
| Player history | How many played over the last day, week, month, quarter or year, how many different people, and at which hours |
| Rights | Who may do more than play on the shown server: the [game master](game-masters.md) rank of each character, and the debug tools and world settings of each account. An account appears once it has been on that server |
| Accounts | Everybody, with their characters on the shown server. New passwords and bans for all servers, debug tools, and the same measures for this server |
| World settings | [Expansions](expansions.md), server password, experience rate, [respawn times](respawn-times.md), health and mana regeneration, [player killing](player-killing.md), private raids, zones, weather |
| Petitions and GMs, Cheating | As on the server's [settings page](../hosting.md) |
| Backups | Back up now, go back to a backup with the whole world or one character, reset the world |
| Releases | What is new on GitHub, one button that makes the setup file for the players and updates the server to the same version, the text of what is new, run an earlier version. See [releases](releases.md) |
| Command line | The server's log and every command |
| All servers | Every server with its state and cost, making a new one, removing one, and bringing a removed one back |

**Waiting.** Restart, close, going back and reset can warn the players up to 30 minutes ahead. The countdown can be called off. With nobody online it is skipped.

**Going back.** Characters, guilds, raid waits, petitions and reports become what they were. Accounts made since are gone. Settings, passwords, bans and the game masters' log stay as they are now. A backup of the present is made first.

**One character** can go back while the server runs, also one that was deleted. What it has given to others since then exists twice, because the others keep it.

**Reset** deletes all characters, guilds and what belongs to them, or all accounts too. It asks for the word RESET and makes a backup first.

**Releases.** The panel takes what is on GitHub's `main`, never what lies in the folder. The page says when players need the new setup to join.

## How it reaches the server

The machine has no door for this. The panel gives Amazon a signed order (Systems Manager), and Amazon's program on the machine runs `eq-control` (`tools/hosting/eq-control.py`) with one word from a fixed list and its data in base64. There is no way to pass a shell command.

- `eq-panel` may give that order to machines with the tag `eq=server`, turn them on and off, ask `eq-servers` for a new or removed server, put builds under `panel-builds/`, and read the credit. It cannot open ports, read the storage or rent anything by itself. It can read the results of other orders of the last 30 days, because Amazon has no finer right for that.
- Of a build from the panel only the game is used, which runs as a user without rights, for the server and for the common login. The login's user can read the key that signs tickets, so whoever has the panel's key could get at that too. The service, the firewall and `eq-control` come only with `server.sh deploy`.
- Whatever `eq-control` does with the game's files, it does as the game's user.
- The page listens on this computer only, and only the window that `panel.cmd` opened has the word for it.
- Amazon keeps orders and answers for 30 days in the account. So [private tells](game-masters.md#private-tells) cannot be opened here, only in the game. New passwords for players are in that history too, so players should change them.

`tools/hosting/panel-access.sh` makes the order and the user, from a cloud session. Nobody but the host makes the key.

## Updating the panel itself

This has nothing to do with the page Releases, and never touches the game server. While the window is open, the panel looks on GitHub every 20 minutes. When something about the panel has changed, a button **Panel update available** appears at the bottom left. It downloads and builds the new panel, and the same window goes on with it after about half a minute. If the new one cannot be built or started, the old one stays.

The new panel lies in `%LOCALAPPDATA%\CampCheck\panel`, not in the project folder, which is only read. So unfinished work there cannot be lost. `panel.cmd` uses that copy until the project folder has caught up, as `play.cmd` does, and then deletes it. Until then, changes to the panel in the project folder do not show. `parts.txt` lists what the panel is made of: a file that it needs from elsewhere has to be added there. The code is `Self.cs`.

## Several servers

With more than one server, the name at the top of the panel becomes a list. Everything in the panel is about the server that is chosen there. The page sends the server's id with each order, and the panel refuses an order for another one, so a second window or a slow click never reaches the wrong server. A question that is still open closes when the server changes.

| | What happens | What it still costs |
| --- | --- | --- |
| Close | The game saves and ends, the machine stays on | The same |
| Turn the machine off | The machine turns off too | About $6 a month for disk and address |
| Remove for good | A last backup is kept, then machine, disk and address are deleted | Nothing |

**Who sees a server.** All servers says for each one whether everybody sees it in the game's list or only chosen accounts, and changes both. The list belongs to the [common login](login-server.md), which `login` in `eq-control.py` reaches on the machine that has it. While the panel is open, it keeps that list as the servers are: a new server comes in, hidden at first, a new name or address goes along, and a removed server goes. An entry that is not one of these servers, such as one at somebody's home, is left alone. "Ban from all servers" also sends the player away wherever they play.

The machine with the login cannot be removed, and before it is turned off the panel says that nobody can log in anywhere.

New and removed servers come from the function `eq-servers` at Amazon ([hosted server](hosted-server.md)). It keeps the limits itself: three servers, one size, and no removal without a last backup. So a stolen panel key cannot rent more than that. Where the function does not answer, the panel still runs the servers that there are. Each server's backups go to `backups/<id>/`.

## Player history

While the server is open, it writes the most and the average number of players to `playercounts.csv` in its folder every five minutes, and once an hour a scrambled mark for each account that played. The marks tell people apart and name nobody. Test players do not count. Lines stay for 800 days, and survive going back and a reset. Time in which the server was closed is a gap in the chart, not a zero. Days are those of the computer that the panel runs on. The code is `GameServer.Counts.cs`, and `history` in `eq-control.py`.

## When it needs a bigger machine

While the server is open, it writes a line to `serverload.csv` every five minutes: memory, swap, processor, time that Amazon took away, milliseconds for a round, rounds a second, zones in use and players. `strain` in `eq-control.py` judges the last seven days, and the page Server says "Time for a bigger machine" when one of these happened:

| | |
| --- | --- |
| Memory | More than 85% in use over five minutes, or above 70% while the swap grew by more than 32 MB |
| Processor | A round took more than half of its 33 ms, or fewer than 25 rounds a second were made, over ten minutes. All zones share one thread, which the load of the whole machine hides |
| Allowance | More than a T machine may use for good (20% of a t3.small) on average over three hours, or Amazon took away more than 10% over ten minutes |

The advice stays for seven days, or until the machine has another size. The number of zones is only shown: one takes 10 to 200 MB. `eq-watch.timer` sends the result to Amazon every five minutes (`EverQuest`/`NeedsBigger`, 0 or 1), and the alarm `eq-server-needs-bigger` mails the host, so it also arrives while the panel is closed. The code is `GameServer.Strain.cs`. A server on Windows writes no such file, because the advice is for the hosted one.

## Backups

`eq-backup.timer` runs `eq-control hourly`. The machine keeps all of two days and the last of each day for 30 days in `/srv/eq/backups`, and a copy of each goes to the storage. The zones (`world`), patrol routes (`routes`) and shared tells are never in them.

## In the code

`tools/CampCheck.Panel`: `Desk` asks the server every 4 seconds while somebody looks, `Machine` gives the orders and `Fleet` knows all servers, `Builder` makes releases, `Shelf` keeps them, `panel.html` is the page. World settings, petitions and cheating are the server's own `HostPage.html`. On the server, `GameServer.Panel.cs` answers `/panel` (players, accounts) and `/command`. A host command must answer with `Print`, not `GD.Print`, or the panel does not show it.

A new action on the server needs a verb in `eq-control.py`, in `Desk.Verbs` and in `panel-access.sh`.

## Checks

`CAMP_CHECK_EXPANSIONS_ONLY=1` has the requests. `EQ_PANEL_LOCAL="script|folder"` lets the panel use an `eq-control` on the same computer, with `EQ_ROOT` and `EQ_RUN` for its folders and stand-ins for `systemctl`, `journalctl` and `systemd-run`.
