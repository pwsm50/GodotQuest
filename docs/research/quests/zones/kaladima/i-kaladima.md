# South Kaladim · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Artisan Yar Shiverbrow](#i03413) · [Barrith the Brave](#i03414) · [Beno Targnarle](#i03415) · [Bronlor Lightblade](#i03416) · [Buggle Palkin](#i03417) · [Byzar Bloodforge](#i03418) · [Canloe Nusback](#i03419) · [Dirjadak Barbrawler](#i03420) · [Furtog Ogrebane](#i03421) · [Gretta Mottle](#i03422) · [Guard Adolmer](#i03423) · [Guard Dinamin](#i03424) · [Hanamaf Darkfoam](#i03425) · [Hogunk Ventille](#i03426) · [Kalameky Darkfoam](#i03427) · [Kennelia Gwieal](#i03428) · [Kilam Oresinger](#i03429) · [Priest of Discord](#i03430) · [Soulbinder Torvald](#i03431) · [Taldrik Stumpystout](#i03432) · [Tumpy Irontoe](#i03433) · [Vacto Molunel](#i03434)

## I03413

**Artisan Yar Shiverbrow** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Artisan_Yar_Shiverbrow.lua)

**Inputs** · hail / armor / want / adornments / mettle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Artisan_Yar_Shiverbrow.lua#L11) \[armor\] · Artisan, Yar, Shiverbrow, Gaa, craftsmanship, rock-pickin', hanging, wearing, corpse · question |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("armor") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Artisan_Yar_Shiverbrow.lua#L13) \[want / adornments\] · Artisan, Yar, Shiverbrow, Bah, Brell, Remember, Droldolap, Otherwise, self-respectin', self-respecting, lollygagging, respectable, adornments · question |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("want") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Artisan_Yar_Shiverbrow.lua#L15) Artisan, Yar, Shiverbrow, Estate, Unrest, Crushbone, roustabout, complete, pattern, rotting, battle |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("adornments") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Artisan_Yar_Shiverbrow.lua#L17) \[prove your mettle\] · Artisan, Yar, Shiverbrow, You'd, adornments, patterns, combine, foolish, somthin |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("mettle") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Artisan_Yar_Shiverbrow.lua#L19) Artisan, Yar, Shiverbrow, Let's, You've, adventurous, impressions, adventures, adventurin, impression · request, hunt |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Artisan_Yar_Shiverbrow.lua#L23) Artisan, Yar, Shiverbrow, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
| event\_task\_accepted · 82 | e.task\_id == 5784 or e.task\_id == 5785 or e.task\_id == 5786 | SummonItem Blessed Impression Book #34997 |
| event\_task\_accepted · 84 | e.task\_id == 5787 or e.task\_id == 5788 or e.task\_id == 5789 | SummonItem Revered Impression Book #34998 |
| event\_task\_accepted · 86 | e.task\_id == 5790 | SummonItem Sacred Impression Book #34999 |
| event\_task\_accepted · 88 | e.task\_id == 5791 | SummonItem Eminent Impression Book #35000 |
| event\_task\_accepted · 91 | e.task\_id == 5792 | SummonItem Exalted Impression Book #35017 |
| event\_task\_accepted · 93 | e.task\_id == 5793 | SummonItem Sublime Impression Book #35018 |
| event\_task\_accepted · 95 | e.task\_id == 6955 | SummonItem ? #88388 |
| event\_task\_accepted · 97 | e.task\_id == 7070 | SummonItem Illustrious Impression Book #17835 |
| event\_task\_accepted · 99 | e.task\_id == 7071 | SummonItem ? #54449 |
| event\_task\_accepted · 101 | e.task\_id == 7078 | SummonItem ? #55727 |
| event\_trade · 109>111 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5784,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Dwarven Culture #38423 |
| event\_trade · 109>114 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5787,4) and Revered Impression Book #34998 | QuestReward Revered Book of Dwarven Culture #38424 |
| event\_trade · 109>117 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Dwarven Culture #38425 |
| event\_trade · 109>120 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Dwarven Culture #38426 |
| event\_trade · 109>124 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Dwarven Culture #35745 |
| event\_trade · 109>127 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Dwarven Culture #35746 |
| event\_trade · 109>130 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49962 |
| event\_trade · 109>133 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123414 |
| event\_trade · 109>136 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112548 |
| event\_trade · 109>139 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134597 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03414

**Barrith the Brave** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Barrith_the_Brave.lua)

