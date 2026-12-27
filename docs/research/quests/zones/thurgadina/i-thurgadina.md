# The City of Thurgadin · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Adia Coldbeard](#i07145) · [Agar](#i07146) · [Argash](#i07147) · [Arikain](#i07148) · [Avalanche](#i07149) · [Battlepriest Daragor](#i07150) · [Betti Frostweaver](#i07151) · [Bintain](#i07152) · [Boris](#i07153) · [Brimgald Brightsteel](#i07154) · [Brina Snowfox](#i07155) · [Captain Njall](#i07156) · [Clifus](#i07157) · [Cobi Frostbeard](#i07158) · [Dalgrim Underbelly](#i07159) · [Dardek Bladewright](#i07160) · [Doogle McBanick](#i07161) · [Doriggan](#i07162) · [Durfa](#i07163) · [Durgan Bottlenip](#i07164) · [Elder Reevis](#i07165) · [Erdarf Restil](#i07166) · [Fergus Sawdust](#i07167) · [Foreman Felspar](#i07168) · [Frostpaw](#i07169) · [Frundle Frenkler](#i07170) · [Gilthan Brittleblade](#i07171) · [Glatigi](#i07172) · [Grand Historian Thoridain](#i07173) · [Grimthor Brewbeard](#i07174) · [Guard Baldvin](#i07175) · [Guard Bjorn](#i07176) · [Guard Clorn](#i07177) · [Guard Dagur](#i07178) · [Guard Dobbs](#i07179) · [Guard Enre](#i07180) · [Guard Eyvindur](#i07181) · [Guard Gord](#i07182) · [Guard Leif](#i07183) · [Guard Mason](#i07184) · [Guard Pert](#i07185) · [Hakon Brightsteel](#i07186) · [Horasug](#i07187) · [Hunter Tarvin](#i07188) · [Initiate Corrith](#i07189) · [Initiate Kroskain](#i07190) · [Initiate Sirchthain](#i07191) · [Jorumin](#i07192) · [Karey](#i07193) · [Kyla Frostbeard](#i07194) · [Leifur](#i07195) · [Lieutenant Grimur](#i07196) · [Lieutenant Ulfur](#i07197) · [Lorekeeper Brita](#i07198) · [Lorekeeper Derrin](#i07199) · [Lorekeeper Einar](#i07200) · [Lorekeeper Gundlt](#i07201) · [Lorekeeper Zorik](#i07202) · [Loremaster Borannin](#i07203) · [Loremaster Dorinan](#i07204) · [Loremaster Fronden](#i07205) · [Loremaster Sarl](#i07143) · [Loremaster Sarl](#i07144) · [Mandla Klolp](#i07206) · [Mauren Frostbeard](#i07207) · [Meg Tucter](#i07208) · [Mordin Frostcleaver](#i07209) · [Nimren Stonecutter](#i07210) · [Normon Stonetooth](#i07211) · [Pearce Icefang](#i07212) · [Perkins Doughbeard](#i07213) · [Petcas Coldbeard](#i07214) · [Pythic Urson](#i07215) · [Rexx Frostweaver](#i07216) · [Ronodun](#i07217) · [Rumagur](#i07218) · [Saramor](#i07219) · [Talem Tucter](#i07220) · [Tavir](#i07221) · [Templar Franchus](#i07222) · [Templar Tingar](#i07223) · [Terman Underbelly](#i07224) · [Thermin Wandereye](#i07225) · [Tobart Dirkins](#i07226) · [Trademaster Kroven](#i07227) · [Travit Conwil](#i07228) · [Trita Coldheart](#i07229) · [Ungdin](#i07230) · [Valdicar Shadowfrost](#i07231) · [Yates the Butler](#i07232) · [You](#i07233)

## I07145

**Adia Coldbeard** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Adia_Coldbeard.lua)

NPC candidates 115140

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | gold 5 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Adia_Coldbeard.lua#L8) Patronage, Enjoy, often, visit · directions, gratitude • SummonItem The Icy Mug Souvenir Stein #30145 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07146

**Agar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Agar.lua)

NPC candidates 115160

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Agar.lua#L7) Right, Mebbe, outlanders, openin', puttin', satchel, gander · trade, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07147

**Argash** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua)

NPC candidates 115166

**Inputs** · hail / coif / tunic / sleeves / bracer / gauntlets / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L11) Greetin's, punishment, gauntlets, greatest, leggings, possibly · question · variable |
| event\_say · 13 | e.message:findi("coif") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L14) sensitive, corroded, crushed, protect, require |
| event\_say · 16 | e.message:findi("tunic") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L17) spectacular, corroded, diamonds, flawless, magical |
| event\_say · 19 | e.message:findi("sleeves") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L20) Protection, corroded, emeralds, sleeves, flawed, chain · trade |
| event\_say · 22 | e.message:findi("bracer") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L23) corroded, emeralds, bracers, crushed, require · request, directions · variable |
| event\_say · 25 | e.message:findi("gauntlets") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L26) Protecting, protection, gauntlets, important, corroded, crushed · request |
| event\_say · 28 | e.message:findi("leggings") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L29) ingredients, salvageable, techniques, sapphires, anything · directions |
| event\_say · 31 | e.message:findi("boots") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L32) protection, protected, corroded, crushed, portion · request, directions, question |
| event\_trade · 37 | Corroded Chain Coif #24940 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L38 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L38) reward, smiles, warmly, hands · gratitude • [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L39) done · variable • SummonItem Runed Scout's Helm #31014 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 46 | Corroded Chain Tunic #24935 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L47 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L47) reward, smiles, warmly, hands · gratitude • [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L48) done · variable • SummonItem Runed Scout's Breastplate #31015 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 55 | Corroded Chain Sleeves #24937 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L56 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L56) reward, smiles, warmly, hands · gratitude • [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L57) done · variable • SummonItem Runed Scout's Vambraces #31016 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 64 | Corroded Chain Bracer #24939 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L65 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L65) reward, smiles, warmly, hands · gratitude • [L66 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L66) done · variable • SummonItem Runed Scout's Bracer #31017 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 73 | Corroded Chain Gauntlets #24941 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L74 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L74) reward, smiles, warmly, hands · gratitude • [L75 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L75) done · variable • SummonItem Runed Scout's Gauntlets #31018 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 82 | Corroded Chain Leggings #24936 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L83 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L83) reward, smiles, warmly, hands · gratitude • [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L84) done · variable • SummonItem Runed Scout's Greaves #31019 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 91 | Corroded Chain Boots #24938 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L92 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L92) reward, smiles, warmly, hands · gratitude • [L93 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Argash.lua#L93) done · variable • SummonItem Runed Scout's Boots #31020 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07148

**Arikain** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Arikain.lua)

NPC candidates 115025, 115194

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Arikain.lua#L6) Lorran's, Dain, Grand, Historian, whispers, wonder, he's, made, wise |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07149

**Avalanche** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Avalanche.lua)

Empty file. No dialogue inferred.

## I07150

**Battlepriest Daragor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua)

NPC candidates 115033

**Inputs** · hail / i am a paladin / partake of your quests / helm / breastplate / armplate / bracer / gauntlet / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L11) distinguished, themselves, knights, paladin, service · directions, greeting, question · variable |
| event\_say · 13 | e.message:findi("i am a paladin") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L14) accoutrements, distinguish, chivalrous, brethren, yourself · directions, question |
| event\_say · 16 | e.message:findi("partake of your quests") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L17) Excellent, breastplate, components, armplates, gauntlets, honorable · request, gratitude |
| event\_say · 19 | e.message:findi("helm") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L20) corroded, crushed, protect, require, create |
| event\_say · 22 | e.message:findi("breastplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L23) breastplate, possession, corroded, diamonds, flawless |
| event\_say · 25 | e.message:findi("armplate") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L26) Protection, vambraces, corroded, emeralds, flawed, plate · trade |
| event\_say · 28 | e.message:findi("bracer") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L29) corroded, emeralds, bracers, crushed, require · request, directions |
| event\_say · 31 | e.message:findi("gauntlet") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L32) Protecting, protection, gauntlets, important, corroded, crushed · request |
| event\_say · 34 | e.message:findi("greaves") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L35) salvageable, techniques, sapphires, anything, corroded · directions |
| event\_say · 37 | e.message:findi("boots") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L38) Boots, However, comfortable, available, corroded, crushed, always · request, directions |
| event\_trade · 43 | Corroded Plate Helmet #24933 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L44 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L44) reward, smiles, warmly, hands · gratitude • [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L45) done · variable • SummonItem Runed Protector's Helm #31021 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 52 | Corroded Breastplate #24928 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L53 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L53) reward, smiles, warmly, hands · gratitude • [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L54) done · variable • SummonItem Runed Protector's Breastplate #31022 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 61 | Corroded Plate Vambraces #24930 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L62 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L62) reward, smiles, warmly, hands · gratitude • [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L63) done · variable • SummonItem Runed Protector's Vambraces #31023 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 70 | Corroded Plate Bracer #24932 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L71 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L71) reward, smiles, warmly, hands · gratitude • [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L72) done · variable • SummonItem Runed Protector's Bracer #31024 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 79 | Corroded Plate Gauntlets #24934 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L80 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L80) reward, smiles, warmly, hands · gratitude • [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L81) done · variable • SummonItem Runed Protector's Gauntlets #31025 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 88 | Corroded Plate Greaves #24929 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L89 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L89) reward, smiles, warmly, hands · gratitude • [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L90) done · variable • SummonItem Runed Protector's Greaves #31026 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 97 | Corroded Plate Boots #24931 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L98 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L98) reward, smiles, warmly, hands · gratitude • [L99 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Battlepriest_Daragor.lua#L99) done · variable • SummonItem Runed Protector's Boots #31027 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07151

