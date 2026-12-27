# Paineel · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a decaying skeleton](#i04452) · [Antus Shelbra](#i04390) · [Artisan Korzan Virimove](#i04391) · [Atdehim Sqonci](#i04392) · [Auhrik Siet-ka](#i04393) · [avatar of dread](#i04453) · [Avatar of Terror](#i04388) · [Azzar Habbib](#i04394) · [Brettas Norval](#i04395) · [Coriante Verisue](#i04396) · [Dannis Faleet](#i04397) · [Danus Kelmun](#i04398) · [Davorre Bloodthorn](#i04399) · [Derena Leflor](#i04400) · [Dilche Orlezcha](#i04401) · [Dovan Sires](#i04402) · [Duriek Bloodpool](#i04403) · [Dzan Amo](#i04404) · [Elia Athrex](#i04405) · [Erandi Natasu](#i04406) · [Ernax the Scholar](#i04407) · [Evus Doracmal](#i04408) · [Geomar Hapera](#i04409) · [Gerot Kastane](#i04410) · [Gorng Alusnein](#i04411) · [Guard Heridion](#i04412) · [Guard Korlack](#i04413) · [Guard Lecknar](#i04414) · [Guard Menbuknar](#i04415) · [Henly Nictropus](#i04416) · [Iva Tersala](#i04417) · [Jerith](#i04389) · [Keeshla Levlora](#i04418) · [Keletha Nightweaver](#i04419) · [Kelkarn](#i04420) · [Kilevra Natasu](#i04421) · [Leovre Kieqmarn](#i04422) · [Librarian Kesler](#i04423) · [library assistant](#i04454) · [Linnleu Brackmar](#i04424) · [Lolenton](#i04425) · [Mandaril Dark Knife](#i04426) · [Marsa Folor](#i04427) · [Miadera Shadowfyre](#i04428) · [Nadara Reloclen](#i04429) · [Nedorl Ipabrun](#i04430) · [Nivold Predd](#i04431) · [Noclin Saah](#i04432) · [Pardas Nalue](#i04433) · [player](#i04455) · [Rallia Hapera](#i04434) · [Royal Guard Lilkus](#i04435) · [Royal Guard Sheltuin](#i04436) · [Sejako Mujan](#i04437) · [Sern Adolia](#i04438) · [Sheras Milaku](#i04439) · [Shevra Kollintar](#i04440) · [Shwara Volerno](#i04441) · [Soulbinder Tomas](#i04442) · [Talloth Vara](#i04443) · [Taralani Rahnta](#i04444) · [Taria Clayspinner](#i04445) · [Tentus Brackmar](#i04446) · [Tormented Soul](#i04447) · [Velana Kelmuza](#i04448) · [Winnla Crestus](#i04449) · [Yenlr Undraie](#i04450) · [Yvonne Ani](#i04451)

## I04452

**a decaying skeleton** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/a_decaying_skeleton.lua)

NPC candidates 75001, 75004

**Inputs** · Ahhh, I feel much better now...

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Ahhh, I feel much better now...") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/a_decaying_skeleton.lua#L6) Arrrreeeee |

## I04390

**Antus Shelbra** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Antus_Shelbra.lua)

NPC candidates 75089

**Inputs** · hail / much to learn / experienced heretic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Antus_Shelbra.lua#L7) \[experienced heretic / much to learn\] · experienced, searching, yourself, heretic, judge · greeting, question · variable |
| event\_say · 8 | e.message:findi("much to learn") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Antus_Shelbra.lua#L9) Erudite, Toxxulia, Aglthin, Dasmore, Cazic, Thule, Lord, Fear, Slay, cazic-thule, practices, stripped, decreed, fishing · request, hunt · variable |
| event\_say · 10 | e.message:findi("experienced heretic") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Antus_Shelbra.lua#L11) Excellent, Kerra, Ridge, Kirran, Mirrah, Hand, Hahaha, information, particular, encourage, providing, aspects · request · variable • SummonItem Smelly Sealed Bag #9968 |
| event\_trade · 18 | Aglthin's Fishing Pole #9969 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Antus_Shelbra.lua#L19) Excellent, Cazic, Thule, Continue, cazic-thule, mightiest, follower, yourself, become · variable • GiveCash 9, 0, 4, 0 • SummonItem Staff of the Abattoir Initiate #13697 • Faction Heretics #265 10 • Faction Gate Callers #254 -30 • Faction Deepwater Knights #242 -30 • Faction Craftkeepers #231 -30 • Faction Crimson Hands #233 -30 |
| event\_trade · 27 | Karran's Head #9967 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Antus_Shelbra.lua#L28) Cazic, Thule, appreciation, cazic-thule, cooperative, glorious, change · request • Faction Heretics #265 10 • Faction Gate Callers #254 -30 • Faction Deepwater Knights #242 -30 • Faction Craftkeepers #231 -30 • Faction Crimson Hands #233 -30 • GiveCash 2, 8, 0, 2 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04391

**Artisan Korzan Virimove** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Artisan_Korzan_Virimove.lua)

**Inputs** · hail / inscriptions / designs / book / patterns

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Artisan_Korzan_Virimove.lua#L11) \[inscriptions\] · Artisan, Korzan, Virimove, inscriptions, blocking, excuse, trying, light · greeting · variable |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("inscriptions") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Artisan_Korzan_Virimove.lua#L13) \[designs\] · Artisan, Korzan, Virimove, Hole, Erudite, Erudites, inscriptions, methodology, ancestors, forgotten, anything |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("designs") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Artisan_Korzan_Virimove.lua#L15) \[book / patterns\] · Artisan, Korzan, Virimove, ingredients, additional, ancestral, difficult, necessary · request, question |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("book") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Artisan_Korzan_Virimove.lua#L17) Artisan, Korzan, Virimove, Warrens, wakizashi, wristband, finished, preserve, bathide · request |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("patterns") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Artisan_Korzan_Virimove.lua#L19) Artisan, Korzan, Virimove, inscriptions, impressions, information, inspiration, impression · request, directions, gratitude, question |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Artisan_Korzan_Virimove.lua#L23) Artisan, Korzan, Virimove, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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
| event\_trade · 109>111 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5785,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Erudite Culture #38458 |
| event\_trade · 109>114 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5788,4) and Revered Impression Book #34998 | QuestReward Revered Book of Erudite Culture #38459 |
| event\_trade · 109>117 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Erudite Culture #38460 |
| event\_trade · 109>120 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Erudite Culture #38461 |
| event\_trade · 109>124 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Erudite Culture #35759 |
| event\_trade · 109>127 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Erudite Culture #35760 |
| event\_trade · 109>130 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49969 |
| event\_trade · 109>133 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123421 |
| event\_trade · 109>136 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112555 |
| event\_trade · 109>139 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134604 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04392

**Atdehim Sqonci** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Atdehim_Sqonci.lua)

NPC candidates 75019

