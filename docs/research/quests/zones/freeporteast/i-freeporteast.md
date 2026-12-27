# freeporteast · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a prisoner](#i01994) · [Armorer Dellin](#i01907) · [Artisan Vivian Selgan](#i01908) · [Beur Tenlah](#i01909) · [Branis Noolright](#i01910) · [Brena Donyld](#i01911) · [Brina Foxtripper](#i01912) · [Bronto Thudfoot](#i01913) · [Brunar Rankin](#i01914) · [Brutol Rhaksen](#i01915) · [Cain Darkmoore](#i01916) · [Captain Hazran](#i01917) · [Cartographer Piri](#i01918) · [Caskin Marsheart](#i01919) · [Driana Poxsbourne](#i01920) · [Elisi Nasin](#i01921) · [Exterminator Larkey](#i01922) · [Exterminator Qalantir](#i01923) · [Fabian](#i01924) · [Felisity Starbright](#i01925) · [Gartrog Smitehammer](#i01926) · [Giz Dinree](#i01927) · [Gregor Nasin](#i01928) · [Gren Frikniller](#i01929) · [Grendig](#i01930) · [Groflah Steadirt](#i01931) · [Guard Alayle](#i01932) · [Guard Bribbely](#i01933) · [Guard Jup](#i01934) · [Gunex Eklar](#i01935) · [Harkin Duskfoot](#i01936) · [Heneva Jexsped](#i01937) · [Ikthar Fireheart](#i01938) · [Imxil Tbrow](#i01939) · [Innkeep Nasumi](#i01940) · [Innkeep Paggie](#i01941) · [Innkeep Rastle](#i01942) · [Jasmine Yiur](#i01943) · [Jerra Renlock](#i01944) · [Jheron Felkis](#i01945) · [Joffin Sinclay](#i01946) · [Joshua](#i01947) · [Jyle Windshot](#i01948) · [Kargek Redblade](#i01949) · [Konious Eranon](#i01950) · [Krazen Loosh](#i01951) · [Larn Brugal](#i01952) · [Lenka Stoutheart](#i01953) · [Linadian](#i01954) · [Lozani](#i01955) · [Lunce Nasin](#i01956) · [Lythe Songbird](#i01957) · [Marus Kemson](#i01958) · [Marv Orilis](#i01959) · [Miocaei Herlsas](#i01960) · [Nashia Lanseb](#i01961) · [Nesin Tapper](#i01962) · [Nestral TGaza](#i01963) · [Netuk Phenzon](#i01964) · [Nexvok Thirod](#i01965) · [Olunea Miltin](#i01966) · [Opal Darkbriar](#i01967) · [Palatos Kynarn](#i01968) · [peasant woman](#i01995) · [Pietro Zarn](#i01969) · [Plagus Ladeson](#i01970) · [player](#i01996) · [Quan Nektogo](#i01971) · [Raltur Caliskon](#i01972) · [Rolfic Gohar](#i01973) · [Saxarivza Zaxun](#i01974) · [Sir Artanis](#i01975) · [Sir Lucan D-Lere](#i01976) · [Soulbinder Grunson](#i01977) · [Sten Harnak](#i01978) · [Talym Shoontar](#i01979) · [The Seaking](#i01906) · [Toala Nehron](#i01980) · [Tohsan Hallard](#i01981) · [Ton Twostring](#i01982) · [Tovan Tenlah](#i01983) · [Toxdil](#i01984) · [Translocator Setikan](#i01905) · [Trithalis Leredar](#i01985) · [Tykar Renlin](#i01986) · [Venox Tarkog](#i01987) · [Verona Rankin](#i01988) · [Vesagar Nekio](#i01989) · [Wenden Blackhammer](#i01990) · [Xelha Nevagon](#i01991) · [Zenita D-Rin](#i01992) · [Zhem Xecia](#i01993)

## I01994

**a prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/a_prisoner.lua)

NPC candidates 382099

**Inputs** · hail / ariska zimel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "goog", 150000 |
| event\_timer · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/a_prisoner.lua#L8) Biggle, Goggle, Tiggle, Bog, Goo, bumble, ahhhh, unngh, froo · variable |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/a_prisoner.lua#L13) Aaaarghhh, Buggl, Figgle, fump, gump |
| event\_say · 14 | e.message:findi("ariska zimel") | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/a_prisoner.lua#L15) deeply, stares, eerie, eyes |
| event\_trade · 22 | Bunker Cell #1 #12196 + Bog Juice #16581 + Edible Goo #13498 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/a_prisoner.lua#L23) Bog, Goo, Blanket • [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/a_prisoner.lua#L24) Bog, Goo, Blanket • [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/a_prisoner.lua#L25) Hide, Travel, Tunaria's, corridor, clue, lerk, safe · directions • SummonItem H. K. 102 #12143 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01907

**Armorer Dellin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Armorer_Dellin.lua)

NPC candidates 382223

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Armorer_Dellin.lua#L8) Militia, Armory, Token, Toll, Gate, Commonlands, Guard, Valon, initiated, reserve, suggest, member, speak · greeting |
| event\_trade · 15 | player:GetFaction(NPC) \> 4 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Armorer_Dellin.lua#L16) Freeport, Militia, reserves, yourself, proven, join |
| event\_trade · 17 | Militia Armory Token #12273 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Armorer_Dellin.lua#L18) Freeport, Militia, Sir, Lucan, Remember, North, questions, commands, decision, wherever, require · directions, greeting • SummonItem Reserve Militia Tunic #3097 • Faction The Freeport Militia #330 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Knights of Truth #281 -30 • Faction Priests of Marr #362 -30 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01908

**Artisan Vivian Selgan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Artisan_Vivian_Selgan.lua)

NPC candidates 382103

**Inputs** · hail / kind / trust / interested / symbols

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Artisan_Vivian_Selgan.lua#L11) \[kind\] · Artisan, Vivian, Selgan, Wanted, brings, round, kind, says · greeting, question · variable |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("kind") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Artisan_Vivian_Selgan.lua#L13) \[trust\] · Artisan, Vivian, Selgan, Aye, Seems, Folks, okay--dwarves, fight--but, protection, distrust, plotting · standing |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("trust") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Artisan_Vivian_Selgan.lua#L15) \[interested / symbols\] · Artisan, Vivian, Selgan, Aye, Hmm, Can't, interested, scholarly, blabbing, business, military · standing, question |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("interested") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Artisan_Vivian_Selgan.lua#L17) Artisan, Vivian, Selgan, Excellent, Souther, Desert, Commonlands, cutthroat, materials, insignia, raw-hide, binding · request |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("symbols") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Artisan_Vivian_Selgan.lua#L19) Artisan, Vivian, Selgan, Fetch, Though, During, consistency, impressions, inspiration, impression, reinforce · request, directions |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Artisan_Vivian_Selgan.lua#L23) Artisan, Vivian, Selgan, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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

## I01909

**Beur Tenlah** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Beur_Tenlah.lua)

NPC candidates 382197

**Inputs** · hail / dwarven ale

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Beur_Tenlah.lua#L4) \[dwarven ale\] · Heya, Kinda, dwarven, thirsty, little, makes, night · question · variable |
| event\_say · 5 | e.message:findi("dwarven ale") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Beur_Tenlah.lua#L6) Ahhh, Dwarven, Harkin, diggers, little, shower, stinky, gotta · question |
| event\_signal · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Beur_Tenlah.lua#L12) Heh, Bwa, reminds, armpit, haha, home |
| event\_trade · 18 | Dwarven Ale #13036 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Beur_Tenlah.lua#L20) Whatta, Bah, Maybe, Bwahaha, sometime, anyways, stones, thanks, turtle · gratitude, trade, question • AddEXP 100 • signal Harkin\_Duskfoot · 382194, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01910

**Branis Noolright** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Branis_Noolright.lua)

NPC candidates 382124

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Branis_Noolright.lua#L3) Sit, playing, drink, soon |
| event\_signal · - | — | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Branis_Noolright.lua#L9) Here's, Sir, Lucan, Looking, Freeport, remember, fights, rulers, leave, ruler · hunt, gratitude, standing |
| event\_signal · - | — | DoAnim 58 |

## I01911

**Brena Donyld** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Brena_Donyld.lua)

NPC candidates 382068

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01912

**Brina Foxtripper** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Brina_Foxtripper.lua)

NPC candidates 382072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01913

**Bronto Thudfoot** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Bronto_Thudfoot.lua)

NPC candidates 382254

**Inputs** · hail / see the rogue / silhouette

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Bronto_Thudfoot.lua#L3) Seeing, conversation, joined, doin', round · trade |
| event\_say · 4 | e.message:findi("see the rogue") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Bronto_Thudfoot.lua#L5) \[silhouette\] · silhouette, anything, remember, smelled, baking |
| event\_say · 6 | e.message:findi("silhouette") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Bronto_Thudfoot.lua#L7) Yeah, silhouette, brawny, looked, surely, short |
| event\_signal · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Bronto_Thudfoot.lua#L12) Stay, taking, clear, sides, young, boss |

## I01914

**Brunar Rankin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Brunar_Rankin.lua)

NPC candidates 382013

**Inputs** · hail / steal from lenka

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Brunar_Rankin.lua#L8) Maybe, adventurer, fisherman, exciting, treasure, someday · question |
| event\_say · 9 | e.message:findi("steal from lenka") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Brunar_Rankin.lua#L10) Poor, Repi, fisherman, children, accuse, copper, humble · request, trade, standing, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 20 | e.wp == 13 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Brunar_Rankin.lua#L21) Gregor, catch, today • signal Gregor\_Nasin · 382135, 1 |
| event\_waypoint\_arrive · 23 | e.wp == 34 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Brunar_Rankin.lua#L24) lovely |

## I01915

**Brutol Rhaksen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Brutol_Rhaksen.lua)

NPC candidates 382225

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Brutol_Rhaksen.lua#L6) Brutol, Rhaksen, Commander, Dismal, Rage, warriors, serve, down, puny · greeting |
| event\_trade · 12 | Tattered Note #18857 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Brutol_Rhaksen.lua#L13) East, Freeport, journeys, warriors, welcome, guild · request, directions, greeting • SummonItem Faded Crimson Tunic\* #13561 • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01916

**Cain Darkmoore** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cain_Darkmoore.lua)

NPC candidates 382057

**Inputs** · hail / clan deathfist / bigger problem / trades / second book / green and blue

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 9 | player:HasItem(18748) | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cain_Darkmoore.lua#L10) Step, Cain, Darkmoore, Guild, Master, Army, Steel, Read, Elf, inventory, bearings, training, booming, forward |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cain_Darkmoore.lua#L16) \[Clan Deathfist\] · Steel, Warriors, Freeport, Norrath, Clan, Deathfist, extermination, disciplines, training, created, mission · greeting · variable |
| event\_say · 17 | e.message:findi("clan deathfist") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cain_Darkmoore.lua#L18) \[the green and blue\] · Commonlands, Clan, Deathfist, Freeport, themselves, committed, destroyed, residents, traveling · hunt, trade |
| event\_say · 19 | e.message:findi("bigger problem") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cain_Darkmoore.lua#L20) Freeport, Militia, Hall, Truth, Knights, so-called, campaign, already, problem, started · directions |
| event\_say · 21 | e.message:findi("trades") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cain_Darkmoore.lua#L22) \[second book\] · Inside, interested, different, ourselves, typically, advanced · request, directions, question • SummonItem ? #51121 |
| event\_say · 24 | e.message:findi("second book") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cain_Darkmoore.lua#L25) requested, second, volume, serve, book • SummonItem ? #51122 |
| event\_say · 27>28 | e.message:findi("green and blue") → player:Class() == "Warrior" | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cain_Darkmoore.lua#L29) Two, Deathfist, Clan, Crushbone, shoulderpads, legionnaire, loathsome, warriors, prepare · request |
| event\_trade · 37 | Deathfist Slashed Belt #13916 + Deathfist Slashed Belt #13916 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cain_Darkmoore.lua#L38) \[bigger problem\] · commonlands, problem, bigger, fine, move · variable • Faction The Freeport Militia #330 -1 • Faction Steel Warriors #311 1 • Faction Knights of Truth #281 1 • AddEXP 100 • GiveCash 0, 0, 8, 0 |
| event\_trade · 45 | Tattered Note #18748 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cain_Darkmoore.lua#L46) \[trades\] · Steel, Warriors, Freeport, Show, Clan, Deathfist, Arinna, Trueblade, experienced, developing, available, gathering, outskirts · request, greeting • SummonItem Dirty Training Tunic\* #13572 • Faction Steel Warriors #311 100 • Faction Guards of Qeynos #262 20 • Faction Corrupt Qeynos Guards #230 -15 • Faction The Freeport Militia #330 -15 • Faction Knights of Truth #281 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01917

**Captain Hazran** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Captain_Hazran.lua)

NPC candidates 382173

