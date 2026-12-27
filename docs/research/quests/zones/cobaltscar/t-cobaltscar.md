# Cobaltscar · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a shellfish collector](#t00500) · [an Othmir Pup](#t00501) · [an Othmir Shaman](#t00502) · [an Othmir Warrior](#t00503) · [an outcast siren](#t00504) · [Bloogy Shellcracker](#t00495) · [Blumblum Swigwater](#t00496) · [Bungre Crawcrusher](#t00497) · [Chief Kalan](#t00498) · [Qarrgy Scallopgobbler](#t00499)

## T00500

**a shellfish collector** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/a_shellfish_collector.lua)

NPC candidates 117061

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/a_shellfish_collector.lua#L3) Excuse, collecting, shellfish, tonight's, prepared, properly |

## T00501

**an Othmir Pup** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/an_Othmir_Pup.lua)

NPC candidates 117042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/an_Othmir_Pup.lua#L3) Kel, Kelo, Kelorek, Dar, kelorek'dar, dangerous, ourselves, warriors, bulthar |

## T00502

**an Othmir Shaman** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/an_Othmir_Shaman.lua)

NPC candidates 117067

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/an_Othmir_Shaman.lua#L3) Prexus, Othmir, Ocean, Lord, continually, blessings, bestowed, devotion, harvest · request |

## T00503

**an Othmir Warrior** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/an_Othmir_Warrior.lua)

NPC candidates 117033

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/an_Othmir_Warrior.lua#L3) converse, exchange, chowder, strange, welcome · greeting |

## T00504

**an outcast siren** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/an_outcast_siren.lua)

NPC candidates 117002

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/an_outcast_siren.lua#L3) Leave, entrails, sharks, alone, beast, belly · standing |
| event\_trade · 10 | Mechanical Net #25107 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/an_outcast_siren.lua#L11) Wenglawks, slaughtered, protection, excellent, slaughter, complete · request • QuestReward Idol of Solusek Ro #25108 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 13 | Idol of Solusek Ro #25108 + Excellent Siren Scales #25109 + Excellent Siren Scales #25109 + Excellent Siren Scales #25109 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/an_outcast_siren.lua#L14) excellent, suffering, wonderful, bringing, gigantic · hunt, directions, gratitude, question • QuestReward Giant Siren Scale Cloak #25110 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00495

**Bloogy Shellcracker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bloogy_Shellcracker.lua)

NPC candidates 117065

**Inputs** · hail / ingredients \| dish

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bloogy_Shellcracker.lua#L3) Bloogy, Shellcracker, ingredients, culinary, familiar, preparer, purchase · greeting |
| event\_say · 4 | e.message:findi("ingredients") or e.message:findi("dish") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bloogy_Shellcracker.lua#L5) ingredients, collectors, collected, saltwater, seadragon |
| event\_trade · 12 | Water Dragon Meat #22812 + Saltwater Seaweed #19113 + Fish Eggs #16498 + Fish Eggs #16498 or Sea Dragon Meat #22813 + Saltwater Seaweed #19113 + Fish Eggs #16498 + Fish Eggs #16498 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bloogy_Shellcracker.lua#L13) Prexus, inscribed, oceanlord, crafted, feasted, oceans · request · variable • Faction Othmir #432 5 • Faction Ulthork #431 -1 • QuestReward Othmir Prexus Totem #28514 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00496

**Blumblum Swigwater** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Blumblum_Swigwater.lua)

NPC candidates 117064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Blumblum_Swigwater.lua#L3) business, stranger, afraid, taking, urgent · directions, gratitude |

## T00497

**Bungre Crawcrusher** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bungre_Crawcrusher.lua)

NPC candidates 117048

**Inputs** · hail / elf \| iksar \| dwarf \| troll \| erudite \| ogre \| barbarian \| vah \| halfling / human \| gnome / predators / lodizal / kelorek

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bungre_Crawcrusher.lua#L5) territories, breathes, creature, certain, strange · conflict, question |
| event\_say · 6 | e.message:findi("elf") or e.message:findi("iksar") or e.message:findi("dwarf") or e.message:findi("troll") or e.message:findi("erudite") or e.message:findi("ogre") or e.message:findi("barbarian") or e.message:findi("vah") or e.message:findi("halfling") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bungre_Crawcrusher.lua#L7) predators, beaches, welcome, attack, choose · greeting, conflict |
| event\_say · 8 | e.message:findi("human") or e.message:findi("gnome") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bungre_Crawcrusher.lua#L9) Othmir, abandoned, defending, predators, traveling, beaches · greeting, conflict |
| event\_say · 10 | e.message:findi("predators") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bungre_Crawcrusher.lua#L11) Snowfangs, Ulthork, Kelorek, Dar, Lodizal, kelorek'dar, surrounding, creatures, dangerous, deadliest |
| event\_say · 12 | e.message:findi("lodizal") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bungre_Crawcrusher.lua#L13) Lodizal, Snowfang, Othmir, carnivorous, primarily, dwellers, thousand, coastal · trade |
| event\_say · 14 | e.message:findi("kelorek") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bungre_Crawcrusher.lua#L15) Kelorek, Dar, kelorek'dar, creature, between, massive, preying |
| event\_trade · 22 | Section of Lodizal's Shell #22815 + platinum 1000 | [L23 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bungre_Crawcrusher.lua#L23) Lodizal's, skillfully, inscribes, intricate, attaches, finished • Faction Othmir #432 5 • Faction Ulthork #431 -1 • QuestReward Lodizal Shell Shield #22816 · XP 150000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 29 | returned | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Bungre_Crawcrusher.lua#L30) Sorry, stranger, barter |

