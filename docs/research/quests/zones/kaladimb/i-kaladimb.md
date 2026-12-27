# North Kaladim · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Aanina Rockfinder](#i03435) · [Bndainy Everhot](#i03436) · [Brenthalion Aleslammer](#i03437) · [Bumle Reminjar](#i03438) · [Cleaner VII](#i03439) · [Crovsar Dirkbringer](#i03440) · [Datur Nightseer](#i03441) · [Diggins](#i03442) · [Dravel Axethrasher](#i03443) · [Dunony Chestire](#i03444) · [Exterminator Vin](#i03445) · [Founy Jestands](#i03446) · [Giant Rat](#i03447) · [Goriba Thurgorson](#i03448) · [Guard Dalthur](#i03449) · [Guard Doradek](#i03450) · [Gunlok Jure](#i03451) · [Haldorak Foamymugs](#i03452) · [Halthar Mowestone](#i03453) · [Harnoff Splitrock](#i03454) · [Infected Rat](#i03455) · [Jark](#i03456) · [Jeet](#i03457) · [Kinlo Strongarm](#i03458) · [Marsha Stonepenner](#i03459) · [Mater](#i03460) · [Murlond Everhot](#i03461) · [Myre](#i03462) · [Nella Stonebraids](#i03463) · [Nultal Malfoot](#i03464) · [Priestess Ghalea](#i03465) · [Tortuk Everhot](#i03466) · [Trantor Everhot](#i03467) · [Usbak the Old](#i03468)

## I03435

**Aanina Rockfinder** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Aanina_Rockfinder.lua)

NPC candidates 67043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Note of Credit #20879 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Aanina_Rockfinder.lua#L8) Ganelorn, girlfriend, certainly, fellow, busy, gift • SummonItem Gift #20880 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03436

**Bndainy Everhot** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Bndainy_Everhot.lua)

NPC candidates 67045

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Bndainy_Everhot.lua#L6) Everhot, Forge, Care, blacksmiths, skilled, welcome, supply, weapon · greeting, question |

## I03437

**Brenthalion Aleslammer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua)

NPC candidates 67004

**Inputs** · hail / training / paladin / ready to begin / armguards / boots / bracer / breastplate / final task / valuable trophies / gauntlets / greaves / helm

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L9) \[training\] · Brenthalion, Aleslammer, Holy, Defender, Brell, King, Kazon, Aye, appointed, paladins, training, explore, resided · variable |
| event\_say · 10 | e.message:findi("training") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L11) \[paladin\] · Kaladim, Paladin, Brell, enlightenment, developed, exercises, recommend, fighting · variable |
| event\_say · 12 | e.message:findi("paladin") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L13) \[ready to begin\] · First, Magical, Mail, Assembly, Kit, Underfoot, Defenders, Platemail, collecting, different, potential, material, collect · request |
| event\_say · 14 | e.message:findi("ready to begin") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L15) \[Helm / Bracer / Armguards / Boots / Greaves / Gauntlets / Breastplate\] · Excellent, Magical, Mail, Assembly, Kit, Underfoot, Defenders, Platemail, Helm, Bracer, Armguards, Boots, Greaves, Gauntlets · request · variable • SummonItem Magical Mail Assembly Kit #17249 |
| event\_say · 17 | e.message:findi("armguards") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L18) 2, Bricks, Crude, Bronze, Scarab, Legs, 1, Spiderling, Silk, Underfoot, Defenders, Armguards, assembly, material • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 20 | e.message:findi("boots") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L21) 3, Bricks, Crude, Bronze, 1, Aqua, Goblin, Foot, 2, Ogre, Jawbones, Underfoot, Defenders, Boots • SummonItem Crude Boot Mold #19634 |
| event\_say · 23 | e.message:findi("bracer") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L24) 1, Brick, Crude, Bronze, Warbeads, Shattered, Gypsy, Wine, Underfoot, Defenders, Bracer, assembly, material, runnyeye • SummonItem Crude Bracer Mold #19632 |
| event\_say · 26 | e.message:findi("breastplate") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L27) \[final task\] · 5, Bricks, Crude, Bronze, 1, Scarab, Carapace, Golden, Bandit, Tooth, Pristine, Forest, Drakeling, Scale · request • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 29 | e.message:findi("final task") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L30) \[valuable trophies\] · collection, occupied, trophies, valuable, collect · request · variable |
| event\_say · 31 | e.message:findi("valuable trophies") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L32) 3, 1, Enraged, Goblin, Beads, Green, Head, Aqua, Brell, Aye, signifigant, defenders, trophies, collect · request, gratitude, standing |
| event\_say · 33 | e.message:findi("gauntlets") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L34) 3, Bricks, Crude, Bronze, 1, Margyls, Tongue, Insignia, Greenblood, 2, Rock, Spiderling, Legs, Underfoot • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 36 | e.message:findi("greaves") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L37) 4, Bricks, Crude, Bronze, 1, Basilisk, Tongue, Orc, Skull, Scarab, Eye, Underfoot, Defenders, Greaves • SummonItem Crude Greaves Mold #19636 |
| event\_say · 39 | e.message:findi("helm") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L40) 2, Bricks, Crude, Bronze, 1, Aviak, Eye, Goblin, Skull, Ration, Underfoot, Defenders, Helm, assembly • SummonItem Crude Helm Mold #19631 |
| event\_trade · 47 | Enraged Goblin Beads #2396 + Green Goblin Head #28065 + Aqua Goblin Head #28066 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Brenthalion_Aleslammer.lua#L48) collected, needs, live, text • SummonItem Underfoot Defenders Claymore #26077 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03438

**Bumle Reminjar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Bumle_Reminjar.lua)

NPC candidates 67026

