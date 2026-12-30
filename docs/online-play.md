# Online play

The plan for playing together, and the rules new code has to follow. Started 2026-12-27.

**Goal.** A headless server on a spare Windows laptop, hosted the way people host a Minecraft server. A few players join from their own computers, at home or over the internet. 

**Every server is a sealed world** (Paul, 2026-12-27). It knows nothing about other servers, and a character plays only on the server that made it. There is no separate single player, only a private server on your own computer. Today that private world still runs inside the game. Once the server runs the creatures, it should run the same server code.

## Who decides what

The server owns the world. Each player's game owns that player's character.

| Server | Player's game |
| --- | --- |
| Which creatures exist, where they are, what they do | Input, movement, camera, windows, sound |
| Creature health, hate, timers, spells and deaths | Their own swings, spells, skills and cooldowns |
| Who gets credit for a kill, corpses and what is on them | Their own health, mana, effects, bags, coin, quests, faction |
| Doors, lifts, boats, time of day, weather | How all of that looks |
| Accounts, characters and zones on disk | Settings |
| Groups, raids and chat between players | |

When you hit a creature, your game rolls the hit and tells the server "I did 14 damage to it". The server takes the health off and tells everyone. When a creature hits you, the server says so and your game works out armor and runes.

This is the design of most small co-op games. It keeps your own character free of lag, and most of today's code goes on working. The price is that a player who changes their own copy of the game can try to cheat. The game and the server notice and prevent a good part of that, and the host gets a report about the rest, see [cheating](reference/anti-cheat.md). It is not tamper-proof. A public server would need the character rules on the server too, which is a far larger job.

## Rules for new code

These matter now, for everything added before the work is done.

1. **World or character?** Decide which side of the table a new thing is on, and do not mix them in one method. "The corpse appears" is world. "You lose experience" is character.
2. **Never assume one player.** Code that moves or drives creatures, doors or weather must not ask where *the* player is. Go through all engines, as `TickPursuit` does with `mob.Holder`, or take the character as a parameter.
3. **State is plain data.** Keep it in `CharacterState`, `CharacterSave`, `WorldSave` or a class of its own that JSON can store. Not in a window, a `Control` or a scene node.
4. **Rules do not touch the screen.** Raise an event and let the window listen. Everything under `Scripts/Game` other than `GameplaySession` must run without a window.
5. **World changes have one door.** One method makes the change, such as opening a door or killing a creature. Online, that method sends or receives it. Do not write the same field from several places.
6. **Time of day and weather come from one clock** and are computed from it, never from frames counted since the zone loaded. Online the server sets that clock.
7. **Use stable names.** Creatures by `SpawnedNpc.Id`, doors, items and spells by their ids. Never a list position or a node.
8. **No new static state about the current zone or character.** The server runs several zones in one program.
9. **New save fields are optional**, so older saves load.
10. **Items and coins cross once.** Whatever goes from the server to a player goes through `Owe`, and from a player to the server through `GiveAway`. See [items and coins exist once](reference/duplication.md).

## Pieces

- **Program.** The server is the same project started with `--headless -- --server`, so rules cannot drift apart. `server.cmd` updates, builds and starts it, as `play.cmd` does for the game.
- **Network.** ENet over UDP, one port, 27960 unless changed. Movement goes unreliable, all else reliable. Everything is encrypted (DTLS).
- **Zones.** A zone starts when someone enters it and stops a while after the last one leaves, saving its creatures as single player does. All zones run in one program, each in a physics space of its own.
- **Versions.** Game and server must speak the same protocol version. If not, the game says which side to update.

## Accounts and safety

- Whoever has the address can make an account (Paul, 2026-12-28). A host can set a **server password**, which a new player needs once. Each player has an account name and password of their own.
- The game remembers the server's certificate from the first visit and sends no password when another one answers there later. The first visit itself trusts whoever answers: nothing proves the server then.
- New accounts are limited to 6 a day from one address and 50 a day in total (`Newcomers.cs`).
- A gate in front of the network library, slow password guessing, and limits for what one connection may ask for: [attacks on a server](reference/server-attacks.md). None of them limits how many people play.
- Passwords are stored as salted PBKDF2 hashes. Wrong passwords slow down further tries from that address.
- Before login the server accepts only tiny messages. After it, sizes and values are checked, and an account can only touch its own characters.
- Addresses, passwords and names of players stay on the computers that use them, never in this repository.

