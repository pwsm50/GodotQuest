# Oggok · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Ambassador K-Ryn](#i04289) · [Artisan Garth Okken](#i04290) · [Baddi Waca](#i04291) · [Bakrishal](#i04292) · [Bonlarg](#i04293) · [Bordag](#i04288) · [Bozlum Blossom](#i04294) · [Brokk Boxtripper](#i04295) · [Chef Dooga](#i04296) · [Clurg](#i04297) · [Crunga](#i04298) · [Emissary Glib](#i04299) · [Erung](#i04300) · [Exterminator Glurg](#i04301) · [Grapok](#i04302) · [Grevak](#i04303) · [Gronk](#i04304) · [Guntrik](#i04305) · [Horgus](#i04306) · [Kizrak the Tyrant](#i04307) · [Kogna](#i04308) · [Lork](#i04309) · [Marda](#i04310) · [Mooglan](#i04311) · [Murak](#i04312) · [Ogomok](#i04313) · [player](#i04321) · [Puwdap](#i04314) · [Ruksa](#i04315) · [Soonog](#i04316) · [Soulbinder Trurg](#i04317) · [Uglan](#i04318) · [Varrok Neckchopper](#i04319) · [Zulort](#i04320)

## I04289

**Ambassador K-Ryn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Ambassador_K-Ryn.lua)

NPC candidates 49092

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Ambassador_K-Ryn.lua#L4) intelligence, wretched, glimmer, rolling, stench · standing, question |
| event\_trade · 10 | Sealed Letter #18842 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Ambassador_K-Ryn.lua#L11) Another, Mistress, Seloxia, Froglok, Gukk, warrior, called, report, twelve, clear · request • AddEXP 250 • SummonItem variable "18843" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04290

**Artisan Garth Okken** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Artisan_Garth_Okken.lua)

**Inputs** · hail / clubbin / armor / pattern / medals

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Artisan_Garth_Okken.lua#L11) \[clubbin\] · Artisan, Garth, Okken, Hrmph, clubbin, says · question |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("clubbin") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Artisan_Garth_Okken.lua#L13) \[armor\] · Artisan, Garth, Okken, Anyone, Leave, Tumytuk, clubbin', clubbin, broken, armor, wants · standing, question |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("armor") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Artisan_Garth_Okken.lua#L15) \[pattern / medals\] · Artisan, Garth, Okken, Aye, Normally, Kizrak, Tyrant, Told, Since, Mebbe, breakin', clubbin', pattern, design · question |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("pattern") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Artisan_Garth_Okken.lua#L17) Artisan, Garth, Okken, Runnyeye, Goblin, Beholder's, Maze, Diis, Piglaog, You'd, fractured, unrefined, binding, muddite · request |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("medals") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Artisan_Garth_Okken.lua#L19) Artisan, Garth, Okken, Yah, challengin', impressions, missions, prove, ready |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Artisan_Garth_Okken.lua#L23) Artisan, Garth, Okken, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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
| event\_trade · 109>111 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5786,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Ogre Culture #38438 |
| event\_trade · 109>114 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5789,4) and Revered Impression Book #34998 | QuestReward Revered Book of Ogre Culture #38439 |
| event\_trade · 109>117 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Ogre Culture #38440 |
| event\_trade · 109>120 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Ogre Culture #38441 |
| event\_trade · 109>124 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Ogre Culture #35751 |
| event\_trade · 109>127 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Ogre Culture #35752 |
| event\_trade · 109>130 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49965 |
| event\_trade · 109>133 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123417 |
| event\_trade · 109>136 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112551 |
| event\_trade · 109>139 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134600 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04291

**Baddi Waca** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Baddi_Waca.lua)

NPC candidates 49083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Gore-Splattered Note #36001 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Baddi_Waca.lua#L10) Gud, Bonecutter, choppins, clothes, things, start, gots • SummonItem Torn Bonecutters Tunic\* #36007 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04292

**Bakrishal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Bakrishal.lua)

Empty file. No dialogue inferred.

## I04293

**Bonlarg** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Bonlarg.lua)

NPC candidates 49036