NPC candidates 60046

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Barrith_the_Brave.lua#L6) Tis, Alas, Barrith, Brave, searchin', surprise, thinkin', cannae, havin' · standing · variable |

## I03415

**Beno Targnarle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Beno_Targnarle.lua)

NPC candidates 60022

**Inputs** · hail / ponder / exterminate the rats / metal rat / important stormguard matter / eye of stormhammer / doran vargnus

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| stormguard\_reward · - | — | Faction Storm Guard #312 storm\_guard |
| stormguard\_reward · - | — | Faction Kazon Stormhammer #274 kazon |
| stormguard\_reward · - | — | Faction Miners Guild 249 #293 miners |
| stormguard\_reward · - | — | Faction Merchants of Kaladim #290 merchants |
| stormguard\_reward · - | — | Faction Craknek Warriors #232 craknek |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Beno_Targnarle.lua#L15) \[ponder\] · Step, conversing, adventure, entered, afraid, others · variable |
| event\_say · 16 | e.message:findi("ponder") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Beno_Targnarle.lua#L17) \[exterminate the rats\] · Hmm, Maybe, Furtog, exterminate, assistance, everyone's, instructed, business · question |
| event\_say · 18 | e.message:findi("exterminate the rats") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Beno_Targnarle.lua#L19) \[metal rat\] · returned, lookout, reward, every, giant · gratitude |
| event\_say · 20 | e.message:findi("metal rat") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Beno_Targnarle.lua#L21) Kaladim, Tumpy, Tonics, Furtog, obtained, carcass, reports, thought, having · request, gratitude |
| event\_say · 22 | e.message:findi("important stormguard matter") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Beno_Targnarle.lua#L23) \[Eye of Stormhammer\] · Someone, Eye, Stormhammer, Antonica, Highpass, Hold, Kaladim, apprehensive, extradition, arranged, feeling, journey · request, directions · variable • SummonItem Sealed Note #18935 |
| event\_say · 25 | e.message:findi("eye of stormhammer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Beno_Targnarle.lua#L26) \[important Stormguard matter\] · Kazon, Stormhammer, Butcherblock, 2995, Stormguard, encrusted, important, remaining, involved, statue's |
| event\_say · 27 | e.message:findi("doran vargnus") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Beno_Targnarle.lua#L28) Doran, Ocean, Tears, beautiful, maidens, resides, filled, island |
| event\_trade · 35 | pfaction \> 4 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Beno_Targnarle.lua#L36) dedication, discuss, matters, cause, prove |
| event\_trade · 37 | Giant Rat Pelt #13054 + Giant Rat Pelt #13054 + Giant Rat Pelt #13054 + Giant Rat Pelt #13054 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Beno_Targnarle.lua#L38) becoming, travels, warrior, indeed, done · request, gratitude • stormguard\_reward stormguard\_reward e, 5, 1, 1, 1, -1 • AddEXP 500 • SummonItem pool Rat Pelt Cape #1051 \| Small Lantern #13003 \| Torch #13002 \| Malachite #10015 |
| event\_trade · 43 | Scrap Metal #13282 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Beno_Targnarle.lua#L44) \[Doran Vargnus / important Stormguard matter\] · Doran, Vargnus, Stormguard, blacksmith, important, destroy, monster, service · request, hunt, directions, gratitude • stormguard\_reward stormguard\_reward e, 20, 5, 3, 5, -5 • AddEXP 500 • GiveCash 4, 0, 0, 0 • SummonItem Knight #13995 |
| event\_trade · 50 | Eye of Stormhammer #13321 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Beno_Targnarle.lua#L51) You've, requires, managed, similar, effort, return · request, hunt, gratitude · variable • stormguard\_reward stormguard\_reward e, 20, 5, 3, 5, -5 • AddEXP 5000 • GiveCash 4, 0, 0, 0 • SummonItem Avenger Battle Axe #5415 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03416

**Bronlor Lightblade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Bronlor_Lightblade.lua)

NPC candidates 60026

