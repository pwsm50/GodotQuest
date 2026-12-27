# The City of Thurgadin · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#t05201) · [Adia Coldbeard](#t05202) · [Agar](#t05203) · [Argash](#t05204) · [Avalanche](#t05205) · [Battlepriest Daragor](#t05206) · [Betti Frostweaver](#t05207) · [Boris](#t05208) · [Brimgald Brightsteel](#t05209) · [Brina Snowfox](#t05210) · [Captain Njall](#t05211) · [Clifus](#t05212) · [Cobi Frostbeard](#t05213) · [Dalgrim Underbelly](#t05214) · [Doogle McBanick](#t05215) · [Dorin Amberfeld](#t05216) · [Durgan Bottlenip](#t05217) · [Elder Reevis](#t05218) · [Erdarf Restil](#t05219) · [Fergus Sawdust](#t05220) · [Flonts](#t05221) · [Foreman Felspar](#t05222) · [fronden](#t05285) · [Frostpaw](#t05223) · [Frundle Frenkler](#t05224) · [Gilthan Brittleblade](#t05225) · [Grand Historian Thoridain](#t05226) · [Grimthor Brewbeard](#t05227) · [Guard Baldvin](#t05228) · [Guard Bjorn](#t05229) · [Guard Clorn](#t05230) · [Guard Dagur](#t05231) · [Guard Dobbs](#t05232) · [Guard Enre](#t05233) · [Guard Eyvindur](#t05234) · [Guard Gord](#t05235) · [Guard Kristrun](#t05236) · [Guard Leif](#t05237) · [Guard Mason](#t05238) · [Guard Pert](#t05239) · [Hakon Brightsteel](#t05240) · [horasug](#t05286) · [Hunter Tarvin](#t05241) · [Initiate Corrith](#t05242) · [Initiate Kroskain](#t05243) · [Jorumin](#t05244) · [Karey](#t05245) · [Kyla Frostbeard](#t05246) · [Leifur](#t05247) · [Lieutenant Grimur](#t05248) · [Lieutenant Ulfur](#t05249) · [Lorekeeper Brita](#t05250) · [Lorekeeper Derrin](#t05251) · [Lorekeeper Einar](#t05252) · [Lorekeeper Gundlt](#t05253) · [Lorekeeper Zorik](#t05254) · [Loremaster Borannin](#t05255) · [Loremaster Dorinan](#t05256) · [Loremaster Einar](#t05257) · [Loremaster Sarl](#t05199) · [Loremaster Sarl](#t05200) · [Mandla Klolp](#t05258) · [Mauren Frostbeard](#t05259) · [Meg Tucter](#t05260) · [Mordin Frostcleaver](#t05261) · [Nimren Stonecutter](#t05262) · [Normon Stonetooth](#t05263) · [Pearce Icefang](#t05264) · [Perkins Doughbeard](#t05265) · [Petcas Coldbeard](#t05266) · [Pythic Urson](#t05267) · [Rexx Frostweaver](#t05268) · [ronodun](#t05287) · [Rumagur](#t05269) · [script init](#t05289) · [Talem Tucter](#t05270) · [Tavir](#t05271) · [Templar Franchus](#t05272) · [Templar Tingar](#t05273) · [Terman Underbelly](#t05274) · [Thermin Wandereye](#t05275) · [thoridain](#t05288) · [Timer](#t05276) · [Tobart Dirkins](#t05277) · [Trademaster Kroven](#t05278) · [Travit Conwil](#t05279) · [Trita Coldheart](#t05280) · [Ungdin](#t05281) · [Valdicar Shadowfrost](#t05282) · [Yates the Butler](#t05283) · [You](#t05284)

## T05201

**** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/115041.lua)

NPC candidates 115041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_condition "thurgadina", 2, 0 |

## T05202

**Adia Coldbeard** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Adia_Coldbeard.lua)

NPC candidates 115140

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | gold 5 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Adia_Coldbeard.lua#L5) Patronage, Enjoy, often, visit · directions, gratitude • QuestReward The Icy Mug Souvenir Stein #30145 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05203

**Agar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Agar.lua)

NPC candidates 115160

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Agar.lua#L3) Right, Mebbe, outlanders, openin', puttin', satchel, gander · trade, question • DoAnim 48 |

## T05204

**Argash** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Argash.lua)

NPC candidates 115166

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L5 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Argash.lua#L5) Greetin's, punishment, gauntlets, greatest, leggings, possibly · question |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Corroded Chain Boots #24938 → Runed Scout's Boots #31020 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Corroded Chain Leggings #24936 → Runed Scout's Greaves #31019 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Corroded Chain Gauntlets #24941 → Runed Scout's Gauntlets #31018 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Corroded Chain Bracer #24939 → Runed Scout's Bracer #31017 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Corroded Chain Sleeves #24937 → Runed Scout's Vambraces #31016 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Corroded Chain Tunic #24935 → Runed Scout's Breastplate #31015 · 100 XP |
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Corroded Chain Coif #24940 → Runed Scout's Helm #31014 · 100 XP |
| event\_say · - | — | [L28 quest\_text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Argash.lua#L28) variable |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05205

**Avalanche** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Avalanche.lua)

NPC candidates 115184

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "follow", 150000 |
| event\_timer · 6 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(115102) | follow eq.get\_entity\_list():GetMobByNpcTypeID(115102).ID |

## T05206

**Battlepriest Daragor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Battlepriest_Daragor.lua)

NPC candidates 115033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L5 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Battlepriest_Daragor.lua#L5) distinguished, themselves, knights, paladin, service · directions, greeting, question |
| file · - | — | [L6 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Battlepriest_Daragor.lua#L6) accoutrements, distinguish, chivalrous, brethren, yourself · directions, question |
| file · - | — | [L7 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Battlepriest_Daragor.lua#L7) Excellent, breastplate, components, armplates, gauntlets, honorable · request, gratitude |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Corroded Plate Boots #24931 → Runed Protector's Boots #31027 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Corroded Plate Greaves #24929 → Runed Protector's Greaves #31026 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Corroded Plate Gauntlets #24934 → Runed Protector's Gauntlets #31025 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Corroded Plate Bracer #24932 → Runed Protector's Bracer #31024 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Corroded Plate Vambraces #24930 → Runed Protector's Vambraces #31023 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Corroded Breastplate #24928 → Runed Protector's Breastplate #31022 · 100 XP |
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Corroded Plate Helmet #24933 → Runed Protector's Helm #31021 · 100 XP |
| event\_say · - | — | [L30 quest\_text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Battlepriest_Daragor.lua#L30) variable |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05207

**Betti Frostweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Betti_Frostweaver.lua)

NPC candidates 115168

**Inputs** · hail / embroidered / pattern / sacred coldain thread

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Betti_Frostweaver.lua#L5) interest, doesn't, pattern, sewing, cold · greeting, question |
| event\_say · 6 | e.message:findi("embroidered") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Betti_Frostweaver.lua#L7) Coldain, embroidered, fashioning, carefully, demanding, embroider • SummonCursorItem Embroidered Shawl Pattern #1833 |
| event\_say · 9 | e.message:findi("pattern") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Betti_Frostweaver.lua#L10) Embroidered, another, shawl · variable |
| event\_say · 11 | e.message:findi("sacred coldain thread") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Betti_Frostweaver.lua#L12) embroidered, manticore, resulting, whiskers, combine |
| event\_trade · 19 | Embroidered Coldain Prayer Shawl #1198 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Betti_Frostweaver.lua#L20) Spectacular, You'll, Show, Gilthan, Brell, craftsmanship, embroidered, outlander, artistry, finished · directions, standing • QuestReward Embroidered Coldain Prayer Shawl #1198 + Runed Prayer Shawl pattern #1849 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05208

**Boris** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Boris.lua)

NPC candidates 115078

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Boris.lua#L3) Dis, Valdicar, propertee, sumthin, master, privot · question |

## T05209

**Brimgald Brightsteel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Brimgald_Brightsteel.lua)

NPC candidates 115169

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Brimgald_Brightsteel.lua#L3) Thurgadin, Lucky, department, purchasin', aspirin', smithin', finest · question · variable |

## T05210

**Brina Snowfox** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Brina_Snowfox.lua)

NPC candidates 115171

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Brina_Snowfox.lua#L3) Thurgadin, Care, sculptures, purchase, sketches, doesn't, artist · question · variable |

## T05211

**Captain Njall** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Captain_Njall.lua)

NPC candidates 115114

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L5 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Captain_Njall.lua#L5) Captain, Njall, Thurgadin, interested, commander, archers, swifter, welcome · directions, greeting |
| file · - | — | [L6 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Captain_Njall.lua#L6) Aye, Unfortunately, breastplate, components, armplates, enchanted, gauntlets · request, gratitude |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Corroded Plate Boots #24931 → Champion's Boots #31090 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Corroded Plate Greaves #24929 → Champion's Greaves #31089 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Corroded Plate Gauntlets #24934 → Champion's Gauntlets #31088 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Corroded Plate Bracer #24932 → Champion's Bracer #31087 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Corroded Plate Vambraces #24930 → Champion's Vambraces #31086 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Corroded Breastplate #24928 → Champion's Breastplate #31085 · 100 XP |
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Corroded Plate Helmet #24933 → Champion's Crown #31084 · 100 XP |
| event\_say · - | — | [L29 quest\_text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Captain_Njall.lua#L29) variable |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05212

**Clifus** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Clifus.lua)

NPC candidates 115089

**Inputs** · hail / drink

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Clifus.lua#L3) Yeah, drinkin', somethin, lookin', called, didn't · question · variable |
| event\_say · 4 | e.message:findi("drink") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Clifus.lua#L5) Hmmm, drinkin', careful, woman's, barrel, behind · warning |
| event\_trade · 12 | Fish Wine #13040 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Clifus.lua#L13) accepts, thanks, drink, guess, gulps · gratitude • QuestReward none · XP 50 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05213

**Cobi Frostbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Cobi_Frostbeard.lua)

NPC candidates 115150

