# East Freeport · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Artisan Vivian Selgan](#i02078) · [Beur Tenlah](#i02079) · [Branis Noolright](#i02080) · [Bronto Thudfoot](#i02081) · [Brunar Rankin](#i02082) · [Brutol Rhaksen](#i02083) · [Cartographer Piri](#i02084) · [Elisi Nasin](#i02085) · [Exterminator Larkey](#i02086) · [Fabian](#i02087) · [Giz Dinree](#i02088) · [Gregor Nasin](#i02089) · [Gren Frikniller](#i02090) · [Grendig](#i02091) · [Groflah Steadirt](#i02092) · [Guard Bribbely](#i02093) · [Gunex Eklar](#i02094) · [Harkin Duskfoot](#i02095) · [Heneva Jexsped](#i02096) · [Henna Treghost](#i02097) · [Ikthar Fireheart](#i02098) · [Imxil Tbrow](#i02099) · [Innkeep Nasumi](#i02100) · [Innkeep Paggie](#i02101) · [Innkeep Rastle](#i02102) · [Jasmine Yiur](#i02103) · [Jerra Renlock](#i02104) · [Jheron Felkis](#i02105) · [Jyle Windshot](#i02106) · [Kargek Redblade](#i02107) · [Konious Eranon](#i02108) · [Lenka Stoutheart](#i02109) · [Lozani](#i02110) · [Lunce Nasin](#i02111) · [Marv Orilis](#i02112) · [Miocaei Herlsas](#i02113) · [Nesin Tapper](#i02114) · [Nestral TGaza](#i02115) · [Netuk Phenzon](#i02116) · [Nexvok Thirod](#i02117) · [Olunea Miltin](#i02118) · [Opal Darkbriar](#i02119) · [Orc Centurion](#i02076) · [Palana Willin](#i02120) · [Palatos Kynarn](#i02121) · [Pietro Zarn](#i02122) · [player](#i02143) · [Quan Nektogo](#i02123) · [Raltur Caliskon](#i02124) · [Rigg Nostra](#i02125) · [Rolfic Gohar](#i02126) · [Saxarivza Zaxun](#i02127) · [Sir Artanis](#i02128) · [Sir Edwin Motte](#i02129) · [SirensBane](#i02077) · [Soulbinder Grunson](#i02130) · [Talym Shoontar](#i02131) · [Tohsan Hallard](#i02132) · [Tovan Tenlah](#i02133) · [Translocator Setikan](#i02075) · [Trolon Lightleer](#i02134) · [Tykar Renlin](#i02135) · [Venox Tarkog](#i02136) · [Verona Rankin](#i02137) · [Vesagar Nekio](#i02138) · [Wenden Blackhammer](#i02139) · [Xelha Nevagon](#i02140) · [Zenita D-Rin](#i02141) · [Zhem Xecia](#i02142)

## I02078

**Artisan Vivian Selgan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Artisan_Vivian_Selgan.lua)

**Inputs** · hail / kind / trust / interested / symbols

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Artisan_Vivian_Selgan.lua#L11) \[kind\] · Artisan, Vivian, Selgan, Wanted, brings, round, kind, says · greeting, question · variable |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("kind") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Artisan_Vivian_Selgan.lua#L13) \[trust\] · Artisan, Vivian, Selgan, Aye, Seems, Folks, okay--dwarves, fight--but, protection, distrust, plotting · standing |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("trust") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Artisan_Vivian_Selgan.lua#L15) \[interested / symbols\] · Artisan, Vivian, Selgan, Aye, Hmm, Can't, interested, scholarly, blabbing, business, military · standing, question |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("interested") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Artisan_Vivian_Selgan.lua#L17) Artisan, Vivian, Selgan, Excellent, Souther, Desert, Commonlands, cutthroat, materials, insignia, raw-hide, binding · request |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("symbols") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Artisan_Vivian_Selgan.lua#L19) Artisan, Vivian, Selgan, Fetch, Though, During, consistency, impressions, inspiration, impression, reinforce · request, directions |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Artisan_Vivian_Selgan.lua#L23) Artisan, Vivian, Selgan, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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

## I02079

**Beur Tenlah** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Beur_Tenlah.lua)

NPC candidates 10106

**Inputs** · hail / dwarven ale

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Beur_Tenlah.lua#L5) \[dwarven ale\] · Heya, Kinda, dwarven, thirsty, little, makes, night · question · variable |
| event\_say · 6 | e.message:findi("dwarven ale") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Beur_Tenlah.lua#L7) Ahhh, Dwarven, Harkin, diggers, little, shower, stinky, gotta · question |
| event\_signal · - | — | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Beur_Tenlah.lua#L13) Heh, Bwa, reminds, armpit, haha, home |
| event\_trade · 19 | Dwarven Ale #13036 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Beur_Tenlah.lua#L20) Whatta, Bah, Maybe, Bwahaha, sometime, anyways, stones, thanks, turtle · gratitude, trade, question • signal Harkin\_Duskfoot · 10107, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02080

**Branis Noolright** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Branis_Noolright.lua)

NPC candidates 10158

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ready", 300000 |
| event\_timer · 6 | e.timer == "ready" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Branis_Noolright.lua#L7) cheerful, crowd • stop\_timer "ready" |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Branis_Noolright.lua#L14) Sit, playing, drink, soon |
| event\_signal · 20 | SingASong == 1 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Branis_Noolright.lua#L21) Stand, Feel, Becausee, Norrath, You're, Don't, Freeport, separated, thinking, together, enjoyed, friend · question • signal Sir\_Edwin\_Motte · 10199, 1 • signal Talym\_Shoontar · 10182, 1 |
| event\_signal · 24 | SingASong == 2 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Branis_Noolright.lua#L25) Within, Oggok, Open, Instead, Drinking, smelling, enjoyed, nothing, inside, pretty · gratitude • signal Imxil\_Tbrow · 10012, 2 |
| event\_signal · 27 | SingASong == 3 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Branis_Noolright.lua#L28) Sir, Lucan, Off, Bayle, Freeport, citizens, crusade, charge, others, andhe · directions, gratitude • signal Sir\_Edwin\_Motte · 10199, 3 |

## I02081

**Bronto Thudfoot** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Bronto_Thudfoot.lua)

NPC candidates 10135

**Inputs** · hail / see the rogue / silhouette

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Bronto_Thudfoot.lua#L3) Seeing, conversation, joined, doin', round · trade |
| event\_say · 4 | e.message:findi("see the rogue") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Bronto_Thudfoot.lua#L5) \[silhouette\] · silhouette, anything, remember, smelled, baking |
| event\_say · 6 | e.message:findi("silhouette") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Bronto_Thudfoot.lua#L7) Yeah, silhouette, brawny, looked, surely, short |
| event\_signal · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Bronto_Thudfoot.lua#L12) Stay, taking, clear, sides, young, boss |

## I02082

**Brunar Rankin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Brunar_Rankin.lua)

NPC candidates 10173, 10026

**Inputs** · hail / steal from lenka

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Brunar_Rankin.lua#L8) Maybe, adventurer, fisherman, exciting, treasure, someday · question |
| event\_say · 9 | e.message:findi("steal from lenka") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Brunar_Rankin.lua#L10) Poor, Repi, fisherman, children, accuse, copper, humble · request, trade, standing, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 20 | e.wp == 13 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Brunar_Rankin.lua#L21) Gregor, catch, today • signal Gregor\_Nasin · 10171, 1 |
| event\_waypoint\_arrive · 23 | e.wp == 34 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Brunar_Rankin.lua#L24) lovely |

## I02083

**Brutol Rhaksen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Brutol_Rhaksen.lua)

NPC candidates 10118

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Brutol_Rhaksen.lua#L6) Brutol, Rhaksen, Commander, Dismal, Rage, warriors, serve, down, puny · greeting |
| event\_trade · 12 | Tattered Note #18857 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Brutol_Rhaksen.lua#L13) East, Freeport, journeys, warriors, welcome, guild · request, directions, greeting • SummonItem Faded Crimson Tunic\* #13561 • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02084

**Cartographer Piri** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Cartographer_Piri.lua)

NPC candidates 10115

**Inputs** · hail / yes / missing / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Cartographer_Piri.lua#L4) \[yes\] · assistance, traveler, moment · greeting, question |
| event\_say · 5 | e.message:findi("yes") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Cartographer_Piri.lua#L6) \[missing\] · Gulf, Gunthak, suspiciously, discovered, horrible, recently, distant · gratitude |
| event\_say · 7 | e.message:findi("missing") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Cartographer_Piri.lua#L8) \[collect\] · Broken, Skull, Rock, Three, Cartography, Binder, Use, purposefully, coordinate, destroyed, fragments, accurate · request • SummonItem Cartography Binder #17710 |
| event\_say · 10 | e.message:findi("collect") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Cartographer_Piri.lua#L11) Search, Broken, Skull, Rock, Gunthak, Dulak, Harbor, Coordinate, Label, Compass, Notation, Map, Legend, attention · warning |
| event\_trade · 18 | ? #63005 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Cartographer_Piri.lua#L19) Incredible, Gulf, Gunthak, finished, efforts, pirates, create, little · request, gratitude • SummonItem ? #63048 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02085

**Elisi Nasin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Elisi_Nasin.lua)

NPC candidates 10108

**Inputs** · hail / operation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Elisi_Nasin.lua#L4) \[operation\] · certainly, chit-chat, operation, listen, pretty · question |
| event\_say · 5 | e.message:findi("operation") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Elisi_Nasin.lua#L6) Let's, Grenny, profitable, importing, pestering, interest, ventures · variable • signal Gren\_Frikniller · 10122, 10 |
| event\_trade · 14 | Tattered Note #18745 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Elisi_Nasin.lua#L15) Coalition, Tradesfolk, Anyways, Nestral, Gaza, underground, operations, attention, following, unneeded · greeting, question • SummonItem Brown Faded Tunic\* #13568 • Faction Coalition of Tradefolk Underground #336 100 • Faction Coalition of Tradefolk #229 100 • Faction Carson McCabe #329 10 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02086