**Inputs** · hail / clan deathfist / bigger problem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Captain_Hazran.lua#L4) \[Clan Deathfist\] · Militia, Freeport, Norrath, Clan, Deathfist, extermination, disciplines, training, ability, created · greeting · variable |
| event\_say · 5 | e.message:findi("clan deathfist") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Captain_Hazran.lua#L6) Commonlands, Clan, Deathfist, Freeport, themselves, committed, destroyed, residents, traveling · hunt, trade |
| event\_say · 7 | e.message:findi("bigger problem") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Captain_Hazran.lua#L8) Knights, Truth, so-called, campaign, already, problem, started |
| event\_trade · 15 | Deathfist Slashed Belt #13916 + Deathfist Slashed Belt #13916 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Captain_Hazran.lua#L16) \[bigger problem\] · commonlands, problem, bigger, fine, move · variable • Faction The Freeport Militia #330 1 • Faction Steel Warriors #311 -1 • Faction Knights of Truth #281 -1 • AddEXP 100 • GiveCash 0, 0, 8, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01918

**Cartographer Piri** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cartographer_Piri.lua)

NPC candidates 382032

**Inputs** · hail / yes / missing / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cartographer_Piri.lua#L4) \[yes\] · assistance, traveler, moment · greeting, question |
| event\_say · 5 | e.message:findi("yes") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cartographer_Piri.lua#L6) \[missing\] · Gulf, Gunthak, suspiciously, discovered, horrible, recently, distant · gratitude |
| event\_say · 7 | e.message:findi("missing") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cartographer_Piri.lua#L8) \[collect\] · Broken, Skull, Rock, Three, Cartography, Binder, Use, purposefully, coordinate, destroyed, fragments, accurate · request • SummonItem Cartography Binder #17710 |
| event\_say · 10 | e.message:findi("collect") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cartographer_Piri.lua#L11) Search, Broken, Skull, Rock, Gunthak, Dulak, Harbor, Coordinate, Label, Compass, Notation, Map, Legend, attention · warning |
| event\_trade · 18 | ? #63005 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Cartographer_Piri.lua#L19) Incredible, Gulf, Gunthak, finished, efforts, pirates, create, little · request, gratitude • SummonItem ? #63048 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01919

**Caskin Marsheart** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Caskin_Marsheart.lua)

NPC candidates 382117

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | player:HasItem(18747) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Caskin_Marsheart.lua#L12) Marsheart's, Chords, Caskin, Marsheart, beautiful, inventory, surrounds, bearings, training · greeting |
| event\_trade · 22 | Tattered Note #18747 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Caskin_Marsheart.lua#L23) welcome, guild, let's, tunic, work · greeting • SummonItem Colorfully Patched Tunic\* #13571 • Faction League of Antonican Bards #284 100 • Faction Knights of Truth #281 15 • Faction Guards of Qeynos #262 15 • Faction Ring of Scale #304 -5 • Faction Mayong Mistmoore #285 -5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01920

**Driana Poxsbourne** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Driana_Poxsbourne.lua)

NPC candidates 382105

**Inputs** · hail / reagent

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Driana_Poxsbourne.lua#L4) Najena, associating, yourself, likes, best · greeting · variable |
| event\_say · 5 | e.message:findi("reagent") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Driana_Poxsbourne.lua#L6) Mage, Najena, 3, Mages, apprentices, substance, infamous, reagents, employs · request, question |
| event\_trade · 13 | Reagent pouch #1797 + Reagent pouch #1797 + Reagent pouch #1797 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Driana_Poxsbourne.lua#L14) hahahaaahhahehehe, substance, wonderful, heheh, spill · variable • SummonItem Putrid substance #1793 • Faction Bloodsabers #221 1 • Faction Opal Darkbriar #296 1 • Faction Corrupt Qeynos Guards #230 1 • Faction Guards of Qeynos #262 -1 • Faction Priests of Life #341 -1 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01921

**Elisi Nasin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Elisi_Nasin.lua)

NPC candidates 382211

**Inputs** · hail / operation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 9 | player:HasItem(18745) | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Elisi_Nasin.lua#L10) Read, inventory, business, darkness, training, serious · question |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Elisi_Nasin.lua#L16) \[operation\] · certainly, chit-chat, operation, listen, pretty · question |
| event\_say · 17 | e.message:findi("operation") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Elisi_Nasin.lua#L18) Let's, Grenny, profitable, importing, pestering, interest, ventures · variable • signal Gren\_Frikniller · 382208, 10 |
| event\_trade · 26 | Tattered Note #18745 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Elisi_Nasin.lua#L27) Coalition, Tradesfolk, Anyways, Nestral, Gaza, underground, operations, attention, following, unneeded · greeting, question • SummonItem Brown Faded Tunic\* #13568 • Faction Coalition of Tradefolk Underground #336 100 • Faction Coalition of Tradefolk #229 100 • Faction Carson McCabe #329 10 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01922

**Exterminator Larkey** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Exterminator_Larkey.lua)

NPC candidates 382161

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Exterminator_Larkey.lua#L4) Rodents, everywhere, whiskers, problem, suppose, myself · request, gratitude, greeting, question · variable |
| event\_trade · 11 | Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Exterminator_Larkey.lua#L12) little, count, knew · variable • Faction The Freeport Militia #330 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Knights of Truth #281 -10 • Faction Priests of Marr #362 -10 • AddEXP 50 • GiveCash 1, 1, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01923

**Exterminator Qalantir** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Exterminator_Qalantir.lua)

NPC candidates 382157

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Exterminator_Qalantir.lua#L4) Pleased, Freeport, interested, newcomer, whiskers, clearly, granted · request, gratitude, trade |
| event\_trade · 11 | Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Exterminator_Qalantir.lua#L12) thanks, isn't, offer, work · gratitude • Faction Coalition of Tradefolk Underground #336 1 • Faction The Freeport Militia #330 1 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 • AddEXP 50 • GiveCash 1, 2, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01924

**Fabian** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Fabian.lua)

NPC candidates 382002

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Fabian.lua#L4) gentlefolk, cross, enjoy, merry, music · greeting, trade |
| event\_trade · 12 | gold 2 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Fabian.lua#L13) Rat, Busted, Wind, Spirit's, Song, another, citizen, spittle, strings, loving · question • Faction League of Antonican Bards #284 2 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 |
| event\_trade · 20>21 | Lute Strings #13709 → qglobals.SilverCoin ~= nil | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Fabian.lua#L22) gentlefolk, gratitude, kindness, thanks, cross · gratitude |
| event\_trade · 20>23 | Lute Strings #13709 → otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Fabian.lua#L24) Hmmmm, gentlefolk, gratitude, kindness, thanks, cross · gratitude, trade, question • SummonItem Etched Silver Coin #13710 • set\_global "SilverCoin", "0", 5, "F" |
| event\_trade · 20 | Lute Strings #13709 | Faction League of Antonican Bards #284 2 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 5000 • GiveCash 0, 20, 10, 1 |
| event\_trade · 36 | Etched Silver Coin #13710 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Fabian.lua#L37) Dionna, Farewell, obligated, although, honesty, friend, honest · request, gratitude, trade, question • SummonItem Note from Fabian #13708 • Faction League of Antonican Bards #284 10 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01925

**Felisity Starbright** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Felisity_Starbright.lua)

NPC candidates 382116

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Felisity_Starbright.lua#L4) League, Antonican, Bards, Ton, Twostring, delivering, interested, helping, mail, talk · greeting · variable |
| event\_trade · 11 | Bardic Letter (Freeport) #18158 or Bardic Letter (Freeport) #18157 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Felisity_Starbright.lua#L12) Incoming, troubles, gold, mail · request, trade • Faction League of Antonican Bards #284 10 • Faction Knights of Truth #281 10 • Faction Guards of Qeynos #262 10 • Faction Ring of Scale #304 -30 • Faction Mayong Mistmoore #285 -30 • AddEXP 80 • GiveCash 0, 0, eq.ChooseRandom(6,7,8,9), 0 |
| event\_trade · 21 | Bardic Letter (Freeport) #18159 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Felisity_Starbright.lua#L22) Incoming, troubles, gold, mail · request, trade • Faction League of Antonican Bards #284 10 • Faction Knights of Truth #281 10 • Faction Guards of Qeynos #262 10 • Faction Ring of Scale #304 -30 • Faction Mayong Mistmoore #285 -30 • AddEXP 100 • GiveCash 0, 0, eq.ChooseRandom(8,9,10,11,12), 0 |
| event\_trade · 31 | Bardic Letter (Freeport) #18155 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Felisity_Starbright.lua#L32) Incoming, troubles, gold, mail · request, trade • Faction League of Antonican Bards #284 10 • Faction Knights of Truth #281 10 • Faction Guards of Qeynos #262 10 • Faction Ring of Scale #304 -30 • Faction Mayong Mistmoore #285 -30 • AddEXP 150 • GiveCash 0, 0, eq.ChooseRandom(11,12,13,14,15), 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01926

**Gartrog Smitehammer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gartrog_Smitehammer.lua)

NPC candidates 382153

**Inputs** · hail / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gartrog_Smitehammer.lua#L4) \[interested\] · Powerful, Congratulations, Red, Scabbard, However, Wenden, augmentations, augmentation, successfully, potentially, discovered · question |
| event\_say · 5 | e.message:findi("interested") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gartrog_Smitehammer.lua#L6) Hand, Red, Scabbard, Jagged, Blade, War, Kargek, smithy's, brother, shining, hammer, helped · request |
| event\_trade · 13 | Red Scabbard #17859 + Jagged Blade of War #10908 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gartrog_Smitehammer.lua#L14) Sparks, augmentation, furiously, immediate, surround, magical · directions · variable • SummonItem ? #66175 • SummonItem Red Scabbard #17869 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01927

**Giz Dinree** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Giz_Dinree.lua)

NPC candidates 382146

**Inputs** · hail / sent by tani \| tani sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Giz_Dinree.lua#L3) Excuse, alone, hopes, came |
| event\_say · 4 | e.message:findi("sent by tani") or e.message:findi("tani sent me") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Giz_Dinree.lua#L5) You're, Seafarer's, Roost, Lyda's, Tani, Neriak, daughter, hunting, mission, return, alive · request, hunt, question |

## I01928

**Gregor Nasin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gregor_Nasin.lua)

NPC candidates 382135

**Inputs** · hail / exotic drinks / barkeep's compendium / exotic ingredients / kiola nut / erud's Tonic / honey jum / koalindl fish / clurg

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gregor_Nasin.lua#L4) \[exotic drinks\] · Sit, originality, lacking, create, drinks, exotic |
| event\_say · 5 | e.message:findi("exotic drinks") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gregor_Nasin.lua#L6) \[Barkeep's Compendium / exotic ingredients\] · Interested, Barkeep's, Compendium, ingredients, attempting, called, create, drinks · question |
| event\_say · 7 | e.message:findi("barkeep's compendium") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gregor_Nasin.lua#L8) \[Clurg / exotic ingredients\] · Freeport, East, Clurg, ingredients, experiment, littering, returned, amongst · directions |
| event\_say · 9 | e.message:findi("exotic ingredients") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gregor_Nasin.lua#L10) \[kiola nut / Erud's Tonic / honey jum / Koalindl fish / Barkeep's Compendium\] · Erud's, Tonic, Koalindl, Barkeep's, Compendium, Whoever, ingredients, returned, desire, longer, honey |
| event\_say · 11 | e.message:findi("kiola nut") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gregor_Nasin.lua#L12) Qeynos, Erudin, Ocean, Tears, territories, between, islands, usually, found |
| event\_say · 13 | e.message:findi("erud's Tonic") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gregor_Nasin.lua#L14) Found, Erudin, Qeynos, ingredient, forbidden, customer, frequent, assured · conflict |
| event\_say · 15 | e.message:findi("honey jum") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gregor_Nasin.lua#L16) Honey, Rivervale, shopkeeper, community, purchased, somewhere, halfling |
| event\_say · 17 | e.message:findi("koalindl fish") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gregor_Nasin.lua#L18) Koalindl, Qeynos, Jahnda's, Pool, Temple, Life, obtaining, ferocity, magical, members, problem |
| event\_say · 19 | e.message:findi("clurg") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gregor_Nasin.lua#L20) Ask, Maybe, heard, ogre |
| event\_trade · 28 | Erud's Tonic #13118 + Koalindl Fish #13383 + Honey Jum #13952 + Kiola Nut #13340 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gregor_Nasin.lua#L29) \[Clurg\] · Barkeep, Compendium, Whoops, Maybe, Clurg, ingredient, magically, mentioned, useless, closed · request, gratitude • SummonItem Barkeep Compendium #13379 • Faction Coalition of Tradefolk Underground #336 5 • Faction Coalition of Tradefolk #229 5 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • AddEXP 200 • GiveCash 0, 0, 0, 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01929

**Gren Frikniller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gren_Frikniller.lua)

NPC candidates 382208

