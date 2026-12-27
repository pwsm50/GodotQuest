# Erudin · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a diseased shark](#i01639) · [Alimaja Shanthun](#i01602) · [Artisan Gorion Telld-Mare](#i01603) · [Beth Breadmaker](#i01604) · [Breya Nostulia](#i01605) · [Brianna Falsruinay](#i01606) · [Camin](#i01607) · [Cipse Tospyr](#i01608) · [Collier](#i01609) · [Depnar Bulrious](#i01610) · [Dleria Mausrel](#i01611) · [Gans Paust](#i01612) · [Geoard Bluehawk](#i01613) · [Golden Maiden](#i01601) · [Helia BlueHawk](#i01614) · [Illithi Nollith](#i01615) · [Jordin Sretin](#i01598) · [Jras Solsier](#i01616) · [Kordian Keshalian](#i01617) · [Laoni Reista](#i01618) · [Leraena Shelyrak](#i01619) · [Lumi Stergnon](#i01620) · [Nolusia Finharn](#i01621) · [Orwin Flintmaker](#i01622) · [Phloatin Highbrow](#i01623) · [player](#i01640) · [Raine Beteria](#i01624) · [Rarnan Lapice](#i01625) · [Reklon Gnallen](#i01626) · [Senina Jolik](#i01599) · [Sinnkin Highbrow](#i01627) · [Sornita Eltern](#i01628) · [Soulbinder Altira Mamar](#i01629) · [Stofo Olan](#i01630) · [Tiam Khonsir](#i01631) · [Ticar Lorestring](#i01632) · [Tol Nicelot](#i01633) · [Tomekeeper Danl](#i01634) · [Translocator Eniela](#i01600) · [Valani Gadriek](#i01635) · [Vynon Estaliun](#i01636) · [Weligon Steelherder](#i01637) · [Weltria Ostriss](#i01638)

## I01639

**a diseased shark** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/a_diseased_shark.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 9 | math.random(1, 2) == 1 | spawn2 a\_young\_shark · 24110, 15, 0, NPC.X + xoff, NPC.Y + yoff, NPC.Z, NPC.Heading |
| event\_death\_complete · 11 | otherwise | spawn2 a\_young\_shark · 24110, 15, 0, NPC.X - xoff, NPC.Y - yoff, NPC.Z, NPC.Heading |

## I01602

**Alimaja Shanthun** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Alimaja_Shanthun.lua)

Empty file. No dialogue inferred.

## I01603

**Artisan Gorion Telld-Mare** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Artisan_Gorion_Telld-Mare.lua)

**Inputs** · hail / inscriptions / designs / book / patterns

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Artisan_Gorion_Telld-Mare.lua#L11) \[inscriptions\] · Artisan, Gorion, Telld, inscriptions, blocking, excuse, trying, light · greeting · variable |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("inscriptions") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Artisan_Gorion_Telld-Mare.lua#L13) \[designs\] · Artisan, Gorion, Telld, Hole, Erudite, Erudites, inscriptions, methodology, ancestors, forgotten, anything |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("designs") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Artisan_Gorion_Telld-Mare.lua#L15) \[book / patterns\] · Artisan, Gorion, Telld, ingredients, additional, ancestral, difficult, necessary · request, question |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("book") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Artisan_Gorion_Telld-Mare.lua#L17) Artisan, Gorion, Telld, Warrens, wakizashi, wristband, finished, preserve, bathide · request |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("patterns") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Artisan_Gorion_Telld-Mare.lua#L19) Artisan, Gorion, Telld, inscriptions, impressions, information, inspiration, impression · request, directions, gratitude, question |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Artisan_Gorion_Telld-Mare.lua#L23) Artisan, Gorion, Telld, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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

## I01604

**Beth Breadmaker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Beth_Breadmaker.lua)

NPC candidates 24059

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Beth_Breadmaker.lua#L3) You'll, stocked, fully, goods, happy, usual · greeting · variable |
| event\_trade · 13 | Full Muffin Crate #1839 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Beth_Breadmaker.lua#L14) business, sometime, exactly, looking, trouble · trade, standing • GiveCash 0, 0, 0, 1 • Faction Merchants of Erudin #289 2 • Faction High Council of Erudin #266 1 • Faction High Guard of Erudin #267 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01605

**Breya Nostulia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Breya_Nostulia.lua)

NPC candidates 24055

**Inputs** · hail / tiam sent me / instrument / other item

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Breya_Nostulia.lua#L8) Breya, Nostulia, Odus, meditation, distance, greeting, mainland, tropical |
| event\_say · 9 | e.message:findi("tiam sent me") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Breya_Nostulia.lua#L10) Seems, While, eradicating, instruments, completely, primitive, ability · hunt, directions |
| event\_say · 11 | e.message:findi("instrument") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Breya_Nostulia.lua#L12) importance, materials, medicine, allowed, greater · directions |
| event\_say · 13 | e.message:findi("other item") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Breya_Nostulia.lua#L14) intelligence, diviner's, diagnose, medicine, rewarded · request |
| event\_trade · 21 | Kobold Shaman's Pouch #17056 + Diviner's Bowl #1766 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Breya_Nostulia.lua#L22) Leggings, Midnight, Sea, Wear, Ocean, Lord, Gans, interested, victorious, brother, feeling, further · request, gratitude · variable • SummonItem Midnight Sea Mail Leggings #1762 • Faction Deepwater Knights #242 2 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -2 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01606

**Brianna Falsruinay** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Brianna_Falsruinay.lua)

NPC candidates 24095