**Inputs** · hail / druid / tunic / cap / sleeves / gloves / bracers / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | priest\_helmet 3 × Crushed Onyx Sapphire #25841 + Eroded Leather Cap #24947 → Rowyl's Circlet of Nature #31049 · 100 XP |
| file · - | — | priest\_chest 3 × Black Marble #25805 + Eroded Leather Tunic #24942 → Rowyl's Chestguard of Nature #31050 · 100 XP |
| file · - | — | priest\_arms 3 × Jaundice Gem #25815 + Eroded Leather Sleeves #24944 → Rowyl's Vambraces of Nature #31051 · 100 XP |
| file · - | — | priest\_gloves 3 × Crushed Lava Ruby #25840 + Eroded Leather Gloves #24948 → Rowyl's Gauntlets of Nature #31053 · 100 XP |
| file · - | — | priest\_bracer 3 × Crushed Opal #25836 + Eroded Leather Bracelet #24946 → Rowyl's Bracer of Nature #31052 · 100 XP |
| file · - | — | priest\_legs 3 × Chipped Onyx Sapphire #25827 + Eroded Leather Leggings #24943 → Rowyl's Greaves of Nature #31054 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \<= 3 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Cobi_Frostbeard.lua#L19) yourself, manling, calls, druid, call · directions, greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \<= 3 → e.message:findi("druid") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Cobi_Frostbeard.lua#L21) admirable, guardian, leggings, nature's, struggle · directions |
| event\_say · 17>22 | player:GetFaction(NPC) \<= 3 → e.message:findi("tunic") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Cobi_Frostbeard.lua#L23) enchanted, attempt, leather, create, eroded · request, directions |
| event\_say · 17>24 | player:GetFaction(NPC) \<= 3 → e.message:findi("cap") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Cobi_Frostbeard.lua#L25) interesting, protection, important, sapphire, crushed · request |
| event\_say · 17>26 | player:GetFaction(NPC) \<= 3 → e.message:findi("sleeves") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Cobi_Frostbeard.lua#L27) Three, combination, interesting, harvested, jaundice, leather |
| event\_say · 17>28 | player:GetFaction(NPC) \<= 3 → e.message:findi("gloves") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Cobi_Frostbeard.lua#L29) Strong, protection, important, powerful, crushed, leather · directions |
| event\_say · 17>30 | player:GetFaction(NPC) \<= 3 → e.message:findi("bracers") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Cobi_Frostbeard.lua#L31) Bracers, Simply, complete, crushed, enchant, leather, bracer · directions |
| event\_say · 17>32 | player:GetFaction(NPC) \<= 3 → e.message:findi("leggings") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Cobi_Frostbeard.lua#L33) Leggings, Three, However, sapphires, energies, journeys, somewhat, trickier · request, directions |
| event\_say · 17>34 | player:GetFaction(NPC) \<= 3 → e.message:findi("boots") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Cobi_Frostbeard.lua#L35) Simply, emeralds, crushed, finding, leather, eroded · request |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Cobi_Frostbeard.lua#L38) entrust, quest |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05214

**Dalgrim Underbelly** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dalgrim_Underbelly.lua)

NPC candidates 115146

**Inputs** · hail / material / helm / breastplate / armplates / bracers / gauntlets / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Corroded Plate Helmet #24933 → Dark Runed Crown #31000 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Corroded Breastplate #24928 → Dark Runed Breastplate #31001 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Corroded Plate Vambraces #24930 → Dark Runed Vambraces #31002 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Corroded Plate Bracer #24932 → Dark Runed Bracer #31003 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Corroded Plate Gauntlets #24934 → Dark Runed Gauntlets #31004 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Corroded Plate Greaves #24929 → Dark Runed Greaves #31005 · 100 XP |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Corroded Plate Boots #24931 → Dark Runed Boots #31006 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \<= 3 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dalgrim_Underbelly.lua#L19) shadowknights, necromancy, materials, actually, merchant |
| event\_say · 17>20 | player:GetFaction(NPC) \<= 3 → e.message:findi("material") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dalgrim_Underbelly.lua#L21) Glad, breastplate, interested, armplates, gauntlets, materials · variable |
| event\_say · 17>22 | player:GetFaction(NPC) \<= 3 → e.message:findi("helm") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dalgrim_Underbelly.lua#L23) corroded, crushed, protect, require, create |
| event\_say · 17>24 | player:GetFaction(NPC) \<= 3 → e.message:findi("breastplate") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dalgrim_Underbelly.lua#L25) breastplate, possession, corroded, diamonds, flawless |
| event\_say · 17>26 | player:GetFaction(NPC) \<= 3 → e.message:findi("armplates") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dalgrim_Underbelly.lua#L27) Protection, vambraces, corroded, emeralds, flawed, plate · trade |
| event\_say · 17>28 | player:GetFaction(NPC) \<= 3 → e.message:findi("bracers") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dalgrim_Underbelly.lua#L29) corroded, emeralds, bracers, crushed, require · request, directions |
| event\_say · 17>30 | player:GetFaction(NPC) \<= 3 → e.message:findi("gauntlets") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dalgrim_Underbelly.lua#L31) Protecting, protection, gauntlets, important, corroded, crushed · request |
| event\_say · 17>32 | player:GetFaction(NPC) \<= 3 → e.message:findi("greaves") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dalgrim_Underbelly.lua#L33) salvageable, techniques, sapphires, anything, corroded · directions |
| event\_say · 17>34 | player:GetFaction(NPC) \<= 3 → e.message:findi("boots") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dalgrim_Underbelly.lua#L35) Boots, However, comfortable, available, corroded, crushed, always · request, directions |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dalgrim_Underbelly.lua#L38) entrust, quest |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05215

**Doogle McBanick** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Doogle_McBanick.lua)

NPC candidates 115142

**Inputs** · hail / mug

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Doogle_McBanick.lua#L3) business, drinkin, suggest, welcome, ai'nt · greeting |
| event\_say · 4 | e.message:findi("mug") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Doogle_McBanick.lua#L5) Mug, anything, mugs, yeah |

## T05216

**Dorin Amberfeld** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dorin_Amberfeld.lua)

NPC candidates 115070

**Inputs** · hail / sad / mine

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dorin_Amberfeld.lua#L3) looks, eyes, says · greeting · variable |
| event\_say · 4 | e.message:findi("sad") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dorin_Amberfeld.lua#L5) What's, Hopefully, Dain'll, critters, holdin', overrun, breath, things · question |
| event\_say · 6 | e.message:findi("mine") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Dorin_Amberfeld.lua#L7) Normon, sometimes, crusty, velium, ain't, outta |

## T05217

**Durgan Bottlenip** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Durgan_Bottlenip.lua)

NPC candidates 115163

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Durgan_Bottlenip.lua#L3) dwarven, fine, swig |

## T05218

**Elder Reevis** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Elder_Reevis.lua)

NPC candidates 115068

**Inputs** · hail / day / seen

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Elder_Reevis.lua#L3) yessiree, reminds, gather, sayin', ain't · request, greeting, question |
| event\_say · 4 | e.message:findi("day") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Elder_Reevis.lua#L5) haahaahaaaa, hearing, hehehee, problem, common · question · variable |
| event\_say · 6 | e.message:findi("seen") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Elder_Reevis.lua#L7) Ooohhh, Back, War, Yesterwinter, Brave, Kromrif, Kromzek, Nowadays, ourselves, littered, mountain, survival, traveled |

## T05219

**Erdarf Restil** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Erdarf_Restil.lua)

NPC candidates 115120

**Inputs** · hail / priestly magic / old one / done

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFaction(NPC) \<= 3 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Erdarf_Restil.lua#L6) Huh, Don't, Coldain, interrupt, enjoying, priestly, better, doesnt · question |
| event\_say · 4>7 | player:GetFaction(NPC) \<= 3 → e.message:findi("priestly magic") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Erdarf_Restil.lua#L8) Aye, taken, chat, chit, idle |
| event\_say · 4>9 | player:GetFaction(NPC) \<= 3 → e.message:findi("old one") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Erdarf_Restil.lua#L10) Dain, bothering, performed, contract, merchant, haven't |
| event\_say · 4>11 | player:GetFaction(NPC) \<= 3 → e.message:findi("done") | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Erdarf_Restil.lua#L12) Crystal, Caverns, adventured, understand, artifacts, attempted, impressed |
| event\_trade · 20 | Sceptre of the Coldain Ancients #30269 | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Erdarf_Restil.lua#L21) Hrm, Haha, channeling, strangely, persuade, sceptres, ancient · request, question • QuestReward Gem of Persuasion #30270 · XP 25000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · 24 | Bottle of Karsin Acid #30271 | [L25 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Erdarf_Restil.lua#L25) contens, heavily, trinket, bottle, drinks • QuestReward Gem of Persuasion #30270 · XP 25000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05220

**Fergus Sawdust** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Fergus_Sawdust.lua)

NPC candidates 115065

**Inputs** · hail / carpentry / rotten

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Fergus_Sawdust.lua#L3) Nope, carpentry, somethin', anything, raised, can't · question |
| event\_say · 4 | e.message:findi("carpentry") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Fergus_Sawdust.lua#L5) Argash, Coldain, Somethin's, Thurgadin, business, citizen, council, patriot, pockets |
| event\_say · 6 | e.message:findi("rotten") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Fergus_Sawdust.lua#L7) Dain, Brell's, Times, somethin', changin', against, chosen, really · question · variable |

## T05221

**Flonts** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Flonts.lua)

NPC candidates 115009

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Flonts.lua#L3) Don't, Anyway, starin', ferget, staked, along, anger · question |

## T05222

**Foreman Felspar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Foreman_Felspar.lua)

NPC candidates 115087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L5 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Foreman_Felspar.lua#L5) Thurgadin, Minin, Company, Unfortunately, engineered, attackin', materials, unwelcome, critters · greeting |
| file · - | — | [L6 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Foreman_Felspar.lua#L6) Excellent, gauntlets, leggings, stealthy, bracers, fitting |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Corroded Chain Boots #24938 → Brigand's Boots #31034 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Corroded Chain Leggings #24936 → Brigand's Greaves #31033 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Corroded Chain Gauntlets #24941 → Brigand's Gauntlets #31032 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Corroded Chain Bracer #24939 → Brigand's Bracer #31031 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Corroded Chain Sleeves #24937 → Brigand's Vambraces #31030 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Corroded Chain Tunic #24935 → Brigand's Chestguard #31029 · 100 XP |
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Corroded Chain Coif #24940 → Brigand's Circlet #31028 · 100 XP |
| event\_say · - | — | [L29 quest\_text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Foreman_Felspar.lua#L29) variable |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05285

**fronden** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua)

NPC candidates 115010, 115014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| frondenConversation · 6 | saramor.valid | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L7) Rumagur, better, feelin, today, hope |
| frondenConversation · 12 | rumagur.valid | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L13) Aye, Sara, Fronden, condition, alarming, causing, figured, finally |
| frondenConversation · 17 | saramor.valid | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L18) suspense, world, keep · question |
| frondenConversation · 22 | rumagur.valid | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L23) Every, barsores, constant, pressure, causin', develop |
| frondenConversation · 26 | jorumin.valid | DoAnim 63 |
| frondenConversation · 31 | jorumin.valid | DoAnim 63 |
| frondenConversation · - | — | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L34) Seramor, spirits, remind, water, down |
| frondenConversation · - | — | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L38) Frostreaver's, Frozen, Vodka, Hehe, polishing, bottle, piece, ropes, serve |
| frondenConversation · - | — | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L41) hoppin', minutes, kicked, messed, middle · question |
| frondenConversation · - | — | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L44) Nope, afraid, looks, dead, eyes, grin |
| frondenConversation · 45 | rumagur.valid | DoAnim 65 |
| frondenConversation · 48 | jorumin.valid | DoAnim 65 |
| frondenConversation · 53 | rumagur.valid | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L54) Say, Fronden, anything, stronger, lyin' · question |
| frondenConversation · - | — | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L58) Hmm, special, welcome, bottle, family, father · request, greeting |
| frondenConversation · 61 | rumagur.valid | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L62) honored, family, recipe · gratitude |
| frondenConversation · - | — | [L66 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L66) Rumagur, contents, watches, bottle, mouth, pours |
| frondenConversation · 69 | rumagur.valid | [L70 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/fronden.lua#L70) Fronden, Smooth, hoarsely, whispers, crossed, smooth', looks |
| frondenConversation · 75 | rumagur.valid | DoAnim 15 |
| SaramorWaypoint · 83 | e.wp == 9 | signal Loremaster\_Fronden · 115014, 1 |
| frondenSpawn · - | — | set\_timer "fromden\_hb", 20000 |
| event\_encounter\_load · - | — | register\_npc\_event "fronden" Event.waypoint\_arrive 115010 SaramorWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "fronden" Event.timer 115014 frondenHeartbeat |
| event\_encounter\_load · - | — | register\_npc\_event "fronden" Event.spawn 115014 frondenSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "fronden" Event.signal 115014 frondenSignal |

## T05223

**Frostpaw** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Frostpaw.lua)