**Inputs** · hail / rituals of fear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Atdehim_Sqonci.lua#L7) \[rituals of fear\] · Within, instructor, harness, rituals, student, temple · greeting |
| event\_say · 8 | e.message:findi("rituals of fear") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Atdehim_Sqonci.lua#L9) Odus, Kerran, Cazic, Thule, Fetch, cazic-thule, inhabitants, components, priestess, disciple · request, gratitude, question |
| event\_trade · 15 | Kerran Doll #13716 + Ichor #16989 + Initiate Symbol of Cazic-Thule #1437 + Giant Snake Fang #7005 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Atdehim_Sqonci.lua#L16) Excellent, Cazic, Thule, cazic-thule, tabernacle, frightful, perform, service · request • SummonItem Disciple Symbol of Cazic-Thule #1438 • AddEXP 2000 • Faction Heretics #265 10 • Faction Deepwater Knights #242 -30 • Faction Gate Callers #254 -30 • Faction Craftkeepers #231 -30 • Faction Crimson Hands #233 -30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04393

**Auhrik Siet-ka** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Auhrik_Siet-ka.lua)

NPC candidates 75090

**Inputs** · understand common

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("understand common") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Auhrik_Siet-ka.lua#L7) Snake, Haha, carefully, mistaken, codfish, hanging, staring · request • SummonItem Small Sealable Bag #17802 |
| event\_trade · 14 | Rolled Up Note #14041 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Auhrik_Siet-ka.lua#L15) \[understand common\] · Haha, understand, common, forgot, giving, rats · question |
| event\_trade · 16 | Small Sealed Bag #12993 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Auhrik_Siet-ka.lua#L17) Off, services, fragile, studies, suppose, little · gratitude, standing, question • AddEXP 2000 • GiveCash 5, 3, 0, 0 • Faction Heretics #265 5 • Faction Deepwater Knights #242 -5 • Faction Gate Callers #254 -5 • Faction Craftkeepers #231 -5 • Faction Crimson Hands #233 -5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04453

**avatar of dread** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/avatar_of_dread.lua)

NPC candidates 75164

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "shout", 17000 |
| event\_timer · - | — | [L12 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/avatar_of_dread.lua#L12) Grrrraaaaarrrrrg, Lord, Cazic, Thule, cazic-thule, permeates, faithful, stench, forge |
| event\_timer · 13 | count == 10 | stop\_timer "shout" • depop |
| event\_trade · 22 | Mundane Shield #14105 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/avatar_of_dread.lua#L23) Wear, Lord, Cazic, Thule, cazic-thule, services, essence, imbued, shield • SummonItem Dread Forged Shield #14107 • Faction Heretics #265 50 • Faction Deepwater Knights #242 -50 • Faction Gate Callers #254 -50 • Faction Craftkeepers #231 -50 • Faction Crimson Hands #233 -50 • AddEXP 1000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04388

**Avatar of Terror** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/%2523Avatar_of_Terror.lua)

NPC candidates 48240

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/%2523Avatar_of_Terror.lua#L9) Terror, haven't, mortal · request, question |
| event\_spawn · - | — | set\_timer "TerrorShouting", 5000 |
| event\_spawn · - | — | set\_timer "TerrorDepop", 120000 |
| event\_trade · 20 | Mundane Mask #14106 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/%2523Avatar_of_Terror.lua#L21) Wear, Lord, Cazic, Thule, devotion, crafted, essence, grant, honor • SummonItem Terror Forged Mask #14108 • Faction Heretics #265 50 • Faction Deepwater Knights #242 -50 • Faction Gate Callers #254 -50 • Faction Craftkeepers #231 -50 • Faction Crimson Hands #233 -50 • AddEXP 1000 • stop\_timer "TerrorShouting" • stop\_timer "TerrorDepop" • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 38 | e.timer == "TerrorShouting" | [L39 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/%2523Avatar_of_Terror.lua#L39) Grrrraaaarrrrg, Lord, Cazic, Thule, cazic-thule, permeates, faithful, stench, forge |
| event\_timer · 40 | e.timer == "TerrorDepop" | stop\_timer "TerrorShouting" • stop\_timer "TerrorDepop" • depop |

## I04394

**Azzar Habbib** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Azzar_Habbib.lua)

NPC candidates 75011

**Inputs** · hail / other tasks / hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Azzar_Habbib.lua#L7) conversation, favorite, gigantic, night, quite |
| event\_say · 8 | e.message:findi("other tasks") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Azzar_Habbib.lua#L9) components, necessary, dreadful, personal, feared · request, trade |
| event\_say · 10 | e.message:findi("hat") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Azzar_Habbib.lua#L11) Cazic, Thule, marvelous, textiles, divine, finest, imbued |
| event\_trade · 17 | Azzar's Dreadful Hat #1528 | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Azzar_Habbib.lua#L18) astonishment, gasps • [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Azzar_Habbib.lua#L19) \[other tasks\] · further, reward, found, repay, tasks · gratitude, question • SummonItem Black Lace Sash #1530 • Faction Heretics #265 1 • Faction Craftkeepers #231 -3 • Faction Crimson Hands #233 -3 • Faction Deepwater Knights #242 -3 • Faction Gate Callers #254 -3 • AddEXP 1000 |
| event\_trade · 28 | Bear Paw's Pelt #19076 + Gold Thread #12096 + Imbued Amber #22502 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Azzar_Habbib.lua#L29) dreadful, promised • SummonItem Dreadful Cap #1529 • Faction Heretics #265 1 • Faction Craftkeepers #231 -3 • Faction Crimson Hands #233 -3 • Faction Deepwater Knights #242 -3 • Faction Gate Callers #254 -3 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04395

**Brettas Norval** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Brettas_Norval.lua)

NPC candidates 75106

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Brettas_Norval.lua#L6) thought, browse, clink, coins, heard · greeting · variable |

## I04396

**Coriante Verisue** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Coriante_Verisue.lua)

NPC candidates 75091

**Inputs** · hail / miragul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18018) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Coriante_Verisue.lua#L13) Necromancer, Coriante, Verisue, Read, True, necromantic, inventory, echoes, female, begin |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Coriante_Verisue.lua#L19) \[Miragul\] · Miragul, gathering, performed, ancestor, harness, outside · request, gratitude, greeting |
| event\_say · 20 | e.message:findi("miragul") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Coriante_Verisue.lua#L21) Miragul, Dark, Truth, High, Man, Hole, treacherous, necromancy, heritage, creator, founder · question |
| event\_trade · 27 | Dark Truth Guild Note #18018 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Coriante_Verisue.lua#L28) Dark, Truth, welcomed, yourself, learn, prove, young • SummonItem Dirt Soiled Robe\* #13551 • Faction Heretics #265 100 • Faction Deepwater Knights #242 -100 • Faction Gate Callers #254 -100 • Faction Craftkeepers #231 -100 • Faction Crimson Hands #233 -100 • AddEXP 100 |
| event\_trade · 37 | Bat Wing #13068 + Bat Wing #13068 + Snake Fang #13067 + Snake Fang #13067 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Coriante_Verisue.lua#L38) Maintain, Dark, Truth, diligence, acolyte, quickly, secrets, duties • SummonItem pool Spell: Cavorting Bones #15338 \| Spell: Locate Corpse #15342 • Faction Heretics #265 1 • Faction Craftkeepers #231 -1 • Faction Crimson Hands #233 -1 • Faction Deepwater Knights #242 -1 • Faction Gate Callers #254 -1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04397

