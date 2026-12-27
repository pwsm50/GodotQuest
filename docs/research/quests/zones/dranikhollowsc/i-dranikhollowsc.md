# dranikhollowsc · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Anetal](#i01186) · [player](#i01187)

## I01186

**Anetal** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranikhollowsc/Anetal.lua)

NPC candidates 320027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | ? #69969 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranikhollowsc/Anetal.lua#L5) compassionate, brother, goodbye, knight, return · request, gratitude · variable • set\_global "paladin\_epic\_hollowc", "2", 5, "F" • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01187

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dranikhollowsc/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 3 | door\_id == 2 | MovePC 302, -2050.25, 606.5, 202.3, 114 |