**Inputs** · hail / want black shadow tunic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Bonlarg.lua#L7) \[want black shadow tunic\] · Shadowknight, Greenblood, master, shadow, worthy, black, prove · request, standing, question · variable |
| event\_say · 8 | e.message:findi("want black shadow tunic") and player:GetFaction(NPC) \< 5 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Bonlarg.lua#L9) Them, Greenbloods, Bonlarg, Soonog, sometimes, lizards, special, stained, lizard · request, hunt, standing |
| event\_trade · 15 | player:GetFaction(NPC) \< 5 and Lizardman Scout Fife #12198 + Lizardman Scout Fife #12198 + Lizardman Scout Fife #12198 + Green Stained Skin Tunic\* #13527 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Bonlarg.lua#L16) Took, Bonlarg, Greenblood, Maybe, shadowknight, smarter, shadow, black, green • SummonItem Black Shadow Tunic #12199 • AddEXP 231 • Faction Clurg #228 1 • Faction Green Blood Knights #261 1 • Faction Shadowknights of Night Keep #308 -5 • Faction Storm Guard #312 -2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04288

**Bordag** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/%2523Bordag.lua)

NPC candidates 49052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Tattered Note #18846 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/%2523Bordag.lua#L10) Feerrott, Talk, Grapok, beastlord, strong, bear, mean, wear • SummonItem Bear Fur Tunic\* #13575 • AddEXP 100 • Faction Shamen of War #394 15 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04294

**Bozlum Blossom** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Bozlum_Blossom.lua)

NPC candidates 49023

**Inputs** · hail / wrong / garden

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Bozlum_Blossom.lua#L8) heaves, sigh |
| event\_say · 9 | e.message:findi("wrong") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Bozlum_Blossom.lua#L10) Boz, flowers, garden, perty, grow |
| event\_say · 11 | e.message:findi("garden") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Bozlum_Blossom.lua#L12) Boz, footprints, biggins, happen |
| event\_trade · 18 | Large Muddy Sandals #10628 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Bozlum_Blossom.lua#L19) parchment, writes, piece, down • [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Bozlum_Blossom.lua#L20) Brokk, smushing, garden • SummonItem Scribbled Parchment #10629 |
| event\_trade · 22 | Gift to Bozlum #10630 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Bozlum_Blossom.lua#L23) Brokk, flowers, silly • AddEXP 100 • SummonItem Snow Blossoms #10609 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04295

**Brokk Boxtripper** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Brokk_Boxtripper.lua)

NPC candidates 49061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Scribbled Parchment #10629 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Brokk_Boxtripper.lua#L9) Brokk, flowers, perty, sorry · request • SummonItem Gift to Bozlum #10630 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04296

**Chef Dooga** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Chef_Dooga.lua)

NPC candidates 49062

**Inputs** · hail / hehe meat / gobbler / froglok legs

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Chef_Dooga.lua#L8) \[HEHE meat\] · Eat, Chef, Dooga, Try, goodies, welcome, bones, hehe, meat · greeting |
| event\_say · 9 | e.message:findi("hehe meat") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Chef_Dooga.lua#L10) \[the Gobbler\] · Erudite, Flesh, Mmmm, Dooga, Gobbler, ground, secret, swamps, human, meats · request, directions, trade |
| event\_say · 11 | e.message:findi("gobbler") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Chef_Dooga.lua#L12) \[deliver froglok legs\] · Gobbler, Him, Dooga, butcher, deliver, froglok, someone, supply · request |
| event\_say · 13 | e.message:findi("froglok legs") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Chef_Dooga.lua#L14) Gobbler, Maybe, Deliver, happy, thing, meat · request • SummonItem Preserved Leg #13384 |
| event\_trade · 21 | Human Flesh #13364 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Chef_Dooga.lua#L22) Human, mmmmmmm, little, coins, meat, pies • AddEXP 1000 • Faction Clurg #228 10 • Faction Craknek Warriors #232 10 • Faction Green Blood Knights #261 10 • Faction Oggok Guards #337 10 • Faction Kazon Stormhammer #274 -15 • GiveCash eq.ChooseRandom(5, 6, 7, 8, 9), 0, 0, 0 |
| event\_trade · 31 | High Elf Flesh #13365 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Chef_Dooga.lua#L32) High, Goes, Ogre, Swill, meat • AddEXP 1000 • Faction Clurg #228 10 • Faction Craknek Warriors #232 10 • Faction Green Blood Knights #261 10 • Faction Oggok Guards #337 10 • Faction Kazon Stormhammer #274 -15 • GiveCash 0, 5, 0, 0 |
| event\_trade · 41 | Pickled Froglok #13452 + Pickled Froglok #13452 + Pickled Froglok #13452 + gold 10 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Chef_Dooga.lua#L42) stains, baker • SummonItem Ogre Butcher Apron #12217 • AddEXP 1000 • Faction Clurg #228 10 • Faction Craknek Warriors #232 10 • Faction Green Blood Knights #261 10 • Faction Oggok Guards #337 10 • Faction Kazon Stormhammer #274 -15 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04297

