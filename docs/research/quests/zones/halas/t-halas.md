# Halas · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Adon McMarrin](#t01556) · [Alec McMarrin](#t01557) · [Andres McMarrin](#t01558) · [April](#t01559) · [Arantir Karondor](#t01560) · [Brandyn McDonald](#t01561) · [Cappi McTarnigal](#t01562) · [Cian McMarrin](#t01563) · [Cindl](#t01564) · [Clovan McMarrin](#t01565) · [Dargon](#t01566) · [Dargon McPherson](#t01567) · [Dok](#t01568) · [Dom McMarrin](#t01569) · [Dun McDowell](#t01570) · [Elyn Connoy](#t01571) · [Field Priest Keven](#t01555) · [Garn McMarrin](#t01572) · [Gorth Bearsoul](#t01573) · [Greta Terrilon](#t01574) · [Hetie McDonald](#t01575) · [Holana Oleary](#t01576) · [Hoyce MacTaegan](#t01577) · [Jinkus Felligan](#t01578) · [Kevan McPherson](#t01579) · [Kylan O-Danos](#t01580) · [Lakgara the Righteous](#t01581) · [Lish McMarrin](#t01582) · [Lysbith McNaff](#t01583) · [Maggie Shawnasy](#t01584) · [Margyn McCann](#t01585) · [Marton Stringsinger](#t01586) · [Mils McMarrin](#t01587) · [Murtog MacYee](#t01588) · [Nal McMarrin](#t01589) · [Oli McMarrin](#t01590) · [Quillion O-Zinn](#t01591) · [Renth McLanis](#t01592) · [Shamus Felligan](#t01593) · [Skoni](#t01594) · [Soulbinder Jarle](#t01595) · [Teria O-Danos](#t01596) · [Thadres Thyme](#t01597) · [Waltor Felligan](#t01598) · [Ysanna MacGibbon](#t01599)

## T01556

**Adon McMarrin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Adon_McMarrin.lua)

NPC candidates 29034

**Inputs** · hail / bank / shaman guild / warrior guild / rogue guild / dock / who.\* shaman / who.\* rogue / wolves / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Adon_McMarrin.lua#L3) Halas, destination, travelers, resident, finding, insure · greeting · variable |
| event\_say · 4 | e.message:findi("bank") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Adon_McMarrin.lua#L5) Follow, lead • move\_to 122, 193, 6, 213, false |
| event\_say · 7 | e.message:findi("shaman guild") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Adon_McMarrin.lua#L8) Follow, lead • move\_to 332, 330, 4, 59, false |
| event\_say · 10 | e.message:findi("warrior guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Adon_McMarrin.lua#L11) Follow, lead • move\_to -422, 483, 4, 0, false |
| event\_say · 13 | e.message:findi("rogue guild") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Adon_McMarrin.lua#L14) Follow, lead • move\_to 153, 273, 9, 64, false |
| event\_say · 16 | e.message:findi("dock") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Adon_McMarrin.lua#L17) Follow, lead • move\_to 8, -17, 4, 128, false |
| event\_say · 19 | e.message:findi("who.\* shaman") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Adon_McMarrin.lua#L20) Shamans, Justice, Tribunal, search, serve, defy, laws |
| event\_say · 21 | e.message:findi("who.\* rogue") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Adon_McMarrin.lua#L22) Rogues, White, Rose, Halas, residents, respect, viewed, loyal, city |
| event\_say · 23 | e.message:findi("wolves") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Adon_McMarrin.lua#L24) Wolves, North, Becoming, Wolve, comprise, visitors, warriors, highest, purpose · directions |
| event\_say · 25 | e.message:findi("gnoll") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Adon_McMarrin.lua#L26) Blackburrow, Peaks, Everfrost, remove, vermin, speak, duty |

## T01557

**Alec McMarrin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Alec_McMarrin.lua)

NPC candidates 29031

**Inputs** · hail / bank / shaman guild / warrior guild / rogue guild / dock / who.\* shaman / who.\* rogue / wolves / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Alec_McMarrin.lua#L3) Halas, destination, travelers, resident, finding, insure · greeting · variable |
| event\_say · 4 | e.message:findi("bank") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Alec_McMarrin.lua#L5) Follow, lead • move\_to 122, 193, 6, 213, false |
| event\_say · 7 | e.message:findi("shaman guild") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Alec_McMarrin.lua#L8) Follow, lead • move\_to 332, 330, 4, 59, false |
| event\_say · 10 | e.message:findi("warrior guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Alec_McMarrin.lua#L11) Follow, lead • move\_to -422, 483, 4, 0, false |
| event\_say · 13 | e.message:findi("rogue guild") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Alec_McMarrin.lua#L14) Follow, lead • move\_to 153, 273, 9, 64, false |
| event\_say · 16 | e.message:findi("dock") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Alec_McMarrin.lua#L17) Follow, lead • move\_to 8, -17, 4, 128, false |
| event\_say · 19 | e.message:findi("who.\* shaman") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Alec_McMarrin.lua#L20) Shamans, Justice, Tribunal, search, serve, defy, laws |
| event\_say · 21 | e.message:findi("who.\* rogue") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Alec_McMarrin.lua#L22) Rogues, White, Rose, Halas, residents, respect, viewed, loyal, city |
| event\_say · 23 | e.message:findi("wolves") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Alec_McMarrin.lua#L24) Wolves, North, Becoming, Wolve, comprise, visitors, warriors, highest, purpose · directions |
| event\_say · 25 | e.message:findi("gnoll") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Alec_McMarrin.lua#L26) Blackburrow, Peaks, Everfrost, remove, vermin, speak, duty |

## T01558

**Andres McMarrin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Andres_McMarrin.lua)

NPC candidates 29032

**Inputs** · hail / bank / shaman guild / warrior guild / rogue guild / dock / who.\* shaman / who.\* rogue / wolves / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Andres_McMarrin.lua#L3) Halas, destination, travelers, resident, finding, insure · greeting · variable |
| event\_say · 4 | e.message:findi("bank") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Andres_McMarrin.lua#L5) Follow, lead • move\_to 122, 193, 6, 213, false |
| event\_say · 7 | e.message:findi("shaman guild") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Andres_McMarrin.lua#L8) Follow, lead • move\_to 332, 330, 4, 59, false |
| event\_say · 10 | e.message:findi("warrior guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Andres_McMarrin.lua#L11) Follow, lead • move\_to -422, 483, 4, 0, false |
| event\_say · 13 | e.message:findi("rogue guild") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Andres_McMarrin.lua#L14) Follow, lead • move\_to 153, 273, 9, 64, false |
| event\_say · 16 | e.message:findi("dock") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Andres_McMarrin.lua#L17) Follow, lead • move\_to 8, -17, 4, 128, false |
| event\_say · 19 | e.message:findi("who.\* shaman") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Andres_McMarrin.lua#L20) Shamans, Justice, Tribunal, search, serve, defy, laws |
| event\_say · 21 | e.message:findi("who.\* rogue") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Andres_McMarrin.lua#L22) Rogues, White, Rose, Halas, residents, respect, viewed, loyal, city |
| event\_say · 23 | e.message:findi("wolves") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Andres_McMarrin.lua#L24) Wolves, North, Becoming, Wolve, comprise, visitors, warriors, highest, purpose · directions |
| event\_say · 25 | e.message:findi("gnoll") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Andres_McMarrin.lua#L26) Blackburrow, Peaks, Everfrost, remove, vermin, speak, duty |

## T01559

**April** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/April.lua)

NPC candidates 29020

**Inputs** · Hail / wares

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/April.lua#L3) Care, weapon, maker, molds, wares, view · greeting, question · variable • DoAnim 29 |
| event\_say · 5 | e.message:findi("wares") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/April.lua#L6) Simply, Weapons, necessary, pole-arms, smithing, pommels, require |

## T01560

**Arantir Karondor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Arantir_Karondor.lua)

NPC candidates 29089

