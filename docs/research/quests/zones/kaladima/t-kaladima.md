# South Kaladim · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Barrith the Brave](#t02012) · [Beno Targnarle](#t02013) · [Bronlor Lightblade](#t02014) · [Byzar Bloodforge](#t02015) · [Canloe Nusback](#t02016) · [Dirjadak Barbrawler](#t02017) · [Furtog Ogrebane](#t02018) · [Gretta Mottle](#t02019) · [Guard Adolar](#t02020) · [Guard Adolmer](#t02021) · [Guard Anathur](#t02022) · [Guard Badmer](#t02023) · [Guard Bobbin](#t02024) · [Guard Cardaff](#t02025) · [Guard Didek](#t02026) · [Guard Dinamin](#t02027) · [Guard Dinler](#t02028) · [Guard Gabbles](#t02029) · [Guard Hinolmer](#t02030) · [Guard Humkor](#t02031) · [Guard Humphet](#t02032) · [Guard Kathur](#t02033) · [Guard Kindor](#t02034) · [Guard Koranin](#t02035) · [Guard Ninadek](#t02036) · [Guard Ninaf](#t02037) · [Guard Stump](#t02038) · [Guard Tantan](#t02039) · [Hanamaf Darkfoam](#t02040) · [Hogunk Ventille](#t02041) · [Kalameky Darkfoam](#t02042) · [Kilam Oresinger](#t02043) · [King Kazon Stormhammer](#t02044) · [Soulbinder Torvald](#t02045) · [Tumpy Irontoe](#t02046) · [Vacto Molunel](#t02047)

## T02012

**Barrith the Brave** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Barrith_the_Brave.lua)

NPC candidates 60046

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Barrith_the_Brave.lua#L3) Tis, Alas, Barrith, Brave, searchin', surprise, thinkin', cannae, havin' · standing · variable |

## T02013

**Beno Targnarle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua)

NPC candidates 60022

**Inputs** · hail / ponder / exterminate / metal / matter / eye / doran / irontoe / tumpy / trondle / mudtoes / crushbone orc / battle of busted skull

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L3) \[ponder\] · Step, conversing, adventure, entered, afraid, others · variable |
| event\_say · 4>5 | e.message:findi("ponder") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L6) \[exterminate the rats\] · Hmm, Maybe, Furtog, exterminate, assistance, everyone's, instructed, business · question |
| event\_say · 4>7 | e.message:findi("ponder") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L8) Prove, Stormguard, Master, Canloe, yourself, assist, worth, show, talk |
| event\_say · 4>9 | e.message:findi("ponder") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L10) Stormguard, shifty, ally, eyes |
| event\_say · 12>13 | e.message:findi("exterminate") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L14) \[metal rat\] · returned, lookout, reward, every, giant · gratitude |
| event\_say · 12>15 | e.message:findi("exterminate") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L16) Prove, Stormguard, Master, Canloe, yourself, assist, worth, show, talk |
| event\_say · 12>17 | e.message:findi("exterminate") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L18) Stormguard, shifty, ally, eyes |
| event\_say · 20>21 | e.message:findi("metal") → player:GetFactionValue(NPC) \>= 100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L22) Kaladim, Tumpy, Tonics, Furtog, obtained, carcass, reports, thought, having · request, gratitude |
| event\_say · 20>23 | e.message:findi("metal") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L24) Prove, Stormguard, Master, Canloe, yourself, assist, worth, show, talk |
| event\_say · 20>25 | e.message:findi("metal") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L26) Stormguard, shifty, ally, eyes |
| event\_say · 28>29 | e.message:findi("matter") → player:GetFactionValue(NPC) \>= 100 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L30) \[Eye of Stormhammer\] · Someone, Eye, Stormhammer, Antonica, Highpass, Hold, Kaladim, apprehensive, extradition, arranged, feeling, journey · request, directions · variable • SummonCursorItem A Sealed Note #18935 |
| event\_say · 28>32 | e.message:findi("matter") → player:GetFactionValue(NPC) \>= 0 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L33) Prove, Stormguard, Master, Canloe, yourself, assist, worth, show, talk |
| event\_say · 28>34 | e.message:findi("matter") → otherwise | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L35) Stormguard, shifty, ally, eyes |
| event\_say · 37>38 | e.message:findi("eye") → player:GetFactionValue(NPC) \>= 0 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L39) \[important Stormguard matter\] · Kazon, Stormhammer, Butcherblock, 2995, Stormguard, encrusted, important, remaining, involved, statue's |
| event\_say · 37>40 | e.message:findi("eye") → otherwise | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L41) Stormguard, shifty, ally, eyes |
| event\_say · 43>44 | e.message:findi("doran") → player:GetFactionValue(NPC) \>= 0 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L45) Doran, Ocean, Tears, beautiful, maidens, resides, filled, island |
| event\_say · 43>46 | e.message:findi("doran") → otherwise | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L47) Stormguard, shifty, ally, eyes |
| event\_say · 49 | e.message:findi("irontoe") | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L50) Irontoe, Brigade, Drumpy, Kaladim, Stormguard, King, Kazon, Crushbone, Battle, Busted, Skull, warriors, mission, branch |
| event\_say · 51 | e.message:findi("tumpy") | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L52) Tumpy, Irontoe, Brigade, Whatever, Battle, Busted, Skull, frequent, memories, mention, leader, brave · request |
| event\_say · 53 | e.message:findi("trondle") | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L54) \[Mudtoes\] · Trondle, Ogrebane, Mudtoes, Crushbone, Furtog, single-handedly, exterminated, legendary, recently, dwarven · request |
| event\_say · 55 | e.message:findi("mudtoes") | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L56) Mudtoes, Butcherblock, Mountains, Trondle, Ogrebane, insatiable, destroyed, somewhere, appetite, dwarves |
| event\_say · 57 | e.message:findi("crushbone orc") | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L58) \[Trondle Ogrebane\] · Crushbone, Trondle, Ogrebane, Speak, Furtog, Crushbones, strategists, military, warriors, brought, deadly |
| event\_say · 59 | e.message:findi("battle of busted skull") | [L60 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L60) Battle, Busted, Skull, Crushbone, King, Kazon, Irontoe, Brigade, Irontoes, Kaladim, Tumpy, survivors, artifact, retrieve |
| event\_trade · - | — | [L67 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L67) require, giant, pelts, four, work |
| event\_trade · 69 | player:GetFactionValue(NPC) \>= 100 and Giant Rat Pelt #13054 + Giant Rat Pelt #13054 + Giant Rat Pelt #13054 + Giant Rat Pelt #13054 | [L70 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L70) \[metal rat\] · Soon, Kaladim's, exterminator, resident, lookout, reward, metal · gratitude • Faction Storm Guard #312 10 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 1 • Faction Merchants of Kaladim #290 2 • Faction Craknek Warriors #232 -2 • QuestReward pool Dwarven Ale #13036 \| Rat Pelt Cape #1051 \| Small Lantern #13003 \| Torch #13002 \| Malachite #10015 \| Bandages #13009 · XP 4200 · coin 0c 0s math.random(5)g 0p |
| event\_trade · 77 | player:GetFactionValue(NPC) \>= 100 and Scrap Metal #13282 | [L78 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L78) \[Doran Vargnus / important Stormguard matter\] · Doran, Vargnus, Stormguard, blacksmith, important, destroy, monster, service · request, hunt, directions, gratitude • Faction Storm Guard #312 20 • Faction Kazon Stormhammer #274 3 • Faction Miners Guild 249 #293 3 • Faction Merchants of Kaladim #290 5 • Faction Craknek Warriors #232 -5 • QuestReward Knight #13995 · XP 5000 · coin math.random(10)c 0s 0g 0p |
| event\_trade · 85 | player:GetFactionValue(NPC) \>= 100 and Eye of Stormhammer #13321 | [L87 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Beno_Targnarle.lua#L87) You've, requires, managed, similar, effort, return · request, hunt, gratitude · variable • Faction Storm Guard #312 20 • Faction Kazon Stormhammer #274 3 • Faction Miners Guild 249 #293 3 • Faction Merchants of Kaladim #290 5 • Faction Craknek Warriors #232 -5 • QuestReward Avenger Battle Axe #5415 · XP 5000 · coin math.random(5)c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02014

