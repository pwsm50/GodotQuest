# Rivervale · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Ace Slighthand](#q04082) · [Bartle Barnick](#q04083) · [Beek Guinders](#q04084) · [Bipdo Hargin](#q04085) · [Blinza Toepopal](#q04086) · [Bodbin Gimple](#q04087) · [Charlotte Diggs](#q04088) · [Daleen Leafsway](#q04089) · [Dalorio Blistbobble](#q04090) · [Deputy Alltin](#q04091) · [Deputy Antana](#q04092) · [Deputy Banto](#q04093) · [Deputy Beedo](#q04094) · [Deputy Cheel](#q04095) · [Deputy Chopo](#q04096) · [Deputy Deego](#q04097) · [Deputy Dopkin](#q04098) · [Deputy Finlip](#q04099) · [Deputy Fozon](#q04100) · [Deputy Goltin](#q04101) · [Deputy Gozan](#q04102) · [Deputy Heepo](#q04103) · [Deputy Higley](#q04104) · [Deputy Higrin](#q04105) · [Deputy Hiltop](#q04106) · [Deputy Jeggin](#q04107) · [Deputy Kapop](#q04108) · [Deputy Leeot](#q04109) · [Deputy Lowmot](#q04110) · [Deputy Millin](#q04111) · [Deputy Niepo](#q04112) · [Deputy Olo](#q04113) · [Deputy Percin](#q04114) · [Deputy Pigon](#q04115) · [Deputy Pittin](#q04116) · [Deputy Quillto](#q04117) · [Deputy Raynin](#q04118) · [Deputy Regno](#q04119) · [Deputy Rollin](#q04120) · [Deputy Sertlin](#q04121) · [Deputy Shelmy](#q04122) · [Deputy Tilo](#q04123) · [Deputy Tizzin](#q04124) · [Deputy Tocat](#q04125) · [Deputy Tonlo](#q04126) · [Deputy Zopo](#q04127) · [Fiddy Bobick](#q04128) · [Flyndia Deeppockets](#q04129) · [Gaffin Deeppockets](#q04130) · [Gapeers Johhanis](#q04131) · [Hendi Mrubble](#q04132) · [Hibbs Rootenpaw](#q04133) · [Ilscent Tagglefoot](#q04134) · [Jimji Bottletoe](#q04135) · [Kaya Cloudfoot](#q04136) · [Kevlin Diggs](#q04137) · [Kizzie Mintopp](#q04138) · [Lendel Deeppockets](#q04139) · [Mac Deeppockets](#q04140) · [Mangler](#q04141) · [Marshal Anrey](#q04142) · [Marshal Ghobber](#q04143) · [Marshal Lanena](#q04144) · [Mayor Gubbin](#q04145) · [Meeka Diggs](#q04146) · [Megosh Thistlethorn](#q04147) · [Nillipuss](#q04148) · [Reebo Leafsway](#q04149) · [Rellix](#q04150) · [Rueppy Kutpurse](#q04151) · [Shakey Scarecrow](#q04152) · [Sheriff Roglio](#q04153) · [Silna Songsmith](#q04154) · [Soulbinder Hoggle Grubbytoe](#q04155) · [Teelie Meegles](#q04156) · [Thekela Meepup](#q04157) · [Toelia Snuckery](#q04158) · [Twippie Diggs](#q04159) · [Uner Gnarltrunk](#q04160)

## Q04082

**Ace Slighthand** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Ace_Slighthand.lua)

NPC candidates 19090

**Inputs** · Hail / kevlin / gold

Source text matches [T03834](../../zones/rivervale/t-rivervale.md#t03834). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04083

**Bartle Barnick** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua)

NPC candidates 19043

**Inputs** · hail / moss toe cap / moss toe bracer / moss toe gloves / moss toe boots / moss toe sleeves / moss toe leggings / moss toe tunic / silk thread / sewing kit / loom

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua#L4) Druid, Storm, Reapers, Hibbs, Rivervale, Reebo, necessities, outfitted, traveling, clothing, promised · request |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("moss toe cap") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua#L6) \[silk thread\] · Moss, Toe, Cap, Mail, Assembly, Kit, Tattered, Pattern, components, necessary, assemble, combine, require • SummonCursorItem Tattered Cap Pattern #19555 |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("moss toe bracer") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua#L10) \[silk thread\] · Moss, Toe, Bracer, Mail, Assembly, Kit, Tattered, Wristband, Pattern, components, necessary, assemble, combine, require • SummonCursorItem Tattered Wristband Pattern #19558 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("moss toe gloves") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua#L14) \[silk thread\] · Moss, Toe, Gloves, Mail, Assembly, Kit, Tattered, Glove, Pattern, components, necessary, assemble, combine, require • SummonCursorItem Tattered Glove Pattern #19559 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("moss toe boots") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua#L18) \[silk thread\] · Moss, Toe, Boots, Mail, Assembly, Kit, Tattered, Boot, Pattern, components, necessary, assemble, combine, require • SummonCursorItem Tattered Boot Pattern #19561 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("moss toe sleeves") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua#L22) \[silk thread\] · Moss, Toe, Sleeves, Mail, Assembly, Kit, Tattered, Pattern, components, necessary, assemble, combine, patella • SummonCursorItem Tattered Sleeve Pattern #19557 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("moss toe leggings") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua#L26) \[silk thread\] · Moss, Toe, Leggings, Mail, Assembly, Kit, Tattered, Pants, Pattern, components, necessary, assemble, combine, require • SummonCursorItem Tattered Pant Pattern #19560 |
| event\_say · 2>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("moss toe tunic") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua#L30) \[silk thread\] · Moss, Toe, Tunic, Mail, Assembly, Kit, Tattered, Pattern, components, necessary, undamaged, assemble, combine • SummonCursorItem Tattered Tunic Pattern #19556 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("silk thread") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua#L34) \[sewing kit / loom\] · Silk, Thread, Two, spiderling, community, combined, create, sewing |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sewing kit") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua#L36) Meeka, Diggs, Rivervale, Fools, Gold, Tavern, peddles, provide, behind, center, sewing · trade |
| event\_say · 2>37 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("loom") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua#L38) Meeka, Diggs, Rivervale, Fools, Gold, Tavern, peddles, provide, behind, center, sewing · trade |
| event\_trade · 49 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Letter to Bartle Barnick #19629 | [L50 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bartle_Barnick.lua#L50) \[moss toe cap / moss toe bracer / moss toe gloves / moss toe boots / moss toe sleeves / moss toe leggings / moss toe tunic\] · Karana, Storm, Reapers, Moss, Toe, Leather, comfortable, components, protective, according, assembled · question • QuestReward Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04084

**Beek Guinders** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Beek_Guinders.lua)

NPC candidates 19112

**Inputs** · hail / help / heal / gather some thing

