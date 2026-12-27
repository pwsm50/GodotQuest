# Greater Faydark · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a drunkard](#i02372) · [A Mystic Voice](#i02324) · [Aliafya Mistrunner](#i02325) · [Artisan Calian Silverlake](#i02326) · [Artisan Nala Goldenthorn](#i02327) · [Bidl Frugrin](#i02328) · [Bilrio Surecut](#i02329) · [Captain Silverwind](#i02330) · [Devin Ashwood](#i02331) · [Dill Fireshine](#i02332) · [Enyaanuia Windancer](#i02333) · [Expin](#i02334) · [Faelin Bloodbriar](#i02335) · [Faerik Windrunner](#i02336) · [Feyana Lightwing](#i02322) · [Gallin Woodwind](#i02337) · [Geeda](#i02338) · [Guard Crystalwind](#i02339) · [Guard Fayfear](#i02340) · [Guard Highmoon](#i02341) · [Guard Orcflayer](#i02342) · [Heartwood Master](#i02343) · [Idia](#i02344) · [Innkeep Anisyla](#i02345) · [Innkeep Larya](#i02346) · [Innkeep Linen](#i02347) · [Innkeep Wuleran](#i02348) · [Jakum Webdancer](#i02349) · [Josylyn Greenblade](#i02350) · [Laren](#i02351) · [Lieutenant Leafstalker](#i02352) · [Lily Ashwood](#i02353) · [Linadian](#i02354) · [Maesyn Trueshot](#i02355) · [Mazziana Ridgerunner](#i02356) · [Merchant Iludarae](#i02357) · [Merchant Nildar](#i02358) · [Merchant Tenra](#i02359) · [Niflel Faliwae](#i02360) · [player](#i02373) · [Ran Sunfire](#i02361) · [Regren](#i02362) · [Samatansyn Flamecaller](#i02363) · [Sarialiyn Tranquilsong](#i02364) · [Seana Marsinger](#i02365) · [Second Fragment of Igok](#i02323) · [Sindl Talonstrike](#i02366) · [Soulbinder Oakstout](#i02367) · [Stefan Marsinger](#i02368) · [Sylia Windlehands](#i02369) · [Tilania Shadowwalker](#i02370) · [Tylfon](#i02371)

## I02372

**a drunkard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/a_drunkard.lua)

NPC candidates 54261, 54064, 54236

**Inputs** · hail / tandan nybright / shocking / hunt

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/a_drunkard.lua#L8) Hic, Eat, change, copper, silver, spare, drin · trade, question |
| event\_say · 9 | e.message:findi("tandan nybright") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/a_drunkard.lua#L10) \[shocking experience\] · Felwithe, Hic, Excuse, experience, condition, shocking · question |
| event\_say · 11 | e.message:findi("shocking") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/a_drunkard.lua#L12) \[hunt the Nybright Sisters\] · Antonica, Nybright, Sisters, daughters, disgraced, returned, traveler, bandits · hunt, directions, conflict, question |
| event\_say · 13 | e.message:findi("hunt") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/a_drunkard.lua#L14) Nybright, Personalized, Necklace, Tribunal, adventurers, thankful, sisters, matter, return · request, directions |
| event\_trade · 20 | Elven Wine #13035 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/a_drunkard.lua#L21) experience, shocking, become, wish · gratitude, question |
| event\_trade · 22 | Dull Pearl Necklace #13347 + Dull Pearl Necklace #13349 + Dull Pearl Necklace #13348 + Dull Pearl Necklace #13350 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/a_drunkard.lua#L23) Nybright, tarnished, uncared, warrior, friend, longer • SummonItem pool Bearskin Gloves #2314 \| Leather Belt #2007 \| Leather Leggings #2011 \| Leather Shoulderpads #2005 \| Targ Shield #23359 \| Small Leather Gorget #2015 \| Small Leather Mask #2014 \| Small Leather Shoulderpads #2017 • Faction Anti-mage #5001 20 • Faction Clerics of Tunare #226 20 • Faction King Tearis Thex #279 20 • AddEXP 300 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 34 | e.wp == 3 or e.wp == 9 or e.wp == 15 or e.wp == 24 or e.wp == 26 or e.wp == 33 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/a_drunkard.lua#L35) Hic, Anyone, coppers, spare · question |

## I02324

**A Mystic Voice** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/A_Mystic_Voice.lua)

NPC candidates 54301

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "gfay15min", 10 \* 60 \* 1000 |
| event\_timer · 6 | e.timer == "gfay15min" | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/A_Mystic_Voice.lua#L8) Luclin, Spires, gathering, minutes, active, become, portal · directions • stop\_timer "gfay15min" • set\_timer "gfay5min", 2 \* 60 \* 1000 |
| event\_timer · 10 | e.timer == "gfay5min" | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/A_Mystic_Voice.lua#L12) reminder, minutes, active, become, portal • stop\_timer "gfay5min" • set\_timer "gfay3min", 60 \* 1000 |
| event\_timer · 14 | e.timer == "gfay3min" | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/A_Mystic_Voice.lua#L16) Two, Spires, teleportation, prepared, minutes, circle, inside • stop\_timer "gfay3min" • set\_timer "gfay2min", 60 \* 1000 |
| event\_timer · 18 | e.timer == "gfay2min" | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/A_Mystic_Voice.lua#L20) Spires, teleportation, prepared, circle, inside, minute • stop\_timer "gfay2min" • set\_timer "gfay1min", 60 \* 1000 |
| event\_timer · 22 | e.timer == "gfay1min" | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/A_Mystic_Voice.lua#L24) Luclin, Spires, active, become, circle, inside, person • stop\_timer "gfay1min" • set\_global "nexus\_gfaydark", "1", 3, "S60" • set\_timer "gfay15min", 10 \* 60 \* 1000 |

## I02325

**Aliafya Mistrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua)

NPC candidates 54072

**Inputs** · hail / druid of tunare / ready to begin / magical components / boot / bracer / cap / glove / legging / sleeve / tunic / ready to complete the test of loyalty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L9) \[druid of Tunare\] · Pleased, Aliafya, Mistrunner, Preserver, Nature, Tunare, resided, servant, druids, mentor, myself · variable |
| event\_say · 10 | e.message:findi("druid of tunare") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L11) \[ready to begin your training\] · However, Leafrunners, Assembly, Kit, exercises, complete, training, valuable, amongst · variable |
| event\_say · 12 | e.message:findi("ready to begin") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L14) \[magical components\] · Leafrunners, Assembly, Kit, Leather, Armor, components, materials, crafting, together, correct · variable • SummonItem Leafrunners Assembly Kit #17366 |
| event\_say · 15 | e.message:findi("magical components") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L16) \[want / Caps / Bracers / Sleeves / Boots / Leggings / Gloves / Tunics\] · Leafrunners, Caps, Bracers, Sleeves, Boots, Leggings, Gloves, Tunics, components, creatures, deadliest, merchants, creating · request, standing |
| event\_say · 17 | e.message:findi("boot") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L19) 3, Woven, Spider, Silks, 1, Burned, Lightstone, Water, Flask, Boots, Leafrunner, assembly, material, combine • SummonItem Pattern for Wood Elven Boots #38742 |
| event\_say · 20 | e.message:findi("bracer") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L22) 1, Woven, Spider, Silks, Wasp, Wing, Coyote, Skull, White, Wine, Bracer, Leafrunner, assembly, material • SummonItem Pattern for Wood Elven Wristguards #38739 |
| event\_say · 23 | e.message:findi("cap") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L25) 2, Woven, Spider, Silks, 1, Spiderling, Legs, Fairy, Dust, Fishing, Bait, Cap, Leafrunner, assembly • SummonItem Pattern for Wood Elven Helms #38743 |
| event\_say · 26 | e.message:findi("glove") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L28) 3, Woven, Spider, Silks, 1, Orc, Tibia, Pelvis, Bone, Crushbone, Belt, Gloves, Leafrunner, assembly • SummonItem Pattern for Wood Elven Gloves #38741 |
| event\_say · 29 | e.message:findi("legging") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L31) 4, Woven, Spider, Silks, 1, Orc, Finger, Bones, Foot, Small, Lantern, Leggings, Leafrunner, assembly • SummonItem Pattern for Wood Elven Leggings #38745 |
| event\_say · 32 | e.message:findi("sleeve") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L34) 2, Woven, Spider, Silks, Pixie, Wings, 1, Torch, Sleeves, Leafrunner, assembly, material, combine, created • SummonItem Pattern for Wood Elven Sleeves #38740 |
| event\_say · 35 | e.message:findi("tunic") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L37) \[ready to complete the test of loyalty\] · 5, Woven, Spider, Silks, 1, Pristine, Forest, Drakeling, Scale, Golden, Bandit, Tooth, Orc, Ribcage · request • SummonItem Pattern for Wood Elven Tunics #38744 |
| event\_say · 38 | e.message:findi("ready to complete the test of loyalty") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L39) Clan, Crushbone, 2, Battle, Beads, full-scale, stronghold, bretheren, carrying, detailed · request, gratitude, standing, conflict |
| event\_trade · 45 | Crushbone Battle Beads #27537 + Crushbone Battle Beads #27537 + Crushbone Battle Plans #27538 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Aliafya_Mistrunner.lua#L47) Scimitar, Kiliak, Tunare, dedication, tacticians, important, counted, mission · request • SummonItem Scimitar of the Leafrunner #27531 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02326

