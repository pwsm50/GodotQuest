# Temple of Veeshan · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A deafening roar](#t05131) · [A feeling](#t05132) · [A raging wind](#t05133) · [A sense of awe](#t05134) · [As you pass](#t05135) · [Bryrym](#t05136) · [Carx-Vean](#t05137) · [Empty egg shells](#t05138) · [Gozzrem](#t05122) · [Gra-Vloren](#t05139) · [Hsrek](#t05140) · [Kal-Vunar](#t05141) · [Kedrak](#t05142) · [Lady Mirenilla](#t05123) · [Lady Nevederia](#t05124) · [Lendiniara the Keeper](#t05125) · [Lord Feshlak](#t05126) · [Lord Koi-Doken](#t05127) · [Lord Kreizenn](#t05128) · [Lord Vyemm](#t05129) · [Lurien](#t05143) · [Mazrien](#t05144) · [Nir-Tan](#t05145) · [script init](#t05151) · [Something seems](#t05146) · [Telkorenar](#t05130) · [The sound of](#t05147) · [Vukuz](#t05148) · [VulakRing](#t05150) · [Wel-Wnas](#t05149)

## T05131

**A deafening roar** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/A_deafening_roar.lua)

NPC candidates 124135

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/A_deafening_roar.lua#L10) deafening, fills, halls, roar |

## T05132

**A feeling** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/A_feeling.lua)

NPC candidates 124140

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/A_feeling.lua#L10) feeling, danger, washes · warning |

## T05133

**A raging wind** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/A_raging_wind.lua)

NPC candidates 124153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/A_raging_wind.lua#L10) whistles, bowling, cavern, nearly |
| event\_enter · - | — | depop\_with\_timer |

## T05134

**A sense of awe** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/A_sense_of_awe.lua)

NPC candidates 124151

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/A_sense_of_awe.lua#L10) overcomes |
| event\_enter · - | — | depop\_with\_timer |

## T05135

**As you pass** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/As_you_pass.lua)

NPC candidates 124148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/As_you_pass.lua#L10) surrounds, archway, faint, body, glow |

## T05136

**Bryrym** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Bryrym.lua)

NPC candidates 124005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>10 | e.joined → npc.valid | AddToHateList player, 1 |

## T05137

**Carx-Vean** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Carx-Vean.lua)

NPC candidates 124094

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>10 | e.joined → npc.valid | AddToHateList player, 1 |

## T05138

**Empty egg shells** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Empty_egg_shells.lua)

NPC candidates 124117

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Empty_egg_shells.lua#L10) Empty, beneath, shells, crack, feet |

## T05122

**Gozzrem** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Gozzrem.lua)

NPC candidates 124105

**Inputs** · hail / arcane / second / wisdom / long / short

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Gozzrem.lua#L6) complete, testing, arcane, wisdom, halls · directions, greeting · variable |
| event\_say · 4>7 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("arcane") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Gozzrem.lua#L8) Along, serrated, arcane, garner, poison, return · request, gratitude |
| event\_say · 4>9 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("second") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Gozzrem.lua#L10) Tears, Upon, together, wondrous, objects, receive, require · request, directions, gratitude |
| event\_say · 4>11 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("wisdom") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Gozzrem.lua#L12) Wisdom, Battle, Which, different, gleaned, outlook, testing, halls · request, directions, question |
| event\_say · 4>13 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("long") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Gozzrem.lua#L14) Seek, midnight, ancient, glowing, testing, drakes · request, directions |
| event\_say · 4>15 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("short") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Gozzrem.lua#L16) Platinum, shortest, dragons, emerald, forests, cursed · request, directions, gratitude, trade |
| event\_say · 18 | player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Gozzrem.lua#L19) dedication, discuss, matters, cause, prove |
| event\_say · 20 | otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Gozzrem.lua#L21) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= 500 and Poison Tear #31266 + Poison Symbol #31255 + Runed Symbol #31252 + Serrated Symbol #31254 | FactionHits FactionHits e • QuestReward White Dragon Statue #31466 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 500 and Black Tear #31262 + Ruby Tear #31270 + Ruby Symbol #31259 + White Symbol #31250 | FactionHits FactionHits e • QuestReward Boots of Deep Thought #31468 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | player:GetFactionValue(NPC) \>= 500 and Flame Kissed Tear #31267 + Runed Tear #31263 + Black Symbol #31251 + Glowing Drake Orb #31260 | FactionHits FactionHits e • QuestReward Boots of Silent Striding #31467 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 37 | player:GetFactionValue(NPC) \>= 500 and Silver Symbol #31253 + Platinum Symbol #31258 + Emerald Symbol #31257 + Platinum Tear #31269 | FactionHits FactionHits e • QuestReward White Dragon Idol #31465 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionHits · - | — | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Gozzrem.lua#L45) proven, strong, enter, halls, dare · question · variable |
| FactionHits · - | — | Faction Claws of Veeshan #430 75 |
| FactionHits · - | — | Faction Yelinak #436 18 |
| FactionHits · - | — | Faction Kromzek #448 -37 |

