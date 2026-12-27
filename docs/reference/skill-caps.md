# Class and level skill ceilings

Imported 22,424 TAKP cap rows for the fourteen classic classes through level 50. Bards no longer qualify for Feign Death.

Run node tools/import-skill-caps.cjs path/to/alkabor.sql from the project root. The [TAKP snapshot](../research/zone-populations/tools/sources.json) is a later Mac reconstruction. skill_difficulty names the IDs in skill_caps. The generator maps classic names and both piercing labels. Missing rows mean unavailable. Ship Scripts/Game/Content/SkillCaps.json alongside the server and client.

The project keeps its own Track and Defense rules. Paul chose that Rangers, Druids and Bards all track from level 1, up to 200, 125 and 100, so the imported Track rows are not used ([tracking](tracking.md)). Defense contributes to AC. Level-one setup keeps its existing values for available skills even if the training ceiling differs. No changes to gain probabilities, skill state or guild training. Checked Bard percussion at levels 4 and 5, Bard Feign Death, Warrior Double Attack, Monk Safe Fall and Wizard Evocation.