**Artisan Calian Silverlake** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Calian_Silverlake.lua)

**Inputs** · hail / armor / designs / materials / runes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Calian_Silverlake.lua#L11) \[armor\] · Artisan, Calian, Silverlake, Tunare, blessings, history, lessons, natural, create · question · variable |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("armor") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Calian_Silverlake.lua#L13) \[designs / runes\] · Artisan, Calian, Silverlake, Armor, discovered, interested, anything, crafting, recently |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("designs") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Calian_Silverlake.lua#L15) \[materials\] · Artisan, Calian, Silverlake, materials, designs, suppose, create, though · request |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("materials") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Calian_Silverlake.lua#L17) Artisan, Calian, Silverlake, Estate, Unrest, Crushbone, complete, darkbone, rotting, battle, create |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("runes") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Calian_Silverlake.lua#L19) Artisan, Calian, Silverlake, Though, During, instructions, complicated, consistency, impressions, inspiration · request, directions |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Calian_Silverlake.lua#L23) Artisan, Calian, Silverlake, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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
| event\_trade · 109>111 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5785,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Wood Elven Culture #38413 |
| event\_trade · 109>114 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5788,4) and Revered Impression Book #34998 | QuestReward Revered Book of Wood Elven Culture #38414 |
| event\_trade · 109>117 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Wood Elven Culture #38415 |
| event\_trade · 109>120 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Wood Elven Culture #38416 |
| event\_trade · 109>124 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Wood Elven Culture #35741 |
| event\_trade · 109>127 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Wood Elven Culture #35742 |
| event\_trade · 109>130 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49960 |
| event\_trade · 109>133 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123412 |
| event\_trade · 109>136 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112546 |
| event\_trade · 109>139 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134595 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02327

**Artisan Nala Goldenthorn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Nala_Goldenthorn.lua)

**Inputs** · hail / armor / interested / methods

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Nala_Goldenthorn.lua#L11) \[armor\] · Artisan, Nala, Goldenthorn, Helfgfay, Calian, wonderful, amazing, designs, working, friend · greeting |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("armor") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Nala_Goldenthorn.lua#L13) \[methods / interested\] · Artisan, Nala, Goldenthorn, comfortable, completely, interested, improving, processes |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("interested") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Nala_Goldenthorn.lua#L15) Artisan, Nala, Goldenthorn, Estate, Unrest, Crushbone, complete, darkbone, rotting, battle, create |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("methods") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Nala_Goldenthorn.lua#L17) Artisan, Nala, Goldenthorn, Though, During, effectiveness, instructions, surroundings, consistency, impressions · request, directions |
| event\_say · 20 | otherwise | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Artisan_Nala_Goldenthorn.lua#L21) Artisan, Nala, Goldenthorn, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
| event\_task\_accepted · 80 | e.task\_id == 5784 or e.task\_id == 5785 or e.task\_id == 5786 | SummonItem Blessed Impression Book #34997 |
| event\_task\_accepted · 82 | e.task\_id == 5787 or e.task\_id == 5788 or e.task\_id == 5789 | SummonItem Revered Impression Book #34998 |
| event\_task\_accepted · 84 | e.task\_id == 5790 | SummonItem Sacred Impression Book #34999 |
| event\_task\_accepted · 86 | e.task\_id == 5791 | SummonItem Eminent Impression Book #35000 |
| event\_task\_accepted · 89 | e.task\_id == 5792 | SummonItem Exalted Impression Book #35017 |
| event\_task\_accepted · 91 | e.task\_id == 5793 | SummonItem Sublime Impression Book #35018 |
| event\_task\_accepted · 93 | e.task\_id == 6955 | SummonItem ? #88388 |
| event\_task\_accepted · 95 | e.task\_id == 7070 | SummonItem Illustrious Impression Book #17835 |
| event\_task\_accepted · 97 | e.task\_id == 7071 | SummonItem ? #54449 |
| event\_task\_accepted · 99 | e.task\_id == 7078 | SummonItem ? #55727 |
| event\_trade · 107>109 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5785,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Half Elven Culture #38433 |
| event\_trade · 107>112 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5788,4) and Revered Impression Book #34998 | QuestReward Revered Book of Half Elven Culture #38434 |
| event\_trade · 107>115 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Half Elven Culture #38435 |
| event\_trade · 107>118 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Half Elven Culture #38436 |
| event\_trade · 107>122 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Half Elven Culture #35749 |
| event\_trade · 107>125 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Half Elven Culture #35750 |
| event\_trade · 107>128 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49964 |
| event\_trade · 107>131 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123416 |
| event\_trade · 107>134 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112550 |
| event\_trade · 107>137 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134599 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02328

**Bidl Frugrin** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Bidl_Frugrin.lua)

NPC candidates 54302

**Inputs** · hail / lens

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Bidl_Frugrin.lua#L7) Kelethin, sweet, women, wine · directions, greeting, question |
| event\_say · 8 | e.message:findi("lens") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Bidl_Frugrin.lua#L9) elsewhere, better, forgot • SummonItem Telescope Lens #13276 |

## I02329

**Bilrio Surecut** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Bilrio_Surecut.lua)

NPC candidates 54104

**Inputs** · hail / unusual weapons / brazen brass kilij / legend of husam / evil spell / craft the kilij

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Bilrio_Surecut.lua#L7) \[unusual weapons\] · Still, traveled, unusual, weapons, eluded, finest · directions, greeting |
| event\_say · 8 | e.message:findi("unusual weapons") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Bilrio_Surecut.lua#L9) \[brazen brass kilij\] · Unusual, weapons, brazen, sought, brass, kilij · question |
| event\_say · 10 | e.message:findi("brazen brass kilij") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Bilrio_Surecut.lua#L11) \[legend of Husam / craft the kilij\] · Husam, knowledge, legendary, ancients, designed, searched |
| event\_say · 12 | e.message:findi("legend of husam") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Bilrio_Surecut.lua#L13) \[evil spell\] · Legend, Dimetreas, Byzola, unstoppable, siblings, assault, paladin, forged · hunt |
| event\_say · 14 | e.message:findi("evil spell") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Bilrio_Surecut.lua#L15) Dimetreas, Plane, Man, Husam, enchantment, minstrels, shattered, defeated, warriors |
| event\_say · 16 | e.message:findi("craft the kilij") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Bilrio_Surecut.lua#L17) adventures, enchanted, enchanter, entirely, provide · trade |
| event\_trade · 23 | Kilij Plans #12206 + Enchanted Gold Bar #16506 + Enchanted Gold Bar #16506 + Enchanted Gold Bar #16506 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Bilrio_Surecut.lua#L24) Wield, succeeded, proudly, kilij, quest • AddEXP 1500 • SummonItem Brazen Brass Kilij #5366 • Faction Emerald Warriors #326 30 • Faction Faydarks Champions #246 30 • Faction Anti-mage #5001 30 • Faction Kelethin Merchants #276 30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02330