**Inputs** · hail / travel to qeynos \| travel qeynos \| medal / still willing to help \| parchment \| note / elisi

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10>11 | e.message:findi("hail") → stage == "complete" | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Brianna_Falsruinay.lua#L12) Elisi's, explaining, journey, became · directions, gratitude |
| event\_say · 10>13 | e.message:findi("hail") → stage == "medal" | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Brianna_Falsruinay.lua#L14) \[travel to Qeynos\] · Qeynos, replace, travel, medal, lost · directions |
| event\_say · 10>15 | e.message:findi("hail") → stage == "parchment" or stage == "note" | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Brianna_Falsruinay.lua#L16) \[still willing to help\] · Jalorin, concealing, establish, someone, willing |
| event\_say · 10>17 | e.message:findi("hail") → stage == "challenge" | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Brianna_Falsruinay.lua#L18) \[Elisi\] · Ask, Jalorin, Elisi, return, proof · request, directions |
| event\_say · 10>19 | e.message:findi("hail") → otherwise | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Brianna_Falsruinay.lua#L20) \[Elisi\] · Elisi, South, Qeynos, happened, returned, courier · directions, question |
| event\_say · 22>23 | (e.message:findi("travel to qeynos") or e.message:findi("travel qeynos")) and (stage == nil or stage == "medal") → player.Level \< 25 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Brianna_Falsruinay.lua#L24) 25, investigation, dangerous, reached, return, level · request |
| event\_say · 22>25 | (e.message:findi("travel to qeynos") or e.message:findi("travel qeynos")) and (stage == nil or stage == "medal") → not player:HasItem(21971) | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Brianna_Falsruinay.lua#L26) Jalorin, Tar, Visgur, Order, Three, South, Qeynos, tar-visgur, medal · request, directions • SummonItem Tarnished Erudin Medal #21971 • set\_global state\_key, "medal", 5, "F" |
| event\_say · 30>31 | e.message:findi("still willing to help") and (stage == "parchment" or stage == "note") → not player:HasItem(21969) | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Brianna_Falsruinay.lua#L32) Jalorin, Elisi, happened, explain, refuses, note · request • SummonItem Note From Brianna #21969 • set\_global state\_key, "note", 5, "F" |
| event\_say · 36 | e.message:findi("elisi") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Brianna_Falsruinay.lua#L37) \[travel to Qeynos\] · Elisi, Order, Three, Qeynos, Jalorin, research, between, carries, travel, visit · directions, question |
| event\_trade · 43 | stage == "letter" and Scribbled Parchment #21699 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Brianna_Falsruinay.lua#L44) \[still willing to help\] · Elisi's, Jalorin, handwriting, telling, willing, isn't, knows · question • set\_global state\_key, "parchment", 5, "F" |
| event\_trade · 46 | stage == "challenge" and Faded Map of the Sea #21970 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Brianna_Falsruinay.lua#L47) Elisi, couriers, council, ambush, brooch, follow · request, gratitude • SummonItem Runed Brooch of Erudin #61001 • AddEXP 12000 • set\_global state\_key, "complete", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01607

**Camin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Camin.lua)

NPC candidates 24004

**Inputs** · hail / What are you searching for

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Camin.lua#L4) standing |
| event\_say · 5 | e.message:findi("What are you searching for") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Camin.lua#L7) researched, knowledge, acquired, cheaply, finance |
| event\_trade · 15 | Note to Camin #18088 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Camin.lua#L16) Solomen, knowledge, wealth, hear · question • AddEXP 500 |
| event\_trade · 19 | Ro's Breath #14330 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Camin.lua#L20) Camin, Arantir, Karondor, Maybe, Arantir's, interesting, location, person, clue, i've · request • SummonItem Ro's Breath #14331 • Faction Truespirit #404 10 • AddEXP 10000 • delete\_global "wizepic" |
| event\_trade · 26 | platinum 1000 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Camin.lua#L27) Solusek, Arantir, Karondor, Anyway, exceptional, willingness, considered, specialize, assuredly · request, directions • Faction Truespirit #404 10 • AddEXP 500 • delete\_global "wizepicA" • set\_global "wizepic", "1", 0, "D30" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01608

**Cipse Tospyr** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Cipse_Tospyr.lua)

NPC candidates 24046

**Inputs** · hail / bind wounds / cure disease / cure poison

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Cipse_Tospyr.lua#L3) \[bind wounds / cure disease / cure poison\] · Temple, Divine, Light, Quellious, resident, disease, require, welcome, healer · greeting · variable |
| event\_say · 4 | e.message:findi("bind wounds") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Cipse_Tospyr.lua#L5) Temple, Divine, Light, requires, perform, pleased, service, tribute · trade |
| event\_say · 6 | e.message:findi("cure disease") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Cipse_Tospyr.lua#L7) donation, nothing, offered, malady, memory · trade |
| event\_say · 8 | e.message:findi("cure poison") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Cipse_Tospyr.lua#L9) tribute, three, toxin, body, cast · trade |
| event\_trade · 16 | gold 4 | CastSpell 12, player.ID |
| event\_trade · 18 | gold 3 | CastSpell 203, player.ID |
| event\_trade · 20 | gold 2 | CastSpell 213, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01609

**Collier** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Collier.lua)

NPC candidates 24102

**Inputs** · hail / proposition / special weapon treatment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | SetAppearance 0 |
| event\_say · - | — | set\_timer "Sit", 30 \* 1000 |
| event\_say · 8 | player:GetFaction(NPC) \>= 7 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Collier.lua#L9) feast, worms, best |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Collier.lua#L11) \[proposition\] · proposition, business, peoples, walking, seeing · question |
| event\_say · 12>13 | otherwise → plevel \<= 19 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Collier.lua#L14) inexperienced, endeavors, assist |
| event\_say · 12>15>16 | otherwise → otherwise → e.message:findi("proposition") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Collier.lua#L17) Norrath, necromancer, employment, alchemist, spikefish, treatment · request, gratitude, conflict |
| event\_say · 12>15>18 | otherwise → otherwise → e.message:findi("special weapon treatment") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Collier.lua#L19) Bloodclaw, Stiletto, legendary, reproduce, treatment, uncovered, employer |
| event\_trade · 28 | Venomous Spikefish Poison Sac #31828 + Necromancer Blood #22570 + Ancient Venom Sack #6949 + Ancient Snake Fang #6950 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Collier.lua#L29) Use, Choose, carefully, preferred, substance, treatment, promised • QuestReward Thick Caustic Liquid #22571 · exp 500 • Faction Circle of Unseen Hands #223 2 • Faction Merchants of Qeynos #291 -1 • Faction Corrupt Qeynos Guards #230 1 • Faction Guards of Qeynos #262 -1 • Faction Kane Bayle #273 1 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 48 | player:IsClient() | SetAppearance 0 |
| event\_exit · 55 | player:IsClient() | SetAppearance 1 |
| event\_timer · 61 | NPC:IsEngaged() | SetAppearance 0 |
| event\_timer · 63 | otherwise | SetAppearance 1 |

## I01610

**Depnar Bulrious** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Depnar_Bulrious.lua)

NPC candidates 24064