Source text matches [T03836](../../zones/rivervale/t-rivervale.md#t03836). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04085

**Bipdo Hargin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bipdo_Hargin.lua)

NPC candidates 19041

**Inputs** · hail / thorn mail coif / thorn mail bracer / thorn mail gloves / thorn mail boots / thorn mail sleeves / thorn mail leggings / thorn mail tunic / silk thread

Source text matches [T03837](../../zones/rivervale/t-rivervale.md#t03837). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04086

**Blinza Toepopal** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Blinza_Toepopal.lua)

NPC candidates 19088

**Inputs** · hail / jillin / stew

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "jillin", 550000 |
| event\_timer · 6 | timer == "jillin" | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Blinza_Toepopal.lua#L7) \[Jillin\] · Jillin, Hrumph · question |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Blinza_Toepopal.lua#L13) Fool's, Gold, Cards, upstairs, welcome, drinks, down · greeting, trade, conflict · variable |
| event\_say · 14 | e.message:findi("jillin") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Blinza_Toepopal.lua#L15) \[stew\] · Jillin, Deputy, Lowmot, Guardian, Stronghold, Mayor, Gubbin, supposed, courier, hates, ready, cold · request |
| event\_say · 16 | e.message:findi("stew") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Blinza_Toepopal.lua#L17) Lowmot, Deputy, Jillin, Hurry, already, getting, usually, quite, cold • SummonCursorItem Carrot Stew #13959 |
| event\_trade · 25 | Crate of Carrots #13958 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Blinza_Toepopal.lua#L26) \[Jillin\] · Jillin, freshest, carrots, mayor, money, upset · question • Faction Deeppockets #241 1 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • QuestReward none · XP 10 · coin math.random(1,6)c 0s 0g 0p |
| event\_trade · 33 | Crate of Fine Carrots #13957 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Blinza_Toepopal.lua#L34) \[Jillin\] · Reebo, Excuse, Hmm, Jillin, excellent, preparing, carrots, payment, perfect · question • Faction Deeppockets #241 5 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • QuestReward none · XP 20 · coin math.random(1,6)c 0s 0g 0p |
| event\_trade · 41 | Crate of Rotten Carrots #13971 | [L42 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Blinza_Toepopal.lua#L42) Reebo, carrots, rotten, trying, mayor, sense · request, question • Faction Deeppockets #241 -5 • Faction Circle of Unseen Hands #223 -1 • Faction Merchants of Rivervale #292 1 • Faction Coalition of Tradefolk Underground #336 -1 • Faction Carson McCabe #329 -1 • QuestReward Crate of Rotten Carrots #13972 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04087

**Bodbin Gimple** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Bodbin_Gimple.lua)

NPC candidates 19074

Source text matches [T03839](../../zones/rivervale/t-rivervale.md#t03839). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04088

**Charlotte Diggs** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Charlotte_Diggs.lua)

NPC candidates 19106

Source text matches [T03840](../../zones/rivervale/t-rivervale.md#t03840). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04089

**Daleen Leafsway** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Daleen_Leafsway.lua)

NPC candidates 19079

**Inputs** · hail / starving / turnips

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "blurt", 600000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Daleen_Leafsway.lua#L8) Tagglefoot's, Farm, Karana, vegetables, mystical, blessed, harvest, nothing · greeting · variable |
| event\_say · 9>10 | e.message:findi("starving") → player:GetFactionValue(NPC) \>= 100 | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Daleen_Leafsway.lua#L11) \[turnips\] · Deputy, Eigon, supposed, someone, turnips, forgot, nicely · request |
| event\_say · 9>12 | e.message:findi("starving") → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Daleen_Leafsway.lua#L13) dedication, discuss, matters, cause, prove |
| event\_say · 9>14 | e.message:findi("starving") → otherwise | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Daleen_Leafsway.lua#L15) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 17>18 | e.message:findi("turnips") → player:GetFactionValue(NPC) \>= 100 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Daleen_Leafsway.lua#L19) payment, gives, sorry, keep · gratitude • SummonCursorItem Sack of Turnips #16165 |
| event\_say · 17>21 | e.message:findi("turnips") → player:GetFactionValue(NPC) \>= 0 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Daleen_Leafsway.lua#L22) dedication, discuss, matters, cause, prove |
| event\_say · 17>23 | e.message:findi("turnips") → otherwise | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Daleen_Leafsway.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_timer · 30 | timer == "blurt" | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Daleen_Leafsway.lua#L31) \[starving\] · Dear, starving, believe, forgot, can't |

## Q04090

**Dalorio Blistbobble** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua)

NPC candidates 19018

**Inputs** · hail / trade / special recipes / collect the necessary item / ready to get started / helm / bracer / armguard / boot / greave / gauntlet / breastplate / small assignments / seek retribution

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L4) \[trade\] · Zonkers, Guardians, Vale, Dalorio, nonetheless, meanwhile, guidance, training, working · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("trade") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L6) \[special recipes\] · Blacksmithing, blacksmith, collecting, everything, interested, different · variable |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("special recipes") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L8) \[collect the necessary items\] · Proudfoot, Platemail, apprentice, necessary, perfected, recently, smithing · request · variable |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("collect the necessary item") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L10) \[ready to get started\] · Warrior, Vale, Proudfoot, Platemail, dangerous, fashioned, necessary, assembly, business · request, question · variable |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready to get started") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L12) \[want / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Platemail, Inside, Rivervale, Vale, Proudfoot, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, Breastplate, surroundings · variable • SummonCursorItem Dalorio\`s Assembly Kit #17248 |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L15) 2, Bricks, Crude, Iron, Ore, 1, Large, Yellowjacket, Tarsus, Ruined, Wolf, Pelt, Jumjum, Juice · request · variable • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L18) Alrighty, 2, Bricks, Crude, Iron, Ore, 1, Thorn, Drakeling, Scale, Fire, Beetle, Eyes, Lettuce · request · variable • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguard") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L21) Been, Halflings, Round, 3, Bricks, Crude, Iron, Ore, 2, Rat, Whiskers, Mossy, Pelts, 1 · question · variable • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L24) Fantastic, Proudfoot, Boot, Material, Platemail, Boots, 2, Bricks, Crude, Iron, Ore, Bat, Wings, Water · request • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 2>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L27) Greaves, Halfling, Warriors, 4, Bricks, Crude, Iron, Ore, 2, Ruined, Mossy, Rat, Pelts, Thick · request • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 2>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L30) 3, Bricks, Crude, Iron, Ore, 1, Thorn, Drakeling, Scale, Large, Fruit, Bat, Fur, Rat · request • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 2>32 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L33) \[small assignments\] · Proudfoot, Breastplate, Material, 5, Bricks, Crude, Iron, Ore, 1, Giant, Fruit, Bat, Wing, Rib · request, question • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("small assignments") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L36) \[seek retribution\] · Runnyeye, However, retribution, halfling, homeland, attacks, goblins · directions, conflict · variable |
| event\_say · 2>37 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("seek retribution") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L38) Runnyeye, Lord, Pickclaw, Rivervale, 4, bloodthirsty, documents, alliance, monsters, obtained · request, directions, gratitude, conflict · variable |
| event\_trade · 46 | eq.is\_the\_shadows\_of\_luclin\_enabled() and War Documents pg1 #22940 + War Documents pg2 #22941 + War Documents pg3 #22942 + War Documents pg4 #22943 | [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Dalorio_Blistbobble.lua#L47) Rivervale, Hall, Heroes, Warhumago, Vale, documents, prepared, whatever, loyalty, decide · request, gratitude • Faction Guardians of the Vale #263 10 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 1 • QuestReward Edge of the Proudfoot #22945 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04091