**Exterminator Larkey** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Exterminator_Larkey.lua)

NPC candidates 10133

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Exterminator_Larkey.lua#L4) Rodents, everywhere, whiskers, problem, suppose, myself · request, gratitude, greeting, question · variable |
| event\_trade · 11 | Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Exterminator_Larkey.lua#L12) little, count, knew · variable • Faction The Freeport Militia #330 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Knights of Truth #281 -10 • Faction Priests of Marr #362 -10 • AddEXP 50 • GiveCash 1, 1, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02087

**Fabian** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Fabian.lua)

NPC candidates 10114

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Fabian.lua#L4) gentlefolk, cross, enjoy, merry, music · greeting, trade |
| event\_trade · 12 | gold 2 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Fabian.lua#L13) Rat, Busted, Wind, Spirit's, Song, another, citizen, spittle, strings, loving · question • Faction League of Antonican Bards #284 2 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 |
| event\_trade · 20>21 | Lute Strings #13709 → qglobals.SilverCoin ~= nil | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Fabian.lua#L22) gentlefolk, gratitude, kindness, thanks, cross · gratitude |
| event\_trade · 20>23 | Lute Strings #13709 → otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Fabian.lua#L24) Hmmmm, gentlefolk, gratitude, kindness, thanks, cross · gratitude, trade, question • SummonItem Etched Silver Coin #13710 • set\_global "SilverCoin", "0", 5, "F" |
| event\_trade · 20 | Lute Strings #13709 | Faction League of Antonican Bards #284 2 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 5000 • GiveCash 0, 20, 10, 1 |
| event\_trade · 36 | Etched Silver Coin #13710 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Fabian.lua#L37) Dionna, Farewell, obligated, although, honesty, friend, honest · request, gratitude, trade, question • SummonItem Note from Fabian #13708 • Faction League of Antonican Bards #284 10 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02088

**Giz Dinree** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Giz_Dinree.lua)

NPC candidates 10010, 10177

**Inputs** · hail / sent by tani \| tani sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Giz_Dinree.lua#L4) Excuse, alone, hopes, came |
| event\_say · 5 | e.message:findi("sent by tani") or e.message:findi("tani sent me") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Giz_Dinree.lua#L6) You're, Seafarer's, Roost, Lyda's, Tani, Neriak, daughter, hunting, mission, return, alive · request, hunt, question |
| event\_trade · 12 | Sealed Letter #18844 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Giz_Dinree.lua#L13) attempted, overboard, careful, problem, harbor · warning |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02089

**Gregor Nasin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gregor_Nasin.lua)

NPC candidates 10171, 10064

**Inputs** · hail / exotic drinks / barkeep's compendium / exotic ingredients / kiola nut / erud's Tonic / honey jum / koalindl fish / clurg

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gregor_Nasin.lua#L4) \[exotic drinks\] · Sit, originality, lacking, create, drinks, exotic |
| event\_say · 5 | e.message:findi("exotic drinks") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gregor_Nasin.lua#L6) \[Barkeep's Compendium / exotic ingredients\] · Interested, Barkeep's, Compendium, ingredients, attempting, called, create, drinks · question |
| event\_say · 7 | e.message:findi("barkeep's compendium") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gregor_Nasin.lua#L8) \[Clurg / exotic ingredients\] · Freeport, East, Clurg, ingredients, experiment, littering, returned, amongst · directions |
| event\_say · 9 | e.message:findi("exotic ingredients") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gregor_Nasin.lua#L10) \[kiola nut / Erud's Tonic / honey jum / Koalindl fish / Barkeep's Compendium\] · Erud's, Tonic, Koalindl, Barkeep's, Compendium, Whoever, ingredients, returned, desire, longer, honey |
| event\_say · 11 | e.message:findi("kiola nut") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gregor_Nasin.lua#L12) Qeynos, Erudin, Ocean, Tears, territories, between, islands, usually, found |
| event\_say · 13 | e.message:findi("erud's Tonic") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gregor_Nasin.lua#L14) Found, Erudin, Qeynos, ingredient, forbidden, customer, frequent, assured · conflict |
| event\_say · 15 | e.message:findi("honey jum") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gregor_Nasin.lua#L16) Honey, Rivervale, shopkeeper, community, purchased, somewhere, halfling |
| event\_say · 17 | e.message:findi("koalindl fish") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gregor_Nasin.lua#L18) Koalindl, Qeynos, Jahnda's, Pool, Temple, Life, obtaining, ferocity, magical, members, problem |
| event\_say · 19 | e.message:findi("clurg") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gregor_Nasin.lua#L20) Ask, Maybe, heard, ogre |
| event\_trade · 28 | Erud's Tonic #13118 + Koalindl Fish #13383 + Honey Jum #13952 + Kiola Nut #13340 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gregor_Nasin.lua#L29) \[Clurg\] · Barkeep, Compendium, Whoops, Maybe, Clurg, ingredient, magically, mentioned, useless, closed · request, gratitude • SummonItem Barkeep Compendium #13379 • Faction Coalition of Tradefolk Underground #336 5 • Faction Coalition of Tradefolk #229 5 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • AddEXP 200 • GiveCash 0, 0, 0, 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gregor_Nasin.lua#L44) Brunar, fisherman, storeroom, catches, earlier, better · request, gratitude |

## I02090

**Gren Frikniller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gren_Frikniller.lua)

NPC candidates 10122

**Inputs** · hail / sister \| falia / rivervale / elisi

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gren_Frikniller.lua#L7) \[sister\] · Aya, Gren, Frikniller, Niller, Killer, killer', person, sister, howdy, money · request, greeting · variable |
| event\_say · 8 | e.message:findi("sister") or e.message:findi("falia") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gren_Frikniller.lua#L9) Falia, Rivervale, North, Freeport, traveled, haven't, staying, chance, letter · request, directions, gratitude, question · variable • SummonItem Letter to Falia #18925 |
| event\_say · 11 | e.message:findi("rivervale") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gren_Frikniller.lua#L12) Rivervale, Fizzlethorpe, Grenny, Suddenly, defending, friendly, murderer, tweren't, believe · gratitude, question |
| event\_say · 13 | e.message:findi("elisi") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gren_Frikniller.lua#L14) Elisi, She's, Dang, protect, usually, pretty, smart, sworn |
| event\_trade · 21 | Broken Heirloom Necklace #13159 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gren_Frikniller.lua#L22) What's, Grandpa, Frikniller's, Poor, Bah, Here's, copperless, necklace, efforts, broken, gramps · gratitude, trade, question · variable • Faction Coalition of Tradefolk Underground #336 10 • Faction Coalition of Tradefolk #229 10 • Faction Carson McCabe #329 10 • Faction Corrupt Qeynos Guards #230 10 • Faction The Freeport Militia #330 10 • AddEXP 200 • GiveCash 6, 1, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gren_Frikniller.lua#L36) Yea, Bite, shorty, tongue, shut |

## I02091

**Grendig** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Grendig.lua)

NPC candidates 10127

**Inputs** · hail

Source text matches [T01087](../../zones/freporte/t-freporte.md#t01087). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02092

**Groflah Steadirt** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Groflah_Steadirt.lua)

NPC candidates 10195

**Inputs** · hail / ariska / pietro zarn / tumpy tonics

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Groflah_Steadirt.lua#L7) \[celebration / Tumpy Tonics\] · Join, Alas, Tumpy, Tonics, celebration, drinks · greeting · variable |
| event\_say · 8 | e.message:findi("ariska") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Groflah_Steadirt.lua#L9) \[Pietro Zarn\] · Ariska, Zimel, Halas, Kaladim, Pietro, Zarn, disappeared, knowledge, somewhere, involve, learned |
| event\_say · 10 | e.message:findi("pietro zarn") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Groflah_Steadirt.lua#L11) While, Lavastorm, Mountains, Innoruuk, Ariska, Suddenly, Pietro, Zarn, Soulfire, importantly, unattended, traveling, apparent, happened |
| event\_say · 12 | e.message:findi("tumpy tonics") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Groflah_Steadirt.lua#L13) Lets, rememeber, indeed, drink, kiola, means · request |
| event\_trade · 21 | Tattered Flier #18818 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Groflah_Steadirt.lua#L22) Zimel's, Blades, Hmmmm, Read, Ariska, afterward, markings, probably, hanging, though · trade • SummonItem Tattered Flier #18818 |
| event\_trade · 25 | Tumpy Tonic #12114 + Tumpy Tonic #12114 + Tumpy Tonic #12114 + Tumpy Tonic #12114 |  |
| event\_trade · 27 | Tumpy Tonic #12114 + Tumpy Tonic #12114 + Tumpy Tonic #12114 |  |
| event\_trade · 29 | Tumpy Tonic #12114 + Tumpy Tonic #12114 |  |
| event\_trade · 31 | Tumpy Tonic #12114 |  |
| event\_trade · 35 | Tumpy\_Tonic \> 0 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Groflah_Steadirt.lua#L37) Excuse, facilities, dwarves, telling, little, missed • GiveCash 0, 0, eq.ChooseRandom(1, 2, 3), 0 • Faction Coalition of Tradefolk #229 1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 1 • Faction Merchants of Qeynos #291 1 • AddEXP 15 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02093

**Guard Bribbely** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Guard_Bribbely.lua)

NPC candidates 10039

**Inputs** · nadox

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("nadox") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Guard_Bribbely.lua#L4) Sounds, You're, investigate, adventurer, supposed, clues, troll · question |
| event\_trade · 13 | ? #55003 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Guard_Bribbely.lua#L14) \[Crypts of Nadox\] · Bribbely, Jasmine, Guard, Freeport, Broken, Skull, Rock, Crypts, Nadox, Further, Stonebrunt, investigating, investigator', distribution · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02094