**Inputs** · hail / birdmen / destroy the krag chicks / elders

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Bumle_Reminjar.lua#L7) \[birdmen\] · Cathedral, Underfoot, Butcherblock, Kaladim, increased, paladins, welcomes, birdmen, dangers · directions, greeting · variable |
| event\_say · 8 | e.message:findi("birdmen") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Bumle_Reminjar.lua#L9) \[destroy the krag chicks\] · desecrated, instructed, creatures, paladins, birdmen · hunt |
| event\_say · 10 | e.message:findi("destroy the krag chicks") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Bumle_Reminjar.lua#L11) returning, continue, return, reward, talons · request, gratitude |
| event\_say · 12 | e.message:findi("elders") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Bumle_Reminjar.lua#L13) fully-grown, creatures, yourself, birdmen, aviaks · request, gratitude, standing · variable |
| event\_trade · 19 | Aviak Chick Talon #12157 + Aviak Chick Talon #12157 + Aviak Chick Talon #12157 + Aviak Chick Talon #12157 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Bumle_Reminjar.lua#L20) Aviak, Chick, Talons, thanks, done · gratitude · variable • Faction Clerics of Underfoot #227 20 • Faction Kazon Stormhammer #274 20 • Faction Miners Guild 249 #293 20 • AddEXP 5000 • SummonItem pool Small Patchwork Tunic #2116 \| Small Patchwork Cloak #2118 \| Small Patchwork Sleeves #2120 \| Small Patchwork Pants #2123 \| Small Patchwork Boots #2124 |
| event\_trade · 27 | Aviak Talon #12158 + Aviak Talon #12158 + Aviak Talon #12158 + Aviak Talon #12158 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Bumle_Reminjar.lua#L28) brave, truly · variable • Faction Clerics of Underfoot #227 40 • Faction Kazon Stormhammer #274 40 • Faction Miners Guild 249 #293 40 • AddEXP 80000 • GiveCash 0, 4, 5, 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03439

**Cleaner VII** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Cleaner_VII.lua)

NPC candidates 67088

See the source for control flow or shared behavior.

## I03440

**Crovsar Dirkbringer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua)

NPC candidates 67003

**Inputs** · hail / rogue / training / materials / boots / bracers / coifs / gauntlets / legplates / sleeves / tunics / assignment / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L9) \[rogue\] · Gud, Crovsar, Dirkbringer, Anyone, Aye, Kaladim, different, operation, telling, miners, mining · variable |
| event\_say · 10 | e.message:findi("rogue") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L11) \[training\] · Gilborn, exercises, recruits, training, explain, pockets · question |
| event\_say · 12 | e.message:findi("training") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L13) \[materials\] · Aye, Dis, Apprentice, Miners, Chainmail, collectin, developed, exercises, materials, necessary · request, question |
| event\_say · 14 | e.message:findi("materials") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L15) \[Coifs / Bracers / Sleeves / Boots / Legplates / Gauntlets / Tunics\] · Kaladim, First, Dusty, Mail, Assembly, Kit, Apprentice, Miners, Coifs, Bracers, Sleeves, Boots, Legplates, Gauntlets · request • SummonItem Dusty Mail Assembly Kit #17247 |
| event\_say · 17 | e.message:findi("boots") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L18) 3, Bricks, Crude, Bronze, 1, Cracked, Giant, Scarab, Carapace, 2, Runny, Eye, Warbeads, Snake • SummonItem Crude Boot Mold #19634 |
| event\_say · 20 | e.message:findi("bracers") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L21) 1, Bricks, Crude, Bronze, Orc, Scoutsmans, Wrist, Pouch, Towering, Brute, War, Helm, Bandage, Apprentice • SummonItem Crude Bracer Mold #19632 |
| event\_say · 23 | e.message:findi("coifs") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L24) 2, Bricks, Crude, Bronze, 1, Skunk, Scent, Gland, Snake, Scale, Mead, Apprentice, Miners, Coif • SummonItem Crude Helm Mold #19631 |
| event\_say · 26 | e.message:findi("gauntlets") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L27) 3, Bricks, Crude, Bronze, 1, Barmas, Tongue, Aqua, Goblin, Headdress, Parts, Dwarven, Bandit, Coinpurse • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 29 | e.message:findi("legplates") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L30) 4, Bricks, Crude, Bronze, 1, Symbol, Hatred, Aqua, Goblin, Tongue, Severed, Greenblood, Finger, Apprentice • SummonItem Crude Greaves Mold #19636 |
| event\_say · 32 | e.message:findi("sleeves") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L33) 2, Bricks, Crude, Bronze, Giant, Bat, Fur, 1, Spider, Legs, Scarab, Egg, Sack, Apprentice • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 35 | e.message:findi("tunics") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L36) \[assignment\] · 5, Bricks, Crude, Bronze, 1, Enraged, Goblin, Beads, Pristine, Forest, Drakeling, Scale, Golden, Bandit · standing • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 38 | e.message:findi("assignment") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L39) \[collect\] · Whatta, distributing, assignment, exercises, collect, yerself · request, question · variable |
| event\_say · 40 | e.message:findi("collect") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L41) Das, 1, Aqua, Goblin, Backbone, 2, Pristine, Skunk, Claws, trouble, indeed, reward, surely, hear · directions, gratitude |
| event\_trade · 47 | Aqua Goblin Backbone #28067 + Pristine Skunk Claws #28068 + Pristine Skunk Claws #28068 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Crovsar_Dirkbringer.lua#L48) minin, pick · gratitude · variable • SummonItem Sharpened Mining Pick #26078 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03441

**Datur Nightseer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Datur_Nightseer.lua)

