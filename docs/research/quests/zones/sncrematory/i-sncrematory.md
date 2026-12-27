# sncrematory · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i06617) · [](#i06618) · [A Ghostly Essence](#i06609) · [Gzifa the Pure One](#i06610) · [gzifa trigger](#i06615) · [Mabiki](#i06611) · [Ngozi](#i06612) · [sewer trigger](#i06616) · [Talakoi](#i06613) · [Yogundi](#i06614)

## I06617

**** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/288018.lua)

NPC candidates 288018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/288018.lua#L10) Years, malodorous, overcomes, causing, filthy, soured |
| file · - | — | [L15 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/288018.lua#L15) struggle, farther, intense, venture, become |
| file · - | — | [L20 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/288018.lua#L20) Large, cautiously, collapsed, disrepair, revealing, crashing |
| file · - | — | [L25 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/288018.lua#L25) Small, creatures, scramble, morsels, pouring, swallow |
| file · - | — | [L30 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/288018.lua#L30) Ceremony, disturbingly, incinerator, hauntingly, creatures, whisper |
| file · - | — | [L35 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/288018.lua#L35) filtered, hesitate, realize, sludge, enter |
| file · - | — | [L40 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/288018.lua#L40) thousands, alluring, crystal, glowing, spirits |
| event\_spawn · 49 | dist \< 10 | SetEntityVariable "emote\_index", tostring(i) • set\_timer "area\_emote", EMOTE\_TIMER\_RATE |
| event\_timer · 58>60 | e.timer == "area\_emote" → index \> 0 and eq.PlayerCheck(NPC.X, NPC.Y, NPC.Z, TRIGGER\_RADIUS) | [L62 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/288018.lua#L62) variable • Depop area\_emotes\[index\].repeatable |

## I06618

**** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/288064.lua)

NPC candidates 288064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3 | e.signal == 1 | CastSpell 4583, NPC.ID |

## I06609

**A Ghostly Essence** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523A_Ghostly_Essence.lua)

NPC candidates 288086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | start 537524 |
| event\_spawn · - | — | make\_attackable make\_attackable NPC, false |
| event\_waypoint\_arrive · 27>31 | e.wp == 26 → position == "1" | MoveTo 603.00, -2349.00, -42.90, 0.0, true |
| event\_waypoint\_arrive · 27>33 | e.wp == 26 → position == "2" | MoveTo 603.00, -2357.88, -42.90, 0.0, true |
| event\_waypoint\_arrive · 27>35 | e.wp == 26 → position == "3" | MoveTo 618.88, -2348.88, -42.90, 0.0, true |
| event\_waypoint\_arrive · 27>37 | e.wp == 26 → position == "4" | MoveTo 618.88, -2357.88, -42.90, 0.0, true |
| event\_waypoint\_arrive · 27 | e.wp == 26 | signal #gzifa\_trigger · 288088, 1 |
| event\_signal · 45 | e.signal == 1 | make\_attackable make\_attackable NPC, true |

## I06610

**Gzifa the Pure One** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Gzifa_the_Pure_One.lua)

NPC candidates 288087

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| update\_flag · 6 | sewers\_flag \< 2 | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Gzifa_the_Pure_One.lua#L8) Seek, High, Priest's, Scribe, information, character, temporary, gained, flag · directions • set\_data sncrematory\_key, "T" |
| update\_flag · 9 | otherwise | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Gzifa_the_Pure_One.lua#L11) Freedom, High, Priest, Diru, character, respect, trapped, gained, souls • set\_data sncrematory\_key, "1" |
| event\_spawn · - | — | [L22 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Gzifa_the_Pure_One.lua#L22) Hurry, Ceremony, suffering, complete, crystal, ghostly, spirits · directions |
| event\_spawn · - | — | set\_timer "depop", eq.seconds("12m25s") \* 1000 |
| event\_say · 27 | e.message:findi("hail") | [L28 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Gzifa_the_Pure_One.lua#L28) Gzifa, Pure, Ceremony, Kiruatuk, Because, Faced, Hand, Ngozi, Mabiki, Yogundi, Talakoi, abominations, abomination, completed · request |
| event\_timer · 33 | e.timer == "depop" | [L37 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Gzifa_the_Pure_One.lua#L37) Gzifa, Pure, brethren, ceremony, failed, shouts, start • signal #A\_Ghostly\_Essence · 288086, 1 • depop |
| event\_trade · 46 | ? #55608 + ? #55609 + ? #55610 + ? #55611 | [L48 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Gzifa_the_Pure_One.lua#L48) Gzifa, Pure, illuminating, destroyed, complete, essences, farewell · gratitude • stop\_timer "depop" • signal \_ · 288064, 1 • depop\_all 288086 • depop |
| event\_trade · 46>52 | ? #55608 + ? #55609 + ? #55610 + ? #55611 → client.valid | update\_flag update\_flag client |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06615

**gzifa trigger** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523gzifa_trigger.lua)

NPC candidates 288088

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 70, x + 120, y - 130, y + 30 |
| event\_enter · 24>40 | not event\_started → has\_flag\_inside and has\_items\_inside | [L41 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523gzifa_trigger.lua#L41) Ceremony, Kiruatuk, destroying, complete, furnace, ghostly, remains • spawn2 #Talakoi · 288084, 0, 0, 1318, -2553, 15, 178 • spawn2 #Ngozi · 288083, 0, 0, 1317, -2644, 15, 49 • spawn2 #Mabiki · 288082, 0, 0, 1430, -2644, 15, 419 • spawn2 #Yogundi · 288085, 0, 0, 1432, -2554, 15, 292 |
| event\_signal · 52>54 | e.signal == 1 → essence\_counter == 4 | set\_timer "spawn\_gzifa", 10000 |
| event\_timer · 61 | e.timer == "spawn\_gzifa" | stop\_timer "spawn\_gzifa" • spawn2 #Gzifa\_the\_Pure\_One · 288087, 0, 0, 570, -2354, -59.87, 122 |

## I06611

**Mabiki** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Mabiki.lua)

NPC candidates 288082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #A\_Ghostly\_Essence · 288086, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | SetEntityVariable "pylon\_position", "3" |
| event\_death\_complete · - | — | [L5 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Mabiki.lua#L5) Dark, momentarily, dissipates, smothering, engulfing, corpse's · directions · variable |

## I06612

**Ngozi** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Ngozi.lua)

NPC candidates 288083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #A\_Ghostly\_Essence · 288086, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | SetEntityVariable "pylon\_position", "2" |
| event\_death\_complete · - | — | [L5 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Ngozi.lua#L5) Dark, momentarily, dissipates, smothering, engulfing, corpse's · directions · variable |

## I06616

**sewer trigger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523sewer_trigger.lua)

Empty file. No dialogue inferred.

## I06613

**Talakoi** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Talakoi.lua)

NPC candidates 288084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #A\_Ghostly\_Essence · 288086, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | SetEntityVariable "pylon\_position", "1" |
| event\_death\_complete · - | — | [L5 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Talakoi.lua#L5) Dark, momentarily, dissipates, smothering, engulfing, corpse's · directions · variable |

## I06614

**Yogundi** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Yogundi.lua)

NPC candidates 288085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #A\_Ghostly\_Essence · 288086, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | SetEntityVariable "pylon\_position", "4" |
| event\_death\_complete · - | — | [L5 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sncrematory/%2523Yogundi.lua#L5) Dark, momentarily, dissipates, smothering, engulfing, corpse's · directions · variable |