**Inputs** · hail / story / Sylen Tyrn / Demunir Scry / gnome \| wizepicA \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ArantirDepop", 640000 |
| event\_say · 8>9 | e.message:findi("hail") → qglobals\["wizepicB"\] == "1" | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Arantir_Karondor.lua#L10) combine, possess, items, three, i'll · request, question |
| event\_say · 8>13 | e.message:findi("hail") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Arantir_Karondor.lua#L14) Seek, Challice, anything, require, return, named, woman · request, directions • SummonCursorItem Arantir's Ring #14334 |
| event\_say · 17 | e.message:findi("story") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Arantir_Karondor.lua#L18) Solusek, Norrath, Sylen, Tyrn, Demunir, Scry, followers, receiving, believed, dominate, realized |
| event\_say · 19 | e.message:findi("Sylen Tyrn") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Arantir_Karondor.lua#L20) Sylen, Because, Search, intelligent, specialized, midflight, believed, captured · directions |
| event\_say · 21 | e.message:findi("Demunir Scry") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Arantir_Karondor.lua#L22) Demunir, Hearing, While, Believing, Solusek, Demunir's, unfortunately, undiscovered, destructive, immediately, intelligent · request |
| event\_say · 23 | e.message:findi("gnome") and qglobals\["wizepicA"\] == "1" | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Arantir_Karondor.lua#L24) Old, Stewpot, experiments, unfortunate, diminished, brother's, explosion · request • SummonCursorItem Note from Arantir #18169 • Faction Truespirit #404 30 • depop |
| event\_trade · 35 | Blue Crystal Staff #14337 + Gnarled Staff #14338 + Staff of Gabstik #14339 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Arantir_Karondor.lua#L36) Solomen, contains, deliver, helped, intact, reward · request, gratitude, standing • QuestReward Magically Sealed Bag #14340 · XP 0 · coin 0c 0s 0g 0p • delete\_global "wizepicA" • delete\_global "wizepicB" |
| event\_trade · 40 | Arantir's Ring #14335 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Arantir_Karondor.lua#L41) greatest, beyond, failed, powers, heart · question • set\_global "wizepicA", "1", 1, "F" • stop\_timer "ArantirDepop" • set\_timer "ArantirDepop", 640000 |
| event\_trade · 45 | Note to Arantir #18168 | delete\_global "wizepicA" • set\_global "wizepicB", "1", 1, "F" • stop\_timer "ArantirDepop" • set\_timer "ArantirDepop", 640000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "ArantirDepop" |
| event\_timer · - | — | depop |

## T01561

**Brandyn McDonald** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Brandyn_McDonald.lua)

NPC candidates 29039

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Brandyn_McDonald.lua#L3) several, whiskey, bones, brews, color · variable • DoAnim 29 |

## T01562

**Cappi McTarnigal** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cappi_McTarnigal.lua)

NPC candidates 29071

**Inputs** · Hail / member of the white rose

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cappi_McTarnigal.lua#L3) \[member of the White Rose\] · White, Rose, respectable, honest, member, rogues, floor · greeting · variable |
| event\_say · 4>5 | e.message:findi("member of the white rose") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cappi_McTarnigal.lua#L6) Halas, Rogues, White, Rose, Six, Hammers, Clan, respectable, otherwise, caravan, loyalty, mammoth · request, directions • signal Ysanna\_MacGibbon · 29070, 1 |
| event\_say · 4>8 | e.message:findi("member of the white rose") → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cappi_McTarnigal.lua#L9) respectable, donation, reward · gratitude |
| event\_trade · 16 | player:GetFactionValue(NPC) \>= 0 and Mammoth Calf Hide #5243 + Mammoth Calf Hide #5243 + Mammoth Calf Hide #5243 + Mammoth Calf Hide #5243 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cappi_McTarnigal.lua#L17) respectable, believed, promised, returned, already · question • Faction Rogues of the White Rose #305 5 • QuestReward pool Black Wolf Armplates #5238 \| Black Wolf Bracers #5239 \| Black Wolf Boots #5242 \| Black Wolf Cape #5236 \| Black Wolf Collar #5233 \| Black Wolf Crown #5231 \| Black Wolf Gloves #5240 \| Black Wolf Legplates #5241 \| Black Wolf Mail #5234 \| Black Wolf Mask #5232 \| Black Wolf Pauldrons #5235 \| Black Wolf Waistband #5237 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01563

**Cian McMarrin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cian_McMarrin.lua)

NPC candidates 29033

**Inputs** · hail / bank / shaman guild / warrior guild / rogue guild / dock / who.\* shaman / who.\* rogue / wolves / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cian_McMarrin.lua#L3) Halas, destination, travelers, resident, finding, insure · greeting · variable |
| event\_say · 4 | e.message:findi("bank") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cian_McMarrin.lua#L5) Follow, lead • move\_to 122, 193, 6, 213, false |
| event\_say · 7 | e.message:findi("shaman guild") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cian_McMarrin.lua#L8) Follow, lead • move\_to 332, 330, 4, 59, false |
| event\_say · 10 | e.message:findi("warrior guild") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cian_McMarrin.lua#L11) Follow, lead • move\_to -422, 483, 4, 0, false |
| event\_say · 13 | e.message:findi("rogue guild") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cian_McMarrin.lua#L14) Follow, lead • move\_to 153, 273, 9, 64, false |
| event\_say · 16 | e.message:findi("dock") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cian_McMarrin.lua#L17) Follow, lead • move\_to 8, -17, 4, 128, false |
| event\_say · 19 | e.message:findi("who.\* shaman") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cian_McMarrin.lua#L20) Shamans, Justice, Tribunal, search, serve, defy, laws |
| event\_say · 21 | e.message:findi("who.\* rogue") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cian_McMarrin.lua#L22) Rogues, White, Rose, Halas, residents, respect, viewed, loyal, city |
| event\_say · 23 | e.message:findi("wolves") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cian_McMarrin.lua#L24) Wolves, North, Becoming, Wolve, comprise, visitors, warriors, highest, purpose · directions |
| event\_say · 25 | e.message:findi("gnoll") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cian_McMarrin.lua#L26) Blackburrow, Peaks, Everfrost, remove, vermin, speak, duty |

## T01564

**Cindl** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cindl.lua)

NPC candidates 29052

**Inputs** · hail / extra hides / second job / mammoth hide parchment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cindl.lua#L3) \[extra hides\] · Everfrost, Leather, fashioned, specialty, welcome, always, beasts · greeting |
| event\_say · 4 | e.message:findi("extra hides") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cindl.lua#L5) Tattered, Armor, Polar, Bear, Skin, wrestle, hunter, every, offer, skins |
| event\_say · 6 | e.message:findi("second job") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cindl.lua#L7) Wrath, Orc, Wristbands, Apparently, Rawhide, Tunic, Leggings, Leather, Gloves, Two, bringing, lifeless, troopers, warriors · directions, gratitude |
| event\_say · 8 | eq.is\_the\_ruins\_of\_kunark\_enabled() and e.message:findi("mammoth hide parchment") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cindl.lua#L9) Jinkus, Tribunal, parchment, donation, mammoth, posters, charge • SummonCursorItem Mammoth Hide Parchment #12621 |
| event\_trade · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cindl.lua#L16) wristbands, reward, wrath, i've · gratitude |
| event\_trade · 18 | Polar Bear Skin #13761 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cindl.lua#L19) \[second job\] · apprreciated, troubles, accept, return, second · request, trade, question • Faction Merchants of Halas #328 5 • Faction Wolves of the North #320 3 • Faction Shamen of Justice #327 3 • QuestReward pool Large Tattered Belt #2131 \| Large Tattered Gloves #2134 \| Large Tattered Gorget #2127 \| Large Tattered Mask #2126 \| Large Tattered Shoulderpads #2129 \| Large Tattered Skullcap #2125 \| Large Tattered Wristbands #2133 · XP 1000 · coin 0c 0s math.random(5)g 0p |
| event\_trade · 25 | Wrath Orc Wristbands #12223 + Wrath Orc Wristbands #12223 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Cindl.lua#L26) Fine, fashioned, accept, hunter, reward, item · gratitude • Faction Merchants of Halas #328 10 • Faction Wolves of the North #320 7 • Faction Shamen of Justice #327 7 • QuestReward pool Large Leather Gloves #2034 \| Large Raw-hide Leggings #2171 \| Large Raw-hide Tunic #2164 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01565

**Clovan McMarrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Clovan_McMarrin.lua)

NPC candidates 29064

**Inputs** · hail / shaman / rogue / wolves / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Clovan_McMarrin.lua#L3) Halas, Home, Wolves, North, welcome · directions, greeting |
| event\_say · 4 | e.message:findi("shaman") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Clovan_McMarrin.lua#L5) Shamans, Justice, Tribunal, search, serve, defy, laws |
| event\_say · 6 | e.message:findi("rogue") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Clovan_McMarrin.lua#L7) Rogues, White, Rose, Halas, residents, respect, viewed, loyal, city |
| event\_say · 8 | e.message:findi("wolves") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Clovan_McMarrin.lua#L9) Wolves, North, Becoming, Wolve, comprise, visitors, warriors, highest, purpose · directions |
| event\_say · 10 | e.message:findi("gnoll") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Clovan_McMarrin.lua#L11) Blackburrow, Peaks, Everfrost, remove, vermin, speak, duty |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01566

**Dargon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon.lua)

