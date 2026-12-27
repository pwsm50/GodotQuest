# mmcc · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[ft](#i03908) · [player](#i03910) · [rt](#i03909) · [script init](#i03911)

## I03908

**ft** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/_ft.lua)

NPC candidates 243605

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/_ft.lua#L10) information, footsteps, activity, intruder, alarmed · conflict |
| file · - | — | [L15 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/_ft.lua#L15) Something, Whatever, anticipation, slaughter, menacing, lingers, scrapes |
| file · - | — | [L20 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/_ft.lua#L20) Something, Whatever, anticipation, slaughter, menacing, lingers, scrapes |
| file · - | — | [L25 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/_ft.lua#L25) Something, Whatever, anticipation, slaughter, menacing, lingers, scrapes |
| event\_spawn · 34 | dist \< 10 | SetEntityVariable "emote\_index", tostring(i) • set\_timer "area\_emote", EMOTE\_TIMER\_RATE |
| event\_timer · 43>45 | e.timer == "area\_emote" → index \> 0 and #NPC:GetClientsInProximity(TRIGGER\_RADIUS) \>= TRIGGER\_MINIMUM | [L46 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/_ft.lua#L46) variable • depop |

## I03910

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>4>5 | e.item.ID == 69981 → qglobals\["paladin\_epic\_mmcc"\] == "1" → qglobals\["paladin\_epic\_mmcc\_chest"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "paladin\_epic\_mmcc\_chest", "1", 5, "F" |

## I03909

**rt** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/_rt.lua)

NPC candidates 243629

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/_rt.lua#L10) Dirt, Whatever, footsteps, caverns, ceiling, distant, sending |
| file · - | — | [L15 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/_rt.lua#L15) Dirt, Whatever, footsteps, caverns, ceiling, distant, sending |
| file · - | — | [L20 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/_rt.lua#L20) Dirt, Whatever, footsteps, caverns, ceiling, distant, sending |
| file · - | — | [L25 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/_rt.lua#L25) Dirt, Whatever, footsteps, caverns, ceiling, distant, sending |
| event\_spawn · 34 | dist \< 10 | SetEntityVariable "emote\_index", tostring(i) • set\_timer "area\_emote", EMOTE\_TIMER\_RATE |
| event\_timer · 43>45 | e.timer == "area\_emote" → index \> 0 and #NPC:GetClientsInProximity(TRIGGER\_RADIUS) \>= TRIGGER\_MINIMUM | [L46 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/_rt.lua#L46) variable • depop |

## I03911

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mmcc/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'mmcc' |