**Inputs** · hail / joined

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | player:HasItem(18726) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Depnar_Bulrious.lua#L12) Erudite, Depnar, Bulrious, Guild, Master, Read, Truth, important, inventory, training, looking, recruit · greeting, question |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Depnar_Bulrious.lua#L18) \[joined\] · Peacekeepers, paladins, harmony, visitor, joined, master · greeting, question · variable |
| event\_say · 19 | e.message:findi("joined") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Depnar_Bulrious.lua#L20) Peacekeepers, Quellious, promote, speak, words, part |
| event\_trade · 27 | Tattered Note #18726 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Depnar_Bulrious.lua#L28) Temple, Divine, Light, Master, Bulrious, Quellious, welcome, spread, guild, study, tunic · greeting • SummonItem Faded Silver Tunic\* #13546 • Faction Peace Keepers #298 100 • Faction High Council of Erudin #266 25 • Faction Heretics #265 -25 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01611

**Dleria Mausrel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Dleria_Mausrel.lua)

NPC candidates 24050

**Inputs** · Hail / new priest / protect the depth / convert fishermen in qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Dleria_Mausrel.lua#L7) \[new priest\] · Deepwater, Temple, Prexus, presence, smiling, appear, priest, within · greeting |
| event\_say · 8 | e.message:findi("new priest") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Dleria_Mausrel.lua#L9) \[convert fishermen in Qeynos / protect the depths\] · Qeynos, requesting, fishermen, suspected, training, convert |
| event\_say · 10 | e.message:findi("protect the depth") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Dleria_Mausrel.lua#L11) Erud's, Crossing, Destroy, Ocean, Lord, Fill, Prexus, inhabiting, combine, rotting, zombies, depths · request, hunt, directions • SummonItem Empty Bag #17939 |
| event\_say · 13 | e.message:findi("convert fishermen in qeynos") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Dleria_Mausrel.lua#L14) Qeynos, Ask, Prexus, blessing, rewarded, convert, journey, willing · request, directions, question |
| event\_trade · 21 | Snapped Pole #13922 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Dleria_Mausrel.lua#L22) Soon, Ocean, Lord, continue, training, yourself, distant, sitting · gratitude • SummonItem pool Raw-hide Sleeves #2144 \| Raw-hide Gloves #2146 \| Raw-hide Leggings #2147 \| Backpack #17005 • Faction Deepwater Knights #242 10 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • AddEXP 100 • GiveCash 0, 0, 5, 0 |
| event\_trade · 30 | Bag of Zombie Flesh #13880 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Dleria_Mausrel.lua#L31) Peeuww, Prexus, Soon, certainly, advance, dangers, greater, lurking · gratitude • SummonItem pool Backpack #17005 \| Belt Pouch #17002 \| Raw-hide Sleeves #2144 \| Spell: Divine Aura #15207 \| Spell: Flash of Light #15201 \| Spell: Lull #15208 \| Spell: Spook the Dead #15209 • Faction Deepwater Knights #242 10 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • AddEXP 100 • GiveCash 0, 12, 4, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01612

**Gans Paust** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Gans_Paust.lua)

NPC candidates 24063

**Inputs** · hail / your brother / check on him

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18724) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Gans_Paust.lua#L11) Erudite, Gans, Paust, Guild, Master, Deepwater, Knights, Read, commanding, inventory, bearings, startled, training |
| event\_say · 16 | e.message:findi("hail") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Gans_Paust.lua#L17) Prexus, fishermen, hurriedly, plentiful, religious, blessing · question |
| event\_say · 18 | e.message:findi("your brother") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Gans_Paust.lua#L19) \[check on him\] · Breya, wellbeing, progress, brother, someone, assume · directions, question |
| event\_say · 20 | e.message:findi("check on him") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Gans_Paust.lua#L21) Erud's, Crossing, Yelesom, Deepwater, Knight, knowledgeable, geologists, happened, people's, fitting · request, gratitude · variable • SummonItem Gans's note to Yelesom #18173 |
| event\_trade · 29 | Tattered Note #18724 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Gans_Paust.lua#L30) You'll, Deepwater, Knights, addition, welcome, friend, guild, tunic · greeting • SummonItem Old Blue Tunic\* #13544 • Faction Deepwater Knights #242 100 • Faction High Council of Erudin #266 15 • Faction Heretics #265 -15 • AddEXP 20 |
| event\_trade · 37 | Yelesom's Reports #1771 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Gans_Paust.lua#L38) Excellent, checking, brother, glad, hear · gratitude • SummonItem Midnight Sea Mail Sleeves #1763 • Faction Deepwater Knights #242 25 • Faction High Council of Erudin #266 3 • Faction Heretics #265 -3 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01613

**Geoard Bluehawk** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Geoard_Bluehawk.lua)

NPC candidates 24068

**Inputs** · hail / about a Erud's Tonic / have some Erud's Tonic / Vasty Deep Water

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Geoard_Bluehawk.lua#L3) adventurer, battling, yourself, beasts, months · greeting |
| event\_say · 4 | e.message:findi("about a Erud's Tonic") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Geoard_Bluehawk.lua#L5) Long, Erud, Kaladim, Erud's, Tonic, Unfortunately, Vasty, Deep, Erudites, non-erudites, adventuring, diminished, indulgence, awareness |
| event\_say · 6 | e.message:findi("have some Erud's Tonic") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Geoard_Bluehawk.lua#L7) Erud's, Tonic, prohibited, provision, travelers, sale • signal Phloatin\_Highbrow · 24039, 50 |
| event\_say · 9 | e.message:findi("Vasty Deep Water") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Geoard_Bluehawk.lua#L10) Vasty, Deep, Odus, Norrath, High, Council, converted, outsiders, contains, located, magical |

## I01601

**Golden Maiden** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/24301.lua)

NPC candidates 24301

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 40, x + 40, y - 40, y + 40 |

## I01614

**Helia BlueHawk** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Helia_BlueHawk.lua)

NPC candidates 24067

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Helia_BlueHawk.lua#L3) Qeynos, adventurer, thirsty, boat, ride · greeting |
| event\_signal · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Helia_BlueHawk.lua#L8) Pipe, Phloatin, Treat, clientele, respect, down |

## I01615

**Illithi Nollith** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Illithi_Nollith.lua)

NPC candidates 24036

**Inputs** · hail / testament of vanear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Illithi_Nollith.lua#L3) Shhhh, Library, Erudin, patrons, respect, welcome, softly, speak · greeting · variable |
| event\_say · 4 | e.message:findi("testament of vanear") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Illithi_Nollith.lua#L5) Testament, Vanear, Moodoro, Erudite, Tol, Nicelot, executed, upstairs, believe, checked, forever · question |

## I01598

**Jordin Sretin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/%2523Jordin_Sretin.lua)