**Deputy Alltin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Alltin.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03843](../../zones/rivervale/t-rivervale.md#t03843). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04092

**Deputy Antana** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Antana.lua)

NPC candidates 19010

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03844](../../zones/rivervale/t-rivervale.md#t03844). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04093

**Deputy Banto** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Banto.lua)

NPC candidates 19008

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03845](../../zones/rivervale/t-rivervale.md#t03845). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04094

**Deputy Beedo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Beedo.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03846](../../zones/rivervale/t-rivervale.md#t03846). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04095

**Deputy Cheel** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Cheel.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03847](../../zones/rivervale/t-rivervale.md#t03847). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04096

**Deputy Chopo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Chopo.lua)

NPC candidates 19004

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03848](../../zones/rivervale/t-rivervale.md#t03848). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04097

**Deputy Deego** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Deego.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03849](../../zones/rivervale/t-rivervale.md#t03849). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04098

**Deputy Dopkin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Dopkin.lua)

NPC candidates 19073

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03850](../../zones/rivervale/t-rivervale.md#t03850). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04099

**Deputy Finlip** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Finlip.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03851](../../zones/rivervale/t-rivervale.md#t03851). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04100

**Deputy Fozon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Fozon.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03852](../../zones/rivervale/t-rivervale.md#t03852). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04101

**Deputy Goltin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Goltin.lua)

NPC candidates 19014

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03853](../../zones/rivervale/t-rivervale.md#t03853). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04102

**Deputy Gozan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Gozan.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03854](../../zones/rivervale/t-rivervale.md#t03854). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04103

**Deputy Heepo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Heepo.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03855](../../zones/rivervale/t-rivervale.md#t03855). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04104

**Deputy Higley** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Higley.lua)

NPC candidates 19108

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03856](../../zones/rivervale/t-rivervale.md#t03856). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04105

**Deputy Higrin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Higrin.lua)

NPC candidates 19013

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03857](../../zones/rivervale/t-rivervale.md#t03857). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04106

**Deputy Hiltop** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Hiltop.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03858](../../zones/rivervale/t-rivervale.md#t03858). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04107

**Deputy Jeggin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Jeggin.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03859](../../zones/rivervale/t-rivervale.md#t03859). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04108

**Deputy Kapop** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Kapop.lua)

NPC candidates 19003

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03860](../../zones/rivervale/t-rivervale.md#t03860). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04109

**Deputy Leeot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Leeot.lua)

NPC candidates 19006

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03861](../../zones/rivervale/t-rivervale.md#t03861). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04110

**Deputy Lowmot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua)

NPC candidates 19111

**Inputs** · hail / nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L3) Deputy, Lowmot, Guardian, Stronghold, organizing, addition, charge, duties, meals · greeting · variable |
| event\_say · 4 | e.message:findi("nice hat") or e.message:findi("nice mask") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L5) Guardians, Vale, trademark, deputies, pride, worn · gratitude |
| event\_say · 6 | e.message:findi("farm") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L7) Tagglefoot's, Farm, Rivervale, Kithicor, Forest, Tagglefoot, Storm, Reapers, entrance, druids, fellow, plenty, supply · directions |
| event\_say · 8 | e.message:findi("kithicor") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L9) Kithicor, Forest, Chapel, Mischief, entrance, found, south, near, past · directions |
| event\_say · 10 | e.message:findi("bank") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L11) Rivervale, Guardian, Stronghold, Donlo, Goobler, entrance, believe, inside, teller, vault · directions |
| event\_say · 12 | e.message:findi("mischief") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L13) Chapel, Mischief, Rivervale, Clerics, entrance, services, toward, found, south · directions |
| event\_say · 14 | e.message:findi("ranger guild") or e.message:findi("druid guild") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L15) Rivervale, Tagglefoot's, Farm, congregate, farmers |
| event\_say · 16 | e.message:findi("cleric guild") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L17) Priests, Mischief, Chapel, services, hold |
| event\_say · 18 | e.message:findi("gubbin") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L19) Mayor, Gubbin, Guardian, Stronghold, dispenses, halfling, leader, wisdom, found |
| event\_say · 20 | e.message:findi("king") or e.message:findi("leader") or e.message:findi("mayor") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L21) Rivervale, Mayor, Gubbin, governed |
| event\_say · 22 | e.message:findi("misty") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L23) Misty, Thicket, Guardian, Stronghold, entrance, west · directions |
| event\_say · 24 | e.message:findi("weapon") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L25) Rantho's, Weaponry, Guardian, Stronghold, craftsmanship, purchase, superior, looking, weapon |
| event\_say · 26 | e.message:findi("kevlin") or e.message:findi("armor") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L27) Kevlin's, Gear, Kithicor, Forest, Misty, Thicket, Fool's, Gold, venturing, located, armor, place, next · directions, trade, conflict |
| event\_say · 28 | e.message:findi("loom") or e.message:findi("sewing") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L29) Meeka, Diggs, Rivervale, Fool's, Gold, Tavern, peddles, provide, behind, center, sewing · trade, conflict |
| event\_say · 30 | e.message:findi("forge") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L31) Tagglefoot's, Farm, vegetable, forge, house, stand, main |
| event\_trade · 38 | Carrot Stew #13959 | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Lowmot.lua#L39) Jillin, Helping, Blinza, Quite, Mayor, Gubbin, pleased, indeed, thanks, sorry, woman · gratitude, question • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 -1 • QuestReward none · XP 10 · coin math.random(1,6)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04111

**Deputy Millin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Millin.lua)

NPC candidates 19107

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03863](../../zones/rivervale/t-rivervale.md#t03863). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04112

**Deputy Niepo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Niepo.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03864](../../zones/rivervale/t-rivervale.md#t03864). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04113

**Deputy Olo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Olo.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03865](../../zones/rivervale/t-rivervale.md#t03865). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04114

**Deputy Percin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Percin.lua)

