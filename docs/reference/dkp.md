# DKP: points for raiding, and bidding for loot

A guild gives points (DKP) to those who raid, and its loot goes to whoever bids the most of them. The records follow [OpenDKP](https://opendkp.com/): raids with awards, items with winner and price, adjustments, and each member's share of the raids of the last 30 and 90 days.

## For players

**Setting it up.** The raid leader picks "DKP bidding" in the raid window's menu, or types `/raidloot dkp`. They must be in a guild. It is that guild's points that count, also after another raider becomes leader.

**Who decides.** The rank permission "Keep the DKP" lets a member see all bids, confirm winners and award points. "Change the rules for DKP" lets them change the rules and name trackers. A single member can be made tracker with "Make tracker" in the DKP tab, whatever their rank. In guilds from before this, ranks that may remove members keep points, and Senior Officers may also change the rules.

**When something dies.** Its items appear in the loot window of every raider in the zone, with a clock and a field for a bid in place of the automatic options. Members see their own bid. Those who decide see all bids as they come, with what each bidder has. By default a boss's items are up for bids, and from other creatures whatever is magic, Lore, No Drop or Mythical. The rest lies on the corpse for everybody. Coins are split among the raiders in the zone.

- A bid can be changed or taken back until the clock ends. Nobody can bid more than they have, and nobody can bid on a Lore item they own.
- Raiders outside the guild cannot bid, but can be given an item.
- [Mythical items](mythical-items.md) only go to those who took part in the kill, and cannot be released. A game master can count somebody in who lost the connection (`gmfought`), also while the raid bids.

**The final say.** When the clock ends, or with "Close bidding", bids are cut off and the highest bidder is filled in with their bid as the price. Nothing is given before somebody presses Confirm. They can choose another raider or price first, add 30 seconds, let everybody bid again, or release the item for everybody. "Release unwanted" does that with all items nobody bid on. The item goes straight into the winner's bags, also after they left the zone or logged out.

**Awards.** "Award DKP" in the loot window or the DKP tab, or `/dkp award`, lists everybody in the raid, ticked. The first page is for a zone, a start or a time, and can be used as often as needed. Each boss killed gets a page of its own, with its own amount and those who took part ticked. Amounts are remembered for the next time that zone or boss comes up. A given award can be opened again to add latecomers or change the amount.

**Bosses.** The Bosses page of the DKP tab says, zone by zone, which bosses earn points and how many. All count until somebody clicks them away. A boss without an amount of its own is worth "DKP for every boss without its own amount", or else what it was given last time. Changes there count at once.

- "Award boss kills automatically" on: everybody in the guild who took part gets the points the moment the boss dies.
- Off, or when the boss has no amount yet: the award window opens for whoever keeps the points, with that boss filled in. It closes after the award.
- Whoever hurt, angered or healed against the boss took part, and so did every raider within 200 m, even for a moment. Dying, leaving the raid or losing the connection afterwards changes nothing.

**The DKP tab** (G, or `/dkp`) shows everyone's points, what they earned and spent, and their attendance.

- History: each gain and loss of one member, with the balance after it.
- Raids: who got what for how much, and what was awarded. Those who keep points can change a price or take an entry back, and put it back again.
- Rules: whether members see everybody's points, whether bidding begins at once, seconds to bid, the lowest bid, a reminder to award every so many minutes, what is up for bids, and decay (a percentage of everybody's points).

With hidden points, members see only their own. Others' prices are left out of the guild's messages too. The server never sends them.

## In a private world

Guilds and DKP work the same way, so a raid leader can try everything alone:

1. `/testguild` founds "Test Guild" (or `/testguild Name`) with 23 test players, each with some DKP, and 500 for you. If you have a guild already, they join that one.
2. `/summonraid best 50` brings those same 23, with you as raid leader.
3. `/raidloot dkp`, then kill a boss, for example one from `/summonmob`.

One to four of the test players who can use an item bid for it. What they win lasts until they are dismissed. A Mythical item is not up for bids in a private world, it goes to whoever takes it. A server has no test guilds: test players there belong to no guild.

## For whoever changes the code

- `Scripts/Net/Dkp.cs`: the book (`DkpBook`), the rules and what games get to see. `GameServer.Dkp.cs`: every wish is checked there (`ActOnDkp`). The buttons a game hides are only a courtesy.
- One file per guild, `dkp-<guild>.json`, with rules, trackers, raids, entries, the items still up for bids and the kills. A balance is never stored: it is the sum of the entries.
- `SharedZone.Auction` gets the loot of a kill before it belongs to anybody. `Deliver` sends it through the ledger ([duplication](duplication.md)). Who gets an item is written with the number of their ledger (`DkpLot.Sold`, `Due`) before it is sent, so `OpenDkp` can tell after a crash whether it was.
- In a private world the game runs this same server code for itself, without a port or zones: `GameServer.Alone.cs`, and `GameplaySession.Hall.cs` for the talk between the two. Its files are in `guilds` beside the world's saves. Test players of a guild have ids that begin with `test-`.
- `CountKill` settles what a dead boss earns. Who took part comes from `SharedZone.WatchFights` on a server and `GameplaySession.WatchBosses` alone, with the same rules. `_raidedWith` still knows raiders who are gone. `BossBook` lists the bosses of each zone.
- Items from other games never may be No Drop (`Inventory.Sound`). Only `DropNews.Won` reads them with `bound`, in the winner's game, for test players and in `SaveAudit`.
- Mythical items keep the records of `GameServer.Relic.cs`: `Auction` notes the kill with `Slain`, and confirming goes through `LootMythical`.
- Windows: `LootWindow.Bids.cs`, `DkpWindow.cs`, `GuildWindow.Dkp.cs`, `GuildWindow.Bosses.cs`. The game's side: `GameplaySession.Dkp.cs`.
- One raid is one page in the book, across all zones. A raid that forms within three hours of the last entry continues that page, unless it belongs to another raid that is still together.
- Check: `CAMP_CHECK_FEEL_ONLY=dkp` with `--self-test --zone permafrost` for a private world. `CAMP_CHECK_ONLINE_ONLY=dkp` with `--self-test --zone permafrost`, about a minute: three players, one evening from the first award to a killed server. `CAMP_CHECK_RELIC=dkp` with `CAMP_CHECK_ONLINE_ONLY=relic --zone sleeper` bids for the Sleeper's breastplate.