**Gunex Eklar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gunex_Eklar.lua)

NPC candidates 10099

**Inputs** · hail / follow the path of rage / important task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gunex_Eklar.lua#L6) \[follow the path of rage\] · Begone, Shadowknight, Dismal, Rage, instruction, leaders, follow, teach, busy · directions, standing |
| event\_say · 7 | e.message:findi("follow the path of rage") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gunex_Eklar.lua#L8) \[important task\] · Dismal, Rage, Shadowknights, Clerics, Dark, Arts, Necromancers, Warriors, Quan, Nektogo, Freeport, construction, aggressions, colleagues · request • SummonItem Note to Quan Nektogo #19845 |
| event\_say · 10 | e.message:findi("important task") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gunex_Eklar.lua#L11) Sentries, Passion, Raenna, Griff, Knights, Truth, Freeport, Militia, Mar, Seek, sympathizers, incompetent, individual, attention · hunt, directions |
| event\_trade · 18 | Raenna Griff's Head #19934 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Gunex_Eklar.lua#L19) Militia, Dull, Dismal, Long, Sword, Sharpened, Giant, Rattlesnake, Skin, Quan, Nektogo, accomplished, preparations, sharpening · request • SummonItem Dull Dismal Long Sword #19923 • Faction Dismal Rage #271 1 • Faction Opal Darkbriar #296 1 • Faction Knights of Truth #281 -1 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02095

**Harkin Duskfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Harkin_Duskfoot.lua)

NPC candidates 10107

**Inputs** · hail / message

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Harkin_Duskfoot.lua#L4) Guard, reminds, always, down, duty, fine · greeting, question · variable • signal Beur\_Tenlah · 10106, 1 |
| event\_say · 6 | e.message:findi("message") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Harkin_Duskfoot.lua#L7) Janam, West, Freeport, Theater, Tranquil, Rebby, Anyway, hanging, message, usually, front, reply · request, directions · variable • SummonItem Note to Janam #18015 |
| event\_signal · - | — | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Harkin_Duskfoot.lua#L14) \[message\] · Bah, Don't, Janam, West, Freeport, important, message, friend, listen, little · directions, trade, conflict |
| event\_trade · 20 | Note to Harkin #18016 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Harkin_Duskfoot.lua#L21) Elisi, efforts, hears, loyal, makes, quick · request · variable • SummonItem Used Merchants Gloves #1054 • Faction Coalition of Tradefolk Underground #336 20 • Faction Coalition of Tradefolk #229 20 • Faction Carson McCabe #329 2 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 3 • AddEXP 1500 • GiveCash 6, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02096

**Heneva Jexsped** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Heneva_Jexsped.lua)

NPC candidates 10121

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Heneva_Jexsped.lua#L6) bugging, quit · greeting · variable |
| event\_trade · 12 | Tattered Note #18855 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Heneva_Jexsped.lua#L13) glimmer, welcome, friend, slight, eyes · greeting • SummonItem Old Stained Robe\* #13565 • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02097

**Henna Treghost** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Henna_Treghost.lua)

NPC candidates 10147, 10063, 10172

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "sing", 1040000 |
| event\_timer · 7>9 | e.timer == "sing" → sing\_it == 1 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Henna_Treghost.lua#L10) Let's, music, hear • bard\_sing bard\_sing |
| event\_timer · 7>12 | e.timer == "sing" → sing\_it == 2 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Henna_Treghost.lua#L13) Music • bard\_sing bard\_sing |
| event\_timer · 7>15 | e.timer == "sing" → sing\_it == 3 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Henna_Treghost.lua#L16) Play, music, bard • bard\_sing bard\_sing |
| event\_timer · 7>18 | e.timer == "sing" → sing\_it == 4 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Henna_Treghost.lua#L19) Let's, liven • bard\_sing bard\_sing |
| event\_timer · 7>21 | e.timer == "sing" → sing\_it == 5 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Henna_Treghost.lua#L22) Try, cheer, place, bard • bard\_sing bard\_sing |
| event\_timer · 7>24 | e.timer == "sing" → sing\_it == 6 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Henna_Treghost.lua#L25) bards, drink, music, grog · trade, question |
| bard\_sing · - | — | signal Trolon\_Lightleer · 10141, 1 |
| bard\_sing · - | — | signal Branis\_Noolright · 10158, 1 |
| bard\_sing · - | — | signal Palana\_Willin · 10165, 1 |

## I02098

**Ikthar Fireheart** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Ikthar_Fireheart.lua)

NPC candidates 10081

**Inputs** · hail / necessary ore / techniques of crafting field plate / folded sheet

Source text matches [T01114](../../zones/freporte/t-freporte.md#t01114). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02099

**Imxil Tbrow** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Imxil_Tbrow.lua)

NPC candidates 10012

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Imxil_Tbrow.lua#L3) Teir, Dal, teir'dal, circles, greater, magic |
| event\_signal · 8 | e.signal == 2 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Imxil_Tbrow.lua#L9) housebroken, halfwit, ogres, pets |
| event\_signal · 10 | e.signal == 4 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Imxil_Tbrow.lua#L11) Teir, Dal, reckoned, teir'dal, cower, force, true |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02100

**Innkeep Nasumi** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Innkeep_Nasumi.lua)

NPC candidates 10058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Full Muffin Crate #1839 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Innkeep_Nasumi.lua#L7) business, sometime, exactly, looking, trouble · trade, standing • GiveCash 0, 0, 6, 0 • Faction The Freeport Militia #330 1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 1 • Faction Priests of Marr #362 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02101

**Innkeep Paggie** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Innkeep_Paggie.lua)

NPC candidates 10042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Innkeep_Paggie.lua#L3) You'll, stocked, fully, goods, happy, usual · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02102

**Innkeep Rastle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Innkeep_Rastle.lua)

NPC candidates 10043

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Innkeep_Rastle.lua#L3) Business, baked, goods, items, stock, days · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02103

**Jasmine Yiur** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jasmine_Yiur.lua)

NPC candidates 10014

**Inputs** · hail / big predicament / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jasmine_Yiur.lua#L4) \[big predicament\] · Jasmine, Sorry, predicament, lowers, really, today, best · greeting |
| event\_say · 5 | e.message:findi("big predicament") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jasmine_Yiur.lua#L6) \[help\] · League, Antonican, Bards, Norrath, Qeynos, adventurer's, appreciative, delivered, sometimes, delivery · standing |
| event\_say · 7 | e.message:findi("help") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jasmine_Yiur.lua#L8) Guard, Bribbely, investigating, probably, missing, worried, entire · request • SummonItem ? #55003 |
| event\_trade · 16 | ? #55002 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jasmine_Yiur.lua#L17) League, Guard, Bribbely, returned, certain, members, missing, payment · request, directions, question • SummonItem ? #55027 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02104

**Jerra Renlock** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jerra_Renlock.lua)

NPC candidates 10126

**Inputs** · hail / dismal priest boots / dismal priest bracer / dismal priest breastplate / dismal priest gauntlets / dismal priest greaves / dismal priest helm / dismal priest vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jerra_Renlock.lua#L6) Freeport, Militia, interested, ridiculous, imposed, nothing, money · trade, question |
| event\_say · 7 | e.message:findi("dismal priest boots") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jerra_Renlock.lua#L8) Dismal, Mail, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Coyote, Pelts, Large, Fire • SummonItem Crude Boot Mold #19634 |
| event\_say · 10 | e.message:findi("dismal priest bracer") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jerra_Renlock.lua#L11) Dismal, Mail, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Sand, Scarab, Hatchling • SummonItem Crude Bracer Mold #19632 |
| event\_say · 13 | e.message:findi("dismal priest breastplate") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jerra_Renlock.lua#L14) Dismal, Breastplate, Water, Flask, Crude, Mold, Iron, Coyote, Pelt, Giant, Fire, Beetle, Carapace, Tergites • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 16 | e.message:findi("dismal priest gauntlets") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jerra_Renlock.lua#L17) Dismal, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Coyote, Pelt, Sand, Scarab, Hatchling • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 19 | e.message:findi("dismal priest greaves") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jerra_Renlock.lua#L20) Dismal, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Coyote, Pelts, Large, Fire, Beetle • SummonItem Crude Greaves Mold #19636 |
| event\_say · 22 | e.message:findi("dismal priest helm") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jerra_Renlock.lua#L23) Dismal, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Sand, Scarab, Hatchling, Eyes • SummonItem Crude Helm Mold #19631 |
| event\_say · 25 | e.message:findi("dismal priest vambraces") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jerra_Renlock.lua#L26) Dismal, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Coyote, Pelt, Large, Fire • SummonItem Crude Vambrace Mold #19635 |
| event\_trade · 34 | Note to Jerra Renlock #19844 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jerra_Renlock.lua#L35) \[dismal priest helm / dismal priest bracer / dismal priest gauntlets / dismal priest boots / dismal priest vambraces / dismal priest greaves / dismal priest breastplate\] · Zhem, Mail, Assembly, Kit, breastplate, associate, construct, gauntlets, materials • SummonItem Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02105

**Jheron Felkis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jheron_Felkis.lua)

NPC candidates 10130

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jheron_Felkis.lua#L7) Jheron, Felkis, artificer, knowledge, arcane, friend, seek · directions, greeting · variable |
| event\_trade · 14 | Tesch Val Compilation #18508 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jheron_Felkis.lua#L15) Umvera, splitpawbook, certainly, arriving, quickly, moment • [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jheron_Felkis.lua#L16) whispering, fiddles, runes, spine, takes • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jheron_Felkis.lua#L17) Umvera, happy, he'll, eyes, item, lore · request • SummonItem Pawbook #18510 • AddEXP 8000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02106

**Jyle Windshot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jyle_Windshot.lua)

NPC candidates 10008, 10138, 10175

