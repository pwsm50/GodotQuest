# Host a server and play together

This guide is for somebody who has never done this. It has four parts: [set up the server](#1-set-up-the-server), [get a player's computer ready](#2-get-a-players-computer-ready), [join and play](#3-join-and-play), and [keep it running](#4-keep-it-running). If something does not work, see [when someone cannot connect](#when-someone-cannot-connect).

🔸 marks a step that nobody has tried yet on a real second computer. It is written from how the program and the tools work, so expect small surprises there. Everything else was tried on one Windows PC, with the server and two games running side by side.

**The idea.** One computer runs the server: a plain window with text, no game. It holds the world and the characters, so they are there whether the host plays or not. Everybody plays on their own computer and connects to it. A spare laptop is enough. With two zones in use the server took about 400 MB of memory and 6% of one processor core on a gaming laptop.

**What you need**

| | Server computer | Each player's computer |
| --- | --- | --- |
| Windows 10 or 11, 64-bit | yes | yes |
| Graphics card | no | yes, one that supports Vulkan |
| EverQuest files | no, only the [zone files](#give-the-server-its-zones) (2.3 GB) | yes, see [part 2](#2-get-a-players-computer-ready) |
| Git, .NET 10 SDK, Godot 4.8 .NET | yes | yes |
| Access to the project on GitHub | yes | yes |

## 1. Set up the server

Do this once, on the server computer. Allow an hour, most of it downloads and copying.

### Install the tools 🔸

1. Install [Git for Windows](https://git-scm.com/download/win). Keep every answer that the installer suggests.
2. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Take **SDK**, not Runtime, and **x64**.
3. Download [Godot 4.8 .NET](https://godotengine.org/download/archive/4.8-stable/) for Windows, the one with **.NET** in its name. Make a folder `C:\Godot` and unzip it there. There is nothing to install.

### Get the program 🔸

1. Open the Start menu, type `powershell` and press Enter.
2. Type these two lines, with Enter after each:

   ```powershell
   cd C:\
   git clone https://github.com/pwsm50/GodotQuest.git
   ```

3. The project is private, so a window asks you to sign in to GitHub. Use an account that may see it: the owner's, or one that the owner has invited on GitHub under **Settings → Collaborators**.

You now have the folder `C:\GodotQuest`.

### Start it

1. Double-click `server.cmd` in `C:\GodotQuest`. It fetches the latest version, builds it and starts the server. The first time takes some minutes.
2. If Windows asks whether Godot may use the network, tick **Private networks** and allow it. 🔸
3. The window shows the **server code**, 20 letters and digits. Write it down. Every new player needs it once.

Leave the window open. Closing it stops the server.

### Give the server its zones

The server needs to know the ground, walls and water of every zone. A computer that already plays the game can give it that. Without these files players still see each other, but everybody fights creatures of their own.

1. On the computer with the game, double-click `server-files.cmd`. The first time takes about ten minutes. At the end it opens a folder that contains the folder `world`.
2. Copy `world` to the server computer, with a USB stick or over the home network. 🔸
3. On the server computer, press **Windows+R**, type `%APPDATA%\Godot\app_userdata\Camp Check\server` and press Enter. Put `world` in there.
4. Type `stop` in the server window, then start `server.cmd` again. It says how many zones have shared creatures. It should be about 176.

These files come from EverQuest. Do not put them on GitHub or anywhere public.

### Keep the laptop awake 🔸

- **Settings → System → Power**: never sleep while plugged in.
- **Control Panel → Power Options → Choose what closing the lid does**: do nothing while plugged in.
- Windows restarts by itself for updates and does not start the server again. After a restart, sign in and start `server.cmd`.

## 2. Get a player's computer ready

**There is no installer yet.** Today a second computer needs the same tools as the host, and the pictures, models and sounds of EverQuest, which are never part of the project.

1. Do [Install the tools](#install-the-tools-) and [Get the program](#get-the-program-) from part 1. 🔸
2. Get the EverQuest files in one of two ways. 🔸
   - **Another computer in your home already plays the game.** Copy these from it to exactly the same places:

     | Folder | What it gives | Size |
     | --- | --- | --- |
     | `%APPDATA%\CampCheck\eq-assets` | Zones, creatures, items and icons | 9.4 GB |
     | The EverQuest Legends folder, usually `C:\Users\Public\Daybreak Game Company\Installed Games\EverQuest Legends` | Sounds, music, doors | 7.2 GB |
     | `C:\TAKPv22`, if it is there | More sounds, music and doors | 2.4 GB |

     Without the last two the game runs, but without sound and with doors missing. The first folder has over 140,000 small files, so it copies much faster as one zip file. Do not copy `%APPDATA%\CampCheck\godot-cache`: the game makes it again, and a copy would lack textures.
   - **You have your own EverQuest installation.** The [extractor](reference/eq-extractor.md) writes `eq-assets` from it. Nobody has yet done that from nothing on a new computer, and player models may be missing. Take the first way if you can.
3. Double-click `play.cmd`. The first start builds the game and prepares the first zone. Each other zone is prepared on its first visit.

## 3. Join and play

### In the same home 🔸

1. The host finds the server's address: on the server computer, open PowerShell and type `ipconfig`. It is the **IPv4 Address**, and looks like `192.168.1.20`.
2. The player starts `play.cmd`. On the first screen, press **Change Server**.
3. Enter the address, an account name and a password of your choice, and the server code. Press **Create Account**.
4. Make a character and enter the world. It lives on this server only.

After that, choose the server in the list, enter the password and press **Log In**. **This computer** in the same list leads back to your private world and the characters there.

Everybody needs an account of their own. Two people cannot play on one account at the same time.

The first things to try: `/who` shows who is there, `/tell name hello` reaches them anywhere, and `/invite name` makes a group. [Online play](reference/online.md) explains groups, trading, loot and corpses.

### Away from home, with Tailscale 🔸

[Tailscale](https://tailscale.com/download) is a free private network between chosen computers. Nothing on the router changes, and strangers cannot reach the server. Its free plan covers 6 people and any number of their computers, as of December 2026.

**On the server computer**

1. Install Tailscale and sign in. The first sign-in makes your private network.
2. Right-click the Tailscale icon near the clock, then **Preferences → Run unattended**, so that it also works before anybody has signed in to Windows.
3. On the [Machines page](https://login.tailscale.com/admin/machines), open the **…** menu of the server and choose **Disable key expiry**. Otherwise Tailscale asks for a new sign-in after 180 days, and until then nobody can connect.
4. The same page shows the server's address. It begins with `100.`.

**For your own laptop when you travel:** install Tailscale there and sign in with the same account.

**For somebody else:** open the **…** menu of the server on the Machines page, choose **Share**, and send them the link. They install Tailscale, sign in with an account of their own and open the link. They can then reach the server and none of your other computers.

**In the game** use the `100.` address instead of the `192.168.` one. It works at home too, so players who travel can use it always. If a shared player cannot connect with it, they look up the server's address in their own Tailscale window, because it can differ there.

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
| `help` | All of these |

Always end the server with `stop`. If the laptop loses power, players lose at most the last 15 seconds, and the creatures at most the last 2 minutes.

### Updates

`server.cmd` and `play.cmd` fetch the latest version each time they start. After an update that changes online play, server and players must all have the new one. The easy rule: **when there is news, the host types `stop` and starts `server.cmd` again, and everybody restarts the game with `play.cmd`.** If somebody forgets, the game says whether the game or the server is too old.

Run `server-files.cmd` again and copy `world` only when the [changelog](../CHANGELOG.md) says that zones are read again.

### Backups 🔸

Everything is in `%APPDATA%\Godot\app_userdata\Camp Check\server`. Type `stop`, then paste this in PowerShell on the server computer. It makes a small file with the date in your Documents, without the big `world` folder:

```powershell
Compress-Archive (Get-ChildItem "$env:APPDATA\Godot\app_userdata\Camp Check\server" -Exclude world) "$HOME\Documents\eq-server-$(Get-Date -Format yyyy-MM-dd-HHmm).zip"
```

Copy that file to another computer or a USB stick now and then, and always before you change something. Keep it private: it holds the server's key and the accounts.

- **To go back:** type `stop`, delete everything in the server folder except `world`, unzip the backup into it, and start `server.cmd`.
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
| This game is older than the server | Close the game and start it with `play.cmd` |
| The server is older than this game | The host types `stop` and starts `server.cmd` |
| The server is full | It takes 12 players. `MaxPlayers` in `server.json` changes that, while the server is stopped |

**The server does not answer.** Go through these in order:

1. Is the server window open on the server computer, without an error at its end?
2. Is the laptop awake and on the network? Its address at home can change after a restart. Check with `ipconfig`, or use the Tailscale address, which stays.
3. Can a game on the server computer itself, or on another one at home, connect? If yes, the server is fine and the network between is not.
4. **At home:** Windows may be blocking it. Open **Windows Security → Firewall & network protection → Allow an app through firewall**, and look for Godot. **Private** must be ticked. The home network must also be set to **Private network** in **Settings → Network & internet**. The game uses UDP port 27960.
5. **Away from home:** is Tailscale connected on both computers? On the player's computer, type `tailscale ping` and the server's address in PowerShell. If that gets no answer, the problem is Tailscale: check that the share was accepted and that the server's key has not expired. If it answers but the game does not connect, allow Godot on **Public** networks too, because Windows may treat Tailscale as one.

If the connection works but **creatures are not shared**, the server has no files for that zone. Its window names the zone. Do [Give the server its zones](#give-the-server-its-zones) again.
