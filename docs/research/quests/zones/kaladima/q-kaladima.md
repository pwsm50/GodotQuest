# South Kaladim · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Barrith the Brave](#q02215) · [Beno Targnarle](#q02216) · [Bronlor Lightblade](#q02217) · [Byzar Bloodforge](#q02218) · [Canloe Nusback](#q02219) · [Dirjadak Barbrawler](#q02220) · [Furtog Ogrebane](#q02221) · [Gretta Mottle](#q02222) · [Guard Adolar](#q02223) · [Guard Adolmer](#q02224) · [Guard Anathur](#q02225) · [Guard Badmer](#q02226) · [Guard Bobbin](#q02227) · [Guard Cardaff](#q02228) · [Guard Didek](#q02229) · [Guard Dinamin](#q02230) · [Guard Dinler](#q02231) · [Guard Gabbles](#q02232) · [Guard Hinolmer](#q02233) · [Guard Humkor](#q02234) · [Guard Humphet](#q02235) · [Guard Kathur](#q02236) · [Guard Kindor](#q02237) · [Guard Koranin](#q02238) · [Guard Ninadek](#q02239) · [Guard Ninaf](#q02240) · [Guard Stump](#q02241) · [Guard Tantan](#q02242) · [Hanamaf Darkfoam](#q02243) · [Hogunk Ventille](#q02244) · [Kalameky Darkfoam](#q02245) · [Kilam Oresinger](#q02246) · [King Kazon Stormhammer](#q02247) · [Soulbinder Torvald](#q02248) · [Tumpy Irontoe](#q02249) · [Vacto Molunel](#q02250)

## Q02215

**Barrith the Brave** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Barrith_the_Brave.lua)

NPC candidates 60046

**Inputs** · Hail

Source text matches [T02012](../../zones/kaladima/t-kaladima.md#t02012). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02216

**Beno Targnarle** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Beno_Targnarle.lua)

NPC candidates 60022

**Inputs** · hail / ponder / exterminate / metal / matter / eye / doran / irontoe / tumpy / trondle / mudtoes / crushbone orc / battle of busted skull

Source text matches [T02013](../../zones/kaladima/t-kaladima.md#t02013). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02217

**Bronlor Lightblade** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Bronlor_Lightblade.lua)

NPC candidates 60026

**Inputs** · hail / priest / green rascals / help / task / deliver / drinks

Source text matches [T02014](../../zones/kaladima/t-kaladima.md#t02014). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02218

**Byzar Bloodforge** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Byzar_Bloodforge.lua)

NPC candidates 60024

**Inputs** · hail / return goblin beads / Zarchoomi \| Corflunk / take a little trip / irontoe / tumpy / trondle / mudtoes / crushbone orc / battle of busted skull

Source text matches [T02015](../../zones/kaladima/t-kaladima.md#t02015). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02219

**Canloe Nusback** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Canloe_Nusback.lua)

NPC candidates 60020