**Inputs** · hail / treant wood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jyle_Windshot.lua#L4) Nice, people's, barging, company, looking, problem · greeting, question |
| event\_say · 5 | e.message:findi("treant wood") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jyle_Windshot.lua#L6) Hmm, 2, Faydark, Champion, Tunic, shards, treant, nifty, trade, gold · trade, question |
| event\_trade · 13 | Dirty Green Tunic\* #13536 + gold 2 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Jyle_Windshot.lua#L14) Mostly, Highkeep, lantern, friend, thanks, night, card · gratitude • SummonItem pool Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Heart #12334 • Faction Faydarks Champions #246 1 • Faction King Tearis Thex #279 1 • Faction Clerics of Tunare #226 1 • Faction Soldiers of Tunare #310 1 • Faction Crushbone Orcs #234 -1 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02107

**Kargek Redblade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Kargek_Redblade.lua)

NPC candidates 10117

**Inputs** · hail / wenden / scabbard / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:Class() == "Warrior" → e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Kargek_Redblade.lua#L6) Kargek, Wenden, extremely, scabbard, strapped, speaks, drawn · greeting, question |
| event\_say · 4>7 | player:Class() == "Warrior" → e.message:findi("wenden") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Kargek_Redblade.lua#L8) Wenden, probably, question, standing, answers, partner |
| event\_say · 4>9 | player:Class() == "Warrior" → e.message:findi("scabbard") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Kargek_Redblade.lua#L10) \[favor\] · heirloom, behind, family, little, favor |
| event\_say · 4>11 | player:Class() == "Warrior" → e.message:findi("favor") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Kargek_Redblade.lua#L12) Feerrott, Oknoggin, Stonesmacker, appreciate, associate, somewhere, wandering, deliver · request, gratitude • SummonItem Wax Sealed Note #20673 |
| event\_trade · 21 | Tenal's note to Kargek #20684 + Spiroc Wingblade #20679 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Kargek_Redblade.lua#L22) Kargek, Place, scabbard, ancient, brother, crafted, jeweled · gratitude, standing, question • SummonItem Red Scabbard #17859 • AddEXP 1000000 |
| event\_trade · 26 | Tiny Lute #20674 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Kargek_Redblade.lua#L27) Tenal, delivering, associate, scabbard, brother, history · request, directions, gratitude • SummonItem Redblade's Legacy #18083 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02108

**Konious Eranon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Konious_Eranon.lua)

NPC candidates 10120

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Konious_Eranon.lua#L6) Konious, Eranon, Master, Enchanter, Innoruuk, Nexvok, all-powerful, assistant, follower, devoted, mighty · greeting |
| event\_trade · 12 | Tattered Note #18856 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Konious_Eranon.lua#L13) Nex, Volunteer, another, friend, sucker, let's, shape • SummonItem Old Stained Robe\* #13565 • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02109

**Lenka Stoutheart** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lenka_Stoutheart.lua)

NPC candidates 10136

**Inputs** · hail / toala sent me / beast / kunark run / Firiona Vie / journal strongbox

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") and (fac \<= 5) | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lenka_Stoutheart.lua#L6) Heed, dangerous, stranger, blood, parts, words · conflict • signal Bronto\_Thudfoot · 10135, 10 |
| event\_say · 8 | e.message:findi("hail") and (fac \> 5) | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lenka_Stoutheart.lua#L9) Run, Wolves, North, presence, tolerate · directions |
| event\_say · 10 | e.message:findi("toala sent me") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lenka_Stoutheart.lua#L11) \[Beast\] · Beast, Bronto, Ask, containing, courtesy, herself, voucher, friend |
| event\_say · 12 | e.message:findi("beast") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lenka_Stoutheart.lua#L13) \[Kunark run / Bronto\] · You're, Blue, Beast, Norrath, Kunark, Bronto, designed, fastest, joking, heard, three · question |
| event\_say · 14 | e.message:findi("kunark run") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lenka_Stoutheart.lua#L15) \[Firiona Vie\] · Kunark, Freeport, Firiona, Vie, inspections, dangerous, splinters, avoiding, unwanted · hunt |
| event\_say · 16 | e.message:findi("Firiona Vie") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lenka_Stoutheart.lua#L17) Firiona, Vie, Kunark, Every, Blue, Beast, improvements, impervious, continent, supplies, attacks |
| event\_say · 18 | e.message:findi("journal strongbox") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lenka_Stoutheart.lua#L19) Academy, Arcane, Science, Ocean, Tears, Freeport, Militia, Mostly, Directly, strongbox, panicked, alcohol, boarded, dropped • set\_global "strongbox", "1", 5, "H1" |
| event\_trade · 28 | Boat Beacon #13818 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lenka_Stoutheart.lua#L29) Erudite, Palatos, Freeport, drinking, portrait, anymore, beacon, guess • SummonItem Ak'Anon's Portrait #12146 • Faction Wolves of the North #320 1 • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Steel Warriors #311 1 • AddEXP 100 |
| event\_trade · 37 | L.S. Pouch #13814 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lenka_Stoutheart.lua#L38) Hmmmm, Darn, stealing, voucher, thanks, though, drink · gratitude, trade • SummonItem pool Snapped Pole #13922 \| Moggok's Right Eye #13923 • Faction Wolves of the North #320 2 • Faction Shamen of Justice #327 2 • Faction Merchants of Halas #328 2 • Faction Steel Warriors #311 2 • Faction Rogues of the White Rose #305 -2 • AddEXP 200 • GiveCash 0, 2, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02110

**Lozani** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lozani.lua)

NPC candidates 10156

**Inputs** · hail / orc oracles / oracle scroll / apprentice cantrips

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lozani.lua#L7) \[orc oracles\] · Lozani, Scribe, Supreme, Eldritch, Collective, Library, Mechanimagica, Anon, Crushbone, Kerra, Ridge, Better, knowledge, languages · greeting |
| event\_say · 8 | e.message:findi("orc oracles") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lozani.lua#L9) \[oracle scrolls / apprentice cantrips\] · Heard, Argh, Gemchopper, interrogating, rat-carcass, apprentice, beginning, cantrips · question |
| event\_say · 10 | e.message:findi("oracle scroll") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lozani.lua#L11) Orc, Mere, Nothing, illegible, decipher, scrolls, oracle, shaman · request, trade, question |
| event\_say · 12 | e.message:findi("apprentice cantrips") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lozani.lua#L13) Orc, Child's, Sometimes, Nothing, apprentice, necromancy, difficult, illegible, knowledge · request |
| event\_trade · 28 | Illegible Scroll #13225 + gold 4 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lozani.lua#L29) Hmmm, Aha, getting, spell, fine, gold, hope · trade • SummonItem pool Spell: Bone Walk #15351 \| Spell: Cure Blindness #15212 \| Spell: Spirit Sight #15079 \| Spell: Tainted Breath #15277 • Faction Gem Choppers #255 5 • Faction King Ak\`Anon #333 5 • Faction Merchants of Ak\`Anon #288 5 • Faction Dark Reflection #238 -5 • Faction The Dead #239 -5 • AddEXP 100 |
| event\_trade · 38 | offered\_item(e.trade, 13225) | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lozani.lua#L39) Sheesh, illegible, scroll, four, gold · trade |
| event\_trade · 40 | Illegible Cantrip #13845 + Illegible Cantrip #13845 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lozani.lua#L41) winning, honors, spell • SummonItem pool Spell: Bone Walk #15351 \| Spell: Cure Blindness #15212 \| Spell: Spirit Sight #15079 \| Spell: Tainted Breath #15277 • Faction Gem Choppers #255 5 • Faction King Ak\`Anon #333 5 • Faction Merchants of Ak\`Anon #288 5 • Faction Dark Reflection #238 -5 • Faction The Dead #239 -5 • AddEXP 100 |
| event\_trade · 50 | offered\_item(e.trade, 13845) | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lozani.lua#L51) illegible, cantrips |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02111

**Lunce Nasin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Lunce_Nasin.lua)

NPC candidates 10011

**Inputs** · hail

Source text matches [T01128](../../zones/freporte/t-freporte.md#t01128). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02112

**Marv Orilis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Marv_Orilis.lua)

NPC candidates 10124