NPC candidates 29000

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon.lua#L3) components, interest, research · greeting, question · variable |
| event\_trade · 9 | Ro's Breath #14331 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon.lua#L10) Camin, discovered, recognized, presence, people, worked • unique\_spawn Arantir\_Karondor · 29089, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · 14 | Arantir's Ring #14335 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon.lua#L15) greatest, beyond, failed, powers, heart · question • unique\_spawn Arantir\_Karondor · 29089, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "wizepicA", "1", 1, "F" • depop\_with\_timer |
| event\_trade · 20 | Note to Arantir #18168 | unique\_spawn Arantir\_Karondor · 29089, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "wizepicB", "1", 1, "F" • delete\_global "wizepicA" • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01567

**Dargon McPherson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon_McPherson.lua)

NPC candidates 29055

**Inputs** · Hail / warrior o' the Wolves / deliver an elixir to young warriors

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon_McPherson.lua#L3) \[warrior o' the Wolves\] · Wolves, approach, trainer, warrior, assume, meself · greeting, question · variable |
| event\_say · 4>5 | e.message:findi("warrior o' the Wolves") → player:GetFaction(NPC) \< 5 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon_McPherson.lua#L6) \[deliver an elixir to young warriors\] · Aye, Wolves, North, Lately, Kylan's, Nor, Everfrrost, Everfrost, allowing, methinks, warriors, amongst, deliver · request, directions, conflict, question |
| event\_say · 4>7 | e.message:findi("warrior o' the Wolves") → player:GetFaction(NPC) == 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon_McPherson.lua#L8) \[gnoll bounty\] · Wolves, North, Lysbith, inquire, bounty, gnoll, speak, trust · directions, standing |
| event\_say · 4>9 | e.message:findi("warrior o' the Wolves") → player:GetFaction(NPC) \> 5 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon_McPherson.lua#L10) Run, Wolves, North, presence, tolerate · directions |
| event\_say · 12>13 | e.message:findi("deliver an elixir to young warriors") → player:GetFaction(NPC) \< 5 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon_McPherson.lua#L14) Ach, Everfrost, Peaks, Talin, Donal, Don't, instruct, o'donal, bottle, elixir, return · request, directions, gratitude, conflict • SummonCursorItem Full Bottle of Elixir #13241 |
| event\_say · 12>16 | e.message:findi("deliver an elixir to young warriors") → player:GetFaction(NPC) == 5 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon_McPherson.lua#L17) \[gnoll bounty\] · Wolves, North, Lysbith, inquire, bounty, gnoll, speak, trust · directions, standing |
| event\_say · 12>18 | e.message:findi("deliver an elixir to young warriors") → player:GetFaction(NPC) \> 5 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon_McPherson.lua#L19) Run, Wolves, North, presence, tolerate · directions |
| event\_trade · 26 | player:GetFaction(NPC) \< 5 and Empty Bottle of Elixir #13245 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dargon_McPherson.lua#L27) worthless, foraging, warriors, parties, warrior · request • Faction Wolves of the North #320 5 • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Steel Warriors #311 1 • QuestReward pool Leather Boots #2012 \| Wrist Pouch #17001 \| Copper Band #10004 \| Turquoise #10017 \| Tattered Cloth Sandal #1038 \| Lapis Lazuli #10016 \| Corroded Buckler #13877 \| Large Patchwork Pants #2135 \| Rusty Dagger #7007 \| Throwing Axe #8008 \| Bead Necklace #10009 \| Ration #13007 \| Rusty Axe #5014 \| Small Lantern #13003 \| Bl |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01568

**Dok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dok.lua)

NPC candidates 29030

**Inputs** · hail / cigar / collect the wax / any information about the crime / clan mcmannus / sweaty shirt / tundra jack / candle of bravery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dok.lua#L3) \[cigar\] · Fine, searchin', findin', welcome, cigar, won't · greeting · variable |
| event\_say · 4 | e.message:findi("cigar") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dok.lua#L5) \[collect the wax\] · candle-makin's, couldn't, creation, switched, callin' · request |
| event\_say · 6 | e.message:findi("collect the wax") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dok.lua#L7) Grreatt, Head, honeycombs, honeycomb, carrying, combine, special · request, directions • SummonCursorItem Empty Jar #17958 |
| event\_say · 9 | e.message:findi("any information about the crime") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dok.lua#L10) \[Clan McMannus / searching for the fugitive\] · Aye, Methinks, Clan, searching, fugitive, happened, mcmannus, summoned · directions, standing |
| event\_say · 11 | e.message:findi("clan mcmannus") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dok.lua#L12) Clan, Council, Halas, Western, Plains, Karana, instructed, materials, mcmannus, regions, supply · standing |
| event\_say · 13 | e.message:findi("sweaty shirt") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dok.lua#L14) \[Tundra Jack\] · Tundra, Jack, Iceberg, wantin', bought, collar, longer, smelly · question |
| event\_say · 15 | e.message:findi("tundra jack") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dok.lua#L16) Tundra, Jack, Everfrost, frozen, guess, let's · directions, question |
| event\_say · 17 | e.message:findi("candle of bravery") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dok.lua#L18) Candle, Bravery, Underfoot, candlestick, honeycomb, pieces, pouch, i'll |
| event\_trade · 24 | Full Honeycomb Jar #12222 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dok.lua#L25) Everburn, Candle, candles, magic, call, hope, work • Faction Merchants of Halas #328 25 • Faction Wolves of the North #320 18 • Faction Shamen of Justice #327 18 • QuestReward Everburn Candle #12220 · XP 250 · coin 0c 0s 0g 1p |
| event\_trade · 31 | Foot of Candlestick #12275 + Stem of Candlestick #12276 + Soil of Underfoot #12282 + Honeycomb #13953 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dok.lua#L32) Candle, Bravery • Faction Merchants of Halas #328 5 • Faction Wolves of the North #320 3 • Faction Shamen of Justice #327 3 • QuestReward Candle of Bravery #12277 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01569

**Dom McMarrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dom_McMarrin.lua)

**Inputs** · hail / shaman / rogue / wolves / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dom_McMarrin.lua#L3) Halas, Home, Wolves, North, welcome · directions, greeting |
| event\_say · 4 | e.message:findi("shaman") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dom_McMarrin.lua#L5) Shamans, Justice, Tribunal, search, serve, defy, laws |
| event\_say · 6 | e.message:findi("rogue") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dom_McMarrin.lua#L7) Rogues, White, Rose, Halas, residents, respect, viewed, loyal, city |
| event\_say · 8 | e.message:findi("wolves") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dom_McMarrin.lua#L9) Wolves, North, Becoming, Wolve, comprise, visitors, warriors, highest, purpose · directions |
| event\_say · 10 | e.message:findi("gnoll") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dom_McMarrin.lua#L11) Blackburrow, Peaks, Everfrost, remove, vermin, speak, duty |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01570

**Dun McDowell** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dun_McDowell.lua)

NPC candidates 29069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | A tattered note #18762 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Dun_McDowell.lua#L4) White, Rose, member, let's, takes, train, ye've · question • Faction Rogues of the White Rose #305 100 • QuestReward Torn White Tunic\* #13513 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01571

**Elyn Connoy** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Elyn_Connoy.lua)

NPC candidates 29068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Elyn_Connoy.lua#L3) greeting · variable • DoAnim 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01555

**Field Priest Keven** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/%23Field_Priest_Keven.lua)

NPC candidates 29016

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | A tattered note #18847 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/%23Field_Priest_Keven.lua#L4) Wear, Field, Priest, Tribunal, Talk, Hoyce, recognize, spiritual, brothers, control, justice · greeting, conflict · variable • Faction Shamen of Justice #327 15 • Faction Merchants of Halas #328 2 • Faction Circle of Unseen Hands #223 -2 • Faction Coalition of Tradefolk Underground #336 -2 • Faction Ebon Mask #244 -3 • QuestReward Soiled Gray Tunic\* #13574 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01572

**Garn McMarrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Garn_McMarrin.lua)

**Inputs** · hail / shaman / rogue / wolves / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Garn_McMarrin.lua#L3) Halas, Home, Wolves, North, welcome · directions, greeting |
| event\_say · 4 | e.message:findi("shaman") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Garn_McMarrin.lua#L5) Shamans, Justice, Tribunal, search, serve, defy, laws |
| event\_say · 6 | e.message:findi("rogue") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Garn_McMarrin.lua#L7) Rogues, White, Rose, Halas, residents, respect, viewed, loyal, city |
| event\_say · 8 | e.message:findi("wolves") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Garn_McMarrin.lua#L9) Wolves, North, Becoming, Wolve, comprise, visitors, warriors, highest, purpose · directions |
| event\_say · 10 | e.message:findi("gnoll") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Garn_McMarrin.lua#L11) Blackburrow, Peaks, Everfrost, remove, vermin, speak, duty |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01573

