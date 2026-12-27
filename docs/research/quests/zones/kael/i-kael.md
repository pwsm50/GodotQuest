# Kael Drakkel · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[113553](#i03346) · [a bag of supplies](#i03398) · [a fish](#i03399) · [a frost giant wolf tamer](#i03400) · [a gust of wind](#i03401) · [a kromrif recruiter](#i03402) · [a storm giant gladiator](#i03403) · [a temple guardian](#i03404) · [Armor of Zek](#i03347) · [Barlek Stonefist](#i03348) · [Bjarorm Mjlorn](#i03349) · [Bjoskhua Blackfist](#i03350) · [Bygloirn Omorden](#i03351) · [Captain Bvellos](#i03352) · [Clrakk Blackfist](#i03353) · [Dagron Stonecutter](#i03354) · [Derakor the Vindicator](#i03355) · [Dlammaz Stormslayer](#i03356) · [Doldigun Steinwielder](#i03338) · [Doldigun Steinwielder](#i03357) · [Fjokar Frozenshard](#i03358) · [Gkrean Prophet of Tallon](#i03359) · [Gleed Dragonhunter](#i03360) · [Gragek Mjlorkigar](#i03361) · [Grand Armsmith Korin](#i03362) · [Grondon Zekkin](#i03339) · [Grondon Zekkin](#i03363) · [Jaglorm Ygorr](#i03364) · [Kelenek Bluadfeth](#i03365) · [Kellek Felhammer](#i03366) · [Khalerogg Dorfenbane](#i03340) · [Khalerogg Dorfenbane](#i03367) · [King Tormax](#i03368) · [Kragek Thunderforge](#i03369) · [Kromzog Zekkin](#i03341) · [Kromzog Zekkin](#i03370) · [Kyenka](#i03371) · [Mjeldor Felstorm](#i03372) · [Nerik Wolfsoul](#i03373) · [Noble Helssen](#i03374) · [Nojas Blackfist](#i03375) · [Pollos Stormkeeper](#i03376) · [Regbor Vallgerthon](#i03377) · [Reivaj the Battlerager](#i03378) · [Semkak Prophet of Vallon](#i03379) · [Slaggak the Trainer](#i03380) · [Staff Sergeant Drioc](#i03381) · [Stoem Lekbar](#i03382) · [sunuva](#i03405) · [Svekk Fangbinder](#i03383) · [The Avatar of War](#i03384) · [The Idol of Rallos Zek](#i03342) · [The sound of](#i03386) · [The Statue of Rallos Zek](#i03385) · [Ulkar Jollkarek](#i03387) · [Valorankt Zekkin](#i03343) · [Valorankt Zekkin](#i03388) · [Veldern Blackhammer](#i03389) · [Vinric Thunderclap](#i03344) · [Vinric Thunderclap](#i03390) · [Vkjor](#i03391) · [Vorken Iceshard](#i03392) · [Vylleam Vyaeltor](#i03393) · [water](#i03406) · [Wenglawks Kkeak](#i03394) · [Yeeldan Spiritcaller](#i03395) · [Yetarr](#i03396) · [Zlirron Windchill](#i03345) · [Zlirron Windchill](#i03397)

## I03346

**113553** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/113553.lua)

Empty file. No dialogue inferred.

## I03398

**a bag of supplies** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_bag_of_supplies.lua)

NPC candidates 113429

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 11 | Bag of Crushed Herbs #24860 + Bag of Sulfur #24861 | depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03399

**a fish** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_fish.lua)

NPC candidates 113563

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_fish.lua#L4) nearly, jumps, onto • depop\_with\_timer |

## I03400

**a frost giant wolf tamer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_frost_giant_wolf_tamer.lua)

NPC candidates 113385, 113147

**Inputs** · hail / more work

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_frost_giant_wolf_tamer.lua#L4) looking, work · question |
| event\_say · 5 | e.message:findi("more work") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_frost_giant_wolf_tamer.lua#L6) Crystal, Caverns, Erdarf, Thurgadin, deliver, bottle, karsin, acid · request, directions |
| event\_trade · 12 | Gem of Persuasion #30270 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_frost_giant_wolf_tamer.lua#L13) Hand, giant's, harness • SummonItem Giants Gem of Persuasion #30273 |
| event\_trade · 15 | Giants Gem of Persuasion #30273 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_frost_giant_wolf_tamer.lua#L16) First, Korf, Brokenhammer, Coldain, broodmother, harness · request • SummonItem Giants Harness of Control #30274 |
| event\_trade · 18 | War Wolf Choker #30245 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_frost_giant_wolf_tamer.lua#L19) Erdarf, trophy, work · request, directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03401

**a gust of wind** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_gust_of_wind.lua)

NPC candidates 113560

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_gust_of_wind.lua#L4) cavern, blows • depop\_with\_timer |

## I03402

**a kromrif recruiter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_kromrif_recruiter.lua)

NPC candidates 113298, 113060, 113299, 113059, 113122, 113366

**Inputs** · hail / prove myself / coldain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_kromrif_recruiter.lua#L10) Kael, Drakkel, Kromzek, Kromrif, yourself, entered, friend, little, people · greeting |
| event\_say · 11 | e.message:findi("prove myself") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_kromrif_recruiter.lua#L12) Leave, Coldain, Remove, amongst, bodies, people, return, spread · request, standing · variable |
| event\_say · 13 | e.message:findi("coldain") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_kromrif_recruiter.lua#L14) Coldain, Thurgadin, Velious, Brell, speaking, dwarves, blight, dwell, known |
| event\_trade · 19 | Coldain Head #30081 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_kromrif_recruiter.lua#L20) Slay, Kromrif, beasts, known · hunt · variable • AddEXP 5000 • Faction Kromrif #419 10 • Faction Kromzek #448 8 • Faction Claws of Veeshan #430 -30 • Faction Coldain #406 -17 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03403

**a storm giant gladiator** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_storm_giant_gladiator.lua)

NPC candidates 113272, 113165, 113293

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_storm_giant_gladiator.lua#L7) coward, arena, flees |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03404

**a temple guardian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/a_temple_guardian.lua)

NPC candidates 113120

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3 | e.signal == 1 | follow derakor.ID |

## I03347

**Armor of Zek** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Armor_of_Zek.lua)

NPC candidates 113131

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3 | e.signal == 1 | follow statue.ID |

## I03348

**Barlek Stonefist** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua)

NPC candidates 113189

**Inputs** · hail / i am a paladin / partake of your quests / helm / breastplate / armplate / bracer / gauntlet / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L11) distinguished, themselves, knights, paladin, service · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a paladin") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L14) accoutrements, distinguish, chivalrous, brethren, yourself · directions, question |
| event\_say · 16 | e.message:findi("partake of your quests") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L17) Excellent, breastplate, components, armplates, gauntlets, honorable · request, gratitude |
| event\_say · 19 | e.message:findi("helm") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L20) tarnished, ancient, crushed, require, helmet · request |
| event\_say · 22 | e.message:findi("breastplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L23) breastplate, tarnished, diamonds, flawless, required · request |
| event\_say · 25 | e.message:findi("armplate") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L26) armplates, tarnished, vambraces, emeralds, ancient · question |
| event\_say · 28 | e.message:findi("bracer") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L29) Bracers, Retrieve, components, tarnished, bracelet, emeralds, ancient · request, question |
| event\_say · 31 | e.message:findi("gauntlet") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L32) Mighty, gauntlets, tarnished, ancient, crushed, greater |
| event\_say · 34 | e.message:findi("greaves") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L35) Sturdy, Gather, sapphires, tarnished, leggings, ancient, greaves · request |
| event\_say · 37 | e.message:findi("boots") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L38) tarnished, ancient, crushed, gotten, marble |
| event\_trade · 43 | Ancient Tarnished Plate Helmet #24905 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L44 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L44) reward, smiles, warmly, hands · gratitude • [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L45) done · variable • SummonItem Shining Helm #25370 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 52 | Ancient Tarnished Breastplate #24900 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L53 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L53) reward, smiles, warmly, hands · gratitude • [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L54) done · variable • SummonItem Shining Breastplate #25371 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 61 | Ancient Tarnished Vambraces #24902 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L62 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L62) reward, smiles, warmly, hands · gratitude • [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L63) done · variable • SummonItem Shining Vambraces #25372 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 70 | Ancient Tarnished Plate Bracelet #24904 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L71 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L71) reward, smiles, warmly, hands · gratitude • [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L72) done · variable • SummonItem Shining Bracer #25373 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 79 | Ancient Tarnished Plate Gauntlets #24906 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L80 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L80) reward, smiles, warmly, hands · gratitude • [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L81) done · variable • SummonItem Shining Gauntlets #25374 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 88 | Ancient Tarnished Greaves #24901 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L89 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L89) reward, smiles, warmly, hands · gratitude • [L90 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L90) done · variable • SummonItem Shining Greaves #25375 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 97 | Ancient Tarnished Plate Boots #24903 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L98 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L98) reward, smiles, warmly, hands · gratitude • [L99 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Barlek_Stonefist.lua#L99) done · variable • SummonItem Shining Boots #25376 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03349

**Bjarorm Mjlorn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua)

NPC candidates 113186

**Inputs** · hail / i am a necromancer / undertake your tasks / cap / robe / sleeves / wristband / gloves / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L11) malevolently, eyes • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L12) necromancers, necromancer, themselves, practice, magicks · directions, question |
| event\_say · 14 | e.message:findi("i am a necromancer") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L15) Excellent, undertake, weakling, skills, sight, tasks · question |
| event\_say · 17 | e.message:findi("undertake your tasks") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L18) wristbands, challenge, completed, leggings, sleeves · gratitude |
| event\_say · 20 | e.message:findi("cap") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L21) ancient, crushed, receive, require, turban |
| event\_say · 23 | e.message:findi("robe") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L24) exquisite, emeralds, exchange, pristine, ancient |
| event\_say · 26 | e.message:findi("sleeves") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L27) ancient, durable, sleeves, topazes, flawed · request |
| event\_say · 29 | e.message:findi("wristband") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L30) wristband, crafting, requires, sapphire, ancient · request |
| event\_say · 32 | e.message:findi("gloves") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L33) ancient, crushed, gloves, return, three · request, directions |
| event\_say · 35 | e.message:findi("leggings") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L36) pantaloons, nephrites, leggings, provided, ancient |
| event\_say · 38 | e.message:findi("boots") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L39) jaundice, ancient, crushed, receipt, supple |
| event\_trade · 44 | Ancient Silk Turban #24926 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L45) done • SummonItem Plague Bearer's Circlet #25412 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 52 | Ancient Silk Robe #24921 + Pristine Emerald #25807 + Pristine Emerald #25807 + Pristine Emerald #25807 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L53) done • SummonItem Plague Bearer's Robe #25413 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 60 | Ancient Silk Sleeves #24923 + Flawed Topaz #25818 + Flawed Topaz #25818 + Flawed Topaz #25818 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L61) done • SummonItem Plague Bearer's Sleeves #25414 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 68 | Ancient Silk Wristband #24925 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L69) done • SummonItem Plague Bearer's Wristguard #25415 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 76 | Ancient Silk Gloves #24927 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L77) done • SummonItem Plague Bearer's Gloves #25416 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 84 | Ancient Silk Pantaloons #24922 + Nephrite #25816 + Nephrite #25816 + Nephrite #25816 | [L85 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L85) done • SummonItem Plague Bearer's Trousers #25417 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 92 | Ancient Silk Boots #24924 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 | [L93 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjarorm_Mjlorn.lua#L93) done • SummonItem Plague Bearer's Boots #25418 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03350

**Bjoskhua Blackfist** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjoskhua_Blackfist.lua)

NPC candidates 113290, 113195

