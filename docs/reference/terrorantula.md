# Terrorantula

The named spider of South Ro is a raid boss made after the one in EverQuest II. Type 35144, at his old place.

## The fight

The only source found is [his page on the EverQuest II wiki](https://eq2.fandom.com/wiki/Terrorantula).

| From EverQuest II | Here |
| --- | --- |
| Level 64, for four groups | Level 50 (Paul's choice), [tuned](raid-tuning.md) for 24 players |
| Forgets everybody every 60 seconds | The same. All hate falls to the least, and the fight goes on |
| Poison damage and stun, about every 45 seconds | "Paralyzing Venom" on whoever holds him: 900 damage and 4 seconds of stun, times the tuning |
| Venomous cloud around him | "Venomous Cloud", 25 m, every 30 seconds, poison over time that can be cured. See below |
| Warriors cannot taunt him, a Bruiser tanks him | Warriors cannot. Everybody else who can taunt may. The nearest to a Bruiser is a Monk |
| Can be stunned right at the pull | In the first 10 seconds of a fight |
| Resists spells on the mind | Immune to mesmerizing, charm, fear, pacifying and snares |

### The cloud

It decides the fight.

- He swells with venom and gurgles. Four seconds later the cloud bursts, 25 m around him. Everybody within 130 m sees the warning. All his attacks come at [fixed times, each with its own noise](raid-timers.md).
- It cannot be resisted. Blows, kicks and silence do not break it off, only a stun in the first ten seconds.
- Whoever is caught loses 45% of all health every six seconds, three times. One cure of poison ends it.
- So everybody but the one who holds him runs out when he swells, and the healers cure whoever was caught.

He stands still while he casts, so forgetting whom he hates cannot carry the cloud into those who step out.

A raid that knows this wins even in poor gear, and a raid that is new to it dies even in the best. That is Paul's aim for his own raids: about 9.9 of 10 and 1.5 of 10, or a little less.

| Test raids of 24, level 50 | Won |
| --- | --- |
| New to the fight, best gear, slow to react | 0 of 16 |
| Know the fight, poor gear | 4 of 4, in about 230 seconds |
| Know the fight, ordinary gear, slow to react | 4 of 4, in about 140 seconds |

In exchange he has 40% less health than before and hits 60% weaker.

Filled in, because the page is silent: the numbers of his spells, his noises, 25 m, the 10 seconds and the time between two clouds, his size, that he summons whoever runs away, and that he comes back after 3 days. His four terrorantulings on death are from EverQuest. His loot is on [its own page](raid-gear.md). The ordinary creatures that shared his place no longer come up there, and he walks only a little around it.

His blows reach 8 m farther than those of a creature of ordinary size, and so do blows against him, so that one can fight under his legs.

He follows for 240 m before he goes home and heals, four times as far as other bosses (Paul's choice). A summoned one has its home where it was summoned. He runs 10.0 m/s, also Paul's: halfway between a player on foot (5.6) and the fastest a bard gets with a song and a drum (14.4, 157% more). Fleet of Foot, which adds up to 15% to that, is not counted.

## The legs

`SpiderLegs.cs` changes the skeleton after the animation. It works on the model `spi` at any size.

- A foot on the ground stays where it is. Eight legs step in two sets of four, and one set always stands. A foot looks for real ground and steps shorter at a pit or a steep rise. The ground is followed from under the body outward, so it is found on any slope.
- The body's height and lean come from the feet, softened. The abdomen lags behind. On a slope the whole body leans with it, and the feet go where that body wants them. The knees are bent by the FABRIK method within the length of the leg, and rise where they would be in the ground.
- A strike lifts a front leg, casting lifts both. In death the feet stay near and the body sinks. A corpse takes over the stance.
- Small spiders have quicker legs than big ones. In a jump, in water and in the air the legs hang.
- Used by Terrorantula, his corpse and every player who looks like a spider: the ordinary illusion effect with race 38. Other spiders keep their own animation. `ContentWorldRenderer.Legs.cs` and `PlayerController.BuildAvatar` add them.

The legs are only a picture, so each game steps for itself, and feet differ a little between two players' games. The server owns his place, health, hate, forgetting and the stun window. The game of the player who holds him casts his spells, as with every creature.

## Files

`RaidMobs.cs` (rules and spells), `CombatEngine.Raid.cs` (forgetting, stuns), `RaidTuning.json` (strength), `tools/population-rules.json` (place, size, respawn).

## Checks

- `CAMP_CHECK_FEEL_ONLY=terrorantula` with `--zone sro`, best with `--fixed-fps 30`: size, steep dunes in eight directions, fight, legs, corpse, a player as a spider. With a display, `CAMP_CHECK_CLIP=walk`, `turn`, `fight`, `death`, `slopes` or `illusion` writes the pictures of a film to `BenchmarkResults/visual/`.
- The same with `CAMP_CHECK_LEASH=1` only leads him and a summoned one away in every direction. `CAMP_CHECK_SLOPES=1` only tries steep dunes, 2 prints more.
- `CAMP_CHECK_ONLINE_ONLY=terrorantula` with `--zone sro`: the same with two players on a server.
- `CAMP_CHECK_BOTS_ONLY=sizes:run::5:35144` with `--zone gfaydark`: five raids of 24. `RAID_SIZE_LORE=New`, `RAID_SIZE_SLOW=4` and `RAID_SIZE_GEAR=basic`, `medium` or `best` choose who plays.

Not tried: a raid of real players, and the raid on the real dunes.