NPC candidates 67029

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Datur_Nightseer.lua#L7) Church, Underfoot, Kaladim, Speak, Brell, allegiance, paladins, defense, priests, welcome · directions, greeting |
| event\_trade · 13 | Folded Parchment #18768 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Datur_Nightseer.lua#L14) Paladins, Underfoot, Datur, Duke, Below, Brell, Serilis, welcome, guild, teach, tunic, word · greeting • SummonItem Dusty Tunic\* #13514 • Faction Clerics of Underfoot #227 100 • Faction Kazon Stormhammer #274 100 • Faction Miners Guild 249 #293 75 |
| event\_trade · 20 | Chalice Case #12279 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Datur_Nightseer.lua#L21) Praise, Brell, Cape, Underfoot, Wear, brotherhood, paladins, returned, yourself, chalice · gratitude, greeting • SummonItem Cape of Underfoot #12281 • Faction Clerics of Underfoot #227 15 • Faction Kazon Stormhammer #274 15 • Faction Miners Guild 249 #293 11 • AddEXP 250 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03442

**Diggins** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Diggins.lua)

NPC candidates 67017

**Inputs** · hail / member of 628 / guild tasks / earn a parrying pick / great favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| not\_trusted · 15 | player:GetFaction(NPC) \<= 5 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Diggins.lua#L16) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| not\_trusted · 17 | otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Diggins.lua#L18) You'd, trusted, dagger, finds, leave, mines · standing |
| faction\_reward · - | — | Faction Miners Guild 628 #322 10 |
| faction\_reward · - | — | Faction Circle of Unseen Hands #223 -10 |
| faction\_reward · - | — | Faction Butcherblock Bandits #379 -10 |
| faction\_reward · - | — | Faction Deeppockets #241 10 |
| faction\_reward · - | — | Faction Ebon Mask #244 -10 |
| faction\_reward · - | — | AddEXP 5000 |
| event\_say · 32>33 | e.message:findi("hail") → allowed\_in\_mines(e) | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Diggins.lua#L34) \[member of 628\] · Either, 628, treating, member, ain't, can't, guide · question |
| event\_say · 32>35 | e.message:findi("hail") → otherwise | not\_trusted not\_trusted e |
| event\_say · 38>39 | e.message:findi("member of 628") → trusted\_miner(e) | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Diggins.lua#L40) \[guild tasks\] · Mining, Guild, 628, members, assign, tasks, duty, it's |
| event\_say · 38>41 | e.message:findi("member of 628") → otherwise | not\_trusted not\_trusted e |
| event\_say · 44>45 | e.message:findi("guild tasks") → trusted\_miner(e) | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Diggins.lua#L46) Kaladim, 628, Runnyeye, surrounding, interested, necklaces, sometimes, territory · request, hunt, trade |
| event\_say · 44>47 | e.message:findi("guild tasks") → otherwise | not\_trusted not\_trusted e |
| event\_say · 50>51 | e.message:findi("earn a parrying pick") → trusted\_miner(e) | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Diggins.lua#L52) \[great favor\] · Consider, parrying, speaking, attacks, favor, guild · question |
| event\_say · 50>53 | e.message:findi("earn a parrying pick") → otherwise | not\_trusted not\_trusted e |
| event\_say · 56>57 | e.message:findi("great favor") → trusted\_miner(e) | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Diggins.lua#L58) Mater, Dunfire, Butcherblock, Crytil, Rondo, Keldyn, Barma, exterminate, parrying, bandits, dwarven, members · request |
| event\_say · 56>59 | e.message:findi("great favor") → otherwise | not\_trusted not\_trusted e |
| event\_trade · 67 | Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 + Runnyeye Warbeads #13931 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Diggins.lua#L68) \[earn a parrying pick\] · Maybe, continue, parrying, promised, reward, happy · gratitude • faction\_reward faction\_reward e • GiveCash 0, 2, 0, 0 • SummonItem pool Rusty Dagger #7007 \| Rusty Rapier #7008 \| Rusty Spear #7009 \| Rusty Shortened Spear #7010 |
| event\_trade · 72 | Crytil's Tongue #12170 + Keldyn's Tongue #12172 + Barma's Tongue #12174 + Rondo's Tongue #12178 |  |
| event\_trade · 72>73 | Crytil's Tongue #12170 + Keldyn's Tongue #12172 + Barma's Tongue #12174 + Rondo's Tongue #12178 → trusted\_miner(e) | [L74 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Diggins.lua#L74) \[ready to earn Mining Pick 628\] · Excellent, Parrying, Pick, 628, Mater, Mining, service, accept, asset, guild, quite • faction\_reward faction\_reward e • SummonItem Parrying Pick 628 #12166 |
| event\_trade · 72>77 | Crytil's Tongue #12170 + Keldyn's Tongue #12172 + Barma's Tongue #12174 + Rondo's Tongue #12178 → otherwise | not\_trusted not\_trusted e • SummonItem Crytil's Tongue #12170 • SummonItem Keldyn's Tongue #12172 • SummonItem Barma's Tongue #12174 • SummonItem Rondo's Tongue #12178 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03443

**Dravel Axethrasher** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Dravel_Axethrasher.lua)

NPC candidates 67087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Blood-Smeared Note #36000 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Dravel_Axethrasher.lua#L10) Tis, joining, member, rushes, vermin, thing · request, hunt • SummonItem Tattered Miner's Tunic\* #36006 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03444

**Dunony Chestire** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Dunony_Chestire.lua)

Empty file. No dialogue inferred.

## I03445

**Exterminator Vin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Exterminator_Vin.lua)