**Inputs** · hail / study / clrakk / chest straps / fist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjoskhua_Blackfist.lua#L10) patience, little, mortal, study · question |
| event\_say · 11 | e.message:findi("study") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjoskhua_Blackfist.lua#L12) study, wish · question |
| event\_say · 13 | e.message:findi("clrakk") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjoskhua_Blackfist.lua#L14) Clrakk, bargaining, youngest, brother, shadows, weapons |
| event\_say · 15 | e.message:findi("chest straps") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjoskhua_Blackfist.lua#L16) None, Clrakk, generation, gladiators, enchanted, brothers, consider |
| event\_say · 17 | e.message:findi("fist") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjoskhua_Blackfist.lua#L18) Ages, Kedge, Prexus, Rumors, Norrath, Faydwer, indestructible, prosperous, throughout, grotesque, travelers · request, directions |
| event\_trade · 23 | Kedge Backbone #20524 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bjoskhua_Blackfist.lua#L24) Excellent, Norrath, wonderful, entire, greedy, indeed, little • SummonItem Flayed Coldain-Skin Leggings #25053 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03351

**Bygloirn Omorden** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua)

NPC candidates 113183

**Inputs** · hail / i am a bard / i seek a new outfit / helm / breastplate / armplate / bracer / gauntlet / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L11) minstrel, borders, curious, beyond, speak · greeting, question |
| event\_say · 13 | e.message:findi("i am a bard") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L14) New, World, troubadour, exchange, another, manners, stories · directions, question |
| event\_say · 16 | e.message:findi("i seek a new outfit") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L17) breastplate, armplates, comprised, gauntlets, bracers · request |
| event\_say · 19 | e.message:findi("helm") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L20) tarnished, audience, presence, ancient, crushed |
| event\_say · 22 | e.message:findi("breastplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L23) breastplate, vegetables, audiences, tarnished, diamonds · directions |
| event\_say · 25 | e.message:findi("armplate") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L26) craftsmanship, armplates, retrieved, tarnished, vambraces |
| event\_say · 28 | e.message:findi("bracer") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L29) tarnished, emeralds, tactical, ancient, bracers |
| event\_say · 31 | e.message:findi("gauntlet") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L32) instruments, gauntlets, tarnished, wouldn't, ancient · request, question |
| event\_say · 34 | e.message:findi("greaves") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L35) Nevermind, sapphires, tarnished, ancient, greaves, stained · request |
| event\_say · 37 | e.message:findi("boots") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L38) tarnished, ancient, crushed, require, running · question |
| event\_trade · 43 | Ancient Tarnished Plate Helmet #24905 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L44) done • SummonItem Troubadour's Helm #25384 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 51 | Ancient Tarnished Breastplate #24900 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L52) done • SummonItem Troubadour's Breastplate #25385 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 59 | Ancient Tarnished Vambraces #24902 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L60) done • SummonItem Troubadour's Vambraces #25386 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 67 | Ancient Tarnished Plate Bracelet #24904 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L68) done • SummonItem Troubadour's Bracer #25387 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 75 | Ancient Tarnished Plate Gauntlets #24906 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L76) done • SummonItem Troubadour's Gauntlets #25388 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 83 | Ancient Tarnished Greaves #24901 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L84) done • SummonItem Troubadour's Greaves #25389 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 91 | Ancient Tarnished Plate Boots #24903 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Bygloirn_Omorden.lua#L92) done • SummonItem Troubadour's Boots #25390 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03352

**Captain Bvellos** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Captain_Bvellos.lua)

NPC candidates 113044

**Inputs** · hail / work / keep safe \| keep kael safe / mercenaries / proof

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Captain_Bvellos.lua#L11) Kael, Drakkel, Tormax, Kromzek, mercenaries, watching, yourself, captain, hunters · greeting · variable |
| event\_say · 12 | e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Captain_Bvellos.lua#L13) Wenglawks, Coldain, underhanded, suspicions, dealings, whatever, believe · directions, question · variable |
| event\_say · 14 | e.message:findi("keep safe") or e.message:findi("keep kael safe") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Captain_Bvellos.lua#L15) \[mercenaries\] · Kael, Drakkel, Coldain, mercenaries, increase, majority, dragons, militia |
| event\_say · 16 | e.message:findi("mercenaries") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Captain_Bvellos.lua#L17) Coldain, Icepaw, Velketor, interested, nefarious, bounties, kobolds, outcast · request, gratitude |
| event\_say · 18 | e.message:findi("proof") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Captain_Bvellos.lua#L19) convincing, somewhere, actions, better, record |
| event\_trade · 24 | Coldain Head #30081 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Captain_Bvellos.lua#L26) Excellent, promised, bounty · variable • AddMoneyToPP 0, 0, 0, 8, true • Faction Kromzek #448 40 • Faction Kromrif #419 10 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 32 | Icepaw Kobold's Paw #25301 + Icepaw Kobold's Paw #25301 + Icepaw Kobold's Paw #25301 + Icepaw Kobold's Paw #25301 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Captain_Bvellos.lua#L34) dogs, done, down, foul, hunt · hunt • [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Captain_Bvellos.lua#L35) reaches, depths, reward, within, large · request, gratitude • SummonItem pool Silvery Mask #25077 \| Antlered Mask #25084 \| Giant Scalemail Tunic #25018 • Faction Kromzek #448 40 • Faction Kromrif #419 10 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -20 • AddEXP 20000 |
| event\_trade · 43 | Wurmscale Scroll #1718 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Captain_Bvellos.lua#L44) Wenglawks, Kael, service, traitor, indeed, points, reward · request, gratitude · variable • SummonItem Mask of War #25024 • Faction Kromrif #419 30 • Faction Kromzek #448 30 • Faction King Tormax #429 30 • Faction Claws of Veeshan #430 -90 • AddEXP 20000 |
| event\_trade · 51 | Sealed Letter #1717 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Captain_Bvellos.lua#L52) King, Tormax, immediately, downfall, enemies, matters, fool's · request, conflict • SummonItem Dire Wolf-Hide Cloak #25019 • AddEXP 20000 • Faction King Tormax #429 30 • Faction Kromzek #448 30 • Faction Yelinak #436 -30 • Faction Claws of Veeshan #430 -90 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03353

**Clrakk Blackfist** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Clrakk_Blackfist.lua)

NPC candidates 113020, 113258

**Inputs** · hail / bring strife

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Clrakk_Blackfist.lua#L10) Knight, Clrakk, Blackfist, looks, speak, down · directions, question · variable |
| event\_say · 11 | e.message:findi("bring strife") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Clrakk_Blackfist.lua#L12) Coldain, However, Deaen, Greyforge, Kill, sophisticated, complacent, dragonkind, particular, respected · request, hunt, conflict |
| event\_trade · 17 | Hand of Deaen Greyforge #25115 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Clrakk_Blackfist.lua#L18) Use, Coldain, against, bringer, assist, strife, truly · request · variable • SummonItem Mask of Malediction #25054 • Faction Kromrif #419 10 • Faction Kromzek #448 10 • Faction Coldain #406 -20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 24 | Legs of Deaen Greyforge #25114 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Clrakk_Blackfist.lua#L25) Use, Coldain, against, bringer, assist, strife, truly · request · variable • SummonItem Dark Spear of Venom #25051 • Faction Kromrif #419 10 • Faction Kromzek #448 10 • Faction Coldain #406 -20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03354

**Dagron Stonecutter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua)

NPC candidates 113188

**Inputs** · hail / i am a monk / cap / tunic / sleeves / bracer / gloves / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L11) monkhood, yourself, chosen, call, path · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a monk") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L14) admirable, constant, leggings, physical, training |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L17) exceptional, ancient, crushed, leather, quality · request |
| event\_say · 19 | e.message:findi("tunic") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L20) Solid, mountains, diamonds, flawless, imposing, unmoving |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L23) emeralds, against, ancient, leather, sleeves · request |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L26) bracelet, emeralds, ancient, crushed, leather · gratitude |
| event\_say · 28 | e.message:findi("gloves") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L29) Subtle, everflowing, complete, ancient, crushed, howling |
| event\_say · 31 | e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L32) Furnish, sapphires, leggings, shelters, ancient, howling |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L35) Acquire, protection, tarnished, swiftest, ancient, crushed |
| event\_trade · 40 | Ancient Leather Cap #24919 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L41) reward, smiles, warmly, hands · gratitude • [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L42) done · variable • SummonItem Golden Star Headband #25440 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 49 | Ancient Leather Tunic #24914 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L50 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L50) reward, smiles, warmly, hands · gratitude • [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L51) done · variable • SummonItem Golden Star Chest Wraps #25441 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 58 | Ancient Leather Sleeves #24916 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L59 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L59) reward, smiles, warmly, hands · gratitude • [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L60) done · variable • SummonItem Golden Star Arm Wraps #25442 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 67 | Ancient Leather Bracelet #24918 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L68 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L68) reward, smiles, warmly, hands · gratitude • [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L69) done · variable • SummonItem Golden Star Wrist Wraps #25443 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 76 | Ancient Leather Gloves #24920 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L77 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L77) reward, smiles, warmly, hands · gratitude • [L78 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L78) done · variable • SummonItem Fist of the Golden Star #25444 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 85 | Ancient Leather Leggings #24915 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L86 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L86) reward, smiles, warmly, hands · gratitude • [L87 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L87) done · variable • SummonItem Golden Star Pants #25445 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 94 | Ancient Leather Boots #24917 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L95 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L95) reward, smiles, warmly, hands · gratitude • [L96 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dagron_Stonecutter.lua#L96) done · variable • SummonItem Golden Star Slippers #25446 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03355

**Derakor the Vindicator** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Derakor_the_Vindicator.lua)

NPC candidates 113118

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L2 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Derakor_the_Vindicator.lua#L2) Rallos, Zek, defile, temple, kind |
| event\_combat · 7 | e.joined | signal a\_temple\_guardian · 113120, 1 |

## I03356

**Dlammaz Stormslayer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dlammaz_Stormslayer.lua)

NPC candidates 113191

**Inputs** · hail / foes / eradicate / assault / challenging tasks / reward / axe / cloak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dlammaz_Stormslayer.lua#L10) King, Tormax, accomplishment, powerful, destroy, service, welcome · hunt, greeting |
| event\_say · 11 | e.message:findi("foes") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dlammaz_Stormslayer.lua#L12) Kael, Drakkel, Velious, mercenaries, eradicate, greatest, yourself, believe |
| event\_say · 13 | e.message:findi("eradicate") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dlammaz_Stormslayer.lua#L14) Velious, Until, Kael, Drakkel, powerful, whatever, assault, dragons, beasts · request, hunt |
| event\_say · 15 | e.message:findi("assault") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dlammaz_Stormslayer.lua#L16) King, Tormax, Encountering, Dragon, Death, challenging, aspiration, possible, dragons, suicide · directions, conflict, question |
| event\_say · 17 | e.message:findi("challenging tasks") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dlammaz_Stormslayer.lua#L18) handsomely, draconian, rewarded, believe, dragon · directions |
| event\_say · 19 | e.message:findi("reward") | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dlammaz_Stormslayer.lua#L20) shimmering, shoulders, drapes, cloak, huge |
| event\_say · 21 | e.message:findi("axe") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dlammaz_Stormslayer.lua#L22) Frostbringer, King, Tormax, Serving, advantageous, service, given, named, quite |
| event\_say · 23 | e.message:findi("cloak") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dlammaz_Stormslayer.lua#L24) Maelstrom, possession, allows, dragon, simple, cloak |
| event\_trade · 29 | Great Dragon's Head #25119 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dlammaz_Stormslayer.lua#L30) Rage, Maelstrom, Kael, Drakkel, Kromzek, greatness, service, forget, bards, cloak · variable • SummonItem Cloak of the Maelstrom #25023 • Faction King Tormax #429 25 • Faction Kromzek #448 25 • Faction Yelinak #436 -12 • Faction Dain Frostreaver IV #405 -12 • AddEXP 100 |
| event\_trade · 37 | Greater Dragon's Head #25118 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Dlammaz_Stormslayer.lua#L38) Dragondeath, Kael, Drakkel, praises, reward, deeds, halls, hang · gratitude · variable • SummonItem Frostbringer #25022 • Faction King Tormax #429 25 • Faction Kromzek #448 25 • Faction Yelinak #436 -12 • Faction Dain Frostreaver IV #405 -12 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03338