**Gorth Bearsoul** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Gorth_Bearsoul.lua)

NPC candidates 29012

**Inputs** · Hail / sorrow / money

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Gorth_Bearsoul.lua#L3) potions, yerself, better, bother, makin' · greeting, question |
| event\_say · 4 | e.message:findi("sorrow") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Gorth_Bearsoul.lua#L5) \[money\] · Ach, Indifferent, enchanted, actions, require, better, intent · trade, question |
| event\_say · 6 | e.message:findi("money") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Gorth_Bearsoul.lua#L7) Suren, 500, Hard, didnae, potion, coins, needn, free · request, trade, question |
| event\_trade · 14 | platinum 50 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Gorth_Bearsoul.lua#L15) See source • QuestReward Potion of Sorrow #7113 · XP 50 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01574

**Greta Terrilon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Greta_Terrilon.lua)

NPC candidates 29036

**Inputs** · some ink

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | eq.is\_the\_ruins\_of\_kunark\_enabled() and e.message:findi("some ink") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Greta_Terrilon.lua#L3) Jinkus, Tribunal, donation, pigment, special, charge, church • SummonCursorItem Vial of Datura Ink #12619 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01575

**Hetie McDonald** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hetie_McDonald.lua)

NPC candidates 29038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hetie_McDonald.lua#L3) purchase, welcome, things, tundra, head · greeting, question · variable |
| event\_trade · 10 | Full Muffin Crate #1839 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hetie_McDonald.lua#L11) business, pleasure, promised, exactly, muffins • Faction Merchants of Halas #328 2 • Faction Wolves of the North #320 1 • Faction Shamen of Justice #327 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 16 | Bag of Bread Loaves #1838 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hetie_McDonald.lua#L17) Fresh, straightaway, promised, payment, shelves, bread · gratitude • Faction Merchants of Halas #328 4 • Faction Wolves of the North #320 3 • Faction Shamen of Justice #327 3 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01576

**Holana Oleary** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Holana_Oleary.lua)

NPC candidates 29027

**Inputs** · hail / jinkus sent me / directions

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Holana_Oleary.lua#L3) Hmph, planning · greeting, trade, question • signal Murtog\_MacYee · 29043, 1 |
| event\_say · 5>6 | e.message:findi("jinkus sent me") → player:GetFactionValue(NPC) \>= 100 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Holana_Oleary.lua#L7) \[need directions to Clan McMannus\] · Einhorst, Clan, Plains, Karana, directions, mcmannus', mcmannus, remember, returned · request, question • SummonCursorItem A tattered note #18831 |
| event\_say · 5>9 | e.message:findi("jinkus sent me") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Holana_Oleary.lua#L10) Shamans, Justice, criminal, devotion, prrove, ye're, ye've |
| event\_say · 5>11 | e.message:findi("jinkus sent me") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Holana_Oleary.lua#L12) Shamans, Justice, chance, dinnae, scales, favor, best |
| event\_say · 14 | e.message:findi("directions") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Holana_Oleary.lua#L15) Everfrost, Peaks, Blackburrow, Qeynos, Hills, Plains, Karana, horizon, pathway, follow, splits, toward · directions |
| event\_trade · 21>25 | Karana Clover Shipment #13962 → rewardr \< 4 | [L33 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Holana_Oleary.lua#L33) Spirit, Bear |
| event\_trade · 21 | Karana Clover Shipment #13962 | [L66 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Holana_Oleary.lua#L66) Shamans, Justice, collecting, commanded, physical, nothing, remain · request, gratitude · variable • Faction Shamen of Justice #327 10 • Faction Merchants of Halas #328 1 • Faction Circle of Unseen Hands #223 -1 • Faction Coalition of Tradefolk Underground #336 -1 • Faction Hall of the Ebon Mask #5009 -2 • QuestReward Polar Bear Cloak #2912 · XP 1600 · coin math.random(0,9)c math.random(0,9)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01577

**Hoyce MacTaegan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua)

NPC candidates 29011

**Inputs** · hail / keven / the land / fight / challenge / favor \| willing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L3) \[Keven\] · Keven, brother, send · greeting, question |
| event\_say · 4>5 | e.message:findi("keven") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L6) Everfrost, White, Wolf, Skin, surroundings, successful, wilderness, important, continue · request, hunt |
| event\_say · 4>7 | e.message:findi("keven") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L8) Hmmm, believe |
| event\_say · 10>11 | e.message:findi("the land") → player:GetFactionValue(NPC) \>= 100 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L12) Silk, Thread, Large, Tattered, Skullcap, wilderness, available, materials, creation, yourself · request, directions, gratitude |
| event\_say · 10>13 | e.message:findi("the land") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L14) Hmmm, believe |
| event\_say · 16>17 | e.message:findi("fight") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L18) That's, Goblin, Ice, Necklaces, constant, against, enemies, goblins, justice · request, gratitude, conflict |
| event\_say · 16>19 | e.message:findi("fight") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L20) Hmmm, believe |
| event\_say · 22>23 | e.message:findi("challenge") → player:GetFactionValue(NPC) \>= 100 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L24) Blackburrow, Gnoll, Fang, Giant, Snake, Hunting, Bow, accursed, retrieve, suitable, yourself, against · request, directions |
| event\_say · 22>25 | e.message:findi("challenge") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L26) Hmmm, believe |
| event\_say · 28>29 | e.message:findi("favor") or e.message:findi("willing") → player:GetFactionValue(NPC) \>= 100 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L30) Aside, Everfrost, Wrath, Orc, Wristband, Surely, willingness, creatures, attacked, fearsome, terrible · request, hunt, gratitude |
| event\_say · 28>31 | e.message:findi("favor") or e.message:findi("willing") → otherwise | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L32) Hmmm, believe |
| event\_trade · 40 | player:GetFactionValue(NPC) \>= 100 and White Wolf Skin #13768 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L41) \[live off the land\] · surroundings, learning, learn, local, land • Faction Shamen of Justice #327 3 • Faction Merchants of Halas #328 1 • Faction Circle of Unseen Hands #223 -1 • Faction Coalition of Tradefolk Underground #336 -1 • Faction Ebon Mask #244 -1 • QuestReward Field Priest's Bracer #7365 · XP 250 · coin 0c 0s 0g 0p |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= 100 and Silk Thread #16486 + Silk Thread #16486 + Silk Thread #16486 + Large Tattered Skullcap #2125 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L49) \[willing to fight\] · Wear, against, believe, enemies, justice, skilled · question • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Circle of Unseen Hands #223 -1 • Faction Coalition of Tradefolk Underground #336 -1 • Faction Ebon Mask #244 -1 • QuestReward Field Priest's Cap #7366 · XP 400 · coin 0c 0s 0g 0p |
| event\_trade · 56 | player:GetFactionValue(NPC) \>= 100 and Goblin Ice Necklace #13897 + Goblin Ice Necklace #13897 + Goblin Ice Necklace #13897 + Goblin Ice Necklace #13897 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L57) \[up to the challenge\] · challenge, excellent, stronger, brought, efforts · question • Faction Shamen of Justice #327 5 • Faction Merchants of Halas #328 1 • Faction Circle of Unseen Hands #223 -1 • Faction Coalition of Tradefolk Underground #336 -1 • Faction Ebon Mask #244 -1 • QuestReward Field Priest's Kilt #7367 · XP 600 · coin 0c 0s 0g 0p |
| event\_trade · 64 | player:GetFactionValue(NPC) \>= 100 and Gnoll Fang #13915 + Giant Snake Fang #7005 + Hunting Bow #8011 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L65) \[favor / willing\] · Soon, beginning, guidance, whispers, clearly, justice • Faction Shamen of Justice #327 10 • Faction Merchants of Halas #328 1 • Faction Circle of Unseen Hands #223 -1 • Faction Coalition of Tradefolk Underground #336 -1 • Faction Ebon Mask #244 -2 • QuestReward Field Priest's Claw #7368 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 72 | player:GetFactionValue(NPC) \>= 100 and Wrath Orc Wristbands #12223 | [L73 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Hoyce_MacTaegan.lua#L73) throughout, continue, justice, spirits, listen · directions, gratitude • Faction Shamen of Justice #327 50 • Faction Merchants of Halas #328 7 • Faction Circle of Unseen Hands #223 -7 • Faction Coalition of Tradefolk Underground #336 -7 • Faction Ebon Mask #244 -10 • QuestReward Field Priest's Leather #7369 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01578

**Jinkus Felligan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Jinkus_Felligan.lua)

NPC candidates 29023

