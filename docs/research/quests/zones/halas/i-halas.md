# Halas · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Alec McMarrin](#i02752) · [April](#i02753) · [Arantir Karondor](#i02754) · [Artisan Kjell Sunrunner](#i02755) · [Balgros McMichael](#i02756) · [Brandyn McDonald](#i02757) · [Cappi McTarnigal](#i02758) · [Cindl](#i02759) · [Conladan Kevellian](#i02760) · [Dargon](#i02761) · [Dargon McPherson](#i02762) · [Dok](#i02763) · [Dun McDowell](#i02764) · [Field Priest Keven](#i02751) · [Gorth Bearsoul](#i02765) · [Greta Terrilon](#i02766) · [Haladorf Wuirgon](#i02767) · [Hetie McDonald](#i02768) · [Holana Oleary](#i02769) · [Hoyce MacTaegan](#i02770) · [Jinkus Felligan](#i02771) · [Jowra McGynnall](#i02772) · [Kevan McPherson](#i02773) · [Kylan O-Danos](#i02775) · [Kylan O\`Danos](#i02774) · [Lakgara the Righteous](#i02776) · [Lysbith McNaff](#i02777) · [Margyn McCann](#i02778) · [Marton Stringsinger](#i02779) · [Mils McMarrin](#i02780) · [Murtog MacYee](#i02781) · [player](#i02793) · [Quillion O-Zinn](#i02782) · [Renth McLanis](#i02783) · [Rollian Galothar](#i02784) · [Shamus Felligan](#i02785) · [Shanis MacDarren](#i02786) · [Skoni](#i02787) · [Soulbinder Jarle](#i02788) · [Teria O-Danos](#i02789) · [Thadres Thyme](#i02790) · [Waltor Felligan](#i02791) · [Ysanna MacGibbon](#i02792)

## I02752

**Alec McMarrin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Alec_McMarrin.lua)

NPC candidates 29031

**Inputs** · hail / bank / shaman guild / warrior guild / rogue guild / dock

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Alec_McMarrin.lua#L3) Halas, destination, travelers, resident, finding, insure · greeting · variable |
| event\_say · 4 | e.message:findi("bank") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Alec_McMarrin.lua#L5) Follow, lead • move\_to 122, 193, 6, 213, false |
| event\_say · 7 | e.message:findi("shaman guild") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Alec_McMarrin.lua#L8) Follow, lead • move\_to 332, 330, 4, 59, false |
| event\_say · 10 | e.message:findi("warrior guild") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Alec_McMarrin.lua#L11) Follow, lead • move\_to -422, 483, 4, 0, false |
| event\_say · 13 | e.message:findi("rogue guild") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Alec_McMarrin.lua#L14) Follow, lead • move\_to 153, 273, 9, 64, false |
| event\_say · 16 | e.message:findi("dock") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Alec_McMarrin.lua#L17) Follow, lead • move\_to 8, -17, 4, 128, false |

## I02753

**April** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/April.lua)

NPC candidates 29020

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/April.lua#L3) Care, weapon, maker, molds, wares, view · greeting, question · variable |

## I02754

**Arantir Karondor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Arantir_Karondor.lua)

NPC candidates 29089

**Inputs** · hail / story / Sylen Tyrn / Demunir Scry / gnome \| Wizard

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ArantirDepop", 180000 |
| event\_say · - | — | set\_timer "ArantirDepop", 180000 |
| event\_say · 12>13 | e.message:findi("hail") → qglobals\["wizepicB"\] == "1" | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Arantir_Karondor.lua#L14) combine, possess, items, three, i'll · request, question |
| event\_say · 12>15 | e.message:findi("hail") → qglobals\["wizepicA"\] == "1" | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Arantir_Karondor.lua#L16) greatest, beyond, failed, powers, heart · question |
| event\_say · 12>17 | e.message:findi("hail") → otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Arantir_Karondor.lua#L18) Seek, Challice, anything, require, return, named, woman · request, directions • SummonItem Arantir's Ring #14334 |
| event\_say · 21 | e.message:findi("story") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Arantir_Karondor.lua#L22) Solusek, Norrath, Sylen, Tyrn, Demunir, Scry, followers, receiving, believed, dominate, realized |
| event\_say · 23 | e.message:findi("Sylen Tyrn") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Arantir_Karondor.lua#L24) Sylen, Because, Search, intelligent, specialized, midflight, believed, captured · directions |
| event\_say · 25 | e.message:findi("Demunir Scry") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Arantir_Karondor.lua#L26) Demunir, Hearing, While, Believing, Solusek, Demunir's, unfortunately, undiscovered, destructive, immediately, intelligent · request |
| event\_say · 27 | e.message:findi("gnome") and player:Class() == "Wizard" | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Arantir_Karondor.lua#L28) Old, Stewpot, experiments, unfortunate, diminished, brother's, explosion · request • SummonItem Note from Arantir #18169 • depop |
| event\_trade · 37 | eq.handin({\[14335\] = 1}) | set\_global "wizepicA", "1", 1, "F" |
| event\_trade · 39 | eq.handin({\[18168\] = 1}) | delete\_global "wizepicA" • set\_global "wizepicB", "1", 1, "F" |
| event\_trade · 42>43 | qglobals\["wizepicB"\] ~= nil → eq.handin({\[14337\] = 1, \[14338\] = 1, \[14339\] = 1}) | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Arantir_Karondor.lua#L44) Solomen, contains, deliver, helped, intact, reward · request, gratitude, standing • SummonItem Magically Sealed Bag #14340 • Faction Truespirit #404 30 • delete\_global "wizepicA" |
| event\_timer · - | — | stop\_timer "ArantirDepop" |
| event\_timer · - | — | depop |

## I02755

**Artisan Kjell Sunrunner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Artisan_Kjell_Sunrunner.lua)

