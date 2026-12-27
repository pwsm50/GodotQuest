# Online play

What works now is step 1 of [the plan](../online-play.md): players on one server see each other move, change zones and talk. **Creatures, corpses, doors and groups are not shared yet.** Each player still fights their own copy of the zone.

## Every server is its own world

A server makes the characters that play on it, and they never leave it. It has an id of its own (`World` in `server.json`), and each of its characters carries it (`CharacterSave.World`).

- The server takes a new character only at level 1 with starting gear, and only with its own id.
- The game shows only characters of the world it is on, even if somebody copies a file into the folder.
- **This computer** in the server list is the private world of that computer. Characters without an id belong to it, which is every character made before online play.
- Servers know nothing about each other. Accounts, names and zones are separate.

## Set up the server

The server computer needs Windows, but no graphics card and no EverQuest files.

1. Install [Git for Windows](https://git-scm.com/download/win), the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and [Godot 4.8 .NET](https://godotengine.org/download/archive/4.8-stable/). Unzip Godot in `C:\Tools` or Downloads.
2. Get the project with `git clone https://github.com/pwsm50/GodotQuest.git`. Git asks for a GitHub login if the repository is private.
3. Start `server.cmd`. It gets the latest version from GitHub, builds it and opens the server.
4. If Windows asks about the firewall, allow Godot on private networks.
5. Note the **server code** in the window. Each new player needs it once.

Type `stop` to end the server, and `help` for the other commands: `who`, `code`, `newcode`, `accounts`, `password`, `kick` and `say`. Closing the window loses nothing that the server has received, but players then get no last save. Games save every 15 seconds.

Set Windows to stay awake with the lid closed: Settings → System → Power.

## Play from outside with Tailscale

[Tailscale](https://tailscale.com/download) puts chosen computers in a private network. Nothing is opened on the router.

1. Install it on the server and sign in. Do the same on each player's computer.
2. Every person can have their own login. The host invites them on the Tailscale website, or shares only the server computer with them. The free plan covered 6 users when this was written.
3. On the server, right-click the Tailscale icon near the clock for its address. It begins with `100.`. Players enter that as the server address, at home as well.

If players at home cannot connect, use the address that `ipconfig` shows on the server, such as `192.168.1.20`.

## Join

A player's computer needs the game as usual, with its own EverQuest files. Start `play.cmd`, choose **Change Server** at character select, enter address, account name, password and server code, and press **Create Account**. After that, **Log In** needs only the password. **This computer** in the same list leads back to the private world.

Game and server must be the same online version. If they are not, the game says which one to restart.

## Files of the server

They are in `%APPDATA%\Godot\app_userdata\Camp Check\server`, or where `--server-data` points. The server shows the folder when it starts. Back up the whole folder.

| File | Content |
| --- | --- |
| `server.json` | Name, port, most players, world id and the secret part of the server code. Change it while the server is stopped. |
| `accounts.json` | Accounts with salted password hashes, and which characters are theirs |
| `characters` | One file per character, with a `.bak` of the one before |
| `server.key`, `server.crt` | What the server proves itself with. Keep the key to yourself. |

A player's computer keeps `online.json` (addresses, account names and certificates, no passwords) and the folder `online` (zones as last seen on each server).

## How it works

- `Wire.cs` has the messages and their limits. Raise `Wire.Protocol` with every change to them.
- `GameServer.cs` is the server, `ServerStore.cs` its files, `OnlineClient.cs` the game's side of the connection.
- `CampCheckApp.Online.cs` logs in and out. While online, characters are saved through `OnlineClient.Writer`, and `WorldSave.OnlineFolder` moves the zones away from the private world.
- `GameplaySession.Online.cs` shows the other players and sends where the player is, ten times a second. Others are shown 0.2 seconds late, so their steps are smooth.
- The first visit fetches the certificate over a connection that proves nothing, compares it with the server code, and only then connects again and sends the password.
- The time of day follows the server's clock.

## Checks

`CAMP_CHECK_ONLINE_ONLY=1` with `--self-test` starts a server of its own and plays through all of the above with a second player, in temporary folders. `CAMP_CHECK_ONLINE_PICTURES=1` also saves pictures.