**Betti Frostweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Betti_Frostweaver.lua)

NPC candidates 115168

**Inputs** · hail / embroidered prayer shawl / embroidered shawl / sacred coldain thread

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Betti_Frostweaver.lua#L10) interest, doesn't, pattern, sewing, cold · greeting, question |
| event\_say · 11 | e.message:findi("embroidered prayer shawl") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Betti_Frostweaver.lua#L12) Coldain, embroidered, fashioning, carefully, demanding, embroider • SummonItem Embroidered Shawl Pattern #1833 |
| event\_say · 14 | e.message:findi("embroidered shawl") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Betti_Frostweaver.lua#L15) Coldain, embroidered, fashioning, carefully, demanding, embroider • SummonItem Embroidered Shawl Pattern #1833 |
| event\_say · 17 | e.message:findi("sacred coldain thread") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Betti_Frostweaver.lua#L18) embroidered, manticore, resulting, whiskers, combine |
| event\_trade · 23 | Embroidered Coldain Prayer Shawl #1198 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Betti_Frostweaver.lua#L24) Spectacular, You'll, Show, Gilthan, Brell, craftsmanship, embroidered, outlander, artistry, finished · directions, standing • SummonItem Embroidered Coldain Prayer Shawl #1198 • SummonItem Runed Prayer Shawl pattern #1849 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07152

**Bintain** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Bintain.lua)

NPC candidates 115197, 115028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Bintain.lua#L6) Kromrif, thickheaded, explains, dern |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07153

**Boris** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Boris.lua)

NPC candidates 115078

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Boris.lua#L7) Dis, Valdicar, propertee, sumthin, master, privot · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07154

**Brimgald Brightsteel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Brimgald_Brightsteel.lua)

NPC candidates 115169

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Brimgald_Brightsteel.lua#L7) Thurgadin, Lucky, department, purchasin', aspirin', smithin', finest · question · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07155

**Brina Snowfox** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Brina_Snowfox.lua)

NPC candidates 115171

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Brina_Snowfox.lua#L8) Thurgadin, Care, sculptures, purchase, sketches, doesn't, artist · question · variable |

## I07156

**Captain Njall** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua)

NPC candidates 115114

**Inputs** · hail / i am interested / helm / breastplate / armplates / bracers / gauntlets / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L11) Captain, Njall, Thurgadin, interested, commander, archers, swifter, welcome · directions, greeting · variable |
| event\_say · 13 | e.message:findi("i am interested") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L14) Aye, Unfortunately, breastplate, components, armplates, enchanted, gauntlets · request, gratitude |
| event\_say · 16 | e.message:findi("helm") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L17) corroded, crushed, protect, require, create |
| event\_say · 19 | e.message:findi("breastplate") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L20) breastplate, possession, corroded, diamonds, flawless |
| event\_say · 22 | e.message:findi("armplates") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L23) Protection, vambraces, corroded, emeralds, flawed, plate · trade |
| event\_say · 25 | e.message:findi("bracers") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L26) corroded, emeralds, bracers, crushed, require · request, directions |
| event\_say · 28 | e.message:findi("gauntlets") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L29) Protecting, protection, gauntlets, important, corroded, crushed · request |
| event\_say · 31 | e.message:findi("greaves") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L32) salvageable, techniques, sapphires, anything, corroded · directions |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L35) Boots, However, comfortable, available, corroded, crushed, always · request, directions |
| event\_trade · 40 | Corroded Plate Helmet #24933 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L41) done • SummonItem Champion's Crown #31084 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 48 | Corroded Breastplate #24928 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L49) done • SummonItem Champion's Breastplate #31085 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 56 | Corroded Plate Vambraces #24930 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L57) done • SummonItem Champion's Vambraces #31086 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 64 | Corroded Plate Bracer #24932 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L65) done • SummonItem Champion's Bracer #31087 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 72 | Corroded Plate Gauntlets #24934 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L73) done • SummonItem Champion's Gauntlets #31088 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 80 | Corroded Plate Greaves #24929 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L81) done • SummonItem Champion's Greaves #31089 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 88 | Corroded Plate Boots #24931 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Captain_Njall.lua#L89) done • SummonItem Champion's Boots #31090 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07157

**Clifus** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Clifus.lua)

NPC candidates 115089

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Clifus.lua#L7) Yeah, drinkin', somethin, lookin', called, didn't · question · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07158

**Cobi Frostbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua)

NPC candidates 115150

**Inputs** · hail / druid / tunic / cap / sleeves / gloves / bracers / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L11) yourself, manling, calls, druid, call · directions, greeting, question |
| event\_say · 13 | e.message:findi("druid") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L14) admirable, guardian, leggings, nature's, struggle · directions |
| event\_say · 16 | e.message:findi("tunic") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L17) enchanted, attempt, leather, create, eroded · request, directions |
| event\_say · 19 | e.message:findi("cap") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L20) interesting, protection, important, sapphire, crushed · request |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L23) Three, combination, interesting, harvested, jaundice, leather |
| event\_say · 25 | e.message:findi("gloves") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L26) Strong, protection, important, powerful, crushed, leather · directions |
| event\_say · 28 | e.message:findi("bracers") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L29) Bracers, Simply, complete, crushed, enchant, leather, bracer · directions |
| event\_say · 31 | e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L32) Leggings, Three, However, sapphires, energies, journeys, somewhat, trickier · request, directions |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L35) Simply, emeralds, crushed, finding, leather, eroded · request |
| event\_trade · 40 | Eroded Leather Cap #24947 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L41) done • SummonItem Rowyl's Circlet of Nature #31049 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 48 | Eroded Leather Tunic #24942 + Black Marble #25805 + Black Marble #25805 + Black Marble #25805 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L49) done • SummonItem Rowyl's Chestguard of Nature #31050 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 56 | Eroded Leather Sleeves #24944 + Jaundice Gem #25815 + Jaundice Gem #25815 + Jaundice Gem #25815 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L57) done • SummonItem Rowyl's Vambraces of Nature #31051 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 64 | Eroded Leather Bracelet #24946 + Crushed Opal #25836 + Crushed Opal #25836 + Crushed Opal #25836 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L65) done • SummonItem Rowyl's Bracer of Nature #31052 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 72 | Eroded Leather Gloves #24948 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 | [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L73) done • SummonItem Rowyl's Gauntlets of Nature #31053 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 80 | Eroded Leather Leggings #24943 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 | [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L81) done • SummonItem Rowyl's Greaves of Nature #31054 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 88 | Eroded Leather Boots #24945 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Cobi_Frostbeard.lua#L89) done • SummonItem Rowyl's Boots of Nature #31055 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07159

**Dalgrim Underbelly** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua)

NPC candidates 115146

**Inputs** · hail / right materials / helm / breastplate / armplate / bracer / gauntlet / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L11) shadowknights, necromancy, materials, actually, merchant |
| event\_say · 13 | e.message:findi("right materials") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L14) Glad, breastplate, interested, armplates, gauntlets, materials · variable |
| event\_say · 16 | e.message:findi("helm") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L17) corroded, crushed, protect, require, create |
| event\_say · 19 | e.message:findi("breastplate") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L20) breastplate, possession, corroded, diamonds, flawless |
| event\_say · 22 | e.message:findi("armplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L23) Protection, vambraces, corroded, emeralds, flawed, plate · trade |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L26) corroded, emeralds, bracers, crushed, require · request, directions |
| event\_say · 28 | e.message:findi("gauntlet") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L29) Protecting, protection, gauntlets, important, corroded, crushed · request |
| event\_say · 31 | e.message:findi("greaves") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L32) salvageable, techniques, sapphires, anything, corroded · directions |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L35) Boots, However, comfortable, available, corroded, crushed, always · request, directions |
| event\_trade · 40 | Corroded Plate Helmet #24933 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L41) done • SummonItem Dark Runed Crown #31000 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 48 | Corroded Breastplate #24928 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L49) done • SummonItem Dark Runed Breastplate #31001 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 56 | Corroded Plate Vambraces #24930 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L57) done • SummonItem Dark Runed Vambraces #31002 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 64 | Corroded Plate Bracer #24932 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L65) done • SummonItem Dark Runed Bracer #31003 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 72 | Corroded Plate Gauntlets #24934 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L73) done • SummonItem Dark Runed Gauntlets #31004 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 80 | Corroded Plate Greaves #24929 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L81) done • SummonItem Dark Runed Greaves #31005 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 88 | Corroded Plate Boots #24931 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dalgrim_Underbelly.lua#L89) done • SummonItem Dark Runed Boots #31006 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07160

**Dardek Bladewright** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dardek_Bladewright.lua)

NPC candidates 115253

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dardek_Bladewright.lua#L6) Yeah, Dardek, Can't, Bah, Hurry, Coldain, Coffee, favorite, minutes, talkin', willin', drink · question |
| event\_waypoint\_arrive · 11 | NPC.X \> -120 and NPC.Y \< -420 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dardek_Bladewright.lua#L12) Alright, glistening, certain, coffee, smile, didn · question |
| event\_trade · 20 | qglobals\["warrior\_pre"\] == "4" and ? #60289 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dardek_Bladewright.lua#L21) Mmm, Thurgadin, Alright, business, nothing, best, down, head |
| event\_trade · 35>36 | NPC.X \> -142 and NPC.Y \< -402 → qglobals\["warrior\_pre"\] == "4" and ? #60285 + ? #60286 + ? #60288 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Dardek_Bladewright.lua#L38) Korbuk, Brimblade · request • set\_global "warrior\_pre", "5", 5, "F" • SummonItem ? #60292 • depop\_with\_timer 115253 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07161