**Doldigun Steinwielder** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/%2523Doldigun_Steinwielder.lua)

NPC candidates 113508

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| walk · - | — | MoveTo p\[1\], p\[2\], p\[3\] |
| fail · - | — | signal sunuva · 113486, 3 • depop |
| event\_spawn · - | — | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/%2523Doldigun_Steinwielder.lua#L28) Uhh, Thurgadin, leaving, regards, i'll · request |
| event\_spawn · - | — | walk walk e, 1 |
| event\_waypoint\_depart · 33 | leg == 7 | fail fail |
| event\_waypoint\_depart · 35 | pause \> 0 | set\_timer "expire", pause\*1000 |
| event\_waypoint\_depart · 36 | leg \< #route | walk walk e, leg+1 |
| event\_waypoint\_depart · 37 | otherwise | fail fail |
| event\_timer · - | — | fail fail |
| event\_death\_complete · - | — | signal sunuva · 113486, 17 |

## I03357

**Doldigun Steinwielder** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Doldigun_Steinwielder.lua)

NPC candidates 113440

**Inputs** · hail / rescue

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "expire", 300000 |
| event\_say · 13 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Doldigun_Steinwielder.lua#L13) Thurgadin, Honest, brought, outside, roaming, caught, giants • set\_timer "read", 24000 |
| event\_say · 14 | e.message:findi("rescue") | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Doldigun_Steinwielder.lua#L15) Lotta, Farewell, Dain, gratitude, outlander, meddling, vanishes, eternal • signal sunuva · 113486, 3 • depop |
| event\_trade · 20 | phase == "waiting" and not rewarded and Letter to Doldigun #18172 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Doldigun_Steinwielder.lua#L21) following, harassing, continue, orders, alive • SummonItem Ring of the Coldain Council #1464 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_combat · - | — | signal sunuva · 113486, 1 • depop |
| event\_timer · 33 | e.timer == "read" | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Doldigun_Steinwielder.lua#L33) Hiya, Peff, Dain, certainly, outlander, heathens, rescue, reward · gratitude, question • stop\_timer "read" |
| event\_timer · 34 | e.timer == "expire" | signal sunuva · 113486, 3 • depop |
| event\_death\_complete · - | — | signal sunuva · 113486, 3 |

## I03358

**Fjokar Frozenshard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Fjokar_Frozenshard.lua)

NPC candidates 113153

**Inputs** · hail / wenglawks / iceshard brothers / kromrif / courier

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Fjokar_Frozenshard.lua#L10) Today, Kael, Drakkel, Don't · question |
| event\_say · 11 | e.message:findi("wenglawks") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Fjokar_Frozenshard.lua#L12) Wenglawks, Iceshard, masquerades, brothers, merchant, diluted, traitor · directions |
| event\_say · 13 | e.message:findi("iceshard brothers") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Fjokar_Frozenshard.lua#L14) Klaggan, Vorken, Kromrif, King, Tormax's, protection, innocent, remember, ruffians, watching · hunt |
| event\_say · 15 | e.message:findi("kromrif") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Fjokar_Frozenshard.lua#L16) Frost, Kromzek, powerful, blessed, cousins, enraged, behold |
| event\_say · 17 | e.message:findi("courier") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Fjokar_Frozenshard.lua#L18) Kromzek, Kael, Drakkel, Wenglawks, King, Tormax, unfortunately, underhanded, invisibly, anything, persuade · hunt, directions, gratitude, conflict |
| event\_trade · 23 | Sealed Letter #1717 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Fjokar_Frozenshard.lua#L24) King, Tormax's, Wenglawks, delightful, protection, invoke, unable, death · conflict • [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Fjokar_Frozenshard.lua#L25) dropping, rushes, spear, room • Faction Kromzek #448 20 • Faction King Tormax #429 20 • Faction Dain Frostreaver IV #405 -30 • Faction Yelinak #436 -30 • AddEXP 1107392 • SummonItem Frozen Shard #25030 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03359

**Gkrean Prophet of Tallon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gkrean_Prophet_of_Tallon.lua)

NPC candidates 113155

**Inputs** · hail / teach me / serve the temple

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gkrean_Prophet_of_Tallon.lua#L10) Tallon, Zek, Temple, Tactics, efficient, achieve, entered, manner, sacred |
| event\_say · 11 | e.message:findi("teach me") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gkrean_Prophet_of_Tallon.lua#L12) Kromzek, Temple, Tactics, consider, giving, wisdom, serve, teach |
| event\_say · 13 | e.message:findi("serve the temple") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gkrean_Prophet_of_Tallon.lua#L14) Rallos, Zek, Coldain, Tallon, destruction, strategies, inferior, ancient, contain · request, directions |
| event\_trade · 19 | Brell's Divine Strategy #24987 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gkrean_Prophet_of_Tallon.lua#L20) Tactics, environments, surroundings, change, impart, little • SummonItem pool Circlet of Tallon #25037 \| Book of Tactics #25038 \| Gauntlets of Iron Tactics #25039 \| Bracelet of Sacrifice #25042 • AddEXP 50000 • Faction Kromrif #419 30 • Faction Kromzek #448 30 • Faction King Tormax #429 30 • Faction Claws of Veeshan #430 -90 |
| event\_trade · 27 | War Tactics of the Frostreavers #24988 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gkrean_Prophet_of_Tallon.lua#L28) Tactics, environments, surroundings, change, impart, little • SummonItem pool Circlet of Tallon #25037 \| Book of Tactics #25038 \| Gauntlets of Iron Tactics #25039 \| Bracelet of Sacrifice #25042 • AddEXP 50000 • Faction Kromrif #419 30 • Faction Kromzek #448 30 • Faction King Tormax #429 30 • Faction Claws of Veeshan #430 -90 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03360

**Gleed Dragonhunter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gleed_Dragonhunter.lua)

NPC candidates 113373, 113127, 113234

**Inputs** · hail / lands of the wild / young dragons / bow / waste / hunt the beasts

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gleed_Dragonhunter.lua#L10) tundra, lands, looks, sighs, tired |
| event\_say · 11 | e.message:findi("lands of the wild") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gleed_Dragonhunter.lua#L12) King, Tormax, training, wandered, animals, dragons, hunting |
| event\_say · 13 | e.message:findi("young dragons") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gleed_Dragonhunter.lua#L14) distance, dragons, younger, coming, hunted |
| event\_say · 15 | e.message:findi("bow") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gleed_Dragonhunter.lua#L16) Far, intricately, excitement, unslings, crafted, dragons · hunt |
| event\_say · 17 | e.message:findi("waste") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gleed_Dragonhunter.lua#L18) deserves, someone, beasts, shame, hunt · hunt |
| event\_say · 19 | e.message:findi("hunt the beasts") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gleed_Dragonhunter.lua#L20) Hunt, Vluudeen, wonderful, yourself, believe, elusive, foolish · request, hunt, question · variable |
| event\_trade · 25 | Vluudeen's Tail #25137 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gleed_Dragonhunter.lua#L26) Vluudeen, Use, Vluudeen's, huntsman, hunters, others, spirit, worthy · hunt, standing • SummonItem Bow of the Huntsman #25033 • AddEXP 35000 • Faction Kromrif #419 35 • Faction Kromzek #448 8 • Faction Claws of Veeshan #430 -3 • Faction Coldain #406 -17 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03361

**Gragek Mjlorkigar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua)

NPC candidates 113190

**Inputs** · hail / i am a ranger / ready to submit to your will / coif / breastplate / sleeves / bracer / gauntlets / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L11) protector, believe, nature, ranger, call · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a ranger") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L14) None, commitment, conviction, against, answer, easier · directions, question |
| event\_say · 16 | e.message:findi("ready to submit to your will") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L17) Natures, breastplate, gauntlets, woodlands, leggings, struggle |
| event\_say · 19 | e.message:findi("coif") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L20) Three, tarnished, elements, ancient, crushed, protect |
| event\_say · 22 | e.message:findi("breastplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L23) Even, breastplate, components, protection, tarnished, diamonds · request |
| event\_say · 25 | e.message:findi("sleeves") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L26) diligence, tarnished, emeralds, ancient, require |
| event\_say · 28 | e.message:findi("bracer") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L29) tarnished, emeralds, forearms, ancient, crushed · request |
| event\_say · 31 | e.message:findi("gauntlets") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L32) gauntlets, tarnished, ancient, crushed, chain · request |
| event\_say · 34 | e.message:findi("leggings") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L35) continues, sapphires, tarnished, leggings, struggle · request, directions, question |
| event\_say · 37 | e.message:findi("boots") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L38) tarnished, ancient, crushed, require, marble |
| event\_trade · 43 | Ancient Tarnished Chain Coif #24912 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L44) done • SummonItem Forest Stalker's Coif #25363 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 51 | Ancient Tarnished Chain Tunic #24907 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L52) done • SummonItem Forest Stalker's Breastplate #25364 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 59 | Ancient Tarnished Chain Sleeves #24909 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L60) done • SummonItem Forest Stalker's Vambraces #25365 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 67 | Ancient Tarnished Chain Bracer #24911 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L68) done • SummonItem Forest Stalker's Bracer #25366 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 75 | Ancient Tarnished Chain Gauntlets #24913 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L76) done • SummonItem Forest Stalker's Gauntlets #25367 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 83 | Ancient Tarnished Chain Leggings #24908 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L84) done • SummonItem Forest Stalker's Greaves #25368 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 91 | Ancient Tarnished Chain Boots #24910 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Gragek_Mjlorkigar.lua#L92) done • SummonItem Forest Stalker's Boots #25369 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03362

**Grand Armsmith Korin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Grand_Armsmith_Korin.lua)

NPC candidates 113163

**Inputs** · hail / special helmets

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Grand_Armsmith_Korin.lua#L10) \[special helmets\] · Another, Tormax, Ask, recognized, offlander, submitted, helmets, service · gratitude · variable |
| event\_say · 11 | e.message:findi("special helmets") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Grand_Armsmith_Korin.lua#L12) Using, Malevolent, Crown, Warlord's, Shining, Helm, Templar's, Troubadour's, Frostreaver's, Velium, Kromzek, Kings, Cowl, Mortality · request · variable |
| event\_trade · 17 | Malevolent Crown #25349 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Grand_Armsmith_Korin.lua#L18) promised, guard · variable • SummonItem Custom Malevolent Crown #31520 |
| event\_trade · 20 | Warlord's Crown #25433 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Grand_Armsmith_Korin.lua#L21) promised, guard · variable • SummonItem Custom Warlord's Crown #31524 |
| event\_trade · 23 | Shining Helm #25370 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Grand_Armsmith_Korin.lua#L24) promised, guard · variable • SummonItem Custom Shining Helm #31521 |
| event\_trade · 26 | Templar's Crown #25391 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Grand_Armsmith_Korin.lua#L27) promised, guard · variable • SummonItem Custom Templar's Crown #31523 |
| event\_trade · 29 | Troubadour's Helm #25384 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Grand_Armsmith_Korin.lua#L30) promised, guard · variable • SummonItem Custom Troubadour's Helm #31522 |
| event\_trade · 32 | Frostreaver's Velium Crown #30507 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Grand_Armsmith_Korin.lua#L33) promised, guard · variable • SummonItem Custom Frostreaver's Velium Crown #2610 |
| event\_trade · 35 | Crown of the Kromzek Kings #25194 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Grand_Armsmith_Korin.lua#L36) promised, guard · variable • SummonItem Custom Crown of the Kromzek Kings #2611 |
| event\_trade · 38 | Cowl of Mortality #26025 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Grand_Armsmith_Korin.lua#L39) promised, guard · variable • SummonItem Custom Cowl of Mortality #2612 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03339

