# Cabilis East · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a froglok slave](#i00703) · [an Iksar crusader](#i00704) · [Arch Duke Xog](#i00638) · [Artisan Sieeva Koan](#i00639) · [Brewer Prixal](#i00640) · [Bugrin the Gatherer](#i00641) · [Clerk Doval](#i00642) · [Crusader Zixo](#i00643) · [Drill Master Dal](#i00644) · [Drill Master Kyg](#i00645) · [Drill Master Vygan](#i00646) · [Elder Patriarch Ixthal](#i00647) · [Exterminator Sahizz](#i00648) · [Grand Master Glox](#i00649) · [Grype](#i00650) · [Half Elf Maiden](#i00651) · [Hierophant Dexl](#i00652) · [Hierophant Granix](#i00653) · [Hierophant Oxyn](#i00654) · [Hierophant Zand](#i00655) · [Himart Kichith](#i00656) · [Klok Dytar](#i00657) · [Klok Ixmid](#i00658) · [Klok Mugruk](#i00659) · [Klok Poklon](#i00660) · [Klok Scaznar](#i00661) · [Klok Unlar](#i00662) · [Klok Vednir](#i00663) · [Klok Wyga](#i00664) · [Librarian Zimor](#i00665) · [Lord Gikzic](#i00666) · [Lord Korzin](#i00667) · [Lord Qyzar](#i00668) · [Master Bain](#i00669) · [Master Glox](#i00670) · [Master Niska](#i00671) · [Master Raska](#i00672) · [Pagnar Vyng](#i00673) · [player](#i00705) · [Prime Hierophant Vek](#i00674) · [Prime Patriarch Vuzx](#i00637) · [Sarth Scarscale](#i00675) · [Shezlie Furscale](#i00676) · [Sirtha Scarscale](#i00677) · [Smithy Bashdyn](#i00678) · [Smithy Krikt](#i00679) · [Smithy Vyx](#i00680) · [Smithy Xzatik](#i00681) · [Smithy Ygen](#i00682) · [Soulbinder Shakar](#i00683) · [Squire Gristle](#i00684) · [the Court Chronicler](#i00706) · [The Toilmaster](#i00685) · [Trooper Azalin](#i00686) · [Trooper Begzei](#i00687) · [Trooper Byzin](#i00688) · [Trooper Feglesh](#i00689) · [Trooper Fryp](#i00690) · [Trooper Ishlin](#i00691) · [Trooper Keplar](#i00692) · [Trooper Nagraz](#i00693) · [Trooper Nishnish](#i00694) · [Trooper Rofylin](#i00695) · [Trooper Shestar](#i00696) · [War Baron Eator](#i00697) · [War Historian Kobl](#i00698) · [Weaponsmith Grugl](#i00699) · [Zauz Malgorne](#i00700) · [Zazlan Furscale](#i00701) · [Zreezas](#i00702)

## I00703

**a froglok slave** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/a_froglok_slave.lua)

NPC candidates 106007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Grayish Liquid #14799 | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/a_froglok_slave.lua#L5) dissolves, slave's, liquid, puddle, green • SummonItem Froglok Goo #14805 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00704

**an Iksar crusader** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/an_Iksar_crusader.lua)

NPC candidates 106301

**Inputs** · hail / sent / traitor / charasis tome / recipients / spider riders / ready to depart

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/an_Iksar_crusader.lua#L7) Pain, attention, follower, together, clicks, heels · greeting, question |
| event\_say · 8 | e.message:findi("sent") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/an_Iksar_crusader.lua#L9) \[traitor / Charasis Tome / recipients\] · Still, Lords, Charasis, Tome, single-handed, delivering, formidable, recipients, certainly |
| event\_say · 10 | e.message:findi("traitor") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/an_Iksar_crusader.lua#L11) \[ready to depart\] · Cabilis, Outland, disguised, outfitted, territory, skinless, outpost · question |
| event\_say · 12 | e.message:findi("charasis tome") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/an_Iksar_crusader.lua#L13) \[ready to depart\] · Charasis, Tome, apprehend, returned, traitor, depart, temple |
| event\_say · 14 | e.message:findi("recipients") | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/an_Iksar_crusader.lua#L15) \[spider riders\] · Evil, Bloated, disembowelment, inflicted, opponents, skinless, covered |
| event\_say · 16 | e.message:findi("spider riders") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/an_Iksar_crusader.lua#L17) Most, Little, encounters, reported, skinless, spiders, appear |
| event\_say · 18 | e.message:findi("ready to depart") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/an_Iksar_crusader.lua#L19) Beware, disguised, hillside, returned, skinless, outpost · request, directions, warning, trade • SummonItem Coin #12691 |

## I00638

**Arch Duke Xog** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua)

NPC candidates 106109

**Inputs** · hail / greenmist / argest / ancient library / where / strange iksar / test

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 13 | player:HasItem(18205) | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L14) Iksar, Arch, Duke, Xog, Shadowknight, Open, addressing, inventory, reptilian, continue, darkness |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L20) Crusaders, Greenmist, Scaled, Mystics, Cazic, Thule, cazic-thule, suffering, grounds, belong, sacred · standing |
| event\_say · 21 | e.message:findi("greenmist") | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L22) \[Argest\] · Greenmist, Unholy, Khukri, Rile, 1056, Argest, Pure, destroyed, knowledge, libraries, surprised, explorer · question |
| event\_say · 23 | e.message:findi("argest") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L24) \[ancient library\] · Lord, Pain, Argest, Kunark, Greenmist, believed, crusader, explorer, location, returned · directions |
| event\_say · 25 | e.message:findi("ancient library") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L26) \[where\] · Within, Lord, Argest, discovered, themselves, decimated, discovery, explorers |
| event\_say · 27 | e.message:findi("where") | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L28) Alas, Greenmist, Argest, Reports, Legion's, Frontier, Mountain, Argest's, despondent, captured, digested, locating, question |
| event\_say · 29 | e.message:findi("strange iksar") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L30) \[test\] · Crusader, According, Geanik, information, apparently, concerning, converting, obviously |
| event\_say · 31 | e.message:findi("test") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L32) Learning, Righteousness, Lord, Fear, Father, Crusader, Righteous, undistracted, reference, sapphires, actions, action · request, directions |
| event\_trade · 39 | Guild Summons #18205 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L40) Lords, Pain, Cazic, Thule, Crusaders, Seek, Lord, Gikzic, brotherhood, cazic-thule, hierophants, knighthood, deliver · request, directions, greeting • SummonItem Pawn's Khukri #5120 • AddEXP 100 • GiveCash 3, 1, 0, 0 • Faction Crusaders of Greenmist #442 100 • Faction Legion of Cabilis #441 25 |
| event\_trade · 47 | Stupendous Tome #18051 + Hero's Khukri #5126 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L48) Vok, Zov, Cazic, Lord, Pain, yourself, abandon, legible, scrolls, accept · directions • SummonItem Lord of Pain's Khukri #5128 • GiveCash 0, 0, 0, 4 • AddEXP 4000 • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · 55 | Illegible Note: Bracer #14791 | [L56 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L56) \[strange Iksar\] · Finally, Several, Geanik, Goblins, Warsliks, Wood, Iksar, furthering, crusaders, loathsome, recently, against |
| event\_trade · 57 | Traitor's Heart #14807 + Sapphire #10034 + Sapphire #10034 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L58) resolving, reward, thanks, issue · gratitude • SummonItem Xog's Reference: Bracer #14808 • AddEXP 10000 |
| event\_trade · 62 | Greenmist Icon #14814 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L63) You're, Leave, profession, idiot, sight · standing · variable • Faction Crusaders of Greenmist #442 -50 • Faction Legion of Cabilis #441 -50 |
| event\_trade · 66 | Illegible Note: Gauntlets #14792 | [L67 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L67) Right, Lord's, righteousness, instruction, direction, quietly, reading · request, hunt, directions · variable |
| event\_trade · 68 | Head of Blackhand #14806 + Star Ruby #10032 + Star Ruby #10032 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Arch_Duke_Xog.lua#L69) done · gratitude · variable • SummonItem Xog's Reference: Gauntlet #14809 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00639

**Artisan Sieeva Koan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Artisan_Sieeva_Koan.lua)

**Inputs** · hail / glory / techniques / armor / symbol

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Artisan_Sieeva_Koan.lua#L11) \[glory\] · Artisan, Sieeva, Koan, Returning, Iksar, Norrath, conquests, dreaming, crusade, venture, willing · greeting · variable |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("glory") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Artisan_Sieeva_Koan.lua#L13) \[techniques\] · Artisan, Sieeva, Koan, Cabilis, craftsmanship, techniques, ancestors, different, detailed |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("techniques") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Artisan_Sieeva_Koan.lua#L15) \[cultural armor patterns / cultural symbol patterns\] · Artisan, Sieeva, Koan, craftsmanship, interested, regressed, uncovered, cultural · question |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("armor") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Artisan_Sieeva_Koan.lua#L17) Artisan, Sieeva, Koan, Excellent, Swamp, Hope, Lake, Ill, Omen, bloodstone, bloodgill, finished, preserve, pattern · request |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("symbol") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Artisan_Sieeva_Koan.lua#L19) Artisan, Sieeva, Koan, You're, Though, During, consistency, impressions, inspiration, impression, interested · request, directions, question |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Artisan_Sieeva_Koan.lua#L23) Artisan, Sieeva, Koan, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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
| event\_trade · 109>111 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5785,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Iksar Culture #38463 |
| event\_trade · 109>114 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5788,4) and Revered Impression Book #34998 | QuestReward Revered Book of Iksar Culture #38464 |
| event\_trade · 109>117 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Iksar Culture #38465 |
| event\_trade · 109>120 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Iksar Culture #38466 |
| event\_trade · 109>124 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Iksar Culture #35761 |
| event\_trade · 109>127 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Iksar Culture #35762 |
| event\_trade · 109>130 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49970 |
| event\_trade · 109>133 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123422 |
| event\_trade · 109>136 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112556 |
| event\_trade · 109>139 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134605 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00640

**Brewer Prixal** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Brewer_Prixal.lua)

NPC candidates 106096

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Brewer_Prixal.lua#L6) Brewer, Prixal, Kunark, astonishing, assortment, beverages, heartiest, drinks |

## I00641

**Bugrin the Gatherer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Bugrin_the_Gatherer.lua)

NPC candidates 106302

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Bugrin_the_Gatherer.lua#L5) alive |
| event\_death\_complete · - | — | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Bugrin_the_Gatherer.lua#L9) Radiant, Green, hisss, stop |

## I00642

**Clerk Doval** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Clerk_Doval.lua)

NPC candidates 106122