NPC candidates 67006

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Exterminator_Vin.lua#L7) Vin, Exterminator, Hunt, plaguing, whiskers, rodents, small, busy · request, hunt, greeting, trade |
| event\_trade · 13 | Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Exterminator_Vin.lua#L14) Nice, extermination, consider, returned, yourself, career • Faction Storm Guard #312 5 • Faction Kazon Stormhammer #274 5 • Faction Miners Guild 249 #293 5 • Faction Merchants of Kaladim #290 5 • Faction Craknek Warriors #232 -5 • GiveCash 1, 1, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_combat · 26 | e.joined | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Exterminator_Vin.lua#L27) Say, prayers |
| event\_slay · - | — | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Exterminator_Vin.lua#L32) Another, Mining, Guild, 628, opponent, unworthy, cross · standing |

## I03446

**Founy Jestands** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Founy_Jestands.lua)

NPC candidates 67000

**Inputs** · hail / note / pickpocket

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Founy_Jestands.lua#L10) guildmaster · greeting • [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Founy_Jestands.lua#L11) \[pickpocket\] · Kaladim, light-fingered, guildmaster, confidence, pickpocket, attention |
| event\_say · 12 | e.message:findi("note") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Founy_Jestands.lua#L13) fingers, pouch, belt • [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Founy_Jestands.lua#L14) Don't, talking, leave, crew, mean · standing |
| event\_say · 15 | e.message:findi("pickpocket") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Founy_Jestands.lua#L16) distraction, parchment, fingers, stained, across · directions • SummonItem Stained Parchment Top #28010 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03447

**Giant Rat** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Giant_Rat.lua)

NPC candidates 67002, 67094, 67093

See the source for control flow or shared behavior.

## I03448

**Goriba Thurgorson** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Goriba_Thurgorson.lua)

Empty file. No dialogue inferred.

## I03449

**Guard Dalthur** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Guard_Dalthur.lua)

NPC candidates 67038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Guard_Dalthur.lua#L8) Time · conflict · variable |

## I03450

**Guard Doradek** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Guard_Doradek.lua)

NPC candidates 67074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Guard_Doradek.lua#L8) Time · conflict · variable |

## I03451

**Gunlok Jure** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Gunlok_Jure.lua)

NPC candidates 67028

**Inputs** · hail / courage / remains of cromil

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Gunlok_Jure.lua#L7) \[courage to battle the undead\] · Bow, Clerics, Underfoot, Kaladim, greatness, courage, paladin, battle, defend · directions, greeting · variable |
| event\_say · 8 | e.message:findi("courage") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Gunlok_Jure.lua#L9) Butcherblocks, skeletons, greatest, dwarven, battle, defend · request, gratitude |
| event\_say · 10>11 | e.message:findi("remains of cromil") → player:GetFaction(NPC) \<= 4 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Gunlok_Jure.lua#L12) Cromil, Plains, Karana, Antonica, Rumor, Nothing, continent, paladins, returned, skeleton, ventured · request, gratitude |
| event\_say · 10>13 | e.message:findi("remains of cromil") → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Gunlok_Jure.lua#L14) Clerics, Underfoot, Master, Gunlok, Jure, directed, against, crusade, towards, assist |
| event\_trade · 21 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Gunlok_Jure.lua#L22) \[remains of Cromil\] · Cromil, raising, remains, respect, assist, behind · request, gratitude • SummonItem pool Small Tattered Skullcap #2113 \| Small Tattered Mask #2114 \| Small Tattered Gorget #2115 \| Small Patchwork Tunic #2116 \| Small Tattered Shoulderpads #2117 \| Small Patchwork Cloak #2118 \| Small Tattered Belt #2119 \| Small Patchwork Sleeves #2120 \| Small Tattered Wristbands #2121 \| Small Tattered Gloves #2122 \| Small • GiveCash 6, 15, 0, 0 • Faction Clerics of Underfoot #227 10 • Faction Kazon Stormhammer #274 10 • Faction Miners Guild 249 #293 7 • AddEXP 250 |
| event\_trade · 30 | player:GetFaction(NPC) \<= 4 and Dwarf Bones #13332 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Gunlok_Jure.lua#L31) brother, friend, thanks, peace, serve · request, gratitude • Faction Clerics of Underfoot #227 25 • Faction Kazon Stormhammer #274 25 • Faction Miners Guild 249 #293 25 • AddEXP 10000 • GiveCash 0, 0, 2, 0 • SummonItem Spell: Spook the Dead #15209 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03452

**Haldorak Foamymugs** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua)

NPC candidates 67005