**Bronlor Lightblade** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Bronlor_Lightblade.lua)

NPC candidates 60026

**Inputs** · hail / priest / green rascals / help / task / deliver / drinks

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Bronlor_Lightblade.lua#L4) \[priest\] · Allo, Brell, Serilis, administer, guidance, against, mission, nothing · question · variable |
| event\_say · 5 | e.message:findi("priest") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Bronlor_Lightblade.lua#L7) \[green rascals\] · training, problem, rascals, assist, nothin · variable |
| event\_say · 8 | e.message:findi("green rascals") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Bronlor_Lightblade.lua#L10) \[help\] · invaders, planning, finding, goblins, slaying · conflict, question |
| event\_say · 11 | e.message:findi("help") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Bronlor_Lightblade.lua#L13) Dats, described, fighting, caliber, goblins, haulted · request, conflict · variable |
| event\_say · 14 | e.message:findi("task") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Bronlor_Lightblade.lua#L16) \[deliver\] · Taldrik, Oasis, Although, excellent, impressed, deliver, goblins, heading · request, question · variable |
| event\_say · 17 | e.message:findi("deliver") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Bronlor_Lightblade.lua#L19) \[drinks\] · Fantastic, Taldrik, favorite, whereber, drinks, grumpy, knew · request · variable • SummonCursorItem A Note To Taldrik #2429 |
| event\_say · 22 | e.message:findi("drinks") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Bronlor_Lightblade.lua#L24) Taldriks, Elven, Freeport, Dwarven, correctly, favorites, continue, remembur, training · request |
| event\_trade · 31 | Enraged Goblin Beads #2396 + Enraged Goblin Beads #2396 + Enraged Goblin Beads #2396 + Enraged Goblin Beads #2396 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Bronlor_Lightblade.lua#L33) \[task\] · Bloodforge, Brigade, God, mountains, devotion, goblins, salutes, helped · request, standing · variable • Faction Clerics of Underfoot #227 5 • Faction Kazon Stormhammer #274 5 • Faction Miners Guild 249 #293 3 • QuestReward Initiate Symbol of Brell Serilis #1430 · XP 25 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02015

**Byzar Bloodforge** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua)

NPC candidates 60024

