# Neriak - Commons · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a leatherfoot spy](#i04098) · [Andara C-Luzz](#i04099) · [Artisan Dosan Vis-moor](#i04100) · [Camia V-Retta](#i04102) · [Camia V\`Retta](#i04101) · [Dragoon V-Retta](#i04103) · [Draxiz N-Ryt](#i04104) · [Exterminator Damasi](#i04105) · [Felok N-Tan](#i04106) · [Firon Dernkal](#i04107) · [Fleshweaver T-soma](#i04108) · [Gath N-Mare](#i04110) · [Gath N\`Mare](#i04109) · [Guard F-Lok](#i04111) · [Issva H-Rugla](#i04112) · [Jarrex N-Ryt](#i04113) · [Jayna D-Bious](#i04115) · [Jayna D\`Bious](#i04114) · [Krivn S-Tai](#i04116) · [Kwilrz Vn-Ycxa](#i04117) · [Lynsalai T-Nyal](#i04118) · [Marenkor To-Biath](#i04119) · [Morgalanth Tal-Raeloen](#i04120) · [Narex T-Vem](#i04121) · [player](#i04131) · [Ryoz K-Tarn](#i04122) · [Rysva To-Biath](#i04123) · [Seloxia Punox](#i04124) · [Sivy G-Noir](#i04125) · [Trizam N-Tan](#i04126) · [vengeful spirit](#i04132) · [Volkoon D-Dbth](#i04127) · [Vorshar the Despised](#i04128) · [Yegek B-Larin](#i04129) · [Zanotix Ixtaz](#i04130)

## I04098

**a leatherfoot spy** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/%2523a_leatherfoot_spy.lua)

NPC candidates 41104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/%2523a_leatherfoot_spy.lua#L5) Nektulos, Karana, discovered, reclaiming, stop · variable |
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |

## I04099

**Andara C-Luzz** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Andara_C-Luzz.lua)

NPC candidates 41095

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Leatherfoot Short Bow #19582 + Lock of Zombie Hair #19583 + Black Mamba Skin #16166 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Andara_C-Luzz.lua#L11) Use, pride, done · gratitude · variable • SummonItem Ebon Short Bow #19611 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04100

**Artisan Dosan Vis-moor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Artisan_Dosan_Vis-moor.lua)

**Inputs** · hail / armor / price / valuable

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Artisan_Dosan_Vis-moor.lua#L11) \[armor\] · Artisan, Dosan, Vis, Neriak, sunburned, returned, finally, pitiful, replace · question · variable |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("armor") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Artisan_Dosan_Vis-moor.lua#L13) \[price / valuable\] · Artisan, Dosan, Vis, That's, Innoruuk's, Lanys, Vyl, interested, important, acquired, artisans, designed · trade |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("price") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Artisan_Dosan_Vis-moor.lua#L15) Artisan, Dosan, Vis, Southern, Desert, Commanlands, ingredients, cutthroat, finished, insignia, patterns · request |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("valuable") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Artisan_Dosan_Vis-moor.lua#L17) Artisan, Dosan, Vis, Neriak, understanding, impressions, impression, creatures, dangerous · request, hunt |
| event\_say · 20 | otherwise | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Artisan_Dosan_Vis-moor.lua#L21) Artisan, Dosan, Vis, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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
| event\_trade · 107>109 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5785,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Dark Elven Culture #38428 |
| event\_trade · 107>112 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5788,4) and Revered Impression Book #34998 | QuestReward Revered Book of Dark Elven Culture #38429 |
| event\_trade · 107>115 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Dark Elven Culture #38430 |
| event\_trade · 107>118 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Dark Elven Culture #38431 |
| event\_trade · 107>122 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Dark Elven Culture #35747 |
| event\_trade · 107>125 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Dark Elven Culture #35748 |
| event\_trade · 107>128 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49963 |
| event\_trade · 107>131 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123415 |
| event\_trade · 107>134 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112549 |
| event\_trade · 107>137 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134598 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04102

**Camia V-Retta** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Camia_V-Retta.lua)

Empty file. No dialogue inferred.

## I04101