**Captain Silverwind** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Captain_Silverwind.lua)

NPC candidates 54110

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Captain_Silverwind.lua#L6) Royal, Order, Koada, Vie, Felwithe, defenders, koada'vie, protect, lands · greeting · variable |

## I02331

**Devin Ashwood** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Devin_Ashwood.lua)

NPC candidates 54085

**Inputs** · hail / marry / ganelorn oast / call upon the flames / i want to learn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Devin_Ashwood.lua#L7) Devin, Ashwood, Pleased, acquaintance · variable |
| event\_say · 8 | e.message:findi("marry") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Devin_Ashwood.lua#L9) Bah, Norrath, Between, protecting, forester, greatest, poachers, training · question • [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Devin_Ashwood.lua#L10) Lily, Ashwood, sulks |
| event\_say · 11 | e.message:findi("ganelorn oast") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Devin_Ashwood.lua#L12) \[call upon the flames\] · Ganelorn, Oast, single-handedly, apprentice, endangered, extinction, credited · request |
| event\_say · 13 | e.message:findi("call upon the flames") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Devin_Ashwood.lua#L14) Aye, Ganelorn, abilities, fireball, forester, powerful, ranger's |
| event\_say · 15 | e.message:findi("i want to learn") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Devin_Ashwood.lua#L16) Karanas, Even, individual, currently, believe, eastern, poacher • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Devin_Ashwood.lua#L17) letter, ranger, since, trust · request, standing, question |

## I02332

**Dill Fireshine** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Dill_Fireshine.lua)

NPC candidates 54109

**Inputs** · hail / blue meanies / orc saboteurs / hunt the orc pawns / crushbone allies / intercept the crushbone runners

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Dill_Fireshine.lua#L8) \[blue meanies\] · Faydark's, Champions, Faydarks, Kelethin, treetops, yourself, meanies, rangers, skilled · greeting |
| event\_say · 9 | e.message:findi("blue meanies") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Dill_Fireshine.lua#L10) \[orc saboteurs\] · Crushbone, Emerald, Warriors, increased, saboteurs, against, appears, charged · directions |
| event\_say · 11 | e.message:findi("orc saboteurs") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Dill_Fireshine.lua#L12) \[hunt the orc pawns\] · Kelethin, currently, efforts, rangers, support, talents · hunt, directions |
| event\_say · 13 | e.message:findi("hunt the orc pawns") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Dill_Fireshine.lua#L14) Within, hatchetmen, sometimes, hatchets, forest, return · request, directions, gratitude |
| event\_say · 15 | e.message:findi("crushbone allies") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Dill_Fireshine.lua#L16) \[intercept the Crushbone runners\] · Teir, Dal, Crushbone, themselves, intercept, presence, teir'dal, reports · directions |
| event\_say · 17 | e.message:findi("intercept the crushbone runners") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Dill_Fireshine.lua#L18) Butcherblocks, returned, finding, greater, pouches, runners · directions, trade |
| event\_trade · 24 | Orc Hatchet #12108 + Orc Hatchet #12108 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Dill_Fireshine.lua#L25) \[Crushbone allies\] · Fantastic, Fier, Dal, Crushbone, fier'dal, actions, respect, allies, bounty · request • SummonItem pool Tarnished Scimitar #5047 \| Tarnished Bastard Sword #5048 \| Cast-Iron Rapier #7032 \| Rusty Short Sword #5013 \| Rusty Spear #7009 \| Rusty Two Handed Sword #5023 • GiveCash eq.ChooseRandom(0, 1, 2, 3, 4, 5, 6, 7, 8, 9), eq.ChooseRandom(1, 2), 0, 0 • Faction Faydarks Champions #246 3 • Faction King Tearis Thex #279 3 • Faction Clerics of Tunare #226 3 • Faction Soldiers of Tunare #310 3 • Faction Crushbone Orcs #234 -6 |
| event\_trade · 33 | Orc Hatchet #12108 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Dill_Fireshine.lua#L34) hatchets, receive, expect • SummonItem Orc Hatchet #12108 |
| event\_trade · 36 | Sealed Letter #18840 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Dill_Fireshine.lua#L37) adventurers, experienced, strengthen, alliance, yourself · request, gratitude • GiveCash 0, 15, 0, 1 • Faction Faydarks Champions #246 3 • Faction King Tearis Thex #279 3 • Faction Clerics of Tunare #226 3 • Faction Soldiers of Tunare #310 3 • Faction Crushbone Orcs #234 -6 |
| event\_trade · 44 | Runner Pouch #13226 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Dill_Fireshine.lua#L45) Remember, Neriak, Crushbone, correspondence, ambassador, between, notes, best · request, directions • SummonItem pool Longbow #8003 \| Rusty Short Sword #5013 \| Rusty Spear #7009 \| Rusty Two Handed Sword #5023 \| Tarnished Bastard Sword #5048 • Faction Faydarks Champions #246 3 • Faction King Tearis Thex #279 3 • Faction Clerics of Tunare #226 3 • Faction Soldiers of Tunare #310 3 • Faction Crushbone Orcs #234 -6 |
| event\_trade · 44>47 | Runner Pouch #13226 → eq.ChooseRandom(1, 2) == 1 | GiveCash 12, 0, 0, 0 |
| event\_trade · 44>49 | Runner Pouch #13226 → otherwise | GiveCash 9, 4, 4, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02333

**Enyaanuia Windancer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua)

NPC candidates 54182

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Enyaanuia_Windancer.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02334

**Expin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Expin.lua)

NPC candidates 54030

**Inputs** · hail / new scout of kelethin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Expin.lua#L8) \[new scout of Kelethin\] · Kelethin, Most, Fier, Dal, fier'dal, recruits, choose, dearly, friend · question |
| event\_say · 9 | e.message:findi("new scout of kelethin") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Expin.lua#L10) troublesome, tricksters, important, combined, cleanse · request • SummonItem Empty Pouch #17957 |
| event\_trade · 17 | Pouch of Pixie Dust #12109 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Expin.lua#L18) satisfied, certain, earned, reward, scout · gratitude • SummonItem Patchwork Tunic #2104 • GiveCash 3, 6, 0, 0 • Faction Tunare's Scouts #316 10 • AddEXP 800 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02335

**Faelin Bloodbriar** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Faelin_Bloodbriar.lua)

NPC candidates 54237

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 11 | e.timer == "depop" | stop\_timer "depop" • depop\_with\_timer |
| event\_trade · 19 | Worn Note #20472 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Faelin_Bloodbriar.lua#L20) Bad, Innoruuk's, Giz, Tin, Kithicor, Don't, Telin, investigate, carefully, commonly, favorite, herself · request, directions, standing, question • SummonItem Faelin\`s Ring #20446 • stop\_timer "depop" • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02336

**Faerik Windrunner** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Faerik_Windrunner.lua)

Empty file. No dialogue inferred.

## I02322

**Feyana Lightwing** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/%2523Feyana_Lightwing.lua)