**Inputs** · hail / proposition / restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Clerk_Doval.lua#L7) \[proposition\] · Looking, proposition, adventurer, lager, looks, sorts · question |
| event\_say · 8 | e.message:findi("proposition") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Clerk_Doval.lua#L9) \[deliver the restraining order\] · Legion, restraining, restraint, drinking, training, troopers · request, standing, question |
| event\_say · 10 | e.message:findi("restraining order") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Clerk_Doval.lua#L11) \[sign the restraining order\] · Frogzin, Fryp, Gummin, Inkin, Nishnish, Ogmire, Ozlot, Roklon, Selbat, Taer, alphabetical, restraining, restraint, troopers' · directions, trade • SummonItem Legion Order #18240 |
| event\_trade · 18 | Legion Order #18250 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Clerk_Doval.lua#L19) personal, troopers, library, rowdy, band · gratitude, trade • SummonItem pool The Book of Knowledge #12460 \| The Code of Combat #12461 • GiveCash 0, 5, 0, 0 • Faction Cabilis Residents #440 440 • Faction Legion of Cabilis #441 30 • AddEXP 1200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00643

**Crusader Zixo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Crusader_Zixo.lua)

NPC candidates 106024

**Inputs** · hail / no / yes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Crusader_Zixo.lua#L7) handed, empty, knave, lose, pike · question |
| event\_say · 8 | e.message:findi("no") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Crusader_Zixo.lua#L9) Continue, Legion, Cabilis, Cazic, Thule, Victory, cazic-thule, beneath, enemies, blades, fall |
| event\_say · 10 | e.message:findi("yes") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Crusader_Zixo.lua#L11) Toilmaster, Read, Crusaders, Greenmist, incompetence, immediately, impossible, broodling, overcome · request, directions • SummonItem Ragged Book #18271 |
| event\_trade · 18 | Rites of Exoneration #18272 + Filled Penance Bag #24770 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Crusader_Zixo.lua#L19) thinking, return, gives, takes, item · request • [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Crusader_Zixo.lua#L20) Lucky, Praise, Cazic, Thule, cazic-thule, chance, earned, second · gratitude • SummonItem Partisan's Pike #5130 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00644

**Drill Master Dal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Dal.lua)

NPC candidates 106079

**Inputs** · hail / new recruit / legion soldier / ready for my task \| ready for your task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Dal.lua#L7) \[new recruit / legion soldier\] · Another, recruit, soldier, legion, leave, speak · directions, standing, question |
| event\_say · 8 | e.message:findi("new recruit") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Dal.lua#L9) \[ready for your task\] · Partisan, Fortress, Talishan, blacksmith, broodlings, available, dimwitted, knowledge · standing, question |
| event\_say · 10 | e.message:findi("legion soldier") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Dal.lua#L11) War, Baron, Marrtail's, Marauders, encountered, unavailable, themselves, operating, forsaken · request, directions |
| event\_say · 12 | e.message:findi("ready for my task") or e.message:findi("ready for your task") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Dal.lua#L13) Partisan, Into, Hopefully, sabertooth, skeletons, curscale, decaying, rewarded · request, conflict • SummonItem Partisan Pack #17997 |
| event\_trade · 20 | Marauder Snout Ring 'MM' #12915 + Marauder Snout Ring 'MM' #12915 + Marauder Snout Ring 'MM' #12915 + Marauder Snout Ring 'MM' #12915 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Dal.lua#L21) shimmering, slithering, available, tailors, working · directions • SummonItem pool Leech Husk Tunic #12917 \| Leech Husk Leggings #12918 \| Leech Husk Gloves #12919 \| Leech Husk Wrist Bands #12920 \| Leech Husk Boots #12921 • Faction Legion of Cabilis #441 10 • Faction Cabilis Residents #440 10 • Faction Scaled Mystics #445 10 • Faction Crusaders of Greenmist #442 10 • Faction Swift Tails #444 10 • AddEXP 1000 • GiveCash 0, 14, 0, 0 |
| event\_trade · 31 | Full Partisan Pack #12673 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Dal.lua#L32) promised, recruit, reward, count, done · gratitude • SummonItem Curscale Buckler #12674 • Faction Legion of Cabilis #441 2 • Faction Cabilis Residents #440 2 • Faction Scaled Mystics #445 2 • Faction Crusaders of Greenmist #442 2 • Faction Swift Tails #444 2 • AddEXP 250 • GiveCash 0, 9, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00645

**Drill Master Kyg** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Kyg.lua)

NPC candidates 106077

**Inputs** · hail / footman pike / slay many beasts / weapons of our foes / footman moglok / assist warlord hikyg

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Kyg.lua#L7) \[footman pike\] · Time, Iksar, Empire, recruits, footman, weapons, welcome, fight · greeting |
| event\_say · 8 | e.message:findi("footman pike") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Kyg.lua#L9) \[slay many beasts\] · Fail, Forsaken, footman, warrior, beasts, exiled, prove · hunt |
| event\_say · 10 | e.message:findi("slay many beasts") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Kyg.lua#L11) \[weapons of our foes\] · Fill, footman's, combined, returned, footman, militia · request, hunt • SummonItem Footmans Pack #17027 |
| event\_say · 13 | e.message:findi("weapons of our foes") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Kyg.lua#L14) Fill, Froglok, Two, javelins, required, bounder, weapons, goblin |
| event\_say · 15 | e.message:findi("footman moglok") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Kyg.lua#L16) \[assist Warlord Hikyg\] · Warlord, Hikyg, Swamp, Gate, Trooper, Moglok, encountered, difficulty, requested, situation, soldier · directions, question |
| event\_say · 17 | e.message:findi("assist warlord hikyg") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Kyg.lua#L18) Footman, Moglok, garrison, instruct, mission, swamp, note · request • SummonItem Sealed Note #18234 |
| event\_trade · 25 | Full Footman's Pack #12430 + Militia's Pike #5131 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Kyg.lua#L26) \[Memory of Sebilis\] · Kyg, Forge, War, Baron, Memory, Sebilis, legionnaire, footman's, audience, footman, subject • SummonItem Footman Head Plans #12475 • AddEXP 500 • Faction Cabilis Residents #440 2 • Faction Legion of Cabilis #441 2 • Faction Scaled Mystics #445 2 • Faction Swift Tails #444 2 • Faction Crusaders of Greenmist #442 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00646

**Drill Master Vygan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Vygan.lua)

NPC candidates 106078

**Inputs** · hail / militia pike / desire to upgrade the partisan pike / geozite tool \| want a geozite tool / want a geozite tool

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| legion\_faction · - | — | Faction Cabilis Residents #440 amount |
| legion\_faction · - | — | Faction Legion of Cabilis #441 amount |
| legion\_faction · - | — | Faction Scaled Mystics #445 amount |
| legion\_faction · - | — | Faction Swift Tails #444 amount |
| legion\_faction · - | — | Faction Crusaders of Greenmist #442 amount |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Vygan.lua#L16) Drill, Master, Legion, Cabilis, chitchat, fortress, summoned, chosen, guild · directions |
| event\_say · 17 | e.message:findi("militia pike") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Vygan.lua#L18) \[geozite tool / desire to upgrade the partisan pike\] · Cabilis, performed, partisan, pursuits, upgraded, warriors · question |
| event\_say · 19 | e.message:findi("desire to upgrade the partisan pike") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Vygan.lua#L20) Someone, Iksar, swamplands, escaping, partisan, smuggled, contact · request |
| event\_say · 21 | e.message:findi("geozite tool") and not e.message:findi("want a geozite tool") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Vygan.lua#L22) \[want a geozite tool\] · Geozite, Tool, Legion, Cabilis, broodling, necessary, serrated, warriors, produce · question |
| event\_say · 23 | e.message:findi("want a geozite tool") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Vygan.lua#L24) Cabilis, scorpions, scorpion, combine, pincers, satchel · request, directions • SummonItem Pincer Satchel #17993 |
| event\_trade · 31 | Guild Summons #18203 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Vygan.lua#L32) \[a partisan of Cabilis / militia pike\] · Hmmph, Drill, Masters, Cabilis, blacksmithing, broodlings, partisan's, partisan, rewarded · trade, question • SummonItem Partisan's Pike #5130 • AddEXP 100 • Faction Legion of Cabilis #441 100 • Faction Cabilis Residents #440 25 • Faction Scaled Mystics #445 25 • Faction Crusaders of Greenmist #442 25 • Faction Swift Tails #444 25 |
| event\_trade · 41 | Froglok Escort Fife #12675 + Iksar Head #12677 + Partisan's Pike #5130 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Vygan.lua#L42) \[geozite tool\] · Past, mancatchers, militiaman, expected, perfomed, geozite • SummonItem Militia's Pike #5131 • legion\_faction legion\_faction e, 2 • AddEXP 200 |
| event\_trade · 47 | Full Pincer Satchel #12658 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Drill_Master_Vygan.lua#L48) \[geozite tool\] · Cabilis, Lord, instructed, obviously, desires, geozite, upgrade · request, gratitude • legion\_faction legion\_faction e, 2 • AddEXP 200 • GiveCash 0, 0, 1, 0 • SummonItem pool Note to Iksar Lord #18213 \| Note to Iksar Lord #18211 \| Note to Iksar Lord #18210 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00647

**Elder Patriarch Ixthal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua)

NPC candidates 106125

**Inputs** · hail / become a patriarch of cabilis / rare items / continue training / missing member / aid our cause / attack

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua#L9) \[become a Patriarch of Cabilis\] · Elder, Patriarch, Ixthal, Prime, Cabilis, overwhelmed, continue, training, becomes, become · directions, greeting |
| event\_say · 10 | e.message:findi("become a patriarch of cabilis") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua#L11) \[rare items / training\] · training, collect, demands, mission, spirits · request |
| event\_say · 12 | e.message:findi("rare items") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua#L13) Hierophants, Claw, Cub, lichenclover, rewarded, cabbage, cracked, creeper · request |
| event\_say · 14 | e.message:findi("continue training") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua#L15) \[missing member\] · That's, Patriarchs, Cabilis, locating, missing, require, member, skills |
| event\_say · 16 | e.message:findi("missing member") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua#L17) Welgaz, continent, training, perfect, worried, search · directions |
| event\_say · 18 | e.message:findi("aid our cause") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua#L19) Travel, Place, information, apprentice, completed, gathering, regarding · request, directions · variable • SummonItem Spiritual Tome #48060 |
| event\_say · 21 | e.message:findi("attack") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua#L22) Zreezas, paranoid, attacks, within, heard, walls |
| event\_trade · 28 | Cracked Femur #12844 + Creeper Cabbage #12845 + Lichenclover #12633 + Claw of the Cub #48045 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua#L29) \[continue training\] · continue, returned, training, unharmed, reward · gratitude • SummonItem Claw of the Scout #48046 • AddEXP 1000 |
| event\_trade · 33 | Welgaz's Note #48051 + Claw of the Scout #48046 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua#L34) \[aid the cause\] · Because, Welgaz, appreciation, completed, represent, returning, decided · request • SummonItem Claw of the Apprentice #48047 • AddEXP 2000 |
| event\_trade · 38 | Spiritual Tome #48061 + Claw of the Apprentice #48047 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua#L39) Hmm, Young, Patriarch, information, situation, returned, doesn't, proudly · request • AddEXP 4000 • SummonItem Claw of the Young Patriarch #48048 |
| event\_trade · 43 | Lativ's Plans #48064 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua#L44) Young, Patriarch, headstart, location, rankings, rewarded, believe · request, directions, gratitude • AddEXP 10000 |
| event\_trade · 46 | Symbol of Lativ #48065 + Symbol of Lativ #48066 + Symbol of Lativ #48067 + Claw of the Young Patriarch #48048 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Elder_Patriarch_Ixthal.lua#L47) Excellent, recognized, yourself, bravery, deserve, matured · gratitude · variable • SummonItem Claw of the Mature Patriarch #48049 • AddEXP 25000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00648

