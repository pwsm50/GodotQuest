# Nagafen and Vox in the air

Not EverQuest's: Paul's own version of the two old dragons. Beaten in their lairs, they fly off through the hole in the ceiling. Whoever has beaten both can call them into the Arena and fight them together.

## In their lairs

- A kill works as before: experience, faction, loot, respawn. Instead of a body, the dragon takes the last blow, flies out through the hole above its lair and is gone after about 13 seconds. That is only a picture, made in every player's game. Somewhere else, for example after `/summonmob`, it rises from where it was.
- The loot is in an iron chest that falls where the dragon was beaten. It is the chest from Nagafen's own lair (`chest3` in `soldungb`), read from the prepared zone, or a plain one without it. Either mouse button opens the loot window. To saves, looting rules and other players it is an ordinary corpse with `Remains.Chest` set.
- Everyone who gets credit for the kill has "beaten" the dragon from then on. The character keeps that with its quest marks (`beaten_nagafen`, `beaten_vox`). Kills from before this existed do not count.

## In the Arena

- **The egg** stands in the inner gate, between the signs "Discord Reigns Within". A click from up to 7 m away calls the dragons, if that character has beaten both. In debug mode it always answers. On a server the host has to allow debug mode for the account.
- **The arrival** takes 31 seconds: out of the sky, once around the ring, and over the platform, facing each other.
- **The fight.** Their wings beat however far away the player is, while other creatures stand still beyond 120 m. They have the same strength, spells and loot as at home. They fly all the time, drawn 4 m above the ground, and count as standing on it, like bats. Both attack whoever comes within 60 m, and whoever fights one fights both. They stay within 60 m of their places, like all raid bosses. Nagafen's rule against characters above level 52 belongs to his lair and is not used here.
- **The end.** Here they die and leave ordinary bodies. After that the egg rests for a day, dark. It also rests if only one of them died. If nobody fights them for 5 minutes, or for 45 seconds with nobody near, they fly off, and the egg can be used again at once unless one had died.

The length of the rest, the waiting times and the unchanged strength are choices, not checked with a real raid.

## Who decides what online

| | Owner |
| --- | --- |
| Whether the egg answers, when they come and leave, the egg's rest | The server. The rest is in its save of the zone (`EggReadyMs`). |
| The two creatures | The server, like all others. Ids `quest_arena_nagafen` and `quest_arena_vox`, so they are never saved. |
| Which dragons a character has beaten | The player's game. The server says who gets credit for a kill. |
| Egg, arrival, escape, chest | Each game draws them. Somebody who comes later sees the arrival where it is by then. |

One message, `Msg.Egg`, goes both ways: a game sends which dragons its character has beaten, and the server sends phase, seconds since the start, and whether the egg rests.

## Files

| Part | File |
| --- | --- |
| Rules, places, times | `Scripts/Game/ArenaFight.cs` |
| Egg, calling, fight, messages | `Scripts/Game/GameplaySession.Arena.cs` |
| Escape, arrival, chest | `Scripts/World/ContentWorldRenderer.Dragons.cs` |
| The egg's look | `Scripts/World/DragonEgg.cs` |
| Movements | `Scripts/World/DragonFlight.cs`, `Scripts/World/Animations/DragonFlight.json`, made by [tools/dragon-flight](../../tools/dragon-flight/README.md) |

## Check

`CAMP_CHECK_FEEL_ONLY=dragons` with `--self-test --zone soldungb`, `permafrost` or `arena`, and `CAMP_CHECK_ONLINE_ONLY=dragons` with two players. They need the real zones and the model `dra`. With a display the first one takes pictures named `egg-*`, `arrival-*`, `fight-*` and `dragon-*`.
