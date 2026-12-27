# Item research examples

[Catalog](README.md) · [Evidence guide](evidence/README.md)

## Item 13401

[Manastone](records/13250.md#item-13401) illustrates the difference between historical availability and a current server entry. The [January 20, 2000 patch](https://eqarchives.com/patch/view/2000-01-20-1) says it had stopped dropping and limits its use in the planes. The [existing early loot study](../../reference/loot-tables.md) restores it to the Lower Guk evil eye for an earlier state. The raw TAKP links here do not show that route. Quarm has an evil eye reference and a custom recipe 100053. Keep the latter out of a historical drop inference.

In [TAKP effect 940](tables/t-effect-details.tsv), one slot spends 60 HP and another restores 20 mana. The item's cast fields and the underlying spell's cast fields differ. Item behavior also depends on zone restrictions.

## Item 2469

[Guise of the Deceiver](records/02250.md#item-2469) uses effect 590 with click type 1. The equipment mask covers bards and rogues. Do not use that mask alone to decide who can activate an item. The [Firiona Vie Project timeline](https://fvproject.com/index.php/Content_Flags) records a replacement in October 1999. The [project's Lower Guk research](../../reference/loot-tables.md) preserves a ghoul assassin source even though this TAKP snapshot lacks the direct link.

## Item 2472

[Mask of Deception](records/02250.md#item-2472) uses the same spell but click type 5. TAKP has race mask 11499 and Quarm has 16383. The [January patch](https://eqarchives.com/patch/view/2000-01-20-1) mentions a race eligibility fix without publishing the actual mask. Keep this disagreement open. In particular, shared icon 771 and identical AC do not justify merging the two items.

## Item 2300

[Journeyman's Boots](records/02250.md#item-2300) have a Drelzna drop under the Classic_OldWorldDrops pool flag and a Hasten Bootstrutter quest reference. [Drelzna's history](https://wiki.project1999.com/Drelzna) and the [FV Project chronology](https://fvproject.com/index.php/Content_Flags) describe the change from drop to quest. In the [TAKP hand-in branch](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/rathemtn/Hasten_Bootstrutter.lua#L22-L24), the Ring of the Ancients (12268), Shadowed Rapier (7100) and 325p lead to item 2300. Merely counting the two routes would miss the transition.

## Item 1365

[Flowing Black Silk Sash](records/01250.md#item-1365) has a worn Haste effect. The [TAKP spell row](tables/t-effect-details.tsv) for 998 has base 101, cap 150 and formula 102. None is a standalone item haste percentage. Keep the level fields and trigger context with this entry. The card's Quarm examples include custom mobs and do not exhaust the list.

## Same name, different equipment

[Cloth Cap 1001](records/01000.md#item-1001) includes Gnome in its TAKP mask. [Cloth Cap 10152](records/10000.md#item-10152) does not. For Kunark, [2735](records/02500.md#item-2735) is the Fungus Covered Scale Tunic in TAKP. Quarm calls it a Shirt and changes the trade restriction, while a [separate 2880](records/02750.md#item-2880) uses the Tunic name. Keep the IDs and the source labels.

## Item 25210

[Blade of Carnage](records/25000.md#item-25210) links to The Avatar of War, NPC 113244. The ordinary spawn list lacks a static location for that NPC. [The Kael script](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kael/113121.lua#L15) supplies the missing zone evidence. Proc 2675 carries an instant hate effect of 700 in TAKP. Treating that value as weapon damage would distort the item.

## Plane of Time and duplicate boss names

[Hopebringer 23498](records/23250.md#item-23498) points to pool 11213, then loot table 6095 and NPC 223001. Several NPCs are called Tallon Zek. The [Plane of Time phase four encounter](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potimeb/encounters/Phase4.lua#L5-L62) identifies this one through a named constant and a boss list. The static Plane of Tactics version uses a different loot table. TAKP has proc 3577, Wave of Life, with a 120 HP base. Quarm has 3606, Light of Marr, with a 150 HP base. This is a substantive difference between the two [TAKP](tables/t-effect-details.tsv) and [Quarm](tables/q-effect-details.tsv) spell sheets.
