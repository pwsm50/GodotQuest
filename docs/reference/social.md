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
| `/who friends` | Friends who are online. `/who` also takes a level, class, race, zone or part of a name |
| `/r` | Answers the last tell |

The menu of another player has Follow, Inspect, Add friend and Ignore too.

## Rules

- **Follow** walks the way that the one in front took, stops about 3 m behind and goes on when they do. It begins within 60 m, ends beyond 90 m, and ends when you sit, die, change zones or get stuck for 6 seconds. It works on other players and on test players.
- **Split** needs the coin on you. Only real players of your group in the same zone take a share. What cannot be divided stays with you, and a share comes back if somebody has just left.
- **Inspect** works at any distance in the zone. The other player reads that you looked.
- **Ignored** players cannot reach you with chat, duels, trades, or invitations to groups and guilds. As in EverQuest, they still read what you say.
- Both lists hold 100 names and belong to the character. Nobody is on both.

## Online

- The server passes on coin and equipment (`Msg.Split`, `Msg.Inspect`, `Msg.Inspected`, in `GameServer.Social.cs`). It decides who gets a share. Each game takes coin from and gives it to its own character.
- Whoever summoned a test player answers for its equipment.
- Emotes, friends, ignoring and following are the matter of each game. The server only sees chat and steps.

In a private world there are only test players, so `/split`, `/ignore` and tells have nobody to work with.

## Not certain

The wording of the emotes follows EverQuest's pattern, but not every line was compared with the original. The distances for following are Claude's choice.

Missing: `/afk`, `/anon`, `/lfg`, `/played`, `/surname`, `/yell`, zone chat, and a note next to a friend.

## Checks

`CAMP_CHECK_CONTROLS_ONLY=1` covers a private world and `CAMP_CHECK_ONLINE_ONLY=social` a server, both with `--self-test`.