## T05139

**Gra-Vloren** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Gra-Vloren.lua)

NPC candidates 124091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>10 | e.joined → npc.valid | AddToHateList player, 1 |

## T05140

**Hsrek** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Hsrek.lua)

NPC candidates 124014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>10 | e.joined → npc.valid | AddToHateList player, 1 |

## T05141

**Kal-Vunar** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Kal-Vunar.lua)

NPC candidates 124016

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | set\_timer "help", 300000 • HelpMe HelpMe e |
| event\_combat · 8 | otherwise | stop\_timer "help" |
| event\_timer · 14 | e.timer == "help" | HelpMe HelpMe e |
| HelpMe · 22 | aaryonar.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |

## T05142

**Kedrak** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Kedrak.lua)

NPC candidates 124093

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>10 | e.joined → npc.valid | AddToHateList player, 1 |

## T05123

**Lady Mirenilla** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lady_Mirenilla.lua)

NPC candidates 124077

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 a\_guardian\_spirit · 124157, 0, 0, -686, 562, 129, 163 |
| event\_death · 11>13 | npc\_list → npc.NPCTypeID == 124157 and npc.X == -686 and npc.Y == 562 | Depop |
| event\_combat · 23 | e.joined | set\_timer "help", 300000 • HelpMe HelpMe e |
| event\_combat · 26 | otherwise | stop\_timer "help" |
| event\_timer · 32 | e.timer == "help" | HelpMe HelpMe e |
| HelpMe · 40 | aaryonar.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |

## T05124

**Lady Nevederia** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lady_Nevederia.lua)

NPC candidates 124076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 a\_guardian\_spirit · 124157, 0, 0, -795, 564, 129, 104 |
| event\_death · 11>13 | npc\_list → npc.NPCTypeID == 124157 and npc.X == -795 and npc.Y == 564 | Depop |

## T05125

**Lendiniara the Keeper** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua)

NPC candidates 124020

