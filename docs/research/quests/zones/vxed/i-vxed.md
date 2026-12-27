# vxed · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a kyv eyecollector](#i07873) · [a kyv heartstriker](#i07874) · [Blackfall Borerling](#i07872) · [Clockwork Scout Model XIII](#i07868) · [Kyv Hunter](#i07869) · [player](#i07875) · [script init](#i07876) · [Stonespiritist Ekikoa](#i07870) · [Zoner1](#i07871)

## I07873

**a kyv eyecollector** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/a_kyv_eyecollector.lua)

NPC candidates 290025, 290035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 6 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 9 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 16>18 | e.timer == "casting" → roll \>= 50 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/a_kyv_eyecollector.lua#L19) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 16>18>21 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>23 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>26 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>30 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>35 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>41 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I07874

**a kyv heartstriker** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/a_kyv_heartstriker.lua)

NPC candidates 290055, 290003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 6 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 9 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 16>18 | e.timer == "casting" → roll \>= 50 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/a_kyv_heartstriker.lua#L19) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 16>18>21 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>23 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>26 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>30 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>35 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>41 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I07872

**Blackfall Borerling** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/Blackfall_Borerling.lua)

NPC candidates 290070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 5 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(290070) | [L7 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/Blackfall_Borerling.lua#L7) awaiting, beast, hill • spawn2 Blackfall\_Borer · 290069, 0, 0, -1129, -499, 470, 397.2 |

## I07868

**Clockwork Scout Model XIII** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Clockwork_Scout_Model_XIII.lua)

Empty file. No dialogue inferred.

## I07869

**Kyv Hunter** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Kyv_Hunter.lua)

NPC candidates 290060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 6 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 9 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 16>18 | e.timer == "casting" → roll \>= 50 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Kyv_Hunter.lua#L19) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 16>18>21 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>23 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>26 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>30 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>35 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>41 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I07875

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combine\_success · 4 | e.recipe\_id == 10344 | [L5 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/player.lua#L5) clockwork, scout's, comes, final, light • spawn2 #Clockwork\_Scout\_Model\_XIII · 290059, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter\_zone · 12 | qglobals\["warrior\_epic\_vxed"\] == "1" and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(290070) | spawn2 Blackfall\_Borerling · 290070, 0, 0, -720, -3200, 15.1, 256 • spawn2 Blackfall\_Borerling · 290070, 0, 0, 272.5, -2099, 237, 114 • spawn2 Blackfall\_Borerling · 290070, 0, 0, -1600, -1700, 326.1, 304 |
| event\_loot · 20>22 | NPC:Class() == "Paladin" and e.item.ID == 69944 and NPC:HasItem(69924) → qglobals\["paladin\_epic"\] \>= "5" and qglobals\["paladin\_epic\_vxed"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "paladin\_epic\_vxed", "1", 5, "F" |
| event\_click\_door · 30>38 | e.door.DoorID == 7 → not has\_temp\_flag and not has\_perm\_flag | [L39 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/player.lua#L39) inspect, become, dizzy, stone, slab |

## I07876

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "vxed" |

## I07870

**Stonespiritist Ekikoa** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Stonespiritist_Ekikoa.lua)

NPC candidates 290062

**Inputs** · hail / tend

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| update\_flags · 13 | flagged\_count \>= 7 or has\_temp\_vxed | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Stonespiritist_Ekikoa.lua#L14) Ekikoa, strength, already, further, afraid, assist |
| update\_flags · 15 | make\_permanent | [L16 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Stonespiritist_Ekikoa.lua#L16) Ekikoa, Attunement, Obelisk, Udranda, imprinted, farstone, obelisks, ancient, essence · directions • [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Stonespiritist_Ekikoa.lua#L17) Attunement, Obelisk, moving, earth, power, feel • set\_data vxed\_flag\_key, "1" • set\_global "god\_tipt\_access", "1", 5, "F" |
| update\_flags · 21 | otherwise | [L22 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Stonespiritist_Ekikoa.lua#L22) Ekikoa, High, Priest, Diru's, permitted, complete, faithful, yourself, nothing • [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Stonespiritist_Ekikoa.lua#L23) Seek, High, Priest's, Scribe, information, character, temporary, gained, flag · directions • set\_data vxed\_flag\_key, "T" |
| event\_spawn · - | — | [L30 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Stonespiritist_Ekikoa.lua#L30) Northeast, Stonespiritist, Ekikoa, emerges, shadows, chants, series, comes |
| event\_say · 38>39 | e.message:findi("hail") and not has\_tipt\_access → has\_vxed\_access | [L40 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Stonespiritist_Ekikoa.lua#L40) \[tend\] · Ekikoa, Udranda, Obviously, However, creatures, friendly, overcome, blocked, distant · variable • [L40 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Stonespiritist_Ekikoa.lua#L40) tend |
| event\_say · 38>41 | e.message:findi("hail") and not has\_tipt\_access → otherwise | update\_flags update\_flags player, has\_vxed\_access |
| event\_say · 44 | e.message:findi("tend") and not has\_tipt\_access | update\_flags update\_flags player, has\_vxed\_access |

## I07871

**Zoner1** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/vxed/%2523Zoner1.lua)

NPC candidates 290071

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 40, x + 40, y - 40, y + 40 |
| event\_enter · - | — | MovePC 283, -1258.00, 456.00, -119.54, 240.0 |