**Inputs** · hail / priest / green rascals / help / task / deliver / drinks

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Bronlor_Lightblade.lua#L7) \[priest\] · Allo, Brell, Serilis, administer, guidance, against, mission, nothing · question · variable |
| event\_say · 8 | e.message:findi("priest") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Bronlor_Lightblade.lua#L9) \[green rascals\] · training, problem, rascals, assist, nothin · variable |
| event\_say · 10 | e.message:findi("green rascals") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Bronlor_Lightblade.lua#L11) \[help\] · invaders, planning, finding, goblins, slaying · conflict, question |
| event\_say · 12 | e.message:findi("help") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Bronlor_Lightblade.lua#L13) Dats, described, fighting, caliber, goblins, haulted · request, conflict · variable |
| event\_say · 14 | e.message:findi("task") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Bronlor_Lightblade.lua#L15) \[deliver\] · Taldrik, Oasis, Although, excellent, impressed, deliver, goblins, heading · request, question · variable |
| event\_say · 16 | e.message:findi("deliver") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Bronlor_Lightblade.lua#L17) \[drinks\] · Fantastic, Taldrik, favorite, whereber, drinks, grumpy, knew · request · variable • SummonItem Note To Taldrik #2429 |
| event\_say · 19 | e.message:findi("drinks") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Bronlor_Lightblade.lua#L20) Taldriks, Elven, Freeport, Dwarven, correctly, favorites, continue, remembur, training · request |
| event\_trade · 26 | Enraged Goblin Beads #2396 + Enraged Goblin Beads #2396 + Enraged Goblin Beads #2396 + Enraged Goblin Beads #2396 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Bronlor_Lightblade.lua#L27) \[task\] · Bloodforge, Brigade, God, mountains, devotion, goblins, salutes, helped · request, standing · variable • SummonItem Initiate Symbol of Brell Serilis #1430 • Faction Clerics of Underfoot #227 10 • Faction Kazon Stormhammer #274 10 • Faction Miners Guild 249 #293 10 • AddEXP 25 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03417

**Buggle Palkin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Buggle_Palkin.lua)

NPC candidates 60084

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Buggle_Palkin.lua#L6) Gretta, Mottle's, Buggle, Meat, Pie, Poor, assistant, desperate, muffins, bakery, during · greeting · variable |

## I03418

**Byzar Bloodforge** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Byzar_Bloodforge.lua)

NPC candidates 60024

**Inputs** · hail / return goblin beads / Zachoomi \| Zarchoomi \| Corflunk / take a little trip

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| bloodforge\_reward · - | — | Faction Storm Guard #312 15 |
| bloodforge\_reward · - | — | Faction Kazon Stormhammer #274 15 |
| bloodforge\_reward · - | — | Faction Miners Guild 249 #293 15 |
| bloodforge\_reward · - | — | Faction Merchants of Kaladim #290 15 |
| bloodforge\_reward · - | — | Faction Craknek Warriors #232 -15 |
| bloodforge\_reward · - | — | AddEXP 10000 |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Byzar_Bloodforge.lua#L17) \[return goblin beads\] · State, business, chitchat, goblin, return, beads · request, question |
| event\_say · 18 | e.message:findi("return goblin beads") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Byzar_Bloodforge.lua#L19) Runnyeye, Warbeads, equipment, armory, return, reward, least · request, gratitude |
| event\_say · 20 | e.message:findi("Zachoomi") or e.message:findi("Zarchoomi") or e.message:findi("Corflunk") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Byzar_Bloodforge.lua#L21) Zarchoomi, Corflunk, greatly, heads, heard, names, ogres · trade |
| event\_say · 22 | e.message:findi("take a little trip") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Byzar_Bloodforge.lua#L23) Trumpy, Irontoe, Brigade, Bloodforge, whereabouts, disgraced, honorary, defunct, engaged · request, directions |
| event\_trade · 29 | Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Byzar_Bloodforge.lua#L30) Kaladim, yourself, finally, nothing, warrior, defend · request, gratitude • bloodforge\_reward bloodforge\_reward e • SummonItem pool Small Tattered Skullcap #2113 \| Small Tattered Mask #2114 \| Small Tattered Gorget #2115 \| Small Tattered Shoulderpads #2117 \| Small Tattered Belt #2119 \| Small Tattered Wristbands #2121 \| Small Tattered Gloves #2122 |
| event\_trade · 33 | Ogre Head #13741 + Ogre Head #13740 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Byzar_Bloodforge.lua#L34) \[take a little trip\] · Bloodforge, Brigade, underestimated, material, warrior, little, reward · gratitude, question • bloodforge\_reward bloodforge\_reward e • SummonItem pool Bloodforge Helm #3090 \| Bloodforge Helm #3090 \| Bloodforge Helm #3090 \| Bloodforge Helm #3090 \| Bloodforge Helm #3090 \| Bloodforge Helm #3090 \| Bloodforge Mail #3091 \| Bloodforge Armplates #3092 \| Bloodforge Bracers #3093 \| Bloodforge Gauntlets #3094 \| Bloodforge Legplates #3095 \| Bloodforge Boots #3096 |
| event\_trade · 37 | Dwarf Head #12136 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Byzar_Bloodforge.lua#L38) Bloodforge, Brigade, happiness, brings, hammer, moment, alone · request, conflict • bloodforge\_reward bloodforge\_reward e • SummonItem Bloodforge Hammer #13314 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03419

