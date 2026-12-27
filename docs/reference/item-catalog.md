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
| Required level | Enforced, but level 50 is always enough, because nobody gets higher here. |
| Recommended level | Below it, the item gives level / recommended level of its numbers. |
| Elemental damage | Added to the weapon's damage. The target may resist part or all of it. |
| Bane damage | Added against the right kind of creature. Creatures have no race number here, so gnolls, skeletons and lizard men are told by name. |
| Focus effects | Damage, healing, cast time, duration and mana cost. Only the best item counts, never for songs. Damage, healing and mana roll from 1 to the full percentage. |
| Newer armor looks | Materials 7 and 17 to 23 show the older leather, chain, plate or monk texture, chosen by which classes wear them. |

The focus and weapon rules follow the TAKP server code. The focus part was read from a summary of it, so check it before building more on it.

## Known gaps

- 128 items cast something the game does not have: horses, resurrection, size changes, curses, bind points, swarm pets and others. They say so and keep their charge.
- Bane damage against the later races (grimlings, shissar and so on) does nothing, because those creatures are not here.
- Focus effects for range, reagents and resistance, and those for one certain spell, do nothing.
- Spell scrolls are items only. Spells are still learned from the vendors.
- Skill bonuses, weight, light and deity limits are not in the data.
- Hit points and damage of four summoned pets (Golin, the cleric's hammer, the wizard's sword, the epic elemental) are estimates.
- Seven held items without a local model use the most common model of their type.

## Checks

`CAMP_CHECK_ITEMFX_ONLY=1` with `--self-test` covers the catalog, levels, focus and bane rules. `CAMP_CHECK_LOOKS=1` and `CAMP_CHECK_ICONS_ONLY=1` cover the models and icons of every item.