**Inputs** · hail / return goblin beads / Zarchoomi \| Corflunk / take a little trip / irontoe / tumpy / trondle / mudtoes / crushbone orc / battle of busted skull

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L6) \[return goblin beads\] · State, business, chitchat, goblin, return, beads · request, question |
| event\_say · 7 | e.message:findi("return goblin beads") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L8) Runnyeye, Warbeads, equipment, armory, return, reward, least · request, gratitude |
| event\_say · 9 | e.message:findi("Zarchoomi") or e.message:findi("Corflunk") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L10) Zarchoomi, Corflunk, greatly, heads, heard, names, ogres · trade |
| event\_say · 11>12 | e.message:findi("take a little trip") → player:GetFactionValue(NPC) \>= 100 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L13) Trumpy, Irontoe, Brigade, Bloodforge, whereabouts, disgraced, honorary, defunct, engaged · request, directions |
| event\_say · 11>14 | e.message:findi("take a little trip") → player:GetFactionValue(NPC) \>= 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L15) Prove, Stormguard, Master, Canloe, yourself, assist, worth, show, talk |
| event\_say · 11>16 | e.message:findi("take a little trip") → otherwise | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L17) Stormguard, shifty, ally, eyes |
| event\_say · 19 | e.message:findi("irontoe") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L20) Irontoe, Brigade, Drumpy, Kaladim, Stormguard, King, Kazon, Crushbone, Battle, Busted, Skull, warriors, mission, branch |
| event\_say · 21 | e.message:findi("tumpy") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L22) Tumpy, Irontoe, Brigade, Whatever, Battle, Busted, Skull, frequent, memories, mention, leader, brave · request |
| event\_say · 23 | e.message:findi("trondle") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L24) \[Mudtoes\] · Trondle, Ogrebane, Mudtoes, Crushbone, Furtog, single-handedly, exterminated, legendary, recently, dwarven · request |
| event\_say · 25 | e.message:findi("mudtoes") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L26) Mudtoes, Butcherblock, Mountains, Trondle, Ogrebane, insatiable, destroyed, somewhere, appetite, dwarves |
| event\_say · 27 | e.message:findi("crushbone orc") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L28) \[Trondle Ogrebane\] · Crushbone, Trondle, Ogrebane, Speak, Furtog, Crushbones, strategists, military, warriors, brought, deadly |
| event\_say · 29 | e.message:findi("battle of busted skull") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L30) Battle, Busted, Skull, Crushbone, King, Kazon, Irontoe, Brigade, Irontoes, Kaladim, Tumpy, survivors, artifact, retrieve |
| event\_trade · - | — | [L36 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L36) Corflunk, Zarchoomi, called, heads, both · question |
| event\_trade · 38 | RunnyEye Warbeads #13931 + RunnyEye Warbeads #13931 + RunnyEye Warbeads #13931 + RunnyEye Warbeads #13931 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L39) Kaladim, yourself, finally, nothing, warrior, defend · request, gratitude • Faction Storm Guard #312 5 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 1 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -1 • QuestReward pool Small Tattered Skullcap #2113 \| Small Tattered Mask #2114 \| Small Tattered Gorget #2115 \| Small Patchwork Tunic #2116 \| Small Tattered Shoulderpads #2117 \| Small Patchwork Cloak #2118 \| Small Tattered Belt #2119 \| Small Patchwork Sleeves #2120 \| Small Tattered Wristbands #2121 \| Small Tattered Gloves #2122 · XP 10 |
| event\_trade · 46 | player:GetFactionValue(NPC) \>= -100 and Ogre Head #13741 + Ogre Head #13740 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L47) \[take a little trip\] · Bloodforge, Brigade, underestimated, material, warrior, little, reward · gratitude, question • Faction Storm Guard #312 20 • Faction Kazon Stormhammer #274 3 • Faction Miners Guild 249 #293 3 • Faction Merchants of Kaladim #290 5 • Faction Craknek Warriors #232 -5 • QuestReward pool Bloodforge Helm #3090 \| Bloodforge Mail #3091 \| Bloodforge Armplates #3092 \| Bloodforge Bracers #3093 \| Bloodforge Gauntlets #3094 \| Bloodforge Legplates #3095 \| Bloodforge Boots #3096 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 54 | player:GetFactionValue(NPC) \>= 100 and Dwarf Head #12136 | [L55 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Byzar_Bloodforge.lua#L55) Bloodforge, Brigade, happiness, brings, hammer, moment, alone · request, conflict • Faction Storm Guard #312 5 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 1 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -1 • QuestReward Bloodforge Hammer #13314 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02016

**Canloe Nusback** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Canloe_Nusback.lua)

NPC candidates 60020