**Doogle McBanick** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Doogle_McBanick.lua)

NPC candidates 115142

**Inputs** · hail / mug

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Doogle_McBanick.lua#L7) business, drinkin, suggest, welcome, ain't · greeting |
| event\_say · 8 | e.message:findi("mug") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Doogle_McBanick.lua#L9) Mug, anything, mugs, yeah |
| event\_trade · 15 | gold 3 | SummonItem Doogle's Signature Souvenir Mug #30147 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 22 | e.signal == 1 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Doogle_McBanick.lua#L23) Horasug, brings · greeting, question • signal Horasug · 115013, 3, 8000 |
| event\_signal · 25 | e.signal == 2 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Doogle_McBanick.lua#L26) exactly, vision · question • signal Horasug · 115013, 4 |
| event\_signal · 28 | e.signal == 3 | signal Horasug · 115013, 5, 7000 |
| event\_signal · 30 | e.signal == 4 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Doogle_McBanick.lua#L31) Horasug, visions, handle, place, ales, came |

## I07162

**Doriggan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Doriggan.lua)

Empty file. No dialogue inferred.

## I07163

**Durfa** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Durfa.lua)

NPC candidates 115021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Durfa.lua#L6) Doriggan, pinches |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07164

**Durgan Bottlenip** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Durgan_Bottlenip.lua)

NPC candidates 115163

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Durgan_Bottlenip.lua#L7) dwarven, fine, swig |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07165

**Elder Reevis** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Elder_Reevis.lua)

NPC candidates 115068

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Elder_Reevis.lua#L7) yessiree, reminds, gather, sayin', ain't · request, greeting, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07166

**Erdarf Restil** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Erdarf_Restil.lua)

NPC candidates 115120

**Inputs** · hail / priestly magic / old one / haven't done

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Erdarf_Restil.lua#L7) Huh, Don't, Coldain, interrupt, enjoying, priestly, better, doesnt · question |
| event\_say · 9 | e.message:findi("priestly magic") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Erdarf_Restil.lua#L10) Aye, taken, chat, chit, idle |
| event\_say · 12 | e.message:findi("old one") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Erdarf_Restil.lua#L13) Dain, bothering, performed, contract, merchant, haven't |
| event\_say · 15 | e.message:findi("haven't done") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Erdarf_Restil.lua#L16) Crystal, Caverns, adventured, understand, artifacts, attempted, impressed |
| event\_trade · 22 | Sceptre of the Coldain Ancients #30269 | [L23 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Erdarf_Restil.lua#L23) Hrm, Haha, channeling, strangely, persuade, sceptres, ancient · request, question • SummonItem Gem of Persuasion #30270 • AddEXP 25000 • depop\_with\_timer |
| event\_trade · 29 | Bottle of Karsin Acid #30271 | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Erdarf_Restil.lua#L30) contens, heavily, trinket, bottle, drinks • SummonItem Gem of Persuasion #30270 • AddEXP 25000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07167

**Fergus Sawdust** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Fergus_Sawdust.lua)

NPC candidates 115065

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Fergus_Sawdust.lua#L9) Nope, carpentry, somethin', anything, raised, can't · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07168

**Foreman Felspar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua)

NPC candidates 115087

**Inputs** · hail / new set of armor / coif / tunic / sleeves / bracer / gauntlets / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L11) Thurgadin, Minin, Company, Unfortunately, engineered, attackin', materials, unwelcome, critters · greeting · variable |
| event\_say · 13 | e.message:findi("new set of armor") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L14) Excellent, gauntlets, leggings, stealthy, bracers, fitting · variable |
| event\_say · 16 | e.message:findi("coif") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L17) sensitive, corroded, crushed, protect, require |
| event\_say · 19 | e.message:findi("tunic") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L20) spectacular, corroded, diamonds, flawless, magical |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L23) Protection, corroded, emeralds, sleeves, flawed, chain · trade |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L26) corroded, emeralds, bracers, crushed, require · request, directions · variable |
| event\_say · 28 | e.message:findi("gauntlets") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L29) Protecting, protection, gauntlets, important, corroded, crushed · request |
| event\_say · 31 | e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L32) ingredients, salvageable, techniques, sapphires, anything · directions |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L35) protection, protected, corroded, crushed, portion · request, directions, question |
| event\_trade · 40 | Corroded Chain Coif #24940 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L41) reward, smiles, warmly, hands · gratitude • [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L42) done · variable • SummonItem Brigand's Circlet #31028 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 49 | Corroded Chain Tunic #24935 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L50 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L50) reward, smiles, warmly, hands · gratitude • [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L51) done · variable • SummonItem Brigand's Chestguard #31029 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 58 | Corroded Chain Sleeves #24937 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L59 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L59) reward, smiles, warmly, hands · gratitude • [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L60) done · variable • SummonItem Brigand's Vambraces #31030 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 67 | Corroded Chain Bracer #24939 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L68 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L68) reward, smiles, warmly, hands · gratitude • [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L69) done · variable • SummonItem Brigand's Bracer #31031 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 76 | Corroded Chain Gauntlets #24941 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L77 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L77) reward, smiles, warmly, hands · gratitude • [L78 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L78) done · variable • SummonItem Brigand's Gauntlets #31032 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 85 | Corroded Chain Leggings #24936 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L86 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L86) reward, smiles, warmly, hands · gratitude • [L87 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L87) done · variable • SummonItem Brigand's Greaves #31033 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 94 | Corroded Chain Boots #24938 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L95 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L95) reward, smiles, warmly, hands · gratitude • [L96 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Foreman_Felspar.lua#L96) done · variable • SummonItem Brigand's Boots #31034 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07169

**Frostpaw** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Frostpaw.lua)

Empty file. No dialogue inferred.

## I07170

**Frundle Frenkler** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Frundle_Frenkler.lua)

NPC candidates 115006

**Inputs** · velium vapors / velium vial

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("velium vapors") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Frundle_Frenkler.lua#L10) First, That's, combine, fashion, seeking, family, people · question |
| event\_say · 9>11 | e.message:findi("velium vapors") → not player:HasItem(17513) | SummonItem Velium Purifier #17513 |
| event\_say · 12 | e.message:findi("velium vial") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Frundle_Frenkler.lua#L13) crystalline, correctly, remember, quality, finish |
| event\_say · 12>14 | e.message:findi("velium vial") → not player:HasItem(17513) | SummonItem Velium Purifier #17513 |

## I07171

**Gilthan Brittleblade** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Gilthan_Brittleblade.lua)

NPC candidates 115172

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Embroidered Coldain Prayer Shawl #1198 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Gilthan_Brittleblade.lua#L10) Been, Add, Fire, Show, Trademaster, Kroven, represents, anyone's, enduring, religion, together · question • SummonItem Embroidered Coldain Prayer Shawl #1198 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07172

**Glatigi** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Glatigi.lua)

Empty file. No dialogue inferred.

## I07173

**Grand Historian Thoridain** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Grand_Historian_Thoridain.lua)

NPC candidates 115135

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 10 | Thoridain's Napkin #1418 + Snow Griffin Souffle #1428 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Grand_Historian_Thoridain.lua#L11) Seal, appreciation, adversaries, compliments, wonderful, personal · request · variable • SummonItem Seal of Thoridain #1422 • AddEXP 200000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · 18 | Snow Griffin Souffle #1428 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Grand_Historian_Thoridain.lua#L19) compliments, wonderful, dish · variable • AddEXP 5000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07174

**Grimthor Brewbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Grimthor_Brewbeard.lua)

NPC candidates 115049

**Inputs** · cutlass fish oil / liquid velium

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("cutlass fish oil") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Grimthor_Brewbeard.lua#L10) Grab, Iceclad, Cutlass, Place, extractor, yourself, whatcha, waters, catch • SummonItem Fish oil extractor #17514 |
| event\_say · 12 | e.message:findi("liquid velium") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Grimthor_Brewbeard.lua#L13) Collect, together, alcohol, rubbing, barrel, bottle · request |
| event\_trade · 18 | Etched Rune #1856 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Grimthor_Brewbeard.lua#L19) You're, Next, Iceclad, Cutlass, Royal, Kromrif, Show, Talem, Tucker, successful, fletching, outlander, resulting, combine · conflict • SummonItem Etched Rune #1856 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07175

**Guard Baldvin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Baldvin.lua)

NPC candidates 115132

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Baldvin.lua#L7) Beyond, respectful, carcass, meself, people, gates |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07176

**Guard Bjorn** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Bjorn.lua)

NPC candidates 115112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Bjorn.lua#L7) Lieutenant, chuckles, saying · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07177

**Guard Clorn** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Clorn.lua)

NPC candidates 115113, 115211

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Clorn.lua#L7) Lieutenant, chuckles, saying · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07178

**Guard Dagur** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Dagur.lua)

NPC candidates 115133

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Dagur.lua#L10) Thurgadin, slippery, welcome, bridge, watch, best · greeting · variable |
| event\_say · 9>12>14 | e.message:findi("hail") → entities:IsMobSpawnedByNpcTypeID(115132) → baldvin | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Dagur.lua#L15) Aye, wouldn't, fallin |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07179

**Guard Dobbs** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Dobbs.lua)

NPC candidates 115206, 115104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Dobbs.lua#L7) Lieutenant, chuckles, saying · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07180

