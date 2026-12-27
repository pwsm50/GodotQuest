# North Kaladim · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Aanina Rockfinder](#t02048) · [Bndainy Everhot](#t02049) · [Brenthalion Aleslammer](#t02050) · [Bumle Reminjar](#t02051) · [Cleaner VII](#t02052) · [Crovsar Dirkbringer](#t02053) · [Datur Nightseer](#t02054) · [Diggins](#t02055) · [Donnel Ratsbome](#t02056) · [Dunony Chestire](#t02057) · [Founy Jestands](#t02058) · [Giant Rat](#t02059) · [Guard Ainamar](#t02060) · [Guard Dalammer](#t02061) · [Guard Dalthur](#t02062) · [Guard Doradek](#t02063) · [Guard Jure](#t02064) · [Guard Kaldolar](#t02065) · [Guard Kanuf](#t02066) · [Gunlok Jure](#t02067) · [Haldorak Foamymugs](#t02068) · [Harnoff Splitrock](#t02069) · [Infected Rat](#t02070) · [Jark](#t02071) · [Jeet](#t02072) · [Kinlo Strongarm](#t02073) · [Marsha Stonepenner](#t02074) · [Mater](#t02075) · [Murlond Everhot](#t02076) · [Myre](#t02077) · [Nella Stonebraids](#t02078) · [Nultal Malfoot](#t02079) · [Priestess Ghalea](#t02080) · [Ragunk Everhot](#t02081) · [Tortuk Everhot](#t02082) · [Trantor Everhot](#t02083) · [Usbak the Old](#t02084)

## T02048

**Aanina Rockfinder** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Aanina_Rockfinder.lua)

NPC candidates 67043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | A note of credit #20879 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Aanina_Rockfinder.lua#L4) Ganelorn, girlfriend, certainly, fellow, busy, gift • QuestReward A Gift #20880 |

## T02049

**Bndainy Everhot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bndainy_Everhot.lua)

NPC candidates 67045

**Inputs** · hail / wares

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bndainy_Everhot.lua#L3) Everhot, Forge, Care, blacksmiths, skilled, welcome, supply, weapon · greeting, question |
| event\_say · 4 | e.message:findi("wares") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bndainy_Everhot.lua#L5) Simply, Weapons, necessary, pole-arms, smithing, pommels, require |

## T02050

**Brenthalion Aleslammer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua)

NPC candidates 67004

**Inputs** · hail / training / paladin / ready / armguards / boots / bracer / breastplate / task / valuable trophies / gauntlets / greaves / helm

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L3) \[training\] · Brenthalion, Aleslammer, Holy, Defender, Brell, King, Kazon, Aye, appointed, paladins, training, explore, resided · variable |
| event\_say · 4 | e.message:findi("training") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L5) \[paladin\] · Kaladim, Paladin, Brell, enlightenment, developed, exercises, recommend, fighting · variable |
| event\_say · 6 | e.message:findi("paladin") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L7) \[ready to begin\] · First, Magical, Mail, Assembly, Kit, Underfoot, Defenders, Platemail, collecting, different, potential, material, collect · request |
| event\_say · 8 | e.message:findi("ready") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L9) \[Helm / Bracer / Armguards / Boots / Greaves / Gauntlets / Breastplate\] · Excellent, Magical, Mail, Assembly, Kit, Underfoot, Defenders, Platemail, Helm, Bracer, Armguards, Boots, Greaves, Gauntlets · request · variable • SummonCursorItem Magical Mail Assembly Kit #17249 |
| event\_say · 11 | e.message:findi("armguards") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L12) 2, Bricks, Crude, Bronze, Scarab, Legs, 1, Spiderling, Silk, Underfoot, Defenders, Armguards, assembly, material • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 14 | e.message:findi("boots") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L15) 3, Bricks, Crude, Bronze, 1, Aqua, Goblin, Foot, 2, Ogre, Jawbones, Underfoot, Defenders, Boots • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 17 | e.message:findi("bracer") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L18) 1, Brick, Crude, Bronze, Warbeads, Shattered, Gypsy, Wine, Underfoot, Defenders, Bracer, assembly, material, runnyeye • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 20 | e.message:findi("breastplate") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L21) \[final task\] · 5, Bricks, Crude, Bronze, 1, Scarab, Carapace, Golden, Bandit, Tooth, Pristine, Forest, Drakeling, Scale · request • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 23 | e.message:findi("task") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L24) \[valuable trophies\] · collection, occupied, trophies, valuable, collect · request · variable |
| event\_say · 25 | e.message:findi("valuable trophies") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L26) 3, 1, Enraged, Goblin, Beads, Green, Head, Aqua, Brell, Aye, signifigant, defenders, trophies, collect · request, gratitude, standing |
| event\_say · 27 | e.message:findi("gauntlets") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L28) 3, Bricks, Crude, Bronze, 1, Margyls, Tongue, Insignia, Greenblood, 2, Rock, Spiderling, Legs, Underfoot • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 30 | e.message:findi("greaves") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L31) 4, Bricks, Crude, Bronze, 1, Basilisk, Tongue, Orc, Skull, Scarab, Eye, Underfoot, Defenders, Greaves • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 33 | e.message:findi("helm") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L34) 2, Bricks, Crude, Bronze, 1, Aviak, Eye, Goblin, Skull, Ration, Underfoot, Defenders, Helm, assembly • SummonCursorItem Crude Helm Mold #19631 |
| event\_trade · 41 | Enraged Goblin Beads #2396 + Green Goblin Head #28065 + Aqua Goblin Head #28066 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Brenthalion_Aleslammer.lua#L42) Dese, Gud, collecting, addition, prepared, promised, wherever · variable • Faction Clerics of Underfoot #227 20 • Faction Kazon Stormhammer #274 20 • Faction Miners Guild 249 #293 15 • QuestReward Underfoot Defenders Claymore #26077 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02051

**Bumle Reminjar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua)

NPC candidates 67026

