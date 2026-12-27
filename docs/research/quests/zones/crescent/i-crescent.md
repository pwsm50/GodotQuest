# crescent · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a grove hare](#i01060) · [a grove snake](#i01061) · [Anarynn](#i01013) · [Aragol Gloomflow](#i01014) · [Artisan Irisi](#i01030) · [Atathus the Red Lord](#i01015) · [Balcoth](#i01031) · [Blacktalon Teel-qa](#i01032) · [Bloodreaver Riza-farr](#i01033) · [Bogar](#i01034) · [Clawstriker Yusi-ru](#i01035) · [Commander Menaulus](#i01036) · [Council Aide Mystrana](#i01016) · [Councilmember Heshyrr](#i01037) · [Councilmember Ithakis](#i01038) · [Councilmember Lizzrel](#i01039) · [Councilmember Myjinn](#i01040) · [Councilmember Reakash](#i01041) · [Councilmember Vakk-dra](#i01042) · [Disgruntled Boawb](#i01017) · [Draton-ra, Master of the Void](#i01018) · [Dreamseeker Ellowind](#i01043) · [Emissary Tinnvin](#i01019) · [Enot](#i01044) · [Firetongue Ethantis](#i01045) · [Guard Captain Minka](#i01020) · [Initiate Dakkan](#i01021) · [Innkeeper Fathus](#i01022) · [Jinkin](#i01023) · [Keikolin the Enlightened](#i01024) · [Lavacaller Aenda](#i01046) · [Leafchaser Leilu](#i01047) · [Librarian Hemfar](#i01025) · [Library Assistant Ginae](#i01048) · [Loren](#i01026) · [Moonreader Ewera](#i01049) · [Mysaphar, Seeker of All](#i01027) · [Osh-vir the Windspirit](#i01028) · [player](#i01062) · [Pridewing Veshdule](#i01050) · [Priestess Aelea](#i01051) · [Ragefury Qenushi](#i01052) · [Realnyna](#i01053) · [Savageclaw Uluanes](#i01054) · [Scalesinger Veshma](#i01055) · [Silverwing Elushar](#i01056) · [Spiritwatcher Ahnkaul](#i01057) · [Venesh the Greenblood](#i01029) · [Vladnelg Galvern](#i01058) · [Whisperwalk Maroline](#i01059)

## I01060

**a grove hare** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/a_grove_hare.lua)

NPC candidates 394197

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "roam", random |

## I01061

**a grove snake** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/a_grove_snake.lua)

NPC candidates 394182

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "roam", random |

## I01013

**Anarynn** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Anarynn.lua)

Empty file. No dialogue inferred.

## I01014

**Aragol Gloomflow** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Aragol_Gloomflow.lua)

Empty file. No dialogue inferred.

## I01030

**Artisan Irisi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Artisan_Irisi.lua)

NPC candidates 394072

**Inputs** · hail / interested / basic / symbols / book

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Artisan_Irisi.lua#L11) \[interested\] · Artisan, Irisi, specifically, interested, culture, worried, moment · question |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("interested") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Artisan_Irisi.lua#L13) \[books / basic / symbols\] · Artisan, Irisi, different, efficacy, patterns, augment, started |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("basic") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Artisan_Irisi.lua#L15) \[book\] · Artisan, Irisi, Crescent, Reach, supplement, fingertip, denizens, patterns, prepared · request, question |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("symbols") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Artisan_Irisi.lua#L17) \[book\] · Artisan, Irisi, Though, During, consistency, impressions, inspiration, impression, reinforce · request, directions |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("book") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Artisan_Irisi.lua#L19) Artisan, Irisi, experience, complete, offered, attain, chance |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Artisan_Irisi.lua#L23) Artisan, Irisi, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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
| event\_trade · 107>109 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5785,4) and Blessed Impression Book #34997 | QuestReward ? #98437 |
| event\_trade · 107>112 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5788,4) and Revered Impression Book #34998 | QuestReward ? #98438 |
| event\_trade · 107>115 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward ? #98439 |
| event\_trade · 107>118 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward ? #98440 |
| event\_trade · 107>122 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Drakkin Culture #35767 |
| event\_trade · 107>125 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Drakkin Culture #35768 |
| event\_trade · 107>128 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49973 |
| event\_trade · 107>131 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123425 |
| event\_trade · 107>134 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112559 |
| event\_trade · 107>137 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134608 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01015

**Atathus the Red Lord** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Atathus_the_Red_Lord.lua)

Empty file. No dialogue inferred.

## I01031

**Balcoth** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Balcoth.lua)

Empty file. No dialogue inferred.

## I01032

**Blacktalon Teel-qa** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Blacktalon_Teel-qa.lua)

Empty file. No dialogue inferred.

## I01033

**Bloodreaver Riza-farr** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Bloodreaver_Riza-farr.lua)

Empty file. No dialogue inferred.

## I01034

**Bogar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Bogar.lua)