**Grondon Zekkin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/%2523Grondon_Zekkin.lua)

Empty file. No dialogue inferred.

## I03363

**Grondon Zekkin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Grondon_Zekkin.lua)

NPC candidates 113443

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| walk · - | — | MoveTo p\[1\], p\[2\], p\[3\] |
| fail · - | — | signal sunuva · 113486, 3 • depop |
| event\_spawn · - | — | set\_timer "expire", 300000 |
| event\_waypoint\_depart · 26 | pause \> 0 | set\_timer "expire", pause\*1000 |
| event\_waypoint\_depart · 27 | leg \< #route | walk walk e, leg+1 |
| event\_waypoint\_depart · 28 | otherwise | fail fail |
| event\_timer · - | — | fail fail |
| event\_death\_complete · - | — | signal sunuva · 113486, 11 |

## I03364

**Jaglorm Ygorr** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua)

NPC candidates 113160

**Inputs** · hail / i am a druid / cap / tunic / sleeves / bracer / gloves / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L11) yourself, manling, calls, druid, call · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a druid") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L14) admirable, guardian, leggings, nature's, struggle · directions |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L17) exceptional, ingredients, sapphires, ancient, crushed · request |
| event\_say · 19 | e.message:findi("tunic") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L20) ancient, leather, gained, marble, nature |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L23) jaundice, protects, ancient, leather, protect · request |
| event\_say · 25 | e.message:findi("bracer") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L26) bracelet, ancient, crushed, leather, require · gratitude |
| event\_say · 28 | e.message:findi("gloves") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L29) complete, elements, ancient, crushed, leather |
| event\_say · 31 | e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L32) Furnish, sapphires, leggings, ancient, chipped, leather |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L35) Even, Acquire, protection, emeralds, swiftest, ancient, crushed |
| event\_trade · 40 | Ancient Leather Cap #24919 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L41) done • SummonItem Nature Walker's Circlet #25398 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 48 | Ancient Leather Tunic #24914 + Black Marble #25805 + Black Marble #25805 + Black Marble #25805 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L49) done • SummonItem Nature Walker's Chestguard #25399 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 56 | Ancient Leather Sleeves #24916 + Jaundice Gem #25815 + Jaundice Gem #25815 + Jaundice Gem #25815 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L57) done • SummonItem Nature Walker's Vambraces #25400 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 64 | Ancient Leather Bracelet #24918 + Crushed Opal #25836 + Crushed Opal #25836 + Crushed Opal #25836 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L65) done • SummonItem Nature Walker's Bracer #25401 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 72 | Ancient Leather Gloves #24920 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 | [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L73) done • SummonItem Nature Walker's Gauntlets #25402 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 80 | Ancient Leather Leggings #24915 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 | [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L81) done • SummonItem Nature Walker's Greaves #25403 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 88 | Ancient Leather Boots #24917 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Jaglorm_Ygorr.lua#L89) done • SummonItem Nature Walker's Boots #25404 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03365

**Kelenek Bluadfeth** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua)

NPC candidates 113157

**Inputs** · hail / i am a rogue / you have my services / coif / breastplate / armplate / bracer / gauntlets / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L11) cutthroat, rogue, speak, words · standing, question |
| event\_say · 13 | e.message:findi("i am a rogue") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L14) Several, components, assassin, services, yourself, brought · gratitude, question |
| event\_say · 16 | e.message:findi("you have my services") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L17) Excellent, skullduggery, breastplate, armplates, gauntlets, business · directions, trade |
| event\_say · 19 | e.message:findi("coif") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L20) tarnished, services, suitable, ancient, crushed · request |
| event\_say · 22 | e.message:findi("breastplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L23) breastplate, tarnished, crafting, diamonds, flawless · directions |
| event\_say · 25 | e.message:findi("armplate") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L26) armplates, tarnished, emeralds, ancient, require · request |
| event\_say · 28 | e.message:findi("bracer") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L29) tarnished, emeralds, ancient, crushed, require · gratitude |
| event\_say · 31 | e.message:findi("gauntlets") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L32) gauntlets, tarnished, ancient, crushed, reward · gratitude |
| event\_say · 34 | e.message:findi("greaves") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L35) completed, sapphires, tarnished, leggings, ancient · request |
| event\_say · 37 | e.message:findi("boots") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L38) tarnished, ancient, crushed, marble, pieces |
| event\_trade · 43 | Ancient Tarnished Chain Coif #24912 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L44) done • SummonItem Deceiver's Crown #25377 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 51 | Ancient Tarnished Chain Tunic #24907 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L52) done • SummonItem Deceiver's Chestguard #25378 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 59 | Ancient Tarnished Chain Sleeves #24909 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L60) done • SummonItem Deceiver's Vambraces #25379 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 67 | Ancient Tarnished Chain Bracer #24911 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L68) done • SummonItem Deceiver's Bracer #25380 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 75 | Ancient Tarnished Chain Gauntlets #24913 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L76) done • SummonItem Deceiver's Gauntlets #25381 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 83 | Ancient Tarnished Chain Leggings #24908 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L84) done • SummonItem Deceiver's Greaves #25382 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 91 | Ancient Tarnished Chain Boots #24910 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kelenek_Bluadfeth.lua#L92) done • SummonItem Deceiver's Boots #25383 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03366

**Kellek Felhammer** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kellek_Felhammer.lua)

NPC candidates 113150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 10 | Voucher for Mechanical Net #25281 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kellek_Felhammer.lua#L11) belive, little, envy, fool, hard · conflict · variable • SummonItem Mechanical Net #25107 |
| event\_trade · 13 | Voucher for Toolset #25279 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kellek_Felhammer.lua#L14) Wenglawks, anyways, master, trusts, dunno, mess · variable • [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kellek_Felhammer.lua#L15) together, smacks, fists, looks • SummonItem Coldain Toolset #25104 |
| event\_trade · 17 | Voucher for Spear #25280 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kellek_Felhammer.lua#L18) Another, delivery, careful, break, spear, i'll · warning, question • SummonItem Bekerak's New Spear #25106 |
| event\_trade · 20 | Helssen's Voucher #1722 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kellek_Felhammer.lua#L21) Anyways, Carry, mercenary, skeptical, expected, hearing, loyalty · gratitude • SummonItem Collar of the Storm #1721 • SummonItem Noble's Seal #1723 • AddEXP 2000 • Faction Kromrif #419 1 • Faction Kromzek #448 1 • Faction Coldain #406 -1 • Faction Claws of Veeshan #430 -1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03340

**Khalerogg Dorfenbane** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/%2523Khalerogg_Dorfenbane.lua)

NPC candidates 113559

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/%2523Khalerogg_Dorfenbane.lua#L6) Kromrif, Kael, Drakkel, crushed, bones |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03367

**Khalerogg Dorfenbane** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Khalerogg_Dorfenbane.lua)

NPC candidates 113534

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| walk · - | — | MoveTo p\[1\], p\[2\], p\[3\] |
| fail · - | — | signal sunuva · 113486, 3 • depop |
| event\_spawn · - | — | walk walk e, 1 |
| event\_waypoint\_depart · 28 | pause \> 0 | set\_timer "expire", pause\*1000 |
| event\_waypoint\_depart · 29 | leg \< #route | walk walk e, leg+1 |
| event\_waypoint\_depart · 30 | otherwise | fail fail |
| event\_timer · - | — | fail fail |
| event\_death\_complete · - | — | signal sunuva · 113486, 15 |

## I03368

**King Tormax** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/King_Tormax.lua)

NPC candidates 113215

**Inputs** · hail / task / power

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/King_Tormax.lua#L11) inconsequential, grandfather, purpose, vaguely, father · greeting |
| event\_say · 12 | e.message:findi("task") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/King_Tormax.lua#L13) Kael, Drakkel, exploits, destroy, either, frozen, mortal · request, hunt, conflict |
| event\_say · 14 | e.message:findi("power") | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/King_Tormax.lua#L15) Yelinak, Dain, Frostreaver, foolish, pitiful, deeply, dragon, laughs |
| event\_trade · 20 | Dain Frostreaver's Head #30501 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/King_Tormax.lua#L21) bloody, deeply, laughs, reward, gives · gratitude • SummonItem Belt of Dwarf Slaying #25858 • Faction Yelinak #436 -250 • Faction Dain Frostreaver IV #405 -250 • Faction Kromzek #448 500 • Faction King Tormax #429 500 • AddEXP 250000 |
| event\_trade · 28 | Yelinak's Head #24984 | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/King_Tormax.lua#L29) bloody, deeply, laughs, reward, gives · gratitude • SummonItem Gauntlets of Dragon Slaying #25857 • Faction Yelinak #436 -250 • Faction Dain Frostreaver IV #405 -250 • Faction Kromzek #448 500 • Faction King Tormax #429 500 • AddEXP 250000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03369

**Kragek Thunderforge** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua)

NPC candidates 113158

**Inputs** · hail / i am a warrior / life is a series of battles / helm / breastplate / armplate / bracer / gauntlet / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L11) powerful, service, warrior, gone, seek · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a warrior") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L14) Excellent, Life, ferocity, seasoned, strength, battles, veteran · question |
| event\_say · 16 | e.message:findi("life is a series of battles") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L17) Instead, breastplate, handsomely, armplates, gauntlets, retrieve · hunt, gratitude |
| event\_say · 19 | e.message:findi("helm") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L20) tarnished, ancient, crushed, require, helmet · request |
| event\_say · 22 | e.message:findi("breastplate") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L23) breastplate, discipline, tarnished, diamonds, flawless · request |
| event\_say · 25 | e.message:findi("armplate") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L26) throughout, armplates, tarnished, vambraces, emeralds · question |
| event\_say · 28 | e.message:findi("bracer") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L29) Bracers, Retrieve, components, tarnished, emeralds, ancient, crushed · request, question |
| event\_say · 31 | e.message:findi("gauntlet") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L32) Mighty, Hurry, obliterating, gauntlets, tarnished, ancient, crushed · question · variable |
| event\_say · 34 | e.message:findi("greaves") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L35) Strength, Gather, advantage, important, sapphires, tarnished, ancient · request, question |
| event\_say · 37 | e.message:findi("boots") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L38) tarnished, acquired, ancient, crushed, marbles |
| event\_trade · 43 | Ancient Tarnished Plate Helmet #24905 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L44) done • SummonItem Warlord's Crown #25433 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 51 | Ancient Tarnished Breastplate #24900 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L52) done • SummonItem Warlord's Breastplate #25434 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 59 | Ancient Tarnished Vambraces #24902 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L60) done • SummonItem Warlord's Vambraces #25435 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 67 | Ancient Tarnished Plate Bracelet #24904 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L68) done • SummonItem Warlord's Bracer #25436 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 75 | Ancient Tarnished Plate Gauntlets #24906 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L76) done • SummonItem Warlord's Gauntlets #25437 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 83 | Ancient Tarnished Greaves #24901 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L84) done • SummonItem Warlord's Greaves #25438 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 91 | Ancient Tarnished Plate Boots #24903 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kragek_Thunderforge.lua#L92) done • SummonItem Warlord's Boots #25439 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03341