**Dannis Faleet** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Dannis_Faleet.lua)

NPC candidates 75078

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Dannis_Faleet.lua#L6) \[charges and accusations\] · Fortune's, Fancy, accusations, beautiful, obviously, against, charges · greeting · variable |

## I04398

**Danus Kelmun** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Danus_Kelmun.lua)

NPC candidates 75088

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Danus_Kelmun.lua#L6) Scrolls, quickly, talking, stand, mind |

## I04399

**Davorre Bloodthorn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Davorre_Bloodthorn.lua)

NPC candidates 75110

**Inputs** · hail / neonate / make use of my pathetic cowardice \| make use of your pathetic cowardice / experienced / willing to assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Davorre_Bloodthorn.lua#L7) \[experienced / neonate\] · experienced, neonate, within, craft, worth · greeting, question |
| event\_say · 8 | e.message:findi("neonate") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Davorre_Bloodthorn.lua#L9) \[make use of your pathetic cowardice\] · cowardice, pathetic, child, task · question |
| event\_say · 10 | e.message:findi("make use of my pathetic cowardice") or e.message:findi("make use of your pathetic cowardice") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Davorre_Bloodthorn.lua#L11) Auhrik, Siet, illegible, yourself, clarify, rotting, writing · request, standing • SummonItem Rolled Up Note #14041 |
| event\_say · 13 | e.message:findi("experienced") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Davorre_Bloodthorn.lua#L14) \[willing to assist\] · Ahhhh, Ordinarily, confidence, commended, important, approach, willing · standing, question |
| event\_say · 15 | e.message:findi("willing to assist") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Davorre_Bloodthorn.lua#L16) Deliver, Veisha, Fathomwalker, Toxxulia, Forest, Erudin's, patrolling, delusions, grandeur, yourself, clouded · request, directions, standing • SummonItem Rolled up Note #12998 |
| heretic\_faction · - | — | Faction Heretics #265 5 |
| heretic\_faction · - | — | Faction Deepwater Knights #242 -5 |
| heretic\_faction · - | — | Faction Gate Callers #254 -5 |
| heretic\_faction · - | — | Faction Craftkeepers #231 -5 |
| heretic\_faction · - | — | Faction Crimson Hands #233 -5 |
| event\_trade · 31 | Veisha's Engagement Ring #12997 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Davorre_Bloodthorn.lua#L32) forgotten, already, another, nothing, passed · request, directions • heretic\_faction heretic\_faction e |
| event\_trade · 34 | Phaeril Nightshire's Head #12996 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Davorre_Bloodthorn.lua#L35) Apparently, Odus, Veisha, complete, pathetic, wretches, deliver, drifted · request • SummonItem Locked Chest #12995 • heretic\_faction heretic\_faction e |
| event\_trade · 38 | Veisha Fathomwalker's Head #12994 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Davorre_Bloodthorn.lua#L39) satisfied, yourself, revenge, severed, longer · gratitude, standing • SummonItem Battle Worn Halberd #5526 • AddEXP 6000 • heretic\_faction heretic\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04400

**Derena Leflor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Derena_Leflor.lua)

NPC candidates 75039

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 5 | e.wp == 14 or e.wp == 52 | SetAppearance 1 |
| event\_waypoint\_arrive · 7 | e.wp == 28 | SetAppearance 4 |

## I04401

**Dilche Orlezcha** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Dilche_Orlezcha.lua)

NPC candidates 75105

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Dilche_Orlezcha.lua#L6) Feel, adventurer, selection, powerful, enemies, weapons · greeting |

## I04402

**Dovan Sires** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Dovan_Sires.lua)

NPC candidates 75108

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Dovan_Sires.lua#L6) Hrm, Buy, alone, leave · trade, standing, question |

## I04403

**Duriek Bloodpool** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Duriek_Bloodpool.lua)

NPC candidates 75006

**Inputs** · apprentice / replace him / searching / items

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("apprentice") and faction \>= 14 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Duriek_Bloodpool.lua#L11) associate, potential, replacing, sometimes, stubborn |
| event\_say · 12 | e.message:findi("replace him") and faction \>= 14 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Duriek_Bloodpool.lua#L13) interested, instruct, further, bottle, elixir · request |
| event\_say · 14 | e.message:findi("searching") and faction \>= 21 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Duriek_Bloodpool.lua#L15) Ghoulbane, researching, uncovered, recently, corrupt, finish · request |
| event\_say · 16 | e.message:findi("items") and faction \>= 28 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Duriek_Bloodpool.lua#L17) Ghoulbane, Soul, Leech, Blade, Abrogation, Decrepit, Sheath |
| event\_trade · 24 | faction \>= 7 and Letter to Duriek #18099 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Duriek_Bloodpool.lua#L25) Neriak, unfortunate, apprentice, gambling, warnings, already · directions • Faction Truespirit #404 3 • AddEXP 15000 |
| event\_trade · 28 | faction \>= 14 and Cough Elixir #14365 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Duriek_Bloodpool.lua#L29) Ghoulbane, researching, apprentice, corrupted, searching, continue · gratitude • Faction Truespirit #404 3 |
| event\_trade · 31 | faction \>= 21 and Dusty Tome #14382 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Duriek_Bloodpool.lua#L32) Ghoulbane, required, corrupt, eagerly, found, items • Faction Truespirit #404 3 |
| event\_trade · 34 | faction \>= 35 and Ghoulbane #5403 + Soul Leech, Dark Sword of Blood #11609 + Blade of Abrogation #5430 + Decrepit Sheath #14366 | [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Duriek_Bloodpool.lua#L35) Ghoulbane, Duriek, corrupted, either, energy, places, swords • [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Duriek_Bloodpool.lua#L36) Lhranc, Farewell, continue, creation, powerful, revealed, blade · directions • Faction Truespirit #404 7 • SummonItem Corrupted Ghoulbane #14367 • SetAppearance 3 • set\_timer "depop", 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop\_with\_timer |

## I04404

**Dzan Amo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Dzan_Amo.lua)

NPC candidates 75018

**Inputs** · hail / service

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Dzan_Amo.lua#L7) \[service\] · Tabernacle, Terror, control, service, welcome, fear · greeting |
| event\_say · 8 | e.message:findi("service") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Dzan_Amo.lua#L9) experimentation, creatures, fetched, outside, beetle · request |
| event\_trade · 15 | Bat Fur #13069 + Bat Fur #13069 + Fire Beetle Leg #13250 + Fire Beetle Leg #13250 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Dzan_Amo.lua#L16) principles, studies, assist, terror, young • SummonItem pool Spell: Cure Poison #15203 \| Spell: Divine Aura #15207 \| Spell: Flash of Light #15201 \| Spell: Lull #15208 \| Spell: Spook the Dead #15209 \| Spell: Strike #15014 \| Spell: True North #15205 \| Spell: Yaulp #15210 • Faction Heretics #265 5 • Faction Deepwater Knights #242 -5 • Faction Gate Callers #254 -5 • Faction Craftkeepers #231 -5 • Faction Crimson Hands #233 -5 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04405