NPC candidates 19012

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03866](../../zones/rivervale/t-rivervale.md#t03866). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04115

**Deputy Pigon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Pigon.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03867](../../zones/rivervale/t-rivervale.md#t03867). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04116

**Deputy Pittin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Pittin.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03868](../../zones/rivervale/t-rivervale.md#t03868). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04117

**Deputy Quillto** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Quillto.lua)

NPC candidates 19005

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03869](../../zones/rivervale/t-rivervale.md#t03869). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04118

**Deputy Raynin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Raynin.lua)

NPC candidates 19002

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03870](../../zones/rivervale/t-rivervale.md#t03870). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04119

**Deputy Regno** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Regno.lua)

NPC candidates 19009

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03871](../../zones/rivervale/t-rivervale.md#t03871). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04120

**Deputy Rollin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Rollin.lua)

NPC candidates 19007

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03872](../../zones/rivervale/t-rivervale.md#t03872). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04121

**Deputy Sertlin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Sertlin.lua)

NPC candidates 19011

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03873](../../zones/rivervale/t-rivervale.md#t03873). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04122

**Deputy Shelmy** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Shelmy.lua)

NPC candidates 19109

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03874](../../zones/rivervale/t-rivervale.md#t03874). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04123

**Deputy Tilo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Tilo.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03875](../../zones/rivervale/t-rivervale.md#t03875). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04124

**Deputy Tizzin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Tizzin.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03876](../../zones/rivervale/t-rivervale.md#t03876). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04125

**Deputy Tocat** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Tocat.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03877](../../zones/rivervale/t-rivervale.md#t03877). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04126

**Deputy Tonlo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Tonlo.lua)

NPC candidates 19110

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03878](../../zones/rivervale/t-rivervale.md#t03878). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04127

**Deputy Zopo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Deputy_Zopo.lua)

**Inputs** · nice hat \| nice mask / farm / kithicor / bank / mischief / ranger guild \| druid guild / cleric guild / gubbin / king \| leader \| mayor / misty / weapon / kevlin \| armor / loom \| sewing / forge

Source text matches [T03879](../../zones/rivervale/t-rivervale.md#t03879). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04128

**Fiddy Bobick** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Fiddy_Bobick.lua)

NPC candidates 19083

**Inputs** · Hail / sent me

Source text matches [T03880](../../zones/rivervale/t-rivervale.md#t03880). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04129

**Flyndia Deeppockets** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Flyndia_Deeppockets.lua)

NPC candidates 19089

Source text matches [T03881](../../zones/rivervale/t-rivervale.md#t03881). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04130

**Gaffin Deeppockets** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gaffin_Deeppockets.lua)

NPC candidates 19070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "lenny", 950000 |
| event\_timer · 6 | timer == "lenny" | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gaffin_Deeppockets.lua#L7) Lenny, Stanos, Circle, Whatcha, business, calling, markers, problem, reckon · question • signal Lendel\_Deeppockets · 19062, 1 |

## Q04131

**Gapeers Johhanis** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua)

NPC candidates 19065

**Inputs** · Hail / what specimens / owe / special sample / do.\* for you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9>10 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("Hail") | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L11) \[specimens\] · Gapeers, unfortunate, obviously, specimens, chambers, entering · warning |
| event\_say · 9>12>13 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("what specimens") → player:GetFactionValue(NPC) \>= 50 | [L14 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L14) \[owe\] · Gapeers's, accidentally, specimens, beakers, explain, ruining · question |
| event\_say · 9>12>15 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("what specimens") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L16) dedication, discuss, matters, cause, prove |
| event\_say · 9>12>17 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("what specimens") → otherwise | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 9>20>21 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("owe") → player:GetFactionValue(NPC) \>= 50 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L22) \[special samples\] · Products, unfortunates, horrendous, drowned, refused, remains · directions · variable |
| event\_say · 9>20>23 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("owe") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L24) dedication, discuss, matters, cause, prove |
| event\_say · 9>20>25 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("owe") → otherwise | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L26) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 9>28>29 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("special sample") → player:GetFactionValue(NPC) \>= 50 | [L30 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L30) \[do this for me\] · Wonderful, You'll, Freeport, desperation, creatures, different, actually, climates · directions, question |
| event\_say · 9>28>31 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("special sample") → player:GetFactionValue(NPC) \>= 0 | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L32) dedication, discuss, matters, cause, prove |
| event\_say · 9>28>33 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("special sample") → otherwise | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L34) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 9>36>37 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("do.\* for you") → player:GetFactionValue(NPC) \>= 50 | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L39) Although, unfortunate, profession, specimens, goodness, ancient · request, gratitude · variable • DoAnim 50 |
| event\_say · 9>36>40 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("do.\* for you") → player:GetFactionValue(NPC) \>= 0 | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L41) dedication, discuss, matters, cause, prove |
| event\_say · 9>36>42 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("do.\* for you") → otherwise | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L43) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · - | — | [L51 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L51) waterlogged, covered, swollen, reward, algae · gratitude |
| event\_trade · 53 | player:GetFactionValue(NPC) \>= 0 and Algae Covered Flesh #1736 + Swollen Flesh #1737 + Waterlogged Flesh #1735 | [L54 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Gapeers_Johhanis.lua#L54) Excellent, functional, beautiful, halflings, acolytes, samples · gratitude · variable • Faction Priests of Mischief #300 5 • Faction Mayor Gubbin #286 1 • Faction Guardians of the Vale #263 1 • QuestReward Acolyte's Anklet #1731 · XP 100 · coin math.random(0,15)c math.random(0,15)s math.random(0,7)g 0p |
| event\_trade · 59 | otherwise | return\_items NPC, player, e.trade |

## Q04132

**Hendi Mrubble** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Hendi_Mrubble.lua)

NPC candidates 19063

**Inputs** · Hail / healing / cure disease / cure poison

Source text matches [T03884](../../zones/rivervale/t-rivervale.md#t03884). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04133

**Hibbs Rootenpaw** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Hibbs_Rootenpaw.lua)

NPC candidates 19054

