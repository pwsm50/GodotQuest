# Online play

What works now are steps 1 to 4 of [the plan](../online-play.md): players on one server see each other move, change zones and talk, and they see and fight the same creatures. That needs the [zone files](../hosting.md#1-set-up-the-server) on the server. In a zone the server has no files for, each player fights their own copy.

Doors, levers and lifts, the time of day and the weather are the same for everyone too.

Everyone sees corpses with something on them, and the corpses of players. A creature's corpse whose loot is not free disappears for the others when its owner leaves the zone, and comes back with them. A player's corpse stays until the server stops, and comes back when its owner is online again.

Everyone sees the [pets](pets.md) of all players walk and fight.

## Fighting together

- A creature attacks whoever it hates most, and everyone sees whom it hits.
- Everyone who hurt it shares the experience. The loot goes to whoever did the most damage. If they leave it lying for 3 minutes while somebody else is in the zone, it becomes free for all: everyone finds it in the loot window (`/loot` or a right-click on the corpse), and the first to take something gets the whole corpse. The 3 minutes are an estimate.
- A creature's mana belongs to the server. The game that casts for it and every game whose player drains it send `Msg.Drain`, and all hear what is left with its health (`CreatureVitals`).
- A creature's area spell reaches everyone who stands there. The game of the player it fights tells the others where the spell went off (`AreaCast`), and each game decides for its own player, test players and pets whether they are hit and whether they resist.
- A push (`Msg.Push`) is decided in the game of whoever strikes, and carried out by whoever moves the creature. With `/shield` the friend's game works out each blow and sends the warrior their half (`AidKind.ShieldBlow`).
- Whether a creature attacks on sight depends on each player's own level and faction.
- Quests run on the server. Whoever talks or trades gets the answer window, the reward and the faction changes, and others nearby hear the talk. Creatures that a quest calls are there for everyone.
- Several players can bring the items of one quest [together](quests.md#giving-and-multiquesting). Everyone sees what a creature holds.
- Something lying on the ground is there once. The first to reach for it gets it. This also goes for what players [drop](ground-items.md).
- A creature lets go when its foe dies, feigns death, leaves the zone or logs out.

## Groups, raids and help

- Click a player and use the menu of the target frame, or type `/invite name`. They get the Join/Deny window and have a minute to answer. A name works in every zone.
- `/kick`, `/leave`, `/groupleader`, `/raidinvite`, `/raidkick`, `/raidloot` and `/raiddisband` work as with test players. A raid takes a whole group when its leader accepts. A server can have several raids at once, each of up to 24. Nobody is in two.
- The group lasts when somebody changes zones. The window then shows their zone. Logging out leaves the group.
- `/g` and `/raid` reach the group and the raid in every zone.
- Whoever is in the group and within 100 m of a kill shares its experience. The loot goes to the group that did the most damage, and in it to whoever did the most. In a raid the loot rule decides instead.
- Target a player to heal or strengthen them. Group spells and songs reach the group in the same zone. Anybody can be helped, as in EverQuest.

## When the connection breaks off

- The world stands still behind a window, and the game tries again every few seconds for up to 3 minutes. **Log Out** stops that. No password is needed. The zone then loads again, with the player where they were.
- The server keeps the place in the group and raid for 4 minutes. The others read that somebody has lost the connection, and see "Disconnected" in the group window. The rest of the zone goes on without them: creatures let go, trades and duels end, and test players leave.
- It works too when the server starts again after a crash, but groups are gone then.
- What was changing hands at that moment is there [exactly once](duplication.md).
- Whoever is sent away, banned, or logs in on another computer is not brought back.
- A lost connection is noticed after 10 seconds to a minute.
- Whoever camps, logs out, quits or closes the window leaves the group and raid at once: the game says goodbye and waits up to a second for the answer (`OnlineClient.Close`).

## The list of servers

- Players log in once at the [login server](login-server.md) and pick a server by its name. The list shows how many play on each. Every server has its own characters.
- The game knows that login from `login.json`. Git leaves the folder it is in out, so no address gets into the repository. `package.cmd` puts it into the setup. In the project, without that file, the login page offers the servers of `eq-files/servers.txt`, with a line for each, `address = name`, and each has its own accounts.
- **Another Server** takes the address of a server without the common login. It and the private world (**This Computer**) are only in the game from the project folder, after `play.cmd -Private` ([why](packaging.md#what-only-the-project-has)).
- Each server says itself what it is called and how many play there, before anybody logs in.
- A server that has moved keeps its certificate. The game then takes the account name and the zones it has seen along to the new address.
- Code: `Scripts/Net/ServerList.cs`. Checks: `CAMP_CHECK_ONLINE_ONLY=servers` and `login`.

## Duels

- Target a player and choose **Duel** in the menu, or type `/duel`. They get a window and have a minute. `/duel` at your challenger accepts. You must be within 30 m of each other.
- Weapons, spells, effects and damage shields work on each other until the duel ends. Your armor and resistances count, and a riposte or dodge follows your class and level. Charm and calming spells do nothing.
- Nobody dies. A duel ends when one would fall: they keep one point of health, everything they wear, and no debt. In EverQuest the loser died. What the other cast is gone at the end.
- `/surrender` gives up. Going more than 100 m apart, changing zones or logging out ends it without a winner. If something else kills one of the two, the other has won.
- Players within 60 m read who begins and who wins. Outside a duel only [player killing](player-killing.md) lets players hurt each other, and only those who chose it.

## Invisible and hidden players

- Whoever is invisible, or hides, cannot be seen, clicked, found with `/target` or followed. That goes for their own group too. The group window still targets them, so that they can be healed.
- Whoever sees the invisible sees them all, with the name in parentheses. Spells that only hide from the undead or from animals change nothing for players.
- Each player sees their own test players at all times.
- Every game tells where its player is and whether they are veiled (`PlayerMove.Veiled`), and each game decides what its own player sees (`GameplaySession.Veil`). Like the rest, that trusts the games.

Sources: the [Project 1999 wiki](https://wiki.project1999.com/Invisibility), and players' memories in the [Pantheon forum](https://seforums.pantheonmmo.com/content/forums/topic/12786/what-about-invisibility/view/post_id/248238?mobile=0). They agree that groups saw no exception at first. When a later patch changed that is not known.

Following, sharing coin, inspecting, friends and ignored players: [social](social.md).

## Game masters

The host appoints characters who help and keep order: see [game masters](game-masters.md). Players ask them with `/petition` and report others with `/report`.

## Test players

[Test players](test-players.md) work on a server too, with the same commands.

- Everyone in the zone sees them, with `X's test player` under their name. The server chooses the names, so that each is there once. A player can have 23, a server 138.
- They fight the server's creatures and can be healed and buffed by anyone. What is left on a creature that only they fought goes to whoever summoned them.
- They are in groups and in the raid like everyone else, count toward the 6 and the 24, and accept every invitation at once.
- They run on the computer of whoever summoned them. They are gone when that player changes zones (unless a group travel spell takes them along), logs out or types `/bot clear`.
- Trades, duels and guilds are for people only.

## Guilds

**G** opens the guild window, and so does `/guild`. The key is under Escape, Controls, Windows. Everyone who has the window open sees a change within half a second.

- **Joining.** Without a guild, the window founds one. EverQuest asked a game master and ten players for that; here one player is enough. Others come by invitation: by name in the window, from the menu of the target frame, or with `/guildinvite`. They get a Join/Deny window and have a minute. A character is in one guild at most.
- **Members** shows rank, level, class, and the zone or when they were last online. Click a heading to sort. Select a member to promote, demote or remove them, send a tell, invite them to your group, or hand them the guild. Everyone writes their own note. Officer notes only reach ranks with that permission.
- **Ranks.** A new guild has Leader, Senior Officer, Officer, Member and Recruit. Ranks can be renamed, added and removed, up to 10. New members get the lowest one.
- **Permissions**, each rank its own: read the guild's chat, talk in it, invite, remove, promote and demote, change lower ranks, change the message of the day, change the notes of others, read and write officer notes, add events, change everyone's events, open [private raids](raid-copies.md) for the guild. The leader has all of them, and only the leader hands over or ends the guild.
- Nobody reaches their own rank or a higher one: not to remove or promote somebody, not to change the rank itself. Nobody gives or takes a permission that they lack.
- **Events** is a calendar. An event has a name, place, day, time, length and details, and can repeat every week. Members answer Going, Maybe or Can't come. The guild hears of a new event, again when they log in the day before, 15 minutes ahead, and when it begins. Whoever said no is not reminded. Everyone sees times in the time zone of their own computer. A weekly event moves on by the clock of the server.
- **History** keeps the last 100 things that happened, with names.
- **DKP** keeps points for raiding, and raids can bid them for loot. See [DKP](dkp.md).
- The message of the day is at the top of the window, and everyone gets it when they log in.
- The guild shows as `<Name>` under a player's name and in `/who`. `/gu` reaches it in every zone.
- Commands: `/guildlist`, `/guildevents`, `/guildinvite`, `/guildremove`, `/guildleave`, `/guildpromote` and `/guilddemote` (one rank), `/guildrank name rank`, `/guildleader`, `/guildmotd` (`-` clears it), `/guildstatus`, `/guildcreate`, `/guilddelete`, `/guildwar` and `/guildpeace`. A name can be of somebody who is offline. Without a name the target is meant. The same permissions hold.
- **War.** Two leaders can put their guilds at war for 1 to 14 days, see [player killing](player-killing.md#guild-wars). The window shows it next to the name of the guild.
- Each server has guilds of its own, and so has the private world. `/testguild` fills one with test players there, see [DKP](dkp.md#in-a-private-world).

## Trading

- Click a player and choose Trade in the menu of the target frame, type `/trade`, or pick up an item and click the player with it. They must be within 10 m.
- Up to eight things and money. A bag goes with everything in it, unless that is a filled bag. No Drop items stay.
- It is done when both have accepted what lies there. Any change means that both have to accept again.
- Closing the window, walking away, logging out or dying ends the trade, and everybody keeps what they had.

## Corpses of players

- Everyone sees the armor, helmet, robe, weapon and shield that are still on a corpse.
- A resurrection cast near another player's corpse asks its owner, in whatever zone they are. **Return** brings them back to the corpse. They have a minute to answer, and somebody who has just died waits at the corpse while the question is open.
- `/corpse` near another player's corpse drags it to your feet. That works in the same group or raid, or after its owner typed `/consent` and your name. The leave lasts until the owner logs out.
- The owner has to be online for both. Only the owner can take what is on a corpse.

## Every server is its own world

A server makes the characters that play on it, and they never leave it. It has an id of its own (`World` in `server.json`), and each of its characters carries it (`CharacterSave.World`).

- The server takes a new character only at level 1 with [starting gear](character-select.md#create-a-character) and nothing else, on them or in their bags, and only with its own id.
- The game shows only characters of the world it is on, even if somebody copies a file into the folder.
- **This Computer** on the login page is the private world of that computer. Characters without an id belong to it, which is every character made before online play.
- Servers know nothing about each other. Accounts, names and zones are separate.

## Set up, join and look after a server

See [host a server and play together](../hosting.md): the server computer, a player's computer, the setup file, joining at home and from outside, updates, backups, and what to do when somebody cannot connect.

Games save every 15 seconds. A zone wakes when a player enters it and sleeps 2 minutes after the last one has left. Dead creatures come back on time while it sleeps. If the game also runs on the server computer, nothing needs copying: without a `world` folder the server uses the zones of that game. New creatures, spawns, loot and quests need no new zone files.

Raids have [private copies](raid-copies.md) beside the zone itself. Each is a shared zone of its own, and closes 30 minutes after the last player has left.

## Files of the server

They are in `%APPDATA%\Godot\app_userdata\Camp Check\server`, or where `--server-data` points. The server shows the folder when it starts. Back up the whole folder.

| File | Content |
| --- | --- |
| `server.json` | Name, port, most players, world id and the server password, if there is one (`JoinPassword`). Change it while the server is stopped. |
| `accounts.json` | Accounts with salted password hashes, which characters are theirs, bans, and the address of the last login |
| `raidcopies.json` | Private dungeons and raids that players are locked to: whose they are, who is locked and which bosses are dead. `raidwaits.json` has the lockouts |
| `guilds.json` | Guilds with their members, ranks, permissions, events, wars and history |
| `dkp-<guild>.json` | A guild's points, raids and items up for bids, see [DKP](dkp.md) |
| `staff.json`, `petitions.json`, `conduct.json`, `gmlog.txt` | [Game masters](game-masters.md), petitions, what was done to whom, and the log of the staff |
| `sharedtells.json` | [Private tells](game-masters.md#private-tells) that players let the staff read, only while there are any. Never in a backup |
| `characters` | One file per character, with a `.bak` of the one before |
| `zones` | The creatures of each zone as they were last, saved every 2 minutes, soon after something was put down, taken, sold or killed, and when the server stops |
| `world` | The zone files copied from a computer with the game |
| `server.key`, `server.crt` | What the server proves itself with. Keep the key to yourself. |

A player's computer keeps `online.json` (addresses, account names and certificates, no passwords) and the folder `online` (zones as last seen on each server).

## How it works

- `Wire.cs` has the messages and their limits. Raise `Wire.Protocol` with every change to them.
- `GameServer.cs` is the server, `ServerStore.cs` its files, `OnlineClient.cs` the game's side of the connection.
- `CampCheckApp.Online.cs` logs in and out. While online, characters are saved through `OnlineClient.Writer`, and `WorldSave.OnlineFolder` moves the zones away from the private world.
- `GameplaySession.Online.cs` shows the other players and sends where the player is, ten times a second. Others are shown 0.2 seconds late, so their steps are smooth.
- The first visit fetches the certificate over a connection that proves nothing, keeps it, and connects again to send the password. When a remembered server does not answer, the game looks whether another certificate is there. Then the player decides (`LoginForm.Trust`).
- `Msg.Welcome` says whether new players need the server password. Only then the login page asks for it.
- A player deletes a character at character select (`Msg.Delete`). The server only takes one of that account that nobody is playing. It deletes the file and its copy, frees the name and removes the corpses.
- `GameServer.Zones.cs` wakes and stops zones. `SharedZone.cs` is one zone on the server: it compares every creature with what it last told, ten times a second, and sends the difference.
- `WorldSession.Server.cs` loads a zone without pictures. `GameplaySession.Server.cs` runs its creatures, with one `Fighter` for each player.
- `GameplaySession.Shared.cs` is the game's side: it shows the server's creatures and runs the swings and spells of those that are after its own player. `CombatEngine.Shared.cs` has what both need of combat.
- `GameplaySession.Bodies.cs` tells the server about corpses and free loot. What is on a corpse belongs to one game, or to the server once it is free, and never to two.
- `GameServer.Places.cs` has lost connections and bans. A login gives the game a random key, of which the server keeps only the digest (`Account.Session`). `Msg.Resume` sends it back. The next login, a new password or a ban makes it worthless. The number of the player stays the same, so groups need no repair. `CampCheckApp.Reconnect.cs` is the side of the game.
- The server list greets each known server (`OnlineClient.AskAsync`) without logging in. `Msg.Welcome` has the count.
- `GameServer.Parties.cs` keeps groups, raids and invitations, one roster for each raid and one for all other groups, with the same `PartyRoster` the game uses for test players. `GameplaySession.FarParties.cs` shows them in a game: `PartyRoster.Far` sends every change to the server, and `Mirror` takes over the answer.
- Lists of groups and raids go out once per round of the server (`SendParties`), however many people joined in it. A game takes in at most 64 KB between two frames and loses the rest: lost movements do not matter, anything else is sent again later.
- `Gate.cs` stands at the public port. ENet listens on this computer only, on any free port, and sees each player as a port of its own; `Guest.Way` has the real address. The limits for logins and messages are in `GameServer.Guard.cs`. A new message that a game may send often, or that has a long answer, must fit them: [attacks on a server](server-attacks.md).
- ENet's brake for slow connections is off (`ThrottleConfigure` in `GameServer.cs`). It took a game that loads for a bad line, and then dropped every movement and let hardly anything else through.
- Steps may get lost on the way. Before a message where it matters where the player stands, call `TellPlace()`: the place then arrives for certain, and first. A leap of more than 15 m is always sent that way.
- A spell on another player goes to their game (`IFarAid`), which works out what it does with its own `LandOnPlayer`.
- `GameplaySession.FarPets.cs` shows the pets of others. Their owner's game says what they are and where they walk. See [pets](pets.md#online).
- A test player is played by its keeper's game (`GameplaySession.FarBots.cs`) and has an id of its own on the server, out of the same numbers as the players (`GameServer.Bots.cs`). What it does goes to the server as `Msg.BotAct`: its id, then a message as a player would send it. The server takes that only from its keeper, and only the kinds listed in `Act`. The keeper's connection gets every message meant for it. `PlayerLook.Keeper` tells everyone whose it is. When its keeper changes zones through a group travel spell, the new zone's game asks for the same names (`Msg.BotAsk`), and the server puts those who were in the keeper's group back into it for up to two minutes (`Guest.Fellows`, `GameplaySession.BotTravel.cs`).
- `GameServer.Guilds.cs` and `Guilds.cs` keep the guilds. Every wish goes through `HandleGuild`, which checks the rank of who asks. The buttons that `GuildWindow` hides are only a courtesy. A new permission is a new bit in `GuildMay`, a line in `GuildWindow.Permissions` and a check on the server. A game with the window open (`GuildAct.Watch`) gets the whole `GuildView` after each change, without officer notes if its rank may not read them. The server writes guild and rank into the `PlayerLook` that others get, whatever a game claims. `WornGear` in the same message is what somebody wears and holds.
- In a duel the foe is a `CombatMob` with `IsDuelist`, outside the list of the zone's creatures (`GameplaySession.MobAt`). Each game rolls its own player's blows and spells against the armor and resists that the other's game sends (`Msg.DuelState`), and sends the result (`Msg.DuelBlow`). The other's game applies it to its own player. `GameServer.Duels.cs` pairs the two and passes this on only while a duel runs.
- Stealing, evading and disarming: see [class skills](class-skills.md).
- An offered item lies in `Inventory.Offer`, which is saved with the character and given back when it loads. `GameServer.Trades.cs` only passes offers on. It counts their changes, so that nobody accepts an offer they have not seen.
- `Msg.Password` changes the password of the account that is logged in (`PasswordPage`). It takes the old one, wrong tries count like failed logins, and the game gets a new key.
- `GameServer.Graves.cs` knows where every player's corpses lie, from what their games tell it. What is on them never leaves the owner's game. A corpse that its owner is called to keeps the spell (`PlayerCorpse.CalledWith`) until they arrive in its zone.
- `SharedZone.Shops.cs` keeps the [shelves of merchants](merchants.md#shelves), which everyone in a zone shares.
- `GameServer.Bank.cs` answers a game that opens the [bank](bank.md) with the places that the account's characters share.
- `DoorBook.cs` knows which doors are open. The private world and the server use the same class. Online, a game asks the server to move a door and shows what it answers.
- `GameServer.Load.cs` measures what the server does. A pause of more than 150 ms is written to its log with the cause, at most once a minute. Lists that everything needs are read before players arrive (`ServerStore.Warm`) or on another thread while a zone wakes (`GameplaySession.Serve`).
- Every file is replaced in one step, and tried four times, because on Windows another program can hold it for a moment. A zone that cannot be written is tried again after 10 seconds. A damaged character or zone file is replaced by its `.bak` and kept as `.damaged`. A damaged account file stops the server, so that nobody loses their account to an empty list.
- `ServerFiles.cs` gathers the zone files (`--server-files <folder>`).
- The time of day follows the server's clock.

## Checks

`CAMP_CHECK_ONLINE_ONLY=1` with `--self-test` starts a server of its own and plays through all of the above with a second player, in temporary folders. `CAMP_CHECK_ONLINE_PICTURES=1` also saves pictures. `guilds`, `dkp` (needs Permafrost), `duels`, `social`, `killing`, `pets`, `boats` (waits for a real sailing, up to 20 minutes), `rowing` (two players and a small boat), `bots`, `bazaar` ([stalls](bazaar.md)), `epics` ([weapons](epic-weapons.md)), `spells`, `songs` (instruments), `banish` (Nagafen, needs his lair), `roamers` (the Lake of Ill Omen, needs that zone), `terrorantula` (needs South Ro), `treetops` (Feerrott and Toxxulia Forest, needs both), `underground` (the Twilight Sea and the Swamp of No Hope, needs both), `hornets` (needs the Burning Wood), `portal` (to the Plane of Fear, needs Feerrott), `meteorite` (needs the Burning Woods), `tomb` (needs the Sleeper's Tomb), `sitting`, `daylight`, `wind` (needs a real zone with trees), `recovery`, `fainting`, `helmet`, `macros` or `delete` or `gifts` ([abilities from debug mode](debug-abilities.md)) instead of `1` runs only that part, and several may run at the same time.

A server has no limit on players. `Wire.MostConnections` is the 4,095 that ENet can hold. `CAMP_CHECK_ONLINE_ONLY=crowd` with `--zone gfaydark` lets 300 connections (`CAMP_CHECK_CROWD` for another number) log in and walk in three zones. On December 29, 2026 the server needed 5.6 ms for a round in the cloud, 147 ms for the longest, and 850 MB. These players did not fight, and the zones were stand-ins.

`tools/dev/stress.py` lets a server and several real games play for hours. The players fight, trade, drop, loot, bank, cast, group, travel and lose their connection at random (`Scripts/Diagnostics/StressPlayer.cs`). Now and then the server or a game is killed, as in a power cut. After every round it compares each character on the server with what the game had, and counts items that are only ever handed on, so none may vanish or double. `load.csv` shows memory, processor time and the longest pause for every minute. Plan about 1.5 GB of memory for each player. `--net 60,2` plays over a poor connection: 60 ms each way, and 2 of 100 packets lost.

`CAMP_CHECK_ONLINE_ONLY=ground` (give it `--cache`) checks the [rounded ground](ground-rounding.md) in the Oasis and Butcherblock: creatures stand on it for both players, and characters saved below it come up.

`CAMP_CHECK_ZONE_MEMORY=butcher,freportw` with `--self-test` goes back and forth between zones and prints what stays in memory, `wormhole:butcher,freportw` through wormholes. `CAMP_CHECK_ONLINE_ONLY=memory` goes through wormholes on a server.

## A visitor

`CAMP_CHECK_VISITOR="account;character;class"` with `--self-test --headless` is a second player for company on a real server, steered by whoever writes lines into a file (`Scripts/Diagnostics/Visitor.cs`). It logs in through the common login, makes the account and a wood elf the first time, starts as any new character does, walks every step, and has no debug tools. Without a window it takes about 1.1 GB and half a processor core in a stand-in zone.

- `CAMP_CHECK_VISITOR_PASSWORD` is the account's password, `CAMP_CHECK_LOGIN_FILE` the `login.json` of the login, `CAMPCHECK_USER_FOLDER` its own folder. Never the player's. Keep it outside the system's temporary folder: there it is deleted at the end.
- Orders go at the end of `orders.txt` in that folder, one a line: `go x y z`, `to <name>`, `fight <creature>`, `target <name>`, `face <name>`, `jump`, `accept` or `deny` (an invitation to a group or raid, which `state.txt` shows), `stop`, `quit`, and everything that begins with `/`, such as `/say Hello`, `/wave` or `/follow`. Places are those of the scene, in meters, as in `state.txt`.
- `state.txt` says twice a second where it is and who is near. Its chat is in `logs/characters`.
- It never takes a way that jumps down more than 2.5 m, and does not know the lifts of Kelethin. With `/follow` it rides one behind somebody else.