**Guard Enre** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Enre.lua)

NPC candidates 115105, 115207

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Enre.lua#L7) Lieutenant, chuckles, saying · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07181

**Guard Eyvindur** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Eyvindur.lua)

NPC candidates 115131

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Eyvindur.lua#L7) Dain, offlanders, ordered, along, speak, city |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07182

**Guard Gord** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Gord.lua)

NPC candidates 115110, 115209

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Gord.lua#L7) Lieutenant, chuckles, saying · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07183

**Guard Leif** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Leif.lua)

NPC candidates 115030, 115198

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Leif's Napkin #1415 + Tundrabear Sandwich #1425 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Leif.lua#L10) Bearmeat, Bread, outlander, derned, i'll · gratitude · variable • SummonItem Used Napkin #1419 • AddEXP 50000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · 17 | Tundrabear Sandwich #1425 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Leif.lua#L18) Bearmeat, Bread, outlander, derned, i'll · gratitude · variable • AddEXP 5000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07184

**Guard Mason** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Mason.lua)

NPC candidates 115208, 115107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Mason.lua#L7) Lieutenant, chuckles, saying · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07185

**Guard Pert** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Pert.lua)

NPC candidates 115109

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Guard_Pert.lua#L7) Lieutenant, chuckles, saying · request |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07186

**Hakon Brightsteel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Hakon_Brightsteel.lua)

NPC candidates 115134

**Inputs** · hail / stonetooth sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Hakon_Brightsteel.lua#L10) Busy, sharpened, cranky, miners, tools |
| event\_say · 11 | e.message:findi("stonetooth sent me") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Hakon_Brightsteel.lua#L12) Stonetooth, Eeegads, Legend, Velium, Ore, nothin', sharpen, drinks, melted, repair · request, question |
| event\_trade · 17 | Normon's axe #1690 + Small Piece of Velium #22569 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Hakon_Brightsteel.lua#L18) Excellent, Hakon, Watch, Stonetooth, unfamiliar, sharpens, whistles, repairs, steins · variable • Faction Coldain #406 5 • Faction Dain Frostreaver IV #405 5 • Faction Kromzek #448 -10 • Faction Kromrif #419 -10 • AddEXP 1000 • SummonItem Normon's axe #1691 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07187

**Horasug** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Horasug.lua)

Empty file. No dialogue inferred.

## I07188

**Hunter Tarvin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Hunter_Tarvin.lua)

NPC candidates 115092

**Inputs** · hail / thing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Hunter_Tarvin.lua#L7) strangers, stranger, gabbing, things, total |
| event\_say · 9 | e.message:findi("thing") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Hunter_Tarvin.lua#L10) Although, businesses, hunting, hunter, lately, little · request, directions, trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07189

**Initiate Corrith** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Initiate_Corrith.lua)

NPC candidates 115040, 115205

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "2", 30000 |
| event\_timer · - | — | DoAnim 2 |

## I07190

**Initiate Kroskain** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Initiate_Kroskain.lua)

NPC candidates 115038, 115203

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "1", 320000 |
| event\_timer · - | — | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Initiate_Kroskain.lua#L10) Sir, Royt, Guard, face, side, wall |

## I07191

**Initiate Sirchthain** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Initiate_Sirchthain.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reset\_timer · - | — | set\_timer "2", math.floor((math.random() \* 40 + 10) \* 1000) |
| event\_spawn · - | — | reset\_timer reset\_timer |
| event\_timer · - | — | DoAnim 2 |
| event\_timer · - | — | reset\_timer reset\_timer |

## I07192

**Jorumin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Jorumin.lua)

Empty file. No dialogue inferred.

## I07193

**Karey** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Karey.lua)

NPC candidates 115017

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Karey.lua#L7) patient, heheh, sorta · greeting, question · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07194

**Kyla Frostbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua)

NPC candidates 115149

**Inputs** · hail / i am a magician / cap / robe / sleeves / wristbands / leggings / boots / gloves

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L11) themselves, magicians, magician, little, call · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a magician") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L14) accomplish, wristbands, completed, leggings, several · gratitude |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L17) enchanted, crushed, pieces, turban, flame · request |
| event\_say · 19 | e.message:findi("robe") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L20) enchanted, emeralds, pristine, receive, wildest · request |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L23) spellcasters, possession, enchanted, sleeves, create · request |
| event\_say · 25 | e.message:findi("wristbands") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L26) Seek, enchanted, sapphires, wristband, acquired, crushed · request, directions |
| event\_say · 28 | e.message:findi("leggings") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L29) Three, pantaloons, enchanted, nephrite, fine, pair |
| event\_say · 31 | e.message:findi("boots") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L32) Three, interesting, enchanted, harnessed, combined, footwear |
| event\_say · 34 | e.message:findi("gloves") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L35) enchanted, crushed, gloves, imbue, power · request, directions |
| event\_trade · 40 | Torn Enchanted Silk Turban #24954 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L41) reward, smiles, warmly, hands · gratitude • [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L42) done · variable • SummonItem Arch Mage's Crown #31070 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 49 | Torn Enchanted Silk Robe #24949 + Pristine Emerald #25807 + Pristine Emerald #25807 + Pristine Emerald #25807 | [L50 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L50) reward, smiles, warmly, hands · gratitude • [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L51) done · variable • SummonItem Arch Mage's Robe #31071 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 58 | Torn Enchanted Silk Sleeves #24951 + Flawed Topaz #25818 + Flawed Topaz #25818 + Flawed Topaz #25818 | [L59 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L59) reward, smiles, warmly, hands · gratitude • [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L60) done · variable • SummonItem Arch Mage's Sleeves #31072 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 67 | Torn Enchanted Silk Wristband #24953 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L68 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L68) reward, smiles, warmly, hands · gratitude • [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L69) done · variable • SummonItem Arch Mage's Warband #31073 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 76 | Torn Enchanted Silk Gloves #24955 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L77 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L77) reward, smiles, warmly, hands · gratitude • [L78 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L78) done · variable • SummonItem Arch Mage's Gloves #31074 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 85 | Torn Enchanted Silk Pantaloons #24950 + Nephrite #25816 + Nephrite #25816 + Nephrite #25816 | [L86 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L86) reward, smiles, warmly, hands · gratitude • [L87 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L87) done · variable • SummonItem Arch Mage's Pantaloons #31075 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 94 | Torn Enchanted Silk Boots #24952 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 | [L95 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L95) reward, smiles, warmly, hands · gratitude • [L96 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Kyla_Frostbeard.lua#L96) done · variable • SummonItem Arch Mage's Boots #31076 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07195

**Leifur** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua)

NPC candidates 115090

**Inputs** · hail / what components / helm / breastplate / armplate / bracer / gauntlet / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L11) Forgive, Faydark, sentimental, components, enchanted, ancient, crossed |
| event\_say · 13 | e.message:findi("what components") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L14) breastplate, components, armplates, gauntlets, bracers |
| event\_say · 16 | e.message:findi("helm") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L17) corroded, crushed, protect, require, create |
| event\_say · 19 | e.message:findi("breastplate") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L20) breastplate, possession, corroded, diamonds, flawless |
| event\_say · 22 | e.message:findi("armplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L23) Protection, vambraces, corroded, emeralds, flawed, plate · trade |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L26) corroded, emeralds, bracers, crushed, require · request, directions |
| event\_say · 28 | e.message:findi("gauntlet") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L29) Protecting, protection, gauntlets, important, corroded, crushed · request |
| event\_say · 31 | e.message:findi("greaves") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L32) salvageable, techniques, sapphires, anything, corroded · directions |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L35) Boots, However, comfortable, available, corroded, crushed, always · request, directions |
| event\_trade · 40 | Corroded Plate Helmet #24933 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L41) done • SummonItem Resonant Helm #31035 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 48 | Corroded Breastplate #24928 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L49) done • SummonItem Resonant Breastplate #31036 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 56 | Corroded Plate Vambraces #24930 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L57) done • SummonItem Resonant Vambraces #31037 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 64 | Corroded Plate Bracer #24932 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L65) done • SummonItem Resonant Bracer #31038 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 72 | Corroded Plate Gauntlets #24934 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L73) done • SummonItem Resonant Gauntlets #31039 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 80 | Corroded Plate Greaves #24929 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L81) done • SummonItem Resonant Greaves #31040 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 88 | Corroded Plate Boots #24931 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Leifur.lua#L89) done • SummonItem Resonant Boots #31041 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07196

**Lieutenant Grimur** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lieutenant_Grimur.lua)

NPC candidates 115126

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lieutenant_Grimur.lua#L7) dispute, settle · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07197

**Lieutenant Ulfur** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lieutenant_Ulfur.lua)

NPC candidates 115103

**Inputs** · hail / regiment / yes / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | start 30 |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lieutenant_Ulfur.lua#L15) Lieutenant, Ulfur, Commander, Coldain, crossbows, crossbow, regiment, mammoth, fairer · greeting, question · variable |
| event\_say · 17 | e.message:findi("regiment") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lieutenant_Ulfur.lua#L18) Although, That's, crossbowmen, contingent, difference, endeavors, military · question · variable |
| event\_say · 20 | e.message:findi("yes") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lieutenant_Ulfur.lua#L21) Maybe, Coldain, Unfortunately, crossbows, sometime, yerself, future, though · request |
| event\_say · 23 | e.message:findi("no") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lieutenant_Ulfur.lua#L24) Heh, Almost, Anonymous, appreciate, absolvers, adversary, another, feelin' · gratitude |
| event\_waypoint\_arrive · 29 | e.wp == 15 | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lieutenant_Ulfur.lua#L30) floor, yawns, lads, says, walk • signal Guard\_Dobbs · 115104, 0 • signal Guard\_Dobbs · 115206, 0 • signal Guard\_Enre · 115105, 0 • signal Guard\_Enre · 115207, 0 • signal Guard\_Mason · 115107, 0 • signal Guard\_Mason · 115208, 0 • signal Guard\_Pert · 115109, 0 • signal Guard\_Gord · 115110, 0 • signal Guard\_Gord · 115209, 0 • signal Guard\_Bjorn · 115112, 0 • signal Guard\_Clorn · 115113, 0 • signal Guard\_Clorn · 115211, 0 |

