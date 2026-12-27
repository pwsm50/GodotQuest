# chambersa · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[death touch](#i00827) · [player](#i00828) · [script init](#i00829)

## I00827

**death touch** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersa/304021.lua)

NPC candidates 304021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_tick · 12>13 | client.valid → client.X \> -64 or client.Y \< 122 | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersa/304021.lua#L14) subjected, tolerated, breach, return, trials · request |
| event\_tick · 12>13>15 | client.valid → client.X \> -64 or client.Y \< 122 → warnings \>= 10 | [L16 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersa/304021.lua#L16) Die, warnings, warned, booms, voice, deep · conflict |

## I00828

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersa/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 12>13 | e.item.ID == 56016 and e.corpse.NPCTypeID == 304013 → NPC:GetGlobal("cleric20\_mpg\_drop") == "1" | DelGlobal "cleric20\_mpg\_drop" |

## I00829

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chambersa/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'mpg\_fear' |
| file · - | — | load\_encounter 'mpg\_hate' |