**Inputs** · hail / sister \| falia / rivervale / elisi

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gren_Frikniller.lua#L7) \[sister\] · Aya, Gren, Frikniller, Niller, Killer, killer', person, sister, howdy, money · request, greeting · variable |
| event\_say · 8 | e.message:findi("sister") or e.message:findi("falia") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gren_Frikniller.lua#L9) Falia, Rivervale, North, Freeport, traveled, haven't, staying, chance, letter · request, directions, gratitude, question · variable • SummonItem Letter to Falia #18925 |
| event\_say · 11 | e.message:findi("rivervale") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gren_Frikniller.lua#L12) Rivervale, Fizzlethorpe, Grenny, Suddenly, defending, friendly, murderer, tweren't, believe · gratitude, question |
| event\_say · 13 | e.message:findi("elisi") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gren_Frikniller.lua#L14) Elisi, She's, Dang, protect, usually, pretty, smart, sworn |
| event\_trade · 21 | Broken Heirloom Necklace #13159 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gren_Frikniller.lua#L22) What's, Grandpa, Frikniller's, Poor, Bah, Here's, copperless, necklace, efforts, broken, gramps · gratitude, trade, question · variable • Faction Coalition of Tradefolk Underground #336 10 • Faction Coalition of Tradefolk #229 10 • Faction Carson McCabe #329 10 • Faction Corrupt Qeynos Guards #230 10 • Faction The Freeport Militia #330 10 • AddEXP 200 • GiveCash 6, 1, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gren_Frikniller.lua#L36) Yea, Bite, shorty, tongue, shut |

## I01930

**Grendig** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Grendig.lua)

NPC candidates 382132

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Grendig.lua#L3) Kaladim, Dwarves, stomachs, arrived, journey, lighter, recover · request, directions, greeting |

## I01931

**Groflah Steadirt** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Groflah_Steadirt.lua)

NPC candidates 382249

**Inputs** · hail / ariska / pietro zarn / tumpy tonics

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Groflah_Steadirt.lua#L7) \[celebration / Tumpy Tonics\] · Join, Alas, Tumpy, Tonics, celebration, drinks · greeting · variable |
| event\_say · 8 | e.message:findi("ariska") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Groflah_Steadirt.lua#L9) \[Pietro Zarn\] · Ariska, Zimel, Halas, Kaladim, Pietro, Zarn, disappeared, knowledge, somewhere, involve, learned |
| event\_say · 10 | e.message:findi("pietro zarn") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Groflah_Steadirt.lua#L11) While, Lavastorm, Mountains, Innoruuk, Ariska, Suddenly, Pietro, Zarn, Soulfire, importantly, unattended, traveling, apparent, happened |
| event\_say · 12 | e.message:findi("tumpy tonics") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Groflah_Steadirt.lua#L13) Lets, rememeber, indeed, drink, kiola, means · request |
| event\_trade · 21 | Tattered Flier #18818 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Groflah_Steadirt.lua#L22) Zimel's, Blades, Hmmmm, Read, Ariska, afterward, markings, probably, hanging, though · trade • SummonItem Tattered Flier #18818 |
| event\_trade · 25 | Tumpy Tonic #12114 + Tumpy Tonic #12114 + Tumpy Tonic #12114 + Tumpy Tonic #12114 |  |
| event\_trade · 27 | Tumpy Tonic #12114 + Tumpy Tonic #12114 + Tumpy Tonic #12114 |  |
| event\_trade · 29 | Tumpy Tonic #12114 + Tumpy Tonic #12114 |  |
| event\_trade · 31 | Tumpy Tonic #12114 |  |
| event\_trade · 35 | Tumpy\_Tonic \> 0 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Groflah_Steadirt.lua#L37) Excuse, facilities, dwarves, telling, little, missed • GiveCash 0, 0, eq.ChooseRandom(1, 2, 3), 0 • Faction Coalition of Tradefolk #229 1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 1 • Faction Merchants of Qeynos #291 1 • AddEXP 15 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01932

**Guard Alayle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Alayle.lua)

NPC candidates 382217

**Inputs** · hail / truth is good \| Paladin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Alayle.lua#L4) Militia, House, restricted, business, citizen, grounds, unless · greeting, standing |
| event\_say · 5 | e.message:findi("truth is good") and player:Class() == "Paladin" | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Alayle.lua#L6) Ssshhh, Pipe, Kalatrina, Hall, Truth, nothing, others, cover, given, leave · standing |
| event\_trade · 13>14 | player:Class() == "Paladin" → Sealed Letter #18817 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Alayle.lua#L15) Kala, Sir, Lucan, Lere's, immediately, messenger, d'lere's, quarters, father · request, gratitude, standing • SummonItem Tattered Flier #18818 • Faction Steel Warriors #311 1 • Faction Guards of Qeynos #262 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • unique\_spawn Krazen\_Loosh · 382245, 56, 0, 820, -931, -23, 256 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Alayle.lua#L30) Run, late |
| event\_signal · - | — | signal Krazen\_Loosh · 382245, 1, 5000 |

## I01933

**Guard Bribbely** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Bribbely.lua)

NPC candidates 382018

**Inputs** · nadox

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("nadox") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Bribbely.lua#L4) Sounds, You're, investigate, adventurer, supposed, clues, troll · question |
| event\_trade · 13 | ? #55003 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Bribbely.lua#L14) \[Crypts of Nadox\] · Bribbely, Jasmine, Guard, Freeport, Broken, Skull, Rock, Crypts, Nadox, Further, Stonebrunt, investigating, investigator', distribution · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01934

**Guard Jup** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Jup.lua)

NPC candidates 382189

**Inputs** · hail / duty / vermin / mission / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Jup.lua#L4) \[duty\] · Citizen, piracy, clear, duty, high, seas · greeting, question |
| event\_say · 5 | e.message:findi("duty") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Jup.lua#L6) \[vermin\] · determination, strength, attacks, stopped, fellow · question |
| event\_say · 7 | e.message:findi("vermin") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Jup.lua#L8) \[mission\] · Broken, Skull, Rock, Freeport, established, shantytowns, relentless, difficult, striking |
| event\_say · 9 | e.message:findi("mission") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Jup.lua#L10) \[reward\] · Broken, Skull, Rock, Slay, fulfilled, impudent, passage, pirates, society · request, hunt, directions, gratitude |
| event\_say · 11 | e.message:findi("reward") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Jup.lua#L12) First, transport, reward, seals · request, gratitude • SummonItem Militia Crate #17174 |
| event\_trade · 20 | ? #54010 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Guard_Jup.lua#L21) Excellent, Broken, Skull, repelling, pirates, lesson, reward, cause · gratitude · variable • SummonItem ? #54024 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01935

**Gunex Eklar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gunex_Eklar.lua)

NPC candidates 382222

**Inputs** · hail / follow the path of rage / important task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gunex_Eklar.lua#L4) \[follow the path of rage\] · Begone, Shadowknight, Dismal, Rage, instruction, leaders, follow, teach, busy · directions, standing |
| event\_say · 5 | e.message:findi("follow the path of rage") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gunex_Eklar.lua#L6) \[important task\] · Dismal, Rage, Shadowknights, Clerics, Dark, Arts, Necromancers, Warriors, Quan, Nektogo, Freeport, construction, aggressions, colleagues · request • SummonItem Note to Quan Nektogo #19845 |
| event\_say · 8 | e.message:findi("important task") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gunex_Eklar.lua#L9) Sentries, Passion, Raenna, Griff, Knights, Truth, Freeport, Militia, Mar, Seek, sympathizers, incompetent, individual, attention · hunt, directions |
| event\_trade · 16 | Raenna Griff's Head #19934 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Gunex_Eklar.lua#L17) Militia, Dull, Dismal, Long, Sword, Sharpened, Giant, Rattlesnake, Skin, Quan, Nektogo, accomplished, preparations, sharpening · request • SummonItem Dull Dismal Long Sword #19923 • Faction Dismal Rage #271 1 • Faction Opal Darkbriar #296 1 • Faction Knights of Truth #281 -1 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01936

**Harkin Duskfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Harkin_Duskfoot.lua)

NPC candidates 382194

**Inputs** · hail / message

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Harkin_Duskfoot.lua#L4) Guard, reminds, always, down, duty, fine · greeting, question · variable • signal Beur\_Tenlah · 382197, 1 |
| event\_say · 6 | e.message:findi("message") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Harkin_Duskfoot.lua#L7) Janam, West, Freeport, Theater, Tranquil, Rebby, Anyway, hanging, message, usually, front, reply · request, directions · variable • SummonItem Note to Janam #18015 |
| event\_signal · - | — | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Harkin_Duskfoot.lua#L14) \[message\] · Bah, Don't, Janam, West, Freeport, important, message, friend, listen, little · directions, trade, conflict |
| event\_trade · 20 | Note to Harkin #18016 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Harkin_Duskfoot.lua#L21) Elisi, efforts, hears, loyal, makes, quick · request · variable • SummonItem Used Merchants Gloves #1054 • Faction Coalition of Tradefolk Underground #336 20 • Faction Coalition of Tradefolk #229 20 • Faction Carson McCabe #329 2 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 3 • AddEXP 1500 • GiveCash 6, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01937

**Heneva Jexsped** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Heneva_Jexsped.lua)

NPC candidates 382234

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Heneva_Jexsped.lua#L6) bugging, quit · greeting · variable |
| event\_trade · 12 | Tattered Note #18855 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Heneva_Jexsped.lua#L13) glimmer, welcome, friend, slight, eyes · greeting • SummonItem Old Stained Robe\* #13565 • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01938

**Ikthar Fireheart** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ikthar_Fireheart.lua)

NPC candidates 382100

**Inputs** · hail / necessary ore / techniques of crafting field plate / folded sheet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ikthar_Fireheart.lua#L3) \[necessary ores\] · necessary, looking, plenty, sturdy, field |
| event\_say · 4 | e.message:findi("necessary ore") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ikthar_Fireheart.lua#L5) \[techniques of crafting field plate\] · Field, Unfortunately, protection, techniques, crafting, infested, instruct |
| event\_say · 6 | e.message:findi("techniques of crafting field plate") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ikthar_Fireheart.lua#L7) \[folded sheets\] · Field, Freeport, West, Different, appropriate, jointing, amounts, backing, crafted · directions |
| event\_say · 8 | e.message:findi("folded sheet") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ikthar_Fireheart.lua#L9) Folded, Freeport, Qeynos, Royal, Forge, Field, Helms, Breastplates, fashioned, gauntlets, pauldrons, vambraces, standard |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01939

**Imxil Tbrow** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Imxil_Tbrow.lua)

NPC candidates 382251

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Imxil_Tbrow.lua#L3) Teir, Dal, teir'dal, circles, greater, magic |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01940

**Innkeep Nasumi** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Innkeep_Nasumi.lua)

NPC candidates 382121

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Full Muffin Crate #1839 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Innkeep_Nasumi.lua#L7) business, sometime, exactly, looking, trouble · trade, standing • GiveCash 0, 0, 6, 0 • Faction The Freeport Militia #330 1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 1 • Faction Priests of Marr #362 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01941

**Innkeep Paggie** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Innkeep_Paggie.lua)

NPC candidates 382027

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Innkeep_Paggie.lua#L3) You'll, stocked, fully, goods, happy, usual · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01942

**Innkeep Rastle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Innkeep_Rastle.lua)

NPC candidates 382029

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Innkeep_Rastle.lua#L3) Business, baked, goods, items, stock, days · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01943

**Jasmine Yiur** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jasmine_Yiur.lua)

NPC candidates 382037

**Inputs** · hail / big predicament / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jasmine_Yiur.lua#L4) \[big predicament\] · Jasmine, Sorry, predicament, lowers, really, today, best · greeting |
| event\_say · 5 | e.message:findi("big predicament") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jasmine_Yiur.lua#L6) \[help\] · League, Antonican, Bards, Norrath, Qeynos, adventurer's, appreciative, delivered, sometimes, delivery · standing |
| event\_say · 7 | e.message:findi("help") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jasmine_Yiur.lua#L8) Guard, Bribbely, investigating, probably, missing, worried, entire · request • SummonItem ? #55003 |
| event\_trade · 16 | ? #55002 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jasmine_Yiur.lua#L17) League, Guard, Bribbely, returned, certain, members, missing, payment · request, directions, question • SummonItem ? #55027 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01944

**Jerra Renlock** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jerra_Renlock.lua)

NPC candidates 382169

**Inputs** · hail / dismal priest boots / dismal priest bracer / dismal priest breastplate / dismal priest gauntlets / dismal priest greaves / dismal priest helm / dismal priest vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jerra_Renlock.lua#L4) Freeport, Militia, interested, ridiculous, imposed, nothing, money · trade, question |
| event\_say · 5 | e.message:findi("dismal priest boots") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jerra_Renlock.lua#L6) Dismal, Mail, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Coyote, Pelts, Large, Fire • SummonItem Crude Boot Mold #19634 |
| event\_say · 8 | e.message:findi("dismal priest bracer") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jerra_Renlock.lua#L9) Dismal, Mail, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Sand, Scarab, Hatchling • SummonItem Crude Bracer Mold #19632 |
| event\_say · 11 | e.message:findi("dismal priest breastplate") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jerra_Renlock.lua#L12) Dismal, Breastplate, Water, Flask, Crude, Mold, Iron, Coyote, Pelt, Giant, Fire, Beetle, Carapace, Tergites • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 14 | e.message:findi("dismal priest gauntlets") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jerra_Renlock.lua#L15) Dismal, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Coyote, Pelt, Sand, Scarab, Hatchling • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 17 | e.message:findi("dismal priest greaves") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jerra_Renlock.lua#L18) Dismal, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Coyote, Pelts, Large, Fire, Beetle • SummonItem Crude Greaves Mold #19636 |
| event\_say · 20 | e.message:findi("dismal priest helm") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jerra_Renlock.lua#L21) Dismal, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Sand, Scarab, Hatchling, Eyes • SummonItem Crude Helm Mold #19631 |
| event\_say · 23 | e.message:findi("dismal priest vambraces") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jerra_Renlock.lua#L24) Dismal, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Coyote, Pelt, Large, Fire • SummonItem Crude Vambrace Mold #19635 |
| event\_trade · 32 | Note to Jerra Renlock #19844 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jerra_Renlock.lua#L33) \[dismal priest helm / dismal priest bracer / dismal priest gauntlets / dismal priest boots / dismal priest vambraces / dismal priest greaves / dismal priest breastplate\] · Zhem, Mail, Assembly, Kit, breastplate, associate, construct, gauntlets, materials • SummonItem Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01945