**Kromzog Zekkin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/%2523Kromzog_Zekkin.lua)

Empty file. No dialogue inferred.

## I03370

**Kromzog Zekkin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kromzog_Zekkin.lua)

NPC candidates 113548

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| walk · - | — | MoveTo p\[1\], p\[2\], p\[3\] |
| fail · - | — | signal sunuva · 113486, 3 • depop |
| event\_spawn · - | — | set\_timer "expire", 300000 |
| event\_waypoint\_depart · 26 | pause \> 0 | set\_timer "expire", pause\*1000 |
| event\_waypoint\_depart · 27 | leg \< #route | walk walk e, leg+1 |
| event\_waypoint\_depart · 28 | otherwise | fail fail |
| event\_timer · - | — | fail fail |
| event\_death\_complete · - | — | signal sunuva · 113486, 12 |

## I03371

**Kyenka** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kyenka.lua)

NPC candidates 113133

**Inputs** · hail / dragons / purge / assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kyenka.lua#L10) Rumors, King, Tormax, Kyenka, Duke, Kael, Drakkel, concerning, greatness, nefarious, dragons, matters · variable |
| event\_say · 11 | e.message:findi("dragons") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kyenka.lua#L12) Kael, Drakkel, Eventually, Kromzek, dragons, living, menace, people, remain |
| event\_say · 13 | e.message:findi("purge") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kyenka.lua#L14) King, Tormax, sympathetic, assisting, mercenary, powerful, wildest · request |
| event\_say · 15 | e.message:findi("assist") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kyenka.lua#L16) Rally, adventurers, continent, together, dragons, impart · request, hunt |
| event\_trade · 21 | Great Dragon's Head #25119 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kyenka.lua#L22) crafted, dragons, efforts, warning, reward · hunt, gratitude, warning • SummonItem Barbed Dragonscale Boots #25029 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction King Tormax #429 20 • Faction Claws of Veeshan #430 -60 • AddEXP 100 |
| event\_trade · 29 | Greater Dragon's Head #25118 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Kyenka.lua#L30) King, Tormax's, fashioned, pauldrons, brought, dragon, scales · variable • SummonItem Barbed Dragonscale Pauldrons #25028 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction King Tormax #429 20 • Faction Claws of Veeshan #430 -60 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03372

**Mjeldor Felstorm** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua)

NPC candidates 113161

**Inputs** · hail / i am a magician / cap / robe / sleeves / wristband / gloves / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L11) themselves, magicians, magician, little, call · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a magician") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L14) accomplish, wristbands, completed, leggings, several · gratitude |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L17) ancient, crushed, receive, require, turban |
| event\_say · 19 | e.message:findi("robe") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L20) exquisite, emeralds, exchange, pristine, ancient |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L23) ancient, durable, sleeves, topazes, flawed · request |
| event\_say · 25 | e.message:findi("wristband") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L26) wristband, crafting, requires, sapphire, ancient · request |
| event\_say · 28 | e.message:findi("gloves") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L29) ancient, crushed, gloves, return, three · request, directions |
| event\_say · 31 | e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L32) pantaloons, nephrites, leggings, provided, ancient |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L35) jaundice, ancient, crushed, receipt, supple |
| event\_trade · 40 | Ancient Silk Turban #24926 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L41) done • SummonItem Summoner's Circlet #25419 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 48 | Ancient Silk Robe #24921 + Pristine Emerald #25807 + Pristine Emerald #25807 + Pristine Emerald #25807 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L49) done • SummonItem Summoner's Robe #25420 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 56 | Ancient Silk Sleeves #24923 + Flawed Topaz #25818 + Flawed Topaz #25818 + Flawed Topaz #25818 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L57) done • SummonItem Summoner's Sleeves #25421 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 64 | Ancient Silk Wristband #24925 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L65) done • SummonItem Summoner's Warband #25422 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 72 | Ancient Silk Gloves #24927 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L73) done • SummonItem Summoner's Gloves #25423 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 80 | Ancient Silk Pantaloons #24922 + Nephrite #25816 + Nephrite #25816 + Nephrite #25816 | [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L81) done • SummonItem Summoner's Pantaloons #25424 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 88 | Ancient Silk Boots #24924 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Mjeldor_Felstorm.lua#L89) done • SummonItem Summoner's Boots #25425 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03373

**Nerik Wolfsoul** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Nerik_Wolfsoul.lua)

Empty file. No dialogue inferred.

## I03374

**Noble Helssen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Noble_Helssen.lua)

NPC candidates 113108

**Inputs** · hail / looking for work / i am interested / plane of growth \| plane of existence / how will i help you \| how can i help you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Noble_Helssen.lua#L11) Unless, immediately, generosity, generously, trespassed, obviously · standing |
| event\_say · 12 | e.message:findi("looking for work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Noble_Helssen.lua#L13) Wakening, Land, mercenaries, interested, population, wandering, annoying · request, standing, question · variable |
| event\_say · 14 | e.message:findi("i am interested") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Noble_Helssen.lua#L15) Mercenaries, delivery, supplies, deliver, across, return · request, trade • SummonItem Field Supplies #1724 |
| event\_say · 17 | e.message:findi("plane of growth") or e.message:findi("plane of existence") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Noble_Helssen.lua#L18) Wakening, Nexus, Growth, short-sighted, destroying, happening, mercenary, resources · directions |
| event\_say · 19 | e.message:findi("how will i help you") or e.message:findi("how can i help you") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Noble_Helssen.lua#L20) Corudoth, Remind, forthcoming, obligation, inscribed, venerable, answers · directions |
| event\_trade · 25 | Report of Failure #1709 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Noble_Helssen.lua#L26) Drioc's, Savage, Within, Plane, Growth, eliminated, creatures, existence, glancing, another · conflict · variable • Faction Kromzek #448 10 • Faction Kromrif #419 10 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -30 • AddEXP 1000 • SummonItem Inscribed Velium Tablet #1710 • SummonItem Enchanted Velium Mask #1713 |
| event\_trade · 34 | Arcanum of Rosh #1712 + Ancient Rusted Key #1714 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Noble_Helssen.lua#L35) Ahhh, 1, 3, Kellek, Wenglawks, combatant, mercenary, sorcerous, treasures, possible · request, gratitude, standing • Faction Kromzek #448 10 • Faction Kromrif #419 10 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -30 • AddEXP 2000 • SummonItem Helssen's Voucher #1722 |
| event\_trade · 42 | Helssen's Voucher #1722 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Noble_Helssen.lua#L43) Excellent, Competence, Wakening, participation, definitely, welcome, choice, reward · gratitude, greeting · variable • SummonItem Helssen's Prismatic Trinket #1720 • SummonItem Noble's Seal #1723 • AddEXP 2000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03375

**Nojas Blackfist** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Nojas_Blackfist.lua)

NPC candidates 113194, 113282

**Inputs** · hail / serve / minor task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Nojas_Blackfist.lua#L11) elements, destroy, raiding, brings, giants · hunt, question |
| event\_say · 12 | e.message:findi("serve") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Nojas_Blackfist.lua#L13) research, masters, serving, several, better |
| event\_say · 14 | e.message:findi("minor task") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Nojas_Blackfist.lua#L15) Tunare, Sifaye, Wakening, abominations, connection, commoners, protected, strength · request, directions, gratitude |
| event\_trade · 20 | Wings of a Sifaye Knight #25112 + Sifaye Head #25113 + Sifaye Head #25113 + Sifaye Head #25113 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Nojas_Blackfist.lua#L21) starting, yourself, prove, small, token • SummonItem Silver Dragon Tattoo #25056 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03376

**Pollos Stormkeeper** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Pollos_Stormkeeper.lua)

NPC candidates 113116

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("Hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Pollos_Stormkeeper.lua#L7) desire, things, place, vault · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03377

**Regbor Vallgerthon** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Regbor_Vallgerthon.lua)

Empty file. No dialogue inferred.

## I03378

**Reivaj the Battlerager** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Reivaj_the_Battlerager.lua)

NPC candidates 113248

**Inputs** · hail / purpose / battlerager / rallos zek / plan / blizzent

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Reivaj_the_Battlerager.lua#L11) Iceshard, purpose, halls, manor, tread, lost · greeting, question · variable |
| event\_say · 12 | e.message:findi("purpose") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Reivaj_the_Battlerager.lua#L13) Kromrif, Iceshard, battlerager, brothers, wielding, fortune, purpose · directions |
| event\_say · 14 | e.message:findi("battlerager") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Reivaj_the_Battlerager.lua#L15) Rallos, Zek, berserkers, efficient, animals, destroy, foolish · hunt |
| event\_say · 16 | e.message:findi("rallos zek") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Reivaj_the_Battlerager.lua#L17) greater, guides, helped, mapped, blade |
| event\_say · 18 | e.message:findi("plan") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Reivaj_the_Battlerager.lua#L19) Kael, Drakkel, Coldain, Thurgadin, Kromrif, Blizzent, planning, destroy, elusive, several, always · hunt, directions |
| event\_say · 20 | e.message:findi("blizzent") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Reivaj_the_Battlerager.lua#L21) Blizzent, Vorken, Klaggen, occasionally, correctly, probably, remember, retrieve · hunt |
| event\_trade · 26 | Bllizent's Fang #25117 | SummonItem Vehement Sword of Reivaj #25083 • Faction Kromrif #419 30 • Faction Kromzek #448 30 • Faction Coldain #406 -30 • Faction Claws of Veeshan #430 -30 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03379

**Semkak Prophet of Vallon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Semkak_Prophet_of_Vallon.lua)

NPC candidates 113152

**Inputs** · hail / teach / serve

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Semkak_Prophet_of_Vallon.lua#L10) Vallon, Zek, Temple, Strategy, Forethought, powerful, entered, leader, sacred, teach |
| event\_say · 11 | e.message:findi("teach") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Semkak_Prophet_of_Vallon.lua#L12) Kromzek, Kromrif, Vallon, consider, strategy, against, dragons, advice |
| event\_say · 13 | e.message:findi("serve") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Semkak_Prophet_of_Vallon.lua#L14) Velious, Temple, Strategy, strategies, knowledge, whatever, ageless, ancient · request, hunt, directions |
| event\_trade · 19 | Golden Tablet of Draconic Strategy #24986 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Semkak_Prophet_of_Vallon.lua#L20) Temple, Strategy, strategies, graveyard, knowledge, acquired, dragons' · request, gratitude · variable • Faction Kromrif #419 20 • Faction Kromzek #448 20 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -30 • AddEXP 1750000 • SummonItem Book of Strategy #25035 |
| event\_trade · 27 | Scroll of Scaled Tactics #24985 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Semkak_Prophet_of_Vallon.lua#L28) King, Tormax, Vallon, maneuvers, describe, warriors, ancient, dragons · request • Faction Kromrif #419 20 • Faction Kromzek #448 20 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -30 • AddEXP 1750000 • SummonItem pool Steel Wristband of Strategy #25036 \| Shield of Battle #25040 \| Circlet of Vallon #25034 \| Book of Strategy #25035 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03380

**Slaggak the Trainer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Slaggak_the_Trainer.lua)

NPC candidates 113359, 113295