## T00498

**Chief Kalan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Chief_Kalan.lua)

NPC candidates 117051

**Inputs** · hail / aid the warriors / bulthar / ulthork

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Chief_Kalan.lua#L3) Siren, Bay, Othmir, respectfully, nourishment, collectors, defending, shellfish · greeting |
| event\_say · 4 | e.message:findi("aid the warriors") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Chief_Kalan.lua#L5) Bulthar, Ulthork, collectors, dedication, creatures, shellfish, territory |
| event\_say · 6 | e.message:findi("bulthar") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Chief_Kalan.lua#L7) Bulthar, intelligence, territorial, collectors, understand, instincts · hunt, gratitude |
| event\_say · 8 | e.message:findi("ulthork") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Chief_Kalan.lua#L9) Ulthork, Bulthar, occasionally, intelligent, territorial, prosperity, craftsman |
| event\_trade · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Chief_Kalan.lua#L15) Ulthork, barter, pairs, tusks, four, less |
| event\_trade · 17 | Ulthork Tusks #24874 + Ulthork Tusks #24874 + Ulthork Tusks #24874 + Ulthork Tusks #24874 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Chief_Kalan.lua#L18) craftsman, pleased, strange, bundle, thanks · gratitude • Faction Othmir #432 10 • Faction Ulthork #431 -1 • QuestReward pool Black Sapphire #10036 \| Blue Diamond #22503 \| Crystallized Sulfur #16976 \| Diamond #10037 \| Fire Emerald #10033 \| Fire Emerald Ring #10049 \| Fire Opal #10031 \| Jacinth #10053 \| Ruby #10035 \| Ruby Crown #10051 \| Sapphire #10034 \| Sapphire Necklace #10050 \| Star Ruby #10032 \| Star Ruby Earring #10048 · XP 1000 · coi |
| event\_trade · 22 | Bulthar Trunk #30068 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Chief_Kalan.lua#L23) Bulthar, occupied, leader, waters, dead, herd • Faction Othmir #432 5 • Faction Ulthork #431 -1 • QuestReward Runed Othmir Spear #22817 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Bulthar Trunk #30067 + Bulthar Trunk #30067 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Chief_Kalan.lua#L28) Bulthar, intelligent, creatures, wasteful, realize, sustain • Faction Othmir #432 2 • Faction Ulthork #431 -1 • QuestReward pool Black Sapphire #10036 \| Blue Diamond #22503 \| Crystallized Sulfur #16976 \| Diamond #10037 \| Fire Emerald #10033 \| Fire Emerald Ring #10049 \| Fire Opal #10031 \| Jacinth #10053 \| Ruby #10035 \| Ruby Crown #10051 \| Sapphire #10034 \| Sapphire Necklace #10050 \| Star Ruby #10032 \| Star Ruby Earring #10048 · XP 1000 · coi |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00499

**Qarrgy Scallopgobbler** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Qarrgy_Scallopgobbler.lua)

NPC candidates 117060

**Inputs** · hail / crustacean shell armor / burning process / other material / emerald dragon scale / sea dragon scale

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Qarrgy_Scallopgobbler.lua#L3) apprentices, crustacean, friendship, available, craftsman |
| event\_say · 4 | e.message:findi("crustacean shell armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Qarrgy_Scallopgobbler.lua#L5) burning, etching, process, shaping, awhile · standing |
| event\_say · 6 | e.message:findi("burning process") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Qarrgy_Scallopgobbler.lua#L7) Usually, barraccudas, barraccuda, burning, liquids, mixture · request |
| event\_say · 8 | e.message:findi("other material") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Qarrgy_Scallopgobbler.lua#L9) opportunity, dragon, people, scales, armor · question |
| event\_say · 10 | e.message:findi("emerald dragon scale") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Qarrgy_Scallopgobbler.lua#L11) breastplate, dragonscale, unstained, emerald, ulthork |
| event\_say · 12 | e.message:findi("sea dragon scale") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Qarrgy_Scallopgobbler.lua#L13) Kelorek, Dar, kelorek'dar, unstained, necklace, ornately, crafted · hunt |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Qarrgy_Scallopgobbler.lua#L19) sufficient, strange, barter, sorry |
| event\_trade · 21 | Barracuda Liver #30059 + Barracuda Liver #30059 | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Qarrgy_Scallopgobbler.lua#L22) Eventually, Excellent, Its, protective, separates, squeezes, bladder, burning · gratitude • QuestReward Bladder of Acidic Ooze #30060 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Emerald Dragon Scales #22823 + Ulthork Tusks #24874 + Fine Plate Breastplate #21004 | [L25 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Qarrgy_Scallopgobbler.lua#L25) Emerald, Dragon, Scales, enthusiastically, skillfully, crafts, claps, hands · variable • Faction Othmir #432 5 • Faction Ulthork #431 -1 • QuestReward Emerald Dragonscale Tunic #11635 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Sea Dragon Scales #22814 + Ornately Runed Shell Necklace #28515 + Fine Plate Bracer #21009 | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cobaltscar/Qarrgy_Scallopgobbler.lua#L30) Sea, Dragon, Scales, enthusiastically, skillfully, bracer, crafts, claps · variable • Faction Othmir #432 5 • Faction Ulthork #431 -1 • QuestReward Sea Dragonscale Bracer #11589 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