**Inputs** · hail / ready to serve kaladim / crushbone orcs / trondle / mudtoes / irontoe / tumpy / battle of busted skull

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Canloe_Nusback.lua#L3) \[ready to serve Kaladim\] · Step, Kaladim, appeared, another, forward, warrior, always · question · variable |
| event\_say · 4 | e.message:findi("ready to serve kaladim") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Canloe_Nusback.lua#L5) \[Crushbone orcs\] · Faydwer, Seek, Crushbone, battlefields, legionnaire, cleansing, returned, shoulder · request, hunt, directions, gratitude |
| event\_say · 6 | e.message:findi("crushbone orcs") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Canloe_Nusback.lua#L7) \[Trondle Ogrebane\] · Crushbone, Trondle, Ogrebane, Speak, Furtog, Crushbones, strategists, military, warriors, brought, deadly |
| event\_say · 8 | e.message:findi("trondle") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Canloe_Nusback.lua#L9) \[Mudtoes\] · Trondle, Ogrebane, Mudtoes, Crushbone, Furtog, single-handedly, exterminated, legendary, recently, dwarven · request |
| event\_say · 10 | e.message:findi("mudtoes") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Canloe_Nusback.lua#L11) Mudtoes, Butcherblock, Mountains, Trondle, Ogrebane, insatiable, destroyed, somewhere, appetite, dwarves |
| event\_say · 12 | e.message:findi("irontoe") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Canloe_Nusback.lua#L13) Irontoe, Brigade, Drumpy, Kaladim, Stormguard, King, Kazon, Crushbone, Battle, Busted, Skull, warriors, mission, branch |
| event\_say · 14 | e.message:findi("tumpy") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Canloe_Nusback.lua#L15) Tumpy, Irontoe, Brigade, Whatever, Battle, Busted, Skull, frequent, memories, mention, leader, brave · request |
| event\_say · 16 | e.message:findi("battle of busted skull") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Canloe_Nusback.lua#L17) Battle, Busted, Skull, Crushbone, King, Kazon, Irontoe, Brigade, Irontoes, Kaladim, Tumpy, survivors, artifact, retrieve |
| event\_trade · - | — | [L25 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Canloe_Nusback.lua#L25) Certainly, legionnaires, legionnaire, difficult, another, battle · directions, gratitude |
| event\_trade · 29 | belt \> 0 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Canloe_Nusback.lua#L31) battlefield, continue, training, warrior, become • Faction Storm Guard #312 10 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 2 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -2 • QuestReward pool Small Buckler #9009 \| Small Tattered Skullcap #2113 \| Small Tattered Mask #2114 \| Small Tattered Gorget #2115 \| Small Patchwork Tunic #2116 \| Small Tattered Shoulderpads #2117 \| Small Patchwork Cloak #2118 \| Small Tattered Belt #2119 \| Small Patchwork Sleeves #2120 \| Small Tattered Wristbands #2121 \| Small Tattere |
| event\_trade · 42 | shoulder \> 0 | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Canloe_Nusback.lua#L44) Aha, Crushbone, Stormguard, legionnaire, becoming, creature, yourself, warrior · request • Faction Storm Guard #312 15 • Faction Kazon Stormhammer #274 2 • Faction Miners Guild 249 #293 2 • Faction Merchants of Kaladim #290 3 • Faction Craknek Warriors #232 -3 • QuestReward Turquoise #10017 · XP 29400 · coin 0c 0s 4g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02220

**Dirjadak Barbrawler** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua)

NPC candidates 60018

**Inputs** · hail / warrior / interested / ready / armguards / boots / bracer / breastplate / gauntlets / greaves / helm / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L4) \[warrior\] · Kaladim, Dirjadak, Barbrawler, Warlords, Brells, Army, However, Champion, Brell, champions, exciting, nowadays, training, warrior · greeting, question · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("warrior") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L6) \[interested\] · Excellent, Aye, Champion, Kaladim, Axebringers, Platemail, Armor, instructions, interested, beginning, crafting, training · question · variable |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("interested") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L8) \[ready\] · Dats, First, Dusty, Mail, Assembly, Kit, Butcherblock, Mountains, Kaladim, surroundings, collecting, quantities, different, materials · request • SummonCursorItem Dusty Mail Assembly Kit #17247 |
| event\_say · 2>11 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L12) \[Helm / Bracer / Armguards / Boots / Greaves / Gauntlets / Breastplate\] · Glad, Aye, Axebringers, Platemail, Helm, Bracer, Armguards, Boots, Greaves, Gauntlets, Breastplate, necessary, crafting, material · request |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguards") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L14) 2, Bricks, Crude, Bronze, Giant, Scarab, Claw, 1, Torch, Armguards, Axebringer, assembly, material, combine • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 2>17 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boots") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L18) 3, Bricks, Crude, Bronze, 1, Skunk, Eye, Water, Flask, Boots, Axebringer, assembly, material, combine • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L22) 1, Bricks, Crude, Bronze, Scarab, Carapace, Giant, Bat, Fur, White, Wine, Bracer, Axebringer, assembly • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L26) \[favor\] · 5, Bricks, Crude, Bronze, 1, Glyndas, Tongue, Pristine, Forest, Drakeling, Scale, Golden, Bandit, Tooth • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 2>29 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlets") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L30) 3, Bricks, Crude, Bronze, 1, Chunk, Meat, Giant, Scarab, Eye, Cracked, Carapace, Gauntlets, Axebringer • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greaves") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L34) 4, Bricks, Crude, Bronze, 1, Skunk, Scent, Gland, Giant, Scarab, Egg, Sack, Small, Lantern • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 2>37 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L38) 2, Bricks, Crude, Bronze, 1, Aviak, Chick, Talon, Spider, Leg, Fishing, Bait, Helm, Axebringer • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 2>41 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("favor") | [L42 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L42) Ale, While, Har, Anyways, 2, Pristine, Krag, Claws, Brells, battlemaster, mountains, somewhere, grateful, evening · request, directions, gratitude, standing |
| event\_trade · 50 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Pristine Krag Claw #28064 + Pristine Krag Claw #28064 + Dirjadak\`s Chipped Stein #28063 | [L51 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Dirjadak_Barbrawler.lua#L51) Brell, Gem, Etched, Battle, Axe, Aye, adventures, gem-etched, warrior, indeed, surely · request • Faction Storm Guard #312 20 • Faction Kazon Stormhammer #274 3 • Faction Miners Guild 249 #293 3 • Faction Merchants of Kaladim #290 5 • Faction Craknek Warriors #232 -5 • QuestReward Gem-Etched Battle Axe #26076 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02221