NPC candidates 54308

**Inputs** · hail \| Enchanter / crystal / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") and player:Class()=="Enchanter" | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/%2523Feyana_Lightwing.lua#L5) seeking, reason, often, speak, kind · directions, greeting |
| event\_say · 6 | e.message:findi("crystal") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/%2523Feyana_Lightwing.lua#L7) crystal's, existence, repairing, assume, reason |
| event\_say · 8 | e.message:findi("favor") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/%2523Feyana_Lightwing.lua#L9) Dryad, Firwyn, Travel, Jaggedpine, Forest, Chef, Brargus, beautiful, culprit's, conflict, fragment, necklace · request, directions |
| event\_trade · 15 | ? #57917 and player:HasItem(52952) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(119184) | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/%2523Feyana_Lightwing.lua#L16) Even, remembered, lovelier · gratitude • AddEXP 10000 • SummonItem ? #52958 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02337

**Gallin Woodwind** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Gallin_Woodwind.lua)

NPC candidates 54106

**Inputs** · hail / hunt for meat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Gallin_Woodwind.lua#L8) \[hunt for meat\] · Gallin, Woodwind, Emerald, Warriors, Fier, Dal, Kelethin's, nourished, citizens, fier'dal, requires, charge · hunt, greeting |
| event\_say · 9 | e.message:findi("hunt for meat") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Gallin_Woodwind.lua#L10) Fill, piercing, warriors, combine, hunting, reward · request, directions, gratitude • SummonItem Pack for Shark #17953 |
| event\_trade · 17 | Pack of Meat #12121 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Gallin_Woodwind.lua#L18) Kelethin, appreciates, nourishing, strength, warriors, sharks • SummonItem Cast-Iron Rapier #7032 • Faction Emerald Warriors #326 10 • Faction Indigo Brotherhood #270 -10 • Faction Merchants of Felwithe #325 10 • Faction Kelethin Merchants #276 10 • AddEXP 150 • GiveCash 23, 0, 7, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02338

**Geeda** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Geeda.lua)

NPC candidates 54090

**Inputs** · hail / crushbone citadel / will assist the scouts / i have contributed to the scouts' cause

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Geeda.lua#L7) Faydarks, Tunare, Crushbone, Citadel, unfortunate, blessed, chosen, invade, lovely · question |
| event\_say · 8 | e.message:findi("crushbone citadel") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Geeda.lua#L9) Within, Greater, Faydarks, Crushbone, Citadel, High, Elder, Kelethin, Hmmm, instructed, increased, movements, entrance, assist · question |
| event\_say · 10 | e.message:findi("will assist the scouts") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Geeda.lua#L11) Scouts, Tunare, Easy, contributed, operation, standing, scouts', reward · gratitude, standing, question |
| event\_say · 12 | e.message:findi("i have contributed to the scouts' cause") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Geeda.lua#L13) Venture, Crushbone, Kelynn, information, opening, appear, posing, return · request, directions, trade • SummonItem Useless Token #12184 |
| event\_trade · 20 | Crushbone Information #12183 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Geeda.lua#L21) Fine, Scout, Cape, Kelethin, grateful, serve, work · request • SummonItem Scouts Cape #2914 • Faction Tunare's Scouts #316 10 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02339

**Guard Crystalwind** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Guard_Crystalwind.lua)

NPC candidates 54094

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Guard_Crystalwind.lua#L8) Time · conflict · variable |

## I02340

**Guard Fayfear** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Guard_Fayfear.lua)

NPC candidates 54096

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Guard_Fayfear.lua#L4) Time · conflict · variable |

## I02341

**Guard Highmoon** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Guard_Highmoon.lua)

NPC candidates 54095

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Guard_Highmoon.lua#L4) Time · conflict · variable |

## I02342

**Guard Orcflayer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Guard_Orcflayer.lua)

Empty file. No dialogue inferred.

## I02343

**Heartwood Master** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Heartwood_Master.lua)

NPC candidates 54087

**Inputs** · hail / errands \| short sword \| long sword \| broad sword \| bastard sword

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 13 | player:HasItem(18786) | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Heartwood_Master.lua#L14) Kelethin, Heartwood, Master, Read, Faydark, peacefulness, inventory, peaceful, training, yourself |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Heartwood_Master.lua#L20) \[errands\] · Soldiers, Tunare, Faydark, Through, assistance, protectors, grateful, against, despoil · hunt, greeting |
| event\_say · 21 | e.message:findi("errands") or e.message:findi("short sword") or e.message:findi("long sword") or e.message:findi("broad sword") or e.message:findi("bastard sword") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Heartwood_Master.lua#L22) Mother, Prove, Tunare, Soldiers, Heartwood, forbidden, bringing, devotion, reforged, scimitar · hunt, gratitude |
| event\_trade · 28 | Tattered Note #18786 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Heartwood_Master.lua#L29) Soldiers, Tunare, Faydark, protectors, joining, started, welcome, always · gratitude, greeting • SummonItem Green and Tan Tunic\* #13537 • AddEXP 100 • Faction Soldiers of Tunare #310 100 • Faction King Tearis Thex #279 15 • Faction Faydarks Champions #246 15 |
| event\_trade · 36 | Rusty Short Sword #5013 + Rusty Broad Sword #5016 + Rusty Long Sword #5019 + Rusty Bastard Sword #5022 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Heartwood_Master.lua#L37) Tunare, blessing, child, done • SummonItem pool Tarnished Scimitar #5047 \| Worn Great Staff #6012 • AddEXP 250 • Faction Soldiers of Tunare #310 1 • Faction King Tearis Thex #279 1 • Faction Faydarks Champions #246 1 • GiveCash 0, 0, 6, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02344

**Idia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Idia.lua)

NPC candidates 54180

**Inputs** · hail / interested / mail \| deliver \| interested \| freeport / agents / deliver \| freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Idia.lua#L7) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Idia.lua#L9) \[deliver / Freeport\] · Freeport, messages, deliver, needs, mail · request, directions, question |
| event\_say · 10 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("freeport") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Idia.lua#L11) \[agents / interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 12 | e.message:findi("agents") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Idia.lua#L13) Lyra, Lyrestringer, Tacar, Tissleplay, Kilam, Oresinger, Siltria, Marwind, Jakum, Webdancer, report |
| event\_say · 14 | e.message:findi("deliver") or e.message:findi("freeport") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Idia.lua#L15) Ton, Twostring, compensate, trouble, guild, pouch, bard · request, directions • SummonItem Pouch of Mail (Freeport) #18166 |
| event\_trade · 22 | Pouch of Mail (Kelethin) #18167 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Idia.lua#L23) interested, noteworthy, troubles, service, done · request, trade • GiveCash 0, 0, eq.ChooseRandom(8, 9, 10, 11, 12), 0 • AddEXP 1550 • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02345

**Innkeep Anisyla** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Innkeep_Anisyla.lua)

NPC candidates 54145

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Innkeep_Anisyla.lua#L6) selection, welcome, browse, things, goods · greeting, question · variable |

## I02346

**Innkeep Larya** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Innkeep_Larya.lua)

NPC candidates 54147

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Innkeep_Larya.lua#L6) selection, welcome, browse, things, goods · greeting, question · variable |

## I02347

**Innkeep Linen** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Innkeep_Linen.lua)

NPC candidates 54148

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Innkeep_Linen.lua#L6) selection, welcome, browse, things, goods · greeting, question · variable |

## I02348

**Innkeep Wuleran** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Innkeep_Wuleran.lua)

NPC candidates 54146

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Innkeep_Wuleran.lua#L6) selection, welcome, browse, things, goods · greeting, question · variable |

## I02349

**Jakum Webdancer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Jakum_Webdancer.lua)