**Inputs** · hail / tests / cleric / recipes / armguards / boots / bracer / breastplate / gauntlets / greaves / helm / help / items

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L9) \[tests\] · Haldorak, Foamymugs, High, Priest, Clerics, Brell, Dwarf, Norrath, dangerous, recruits, undergo, charge, friend · directions, greeting |
| event\_say · 10 | e.message:findi("tests") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L11) \[cleric\] · Brells, Dis, Brell, Aye, exercises, exercise, properly, created, special · variable |
| event\_say · 12 | e.message:findi("cleric") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L13) \[recipes\] · Assembly, Kit, Brell, Mountains, Butcherblock, Kaladim, collected, different, materials, material, anytime |
| event\_say · 14 | e.message:findi("recipes") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L15) \[Helm / Bracer / Armguards / Boots / Greaves / Gauntlets / Breastplate\] · Brell, Brells, Blessed, Platemail, Helm, Bracer, Armguards, Boots, Greaves, Gauntlets, Breastplate, necessary, crafting, material · variable • SummonItem Holy Assembly Kit #17253 |
| event\_say · 17 | e.message:findi("armguards") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L18) 2, Bricks, Crude, Bronze, 1, Spiderling, Silk, Scarab, Leg, Elven, Wine, Brells, Blessed, Armguards • SummonItem Crude Vambrace Mold #19635 |
| event\_say · 20 | e.message:findi("boots") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L21) 3, Bricks, Crude, Bronze, 1, Basilisk, Tongue, Bat, Wing, Bottle, Milk, Brells, Blessed, Boots • SummonItem Crude Boot Mold #19634 |
| event\_say · 23 | e.message:findi("bracer") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L24) 1, Bricks, Crude, Bronze, 2, Snake, Fangs, Bone, Chip, Cask, Brells, Blessed, Bracer, assembly • SummonItem Crude Bracer Mold #19632 |
| event\_say · 26 | e.message:findi("breastplate") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L27) \[help\] · 5, Bricks, Crude, Bronze, 1, Glynns, Tongue, Dwarven, Bandit, Coinpurse, Pristine, Forest, Drakeling, Scale · question • SummonItem Crude Breastplate Mold #19637 |
| event\_say · 29 | e.message:findi("gauntlets") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L30) 3, Bricks, Crude, Bronze, 1, Krag, Chick, Beak, Rock, Spiderling, Legs, 2, Bat, Wings • SummonItem Crude Gauntlets Mold #19633 |
| event\_say · 32 | e.message:findi("greaves") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L33) 4, Bricks, Crude, Bronze, 2, Snake, Scales, 1, Gundls, Tongue, Raw, Bamboo, Brells, Blessed • SummonItem Crude Greaves Mold #19636 |
| event\_say · 35 | e.message:findi("helm") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L36) 2, Bricks, Crude, Bronze, 1, Snake, Egg, Bat, Fur, Bottle, Brells, Blessed, Helm, assembly • SummonItem Crude Helm Mold #19631 |
| event\_say · 38 | e.message:findi("help") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L39) \[items\] · Aye, overwhelming, surrounding, assistance, important, bandits · request, question |
| event\_say · 40 | e.message:findi("items") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L41) Aye, 2, Green, Goblin, Blood, Aqua, interested, alchemist, genetics, powerful, resident · request, gratitude, conflict |
| event\_trade · 47 | Aqua Goblin Blood Vial #28062 + Aqua Goblin Blood Vial #28062 + Green Goblin Blood Vial #28061 + Green Goblin Blood Vial #28061 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Haldorak_Foamymugs.lua#L48) reward, done · gratitude · variable • SummonItem Blessed Brellium Warhammer #26075 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03453

**Halthar Mowestone** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua)

NPC candidates 67091

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Halthar_Mowestone.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03454

**Harnoff Splitrock** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Harnoff_Splitrock.lua)

NPC candidates 67057

**Inputs** · hail / run an errand

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Harnoff_Splitrock.lua#L10) \[run an errand\] · Greetins, Dwarf, troublesome, quality, errand, finest, friend · question |
| event\_say · 11 | e.message:findi("run an errand") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Harnoff_Splitrock.lua#L12) Small, Bricks, Unrefined, Ore, Large, either, return, crate, hopin, you'd · request, trade • SummonItem Empty Ore Crate #17814 |
| ore\_reward · - | — | AddEXP exp |
| ore\_reward · - | — | GiveCash 0, 0, 0, platinum |
| ore\_reward · - | — | Faction Kazon Stormhammer #274 5 |
| ore\_reward · - | — | Faction Merchants of Kaladim #290 5 |
| ore\_reward · - | — | Faction Miners Guild 628 #322 -5 |
| ore\_reward · - | — | Faction Miners Guild 249 #293 5 |
| ore\_reward · - | — | Faction Storm Guard #312 5 |
| event\_trade · 29 | Small Shipment of High Quality Ore #10952 | ore\_reward ore\_reward e, 2000, 8 |
| event\_trade · 31 | Large Shipment of High Quality Ore #10953 | ore\_reward ore\_reward e, 3500, 14 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03455

**Infected Rat** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Infected_Rat.lua)

NPC candidates 67092

See the source for control flow or shared behavior.

## I03456

**Jark** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jark.lua)

NPC candidates 67056

**Inputs** · hail / something \| some / dinner

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jark.lua#L8) Har, There's, clacking, strikes, echoes, sound, cave |
| event\_say · 9 | e.message:findi("something") or e.message:lower() == "some" | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jark.lua#L10) Huh, Ain't, Speakin, appreciate, supposed, already, nothing, dinner · request, gratitude, trade, question |
| event\_say · 11 | e.message:findi("dinner") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jark.lua#L12) Har, Nella, She's, Jark, everythin', somewhere, prolly, she'll, temple · directions • spawn2 Nella\_Stonebraids · 67090, 0, 0, 178.5, 708.9, 3.4, 388.4 |
| event\_trade · 19 | Cold Plate of Beef and Bread #29007 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jark.lua#L20) Har, While, Lookie, Besides, kindness, eatin', showed, struck, clear · question · variable • SummonItem Pure Crystal #29006 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03457

**Jeet** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua)

NPC candidates 67018

