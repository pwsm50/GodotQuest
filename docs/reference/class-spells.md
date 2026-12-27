# Class spells

All eleven classes that cast have their spells and songs up to level 50. Warriors, monks and rogues had none.

## Source

- The spells come from the game client's own spell file of 14 March 2000, from the Kunark disc ([eq-archives](https://github.com/dbsanfte/eq-archives)). It gives names, levels, mana, cast times, durations and strengths as they were just before Kunark.
- **Later source:** a TAKP database dump of 2026-11-18 fills what the client file leaves to the server: how well a spell cuts through resistance, some upper limits, icon numbers, the level, health and damage of pets, and whether four spells are helpful. Every spell of the client file has the same number and name there.
- `tools/import-class-spells.cjs` writes `Scripts/Game/Content/ClassSpells.json`. Change the tool, not the file. Its first lines say how to run it.

| Class | Spells | Class | Spells |
| --- | --- | --- | --- |
| Bard | 43 | Necromancer | 113 |
| Cleric | 100 | Paladin | 40 |
| Druid | 111 | Ranger | 43 |
| Enchanter | 153 | Shadow Knight | 41 |
| Magician | 124 | Shaman | 116 |
| Wizard | 78 | | |

Gate, rings, circles and portals are not in these numbers. They come from the [zone lines](zone-lines.md#travel-spells).

## What became of the older spells

- The hand-written spells above level 20 are gone. EverQuest's own took their place, or nothing where EverQuest had no such spell for the class, such as the druid's Superior Healing.
- 22 hand-written spells of level 20 and below were really learned later. They moved to that level. Examples: cleric Greater Healing is level 24, enchanter Clarity 29, druid Regeneration 34, magician Blaze 34.
- The other hand-written spells up to level 20 and all hand-written bard songs stay as they were, at their own levels and strengths. Real spells and songs with other names were added beside them.
- A character who learned a moved spell keeps it, and can cast it again at its real level. Hotbars skip spells that no longer exist.

## Rules

- Levels 1 to 20 are learned for free, as before. Above that a scroll teaches the spell. See [merchants](merchants.md#scrolls).
- Damage and healing grow with the caster's level by the spell's own formula, up to its limit. The spell window shows the range from the level where the spell is learned to 50.
- **Stacking** goes slot by slot, as in EverQuest. If two helpful spells change the same thing in the same slot, the stronger one stays, and a weaker one "did not take hold". The same holds for slows and lost resistance on a mob. Harmful spells that wound over time all work side by side. Of all haste from spells and songs only the best counts, plus the best worn haste. Slows no longer add up, and a snare slows only the feet.
- Rains fall three times, 2.5 seconds apart, on up to four enemies. Other spells aimed at an area also hit up to four, and those around the caster hit everyone in reach.
- Spells for animals, the undead or summoned creatures refuse anything else. Charm, fear, stun and sleep do nothing to targets above their level limit.
- Lifetaps give the caster what they take, at once or over time. Shadow Knights and necromancers can also give their own health or strength away.
- Pets have the level, health and damage of their TAKP counterparts. Haste, strength, armor and healing spells work on them.
- Better instruments strengthen a song's damage, healing, armor, attributes and resistances, but not haste, slows or mana.
- Spells reach 40 m whatever their range in EverQuest, and need no reagents.

## Not in the game

These only do things the game does not have, so they are left out: Bind Sight, Eye of Zomm, Identify, Invisibility versus Animals, Lyssa's Cataloging Libretto, Lyssa's Solidarity of Vision, Sense Animals, Sense Summoned, Sense the Dead, Sentinel, Shrink, Sight Graft, Summon Corpse, True North and Voice Graft.

Bind Affinity, Locate Corpse, Revive, Resuscitate and Resurrection are described in [experience and death](experience-and-death.md).

Some spells do only part of what they should. Gravity Flux hurts but does not throw anyone up, absorbing magic damage does nothing, and night vision, seeing the invisible and breathing water only show as a buff.

## Code and checks

`ClassSpells.cs` reads the file, turns each spell into an ability and holds the stacking rule. `CombatEngine.ClassSpells.cs` casts them. What a spell does to its target is shared with [item effects](item-effects.md). `CAMP_CHECK_SPELLS_ONLY=1` with `--self-test` checks the catalog and the rules, and casts every spell once.