Empty file. No dialogue inferred.

## I01616

**Jras Solsier** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Jras_Solsier.lua)

NPC candidates 24043

**Inputs** · hail / protect the peace / catch the poachers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Jras_Solsier.lua#L6) \[protect the peace\] · Temple, Divine, Light, Peacekeepers, Quellious, followers, paladin, protect, showing, welcome · greeting |
| event\_say · 7 | e.message:findi("protect the peace") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Jras_Solsier.lua#L8) \[catch the poachers\] · Toxxulia, Forest, disturbance, turbulence, creatures, skeptical, decision · question |
| event\_say · 9 | e.message:findi("catch the poachers") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Jras_Solsier.lua#L10) Toxxulia, Forest, Odus, tranquility, outsiders, balanced, infidels, poachers · request, directions |
| event\_trade · 17 | Poacher's Head #13825 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Jras_Solsier.lua#L18) Surely, pertaining, preserved, evidence, infidels, poachers · directions • SummonItem pool Copper Band #10004 \| Malachite #10015 \| Fishing Spear #7017 \| Rusty Rapier #7008 \| Small Lantern #13003 • Faction Peace Keepers #298 20 • Faction High Council of Erudin #266 20 • Faction Heretics #265 -20 • AddEXP 500 • GiveCash eq.ChooseRandom(1, 2, 3, 4, 5, 6, 7, 8, 9), 0, 0, 0 |
| event\_trade · 26 | Barbarian Head #13913 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Jras_Solsier.lua#L27) Quellious, favorably, church, peace, done • SummonItem Spell: Holy Armor #15011 • Faction Peace Keepers #298 20 • Faction High Council of Erudin #266 20 • Faction Heretics #265 -20 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01617

**Kordian Keshalian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Kordian_Keshalian.lua)

Empty file. No dialogue inferred.

## I01618

**Laoni Reista** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Laoni_Reista.lua)

NPC candidates 24054

**Inputs** · hail / new knight / assist with the cleansing of the ocean

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Laoni_Reista.lua#L6) \[new knight\] · Deepwater, acquaintance, knights, seeking, knight, known · variable |
| event\_say · 7 | e.message:findi("new knight") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Laoni_Reista.lua#L8) \[assist with the cleansing of the ocean\] · Within, cleansing, swordfish, bravery, willing, assist · conflict, question |
| event\_say · 9 | e.message:findi("assist with the cleansing of the ocean") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Laoni_Reista.lua#L10) Qeynos, Vasty, Deep, Odus, involvement, attempting, swimmers, valuable, qeynos' · request, directions |
| event\_trade · 17 | Nicked Coin #13881 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Laoni_Reista.lua#L18) Prexus, involvement, addition, swimmers, better, reward · request, gratitude • SummonItem pool Patchwork Tunic #2104 \| Patchwork Cloak #2106 \| Patchwork Sleeves #2108 \| Patchwork Pants #2111 \| Patchwork Boots #2112 • GiveCash 9, 0, 0, 0 • Faction Deepwater Knights #242 10 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01619

**Leraena Shelyrak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua)

NPC candidates 24081

**Inputs** · hail / slay the kobold shaman / greater kobold shaman \| greater kobold shamen / powerful kobold shaman \| powerful kobold shamen \| powerful shamen / ready to advance / kobold shaman / guild coin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18723) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L13) Erudite, Leraena, Shelyrak, Guild, Master, Clerics, Quellious, Read, commanding, inventory, bearings, startled, training |
| event\_say · 18 | e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L19) \[kobold shaman\] · Leraena, Shelyrak, Temple, Divine, Light, Inside, Introduce, Together, priestesses, disruptive, influences, overseer, paladins · directions, greeting |
| event\_say · 21 | e.message:findi("slay the kobold shaman") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L22) Toxxulia, Forest, Odd, Kobold, Paws, shamans, proof, three, slay, work · request, hunt, directions |
| event\_say · 25 | e.message:findi("greater kobold shaman") or e.message:findi("greater kobold shamen") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L26) Warrens, Place, Quellious, influence, initiate, blessed, greater, kobolds · request • SummonItem Small Embroidered Sack #17090 |
| event\_say · 28 | e.message:findi("powerful kobold shaman") or e.message:findi("powerful kobold shamen") or e.message:findi("powerful shamen") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L29) Quellious, quellious', necklaces, sightings, continue, greater · request • SummonItem Small Embroidered Sack #17090 |
| event\_say · 31 | e.message:findi("ready to advance") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L32) Kobolds, Warrens, High, Shaman, reasoning, devotion, beloved, shamans, ceases · request |
| event\_say · 33 | e.message:findi("kobold shaman") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L34) \[slay the kobold shaman\] · learned, shamans, kobold, shaman, temple · hunt, question |
| event\_say · 35 | e.message:findi("guild coin") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L36) Remember, currency, course, form • SummonItem Peacekeeper Token #13989 |
| event\_trade · 44 | Tattered Note #18723 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L45) Temple, Divine, Light, Serve, Quellious, welcome, guild, tunic · greeting • SummonItem Faded Silver Tunic\* #13546 • Faction Peace Keepers #298 100 • Faction High Council of Erudin #266 25 • Faction Heretics #265 -25 • AddEXP 100 |
| event\_trade · 52 | Rolled Up Strip of Cloth #2049 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L53) Stonebrunt, Mountains, Erudin, High, Council, immediately, important, alliance, services, indeed · gratitude • AddMoneyToPP 9, 0, 0, 0, true • Faction Peace Keepers #298 5 • Faction High Council of Erudin #266 5 • Faction Heretics #265 -5 • AddEXP 1000 |
| event\_trade · 59 | Odd Kobold Paw #13883 + Odd Kobold Paw #13883 + Odd Kobold Paw #13883 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L60) \[more powerful kobold shamen\] · Fine, Accept, investigate, powerful, service, kobold, reward · gratitude • SummonItem pool Spell: Cure Disease #15213 \| Spell: Holy Armor #15011 • Faction Peace Keepers #298 20 • Faction High Council of Erudin #266 5 • Faction Heretics #265 -5 • AddEXP 500 • AddMoneyToPP 0, 17, 0, 0 |
| event\_trade · 70 | Embroidered Bag of Bone Necklaces #14582 | [L71 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L71) \[greater kobold shaman\] · Initiate, Symbol, Quellious, unfamiliar, hindering, necklaces, markings, greater · request • SummonItem Initiate Symbol of Quellious #1564 • Faction Peace Keepers #298 20 • Faction High Council of Erudin #266 5 • Faction Heretics #265 -5 • AddEXP 500 |
| event\_trade · 81 | player.Level \>= 20 and Embroidered Bag of Bronze Symbols #14583 + Initiate Symbol of Quellious #1564 | [L82 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L82) \[ready to advance\] · Disciple, Tranquil, commendable, devotions, advance, another, service · request • SummonItem Disciple Symbol of Quellious #1565 • Faction Peace Keepers #298 30 • Faction High Council of Erudin #266 7 • Faction Heretics #265 -7 • AddEXP 500 |
| event\_trade · 89 | Odd Cold Iron Necklace #14585 | [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L90) Erudin, Freeport, Glyssa, Sonshaw, Disciple, Symbol, Quellious, documentation, knowledgeable, hieroglyphic, shamanistic, discovered · request • SummonItem Odd Cold Iron Necklace #14585 • SummonItem Sealed Parchment #1772 |
| event\_trade · 94 | Hieroglyph Translations #1780 + Encrypted Document #1781 + Disciple Symbol of Quellious #1565 | [L95 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Leraena_Shelyrak.lua#L95) Regent, Peacekeepers, information, hopefully, disciple, kobolds', religion • SummonItem Regent Symbol of Quellious #1566 • Faction Peace Keepers #298 20 • Faction High Council of Erudin #266 20 • Faction Heretics #265 -20 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01620

