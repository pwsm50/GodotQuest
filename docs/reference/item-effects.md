# Item effects

Items cast their spell when used, weapons proc in combat, and worn effects last while the item is on. Of the items that drop or are sold, 100 have a click, 58 a proc and 15 a worn effect (not counting haste, which works through [gear](loot-and-inventory.md#gear-slots)). The [item catalog](item-catalog.md) adds about 1,500, 700 and 600 more.

## In the game

- **Use:** right-click the item in a bag or in its gear slot and press Use in [its window](tooltips.md#item-windows), or use it from a hotbar. The tooltip names the spell, how the item has to be used, and the charges left.
- **Where it works:** some items work from any slot, some only when worn, some only for their classes. This comes from the item data.
- **Charges:** potions and other expendables are gone after the last charge. Wands and the like stay, empty. A stack loses one item a use. Spent charges move with the item and are saved. A new copy is full, and no merchant recharges one.
- **Casting:** an item without a cast time works at once, at most four times a second. That is how the Manastone can be used quickly. Other casts can be interrupted, and cost no mana.
- **Target:** harmful spells need a target in range. Helpful ones land on the player. Nullify Magic strips the target, or the player when there is no target.
- **Procs:** each swing rolls once per hand, hit or miss. The chance is `(0.0004166667 + 0.000011437908 x dexterity, at most 255) x weapon delay`. The level on the item is required. With average dexterity that is about one proc every two minutes.
- **Poison:** rogues from level 18 who have learned Apply Poison, on a piercing weapon in the main hand. It sticks with a chance of (skill + level) / 200, at most 95%, and always with Poison Mastery. The vial is used up either way. The first blow of that hand that hurts delivers it. These are the TAKP server's rules, whose author calls the chance a guess.
- **Worn effects:** they never time out, are not shown as buffs, and do not add up when two items have the same one. The level on the item sets the strength and is no requirement.
- **Buffs:** double-click a buff to remove it, for example to end an illusion.

## Hotbars

Drag an item from a bag, its gear slot or the inventory to a hotbar, or pick it up and click the slot. The item stays where it is. Only things that do something when used go there, and bags, which open and close.

The slot shows how many are left, or the charges, and turns dark when there are none. It works again with the next one. A worn item is used first, then the first one in the bags that has a charge. `/cast` with the slot's number uses it too, also in a macro. A right-click clears the slot. Each player's game keeps its own hotbars, so nothing about them goes over the server.

Code: `Scripts/UI/ActionBarUI.Items.cs`.

## Special effects

| Effect | What happens |
| --- | --- |
| Manastone | 60 health become 20 mana. It refuses when that would kill. |
| Illusions | The body, its height and the faction reaction change. Creatures that now think otherwise decide again whether to attack. The Guise and the Mask of Deception give a dark elf, the Amulet of Necropotence a skeleton. |
| Invisibility | Creatures overlook the player, except those that see the invisible. The kind that hides from the undead works on those only. Attacking or casting ends it. |
| Levitation | Floating a meter above the ground or the water, and slow falls. See [below](#levitation). |
| Divine Aura | Nothing hurts the player, who cannot attack or cast meanwhile. |
| Gate, Circle of Karana and others | Travel to the guild hall or the spell's zone. A zone is prepared first if it was never visited. |
| Shadow Step | A jump of up to 15 m in a random direction. The distance is a guess. |
| Glimpse | The camera zooms in. |
| Reclaim Energy | The pet goes, and returns up to 75% of its mana cost. |
| Identify | Pick up the item to ask about, then right-click the one that identifies. It tells the lore text in the chat. 4,900 items have one that says more than their name. |
| Resurrection | Raises the nearest corpse in reach, the player's own or another player's, and gives back the share of the debt that the spell has. Another player is asked first, as with the [class spell](experience-and-death.md#bind-points-and-resurrection). |
| Bind Affinity, Translocate, Arx Foris | Bind here, go home after a question, or go to Sanctus Seru. |
| Summon Companion, Tiny Companion, Burnout and others for pets | They work on the pet and need one. |
| Voice Graft | What the owner says comes from the [pet](pets.md). |
| Concussion | The target hates the player less. |
| Screech Immunity | The screech of an owlbear does nothing. |
| Staffs and wands that summon | The pet of that spell, with its level and hit points. |

Items made for this game, from Terrorantula, have [their own page](raid-gear.md), and so has [the Breastplate of the Sleeper](sleepers-breastplate.md).

## Levitation

Paul asked for a meter off the ground at all times, and a very floaty feel (2026-12-28). All numbers here are set by feel.

- Only the picture floats that meter. The body that bumps into things stays on the ground or the surface of the water, or drifts down to it, so stairs, ships, saved places, corpses and the reach of creatures work as for anybody else. `PlayerController.FloorPosition` is that place as drawn, `VisualPosition` the floating one.
- `Hover.cs` holds the height with a soft spring. Ground that rises does not lift them (Paul, 2026-12-28): it uses up the height until they touch it and slide along, and a push of at most 0.7 m/s (`PushSpeed`) brings them back up. So nobody floats who runs up a hill, until they stop or reach the top, and a step of half a meter only comes closer. Jumps take the height along. The sway of up to 8.5 cm comes on top.
- Under a low ceiling, and before a low door, `HoverRoom` takes them down so far that the head fits.
- Speed changes gradually (`LevitateGlide`), and they glide on for about 0.9 m. A jump is 1.6 m high as always, with a third of the gravity. In the air they sink at 1 m/s at most until they float above the next ground.
- Ground that falls away faster than that lets them go (Paul, 2026-12-28): over a slope, a stair or an edge the body itself leaves the ground (`FloatOff`) and drifts down, so running off a hill carries them far out over the valley. Nobody is hurt by it.
- Sitting works in the air. The dead, those who feign death, climbers and swimmers do not float.
- Online each game tells its height above the floor in `PlayerMove.Hover`, and the others draw it (`SpawnedNpc.Hover`). The server's rules use the place on the floor. Test players float too, but do not cross water on foot.
- Tests: `CAMP_CHECK_FEEL_ONLY=levitate` and `CAMP_CHECK_ONLINE_ONLY=levitate`, with `--self-test`.

## Sources

- Charges in the loot data are charges, not copies: a wand with 5 charges drops once.
- Items and spells come from the TAKP database, a later emulator set to March 2000. Spells use the client file of 14 March 2000 where it has them. The proc formula, cast rules and the behavior of empty items come from the same emulator's code, not from the period.
- `tools/import-items.cjs` adds the spells of the [item catalog](item-catalog.md) in `Items.json`.
- `tools/import-loot.cjs` writes `Loot.items.json` (which item has which effect) and `ItemSpells.json` (the spells and pets). `tools/eq-spells.cjs` is shared with the mob spell builder. Do not edit the JSON by hand.

## Code

- `Scripts/Game/Combat/CombatEngine.ItemEffects.cs`: use, targets, procs and what lands.
- `Scripts/Game/Combat/SpellEffects.cs`: turns a spell into a lasting effect, for players and mobs.
- `Scripts/Game/Items/ItemUse.cs`: one item where it lies, and its charges.
- `Scripts/Game/GameplaySession.ItemEffects.cs`: travel, illusions, levitation and zoom.

## Known gaps

- The tree illusion uses the treant, because trees are not creature models. An illusion whose model is missing keeps the old body. Wolves, bears, werewolves, frogloks, imps, scarecrows, spectres, elementals and trees show nothing of the gear. Skeletons show their weapons.

## Checks

`CAMP_CHECK_ITEMFX_ONLY=1` with `--self-test` checks the rules without assets and uses every item once. A zone code in place of the 1 also checks illusions, levitation, zoom and travel in that zone. `CAMP_CHECK_INVENTORY_ONLY=1` checks the right-click, charges and hotbars with the pointer.