**Elia Athrex** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Elia_Athrex.lua)

NPC candidates 75020

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Elia_Athrex.lua#L6) oh-so-delightfully, perfumed, breath, merely, grace · greeting, question |

## I04406

**Erandi Natasu** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Erandi_Natasu.lua)

Empty file. No dialogue inferred.

## I04407

**Ernax the Scholar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Ernax_the_Scholar.lua)

NPC candidates 75029

**Inputs** · hail / i wish to speak to you on a matter of the soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Ernax_the_Scholar.lua#L7) interesting, studying, devices, several, storage · greeting, standing |
| event\_say · 8 | e.message:findi("i wish to speak to you on a matter of the soul") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Ernax_the_Scholar.lua#L9) Azraxs, instructions, surprised, complete, haven't, anyone · request • SummonItem Tattered Book #18956 |
| event\_trade · 16 | Tattered Book #18956 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Ernax_the_Scholar.lua#L17) components, gather, ready, list, part · request • SummonItem Soul Trap #17803 |
| event\_trade · 19 | otherwise | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Ernax_the_Scholar.lua#L20) See source |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04408

**Evus Doracmal** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Evus_Doracmal.lua)

NPC candidates 75097

**Inputs** · Hail / what other idols

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Evus_Doracmal.lua#L6) \[other idols\] · Taria, Lord, Fear, statuettes, depicting, creation, already, dabbles · question · variable |
| event\_say · 7 | e.message:findi("what other idols") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Evus_Doracmal.lua#L8) Tunare, Iva, Bakery, representation, commissioned, downright, strange, always |

## I04409

**Geomar Hapera** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Geomar_Hapera.lua)

NPC candidates 75080

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Geomar_Hapera.lua#L6) Matter, Old, Paineel, everything, themselves, anywhere, supplied, moments · greeting |

## I04410

**Gerot Kastane** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Gerot_Kastane.lua)

NPC candidates 75012

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") and faction \>= 43 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Gerot_Kastane.lua#L9) Head, Valiant, service, hero, told · variable • [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Gerot_Kastane.lua#L10) Head, Valiant, materials, preserved, creating, physical, already · request |
| event\_trade · 17 | faction \>= 42 and Seal of Kastane #14375 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Gerot_Kastane.lua#L18) Quickly, Marl, brother, waiting, return, weeks, hide · request • Faction Truespirit #404 1 • SummonItem Note to Marl #14376 |
| event\_trade · 21 | faction \>= 58 and Head of Glohnor #14378 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Gerot_Kastane.lua#L22) Innoruuk, enemies, travels, curse, dark • Faction Truespirit #404 7 • SummonItem Head of the Valiant #14369 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04411

**Gorng Alusnein** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Gorng_Alusnein.lua)

NPC candidates 75103

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Gorng_Alusnein.lua#L6) Iva, careful, waiting, happen, lately, rather · warning, greeting |

## I04412

**Guard Heridion** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Guard_Heridion.lua)

NPC candidates 75048

**Inputs** · hail / key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Guard_Heridion.lua#L7) \[keyz\] · Uggg, Rrrrrrr, needz, keyz · question |
| event\_say · 8 | e.message:findi("key") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Guard_Heridion.lua#L9) Uggggg, keyz • SummonItem Bone Crafted Key #6378 |

## I04413

**Guard Korlack** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Guard_Korlack.lua)

NPC candidates 75041

**Inputs** · hail / key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Guard_Korlack.lua#L7) \[keyz\] · Uggg, Rrrrrrr, needz, keyz · question |
| event\_say · 8 | e.message:findi("key") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Guard_Korlack.lua#L9) Uggggg, keyz • SummonItem Bone Crafted Key #6378 |

## I04414

**Guard Lecknar** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Guard_Lecknar.lua)

NPC candidates 75040

**Inputs** · hail / key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Guard_Lecknar.lua#L7) \[keyz\] · Uggg, Rrrrrrr, needz, keyz · question |
| event\_say · 8 | e.message:findi("key") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Guard_Lecknar.lua#L9) Uggggg, keyz • SummonItem Bone Crafted Key #6378 |

## I04415

**Guard Menbuknar** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Guard_Menbuknar.lua)

NPC candidates 75047

**Inputs** · hail / key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Guard_Menbuknar.lua#L7) \[keyz\] · Uggg, Rrrrrrr, needz, keyz · question |
| event\_say · 8 | e.message:findi("key") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Guard_Menbuknar.lua#L9) Uggggg, keyz • SummonItem Bone Crafted Key #6378 |

## I04416

**Henly Nictropus** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Henly_Nictropus.lua)

NPC candidates 75113

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Henly_Nictropus.lua#L6) Dark, Truth, Kingdoms, Buy, principalities, mouthpieces, propaganda, current, reports · directions, trade |

## I04417

**Iva Tersala** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Iva_Tersala.lua)

NPC candidates 75104

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Iva_Tersala.lua#L6) Paineel, cooking, finest, baked, goods, best · greeting · variable |

## I04389

**Jerith** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/%2523Jerith.lua)

Empty file. No dialogue inferred.

## I04418

**Keeshla Levlora** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Keeshla_Levlora.lua)

NPC candidates 75044

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Keeshla_Levlora.lua#L6) Keeshla, Levlora, Cazic, Thule, practitioner, cazic-thule, necromancer, beautiful, resident · greeting · variable |

## I04419

**Keletha Nightweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Keletha_Nightweaver.lua)

NPC candidates 75083

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Keletha_Nightweaver.lua#L7) Interested, research, pursuit, several, tomes · greeting, question · variable |
| event\_trade · 13 | Envelope with dust sample #1774 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Keletha_Nightweaver.lua#L14) chuckles, examines, moment, dumps, looks • [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Keletha_Nightweaver.lua#L15) Royal, Guards, Permafrost, Iron, Cold, Miragul, properties, primitive, substance, cultures, disposal · question • AddEXP 137180 • SummonItem Heretic's Report #1775 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04420

**Kelkarn** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Kelkarn.lua)

Empty file. No dialogue inferred.

## I04421

**Kilevra Natasu** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Kilevra_Natasu.lua)

NPC candidates 75087

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Kilevra_Natasu.lua#L6) Danus, further, suggest, breath, spoken, waste · question |

## I04422

**Leovre Kieqmarn** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Leovre_Kieqmarn.lua)

NPC candidates 75085

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Leovre_Kieqmarn.lua#L6) Feel, Slowly, inventory, anything, buying, pulled, spells · variable |

## I04423

**Librarian Kesler** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Librarian_Kesler.lua)

NPC candidates 75076