**Inputs** · hail / funeral / warrior / book / patterns

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | table\_setup table\_setup e |
| event\_say · 9>10 | player.BaseRace == NPC.BaseRace → e.message:findi("hail") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Artisan_Kjell_Sunrunner.lua#L11) \[funeral\] · Artisan, Kjell, Sunrunner, Aye, barbarian, returned, funeral, raises, salute · greeting, question · variable |
| event\_say · 9>12 | player.BaseRace == NPC.BaseRace → e.message:findi("funeral") | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Artisan_Kjell_Sunrunner.lua#L13) \[warrior\] · Artisan, Kjell, Sunrunner, Fellroon, Skene, That's, Halas, warrior's, returned, funeral, tribute, warrior · trade, conflict |
| event\_say · 9>14 | player.BaseRace == NPC.BaseRace → e.message:findi("warrior") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Artisan_Kjell_Sunrunner.lua#L15) \[book / patterns\] · Artisan, Kjell, Sunrunner, Aye, Skenes, That's, Fellroon, Barbarians, Norrath, interested, ancestral, patterns, penchant, probably · directions, conflict, question |
| event\_say · 9>16 | player.BaseRace == NPC.BaseRace → e.message:findi("book") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Artisan_Kjell_Sunrunner.lua#L17) Artisan, Kjell, Sunrunner, Western, Karana, resources, carapace, finished, patterns, preserve · request |
| event\_say · 9>18 | player.BaseRace == NPC.BaseRace → e.message:findi("patterns") | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Artisan_Kjell_Sunrunner.lua#L19) Artisan, Kjell, Sunrunner, Lamudan, Fellroon, impressions, impression, important, critters, certain · request, hunt |
| event\_say · 22 | otherwise | [L23 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Artisan_Kjell_Sunrunner.lua#L23) Artisan, Kjell, Sunrunner, yourself, looking, suggest, afraid, moment · request, directions, greeting, standing · variable |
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
| event\_trade · 109>111 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5786,4) and Blessed Impression Book #34997 | QuestReward Blessed Book of Barbarian Culture #38408 |
| event\_trade · 109>114 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5789,4) and Revered Impression Book #34998 | QuestReward Revered Book of Barbarian Culture #38409 |
| event\_trade · 109>117 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5790,4) and Sacred Impression Book #34999 | QuestReward Sacred Book of Barbarian Culture #38410 |
| event\_trade · 109>120 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5791,4) and Eminent Impression Book #35000 | QuestReward Eminent Book of Barbarian Culture #38411 |
| event\_trade · 109>124 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5792,4) and Exalted Impression Book #35017 | QuestReward Exalted Book of Barbarian Culture #35739 |
| event\_trade · 109>127 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(5793,4) and Sublime Impression Book #35018 | QuestReward Sublime Book of Barbarian Culture #35740 |
| event\_trade · 109>130 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(6955,4) and ? #88388 | QuestReward ? #49959 |
| event\_trade · 109>133 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7070,4) and Illustrious Impression Book #17835 | QuestReward ? #123411 |
| event\_trade · 109>136 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7071,4) and ? #54449 | QuestReward ? #112545 |
| event\_trade · 109>139 | player.BaseRace == NPC.BaseRace → player:IsTaskActivityActive(7078,4) and ? #55727 | QuestReward ? #134594 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02756

**Balgros McMichael** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Balgros_McMichael.lua)

Empty file. No dialogue inferred.

## I02757

**Brandyn McDonald** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Brandyn_McDonald.lua)

NPC candidates 29039

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Brandyn_McDonald.lua#L3) several, whiskey, bones, brews, color · variable |

## I02758

**Cappi McTarnigal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cappi_McTarnigal.lua)

NPC candidates 29071

**Inputs** · hail / member of the white rose

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cappi_McTarnigal.lua#L11) \[member of the White Rose\] · White, Rose, respectable, honest, member, rogues, floor · greeting · variable |
| event\_say · 12>13 | e.message:findi("member of the white rose") → faction\_allows\_quest(e) | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cappi_McTarnigal.lua#L14) Halas, Rogues, White, Rose, Six, Hammers, Clan, respectable, otherwise, caravan, loyalty, mammoth · request, directions • signal Ysanna\_MacGibbon · 29070, 1 |
| event\_say · 12>16 | e.message:findi("member of the white rose") → otherwise | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cappi_McTarnigal.lua#L17) Order, White, Rose, trust, task · standing |
| event\_trade · 24 | Mammoth Calf Hide #5243 + Mammoth Calf Hide #5243 + Mammoth Calf Hide #5243 + Mammoth Calf Hide #5243 |  |
| event\_trade · 24>25 | Mammoth Calf Hide #5243 + Mammoth Calf Hide #5243 + Mammoth Calf Hide #5243 + Mammoth Calf Hide #5243 → faction\_allows\_quest(e) | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cappi_McTarnigal.lua#L26) respectable, believed, promised, returned, already · question • SummonItem pool Black Wolf Armplates #5238 \| Black Wolf Bracers #5239 \| Black Wolf Boots #5242 \| Black Wolf Cape #5236 \| Black Wolf Collar #5233 \| Black Wolf Crown #5231 \| Black Wolf Gloves #5240 \| Black Wolf Legplates #5241 \| Black Wolf Mail #5234 \| Black Wolf Mask #5232 \| Black Wolf Pauldrons #5235 \| Black Wolf Waistband #5237 • Faction Rogues of the White Rose #305 10 • AddEXP 2500 |
| event\_trade · 24>44 | Mammoth Calf Hide #5243 + Mammoth Calf Hide #5243 + Mammoth Calf Hide #5243 + Mammoth Calf Hide #5243 → otherwise | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cappi_McTarnigal.lua#L45) Order, White, Rose, trust, task · standing • SummonItem Mammoth Calf Hide #5243 • SummonItem Mammoth Calf Hide #5243 • SummonItem Mammoth Calf Hide #5243 • SummonItem Mammoth Calf Hide #5243 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02759

**Cindl** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cindl.lua)

NPC candidates 29052

**Inputs** · hail / extra hides / second job / mammoth hide parchment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cindl.lua#L7) \[extra hides\] · Everfrrost, Leather, fashioned, specialty, welcome, always, beasts · greeting |
| event\_say · 8 | e.message:findi("extra hides") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cindl.lua#L9) tattered, brought, wrestle, hunter, armor · question |
| event\_say · 10 | e.message:findi("second job") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cindl.lua#L11) Apparently, They're, wristbands, bringin', leggings, lifeless, troopers · directions, gratitude |
| event\_say · 12 | e.message:findi("mammoth hide parchment") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cindl.lua#L13) Jinkus · question • SummonItem Mammoth Hide Parchment #12621 |
| event\_trade · 20 | Polar Bear Skin #13761 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cindl.lua#L21) \[second job\] · appreciated, troubles, accept, return, second · request, trade, question • SummonItem pool Large Patchwork Boots #2136 \| Large Patchwork Cloak #2130 \| Large Patchwork Pants #2135 \| Large Patchwork Sleeves #2132 \| Large Patchwork Tunic #2128 \| Large Raw-hide Leggings #2171 \| Large Tattered Belt #2131 \| Large Tattered Gloves #2134 \| Large Tattered Gorget #2127 \| Large Tattered Mask #2126 \| Large Tattered • Faction Merchants of Halas #328 5 • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 5 • AddEXP 150 • GiveCash 0, 0, 1, 0 |
| event\_trade · 29 | Wrath Orc Wristbands #12223 + Wrath Orc Wristbands #12223 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Cindl.lua#L30) Fine, Hunter, fashion'd, accept, reward, i've, item · gratitude • SummonItem pool Leather Gloves #2010 \| Raw-hide Leggings #2147 \| Raw-hide Tunic #2140 • Faction Merchants of Halas #328 10 • Faction Wolves of the North #320 7 • Faction Shamen of Justice #327 7 • AddEXP 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02760

