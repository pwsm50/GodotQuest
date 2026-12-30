# Experience and death

Paul's decisions (2026-12-27): leveling is as fast as on Project 1999 from level 21 on, and death is the full classic one, except that it costs experience debt instead of experience. Nobody loses a level.

Code: `Combat/Experience.cs` (what a kill gives), `CharacterState` (debt), `Items/PlayerCorpse.cs` (corpses as plain data), `GameplaySession.Death.cs` (dying, looting, coming back), `Abilities.cs` (Bind Affinity and the resurrections).

## Experience from a kill

mob level² x zone modifier, then:

- Gray creatures give nothing, green ones half, all others everything. See [con colors](#con-colors).
- In a group, 2% more per extra member, then divided by the members who share.
- One kill gives at most 11% of a level.
- At levels 1 to 20 everything above is then raised, see below.

### Con colors

| Color | The creature's level | Experience |
| --- | --- | --- |
| Red | 4 or more above yours | all |
| Yellow | 1 to 3 above | all |
| White | yours | all |
| Dark blue | 1 to 5 below | all |
| Light blue | 6 or more below, down to the green ones | all |
| Green | `level - (level + 7) / 4` and below, from level 16 on | half |
| Gray | `level - (level + 5) / 3` and below; up to level 15, everything 6 or more below | none, and no practice for skills |

Divisions are rounded down. Light blue starts at level 21.

| Your level | Gray | Green | Light blue | Dark blue |
| ---: | --- | --- | --- | --- |
| 10 | 1–4 | | | 5–9 |
| 16 | 1–9 | 10 | | 11–15 |
| 20 | 1–12 | 13–14 | | 15–19 |
| 30 | 1–19 | 20–21 | 22–24 | 25–29 |
| 40 | 1–25 | 26–29 | 30–34 | 35–39 |
| 50 | 1–32 | 33–36 | 37–44 | 45–49 |
| 60 | 1–39 | 40–44 | 45–54 | 55–59 |
| 65 | 1–42 | 43–47 | 48–59 | 60–64 |

EverQuest has had gray only since 19 September 2006 ([patch notes](https://everquest.allakhazam.com/story.html?story=7973)). In the Planes of Power era the same creatures had other colors: gray was green, green was light blue (new in November 2001), and both blues were one. Yellow went up to 2 levels above. The game used those older colors until 2026-12-29. The limits for experience are nearly the same in both, so the change moves the edges by a level or two up to level 60. From 61 to 65 blue now reaches further down, as EverQuest itself restored it on 11 June 2003.

Formula: `Mob::GetLevelCon` of the [EQEmu server](https://github.com/EQEmu/Server/blob/master/zone/mob_ai.cpp). The older table: the same function of the [EQMacEmu server](https://github.com/EQMacEmu/Server/blob/main/zone/mob_ai.cpp). Code: `Experience.Con`. The server counts with the same function (protocol 74).

### The first 20 levels

Paul's choice (2026-12-28): the start goes faster than on Project 1999.

| Your level | Time a level takes | Experience earned |
| --- | --- | --- |
| 1 to 10 | half | twice as much, at most 22% of a level for a kill |
| 11 to 20 | a quarter less | a third more, at most 14.7% of a level for a kill |
| 21 and up | the same as Project 1999 | the usual |

It counts for kills and quests, alone and in a group, where each member's own level decides. What a level needs is unchanged, so saved characters keep their level and progress. A debt from dying is worked off faster too, in the same proportion.

Online, each player's game works out its own experience, and the server uses the same table (`Experience.Pace`) to check what a player can have learned. The protocol version went up to 64 for that, so that a game and a server with different tables do not meet: the older server would take the faster progress for cheating.

### The host's rate

The host sets how much experience kills and quests give, from 10 to 10000 percent of everything above (`RecoveryRates.Experience`, part of `Experience.Pace`). 100 is the usual. The most that one kill can give goes along with it, and so do advancement points and the working off of a debt. It is on the settings page of the server and in the control panel, in the game's World Settings, and the command is `experience 200`. The private world has a rate of its own. It counts at once and is kept.

When the server checks what a player can have learned, a rate that was higher still counts for ten minutes after a change, because a save may tell of kills from before it. Checks: `CAMP_CHECK_EXPANSIONS_ONLY=1` and `CAMP_CHECK_ONLINE_ONLY=recovery`.

| Modifier | Zones |
| ---: | --- |
| 160 | Befallen, Crushbone |
| 150 | Upper Guk, High Keep, The Warrens |
| 130 | Najena, Solusek's Eye, Unrest |
| 100 | Blackburrow, Runnyeye, Qeynos Catacombs, Kedge Keep, The Hole, and the cities without a listed number |
| 90 | Permafrost, Infected Paw, Mistmoore, Kerra Ridge |
| 80 to 86 | Hate 86, Cazic-Thule 85, Fear and Sky 83, Lower Guk, Highpass and Nagafen's Lair 80 |
| 75 | Everywhere else |

A character alone needs about 19 kills of their own level for level 10 in an outdoor zone, 29 for level 20, and 100 for level 40.

## Unconscious

At 0 health you fall down unconscious, and only below -10 are you dead. Meanwhile you can do nothing, your spell and song end, and creatures go on hitting you. Auto-attack stays as you had it: it waits while you lie there and goes on when you get up, if the fight still does. A friend's heal or bandage brings you back, and without one your health returns slowly by itself, a point every six seconds. Poison goes on as well. Most creatures hit too hard for it to matter, except at low levels and with poison. It is the same for test players. Whoever leaves the game unconscious comes back with one point of health.

On a server your own game decides this. The others see you lie on the ground with a last bit of health, and their heals reach you.

Code: `CharacterState.IsUnconscious`, `CombatEngine.Unconscious.cs`. `Hp` never shows less than 0, `TrueHp` does.

## Dying

1. Everything worn, carried and all coin stays on a corpse where you fell. If you died in lava, it lies where you last stood safely.
2. You owe experience: 10% of the level. While you owe, half of what you earn pays the debt, so the next 10% takes twice as long. The experience bar shows it in red.
3. You wake at your bind point, or at your start place if you never bound.

While you are dead only the corpse is shown. It takes over the pose of your body (`PlayerController.LeaveBody`, `ContentWorldRenderer.LastPose`), so somebody who already lay unconscious does not fall again. Only a corpse that lands elsewhere, from lava or a ship, leaves the body in sight. For other players, `GameplaySession.Bodies.cs` holds a new corpse back until they see its owner die. Tests: `CAMP_CHECK_DEATH_ONLY` with a zone, `CAMP_CHECK_ONLINE_ONLY=fainting`.

A [tombstone](tracking.md#tombstones) on the map marks where your corpse lies until it is fully looted.

Click your corpse from within 7 m to take everything back. `/corpse` drags a corpse within 30 m to you, and otherwise tells how far away it is and in which direction or zone. Locate Corpse (necromancer 1, shadow knight 9) tells the same.

## Bind points and resurrection

- **Bind Affinity:** clerics, druids and shamans from level 14, necromancers, wizards, magicians and enchanters from level 12. It sets where Gate and death lead.
- **Revive** (cleric 29), **Resuscitate** (39) and **Resurrection** (49) take away none, 50% and 90% of the debt of that death. You come back at the corpse with 25% health and no mana. It works once per corpse, for three hours. A cleric can also cast it on their own nearby corpse after walking back.
- **Resurrection Effects** follow every resurrection of less than 100% for four minutes: 100 less Strength (50 for ogres, trolls, barbarians and dwarves), 50 less Wisdom and Intelligence, attacks 5% slower. Nothing dispels them. Source: EQMacEmu, `client_process.cpp`.
- **A cleric test player in your group** raises you when the fight is over and they have the mana. They save it for this and do not buff meanwhile. You wait up to two minutes. `/release` goes home at once.

## Choices made by Claude

- Debts of several deaths add up, to one level at most.
- At the highest level there is no debt, because there is nothing left to earn.
- A corpse lasts seven days of play, and only time in the game counts. An empty one lasts three hours.
- One click takes everything back, and what was worn is worn again.

## Sources and guesses

- Project 1999 wiki: [Experience](https://wiki.project1999.com/Experience), [zone modifiers](https://wiki.project1999.com/Zone_Experience_Modifier), [Consider](https://wiki.project1999.com/Consider), [Corpse](https://wiki.project1999.com/Corpse), [Bind Affinity](https://wiki.project1999.com/Bind_Affinity), [Revive](https://wiki.project1999.com/Revive), [Resuscitate](https://wiki.project1999.com/Resuscitate), [Resurrection](https://wiki.project1999.com/Resurrection), [Resurrection Effects](https://wiki.project1999.com/Resurrection_Effects).
- The wiki calls its own zone modifiers almost entirely speculative.
- Unconsciousness: [On Death and Dying](https://paullynch.org/Everquest/Death) says that you lie there from zero until about -11 and recover if you are left alone. A [beginner's guide on the Project 1999 wiki](https://wiki.project1999.com/Dumbledorf's_Norrath_in_a_Nutshell:_A_Beginner's_Guide) says that you slowly bleed to death instead. The game follows the first.
- It names 50%, 25% or nothing for easy kills without saying which is when. Nothing for gray and half for green, which that wiki calls green and light blue, is a reading of that. The EQEmu server gives 20% for green and 40% for light blue instead.
- Levels, mana and casting times are those of the client file of 14 March 2000 (`tools/mob-classes/spells-2000-03-14.json`). It gives only the lowest class level, so 14 for priests with Bind Affinity comes from the wiki, and 9 for shadow knights with Locate Corpse is unconfirmed.

## Known gaps

- Test players leave no corpse and get up again after the fight.

## Checks

`CAMP_CHECK_DEATH_ONLY=1` checks the rules, a zone code such as `gfaydark` also dies, loots, binds and gets raised there. Use it with `--self-test`. `CAMP_CHECK_BOTS_ONLY=player` covers shared experience.

## A new level

`UI/LevelUpOverlay.cs` tells of a new level near the top of the screen, as text on a dark gradient. It holds for 5 seconds, then fades. Under the pointer it stays, and the 5 seconds start over when the pointer leaves. A click closes it. It moves by dragging, scales at the corners, and is "Level Up" in the interface editor.

- `Characters/LevelGain.cs` works out what is new: stats compared with `CharacterState.BeforeLevel`, abilities that work at once, skills that a guild master now teaches, and spells and songs, known at once up to level 20 and from scrolls after that.
- Several levels in a row add up while it is on screen. A list longer than 13 is cut short.
- It only reads the player's own `CharacterState`, so it is the same alone and on a server. Other players do not see it.

`CAMP_CHECK_LEVELUP_ONLY=1` with `--self-test` gains levels as a cleric, a class name instead of 1 as another class. `CAMP_CHECK_ONLINE_ONLY=levelup` does it on a server.

## The experience bar

`UI/ExperienceWindow.cs` is a window of its own on the HUD. It moves by dragging and takes any size from 100 by 15 up, the width and the height each on their own. Nothing in it is scaled: the texts follow the height, and drop out from the middle outwards when the bar gets short. The percentage stays longest.

It only reads the player's own `CharacterState`, which each player's game owns, so it is the same alone and on a server.

`CAMP_CHECK_EXPERIENCE_ONLY=1` with `--self-test` drags and stretches it with real pointer events. With a display it also takes pictures. `CAMP_CHECK_ONLINE_ONLY=experience` does the same on a server.