**Exterminator Sahizz** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Exterminator_Sahizz.lua)

NPC candidates 106009

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Exterminator_Sahizz.lua#L7) scales, vermin, favor, loose, area · request, greeting, trade · variable |
| event\_trade · 13 | Loose Scale #12466 + Loose Scale #12466 + Loose Scale #12466 + Loose Scale #12466 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Exterminator_Sahizz.lua#L14) reward · gratitude · variable • AddEXP 50 • GiveCash 0, 5, 0, 0 • Faction Cabilis Residents #440 3 • Faction Legion of Cabilis #441 3 • Faction Crusaders of Greenmist #442 3 • Faction Swift Tails #444 3 • Faction Scaled Mystics #445 3 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00649

**Grand Master Glox** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Grand_Master_Glox.lua)

NPC candidates 106100

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Guild Summons #18204 | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Grand_Master_Glox.lua#L8) Master, Bain, meditation, callused, forearms, forward, heavily · directions • SummonItem Shackle of Dust #4190 • AddEXP 100 • Faction Swift Tails #444 200 • Faction Legion of Cabilis #441 50 |
| event\_trade · 14 | Illegible Note: Helm #14788 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Grand_Master_Glox.lua#L15) instructions, meditation, resumes, scrawls, note • SummonItem Note from Glox #18980 |
| event\_trade · 17 | Tiny Collar #14782 + Star Ruby #10032 + Star Ruby #10032 | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Grand_Master_Glox.lua#L18) reference, scratches, motions, brief, leave · standing • SummonItem Glox Reference #14783 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00650

**Grype** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Grype.lua)

NPC candidates 106004

**Inputs** · hail / blue talon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Grype.lua#L7) Looks, another, gulps, down, i'll, rest |
| event\_say · 8 | e.message:findi("blue talon") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Grype.lua#L9) Fist, Hmpf, introduce, bruisers, nothin', didn't, motto · directions |
| event\_trade · 15 | The Broken Glacier Souvenir Mug #30146 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Grype.lua#L16) Foot, candlestick, promised • SummonItem Foot of Candlestick #12852 |
| event\_trade · 18 | Cabilis Pale Ale #12609 + Cabilis Pale Ale #12609 + Cabilis Pale Ale #12609 + Cabilis Pale Ale #12609 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Grype.lua#L19) Blue, Talon, buuurrrpppp, expecting, swallows, yourself, helping · gratitude, trade, question • GiveCash 1, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00651

**Half Elf Maiden** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Half_Elf_Maiden.lua)

NPC candidates 106023

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Klok's Seal #54026 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Half_Elf_Maiden.lua#L8) protection, careful, expect, family, father · request, gratitude, warning • SummonItem Sealed Letter #18863 • AddEXP 2000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00652

**Hierophant Dexl** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Dexl.lua)

NPC candidates 106101

**Inputs** · Hail / sent / Zand / Sisters / vagnar

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Dexl.lua#L6) \[sent\] · Bah, Away, preocupied, continues, examining, chanting, ignores · standing, question |
| event\_say · 7 | e.message:findi("sent") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Dexl.lua#L8) \[Sisters of Scale\] · Egg, Sisters, Scale, Channeler, hierophant, splatters, holding, cudgel, female · request, directions · variable |
| event\_say · 9 | e.message:findi("Zand") and (player:GetFaction(NPC) \<= 4) | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Dexl.lua#L10) \[Sisters of Scale\] · Sisters, Scale, Channeler, hierophant, cudgel, return, skulls, await · request, directions · variable |
| event\_say · 11 | e.message:findi("Sisters") and (player:GetFaction(NPC) \<= 4) | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Dexl.lua#L12) Hmmph, Sisters, Scale, Vagnar, channeler, legendary, clothing, retrieve, mystics · directions, question |
| event\_say · 13 | e.message:findi("vagnar") and (player:GetFaction(NPC) \<= 4) | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Dexl.lua#L14) Lord, Hierophant, channeler, competent, material, supplies, capable · standing |
| event\_trade · 21 | player:GetFaction(NPC) \<= 4 and Iron Cudgel of the Channeler #5145 + Iksar Skull #12748 + Iksar Skull #12750 + Iksar Skull #12749 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Dexl.lua#L22) Sisters, Scale, Dexl, Whew, hierophant's, returned, rewarded, cudgel, people · request, question • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 10 • QuestReward Iron Cudgel of the Hierophant #5146 · XP 140000 · coin 0c 0s 0g 10p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00653

**Hierophant Granix** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Granix.lua)

NPC candidates 106114

**Inputs** · Hail / visions / dreams cloud your mind

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Granix.lua#L7) Leave, Faceless, company, visions, desire, little, peace · standing · variable |
| event\_say · 8 | e.message:findi("visions") and (player:GetFaction(NPC) \<= 4) | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Granix.lua#L9) Charasis, None, Something, Howling, Stones, investigate, happenings, happening, brothers, returned |
| event\_say · 10 | e.message:findi("dreams cloud your mind") and (player:GetFaction(NPC) \<= 4) | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Granix.lua#L11) Ancient, Leader, Kaesora, Mystic, darkness, describe, terrible, spirits, coming · conflict |
| event\_trade · 19>20 | player:GetFaction(NPC) \<= 4 and player:HasItem(5146) → Dusty Iksar Skull #30984 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Granix.lua#L21) Oracle, Qulin, necromancer, ancient's, ancients, animated, intently · request · variable • QuestReward Dusty Iksar Skull #30984 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 19>25 | player:GetFaction(NPC) \<= 4 and player:HasItem(5146) → Note to Granix #30986 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Granix.lua#L26) Cudgel, Heirophant, forcefully, ancients, ancient, glowing, spirits · request · variable • QuestReward Ornate Skull Case #17134 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Filled Ornate Skull Case #30988 + Iron Cudgel of the Hierophant #5146 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Granix.lua#L31) \[dreams / cloud\] · Commune, Ancestors, enlightenment, knowledge, troubling, ancients, brethren · variable • QuestReward SkyIron Cudgel of the Arisen #5148 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00654

**Hierophant Oxyn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua)

NPC candidates 106103

**Inputs** · hail / temple tasks \| Shaman / daily tasks \| Shaman / mud crabs / lost skulls / iron cudgel / larger problem / ancient skull / liquid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L7) \[temple tasks\] · Hierophants, Cabilis, Scale, Mystics, petitioners, ancients, guidance, temple, guide · greeting, question |
| event\_say · 8 | (e.message:findi("temple tasks")) and (player:GetFaction(NPC) \<= 4) and (player:Class() == "Shaman") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L9) \[perform daily tasks.\] · Temple, Terror, Scaled, Mystics, Crusaders, Greenmist, necessary, brothers, requires, perform, upkeep |
| event\_say · 10 | (e.message:findi("daily tasks")) and (player:GetFaction(NPC) \<= 4) and (player:Class() == "Shaman") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L11) \[mud crabs\] · Component, Scaled, Mystics, importantly, components, following, devotion, mosquito · request, trade • SummonItem Component Mortar #17020 |
| event\_say · 13 | e.message:findi("mud crabs") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L14) Mud, Lake, Ill, Omen, crustaceans, mudcaked, handful, forage, shores · directions |
| event\_say · 16 | (e.message:findi("lost skulls")) and (player:GetFaction(NPC) \<= 4) | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L17) Trilac, Brotherhoods, Crusaders, Every, disappearance, clairvoyants, petitioner, ancients, intruder · request, conflict |
| event\_say · 18>19 | e.message:findi("iron cudgel") → player:GetFaction(NPC) \<= 4 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L20) \[lost skulls\] · Iron, Cudgel, Clairvoyant, mistaken, looking, finger, gather, handed · request, directions, standing |
| event\_say · 18>21 | e.message:findi("iron cudgel") → otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L22) \[lost skulls\] · Iron, Cudgel, Clairvoyant, mistaken, looking, gather, handed, skulls · request, directions, standing |
| event\_say · 25 | (e.message:findi("larger problem")) and (player:GetFaction(NPC) \<= 4) | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L26) \[assist in collecting the ancient skulls\] · collecting, hierophant, original, supposed, ancient · conflict |
| event\_say · 27 | (e.message:findi("ancient skull")) and (player:GetFaction(NPC) \<= 4) | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L28) Hmmm, First, Cleansers, Outlands, Hand, clairvoyant, prepared, unbroken, prowess, cudgel · request, directions, standing |
| event\_say · 29 | e.message:findi("liquid") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L30) Rile, Crusaders, Greenmist, Seek, interlopers, determined, alchemist, corrupted, determine · directions |
| event\_trade · 37 | player:GetFaction(NPC) \< 5 and Note to Oxyn #3895 | [L38 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L38) \[liquid\] · Crusader, pleasure, prophecy, quickly, resting, visions · request • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 • QuestReward Bottle of Liquid Deklium #3892 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | player:GetFaction(NPC) \< 5 and Chunk of Tynnonium #3886 | [L43 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L43) Seek, Rile's, Librarian, Zimor, instruct, creator, further, learned, torment · request, directions • Faction Scaled Mystics #445 20 • Faction Legion of Cabilis #441 10 • SummonItem Note to Librarian Zimor #3893 • SummonItem Chunk of Tynnonium #3886 • QuestReward exp 5000 |
| event\_trade · 51 | player:GetFaction(NPC) \< 5 and player:Class() == "Shaman" and Full Component Mortar #12403 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L52) \[lost skulls / iron cudgel of the clairvoyant\] · Oxyn, clairvoyant, nourishment, appreciate, broodlings, furscales · gratitude, trade • Faction Scaled Mystics #445 2 • Faction Legion of Cabilis #441 1 • SummonItem Cursed Wafers #12406 · 2 • QuestReward exp 50 |
| event\_trade · 58 | player:GetFaction(NPC) \<= 4 and Morgl Skull #12721 + Logrin Skull #12722 + Waz Skull #12723 + Iron Cudgel of the Petitioner #5140 | [L59 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L59) \[much larger problem\] · Excellent, clairvoyant, yourself, missing, problem, cudgel · standing • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 5 • QuestReward Iron Cudgel of the Clairvoyant #5141 · XP 2000 · coin 0c 0s 0g 1p |
| event\_trade · 64 | player:GetFaction(NPC) \<= 4 and Skull with I #12724 + Skull with II #12725 + Iron Cudgel of the Clairvoyant #5141 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Oxyn.lua#L65) \[the chosen saviour\] · Hierophant, Zand, ancient, collect, further, saviour, chosen · request, directions · variable • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 5 • QuestReward Iron Cudgel of the Seer #5142 · XP 60000 · coin 0c 0s 5g 1p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00655