**Conladan Kevellian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Conladan_Kevellian.lua)

Empty file. No dialogue inferred.

## I02761

**Dargon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dargon.lua)

NPC candidates 29000

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dargon.lua#L4) components, interest, research · greeting, question · variable |
| event\_trade · 10 | Ro's Breath #14331 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dargon.lua#L11) Camin, discovered, recognized, presence, people, worked • unique\_spawn Arantir\_Karondor · 29089, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · 15 | Arantir's Ring #14335 | unique\_spawn Arantir\_Karondor · 29089, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "wizepicA", "1", 1, "F" • depop\_with\_timer |
| event\_trade · 20 | Note to Arantir #18168 | unique\_spawn Arantir\_Karondor · 29089, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "wizepicB", "1", 1, "F" • delete\_global "wizepicA" • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02762

**Dargon McPherson** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dargon_McPherson.lua)

NPC candidates 29055

**Inputs** · hail / the wolves / young warrior

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dargon_McPherson.lua#L11) \[warrior o' the Wolves\] · Wolves, approach, trainer, warrior, assume, meself · greeting, question · variable |
| event\_say · 12>13 | e.message:findi("the wolves") → faction\_allows\_quest(e) | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dargon_McPherson.lua#L14) \[deliver an elixir to young warriors\] · Aye, Wolves, North, Lately, Kylan's, Nor, Everfrrost, Everfrost, allowing, methinks, warriors, amongst, deliver · request, directions, conflict, question |
| event\_say · 12>15 | e.message:findi("the wolves") → otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dargon_McPherson.lua#L16) Run, Wolves, North, presence, tolerate · directions |
| event\_say · 18>19 | e.message:findi("young warrior") → faction\_allows\_quest(e) | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dargon_McPherson.lua#L20) Ach, Everfrost, Peaks, Talin, Donal, Don't, instruct, o'donal, bottle, elixir, return · request, directions, gratitude, conflict • SummonItem Full Bottle of Elixir #13241 |
| event\_say · 18>22 | e.message:findi("young warrior") → otherwise | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dargon_McPherson.lua#L23) Run, Wolves, North, presence, tolerate · directions |
| event\_trade · 30 | Empty Bottle of Elixir #13245 |  |
| event\_trade · 30>31 | Empty Bottle of Elixir #13245 → faction\_allows\_quest(e) | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dargon_McPherson.lua#L32) worthless, foraging, warriors, parties, warrior · request • AddEXP 125 • GiveCash math.random(1, 3), 0, 0, 0 • SummonItem pool Copper Band #10004 \| Lapis Lazuli #10016 \| Tattered Cloth Sandal #1038 \| Turquoise #10017 \| Large Patchwork Pants #2135 \| Leather Boots #2012 \| Rusty Axe #5014 • Faction Merchants of Halas #328 10 • Faction Shamen of Justice #327 10 • Faction Steel Warriors #311 10 • Faction Wolves of the North #320 10 |
| event\_trade · 30>49 | Empty Bottle of Elixir #13245 → otherwise | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dargon_McPherson.lua#L50) Run, Wolves, North, presence, tolerate · directions • SummonItem Empty Bottle of Elixir #13245 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02763

**Dok** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dok.lua)

NPC candidates 29030

**Inputs** · hail / cigar / collect the wax / any information about the crime / clan mcmannus / sweaty shirt / tundra jack / candle of bravery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dok.lua#L4) \[cigar\] · Fine, searchin', findin', welcome, cigar, won't · greeting · variable |
| event\_say · 5 | e.message:findi("cigar") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dok.lua#L6) \[collect the wax\] · candle-makin's, couldn't, creation, switched, callin' · request |
| event\_say · 7 | e.message:findi("collect the wax") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dok.lua#L8) Grreatt, Head, honeycombs, honeycomb, carrying, combine, special · request, directions • SummonItem Empty Jar #17958 |
| event\_say · 10 | e.message:findi("any information about the crime") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dok.lua#L11) \[Clan McMannus / searching for the fugitive\] · Aye, Methinks, Clan, searching, fugitive, happened, mcmannus, summoned · directions, standing |
| event\_say · 12 | e.message:findi("clan mcmannus") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dok.lua#L13) Clan, Council, Halas, Western, Plains, Karana, instructed, materials, mcmannus, regions, supply · standing |
| event\_say · 14 | e.message:findi("sweaty shirt") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dok.lua#L15) \[Tundra Jack\] · Tundra, Jack, Iceberg, wantin', bought, collar, longer, smelly · question |
| event\_say · 16 | e.message:findi("tundra jack") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dok.lua#L17) Tundra, Jack, Everfrost, frozen, guess, let's · directions, question |
| event\_say · 18 | e.message:findi("candle of bravery") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dok.lua#L19) Candle, Bravery, Underfoot, candlestick, honeycomb, pieces, pouch, i'll |
| event\_trade · 25 | Full Honeycomb Jar #12222 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dok.lua#L26) Everburn, Candle, candles, magic, call, hope, work • SummonItem Everburn Candle #12220 • GiveCash 0, 0, 0, 1 • AddEXP 250 • Faction Merchants of Halas #328 3 • Faction Wolves of the North #320 3 • Faction Shamen of Justice #327 3 |
| event\_trade · 34 | Foot of Candlestick #12275 + Stem of Candlestick #12276 + Soil of Underfoot #12282 + Honeycomb #13953 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dok.lua#L35) Candle, Bravery • Faction Merchants of Halas #328 5 • Faction Wolves of the North #320 3 • Faction Shamen of Justice #327 3 • AddEXP 50000 • SummonItem Candle of Bravery #12277 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02764

**Dun McDowell** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dun_McDowell.lua)

NPC candidates 29069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18762) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dun_McDowell.lua#L11) Dun, inventory, mcdowell, training, address, welcome · greeting, standing, question |
| event\_trade · 20 | Tattered Note #18762 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Dun_McDowell.lua#L21) White, Rose, member, let's, takes, train, ye've · question • SummonItem Torn White Tunic\* #13513 • Faction Rogues of the White Rose #305 100 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02751

**Field Priest Keven** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/%2523Field_Priest_Keven.lua)

NPC candidates 29016

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | player:HasItem(18847) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/%2523Field_Priest_Keven.lua#L12) Field, Priest, Keven, Read, companion, inventory, training, command, towards · question |
| event\_trade · 18 | Tattered Note #18847 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/%2523Field_Priest_Keven.lua#L19) Wear, Field, Priest, Tribunal, Talk, Hoyce, recognize, spiritual, brothers, control, justice · greeting, conflict · variable • Faction Shamen of Justice #327 15 • Faction Merchants of Halas #328 2 • Faction Circle of Unseen Hands #223 -2 • Faction Coalition of Tradefolk Underground #336 -2 • Faction Ebon Mask #244 -3 • SummonItem Soiled Gray Tunic\* #13574 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02765