NPC candidates 54181

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reward\_mail · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Jakum_Webdancer.lua#L6) Incoming, troubles, gold, mail · request, trade |
| reward\_mail · - | — | GiveCash 0, 0, gold, 0 |
| reward\_mail · - | — | AddEXP 1550 |
| reward\_mail · - | — | Faction League of Antonican Bards #284 5 |
| reward\_mail · - | — | Faction Knights of Truth #281 1 |
| reward\_mail · - | — | Faction Guards of Qeynos #262 1 |
| reward\_mail · - | — | Faction Ring of Scale #304 -1 |
| reward\_mail · - | — | Faction Mayong Mistmoore #285 -1 |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Jakum_Webdancer.lua#L18) League, Antonican, Bards, Idia, delivering, interested, helping, mail, talk · greeting · variable |
| event\_trade · 24 | Bardic Letter (Kelethin) #18161 | reward\_mail reward\_mail e, math.random(11) |
| event\_trade · 26 | Bardic Letter (Kelethin) #18162 | reward\_mail reward\_mail e, 8 |
| event\_trade · 28 | Bardic Letter (Kelethin) #18160 or Bardic Letter (Kelethin) #18163 | reward\_mail reward\_mail e, eq.ChooseRandom(6, 7, 8, 9) |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02350

**Josylyn Greenblade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua)

NPC candidates 54127

**Inputs** · hail / suit of armor / task / threats / arboreans / gauntlets / boots / bracer / helm / greaves / vambraces / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua#L9) \[threats / suit of armor\] · Fier, Dal, Emerald, Warriors, Kelethin, physically, fighting, mentally, prepared, acquire · greeting · variable |
| event\_say · 10 | e.message:findi("suit of armor") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua#L11) \[task / Emerald Novice Gauntlets / Emerald Novice Boots / Emerald Novice Bracer / Emerald Novice Helm / Emerald Novice Greaves / Emerald Novice Vambraces / Emerald Novice Breastplate\] · Mail, Assembly, Kit, Emerald, Novice, Armor, Gauntlets, Boots, Bracer, Helm, Greaves, Vambraces, Breastplate, depending · request, directions, question • SummonItem Mail Assembly Kit #17124 |
| event\_say · 13 | e.message:findi("task") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua#L14) Although, Kelethin, Faydark, Crushbone, Orcs, Young, Emerald, Warriors, construction, protection, weaknesses, arsonists, stationed · request, hunt |
| event\_say · 15 | e.message:findi("threats") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua#L16) \[Arboreans\] · Tunares, Faydarks, Clan, Crushbone, Arboreans, mischievous, perpetually, centuries, territory, children · directions |
| event\_say · 17 | e.message:findi("arboreans") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua#L18) Arboreans, Old, Faydwere, Eldarr, Forest, Tunaria, Heartwood, Master, intelligence, multiplying, destroying, plant-folk, centuries |
| event\_say · 19 | e.message:findi("gauntlets") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua#L20) Water, Flask, Gauntlet, Mold, Crude, Bronze, Gauntlets, Ruined, Forest, Drakeling, Scales, Arborean, Sprout, Twigs • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 22 | e.message:findi("boots") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua#L23) Water, Flask, Boot, Mold, Crude, Bronze, Boots, Ruined, Forest, Drakeling, Scales, Arborean, Sprout, Roots • SummonItem Crude Boot Mold #19634 |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua#L26) Water, Flask, Crude, Bracer, Mold, Bronze, Ruined, Forest, Drakeling, Scales, Arborean, Sprout, Bark, Mail • SummonItem Crude Bracer Mold #19632 |
| event\_say · 28 | e.message:findi("helm") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua#L29) Water, Flask, Crude, Helm, Mold, Bronze, Ruined, Forest, Drakeling, Scales, Arborean, Sapling, Bark, Mail • SummonItem Crude Helm Mold #19631 |
| event\_say · 31 | e.message:findi("greaves") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua#L32) Water, Flask, Crude, Greaves, Mold, Bronze, Forest, Drakeling, Scales, Arborean, Sapling, Barks, Mail, Assembly • SummonItem Crude Greaves Mold #19636 |
| event\_say · 34 | e.message:findi("vambraces") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua#L35) Water, Flask, Crude, Vambrace, Mold, Bronze, Vambraces, Forest, Drakeling, Scales, Arborean, Sapling, Barks, Mail • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 37 | e.message:findi("breastplate") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Josylyn_Greenblade.lua#L38) Water, Flask, Crude, Breastplate, Mold, Bronze, Pristine, Forest, Drakeling, Scales, Mature, Arborean, Barks, Mail • SummonItem Crude Breastplate Mold #19637 |
| event\_trade · 45 | Orcish Arsons Torch #20281 | SummonItem Dull Emerald Novice Sword #20294 • AddEXP 200 |
| event\_trade · 48 | Sharp Emerald Novice Sword #20298 + Arborean Amber #20274 + Pristine Forest Drakeling Scales #20271 | SummonItem Emerald Novice Long Sword #20331 • AddEXP 300 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02351

**Laren** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Laren.lua)

NPC candidates 54089

**Inputs** · hail / scout blade \| scouts blade / avenge the craftsman

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Laren.lua#L7) Laren, Scouts, Tunare, welcome, friend, seek · directions, greeting, question |
| event\_say · 8 | e.message:findi("scout blade") or e.message:findi("scouts blade") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Laren.lua#L9) \[avenge the craftsman\] · Kelethin, especially, craftsman, created, creator, avenge · hunt, standing, conflict |
| event\_say · 10 | e.message:findi("avenge the craftsman") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Laren.lua#L11) Antonica, Seek, Serpent's, Spine, Highkeep, Search, Fenn, Kaedrick, whereabouts, merchants, journey, called, castle · request, directions · variable • SummonItem Useless Token #12185 |
| event\_trade · 18 | Half Elf Head #12186 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Laren.lua#L19) \[scout silvermesh leggings\] · Scout, Tunare, Remember, Kelethin, Next, Master, Tylfon, silvermesh, leggings, yourself, defense, allies · directions, standing • Faction Tunare's Scouts #316 10 • AddEXP 20000 • SummonItem Scouts Blade #7321 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02352

**Lieutenant Leafstalker** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Lieutenant_Leafstalker.lua)

NPC candidates 54111, 54211

**Inputs** · hail / quiver of kithicor / the arrows / wiltin windwalker

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Lieutenant_Leafstalker.lua#L3) Respect, Kelethin, territory, fruitful, laws, life, live · greeting |
| event\_say · 4 | e.message:findi("quiver of kithicor") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Lieutenant_Leafstalker.lua#L5) \[all of the arrows / Wiltin Windwalker\] · Ummm, Wiltin, Windwalker, Kelethin, Whew, outcasts, brownie, arrows, forest, itself · directions |
| event\_say · 6 | e.message:findi("the arrows") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Lieutenant_Leafstalker.lua#L7) acknowledgment, recognition, fortitude, gallantry, defiance |
| event\_say · 8 | e.message:findi("wiltin windwalker") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Lieutenant_Leafstalker.lua#L9) Wiltin, Windwalker, Traitor, Kelethin, Pirates, Gunthak, Royal, Navy, Anon, Ocean, Tears, ak'anon, another, gnomes |

## I02353

**Lily Ashwood** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Lily_Ashwood.lua)

NPC candidates 54086

**Inputs** · hail / i am a ranger / i will take him the letter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Lily_Ashwood.lua#L6) wouldn't, chance, happen, ranger · greeting, question · variable |
| event\_say · 7 | e.message:findi("i am a ranger") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Lily_Ashwood.lua#L8) Especially, Ganelorn, Oast, handsome, dreamy, ranger, strong, marry |
| event\_say · 9>10 | e.message:findi("i will take him the letter") → player.ClassName == "Ranger" and player.Level \>= 50 | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Lily_Ashwood.lua#L11) sweetly, smiles, sooo · gratitude • SummonItem Love Letter (Sealed) #20876 |
| event\_say · 9>13 | e.message:findi("i will take him the letter") → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Lily_Ashwood.lua#L14) sorry, trust, task · standing |