**Jheron Felkis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jheron_Felkis.lua)

NPC candidates 382028

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jheron_Felkis.lua#L7) Jheron, Felkis, artificer, knowledge, arcane, friend, seek · directions, greeting · variable |
| event\_trade · 14 | Tesch Val Compilation #18508 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jheron_Felkis.lua#L15) Umvera, splitpawbook, certainly, arriving, quickly, moment • [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jheron_Felkis.lua#L16) whispering, fiddles, runes, spine, takes • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jheron_Felkis.lua#L17) Umvera, happy, he'll, eyes, item, lore · request • SummonItem Pawbook #18510 • AddEXP 8000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01946

**Joffin Sinclay** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Joffin_Sinclay.lua)

Empty file. No dialogue inferred.

## I01947

**Joshua** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Joshua.lua)

NPC candidates 382024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Bucket of Water #29008 | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Joshua.lua#L8) Joshua's, collapsed, emaciated, enfolds, glimmer, outside · gratitude • SummonItem Bucket of Pure Water #29009 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01948

**Jyle Windshot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jyle_Windshot.lua)

NPC candidates 382020

**Inputs** · hail / treant wood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jyle_Windshot.lua#L4) Nice, people's, barging, company, looking, problem · greeting, question |
| event\_say · 5 | e.message:findi("treant wood") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jyle_Windshot.lua#L6) Hmm, 2, Faydark, Champion, Tunic, shards, treant, nifty, trade, gold · trade, question |
| event\_trade · 13 | Dirty Green Tunic\* #13536 + gold 2 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Jyle_Windshot.lua#L14) Mostly, Highkeep, lantern, friend, thanks, night, card · gratitude • SummonItem pool Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Heart #12334 • Faction Faydarks Champions #246 1 • Faction King Tearis Thex #279 1 • Faction Clerics of Tunare #226 1 • Faction Soldiers of Tunare #310 1 • Faction Crushbone Orcs #234 -1 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01949

**Kargek Redblade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Kargek_Redblade.lua)

NPC candidates 382149

**Inputs** · hail / wenden / scabbard / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | player:Class() == "Warrior" → e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Kargek_Redblade.lua#L7) Kargek, Wenden, extremely, scabbard, strapped, speaks, drawn · greeting, question |
| event\_say · 5>8 | player:Class() == "Warrior" → e.message:findi("wenden") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Kargek_Redblade.lua#L9) Wenden, probably, question, standing, answers, partner |
| event\_say · 5>10 | player:Class() == "Warrior" → e.message:findi("scabbard") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Kargek_Redblade.lua#L11) \[favor\] · heirloom, behind, family, little, favor |
| event\_say · 5>12 | player:Class() == "Warrior" → e.message:findi("favor") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Kargek_Redblade.lua#L13) Feerrott, Oknoggin, Stonesmacker, appreciate, associate, somewhere, wandering, deliver · request, gratitude • SummonItem Wax Sealed Note #20673 |
| event\_trade · 22 | Tenal's note to Kargek #20684 + Spiroc Wingblade #20679 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Kargek_Redblade.lua#L23) Kargek, Place, scabbard, ancient, brother, crafted, jeweled · gratitude, standing, question • SummonItem Red Scabbard #17859 • AddEXP 1000000 |
| event\_trade · 27 | Tiny Lute #20674 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Kargek_Redblade.lua#L28) Tenal, delivering, associate, scabbard, brother, history · request, directions, gratitude • SummonItem Redblade's Legacy #18083 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01950

**Konious Eranon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Konious_Eranon.lua)

NPC candidates 382230

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Konious_Eranon.lua#L6) Konious, Eranon, Master, Enchanter, Innoruuk, Nexvok, all-powerful, assistant, follower, devoted, mighty · greeting |
| event\_trade · 12 | Tattered Note #18856 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Konious_Eranon.lua#L13) Nex, Volunteer, another, friend, sucker, let's, shape • SummonItem Old Stained Robe\* #13565 • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01951

**Krazen Loosh** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Krazen_Loosh.lua)

NPC candidates 382245, 9143

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Krazen_Loosh.lua#L7) collection, unmovable, energies, towering, clearly |
| event\_waypoint\_arrive · 12 | e.wp == 5 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Krazen_Loosh.lua#L13) Alayle, Qeynos, message · greeting • signal Guard\_Alayle · 382217, 1 |
| event\_signal · - | — | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Krazen_Loosh.lua#L20) bleeding, talk |

## I01952

**Larn Brugal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Larn_Brugal.lua)

NPC candidates 382074

**Inputs** · hail / war / clan deathfist / shipment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Larn_Brugal.lua#L9) \[war\] · Steel, Warrior, Bunker, continue, recruits, become, yearn, hope · variable |
| event\_say · 10 | e.message:findi("war") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Larn_Brugal.lua#L11) \[Clan Deathfist / get our shipment\] · Steel, Warriors, Clan, Deathfist, Commonlands, Groflah's, Forge, Maybe, expecting, shipment, against, require, weapons |
| event\_say · 12 | e.message:findi("clan deathfist") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Larn_Brugal.lua#L13) Clan, Deathfist, Cain, fight, sign |
| event\_say · 14>15 | e.message:findi("shipment") → fac \< 5 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Larn_Brugal.lua#L16) Groflah, Groflah's, Forge, shipment, thankful, service, voucher, weapons · request • SummonItem Sealed Letter #18820 |
| event\_say · 14>18 | e.message:findi("shipment") → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Larn_Brugal.lua#L19) Steel, Warriors, shipment, trust · standing |
| event\_trade · 28 | Raw Short Sword 1 #12241 + Raw Short Sword 2 #12242 + Raw Short Sword 3 #12243 + Raw Short Sword 4 #12244 |  |
| event\_trade · 28>29 | Raw Short Sword 1 #12241 + Raw Short Sword 2 #12242 + Raw Short Sword 3 #12243 + Raw Short Sword 4 #12244 → fac \< 5 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Larn_Brugal.lua#L30) Groflah, formidable, sharpen, stocked, bunker, friend · request · variable • SummonItem Reward Raw Short Sword #13919 • GiveCash 0, 0, 4, 0 • Faction Steel Warriors #311 10 • Faction Guards of Qeynos #262 10 • Faction Corrupt Qeynos Guards #230 -10 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 10 • AddEXP 500 |
| event\_trade · 28>40 | Raw Short Sword 1 #12241 + Raw Short Sword 2 #12242 + Raw Short Sword 3 #12243 + Raw Short Sword 4 #12244 → otherwise | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Larn_Brugal.lua#L41) Steel, Warriors, shipment, trust · standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01953

**Lenka Stoutheart** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lenka_Stoutheart.lua)

NPC candidates 382252

**Inputs** · hail / toala sent me / beast / kunark run / Firiona Vie / journal strongbox

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") and (fac \<= 5) | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lenka_Stoutheart.lua#L6) Heed, dangerous, stranger, blood, parts, words · conflict • signal Bronto\_Thudfoot · 382254, 1 |
| event\_say · 8 | e.message:findi("hail") and (fac \> 5) | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lenka_Stoutheart.lua#L9) Run, Wolves, North, presence, tolerate · directions |
| event\_say · 10 | e.message:findi("toala sent me") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lenka_Stoutheart.lua#L11) \[Beast\] · Beast, Bronto, Ask, containing, courtesy, herself, voucher, friend |
| event\_say · 12 | e.message:findi("beast") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lenka_Stoutheart.lua#L13) \[Kunark run / Bronto\] · You're, Blue, Beast, Norrath, Kunark, Bronto, designed, fastest, joking, heard, three · question |
| event\_say · 14 | e.message:findi("kunark run") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lenka_Stoutheart.lua#L15) \[Firiona Vie\] · Kunark, Freeport, Firiona, Vie, inspections, dangerous, splinters, avoiding, unwanted · hunt |
| event\_say · 16 | e.message:findi("Firiona Vie") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lenka_Stoutheart.lua#L17) Firiona, Vie, Kunark, Every, Blue, Beast, improvements, impervious, continent, supplies, attacks |
| event\_say · 18 | e.message:findi("journal strongbox") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lenka_Stoutheart.lua#L19) Academy, Arcane, Science, Ocean, Tears, Freeport, Militia, Mostly, Directly, strongbox, panicked, alcohol, boarded, dropped • set\_global "strongbox", "1", 7, "H1" |
| event\_trade · 27 | Boat Beacon #13818 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lenka_Stoutheart.lua#L28) Erudite, Palatos, Freeport, drinking, portrait, anymore, beacon, guess • SummonItem Ak'Anon's Portrait #12146 • Faction Wolves of the North #320 1 • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Steel Warriors #311 1 • AddEXP 100 |
| event\_trade · 36 | L.S. Pouch #13814 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lenka_Stoutheart.lua#L37) Hmmmm, Darn, stealing, voucher, thanks, though, drink · gratitude, trade • SummonItem pool Snapped Pole #13922 \| Moggok's Right Eye #13923 • Faction Wolves of the North #320 2 • Faction Shamen of Justice #327 2 • Faction Merchants of Halas #328 2 • Faction Steel Warriors #311 2 • Faction Rogues of the White Rose #305 -2 • AddEXP 200 • GiveCash 0, 2, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01954

**Linadian** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Linadian.lua)

NPC candidates 382147

**Inputs** · hail / banded orc vests

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Linadian.lua#L9) \[Banded Orc Vests\] · Tunare, Banded, Orc, Vests, practicing, merchants, tailoring, compete, finally · request, greeting |
| event\_say · 10>11 | e.message:findi("banded orc vests") → fac \< 6 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Linadian.lua#L12) Glad, Banded, Orc, Vest, Deathfist, Shoulderpads, Clan, Slashed, Belt, Crushbone, interested, protection, materials, repelling · trade |
| event\_say · 10>13 | e.message:findi("banded orc vests") → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Linadian.lua#L14) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · 22 | Deathfist Shoulderpads #13917 + Deathfist Shoulderpads #13917 + Deathfist Slashed Belt #13916 + gold 10 or Crushbone Shoulderpads #13319 + Crushbone Shoulderpads #13319 + Crushbone Belt #13318 + gold 10 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Linadian.lua#L24) Grand, Hold, Orc, merchants, business, stench, vests, nose · trade • SummonItem Banded Orc Vest #12187 • Faction Kelethin Merchants #276 5 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • Faction Anti-mage #5001 1 • AddEXP 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01955

**Lozani** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lozani.lua)

NPC candidates 382241

**Inputs** · hail / orc oracles / oracle scroll / apprentice cantrips

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lozani.lua#L7) \[orc oracles\] · Lozani, Scribe, Supreme, Eldritch, Collective, Library, Mechanimagica, Anon, Crushbone, Kerra, Ridge, Better, knowledge, languages · greeting |
| event\_say · 8 | e.message:findi("orc oracles") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lozani.lua#L9) \[oracle scrolls / apprentice cantrips\] · Heard, Argh, Gemchopper, interrogating, rat-carcass, apprentice, beginning, cantrips · question |
| event\_say · 10 | e.message:findi("oracle scroll") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lozani.lua#L11) Orc, Mere, Nothing, illegible, decipher, scrolls, oracle, shaman · request, trade, question |
| event\_say · 12 | e.message:findi("apprentice cantrips") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lozani.lua#L13) Orc, Child's, Sometimes, Nothing, apprentice, necromancy, difficult, illegible, knowledge · request |
| event\_trade · 28 | Illegible Scroll #13225 + gold 4 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lozani.lua#L29) Hmmm, Aha, getting, spell, fine, gold, hope · trade • SummonItem pool Spell: Bone Walk #15351 \| Spell: Cure Blindness #15212 \| Spell: Spirit Sight #15079 \| Spell: Tainted Breath #15277 • Faction Gem Choppers #255 5 • Faction King Ak\`Anon #333 5 • Faction Merchants of Ak\`Anon #288 5 • Faction Dark Reflection #238 -5 • Faction The Dead #239 -5 • AddEXP 100 |
| event\_trade · 38 | offered\_item(e.trade, 13225) | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lozani.lua#L39) Sheesh, illegible, scroll, four, gold · trade |
| event\_trade · 40 | Illegible Cantrip #13845 + Illegible Cantrip #13845 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lozani.lua#L41) winning, honors, spell • SummonItem pool Spell: Bone Walk #15351 \| Spell: Cure Blindness #15212 \| Spell: Spirit Sight #15079 \| Spell: Tainted Breath #15277 • Faction Gem Choppers #255 5 • Faction King Ak\`Anon #333 5 • Faction Merchants of Ak\`Anon #288 5 • Faction Dark Reflection #238 -5 • Faction The Dead #239 -5 • AddEXP 100 |
| event\_trade · 50 | offered\_item(e.trade, 13845) | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lozani.lua#L51) illegible, cantrips |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01956

