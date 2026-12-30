# Host a server and play together

This guide is for somebody who has never done this. It has four parts: [set up the server](#1-set-up-the-server), [make the setup file](#2-make-the-setup-file), [install, join and play](#3-install-join-and-play), and [keep it running](#4-keep-it-running). If something does not work, see [when someone cannot connect](#when-someone-cannot-connect).

🔸 marks a step that nobody has tried yet on a real second computer. It is written from how the program works, so expect small surprises there.

**The idea.** One computer runs the server: a plain window with text, no game. It holds the world and the characters, so they are there whether the host plays or not. Everybody plays on their own computer and connects to it. A spare laptop is enough. With two zones in use the server took about 400 MB of memory and 6% of one processor core on a gaming laptop.

**Players install one file.** It has the game and everything it needs to run, about 70 MB, with the server's address already in it. It has none of EverQuest's files: on the first launch the player chooses the folder that has them.

## 1. Set up the server

One file to install and one to double-click. 🔸

1. Run the setup file on the server computer, the same one that players get.
2. In the Start menu, choose **EverQuest Fan Game → Host a server**.
3. Answer four questions: the server's name, whether anybody plays from outside your home, whether the server starts when you sign in, and whether it keeps running with the lid closed.
4. Allow it when Windows asks for permission. That is for the firewall and the lid.
5. If the computer has none of the game's files yet, a window asks for a folder. Choose an EverQuest installation, prepared files, or a `world` folder (below).

The rest happens by itself. The server needs no password: whoever has its address can make an account and play. To let in only people you know, see [ask for a password](#ask-for-a-password). Leave the window open: closing it stops the server.

**Host a server** always starts the server, also the next time. It asks again only when you type `setup` in the server window. It also does this without being told:

- prepares the zones, and prepares them again after an update
- opens the port on the router, and keeps the DuckDNS name up to date
- keeps the computer from going to sleep
- makes a backup every day, and keeps the last seven
- starts the server again if it crashes

**A laptop without EverQuest** only needs the ground of the zones, 2.3 GB instead of about 19. On the computer that has the project and the game's files, double-click `server-files.cmd`. It opens a folder with `world` in it. Copy `world` to a USB stick and choose it in step 5. These files come from EverQuest, so do not put them on GitHub or anywhere public. When an update changes the zones, the server window says so at the start. Then make and copy `world` again. A computer with the game's files of its own does this by itself.

### What no script can do 🔸

| You do this yourself | When |
| --- | --- |
| Make a free name at [DuckDNS](https://www.duckdns.org) and paste its name and token | Once, for players outside your home. The script opens the page |
| On the router, pass UDP port **27960** on to the server computer | Only if the server window says that the router refuses. Look for *port forwarding*, and give the computer a fixed address there |
| Ask your internet provider for a public address | Only if the server window says that your router's address cannot be reached from the internet. The other way is a small rented Windows computer |
| Press **More info → Run anyway** | When Windows warns about the setup file, which has no paid signature |
| Sign in to Windows | After it has restarted for its own updates. Then the server starts by itself |

What an open port exposes: anybody on the internet can send something to that one port. The connection is encrypted, and the server cuts off whoever does not log in. It ignores garbage, slows down guessing of passwords, and drops floods. It cannot stop somebody from filling your internet line itself; only your provider or hosting company can ([details](reference/server-attacks.md)). Anybody who finds the address can make an account, unless you [ask for a password](#ask-for-a-password). Nothing else on the computer is reachable through it.

### Ask for a password

A server has none until you set one. Type `serverpassword` and the password in the server window, such as `serverpassword blue crow`, or use the page that `settings` opens. New players then need it once, to make their account. Whoever has an account is not asked. `serverpassword off` takes it away again.

The number of players has no limit. When a server gets too slow for all of them, it needs a stronger computer, or a second server beside it. `load` shows how busy it is.

Without a password, strangers who find the address can make accounts too. What limits them:

- 6 new accounts a day from one internet address, and 50 a day in total. Your own home counts only toward the 50. The numbers are estimates.
- `ban`, which also stops new accounts from that address. With another address they can come back, and the server tells you when somebody looks like them.

Players still have a password of their own for their account.

### Choose the expansions 🔸

A new server has only the classic game open.

1. Type `settings` in the server window. A page opens in the browser of that computer.
2. Check the expansions you want. It works at once, also while people play.

[What each one opens](reference/expansions.md).

## 2. Make the setup file

Do this on the computer that has the project.

1. Double-click `package.cmd`. The first time it downloads two free tools, about 1.2 GB. 🔸
2. It asks for the address and the name of your server, and for its password if you have set one. It remembers them outside the project. With them, players do not have to type anything. Leave the address empty for a setup without a server.
3. A folder opens with `EverQuest-Setup-<date>.exe`. Hand it out yourself. Anybody who has it also has the address, and the password if there is one.

[Packaging](reference/packaging.md) explains what is in it.

## 3. Install, join and play

**What a player needs:** Windows 10 or 11 (64-bit), a graphics card with Vulkan, and about 12 GB of free space.

1. Run the setup file. Windows may say *Windows protected your PC*, because the file has no paid signature. Press **More info → Run anyway**. 🔸
2. The game starts and asks for its folder. Press **Choose Folder**. It takes either of these:
   - **An EverQuest installation**, or two: EverQuest Legends in the first field and Project Quarm in the second. They can be in different places. The game reads from it what it needs, once, which takes from ten minutes to an hour. It changes nothing there. Keep the folder: sounds, music and doors are read from it each time. 🔸
   - **Files that are ready for this game.** These are used at once.

   The window lists what it found and what is missing. EverQuest Legends has the zones up to Kunark. Velious, Luclin and the Planes of Power come from the older client. **Game Files** on the first screen changes the folder later.
3. The game starts with the login page. Choose an account name and a password, and press **Create Account**. Without a server in the setup, press **Change Server**, then **Another Server**, and enter the address. If the host has set a server password, the page asks for it.
4. Make a character and enter the world. It lives on this server only.

At home, a router may not let you use your own outside address. Then use the address that `ipconfig` shows on the server computer, such as `192.168.1.20`.

After that, choose the server in the list, enter the password and press **Log In**. **This computer** in the same list leads back to your private world and the characters there. Everybody needs an account of their own. Two people cannot play on one account at the same time. **Change Password** stands above the list of your characters.

The first things to try: `/who` shows who is there, `/tell name hello` reaches them anywhere, and `/invite name` makes a group. [Online play](reference/online.md) explains groups, trading, loot and corpses.

## 4. Keep it running

### Commands

Type these in the server window:

| Command | What it does |
| --- | --- |
| `who` | Who is playing, and where |
| `say We restart in 5 minutes` | Tells everybody something |
| `stop` | Saves everything and ends the server |
| `serverpassword words`, `serverpassword off` | Asks new players for this password, or for none. Alone it shows how it is |
| `accounts` | Lists accounts and their characters |
| `password name newpassword` | For somebody who forgot theirs |
| `kick name` | Sends a player away |
| `zones` | The zones in use |
| `weather`, `weather everfrost` | The [storm](reference/storms.md) that rages in the zones in use, or in that one, or when the next one comes |
| `load` | How busy the server is: memory, the longest pause, and what took the time |
| `settings` | Opens the page with the expansions, the server password, how fast health and mana come back, the rule for player killing, and the reports about cheating |
| `expansions kunark` | The same without the page. `expansions` alone shows what is open |
| `experience 200` | How much experience kills and quests give, from 10 to 10000 percent. 100 is the usual, and `experience` alone shows it |
| `respawn normal 50`, `respawn named 200` | How long creatures take to come back, from 5 to 1000 percent of the usual time. 50 is twice as fast. Raid bosses are left out. `respawn` alone shows both |
| `recovery mana 300`, `recovery mana combat 200`, `recovery health rest 500` | How fast players get health or mana back, from 100 (EverQuest's pace) to 10000 percent: always, in combat only, or out of combat only. `recovery` alone shows the rates, `recovery normal` sets all to 100. The page has them too |
| `debug name`, `debug name on`, `debug name off` | Gives an account, or whoever plays that character, the debug tools, or takes them back. Without `on` or `off` it changes over. `debug` alone lists who has them. Nobody else can use them on a server |
| `worldsettings name on`, `worldsettings name off` | Lets an account change the expansions, the experience rate, the respawn times and the regeneration rates from the game, or no longer. Alone it lists who may |
| `gm name`, `gm name guide`, `gm name senior`, `gm name off` | Makes a character a [game master](reference/game-masters.md), or ends it. `gms` lists them. The page has it too |
| `petitions`, `petitions 3` | What players ask for, and one petition in full. `petitions 3 reply text` or `close text` answers it. The page has it too |
| `gmlog` | What the game masters have done |
| `mute`, `freeze`, `suspend name 2d reason`, `warn` and others | [What a game master can do](reference/game-masters.md#commands) works here without the slash |
| `reports`, `reports 3` | What looks like cheating, and one report in full. `reports 3 dismiss`, `warn`, `kick`, `undo` or `ban` decides, see [cheating](reference/anti-cheat.md). The page has it too |
| `cheating off`, `cheating report` or `cheating prevent` | What the server does about cheating. A new server prevents what it can and reports the rest |
| `alerts name` | That player hears of reports in the game and can decide there with `/reports` |
| `killing off`, `killing choice` or `killing everyone` | Whom players can attack without a duel, see [player killing](reference/player-killing.md). The page has it too |
| `killing teams race`, `killing teams deity`, `killing teams off` | Teams, off by default. The page has it too |
| `killing items on`, `killing items off` | Whether the killer may take one item, off by default. The page has it too |
| `setup` | Stops the server, asks the four questions again and starts it |
| `greeting Welcome`, `greeting off` | What everybody reads who comes online |
| `servername name` | Another name for the server |
| `loginkey key`, `loginkey off` | Lets players in with their account of a [login server](reference/login-server.md) instead of one of this server. Alone it shows how it is |
| `backup` | Makes a backup now |
| `ban name reason` | Sends a player away for good. The name of the account or of a character; the reason may be left out |
| `block address`, `unblock address` | Lets nothing from an internet address in, or lets it in again. `block` alone lists them. The log shows the address of every failed login |
| `unban name`, `bans` | Lets them play again, or lists who is banned |
| `internet on`, `internet off` | Opens or closes the port on the router |
| `duckdns name token` | Keeps a DuckDNS name pointing at this server |
| `help` | All of these |

Always end the server with `stop`. If the laptop loses power, players lose at most the last 15 seconds, and the creatures at most the last 2 minutes. Items that were traded, sold or dropped are never lost or doubled, see [items and coins exist once](reference/duplication.md).

A ban also stops new accounts from the same internet address. From another one they can make a new account. The server then compares it with the banned ones and writes a report "May be a banned player" with what is alike, see [players who come back](reference/anti-cheat.md#banned-players-who-come-back). It turns nobody away for that. A server password that they do not know stops that. If they know it, set a new one after the ban: existing players keep playing and are not asked, but the next setup file has to have it.

### Updates

Make a new setup file with `package.cmd`, and run it on the server computer and on every player's. It installs over the old one, and keeps characters, settings and prepared files. A running server saves, stops, and starts again by itself when the setup is done. 🔸

After an update that changes online play, server and players must all have the new one. If somebody forgets, the game says whether the game or the server is too old.

On a computer with the project, `server.cmd` and `play.cmd` fetch the latest version each time they start. `server.cmd` is the same as **Host a server**.

### Backups 🔸

The server makes one when it starts and then every day, in the folder `backups` in `%APPDATA%\Godot\app_userdata\Camp Check\server`. Type `backup` for one right now. Copy one to another computer or a USB stick now and then: the seven on the laptop are lost with the laptop. Keep it private, because it holds the server's key and the accounts.

- **To go back:** type `stop`, delete everything in the server folder except `world` and `backups`, unzip the backup into it, and start the server.
- **To move to another computer:** set that one up with part 1, start and stop the server there once, then do the same.
- **Only one character is broken:** the folder `characters` has a `.bak` file next to each character, from the save before. Stop the server, rename the broken file, and take `.bak` off the end of the other one.

## When someone cannot connect

Look at what the game says:

| Message | What to do |
| --- | --- |
| The server does not answer | See the list below |
| No computer called … was found | The address has a typing mistake |
| New players need this server's password | The host has set one. The host types `serverpassword` to see it |
| The server password is not right | The host may have changed it. Ask for it |
| Another server answers at this address than before | Ask the host. If the server was set up anew, press **Log In Anyway**. If not, do not go on: the address may lead to somebody else's computer |
| Too many accounts were made from your address today | Wait a day, or restart the server |
| The account name or password is not right | The host types `password name newpassword`. The player can then choose their own with **Change Password** above their characters |
| This game is older than the server | Install the newest setup file |
| The server is older than this game | The host runs the newest setup file |

**The server does not answer.** Go through these in order:

1. Is the server window open on the server computer, without an error at its end?
2. Is the laptop awake and on the network? Its address at home can change after a restart. Check with `ipconfig`.
3. Can a game on the server computer itself, or on another one at home, connect? If yes, the server is fine and the network between is not.
4. **At home:** Windows may be blocking it. Open **Windows Security → Firewall & network protection → Allow an app through firewall**, and look for EverQuest (or Godot, when it runs from the project). **Private** must be ticked. The home network must also be set to **Private network** in **Settings → Network & internet**. The game uses UDP port 27960.
5. **Away from home:** type `internet on` again and read what the server says. Compare the address it names with what the DuckDNS name points to. Try from a phone's hotspot, not from the home network.

If the connection works but **creatures are not shared**, the server has no files for that zone. Its window names the zone. Type `setup` and choose a folder that has it.
