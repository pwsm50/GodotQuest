# chambersd · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[death touch](#i00836) · [player](#i00837) · [script init](#i00838)

## I00836

**death touch** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersd/307006.lua)

NPC candidates 307006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_tick · 12>13 | client.valid → client.X \> -64 or client.Y \< 122 | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersd/307006.lua#L14) subjected, tolerated, breach, return, trials · request |
| event\_tick · 12>13>15 | client.valid → client.X \> -64 or client.Y \< 122 → warnings \>= 10 | [L16 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersd/307006.lua#L16) Die, warnings, warned, booms, voice, deep · conflict |

## I00837

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersd/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 12>13 | e.item.ID == 56016 and e.corpse.NPCTypeID == 307005 → NPC:GetGlobal("cleric20\_mpg\_drop") == "1" | DelGlobal "cleric20\_mpg\_drop" |

## I00838

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersd/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'mpg\_efficiency' |
| file · - | — | load\_encounter 'mpg\_specialization' |