**Canloe Nusback** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Canloe_Nusback.lua)

NPC candidates 60020

**Inputs** · hail / ready to serve kaladim / crushbone orcs / trondle ogrebane / mudtoes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| belt\_reward · - | — | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Canloe_Nusback.lua#L18) battlefield, continue, training, warrior, become |
| belt\_reward · - | — | SummonItem variable random\_training\_item() • random\_training\_item random\_training\_item |
| belt\_reward · - | — | random\_digit random\_digit |
| belt\_reward · - | — | random\_digit random\_digit |
| belt\_reward · - | — | GiveCash copper, silver, count, 0 |
| belt\_reward · - | — | Faction Storm Guard #312 faction |
| belt\_reward · - | — | Faction Kazon Stormhammer #274 faction |
| belt\_reward · - | — | Faction Miners Guild 249 #293 faction |
| belt\_reward · - | — | Faction Merchants of Kaladim #290 faction |
| belt\_reward · - | — | Faction Craknek Warriors #232 -faction \* 3 |
| belt\_reward · - | — | AddEXP exp |
| shoulder\_reward · - | — | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Canloe_Nusback.lua#L39) Work, battlefield, continue, training, warrior, become |
| shoulder\_reward · - | — | SummonItem variable random\_shoulderpads\_item() • random\_shoulderpads\_item random\_shoulderpads\_item |
| shoulder\_reward · - | — | GiveCash 5 \* count, 0, 3 \* count, 0 |
| shoulder\_reward · - | — | Faction Storm Guard #312 faction |
| shoulder\_reward · - | — | Faction Kazon Stormhammer #274 faction |
| shoulder\_reward · - | — | Faction Miners Guild 249 #293 faction |
| shoulder\_reward · - | — | Faction Merchants of Kaladim #290 faction |
| shoulder\_reward · - | — | Faction Craknek Warriors #232 -faction \* 3 |
| shoulder\_reward · - | — | AddEXP exp |
| event\_say · 54 | e.message:findi("hail") | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Canloe_Nusback.lua#L55) \[ready to serve Kaladim\] · Step, Kaladim, appeared, another, forward, warrior, always · question · variable |
| event\_say · 56 | e.message:findi("ready to serve kaladim") | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Canloe_Nusback.lua#L57) \[Crushbone orcs\] · Faydwer, Seek, Crushbone, battlefields, legionnaire, cleansing, returned, shoulder · request, hunt, directions, gratitude |
| event\_say · 58 | e.message:findi("crushbone orcs") | [L59 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Canloe_Nusback.lua#L59) \[Trondle Ogrebane\] · Crushbone, Trondle, Ogrebane, Speak, Furtog, Crushbones, strategists, military, warriors, brought, deadly |
| event\_say · 60 | e.message:findi("trondle ogrebane") | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Canloe_Nusback.lua#L61) \[Mudtoes\] · Trondle, Ogrebane, Mudtoes, Crushbone, Furtog, single-handedly, exterminated, legendary, recently, dwarven · request |
| event\_say · 62 | e.message:findi("mudtoes") | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Canloe_Nusback.lua#L63) Mudtoes, Butcherblock, Mountains, Trondle, Ogrebane, insatiable, destroyed, somewhere, appetite, dwarves |
| event\_trade · 69 | Crushbone Belt #13318 + Crushbone Belt #13318 + Crushbone Belt #13318 + Crushbone Belt #13318 | belt\_reward belt\_reward e, 4, 40, 18400 |
| event\_trade · 71 | Crushbone Belt #13318 + Crushbone Belt #13318 + Crushbone Belt #13318 | belt\_reward belt\_reward e, 3, 30, 13800 |
| event\_trade · 73 | Crushbone Belt #13318 + Crushbone Belt #13318 | belt\_reward belt\_reward e, 2, 20, 9200 |
| event\_trade · 75 | Crushbone Belt #13318 | belt\_reward belt\_reward e, 1, 10, 4600 |
| event\_trade · 77 | Crushbone Shoulderpads #13319 + Crushbone Shoulderpads #13319 + Crushbone Shoulderpads #13319 + Crushbone Shoulderpads #13319 | shoulder\_reward shoulder\_reward e, 2, 20, 64000 |
| event\_trade · 79 | Crushbone Shoulderpads #13319 + Crushbone Shoulderpads #13319 | shoulder\_reward shoulder\_reward e, 1, 10, 32000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03420

**Dirjadak Barbrawler** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua)

