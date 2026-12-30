# The Sleeper's Tomb

What it looks like is [further down](#the-magic). First what happens there.

## The awakening

Code: `Awakening.cs`, `GameplaySession.Awakening.cs`, `GameplaySession.Omens.cs`, `GameServer.Omens.cs`, `OmenOverlay.cs`, `Quests/sleeper/encounters/Sleeper.lua`, `Quests/skyshrine/Kerafyrm.lua`.

1. When the last of the four warders has died, the Sleeper stirs, and [omens](#the-omens) begin. Half an hour later he always wakes, as Kerafyrm. The sphere breaks.
2. In the open world this happens once. The warders and their loot never come back, and nobody lies down in his place.
3. He kills whatever stands between him and the way out, creatures and players. When he is out, dragons in other zones feel it.
4. Ten minutes later he comes to Skyshrine and kills his way through it. Afterwards it stays empty for 24 hours. If the tomb goes to sleep because nobody is there, he gets out by himself.
5. Whoever kills him on the way ends it there.

- What the world knows is in `awakening.json` beside the saved zones. It is real time, also while the game is closed.
- A private copy has an awakening of its own, six minutes after the fourth warder. A new copy starts with everybody asleep, whatever has happened in the open world, and he does not go to Skyshrine from there. Coming back into the same copy finds it as it was left.
- On a server the server decides all of it. The games see creatures, as always.
- Debug mode in a private world: `/repop` in the tomb or in Skyshrine makes it as if it had never happened.

## The omens

Paul, 2026-12-29: everybody in the world should see that something is coming and where, half an hour ahead and about every five minutes, so that they can gather and watch. Epic and dire, but never saying outright what it is.

- Seven of them (`Awakening.Omens`): the first when the fourth warder dies, then one every five minutes, the last when he wakes. They name the Eastern Wastes and Skyshrine, never him.
- They come large over the screen of everybody who is logged in, in any zone, for 14 seconds, and stand in the chat as well. Frost creeps in from the edges, further each time, with a slow far thunder. They take no clicks and leave the middle of the screen clear. Nothing flashes.
- Whoever logs in meanwhile sees the latest one.
- **Server:** counts (`GameServer.Omens.cs`), whether anybody is in the tomb or not, and sends the number of the omen to everybody (`Msg.Omen`). If nobody is in the tomb when the time comes, whoever enters in the next five minutes still sees him wake. After that he has got out by himself.
- **Private world:** the player's game counts, in every zone.
- **Private copy:** six minutes with one omen a minute, only for those in it (Paul, to be able to test it). If everybody leaves for so long that the copy goes to sleep, the six minutes begin anew.
- While he stirs, the warders do not come back. When it began is in `awakening.json`. If the server or the game was closed for more than two minutes, that time does not count.
- `CAMPCHECK_STIRS_SECONDS` makes the half hour shorter for checks on a server, and a copy's time is always a fifth of it.

## The fight

Kerafyrm is a raid for 24 players in the best gear up to the Planes of Power, and meant to be lost many times. He has 600,000 health, blows up to 6,839 and four attacks with a warning in the chat each. The times are in [raid timers](raid-timers.md).

- **Prismatic Nova**: 85% of all health within 25 m of him. Run away from him.
- **Shattered Light**, below 85% health: 85% to everybody except those within 14 m of him. Run to him.
- **Blight of Ages**, below 50%: a poison that takes 10% of all health at each tick, five times. Cure it.
- **Gaze of the Prismatic One**: 35% to whoever holds him.
- Every 50 seconds he forgets whom he hates.
- **More than 24 do not help.** Everybody who has hurt him in the last two minutes counts. With N of them each does 24/N of their damage.
- **Each death heals him** by 1% of his health.
- After 15 minutes his blows double, and every further minute adds as much again.
- He heals fully when no player has fought him for 30 seconds.

How often test raids of 24 win is in [raid tuning](raid-tuning.md#kerafyrm).

## The one breastplate

Kerafyrm drops the [Breastplate of the Sleeper](sleepers-breastplate.md) (item 90020). A world has a single one, ever, and only those who took part in the kill [may loot it](mythical-items.md). Code: `Relic.cs`, `GameplaySession.Relic.cs`, `GameServer.Relic.cs`.

- It counts when somebody loots it, not when it drops. Until then every Kerafyrm who dies leaves one, in the open world and in private copies. If it rots, the next one drops it again. If two lie there at once, the first who takes one has it, and the other vanishes.
- It is Magic and Lore, never No Drop. It can be traded, sold to other players, dropped and lost. If it is destroyed, it is gone.
- **Server:** games only ask for it. The server notes who has it in `relic.json` before it gives anything, sends it like everything else that it [owes](duplication.md), and tells everybody who has it and since when, for the [description](tooltips.md#mythical-items).
- A second note lies outside the server's folder, in `once/<world>.json` of the server's user folder. After an old backup has been put back, the server looks through its characters, zones and debts. If nobody has it, it goes to the same player again.
- When the host undoes a character, it is neither doubled nor lost.
- The debug tools can't give one on a server. A game master can only give the one of a kill, to somebody who took part.
- **Private world:** the same note, beside the saved zones. `/repop` does not clear it.
- Checks: `CAMP_CHECK_FEEL_ONLY=relic` alone, with the awakening, the sphere and a private copy; `CAMP_CHECK_ONLINE_ONLY=relic` with two players, a killed server and an old backup, and with `CAMP_CHECK_RELIC=omens` for the omens in two zones, a killed server and a private copy. Both with `--self-test --zone sleeper` and the real zone. `CAMP_CHECK_BATTLES_ONLY=sleeper` and `skyshrine` play his way out and the rampage, with `:server` on a server and `:help` with somebody who kills him.

## The magic

The altar and the orb in the Eastern Wastes, the sphere around the Sleeper, the Sleeper and the crystals over his four warders. Code: `TombMagic.cs` (shared parts and `WardWatch`), `ShrineOrb.cs`, `WardDome.cs`, `SleeperLook.cs`, `WardCrystals.cs`, `Shaders/ward_*.gdshader`. All of it breathes together, once in seven seconds (`TombMagic.Breath`).

- **Altar** (door 44 of `eastwastes`, model `SHRINEGLOBE202`): a round orb one looks into, with a halo, runes and glowing bands on the ribs, power that climbs them, motes, mist and two lamps. Sizes and ribs come from EverQuest's model when it loads. Pictures the code doesn't know stay as they are painted. Shape, collision and the click are unchanged.
- **Sphere** (door model `SLFF200` in `sleeper`): a smooth shell in place of the flat faces, with three rings of runes. It is weaker for each warder that is dead (45% are left without any). When the Sleeper wakes it breaks within five seconds and stops nobody any more.
- **Sleeper** (NPC 128094, model `pri`): the model was extracted with see-through pictures (`_ta`), so only part of him was drawn. `SleeperLook.Mend` takes the whole pictures for every creature with this model, also Aerin`Dar and the Bestiary. `Shine` gives the Sleeper and Kerafyrm the shimmering scales.
- **Crystals** (material `slgemtop1` in `sleeper`): one over each warder in its own color (Nanzata violet, Ventani ice green, Tukaarak silver, Hraashna azure) and one over the Sleeper. Light falls on the dragon and currents run to the middle one. When a warder dies its crystal flickers and goes dark; it shines again when the warder is back.
- **Online:** nothing is sent. `WardWatch` looks twice a second at the creatures, which the server sends anyway, so everybody sees the same, also in a private copy. Before they have come it shows nothing dead, and in the first two seconds nothing fades, so whoever arrives late finds the tomb as it is.
- **Checks:** `CAMP_CHECK_FEEL_ONLY=tomb` with `--self-test` and `--zone eastwastes` or `sleeper` (real zones; any other zone must have none of it). `CAMP_CHECK_HOUR`, `CAMP_CHECK_VIEWS` (`front,near,orb,side,far` or `dome,low,sleeper,scales,wing,crystal,warder,middle,hall,dark,breaking`), `CAMP_CHECK_NO_TIMING=1`, `CAMP_CHECK_TOMB_ASLEEP=1` (without death and waking), `CAMP_CHECK_TOMB_CLIP=<view, death or wake>` with `--fixed-fps 12` saves frames. `CAMP_CHECK_ONLINE_ONLY=tomb` with `--zone sleeper` does it on a server, where the second player kills a warder; it needs `gfaydark` too.
- Without EverQuest's own archives, `tools/dev/make_stand_in_shrine.py` makes up the altar and the sphere.
- Not done yet: EverQuest's own altar and sphere were not seen with the new look, only made-up ones of the same names, and the cost on a real graphics card is not measured.