**Lunce Nasin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lunce_Nasin.lua)

NPC candidates 382139

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lunce_Nasin.lua#L3) Looking, empty, room · greeting, question |

## I01957

**Lythe Songbird** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lythe_Songbird.lua)

NPC candidates 382253

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lythe_Songbird.lua#L4) Don't, beautiful, music, tales · greeting, question · variable |
| event\_trade · 11 | Notice to Cease and Desist #9590 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Lythe_Songbird.lua#L12) What's, Stanos, Freeport, Haven't, Guards, swashbuckler, performing, fledgling, spreading, protect · question • set\_timer 'gate', 16 \* 1000 • set\_timer 'guard', 10 \* 1000 • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 25 | e.timer == 'guard' | spawn2 eq.ChooseRandom(382255,382256), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_timer · 25>31 | e.timer == 'guard' → npc.valid and (npc.NPCTypeID == 382255 or npc.NPCTypeID == 382256) | AddToHateList NPC.HateTop, 1 |

## I01958

**Marus Kemson** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marus_Kemson.lua)

NPC candidates 382129

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01959

**Marv Orilis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marv_Orilis.lua)

NPC candidates 382201

**Inputs** · hail / recently joined / protective clothing / rage sorcerer cap / rage sorcerer wristband / rage sorcerer gloves / rage sorcerer boots / rage sorcerer sleeves / rage sorcerer pantaloons / rage sorcerer robe / staff of dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marv_Orilis.lua#L4) \[recently joined\] · Dismal, Rage, necromancers, enchanters, magicians, recently, sorcerer · question |
| event\_say · 5 | e.message:findi("recently joined") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marv_Orilis.lua#L6) \[protective clothing / Staff of Dismal Rage\] · Dismal, Rage, Under, Opal, Darkbriar, Innoruuk, Prince, Hate, Staff, practitioner, protective, obtaining, outfitted, sorcerers · request, greeting |
| event\_say · 7 | e.message:findi("protective clothing") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marv_Orilis.lua#L8) \[rage sorcerer cap / rage sorcerer wristband / rage sorcerer gloves / rage sorcerer boots / rage sorcerer sleeves / rage sorcerer pantaloons / rage sorcerer robe\] · Curing, Kit, pantaloons, depending, materials, wristband, clothing · question • SummonItem Curing Kit #17125 |
| event\_say · 10 | e.message:findi("rage sorcerer cap") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marv_Orilis.lua#L11) \[silk thread\] · Rage, Sorcerer, Cap, Curing, Kit, Tattered, Pattern, components, hatchling, necessary, combine, monster • SummonItem Tattered Cap Pattern #19555 |
| event\_say · 13 | e.message:findi("rage sorcerer wristband") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marv_Orilis.lua#L14) \[silk thread\] · Rage, Sorcerer, Wristband, Curing, Kit, Tattered, Pattern, rattlesnake, components, hatchling, necessary, combine • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 16 | e.message:findi("rage sorcerer gloves") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marv_Orilis.lua#L17) \[silk thread\] · Rage, Sorcerer, Gloves, Curing, Kit, Tattered, Glove, Pattern, components, spiderling, hatchling, necessary, combine • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 19 | e.message:findi("rage sorcerer boots") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marv_Orilis.lua#L20) \[silk thread\] · Rage, Sorcerer, Boots, Curing, Kit, Tattered, Boot, Pattern, components, hatchling, necessary, combine, monster • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 22 | e.message:findi("rage sorcerer sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marv_Orilis.lua#L23) \[silk thread\] · Rage, Sorcerer, Sleeves, Curing, Kit, Tattered, Pattern, components, necessary, combine, monster, require • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 25 | e.message:findi("rage sorcerer pantaloons") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marv_Orilis.lua#L26) \[silk thread\] · Rage, Sorcerer, Pantaloons, Curing, Kit, Tattered, Leggings, Pattern, components, necessary, combine, monster, require • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 28 | e.message:findi("rage sorcerer robe") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marv_Orilis.lua#L29) \[silk thread\] · Rage, Sorcerer, Robe, Curing, Kit, Tattered, Pattern, components, necessary, tarantula, combine, monster • SummonItem Tattered Tunic Pattern #19556 |
| event\_say · 31 | e.message:findi("staff of dismal rage") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Marv_Orilis.lua#L32) Dismal, Rage, Freeport, Lately, Arcane, Scientists, Yovik, Splegle, Opal, Darkbriar, inquisitive, completed, destroyed, questions · request, directions |
| event\_trade · 39 | Yovik Splegle's Head #19935 | SummonItem Rough Hewn Dismal Staff #19924 |
| event\_trade · 42 | Rough Hewn Dismal Staff #19924 + Giant Rattlesnake Skin #19852 + Giant Leaf Scarab Eye #19936 | SummonItem Staff of Dismal Rage #19941 • Faction Dismal Rage #271 3 • Faction Knights of Truth #281 -3 • Faction Opal Darkbriar #296 3 • AddEXP 250 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01960

**Miocaei Herlsas** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua)

NPC candidates 382232

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Miocaei_Herlsas.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01961

**Nashia Lanseb** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Nashia_Lanseb.lua)

NPC candidates 382125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01962

**Nesin Tapper** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Nesin_Tapper.lua)

NPC candidates 382177

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Nesin_Tapper.lua#L3) fancy, order |

## I01963

**Nestral TGaza** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Nestral_TGaza.lua)

NPC candidates 382203

**Inputs** · hail / help / janam and rebby

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Nestral_TGaza.lua#L4) \[help\] · Barely, employed, someone, lately, really, alone · greeting · variable |
| event\_say · 5 | e.message:findi("help") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Nestral_TGaza.lua#L6) \[Janam and Rebby's\] · Yea, Geez, Start, Janam, Rebby's, someone, things · question |
| event\_say · 7 | e.message:findi("janam and rebby") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Nestral_TGaza.lua#L8) Janam, Rebby, Theater, Tranquil, Ashen, Order, West, Freeport, Don't, merchants, unnoticed, efforts, rascals, someone · request, directions · variable • SummonItem Message to Rebby #18923 |
| event\_trade · 16 | Rebby's Rat Whiskers #13158 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Nestral_TGaza.lua#L17) done · gratitude · variable • Faction Coalition of Tradefolk Underground #336 7 • Faction Coalition of Tradefolk #229 7 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • AddEXP 62 • GiveCash 7, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01964

**Netuk Phenzon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Netuk_Phenzon.lua)

NPC candidates 382191

**Inputs** · hail / mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Netuk_Phenzon.lua#L7) \[mission\] · Innoruuk, citizens, services, mission, welcome, fellow · greeting · variable |
| event\_say · 8 | e.message:findi("mission") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Netuk_Phenzon.lua#L9) Groflah, Steadirt, Freeport, End, miserable, parchment, business, recover, require · request |
| event\_trade · 16 | Tattered Flier #18818 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Netuk_Phenzon.lua#L17) Innoruuk, returned, spread, proud, land • SummonItem Spell: Siphon Strength #15343 • Faction Dismal Rage #271 1 • Faction Knights of Truth #281 -5 • Faction Opal Darkbriar #296 1 • AddEXP 500 • GiveCash 0, 0, 6, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01965

**Nexvok Thirod** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Nexvok_Thirod.lua)

NPC candidates 382236

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Nexvok_Thirod.lua#L6) Nexvok, Dismal, Rage, Heneva, Konious, Zarn, People, Pietro, associates, services, provide, regular, course |
| event\_trade · 12 | Tattered Note #18854 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Nexvok_Thirod.lua#L13) thanks · gratitude • SummonItem Dark Stained Robe\* #13562 • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01966

**Olunea Miltin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Olunea_Miltin.lua)

NPC candidates 382042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Olunea_Miltin.lua#L4) Try, Grub, Grog, patrons, supply, scare, fish, love · greeting, standing |
| event\_trade · 11 | Snapped Pole #13922 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Olunea_Miltin.lua#L12) stranger, another, seasons, afford, broken · gratitude • Faction The Freeport Militia #330 1 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 • AddEXP 100 • GiveCash 50, 0, 0, 0 • SummonItem Fishing Pole #13100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01967

**Opal Darkbriar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Opal_Darkbriar.lua)

NPC candidates 382213

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Opal_Darkbriar.lua#L6) excuse, prefer, alone, leave, left · greeting, standing |
| event\_trade · 12 | Tattered Note #18742 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Opal_Darkbriar.lua#L13) Guild, welcome, let's, robe, work · greeting • SummonItem Dark Stained Robe\* #13562 • Faction Opal Darkbriar #296 100 • Faction Dismal Rage #271 25 • Faction The Dead #239 25 • Faction Dark Reflection #238 25 • Faction Bloodsabers #221 25 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01968

**Palatos Kynarn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Palatos_Kynarn.lua)

NPC candidates 382237

**Inputs** · hail / captain / danaria sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Palatos_Kynarn.lua#L4) \[captain\] · Can't, captain, dilemma, anyone, desire, person · question |
| event\_say · 5 | e.message:findi("captain") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Palatos_Kynarn.lua#L6) establishment, fine |
| event\_say · 7 | e.message:findi("danaria sent me") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Palatos_Kynarn.lua#L8) \[captain\] · Danaria, misguided, business, captain, discuss, working · standing |
| event\_trade · 15 | Capt. Orlin's Spiced Ale #13817 + Capt. Orlin's Spiced Ale #13817 + Capt. Orlin's Spiced Ale #13817 + Capt. Orlin's Spiced Ale #13817 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Palatos_Kynarn.lua#L16) Ask, Unnnhh, Prexus, beacon, gnomes, build, drink, boat · request • [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Palatos_Kynarn.lua#L17) Palatos, Svinal, Wyspin, Gnome, North, Freeport, drunkedness, merchant, advises, seek · directions • SummonItem Beacon Mount #12145 • Faction Craftkeepers #231 1 • Faction High Council of Erudin #266 1 • Faction High Guard of Erudin #267 1 • Faction Heretics #265 -1 • AddEXP 100 |
| event\_trade · 25 | Boat Beacon #13818 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Palatos_Kynarn.lua#L26) Lenka, Stoutheart, captain, mething, little, thanks, money · request, gratitude • Faction Craftkeepers #231 1 • Faction High Council of Erudin #266 1 • Faction High Guard of Erudin #267 1 • Faction Heretics #265 -1 • AddEXP 200 • GiveCash 0, 0, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01995

**peasant woman** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/peasant_woman.lua)

NPC candidates 382019

**Inputs** · hail / i will take it \| take this water to him / water

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/peasant_woman.lua#L5) \[water\] · buckets, grunts, strain, fills, frail |
| event\_say · 6>7 | player:Class() == "Paladin" → e.message:findi("i will take it") or e.message:findi("take this water to him") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/peasant_woman.lua#L8) Surely, shallowly, grateful, breathe, brother, forever · request • SummonItem Bucket of Water #29008 |
| event\_say · 6>10 | player:Class() == "Paladin" → e.message:findi("water") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/peasant_woman.lua#L11) \[take this water to him\] · Aye, brother, burnin', needin', little, m'lord · request |

## I01969

**Pietro Zarn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Pietro_Zarn.lua)

NPC candidates 382195

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Pietro_Zarn.lua#L6) Pietro, Zarn, Innoruuk, Begone, commoner, interest, nothing, expect, speaks · standing · variable |
| event\_trade · 12 | Tattered Note #18743 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Pietro_Zarn.lua#L13) Innoruuk, Hopefully, Hall, Truth, Wear, battlefields, wonderful, knights, appear, beyond · conflict • SummonItem Faded Crimson Tunic\* #13561 • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • AddEXP 100 |
| event\_trade · 20 | Bayle List #18825 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Pietro_Zarn.lua#L21) Dismal, Rage, welcomed, deal · request · variable • SummonItem Rage War Maul #12153 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01970

**Plagus Ladeson** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua)

NPC candidates 382059