NPC candidates 115183

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "follow", 150000 |
| event\_timer · 6 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(115101) | follow eq.get\_entity\_list():GetMobByNpcTypeID(115101).ID |

## T05224

**Frundle Frenkler** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Frundle_Frenkler.lua)

NPC candidates 115006

**Inputs** · velium vapor / velium vial / velium vapor \| velium vial

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFaction(NPC) \< 6 → e.message:findi("velium vapor") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Frundle_Frenkler.lua#L6) First, That's, combine, fashion, seeking, family, people · question • SummonCursorItem Velium Purifier #17513 |
| event\_say · 4>8 | player:GetFaction(NPC) \< 6 → e.message:findi("velium vial") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Frundle_Frenkler.lua#L9) crystalline, correctly, remember, quality, finish |
| event\_say · 11>12 | player:GetFaction(NPC) \> 5 → e.message:findi("velium vapor") or e.message:findi("velium vial") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Frundle_Frenkler.lua#L13) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T05225

**Gilthan Brittleblade** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Gilthan_Brittleblade.lua)

NPC candidates 115172

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Gilthan_Brittleblade.lua#L5) Unfortunately, Brittleblade's, anything, purchase, salesman, somethin, pottery · trade, question |
| event\_trade · 12 | Embroidered Coldain Prayer Shawl #1198 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Gilthan_Brittleblade.lua#L13) Been, Add, Fire, Show, Trademaster, Kroven, represents, anyone's, enduring, religion, together · question • QuestReward Embroidered Coldain Prayer Shawl #1198 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05226

**Grand Historian Thoridain** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Grand_Historian_Thoridain.lua)

NPC candidates 115135

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | signal Loremaster\_Dorinan · 115015, 1 |
| event\_trade · 10 | Snow Griffin Souffle #1428 + Thoridain's Napkin #1418 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Grand_Historian_Thoridain.lua#L11) Seal, appreciation, adversaries, compliments, wonderful, personal · request · variable • Faction Coldain #406 5 • Faction Dain Frostreaver IV #405 1 • Faction Kromzek #448 -1 • Faction Kromrif #419 -2 • QuestReward Seal of Thoridain #1422 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05227

**Grimthor Brewbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Grimthor_Brewbeard.lua)

NPC candidates 115049

**Inputs** · cutlass fish oil / liquid velium

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("cutlass fish oil") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Grimthor_Brewbeard.lua#L5) Grab, Iceclad, Cutlass, Place, extractor, yourself, whatcha, waters, catch • SummonCursorItem Fish oil extractor #17514 |
| event\_say · 7 | e.message:findi("liquid velium") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Grimthor_Brewbeard.lua#L8) Collect, together, alcohol, rubbing, barrel, bottle · request |
| event\_trade · 15 | Etched Rune #1856 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Grimthor_Brewbeard.lua#L16) You're, Next, Iceclad, Cutlass, Royal, Kromrif, Show, Talem, Tucker, successful, fletching, outlander, resulting, combine · conflict • QuestReward Etched Rune #1856 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05228

**Guard Baldvin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Baldvin.lua)

NPC candidates 115132

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Baldvin.lua#L3) Beyond, respectful, carcass, meself, people, gates |

## T05229

**Guard Bjorn** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Bjorn.lua)

NPC candidates 115112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Bjorn.lua#L2) Lieutenant, chuckles, saying · request |

## T05230

**Guard Clorn** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Clorn.lua)

NPC candidates 115211

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Clorn.lua#L2) Lieutenant, chuckles, saying · request |

## T05231

**Guard Dagur** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Dagur.lua)

NPC candidates 115133

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Dagur.lua#L3) Thurgadin, slippery, welcome, bridge, watch, best · greeting · variable |
| event\_say · 2>4 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(115132) | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Dagur.lua#L5) Aye, wouldn't, fallin |

## T05232

**Guard Dobbs** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Dobbs.lua)

NPC candidates 115206

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Dobbs.lua#L2) Lieutenant, chuckles, saying · request |

## T05233

**Guard Enre** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Enre.lua)

NPC candidates 115207

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Enre.lua#L2) Lieutenant, chuckles, saying · request |

## T05234

**Guard Eyvindur** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Eyvindur.lua)

NPC candidates 115131

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Eyvindur.lua#L3) Dain, offlanders, ordered, along, speak, city |

## T05235

**Guard Gord** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Gord.lua)

NPC candidates 115209

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Gord.lua#L2) Lieutenant, chuckles, saying · request |

## T05236

**Guard Kristrun** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Kristrun.lua)

NPC candidates 115130

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Kristrun.lua#L3) Guard, Kristrun, composure, sacrifice, staggers, surprise, foreign · question · variable |

## T05237

**Guard Leif** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Leif.lua)

NPC candidates 115198

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Leif's Napkin #1415 + Tundrabear Sandwich #1425 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Leif.lua#L7) Bearmeat, Bread, outlander, derned, i'll · gratitude · variable • Faction Coldain #406 2 • Faction Dain Frostreaver IV #405 1 • Faction Kromrif #419 -1 • Faction Kromzek #448 -1 • QuestReward Used Napkin #1419 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05238

**Guard Mason** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Mason.lua)

NPC candidates 115208

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Mason.lua#L2) Lieutenant, chuckles, saying · request |

## T05239

**Guard Pert** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Pert.lua)

NPC candidates 115109

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Guard_Pert.lua#L2) Lieutenant, chuckles, saying · request |

## T05240

**Hakon Brightsteel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Hakon_Brightsteel.lua)

NPC candidates 115134

**Inputs** · hail / stonetooth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Hakon_Brightsteel.lua#L5) Busy, sharpened, cranky, miners, tools |
| event\_say · 6 | e.message:findi("stonetooth") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Hakon_Brightsteel.lua#L7) Stonetooth, Eeegads, Legend, Velium, Ore, nothin', sharpen, drinks, melted, repair · request, question |
| event\_trade · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Hakon_Brightsteel.lua#L13) Stonetooth's, Velium, can't, piece, small, start, both |
| event\_trade · 15 | Small Piece of Velium #22569 + Normon's axe #1690 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Hakon_Brightsteel.lua#L16) Excellent, Hakon, Watch, Stonetooth, unfamiliar, sharpens, whistles, repairs, steins · variable • Faction Coldain #406 5 • Faction Dain Frostreaver IV #405 1 • Faction Kromzek #448 -1 • Faction Kromrif #419 -2 • QuestReward Normon's axe #1691 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05286

**horasug** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua)

NPC candidates 115013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| HorasugConversation · - | — | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L5) Hear, brethren, beloved, sacred, vision, seen |
| HorasugConversation · 8 | rumagur.valid | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L9) Fronden, whatever, serving, double, you've |
| HorasugConversation · - | — | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L13) Brell, Substances, enlightenment, indicated, sobriety, alcohol, destiny |
| HorasugConversation · 16 | saramor.valid | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L17) Blasphemer |
| HorasugConversation · 21 | froden.valid | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L22) Horasug, eyebrow, raises |
| HorasugConversation · - | — | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L25) Mock, Dain, audience, brothers, convince, serving, taverns · directions |
| HorasugConversation · 27 | saramor.valid | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L28) boys |
| HorasugConversation · 32 | jorumin.valid | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L33) Over, body, dead |
| HorasugBar · - | — | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L38) Whew, close |
| HorasugBar · 41 | doogle.valid | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L42) Horasug, brings · greeting, question |
| HorasugBar · - | — | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L46) Brell, sacred, vision |
| HorasugBar · 48 | doogle.valid | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L49) exactly, vision · question |
| HorasugBar · - | — | [L53 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L53) looking, patrons, roomful, moment, rugged |
| HorasugBar · - | — | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L56) Heh, Doogie's, Drinks, Coldain, partaking, course, finest, meself, land |
| HorasugBar · 58 | doogle.valid | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L59) Horasug, visions, handle, place, ales, came |
| HorasugWaypoint · 67 | e.wp == 2 | [L69 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/horasug.lua#L69) See source |
| HorasugWaypoint · 90 | e.wp == 42 | SetAppearance 1 |
| HorasugSpawn · - | — | set\_timer "horasug\_hb", 9000 |
| event\_encounter\_load · - | — | register\_npc\_event "horasug" Event.waypoint\_arrive 115013 HorasugWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "horasug" Event.timer 115013 HorasugHeartbeat |
| event\_encounter\_load · - | — | register\_npc\_event "horasug" Event.spawn 115013 HorasugSpawn |

## T05241

**Hunter Tarvin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Hunter_Tarvin.lua)

NPC candidates 115092

**Inputs** · hail / thing / hunter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Hunter_Tarvin.lua#L3) strangers, stranger, gabbing, things, total |
| event\_say · 4 | e.message:findi("thing") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Hunter_Tarvin.lua#L5) Although, businesses, hunting, hunter, lately, little · request, directions, trade |
| event\_say · 6 | e.message:findi("hunter") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Hunter_Tarvin.lua#L7) Bein, Hehehe, Brell, shortcomings, wilderness, sometimes, babblin', escapin' · request, hunt, standing |

## T05242

**Initiate Corrith** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Initiate_Corrith.lua)

NPC candidates 115205

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "fight", math.random(30000) + 10000 |
| event\_timer · - | — | DoAnim 2 |
| event\_timer · - | — | DoAnim 7 |
| event\_timer · 10 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(115176) | DoAnim 2 |

## T05243

**Initiate Kroskain** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Initiate_Kroskain.lua)

NPC candidates 115203

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "talk", 320000 |
| event\_timer · - | — | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Initiate_Kroskain.lua#L8) Sir, Royt, Guard, face, side, wall |

## T05244

**Jorumin** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Jorumin.lua)

NPC candidates 115188

See the source for control flow or shared behavior.

## T05245

**Karey** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Karey.lua)

NPC candidates 115017

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Karey.lua#L3) patient, heheh, sorta · greeting, question · variable |

## T05246

**Kyla Frostbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Kyla_Frostbeard.lua)