NPC candidates 60018

**Inputs** · hail / warrior / interested / ready / armguards / boots / bracer / breastplate / gauntlets / greaves / helm / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L9) \[warrior\] · Kaladim, Dirjadak, Barbrawler, Warlords, Brells, Army, However, Champion, Brell, champions, exciting, nowadays, training, warrior · greeting, question · variable |
| event\_say · 10 | e.message:findi("warrior") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L11) \[interested\] · Excellent, Aye, Champion, Kaladim, Axebringers, Platemail, Armor, instructions, interested, beginning, crafting, training · question · variable |
| event\_say · 12 | e.message:findi("interested") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L13) \[ready\] · Dats, First, Dusty, Mail, Assembly, Kit, Butcherblock, Mountains, Kaladim, surroundings, collecting, quantities, different, materials · request • SummonItem Dusty Mail Assembly Kit #17247 |
| event\_say · 15 | e.message:findi("ready") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L16) \[Helm / Bracer / Armguards / Boots / Greaves / Gauntlets / Breastplate\] · Glad, Aye, Axebringers, Platemail, Helm, Bracer, Armguards, Boots, Greaves, Gauntlets, Breastplate, necessary, crafting, material · request |
| event\_say · 17 | e.message:findi("armguards") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L18) 2, Bricks, Crude, Bronze, Giant, Scarab, Claw, 1, Torch, Armguards, Axebringer, assembly, material, combine • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 20 | e.message:findi("boots") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L21) 3, Bricks, Crude, Bronze, 1, Skunk, Eye, Water, Flask, Boots, Axebringer, assembly, material, combine • SummonItem Crude Boot Mold #19634 |
| event\_say · 23 | e.message:findi("bracer") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L24) 1, Bricks, Crude, Bronze, Scarab, Carapace, Giant, Bat, Fur, White, Wine, Bracer, Axebringer, assembly • SummonItem Crude Bracer Mold #19632 |
| event\_say · 26 | e.message:findi("breastplate") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L27) \[favor\] · 5, Bricks, Crude, Bronze, 1, Glyndas, Tongue, Pristine, Forest, Drakeling, Scale, Golden, Bandit, Tooth • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 29 | e.message:findi("gauntlets") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L30) 3, Bricks, Crude, Bronze, 1, Chunk, Meat, Giant, Scarab, Eye, Cracked, Carapace, Gauntlets, Axebringer • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 32 | e.message:findi("greaves") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L33) 4, Bricks, Crude, Bronze, 1, Skunk, Scent, Gland, Giant, Scarab, Egg, Sack, Small, Lantern • SummonItem Crude Greaves Mold #19636 |
| event\_say · 35 | e.message:findi("helm") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L36) 2, Bricks, Crude, Bronze, 1, Aviak, Chick, Talon, Spider, Leg, Fishing, Bait, Helm, Axebringer • SummonItem Crude Helm Mold #19631 |
| event\_say · 38 | e.message:findi("favor") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L39) Ale, While, Har, Anyways, 2, Pristine, Krag, Claws, Brells, battlemaster, mountains, somewhere, grateful, evening · request, directions, gratitude, standing, question |
| event\_trade · 45 | Pristine Krag Claw #28064 + Pristine Krag Claw #28064 + Dirjadak\`s Chipped Stein #28063 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Dirjadak_Barbrawler.lua#L46) promised, blade · variable • SummonItem Gem-Etched Battle Axe #26076 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03421

**Furtog Ogrebane** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Furtog_Ogrebane.lua)

NPC candidates 60023