Empty file. No dialogue inferred.

## I01035

**Clawstriker Yusi-ru** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Clawstriker_Yusi-ru.lua)

Empty file. No dialogue inferred.

## I01036

**Commander Menaulus** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Commander_Menaulus.lua)

Empty file. No dialogue inferred.

## I01016

**Council Aide Mystrana** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Council_Aide_Mystrana.lua)

Empty file. No dialogue inferred.

## I01037

**Councilmember Heshyrr** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Councilmember_Heshyrr.lua)

Empty file. No dialogue inferred.

## I01038

**Councilmember Ithakis** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Councilmember_Ithakis.lua)

Empty file. No dialogue inferred.

## I01039

**Councilmember Lizzrel** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Councilmember_Lizzrel.lua)

Empty file. No dialogue inferred.

## I01040

**Councilmember Myjinn** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Councilmember_Myjinn.lua)

Empty file. No dialogue inferred.

## I01041

**Councilmember Reakash** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Councilmember_Reakash.lua)

Empty file. No dialogue inferred.

## I01042

**Councilmember Vakk-dra** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Councilmember_Vakk-dra.lua)

Empty file. No dialogue inferred.

## I01017

**Disgruntled Boawb** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Disgruntled_Boawb.lua)

Empty file. No dialogue inferred.

## I01018

**Draton-ra, Master of the Void** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Draton-ra%252C_Master_of_the_Void.lua)

Empty file. No dialogue inferred.

## I01043

**Dreamseeker Ellowind** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Dreamseeker_Ellowind.lua)

Empty file. No dialogue inferred.

## I01019

**Emissary Tinnvin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Emissary_Tinnvin.lua)

Empty file. No dialogue inferred.

## I01044

**Enot** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Enot.lua)

Empty file. No dialogue inferred.

## I01045

**Firetongue Ethantis** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Firetongue_Ethantis.lua)

Empty file. No dialogue inferred.

## I01020

**Guard Captain Minka** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Guard_Captain_Minka.lua)

Empty file. No dialogue inferred.

## I01021

**Initiate Dakkan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Initiate_Dakkan.lua)

Empty file. No dialogue inferred.

## I01022

**Innkeeper Fathus** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Innkeeper_Fathus.lua)

Empty file. No dialogue inferred.

## I01023

**Jinkin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Jinkin.lua)

Empty file. No dialogue inferred.

## I01024

**Keikolin the Enlightened** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Keikolin_the_Enlightened.lua)

Empty file. No dialogue inferred.

## I01046

**Lavacaller Aenda** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Lavacaller_Aenda.lua)

Empty file. No dialogue inferred.

## I01047

**Leafchaser Leilu** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Leafchaser_Leilu.lua)

Empty file. No dialogue inferred.

## I01025

**Librarian Hemfar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Librarian_Hemfar.lua)

Empty file. No dialogue inferred.

## I01048

**Library Assistant Ginae** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Library_Assistant_Ginae.lua)

Empty file. No dialogue inferred.

## I01026

**Loren** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Loren.lua)

Empty file. No dialogue inferred.

## I01049

**Moonreader Ewera** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Moonreader_Ewera.lua)

Empty file. No dialogue inferred.

## I01027

**Mysaphar, Seeker of All** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Mysaphar%252C_Seeker_of_All.lua)

Empty file. No dialogue inferred.

## I01028

**Osh-vir the Windspirit** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Osh-vir_the_Windspirit.lua)

Empty file. No dialogue inferred.

## I01062

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/player.lua)

Empty file. No dialogue inferred.

## I01050

**Pridewing Veshdule** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Pridewing_Veshdule.lua)

Empty file. No dialogue inferred.

## I01051

**Priestess Aelea** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Priestess_Aelea.lua)

Empty file. No dialogue inferred.

## I01052

**Ragefury Qenushi** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Ragefury_Qenushi.lua)

Empty file. No dialogue inferred.

## I01053

**Realnyna** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Realnyna.lua)

Empty file. No dialogue inferred.

## I01054

**Savageclaw Uluanes** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Savageclaw_Uluanes.lua)

Empty file. No dialogue inferred.

## I01055

**Scalesinger Veshma** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Scalesinger_Veshma.lua)

Empty file. No dialogue inferred.

## I01056

**Silverwing Elushar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Silverwing_Elushar.lua)

Empty file. No dialogue inferred.

## I01057

**Spiritwatcher Ahnkaul** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Spiritwatcher_Ahnkaul.lua)

Empty file. No dialogue inferred.

## I01029

**Venesh the Greenblood** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/%2523Venesh_the_Greenblood.lua)

Empty file. No dialogue inferred.

## I01058

**Vladnelg Galvern** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua)

NPC candidates 394229

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Vladnelg_Galvern.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01059

**Whisperwalk Maroline** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/crescent/Whisperwalk_Maroline.lua)

Empty file. No dialogue inferred.

