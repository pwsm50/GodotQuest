# Online play

What works now are steps 1 to 4 of [the plan](../online-play.md): players on one server see each other move, change zones and talk, and they see and fight the same creatures. That needs the [zone files](#give-the-server-the-zones) on the server. In a zone the server has no files for, each player fights their own copy.

Doors, levers and lifts, the time of day and the weather are the same for everyone too.

Everyone sees corpses with something on them, and the corpses of players. A creature's corpse whose loot is not free disappears for the others when its owner leaves the zone, and comes back with them. A player's corpse stays until the server stops, and comes back when its owner is online again.

**Not shared yet:** pets, which only their owner sees fight.

## Fighting together

- A creature attacks whoever it hates most, and everyone sees whom it hits.
- Everyone who hurt it shares the experience. The loot goes to whoever did the most damage. If they leave it lying for 3 minutes while somebody else is in the zone, it becomes free for all: everyone finds it in the loot window (`/loot`), and the first to take something gets the whole corpse. The 3 minutes are an estimate.
- Whether a creature attacks on sight depends on each player's own level and faction.
- Quests run on the server. Whoever talks or trades gets the answer window, the reward and the faction changes, and others nearby hear the talk. Creatures that a quest calls are there for everyone.
- Something lying on the ground is there once. The first to reach for it gets it.
- A creature lets go when its foe dies, feigns death, leaves the zone or logs out.
- Test players (`/bot`, `/summongroup`, `/summonraid`) do not work in shared zones.

## Groups, raids and help

- Click a player and use the menu of the target frame, or type `/invite name`. They get the Join/Deny window and have a minute to answer. A name works in every zone.
- `/kick`, `/leave`, `/groupleader`, `/raidinvite`, `/raidkick`, `/raidloot` and `/raiddisband` work as with test players. A raid takes a whole group when its leader accepts. A server has one raid at a time, of up to 24.
- The group lasts when somebody changes zones. The window then shows their zone. Logging out leaves the group.
- `/g` and `/raid` reach the group and the raid in every zone.
- Whoever is in the group and within 100 m of a kill shares its experience. The loot goes to the group that did the most damage, and in it to whoever did the most. In a raid the loot rule decides instead.
- Target a player to heal or strengthen them. Group spells and songs reach the group in the same zone. Anybody can be helped, as in EverQuest.

## Trading

- Click a player and choose Trade in the menu of the target frame, type `/trade`, or pick up an item and click the player with it. They must be within 10 m.
- Up to eight things and money. A bag goes with everything in it. No Drop items stay.
- It is done when both have accepted what lies there. Any change means that both have to accept again.
- Closing the window, walking away, logging out or dying ends the trade, and everybody keeps what they had.

## Corpses of players

- A resurrection cast near another player's corpse asks its owner, in whatever zone they are. **Return** brings them back to the corpse. They have a minute to answer, and somebody who has just died waits at the corpse while the question is open.
- `/corpse` near another player's corpse drags it to your feet. That works in the same group or raid, or after its owner typed `/consent` and your name. The leave lasts until the owner logs out.
- The owner has to be online for both. Only the owner can take what is on a corpse.

## Every server is its own world

A server makes the characters that play on it, and they never leave it. It has an id of its own (`World` in `server.json`), and each of its characters carries it (`CharacterSave.World`).

- The server takes a new character only at level 1 with starting gear, and only with its own id.
- The game shows only characters of the world it is on, even if somebody copies a file into the folder.
- **This computer** in the server list is the private world of that computer. Characters without an id belong to it, which is every character made before online play.
- Servers know nothing about each other. Accounts, names and zones are separate.

## Set up the server

The server computer needs Windows, but no graphics card and no EverQuest installation.

1. Install [Git for Windows](https://git-scm.com/download/win), the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and [Godot 4.8 .NET](https://godotengine.org/download/archive/4.8-stable/). Unzip Godot in `C:\Tools` or Downloads.
2. Get the project with `git clone https://github.com/pwsm50/GodotQuest.git`. Git asks for a GitHub login if the repository is private.
3. Start `server.cmd`. It gets the latest version from GitHub, builds it and opens the server.
4. If Windows asks about the firewall, allow Godot on private networks.
5. Note the **server code** in the window. Each new player needs it once.

Type `stop` to end the server, and `help` for the other commands: `who`, `zones`, `code`, `newcode`, `accounts`, `password`, `kick` and `say`. Closing the window loses nothing that the server has received, but players then get no last save. Games save every 15 seconds.

Set Windows to stay awake with the lid closed: Settings → System → Power.

## Give the server the zones

The server needs each zone's ground, walls and water, about 10 MB a zone. They come from the converted zones on a computer that plays the game. They must never go to GitHub.

1. On that computer, start `server-files.cmd`. It prepares every zone that the EverQuest extraction holds, through Planes of Power, also those you have never visited. That takes some minutes the first time. Then it opens a folder that contains the folder `world`.
2. Copy `world` to the server, over the home network or with a USB stick, into `%APPDATA%\Godot\app_userdata\Camp Check\server`.
3. Restart the server. It says how many zones have shared creatures.

Do it again when zones were added to the extraction, or when the changelog says that zones are read again. New creatures, spawns, loot and quests need no new files: the server gets them with its update from GitHub. If a zone has no files, players in it are told that its creatures are theirs alone, and the server's window names the zone. If the game also runs on the server computer, nothing needs copying: without a `world` folder the server uses the zones of that game.

A zone wakes when a player enters it and sleeps 5 minutes after the last one has left. Dead creatures come back on time while it sleeps. `zones` lists those awake.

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
| `zones` | The creatures of each zone as they were last, saved every 2 minutes and when the server stops |
| `world` | The zone files copied from a computer with the game |
| `server.key`, `server.crt` | What the server proves itself with. Keep the key to yourself. |

A player's computer keeps `online.json` (addresses, account names and certificates, no passwords) and the folder `online` (zones as last seen on each server).

## How it works

- `Wire.cs` has the messages and their limits. Raise `Wire.Protocol` with every change to them.
- `GameServer.cs` is the server, `ServerStore.cs` its files, `OnlineClient.cs` the game's side of the connection.
- `CampCheckApp.Online.cs` logs in and out. While online, characters are saved through `OnlineClient.Writer`, and `WorldSave.OnlineFolder` moves the zones away from the private world.
- `GameplaySession.Online.cs` shows the other players and sends where the player is, ten times a second. Others are shown 0.2 seconds late, so their steps are smooth.
- The first visit fetches the certificate over a connection that proves nothing, compares it with the server code, and only then connects again and sends the password.
- `GameServer.Zones.cs` wakes and stops zones. `SharedZone.cs` is one zone on the server: it compares every creature with what it last told, ten times a second, and sends the difference.
- `WorldSession.Server.cs` loads a zone without pictures. `GameplaySession.Server.cs` runs its creatures, with one `Fighter` for each player.
- `GameplaySession.Shared.cs` is the game's side: it shows the server's creatures and runs the swings and spells of those that are after its own player. `CombatEngine.Shared.cs` has what both need of combat.
- `GameplaySession.Bodies.cs` tells the server about corpses and free loot. What is on a corpse belongs to one game, or to the server once it is free, and never to two.
- `GameServer.Parties.cs` keeps groups, the raid and invitations with the same `PartyRoster` the game uses for test players. `GameplaySession.FarParties.cs` shows them in a game: `PartyRoster.Far` sends every change to the server, and `Mirror` takes over the answer.
- A spell on another player goes to their game (`IFarAid`), which works out what it does with its own `LandOnPlayer`.
- An offered item lies in `Inventory.Offer`, which is saved with the character and given back when it loads. `GameServer.Trades.cs` only passes offers on. It counts their changes, so that nobody accepts an offer they have not seen.
- `GameServer.Graves.cs` knows where every player's corpses lie, from what their games tell it. What is on them never leaves the owner's game. A corpse that its owner is called to keeps the spell (`PlayerCorpse.CalledWith`) until they arrive in its zone.
- `DoorBook.cs` knows which doors are open. The private world and the server use the same class. Online, a game asks the server to move a door and shows what it answers.
- `ServerFiles.cs` gathers the zone files (`--server-files <folder>`).
- The time of day follows the server's clock.

## Checks

`CAMP_CHECK_ONLINE_ONLY=1` with `--self-test` starts a server of its own and plays through all of the above with a second player, in temporary folders. `CAMP_CHECK_ONLINE_PICTURES=1` also saves pictures.
