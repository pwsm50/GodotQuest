# Raid bosses

22 creatures in the launch zones are raid bosses. They fight as they did around March 2000, just before Kunark. Evidence, conflicts and choices per boss are in [the research](../research/raid-mobs/README.md).

Their health and blows are not EverQuest's: every raid boss is tuned for 24 players at most, or 12. See [raid tuning](raid-tuning.md), also for stuns and fears.

The 168 bosses of the later expansions are [found by the data](later-zones.md) and use the general rules only.

Terrorantula in South Ro is a 23rd, made after EverQuest II: [Terrorantula](terrorantula.md).

Nagafen and Vox do not die in their lairs but fly away, and can be fought together in the Arena: [Nagafen and Vox in the air](dragon-flight.md).

## Where the parts are

| Part | File |
| --- | --- |
| Which creatures are raid bosses, and what differs from the class data | `Scripts/Game/Combat/RaidMobs.cs` |
| Death touch, calls across the zone, throwing the player | `Scripts/Game/Combat/CombatEngine.Raid.cs` |
| Shouts, thrown and frightened players in the world | `Scripts/Game/GameplaySession.Raid.cs` |
| Breath, roar, lifetap, procs, summoning, enrage, immunities, resists | [Mob classes and abilities](mob-classes.md) |

A boss is known only by its type id (`NpcDef.NpcTypeId`), because later versions share its name. The spawn data needs no mark: the game sets `IsRaidBoss` itself, which turns on the 60 m leash. Terrorantula has 240 m (`LeashMeters`).

## Rules

- **Death touch.** The boss shouts the player's name, or that of the pet holding its attention, and does 20,000 damage. Next to the boss nothing helps. Farther away magic resistance can save the player. Cazic Thule and Innoruuk do it every 30 seconds, the others every 45. The first comes after one interval, except that the Keeper of Souls opens with it.
- **Cazic Thule's plane.** Attacking the dracoliche, Dread, Fright or Terror starts his death touches from anywhere in the plane. Attacking him calls every creature to him, again every five minutes. In peace he threatens the zone every ten minutes and nearby minions answer.
- **Thrown.** Avatar Power throws the player about 40 m back. Gravity Flux throws them about 30 m up. Both speeds are estimates. A pet that holds the boss's attention takes the spell instead.
- **Fear.** A frightened player runs, mostly away from the nearest enemy. This holds for every creature's fear.
- **Summoning.** A creature summons the player only after losing more than 10% of its health to them. This holds for every creature that summons.
- **Nagafen and Vox pick their fights.** Once Kunark is open they send everyone above level 52 away, Nagafen to Lavastorm and Vox to Everfrost: whoever comes into the lair, and once a second everyone they are angry at, wherever that person stands. So it was from the patch of 22 June 2000 on. Their quest scripts do it, which wait for Velious in the original and for Kunark here. The scripts also bring both dragons back at once when they are pulled some 40 m from their beds. On a server each player is looked at alone. Test players are not sent away.
- **Never:** rampage and flurry, which came later.

## Conversations

The words are in `Scripts/Game/Content/CreatureTalk.cs`, with [their sources](../research/raid-mobs/sky.md#conversations). Target the creature within 14 m and type in the chat window, or hail with H. A creature that is fighting does not listen.

- **Gorgalosk** does not attack first. Hail him, then "The lunatic sent me", "I want these cursed markers" and "What strange things?". The last one makes him attack. The answers can be clicked or typed.
- **Sirran the Lunatic**, the one who appears when Bazzt Zzzt dies on the sixth island, brings the Sister of the Spire on the seventh. Say "I am one with the wall" backward: `llaw eht htiw eno ma I`. The emulator's `llaw eht htiw eno I ma` works too. This one has to be typed, and he ignores a normal hail. He answers `citanul eht narris, liah`. He leaves after 20 minutes. If the Sister dies while he is there, he can call her again, as in the script.

Every island's Sirran also trades [keys for the runed platforms](plane-of-sky.md).

The other Plane of Sky bosses follow [the chain of deaths](zone-populations.md#scripted-arrivals).

## Not in the game yet

- Landing after Gravity Flux hurts like any fall, see [survival](survival.md#falling).
- The breath does the same damage at any distance.
- WhirlBolt roots and burns but does not lift.

## Checks

`CAMP_CHECK_RAID_ONLY=1` with `--self-test` checks every rule without assets. In place of the 1, a zone with researched spawns brings each of its bosses twice, through its chain of deaths where it has one, and compares level, health, hits, spells, temper and timer. In the Plane of Fear it also checks that Cazic Thule's return refills the plane and that he calls all of it, and in the Plane of Sky both conversations, every key trade and every platform. `CAMP_CHECK_QUESTS_ONLY=1` checks whom Nagafen and Vox send away, and `CAMP_CHECK_ONLINE_ONLY=banish` checks it on a server. `gfaydark` checks throwing and fear.
