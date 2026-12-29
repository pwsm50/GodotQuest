# Combat movement, guards and effect sheets

Fighting the guards themselves: [guards](guards.md).

Code: `GameplaySession.Pursuit.cs` (chasing, guards, going home), `CombatEngine.cs` (range, facing, kill credit), `WaterRegions.cs` (water volumes), `CombatFeedback.cs` (particles).

## Rules

- Chase speed is 96% of the default run speed: 5.38 m/s against 5.6. Snares reduce it. Idle patrol speed is separate and unchanged.
- Melee range is 3.0 m plus the target's body radius, the same for player and mob. A mob stops at 70% of that range and stands still until the player leaves range.
- Kick, Bash and other strikes follow the same rules as weapon blows, see [melee](melee.md).
- Auto attack is more forgiving than that, by feel (Paul, 2026-12-28). See [swings](#swings).
- Player melee needs the target within range and within 60 degrees of straight ahead. Attack no longer turns the player around. Taunt and spells ignore facing.
- Mobs never give up. They find ways around walls and other obstacles ([pathfinding](pathfinding.md)). Where no way leads to the player, as on a lift, they follow the player's own trail, and only as a last resort walk through what is in the way.
- `NpcDef.IsRaidBoss` is the only way to leash: 60 m from home, then it returns and heals. No current spawn sets it.
- After the player dies or feigns, mobs walk back to their spawn or to where they left their patrol.
- Water comes from `<zone>_regions.json`. All mobs swim in three dimensions while chasing. `NpcDef.IsAquatic` models never leave the water. Swimming mobs move at 70% speed, like the player. Greater Faydark has no water.
- Guards attack living, attackable `NpcKind.Mob` spawns within 12 m that they can see. They go at most 60 m (5 times that) from their post and pick no fight beyond it. After a kill a guard turns to the next mob in range at once. With none left it stands over the body for 5 s, then returns to the exact position and heading. Guards take no damage.
- A guard's kill never gives experience, loot or quest credit, however much damage the player did. The body vanishes after 5 s.
- Mobs pass through each other and stack. Paul wants this, as in classic EverQuest. Do not add mob collision or spreading.

## Stairs and slopes

- Run speed is ground covered, seen from above. It is the same on the flat, on stairs and on any slope up to 65 degrees. Steeper ground slows down gradually until 80 degrees, where nobody can stand.
- Stairs and hills share this rule because the zones do not tell them apart. Few stairs have a texture named after stairs, and many ramps use the same stone as the walls and caves around them.
- The player's body has a round bottom, so the edge of a step feels steep or even like a wall. `PlayerController.TryStep` looks at the tread just ahead with a ray. If that is level enough and at most 1 m up, the body goes over the edge without losing ground.
- Mobs following the player's trail measure their steps the same way.
- `CAMP_CHECK_STAIRS=freportw,neriakb` with `--self-test` finds real stairs and ramps in those zones, runs them both ways, and has a mob chase the player along the longest ones. Add `--headless --fixed-fps 60` before the `--`.

## Jumping

- A jump rises 1.6 m, for every race. That is EverQuest's own height: its client adds 2.23 units of speed and takes 0.4 off for each twentieth of a second, which peaks at 5.0 to 5.3 units depending on the frame rate.
- At the top of a jump against a wall, `PlayerController.LookForLedge` looks for ground up to 0.6 m above the feet. If the body fits there, it rises the rest of the way. So a ledge of 2.2 m is within reach. In EverQuest the body, a ball that hangs 1.5 units above the feet, slides over such an edge. The 0.6 m is an estimate from that.
- That is what the wall at the foot of Crushbone's Trainer Hill needs. It is 7 units high, 2.13 m.
- Each player's own game moves its character, so the server needs nothing for this.
- `CAMP_CHECK_FEEL_ONLY=jump` with `--self-test` jumps at ledges of eight heights. With `--zone crushbone` it also tries the wall and runs up to the path on Trainer Hill.

## Falling

- A fall speeds up at 24 m/s² to at most 30 m/s, reached after about 19 m (`PlayerController.MaxFallSpeed`). Creatures that drop after the player have the same limit. The number is set by feel, and there was no limit before 2026-12-27.
- The falling clip (`l05`) repeats. In many races it ends with a tenth of a second of standing still, which `NearMobTemplate.EvenLoop` removes when the model loads.
- The falling pose only starts 2 m below the highest point of the drop, so jumps, stairs and slopes never show it.
- What a landing costs is in [survival](survival.md#falling).
- The body moves in 60 physics steps a second, and the screen refreshes at another rate. `PlayerController.VisualPosition` is the place between the last two steps. The model, the camera and the target ring use it, and anything else drawn at the player should too. Rules use `GlobalPosition`.
- The camera trails behind by a distance that must not depend on the length of a frame. Otherwise the character shakes on screen (`CameraRig._Process`).

## Temper

- `NpcDef.AttacksOnSight` decides who starts fights. In Greater Faydark only orcs do, following the [Project 1999 wiki](https://wiki.project1999.com/Greater_Faydark). Elsewhere it is a guess from the name: the undead, orcs, goblins, gnolls, kobolds, bandits, lizardmen and minotaurs.
- A mob below level 18 that is [gray](experience-and-death.md#con-colors) to the player leaves them alone, unless they sit. From level 18 on, mobs attack players of any level. The undead and raid bosses always do. Rule: `NpcDef.LeavesAlone`, from `CheckWillAggro` of the EQMacEmu server. Sight range is 9 m in Greater Faydark and needs line of sight.
- A mob the player has hurt calls mobs of the same `NpcDef.SocialGroup` within 12 m. Those only call others once they are hurt too. Animals have no group.
- A mob flees at 20% health if no friend is fighting within 15 m, and returns above 30%. The undead, raid bosses, golems and elementals never flee. A mob that is stuck, or rooted, turns and fights.

## Swings

- Attack arms at any distance. It angers the target only with the first swing, and stops when the fight is over or the target is gone.
- Weapons get ready at all times: between fights, out of range and with attack off. A ready weapon swings the moment the target is in reach, so the first blow lands 0.3 s after attack goes on. If both hands are ready, the off hand follows 0.35 s later.
- Auto attack swings at targets up to 85 degrees to the side, and reaches 1.5 m farther at creatures on the move. For 0.4 s after range or facing is lost a ready weapon still swings, up to another 1.5 m away (like coyote time in platformers). `CombatEngine.WatchTarget` tells from the places a creature is shown at whether it moves, so a server's creatures work the same and the server needs no part in it.
- None of that applies to other players and their pets, nor to Kick, Bash and other strikes. Creatures reach as far as before.
- A swing starts the animation, and the hit resolves `CombatEngine.ImpactSeconds` later. Flinches never interrupt a swing.
- `ClassicSounds` reads `snd*.pfs` from the client named in the asset manifest. Nothing is copied, and without a client the game is silent.

## Blows and armor

Avoiding blows, strikes, critical hits, bows and disciplines have [a page of their own](melee.md).

Code: `CombatEngine.Melee.cs`. The rules are those of the [EQMacEmu (TAKP) server](https://github.com/EQMacEmu/Server) (`zone/attack.cpp`), which took them from logged fights and the client. No source from March 2000 gives them, so they count as later.

- A creature's mitigation is three times its level below level 15 (2 more at level 1 and 2), then level x 4.1 - 15, at most 200. Level 50 has 190. Quest scripts can only raise it above 200. A quarter of a spell's armor is added or taken off.
- A fighter's offense is weapon skill, plus attack from items and spells, plus two thirds of strength above 75.
- Each blow compares two rolls, one of offense and one of mitigation, and does 0.1 to 2 times the weapon's damage. Equal numbers average about the plain weapon damage. Half of the blows (65% for monks) then gain a little more, depending on offense.
- From level 28 fighters add a bonus to main hand blows: 1, and 1 more every three levels. Two-handed weapons add more the slower they are.
- Fists do 2 damage every 3.5 seconds. A monk's do 4 at level 1 and 14 every 2.9 seconds at level 50. A monk's empty off hand punches too, as often as Dual Wield allows, bare-handed or beside a one-handed weapon.
- Guards and pets roll the same way between their lowest and highest damage, with an offense from their level.
- **Double Attack** gives a second blow with the same swing, with a chance of (skill + level) / 500. The off hand gets one only from skill 150 on, which is level 29. Weapon effects still trigger at most once a swing. Test players follow the same rule.

  | Class | From level | Skill at level 50 | Chance at level 50 |
  | --- | --- | --- | --- |
  | Warrior | 15 | 205 | 51% |
  | Monk | 15 | 210 | 52% |
  | Rogue | 16 | 200 | 50% |
  | Paladin, Ranger, Shadow Knight | 20 | 200 | 50% |

  Levels and skills are from the TAKP database, and the levels match the [Project 1999 wiki](https://wiki.project1999.com/Skill_Double_Attack). Bards and casters never learn it.
- Not changed: the chance of players to hit. How often mobs hit is in [balance](balance.md#how-often-creatures-hit). Paul chose on 2026-12-27 to leave player armor as it is. It takes `armor / (100 + armor)` off, so level 50 mobs hit armored players less hard than in EverQuest.

## Rest

Code: `CombatEngine.Recovery.cs`, for the player and test players alike. Also from TAKP (`zone/client_mods.cpp`). A [newsgroup thread of October 2003](https://groups.google.com/g/alt.games.everquest/c/eVVahdJkg8o) has players report the same mana numbers. Nothing from March 2000 was found.

**Nobody has to sit for mana** (Paul, 2026-12-28). In EverQuest only those who sit meditate; here everybody gets the same mana standing, moving, casting and fighting. Sitting still brings health back faster.

| Every six seconds | Standing | Sitting |
| --- | --- | --- |
| Health | 1 | 2, after a minute 3 from level 20 and 4 at level 50 |
| Mana, no Meditate skill or a bard | 2 (EverQuest 1) | 2 |
| Mana with Meditate | as sitting (EverQuest 1) | 4 + skill / 15, so 19 at a skill of 235 |

Trolls recover twice the health. Getting mana back trains Meditate. Nobody casts or sings sitting down. Attacking makes the player stand up. Every blow hits someone who sits, and for full damage.

**The host can speed it up** (`RecoveryRates.cs`, `GameServer.Recovery.cs`): four rates from 100 to 10000 percent, for health and mana, in and out of combat. They multiply the table above and what the alternate abilities add to it, not items, spells, songs or food. They count for players and test players, not for pets. The settings page of the server has them, and the command `recovery mana 300`, `recovery mana combat 200` or `recovery health rest 500`. The private world has them in "World Settings" on the first screen (`recovery.json`). The server keeps them in `server.json` and sends them at the login and with `Msg.Recovery`. Each game applies them to its own player.

In combat means that a living creature hates the player or their pet (`HasEngagedEnemy`), a duel, or 20 seconds after a blow between rivals. Whoever only stands beside a fight is out of combat.

Checks: `CAMP_CHECK_EXPANSIONS_ONLY=1` for the rules and the window, `CAMP_CHECK_ONLINE_ONLY=recovery` for the server.

**Sitting draws creatures** (`CombatEngine.Party.cs`, `TryAggro` in `GameplaySession.Pursuit.cs`):

- Creatures notice someone who sits from farther away: twice as far for the undead and raid bosses, a quarter farther for the rest. Players on [Project 1999](https://project1999.com/forums/showthread.php?p=1340789) say that the difference is small except with those two and there about double. The quarter is an estimate.
- Creatures far below your level, who usually leave you alone, attack when you sit near them ([wiki](https://wiki.project1999.com/Aggro)).
- In a fight a creature hates whoever sits 35% more. That is forgotten the moment they stand. The number is remembered from the TAKP server and was not looked up again.
- It holds for test players too. Riders do not count as sitting. On a server each game decides who notices its own player, and the server, which hears from every step whether somebody sits, decides whom a creature hates most.

## Particle sheets

Extracted spell textures are stored upside down and are flipped on load. Sheets are square grids of 4 or 16 frames. The frame count comes from the majority of `spellsnew.edd` entries that use the texture.

## Checks

Run with `--self-test`. The `CAMP_CHECK_FEEL_ONLY` variable selects the part, so the parts can run at the same time.

| Value | Covers |
| --- | --- |
| `chase` | Speed, stopping, no leash, lift climb, drop, raid boss leash (gfaydark) |
| `guards` | Kill, return, patrol resume, credit, no attacks on civilians (gfaydark) |
| `temper` | Aggro, level limit, calling friends, fleeing, water names, sound names (gfaydark) |
| `dive` | The player's swimming (`--zone butcher`, needs a current bake) |
| `lava` | Swimming, burning and creatures in lava (any zone that has it, such as `--zone lavastorm`) |
| `slime` | Swimming in slime (`--zone guktop`, `runnyeye` or `cazicthule`) |
| `water` | Saves pictures of water from above and below (butcher). Needs a display |
| `swim` | 3D chase, surface limit, shore (`--zone butcher`, needs a current bake) |
| `fall` | Two long falls: speed, shaking on screen, and the falling clip of every playable race. Take the shaking with a display |
| `swing` | The first swing at walking creatures, followed just out of ordinary reach. `CAMP_CHECK_ONLINE_ONLY=swing` does the same on a server |
| `click` | How long a click on each kind of creature holds the game up, in the `--zone` given. Take the times with a display and `CAMP_CHECK_OFFSCREEN=full` |
| `kill` | How long a kill holds the game up, by `/kill` and by a blow, with and without a lot of unclaimed loot, in the `--zone` given. Take the times with a display and `CAMP_CHECK_OFFSCREEN=full` |
| `fx` | Saves a picture for each kind of particle sheet. Needs a display |

Range, facing and guard credit also run in `CAMP_CHECK_COMBAT_ONLY`.

## Animation blending

The AnimationPlayer plays the base clip (stand, walk, run, jump, sit, cast, swim, death). Skeleton modifiers run after it, in this order:

- `GaitBlend` (player): mixes walk and run by speed, from all walk at 2.35 m/s to all run at 5.2 m/s, over 0.2 s. The feet stay in step: the phase between the two clips is measured per model, because female dwarves, gnomes and halflings start the run on the other foot. Steps match the ground covered. The gaits swap on the AnimationPlayer only when one has fully taken over.
- `ClipLayer` "Shot" (player and mobs): swings, flinches and emotes. Chest and above always, hips and legs only while standing. In over 0.06 s, out over 0.15 s.
- `ClipLayer` "Instrument" (player): the bard's instrument, split the same way. Swings, emotes, swimming and death fade it out in 0.09 s. Flinches do not. The song keeps its place meanwhile.

Mobs get a Shot layer at their first swing if they stand on two legs (`ClipLayer.UpperBody` compares the rest height of the hands with the feet). Wolves, bears and other creatures without one swing with the whole body as before. Mobs crossfade between walk and run in step instead of mixing by speed.

Some models have one gait only. Aviaks have no walk and run slower instead. The old dragons and wurms (`dra`, `gdr`, `wur`) have no run and walk faster. A jump (`l03`, `l04`) never stands in for a gait. `CAMP_CHECK_FEEL_ONLY=gait` and `CAMP_CHECK_ONLINE_ONLY=gait` test it with the real models.

The clips for sitting (`p02`), crouching (`l08`) and kneeling (`p05`) only show the way down, so they stop on their last pose. `NearMobTemplate.Repeats` tells them by their end: a clip that ends where it starts repeats. Moving while crouched plays `l06` (`CrouchWalk`). The server hears only of `Crouch`, and other players see from the movement which of the two it is. `CAMP_CHECK_FEEL_ONLY=posture` and `CAMP_CHECK_ONLINE_ONLY=posture` test it with a real model.

Other changes of base clip fade over 0.1 to 0.25 s (`PlayerController.BlendSeconds`, 0.15 s for mobs). Landing a jump gets the longest, a fall only 0.12 s so the falling pose does not linger on the ground. Both pick up the walk or run at the stride closest to the landing pose. Godot runs a fade at the speed of the new clip, so the length is multiplied by that speed first. A death starts from the last clip and fades over 0.1 s. Clips leave out bones that equal the rest pose, so every AnimationPlayer is `Deterministic`.

`CAMP_CHECK_BLEND_ONLY=1` goes through each change on the player and four mobs, and fails if any bone jumps between two frames.

## Numbers over heads

`NumberMotion.cs` moves each number on a damped spring, in steps short enough to look the same at any frame rate. `CombatFeedback.cs` decides whose head it belongs to and draws it. Up to 32 show at once, for 1.5 seconds each. The strength of the swing is `Damping`, of the swelling `PopDamping`: lower is livelier.

| Color | Meaning | Label |
| --- | --- | --- |
| Yellow | Damage to a creature, by you or another player | none |
| Blue | Damage by your pet | PET |
| Purple | Damage over time | DOT |
| Red | Damage to you or your pet | none |
| Green | Healing | none |
| Turquoise | Healing over time | HOT |
| White | MISS, RESIST, ABSORBED, DODGE and other words without a number, which always show | |

Labels are off until "Labels on combat numbers" is turned on in Options, Gameplay (`GameSettings.CombatTextLabels`). `CombatFeedback.Look` picks words and colors.

They stay while windows are open, and a window covers those behind it. Only the Escape menu hides them, as it does names and the HUD.

Every game draws its own numbers, so nothing about their movement goes over the network. `CAMP_CHECK_FEEL_ONLY=numbers` checks them, and with a display it saves the frames of a clip.