**Inputs** · Hail / i care for any books / tell me about the history of paineel / tell me about the hole / tell me about the underfoot / tell me about the old paineel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Librarian_Kesler.lua#L6) \[care for any books\] · researcher, selection, things, books, daily · greeting, question |
| event\_say · 7 | e.message:findi("i care for any books") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Librarian_Kesler.lua#L8) Excellent, Hole, Paineel, Underfoot, interesting, interested, knowledge, research, history · question |
| event\_say · 9 | e.message:findi("tell me about the history of paineel") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Librarian_Kesler.lua#L10) Tis, civilization, understands, excellent, history, learned · variable |
| event\_say · 11 | e.message:findi("tell me about the hole") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Librarian_Kesler.lua#L12) knowledge, priceless, worthless, bindings, value · variable |
| event\_say · 13 | e.message:findi("tell me about the underfoot") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Librarian_Kesler.lua#L14) Excellent, Underfoot, mysterious, choice, place, book, hope · variable |
| event\_say · 15 | e.message:findi("tell me about the old paineel") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Librarian_Kesler.lua#L16) contains, ancient, history, book, came · request · variable |

## I04454

**library assistant** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/library_assistant.lua)

NPC candidates 75017

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/library_assistant.lua#L6) Lots, Feel, scrolls, browse, books, place, file |

## I04424

**Linnleu Brackmar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Linnleu_Brackmar.lua)

NPC candidates 75082

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Linnleu_Brackmar.lua#L6) necromancy, including, research, valuable, widely · greeting · variable |

## I04425

**Lolenton** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Lolenton.lua)

Empty file. No dialogue inferred.

## I04426

**Mandaril Dark Knife** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Mandaril_Dark_Knife.lua)

NPC candidates 75111

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 13 | player:HasItem(18017) | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Mandaril_Dark_Knife.lua#L14) Mandaril, Dark, Knife, Truth, inventory, further, glances, obvious, purpose · directions, standing, question |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Mandaril_Dark_Knife.lua#L20) Desist, chitchat, prattle, someone, idle, talk |
| event\_trade · 26 | Fell Blade Guild Note #18017 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Mandaril_Dark_Knife.lua#L27) Dark, Truth, welcomed, yourself, learn, prove, young • SummonItem Blood-Spattered Tunic #13573 • Faction Heretics #265 100 • Faction Deepwater Knights #242 -100 • Faction Gate Callers #254 -100 • Faction Craftkeepers #231 -100 • Faction Crimson Hands #233 -100 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04427

**Marsa Folor** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Marsa_Folor.lua)

NPC candidates 75100

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Marsa_Folor.lua#L6) Can't, Weighing, Leave, valuables, capable, prying, hands, quick · greeting, standing, question · variable |

## I04428

**Miadera Shadowfyre** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Miadera_Shadowfyre.lua)

NPC candidates 75070

**Inputs** · hail / summoning of terror

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Miadera_Shadowfyre.lua#L9) \[summoning of Terror\] · Ahhhahahaha, Cazic, Thule, Terror, cazic-thule, summoning, apostle, blanket, tingles · directions |
| event\_say · 10 | e.message:findi("summoning of terror") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Miadera_Shadowfyre.lua#L11) Lord, Soptyvr, widowmistress, frightfully, fulfilling, summons, basalt |
| event\_trade · 17 | Eye of Urd #10523 + Basalt Drake Scales #19032 + Lens of Lord Soptyvr #14110 + Widowmistress Hair #14109 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Miadera_Shadowfyre.lua#L18) Terror, Quickly, prickling, apostles, chanters, standing, summoned · request, question • SummonItem Mundane Mask #14106 • Faction Heretics #265 150 • Faction Deepwater Knights #242 -30 • Faction Gate Callers #254 -30 • Faction Craftkeepers #231 -30 • Faction Crimson Hands #233 -30 • AddEXP 1000 • unique\_spawn #Avatar\_of\_Terror · 48240, 0, 0, 474, 1230, -37, 256 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04429

**Nadara Reloclen** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Nadara_Reloclen.lua)

NPC candidates 75099

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Nadara_Reloclen.lua#L6) Fear, Marsa, valuables, anyone's, property, honest, person · greeting · variable |

## I04430

**Nedorl Ipabrun** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Nedorl_Ipabrun.lua)

NPC candidates 75084

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Nedorl_Ipabrun.lua#L6) Buy, chitchat, leave, idle, mind · trade, standing |

## I04431

**Nivold Predd** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Nivold_Predd.lua)

NPC candidates 75071

**Inputs** · hail / summoning of dread / powder of reanimation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Nivold_Predd.lua#L7) \[summoning of Dread\] · Dread, summoning, disturb, assist, lest, plan · question |
| event\_say · 8 | e.message:findi("summoning of dread") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Nivold_Predd.lua#L9) \[powder of reanimation\] · Dread, Ishva, Mal, Fetch, Cazic, Thule, cazic-thule, reanimation, components, essential, mightiest · request |
| event\_say · 10 | e.message:findi("powder of reanimation") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Nivold_Predd.lua#L11) Seek, experimenting, necromancer, reanimating, populated, frequent · directions |
| event\_trade · 18 | (player:GetFaction(NPC) \< 5) and Ice Giant Toes #16540 + Griffon Eye #13739 + Brain of the Ishva Mal #14111 + Powder of Reanimation #14112 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Nivold_Predd.lua#L19) Commendable, Dread, Hurry, Fear, chanters, devotion, summoned, valuable, yourself • SummonItem Mundane Shield #14105 • Faction Heretics #265 400 • Faction Deepwater Knights #242 -400 • Faction Gate Callers #254 -400 • Faction Craftkeepers #231 -400 • Faction Crimson Hands #233 -400 • AddEXP 1000 • GiveCash 0, 0, 0, 6 • unique\_spawn avatar\_of\_dread · 75164, 0, 0, 474, 1230, -37, 256 |
| event\_trade · 30 | otherwise | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Nivold_Predd.lua#L31) Incompetence, Cazic, Thule, cazic-thule, anything, faithful, reagents, amongst |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |

## I04432

**Noclin Saah** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Noclin_Saah.lua)

NPC candidates 75000

**Inputs** · hail / matters of importance / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Noclin_Saah.lua#L7) \[matters of importance\] · Leave, importance, yourself, matters, ponder, fool · greeting, standing, conflict |
| event\_say · 8 | e.message:findi("matters of importance") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Noclin_Saah.lua#L9) \[reward\] · Hrm, apprentices, interested, attention, skeleten, affairs · request, hunt, gratitude |
| event\_say · 10 | e.message:findi("reward") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Noclin_Saah.lua#L11) Speak, finished, reward, simple, leave, task · gratitude, standing |
| event\_trade · 17 | Rotting Femur #7107 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Noclin_Saah.lua#L18) obviously, worthless, presence, removed, labors · gratitude • SummonItem Noclin's Femur #7106 • Faction Heretics #265 1 • Faction Deepwater Knights #242 -1 • Faction Gate Callers #254 -1 • Faction Craftkeepers #231 -1 • Faction Crimson Hands #233 -1 • AddEXP 5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04433