**Inputs** · hail / dangers / further instruction / investigation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Hibbs_Rootenpaw.lua#L4) \[dangers\] · Hibbs, Rootenpaw, Master, Druid, Storm, Reapers, Rivervale, hesitate, ventured, dangers, beings, beware · warning, greeting |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("dangers") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Hibbs_Rootenpaw.lua#L6) \[further instruction\] · Teir, Dal, Dark, Elves, Storm, Reapers, Nektulos, Forest, Dals, Plains, Karana, Gnolls, Closer, Death · request, directions, conflict • SummonCursorItem Letter to Bartle Barnick #19629 |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("further instruction") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Hibbs_Rootenpaw.lua#L9) \[investigation\] · Misty, Thicket, Cetelt, Storm, Reapers, Gods, Scarecrow, Old, Gourdhead, Recently, responsibility, investigation, constructed, surrounded |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("investigation") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Hibbs_Rootenpaw.lua#L11) Storm, Reapers, Karana, Rivervale, occasionally, interrupted, responsible, individual, bloodshed · request, hunt |
| event\_say · 13>14 | otherwise → e.message:findi("hail") | [L15 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Hibbs_Rootenpaw.lua#L15) Hibbs, Rootenpaw, Master, Druid, Storm, Reapers · greeting |
| event\_trade · 23 | A tattered note #18734 | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Hibbs_Rootenpaw.lua#L24) Hibbs, Rootenpaw, Storm, Reapers, Tagglefoot, Rivervale, Karana's, Here's, Reebo, Karana, bountiful, together, harvest, produce · directions, greeting • Faction Storm Reapers #355 100 • Faction Mayor Gubbin #286 10 • Faction Merchants of Rivervale #292 15 • Faction Unkempt Druids #324 -15 • QuestReward Jumjum Sack Tunic\* #13541 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 30 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Rusbek's Head #19689 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Hibbs_Rootenpaw.lua#L31) Excellent, Storm, Reaper, Rivervale, Tagglefoots, Farm, Bodbin, Gimple, Druid, Reapers, practically, sharpening, unfamiliar, finishing · request • Faction Storm Reapers #355 10 • Faction Mayor Gubbin #286 1 • Faction Merchants of Rivervale #292 1 • Faction Unkempt Druids #324 -1 • QuestReward Dull Storm Reaper Scimitar #19626 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04134

**Ilscent Tagglefoot** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Ilscent_Tagglefoot.lua)

NPC candidates 19102

**Inputs** · hail / bind / jumjum juice

Source text matches [T03886](../../zones/rivervale/t-rivervale.md#t03886). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04135

**Jimji Bottletoe** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Jimji_Bottletoe.lua)

NPC candidates 19042

**Inputs** · bravefoot helm / forge / bravefoot mail bracer / bravefoot gauntlets / bravefoot vambraces / bravefoot greaves / bravefoot breastplate / bravefoot mail boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bravefoot helm") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Jimji_Bottletoe.lua#L4) \[forge\] · Bravefoot, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Wolf, Pelt, Large, Yellowjacket, Tergite, Mail • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 2>6 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("forge") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Jimji_Bottletoe.lua#L7) Tagglefoots, Farm, vegetable, forge, house, stand, main |
| event\_say · 2>8 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bravefoot mail bracer") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Jimji_Bottletoe.lua#L9) \[forge\] · Bravefoot, Mail, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Wolf, Pelt, Large, Yellowjacket, Sternite • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bravefoot gauntlets") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Jimji_Bottletoe.lua#L12) \[forge\] · Bravefoot, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Wolf, Pelt, Large, Yellowjacket, Tarsi • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bravefoot vambraces") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Jimji_Bottletoe.lua#L15) \[forge\] · Bravefoot, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Wolf, Pelt, Giant, Yellowjacket • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bravefoot greaves") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Jimji_Bottletoe.lua#L18) \[forge\] · Bravefoot, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Wolf, Pelts, Giant, Yellowjacket, Sternites • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bravefoot breastplate") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Jimji_Bottletoe.lua#L21) \[forge\] · Bravefoot, Breastplate, Water, Flask, Crude, Mold, Iron, Medium, Quality, Wolf, Pelt, Giant, Yellowjacket, Thorax • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bravefoot mail boots") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Jimji_Bottletoe.lua#L24) \[forge\] · Bravefoot, Mail, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Wolf, Pelts, Giant, Yellowjacket • SummonCursorItem Crude Boot Mold #19634 |
| event\_trade · 33 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Letter to Jimji Bottletoe #19628 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Jimji_Bottletoe.lua#L34) \[bravefoot helm / bravefoot mail bracer / bravefoot gauntlets / bravefoot mail boots / bravefoot vambraces / bravefoot greaves / bravefoot breastplate\] · Pleased, Kayas, Kaya, Rivervales, Bravefoot, Mail, breastplate, assembling, components, according, assembled · variable • QuestReward Mail Assembly Kit #17124 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04136

**Kaya Cloudfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Kaya_Cloudfoot.lua)

NPC candidates 19044

**Inputs** · hail / evil forces / commoners / next task / curse of bloody kithicor / face the teir

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Kaya_Cloudfoot.lua#L4) \[evil forces\] · Kaya, Cloudfoot, Paladin, Storm, Reapers, Qeynos, Knights, Thunder, Karana, Lord, Rivervale, Knight, Karanas, acquaintance · directions · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("evil forces") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Kaya_Cloudfoot.lua#L6) \[defend the commoners\] · Karanas, Norrath, Rivervale, Teir, Dal, Death, Fist, Orcs, Goblins, Clan, Runnyeye, Pickclaw, Knight, Storm · conflict, question |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("commoners") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Kaya_Cloudfoot.lua#L8) \[next task\] · First, Seek, Jimji, Bottletoe, Rivervale, Knight, Storm, Reapers, Bravefoot, Armor, acquiring, honorable, outfitted, decision · request, directions, standing · variable • SummonCursorItem Letter to Jimji Bottletoe #19628 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("next task") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Kaya_Cloudfoot.lua#L11) \[Curse of Bloody Kithicor / face the Teir'Dal\] · Teir, Dal, Dark, Elves, Neriak, Commonlands, Storm, Reapers, Druids, Nektulos, Forest, Dals, God, Innorruuk · directions, question |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("curse of bloody kithicor") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Kaya_Cloudfoot.lua#L13) Teir, Dal, Felwithe, Qeynos, Freeport, Kaladim, Kithicor, Woods, Daughter, Innoruuk, Lanys, Vyl, Tunare, Firiona · hunt, conflict |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("face the teir") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Kaya_Cloudfoot.lua#L15) Storm, Reapers, Botim, Bonker, Kithicor, Forest, Tagglefoots, Farm, Rivervale, Teir, Dal, Search, Woods, intelligence · request, standing, conflict |
| event\_trade · 23 | Halfling Paladin Note #18431 | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Kaya_Cloudfoot.lua#L24) Karana, Karana's, Bertoxxulous, Teir, Dal, Hate, Deathfist, Clan, Orcs, encroaching, wilderness, destoying, children, faithful · request, directions · variable • Faction Storm Reapers #355 100 • Faction Mayor Gubbin #286 10 • Faction Merchants of Rivervale #292 15 • Faction Unkempt Druids #324 -15 • QuestReward Jumjum Sack Tunic\* #13541 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 30 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Severed TeirDal Hands #19688 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Kaya_Cloudfoot.lua#L31) Dull, Bravefoot, Short, Sword, Tagglefoots, Bodbin, Gimple, sharpening, unfamiliar, finishing, attempts, present · request • Faction Storm Reapers #355 10 • Faction Mayor Gubbin #286 1 • Faction Merchants of Rivervale #292 1 • Faction Unkempt Druids #324 -1 • QuestReward Dull Bravefoot Short Sword #19625 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04137