**Inputs** · hail / Milea \| milea is in east karana / Toala / milea is in east karana / new warrior / seek deeds / crave battle / veteran / new warrior \| seek deeds \| crave battle \| veteran

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L6) \[new warrior / veteran\] · Bunker, veteran, warrior, welcome · greeting, question · variable |
| event\_say · 7 | e.message:findi("Milea") and not e.message:findi("milea is in east karana") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L8) \[Toala\] · Milea, Clothspinner, Steel, Warrior, Qeynos, Freeport, Toala, adventure, attracted, probably, transfer, another · directions |
| event\_say · 9 | e.message:findi("Toala") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L10) Toala, Cain, Darkmoore, Qeynos, Norrath, strong-hearted, beautiful, romantic, chooses, mystery · question |
| event\_say · 11 | e.message:findi("milea is in east karana") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L12) Milea, Clothspinner, Cain, immediately, command, master, travel, allow · request, directions • SummonItem Sealed Note #18934 |
| event\_say · 14>15 | fac \< 5 → e.message:findi("new warrior") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L16) \[seek deeds / crave battle\] · Bunker, Steel, Warriors, strengths, battles, further, battle, growth · directions, question |
| event\_say · 14>17 | fac \< 5 → e.message:findi("seek deeds") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L18) \[Steel Warriors sent you\] · Steel, Warriors, Recently, Hog, Caller's, Inn, Freeport, Lady, Shae, Militia, frequent, involved, probably, matters · request, directions, question |
| event\_say · 14>19 | fac \< 5 → e.message:findi("crave battle") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L20) Aye, Ask, Cain, Darkmoore, Clan, Deathfist, shoulders, underhand, shoulder, striking, contact |
| event\_say · 14>21 | fac \< 5 → e.message:findi("veteran") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L22) \[Milea\] · Bunker, Hall, Steel, Qeynos, Milea, weaponmasters, apologize, bunker's, instead, joining |
| event\_say · 24>25 | fac == 5 → e.message:findi("new warrior") or e.message:findi("seek deeds") or e.message:findi("crave battle") or e.message:findi("veteran") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L26) Steel, Warriors, dislike, cause, guild, prove, worth |
| event\_say · 28>29 | fac \> 5 → e.message:findi("new warrior") or e.message:findi("seek deeds") or e.message:findi("crave battle") or e.message:findi("veteran") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L30) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · 39>40 | fac \< 5 → Sealed Letter #18814 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L41) Opal, Neriak, Acedemy's, Cain, Show, Toala, information, providing, regarding, furious, secrets · question • SummonItem Sealed Letter #18814 |
| event\_trade · 44>45 | fac == 5 → Sealed Letter #18814 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L46) Steel, Warriors, dislike, cause, guild, prove, worth |
| event\_trade · 48>49 | fac \> 5 → Sealed Letter #18814 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Plagus_Ladeson.lua#L50) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01996

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/player.lua#L7) Miocaei, Herlsas, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I01971

**Quan Nektogo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Quan_Nektogo.lua)

NPC candidates 382170

**Inputs** · hail / forge / dismal knight boots / dismal knight bracer / dismal knight breastplate / dismal knight gauntlets / dismal knight greaves / dismal knight helm / dismal knight vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Quan_Nektogo.lua#L4) Sorry, Freeport, Militia, Coalition, Tradefolk, imposed, nothing, friend, moment, heavy · trade |
| event\_say · 5 | e.message:findi("forge") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Quan_Nektogo.lua#L6) Inside, Weapons, buildings, freeport, armor, sold · directions |
| event\_say · 7 | e.message:findi("dismal knight boots") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Quan_Nektogo.lua#L8) \[forge\] · Dismal, Knight, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Cat, Pelts, Large, Leaf • SummonItem Crude Boot Mold #19634 |
| event\_say · 10 | e.message:findi("dismal knight bracer") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Quan_Nektogo.lua#L11) \[forge\] · Dismal, Knight, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Cat, Pelt, Leaf, Scarab, Sternite • SummonItem Crude Bracer Mold #19632 |
| event\_say · 13 | e.message:findi("dismal knight breastplate") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Quan_Nektogo.lua#L14) \[forge\] · Dismal, Knight, Breastplate, Water, Flask, Crude, Mold, Iron, Medium, Quality, Cat, Pelt, Giant, Leaf • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 16 | e.message:findi("dismal knight gauntlets") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Quan_Nektogo.lua#L17) \[forge\] · Dismal, Knight, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Cat, Pelt, Leaf, Scarab • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 19 | e.message:findi("dismal knight greaves") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Quan_Nektogo.lua#L20) \[forge\] · Dismal, Knight, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Cat, Pelts, Large, Leaf • SummonItem Crude Greaves Mold #19636 |
| event\_say · 22 | e.message:findi("dismal knight helm") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Quan_Nektogo.lua#L23) \[forge\] · Dismal, Knight, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Cat, Pelt, Large, Leaf, Scarab • SummonItem Crude Helm Mold #19631 |
| event\_say · 25 | e.message:findi("dismal knight vambraces") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Quan_Nektogo.lua#L26) \[forge\] · Dismal, Knight, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Cat, Pelt, Large • SummonItem Crude Vambrace Mold #19635 |
| event\_trade · 34 | Sharpened Dismal Long Sword #19928 + Giant Rattlesnake Skin #19852 | [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Quan_Nektogo.lua#L35) rattlesnake, substance, fashions, polishes, enemies • SummonItem Dismal Rage Long Sword #19940 • AddEXP 100 |
| event\_trade · 39 | Note to Quan Nektogo #19845 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Quan_Nektogo.lua#L40) \[dismal knight helm / dismal knight bracer / dismal knight gauntlets / dismal knight boots / dismal knight vambraces / dismal knight greaves / dismal knight breastplate\] · Sorry, Gunex, You'll, Mail, Assembly, Kit, breastplate, associate, construct, gauntlets, materials • SummonItem Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01972

**Raltur Caliskon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Raltur_Caliskon.lua)

NPC candidates 382220

**Inputs** · hail / serve innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Raltur_Caliskon.lua#L4) \[serve Innoruuk\] · Innoruuk, Soon, Dismal, Rage, Freeport, numbers, rampant, streets, welcome, within · greeting · variable |
| event\_say · 5 | e.message:findi("serve innoruuk") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Raltur_Caliskon.lua#L6) \[from the Shrine of Innoruuk\] · Wise, Dismal, Rage, Teir, Dal, Ours, Freeport, Militia, Sir, Lucan, Shrine, Innoruuk, Little, incompetence · request, directions, standing |
| event\_trade · 13 | Note #18822 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Raltur_Caliskon.lua#L14) \[mission\] · Antonius, Bayle, Knights, Truth, Dismal, Rage, Sir, Lucan, Lere, Innoruuk, infiltrators, shadowknight, alliance, pathetic • Faction Opal Darkbriar #296 1 • Faction Dismal Rage #271 1 • Faction Knights of Truth #281 -3 • AddEXP 5000 • GiveCash 0, 2, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01973

**Rolfic Gohar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Rolfic_Gohar.lua)

NPC candidates 382065

**Inputs** · hail / forge / dismal warrior breastplate / dismal warrior helm / dismal warrior bracer / dismal warrior gauntlet / dismal warrior boot / dismal warrior vambrace / dismal warrior greave

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Rolfic_Gohar.lua#L4) struggling, merchant, purchase, trinkets, amongst · question |
| event\_say · 5 | e.message:findi("forge") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Rolfic_Gohar.lua#L6) freeport, forges · directions |
| event\_say · 7 | e.message:findi("dismal warrior breastplate") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Rolfic_Gohar.lua#L8) \[forge\] · Dismal, Warrior, Breastplate, Water, Flask, Crude, Mold, Iron, Coyote, Pelt, Dune, Tarantula, Thorax, Abdomen • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 10 | e.message:findi("dismal warrior helm") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Rolfic_Gohar.lua#L11) \[forge\] · Dismal, Warrior, Helm, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Desert, Tarantula, Eyes • SummonItem Crude Helm Mold #19631 |
| event\_say · 13 | e.message:findi("dismal warrior bracer") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Rolfic_Gohar.lua#L14) \[forge\] · Dismal, Warrior, Mail, Bracer, Water, Flask, Crude, Mold, Iron, Ruined, Coyote, Pelt, Dune, Spiderling • SummonItem Crude Bracer Mold #19632 |
| event\_say · 16 | e.message:findi("dismal warrior gauntlet") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Rolfic_Gohar.lua#L17) \[forge\] · Dismal, Warrior, Gauntlets, Water, Flask, Gauntlet, Mold, Crude, Iron, Ruined, Coyote, Pelt, Dune, Spiderling • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 19 | e.message:findi("dismal warrior boot") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Rolfic_Gohar.lua#L20) \[forge\] · Dismal, Warrior, Mail, Boots, Water, Flask, Boot, Mold, Crude, Iron, Ruined, Coyote, Pelts, Dune • SummonItem Crude Bracer Mold #19632 |
| event\_say · 22 | e.message:findi("dismal warrior vambrace") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Rolfic_Gohar.lua#L23) \[forge\] · Dismal, Warrior, Vambraces, Water, Flask, Crude, Vambrace, Mold, Iron, Low, Quality, Coyote, Pelt, Desert • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 25 | e.message:findi("dismal warrior greave") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Rolfic_Gohar.lua#L26) \[forge\] · Dismal, Warrior, Greaves, Water, Flask, Crude, Mold, Iron, Low, Quality, Coyote, Pelts, Desert, Tarantula • SummonItem Crude Greaves Mold #19636 |
| event\_trade · 34 | Sealed Letter #26644 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Rolfic_Gohar.lua#L35) \[dismal warrior helm / dismal warrior bracer / dismal warrior gauntlets / dismal warrior boots / dismal warrior vambraces / dismal warrior greaves / dismal warrior breastplate\] · Mail, Assembly, Kit, construction, breastplate, affordable, construct, endeavors • SummonItem Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01974

**Saxarivza Zaxun** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Saxarivza_Zaxun.lua)

NPC candidates 382205

**Inputs** · hail / devoted to innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Saxarivza_Zaxun.lua#L6) \[devoted to Innoruuk devoted to Innoruuk\] · Salutations, High, Priest, Perrir, Innoruuk, Spires, followers, hierarchy, brother, devoted, among · directions, question · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Saxarivza_Zaxun.lua#L6) Innoruuk, devoted |
| event\_say · 7 | e.message:findi("devoted to innoruuk") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Saxarivza_Zaxun.lua#L8) Neriak, Spires, Innoruuk, Perrir, presence, requests, brother, inform, note · request · variable • SummonItem Note of Recommendation #18148 |
| eq.reject\_say · 15 | random\_result == 1 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Saxarivza_Zaxun.lua#L16) Slime, common, didn't, temper, sewer, speak |
| eq.reject\_say · 17 | random\_result == 2 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Saxarivza_Zaxun.lua#L18) breath · standing, conflict, question |
| eq.reject\_say · 19 | random\_result == 3 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Saxarivza_Zaxun.lua#L20) Leave, blithering, decide, myself, tongue, wonder · directions, standing, conflict, question |
| eq.reject\_say · 21 | otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Saxarivza_Zaxun.lua#L22) talking, refuse, novel, lump · standing |

## I01975

**Sir Artanis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sir_Artanis.lua)

**Inputs** · befallen

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("befallen") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sir_Artanis.lua#L4) Valeron, Dushire, Norrath, Knights, Truth, directly, monster, putting, someday, swiftly · request, directions |
| event\_trade · 11 | Scroll of the Burning Dead #18474 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sir_Artanis.lua#L12) Marr, Burning, Dead, Marnek, stopped, blade · directions, question |
| event\_trade · 13 | Ghostly Bridle #31492 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sir_Artanis.lua#L14) valiant, beyond, horses, master, grave • SummonItem Bridle of Sir Ariam #31496 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01976

**Sir Lucan D-Lere** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sir_Lucan_D-Lere.lua)

NPC candidates 382202

**Inputs** · hail / shrine of innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sir_Lucan_D-Lere.lua#L6) City, Hall, Unless, complaints, interested, business, personal, citizen · greeting |
| event\_say · 7 | e.message:findi("shrine of innoruuk") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sir_Lucan_D-Lere.lua#L8) Pietro, Commonlands, Qeynos, Hall, Truth, Dismal, Rage, information, messenger, business, carrying, reported · request |
| event\_death\_complete · - | — | spawn2 #Sir\_Lucan\_D\`Lere · 382244, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · 19 | Note #18822 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sir_Lucan_D-Lere.lua#L20) Antonius, Bayle, Knights, Truth, Freeport, Try, bloodstained, allegiance, alliance, messages, staining · request, hunt, directions, conflict • Faction The Freeport Militia #330 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Knights of Truth #281 -20 • Faction Priests of Marr #362 -20 • AddEXP 5000 • GiveCash 0, 10, 0, 0 |
| event\_trade · 28 | Slashed Militia Tunic #13926 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sir_Lucan_D-Lere.lua#L29) Alayle, Freeport, Militia, Unfortunately, Knights, Truth, North, importance, assisting, nothing, suggest, spend · directions, gratitude, question • Faction The Freeport Militia #330 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Knights of Truth #281 -40 • Faction Priests of Marr #362 -40 • AddEXP 7500 • GiveCash 0, 0, 7, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01977

**Soulbinder Grunson** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Soulbinder_Grunson.lua)

NPC candidates 382159

**Inputs** · Hail / bind my soul / identify this mangled head \| druid\_epic \| 3 / one \| druid\_epic \| 3

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Soulbinder_Grunson.lua#L6) \[bind my soul bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Soulbinder_Grunson.lua#L6) bind, soul |
| event\_say · 7 | e.message:findi("bind my soul") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Soulbinder_Grunson.lua#L8) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_say · 10 | qglobals\["druid\_epic"\] == "3" and e.message:findi("identify this mangled head") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Soulbinder_Grunson.lua#L11) \[one\] · soulbinders, purged, magic, ranks, deal · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Soulbinder_Grunson.lua#L11) See source |
| event\_say · 12 | qglobals\["druid\_epic"\] == "3" and e.message:findi("one") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Soulbinder_Grunson.lua#L13) Caskin, membership, remember, mention, assure, friend · standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01978

**Sten Harnak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua)

NPC candidates 382108

