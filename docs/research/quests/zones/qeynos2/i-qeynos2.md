# North Qeynos · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a gruff voice](#i05685) · [Aenia Ghenson](#i05600) · [Artisan Tar Cordell](#i05601) · [Artisan Vor Westrider](#i05602) · [Astaed Wemor](#i05603) · [Brohan Ironforge](#i05604) · [Camlend Serbold](#i05605) · [Corporal Lancot](#i05606) · [Crow](#i05607) · [Davloran Girionlis](#i05608) · [Dranom Ghenson](#i05609) · [Dren Ironforge](#i05610) · [Drun Vorwig](#i05611) · [Enic Ruklin](#i05612) · [Exterminator Wintloag](#i05613) · [Faldor Hendrys](#i05614) · [Felodius Sworddancer](#i05615) · [Filian Weagleross](#i05616) · [Fippy Darkpaw](#i05617) · [Flynn Merrington](#i05618) · [Gerault Takenmaul](#i05619) · [Ghil Starn](#i05620) · [Gibson Galliway](#i05621) · [Grarrax Darkpaw](#i05622) · [Guard Aerryn](#i05623) · [Guard Buce](#i05624) · [Guard Deregan](#i05625) · [Guard Drath](#i05626) · [Guard Elron](#i05627) · [Guard Erabb](#i05628) · [Guard Furithane](#i05629) · [Guard Gehnus](#i05630) · [Guard Ginton](#i05631) · [Guard Hewet](#i05632) · [Guard Hezlan](#i05633) · [Guard Imkar](#i05634) · [Guard Liben](#i05635) · [Guard Obyn](#i05636) · [Guard Rashik](#i05637) · [Guard Shorm](#i05638) · [Guard Simkin](#i05639) · [Guard Treitan](#i05640) · [Guard Vaskif](#i05641) · [Guard Wefnin](#i05642) · [Guard Weleth](#i05643) · [Hanns Krieghor](#i05644) · [Hurrieta Ironforge](#i05645) · [Jaylia the Faithful](#i05646) · [Jracol Brestiage](#i05647) · [Kane Bayle](#i05648) · [Knargon Lanenda](#i05649) · [Lashun Novashine](#i05650) · [Leanon Ruksey](#i05651) · [Lieutenant Dagarok](#i05652) · [LuSun](#i05653) · [Moodoro Finharn](#i05654) · [Nax Ghruna](#i05655) · [Nerissa Clothspinner](#i05656) · [Nixx Darkpaw](#i05657) · [Nomsoe Jusagta](#i05658) · [Pelshia Thuxpire](#i05659) · [Phin Esrinap](#i05660) · [player](#i05686) · [Priestess Caulria](#i05661) · [Priestess Jahnda](#i05662) · [Quinon Hulleaf](#i05663) · [Reldin Harkolis](#i05664) · [Renux Herkanor](#i05665) · [Rineval Talyas](#i05666) · [Rodgar the Tall](#i05667) · [Roesager Thusten](#i05668) · [Sabnie Blagard](#i05669) · [Seta Bakindo](#i05670) · [Sneed Galliway](#i05671) · [Suuspa Clanim](#i05672) · [Svena Ironforge](#i05673) · [The Fabled Fippy Darkpaw](#i05674) · [Togahn Sorast](#i05675) · [Tomer Instogle](#i05676) · [Tonmerk Plorsin](#i05677) · [Tubal Weaver](#i05678) · [Tyokan Mekase](#i05679) · [Vegalys Keldrane](#i05680) · [Velarte Selire](#i05681) · [Whysia Flock](#i05682) · [Zannsin Resdinet](#i05683) · [Ziska Ironforge](#i05684)

## I05685

**a gruff voice** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/a_gruff_voice.lua)

NPC candidates 2134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 31 | e.signal == 1 and event\_started == 0 | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/a_gruff_voice.lua#L34) Stay, Word, delivered, smuggler, already, package, shortly • unique\_spawn Elite\_Guard\_Evanet · 2031, 108, 0, 119, 635, 3, 259 • unique\_spawn Elite\_Guard\_Drag · 2126, 109, 0, 17, -116, 3, 386 • unique\_spawn Elite\_Guard\_Jedis · 2160, 0, 0, 69, 542, 3, 0 • unique\_spawn Elite\_Guard\_Etter · 2161, 110, 0, 342, 147, 3, 254 • unique\_spawn Elite\_Guard\_Lewot · 2125, 0, 0, -84, 425, 3, 259 • unique\_spawn Elite\_Guard\_Lika · 2162, 111, 0, 343, 146, 3, 259 • unique\_spawn Elite\_Guard\_Sarve · 2128, 112, 0, 203, 16, 3, 506 • unique\_spawn Elite\_Guard\_Aterbome · 2129, 113, 0, 293, 286, 17, 253 • unique\_spawn Elite\_Guard\_Inski · 2130, 0, 0, 326, 422, 3, 414 • unique\_spawn Elite\_Guard\_Vaughn · 2132, 114, 0, 358, 78, 3, 477 • set\_timer "fail", 7200 \* 1000 |
| event\_signal · 47 | e.signal == 2 and event\_started == 1 | stop\_timer "fail" • depop 2031 • depop 2126 • depop 2160 • depop 2161 • depop 2125 • depop 2162 • depop 2128 • depop 2129 • depop 2130 • depop 2132 • depop\_with\_timer |
| event\_timer · 66 | e.timer == "fail" | stop\_timer "fail" • depop 2031 • depop 2126 • depop 2160 • depop 2161 • depop 2125 • depop 2162 • depop 2128 • depop 2129 • depop 2130 • depop 2132 • depop\_with\_timer |

## I05600

**Aenia Ghenson** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Aenia_Ghenson.lua)

NPC candidates 2096

**Inputs** · hail / boyfriend / oh glistening crimson rose, you would be such a catch. oh beautiful thornless rose, your essence has no match

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Aenia_Ghenson.lua#L5) \[boyfriend\] · Aenia, Dranom, overprotective, boyfriend, daughter, sitting, soooooo · greeting |
| event\_say · 6 | e.message:findi("boyfriend") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Aenia_Ghenson.lua#L7) Behroe, Dlexon, boyfriend's, together, haven't, dreamy, father |
| event\_say · 8 | e.message:findi("oh glistening crimson rose, you would be such a catch. oh beautiful thornless rose, your essence has no match") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Aenia_Ghenson.lua#L9) Behroe, quickly, returns, father, forget, friend · request, gratitude, question · variable • SummonItem Letter to Behroe #18027 |

## I05601

**Artisan Tar Cordell** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Tar_Cordell.lua)

NPC candidates 2157

**Inputs** · hail / kind / trust / book / patterns

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Tar_Cordell.lua#L11) \[kind\] · Artisan, Tar, Cordell, Wanted, brings, round, kind, says · greeting, question · variable |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("kind") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Tar_Cordell.lua#L13) \[trust\] · Artisan, Tar, Cordell, Aye, Seems, Folks, okay--dwarves, reliable--but, protection, distrust, plotting · standing |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("trust") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Tar_Cordell.lua#L15) \[book / patterns\] · Artisan, Tar, Cordell, Aye, Hmm, Can't, interested, blabbing, business, patterns, provided · standing |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("book") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Tar_Cordell.lua#L17) Artisan, Tar, Cordell, Excellent, Western, Karana, materials, resources, carapace, finished, preserve · request |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("patterns") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Tar_Cordell.lua#L19) Artisan, Tar, Cordell, Aye, Qeynos, Choose, expeditions, impressions, information, impression, creatures · request, hunt, directions, gratitude, warning, question |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Tar_Cordell.lua#L23) Artisan, Tar, Cordell, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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
| event\_trade · 109>111 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5785,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Human Culture #38403 |
| event\_trade · 109>114 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5788,4) and Revered Impression Book #34998 | QuestReward Revered Book of Human Culture #38404 |
| event\_trade · 109>117 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Human Culture #38405 |
| event\_trade · 109>120 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Human Culture #38406 |
| event\_trade · 109>124 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Human Culture #35737 |
| event\_trade · 109>127 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Human Culture #35738 |
| event\_trade · 109>130 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49958 |
| event\_trade · 109>133 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123410 |
| event\_trade · 109>136 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112544 |
| event\_trade · 109>139 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134593 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05602

**Artisan Vor Westrider** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Vor_Westrider.lua)

NPC candidates 2158

**Inputs** · hail / uncomfortable / right / book / patterns

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Vor_Westrider.lua#L11) \[uncomfortable\] · Artisan, Vor, Westrider, Though, uncomfortable, understand, understood, community, heritage · greeting, question |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("uncomfortable") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Vor_Westrider.lua#L13) \[right\] · Artisan, Vor, Westrider, Human, communities, impossible, shoulders, skeptical, traveling · directions, question |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("right") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Vor_Westrider.lua#L15) \[book / patterns\] · Artisan, Vor, Westrider, specifically, contracted, interested, perfectly, advanced |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("book") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Vor_Westrider.lua#L17) Artisan, Vor, Westrider, Excellent, Western, Karana, materials, resources, carapace, finished, preserve · request |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("patterns") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Vor_Westrider.lua#L19) \[underground\] · Artisan, Vor, Westrider, Norrath, Qeynos, Interested, expeditions, impressions, underground, expedition, impression · request, standing, question |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Artisan_Vor_Westrider.lua#L23) Artisan, Vor, Westrider, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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
| event\_trade · 109>111 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5785,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Half Elven Culture #38433 |
| event\_trade · 109>114 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5788,4) and Revered Impression Book #34998 | QuestReward Revered Book of Half Elven Culture #38434 |
| event\_trade · 109>117 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Half Elven Culture #38435 |
| event\_trade · 109>120 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Half Elven Culture #38436 |
| event\_trade · 109>124 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Half Elven Culture #35749 |
| event\_trade · 109>127 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Half Elven Culture #35750 |
| event\_trade · 109>130 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49964 |
| event\_trade · 109>133 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123416 |
| event\_trade · 109>136 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112550 |
| event\_trade · 109>139 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134599 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05603

**Astaed Wemor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Astaed_Wemor.lua)

NPC candidates 2100

**Inputs** · hail / here to pray / assist the temple / traveling afar / staying close to qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Astaed_Wemor.lua#L7) \[here to pray / here to assist the temple\] · Astaed, Wemor, Paladins, Temple, Life, Prime, Healer, all-giving, defenders, assist, pray · greeting, question |
| event\_say · 8 | e.message:findi("here to pray") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Astaed_Wemor.lua#L9) Fill, silently, breath, life, pray, soul · variable |
| event\_say · 10 | e.message:findi("assist the temple") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Astaed_Wemor.lua#L11) \[traveling afar / staying close to Qeynos\] · Qeynos, congregation, assistance, traveling, require, staying · question |
| event\_say · 12>13 | e.message:findi("traveling afar") → fac \<= 4 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Astaed_Wemor.lua#L14) Rivervale, Kizzie, Mintopp, Temple, Life, ingredient, halflings, merchant, yourself, require · directions |
| event\_say · 12>15 | e.message:findi("traveling afar") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Astaed_Wemor.lua#L16) Prime, Healer, Priestess, Caulria, diseased, animals, dislike, ridding, service · standing |
| event\_say · 18>19 | e.message:findi("staying close to qeynos") → fac \<= 4 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Astaed_Wemor.lua#L20) Nerissa, Clothspinner, distraught, console, members, noticed, priests |
| event\_say · 18>21 | e.message:findi("staying close to qeynos") → otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Astaed_Wemor.lua#L22) Prime, Healer, Priestess, Caulria, diseased, animals, dislike, ridding, service · standing |
| event\_trade · 31 | fac \<= 4 and Tattered Note #18862 |  |
| event\_trade · 31>32 | fac \<= 4 and Tattered Note #18862 → fac \<= 4 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Astaed_Wemor.lua#L33) Nerissa, fighting, helped, reward, useful, fight · directions, gratitude • SummonItem pool Bronze Warhammer #6022 \| Bronze Flail #6023 \| Bronze Morning Star #6024 \| Bronze Warclub #6025 • Faction Priests of Life #341 1 • Faction Knights of Thunder #280 1 • Faction Guards of Qeynos #262 1 • Faction Bloodsabers #221 -1 • Faction Antonius Bayle #219 1 • AddEXP 4000 • GiveCash 0, 7, 12, 0 |
| event\_trade · 44 | fac \<= 4 and Honey Jum #13952 |  |
| event\_trade · 44>45 | fac \<= 4 and Honey Jum #13952 → fac \<= 4 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Astaed_Wemor.lua#L46) Rodcet, Nife, Let's, Lempeck, Hargrin, Karana, Run, congregation, everything, between, disease, amount · directions • SummonItem Prime Healer Potion #13954 • Faction Priests of Life #341 30 • Faction Knights of Thunder #280 30 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -10 • Faction Antonius Bayle #219 10 • AddEXP 1000 • GiveCash 0, 5, 0, 0 |
| event\_trade · 44>56 | fac \<= 4 and Honey Jum #13952 → otherwise | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Astaed_Wemor.lua#L57) Prime, Healer, Priestess, Caulria, diseased, animals, dislike, ridding, service · standing |
| event\_trade · 59 | Rusty Scythe #13970 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Astaed_Wemor.lua#L60) \[recharge the Shining Star of Life\] · Lempeck, Shining, Star, Life, Whysia, preserving, storehouse, battle's, donation, recharge · request, directions, gratitude • SummonItem Shining Star of Light #6356 • Faction Priests of Life #341 30 • Faction Knights of Thunder #280 30 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -10 • Faction Antonius Bayle #219 10 • AddEXP 1000 • GiveCash 0, 11, 8, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05604

**Brohan Ironforge** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Brohan_Ironforge.lua)

NPC candidates 2057

**Inputs** · hail / sorrow / tayla / where / hurrieta / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Brohan_Ironforge.lua#L8) thoughts, sorrow, alone, heart, leave · standing |
| event\_say · 9 | e.message:findi("sorrow") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Brohan_Ironforge.lua#L10) Tayla, daughter, someone, return, favor, busy · request, directions, question |
| event\_say · 11 | e.message:findi("tayla") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Brohan_Ironforge.lua#L12) Tayla, Unlike, Weleana, different, physicaly, daughter, marriage, youngest |
| event\_say · 13 | e.message:findi("where") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Brohan_Ironforge.lua#L14) Tayla, Kelethin, Apparently, Qeynos, daughters, citizens, informed, runaway, among |
| event\_say · 15 | e.message:findi("hurrieta") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Brohan_Ironforge.lua#L16) Hurrieta, Tayla, accepting, children, repulsed, together, believe |
| event\_say · 17 | e.message:findi("favor") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Brohan_Ironforge.lua#L18) Tayla, Ironforge, Nektulos, blacksmith, daughter, worthy, proof, fine · request, directions, standing |
| event\_trade · 25 | Sealed Letter #18863 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Brohan_Ironforge.lua#L26) Tayla, deserves, promised, yourself, reward, uphold · gratitude • SummonItem Combine Short Sword #5305 • Faction Antonius Bayle #219 10 • Faction Coalition of Tradefolk #229 10 • Faction Guards of Qeynos #262 10 • Faction Merchants of Qeynos #291 10 • Faction Circle of Unseen Hands #223 -10 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05605