**Inputs** · hail / birdmen / chicks / elders

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua#L3) \[birdmen\] · Cathedral, Underfoot, Butcherblock, Kaladim, increased, paladins, welcomes, birdmen, dangers · directions, greeting · variable |
| event\_say · 4 | e.message:findi("birdmen") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua#L5) \[destroy the krag chicks\] · desecrated, instructed, creatures, paladins, birdmen · hunt |
| event\_say · 6>7 | e.message:findi("chicks") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua#L8) returning, continue, return, reward, talons · request, gratitude |
| event\_say · 6>9 | e.message:findi("chicks") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua#L10) Clerics, Underfoot, Master, Gunlok, Jure, directed, against, crusade, towards, assist |
| event\_say · 6>11 | e.message:findi("chicks") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua#L12) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_say · 14>15 | e.message:findi("elders") → player:GetFactionValue(NPC) \>= 500 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua#L16) cathedral, strongest, paladins, ordered, ranking · request, hunt, gratitude |
| event\_say · 14>17 | e.message:findi("elders") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua#L18) Clerics, Underfoot, Master, Gunlok, Jure, directed, against, crusade, towards, assist |
| event\_say · 14>19 | e.message:findi("elders") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua#L20) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua#L27) reward, talons, aviak, chick, four · gratitude |
| event\_trade · - | — | [L28 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua#L28) return, reward, talons, aviak, four · request, gratitude |
| event\_trade · 30 | player:GetFactionValue(NPC) \>= 100 and Aviak Chick Talon #12157 + Aviak Chick Talon #12157 + Aviak Chick Talon #12157 + Aviak Chick Talon #12157 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua#L31) \[elders\] · journals, recorded, elders, extent, powers · gratitude, conflict • Faction Clerics of Underfoot #227 5 • Faction Kazon Stormhammer #274 5 • Faction Miners Guild 249 #293 3 • QuestReward pool Small Tattered Skullcap #2113 \| Small Tattered Mask #2114 \| Small Tattered Gorget #2115 \| Small Patchwork Tunic #2116 \| Small Tattered Shoulderpads #2117 \| Small Patchwork Cloak #2118 \| Small Tattered Belt #2119 \| Small Patchwork Sleeves #2120 \| Small Tattered Wristbands #2121 \| Small Tattered Gloves #2122 \| Small |
| event\_trade · 37 | player:GetFactionValue(NPC) \>= 500 and Aviak Talon #12158 + Aviak Talon #12158 + Aviak Talon #12158 + Aviak Talon #12158 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Bumle_Reminjar.lua#L38) Fine, Kaladim, King, Kazon, defense, deeds, known, work · request, greeting • Faction Clerics of Underfoot #227 10 • Faction Kazon Stormhammer #274 10 • Faction Miners Guild 249 #293 7 • QuestReward pool Small Tattered Skullcap #2113 \| Small Tattered Mask #2114 \| Small Tattered Gorget #2115 \| Small Patchwork Tunic #2116 \| Small Tattered Shoulderpads #2117 \| Small Patchwork Cloak #2118 \| Small Tattered Belt #2119 \| Small Patchwork Sleeves #2120 \| Small Tattered Wristbands #2121 \| Small Tattered Gloves #2122 \| Small |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02052

**Cleaner VII** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Cleaner_VII.lua)

NPC candidates 67088

See the source for control flow or shared behavior.

## T02053

**Crovsar Dirkbringer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua)

NPC candidates 67003

**Inputs** · hail / rogue / training / materials / boots / bracers / coifs / gauntlets / legplates / sleeves / tunics / assignment / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L3) \[rogue\] · Gud, Crovsar, Dirkbringer, Anyone, Aye, Kaladim, different, operation, telling, miners, mining · variable |
| event\_say · 4 | e.message:findi("rogue") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L5) \[training\] · Gilborn, exercises, recruits, training, explain, pockets · question |
| event\_say · 6 | e.message:findi("training") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L7) \[materials\] · Aye, Dis, Apprentice, Miners, Chainmail, collectin, developed, exercises, materials, necessary · request, question |
| event\_say · 8 | e.message:findi("materials") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L9) \[Coifs / Bracers / Sleeves / Boots / Legplates / Gauntlets / Tunics\] · Kaladim, First, Dusty, Mail, Assembly, Kit, Apprentice, Miners, Coifs, Bracers, Sleeves, Boots, Legplates, Gauntlets · request • SummonCursorItem Dusty Mail Assembly Kit #17247 |
| event\_say · 12 | e.message:findi("boots") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L13) 3, Bricks, Crude, Bronze, 1, Cracked, Giant, Scarab, Carapace, 2, Runny, Eye, Warbeads, Snake • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 16 | e.message:findi("bracers") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L17) 1, Bricks, Crude, Bronze, Orc, Scoutsmans, Wrist, Pouch, Towering, Brute, War, Helm, Bandage, Apprentice • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 20 | e.message:findi("coifs") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L21) 2, Bricks, Crude, Bronze, 1, Skunk, Scent, Gland, Snake, Scale, Mead, Apprentice, Miners, Coif • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 24 | e.message:findi("gauntlets") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L25) 3, Bricks, Crude, Bronze, 1, Barmas, Tongue, Aqua, Goblin, Headdress, Parts, Dwarven, Bandit, Coinpurse • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 28 | e.message:findi("legplates") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L29) 4, Bricks, Crude, Bronze, 1, Symbol, Hatred, Aqua, Goblin, Tongue, Severed, Greenblood, Finger, Apprentice • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 32 | e.message:findi("sleeves") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L33) 2, Bricks, Crude, Bronze, Giant, Bat, Fur, 1, Spider, Legs, Scarab, Egg, Sack, Apprentice • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 36 | e.message:findi("tunics") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L37) \[assignment\] · 5, Bricks, Crude, Bronze, 1, Enraged, Goblin, Beads, Pristine, Forest, Drakeling, Scale, Golden, Bandit · standing • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 40 | e.message:findi("assignment") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L41) \[collect\] · Whatta, distributing, assignment, exercises, collect, yerself · request, question · variable |
| event\_say · 42 | e.message:findi("collect") | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L43) Das, 1, Aqua, Goblin, Backbone, 2, Pristine, Skunk, Claws, trouble, indeed, reward, surely, hear · directions, gratitude |
| event\_trade · 49 | Aqua Goblin Backbone #28067 + Pristine Skunk Claws #28068 + Pristine Skunk Claws #28068 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Crovsar_Dirkbringer.lua#L50) minin, pick · gratitude · variable • QuestReward Sharpened Mining Pick #26078 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02054

**Datur Nightseer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Datur_Nightseer.lua)

NPC candidates 67029

**Inputs** · hail / honored member

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Datur_Nightseer.lua#L3) Church, Underfoot, Kaladim, Speak, Brell, allegiance, paladins, defense, priests, welcome · directions, greeting |
| event\_say · 4>5 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 50 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Datur_Nightseer.lua#L6) righteousness, shines, within, light |
| event\_say · 4>7 | e.message:findi("honored member") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Datur_Nightseer.lua#L8) Clerics, Underfoot, Master, Gunlok, Jure, directed, against, crusade, towards, assist |
| event\_say · 4>9 | e.message:findi("honored member") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Datur_Nightseer.lua#L10) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_trade · 17 | Folded Parchment #18768 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Datur_Nightseer.lua#L18) Paladins, Underfoot, Datur, Duke, Below, Brell, Serilis, Let's, started, welcome, guild, teach, tunic · greeting, question • Faction Clerics of Underfoot #227 100 • Faction Kazon Stormhammer #274 100 • Faction Miners Guild 249 #293 75 • QuestReward Dusty Tunic\* #13514 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 23 | (player:GetFaction(NPC) \< 5) and (Chalice Case #12279) | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Datur_Nightseer.lua#L24) Praise, Brell, Cape, Underfoot, Wear, brotherhood, paladins, returned, yourself, chalice · gratitude, greeting • Faction Clerics of Underfoot #227 15 • Faction Kazon Stormhammer #274 15 • Faction Miners Guild 249 #293 11 • QuestReward Cape of Underfoot #12281 · XP 2500 · coin 0c 0s 0g math.random(5)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02055

**Diggins** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua)

NPC candidates 67017

**Inputs** · hail / 628 / tasks / pick / great favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L4) \[member of 628\] · Either, 628, treating, member, ain't, can't, guide · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L6) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 8>9 | e.message:findi("628") → player:GetFactionValue(NPC) \>= 200 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L10) \[guild tasks\] · Mining, Guild, 628, members, assign, tasks, duty, it's |
| event\_say · 8>11 | e.message:findi("628") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L12) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| event\_say · 8>13 | e.message:findi("628") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L14) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 16>17 | e.message:findi("tasks") → player:GetFactionValue(NPC) \>= 200 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L18) Kaladim, 628, Runnyeye, surrounding, interested, necklaces, sometimes, territory · request, hunt, trade |
| event\_say · 16>19 | e.message:findi("tasks") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L20) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| event\_say · 16>21 | e.message:findi("tasks") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L22) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 24>25 | e.message:findi("pick") → player:GetFactionValue(NPC) \>= 200 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L26) \[great favor\] · Consider, parrying, speaking, attacks, favor, guild · question |
| event\_say · 24>27 | e.message:findi("pick") → player:GetFactionValue(NPC) \>= 0 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L28) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| event\_say · 24>29 | e.message:findi("pick") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L30) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 32>33 | e.message:findi("great favor") → player:GetFactionValue(NPC) \>= 200 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L34) Mater, Dunfire, Butcherblock, Crytil, Rondo, Keldyn, Barma, exterminate, parrying, bandits, dwarven, members · request |
| event\_say · 32>35 | e.message:findi("great favor") → player:GetFactionValue(NPC) \>= 0 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L36) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| event\_say · 32>37 | e.message:findi("great favor") → otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L38) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_trade · - | — | [L45 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L45) Didn't, Runnyeye, warbeads, explain, return, reward, four · request, gratitude, question |
| event\_trade · - | — | [L46 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L46) Tongues, Crytil, Rondo, Keldyn, Barma, called |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= 200 and RunnyEye Warbeads #13931 + RunnyEye Warbeads #13931 + RunnyEye Warbeads #13931 + RunnyEye Warbeads #13931 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L49) \[earn a parrying pick\] · Maybe, continue, parrying, promised, reward, happy · gratitude • Faction Miners Guild 628 #322 10 • Faction Circle of Unseen Hands #223 -1 • Faction Butcherblock Bandits #379 -1 • Faction Deeppockets #241 1 • Faction Ebon Mask #244 -1 • QuestReward pool Rusty Dagger #7007 \| Rusty Rapier #7008 \| Rusty Spear #7009 \| Rusty Shortened Spear #7010 · XP 5000 · coin math.random(0,5)c math.random(0,5)s 0g 0p |
| event\_trade · 57 | player:GetFactionValue(NPC) \>= 200 and Crytil's Tongue #12170 + Keldyn's Tongue #12172 + Barma's Tongue #12174 + Rondo's Tongue #12178 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Diggins.lua#L58) \[ready to earn Mining Pick 628\] · Excellent, Parrying, Pick, 628, Mater, Mining, service, accept, asset, guild, quite • Faction Miners Guild 628 #322 10 • Faction Circle of Unseen Hands #223 -1 • Faction Butcherblock Bandits #379 -1 • Faction Deeppockets #241 1 • Faction Ebon Mask #244 -1 • QuestReward Parrying Pick 628 #12166 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02056

**Donnel Ratsbome** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua)

NPC candidates 67085

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Donnel_Ratsbome.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |

## T02057

**Dunony Chestire** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Dunony_Chestire.lua)

NPC candidates 67027

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Dunony_Chestire.lua#L3) master, guild · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02058

**Founy Jestands** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Founy_Jestands.lua)

NPC candidates 67000

**Inputs** · stanos / note \| letter \| parchment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("stanos") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Founy_Jestands.lua#L5) Stanos, nervously, actually, anything, pottery, figure · question |
| event\_say · 6 | e.message:findi("note") or e.message:findi("letter") or e.message:findi("parchment") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Founy_Jestands.lua#L7) Founy, Don't, fingers, talking, leave, pouch, belt · standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02059

**Giant Rat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Giant_Rat.lua)

NPC candidates 67094

See the source for control flow or shared behavior.

## T02060

**Guard Ainamar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua)

NPC candidates 67034

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Ainamar.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02061