**Inputs** · hail / what work / what specific test / what recipe / armguard / bracer / gauntlet / boot / a helm / greave / breastplate / important task / collect some warbead

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L4) \[work\] · Sten, Harnak, Virtuoso, Freeport, performance, songweaving, training, concert, studied · greeting · variable |
| event\_say · 5 | e.message:findi("what work") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L6) \[specific tests\] · determination, songweaver, completed, complete, concerts · standing |
| event\_say · 7 | e.message:findi("what specific test") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L8) \[recipes\] · Freeport, First, Songweavers, Assembly, Kit, appropriate, magically, materials, musicians, respected • SummonItem Songweavers Assembly Kit #17257 |
| event\_say · 10 | e.message:findi("what recipe") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L11) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates / want / I want to craft a helm\] · Songweavers, Platemail, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, breastplate, components, available, difficult, necessary · request |
| event\_say · 12 | e.message:findi("armguard") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L13) Armguards, 2, Bricks, Crude, Iron, Ore, 1, Preserved, Snake, Eye, Burned, Lightstone, Mead, Songweavers • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 15 | e.message:findi("bracer") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L16) 1, Brick, Crude, Iron, Ore, 2, Chunks, Meat, Black, Wolf, Skin, Cats, Eye, Agate • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 18 | e.message:findi("gauntlet") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L19) Keeping, 3, Bricks, Crude, Iron, Ore, 1, Fire, Beetle, Eye, Orc, Pawn, Pick, 2 · directions • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 21 | e.message:findi("boot") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L22) Boots, 3, Bricks, Crude, Iron, Ore, 1, Ruined, Bear, Pelt, Severed, Orc, Foot, Songweavers • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 24 | e.message:findi("a helm") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L25) 2, Bricks, Crude, Iron, Ore, 1, Ruined, Wolf, Pelt, Deathfist, Pawn, Scalp, Barley, Songweavers · standing, conflict · variable • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 27 | e.message:findi("greave") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L28) Greaves, 4, Bricks, Crude, Iron, Ore, 2, Spiderling, Eyes, 1, Lion, Tail, Bottle, Grizzly · request • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 30 | e.message:findi("breastplate") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L31) \[important task\] · 5, Bricks, Crude, Iron, Ore, 1, Coyote, Skull, Snake, Bile, Enlarged, Fire, Beetle, Leg · request • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 33 | e.message:findi("important task") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L34) \[collect some warbeads\] · Orcs, Commonlands, Regardless, Obtaining, stockpiling, surrounding, increased, actually, numerous · request, question |
| event\_say · 35 | e.message:findi("collect some warbead") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L36) Orc, Chieftans, Chief, Fosloas, Diedridan, Kelleru, battlefield, companions, specific, warbeads, forward · request |
| event\_trade · 43 | Chief Fosloas Warbeads #9924 + Chief Diedridans Warbeads #9925 + Chief Kellerus Warbeads #9926 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Sten_Harnak.lua#L44) work · variable • SummonItem Etched Songweavers Longsword #9935 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01979

**Talym Shoontar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Talym_Shoontar.lua)

NPC candidates 382246

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Talym_Shoontar.lua#L3) hope, hunt · hunt, greeting · variable |
| event\_signal · 8 | e.signal == 1 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Talym_Shoontar.lua#L9) Antonius, Bayle, blithering, fool · conflict |
| event\_signal · 10 | e.signal == 2 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Talym_Shoontar.lua#L11) Tlin, smash, face |

## I01906

**The Seaking** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/382238.lua)

NPC candidates 382238

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 14 | set\_proximity xloc - 40, xloc + 40, yloc - 40, yloc + 40 |
| event\_enter · - | — | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/382238.lua#L12) another, spirit, moves, land |

## I01980

**Toala Nehron** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toala_Nehron.lua)

NPC candidates 382085

**Inputs** · hail / opal / cain darkmoore / have time / lenka stoutheart / have time \| lenka stoutheart

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toala_Nehron.lua#L12) \[have time\] · Toala, Nehron, Steel, Warriors, aspiring, another, warrior, welcome, friend · greeting |
| event\_say · 13 | e.message:findi("opal") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toala_Nehron.lua#L14) \[Cain Darkmoore\] · Opal, Darkbriar, Cain, Darkmoore, Academy, Arcane, Science, knowledge, librarian, happened, hearted, nothing · question |
| event\_say · 15 | e.message:findi("cain darkmoore") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toala_Nehron.lua#L16) Cain, Darkmoore, Steel, Warriors, guildmaster, mightiest, strongest, handsome, manliest |
| event\_say · 17>18 | fac \< 5 → e.message:findi("have time") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toala_Nehron.lua#L19) \[Lenka Stoutheart\] · Lenka, Stoutheart, Toala, Bronto, navigator, mountain, reported, someone, walking · gratitude, trade, question |
| event\_say · 17>20 | fac \< 5 → e.message:findi("lenka stoutheart") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toala_Nehron.lua#L21) Lenka, Stoutheart, Steel, Warriors, Wolves, North, Halas, Blue, Beast, adventurer, barbarian, continent, trained, travels · directions |
| event\_say · 23>24 | fac == 5 → e.message:findi("have time") or e.message:findi("lenka stoutheart") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toala_Nehron.lua#L25) Steel, Warriors, dislike, cause, guild, prove, worth |
| event\_say · 27>28 | fac \> 5 → e.message:findi("have time") or e.message:findi("lenka stoutheart") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toala_Nehron.lua#L29) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · 38>39 | fac \< 5 → Sealed Letter #18814 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toala_Nehron.lua#L40) Cain, Neither, Academy, Arcane, Science, Shintl, Hollish, Put, believe, combine, command, courier, faction · request, hunt, question • SummonItem Toala's Box for heads #17971 • AddEXP 500 |
| event\_trade · 38>44 | fac \< 5 → Box with Two Heads #12246 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toala_Nehron.lua#L45) Opal, Shintl, formulate, complete, halfling, killing, started · request, gratitude • Faction Steel Warriors #311 10 • Faction Guards of Qeynos #262 2 • Faction Knights of Truth #281 2 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • AddEXP 2000 • GiveCash 0, 10, 2, 0 |
| event\_trade · 55>56 | fac == 5 → Sealed Letter #18814 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toala_Nehron.lua#L57) Steel, Warriors, dislike, cause, guild, prove, truly |
| event\_trade · 59>60 | fac \> 5 → Sealed Letter #18814 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toala_Nehron.lua#L61) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01981

**Tohsan Hallard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tohsan_Hallard.lua)

NPC candidates 382143

**Inputs** · hail / special offer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tohsan_Hallard.lua#L4) \[special offer\] · Hallard's, Commonlands, littering, obtained, begging, special, weapons · directions, greeting, trade |
| event\_say · 5 | e.message:findi("special offer") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tohsan_Hallard.lua#L6) Highpass, Hold, returned, lottery, pieces, silver, ticket · trade |
| event\_trade · 13 | Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tohsan_Hallard.lua#L14) Highpass, promised, season's, lottery, mention, course · trade • SummonItem pool Lottery Ticket # 14350 #12264 \| Lottery Ticket # 14001 #12265 \| Lottery Ticket # 15600 #12261 \| Lottery Ticket # 15601 #12262 \| Lottery Ticket # 15602 #12263 \| Lottery Ticket # 16568 #12266 • Faction Coalition of Tradefolk #229 1 • Faction Knights of Truth #281 1 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 1 • AddEXP 200 • GiveCash 0, 3, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01982

**Ton Twostring** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ton_Twostring.lua)

NPC candidates 382120

**Inputs** · Hail / what mail / agent / interested / deliver to kelethin / deliver to highpass

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ton_Twostring.lua#L4) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 5 | e.message:findi("what mail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ton_Twostring.lua#L6) \[agents / interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, courier · trade, question |
| event\_say · 7 | e.message:findi("agent") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ton_Twostring.lua#L8) Silna, Songsmith, Travis, Two, Tone, Drizda, Tunesinger, Dark, Deathsinger, Felisity, Starbright, two-tone, report |
| event\_say · 9 | e.message:findi("interested") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ton_Twostring.lua#L10) \[deliver / Kelethin / Highpass\] · Highpass, Kelethin, messages, deliver, mail · request, directions, question |
| event\_say · 11 | e.message:findi("deliver to kelethin") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ton_Twostring.lua#L12) Idia, Kelethin, compensate, troubles, guild, pouch, bard · request, directions • SummonItem Pouch of Mail (Kelethin) #18167 |
| event\_say · 14 | e.message:findi("deliver to highpass") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ton_Twostring.lua#L15) Lislia, Goldtune, Highpass, compensate, entrance, highkeep, troubles, pouch · request, directions • SummonItem Pouch of Mail (Highpass) #18156 |
| event\_trade · 23 | Pouch of Mail (Freeport) #18164 + Pouch of Mail (Freeport) #18166 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Ton_Twostring.lua#L24) interested, noteworthy, troubles, service, done · request, trade • Faction League of Antonican Bards #284 10 • Faction Knights of Truth #281 10 • Faction Guards of Qeynos #262 10 • Faction Ring of Scale #304 -30 • Faction Mayong Mistmoore #285 -30 • AddEXP 100 • GiveCash 0, 0, eq.ChooseRandom(8,9,10,11,12), 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01983

**Tovan Tenlah** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tovan_Tenlah.lua)

NPC candidates 382209

**Inputs** · hail / gear / next task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tovan_Tenlah.lua#L4) \[gear / line of work\] · Nestrals, employees, necessary, outfitted, suppose, people · question |
| event\_say · 5 | e.message:findi("gear") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tovan_Tenlah.lua#L6) \[next task\] · Verona, Rankin, outfitted, clothing, tailored, traders, inform · request • SummonItem Note to Verona Rankin #19846 |
| event\_say · 8 | e.message:findi("next task") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tovan_Tenlah.lua#L9) Ready, Outside, Freeports, South, Rigg, Nostra, Coalition, Tradefolk, Freeport, Militia, instructions, intermediary, associates, carefully · request, directions, question • SummonItem Bent Playing Card #19917 |
| event\_trade · 17 | Rough Blue Gem #19918 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tovan_Tenlah.lua#L18) Sharpen, Verona, Rankin, rattlesnake, dagger, skin • SummonItem Faceted Blue Gem #19919 • SummonItem Dull Coalition Dirk #19920 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01984

**Toxdil** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toxdil.lua)

NPC candidates 382109

**Inputs** · hail / deadly liquid / gem of righteousness

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toxdil.lua#L4) \[deadly liquid\] · Correct, Toxdil, Whatever, allegiance, militia, reasons, brings, deadly · directions, question |
| event\_say · 5>6 | player:Class() == "Rogue" → e.message:findi("deadly liquid") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toxdil.lua#L7) 20, Commonlands, called, deadly, liquid, pieces, rogues · directions, trade |
| event\_say · 5>8 | player:Class() == "Rogue" → e.message:findi("gem of righteousness") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toxdil.lua#L9) Imagine, Worthless, merchant, remember, crystal, looking, bother |
| event\_trade · 17 | Sparkling Sapphire #12353 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Toxdil.lua#L18) worthless, anywhere, believe, handing, sparkle · conflict • SummonItem Tiny Key #12351 • AddEXP 15000 |
| event\_trade · 22 | Snake Venom Sac #14017 + Snake Venom Sac #14017 + gold 20 | SummonItem Snake Venom #14016 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01905

**Translocator Setikan** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/%2523Translocator_Setikan.lua)

NPC candidates 382243

**Inputs** · hail / ocean of tears

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/%2523Translocator_Setikan.lua#L3) \[Ocean of Tears Ocean of Tears\] · Academy, Arcane, Sciences, Ocean, Tears, investigate, companion, transport, meantime, problems · directions, greeting · variable • [L3 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/%2523Translocator_Setikan.lua#L3) Ocean, Tears |
| event\_say · 4 | e.message:findi("ocean of tears") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/%2523Translocator_Setikan.lua#L5) See source |

## I01985

**Trithalis Leredar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Trithalis_Leredar.lua)

NPC candidates 382144

**Inputs** · hail / robe pattern

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Trithalis_Leredar.lua#L3) Trithalis, Leredar, Using, detailing, tailoring, mystical, patterns, powerful · request, greeting |
| event\_say · 4>5 | e.message:findi("robe pattern") → player.RaceName == "Human" | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Trithalis_Leredar.lua#L6) pattern, tailor, robe, wish |
| event\_say · 4>7 | e.message:findi("robe pattern") → otherwise | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Trithalis_Leredar.lua#L8) Begone, amongst, deserve, pattern, share, truly · gratitude, standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01986

**Tykar Renlin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tykar_Renlin.lua)

NPC candidates 382242

**Inputs** · lucan / hail / zimel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("lucan") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tykar_Renlin.lua#L4) Zimel, begging, friend, jailed, merely, ruler |
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tykar_Renlin.lua#L6) coppers, thirsty, spare, soul · question |
| event\_say · 7 | e.message:findi("zimel") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tykar_Renlin.lua#L8) Zimel, Maybe, uncertain, parched, flavor, friend, loosen · question |
| event\_trade · 17 | Drom's Champagne #13829 + Drom's Champagne #13829 + Drom's Champagne #13829 + Drom's Champagne #13829 |  |
| event\_trade · 20 | Drom's Champagne #13829 + Drom's Champagne #13829 + Drom's Champagne #13829 |  |
| event\_trade · 22 | Drom's Champagne #13829 + Drom's Champagne #13829 |  |
| event\_trade · 24 | Drom's Champagne #13829 |  |
| event\_trade · 28 | champagne \> 0 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tykar_Renlin.lua#L30) Oooh, Maybe, another, almost, loose, taste, trick |
| event\_trade · 35 | morechampagne == 1 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Tykar_Renlin.lua#L36) Zimel, Freeport, Militia, released, blanket, reached, beggar, fellow · request, question • SummonItem Bunker Cell #1 #12196 • AddEXP 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01987