**Camlend Serbold** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua)

NPC candidates 2092

**Inputs** · hail / curing / rodcet nife / lord grimrot / defend life

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18711) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L11) Rodcet, Guild, Master, Camlend, Serbold, Read, inventory, bearings, training, etheral, healing · greeting |
| event\_say · 18>19 | qglobals\["paladin\_epic"\] == "9" → e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L20) \[curing\] · Rodcet, Nife, anything, troubled, anyone, curing, needs · question · variable • [L20 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L20) curing |
| event\_say · 18>21 | qglobals\["paladin\_epic"\] == "9" → e.message:findi("curing") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L22) \[special gems\] · Kemik, 500, Ziska, donation, platinum, powerful, combine, special · trade · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L22) special, gems |
| event\_say · 24>25 | otherwise → e.message:findi("hail") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L26) \[Rodcet Nife\] · Camlend, Serbold, Temple, Life, Together, Rodcet, Nife, righteous, paladins, clerics, defend, leader · variable • [L26 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L26) Rodcet, Nife |
| event\_say · 24>27 | otherwise → e.message:findi("rodcet nife") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L28) Rodcet, Nife, Prime, Healer, beating, perfect, someday, assure, begins · question |
| event\_say · 24>29>30 | otherwise → fac \<= 3 → e.message:findi("lord grimrot") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L31) \[defend life\] · Lord, Grimrot, Bloodsabers, shadowknight, powerful, working, defend, knight · question · variable • [L31 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L31) defend, life |
| event\_say · 24>29>32 | otherwise → fac \<= 3 → e.message:findi("defend life") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L33) Plains, Karana, Somewhere, Lord, Grimrot, Bloodsabers, absorbed, darkness, hatching, rewarded, little · request, directions, conflict |
| event\_trade · 43 | Tattered Note #18711 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L44) Temple, Life, Pain, everywhere, gratifying, represent, seemingly, disease · greeting, conflict • SummonItem Faded Tunic\* #13506 • Faction Priests of Life #341 100 • Faction Knights of Thunder #280 30 • Faction Guards of Qeynos #262 50 • Faction Bloodsabers #221 -25 • AddEXP 100 |
| event\_trade · 52>53 | fac \<= 2 → Pestilence Scythe #13324 + Decaying Heart #13325 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Camlend_Serbold.lua#L54) Lord, Grimrot's, shadowknights, appreciation, devotion, present, service · gratitude • SummonItem Aegis of Life #12238 • Faction Priests of Life #341 30 • Faction Knights of Thunder #280 30 • Faction Guards of Qeynos #262 30 • Faction Bloodsabers #221 -55 • Faction Antonius Bayle #219 30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05606

**Corporal Lancot** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Corporal_Lancot.lua)

NPC candidates 2097

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Corporal_Lancot.lua#L3) Qeynos, Blackburrow, Captain, Tillin, Hall, Steel, against, welcome, gnolls, fight, city · greeting · variable |

## I05607

**Crow** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Crow.lua)

NPC candidates 2063

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Crow.lua#L5) Crow's, selection, thirsty, welcome, brews, ales · greeting |
| event\_trade · 14 | Tattered Leather Pouch #17600 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Crow.lua#L15) Rat's, Peh, useless, drinks, gets, gold · trade, question • SummonItem Crow's Special Brew #13901 • Faction Circle of Unseen Hands #223 10 • Faction Merchants of Qeynos #291 -10 • Faction Corrupt Qeynos Guards #230 10 • Faction Guards of Qeynos #262 -10 • Faction Kane Bayle #273 10 • AddEXP 250 • GiveCash 0, 0, eq.ChooseRandom(3,4,5), 0 |
| event\_trade · 26 | Sealed Silver Package #9816 |  |
| event\_trade · 26>27 | Sealed Silver Package #9816 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(2031) | [L28 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Crow.lua#L28) Qeynos, Smuggler's, Camp, completing, mysterious, smuggled, package, third • [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Crow.lua#L29) contents, examines, package, quickly, opens • signal a\_gruff\_voice · 2134, 2 |
| event\_trade · 26>32 | Sealed Silver Package #9816 → otherwise | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Crow.lua#L33) expecting, another, exactly, package, wasn't · question · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 43 | e.signal == 1 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Crow.lua#L44) Sabs · question • signal Sabnie\_Blagard · 2083, 2 |
| event\_signal · 46 | e.signal == 2 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Crow.lua#L47) Testing, three, four • signal Sabnie\_Blagard · 2083, 5 |
| event\_signal · 49 | e.signal == 3 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Crow.lua#L50) Excellent, Highpass, protection, merchants, happens, operate, support |
| event\_signal · 51 | e.signal == 4 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Crow.lua#L52) Anything, love |
| event\_signal · 53 | e.signal == 5 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Crow.lua#L54) Bwah, Flynn, love |

## I05608

**Davloran Girionlis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua)

NPC candidates 2043

**Inputs** · hail / recruit / paladin of rodcet / ready to begin / helm / bracer / armguard / boot / greave / gauntlet / breastplate / job / necessary supplies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L6) \[recruits\] · Davloran, Girionlis, Holy, Knight, Prime, Healer, Rodcet, Nife, Nowadays, Temple, Life, unimaginable, responsible, fighting · variable |
| event\_say · 7 | e.message:findi("recruit") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L8) \[Paladin of Rodcet\] · Paladin, Rodcet, developed, exercises, gathering, entering, paladins |
| event\_say · 9 | e.message:findi("paladin of rodcet") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L10) \[ready to begin your exercises\] · Fantastic, Lightbringers, Assembly, Kit, Certain, Armor, appropriate, quantities, exercises, materials, combined · request · variable |
| event\_say · 11 | e.message:findi("ready to begin") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L12) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Lightbringers, Assembly, Kit, Platemail, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, specific, provide, recipes · request · variable • SummonItem Lightbringers Assembly Kit #17266 |
| event\_say · 14 | e.message:findi("helm") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L15) 2, Bricks, Crude, Iron, 1, Whiskered, Bat, Backbone, Chunk, Meat, Ale, Helm, Lightbringer, assembly • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 17 | e.message:findi("bracer") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L18) 1, Bricks, Crude, Iron, Skeleton, Tibia, Gnoll, Pup, Scalp, Ale, Bracer, Lightbringer, assembly, material • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 20 | e.message:findi("armguard") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L21) 2, Bricks, Crude, Iron, Fire, Beetle, Carapaces, 1, Gnoll, Jawbone, Raw, Bamboo, Armguards, Lightbringer • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 23 | e.message:findi("boot") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L24) 3, Bricks, Crude, Iron, 1, Wisp, Essence, 2, Rat, Eyes, Boots, Lightbringer, assembly, material • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 26 | e.message:findi("greave") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L27) 4, Bricks, Crude, Iron, 1, Lion, Tail, Ruined, Cat, Pelt, Bottle, Lightstone, Greaves, Lightbringer • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 29 | e.message:findi("gauntlet") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L30) 3, Bricks, Crude, Iron, 1, Black, Wolf, Tooth, Mist, Pelt, 2, Spider, Legs, Gauntlets • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 32 | e.message:findi("breastplate") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L33) \[job\] · 5, Bricks, Crude, Iron, 1, Rat, Eyes, Fire, Beetle, Eye, Golden, Bandit, Tooth, Medium • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 35 | e.message:findi("job") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L36) \[gather the necessary supplies\] · However, blacksmithing, discovered, construct, exercises, necessary · request |
| event\_say · 37 | e.message:findi("necessary supplies") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L38) That's, 2, Flawless, Gnoll, Hides, Wisp, Essences, willingness, available, newcomers, together, applaud · request · variable |
| event\_trade · 45 | Wisp Essence #27399 + Wisp Essence #27399 + Flawless Gnoll Hides #27417 + Flawless Gnoll Hides #27417 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Davloran_Girionlis.lua#L46) Its, Smithing, Rodcet, gratitude, materials, remaining, exactly, behold · variable • SummonItem Rodcet Nife Defenders Blade #27490 • Faction Knights of Thunder #280 3 • Faction Bloodsabers #221 -3 • Faction Priests of Life #341 3 • Faction Guards of Qeynos #262 3 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05609

**Dranom Ghenson** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Dranom_Ghenson.lua)

NPC candidates 2095

**Inputs** · hail / aenia

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Dranom_Ghenson.lua#L3) \[Aenia\] · Dranom, Ghenson, Aenia, Freeport, Qeynos, hopefully, business, daughter, horrible, myself · greeting, trade · variable |
| event\_say · 4 | e.message:findi("aenia") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Dranom_Ghenson.lua#L5) Aenia, Behroe, beautiful, certainly, so-called, standards, daughter |

## I05610

**Dren Ironforge** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Dren_Ironforge.lua)

NPC candidates 2070

**Inputs** · hail / Antonian Weapons / Antonian javelins / Antonian long swords

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Dren_Ironforge.lua#L3) \[Antonian Weapons\] · Ironforge's, Antonian, Weapons, crafting, welcome, makers, things, learn · greeting, question |
| event\_say · 4 | e.message:findi("Antonian Weapons") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Dren_Ironforge.lua#L5) \[Antonian javelins / Antonian long swords\] · Antonian, Antonius, Bayle, You'll, Norrath, Qeynos, Royal, craftsmanship, crafting, greatest, javelins, personal · directions |
| event\_say · 6 | e.message:findi("Antonian javelins") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Dren_Ironforge.lua#L7) Antonian, competitions, crafted, javelin, perfect, precise |
| event\_say · 8 | e.message:findi("Antonian long swords") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Dren_Ironforge.lua#L9) Antonian, enchanted, creation, standard, crafted, emerald |

## I05611

**Drun Vorwig** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua)

NPC candidates 2150

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Drun_Vorwig.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05612

**Enic Ruklin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Enic_Ruklin.lua)

NPC candidates 2039

**Inputs** · hail / problem / pool of jahnda / koalindl / frostbite / donate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Enic_Ruklin.lua#L5) \[problem\] · Temple, Life, Rodcet, Nife, disturbances, grounds, problem, attend, course · greeting · variable • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Enic_Ruklin.lua#L5) problem |
| event\_say · 6 | e.message:findi("problem") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Enic_Ruklin.lua#L7) \[Pool of Jahnda  /  Frostbite  /  Koalindl\] · Pool, Jahnda, Frostbite, Koalindl, protecting, respected, rewarded, another, charged · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Enic_Ruklin.lua#L7) Pool, Jahnda • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Enic_Ruklin.lua#L7) Frostbite • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Enic_Ruklin.lua#L7) Koalindl |
| event\_say · 8 | e.message:findi("pool of jahnda") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Enic_Ruklin.lua#L9) \[Koalindl\] · Pool, Jahnda, Koalindl, Prime, Healer, created, public, sacred, visits, every |
| event\_say · 10 | e.message:findi("koalindl") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Enic_Ruklin.lua#L11) Koalindl, Priestess, Jahnda, Prime, Healer, Rodcet, Nife, Priests, Life, called, health, plane, wrath, down · request, hunt |
| event\_say · 12 | e.message:findi("frostbite") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Enic_Ruklin.lua#L13) Frostbite, Halas, barbarian, frequent, belongs, coming, visits |
| event\_say · 14 | e.message:findi("donate") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Enic_Ruklin.lua#L15) Knights, Thunder, respected, order, glad • SummonItem Donation #13292 |
| event\_trade · 22>23 | player:GetFaction(NPC) \< 5 → Koalindl Fish #13383 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Enic_Ruklin.lua#L25) Every, Koalindl, Rodcet, Nife, Nothing, accounted, gratitude, pleased, friend, reward · gratitude • Faction Priests of Life #341 100 • Faction Knights of Thunder #280 30 • Faction Guards of Qeynos #262 50 • Faction Bloodsabers #221 -25 • Faction Antonius Bayle #219 15 • SummonItem pool Band of Rodcet Nife #13297 \| Prayer Beads #13296 • AddEXP 400 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05613

**Exterminator Wintloag** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Exterminator_Wintloag.lua)

NPC candidates 2099

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Exterminator_Wintloag.lua#L4) Qeynos, unbelievable, practically, whiskers, believe, rodents · request, gratitude · variable |
| event\_trade · 10 | Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Exterminator_Wintloag.lua#L11) appreciate, certainly, problem, pest, work · gratitude · variable • Faction Guards of Qeynos #262 5 • Faction Antonius Bayle #219 5 • Faction Corrupt Qeynos Guards #230 -5 • Faction Circle of Unseen Hands #223 -5 • Faction Merchants of Qeynos #291 5 • AddEXP 50 • GiveCash 0, 4, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05614

**Faldor Hendrys** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Faldor_Hendrys.lua)

NPC candidates 2140

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Faldor_Hendrys.lua#L3) interested, merchants, merchant, doesn't, library · question · variable |

## I05615

**Felodius Sworddancer** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Felodius_Sworddancer.lua)

NPC candidates 2060

**Inputs** · hail / story / gnome / forest / excitement / entrance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Felodius_Sworddancer.lua#L3) \[story\] · Felodius, Sworddancer, storyteller, travelling, historian, story, care · greeting, question · variable |
| event\_say · 4 | e.message:findi("story") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Felodius_Sworddancer.lua#L5) \[gnome\] · kobold, legend, cried, gnome, story · question |
| event\_say · 6 | e.message:findi("gnome") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Felodius_Sworddancer.lua#L7) \[forest\] · Anon, Faydark, clockworks, ak'anon, decided, kobolds, outside |
| event\_say · 8 | e.message:findi("forest") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Felodius_Sworddancer.lua#L9) \[excitement\] · Kobolds, Anon, excitement, direction, dragging, laughing, sprinted · hunt |
| event\_say · 10 | e.message:findi("excitement") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Felodius_Sworddancer.lua#L11) \[entrance\] · Angered, Anon, attacking, entrance, stations, ak'anon, another |
| event\_say · 12 | e.message:findi("entrance") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Felodius_Sworddancer.lua#L13) Kobolds, clockwork, following, screamed, vicious, fixing |

## I05616

**Filian Weagleross** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua)

NPC candidates 2042