NPC candidates 115149

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L6 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Kyla_Frostbeard.lua#L6) themselves, magicians, magician, little, call · directions, greeting, question |
| file · - | — | [L7 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Kyla_Frostbeard.lua#L7) accomplish, wristbands, completed, leggings, several · gratitude |
| file · - | — | silk\_boots 3 × Crushed Jaundice Gem #25829 + Torn Enchanted Silk Boots #24952 → Arch Mage's Boots #31076 · 100 XP |
| file · - | — | silk\_legs 3 × Nephrite #25816 + Torn Enchanted Silk Pantaloons #24950 → Arch Mage's Pantaloons #31075 · 100 XP |
| file · - | — | silk\_gloves 3 × Crushed Topaz #25832 + Torn Enchanted Silk Gloves #24955 → Arch Mage's Gloves #31074 · 100 XP |
| file · - | — | silk\_bracer 3 × Crushed Onyx Sapphire #25841 + Torn Enchanted Silk Wristband #24953 → Arch Mage's Warband #31073 · 100 XP |
| file · - | — | silk\_arms 3 × Flawed Topaz #25818 + Torn Enchanted Silk Sleeves #24951 → Arch Mage's Sleeves #31072 · 100 XP |
| file · - | — | silk\_chest 3 × Pristine Emerald #25807 + Torn Enchanted Silk Robe #24949 → Arch Mage's Robe #31071 · 100 XP |
| file · - | — | silk\_helmet 3 × Crushed Flame Opal #25837 + Torn Enchanted Silk Turban #24954 → Arch Mage's Crown #31070 · 100 XP |
| event\_say · - | — | [L30 quest\_text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Kyla_Frostbeard.lua#L30) variable |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05247

**Leifur** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Leifur.lua)

NPC candidates 115090

**Inputs** · hail / component / helm / breastplate / armplate / bracers / gauntlets / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Corroded Plate Boots #24931 → Resonant Boots #31041 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Corroded Plate Greaves #24929 → Resonant Greaves #31040 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Corroded Plate Gauntlets #24934 → Resonant Gauntlets #31039 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Corroded Plate Bracer #24932 → Resonant Bracer #31038 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Corroded Plate Vambraces #24930 → Resonant Vambraces #31037 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Corroded Breastplate #24928 → Resonant Breastplate #31036 · 100 XP |
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Corroded Plate Helmet #24933 → Resonant Helm #31035 · 100 XP |
| event\_say · 24>25 | player:GetFaction(NPC) \<= 3 → e.message:findi("hail") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Leifur.lua#L26) Forgive, Faydark, sentimental, components, enchanted, ancient, crossed |
| event\_say · 24>27 | player:GetFaction(NPC) \<= 3 → e.message:findi("component") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Leifur.lua#L28) breastplate, components, armplates, gauntlets, bracers |
| event\_say · 24>29 | player:GetFaction(NPC) \<= 3 → e.message:findi("helm") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Leifur.lua#L30) corroded, crushed, protect, require, create |
| event\_say · 24>31 | player:GetFaction(NPC) \<= 3 → e.message:findi("breastplate") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Leifur.lua#L32) breastplate, possession, corroded, diamonds, flawless |
| event\_say · 24>33 | player:GetFaction(NPC) \<= 3 → e.message:findi("armplate") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Leifur.lua#L34) Protection, vambraces, corroded, emeralds, flawed, plate · trade |
| event\_say · 24>35 | player:GetFaction(NPC) \<= 3 → e.message:findi("bracers") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Leifur.lua#L36) corroded, emeralds, bracers, crushed, require · request, directions |
| event\_say · 24>37 | player:GetFaction(NPC) \<= 3 → e.message:findi("gauntlets") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Leifur.lua#L38) Protecting, protection, gauntlets, important, corroded, crushed · request |
| event\_say · 24>39 | player:GetFaction(NPC) \<= 3 → e.message:findi("greaves") | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Leifur.lua#L40) salvageable, techniques, sapphires, anything, corroded · directions |
| event\_say · 24>41 | player:GetFaction(NPC) \<= 3 → e.message:findi("boots") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Leifur.lua#L42) Boots, However, comfortable, available, corroded, crushed, always · request, directions |
| event\_say · 44 | otherwise | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Leifur.lua#L45) entrust, quest |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05248

**Lieutenant Grimur** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lieutenant_Grimur.lua)

NPC candidates 115126

**Inputs** · hail / yap / dispute

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lieutenant_Grimur.lua#L3) dispute, settle · question |
| event\_say · 4 | e.message:findi("yap") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lieutenant_Grimur.lua#L5) ramblings, yerself, ain't, door, fool · conflict · variable |
| event\_say · 6 | e.message:findi("dispute") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lieutenant_Grimur.lua#L7) That's, Brell, Brell's, Table, Roasted, Mmmmm, Gravy, dishonest, mushrooms, argument, gingered, overcome |

## T05249

**Lieutenant Ulfur** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lieutenant_Ulfur.lua)

NPC candidates 115103

**Inputs** · hail / regiment / yes / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lieutenant_Ulfur.lua#L3) Lieutenant, Ulfur, Commander, Coldain, crossbows, crossbow, regiment, mammoth, fairer · greeting, question · variable |
| event\_say · 4 | e.message:findi("regiment") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lieutenant_Ulfur.lua#L5) Although, That's, crossbowmen, contingent, difference, endeavors, military · question · variable |
| event\_say · 6 | e.message:findi("yes") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lieutenant_Ulfur.lua#L7) Maybe, Coldain, Unfortunately, crossbows, sometime, yerself, future, though · request |
| event\_say · 8 | e.message:findi("no") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lieutenant_Ulfur.lua#L9) Heh, Almost, Anonymous, appreciate, absolvers, adversary, another, feelin' · gratitude |
| event\_waypoint\_arrive · 14 | e.wp == 15 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lieutenant_Ulfur.lua#L15) floor, yawns, lads, says, walk • signal 115104 • signal Guard\_Dobbs · 115206 • signal 115105 • signal Guard\_Enre · 115207 • signal 115107 • signal Guard\_Mason · 115208 • signal Guard\_Pert · 115109 • signal 115110 • signal Guard\_Gord · 115209 • signal Guard\_Bjorn · 115112 • signal 115113 • signal Guard\_Clorn · 115211 |

## T05250

**Lorekeeper Brita** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Brita.lua)

NPC candidates 115152

**Inputs** · hail / enchanter / cap / robe / sleeve / wristband / legging / boot / glove

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | player:GetFaction(NPC) \<= 3 → e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Brita.lua#L9) enchanters, themselves, enchanter, call, seek · directions, greeting, question |
| event\_say · 7>10 | player:GetFaction(NPC) \<= 3 → e.message:findi("enchanter") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Brita.lua#L11) accomplish, wristbands, completed, leggings, several · gratitude |
| event\_say · 7>12 | player:GetFaction(NPC) \<= 3 → e.message:findi("cap") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Brita.lua#L13) enchanted, crushed, pieces, turban, flame · request |
| event\_say · 7>14 | player:GetFaction(NPC) \<= 3 → e.message:findi("robe") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Brita.lua#L15) enchanted, wonderous, emeralds, pristine, fashion |
| event\_say · 7>16 | player:GetFaction(NPC) \<= 3 → e.message:findi("sleeve") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Brita.lua#L17) spellcasters, possession, enchanted, sleeves, create · request |
| event\_say · 7>18 | player:GetFaction(NPC) \<= 3 → e.message:findi("wristband") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Brita.lua#L19) Seek, wristguard, enchanted, sapphires, acquired, crushed · request, directions |
| event\_say · 7>20 | player:GetFaction(NPC) \<= 3 → e.message:findi("legging") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Brita.lua#L21) Three, pantaloons, enchanted, leggings, nephrite, fine |
| event\_say · 7>22 | player:GetFaction(NPC) \<= 3 → e.message:findi("boot") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Brita.lua#L23) Three, interesting, enchanted, harnessed, combined, footwear |
| event\_say · 7>24 | player:GetFaction(NPC) \<= 3 → e.message:findi("glove") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Brita.lua#L25) enchanted, crushed, gloves, imbue, power · request, directions |
| event\_say · 27 | otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Brita.lua#L28) entrust, quest |
| file · - | — | silk\_boots 3 × Crushed Jaundice Gem #25829 + Torn Enchanted Silk Boots #24952 → Beguiler's Slippers #31083 · 100 XP |
| file · - | — | silk\_legs 3 × Nephrite #25816 + Torn Enchanted Silk Pantaloons #24950 → Beguiler's Trousers #31082 · 100 XP |
| file · - | — | silk\_gloves 3 × Crushed Topaz #25832 + Torn Enchanted Silk Gloves #24955 → Beguiler's Gloves #31081 · 100 XP |
| file · - | — | silk\_bracer 3 × Crushed Onyx Sapphire #25841 + Torn Enchanted Silk Wristband #24953 → Beguiler's Wristguard #31080 · 100 XP |
| file · - | — | silk\_arms 3 × Flawed Topaz #25818 + Torn Enchanted Silk Sleeves #24951 → Beguiler's Sleeves #31079 · 100 XP |
| file · - | — | silk\_chest 3 × Pristine Emerald #25807 + Torn Enchanted Silk Robe #24949 → Beguiler's Robe #31078 · 100 XP |
| file · - | — | silk\_helmet 3 × Crushed Flame Opal #25837 + Torn Enchanted Silk Turban #24954 → Beguiler's Crown #31077 · 100 XP |
| event\_trade · 53 | Ulthork Meat Pie #1427 + Brita's Napkin #1417 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Brita.lua#L54) Ohh, Derrin, Mordin, apologize, probably, better, hungry, return · request • Faction Coldain #406 3 • Faction Dain Frostreaver IV #405 1 • Faction Kromrif #419 -1 • Faction Kromzek #448 -1 • QuestReward Used Pie Tin #1424 · XP 15000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05251

**Lorekeeper Derrin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Derrin.lua)

NPC candidates 115154

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Derrin.lua#L3) Temple, Lore, Previously, However, Dain, Frostreaver, offlanders, translated, understand, ancestors, contained · greeting |

## T05252

**Lorekeeper Einar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Einar.lua)

NPC candidates 115118

