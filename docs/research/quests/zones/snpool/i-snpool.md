# snpool · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i06628) · [Cube Fragment](#i06624) · [sewer trigger](#i06627) · [Slime Cube](#i06625) · [Utandi](#i06626)

## I06628

**** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/285017.lua)

NPC candidates 285017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/285017.lua#L10) Muted, skittering, echoing, heard, stone, walls |
| file · - | — | [L15 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/285017.lua#L15) Slimy, causing, collect, rancid, drips, floor · request |
| file · - | — | [L20 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/285017.lua#L20) disgusting, encrusted, causing, green, slime |
| file · - | — | [L25 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/285017.lua#L25) Stone, foundation, underneath, pieces, shaken, creak |
| file · - | — | [L30 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/285017.lua#L30) Curdled, decomposition, bubbles, stomach, always, stench |
| file · - | — | [L35 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/285017.lua#L35) remnants, rotting, almost, washed, above |
| file · - | — | [L40 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/285017.lua#L40) Fetid, splashes, causing, ripples, appear, slimy |
| file · - | — | [L45 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/285017.lua#L45) unbearable, thickness, hampered, almost, vision |
| file · - | — | [L50 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/285017.lua#L50) gelatinous, unpleasant, looking, slither, rather |
| event\_spawn · 59 | dist \< 10 | SetEntityVariable "emote\_index", tostring(i) • set\_timer "area\_emote", EMOTE\_TIMER\_RATE |
| event\_timer · 68>70 | e.timer == "area\_emote" → index \> 0 and eq.PlayerCheck(NPC.X, NPC.Y, NPC.Z, TRIGGER\_RADIUS) | [L72 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/285017.lua#L72) variable • Depop area\_emotes\[index\].repeatable |

## I06624

**Cube Fragment** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523Cube_Fragment.lua)

NPC candidates 285090, 285089, 285086, 285088, 285087, 285091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | make\_attackable make\_attackable NPC, false |
| event\_spawn · 26 | cube ~= nil | MoveTo cube.dest\[1\], cube.dest\[2\], cube.dest\[3\], cube.dest\[4\], true |
| event\_waypoint\_arrive · 39 | cube ~= nil | make\_attackable make\_attackable NPC, true |

## I06627

**sewer trigger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523sewer_trigger.lua)

Empty file. No dialogue inferred.

## I06625

**Slime Cube** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523Slime_Cube.lua)

Empty file. No dialogue inferred.

## I06626

**Utandi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523Utandi.lua)

NPC candidates 285057

**Inputs** · hail \| hello / problem / find it / hail \| hello \| problem \| find it

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| update\_flag · 8 | sewers\_flag \< 4 | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523Utandi.lua#L10) Seek, High, Priest's, Scribe, information, character, temporary, gained, flag · directions • set\_data snpool\_key, "T" |
| update\_flag · 11 | otherwise | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523Utandi.lua#L13) character, mountains, passage, gained, clear • set\_data snpool\_key, "1" |
| event\_say · 30 | on\_progression and (e.message:findi("hail") or e.message:find("hello")) | [L31 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523Utandi.lua#L31) \[problem\] · Utandi, Utandi's, What's, elsewhere, treasures, planning, nothing, problem · directions, question · variable • [L31 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523Utandi.lua#L31) problem |
| event\_say · 32 | on\_progression and e.message:findi("problem") | [L33 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523Utandi.lua#L33) \[find it\] · Utandi, creatures, knowledge, attacked, valuable, along · directions · variable • [L33 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523Utandi.lua#L33) directions |
| event\_say · 34 | on\_progression and e.message:findi("find it") | [L35 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523Utandi.lua#L35) Utandi, Search, unfortunately, shattered, attacked, indeed, pieces · directions, question |
| event\_say · 34>36 | on\_progression and e.message:findi("find it") → not event\_started | spawn2 #Slime\_Cube · 285085, 0, 0, 1354, 475, -135.90, 169 |
| event\_say · 40 | e.message:findi("hail") or e.message:findi("hello") or e.message:findi("problem") or e.message:findi("find it") | [L41 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523Utandi.lua#L41) Utandi, punishment, anymore, endure, leave, tells · standing, question |
| event\_trade · 49>52 | ? #55617 + ? #55618 + ? #55619 + ? #55620 → client.valid | update\_flag update\_flag client |
| event\_trade · 49 | ? #55617 + ? #55618 + ? #55619 + ? #55620 | [L57 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/snpool/%2523Utandi.lua#L57) Utandi, First, High, Priest, recommend, assemble, mountain, proceeds, explain · directions, gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade |

