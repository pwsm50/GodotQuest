# North Kaladim · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Aanina Rockfinder](#q02251) · [Bndainy Everhot](#q02252) · [Brenthalion Aleslammer](#q02253) · [Bumle Reminjar](#q02254) · [Cleaner VII](#q02255) · [Crovsar Dirkbringer](#q02256) · [Datur Nightseer](#q02257) · [Diggins](#q02258) · [Donnel Ratsbome](#q02259) · [Dunony Chestire](#q02260) · [Founy Jestands](#q02261) · [Giant Rat](#q02262) · [Guard Ainamar](#q02263) · [Guard Dalammer](#q02264) · [Guard Dalthur](#q02265) · [Guard Doradek](#q02266) · [Guard Jure](#q02267) · [Guard Kaldolar](#q02268) · [Guard Kanuf](#q02269) · [Gunlok Jure](#q02270) · [Haldorak Foamymugs](#q02271) · [Harnoff Splitrock](#q02272) · [Infected Rat](#q02273) · [Jark](#q02274) · [Jeet](#q02275) · [Kinlo Strongarm](#q02276) · [Marsha Stonepenner](#q02277) · [Mater](#q02278) · [Murlond Everhot](#q02279) · [Myre](#q02280) · [Nella Stonebraids](#q02281) · [Nultal Malfoot](#q02282) · [Priestess Ghalea](#q02283) · [Ragunk Everhot](#q02284) · [Tortuk Everhot](#q02285) · [Trantor Everhot](#q02286) · [Usbak the Old](#q02287)

## Q02251

**Aanina Rockfinder** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Aanina_Rockfinder.lua)

NPC candidates 67043

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:IsSelfFound() \>= 1 or player:IsSoloOnly() == 1 → e.message:findi("Hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Aanina_Rockfinder.lua#L4) Kinool, Goldsinger, Keepers, Art, Felwithe, enchantments, enchanter, confines, mystical, arrival · trade |
| event\_trade · 11 | A note of credit #20879 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Aanina_Rockfinder.lua#L12) Ganelorn, girlfriend, certainly, fellow, busy, gift • QuestReward A Gift #20880 |

## Q02252

**Bndainy Everhot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Bndainy_Everhot.lua)

NPC candidates 67045

**Inputs** · hail / wares

Source text matches [T02049](../../zones/kaladimb/t-kaladimb.md#t02049). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02253

**Brenthalion Aleslammer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua)

NPC candidates 67004

**Inputs** · hail / training / paladin / ready / armguards / boots / bracer / breastplate / task / valuable trophies / gauntlets / greaves / helm

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L4) \[training\] · Brenthalion, Aleslammer, Holy, Defender, Brell, King, Kazon, Aye, appointed, paladins, training, explore, resided · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("training") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L6) \[paladin\] · Kaladim, Paladin, Brell, enlightenment, developed, exercises, recommend, fighting · variable |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("paladin") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L8) \[ready to begin\] · First, Magical, Mail, Assembly, Kit, Underfoot, Defenders, Platemail, collecting, different, potential, material, collect · request |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L10) \[Helm / Bracer / Armguards / Boots / Greaves / Gauntlets / Breastplate\] · Excellent, Magical, Mail, Assembly, Kit, Underfoot, Defenders, Platemail, Helm, Bracer, Armguards, Boots, Greaves, Gauntlets · request · variable • SummonCursorItem Magical Mail Assembly Kit #17249 |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguards") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L13) 2, Bricks, Crude, Bronze, Scarab, Legs, 1, Spiderling, Silk, Underfoot, Defenders, Armguards, assembly, material • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boots") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L16) 3, Bricks, Crude, Bronze, 1, Aqua, Goblin, Foot, 2, Ogre, Jawbones, Underfoot, Defenders, Boots • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L19) 1, Brick, Crude, Bronze, Warbeads, Shattered, Gypsy, Wine, Underfoot, Defenders, Bracer, assembly, material, runnyeye • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L22) \[final task\] · 5, Bricks, Crude, Bronze, 1, Scarab, Carapace, Golden, Bandit, Tooth, Pristine, Forest, Drakeling, Scale · request • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("task") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L25) \[valuable trophies\] · collection, occupied, trophies, valuable, collect · request · variable |
| event\_say · 2>26 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("valuable trophies") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L27) 3, 1, Enraged, Goblin, Beads, Green, Head, Aqua, Brell, Aye, signifigant, defenders, trophies, collect · request, gratitude, standing |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlets") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L29) 3, Bricks, Crude, Bronze, 1, Margyls, Tongue, Insignia, Greenblood, 2, Rock, Spiderling, Legs, Underfoot • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greaves") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L32) 4, Bricks, Crude, Bronze, 1, Basilisk, Tongue, Orc, Skull, Scarab, Eye, Underfoot, Defenders, Greaves • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 2>34 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L35) 2, Bricks, Crude, Bronze, 1, Aviak, Eye, Goblin, Skull, Ration, Underfoot, Defenders, Helm, assembly • SummonCursorItem Crude Helm Mold #19631 |
| event\_trade · 43 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Enraged Goblin Beads #2396 + Green Goblin Head #28065 + Aqua Goblin Head #28066 | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Brenthalion_Aleslammer.lua#L44) Dese, Gud, collecting, addition, prepared, promised, wherever · variable • Faction Clerics of Underfoot #227 20 • Faction Kazon Stormhammer #274 20 • Faction Miners Guild 249 #293 15 • QuestReward Underfoot Defenders Claymore #26077 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02254

**Bumle Reminjar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Bumle_Reminjar.lua)

NPC candidates 67026

**Inputs** · hail / birdmen / chicks / elders

Source text matches [T02051](../../zones/kaladimb/t-kaladimb.md#t02051). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02255

**Cleaner VII** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Cleaner_VII.lua)

NPC candidates 67088

Source text matches [T02052](../../zones/kaladimb/t-kaladimb.md#t02052). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02256

**Crovsar Dirkbringer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua)

NPC candidates 67003

**Inputs** · hail / rogue / training / materials / boots / bracers / coifs / gauntlets / legplates / sleeves / tunics / assignment / collect

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L4) \[rogue\] · Gud, Crovsar, Dirkbringer, Anyone, Aye, Kaladim, different, operation, telling, miners, mining · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("rogue") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L6) \[training\] · Gilborn, exercises, recruits, training, explain, pockets · question |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("training") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L8) \[materials\] · Aye, Dis, Apprentice, Miners, Chainmail, collectin, developed, exercises, materials, necessary · request, question |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("materials") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L10) \[Coifs / Bracers / Sleeves / Boots / Legplates / Gauntlets / Tunics\] · Kaladim, First, Dusty, Mail, Assembly, Kit, Apprentice, Miners, Coifs, Bracers, Sleeves, Boots, Legplates, Gauntlets · request • SummonCursorItem Dusty Mail Assembly Kit #17247 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boots") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L14) 3, Bricks, Crude, Bronze, 1, Cracked, Giant, Scarab, Carapace, 2, Runny, Eye, Warbeads, Snake • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracers") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L18) 1, Bricks, Crude, Bronze, Orc, Scoutsmans, Wrist, Pouch, Towering, Brute, War, Helm, Bandage, Apprentice • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("coifs") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L22) 2, Bricks, Crude, Bronze, 1, Skunk, Scent, Gland, Snake, Scale, Mead, Apprentice, Miners, Coif • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlets") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L26) 3, Bricks, Crude, Bronze, 1, Barmas, Tongue, Aqua, Goblin, Headdress, Parts, Dwarven, Bandit, Coinpurse • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("legplates") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L30) 4, Bricks, Crude, Bronze, 1, Symbol, Hatred, Aqua, Goblin, Tongue, Severed, Greenblood, Finger, Apprentice • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeves") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L34) 2, Bricks, Crude, Bronze, Giant, Bat, Fur, 1, Spider, Legs, Scarab, Egg, Sack, Apprentice • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 2>37 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tunics") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L38) \[assignment\] · 5, Bricks, Crude, Bronze, 1, Enraged, Goblin, Beads, Pristine, Forest, Drakeling, Scale, Golden, Bandit · standing • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 2>41 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("assignment") | [L42 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L42) \[collect\] · Whatta, distributing, assignment, exercises, collect, yerself · request, question · variable |
| event\_say · 2>43 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("collect") | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L44) Das, 1, Aqua, Goblin, Backbone, 2, Pristine, Skunk, Claws, trouble, indeed, reward, surely, hear · directions, gratitude |
| event\_trade · 51 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Aqua Goblin Backbone #28067 + Pristine Skunk Claws #28068 + Pristine Skunk Claws #28068 | [L52 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Crovsar_Dirkbringer.lua#L52) minin, pick · gratitude · variable • QuestReward Sharpened Mining Pick #26078 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02257

**Datur Nightseer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Datur_Nightseer.lua)

NPC candidates 67029

**Inputs** · hail / honored member

Source text matches [T02054](../../zones/kaladimb/t-kaladimb.md#t02054). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02258

**Diggins** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Diggins.lua)

NPC candidates 67017

**Inputs** · hail / 628 / tasks / pick / great favor

Source text matches [T02055](../../zones/kaladimb/t-kaladimb.md#t02055). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02259

**Donnel Ratsbome** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Donnel_Ratsbome.lua)

NPC candidates 67085

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather

Source text matches [T02056](../../zones/kaladimb/t-kaladimb.md#t02056). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02260

**Dunony Chestire** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Dunony_Chestire.lua)

NPC candidates 67027

**Inputs** · Hail

Source text matches [T02057](../../zones/kaladimb/t-kaladimb.md#t02057). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02261

**Founy Jestands** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Founy_Jestands.lua)

NPC candidates 67000

**Inputs** · stanos / note \| letter \| parchment

Source text matches [T02058](../../zones/kaladimb/t-kaladimb.md#t02058). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02262

**Giant Rat** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Giant_Rat.lua)

NPC candidates 67094

Source text matches [T02059](../../zones/kaladimb/t-kaladimb.md#t02059). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02263

**Guard Ainamar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Guard_Ainamar.lua)

NPC candidates 67034

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02060](../../zones/kaladimb/t-kaladimb.md#t02060). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02264

**Guard Dalammer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Guard_Dalammer.lua)

NPC candidates 67072

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02061](../../zones/kaladimb/t-kaladimb.md#t02061). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02265

**Guard Dalthur** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Guard_Dalthur.lua)

NPC candidates 67038

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02062](../../zones/kaladimb/t-kaladimb.md#t02062). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02266

**Guard Doradek** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Guard_Doradek.lua)

NPC candidates 67074

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02063](../../zones/kaladimb/t-kaladimb.md#t02063). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02267

**Guard Jure** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Guard_Jure.lua)

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02064](../../zones/kaladimb/t-kaladimb.md#t02064). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02268

**Guard Kaldolar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Guard_Kaldolar.lua)

NPC candidates 67036

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02065](../../zones/kaladimb/t-kaladimb.md#t02065). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02269

**Guard Kanuf** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Guard_Kanuf.lua)

NPC candidates 67047

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02066](../../zones/kaladimb/t-kaladimb.md#t02066). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02270

**Gunlok Jure** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Gunlok_Jure.lua)

NPC candidates 67028