**Furtog Ogrebane** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Furtog_Ogrebane.lua)

NPC candidates 60023

**Inputs** · hail / mudtoes \| searching / trondle / searching / irontoe / tumpy / crushbone orc / battle of busted skull

Source text matches [T02018](../../zones/kaladima/t-kaladima.md#t02018). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02222

**Gretta Mottle** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Gretta_Mottle.lua)

NPC candidates 60000

**Inputs** · Hail / help.\* bake / bake muffins / fetch.\* bread

Source text matches [T02019](../../zones/kaladima/t-kaladima.md#t02019). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02223

**Guard Adolar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Adolar.lua)

NPC candidates 60017

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02020](../../zones/kaladima/t-kaladima.md#t02020). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02224

**Guard Adolmer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Adolmer.lua)

NPC candidates 60054

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02021](../../zones/kaladima/t-kaladima.md#t02021). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02225

**Guard Anathur** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Anathur.lua)

NPC candidates 60063

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02022](../../zones/kaladima/t-kaladima.md#t02022). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02226

**Guard Badmer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Badmer.lua)

NPC candidates 60010

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02023](../../zones/kaladima/t-kaladima.md#t02023). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02227

**Guard Bobbin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Bobbin.lua)

NPC candidates 60058

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02024](../../zones/kaladima/t-kaladima.md#t02024). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02228

**Guard Cardaff** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Cardaff.lua)

NPC candidates 60068

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02025](../../zones/kaladima/t-kaladima.md#t02025). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02229

**Guard Didek** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Didek.lua)

NPC candidates 60059

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02026](../../zones/kaladima/t-kaladima.md#t02026). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02230

**Guard Dinamin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Dinamin.lua)

NPC candidates 60053

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02027](../../zones/kaladima/t-kaladima.md#t02027). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02231

**Guard Dinler** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Dinler.lua)

NPC candidates 60064

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02028](../../zones/kaladima/t-kaladima.md#t02028). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02232

**Guard Gabbles** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Gabbles.lua)

NPC candidates 60066

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02029](../../zones/kaladima/t-kaladima.md#t02029). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02233

**Guard Hinolmer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Hinolmer.lua)

NPC candidates 60028

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02030](../../zones/kaladima/t-kaladima.md#t02030). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02234

**Guard Humkor** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Humkor.lua)

NPC candidates 60065

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02031](../../zones/kaladima/t-kaladima.md#t02031). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02235

**Guard Humphet** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Humphet.lua)

NPC candidates 60061

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02032](../../zones/kaladima/t-kaladima.md#t02032). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02236

**Guard Kathur** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Kathur.lua)

NPC candidates 60052

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02033](../../zones/kaladima/t-kaladima.md#t02033). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02237

**Guard Kindor** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Kindor.lua)