## I07198

**Lorekeeper Brita** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua)

NPC candidates 115152

**Inputs** · hail / i am an enchanter / cap / robe / sleeves / wristbands / leggings / boots / gloves

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L11) enchanters, themselves, enchanter, call, seek · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am an enchanter") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L14) accomplish, wristbands, completed, leggings, several · gratitude |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L17) enchanted, crushed, pieces, turban, flame · request |
| event\_say · 19 | e.message:findi("robe") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L20) enchanted, wonderous, emeralds, pristine, fashion |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L23) spellcasters, possession, enchanted, sleeves, create · request |
| event\_say · 25 | e.message:findi("wristbands") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L26) Seek, wristguard, enchanted, sapphires, acquired, crushed · request, directions |
| event\_say · 28 | e.message:findi("leggings") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L29) Three, pantaloons, enchanted, leggings, nephrite, fine |
| event\_say · 31 | e.message:findi("boots") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L32) Three, interesting, enchanted, harnessed, combined, footwear |
| event\_say · 34 | e.message:findi("gloves") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L35) enchanted, crushed, gloves, imbue, power · request, directions |
| event\_trade · 40 | Ulthork Meat Pie #1427 + Brita's Napkin #1417 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L41) Ohh, Derrin, Mordin, apologize, probably, better, hungry, return · request • SummonItem Used Pie Tin #1424 • AddEXP 150000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 48 | Ulthork Meat Pie #1427 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L49) Ohh, Derrin, apologize, probably, better, hungry, snappy • AddEXP 5000 |
| event\_trade · 51 | Torn Enchanted Silk Turban #24954 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L52) done • SummonItem Beguiler's Crown #31077 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 59 | Torn Enchanted Silk Robe #24949 + Pristine Emerald #25807 + Pristine Emerald #25807 + Pristine Emerald #25807 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L60) done • SummonItem Beguiler's Robe #31078 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 67 | Torn Enchanted Silk Sleeves #24951 + Flawed Topaz #25818 + Flawed Topaz #25818 + Flawed Topaz #25818 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L68) done • SummonItem Beguiler's Sleeves #31079 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 75 | Torn Enchanted Silk Wristband #24953 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L76) done • SummonItem Beguiler's Wristguard #31080 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 83 | Torn Enchanted Silk Gloves #24955 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L84) done • SummonItem Beguiler's Gloves #31081 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 91 | Torn Enchanted Silk Pantaloons #24950 + Nephrite #25816 + Nephrite #25816 + Nephrite #25816 | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L92) done • SummonItem Beguiler's Trousers #31082 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 99 | Torn Enchanted Silk Boots #24952 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 | [L100 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Brita.lua#L100) done • SummonItem Beguiler's Slippers #31083 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07199

**Lorekeeper Derrin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Derrin.lua)

NPC candidates 115154

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Derrin.lua#L7) Temple, Lore, Previously, However, Dain, Frostreaver, offlanders, translated, understand, ancestors, contained · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07200

**Lorekeeper Einar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua)

NPC candidates 115118

**Inputs** · hail / i am a monk / cap / tunic / sleeves / leggings / gloves / bracers / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L11) monkhood, yourself, chosen, call, path · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a monk") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L14) admirable, constant, leggings, physical, training |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L17) sensitive, crushed, leather, protect, require |
| event\_say · 19 | e.message:findi("tunic") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L20) spectacular, diamonds, flawless, leather, magical |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L23) Protection, emeralds, leather, sleeves, eroded, flawed · trade |
| event\_say · 25 | e.message:findi("leggings") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L26) sapphires, leggings, wondrous, amazing, leather |
| event\_say · 28 | e.message:findi("gloves") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L29) Protecting, protection, excellent, important, crushed, leather · request |
| event\_say · 31 | e.message:findi("bracers") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L32) bracelet, emeralds, bracers, crushed, leather · request, directions |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L35) protection, protected, crushed, leather, portion · request, directions, question |
| event\_trade · 40 | Eroded Leather Cap #24947 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L41) reward, smiles, warmly, hands · gratitude • [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L42) done · variable • SummonItem Grand Master's Headband #31091 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 49 | Eroded Leather Tunic #24942 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L50 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L50) reward, smiles, warmly, hands · gratitude • [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L51) done · variable • SummonItem Grand Master's Chest Wraps #31092 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 58 | Eroded Leather Sleeves #24944 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L59 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L59) reward, smiles, warmly, hands · gratitude • [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L60) done · variable • SummonItem Grand Master's Arm Wraps #31093 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 67 | Eroded Leather Bracelet #24946 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L68 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L68) reward, smiles, warmly, hands · gratitude • [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L69) done · variable • SummonItem Grand Master's Wrist Wraps #31094 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 76 | Eroded Leather Gloves #24948 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L77 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L77) reward, smiles, warmly, hands · gratitude • [L78 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L78) done · variable • SummonItem Fist of the Grand Master #31095 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 85 | Eroded Leather Leggings #24943 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L86 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L86) reward, smiles, warmly, hands · gratitude • [L87 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L87) done · variable • SummonItem Grand Master's Leg Wraps #31096 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 94 | Eroded Leather Boots #24945 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L95 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L95) reward, smiles, warmly, hands · gratitude • [L96 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Einar.lua#L96) done · variable • SummonItem Grand Master's Slippers #31097 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07201

**Lorekeeper Gundlt** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Gundlt.lua)

NPC candidates 115186, 115007

**Inputs** · hail / royal / crown

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Gundlt.lua#L7) Ahem, Lorekeeper, Gundlt, Grand, Historian, audiences, etiquette, dealings, ordained, records · greeting |
| event\_say · 9 | e.message:findi("royal") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Gundlt.lua#L10) Frostreaver, Dain, audience, educated, address, consult, course · question |
| event\_say · 12 | e.message:findi("crown") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Gundlt.lua#L13) 5, 6, Lord, Dain, Frostreaver, Remember, approximately, protective, approach, fiercely, forehead · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07202

**Lorekeeper Zorik** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua)

NPC candidates 115153

**Inputs** · hail / i am a necromancer / undertake your tasks / cap / robe / sleeves / wristbands / leggings / boots / gloves

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L11) necromancers, necromancer, themselves, practice, magicks · directions, question |
| event\_say · 13 | e.message:findi("i am a necromancer") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L14) Excellent, undertake, weakling, skills, sight, tasks · question |
| event\_say · 16 | e.message:findi("undertake your tasks") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L17) wristbands, challenge, completed, leggings, sleeves · gratitude |
| event\_say · 19 | e.message:findi("cap") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L20) enchanted, crushed, pieces, turban, flame · request |
| event\_say · 22 | e.message:findi("robe") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L23) enchanted, emeralds, pristine, receive, wildest · request |
| event\_say · 25 | e.message:findi("sleeves") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L26) spellcasters, possession, enchanted, sleeves, create · request |
| event\_say · 28 | e.message:findi("wristbands") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L29) Seek, enchanted, sapphires, wristband, acquired, crushed · request, directions |
| event\_say · 31 | e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L32) Three, pantaloons, enchanted, nephrite, fine, pair |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L35) Three, interesting, enchanted, harnessed, combined, footwear |
| event\_say · 37 | e.message:findi("gloves") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L38) enchanted, crushed, gloves, imbue, power · request, directions |
| event\_trade · 43 | Torn Enchanted Silk Turban #24954 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 | [L44 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L44) reward, smiles, warmly, hands · gratitude • [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L45) done · variable • SummonItem Warlock's Crown #31063 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 52 | Torn Enchanted Silk Robe #24949 + Pristine Emerald #25807 + Pristine Emerald #25807 + Pristine Emerald #25807 | [L53 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L53) reward, smiles, warmly, hands · gratitude • [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L54) done · variable • SummonItem Warlock's Robe #31064 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 61 | Torn Enchanted Silk Sleeves #24951 + Flawed Topaz #25818 + Flawed Topaz #25818 + Flawed Topaz #25818 | [L62 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L62) reward, smiles, warmly, hands · gratitude • [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L63) done · variable • SummonItem Warlock's Sleeves #31065 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 70 | Torn Enchanted Silk Wristband #24953 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L71 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L71) reward, smiles, warmly, hands · gratitude • [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L72) done · variable • SummonItem Warlock's Wristguard #31066 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 79 | Torn Enchanted Silk Gloves #24955 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L80 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L80) reward, smiles, warmly, hands · gratitude • [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L81) done · variable • SummonItem Warlock's Gloves #31067 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 88 | Torn Enchanted Silk Pantaloons #24950 + Nephrite #25816 + Nephrite #25816 + Nephrite #25816 | [L89 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L89) reward, smiles, warmly, hands · gratitude • [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L90) done · variable • SummonItem Warlock's Pantaloons #31068 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 97 | Torn Enchanted Silk Boots #24952 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 | [L98 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L98) reward, smiles, warmly, hands · gratitude • [L99 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Lorekeeper_Zorik.lua#L99) done · variable • SummonItem Warlock's Boots #31069 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07203