**Kevlin Diggs** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Kevlin_Diggs.lua)

NPC candidates 19049

**Inputs** · hail / mangler / meeka / twippie / lashinda / sonsa

Source text matches [T03889](../../zones/rivervale/t-rivervale.md#t03889). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04138

**Kizzie Mintopp** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Kizzie_Mintopp.lua)

NPC candidates 19066

**Inputs** · hail / temple of life / problem / honeycombs / make / honey jum

Source text matches [T03890](../../zones/rivervale/t-rivervale.md#t03890). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04139

**Lendel Deeppockets** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua)

NPC candidates 19062

**Inputs** · hail / stanos / want.\* job / training / enchanted armor / coifs / bracers / sleeves / boots / legplates / gauntlets / tunic / job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L4) \[training\] · Allow, Lendel, Deeppockets, Assassin, Rivervale, personally, introduce, missions, recruits, specific · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("stanos") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L6) Stanos, Other, Yer, fellers, looking, message, anyone, choice · trade, question |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("want.\* job") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L8) You're, Karanas, spotted, lately, spunky, check, gots · directions · variable |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("training") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L10) \[enchanted armor\] · experience, enchanted, important, learning, training |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("enchanted armor") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L12) \[want / Coifs / Bracers / Sleeves / Boots / Legplates / Gauntlets / Tunics\] · First, Dusty, Mail, Assembly, Slickfinger, Chainmail, Coifs, Bracers, Sleeves, Boots, Legplates, Gauntlets, Tunics, Kit · request · variable • SummonCursorItem Dusty Mail Assembly Kit #17247 |
| event\_say · 2>14 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("coifs") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L15) Protecting, 2, Bricks, Crude, Iron, Ore, Ruined, Thorn, Drakeling, Scales, 1, Carrot, Slickfinger, Chainmail · variable • SummonCursorItem An Enchanted Coif Pattern #22671 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracers") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L18) 1, Brick, Crude, Iron, Ore, Shattered, Warbead, Large, Yellowjacket, Sternite, Milk, Slickfinger, Chainmail, Bracer · directions • SummonCursorItem An Enchanted Bracer Pattern #22672 |
| event\_say · 2>20 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeves") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L21) 3, Bricks, Crude, Iron, Ore, Honeycombs, 2, Thorn, Drakeling, Scales, Grapes, Sleeves, Slickfinger, necessary · request • SummonCursorItem An Enchanted Sleeves Pattern #22673 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boots") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L24) Boots, 2, Bricks, Crude, Iron, Ore, Fire, Beetle, Eyes, Giant, Thicket, Rat, Skulls, Slickfinger · question · variable • SummonCursorItem An Enchanted Boots Pattern #22674 |
| event\_say · 2>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("legplates") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L27) 4, Bricks, Crude, Iron, Ore, 2, Spiderling, Eyes, Large, Wood, Spider, Tarsus, 1, Bottle · request · variable • SummonCursorItem An Enchanted Legplates Pattern #22675 |
| event\_say · 2>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlets") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L30) 3, Bricks, Crude, Iron, Ore, 2, Bixie, Wings, 1, Large, Snake, Skin, Red, Wine · request • SummonCursorItem An Enchanted Gauntlets Pattern #22676 |
| event\_say · 2>32 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tunic") | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L33) \[job\] · 5, Bricks, Crude, Iron, Ore, 1, Giant, Wood, Spider, Femurs, Embalming, Dusts, Dark, Elf · request · variable • SummonCursorItem An Enchanted Tunic Pattern #22677 |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("job") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L36) Orcs, Plain, 1, homewreckers, fractured, fragments, continue, jawbones · directions · variable |
| event\_say · 38>39 | otherwise → e.message:findi("hail") | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L40) Allow, Lendel, Deeppockets, Assassin, Rivervale, introduce, master, myself, it's, meet · variable |
| event\_say · 38>41 | otherwise → e.message:findi("stanos") | [L42 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L42) Stanos, Other, Yer, fellers, looking, message, anyone, choice · trade, question |
| event\_say · 38>43 | otherwise → e.message:findi("want.\* job") | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L44) You're, Karanas, spotted, lately, spunky, check, gots · directions · variable |
| event\_trade · 52 | A tattered note #18732 | [L53 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L53) \[new dishwasher\] · Denry, Hrrmf, Maybe, Toelia, Yeah, professional, diddlepicks, dishwasher, crotchety, remember · directions, conflict, question • Faction Deeppockets #241 100 • Faction Circle of Unseen Hands #223 5 • Faction Merchants of Rivervale #292 -5 • Faction Coalition of Tradefolk Underground #336 5 • Faction Carson McCabe #329 5 • QuestReward Old Brown Vest\* #13539 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 60 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Orc Bone Fragments #22693 + Fractured Orc Jawbone #22694 | Faction Deeppockets #241 10 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • QuestReward Dirk of the Slickfinger #22695 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L72 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Lendel_Deeppockets.lua#L72) Hanns, Stanos, shoulder, somebody, looking, making, dance · directions |

## Q04140

**Mac Deeppockets** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Mac_Deeppockets.lua)

NPC candidates 19087

Source text matches [T03892](../../zones/rivervale/t-rivervale.md#t03892). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04141

**Mangler** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Mangler.lua)

NPC candidates 19115

Source text matches [T03893](../../zones/rivervale/t-rivervale.md#t03893). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04142

**Marshal Anrey** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Marshal_Anrey.lua)

NPC candidates 19055

**Inputs** · hail / visitor / leatherfoot raider / petitioning / from rivervale / from qeynos \| from freeport \| from akanon \| from kaladim \| from felwithe \| from halas \| from erudin

Source text matches [T03894](../../zones/rivervale/t-rivervale.md#t03894). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04143

**Marshal Ghobber** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Marshal_Ghobber.lua)

NPC candidates 19056

**Inputs** · hail / new to the squad / one with the wall / new threat / freeport

Source text matches [T03895](../../zones/rivervale/t-rivervale.md#t03895). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04144

**Marshal Lanena** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Marshal_Lanena.lua)

NPC candidates 19057

**Inputs** · hail / new deputy / outsider / small problem / rantho rapier

Source text matches [T03896](../../zones/rivervale/t-rivervale.md#t03896). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04145

**Mayor Gubbin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Mayor_Gubbin.lua)

NPC candidates 19104

**Inputs** · hail

Source text matches [T03897](../../zones/rivervale/t-rivervale.md#t03897). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04146

**Meeka Diggs** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Meeka_Diggs.lua)

NPC candidates 19051

**Inputs** · hail / bagmaking / wolf fur / thread / temper / twippie / kevlin / lashinda / sonsa

