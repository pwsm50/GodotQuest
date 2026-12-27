# The Warrens · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a captured erudite](#t05514) · [a captured kerran](#t05515) · [a rabid kobold](#t05516) · [Aderius Rhenar](#t05512) · [an erudite prisoner](#t05517) · [Koajin](#t05513) · [river source](#t05518)

## T05514

**a captured erudite** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/a_captured_erudite.lua)

NPC candidates 101064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/a_captured_erudite.lua#L3) seductively, immensely, shackles, pleased, someone |
| event\_trade · 10 | Bronze Shackle Key #6923 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/a_captured_erudite.lua#L11) Furballs, Dog, Faces, survivors, easily, finish, round, kill · hunt • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05515

**a captured kerran** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/a_captured_kerran.lua)

NPC candidates 101069

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/a_captured_kerran.lua#L3) witherrrrs, infested, shackles, spirrrit, stinking |
| event\_trade · 10 | Bronze Shackle Key #6923 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/a_captured_kerran.lua#L11) captors, freeing, faced · gratitude • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05516

**a rabid kobold** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/a_rabid_kobold.lua)

NPC candidates 101029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn a\_kobold\_master\_blacksmith · 101006, 0, 0, -866, 713, -33, 260 |
| event\_death\_complete · - | — | unique\_spawn a\_kobold\_master\_blacksmith · 101006, 0, 0, -473, 577, -74, 200 |
| event\_death\_complete · - | — | unique\_spawn a\_kobold\_master\_blacksmith · 101006, 0, 0, -1019, 506, -78, 60 |

## T05512

**Aderius Rhenar** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/Aderius_Rhenar.lua)

NPC candidates 101108

**Inputs** · hail / erudin \| yes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/Aderius_Rhenar.lua#L3) Aderius, Rhenar, Quellious, Lady, Laraena, Kejekan, Erudin, imprisoned, assistant, fortunate, returning, planning · greeting, question · variable |
| event\_say · 4 | e.message:findi("erudin") or e.message:findi("yes") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/Aderius_Rhenar.lua#L5) Laraena, High, Council, Erudin, Kejekan, importance, priestess, converse, promptly, deliver · request • SummonCursorItem rolled up strip of cloth #2049 |

## T05517

**an erudite prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/an_erudite_prisoner.lua)

NPC candidates 101068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/an_erudite_prisoner.lua#L3) Damned, Kobolds, littered, shackles, wouldn't, angrily, corpses · request, question |
| event\_trade · 10 | Bronze Shackle Key #6923 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/an_erudite_prisoner.lua#L11) captors, freeing, faced · gratitude • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05513

**Koajin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/Koajin.lua)

NPC candidates 101062

**Inputs** · hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/Koajin.lua#L3) Obviously, Hurry, exhaustion, craftsman, yourself', realizes, kobolds · standing, conflict · variable |
| event\_say · 4 | e.message:findi("help") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/Koajin.lua#L5) captured, suitable, fearing, haven't, tsuba's · request, directions, conflict, question |
| event\_trade · 12 | Kejekan Tool Kit #17062 + Mandala sketch #2057 + Chronium Plate #2059 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/Koajin.lua#L13) Koajin, beautifully, complicated, perfectly, wonderful, matching · variable • QuestReward Finished Tsuba #2055 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05518

**river source** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warrens/river_source.lua)

NPC candidates 101136

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Harbinger of Bertoxxulous #1799 | QuestReward Empty Jar #1892 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