NPC candidates 60013

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02034](../../zones/kaladima/t-kaladima.md#t02034). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02238

**Guard Koranin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Koranin.lua)

NPC candidates 60056

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02035](../../zones/kaladima/t-kaladima.md#t02035). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02239

**Guard Ninadek** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Ninadek.lua)

NPC candidates 60009

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02036](../../zones/kaladima/t-kaladima.md#t02036). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02240

**Guard Ninaf** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Ninaf.lua)

NPC candidates 60060

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02037](../../zones/kaladima/t-kaladima.md#t02037). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02241

**Guard Stump** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Stump.lua)

NPC candidates 60067

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02038](../../zones/kaladima/t-kaladima.md#t02038). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02242

**Guard Tantan** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Guard_Tantan.lua)

NPC candidates 60003

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

Source text matches [T02039](../../zones/kaladima/t-kaladima.md#t02039). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02243

**Hanamaf Darkfoam** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Hanamaf_Darkfoam.lua)

NPC candidates 60075

**Inputs** · Hail

Source text matches [T02040](../../zones/kaladima/t-kaladima.md#t02040). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02244

**Hogunk Ventille** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Hogunk_Ventille.lua)

NPC candidates 60021

**Inputs** · Hail / i am a warrior of the stormguard / i follow another guild / irontoe / tumpy / trondle / mudtoes / crushbone orc / battle of busted skull

Source text matches [T02041](../../zones/kaladima/t-kaladima.md#t02041). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02245

**Kalameky Darkfoam** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Kalameky_Darkfoam.lua)

NPC candidates 60078

Source text matches [T02042](../../zones/kaladima/t-kaladima.md#t02042). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02246

**Kilam Oresinger** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Kilam_Oresinger.lua)

NPC candidates 60001

**Inputs** · Hail / mail \| deliver \| Kelethin / interested / deliver \| Kelethin

Source text matches [T02043](../../zones/kaladima/t-kaladima.md#t02043). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02247

**King Kazon Stormhammer** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/King_Kazon_Stormhammer.lua)

NPC candidates 60007

Source text matches [T02044](../../zones/kaladima/t-kaladima.md#t02044). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02248

**Soulbinder Torvald** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Soulbinder_Torvald.lua)

NPC candidates 60047

**Inputs** · Hail / bind my soul

Source text matches [T02045](../../zones/kaladima/t-kaladima.md#t02045). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02249

**Tumpy Irontoe** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Tumpy_Irontoe.lua)

NPC candidates 60011

**Inputs** · hail / tumpy tonic / trumpy / drumpy \| crumpy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Tumpy_Irontoe.lua#L3) Irontoe's, Oggok, Maybe, anything, watering, looking, special, welcome · greeting |
| event\_say · 4 | e.message:findi("tumpy tonic") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Tumpy_Irontoe.lua#L5) Tumpy, Tonic, Ocean, Tears, bought, island, chain, flask, kiola · question |
| event\_say · 6 | e.message:findi("trumpy") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Tumpy_Irontoe.lua#L7) Trumpy, Irontoe, Brigade, Last, Qeynos, drinking, members, heard, ages, both · standing |
| event\_say · 8 | e.message:findi("drumpy") or e.message:findi("crumpy") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Tumpy_Irontoe.lua#L9) Sounds, Irontoe, Brigade, days, hope, okay, pals |
| event\_trade · - | — | [L15 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Tumpy_Irontoe.lua#L15) Okay, ingredients · question |
| event\_trade · 17 | Kiola Nut #13340 + Water Flask #13006 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Tumpy_Irontoe.lua#L18) Tumpy, Tonic, Don't, drink, fast • QuestReward Tumpy Tonic #12114 · XP 10 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02250

**Vacto Molunel** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kaladima/Vacto_Molunel.lua)

NPC candidates 60019

**Inputs** · Hail / rare talent / scarab helms / scarab breastplates / scarab boots / irontoe / tumpy / trondle / mudtoes / crushbone orc / battle of busted skull

Source text matches [T02047](../../zones/kaladima/t-kaladima.md#t02047). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