**Inputs** · hail / monk / cap / tunic / sleeve / legging / glove / bracer / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Eroded Leather Cap #24947 → Grand Master's Headband #31091 · 100 XP |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Eroded Leather Boots #24945 → Grand Master's Slippers #31097 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Eroded Leather Tunic #24942 → Grand Master's Chest Wraps #31092 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Eroded Leather Sleeves #24944 → Grand Master's Arm Wraps #31093 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Eroded Leather Gloves #24948 → Fist of the Grand Master #31095 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Eroded Leather Bracelet #24946 → Grand Master's Wrist Wraps #31094 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Eroded Leather Leggings #24943 → Grand Master's Leg Wraps #31096 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \<= 3 → e.message:findi("hail") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Einar.lua#L19) monkhood, yourself, chosen, call, path · directions, greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \<= 3 → e.message:findi("monk") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Einar.lua#L21) admirable, constant, leggings, physical, training |
| event\_say · 17>22 | player:GetFaction(NPC) \<= 3 → e.message:findi("cap") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Einar.lua#L23) sensitive, crushed, leather, protect, require |
| event\_say · 17>24 | player:GetFaction(NPC) \<= 3 → e.message:findi("tunic") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Einar.lua#L25) spectacular, diamonds, flawless, leather, magical |
| event\_say · 17>26 | player:GetFaction(NPC) \<= 3 → e.message:findi("sleeve") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Einar.lua#L27) Protection, emeralds, leather, sleeves, eroded, flawed · trade |
| event\_say · 17>28 | player:GetFaction(NPC) \<= 3 → e.message:findi("legging") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Einar.lua#L29) sapphires, leggings, wondrous, amazing, leather |
| event\_say · 17>30 | player:GetFaction(NPC) \<= 3 → e.message:findi("glove") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Einar.lua#L31) Protecting, protection, excellent, important, crushed, leather · request |
| event\_say · 17>32 | player:GetFaction(NPC) \<= 3 → e.message:findi("bracer") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Einar.lua#L33) bracelet, emeralds, bracers, crushed, leather · request, directions |
| event\_say · 17>34 | player:GetFaction(NPC) \<= 3 → e.message:findi("boot") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Einar.lua#L35) protection, protected, crushed, leather, portion · request, directions, question |
| event\_say · 37 | otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Einar.lua#L38) entrust, quest |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05253

**Lorekeeper Gundlt** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Gundlt.lua)

NPC candidates 115186

**Inputs** · hail / royal / crown

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Gundlt.lua#L3) Ahem, Lorekeeper, Gundlt, Grand, Historian, audiences, etiquette, dealings, ordained, records · greeting |
| event\_say · 4 | e.message:findi("royal") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Gundlt.lua#L5) Frostreaver, Dain, audience, educated, address, consult, course · question |
| event\_say · 6 | e.message:findi("crown") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Gundlt.lua#L7) 5, 6, Lord, Dain, Frostreaver, Remember, approximately, protective, approach, fiercely, forehead · greeting |

## T05254

**Lorekeeper Zorik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Zorik.lua)

NPC candidates 115153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L6 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Zorik.lua#L6) necromancers, necromancer, themselves, practice, magicks · directions, question |
| file · - | — | [L7 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Zorik.lua#L7) Excellent, undertake, weakling, skills, sight, tasks · question |
| file · - | — | [L8 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Zorik.lua#L8) wristbands, challenge, completed, leggings, sleeves · gratitude |
| file · - | — | silk\_boots 3 × Crushed Jaundice Gem #25829 + Torn Enchanted Silk Boots #24952 → Warlock's Boots #31069 · 100 XP |
| file · - | — | silk\_legs 3 × Nephrite #25816 + Torn Enchanted Silk Pantaloons #24950 → Warlock's Pantaloons #31068 · 100 XP |
| file · - | — | silk\_gloves 3 × Crushed Topaz #25832 + Torn Enchanted Silk Gloves #24955 → Warlock's Gloves #31067 · 100 XP |
| file · - | — | silk\_bracer 3 × Crushed Onyx Sapphire #25841 + Torn Enchanted Silk Wristband #24953 → Warlock's Wristguard #31066 · 100 XP |
| file · - | — | silk\_arms 3 × Flawed Topaz #25818 + Torn Enchanted Silk Sleeves #24951 → Warlock's Sleeves #31065 · 100 XP |
| file · - | — | silk\_chest 3 × Pristine Emerald #25807 + Torn Enchanted Silk Robe #24949 → Warlock's Robe #31064 · 100 XP |
| file · - | — | silk\_helmet 3 × Crushed Flame Opal #25837 + Torn Enchanted Silk Turban #24954 → Warlock's Crown #31063 · 100 XP |
| event\_say · - | — | [L31 quest\_text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Lorekeeper_Zorik.lua#L31) variable |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05255

**Loremaster Borannin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua)

NPC candidates 115016

**Inputs** · hail / for the crown / task / chore / brewing / accept this mission / advance my reputation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua#L5) Grand, Historian, people, seated, wisest, among, hear · greeting · variable |
| event\_say · 6 | e.message:findi("for the crown") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua#L7) Dain, Kromrif, commissioned, completing, loyalty, service, assign · request |
| event\_say · 8 | e.message:findi("task") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua#L9) Every, Dain, Fill, Kromrif, Dain's, consideration, assisting, combined, contents, obtained · request, gratitude • SummonCursorItem Preservationists Box #17102 |
| event\_say · 11 | e.message:findi("chore") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua#L12) Kromrif, Dain, Mordin, demonstrated, demonstrate, humbling, instruct, yourself · request • SummonCursorItem Borannin's Seal #1420 |
| event\_say · 14 | e.message:findi("brewing") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua#L15) Dain, Tanik, Greskil, Kael, Drakkel, circumstances, intelligence, opportunity, determine, important · request, gratitude, standing, question · variable |
| event\_say · 16 | e.message:findi("accept this mission") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua#L17) Scour, Giants, Discover, Tanik, Thurgadin, Mordin, Anyway, Brell, surrounding, acceptance, successful, findings, happened · request |
| event\_say · 18 | e.message:findi("advance my reputation") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua#L19) Brell, Lorekeepers, Tanik, Dain, Unfortunately, Ask, Rexx, Frostweaver, appropriate, information, components, carefully, direction · gratitude · variable |
| event\_trade · 26 | Runed Coldain Prayer Shawl #1199 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua#L27) Incredible, Dain's, Dain, Show, Runed, Prayer, Shawl, Chamberlain, Krystorf, immediately, determined, outlander, audience, perilous · request, directions, standing • QuestReward Runed Coldain Prayer Shawl #1199 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Frost Giant Toes #29125 + Frost Giant Toes #29125 + Frost Giant Toes #29125 + Frost Giant Toes #29125 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua#L30) \[task\] · Dain, appreciation, demonstrate, increase, further, happens · gratitude · variable • ColdainFaction ColdainFaction e • QuestReward Burlap Coldain Prayer Shawl #1175 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Burlap Coldain Prayer Shawl #1175 + Preserved Kromrif Heads #1174 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua#L34) \[chore\] · Cloth, Prayer, Shawl, specimens, complete, another, contest, council · variable • ColdainFaction ColdainFaction e • QuestReward Cloth Coldain Prayer Shawl #1176 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 37 | Cloth Coldain Prayer Shawl #1176 + Seal of Thoridain #1422 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua#L38) \[brewing\] · impressed, brewing, council, effort, prayer · gratitude · variable • ColdainFaction ColdainFaction e • QuestReward Seal of Thoridain #1422 + Woven Coldain Prayer Shawl #1177 · exp 50000 |
| event\_trade · 41 | Woven Coldain Prayer Shawl #1177 + Tanik's note #1560 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Borannin.lua#L42) Words, Fur-lined, Thurgadin, appreciation, reputation, gratitude, outlander, regarded · conflict · variable • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 5 • Faction Kromzek #448 -2 • Faction Kromrif #419 -10 • QuestReward Fur-Lined Coldain Prayer Shawl #1178 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| ColdainFaction · - | — | Faction Coldain #406 10 |
| ColdainFaction · - | — | Faction Dain Frostreaver IV #405 2 |
| ColdainFaction · - | — | Faction Kromzek #448 -1 |
| ColdainFaction · - | — | Faction Kromrif #419 -5 |

## T05256

**Loremaster Dorinan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua)

NPC candidates 115015

**Inputs** · hail / cleric / aid / helm / breastplate / armplate / bracer / boot / gauntlet / greave

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | priest\_legs 3 × Chipped Onyx Sapphire #25827 + Corroded Plate Greaves #24929 → Greaves of Forbidden Rites #31047 · 100 XP |
| file · - | — | priest\_gloves 3 × Crushed Lava Ruby #25840 + Corroded Plate Gauntlets #24934 → Gauntlets of Forbidden Rites #31046 · 100 XP |
| file · - | — | priest\_bracer 3 × Crushed Opal #25836 + Corroded Plate Bracer #24932 → Bracers of Forbidden Rites #31045 · 100 XP |
| file · - | — | priest\_arms 3 × Jaundice Gem #25815 + Corroded Plate Vambraces #24930 → Vambraces of Forbidden Rites #31044 · 100 XP |
| file · - | — | priest\_chest 3 × Black Marble #25805 + Corroded Breastplate #24928 → Breastplate of Forbidden Rites #31043 · 100 XP |
| file · - | — | priest\_helmet 3 × Crushed Onyx Sapphire #25841 + Corroded Plate Helmet #24933 → Crown of Forbidden Rites #31042 · 100 XP |
| event\_say · 24>25 | player:GetFaction(NPC) \<= 3 → e.message:findi("hail") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua#L26) Temple, Lore, homelands, stranger, looking, priests, seeking · greeting, standing, question · variable |
| event\_say · 24>27 | player:GetFaction(NPC) \<= 3 → e.message:findi("cleric") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua#L28) short-lived, conviction, potential, devotion, calling · question |
| event\_say · 24>29 | player:GetFaction(NPC) \<= 3 → e.message:findi("aid") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua#L30) breastplate, armplates, gauntlets, achieved, rewarded |
| event\_say · 24>31 | player:GetFaction(NPC) \<= 3 → e.message:findi("helm") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua#L32) interesting, protection, important, corroded, sapphire · request |
| event\_say · 24>33 | player:GetFaction(NPC) \<= 3 → e.message:findi("breastplate") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua#L34) breastplate, enchanted, corroded, attempt, create · request, directions |
| event\_say · 24>35 | player:GetFaction(NPC) \<= 3 → e.message:findi("armplate") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua#L36) Three, combination, interesting, harvested, vambraces, corroded |
| event\_say · 24>37 | player:GetFaction(NPC) \<= 3 → e.message:findi("bracer") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua#L38) Bracers, Simply, complete, corroded, crushed, enchant, bracer · directions |
| event\_say · 24>39 | player:GetFaction(NPC) \<= 3 → e.message:findi("boot") | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua#L40) Simply, corroded, emeralds, crushed, finding, things · request |
| event\_say · 24>41 | player:GetFaction(NPC) \<= 3 → e.message:findi("gauntlet") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua#L42) Strong, protection, gauntlets, important, corroded, powerful · directions |
| event\_say · 24>43 | player:GetFaction(NPC) \<= 3 → e.message:findi("greave") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua#L44) salvageable, techniques, sapphires, anything, corroded · directions |
| event\_say · 46 | otherwise | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua#L47) entrust, quest |
| event\_signal · 52 | e.signal == 1 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Dorinan.lua#L53) Grand, Historian, Loremaster, Borannin, Temple's, loremasters, disturbed, culture, history, library · directions |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05257

**Loremaster Einar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Einar.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L5 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Einar.lua#L5) monkhood, yourself, chosen, call, path · directions, greeting, question |
| file · - | — | [L6 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Einar.lua#L6) admirable, constant, leggings, physical, training |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Eroded Leather Boots #24945 → Grand Master's Slippers #31097 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Eroded Leather Leggings #24943 → Grand Master's Leg Wraps #31096 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Eroded Leather Gloves #24948 → Fist of the Grand Master #31095 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Eroded Leather Bracelet #24946 → Grand Master's Wrist Wraps #31094 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Eroded Leather Sleeves #24944 → Grand Master's Arm Wraps #31093 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Eroded Leather Tunic #24942 → Grand Master's Chest Wraps #31092 · 100 XP |
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Eroded Leather Cap #24947 → Grand Master's Headband #31091 · 100 XP |
| event\_say · - | — | [L30 quest\_text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Loremaster_Einar.lua#L30) variable |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05199

**Loremaster Sarl** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23%23Loremaster_Sarl.lua)

NPC candidates 115082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 2 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23%23Loremaster_Sarl.lua#L4) Let's, Burdael's, 50, recordin', platinum, remember, it'll, book · trade • SetAppearance 4 |
| event\_trade · 11 | platinum 50 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23%23Loremaster_Sarl.lua#L12) careful, pockets, change, ripped, comes · warning • QuestReward Worn Coldain Tome #18237 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05200

**Loremaster Sarl** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23Loremaster_Sarl.lua)

NPC candidates 115082

**Inputs** · hail / name.\* slain / dragon / black

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(115000) | depop 115000 |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23Loremaster_Sarl.lua#L9) Ahhh · greeting · variable |
| event\_say · 10 | (e.message:findi("name.\* slain")) and NPC.Grid == 22 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23Loremaster_Sarl.lua#L11) Dragon, Hmmm, Dragons, Follow, Library, interesting, ancient, contact, meeting, vaguely · question |
| event\_say · 13 | e.message:findi("dragon") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23Loremaster_Sarl.lua#L14) Dragons, Lore, Keeper, Bravest, Dragon, community, majestic, resident, contact, exactly · question |
| event\_say · 15 | e.message:findi("black") and NPC.X == 751 and NPC.Y == -225 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23Loremaster_Sarl.lua#L16) Excellent, lookin, we're • spawn2 ##Loremaster\_Sarl · 115000, 32, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_waypoint\_arrive · 23>24 | NPC.Grid == 31 → e.wp == 10 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23Loremaster_Sarl.lua#L25) Dragons, There's, Dain, Wurm, Giants, Dragon, Coldain, Heheh, countryside, ancestor, rampaged, recorded, against |
| event\_waypoint\_arrive · 23>26 | NPC.Grid == 31 → e.wp == 18 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23Loremaster_Sarl.lua#L27) Thurgadin, Centuries, Brell, Giant, peacefully, sacrificed, stranded, always, battle · request, standing |
| event\_waypoint\_arrive · 23>28 | NPC.Grid == 31 → e.wp == 25 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23Loremaster_Sarl.lua#L29) Froststone, Still, Ahhh, Remember, recordings, peaceful, history, library, tablets · directions |
| event\_waypoint\_arrive · 23>30 | NPC.Grid == 31 → e.wp == 27 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23Loremaster_Sarl.lua#L31) Coldain, Brell's, Even, Kromrif, fundamental, overcoming, vulnerable, knowledge, teachings |
| event\_waypoint\_arrive · 23>32 | NPC.Grid == 31 → e.wp == 29 | SetAppearance 4 |
| event\_waypoint\_arrive · 23>34 | NPC.Grid == 31 → e.wp == 33 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23Loremaster_Sarl.lua#L35) Sarl, particular, searching, finger, labels, volume |
| event\_waypoint\_arrive · 23>36 | NPC.Grid == 31 → e.wp == 34 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/%23Loremaster_Sarl.lua#L37) organized, anythin, fathers, strange, dragon · question |

## T05258

**Mandla Klolp** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mandla_Klolp.lua)

