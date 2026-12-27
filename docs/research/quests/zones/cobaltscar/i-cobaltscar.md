# Cobaltscar · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[an outcast siren](#i00905) · [Bloogy Shellcracker](#i00894) · [Blumblum Swigwater](#i00895) · [Bungre Crawcrusher](#i00896) · [Cedrick](#i00897) · [Chief Kalan](#i00898) · [Darting Shark](#i00899) · [Feeder Shark](#i00900) · [Gnashing Killer Shark](#i00901) · [High Priest Margle](#i00902) · [Qarrgy Scallopgobbler](#i00903) · [Yoppa Greenthumb](#i00904)

## I00905

**an outcast siren** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/an_outcast_siren.lua)

NPC candidates 117038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/an_outcast_siren.lua#L11) Leave, entrails, sharks, alone, beast, belly · standing |
| event\_trade · 16 | Mechanical Net #25107 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/an_outcast_siren.lua#L17) Wenglawks, slaughtered, protection, slaughter, complete, continue · request, directions • AddEXP 1000 • SummonItem Idol of Solusek Ro #25108 |
| event\_trade · 20 | Excellent Siren Scales #25109 + Excellent Siren Scales #25109 + Excellent Siren Scales #25109 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/an_outcast_siren.lua#L21) excellent, wonderful, perished, screams, hunter · directions, question • [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/an_outcast_siren.lua#L22) gigantic, scales, cloak, hands, siren • [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/an_outcast_siren.lua#L23) suffering, bringing, already, making, wanted · hunt, gratitude • SummonItem Giant Siren Scale Cloak #25110 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00894

**Bloogy Shellcracker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Bloogy_Shellcracker.lua)

NPC candidates 117050, 117065

**Inputs** · hail / ingredients

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Bloogy_Shellcracker.lua#L11) Bloogy, Shellcracker, ingredients, culinary, familiar, preparer, purchase · greeting |
| event\_say · 12 | e.message:findi("ingredients") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Bloogy_Shellcracker.lua#L13) ingredients, collectors, collected, saltwater, seadragon |
| event\_trade · 18 | Water Dragon Meat #22812 + Saltwater Seaweed #19113 + Saltwater Seaweed #19113 + Fish Eggs #16498 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Bloogy_Shellcracker.lua#L19) Prexus, inscribed, oceanlord, crafted, feasted, oceans · request · variable • SummonItem Othmir Prexus Totem #28514 • AddEXP 15000 • Faction Othmir #432 30 • Faction Ulthork #431 -60 |
| event\_trade · 24 | Sea Dragon Meat #22813 + Saltwater Seaweed #19113 + Saltwater Seaweed #19113 + Fish Eggs #16498 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Bloogy_Shellcracker.lua#L25) Prexus, inscribed, oceanlord, crafted, feasted, oceans · request · variable • SummonItem Othmir Prexus Totem #28514 • AddEXP 15000 • Faction Othmir #432 30 • Faction Ulthork #431 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00895

**Blumblum Swigwater** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Blumblum_Swigwater.lua)

NPC candidates 117049

**Inputs** · hail / problem / fair deal / carvings / rumors

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Blumblum_Swigwater.lua#L6) business, stranger, afraid, taking, urgent · directions, gratitude |
| event\_say · 7 | e.message:findi("problem") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Blumblum_Swigwater.lua#L8) \[fair deal\] · Othmir, information, appreciate, especially, depilated, ourselves · gratitude · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Blumblum_Swigwater.lua#L8) deal, fair |
| event\_say · 9 | e.message:findi("fair deal") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Blumblum_Swigwater.lua#L10) Othmir, Ulthork, Prexus, Turning, exceptional, disgusting, amusement, beautiful, carvings |
| event\_say · 11 | e.message:findi("carvings") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Blumblum_Swigwater.lua#L12) Ulthork, desperate, dispensed, recognize, unusually, carvings · request, hunt |
| event\_say · 13 | e.message:findi("rumors") and player:HasItem(62812) | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Blumblum_Swigwater.lua#L14) Obvious, hairless-one, foolishness, apologize, repeating, witnessed · request |
| event\_trade · 21 | ? #62821 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Blumblum_Swigwater.lua#L22) Wonderful, Othmir, information, unfortunate, creature, defeated, precious · request, gratitude • SummonItem ? #62820 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00896

**Bungre Crawcrusher** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Bungre_Crawcrusher.lua)

NPC candidates 117048

