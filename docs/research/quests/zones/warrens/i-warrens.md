# The Warrens · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a captured erudite](#i07952) · [a captured kerran](#i07953) · [Aderius Rhenar](#i07950) · [an erudite prisoner](#i07954) · [Koajin](#i07951) · [river source](#i07955)

## I07952

**a captured erudite** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/a_captured_erudite.lua)

NPC candidates 101064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/a_captured_erudite.lua#L10) seductively, lashes, bats • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/a_captured_erudite.lua#L11) immensely, shackles, pleased, someone, free |
| event\_trade · 16 | Bronze Shackle Key #6923 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/a_captured_erudite.lua#L17) captors, freeing · gratitude • AddEXP 300 • Faction Heretics #265 1 • Faction Clan Kolbok #471 -1 • Faction High Guard of Erudin #267 1 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07953

**a captured kerran** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/a_captured_kerran.lua)

NPC candidates 101069

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/a_captured_kerran.lua#L10) witherrrrs, infested, shackles, spirrrit, stinking |
| event\_trade · 15 | Bronze Shackle Key #6923 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/a_captured_kerran.lua#L16) captors, freeing · gratitude • AddEXP 300 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07950

**Aderius Rhenar** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/Aderius_Rhenar.lua)

NPC candidates 101108

**Inputs** · hail / erudin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/Aderius_Rhenar.lua#L10) Aderius, Rhenar, Quellious, Lady, Laraena, Kejekan, Erudin, imprisoned, assistant, fortunate, returning, planning · greeting, question · variable |
| event\_say · 11 | e.message:findi("erudin") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/Aderius_Rhenar.lua#L12) Laraena, High, Council, Erudin, Kejekan, importance, priestess, converse, promptly, deliver · request • SummonItem Rolled Up Strip of Cloth #2049 |

## I07954

**an erudite prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/an_erudite_prisoner.lua)

NPC candidates 101068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/an_erudite_prisoner.lua#L10) shackles, angrily, rattles • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/an_erudite_prisoner.lua#L11) Damned, Kobolds, littered, shackles, wouldn't, corpses, warrens · request, question |
| event\_trade · 16 | Bronze Shackle Key #6923 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/an_erudite_prisoner.lua#L17) captors, freeing · gratitude • AddEXP 300 • Faction Heretics #265 1 • Faction Clan Kolbok #471 -1 • Faction High Guard of Erudin #267 1 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07951

**Koajin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/Koajin.lua)

NPC candidates 101062

**Inputs** · hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/Koajin.lua#L4) Obviously, Hurry, exhaustion, craftsman, yourself', realizes, kobolds · standing, conflict · variable |
| event\_say · 5 | e.message:findi("help") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/Koajin.lua#L6) captured, suitable, fearing, haven't, tsuba's · request, directions, conflict, question |
| event\_trade · 13 | Kejekan Tool Kit #17062 + Mandala sketch #2057 + Chronium Plate #2059 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/Koajin.lua#L14) Koajin, beautifully, complicated, perfectly, wonderful, matching · variable • QuestReward Finished Tsuba #2055 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07955

**river source** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/river_source.lua)

NPC candidates 101136

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Harbinger of Bertoxxulous #1799 | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warrens/river_source.lua#L7) downstream, contents, carries • SummonItem Empty Jar #1892 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