**Inputs** · hail / member of miner's guild 628 / volunteer to exterminate the rats / run to the gnome city / collect the gnome profit / cleaner

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| faction\_reward · - | — | Faction Miners Guild 628 #322 10 |
| faction\_reward · - | — | Faction Circle of Unseen Hands #223 -10 |
| faction\_reward · - | — | Faction Butcherblock Bandits #379 -10 |
| faction\_reward · - | — | Faction Deeppockets #241 10 |
| faction\_reward · - | — | Faction Ebon Mask #244 -10 |
| faction\_reward · - | — | AddEXP 5000 |
| summon\_gnome\_take\_reward · - | — | SummonItem pool Bloodstone #10019 \| Copper Amulet #10010 \| Copper Band #10004 \| Golden Ear Stud #10320 \| Lapis Lazuli #10016 \| Malachite #10015 \| Silver Earring #10006 \| Silver Stud #10005 |
| event\_say · 20 | e.message:findi("hail") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua#L21) \[member of Miner's Guild 628\] · Miner's, Guild, 628, business, member, moving, ain't, means · question |
| event\_say · 22 | e.message:findi("member of miner's guild 628") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua#L23) \[volunteer to exterminate the rats\] · exterminate, fingernails, infesting, volunteer, mining · request |
| event\_say · 24 | e.message:findi("volunteer to exterminate the rats") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua#L25) \[cleaner\] · 628, infernal, cleaner, payment, someone, miners · request |
| event\_say · 26 | e.message:findi("run to the gnome city") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua#L27) \[collect the gnome profit\] · Kaladim, Presently, organization, non-profit, elsewhere, thieving, collect · request |
| event\_say · 28 | e.message:findi("collect the gnome profit") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua#L29) Don't, Anon, 628, responds, scrubber, ak'anon, called, moving · request, directions • SummonItem Scrubber Key #12164 |
| event\_say · 31 | e.message:findi("cleaner") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua#L32) Darn, Kaladim, Rat, Miner's, Guild, 628, authorized, clockwork, paladins, blasted, cleaner · request, question |
| event\_trade · 39 | pfaction \> 5 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua#L40) Miner's, Guild, 628, member, moving, ain't, means, you'd |
| event\_trade · 41 | Giant Rat Pelt #13054 + Giant Rat Pelt #13054 + Giant Rat Pelt #13054 + Giant Rat Pelt #13054 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua#L42) \[run to the gnome city\] · managed, someone, gnome, smash, city • faction\_reward faction\_reward e • SummonItem pool Small Tattered Belt #2119 \| Small Tattered Gloves #2122 \| Small Tattered Mask #2114 \| Small Tattered Skullcap #2113 \| Small Tattered Wristbands #2121 |
| event\_trade · 45 | Scrap Metal #13282 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua#L46) Mining, Cap, 628, Hold, provides, purposes, produce, sucking, didn't • faction\_reward faction\_reward e • SummonItem Miners Cap 628 #12165 |
| event\_trade · 49 | Gnome Take #12167 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua#L50) expensive, heisting, supposed, blasted, garbage • faction\_reward faction\_reward e • summon\_gnome\_take\_reward summon\_gnome\_take\_reward e |
| event\_trade · 53 | Gnome Take #12162 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua#L54) fantastic, wrinkly, gnomes, little, miner • faction\_reward faction\_reward e • summon\_gnome\_take\_reward summon\_gnome\_take\_reward e |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Jeet.lua#L62) Mater, working |

## I03458

**Kinlo Strongarm** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Kinlo_Strongarm.lua)

NPC candidates 67030

**Inputs** · mud / do it for me / ancient / few tales / hammers / erudite necromancer / erudite enchanter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("mud") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Kinlo_Strongarm.lua#L8) Arrr, Lots, Mostly, Course, womenfolk, somethin, trinkets, lowerin, squishy · question |
| event\_say · 9 | e.message:findi("do it for me") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Kinlo_Strongarm.lua#L10) Arrr, Shaddap, Mebbe, Har, Colored, Something, somethin, crackin, lowerin, meself, plenty · request |
| event\_say · 11 | e.message:findi("ancient") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Kinlo_Strongarm.lua#L12) Last, ancients, ancient, anyone, smiths, ain't |
| event\_say · 13 | e.message:findi("few tales") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Kinlo_Strongarm.lua#L14) There's, necromancer, retribution, punishment, ancients, somethin |
| event\_say · 15 | e.message:findi("hammers") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Kinlo_Strongarm.lua#L16) Aye, Erudite, Sad, necromancer, enchanter, merchants, hammers, better |
| event\_say · 17 | e.message:findi("erudite necromancer") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Kinlo_Strongarm.lua#L18) Everythin, Aye, Erudites, Odus, shortbeard, already, suppose, island, knowin |
| event\_say · 19 | e.message:findi("erudite enchanter") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Kinlo_Strongarm.lua#L20) Everything, Aye, Erudites, Odus, shortbeard, already, knowing, plagued, suppose |
| event\_trade · 26 | Jade Reaver #5664 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Kinlo_Strongarm.lua#L27) Arrrrr, Ooooo, Arrrrrr, Yah, Brell, Har, ceremonies, themselves, enchantin, relievin, already • SummonItem Enchanted Clay #20455 |
| event\_trade · 29 | Soulbound Hammer #20478 | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Kinlo_Strongarm.lua#L30) craftsmanship, respectfully, ancients', admiring, examines · directions, question • SummonItem Soulbound Hammer #20478 |
| event\_trade · 32 | Hammer of the Ancients #20485 | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Kinlo_Strongarm.lua#L33) Kinlo, shattering, slamming, against, another, appears • SummonItem Small bit of Mithril Ore #20482 • spawn2 Usbak\_the\_Old · 67089, 0, 0, -189.5, 346.8, 1.8, 69 |
| event\_trade · 36 | Small bit of Mithril Ore #20482 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Kinlo_Strongarm.lua#L37) Erm, ancient, suppose, friend, pretty, worked • SummonItem Refined Mithril Blade #20483 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03459

**Marsha Stonepenner** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Marsha_Stonepenner.lua)

NPC candidates 67058

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Marsha_Stonepenner.lua#L6) Mining, Journal, dwarven, feast, eyes, news · greeting · variable |

## I03460

**Mater** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Mater.lua)

NPC candidates 67019