**Hierophant Zand** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Zand.lua)

NPC candidates 106102

**Inputs** · chosen savior \| chosen saviour / skulls of di nozok / hail / no / yes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | (e.message:findi("chosen savior") or e.message:findi("chosen saviour")) and (player:GetFaction(NPC) \<= 4) | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Zand.lua#L10) Skulls, Ancients, However, Froglok, Hexdoll, Frogloks, outlands, retrieve, honored, prowess, goblin · request, directions |
| event\_say · 11 | e.message:findi("skulls of di nozok") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Zand.lua#L12) infernal, digging, goblins, always, filthy |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Zand.lua#L14) Temple, Terror, Iron, Cudgel, Petitioner, ancients, welcome, guide, young, lost · greeting, question |
| event\_say · 15 | e.message:findi("no") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Zand.lua#L16) Temple, Terror, Scaled, Mystics, Wear, Faceless, attained, requires, display, station, symbol |
| event\_say · 17 | e.message:findi("yes") | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Zand.lua#L18) Toilmaster, Read, Crusaders, Greenmist, incompetence, immediately, impossible, broodling, overcome · request, directions • SummonItem Ragged Book #18271 |
| event\_trade · 25 | Rites of Exoneration #18272 + Filled Penance Bag #24770 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Zand.lua#L26) Lucky, Praise, Cazic, Thule, cazic-thule, thinking, chance, earned, return · request, gratitude • QuestReward Iron Cudgel of the Petitioner #5140 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 29>30 | player:GetFaction(NPC) \<= 4 → Froglok Hex Doll #12734 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Zand.lua#L31) Crusader, Quarg, further, outside, prowess, proven, city · request • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 10 • QuestReward The Bone Garrison #18054 · XP 80000 · coin 0c 0s 0g 5p |
| event\_trade · 29>35 | player:GetFaction(NPC) \<= 4 → Iksar Skull Helm #12741 + Iron Cudgel of the Prophet #5144 + Iksar Skull #12740 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Hierophant_Zand.lua#L36) Channeler, Temple, Terror, continue, yourself, council, proving, cudgel • Faction Scaled Mystics #445 10 • Faction Legion of Cabilis #441 10 • QuestReward Iron Cudgel of the Channeler #5145 · XP 120000 · coin 0c 0s 0g 10p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00656

**Himart Kichith** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Himart_Kichith.lua)

NPC candidates 106017

**Inputs** · hail / rare scrolls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Himart_Kichith.lua#L8) \[rare scrolls\] · Himart, Kichith, Scaled, Mystics, storekeeper, interested, knowledge, valuable, looking · greeting |
| event\_say · 9 | e.message:findi("rare scrolls") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Himart_Kichith.lua#L10) Talisman, Jasinth, Spirit, Scale, Cripple, Cannibalize, remaining, surfaced, scrolls, happen, indeed · request, directions |
| event\_trade · 16 | Spell: Cripple #19269 or Spell: Spirit of Scale #19238 or Spell: Talisman of Jasinth #19264 or Spell: Cannibalize III #19272 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Himart_Kichith.lua#L17) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Talisman of Shadoo #19267 \| Spell: Shroud of the Spirits #19271 \| Spell: Torrent of Poison #19274 \| Spell: Insidious Decay #19266 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00657

**Klok Dytar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Dytar.lua)

NPC candidates 106049

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Dytar.lua#L6) Going, Kunark, purification, assuredly, extractor, outfitter, elements · trade, question |

## I00658

**Klok Ixmid** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Ixmid.lua)

NPC candidates 106045

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Ixmid.lua#L6) Searching, sparklies, journeys, outlands, found · question |

## I00659

**Klok Mugruk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Mugruk.lua)

NPC candidates 106059

**Inputs** · hail / bristle silk / curscale armor / ^small service$ / perform a small service

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Mugruk.lua#L8) \[bristle silk\] · Ssss, Lucky, garmentsss, emperor's, finessst, bristle, emperor · greeting |
| event\_say · 9 | e.message:findi("bristle silk") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Mugruk.lua#L10) \[curscale armor\] · Huh, Under, Nahh, Still, Maybe, Hmm, affectionss, themselves, broodling, ssservice, curscale · question |
| event\_say · 11 | e.message:findi("curscale armor") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Mugruk.lua#L12) \[small service\] · Curscale, Legion, Cabilisss, adventurers, broodlings, available, sssupply, service · question |
| event\_say · 13 | e.message:findi("^small service$") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Mugruk.lua#L14) \[curscale armor / perform a small service\] · Legionnaires, Baron, curscale, demands, perform, service, ssskins · gratitude |
| event\_say · 15 | e.message:findi("perform a small service") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Mugruk.lua#L16) Combine, Mossst, Cabilisss, allegiance, available, important, curskins, curskin · request, gratitude, trade • SummonItem Empty Curskin Bag #17992 |
| event\_trade · 23 | Full Curskin Bag #12655 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Mugruk.lua#L24) \[perform the small service\] · available, curscale, another, citizen, perform • SummonItem pool Curscale Skullcap #4270 \| Curscale Snout Mount #4271 \| Curscale Choker #4272 \| Curscale Tunic #4273 \| Curscale Shawl #4274 \| Curscale Cape #4275 \| Curscale Belt #4276 \| Curscale Sleeves #4277 \| Curscale Gloves #4279 \| Curscale Leggings #4280 \| Curscale Boots #4281 • GiveCash 4, 3, 1, 0 • Faction Cabilis Residents #440 10 • Faction Legion of Cabilis #441 10 • AddEXP 10000 |
| event\_trade · 31 | Full Pouch of Leech Husks #12685 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Mugruk.lua#L32) Piles, Granite, Pebbles, Monk, Training, Bag, tailor, caste, three • SummonItem Training Bag Husk #12687 • Faction Cabilis Residents #440 5 • Faction Legion of Cabilis #441 5 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00660

**Klok Poklon** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Poklon.lua)

NPC candidates 106055

**Inputs** · hail / talon southpaw / Sisters of Scale / memory of Sebilis / steelhead gang

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Poklon.lua#L3) Pull, Its, traveler, troopers, thirsty, copper, drink · greeting, trade |
| event\_say · 4 | e.message:findi("talon southpaw") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Poklon.lua#L5) Talon, Southpaw, Thats, Master, Rinmark, possession, treasured, wrestling, gripping, remember |
| event\_say · 6 | e.message:findi("Sisters of Scale") and player:GetFaction(NPC) \< 6 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Poklon.lua#L7) Hmm, Babble, Kloks, Lake, Garrison, Sisters, Scale, Skull, Auction, Temple, bury, hear |
| event\_say · 8 | e.message:findi("memory of Sebilis") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Poklon.lua#L9) \[Steelhead gang\] · Legion, Lager, Puhh, That's, War, Baron, Sebilis, Steelhead, Cabilis, vomitorium, waltzing, blasted, brought, thieves |
| event\_say · 10 | e.message:findi("steelhead gang") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Poklon.lua#L11) Steelhead, Forsaken, Whew, Heheh, rebirthed, contests, frequent, involved, between |

## I00661

**Klok Scaznar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Scaznar.lua)

NPC candidates 106052

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Scaznar.lua#L6) Scaznar, Tailoring, adventuring, stitching, anything, rebirth, better · trade, standing |

## I00662

**Klok Unlar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Unlar.lua)

NPC candidates 106058

**Inputs** · hail / bixie berry pie

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Unlar.lua#L7) flour, greet, hands, turns, wipes • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Unlar.lua#L8) Heavy, Feel, sweetest, exactly, welcome, finest, treats · greeting, trade |
| event\_say · 9 | e.message:findi("bixie berry pie") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Unlar.lua#L10) Bixie, Iksar, Bugrin, apprentice, nourished, poisonous, delivers, mistaken · question |
| event\_trade · 16 | Bixie Berry Pie #12676 | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Unlar.lua#L17) breaks, crust, open • [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Unlar.lua#L18) questions, lockpick, answer, bugrin, device · question • spawn2 Bugrin\_the\_Gatherer · 106302, 0, 0, 120, 563, 4, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00663

**Klok Vednir** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Vednir.lua)

NPC candidates 106050

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Vednir.lua#L6) Encumbered, Treasures, Kunark, Lucky, craftsmanship, yourself, corners, outfit, craft · directions |

## I00664

**Klok Wyga** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Wyga.lua)

NPC candidates 106054

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Klok_Wyga.lua#L6) Haggle, Baron, instructs, complain, charge, prices |

## I00665

**Librarian Zimor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Librarian_Zimor.lua)

NPC candidates 106061

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Librarian_Zimor.lua#L7) Crusaders, Libraries, Chardok, Sacred, Khukri, Rile, Greenmist, Cazic, Thule, cazic-thule, immediately, creations, gathering, sanctuary · request, greeting |
| event\_trade · 13 | The History of the Greenmist #3887 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Librarian_Zimor.lua#L14) Lord, Hierophant, Oxyn, Librarian, information, attention, continues, disturbed, obviously · request • SummonItem Note to Oxyn #3895 • AddEXP 5000 • Faction Brood of Kotiz #443 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · 20 | Note to Librarian Zimor #3893 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Librarian_Zimor.lua#L21) Sarnak, Greenmist, shortsightedness, extraordinary, information, incredible, collected • SummonItem Notes from the Greenmist Tome #18320 • AddEXP 5000 • Faction Brood of Kotiz #443 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00666