**Inputs** · hail / rewards / tasks / arcane / strong / three / ruby tear / platinum tear / emerald tear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua#L4) rewards, keeper, relics, brave, tasks · greeting · variable |
| event\_say · 2>5 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("rewards") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua#L6) worrying, rewards, tasks · variable |
| event\_say · 2>7 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("tasks") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua#L8) Enter, Seek, Veeshan's, complete, returned, ancient, request, testing · hunt, directions |
| event\_say · 2>9 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("arcane") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua#L10) Three, White, knowledge, ancient, balance, glowing, energy · request, directions, gratitude |
| event\_say · 2>11 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("strong") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua#L12) Seek, End, suffering, surprised, continue, eternity, gathered · request, hunt, directions, trade |
| event\_say · 2>13 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("three") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua#L14) Tears, Ruby, Tear, Platinum, Emerald, partake, cursed, await, seek, task · directions, trade |
| event\_say · 2>15 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("ruby tear") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua#L16) testing, mortal, secure, silver, simple · trade, standing |
| event\_say · 2>17 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("platinum tear") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua#L18) Seek, bracelet, platinum, serrated, enchant, symbols · directions, trade |
| event\_say · 2>19 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("emerald tear") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua#L20) Veeshan, Three, Emerald, entrusted, venomous, ancient, symbols, wyverns · request, directions |
| event\_say · 22 | player:GetFactionValue(NPC) \>= 0 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua#L23) dedication, discuss, matters, cause, prove |
| event\_say · 24 | otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua#L25) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 32 | player:GetFactionValue(NPC) \>= 500 and Black Tear #31262 + White Tear #31261 + Runed Tear #31263 + Glowing Drake Orb #31260 | FactionHits FactionHits e • QuestReward Mask of the Silver Eyes #31463 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 500 and Flame Kissed Tear #31267 + Poison Tear #31266 + Serrated Tear #31265 + Silver Tear #31264 | FactionHits FactionHits e • QuestReward Silver Mask of the Slayer #31464 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 38 | player:GetFactionValue(NPC) \>= 500 and Ruby Symbol #31259 + Ruby Tear #31270 + Silver Symbol #31253 + White Symbol #31250 | FactionHits FactionHits e • QuestReward Silver Charm of Tranquility #31460 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 41 | player:GetFactionValue(NPC) \>= 500 and Black Symbol #31251 + Platinum Tear #31269 + Runed Symbol #31252 + Serrated Symbol #31254 | FactionHits FactionHits e • QuestReward Silver Bracelet of Speed #31461 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | player:GetFactionValue(NPC) \>= 500 and Emerald Symbol #31257 + Emerald Tear #31268 + Flame Kissed Symbol #31256 + Poison Symbol #31255 | FactionHits FactionHits e • QuestReward Buckler of Insight #31462 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionHits · - | — | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lendiniara_the_Keeper.lua#L52) proven, strong, enter, halls, dare · question · variable |
| FactionHits · - | — | Faction Claws of Veeshan #430 75 |
| FactionHits · - | — | Faction Yelinak #436 18 |
| FactionHits · - | — | Faction Kromzek #448 -37 |

## T05126

**Lord Feshlak** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lord_Feshlak.lua)

NPC candidates 124008

**Inputs** · hail / pests / way of life

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 a\_guardian\_spirit · 124157, 0, 0, -810, 470, 129, 34 |
| event\_death · 11>13 | npc\_list → npc.NPCTypeID == 124157 and npc.X == -810 and npc.Y == 470 | Depop |
| event\_combat · 23 | e.joined | set\_timer "help", 300000 • HelpMe HelpMe e |
| event\_combat · 26 | otherwise | stop\_timer "help" |
| event\_timer · 32 | e.timer == "help" | HelpMe HelpMe e |
| HelpMe · 40 | aaryonar.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |
| event\_say · 46>47 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("hail") | [L48 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lord_Feshlak.lua#L48) Kromzek, Yelinak, tranquility, brings, mortal, rumble, threat · question |
| event\_say · 46>49 | player:GetFactionValue(NPC) \>= 0 → e.message:findi("pests") | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lord_Feshlak.lua#L50) Kromzek, Kromrif, lived, pests, short, kind |
| event\_say · 53 | otherwise | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lord_Feshlak.lua#L54) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T05127

**Lord Koi-Doken** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lord_Koi-Doken.lua)

NPC candidates 124103

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 a\_guardian\_spirit · 124157, 0, 0, -679, 509, 129, 194 |
| event\_death · 11>13 | npc\_list → npc.NPCTypeID == 124157 and npc.X == -679 and npc.Y == 509 | Depop |

## T05128

**Lord Kreizenn** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lord_Kreizenn.lua)

NPC candidates 124074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 a\_guardian\_spirit · 124157, 0, 0, -810, 509, 129, 64 |
| event\_death · 11>13 | npc\_list → npc.NPCTypeID == 124157 and npc.X == -810 and npc.Y == 509 | Depop |
| event\_combat · 23 | e.joined | set\_timer "help", 300000 • HelpMe HelpMe e |
| event\_combat · 26 | otherwise | stop\_timer "help" |
| event\_timer · 32 | e.timer == "help" | HelpMe HelpMe e |
| HelpMe · 40 | aaryonar.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |

## T05129

**Lord Vyemm** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Lord_Vyemm.lua)