**Clurg** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua)

NPC candidates 49049

**Inputs** · hail / unique drinks / Bouncers / rival guilds / Flaming Clurg / barkeeps in Freeport / imposter drink / special book

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L15) \[unique drinks  /  Bouncers\] · Try, Bouncers, remember, drinks, friend, unique, crush · greeting · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L15) drinks, unique • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L15) Bouncers |
| event\_say · 16 | e.message:findi("unique drinks") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L17) \[barkeeps in Freeport  /  Flaming Clurg\] · Norrath, Freeport, Flaming, Clurg, Ogre, Swill, barkeeps, creator, served, both · variable • [L17 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L17) Freeport, barkeeps • [L17 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L17) Flaming, Clurg |
| event\_say · 18 | e.message:findi("Bouncers") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L19) \[Flaming Clurg  /  rival guilds\] · Bouncers, Flaming, Clurg, Oggok, encountered, enforcers, greatness, organized, creation · variable • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L19) Flaming, Clurg • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L19) guilds, rival |
| event\_say · 20 | e.message:findi("rival guilds") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L21) Oggok, Greenblood, Craknek, Greenbloods, Few, Clurg, battleground, intellect, remember, superior, warriors |
| event\_say · 22 | e.message:findi("Flaming Clurg") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L23) \[imposter drink\] · Flaming, Clurg, Oggok, Unfortunately, creation, greatest, imposter, brought, respect · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L23) imposter, drink |
| event\_say · 24 | e.message:findi("barkeeps in Freeport") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L25) \[special book\] · Freeport, journeyed, acquired, compiled, recipes, special · variable • [L25 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L25) special, book |
| event\_say · 26>27 | e.message:findi("imposter drink") → fac \<= 5 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L28) Neriak's, Foreign, Quater, Anyone, rewarded, similiar, barkeep, greatly, returns · trade |
| event\_say · 26>29 | e.message:findi("imposter drink") → otherwise | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L30) Oggok, conversation, ways · directions |
| event\_say · 32>33 | e.message:findi("special book") → fac \<= 5 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L34) Freeport, Barkeep, Compendium, experimenting, compiled, dearly, drinks, return · request, trade |
| event\_say · 32>35 | e.message:findi("special book") → otherwise | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L36) Oggok, conversation, ways · directions |
| event\_trade · 44 | Ogre Head #13378 |  |
| event\_trade · 44>45 | Ogre Head #13378 → fac \<= 5 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L47) Haha, Flaming, Pungla's, Consider, Clurg, yourself, rotting, tonight, friend, drink · request • Faction Clurg #228 15 • Faction Kazon Stormhammer #274 -15 • Faction Green Blood Knights #261 15 • Faction Craknek Warriors #232 15 • Faction Oggok Guards #337 15 • SummonItem variable verified\_loot\[prize\] |
| event\_trade · 44>54 | Ogre Head #13378 → otherwise | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L55) Oggok, trade, ways · directions • SummonItem Ogre Head #13378 |
| event\_trade · 58 | Barkeep Compendium #13379 |  |
| event\_trade · 58>59 | Barkeep Compendium #13379 → fac \<= 4 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L60) Ahhh, Barkeep, Compendium, Obtaining, returned, payment, service, simple, man's • Faction Clurg #228 50 • Faction Kazon Stormhammer #274 -50 • Faction Green Blood Knights #261 50 • Faction Craknek Warriors #232 50 • Faction Oggok Guards #337 50 • SummonItem Stein of Moggok #6359 |
| event\_trade · 58>67 | Barkeep Compendium #13379 → otherwise | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Clurg.lua#L68) Oggok, trade, ways · directions • SummonItem Barkeep Compendium #13379 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04298