**Guard Dalammer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua)

NPC candidates 67072

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalammer.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02062

**Guard Dalthur** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua)

NPC candidates 67038

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Dalthur.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02063

**Guard Doradek** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua)

NPC candidates 67074

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Doradek.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02064

**Guard Jure** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua)

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Jure.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02065

**Guard Kaldolar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua)

NPC candidates 67036

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kaldolar.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02066

**Guard Kanuf** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua)

NPC candidates 67047

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Guard_Kanuf.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02067

**Gunlok Jure** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Gunlok_Jure.lua)

NPC candidates 67028

**Inputs** · hail / courage / remains

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Gunlok_Jure.lua#L3) \[courage to battle the undead\] · Bow, Clerics, Underfoot, Kaladim, greatness, courage, paladin, battle, defend · directions, greeting · variable |
| event\_say · 4 | e.message:findi("courage") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Gunlok_Jure.lua#L5) Butcherblocks, skeletons, greatest, dwarven, battle, defend · request, gratitude |
| event\_say · 6>7 | e.message:findi("remains") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Gunlok_Jure.lua#L8) Cromil, Plains, Karana, Antonica, Rumor, Nothing, continent, paladins, returned, skeleton, ventured · request, gratitude |
| event\_say · 6>9 | e.message:findi("remains") → player:GetFaction(NPC) == 5 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Gunlok_Jure.lua#L10) Clerics, Underfoot, Master, Gunlok, Jure, directed, against, crusade, towards, assist |
| event\_say · 6>11 | e.message:findi("remains") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Gunlok_Jure.lua#L12) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_trade · 19 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Gunlok_Jure.lua#L20) \[remains of Cromil\] · Cromil, raising, remains, respect, assist, behind · request, gratitude • Faction Clerics of Underfoot #227 10 • Faction Kazon Stormhammer #274 10 • Faction Miners Guild 249 #293 7 • QuestReward pool Small Tattered Skullcap #2113 \| Small Tattered Mask #2114 \| Small Tattered Gorget #2115 \| Small Patchwork Tunic #2116 \| Small Tattered Shoulderpads #2117 \| Small Patchwork Cloak #2118 \| Small Tattered Belt #2119 \| Small Patchwork Sleeves #2120 \| Small Tattered Wristbands #2121 \| Small Tattered Gloves #2122 \| Small |
| event\_trade · 26 | player:GetFactionValue(NPC) \>= 100 and Dwarf Bones #13332 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Gunlok_Jure.lua#L27) brother, friend, thanks, peace, serve · request, gratitude • Faction Clerics of Underfoot #227 20 • Faction Kazon Stormhammer #274 20 • Faction Miners Guild 249 #293 15 • QuestReward pool Spell: Flash of Light #15201 \| Spell: Spook the Dead #15209 \| Spell: Hammer of Wrath #15223 \| Spell: Root #15230 · XP 10000 · coin math.random(0,10)c math.random(0,10)s math.random(0,5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02068

**Haldorak Foamymugs** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua)

NPC candidates 67005

**Inputs** · hail / tests / cleric / recipes / armguards / boots / bracer / breastplate / gauntlets / greaves / helm / help / items

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L3) \[tests\] · Haldorak, Foamymugs, High, Priest, Clerics, Brell, Dwarf, Norrath, dangerous, recruits, undergo, charge, friend · directions, greeting |
| event\_say · 4 | e.message:findi("tests") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L5) \[cleric\] · Brells, Dis, Brell, Aye, exercises, exercise, properly, created, special · variable |
| event\_say · 6 | e.message:findi("cleric") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L7) \[recipes\] · Assembly, Kit, Brell, Mountains, Butcherblock, Kaladim, collected, different, materials, material, anytime • SummonCursorItem Holy Assembly Kit #17253 |
| event\_say · 10 | e.message:findi("recipes") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L11) \[Helm / Bracer / Armguards / Boots / Greaves / Gauntlets / Breastplate\] · Brell, Brells, Blessed, Platemail, Helm, Bracer, Armguards, Boots, Greaves, Gauntlets, Breastplate, necessary, crafting, material · variable |
| event\_say · 12 | e.message:findi("armguards") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L14) 2, Bricks, Crude, Bronze, 1, Spiderling, Silk, Scarab, Leg, Elven, Wine, Brells, Blessed, Armguards • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 17 | e.message:findi("boots") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L19) 3, Bricks, Crude, Bronze, 1, Basilisk, Tongue, Bat, Wing, Bottle, Milk, Brells, Blessed, Boots • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 22 | e.message:findi("bracer") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L24) 1, Bricks, Crude, Bronze, 2, Snake, Fangs, Bone, Chip, Cask, Brells, Blessed, Bracer, assembly • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 27 | e.message:findi("breastplate") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L29) \[help\] · 5, Bricks, Crude, Bronze, 1, Glynns, Tongue, Dwarven, Bandit, Coinpurse, Pristine, Forest, Drakeling, Scale · question • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 32 | e.message:findi("gauntlets") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L34) 3, Bricks, Crude, Bronze, 1, Krag, Chick, Beak, Rock, Spiderling, Legs, 2, Bat, Wings • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 37 | e.message:findi("greaves") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L39) 4, Bricks, Crude, Bronze, 2, Snake, Scales, 1, Gundls, Tongue, Raw, Bamboo, Brells, Blessed • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 42 | e.message:findi("helm") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L44) 2, Bricks, Crude, Bronze, 1, Snake, Egg, Bat, Fur, Bottle, Brells, Blessed, Helm, assembly • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 47 | e.message:findi("help") | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L49) \[items\] · Aye, overwhelming, surrounding, assistance, important, bandits · request, question |
| event\_say · 50 | e.message:findi("items") | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L52) Aye, 2, Green, Goblin, Blood, Aqua, interested, alchemist, genetics, powerful, resident · request, gratitude, conflict |
| event\_trade · 58 | Aqua Goblin Blood Vial #28062 + Aqua Goblin Blood Vial #28062 + Green Goblin Blood Vial #28061 + Green Goblin Blood Vial #28061 | [L59 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Haldorak_Foamymugs.lua#L59) Dese, Yer, alchemist, gratitude, unnoticed, pleased, samples · request • Faction Clerics of Underfoot #227 20 • Faction Kazon Stormhammer #274 20 • Faction Miners Guild 249 #293 15 • QuestReward Blessed Brellium Warhammer #26075 · XP 0 · coin 0c 0s 0g 0p |

## T02069

**Harnoff Splitrock** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Harnoff_Splitrock.lua)

NPC candidates 67057

**Inputs** · hail / errand

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Harnoff_Splitrock.lua#L5) \[run an errand\] · Greetins, Dwarf, troublesome, quality, errand, finest, friend · question |
| event\_say · 6 | e.message:findi("errand") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Harnoff_Splitrock.lua#L7) Small, Bricks, Unrefined, Ore, Large, either, return, crate, hopin, you'd · request, trade • SummonCursorItem Empty Ore Crate #17814 |
| event\_trade · 15 | Small Shipment of High Quality Ore #10952 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Harnoff_Splitrock.lua#L16) momentarily, business, services, payment, prepare · gratitude • Faction Merchants of Kaladim #290 5 • Faction Storm Guard #312 1 • Faction Miners Guild 628 #322 -1 • Faction Miners Guild 249 #293 1 • Faction Kazon Stormhammer #274 1 • QuestReward none · XP 5000 · coin 0c 0s 0g 14p • depop\_with\_timer |
| event\_trade · 24 | Large Shipment of High Quality Ore #10953 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Harnoff_Splitrock.lua#L25) momentarily, business, services, payment, prepare · gratitude • Faction Kazon Stormhammer #274 5 • Faction Merchants of Kaladim #290 1 • Faction Miners Guild 628 #322 -1 • Faction Miners Guild 249 #293 1 • Faction Storm Guard #312 1 • QuestReward none · XP 5000 · coin 0c 0s 0g 44p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02070

**Infected Rat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Infected_Rat.lua)

NPC candidates 67092

See the source for control flow or shared behavior.

## T02071

**Jark** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jark.lua)

NPC candidates 67056

**Inputs** · Hail / something / dinner

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Nothin", 4200000 |
| event\_timer · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jark.lua#L7) Arrr, Nothin, throughout, nothin', strikes, either, sounds |
| event\_say · 12 | e.message:findi("Hail") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jark.lua#L13) Har, There's, clacking, strikes, echoes, sound, cave |
| event\_say · 14 | e.message:findi("something") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jark.lua#L15) Huh, Ain't, Speakin, appreciate, supposed, already, nothing, dinner · request, gratitude, trade, question |
| event\_say · 16 | e.message:findi("dinner") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jark.lua#L17) Har, Nella, She's, Jark, everythin', somewhere, prolly, she'll, temple · directions • unique\_spawn Nella\_Stonebraids · 67090, 0, 0, 178.5, 708.9, 3.4, 194.2 |
| event\_trade · 24 | cold plate of beef and bread #29007 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jark.lua#L25) Har, While, Lookie, Besides, kindness, eatin', showed, struck, clear · question · variable • QuestReward Pure Crystal #29006 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02072

**Jeet** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua)

NPC candidates 67018

**Inputs** · hail / cleaner / 628 / volunteer / run / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -300 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L4) \[member of Miner's Guild 628\] · Miner's, Guild, 628, business, member, moving, ain't, means · question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L6) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 8>9 | e.message:findi("cleaner") → player:GetFactionValue(NPC) \>= 200 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L10) Darn, Kaladim, Rat, Miner's, Guild, 628, authorized, clockwork, paladins, blasted, cleaner · request, question |
| event\_say · 8>11 | e.message:findi("cleaner") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L12) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| event\_say · 8>13 | e.message:findi("cleaner") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L14) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 16>17 | e.message:findi("628") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L18) \[volunteer to exterminate the rats\] · exterminate, fingernails, infesting, volunteer, mining · request |
| event\_say · 16>19 | e.message:findi("628") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L20) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| event\_say · 16>21 | e.message:findi("628") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L22) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 24>25 | e.message:findi("volunteer") → player:GetFactionValue(NPC) \>= 100 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L26) \[cleaner\] · 628, infernal, cleaner, payment, someone, miners · request |
| event\_say · 24>27 | e.message:findi("volunteer") → player:GetFactionValue(NPC) \>= 0 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L28) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| event\_say · 24>29 | e.message:findi("volunteer") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L30) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 32>33 | e.message:findi("run") → player:GetFactionValue(NPC) \>= 100 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L34) \[collect the gnome profit\] · Kaladim, Presently, organization, non-profit, elsewhere, thieving, collect · request |
| event\_say · 32>35 | e.message:findi("run") → player:GetFactionValue(NPC) \>= 0 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L36) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| event\_say · 32>37 | e.message:findi("run") → otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L38) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 40>41 | e.message:findi("collect") → player:GetFactionValue(NPC) \>= 100 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L42) Don't, Anon, 628, responds, scrubber, ak'anon, called, moving · request, directions • SummonCursorItem Scrubber Key #12164 |
| event\_say · 40>44 | e.message:findi("collect") → player:GetFactionValue(NPC) \>= 0 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L45) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| event\_say · 40>46 | e.message:findi("collect") → otherwise | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L47) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_trade · - | — | [L54 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L54) slacker, kinda', return, pelts, four · request, question |
| event\_trade · 56 | player:GetFactionValue(NPC) \>= 100 and Giant Rat Pelt #13054 + Giant Rat Pelt #13054 + Giant Rat Pelt #13054 + Giant Rat Pelt #13054 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L57) \[run to the gnome city\] · managed, someone, gnome, smash, city • Faction Miners Guild 628 #322 20 • Faction Circle of Unseen Hands #223 -1 • Faction Butcherblock Bandits #379 -1 • Faction Deeppockets #241 1 • Faction Ebon Mask #244 -3 • QuestReward pool Small Tattered Skullcap #2113 \| Small Tattered Mask #2114 \| Small Tattered Gorget #2115 \| Small Patchwork Tunic #2116 \| Small Tattered Shoulderpads #2117 \| Small Patchwork Cloak #2118 \| Small Tattered Belt #2119 \| Small Patchwork Sleeves #2120 \| Small Tattered Wristbands #2121 \| Small Tattered Gloves #2122 \| Small |
| event\_trade · 64 | player:GetFactionValue(NPC) \>= 100 and Scrap Metal #13282 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L65) Mining, Cap, 628, Hold, provides, purposes, produce, sucking, didn't • Faction Miners Guild 628 #322 15 • Faction Circle of Unseen Hands #223 -1 • Faction Butcherblock Bandits #379 -1 • Faction Deeppockets #241 1 • Faction Ebon Mask #244 -2 • QuestReward Miners Cap 628 #12165 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 72 | player:GetFactionValue(NPC) \>= 100 and Gnome Take #12167 | [L73 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L73) expensive, heisting, supposed, blasted, garbage • Faction Miners Guild 628 #322 5 • Faction Circle of Unseen Hands #223 -1 • Faction Butcherblock Bandits #379 -1 • Faction Deeppockets #241 1 • Faction Ebon Mask #244 -1 • QuestReward pool Bead Necklace #10009 \| Malachite #10015 \| Small Piece of Ore #10500 \| Iony's Absorber #13220 \| Small Piece of Ore #10500 \| Lapis Lazuli #10016 · XP 5000 · coin 0c math.random(5)s 0g 0p |
| event\_trade · 81 | player:GetFactionValue(NPC) \>= 100 and Gnome Take #12162 | [L82 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L82) fantastic, wrinkly, gnomes, little, miner • Faction Miners Guild 628 #322 25 • Faction Circle of Unseen Hands #223 -1 • Faction Butcherblock Bandits #379 -1 • Faction Deeppockets #241 1 • Faction Ebon Mask #244 -3 • QuestReward pool Silver Stud #10005 \| Silver Ring #10038 \| Turquoise #10017 \| Jasper #10020 \| Silver Earring #10006 \| Golden Ear Stud #10320 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 95 | e.signal == 1 | [L96 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Jeet.lua#L96) Mater, working |

