# Reading the item records

[Catalog](README.md) · [Acquisition evidence](evidence/README.md) · [Examples](examples.md)

## Identity and comparison

Use the pair of source and numeric ID as the stable reference within these snapshots. Display names can repeat. One ID can have a different name, trade rule or spell in the other database. The alphabetical index includes Quarm names, but the visible card always opens with the TAKP label when both exist.

[TAKP fields](tables/t-items.tsv) and [Quarm fields](tables/q-items.tsv) preserve the structured columns, including zero values, negative sentinels, source tags and database timestamps. Excluded columns are comment, serialized, serialization and lorefile. No book text, dialogue, client assets or quest code is included. Tabs separate cells. Read as UTF-8 text, with automatic number and date conversion disabled if possible. ∅ denotes null or empty. Embedded line breaks and tabs are flattened. Formula-like text has a leading apostrophe for spreadsheet safety.

[Comparison](tables/differences.tsv) checks common item columns except source, updated, verified and created. Quarm-only fields for minimum and maximum expansion, legacy status and flags stay in its own table. Matching means the compared fields agree. Spawn availability, quest logic and effects in the separate spell tables were outside that comparison. Changes to sellrate alone account for 4,311 field differences. An update or verification timestamp is database history and cannot establish an item's introduction.

## Fields on a card

| Group | Interpretation |
|---|---|
| Type | itemclass distinguishes ordinary items, containers and books. itemtype then describes use or combat skill. Quarm code 52 is left numeric. |
| Restriction masks | slots, classes and races are decoded by bit. All means all 15 classes or 14 races in these client definitions. A dash means no decoded bits. Blank equipment lines are typical of nonequippable items. Check deity and raw masks separately. |
| Classes | WAR warrior, CLR cleric, PAL paladin, RNG ranger, SHD shadow knight, DRU druid, MNK monk, BRD bard, ROG rogue, SHM shaman, NEC necromancer, WIZ wizard, MAG magician, ENC enchanter, BST beastlord. |
| Levels | reqlevel and reclevel give required and recommended item levels. An effect has its own fields. A listed class, race or level does not guarantee a working click. |
| Identity flags | A leading * in lore marks lore, & summoned, # artifact, ~ pending lore. A lore label can differ from the display name. Preserve unfamiliar markers. |
| Trade and persistence | Zero in nodrop or norent sets the corresponding restriction. Values such as -1 and 255 are preserved. Separate fields cover soulbound, GM, FV and quest flags. |
| Weight and storage | WT divides weight by ten. Size is the raw size code. bagsize is the largest accepted size, bagslots the capacity, bagwr the reduction percentage. bagtype matters for specialized containers. |
| Stacks and charges | Only stackable code 1 denotes a stack. Code 3 marks an effect-bearing item in this client. stacksize and maxcharges are separate. Keep -1 distinct from zero. |
| Money | Base price is in copper. 10c = 1s, 10s = 1g, 10g = 1p. Actual transactions depend on sellrate and merchant rules. |
| Combat | damage and delay are source values. Preserve range, elemental type and amount, bane race or body and amount, procrate, skill modifiers, instrument type and value, and all four faction modifier and amount pairs. |
| Attributes | AC armor, HP health, MANA mana. STR STA AGI DEX WIS INT CHA use signed values. MR FR CR DR PR stand for magic, fire, cold, disease and poison resistance. |
| Appearance | icon is the inventory image index. idfile is a model reference. material and color are numeric field values. Different items can share the same model. Actual worn appearance still depends on race, body, slot and available textures. |

## Effects

Filter [TAKP effects](evidence/t-effects.tsv) or [Quarm effects](evidence/q-effects.tsv) by item ID. For click, proc, worn, focus, scroll and bard roles the three card numbers mean type, level and level2 in source order. They are recorded separately because the meaning varies by trigger. Card cast values are casttime and casttime_ in source order. Item timers and reuse groups can override spell behavior.

Use spell ID in [TAKP effect details](tables/t-effect-details.tsv) or [Quarm effect details](tables/q-effect-details.tsv) to see each relevant slot, base, limit, cap, scaling formula, target, resist, range, class levels and timing. This short view omits blank effect 254 and empty later HP slots. Class levels shown are positive values below 127. For completeness the [TAKP spell sheet](tables/t-spells.tsv) and [Quarm spell sheet](tables/q-spells.tsv) include the numeric spell fields and names, including inactive slots. Unresolved references stay visible. An effect's base number alone can be misleading for haste, regeneration and scaling buffs.

## Source register

| Source | Snapshot | SHA-256 of downloaded archive |
|---|---|---|
| [TAKP database](https://github.com/EQMacEmu/Server/tree/c905527b09e5681e77b209fadaf12531e13e7cde/utils/sql/database_full) | alkabor_latest.zip containing alkabor_2026-11-18-04_06.sql | 86a0ad581b4b06e5054264be1d38ce28687607af6fadaf0f572f8957167a6a69 |
| [Project Quarm database](https://github.com/SecretsOTheP/EQMacEmu/tree/4e606e2357585f4e9c3b8fffc67995c12950e03b/utils/sql/database_full) | quarm_2026-10-25-22_33.tar.gz | 4abb63f1b2e4804317a8ace4686ca0b2510574429371f3e49e0b9d1875586ba7 |
| [TAKP quests](https://github.com/EQMacEmu/quests/tree/32a97f184674f37eaba375fa0cbe50044386f6c8) | Main archive, 5,548 Lua files | 687b50d20abd9827ceb849fa9d73d435ac47060c91a221ae64a8d4cb3fa39417 |
| [Quarm quests](https://github.com/SecretsOTheP/quests/tree/57bd492d5abf9961fa547fcfe53a775ea2ff3e25) | Pinned archive, 5,859 Lua files | 971d43f0f1599d3d352f702d7dc88ec3aa41694206d473911165ab0085faf451 |

The database hashes match the [existing research register](../zone-populations/tools/sources.json). Items, spell and relationship data are factual extracts from those reconstructions. The project key comes from [the existing item file](../../../Scripts/Game/Content/Loot.items.json) at project revision 7f554c3. A matching key says nothing about how many of the researched fields are already implemented.

Field references at the same TAKP server revision include [item definitions](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/common/item_data.h), [equipment slots](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/common/patches/mac_limits.h), [race masks](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/common/races.h), [class masks](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/common/classes.h), [skills](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/common/skills.h) and [spell effect definitions](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/common/spdat.h). Where a Quarm-specific meaning has not been verified, prefer the raw field over a shared label.