## I02354

**Linadian** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Linadian.lua)

NPC candidates 54050

**Inputs** · hail / banded orc vests

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Linadian.lua#L10) \[banded orc vests\] · Tunare, practicing, merchants, tailoring, compete, finally · request, greeting |
| event\_say · 11>12 | e.message:findi("banded orc vests") → fac \< 6 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Linadian.lua#L13) Glad, Deathfist, Clan, Crushbone, legionnaire, interested, protection, materials, repelling · trade |
| event\_say · 11>14 | e.message:findi("banded orc vests") → otherwise | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Linadian.lua#L15) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · 22 | Deathfist Shoulderpads #13917 + Deathfist Shoulderpads #13917 + Deathfist Slashed Belt #13916 + gold 10 or Crushbone Shoulderpads #13319 + Crushbone Shoulderpads #13319 + Crushbone Belt #13318 + gold 10 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Linadian.lua#L24) Grand, Hold, merchants, business, stench, vests, nose · trade • SummonItem Banded Orc Vest #12187 • AddEXP 100 • Faction Anti-mage #5001 1 • Faction Kelethin Merchants #276 5 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02355

**Maesyn Trueshot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Maesyn_Trueshot.lua)

NPC candidates 54088

**Inputs** · hail / trueshot longbows / gather materials / correct components / next incarnation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 13 | player:HasItem(18785) | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Maesyn_Trueshot.lua#L14) Maesyn, Trueshot, Kelethin, Ranger, inventory, training, yourself, amongst, recruit · greeting |
| event\_say · 21 | e.message:findi("hail") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Maesyn_Trueshot.lua#L22) \[Trueshot longbows\] · Kelethin, Maesyn, Trueshot, Faydark's, Champions, Norrath, conditions, regardless, commander, distance, longbows · greeting · variable |
| event\_say · 23 | e.message:findi("trueshot longbows") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Maesyn_Trueshot.lua#L24) \[gather materials\] · Trueshot, Longbow, Eldin, materials, accurate, ranger's, recruits, created · request |
| event\_say · 25>26 | e.message:findi("gather materials") → fac \< 4 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Maesyn_Trueshot.lua#L27) Kaladim, Trantor, Everhot, Freeport, Jyle, Windshot, Search, Steamfont, Combine, spiderlings, destroying, permission, spiderling, collect · request, directions • SummonItem Material Pack #17951 |
| event\_say · 25>29 | e.message:findi("gather materials") → otherwise | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Maesyn_Trueshot.lua#L30) Faydark's, Champions, trust, call, earn · standing |
| event\_say · 32 | e.message:findi("correct components") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Maesyn_Trueshot.lua#L33) Treant, Bow, Staff, Planing, Tool, Micro, Servo, Dwarven, Wire, Fletching, Kit, Master, Fletcher, Luck |
| event\_say · 34 | e.message:findi("next incarnation") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Maesyn_Trueshot.lua#L35) \[where the enchanted bows\] · Trueshot, Longbow, Koada, Dal, enchanters, enchanted, koada'dal, answer, bows |
| event\_trade · 41 | Pack of Materials #12112 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Maesyn_Trueshot.lua#L42) \[next incarnation / correct components\] · Trueshot, incarnation, unfortunate, components, fletching, materials · question • GiveCash 0, 0, 6, 0 • SummonItem Treant Bow Staff #8091 • Faction Faydarks Champions #246 10 • Faction King Tearis Thex #279 10 • Faction Clerics of Tunare #226 10 • Faction Soldiers of Tunare #310 10 • Faction Crushbone Orcs #234 -10 • AddEXP 1000 |
| event\_trade · 52 | Tattered Note #18785 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Maesyn_Trueshot.lua#L53) Maesyn, Trueshot, Faydark's, Champions, elements, protect, welcome, leader, it'll · greeting · variable • SummonItem Dirty Green Tunic\* #13536 • AddEXP 100 • Faction Faydarks Champions #246 100 • Faction King Tearis Thex #279 25 • Faction Clerics of Tunare #226 25 • Faction Soldiers of Tunare #310 25 • Faction Crushbone Orcs #234 -25 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02356

**Mazziana Ridgerunner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Mazziana_Ridgerunner.lua)

NPC candidates 54303

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Mazziana_Ridgerunner.lua#L7) greeting · variable |
| event\_trade · 13 | Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 or Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 or Orc Scalp #13791 + Orc Scalp #13791 or Orc Scalp #13791 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Mazziana_Ridgerunner.lua#L17) work · gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02357

**Merchant Iludarae** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Merchant_Iludarae.lua)

NPC candidates 54159

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Faded Wedding Cloth #18904 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Merchant_Iludarae.lua#L8) gratitude, captured, filthy, saving, sister · request • AddEXP 30000 • SummonItem pool Leather Boots #2012 \| Leather Tunic #2004 \| Leather Cloak #2006 \| Leather Shoulderpads #2005 \| Leather Leggings #2011 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02358

**Merchant Nildar** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Merchant_Nildar.lua)

NPC candidates 54166

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Tattered Cloth Note #18903 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Merchant_Nildar.lua#L8) brother, deepest, thanks, lives, news · request, gratitude, question • AddEXP 30000 • SummonItem pool Leather Belt #2007 \| Leather Tunic #2004 \| Leather Cloak #2006 \| Leather Gloves #2010 \| Leather Leggings #2011 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02359

**Merchant Tenra** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Merchant_Tenra.lua)

NPC candidates 54172

**Inputs** · hail / young researcher

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>4>5 | player:Class() == "Ranger" → qglobals\["ranger\_epic15\_pre"\] == "9" → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Merchant_Tenra.lua#L6) \[young researcher\] · She's, researcher, shopping, traveler, younger, bother · greeting, question · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Merchant_Tenra.lua#L6) researcher, young |
| event\_say · 2>4>7 | player:Class() == "Ranger" → qglobals\["ranger\_epic15\_pre"\] == "9" → e.message:findi("young researcher") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Merchant_Tenra.lua#L8) Mera, interesting, adventurer, receiving, received, capture |

## I02360

**Niflel Faliwae** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Niflel_Faliwae.lua)

Empty file. No dialogue inferred.

## I02373

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/player.lua)

**Inputs** · 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · - | — | set\_timer "spires", 10 \* 1000 |
| event\_enter\_zone · 8 | qglobals.Wayfarer ~= nil and level \>= 15 and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/player.lua#L9) Enyaanuia, Windancer, Trueshots, Bows, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |
| event\_timer · 15 | qglobals.nexus\_gfaydark ~= nil and qglobals.spire\_gfaydark ~= nil and qglobals.spire\_gfaydark == "1" and NPC:HasItem(19720) | set\_global "spire\_gfaydark", "0", 1, "F" • NukeItem Spire Stone #19720 |
| event\_timer · 20 | qglobals.nexus\_gfaydark ~= nil and qglobals.spire\_gfaydark ~= nil and qglobals.spire\_gfaydark == "1" and qglobals.message\_gfaydark == nil and not NPC:HasItem(19720) | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/player.lua#L21) Luclin, component, correct, travel · directions • set\_global "message\_gfaydark", "1", 1, "M20" |

## I02361

**Ran Sunfire** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Ran_Sunfire.lua)

NPC candidates 54108

