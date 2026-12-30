# Terrorantula's loot

Twelve pieces of gear and two consumables that EverQuest never had, made for [Terrorantula](terrorantula.md). Paul chose them on 2026-12-29, at about the power of what Nagafen and Vox drop. [The Breastplate of the Sleeper](sleepers-breastplate.md) stands in the same file.

## What he drops

| Group | Each kill |
| --- | --- |
| Gear | 1 to 3 different pieces, 1.8 on average: three rolls of 40%, at least one |
| Consumables | 2 or 3 Preserving Cocoons, or 1 or 2 Shared Silks |
| Terrorantula Silk | 20, from the start, since the smaller named spider is gone (Paul) |
| As in EverQuest | Gargantuan Tarantula Leg 87.5%, Gargantuan Tarantula Heart 12.5% |

## The items

All gear is Lore and No Drop, except the Egg Sac, which is only Lore.

| Item | Effect |
| --- | --- |
| Idol of the Terrorantula | A spider's body for 20 minutes, with the [walking legs](terrorantula.md#the-legs). Webs cannot hold it, spiders leave it alone until attacked, it cannot cast. Level 45, every 5 minutes, used from the bags |
| Silk Spinneret (ranged) | For 8 seconds the wearer leaves web on the ground. Creatures that follow through it are 40% slower for 6 seconds. Not raid bosses. Every 3 minutes |
| Boots of the Waiting Hunter | After 10 seconds in one spot, creatures notice the wearer only from half as far. Not raid bosses and guards |
| Fang of the Burrower (piercing 10/26) | One hit in four lays an egg. Eight hatch for 160 damage, on one creature at most every 45 seconds, whoever laid them |
| Severed Leg of Terrorantula (two-handed 27/43) | Ties the target to the nearest other enemy within 15 m for 12 seconds. A quarter of the damage passes on, at most 500 for each web |
| Carapace of a Thousand Hairs (shield) | Below half health, enemies within 6 m miss 20% more often for 10 seconds, raid bosses 10%. Once a minute |
| Silk Distaff (healers) | Half of what a heal does too much becomes silk that takes up to 150 damage within 30 seconds. Not together with runes |
| Rod of the Brood Mother (two-handed, casters) | A creature that dies with a spell of the wearer on it leaves a terrorantuling that fights for 45 seconds. Three at most, none from gray creatures |
| Shed Skin Tunic | A deadly blow hits an empty skin. The wearer stands 5 m away with a tenth of the health, the enemy is busy for 4 seconds, except raid bosses. Every 30 minutes |
| Webspinner Gauntlets | Drags the target from up to 25 m to the wearer's feet. It is angry and its friends come along. Not raid bosses. Every 90 seconds |
| Eight-Eyed Visor | Everything that moves within 30 m sends ripples over the ground, behind walls and unseen too |
| Silken Egg Sac (bag, 10 places, large, half weight) | Stays with a dead player with all that is in it, if it lies in one of the main places of the inventory |
| Preserving Cocoon | A group member within 20 m cannot be hurt or act for 6 seconds, then gets 40% of their health. Once in 10 minutes for the same person |
| Shared Silk | Ties two group members for 3 minutes. A fifth of the damage of either goes to the other. Snaps at 30 m, or before it would kill |

The cap of 500 for a web of the Leg is Claude's, so that a raid cannot kill a second boss through it.

## Balance

Measured with test players, not with a raid of real ones:

- The Fang's eggs are 1 damage a second, 8% of a rogue's.
- The Carapace spares a tank who fights a boss 3% of the blows.
- Three terrorantulings together do 25 damage a second.
- Terrorantula falls to 24 players in 245 to 254 seconds when everybody wears a weapon, shield and tunic from here, and in 240 to 249 without.

## Online

The server owns the creatures: eggs, webs between creatures, the trail's snare, the drag, and who is busy with a skin. Each player's game owns its character: waits, cocoon, silk, threads, the shed skin, and its terrorantulings as pets. `Msg.Drag` asks the server for the drag, `Msg.Gear` shows webs, skins and cocoons to the others, and `AidKind.Cocoon`, `Tie`, `Untie` and `SilkShare` go to one friend. A heal tells whether the healer holds a Distaff. The ripples are only in the wearer's game.

## Looks

- Five held models of this game's own in `Models/RaidGear`: 48 to 74 triangles with textures of 16 to 32 pixels, like EverQuest's. `tools/raid-gear/models.py` draws them. They are built into the game, so nobody has to extract anything.
- Armor is EverQuest's own, tinted: tunic #655741, boots #5F4D3E, gauntlets #EDB298, visor #CDACA0. Paul had the leather made darker twice.
- Icons are EverQuest's.

## Files

`RaidGear.json` (items, spells, loot; own numbers from 90001), `RaidGear.cs`, `CombatEngine.RaidGear.cs` (rules), `GameplaySession.RaidGear.cs` (world and messages), `SilkMarks.cs` (webs, cocoons, ripples).

## Checks

- `CAMP_CHECK_ITEMFX_ONLY=gear`: every rule, the balance numbers.
- `CAMP_CHECK_FEEL_ONLY=raidgear`: in a private world. `CAMP_CHECK_ONLINE_ONLY=raidgear`: two players on a server.
- `CAMP_CHECK_BOTS_ONLY=sizes:run::3:35144` with `RAID_SIZE_SILK=all`, or item numbers: the raid in this gear.
- `CAMP_CHECK_LOOKS=held` with `CAMP_CHECK_HOLD_MODELS=it99001,it99002,it99003,it99004,it11099`: the models in a hand.

Not tried: the idol's size on the real spider model, and the webs and ripples on a real graphics card.