**Inputs** · hail / ready to earn \| mining pick 628 \| miners pick 628 / boog mudtoe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| not\_trusted · 11 | player:GetFaction(NPC) \<= 5 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Mater.lua#L12) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| not\_trusted · 13 | otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Mater.lua#L14) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 19>20 | e.message:findi("hail") → player:GetFaction(NPC) \<= 7 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Mater.lua#L21) Kaladim, welcome, mines · greeting |
| event\_say · 19>22 | e.message:findi("hail") → otherwise | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Mater.lua#L23) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 25>26 | e.message:findi("ready to earn") and (e.message:findi("mining pick 628") or e.message:findi("miners pick 628")) → trusted\_miner(e) | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Mater.lua#L27) \[Boog Mudtoe\] · Mining, Pick, 628, Boog, Mudtoe, 300, Don't, pieces, return, unless, heard, ready · request, trade, question |
| event\_say · 25>28 | e.message:findi("ready to earn") and (e.message:findi("mining pick 628") or e.message:findi("miners pick 628")) → otherwise | not\_trusted not\_trusted e |
| event\_say · 31>32 | e.message:findi("boog mudtoe") → trusted\_miner(e) | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Mater.lua#L33) Boog, Mudtoe, Stormguard, Unfortunately, Butcherblock, Mudtoe's, whereabouts, remaining, valuable, assault, believe |
| event\_say · 31>34 | e.message:findi("boog mudtoe") → otherwise | not\_trusted not\_trusted e |
| event\_trade · 42 | Ogre Head #13316 + gold 300 |  |
| event\_trade · 42>43 | Ogre Head #13316 + gold 300 → trusted\_miner(e) | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Mater.lua#L44) promised, didn't, done, pick · gratitude • Faction Miners Guild 628 #322 10 • Faction Circle of Unseen Hands #223 -10 • Faction Butcherblock Bandits #379 -10 • Faction Deeppockets #241 10 • Faction Ebon Mask #244 -10 • AddEXP 5000 • SummonItem Mining Pick 628 #12161 |
| event\_trade · 42>52 | Ogre Head #13316 + gold 300 → otherwise | not\_trusted not\_trusted e • SummonItem Ogre Head #13316 • GiveCash 0, 0, 300, 0 |
| event\_trade · 57 | Small, Folded Note #18767 | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Mater.lua#L58) Mater, Work, Cross, yourself, welcome, buried, little, outfit · directions, gratitude, greeting, conflict • SummonItem Ruined Miner's Tunic\* #13516 • AddEXP 100 • Faction Miners Guild 628 #322 100 • Faction Circle of Unseen Hands #223 -5 • Faction Butcherblock Bandits #379 -5 • Faction Deeppockets #241 5 • Faction Ebon Mask #244 -15 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03461

**Murlond Everhot** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Murlond_Everhot.lua)

NPC candidates 67079

**Inputs** · hail / brellium weapons / imbued weapons

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Murlond_Everhot.lua#L6) \[brellium weapons\] · Murlond, strongest, brellium, crafter, weapons, friend · greeting |
| event\_say · 7 | e.message:findi("brellium weapons") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Murlond_Everhot.lua#L8) \[imbued weapons\] · Brellium, Kaladim, Stormguard, Underfoot, convince, crafting, clerics, earthen, lookin' |
| event\_say · 9 | e.message:findi("imbued weapons") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Murlond_Everhot.lua#L10) Imbued, Brell, brellium, creation, standard, crafted, fashion |

## I03462

**Myre** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Myre.lua)

NPC candidates 67016

**Inputs** · Hail / bozinite pestle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Myre.lua#L6) chitchat, tavern, dear, gear, talk · directions |
| event\_say · 7 | e.message:findi("bozinite pestle") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Myre.lua#L8) Collective, clockwork, bozinite, cleaner, picking, bridge |

## I03463

**Nella Stonebraids** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Nella_Stonebraids.lua)

NPC candidates 67090

**Inputs** · hail / jark \| dinner

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Nella_Stonebraids.lua#L8) direction, glances, returns |
| event\_say · 9 | e.message:findi("jark") or e.message:findi("dinner") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Nella_Stonebraids.lua#L10) Ach, Brell, Usually, husband's, children, floatin', haven't, sendin' · request • SummonItem Cold Plate of Beef and Bread #29007 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03464

**Nultal Malfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Nultal_Malfoot.lua)

NPC candidates 67023

**Inputs** · hail / need healing / return skunk glands

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Nultal_Malfoot.lua#L8) \[need healing / return skunk glands\] · Underfoot, healing, welcome, glands, return, power · request, greeting, question |
| event\_say · 9 | e.message:findi("need healing") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Nultal_Malfoot.lua#L10) Underfoot, Three, attempt, tribute, wounds, coins, power · trade |
| event\_say · 11 | e.message:findi("return skunk glands") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Nultal_Malfoot.lua#L12) cathedral, clerics, scribes, cleric, glands · request, gratitude |
| event\_trade · 18 | gold 3 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Nultal_Malfoot.lua#L19) rejuvenated, body, soul • CastSpell 17, player.ID |
| event\_trade · 21 | Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 |  |
| event\_trade · 21>22 | Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 → player:GetFaction(NPC) \>= 5 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Nultal_Malfoot.lua#L23) Clerics, Underfoot, cathedral, standing, stronger, among, offer • SummonItem Skunk Scent Gland #14030 · 4 |
| event\_trade · 21>25 | Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 → otherwise | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Nultal_Malfoot.lua#L26) Underfoot, cathedral, problem, cleric, scroll, useful · request, directions, gratitude, standing • SummonItem pool Spell: Cure Poison #15203 \| Spell: Divine Aura #15207 \| Spell: Fear #15229 \| Spell: Flash of Light #15201 \| Spell: Furor #15560 \| Spell: Gate #15036 \| Spell: Holy Armor #15011 \| Spell: Lull #15208 \| Spell: Stun #15216 • Faction Clerics of Underfoot #227 5 • Faction Kazon Stormhammer #274 5 • Faction Miners Guild 249 #293 5 • AddEXP 2000 • GiveCash 0, 5, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03465

