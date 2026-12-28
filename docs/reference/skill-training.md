# Skills, guild masters and scrolls

A new character starts with little skill. Skills rise with use and guild masters teach. Spells and songs come with the level up to 20, and from scrolls after that. All of it belongs to the character, so on a server each player's own game decides about it, and the server needs to know nothing. [Languages](languages.md) are taught the same way.

Sources: the game server source EQMacEmu (commit c905527) for the rules, and the TAKP database of 2026-11-18 for class difficulty, guild masters, starting scrolls and the few scrolls whose name differs from the spell. `tools/import-training.cjs` writes them to `Scripts/Game/Content/Training.json`.

## Start

- Every skill that the class has at level 1 is known at 0 and can be practiced. Skills that come later must be taught once by a guild master before they rise or work.
- Some races are born with skills: wood elves, dark elves and halflings hide, halflings and Vah Shir sneak, wood elves and Iksar forage, dwarves sense heading, gnomes tinker (nobody else can).
- Tracking still starts at the cap of the level (Paul's choice for all trackers).
- The spells and songs of level 1 are known and lie on the hotbar.

## Practice

- One use raises the skill with a chance of `min(95, stat / difficulty)`% times `(100 - skill / 2)`%. The stat is Intelligence or Wisdom, or the skill's own stat when that is higher. The difficulty depends on skill and class. A failed try counts half.
- Hits practice the weapon and Offense, misses of a creature practice Defense. Green creatures and duels teach nothing.
- Casting practices the school, its specialization once learned, and Channeling, which rises mostly when a spell survives a blow.
- The [cap of the level](skill-caps.md) still holds. One specialization can pass 50, the others stop there. A specialization saves mana and prevents fizzles in its school.

## Guild masters

- Five practice points come with each new level, and five at level 1. A level that was lost and regained gives none.
- Hail or right-click a guild master of your own class. All 389 that stand in the zones teach. They refuse someone they dislike or cannot see.
- A lesson takes one point and raises the skill by one. Above 10 it costs `(skill - 10)³ / 100` copper, more or less by Charisma and standing. A skill that comes after level 1 starts at the character's level.
- Crafts are taught to 21 and specializations to 50. The rest needs practice.
- `/skills` or the button on the character sheet shows the same window anywhere, without lessons.

## Spells and scrolls

- Up to and including level 20 every spell and song of the class is learned by itself on reaching its level (Paul's choice, `ClassicLeveling.AutoGrantMaxLevel`). It goes to a free slot of the first hotbar. A character that lacks some gets them when it is loaded, and when the host opens an expansion that brings more.
- Spells above level 20 come from scrolls. Right-click a scroll in the bags and press Scribe. It is used up. Bought, looted, traded and quest scrolls all work, and the tooltip names the classes and levels.
- A scroll is refused, and kept, when the class or level is wrong or the spell is known.
- Guild merchants sell the spells of their class from level 1 to four levels above the buyer. Buying puts the scroll in the bags. They do not sell a character what it will learn by itself.
- A scribed spell goes to the first free slot of the first hotbar.
- Under 100 class spells have no scroll in EverQuest's data. The game makes one for them (`Scrolls.Made`).

## Characters from before

A save without practice points is an old one. It keeps all skills and spells. Skills of its class that were never written down are filled to the cap of its level, as the game treated them before. It gets five practice points once. From then on it learns like everyone else.

## Tests

- `CAMP_CHECK_TRAINING_ONLY=1` checks the rules, `CAMP_CHECK_TRAINING_ONLY=gfaydark` also trains, buys and scribes there with a new druid. Both with `--self-test`.
- All other checks play characters with full skills (`Training.FullKits`), as they were written for.