**Inputs** · hail / important duties / young cleric of rodcet / magical item / helm / bracer / armguard / boot / greave / gauntlet / breastplate / what delivery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua#L6) \[important duties\] · Pleased, Filian, Weagleross, High, Priest, Rodcet, Nife, important, business, glorious, recently, duties · variable |
| event\_say · 7 | e.message:findi("important duties") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua#L8) \[young cleric of Rodcet\] · Temple, Life, Norrath, Rodcet, adventurer, dedicated, important, perilious, ensuring · directions, standing |
| event\_say · 9 | e.message:findi("young cleric of rodcet") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua#L10) \[magical items\] · Cleric, Rodcet, Nife, development, exercises, important, specific, training |
| event\_say · 11 | e.message:findi("magical item") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua#L12) \[want / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Prime, Healers, Mail, Kit, Healer, Initiate, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, materials · request • SummonItem Prime Healers Assembly Kit #17267 |
| event\_say · 14 | e.message:findi("helm") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua#L15) 2, Bricks, Crude, Iron, Ore, 1, Piece, Rat, Fur, Chunk, Meat, Helm, Prime, Healer • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 17 | e.message:findi("bracer") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua#L18) 1, Brick, Crude, Iron, Ore, Brown, Bear, Femur, Giant, Rat, Ear, Bracer, Prime, Healer • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 20 | e.message:findi("armguard") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua#L21) 2, Bricks, Crude, Iron, Ore, King, Snake, Scales, 1, Rat, Whiskers, Large, Myotis, Bat • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 23 | e.message:findi("boot") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua#L24) 3, Bricks, Crude, Iron, Ore, 1, Severed, Gnoll, Foot, 2, Rabid, Wolf, Hides, Large • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 26 | e.message:findi("greave") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua#L27) 4, Bricks, Crude, Iron, Ore, 1, Bear, Meat, Giant, Fire, Beetle, Leg, Young, Plains • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 29 | e.message:findi("gauntlet") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua#L30) 3, Bricks, Crude, Iron, Ore, 1, Spider, Legs, Lion, Tooth, Wolf, Meat, Bandit, Sash • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 32 | e.message:findi("breastplate") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua#L33) \[delivery\] · 5, Bricks, Crude, Iron, Ore, 1, High, Quality, Cat, Pelt, Golden, Bandit, Tooth, Shadow • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 35 | e.message:findi("what delivery") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Filian_Weagleross.lua#L36) Blackburrow, Gnolls, 1, Perfect, Gnoll, Skin, 2, Severed, Paws, stockpiling, rewarded, scouting, supplies, upcoming · request, conflict • SummonItem Bag of Rations #27498 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05617

**Fippy Darkpaw** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Fippy_Darkpaw.lua)

NPC candidates 2119, 2001, 2109

Source text matches [T03650](../../zones/qeynos2/t-qeynos2.md#t03650). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I05618

**Flynn Merrington** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Flynn_Merrington.lua)

NPC candidates 2091

**Inputs** · hail / mira sayer's tax / gnoll loving weakling who isn't fit to comb my feet \| gnoll loving weakling who isn't fit to comb your feet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Flynn_Merrington.lua#L7) Fish's, regulars, another, chump, gnoll, likes |
| event\_say · 8 | e.message:findi("mira sayer's tax") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Flynn_Merrington.lua#L9) \[gnoll loving weakling who isn't fit to comb my feet\] · Yeah, merchant's, weakling, little, loving, gnoll · request, question |
| event\_say · 10 | e.message:findi("gnoll loving weakling who isn't fit to comb my feet") or e.message:findi("gnoll loving weakling who isn't fit to comb your feet") | [L11 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Flynn_Merrington.lua#L11) Heh, weakling, loving, gnoll, isn't, bwah · question · variable • SummonItem Sayer's Tax Payment #13174 • Faction Circle of Unseen Hands #223 -10 • signal Sabnie\_Blagard · 2083, 6 • signal Crow · 2063, 5 |
| event\_trade · 24 | Erud's Tonic #13122 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Flynn_Merrington.lua#L25) That's, cutting, middle, thanks, beat, chum · gratitude • Faction Circle of Unseen Hands #223 -20 • Faction Merchants of Qeynos #291 20 • Faction Corrupt Qeynos Guards #230 -20 • Faction Guards of Qeynos #262 20 • Faction Kane Bayle #273 -20 • AddEXP 500 • SummonItem Label of Erud's Tonic #13123 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Flynn_Merrington.lua#L42) Erudites, handle, liquor, feed, fish |
| event\_signal · - | — | signal Moodoro\_Finharn · 2040, 1 |

## I05619

**Gerault Takenmaul** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gerault_Takenmaul.lua)

NPC candidates 2065

**Inputs** · hail / treant wood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gerault_Takenmaul.lua#L3) Antonica, browse, finest, boots, feel, free · greeting |
| event\_say · 4 | e.message:findi("treant wood") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gerault_Takenmaul.lua#L5) Looking, Treant, Ask, Rodgar, material, upstairs, believe, work · question |

## I05620

**Ghil Starn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Ghil_Starn.lua)

NPC candidates 2084

**Inputs** · hail / denny / captain rohand / package

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Ghil_Starn.lua#L7) \[Denny-boy\] · Ghil, Hanns, Together, Qeynos, Anyway, Denny-boy, competition, business, shipment, anymore, getting |
| event\_say · 8 | e.message:findi("denny") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Ghil_Starn.lua#L9) \[Captain Rohand / package\] · Den, Magason, Captain, Rohand, Qeynos, Erudin, package, shipped, someone, docks, works · directions |
| event\_say · 10 | e.message:findi("captain rohand") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Ghil_Starn.lua#L11) Captain, Rohand, Mermaid's, Lure, Odus, merchants, trades, goods, runs |
| event\_say · 12 | e.message:findi("package") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Ghil_Starn.lua#L13) Den, Odus, whatever, package, someone, favor, he'll · request • SummonItem Package for Den #13784 |
| event\_trade · 21 | Note for Ghil #18796 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Ghil_Starn.lua#L22) Denny-boy, yourself, handled, trouble, finish, gloves · trade • SummonItem Brown Leather Gloves #1049 • Faction Circle of Unseen Hands #223 2 • Faction Corrupt Qeynos Guards #230 2 • Faction Kane Bayle #273 2 • Faction Merchants of Qeynos #291 -2 • Faction Guards of Qeynos #262 -2 • AddEXP 200 • GiveCash 0, 0, 5, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05621

**Gibson Galliway** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gibson_Galliway.lua)

NPC candidates 2050

**Inputs** · hail / tired / wrong / broken skull island / deal / contact / ring / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gibson_Galliway.lua#L4) \[tired\] · Galliway's, stranger, welcome, excuse, tired · greeting |
| event\_say · 5 | e.message:findi("tired") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gibson_Galliway.lua#L6) \[wrong\] · Halas, Sneed, However, shipment, supposed, arrived, father, wrong |
| event\_say · 7 | e.message:findi("wrong") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gibson_Galliway.lua#L8) \[Broken Skull Island / deal\] · Qeynos, Halas, Broken, Skull, Island, Gibson, Nadox, However, approached, overcomes, attacked, captured, overseer |
| event\_say · 9 | e.message:findi("broken skull island") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gibson_Galliway.lua#L10) frightening, nightmarish, miscreants, creatures, inspired |
| event\_say · 11 | e.message:findi("deal") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gibson_Galliway.lua#L12) \[contact\] · However, operations, shipment, supplies, contact, pirates |
| event\_say · 13 | e.message:findi("contact") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gibson_Galliway.lua#L14) \[ring.\] · Ralo, Black, Tears, Gibson's, horrible, struggle, supplies, contact, furious |
| event\_say · 15 | e.message:findi("ring") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gibson_Galliway.lua#L16) \[help\] · Sneed, Gibson, compensation, sentimental, dangerous, treasured, attached · directions, question |
| event\_say · 17 | e.message:findi("help") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gibson_Galliway.lua#L18) While, Nadox, Hate's, Fury, Ralo, Gibson, Sneed, Sorry, frequently, imprisoned, addresses, gigantic, dusting · request, directions, trade |
| event\_trade · 25 | ? #55006 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Gibson_Galliway.lua#L26) Father, Sneed, Gibson, Sneed's, Trading, Outpost, Remember, Farewell, adventures, discount, returned, wouldn't, believe · question • SummonItem ? #55026 • AddEXP 15000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05622

**Grarrax Darkpaw** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Grarrax_Darkpaw.lua)

NPC candidates 2103

Source text matches [T03654](../../zones/qeynos2/t-qeynos2.md#t03654). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I05623

**Guard Aerryn** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Aerryn.lua)

NPC candidates 2121

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Aerryn.lua#L3) Time · conflict · variable |
| event\_waypoint\_arrive · 8 | e.wp == 18 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Aerryn.lua#L9) Commander, Bayle, Irontoe, Crow's, trouble-making, anything, sneaking, noticed, strange · question • signal Guard\_Hezlan · 2094, 1 |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Aerryn.lua#L16) Prme, Healer, patrol, sorry, chat, walk · greeting · variable |

## I05624

**Guard Buce** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Buce.lua)

NPC candidates 2016

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Buce.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Buce.lua#L9) While, citizen, protect, talking, breath, taken · greeting |

## I05625

**Guard Deregan** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Deregan.lua)

NPC candidates 2117

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Deregan.lua#L3) Deregan, adventurer, childlike, yourself, appear, course · greeting · variable |

## I05626

**Guard Drath** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Drath.lua)

NPC candidates 2013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Drath.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Drath.lua#L9) population, sightings, careful, control, keeping · warning, greeting · variable |

## I05627

**Guard Elron** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Elron.lua)

NPC candidates 2080

**Inputs** · hail / lucie

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Elron.lua#L4) \[Lucie\] · Especially, Lucie, concentrate, searching, excuse, can't, sorry · greeting |
| event\_say · 5 | e.message:findi("lucie") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Elron.lua#L6) Lucie, Ton, Firepride, Fare, aqueducts, searching, daughter, listens, million · directions · variable |
| event\_trade · 13 | Small Tattered Dress #13713 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Elron.lua#L14) Lucie, aqueducts, belonged, coudn't, courage, efforts · request, gratitude, question • SummonItem Golden Locket #13188 • Faction Guards of Qeynos #262 5 • Faction Antonius Bayle #219 5 • Faction Corrupt Qeynos Guards #230 -1 • Faction Circle of Unseen Hands #223 -1 • Faction Merchants of Qeynos #291 5 • AddEXP 100 • GiveCash 0, 3, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05628

**Guard Erabb** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Erabb.lua)

NPC candidates 2120

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Erabb.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Erabb.lua#L9) Shh, Something, Qeynos, lieutenants, necromancer, suspected, appeared, already · warning, greeting · variable |

## I05629

**Guard Furithane** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Furithane.lua)

NPC candidates 2116

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Furithane.lua#L3) You'd, Qeynos, Commander, Kane, patience, ruffians, trouble, better, charge · greeting · variable |
| event\_combat · 8 | e.joined | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Furithane.lua#L9) Time · conflict · variable |

## I05630

**Guard Gehnus** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Gehnus.lua)

NPC candidates 2093

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Gehnus.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Gehnus.lua#L9) Qeynos, Gehnus, Torris, Tubal, Highpass, Hold, advantage, travelers, looking, trading, welcome · greeting · variable |

## I05631

**Guard Ginton** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Ginton.lua)

NPC candidates 2009

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Ginton.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Ginton.lua#L9) Prme, Healer, patrol, sorry, chat, walk · greeting · variable |
| event\_waypoint\_arrive · 14 | e.wp == 18 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Ginton.lua#L15) Commander, Bayle, Irontoe, Crow's, trouble-making, anything, sneaking, noticed, strange · question • signal Guard\_Hezlan · 2094, 1 |

## I05632

**Guard Hewet** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Hewet.lua)

NPC candidates 2007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Hewet.lua#L3) Time · conflict · variable |

## I05633

**Guard Hezlan** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Hezlan.lua)

NPC candidates 2094

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Hezlan.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Hezlan.lua#L9) Hezlan, Nur, Qeynos, Guard, Antonius, Bayle, Anything, Heh, Sabertooths, Nothing, gratifying, serving, anyone, member · greeting, conflict · variable |
| event\_signal · - | — | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Hezlan.lua#L14) business, question, asking, isn't, kind |

## I05634

**Guard Imkar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Imkar.lua)

NPC candidates 2113

**Inputs** · hail / dark force

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Imkar.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Imkar.lua#L9) \[dark forces\] · Imkar, Qeynos, undisturbed, careful, advice, forces, best · request, warning, greeting · variable |
| event\_say · 10 | e.message:findi("dark force") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Imkar.lua#L11) Especially, aqueducts, entrances, careful, certain, chills · warning |

## I05635

**Guard Liben** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Liben.lua)

NPC candidates 2122

**Inputs** · hail / wrong crowd

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Liben.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Liben.lua#L9) \[wrong crowd\] · Guard, Liben, Qeynos, careful, knowing, protect, service, streets · warning, greeting · variable |
| event\_say · 10 | e.message:findi("wrong crowd") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Liben.lua#L11) Circle, Unseen, Hands, themselves, murderers, thieves, bunch, clear |

## I05636

**Guard Obyn** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Obyn.lua)

NPC candidates 2106

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Obyn.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Obyn.lua#L9) Obyn, Qeynos, Norrath, guarding, better, myself, best, born · greeting, question · variable |

## I05637

**Guard Rashik** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Rashik.lua)

NPC candidates 2008

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Rashik.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Rashik.lua#L9) Rashik, Hiccs, Qenos, trouble, welcome, behalf, guards · directions, greeting · variable |

## I05638

**Guard Shorm** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Shorm.lua)

NPC candidates 2112

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Shorm.lua#L3) Shorm, Clear, bothering, blade, likes, meet, path · question · variable |
| event\_combat · 8 | e.joined | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Shorm.lua#L9) Time · conflict · variable |

## I05639

**Guard Simkin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Simkin.lua)

NPC candidates 2114

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Simkin.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Simkin.lua#L9) Heh, Can't, protecting, weaklings, citizens, guarding, happens · question · variable |

## I05640

**Guard Treitan** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Treitan.lua)

NPC candidates 2110

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Treitan.lua#L3) Time · conflict · variable |

## I05641

**Guard Vaskif** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Vaskif.lua)

NPC candidates 2115

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Vaskif.lua#L3) Beware, Evil, Qeynos, prowling, evening, growing, reports, plains · directions, warning · variable |
| event\_combat · 8 | e.joined | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Vaskif.lua#L9) Time · conflict · variable |

## I05642

**Guard Wefnin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Wefnin.lua)

NPC candidates 2012

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Wefnin.lua#L3) South, Qeynos, Merchant's, Square, Clock, Anon, cobbler's, ak'anon, looking, passage, leads · directions, greeting · variable |

## I05643

**Guard Weleth** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Weleth.lua)

NPC candidates 2079