## T02073

**Kinlo Strongarm** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua)

NPC candidates 67030

**Inputs** · mud / do it for me / ancient / tales / hammer / necromancer \| enchanter / rock \| gem \| metal / arr.\*

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "chant", math.random(1800000,2700000) |
| event\_timer · - | — | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L8) Mud, Arrrrrr, crystals, metal, gems, rock |
| event\_say · 12>13 | player:GetFaction(NPC) \< 6 → e.message:findi("mud") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L14) Arrr, Lots, Mostly, Course, somethin', womenfolk, lowerin', trinkets, diggin' · question |
| event\_say · 12>15 | player:GetFaction(NPC) \< 6 → e.message:findi("do it for me") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L16) Arrr, Shaddap, Mebbe, Har, Colored, Somethin, somethin', lowerin', crackin, meself, plenty · request |
| event\_say · 12>17 | player:GetFaction(NPC) \< 6 → e.message:findi("ancient") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L18) Last, ancients, ancient, anyone, askin', smiths |
| event\_say · 12>19 | player:GetFaction(NPC) \< 6 → e.message:findi("tales") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L20) Duke, Below, There's, necromancer, retribution, punishment, somethin', ancients |
| event\_say · 12>21 | player:GetFaction(NPC) \< 6 → e.message:findi("hammer") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L22) Aye, Erudite, Sad, necromancer, enchanter, merchants, hammers, better |
| event\_say · 12>23 | player:GetFaction(NPC) \< 6 → e.message:findi("necromancer") or e.message:findi("enchanter") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L24) Everythin, Aye, Erudites, Odus, everythin', shortbeard, already, knowin', suppose |
| event\_say · 12>25 | player:GetFaction(NPC) \< 6 → e.message:findi("rock") or e.message:findi("gem") or e.message:findi("metal") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L26) Aye, workin', stuff |
| event\_say · 12>27 | player:GetFaction(NPC) \< 6 → e.message:findi("arr.\*") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L28) Har, Ooooo, Arrrrrr |
| event\_say · 30 | otherwise | [L31 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L31) speak · directions |
| event\_trade · 37 | player:GetFaction(NPC) \< 7 and Jade Reaver #5664 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L38) Arrrrr, Ooooo, Arrrrrr, Yah, Brell, Har, ceremonies, enchantin', themselves, relievin', anythin' • QuestReward Enchanted Clay #20455 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 40 | player:GetFaction(NPC) \< 7 and Soulbound Hammer #20478 | [L41 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L41) craftsmanship, respectfully, ancients', admiring, examines · directions, question • QuestReward Soulbound Hammer #20478 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 43 | player:GetFaction(NPC) \< 7 and Hammer of the Ancients #20485 | [L44 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L44) Kinlo, shattering, slamming, against, another, appears • QuestReward Small bit of Mithril Ore #20482 · XP 0 · coin 0c 0s 0g 0p • spawn2 Usbak\_the\_Old · 67089, 0, 0, -189.5, 346.8, 1.8, 34.5 |
| event\_trade · 47 | player:GetFaction(NPC) \< 7 and Small bit of Mithril Ore #20482 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Kinlo_Strongarm.lua#L48) Erm, ancient, suppose, friend, pretty, worked • QuestReward Refined Mithril Blade #20483 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02074

**Marsha Stonepenner** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Marsha_Stonepenner.lua)

NPC candidates 67058

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Marsha_Stonepenner.lua#L3) Mining, Journal, dwarven, feast, eyes, news · greeting · variable |

## T02075

**Mater** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua)

NPC candidates 67019

