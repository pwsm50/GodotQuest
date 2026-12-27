# riftseekers · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[player](#i05864) · [script init](#i05865) · [Taromani](#i05863)

## I05864

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riftseekers/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 3 | qglobals\["ranger\_epic"\] == "8" and qglobals\["rng\_spawn\_rss"\] == nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(334087) | load\_encounter "ranger\_2\_0" • unique\_spawn #Craftmaster\_Tieranu · 334087, 0, 0, 2.8, 1382, 60.5, 320 • set\_global "rng\_spawn\_rss", "1", 2, "H2" |
| event\_loot · 12>14>15 | NPC:Class() == "Ranger" and e.item.ID == 11427 → qglobals\["ranger\_epic"\] == "8" → qglobals\["rng\_rss\_chest"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "rng\_rss\_chest", "1", 5, "F" |

## I05865

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riftseekers/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "king" |
| file · - | — | load\_encounter "queen" |

## I05863

**Taromani** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/riftseekers/Taromani.lua)

Empty file. No dialogue inferred.