**Inputs** · hail / predators / lodizal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Bungre_Crawcrusher.lua#L11) territories, breathes, creature, certain, strange · conflict, question |
| event\_say · 12 | e.message:findi("predators") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Bungre_Crawcrusher.lua#L13) Snowfangs, Ulthork, Kelorek, Dar, Lodizal, kelorek'dar, surrounding, creatures, dangerous, deadliest |
| event\_say · 14 | e.message:findi("lodizal") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Bungre_Crawcrusher.lua#L15) Lodizal, Snowfang, Othmir, carnivorous, primarily, dwellers, thousand, coastal · trade |
| event\_trade · 20 | Section of Lodizal's Shell #22815 + gold 10000 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Bungre_Crawcrusher.lua#L21) Lodizal's, skillfully, inscribes, intricate, attaches, finished • SummonItem Lodizal Shell Shield #22816 • AddEXP 150000 • Faction Othmir #432 30 • Faction Ulthork #431 -60 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00897

**Cedrick** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Cedrick.lua)

Empty file. No dialogue inferred.

## I00898

**Chief Kalan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Chief_Kalan.lua)

NPC candidates 117051

**Inputs** · hail / aid the warriors / bulthar / ulthork

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Chief_Kalan.lua#L10) respectfully, nods • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Chief_Kalan.lua#L11) Siren, Bay, Othmir, nourishment, collectors, defending, shellfish, villages · greeting |
| event\_say · 12 | e.message:findi("aid the warriors") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Chief_Kalan.lua#L13) Bulthar, Ulthork, collectors, dedication, creatures, shellfish, territory |
| event\_say · 14 | e.message:findi("bulthar") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Chief_Kalan.lua#L15) Bulthar, intelligence, territorial, collectors, understand, instincts · hunt, gratitude |
| event\_say · 16 | e.message:findi("ulthork") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Chief_Kalan.lua#L17) Ulthork, Bulthar, occasionally, intelligent, territorial, prosperity, craftsman |
| event\_trade · 22 | Ulthork Tusks #24874 + Ulthork Tusks #24874 + Ulthork Tusks #24874 + Ulthork Tusks #24874 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Chief_Kalan.lua#L23) craftsman, pleased, strange, bundle, thanks · gratitude • Faction Othmir #432 30 • Faction Ulthork #431 -60 • SummonItem pool Black Sapphire #10036 \| Blue Diamond #22503 \| Crystallized Sulfur #16976 \| Diamond #10037 \| Fire Emerald #10033 \| Fire Emerald Ring #10049 \| Fire Opal #10031 \| Jacinth #10053 \| Ruby #10035 \| Ruby Crown #10051 \| Sapphire #10034 \| Sapphire Necklace #10050 \| Star Ruby #10032 \| Star Ruby Earring #10048 |
| event\_trade · 27 | Bulthar Trunk #30068 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Chief_Kalan.lua#L28) Bulthar, intelligent, creatures, wasteful, realize, sustain • Faction Othmir #432 30 • Faction Ulthork #431 -60 • SummonItem Runed Othmir Spear #22817 |
| event\_trade · 32 | Bulthar Trunk #30067 + Bulthar Trunk #30067 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Chief_Kalan.lua#L33) Bulthar, intelligent, creatures, wasteful, realize, sustain • Faction Othmir #432 30 • Faction Ulthork #431 -60 • SummonItem pool Black Sapphire #10036 \| Blue Diamond #22503 \| Crystallized Sulfur #16976 \| Diamond #10037 \| Fire Emerald #10033 \| Fire Emerald Ring #10049 \| Fire Opal #10031 \| Jacinth #10053 \| Ruby #10035 \| Ruby Crown #10051 \| Sapphire #10034 \| Sapphire Necklace #10050 \| Star Ruby #10032 \| Star Ruby Earring #10048 \| Emerald Ring |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00899

**Darting Shark** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Darting_Shark.lua)

Empty file. No dialogue inferred.

## I00900

**Feeder Shark** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Feeder_Shark.lua)

Empty file. No dialogue inferred.

## I00901

**Gnashing Killer Shark** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Gnashing_Killer_Shark.lua)

Empty file. No dialogue inferred.

## I00902

**High Priest Margle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/High_Priest_Margle.lua)

NPC candidates 117093