Source text matches [T03898](../../zones/rivervale/t-rivervale.md#t03898). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04147

**Megosh Thistlethorn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Megosh_Thistlethorn.lua)

NPC candidates 19045

**Inputs** · hail / evil forces / stop the desecration / next task / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Megosh_Thistlethorn.lua#L4) \[evil forces\] · Megosh, Thistlethorn, Ranger, Storm, Reapers, Rivervale, Surefall, Glade, Karana, Lord, Norrath, half-elven, interested, destroyed · directions, greeting · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("evil forces") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Megosh_Thistlethorn.lua#L6) \[stop the desecration\] · Currently, Death, Fist, Clan, Orcs, Misty, Thicket, Storm, Reapers, bloodthirsty, slaughtering, commonlands, desecration, stockpiling · conflict |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("stop the desecration") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Megosh_Thistlethorn.lua#L8) \[next task\] · First, Death, Fists, Seek, Bipdo, Hargin, Rivervale, Thorn, Mail, Armor, outfitted, instruct, yourself, further · request, directions, conflict • SummonCursorItem Letter to Bipdo Hargin #19627 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("next task") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Megosh_Thistlethorn.lua#L11) Orcs, Clan, Death, Fist, Misty, Thicket, Wall, Cetelt, Hunt, Orc, Lumberjack, Axes, Machetes, protection · request, hunt, directions, conflict |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("forge") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Megosh_Thistlethorn.lua#L13) Didn't, Smithy, Bodbin, sharpening, usually, stones, supply, check · question · variable |
| event\_trade · 21 | Halfling Ranger Note #18432 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Megosh_Thistlethorn.lua#L22) Storm, Reapers, Rivervale, Gods, Bertoxxulous, Innoruuk, Norrath, Orcs, Clan, Deathfist, Karanas, corrupting, destroying, dangerous · directions, greeting · variable • Faction Storm Reapers #355 100 • Faction Mayor Gubbin #286 10 • Faction Merchants of Rivervale #292 15 • Faction Unkempt Druids #324 -15 • QuestReward Jumjum Sack Tunic\* #13541 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 28 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Orc Lumberjack Axe #19622 + Orc Lumberjack Axe #19622 + Orc Lumberjack Machete #19623 + Orc Lumberjack Machete #19623 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Megosh_Thistlethorn.lua#L29) \[forge\] · Excellent, Storm, Reaper, Dull, Machete, Bodbin, Gimple, sharpening, unfamiliar, drakeling, finishing, sharpened · request · variable • Faction Storm Reapers #355 5 • Faction Mayor Gubbin #286 1 • Faction Merchants of Rivervale #292 1 • Faction Unkempt Druids #324 -1 • QuestReward Dull Storm Reaper Machete #19624 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04148

**Nillipuss** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Nillipuss.lua)

NPC candidates 19015

Source text matches [T03900](../../zones/rivervale/t-rivervale.md#t03900). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04149

**Reebo Leafsway** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Reebo_Leafsway.lua)

NPC candidates 19052

**Inputs** · hail / shakey / stuffing / cazic / feerrott / trail.\* wisdom / karana / crops / head / research / nillipuss / lesson

Source text matches [T03901](../../zones/rivervale/t-rivervale.md#t03901). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04150

**Rellix** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Rellix.lua)

**Inputs** · hail

Source text matches [T03902](../../zones/rivervale/t-rivervale.md#t03902). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04151

**Rueppy Kutpurse** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Rueppy_Kutpurse.lua)

NPC candidates 19060

**Inputs** · hail / drink / blackburrow stout / smuggle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Rueppy_Kutpurse.lua#L3) \[drink\] · Rueppy's, drink, talk · greeting, trade, question · variable |
| event\_say · 4 | e.message:findi("drink") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Rueppy_Kutpurse.lua#L5) sounds, short, beer · question |
| event\_say · 6 | e.message:findi("blackburrow stout") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Rueppy_Kutpurse.lua#L7) \[smuggle\] · However, smuggle, always, can't |
| event\_say · 8>9 | e.message:findi("smuggle") → player:GetFactionValue(NPC) \>= 300 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Rueppy_Kutpurse.lua#L10) Wall, Gunrich, Payment, Dark, Meet, interested, anything, bringing, business, skittish · directions, standing, question |
| event\_say · 8>11 | e.message:findi("smuggle") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Rueppy_Kutpurse.lua#L12) dedication, discuss, matters, cause, prove |
| event\_say · 8>13 | e.message:findi("smuggle") → otherwise | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Rueppy_Kutpurse.lua#L14) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 22 | Short Beer #13032 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Rueppy_Kutpurse.lua#L23) \[Blackburrow stout\] · Blackburrow, stout · gratitude, question • QuestReward none · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 300 and Case of Blackburrow Stout #13131 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Rueppy_Kutpurse.lua#L26) Heh, deputies, yourself, thought, drink, mean · trade • Faction Deeppockets #241 10 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • QuestReward none · XP 10 · coin math.random(0,5)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04152

**Shakey Scarecrow** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Shakey_Scarecrow.lua)

NPC candidates 19046

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Shakey_Scarecrow.lua#L3) acknowledgment, rustles, looks • signal Reebo\_Leafsway · 19052, 0 |
| event\_trade · 11 | Sack of Writhing Hay #14321 | [L12 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Shakey_Scarecrow.lua#L12) shakes, beams, smile, head • QuestReward pool Wee Harvester #13980 \| Wee Harvester #13980 \| Belt of the River #14031 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 14 | Jack-O-Lantern #11139 | [L15 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Shakey_Scarecrow.lua#L15) Shakey's, dilapidated, haunting, pumpkin, replace, remove • [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Shakey_Scarecrow.lua#L16) Allow, Ever, intertwined, responsible, bloodbath, fragment, horrible · directions, question • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04153

**Sheriff Roglio** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Sheriff_Roglio.lua)

NPC candidates 19058

**Inputs** · hail / danger

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 200 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Sheriff_Roglio.lua#L4) \[danger\] · Stand, Sheriff, Rivervale, Guardians, Vale, speaking, warriors, whenever, command, protect · warning, greeting, standing · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Sheriff_Roglio.lua#L6) yourself, proven, task |
| event\_say · 8>9 | e.message:findi("danger") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Sheriff_Roglio.lua#L10) Clan, Runnyeye, exterminating, community, necklaces, goblins, scaling · request, gratitude, warning, question |
| event\_say · 8>11 | e.message:findi("danger") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Sheriff_Roglio.lua#L12) Guardians, Vale, Continue, standing, speak, work |
| event\_say · 8>13 | e.message:findi("danger") → otherwise | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Sheriff_Roglio.lua#L14) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 22 | Recruitment Summons #18733 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Sheriff_Roglio.lua#L23) Guardians, Vale, Roglio, Bruth, Here's, Start, Speak, marshals, training, welcome, hearty, little · greeting, standing • Faction Guardians of the Vale #263 100 • Faction Mayor Gubbin #286 15 • Faction Storm Reapers #355 10 • Faction Merchants of Rivervale #292 15 • Faction Dreadguard Outer #334 -15 • QuestReward Old Tan Tunic\* #13540 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 30 | item\_lib.count\_handed\_item(NPC, e.trade, {13931}, 4) \> 0 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Sheriff_Roglio.lua#L31) Deputy, Eat, countryside, tonight, goblin, threat, wages · variable • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 -1 • QuestReward silver math.random(10) · Tagglefoot Tingle Drink #13024 + Bixie Berry Buns #13023 · exp 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04154

