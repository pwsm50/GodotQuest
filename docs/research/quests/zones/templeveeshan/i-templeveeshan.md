# Temple of Veeshan · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A deafening roar](#i07037) · [A feeling](#i07038) · [A raging wind](#i07039) · [Aaryonar](#i07028) · [Arreken Skyward](#i07040) · [As you pass](#i07041) · [Bryrym](#i07042) · [Carx-Vean](#i07043) · [Empty egg shells](#i07044) · [Gozzrem](#i07029) · [Gra-Vloren](#i07045) · [Hsrek](#i07046) · [Kedrak](#i07047) · [Lady Mirenilla](#i07030) · [Lendiniara the Keeper](#i07031) · [Lord Feshlak](#i07032) · [Lord Kreizenn](#i07033) · [Lord Vyemm](#i07034) · [Lurian](#i07048) · [player](#i07053) · [Something seems](#i07049) · [Telkorenar](#i07035) · [The sound of](#i07050) · [Vukuz](#i07051) · [Wel-Wnas](#i07052) · [Zemm](#i07036)

## I07037

**A deafening roar** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/A_deafening_roar.lua)

NPC candidates 124135

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/A_deafening_roar.lua#L10) fills, halls |
| event\_enter · - | — | depop\_with\_timer |

## I07038

**A feeling** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/A_feeling.lua)

NPC candidates 124140

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/A_feeling.lua#L10) danger, washes · warning |
| event\_enter · - | — | depop\_with\_timer |

## I07039

**A raging wind** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/A_raging_wind.lua)

NPC candidates 124153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/A_raging_wind.lua#L10) whistles, bowling, cavern, nearly |
| event\_enter · - | — | depop\_with\_timer |

## I07028

**Aaryonar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Aaryonar.lua)

NPC candidates 124010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>10 | e.joined → npc.valid | AddToHateList player, 1 |

## I07040

**Arreken Skyward** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Arreken_Skyward.lua)

NPC candidates 124063

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFaction(NPC) \<= 5 → e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Arreken_Skyward.lua#L4) Beyond, Veeshan, dedicated, business, mortals, behind, shrine |

## I07041

**As you pass** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/As_you_pass.lua)

NPC candidates 124148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/As_you_pass.lua#L10) surrounds, archway, faint, body, glow |
| event\_enter · - | — | depop\_with\_timer |

## I07042

**Bryrym** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Bryrym.lua)

NPC candidates 124005

Source text matches [T05136](../../zones/templeveeshan/t-templeveeshan.md#t05136). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I07043

**Carx-Vean** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Carx-Vean.lua)

NPC candidates 124094

Source text matches [T05137](../../zones/templeveeshan/t-templeveeshan.md#t05137). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I07044

**Empty egg shells** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Empty_egg_shells.lua)

NPC candidates 124117

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Empty_egg_shells.lua#L10) beneath, crack, feet |
| event\_enter · - | — | depop\_with\_timer |

## I07029

**Gozzrem** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Gozzrem.lua)

NPC candidates 124105

**Inputs** · hail / the arcane / the second quest / wisdom / long battle / short battle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Gozzrem.lua#L10) complete, testing, arcane, wisdom, halls · directions, greeting · variable |
| event\_say · 11 | e.message:findi("the arcane") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Gozzrem.lua#L12) Along, serrated, arcane, garner, poison, return · request, gratitude |
| event\_say · 13 | e.message:findi("the second quest") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Gozzrem.lua#L14) Tears, Upon, together, wondrous, objects, receive, require · request, directions, gratitude |
| event\_say · 15 | e.message:findi("wisdom") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Gozzrem.lua#L16) Wisdom, Battle, Which, different, gleaned, outlook, testing, halls · request, directions, question |
| event\_say · 17 | e.message:findi("long battle") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Gozzrem.lua#L18) Seek, midnight, ancient, glowing, testing, drakes · request, directions |
| event\_say · 19 | e.message:findi("short battle") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Gozzrem.lua#L20) Platinum, shortest, dragons, emerald, forests, cursed · request, directions, gratitude, trade |
| event\_trade · 25 | Poison Tear #31266 + Poison Symbol #31255 + Runed Symbol #31252 + Serrated Symbol #31254 | SummonItem White Dragon Statue #31466 • Faction Claws of Veeshan #430 75 • Faction Yelinak #436 18 • Faction Kromzek #448 -37 • AddEXP 200000 |
| event\_trade · 31 | Black Tear #31262 + Ruby Tear #31270 + Ruby Symbol #31259 + White Symbol #31250 | SummonItem Boots of Deep Thought #31468 • Faction Claws of Veeshan #430 75 • Faction Yelinak #436 18 • Faction Kromzek #448 -37 • AddEXP 200000 |
| event\_trade · 37 | Flame Kissed Tear #31267 + Runed Tear #31263 + Black Symbol #31251 + Glowing Drake Orb #31260 | SummonItem Boots of Silent Striding #31467 • Faction Claws of Veeshan #430 75 • Faction Yelinak #436 18 • Faction Kromzek #448 -37 • AddEXP 200000 |
| event\_trade · 43 | Silver Symbol #31253 + Platinum Symbol #31258 + Emerald Symbol #31257 + Platinum Tear #31269 | SummonItem White Dragon Idol #31465 • Faction Claws of Veeshan #430 75 • Faction Yelinak #436 18 • Faction Kromzek #448 -37 • AddEXP 200000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07045