**Loremaster Borannin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua)

NPC candidates 115016

**Inputs** · hail / duties for the crown / task / chore / brewing / accept this mission / advance my reputation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua#L10) Grand, Historian, people, seated, wisest, among, hear · greeting · variable |
| event\_say · 11 | e.message:findi("duties for the crown") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua#L12) Dain, Kromrif, commissioned, completing, loyalty, service, assign · request |
| event\_say · 13 | e.message:findi("task") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua#L14) Every, Dain, Fill, Kromrif, Dain's, consideration, assisting, combined, contents, obtained · request, gratitude • SummonItem Preservationists Box #17102 |
| event\_say · 16 | e.message:findi("chore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua#L17) Kromrif, Dain, Mordin, demonstrated, demonstrate, humbling, instruct, yourself · request • SummonItem Borannin's Seal #1420 |
| event\_say · 19 | e.message:findi("brewing") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua#L20) Dain, Tanik, Greskil, Kael, Drakkel, circumstances, intelligence, opportunity, determine, important · request, gratitude, standing, question · variable |
| event\_say · 21 | e.message:findi("accept this mission") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua#L22) Scour, Giants, Discover, Tanik, Thurgadin, Mordin, Anyway, Brell, surrounding, acceptance, successful, findings, happened · request |
| event\_say · 23 | e.message:findi("advance my reputation") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua#L24) Brell, Lorekeepers, Tanik, Dain, Unfortunately, Ask, Rexx, Frostweaver, appropriate, information, components, carefully, direction · gratitude · variable |
| event\_trade · 29 | Frost Giant Toes #29125 + Frost Giant Toes #29125 + Frost Giant Toes #29125 + Frost Giant Toes #29125 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua#L30) \[task\] · Dain, appreciation, demonstrate, increase, further, happens · gratitude · variable • SummonItem Burlap Coldain Prayer Shawl #1175 • AddEXP 10000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 2 • Faction Kromrif #419 -5 • Faction Kromzek #448 -1 |
| event\_trade · 37 | Burlap Coldain Prayer Shawl #1175 + Preserved Kromrif Heads #1174 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua#L38) \[chore\] · Cloth, Prayer, Shawl, specimens, complete, another, contest, council · variable • SummonItem Cloth Coldain Prayer Shawl #1176 • AddEXP 20000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · 45 | Cloth Coldain Prayer Shawl #1176 + Seal of Thoridain #1422 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua#L46) \[brewing\] · impressed, brewing, council, effort, prayer · gratitude · variable • SummonItem Woven Coldain Prayer Shawl #1177 • SummonItem Seal of Thoridain #1422 • AddEXP 50000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · 54 | Tanik's note #1560 + Woven Coldain Prayer Shawl #1177 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua#L55) Words, Fur-lined, Thurgadin, appreciation, reputation, gratitude, outlander, regarded · conflict · variable • SummonItem Fur-Lined Coldain Prayer Shawl #1178 • AddEXP 100000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · 62 | Runed Coldain Prayer Shawl #1199 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Borannin.lua#L63) Incredible, Dains, Until, determined, outlander, perilous, prepared, commend · gratitude, standing · variable • SummonItem Runed Coldain Prayer Shawl #1199 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07204

**Loremaster Dorinan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua)

NPC candidates 115015

**Inputs** · hail / i am a cleric / i wish your aid / helm / breastplate / armplates / bracers / boots / gauntlets / greaves

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L11) Temple, Lore, homelands, stranger, looking, priests, seeking · greeting, standing, question · variable |
| event\_say · 13 | e.message:findi("i am a cleric") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L14) short-lived, conviction, potential, devotion, calling · question |
| event\_say · 16 | e.message:findi("i wish your aid") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L17) breastplate, armplates, gauntlets, achieved, rewarded |
| event\_say · 19 | e.message:findi("helm") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L20) interesting, protection, important, corroded, sapphire · request |
| event\_say · 22 | e.message:findi("breastplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L23) breastplate, enchanted, corroded, attempt, create · request, directions |
| event\_say · 25 | e.message:findi("armplates") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L26) Three, combination, interesting, harvested, vambraces, corroded |
| event\_say · 28 | e.message:findi("bracers") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L29) Bracers, Simply, complete, corroded, crushed, enchant, bracer · directions |
| event\_say · 31 | e.message:findi("boots") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L32) Simply, corroded, emeralds, crushed, finding, things · request |
| event\_say · 34 | e.message:findi("gauntlets") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L35) Strong, protection, gauntlets, important, corroded, powerful · directions |
| event\_say · 37 | e.message:findi("greaves") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L38) salvageable, techniques, sapphires, anything, corroded · directions |
| event\_trade · 43 | Corroded Plate Helmet #24933 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L44) done • SummonItem Crown of Forbidden Rites #31042 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 51 | Corroded Breastplate #24928 + Black Marble #25805 + Black Marble #25805 + Black Marble #25805 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L52) done • SummonItem Breastplate of Forbidden Rites #31043 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 59 | Corroded Plate Vambraces #24930 + Jaundice Gem #25815 + Jaundice Gem #25815 + Jaundice Gem #25815 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L60) done • SummonItem Vambraces of Forbidden Rites #31044 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 67 | Corroded Plate Bracer #24932 + Crushed Opal #25836 + Crushed Opal #25836 + Crushed Opal #25836 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L68) done • SummonItem Bracers of Forbidden Rites #31045 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 75 | Corroded Plate Gauntlets #24934 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L76) done • SummonItem Gauntlets of Forbidden Rites #31046 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 83 | Corroded Plate Greaves #24929 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L84) done • SummonItem Greaves of Forbidden Rites #31047 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 91 | Corroded Plate Boots #24931 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Dorinan.lua#L92) done • SummonItem Boots of Forbidden Rites #31048 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07205

**Loremaster Fronden** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Fronden.lua)

NPC candidates 115014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | platinum 1 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Fronden.lua#L9) Thurgadin, interested, barkeep, enjoy, bars, if'n · gratitude • SummonItem The Broken Glacier Souvenir Mug #30146 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 16 | e.signal == 1 | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Fronden.lua#L17) Horasug, eyebrow, raises • signal Horasug · 115013, 2, 11000 |
| event\_signal · 19 | e.signal == 2 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Fronden.lua#L20) Saramor, spirits, remind, water, down • signal Rumagur · 115011, 5, 8000 • signal Rumagur · 115187, 5, 8000 |
| event\_signal · 23 | e.signal == 3 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Fronden.lua#L24) Frostreaver's, Frozen, Vodka, Hehe, polishing, bottle, piece, ropes, serve • signal Rumagur · 115011, 6 • signal Rumagur · 115187, 6 |
| event\_signal · 27 | e.signal == 4 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Fronden.lua#L28) hoppin', minutes, kicked, messed, middle · question • signal Rumagur · 115011, 7 • signal Rumagur · 115187, 7 |
| event\_signal · 31 | e.signal == 5 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Fronden.lua#L32) Nope, afraid, looks, dead, eyes, grin • signal Rumagur · 115011, 8, 8000 • signal Rumagur · 115187, 8, 8000 |
| event\_signal · 35 | e.signal == 6 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Fronden.lua#L36) Hmm, special, welcome, bottle, family, father · request, greeting • signal Rumagur · 115011, 9, 8000 • signal Rumagur · 115187, 9, 8000 |
| event\_signal · 39 | e.signal == 7 | [L40 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Loremaster_Fronden.lua#L40) Rumagur, contents, watches, bottle, mouth, pours • signal Rumagur · 115011, 10, 8000 • signal Rumagur · 115187, 10, 8000 |

## I07143

**Loremaster Sarl** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl.lua)

NPC candidates 115082

**Inputs** · hail / name of the slain \| name of a slain / dragon / black

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 5 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(115148) | depop 115148 |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl.lua#L12) Ahhh · greeting · variable |
| event\_say · 13 | (e.message:findi("name of the slain") or e.message:findi("name of a slain")) and NPC.Grid == 22 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl.lua#L14) Dragon, Hmmm, Dragons, Follow, Library, interesting, ancient, contact, meeting, vaguely · question • start 32 |
| event\_say · 17 | e.message:findi("dragon") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl.lua#L18) Dragons, Lore, Keeper, Bravest, Dragon, community, majestic, resident, contact, exactly · question |
| event\_say · 19 | e.message:findi("black") and escort == 1 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl.lua#L20) Excellent, lookin, we're • spawn2 #Loremaster\_Sarl\_ · 115148, 33, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_waypoint\_arrive · 27>28 | NPC.Grid == 32 → e.wp == 7 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl.lua#L29) Dragons, There's, Dain, Wurm, Giants, Dragon, Coldain, Heheh, countryside, ancestor, rampaged, recorded, against |
| event\_waypoint\_arrive · 27>30 | NPC.Grid == 32 → e.wp == 11 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl.lua#L31) Thurgadin, Centuries, Brell, Giant, peacefully, sacrificed, stranded, always, battle · request, standing |
| event\_waypoint\_arrive · 27>32 | NPC.Grid == 32 → e.wp == 15 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl.lua#L33) Froststone, Still, Ahhh, Remember, recordings, peaceful, history, library, tablets · directions |
| event\_waypoint\_arrive · 27>34 | NPC.Grid == 32 → e.wp == 17 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl.lua#L35) Coldain, Brell's, Even, Kromrif, fundamental, overcoming, vulnerable, knowledge, teachings |
| event\_waypoint\_arrive · 27>36 | NPC.Grid == 32 → e.wp == 19 | SetAppearance 4 |
| event\_waypoint\_arrive · 27>38 | NPC.Grid == 32 → e.wp == 22 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl.lua#L39) Sarl, particular, searching, finger, labels, volume |
| event\_waypoint\_arrive · 27>40 | NPC.Grid == 32 → e.wp == 23 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl.lua#L41) organized, anythin, fathers, strange, dragon · question |

