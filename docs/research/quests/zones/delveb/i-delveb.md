# delveb · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[script init](#i01140) · [Tirranun](#i01139)

## I01140

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/delveb/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · 2 | version == instance\_version.tirranuns\_delve\_have\_note\_will\_travel | load\_encounter "have\_note\_will\_travel" |
| file · 4 | version == instance\_version.tirranuns\_delve\_calling\_emoush | load\_encounter "emoush" |
| file · 6 | version == instance\_version.tirranuns\_delve\_storming\_the\_goblin\_palace | load\_encounter "storming\_the\_goblin\_palace" |
| file · 8 | version == instance\_version.tirranuns\_delve\_a\_goblins\_escort | load\_encounter "a\_goblins\_escort" |
| file · 10 | version == instance\_version.tirranuns\_delve\_fanning\_the\_flames | load\_encounter "fanning\_the\_flames" |

## I01139

**Tirranun** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/delveb/%2523Tirranun.lua)

NPC candidates 342066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 10 | e.joined and banish | set\_timer "banish\_top", 45000 |
| event\_combat · 14 | not e.joined and phaseone | set\_timer "Heal", 5000 |
| event\_combat · 19 | not e.joined and not phaseone | depop 342066 • depop\_all 342065 • spawn2 #Tirranun · 342066, 0, 0, -742.57, 2866.09, 41.52, 9.0 |
| event\_death · 28 | not has\_died | [L44 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/delveb/%2523Tirranun.lua#L44) Tirranun, Alarmingly, recovering, expelled, smolders, volcanic, appears • CastSpell 6538, NPC.ID • SetAppearance 3 • stop\_timer 'banish\_top' • set\_timer "Aoe", 60 \* 1000 • set\_timer "Adds", 20 \* 1000 • set\_next\_inc\_hp\_event 80 |
| event\_timer · 60>64>66 | e.timer == "banish\_top" → top\_hate.valid and top\_hate:IsClient() → top\_client.valid | MovePCInstance 342, inst\_id, -583.00, 2503.00, -87.39, 254.3 |
| event\_timer · 73 | e.timer == "Form" | CastSpell 6540, NPC.ID |
| event\_timer · 75 | e.timer == "Aoe" | CastSpell 6536, NPC.ID |
| event\_timer · 77 | e.timer == "Aoe\_two" | CastSpell 6537, NPC.ID |
| event\_timer · 79 | e.timer == "Heal" | SetHP NPC.MaxHP |
| event\_timer · 82 | e.timer == "Adds" | spawn2 #whorl\_of\_searing\_ashes · 342065, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • AddToHateList NPC.Target, 1 |
| event\_hp · 89 | e.inc\_hp\_event == 80 and not banish | SetAppearance 0 • CastSpell 6540, NPC.ID • set\_timer "Form", 25000 • set\_timer "Adds", 15000 • set\_next\_inc\_hp\_event 90 |
| event\_hp · 96 | e.inc\_hp\_event == 90 and not banish | SetHP NPC.MaxHP • AddToHateList NPC.Target, 1 • set\_timer "Adds", 10 \* 1000 • set\_timer "Aoe\_two", 45 \* 1000 |
| event\_death\_complete · - | — | spawn2 a\_chest · 342067, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

