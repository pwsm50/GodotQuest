# Rivervale · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Ace Slighthand](#i05866) · [Artisan Bill Whistletop](#i05868) · [Artisan Bill Whistletop copy](#i05867) · [Bartle Barnick](#i05869) · [Beek Guinders](#i05870) · [Bipdo Hargin](#i05871) · [Blinza Toepopal](#i05872) · [Bodbin Gimple](#i05873) · [Charlotte Diggs](#i05874) · [Daleen Leafsway](#i05875) · [Dalorio Blistbobble](#i05876) · [Deputy Alltin](#i05877) · [Deputy Antana](#i05878) · [Deputy Banto](#i05879) · [Deputy Beedo](#i05880) · [Deputy Cheel](#i05881) · [Deputy Chopo](#i05882) · [Deputy Deego](#i05883) · [Deputy Dopkin](#i05884) · [Deputy Finlip](#i05885) · [Deputy Fozon](#i05886) · [Deputy Goltin](#i05887) · [Deputy Gozan](#i05888) · [Deputy Heepo](#i05889) · [Deputy Higley](#i05890) · [Deputy Higrin](#i05891) · [Deputy Hiltop](#i05892) · [Deputy Jeggin](#i05893) · [Deputy Kapop](#i05894) · [Deputy Leeot](#i05895) · [Deputy Lowmot](#i05896) · [Deputy Millin](#i05897) · [Deputy Niepo](#i05898) · [Deputy Olo](#i05899) · [Deputy Percin](#i05900) · [Deputy Pigon](#i05901) · [Deputy Pittin](#i05902) · [Deputy Quillto](#i05903) · [Deputy Raynin](#i05904) · [Deputy Regno](#i05905) · [Deputy Rollin](#i05906) · [Deputy Sertlin](#i05907) · [Deputy Shelmy](#i05908) · [Deputy Tilo](#i05909) · [Deputy Tizzin](#i05910) · [Deputy Tocat](#i05911) · [Deputy Tonlo](#i05912) · [Deputy Zopo](#i05913) · [Exterminator Sutten](#i05914) · [Fiddy Bobick](#i05915) · [Gaffin Deeppockets](#i05916) · [Gapeers Johhanis](#i05917) · [Hebber Druneny](#i05918) · [Hendi Mrubble](#i05919) · [Hibbs Rootenpaw](#i05920) · [Ilscent Tagglefoot](#i05921) · [Jimbledorp Heptybak](#i05922) · [Jimji Bottletoe](#i05923) · [Kaya Cloudfoot](#i05924) · [Kevlin Diggs](#i05925) · [Kizzie Mintopp](#i05926) · [Laryen Lycanthrope](#i05927) · [Lendel Deeppockets](#i05928) · [Mangler](#i05929) · [Marshal Anrey](#i05930) · [Marshal Ghobber](#i05931) · [Marshal Lanena](#i05932) · [Mayor Gubbin](#i05933) · [Megosh Thistlethorn](#i05934) · [Nillipuss](#i05935) · [player](#i05947) · [Reebo Leafsway](#i05936) · [Rellix](#i05937) · [Rueppy Kutpurse](#i05938) · [Shakey Scarecrow](#i05939) · [Sheriff Roglio](#i05940) · [Silna Songsmith](#i05941) · [Soulbinder Hoggle Grubbytoe](#i05942) · [Teelie Meegles](#i05943) · [Thekela Meepup](#i05944) · [Toelia Snuckery](#i05945) · [Uner Gnarltrunk](#i05946)

## I05866

**Ace Slighthand** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Ace_Slighthand.lua)

NPC candidates 19090

**Inputs** · hail / kevlin / gold

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Ace_Slighthand.lua#L8) \[Kevlin / task\] · Fool's, Gold, Don't, Kevlin, interested, looking, welcome, afford, drink · greeting, trade, conflict |
| event\_say · 9 | e.message:findi("kevlin") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Ace_Slighthand.lua#L10) \[gold\] · Kevlin, Diggs, Rivervale, Deeppockets, Mayor, Gubbin, collect, someone, across, family, friend · request, trade |
| event\_say · 11 | e.message:findi("gold") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Ace_Slighthand.lua#L12) Mangler, cutpurse, mangled, leaves, keeps, money · request |
| event\_trade · 19 | Kevlin's Debt #13182 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Ace_Slighthand.lua#L20) Heh, career, ahead, work • AddEXP 300 • GiveCash 10, 4, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05868

**Artisan Bill Whistletop** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Artisan_Bill_Whistletop.lua)

NPC candidates 19150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | player.RaceName ~= "Halfling" | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Artisan_Bill_Whistletop.lua#L5) Another, Rivervale, fine · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05867

**Artisan Bill Whistletop copy** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Artisan_Bill_Whistletop%2520copy.lua)

**Inputs** · hail / history / going / significance / armor / symbol / tasks

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Artisan_Bill_Whistletop%2520copy.lua#L11) \[history\] · Artisan, Bill, Whistletop, Rivervale, Imagine, compendium, compiling, complete, startled, century · variable |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("history") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Artisan_Bill_Whistletop%2520copy.lua#L13) \[going on\] · Artisan, Bill, Whistletop, Rivervale, whatever's, exactly, history, almost, moment |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("going") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Artisan_Bill_Whistletop%2520copy.lua#L15) \[significance\] · Artisan, Bill, Whistletop, Yeah, Hmm, significance, everything, historical, fishing, history |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("significance") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Artisan_Bill_Whistletop%2520copy.lua#L17) \[armor patterns / cultural symbol patterns\] · Artisan, Bill, Whistletop, Heck, Boy, competition, everything, displayed, important, cultural |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("armor") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Artisan_Bill_Whistletop%2520copy.lua#L19) Artisan, Bill, Whistletop, Runnyeye, Goblin, Beholder's, Maze, Anyway, adventuring, interested, fractured, materials, somewhere · request, question |
| event\_say · 9>20 | player.BaseRace == NPC.BaseRace → e.message:findi("symbol") | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Artisan_Bill_Whistletop%2520copy.lua#L21) \[tasks\] · Artisan, Bill, Whistletop, You're, interested, cultural, patterns, symbol, short · request, question |
| event\_say · 9>22 | player.BaseRace == NPC.BaseRace → e.message:findi("tasks") | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Artisan_Bill_Whistletop%2520copy.lua#L23) Artisan, Bill, Whistletop, impressions, interesting, impression, magically, patterns · request, directions |
| event\_say · 26 | otherwise | [L27 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Artisan_Bill_Whistletop%2520copy.lua#L27) Artisan, Bill, Whistletop, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
| event\_task\_accepted · 86 | e.task\_id == 5784 or e.task\_id == 5785 or e.task\_id == 5786 | SummonItem Blessed Impression Book #34997 |
| event\_task\_accepted · 88 | e.task\_id == 5787 or e.task\_id == 5788 or e.task\_id == 5789 | SummonItem Revered Impression Book #34998 |
| event\_task\_accepted · 90 | e.task\_id == 5790 | SummonItem Sacred Impression Book #34999 |
| event\_task\_accepted · 92 | e.task\_id == 5791 | SummonItem Eminent Impression Book #35000 |
| event\_task\_accepted · 95 | e.task\_id == 5792 | SummonItem Exalted Impression Book #35017 |
| event\_task\_accepted · 97 | e.task\_id == 5793 | SummonItem Sublime Impression Book #35018 |
| event\_task\_accepted · 99 | e.task\_id == 6955 | SummonItem ? #88388 |
| event\_task\_accepted · 101 | e.task\_id == 7070 | SummonItem Illustrious Impression Book #17835 |
| event\_task\_accepted · 103 | e.task\_id == 7071 | SummonItem ? #54449 |
| event\_task\_accepted · 105 | e.task\_id == 7078 | SummonItem ? #55727 |
| event\_trade · 113>115 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5784,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Halfling Culture #38448 |
| event\_trade · 113>118 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5787,4) and Revered Impression Book #34998 | QuestReward Revered Book of Halfling Culture #38449 |
| event\_trade · 113>121 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Halfling Culture #38450 |
| event\_trade · 113>124 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Halfling Culture #38451 |
| event\_trade · 113>128 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Halfling Culture #35755 |
| event\_trade · 113>131 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Halfling Culture #35756 |
| event\_trade · 113>134 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49967 |
| event\_trade · 113>137 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123419 |
| event\_trade · 113>140 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112553 |
| event\_trade · 113>143 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134602 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05869

**Bartle Barnick** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bartle_Barnick.lua)

NPC candidates 19043

