# snlair · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i06619) · [Alej Leraji](#i06620) · [script init](#i06621)

## I06619

**** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/286004.lua)

NPC candidates 286004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/286004.lua#L10) overwhelmed, earthquake, continue, hallways, occurred |
| file · - | — | [L15 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/286004.lua#L15) crumbling, hazardous, corridor, looks, walls |
| file · - | — | [L20 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/286004.lua#L20) Cocoons, Tread, environment, inhabiting, perpetuate, creatures, caution |
| file · - | — | [L25 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/286004.lua#L25) Shall, maintenance, indicative, sensation, compared, further · question |
| file · - | — | [L30 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/286004.lua#L30) Apparently, Maybe, magnificent, surrounding, overflowed, previously, staircase |
| file · - | — | [L35 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/286004.lua#L35) collapsing, appears, ceiling, hallway, unsafe |
| file · - | — | [L40 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/286004.lua#L40) Curiosity, entranced, forgotten, important, function, ancient · question |
| file · - | — | [L45 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/286004.lua#L45) Abandoned, mysterious, forgotten, approach, forsaken, thoughts · question |
| event\_spawn · 54 | dist \< 10 | SetEntityVariable "emote\_index", tostring(i) • set\_timer "area\_emote", EMOTE\_TIMER\_RATE |
| event\_timer · 63>65 | e.timer == "area\_emote" → index \> 0 and eq.PlayerCheck(NPC.X, NPC.Y, NPC.Z, TRIGGER\_RADIUS) | [L67 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/286004.lua#L67) variable • Depop area\_emotes\[index\].repeatable |

## I06620

**Alej Leraji** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua)

NPC candidates 286098

**Inputs** · hail / found(.\*)stone shaping tool

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| update\_flag · 9 | sewers\_flag \< 3 | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L11) Seek, High, Priest's, Scribe, information, character, temporary, gained, flag · directions • set\_data snlair\_key, "T" |
| update\_flag · 12 | otherwise | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L14) High, Priest, Diru's, character, completed, mountains, passage, gained • set\_data snlair\_key, "1" |
| event\_spawn · - | — | set\_timer "appearance", 1000 |
| event\_spawn · - | — | spawn\_condition "snlair", eq.get\_zone\_instance\_id(), 1, 1 |
| event\_say · 30>31 | e.message:findi("hail") → not turned\_in\_seal | [L32 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L32) Alej, Leraji, raspy, tired, voice, says · question |
| event\_say · 30>33 | e.message:findi("hail") → otherwise | [L34 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L34) \[find my three stone shaping tools\] · Alej, Leraji, shaping, hurry, isn't, stone, three · directions · variable • [L34 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L34) shaping, stone, three, tools · directions |
| event\_say · 36>37 | e.message:findi("found(.\*)stone shaping tool") → tool\_count == 0 | [L38 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L38) Alej, Leraji, collapsed, acquire, escape, prison, three |
| event\_say · 36>39 | e.message:findi("found(.\*)stone shaping tool") → tool\_count == 1 | [L40 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L40) Alej, Leraji, bastille, acquire, missing, escape, stony |
| event\_say · 36>41 | e.message:findi("found(.\*)stone shaping tool") → tool\_count == 2 | [L42 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L42) Alej, Leraji, acquire, left, says, tool |
| event\_say · 36>43 | e.message:findi("found(.\*)stone shaping tool") → tool\_count == 3 | [L44 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L44) Alej, Leraji, disappears, extremely, situation, eternal, flashes · gratitude • depop |
| event\_say · 36>43>48 | e.message:findi("found(.\*)stone shaping tool") → tool\_count == 3 → client.valid | update\_flag update\_flag client |
| event\_timer · 59 | e.timer == "appearance" | stop\_timer "appearance" • SetAppearance 3 |
| event\_timer · 62 | e.timer == "fail\_warn" | [L63 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L63) Alej, Leraji, underneath, longer, shouts, hurry, rocks • stop\_timer "fail\_warn" • set\_timer "fail\_event", 10 \* 60 \* 1000 |
| event\_timer · 66 | e.timer == "fail\_event" | [L67 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L67) Alej, beginning, friends, breath, shouts, trying · gratitude • stop\_timer "fail\_event" • depop |
| event\_trade · 76 | ? #68298 | [L78 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L78) \[find my three stone shaping tools\] · Alej, Leraji, trustworthy, entrance, section, shaping, survive · directions · variable • [L78 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/Alej_Leraji.lua#L78) shaping, stone, three, tools · directions • spawn2 #lair\_trigger · 286104, 0, 0, 10, 10, 10, 0 • set\_timer "fail\_warn", 50 \* 60 \* 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06621

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snlair/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "tools" |