NPC candidates 124003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 a\_guardian\_spirit · 124157, 0, 0, -679, 461, 129, 228 |
| event\_death · 11>13 | npc\_list → npc.NPCTypeID == 124157 and npc.X == -679 and npc.Y == 461 | Depop |
| event\_combat · 23 | e.joined | set\_timer "help", 300000 • HelpMe HelpMe e |
| event\_combat · 26 | otherwise | stop\_timer "help" |
| event\_timer · 32 | e.timer == "help" | HelpMe HelpMe e |
| HelpMe · 40 | aaryonar.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |

## T05143

**Lurien** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Lurien.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>10 | e.joined → npc.valid | AddToHateList player, 1 |

## T05144

**Mazrien** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Mazrien.lua)

NPC candidates 124090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | set\_timer "help", 300000 • HelpMe HelpMe e |
| event\_combat · 8 | otherwise | stop\_timer "help" |
| event\_timer · 14 | e.timer == "help" | HelpMe HelpMe e |
| HelpMe · 22 | koi.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |

## T05145

**Nir-Tan** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Nir-Tan.lua)

NPC candidates 124012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | set\_timer "help", 300000 • HelpMe HelpMe e |
| event\_combat · 8 | otherwise | stop\_timer "help" |
| event\_timer · 14 | e.timer == "help" | HelpMe HelpMe e |
| HelpMe · 22 | aaryonar.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |

## T05151

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "VulakRing" |

## T05146

**Something seems** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Something_seems.lua)

NPC candidates 124150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Something_seems.lua#L10) moving, water |
| event\_enter · - | — | depop\_with\_timer |

## T05130

**Telkorenar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Telkorenar.lua)

NPC candidates 124104

**Inputs** · hail / prove / tooth / flame / fire storm / protection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Telkorenar.lua#L6) Strong, yourself, another, fighter, respect, mighty · directions, question · variable |
| event\_say · 4>7 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("prove") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Telkorenar.lua#L8) Which, protection, undertake, mighty, flame, storm · question |
| event\_say · 4>9 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("tooth") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Telkorenar.lua#L10) Recover, fighter, glowing, testing, indeed, mighty · request, trade |
| event\_say · 4>11 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("flame") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Telkorenar.lua#L12) completed, serrated, suitable, battle, enters · request, gratitude |
| event\_say · 4>13 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("fire storm") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Telkorenar.lua#L14) Become, inhabitants, serrated, testing, flames, kissed · request |
| event\_say · 4>15 | player:GetFactionValue(NPC) \>= 500 → e.message:findi("protection") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Telkorenar.lua#L16) pauldrons, platinum, emerald, protect, desire · directions, trade |
| event\_say · 18 | player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Telkorenar.lua#L19) dedication, discuss, matters, cause, prove |
| event\_say · 20 | otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Telkorenar.lua#L21) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= 500 and Emerald Symbol #31257 + Emerald Tear #31268 + Ruby Tear #31270 + Platinum Symbol #31258 | FactionHits FactionHits e • QuestReward Pauldrons of the Deep Flame #31472 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 500 and Glowing Drake Orb #31260 + Silver Symbol #31253 + White Tear #31261 + White Symbol #31250 | FactionHits FactionHits e • QuestReward Serrated Dragon Tooth #31469 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | player:GetFactionValue(NPC) \>= 500 and Black Tear #31262 + Black Symbol #31251 + Poison Symbol #31255 + Serrated Symbol #31254 | FactionHits FactionHits e • QuestReward Earring of the Living Flame #31470 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · 37 | player:GetFactionValue(NPC) \>= 500 and Flame Kissed Symbol #31256 + Poison Tear #31266 + Serrated Tear #31265 + Ruby Symbol #31259 | FactionHits FactionHits e • QuestReward Cloak of the Fire Storm #31471 · XP 20000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| FactionHits · - | — | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/%23Telkorenar.lua#L45) proven, strong, enter, halls, dare · question · variable |
| FactionHits · - | — | Faction Claws of Veeshan #430 75 |
| FactionHits · - | — | Faction Yelinak #436 18 |
| FactionHits · - | — | Faction Kromzek #448 -37 |

## T05147

**The sound of** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/The_sound_of.lua)