**Inputs** · moss toe cap / moss toe bracer / moss toe gloves / moss toe boots / moss toe sleeves / moss toe leggings / moss toe tunic / silk thread / sewing kit / loom

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("moss toe cap") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bartle_Barnick.lua#L6) \[silk thread\] · Moss, Toe, Cap, Mail, Assembly, Kit, Tattered, Pattern, components, necessary, assemble, combine, require • SummonItem Tattered Cap Pattern #19555 |
| event\_say · 9 | e.message:findi("moss toe bracer") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bartle_Barnick.lua#L10) \[silk thread\] · Moss, Toe, Bracer, Mail, Assembly, Kit, Tattered, Wristband, Pattern, components, necessary, assemble, combine, require • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 13 | e.message:findi("moss toe gloves") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bartle_Barnick.lua#L14) \[silk thread\] · Moss, Toe, Gloves, Mail, Assembly, Kit, Tattered, Glove, Pattern, components, necessary, assemble, combine, require • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 17 | e.message:findi("moss toe boots") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bartle_Barnick.lua#L18) \[silk thread\] · Moss, Toe, Boots, Mail, Assembly, Kit, Tattered, Boot, Pattern, components, necessary, assemble, combine, require • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 21 | e.message:findi("moss toe sleeves") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bartle_Barnick.lua#L22) \[silk thread\] · Moss, Toe, Sleeves, Mail, Assembly, Kit, Tattered, Pattern, components, necessary, assemble, combine, patella • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 25 | e.message:findi("moss toe leggings") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bartle_Barnick.lua#L26) \[silk thread\] · Moss, Toe, Leggings, Mail, Assembly, Kit, Tattered, Pants, Pattern, components, necessary, assemble, combine, require • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 29 | e.message:findi("moss toe tunic") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bartle_Barnick.lua#L30) \[silk thread\] · Moss, Toe, Tunic, Mail, Assembly, Kit, Tattered, Pattern, components, necessary, undamaged, assemble, combine • SummonItem Tattered Tunic Pattern #19556 |
| event\_say · 33 | e.message:findi("silk thread") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bartle_Barnick.lua#L34) \[sewing kit / loom\] · Silk, Thread, Two, spiderling, community, combined, create, sewing |
| event\_say · 35 | e.message:findi("sewing kit") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bartle_Barnick.lua#L36) Meeka, Diggs, Rivervale, Fools, Gold, Tavern, peddles, provide, behind, center, sewing · trade |
| event\_say · 37 | e.message:findi("loom") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bartle_Barnick.lua#L38) Meeka, Diggs, Rivervale, Fools, Gold, Tavern, peddles, provide, behind, center, sewing · trade |
| event\_trade · 48 | Letter to Bartle Barnick #19629 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bartle_Barnick.lua#L49) \[moss toe cap / moss toe bracer / moss toe gloves / moss toe boots / moss toe sleeves / moss toe leggings / moss toe tunic\] · Karana, Storm, Reapers, Moss, Toe, Leather, comfortable, components, protective, according, assembled · question • SummonItem Mail Assembly Kit #17124 |
| event\_trade · 51 | otherwise | return\_items NPC, player, e.trade |

## I05870

**Beek Guinders** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Beek_Guinders.lua)

NPC candidates 19112

**Inputs** · hail / help / gather some thing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18731) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Beek_Guinders.lua#L11) Beek, Guinders, Guild, Master, Read, commanding, inventory, halfling, training, friend · greeting |
| event\_say · 16 | e.message:findi("hail") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Beek_Guinders.lua#L17) \[help help\] · Hay, enthusiastically, moment, trying, waves, young · directions · variable • [L17 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Beek_Guinders.lua#L17) See source |
| event\_say · 18 | e.message:findi("help") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Beek_Guinders.lua#L19) \[gather some things gather some things\] · Seems, experimenting, supplies, hurting, methods, running · request, directions · variable • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Beek_Guinders.lua#L19) gather, things · request |
| event\_say · 20 | e.message:findi("gather some thing") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Beek_Guinders.lua#L21) Ahhh, Okay, Thicket, Hurry, completely, excellent, berries, handful, perfect · directions |
| event\_trade · 28 | Tattered Note #18731 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Beek_Guinders.lua#L29) \[trades trades\] · Aye, Beek, Guinders, Chapel, Mischief, Wear, Thekela, Meepup, experienced, guildmaster, fur-footed, available, instruct · greeting · variable • [L29 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Beek_Guinders.lua#L29) trades • SummonItem Faded Gold Felt Tunic\* #13538 • Faction Priests of Mischief #300 100 • Faction Mayor Gubbin #286 15 • Faction Guardians of the Vale #263 15 • AddEXP 100 |
| event\_trade · 36 | Berries #13045 + Ruined Wolf Pelt #13782 + Ruined Wolf Pelt #13782 + Black Wolf Skin #13758 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Beek_Guinders.lua#L37) Here's, materials, troubles, friend, little, found · directions, standing • SummonItem pool Spell: Courage #15202 \| Spell: Cure Poison #15203 \| Spell: Divine Aura #15207 \| Spell: Flash of Light #15201 \| Spell: Minor Healing #15200 \| Spell: Spook the Dead #15209 \| Spell: Strike #15014 \| Spell: True North #15205 \| Spell: Yaulp #15210 \| Spell: Cure Blindness #15212 \| Spell: Cure Disease #15213 \| Spell: Furo • Faction Priests of Mischief #300 10 • Faction Mayor Gubbin #286 10 • Faction Guardians of the Vale #263 10 • AddEXP 100 • GiveCash 23, 13, 0, 0 |
| event\_trade · 45 | otherwise | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Beek_Guinders.lua#L46) Whoooops, Don't, berries, dawdle, reward, ruined, along · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05871

**Bipdo Hargin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bipdo_Hargin.lua)

NPC candidates 19041

**Inputs** · hail / thorn mail coif / thorn mail bracer / thorn mail gloves / thorn mail boots / thorn mail sleeves / thorn mail leggings / thorn mail tunic / silk thread

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bipdo_Hargin.lua#L6) alone, leave, busy · standing |
| event\_say · 7 | e.message:findi("thorn mail coif") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bipdo_Hargin.lua#L8) \[silk thread\] · Thorn, Mail, Coif, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, assemble, combine • SummonItem Tattered Cap Pattern #19555 · 1 |
| event\_say · 10 | e.message:findi("thorn mail bracer") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bipdo_Hargin.lua#L11) \[silk thread\] · Thorn, Mail, Bracer, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, assemble, combine • SummonItem Tattered Wristband Pattern #19558 · 1 |
| event\_say · 13 | e.message:findi("thorn mail gloves") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bipdo_Hargin.lua#L14) \[silk thread\] · Thorn, Mail, Gloves, Assembly, Kit, Tattered, Glove, Pattern, components, drakeling, necessary, assemble, combine • SummonItem Tattered Glove Pattern #19559 · 1 |
| event\_say · 16 | e.message:findi("thorn mail boots") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bipdo_Hargin.lua#L17) \[silk thread\] · Thorn, Mail, Boots, Assembly, Kit, Tattered, Boot, Pattern, components, drakeling, necessary, assemble, combine • SummonItem Tattered Boot Pattern #19561 · 1 |
| event\_say · 19 | e.message:findi("thorn mail sleeves") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bipdo_Hargin.lua#L20) \[silk thread\] · Thorn, Mail, Sleeves, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, assemble, combine • SummonItem Tattered Sleeve Pattern #19557 · 1 |
| event\_say · 22 | e.message:findi("thorn mail leggings") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bipdo_Hargin.lua#L23) \[silk thread\] · Thorn, Mail, Leggings, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, assemble, combine • SummonItem Tattered Pant Pattern #19560 · 1 |
| event\_say · 25 | e.message:findi("thorn mail tunic") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bipdo_Hargin.lua#L26) \[silk thread\] · Thorn, Mail, Tunic, Assembly, Kit, Tattered, Pattern, components, drakeling, necessary, assemble, pristine • SummonItem Tattered Tunic Pattern #19556 · 1 |
| event\_say · 28 | e.message:findi("silk thread") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bipdo_Hargin.lua#L29) 2, spiderling, together, combine, sewing, thread |
| event\_trade · 36 | Letter to Bipdo Hargin #19627 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bipdo_Hargin.lua#L37) \[thorn mail coif / thorn mail bracer / thorn mail gloves / thorn mail boots / thorn mail sleeves / thorn mail leggings / thorn mail tunic\] · Pleased, Megosh's, Megosh, Rivervales, Thorn, Mail, assembling, components, according, assembled, construct · variable • SummonItem Mail Assembly Kit #17124 |
| event\_trade · 39 | otherwise | return\_items NPC, player, e.trade |

## I05872

**Blinza Toepopal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Blinza_Toepopal.lua)

NPC candidates 19088

**Inputs** · hail / jillin / stew

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "jillin", 550000 |
| event\_timer · 10 | e.timer == "jillin" | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Blinza_Toepopal.lua#L11) \[Jillin\] · Jillin, Hrumph · question |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Blinza_Toepopal.lua#L17) Fool's, Gold, Cards, upstairs, welcome, drinks, down · greeting, trade, conflict · variable |
| event\_say · 18 | e.message:findi("jillin") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Blinza_Toepopal.lua#L19) \[stew\] · Jillin, Deputy, Lowmot, Guardian, Stronghold, Mayor, Gubbin, supposed, courier, hates, ready, cold · request |
| event\_say · 20 | e.message:findi("stew") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Blinza_Toepopal.lua#L21) Lowmot, Deputy, Jillin, Hurry, already, getting, usually, quite, cold • SummonItem Carrot Stew #13959 |
| event\_trade · 29 | Crate of Carrots #13958 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Blinza_Toepopal.lua#L30) \[Jillin\] · Jillin, freshest, carrots, mayor, money, upset · question • GiveCash 1, 0, 0, 0 • Faction Deeppockets #241 1 • Faction Circle of Unseen Hands #223 1 • Faction Merchants of Rivervale #292 -1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Carson McCabe #329 1 • AddEXP 10 |
| event\_trade · 39 | Crate of Fine Carrots #13957 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Blinza_Toepopal.lua#L40) \[Jillin\] · Reebo, Excuse, Hmm, Jillin, excellent, preparing, carrots, payment, perfect · question • GiveCash 10, 0, 0, 0 • Faction Deeppockets #241 5 • Faction Merchants of Rivervale #292 -1 • Faction Carson McCabe #329 1 • Faction Circle of Unseen Hands #223 1 • Faction Coalition of Tradefolk Underground #336 1 • AddEXP 20 |
| event\_trade · 49 | Crate of Rotten Carrots #13971 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Blinza_Toepopal.lua#L50) Reebo, carrots, rotten, trying, mayor, sense · request, question • SummonItem Crate of Rotten Carrots #13972 • Faction Deeppockets #241 -5 • Faction Merchants of Rivervale #292 1 • Faction Carson McCabe #329 -1 • Faction Circle of Unseen Hands #223 -1 • Faction Coalition of Tradefolk Underground #336 -1 • AddEXP 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05873

**Bodbin Gimple** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bodbin_Gimple.lua)