**Gra-Vloren** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Gra-Vloren.lua)

NPC candidates 124091

Source text matches [T05139](../../zones/templeveeshan/t-templeveeshan.md#t05139). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I07046

**Hsrek** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Hsrek.lua)

NPC candidates 124014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>10 | e.joined → npc.valid | AddToHateList player, 1 |

## I07047

**Kedrak** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Kedrak.lua)

NPC candidates 124093

Source text matches [T05142](../../zones/templeveeshan/t-templeveeshan.md#t05142). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I07030

**Lady Mirenilla** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lady_Mirenilla.lua)

NPC candidates 124077

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "help", 5000 • HelpMe HelpMe e |
| event\_combat · 5 | otherwise | stop\_timer "help" |
| event\_timer · 11 | e.timer == "help" | HelpMe HelpMe e |
| HelpMe · 19 | aaryonar.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |

## I07031

**Lendiniara the Keeper** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lendiniara_the_Keeper.lua)

NPC candidates 124020

**Inputs** · hail / rewards / tasks / request of the arcane / request of the strong / request of the three / test of the ruby tear / test of the platinum tear / test of the emerald tear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lendiniara_the_Keeper.lua#L10) \[tasks / rewards\] · rewards, keeper, relics, brave, tasks · greeting · variable |
| event\_say · 11 | e.message:findi("rewards") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lendiniara_the_Keeper.lua#L12) worrying, rewards, tasks |
| event\_say · 13 | e.message:findi("tasks") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lendiniara_the_Keeper.lua#L14) \[request of the arcane / request of the strong / request of the three\] · Enter, Seek, Veeshan's, Ask, complete, returned, ancient, request, testing · hunt, directions |
| event\_say · 15 | e.message:findi("request of the arcane") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lendiniara_the_Keeper.lua#L16) Three, White, knowledge, ancient, balance, glowing, energy · request, directions, gratitude |
| event\_say · 17 | e.message:findi("request of the strong") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lendiniara_the_Keeper.lua#L18) Seek, End, suffering, surprised, continue, eternity, gathered · request, hunt, directions, trade |
| event\_say · 19 | e.message:findi("request of the three") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lendiniara_the_Keeper.lua#L20) \[test of the Ruby Tear / test of the Platinum Tear / test of the Emerald Tear\] · Tears, Ruby, Tear, Platinum, Emerald, partake, cursed, await, seek, task · directions, trade |
| event\_say · 21 | e.message:findi("test of the ruby tear") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lendiniara_the_Keeper.lua#L22) testing, mortal, secure, silver, simple · trade, standing |
| event\_say · 23 | e.message:findi("test of the platinum tear") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lendiniara_the_Keeper.lua#L24) Seek, bracelet, platinum, serrated, enchant, symbols · directions, trade |
| event\_say · 25 | e.message:findi("test of the emerald tear") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lendiniara_the_Keeper.lua#L26) Veeshan, Three, Emerald, entrusted, venomous, ancient, symbols, wyverns · request, directions |
| event\_trade · 32 | Black Tear #31262 + White Tear #31261 + Runed Tear #31263 + Glowing Drake Orb #31260 |  |
| event\_trade · 34 | Flame Kissed Tear #31267 + Poison Tear #31266 + Serrated Tear #31265 + Silver Tear #31264 |  |
| event\_trade · 36 | Ruby Symbol #31259 + Ruby Tear #31270 + Silver Symbol #31253 + White Symbol #31250 |  |
| event\_trade · 38 | Black Symbol #31251 + Platinum Tear #31269 + Runed Symbol #31252 + Serrated Symbol #31254 |  |
| event\_trade · 40 | Emerald Symbol #31257 + Emerald Tear #31268 + Flame Kissed Symbol #31256 + Poison Symbol #31255 |  |
| event\_trade · 43 | reward | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lendiniara_the_Keeper.lua#L45) proven, strong, enter, halls, dare · question • SummonItem Buckler of Insight #31462 • Faction Claws of Veeshan #430 75 • Faction Yelinak #436 18 • Faction Kromzek #448 -37 • AddEXP 200000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07032

**Lord Feshlak** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lord_Feshlak.lua)