**Lord Gikzic** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Gikzic.lua)

NPC candidates 106108

**Inputs** · hail / knight in training / test of a pawn / greater concern / retrieve the tome

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Gikzic.lua#L7) \[knight in training\] · Lord, Pain, presence, training, foolish, intrude, knight · question |
| event\_say · 8 | e.message:findi("knight in training") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Gikzic.lua#L9) \[wish to perform the test of a pawn\] · Complete, rewarded, perform, khukri, simple, begin · question |
| event\_say · 10 | e.message:findi("test of a pawn") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Gikzic.lua#L11) Within, 4, Beware, Klok, Mugruk, formidable, available, hatchling, curscale, fighters · request, directions, gratitude, warning • SummonItem Sarnak Head Pack #17017 |
| event\_say · 13 | e.message:findi("greater concern") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Gikzic.lua#L14) \[retrieve the tome\] · Cabilis, Origins, Pain, expeditionary, overtaken, retreated, returning, abruptly · question |
| event\_say · 15 | e.message:findi("retrieve the tome") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Gikzic.lua#L16) Place, magically, remainder, powerful, combine, froglok · request, directions • SummonItem Page of a Tome #18229 |
| event\_trade · 23 | Full Pack of Sarnak Heads #12381 + Pawn's Khukri #5120 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Gikzic.lua#L24) \[greater concern\] · formidable, opponents, precision, crusader, training • SummonItem Knave's Khukri #5121 • GiveCash 0, 0, 1, 0 • AddEXP 100 • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · 31 | Magically Locked Tome #12382 + Knave's Khukri #5121 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Gikzic.lua#L32) Soon, Lord, Pain, instructed, insanity, knight's, squire's, another · request, gratitude • SummonItem Squire's Khukri #5122 • GiveCash 0, 0, 3, 0 • AddEXP 300 • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00667

**Lord Korzin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Korzin.lua)

NPC candidates 106107

**Inputs** · hail / eternal suffering / sent / accept the calling

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Korzin.lua#L7) \[Eternal suffering\] · Eternal, suffering, seek · directions, question |
| event\_say · 8 | e.message:findi("eternal suffering") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Korzin.lua#L9) \[sent\] · Cazic, Thule, Were, Gikzic, cazic-thule, faithful, servants, blessed, curses · question |
| event\_say · 10 | e.message:findi("sent") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Korzin.lua#L11) \[accept the calling\] · Origins, Pain, Cazic, Thule, Skull, Torture, Lord, Kurn, cazic-thule, instructed, crusader, reported, talented · directions, question |
| event\_say · 12 | e.message:findi("accept the calling") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Korzin.lua#L13) Seek, Kurn, Skull, Torture, Cazic, Thule, recognize, knight's, squire's, choice, easily · request, directions, gratitude |
| event\_trade · 19 | Glowing Skull #12401 + Squire's Khukri #5122 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Korzin.lua#L20) Excellent, crusaders, magical, khukri, knight, squire • SummonItem Knight's Khukri #5123 • GiveCash 0, 0, 15, 0 • AddEXP 1500 • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00668

**Lord Qyzar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Qyzar.lua)

NPC candidates 106106

**Inputs** · hail / the year is 371 AG and our father is Rile / zealot khukri / chalp diagram / rescue grizzle / matter of betrayal / visceral dagger

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Qyzar.lua#L7) Father, birth, looks, sneer, year · question |
| event\_say · 8 | e.message:findi("the year is 371 AG and our father is Rile") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Qyzar.lua#L9) \[zealot khukri\] · allegiance, student, khukri, knight, search · directions, question |
| event\_say · 10 | e.message:findi("zealot khukri") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Qyzar.lua#L11) \[Chalp diagram / rescue Grizzle\] · Grizzle, Kromdul, Chalp, dispatched, exchange, fortress, secretly, diagram · request, directions, question |
| event\_say · 12 | e.message:findi("chalp diagram") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Qyzar.lua#L13) \[rescue Grizzle\] · Chalp, Grizzle, Kromdul, awaiting, grimaces, prisoner, another, diagram · request |
| event\_say · 14 | e.message:findi("rescue grizzle") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Qyzar.lua#L15) Chalp, diagram, become, khukri, knight, zealot · directions |
| event\_say · 16 | e.message:findi("matter of betrayal") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Qyzar.lua#L17) Goxnok, Charasis, Outlands, Hurry, charasis', delivered, entitled, evidence, departs • spawn2 an\_Iksar\_crusader · 106301, 0, 0, -113, 1000, -23.9, 60 |
| event\_say · 19 | e.message:findi("visceral dagger") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Qyzar.lua#L20) Brood, Kotiz, torturing, visceral, ancient, dagger, forged |
| event\_trade · 26 | Chalp Diagram #12496 + Knight's Khukri #5123 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Qyzar.lua#L27) \[matter of betrayal\] · Chalp, Being, betrayal, yourself, diagram, emperor, knight • SummonItem Zealot's Khukri #5124 • GiveCash 0, 0, 6, 1 • AddEXP 1600 • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · 34 | Charasis Tome #1729 + Charasis Tome Copy #1730 + Zealot's Khukri #5124 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Qyzar.lua#L35) \[visceral dagger\] · Congratulations, Crusaders, Golin, Fodcod, celebration, dispatched, operatives, artifact, crusader · request, directions • SummonItem Crusader's Khukri #5125 • GiveCash 0, 0, 0, 1 • AddEXP 2000 • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · 42 | The Visceral Dagger #7324 + Crusader's Khukri #5125 | [L43 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Lord_Qyzar.lua#L43) Ahhh, Temple, Terror, Cabilis, Crusaders, Greenmist, astonishment, returned, visceral, brought, dagger · greeting · variable • SummonItem Hero's Khukri #5126 • GiveCash 0, 0, 0, 3 • AddEXP 3000 • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00669

**Master Bain** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Bain.lua)

NPC candidates 106099

**Inputs** · hail / Grand Master Glox / ready to train / menial tasks / tailor training bags / master rinmark

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Bain.lua#L8) \[sent\] · welcome, sent · greeting, question |
| event\_say · 9 | e.message:findi("Grand Master Glox") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Bain.lua#L10) \[ready to train\] · Grand, Master, Glox, Swifttail, Under, destruction, meditation, paramount, bothered, concerns · question |
| event\_say · 11 | e.message:findi("ready to train") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Bain.lua#L12) \[menial tasks\] · chronicler, knowledge, brothers, remember, training |
| event\_say · 13 | e.message:findi("menial tasks") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Bain.lua#L14) \[tailor training bags\] · Young, training, members, perform, require, menial |
| event\_say · 15 | e.message:findi("tailor training bags") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Bain.lua#L16) Klok, Mugruk, ready-made, instruct, toughens, training, combine · request • SummonItem Leech Husk Pouch #17998 |
| event\_say · 18 | e.message:findi("master rinmark") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Bain.lua#L19) Seeking, Master, Rinmark, Court, Pain, Gone, Overthere, elements, thoughts, believe, thunder, headed · question |
| event\_trade · 25 | Pale White Tome #18468 + Vine Woven Basket #22923 or Dim White Tome #18467 + Earthenware Bowl #22922 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Bain.lua#L26) Cazic, Thule, dedication, smiles, hands, small • SummonItem Mark of Clarity #7881 • AddEXP 20000 • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · 32 | Monk Training Bag #12688 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Bain.lua#L33) Excellent, armor, pride, young, wear, work · request • SummonItem pool Sparring Headgear #4350 \| Sparring Facemask #4351 \| Sparring Collar #4352 \| Sparring Harness #4353 \| Sparring Shoulder Pads #4354 \| Sparring Rib Pad #4355 \| Sparring Arm Guards #4356 \| Sparring Grappler Gloves #4357 \| Sparring Shin Guards #4358 \| Sparring Clogs #4359 • Faction Swift Tails #444 10 • Faction Legion of Cabilis #441 5 • AddEXP 1000 • GiveCash 0, 0, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00670

**Master Glox** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Glox.lua)

NPC candidates 106120

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Glox.lua#L6) agility, prove, ready, took · question |
| event\_death\_complete · - | — | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Glox.lua#L11) Spread, shown, foes, pain |

## I00671

**Master Niska** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua)

NPC candidates 106097

**Inputs** · hail / no / yes / shackle of rock / fists of talon / troubles with an outlander / personal courier

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L7) elegance, rippling, muscles, grace, arms • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L8) Swifttails, Shackle, Dust, adornments, discipline, harnessers, identified, elements · greeting, question |
| event\_say · 9 | e.message:findi("no") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L10) disgrace, dare · question • [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L11) hisses • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L12) Toilmaster, Read, Cazic, Thule, immediately, marking, praise, truely, caste · request, directions • SummonItem Ragged Book #18271 |
| event\_say · 14 | e.message:findi("yes") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L15) Broodling, Display, Brood, adornment, enemies, pride, ranks, sight |
| event\_say · 16 | e.message:findi("shackle of rock") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L17) amazing, strikes, inches, within, snout • [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L18) \[Fists of Talon\] · Shackle, Rock, Fists, Talon, complete, embraces, interest, yourself, prepare · directions, question |
| event\_say · 19 | e.message:findi("fists of talon") | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L20) Court, Chronicler, points • [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L21) Talon, Shackle, Rock, chronicled, obtain, fists, known, earn |
| event\_say · 22 | e.message:findi("troubles with an outlander") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L23) Klok, Ephmir, Baron, Shackles, Rock, Stone, encountered, outlanders, existence, outlander, hunting · directions |
| event\_say · 24 | e.message:findi("personal courier") | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L25) Master, Rinmark, resting, grabs, quick, feet · request • SummonItem Tin Box #12829 |
| event\_trade · 32 | Iksar Right Hand '=\\\|-' #12797 + Iksar Left Hand '=\\\|-' #12798 + Iksar Left Hand '=\\\|-' #12799 | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L33) \[troubles with an outlander\] · disciplines, outlander, troubles, crudley, removes • SummonItem Shackle of Rock #4193 • AddEXP 20000 • Faction Swift Tails #444 10 • Faction Legion of Cabilis #441 2 • GiveCash 0, 0, 1, 0 |
| event\_trade · 40 | Outlander's Head #12821 + Shackle of Stone #4192 + Shackle of Rock #4193 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L41) \[personal courier\] · Shackle, Copper, Emperor, Mistress, Niska, outlander, personal, courier, pleased, someone · trade, question • SummonItem Shackle of Copper #4194 • AddEXP 40000 • Faction Swift Tails #444 10 • Faction Legion of Cabilis #441 2 • GiveCash 0, 0, 15, 0 |
| event\_trade · 48 | Light Grey Tome #18466 + Kromdul Bracelet #22921 or Greyed Tome #18465 + Ring of the Construct #22920 | [L49 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L49) Cazic, Thule, dedication, smiles, hands, small • SummonItem Mark of Clarity #7881 • AddEXP 20000 • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · 55 | Rites of Exoneration #18272 + Filled Penance Bag #24770 | [L56 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L56) thinking, return, gives, takes, item · request • [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Niska.lua#L57) Lucky, Praise, Cazic, Thule, cazic-thule, chance, earned, second · gratitude • SummonItem Shackle of Dust #4190 • Faction Legion of Cabilis #441 2 • Faction Swift Tails #444 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00672

