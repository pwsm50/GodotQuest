# Game masters

Characters whom the host of a server trusts with support and moderation. They exist only on servers. In a private world the commands answer that there are none.

## Appointing

In the server's window or on the settings page (`settings`):

| Command | What it does |
| --- | --- |
| `gm name` | Makes a character a GM, the highest rank |
| `gm name guide`, `gm name senior` | A Guide or a Senior Guide instead |
| `gm name off` | An ordinary player again, at once |
| `gms`, `gmlog 50` | Who they are, and the last 50 things they did |

The rank belongs to the character, not to the account. It works while they are offline too. Nobody but the host can appoint anybody.

## For every player

- `/petition text` asks for help. More text adds to the open petition, `/petition` alone shows it, `/petition delete` withdraws it. Answers come in the chat, or at the next login.
- `/report name text` reports somebody. The last 30 lines of open chat (say, shout, `/ooc`, auction, emotes) that the reporter heard and said go with it. Tells, group, guild, raid and channel chat never do. The server keeps those lines only in memory until then.
- `/sharetells` lets the staff read private tells that you pick, see [private tells](#private-tells). Without it they see none.
- `/who gm` lists the staff who do not hide.

A muted player can still petition, and can write tells to staff who are not hidden.

## Commands

| Command | From rank | What it does |
| --- | --- | --- |
| `/petitions` | Guide | The window with petitions, players and (for GMs) the log. `/petitions 3 take`, `reply text`, `tells` (those the player has shared), `up` (to the next rank) or `close text` |
| `/gmplayers`, `/find name` | Guide | Who is online and where, or one of them |
| `/goto name`, `/summon name` | Guide | Go to a player or bring one, also to another zone |
| `/hideme` | Guide | Players no longer see you, in the world, in `/who`, in tells and in announcements. Creatures ignore you, nothing hurts you, and you cannot fight |
| `/gm on`, `/gm off` | Guide | Shows the rank at your name or not |
| `/warn name text` | Guide | A warning, also for somebody offline |
| `/mute name 30m reason`, `/unmute` | Guide | No chat. At most a day for a Guide |
| `/freeze name`, `/unfreeze` | Guide | They stand still and nothing hurts them. Ends by itself after 30 minutes |
| `/gmkick name reason` | Guide | Sends them away. They can log in again |
| `/revive name` | Guide | Calls the dead back to their newest corpse with all of the experience. They have to agree |
| `/summoncorpse name` | Guide | Brings their corpses to your feet |
| `/gmheal name` | Guide | Full health and mana, and no debuffs |
| `/gmhistory name`, `/gmnote name text` | Guide | What was done to an account before, and a note for the staff |
| `/suspend name 3d reason`, `/unsuspend` | Senior Guide | Keeps an account out. At most 7 days for a Senior Guide |
| `/broadcast text` | Senior Guide | Tells everybody on the server |
| `/kill` | Senior Guide | Ends the targeted creature without loot or experience. Not for raid bosses |
| `/gmzone zone` | Senior Guide | Goes to a zone that is open on the server |
| `/ban name reason`, `/unban name` | GM | For good |
| `/gmgive name item` | GM | Gives back a lost item. Not to your own account |
| `/gmfought name` | GM | Lets somebody loot the [mythical item](mythical-items.md) of the last kill, for example because they had lost the connection. Not your own account |
| `/repop` | GM | Brings the zone's dead creatures back |
| `/gmlog` | GM | What the staff has done |
| `/reports` | GM | Decides about [reports of cheating](anti-cheat.md) |

A targeted player can stand in for the name. Times are written `30m`, `12h` or `3d`. The host has the same commands in the server's window without the slash, except those that need somebody in the world.

## Private tells

Tells can hold very personal things, so this is a hard line (Paul, December 29, 2026): the staff reads only what the player has picked, and the player is warned plainly before.

- Nothing private ever goes along by itself. A report brings open chat only.
- **Share private tells** at a petition or report, or `/sharetells`, opens a window with a red warning. The player picks for each person how far back: nothing (always the start), 5, 15 or 30 minutes, an hour, 3 hours, or everything since the game was started. Every tell with that person since then goes along, from both sides, also from somebody they ignore or in a language they do not know. Single ones cannot be left out, so that nobody can show only one side (Paul, December 29, 2026). The right side is exactly what the staff gets.
- The game asks once more. This question has no "Never ask again", and no choice is remembered for the next time.
- The staff sees with whom, how many and from when, and has to open the text. The player hears each time who has opened it, and the petition lists them.
- The server checks that nothing is missing in between. If a changed game leaves a tell out, only what comes after it is taken. Tells that arrive while the player decides stay out, and the staff sees how many.
- **Take tells back** or `/sharetells off` deletes them from the server at once. So does closing or withdrawing the petition. What somebody has read, they know.
- A player who is reported does not see the report or the tells. Every rank that can open the petition can open its tells, and so can the host, on the settings page.
- Tells can be shared only for one's own open petition.

Where they are: each game remembers its own tells in memory until it is closed (up to 500 for each character). The server keeps no text of tells. It keeps a mark of each (an HMAC with a key that is new at each start), so nobody can make up a tell. Tells from before the server's last start cannot be confirmed and so cannot be shared. Shared ones are in `sharedtells.json`, which never goes into a backup and has no `.bak`. They are not written to the log, the chat or the server's window.

The host owns the computer that the server runs on. This holds for the server as it is, not for one that somebody has changed.

Code rule: nothing that is said in private may go to `Overhear`, `Log`, `NoteDeed` or `GD.Print`.

## Rules

- The server looks up the rank for every command. What a player's game claims does not count.
- Nobody can act against staff of their own rank or above. The highest rank of any character on an account counts. Nobody can act on their own account.
- A report about somebody of the staff goes only to a higher rank, or to the host.
- Everything is in `gmlog.txt`, and what was done to a player also in `/gmhistory`.
- GMs do not get the debug tools. The host gives those with `debug name`.
- GMs alone may enter [Sunset Home](sunset-home.md), where armor, weapons and tools wait for them: `/gmzone cshome`. `/gmgive` does not give those to anybody else.

## What EverQuest had

Volunteers (Apprentice Guide, Guide, Senior Guide, Elder) and paid GMs shared the work. Petitions were about lost items, names, corpses, quests that went wrong and other players' behavior. A list of old commands, whose author calls it unverified, has `/find`, `/goto`, `/summon`, `/zone`, `/hideme`, `/searchcorpse`, `/kill`, `/silence`, `/snoop`, `/freeze` and `/harmless` for Guides, `/becomenpc`, `/broadcast`, `/lastname` and `/name` for Senior Guides, and `/create`, `/permakill` and `/clearfaction` for GMs only. `/report` sent the last ten lines of chat to a GM. GMs could be hidden, and what they did was logged and reviewed.

Some names are different here because the game had them already: `/gmkick`, `/gmzone` and `/gmgive`.

Sources, read on December 29, 2026: [commands](https://www.redguides.com/community/threads/old-info-but-some-might-use-eq-commands-and-such.28019/), [ranks and misconceptions, 2006](https://www.redguides.com/community/threads/common-gm-misconceptions-how-to-spot-a-gm-and-when-and-where-not-to-use-mq.11449/), [an interview with SOE's customer service, 2010](https://www.engadget.com/2010/12/07/community-detective-issue-14-a-conversation-with-soe-customer/). The Project 1999 wiki and Allakhazam were not read.

The three ranks, their limits, the 30 minutes and the 30 lines are made up for this game.

## What is not there

- `/snoop`, reading along with private tells. Left out on purpose, see [private tells](#private-tells).
- Renaming, moving characters between accounts, resetting factions, playing a creature, and looking into somebody's bags.
- A changed game can ignore a freeze on its own screen, but the server sends it back, shows others no movement and refuses its blows.

## In the code

`Staff` (ranks and what each needs), `ServerStore` in `Staff.cs`, `GameServer.Staff.cs`, `GameServer.Petitions.cs`, `GameplaySession.Staff.cs`, `PetitionWindow`. Private tells: `GameServer.Tells.cs`, `TellMemory`, `ShareTellsWindow`.

- On the server, `RankOf(guest)` is the rank of the character that somebody plays. A GM is `RankOf(guest) >= StaffRank.GameMaster`. In a game, `GameplaySession.StaffRank` is only for what to show.
- A new command goes into `Staff.Needs`, `Staff.Commands`, `GameServer.StaffCommand` and `ChatSuggestions`.
- Whatever tells players something about another player must respect hiding: `Near` leaves out those whom the receiver may not see, `Sees` answers for two players, `MayHearOf` is for announcements. `InZone` is everybody, for chat.
- Items go through `Owe`, as everywhere.

## Checks

`CAMP_CHECK_ONLINE_ONLY=gms` with `--self-test --zone gfaydark`, needs butcher too. It tries every command as an ordinary player first. `CAMP_CHECK_ONLINE_PICTURES=1` also saves pictures. `CAMP_CHECK_CONTROLS_ONLY=1` with `CAMP_CHECK_GMS_PICTURES=1` and a display saves only those of the window, with made-up petitions. `CAMP_CHECK_CONTROLS_ONLY=1` tries the commands in a private world. Run only with stand-in zones so far, not with two people at two computers.