**Inputs** · hail / new to the shamans / contribute / make a delivery / make a delivery \| contribute \| new to the shamans

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Jinkus_Felligan.lua#L4) \[new to the Shamans o' Justice\] · Church, Tribunal, Shamans, Justice, healing, require, welcome · greeting, question |
| event\_say · 2>5 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("new to the shamans") and player:GetFaction(NPC) \< 5 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Jinkus_Felligan.lua#L6) \[contribute to our church\] · Tribunal, contribute, dungeons, eternity, meditate, welcome · greeting, question |
| event\_say · 2>7 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("contribute") and player:GetFaction(NPC) \< 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Jinkus_Felligan.lua#L8) \[Jinkus sent / make a delivery\] · Halas, Holana, Jinkus, She'll, Qeynos, delivery, planning, bidding, passing, assist · directions, question |
| event\_say · 2>9 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("make a delivery") and player:GetFaction(NPC) \< 5 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Jinkus_Felligan.lua#L10) Excellent, First, Cindl, Mammoth, Hide, Parchment, Greta, continue, visit · request, directions |
| event\_say · 2>11 | eq.is\_the\_ruins\_of\_kunark\_enabled() → (e.message:findi("make a delivery") or e.message:findi("contribute") or e.message:findi("new to the shamans")) and player:GetFaction(NPC) == 5 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Jinkus_Felligan.lua#L12) Shamans, Justice, criminal, devotion, prrove, ye're, ye've |
| event\_say · 2>13 | eq.is\_the\_ruins\_of\_kunark\_enabled() → (e.message:findi("make a delivery") or e.message:findi("contribute") or e.message:findi("new to the shamans")) and player:GetFaction(NPC) \> 4 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Jinkus_Felligan.lua#L14) Shamans, Justice, chance, dinnae, scales, favor, best |
| event\_say · 16>17 | otherwise → e.message:findi("hail") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Jinkus_Felligan.lua#L18) Church, Tribunal, welcome · greeting |
| event\_trade · 24 | Mammoth Hide Parchment #12621 + Vial of Datura Ink #12619 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Jinkus_Felligan.lua#L25) Qeynos, immediately, bounty, poster, guard, bank • Faction Shamen of Justice #327 1 • Faction Merchants of Halas #328 1 • Faction Circle of Unseen Hands #223 -1 • Faction Coalition of Tradefolk Underground #336 -1 • Faction Ebon Mask #244 -1 • QuestReward Wanted Poster #12620 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 33 | List of Qeynos Most Wanted #12622 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Jinkus_Felligan.lua#L34) Fantastic, Use, proven, wisely, wear • Faction Shamen of Justice #327 25 • Faction Merchants of Halas #328 3 • Faction Circle of Unseen Hands #223 -3 • Faction Coalition of Tradefolk Underground #336 -3 • Faction Ebon Mask #244 -5 • QuestReward Initiate Symbol of the Tribunal #1376 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01579

**Kevan McPherson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Kevan_McPherson.lua)

NPC candidates 29047

**Inputs** · hail / northman smithing / northman weapon / northman kite shield

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Kevan_McPherson.lua#L3) Kevan, Northman, mcpherson, purchase, smithing, crafted, secrets · directions, question · variable |
| event\_say · 4 | e.message:findi("northman smithing") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Kevan_McPherson.lua#L5) \[Northman weapons / Northman kite shields\] · Northman, What's, specialized, customized, aromatic, interest, shields · question • DoAnim 55 |
| event\_say · 7 | e.message:findi("northman weapon") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Kevan_McPherson.lua#L8) Northman, Long, Throwing, Frost, Temper, Water, Ivory, Jade, appropriate, claymores, counter, daggers, instead · directions, question · variable • DoAnim 5 |
| event\_say · 10 | e.message:findi("northman kite shield") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Kevan_McPherson.lua#L11) Northman, Remember, quality, regular, special, finish, folded |
| event\_trade · - | — | return\_items NPC, player, e.trade, e.text |

## T01580

**Kylan O-Danos** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Kylan_O-Danos.lua)

NPC candidates 29057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | A tattered note #18760 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Kylan_O-Danos.lua#L4) Greetin's, Wolves, North, Halas, Let's, identifies, protectors, citizens, training, started · directions, question • Faction Wolves of the North #320 100 • Faction Shamen of Justice #327 20 • Faction Merchants of Halas #328 25 • Faction Steel Warriors #311 5 • QuestReward Patched Fur Tunic\* #13511 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01581

**Lakgara the Righteous** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lakgara_the_Righteous.lua)

NPC candidates 29009

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lakgara_the_Righteous.lua#L3) Lakgara, Righteous, Norrath, Realm, Heroes, adventurers, recognized, returned, deemed, humble · directions, greeting, standing · variable |

## T01582

**Lish McMarrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lish_McMarrin.lua)

**Inputs** · hail / shaman / rogue / wolves / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lish_McMarrin.lua#L3) Halas, Home, Wolves, North, welcome · directions, greeting |
| event\_say · 4 | e.message:findi("shaman") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lish_McMarrin.lua#L5) Shamans, Justice, Tribunal, search, serve, defy, laws |
| event\_say · 6 | e.message:findi("rogue") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lish_McMarrin.lua#L7) Rogues, White, Rose, Halas, residents, respect, viewed, loyal, city |
| event\_say · 8 | e.message:findi("wolves") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lish_McMarrin.lua#L9) Wolves, North, Becoming, Wolve, comprise, visitors, warriors, highest, purpose · directions |
| event\_say · 10 | e.message:findi("gnoll") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lish_McMarrin.lua#L11) Blackburrow, Peaks, Everfrost, remove, vermin, speak, duty |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01583

**Lysbith McNaff** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua)

NPC candidates 29056

**Inputs** · hail / serve halas \| orc troopers \| protect the pass / serve halas / orc troopers / protect the pass / ice goblins / seax / gnoll bounty / weapon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L3) \[serve Halas\] · Halas, Wolves, North, defend, serve, we're, ye've, city · directions, greeting, question |
| event\_say · 4>5>6 | e.message:findi("serve halas") or e.message:findi("orc troopers") or e.message:findi("protect the pass") → player:GetFaction(NPC) \< 5 → e.message:findi("serve halas") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L7) \[orc troopers / ice goblins\] · Halas, Among, surrounded, troopers, goblins, arctic, barren |
| event\_say · 4>5>8 | e.message:findi("serve halas") or e.message:findi("orc troopers") or e.message:findi("protect the pass") → player:GetFaction(NPC) \< 5 → e.message:findi("orc troopers") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L9) \[Seax\] · Tribunal, Seax, wristbands, troopers', troopers, yerself, battle · request, gratitude, question |
| event\_say · 4>5>10 | e.message:findi("serve halas") or e.message:findi("orc troopers") or e.message:findi("protect the pass") → player:GetFaction(NPC) \< 5 → e.message:findi("protect the pass") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L11) Everfrost, Peaks, Ice, Goblins, necklaces, combine, deserve, beaded, decide · request, directions, gratitude • SummonCursorItem Empty Bag #17944 |
| event\_say · 4>14 | e.message:findi("serve halas") or e.message:findi("orc troopers") or e.message:findi("protect the pass") → player:GetFaction(NPC) == 5 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L15) \[gnoll bounty\] · Wolves, North, inquire, bounty, gnoll, trust, earn · directions, standing |
| event\_say · 4>16 | e.message:findi("serve halas") or e.message:findi("orc troopers") or e.message:findi("protect the pass") → player:GetFaction(NPC) \> 5 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L17) Run, Wolves, North, presence, tolerate · directions |
| event\_say · 19 | e.message:findi("ice goblins") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L20) \[protect the pass\] · Fer, Everfrost, Peaks, Since, community, travelers, warriors, youngest, goblins |
| event\_say · 21 | e.message:findi("seax") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L22) \[weapon / orc troopers\] · Seax, Northman, Dinnae, Langseax, warrior's, piercing, troopers, another, confuse |
| event\_say · 23 | e.message:findi("gnoll bounty") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L24) Blackburrow, Join, Wolves, North, o'blackburrow, invaded, respect, victory, bounty · request, directions |
| event\_say · 25 | e.message:findi("weapon") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L26) \[Seax\] · Langseax, Tis, Seax, one-handed, slashing, brother, crafted, warrior |
| event\_trade · 32 | player:GetFaction(NPC) \< 5 and Wrath Orc Wristbands #12223 + Wrath Orc Wristbands #12223 + Wrath Orc Wristbands #12223 + Wrath Orc Wristbands #12223 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L33) Halas, Seax, becoming, champion, always, defend, ye're • Faction Wolves of the North #320 20 • Faction Shamen of Justice #327 4 • Faction Merchants of Halas #328 5 • Faction Steel Warriors #311 1 • QuestReward Seax #7322 · XP 3000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | player:GetFaction(NPC) \< 5 and Bag of Ice Necklaces #13898 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L41) \[gnoll bounty\] · While, Everfrost, Peaks, provisions, gathered, declare, bounty, gnolls · directions · variable • Faction Wolves of the North #320 10 • Faction Shamen of Justice #327 2 • Faction Merchants of Halas #328 2 • Faction Steel Warriors #311 1 • QuestReward pool Iron Ration #13005 \| Ration #13007 \| Water Flask #13006 \| Torch #13002 \| Small Lantern #13003 · XP 3800 · coin math.random(0,5)c math.random(0,5)s math.random(0,5)g 0p |
| event\_trade · 48 | Gnoll Fang #13915 + Gnoll Fang #13915 + Gnoll Fang #13915 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Lysbith_McNaff.lua#L49) Fine, extinguished, provisions, continue, threat, allow · trade • Faction Wolves of the North #320 15 • Faction Shamen of Justice #327 3 • Faction Merchants of Halas #328 3 • Faction Steel Warriors #311 1 • QuestReward pool Iron Ration #13005 \| Ration #13007 \| Water Flask #13006 \| Torch #13002 · XP 8000 · coin math.random(0,5)c math.random(0,5)s math.random(0,5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01584

