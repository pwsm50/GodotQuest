# Acquisition evidence

[Catalog](../README.md) · [Field guide and pinned sources](../method.md#source-register) · [Worked examples](../examples.md)

Keep the same source prefix throughout each lookup. The tables retain disabled, seasonal, alternate and custom entries. An item card gives at most three distinct labels per role for each source. Extra counts are additional labels, not chances or numbers of spawn points. [Preview index](../index/source-samples.tsv) lists these counts. Locations in those previews are the possible static zones of the NPC, even if a particular spawn is inactive.

## Tracing a source

| Evidence | TAKP | Quarm | How to use it |
|---|---|---|---|
| Zone lookup | [T](../index/t-by-zone.tsv) | [Q](../index/q-by-zone.tsv) | Search the short name. For each item and role, identical zone references are collapsed. |
| Zone dictionary | [T](t-zones.tsv) | [Q](q-zones.tsv) | Resolve numeric zone IDs and expansion tags. 0 Classic, 1 Kunark, 2 Velious, 3 Luclin, 4 Planes of Power. Keep other values separate. |
| Drop entries | [T](t-drops.tsv) | [Q](q-drops.tsv) | Item to pool, charges, weight or chance, level limits, equip and gating fields. |
| Pool links | [T](t-pools.tsv) | [Q](q-pools.tsv) | Pool to loot table. Check probability, multiplier range, minimum and maximum picks. |
| Global rules | [T](t-global.tsv) | [Q](q-global.tsv) | Loot table to level, zone and other eligibility rules that can bypass a particular NPC's normal table. |
| NPCs | [T](t-npcs.tsv) | [Q](q-npcs.tsv) | Match loot table or merchant list to numeric NPC IDs. Same-name NPCs can have entirely different roles. |
| NPC groups | [T](t-groups.tsv) | [Q](q-groups.tsv) | NPC to spawn group, relative chance, times and conditions. |
| Locations | [T](t-locations.tsv) | [Q](q-locations.tsv) | Group to zone, point, enabled flag, conditions and original database coordinates. |
| Scripted spawns | [T](t-scripted-spawns.tsv) | [Q](q-scripted-spawns.tsv) | Numeric first argument in spawn2 or unique_spawn. Inspect the event and prerequisites before assuming availability. |
| NPC hints | [T](t-npc-hints.tsv) | [Q](q-npc-hints.tsv) | Named numeric constants matching NPC IDs. A reference can concern a different zone or a check rather than a spawn. |
| Merchant stock | [T](t-stock.tsv) | [Q](q-stock.tsv) | Item to list, slot, faction, level, classes, quantity and gates. Join to NPCs on merchant list. |
| Crafting | [T](t-recipes.tsv) | [Q](q-recipes.tsv) | Select the item and then all rows for its recipe ID. Separate success, failure, component counts and combine containers. Check enabled, quest, trivial, nofail and container replacement fields. |
| Script references | [T](t-quests.tsv) | [Q](q-quests.tsv) | Hand-ins, grants, random pools, inventory checks and script loot with file and line. |
| Hand-in bundles | [T](t-bundles.tsv) | [Q](q-bundles.tsv) | Literal item numbers and coin for each recognized turn-in test. Repeated numbers preserve multiple copies. |
| Manual script review | [T](t-review.tsv) | [Q](q-review.tsv) | Recognized calls without a resolved literal item. Some handle only money or experience. |
| Fishing | [T](t-fishing.tsv) | [Q](q-fishing.tsv) | Zone, skill threshold and selection value. |
| Foraging | [T](t-forage.tsv) | [Q](q-forage.tsv) | Zone, level and selection value. |
| Ground spawns | [T](t-ground_spawns.tsv) | [Q](q-ground_spawns.tsv) | Zone, placement bounds, model, quantity and source timer. |
| Objects | [T](t-object.tsv) | [Q](q-object.tsv) | Placement and item references. These can be scenery. Zero is retained in the evidence only. |
| Starting gear | [T](t-starting_items.tsv) | [Q](q-starting_items.tsv) | Race, class, deity, zone, charges, GM status and slot. |
| Spell links | [T](t-effects.tsv) | [Q](q-effects.tsv) | Item to effect or scroll. For summon rows, the final fields give effect 32 or 109 and slot. For components they give index, count and no-expend field. |

## Interpreting the evidence

A combined gate cell lists minimum expansion, maximum expansion, required flags and disabled flags in that order, separated by slashes. A -1 bound is unbounded in the project's existing loot research. Empty flag lists are allowed. Check the item, entry, pool, loot table, spawn, zone and any scripted rules together. A 100 in one column does not establish a guaranteed drop. No player-facing per-kill percentage was calculated here. See the [project's launch-zone loot study](../../../reference/loot-tables.md) for its calculations.

The zone indexes include static placements, script calls and lower-confidence hints, plus direct quest, gathering, starter and object references. Some rows refer to script folders instead of zones. Recipe, global and summon sources may have no fixed location. Origins of ingredients or quest inputs do not automatically propagate to the final reward.

Quest references come from reading script text without execution. The scan recognizes numeric SummonItem, the sixth QuestReward argument, AddItem, simple ChooseRandom pools, numbered check_turn_in items and selected inventory calls. Script check is a lead only. A grant can be an item returned to the player, an event reward or a conditional branch. Multi-line tables, wrappers, computed IDs and indirect calls can escape detection. Hand-in bundles and reward candidates must be connected by checking control flow in the cited file. Never assume every reward in the same file follows every hand-in.

The acquisition column counts drop, global, vendor, craft output, failure output, script grant or loot, fishing, forage, ground, object, starting and spell-summon candidates. Equipment effects, hand-ins, recipe inputs, combine vessels, inventory checks and reagents alone do not qualify. [Unmatched numeric references](../index/unmatched.tsv) can mean a world container type, a sentinel or an item missing in that source. They have no invented item records.