**Inputs** · hail / mudtoes \| searching for the mudtoes / trondle / searching for the mudtoes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Furtog_Ogrebane.lua#L8) \[Mudtoes\] · Stormguard, Hall, Captain, Furtog, Ogrebane, Trondle, Mudtoes, Kaladim, descendant, legendary, surviving, trainers, welcome · greeting · variable |
| event\_say · 9 | e.message:findi("mudtoes") and not e.message:findi("searching for the mudtoes") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Furtog_Ogrebane.lua#L10) \[Trondle / searching for the Mudtoes\] · Mudtoes, Trondle, Mudtoe, disturbing, destroyed, searching, surviving, perform · question |
| event\_say · 11 | e.message:findi("trondle") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Furtog_Ogrebane.lua#L12) Trondle, Mudtoes, Crushbone, Kaladim, Canloe, Nusback, Say, trainer, father, killed, remain, slayer |
| event\_say · 13 | e.message:findi("searching for the mudtoes") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Furtog_Ogrebane.lua#L14) \[Mudtoe\] · Mudtoe, Butcherblock, Mudtoes, persistent, remaining, slaughter, survived, return · request, directions |
| event\_trade · 20 | Recruitment Letter #18766 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Furtog_Ogrebane.lua#L21) Stormguard, Hall, Furtog, Ogrebane, Captain, Guard, King, Kazon, fearless, protect, warrior, welcome, friend · greeting • SummonItem Dirt Stained Tunic\* #13515 • AddEXP 100 • Faction Storm Guard #312 100 • Faction Kazon Stormhammer #274 15 • Faction Miners Guild 249 #293 15 • Faction Merchants of Kaladim #290 25 • Faction Craknek Warriors #232 -25 |
| event\_trade · 30 | Ogre Head #13316 + Ogre Head #13317 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Furtog_Ogrebane.lua#L31) Finally, Mudtoe, Kaladim, exterminated, completed, father's, captain, called · request, gratitude • SummonItem Ogre War Maul #6302 • Faction Storm Guard #312 25 • Faction Kazon Stormhammer #274 25 • Faction Miners Guild 249 #293 25 • Faction Merchants of Kaladim #290 25 • Faction Craknek Warriors #232 -25 • AddEXP 250 • GiveCash 0, 3, 7, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03422

**Gretta Mottle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Gretta_Mottle.lua)

NPC candidates 60000

**Inputs** · Hail / help to bake / bake muffins

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Gretta_Mottle.lua#L6) \[help to bake\] · Gretta, Mottle, Tumpy, Unfortunately, Plains, Karana, Because, Buggle, Hehe, Meat, Pie, establishment, corruptin', assistant · greeting, trade · variable |
| event\_say · 7 | e.message:findi("help to bake") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Gretta_Mottle.lua#L8) \[bake muffins\] · Glad, muffins, bake, hear · question |
| event\_say · 9 | e.message:findi("bake muffins") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Gretta_Mottle.lua#L10) Muffin, Crate, Muffins, freshly, bakin', become, baked, stale · request |
| event\_say · 9>11 | e.message:findi("bake muffins") → not player:HasItem(17881) | SummonItem Muffin Crate #17881 |
| event\_trade · 19 | Full Muffin Crate #1839 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Gretta_Mottle.lua#L20) Here's, wonderful, muffins, payment, smells, fresh • GiveCash 0, 0, 7, 0 • Faction Merchants of Kaladim #290 2 • Faction Storm Guard #312 1 • Faction Miners Guild 628 #322 -1 • Faction Miners Guild 249 #293 1 • Faction Kazon Stormhammer #274 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03423

**Guard Adolmer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Guard_Adolmer.lua)

NPC candidates 60004, 60054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 5 | e.wp == 4 | SetAppearance 4 |

## I03424

**Guard Dinamin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Guard_Dinamin.lua)

NPC candidates 60008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 5 | e.wp == 6 or e.wp == 21 | SetAppearance 4 |

## I03425

**Hanamaf Darkfoam** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Hanamaf_Darkfoam.lua)

NPC candidates 60075

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Hanamaf_Darkfoam.lua#L6) dwarven, welcome, rich, seat · greeting |

## I03426

**Hogunk Ventille** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Hogunk_Ventille.lua)

NPC candidates 60021

**Inputs** · hail / i am a warrior of the stormguard / i follow another guild

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Hogunk_Ventille.lua#L7) \[warrior of the Stormguard / follow another guild\] · Stormguard, Hall, warriors, another, warrior, welcome, follow · greeting, question |
| event\_say · 8 | e.message:findi("i am a warrior of the stormguard") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Hogunk_Ventille.lua#L9) Stormguard, Butcherblocks, Guard, Bundin, guardposts, deserted, cowards, offense, thought · request, directions |
| event\_say · 10 | e.message:findi("i follow another guild") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Hogunk_Ventille.lua#L11) warriors, dwarven, common, lounge, guild · directions |
| event\_trade · 17 | Dwarf Head #12156 + Rusty Axe #5014 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Hogunk_Ventille.lua#L18) decapitated, remember, splendid, display, warning · gratitude, warning • SummonItem pool Bronze Scimitar #5034 \| Bronze Rapier #7013 \| Bronze Morning Star #6024 \| Bronze Long Sword #5027 \| Bronze Mace #6019 • AddEXP 5000 • Faction Kazon Stormhammer #274 5 • Faction Storm Guard #312 5 • Faction Miners Guild 249 #293 5 • Faction Kaladim Merchants #5025 5 • Faction Craknek Warriors #232 -5 • GiveCash 0, 0, 6, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03427