NPC candidates 124130

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/The_sound_of.lua#L10) thousand, fills, halls, sound, wings |

## T05148

**Vukuz** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Vukuz.lua)

NPC candidates 124015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>10 | e.joined → npc.valid | AddToHateList player, 1 |

## T05150

**VulakRing** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/encounters/VulakRing.lua)

NPC candidates 124125, 124317, 124312, 124313, 124314, 124315, 124295, 124290, 124299, 124292, 124293, 124294, 124291, 124289, 124296, 124128

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 43 · - | — | spawn2 eq.ChooseRandom(124297, 124298), 0, 0, -740, 510, 140, 1 |
| callback 43 · - | — | spawn2 eq.ChooseRandom(124311, 124319), 0, 0, -698, 510, 123, 192 |
| callback 43 · - | — | spawn2 eq.ChooseRandom(124311, 124319), 40, 0, -756, 815, 125, 124 |
| callback 43 · - | — | spawn2 eq.ChooseRandom(124294, 124291, 124289, 124296), 0, 0, -779, 510, 123, 65 |
| callback 43 · - | — | spawn2 eq.ChooseRandom(124294, 124291, 124289, 124296), 41, 0, -725, 816, 125, 131 |
| callback 54 · - | — | spawn2 a\_vortex\_of\_mana · 124317, 0, 0, -740, 543, 130, 127 |
| callback 54 · - | — | spawn2 a\_templar\_of\_Veeshan · 124318, 0, 0, -740, 510, 130, 1 |
| callback 54 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 54 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 54 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 54 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 54 · 65 | math.random(100) \> 50 | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 54 · 68 | math.random(100) \> 50 | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 75 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 75 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 75 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 75 · 79 | math.random(100) \> 50 | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 86 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 86 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 86 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 86 · 90 | math.random(100) \> 50 | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, math.random(255) |
| callback 97 · - | — | spawn2 a\_vortex\_of\_mana · 124317, 0, 0, -740, 543, 130, 127 |
| callback 97 · - | — | spawn2 eq.ChooseRandom(124297, 124298), 40, 0, -756, 815, 125, 124 |
| callback 97 · - | — | spawn2 eq.ChooseRandom(124297, 124298), 41, 0, -725, 816, 125, 131 |
| callback 97 · - | — | spawn2 eq.ChooseRandom(124294, 124291, 124289, 124296), 0, 0, -679, 509, 125, 192 |
| callback 97 · - | — | spawn2 eq.ChooseRandom(124294, 124291, 124289, 124296), 0, 0, -802, 510, 125, 65 |
| callback 110 · 113 | math.random(100) \> 25 | spawn2 eq.ChooseRandom(124294, 124291, 124289, 124296), 40, 0, -756, 815, 125, 124 • spawn2 eq.ChooseRandom(124294, 124291, 124289, 124296), 41, 0, -725, 816, 125, 131 |
| callback 110 · - | — | spawn2 eq.ChooseRandom(124294, 124291, 124289, 124296), 0, 0, -698, 510, 123, 192 |
| callback 110 · - | — | spawn2 eq.ChooseRandom(124294, 124291, 124289, 124296), 0, 0, -779, 510, 123, 65 |
| callback 123 · - | — | spawn2 a\_vortex\_of\_mana · 124317, 0, 0, -740, 543, 130, 127 |
| callback 123 · - | — | spawn2 Zruk\_the\_Lifestealer · 124312, 0, 0, -740, 510, 130, 1 |
| callback 132 · - | — | spawn2 eq.ChooseRandom(124297, 124298), 40, 0, -756, 815, 125, 124 |
| callback 132 · - | — | spawn2 eq.ChooseRandom(124297, 124298), 41, 0, -725, 816, 125, 131 |
| callback 132 · - | — | spawn2 eq.ChooseRandom(124311, 124319), 0, 0, -698, 510, 123, 192 |
| callback 132 · - | — | spawn2 eq.ChooseRandom(124311, 124319), 0, 0, -779, 510, 123, 65 |
| callback 142 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, 65 |
| callback 142 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, 65 |
| callback 149 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, 65 |
| callback 149 · - | — | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, 65 |
| callback 156 · - | — | spawn2 eq.ChooseRandom(124295, 124290, 124299, 124292, 124293), 0, 0, -698, 510, 123, 192 |
| callback 156 · - | — | spawn2 eq.ChooseRandom(124295, 124290, 124299, 124292, 124293), 0, 0, -779, 510, 123, 65 |
| callback 186 · - | — | spawn2 eq.ChooseRandom(124311, 124319), 0, 0, -740, 510, 130, 1 |
| callback 186 · - | — | spawn2 eq.ChooseRandom(124307, 124305, 124304, 124306), 0, 0, -679, 509, 125, 192 |
| callback 186 · - | — | spawn2 eq.ChooseRandom(124307, 124305, 124304, 124306), 0, 0, -802, 510, 125, 65 |
| callback 197 · - | — | spawn2 Rarthek\_the\_Swiftclaw · 124313, 0, 0, -740, 510, 130, 1 |
| callback 197 · - | — | spawn2 a\_swiftclaw\_racnar · 124308, 0, 0, -740, 475, 125, 1 |
| callback 205 · - | — | spawn2 eq.ChooseRandom(124300, 124302, 124301, 124303), 0, 0, -768, 482, 125, 31 |
| callback 205 · - | — | spawn2 eq.ChooseRandom(124300, 124302, 124301, 124303), 0, 0, -715, 484, 125, 226 |
| callback 205 · - | — | spawn2 eq.ChooseRandom(124300, 124302, 124301, 124303), 0, 0, -716, 538, 125, 158 |
| callback 205 · - | — | spawn2 eq.ChooseRandom(124300, 124302, 124301, 124303), 0, 0, -770, 536, 125, 93 |
| callback 205 · - | — | spawn2 eq.ChooseRandom(124300, 124302, 124301, 124303), 42, 0, -740, 816, 125, 127 |
| callback 216 · - | — | spawn2 eq.ChooseRandom(124307, 124305, 124304, 124306), 0, 0, -802, 510, 125, 63 |
| callback 216 · - | — | spawn2 eq.ChooseRandom(124307, 124305, 124304, 124306), 0, 0, -679, 509, 125, 192 |
| callback 224 · - | — | spawn2 eq.ChooseRandom(124294, 124291, 124289, 124296), 0, 0, -740, 510, 125, 1 |
| callback 224 · 243 | roll \< 33 | spawn2 eq.ChooseRandom(124307, 124305, 124304, 124306), 0, 0, -740, 479, 125, 1 |
| callback 224 · 245 | roll \< 33 | spawn2 eq.ChooseRandom(124311, 124319), 0, 0, -749, 479, 125, 1 |
| callback 224 · 247 | otherwise | spawn2 a\_tiger\_stripe\_racnar · 124309, 0, 0, -740, 479, 125, 1 |
| callback 224 · 252 | roll \< 25 | spawn2 a\_tiger\_stripe\_racnar · 124309, 0, 0, -774, 510, 125, 64 |
| callback 224 · 254 | roll \< 50 | spawn2 eq.ChooseRandom(124297, 124298), 0, 0, -774, 510, 125, 64 |
| callback 224 · 256 | roll \< 75 | spawn2 eq.ChooseRandom(124311, 124319), 0, 0, -774, 510, 125, 64 |
| callback 224 · 258 | otherwise | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, 65 • spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, 127 |
| callback 224 · 264 | roll \< 25 | spawn2 a\_tiger\_stripe\_racnar · 124309, 0, 0, -705, 510, 125, 192 |
| callback 224 · 266 | roll \< 50 | spawn2 eq.ChooseRandom(124297, 124298), 0, 0, -705, 510, 125, 192 |
| callback 224 · 268 | roll \< 75 | spawn2 eq.ChooseRandom(124311, 124319), 0, 0, -705, 510, 125, 192 |
| callback 224 · 270 | otherwise | spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, 65 • spawn2 eq.ChooseRandom(124287, 124285, 124288, 124286), 0, 0, math.random(-782, -695), math.random(468, 555), 123, 127 |
| callback 278 · - | — | spawn2 Vethrol\_the\_Skycaller · 124314, 0, 0, -740, 510, 130, 1 |
| callback 284 · - | — | spawn2 eq.ChooseRandom(124307, 124305, 124304, 124306), 0, 0, -802, 510, 125, 65 |
| callback 284 · - | — | spawn2 eq.ChooseRandom(124307, 124305, 124304, 124306), 0, 0, -679, 509, 125, 192 |
| callback 284 · - | — | spawn2 eq.ChooseRandom(124307, 124305, 124304, 124306), 42, 0, -740, 816, 125, 127 |
| callback 293 · - | — | spawn2 eq.ChooseRandom(124294, 124291, 124289, 124296), 0, 0, -802, 510, 125, 63 |
| callback 293 · - | — | spawn2 eq.ChooseRandom(124294, 124291, 124289, 124296), 0, 0, -679, 509, 125, 192 |
| callback 293 · - | — | spawn2 eq.ChooseRandom(124294, 124291, 124289, 124296), 42, 0, -740, 816, 125, 127 |
| callback 333 · - | — | spawn2 eq.ChooseRandom(124295, 124290, 124299, 124292, 124293), 0, 0, -698, 510, 123, 192 |
| callback 333 · - | — | spawn2 eq.ChooseRandom(124295, 124290, 124299, 124292, 124293), 0, 0, -779, 510, 123, 65 |
| callback 362 · - | — | spawn2 The\_Herald\_of\_Vulak\`Aerr · 124315, 0, 0, -740, 510, 130, 1 |
| callback 368 · - | — | spawn2 #Vulak\`Aerr · 124128, 0, 0, -740, 510, 130, 1 |
| callback 374 · - | — | depop 124128 |
| callback 374 · - | — | EndRingEvent EndRingEvent |
| GlowingOrbEnterEvent · 390 | RING\_DEBUG\_MODE | [L390 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/encounters/VulakRing.lua#L390) Entered, Proximity, message, zone |
| GlowingOrbEnterEvent · 392>394 | not ringActive → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(124000) and not event.other.GM | depop\_with\_timer 124000 • spawn2 Essence\_of\_Veeshan · 124316, 0, 0, -760, 960, 128, 128 • spawn2 Essence\_of\_Veeshan · 124316, 0, 0, -740, 960, 128, 128 • spawn2 Essence\_of\_Veeshan · 124316, 0, 0, -720, 960, 128, 128 • set\_timer "wave", 10000 • set\_timer "proximity", RING\_CLIENT\_CHECK\_TIMER |
| GlowingOrbEnterEvent · 392>394>412 | not ringActive → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(124000) and not event.other.GM → RING\_DEBUG\_MODE | [L412 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/encounters/VulakRing.lua#L412) Ring, Event, Active, message, zone |
| EndRingEvent · - | — | depop\_all id |
| EndRingEvent · 423 | not victory | depop 124128 |
| EndRingEvent · 423>426 | not victory → RING\_DEBUG\_MODE | [L426 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/encounters/VulakRing.lua#L426) Respawning, Thylex, message, zone |
| EndRingEvent · 431 | RING\_DEBUG\_MODE | [L431 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/encounters/VulakRing.lua#L431) Ring, Event, Inactive, message, zone |
| GlowingOrbSpawnEvent · - | — | set\_proximity -820, -660, 435, 700, 110, 131 |
| GlowingOrbSpawnEvent · 469 | RING\_DEBUG\_MODE | [L469 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/encounters/VulakRing.lua#L469) Orb, Spawn, Event, message, zone |
| GlowingOrbTimerEvent · 474 | not ringActive | stop\_timer "wave" • stop\_timer "proximity" • stop\_timer "end" |
| GlowingOrbTimerEvent · 481>483 | event.timer == "wave" → RING\_DEBUG\_MODE | [L483 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/encounters/VulakRing.lua#L483) Beginning, Wave, message, zone · variable |
| GlowingOrbTimerEvent · 481>486 | event.timer == "wave" → RING\_DEBUG\_MODE | set\_timer "wave", RING\_WAVES\[wave\].waveTime / 10 |
| GlowingOrbTimerEvent · 481>488 | event.timer == "wave" → otherwise | set\_timer "wave", RING\_WAVES\[wave\].waveTime |
| GlowingOrbTimerEvent · 492 | event.timer == "proximity" | CountClientsInRing CountClientsInRing |
| GlowingOrbTimerEvent · 492>496>498>499 | event.timer == "proximity" → clients == 0 → clientsInRing \> 0 → RING\_DEBUG\_MODE | set\_timer "end", RING\_END\_TIMER / 5 |
| GlowingOrbTimerEvent · 492>496>498>501 | event.timer == "proximity" → clients == 0 → clientsInRing \> 0 → otherwise | set\_timer "end", RING\_END\_TIMER |
| GlowingOrbTimerEvent · 492>496>505 | event.timer == "proximity" → clients == 0 → RING\_DEBUG\_MODE | [L505 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/encounters/VulakRing.lua#L505) clients, message, ring, zone |
| GlowingOrbTimerEvent · 492>506 | event.timer == "proximity" → otherwise | stop\_timer "end" |
| GlowingOrbTimerEvent · 492>506>509 | event.timer == "proximity" → otherwise → clients == invisClients and wave \> 1 | CastSpell 1490, event.self.ID |
| GlowingOrbTimerEvent · 492>506>509>514 | event.timer == "proximity" → otherwise → clients == invisClients and wave \> 1 → RING\_DEBUG\_MODE | [L514 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/encounters/VulakRing.lua#L514) clients, message, visible, zone |
| GlowingOrbTimerEvent · 492>506>509>516 | event.timer == "proximity" → otherwise → clients == invisClients and wave \> 1 → invisClientTime \> RING\_END\_TIMER | EndRingEvent EndRingEvent |
| GlowingOrbTimerEvent · 526>528 | event.timer == "end" → CountClientsInRing() == 0 | EndRingEvent EndRingEvent |
| GlowingOrbTimerEvent · 526>530 | event.timer == "end" → otherwise | stop\_timer "end" • set\_timer "proximity", RING\_CLIENT\_CHECK\_TIMER |
| GlowingOrbTimerEvent · 526>530>533 | event.timer == "end" → otherwise → RING\_DEBUG\_MODE | [L533 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/encounters/VulakRing.lua#L533) Clients, 3, message, minute, ended, timer, ring |
| VortexOfManaSpawnEvent · 540 | wave == 2 | CastSpell 2090, event.self.ID |
| VortexOfManaSpawnEvent · 543 | wave == 5 | CastSpell 2087, event.self.ID |
| VortexOfManaSpawnEvent · 546 | otherwise | CastSpell 2093, event.self.ID |
| VortexOfManaSpawnEvent · - | — | depop event.self.NPCTypeID |
| BossDeathEvent · - | — | spawn2 a\_vortex\_of\_mana · 124317, 0, 0, -740, 543, 130, 127 |
| SlayEvent · 559 | wave == 7 or wave == 12 or wave == 15 or wave == 18 | spawn2 a\_carrion\_drake · 124310, 0, 0, event.other.X, event.other.Y, event.other.Z + 5, 1 |
| SplitDrakeDeathEvent · 604 | #t.children \< t.limit | spawn2 npcType, grid, 0, t.x or event.self.X, t.y or event.self.Y, t.z or event.self.Z + 1, math.random(255) |
| VulakDeathEvent · - | — | EndRingEvent EndRingEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.spawn 124125 GlowingOrbSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.enter 124125 GlowingOrbEnterEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.timer 124125 GlowingOrbTimerEvent |
| event\_encounter\_load · 641 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(124125) | depop\_with\_timer 124125 |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.spawn 124317 VortexOfManaSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124312 BossDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124313 BossDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124314 BossDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124315 BossDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124295 SplitDrakeDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124290 SplitDrakeDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124299 SplitDrakeDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124292 SplitDrakeDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124293 SplitDrakeDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124294 SplitDrakeDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124291 SplitDrakeDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124289 SplitDrakeDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124296 SplitDrakeDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.death 124128 VulakDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "VulakRing" Event.slay id SlayEvent |

## T05149

**Wel-Wnas** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/templeveeshan/Wel-Wnas.lua)

NPC candidates 124092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>10 | e.joined → npc.valid | AddToHateList player, 1 |