**Inputs** · hail / ready to earn mining pick 628 / boog mudtoe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -300 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua#L4) Kaladim, welcome, mines · greeting |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua#L6) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 8>9 | e.message:findi("ready to earn mining pick 628") → player:GetFactionValue(NPC) \>= 200 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua#L10) \[Boog Mudtoe\] · Mining, Pick, 628, Boog, Mudtoe, 300, Don't, pieces, return, unless, heard, ready · request, trade, question |
| event\_say · 8>11 | e.message:findi("ready to earn mining pick 628") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua#L12) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| event\_say · 8>13 | e.message:findi("ready to earn mining pick 628") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua#L14) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_say · 16>17 | e.message:findi("boog mudtoe") → player:GetFactionValue(NPC) \>= 200 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua#L18) Boog, Mudtoe, Stormguard, Unfortunately, Butcherblock, Mudtoe's, whereabouts, remaining, valuable, assault, believe |
| event\_say · 16>19 | e.message:findi("boog mudtoe") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua#L20) Don't, Maybe, Butcherblock, personally, bandits, matters, can't, prove · request, standing |
| event\_say · 16>21 | e.message:findi("boog mudtoe") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua#L22) You'd, trusted, dagger, finds, leave, mines · standing |
| event\_trade · - | — | [L29 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua#L29) Mining, Pick, 628, Boog, Mudtoe's, 300, pieces, gold, hand, head, ogre · trade |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 200 and Ogre Head #13316 + gold 300 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua#L32) Stormguard, Mining, Pick, 628, member, pierce, reward, weapon, found · request, gratitude • Faction Miners Guild 628 #322 10 • Faction Circle of Unseen Hands #223 -10 • Faction Butcherblock Bandits #379 -10 • Faction Deeppockets #241 10 • Faction Ebon Mask #244 -10 • QuestReward Mining Pick 628 #12161 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Small, Folded Note #18767 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua#L40) Mater, Work, Cross, yourself, welcome, buried, little, outfit · directions, gratitude, greeting, conflict • Faction Miners Guild 628 #322 100 • Faction Circle of Unseen Hands #223 -5 • Faction Butcherblock Bandits #379 -5 • Faction Deeppockets #241 5 • Faction Ebon Mask #244 -15 • QuestReward Ruined Miner's Tunic\* #13516 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Mater.lua#L52) Blast, Jeet, miners, rogues, pesky, mean, rats |
| event\_timer · - | — | signal Jeet · 67018, 1 |

## T02076

**Murlond Everhot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Murlond_Everhot.lua)

NPC candidates 67079

**Inputs** · Hail / brellium / imbued

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Murlond_Everhot.lua#L3) \[brellium weapons\] · Murlond, strongest, brellium, crafter, weapons, friend · greeting |
| event\_say · 4 | e.message:findi("brellium") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Murlond_Everhot.lua#L5) \[imbued weapons\] · Brellium, Kaladim, Stormguard, Underfoot, convince, crafting, clerics, earthen, lookin' |
| event\_say · 6 | e.message:findi("imbued") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Murlond_Everhot.lua#L7) Imbued, Brell, brellium, creation, standard, crafted, fashion |

## T02077

**Myre** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Myre.lua)

NPC candidates 67016

**Inputs** · Hail / eldritch.\* bozinite pestle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Myre.lua#L3) chitchat, tavern, dear, gear, talk · directions |
| event\_say · 4 | e.message:findi("eldritch.\* bozinite pestle") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Myre.lua#L5) Anon, clockwork, creatures, bozinite, wondrous, ak'anon · request, directions, question |

## T02078

**Nella Stonebraids** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nella_Stonebraids.lua)

NPC candidates 67090

**Inputs** · hail / jark \| dinner

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nella_Stonebraids.lua#L3) direction, glances, returns |
| event\_say · 4 | e.message:findi("jark") or e.message:findi("dinner") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nella_Stonebraids.lua#L5) Ach, Brell, Usually, husband's, children, floatin', haven't, sendin' · request • SummonCursorItem cold plate of beef and bread #29007 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02079

**Nultal Malfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nultal_Malfoot.lua)

NPC candidates 67023

**Inputs** · hail / healing / glands

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nultal_Malfoot.lua#L3) \[need healing / return skunk glands\] · Underfoot, healing, welcome, glands, return, power · request, greeting, question |
| event\_say · 4>5 | e.message:findi("healing") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nultal_Malfoot.lua#L6) Underfoot, Three, attempt, tribute, wounds, coins, power · trade |
| event\_say · 4>7 | e.message:findi("healing") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nultal_Malfoot.lua#L8) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_say · 10>11 | e.message:findi("glands") → player:GetFactionValue(NPC) \>= 100 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nultal_Malfoot.lua#L12) cathedral, clerics, scribes, cleric, glands · request, gratitude |
| event\_say · 10>13 | e.message:findi("glands") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nultal_Malfoot.lua#L14) Clerics, Underfoot, Master, Gunlok, Jure, directed, against, crusade, towards, assist |
| event\_say · 10>15 | e.message:findi("glands") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nultal_Malfoot.lua#L16) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_trade · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nultal_Malfoot.lua#L23) glands, scroll, scent, skunk, four |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 0 and gold 3 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nultal_Malfoot.lua#L26) healed • CastSpell 17, player.ID, 0, 1 |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= 100 and Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Nultal_Malfoot.lua#L29) Underfoot, cathedral, problem, cleric, scroll, useful · request, directions, gratitude, standing • Faction Clerics of Underfoot #227 5 • Faction Kazon Stormhammer #274 5 • Faction Miners Guild 249 #293 3 |
| event\_trade · 28>33 | player:GetFactionValue(NPC) \>= 100 and Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 → eq.is\_content\_flag\_enabled("May1999") | QuestReward pool Spell: Cure Poison #15203 \| Spell: Fear #15229 \| Spell: Furor #15560 \| Spell: Gate #15036 \| Spell: Stun #15216 \| Spell: Reckless Strength #15215 · XP 5000 · coin 0c math.random(0,10)s 0g 0p |
| event\_trade · 28>35 | player:GetFactionValue(NPC) \>= 100 and Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 → otherwise | QuestReward pool Spell: Cure Poison #15203 \| Spell: Fear #15229 \| Spell: Gate #15036 \| Spell: Stun #15216 \| Spell: Reckless Strength #15215 · XP 5000 · coin 0c math.random(0,10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02080

**Priestess Ghalea** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Priestess_Ghalea.lua)

NPC candidates 67024