**Master Raska** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Raska.lua)

NPC candidates 106098

**Inputs** · hail / whiff / second shackle / shackle of stone / task of cleansing / gandan tailfist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Raska.lua#L7) Hmmph, Expect, Maybe, appear, master, whiff · question |
| event\_say · 8 | e.message:findi("whiff") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Raska.lua#L9) Inexperienced, striking, shackle, second, sound, whiff |
| event\_say · 10 | e.message:findi("second shackle") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Raska.lua#L11) Outlands, sabertooth, following, scorpion, skipping, yourself · request • SummonItem First Rite Pack #17026 |
| event\_say · 13 | e.message:findi("shackle of stone") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Raska.lua#L14) Interested, cleansing, shackles, perform, shackle, earned · gratitude, question |
| event\_say · 15 | e.message:findi("task of cleansing") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Raska.lua#L16) Iksar, traitorous, shackles, bandits, refused, shackle · request, directions, gratitude, trade |
| event\_say · 17 | e.message:findi("gandan tailfist") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Raska.lua#L18) Gandan, Tailfist, Court, Pain, Whistling, Fists, commander, worthless, powerful, search, flute |
| event\_trade · 24 | Full First Rite Pack #12427 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Raska.lua#L25) intensity, succeeded, increase, required, training · variable • SummonItem Shackle of Clay #4191 • AddEXP 5000 • Faction Swift Tails #444 10 • Faction Legion of Cabilis #441 2 • GiveCash 0, 0, 4, 0 |
| event\_trade · 32 | Shackle of Dust #4190 + Shackle of Clay #4191 + Iksar Bandit Mask #12428 + Iksar Bandit Mask #12428 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Raska.lua#L33) Mistress, Niska, supremely, elements, earning, shackle, earned · gratitude · variable • SummonItem Shackle of Stone #4192 • AddEXP 10000 • Faction Swift Tails #444 10 • Faction Legion of Cabilis #441 2 • GiveCash 0, 0, 3, 0 |
| event\_trade · 40 | Faded White Tome #18469 + Mechanical Iksar Tail #12822 | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Raska.lua#L41) Cazic, Thule, dedication, smiles, hands, small • SummonItem Mark of Clarity #7881 • AddEXP 20000 • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · 47 | Pure White Tome #18470 + Sealed Journal #22924 | [L48 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Raska.lua#L48) Cazic, Thule, dedication, smiles, hands, small • SummonItem Mark of Clarity #7881 • AddEXP 20000 • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · 54 | First Half of Torn Note #18232 + Second Half of Torn Note #18233 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Master_Raska.lua#L55) Gandan, Tailfist, better, found, quest, fare, luck • SummonItem Ancient Thin Flute #12429 • AddEXP 5000 • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00673

**Pagnar Vyng** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Pagnar_Vyng.lua)

Empty file. No dialogue inferred.

## I00705

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/player.lua)

Empty file. No dialogue inferred.

## I00674

**Prime Hierophant Vek** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Prime_Hierophant_Vek.lua)

NPC candidates 106104

**Inputs** · special potion / gray ice / pondfish spines / unique weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("special potion") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Prime_Hierophant_Vek.lua#L7) \[gray ice / pondfish spines\] · Making, First, 2, Hopeless, Willow, Moss, complicated, distillment, ingredients, collecting, extraction · request |
| event\_say · 8 | e.message:findi("gray ice") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Prime_Hierophant_Vek.lua#L9) Gray, Frontier, Mountains, alchemists, caustic, element, highest, nature |
| event\_say · 10 | e.message:findi("pondfish spines") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Prime_Hierophant_Vek.lua#L11) Lake, Ill, Omen, Due, mineral-rich, poison-based, developed, tributary, defenses · request |
| event\_say · 12 | e.message:findi("unique weapon") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Prime_Hierophant_Vek.lua#L13) Though, Iksar, unintelligent, imagination, contagions, disgusting, imaginable |
| event\_trade · 19 | Guild Summons #18206 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Prime_Hierophant_Vek.lua#L20) Scaled, Mystics, Ours, Through, Someday, Seek, Oxyn, petitioner, ancestors, knowledge, suffering, ancients · directions, greeting • SummonItem Iron Cudgel of the Petitioner #5140 • AddEXP 500 • Faction Scaled Mystics #445 100 • Faction Legion of Cabilis #441 25 |
| event\_trade · 26 | Illegible Note: Vambraces #14790 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Prime_Hierophant_Vek.lua#L27) \[unique weapon\] · Brothers, Legionnaire, sacrifice, sapphire, goblin, return, simple · request, question • SummonItem Hierophant's Knife #14784 |
| event\_trade · 29 | Hierophant's Knife #14784 + Diseased Tongue #14785 + Sapphire #10034 + Opal #10030 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Prime_Hierophant_Vek.lua#L30) reference, specimen, indeed, lovely, leave · gratitude, standing • SummonItem Vek's Reference: Vambraces #14786 |
| event\_trade · 32 | Illegible Note: Pauldron #14795 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Prime_Hierophant_Vek.lua#L33) \[special potion\] · Mystics, redemption, brothers, special, potion, brew · directions, question |
| event\_trade · 34 | Froglok Goo #14805 + Fire Emerald #10033 + Fire Emerald #10033 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Prime_Hierophant_Vek.lua#L35) Wonderful, Legionnaire, Remember, reference, suffering, creator, caused, work • SummonItem Vek's Reference: Pauldrons #14787 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00637

**Prime Patriarch Vuzx** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/%2523Prime_Patriarch_Vuzx.lua)

NPC candidates 106084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Tattered Note #18848 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/%2523Prime_Patriarch_Vuzx.lua#L10) Hierophants, Wear, Legion, Cabilis, Scaled, Spiritist, inspiring, obedience, recognize, harness, powers • SummonItem Dusty Green Tunic\* #13577 • AddEXP 100 • Faction Scaled Mystics #445 15 • Faction Legion of Cabilis #441 3 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00675

**Sarth Scarscale** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sarth_Scarscale.lua)

NPC candidates 106011

**Inputs** · hail / mantle of a crusader \| armor / bracers / greaves / mask / breastplate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sarth_Scarscale.lua#L7) \[mantle of a crusader\] · Sarth, Rile, worthiness, crusader, provided, hisses, loudly · gratitude, question |
| event\_say · 8 | e.message:findi("mantle of a crusader") or e.message:findi("armor") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sarth_Scarscale.lua#L9) \[armor / bracers / greaves / masks / breastplates\] · Father, Sirtha, breastplates, specialize, hatchling, address, bracers |
| event\_say · 10 | e.message:findi("bracers") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sarth_Scarscale.lua#L11) Bloodgills, broodling, sapphire, seconds, banded, bracer · request, question |
| event\_say · 12 | e.message:findi("greaves") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sarth_Scarscale.lua#L13) Zorash, Grachnist, themselves, excellent, merchants, attacked, deliver · request, question |
| event\_say · 14 | e.message:findi("mask") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sarth_Scarscale.lua#L15) Kill, Queen, encountered, annoyance, emerald, banded, beyond · request, hunt, question |
| event\_say · 16 | e.message:findi("breastplate") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sarth_Scarscale.lua#L17) Ahhhh, Fetch, Intact, breastplate, extremely, hatchling, scorpion, carcass · request, question |
| event\_trade · 24 | Bloodgill Scales #14824 + Banded Bracer #3061 + Sapphire #10034 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sarth_Scarscale.lua#L25) Cazic's, glorious, agreed, curses, done, flow · gratitude • SummonItem Dreadscale Bracer #4971 |
| event\_trade · 28 | Boots of Zorash #14829 + Grachnist's Head #14820 + Banded Leggings #3063 + Star Ruby #10032 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sarth_Scarscale.lua#L29) Cazic's, glorious, agreed, curses, done, flow · gratitude • SummonItem Dreadscale Greaves #4973 |
| event\_trade · 32 | Wings of the Drixie Queen #14827 + Banded Mask #3054 + Fire Emerald #10033 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sarth_Scarscale.lua#L33) Cazic's, glorious, agreed, curses, done, flow · gratitude • SummonItem Dreadscale Mask #4975 |
| event\_trade · 36 | Sarnak War Braid #12982 + Scorpion Chitin #14821 + Banded Mail #3056 + Ruby #10035 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sarth_Scarscale.lua#L37) Cazic's, glorious, agreed, curses, done, flow · gratitude • SummonItem Dreadscale Breastplate #4969 |
| event\_trade · 41 | matched | AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00676

**Shezlie Furscale** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Shezlie_Furscale.lua)

NPC candidates 106012

**Inputs** · hail / protect / armor / chest / hands / legs / head

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Shezlie_Furscale.lua#L7) \[protect\] · Injured, broodlings, structures, unstable, yourself, careful · warning · variable |
| event\_say · 8 | e.message:findi("protect") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Shezlie_Furscale.lua#L9) \[armor\] · Provided, unfortunate, components, protection, accidents, broodling |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Shezlie_Furscale.lua#L11) \[chest / hands / legs / head\] · Armor, protection, fashion, indeed, chest, hands |
| event\_say · 12 | e.message:findi("chest") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Shezlie_Furscale.lua#L13) breastplate, spectacles, watchman's, isolation, banded · request |
| event\_say · 14 | e.message:findi("hands") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Shezlie_Furscale.lua#L15) gauntlets, parchment, venomous, drawing, warlord |
| event\_say · 16 | e.message:findi("legs") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Shezlie_Furscale.lua#L17) recruitment, leggings, emerald, greaves, protect · request |
| event\_say · 18 | e.message:findi("head") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Shezlie_Furscale.lua#L19) Bargynn's, Digger, Sythrax, building, sapphire, helment, banded, plans · request |
| reward · - | — | SummonItem variable item\_id |
| reward · - | — | AddEXP exp |
| reward · - | — | Faction Scaled Mystics #445 10 |
| reward · - | — | Faction Legion of Cabilis #441 5 |
| reward · - | — | Faction Cabilis Residents #440 5 |
| event\_trade · 34 | Banded Mail #3056 + Star Ruby #10032 + Watchman's Spectacles #14777 + Nectar of Isolation #14778 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Shezlie_Furscale.lua#L35) breastplate · request • reward reward e, 4989, 2000 |
| event\_trade · 37 | Banded Gauntlets #3062 + Ruby #10035 + Venomous Parchment #14773 + Warlord Drawing Pen #14774 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Shezlie_Furscale.lua#L38) Hmmm, gauntlets, careful · warning, question • reward reward e, 4985, 1000 |
| event\_trade · 40 | Banded Leggings #3063 + Fire Emerald #10033 + Sarnak Recruitment Letter #14775 + Exiled Iksar Head #14776 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Shezlie_Furscale.lua#L41) Ahhh, protect, tables, threat, legs • reward reward e, 4987, 1000 |
| event\_trade · 43 | Banded Helm #3053 + Sapphire #10034 + Bargynn's Digger #14771 + Sythrax Building Plans #14772 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Shezlie_Furscale.lua#L44) helment, little, leave, door, down · request, standing • reward reward e, 4990, 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00677