## I07144

**Loremaster Sarl** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl_.lua)

NPC candidates 115082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 2 | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl_.lua#L4) Let's, Burdael's, 50, recordin', platinum, remember, it'll, book · trade • SetAppearance 4 |
| event\_trade · 11 | platinum 50 | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/%2523Loremaster_Sarl_.lua#L12) careful, pockets, change, ripped, comes · warning • QuestReward Worn Coldain Tome #18237 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07206

**Mandla Klolp** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mandla_Klolp.lua)

NPC candidates 115064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mandla_Klolp.lua#L7) gamblin', handout, husband, lookin', married · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07207

**Mauren Frostbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua)

NPC candidates 115216

**Inputs** · hail / i am a wizard / cap / robe / sleeves / wristbands / leggings / boots / gloves

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L11) themselves, wizards, wizard, call, seek · directions, greeting, question · variable |
| event\_say · 13 | e.message:findi("i am a wizard") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L14) accomplish, wristbands, completed, leggings, several · gratitude |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L17) enchanted, crushed, pieces, turban, flame · request |
| event\_say · 19 | e.message:findi("robe") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L20) enchanted, emeralds, pristine, receive, wildest · request |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L23) spellcasters, possession, enchanted, sleeves, create · request |
| event\_say · 25 | e.message:findi("wristbands") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L26) Seek, wristguard, enchanted, sapphires, acquired, crushed · request, directions |
| event\_say · 28 | e.message:findi("leggings") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L29) Three, pantaloons, enchanted, leggings, nephrite, fine |
| event\_say · 31 | e.message:findi("boots") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L32) Three, interesting, enchanted, harnessed, combined, footwear |
| event\_say · 34 | e.message:findi("gloves") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L35) enchanted, crushed, gloves, imbue, power · request, directions |
| event\_trade · 40 | Torn Enchanted Silk Turban #24954 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L41) done • SummonItem Sage's Crown #31056 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 48 | Torn Enchanted Silk Robe #24949 + Pristine Emerald #25807 + Pristine Emerald #25807 + Pristine Emerald #25807 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L49) done • SummonItem Sage's Robe #31057 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 56 | Torn Enchanted Silk Sleeves #24951 + Flawed Topaz #25818 + Flawed Topaz #25818 + Flawed Topaz #25818 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L57) done • SummonItem Sage's Sleeves #31058 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 64 | Torn Enchanted Silk Wristband #24953 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L65) done • SummonItem Sage's Bracelet #31059 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 72 | Torn Enchanted Silk Gloves #24955 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L73) done • SummonItem Sage's Gloves #31060 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 80 | Torn Enchanted Silk Pantaloons #24950 + Nephrite #25816 + Nephrite #25816 + Nephrite #25816 | [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L81) done • SummonItem Sage's Pantaloons #31061 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 88 | Torn Enchanted Silk Boots #24952 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mauren_Frostbeard.lua#L89) done • SummonItem Sage's Boots #31062 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07208

**Meg Tucter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Meg_Tucter.lua)

NPC candidates 115161

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Meg_Tucter.lua#L9) Wakenin, Lands, communicate, reportedly, collected, somewhere, actually · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07209

**Mordin Frostcleaver** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mordin_Frostcleaver.lua)

NPC candidates 115159

**Inputs** · hail / tasks / tundrabear sandwich / frost bunny stew / ulthork meat pie / snow griffin souffle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mordin_Frostcleaver.lua#L10) Anyways, Velious, Thurgadin, offlanders, selection, supplyin', addition, catching · gratitude, greeting, question · variable |
| event\_say · 11 | e.message:findi("tasks") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mordin_Frostcleaver.lua#L12) Sorry, Borannin, seriously, sumthin, duties, lookin, crown · variable |
| event\_say · 13 | e.message:findi("tundrabear sandwich") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mordin_Frostcleaver.lua#L14) Dat's, Tundra, Kodiak, combine, product, mixin', bread, sauce |
| event\_say · 15 | e.message:findi("frost bunny stew") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mordin_Frostcleaver.lua#L16) Simple, Bunny, Stir, Mmmm, getcherself, flasks, hunksa, sauces, spices |
| event\_say · 17 | e.message:findi("ulthork meat pie") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mordin_Frostcleaver.lua#L18) Hmm, Been, Ulthork, Put, vinegar, mixin', spices, clump, dough |
| event\_say · 19 | e.message:findi("snow griffin souffle") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mordin_Frostcleaver.lua#L20) Thoridain, Borannin, finished, griffin, kitchen, special, spices · request |
| event\_trade · 25 | Borannin's Seal #1420 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mordin_Frostcleaver.lua#L26) Hullo, First, Leif, Should'n, Tundrabear, Don'tcha, sandwich, service, always, dinner, ferget · request, question · variable • SummonItem Leif's Napkin #1415 |
| event\_trade · 28 | Used Napkin #1419 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mordin_Frostcleaver.lua#L29) Next, Frost, Bunny, Missus, Coldheart, outlander, napkin, served, lemme, she's · request • SummonItem Trita's Napkin #1416 • AddEXP 100000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · 36 | Dirty Pot #1423 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mordin_Frostcleaver.lua#L37) Letsee, Guard, Leif, Trita, Coldheart, Ulthork, Brita, She's, cookin, hungry, movin', check, smart • SummonItem Brita's Napkin #1417 • AddEXP 150000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · 44 | Used Pie Tin #1424 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Mordin_Frostcleaver.lua#L45) Grand, Historian, outlander, favorite, griffin, souffle, dishes · question • SummonItem Thoridain's Napkin #1418 • AddEXP 200000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07210

**Nimren Stonecutter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Nimren_Stonecutter.lua)

NPC candidates 115170

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Nimren_Stonecutter.lua#L7) somethin', needin', finest, fresh, mines · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07211

**Normon Stonetooth** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Normon_Stonetooth.lua)

NPC candidates 115050

**Inputs** · hail / who are you / what do you mine / secrets / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Normon_Stonetooth.lua#L10) Somethin, invisible, greeting, intently, peering, reading · question |
| event\_say · 11 | e.message:findi("who are you") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Normon_Stonetooth.lua#L12) Name's, Normon, Stonetooth, continues, staring, speaks, miner, stone · question |
| event\_say · 13 | e.message:findi("what do you mine") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Normon_Stonetooth.lua#L14) Sometimes, everything, whisperin', o'course, mundane, secrets |
| event\_say · 15 | e.message:findi("secrets") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Normon_Stonetooth.lua#L16) wouldn't, listen, secret, can't, favor · question |
| event\_say · 17 | e.message:findi("favor") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Normon_Stonetooth.lua#L18) Hakon, Stonetooth, sharpen, weapons, listen, proper, named · request, directions • SummonItem Normon's axe #1690 |
| event\_trade · 24 | Normon's axe #1691 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Normon_Stonetooth.lua#L25) Ahhhh, Use, Rock, somethin', language, yerself, noggin, stones · variable • SummonItem Velium Focus #1692 • Faction Geonid Collective #458 20 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07212

**Pearce Icefang** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Pearce_Icefang.lua)

Empty file. No dialogue inferred.

## I07213

**Perkins Doughbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Perkins_Doughbeard.lua)

NPC candidates 115158

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Perkins_Doughbeard.lua#L7) Velium, Keg, concerned, probably, alcohol, covered, former |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07214

**Petcas Coldbeard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Petcas_Coldbeard.lua)

NPC candidates 115141

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Petcas_Coldbeard.lua#L11) Icy, Mug, Thurgadin, establishments, offlander, welcome, finest, drink · greeting |
| event\_signal · 16 | e.signal == 1 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Petcas_Coldbeard.lua#L17) What's, youngster, rush · question • signal Ronodun · 115019, 1 |
| event\_signal · 19 | e.signal == 2 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Petcas_Coldbeard.lua#L20) That's, Grand, Historian's, protective, daughter, caught, mighty · question • signal Ronodun · 115019, 2 |
| event\_signal · 22 | e.signal == 3 | signal Ronodun · 115019, 3 |
| event\_signal · 24 | e.signal == 4 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Petcas_Coldbeard.lua#L25) Dain's, month's, sermons, better, bottom, coulda • signal Ronodun · 115019, 4 |
| event\_signal · 27 | e.signal == 5 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Petcas_Coldbeard.lua#L28) Ronodun, Drink, Grand, Historian, lookin', house, fast • signal Ronodun · 115019, 5 |
| event\_signal · 30 | e.signal == 6 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Petcas_Coldbeard.lua#L31) Hahhahah, pleasure, remember, prayers, month, sayin |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07215

**Pythic Urson** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Pythic_Urson.lua)

NPC candidates 115119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Fresh Tree Sap #30058 + Bladder of Acidic Ooze #30060 | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Pythic_Urson.lua#L8) Didn't, valuables, anything, together, bladder, carries · standing, question • SummonItem Dissolving Liquid #30061 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07216

**Rexx Frostweaver** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Rexx_Frostweaver.lua)