**Pardas Nalue** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Pardas_Nalue.lua)

NPC candidates 75102

**Inputs** · Hail / what advertisement? / Yes, I like it / yes, its absolutely fabulous

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Pardas_Nalue.lua#L6) \[advertisement\] · Care, advertisement, absolutely, wonderful, slaving, choose · greeting, question · variable |
| event\_say · 7 | e.message:findi("what advertisement?") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Pardas_Nalue.lua#L8) Excellent, Pardas, Nalue's, Sinfully, Handsome, Tailor, everything, looking, almost, goes · question |
| event\_say · 9 | e.message:findi("Yes, I like it") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Pardas_Nalue.lua#L10) Isn't, absolutely, fabulous, pouring, folks, let's · question |
| event\_say · 11 | e.message:findi("yes, its absolutely fabulous") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Pardas_Nalue.lua#L12) Isn't, absolutely, fabulous, pouring, folks, let's · question |

## I04455

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/player.lua)

Empty file. No dialogue inferred.

## I04434

**Rallia Hapera** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Rallia_Hapera.lua)

NPC candidates 75079

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Rallia_Hapera.lua#L6) Thankyou, everything, looking, coming, wares, trip · greeting · variable |

## I04435

**Royal Guard Lilkus** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Lilkus.lua)

NPC candidates 75074

**Inputs** · hail / business / job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Lilkus.lua#L7) \[have business with the Overlord / job\] · None, Overlord, business, heretics, further, looking, ground · trade |
| event\_say · 8 | e.message:findi("business") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Lilkus.lua#L9) Overlord, Sheltian, announce, audience, business, whatever, arrival · directions |
| event\_say · 10 | e.message:findi("job") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Lilkus.lua#L11) Paineel, administer, annoyances, threatened, campaigns, hindered · request, hunt, directions |
| event\_trade · 17 | Kobold Molar #1761 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Lilkus.lua#L18) Sheltuin, important, perform, reward, dogs, slay · hunt, gratitude · variable • AddEXP 2000 • GiveCash 8, 2, 1, 0 • Faction Craftkeepers #231 -1 • Faction Crimson Hands #233 -1 • Faction Heretics #265 10 • Faction Deepwater Knights #242 -1 • Faction Gate Callers #254 -1 |
| event\_trade · 17>19 | Kobold Molar #1761 → eq.ChooseRandom(1, 2, 3, 4, 5, 6, 7, 8, 9, 10) == 1 | SummonItem pool Small Ringmail Sleeves #3120 \| Small Ringmail Pants #3123 \| Small Ringmail Neckguard #3115 \| Small Ringmail Mantle #3117 \| Small Ringmail Gloves #3122 \| Small Ringmail Coif #3113 \| Small Ringmail Coat #3116 \| Small Ringmail Cape #3118 \| Small Ringmail Bracelet #3121 \| Small Ringmail Boots #3124 \| Small Ringmail Be |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04436

**Royal Guard Sheltuin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Sheltuin.lua)

NPC candidates 75073

**Inputs** · hail / i wish an audience with the overlord / interested / fool / important task / be the knight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Sheltuin.lua#L7) completely, ignoring, appears |
| event\_say · 8 | e.message:findi("i wish an audience with the overlord") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Sheltuin.lua#L9) \[interested\] · Overlord, experience, interested, annoyance, however, anyone · question · variable |
| event\_say · 10 | e.message:findi("interested") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Sheltuin.lua#L11) \[fool\] · Erudites, However, adventurous, attempting, movements, frequent, person's · request, hunt, conflict |
| event\_say · 12 | e.message:findi("fool") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Sheltuin.lua#L13) Whoever, Erudite, obviously, disguise, outsider, appears, attempt · request, directions |
| event\_say · 14 | e.message:findi("important task") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Sheltuin.lua#L15) \[be the knight\] · Odus, against, greater, kobolds, allies, answer · question |
| event\_say · 16 | e.message:findi("be the knight") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Sheltuin.lua#L17) Deliver, Lyris, Moonbane, Qeynos, Follow, instructions, aqueducts, locked, below, chest · request |
| event\_say · 16>18 | e.message:findi("be the knight") → not player:HasItem(1792) | SummonItem Heavy Locked Chest #1792 |
| event\_trade · 26 | Large Empty Crate #1773 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Sheltuin.lua#L27) Hmmm, Arcane, Keletha, Nightweaver, transported, brothers, examine, implies, report · request, directions, question • SummonItem Envelope with dust sample #1774 • AddEXP 137180 |
| event\_trade · 30 | Heretic's Report #1775 | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Sheltuin.lua#L31) suprisingly, measured, intense, reading, redden • [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Sheltuin.lua#L32) information, bringing, building, rewarded, supplier · request, hunt, directions, standing • AddEXP 137180 |
| event\_trade · 34 | Crate full of Ore #1776 + Courier's Head #1777 + Sealed Letter #18174 + Supplier's Head #1778 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Sheltuin.lua#L35) \[important task\] · Honestly, Knight, Fear, Wear, Ridossan, intelligence, conspiracy, important, strength, ancient · request · variable • AddEXP 137180 • SummonItem Leggings of Ridossan #1764 |
| event\_trade · 38 | Empty Jar #1892 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Royal_Guard_Sheltuin.lua#L39) Wear, Ridossan, crusader, carried, pride, tunic, plan • SummonItem Tunic of Ridossan #1765 • AddEXP 2000 • Faction Heretics #265 10 • Faction Craftkeepers #231 -1 • Faction Crimson Hands #233 -1 • Faction Deepwater Knights #242 -1 • Faction Gate Callers #254 -1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04437

**Sejako Mujan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sejako_Mujan.lua)

NPC candidates 75117

**Inputs** · hail / speak elsewhere / current research / samples

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sejako_Mujan.lua#L7) \[speak elsewhere\] · Shhhh, Alaria, elsewhere, speak, voice, down, keep |
| event\_say · 8 | e.message:findi("speak elsewhere") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sejako_Mujan.lua#L9) \[current research\] · Follow, research, current, discuss, assist |
| event\_say · 10 | e.message:findi("current research") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sejako_Mujan.lua#L11) \[samples\] · Recently, Stonebrunt, Mountains, Kejekans, Erudin, Odus, Titans, encountering, investigate, manipulate, physiology, abilities |
| event\_say · 12 | e.message:findi("samples") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sejako_Mujan.lua#L13) Titans, sabretooth, sightings, gorilla, leopard, require |
| event\_trade · 19 | Gigantic Gorilla Fang #6957 + Giant Sabertooth Fang #6943 + Giant Leopard Fang #6959 + Ancient Snake Rattle #6948 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sejako_Mujan.lua#L22) Excellent, information, research, valuable, provide, spirit • SummonItem Staff of the Moribund Spirits #2568 • AddEXP 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04438

**Sern Adolia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sern_Adolia.lua)

NPC candidates 75072