NPC candidates 115064

**Inputs** · hail / him \| husband

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mandla_Klolp.lua#L3) gamblin', handout, husband, lookin', married · question |
| event\_say · 4 | e.message:findi("him") or e.message:findi("husband") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mandla_Klolp.lua#L5) Yeah, somewheres, can't, learn, woman, he's · question |

## T05259

**Mauren Frostbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mauren_Frostbeard.lua)

NPC candidates 115216

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L6 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mauren_Frostbeard.lua#L6) themselves, wizards, wizard, call, seek · directions, greeting, question |
| file · - | — | [L7 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mauren_Frostbeard.lua#L7) accomplish, wristbands, completed, leggings, several · gratitude |
| file · - | — | silk\_boots 3 × Crushed Jaundice Gem #25829 + Torn Enchanted Silk Boots #24952 → Sage's Boots #31062 · 100 XP |
| file · - | — | silk\_legs 3 × Nephrite #25816 + Torn Enchanted Silk Pantaloons #24950 → Sage's Pantaloons #31061 · 100 XP |
| file · - | — | silk\_gloves 3 × Crushed Topaz #25832 + Torn Enchanted Silk Gloves #24955 → Sage's Gloves #31060 · 100 XP |
| file · - | — | silk\_bracer 3 × Crushed Onyx Sapphire #25841 + Torn Enchanted Silk Wristband #24953 → Sage's Bracelet #31059 · 100 XP |
| file · - | — | silk\_arms 3 × Flawed Topaz #25818 + Torn Enchanted Silk Sleeves #24951 → Sage's Sleeves #31058 · 100 XP |
| file · - | — | silk\_chest 3 × Pristine Emerald #25807 + Torn Enchanted Silk Robe #24949 → Sage's Robe #31057 · 100 XP |
| file · - | — | silk\_helmet 3 × Crushed Flame Opal #25837 + Torn Enchanted Silk Turban #24954 → Sage's Crown #31056 · 100 XP |
| event\_say · - | — | [L30 quest\_text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mauren_Frostbeard.lua#L30) variable |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05260

**Meg Tucter** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Meg_Tucter.lua)

NPC candidates 115161

**Inputs** · hail / pure enchanted velium / etching tool

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Meg_Tucter.lua#L3) Wakenin, Lands, communicate, reportedly, collected, somewhere, actually · directions |
| event\_say · 4 | e.message:findi("pure enchanted velium") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Meg_Tucter.lua#L5) Wow, Pure, Coldain, Tis, enchanted, expensive, materials, requires, combing · variable |
| event\_say · 6 | e.message:findi("etching tool") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Meg_Tucter.lua#L7) Talem, Brell, surprised, faceting, interest, recently, really · request, question • SummonCursorItem Etching Tools #8893 |

## T05261

**Mordin Frostcleaver** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mordin_Frostcleaver.lua)

NPC candidates 115159

**Inputs** · hail / tasks / tundrabear sandwich / snow bunny stew / ulthork meat pie / snow griffin souffle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mordin_Frostcleaver.lua#L8) Anyways, Velious, Thurgadin, offlanders, selection, supplyin', addition, catching · gratitude, greeting, question · variable |
| event\_say · 9 | e.message:findi("tasks") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mordin_Frostcleaver.lua#L10) Sorry, Borannin, seriously, sumthin, duties, lookin, crown · variable |
| event\_say · 11 | e.message:findi("tundrabear sandwich") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mordin_Frostcleaver.lua#L12) Dat's, Tundra, Kodiak, combine, product, mixin', bread, sauce |
| event\_say · 13 | e.message:findi("snow bunny stew") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mordin_Frostcleaver.lua#L14) Simple, Bunny, Stir, Mmmm, getcherself, flasks, hunksa, sauces, spices |
| event\_say · 15 | e.message:findi("ulthork meat pie") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mordin_Frostcleaver.lua#L16) Hmm, Been, Ulthork, Put, vinegar, mixin', spices, clump, dough |
| event\_say · 17 | e.message:findi("snow griffin souffle") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mordin_Frostcleaver.lua#L18) Thoridain, Borannin, finished, griffin, kitchen, special, spices · request |
| event\_trade · 25 | Borannin's Seal #1420 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mordin_Frostcleaver.lua#L26) Hullo, First, Leif, Should'n, Tundrabear, Don'tcha, sandwich, service, always, dinner, ferget · request, question · variable • QuestReward Leif's Napkin #1415 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Used Napkin #1419 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mordin_Frostcleaver.lua#L29) Next, Snow, Bunny, Missus, Coldheart, outlander, napkin, served, lemme, she's · request • Faction Coldain #406 2 • Faction Dain Frostreaver IV #405 1 • Faction Kromzek #448 -1 • Faction Kromrif #419 -1 • QuestReward Trita's Napkin #1416 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 35 | Dirty Pot #1423 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mordin_Frostcleaver.lua#L36) Letsee, Guard, Leif, Trita, Coldheart, Ulthork, Brita, She's, cookin, hungry, movin', check, smart • Faction Coldain #406 3 • Faction Dain Frostreaver IV #405 1 • Faction Kromzek #448 -1 • Faction Kromrif #419 -1 • QuestReward Brita's Napkin #1417 · XP 150000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Used Pie Tin #1424 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Mordin_Frostcleaver.lua#L43) Grand, Historian, outlander, favorite, griffin, souffle, dishes · question • Faction Coldain #406 3 • Faction Dain Frostreaver IV #405 1 • Faction Kromzek #448 -1 • Faction Kromrif #419 -1 • QuestReward Thoridain's Napkin #1418 · XP 200000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05262

**Nimren Stonecutter** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Nimren_Stonecutter.lua)

NPC candidates 115170

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Nimren_Stonecutter.lua#L3) somethin', needin', finest, fresh, mines · variable |

## T05263

**Normon Stonetooth** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Normon_Stonetooth.lua)

NPC candidates 115050

**Inputs** · hail / who are you / mine / secret / favor / stone

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Normon_Stonetooth.lua#L5) Somethin, invisible, greeting, intently, peering, reading · question |
| event\_say · 6 | e.message:findi("who are you") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Normon_Stonetooth.lua#L7) Name's, Normon, Stonetooth, continues, staring, speaks, miner, stone · question |
| event\_say · 8 | e.message:findi("mine") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Normon_Stonetooth.lua#L9) Sometimes, everything, whisperin', o'course, mundane, secrets |
| event\_say · 10 | e.message:findi("secret") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Normon_Stonetooth.lua#L11) wouldn't, listen, secret, can't, favor · question |
| event\_say · 12 | e.message:findi("favor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Normon_Stonetooth.lua#L13) Hakon, Stonetooth, sharpen, weapons, listen, proper, named · request, directions • SummonCursorItem Normon's axe #1690 |
| event\_say · 15 | e.message:findi("stone") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Normon_Stonetooth.lua#L16) Stonetooth, probably, remember, anymore, rightly, aroun' |
| event\_trade · 23 | Normon's axe #1691 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Normon_Stonetooth.lua#L24) Ahhhh, Use, Rock, somethin', language, yerself, noggin, stones · variable • QuestReward Velium Focus #1692 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05264

**Pearce Icefang** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pearce_Icefang.lua)

NPC candidates 115063

