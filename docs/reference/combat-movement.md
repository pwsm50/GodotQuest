# Combat movement, guards and effect sheets

Code: `GameplaySession.Pursuit.cs` (chasing, guards, going home), `CombatEngine.cs` (range, facing, kill credit), `WaterRegions.cs` (water volumes), `CombatFeedback.cs` (particles).

## Rules

- Chase speed is 96% of the default run speed: 5.38 m/s against 5.6. Snares reduce it. Idle patrol speed is separate and unchanged.
- Melee range is 3.0 m plus the target's body radius, the same for player and mob. A mob stops at 70% of that range and stands still until the player leaves range.
- Player melee needs the target within range and within 60 degrees of straight ahead. Attack no longer turns the player around. Taunt and spells ignore facing.
- Mobs never give up. A blocked mob steers around the obstacle, then follows the player's own trail (up lifts and ramps, down drops), and as a last resort walks through the obstacle.
- `NpcDef.IsRaidBoss` is the only way to leash: 60 m from home, then it returns and heals. No current spawn sets it.
- After the player dies or feigns, mobs walk back to their spawn or to where they left their patrol.
- Water comes from `<zone>_regions.json`. All mobs swim in three dimensions while chasing. `NpcDef.IsAquatic` models never leave the water. Greater Faydark has no water. The player cannot swim yet.
- Guards attack living, attackable `NpcKind.Mob` spawns within 12 m that they can see, give up 45 m from their post, and return to the exact position and heading. Guards take no damage.
- When a guard lands the kill, the player keeps experience, loot and quest credit only after dealing at least half of the mob's health.
- `CombatMob.AggroTargetId` is -1 for every spawn and nothing sets it, so mobs do not start fights with the player. This predates the movement work.

## Particle sheets

Extracted spell textures are stored upside down and are flipped on load. Sheets are square grids of 4 or 16 frames. The frame count comes from the majority of `spellsnew.edd` entries that use the texture.

## Checks

Run with `--self-test`. The `CAMP_CHECK_FEEL_ONLY` variable selects the part, so the parts can run at the same time.

| Value | Covers |
| --- | --- |
| `chase` | Speed, stopping, no leash, lift climb, drop, raid boss leash (gfaydark) |
| `guards` | Kill, return, patrol resume, credit, no attacks on civilians (gfaydark) |
| `swim` | 3D chase, surface limit, shore (`--zone butcher`, needs a current bake) |
| `fx` | Saves a picture for each kind of particle sheet. Needs a display |

Range, facing and guard credit also run in `CAMP_CHECK_COMBAT_ONLY`.