**Inputs** · hail / ready to serve kaladim / crushbone orcs / trondle / mudtoes / irontoe / tumpy / battle of busted skull

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Canloe_Nusback.lua#L3) \[ready to serve Kaladim\] · Step, Kaladim, appeared, another, forward, warrior, always · question · variable |
| event\_say · 4 | e.message:findi("ready to serve kaladim") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Canloe_Nusback.lua#L5) \[Crushbone orcs\] · Faydwer, Seek, Crushbone, battlefields, legionnaire, cleansing, returned, shoulder · request, hunt, directions, gratitude |
| event\_say · 6 | e.message:findi("crushbone orcs") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Canloe_Nusback.lua#L7) \[Trondle Ogrebane\] · Crushbone, Trondle, Ogrebane, Speak, Furtog, Crushbones, strategists, military, warriors, brought, deadly |
| event\_say · 8 | e.message:findi("trondle") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Canloe_Nusback.lua#L9) \[Mudtoes\] · Trondle, Ogrebane, Mudtoes, Crushbone, Furtog, single-handedly, exterminated, legendary, recently, dwarven · request |
| event\_say · 10 | e.message:findi("mudtoes") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Canloe_Nusback.lua#L11) Mudtoes, Butcherblock, Mountains, Trondle, Ogrebane, insatiable, destroyed, somewhere, appetite, dwarves |
| event\_say · 12 | e.message:findi("irontoe") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Canloe_Nusback.lua#L13) Irontoe, Brigade, Drumpy, Kaladim, Stormguard, King, Kazon, Crushbone, Battle, Busted, Skull, warriors, mission, branch |
| event\_say · 14 | e.message:findi("tumpy") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Canloe_Nusback.lua#L15) Tumpy, Irontoe, Brigade, Whatever, Battle, Busted, Skull, frequent, memories, mention, leader, brave · request |
| event\_say · 16 | e.message:findi("battle of busted skull") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Canloe_Nusback.lua#L17) Battle, Busted, Skull, Crushbone, King, Kazon, Irontoe, Brigade, Irontoes, Kaladim, Tumpy, survivors, artifact, retrieve |
| event\_trade · - | — | [L25 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Canloe_Nusback.lua#L25) Certainly, legionnaires, legionnaire, difficult, another, battle · directions, gratitude |
| event\_trade · 29 | belt \> 0 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Canloe_Nusback.lua#L31) battlefield, continue, training, warrior, become • Faction Storm Guard #312 10 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 2 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -2 • QuestReward pool Small Buckler #9009 \| Small Tattered Skullcap #2113 \| Small Tattered Mask #2114 \| Small Tattered Gorget #2115 \| Small Patchwork Tunic #2116 \| Small Tattered Shoulderpads #2117 \| Small Patchwork Cloak #2118 \| Small Tattered Belt #2119 \| Small Patchwork Sleeves #2120 \| Small Tattered Wristbands #2121 \| Small Tattere |
| event\_trade · 42 | shoulder \> 0 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Canloe_Nusback.lua#L44) Aha, Crushbone, Stormguard, legionnaire, becoming, creature, yourself, warrior · request • Faction Storm Guard #312 15 • Faction Kazon Stormhammer #274 2 • Faction Miners Guild 249 #293 2 • Faction Merchants of Kaladim #290 3 • Faction Craknek Warriors #232 -3 • QuestReward Turquoise #10017 · XP 29400 · coin 0c 0s 4g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02017

**Dirjadak Barbrawler** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua)

NPC candidates 60018

**Inputs** · hail / warrior / interested / ready / armguards / boots / bracer / breastplate / gauntlets / greaves / helm / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L3) \[warrior\] · Kaladim, Dirjadak, Barbrawler, Warlords, Brells, Army, However, Champion, Brell, champions, exciting, nowadays, training, warrior · greeting, question · variable |
| event\_say · 4 | e.message:findi("warrior") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L5) \[interested\] · Excellent, Aye, Champion, Kaladim, Axebringers, Platemail, Armor, instructions, interested, beginning, crafting, training · question · variable |
| event\_say · 6 | e.message:findi("interested") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L7) \[ready\] · Dats, First, Dusty, Mail, Assembly, Kit, Butcherblock, Mountains, Kaladim, surroundings, collecting, quantities, different, materials · request • SummonCursorItem Dusty Mail Assembly Kit #17247 |
| event\_say · 10 | e.message:findi("ready") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L11) \[Helm / Bracer / Armguards / Boots / Greaves / Gauntlets / Breastplate\] · Glad, Aye, Axebringers, Platemail, Helm, Bracer, Armguards, Boots, Greaves, Gauntlets, Breastplate, necessary, crafting, material · request |
| event\_say · 12 | e.message:findi("armguards") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L13) 2, Bricks, Crude, Bronze, Giant, Scarab, Claw, 1, Torch, Armguards, Axebringer, assembly, material, combine • SummonCursorItem Crude Vambrace Mold #19635 |
| event\_say · 16 | e.message:findi("boots") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L17) 3, Bricks, Crude, Bronze, 1, Skunk, Eye, Water, Flask, Boots, Axebringer, assembly, material, combine • SummonCursorItem Crude Boot Mold #19634 |
| event\_say · 20 | e.message:findi("bracer") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L21) 1, Bricks, Crude, Bronze, Scarab, Carapace, Giant, Bat, Fur, White, Wine, Bracer, Axebringer, assembly • SummonCursorItem Crude Bracer Mold #19632 |
| event\_say · 24 | e.message:findi("breastplate") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L25) \[favor\] · 5, Bricks, Crude, Bronze, 1, Glyndas, Tongue, Pristine, Forest, Drakeling, Scale, Golden, Bandit, Tooth • SummonCursorItem Crude Breastplate Mold #19637 |
| event\_say · 28 | e.message:findi("gauntlets") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L29) 3, Bricks, Crude, Bronze, 1, Chunk, Meat, Giant, Scarab, Eye, Cracked, Carapace, Gauntlets, Axebringer • SummonCursorItem Crude Gauntlets Mold #19633 |
| event\_say · 32 | e.message:findi("greaves") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L33) 4, Bricks, Crude, Bronze, 1, Skunk, Scent, Gland, Giant, Scarab, Egg, Sack, Small, Lantern • SummonCursorItem Crude Greaves Mold #19636 |
| event\_say · 36 | e.message:findi("helm") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L37) 2, Bricks, Crude, Bronze, 1, Aviak, Chick, Talon, Spider, Leg, Fishing, Bait, Helm, Axebringer • SummonCursorItem Crude Helm Mold #19631 |
| event\_say · 40 | e.message:findi("favor") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L41) Ale, While, Har, Anyways, 2, Pristine, Krag, Claws, Brells, battlemaster, mountains, somewhere, grateful, evening · request, directions, gratitude, standing |
| event\_trade · 47 | Pristine Krag Claw #28064 + Pristine Krag Claw #28064 + Dirjadak\`s Chipped Stein #28063 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Dirjadak_Barbrawler.lua#L48) Brell, Gem, Etched, Battle, Axe, Aye, adventures, gem-etched, warrior, indeed, surely · request • Faction Storm Guard #312 20 • Faction Kazon Stormhammer #274 3 • Faction Miners Guild 249 #293 3 • Faction Merchants of Kaladim #290 5 • Faction Craknek Warriors #232 -5 • QuestReward Gem-Etched Battle Axe #26076 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02018