**Crunga** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Crunga.lua)

NPC candidates 49063

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Crunga.lua#L6) Hullo, Buy, stuff · trade |

## I04299

**Emissary Glib** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Emissary_Glib.lua)

NPC candidates 49127

**Inputs** · hail / the greenblood shaman sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Emissary_Glib.lua#L7) Gloop, sent · question |
| event\_say · 8 | e.message:findi("the greenblood shaman sent me") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Emissary_Glib.lua#L9) Gloop, Guk, Marda, captain's, capturing, community, important, necklaces · request, hunt, directions, trade, standing |
| event\_trade · 15 | Frog Eye Necklace #13369 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Emissary_Glib.lua#L16) captain, stopped, people, search, slayer • Faction Oggok Resident #374 1 • AddEXP 200 • GiveCash 0, 7, 0, 0 |
| event\_trade · 20 | Frog Eye Necklace #13370 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Emissary_Glib.lua#L21) Oooh, During, Guk, Marda's, Grobb, Groak, Glib, appreciation, information, dispatched, provisions, reorganize · request • Faction Oggok Resident #374 2 • AddEXP 200 • GiveCash 0, 1, 0, 0 • SummonItem pool Forager Bag #17928 \| Hopper Spear #13371 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04300

**Erung** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Erung.lua)

NPC candidates 49064

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Erung.lua#L6) Huh, Youse, sumthin · trade, question · variable |

## I04301

**Exterminator Glurg** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Exterminator_Glurg.lua)

NPC candidates 49103, 49115, 49021

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Exterminator_Glurg.lua#L7) Dere, armadillos, everywhere, critters, running, little · request, greeting, trade, question |
| event\_trade · 13 | Armadillo Husk #19195 + Armadillo Husk #19195 + Armadillo Husk #19195 + Armadillo Husk #19195 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Exterminator_Glurg.lua#L14) smashed, coins, dese • Faction Oggok Guards #337 10 • Faction Oggok Resident #374 10 • Faction Clurg #228 10 • AddEXP 500 • GiveCash 1, 1, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04302

**Grapok** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grapok.lua)

NPC candidates 49047

**Inputs** · hail / bordag sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grapok.lua#L9) \[Bordag send you\] · Bordag, send · question · variable |
| event\_say · 10 | e.message:findi("bordag sent me") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grapok.lua#L11) Best, Biggest, Fight, practice, against, lizard, crush, enemy · request, question |
| event\_trade · 17 | Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grapok.lua#L18) Hmm, against, lizard, thread, four, head · request • SummonItem Ruthless Bracer #7375 |
| event\_trade · 20 | Silk Thread #16486 + Silk Thread #16486 + Silk Thread #16486 + Silk Thread #16486 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grapok.lua#L21) lizards, cover, fight, pants, doll · request • SummonItem Ruthless Cap #7376 |
| event\_trade · 23 | Mystic Doll #13367 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grapok.lua#L24) wepun, wings, bats, doll, play · request • SummonItem Ruthless Leggings #7377 |
| event\_trade · 26 | Giant Bat Fur #13061 + Giant Bat Fur #13061 + Giant Bat Wing #13062 + Giant Bat Wing #13062 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grapok.lua#L27) Last, lizards, tails, four, keep, kill · request, hunt • SummonItem Ruthless Claw #7378 |
| event\_trade · 29 | Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grapok.lua#L30) armur, quick, done, jobs, last · directions • SummonItem Ruthless Leather #7379 |
| event\_trade · 32 | otherwise | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grapok.lua#L33) See source |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04303

**Grevak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grevak.lua)

NPC candidates 49037