**Gorth Bearsoul** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Gorth_Bearsoul.lua)

NPC candidates 29012

**Inputs** · hail / potion of sorrow / money

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Gorth_Bearsoul.lua#L6) potions, yerself, better, bother, makin' · greeting, question |
| event\_say · 7 | e.message:findi("potion of sorrow") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Gorth_Bearsoul.lua#L8) \[money\] · Ach, What'd, Tis, indifferent, enchanted, mother's, actions, knowin' · trade, question |
| event\_say · 9 | e.message:findi("money") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Gorth_Bearsoul.lua#L10) Sure'n, Tis, hundred, needin', dinnae, potion, coins · request, trade, question |
| event\_trade · 16 | gold 500 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Gorth_Bearsoul.lua#L17) Aye, whatever, needed, dread, guess, truly • SummonItem Potion of Sorrow #7113 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02766

**Greta Terrilon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Greta_Terrilon.lua)

NPC candidates 29036

**Inputs** · hail / some ink

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Greta_Terrilon.lua#L4) excuse, quite, busy |
| event\_say · 5 | e.message:findi("some ink") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Greta_Terrilon.lua#L6) See source • SummonItem Vial of Datura Ink #12619 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02767

**Haladorf Wuirgon** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Haladorf_Wuirgon.lua)

Empty file. No dialogue inferred.

## I02768

**Hetie McDonald** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hetie_McDonald.lua)

NPC candidates 29038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hetie_McDonald.lua#L3) purchase, welcome, things, tundra, head · greeting, question · variable |
| event\_trade · 15 | Full Muffin Crate #1839 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hetie_McDonald.lua#L16) business, pleasure, promised, exactly, muffins • GiveCash 0, 0, 7, 0 • Faction Merchants of Halas #328 2 • Faction Wolves of the North #320 1 • Faction Shamen of Justice #327 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02769

**Holana Oleary** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Holana_Oleary.lua)

NPC candidates 29027

**Inputs** · hail / Jinkus sent me to assist you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Holana_Oleary.lua#L5) Hmph, planning · greeting, trade, question |
| event\_say · 6 | e.message:findi("Jinkus sent me to assist you") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Holana_Oleary.lua#L7) Hmph, Einhorst, mcmannus, shipment, needing, western, karana · request • SummonItem Tattered Note #18831 |
| event\_trade · 14 | Karana Clover Shipment #13962 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Holana_Oleary.lua#L15) valuable, assured, justice, served, asset • GiveCash math.random(99), math.random(99), math.random(99), 0 • AddEXP 1600 • Faction Merchants of Halas #328 2 • Faction Shamen of Justice #327 2 • Faction Circle of Unseen Hands #223 -3 • Faction Coalition of Tradefolk #229 -3 • Faction Ebon Mask #244 -3 |
| event\_trade · 14>25 | Karana Clover Shipment #13962 → rewardr \< 4 | [L33 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Holana_Oleary.lua#L33) Spirit, Bear • [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Holana_Oleary.lua#L57) necessary, attained, remember, justice, scribe · variable • SummonItem variable spellreward |
| event\_trade · 14>59 | Karana Clover Shipment #13962 → rewardr \< 7 | SummonItem pool Large Leather Belt #2031 \| Large Leather Boots #2036 \| Large Leather Cloak #2030 \| Large Leather Gloves #2034 \| Large Leather Gorget #2027 \| Large Leather Kilt #2038 \| Large Leather Mask #2026 \| Large Leather Shoulderpads #2029 \| Large Leather Skullcap #2025 \| Large Leather Sleeves #2032 \| Large Leather Tunic #202 |
| event\_trade · 14>61 | Karana Clover Shipment #13962 → rewardr \< 10 | SummonItem pool Tarnished Axe #5043 \| Tarnished Flail #6032 \| Tarnished Mace #6030 \| Tarnished Shortened Spear #7022 \| Tarnished Spear #7024 \| Tarnished Warhammer #6031 |
| event\_trade · 14>63 | Karana Clover Shipment #13962 → otherwise | SummonItem Polar Bear Cloak #2912 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02770

**Hoyce MacTaegan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hoyce_MacTaegan.lua)

NPC candidates 29011

**Inputs** · hail / keven / the land / fight / challenge / favor \| willing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hoyce_MacTaegan.lua#L6) \[Keven\] · Keven, brother, send · greeting, question |
| event\_say · 7 | e.message:findi("keven") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hoyce_MacTaegan.lua#L8) Everfrost, White, Wolf, Skin, surroundings, successful, wilderness, important, continue · request, hunt |
| event\_say · 9 | e.message:findi("the land") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hoyce_MacTaegan.lua#L10) Silk, Thread, Large, Tattered, Skullcap, wilderness, available, materials, creation, yourself · request, directions, gratitude |
| event\_say · 11 | e.message:findi("fight") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hoyce_MacTaegan.lua#L12) That's, Goblin, Ice, Necklaces, constant, against, enemies, goblins, justice · request, gratitude, conflict |
| event\_say · 13 | e.message:findi("challenge") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hoyce_MacTaegan.lua#L14) Blackburrow, Gnoll, Fang, Giant, Snake, Hunting, Bow, accursed, retrieve, suitable, yourself, against · request, directions |
| event\_say · 15 | e.message:findi("favor") or e.message:findi("willing") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hoyce_MacTaegan.lua#L16) Aside, Everfrost, Wrath, Orc, Wristband, Surely, willingness, creatures, attacked, fearsome, terrible · request, hunt, gratitude |
| event\_trade · 22 | White Wolf Skin #13768 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hoyce_MacTaegan.lua#L23) \[live off the land\] · surroundings, learning, learn, local, land • SummonItem Field Priest's Bracer #7365 • Faction Shamen of Justice #327 5 • Faction Merchants of Halas #328 5 • Faction Circle of Unseen Hands #223 -3 • Faction Coalition of Tradefolk Underground #336 -3 • Faction Ebon Mask #244 -3 • AddEXP 300 |
| event\_trade · 32 | Silk Thread #16486 + Silk Thread #16486 + Silk Thread #16486 + Large Tattered Skullcap #2125 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hoyce_MacTaegan.lua#L33) \[willing to fight\] · Wear, against, believe, enemies, justice, skilled · question • SummonItem Field Priest's Cap #7366 • Faction Shamen of Justice #327 5 • Faction Merchants of Halas #328 5 • Faction Circle of Unseen Hands #223 -3 • Faction Coalition of Tradefolk Underground #336 -3 • Faction Ebon Mask #244 -3 • AddEXP 300 |
| event\_trade · 42 | Goblin Ice Necklace #13897 + Goblin Ice Necklace #13897 + Goblin Ice Necklace #13897 + Goblin Ice Necklace #13897 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hoyce_MacTaegan.lua#L43) \[up to the challenge\] · challenge, excellent, stronger, brought, efforts · question • SummonItem Field Priest's Kilt #7367 • Faction Shamen of Justice #327 5 • Faction Merchants of Halas #328 5 • Faction Circle of Unseen Hands #223 -3 • Faction Coalition of Tradefolk Underground #336 -3 • Faction Ebon Mask #244 -3 • AddEXP 300 |
| event\_trade · 52 | Gnoll Fang #13915 + Giant Snake Fang #7005 + Hunting Bow #8011 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hoyce_MacTaegan.lua#L53) \[favor / willing\] · Soon, beginning, guidance, whispers, clearly, justice • SummonItem Field Priest's Claw #7368 • Faction Shamen of Justice #327 5 • Faction Merchants of Halas #328 5 • Faction Circle of Unseen Hands #223 -3 • Faction Coalition of Tradefolk Underground #336 -3 • Faction Ebon Mask #244 -3 • AddEXP 300 |
| event\_trade · 62 | Wrath Orc Wristbands #12223 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Hoyce_MacTaegan.lua#L63) throughout, continue, justice, spirits, listen · directions, gratitude • SummonItem Field Priest's Leather #7369 • Faction Shamen of Justice #327 5 • Faction Merchants of Halas #328 5 • Faction Circle of Unseen Hands #223 -3 • Faction Coalition of Tradefolk Underground #336 -3 • Faction Ebon Mask #244 -3 • AddEXP 300 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02771