NPC candidates 19074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Sharpened Storm Reaper Machete #19661 + Ruined Thorn Drakeling Scales #19612 | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bodbin_Gimple.lua#L7) drakeling, fashions, polishes, machete, scales • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bodbin_Gimple.lua#L8) Yer, Megosh's, Ranger, Storm, Reapers, trainees, another, suppose, yerself, weapon • Faction Merchants of Rivervale #292 5 • Faction Deeppockets #241 5 • Faction Guardians of the Vale #263 5 • Faction Mayor Gubbin #286 5 • Faction Coalition of TradeFolk III #5015 -5 • AddEXP 10 • SummonItem Storm Reaper Thorn Machete #19687 |
| event\_trade · 16 | Sharpened Storm Reaper Scimitar #19663 + Large Fruit Bat Wing #19616 | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bodbin_Gimple.lua#L17) fashions, polishes, scimitar, blade, fruit • [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bodbin_Gimple.lua#L18) Yer, Hibbs, Druid, Storm, Reapers, trainees, yourself, another, suppose, weapon • Faction Merchants of Rivervale #292 5 • Faction Deeppockets #241 5 • Faction Guardians of the Vale #263 5 • Faction Mayor Gubbin #286 5 • Faction Coalition of TradeFolk III #5015 -5 • AddEXP 10 • SummonItem Storm Reaper Initiate Scimitar #19686 |
| event\_trade · 26 | Sharpened Bravefoot Short Sword #19662 + Large Snake Skin #13060 | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bodbin_Gimple.lua#L27) fashions, polishes, blade, large, snake • [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Bodbin_Gimple.lua#L28) Yer, Kaya's, Paladin, trainees, another, suppose, yerself, weapon • Faction Merchants of Rivervale #292 5 • Faction Deeppockets #241 5 • Faction Guardians of the Vale #263 5 • Faction Mayor Gubbin #286 5 • Faction Coalition of TradeFolk III #5015 -5 • AddEXP 10 • SummonItem Bravefoot Short Sword #19685 |
| event\_trade · 36 | otherwise | return\_items NPC, player, e.trade |

## I05874

**Charlotte Diggs** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Charlotte_Diggs.lua)

NPC candidates 19106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick", random |
| event\_timer · - | — | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Charlotte_Diggs.lua#L7) ground, picks |

## I05875

**Daleen Leafsway** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Daleen_Leafsway.lua)

NPC candidates 19079

**Inputs** · Hail / starving / turnips

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "blurt", 600000 |
| event\_say · 10 | e.message:findi("Hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Daleen_Leafsway.lua#L11) Tagglefoot's, Farm, Karana, vegetables, mystical, blessed, harvest, nothing · greeting · variable |
| event\_say · 12 | player:GetFaction(NPC) \< 5 and e.message:findi("starving") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Daleen_Leafsway.lua#L13) \[turnips\] · Deputy, Eigon, supposed, someone, turnips, forgot, nicely · request |
| event\_say · 14 | player:GetFaction(NPC) \< 5 and e.message:findi("turnips") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Daleen_Leafsway.lua#L15) payment, gives, sorry, keep · gratitude • SummonItem Sack of Turnips #16165 |
| event\_timer · 21 | e.timer == "blurt" | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Daleen_Leafsway.lua#L22) \[starving\] · Dear, starving, believe, forgot, can't |

## I05876

**Dalorio Blistbobble** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua)

NPC candidates 19018