**Furtog Ogrebane** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Furtog_Ogrebane.lua)

NPC candidates 60023

**Inputs** · hail / mudtoes \| searching / trondle / searching / irontoe / tumpy / crushbone orc / battle of busted skull

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Furtog_Ogrebane.lua#L3) \[Mudtoes\] · Stormguard, Hall, Captain, Furtog, Ogrebane, Trondle, Mudtoes, Kaladim, descendant, legendary, surviving, trainers, welcome · greeting · variable |
| event\_say · 4 | e.message:findi("mudtoes") and not e.message:findi("searching") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Furtog_Ogrebane.lua#L5) \[Trondle / searching for the Mudtoes\] · Mudtoes, Trondle, Mudtoe, disturbing, destroyed, searching, surviving, perform · question |
| event\_say · 6 | e.message:findi("trondle") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Furtog_Ogrebane.lua#L7) Trondle, Mudtoes, Crushbone, Kaladim, Canloe, Nusback, Say, trainer, father, killed, remain, slayer |
| event\_say · 8 | e.message:findi("searching") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Furtog_Ogrebane.lua#L9) \[Mudtoe\] · Mudtoe, Butcherblock, Mudtoes, persistent, remaining, slaughter, survived, return · request, directions |
| event\_say · 10 | e.message:findi("irontoe") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Furtog_Ogrebane.lua#L11) Irontoe, Brigade, Drumpy, Kaladim, Stormguard, King, Kazon, Crushbone, Battle, Busted, Skull, warriors, mission, branch |
| event\_say · 12 | e.message:findi("tumpy") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Furtog_Ogrebane.lua#L13) Tumpy, Irontoe, Brigade, Whatever, Battle, Busted, Skull, frequent, memories, mention, leader, brave · request |
| event\_say · 14 | e.message:findi("crushbone orc") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Furtog_Ogrebane.lua#L15) \[Trondle Ogrebane\] · Crushbone, Trondle, Ogrebane, Speak, Furtog, Crushbones, strategists, military, warriors, brought, deadly |
| event\_say · 16 | e.message:findi("battle of busted skull") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Furtog_Ogrebane.lua#L17) Battle, Busted, Skull, Crushbone, King, Kazon, Irontoe, Brigade, Irontoes, Kaladim, Tumpy, survivors, artifact, retrieve |
| event\_trade · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Furtog_Ogrebane.lua#L23) Mudtoe, Ocean, Tears, another, reports, island, chain, heads |
| event\_trade · 25 | Recruitment Letter #18766 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Furtog_Ogrebane.lua#L26) Stormguard, Hall, Furtog, Ogrebane, Captain, Guard, King, Kazon, fearless, training, protect, warrior, welcome · greeting • Faction Storm Guard #312 100 • Faction Kazon Stormhammer #274 15 • Faction Miners Guild 249 #293 15 • Faction Merchants of Kaladim #290 25 • Faction Craknek Warriors #232 -25 • QuestReward Dirt Stained Tunic\* #13515 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 33 | Ogre Head #13316 + Ogre Head #13317 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Furtog_Ogrebane.lua#L34) Finally, Mudtoe, Kaladim, exterminated, completed, father's, captain, called · request, gratitude • Faction Storm Guard #312 50 • Faction Kazon Stormhammer #274 7 • Faction Miners Guild 249 #293 7 • Faction Merchants of Kaladim #290 12 • Faction Craknek Warriors #232 -12 • QuestReward Ogre War Maul #6302 · XP 250 · coin 0c math.random(10)s math.random(10)g math.random(3)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02019

**Gretta Mottle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Gretta_Mottle.lua)

NPC candidates 60000

**Inputs** · Hail / help.\* bake / bake muffins / fetch.\* bread

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Gretta_Mottle.lua#L3) \[help to bake\] · Gretta, Mottle, Tumpy, Unfortunately, Plains, Karana, Because, Buggle, Hehe, Meat, Pie, establishment, corruptin', assistant · greeting, trade · variable |
| event\_say · 4 | e.message:findi("help.\* bake") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Gretta_Mottle.lua#L5) \[bake muffins / fetch some bread\] · Glad, thinkin', helpin', muffins, bread, fetch · request, question |
| event\_say · 6 | e.message:findi("bake muffins") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Gretta_Mottle.lua#L7) Muffin, Crate, Muffins, freshly, bakin', become, baked, stale · request • SummonCursorItem Muffin Crate #17881 |
| event\_say · 9 | e.message:findi("fetch.\* bread") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Gretta_Mottle.lua#L10) Jarlen, Meadowgreen, Plains, Karana, southern, almost, loaves, though, travel · directions |
| event\_trade · 17 | Full Muffin Crate #1839 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Gretta_Mottle.lua#L18) Mmm, payment, smells, aroma, baker, bakin · request • Faction Merchants of Kaladim #290 2 • Faction Storm Guard #312 1 • Faction Miners Guild 628 #322 -1 • Faction Miners Guild 249 #293 1 • Faction Kazon Stormhammer #274 1 • QuestReward gold math.random(5,8) · exp 500 |
| event\_trade · 25 | Bag of Bread Loaves #1838 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Gretta_Mottle.lua#L26) actually, payment, service, accept, kindly · request, gratitude, question • Faction Merchants of Kaladim #290 4 • Faction Storm Guard #312 1 • Faction Miners Guild 628 #322 -1 • Faction Miners Guild 249 #293 1 • Faction Kazon Stormhammer #274 1 • QuestReward gold math.random(5,8) · platinum math.random(1,2) · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02020