**Inputs** · hail / courage / remains

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Gunlok_Jure.lua#L3) \[courage to battle the undead\] · Bow, Clerics, Underfoot, Kaladim, greatness, courage, paladin, battle, defend · directions, greeting · variable |
| event\_say · 4 | e.message:findi("courage") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Gunlok_Jure.lua#L5) Butcherblocks, skeletons, greatest, dwarven, battle, defend · request, gratitude |
| event\_say · 6>7 | e.message:findi("remains") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Gunlok_Jure.lua#L8) Cromil, Plains, Karana, Antonica, Rumor, Nothing, continent, paladins, returned, skeleton, ventured · request, gratitude |
| event\_say · 6>9 | e.message:findi("remains") → player:GetFaction(NPC) == 5 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Gunlok_Jure.lua#L10) Clerics, Underfoot, Master, Gunlok, Jure, directed, against, crusade, towards, assist |
| event\_say · 6>11 | e.message:findi("remains") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Gunlok_Jure.lua#L12) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_trade · 19 | Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Gunlok_Jure.lua#L20) \[remains of Cromil\] · Cromil, raising, remains, respect, assist, behind · request, gratitude • Faction Clerics of Underfoot #227 10 • Faction Kazon Stormhammer #274 10 • Faction Miners Guild 249 #293 7 • QuestReward pool Small Tattered Skullcap #2113 \| Small Tattered Mask #2114 \| Small Tattered Gorget #2115 \| Small Patchwork Tunic #2116 \| Small Tattered Shoulderpads #2117 \| Small Patchwork Cloak #2118 \| Small Tattered Belt #2119 \| Small Patchwork Sleeves #2120 \| Small Tattered Wristbands #2121 \| Small Tattered Gloves #2122 \| Small |
| event\_trade · 26 | player:GetFactionValue(NPC) \>= 100 and Dwarf Bones #13332 | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Gunlok_Jure.lua#L27) brother, friend, thanks, peace, serve · request, gratitude • Faction Clerics of Underfoot #227 20 • Faction Kazon Stormhammer #274 20 • Faction Miners Guild 249 #293 15 • QuestReward pool Spell: Flash of Light #15201 \| Spell: Spook the Dead #15209 \| Spell: Hammer of Wrath #15223 \| Spell: Root #15230 · XP 10000 · coin math.random(0,10)c math.random(0,10)s math.random(0,5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02271

**Haldorak Foamymugs** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua)

NPC candidates 67005

**Inputs** · hail / tests / cleric / recipes / armguards / boots / bracer / breastplate / gauntlets / greaves / helm / help / items

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L4) \[tests\] · Haldorak, Foamymugs, High, Priest, Clerics, Brell, Dwarf, Norrath, dangerous, recruits, undergo, charge, friend · directions, greeting |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("tests") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L6) \[cleric\] · Brells, Dis, Brell, Aye, exercises, exercise, properly, created, special · variable |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cleric") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L8) \[recipes\] · Assembly, Kit, Brell, Mountains, Butcherblock, Kaladim, collected, different, materials, material, anytime • SummonCursorItem Holy Assembly Kit #17253 |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("recipes") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L12) \[Helm / Bracer / Armguards / Boots / Greaves / Gauntlets / Breastplate\] · Brell, Brells, Blessed, Platemail, Helm, Bracer, Armguards, Boots, Greaves, Gauntlets, Breastplate, necessary, crafting, material · variable |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguards") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L15) 2, Bricks, Crude, Bronze, 1, Spiderling, Silk, Scarab, Leg, Elven, Wine, Brells, Blessed, Armguards • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boots") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L20) 3, Bricks, Crude, Bronze, 1, Basilisk, Tongue, Bat, Wing, Bottle, Milk, Brells, Blessed, Boots • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 2>23 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L25) 1, Bricks, Crude, Bronze, 2, Snake, Fangs, Bone, Chip, Cask, Brells, Blessed, Bracer, assembly • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L30) \[help\] · 5, Bricks, Crude, Bronze, 1, Glynns, Tongue, Dwarven, Bandit, Coinpurse, Pristine, Forest, Drakeling, Scale · question • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlets") | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L35) 3, Bricks, Crude, Bronze, 1, Krag, Chick, Beak, Rock, Spiderling, Legs, 2, Bat, Wings • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>38 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greaves") | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L40) 4, Bricks, Crude, Bronze, 2, Snake, Scales, 1, Gundls, Tongue, Raw, Bamboo, Brells, Blessed • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 2>43 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L45) 2, Bricks, Crude, Bronze, 1, Snake, Egg, Bat, Fur, Bottle, Brells, Blessed, Helm, assembly • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 2>48 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("help") | [L50 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L50) \[items\] · Aye, overwhelming, surrounding, assistance, important, bandits · request, question |
| event\_say · 2>51 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("items") | [L53 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L53) Aye, 2, Green, Goblin, Blood, Aqua, interested, alchemist, genetics, powerful, resident · request, gratitude, conflict |
| event\_trade · 61 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Aqua Goblin Blood Vial #28062 + Aqua Goblin Blood Vial #28062 + Green Goblin Blood Vial #28061 + Green Goblin Blood Vial #28061 | [L62 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Haldorak_Foamymugs.lua#L62) Dese, Yer, alchemist, gratitude, unnoticed, pleased, samples · request • Faction Clerics of Underfoot #227 20 • Faction Kazon Stormhammer #274 20 • Faction Miners Guild 249 #293 15 • QuestReward Blessed Brellium Warhammer #26075 · XP 0 · coin 0c 0s 0g 0p |

