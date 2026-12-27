# chambersc · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[death touch](#i00833) · [player](#i00834) · [script init](#i00835)

## I00833

**death touch** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersc/306020.lua)

NPC candidates 306020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_tick · 12>13 | client.valid → client.X \> -64 or client.Y \< 122 | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersc/306020.lua#L14) subjected, tolerated, breach, return, trials · request |
| event\_tick · 12>13>15 | client.valid → client.X \> -64 or client.Y \< 122 → warnings \>= 10 | [L16 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersc/306020.lua#L16) Die, warnings, warned, booms, voice, deep · conflict |

## I00834

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersc/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 8 | e.item.ID == 52171 | signal Master\_of\_Subversion · 306001, 1 |
| event\_loot · 11 | e.item.ID == 52172 | signal Master\_of\_Subversion · 306001, 2 |
| event\_loot · 14 | e.item.ID == 52173 | signal Master\_of\_Subversion · 306001, 3 |
| event\_loot · 17>18 | e.item.ID == 56016 and e.corpse.NPCTypeID == 306009 → NPC:GetGlobal("cleric20\_mpg\_drop") == "1" | DelGlobal "cleric20\_mpg\_drop" |
| event\_zone · - | — | signal Master\_of\_Foresight · 306019, 9 |

## I00835

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersc/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'mpg\_subversion' |
| file · - | — | load\_encounter 'mpg\_foresight' |