**Guard Adolar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua)

NPC candidates 60017

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolar.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02021

**Guard Adolmer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua)

NPC candidates 60054

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Adolmer.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |
| event\_waypoint\_arrive · 34 | e.wp == 4 | DoAnim 36 |

## T02022

**Guard Anathur** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua)

NPC candidates 60063

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Anathur.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02023

**Guard Badmer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua)

NPC candidates 60010

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Badmer.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02024

**Guard Bobbin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua)

NPC candidates 60058

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Bobbin.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02025

**Guard Cardaff** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua)

NPC candidates 60068

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Cardaff.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02026

**Guard Didek** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua)

NPC candidates 60059

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Didek.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02027

**Guard Dinamin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua)

NPC candidates 60053

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinamin.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |
| event\_waypoint\_arrive · 34 | e.wp == 6 | DoAnim 36 |
| event\_waypoint\_arrive · 36 | e.wp == 21 | DoAnim 36 |

## T02028

**Guard Dinler** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua)

NPC candidates 60064

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Dinler.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02029

**Guard Gabbles** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua)

NPC candidates 60066

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Gabbles.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02030

**Guard Hinolmer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua)

NPC candidates 60028

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Hinolmer.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02031

**Guard Humkor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua)

NPC candidates 60065

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humkor.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02032

**Guard Humphet** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua)

NPC candidates 60061

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Humphet.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02033

**Guard Kathur** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua)

NPC candidates 60052

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kathur.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02034

**Guard Kindor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua)

NPC candidates 60013

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Kindor.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02035

**Guard Koranin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua)

NPC candidates 60056

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Koranin.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02036

**Guard Ninadek** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua)

NPC candidates 60009

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninadek.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02037

**Guard Ninaf** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua)

NPC candidates 60060

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Ninaf.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02038

**Guard Stump** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua)

NPC candidates 60067

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Stump.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02039

**Guard Tantan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua)

NPC candidates 60003

**Inputs** · armor / warrior guild / supplies / bank / stormguard / rogue guild / healer / mine / paladin guild / cathedral / kiln \| pottery / oven / leather / what.\* bloodforge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("armor") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L3) Everhot, Forge, North, Kaladim, Everhots, Norrath, further, seeking, trained, finest, skills · directions |
| event\_say · 4 | e.message:findi("warrior guild") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L5) Kaladim, Stormguard, Norrath, Hall, South, fiercest, includes, warriors, marble, arena · directions |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L7) Gurtha's, Wares, South, Kaladim, supplies, looking, suggest, bridge, near · directions |
| event\_say · 8 | e.message:findi("bank") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L9) Ratsbone, Treasury, North, Kaladim, entrance, next · directions |
| event\_say · 10 | e.message:findi("stormguard") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L11) South, Kaladim, Stormguard, grounds, warrior, arena, guild, train · directions |
| event\_say · 12 | e.message:findi("rogue guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L13) Kaladim, rumors, guild, heard, rogue, none |
| event\_say · 14 | e.message:findi("healer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L15) North, Kaladim, Underfoot, Cathedral, Ratsbone, Treasury, injured, suggest, behind, tunnel, visit · directions |
| event\_say · 16 | e.message:findi("mine") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L17) Kaladim, North, Ratsbone, Treasury, adjacent, entered, opening, mines · directions |
| event\_say · 18 | e.message:findi("paladin guild") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L19) Paladins, Underfoot, Cathedral, North, Kaladim, found, rear · directions |
| event\_say · 20 | e.message:findi("cathedral") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L21) Cathedral, Underfoot, Kaladim, North, Ratsbone, Treasury, paladins, clerics, behind, tunnel, found · directions |
| event\_say · 22 | e.message:findi("kiln") or e.message:findi("pottery") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L23) South, Kaladim, pottery, bridge, public, wheel, kiln · directions |
| event\_say · 24 | e.message:findi("oven") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L25) North, Kaladim, Greybloom, Farm, public, oven · directions |
| event\_say · 26 | e.message:findi("leather") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L27) Tanned, Assets, South, Kaladim, leather, arena, goods, near, seek · directions |
| event\_say · 28 | e.message:findi("what.\* bloodforge") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Guard_Tantan.lua#L29) Bloodforge, Brigade, Irontoe, stronger, created, defunct, reckon, force |

## T02040

**Hanamaf Darkfoam** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hanamaf_Darkfoam.lua)

NPC candidates 60075

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hanamaf_Darkfoam.lua#L3) dwarven, welcome, rich, seat · greeting |

## T02041

**Hogunk Ventille** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua)

NPC candidates 60021