**Maggie Shawnasy** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Maggie_Shawnasy.lua)

NPC candidates 29045

**Inputs** · Hail / halas armor / new types / ringmail / infused ring / platemail / jointing / boned leather / special boning

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Maggie_Shawnasy.lua#L3) \[Halas armor\] · Frostbite, Maggie, Halas, unprepared, yourself, special, indeed, armor · question · variable |
| event\_say · 4 | e.message:findi("halas armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Maggie_Shawnasy.lua#L5) \[new types\] · Uncle, Kevan, Northman, experimenting, recently, ancient, refuses, anyone |
| event\_say · 6 | e.message:findi("new types") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Maggie_Shawnasy.lua#L7) \[ringmail / platemail / boned leather\] · You're, April, Uncle's, inspiration, platemail, recently, ringmail, curious |
| event\_say · 8 | e.message:findi("ringmail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Maggie_Shawnasy.lua#L9) \[infused rings\] · appropriate, chainmail, patchwork, ringmail, tattered |
| event\_say · 10 | e.message:findi("infused ring") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Maggie_Shawnasy.lua#L11) April, Dark, Stranger, Celestial, Temper, overheard, mention, quality, strange, hammer |
| event\_say · 12 | e.message:findi("platemail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Maggie_Shawnasy.lua#L13) \[jointing / infused rings\] · Even, Uncle, jointing, infused, leather, lifting, magical |
| event\_say · 14 | e.message:findi("jointing") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Maggie_Shawnasy.lua#L15) Everyone, Uncle, jointing, quality, hammer, little, medium |
| event\_say · 16 | e.message:findi("boned leather") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Maggie_Shawnasy.lua#L17) \[ringmail / special boning\] · Uncle, Peppes, entertaining, beastlord, everyone, recently, ringmail · question |
| event\_say · 18 | e.message:findi("special boning") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Maggie_Shawnasy.lua#L19) curious, quality, boning, hammer, medium · question |

## T01585

**Margyn McCann** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Margyn_McCann.lua)

NPC candidates 29059

**Inputs** · hail / apprehend the fugitives \| young shaman \| member of the court / apprehend the fugitives / young shaman / member of the court

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Margyn_McCann.lua#L3) \[apprehend the fugitives\] · Shamans, Justice, Tribunal, Within, Halas, adventurer, apprehend, fugitives, overseer, defied · greeting |
| event\_say · 4>5>6 | e.message:findi("apprehend the fugitives") or e.message:findi("young shaman") or e.message:findi("member of the court") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("apprehend the fugitives") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Margyn_McCann.lua#L7) \[young shaman / standin' member of the court\] · Maybe, standin', however, handle, member, shaman |
| event\_say · 4>5>8 | e.message:findi("apprehend the fugitives") or e.message:findi("young shaman") or e.message:findi("member of the court") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("young shaman") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Margyn_McCann.lua#L9) Tribunal, Granin, Gill, Everfrost, Spirit, Bear, righteousness, wastelands, seeking, circle, former · request, directions |
| event\_say · 4>5>10 | e.message:findi("apprehend the fugitives") or e.message:findi("young shaman") or e.message:findi("member of the court") → player:GetFactionValue(NPC) \>= 100 → e.message:findi("member of the court") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Margyn_McCann.lua#L11) heretics, moment, down, hunt, i've · hunt |
| event\_say · 4>13 | e.message:findi("apprehend the fugitives") or e.message:findi("young shaman") or e.message:findi("member of the court") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Margyn_McCann.lua#L14) Shamans, Justice, criminal, devotion, prrove, ye're, ye've |
| event\_say · 4>15 | e.message:findi("apprehend the fugitives") or e.message:findi("young shaman") or e.message:findi("member of the court") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Margyn_McCann.lua#L16) Shamans, Justice, chance, dinnae, scales, favor, best |
| event\_trade · 23 | player:GetFactionValue(NPC) \>= 100 and Barbarian Head #13729 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Margyn_McCann.lua#L24) Spirit, Bear, necessary, attained, remember, valuable, assured • Faction Shamen of Justice #327 20 • Faction Merchants of Halas #328 3 • Faction Circle of Unseen Hands #223 -3 • Faction Coalition of Tradefolk Underground #336 -3 • Faction Ebon Mask #244 -4 • QuestReward Spell: Spirit of Bear #15279 · XP 1000 · coin 0c 0s math.random(5,10)g 0p |
| event\_trade · 32 | A tattered note #18761 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Margyn_McCann.lua#L33) Church, Tribunal, Six, Hammers, represent, practice, welcome, guild, pride · greeting • Faction Shamen of Justice #327 100 • Faction Merchants of Halas #328 15 • Faction Circle of Unseen Hands #223 -15 • Faction Coalition of Tradefolk Underground #336 -15 • Faction Ebon Mask #244 -20 • QuestReward Faded Blue Tunic\* #13512 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01586

**Marton Stringsinger** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Marton_Stringsinger.lua)

NPC candidates 29077

**Inputs** · hail / mail \| deliver \| Qeynos / interested / deliver \| Qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Marton_Stringsinger.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("Qeynos") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Marton_Stringsinger.lua#L7) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Marton_Stringsinger.lua#L9) \[deliver / Qeynos\] · Qeynos, messages, deliver, needs, mail · request, directions, question |
| event\_say · 10 | e.message:findi("deliver") or e.message:findi("Qeynos") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Marton_Stringsinger.lua#L11) Tralyn, Marsinger, Qeynos, compensate, troubles, letter, guild, bard · request, directions • SummonCursorItem A Bardic Letter (Qeynos) #18153 |

## T01587

**Mils McMarrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Mils_McMarrin.lua)

NPC candidates 29073

**Inputs** · hail / shaman / rogue / wolves / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Mils_McMarrin.lua#L3) Halas, Home, Wolves, North, welcome · directions, greeting |
| event\_say · 4 | e.message:findi("shaman") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Mils_McMarrin.lua#L5) Shamans, Justice, Tribunal, search, serve, defy, laws |
| event\_say · 6 | e.message:findi("rogue") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Mils_McMarrin.lua#L7) Rogues, White, Rose, Halas, residents, respect, viewed, loyal, city |
| event\_say · 8 | e.message:findi("wolves") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Mils_McMarrin.lua#L9) Wolves, North, Becoming, Wolve, comprise, visitors, warriors, highest, purpose · directions |
| event\_say · 10 | e.message:findi("gnoll") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Mils_McMarrin.lua#L11) Blackburrow, Peaks, Everfrost, remove, vermin, speak, duty |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01588

**Murtog MacYee** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Murtog_MacYee.lua)

NPC candidates 29043

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Murtog_MacYee.lua#L3) Greetin's, potions, herbs, fine, i've, sale |
| event\_signal · 8 | e.signal == 1 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Murtog_MacYee.lua#L9) Dinnae, Holana, customers, rude |

## T01589

**Nal McMarrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Nal_McMarrin.lua)

NPC candidates 29065