**Kalameky Darkfoam** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kalameky_Darkfoam.lua)

NPC candidates 60078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Small Wood Carving #18906 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kalameky_Darkfoam.lua#L8) Bah, Fine, Stupid, newborn, reward, gonna, done, he's · gratitude • SummonItem Targ Shield #23359 • AddEXP 30000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03428

**Kennelia Gwieal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua)

NPC candidates 60048

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kennelia_Gwieal.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03429

**Kilam Oresinger** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kilam_Oresinger.lua)

NPC candidates 60001

**Inputs** · hail / mail \| deliver \| kelethin / interested / kelethin \| deliver

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kilam_Oresinger.lua#L7) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 8 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("kelethin") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kilam_Oresinger.lua#L9) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 10 | e.message:findi("interested") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kilam_Oresinger.lua#L11) \[deliver / Kelethin\] · Kelethin, messages, deliver, needs, mail · request, directions, question |
| event\_say · 12 | e.message:findi("kelethin") or e.message:findi("deliver") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Kilam_Oresinger.lua#L13) Jakum, Webdancer, Kelethin, compensate, troubles, letter, guild, bard · request, directions • SummonItem Bardic Letter (Kelethin) #18162 |

## I03430

**Priest of Discord** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Priest_of_Discord.lua)

NPC candidates 60049

**Inputs** · hail / tome / read

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Priest_of_Discord.lua#L7) \[Tome of Order and Discord\] · Order, Discord, Tome, Order's, restraints, confining, require, seeking, child · request, greeting, question · variable |
| event\_say · 8 | e.message:findi("tome") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Priest_of_Discord.lua#L9) \[like to read\] · Tome, Order, Discord, Tribunal, author's, warnings, pitiful, seventh, become · question |
| event\_say · 10 | e.message:findi("read") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Priest_of_Discord.lua#L11) Simply, Order, disabled, released, chains, return · request • SetPVP false • SummonItem Tome of Order and Discord #18700 |
| event\_trade · 19 | Tome of Order and Discord #18700 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Priest_of_Discord.lua#L20) Discord, Order, Remember, opportunities, protection, turning, welcome, harmed · greeting • SetPVP true |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03431

**Soulbinder Torvald** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Soulbinder_Torvald.lua)

NPC candidates 60047

See the source for control flow or shared behavior.

## I03432

**Taldrik Stumpystout** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Taldrik_Stumpystout.lua)

**Inputs** · hail / recipe / components / cask

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Taldrik_Stumpystout.lua#L7) Move, blocking, friend, along, await, fetch · request |
| event\_say · 8 | e.message:findi("recipe") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Taldrik_Stumpystout.lua#L9) \[components\] · Its, ingredients, components, recently, ancient, holiest · directions, question |
| event\_say · 10 | e.message:findi("components") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Taldrik_Stumpystout.lua#L11) \[cask\] · Excellent, Preserved, Battleworn, Torklar, However, ingredients, adventured, correctly, remembur, returned |
| event\_say · 12 | e.message:findi("cask") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Taldrik_Stumpystout.lua#L13) Kithicor, Brells, Blessed, Stout, Rat, ingredients, initiate, sandwich, summoned, yourself · request, directions, gratitude • SummonItem Holy Cask #17070 |
| event\_trade · 20 | Dwarven Ale #13036 + Elven Wine #13035 + Freeport Stout #13943 + Note To Taldrik #2429 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Taldrik_Stumpystout.lua#L21) \[recipe\] · Bronlors, Yep, Arg, drinker, chosen, recipe, brews, thing · question |
| event\_trade · 22 | Keg of Brells Blessed Stout #2440 + Rat Sandwich #13474 + Initiate Symbol of Brell Serilis #1430 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Taldrik_Stumpystout.lua#L23) Priest, Brell, Serilis, Disciple, Symbol, blessed, crafted, earned, enable, drink · request, directions, gratitude • SummonItem Disciple Symbol of Brell Serilis #1431 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03433

**Tumpy Irontoe** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Tumpy_Irontoe.lua)

NPC candidates 60011