**Inputs** · hail / crate \| take the crate of arrows / nesiff / arrows / lieutenant dagarok / trust

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Weleth.lua#L4) Weleth, Nagoh, Farewell, guardhouse, addition, supplies, keeping, stocked · greeting · variable |
| event\_say · 5 | e.message:findi("crate") and not e.message:findi("take the crate of arrows") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Weleth.lua#L6) \[Nesiff\] · Nesiff, South, Qeynos, fletchings, received, shipment, missing, arrows · directions, standing |
| event\_say · 7 | e.message:findi("nesiff") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Weleth.lua#L8) Nesiff, Tallaherd, Merchant's, Square, South, Qeynos, weapons, wooden, owns, shop · directions |
| event\_say · 9 | e.message:findi("arrows") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Weleth.lua#L10) \[Nesiff / Lieutenant Dagarok\] · Nesiff, Lieutenant, Dagarok, happened, invoice, crate, found, sends · gratitude • SummonItem Crate of Defective Arrows #13925 |
| event\_say · 12 | e.message:findi("lieutenant dagarok") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Weleth.lua#L13) \[do not trust\] · Lieutenant, Dagarok, North, Qeynos, difficult, officer, charge, along, trust · directions, standing |
| event\_say · 14 | e.message:findi("trust") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Weleth.lua#L15) Late, Lieutenant, Dagarok, Freeport, necromancer, suspected, witnessed, crumpled, innocent · hunt, standing |
| event\_trade · 22 | Slip of Parchment #18824 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Weleth.lua#L23) Qeynos, Lieutenant, Dagarok, careful, suspect, trusted, fellow, guards · gratitude, warning • Faction Guards of Qeynos #262 10 • Faction Antonius Bayle #219 10 • Faction Circle of Unseen Hands #223 -20 • Faction Corrupt Qeynos Guards #230 -20 • Faction Merchants of Qeynos #291 10 • AddEXP 8000 • GiveCash random\_cp, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 38 | e.wp == 8 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Guard_Weleth.lua#L39) Argh, returned, crate, needs, whole |

## I05644

**Hanns Krieghor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hanns_Krieghor.lua)

NPC candidates 2074

**Inputs** · hail / stanos / carson has a mole in the highpass

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18708) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hanns_Krieghor.lua#L13) Shh, Hanns, inventory, interior, training, looking, towards |
| event\_signal · 18 | e.signal == 1 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hanns_Krieghor.lua#L19) Prak, Karanas, Rujahn, Tahslek, information, recognize, evening, working, bandit · question • signal Zannsin\_Resdinet · 2085, 2 |
| event\_signal · 21 | e.signal == 2 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hanns_Krieghor.lua#L22) Hmmff, Anyway, Prak, Let's, pathetic, bandits, quickly, someone, nosing • signal Zannsin\_Resdinet · 2085, 3 |
| event\_signal · 24 | e.signal == 3 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hanns_Krieghor.lua#L25) Lomarc, Mermaid's, Lure, delivery, already, guards, laying, owner · trade • signal Renux\_Herkanor · 2033, 1 |
| event\_signal · 27 | e.signal == 4 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hanns_Krieghor.lua#L28) Finally, Send, Finish, Malka, Stanos, Shame, Circle, valuables, whatever, yourself, carcass, escaped · request, hunt, directions • signal Renux\_Herkanor · 2033, 2 |
| event\_say · 34 | e.message:findi("hail") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hanns_Krieghor.lua#L35) Hanns, along, fine |
| event\_say · 36 | e.message:findi("stanos") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hanns_Krieghor.lua#L38) Stanos, Herkanor, frustration, hightail, bastard, attack, inform · request, directions, conflict, question · variable |
| event\_say · 39 | e.message:findi("carson has a mole in the highpass") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hanns_Krieghor.lua#L40) \[I want him to send some of his men to Prak in Highpass\] · Arrgg, Carson, Sometimes, Zannsin, Prak, Highpass, practically, anything, control, useless, can't |
| event\_trade · 47 | Napkin From Crow's #18708 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hanns_Krieghor.lua#L48) Lucky, Remember, breathing, business, followed, yourself, crawler • SummonItem Second Hand Tunic\* #13501 • Faction Circle of Unseen Hands #223 100 • Faction Merchants of Qeynos #291 15 • Faction Corrupt Qeynos Guards #230 15 • Faction Guards of Qeynos #262 -15 • Faction Kane Bayle #273 10 • AddEXP 100 |
| event\_trade · 57 | Head of Stanos #28058 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hanns_Krieghor.lua#L58) done · gratitude · variable • SummonItem Fanged Skull Stiletto #7501 • Faction Circle of Unseen Hands #223 20 • AddEXP 50000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05645

**Hurrieta Ironforge** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hurrieta_Ironforge.lua)

NPC candidates 2038

**Inputs** · hail / tayla / weleana

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hurrieta_Ironforge.lua#L3) children, friends, rampant, estate, allow · standing, question |
| event\_say · 4 | e.message:findi("tayla") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hurrieta_Ironforge.lua#L5) Tayla, Ironforge |
| event\_say · 6 | e.message:findi("weleana") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hurrieta_Ironforge.lua#L7) Waleana, Brohan's, Brohan, better, horrid, sanity, things, moved |
| event\_waypoint\_arrive · 12 | e.wp == 22 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Hurrieta_Ironforge.lua#L13) growing, quite, roses |

## I05646

**Jaylia the Faithful** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jaylia_the_Faithful.lua)

NPC candidates 2053

**Inputs** · hail / holy knights / freeport / heretics / rodcet nife / realm of heroes / plan / healthy priests / refused / remaining brave soul / end

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jaylia_the_Faithful.lua#L3) \[Rodcet Nife / Holy Knights\] · Jaylia, Faithful, Raiston, Launa, Lightmist, Qeynos, Antonius, Bayle, Rodcet, Nife, Holy, Knights, protectors, daughter · greeting · variable |
| event\_say · 4 | e.message:findi("holy knights") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jaylia_the_Faithful.lua#L5) \[Freeport\] · Holy, Knights, Temple, Thunder, Life, Freeport, Truth, knowledge, provided, parents, amount, father · conflict |
| event\_say · 6 | e.message:findi("freeport") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jaylia_the_Faithful.lua#L7) \[heretics\] · Freeport, Qeynos, immediately, heretics, received, returned, created · directions, standing |
| event\_say · 8 | e.message:findi("heretics") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jaylia_the_Faithful.lua#L9) Erudite, Old, Paineel, Karana, Years, construction, experiments, practicing, completed, creations |
| event\_say · 10 | e.message:findi("rodcet nife") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jaylia_the_Faithful.lua#L11) \[Realm of Heroes\] · Rodcet, Nife, Prime, Healer, Realm, Heroes, place, sent |
| event\_say · 12 | e.message:findi("realm of heroes") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jaylia_the_Faithful.lua#L13) \[act of faithfulness\] · Realm, Heroes, Norrath, faithfulness, themselves, journeyed, destined, presence · directions, standing |
| event\_say · 14 | e.message:findi("plan") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jaylia_the_Faithful.lua#L15) \[healthy priests\] · themselves, remaining, spreading, struggled, warriors' · request, hunt |
| event\_say · 16 | e.message:findi("healthy priests") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jaylia_the_Faithful.lua#L17) \[refused\] · High, Priests, exception, realized, remained, stricken, traveled · directions |
| event\_say · 18 | e.message:findi("refused") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jaylia_the_Faithful.lua#L19) \[remaining brave souls\] · Rodcet, Nife, Prime, Healer, remaining, strength, suffered, warriors, reached · request |
| event\_say · 20 | e.message:findi("remaining brave soul") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jaylia_the_Faithful.lua#L21) \[end\] · continued, creatures, remaining, infected, warriors · hunt |
| event\_say · 22 | e.message:findi("end") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jaylia_the_Faithful.lua#L23) Realm, Heroes, Jaylia, Faithful, christened, silently, across, ground, looked |

## I05647

**Jracol Brestiage** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jracol_Brestiage.lua)

NPC candidates 2029

**Inputs** · hail / lovely night for a stroll / friend

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jracol_Brestiage.lua#L10) You'd, better, along, best |
| event\_say · 11 | e.message:findi("lovely night for a stroll") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jracol_Brestiage.lua#L12) \[friend\] · especially, friend, lovely, night, walk · question |
| event\_say · 14 | e.message:findi("friend") and proof == 1 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jracol_Brestiage.lua#L15) friend, memory, fuzzy, prove |
| event\_trade · 23 | proof == 2 and Bent Playing Card #13903 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Jracol_Brestiage.lua#L25) Circle, common, guards, nosing, seems, city · request • SummonItem Sealed Note For Knargon #18722 • Faction Carson McCabe #329 5 • Faction Coalition of Tradefolk Underground #336 5 • Faction Ring of Scale #304 -10 • Faction Highpass Guards #332 5 • Faction Merchants of Highpass #331 5 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05648

**Kane Bayle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Kane_Bayle.lua)

NPC candidates 2006

**Inputs** · hail / donate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Kane_Bayle.lua#L4) building, allowed, citizen, afraid, leave · greeting, standing |
| event\_say · 5 | e.message:findi("donate") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Kane_Bayle.lua#L6) Knights, Thunder, Qeynos, Perish, organiztion, contibute, esteemed, crumble, thought · question • SummonItem Donation #13293 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05649

**Knargon Lanenda** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua)

NPC candidates 2072

**Inputs** · hail / freeport / faydwer / jracol / carson / shipment / courier

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 3 | e.wp == 2 | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua#L4) Pelshia, business, how's · question • signal Pelshia\_Thuxpire · 2073, 1 |
| event\_waypoint\_arrive · 6 | e.wp == 7 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua#L7) Looking, delightful, gorgeous · question |
| event\_waypoint\_arrive · 8 | e.wp == 18 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua#L9) Pelshia, Renux, Zan, Knargman, telling, giving, ladies, piece, she's • signal Zannsin\_Resdinet · 2085, 1 |
| event\_signal · 15 | e.signal == 1 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua#L16) tonight, stroll, docks · question • signal Pelshia\_Thuxpire · 2073, 2 |
| event\_say · 22 | e.message:findi("hail") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua#L23) \[Freeport / Faydwer\] · What's, Knargon, Lanenda, Freeport, Faydwer, importing, business, couple, months, you've · question |
| event\_say · 24 | e.message:findi("freeport") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua#L25) thing, it's |
| event\_say · 26 | e.message:findi("faydwer") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua#L27) thing, it's |
| event\_say · 28 | e.message:findi("jracol") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua#L29) \[Carson\] · Carson, certainly, nothing, trouble, likes, he's |
| event\_say · 30 | e.message:findi("carson") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua#L31) \[Highpass Hold / Hanns\] · Carson, Highpass, Hold, Hanns, business, fortress, control, dealing, called · question |
| event\_say · 32 | e.message:findi("shipment") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua#L33) \[courier / Lovely night for a stroll\] · Casually, Lovely, followed, shipment, certain, courier, outside · request • SummonItem Bent Playing Card #13903 |
| event\_say · 35 | e.message:findi("courier") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua#L36) \[McCabe\] · Racol, shipment, courier, j'racol, nothing, usually · standing |
| event\_trade · 43 | Sealed Note For Knargon #18722 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Knargon_Lanenda.lua#L44) \[Carson has a mole in the Highpass\] · Hmm, Carson, Hanns, Highpass, problem', costing, better, guards, little • Faction Circle of Unseen Hands #223 5 • Faction Corrupt Qeynos Guards #230 5 • Faction Kane Bayle #273 5 • Faction Merchants of Qeynos #291 -10 • Faction Guards of Qeynos #262 -10 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05650

**Lashun Novashine** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Lashun_Novashine.lua)

NPC candidates 2032

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reward\_bone\_chips · - | — | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Lashun_Novashine.lua#L4) Bertoxxulous, Rodcet, healing, remains, minion, worthy, offer · directions, standing |
| reward\_bone\_chips · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Lashun_Novashine.lua#L5) Prime, Healer, light, scars, young, wash · standing |
| reward\_bone\_chips · - | — | CastSpell 17, player.ID |
| reward\_bone\_chips · - | — | Faction Priests of Life #341 2 |
| reward\_bone\_chips · - | — | Faction Knights of Thunder #280 2 |
| reward\_bone\_chips · - | — | Faction Guards of Qeynos #262 2 |
| reward\_bone\_chips · - | — | Faction Bloodsabers #221 -2 |
| reward\_bone\_chips · - | — | Faction Antonius Bayle #219 2 |
| reward\_bone\_chips · - | — | AddEXP 12 |
| reward\_two\_gold · - | — | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Lashun_Novashine.lua#L17) Temple, Life, Rodcet, Nife, donation, cleanse, body, ills · gratitude |
| reward\_two\_gold · - | — | Faction Priests of Life #341 2 |
| reward\_two\_gold · - | — | Faction Knights of Thunder #280 2 |
| reward\_two\_gold · - | — | Faction Guards of Qeynos #262 2 |
| reward\_two\_gold · - | — | Faction Bloodsabers #221 -2 |
| reward\_two\_gold · - | — | Faction Antonius Bayle #219 2 |
| reward\_two\_gold · - | — | AddEXP 12 |
| event\_say · 28 | e.message:findi("hail") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Lashun_Novashine.lua#L29) Lashun, Novashine, Rodcet, Nife, Prime, Healer, Norrath, difficult, preserve, willing, corner, humble · variable |
| event\_waypoint\_arrive · 34 | e.wp == 13 or e.wp == 14 or e.wp == 15 | [L35 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Lashun_Novashine.lua#L35) Cease, Temple, Life, Rodcet, Nife, salvation, conflict, endless, awaits, glory · directions |
| event\_waypoint\_arrive · 36 | e.wp == 57 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Lashun_Novashine.lua#L37) Qeynos, Seek, Prime, Healer, Rodcet, Nife, Temple, Life, adventurer, redemption, salvation, glorious, chaotic · directions, greeting, question |
| event\_trade · 44 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | reward\_bone\_chips reward\_bone\_chips e • reward\_bone\_chips reward\_bone\_chips e |
| event\_trade · 47 | Bone Chips #13073 + Bone Chips #13073 | reward\_bone\_chips reward\_bone\_chips e |
| event\_trade · 49 | gold 2 | reward\_two\_gold reward\_two\_gold e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05651

**Leanon Ruksey** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Leanon_Ruksey.lua)

NPC candidates 2123

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Leanon_Ruksey.lua#L4) Leanon, Ruksey, League, Antonican, Bards, Qeynos, Chapter, Anyway, goings-on, chatting, careful, usually, coming · warning |
| event\_trade · 11 | Jusean's Report Request #18020 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Leanon_Ruksey.lua#L12) Say, Wind, Spirit's, Song, wouldn't, fellows, reports, travels, friend · greeting, question · variable • SummonItem Leanon's Report #18024 • Faction League of Antonican Bards #284 2 • Faction Knights of Truth #281 2 • Faction Guards of Qeynos #262 2 • Faction Ring of Scale #304 -2 • Faction Mayong Mistmoore #285 -2 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05652

**Lieutenant Dagarok** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Lieutenant_Dagarok.lua)

NPC candidates 2020

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Lieutenant_Dagarok.lua#L4) Leave, pathetic, disturb, people, lives, dare · standing |
| event\_trade · 11 | Slip of Parchment #18824 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Lieutenant_Dagarok.lua#L14) Hmmm, Weleth, Commander, Kane's, appreciation, attention, difficult, following, bringing · request, question • Faction Corrupt Qeynos Guards #230 10 • Faction Guards of Qeynos #262 -20 • Faction Kane Bayle #273 10 • Faction Circle of Unseen Hands #223 10 • Faction Bloodsabers #221 10 • AddEXP 32000 • GiveCash random\_copper, random\_silver, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05653

**LuSun** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/LuSun.lua)

NPC candidates 2077