**Inputs** · hail / new peon / outsider

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grevak.lua#L9) \[new peon / outsider\] · Powerful, Grevak, Still, Speak, Fool, outsider, members, needed, peons, peon · conflict, question |
| event\_say · 10 | e.message:findi("new peon") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grevak.lua#L11) Grevak, Touch, Greenblood, Peon, Peons, shadowknight, lizardman, lizardmen, greater, return · request, hunt, directions, gratitude |
| event\_say · 12 | e.message:findi("outsider") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grevak.lua#L13) pain, soon · directions, standing |
| event\_trade · 19 | Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grevak.lua#L20) Hmph, Grevak • SummonItem pool Large Tattered Shoulderpads #2129 \| Large Tattered Belt #2131 \| Large Tattered Wristbands #2133 \| Large Tattered Gloves #2134 • GiveCash 0, 6, 0, 0 • AddEXP 500 • Faction Clurg #228 10 • Faction Green Blood Knights #261 20 • Faction Kazon Stormhammer #274 -10 • Faction Shadowknights of Night Keep #308 -20 |
| event\_trade · 29 | Mystic Doll #13367 + Mystic Doll #13367 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Grevak.lua#L30) Har, getting, longer, reward, bash, head · gratitude • SummonItem pool Backpack #17005 \| Spell: Disease Cloud #15340 \| Spell: Invisibility vs Undead #15235 \| Spell: Leering Corpse #15491 • GiveCash 0, 0, 4, 0 • AddEXP 500 • Faction Clurg #228 10 • Faction Green Blood Knights #261 20 • Faction Kazon Stormhammer #274 -10 • Faction Shadowknights of Night Keep #308 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04304

**Gronk** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Gronk.lua)

Empty file. No dialogue inferred.

## I04305

**Guntrik** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Guntrik.lua)

NPC candidates 49046

**Inputs** · hail / help crakneks / want guntrik bash your face

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| noble\_hunter\_credit · - | — | AddEXP 100 |
| noble\_hunter\_credit · - | — | Faction Craknek Warriors #232 10 |
| noble\_hunter\_credit · - | — | Faction Clurg #228 10 |
| noble\_hunter\_credit · - | — | Faction Green Blood Knights #261 -10 |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Guntrik.lua#L16) \[help Crakneks / want Guntrik bash your face\] · Mmmph, Craknek, Crakneks, Guntrik, promising, supposed, things, swamp, bash · question · variable |
| event\_say · 17 | e.message:findi("help crakneks") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Guntrik.lua#L18) Clurg's, founded, hunters, special, crests, humans · request, directions |
| event\_say · 19 | e.message:findi("want guntrik bash your face") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Guntrik.lua#L20) bash, hurt |
| event\_trade · 26 | Tattered Note #18787 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Guntrik.lua#L27) \[want to help crakneks\] · Craknek, Bash, Remember, Greenbloods, Crakneks, Guntrik, mushrooms, froggies, stronger, lizards • SummonItem Mud Stained Skin Tunic\* #13525 • AddEXP 100 • Faction Craknek Warriors #232 100 • Faction Clurg #228 15 • Faction Green Blood Knights #261 -15 |
| event\_trade · 34 | Noble's Crest #13361 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Guntrik.lua#L35) Hunhuh, Remember, Guntrik, special, trouble, things, junk, keep · request, standing • SummonItem pool Bronze Axe #5032 \| Bronze Bastard Sword #5029 \| Bronze Broad Sword #5033 \| Bronze Halberd #5031 \| Crude Stein #13355 \| Bronze Two Handed Battle Axe #5037 \| Bronze Two Handed Hammer #6021 • noble\_hunter\_credit noble\_hunter\_credit e |
| event\_trade · 38 | Human Scalp #61005 + Human Scalp #61005 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Guntrik.lua#L39) Drinns, Crakneks, warriors, both, down, maul, took · request • SummonItem Ogre War Maul #6302 • noble\_hunter\_credit noble\_hunter\_credit e |
| event\_trade · 42 | Noble Hunters' Tattered Parchment #61004 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Guntrik.lua#L43) Drinn's, Inn, Rathe, Mountains, innkeepers', together, hunters, scalps, tells · request, directions • noble\_hunter\_credit noble\_hunter\_credit e |
| event\_trade · 45>49 | otherwise → item.valid and item.ID == 61005 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Guntrik.lua#L50) innkeepers', together, scalps, both · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04306

**Horgus** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Horgus.lua)

NPC candidates 49045

