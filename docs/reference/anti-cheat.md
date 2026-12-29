# Cheating: what is prevented, what is reported

Each game owns its own character, so a player who changes the game or its memory can try to cheat. Nothing here is tamper-proof. There are several layers, each with holes in other places, on the player's computer and on the server. What the server is sure of it prevents. The rest it reports, and the host decides. The server never punishes anybody by itself.

## For the host

A line that starts with `CHEATING?` appears in the server's window. The settings page shows the same reports under "Cheating", with a button for each choice.

| Command | What it does |
|---|---|
| `reports` | Lists the open reports. `reports all` lists the closed ones too |
| `reports 3` | Shows report 3 |
| `reports 3 dismiss` | Nothing was wrong. Closes the report |
| `reports 3 warn [text]` | Shows the player a warning |
| `reports 3 kick` | Sends the player away. They can log in again |
| `reports 3 undo` | Puts the character back to how it was before the first finding. Everything since then is lost, also what was earned honestly. What was given to others stays with them |
| `reports 3 ban` | Bans the account |
| `reports copies` | Shows which copy of the game each player has |
| `cheating off`, `report` or `prevent` | Does nothing, only writes reports, or also refuses what is impossible. `prevent` is how a new server starts |
| `alerts name` | That player hears of reports in the game and can use all of the above there as `/reports`. The same again takes it away |

[Game masters](game-masters.md) of the highest rank hear of reports and can use `/reports` without `alerts`. What other players do wrong, such as rude words, comes in with `/report` and is a petition, not one of these reports.

Every report has a folder in `reports` beside the server's other files. `report.txt` says what was found and when, how sure the server is, how the player's connection and place were, what happened before, how it is probably done, what else could explain it, and where in the code to look. `character-before.json` and `character-after.json` are there when a save was the evidence. The same finding again is counted on the open report.

- **certain**: nothing but a changed game or a tool explains it.
- **likely**: the game as it is cannot do this, as far as the server knows.
- **unclear**: worth a look. An unusual way to play or a mistake in the game may explain it.

Accounts with the debug tools (`debug name`) may do everything and are not watched. A character who gave themselves [all abilities or other skills](debug-abilities.md) with them keeps those afterwards. The server notes that in `Account.Gifted`, watches the character again and measures their blows by the highest level. A save that claims such gifts without that note is reported.

## On the player's computer

The game looks at its own program and nothing else. It does not read other programs, other files, windows or the player's name, and it installs no driver.

| What | How | Code |
|---|---|---|
| Numbers in memory | Level, experience, health, mana, endurance, coins, run speed and unspent advancement points have a second, masked copy. A number that somebody writes over becomes what it was | `Guarded.cs` |
| Tools in the game | Names of program parts that Cheat Engine, Frida, Harmony, MelonLoader and similar tools load into a game, and an attached debugger. Overlays and recorders are not among them | `OwnProcess.cs` |
| Speed hack | The game's clock against the time of day | `OwnProcess.cs` |
| Copy of the game | A fingerprint of the program. A different one is no finding, because whoever builds the game has their own. It is in every report | `OwnProcess.cs` |

In a private world the numbers are protected too, and what is noticed goes only into the game's log.

## On the server

A changed game can keep quiet about all of the above, so the server also looks by itself.

| What | How | When it is sure |
|---|---|---|
| Speed | Way against time over three windows of three seconds, with 25% to spare. The last four saves say how fast the character can run. A bard in the zone allows the top speed | Beyond the top speed for anybody: the player is put back |
| Jumps | More than 12 m that running cannot explain. The game announces every spell, door and rescue that moves the player. The server waits 6 seconds for that word, which explains only a jump that ends where it says. So a fall rescue does not excuse the jump that led over the abyss | The player is put back |
| Clock | The time in the messages gains on the server's for a minute. A poor connection makes messages late, never early | Reported only |
| Blows | One blow against the strongest spells and weapons at that level, and all damage to one creature over 20 seconds. The next save shows whether the character's own weapons can do it | The blow does not count |
| Reach | Five blows in a minute from more than 150 m | They do not count |
| Spells over time | Against the strongest there is | Cut down to that |
| Items, coins, experience | Every save is compared with the one before. The server knows what it gave: loot, trades, quests, stalls, shares, purchases, kills. Goods of merchants, recipes, summoned, foraged and starting items count as explained | Reported only, `undo` takes them back |
| Character | A level without its experience, skills above their limit, another race or class | Another race or class is not saved |
| Silence | No fingerprint within a minute | Reported only |