**Inputs** · hail / tomer instogle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | player:HasItem(18712) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/LuSun.lua#L12) Silent, Fist, incredible, inventory, traveller, bearings, training · greeting |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/LuSun.lua#L18) Sun, Guild, Master, Silent, Fist, Clan, perfection, lu'sun, train, body, goal · greeting |
| event\_say · 19 | e.message:findi("tomer instogle") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/LuSun.lua#L20) Tomer, Seta, someone, needs · directions, question |
| event\_trade · 27 | Note with Fist Insignia #18712 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/LuSun.lua#L28) Silent, Fist, Clan, Brother, Esrinap, introduce, lifestyle, devotion, lifelong, training · greeting • SummonItem Torn Cloth Tunic\* #13507 • Faction Silent Fist Clan #309 100 • Faction Knights of Thunder #280 15 • Faction Ashen Order #361 15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05654

**Moodoro Finharn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua)

NPC candidates 2040

**Inputs** · hail / testament of vanear / ran / page 34 / tonic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua#L5) Especially, Crow's, Although, traveler, shadier, fellow, places, crowd · greeting |
| event\_say · 6 | e.message:findi("testament of vanear") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua#L7) Moodoro, Testament, Vanear, knowledge, course, little, pieces, heard · trade |
| event\_say · 8 | e.message:findi("ran") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua#L9) Ran, Flamespinner, Highpass, Hold, librarian |
| event\_say · 10 | e.message:findi("page 34") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua#L11) 34, Pretty, Ante, 4, Let's, important, someone, jester, really, smart · request, trade, question |
| event\_say · 12 | e.message:findi("tonic") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua#L13) Erud's, Erudin, merchant, sells, tonic, water |
| event\_waypoint\_arrive · 18 | e.wp == 6 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua#L19) feel • signal Flynn\_Merrington · 2091, 1, 1 |
| event\_signal · 27 | e.wp == 14 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua#L28) Ooooh, Bllaughhh, Ooh, tonic |
| event\_trade · 35 | Erud's Tonic #13118 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua#L36) returned, little, return, maker · request, gratitude • Faction Crimson Hands #233 20 • Faction High Council of Erudin #266 20 • Faction Heretics #265 -20 • Faction High Guard of Erudin #267 20 • AddEXP 200 • GiveCash 1, 0, 0, 0 |
| event\_trade · 44 | Jester #13994 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua#L45) Lucky, Even, together, fiction, nothing, hoping, really • SummonItem Page 34 of a Book #13836 |
| event\_trade · 48 | gold 4 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua#L51) question • SummonItem variable random\_card |
| event\_trade · 53 | gold 2 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua#L54) \[Ran\] · 30, 34, Ran, bindings, garbage, missing, nothing, ripped • SummonItem Testament of Vanear #17918 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | [L62 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Moodoro_Finharn.lua#L62) corpse, i'll, says · variable |

## I05655

**Nax Ghruna** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nax_Ghruna.lua)

NPC candidates 2061

**Inputs** · stanos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nax_Ghruna.lua#L5) That's, You're, outta, swine |
| event\_say · 9 | e.message:findi("stanos") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nax_Ghruna.lua#L10) Hanns, Stanos, Renux, somewhere, actually, everyone, column, intact · question · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nax_Ghruna.lua#L20) comrades, avenge, death · hunt, conflict |

## I05656

**Nerissa Clothspinner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nerissa_Clothspinner.lua)

NPC candidates 2036

**Inputs** · hail / sister / deliver a note / rumors / fear / guardian

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 3 | e.wp == 17 | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nerissa_Clothspinner.lua#L4) sister, show · question |
| event\_waypoint\_arrive · 5 | e.wp == 43 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nerissa_Clothspinner.lua#L6) Bartender, water |
| event\_say · 15>16 | e.message:findi("deliver a note") → player.Level \< 4 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nerissa_Clothspinner.lua#L17) discuss, person, things, world, young |
| event\_say · 15>18 | e.message:findi("deliver a note") → player.Level \> 65 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nerissa_Clothspinner.lua#L19) stature, trivial, trouble, person, talk |
| event\_say · 15>20 | e.message:findi("deliver a note") → otherwise | SummonItem Tattered Note #18801 |
| event\_trade · 36 | Monogrammed Cloth #13302 | SummonItem Tattered Note #18862 • Faction Merchants of Qeynos #291 1 • Faction Circle of Unseen Hands #223 -1 • Faction Antonius Bayle #219 1 • Faction Coalition of Tradefolk #229 1 • Faction Guards of Qeynos #262 1 • AddEXP 3000 • GiveCash 0, 10, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05657

**Nixx Darkpaw** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nixx_Darkpaw.lua)

NPC candidates 2127

Source text matches [T03689](../../zones/qeynos2/t-qeynos2.md#t03689). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I05658

**Nomsoe Jusagta** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nomsoe_Jusagta.lua)

NPC candidates 2088

**Inputs** · hail / disciple of life / deliver a flask

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nomsoe_Jusagta.lua#L4) \[new disciple of life\] · Temple, Life, attended, disciple, healing, welcome, within · greeting |
| event\_say · 5 | e.message:findi("disciple of life") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nomsoe_Jusagta.lua#L6) \[deliver a flask\] · Prime, Healer, Remember, Disease, Within, Qeynos, follower, acolyte, deliver, enemies, defend · request, directions |
| event\_say · 7 | e.message:findi("deliver a flask") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Nomsoe_Jusagta.lua#L8) Knights, Thunder, Plains, Karana, Brother, Estle, Follow, alongside, followers, requested, acolytes, blessed · request • SummonItem Blessed Oil Flask #13910 |

## I05659

**Pelshia Thuxpire** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Pelshia_Thuxpire.lua)

NPC candidates 2073

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Pelshia_Thuxpire.lua#L3) Heya, anything, deal |
| event\_signal · 8 | e.signal == 1 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Pelshia_Thuxpire.lua#L9) Knargon, fine · question • signal Knargon\_Lanenda · 2072, 1 |
| event\_signal · 11 | e.signal == 2 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Pelshia_Thuxpire.lua#L12) catch, i'll · question |

## I05660

**Phin Esrinap** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua)

NPC candidates 2075

**Inputs** · hail / headbands / Tomer Instogle / konem / supplies / gnoll / white headband \| training headband / yellow headband / orange headband

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| say\_low\_faction · - | — | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L10) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L15) \[headbands\] · Phin, Practice, That's, responsibility, completing, abilities, headbands, advance · gratitude, greeting |
| event\_say · 16 | e.message:findi("headbands") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L17) \[White Headband / Yellow Headband / Orange Headband\] · White, Headband, Yellow, Orange, Togahn, Red, Purple, Blue, Headbands, members, elder, gives, newer · request |
| event\_say · 18 | e.message:findi("Tomer Instogle") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L19) Tomer, Seta, someone, needs · directions, question |
| event\_say · 20 | e.message:findi("konem") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L21) \[supplies\] · Konem, retrieve, returned, supplies, sent • SummonItem Message to Konem #18921 |
| event\_say · 23 | e.message:findi("supplies") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L24) Konem, supplies, message · request, directions • SummonItem Message to Konem #18921 |
| event\_say · 26 | e.message:findi("gnoll") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L27) Qeynos, constantly, attacking, creatures, citizens, innocent |
| event\_say · 28>29 | has\_headband\_faction(e) → e.message:findi("white headband") or e.message:findi("training headband") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L30) \[gnoll\] · Beginning, bringing, headband, students, training, slaying |
| event\_say · 28>31 | has\_headband\_faction(e) → e.message:findi("yellow headband") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L32) \[training headband\] · Qeynos, Hills, headband, inhabits, students, training, awarded · request |
| event\_say · 28>33 | has\_headband\_faction(e) → e.message:findi("orange headband") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L34) \[yellow headband\] · Qeynos, Blackburrow, Silent, Fist, Clan, stronghold, creatures, difficult, constant, headband · request, conflict |
| event\_say · 36 | otherwise | say\_low\_faction say\_low\_faction e |
| event\_trade · 44 | Grathin's Invoice #18922 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L45) Karanas, Something, Anyway, Here's, delivering, innocent, bandits, getting, message · gratitude · variable • SummonItem Water Flask #13006 • Faction Silent Fist Clan #309 5 • Faction Guards of Qeynos #262 1 • Faction Ashen Order #361 1 • AddEXP 1500 |
| event\_trade · 52 | not has\_headband\_faction(e) | say\_low\_faction say\_low\_faction e |
| event\_trade · 54 | Gnoll Pup Scalp #13789 + Gnoll Pup Scalp #13789 + Gnoll Pup Scalp #13789 + Gnoll Pup Scalp #13789 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L55) Wear, Sun, headband, training, lu'sun, honor, proud · variable • SummonItem White Headband #10110 • Faction Silent Fist Clan #309 25 • Faction Guards of Qeynos #262 3 • Faction Ashen Order #361 1 • AddEXP 100 |
| event\_trade · 62 | Putrid Rib Bone #13722 + Putrid Rib Bone #13722 + Putrid Rib Bone #13722 + White Headband #10110 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L63) Silent, Fist, Clan, headband, promised, courage, heroism, present · gratitude · variable • SummonItem Yellow Headband #10111 • Faction Silent Fist Clan #309 50 • Faction Guards of Qeynos #262 7 • Faction Ashen Order #361 2 • AddEXP 200 |
| event\_trade · 70 | Blackburrow Gnoll Pelt #13027 + Blackburrow Gnoll Pelt #13027 + Blackburrow Gnoll Skin #13028 + Yellow Headband #10111 | [L71 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Phin_Esrinap.lua#L71) Silent, Fist, Clan, headband, members, present, finest, mighty · variable • SummonItem Orange Headband #10112 • Faction Silent Fist Clan #309 50 • Faction Guards of Qeynos #262 7 • Faction Ashen Order #361 2 • AddEXP 300 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05686

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 7 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/player.lua#L8) Drun, Vorwig, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |
| event\_enter\_zone · 11 | NPC:HasItem(9816) | signal a\_gruff\_voice · 2134, 1 |
| event\_enter\_zone · 11>13 | NPC:HasItem(9816) → client.valid | MovePC 2, -1096, 1262, 3, 0 |
| event\_death · 21 | NPC:HasItem(9816) | NukeItem Sealed Silver Package #9816 |

## I05661

**Priestess Caulria** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Caulria.lua)

NPC candidates 2090

**Inputs** · hail / serve the prime healer \| serve the rodcet nife \| serve rodcet nife / prime healer \| rodcet nife / contemplation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Caulria.lua#L9) \[Prime Healer / serve Rodcet Nife\] · Temple, Life, Prime, Healer, Rodcet, Nife, sustaining, followers, interest, presence, welcome · greeting, question |
| event\_say · 10>11 | e.message:findi("serve the prime healer") or e.message:findi("serve the rodcet nife") or e.message:findi("serve rodcet nife") → fac \< 5 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Caulria.lua#L12) Prime, Healer, Qeynos, Temple, Life, surrounding, terrirories, commanded, creatures, encounter · request, hunt |
| event\_say · 10>13 | e.message:findi("serve the prime healer") or e.message:findi("serve the rodcet nife") or e.message:findi("serve rodcet nife") → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Caulria.lua#L14) Temple, Life, entrusted, delicate, members, friend, matter |
| event\_say · 16 | e.message:findi("prime healer") or e.message:findi("rodcet nife") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Caulria.lua#L17) \[serve the Prime Healer / need more time for contemplation\] · Prime, Healer, Rodcet, Nife, Him, contemplation, creature, breathe, living, every · question |
| event\_say · 18 | e.message:findi("contemplation") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Caulria.lua#L19) Sometimes, understand, deities, filled, person, false |
| temple\_factions · - | — | Faction Antonius Bayle #219 1 |
| temple\_factions · - | — | Faction Guards of Qeynos #262 2 |
| temple\_factions · - | — | Faction Bloodsabers #221 -1 |
| temple\_factions · - | — | Faction Knights of Thunder #280 1 |
| temple\_factions · - | — | Faction Priests of Life #341 5 |
| event\_trade · 35 | Diseased Wolf Pelt #13949 |  |
| event\_trade · 35>36 | Diseased Wolf Pelt #13949 → fac \< 8 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Caulria.lua#L37) Bertoxxulous, Prime, Healer, favorably, tainted, bitten, thanks, beast · gratitude, conflict • CastSpell 213, player.ID • temple\_factions temple\_factions e • AddEXP 13658 |
| event\_trade · 35>43 | Diseased Wolf Pelt #13949 → otherwise | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Caulria.lua#L44) Temple, Life, entrusted, delicate, members, friend, matter • SummonItem Diseased Wolf Pelt #13949 |
| event\_trade · 47 | Putrid Bear Hide #13298 |  |
| event\_trade · 47>48 | Putrid Bear Hide #13298 → fac \< 8 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Caulria.lua#L49) Treefolk, adventurers, difficult, devotion, personal, disease · hunt, gratitude • CastSpell 213, player.ID • SummonItem Spell: Endure Disease #15226 • temple\_factions temple\_factions e • AddEXP 21626 • GiveCash 1, 0, 1, 2 |
| event\_trade · 47>56 | Putrid Bear Hide #13298 → otherwise | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Caulria.lua#L57) Temple, Life, entrusted, delicate, members, friend, matter • SummonItem Putrid Bear Hide #13298 |
| event\_trade · 60 | Fleshy Orb #13950 |  |
| event\_trade · 60>61 | Fleshy Orb #13950 → fac \< 5 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Caulria.lua#L62) Qeynos, Freeport, Lorme, Tredore, Show, Outfit, surrounding, increase, yourself, expense, explain · request, trade, standing • SummonItem Fleshy Orb #13951 • temple\_factions temple\_factions e • AddEXP 500 • GiveCash 0, 0, 6, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05662

**Priestess Jahnda** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Jahnda.lua)

NPC candidates 2078