**Inputs** · hail / recently joined / protective clothing / rage sorcerer cap / rage sorcerer wristband / rage sorcerer gloves / rage sorcerer boots / rage sorcerer sleeves / rage sorcerer pantaloons / rage sorcerer robe / staff of dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Marv_Orilis.lua#L6) \[recently joined\] · Dismal, Rage, necromancers, enchanters, magicians, recently, sorcerer · question |
| event\_say · 7 | e.message:findi("recently joined") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Marv_Orilis.lua#L8) \[protective clothing / Staff of Dismal Rage\] · Dismal, Rage, Under, Opal, Darkbriar, Innoruuk, Prince, Hate, Staff, practitioner, protective, obtaining, outfitted, sorcerers · request, greeting |
| event\_say · 9 | e.message:findi("protective clothing") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Marv_Orilis.lua#L10) \[rage sorcerer cap / rage sorcerer wristband / rage sorcerer gloves / rage sorcerer boots / rage sorcerer sleeves / rage sorcerer pantaloons / rage sorcerer robe\] · Curing, Kit, pantaloons, depending, materials, wristband, clothing · question • SummonItem Curing Kit #17125 |
| event\_say · 12 | e.message:findi("rage sorcerer cap") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Marv_Orilis.lua#L13) \[silk thread\] · Rage, Sorcerer, Cap, Curing, Kit, Tattered, Pattern, components, hatchling, necessary, combine, monster • SummonItem Tattered Cap Pattern #19555 |
| event\_say · 15 | e.message:findi("rage sorcerer wristband") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Marv_Orilis.lua#L16) \[silk thread\] · Rage, Sorcerer, Wristband, Curing, Kit, Tattered, Pattern, rattlesnake, components, hatchling, necessary, combine • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 18 | e.message:findi("rage sorcerer gloves") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Marv_Orilis.lua#L19) \[silk thread\] · Rage, Sorcerer, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, spiderling, hatchling, necessary, combine • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 21 | e.message:findi("rage sorcerer boots") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Marv_Orilis.lua#L22) \[silk thread\] · Rage, Sorcerer, Boots, Curing, Kit, Tattered, Boot, Pattern, components, hatchling, necessary, combine, monster • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 24 | e.message:findi("rage sorcerer sleeves") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Marv_Orilis.lua#L25) \[silk thread\] · Rage, Sorcerer, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, combine, monster, require • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 27 | e.message:findi("rage sorcerer pantaloons") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Marv_Orilis.lua#L28) \[silk thread\] · Rage, Sorcerer, Pantaloons, Curing, Kit, Tattered, Leggings, Pattern, components, necessary, combine, monster, require • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 30 | e.message:findi("rage sorcerer robe") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Marv_Orilis.lua#L31) \[silk thread\] · Rage, Sorcerer, Robe, Curing, Kit, Tattered, Pattern, components, necessary, tarantula, combine, monster • SummonItem Tattered Tunic Pattern #19556 |
| event\_say · 33 | e.message:findi("staff of dismal rage") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Marv_Orilis.lua#L34) Dismal, Rage, Freeport, Lately, Arcane, Scientists, Yovik, Splegle, Opal, Darkbriar, inquisitive, completed, destroyed, questions · request, directions |
| event\_trade · 41 | Yovik Splegle's Head #19935 | SummonItem Rough Hewn Dismal Staff #19924 |
| event\_trade · 44 | Rough Hewn Dismal Staff #19924 + Giant Rattlesnake Skin #19852 + Giant Leaf Scarab Eye #19936 | SummonItem Staff of Dismal Rage #19941 • Faction Dismal Rage #271 3 • Faction Knights of Truth #281 -3 • Faction Opal Darkbriar #296 3 • AddEXP 250 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02113

**Miocaei Herlsas** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua)

NPC candidates 10123

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Miocaei_Herlsas.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02114

**Nesin Tapper** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Nesin_Tapper.lua)

NPC candidates 10051

**Inputs** · hail

Source text matches [T01131](../../zones/freporte/t-freporte.md#t01131). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02115

**Nestral TGaza** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Nestral_TGaza.lua)

NPC candidates 10105

**Inputs** · hail / help / janam and rebby

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Nestral_TGaza.lua#L4) \[help\] · Barely, employed, someone, lately, really, alone · greeting · variable |
| event\_say · 5 | e.message:findi("help") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Nestral_TGaza.lua#L6) \[Janam and Rebby's\] · Yea, Geez, Start, Janam, Rebby's, someone, things · question |
| event\_say · 7 | e.message:findi("janam and rebby") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Nestral_TGaza.lua#L8) Janam, Rebby, Theater, Tranquil, Ashen, Order, West, Freeport, Don't, merchants, unnoticed, efforts, rascals, someone · request, directions · variable • SummonItem Message to Rebby #18923 |
| event\_trade · 16 | Rebby's Rat Whiskers #13158 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Nestral_TGaza.lua#L17) done · gratitude · variable • Faction Coalition of Tradefolk Underground #336 7 • Faction Coalition of Tradefolk #229 7 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • AddEXP 62 • GiveCash 7, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02116

**Netuk Phenzon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Netuk_Phenzon.lua)

NPC candidates 10101

**Inputs** · hail / mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Netuk_Phenzon.lua#L7) \[mission\] · Innoruuk, citizens, services, mission, welcome, fellow · greeting · variable |
| event\_say · 8 | e.message:findi("mission") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Netuk_Phenzon.lua#L9) Groflah, Steadirt, Freeport, End, miserable, parchment, business, recover, require · request |
| event\_trade · 16 | Tattered Flier #18818 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Netuk_Phenzon.lua#L17) Innoruuk, returned, spread, proud, land • SummonItem Spell: Siphon Strength #15343 • Faction Dismal Rage #271 1 • Faction Knights of Truth #281 -5 • Faction Opal Darkbriar #296 1 • AddEXP 500 • GiveCash 0, 0, 6, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02117

**Nexvok Thirod** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Nexvok_Thirod.lua)

NPC candidates 10119

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Nexvok_Thirod.lua#L6) Nexvok, Dismal, Rage, Heneva, Konious, Zarn, People, Pietro, associates, services, provide, regular, course |
| event\_trade · 12 | Tattered Note #18854 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Nexvok_Thirod.lua#L13) thanks · gratitude • SummonItem Dark Stained Robe\* #13562 • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02118

**Olunea Miltin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Olunea_Miltin.lua)

NPC candidates 10016

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Olunea_Miltin.lua#L4) Try, Grub, Grog, patrons, supply, scare, fish, love · greeting, standing |
| event\_trade · 11 | Snapped Pole #13922 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Olunea_Miltin.lua#L12) stranger, another, seasons, afford, broken · gratitude • Faction The Freeport Militia #330 1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 • AddEXP 100 • GiveCash 50, 0, 0, 0 • SummonItem Fishing Pole #13100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02119

**Opal Darkbriar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Opal_Darkbriar.lua)

NPC candidates 10094

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Opal_Darkbriar.lua#L4) excuse, prefer, alone, leave, left · greeting, standing |
| event\_trade · 11 | Tattered Note #18742 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Opal_Darkbriar.lua#L12) Guild, welcome, let's, robe, work · greeting • SummonItem Dark Stained Robe\* #13562 • Faction Opal Darkbriar #296 100 • Faction Dismal Rage #271 25 • Faction The Dead #239 25 • Faction Dark Reflection #238 25 • Faction Bloodsabers #221 25 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02076

**Orc Centurion** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/10000.lua)

NPC candidates 10000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Large Crate of Mining Supplies #19930 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/10000.lua#L10) Arg • SummonItem Rough Blue Gem #19918 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02120

**Palana Willin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palana_Willin.lua)

NPC candidates 10165

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ready", 300000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palana_Willin.lua#L7) Nice, compositions, fine, hear, hope, meet · variable |
| event\_timer · 12 | e.timer == "ready" | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palana_Willin.lua#L13) cheerful, crowd • stop\_timer "ready" |
| event\_signal · 20 | SingASong == 1 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palana_Willin.lua#L21) Soon, Antonius, Bail, Qeynos, beautiful, favorite, ultimate, conquer, nothing · request, greeting • signal Sir\_Edwin\_Motte · 10199, 4 • signal Imxil\_Tbrow · 10012, 4 |
| event\_signal · 24 | SingASong == 2 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palana_Willin.lua#L25) Sir, Lucan, Off, Bayle, Freeport, citizens, crusade, charge, others, liked · directions, gratitude • signal Sir\_Edwin\_Motte · 10199, 3 |
| event\_signal · 27 | SingASong == 3 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palana_Willin.lua#L28) Joffrey, Clay, Qeynos, Packed, Off, Put, Dumped, favorite, special, former, freeze, killed · standing • signal Talym\_Shoontar · 10182, 5 |
| event\_signal · 30 | SingASong == 4 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palana_Willin.lua#L31) Life, Erudite, Hijinks, Seafarer, knowledge, lunches, schools, dreary, drinks • signal Sir\_Edwin\_Motte · 10199, 6 |
| event\_signal · 33 | SingASong == 5 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palana_Willin.lua#L34) Sir, Fear, Turgin, Under, encountered, buccaneer, harrassed, overseas, foolish · question |

## I02121

**Palatos Kynarn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palatos_Kynarn.lua)

NPC candidates 10112

**Inputs** · hail / captain / danaria sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palatos_Kynarn.lua#L4) \[captain\] · Can't, captain, dilemma, anyone, desire, person · question |
| event\_say · 5 | e.message:findi("captain") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palatos_Kynarn.lua#L6) establishment, fine |
| event\_say · 7 | e.message:findi("danaria sent me") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palatos_Kynarn.lua#L8) \[captain\] · Danaria, misguided, business, captain, discuss, working · standing |
| event\_trade · 15 | Capt. Orlin's Spiced Ale #13817 + Capt. Orlin's Spiced Ale #13817 + Capt. Orlin's Spiced Ale #13817 + Capt. Orlin's Spiced Ale #13817 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palatos_Kynarn.lua#L16) Ask, Unnnhh, Prexus, beacon, gnomes, build, drink, boat · request • [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palatos_Kynarn.lua#L17) Palatos, Svinal, Wyspin, Gnome, North, Freeport, drunkedness, merchant, advises, seek · directions • SummonItem Beacon Mount #12145 • Faction Craftkeepers #231 1 • Faction High Council of Erudin #266 1 • Faction High Guard of Erudin #267 1 • Faction Heretics #265 -1 • AddEXP 100 |
| event\_trade · 25 | Boat Beacon #13818 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palatos_Kynarn.lua#L26) Lenka, Stoutheart, captain, mething, little, thanks, money · request, gratitude • Faction Craftkeepers #231 1 • Faction High Council of Erudin #266 1 • Faction High Guard of Erudin #267 1 • Faction Heretics #265 -1 • AddEXP 200 • GiveCash 0, 0, 0, 1 |
| event\_trade · 34 | Ak'Anon's Portrait #12146 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Palatos_Kynarn.lua#L35) Wise, Farewell, decision, little, reward, large, deed · gratitude • Faction Craftkeepers #231 1 • Faction High Council of Erudin #266 1 • Faction High Guard of Erudin #267 1 • Faction Heretics #265 -1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02122

**Pietro Zarn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Pietro_Zarn.lua)

