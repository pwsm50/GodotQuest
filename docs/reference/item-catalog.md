# Item catalog

The game has every EverQuest item up to and including Planes of Power, about 26,900. Paul chose that limit on 2026-12-27: the zones that are open decide what can be obtained. Creatures and merchants still follow March 2000.

- `Loot.items.json`: the 3,846 items that creatures drop and merchants sell here ([loot tables](loot-tables.md)).
- `Items.json`: the other 22,885, their spells and pets, and the numbers that the first file lacks. No creature drops them yet. The debug item giver has them all.
- `ItemDef.InWorld` tells the two apart. The loot rules and the icon picker list only the first kind.

## Source

The item research in `docs/research/items` (TAKP database of 2026-11-18, the same one behind the loot tables). Checked: built from the research, 3,845 of the 3,846 loot items come out identical. The other is Efreeti's Key, which the loot importer renames on purpose.

Rebuild with `node tools/import-items.cjs "<EverQuest folder>"`. The folder gives the spell messages and destinations, which the research lacks. Without it they are kept from the last `Items.json`. Run it after `import-loot.cjs`, and do not edit the JSON by hand. An item keeps its id between runs, because saves store it.

Left out: 249 items that only Project Quarm has (its own tokens and event items) and one database note.

## Rules

| What | How it works here |
| --- | --- |
| Required level | Enforced, but the highest level of the [open expansions](expansions.md) is always enough. |
| Recommended level | Below it, the item gives level / recommended level of its numbers. |
| Elemental damage | Added to the weapon's damage. The target may resist part or all of it. |
| Bane damage | Added against the right kind of creature. A weapon is made against a race or a kind of body, and one of the two is enough. Races are EverQuest's numbers from `MobClasses.json`. The 658 creatures without one are told by name (gnolls, skeletons, lizard men, grimlings, owlbears). |
| Focus effects | Damage, healing, cast time, duration, mana cost, reagents and range. Only the best item counts, never for songs. Damage, healing and mana roll from 1 to the full percentage. Range always counts in full, for the area of a spell too. What each one is limited to (level, target, resistance, effect, length, helpful or harmful) is read from its spell. Hate (Furious Bash, Innoruuk's Sarcasm) changes what a spell angers, and Furious Bash a bash as well. Items for pets have a table of their own, see [pets](pets.md#items-that-strengthen-pets). EverQuest also has a kind for resistance (126), but no item or spell up to Planes of Power uses it. |
| Newer armor looks | Materials 17 to 23 show [the armor of Velious](equipment-looks.md). Material 7 has no texture and shows chain. |

The focus and weapon rules follow the TAKP server code. Since 2026-12-29 every focus was compared with it for every class spell: 304,384 pairs, of which 454 differ, all on purpose or because our spell data is older than theirs.

Where focus effects differ from the TAKP server:

- They work in every era. There they start with Luclin.
- Damage over time rolls its bonus once per cast and not at every tick. The average is the same.
- Summoning Haste also quickens the pets of necromancers and beastlords. Otherwise the necromancer's Decaying Bone Idol would do nothing.
- Furious Bash also makes the bash itself anger more. There it only counts for spells, which would leave the warrior's shields without any use.

## Known gaps

- Skill bonuses are not in the data. Light is in a file of its own, see [carried light](fire.md#carried-light).
- Hit points and damage of four summoned pets (Golin, the cleric's hammer, the wizard's sword, the epic elemental) are estimates.
- Seven held items without a local model use the most common model of their type.

## Checks

`CAMP_CHECK_FOCUS_ONLY=1` with `--self-test` casts with focus items on and off and summons every pet with every pet item. Give it a file name instead of 1 to get the table of which focus fits which spell. `CAMP_CHECK_ONLINE_ONLY=focus` checks what reaches others.

`CAMP_CHECK_ITEMFX_ONLY=1` with `--self-test` covers the catalog, levels, focus and bane rules. `CAMP_CHECK_LOOKS=1` and `CAMP_CHECK_ICONS_ONLY=1` cover the models and icons of every item.