**Venox Tarkog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Venox_Tarkog.lua)

NPC candidates 382229

**Inputs** · hail / innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Venox_Tarkog.lua#L6) \[Innoruuk\] · Dismal, Rage, Innoruuk, disposal, priests, release, welcome, shrine · greeting |
| event\_say · 7 | e.message:findi("innoruuk") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Venox_Tarkog.lua#L8) Prince, Hate, Innoruuk, Pietro, Zarn, Dismal, Rage, understand, beliefs, someone, better, create |
| event\_trade · 14 | Tattered Note #18744 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Venox_Tarkog.lua#L15) Dismal, Rage, Put, Prince, Hate, Innoruuk, Destroy, follower, together, belongs, oppose, within · hunt, directions • SummonItem Faded Crimson Tunic\* #13561 • Faction Dismal Rage #271 100 • Faction Knights of Truth #281 -15 • Faction Opal Darkbriar #296 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01988

**Verona Rankin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Verona_Rankin.lua)

NPC candidates 382206

**Inputs** · hail / boot / bracer / cap / glove / legging / sleeve / tunic / silk thread

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Verona_Rankin.lua#L4) Coalition, Tradefolk, Tovan, Tenlah, employee, suggest, excuse, speak, work |
| event\_say · 5 | e.message:findi("boot") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Verona_Rankin.lua#L6) \[silk thread\] · Coalition, Trader, Boots, Curing, Kit, Tattered, Boot, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 9 | e.message:findi("bracer") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Verona_Rankin.lua#L10) \[silk thread\] · Coalition, Trader, Bracer, Curing, Kit, Tattered, Wristband, Pattern, components, spiderling, necessary, combine, require • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 13 | e.message:findi("cap") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Verona_Rankin.lua#L14) \[silk thread\] · Coalition, Trader, Cap, Curing, Kit, Tattered, Coif, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonItem Tattered Cap Pattern #19555 |
| event\_say · 17 | e.message:findi("glove") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Verona_Rankin.lua#L18) \[silk thread\] · Coalition, Trader, Gloves, Curing, Kit, Tattered, Glove, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 21 | e.message:findi("legging") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Verona_Rankin.lua#L22) \[silk thread\] · Coalition, Trader, Leggings, Curing, Kit, Tattered, Pant, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 25 | e.message:findi("sleeve") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Verona_Rankin.lua#L26) \[silk thread\] · Coalition, Trader, Sleeves, Curing, Kit, Tattered, Pattern, rattlesnake, components, spiderling, necessary, combine • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 29 | e.message:findi("tunic") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Verona_Rankin.lua#L30) \[silk thread\] · Coalition, Trader, Tunic, Curing, Kit, Tattered, Pattern, rattlesnake, components, necessary, tarantula, combine • SummonItem Tattered Tunic Pattern #19556 |
| event\_say · 33 | e.message:findi("silk thread") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Verona_Rankin.lua#L34) 2, Spiderling, Silk, tailor, thread, town · directions |
| event\_trade · 41 | Note to Verona Rankin #19846 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Verona_Rankin.lua#L42) \[Gloves / Boots / Bracer / Cap / Leggings / Sleeves / Tunic\] · Tovan, Use, Curing, Kit, Coalition, Trader, Gloves, Boots, Bracer, Cap, Leggings, Sleeves, Tunic, construct · question |
| event\_trade · 43 | Faceted Blue Gem #19919 + Sharpened Coalition Dirk #19925 + Rattlesnake Skin #19850 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Verona_Rankin.lua#L44) Innoruuk, followers, yourself, proven, worthy, cause · request, standing • SummonItem Coalition Trader Dirk #19937 • Faction Coalition of TradeFolk III #5015 1 • Faction Coalition of Tradefolk #229 1 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01989

**Vesagar Nekio** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Vesagar_Nekio.lua)

NPC candidates 382226

**Inputs** · hail / cure poison / cure disease / require healing / cure poison \| cure disease \| require healing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Vesagar_Nekio.lua#L8) \[cure poison / cure disease / require healing\] · Vesagar, Nekio, Innoruuk, disease, healing, require, servant, welcome · greeting |
| event\_say · 9 | e.message:findi("cure poison") and fac \<= 5 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Vesagar_Nekio.lua#L10) Ally, Dismal, Rage, poison, free • CastSpell 203, player.ID |
| event\_say · 12 | e.message:findi("cure disease") and fac \<= 5 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Vesagar_Nekio.lua#L13) Ally, Dismal, Rage, disease, free • CastSpell 213, player.ID |
| event\_say · 15 | e.message:findi("require healing") and fac \<= 5 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Vesagar_Nekio.lua#L16) 10, wounds, coins, hands, gold, palm · trade |
| event\_say · 17 | (e.message:findi("cure poison") or e.message:findi("cure disease") or e.message:findi("require healing")) and fac \> 5 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Vesagar_Nekio.lua#L18) Blasphemer, Dismal, Rage, Run, ally, legs |
| event\_trade · 24>25 | gold 10 → player:GetFaction(NPC) \<= 5 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Vesagar_Nekio.lua#L26) Prince, Hate, heavier, pockets, having, proven, wounds · trade • CastSpell 17, player.ID |
| event\_trade · 24>28 | gold 10 → otherwise | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Vesagar_Nekio.lua#L29) Blasphemer, Dismal, Rage, Run, ally, legs • GiveCash 0, 0, 10, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01990

**Wenden Blackhammer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Wenden_Blackhammer.lua)

NPC candidates 382150

**Inputs** · hail / repaired / unjeweled dragon head hilt / Severely Damaged Dragon Head Hilt / hilt / golem / rejesiam

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | player:Class() == "Warrior" → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Wenden_Blackhammer.lua#L7) specific, busy · question |
| event\_say · 5>8 | player:Class() == "Warrior" → e.message:findi("repaired") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Wenden_Blackhammer.lua#L9) repaired, hilt, i'll |
| event\_say · 5>10 | player:Class() == "Warrior" → e.message:findi("unjeweled dragon head hilt") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Wenden_Blackhammer.lua#L11) different, expensive, settings, whatever, forever · request |
| event\_say · 5>12 | player:Class() == "Warrior" → e.message:findi("Severely Damaged Dragon Head Hilt") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Wenden_Blackhammer.lua#L13) Unfortunately, components, reforged, whatever, correct, finding · request |
| event\_say · 5>14 | player:Class() == "Warrior" → e.message:findi("hilt") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Wenden_Blackhammer.lua#L15) \[repaired\] · repaired, knowing, hilts, made · question |
| event\_say · 5>16 | player:Class() == "Warrior" → e.message:findi("golem") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Wenden_Blackhammer.lua#L17) constructions, powerful, magical, center, golems · directions |
| event\_say · 5>18 | player:Class() == "Warrior" → e.message:findi("rejesiam") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Wenden_Blackhammer.lua#L19) Rejesiam, Kunark, Mentrax, Mountainbone, Wenden, particularly, mountains, fortress, frontier, mountain · directions |
| event\_trade · 27 | Unjeweled Dragon Head Hilt #20668 + Diamond #10037 + Black Sapphire #10036 + Jacinth #10053 | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Wenden_Blackhammer.lua#L28) Wenden, That's, impressive, strangely, familiar, material, pressing • SummonItem Jeweled Dragon Head Hilt #20671 • AddEXP 1000 |
| event\_trade · 32 | Severely Damaged Dragon Head Hilt #20669 + Rejesiam Ore #20666 + Ball of Everliving Golem #20677 | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Wenden_Blackhammer.lua#L33) resonance, balance, bending, handing, shaping • SummonItem Finely Crafted Dragon Head Hilt #20672 • AddEXP 1000 |
| event\_trade · 37 | Severely Damaged Dragon Head Hilt #20669 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Wenden_Blackhammer.lua#L38) materials, material, powerful, rejesiam, severely · directions, question • SummonItem Severely Damaged Dragon Head Hilt #20669 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01991

**Xelha Nevagon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Xelha_Nevagon.lua)

NPC candidates 382215

**Inputs** · hail / assist the great xelha

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| xelha\_faction · - | — | Faction Dismal Rage #271 1 |
| xelha\_faction · - | — | Faction Knights of Truth #281 -1 |
| xelha\_faction · - | — | Faction Opal Darkbriar #296 1 |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Xelha_Nevagon.lua#L14) \[assist the great Xelha\] · Xelha, Nevagon, necromancer, apprentice, recruit, waiting, assist · question |
| event\_say · 15>16 | e.message:findi("assist the great xelha") → fac \<= 4 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Xelha_Nevagon.lua#L17) Fantastic, Stick, Fetch, Xelha, Begone, components, spiderling, following, collect, quickly · request, standing, question |
| event\_say · 15>18 | e.message:findi("assist the great xelha") → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Xelha_Nevagon.lua#L19) talking, refuse, novel, lump · standing |
| event\_trade · 28 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Xelha_Nevagon.lua#L29) Excellent, Innoruuk, Continue, favorably, service, caused, helper, little • xelha\_faction xelha\_faction e • AddEXP 20 • GiveCash 0, 0, 1, 0 |
| event\_trade · 34 | fac \<= 4 and Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 + Fire Beetle Eye #10307 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Xelha_Nevagon.lua#L35) Bah, Innoruuk, knowledge, summoning, complete, current, mixture · gratitude • SummonItem pool Spell: Cavorting Bones #15338 \| Spell: Reclaim Energy #15331 • xelha\_faction xelha\_faction e • AddEXP 40 • GiveCash 0, 5, 0, 0 |
| event\_trade · 41 | fac \<= 4 and Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 + Spiderling Silk #13099 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Xelha_Nevagon.lua#L42) Let's, Xelha, Xelha's, Sparkler, cyclops, neither, serving, really, reward · request, gratitude, standing • SummonItem Xelha's Sparkler #12247 • xelha\_faction xelha\_faction e • AddEXP 60 • GiveCash 0, 3, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01992

**Zenita D-Rin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zenita_D-Rin.lua)

NPC candidates 382210

**Inputs** · hail / lens / play a game of chance / fight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zenita_D-Rin.lua#L4) realized, whelps, waste, chat, love · greeting |
| event\_say · 5 | e.message:findi("lens") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zenita_D-Rin.lua#L6) \[fight / play a game of chance\] · Spare, Lens, Zenita, chance, obtain, fight, game, play · directions |
| event\_say · 7 | e.message:findi("play a game of chance") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zenita_D-Rin.lua#L8) King, Naythox, Innoruuks, Kiss, Death, Chops, Hops, Spare, Lens, barkeep, bottle, rather, return, simple · request, directions, trade, conflict |
| event\_say · 9 | e.message:findi("fight") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zenita_D-Rin.lua#L10) Darn, hoping, fight, hear, word • attack player.Name |
| event\_trade · 17 | King Card #22298 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zenita_D-Rin.lua#L18) Spare, Lens, thought, square, sight, deck, fair • SummonItem Telescope Lens #13279 • AddEXP 500 |
| event\_trade · 22 | Innoruuk's Kiss of Death #13121 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zenita_D-Rin.lua#L23) pulled, card • SummonItem pool Castle Card #22293 \| Beggar Card #22294 \| Joker Card #22295 \| Wild Card #22296 \| Queen Card #22297 \| King Card #22298 \| Knight Card #22299 |
| event\_trade · 25 | item\_lib.check\_turn\_in(e.trade, {item1 = 22299} or {item1 = 22297} or {item1 = 22296} or {item1 = 22294} or {item1 = 22293}) | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zenita_D-Rin.lua#L26) Bad, aren't, beggar, strong, suits, lose · variable |
| event\_trade · 27 | Joker Card #22295 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zenita_D-Rin.lua#L28) represents, yourself, drawn, best, card · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01993

**Zhem Xecia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zhem_Xecia.lua)

NPC candidates 382207

**Inputs** · hail / serve the dismal rage / further instruction

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zhem_Xecia.lua#L4) \[serve the Dismal Rage\] · Dismal, Rage, meaningless, clerics, looking, suggest, banter · directions, question |
| event\_say · 5 | e.message:findi("serve the dismal rage") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zhem_Xecia.lua#L6) \[further instruction\] · Dismal, Rage, Norrath, Jerra, Renlock, instruction, creatures, obtaining, outfitted, familiar · request • SummonItem Note to Jerra Renlock #19844 |
| event\_say · 8 | e.message:findi("further instruction") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zhem_Xecia.lua#L9) Dismal, Rage, Sentries, Passion, Ulia, Yovar, Freeport, Seek, attempting, arrogance, insidious, believed, citizens · request, directions, warning, question |
| event\_trade · 16 | Ulia Yovar's Head #19933 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freeporteast/Zhem_Xecia.lua#L17) Dismal, Rage, stronger, reward, makes, work · request, gratitude · variable • SummonItem Dismal Rage Flail #19939 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