**Lumi Stergnon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Lumi_Stergnon.lua)

NPC candidates 24047

**Inputs** · hail / new acolyte of peace / retrieve the Peacekeeper staffs / battle the undead / important missions / track down the staff / here to pay homage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Lumi_Stergnon.lua#L10) acolyte, peace • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Lumi_Stergnon.lua#L10) homage · trade |
| event\_say · 11 | e.message:findi("new acolyte of peace") | [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Lumi_Stergnon.lua#L12) Retrieve, Peacekeeper, staffs • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Lumi_Stergnon.lua#L12) battle, undead |
| event\_say · 13 | e.message:findi("retrieve the Peacekeeper staffs") | SummonItem Sealed Letter #18833 |
| event\_say · 16 | e.message:findi("battle the undead") | SummonItem Box For Bones #17941 |
| event\_say · 19>20 | fac \<= 4 → e.message:findi("important missions") | [L21 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Lumi_Stergnon.lua#L21) staff, track, down |
| event\_trade · 35 | Box of Bones #13882 |  |
| event\_trade · 35>36 | Box of Bones #13882 → player:GetFaction(NPC) \>= 5 | SummonItem Box of Bones #13882 |
| event\_trade · 35>39 | Box of Bones #13882 → otherwise | QuestReward variable item · exp 500 · gold 3 • Faction Peace Keepers #298 10 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -2 |
| event\_trade · 47 | Peacekeeper Staff #13816 | [L48 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Lumi_Stergnon.lua#L48) important, missions • QuestReward variable item · exp 600 · copper 12 · silver 11 • Faction Peace Keepers #298 10 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01621

**Nolusia Finharn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Nolusia_Finharn.lua)

NPC candidates 24003

**Inputs** · hail / moodoro \| brother / flynn / vasty deep / business / doppelganger / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Nolusia_Finharn.lua#L4) Somewhere, beautiful, business, another, evening, imagine |
| event\_say · 5 | e.message:findi("moodoro") or e.message:findi("brother") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Nolusia_Finharn.lua#L6) \[Flynn\] · Moodoro, Finharn, Flynn, Merrington, accursed, halfling, brother, named |
| event\_say · 7 | e.message:findi("flynn") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Nolusia_Finharn.lua#L8) \[Vasty Deep / business\] · Flynn, Merrington, Vasty, Deep, business, stealing, brother, selling, started · directions |
| event\_say · 9 | e.message:findi("vasty deep") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Nolusia_Finharn.lua#L10) Vasty, Deep, Norrath, magical, course, obtain, trying, waters |
| event\_say · 11 | e.message:findi("business") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Nolusia_Finharn.lua#L12) \[doppelganger\] · Flynn, Moodoro, Qeynos, Eventually, doppelganger, delivering, replacing, sentenced, caught · conflict |
| event\_say · 13 | e.message:findi("doppelganger") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Nolusia_Finharn.lua#L14) \[help\] · Moodoro, Qeynos, Unfortunately, Flynn, High, Council, doppelganger's, guildmaster, esophagus, innards, somehow · directions, question |
| event\_say · 15 | e.message:findi("help") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Nolusia_Finharn.lua#L16) Flynn, carefully, container, brother, poison, carry · directions |
| event\_trade · 23 | Erud's Tonic #13118 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Nolusia_Finharn.lua#L24) Flynn, bottle, label, proof, slide, deed · request • SummonItem Erud's Tonic #13122 • Faction Craftkeepers #231 20 • Faction High Council of Erudin #266 2 • Faction Heretics #265 -3 • Faction High Guard of Erudin #267 3 • AddEXP 500 |
| event\_trade · 32 | Label of Erud's Tonic #13123 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Nolusia_Finharn.lua#L35) Fantastic, Master, Lanken, manipulating, assured, brother, finding, better • Faction Craftkeepers #231 30 • Faction High Council of Erudin #266 3 • Faction Heretics #265 -4 • Faction High Guard of Erudin #267 4 • AddEXP 500 • SummonItem pool Erud's Tonic #13122 \| Rusty Long Sword #5019 \| Splintering Club #6017 • GiveCash random\_copper, random\_silver, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01622

**Orwin Flintmaker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua)

NPC candidates 24302

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Orwin_Flintmaker.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01623

**Phloatin Highbrow** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Phloatin_Highbrow.lua)

NPC candidates 24039

**Inputs** · hail / not a sailor / sinnkin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Phloatin_Highbrow.lua#L3) \[sailor\] · Ahoy, sailor |
| event\_say · 4 | e.message:findi("not a sailor") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Phloatin_Highbrow.lua#L5) Erudin, sailing, sailor, spent, mean · question |
| event\_say · 6 | e.message:findi("sinnkin") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Phloatin_Highbrow.lua#L7) yourself, myself, trying, enjoy, mouth |
| event\_signal · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Phloatin_Highbrow.lua#L12) That's, Bwaha, assuming, bookworm, closest, library, spell · request |
| event\_signal · - | — | signal Helia\_BlueHawk · 24067, 51 |

## I01640

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/player.lua#L7) Orwin, Flintmaker, Wayfarers, Brotherhood, information, discreetly, mysterious, whispers, contact |