**Inputs** · hail / blessed oil / hayle mool / paw

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18714) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Jahnda.lua#L13) Rodcet, Priestess, Jahnda, Read, inventory, bearings, training, etheral, healing · greeting |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Jahnda.lua#L19) Temple, Life, Rodcet, Nife, Prime, Healer, High, Priestess, Jahnda, paladins, training, carried, priests, require · greeting |
| event\_say · 20 | e.message:findi("blessed oil") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Jahnda.lua#L21) Nomsoe, Jusagta, Brother, Estle, distribute, blessed, needs, speak, life |
| event\_say · 22 | e.message:findi("hayle mool") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Jahnda.lua#L23) \[Plains of Karana / Splitpaw clan\] · Brother, Hayle, Mool, Rodcet, Nife, Recently, Plains, Karana, Splitpaw, befriend, prisoner, clerics, convert, anyone |
| event\_say · 24 | e.message:findi("paw") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Jahnda.lua#L25) Paw, Plains, Karana, Blackburrow, somewhere, brothers, located, burrow, gnolls |
| event\_trade · 31 | Tattered Note #18714 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Jahnda.lua#L32) Temple, Life, Jahnda, High, Priestess, Clerics, Nife, Wear, Tonmerk, Plorsin, Nomsoe, Jusagta, Prime, Healer · greeting • SummonItem Faded Tunic\* #13506 • Faction Priests of Life #341 100 • Faction Knights of Thunder #280 30 • Faction Guards of Qeynos #262 50 • Faction Bloodsabers #221 -25 • Faction Antonius Bayle #219 15 • AddEXP 100 |
| event\_trade · 41 | PrayerBeads #13911 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Jahnda.lua#L42) Hayle, Mool, Splitpaw, Clan, Karana, captured, terrible, belongs, summons, speak · directions • SummonItem Temple Summons #18927 |
| event\_trade · 44 | Pouch of Evidence #13724 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Priestess_Jahnda.lua#L45) Excellent, Prime, Healer, Antonious, Qeynos, Bloodsabers, protection, convince, evidence, guidance, destroy · hunt, directions • Faction Priests of Life #341 50 • Faction Knights of Thunder #280 15 • Faction Guards of Qeynos #262 25 • Faction Bloodsabers #221 -12 • Faction Antonius Bayle #219 7 |
| event\_trade · 44>52 | Pouch of Evidence #13724 → reward\_roll \<= 15 | QuestReward Potion of Light Healing #14007 · XP 16000 · coin 0c 0s 5g 0p |
| event\_trade · 44>54 | Pouch of Evidence #13724 → reward\_roll \<= 22 | QuestReward Potion of Disease Warding #14003 · XP 16000 · coin 0c 0s 5g 0p |
| event\_trade · 44>56 | Pouch of Evidence #13724 → reward\_roll == 23 | QuestReward Shield of Nife #13720 · XP 16000 · coin 0c 0s 5g 0p |
| event\_trade · 44>58 | Pouch of Evidence #13724 → otherwise | QuestReward Skullcap of Rodcet Nife #13723 · XP 16000 · coin 0c 0s 5g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05663

**Quinon Hulleaf** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Quinon_Hulleaf.lua)

NPC candidates 2027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Jusean's Report Request #18020 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Quinon_Hulleaf.lua#L7) Say, Wind, Spirit's, Song, fellows, reports, travels, friend, safe · greeting · variable • SummonItem Quinon's Report #18025 • Faction League of Antonican Bards #284 2 • Faction Knights of Truth #281 2 • Faction Guards of Qeynos #262 2 • Faction Ring of Scale #304 -2 • Faction Mayong Mistmoore #285 -2 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05664

**Reldin Harkolis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua)

NPC candidates 2056

**Inputs** · hail / secret / gear / boot / bracer / cap / glove / legging / sleeve / tunic / next job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua#L6) \[secrets\] · Circle, Unseen, Hands, Neither, organization, undertakings, passageways, catacombs, borders · greeting · variable |
| event\_say · 7 | e.message:findi("secret") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua#L8) \[gear\] · Circle, Hans, Qeynos, Guard, Antonius, Bayle, organization, association, significant, discovered, profession · directions |
| event\_say · 9 | e.message:findi("gear") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua#L10) \[Gloves / Boots / Bracer / Cap / Leggings / Sleeves / Tunic / next job\] · Curing, Kit, Sturdy, Workmans, Gloves, Boots, Bracer, Cap, Leggings, Sleeves, Tunic, inconspicuous, materials, outfitted · request, question • SummonItem Curing Kit #17125 |
| event\_say · 12 | e.message:findi("boot") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua#L13) \[silk thread\] · Sturdy, Workmans, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, whiskers, combine, require • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 15 | e.message:findi("bracer") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua#L16) \[silk thread\] · Sturdy, Workmans, Bracer, Curing, Kit, Tattered, Wristband, Pattern, components, necessary, whiskers, combine, require • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 18 | e.message:findi("cap") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua#L19) \[silk thread\] · Sturdy, Workmans, Cap, Curing, Kit, Tattered, Coif, Pattern, components, necessary, combine, require, myotis • SummonItem Tattered Cap Pattern #19555 |
| event\_say · 21 | e.message:findi("glove") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua#L22) \[silk thread\] · Sturdy, Workmans, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, whiskers, combine, require • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 24 | e.message:findi("legging") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua#L25) \[silk thread\] · Sturdy, Workmans, Leggings, Curing, Kit, Tattered, Pant, Pattern, components, necessary, combine, quality, require • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 27 | e.message:findi("sleeve") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua#L28) \[silk thread\] · Sturdy, Workmans, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, combine, quality, require • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 30 | e.message:findi("tunic") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua#L31) \[silk thread\] · Sturdy, Workmans, Tunic, Curing, Kit, Tattered, Pattern, components, necessary, combine, quality, require • SummonItem Tattered Tunic Pattern #19556 |
| event\_say · 33 | e.message:findi("next job") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua#L34) Qeynos, Guardsman, Guard, Gregor, West, Karanas, intercepted, eventually, patrolling, possession, currently · request, directions |
| event\_trade · 41 | Message in Thieves Cant #19942 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Reldin_Harkolis.lua#L42) Excellent, Rusty, Unseen, Hands, Dagger, accomplished, sharpening, unfamiliar, finishing, fortunate · request • SummonItem Rusty Unseen Hands Dagger #19943 |
| event\_trade · 45 | Sharpened Unseen Hands Dagger #19944 + Gnoll Fang #13915 + Large King Snake Skin #19945 | SummonItem Dagger of Unseen Hands #20266 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05665

**Renux Herkanor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Renux_Herkanor.lua)

NPC candidates 2033

**Inputs** · hail / stanos / meet him behind the mermaid \| meet lomarc / lomarc / mermaid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Renux_Herkanor.lua#L8) browsing · question |
| event\_say · 9 | e.message:findi("stanos") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Renux_Herkanor.lua#L10) Forget, Leave, mentioned, choices, shaken, looks · standing, question · variable |
| event\_say · 11 | e.message:findi("meet him behind the mermaid") or e.message:findi("meet lomarc") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Renux_Herkanor.lua#L12) Hmm, Lomarc, smuggler, anyways, nothing, package, payment · request, question • SummonItem Lomarc's Payment #18793 |
| event\_say · 14 | e.message:findi("lomarc") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Renux_Herkanor.lua#L15) \[meet him behind the Mermaid's Lure\] · Lomarc, Odus, Mermaid's, Lure, smuggler, package, someone, tonight, behind · question |
| event\_say · 16 | e.message:findi("mermaid") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Renux_Herkanor.lua#L17) Mermaid's, Lure, Qeynos, Lomarc, tonight, behind, laying, docks, down |
| event\_trade · 24 | Kerran Doll #13716 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Renux_Herkanor.lua#L25) Lomarc, Heh, merchants, deserved, shipment, emerald, payment · request, question • Faction Circle of Unseen Hands #223 10 • Faction Merchants of Qeynos #291 -10 • Faction Corrupt Qeynos Guards #230 10 • Faction Guards of Qeynos #262 -10 • Faction Kane Bayle #273 10 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 39 | e.wp == 3 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Renux_Herkanor.lua#L40) Lomarc, Odus, anything, supposed, getting, nights, heard · question • signal Hanns\_Krieghor · 2074, 3 |
| event\_waypoint\_arrive · 42 | e.wp == 4 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Renux_Herkanor.lua#L43) Hanns, Donovan's, Stanos, Karanas, Malka, Rale, cornered, haven't, swears, boys, gang • signal Hanns\_Krieghor · 2074, 4 |
| event\_signal · 49 | e.signal == 1 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Renux_Herkanor.lua#L50) \[Lomarc / Mermaid's Lure\] · Lomarc, Mermaid's, Lure, someone, tonight, behind, i'll, meet |
| event\_signal · 51 | e.signal == 2 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Renux_Herkanor.lua#L52) Father, reunions, chuckle, mention, family, really · question |

## I05666

**Rineval Talyas** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Rineval_Talyas.lua)

NPC candidates 2041

**Inputs** · hail / scribe / told me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Rineval_Talyas.lua#L4) greeting · variable |
| event\_say · 5 | e.message:findi("scribe") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Rineval_Talyas.lua#L6) strangely, looks, told · question · variable |
| event\_say · 7 | e.message:findi("told me") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Rineval_Talyas.lua#L9) 1000, blessing, donation, platinum, offered, needed · request, directions, trade |
| event\_trade · 16 | Torn, Burnt Book #19071 + Torn, Frost-covered Book #19070 + platinum 1000 | SummonItem Book of Scale #18302 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05667

**Rodgar the Tall** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Rodgar_the_Tall.lua)

NPC candidates 2064

**Inputs** · hail / treant wood / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Rodgar_the_Tall.lua#L4) footwear · greeting · variable |
| event\_say · 5 | e.message:findi("treant wood") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Rodgar_the_Tall.lua#L6) \[favor\] · Treant, Wood, months, favor, stock, trade, talk · question |
| event\_say · 7 | e.message:findi("favor") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Rodgar_the_Tall.lua#L8) Treant, Wood, Odus, Pearl, Erudin, Pearls, surrounding, thought, second, waters, four |
| event\_trade · 15 | Pearl of Odus #13878 + Pearl of Odus #13878 + Pearl of Odus #13878 + Pearl of Odus #13878 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Rodgar_the_Tall.lua#L16) Wonderful, battling, treant, safer • SummonItem Wooden Shards #13824 • Faction Merchants of Qeynos #291 10 • Faction Circle of Unseen Hands #223 -10 • Faction Antonius Bayle #219 10 • Faction Coalition of Tradefolk #229 10 • Faction Guards of Qeynos #262 10 • AddEXP 2432 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05668

**Roesager Thusten** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Roesager_Thusten.lua)

NPC candidates 2059

**Inputs** · hail / prime healer / bertoxxulous / death and disease \| brings disease \| plaguebringers / proof / temple of life / niclaus

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Roesager_Thusten.lua#L6) Roesager, Thusten, Paladin, Life, Prime, Healer, Norrath, destroy, disease, servant, death, loyal · request, hunt, directions, greeting, conflict · variable |
| event\_say · 7 | e.message:findi("prime healer") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Roesager_Thusten.lua#L8) Rodcet, Nife, Prime, Healer, Bertoxxulous, Norrath, Temple, Life, dedicated, released, resist, death, decay · conflict |
| event\_say · 9 | e.message:findi("bertoxxulous") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Roesager_Thusten.lua#L10) Bertoxxulous, Plane, Disease, Norrath, Qeynos, followers, spreading, creature, already, across |
| event\_say · 11 | e.message:findi("death and disease") or e.message:findi("brings disease") or e.message:findi("plaguebringers") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Roesager_Thusten.lua#L12) Plaguebringers, Bertoxxulous, Qeynos, followers, operates, believe, disease, proof |
| event\_say · 13 | e.message:findi("proof") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Roesager_Thusten.lua#L14) Someone, Plaguebringer, Qeynos, Temple, Life, influence, searching, spreading, suspected, anything · request, directions |
| event\_say · 15 | e.message:findi("temple of life") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Roesager_Thusten.lua#L16) Temple, Life, Prime, Healer, North, Qeynos, Enter, Pool, Jahnda, dedicated, magically, glowing, appear, inside · directions |
| event\_say · 17>18 | e.message:findi("niclaus") → player:GetFaction(NPC) \< 5 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Roesager_Thusten.lua#L19) Niclaus, Ressinn, Qeynos, Hills, Jahnda, appreciated, investigate, sightings, continue, paladins · request, question • SummonItem Note to Niclaus #18970 |
| event\_say · 17>21 | e.message:findi("niclaus") → otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Roesager_Thusten.lua#L22) Temple, Life, entrusted, delicate, members, friend, matter |
| event\_trade · 29 | Sealed Letter #18802 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Roesager_Thusten.lua#L30) Rodcet, Temple, Life, Plaguebringer, searching, against, praised, behalf, reward · gratitude • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 10 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -10 • Faction Antonius Bayle #219 10 • GiveCash 0, 3, 0, 0 • SummonItem Potion of Light Healing #14007 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05669

**Sabnie Blagard** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sabnie_Blagard.lua)

NPC candidates 2083

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sabnie_Blagard.lua#L4) Crow's, Qeynos, recommend, traveler, special, thirsty, trying · greeting |
| event\_waypoint\_arrive · 11 | e.wp == 10 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sabnie_Blagard.lua#L12) someone, order · question • signal Tubal\_Weaver · 2062, 1 |
| event\_waypoint\_arrive · 14 | e.wp == 18 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sabnie_Blagard.lua#L15) Tubal, doesn't, suspect, thing, poor • signal Crow · 2063, 3 |
| event\_signal · 26 | e.signal == 1 and xloc == 368 and yloc == 82 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sabnie_Blagard.lua#L27) See source • signal Crow · 2063, 1 |
| event\_signal · 29 | e.signal == 2 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sabnie_Blagard.lua#L30) Fine, creeps, gives • signal Crow · 2063, 2 |
| event\_signal · 32 | e.signal == 3 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sabnie_Blagard.lua#L33) clueless, missed, i've • signal Tubal\_Weaver · 2062, 2 |
| event\_signal · 35 | e.signal == 4 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sabnie_Blagard.lua#L36) anything, happened, careful · warning • signal Tubal\_Weaver · 2062, 3 |
| event\_signal · 38 | e.signal == 5 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sabnie_Blagard.lua#L39) That's, Nothing, little, weird, worry, he's • signal Tubal\_Weaver · 2062, 4 |
| event\_signal · 41 | e.signal == 6 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sabnie_Blagard.lua#L42) Hee |

## I05670

**Seta Bakindo** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Seta_Bakindo.lua)

NPC candidates 2086

**Inputs** · hail / Tomer Instogle \| I have rescued Tomer Instogle / find him / I have rescued Tomer Instogle \| I found Tomer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Seta_Bakindo.lua#L14) \[Tomer Instogle\] · Master, Seta, Silent, Fist, Clan, Tomer, Instogle, currently, deadlier, mastered, recruits, strength · greeting, question |
| event\_say · 15 | e.message:findi("Tomer Instogle") and not e.message:findi("I have rescued Tomer Instogle") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Seta_Bakindo.lua#L16) \[find him\] · Tomer, starting, haven't, someone, really, heard · directions, question |
| event\_say · 17 | e.message:findi("find him") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Seta_Bakindo.lua#L18) Qeynos, Gates, Seta, brothers, reported, haven't, defend, report · directions • set\_global "FindTomer", "1", 1, "M30" |
| event\_say · 20>21 | e.message:findi("I have rescued Tomer Instogle") or e.message:findi("I found Tomer") → qglobal(e, "SetaTomer") == "1" or qglobal(e, "SetaTomer") == 1 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Seta_Bakindo.lua#L22) Tomer, thought, young, last, seen, we'd · variable • set\_global "FindTomer", "2", 1, "M30" • delete\_global "SetaTomer" |

## I05671

**Sneed Galliway** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sneed_Galliway.lua)

NPC candidates 2067