**Inputs** · hail / tumpy tonic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Tumpy_Irontoe.lua#L7) Irontoe's, Oggok, Maybe, anything, watering, looking, special, welcome · greeting |
| event\_say · 8 | e.message:findi("tumpy tonic") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Tumpy_Irontoe.lua#L9) Tumpy, Tonic, Ocean, Tears, bought, island, chain, flask, kiola · question |
| event\_trade · 15 | Kiola Nut #13340 + Water Flask #13006 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Tumpy_Irontoe.lua#L16) Tumpy, Tonic, Don't, drink, fast • SummonItem Tumpy Tonic #12114 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03434

**Vacto Molunel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Vacto_Molunel.lua)

NPC candidates 60019

**Inputs** · Hail / rare talent / scarab helms / scarab breastplates / scarab boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| scarab\_faction · - | — | Faction Storm Guard #312 5 |
| scarab\_faction · - | — | Faction Kazon Stormhammer #274 1 |
| scarab\_faction · - | — | Faction Miners Guild 249 #293 1 |
| scarab\_faction · - | — | Faction Merchants of Kaladim #290 1 |
| scarab\_faction · - | — | Faction Craknek Warriors #232 -1 |
| event\_say · 15 | e.message:findi("Hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Vacto_Molunel.lua#L16) \[rare talent\] · Vacto, Molunel, Kaladim, yourself, seeking, weapons, finest, outfit · directions · variable |
| event\_say · 17 | e.message:findi("rare talent") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Vacto_Molunel.lua#L18) \[scarab helms / scarab breastplates / scarab boots\] · Piqued, While, breastplates, proportions, carapaces, convinced, customers · question |
| event\_say · 19 | e.message:findi("scarab helms") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Vacto_Molunel.lua#L20) Interested, 5, Butcherblocks, accommodate, carapaces, necessary, crawling, valuable · trade, question |
| event\_say · 21 | e.message:findi("scarab breastplates") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Vacto_Molunel.lua#L22) 23, breastplate, carapaces, carapace, convince, crafting · trade, standing |
| event\_say · 23 | e.message:findi("scarab boots") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Vacto_Molunel.lua#L24) Scarab, Boots, 17, 2, convince, crafting, cracked, provide, trouble · trade |
| event\_trade · 30 | Scarab Carapace #13849 + Scarab Carapace #13849 + gold 5 |  |
| event\_trade · 30>31 | Scarab Carapace #13849 + Scarab Carapace #13849 + gold 5 → player:GetFaction(NPC) \> 5 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Vacto_Molunel.lua#L32) scarab, craft, helm • SummonItem Scarab Carapace #13849 • SummonItem Scarab Carapace #13849 • GiveCash 0, 0, 5, 0 |
| event\_trade · 30>36 | Scarab Carapace #13849 + Scarab Carapace #13849 + gold 5 → otherwise | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Vacto_Molunel.lua#L37) \[scarab boots\] · Excellent, Wear, occasionally, insulating, interested, underside, scarab · question • scarab\_faction scarab\_faction e • QuestReward Small Scarab Helm #2175 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 41 | Pristine Giant Scarab Carapace #13133 + gold 23 |  |
| event\_trade · 41>42 | Pristine Giant Scarab Carapace #13133 + gold 23 → player:GetFaction(NPC) \> 4 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Vacto_Molunel.lua#L43) breastplate, scarab, craft • SummonItem Pristine Giant Scarab Carapace #13133 • GiveCash 0, 0, 23, 0 |
| event\_trade · 41>46 | Pristine Giant Scarab Carapace #13133 + gold 23 → otherwise | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Vacto_Molunel.lua#L47) Norrath, breastplates, wearing, excess, finest, master • scarab\_faction scarab\_faction e • QuestReward Small Scarab Breastplate #2176 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 51 | Cracked Giant Scarab Carapace #13132 + Scarab Legs #13848 + Scarab Legs #13848 + gold 17 |  |
| event\_trade · 51>52 | Cracked Giant Scarab Carapace #13132 + Scarab Legs #13848 + Scarab Legs #13848 + gold 17 → player:GetFaction(NPC) \> 5 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Vacto_Molunel.lua#L53) scarab, boots, craft • SummonItem Cracked Giant Scarab Carapace #13132 • SummonItem Scarab Legs #13848 • SummonItem Scarab Legs #13848 • GiveCash 0, 0, 17, 0 |
| event\_trade · 51>58 | Cracked Giant Scarab Carapace #13132 + Scarab Legs #13848 + Scarab Legs #13848 + gold 17 → otherwise | [L59 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladima/Vacto_Molunel.lua#L59) Thread, Wear, pride, legs • scarab\_faction scarab\_faction e • QuestReward Small Scarab Boots #2177 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