**Inputs** · Hail / i am a warrior of the stormguard / i follow another guild / irontoe / tumpy / trondle / mudtoes / crushbone orc / battle of busted skull

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L3) \[warrior of the Stormguard / follow another guild\] · Stormguard, Hall, warriors, another, warrior, welcome, follow · greeting, question |
| event\_say · 4>5 | e.message:findi("i am a warrior of the stormguard") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L6) Stormguard, Butcherblocks, Guard, Bundin, guardposts, deserted, cowards, offense, thought · request, directions |
| event\_say · 4>7 | e.message:findi("i am a warrior of the stormguard") → player:GetFaction(NPC) == 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L8) Prove, Stormguard, Master, Canloe, yourself, assist, worth, show, talk |
| event\_say · 4>9 | e.message:findi("i am a warrior of the stormguard") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L10) Stormguard, shifty, ally, eyes |
| event\_say · 12 | e.message:findi("i follow another guild") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L13) warriors, dwarven, common, lounge, guild · directions |
| event\_say · 14 | e.message:findi("irontoe") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L15) Irontoe, Brigade, Drumpy, Kaladim, Stormguard, King, Kazon, Crushbone, Battle, Busted, Skull, warriors, mission, branch |
| event\_say · 16 | e.message:findi("tumpy") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L17) Tumpy, Irontoe, Brigade, Whatever, Battle, Busted, Skull, frequent, memories, mention, leader, brave · request |
| event\_say · 18 | e.message:findi("trondle") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L19) \[Mudtoes\] · Trondle, Ogrebane, Mudtoes, Crushbone, Furtog, single-handedly, exterminated, legendary, recently, dwarven · request |
| event\_say · 20 | e.message:findi("mudtoes") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L21) Mudtoes, Butcherblock, Mountains, Trondle, Ogrebane, insatiable, destroyed, somewhere, appetite, dwarves |
| event\_say · 22 | e.message:findi("crushbone orc") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L23) \[Trondle Ogrebane\] · Crushbone, Trondle, Ogrebane, Speak, Furtog, Crushbones, strategists, military, warriors, brought, deadly |
| event\_say · 24 | e.message:findi("battle of busted skull") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L25) Battle, Busted, Skull, Crushbone, King, Kazon, Irontoe, Brigade, Irontoes, Kaladim, Tumpy, survivors, artifact, retrieve |
| event\_trade · - | — | [L31 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L31) Aren't, Guard, Bundin's, Head, Stormguard, forgetting, instructed, return · request, question |
| event\_trade · 33 | player:GetFactionValue(NPC) \>= 100 and Dwarf Head #12156 + Rusty Axe #5014 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Hogunk_Ventille.lua#L34) decapitated, drip-proof, remember, splendid, display · gratitude, warning • Faction Kazon Stormhammer #274 2 • Faction Storm Guard #312 15 • Faction Miners Guild 249 #293 2 • Faction Kaladim Merchants #5025 3 • Faction Craknek Warriors #232 -3 • QuestReward pool Bronze Long Sword #5027 \| Bronze Scimitar #5034 \| Bronze Mace #6019 \| Bronze Morning Star #6024 \| Bronze Rapier #7013 \| Cracked Staff #6018 \| Tarnished Two Handed Sword #5070 \| Tarnished Two Handed Battle Axe #5071 \| Fine Steel Morning Star #6351 · XP 5000 · coin math.random(10)c math.random(10)s math.random(16)g |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02042

**Kalameky Darkfoam** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Kalameky_Darkfoam.lua)

NPC candidates 60078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A Small Wood Carving #18906 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Kalameky_Darkfoam.lua#L5) Bah, Fine, Stupid, newborn, reward, gonna, done, he's · gratitude • QuestReward Targ Shield #23359 · XP 30000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02043

**Kilam Oresinger** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Kilam_Oresinger.lua)

NPC candidates 60001

**Inputs** · Hail / mail \| deliver \| Kelethin / interested / deliver \| Kelethin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Kilam_Oresinger.lua#L5) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 6 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("Kelethin") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Kilam_Oresinger.lua#L7) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 8 | e.message:findi("interested") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Kilam_Oresinger.lua#L9) \[deliver / Kelethin\] · Kelethin, messages, deliver, needs, mail · request, directions, question |
| event\_say · 10 | e.message:findi("deliver") or e.message:findi("Kelethin") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Kilam_Oresinger.lua#L11) Jakum, Webdancer, Kelethin, compensate, troubles, letter, guild, bard · request, directions • SummonCursorItem A Bardic Letter (Kelethin) #18162 |

## T02044

**King Kazon Stormhammer** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/King_Kazon_Stormhammer.lua)

NPC candidates 60007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | unique\_spawn a\_Bloodforge\_Captain · 60004, 0, 0, -360, -200, 11.5, 10 |
| event\_combat · - | — | unique\_spawn Bloodforge\_Brigade · 60005, 0, 0, -360, -200, 11.5, 10 |
| event\_combat · - | — | set\_timer "Bloodforge", 1000 |
| event\_timer · 8 | e.timer == "Bloodforge" | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/King_Kazon_Stormhammer.lua#L14) coming, liege • [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/King_Kazon_Stormhammer.lua#L15) coming, liege • stop\_timer "Bloodforge" • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true |

## T02045

**Soulbinder Torvald** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Soulbinder_Torvald.lua)

NPC candidates 60047

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Soulbinder_Torvald.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Soulbinder_Torvald.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02046

**Tumpy Irontoe** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Tumpy_Irontoe.lua)

NPC candidates 60011