**Inputs** · hail / shaman / rogue / wolves / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Nal_McMarrin.lua#L3) Halas, Home, Wolves, North, welcome · directions, greeting |
| event\_say · 4 | e.message:findi("shaman") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Nal_McMarrin.lua#L5) Shamans, Justice, Tribunal, search, serve, defy, laws |
| event\_say · 6 | e.message:findi("rogue") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Nal_McMarrin.lua#L7) Rogues, White, Rose, Halas, residents, respect, viewed, loyal, city |
| event\_say · 8 | e.message:findi("wolves") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Nal_McMarrin.lua#L9) Wolves, North, Becoming, Wolve, comprise, visitors, warriors, highest, purpose · directions |
| event\_say · 10 | e.message:findi("gnoll") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Nal_McMarrin.lua#L11) Blackburrow, Peaks, Everfrost, remove, vermin, speak, duty |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01590

**Oli McMarrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Oli_McMarrin.lua)

NPC candidates 29072

**Inputs** · hail / shaman / rogue / wolves / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Oli_McMarrin.lua#L3) Halas, Home, Wolves, North, welcome · directions, greeting |
| event\_say · 4 | e.message:findi("shaman") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Oli_McMarrin.lua#L5) Shamans, Justice, Tribunal, search, serve, defy, laws |
| event\_say · 6 | e.message:findi("rogue") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Oli_McMarrin.lua#L7) Rogues, White, Rose, Halas, residents, respect, viewed, loyal, city |
| event\_say · 8 | e.message:findi("wolves") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Oli_McMarrin.lua#L9) Wolves, North, Becoming, Wolve, comprise, visitors, warriors, highest, purpose · directions |
| event\_say · 10 | e.message:findi("gnoll") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Oli_McMarrin.lua#L11) Blackburrow, Peaks, Everfrost, remove, vermin, speak, duty |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01591

**Quillion O-Zinn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Quillion_O-Zinn.lua)

NPC candidates 29074

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Quillion_O-Zinn.lua#L3) successful, supplies, fishing, looking, gladly · trade · variable |

## T01592

**Renth McLanis** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua)

NPC candidates 29024

**Inputs** · hail / dangerous matter / hunt the murderer / langseax / assist / the courier / dangerous matter \| hunt the murderer \| langseax / assist \| the courier \| dangerous matter \| hunt the murderer \| langseax

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua#L3) \[assist Renth\] · Wolves, North, Renth, warriors, problem, assist, strong, maybe · directions, greeting, question · variable |
| event\_say · 4 | e.message:findi("dangerous matter") and player:GetFaction(NPC) \< 5 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua#L5) \[hunt the murderer\] · Halas, Paglan, murderer, recently, beneath, copper, couple · hunt, trade, standing, question |
| event\_say · 6 | e.message:findi("hunt the murderer") and player:GetFaction(NPC) \< 5 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua#L7) \[any information about the crime / Langseax\] · Twas, Dok, Speak, Ask, Langseax, information, murderer, brother, return, crime · request |
| event\_say · 8 | e.message:findi("langseax") and player:GetFaction(NPC) \< 5 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua#L9) Langseax, Tis, one-handed, slashing, balance, crafted, masters |
| event\_say · 10 | e.message:findi("assist") and player:GetFaction(NPC) \< 5 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua#L11) \[search fer the courier\] · Kylan, Danos, Ivan, personally, mcmannus, courier, greater, o'danos · request, directions, question |
| event\_say · 12 | e.message:findi("the courier") and player:GetFaction(NPC) \< 5 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua#L13) Everfrost, Peaks, Arnis, Ask, Megan, Ivan's, courier, remains, mclish, seek · directions, gratitude, question · variable |
| event\_say · 14 | (e.message:findi("dangerous matter") or e.message:findi("hunt the murderer") or e.message:findi("langseax")) and player:GetFaction(NPC) == 5 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua#L15) \[gnoll bounty\] · Wolves, North, Lysbith, inquire, bounty, gnoll, speak, trust · directions, standing |
| event\_say · 16 | (e.message:findi("assist") or e.message:findi("the courier") or e.message:findi("dangerous matter") or e.message:findi("hunt the murderer") or e.message:findi("langseax")) and player:GetFaction(NPC) \> 5 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua#L17) Run, Wolves, North, presence, tolerate · directions |
| event\_trade · 24 | player:GetFaction(NPC) \< 5 and Box of Remains #13246 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua#L25) \[dangerous matter\] · Kylan, Let's, Twas, negligence, dangerous, foraging, believe, parties • Faction Wolves of the North #320 20 • Faction Shamen of Justice #327 4 • Faction Merchants of Halas #328 5 • Faction Steel Warriors #311 1 • QuestReward pool Purse #17009 \| Wrist Pouch #17001 \| Throwing Axe #8008 · XP 2000 · coin math.random(5)c 0s 0g 0p |
| event\_trade · 32 | player:GetFaction(NPC) \< 5 and Barbarian Femur #13249 + Barbarian Jaw #13248 + Barbarian Skull #13247 + Barbarian Rib #13233 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua#L33) \[dangerous matter\] · interested, dangerous, efforts, looked, matter · gratitude · variable • QuestReward none · XP 3000 · coin 0c 0s 8g 0p |
| event\_trade · 35 | player:GetFaction(NPC) \< 5 and Barbarian Head #12227 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua#L36) Fine, Northmen, Langseax, Wield, Halas, avenged, earned, fellow, we've, ye've · gratitude • Faction Wolves of the North #320 -10 • Faction Shamen of Justice #327 -2 • Faction Merchants of Halas #328 -2 • Faction Steel Warriors #311 -1 • QuestReward Langseax #5367 · XP 10000 · coin 0c 0s math.random(9)g 0p |
| event\_trade · 44 | player:GetFaction(NPC) \< 5 and Barbarian Head #12225 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Renth_McLanis.lua#L45) Nice, Paglan, Langseax, Wolves, efforts, outcast, always, sorts, glad · variable • Faction Wolves of the North #320 -20 • Faction Shamen of Justice #327 -4 • Faction Merchants of Halas #328 -4 • Faction Steel Warriors #311 -2 • QuestReward Langseax of the Wolves #5368 · XP 12000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01593

**Shamus Felligan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Shamus_Felligan.lua)

NPC candidates 29060

**Inputs** · Hail / ice goblins / hunt the goblin casters

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Shamus_Felligan.lua#L4) \[ice goblins\] · Greetin's, Justice, Tribunal, Northmen, Sometimes, executioner, followers, execute, goblins, misled |
| event\_say · 5 | e.message:findi("ice goblins") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Shamus_Felligan.lua#L6) \[hunt the goblin casters\] · They're, community, warriors, casters, goblins, shamans · hunt, directions |
| event\_say · 7>8 | e.message:findi("hunt the goblin casters") → player:GetFaction(NPC) \< 5 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Shamus_Felligan.lua#L9) Aye, Justice, spellcasting, condition, necklaces, casters', ability · request, directions |
| event\_say · 7>10 | e.message:findi("hunt the goblin casters") → player:GetFaction(NPC) == 5 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Shamus_Felligan.lua#L11) Shamans, Justice, criminal, devotion, prrove, ye're, ye've |
| event\_say · 7>12 | e.message:findi("hunt the goblin casters") → player:GetFaction(NPC) \> 5 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Shamus_Felligan.lua#L13) Shamans, Justice, chance, dinnae, scales, favor, best |
| event\_trade · 20 | player:GetFaction(NPC) \< 5 and Shattered Caster Beads #13968 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Shamus_Felligan.lua#L21) Shattered, They're, Continue, Tribunal, frequently, execution, delicate, happened, casters · gratitude • Faction Shamen of Justice #327 10 • Faction Merchants of Halas #328 1 • Faction Circle of Unseen Hands #223 -1 • Faction Coalition of Tradefolk Underground #336 -1 • Faction Ebon Mask #244 -2 • QuestReward pool Spell: Drowsy #15270 \| Spell: Frost Rift #15275 \| Spell: Sicken #15075 \| Spell: Fleeting Fury #15271 \| Spell: Spirit of Bear #15279 \| Spell: Cure Blindness #15212 \| Spell: Spirit Sight #15079 \| Spell: Summon Food #15050 \| Spell: Endure Fire #15224 \| Spell: Gate #15036 · XP 1600 · coin 0c math.random(10)s math.rand |
| event\_trade · 29 | player:GetFaction(NPC) \< 5 and Caster Beads #13969 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Shamus_Felligan.lua#L30) Finally, Intact, Gavel, Justice, investigation, continue, service, employ, loyal • Faction Shamen of Justice #327 25 • Faction Merchants of Halas #328 3 • Faction Circle of Unseen Hands #223 -3 • Faction Coalition of Tradefolk Underground #336 -3 • Faction Ebon Mask #244 -5 • QuestReward Gavel of Justice #6028 · XP 6400 · coin 0c math.random(10)s math.random(10)g math.random(0,2)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01594

**Skoni** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Skoni.lua)

NPC candidates 29022

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Skoni.lua#L3) looking, welcome, sketch · directions, greeting · variable |