**Inputs** · hail / beastlord / armor / cap / tunic / sleeves / bracers / gloves / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | melee\_helmet 3 × Crushed Coral #25831 + Eroded Leather Cap #24947 → Crown of the Beastlord #5453 · 100 XP |
| file · - | — | melee\_chest 3 × Flawless Diamond #25814 + Eroded Leather Tunic #24942 → Chestguard of the Beastlord #5454 · 100 XP |
| file · - | — | melee\_arms 3 × Flawed Emerald #25821 + Eroded Leather Sleeves #24944 → Armband of the Beastlord #5455 · 100 XP |
| file · - | — | melee\_bracer 3 × Crushed Flame Emerald #25838 + Eroded Leather Bracelet #24946 → Bracer of the Beastlord #5456 · 100 XP |
| file · - | — | melee\_gloves 3 × Crushed Topaz #25832 + Eroded Leather Gloves #24948 → Gloves of the Beastlord #5457 · 100 XP |
| file · - | — | melee\_legs 3 × Flawed Sea Sapphire #25825 + Eroded Leather Leggings #24943 → Leggings of the Beastlord #5458 · 100 XP |
| file · - | — | melee\_boots 3 × Crushed Black Marble #25833 + Eroded Leather Boots #24945 → Boots of the Beastlord #5459 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \<= 3 → e.message:findi("hail") | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pearce_Icefang.lua#L19) beastlord, rumbling, speaks, speak, tone · directions, greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \<= 3 → e.message:findi("beastlord") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pearce_Icefang.lua#L21) protection, providing, elements, yourself, learned |
| event\_say · 17>22 | player:GetFaction(NPC) \<= 3 → e.message:findi("armor") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pearce_Icefang.lua#L23) components, leggings, bracers, sleeves, gloves · directions |
| event\_say · 17>24 | player:GetFaction(NPC) \<= 3 → e.message:findi("cap") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pearce_Icefang.lua#L25) interesting, protection, important, crushed, leather · request |
| event\_say · 17>26 | player:GetFaction(NPC) \<= 3 → e.message:findi("tunic") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pearce_Icefang.lua#L27) enchanted, diamonds, flawless, attempt, leather · request, directions |
| event\_say · 17>28 | player:GetFaction(NPC) \<= 3 → e.message:findi("sleeves") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pearce_Icefang.lua#L29) Three, combination, interesting, harnessed, emeralds, leather |
| event\_say · 17>30 | player:GetFaction(NPC) \<= 3 → e.message:findi("bracers") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pearce_Icefang.lua#L31) Bracers, Simply, bracelet, complete, emeralds, crushed, enchant · directions |
| event\_say · 17>32 | player:GetFaction(NPC) \<= 3 → e.message:findi("gloves") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pearce_Icefang.lua#L33) Strong, protection, enchanted, important, crushed, leather · directions |
| event\_say · 17>34 | player:GetFaction(NPC) \<= 3 → e.message:findi("leggings") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pearce_Icefang.lua#L35) Leggings, Three, However, sapphires, energies, journeys, somewhat, trickier · request, directions |
| event\_say · 17>36 | player:GetFaction(NPC) \<= 3 → e.message:findi("boots") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pearce_Icefang.lua#L37) Simply, crushed, finding, leather, marbles, eroded · request |
| event\_say · 39 | otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pearce_Icefang.lua#L40) entrust, quest |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05265

**Perkins Doughbeard** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Perkins_Doughbeard.lua)

NPC candidates 115158

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Perkins_Doughbeard.lua#L3) Velium, Keg, concerned, probably, alcohol, covered, former |

## T05266

**Petcas Coldbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Petcas_Coldbeard.lua)

NPC candidates 115141

**Inputs** · hail / souvenir

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Petcas_Coldbeard.lua#L3) \[souvenirs\] · Icy, Mug, Thurgadin, Whether, establishments, offlander, souvenirs, stories, welcome · greeting |
| event\_say · 4 | e.message:findi("souvenir") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Petcas_Coldbeard.lua#L5) Icy, Mug, 5, signature, pleasure, drinkin, kinfolk, pieces · trade |
| event\_trade · 12 | gold 5 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Petcas_Coldbeard.lua#L13) See source • QuestReward The Icy Mug Souvenir Stein #30145 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05267

**Pythic Urson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pythic_Urson.lua)

NPC candidates 115119

**Inputs** · hail / ale / mining / crud / boots / warriors

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pythic_Urson.lua#L3) drinking, resting, looks, turns, goes · question |
| event\_say · 4 | e.message:findi("ale") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pythic_Urson.lua#L5) Its, Coldain, Har, quenchin, anyways, wouldnt, doesnt, matter |
| event\_say · 6 | e.message:findi("mining") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pythic_Urson.lua#L7) Aye, Mining, Thats, Yer, together, hammer, boots, miner, quick · question |
| event\_say · 8 | e.message:findi("crud") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pythic_Urson.lua#L9) Mining, Mixture, Hard, whatever, velium, boots, fight, floor |
| event\_say · 10 | e.message:findi("boots") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pythic_Urson.lua#L11) different, possible, warriors, buildin, mixture |
| event\_say · 12 | e.message:findi("warriors") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pythic_Urson.lua#L13) together, mixture, acidic, needed, ahead · request, directions |
| event\_trade · 20 | Fresh Tree Sap #30058 + Bladder of Acidic Ooze #30060 | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Pythic_Urson.lua#L21) Didnt, valuables, together, anythin, bladder, carries · standing, question • QuestReward Dissolving Liquid #30061 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05268

**Rexx Frostweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Rexx_Frostweaver.lua)

NPC candidates 115167

**Inputs** · hail / prayer shawl / worthy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Rexx_Frostweaver.lua#L5) Hmmm, offlanders, business, platinum, cheated, foreign · trade, question |
| event\_say · 6 | e.message:findi("prayer shawl") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Rexx_Frostweaver.lua#L7) Gather, Five, Become, crystalline, beautiful, container, fur-lined, shardwurm · request • SummonCursorItem Glowing Bile Soaker #17879 |
| event\_say · 9 | e.message:findi("worthy") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Rexx_Frostweaver.lua#L10) Speak, Betti, Hurry, embroidered, worthiness, carefully, regarding, continue |
| event\_trade · 17 | Silk Coldain Prayer Shawl #1179 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Rexx_Frostweaver.lua#L18) Splendid, Grand, Historian, Dain, Frostreaver, doubtlessly, workmanship, beautiful, important, mentioned · standing · variable • QuestReward Silk Coldain Prayer Shawl #1179 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05287

**ronodun** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/ronodun.lua)

NPC candidates 115019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ronodunConversation · - | — | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/ronodun.lua#L5) Hullo, Petcas, Four, Line, dwarven, knock, quick, ales, down |
| ronodunConversation · 9 | Petcas.valid | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/ronodun.lua#L10) What's, youngster, rush · question |
| ronodunConversation · - | — | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/ronodun.lua#L13) Long, Pet, Grand, Historian, Thoridain's, Outta, daughter, studying, wouldn't, explain, nowhere |
| ronodunConversation · 16 | Petcas.valid | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/ronodun.lua#L17) That's, Grand, Historian's, protective, daughter, caught, mighty · question |
| ronodunConversation · - | — | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/ronodun.lua#L20) Dain, Thoridain's, refreshment, sentenced, highness, summoned, managed · standing |
| ronodunConversation · - | — | set\_timer "hiccup", 4000 |
| ronodunConversation · 24 | Petcas.valid | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/ronodun.lua#L25) Dain's, month's, sermons, better, bottom, coulda |
| ronodunConversation · 29 | Petcas.valid | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/ronodun.lua#L30) Ronodun, Drink, Grand, Historian, lookin', house, fast |
| ronodunConversation · - | — | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/ronodun.lua#L33) Pet, Yer, kind, most · gratitude |
| ronodunConversation · 36 | Petcas.valid | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/ronodun.lua#L37) Hahhahah, pleasure, remember, prayers, month, sayin |
| ronodunWaypoint · 43 | e.wp == 1 | [L45 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/ronodun.lua#L45) belches • SetAppearance 1 |
| ronodunWaypoint · 48 | e.wp == 45 | SetAppearance 1 |
| ronodunHeartbeat · 59 | e.timer == "hiccup" | [L60 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/ronodun.lua#L60) hiccups • stop\_timer "hiccup" |
| ronodunSpawn · - | — | set\_timer "ronodun\_hb", 8000 |
| event\_encounter\_load · - | — | register\_npc\_event "ronodun" Event.waypoint\_arrive 115019 ronodunWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "ronodun" Event.timer 115019 ronodunHeartbeat |
| event\_encounter\_load · - | — | register\_npc\_event "ronodun" Event.spawn 115019 ronodunSpawn |

## T05269

**Rumagur** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Rumagur.lua)

NPC candidates 115187

See the source for control flow or shared behavior.

## T05289

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "horasug" |
| file · - | — | load\_encounter "fronden" |
| file · - | — | load\_encounter "thoridain" |
| file · - | — | load\_encounter "ronodun" |

## T05270

**Talem Tucter** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Talem_Tucter.lua)

NPC candidates 115162

**Inputs** · hail / casing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Talem_Tucter.lua#L5) Gretespeign, craftmanship, sweetheart, brighten, necklace, traveler · directions, question |
| event\_say · 6 | e.message:findi("casing") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Talem_Tucter.lua#L7) Combine, Jeweler's, Borannin, completed, finished, platinum, pattern, product · trade |
| event\_trade · 14 | Velium etched rune #1859 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Talem_Tucter.lua#L15) Coldain, prerequisite, exceedingly, persistence, impossible, attempted · variable • QuestReward Velium etched rune #1859 + Rune Casing Pattern #2040 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05271

**Tavir** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Tavir.lua)

NPC candidates 115165

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Tavir.lua#L3) Brell, aerodynamic, calculating, resistance, advantage, measuring · variable |

## T05272

**Templar Franchus** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Templar_Franchus.lua)

NPC candidates 115204

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "command", 480000 |
| event\_timer · - | — | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Templar_Franchus.lua#L8) Thrust, remember, taught, block, slash, lads |

## T05273

**Templar Tingar** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Templar_Tingar.lua)

NPC candidates 115200

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "talk", 480000 |
| event\_timer · 9>11 | e.timer == "talk" → count == 1 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Templar_Tingar.lua#L12) Brell, inspire, wrath · question |
| event\_timer · 9>13 | e.timer == "talk" → count == 2 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Templar_Tingar.lua#L14) let's • [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Templar_Tingar.lua#L15) royght, face |

## T05274

**Terman Underbelly** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Terman_Underbelly.lua)

NPC candidates 115147