**Inputs** · hail / soil / candle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Priestess_Ghalea.lua#L3) \[Soil of Underfoot\] · Church, Underfoot, Brell, Serilis, Soil, greatness, welcome, eavors, future, guide · greeting |
| event\_say · 4>5 | e.message:findi("soil") → player:GetFactionValue(NPC) \>= 450 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Priestess_Ghalea.lua#L6) Underfoot, portions, obtain, return, fairy, pouch · request, standing |
| event\_say · 4>7 | e.message:findi("soil") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Priestess_Ghalea.lua#L8) Clerics, Underfoot, Master, Gunlok, Jure, directed, against, crusade, towards, assist |
| event\_say · 10 | e.message:findi("candle") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Priestess_Ghalea.lua#L11) \[soil of Underfoot\] · Candle, Bravery, Kaladim, Halas, Antonica, Underfoot, Dok, candlestick, ceremonies, continent, venture, village · directions |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Priestess_Ghalea.lua#L17) Underfoot, portions, create, fairy, dust, four |
| event\_trade · 19 | Dirt Covered Letter #18765 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Priestess_Ghalea.lua#L20) Underfoot, Cathedral, High, Priestess, Ghalea, Brell, helping, started, welcome, spread, guild · greeting • Faction Clerics of Underfoot #227 100 • Faction Kazon Stormhammer #274 100 • Faction Miners Guild 249 #293 75 • QuestReward Dusty Tunic\* #13514 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 450 and Fairy Dust #12106 + Fairy Dust #12106 + Fairy Dust #12106 + Fairy Dust #12106 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Priestess_Ghalea.lua#L26) Brell, Underfoot, divinity, saturate, friend, mighty, noble • Faction Clerics of Underfoot #227 5 • Faction Kazon Stormhammer #274 5 • Faction Miners Guild 249 #293 3 • QuestReward Soil of Underfoot #12282 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02081

**Ragunk Everhot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Ragunk_Everhot.lua)

NPC candidates 67032

**Inputs** · hail / armor / chainmail / platemail / brellium / infused sheet / strange temper / method

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Ragunk_Everhot.lua#L3) \[armor\] · Gods, Ragunk, Fit, King, Maybe, finished, loudly, armor, burps, flask |
| event\_say · 4 | e.message:findi("armor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Ragunk_Everhot.lua#L5) \[chainmail / platemail\] · Don't, Ragunk, Say, chainmail, interrupt, platemail, anything, drinking · question |
| event\_say · 6 | e.message:findi("chainmail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Ragunk_Everhot.lua#L7) \[brellium\] · Hah, Rungak, interesting, brellium, enormous, recently, contact |
| event\_say · 8 | e.message:findi("platemail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Ragunk_Everhot.lua#L9) \[infused sheets\] · Heavy, enchanted, brellium, jointing, dwarven, earthen |
| event\_say · 10 | e.message:findi("brellium") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Ragunk_Everhot.lua#L11) \[strange temper / method\] · Taking, chainmail, enchanted, brellium, stronger, dwarven |
| event\_say · 12 | e.message:findi("infused sheet") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Ragunk_Everhot.lua#L13) \[strange temper\] · Don't, enchanted, brellium, dwarven, strange, folded |
| event\_say · 14 | e.message:findi("strange temper") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Ragunk_Everhot.lua#L15) Ragunk, Dwarven, detected, mouthful, nervous, pungent, several |
| event\_say · 16 | e.message:findi("method") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Ragunk_Everhot.lua#L17) You're, questions, sectional, brellium, dwarven, earthen |

## T02082

**Tortuk Everhot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Tortuk_Everhot.lua)

NPC candidates 67080

**Inputs** · Hail / dwarven plate / brellium ore / battle shield

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("Hail") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Tortuk_Everhot.lua#L4) \[brellium ore / battle shields / dwarven plate\] · Everhot, Forges, Home, Kaladim, experienced, brellium, dwarven, shields, welcome · greeting |
| event\_say · 6>7 | e.message:findi("dwarven plate") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Tortuk_Everhot.lua#L8) Stormguard, Visors, Helms, Breastplates, Brell, successfully, appropriate, interested, gauntlets, pauldrons · directions, question |
| event\_say · 10>11 | e.message:findi("brellium ore") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Tortuk_Everhot.lua#L12) Brellium, Kaladim, Stormguard, Forge, resistance, standard, strength, tempered, dwarven |
| event\_say · 14>15 | e.message:findi("battle shield") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Tortuk_Everhot.lua#L16) Don't, Stormguard, Forge, Brell's, soot-covered, faithfull, brellium, beneath, crafted |

## T02083

**Trantor Everhot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Trantor_Everhot.lua)

NPC candidates 67033

**Inputs** · hail / dwarven wire / tumpy tonics / irontoe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Trantor_Everhot.lua#L5) \[dwarven wire\] · Irontoe's, Tumpy, Tonics, blueprints, calculate, formulae, between, dwarven · directions |
| event\_say · 6 | e.message:findi("dwarven wire") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Trantor_Everhot.lua#L7) \[Tumpy Tonics\] · Interested, Tumpy, Tonics, perfected, strength, dwarven, letting, problem · question |
| event\_say · 8 | e.message:findi("tumpy tonics") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Trantor_Everhot.lua#L9) Aaah, Tumpy, Tonics, Irontoe, Brigade, Since, Kaladim, Irontoe's, Faydwer, disbanded, created, decided, unknown, finest |
| event\_say · 10 | e.message:findi("irontoe") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Trantor_Everhot.lua#L11) Brigade, Irontoe, Tavern, Kaladim, looking, asking, arena, knows, it's · question |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Trantor_Everhot.lua#L17) question |
| event\_trade · 19 | Tumpy Tonic #12114 + Tumpy Tonic #12114 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Trantor_Everhot.lua#L20) Irontoe's, dwarven, sharing, tonics, ain't, spool · standing • Faction Storm Guard #312 1 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 1 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -1 • QuestReward Dwarven Wire #12111 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02084

**Usbak the Old** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Usbak_the_Old.lua)

NPC candidates 67089

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · - | — | depop |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Usbak_the_Old.lua#L12) Took, Orc, Else, shoulders, somethin, ancient, smithin, hammer |
| event\_trade · 18 | Ancient Longsword #20477 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladimb/Usbak_the_Old.lua#L19) Hah, Ain't, Debt, Kinlo, couldn't, admires, ancient, another, knowin' · standing • QuestReward Refined Ancient Sword #20481 · XP 0 · coin 0c 0s 0g 0p • depop |

