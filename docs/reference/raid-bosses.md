# Raid bosses

22 creatures in the launch zones are raid bosses. They fight as they did around March 2000, just before Kunark. Evidence, conflicts and choices per boss are in [the research](../research/raid-mobs/README.md).

## Where the parts are

| Part | File |
| --- | --- |
| Which creatures are raid bosses, and what differs from the class data | `Scripts/Game/Combat/RaidMobs.cs` |
| Death touch, calls across the zone, throwing the player | `Scripts/Game/Combat/CombatEngine.Raid.cs` |
| Shouts, thrown and frightened players in the world | `Scripts/Game/GameplaySession.Raid.cs` |
| Breath, roar, lifetap, procs, summoning, enrage, immunities, resists | [Mob classes and abilities](mob-classes.md) |

A boss is known only by its type id (`NpcDef.NpcTypeId`), because later versions share its name. The spawn data needs no mark: the game sets `IsRaidBoss` itself, which turns on the 60 m leash.

## Rules

- **Death touch.** The boss shouts the player's name, or that of the pet holding its attention, and does 20,000 damage. Next to the boss nothing helps. Farther away magic resistance can save the player. Cazic Thule and Innoruuk do it every 30 seconds, the others every 45. The first comes after one interval, except that the Keeper of Souls opens with it.
- **Cazic Thule's plane.** Attacking the dracoliche, Dread, Fright or Terror starts his death touches from anywhere in the plane. Attacking him calls every creature to him, again every five minutes. In peace he threatens the zone every ten minutes and nearby minions answer.
- **Thrown.** Avatar Power throws the player about 40 m back. Gravity Flux throws them about 30 m up. Both speeds are estimates. A pet that holds the boss's attention takes the spell instead.
- **Fear.** A frightened player runs, mostly away from the nearest enemy. This holds for every creature's fear.
- **Summoning.** A creature summons the player only after losing more than 10% of its health to them. This holds for every creature that summons.
- **Never:** rampage and flurry, which came later.

## Not in the game yet

- Falling does no damage, so Gravity Flux only costs its own damage and time.
- The breath does the same damage at any distance.
- WhirlBolt roots and burns but does not lift.
- The Sister of the Spire never comes, because the riddle spoken to Sirran is missing. The other Plane of Sky bosses follow [the chain of deaths](zone-populations.md#scripted-arrivals).
- Gorgalosk attacks only when attacked. His conversation that ends in a fight is missing.

## Checks

`CAMP_CHECK_RAID_ONLY=1` with `--self-test` checks every rule without assets. In place of the 1, a zone with researched spawns brings each of its bosses twice, through its chain of deaths where it has one, and compares level, health, hits, spells, temper and timer. In the Plane of Fear it also checks that Cazic Thule's return refills the plane and that he calls all of it. `gfaydark` checks throwing and fear.