**Inputs** · hail / serve / coldain / skulls / shard wurm / bounty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Slaggak_the_Trainer.lua#L11) Slaggak, Kromrif, King, Tormax, honorable, trainer, ready, serve, soon · greeting · variable |
| event\_say · 12 | e.message:findi("serve") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Slaggak_the_Trainer.lua#L13) Coldain, pestering, damnable, slaying, wyverns, little · question |
| event\_say · 14 | e.message:findi("coldain") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Slaggak_the_Trainer.lua#L15) Coldain, Thinking, Slaggak, necklaces, slaughter, position, allowed, defiled · conflict |
| event\_say · 16 | e.message:findi("skulls") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Slaggak_the_Trainer.lua#L17) Coldain, King, Tormax, Militia, talismans, fashion, armory, return, reward · request, hunt, directions, gratitude |
| event\_say · 18 | e.message:findi("shard wurm") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Slaggak_the_Trainer.lua#L19) Kael, Drakkel, nonetheless, ferocious, nuisance, whatever, ancient · directions, question |
| event\_say · 20 | e.message:findi("bounty") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Slaggak_the_Trainer.lua#L21) Every, authorized, relatives, vambraces, cerulean, exploits · request, hunt, gratitude |
| event\_trade · 26 | Coldain Head #30081 + Coldain Head #30081 + Coldain Head #30081 + Coldain Head #30081 | SummonItem pool Giant Scalemail Belt #25011 \| Giant Scalemail Boots #25016 \| Giant Scalemail Bracer #25013 \| Giant Scalemail Cloak #25010 \| Giant Scalemail Gauntlets #25017 \| Giant Scalemail Gloves #25014 \| Giant Scalemail Gorget #25007 \| Giant Scalemail Helm #25005 \| Giant Scalemail Leggings #25015 \| Giant Scalemail Mantle #2500 • Faction Kromrif #419 20 • Faction Kromzek #448 20 • Faction Coldain #406 -60 • Faction Claws of Veeshan #430 -60 • AddEXP 100 |
| event\_trade · 33 | Shard Wurm Fang #25100 + Shard Wurm Fang #25100 + Shard Wurm Fang #25100 + Shard Wurm Fang #25100 | SummonItem Cerulean Greaves #25071 • Faction Kromrif #419 20 • Faction Kromzek #448 20 • Faction Coldain #406 -60 • Faction Claws of Veeshan #430 -60 • AddEXP 100 |
| event\_trade · 40 | Ice Wyvern Stinger #25101 + Ice Wyvern Stinger #25101 + Ice Wyvern Stinger #25101 + Ice Wyvern Stinger #25101 | SummonItem Cerulean Vambraces #25070 • Faction Kromrif #419 20 • Faction Kromzek #448 20 • Faction Coldain #406 -60 • Faction Claws of Veeshan #430 -60 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03381

**Staff Sergeant Drioc** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Staff_Sergeant_Drioc.lua)

NPC candidates 113067

**Inputs** · hail / seeking work \| looking for work

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Staff_Sergeant_Drioc.lua#L10) importance, anything, organize, patience, glances · standing |
| event\_say · 11 | e.message:findi("seeking work") or e.message:findi("looking for work") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Staff_Sergeant_Drioc.lua#L12) Tunarean, Court, Kromrif, Eastern, Wastes, Payment, reinforcements, mercenaries, assignment, commanding, considers • SummonItem Mercenary Assignment #1702 |
| event\_trade · 18 | Krofer's Requisition #1706 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Staff_Sergeant_Drioc.lua#L19) Seeing, Corporal, Hlash, Krofer, rendezvous, furrowed, certain, glances, passage · request • SummonItem Signed Requisition #1707 • AddEXP 100 |
| event\_trade · 22 | Report of Failure #1709 | [L23 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Staff_Sergeant_Drioc.lua#L23) Drioc, investments, destroyed, finacier, happened, supposed · request, question • SummonItem Report of Failure #1709 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03382

**Stoem Lekbar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua)

NPC candidates 113187

**Inputs** · hail / i am an enchanter / cap / robe / sleeves / wristband / gloves / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L11) enchanters, themselves, enchanter, call, seek · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am an enchanter") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L14) accomplish, wristbands, completed, leggings, several · gratitude |
| event\_say · 16 | e.message:findi("cap") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L17) ancient, crushed, receive, require, turban |
| event\_say · 19 | e.message:findi("robe") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L20) exquisite, emeralds, exchange, pristine, ancient |
| event\_say · 22 | e.message:findi("sleeves") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L23) ancient, durable, sleeves, topazes, flawed · request |
| event\_say · 25 | e.message:findi("wristband") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L26) wristband, crafting, requires, sapphire, ancient · request |
| event\_say · 28 | e.message:findi("gloves") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L29) ancient, crushed, topazes, gloves, return · request, directions |
| event\_say · 31 | e.message:findi("leggings") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L32) pantaloons, nephrites, leggings, provided, ancient |
| event\_say · 34 | e.message:findi("boots") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L35) jaundice, ancient, crushed, receipt, trilogy |
| event\_trade · 40 | Ancient Silk Turban #24926 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L41) done • SummonItem Dazzling Circlet #25426 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 48 | Ancient Silk Robe #24921 + Pristine Emerald #25807 + Pristine Emerald #25807 + Pristine Emerald #25807 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L49) done • SummonItem Dazzling Robe #25427 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 56 | Ancient Silk Sleeves #24923 + Flawed Topaz #25818 + Flawed Topaz #25818 + Flawed Topaz #25818 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L57) done • SummonItem Dazzling Sleeves #25428 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 64 | Ancient Silk Wristband #24925 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L65) done • SummonItem Dazzling Wristguard #25429 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 72 | Ancient Silk Gloves #24927 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L73 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L73) done • SummonItem Dazzling Gloves #25430 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 80 | Ancient Silk Pantaloons #24922 + Nephrite #25816 + Nephrite #25816 + Nephrite #25816 | [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L81) done • SummonItem Dazzling Trousers #25431 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 88 | Ancient Silk Boots #24924 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 | [L89 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Stoem_Lekbar.lua#L89) done • SummonItem Dazzling Slippers #25432 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03405

**sunuva** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/sunuva.lua)

NPC candidates 113486

**Inputs** · the dain shall be slain for the peace we must obtain \| idle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| fail · - | — | depop\_all 113440 |
| fail · - | — | depop\_all 113443 |
| fail · - | — | depop\_all 113548 |
| fail · - | — | depop\_all 113492 |
| fail · - | — | depop\_all 113471 |
| fail · - | — | depop\_all 113534 |
| fail · - | — | depop\_all 113528 |
| fail · - | — | depop\_all 113508 |
| fail · - | — | depop\_with\_timer |
| event\_spawn · - | — | set\_timer "proxsay", 2000 |
| event\_timer · - | — | stop\_timer "proxsay" |
| event\_timer · - | — | set\_proximity NPC.X-14, NPC.X+20, NPC.Y-10, NPC.Y+10 |
| event\_proximity\_say · - | — | unique\_spawn Doldigun\_Steinwielder · 113440, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_signal · 57 | e.signal == 3 | fail fail |
| event\_signal · 68 | not spawned\[2\] and dead\[1\] | unique\_spawn Grondon\_Zekkin · 113443, 0, 0, 1170, -825, -116, 177 |
| event\_signal · 72 | not spawned\[3\] and dead\[1\] | unique\_spawn Kromzog\_Zekkin · 113548, 0, 0, 1175, -856, -116, 204 |
| event\_signal · 76 | not spawned\[4\] and dead\[2\] | unique\_spawn Vinric\_Thunderclap · 113492, 0, 0, 1133, -911, -116, 0 |
| event\_signal · 80 | not spawned\[5\] and dead\[3\] | unique\_spawn Zlirron\_Windchill · 113471, 0, 0, 1125, -768, -116, 0 |
| event\_signal · 84 | not spawned\[6\] and dead\[4\] and dead\[5\] | unique\_spawn Khalerogg\_Dorfenbane · 113534, 0, 0, 1133, -911, -116, 0 |
| event\_signal · 88 | not spawned\[7\] and dead\[6\] | unique\_spawn Valorankt\_Zekkin · 113528, 0, 0, 1125, -768, -116, 0 |
| event\_signal · 92 | not spawned\[8\] and dead\[7\] | unique\_spawn #Doldigun\_Steinwielder · 113508, 0, 0, 1143, -840, -126, 0 |

## I03383

**Svekk Fangbinder** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Svekk_Fangbinder.lua)

NPC candidates 113167

**Inputs** · hail / supplies / giants / eastern wastes / wakening land / great divide / klezendian

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Svekk_Fangbinder.lua#L11) Svekk, Wenglawks, supplies, mundane, servant, humble, track · greeting, trade · variable |
| event\_say · 12 | e.message:findi("supplies") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Svekk_Fangbinder.lua#L13) Normally, Kael, supplies, deliver, outside, giants, kinds · request |
| event\_say · 14 | e.message:findi("giants") | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Svekk_Fangbinder.lua#L15) Kromrif, Coldain, Thurgadin, encampments, deliveries, dispatched, intended, outposts |
| event\_say · 16 | e.message:findi("eastern wastes") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Svekk_Fangbinder.lua#L17) Kromrif, Eastern, Kael, Drakkel, Normally, Fjloaren, Icebane, unforgiving, themselves, requested, purchase, recently · request, greeting |
| event\_say · 18 | e.message:findi("wakening land") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Svekk_Fangbinder.lua#L19) Korzak, Stonehammer, Wakening, Land, Kael, attempting, handsomely, accursed, supplies, deliver · request, trade |
| event\_say · 20 | e.message:findi("great divide") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Svekk_Fangbinder.lua#L21) Bekerak, Coldbones, wonderful, fortress, purchase, supplies, warriors · request, trade, standing · variable |
| event\_say · 22 | e.message:findi("klezendian") | [L23 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Svekk_Fangbinder.lua#L23) Klezendian, Crystal, Caverns, Rygorr, Velium, Coldain, crystals, nameless, beneath, eastern, various |
| event\_trade · 28 | gold 500 | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Svekk_Fangbinder.lua#L29) corner, heaves, large, pack, pile • AddEXP 250 • SummonItem Giant Sack of Supplies #25266 |
| event\_trade · 32 | Velium Torque #25278 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Svekk_Fangbinder.lua#L33) Velium, hundred, pieces, torque, gold · request, trade • Faction Kromzek #448 10 • Faction Kromrif #419 10 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -30 • AddEXP 250 • AddMoneyToPP 0, 0, 100, 0, true |
| event\_trade · 40 | Bekerak's Letter to Svekk #25267 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Svekk_Fangbinder.lua#L41) Klezendian, Crystals, supplies, crystal, voucher, return, source · request • Faction Kromzek #448 10 • Faction Kromrif #419 10 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -30 • AddEXP 250 • SummonItem Supply Voucher #25270 |
| event\_trade · 48 | Supply Voucher #25270 + Klezendian Crystal #25271 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Svekk_Fangbinder.lua#L49) supplies, ready, trip • Faction Kromzek #448 10 • Faction Kromrif #419 10 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -30 • AddEXP 250 • SummonItem Large Supply Sack for Bekerak #25269 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03384

**The Avatar of War** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/The_Avatar_of_War.lua)

NPC candidates 113457

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## I03342

**The Idol of Rallos Zek** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/%2523The_Idol_of_Rallos_Zek.lua)

NPC candidates 113341

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn The\_Avatar\_of\_War · 113457, 0, 0, 1292, 1058, -95, 259 |

## I03386

**The sound of** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/The_sound_of.lua)

NPC candidates 113422

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/The_sound_of.lua#L3) directions, chanting, coming, seems • depop\_with\_timer |

## I03385

**The Statue of Rallos Zek** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/The_Statue_of_Rallos_Zek.lua)

NPC candidates 113071

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L2 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/The_Statue_of_Rallos_Zek.lua#L2) Protect, Idol, Zek |
| event\_death\_complete · - | — | unique\_spawn #The\_Idol\_of\_Rallos\_Zek · 113341, 0, 0, 1289, 1300, -90, 259 |
| event\_combat · 7 | e.joined | signal Armor\_of\_Zek · 113131, 1 |

## I03387