**Inputs** · hail / craknek / pest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Horgus.lua#L8) \[Craknek / pest\] · Craknek, pest · question |
| event\_say · 9 | e.message:findi("craknek") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Horgus.lua#L10) Horgus, Crakneks, Greenbloods, Taste, lizards, lizard, armur, gives, smash · request |
| event\_say · 11 | e.message:findi("pest") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Horgus.lua#L12) Bah, Greenbloods, join, weak |
| event\_trade · 18 | Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 + Lizard Tail #13354 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Horgus.lua#L19) Mmmhmm, favorites, armur • SummonItem pool Raw-hide Skullcap #2137 \| Raw-hide Tunic #2140 \| Raw-hide Cloak #2142 \| Raw-hide Sleeves #2144 \| Raw-hide Gloves #2146 \| Raw-hide Leggings #2147 \| Raw-hide Boots #2148 • Faction Clurg #228 10 • Faction Craknek Warriors #232 10 • Faction Green Blood Knights #261 -10 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04307

**Kizrak the Tyrant** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Kizrak_the_Tyrant.lua)

NPC candidates 49074

**Inputs** · hail / purpose / fools / ascended / warlord

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Kizrak_the_Tyrant.lua#L6) \[purpose\] · pointless, potential, unsheathe, destroy, purpose · hunt, question |
| event\_say · 7 | e.message:findi("purpose") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Kizrak_the_Tyrant.lua#L8) \[Kizrak the Tyrant\] · Kizrak, Tyrant, apparently, domination, victories, glorious, nothing · question |
| event\_say · 9 | e.message:findi("fools") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Kizrak_the_Tyrant.lua#L10) \[ascended\] · Zek, Norrath, Realm, Heroes, creations, monstrous, strongest, stupidity, ascended |
| event\_say · 11 | e.message:findi("ascended") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Kizrak_the_Tyrant.lua#L12) \[Warlord commands\] · Warlord, Realm, Heroes, Teir, Dal, strengthening, recognized, slobbering, witnessing, creatures · request, directions |
| event\_say · 13 | e.message:findi("warlord") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Kizrak_the_Tyrant.lua#L14) Warlord's, intelligence, creature, yourself, command, deliver · request, directions, trade, standing, conflict |

## I04308

**Kogna** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Kogna.lua)

NPC candidates 49044

**Inputs** · hail / real tuff craknek / meats

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Kogna.lua#L8) \[real tuff Craknek\] · Craknek, tinking, real, tuff · question |
| event\_say · 9 | e.message:findi("real tuff craknek") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Kogna.lua#L10) \[meats\] · Craknek, bestest, bringed, tinking, liddle, lizard |
| event\_say · 11 | e.message:findi("meats") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Kogna.lua#L12) Yup, sumting, brings, gives, meats, four |
| event\_trade · 18 | Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 |  |
| event\_trade · 18>19 | Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 → player:GetFaction(NPC) \<= 4 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Kogna.lua#L20) Yous, Mebbe, Craknek, really, tuff • SummonItem Rusty Two Handed Battle Axe #5025 • Faction Clurg #228 15 • Faction Craknek Warriors #232 15 • Faction Green Blood Knights #261 -15 • AddEXP 500 |
| event\_trade · 18>27 | Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 → otherwise | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Kogna.lua#L28) Craknek, youself, prove, tuff • SummonItem Lizard Meat #13410 • SummonItem Lizard Meat #13410 • SummonItem Lizard Meat #13410 • SummonItem Lizard Meat #13410 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04309

**Lork** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Lork.lua)

NPC candidates 49043