**Inputs** · hail / i seek knowledge / duties / assist / chips / vial

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 50, x + 50, y - 50, y + 50 |
| event\_enter · 13 | player:HasItem(18019) | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sern_Adolia.lua#L14) Sern, Adolia, Cazic, Thule, cazic-thule, inventory, further, glances, obvious · standing, question |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sern_Adolia.lua#L20) \[seek the knowledge\] · Temple, Fear, contemplations, disturbing, knowledge, meditate, reason · directions, question |
| event\_say · 21 | e.message:findi("i seek knowledge") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sern_Adolia.lua#L22) necromancers, concoction, developed, devotion, ingested · request, directions |
| event\_say · 23 | e.message:findi("duties") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sern_Adolia.lua#L24) \[assist me in summoning\] · Cazic, Thule, Fright, Terror, Dread, Faceless, researching, currently, summoning, devotion, avatars · question |
| event\_say · 25 | e.message:findi("assist") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sern_Adolia.lua#L26) \[charred bone chips / vial of Tunare's Breath\] · Fright, Fetch, Tunare's, Breath, mummification, components, charred, process, require · request |
| event\_say · 27 | e.message:findi("chips") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sern_Adolia.lua#L28) Obretl, Rathmana, Allin, Ortallius, Solusek, Slay, abomination, necromancer, existence, pathetic, skeleton · request, hunt |
| event\_say · 29 | e.message:findi("vial") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sern_Adolia.lua#L30) Tunare's, Breath, Fier, Dal, Soldiers, Tunare, Seek, Kalayia, Faydarks, Procure, Shed, life-giving, fier'dal, reagents · directions, conflict |
| event\_trade · 36 | Harbingers of Fear Guild Note #18019 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sern_Adolia.lua#L37) Dark, Truth, welcomed, yourself, learn, prove, young • SummonItem Blood-Spattered Tunic #13573 • Faction Heretics #265 100 • Faction Deepwater Knights #242 -100 • Faction Gate Callers #254 -100 • Faction Craftkeepers #231 -100 • Faction Crimson Hands #233 -100 • AddEXP 100 |
| event\_trade · 46 | Infected Rat Livers #13270 + Infected Rat Livers #13270 + Infected Rat Livers #13270 + Infected Rat Livers #13270 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sern_Adolia.lua#L47) \[duties\] · Lord, Cazic, Thule, contemplations, continue, granted, reaping, rewards · gratitude • SummonItem Initiate Symbol of Cazic-Thule #1437 • AddEXP 200 • GiveCash 8, 5, 0, 0 • Faction Heretics #265 10 • Faction Deepwater Knights #242 -30 • Faction Gate Callers #254 -30 • Faction Craftkeepers #231 -30 • Faction Crimson Hands #233 -30 |
| event\_trade · 56 | Zombie Skin #13074 + Embalming Dust #16990 + Charred Bone Chips #14102 + Vial of Tunare's Breath #14103 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sern_Adolia.lua#L57) Excellent, Lord, Cazic, Thule, Atdehim, Sqonci, immeasurably, cazic-thule, components, research, further · variable • SummonItem Fright Forged Helm #14100 • AddEXP 1000 • Faction Heretics #265 150 • Faction Deepwater Knights #242 -30 • Faction Gate Callers #254 -30 • Faction Craftkeepers #231 -30 • Faction Crimson Hands #233 -30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04439

**Sheras Milaku** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sheras_Milaku.lua)

NPC candidates 75107

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Sheras_Milaku.lua#L6) Feel, browsing, purchase, intend, peruse, wares · greeting · variable |

## I04440

**Shevra Kollintar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shevra_Kollintar.lua)

NPC candidates 75109

**Inputs** · hail / make myself useful \| make yourself useful / the high council

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shevra_Kollintar.lua#L7) \[make yourself useful\] · Unless, Lord, Cazic, Thule, Him, cazic-thule, meditations, training, yourself, someone · request |
| event\_say · 8 | e.message:findi("make myself useful") or e.message:findi("make yourself useful") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shevra_Kollintar.lua#L9) \[the High Council\] · Malik, Zaren, High, Council, Golden, Roosters, Pass, Hold, Erudin, Palace, Hunt, information, containing, roosters' · request, hunt, gratitude |
| event\_say · 10 | e.message:findi("the high council") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shevra_Kollintar.lua#L11) High, Council, Erudin, Beware, governing, enemies, warmly, board, sworn · warning |
| event\_trade · 17 | Sealed Letter #12270 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shevra_Kollintar.lua#L18) Wear, certainly, excellent, doubts, work · variable • SummonItem pool Blackened Iron Coif #3040 \| Blackened Iron Collar #3042 \| Blackened Iron Mail #3043 \| Blackened Iron Spaulder #3044 \| Blackened Iron Waistband #3046 \| Blackened Iron Armplates #3047 \| Blackened Iron Bracers #3048 \| Blackened Iron Gloves #3049 \| Blackened Iron Legplates #3050 \| Blackened Iron Boots #3051 • Faction Heretics #265 5 • Faction Deepwater Knights #242 -5 • Faction Gate Callers #254 -5 • Faction Craftkeepers #231 -5 • Faction Crimson Hands #233 -5 • AddEXP 250 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04441

**Shwara Volerno** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua)

NPC candidates 75015