**Inputs** · hail \| mage\_epic\_water1 \| 1 / Water God \| mage\_epic\_water1 \| 1 / challenge \| mage\_epic\_water1 \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") and qglobals\["mage\_epic\_water1"\] == "1" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/High_Priest_Margle.lua#L7) \[Water God\] · High, Priest, Water, God, Tiknonmanin, communicating, village, charge, little · greeting · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/High_Priest_Margle.lua#L7) Water, God |
| event\_say · 8 | e.message:findi("Water God") and qglobals\["mage\_epic\_water1"\] == "1" | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/High_Priest_Margle.lua#L9) \[challenge\] · Tiknonmanin, especially, challenge, confident, reverence, protects · request, directions · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/High_Priest_Margle.lua#L9) challenge |
| event\_say · 10 | e.message:findi("challenge") and qglobals\["mage\_epic\_water1"\] == "1" | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/High_Priest_Margle.lua#L11) Tiknonmanin, burrowers, challenge, catching, supplies, running · request |
| event\_trade · 18 | qglobals\["mage\_epic\_water1"\] == "1" and Ice Burrower Meat #19022 + Ice Burrower Meat #19022 + Ice Burrower Meat #19022 + Ice Burrower Meat #19022 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/High_Priest_Margle.lua#L19) Tiknonmanin, challenge, awaits • spawn2 Tiknonmanin · 117094, 0, 0, 318, 741, -22, 180 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00903

**Qarrgy Scallopgobbler** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Qarrgy_Scallopgobbler.lua)

NPC candidates 117047, 117060

**Inputs** · hail / crustacean shell armor / burning process / other materials / emerald dragon scale / sea dragon scale

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Qarrgy_Scallopgobbler.lua#L10) crustacean, friendship, covered, extends, foreign • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Qarrgy_Scallopgobbler.lua#L11) apprentices, crustacean, available, craftsman, materials |
| event\_say · 12 | e.message:findi("crustacean shell armor") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Qarrgy_Scallopgobbler.lua#L13) burning, etching, process, shaping, awhile · standing |
| event\_say · 14 | e.message:findi("burning process") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Qarrgy_Scallopgobbler.lua#L15) Usually, barraccudas, barraccuda, burning, liquids, mixture · request |
| event\_say · 16 | e.message:findi("other materials") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Qarrgy_Scallopgobbler.lua#L17) opportunity, dragon, people, scales, armor · question |
| event\_say · 18 | e.message:findi("emerald dragon scale") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Qarrgy_Scallopgobbler.lua#L19) breastplate, dragonscale, unstained, emerald, ulthork |
| event\_say · 20 | e.message:findi("sea dragon scale") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Qarrgy_Scallopgobbler.lua#L21) Kelorek, Dar, kelorek'dar, unstained, necklace, ornately, crafted · hunt |
| event\_trade · 26 | Emerald Dragon Scales #22823 + Ulthork Tusks #24874 + Fine Plate Breastplate #21004 | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Qarrgy_Scallopgobbler.lua#L27) Emerald, Dragon, Scales, enthusiastically, skillfully, crafts, claps, hands · variable • SummonItem Emerald Dragonscale Tunic #11635 • Faction Othmir #432 30 • Faction Ulthork #431 -60 • AddEXP 10000 |
| event\_trade · 32 | Sea Dragon Scales #22814 + Ornately Runed Shell Necklace #28515 + Fine Plate Bracer #21009 | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Qarrgy_Scallopgobbler.lua#L33) Sea, Dragon, Scales, enthusiastically, skillfully, bracer, crafts, claps · variable • SummonItem Sea Dragonscale Bracer #11589 • Faction Othmir #432 30 • Faction Ulthork #431 -60 • AddEXP 10000 |
| event\_trade · 38 | Barracuda Liver #30059 + Barracuda Liver #30059 | [L39 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Qarrgy_Scallopgobbler.lua#L39) enthusiastically, reward, claps, hands · gratitude • SummonItem Bladder of Acidic Ooze #30060 • Faction Othmir #432 30 • Faction Ulthork #431 -60 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00904

**Yoppa Greenthumb** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Yoppa_Greenthumb.lua)

NPC candidates 117088

**Inputs** · elder spirit sent me \| shaman\_epic \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("elder spirit sent me") and qglobals\["shaman\_epic"\] == "1" | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cobaltscar/Yoppa_Greenthumb.lua#L6) Huh, Poor, breathin', probably, friends, waiting, better · conflict, question • spawn2 Gnashing\_Killer\_Shark · 117091, 0, 0, 1048, 353, -39, 256 • spawn2 Darting\_Shark · 117089, 0, 0, 1038, 353, -39, 256 • spawn2 Feeder\_Shark · 117090, 0, 0, 1058, 353, -39, 256 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