NPC candidates 10102

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Pietro_Zarn.lua#L6) Pietro, Zarn, Innoruuk, Begone, commoner, interest, nothing, expect, speaks · standing · variable |
| event\_trade · 12 | Tattered Note #18743 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Pietro_Zarn.lua#L13) Innoruuk, Hopefully, Hall, Truth, Wear, battlefields, wonderful, knights, appear, beyond · conflict • SummonItem Faded Crimson Tunic\* #13561 • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • AddEXP 100 |
| event\_trade · 20 | Bayle List #18825 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Pietro_Zarn.lua#L21) Dismal, Rage, welcomed, deal · request · variable • SummonItem Rage War Maul #12153 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02143

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/player.lua#L7) Miocaei, Herlsas, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I02123

**Quan Nektogo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Quan_Nektogo.lua)

NPC candidates 10125

**Inputs** · hail / forge / dismal knight boots / dismal knight bracer / dismal knight breastplate / dismal knight gauntlets / dismal knight greaves / dismal knight helm / dismal knight vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Quan_Nektogo.lua#L6) Sorry, Freeport, Militia, Coalition, Tradefolk, imposed, nothing, friend, moment, heavy · trade |
| event\_say · 7 | e.message:findi("forge") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Quan_Nektogo.lua#L8) Inside, Weapons, buildings, freeport, armor, sold · directions |
| event\_say · 9 | e.message:findi("dismal knight boots") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Quan_Nektogo.lua#L10) \[forge\] · Dismal, Knight, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Cat, Pelts, Large, Leaf • SummonItem Crude Boot Mold #19634 |
| event\_say · 12 | e.message:findi("dismal knight bracer") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Quan_Nektogo.lua#L13) \[forge\] · Dismal, Knight, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Cat, Pelt, Leaf, Scarab, Sternite • SummonItem Crude Bracer Mold #19632 |
| event\_say · 15 | e.message:findi("dismal knight breastplate") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Quan_Nektogo.lua#L16) \[forge\] · Dismal, Knight, Breastplate, Water, Flask, Crude, Mold, Iron, Medium, Quality, Cat, Pelt, Giant, Leaf • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 18 | e.message:findi("dismal knight gauntlets") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Quan_Nektogo.lua#L19) \[forge\] · Dismal, Knight, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Cat, Pelt, Leaf, Scarab • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 21 | e.message:findi("dismal knight greaves") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Quan_Nektogo.lua#L22) \[forge\] · Dismal, Knight, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Cat, Pelts, Large, Leaf • SummonItem Crude Greaves Mold #19636 |
| event\_say · 24 | e.message:findi("dismal knight helm") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Quan_Nektogo.lua#L25) \[forge\] · Dismal, Knight, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Cat, Pelt, Large, Leaf, Scarab • SummonItem Crude Helm Mold #19631 |
| event\_say · 27 | e.message:findi("dismal knight vambraces") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Quan_Nektogo.lua#L28) \[forge\] · Dismal, Knight, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Cat, Pelt, Large • SummonItem Crude Vambrace Mold #19635 |
| event\_trade · 36 | Sharpened Dismal Long Sword #19928 + Giant Rattlesnake Skin #19852 | [L37 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Quan_Nektogo.lua#L37) rattlesnake, substance, fashions, polishes, enemies • SummonItem Dismal Rage Long Sword #19940 • AddEXP 100 |
| event\_trade · 41 | Note to Quan Nektogo #19845 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Quan_Nektogo.lua#L42) \[dismal knight helm / dismal knight bracer / dismal knight gauntlets / dismal knight boots / dismal knight vambraces / dismal knight greaves / dismal knight breastplate\] · Sorry, Gunex, You'll, Mail, Assembly, Kit, breastplate, associate, construct, gauntlets, materials • SummonItem Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02124

**Raltur Caliskon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Raltur_Caliskon.lua)

NPC candidates 10100

**Inputs** · hail / serve innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Raltur_Caliskon.lua#L4) \[serve Innoruuk\] · Innoruuk, Soon, Dismal, Rage, Freeport, numbers, rampant, streets, welcome, within · greeting · variable |
| event\_say · 5 | e.message:findi("serve innoruuk") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Raltur_Caliskon.lua#L6) \[from the Shrine of Innoruuk\] · Wise, Dismal, Rage, Teir, Dal, Ours, Freeport, Militia, Sir, Lucan, Shrine, Innoruuk, Little, incompetence · request, directions, standing |
| event\_trade · 13 | Note #18822 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Raltur_Caliskon.lua#L14) \[mission\] · Antonius, Bayle, Knights, Truth, Dismal, Rage, Sir, Lucan, Lere, Innoruuk, infiltrators, shadowknight, alliance, pathetic • Faction Opal Darkbriar #296 1 • Faction Dismal Rage #271 1 • Faction Knights of Truth #281 -3 • AddEXP 5000 • GiveCash 0, 2, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02125

**Rigg Nostra** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rigg_Nostra.lua)

NPC candidates 10128

**Inputs** · crate of pickhead / bundle of hardwood shafts

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("crate of pickhead") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rigg_Nostra.lua#L6) Grendig, Coalition, Tradefolk, Freeport, Inn, South, Gate, Kaladim, registered, convince', peddling, recently, arrived · directions |
| event\_say · 7 | e.message:findi("bundle of hardwood shafts") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rigg_Nostra.lua#L8) Jimble, Woodentoe, Freeport, Commonlands, Rivervale, Coalition, Tradefolk, occasionally, woodcrafts, convince', direction, traveling · directions |
| event\_trade · 15 | Bent Playing Card #19917 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rigg_Nostra.lua#L16) \[crate of pick heads / bundle of hardwood shafts\] · Excellent, Coalition, assistance, associate, collected, delivery, hardwood · request |
| event\_trade · 17 | Bundle of Hardwood Staves #19931 + Crate of Pick Axe Heads #19929 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rigg_Nostra.lua#L18) behind, fellow, thanks, crate, hand · gratitude · variable • SummonItem Large Crate of Mining Supplies #19930 • spawn2 Orc\_Centurion · 10000, 0, 0, -144, -456, -52, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02126

**Rolfic Gohar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rolfic_Gohar.lua)

NPC candidates 10184

**Inputs** · hail / forge / dismal warrior breastplate / dismal warrior helm / dismal warrior bracer / dismal warrior gauntlet / dismal warrior boot / dismal warrior vambrace / dismal warrior greave

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rolfic_Gohar.lua#L6) struggling, merchant, purchase, trinkets, amongst · question |
| event\_say · 7 | e.message:findi("forge") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rolfic_Gohar.lua#L8) freeport, forges · directions |
| event\_say · 9 | e.message:findi("dismal warrior breastplate") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rolfic_Gohar.lua#L10) \[forge\] · Dismal, Warrior, Breastplate, Water, Flask, Crude, Mold, Iron, Coyote, Pelt, Dune, Tarantula, Thorax, Abdomen • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 12 | e.message:findi("dismal warrior helm") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rolfic_Gohar.lua#L13) \[forge\] · Dismal, Warrior, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Desert, Tarantula, Eyes • SummonItem Crude Helm Mold #19631 |
| event\_say · 15 | e.message:findi("dismal warrior bracer") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rolfic_Gohar.lua#L16) \[forge\] · Dismal, Warrior, Mail, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Dune, Spiderling • SummonItem Crude Bracer Mold #19632 |
| event\_say · 18 | e.message:findi("dismal warrior gauntlet") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rolfic_Gohar.lua#L19) \[forge\] · Dismal, Warrior, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Coyote, Pelt, Dune, Spiderling • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 21 | e.message:findi("dismal warrior boot") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rolfic_Gohar.lua#L22) \[forge\] · Dismal, Warrior, Mail, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Coyote, Pelts, Dune • SummonItem Crude Bracer Mold #19632 |
| event\_say · 24 | e.message:findi("dismal warrior vambrace") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rolfic_Gohar.lua#L25) \[forge\] · Dismal, Warrior, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Coyote, Pelt, Desert • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 27 | e.message:findi("dismal warrior greave") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rolfic_Gohar.lua#L28) \[forge\] · Dismal, Warrior, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Coyote, Pelts, Desert, Tarantula • SummonItem Crude Greaves Mold #19636 |
| event\_trade · 36 | Sealed Letter #26644 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Rolfic_Gohar.lua#L37) \[dismal warrior helm / dismal warrior bracer / dismal warrior gauntlets / dismal warrior boots / dismal warrior vambraces / dismal warrior greaves / dismal warrior breastplate\] · Mail, Assembly, Kit, construction, breastplate, affordable, construct, endeavors • SummonItem Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02127

**Saxarivza Zaxun** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Saxarivza_Zaxun.lua)

NPC candidates 10040

**Inputs** · hail / devoted to innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Saxarivza_Zaxun.lua#L6) \[devoted to Innoruuk devoted to Innoruuk\] · Salutations, High, Priest, Perrir, Innoruuk, Spires, followers, hierarchy, brother, devoted, among · directions, question · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Saxarivza_Zaxun.lua#L6) Innoruuk, devoted |
| event\_say · 7 | e.message:findi("devoted to innoruuk") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Saxarivza_Zaxun.lua#L8) Neriak, Spires, Innoruuk, Perrir, presence, requests, brother, inform, note · request · variable • SummonItem Note of Recommendation #18148 |
| eq.reject\_say · 15 | random\_result == 1 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Saxarivza_Zaxun.lua#L16) Slime, common, didn't, temper, sewer, speak |
| eq.reject\_say · 17 | random\_result == 2 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Saxarivza_Zaxun.lua#L18) breath · standing, conflict, question |
| eq.reject\_say · 19 | random\_result == 3 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Saxarivza_Zaxun.lua#L20) Leave, blithering, decide, myself, tongue, wonder · directions, standing, conflict, question |
| eq.reject\_say · 21 | otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Saxarivza_Zaxun.lua#L22) talking, refuse, novel, lump · standing |

## I02128

**Sir Artanis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Sir_Artanis.lua)

