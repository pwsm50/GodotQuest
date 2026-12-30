# Test players

Test players are other characters you can summon to try group and raid play alone. They fight whatever mobs are near, with the abilities of their class. The commands work without debug mode, in the private world and [on a server](online.md#test-players). Stand on solid ground.

| Command | What comes |
| --- | --- |
| `/bot` | One test player of a random class |
| `/bot 3 medium 20 cleric monk` | Three, in medium gear, level 20, of those classes in turn |
| `/summongroup medium 30` | A group of five with a free spot for you |
| `/summongroup best 50 warrior cleric bard` | The classes you name first, and a sensible mix for the rest |
| `/summonraid best 50` | A full raid that you lead: 23 test players with all 14 classes. Test players already here leave first. In a private world the 23 of your [test guild](dkp.md#in-a-private-world) come |
| `/summonraid small medium 50` | You and 11 of them, for the smaller bosses |
| `/bot list` | Health, mana, level, gear and what each one is doing |
| `/bot hold`, `/bot hunt` | Stop pulling mobs, start again |
| `/bot clear` | All leave |

Gear is `basic`, `medium` or `best`. Level is 1 up to the highest that the open expansions allow. After the count of `/bot`, words may come in any order. Without them you get basic gear and your own level, but at least 6. At most 23 of your test players can be present, and 138 of all players on a server. In a private raid they count as players, so those for whom there is no room stay behind.

## Gear levels

Up to level 50 the gear is classic, whatever is open. From level 51 every slot gets what the open expansions have, up to the Planes of Power.

| Gear | Up to level 50 | From level 51 |
| --- | --- | --- |
| Basic | A plain set of leather or raw silk, with rusty weapons | The same |
| Medium | Fine steel and crafted sets, plus drops of creatures up to level 35 | Drops of ordinary creatures at least five levels below the wearer, never of raid bosses |
| Best in slot | Planar class armor and the best classic drops, raid bosses included | The best of everything: raid drops, quests, epics and crafts |

`SummonGear` chooses by simple scores for fighters and casters: health, mana, armor, the main stats, haste, weapon damage and, from level 51, resistances. It is a good set, not a list checked against the players of the time. Fighters get a weapon for one hand and something in the other, and rogues something to stab with. A low-level character wears the same set, so best in slot at level 10 is far stronger than anyone was.

A warrior in best gear has about 2,700 health at level 50, 4,200 at 60 with Kunark, 5,100 with Velious, 5,400 with Luclin and 7,500 at 65 with the Planes of Power, before buffs.

`ItemSources.json` lists the first expansion that has each item and the lowest level of an ordinary creature that drops it. After a change to loot, quests or recipes, write it again with `CAMP_CHECK_QUESTS_ONLY=supply:gear=<file>` and `--self-test`.

## Behavior

- Everyone in one group or raid shares a camp and one enemy to bring down first. When health, mana and buffs are up, one of them pulls a visible mob from within 60 m, up to three levels above the group. A raid goes six levels higher, and with 12 or more, you included, also takes on raid bosses up to 20 levels above. It takes a boss only from within 35 m, since one that is led 60 m from its home goes back and heals. A single test player roams and fights alone.
- Against [both dragons in the Arena](dragon-flight.md#their-moves) a raid splits its groups into two halves. Each holds its own dragon far outside, and stops striking when that one is hurt more than the other.
- Tanks hold and taunt, healers heal by need, enchanters, bards and necromancers put extra mobs to sleep, and wizards and others root them if nobody can. Everyone buffs the group and then the raid, you included once you have joined. Casters slow, snare and curse the enemy and hold back when they are about to draw it away from the tank. Pets fight along. Bards sing one melody in battle and one at rest.
- Until you join, they leave alone whatever is after you, so step back from an aggressive mob you summon for them. An area spell of the mob that hits them brings them into the fight, unless you have already hurt it.
- Once you join, the camp follows you, the group helps with what you attack, and `/assist Name` targets what someone fights. Click a test player to cast your healing and buffs on them.
- Against a raid boss they first cast the resistance spells that fit its attacks, and a bard sings a resistance song.
- They know every ability of their class up to their level, but do not use lull, charm outside big fights, invisibility and other utility skills, area sleep or item clicks.
- A mob fights whoever it hates most. Damage, healing and harmful spells raise threat, and a taunt goes to the top. If the one it is after dies or feigns death, it turns to the next. Ordinary mobs near a test player attack them as they do you.
- The kill of your own group or raid gives you experience, divided by its size, plus faction and loot. If you did no damage and are more than 100 m away you get no experience. Kills of strangers give you nothing.
- They recover health and mana by [the same rules as you](combat-movement.md#rest). The wounded sit between fights. That does not show on their models.
- They get up again ten seconds after the fight is over, at the camp. The ten seconds begin when nothing fights the band any more, so nobody comes back during a fight without another player's resurrection. They leave on logout or zoning, and are never saved. Only a travel spell for the group, cast by you or by a friend, takes those in the group along who stand close enough. They keep their gear, health, mana, spells and place in the group. A pet stays behind. They can get stuck on complex terrain, since there is no full path planner.

## How long fights take at level 50

Measured in `BotFightChecks` on 2026-12-27, before and after creatures' armor, resting, the [class spells](class-spells.md) and Double Attack were brought in line with EverQuest. Times vary by about a fifth from run to run.

| Fight | Before | After |
| --- | --- | --- |
| Raid of 23, basic gear, practice boss of 60,000 health | 517 s | 293 to 349 s |
| The same in best gear | 323 s | 147 to 156 s |
| Raid in best gear, Lord Nagafen (32,000) | 367 s | 130 to 139 s, but 205 to 345 s and now and then a loss since players have EverQuest's health and mana |
| Raid in best gear, Cazic Thule (32,000) | not killed in 300 s, 7 deaths | 114 to 127 s, 2 deaths |
| Group of 5 in best gear, fire giant warrior (about 14,000) | 402 s | 136 to 193 s |
| Group of 5 in best gear, four mobs of 3,750 at once | 3 killed in 400 s | all in 228 to 253 s |
| The same in medium gear | 2 killed in 400 s | 3 |
| The same in basic gear | 2 killed in 400 s | 2 or 3 |

Mana sets the pace of small groups now. Real level 50 spells cost 200 to 400 mana, and a caster in basic or medium gear has about 1,400.

Test players buff only as far as they still have half of their mana for the next fight, healers two thirds. Everyone gets health, speed and mana buffs, fighters also haste and strength, and tanks armor.

## Raids against later bosses

These times are older than [the tuning for 24 players](raid-tuning.md), with EverQuest's numbers.

Measured on 2026-12-28, before players got [EverQuest's health and mana](balance.md#health-and-mana), with `CAMP_CHECK_BOTS_ONLY=laterraid`, one boss at a time on open ground without its helpers or its own zone. One run each. The raids of 47 and 71 are from the time when a raid could hold 72.

| Boss | Raid | Time | Deaths |
| --- | --- | --- | --- |
| Trakanon (32,000 health) | 23, medium, level 60 | 244 s | 24 |
| Trakanon | 23, best, level 60 | 53 s | 1 |
| Lord Yelinak (500,000) | 47, best, level 60 | 295 s | 0 |
| Vulak\`Aerr (900,000) | 71, best, level 60 | 494 s | 0 |
| Lord Inquisitor Seru (1,025,000) | 71, best, level 60 | 340 and 387 s | 71 and 134 |
| Lord Inquisitor Seru | 71, medium, level 60 | Not killed in 600 s | 335 |
| Rallos Zek (750,000) | 71, best, level 65 | 122 s | 0 |
| Quarm (1,700,000) | 71, best, level 65 | 395 s | 0 |

Those who fall get up again ten seconds later, once nothing fights the raid. A raid that is wiped out therefore comes back, which is why there can be more deaths than members. The boss kept its wounds in between, so against Seru they won only on a second or third try.

Seru feels only bane weapons. Fighters in medium and best gear take the best ones of the open expansions against such a creature and their own again after the fight. The look in their hands does not change.

23 of them in a fight take 2 to 3 ms of each frame on the test computer, without drawing it.

## Groups and raids

- Say has a 30 m radius and combat text a 20 m radius, including floating numbers. Your own fights always show, at any distance. Group and raid chat are zone-wide. Use `/g` and `/rs` or `/raid`. Chat filters include Raid.
- `/invite Kessa` starts a group. `/raidinvite Orlen` starts a raid with your current group. Both commands accept the current target if no name follows. Right-click a bot's target frame for the same choices. `/groupcreate` and `/raidcreate` start solo. Bots automatically accept. Membership lasts for the zone session.
- `/summonraid` puts you in the raid at once, as its leader. `/summongroup` brings five grouped test players with one free spot, and there you do not join by yourself. Send any of them a tell that contains the word invite, such as `/tell Orlen invite please`. The leader of that group invites you. In a raid whose group is full, the raid leader invites you to the raid instead. An ungrouped test player starts a group with you. A window then offers Join Group or Join Raid, and Deny Invite. It closes by itself if the spot is gone. Other NPCs answer that they are not in a group.
- For a whole-party invite, try `/bot 3`, `/bot group Orlen Tavin`, `/invite Kessa`, then `/raidinvite Tavin`. Orlen accepts on behalf of both bots. Existing groups take an empty raid group where possible. The full party must fit together.
- Groups hold six, raids four groups and 24 in all, because every raid boss is [tuned](raid-tuning.md) for that many at most. A star identifies a group leader and a diamond the raid leader. The raid leader can drag members between groups, drop on a member to swap when full, and right-click a member to appoint group leaders or remove raiders. `/groupleader Name` promotes within the current group of the named player.
- Group leaders use `/kick Name` for their own members. Removed raiders remain ungrouped until moved or invited into a group. A group leader in a raid can invite outsiders to their own group while the raid has room. Only the raid leader can use `/raidinvite` and `/raidkick Name`. `/raiddisband` preserves parties. `/leave` exits the group and the raid, as does Leave group or Leave raid in the right-click menu of your own target frame. The next member in line takes over a free lead. A group or raid of one ends.
- Right-click the raid window or use `/raidloot leader`, `/raidloot roundrobin`, `/raidloot free`, `/raidloot random` or `/raidloot roll 100`. `/raidloot dkp` lets a guild bid its points, see [DKP](dkp.md). In a private world the members of your test guild bid too. Policies apply to new kills. Each corpse is one award including coin. Leader assignment uses the loot window dropdown and blocks bulk collection. Free for all is the default. Bots wait 10–20 seconds to claim leftovers. Rolls are independent from 1 through the selected maximum with a random tiebreak. Awards to temporary bots go to their own temporary inventory and wallet. They disappear with the bots. Disbanding releases unclaimed loot for normal collection.
- Drag a side or corner of the raid window to rearrange it. Groups wrap from one to four side by side, and members from one to six side by side within a group. The rows never change size. Raiders without a group are in a red box below. The raid leader moves the window by the space around the members, everyone else by any part of it.
- PartyRoster enforces permissions, GameplaySession.Parties connects chat and target actions, GameplaySession.Invites answers tells and summons parties, PartyWindows builds frames and drag targets, and LootLedger handles distribution. PartyChecks runs inside BotChecks and covers thresholds, invites, roles, full group swaps, disbanding, loot, invites and changes of leader. CAMP_CHECK_PARTY_ONLY=1 with the self-test runs it alone, works both windows with real pointer events, and captures them when there is a display. On a server, `GameServer.Parties.cs` keeps the groups.

## Development

`CombatEngine.Party.cs` holds threat and help between characters. Each test player has a `CombatEngine` of their own, and all share the zone's `CombatMob` objects. `CombatMob.Holder` is the engine the mob is after, null for the player, and only that engine moves the mob's timers. `GameplaySession.Bots.cs` summons them, `GameplaySession.BotTactics.cs` decides what they do and `SummonGear.cs` dresses them. Actors stay outside `Content.Npcs` and the save. `GameplaySession.BotTravel.cs` hands those who travel along from one zone's session to the next. Checks: `CAMP_CHECK_WORMHOLE=fellows` and `CAMP_CHECK_ONLINE_ONLY=fellows`, both with other zones to go to.

`CAMP_CHECK_BOTS_ONLY=1` with the self-test runs `BotFightChecks`: groups of every class at each gear level, the player in a group, raids against a practice boss, and real creatures as `/summonmob` brings them. Set it to `gear`, `later` (what every class wears with each expansion), `laterraid`, `later:<boss>:<command>:<expansion>` such as `later:Quarm`, `speed`, `classes`, `player`, `raid` or `named` for one part. `CAMP_CHECK_GFAY_ONLY=1` runs the shorter `BotChecks`.
