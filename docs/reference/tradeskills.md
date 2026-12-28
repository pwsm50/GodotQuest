# Tradeskill recipes and combine rolls

Imported 7,399 recipes and 277 object records. Combines validate quantities, trades, containers and era gates and return products, failure returns and skill gains.

Run node tools/import-recipes.cjs from the repository root. [Recipe rows](../research/items/evidence/t-recipes.tsv) and [object rows](../research/items/evidence/t-object.tsv) use TAKP item IDs and object type codes. Objects include non-stations. Pass the actual container item ID or station type. Supply each ingredient once per unit, the character's effective cap and expansion (0 classic through 4 PoP). Use the explicit recipe ID to distinguish matches. Load once from the project root or pass the deployed JSON path.

[Later TAKP rules](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/tradeskills.cpp#L105-L441) supply class restrictions, the two trivial curves, 5–95% limits and two skill checks. Difficulty comes from skill_difficulty in the [same dump](../research/zone-populations/tools/sources.json). No AA bonuses. Pass a server-owned random generator. Null consumes nothing. Otherwise consume inputs once, use the returned quantities and consume the container only when indicated. Quest recipes still need their scripted events. TradeskillChecks.Run exercises recipe 203.

## Playing

Press C with a kit in your inventory or within four metres of a labeled station. Select a container and recipe, search by ingredient or product, and choose Combine. Ingredient counts come from the whole pack. A consumed kit must be empty. A failed roll consumes inputs and gives back only the recipe's failure entries. Results use normal inventory storage including overflow. Skills use the existing skill dictionary.

Recipes and stations follow the [open expansions](expansions.md), without optional flags. The importer reads container types from the TAKP item table and normalizes absent object flags. Placed objects use the zone mapper and an interaction label, without adding collision or new models. Four metres is a local interaction choice. The spellbook and crafting window remain independent. Run the headless self-test with CAMP_CHECK_WORKSHOP_ONLY=1 to check the UI, recipe 203, an actual forge combine and a mixing bowl.

For an item with charges, the recipe's count means charges: a ten-dose potion is one bottle with ten doses. Until 2026-12-28 292 recipes made that many full items, such as ten bottles of ten doses. Used charges stay used when a recipe hands the same item back, unless it recharges it.