**Inputs** · befallen

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("befallen") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Sir_Artanis.lua#L7) Valeron, Dushire, Norrath, Knights, Truth, directly, monster, putting, someday, swiftly · request, directions |
| event\_trade · 14 | Scroll of the Burning Dead #18474 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Sir_Artanis.lua#L15) Marr, Burning, Dead, Marnek, stopped, blade · directions, question |
| event\_trade · 16 | Ghostly Bridle #31492 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Sir_Artanis.lua#L17) valiant, beyond, horses, master, grave • SummonItem Bridle of Sir Ariam #31496 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02129

**Sir Edwin Motte** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Sir_Edwin_Motte.lua)

NPC candidates 10199

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Sir_Edwin_Motte.lua#L3) Sir, Edwin, Motte, Freeport, championship, eradicator, creatures, encounter, greatness · greeting · variable |
| event\_signal · 8 | e.signal == 1 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Sir_Edwin_Motte.lua#L9) Let's, political, revelry, jests |
| event\_signal · 10 | e.signal == 3 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Sir_Edwin_Motte.lua#L11) Sir, Lucan, nobility |
| event\_signal · 12 | e.signal == 4 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Sir_Edwin_Motte.lua#L13) Antonius, supreme, fought, virtue, bayle, side |
| event\_signal · 14 | e.signal == 6 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Sir_Edwin_Motte.lua#L15) Bloody, fellows, can't, down, grog, keep |

## I02077

**SirensBane** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/10183.lua)

NPC candidates 10183

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 1 | set\_proximity xloc - 40, xloc + 40, yloc - 40, yloc + 40 |
| event\_enter · - | — | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/10183.lua#L12) another, spirit, moves, land |

## I02130

**Soulbinder Grunson** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Soulbinder_Grunson.lua)

NPC candidates 10191

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02131

**Talym Shoontar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Talym_Shoontar.lua)

NPC candidates 10182

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Talym_Shoontar.lua#L3) hope, hunt · hunt, greeting · variable |
| event\_signal · 8 | e.signal == 1 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Talym_Shoontar.lua#L9) troll's, breath, girly, stank, kind · question |
| event\_signal · 10 | e.signal == 5 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Talym_Shoontar.lua#L11) Can't, carry, stage, lass, left, tune · question |

## I02132

**Tohsan Hallard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tohsan_Hallard.lua)

NPC candidates 10053

**Inputs** · hail / special offer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tohsan_Hallard.lua#L4) \[special offer\] · Hallard's, Commonlands, littering, obtained, begging, special, weapons · directions, greeting, trade |
| event\_say · 5 | e.message:findi("special offer") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tohsan_Hallard.lua#L6) Highpass, Hold, returned, lottery, pieces, silver, ticket · trade |
| event\_trade · 13 | Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tohsan_Hallard.lua#L14) Highpass, promised, season's, lottery, mention, course · trade • SummonItem pool Lottery Ticket # 14350 #12264 \| Lottery Ticket # 14001 #12265 \| Lottery Ticket # 15600 #12261 \| Lottery Ticket # 15601 #12262 \| Lottery Ticket # 15602 #12263 \| Lottery Ticket # 16568 #12266 • Faction Coalition of Tradefolk #229 1 • Faction Knights of Truth #281 1 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 1 • AddEXP 200 • GiveCash 0, 3, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02133

**Tovan Tenlah** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tovan_Tenlah.lua)

NPC candidates 10154

**Inputs** · hail / gear / next task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tovan_Tenlah.lua#L6) \[gear / line of work\] · Nestrals, employees, necessary, outfitted, suppose, people · question |
| event\_say · 7 | e.message:findi("gear") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tovan_Tenlah.lua#L8) \[next task\] · Verona, Rankin, outfitted, clothing, tailored, traders, inform · request • SummonItem Note to Verona Rankin #19846 |
| event\_say · 10 | e.message:findi("next task") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tovan_Tenlah.lua#L11) Ready, Outside, Freeports, South, Rigg, Nostra, Coalition, Tradefolk, Freeport, Militia, instructions, intermediary, associates, carefully · request, directions, question • SummonItem Bent Playing Card #19917 |
| event\_trade · 19 | Rough Blue Gem #19918 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tovan_Tenlah.lua#L20) Sharpen, Verona, Rankin, rattlesnake, dagger, skin • SummonItem Faceted Blue Gem #19919 • SummonItem Dull Coalition Dirk #19920 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02075

**Translocator Setikan** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/%2523Translocator_Setikan.lua)

NPC candidates 10155

**Inputs** · hail / ocean of tears

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/%2523Translocator_Setikan.lua#L3) \[Ocean of Tears Ocean of Tears\] · Academy, Arcane, Sciences, Ocean, Tears, investigate, companion, transport, meantime, problems · directions, greeting · variable • [L3 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/%2523Translocator_Setikan.lua#L3) Ocean, Tears |
| event\_say · 4 | e.message:findi("ocean of tears") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/%2523Translocator_Setikan.lua#L5) See source |

## I02134

**Trolon Lightleer** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Trolon_Lightleer.lua)

NPC candidates 10141

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ready", 300000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Trolon_Lightleer.lua#L7) Trolon, Lightleer, Harmonizer, playing, order, soon, soul · greeting |
| event\_timer · 12 | e.timer == "ready" | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Trolon_Lightleer.lua#L13) cheerful, crowd • stop\_timer "ready" |
| event\_signal · 20 | SingASong == 1 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Trolon_Lightleer.lua#L21) Here's, Sir, Lucan, Looking, Freeport, remember, fights, rulers, leave, ruler · hunt, gratitude, standing |
| event\_signal · 22 | SingASong == 2 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Trolon_Lightleer.lua#L23) Stand, Feel, Becausee, Norrath, You're, Don't, Freeport, separated, thinking, together, enjoyed, friend · question • signal Sir\_Edwin\_Motte · 10199, 1 • signal Talym\_Shoontar · 10182, 1 |

## I02135

**Tykar Renlin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tykar_Renlin.lua)

NPC candidates 10164, 10157

**Inputs** · lucan / hail / zimel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("lucan") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tykar_Renlin.lua#L4) Zimel, begging, friend, jailed, merely, ruler |
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tykar_Renlin.lua#L6) coppers, thirsty, spare, soul · question |
| event\_say · 7 | e.message:findi("zimel") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tykar_Renlin.lua#L8) Zimel, Maybe, uncertain, parched, flavor, friend, loosen · question |
| event\_trade · 17 | Drom's Champagne #13829 + Drom's Champagne #13829 + Drom's Champagne #13829 + Drom's Champagne #13829 |  |
| event\_trade · 20 | Drom's Champagne #13829 + Drom's Champagne #13829 + Drom's Champagne #13829 |  |
| event\_trade · 22 | Drom's Champagne #13829 + Drom's Champagne #13829 |  |
| event\_trade · 24 | Drom's Champagne #13829 |  |
| event\_trade · 28 | champagne \> 0 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tykar_Renlin.lua#L30) Oooh, Maybe, another, almost, loose, taste, trick |
| event\_trade · 35 | morechampagne == 1 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Tykar_Renlin.lua#L36) Zimel, Freeport, Militia, released, blanket, reached, beggar, fellow · request, question • SummonItem Bunker Cell #1 #12196 • AddEXP 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02136

**Venox Tarkog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Venox_Tarkog.lua)

NPC candidates 10098

**Inputs** · hail / innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Venox_Tarkog.lua#L4) \[Innoruuk\] · Dismal, Rage, Innoruuk, disposal, priests, release, welcome, shrine · greeting |
| event\_say · 5 | e.message:findi("innoruuk") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Venox_Tarkog.lua#L6) Prince, Hate, Innoruuk, Pietro, Zarn, Dismal, Rage, understand, beliefs, someone, better, create |
| event\_trade · 13 | Tattered Note #18744 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Venox_Tarkog.lua#L14) Dismal, Rage, Put, Prince, Hate, Innoruuk, Destroy, introduce, follower, together, belongs, oppose · hunt, directions • SummonItem Faded Crimson Tunic\* #13561 • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02137

**Verona Rankin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Verona_Rankin.lua)

NPC candidates 10129

**Inputs** · hail / boot / bracer / cap / glove / legging / sleeve / tunic / silk thread

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Verona_Rankin.lua#L6) Coalition, Tradefolk, Tovan, Tenlah, employee, suggest, excuse, speak, work |
| event\_say · 7 | e.message:findi("boot") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Verona_Rankin.lua#L8) \[silk thread\] · Coalition, Trader, Boots, Curing, Kit, Tattered, Boot, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 11 | e.message:findi("bracer") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Verona_Rankin.lua#L12) \[silk thread\] · Coalition, Trader, Bracer, Curing, Kit, Tattered, Wristband, Pattern, components, spiderling, necessary, combine, require • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 15 | e.message:findi("cap") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Verona_Rankin.lua#L16) \[silk thread\] · Coalition, Trader, Cap, Curing, Kit, Tattered, Coif, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonItem Tattered Cap Pattern #19555 |
| event\_say · 19 | e.message:findi("glove") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Verona_Rankin.lua#L20) \[silk thread\] · Coalition, Trader, Gloves, Curing, Kit, Tattered, Glove, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 23 | e.message:findi("legging") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Verona_Rankin.lua#L24) \[silk thread\] · Coalition, Trader, Leggings, Curing, Kit, Tattered, Pant, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 27 | e.message:findi("sleeve") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Verona_Rankin.lua#L28) \[silk thread\] · Coalition, Trader, Sleeves, Curing, Kit, Tattered, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 31 | e.message:findi("tunic") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Verona_Rankin.lua#L32) \[silk thread\] · Coalition, Trader, Tunic, Curing, Kit, Tattered, Pattern, rattlesnake, components, necessary, tarantula, combine • SummonItem Tattered Tunic Pattern #19556 |
| event\_say · 35 | e.message:findi("silk thread") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Verona_Rankin.lua#L36) 2, Spiderling, Silk, tailor, thread, town · directions |
| event\_trade · 43 | Note to Verona Rankin #19846 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Verona_Rankin.lua#L44) \[Gloves / Boots / Bracer / Cap / Leggings / Sleeves / Tunic\] · Tovan, Use, Curing, Kit, Coalition, Trader, Gloves, Boots, Bracer, Cap, Leggings, Sleeves, Tunic, construct · question • QuestReward Curing Kit #17125 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 46 | Faceted Blue Gem #19919 + Sharpened Coalition Dirk #19925 + Rattlesnake Skin #19850 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Verona_Rankin.lua#L47) Innoruuk, followers, yourself, proven, worthy, cause · request, standing • SummonItem Coalition Trader Dirk #19937 • Faction Coalition of TradeFolk III #5015 1 • Faction Coalition of Tradefolk #229 1 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02138