## T01595

**Soulbinder Jarle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Soulbinder_Jarle.lua)

NPC candidates 29076

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Soulbinder_Jarle.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Soulbinder_Jarle.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01596

**Teria O-Danos** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Teria_O-Danos.lua)

NPC candidates 29035

**Inputs** · hail / lion roast / lion meat shipment / lion delight

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Teria_O-Danos.lua#L3) \[lion roast\] · expensive, hungrry, suggest, foods, roast · trade, question |
| event\_say · 4 | e.message:findi("lion roast") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Teria_O-Danos.lua#L5) \[pick up me lion meat shipment\] · Tis, Lion, Plains, Karana, presently, searching, shipments, specialty, strangers |
| event\_say · 6 | e.message:findi("lion meat shipment") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Teria_O-Danos.lua#L7) \[pick up the lion meat shipment for Halas\] · Plains, Karana, Search, Northman, Clan, Speak, Einhorst, Halas, chieftain, mcmannus, shipment, fishing, forward · request, directions, trade |
| event\_say · 8 | e.message:findi("lion delight") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Teria_O-Danos.lua#L9) \[pick up the lion meat shipment\] · Lion, Delight, customer, shipment, portion, brings, praise |
| event\_trade · 15 | Lion Meat Shipment #13961 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Teria_O-Danos.lua#L16) \[Lion Delight\] · Halas, Lion, Delight, delicacies, completed, ourselves, wonderful, climates · request, gratitude • Faction Merchants of Halas #328 10 • Faction Wolves of the North #320 7 • Faction Shamen of Justice #327 7 • QuestReward Lion Delight #12221 · XP 1000 · coin 0c 0s 3g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01597

**Thadres Thyme** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Thadres_Thyme.lua)

NPC candidates 29013

**Inputs** · hail / what journey / brother / what diary / what pages

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Thadres_Thyme.lua#L3) \[journey\] · Especially, Qeynos, believe, journey, wearing, really, cold · directions, greeting · variable |
| event\_say · 4 | e.message:findi("what journey") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Thadres_Thyme.lua#L5) \[brother / diary\] · Norrath, traveling, attacked, remember, beloved, brewing · conflict |
| event\_say · 6 | e.message:findi("brother") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Thadres_Thyme.lua#L7) Delius, Thyme, brother, forgive, letting, someone, myself · directions, question · variable |
| event\_say · 8 | e.message:findi("what diary") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Thadres_Thyme.lua#L9) \[pages\] · Sadly, connections, brother, looking, missing, diary · question |
| event\_say · 10 | e.message:findi("what pages") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Thadres_Thyme.lua#L11) Everfrost, Mountains, remaining, searching, insanity, believe, brother |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Thadres_Thyme.lua#L17) missing, pages, three · directions, gratitude |
| event\_trade · 19 | Delius Thyme's Diary Pg. 74 #18136 + Delius Thyme's Diary Pg. 75 #18137 + Delius Thyme's Diary Pg. 76 #18138 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Thadres_Thyme.lua#L20) Delius, brewing, brother, recipes, insane, smile · gratitude, standing, question • QuestReward pool Garsen's Brewing List #18139 \| Garsen's Notes #18140 \| Garsen's Secret Brews #18141 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01598

**Waltor Felligan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua)

NPC candidates 29058

**Inputs** · Hail / assist in gathering fungus / cure disease \| bind wounds \| cure poison / cure disease / bind wounds / cure poison

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua#L3) \[bind wounds / cure disease / cure poison / assist in gathering fungus\] · Halas, gathering, resident, disease, talents, assist · greeting |
| event\_say · 4>5 | e.message:findi("assist in gathering fungus") → player:GetFaction(NPC) \< 5 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua#L6) Oftentimes, Don't, spiderlings, practices, tasteless, snacking, valuable · request, directions, gratitude • SummonCursorItem Empty Jar #17946 |
| event\_say · 4>8 | e.message:findi("assist in gathering fungus") → player:GetFaction(NPC) == 5 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua#L9) Shamans, Justice, criminal, devotion, prrove, ye're, ye've |
| event\_say · 4>10 | e.message:findi("assist in gathering fungus") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua#L11) Shamans, Justice, chance, dinnae, scales, favor, best |
| event\_say · 13>14>15 | e.message:findi("cure disease") or e.message:findi("bind wounds") or e.message:findi("cure poison") → player:GetFaction(NPC) \< 6 → e.message:findi("cure disease") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua#L16) Two, quantities, fungus, malady, needed, small |
| event\_say · 13>14>17 | e.message:findi("cure disease") or e.message:findi("bind wounds") or e.message:findi("cure poison") → player:GetFaction(NPC) \< 6 → e.message:findi("bind wounds") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua#L18) Tribunal, tribute, amount, wounds, coins, bind · trade |
| event\_say · 13>14>19 | e.message:findi("cure disease") or e.message:findi("bind wounds") or e.message:findi("cure poison") → player:GetFaction(NPC) \< 6 → e.message:findi("cure poison") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua#L20) unfortunate, mammoth, needing, poison, steaks |
| event\_say · 13>22 | e.message:findi("cure disease") or e.message:findi("bind wounds") or e.message:findi("cure poison") → otherwise | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua#L23) Shamans, Justice, chance, dinnae, scales, favor, best |
| event\_trade · 30 | player:GetFaction(NPC) \< 5 and Jar of Fungus #13966 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua#L31) Aye, Holana, Tis, Allow, difficult, service, shamans, talents, filled · request, gratitude, standing • Faction Shamen of Justice #327 10 • Faction Merchants of Halas #328 1 • Faction Circle of Unseen Hands #223 -1 • Faction Coalition of Tradefolk Underground #336 -1 • Faction Ebon Mask #244 -2 • QuestReward pool Spell: Cure Poison #15203 \| Spell: Drowsy #15270 \| Spell: Fleeting Fury #15271 \| Spell: Frost Rift #15275 \| Spell: Gate #15036 \| Spell: Sicken #15075 \| Spell: Endure Fire #15224 \| Spell: Feet like Cat #15269 · XP 3000 · coin 0c 0s math.random(10)g 0p |
| event\_trade · 39 | gold 10 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua#L40) Tribunal, Yer, balanced, scales, spoken, saved, body • CastSpell 17, player.ID |
| event\_trade · 42 | Mammoth Steaks #13445 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua#L44) Tribunal, Yer, balanced, scales, spoken, saved, body • CastSpell 203, player.ID |
| event\_trade · 45 | Wooly Fungus #13967 + Wooly Fungus #13967 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Waltor_Felligan.lua#L47) Tribunal, Yer, balanced, scales, spoken, saved, body • CastSpell 213, player.ID |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01599

**Ysanna MacGibbon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Ysanna_MacGibbon.lua)

NPC candidates 29070

**Inputs** · gnoll fur / dark assassin / ahlspiess

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Ysanna_MacGibbon.lua#L5) \[gnoll fur\] · Northmen, insulator, leathers, probably, against, mammoth · directions, question |
| event\_say · 10 | e.message:findi("gnoll fur") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Ysanna_MacGibbon.lua#L11) tailored, together, yourself, product, asking · request, directions |
| event\_say · 12>13 | e.message:findi("dark assassin") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Ysanna_MacGibbon.lua#L14) Tundra, Jack, Thunderpaw, Anyways, Iceberg, Serves, ahlspiess, assassin, believe, chasing, grabbed · question |
| event\_say · 12>15 | e.message:findi("dark assassin") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Ysanna_MacGibbon.lua#L16) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_say · 18>19 | e.message:findi("ahlspiess") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Ysanna_MacGibbon.lua#L20) Ahhhh, ahlspiess, favourite, shrieking, valueable, assassin |
| event\_say · 18>21 | e.message:findi("ahlspiess") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Ysanna_MacGibbon.lua#L22) Slime, Leave, blithering, breath, common, decide, didn't · directions, standing, conflict, question · variable |
| event\_trade · 29 | player:GetFactionValue(NPC) \>= 0 and Patched Gnoll Fur Bundle #1330 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Ysanna_MacGibbon.lua#L30) effort, reward, small, done · gratitude • Faction Rogues of the White Rose #305 5 • QuestReward Fang of the Wolf #1349 · XP 3000 · coin 0c math.random(10)s math.random(10)g math.random(0,1)p |
| event\_trade · 34 | player:GetFactionValue(NPC) \>= 0 and Shrieking Ahlspiess #7507 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/halas/Ysanna_MacGibbon.lua#L35) Yay, promised, another, sketch, happy • Faction Rogues of the White Rose #305 5 • QuestReward Sluggish Sketch #24097 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

