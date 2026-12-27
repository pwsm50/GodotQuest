# westkorlach · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Grokui, the Slumbering Basilisk](#i07969)

## I07969

**Grokui, the Slumbering Basilisk** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westkorlach/Grokui%252C_the_Slumbering_Basilisk.lua)

NPC candidates 358047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 80 |
| event\_combat · 6 | not e.joined | SetHP NPC.MaxHP • set\_next\_hp\_event 80 |
| event\_hp · 15 | e.hp\_event == 80 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westkorlach/Grokui%252C_the_Slumbering_Basilisk.lua#L19) increases, strength, anger, gains • SetHP 430000 • set\_next\_hp\_event 60 |
| event\_hp · 21 | e.hp\_event == 60 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westkorlach/Grokui%252C_the_Slumbering_Basilisk.lua#L25) increases, strength, anger, gains • SetHP 430000 • set\_next\_hp\_event 40 |
| event\_hp · 27 | e.hp\_event == 40 | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westkorlach/Grokui%252C_the_Slumbering_Basilisk.lua#L31) increases, strength, anger, gains • SetHP 430000 • set\_next\_hp\_event 20 |
| event\_hp · 33 | e.hp\_event == 20 | [L37 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westkorlach/Grokui%252C_the_Slumbering_Basilisk.lua#L37) increases, strength, anger, gains • SetHP 430000 • set\_next\_hp\_event 10 |
| event\_hp · 39 | e.hp\_event == 10 | [L43 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/westkorlach/Grokui%252C_the_Slumbering_Basilisk.lua#L43) increases, strength, anger, gains • SetHP 430000 |