**Vesagar Nekio** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Vesagar_Nekio.lua)

NPC candidates 10097

**Inputs** · hail / cure poison / cure disease / require healing / cure poison \| cure disease \| require healing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Vesagar_Nekio.lua#L8) \[cure poison / cure disease / require healing\] · Vesagar, Nekio, Innoruuk, disease, healing, require, servant, welcome · greeting |
| event\_say · 9 | e.message:findi("cure poison") and fac \<= 5 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Vesagar_Nekio.lua#L10) Ally, Dismal, Rage, poison, free • CastSpell 203, player.ID |
| event\_say · 12 | e.message:findi("cure disease") and fac \<= 5 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Vesagar_Nekio.lua#L13) Ally, Dismal, Rage, disease, free • CastSpell 213, player.ID |
| event\_say · 15 | e.message:findi("require healing") and fac \<= 5 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Vesagar_Nekio.lua#L16) 10, wounds, coins, hands, gold, palm · trade |
| event\_say · 17 | (e.message:findi("cure poison") or e.message:findi("cure disease") or e.message:findi("require healing")) and fac \> 5 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Vesagar_Nekio.lua#L18) Blasphemer, Dismal, Rage, Run, ally, legs |
| event\_trade · 24>25 | gold 10 → player:GetFaction(NPC) \<= 5 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Vesagar_Nekio.lua#L26) Prince, Hate, heavier, pockets, having, proven, wounds · trade • CastSpell 17, player.ID |
| event\_trade · 24>28 | gold 10 → otherwise | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Vesagar_Nekio.lua#L29) Blasphemer, Dismal, Rage, Run, ally, legs • GiveCash 0, 0, 10, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02139

**Wenden Blackhammer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Wenden_Blackhammer.lua)

NPC candidates 10116

**Inputs** · hail / repaired / unjeweled dragon head hilt / Severely Damaged Dragon Head Hilt / hilt / golem / rejesiam

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | player:Class() == "Warrior" → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Wenden_Blackhammer.lua#L7) specific, busy · question |
| event\_say · 5>8 | player:Class() == "Warrior" → e.message:findi("repaired") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Wenden_Blackhammer.lua#L9) repaired, hilt, i'll |
| event\_say · 5>10 | player:Class() == "Warrior" → e.message:findi("unjeweled dragon head hilt") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Wenden_Blackhammer.lua#L11) different, expensive, settings, whatever, forever · request |
| event\_say · 5>12 | player:Class() == "Warrior" → e.message:findi("Severely Damaged Dragon Head Hilt") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Wenden_Blackhammer.lua#L13) materials, material, powerful, rejesiam, easily · directions |
| event\_say · 5>14 | player:Class() == "Warrior" → e.message:findi("hilt") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Wenden_Blackhammer.lua#L15) \[repaired\] · repaired, knowing, hilts, made · question |
| event\_say · 5>16 | player:Class() == "Warrior" → e.message:findi("golem") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Wenden_Blackhammer.lua#L17) constructions, powerful, magical, center, golems · directions |
| event\_say · 5>18 | player:Class() == "Warrior" → e.message:findi("rejesiam") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Wenden_Blackhammer.lua#L19) Rejesiam, Kunark, Mentrax, Mountainbone, Wenden, particularly, mountains, fortress, frontier, mountain · directions |
| event\_trade · 27 | Unjeweled Dragon Head Hilt #20668 + Diamond #10037 + Black Sapphire #10036 + Jacinth #10053 | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Wenden_Blackhammer.lua#L28) Wenden, That's, impressive, strangely, familiar, material, pressing • SummonItem Jeweled Dragon Head Hilt #20671 • AddEXP 1000 |
| event\_trade · 32 | Severely Damaged Dragon Head Hilt #20669 + Rejesiam Ore #20666 + Ball of Everliving Golem #20677 | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Wenden_Blackhammer.lua#L33) resonance, balance, bending, handing, shaping • SummonItem Finely Crafted Dragon Head Hilt #20672 • AddEXP 1000 |
| event\_trade · 37 | Severely Damaged Dragon Head Hilt #20669 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Wenden_Blackhammer.lua#L38) materials, material, powerful, rejesiam, severely · directions, question • SummonItem Severely Damaged Dragon Head Hilt #20669 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02140

**Xelha Nevagon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Xelha_Nevagon.lua)

NPC candidates 10093

**Inputs** · hail / assist the great xelha

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| xelha\_faction · - | — | Faction Dismal Rage #271 1 |
| xelha\_faction · - | — | Faction Knights of Truth #281 -1 |
| xelha\_faction · - | — | Faction Opal Darkbriar #296 1 |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Xelha_Nevagon.lua#L14) \[assist the great Xelha\] · Xelha, Nevagon, necromancer, apprentice, recruit, waiting, assist · question |
| event\_say · 15>16 | e.message:findi("assist the great xelha") → fac \<= 4 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Xelha_Nevagon.lua#L17) Fantastic, Stick, Fetch, Xelha, Begone, components, spiderling, following, collect, quickly · request, standing, question |
| event\_say · 15>18 | e.message:findi("assist the great xelha") → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Xelha_Nevagon.lua#L19) talking, refuse, novel, lump · standing |
| event\_trade · 28 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Xelha_Nevagon.lua#L29) Excellent, Innoruuk, Continue, favorably, service, caused, helper, little • xelha\_faction xelha\_faction e • AddEXP 20 • GiveCash 0, 0, 1, 0 |
| event\_trade · 34 | fac \<= 4 and Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Xelha_Nevagon.lua#L35) Bah, Innoruuk, knowledge, summoning, complete, current, mixture · gratitude • SummonItem pool Spell: Cavorting Bones #15338 \| Spell: Reclaim Energy #15331 • xelha\_faction xelha\_faction e • AddEXP 40 • GiveCash 0, 5, 0, 0 |
| event\_trade · 41 | fac \<= 4 and Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Xelha_Nevagon.lua#L42) Let's, Xelha, Xelha's, Sparkler, cyclops, neither, serving, really, reward · request, gratitude, standing • SummonItem Xelha's Sparkler #12247 • xelha\_faction xelha\_faction e • AddEXP 60 • GiveCash 0, 3, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02141

**Zenita D-Rin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zenita_D-Rin.lua)

NPC candidates 10153, 10113

**Inputs** · hail / lens / play a game of chance / fight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zenita_D-Rin.lua#L4) realized, whelps, waste, chat, love · greeting |
| event\_say · 5 | e.message:findi("lens") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zenita_D-Rin.lua#L6) \[fight / play a game of chance\] · Spare, Lens, Zenita, chance, obtain, fight, game, play · directions |
| event\_say · 7 | e.message:findi("play a game of chance") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zenita_D-Rin.lua#L8) King, Naythox, Innoruuks, Kiss, Death, Chops, Hops, Spare, Lens, barkeep, bottle, rather, return, simple · request, directions, trade, conflict |
| event\_say · 9 | e.message:findi("fight") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zenita_D-Rin.lua#L10) Darn, hoping, fight, hear, word • attack player.Name |
| event\_trade · 18 | King Card #22298 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zenita_D-Rin.lua#L19) Spare, Lens, thought, square, sight, deck, fair • SummonItem Telescope Lens #13279 • AddEXP 500 |
| event\_trade · 23 | Innoruuk's Kiss of Death #13121 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zenita_D-Rin.lua#L24) pulled, card • SummonItem pool Castle Card #22293 \| Beggar Card #22294 \| Joker Card #22295 \| Wild Card #22296 \| Queen Card #22297 \| King Card #22298 \| Knight Card #22299 |
| event\_trade · 26 | Knight Card #22299 or Queen Card #22297 or Wild Card #22296 or Beggar Card #22294 or Castle Card #22293 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zenita_D-Rin.lua#L27) Bad, aren't, beggar, strong, suits, lose · variable |
| event\_trade · 28 | Joker Card #22295 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zenita_D-Rin.lua#L29) represents, yourself, drawn, best, card · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02142

**Zhem Xecia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zhem_Xecia.lua)

NPC candidates 10095

**Inputs** · hail / serve the dismal rage / further instruction

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zhem_Xecia.lua#L6) \[serve the Dismal Rage\] · Dismal, Rage, meaningless, clerics, looking, suggest, banter · directions, question |
| event\_say · 7 | e.message:findi("serve the dismal rage") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zhem_Xecia.lua#L8) \[further instruction\] · Dismal, Rage, Norrath, Jerra, Renlock, instruction, creatures, obtaining, outfitted, familiar · request • SummonItem Note to Jerra Renlock #19844 |
| event\_say · 10 | e.message:findi("further instruction") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zhem_Xecia.lua#L11) Dismal, Rage, Sentries, Passion, Ulia, Yovar, Freeport, Seek, attempting, arrogance, insidious, believed, citizens · request, directions, warning, question |
| event\_trade · 18 | Ulia Yovar's Head #19933 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freporte/Zhem_Xecia.lua#L19) Dismal, Rage, stronger, reward, makes, work · request, gratitude · variable • SummonItem Dismal Rage Flail #19939 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