**Jinkus Felligan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jinkus_Felligan.lua)

NPC candidates 29023

**Inputs** · hail / new to the shamans / contribute / make a delivery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jinkus_Felligan.lua#L4) \[new to the Shamans o' Justice\] · Church, Tribunal, Shamans, Justice, healing, require, welcome · greeting, question |
| event\_say · 5 | e.message:findi("new to the shamans") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jinkus_Felligan.lua#L6) \[contribute to our church\] · Tribunal, contribute, dungeons, eternity, meditate, welcome · greeting, question |
| event\_say · 7 | e.message:findi("contribute") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jinkus_Felligan.lua#L8) \[make a delivery\] · Holana, Oleary, Karan, Clover, Jinkus, organises, shipments, delivery, monthly, assist · directions |
| event\_say · 9 | e.message:findi("make a delivery") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jinkus_Felligan.lua#L10) Excellent, First, Cindl, Mammoth, Hide, Parchment, Greta, continue, visit · request, directions |
| event\_trade · 16 | Mammoth Hide Parchment #12621 + Vial of Datura Ink #12619 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jinkus_Felligan.lua#L17) Dun, Qeynos, important, quickly, needed, poster, wanted · request, gratitude • SummonItem Wanted Poster #12620 • Faction Shamen of Justice #327 2 • Faction Merchants of Halas #328 2 • Faction Circle of Unseen Hands #223 -3 • Faction Coalition of Tradefolk Underground #336 -3 • Faction Ebon Mask #244 -3 |
| event\_trade · 25 | List of Qeynos Most Wanted #12622 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jinkus_Felligan.lua#L26) Fantastic, Use, proven, wisely, wear • SummonItem Initiate Symbol of the Tribunal #1376 • Faction Wolves of the North #320 2 • Faction Shamen of Justice #327 2 • Faction Merchants of Halas #328 2 • Faction Steel Warriors #311 2 • Faction Rogues of the White Rose #305 -3 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02772

**Jowra McGynnall** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua)

NPC candidates 29083

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Jowra_McGynnall.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02773

**Kevan McPherson** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Kevan_McPherson.lua)

NPC candidates 29047

**Inputs** · hail / northman kite shield

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Kevan_McPherson.lua#L5) Kevan, Northman, mcpherson, purchase, smithing, crafted, secrets · directions, question · variable |
| event\_say · 6 | e.message:findi("northman kite shield") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Kevan_McPherson.lua#L7) Northman, Remember, quality, regular, special, finish, folded |

## I02775

**Kylan O-Danos** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Kylan_O-Danos.lua)

NPC candidates 29057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18760) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Kylan_O-Danos.lua#L11) Barbarian, Kylan, Danos, Guild, Master, Read, inventory, laziness, tolerate, training, looking · request, question |
| event\_trade · 20 | Tattered Note #18760 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Kylan_O-Danos.lua#L21) Greetin's, Wolves, North, Halas, Let's, identifies, protectors, citizens, training, started · directions, question • SummonItem Patched Fur Tunic\* #13511 • Faction Wolves of the North #320 100 • Faction Shamen of Justice #327 20 • Faction Merchants of Halas #328 25 • Faction Steel Warriors #311 5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02774

