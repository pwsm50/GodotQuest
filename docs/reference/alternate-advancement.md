# Alternate advancement

Points from level 51 on, for abilities that a character keeps. It came with The Shadows of Luclin and grew with The Planes of Power, and follows those checkboxes. Characters, their points and their ranks belong to the player's own game, so all of it works on a server too.

## In the game

- `N` or `/aa` opens the window. The key can be changed under Escape, Controls.
- `−` and `+` set the share of experience that goes to points. A point costs 18,750,000 experience, the rule of the TAKP server. The rest goes to the next level. At the last level only the share for points counts.
- At most 30 points can wait unspent. After that all experience goes to the level again.
- General opens at level 51, Archetype at 55 after 6 points in General, Class at 59 after 12 points in Archetype. The two planar tabs open at 61 with The Planes of Power. Later ranks may need a higher level.
- Bought abilities that are used, such as Divine Arbitration, appear in the ability book and go on a hotbar from there. They cost no mana, except Fading Memories, and never fizzle. Their waits go on while nobody plays.
- With Debug Mode on, the window has buttons for 25 more points, for every rank at once, and to take everything back.

## Where it comes from

`tools/import-aa.cjs` writes `Scripts/Game/Content/AlternateAbilities.json` from the TAKP database: 210 abilities, their costs, levels, classes, needs, effects, waits and spells. Never edit the file by hand. The descriptions are in the tool. How the effects work follows the source of the TAKP server.

## In the code

| File | What |
| --- | --- |
| `Characters/AlternateAbilities.cs` | The list, and the rank of a usable ability as an `AbilityDef` named `aa_<ability>_<spell or rank>` |
| `Characters/AlternateAdvancement.cs` | One character's points and ranks, at `CharacterState.Alternate` |
| `Combat/CombatEngine.Alternate.cs` | What they do in fights and spells |
| `UI/AlternateWindow.cs` | The window |

Anything that an ability improves asks for it: `Alternate.Value(AaEffect.DoubleRiposte)` is the sum of what the ranks give, `Alternate.Most(...)` the best of them, `Alternate.Rank(Aa.TouchOfTheWicked)` a rank. All are 0 without the ability or while its expansion is closed.

## Different from EverQuest

- Attributes now stop at 255, as in EverQuest, unless Planar Power raises that.
- Servants that attack for a while, such as those of Call of Xuzl, cannot be hurt. See [pets](pets.md#servants-and-familiars).
- Hobble of Spirits passes to the target on one pet blow in ten. That number is a guess.

## Melee

`Scripts/Game/Combat/CombatEngine.Mastery.cs` holds what the abilities add to blows, ripostes, strikes, Harm Touch, Lay on Hands and Mend. Chances come from the TAKP server. Warriors and monks also strike a third time from level 60 (13.5% after a double attack), which Flurry builds on. Combat Agility and Combat Stability are simply fewer and weaker blows, because the game has no armor classes of the later server. Improved Lay on Hands heals up to 7,500.

## Rare and special ones

- **Living Shield** makes the warriors' [`/shield`](melee.md#shielding-a-friend) last 12 seconds longer per rank.
- **Permanent Illusion** keeps an illusion through zoning and logging out. Without it, an illusion ends there, as in EverQuest. Minor Illusion and Illusion: Tree always end.
- **Elemental Pact** lets magicians summon pets without using up the reagent, which they still need to carry.
- **Soul Abrasion** strengthens the extra damage of a shadow knight's own weapon blessings.
- **Unfailing Divinity** gives Death Pact and Divine Intervention a second, smaller heal when the first try fails.
- **Dragon Punch** can push the target back. Walls and ledges stop it.
- **Scribble Notes** can be bought but changes nothing, because writing a spell into the book takes no time here.

## Tests

`CAMP_CHECK_ALTERNATE_ONLY=1` with `--self-test` needs no zone: earning, buying, saving, closing expansions, and every usable ability once. `pictures` instead of `1` also saves pictures of the window.