**Inputs** · hail / shaman / armor / coif / tunic / sleeve / bracer / gauntlet / legging / boot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | priest\_helmet 3 × Crushed Onyx Sapphire #25841 + Corroded Chain Coif #24940 → Rune Crafter's Helm #31007 · 100 XP |
| file · - | — | priest\_chest 3 × Black Marble #25805 + Corroded Chain Tunic #24935 → Rune Crafter's Breastplate #31008 · 100 XP |
| file · - | — | priest\_arms 3 × Jaundice Gem #25815 + Corroded Chain Sleeves #24937 → Rune Crafter's Vambraces #31009 · 100 XP |
| file · - | — | priest\_bracer 3 × Crushed Opal #25836 + Corroded Chain Bracer #24939 → Rune Crafter's Bracer #31010 · 100 XP |
| file · - | — | priest\_gloves 3 × Crushed Lava Ruby #25840 + Corroded Chain Gauntlets #24941 → Rune Crafter's Gauntlets #31011 · 100 XP |
| file · - | — | priest\_legs 3 × Chipped Onyx Sapphire #25827 + Corroded Chain Leggings #24936 → Rune Crafter's Greaves #31012 · 100 XP |
| event\_say · 17>18 | player:GetFaction(NPC) \<= 3 → e.message:findi("hail") | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Terman_Underbelly.lua#L19) rumbling, shaman, speaks, speak, tone · directions, greeting, question |
| event\_say · 17>20 | player:GetFaction(NPC) \<= 3 → e.message:findi("shaman") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Terman_Underbelly.lua#L21) protection, providing, elements, mystical, strength |
| event\_say · 17>22 | player:GetFaction(NPC) \<= 3 → e.message:findi("armor") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Terman_Underbelly.lua#L23) components, gauntlets, leggings, bracers, sleeves · directions |
| event\_say · 17>24 | player:GetFaction(NPC) \<= 3 → e.message:findi("coif") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Terman_Underbelly.lua#L25) interesting, protection, important, corroded, sapphire · request |
| event\_say · 17>26 | player:GetFaction(NPC) \<= 3 → e.message:findi("tunic") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Terman_Underbelly.lua#L27) enchanted, corroded, attempt, create, marble · request, directions |
| event\_say · 17>28 | player:GetFaction(NPC) \<= 3 → e.message:findi("sleeve") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Terman_Underbelly.lua#L29) Three, combination, interesting, harnessed, corroded, jaundice |
| event\_say · 17>30 | player:GetFaction(NPC) \<= 3 → e.message:findi("bracer") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Terman_Underbelly.lua#L31) Bracers, Simply, complete, corroded, crushed, enchant, bracer · directions |
| event\_say · 17>32 | player:GetFaction(NPC) \<= 3 → e.message:findi("gauntlet") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Terman_Underbelly.lua#L33) Strong, protection, gauntlets, important, corroded, powerful · directions |
| event\_say · 17>34 | player:GetFaction(NPC) \<= 3 → e.message:findi("legging") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Terman_Underbelly.lua#L35) Leggings, Three, However, sapphires, corroded, energies, journeys, somewhat · request, directions |
| event\_say · 17>36 | player:GetFaction(NPC) \<= 3 → e.message:findi("boot") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Terman_Underbelly.lua#L37) Simply, corroded, emeralds, crushed, finding, things · request |
| event\_say · 39 | otherwise | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Terman_Underbelly.lua#L40) entrust, quest |
| event\_trade · - | — | quest\_turn\_in e, 3, QUEST\_ITEMS, quest\_helper.thurg\_armor\_success |

## T05275

**Thermin Wandereye** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Thermin_Wandereye.lua)

NPC candidates 115069

**Inputs** · hail / they / quest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Thermin_Wandereye.lua#L3) Yeah, Wow, adventuring, adventurer, bloodstain, clothes, thought · question |
| event\_say · 4 | e.message:findi("they") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Thermin_Wandereye.lua#L5) Ooohh, They'll, everyone, laughing, fortune, always, glory |
| event\_say · 6 | e.message:findi("quest") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Thermin_Wandereye.lua#L7) calculate, efficient, princess, figured, haven't · hunt |

## T05288

**thoridain** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/thoridain.lua)

NPC candidates 115135, 115191, 115197, 115194, 115021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| thoridainLecture · - | — | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/thoridain.lua#L5) Always, underfoot, farther, stature, common, larger |
| thoridainLecture · - | — | signal Bintain · 115197, 1, 6000 |
| thoridainLecture · - | — | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/thoridain.lua#L9) Coldain, Brell's, Even, Kromrif, fundamental, overcoming, vulnerable, knowledge, teachings |
| thoridainLecture · - | — | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/thoridain.lua#L12) Allow, Instead, participated, tournament, fighting, snowball, studies |
| thoridainLecture · - | — | signal Doriggan · 115191, 1, 6000 |
| thoridainLecture · - | — | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/thoridain.lua#L16) Dain, announcement, information, traitorous, certainly, discovery |
| thoridainSpawn · - | — | set\_timer "start", 360000 |
| thoridainSpawn · - | — | set\_timer "thoridain\_hb", 90000 |
| dorigganWaypoint · 35 | e.wp == 5 | SetAppearance 1 |
| bintainSignal · - | — | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/thoridain.lua#L42) Kromrif, thickheaded, explains, dern |
| bintainSignal · - | — | signal Arikain · 115194, 1, 6000 |
| arikainSignal · - | — | [L47 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/thoridain.lua#L47) Lorran's, Dain, Grand, Historian, whispers, wonder, he's, made, wise |
| dorigganSignal · 51 | e.signal == 1 | [L52 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/thoridain.lua#L52) loudly, snores • signal Durfa · 115021, 1, 6000 |
| dorigganSignal · 54 | e.signal == 2 | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/thoridain.lua#L55) See source • signal Grand\_Historian\_Thoridain · 115135, 1, 14000 |
| dorigganSignal · 57 | e.signal == 3 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/thoridain.lua#L58) Grand, Historian, Thoridain • start 11 |
| durfaSignal · 64 | e.signal == 1 | [L65 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/thoridain.lua#L65) Doriggan, pinches • signal Doriggan · 115191, 2 |
| thoridainSignal · - | — | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/encounters/thoridain.lua#L71) Young, Doriggan, position, standing, corner, easier, focus · directions |
| thoridainSignal · - | — | signal Doriggan · 115191, 3 |
| event\_encounter\_load · - | — | register\_npc\_event "thoridain" Event.timer 115135 thoridainHeartbeat |
| event\_encounter\_load · - | — | register\_npc\_event "thoridain" Event.spawn 115135 thoridainSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "thoridain" Event.waypoint\_arrive 115191 dorigganWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "thoridain" Event.signal 115197 bintainSignal |
| event\_encounter\_load · - | — | register\_npc\_event "thoridain" Event.signal 115194 arikainSignal |
| event\_encounter\_load · - | — | register\_npc\_event "thoridain" Event.signal 115191 dorigganSignal |
| event\_encounter\_load · - | — | register\_npc\_event "thoridain" Event.signal 115021 durfaSignal |
| event\_encounter\_load · - | — | register\_npc\_event "thoridain" Event.signal 115135 thoridainSignal |

## T05276

**Timer** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Timer.lua)

NPC candidates 115004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "zonereset", 7200000 |
| event\_timer · - | — | stop\_timer "zonereset" |

## T05277

**Tobart Dirkins** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Tobart_Dirkins.lua)

NPC candidates 115164

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Tobart_Dirkins.lua#L3) Broken, Glacier, comfortable, downstairs, signature, interest, platinum · directions, greeting, trade · variable |
| event\_trade · 10 | platinum 1 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Tobart_Dirkins.lua#L11) Thurgadin, interested, barkeep, enjoy, bars, if'n · gratitude • QuestReward The Broken Glacier Souvenir Mug #30146 · XP 5 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05278

**Trademaster Kroven** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Trademaster_Kroven.lua)

NPC candidates 115073

**Inputs** · burin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("burin") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Trademaster_Kroven.lua#L5) You'll, Round, Ulthork, Molkor, fletching, swordfish, attatch, wrapped, skill · variable |
| event\_trade · 12 | Blank rune #1852 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Trademaster_Kroven.lua#L13) Fine, Grand, Historian, Father, Brell, Show, Grimthor, especially, fletching, knowledge, necessary, outlander · variable • QuestReward Blank rune #1852 + Prayer to Brell #18281 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05279

**Travit Conwil** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Travit_Conwil.lua)

NPC candidates 115093

**Inputs** · hail / unfortunate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Travit_Conwil.lua#L3) Uuuhh, Mayhap, unfortunate, somethin', happens, private, friend · standing |
| event\_say · 4 | e.message:findi("unfortunate") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Travit_Conwil.lua#L5) Maybe, straight, suddenly, holdin', thought, taught · standing, question |

## T05280

**Trita Coldheart** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Trita_Coldheart.lua)

NPC candidates 115075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | Frost Bunny Stew #1426 + Trita's Napkin #1416 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Trita_Coldheart.lua#L7) Snow, Bunny, Stew, Mordin, haven't, tasted, thanks, quite, dear · request, gratitude · variable • Faction Coldain #406 2 • Faction Dain Frostreaver IV #405 1 • Faction Kromzek #448 -1 • Faction Kromrif #419 -1 • QuestReward Dirty Pot #1423 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05281

**Ungdin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Ungdin.lua)

NPC candidates 115008

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Ungdin.lua#L5) Uuuuhhh, Mining, Dain, Yessiree, sssoooooo, fearless, hanging, leader, doin' · question · variable |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Ungdin.lua#L11) Hmmm, 50, Whew, platinum, coming, giving, pieces, cough · trade |
| event\_trade · 13 | player:GetFactionValue(NPC) \>= 0 and Velium Delivery Note #1725 + platinum 50 | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Ungdin.lua#L14) retrieving, platinum, darts, hands, large · trade • QuestReward A shipment of Velium Ore #29064 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05282

**Valdicar Shadowfrost** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Valdicar_Shadowfrost.lua)

NPC candidates 115077

**Inputs** · hail / guts / contract

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Valdicar_Shadowfrost.lua#L3) Normally, Someday, adventurous, initiative, refreshing, quarters, private · greeting |
| event\_say · 4 | e.message:findi("guts") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Valdicar_Shadowfrost.lua#L5) contracts, negotiate, although, chuckles, scabbard |
| event\_say · 6 | e.message:findi("contract") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Valdicar_Shadowfrost.lua#L7) Unfortunately, Farewell, currently, i'll, none · variable |

## T05283

**Yates the Butler** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Yates_the_Butler.lua)

NPC candidates 115079

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Yates_the_Butler.lua#L3) Thaaaaanks, disconcerting, privately, residence, presence, terribly · standing |

## T05284

**You** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/You.lua)

NPC candidates 115230

**Inputs** · hail / oh brell, thank you for protecting me and seeing me through my trials. forgive me for the things I think and say and do that displease you. Please reveal to me your will and bless me with the patience and obedience to do that which you desire. amen

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "proxsay", 2000 |
| event\_timer · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25 |
| event\_timer · - | — | stop\_timer "proxsay" |
| event\_proximity\_say · 23 | e.message:findi("hail") and player.GM | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/You.lua#L24) variable |
| event\_proximity\_say · 31 | count == 3 | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/You.lua#L32) Coldain, materializes, inspired, pattern, ground, sacred |