## Saves

- The server keeps `server.json`, `accounts.json`, `characters`, `ledgers` and `zones` in its own folder. It writes a new file first and keeps the previous one as `.bak`.
- Each character carries the id of its world. The server refuses all others, and new ones must start at level 1. Playing online never writes to the folders of the private world.

## EverQuest files

- **Players** need what the game needs now: the EverQuest files on their own computer, and the zones converted from them.
- **The server** needs no pictures or sounds. For creatures it needs each zone's collision, floor map and water regions, which the converter makes. `server-files.cmd` gathers them on a computer that plays the game, and they are copied to the laptop over the home network or a USB stick.
- They never go to GitHub.

## Reaching the server from outside

Players install one file and nothing else (Paul, 2026-12-27, instead of the private network chosen first). So the server is reached through a port of the router: UDP 27960, opened with `internet on` or by hand, with a DuckDNS name when the address changes. `Scripts/Net/FrontDoor.cs` does both. Steps are in [the guide](hosting.md).

## How creatures are shared (step 2)

The combat engine already lets several characters fight one creature: each has an engine, and the engine of whoever holds the creature's attention (`CombatMob.Holder`) moves its timers. Online play uses the same rule across computers.

| Server | Game of the player who holds the creature | All games |
| --- | --- | --- |
| Which creatures exist, patrols, chases, guards, respawns | The creature's swings and spells against this player, with their real armor and resists | Show creatures where the server says |
| Health, effects and their ticks, hate, who is held, death | Tells the server what the creature did, so others see it | Send hits, effects and hate of their own character |

- On the server every player is an engine without a game of its own, as a test player is today. Nobody plays the server's own character.
- In a game, the other players are such engines too, so `Holds` answers correctly without special cases.
- On arrival a game gets every creature of the zone, and later one entry for each that appears or dies. Movement comes ten times a second, only for creatures that moved.
- A creature that a quest script called has an id beginning with `quest_`. The games make it when the server names it.
- A zone without converted files on the server is not shared. Each game then runs its own creatures, as in step 1.

## How quests are shared

Weather, time and the places of all [ships](reference/boats.md) come from the clock. The scripts of a shared zone run on the server, in one `QuestEngine` for all players. A game runs them itself only in a zone that is not shared.

- A player's hail, words, gifts and door clicks go up together with a `QuestVisitor`: all that a script may ask about them, such as level, class, items, standings and quest memory.
- What a script does to the player comes back as a list of `Deed`s, and `Done` at the end. The game applies them to its own character.
- Timers, deaths and places mean one player too. `ServedQuestWorld.Attend` picks who: the one it fights, the last one it dealt with, or whoever is nearest. A death means whoever did the most damage.
- A visitor is as old as the last thing that player said or did. A script that looks at someone passing by may see older items or standings.
- Things on the ground belong to the server. The first to pick one up gets it.
- The looks for possible trades (`_questTrial`) stay in the player's game, since they change nothing.
- `QuestWorld` has to be free of `Actors`, windows and the player's character wherever `ServedQuestWorld` does not override it.

## Order of work

1. **Meet.** Done 2026-12-27. Server, accounts, online characters. See each other move and change zones, and talk.
2. **Same creatures.** Done 2026-12-27. The server runs the zone. Everyone sees the same creatures and can fight them together, sharing the experience. The loot goes to whoever did the most damage.
3. **Same consequences.** Done 2026-12-27. Corpses and loot, doors and lifts, quests and the creatures they call, things on the ground, time and weather.
4. **Play together.** Done 2026-12-27: groups and raids with real people, helpful spells on each other, trading, resurrecting each other, consent for corpses, tells and `/who`. Later: guilds, duels, and the gear and pets of others.
5. **Comfort.** Done: server list with status, reconnecting after a drop, backups, admin commands and bans, a packaged server that needs no build tools, starting with Windows.

Each step goes to main when it works. Single player is checked with every one.
