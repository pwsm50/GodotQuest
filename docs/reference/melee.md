# Melee, bows and disciplines

For the player and the test players alike. The rules are those of the [EQMacEmu (TAKP) server](https://github.com/EQMacEmu/Server) (`zone/attack.cpp`, `special_attacks.cpp`, `effects.cpp`), which plays at the time of Planes of Power. The code is our own. How weapon blows are rolled is in [combat and movement](combat-movement.md#blows-and-armor).

## Avoiding blows

`CombatEngine.Avoidance.cs`. Before a creature's hit is rolled, the player may turn it aside. It only works against attackers in front, and not while stunned. They are tried in this order:

| | Chance in percent | At skill 200 |
| --- | --- | --- |
| Block (monks, beastlords) | (skill + 100) / 25 | 12 |
| Parry | (skill + 100) / 50 | 6 |
| Riposte | (skill + 100) / 55 | 5 |
| Dodge | (skill + 100) / 45 | 6 |

A riposte strikes back at once. It needs a weapon or bare hands, and does not work against an enraged boss. Every try can raise the skill. Which class learns what and when is in [skill caps](skill-caps.md).

## Strikes

`CombatEngine.Strikes.cs`. A strike is a blow with a fixed strength in place of a weapon's damage: Bash 2, Kick 3, Tiger Claw 4, Round Kick 5, Eagle Strike 7, Dragon Punch 12, Flying Kick 25. Skill 25, 75, 125 and 175 each add 1, and skill counts again as offense. They can miss and be avoided. Slam always does 1 damage.

- All strikes share one timer, which haste shortens. So pick the best one, not all of them.
- **Bash** needs a shield, whose armor adds to it. Ogres, trolls and barbarians bash without one, and those of them who never learn it have **Slam**. Both can stun up to level 55, or break off a spell.
- **Backstab** needs a piercing weapon. From behind it does the weapon's damage times 2 + skill / 50, and from level 55 it can hit twice. From the front it is one ordinary stab. From level 60 it can kill humanoids up to level 46 outright.
- **Intimidation** works after six seconds, with a chance of skill / 350. The target takes a blow and flees if the fear is not resisted.
- **Harm Touch** does level x 10 + 1, and up to 400 more above level 40 once Velious is open. **Lay on Hands** heals level x 32 + 1, also a friend. Both wait 72 minutes.
- **Mend** heals a quarter of all health, as often in a hundred as the skill says. Below skill 50 it can make things worse.

## Critical hits

- Warriors from level 12: 0.5% + dexterity / 90. Below 35% health they go berserk until 45%, and their critical hits become crippling blows.
- Rangers with a bow from level 17: 1.35% + dexterity / 34.
- Rogues with thrown weapons: 25%, most of them deadly strikes from behind.
- A critical hit does 1.7 times the damage + 8, a crippling blow 2.9 times + 10.

## Shielding a friend

Warriors from level 30 can stand in for the player they have targeted with `/shield` (`CombatEngine.Shielding.cs`, rules from the TAKP server).

- The friend has to be within 15 EverQuest units to begin. The shield ends when they are more than 16 apart, when one of them dies, or after 12 seconds, longer with Living Shield. It is ready again after 3 minutes.
- Half of every melee blow on the friend goes to the warrior, at one and a half times its strength. The armor of a worn shield takes off up to 50% of that.

## Bows and throwing

`CombatEngine.Ranged.cs`, picture in `Missiles.cs`. "Ranged Attack" is in everyone's ability book and goes on a hotbar.

- A bow needs arrows in the ammo slot. A throwing weapon in the ranged slot flies itself.
- The target must be at least 7.6 m away, in front, in sight and in range. Range is that of the bow and the arrow together.
- One press is one shot, and the weapon's delay is the pause. An arrow flies 40 m/s and is always used up. The slot refills from the bags.
- Damage is half of what bow and arrow would do in the hand. Hawk Eye and Trueshot add to it.
- `import-items.cjs` keeps the range of bows, arrows and throwing weapons and the damage of arrows. One item, Gor (30637), has no range in the data and cannot be thrown.

## Disciplines

`Disciplines.cs` is the list, `CombatEngine.Disciplines.cs` does the work. They come with Kunark, by themselves at their level. Resistant and Fearless start at 30 and 40 for warriors, monks and rogues, the others at 51 to 60.

- One is active at a time, and all share one timer of 9 to 72 minutes. Each level above the one that teaches it takes 54 seconds off.
- Thunderkick, Silentfist, Ashenhand and Unholy Aura wait for the next Flying Kick, Dragon Punch, Eagle Strike or Harm Touch.
- Test players use them in long fights, and the defensive ones when they get below half health.

## Where the game differs

- The chance of players to hit, and what armor absorbs, are the game's own. Creatures hit [by TAKP's rule](balance.md#how-often-creatures-hit). Paul chose to leave player armor as it is.
- That disciplines belong to Kunark is general knowledge. No source with a date was found.
- Other players do not see the arrow.
- Arrows are a simple drawn shape, not EverQuest's model.

## Tests

- `CAMP_CHECK_MELEE_ONLY=1` with `--self-test`: all rules, without a world, in two seconds.
- `CAMP_CHECK_FEEL_ONLY=shots` with `--zone`: one arrow in a real zone, with a picture if there is a display.
- `CAMP_CHECK_BOTS_ONLY=classes`: test players fight with them.