**Camia V\`Retta** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Camia_V%2560Retta.lua)

NPC candidates 41052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Tattered Note #18753 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Camia_V%2560Retta.lua#L8) Tower, Spurned, Camia, Retta, enchantress, v'retta, welcome, master, guild · greeting • SummonItem Stained Red Robe\* #13584 • AddEXP 100 • Faction The Spurned #363 100 • Faction The Dead #239 -15 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04103

**Dragoon V-Retta** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Dragoon_V-Retta.lua)

NPC candidates 41079

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "checks", 120000 |
| event\_timer · 13 | count == 1 and (hour \> 8 or hour \< 20) | start 35 |
| event\_timer · 15 | count == 1 | MoveTo -639, -85, -24.75, 33 |
| event\_timer · 18 | count == 2 | set\_timer "checks", 120000 |

## I04104

**Draxiz N-Ryt** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Draxiz_N-Ryt.lua)

NPC candidates 41083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Halfling Druid Master's Head #12807 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Draxiz_N-Ryt.lua#L8) Nektulos, Leatherfoot, commonlands, information, attempting, boundaries, cautiously · request, directions · variable • SummonItem Skinned Halfling Face Mask #2284 • Faction The Dead #239 -30 • Faction The Spurned #363 10 |
| event\_trade · 12 | Leatherfoot Raider Orders #18957 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Draxiz_N-Ryt.lua#L13) Whoopal, Leatherfoot, Neriak, Innoruuk, Ithvol, Spires, information, disturbing, providing, somewhere, initiate · request, directions, standing · variable • unique\_spawn #a\_leatherfoot\_spy · 41104, 0, 0, -560, -180, -55, 0 • Faction The Dead #239 -30 • Faction The Spurned #363 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04105

**Exterminator Damasi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Exterminator_Damasi.lua)

NPC candidates 41005

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Exterminator_Damasi.lua#L7) infesting, traveller, whiskers, brought, rodents · request, hunt, directions, greeting, trade, question |
| event\_trade · 13 | Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Exterminator_Damasi.lua#L14) rodents, coins, honor, deal, work • Faction Dreadguard Inner #370 10 • Faction Dreadguard Outer #334 10 • Faction Indigo Brotherhood #270 10 • Faction Primordial Malice #1522 -10 • AddEXP 5 • GiveCash 1, 1, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04106

**Felok N-Tan** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Felok_N-Tan.lua)

NPC candidates 41047

**Inputs** · Hail / what adamantite plate / what dragoon shields

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Felok_N-Tan.lua#L6) \[adamantite plate / dragoon shields\] · Felok, Tan, Indigo, Brotherhood, adamantite, creator, dragoon, favored, members · greeting · variable |
| event\_say · 7 | e.message:findi("what adamantite plate") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Felok_N-Tan.lua#L8) Adamantite, Teir, Dal, Visors, Helms, Breastplates, appropriate, specialized, techniques, gauntlets, pauldrons |
| event\_say · 9 | e.message:findi("what dragoon shields") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Felok_N-Tan.lua#L10) Dragoon, Teir, Dal, Neriak, Lord, Hate, adamantite, creation, follower, sapphire, teir'dal |

## I04107

**Firon Dernkal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Firon_Dernkal.lua)

NPC candidates 41089

**Inputs** · hail / lieutenant / locate gerod

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Firon_Dernkal.lua#L9) \[lieutenant\] · lieutenant, missing, gone · variable |
| event\_say · 10 | e.message:findi("lieutenant") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Firon_Dernkal.lua#L11) \[willing to help me locate Gerod\] · Gerod, Yalronsan, Castle, Mistmoore, sensitive, carrying, willing, locate, plans |
| event\_say · 12>13 | e.message:findi("locate gerod") → player:HasItem(21972) or player:HasItem(21974) | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Firon_Dernkal.lua#L14) already, another, asking, finish, symbol |
| event\_say · 12>15 | e.message:findi("locate gerod") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Firon_Dernkal.lua#L16) Eirod, Haerod, Castle, Mistmoore, documents, symbol, proof, spare, sent · request • SummonItem Symbol of the Brotherhood #21972 |
| event\_trade · 24 | Sealed War Documents #21974 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Firon_Dernkal.lua#L25) Gerod, Brotherhood, encrypted, message, service, follow, papers • GiveCash 0, 0, 6, 0 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04108

**Fleshweaver T-soma** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Fleshweaver_T-soma.lua)

Empty file. No dialogue inferred.

## I04110

**Gath N-Mare** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Gath_N-Mare.lua)

Empty file. No dialogue inferred.

## I04109

**Gath N\`Mare** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Gath_N%2560Mare.lua)

NPC candidates 41053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Tattered Note #18755 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Gath_N%2560Mare.lua#L8) Gath, Mare, Tower, Spurned, Let's, represent, started, welcome, master, n'mare · greeting, question • SummonItem Stained Red Robe\* #13584 • AddEXP 100 • Faction The Spurned #363 100 • Faction The Dead #239 -15 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04111

**Guard F-Lok** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Guard_F-Lok.lua)

NPC candidates 41080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "checks", 125000 |
| event\_timer · 13 | count == 1 and (hour \> 8 or hour \< 20) | start 36 |
| event\_timer · 15 | count == 1 | MoveTo -630, -71, -24.75, 324 |
| event\_timer · 18 | count == 2 | set\_timer "checks", 125000 |

## I04112

**Issva H-Rugla** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Issva_H-Rugla.lua)

NPC candidates 41064

**Inputs** · hail / materials / gauntlets / boots / bracer / helm / greaves / vambraces / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Issva_H-Rugla.lua#L9) supplies, company, looking, bugger, chat · trade |
| event\_say · 10 | e.message:findi("materials") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Issva_H-Rugla.lua#L11) \[gauntlets / boots / bracer / helm / greaves / vambraces / breastplate\] · Deathfist, Orcs, Nektulos, Forest, breastplate, creatures, dangerous, gauntlets, materials · hunt, directions, question |
| event\_say · 12 | e.message:findi("gauntlets") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Issva_H-Rugla.lua#L13) \[silk thread\] · Orc, Slayer, Gauntlets, Mail, Assembly, Kit, Tattered, Glove, Pattern, components, necessary, carapace, combine, cracked • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 15 | e.message:findi("boots") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Issva_H-Rugla.lua#L16) \[silk thread\] · Orc, Slayer, Boots, Mail, Assembly, Kit, Tattered, Boot, Pattern, components, carapaces, necessary, combine, cracked • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 18 | e.message:findi("bracer") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Issva_H-Rugla.lua#L19) \[silk thread\] · Orc, Slayer, Bracer, Mail, Assembly, Kit, Tattered, Pattern, components, necessary, carapace, combine, cracked • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 21 | e.message:findi("helm") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Issva_H-Rugla.lua#L22) \[silk thread\] · Orc, Slayer, Helm, Mail, Assembly, Kit, Tattered, Cap, Pattern, components, necessary, carapace, combine, cracked • SummonItem Tattered Cap Pattern #19555 |
| event\_say · 24 | e.message:findi("greaves") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Issva_H-Rugla.lua#L25) \[silk thread\] · Orc, Slayer, Greaves, Mail, Assembly, Kit, Tattered, Leggings, Pattern, components, necessary, carapace, combine, require • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 27 | e.message:findi("vambraces") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Issva_H-Rugla.lua#L28) \[silk thread\] · Ord, Slayer, Vambraces, Mail, Assembly, Kit, Tattered, Sleeves, Pattern, components, necessary, carapace, combine, humerus • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 30 | e.message:findi("breastplate") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Issva_H-Rugla.lua#L31) \[silk thread\] · Orc, Slayer, Breastplate, Mail, Assembly, Kit, Tattered, Tunic, Pattern, components, necessary, carapace, pristine, combine • SummonItem Tattered Tunic Pattern #19556 |
| event\_trade · 38 | Request Form #31753 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Issva_H-Rugla.lua#L39) \[materials\] · Jarrex's, Warrior, Indigo, Brotherhood, Orc, Slayer, Mail, Neriak, Nektulos, Forest, construction, assembled, materials, crafting · directions • SummonItem Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04113

**Jarrex N-Ryt** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Jarrex_N-Ryt.lua)

NPC candidates 41082

**Inputs** · hail / destroy the enemies of Neriak / further instruction / weapon / shield

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Jarrex_N-Ryt.lua#L13) \[destroy the enemies of Neriak\] · Indigo, Brotherhood, Neriak, Maidens, Fancy, self-value, weakling, destroy, enemies, service · hunt, question |
| event\_say · 14>15 | e.message:findi("destroy the enemies of Neriak") → is\_dark\_elf\_warrior(e) | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Jarrex_N-Ryt.lua#L16) \[further instruction\] · Indigo, Brotherhood, Issva, Rugla, instruction, protection, assembly, procured, weakling · request, conflict • SummonItem Request Form #31753 |
| event\_say · 14>18 | e.message:findi("destroy the enemies of Neriak") → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Jarrex_N-Ryt.lua#L19) Begone, Indigo, Brotherhood, member, fool · standing, conflict |
| event\_say · 21 | e.message:findi("further instruction") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Jarrex_N-Ryt.lua#L22) \[weapon / shield\] · Indigo, Brotherhood, Although, Kings, Warrior, construction, arrogance, position, subjects, training · standing |
| event\_say · 23 | e.message:findi("weapon") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Jarrex_N-Ryt.lua#L24) Beyond, Neriak, Nektulos, Forest, Deathfist, Clan, Orcs, Slay, Orc, Templar, Scalp, Fibula, Clavicle, invaders · request, hunt |
| event\_say · 25 | e.message:findi("shield") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Jarrex_N-Ryt.lua#L26) Young, Kodiak, Bears, Nektulos, Forest, Commonlands, Kodiaks, Femurs, Indigo, Brotherhood, construction, searching, bringing, strength · standing |
| event\_trade · 32 | is\_dark\_elf\_warrior(e) and Deathfist Templar Scalp #16173 + Orc Clavicle #19565 + Orc Fibula #19564 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Jarrex_N-Ryt.lua#L33) Excellent, Use, weapon, slay · hunt · variable • SummonItem Jagged Orc Slayer Sword #19606 |
| event\_trade · 35 | is\_dark\_elf\_warrior(e) and Young Kodiak Femur #19562 + Young Kodiak Femur #19562 + Young Kodiak Femur #19562 + Young Kodiak Femur #19562 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Jarrex_N-Ryt.lua#L36) Hmm, strength, shield, seem · variable • SummonItem Black Femur Shield #19609 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04115

**Jayna D-Bious** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Jayna_D-Bious.lua)

Empty file. No dialogue inferred.

## I04114

**Jayna D\`Bious** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Jayna_D%2560Bious.lua)

NPC candidates 41054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Tattered Note #18754 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Jayna_D%2560Bious.lua#L8) Jayna, Bious, magician, d'bious, started, welcome, guild · greeting • SummonItem Stained Red Robe\* #13584 • AddEXP 100 • Faction The Spurned #363 100 • Faction The Dead #239 -15 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04116

**Krivn S-Tai** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Krivn_S-Tai.lua)

NPC candidates 41046

**Inputs** · materials / boots / bracer / coif / gloves / leggings / sleeves / tunic / silk thread / sewing kit \| loom

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("materials") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Krivn_S-Tai.lua#L9) \[gloves / boots / bracer / coif / leggings / sleeves / tunic\] · Nektulos, Forest, creatures, dangerous, materials, leggings, inhabit · hunt, directions, question |
| event\_say · 10 | e.message:findi("boots") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Krivn_S-Tai.lua#L11) \[silk thread\] · Bone, Mail, Boots, Kit, Tattered, Boot, Pattern, components, calcified, necessary, combine, require • SummonItem Tattered Boot Pattern #19561 |
| event\_say · 13 | e.message:findi("bracer") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Krivn_S-Tai.lua#L14) \[silk thread\] · Bone, Mail, Bracer, Kit, Tattered, Pattern, components, calcified, necessary, combine, require • SummonItem Tattered Wristband Pattern #19558 |
| event\_say · 16 | e.message:findi("coif") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Krivn_S-Tai.lua#L17) \[silk thread\] · Bone, Mail, Coif, Kit, Tattered, Cap, Pattern, components, calcified, necessary, combine, require • SummonItem Tattered Cap Pattern #19555 |
| event\_say · 19 | e.message:findi("gloves") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Krivn_S-Tai.lua#L20) \[silk thread\] · Bone, Mail, Gloves, Kit, Tattered, Glove, Pattern, components, calcified, necessary, combine, require • SummonItem Tattered Glove Pattern #19559 |
| event\_say · 22 | e.message:findi("leggings") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Krivn_S-Tai.lua#L23) \[silk thread\] · Bone, Mail, Leggings, Kit, Tattered, Pattern, components, calcified, necessary, combine, quality • SummonItem Tattered Pant Pattern #19560 |
| event\_say · 25 | e.message:findi("sleeves") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Krivn_S-Tai.lua#L26) \[silk thread\] · Bone, Mail, Sleeves, Kit, Tattered, Pattern, components, calcified, necessary, combine, humerus • SummonItem Tattered Sleeve Pattern #19557 |
| event\_say · 28 | e.message:findi("tunic") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Krivn_S-Tai.lua#L29) \[silk thread\] · Bone, Mail, Tunic, Kit, Tattered, Pattern, components, calcified, necessary, combine, quality • SummonItem Tattered Tunic Pattern #19556 |
| event\_say · 31 | e.message:findi("silk thread") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Krivn_S-Tai.lua#L32) \[sewing kit / loom\] · Silk, Thread, Two, spiderling, community, combined, create, sewing |
| event\_say · 33 | e.message:findi("sewing kit") or e.message:findi("loom") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Krivn_S-Tai.lua#L34) Furrier, Royale, Neriaks, Third, Quarter, Silk, Underground, Foreign, community, purchased, sewing, found, loom |
| event\_trade · 40 | Request Parchment #19584 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Krivn_S-Tai.lua#L41) \[materials\] · Ulraz's, Shadowknight, Lodge, Dead, Bone, Mail, Neriak, Nektulos, Forest, construction, assembled, materials, crafting, recruits · directions • SummonItem Mail Assembly Kit #17124 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04117

**Kwilrz Vn-Ycxa** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua)

NPC candidates 41105

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Kwilrz_Vn-Ycxa.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04118

**Lynsalai T-Nyal** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Lynsalai_T-Nyal.lua)

NPC candidates 41021

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Lynsalai_T-Nyal.lua#L6) Neriak, Teir, Dal, important, newspaper, frankly, reports, events · greeting · variable |

## I04119

**Marenkor To-Biath** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Marenkor_To-Biath.lua)

NPC candidates 41043

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Marenkor_To-Biath.lua#L6) Enjoy, Blind, Fish, Tavern, Neriak, alcohol, finest, sights, serve |

## I04120

**Morgalanth Tal-Raeloen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua)

NPC candidates 41004

**Inputs** · hail / prove myself / mystical sewing kit / key ingredients / understand / skullcaps / bracers / sandals / sleeves / trousers / gloves / robes / final test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L14) \[prove yourself\] · House, Spurned, headstone, important, reviewing, generous, research · standing · variable |
| event\_say · 15 | e.message:findi("prove myself") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L16) \[mystical sewing kit\] · First, Wizard, Enchanter, Magician, House, Spurned, mystical, clothes, however, present, someone · request |
| event\_say · 17 | e.message:findi("mystical sewing kit") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L18) \[key ingredients\] · Mystical, Sewing, Initates, House, Spurned, Cloaks, Lightwalkers, Forest, Arcane, ingredients, gathering, vegenence, crafting, generate · directions |
| event\_say · 19 | e.message:findi("key ingredients") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L20) \[understand\] · Mystical, Sewing, Kit, Bloodstained, Cloth, Spurned, Armor, Breastplate, instructions, combination, difficulty, understand, different · request, question |
| event\_say · 21>22 | e.message:findi("understand") → is\_spurned\_caster(e) | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L23) \[Skullcaps / Bracers / Sandals / Sleeves / Trousers / Robes\] · Mystical, Spurned, Initiate, Skullcaps, Bracers, Sandals, Sleeves, Trousers, Gloves, Robes, Forest, Arcane, Lightwalkers, opportunity · request, directions · variable • SummonItem Mystical Sewing Kit #17246 |
| event\_say · 21>25 | e.message:findi("understand") → otherwise | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L26) House, Spurned, Begone, member · standing |
| event\_say · 28 | e.message:findi("skullcaps") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L29) 1, Blood, Drenched, Cloak, Ash, Drakeling, Scale, 2, Bone, Chips, Red, Wine, Combine, Mystical · request, conflict • SummonItem Enchanted Cap Pattern #22628 |
| event\_say · 31 | e.message:findi("bracers") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L32) 1, Blood, Drenched, Cloak, Black, Mamba, Skin, Fire, Eye, Short, Beer, Combine, Mystical, Sewing · request, conflict · variable • SummonItem Enchanted Bracer Pattern #22629 |
| event\_say · 34 | e.message:findi("sandals") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L35) 2, Blood, Drenched, Cloaks, Snake, Scales, Bear, Pelt, Combine, Mystical, Sewing, Kit, Bloodstained, Cloth · request, conflict · variable • SummonItem Enchanted Slippers Pattern #22630 |
| event\_say · 37 | e.message:findi("sleeves") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L38) 3, Blood, Drenched, Cloaks, 1, Fire, Beetle, Leg, Black, Wolf, Pelt, Water, Flask, Combine · request, greeting, conflict · variable • SummonItem Enchanted Sleeves Pattern #22631 |
| event\_say · 40 | e.message:findi("trousers") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L41) 4, Blood, Drenched, Cloaks, 1, Deathfist, Legionnaire, Scalp, 2, Bone, Chips, Ruined, Wolf, Pelt · request, greeting, conflict · variable • SummonItem Enchanted Trousers Pattern #22632 |
| event\_say · 43 | e.message:findi("gloves") | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L44) Excellent, 3, Blood, Drenched, Cloaks, 2, Garter, Snake, Tongues, Spiderling, Silks, Combine, Mystical, Sewing · request, conflict · variable • SummonItem Enchanted Gloves Pattern #22633 |
| event\_say · 46 | e.message:findi("robes") | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L47) \[final test\] · House, Spurned, Ceremonial, Gown, 5, Blood, Drenched, Cloaks, 2, Basilisk, Eye, Stalks, 1, Embalming · request, conflict · variable • SummonItem Enchanted Robe Pattern #22634 |
| event\_say · 49 | e.message:findi("final test") | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L50) Orc, Chieftans, Nektulos, Prayer, battlefield, proficient, initiates, separated, bringing · request |
| event\_trade · 56 | Chief Deroslans Prayer Beads #22642 + Chief Ferilsars Prayer Beads #22643 + Chief Wasolors Prayer Beads #22644 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Morgalanth_Tal-Raeloen.lua#L57) battlefield, certainly, classroom, dedicated, initiates · request • SummonItem Ceremonial Dagger of the Spurned #22647 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04121

**Narex T-Vem** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua)

NPC candidates 41030

**Inputs** · hail / duties / accept the mission / leatherfoot / collect the bounty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua#L7) \[duties / Leatherfoot\] · Cauldron, Hate, Leatherfoot, performed, skullcap, service, veteran, warrior · request, greeting, question |
| event\_say · 8>9 | e.message:findi("duties") → player:GetFaction(NPC) \<= 4 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua#L10) \[accept the mission\] · Erudite, Lavastorm, importance, powerful, mission, accept, assist · hunt |
| event\_say · 8>11 | e.message:findi("duties") → otherwise | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua#L12) Indigo, Brotherhood, Neriak, return, serve, done · request |
| event\_say · 14>15 | e.message:findi("accept the mission") → player:GetFaction(NPC) \<= 4 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua#L16) Lavastorm, Mountain, Range, Apparently, Erudite, dangerous, direction, employing, strength, entered · request, hunt, directions, standing |
| event\_say · 14>17 | e.message:findi("accept the mission") → otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua#L18) Indigo, Brotherhood, Neriak, return, serve, done · request |
| event\_say · 20>21 | e.message:findi("leatherfoot") → player:Class() == "Warrior" | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua#L22) \[collect the bounty\] · Rivervale, Leatherfoot, Raiders, Neriak, exterminated, infiltrating, halflings, glorious, warriors · request, question |
| event\_say · 20>23 | e.message:findi("leatherfoot") → otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua#L24) Indigo, Brotherhood, Neriak, Fewer, Leatherfoot, Raiders, Nektulos, Master, Narex, skullcaps, loyalty, warrior, nature, return · request |
| event\_say · 26 | e.message:findi("collect the bounty") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua#L27) Leatherfoot, Raiders, Nektulos, Raider, skullcaps, collect, bounty, reward, fewer · request, hunt, gratitude, trade, question |
| event\_trade · 33 | Goblin Supply Pouch #13886 |  |
| event\_trade · 33>34 | Goblin Supply Pouch #13886 → player:GetFaction(NPC) \<= 4 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua#L35) Fine, Lavastorm, featherweight, denizens, reward, unkind, fleet · request, gratitude, standing • SummonItem Featherweight Pouch #17972 • Faction Indigo Brotherhood #270 2 • Faction Emerald Warriors #326 -5 • Faction Steel Warriors #311 -5 • Faction Primordial Malice #1522 -5 • AddEXP 17150 |
| event\_trade · 33>42 | Goblin Supply Pouch #13886 → otherwise | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua#L43) Indigo, Brotherhood, Neriak, return, serve, done · request • SummonItem Goblin Supply Pouch #13886 |
| event\_trade · 46 | Leatherfoot Raider Skullcap #13113 + Leatherfoot Raider Skullcap #13113 + Leatherfoot Raider Skullcap #13113 + Leatherfoot Raider Skullcap #13113 |  |
| event\_trade · 46>47 | Leatherfoot Raider Skullcap #13113 + Leatherfoot Raider Skullcap #13113 + Leatherfoot Raider Skullcap #13113 + Leatherfoot Raider Skullcap #13113 → player:GetFaction(NPC) \<= 5 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua#L48) done, slay · request, hunt • SummonItem Footman's Voulge #12257 • GiveCash 0, 0, 4, 0 • Faction Indigo Brotherhood #270 2 • Faction Emerald Warriors #326 -5 • Faction Steel Warriors #311 -5 • Faction Primordial Malice #1522 -5 • AddEXP 250 |
| event\_trade · 46>56 | Leatherfoot Raider Skullcap #13113 + Leatherfoot Raider Skullcap #13113 + Leatherfoot Raider Skullcap #13113 + Leatherfoot Raider Skullcap #13113 → otherwise | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Narex_T-Vem.lua#L57) Indigo, Brotherhood, Neriak, return, serve, done · request • SummonItem Leatherfoot Raider Skullcap #13113 • SummonItem Leatherfoot Raider Skullcap #13113 • SummonItem Leatherfoot Raider Skullcap #13113 • SummonItem Leatherfoot Raider Skullcap #13113 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04131

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/player.lua)

See the source for control flow or shared behavior.

## I04122

**Ryoz K-Tarn** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Ryoz_K-Tarn.lua)

Empty file. No dialogue inferred.

## I04123

**Rysva To-Biath** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Rysva_To-Biath.lua)

NPC candidates 41042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Rysva_To-Biath.lua#L7) drink · greeting |
| event\_trade · 13 | Note #18200 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Rysva_To-Biath.lua#L14) gone, note · request • SummonItem Note #18201 • Faction Dreadguard Inner #370 10 • Faction Dreadguard Outer #334 10 • Faction Dark Bargainers #236 10 • AddEXP 100 |
| event\_trade · 21 | Dark Elf Decapitated Head #13846 + Note #18201 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Rysva_To-Biath.lua#L22) book, gone · request • SummonItem Book of Turmoil #18202 • Faction Dreadguard Inner #370 10 • Faction Dreadguard Outer #334 10 • Faction Dark Bargainers #236 10 • AddEXP 72900 |
| event\_trade · 28 | Torn, Burnt Book #19071 + Torn, Frost-covered Book #19070 + platinum 1000 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Rysva_To-Biath.lua#L29) quickly, book · request • SummonItem Book of Scale #18302 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04124

**Seloxia Punox** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Seloxia_Punox.lua)

NPC candidates 41066

**Inputs** · hail / mistress / little test / venture to oggok

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 13 | player:HasItem(18751) | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Seloxia_Punox.lua#L14) Seloxia, Punox, Seek, Cauldron, Hate, Warrior, True, female, begin, dread, fills, power · request, directions |
| event\_say · 19 | e.message:findi("hail") | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Seloxia_Punox.lua#L20) Indigo, Brotherhood, Mistress, beautiful, features, warriors, address, fashion · question |
| event\_say · 21 | e.message:findi("mistress") | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Seloxia_Punox.lua#L22) \[little test\] · Cauldron, Hate, Indigo, Brotherhood, Neriak's, Neriak, Dark, Father, King, Naythox, Thex, Seloxia, Punox, Nektulos · standing, question · variable |
| event\_say · 23 | e.message:findi("little test") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Seloxia_Punox.lua#L24) \[venture to Oggok\] · Ambassador, Oggok, Combat, Overcoming, Fast, fighting, warriors, nothing, venture, desire · question |
| event\_say · 25 | e.message:findi("venture to oggok") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Seloxia_Punox.lua#L26) Deliver, Ambassador, inferior, practice, warriors, another, k'rynn · request, directions, conflict • SummonItem Sealed Letter #18842 |
| event\_trade · 33 | Tattered Note #18751 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Seloxia_Punox.lua#L34) Indigo, Brotherhood, Hmmm, Here's, Defend, Neriak, scrawny, welcome, allies, guild, tunic · greeting • SummonItem Old Training Tunic\* #13580 • AddEXP 100 • Faction Indigo Brotherhood #270 100 • Faction Emerald Warriors #326 -15 • Faction Steel Warriors #311 -5 • Faction Primordial Malice #1522 -200 |
| event\_trade · 42 | Sealed Letter #18843 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Seloxia_Punox.lua#L43) Teir, Dal, Indigo, Brotherhood, King, Naythox, Thex, teir'dal, courier, further, service, warrior · gratitude • SummonItem Bronze Short Sword #5026 • AddEXP 250 • Faction Indigo Brotherhood #270 10 • Faction Emerald Warriors #326 -1 • Faction Steel Warriors #311 -1 • Faction Primordial Malice #1522 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04125

**Sivy G-Noir** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Sivy_G-Noir.lua)

NPC candidates 41085

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Sivy_G-Noir.lua#L6) simply, wares, gawk, view, wish · question |

## I04126

**Trizam N-Tan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Trizam_N-Tan.lua)

NPC candidates 41065

**Inputs** · hail / deathfist / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Trizam_N-Tan.lua#L8) \[deathfist\] · Cauldron, Hate, Trizam, deathfist, agendas, warrior, reason, return · request, question |
| event\_say · 9 | e.message:findi("deathfist") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Trizam_N-Tan.lua#L10) \[collect\] · Malden's, Fancy, Deathfist, Orcs, Commonlands, Freeport, King, Nathox, appointed, spending, warriors, collect, mission · request, hunt, question |
| event\_say · 11 | e.message:findi("collect") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Trizam_N-Tan.lua#L12) King, Naythox, Thex, Commonlands, Leave, Hooks, Innoruuk, yourself, command, hanging, venture, reason · request, hunt, directions, gratitude, standing |
| event\_trade · 18 | Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 + Orc Pawn Pick #13885 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Trizam_N-Tan.lua#L19) Neriak, instructed, provisions, pantries, choose, reward · gratitude • Faction Indigo Brotherhood #270 5 • Faction Emerald Warriors #326 -5 • Faction Steel Warriors #311 -5 • Faction Primordial Malice #1522 -5 • AddEXP 25 • SummonItem Neriak Nectar #13021 · 2 • SummonItem Rotgrub Rye #13022 • GiveCash 0, eq.ChooseRandom(4, 5, 6), 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04132

**vengeful spirit** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/vengeful_spirit.lua)

NPC candidates 41106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 6000000 |
| event\_timer · 10 | e.timer == "despawn" | stop\_timer "despawn" • depop |
| event\_trade · 18 | Scroll of Flayed Goblin Skin #18401 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/vengeful_spirit.lua#L20) brightly, catches, quickly, cackle, flames · standing • stop\_timer "despawn" • SummonItem Blued Two-Handed Hammer #6403 • AddEXP 132775 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04127

**Volkoon D-Dbth** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Volkoon_D-Dbth.lua)

NPC candidates 41059

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Volkoon_D-Dbth.lua#L6) pleased, stocked, report, fully, goods · greeting |

## I04128

**Vorshar the Despised** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Vorshar_the_Despised.lua)

NPC candidates 41081

**Inputs** · why were you selected / what legend / why did you return

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("why were you selected") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Vorshar_the_Despised.lua#L6) \[legend\] · Hateful, Father, However, intelligence, explain, lacking, thought, easily · question |
| event\_say · 7 | e.message:findi("what legend") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Vorshar_the_Despised.lua#L8) \[Combine Empire.\] · Dark, Elf, Innoruuk's, Combine, Empire, Teir, Dal, creatures, decision, uprising, discuss, opposed |
| event\_say · 9 | e.message:findi("why did you return") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Vorshar_the_Despised.lua#L10) \[worthy of Innoruuk's recognition\] · Dark, Father's, Father, Realm, Heroes, Innoruuk's, recognition, themselves, followers, judgement, consider · standing |

## I04129

**Yegek B-Larin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Yegek_B-Larin.lua)

NPC candidates 41029

**Inputs** · hail / seloxia punox sent me \| seloxia sent me / second test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| yegek\_faction · - | — | Faction Indigo Brotherhood #270 amount |
| yegek\_faction · - | — | Faction Emerald Warriors #326 -math.max(1, math.floor(amount / 10)) |
| yegek\_faction · - | — | Faction Steel Warriors #311 -math.max(1, math.floor(amount / 10)) |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Yegek_B-Larin.lua#L17) \[sent\] · Indigo, Cauldron, Hate, Yegek, corridors, brother, welcome, anyone, likely · greeting, question |
| event\_say · 18>19 | e.message:findi("seloxia punox sent me") or e.message:findi("seloxia sent me") → fac \<= 4 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Yegek_B-Larin.lua#L20) Nektulos, Forest, Combine, Hold, Seloxia, creatures, received, training, beetle, infest · request • SummonItem Empty Bag #17942 |
| event\_say · 18>22 | e.message:findi("seloxia punox sent me") or e.message:findi("seloxia sent me") → otherwise | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Yegek_B-Larin.lua#L23) Indigo, Brotherhood, reputation, earned, return, worthy, trust · request, gratitude, standing |
| event\_say · 25>26 | e.message:findi("second test") → fac \<= 4 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Yegek_B-Larin.lua#L27) Teir, Dal, relinquish, cowardly, teir'dal, battle, combat · request, question |
| event\_say · 25>28 | e.message:findi("second test") → otherwise | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Yegek_B-Larin.lua#L29) Indigo, Brotherhood, reputation, earned, return, worthy, trust · request, gratitude, standing |
| event\_trade · 38 | fac \<= 4 and Bag of Eyes n Bones #13887 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Yegek_B-Larin.lua#L39) \[second test\] · Excellent, fortitude, passed, reward, second, ready · request, gratitude, question • yegek\_faction yegek\_faction e, 5 • SummonItem pool Iron Ration #13005 \| Torch #13002 • GiveCash 0, 4, 0, 0 • AddEXP 150 |
| event\_trade · 45 | fac \<= 4 and Short Sword #5001 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Yegek_B-Larin.lua#L46) predator, whether, blade, gone, prey • spawn2 TeirDal\_coward · 41098, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · 48 | fac \<= 4 and Teir\`Dal Head #13888 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Yegek_B-Larin.lua#L49) Hah, Indigo, Brotherhood, entertaining, shudder, anyone, earned, blade · gratitude • yegek\_faction yegek\_faction e, 10 • SummonItem Sullied Two Handed Sword #10715 • AddEXP 300 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04130

**Zanotix Ixtaz** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Zanotix_Ixtaz.lua)

NPC candidates 41044

**Inputs** · hail / what indigo sabres / blue flame / ritual

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Zanotix_Ixtaz.lua#L7) \[indigo sabres\] · Zanotix, Ixtaz, Neriak, weaponsmith, disturbed, crafting, greatest, products · question |
| event\_say · 8 | e.message:findi("what indigo sabres") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Zanotix_Ixtaz.lua#L9) Indigo, Teir, Dal, Neriak, Lord, Hate, successfully, constructed, adamantite, interested, swordsmen |
| event\_say · 10 | e.message:findi("blue flame") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Zanotix_Ixtaz.lua#L11) \[ritually\] · Blue, Flame, Vengence, Zanotix, adamantite, sacrificed, ancestral, unmatched, absently |
| event\_say · 12 | e.message:findi("ritual") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Zanotix_Ixtaz.lua#L13) Ritual, 75, instance, platinum, remember, lately, pieces · trade, question |
| event\_trade · 19 | platinum 75 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Zanotix_Ixtaz.lua#L20) Librarian, Nallar, Denouncer, Ixtaz, 3, pockets, quickly, return, coins, least · request · variable • AddEXP 26555 |
| event\_trade · 22 | Vial of Noble's Blood #1890 | [L23 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/neriakb/Zanotix_Ixtaz.lua#L23) Neriak, Citizen, Almost, immediately, sacrifice, violently, brightly, presence · conflict · variable • spawn2 vengeful\_spirit · 41106, 0, 0, -867, 70, -35, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