**Inputs** · hail / problem / ronn castekin / tax collection

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sneed_Galliway.lua#L11) \[problem\] · Sneed, Galliway, Qeynos, adventurers, merchant, citizen, general, problem · greeting · variable |
| event\_say · 12 | e.message:findi("problem") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sneed_Galliway.lua#L13) Shhh, diseased, digging, killing, problem, rations · request |
| event\_say · 14 | e.message:findi("ronn castekin") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sneed_Galliway.lua#L15) Ronn, Full, aqueducts, dangerous, recognize, swimming, dressed · directions, standing, question |
| event\_say · 16 | e.message:findi("tax collection") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sneed_Galliway.lua#L17) Vicus, convince, better, paying, heck · question · variable • SummonItem Galliway's Tax Payment #13172 • Faction Merchants of Qeynos #291 -10 |
| event\_trade · 26 | Rat Head #13717 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Sneed_Galliway.lua#L27) ratslayer, promised, between, regular, person · gratitude • SummonItem pool Dagger #7001 \| Water Flask #13006 \| Torch #13002 • Faction Merchants of Qeynos #291 5 • Faction Circle of Unseen Hands #223 -10 • Faction Antonius Bayle #219 5 • Faction Coalition of Tradefolk #229 5 • Faction Guards of Qeynos #262 5 • AddEXP 250 • GiveCash 4, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05672

**Suuspa Clanim** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Suuspa_Clanim.lua)

NPC candidates 2058

**Inputs** · hail / new disease / join the fight / Brother Trintle attacked Brother Estle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Suuspa_Clanim.lua#L7) \[new disease\] · Temple, Life, Prime, Healer, Bertoxxulous, disease, tribute, welcome, heart, makes · greeting, trade, question · variable |
| event\_say · 8 | e.message:findi("new disease") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Suuspa_Clanim.lua#L9) \[join the fight\] · Bloodsabers, Bertoxxulous, condemned, followers, disease, called, temple · question |
| event\_say · 10 | e.message:findi("join the fight") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Suuspa_Clanim.lua#L11) Plaguebringer, End, Bloodsabers, rat-shaped, worship, member, return, reward · request, directions, gratitude |
| event\_say · 12 | e.message:findi("Brother Trintle attacked Brother Estle") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Suuspa_Clanim.lua#L13) Impossible, Maybe, Trintle, Bertoxxulous, madness, tainted, reason, speak, words · question |
| event\_trade · 20 | Rat Shaped Ring #13301 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Suuspa_Clanim.lua#L21) Norrath, Plaguebringer, cleansed, continue, follower, another, others · request, gratitude • Faction Antonius Bayle #219 5 • Faction Guards of Qeynos #262 5 • Faction Priests of Life #341 5 • Faction Knights of Thunder #280 5 • Faction Bloodsabers #221 -5 • AddEXP 1000 • GiveCash 0, 3, 1, 0 |
| event\_trade · 30 | Busted Prayer Beads #13908 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Suuspa_Clanim.lua#L31) Hmph, Trintle, shattered, anything, appears, members, reward · gratitude • Faction Priests of Life #341 5 • Faction Knights of Thunder #280 5 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -5 • Faction Antonius Bayle #219 5 • AddEXP 1000 • GiveCash 7, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05673

**Svena Ironforge** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Svena_Ironforge.lua)

NPC candidates 2068

**Inputs** · hail / tayla

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Svena_Ironforge.lua#L3) Ironforge, Jewelers, Serpent's, Spine, welcome, finest, side · greeting |
| event\_say · 4 | e.message:findi("tayla") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Svena_Ironforge.lua#L5) Tayla, runaway, closer, sister, sweet, dear |

## I05674

**The Fabled Fippy Darkpaw** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/The_Fabled_Fippy_Darkpaw.lua)

NPC candidates 2148

See the source for control flow or shared behavior.

## I05675

**Togahn Sorast** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua)

NPC candidates 2087

**Inputs** · hail / headbands / Lu'Sun / red headband / brother dareb / splitpaws / Ghanex Drah / purple headband / evil items / Skull of Jhen'Tra / Dagger of Marnek / Coronet of Buried Blood / blue headband / black headband

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| say\_low\_faction · - | — | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L10) Silent, Fist, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 20 | e.message:findi("hail") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L21) \[headbands\] · Second, Master, Togahn, Sorast, contribution, headbands, advanced, members, reward · request, gratitude, greeting |
| event\_say · 22 | e.message:findi("headbands") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L23) \[Red, Purple, and Blue Headbands\] · Silent, Fist, Clan, Headbands, Phin, White, Yellow, Orange, Red, Purple, Blue, completed, students, colored · request |
| event\_say · 24 | e.message:findi("Lu'Sun") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L25) Ahhh, Sun, Norrath, disciplines, techniques, knowledge, studying, traveled |
| event\_say · 26>27 | has\_headband\_faction(e) → e.message:findi("red headband") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L28) \[Brother Dareb\] · Silent, Fist, Clan, Hmmm, Brother, Dareb, certainly, headband, deserve, skilled, wearing · directions, gratitude, question · variable |
| event\_say · 26>29 | has\_headband\_faction(e) → e.message:findi("brother dareb") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L30) \[Splitpaws / Ghanex Drah\] · Dareb, Plains, South, Karana, Splitpaw, Shen, Karanas, Splitpaws, Ghanex, Drah, Silent, Fist, disappeared, especially · request, directions, gratitude · variable |
| event\_say · 26>31 | has\_headband\_faction(e) → e.message:findi("splitpaws") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L32) Splitpaws, South, Karana, powerful, recently, brother, haven't, burrow · directions, standing |
| event\_say · 26>33 | has\_headband\_faction(e) → e.message:findi("Ghanex Drah") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L34) Ghanex, Drah, Splitpaw, Antonica, necromancy, stronghold, dabbling, powerful, subjects |
| event\_say · 26>35 | has\_headband\_faction(e) → e.message:findi("purple headband") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L36) \[evil items\] · Silent, Fist, Clan, Antonica, Norrath, discovered, throughout, dangerous, dedicated, destroyed · request, gratitude, standing, question · variable |
| event\_say · 26>37 | has\_headband\_faction(e) → e.message:findi("evil items") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L38) \[Skull of Jhen'Tra / Dagger of Marnek / Coronet of Buried Blood\] · Antonica, Skull, Jhen, Tra, Dagger, Marnek, Coronet, Buried, Blood, creations, currently, destroyed, jhen'tra, exactly · request, directions, conflict · variable |
| event\_say · 26>39 | has\_headband\_faction(e) → e.message:findi("Skull of Jhen'Tra") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L40) Skull, Jhen, Tra, Lake, Rathetear, Apparently, resurfaced, ancestors, jhen'tra, powerful, becomes · request |
| event\_say · 26>41 | has\_headband\_faction(e) → e.message:findi("Dagger of Marnek") | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L42) Dagger, Marnek, Jaull, Solusek, Burning, Prince, Antonica, Legend, Erudin, Prexus, 10, Though, Marnek's, Befallen · request |
| event\_say · 26>43 | has\_headband\_faction(e) → e.message:findi("Coronet of Buried Blood") | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L44) Coronet, Buried, Blood, High, Priest, Plexant, Temple, Innoruuk, Prince, Hate, Apparently, Permafrost, followers, headdress · conflict |
| event\_say · 26>45 | has\_headband\_faction(e) → e.message:findi("blue headband") | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L46) Sorry, currently, headbands, check, later, blue |
| event\_say · 26>47 | has\_headband\_faction(e) → e.message:findi("black headband") | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L48) \[Lu'Sun\] · Sun, devotion, headband, heroism, highest, honors |
| event\_say · 50 | otherwise | say\_low\_faction say\_low\_faction e |
| event\_trade · 58 | not has\_headband\_faction(e) | say\_low\_faction say\_low\_faction e |
| event\_trade · 60 | Orange Headband #10112 + Head of Ghanex Drah #13165 + Dareb's Skull #13166 + Head of Shen #13167 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L61) Clan, Shen, Dareb's, Ghanex, Silent, Fist, travelers, headband, finally, honored, present · conflict · variable • SummonItem Red Headband #10113 • Faction Silent Fist Clan #309 75 • Faction Guards of Qeynos #262 11 • Faction Ashen Order #361 5 • AddEXP 500 |
| event\_trade · 68 | Red Headband #10113 + Skull of Jhen\`Tra #13168 + Dagger of Marnek #13169 + Zaharn's Coronet #3000 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Togahn_Sorast.lua#L69) Silent, Fist, Clan, dedication, headband, courage, purple, recent · gratitude · variable • SummonItem Purple Headband #10114 • Faction Silent Fist Clan #309 100 • Faction Guards of Qeynos #262 15 • Faction Ashen Order #361 5 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05676

**Tomer Instogle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tomer_Instogle.lua)

NPC candidates 2030

**Inputs** · hail / dogs \| mutts / clan house / Seta sent me to find you / backpack / lead you back to master seta \| lead me back to master seta

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | qglobal qglobal e, "FindTomer" |
| event\_say · 14>15 | find\_tomer == "1" or find\_tomer == 1 → e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tomer_Instogle.lua#L16) \[dogs / Clan House\] · Ahhhgggg, Clan, House, fight, it'll, mangy, tough, dogs |
| event\_say · 14>17 | find\_tomer == "1" or find\_tomer == 1 → e.message:findi("dogs") or e.message:findi("mutts") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tomer_Instogle.lua#L18) Darkpaws, They've, pretty, theirs, badly, beat, it's |
| event\_say · 14>19 | find\_tomer == "1" or find\_tomer == 1 → e.message:findi("clan house") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tomer_Instogle.lua#L20) Silent, Fist, Clan, someone, member, guild · directions |
| event\_say · 14>21 | find\_tomer == "1" or find\_tomer == 1 → e.message:findi("Seta sent me to find you") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tomer_Instogle.lua#L22) \[mutts / backpack\] · backpack, goodness, vicious, carry, found · gratitude, question |
| event\_say · 14>23 | find\_tomer == "1" or find\_tomer == 1 → e.message:findi("backpack") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tomer_Instogle.lua#L24) \[lead me back to Master Seta\] · Master, Seta, Silent, Fist, Clan, friend, lead · gratitude, question • SummonItem Ruined Backpack #13769 |
| event\_say · 14>26 | find\_tomer == "1" or find\_tomer == 1 → e.message:findi("lead you back to master seta") or e.message:findi("lead me back to master seta") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tomer_Instogle.lua#L27) Master, Seta, found, pack, rest · request • set\_global "SetaTomer", "1", 1, "M30" |
| event\_say · 30>31 | find\_tomer == "2" or find\_tomer == 2 → e.message:findi("hail") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tomer_Instogle.lua#L32) friend, return, thanks, saved, life · request, gratitude |
| event\_trade · 39 | (qglobal(e, "FindTomer") == "2" or qglobal(e, "FindTomer") == 2) and Ruined Backpack #13769 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tomer_Instogle.lua#L41) Silent, Fist, Clan, chaotic, makings, protect, guide, proud • AddEXP 100 • Faction Silent Fist Clan #309 35 • Faction Guards of Qeynos #262 5 • Faction Ashen Order #361 1 • delete\_global "FindTomer" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05677

**Tonmerk Plorsin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tonmerk_Plorsin.lua)

NPC candidates 2089

**Inputs** · hail / cure disease / cure poison / healing / prime healer \| rodcet nife / academy of arcane science / pickup a reagent

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tonmerk_Plorsin.lua#L5) \[Prime Healer / Rodcet Nife / healing / cure disease / cure poison\] · Temple, Life, Prime, Healer, Rodcet, Nife, Qeynos, citizens, resident, disease, healing, require · greeting, trade |
| event\_say · 6 | e.message:findi("cure disease") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tonmerk_Plorsin.lua#L7) First, bandages, require, dampen, fetch, juice · request |
| event\_say · 8 | e.message:findi("cure poison") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tonmerk_Plorsin.lua#L9) casting, contain, require, poison, focus |
| event\_say · 10 | e.message:findi("healing") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tonmerk_Plorsin.lua#L11) binding, perform, tribute, wounds, coins · trade |
| event\_say · 12 | e.message:findi("prime healer") or e.message:findi("rodcet nife") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tonmerk_Plorsin.lua#L13) \[Academy of Arcane Science\] · Him, Temple, Life, Engineered, Academy, Arcane, Science, sustaining, built, force, honor |
| event\_say · 14 | e.message:findi("academy of arcane science") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tonmerk_Plorsin.lua#L15) \[pickup a reagent\] · Academy, Arcane, Science, Antonica, Freeport, engineering, pertaining, knowledge, resources, faithful · directions |
| event\_say · 16 | e.message:findi("pickup a reagent") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tonmerk_Plorsin.lua#L17) Freeport, Temple, Marr, Within, Serna, Tasknon, exchange, ability, journey, cleric, endure · request, directions • SummonItem Inert Potion #13983 |
| event\_trade · 25 | Shark Powder #12125 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tonmerk_Plorsin.lua#L26) Surely, Freeport, Rodcet, Nife, compensation, ability, defend, easily, friend · request, gratitude • SummonItem Spell: Smite #15016 • Faction Priests of Life #341 10 • Faction Knights of Thunder #280 10 • Faction Guards of Qeynos #262 10 • Faction Bloodsabers #221 -20 • Faction Antonius Bayle #219 10 • AddEXP 1000 • GiveCash 0, 0, eq.ChooseRandom(15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25), 0 |
| event\_trade · 36 | Bog Juice #16581 + Bandages #13009 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tonmerk_Plorsin.lua#L37) Rodcet, Nife, righteous, health, flows, glory, body • CastSpell 213, player.ID |
| event\_trade · 39 | Snake Fang #13067 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tonmerk_Plorsin.lua#L40) Rodcet, Nife, righteous, health, flows, glory, body • CastSpell 203, player.ID |
| event\_trade · 42 | gold 5 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tonmerk_Plorsin.lua#L43) Rodcet, Nife, righteous, health, flows, glory, body • CastSpell 17, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05678

**Tubal Weaver** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tubal_Weaver.lua)

NPC candidates 2062

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tubal_Weaver.lua#L3) Tubal, Weaver, Highkeep, Qeynos, adventurers, beetle-free, themselves, guardsman, merchants · greeting · variable |
| event\_waypoint\_arrive · 8 | e.wp == 2 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tubal_Weaver.lua#L9) Whew, minutes, parched |
| event\_waypoint\_arrive · 10 | e.wp == 15 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tubal_Weaver.lua#L11) sweetheart, upstairs, usual, i'll · request, question • signal Sabnie\_Blagard · 2083, 1 |
| event\_waypoint\_arrive · 13 | e.wp == 38 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tubal_Weaver.lua#L14) Tubal, Weaver, business, open |
| event\_signal · 22 | e.signal == 1 and xloc == 372 and yloc == 37 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tubal_Weaver.lua#L23) wise · question • signal Sabnie\_Blagard · 2083, 3 |
| event\_signal · 25 | e.signal == 2 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tubal_Weaver.lua#L26) friends, coming, longer, can't, repay · trade • signal Sabnie\_Blagard · 2083, 4 |
| event\_signal · 28 | e.signal == 3 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tubal_Weaver.lua#L29) Don't, numbered, suspects, together, better, sugar |