**Inputs** · hail / help crakneks / help self / stein of water / uglan

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Lork.lua#L7) \[help Crakneks / help self / stein of water\] · Crakneks, Heard, stein, water, hear, self · question · variable |
| event\_say · 8 | e.message:findi("help crakneks") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Lork.lua#L9) Crakneks, Innoth, Innotu, Innooth, Arghh, Oggok, Lork, Nork, adventurer, alligator, brother, outside, strong · request, directions, question |
| event\_say · 10 | e.message:findi("help self") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Lork.lua#L11) Oggok, cowards, leave, bash, self · standing |
| event\_say · 12 | e.message:findi("stein of water") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Lork.lua#L13) Dismembered, Thumb, Charasis, Lork, Stein, Water, Vira, Temple, Solusek, Hand, Glory, magician, instead, trades · request, directions |
| event\_say · 14 | e.message:findi("uglan") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Lork.lua#L15) Uglan, Oggok, Neriak, Work, Crakneks, warrior, brave, elves, dark |
| faction\_reward · - | — | Faction Craknek Warriors #232 10 |
| faction\_reward · - | — | Faction Clurg #228 10 |
| faction\_reward · - | — | Faction Green Blood Knights #261 -10 |
| faction\_reward · - | — | AddEXP exp |
| event\_trade · 28 | Dismembered Thumb #20523 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Lork.lua#L29) Stein, Water, Vira, Uglan, Crakneks, danks, focus • SummonItem Stein #16547 |
| event\_trade · 31 | Sealed Letter #1717 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Lork.lua#L32) Arg, Dem, Orcs, Dark, Elves, ammbassador's, crushbone, emperor, locat'd, located · request |
| event\_trade · 33 | Black Heart #13358 + Black Heart #13227 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Lork.lua#L34) Craknek, Hero, Smash, strongest, reward, elves, best, blue · request, hunt, gratitude • faction\_reward faction\_reward e, 100 • SummonItem pool Gatorsmash Maul #13359 \| Crude Stein #13355 \| Large Patchwork Boots #2136 \| Large Patchwork Cloak #2130 \| Large Patchwork Pants #2135 \| Large Patchwork Sleeves #2132 \| Large Patchwork Tunic #2128 |
| event\_trade · 37 | Ogre Arm #13356 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Lork.lua#L38) \[Uglan\] · Ahhh, Boohoohoo, Nork, Crakneks, Uglan, Poor, killing, trouble, warrior, begins, broken · request, directions, gratitude • faction\_reward faction\_reward e, 50 • SummonItem Cracked Stein #13357 |
| event\_trade · 41 | Sealed Letter #18840 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Lork.lua#L42) Replace, Dumb, Zulort, Oggok, Crushbone, Lork, ambassador, friend, hearts, elves, guess · request, hunt • faction\_reward faction\_reward e, 100 • SummonItem Bronze Two Handed Sword #5030 |
| event\_trade · 45>51 | otherwise → item and (item.ID == 13227 or item.ID == 13358) | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Lork.lua#L52) Lork, Crushbone, Oggok, heart, dead · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04310

**Marda** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Marda.lua)

NPC candidates 49041

**Inputs** · hail / smart ogre / secret mission / where is emissary glib

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Marda.lua#L7) intelligence, syllables, glimmer, shamans, welcome · greeting, question · variable |
| event\_say · 8 | e.message:findi("smart ogre") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Marda.lua#L9) First, Grevak, Greenblood, Knights, 5, intelligence, performed, advanced, mission, service · request |
| event\_say · 10 | e.message:findi("secret mission") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Marda.lua#L11) Oggok, Bouncer's, Glib, Greenblood, advancements, protection, addition, business, delicate · directions • spawn2 Emissary\_Glib · 49127, 0, 0, 383, -205.3, 66.1, 0 |
| event\_say · 13 | e.message:findi("where is emissary glib") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Marda.lua#L14) Oggok, entered, hear, last • spawn2 Emissary\_Glib · 49127, 0, 0, 383, -205.3, 66.1, 0 |
| event\_trade · 21 | Tattered Note #18884 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Marda.lua#L22) Hmmm, Zimbittle, Kill, decided, finally, hoppers, lizards, mystics · request, hunt, directions, question • Faction Shamen of War #394 20 • SummonItem pool Spell: Drowsy #15270 \| Spell: Endure Disease #15226 \| Spell: Spirit of Bear #15279 \| Spell: Summon Drink #15211 |
| event\_trade · 25 | Zimbittle's Pouch #17929 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Marda.lua#L26) Ahhh, Learn, bright, master, glory, spell, work · request • Faction Shamen of War #394 20 • SummonItem pool Spell: Drowsy #15270 \| Spell: Endure Disease #15226 \| Spell: Spirit of Bear #15279 \| Spell: Summon Drink #15211 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04311

**Mooglan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Mooglan.lua)

Empty file. No dialogue inferred.

## I04312

**Murak** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Murak.lua)

Empty file. No dialogue inferred.

## I04313

**Ogomok** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Ogomok.lua)

Empty file. No dialogue inferred.

## I04321

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/player.lua)

Empty file. No dialogue inferred.

## I04314

**Puwdap** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua)

NPC candidates 49090

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Puwdap.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04315

**Ruksa** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Ruksa.lua)

Empty file. No dialogue inferred.

## I04316

**Soonog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Soonog.lua)

NPC candidates 49038