**Inputs** · hail / trade / special recipes / collect the necessary items / ready to get started / I want to make a helm / I want to make a bracer / I want to make armguards / I want to make boots / I want to make greaves / I want to make gauntlets / I want to make a breastplate / small assignments / seek retribution

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L6) \[trade\] · Zonkers, Guardians, Vale, Dalorio, nonetheless, meanwhile, guidance, training, working · variable |
| event\_say · 7 | e.message:findi("trade") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L8) \[special recipes\] · Blacksmithing, blacksmith, collecting, everything, interested, different · variable |
| event\_say · 9 | e.message:findi("special recipes") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L10) \[collect the necessary items\] · Proudfoot, Platemail, apprentice, necessary, perfected, recently, smithing · request · variable |
| event\_say · 11 | e.message:findi("collect the necessary items") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L12) \[ready to get started\] · Warrior, Vale, Proudfoot, Platemail, dangerous, fashioned, necessary, assembly, business · request, question · variable |
| event\_say · 13 | e.message:findi("ready to get started") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L14) \[want / Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Platemail, Inside, Rivervale, Vale, Proudfoot, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, Breastplate, surroundings · variable • SummonItem Dalorio\`s Assembly Kit #17248 |
| event\_say · 16 | e.message:findi("I want to make a helm") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L17) 2, Bricks, Crude, Iron, Ore, 1, Large, Yellowjacket, Tarsus, Ruined, Wolf, Pelt, Jumjum, Juice · request · variable • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 19 | e.message:findi("I want to make a bracer") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L20) Alrighty, 2, Bricks, Crude, Iron, Ore, 1, Thorn, Drakeling, Scale, Fire, Beetle, Eyes, Lettuce · request · variable • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 22 | e.message:findi("I want to make armguards") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L23) Been, Halflings, Round, 3, Bricks, Crude, Iron, Ore, 2, Rat, Whiskers, Mossy, Pelts, 1 · question · variable • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 25 | e.message:findi("I want to make boots") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L26) Fantastic, Proudfoot, Boot, Material, Platemail, Boots, 2, Bricks, Crude, Iron, Ore, Bat, Wings, Water · request • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 28 | e.message:findi("I want to make greaves") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L29) Greaves, Halfling, Warriors, 4, Bricks, Crude, Iron, Ore, 2, Ruined, Mossy, Rat, Pelts, Thick · request • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 31 | e.message:findi("I want to make gauntlets") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L32) 3, Bricks, Crude, Iron, Ore, 1, Thorn, Drakeling, Scale, Large, Fruit, Bat, Fur, Rat · request • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 34 | e.message:findi("I want to make a breastplate") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L35) \[small assignments\] · Proudfoot, Breastplate, Material, 5, Bricks, Crude, Iron, Ore, 1, Giant, Fruit, Bat, Wing, Rib · request, question • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 37 | e.message:findi("small assignments") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L38) \[seek retribution\] · Runnyeye, However, retribution, halfling, homeland, attacks, goblins · directions, conflict · variable |
| event\_say · 39 | e.message:findi("seek retribution") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L40) Runnyeye, Lord, Pickclaw, Rivervale, 4, bloodthirsty, documents, alliance, monsters, obtained · request, directions, gratitude, conflict · variable |
| event\_trade · 46 | War Documents pg1 #22940 + War Documents pg2 #22941 + War Documents pg3 #22942 + War Documents pg4 #22943 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Dalorio_Blistbobble.lua#L47) attempt, attack, meager, knew, stop · conflict · variable • AddEXP 500 • SummonItem Edge of the Proudfoot #22945 |
| event\_trade · 50 | otherwise | return\_items NPC, player, e.trade |

## I05877

**Deputy Alltin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Alltin.lua)

NPC candidates 19119

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Alltin.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05878

**Deputy Antana** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Antana.lua)

NPC candidates 19010

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Antana.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05879

**Deputy Banto** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Banto.lua)

NPC candidates 19008

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Banto.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05880

**Deputy Beedo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Beedo.lua)

NPC candidates 19129

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Beedo.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05881

**Deputy Cheel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Cheel.lua)

NPC candidates 19144

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("nice hat") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Cheel.lua#L4) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · 10 | ? #69970 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Cheel.lua#L11) careful, holding, fool's, though, looks · warning, trade, conflict · variable • SummonItem ? #69967 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05882

**Deputy Chopo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Chopo.lua)

NPC candidates 19004

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Chopo.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05883

**Deputy Deego** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Deego.lua)

NPC candidates 19125

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Deego.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05884

**Deputy Dopkin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Dopkin.lua)

NPC candidates 19073

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Dopkin.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05885

**Deputy Finlip** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Finlip.lua)

NPC candidates 19145

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Finlip.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05886

**Deputy Fozon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Fozon.lua)

NPC candidates 19128

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Fozon.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05887

**Deputy Goltin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Goltin.lua)

NPC candidates 19014

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Goltin.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05888

**Deputy Gozan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Gozan.lua)

NPC candidates 19126

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Gozan.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05889

**Deputy Heepo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Heepo.lua)

NPC candidates 19127

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Heepo.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05890

**Deputy Higley** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Higley.lua)

NPC candidates 19108

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Higley.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05891

**Deputy Higrin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Higrin.lua)

NPC candidates 19013

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Higrin.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05892

**Deputy Hiltop** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Hiltop.lua)

NPC candidates 19136

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Hiltop.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05893

**Deputy Jeggin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Jeggin.lua)

NPC candidates 19123

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Jeggin.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05894

**Deputy Kapop** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Kapop.lua)

NPC candidates 19003

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Kapop.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05895

**Deputy Leeot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Leeot.lua)

NPC candidates 19006

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Leeot.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05896

**Deputy Lowmot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Lowmot.lua)

NPC candidates 19111

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("nice hat") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Lowmot.lua#L7) Rivervale, Militia, symbol, pride, worn · gratitude |
| event\_trade · 14 | Carrot Stew #13959 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Lowmot.lua#L15) Jillin, Helping, Blinza, Quite, Mayor, Gubbin, pleased, indeed, thanks, sorry, woman · gratitude, question • GiveCash math.random(2, 6), math.random(1, 4), 0, 0 • Faction Storm Reapers #355 5 • Faction Mayor Gubbin #286 1 • Faction Merchants of Rivervale #292 1 • Faction Unkempt Druids #324 -1 • AddEXP 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05897

**Deputy Millin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Millin.lua)

NPC candidates 19107

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Millin.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05898

**Deputy Niepo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Niepo.lua)

NPC candidates 19147

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Niepo.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05899

**Deputy Olo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Olo.lua)

NPC candidates 19121

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Olo.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05900

**Deputy Percin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Percin.lua)

NPC candidates 19012

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Percin.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05901

**Deputy Pigon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Pigon.lua)

NPC candidates 19120

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Pigon.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05902

**Deputy Pittin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Pittin.lua)

NPC candidates 19124

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Pittin.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05903

**Deputy Quillto** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Quillto.lua)

NPC candidates 19005

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Quillto.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05904

**Deputy Raynin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Raynin.lua)

NPC candidates 19002

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Raynin.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05905

**Deputy Regno** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Regno.lua)

NPC candidates 19009

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Regno.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05906

**Deputy Rollin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Rollin.lua)

NPC candidates 19007

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Rollin.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05907

**Deputy Sertlin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Sertlin.lua)

NPC candidates 19011

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Sertlin.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05908

**Deputy Shelmy** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Shelmy.lua)

NPC candidates 19109

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Shelmy.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05909

**Deputy Tilo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Tilo.lua)

NPC candidates 19122

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Tilo.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05910

**Deputy Tizzin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Tizzin.lua)

NPC candidates 19146

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Tizzin.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05911

**Deputy Tocat** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Tocat.lua)

NPC candidates 19138

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Tocat.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05912

**Deputy Tonlo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Tonlo.lua)

NPC candidates 19110

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Tonlo.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05913

**Deputy Zopo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Zopo.lua)

NPC candidates 19130

**Inputs** · nice hat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("nice hat") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Deputy_Zopo.lua#L3) Rivervale, Militia, symbol, pride, worn · gratitude · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05914

**Exterminator Sutten** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Exterminator_Sutten.lua)

NPC candidates 19019

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Exterminator_Sutten.lua#L4) Think, promised, whiskers, muffins, rodents, ruining · request, hunt, trade, question · variable |
| event\_trade · 10 | Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Exterminator_Sutten.lua#L11) Nice, Farewell, rodents, better, friend, coins, work • Faction Guardians of the Vale #263 10 • Faction Mayor Gubbin #286 10 • Faction Storm Reapers #355 10 • Faction Merchants of Rivervale #292 10 • Faction Dreadguard Outer #334 -10 • AddEXP 5 • GiveCash 1, 1, 1, 0 |
| event\_trade · 19 | otherwise | return\_items NPC, player, e.trade |

## I05915

**Fiddy Bobick** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Fiddy_Bobick.lua)

NPC candidates 19083

**Inputs** · Hail / marshall lanena sent me \| wickystick sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 9 | e.wp == 6 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Fiddy_Bobick.lua#L10) Wickystick, send · question |
| event\_say · 15 | e.message:findi("Hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Fiddy_Bobick.lua#L16) Ahoy, Fiddy, Bobick, Norrath, North, South, East, West, Prexus, Obviously, greatest, halfling, returned, survived · directions, gratitude, question |
| event\_say · 17 | e.message:findi("marshall lanena sent me") or e.message:findi("wickystick sent me") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Fiddy_Bobick.lua#L18) Wickystick, That's, Piranha, They're, Fiddy, Deputy, chomping, infested, blasted, buggers, finally · request, hunt, question · variable |
| event\_trade · 25 | Piranha Tooth #13870 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Fiddy_Bobick.lua#L26) Whew, They're, Fishslayers, Let's, village, saving, statue, erect, gonna • Faction Merchants of Rivervale #292 5 • Faction Deeppockets #241 5 • Faction Guardians of the Vale #263 5 • Faction Mayor Gubbin #286 5 • Faction Coalition of Tradefolk Underground #336 -5 • GiveCash 0, 8, 1, 0 • AddEXP 15 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05916

**Gaffin Deeppockets** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Gaffin_Deeppockets.lua)

NPC candidates 19070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "lenny", 950000 |
| event\_timer · 6 | e.timer == lenny | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Gaffin_Deeppockets.lua#L7) Lenny, Stanos, Circle, Whatcha, business, calling, markers, problem, reckon · question • signal Lendel\_Deeppockets · 19062, 1 |

## I05917

**Gapeers Johhanis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Gapeers_Johhanis.lua)

NPC candidates 19065

**Inputs** · hail / specimens / owe / special samples / do this for

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Gapeers_Johhanis.lua#L11) \[specimens\] · Gapeers, unfortunate, obviously, specimens, chambers, entering · warning |
| event\_say · 12 | e.message:findi("specimens") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Gapeers_Johhanis.lua#L13) \[owe\] · Gapeers's, accidentally, specimens, beakers, explain, ruining · question |
| event\_say · 14 | e.message:findi("owe") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Gapeers_Johhanis.lua#L15) \[special samples\] · Products, unfortunates, horrendous, drowned, refused, remains · directions · variable |
| event\_say · 16 | e.message:findi("special samples") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Gapeers_Johhanis.lua#L17) \[do this for me\] · Wonderful, You'll, Freeport, desperation, creatures, different, actually, climates · directions, question |
| event\_say · 18 | e.message:findi("do this for") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Gapeers_Johhanis.lua#L19) Although, unfortunate, profession, specimens, goodness, ancient · request, gratitude · variable |
| event\_trade · 24 | Algae Covered Flesh #1736 + Swollen Flesh #1737 + Waterlogged Flesh #1735 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Gapeers_Johhanis.lua#L25) Excellent, acolytes, samples, anklet, cheers, reward · gratitude · variable • SummonItem Acolyte's Anklet #1731 • Faction Priests of Mischief #300 20 • Faction Mayor Gubbin #286 20 • Faction Guardians of the Vale #263 20 • AddMoneyToPP 18, 13, 0, 0, true • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05918

**Hebber Druneny** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hebber_Druneny.lua)

Empty file. No dialogue inferred.

## I05919

**Hendi Mrubble** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hendi_Mrubble.lua)

NPC candidates 19063

**Inputs** · hail / healing / cure disease / cure poison

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hendi_Mrubble.lua#L7) \[need of healing / cure poison / cure disease\] · Church, Mischief, Hendi, Mrubble, resident, disease, healing, welcome, healer · greeting |
| event\_say · 8 | e.message:findi("healing") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hendi_Mrubble.lua#L9) Hmmm, Guardians, Rivervale, donation, piranha, charge, temple, asked |
| event\_say · 10 | e.message:findi("cure disease") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hendi_Mrubble.lua#L11) Eeww, Careful, Hendi, 10, Let's, disinfect, donation, disease, figured, service · warning, trade |
| event\_say · 12 | e.message:findi("cure poison") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hendi_Mrubble.lua#L13) Cure, stingers, poison, bixie, fetch, three · request, question |
| recharge\_squad\_ring · 18 | player:GetFaction(NPC) \< 5 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hendi_Mrubble.lua#L19) Bristlebane, silent, smile, feet, keep · variable • SummonItem Squad Ring #13936 |
| recharge\_squad\_ring · 21 | otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hendi_Mrubble.lua#L22) bless, ring • SummonItem variable item\_id |
| event\_trade · 30 | gold 10 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hendi_Mrubble.lua#L31) Fizzlethorpe, Bristlebane, silent, spirit, frail, smile, swift • CastSpell 213, player.ID |
| event\_trade · 33 | Bixie Stinger #14029 + Bixie Stinger #14029 + Bixie Stinger #14029 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hendi_Mrubble.lua#L34) Fizzlethorpe, Bristlebane, silent, spirit, frail, smile, swift • CastSpell 203, player.ID |
| event\_trade · 36 | Piranha Tooth #13870 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hendi_Mrubble.lua#L37) Fizzlethorpe, Bristlebane, silent, spirit, frail, smile, swift |
| event\_trade · 39 | Squad Ring #13935 | recharge\_squad\_ring recharge\_squad\_ring e, 13935 |
| event\_trade · 41 | Squad Ring #13936 | recharge\_squad\_ring recharge\_squad\_ring e, 13936 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05920

**Hibbs Rootenpaw** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hibbs_Rootenpaw.lua)

NPC candidates 19054

**Inputs** · hail / dangers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18734) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hibbs_Rootenpaw.lua#L11) Halfling, Tagglefoot's, Farmstead, Storm, Reapers, Hibbs, Rootenpaw, Read, important, inventory, training, address, looking · greeting |
| event\_say · 16 | e.message:findi("hail") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hibbs_Rootenpaw.lua#L17) \[dangers dangers\] · Hibbs, Rootenpaw, Master, Druid, Storm, Reapers, Rivervale, hesitate, ventured, dangers, beings, beware · warning, greeting · variable • [L17 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hibbs_Rootenpaw.lua#L17) dangers |
| event\_say · 18 | e.message:findi("dangers") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hibbs_Rootenpaw.lua#L19) Teir, Dal, Dark, Elves, Storm, Reapers, Nektulos, Forest, Dals, Plains, Karana, Gnolls, Closer, Death · directions, conflict |
| event\_trade · 26 | Tattered Note #18734 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hibbs_Rootenpaw.lua#L27) \[trades trades\] · Hibbs, Rootenpaw, Storm, Reapers, Tagglefoot, Rivervale, Karana's, Here's, Reebo, experienced, available, bountiful, instruct, progress · request, directions, greeting · variable • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Hibbs_Rootenpaw.lua#L27) trades • SummonItem Jumjum Sack Tunic\* #13541 • Faction Storm Reapers #355 100 • Faction Mayor Gubbin #286 10 • Faction Merchants of Rivervale #292 15 • Faction Unkempt Druids #324 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05921

**Ilscent Tagglefoot** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Ilscent_Tagglefoot.lua)

NPC candidates 19102

**Inputs** · hail / bind / jumjum juice

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Ilscent_Tagglefoot.lua#L4) \[bind bind\] · Ilscent, bind, glad · greeting · variable • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Ilscent_Tagglefoot.lua#L4) bind |
| event\_say · 5 | e.message:findi("bind") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Ilscent_Tagglefoot.lua#L6) \[jumjum juice jumjum juice\] · Jumjum, promised, planned, chores, myself, taking · question · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Ilscent_Tagglefoot.lua#L6) jumjum, juice |
| event\_say · 7 | e.message:findi("jumjum juice") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Ilscent_Tagglefoot.lua#L8) Xanuusus, Plains, Karana, messengers, foothills, actually, grateful, normally · gratitude • SummonItem Case of Jumjum Juice #13411 |

## I05922

**Jimbledorp Heptybak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua)

NPC candidates 19114

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimbledorp_Heptybak.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05923

**Jimji Bottletoe** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua)

NPC candidates 19042

**Inputs** · bravefoot helm / forge / bravefoot mail bracer / bravefoot gauntlets / bravefoot vambraces / bravefoot greaves / bravefoot breastplate / bravefoot mail boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("bravefoot helm") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L6) \[forge forge\] · Bravefoot, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Wolf, Pelt, Large, Yellowjacket, Tergite, Mail · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L6) forge • SummonItem Crude Helm Mold #19631 |
| event\_say · 8 | e.message:findi("forge") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L9) Tagglefoots, Farm, vegetable, forge, house, stand, main |
| event\_say · 10 | e.message:findi("bravefoot mail bracer") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L11) \[forge forge\] · Bravefoot, Mail, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Wolf, Pelt, Large, Yellowjacket, Sternite · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L11) forge • SummonItem Crude Bracer Mold #19632 |
| event\_say · 13 | e.message:findi("bravefoot gauntlets") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L14) \[forge forge\] · Bravefoot, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Wolf, Pelt, Large, Yellowjacket, Tarsi · variable • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L14) forge • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 16 | e.message:findi("bravefoot vambraces") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L17) \[forge forge\] · Bravefoot, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Wolf, Pelt, Giant, Yellowjacket · variable • [L17 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L17) forge • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 19 | e.message:findi("bravefoot greaves") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L20) \[forge forge\] · Bravefoot, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Wolf, Pelts, Giant, Yellowjacket, Sternites · variable • [L20 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L20) forge • SummonItem Crude Greaves Mold #19636 |
| event\_say · 22 | e.message:findi("bravefoot breastplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L23) \[forge forge\] · Bravefoot, Breastplate, Water, Flask, Crude, Mold, Iron, Medium, Quality, Wolf, Pelt, Giant, Yellowjacket, Thorax · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L23) forge • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 25 | e.message:findi("bravefoot mail boots") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L26) \[forge forge\] · Bravefoot, Mail, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Wolf, Pelts, Giant, Yellowjacket · variable • [L26 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L26) forge • SummonItem Crude Boot Mold #19634 |
| event\_trade · 34 | Letter to Jimji Bottletoe #19628 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L35) \[bravefoot helm bravefoot helm  /  bravefoot mail bracer bravefoot mail bracer  /  bravefoot gauntlets bravefoot gauntlets  /  bravefoot mail boots bravefoot mail boots  /  bravefoot vambraces bravefoot vambraces  /  bravefoot greaves bravefoot greaves  /  bravefoot breastplate bravefoot breastplate\] · Pleased, Kayas, Kaya, Rivervales, Bravefoot, Mail, breastplate, assembling, components, according, assembled · variable • [L35 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L35) bravefoot, helm • [L35 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L35) bravefoot, bracer, mail • [L35 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L35) bravefoot, gauntlets • [L35 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L35) bravefoot, boots, mail • [L35 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L35) bravefoot, vambraces • [L35 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L35) bravefoot, greaves • [L35 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Jimji_Bottletoe.lua#L35) breastplate, bravefoot • SummonItem Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05924

**Kaya Cloudfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua)

NPC candidates 19044

**Inputs** · hail / yes / visitor / evil forces / commoners / next task / Curse of Bloody Kithicor / face the Teir

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18431) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L13) Kaya, Cloudfoot, Guild, Master, Paladins, Storm, Reapers, Read, Rainlord, inventory, training, welcome, begin, bless · greeting · variable |
| event\_say · 19>20 | qglobals\["paladin\_epic"\] == "9" → e.message:findi("hail") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L21) Paladin, Word, Kemik, expecting, traveling, making, prayer, beads · directions, greeting, question |
| event\_say · 19>22 | qglobals\["paladin\_epic"\] == "9" → e.message:findi("yes") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L23) \[visitor\] · halflings, preparing, happened, seasons, special · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L23) visitor |
| event\_say · 19>24 | qglobals\["paladin\_epic"\] == "9" → e.message:findi("visitor") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L25) \[different about it\] · None, continued, different, expecting, anything, journey · request, directions · variable • [L25 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L25) different |
| event\_say · 27>28 | otherwise → e.message:findi("hail") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L29) \[evil forces\] · Kaya, Cloudfoot, Paladin, Storm, Reapers, Qeynos, Knights, Thunder, Karana, Lord, Rivervale, Knight, Karanas, acquaintance · directions · variable |
| event\_say · 27>30 | otherwise → e.message:findi("evil forces") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L31) \[defend the commoners\] · Karanas, Norrath, Rivervale, Teir, Dal, Death, Fist, Orcs, Goblins, Clan, Runnyeye, Pickclaw, Knight, Storm · conflict, question |
| event\_say · 27>32 | otherwise → e.message:findi("commoners") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L33) \[next task\] · First, Seek, Jimji, Bottletoe, Rivervale, Knight, Storm, Reapers, Bravefoot, Armor, acquiring, honorable, outfitted, decision · request, directions, standing · variable • SummonItem Letter to Jimji Bottletoe #19628 |
| event\_say · 27>35 | otherwise → e.message:findi("next task") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L36) \[Curse of Bloody Kithicor / face the Teir'Dal\] · Teir, Dal, Dark, Elves, Neriak, Commonlands, Storm, Reapers, Druids, Nektulos, Forest, Dals, God, Innorruuk · directions, question |
| event\_say · 27>37 | otherwise → e.message:findi("Curse of Bloody Kithicor") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L38) Teir, Dal, Felwithe, Qeynos, Freeport, Kaladim, Kithicor, Woods, Daughter, Innoruuk, Lanys, Vyl, Tunare, Firiona · hunt, conflict |
| event\_say · 27>39 | otherwise → e.message:findi("face the Teir") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L40) Storm, Reapers, Botim, Bonker, Kithicor, Forest, Tagglefoots, Farm, Rivervale, Teir, Dal, Search, Woods, intelligence · request, standing, conflict |
| event\_trade · 48 | Halfling Paladin Note #18431 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L49) \[evil forces\] · Karana, Karana's, Bertoxxulous, Teir, Dal, Hate, Deathfist, Clan, Orcs, adventuring, encroaching, wilderness, destoying, children · request, directions · variable • SummonItem Jumjum Sack Tunic\* #13541 • Faction Storm Reapers #355 100 • Faction Mayor Gubbin #286 10 • Faction Merchants of Rivervale #292 15 • Faction Unkempt Druids #324 -15 • AddEXP 100 |
| event\_trade · 57 | Severed Teir\`Dal Hands #19688 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kaya_Cloudfoot.lua#L58) Dull, Bravefoot, Short, Sword, Tagglefoots, Bodbin, Gimple, sharpening, unfamiliar, finishing, attempts, present · request • SummonItem Dull Bravefoot Short Sword #19625 • Faction Storm Reapers #355 10 • Faction Mayor Gubbin #286 10 • Faction Merchants of Rivervale #292 10 • Faction Unkempt Druids #324 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05925

**Kevlin Diggs** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kevlin_Diggs.lua)

NPC candidates 19049

**Inputs** · hail / mangler

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kevlin_Diggs.lua#L3) Diggses, Rivervale, Kevlin's, Gear, Sonsa, Fromp, halflings, travelers, purchase, supplied, welcome · greeting · variable |
| event\_say · 4 | e.message:findi("mangler") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kevlin_Diggs.lua#L5) Mangler, strangers, shopping, doesn't, hurting, guard · hunt, standing, question |
| event\_signal · - | — | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kevlin_Diggs.lua#L10) \[Mangler Mangler\] · Settle, Mangler, table, down, stay, told · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kevlin_Diggs.lua#L10) Mangler |

## I05926

**Kizzie Mintopp** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kizzie_Mintopp.lua)

NPC candidates 19066

**Inputs** · hail / temple of life / problem / honeycombs / make / honey jum

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kizzie_Mintopp.lua#L12) chatterbox, friends, living, gotta, herbs · trade |
| event\_say · 13 | e.message:findi("temple of life") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kizzie_Mintopp.lua#L14) \[honey jum honey jum  /  problem problem\] · Kizzie's, problem, always, honey, next, sent · variable • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kizzie_Mintopp.lua#L14) honey • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kizzie_Mintopp.lua#L14) problem |
| event\_say · 15 | e.message:findi("problem") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kizzie_Mintopp.lua#L16) \[Honeycombs Honeycombs\] · Joogl, Honeybugger, Honeycombs, Honey, Jum, Rivervale, collects, outside, usually, burrow, knows · variable • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kizzie_Mintopp.lua#L16) Honeycombs |
| event\_say · 17 | e.message:findi("honeycombs") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kizzie_Mintopp.lua#L18) Kizzie, Joogl, Honeybugger, Misty, Thicket, hire, knew, talk |
| event\_say · 19 | e.message:findi("make") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kizzie_Mintopp.lua#L20) Kizzie, Honey, honeycombs, valuable, raised, thirty, coins · request, trade |
| event\_say · 21 | e.message:findi("honey jum") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kizzie_Mintopp.lua#L22) \[make make\] · Kizzie, honeycombs, component, crunchies, batwing, combine · question · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kizzie_Mintopp.lua#L22) See source |
| event\_trade · 29 | Honeycomb #13953 + Honeycomb #13953 + Honeycomb #13953 + gold 30 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Kizzie_Mintopp.lua#L30) Bye, waiting, buster, batch, bixie, honey • SummonItem Honey Jum #13952 • Faction Merchants of Rivervale #292 1 • Faction Deeppockets #241 1 • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Coalition of Tradefolk Underground #336 -1 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05927

**Laryen Lycanthrope** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Laryen_Lycanthrope.lua)

Empty file. No dialogue inferred.

## I05928

**Lendel Deeppockets** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Lendel_Deeppockets.lua)

NPC candidates 19062

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18732) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Lendel_Deeppockets.lua#L11) Fool's, Gold, Rivervale, Halfling, What's, Rogue, Lendel, Read, inventory, loitering, bearings, relaxing, training · request, trade, conflict, question |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Lendel_Deeppockets.lua#L19) Its, Allow, Lendel, Deeppockets, Assassin, Rivervale, introduce, master, myself, meet, nice · variable |
| event\_trade · 26 | Tattered Note #18732 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Lendel_Deeppockets.lua#L27) \[new dishwasher\] · Denry, Hrrmf, Maybe, Toelia, Yeah, professional, diddlepicks, dishwasher, crotchety, remember · directions, conflict, question • SummonItem Old Brown Vest\* #13539 • Faction Deeppockets #241 100 • Faction Circle of Unseen Hands #223 5 • Faction Merchants of Rivervale #292 -5 • Faction Coalition of Tradefolk Underground #336 5 • Faction Carson McCabe #329 5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Lendel_Deeppockets.lua#L42) Hanns, Stanos, shoulder, somebody, looking, making, dance · directions |

## I05929

**Mangler** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Mangler.lua)

NPC candidates 19115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "mangler", 720000 |
| event\_timer · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Mangler.lua#L6) Bark, Hoooooowwwwwwl |
| event\_timer · - | — | signal Kevlin\_Diggs · 19049, 1 |

## I05930

**Marshal Anrey** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Anrey.lua)

NPC candidates 19055

**Inputs** · hail / visitor / petitioning / leatherfoot raider / from rivervale \| from

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Anrey.lua#L12) \[petitioning / visitor\] · Stand, petitioning, toe-wrestle, attention, grandma, visitor · question |
| event\_say · 13 | e.message:findi("visitor") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Anrey.lua#L14) \[Leatherfoot Raiders\] · Forgive, Allow, Marshal, Anrey, Leadladle, Leatherfoot, Raiders, commander, hollering, introduce, didn't, myself · question |
| event\_say · 15 | e.message:findi("petitioning") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Anrey.lua#L16) \[Leatherfoot Raider / from\] · Leatherfoot, Raider, You're, joke, kind, mess · question |
| event\_say · 17 | e.message:findi("leatherfoot raider") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Anrey.lua#L18) Leatherfoot, Raiders, Guardians, Vale, outsider, command, visitor, elite, force |
| event\_say · 19 | e.message:findi("from rivervale") or e.message:lower() == "from" | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Anrey.lua#L20) Rivervale, Leatherfoot, Raider, alligator, anything, halfling, grizzly, return · request, directions, question |
| event\_trade · 27 | Polar Bear Skin #13761 + Thick Grizzly Bear Skin #13756 + Shark Skin #13075 + Alligator Skin #13749 |  |
| event\_trade · 27>28 | Polar Bear Skin #13761 + Thick Grizzly Bear Skin #13756 + Shark Skin #13075 + Alligator Skin #13749 → guardians\_amiable\_or\_better(e) | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Anrey.lua#L29) Leatherfoot, Raiders, Skullcap, Dirk, Neriak, Dragoon, petitioners, challenge, receive, stepped, warrior · request • SummonItem Leatherfoot Skullcap #13941 • AddEXP 1000 • GiveCash 8, 1, 0, 0 • Faction Guardians of the Vale #263 25 • Faction Mayor Gubbin #286 3 • Faction Storm Reapers #355 2 • Faction Dreadguard Outer #334 -3 |
| event\_trade · 27>38 | Polar Bear Skin #13761 + Thick Grizzly Bear Skin #13756 + Shark Skin #13075 + Alligator Skin #13749 → otherwise | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Anrey.lua#L39) Guardians, Vale, Leatherfoot, Raiders, petition, earned, trust · gratitude, standing • SummonItem Polar Bear Skin #13761 • SummonItem Thick Grizzly Bear Skin #13756 • SummonItem Shark Skin #13075 • SummonItem Alligator Skin #13749 |
| event\_trade · 45 | Leatherfoot Skullcap #13941 + Dragoon Dirk #13942 |  |
| event\_trade · 45>46 | Leatherfoot Skullcap #13941 + Dragoon Dirk #13942 → guardians\_amiable\_or\_better(e) | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Anrey.lua#L47) Congratulations, Leatherfoot, Raiders, Wear, Remember, brotherhood, prevail', skullcap, welcome, deputy · gratitude, greeting • SummonItem Leatherfoot Raider Skullcap #12259 • AddEXP 5000 • GiveCash 7, 3, 2, 1 • Faction Guardians of the Vale #263 50 • Faction Mayor Gubbin #286 7 • Faction Storm Reapers #355 5 • Faction Merchants of Rivervale #292 7 • Faction Dreadguard Outer #334 -7 |
| event\_trade · 45>57 | Leatherfoot Skullcap #13941 + Dragoon Dirk #13942 → otherwise | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Anrey.lua#L58) Guardians, Vale, Leatherfoot, Raider, become, earned, trust · gratitude, standing • SummonItem Leatherfoot Skullcap #13941 • SummonItem Dragoon Dirk #13942 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05931

**Marshal Ghobber** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Ghobber.lua)

NPC candidates 19056

**Inputs** · hail / new to the squad / new to the squad \| one with the wall / one with the wall / new threat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Ghobber.lua#L6) \[new to the squad\] · Allow, Marshal, Ghobber, Truppack, Wall, Patrol, introduce, myself, squad · greeting, question |
| event\_say · 7 | e.message:findi("new to the squad") and fac \> 5 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Ghobber.lua#L8) Guardian, Stronghold, Consider, Vale, information, sharpness, deputies, yourself, command · request, question |
| event\_say · 9 | e.message:findi("new to the squad") and fac \< 5 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Ghobber.lua#L10) \[new threat\] · Wall, Patrol, United, Report, Deputy, Budo, Serilis, Misty, Thicket, reporting, suffering, deputies, strength, require · directions, greeting |
| event\_say · 11 | (e.message:findi("new to the squad") and fac == 5) or (e.message:findi("one with the wall") and fac \> 1 and fac \< 6) | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Ghobber.lua#L12) Guardians, Vale, Continue, standing, speak, work |
| event\_say · 13 | e.message:findi("one with the wall") and fac == 1 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Ghobber.lua#L14) Deputy, Wall, Division, Wear, Hendi, Mrubble, Clerics, Mischief, healing, welcome, member, elite, pride · greeting · variable • SummonItem Squad Ring #13936 • Faction Guardians of the Vale #263 -500 |
| event\_say · 17 | e.message:findi("new threat") and fac \< 5 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Ghobber.lua#L18) Wall, Serilis, Clan, Runnyeye, immediately, inspection, themselves, attempted, community · request, directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05932

**Marshal Lanena** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Lanena.lua)

NPC candidates 19057

**Inputs** · hail / new deputy / outsider / small problem / rantho rapier

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Lanena.lua#L6) \[new deputy / outsider\] · Lanena, Wickystick, Vale, Guardians, concerns, outsider, troubles, brewing, concern · greeting, question · variable |
| event\_say · 7 | e.message:findi("new deputy") and fac \< 5 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Lanena.lua#L8) \[small problem\] · Guardians, Being, obligated, presently, problem, battle, hollow |
| event\_say · 9 | e.message:findi("new deputy") and fac == 5 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Lanena.lua#L10) Guardians, Vale, Continue, standing, speak, work |
| event\_say · 11 | e.message:findi("outsider") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Lanena.lua#L12) restricted, outsiders, leave, place · gratitude, standing |
| event\_say · 13 | e.message:findi("small problem") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Lanena.lua#L14) Fiddy, Bobick, Bobick's, assistance, petitioned, addition, deputies, marshals · request |
| event\_say · 15 | e.message:findi("rantho rapier") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Lanena.lua#L16) \[new deputy\] · Rantho, Rapier, Goobler, blacksmith, formidable, deputies, designed, two-hand |
| event\_trade · 23 | Piranha Tooth #13870 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Lanena.lua#L24) \[Rantho Rapier\] · Piranha, Collect, Don't, Rantho, Rapier, downstream, thinking, examine, problem, beasts · request, gratitude, question • SummonItem Piranha Bag #17968 • Faction Guardians of the Vale #263 10 • Faction Mayor Gubbin #286 10 • Faction Storm Reapers #355 10 • Faction Merchants of Rivervale #292 10 • Faction Dreadguard Outer #334 -10 • AddEXP 200 • GiveCash 0, 1, 0, 0 |
| event\_trade · 34 | Bag of Piranha Teeth #12155 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Marshal_Lanena.lua#L35) Fine, determine, continue, source, study, seek · directions • SummonItem Rantho Rapier #5423 • Faction Guardians of the Vale #263 15 • Faction Mayor Gubbin #286 15 • Faction Storm Reapers #355 15 • Faction Merchants of Rivervale #292 15 • Faction Dreadguard Outer #334 -20 • AddEXP 200 • GiveCash 0, 1, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05933

**Mayor Gubbin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Mayor_Gubbin.lua)

NPC candidates 19104

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Mayor_Gubbin.lua#L5) Rivervale, prosperity, talents, welcome, assist, hollow · greeting · variable |

## I05934

**Megosh Thistlethorn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Megosh_Thistlethorn.lua)

NPC candidates 19045

**Inputs** · hail / evil forces / stop the desecration / next task / forge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18432) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Megosh_Thistlethorn.lua#L13) Halfling, Tagglefoot's, Farmstead, Megosh, Thistlethorn, Storm, Reapers, Read, fragrance, important, inventory, wonderful, fragrent · greeting |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Megosh_Thistlethorn.lua#L19) \[evil forces\] · Megosh, Thistlethorn, Ranger, Storm, Reapers, Rivervale, Surefall, Glade, Karana, Lord, Norrath, half-elven, interested, destroyed · directions, greeting · variable |
| event\_say · 20 | e.message:findi("evil forces") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Megosh_Thistlethorn.lua#L21) \[stop the desecration\] · Currently, Death, Fist, Clan, Orcs, Misty, Thicket, Storm, Reapers, bloodthirsty, slaughtering, commonlands, desecration, stockpiling · conflict |
| event\_say · 22 | e.message:findi("stop the desecration") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Megosh_Thistlethorn.lua#L23) \[next task\] · First, Death, Fists, Seek, Bipdo, Hargin, Rivervale, Thorn, Mail, Armor, outfitted, instruct, yourself, further · request, directions, conflict • SummonItem Letter to Bipdo Hargin #19627 |
| event\_say · 25 | e.message:findi("next task") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Megosh_Thistlethorn.lua#L26) Orcs, Clan, Death, Fist, Misty, Thicket, Wall, Cetelt, Hunt, Orc, Lumberjack, Axes, Machetes, protection · request, hunt, directions, conflict |
| event\_say · 27 | e.message:findi("forge") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Megosh_Thistlethorn.lua#L28) Didn't, Smithy, Bodbin, sharpening, usually, stones, supply, check · question · variable |
| event\_trade · 35 | Halfling Ranger Note #18432 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Megosh_Thistlethorn.lua#L36) \[evil forces\] · Storm, Reapers, Rivervale, Gods, Bertoxxulous, Innoruuk, Norrath, Orcs, Clan, Deathfist, Karanas, corrupting, destroying, dangerous · request, directions, greeting · variable • SummonItem Jumjum Sack Tunic\* #13541 • Faction Storm Reapers #355 100 • Faction Mayor Gubbin #286 10 • Faction Merchants of Rivervale #292 15 • Faction Unkempt Druids #324 -15 • AddEXP 100 |
| event\_trade · 44 | Orc Lumberjack Axe #19622 + Orc Lumberjack Axe #19622 + Orc Lumberjack Machete #19623 + Orc Lumberjack Machete #19623 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Megosh_Thistlethorn.lua#L45) \[forge\] · Excellent, Storm, Reaper, Dull, Machete, Bodbin, Gimple, sharpening, unfamiliar, drakeling, finishing, sharpened · request · variable • SummonItem Dull Storm Reaper Machete #19624 • Faction Storm Reapers #355 5 • Faction Mayor Gubbin #286 5 • Faction Merchants of Rivervale #292 5 • Faction Unkempt Druids #324 -5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05935

**Nillipuss** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Nillipuss.lua)

NPC candidates 19015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "nilly", math.random(750000) |
| event\_timer · 8 | random\_say == 1 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Nillipuss.lua#L9) Nillipuss, Stealing, Think, Let's, always, faster, jumjum, catch, game · question |
| event\_timer · 10 | otherwise | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Nillipuss.lua#L11) found, i've, used · directions |
| event\_timer · - | — | set\_timer "nilly", math.random(750000) |

## I05947

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/player.lua#L7) Jimbledorp, Heptybak, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I05936

**Reebo Leafsway** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua)

NPC candidates 19052

**Inputs** · hail / karana \| trail / crops / trail to karana's wisdom / nillipuss / lesson / shakey / head / research

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L9) \[Karana / trail to Karana's wisdom / crops\] · Reebo, Leafsway, Druid, Karana, Karana's, salutations, helping, started, tending, charge · greeting · variable |
| event\_say · 10 | e.message:findi("karana") and not e.message:findi("trail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L11) \[crops\] · Karana, Rainkeeper, followers, children, protects, calling, healthy |
| event\_say · 12 | e.message:findi("crops") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L13) Norrath, Jumjum, Stalk, mystical, carrots, lettuce, support, mostly |
| event\_say · 14 | e.message:findi("trail to karana's wisdom") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L15) First, Karana's, Karana, Common, Time, Blinza, Toepopal, Fool's, Gold, Mayor, Gubbin's, Rainkeeper, provides, carrots · request, trade, conflict • SummonItem Crate of Rotten Carrots #13971 |
| event\_say · 17 | e.message:findi("nillipuss") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L18) \[lesson\] · Nillipuss, certainly, stealing, brownie, painful, someone · question |
| event\_say · 19 | e.message:findi("lesson") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L20) appreciate, jumjum, return, taught, needs · request, directions, gratitude |
| event\_say · 21 | e.message:findi("shakey") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L22) \[stuffing / head\] · Shakey, Losing, protector, stuffing, cracked, getting, friend |
| event\_say · 23 | e.message:findi("head") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L24) \[research\] · Shakey, difficult, scarecrow, attempts, research, replace · request, question |
| event\_say · 25 | e.message:findi("research") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L26) Shakey's, Erudites, Start, Erudin, necromancer, scarecrow's, instilling, scarecrows, detailing |
| event\_trade · 33 | Crate of Rotten Carrots #13971 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L34) Karana, Trust, Blinza, Hurry, expecting, instincts, obedience, donation, deities · request, standing • SummonItem Crate of Fine Carrots #13957 • AddEXP 5 |
| event\_trade · 38 | Crate of Rotten Carrots #13972 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L39) Because, Use, Karana, Learn, Blinza, adventure, apologize, donation, benefit, blessed · standing, conflict, question • SummonItem Crate of Carrots #13958 |
| event\_trade · 42 | Jumjum Stalk #13974 + Jumjum Stalk #13974 + Jumjum Stalk #13974 + Jumjum Stalk #13974 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L43) Excellent, Nillipuss, Stormreapers, Rivervale, appreciation, gratitude, accept, taught, learn • SummonItem pool Anti-Poison Amulet #10308 \| Arrow of Contagion #8303 \| Arrow of Frost #8304 \| Compass #12000 \| Earring of Disease Reflection #10302 \| Earring of Fire Reflection #10303 \| Earring of Frost Reflection #10304 \| Earring of Magic Reflection #10305 \| Earring of Poison Reflection #10306 \| Eye of Disvan #10309 \| Pierce's P • Faction Storm Reapers #355 10 • Faction Mayor Gubbin #286 10 • Faction Merchants of Rivervale #292 10 • Faction Unkempt Druids #324 -10 • AddEXP 27440 • GiveCash 0, 15, 0, 0 |
| event\_trade · 52 | Jumjum Stalk #13974 + Jumjum Stalk #13974 + Jumjum Stalk #13974 or Jumjum Stalk #13974 + Jumjum Stalk #13974 or Jumjum Stalk #13974 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L53) Nillipuss, another, jumjum, lesson, stolen, taught · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 59 | e.wp == 12 or e.wp == 33 or e.wp == 51 or e.wp == 73 or e.wp == 96 or e.wp == 120 | [L60 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L60) halfling, whistles, happy, tune |
| event\_signal · - | — | [L65 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Reebo_Leafsway.lua#L65) \[Shakey\] · Poor, Shakey, shakes, isn't, sadly, head, used |

## I05937

**Rellix** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Rellix.lua)

NPC candidates 19117

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Rellix.lua#L8) stinking, dishes, dirty, place |
| event\_trade · 15 | ? #55523 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Rellix.lua#L16) Chef, Chowderly, Hope, Rellix, haven't, dishes, happen, heard, reads · question • SummonItem ? #55524 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05938

**Rueppy Kutpurse** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Rueppy_Kutpurse.lua)

NPC candidates 19060

**Inputs** · hail / drink / blackburrow stout / smuggle / job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Rueppy_Kutpurse.lua#L5) \[drink\] · Rueppy's, drink, talk · greeting, trade, question · variable |
| event\_say · 6 | e.message:findi("drink") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Rueppy_Kutpurse.lua#L7) sounds, short, beer · question |
| event\_say · 8 | e.message:findi("blackburrow stout") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Rueppy_Kutpurse.lua#L9) \[smuggle\] · Blackburrow, Stout, Sabertooths, Rivervale, smuggle, special, brewed, course, gnolls |
| event\_say · 10 | e.message:findi("smuggle") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Rueppy_Kutpurse.lua#L11) Job, Wall, Gunrich, Payment, Dark, Meet, interested, anything, bringing, business, skittish · directions, question |
| event\_say · 12 | e.message:findi("job") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Rueppy_Kutpurse.lua#L13) Job, Wall, Gunrich, Payment, Dark, Meet, interested, anything, bringing, business, skittish · directions, question |
| event\_trade · 20 | Short Beer #13032 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Rueppy_Kutpurse.lua#L21) \[Blackburrow Stout\] · Blackburrow, Stout · gratitude, question |
| event\_trade · 22 | Case of Blackburrow Stout #13131 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Rueppy_Kutpurse.lua#L23) Heh, deputies, yourself, thought, drink, mean · trade • AddEXP 5000 • GiveCash 4, 4, 0, 0 • Faction Deeppockets #241 5 • Faction Circle of Unseen Hands #223 5 • Faction Merchants of Rivervale #292 -5 • Faction Coalition of Tradefolk Underground #336 5 • Faction Carson McCabe #329 5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05939

**Shakey Scarecrow** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Shakey_Scarecrow.lua)

NPC candidates 19046

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Shakey_Scarecrow.lua#L10) acknowledgment, rustles, looks • signal Reebo\_Leafsway · 19052, 0 |
| event\_trade · 18 | Sack of Writhing Hay #14321 | SummonItem pool Wee Harvester #13980 \| Wee Harvester #13980 \| Belt of the River #14031 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05940

**Sheriff Roglio** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Sheriff_Roglio.lua)

NPC candidates 19058

**Inputs** · hail / danger

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18733) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Sheriff_Roglio.lua#L11) Mayor, Gubbin, Sheriff, Roglio, Looks, Read, surroundings, inventory, interior, standing, training · greeting |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Sheriff_Roglio.lua#L17) \[danger\] · Stand, Sheriff, Rivervale, Guardians, Vale, speaking, warriors, whenever, command, protect · warning, greeting, standing · variable |
| event\_say · 18 | e.message:findi("danger") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Sheriff_Roglio.lua#L19) Clan, Runnyeye, exterminating, community, necklaces, goblins, scaling · request, gratitude, warning, question |
| event\_trade · 26 | Recruitment Summons #18733 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Sheriff_Roglio.lua#L27) Guardians, Vale, Roglio, Bruth, Here's, Start, Dalario, Blistbobble, developing, gathering, training, hunting, welcome · greeting, standing • SummonItem Old Tan Tunic\* #13540 • Faction Guardians of the Vale #263 100 • Faction Mayor Gubbin #286 15 • Faction Storm Reapers #355 10 • Faction Merchants of Rivervale #292 15 • Faction Dreadguard Outer #334 -15 • AddEXP 100 |
| event\_trade · 36 | Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 |  |
| event\_trade · 36>37 | Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 → player:GetFaction(NPC) \> 4 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Sheriff_Roglio.lua#L38) deputy, halls, leave · standing • SummonItem Runnyeye Warbeads #13931 • SummonItem Runnyeye Warbeads #13931 • SummonItem Runnyeye Warbeads #13931 • SummonItem Runnyeye Warbeads #13931 |
| event\_trade · 36>43 | Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 → otherwise | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Sheriff_Roglio.lua#L44) Deputy, Eat, countryside, tonight, goblin, threat, wages · variable • SummonItem Bixie Berry Buns #13023 • SummonItem Tagglefoot Tingle Drink #13024 • Faction Guardians of the Vale #263 1 • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Dreadguard Outer #334 -1 • AddEXP 6400 • GiveCash 0, 8, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05941

**Silna Songsmith** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Silna_Songsmith.lua)

NPC candidates 19113

**Inputs** · hail / mail \| deliver \| interested \| freeport / interested / deliver \| freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Silna_Songsmith.lua#L12) \[interested interested  /  mail mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Silna_Songsmith.lua#L12) interested • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Silna_Songsmith.lua#L12) mail |
| event\_say · 13 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("freeport") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Silna_Songsmith.lua#L14) \[interested interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question · variable • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Silna_Songsmith.lua#L14) interested |
| event\_say · 15 | e.message:findi("interested") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Silna_Songsmith.lua#L16) \[deliver deliver  /  Freeport Freeport\] · Freeport, messages, deliver, needs, mail · request, directions, question · variable • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Silna_Songsmith.lua#L16) deliver · request • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Silna_Songsmith.lua#L16) Freeport |
| event\_say · 17 | e.message:findi("deliver") or e.message:findi("freeport") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Silna_Songsmith.lua#L18) Ton, Twostring, compensate, trouble, guild, pouch, bard · request, directions • SummonItem Pouch of Mail (Freeport) #18164 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05942

**Soulbinder Hoggle Grubbytoe** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Soulbinder_Hoggle_Grubbytoe.lua)

NPC candidates 19032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05943

**Teelie Meegles** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Teelie_Meegles.lua)

NPC candidates 19031

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Teelie_Meegles.lua#L3) Rivervale, Voice, newspaper, halfling, local, needs, it's · greeting, trade · variable |

## I05944

**Thekela Meepup** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua)

NPC candidates 19064

**Inputs** · hail / cleric / begin my training / ready to receive my magical mail assembly kit / helm / bracer / boot / armguard / greave / gauntlet / breastplate / special task / research annal / seek out my annal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L6) \[Cleric\] · Thekela, Meepup, Clerics, Rivervale, Bristlebane, Cleric, furryfooted, complete, pleasure, training, highest · request · variable |
| event\_say · 7 | e.message:findi("cleric") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L8) \[begin your training\] · Templar, referred, training, suppose, though, ahead · question · variable |
| event\_say · 9 | e.message:findi("begin my training") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L10) \[ready to receive your Magical Mail Assembly Kit\] · Excellent, Vale, Magical, Mail, Assembly, Kit, instructions, surrounding, collecting, adventure, necessary · request, question |
| event\_say · 11 | e.message:findi("ready to receive my magical mail assembly kit") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L12) \[want / Helms / Bracers / Boots / Armguards / Greaves / Gauntlets / Breastplates\] · Platemail, Stoutdeacon, Different, Crude, Iron, Ore, Helms, Bracers, Boots, Armguards, Greaves, Gauntlets, Breastplates, combinations · request · variable • SummonItem Magical Mail Assembly Kit #17249 |
| event\_say · 14 | e.message:findi("helm") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L15) Helm, Stoutdeacon, 2, Bricks, Crude, Iron, Ore, 1, Low, Quality, Wolf, Skin, Chunk, Meat · request • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 17 | e.message:findi("bracer") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L18) Misty, Thicket, 2, Bricks, Crude, Iron, Ore, 1, Bixie, Stinger, Runnyeye, Warbeads, Turnip, Bracer · request • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 20 | e.message:findi("boot") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L21) Bristlebane, However, 2, Bricks, Crude, Iron, Ore, Dark, Elf, Skins, Bixie, Wings, 1, Rat · variable • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 23 | e.message:findi("armguard") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L24) Armguards, 3, Bricks, Crude, Iron, Ore, 1, Giant, Wood, Spider, Hairs, 2, Thorn, Drakeling · request · variable • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 26 | e.message:findi("greave") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L27) Although, 4, Bricks, Crude, Iron, Ore, 2, Large, Yellowjacket, Tergites, Deathfist, Slashed, Belt, 1 · request · variable • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 29 | e.message:findi("gauntlet") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L30) 3, Bricks, Crude, Iron, Ore, 1, Dark, Elf, Skin, 2, Bone, Chips, Vegetables, Kit · request • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 32 | e.message:findi("breastplate") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L33) \[special task\] · Seek, 5, Bricks, Crude, Iron, Ore, 1, Deathfist, Slashed, Belt, Giant, Yellowjacket, Sternites, 2 · directions · variable • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 35 | e.message:findi("special task") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L36) \[research annals\] · Bristlebane, Going, Muddite, Gorge, King, Xorbb, completed, necessary, research, yourself, forward · request, standing |
| event\_say · 37 | e.message:findi("research annal") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L38) \[seek out my annals\] · King, Tearis, Thex, Felwithe, contained, entrusted, important, knowledge, presented · directions, question |
| event\_say · 39 | e.message:findi("seek out my annal") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Thekela_Meepup.lua#L40) Beholder, Gorge, King, Xorbb, Muddite, Recordkeeper, 3, Pristine, Stingers, otherwise, received, remember, collect, special · request, hunt, directions · variable |
| event\_trade · 47 | Damaged Annals #22668 + Pristine Stinger #22696 + Pristine Stinger #22696 + Pristine Stinger #22696 | SummonItem Mace of the Stoutdeacon #22697 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05945

**Toelia Snuckery** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Toelia_Snuckery.lua)

NPC candidates 19059

**Inputs** · hail / new dishwasher / chomper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Toelia_Snuckery.lua#L7) friendly-friendly, listen, really, move · question · variable |
| event\_say · 8 | e.message:findi("new dishwasher") and fac == 5 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Toelia_Snuckery.lua#L9) dedication, discuss, matters, cause, prove |
| event\_say · 10 | e.message:findi("new dishwasher") and fac \< 5 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Toelia_Snuckery.lua#L11) \[Chomper\] · Dishwasher, Deputy, Chomper, merchandise, employees, currents, purchase, ditched · request, conflict, question |
| event\_say · 12 | e.message:findi("chomper") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Toelia_Snuckery.lua#L13) Chomper, bigger, little, normal, looks, fish |
| event\_trade · 20 | Torn Old Pouch #13785 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Toelia_Snuckery.lua#L21) \[Chomper\] · Ruby, Chomper, swallowed, empty, pouch, mean · request, question • Faction Deeppockets #241 5 • Faction Circle of Unseen Hands #223 5 • Faction Merchants of Rivervale #292 -5 • Faction Coalition of Tradefolk Underground #336 5 • Faction Carson McCabe #329 5 • AddEXP 500 • GiveCash 4, 0, 0, 0 |
| event\_trade · 30 | Large Ruby #13786 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Toelia_Snuckery.lua#L31) Heh, Poor, Chomper, priceless, worthless, brought, proved, found • Faction Deeppockets #241 10 • Faction Circle of Unseen Hands #223 10 • Faction Merchants of Rivervale #292 -10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Carson McCabe #329 10 • AddEXP 1000 • GiveCash 4, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05946

**Uner Gnarltrunk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Uner_Gnarltrunk.lua)

NPC candidates 19053

**Inputs** · hail / deputy tagil

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Uner_Gnarltrunk.lua#L11) \[Deputy Tagil Deputy Tagil\] · Nothing, Deputy, Tagil, frustrating, careless, stepping, reminds, stomped · greeting · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Uner_Gnarltrunk.lua#L11) Deputy, Tagil |
| event\_say · 12 | e.message:findi("deputy tagil") and storm\_reapers\_amiable\_or\_better(e) | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Uner_Gnarltrunk.lua#L13) Deputy, Tagil, Nillipuss, Jumjum, friendly, halfling, promised, reminder, trampled · request • SummonItem Note #18013 |
| event\_trade · 21 | storm\_reapers\_amiable\_or\_better(e) and Deputy Tagil's Payment #13240 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/rivervale/Uner_Gnarltrunk.lua#L22) Deputy, Tagil, forgotten, halfling, payment, really, simply · request • SummonItem pool Carrot #13977 \| Fishing Pole #13100 \| Potion of Wisdom #14014 \| Pine Needles #13083 • Faction Storm Reapers #355 1 • Faction Mayor Gubbin #286 1 • Faction Merchants of Rivervale #292 1 • Faction Unkempt Druids #324 -1 • AddEXP 100 • GiveCash 12, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