## I05679

**Tyokan Mekase** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tyokan_Mekase.lua)

NPC candidates 2004

**Inputs** · hail / scroll strongbox / ^item%d+$

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tyokan_Mekase.lua#L8) \[scroll strongboxes\] · Temple, Life, exclusively, strongboxes, members, scroll, unsure |
| event\_say · 9 | e.message:findi("scroll strongbox") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tyokan_Mekase.lua#L10) \[Whysia\] · Most, 20, Whysia, 30, 40, strongboxes, numbered, personal, handles, members · request |
| event\_trade · 17 | Prayer Beads #13296 + gold 100 |  |
| event\_trade · 17>18 | Prayer Beads #13296 + gold 100 → player:GetFaction(NPC) \> 4 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tyokan_Mekase.lua#L19) Temple, Life, service, trust · standing • SummonItem Prayer Beads #13296 • GiveCash 0, 0, 100, 0 |
| event\_trade · 17>22 | Prayer Beads #13296 + gold 100 → otherwise | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tyokan_Mekase.lua#L23) Use, charged, health, beads • SummonItem Prayer Beads #13296 |
| event\_trade · 26 | T.O.L. 2020 #13306 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tyokan_Mekase.lua#L27) defender, turning, life · question • SummonItem pool Spell: Inspire Fear #15126 \| Spell: Inspire Fear #15126 \| Spell: Ward Summoned #15248 |
| event\_trade · 30>34 | otherwise → type(key) == "string" and key:match("^item%d+$") and item.ID == 13296 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Tyokan_Mekase.lua#L35) High, Priestess, Jahnda, 100, instructed, donation, beads, coins, gold · trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05680

**Vegalys Keldrane** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua)

NPC candidates 2051

**Inputs** · hail / responsible / plan / careless / outside help / unravel / complain / Earron Huntlan / alarm / concerned citizens / help / individual that unleashed this plague / still missing / investigator / serious / advance further \| further advance \| advancing further / interrogators

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8>10 | e.message:findi("hail") → n==0 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L10) Speak, South, Qeynos, Guard, Shilster, investigation, investigator, briefing, optional, cracked · request, directions |
| event\_say · 8>11 | e.message:findi("hail") → n==4 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L11) Investigator's, Badge, advance, ready · request |
| event\_say · 8>12 | e.message:findi("hail") → n==5 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L12) Interrogator, Briefing, South, Karana · directions |
| event\_say · 8>13 | e.message:findi("hail") → n==8 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L13) Interrogator's, Badge, Velarte, Selire, North, Qeynos · request, directions |
| event\_say · 8>14 | e.message:findi("hail") → n==12 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L14) Researcher's, Badge, receive, seal · request |
| event\_say · 8>15 | e.message:findi("hail") → Q.until\_stage(e,13,16) | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L15) Show, Qeynos, investigator, aqueducts, seal |
| event\_say · 8 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L16) \[responsible\] · Council, Qeynos, Antonius, Bayle, apprehending, individuals, responsible, unleashing, terrible · directions, greeting |
| event\_say · 17 | e.message:findi("responsible") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L18) \[plan\] · Plains, Karana, Bertoxxulous, Bloodsabers, Antonius, Bayle, responsible, followers, overthrow, unleashed, involved |
| event\_say · 19 | e.message:findi("plan") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L20) \[careless\] · Highpass, Hold, stragglers, themselves, careless, rendered, virulent · hunt |
| event\_say · 21 | e.message:findi("careless") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L22) \[outside help\] · individuals, scoundrels, afterward, construct, loathsome |
| event\_say · 23 | e.message:findi("outside help") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L24) \[unravel\] · Gnolls, Choosing, Rodcet, untrustworthy, scoundrels, concerned, desperate, foolishly |
| event\_say · 25 | e.message:findi("unravel") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L26) \[complain\] · Aside, trafficked, materials, careless, citizens, complain |
| event\_say · 27 | e.message:findi("complain") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L28) \[Earron Huntlan\] · Obviously, Earron, Huntlan, Lion's, Mane, Though, complainers, frightened, proprieter, questioned, rightfully |
| event\_say · 29 | e.message:findi("Earron Huntlan") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L30) \[alarm\] · Earron, individuals, conspiracy, character, concerned, happening |
| event\_say · 31 | e.message:findi("alarm") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L32) \[concerned citizens\] · Kabor, Getting, Needless, Prime, Healer, Were, investigations, determining, accomplish, concerned, succeeded |
| event\_say · 33 | e.message:findi("concerned citizens") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L34) \[help\] · Qeynos, Bloodsabers, Though, devastating, incomplete, retaliated, uncovered, captured · gratitude, conflict, question |
| event\_say · 35 | e.message:findi("help") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L36) \[investigator\] · Excellent, Bloodsabers, Nevertheless, investigators, investigator, throughout, committed, influence · directions, question |
| event\_say · 37 | e.message:findi("individual that unleashed this plague") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L38) \[still missing\] · Azibelle, Spavin, Mordavin, Telase, Qeynos, investigators, apparently, attempted, bodyguard, concubine · request, directions, conflict |
| event\_say · 39 | e.message:findi("still missing") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L40) Kane, Guard, Helminth, Qeynos, Researcher's, Badge, intelligence, recommended, whereabouts, personally, complete · request, directions |
| event\_say · 41 | e.message:findi("investigator") | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L42) \[serious\] · Investigator's, Badge, Antonius, Bayle, Qeynos, loyalties, official, council, forgive, perform · variable |
| event\_say · 43 | e.message:findi("serious") | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L44) Robbie, Shilster, Northern, Plains, Karana, investigators, trafficking, completely, contraband, flagrant · request |
| event\_say · 45 | (e.message:findi("advance further") or e.message:findi("further advance") or e.message:findi("advancing further")) and player:HasItem(18289) | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L46) However, investigators, information, trustworthy, influences, implement · request |
| event\_say · 47 | (e.message:findi("advance further") or e.message:findi("further advance") or e.message:findi("advancing further")) and (player:HasItem(2386) or player:HasItem(2387)) | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L48) \[interrogators / research\] · Interested, Excellent, Velarte, Selire, Temple, Life, interrogators, information, advancing, operation, gathered · question |
| event\_say · 49 | (e.message:findi("advance further") or e.message:findi("further advance") or e.message:findi("advancing further")) and player:HasItem(2583) | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L50) \[interrogators / research / individual that unleashed this plague\] · Interested, Velarte, Selire, Temple, Life, Lastly, interrogators, information, individual, unleashed, continue · request, question |
| event\_say · 51 | e.message:findi("interrogators") and player:HasItem(2386) | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L52) Qeynos, Badge, investigator's, interrogators, investigators, interested, murderers · request, standing |
| event\_trade · 59 | Q.stage(e)==0 and player.Level\>=24 and Cracked Corrupt Guard Helm #2173 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L60) Commit, Investigators, Antonius, Bayle, Investigator's, Badge, jurisdiction, accurately, authorized, everything, carefully · gratitude • SummonItem Investigator's Briefing #18289 • Faction Antonius Bayle #219 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Kane Bayle #273 -1 • Faction Merchants of Qeynos #291 1 • AddEXP 2000 |
| event\_trade · 69 | Q.stage(e)==4 and player.Level\>=30 and Investigator's Badge #2386 | [L71 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L71) carefully, dangerous, briefing, document, mission • SummonItem Interrogator's Briefing #18292 • AddEXP 2000 |
| event\_trade · 75 | Q.stage(e)==12 and Researcher's Badge #2583 | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L77) Helminth, Azibelle, Spavin, investigator, operation, complete, happened, personal · request, directions • QuestReward Seal of Vegalys #2694 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 79 | Q.stage(e)==16 and Seal of Vegalys #2694 + Head of Azibelle Spavin #2392 | [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Vegalys_Keldrane.lua#L81) Guard, Helminth, Kane, Bayle, Azibelle, Spavin, Badge, Honor, investigators, distinction, righteous, saddenned, saddened · request, conflict, question · variable • Faction Antonius Bayle #219 5 • Faction Guards of Qeynos #262 5 • Faction Ring of Scale #304 -5 • Faction Kane Bayle #273 -5 • Faction Merchants of Qeynos #291 5 • QuestReward Qeynos Badge of Honor #2388 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05681

**Velarte Selire** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Velarte_Selire.lua)

NPC candidates 2052

**Inputs** · true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| save · - | — | set\_global "qeynos\_badge\_"..k, tostring(v), 5, "F" |
| reset · - | — | save save "seed", seed • save save "board", s • save save "jar", 1 • save save "tile", 0 |
| event\_say · 13 | n==8 and msg=="hail" | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Velarte_Selire.lua#L14) Show, Interrogator's, Badge, research, behind, people, plague, track |
| event\_say · 15 | n==9 and msg=="hail" | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Velarte_Selire.lua#L16) Recover, Oobnopterbevny, Biddilets, West, Karana, Research, Briefing, enchanted, three, hand, jars, live · request, directions |
| event\_say · 18 | n==10 | g g e, "board" |
| event\_say · 18>20 | n==10 → msg=="hail" or msg=="show board" | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Velarte_Selire.lua#L22) together, attempt, refill, board, empty · request |
| event\_say · 18>23>25>27 | n==10 → otherwise → a → s:sub(i,i)=="0" and tonumber(g(e,"jar"))\<=3 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Velarte_Selire.lua#L29) Tile, selected, live · request · variable • save save "tile", i • g g e, "jar" |
| event\_say · 18>23>25>30 | n==10 → otherwise → a → otherwise | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Velarte_Selire.lua#L32) available, tile • save save "tile", 0 |
| event\_say · 36 | n==11 and msg=="hail" | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Velarte_Selire.lua#L37) together, healthy, empty, three, jars · request |
| event\_trade · 43 | n==8 and player.Level\>=40 and Interrogator's Badge #2387 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Velarte_Selire.lua#L45) Read, Oobnopterbevny, Biddilets, West, Karana, briefing, recover, three, jars, live · request, directions |
| event\_trade · 46 | n==9 and player:HasItem(2584) and player:HasItem(2585) and player:HasItem(2586) and Research Briefing #18295 | reset reset e, player:CharacterID()%4 |
| event\_trade · 49 | n==10 | g g e, "jar" • g g e, "board" |
| event\_trade · 49>55 | n==10 → jar\>1 and Empty Enchanted Jar 1 #2587 | reset reset e, (tonumber(g(e,"seed")) or 0)+1 • g g e, "seed" |
| event\_trade · 49>58 | n==10 → jar\<=3 | g g e, "tile" |
| event\_trade · 49>58>60 | n==10 → jar\<=3 → not solution | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Velarte_Selire.lua#L61) Select, brackets, diseased, between, healthy, empty |
| event\_trade · 49>58>62 | n==10 → jar\<=3 → item1 2583+jar | save save "board", solution • save save "jar", jar+1 • save save "tile", 0 |
| event\_trade · 49>58>62>65 | n==10 → jar\<=3 → item1 2583+jar → jar==3 and not solution:find("x",1,true) | [L67 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Velarte_Selire.lua#L67) Every, together, healthy, return, empty, three · request |
| event\_trade · 49>58>62>68 | n==10 → jar\<=3 → item1 2583+jar → jar==3 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Velarte_Selire.lua#L69) diseased, empties, return, three, rats · request |
| event\_trade · 75 | n==11 and Empty Enchanted Jar 1 #2587 + Empty Enchanted Jar 2 #2588 + Empty Enchanted Jar 3 #2589 | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Velarte_Selire.lua#L77) Researcher's, Badge, Vegalys, earned · gratitude • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05682

**Whysia Flock** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Whysia_Flock.lua)

NPC candidates 2111

**Inputs** · hail / scroll strongbox / tyokan

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Whysia_Flock.lua#L3) \[scroll strongbox\] · Feel, Most, convenience, strongbox, browsing, clerics, evening · variable |
| event\_say · 4 | e.message:findi("scroll strongbox") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Whysia_Flock.lua#L5) \[Tyokan\] · 30, 40, Tyokan, 20s, Presently, strongboxes, numbered, valuable, clerics, scrolls |
| event\_say · 6 | e.message:findi("tyokan") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Whysia_Flock.lua#L7) Tyokan, Mekase, merchant, arrives, morning, usually, temple |

## I05683

**Zannsin Resdinet** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Zannsin_Resdinet.lua)

NPC candidates 2085

**Inputs** · hail / renux / hanns \| men to prak in highpass / men to prak in highpass

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 3 | e.wp == 10 | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Zannsin_Resdinet.lua#L4) Hanns, Prak, Carson's, gotten, guards, word · question • signal Hanns\_Krieghor · 2074, 1 |
| event\_signal · 10 | e.signal == 1 and NPC.X == 163 and NPC.Y == 144 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Zannsin_Resdinet.lua#L11) \[Renux / Hanns\] · Yeah, Knarg, Renux, She's, Hanns, whatever, wouldn't, tight, mess |
| event\_signal · 12 | e.signal == 2 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Zannsin_Resdinet.lua#L13) \[Rujahn\] · Rujahn, Tahslek, bandits, leader, every, heard, month · question |
| event\_signal · 14 | e.signal == 3 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Zannsin_Resdinet.lua#L15) \[Rujahn\] · Highpass, Rujahn, eliminate, best, i'll, send |
| event\_say · 20 | e.message:findi("hail") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Zannsin_Resdinet.lua#L21) \[Zan\] · Zannsin, Zan, call |
| event\_say · 23 | e.message:findi("renux") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Zannsin_Resdinet.lua#L24) \[Hanns\] · Hanns, Renux, probably, command, person, second, trusts |
| event\_say · 25 | e.message:findi("hanns") and not e.message:findi("men to prak in highpass") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Zannsin_Resdinet.lua#L26) Hanns, Years, Ghil's, Circle, Unseen, Hands, Qeynos, Erudin, Highpass, Freeport, connections, opposition, currently, quickly |
| event\_say · 27 | e.message:findi("men to prak in highpass") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Zannsin_Resdinet.lua#L28) Hmm, Maybe, Prak, Golden, Rooster, Highpass, organization, opportunity, valuable, perfect, letter · request, question · variable • SummonItem Letter for Prak #18795 |
| event\_trade · 36 | Message to Zannsin #18028 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Zannsin_Resdinet.lua#L37) Cloak, Unseen, Hands, valuable, yourself, helping, accept, proven · variable • SummonItem Black Leather Cloak #1048 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05684

**Ziska Ironforge** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Ziska_Ironforge.lua)

NPC candidates 2069

**Inputs** · hail / Tayla

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Ziska_Ironforge.lua#L4) Norrath, jewelers, welcome, finest, home · greeting |
| event\_say · 5 | e.message:findi("Tayla") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Ziska_Ironforge.lua#L6) nothing |
| event\_trade · 13 | qglobals\["paladin\_epic"\] == "9" and platinum 500 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qeynos2/Ziska_Ironforge.lua#L14) Camlend, Over, creating, donation, thinking, crafted, sockets · gratitude • SummonItem ? #69960 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