The code is in `GameServer.Watch.cs`, `GameServer.WatchMoves.cs`, `SaveAudit.cs`, `FightLimits.cs` and `Cheats.cs` in `Scripts/Net`.

Changes of balance do not have to touch this. The limits for spells come from the spells themselves, and maximum health, mana and regeneration are not judged at all.

## Banned players who come back

After each login the game tells the server about its computer. The server compares that, the names and the internet address with every banned account. No point proves anything alone, so it adds them up.

| Point | Weight |
|---|---|
| The same computer (the system's own number for it), the same installation of the game | 5 each |
| The same internet address, or a neighboring one | 2, or 0.8 |
| The same screens, graphics card, processor, memory, system version, time zone, language | 1 to 0.2 each, 3 at most |
| A name of an account or character that is nearly the same | 1.5 to 2.5 each, 3.5 at most |

- From 3.5 on the host gets a report that says "unclear", from 6 on "likely". It is never "certain". The numbers are estimates.
- What many other players have too counts for less.
- Two people of one home share the address and often the kind of computer. That alone never gets beyond "unclear". On one shared computer they do look like the same person.
- The host decides. After `dismiss` the server does not ask about these two accounts again.
- After a ban the server's window also lists the accounts that look like the banned one.
- Time zone and address stand in for the place. No outside service is asked where an address is.

**What is kept.** `traces.json` holds the points scrambled with a key of that server, four values of each kind at most. They can be compared but not read, as long as nobody has the key in `server.json`. They go 90 days after the last login, for banned accounts only when the ban is lifted. The game scrambles the numbers of the computer and the installation before it sends them, differently for each server. `cheating off` also stops this.

**What players are told.** The button "Anti-Cheat Measures" at the login opens a page that needs no login. It says that data is collected and why, names the broad kinds, who sees them and how long they stay. It does not list the single points, how they are weighed or what sets off a report, and it says so, because that list would show a banned player what to change. Do not give this file to players. Nothing on the page may be untrue: a new check that fits none of its kinds needs a line in `AntiCheatPage.cs`.

The code is in `Traits.cs`, `Likeness.cs` and `GameServer.Evaders.cs`.

## What still gets through

- A banned player with another computer, address and name. The points come from the player's own game, so a changed game can also make them up.

- Cheats that stay below the limits: running 20% faster, or blows a bit harder than the character could strike.
- A changed game that takes no damage, never runs out of mana, or shows hidden creatures.
- Forged items that anybody could have bought or made, up to 10,000 of the 27,000 items, and coins below about 20 platinum an hour plus 5 for each level.
- Changed faction, languages and quest flags.
- Zones that the server has no files for. There each game has its own creatures, so items, coins and experience cannot be judged.
- The first save after a lost connection when the server was restarted meanwhile.

Closing these for good needs the rules of the character on the server, see [online play](../online-play.md).

## New code

- Whatever moves the player at once goes through `PlayerController.TeleportTo`. Otherwise the server takes it for a cheat.
- Items, coins and experience from the server go through `GameServer.Owe`. A new kind of message also needs a line in `Earnings.Hear`.
- A new way to get an item that the server does not see belongs in `SaveAudit.Common`.
- A new number that is worth cheating with can be a `Guarded`.

## Checks

- `CAMP_CHECK_ONLINE_ONLY=cheats` with `--self-test --zone gfaydark`: a real server, an honest player and two who cheat in every way of the tables above, then everything the host can do. The code is `CheatChecks`.
- `tools/dev/stress.py` ends with a problem for every report about its players, who do not cheat. Run it with `--net 60,2` too.
- The other online checks turn the watch off, because their second player kills with one blow.
