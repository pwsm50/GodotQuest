# Nagafen and Vox in the air

Not EverQuest's: Paul's own version of the two old dragons. Beaten in their lairs, they fly off through the hole in the ceiling. Whoever has beaten both can call them into the Arena and fight them together.

## In their lairs

- A kill works as before: experience, faction, loot, respawn. Instead of a body, the dragon takes the last blow, flies out through the hole above its lair and is gone after about 13 seconds. That is only a picture, made in every player's game. Somewhere else, for example after `/summonmob`, it rises from where it was.
- On the way out each of them curses the thieves three times, the last time from far above, with a hint at where they will meet: "where Discord reigns within".
- The loot is in an iron chest that falls where the dragon was beaten. It is the chest from Nagafen's own lair (`chest3` in `soldungb`), read from the prepared zone, or a plain one without it. Either mouse button opens the loot window. To saves, looting rules and other players it is an ordinary corpse with `Remains.Chest` set.
- Everyone who gets credit for the kill has "beaten" the dragon from then on. The character keeps that with its quest marks (`beaten_nagafen`, `beaten_vox`). Kills from before this existed do not count.

## In the Arena

- **The egg** stands in the inner gate, between the signs "Discord Reigns Within". A click from up to 7 m away calls the dragons, if that character has beaten both. In debug mode it always answers. On a server the host has to allow debug mode for the account.
- **The arrival** takes 31 seconds: out of the sky, once around the ring, and over the platform, facing each other.
- **The dialog.** While they come, both shout at whoever touched their egg, and each line holds a hint at a rule below. In the fight every move has a line that announces it, and some have a taunt.
- **The fight.** A raid of 24 is meant to split into two halves that talk about health all the time. Their wings beat however far away the player is, while other creatures stand still beyond 120 m. They fly all the time, drawn 4 m above the ground, and count as standing on it, like bats. Both attack whoever comes within 60 m, and whoever fights one fights both: the other one takes whoever is nearest to it. They never give up and go home, however far they are led.
- **Only for those who have beaten both** (Paul, 2026-12-29). Beating each once in its lair is enough for good. Others may come along, but both dragons go for them before anybody else, from 130 m around the ring and even if they do nothing. No threat and no taunt helps, the snapped breath prefers them too, and all damage to them is four times as high. Their pets are treated like any other. The dragon says why. Test players count as if they had beaten both, and so does debug mode.
- **They stay.** Nothing makes them leave. When nobody has fought them for 10 seconds, both are whole again and wait for the next raid. They are still there after everybody has left the zone or the server was started again. As long as they are there the egg does nothing.
- **The end.** Here they die and leave ordinary bodies. The survivor does not recover by resting, but Vox still heals herself with what mana she has. After both are dead the egg rests for 3 days, dark, and wakes 2 hours early like every lockout. That is for everybody in this world, and nobody gets a lockout of their own from it. In a [private copy](raid-copies.md) it is the other way round.

### Their moves