## I01624

**Raine Beteria** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Raine_Beteria.lua)

NPC candidates 24021

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → player:GetFaction(NPC) \<= 5 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Raine_Beteria.lua#L5) Raine, Beteria, welcome · greeting |
| event\_say · 3>6 | e.message:findi("hail") → otherwise | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Raine_Beteria.lua#L7) Leave, Craftkeepers, consequences, immediately, standing, amongst, welcome · greeting, standing |
| event\_trade · 15>16 | player:GetFaction(NPC) \<= 5 → Blessed Silver Wand #6339 + gold 50 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Raine_Beteria.lua#L17) enchanted, silver, temple, fully, pouch · trade • SummonItem Glowing Silver Wand #6340 • AddEXP 1000 |
| event\_trade · 15>21 | player:GetFaction(NPC) \<= 5 → Gleaming Coin of Tash #10792 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Raine_Beteria.lua#L22) Hehehe, Romar, enchantment, enchanted, kidding, always, placed · gratitude, trade, question • SummonItem Radiant Coin of Tash #10793 • AddEXP 200000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01625

**Rarnan Lapice** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Rarnan_Lapice.lua)

NPC candidates 24048

**Inputs** · hail / cleric of Quellious

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Rarnan_Lapice.lua#L5) \[cleric of Quellious\] · Temple, Divine, Light, Quellious, Tranquility, mistaken, cleric, invite, uphold, enter · question · variable |
| event\_say · 6>7 | e.message:findi("cleric of Quellious") → player:GetFaction(NPC) \<= 5 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Rarnan_Lapice.lua#L8) Testament, Vanear, empty-handed, librarian, further, library, require · request, directions |
| event\_say · 6>9 | e.message:findi("cleric of Quellious") → otherwise | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Rarnan_Lapice.lua#L10) Peacekeepers, yourself, discuss, temple, things, prove |
| event\_trade · 19>20 | fac \< 5 → Testament of Vanear #13991 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Rarnan_Lapice.lua#L21) Luckily, Maybe, manuscript, completed, original, already, apology · request, hunt, question • SummonItem Spell: Languid Pace #15302 • Faction Peace Keepers #298 50 • Faction High Council of Erudin #266 12 • Faction Heretics #265 -12 • AddEXP 12500 • GiveCash 0, 0, 20, 3 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01626

**Reklon Gnallen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua)

NPC candidates 24044

**Inputs** · hail / seek knowledge / seek atonement / temple of peace / paladins / remain vigilant / outcast / fallen from grace / stories / peasant woman / sacrifice

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L7) Seek, atonement, knowledge, friend, temple, peace · directions, greeting, question |
| event\_say · 8 | e.message:findi("seek knowledge") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L9) interest, specific, things, speak · directions, question |
| event\_say · 10 | e.message:findi("seek atonement") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L11) forgiveness, redemption, atonement, committed, strength · directions |
| event\_say · 12 | e.message:findi("temple of peace") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L13) Dedicated, Quellious, inspiration, paladins, clerics, receive, temple |
| event\_say · 14 | e.message:findi("paladins") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L15) protection, dishonor, paladins, stalwart, vigilant |
| event\_say · 16 | e.message:findi("remain vigilant") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L17) Few, upholding, assigned, disgrace, foremost, paladins |
| event\_say · 18 | e.message:findi("outcast") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L19) Harsh, dedicated, vigilant, paladin, always, fallen · directions |
| event\_say · 20 | e.message:findi("fallen from grace") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L21) reminders, remember, beliefs, stories, useful |
| event\_say · 22 | e.message:findi("stories") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L23) weakness, paladin, peasant, seduced, guard |
| event\_say · 24 | e.message:findi("peasant woman") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L25) important, chambers, creature, examples, greatest |
| event\_say · 27 | e.message:findi("sacrifice") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L28) Quellious, symbolizes, cleansing, sacrifice, strength, release |
| event\_trade · 34 | Tainted Darksteel Breastplate #29001 + Pure Crystal #29006 | [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L35) Its, Compassion, Few, Continue, Hold, breastplate, completed, performed, sacrifice, against • SummonItem Gleaming Crested Breastplate #29004 |
| event\_trade · 38 | Tainted Darksteel Sword #29000 + Bucket of Pure Water #29009 | [L39 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L39) Its, Truly, Remember, sacrifice, brother, learned, surface, sword's • SummonItem Gleaming Crested Sword #29003 |
| event\_trade · 42 | Gleaming Crested Sword #29003 + Gleaming Crested Breastplate #29004 + Gleaming Crested Shield #29005 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Reklon_Gnallen.lua#L43) artifacts, cleansing, sacrifice, undertake, yourself · request • SummonItem Mark of Atonement #29010 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01599

**Senina Jolik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/%2523Senina_Jolik.lua)

Empty file. No dialogue inferred.

## I01627

**Sinnkin Highbrow** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Sinnkin_Highbrow.lua)

NPC candidates 24038

**Inputs** · hail / erud's tonic / phloatin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Sinnkin_Highbrow.lua#L4) Don't, currently, bookworm, forever, scholar, working · greeting, question |
| event\_say · 5 | e.message:findi("erud's tonic") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Sinnkin_Highbrow.lua#L6) Erud's, Tonic, concern, none |
| event\_say · 7 | e.message:findi("phloatin") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Sinnkin_Highbrow.lua#L8) Phloatin, Highbrow, grogging, brother, spends |
| event\_trade · 15 | Innoruuk's Kiss of Death #13121 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Sinnkin_Highbrow.lua#L16) Maybe, figured, library, genius, giving, inside · request • SummonItem Erud's Tonic #13118 • Faction Erudite Citizen (Race) #694 5 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01628

**Sornita Eltern** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Sornita_Eltern.lua)

NPC candidates 24018

**Inputs** · hail / rare tomes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Sornita_Eltern.lua#L5) \[rare tomes\] · Crimson, divination, specialty, anything, research, stumbled · greeting · variable |
| event\_say · 6 | e.message:findi("rare tomes") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Sornita_Eltern.lua#L7) Miragul's, High, Council, 20, tight-lipped, scarecrows, creatures, destroyed, discovery · trade |
| event\_trade · 14 | gold 20 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Sornita_Eltern.lua#L15) Teir, Dal, instrumental, carefully, describes, duplicate, mentioned • AddEXP 100 • SummonItem Torn Parchment #18030 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01629

**Soulbinder Altira Mamar** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Soulbinder_Altira_Mamar.lua)

