# Class skills

Sneak, Hide, Evade, Feign Death, Pick Pocket, Disarm, Bind Wound, Begging, Sense Heading and traps. Strikes, bows and disciplines are in [melee](melee.md), tracking in [its own page](tracking.md).

A skill appears in the ability book at the first level where the [skill caps](skill-caps.md) allow it, and goes on a hotbar from there. Nobody sells them. They improve with use.

| Skill | Who, and from which level |
| --- | --- |
| Sneak | Rogue 1, Monk 8, Ranger 10, Bard 17 |
| Hide | Rogue 3, Ranger 25, Bard 25, Shadow Knight 35 |
| Evade | Rogue 3 |
| Pick Pocket | Rogue 7 |
| Feign Death | Monk 17 |
| Disarm | Monk 27, Rogue 27, Warrior 35, Ranger 35, Paladin 40, Shadow Knight 40 |
| Sense Traps | Rogue 8, Bard 20 |
| Disarm Traps | Rogue 21, Bard 30 |
| Bind Wound, Sense Heading, Beg | Everyone, 1 |

## What they do

Where a number comes from is marked: **(s)** from a written source, **(m)** what Claude remembers of the EQEmu server without having checked it, **(e)** an estimate.

- **Sneak** works until it is used again. Creatures notice nobody who is not in the quarter in front of them (s), and see those in front from three quarters of the distance (e). It slows by 55% (e). Chance: skill / 300 + 25% (m).
- **Hide** makes creatures overlook the character until they move, strike, cast or are hurt. A rogue who sneaks can move while hidden, and creatures that see the invisible do not see a hidden rogue (s). Royal Guards, Ghoul Assassins and Chokidai Manglers see everyone (s). Chance: skill / 250 + 25% (m).
- **Evade** is Hide in the middle of a fight, with auto attack off (s). Every creature hates the rogue less by 13 for each level, and turns to whoever it now hates more. Chance: skill / 260 (m).
- **Feign Death** ends when the character moves, sits or acts, never by itself. Creatures under level 35 forget. From 35 on, each one may come back when the character gets up: about 10% if it is at home, 20% if it is not, and a fifth less every further time (s). Chance: up to 100 skill counts whole, above that half, out of 160 (m). When it fails, the character lies on the ground and is hit all the same.
- **Pick Pocket** takes coins or one small item that is not magic, not No Drop, no weapon and no bag. What is stolen is missing from the corpse. Victims are people up to level 45, and one more for each level above 50 (s). Chance: skill / (5 x level + 5). The victim notices 5% of the attempts and attacks. Gold from a skill of 60, platinum from 125 (m).
- **Disarm** knocks the weapon out of a creature's hand if it holds one. It hits for about a fifth less until it dies, and the weapon is not on its corpse. Chance: 25 x skill / (5 x level + 5), between 1 and 40% (e).
- **Bind Wound** takes 10 seconds and a bandage. It heals a quarter of the skill, or skill / 2.5 above 200, up to half of the health, or 70% above 200 (s). Moving, fighting or being hurt breaks it off and keeps the bandage. It also works on a friend, on a server too.
- **Beg** gets 1 to 10 copper. Chance: skill / 700 + 15% (m). Some people attack instead, sooner the higher their level is above yours (m). Merchants and guild masters never give.
- **Sense Heading** tells one of eight directions. Chance: 20% + skill / 250 (e).
- **Traps**: spears, pendulums and blades hurt whoever touches them, and blocks fall on those who walk below, at most every two seconds. No source says how much, so it follows the creatures around them (e): Solusek's Eye 20 to 60, Nagafen's Lair 40 to 120, elsewhere 10 to 30. Sense Traps finds the nearest within 30 m, Disarm Traps makes one within reach harmless for 5 minutes. Chance: 25% + skill / 280 (e).
- **Make Poison** is a trade like any other, at the crafting window with its own kit. Rogues put the poison on a weapon by using it, which is the skill **Apply Poison**, see [item effects](item-effects.md).

Evade shares the timer of Hide, and Pick Pocket that of Beg.

[Alternate advancement](alternate-advancement.md) counts: Rapid Feign, First Aid, Bandage Wound, Mithaniel's Binding, Hastened Stealth, Nimble Evasion, Shroud of Stealth and Advanced Trap Negotiation.

## Different from EverQuest

- Everyone is told whether Sneak and Hide worked. EverQuest told only rogues.
- Other players do not see a hidden player, unless they see the invisible. They and the player see a [ghostly figure](ghost-look.md).
- A trap hurts and is disarmed only in each player's own game.
- Test players only use Feign Death, and get up after 12 seconds.

## Code

| File | What |
| --- | --- |
| `Combat/ClassSkills.cs` | The list, who has what, and every number above |
| `Combat/CombatEngine.ClassSkills.cs` | Sneak, Hide, Evade, Feign Death, Disarm, Bind Wound |
| `GameplaySession.ClassSkills.cs` | Pick Pocket, Beg, Sense Heading and traps, which need the zone |

- `CombatEngine.GoesUnnoticedBy(mob)` is the one question for whether a creature notices the player. It includes magic.
- Loot is rolled when a creature dies, always the same for one creature. `SpawnedNpc.Rob` and `Disarmed` keep what is gone, and `LootTables.Left` leaves it out.
- **On a server** each game decides whether its own player is noticed, and rolls its own chances. `Msg.Steal` asks for something and `Msg.Stolen` tells everyone who got it, so two thieves cannot take the same coin. `Msg.Evade` lowers the hate. Disarm travels as an effect on the creature.

## Tests

`CAMP_CHECK_CLASSSKILLS_ONLY=1` with `--self-test` checks the rules. A zone code instead of `1` also steals, begs and walks into the traps of that zone. `CAMP_CHECK_ONLINE_ONLY=1` has a second player steal, evade, feign and disarm.

## Sources

Sneaking, hiding, evading, picking pockets, begging, feigning and bandages: pages on [eqlwiki.com](https://eqlwiki.com) and stored copies of the Project 1999 wiki, read 2026-12-27. Levels and caps: the TAKP database.