**Silna Songsmith** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Silna_Songsmith.lua)

NPC candidates 19113

**Inputs** · hail / mail / interested / deliver \| freeport

Source text matches [T03906](../../zones/rivervale/t-rivervale.md#t03906). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04155

**Soulbinder Hoggle Grubbytoe** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Soulbinder_Hoggle_Grubbytoe.lua)

NPC candidates 19032

**Inputs** · Hail / bind my soul

Source text matches [T03907](../../zones/rivervale/t-rivervale.md#t03907). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04156

**Teelie Meegles** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Teelie_Meegles.lua)

NPC candidates 19031

**Inputs** · hail

Source text matches [T03908](../../zones/rivervale/t-rivervale.md#t03908). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04157

**Thekela Meepup** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua)

NPC candidates 19064

**Inputs** · hail / cleric / begin.\* training / mail assembly kit / helm / bracer / boot / armguard / greave / gauntlet / breastplate / task / research / seek.\* annal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L4) \[Cleric\] · Thekela, Meepup, Clerics, Rivervale, Bristlebane, Cleric, furryfooted, complete, pleasure, training, highest · request · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cleric") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L6) \[begin your training\] · Templar, referred, training, suppose, though, ahead · question · variable |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("begin.\* training") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L8) \[ready to receive your Magical Mail Assembly Kit\] · Excellent, Vale, Magical, Mail, Assembly, Kit, instructions, surrounding, collecting, adventure, necessary · request, question |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("mail assembly kit") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L10) \[want / Helms / Bracers / Boots / Armguards / Greaves / Gauntlets / Breastplates\] · Platemail, Stoutdeacon, Different, Crude, Iron, Ore, Helms, Bracers, Boots, Armguards, Greaves, Gauntlets, Breastplates, combinations · request · variable • SummonCursorItem Magical Mail Assembly Kit #17249 |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L13) Helm, Stoutdeacon, 2, Bricks, Crude, Iron, Ore, 1, Low, Quality, Wolf, Skin, Chunk, Meat · request • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L16) Misty, Thicket, 2, Bricks, Crude, Iron, Ore, 1, Bixie, Stinger, Runnyeye, Warbeads, Turnip, Bracer · request • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boot") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L19) Bristlebane, However, 2, Bricks, Crude, Iron, Ore, Dark, Elf, Skins, Bixie, Wings, 1, Rat · variable • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguard") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L22) Armguards, 3, Bricks, Crude, Iron, Ore, 1, Giant, Wood, Spider, Hairs, 2, Thorn, Drakeling · request · variable • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greave") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L25) Although, 4, Bricks, Crude, Iron, Ore, 2, Large, Yellowjacket, Tergites, Deathfist, Slashed, Belt, 1 · request · variable • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlet") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L28) 3, Bricks, Crude, Iron, Ore, 1, Dark, Elf, Skin, 2, Bone, Chips, Vegetables, Kit · request • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L31) \[special task\] · Seek, 5, Bricks, Crude, Iron, Ore, 1, Deathfist, Slashed, Belt, Giant, Yellowjacket, Sternites, 2 · directions · variable • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("task") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L34) \[research annals\] · Bristlebane, Going, Muddite, Gorge, King, Xorbb, completed, necessary, research, yourself, forward · request, standing |
| event\_say · 2>35 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("research") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L36) \[seek out my annals\] · King, Tearis, Thex, Felwithe, contained, entrusted, important, knowledge, presented · directions, question |
| event\_say · 2>37 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("seek.\* annal") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L38) Beholder, Gorge, King, Xorbb, Muddite, Recordkeeper, 3, Pristine, Stingers, otherwise, received, remember, collect, special · request, hunt, directions · variable |
| event\_trade · 46 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Damaged Annals #22668 + Pristine Stinger #22696 + Pristine Stinger #22696 + Pristine Stinger #22696 | [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Thekela_Meepup.lua#L47) Mace, Bristlebane, training, yourself, blessed, trained, fallen · request, gratitude · variable • Faction Priests of Mischief #300 10 • Faction Mayor Gubbin #286 1 • Faction Guardians of the Vale #263 1 • QuestReward Mace of the Stoutdeacon #22697 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04158

**Toelia Snuckery** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Toelia_Snuckery.lua)

NPC candidates 19059

**Inputs** · hail / dishwasher / chomper

Source text matches [T03910](../../zones/rivervale/t-rivervale.md#t03910). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04159

**Twippie Diggs** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Twippie_Diggs.lua)

NPC candidates 19050

**Inputs** · hail / learning / armor / special material / temper / meeka / kevlin / lashinda / sonsa

Source text matches [T03911](../../zones/rivervale/t-rivervale.md#t03911). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04160

**Uner Gnarltrunk** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Uner_Gnarltrunk.lua)

NPC candidates 19053

**Inputs** · hail / deputy tagil

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Uner_Gnarltrunk.lua#L3) \[Deputy Tagil\] · Nothing, Deputy, Tagil, frustrating, careless, stepping, reminds, stomped · greeting · variable |
| event\_say · 4>5 | e.message:findi("deputy tagil") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Uner_Gnarltrunk.lua#L6) Deputy, Tagil, Nillipuss, Jumjum, friendly, halfling, promised, reminder, trampled · request • SummonCursorItem A Note #18013 |
| event\_say · 4>8 | e.message:findi("deputy tagil") → player:GetFactionValue(NPC) \>= 0 | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Uner_Gnarltrunk.lua#L9) dedication, discuss, matters, cause, prove |
| event\_say · 4>10 | e.message:findi("deputy tagil") → otherwise | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Uner_Gnarltrunk.lua#L11) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= 100 and Deputy Tagils Payment #13240 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rivervale/Uner_Gnarltrunk.lua#L20) Deputy, Tagil, forgotten, halfling, payment, really, simply · request • Faction Storm Reapers #355 5 • Faction Mayor Gubbin #286 1 • Faction Merchants of Rivervale #292 1 • Faction Unkempt Druids #324 -1 • QuestReward pool Carrot #13977 \| Fishing Pole #13100 \| Pine Needles #13083 · XP 10 · coin math.random(1,6)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