**Inputs** · hail / pixie tricksters / exterminate the pixies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| do\_random\_patchwork · 7 | eq.ChooseRandom(1, 2, 3, 4, 5) == 1 | SummonItem pool Patchwork Tunic #2104 \| Patchwork Cloak #2106 \| Patchwork Sleeves #2108 \| Patchwork Pants #2111 \| Patchwork Boots #2112 \| Leather Skullcap #2001 |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Ran_Sunfire.lua#L14) \[pixie tricksters\] · Kelethin, tricksters, predators, heights, afraid, beings · greeting, standing · variable |
| event\_say · 15 | e.message:findi("pixie tricksters") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Ran_Sunfire.lua#L16) \[exterminate the pixies\] · exterminate, unfortunate, irritating, community, starting |
| event\_say · 17 | e.message:findi("exterminate the pixies") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Ran_Sunfire.lua#L18) Pixie, Dust, Careful, Search, combine, greatly, itself, strong, though · request, directions, warning, trade • SummonItem Empty Pouch #17957 |
| event\_trade · 25 | Pouch of Pixie Dust #12109 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Ran_Sunfire.lua#L26) Nothing, adventurer, equipment, forgotten, reward, useful · gratitude • do\_random\_patchwork do\_random\_patchwork e • GiveCash 6, 0, 0, 0 • Faction Faydarks Champions #246 10 • Faction King Tearis Thex #279 2 • Faction Clerics of Tunare #226 2 • Faction Soldiers of Tunare #310 2 • Faction Crushbone Orcs #234 -5 • AddEXP 800 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02362

**Regren** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Regren.lua)

NPC candidates 54093

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Regren.lua#L10) Show, Emerald, Warriors, Greater, Faydark, admiration, spiderling, succeed, welcome, battle · request, gratitude, greeting · variable |
| event\_trade · 16 | Recruitment Letter #18782 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Regren.lua#L17) Emerald, Warriors, Hmmm, Here's, Represent, training, started, welcome, guild, tunic · greeting, standing · variable • SummonItem Old Green Tunic\* #13533 • AddEXP 100 • Faction Emerald Warriors #326 100 • Faction Indigo Brotherhood #270 -15 • Faction Merchants of Felwithe #325 10 • Faction Kelethin Merchants #276 10 |
| event\_trade · 25 | emerald\_warriors\_amiable\_or\_better(e) and Bone Chips #13073 + Ruined Wolf Pelt #13782 + Spiderling Eye #13253 + Bat Fur #13069 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Regren.lua#L26) Fine, combatant, adequate, becoming, work • SummonItem pool Rusty Axe #5014 \| Rusty Flail #6015 \| Rusty Long Sword #5019 \| Rusty Mace #6011 \| Rusty Scimitar #5021 \| Rusty Shortened Spear #7010 \| Rusty Spear #7009 \| Rusty Two Handed Battle Axe #5025 \| Rusty Two Handed Hammer #6013 \| Tarnished Axe #5043 \| Tarnished Battle Axe #5046 \| Tarnished Broad Sword #5044 \| Tarnished F • Faction Emerald Warriors #326 10 • Faction Indigo Brotherhood #270 -10 • Faction Kelethin Merchants #276 10 • Faction Merchants of Felwithe #325 10 • AddEXP 500 • GiveCash 2, 2, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02363

**Samatansyn Flamecaller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua)

NPC candidates 54071

**Inputs** · hail / training exercises / ranger of tunare / coif / bracer / sleeves / boots / legplates / gauntlets / tunic / favor / retrieve the master key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L9) \[training exercises\] · Samatansyn, Flamecaller, Warder, Tunare, Guildmaster, Faydarks, Champions, exercises, pleasure, recently, teaching, training · variable |
| event\_say · 10 | e.message:findi("training exercises") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L11) \[ranger of Tunare\] · Kelethin, Trueshot, Chainmail, Tunare, participate, gathering, including, suggested, training |
| event\_say · 12 | e.message:findi("ranger of tunare") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L13) \[want / Coifs / Bracers / Sleeves / Boots / Legplates / Gauntlets / Tunics\] · Excellent, Trueshot, Assembly, Kit, Faydark, Clan, Crushbone, Chainmail, Simply, Coifs, Bracers, Sleeves, Boots, Legplates · request · variable • SummonItem Trueshot Assembly Kit #17367 |
| event\_say · 15 | e.message:findi("coif") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L16) 2, Bricks, Crude, Bronze, 1, Royal, Jelly, Spiderling, Eye, Ration, Trueshot, Coif, assembly, material • SummonItem Enchanted Coif Pattern #22671 |
| event\_say · 18 | e.message:findi("bracer") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L19) 1, Brick, Crude, Bronze, Skeleton, Tibia, Pixie, Wing, Gypsy, Wine, Trueshot, Chainmail, Bracer, assembly • SummonItem Enchanted Bracer Pattern #22672 |
| event\_say · 21 | e.message:findi("sleeves") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L22) 2, Bricks, Crude, Bronze, Giant, Wasp, Venom, Sacs, 1, Large, Widow, Abdomen, White, Wine • SummonItem Enchanted Sleeves Pattern #22673 |
| event\_say · 24 | e.message:findi("boots") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L25) 3, Bricks, Crude, Bronze, 1, Severed, Orc, Foot, 2, Spider, Legs, Trueshot, Chainmail, Boots • SummonItem Enchanted Boots Pattern #22674 |
| event\_say · 27 | e.message:findi("legplates") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L28) 4, Bricks, Crude, Bronze, 1, Orc, Fibula, Clavicle, Lightstone, Trueshot, Chainmail, Legplates, assembly, material • SummonItem Enchanted Legplates Pattern #22675 |
| event\_say · 30 | e.message:findi("gauntlets") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L31) 3, Bricks, Crude, Bronze, 1, Orc, Ulna, Tibia, 2, Finger, Bones, Trueshot, Chainmail, Gauntlets • SummonItem Enchanted Gauntlets Pattern #22676 |
| event\_say · 33 | e.message:findi("tunic") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L34) \[favor\] · 5, Bricks, Crude, Bronze, 1, Orc, Fibula, Golden, Bandit, Tooth, Pristine, Forest, Drakeling, Scale · request • SummonItem Enchanted Tunic Pattern #22677 |
| event\_say · 36 | e.message:findi("favor") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L37) \[retrieve the master key\] · Clan, Crushbone, Orc, conditions, distribute, possession, bretheren, believed · question |
| event\_say · 38 | e.message:findi("retrieve the master key") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L39) Excellent, 2, Orc, Eyes, someone, willing, afraid, master, worthy · request, directions, standing |
| event\_trade · 45 | Master Crushbone Cell Key #27539 + Orc Eye #13266 + Orc Eye #13266 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Samatansyn_Flamecaller.lua#L46) brothers, promised, sisters, weapon, done · request, hunt, gratitude · variable • SummonItem Faydark Champions Long Sword #27532 • AddEXP 7000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02364

**Sarialiyn Tranquilsong** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua)

NPC candidates 54070