**Inputs** · hail / clothing / important research / new information / cap / gloves / wristband / sleeves / boots / pantaloons / robe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L9) \[clothing\] · Abattoir, Cazicite, Shwara, Volerno, Mistress, Necromancy, Necromantic, Abattoirs, Paineel, Erudin, conducting, unprepared, obtaining, residents · greeting |
| event\_say · 10 | e.message:findi("clothing") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L11) \[important research / abattoir initiate cap / abattoir initiate wristband / abattoir initiate gloves / abattoir initiate boots / abattoir initiate sleeves / abattoir initiate pantaloons / abattoir initiate robe\] · Curing, Kit, Abattoir, Initiate, Clothing, components, pantaloons, according, fabricate, important · request, question • SummonItem Curing Kit #17125 |
| event\_say · 13 | e.message:findi("important research") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L14) \[new information\] · Cazicites, Abattoir, Necromancers, Norrath, Erudin, Despite, studiousness, information, assistance, beneficial, themselves |
| event\_say · 15 | e.message:findi("new information") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L16) Abattoir, Kobold, Spiritist, Warrens, Clan, Kolbok, Paineel, necromantic, possibility, discovered, parchments, possession · request, directions |
| event\_say · 17 | e.message:findi("cap") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L18) \[silk thread\] · Abattoir, Initiate, Cap, Curing, Kit, Tattered, Pattern, components, necessary, combine, obtain, thread • SummonItem Tattered Cap Pattern #19555 · 1 |
| event\_say · 20 | e.message:findi("gloves") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L21) \[silk thread\] · Abattoir, Initiate, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, necessary, combine, obtain, thread • SummonItem Tattered Glove Pattern #19559 · 1 |
| event\_say · 23 | e.message:findi("wristband") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L24) \[silk thread\] · Abattoir, Wristband, Curing, Kit, Tattered, Pattern, components, necessary, initiate, combine, obtain • SummonItem Tattered Wristband Pattern #19558 · 1 |
| event\_say · 26 | e.message:findi("sleeves") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L27) \[silk thread\] · Abattoir, Initiate, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, combine, obtain, thread • SummonItem Tattered Sleeve Pattern #19557 · 1 |
| event\_say · 29 | e.message:findi("boots") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L30) \[silk thread\] · Abattoir, Initiate, Boots, Curing, Kit, Tattered, Boot, Pattern, components, necessary, combine, obtain, thread • SummonItem Tattered Boot Pattern #19561 · 1 |
| event\_say · 32 | e.message:findi("pantaloons") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L33) \[silk thread\] · Abattoir, Initiate, Pantaloons, Curing, Kit, Tattered, Leggings, Pattern, components, necessary, combine, obtain, thread • SummonItem Tattered Pant Pattern #19560 · 1 |
| event\_say · 35 | e.message:findi("robe") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L36) \[silk thread\] · Abattoir, Initiate, Robe, Curing, Kit, Tattered, Pattern, components, necessary, combine, obtain, thread • SummonItem Tattered Robe Pattern #11395 · 1 |
| heretic\_faction · - | — | Faction Heretics #265 1 |
| heretic\_faction · - | — | Faction Deepwater Knights #242 -3 |
| heretic\_faction · - | — | Faction Gate Callers #254 -3 |
| heretic\_faction · - | — | Faction Craftkeepers #231 -3 |
| heretic\_faction · - | — | Faction Crimson Hands #233 -3 |
| event\_trade · 51 | Arcane Kobold Parchments #20420 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L52) Abattoirs, Rough, Abattoir, Staff, Giant, Briar, Snake, Skin, Petrified, Eyeball, experienced, immediately, researchers, translators · request, gratitude · variable • SummonItem Rough Abattoir Initiate Staff #20358 • heretic\_faction heretic\_faction e |
| event\_trade · 55 | Rough Abattoir Initiate Staff #20358 + Giant Briar Snake Skin #20356 + Petrified Eyeball #20402 | [L56 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L56) Giant, Briar, Snake, Skin, Petrified, Eyeball, shimmering, substance, tarnishes, fashions, fastens • [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Shwara_Volerno.lua#L57) Abattoirs, Initiate, Staff, pursuit, power, serve · variable • SummonItem Abattoir Initiate Staff #20418 • heretic\_faction heretic\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04442

**Soulbinder Tomas** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Soulbinder_Tomas.lua)

NPC candidates 75115

See the source for control flow or shared behavior.

## I04443

**Talloth Vara** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Talloth_Vara.lua)

NPC candidates 75077

**Inputs** · Hail / what dark truth / what necromancers / what rivals / who is dartain / what real truth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Talloth_Vara.lua#L6) \[Dark Truth\] · Anthenaeum, Necromanita, Seekers, Dark, Truth, knowledge, serves, stores, place · greeting · variable |
| event\_say · 7 | e.message:findi("what dark truth") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Talloth_Vara.lua#L8) \[necromancers / real truth\] · Dark, Truth, Paineel, necromancers, interesting, learn, real, seek · directions |
| event\_say · 9 | e.message:findi("what necromancers") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Talloth_Vara.lua#L10) \[rivals\] · Seekers, Dark, Truth, Speaker, Coriante, Verisue, necromancers, current, however, called, leader |
| event\_say · 11 | e.message:findi("what rivals") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Talloth_Vara.lua#L12) \[Dartain\] · Coriante, Darton, Seeker's, Chief, Researcher, Dartain, descendant, individual, position, respect, support |
| event\_say · 13 | e.message:findi("who is dartain") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Talloth_Vara.lua#L14) Erudin, During, Hole, catastrophic, conflicts, performed, heretics, effects · variable |
| event\_say · 15 | e.message:findi("what real truth") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Talloth_Vara.lua#L16) Seekers, Dark, Truth, by-product, necromancy, actually, believe, whereas |

## I04444

**Taralani Rahnta** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Taralani_Rahnta.lua)

NPC candidates 75095

**Inputs** · Hail / what skeletal servants

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Taralani_Rahnta.lua#L6) \[skeletal servants\] · Fear, appreciate, countrymen, purchase, servants, skeletal · gratitude, greeting · variable |
| event\_say · 7 | e.message:findi("what skeletal servants") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Taralani_Rahnta.lua#L8) Can't, Heh, Don't, Say, interesting, incredibly, servants, bussing, cheaply · question |
| event\_trade · 13 | platinum 1000 | SummonItem Kejekan Tool Kit #17062 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04445

**Taria Clayspinner** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Taria_Clayspinner.lua)

NPC candidates 75098

**Inputs** · Hail / what special orders

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Taria_Clayspinner.lua#L6) \[special orders\] · Norrath, statuettes, realistic, lifelike, depicts, special · greeting · variable |
| event\_say · 7 | e.message:findi("what special orders") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Taria_Clayspinner.lua#L8) Cazic, Thule, cazic-thule, statuettes, worshipers, worshiper, practice |

## I04446

**Tentus Brackmar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Tentus_Brackmar.lua)

NPC candidates 75096

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Tentus_Brackmar.lua#L6) priceless, yourself, break, items, watch · trade |

## I04447

**Tormented Soul** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Tormented_Soul.lua)

NPC candidates 75030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Soul Trap #7114 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Tormented_Soul.lua#L7) Ahhh, Release, Curse, Azrax, damnation, leather, filthy, sweet, bind · question • SummonItem Mantle of Souls #7105 • AddEXP 1000 • Faction Heretics #265 10 • Faction Deepwater Knights #242 -10 • Faction Gate Callers #254 -10 • Faction Craftkeepers #231 -10 • Faction Crimson Hands #233 -10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04448

**Velana Kelmuza** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Velana_Kelmuza.lua)

NPC candidates 75045

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Velana_Kelmuza.lua#L6) faring, hope · greeting · variable |

## I04449

**Winnla Crestus** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Winnla_Crestus.lua)

NPC candidates 75101

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Winnla_Crestus.lua#L6) Cazic, Thule, cazic-thule, chatter, endless, peruse, keeps · hunt, greeting · variable |

## I04450

**Yenlr Undraie** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua)

NPC candidates 75116

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yenlr_Undraie.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04451

**Yvonne Ani** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yvonne_Ani.lua)

NPC candidates 75081

**Inputs** · Hail / seekers / herbs

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yvonne_Ani.lua#L6) \[the Seekers of the Dark Truth\] · Feel, Seekers, Dark, Truth, generally, purchase, whatever, stocked, welcome · greeting · variable |
| event\_say · 7 | e.message:findi("seekers") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yvonne_Ani.lua#L8) \[herbs\] · Seekers, Paineel, knowledgeable, necromancers, purchase, guild, herbs · question |
| event\_say · 9 | e.message:findi("herbs") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/paineel/Yvonne_Ani.lua#L10) necromancers, preservation, properties, typically, useful · question |

