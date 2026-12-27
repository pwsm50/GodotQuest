# Foraging and fishing by zone and skill

Imported 1,213 forage and 149 fishing records. The server can resolve an attempt without changing inventory.

Run node tools/import-forage.cjs at the project root. Forage.Load reads [forage](../research/items/evidence/t-forage.tsv) and [fishing](../research/items/evidence/t-fishing.tsv) data via Forage.json. Supply the zone short name, skill, server random generator, expansion (0 classic to 4 PoP) and optional flags. Results use research item IDs. Gathering handles access, skill increases, poles, bait and delivery. Hunger-based overrides are deferred.

[Later TAKP selection](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/forage.cpp#L45-L206) uses weighted forage and equal fishing weights with four common catches. [Attempt rolls](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/forage.cpp#L387-L548) follow the emulator including junk outcomes. Its author marks the beta fishing rules uncertain. Here the fishing pool uses the actual skill instead of TAKP's constant 255 so the researched thresholds work. ForageChecks.Run checks the OOT threshold and expansion, empty pools and critical failures.

## Playing

Open the spellbook with V and drag Fishing or Forage to a hotbar. Fishing accepts a carried or primary-hand pole and carried bait. The 10-second reuse and a shoreline check within four metres horizontally and three below are local tuning choices. Checks use existing water regions and reject lava, slime, flight and swimming. A refused attempt (no pole, no bait, no water, or an item still being moved) costs no items and does not start the reuse time. A real attempt that finds nothing does. Fishing uses TAKP item types 36 and 37. These are instant ability events, without a casting animation or equipment bonuses.

[Project 1999 Forage](https://wiki.project1999.com/Skill_Forage) supplies the 100-second reuse and Wood Elf starting skill of 50. TAKP class caps grant Rangers at 3, Druids at 5 and Bards at 12. A racial floor of 50 remains in effect until the class ceiling passes it. Others start at one when unlocked. Valid attempts use the existing skill-up curve, including misses, and existing character skill storage. Old saves regain the ability list after equipment restoration. Use CAMP_CHECK_GATHERING_ONLY=1 with the headless self-test.