**Inputs** · hail / young bard of kelethin / training exercises / begin the exercises / bracers / helms / armguards / boots / greaves / gauntlets / breastplates / final exercise / i will retrieve the lute

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L9) \[young bard of Kelethin\] · Pleased, Sarialiyn, Tranquilsong, Virtuoso, Songweavers, Kelethin, Faydark, adventures, themselves, exercises, complete, division · standing · variable |
| event\_say · 10 | e.message:findi("young bard of kelethin") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L11) \[training exercises\] · Songweavers, interested, exercises, training, created, members |
| event\_say · 12 | e.message:findi("training exercises") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L13) \[begin the exercises\] · development, abilities, exercises, gathering, important · question |
| event\_say · 14 | e.message:findi("begin the exercises") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L15) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates / want\] · Fantastic, Melodic, Assembly, Kit, Faydark, Clan, Crushbone, Kelethin, Tranquilsong, Helms, Bracers, Armguards, Boots, Greaves · request · variable • SummonItem Melodic Assembly Kit #17368 |
| event\_say · 17 | e.message:findi("bracers") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L18) 1, Brick, Crude, Bronze, Giant, Wasp, Venom, Sac, Basilisk, Hatchling, Hide, Bandage, Bracer, Tranquilsong • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 20 | e.message:findi("helms") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L21) 2, Bricks, Crude, Bronze, 1, Faerie, Wing, Royal, Jelly, Mead, Helm, Tranquilsong, assembly, material • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 23 | e.message:findi("armguards") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L24) 2, Bricks, Crude, Bronze, Wasp, Wings, 1, Large, Widow, Abdomen, Medium, Quality, Wolf, Skin • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 26 | e.message:findi("boots") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L27) 3, Bricks, Crude, Bronze, 1, Severed, Orc, Foot, 2, Pixie, Wings, Brownie, Parts, Silk • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 29 | e.message:findi("greaves") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L30) 4, Bricks, Crude, Bronze, 1, Orc, Skull, Scalp, Fibula, Greaves, Tranquilsong, assembly, material, combine • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 32 | e.message:findi("gauntlets") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L33) 3, Bricks, Crude, Bronze, 1, Spider, Legs, Orc, Sternum, Head, Humerus, Gauntlets, Tranquilsong, assembly • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 35 | e.message:findi("breastplates") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L36) 5, Bricks, Crude, Bronze, 1, Orc, Fibula, Pristine, Forest, Drakeling, Scale, Golden, Bandit, Tooth · request • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 38 | e.message:findi("final exercise") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L39) Clan, Crushbone, Freeport, Orc, Therefore, definitely, infiltrate, received, recently, retrieve · directions, question · variable |
| event\_say · 40 | e.message:findi("i will retrieve the lute") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L41) Fantastic, 2, Orc, Jawbones, against, return, united, found, prove · request · variable |
| event\_trade · 47 | Fractured Orc Jawbone #22694 + Fractured Orc Jawbone #22694 + Sarialiyn's Lute #27540 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sarialiyn_Tranquilsong.lua#L48) gratitude, battles, carried, sincere, victory · request, gratitude · variable • SummonItem Long Sword of the Tranquilsong #27533 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02365

**Seana Marsinger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Seana_Marsinger.lua)

Empty file. No dialogue inferred.

## I02323

**Second Fragment of Igok** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/%2523Second_Fragment_of_Igok.lua)

NPC candidates 54002

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → player:HasItem(63118) | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/%2523Second_Fragment_of_Igok.lua#L5) See source • SummonItem ? #63128 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02366

**Sindl Talonstrike** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sindl_Talonstrike.lua)

NPC candidates 54107

**Inputs** · hail / soldiers of tunare / harvesters

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sindl_Talonstrike.lua#L5) \[Soldiers of Tunare / harvesters\] · Kelethin, Soldiers, Tunare, harvesters, vegetation, glorious, shelters, grounds · greeting, question |
| event\_say · 6 | e.message:findi("soldiers of tunare") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sindl_Talonstrike.lua#L7) Soldiers, Tunare, Fier, Dal, Koada, Imagine, comprised, koada'dal, fier'dal, genesis, nurture |
| event\_say · 8 | e.message:findi("harvesters") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sindl_Talonstrike.lua#L9) Kelethin, vegetation, employed, warriors, grounds, hunters |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02367

**Soulbinder Oakstout** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Soulbinder_Oakstout.lua)

NPC candidates 54179

See the source for control flow or shared behavior.

## I02368

**Stefan Marsinger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Stefan_Marsinger.lua)

Empty file. No dialogue inferred.

## I02369

**Sylia Windlehands** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sylia_Windlehands.lua)

NPC candidates 54092

**Inputs** · hail / fetch spiderling silk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sylia_Windlehands.lua#L8) \[fetch spiderling silk\] · Salutations, Song, Weavers, Carry, spiderling, gratitude, addition, replace, strings · request, question |
| event\_say · 9 | e.message:findi("fetch spiderling silk") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sylia_Windlehands.lua#L10) Gather, spiderling, spirited, hunting, friend, return · request |
| event\_trade · 16 | Tattered Note #18783 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sylia_Windlehands.lua#L17) Sylia, Let's, training, started, friend, humble, guild · greeting, question • SummonItem Faded Brown Tunic\* #13534 • AddEXP 100 • Faction Song Weavers #401 100 |
| event\_trade · 22 | Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 |  |
| event\_trade · 22>23 | Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 → player:GetFaction(NPC) \>= 5 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sylia_Windlehands.lua#L24) Song, Weavers, ready, trust, task · standing • SummonItem Spiderling Silk #13099 · 4 |
| event\_trade · 22>26 | Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 → otherwise | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Sylia_Windlehands.lua#L27) Splendid, bard, fine, keep, tune • SummonItem Hand Drum #13000 • Faction Song Weavers #401 5 • AddEXP 500 • GiveCash 0, 0, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02370

**Tilania Shadowwalker** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tilania_Shadowwalker.lua)

Empty file. No dialogue inferred.

## I02371

**Tylfon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tylfon.lua)

NPC candidates 54091

**Inputs** · hail / dare / gold / rusty dagger / scout silvermesh leggings / willing to earn / gem of tunare / elmion hendrys

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tylfon.lua#L8) \[dare\] · Scouts, Tunare, Run, foolish, member, loyal, speak, truly · standing, question |
| event\_say · 9 | e.message:findi("dare") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tylfon.lua#L10) \[gold / rusty dagger\] · Scout, Tunare, 2, dagger, rusty, takes, worth, gold · trade, question |
| event\_say · 11 | e.message:findi("gold") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tylfon.lua#L12) 2, pieces, case, gold · trade |
| event\_say · 13 | e.message:findi("rusty dagger") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tylfon.lua#L14) Kelethin, daggers, always, blades, rusty, spare · request, trade |
| event\_say · 15 | e.message:findi("scout silvermesh leggings") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tylfon.lua#L16) \[willing to earn the leggings\] · Scout, Scouts, Tunare, Besides, protection, silvermesh, leggings, wearer's, against · standing, question |
| event\_say · 17 | e.message:findi("willing to earn") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tylfon.lua#L18) \[Gem of Tunare / Elmion Hendrys\] · Faldor, Hendrys, Gem, Tunare, Faydwer, Elmion, brother, former, stolen, unable, learn · question |
| event\_say · 19 | e.message:findi("gem of tunare") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tylfon.lua#L20) \[Elmion Hendrys\] · Gem, Tunare, Scouts, Tunare's, Kelethin, Alas, Faldor, Hendrys, Elmion, whereabouts, discovered, properties, represents, lightning |
| event\_say · 21 | e.message:findi("elmion hendrys") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tylfon.lua#L22) Seek, Fier, Dal, Elmion, adventuring, fier'dal, patrons, telling, estate · directions |
| event\_trade · 28 | Rusty Dagger #7007 + Rusty Dagger #7007 + gold 2 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tylfon.lua#L29) Here's, Remember, operation, surprised, tightest, richest, smaller • SummonItem Tarnished Dagger #7021 • GiveCash 0, 5, 0, 0 • Faction Tunare's Scouts #316 1 • AddEXP 100 |
| event\_trade · 35 | Tattered Note #18784 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tylfon.lua#L36) Hmm, valuable, yourself, protect, little, it'll • SummonItem Old Worn Gray Tunic\* #13535 • AddEXP 100 • Faction Tunare's Scouts #316 100 |
| event\_trade · 41 | Emerald Shard #13322 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/gfaydark/Tylfon.lua#L42) Excellent, Tunare, trouble, rogue, turn · variable • SummonItem Silvermesh Leggings #3315 • Faction Tunare's Scouts #316 10 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