## Q02272

**Harnoff Splitrock** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Harnoff_Splitrock.lua)

NPC candidates 67057

**Inputs** · hail / errand

Source text matches [T02069](../../zones/kaladimb/t-kaladimb.md#t02069). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02273

**Infected Rat** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Infected_Rat.lua)

NPC candidates 67092

Source text matches [T02070](../../zones/kaladimb/t-kaladimb.md#t02070). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02274

**Jark** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Jark.lua)

NPC candidates 67056

**Inputs** · Hail / something / dinner

Source text matches [T02071](../../zones/kaladimb/t-kaladimb.md#t02071). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02275

**Jeet** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Jeet.lua)

NPC candidates 67018

**Inputs** · hail / cleaner / 628 / volunteer / run / collect

Source text matches [T02072](../../zones/kaladimb/t-kaladimb.md#t02072). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02276

**Kinlo Strongarm** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Kinlo_Strongarm.lua)

NPC candidates 67030

**Inputs** · mud / do it for me / ancient / tales / hammer / necromancer \| enchanter / rock \| gem \| metal / arr.\*

Source text matches [T02073](../../zones/kaladimb/t-kaladimb.md#t02073). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02277

**Marsha Stonepenner** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Marsha_Stonepenner.lua)

NPC candidates 67058

**Inputs** · hail

Source text matches [T02074](../../zones/kaladimb/t-kaladimb.md#t02074). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02278

**Mater** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Mater.lua)

NPC candidates 67019

**Inputs** · hail / ready to earn mining pick 628 / boog mudtoe

Source text matches [T02075](../../zones/kaladimb/t-kaladimb.md#t02075). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02279

**Murlond Everhot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Murlond_Everhot.lua)

NPC candidates 67079

**Inputs** · Hail / brellium / imbued

Source text matches [T02076](../../zones/kaladimb/t-kaladimb.md#t02076). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02280

**Myre** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Myre.lua)

NPC candidates 67016

**Inputs** · Hail / eldritch.\* bozinite pestle

Source text matches [T02077](../../zones/kaladimb/t-kaladimb.md#t02077). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02281

**Nella Stonebraids** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Nella_Stonebraids.lua)

NPC candidates 67090

**Inputs** · hail / jark \| dinner

Source text matches [T02078](../../zones/kaladimb/t-kaladimb.md#t02078). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02282

**Nultal Malfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Nultal_Malfoot.lua)

NPC candidates 67023

**Inputs** · hail / healing / glands

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Nultal_Malfoot.lua#L3) \[need healing / return skunk glands\] · Underfoot, healing, welcome, glands, return, power · request, greeting, question |
| event\_say · 4>5 | e.message:findi("healing") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Nultal_Malfoot.lua#L6) Underfoot, Three, attempt, tribute, wounds, coins, power · trade |
| event\_say · 4>7 | e.message:findi("healing") → otherwise | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Nultal_Malfoot.lua#L8) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_say · 10>11 | e.message:findi("glands") → player:GetFactionValue(NPC) \>= 100 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Nultal_Malfoot.lua#L12) cathedral, clerics, scribes, cleric, glands · request, gratitude |
| event\_say · 10>13 | e.message:findi("glands") → player:GetFactionValue(NPC) \>= 0 | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Nultal_Malfoot.lua#L14) Clerics, Underfoot, Master, Gunlok, Jure, directed, against, crusade, towards, assist |
| event\_say · 10>15 | e.message:findi("glands") → otherwise | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Nultal_Malfoot.lua#L16) Clerics, Underfoot, Dogs, approach, aviaks, member, ogres, dare · question |
| event\_trade · - | — | [L23 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Nultal_Malfoot.lua#L23) glands, scroll, scent, skunk, four |
| event\_trade · 25 | player:GetFactionValue(NPC) \>= 0 and gold 3 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Nultal_Malfoot.lua#L26) healed • CastSpell 17, player.ID, 0, 1 |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= 100 and Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 + Skunk Scent Gland #14030 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Nultal_Malfoot.lua#L29) Underfoot, cathedral, problem, cleric, scroll, useful · request, directions, gratitude, standing • Faction Clerics of Underfoot #227 5 • Faction Kazon Stormhammer #274 5 • Faction Miners Guild 249 #293 3 • QuestReward pool Spell: Cure Poison #15203 \| Spell: Fear #15229 \| Spell: Furor #15560 \| Spell: Gate #15036 \| Spell: Stun #15216 \| Spell: Reckless Strength #15215 · XP 5000 · coin 0c math.random(0,10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02283

**Priestess Ghalea** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Priestess_Ghalea.lua)

