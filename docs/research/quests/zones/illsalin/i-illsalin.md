# illsalin · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a spider egg](#i03167) · [Ritesmaster Verok](#i03166)

## I03167

**a spider egg** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/illsalin/a_spider_egg.lua)

NPC candidates 347088

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 2 | spawn2 a\_drachnid\_spawn · 347009, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03166

**Ritesmaster Verok** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/illsalin/%2523Ritesmaster_Verok.lua)

NPC candidates 347044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 95 |
| event\_hp · 6 | e.hp\_event == 95 | [L9 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/illsalin/%2523Ritesmaster_Verok.lua#L9) closing, tremble, begins, behind, doors • set\_next\_hp\_event 90 |
| event\_hp · 11 | e.hp\_event == 90 | [L12 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/illsalin/%2523Ritesmaster_Verok.lua#L12) unfamiliar, sealed, upward, fills, smell • spawn2 a\_spider\_egg · 347088, 0, 0, 929, -826, 163, 193 • spawn2 a\_spider\_egg · 347088, 0, 0, 826, -691, 163, 193 • spawn2 a\_spider\_egg · 347088, 0, 0, 645, -744, 163, 193 • spawn2 a\_spider\_egg · 347088, 0, 0, 656, -952, 163, 193 • spawn2 a\_spider\_egg · 347088, 0, 0, 770, -1045, 163, 193 • spawn2 a\_spider\_egg · 347088, 0, 0, 848, -977, 163, 193 • spawn2 a\_spider\_egg · 347088, 0, 0, 567, -880, 163, 193 • set\_next\_hp\_event 85 |
| event\_hp · 21 | e.hp\_event == 85 | spawn\_condition "illsalin", 0, 1, 1 • set\_next\_hp\_event 55 |
| event\_hp · 24 | e.hp\_event == 55 | [L25 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/illsalin/%2523Ritesmaster_Verok.lua#L25) Fools, challenge, drachnid, erupting, notice, ledge · question • set\_next\_hp\_event 20 |
| event\_hp · 27 | e.hp\_event == 20 | [L28 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/illsalin/%2523Ritesmaster_Verok.lua#L28) Ritesmaster, Verok, anticipated, beginning, creatures, realizes, stronger · hunt • signal a\_spider\_egg · 347088, 2 |
| event\_combat · 34 | e.joined | set\_timer "OOBcheck", 6 \* 1000 • set\_timer "aggro", 5 \* 1000 |
| event\_combat · 37 | otherwise | stop\_timer "OOBcheck" • stop\_timer "aggro" • set\_timer "eventreset", 18 \* 1000 |
| event\_death\_complete · - | — | depop\_all 347088 |
| event\_death\_complete · - | — | depop\_all 347033 |
| event\_death\_complete · - | — | depop\_all 347009 |
| event\_death\_complete · - | — | spawn\_condition "illsalin", 0, 1, 0 |
| event\_timer · 54 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 54>56 | e.timer=="OOBcheck" → NPC.X \< 573 or NPC.Y \< -1029 | [L66 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/illsalin/%2523Ritesmaster_Verok.lua#L66) Verok, confines, quarters, retreats, fleeing, battle • depop\_all 347088 • depop\_all 347033 • depop\_all 347009 • SetHP NPC.MaxHP • set\_next\_hp\_event 95 • spawn\_condition "illsalin", 0, 1, 0 |
| event\_timer · 54>68 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| event\_timer · 71 | e.timer=="eventreset" | stop\_timer "eventreset" • depop\_all 347088 • depop\_all 347033 • depop\_all 347009 • SetHP NPC.MaxHP • set\_next\_hp\_event 95 • spawn\_condition "illsalin", 0, 1, 0 |
| event\_timer · 82>85 | e.timer == "aggro" → npc.valid and (npc.NPCTypeID == 347033 or npc.NPCTypeID == 347009) | AddToHateList NPC.HateRandom, 1 |