Apart from [Vox's heals](#vox-heals) nothing of the single fights is used here: no other spells, no summoning, no immunity against spells from afar, none of the other abilities, and not Nagafen's rule against characters above level 52. Resistances and the immunity against sleep, charm, stun and fear stay. In their lairs nothing has changed.

| Move | Whom it strikes | Damage | Notice | Every |
| --- | --- | --- | --- | --- |
| Breath | 35 degrees to both sides of where it looks, 45 m. Everybody else within 60 m gets a quarter, also under the belly | 140, less with resistance, at least a quarter of it | 1.8 s | 16 s, first at 4 s |
| Snapped breath | The head turns to somebody it is not fighting. 20 degrees to both sides, the same quarter for the others | 140, the same | 1.2 s | 24 s, first at 8 s |
| Wing buffet | 100 degrees to both sides, 20 m. Throws back | 56 | 0.9 s | 24 s, first at 16 s |
| Tail rake | Behind it, 22 m. Throws back | 100 | 0.9 s | 16 s, first at 12 s |
| Too close | Everybody within 130 m, while the two are less than 30 m apart. Begins after 1.5 s | 8% of one's own health, then 1.5% more each time: dead with the 8th | A shout | 1 s |
| Uneven | The same, while one has over 2% more health than the other, also after one has died. Begins after 3 s | 7%, then 1% more each time: dead with the 10th | A shout | 2.5 s |

- Those are Nagafen's times, counted from the start of the fight. Vox does each move 2 seconds after him. Nothing about them is random, and they come whether or not somebody stands there. A move that has to wait for a spell of hers is left out after 2 seconds. Each has [a chat line that never changes](raid-timers.md#nagafen-and-vox-in-the-arena).
- The flanks, between wings and tail, are the safe place.
- Moving them apart or bringing them level ends the last two at once.
- Neither falls below 1% while the other has more than 2%.
- Each has 22,000 health, and their bites and claws do 40% of what they do in their lairs. Until 2026-12-29 it was 25,000 health, full blows, 350 for a breath, 140 for the wings and 250 for the tail. With those the healers of a raid in ordinary gear ran out of mana after 90 seconds.

| Test raids of 24, level 50 | Won |
| --- | --- |
| Know the fight, best gear | 2 of 2, in about 130 seconds |
| Know the fight, ordinary magic gear | 7 of 9, in about 200 seconds, mostly with 0 to 3 deaths |
| New to the fight, best gear, slow to react | 0 of 6, dead after about a minute |

- Paul's aim is 9.9 of 10 for raids that know the fight and 1.5 of 10 for new ones. Both defeats in ordinary gear came from a single heal of Vox.
- Weapons that are not magic cannot hurt the dragons, so a raid in really poor gear has no chance.

### Vox heals

Paul, 2026-12-29: she heals herself as in her lair, so the raid has to take her mana from the start and keep it from her. Nothing in the dialog hints at it.

- From half her health down she casts Complete Healing (10,000 health, 400 mana, 10 seconds) or Superior Healing (about 550 health, 250 mana, 4.5 seconds), with 2,300 mana. All as at home. Of 22,000 health a complete heal is 45%, which sets off the blasts for uneven wounds at once.
- She regains 9 mana every 6 seconds in a fight, enough for one more complete heal in about four and a half minutes. After a lost fight she has all of it again.
- She begins no other move while she casts, and blows can break the spell, as with every creature.
- Her resistance to magic is high, so spells that nothing resists count most, above all the enchanter's Mana Sieve: 310 mana at level 50.
- She does not heal Nagafen, and he does not heal at all.
- An enchanter among the test players drains her first, and her half does not hurt her below 63% until that is done, or until the enchanters have no mana left and the healers have less than half of theirs. Drained like that she never got a complete heal in. Raids that brought her to half health with mana left were usually wiped out by one.

The numbers, the time of rest and the distances are choices, not checked with a raid of real players.

## Who decides what online

| | Owner |
| --- | --- |
| Whether the egg answers, when they come, the egg's rest, whether they are still there | The server. It is in its save of the zone (`EggReadyMs`, `Dragons` with the health left of each). |
| Vox's mana | The server, like that of every creature. Her spells and those that drain it tell it with `Msg.Drain`, and every game hears it with her health |
| Every move: which, when, where to, and what they say in the Arena | The server |
| What a move does to a player, their test players and pets | The player's game, from where they stand when it lands |
| What they say on their escape | Each game by itself |
| The two creatures | The server, like all others. Ids `quest_arena_nagafen` and `quest_arena_vox`, so they are never saved. |
| Which dragons a character has beaten | The player's game. The server says who gets credit for a kill. |
| Egg, arrival, escape, chest | Each game draws them. Somebody who comes later sees the arrival where it is by then. |

One message, `Msg.Egg`, goes both ways: a game sends which dragons its character has beaten, and the server sends phase, seconds since the start, and whether the egg rests. `Msg.Proven` tells the server whether the player has beaten both, on arrival and whenever that changes. The server then decides whom the dragons go for (`CombatMob.HatesUnproven`, `CombatEngine.Unproven`), and the player's own game makes the damage four times as high. `Msg.DragonMoves` goes from the server to everybody in the zone, once when a dragon gathers and once when the move lands.

## Files

| Part | File |
| --- | --- |
| Rules, places, times | `Scripts/Game/ArenaFight.cs` |
| Egg, calling, fight, messages | `Scripts/Game/GameplaySession.Arena.cs` |
| Moves, their numbers, all dialog | `Scripts/Game/ArenaFight.Moves.cs` |
| When they use them, punishments, rest | `Scripts/Game/GameplaySession.ArenaMoves.cs` |
| How test players split | `Scripts/Game/GameplaySession.BotDragons.cs` |
| How the moves look | `Scripts/World/ContentWorldRenderer.DragonMoves.cs`, `Scripts/World/DragonPose.cs` |
| Escape, arrival, chest | `Scripts/World/ContentWorldRenderer.Dragons.cs` |
| The egg's look | `Scripts/World/DragonEgg.cs` |
| Movements | `Scripts/World/DragonFlight.cs`, `Scripts/World/Animations/DragonFlight.json`, made by [tools/dragon-flight](../../tools/dragon-flight/README.md) |

## Check

`CAMP_CHECK_FEEL_ONLY=dragons` with `--self-test --zone soldungb`, `permafrost` or `arena`, and `CAMP_CHECK_ONLINE_ONLY=dragons` with two players. They need the real zones and the model `dra`. With a display the first one takes pictures named `egg-*`, `arrival-*`, `fight-*`, `move-*`, `clash` and `dragon-*`. `CAMP_CHECK_DRAGONS="best 50"` with the Arena lets a raid of test players fight them instead. That is a measurement: at level 50 a loss is no fault.
