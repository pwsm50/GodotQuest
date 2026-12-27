# Host a server and play together

This guide is for somebody who has never done this. It has four parts: [set up the server](#1-set-up-the-server), [make the setup file](#2-make-the-setup-file), [install, join and play](#3-install-join-and-play), and [keep it running](#4-keep-it-running). If something does not work, see [when someone cannot connect](#when-someone-cannot-connect).

🔸 marks a step that nobody has tried yet on a real second computer. It is written from how the program works, so expect small surprises there.

**The idea.** One computer runs the server: a plain window with text, no game. It holds the world and the characters, so they are there whether the host plays or not. Everybody plays on their own computer and connects to it. A spare laptop is enough. With two zones in use the server took about 400 MB of memory and 6% of one processor core on a gaming laptop.

**Players install one file.** It has the game and everything it needs to run, about 70 MB, with the server's address already in it. It has none of EverQuest's files: on the first launch the player chooses the folder that has them.

## 1. Set up the server

### Install it 🔸

1. Run the setup file on the server computer, the same one that players get. It needs no administrator rights.
2. In the Start menu, choose **EverQuest Fan Game → Host a server**.
3. If Windows asks whether it may use the network, allow it, with **Private networks** ticked.
4. The window shows the **server code**, 20 letters and digits. Every new player needs it once.

Leave the window open. Closing it stops the server. From the project's own folder, `server.cmd` starts the same server.

### Give the server its zones

The server needs to know the ground, walls and water of every zone. Without these files players still see each other, but everybody fights creatures of their own.

- **The server computer also has the game's files:** start **Prepare zones for the server** in the folder `host` of the game. The first time takes about ten minutes. 🔸
- **They are on another computer:** start it there. At the end, copy the folder `world` from `%APPDATA%\Godot\app_userdata\Camp Check\server` to the same place on the server computer. It has 2.3 GB. From the project's own folder, `server-files.cmd` does the same and opens the folder. 🔸

Then type `stop` in the server window and start it again. It says how many zones have shared creatures. It should be about 176. These files come from EverQuest. Do not put them on GitHub or anywhere public.

### Let players in from outside your home 🔸

Players at home need nothing more. For everybody else the router must pass UDP port **27960** on to the server computer.

1. Type `internet on` in the server window. The server asks the router to open the port, and says whether that worked and which address players use. `internet off` closes it again. It does so by itself when the server stops.
2. **If the router refuses**, open its settings page, look for *port forwarding*, and pass UDP port 27960 on to the server computer. Give that computer a fixed address there too.
3. **If the server says that your provider shares one address between several homes**, no setting on the router helps. Ask the provider for a public address of your own, or run the server on a small rented Windows computer.
4. A home address can change. A free name from [DuckDNS](https://www.duckdns.org) keeps pointing at it: make one there, then type `duckdns yourname your-token` in the server window. Players use `yourname.duckdns.org`.

What this exposes: anybody on the internet can send something to that one port. The connection is encrypted, an account needs the server code, and the server cuts off whoever does not log in. Nothing else on the computer is reachable through it.

### Choose the expansions 🔸

A new server has only the classic game open.

1. Type `settings` in the server window. A page opens in the browser of that computer.
2. Check the expansions you want. It works at once, also while people play.

[What each one opens](reference/expansions.md).

### Keep the laptop awake 🔸

- **Settings → System → Power**: never sleep while plugged in.
- **Control Panel → Power Options → Choose what closing the lid does**: do nothing while plugged in.
- Windows restarts by itself for updates and does not start the server again. After a restart, sign in and choose **Host a server** again.

## 2. Make the setup file

Do this on the computer that has the project.

1. Double-click `package.cmd`. The first time it downloads two free tools, about 1 GB, and it takes some minutes. 🔸
2. To put the server into it, run it once from PowerShell like this. It remembers both for the next time, outside the project:

   ```powershell
   .\tools\package.ps1 -Address yourname.duckdns.org -Code ABCDEFGHJKLMNPQRSTUV -ServerName "Our server"
   ```

3. The file `EverQuest-Setup-<date>.exe` is in the folder `dist`. Hand it out yourself. Anybody who has it also has the address and the code.

[Packaging](reference/packaging.md) explains what is in it.

## 3. Install, join and play

**What a player needs:** Windows 10 or 11 (64-bit), a graphics card with Vulkan, and about 12 GB of free space.

1. Run the setup file. Windows may say *Windows protected your PC*, because the file has no paid signature. Press **More info → Run anyway**. 🔸
2. The game starts and asks for its folder. Press **Choose Folder**. It takes either of these:
   - **An EverQuest installation**, or a folder with several of them side by side. The game reads from it what it needs, once, which takes from ten minutes to an hour. It changes nothing there. Keep the folder: sounds, music and doors are read from it each time. 🔸
   - **Files that are ready for this game.** These are used at once.

   The window lists what it found and what is missing. EverQuest Legends has the zones up to Kunark. Velious, Luclin and the Planes of Power come from the older client. **Game Files** on the first screen changes the folder later.
3. The login page opens with the server filled in. Choose an account name and a password, and press **Create Account**. Without a server in the setup, press **Change Server** and enter the address and the code.
4. Make a character and enter the world. It lives on this server only.

At home, a router may not let you use your own outside address. Then use the address that `ipconfig` shows on the server computer, such as `192.168.1.20`.

After that, choose the server in the list, enter the password and press **Log In**. **This computer** in the same list leads back to your private world and the characters there. Everybody needs an account of their own. Two people cannot play on one account at the same time.

The first things to try: `/who` shows who is there, `/tell name hello` reaches them anywhere, and `/invite name` makes a group. [Online play](reference/online.md) explains groups, trading, loot and corpses.

## 4. Keep it running

### Commands

Type these in the server window:

| Command | What it does |
| --- | --- |
| `who` | Who is playing, and where |
| `say We restart in 5 minutes` | Tells everybody something |
| `stop` | Saves everything and ends the server |
| `code`, `newcode` | Shows the server code, or makes a new one. Accounts keep working |
| `accounts` | Lists accounts and their characters |
| `password name newpassword` | For somebody who forgot theirs |
| `kick name` | Sends a player away |
| `zones` | The zones in use |
| `settings` | Opens the page with the checkboxes for the expansions |
| `expansions kunark` | The same without the page. `expansions` alone shows what is open |
| `internet on`, `internet off` | Opens or closes the port on the router |
| `duckdns name token` | Keeps a DuckDNS name pointing at this server |
| `help` | All of these |

Always end the server with `stop`. If the laptop loses power, players lose at most the last 15 seconds, and the creatures at most the last 2 minutes.

### Updates

Make a new setup file and hand it out. It installs over the old one, and keeps characters, settings and prepared files. The host types `stop`, runs it, and starts the server again. After an update that changes online play, server and players must all have the new one. If somebody forgets, the game says whether the game or the server is too old.

On a computer with the project, `server.cmd` and `play.cmd` fetch the latest version each time they start.

Prepare the zones for the server again only when the [changelog](../CHANGELOG.md) says that zones are read again.

### Backups 🔸

Everything is in `%APPDATA%\Godot\app_userdata\Camp Check\server`. Type `stop`, then paste this in PowerShell on the server computer. It makes a small file with the date in your Documents, without the big `world` folder:

```powershell
Compress-Archive (Get-ChildItem "$env:APPDATA\Godot\app_userdata\Camp Check\server" -Exclude world) "$HOME\Documents\eq-server-$(Get-Date -Format yyyy-MM-dd-HHmm).zip"
```

Copy that file to another computer or a USB stick now and then, and always before you change something. Keep it private: it holds the server's key and the accounts.

- **To go back:** type `stop`, delete everything in the server folder except `world`, unzip the backup into it, and start the server.
- **To move to another computer:** set that one up with part 1, start and stop the server there once, then do the same.
- **Only one character is broken:** the folder `characters` has a `.bak` file next to each character, from the save before. Stop the server, rename the broken file, and take `.bak` off the end of the other one.

## When someone cannot connect

Look at what the game says:

| Message | What to do |
| --- | --- |
| The server does not answer | See the list below |
| No computer called … was found | The address has a typing mistake |
| Enter the server code | It is the first visit from this computer. The host types `code` |
| The server code does not belong to this server | The address leads to another server, or the code is an old one |
| The server code is not right | The host may have made a new one. Ask for it |
| The account name or password is not right | The host types `password name newpassword` |
| This game is older than the server | Install the newest setup file |
| The server is older than this game | The host types `stop`, installs the newest setup file and starts the server |
| The server is full | It takes 12 players. `MaxPlayers` in `server.json` changes that, while the server is stopped |

**The server does not answer.** Go through these in order:

1. Is the server window open on the server computer, without an error at its end?
2. Is the laptop awake and on the network? Its address at home can change after a restart. Check with `ipconfig`.
3. Can a game on the server computer itself, or on another one at home, connect? If yes, the server is fine and the network between is not.
4. **At home:** Windows may be blocking it. Open **Windows Security → Firewall & network protection → Allow an app through firewall**, and look for EverQuest (or Godot, when it runs from the project). **Private** must be ticked. The home network must also be set to **Private network** in **Settings → Network & internet**. The game uses UDP port 27960.
5. **Away from home:** type `internet on` again and read what the server says. Compare the address it names with what the DuckDNS name points to. Try from a phone's hotspot, not from the home network.

If the connection works but **creatures are not shared**, the server has no files for that zone. Its window names the zone. Do [Give the server its zones](#give-the-server-its-zones) again.