**Priestess Ghalea** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Priestess_Ghalea.lua)

NPC candidates 67024

**Inputs** · hail / soil of underfoot / candle of bravery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 50, x + 50, y - 50, y + 50 |
| event\_enter · 13 | player:HasItem(18765) | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Priestess_Ghalea.lua#L14) High, Priestess, Ghalea, Underfoot, Cathedral, Read, Brell, enthusiasm, inventory, training, genuine, welcome · request, greeting |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Priestess_Ghalea.lua#L20) \[Soil of Underfoot\] · Church, Underfoot, Brell, Serilis, Soil, endeavors, greatness, welcome, future, guide · greeting |
| event\_say · 21>23 | e.message:findi("soil of underfoot") → fac \>= 5 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Priestess_Ghalea.lua#L24) Clerics, Underfoot, Master, Gunlok, Jure, directed, against, crusade, towards, assist |
| event\_say · 21>25 | e.message:findi("soil of underfoot") → otherwise | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Priestess_Ghalea.lua#L26) Underfoot, portions, obtain, return, fairy, pouch · request, standing |
| event\_say · 28 | e.message:findi("candle of bravery") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Priestess_Ghalea.lua#L29) \[soil of Underfoot\] · Candle, Bravery, Kaladim, Halas, Antonica, Underfoot, Dok, candlestick, ceremonies, continent, venture, village · directions |
| event\_trade · 35 | Dirt Covered Letter #18765 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Priestess_Ghalea.lua#L36) Underfoot, Cathedral, High, Priestess, Ghalea, Brell, helping, started, welcome, spread, guild · greeting • SummonItem Dusty Tunic\* #13514 • AddEXP 100 • Faction Clerics of Underfoot #227 100 • Faction Kazon Stormhammer #274 100 • Faction Miners Guild 249 #293 75 |
| event\_trade · 43 | player:GetFaction(NPC) \< 5 and Fairy Dust #12106 + Fairy Dust #12106 + Fairy Dust #12106 + Fairy Dust #12106 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Priestess_Ghalea.lua#L44) Brell, Underfoot, divinity, saturate, friend, mighty, noble • SummonItem Soil of Underfoot #12282 • Faction Clerics of Underfoot #227 2 • Faction Kazon Stormhammer #274 2 • Faction Miners Guild 249 #293 2 • AddEXP 500 • GiveCash 0, 0, 4, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03466

**Tortuk Everhot** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Tortuk_Everhot.lua)

NPC candidates 67047, 67080

**Inputs** · hail / dwarven plate

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Tortuk_Everhot.lua#L6) \[brellium ore / battle shields / dwarven plate\] · Everhot, Forges, Home, Kaladim, experienced, brellium, dwarven, shields, welcome · greeting |
| event\_say · 7 | e.message:findi("dwarven plate") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Tortuk_Everhot.lua#L8) Stormguard, Visors, Helms, Breastplates, Brell, successfully, appropriate, interested, gauntlets, pauldrons · directions, question |

## I03467

**Trantor Everhot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Trantor_Everhot.lua)

NPC candidates 67033

**Inputs** · hail / dwarven wire / tumpy tonics

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reward\_spool · - | — | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Trantor_Everhot.lua#L11) promised, spool, spot · gratitude |
| reward\_spool · - | — | SummonItem Dwarven Wire #12111 |
| reward\_spool · - | — | AddEXP 1000 |
| reward\_spool · - | — | Faction Storm Guard #312 5 |
| reward\_spool · - | — | Faction Kazon Stormhammer #274 5 |
| reward\_spool · - | — | Faction Miners Guild 249 #293 5 |
| reward\_spool · - | — | Faction Merchants of Kaladim #290 5 |
| reward\_spool · - | — | Faction Craknek Warriors #232 -5 |
| reward\_spool · - | — | delete\_global "trantor\_tumpy\_tonics" |
| event\_say · 23 | e.message:findi("hail") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Trantor_Everhot.lua#L24) \[dwarven wire\] · Irontoe's, Tumpy, Tonics, blueprints, calculate, formulae, between, dwarven · directions |
| event\_say · 25 | e.message:findi("dwarven wire") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Trantor_Everhot.lua#L26) \[Tumpy Tonics\] · Interested, Tumpy, Tonics, perfected, strength, dwarven, letting, problem · question |
| event\_say · 27 | e.message:findi("tumpy tonics") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Trantor_Everhot.lua#L28) Aaah, Tumpy, Tonics, Irontoe, Brigade, Since, Kaladim, Irontoe's, Faydwer, disbanded, created, decided, unknown, finest |
| event\_trade · 34 | Tumpy Tonic #12114 + Tumpy Tonic #12114 | reward\_spool reward\_spool e |
| event\_trade · 36 | Tumpy Tonic #12114 |  |
| event\_trade · 36>37 | Tumpy Tonic #12114 → has\_one\_tonic(e) | reward\_spool reward\_spool e |
| event\_trade · 36>39 | Tumpy Tonic #12114 → otherwise | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Trantor_Everhot.lua#L40) question • set\_global "trantor\_tumpy\_tonics", "1", 5, "H1" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03468

**Usbak the Old** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Usbak_the_Old.lua)

NPC candidates 67089

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Usbak_the_Old.lua#L8) Took, Orc, Else, shoulders, somethin, ancient, smithin, hammer |
| event\_trade · 14 | Ancient Longsword #20477 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kaladimb/Usbak_the_Old.lua#L15) Hah, Ain't, Debt, Kinlo, couldn't, admires, ancient, another, knowin' · standing • SummonItem Refined Ancient Sword #20481 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

