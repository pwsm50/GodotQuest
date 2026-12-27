# Foraging and fishing by zone and skill

Imported 1,213 forage and 149 fishing records. The server can resolve an attempt without changing inventory.

Run node tools/import-forage.cjs at the project root. Forage.Load reads [forage](../research/items/evidence/t-forage.tsv) and [fishing](../research/items/evidence/t-fishing.tsv) data via Forage.json. Supply the zone short name, skill, server random generator, expansion (0 classic to 4 PoP) and optional flags. Results use research item IDs. The caller still handles access, skill increases, hunger, tools and bait, pole breakage and item delivery. No UI.

[Later TAKP selection](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/forage.cpp#L45-L206) uses weighted forage and equal fishing weights with four common catches. [Attempt rolls](https://github.com/EQMacEmu/Server/blob/c905527b09e5681e77b209fadaf12531e13e7cde/zone/forage.cpp#L387-L548) follow the emulator including junk outcomes. Its author marks the beta fishing rules uncertain. Here the fishing pool uses the actual skill instead of TAKP's constant 255 so the researched thresholds work. ForageChecks.Run checks the OOT threshold and expansion, empty pools and critical failures.