NPC candidates 24035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01630

**Stofo Olan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Stofo_Olan.lua)

NPC candidates 24013

**Inputs** · hail / discover / materials / teacher / ink of the dark / mechanical pen / white paper

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Stofo_Olan.lua#L7) discovered, materials, wonderful, required, teacher |
| event\_say · 8 | e.message:findi("discover") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Stofo_Olan.lua#L9) Serpent, information, researching, concerning, discovered, history |
| event\_say · 10 | e.message:findi("materials") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Stofo_Olan.lua#L11) information, mechanical, materials, paper, white · request |
| event\_say · 12 | e.message:findi("teacher") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Stofo_Olan.lua#L13) Jeb, Lumsed, Kunark, discovered, regions, teacher, lands, newly · directions |
| event\_say · 14 | e.message:findi("ink of the dark") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Stofo_Olan.lua#L15) Dark, Safe, illusions, protected, maladies, thievery, provide |
| event\_say · 16 | e.message:findi("mechanical pen") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Stofo_Olan.lua#L17) question, answer, figure, travel, unable · directions |
| event\_say · 18 | e.message:findi("white paper") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Stofo_Olan.lua#L19) However, Karanas, Search, enchanted, ordinary, thoughts, writings, contact |
| event\_trade · 27 | Mechanical Pen #10600 + Ink of the Dark #10601 + White Paper #10602 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Stofo_Olan.lua#L28) interested, teacher, wanted, found, notes • Faction Truespirit #404 10 • SummonItem Copy of Notes #10603 • AddEXP 50000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01631

**Tiam Khonsir** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tiam_Khonsir.lua)

NPC candidates 24053

**Inputs** · hail / yes / come to serve our lord / quest of greater importance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tiam_Khonsir.lua#L4) Deepwater, Knights, Ocean, Lord, Prexus, follower, servants, order · greeting, question · variable |
| event\_say · 5 | e.message:findi("yes") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tiam_Khonsir.lua#L6) \[come to serve our Lord\] · Lord, perseverence, followers, devotion, destiny, destroy · hunt, question · variable |
| event\_say · 7 | e.message:findi("come to serve our lord") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tiam_Khonsir.lua#L8) destructive, admiration, continent, scuttling, devotion · request, hunt, trade |
| event\_say · 9 | e.message:findi("quest of greater importance") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tiam_Khonsir.lua#L10) Breya, brief, sent · directions · variable |
| event\_trade · 19 | not Kobold Molar #1761 |  |
| event\_trade · - | — | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tiam_Khonsir.lua#L20) \[quest of greater importance\] · Wonderful, apocalypse, importance, primitive, dwelling, wondrous · request, gratitude · variable |
| event\_trade · 21 | math.random(4) == 1 | SummonItem pool Small Ringmail Sleeves #3120 \| Small Ringmail Pants #3123 \| Small Ringmail Neckguard #3115 \| Small Ringmail Mantle #3117 \| Small Ringmail Gloves #3122 \| Small Ringmail Coif #3113 \| Small Ringmail Coat #3116 \| Small Ringmail Cape #3118 \| Small Ringmail Bracelet #3121 \| Small Ringmail Boots #3124 \| Small Ringmail Be |
| event\_trade · - | — | Faction High Council of Erudin #266 5 |
| event\_trade · - | — | Faction Heretics #265 -5 |
| event\_trade · - | — | Faction Deepwater Knights #242 5 |
| event\_trade · - | — | AddEXP 2000 |
| event\_trade · - | — | GiveCash 12, 14, 5, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01632

**Ticar Lorestring** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Ticar_Lorestring.lua)

NPC candidates 24097

**Inputs** · hail / mail \| deliver \| interested \| qeynos / interested / deliver \| qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Ticar_Lorestring.lua#L4) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 5 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("qeynos") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Ticar_Lorestring.lua#L6) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 7 | e.message:findi("interested") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Ticar_Lorestring.lua#L8) \[deliver / Qeynos\] · Qeynos, messages, deliver, needs, mail · request, directions, question |
| event\_say · 9 | e.message:findi("deliver") or e.message:findi("qeynos") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Ticar_Lorestring.lua#L10) Tralyn, Marsinger, Qeynos, compensate, troubles, letter, guild, bard · request, directions • SummonItem Bardic Letter (Qeynos) #18151 |

## I01633

**Tol Nicelot** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tol_Nicelot.lua)

NPC candidates 24037

**Inputs** · hail / moodoro / nolusia

Source text matches [T00830](../../zones/erudnext/t-erudnext.md#t00830). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01634

**Tomekeeper Danl** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tomekeeper_Danl.lua)

NPC candidates 24034

**Inputs** · hail / rare find / lheao

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8>10 | player:Class() == "Monk" → e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tomekeeper_Danl.lua#L11) \[rare finds\] · Feel, Learning, educational, collection, interested, literature, purchasing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tomekeeper_Danl.lua#L11) finds, rare |
| event\_say · 8>12 | player:Class() == "Monk" → e.message:findi("rare find") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tomekeeper_Danl.lua#L13) Although, influential, interested, literature, possession, interest · request, directions, trade |
| event\_say · 8>14 | player:Class() == "Monk" → e.message:findi("lheao") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tomekeeper_Danl.lua#L15) Lheao, Erudin, Although, Immortals, conversation, predecessor, insightful, interested, profession · directions |
| event\_say · 17>18 | otherwise → e.message:findi("hail") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tomekeeper_Danl.lua#L19) Feel, Learning, educational, experienced, collection, literature, extensive · request |
| event\_trade · 27 | player:Class() == "Monk" and Immortals #18195 | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tomekeeper_Danl.lua#L28) \[Lheao\] · Lheao, interested, acquiring, persuade, prepared, referral · request, directions · variable • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Tomekeeper_Danl.lua#L28) Lheao • SummonItem Danl's Reference #1682 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01600

**Translocator Eniela** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/%2523Translocator_Eniela.lua)

NPC candidates 24101

**Inputs** · hail / crossing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/%2523Translocator_Eniela.lua#L3) \[travel to / Crossing\] · Academy, Arcane, Sciences, Erud's, Crossing, investigate, companion, transport, meantime, problems · directions, greeting |

## I01635

**Valani Gadriek** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Valani_Gadriek.lua)

Empty file. No dialogue inferred.

## I01636

**Vynon Estaliun** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Vynon_Estaliun.lua)

NPC candidates 24045