NPC candidates 67024

**Inputs** · hail / soil / candle

Source text matches [T02080](../../zones/kaladimb/t-kaladimb.md#t02080). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02284

**Ragunk Everhot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Ragunk_Everhot.lua)

NPC candidates 67032

**Inputs** · hail / armor / chainmail / platemail / brellium / infused sheet / strange temper / method

Source text matches [T02081](../../zones/kaladimb/t-kaladimb.md#t02081). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02285

**Tortuk Everhot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Tortuk_Everhot.lua)

NPC candidates 67080

**Inputs** · Hail / dwarven plate / brellium ore / battle shield

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Tortuk_Everhot.lua#L3) \[brellium ore / battle shields / dwarven plate\] · Everhot, Forges, Home, Kaladim, experienced, brellium, dwarven, shields, welcome · greeting |
| event\_say · 4 | e.message:findi("dwarven plate") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Tortuk_Everhot.lua#L5) Stormguard, Visors, Helms, Breastplates, Brell, successfully, appropriate, interested, gauntlets, pauldrons · directions, question |
| event\_say · 6 | e.message:findi("brellium ore") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Tortuk_Everhot.lua#L7) Brellium, Kaladim, Stormguard, Forge, resistance, standard, strength, tempered, dwarven |
| event\_say · 8 | e.message:findi("battle shield") | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Tortuk_Everhot.lua#L9) Don't, Stormguard, Forge, Brell's, soot-covered, faithfull, brellium, beneath, crafted |

## Q02286

**Trantor Everhot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Trantor_Everhot.lua)

NPC candidates 67033

**Inputs** · hail / dwarven wire / tumpy tonics / irontoe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Trantor_Everhot.lua#L5) \[dwarven wire\] · Irontoe's, Tumpy, Tonics, blueprints, calculate, formulae, between, dwarven · directions |
| event\_say · 6 | e.message:findi("dwarven wire") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Trantor_Everhot.lua#L7) \[Tumpy Tonics\] · Interested, Tumpy, Tonics, perfected, strength, dwarven, letting, problem · question |
| event\_say · 8 | e.message:findi("tumpy tonics") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Trantor_Everhot.lua#L9) Aaah, Tumpy, Tonics, Irontoe, Brigade, Since, Kaladim, Irontoe's, Faydwer, disbanded, created, decided, unknown, finest |
| event\_say · 10 | e.message:findi("irontoe") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Trantor_Everhot.lua#L11) Brigade, Irontoe, Tavern, Kaladim, looking, asking, arena, knows, it's · question |
| event\_trade · - | — | [L17 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Trantor_Everhot.lua#L17) question |
| event\_trade · 19 | Tumpy Tonic #12114 + Tumpy Tonic #12114 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Trantor_Everhot.lua#L20) Irontoe's, dwarven, sharing, tonics, ain't, spool · standing • Faction Storm Guard #312 1 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 1 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -1 • QuestReward Dwarven Wire #12111 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02287

**Usbak the Old** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladimb/Usbak_the_Old.lua)

NPC candidates 67089

**Inputs** · hail

Source text matches [T02084](../../zones/kaladimb/t-kaladimb.md#t02084). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