**Sirtha Scarscale** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sirtha_Scarscale.lua)

NPC candidates 106010

**Inputs** · hail / Rile / armor / helm / boots / gauntlets / vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sirtha_Scarscale.lua#L7) \[Rile's\] · Sirtha, Sarth, Rile's, approaches, broodling, hatchling, children, intently · question |
| event\_say · 8 | e.message:findi("Rile") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sirtha_Scarscale.lua#L9) \[armor\] · Crusaders, Greenmist, Fail, crusader, provided, simple, smiths, worthy · standing |
| event\_say · 10 | e.message:findi("armor") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sirtha_Scarscale.lua#L11) \[helms / gauntlets / boots / vambraces\] · breastplate, broodmate, gauntlets, vambraces, bracers |
| event\_say · 12 | e.message:findi("helm") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sirtha_Scarscale.lua#L13) Iksar, Order, Knights, attacking, berserker, bidding, mockery, nothing · request |
| event\_say · 14 | e.message:findi("boots") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sirtha_Scarscale.lua#L15) Cactus, Begone, skeletal, emerald, working, banded, lethal · directions, standing, question |
| event\_say · 16 | e.message:findi("gauntlets") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sirtha_Scarscale.lua#L17) conducting, properties, befitting, currently, gauntlets |
| event\_say · 18 | e.message:findi("vambraces") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sirtha_Scarscale.lua#L19) Golra, creatures, sapphires, vambraces, ferocity, indicate · request |
| event\_trade · 26 | Sarnak Berserker Head #14822 + Sarnak Knight's Sword #14826 + Banded Helm #3053 + Ruby #10035 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sirtha_Scarscale.lua#L27) Cazic's, glorious, agreed, curses, done, flow · gratitude • SummonItem Dreadscale Helm #4968 |
| event\_trade · 30 | Cactus Quills #14828 + Skeletal Feet #14823 + Banded Boots #3064 + Fire Emerald #10033 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sirtha_Scarscale.lua#L31) Cazic's, glorious, agreed, curses, done, flow · gratitude • SummonItem Dreadscale Boots #4974 |
| event\_trade · 34 | Skeletal Hand #14825 + Banded Gauntlets #3062 + Star Ruby #10032 + Star Ruby #10032 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sirtha_Scarscale.lua#L35) Cazic's, glorious, agreed, curses, done, flow · gratitude • SummonItem Dreadscale Gauntlets #4972 |
| event\_trade · 38 | Golra Skin #14830 + Banded Sleeves #3060 + Sapphire #10034 + Sapphire #10034 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Sirtha_Scarscale.lua#L39) Cazic's, glorious, agreed, curses, done, flow · gratitude • SummonItem Dreadscale Vambraces #4970 |
| event\_trade · 43 | matched | AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00678

**Smithy Bashdyn** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Bashdyn.lua)

NPC candidates 106040

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Bashdyn.lua#L6) Shields, rebirth, talents, finest, friend, among · directions |

## I00679

**Smithy Krikt** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Krikt.lua)

NPC candidates 106112

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Krikt.lua#L6) Legion, Cabilis, crafting, smithing, warriors, weapons, assist · question |

## I00680

**Smithy Vyx** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Vyx.lua)

NPC candidates 106038

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Vyx.lua#L6) devastating, piercing, created, pierce, weapon |

## I00681

**Smithy Xzatik** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Xzatik.lua)

NPC candidates 106111

**Inputs** · Hail / what cabilis scale mail? / what imbued mail? / what skyiron targ shields?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Xzatik.lua#L6) \[work Skyiron / Skyiron Targ Shields / Cabilis Scale Mail\] · Skyiron, Ores, Feel, Legion, Targ, Shields, Cabilis, Scale, Mail, techniques, teaching, charged, examine, members · greeting · variable |
| event\_say · 7 | e.message:findi("what cabilis scale mail?") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Xzatik.lua#L8) \[imbued mail\] · Cabilis, Scale, Mail, Legion, Forge, East, Mold, Flask, Blood, Water, Coifs, Masks, Gorgets, Mantles · directions, conflict |
| event\_say · 9 | e.message:findi("what imbued mail?") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Xzatik.lua#L10) Imbued, Cabilis, Scale, Mail, Temper, Blood, Water, Speak, exceptions, available, obtaining, powerful, standard · conflict |
| event\_say · 11 | e.message:findi("what skyiron targ shields?") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Xzatik.lua#L12) Skyiron, Targ, Shields, Legion, Cabilis, Forge, Shield, Mold, Folded, Sheet, Forging, Hammer, Scale, Temper |

## I00682

**Smithy Ygen** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Ygen.lua)

NPC candidates 106042

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Smithy_Ygen.lua#L6) Kunark, purchase, survive, finest, forged, metals · directions |

## I00683

**Soulbinder Shakar** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Soulbinder_Shakar.lua)

NPC candidates 106117

See the source for control flow or shared behavior.

## I00684

**Squire Gristle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Squire_Gristle.lua)

NPC candidates 106082

**Inputs** · hail / yes / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Squire_Gristle.lua#L7) Broodling, displayed, display, reflect, always, brings · gratitude, greeting, question |
| event\_say · 8 | e.message:findi("yes") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Squire_Gristle.lua#L9) Continue, Greenmist, Cazic, Thule, Victory, cazic-thule, beneath, enemies, blades, fall |
| event\_say · 10 | e.message:findi("no") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Squire_Gristle.lua#L11) Toilmaster, Read, incompetence, immediately, impossible, broodling, overcome · request, directions • SummonItem Ragged Book #18271 |
| event\_trade · 18 | Rites of Exoneration #18272 + Filled Penance Bag #24770 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Squire_Gristle.lua#L19) thinking, return, gives, takes, item · request • [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Squire_Gristle.lua#L20) Lucky, Praise, Cazic, Thule, cazic-thule, chance, earned, second · gratitude • SummonItem Pawn's Khukri #5120 • Faction Cabilis Residents #440 2 • Faction Legion of Cabilis #441 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00706

**the Court Chronicler** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/the_Court_Chronicler.lua)

NPC candidates 106093

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/the_Court_Chronicler.lua#L6) interest, history, tomes · greeting, question · variable |

## I00685

**The Toilmaster** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/The_Toilmaster.lua)

NPC candidates 106066

**Inputs** · hail / hammer of exoneration / bag / granite pebbles

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/The_Toilmaster.lua#L7) granite, bother, slaves, unless, chain · standing |
| event\_say · 8 | e.message:findi("hammer of exoneration") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/The_Toilmaster.lua#L9) Don't, Let's, impression, massive, rubbish, hammer, handle • SummonItem Hammer of Exoneration #24767 |
| event\_say · 11 | e.message:findi("bag") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/The_Toilmaster.lua#L12) distance, shoulder, looking, returns, dusty • SummonItem Penance Bag #17091 |
| event\_say · 14 | e.message:findi("granite pebbles") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/The_Toilmaster.lua#L15) Looking, Swifttail, shackles, caste's, froglok, granite, nothing · request, question |
| event\_trade · 21 | Busted Froglok Slave Shackles #12660 + Busted Froglok Slave Shackles #12660 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/The_Toilmaster.lua#L22) escaped, froglok, granite, pebbles, slaves • SummonItem Pile of Granite Pebbles #12689 • Faction Legion of Cabilis #441 2 • Faction Cabilis Residents #440 2 • Faction Scaled Mystics #445 2 • Faction Crusaders of Greenmist #442 2 • Faction Swift Tails #444 2 • AddEXP 350 |
| event\_trade · 31 | Ragged Book #18271 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/The_Toilmaster.lua#L32) Broodling, Froglok, Slaves, Brood, Cazic, Thule, Read, cazic-thule, destroying, questions, situation, crushing · request • SummonItem Rites of Exoneration #18272 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00686

**Trooper Azalin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Azalin.lua)

NPC candidates 106067

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Azalin.lua#L6) Cabilis, Kloks, adventuring, provisions, center · directions |

## I00687

**Trooper Begzei** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Begzei.lua)

NPC candidates 106068

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Begzei.lua#L6) Cabilis, New, Sebilis, Someday, Emperor, Vekin, Until, capital, resides, dragon, retake, within |

## I00688

**Trooper Byzin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Byzin.lua)

NPC candidates 106075

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Byzin.lua#L6) conversation, duties, leave · standing |

## I00689

**Trooper Feglesh** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Feglesh.lua)

NPC candidates 106070

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Feglesh.lua#L6) Cabilis, sweets, chefs, fancy, offer, seek · directions |

## I00690

**Trooper Fryp** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Fryp.lua)

NPC candidates 106062

**Inputs** · hail / sign the restraining order \| sign this restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Fryp.lua#L7) Unfortunately, barracudas, catfish, citizen, fishing, lately · greeting, question |
| event\_say · 8 | e.message:findi("sign the restraining order") or e.message:findi("sign this restraining order") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Fryp.lua#L9) Alas, Long, Heh, Can't, Hand, afternoons, authority, evenings, mornings, learned · request |
| event\_trade · 15 | Legion Order #18241 + Quill #13051 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Fryp.lua#L16) writing, fancy, hands, least, order • SummonItem Legion Order #18242 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00691

**Trooper Ishlin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Ishlin.lua)

NPC candidates 106073

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Ishlin.lua#L6) Kloks, Haggle, Baron's, Cabilis, merchandise, available, finest, heavy, house · trade |

## I00692

**Trooper Keplar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Keplar.lua)

NPC candidates 106074

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Keplar.lua#L6) Trooper, Keplar, Fortress, Talishan, summoned, rebirth, within, grand · question |

