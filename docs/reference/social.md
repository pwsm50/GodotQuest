# Following, sharing, inspecting, emotes and friends

| What | How |
|---|---|
| Autorun | Num Lock. Walking forward or back ends it. It goes on while you type |
| `/follow` | Follows the target. A second `/follow` or any step of your own ends it |
| `/split 10 5 0 0` | Shares platinum, gold, silver and copper with your group |
| `/inspect` | Shows everything the target wears. `/inspect off` hides your own equipment, `/inspect on` shows it |
| `/wave` and about 85 more | Emotes, with a line for whoever you have targeted. Type `/` to browse them |
| `/friend name` | Adds or removes a friend. O, or `/friend` without a target, opens the window |
| `/ignore name` | Ignores a player or stops it |
| `/who friends` | Friends who are online. `/who` also takes a level, two levels for a range, class, race, zone, `lfg`, `afk` or part of a name |
| `/r` | Answers the last tell |
| `/afk back at nine` | Shows AFK on your name and answers tells for you. `/afk` alone uses EverQuest's own words, or ends it |
| `/lfg` | Shows LFG on your name. `/who lfg` lists everybody who is looking |
| `/anonymous`, `/anon` | `/who` shows others only your name. Your name turns purple |
| `/roleplay` | The same, but your guild stays visible |
| `/surname Swiftblade` | Your last name, from level 20 and only once. It stands on your name |
| `/played` | How long you have played, altogether and this time |
| `/yell`, `/y` | Calls for help. Everybody within 30 m reads who calls and from which direction |
| `/general`, `/zone` | Talks to everybody in the zone. The General channel can be chosen in the chat window and filtered |
| `/join name`, `/join name:password` | Opens a chat channel, or enters one. Several at once with commas |
| `/1 hello` | Talks in your first channel, `/2` in the second. A number alone still uses the hotbar slot |
| `/list`, `/list 1` | Your channels, or who is in one |
| `/leave 1`, `/leave name` | Leaves a channel. `/leave` alone still leaves the group |
| `/chat invite 1 name` | Invites somebody to a channel, with its password |
| `/chat password 1 word`, `/chat kick 1 name`, `/chat owner 1 name` | For the owner of a channel: another password or none, takes somebody out, hands it over |
| Alt-click on an item | Writes a link to it in chat, in any window. Whoever points at a link reads about the item |
| `/tellsound on`, `off` | Whether a tell plays two soft notes. On is the default |
| `/hidecorpses all`, `allbutgroup`, `looted`, `none` | Which corpses you do not see. Your own always show, and loot stays in the loot window |
| `/petition text`, `/report name text` | Ask the [game masters](game-masters.md) of a server for help, or tell them about somebody |

The menu of another player has Follow, Inspect, Add friend and Ignore too.

## Rules

- **Follow** walks the way that the one in front took, stops about 3 m behind and goes on when they do. It begins within 60 m, ends beyond 90 m, and ends when you sit, die, change zones or get stuck for 6 seconds. It works on other players and on test players.
- **Split** needs the coin on you. Only real players of your group in the same zone take a share. What cannot be divided stays with you, and a share comes back if somebody has just left.
- **Inspect** works at any distance in the zone. The other player reads that you looked.
- **Ignored** players cannot reach you with chat, duels, trades, or invitations to groups and guilds. As in EverQuest, they still read what you say.
- Both lists hold 100 names and belong to the character. Nobody is on both.

- **AFK** answers each player at most every ten seconds, and never another AFK message. AFK and LFG last through zone lines and end when you leave the game. Hiding, the last name and the time played are saved with the character.
- **Channels** reach every zone. You can be in 10, and they stay with the character until you leave them. The first one in owns a channel. When the owner leaves, it goes to whoever has been there longest, and it is gone when nobody is left. The chat window can send to a channel (the button left of the text) and hide them all (Filters).
- **Links** are the item's name in brackets, so `[Short Sword]` typed by hand is one too. Where items share a name, the link carries the exact one. The name shown is always the item's own.
- **Hidden** players are left out of every `/who` search by level, class or zone, and the friends window only says that they are online. Your group and guild still know your level, and so does whoever stands next to you and considers you.
- **Shouts**, `/ooc` and `/auction` reach the whole zone too, as in EverQuest.
- `/inspect off` is saved with the character now. It used to end at the next zone line.

## Online

- The server passes on coin and equipment (`Msg.Split`, `Msg.Inspect`, `Msg.Inspected`, in `GameServer.Social.cs`). It decides who gets a share. Each game takes coin from and gives it to its own character.
- Whoever summoned a test player answers for its equipment.
- The last name and marks are part of `PlayerLook`. The server refuses a wrong last name, and leaves level, race, class and zone of hidden players out of what it answers to `/who` (`PlayerLook.Listed`).
- Channels are in `GameServer.Rooms.cs`, `GameplaySession.Rooms.cs` and `Msg.RoomJoin` to `Msg.RoomInvite`. The server keeps them in memory only. Each game remembers its character's channels and passwords (`Persona.Rooms`) and joins again after a zone line or a restart. Somebody who is away keeps their seat for four minutes.
- Links need no message of their own: `ItemLinks` finds them in the text.
- Who comes online or goes offline shows only for friends. A lost connection and a return also show for the own group and raid. The server tells everybody, and each game picks (`Comings.cs`, `GameplaySession.Concerns`).
- Emotes, friends, ignoring and following are the matter of each game. The server only sees chat and steps.

In a private world there are only test players, so `/split`, `/ignore`, channels and tells have nobody to work with.

## Not certain

The wording of the emotes follows EverQuest's pattern, but not every line was compared with the original. The distances for following are Claude's choice.

What the commands do comes from the [Project 1999 list of commands](https://wiki.project1999.com/Command) and the manual. Claude's choices: `/general` as a channel of its own next to `/ooc`, 3 to 20 letters for a last name, the ten seconds between AFK answers, 10 channels that come back by themselves, Alt-click for links, and the sound of a tell, which is made by the game because no such file of EverQuest is known. Characters from before 28 December 2026 count their time from the first login after it.

The channel commands follow [Allakhazam's list](https://everquest.allakhazam.com/wiki/eq:Chat_Commands).

Missing: a note next to a friend, and channels where only some may speak.

## Checks

`CAMP_CHECK_CONTROLS_ONLY=1` covers a private world and `CAMP_CHECK_ONLINE_ONLY=social` or `chat` a server, both with `--self-test`.