**Ulkar Jollkarek** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua)

NPC candidates 113159

**Inputs** · hail / i am a wizard / undertake your tasks / cap / robe / sleeves / wristband / gloves / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L11) yourself, manling, wizard, calls, call · directions, greeting, question |
| event\_say · 13 | e.message:findi("i am a wizard") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L14) Excellent, undertake, weakling, skills, sight, tasks · question |
| event\_say · 16 | e.message:findi("undertake your tasks") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L17) wristbands, challenge, completed, leggings, sleeves · gratitude |
| event\_say · 19 | e.message:findi("cap") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L20) ancient, crushed, receive, require, turban |
| event\_say · 22 | e.message:findi("robe") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L23) exquisite, emeralds, exchange, pristine, ancient |
| event\_say · 25 | e.message:findi("sleeves") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L26) ancient, durable, sleeves, topazes, flawed · request |
| event\_say · 28 | e.message:findi("wristband") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L29) wristband, crafting, requires, sapphire, ancient · request |
| event\_say · 31 | e.message:findi("gloves") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L32) ancient, crushed, gloves, return, three · request, directions |
| event\_say · 34 | e.message:findi("leggings") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L35) pantaloons, nephrites, leggings, provided, ancient |
| event\_say · 37 | e.message:findi("boots") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L38) jaundice, ancient, crushed, receipt, supple |
| event\_trade · 43 | Ancient Silk Turban #24926 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 + Crushed Flame Opal #25837 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L44) done • SummonItem Circlet of the Invoker #25405 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 51 | Ancient Silk Robe #24921 + Pristine Emerald #25807 + Pristine Emerald #25807 + Pristine Emerald #25807 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L52) done • SummonItem Robe of the Invoker #25406 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 59 | Ancient Silk Sleeves #24923 + Flawed Topaz #25818 + Flawed Topaz #25818 + Flawed Topaz #25818 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L60) done • SummonItem Sleeves of the Invoker #25407 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 67 | Ancient Silk Wristband #24925 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L68) done • SummonItem Bangle of the Invoker #25408 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 75 | Ancient Silk Gloves #24927 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L76) done • SummonItem Gloves of the Invoker #25409 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 83 | Ancient Silk Pantaloons #24922 + Nephrite #25816 + Nephrite #25816 + Nephrite #25816 | [L84 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L84) done • SummonItem Pants of the Invoker #25410 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 91 | Ancient Silk Boots #24924 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 + Crushed Jaundice Gem #25829 | [L92 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Ulkar_Jollkarek.lua#L92) done • SummonItem Boots of the Invoker #25411 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03343

**Valorankt Zekkin** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/%2523Valorankt_Zekkin.lua)

NPC candidates 113558

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/%2523Valorankt_Zekkin.lua#L6) Kromrif, Kael, Drakkel, crushed, bones |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03388

**Valorankt Zekkin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Valorankt_Zekkin.lua)

NPC candidates 113528

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| walk · - | — | MoveTo p\[1\], p\[2\], p\[3\] |
| fail · - | — | signal sunuva · 113486, 3 • depop |
| event\_spawn · - | — | walk walk e, 1 |
| event\_waypoint\_depart · 28 | pause \> 0 | set\_timer "expire", pause\*1000 |
| event\_waypoint\_depart · 29 | leg \< #route | walk walk e, leg+1 |
| event\_waypoint\_depart · 30 | otherwise | fail fail |
| event\_timer · - | — | fail fail |
| event\_death\_complete · - | — | [L44 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Valorankt_Zekkin.lua#L44) Doldigun, Show, yourself, trouble, welcome, caused, longer · greeting |
| event\_death\_complete · - | — | signal sunuva · 113486, 16 |

## I03389

**Veldern Blackhammer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua)

NPC candidates 113162

**Inputs** · hail / i am a shadowknight / i want some armor / helm / breastplate / armplate / bracer / gauntlet / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L11) looks • [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L13) Speak, Otherwise, shadowknight, elsewhere, address, further, prattle · question · variable |
| event\_say · 15 | e.message:findi("i am a shadowknight") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L16) annoying, gullet, little, pretty, armor · question |
| event\_say · 18 | e.message:findi("i want some armor") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L19) deeply, laughs • [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L21) breastplate, transparent, components, armplates, gauntlets · variable |
| event\_say · 23 | e.message:findi("helm") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L24) immediately, comprehend, beginning, tarnished, ancient · question |
| event\_say · 26 | e.message:findi("breastplate") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L27) Nothing, insignificant, breastplate, perfection, tarnished, diamonds · trade |
| event\_say · 29 | e.message:findi("armplate") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L30) components, armplates, tarnished, vambraces, emeralds · request |
| event\_say · 32 | e.message:findi("bracer") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L33) decoration, tarnished, emeralds, ancient, bracers · standing |
| event\_say · 35 | e.message:findi("gauntlet") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L36) Fetch, gauntlets, important, tarnished, attempts, precious · request, question |
| event\_say · 38 | e.message:findi("greaves") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L39) Legs, sapphires, tarnished, favorite, leggings, retrieve · standing, question |
| event\_say · 41 | e.message:findi("boots") | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L42) tarnished, acquire, ancient, crushed, prattle · standing, question |
| event\_trade · 47 | Ancient Tarnished Plate Helmet #24905 + Crushed Coral #25831 + Crushed Coral #25831 + Crushed Coral #25831 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L48) done • SummonItem Malevolent Crown #25349 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 55 | Ancient Tarnished Breastplate #24900 + Flawless Diamond #25814 + Flawless Diamond #25814 + Flawless Diamond #25814 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L56) done • SummonItem Malevolent Breastplate #25350 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 63 | Ancient Tarnished Vambraces #24902 + Flawed Emerald #25821 + Flawed Emerald #25821 + Flawed Emerald #25821 | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L64) done • SummonItem Malevolent Vambraces #25351 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 71 | Ancient Tarnished Plate Bracelet #24904 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L72) done • SummonItem Malevolent Bracer #25352 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 79 | Ancient Tarnished Plate Gauntlets #24906 + Crushed Topaz #25832 + Crushed Topaz #25832 + Crushed Topaz #25832 | [L80 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L80) done • SummonItem Malevolent Gauntlets #25353 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 87 | Ancient Tarnished Greaves #24901 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 + Flawed Sea Sapphire #25825 | [L88 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L88) done • SummonItem Malevolent Greaves #25354 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 95 | Ancient Tarnished Plate Boots #24903 + Crushed Black Marble #25833 + Crushed Black Marble #25833 + Crushed Black Marble #25833 | [L96 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Veldern_Blackhammer.lua#L96) done • SummonItem Malevolent Boots #25355 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03344

**Vinric Thunderclap** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/%2523Vinric_Thunderclap.lua)

Empty file. No dialogue inferred.

## I03390

**Vinric Thunderclap** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vinric_Thunderclap.lua)

NPC candidates 113492

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| walk · - | — | MoveTo p\[1\], p\[2\], p\[3\] |
| fail · - | — | signal sunuva · 113486, 3 • depop |
| event\_spawn · - | — | walk walk e, 1 |
| event\_waypoint\_depart · 28 | pause \> 0 | set\_timer "expire", pause\*1000 |
| event\_waypoint\_depart · 29 | leg \< #route | walk walk e, leg+1 |
| event\_waypoint\_depart · 30 | otherwise | fail fail |
| event\_timer · - | — | fail fail |
| event\_death\_complete · - | — | signal sunuva · 113486, 13 |

## I03391

**Vkjor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vkjor.lua)

NPC candidates 113276, 113365, 113180

**Inputs** · hail / something else / taken care of / fight like a dragon / losses \| losers / help you with / ice wurm

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vkjor.lua#L10) Kael, Drakkel, Vkjor, Gladiators, themselves, entertain, populace, welcome, master · greeting, question · variable |
| event\_say · 11 | e.message:findi("something else") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vkjor.lua#L12) Zek, gladiator, children, however, several, battle · question |
| event\_say · 13 | e.message:findi("taken care of") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vkjor.lua#L14) However, capable, several, dragon, things, dealt · question |
| event\_say · 15 | e.message:findi("fight like a dragon") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vkjor.lua#L16) Several, Nevederia, Temple, Rallos, Zek, destroying, dragons, suppose, defile, dragon |
| event\_say · 17 | e.message:findi("losses") or e.message:findi("losers") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vkjor.lua#L18) Vkjrog, Rallos, Zek, Plane, War, However, Nevederia, Temple, Veeshan, Slay, satisfaction, compensate, knowledge, suffering · request, hunt |
| event\_say · 19 | e.message:findi("help you with") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vkjor.lua#L20) Zek, gladiator, children, however, several, battle · question |
| event\_say · 21 | e.message:findi("ice wurm") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vkjor.lua#L22) Graktar, Eastern, Wastes, Vkalth, recently, traveled, brother, remains, assist · request • SummonItem Large Note #25102 |
| event\_trade · 28 | Bloody Claw of Jerigozia #25128 + Bloody Claw of Draazak #25129 + Bloody Claw of Veredenia #25127 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vkjor.lua#L29) Vkjrog, Nevederia, Vkjor, attention, gauntlets, children, honestly, destroy · hunt · variable • Faction Kromzek #448 5 • Faction Kromrif #419 5 • Faction King Tormax #429 5 • Faction Claws of Veeshan #430 -10 • AddEXP 40000 • SummonItem Silver Steel Gauntlets #25078 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03392

**Vorken Iceshard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua)

NPC candidates 113283

**Inputs** · hail / allegiances / motives / power / story / beleveios / murder / family / dragons / great deeds / please you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L12) Vorken, Iceshard, Leave, allegiances, servants, pieces, lords, manor · standing |
| event\_say · 13 | e.message:findi("allegiances") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L14) Loyalties, Kael, King, Tormax, Coldain, mercenaries, fortunes, question, dragons, motives |
| event\_say · 15 | e.message:findi("motives") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L16) King, Tormax, advocates, eradicate, happiness, constant, possible · conflict, question |
| event\_say · 17 | e.message:findi("power") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L18) Believe, possession, understand, happiness, slightly, acquire · request, directions, question |
| event\_say · 19 | e.message:findi("story") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L20) Kael, Drakkel, Klaggan, Kromrif, Beleveios, Thunderstone, eventually, attention, committed, wandering, ascended |
| event\_say · 21 | e.message:findi("beleveios") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L22) \[murder\] · Beleveios, Four, Iceshards, Klaggan, assailants, attempting, encampment, attempted, champions · hunt |
| event\_say · 23 | e.message:findi("murder") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L24) \[family\] · Beleveios, Klaggan, dumbfounded, forgiveness, slaughtered, beleveios', honorable · conflict |
| event\_say · 25 | e.message:findi("family") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L26) Beleveios, Kromrif, Thunderstone, assassination, possessions, attempting, beleveios', vengeance · request, hunt, directions, gratitude, conflict |
| event\_say · 27 | e.message:findi("dragons") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L28) King, Tormax, destroy, dragons, noticed, cause, deeds · hunt, question |
| event\_say · 29 | e.message:findi("great deeds") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L30) Kael, Drakkel, immediately, dragonkind, audience, expected, members · hunt, conflict |
| event\_say · 31 | e.message:findi("please you") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L32) Bllizent, intelligent, nightmares, beast's, brother, elderly · request, hunt |
| event\_trade · 37 | Bllizent's Fang #25117 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L38) gratitude, prophecy, knowing, dreams, easier · request · variable • SummonItem Dragonhide Belt #25049 • Faction Kromrif #419 30 • Faction Kromzek #448 30 • Faction Coldain #406 -30 • Faction Claws of Veeshan #430 -30 • AddEXP 1000 |
| event\_trade · 45 | Head of Ekelng Thunderstone #25116 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vorken_Iceshard.lua#L46) Congratulations, Ekelng, Kromrif, forgiveness, mercenary, precious, warrior, earned · gratitude, conflict, question • SummonItem Vambraces of Avoidance #25048 • Faction Kromrif #419 30 • Faction Kromzek #448 30 • Faction Coldain #406 -30 • Faction Claws of Veeshan #430 -30 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03393