## I00693

**Trooper Nagraz** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Nagraz.lua)

NPC candidates 106063

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Nagraz.lua#L6) Cabilis, Capital, Iksar, Empire, wretched, enslave, welcome, entire, wurms · request, greeting |

## I00694

**Trooper Nishnish** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Nishnish.lua)

NPC candidates 106072

**Inputs** · hail / sign the restraining order \| sign this restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Nishnish.lua#L7) barracudas, broodlings, waterways, swimming, citizen · greeting |
| event\_say · 8 | e.message:findi("sign the restraining order") or e.message:findi("sign this restraining order") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Nishnish.lua#L9) Nay, Hand, barracuda, messenger, complete, gathers, legion · request, question |
| event\_trade · 15 | Legion Order #18244 + Barracuda Tooth #12465 + Barracuda Tooth #12465 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Nishnish.lua#L16) barracuda, attaches, becoming, necklace, slipping · request • SummonItem Legion Order #18245 • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 5 • Faction Scaled Mystics #445 5 • Faction Crusaders of Greenmist #442 5 • Faction Swift Tails #444 5 • AddEXP 800 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00695

**Trooper Rofylin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Rofylin.lua)

NPC candidates 106071

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Rofylin.lua#L6) Emerald, Jungle, Torsis, Army, expeditionary, searched, succeed, armory, number · directions |

## I00696

**Trooper Shestar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Shestar.lua)

NPC candidates 106069

**Inputs** · hail / shestar scaled coif

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Shestar.lua#L7) \[Shestar scaled coif\] · Shestar, Alas, blacksmith, smithing, rebirth, warrior, father |
| event\_say · 8 | e.message:findi("shestar scaled coif") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Shestar.lua#L9) Shestar, Scaled, Coif, fashion, require, create, father, scales · request, trade |
| event\_trade · 15 | Loose Scale #12466 + Loose Scale #12466 + Loose Scale #12466 + gold 5 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Trooper_Shestar.lua#L16) Scaled, Wolf, Scales, Unfinished, Coif, additional, blacksmith, complete, finished, possibly · directions • SummonItem Shestar's Unfinished Coif #12468 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00697

**War Baron Eator** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Baron_Eator.lua)

NPC candidates 106080

**Inputs** · hail / memory of sebilis / brave trooper of the empire

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Baron_Eator.lua#L7) snorts, anger, cheek, lands, mucus • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Baron_Eator.lua#L8) Troopers, War, Baron, Cabilis, intruder, recruits, chamber, ordered, thought · standing, conflict |
| event\_say · 9 | e.message:findi("memory of sebilis") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Baron_Eator.lua#L10) Phlegm, dribbles, thinks, takes, lips, step • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Baron_Eator.lua#L11) Memory, Sebilis, Kept, Taken, Forsaken, excellent, footman's, chambers, croakin', personal · request, directions |
| event\_say · 12 | e.message:findi("brave trooper of the empire") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Baron_Eator.lua#L13) \[trooper reporting for duty\] · Word, Report, Warlord, recommendations, legionnaire, garrisons, reporting, spreading · question |
| event\_trade · 19 | Dark Grey Tome #18464 + Sarnak Hide #22919 or Light Black Tome #18463 + Chokidai Scale #22918 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Baron_Eator.lua#L20) Cazic, Thule, dedication, smiles, hands, small • SummonItem Mark of Clarity #7881 • AddEXP 20000 • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · 26 | Emerald #12899 + Sapphire #12898 + Ruby #12896 + Footman's Pike #5132 | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Baron_Eator.lua#L27) phlegm, gulps, down • [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Baron_Eator.lua#L28) \[brave trooper of the empire\] · Boneripper, returned, footman, soldier, trooper, become · request • [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Baron_Eator.lua#L29) \[Footman Moglok\] · Drill, Master, Kyg, Footman, Moglok, needs, task · directions, question • SummonItem Soldier Head Plans #12476 • Faction Cabilis Residents #440 2 • Faction Legion of Cabilis #441 2 • Faction Scaled Mystics #445 2 • Faction Swift Tails #444 2 • Faction Crusaders of Greenmist #442 2 • AddEXP 800 |
| event\_trade · 38 | Legionnaire Recommendation #18073 + Legionnaire Recommendation #18072 + Legionnaire Recommendation #18074 + Trooper's Pike #5134 | [L39 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Baron_Eator.lua#L39) another, polearm, crown, hands, plans · standing • [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Baron_Eator.lua#L40) \[true warrior of the legion\] · Legionnaire, warrior, legion, weapon, wield, done · variable • SummonItem Legionnaire Crown Plans #12478 • Faction Cabilis Residents #440 2 • Faction Legion of Cabilis #441 2 • Faction Scaled Mystics #445 2 • Faction Swift Tails #444 2 • Faction Crusaders of Greenmist #442 2 • AddEXP 4000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00698

**War Historian Kobl** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Historian_Kobl.lua)

NPC candidates 106037

**Inputs** · Hail / unique writing materials / blood ink / illweed parchment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Historian_Kobl.lua#L8) \[unique writing materials\] · importance, knowledge, materials, warriors, seeking · question |
| event\_say · 9 | e.message:findi("unique writing materials") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Historian_Kobl.lua#L10) \[blood ink / illweed parchment\] · Always, Cabilis, important, parchment, talented, illweed, assist · conflict, question |
| event\_say · 11 | e.message:findi("blood ink") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Historian_Kobl.lua#L12) Tower, Death, disintegrate, carnivorous, ingredients, mosquitoes, creatures · request, directions, conflict |
| event\_say · 13 | e.message:findi("illweed parchment") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Historian_Kobl.lua#L14) Lake, Ill, Omen, parchment, fishing, illweed, perform, obtain · request, directions |
| event\_trade · 20 | Illweed #12389 + Illweed #12389 + Illweed #12389 + Illweed #12389 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/War_Historian_Kobl.lua#L21) Iksar, parchment, preserve, writings, illweed, empire • SummonItem Illweed Parchment #12385 • Faction Cabilis Residents #440 2 • Faction Crusaders of Greenmist #442 2 • Faction Legion of Cabilis #441 2 • Faction Scaled Mystics #445 2 • Faction Swift Tails #444 2 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00699

**Weaponsmith Grugl** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Weaponsmith_Grugl.lua)

NPC candidates 106039

**Inputs** · hail / footmans pike \| footman pike \| footman's pike / soldier pike / trooper pike / legionnaire mancatcher

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Weaponsmith_Grugl.lua#L8) Nah, equipment, practice, bashing, forging, testing · question |
| event\_say · 9 | e.message:findi("footmans pike") or e.message:findi("footman pike") or e.message:findi("footman's pike") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Weaponsmith_Grugl.lua#L10) petrified, requires, footman, forging, geozite |
| event\_say · 11 | e.message:findi("soldier pike") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Weaponsmith_Grugl.lua#L12) frontier, requires, forging, geozite, mention · trade |
| event\_say · 13 | e.message:findi("trooper pike") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Weaponsmith_Grugl.lua#L14) meteorite, requires, forging, geozite, radiant |
| event\_say · 15 | e.message:findi("legionnaire mancatcher") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Weaponsmith_Grugl.lua#L16) legionnaire, blacksmith, mancatcher, geozite, peridot |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00700

**Zauz Malgorne** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua)

NPC candidates 106303

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zauz_Malgorne.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00701

**Zazlan Furscale** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zazlan_Furscale.lua)

NPC candidates 106013

**Inputs** · hail / work / arts of creation / boots / bracers / cloak / vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zazlan_Furscale.lua#L8) \[work\] · youngling, seeking, wisdom, work · greeting, question |
| event\_say · 9 | e.message:findi("work") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zazlan_Furscale.lua#L10) \[arts of creation\] · Excellent, creation, watching, acquire, mystic, wisdom |
| event\_say · 11 | e.message:findi("arts of creation") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zazlan_Furscale.lua#L12) \[boots / bracers / cloak / vambraces\] · You'll, materials, vambraces, creation, bracers, create · request |
| event\_say · 13 | e.message:findi("boots") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zazlan_Furscale.lua#L14) components, emerald, banded, caller, spirit · request |
| event\_say · 15 | e.message:findi("bracers") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zazlan_Furscale.lua#L16) adhesive, coercion, implant, banded, bracer · request |
| event\_say · 17 | e.message:findi("cloak") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zazlan_Furscale.lua#L18) components, charbone, together, getting, banded · request |
| event\_say · 19 | e.message:findi("vambraces") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zazlan_Furscale.lua#L20) coverings, frenzied, sapphire, froglok, sleeves · request, question |
| reward · - | — | SummonItem variable item\_id |
| reward · - | — | AddEXP 1000 |
| reward · - | — | Faction Scaled Mystics #445 10 |
| reward · - | — | Faction Legion of Cabilis #441 5 |
| reward · - | — | Faction Cabilis Residents #440 5 |
| event\_trade · 35 | Banded Boots #3064 + Fire Emerald #10033 + Spirit Caller Beads #14767 + Rhino Hoof #14768 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zazlan_Furscale.lua#L36) Excellent, actually, anything, didn't, boots, learn · request • reward reward e, 4984 |
| event\_trade · 38 | Banded Bracer #3061 + Ruby #10035 + Coercion Implant #14769 + Gooey Adhesive #14770 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zazlan_Furscale.lua#L39) What's, Strive, perfection, craftsman, example, skilled, bracer · question • reward reward e, 4988 |
| event\_trade · 41 | Banded Cloak #3058 + Star Ruby #10032 + Forest Giant Hammer #14765 + Worn Charbone #14766 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zazlan_Furscale.lua#L42) brought, finally, fitting, novice, cloak • reward reward e, 4991 |
| event\_trade · 44 | Banded Sleeves #3060 + Sapphire #10034 + Frenzied Gnawer Tail #14763 + Froglok Treated Planks #14764 | reward reward e, 4986 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00702

**Zreezas** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zreezas.lua)

NPC candidates 106119

**Inputs** · hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zreezas.lua#L9) \[willing to help\] · Sorry, Patriarchs, Unless, overthrowing, planning, traitor, willing, trying |
| event\_say · 10 | e.message:findi("help") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zreezas.lua#L11) Clues, City, Mist, Kaesora, investigation, individuals, information, searching, spiritual · request |
| event\_trade · 17 | Hidden Plans #48062 + Hidden Plans #48063 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zreezas.lua#L18) work · variable • [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zreezas.lua#L19) together, studies, moment, pieces, plans • [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabeast/Zreezas.lua#L20) Seek, Ixthal, conducted, thickens, attacks, believe, rumored · directions • SummonItem Lativ's Plans #48064 • AddEXP 15000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