**Inputs** · hail / desire to face fear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Vynon_Estaliun.lua#L7) \[desire to face fear\] · Peacekeepers, tranquility, paladin, welcome, desire, temple · directions, greeting |
| event\_say · 8 | e.message:findi("desire to face fear") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Vynon_Estaliun.lua#L9) Toxxulia, Forest, Kerra, Ridge, Somehow, catfisher, opposite, water's, bridge, along · request, directions |
| event\_trade · 16 | Fishy Cat Tail #13884 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Vynon_Estaliun.lua#L17) reward, knew, work · request, gratitude • SummonItem Brass Ring #13053 • Faction Peace Keepers #298 5 • Faction High Council of Erudin #266 5 • Faction Heretics #265 -10 • AddEXP 100 • GiveCash 5, 0, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01637

**Weligon Steelherder** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua)

NPC candidates 24065

**Inputs** · hail / deepwater tasks / deepwater harpoon / prove allegiance to Erudin / peacekeeper battlestaff / ocean protection / hunt the diseased shark / collect the pearls of odus / harpoon no more \| harpoon is no more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | player:HasItem(18725) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L12) Weligon, Steelherder, Guild, Master, Deepwater, Knights, Read, Truth, inventory, training, recruit, awaits, begin · greeting, question |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L18) \[Deepwater tasks\] · Deepwater, Temple, Prexus, Ocean, Lord, Forgive, conversation, complete, interest, courage, wisdom · directions, greeting · variable |
| event\_say · 19>20 | player:GetFaction(NPC) \< 4 → e.message:findi("deepwater tasks") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L21) \[Peacekeeper battlestaff / Deepwater harpoon / ocean protection\] · Deepwater, Temple, Peacekeeper, battlestaff, protection, harpoon, always, duties |
| event\_say · 19>22 | player:GetFaction(NPC) \< 4 → e.message:findi("deepwater harpoon") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L23) \[prove allegiance to Erudin\] · Deepwater, Nobility, Erudin, distressing, allegiance, yourself, calling, harpoon · question |
| event\_say · 19>24 | player:GetFaction(NPC) \< 4 → e.message:findi("prove allegiance to Erudin") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L25) Antonica, Odus, Qeynos, Deepwater, Harpoon, exterminate, architects, ourselves, connect, erected · request, directions |
| event\_say · 19>26 | player:GetFaction(NPC) \< 4 → e.message:findi("peacekeeper battlestaff") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L27) \[collect the Pearls of Odus\] · Every, Erudin, High, Guard, Deepwater, Temple, Divine, Light, Pearls, Odus, battlestaff, creation, imbedded, mystical · request |
| event\_say · 19>28 | player:GetFaction(NPC) \< 4 → e.message:findi("ocean protection") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L29) \[hunt the diseased shark\] · Prexus, creatures, carrying, delivers, diseased, endanger · hunt, directions |
| event\_say · 19>30 | player:GetFaction(NPC) \< 4 → e.message:findi("hunt the diseased shark") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L31) collected, diseased, combine, remains, return · request, gratitude • SummonItem Empty Shark Bag #17938 |
| event\_say · 19>33 | player:GetFaction(NPC) \< 4 → e.message:findi("collect the pearls of odus") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L34) Erudin, Pearls, Odus, Fill, shark-infested, combine, grounds, venture, harbor · request • SummonItem Empty Bag #17939 |
| event\_say · 19>36 | player:GetFaction(NPC) \< 4 → e.message:findi("harpoon no more") or e.message:findi("harpoon is no more") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L37) Deepwater, High, Council, Sentry, Xyrin, Temple, Marr, distribution, restricted, harpoon's, outsider, awarded |
| event\_say · 39 | player:GetFaction(NPC) \> 5 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L40) Deepwater, Knights, leave, best, vile, ways · standing |
| event\_say · 41 | otherwise | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L42) Deepwater, Knights, dislike, accept, reason, cause, truly |
| event\_trade · 47 | eq.handin({\[13876\] = 1}) | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L48) Prexus, Deepwater, Knights, breastplate, perfection, barnacle, follower, swimming • SummonItem Barnacle Breastplate #12194 • Faction Deepwater Knights #242 10 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • AddEXP 100 |
| event\_trade · 55 | eq.handin({\[13879\] = 1}) | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L56) Fine, Deepwater, Knight, Peacekeeper, Prexus, excellent, addition, yourself, almost, create · gratitude • SummonItem pool Patchwork Tunic #2104 \| Patchwork Cloak #2106 \| Patchwork Sleeves #2108 \| Patchwork Pants #2111 \| Patchwork Boots #2112 \| Small Bag #17003 \| Tattered Skullcap #2101 \| Worn Great Staff #6012 • GiveCash 0, 14, 0, 0 • Faction Deepwater Knights #242 10 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • AddEXP 100 |
| event\_trade · 64 | eq.handin({\[18835\] = 1, \[13838\] = 1, \[13839\] = 1, \[13840\] = 1}) | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L65) \[harpoon is no more\] · Prexus, Erudin, Erudites, Deep, Six, intelligent, allegiance, knowledge, paramount, bridge's · conflict • SummonItem Deep Six Cutlass #5377 • Faction Deepwater Knights #242 10 • Faction High Council of Erudin #266 10 • Faction Heretics #265 -15 • AddEXP 100 |
| event\_trade · 72 | eq.handin({\[18725\] = 1}) | [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weligon_Steelherder.lua#L73) Deepwater, Knights, Wear, Prexus, watchful, welcome, guild, pride, tunic · greeting • SummonItem Old Blue Tunic\* #13544 • Faction Deepwater Knights #242 100 • Faction High Council of Erudin #266 15 • Faction Heretics #265 -15 • AddEXP 100 |

## I01638

**Weltria Ostriss** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weltria_Ostriss.lua)

NPC candidates 24017

**Inputs** · hail / am capable

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weltria_Ostriss.lua#L4) Erudin, Kobold, maintaining, collection, historical, detailing, obtaining · question · variable |
| event\_say · 5 | e.message:findi("am capable") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weltria_Ostriss.lua#L6) collected, scrolls, return, case · request • SummonItem Large Scroll Case #17058 |
| event\_trade · 14 | Kobold History Collection #31825 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudnext/Weltria_Ostriss.lua#L15) Kobold, historical, gratitude, addition, valuable, workings · variable • Faction Merchants of Erudin #289 5 • Faction High Council of Erudin #266 3 • Faction High Guard of Erudin #267 3 • AddEXP 1500 • GiveCash 0, 0, 0, 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