**Vylleam Vyaeltor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua)

NPC candidates 113185

**Inputs** · hail / i am a cleric / i wish your aid / helm / breastplate / armplate / bracer / gauntlet / greaves / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L11) bows • [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L13) Someone, outlanders, homelands, stranger, looking, cleric · greeting, standing, question |
| event\_say · 15 | e.message:findi("i am a cleric") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L16) Ahhh, conviction, potential, devotion, calling, mortal · question |
| event\_say · 18 | e.message:findi("i wish your aid") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L19) breastplate, armplates, gauntlets, achieved, rewarded |
| event\_say · 21 | e.message:findi("helm") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L22) sapphires, tarnished, ancient, crushed, helmet · directions |
| event\_say · 24 | e.message:findi("breastplate") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L25) breastplate, tarnished, protects, ancient, marble |
| event\_say · 27 | e.message:findi("armplate") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L28) armplates, tarnished, jaundice, ancient, require · directions |
| event\_say · 30 | e.message:findi("bracer") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L31) acquisition, tarnished, faithful, ancient, bracers |
| event\_say · 33 | e.message:findi("gauntlet") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L34) gauntlets, tarnished, ancient, crushed, reward · gratitude |
| event\_say · 36 | e.message:findi("greaves") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L37) sapphires, tarnished, acquire, ancient, chipped · request |
| event\_say · 39 | e.message:findi("boots") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L40) tarnished, emeralds, ancient, crushed, trilogy |
| event\_trade · 45 | Ancient Tarnished Plate Helmet #24905 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L46) done • SummonItem Templar's Crown #25391 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 53 | Ancient Tarnished Breastplate #24900 + Black Marble #25805 + Black Marble #25805 + Black Marble #25805 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L54) done • SummonItem Templar's Chestplate #25392 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 61 | Ancient Tarnished Vambraces #24902 + Jaundice Gem #25815 + Jaundice Gem #25815 + Jaundice Gem #25815 | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L62) done • SummonItem Templar's Vambraces #25393 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 69 | Ancient Tarnished Plate Bracelet #24904 + Crushed Opal #25836 + Crushed Opal #25836 + Crushed Opal #25836 | [L70 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L70) done • SummonItem Templar's Bracer #25394 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 77 | Ancient Tarnished Plate Gauntlets #24906 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 | [L78 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L78) done • SummonItem Templar's Gauntlets #25395 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 85 | Ancient Tarnished Greaves #24901 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 | [L86 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L86) done • SummonItem Templar's Leggings #25396 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 93 | Ancient Tarnished Plate Boots #24903 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L94 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Vylleam_Vyaeltor.lua#L94) done • SummonItem Templar's Boots #25397 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03406

**water** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/water.lua)

NPC candidates 113431

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/water.lua#L4) stalactite, stalagmite, drips • depop\_with\_timer |

## I03394

**Wenglawks Kkeak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua)

NPC candidates 113551

**Inputs** · hail / third client / want to go / trust / mercenary / looking / deliveries / first task / package / undertake

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L11) \[third client\] · delivery, client, third · greeting · variable |
| event\_say · 12 | e.message:findi("third client") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L13) \[want to go\] · dangerous, hardened, journey, survive, client · directions, question |
| event\_say · 14 | e.message:findi("want to go") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L15) \[trust\] · deliveries, probably, example, simpler, losing · standing, conflict, question |
| event\_say · 16 | e.message:findi("trust") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L17) Kellek, excellent, immortal, whatever, deliver, hunting · request · variable • SummonItem Voucher for Mechanical Net #25281 |
| event\_say · 19 | e.message:findi("mercenary") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L20) \[looking\] · looking, suppose, work · question |
| event\_say · 21 | e.message:findi("looking") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L22) \[deliveries\] · unfortunately, deliveries, delivery, clients, deliver · request |
| event\_say · 23 | e.message:findi("deliveries") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L24) deliveries, packages, clients, deliver, assist · request, question |
| event\_say · 25 | e.message:findi("first task") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L26) \[package\] · Iceclad, Ocean, Sojan, Supposedly, However, Coldain, Sonjan, acquire, clients, package, willing, pirate · request, question |
| event\_say · 27 | e.message:findi("package") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L28) Wonderful, Kellek, tools, note · request · variable • SummonItem Voucher for Toolset #25279 |
| event\_say · 30 | e.message:findi("undertake") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L31) Bekerak, Because, Kellek, transaction, acquired, hunting, kromrif, mistake · request, directions, standing • SummonItem Voucher for Spear #25280 |
| event\_trade · 37 | Giant Siren Scale Cloak #25110 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L38) Even, King, Tormax, fashionable, behold, liking, served, cloak · directions • AddEXP 2000 • SummonItem Wenglawks Manly Purse #17049 |
| event\_trade · 41 | Note to Wenglawks #29068 + platinum 100 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L42) information, requested, business, employer, care • SummonItem Dispelling device #29626 |
| event\_trade · 44 | Message to Wenglawks #28600 + platinum 200 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L45) information, requested, business, employer, care • SummonItem Message to Herald #28601 |
| event\_trade · 47 | Receipt #20474 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L48) \[undertake\] · available, customers, undertake, delivery, another · trade, question • AddEXP 1000 • SummonItem Engraved Bone Pauldrons #25062 |
| event\_trade · 51 | Giant Icewurm Talisman #25130 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L52) \[third client\] · reconsidered, acceptable, excellent, situation, delivery · question · variable • AddEXP 1500 • SummonItem Bracer of Midnight #25061 |
| event\_trade · 55 | Helssen's Voucher #1722 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Wenglawks_Kkeak.lua#L56) Anyway, Carry, mercenary, skeptical, expected, hearing, loyalty · gratitude • SummonItem Girdle of Reflection #1719 • SummonItem Noble's Seal #1723 • AddEXP 2000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03395

**Yeeldan Spiritcaller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua)

NPC candidates 113184

**Inputs** · hail / i am a shaman / armor / coif / breastplate / sleeves / bracer / gauntlets / leggings / boots

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L11) rumbling, speaks, tone • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L12) shaman, speak, seek, wish · directions, greeting, question |
| event\_say · 14 | e.message:findi("i am a shaman") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L15) protection, providing, elements, learned, travels |
| event\_say · 17 | e.message:findi("armor") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L18) breastplate, components, gauntlets, leggings, bracers · directions |
| event\_say · 20 | e.message:findi("coif") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L21) comprised, sapphires, tarnished, ancient, crushed |
| event\_say · 23 | e.message:findi("breastplate") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L24) breastplate, components, tarnished, retrieve, ancient · request |
| event\_say · 26 | e.message:findi("sleeves") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L27) Sleeves, Complete, tarnished, jaundice, ancient, receipt, simple |
| event\_say · 29 | e.message:findi("bracer") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L30) acquisition, tarnished, ancient, crushed, require |
| event\_say · 32 | e.message:findi("gauntlets") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L33) gauntlets, tarnished, complete, ancient, crushed |
| event\_say · 35 | e.message:findi("leggings") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L36) tarnished, leggings, ancient, chipped, provide · request, directions, question |
| event\_say · 38 | e.message:findi("boots") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L39) tarnished, emeralds, ancient, battles, crushed |
| event\_trade · 44 | Ancient Tarnished Chain Coif #24912 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 + Crushed Onyx Sapphire #25841 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L45) done • SummonItem Spirit Caller's Helm #25356 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 52 | Ancient Tarnished Chain Tunic #24907 + Black Marble #25805 + Black Marble #25805 + Black Marble #25805 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L53) done • SummonItem Spirit Caller's Breastplate #25357 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 60 | Ancient Tarnished Chain Sleeves #24909 + Jaundice Gem #25815 + Jaundice Gem #25815 + Jaundice Gem #25815 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L61) done • SummonItem Spirit Caller's Vambraces #25358 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 68 | Ancient Tarnished Chain Bracer #24911 + Crushed Opal #25836 + Crushed Opal #25836 + Crushed Opal #25836 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L69) done • SummonItem Spirit Caller's Bracer #25359 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 76 | Ancient Tarnished Chain Gauntlets #24913 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 + Crushed Lava Ruby #25840 | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L77) done • SummonItem Spirit Caller's Gauntlets #25360 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 84 | Ancient Tarnished Chain Leggings #24908 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 + Chipped Onyx Sapphire #25827 | [L85 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L85) done • SummonItem Spirit Caller's Greaves #25361 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · 92 | Ancient Tarnished Chain Boots #24910 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 + Crushed Flame Emerald #25838 | [L93 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yeeldan_Spiritcaller.lua#L93) done • SummonItem Spirit Caller's Boots #25362 • AddEXP 150000 • Faction King Tormax #429 20 • Faction Kromzek #448 20 • Faction Kromrif #419 20 • Faction Claws of Veeshan #430 -20 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03396

**Yetarr** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yetarr.lua)

NPC candidates 113134

**Inputs** · hail / dragons / coldain / kromrif / assassinate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yetarr.lua#L10) Rumors, Coldain, downfall, dragons, reached, times, both · variable |
| event\_say · 11 | e.message:findi("dragons") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yetarr.lua#L12) Kyenka, Coldain, regarding, capable, concern, dragons, greater · standing |
| event\_say · 13 | e.message:findi("coldain") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yetarr.lua#L14) Kromrif, Kael, Drakkel, Coldain, Kromzek, protected, actively, warriors, savages, menace · hunt, directions, standing |
| event\_say · 15 | e.message:findi("kromrif") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yetarr.lua#L16) Frost, Kael, Coldain, King, Tormax, Kromzek, Thurgadin, assassinate, mercenaries, strongest, actively, warriors · hunt, directions |
| event\_say · 17 | e.message:findi("assassinate") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yetarr.lua#L18) Dain, Within, Icewell, Dains, assassinate, compitent, advisors, huntsman, appears · request, gratitude, conflict |
| event\_trade · 23 | Head of the Huntsman #25122 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yetarr.lua#L24) Coldain, appreciated, causing, greatly, amoung, reward · request, gratitude, conflict • Faction Kromrif #419 20 • Faction Kromzek #448 20 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -30 • AddEXP 1750000 • SummonItem Coldain Skin Boots #25027 |
| event\_trade · 31 | Head of the Royal Scribe #25123 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Yetarr.lua#L32) Coldain, appreciated, causing, greatly, amoung, gloves · request, gratitude, conflict • Faction Kromrif #419 20 • Faction Kromzek #448 20 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -30 • AddEXP 1750000 • SummonItem Coldain Skin Gloves #25026 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03345

**Zlirron Windchill** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/%2523Zlirron_Windchill.lua)

Empty file. No dialogue inferred.

## I03397

**Zlirron Windchill** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kael/Zlirron_Windchill.lua)

NPC candidates 113471

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| walk · - | — | MoveTo p\[1\], p\[2\], p\[3\] |
| fail · - | — | signal sunuva · 113486, 3 • depop |
| event\_spawn · - | — | walk walk e, 1 |
| event\_waypoint\_depart · 28 | pause \> 0 | set\_timer "expire", pause\*1000 |
| event\_waypoint\_depart · 29 | leg \< #route | walk walk e, leg+1 |
| event\_waypoint\_depart · 30 | otherwise | fail fail |
| event\_timer · - | — | fail fail |
| event\_death\_complete · - | — | signal sunuva · 113486, 14 |