**Kylan O\`Danos** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Kylan_O%2560Danos.lua)

NPC candidates 29057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | player:HasItem(18760) | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Kylan_O%2560Danos.lua#L12) Barbarian, Kylan, Danos, Guild, Master, Read, inventory, laziness, tolerate, training, looking · request, question |
| event\_trade · 21 | Tattered Note #18760 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Kylan_O%2560Danos.lua#L22) Greetin's, Wolves, North, Halas, Let's, identifies, protectors, citizens, training, started · directions, question • SummonItem Patched Fur Tunic\* #13511 • Faction Wolves of the North #320 100 • Faction Shamen of Justice #327 20 • Faction Merchants of Halas #328 25 • Faction Steel Warriors #311 5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02776

**Lakgara the Righteous** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lakgara_the_Righteous.lua)

NPC candidates 29009

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lakgara_the_Righteous.lua#L3) Lakgara, Righteous, Norrath, Realm, Heroes, adventurers, recognized, returned, deemed, humble · directions, greeting, standing · variable |

## I02777

**Lysbith McNaff** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lysbith_McNaff.lua)

NPC candidates 29056

**Inputs** · Hail / serve halas / orc troopers / ice goblins / what seax \| seax / gnoll bounty / protect the pass

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("Hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lysbith_McNaff.lua#L9) \[serve Halas\] · Halas, Wolves, North, defend, serve, we're, ye've, city · directions, greeting, question |
| event\_say · 10 | e.message:findi("serve halas") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lysbith_McNaff.lua#L11) \[orc troopers / ice goblins\] · Halas, Among, surrounded, troopers, goblins, arctic, barren |
| event\_say · 12 | e.message:findi("orc troopers") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lysbith_McNaff.lua#L13) \[Seax\] · Tribunal, Seax, wristbands, troopers', troopers, yerself, battle · request, gratitude, question |
| event\_say · 14 | e.message:findi("ice goblins") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lysbith_McNaff.lua#L15) \[protect the pass\] · Fer, Everfrost, Peaks, Since, community, travelers, warriors, youngest, goblins |
| event\_say · 16 | e.message:findi("what seax") or string.lower(e.message) == "seax" | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lysbith_McNaff.lua#L17) \[weapon / orc troopers\] · Seax, Northman, Dinnae, Langseax, warrior's, piercing, troopers, another, confuse |
| event\_say · 18 | e.message:findi("gnoll bounty") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lysbith_McNaff.lua#L19) Blackburrow, Join, Wolves, North, o'blackburrow, invaded, respect, victory, bounty · request, directions |
| event\_say · 20 | fac \<= 5 and e.message:findi("protect the pass") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lysbith_McNaff.lua#L21) Everfrost, Peaks, necklaces, combine, deserve, goblins, whether · request, directions, gratitude • SummonItem Empty Bag #17944 |
| event\_trade · 30 | Wrath Orc Wristbands #12223 + Wrath Orc Wristbands #12223 + Wrath Orc Wristbands #12223 + Wrath Orc Wristbands #12223 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lysbith_McNaff.lua#L31) You've, yerself, proved, worthy, done · gratitude, standing • SummonItem Seax #7322 • AddEXP 3000 • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 5 • Faction Merchants of Halas #328 5 • Faction Steel Warriors #311 5 |
| event\_trade · 39 | fac \<= 5 and Bag of Ice Necklaces #13898 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lysbith_McNaff.lua#L40) \[gnoll bounty\] · While, Everfrost, Peaks, provisions, gathered, declare, warrior, bounty · directions • AddEXP 3800 • GiveCash 0, 0, 3, 0 • SummonItem pool Iron Ration #13005 \| Large Lantern #13004 \| Ration #13007 \| Small Lantern #13003 \| Torch #13002 \| Water Flask #13006 • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 5 • Faction Merchants of Halas #328 5 • Faction Steel Warriors #311 5 |
| event\_trade · 49 | Gnoll Fang #13915 + Gnoll Fang #13915 + Gnoll Fang #13915 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Lysbith_McNaff.lua#L50) Fine, extinguished, provisions, continue, threat, allow · trade • AddEXP 8000 • GiveCash 0, 0, 5, 0 • SummonItem Iron Ration #13005 · 1 • Faction Wolves of the North #320 15 • Faction Shamen of Justice #327 3 • Faction Merchants of Halas #328 3 • Faction Steel Warriors #311 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02778

**Margyn McCann** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Margyn_McCann.lua)

NPC candidates 29059

**Inputs** · hail / apprehend the fugitives / young shaman

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 10 | player:HasItem(18761) | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Margyn_McCann.lua#L11) Margyn, Church, Tribunal, Read, inventory, training, welcome, greets, mccann · greeting |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Margyn_McCann.lua#L17) \[apprehend the fugitives\] · Shamans, Justice, Tribunal, Within, Halas, adventurer, apprehend, fugitives, overseer, defied · greeting |
| event\_say · 18 | e.message:findi("apprehend the fugitives") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Margyn_McCann.lua#L19) \[young shaman / standin' member of the court\] · Maybe, standin', however, handle, member, shaman |
| event\_say · 20 | e.message:findi("young shaman") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Margyn_McCann.lua#L21) Tribunal, Granin, Gill, Everfrost, Spirit, Bear, righteousness, wastelands, seeking, circle, former · request, directions |
| event\_trade · 27 | Barbarian Head #13729 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Margyn_McCann.lua#L28) valuable, assured, justice, served, asset • AddEXP 1600 • GiveCash 0, 0, 4, 0 • Faction Merchants of Halas #328 2 • Faction Shamen of Justice #327 2 • Faction Circle of Unseen Hands #223 -3 • Faction Coalition of Tradefolk Underground #336 -3 • Faction Hall of the Ebon Mask #5006 -3 |
| event\_trade · 27>37 | Barbarian Head #13729 → player:Class() == "Shaman" or player:Class() == "Beastlord" | [L45 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Margyn_McCann.lua#L45) Spirit, Bear • [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Margyn_McCann.lua#L63) necessary, attained, remember, justice, scribe · variable • SummonItem variable spellreward |
| event\_trade · 66 | Tattered Note #18761 | [L67 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Margyn_McCann.lua#L67) Church, Tribunal, Six, Hammers, represent, practice, welcome, guild, pride · greeting • Faction Shamen of Justice #327 100 • Faction Merchants of Halas #328 15 • Faction Circle of Unseen Hands #223 -15 • Faction Coalition of Tradefolk Underground #336 -15 • Faction Ebon Mask #244 -20 • SummonItem Faded Blue Tunic\* #13512 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02779

**Marton Stringsinger** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Marton_Stringsinger.lua)

NPC candidates 29077

**Inputs** · Hail / mail \| deliver \| interested \| qeynos / interested / deliver \| qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Marton_Stringsinger.lua#L4) \[mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 5 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("qeynos") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Marton_Stringsinger.lua#L6) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 7 | e.message:findi("interested") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Marton_Stringsinger.lua#L8) \[deliver / Qeynos\] · Qeynos, messages, deliver, needs, mail · request, directions, question |
| event\_say · 9 | e.message:findi("deliver") or e.message:findi("qeynos") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Marton_Stringsinger.lua#L10) Tralyn, Marsinger, Qeynos, compensate, troubles, letter, guild, bard · request, directions • SummonItem Bardic Letter (Qeynos) #18153 |

## I02780

**Mils McMarrin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Mils_McMarrin.lua)

NPC candidates 29073

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Mils_McMarrin.lua#L3) Halas, Home, Wolves, North, welcome · directions, greeting |

## I02781

**Murtog MacYee** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Murtog_MacYee.lua)

NPC candidates 29043

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Murtog_MacYee.lua#L3) Greetin's, potions, herbs, fine, i've, sale |

## I02793

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | level \>= 15 and qglobals.Wayfarer == nil and NPC.StartZone == zoneid and eq.is\_lost\_dungeons\_of\_norrath\_enabled() | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/player.lua#L7) Jowra, Wayfarers, Brotherhood, information, discreetly, mysterious, mcgynnall, whispers |

## I02782

**Quillion O-Zinn** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Quillion_O-Zinn.lua)

NPC candidates 29074

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Quillion_O-Zinn.lua#L3) successful, supplies, fishing, looking, gladly · trade · variable |

## I02783

**Renth McLanis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua)

NPC candidates 29024

**Inputs** · assist / search fer the courier \| search for the courier / hail / dangerous matter / hunt the murderer / langseax / dangerous matter \| hunt the murderer \| langseax / assist \| search fer the courier \| search for the courier \| dangerous matter \| hunt the murderer \| langseax

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | player:GetFaction(NPC) \< 6 → e.message:findi("assist") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua#L8) \[search fer the courier\] · Kylan, Danos, Ivan, personally, mcmannus, courier, greater, o'danos · request, directions, question |
| event\_say · 6>9 | player:GetFaction(NPC) \< 6 → e.message:findi("search fer the courier") or e.message:findi("search for the courier") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua#L10) Everfrost, Peaks, Arnis, Ask, Megan, Ivan's, courier, remains, mclish, seek · directions, gratitude, question · variable |
| event\_say · 13>14 | player:GetFaction(NPC) \< 5 → e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua#L15) \[assist Renth\] · Wolves, North, Renth, warriors, problem, assist, strong, maybe · directions, greeting, question · variable |
| event\_say · 13>16 | player:GetFaction(NPC) \< 5 → e.message:findi("dangerous matter") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua#L17) \[hunt the murderer\] · Halas, Paglan, murderer, recently, beneath, copper, couple · hunt, trade, standing, question |
| event\_say · 13>18 | player:GetFaction(NPC) \< 5 → e.message:findi("hunt the murderer") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua#L19) \[any information about the crime / Langseax\] · Twas, Dok, Speak, Ask, Langseax, information, murderer, brother, return, crime · request |
| event\_say · 13>20 | player:GetFaction(NPC) \< 5 → e.message:findi("langseax") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua#L21) Langseax, Tis, one-handed, slashing, balance, crafted, masters |
| event\_say · 23>24 | player:GetFaction(NPC) == 5 → e.message:findi("dangerous matter") or e.message:findi("hunt the murderer") or e.message:findi("langseax") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua#L25) \[gnoll bounty\] · Wolves, North, Lysbith, inquire, bounty, gnoll, speak, trust · directions, standing |
| event\_say · 27>28 | otherwise → e.message:findi("assist") or (e.message:findi("search fer the courier") or e.message:findi("search for the courier")) or e.message:findi("dangerous matter") or e.message:findi("hunt the murderer") or e.message:findi("langseax") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua#L29) Run, Wolves, North, presence, tolerate · directions |
| event\_trade · 36>37 | player:GetFaction(NPC) \< 6 → Box of Remains #13246 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua#L38) \[dangerous matter\] · Kylan, Let's, Twas, negligence, dangerous, foraging, believe, parties • SummonItem pool Purse #17009 \| Wrist Pouch #17001 • GiveCash 1, 0, 0, 0 • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 5 • Faction Merchants of Halas #328 5 • Faction Steel Warriors #311 5 • AddEXP 2000 |
| event\_trade · 36>47 | player:GetFaction(NPC) \< 6 → Barbarian Femur #13249 + Barbarian Jaw #13248 + Barbarian Skull #13247 + Barbarian Rib #13233 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua#L48) \[dangerous matter\] · interested, dangerous, efforts, looked, matter · gratitude · variable • AddEXP 3000 • GiveCash 0, 0, 8, 0 |
| event\_trade · 54>55 | player:GetFaction(NPC) \< 5 → Barbarian Head #12227 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua#L56) Nice, Basil, Langseax, efforts, outcast, always, sorts, glad · variable • Faction Wolves of the North #320 -15 • Faction Shamen of Justice #327 -15 • Faction Merchants of Halas #328 -15 • Faction Steel Warriors #311 -15 • AddEXP 10000 • SummonItem Langseax #5367 |
| event\_trade · 54>64 | player:GetFaction(NPC) \< 5 → Barbarian Head #12225 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Renth_McLanis.lua#L65) Incredible, Paglan, Langseax, Wolves, Tis, Tribunal, attempting, enchanted, warrior's, appears, greater · gratitude • Faction Wolves of the North #320 -20 • Faction Shamen of Justice #327 -20 • Faction Merchants of Halas #328 -20 • Faction Steel Warriors #311 -20 • AddEXP 12000 • GiveCash 0, 0, 0, 4 • SummonItem Langseax of the Wolves #5368 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02784

**Rollian Galothar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Rollian_Galothar.lua)

Empty file. No dialogue inferred.

## I02785

**Shamus Felligan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Shamus_Felligan.lua)

NPC candidates 29060

**Inputs** · Hail / ice goblins / hunt the goblin casters

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("Hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Shamus_Felligan.lua#L11) \[ice goblins\] · Greetin's, Justice, Tribunal, Northmen, Sometimes, executioner, followers, execute, goblins, misled |
| event\_say · 12 | e.message:findi("ice goblins") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Shamus_Felligan.lua#L13) \[hunt the goblin casters\] · They're, community, warriors, casters, goblins, shamans · hunt, directions |
| event\_say · 14 | e.message:findi("hunt the goblin casters") and has\_required\_faction(e) | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Shamus_Felligan.lua#L15) Aye, Justice, spellcasting, condition, necklaces, casters', ability · request, directions |
| event\_trade · 21 | has\_required\_faction(e) and Shattered Caster Beads #13968 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Shamus_Felligan.lua#L22) attempt, justice, lookin', aren't, bright · request • AddEXP 1600 • Faction Merchants of Halas #328 2 • Faction Shamen of Justice #327 2 • Faction Circle of Unseen Hands #223 -3 • Faction Coalition of Tradefolk #229 -3 • Faction Hall of the Ebon Mask #5006 -3 |
| event\_trade · 21>30 | has\_required\_faction(e) and Shattered Caster Beads #13968 → player:Class() == "Shaman" or player:Class() == "Beastlord" | SummonItem pool Spell: Drowsy #15270 \| Spell: Frost Rift #15275 \| Spell: Sicken #15075 \| Spell: Fleeting Fury #15271 \| Spell: Spirit of Bear #15279 \| Spell: Cure Blindness #15212 \| Spell: Spirit Sight #15079 |
| event\_trade · 33 | has\_required\_faction(e) and Caster Beads #13969 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Shamus_Felligan.lua#L34) condition, pristine, thankyou, efforts, exactly · request • AddEXP 6400 • Faction Merchants of Halas #328 6 • Faction Shamen of Justice #327 6 • Faction Circle of Unseen Hands #223 -9 • Faction Coalition of Tradefolk Underground #336 -9 • Faction Hall of the Ebon Mask #5006 -9 |
| event\_trade · 33>42 | has\_required\_faction(e) and Caster Beads #13969 → player:Class() == "Shaman" or player:Class() == "Beastlord" | SummonItem Gavel of Justice #6028 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02786

**Shanis MacDarren** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Shanis_MacDarren.lua)

NPC candidates 29090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Frost-Covered Note #36003 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Shanis_MacDarren.lua#L10) protection, freezing, joining, hoping, wisdom · request • SummonItem Furless Bearskin Tunic\* #36009 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02787

**Skoni** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Skoni.lua)

NPC candidates 29022

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Skoni.lua#L3) looking, welcome, sketch · directions, greeting · variable |

## I02788

**Soulbinder Jarle** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Soulbinder_Jarle.lua)

NPC candidates 29076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02789

**Teria O-Danos** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Teria_O-Danos.lua)

NPC candidates 29035

**Inputs** · hail / lion roast / lion meat shipment / lion delight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Teria_O-Danos.lua#L4) \[lion roast\] · expensive, hungrry, suggest, foods, roast · trade, question |
| event\_say · 6 | e.message:findi("lion roast") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Teria_O-Danos.lua#L7) \[pick up me lion meat shipment\] · Tis, Lion, Plains, Karana, presently, searching, shipments, specialty, strangers |
| event\_say · 9 | e.message:findi("lion meat shipment") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Teria_O-Danos.lua#L10) \[pick up the lion meat shipment for Halas\] · Plains, Karana, Search, Northman, Clan, Speak, Einhorst, Halas, chieftain, mcmannus, shipment, fishing, forward · request, directions, trade |
| event\_say · 12 | e.message:findi("lion delight") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Teria_O-Danos.lua#L13) \[lion roast\] · Unfortunately, wonderful, instead, suggest, tasting, roast · question |
| event\_trade · 19 | Lion Meat Shipment #13961 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Teria_O-Danos.lua#L20) \[Lion Delight\] · Halas, Lion, Delight, delicacies, completed, ourselves, wonderful, climates · request, gratitude • SummonItem Lion Delight #12221 · 1 • GiveCash 0, 0, 3, 0 • Faction Merchants of Halas #328 5 • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 5 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02790

**Thadres Thyme** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Thadres_Thyme.lua)

NPC candidates 29013

**Inputs** · hail / what journey / brother / what diary \| what about his diary / what pages

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Thadres_Thyme.lua#L4) \[journey\] · Especially, Qeynos, believe, journey, wearing, really, cold · directions, greeting · variable |
| event\_say · 5 | e.message:findi("what journey") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Thadres_Thyme.lua#L6) \[brother / diary\] · Norrath, traveling, attacked, remember, beloved, brewing · conflict |
| event\_say · 7 | e.message:findi("brother") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Thadres_Thyme.lua#L8) Delius, Thyme, brother, forgive, letting, someone, myself · directions, question · variable |
| event\_say · 9 | e.message:findi("what diary") or e.message:findi("what about his diary") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Thadres_Thyme.lua#L10) \[pages\] · Sadly, connections, brother, looking, missing, diary · question |
| event\_say · 11 | e.message:findi("what pages") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Thadres_Thyme.lua#L12) Everfrost, Mountains, remaining, searching, insanity, believe, brother |
| event\_trade · 18 | Delius Thyme's Diary Pg. 74 #18136 + Delius Thyme's Diary Pg. 75 #18137 + Delius Thyme's Diary Pg. 76 #18138 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Thadres_Thyme.lua#L19) Delius, brewing, brother, recipes, insane, smile · gratitude, standing, question • SummonItem Garsen's Brewing List #18139 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02791

**Waltor Felligan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Waltor_Felligan.lua)

NPC candidates 29058

**Inputs** · Hail / cure disease / bind wounds / cure poison / assist in gathering fungus / cure disease \| bind wounds \| cure poison \| assist in gathering fungus

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Waltor_Felligan.lua#L7) \[bind wounds / cure disease / cure poison / assist in gathering fungus\] · Halas, gathering, resident, disease, talents, assist · greeting |
| event\_say · 8>9 | player:GetFaction(NPC) \< 6 → e.message:findi("cure disease") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Waltor_Felligan.lua#L10) Two, quantities, fungus, malady, needed, small |
| event\_say · 8>11 | player:GetFaction(NPC) \< 6 → e.message:findi("bind wounds") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Waltor_Felligan.lua#L12) Tribunal, tribute, amount, wounds, coins, bind · trade |
| event\_say · 8>13 | player:GetFaction(NPC) \< 6 → e.message:findi("cure poison") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Waltor_Felligan.lua#L14) unfortunate, mammoth, needing, poison, steaks |
| event\_say · 8>15 | player:GetFaction(NPC) \< 6 → e.message:findi("assist in gathering fungus") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Waltor_Felligan.lua#L16) Oftentimes, Don't, spiderlings, practices, tasteless, snacking, valuable · request, directions, gratitude • SummonItem Empty Jar #17946 |
| event\_say · 19>20 | otherwise → e.message:findi("cure disease") or e.message:findi("bind wounds") or e.message:findi("cure poison") or e.message:findi("assist in gathering fungus") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Waltor_Felligan.lua#L21) Shamans, Justice, chance, dinnae, scales, favor, best |
| event\_trade · 28 | Jar of Fungus #13966 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Waltor_Felligan.lua#L30) Aye, Holana, Tis, Allow, difficult, service, shamans, talents, filled · request, gratitude, standing • SummonItem pool Spell: Cure Poison #15203 \| Spell: Endure Fire #15224 \| Spell: Feet like Cat #15269 \| Spell: Drowsy #15270 \| Spell: Fleeting Fury #15271 \| Spell: Frost Rift #15275 \| Spell: Gate #15036 \| Spell: Sicken #15075 • Faction Shamen of Justice #327 10 • Faction Merchants of Halas #328 10 • Faction Circle of Unseen Hands #223 -30 • Faction Coalition of Tradefolk Underground #336 -30 • Faction Ebon Mask #244 -30 • GiveCash 0, 0, 9, 0 • AddEXP 50 |
| event\_trade · 39 | gold 10 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Waltor_Felligan.lua#L40) Tribunal, Yer, balanced, scales, spoken, saved, body • CastSpell 17, player.ID |
| event\_trade · 43 | Mammoth Steaks #13445 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Waltor_Felligan.lua#L46) Tribunal, Yer, balanced, scales, spoken, saved, body • CastSpell 203, player.ID |
| event\_trade · 47 | Wooly Fungus #13967 + Wooly Fungus #13967 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Waltor_Felligan.lua#L48) Tribunal, Yer, balanced, scales, spoken, saved, body • CastSpell 213, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02792

**Ysanna MacGibbon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Ysanna_MacGibbon.lua)

NPC candidates 29070

**Inputs** · gnoll fur

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 6 | e.signal == 1 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Ysanna_MacGibbon.lua#L7) \[gnoll fur\] · Northmen, insulator, leathers, probably, against, mammoth · directions, question |
| event\_say · 12 | e.message:findi("gnoll fur") and player:GetFaction(NPC) \< 6 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Ysanna_MacGibbon.lua#L13) tailored, together, yourself, product, asking · request, directions |
| event\_trade · 19 | player:GetFaction(NPC) \< 6 and Patched Gnoll Fur Bundle #1330 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/halas/Ysanna_MacGibbon.lua#L20) effort, reward, small, done · gratitude • AddEXP 125 • GiveCash 0, 3, 0, 1 • Faction Rogues of the White Rose #305 5 • SummonItem Fang of the Wolf #1349 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