NPC candidates 115167

**Inputs** · hail / prayer shawl / am i worthy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Rexx_Frostweaver.lua#L10) Hmmm, offlanders, business, platinum, cheated, foreign · trade, question |
| event\_say · 11 | e.message:findi("prayer shawl") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Rexx_Frostweaver.lua#L12) Gather, Five, Become, crystalline, beautiful, container, fur-lined, shardwurm · request • SummonItem Glowing Bile Soaker #17879 |
| event\_say · 14 | e.message:findi("am i worthy") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Rexx_Frostweaver.lua#L15) Speak, Betti, Hurry, embroidered, worthiness, carefully, regarding, continue |
| event\_trade · 20 | Silk Coldain Prayer Shawl #1179 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Rexx_Frostweaver.lua#L21) Splendid, Grand, Historian, Dain, Frostreaver, doubtlessly, workmanship, beautiful, important, mentioned · standing · variable • SummonItem Silk Coldain Prayer Shawl #1179 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07217

**Ronodun** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Ronodun.lua)

Empty file. No dialogue inferred.

## I07218

**Rumagur** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Rumagur.lua)

Empty file. No dialogue inferred.

## I07219

**Saramor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Saramor.lua)

Empty file. No dialogue inferred.

## I07220

**Talem Tucter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Talem_Tucter.lua)

NPC candidates 115162

**Inputs** · hail / casing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Talem_Tucter.lua#L10) Gretespeign, craftmanship, sweetheart, brighten, necklace, traveler · directions, question |
| event\_say · 11 | e.message:findi("casing") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Talem_Tucter.lua#L12) Combine, Jeweler's, Borannin, completed, finished, platinum, pattern, product · trade |
| event\_trade · 17 | Velium etched rune #1859 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Talem_Tucter.lua#L18) Coldain, prerequisite, exceedingly, persistence, impossible, attempted · variable • SummonItem Rune Casing Pattern #2040 • SummonItem Velium etched rune #1859 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07221

**Tavir** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Tavir.lua)

NPC candidates 115165

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Tavir.lua#L7) Brell, aerodynamic, calculating, resistance, advantage, measuring · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07222

**Templar Franchus** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Templar_Franchus.lua)

NPC candidates 115039, 115204

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "1", 480000 |
| event\_timer · - | — | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Templar_Franchus.lua#L10) Thrust, remember, taught, block, slash, lads |

## I07223

**Templar Tingar** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Templar_Tingar.lua)

NPC candidates 115035, 115200

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "1", 480000 |
| event\_spawn · - | — | set\_timer "2", 840000 |
| event\_timer · 11 | e.timer == "1" | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Templar_Tingar.lua#L12) Brell, inspire, wrath · question |
| event\_timer · 13 | e.timer == "2" | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Templar_Tingar.lua#L14) let's • [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Templar_Tingar.lua#L15) royght, face |

## I07224

**Terman Underbelly** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua)

NPC candidates 115147

**Inputs** · hail / i am a shaman / armor / coif / tunic / sleeves / bracer / gauntlets / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L11) rumbling, speaks, tone • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L12) shaman, speak, wish · directions, greeting, question |
| event\_say · 14 | e.message:findi("i am a shaman") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L15) protection, providing, elements, mystical, strength |
| event\_say · 17 | e.message:findi("armor") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L18) components, gauntlets, leggings, bracers, sleeves · directions |
| event\_say · 20 | e.message:findi("coif") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L21) interesting, protection, important, corroded, sapphire · request |
| event\_say · 23 | e.message:findi("tunic") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L24) enchanted, corroded, attempt, create, marble · request, directions |
| event\_say · 26 | e.message:findi("sleeves") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L27) Three, combination, interesting, harnessed, corroded, jaundice |
| event\_say · 29 | e.message:findi("bracer") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L30) Bracers, Simply, complete, corroded, crushed, enchant, bracer · directions |
| event\_say · 32 | e.message:findi("gauntlets") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L33) Strong, protection, gauntlets, important, corroded, powerful · directions |
| event\_say · 35 | e.message:findi("leggings") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L36) Leggings, Three, However, sapphires, corroded, energies, journeys, somewhat · request, directions |
| event\_say · 38 | e.message:findi("boots") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L39) Simply, corroded, emeralds, crushed, finding, things · request |
| event\_trade · 44 | Corroded Chain Coif #24940 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L45) done • SummonItem Rune Crafter's Helm #31007 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 52 | Corroded Chain Tunic #24935 + Black Marble #25805 + Black Marble #25805 + Black Marble #25805 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L53) done • SummonItem Rune Crafter's Breastplate #31008 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 60 | Corroded Chain Sleeves #24937 + Jaundice Gem #25815 + Jaundice Gem #25815 + Jaundice Gem #25815 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L61) done • SummonItem Rune Crafter's Vambraces #31009 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 68 | Corroded Chain Bracer #24939 + Crushed Opal #25836 + Crushed Opal #25836 + Crushed Opal #25836 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L69) done • SummonItem Rune Crafter's Bracer #31010 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 76 | Corroded Chain Gauntlets #24941 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L77) done • SummonItem Rune Crafter's Gauntlets #31011 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 84 | Corroded Chain Leggings #24936 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 | [L85 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L85) done • SummonItem Rune Crafter's Greaves #31012 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · 92 | Corroded Chain Boots #24938 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L93 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Terman_Underbelly.lua#L93) done • SummonItem Rune Crafter's Boots #31013 • AddEXP 100000 • Faction Coldain #406 20 • Faction Dain Frostreaver IV #405 20 • Faction Kromrif #419 -60 • Faction Kromzek #448 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07225

**Thermin Wandereye** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Thermin_Wandereye.lua)

NPC candidates 115069

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Thermin_Wandereye.lua#L7) Yeah, Wow, adventuring, adventurer, bloodstain, clothes, thought · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07226

**Tobart Dirkins** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Tobart_Dirkins.lua)

NPC candidates 115164

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Tobart_Dirkins.lua#L6) Broken, Glacier, comfortable, downstairs, signature, interest, platinum · directions, greeting, trade, question · variable |
| event\_trade · 12 | platinum 1 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Tobart_Dirkins.lua#L13) Thurgadin, interested, barkeep, enjoy, bars, if'n · gratitude • SummonItem The Broken Glacier Souvenir Mug #30146 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07227

**Trademaster Kroven** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Trademaster_Kroven.lua)

NPC candidates 115073

**Inputs** · burin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("burin") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Trademaster_Kroven.lua#L10) You'll, Round, Ulthork, Molkor, fletching, swordfish, attatch, wrapped, skill · variable |
| event\_trade · 15 | Blank rune #1852 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Trademaster_Kroven.lua#L16) Fine, Father, Brell, Show, Grimthor, especially, fletching, knowledge, necessary, outlander · variable • SummonItem Blank rune #1852 • SummonItem Prayer to Brell #18281 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07228

**Travit Conwil** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Travit_Conwil.lua)

NPC candidates 115093

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Travit_Conwil.lua#L7) Uuuhh, Mayhap, unfortunate, somethin', happens, private, friend · standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07229

**Trita Coldheart** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Trita_Coldheart.lua)

NPC candidates 115075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Trita's Napkin #1416 + Frost Bunny Stew #1426 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Trita_Coldheart.lua#L10) Mordin, haven't, tasted, bunny, quite, dear · request, gratitude · variable • SummonItem Dirty Pot #1423 • AddEXP 100000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · 17 | Frost Bunny Stew #1426 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Trita_Coldheart.lua#L18) Snow, Bunny, Stew, thanks · gratitude · variable • AddEXP 5000 • Faction Coldain #406 10 • Faction Dain Frostreaver IV #405 10 • Faction Kromrif #419 -30 • Faction Kromzek #448 -30 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07230

**Ungdin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Ungdin.lua)

NPC candidates 115008

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Ungdin.lua#L10) Uuuuhhh, Mining, Dain, Yessiree, sssoooooo, fearless, hanging, leader, doin' · question · variable |
| event\_trade · 15 | Velium Delivery Note #1725 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Ungdin.lua#L16) Hmmm, 50, Whew, platinum, coming, giving, pieces, cough · trade • set\_global "shipment", "1", 0, "D1" |
| event\_trade · 18 | eq.get\_qglobals()\["shipment"\] == "1" and platinum 50 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Ungdin.lua#L19) platinum, shipment, velium, hands, takes · trade • SummonItem Shipment of Velium Ore #29064 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07231

**Valdicar Shadowfrost** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Valdicar_Shadowfrost.lua)

NPC candidates 115077

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Valdicar_Shadowfrost.lua#L7) Normally, Someday, adventurous, initiative, refreshing, quarters, private · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07232

**Yates the Butler** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Yates_the_Butler.lua)

NPC candidates 115079

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/Yates_the_Butler.lua#L7) Thaaaaanks, disconcerting, privately, residence, presence, terribly · standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07233

**You** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/You.lua)

NPC candidates 115230

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L8 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/You.lua#L8) protecting, displease, obedience, patience, forgive · gratitude |
| event\_spawn · - | — | set\_proximity x - 25, x + 25, y - 25, y + 25, z - 15, z + 15 |
| event\_proximity\_say · 23 | recitations == 1 | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/You.lua#L24) beginning, presence, chapel, prayer, recite |
| event\_proximity\_say · 25 | recitations == 2 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/You.lua#L26) attention, focusing, power, sense |
| event\_proximity\_say · 27 | otherwise | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thurgadina/You.lua#L28) Coldain, materializes, inspired, pattern, ground, sacred |