NPC candidates 124008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "help", 5000 • HelpMe HelpMe e |
| event\_combat · 5 | otherwise | stop\_timer "help" |
| event\_timer · 11 | e.timer == "help" | HelpMe HelpMe e |
| HelpMe · 19 | aaryonar.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |

## I07033

**Lord Kreizenn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lord_Kreizenn.lua)

NPC candidates 124074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "help", 5000 • HelpMe HelpMe e |
| event\_combat · 5 | otherwise | stop\_timer "help" |
| event\_timer · 11 | e.timer == "help" | HelpMe HelpMe e |
| HelpMe · 19 | aaryonar.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |

## I07034

**Lord Vyemm** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Lord_Vyemm.lua)

NPC candidates 124017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "help", 5000 • HelpMe HelpMe e |
| event\_combat · 5 | otherwise | stop\_timer "help" |
| event\_timer · 11 | e.timer == "help" | HelpMe HelpMe e |
| HelpMe · 19 | aaryonar.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |

## I07048

**Lurian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Lurian.lua)

NPC candidates 124013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3>10 | e.joined → npc.valid | AddToHateList player, 1 |

## I07053

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 2 | NPC.BindZoneID == 124 | [L3 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/player.lua#L3) Illegal, Bind • MovePC 69, 840, 70, 0, 0 |

## I07049

**Something seems** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Something_seems.lua)

NPC candidates 124150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Something_seems.lua#L10) moving, water |
| event\_enter · - | — | depop\_with\_timer |

## I07035

**Telkorenar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Telkorenar.lua)

NPC candidates 124104

**Inputs** · hail / wish to prove \| prove my strength / test of the tooth / test of the flame / test of the fire storm / test of protection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Telkorenar.lua#L10) Strong, yourself, another, respect, mighty, reason · directions, question · variable |
| event\_say · 11 | e.message:findi("wish to prove") or e.message:findi("prove my strength") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Telkorenar.lua#L12) Which, protection, undertake, mighty, flame, storm · question |
| event\_say · 13 | e.message:findi("test of the tooth") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Telkorenar.lua#L14) Recover, fighter, glowing, testing, indeed, mighty · request, trade |
| event\_say · 15 | e.message:findi("test of the flame") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Telkorenar.lua#L16) completed, serrated, suitable, battle, enters · request, gratitude |
| event\_say · 17 | e.message:findi("test of the fire storm") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Telkorenar.lua#L18) Become, inhabitants, serrated, testing, flames, kissed · request |
| event\_say · 19 | e.message:findi("test of protection") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Telkorenar.lua#L20) pauldrons, platinum, emerald, protect, desire · directions, trade |
| event\_trade · 25 | Emerald Symbol #31257 + Emerald Tear #31268 + Ruby Tear #31270 + Platinum Symbol #31258 | SummonItem Pauldrons of the Deep Flame #31472 • Faction Claws of Veeshan #430 75 • Faction Yelinak #436 18 • Faction Kromzek #448 -37 • AddEXP 200000 |
| event\_trade · 31 | Glowing Drake Orb #31260 + Silver Symbol #31253 + White Tear #31261 + White Symbol #31250 | SummonItem Serrated Dragon Tooth #31469 • Faction Claws of Veeshan #430 75 • Faction Yelinak #436 18 • Faction Kromzek #448 -37 • AddEXP 200000 |
| event\_trade · 37 | Black Tear #31262 + Black Symbol #31251 + Poison Symbol #31255 + Serrated Symbol #31254 | SummonItem Earring of the Living Flame #31470 • Faction Claws of Veeshan #430 75 • Faction Yelinak #436 18 • Faction Kromzek #448 -37 • AddEXP 200000 |
| event\_trade · 43 | Flame Kissed Symbol #31256 + Poison Tear #31266 + Serrated Tear #31265 + Ruby Symbol #31259 | SummonItem Cloak of the Fire Storm #31471 • Faction Claws of Veeshan #430 75 • Faction Yelinak #436 18 • Faction Kromzek #448 -37 • AddEXP 200000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07050

**The sound of** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/The_sound_of.lua)

NPC candidates 124130

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/The_sound_of.lua#L10) thousand, fills, halls, wings |
| event\_enter · - | — | depop\_with\_timer |

## I07051

**Vukuz** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Vukuz.lua)

NPC candidates 124015

Source text matches [T05148](../../zones/templeveeshan/t-templeveeshan.md#t05148). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I07052

**Wel-Wnas** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/Wel-Wnas.lua)

NPC candidates 124092

Source text matches [T05149](../../zones/templeveeshan/t-templeveeshan.md#t05149). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I07036

**Zemm** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Zemm.lua)

NPC candidates 124078

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFaction(NPC) \<= 5 → e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/templeveeshan/%2523Zemm.lua#L4) contemplation, imagination, exceeding, testing, beyond · directions, greeting · variable |