**Inputs** · hail / tumpy tonic / trumpy / drumpy \| crumpy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Tumpy_Irontoe.lua#L3) Irontoe's, Oggok, Maybe, anything, watering, looking, special, welcome · greeting |
| event\_say · 4 | e.message:findi("tumpy tonic") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Tumpy_Irontoe.lua#L5) Tumpy, Tonic, Ocean, Tears, bought, island, chain, flask, kiola · question |
| event\_say · 6 | e.message:findi("trumpy") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Tumpy_Irontoe.lua#L7) Trumpy, Irontoe, Brigade, Last, Qeynos, drinking, members, heard, ages, both · standing |
| event\_say · 8 | e.message:findi("drumpy") or e.message:findi("crumpy") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Tumpy_Irontoe.lua#L9) Sounds, Irontoe, Brigade, days, hope, okay, pals |
| event\_trade · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Tumpy_Irontoe.lua#L15) Okay, ingredients · question |
| event\_trade · 17 | Kiola Nut #13340 + Water Flask #13006 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Tumpy_Irontoe.lua#L18) Tumpy, Tonic, Don't, drink, fast • QuestReward Tumpy Tonic #12114 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02047

**Vacto Molunel** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua)

NPC candidates 60019

**Inputs** · Hail / rare talent / scarab helms / scarab breastplates / scarab boots / irontoe / tumpy / trondle / mudtoes / crushbone orc / battle of busted skull

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L3) \[rare talent\] · Vacto, Molunel, Kaladim, yourself, seeking, weapons, finest, outfit · directions · variable |
| event\_say · 4>5 | e.message:findi("rare talent") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L6) \[scarab helms / scarab breastplates / scarab boots\] · Piqued, While, breastplates, proportions, carapaces, convinced, customers · question |
| event\_say · 4>7 | e.message:findi("rare talent") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L8) Stormguard, shifty, ally, eyes |
| event\_say · 10>11 | e.message:findi("scarab helms") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L12) Interested, 5, Butcherblocks, accommodate, carapaces, necessary, crawling, valuable · trade, question |
| event\_say · 10>13 | e.message:findi("scarab helms") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L14) Stormguard, shifty, ally, eyes |
| event\_say · 16>17 | e.message:findi("scarab breastplates") → player:GetFactionValue(NPC) \>= 100 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L18) 23, breastplate, carapaces, carapace, convince, crafting · trade, standing |
| event\_say · 16>19 | e.message:findi("scarab breastplates") → player:GetFaction(NPC) == 5 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L20) Prove, Stormguard, Master, Canloe, yourself, assist, worth, show, talk |
| event\_say · 16>21 | e.message:findi("scarab breastplates") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L22) Stormguard, shifty, ally, eyes |
| event\_say · 24>25 | e.message:findi("scarab boots") → player:GetFactionValue(NPC) \>= 100 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L26) Scarab, Boots, 17, 2, convince, crafting, cracked, provide, trouble · trade |
| event\_say · 24>27 | e.message:findi("scarab boots") → player:GetFaction(NPC) == 5 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L28) Prove, Stormguard, Master, Canloe, yourself, assist, worth, show, talk |
| event\_say · 24>29 | e.message:findi("scarab boots") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L30) Stormguard, shifty, ally, eyes |
| event\_say · 32 | e.message:findi("irontoe") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L33) Irontoe, Brigade, Drumpy, Kaladim, Stormguard, King, Kazon, Crushbone, Battle, Busted, Skull, warriors, mission, branch |
| event\_say · 34 | e.message:findi("tumpy") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L35) Tumpy, Irontoe, Brigade, Whatever, Battle, Busted, Skull, frequent, memories, mention, leader, brave · request |
| event\_say · 36 | e.message:findi("trondle") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L37) \[Mudtoes\] · Trondle, Ogrebane, Mudtoes, Crushbone, Furtog, single-handedly, exterminated, legendary, recently, dwarven · request |
| event\_say · 38 | e.message:findi("mudtoes") | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L39) Mudtoes, Butcherblock, Mountains, Trondle, Ogrebane, insatiable, destroyed, somewhere, appetite, dwarves |
| event\_say · 40 | e.message:findi("crushbone orc") | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L41) \[Trondle Ogrebane\] · Crushbone, Trondle, Ogrebane, Speak, Furtog, Crushbones, strategists, military, warriors, brought, deadly |
| event\_say · 42 | e.message:findi("battle of busted skull") | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L43) Battle, Busted, Skull, Crushbone, King, Kazon, Irontoe, Brigade, Irontoes, Kaladim, Tumpy, survivors, artifact, retrieve |
| event\_trade · - | — | [L49 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L49) scarab, boots, items, rest · question |
| event\_trade · - | — | [L50 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L50) 23, carapace, pristine, finish, scarab, giant · trade |
| event\_trade · - | — | [L51 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L51) Remember, 5, carapaces, require, scarab, gold, helm · request, trade |
| event\_trade · 53 | player:GetFactionValue(NPC) \>= 0 and Scarab Carapace #13849 + Scarab Carapace #13849 + gold 4 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L54) \[scarab boots\] · Excellent, Wear, occasionally, insulating, interested, underside, scarab · question • Faction Storm Guard #312 2 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 1 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -1 • QuestReward Small Scarab Helm #2175 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 62 | player:GetFactionValue(NPC) \>= 100 and Pristine Giant Scarab Carapace #13133 + gold 22 | [L63 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L63) Norrath, breastplates, wearing, excess, finest, master • Faction Storm Guard #312 5 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 1 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -1 • QuestReward Small Scarab Breastplate #2176 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 71 | player:GetFactionValue(NPC) \>= 100 and Cracked Giant Scarab Carapace #13132 + Scarab Legs #13848 + Scarab Legs #13848 + gold 16 | [L72 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kaladima/Vacto_Molunel.lua#L72) Thread, Wear, pride, legs • Faction Storm Guard #312 3 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 1 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -1 • QuestReward Small Scarab Boots #2177 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