**Inputs** · hail / greenblood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Soonog.lua#L8) \[Greenblood\] · Greenblood · question |
| event\_say · 9 | e.message:findi("greenblood") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Soonog.lua#L10) Gud, Feerrott, Soonog, lizzies, meatses, sword, bash, dere · request, hunt |
| event\_trade · 16 | Tattered Note #18789 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Soonog.lua#L17) Soonog, fight, power, army, rule • SummonItem Green Stained Skin Tunic\* #13527 • AddEXP 100 • Faction Green Blood Knights #261 100 • Faction Clurg #228 50 • Faction Storm Guard #312 -15 • Faction Shadowknights of Night Keep #308 -15 |
| event\_trade · 25 | Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 |  |
| event\_trade · 25>26 | Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 → player:GetFaction(NPC) \<= 4 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Soonog.lua#L27) Mmm, Lizzie, lizzies, better, bash, meat • SummonItem Rusty Two Handed Sword #5023 • AddEXP 500 • Faction Clurg #228 10 • Faction Green Blood Knights #261 10 • Faction Storm Guard #312 -10 • Faction Shadowknights of Night Keep #308 -10 |
| event\_trade · 25>35 | Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 + Lizard Meat #13410 → otherwise | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Soonog.lua#L36) Soonog, Greenblood, trust, work · standing • SummonItem Lizard Meat #13410 • SummonItem Lizard Meat #13410 • SummonItem Lizard Meat #13410 • SummonItem Lizard Meat #13410 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04317

**Soulbinder Trurg** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Soulbinder_Trurg.lua)

NPC candidates 49082

See the source for control flow or shared behavior.

## I04318

**Uglan** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Uglan.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Stein #16547 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Uglan.lua#L8) Orc, Runner, Lork, intercept, carryin, letter, needin, sealed · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04319

**Varrok Neckchopper** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Varrok_Neckchopper.lua)

NPC candidates 49055

**Inputs** · Hail / what war mace / what war hammer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Varrok_Neckchopper.lua#L6) \[war mace / war hammer\] · Yoo, Varrok, toughest, weapons, hammer, weapon, lands · trade, question |
| event\_say · 7 | e.message:findi("what war mace") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Varrok_Neckchopper.lua#L8) Yoo, Den, Oggok, Ogre, Swill, adamantite, powerful, stronger, instead, special · request, directions, conflict, question |
| event\_say · 9 | e.message:findi("what war hammer") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Varrok_Neckchopper.lua#L10) Yoo, Den, Oggok, Ogre, Swill, Powerful, adamantite, stronger, instead, special, hammer · conflict, question |

## I04320

**Zulort** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Zulort.lua)

NPC candidates 49042

**Inputs** · hail / gonna help \| help / bedder shaman

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Zulort.lua#L8) \[gonna help\] · Shaman, War, Warlord, doggies, stoopid, boddie, fights, learns · question |
| event\_say · 9 | e.message:findi("gonna help") or e.message:findi("help") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Zulort.lua#L10) Warlord, Shamans, War, Him, Gets, Helping, Greenbloods, Crakneks, munchings, fleshies, watching, friends, froglok · hunt |
| event\_say · 11 | e.message:findi("bedder shaman") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Zulort.lua#L12) Yoo, Them, Feerrott, Kill, lizards, bodder, majiks, shaman, bedda · request, hunt, question |
| event\_trade · 18 | Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 + Froglok Tadpole Flesh #13187 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Zulort.lua#L19) \[bedder shaman\] · Warlord, Berry, Gimme, learning, watching, teaches, bedder, shaman · question • SummonItem Spell: Burst of Flame #15093 • Faction Shamen of War #394 10 • AddEXP 100 |
| event\_trade · 23 | Allize Volew Medicine Bag #14199 + Mystic Doll #13367 + Mystic Doll #13367 + Mystic Doll #13367 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Zulort.lua#L24) Dis, Warlord, Wear, strong, symbol, happy, majik, stuff • SummonItem Initiate Symbol of Rallos Zek #1444 • Faction Shamen of War #394 10 • AddEXP 100 |
| event\_trade · 28 | Tattered Note #18788 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oggok/Zulort.lua#L29) \[gonna help\] · Shaman, War, Zulort, gonna, majik • SummonItem Dirty Patched Fur Tunic\* #13526 • AddEXP 100 • Faction Shamen of War #394 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

