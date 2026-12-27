# Northern Plains of Karana · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a tiny skeleton](#q02854) · [Bilbis Briar](#q02837) · [Brother Nallin](#q02838) · [Bunu Stoutheart](#q02839) · [Capt Linarius](#q02840) · [Cordelia Minster](#q02841) · [Cory Bumbleye](#q02842) · [Ezmirella](#q02843) · [Fixxin Followig](#q02844) · [Gorri Fallstine](#q02845) · [Guard Shilster](#q02846) · [Innkeep James](#q02847) · [Mrysila](#q02848) · [Nul Aleswiller](#q02849) · [Romella](#q02850) · [Watchman Dexlin](#q02851) · [withered treant](#q02855) · [Xanuusus](#q02852) · [Zahal the Vile](#q02853)

## Q02854

**a tiny skeleton** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/a_tiny_skeleton.lua)

NPC candidates 13120

Source text matches [T02620](../../zones/northkarana/t-northkarana.md#t02620). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02837

**Bilbis Briar** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Bilbis_Briar.lua)

NPC candidates 13075

Source text matches [T02603](../../zones/northkarana/t-northkarana.md#t02603). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02838

**Brother Nallin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Brother_Nallin.lua)

NPC candidates 13049

**Inputs** · hail / cure disease / cure poison / temple of life / heal

Source text matches [T02604](../../zones/northkarana/t-northkarana.md#t02604). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02839

**Bunu Stoutheart** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Bunu_Stoutheart.lua)

NPC candidates 13062

**Inputs** · hail / fangbreaker / werewolves \| lycanthrope \| werewolf / halas

Source text matches [T02605](../../zones/northkarana/t-northkarana.md#t02605). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02840

**Capt Linarius** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Capt_Linarius.lua)

NPC candidates 13053

**Inputs** · hail / corrupt guards / local dangers / lord grimrot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Capt_Linarius.lua#L3) \[local dangers / corrupt guards\] · Qeynos, While, traveler, corrupt, dangers, guards, rumors · greeting |
| event\_say · 4 | e.message:findi("corrupt guards") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Capt_Linarius.lua#L5) dissension, traitorous, bracelet, resident, corrupt · request, hunt, directions, gratitude, conflict |
| event\_say · 6 | e.message:findi("local dangers") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Capt_Linarius.lua#L7) \[Lord Grimrot\] · Lately, Lord, Grimrot, dangers, telling, guards, plains, report |
| event\_say · 8 | e.message:findi("lord grimrot") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Capt_Linarius.lua#L9) Lord, Grimrot, Temple, Life, Journey, Qeynos, Camlend, Serbold, shadowknight, powerful, reported, raising, guards · directions |
| event\_trade · 17 | player:GetFactionValue(NPC) \>= -100 and (cgb \> 0) | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Capt_Linarius.lua#L19) Plains, Karana, corruption, promising, littered, roadways, nothing · directions, gratitude • Faction Guards of Qeynos #262 10 • Faction Antonius Bayle #219 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction Circle of Unseen Hands #223 -2 • Faction Merchants of Qeynos #291 1 • QuestReward pool Bunker Battle Blade #5369 \| Round Shield #9002 \| Bronze Bracers #4209 \| Bronze Battle Axe #5028 \| Bronze Scimitar #5034 \| Reinforced Boots #2248 \| Tentacle Whip #5310 \| Targ Shield #9003 \| Fine Steel Dagger #7350 \| Fine Steel Long Sword #5350 · XP 50000 · coin math.random(20)c 0s math.random(10)g 0p |
| event\_trade · 31 | Guard Bracelet #13304 | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Capt_Linarius.lua#L32) outstanding, dearly, killed, guard, fine · trade, conflict • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02841

**Cordelia Minster** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Cordelia_Minster.lua)

NPC candidates 13037

**Inputs** · hail / flute

Source text matches [T02607](../../zones/northkarana/t-northkarana.md#t02607). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02842

**Cory Bumbleye** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Cory_Bumbleye.lua)

NPC candidates 13064

**Inputs** · hail / fangbreaker / werewolves \| lycanthrope \| werewolf / rivervale

Source text matches [T02608](../../zones/northkarana/t-northkarana.md#t02608). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02843

**Ezmirella** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Ezmirella.lua)

NPC candidates 13097

**Inputs** · hail

Source text matches [T02609](../../zones/northkarana/t-northkarana.md#t02609). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02844

**Fixxin Followig** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Fixxin_Followig.lua)

NPC candidates 13063

**Inputs** · hail / fangbreaker / werewolves \| werewolf / enchanted blade / creepies / akanon

Source text matches [T02610](../../zones/northkarana/t-northkarana.md#t02610). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02845

**Gorri Fallstine** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Gorri_Fallstine.lua)

**Inputs** · hail

Source text matches [T02611](../../zones/northkarana/t-northkarana.md#t02611). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02846

**Guard Shilster** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Guard_Shilster.lua)

NPC candidates 13021

**Inputs** · hail / contraband / antonius

Source text matches [T02612](../../zones/northkarana/t-northkarana.md#t02612). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02847

**Innkeep James** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Innkeep_James.lua)

NPC candidates 13074

**Inputs** · hail

Source text matches [T02613](../../zones/northkarana/t-northkarana.md#t02613). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02848

**Mrysila** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Mrysila.lua)

NPC candidates 13067

**Inputs** · hail / concordance of research / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10>11 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Mrysila.lua#L12) \[Concordance of Research\] · Mrysila, Concordance, Research, custodian |
| event\_say · 10>13 | e.message:findi("hail") → otherwise | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Mrysila.lua#L14) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 16>17 | e.message:findi("concordance of research") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Mrysila.lua#L18) \[interested\] · Concordance, Research, Runes, researching, interested, research', academia, volumes |
| event\_say · 16>19 | e.message:findi("concordance of research") → otherwise | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Mrysila.lua#L20) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 22>23 | e.message:findi("interested") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Mrysila.lua#L24) Runes, Research, Concordance, lightstone, research', whichever, greater, several · request |
| event\_say · 22>25 | e.message:findi("interested") → otherwise | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Mrysila.lua#L26) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 0 and (ls \> 0) | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Mrysila.lua#L38) Runes, Research, lightstone, research', copy · gratitude, question • QuestReward pool Runes and Research Volume I #18175 \| Runes and Research Volume II #18176 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 44 | player:GetFactionValue(NPC) \>= 0 and (gls \> 0) | [L46 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Mrysila.lua#L46) Concordance, Research, lightstone, research', greater · gratitude, question • QuestReward Concordance of Research #17504 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02849

**Nul Aleswiller** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Nul_Aleswiller.lua)

NPC candidates 13065

**Inputs** · hail / fangbreaker / werewolves \| lycanthrope \| werewolf / karana / kaladim

Source text matches [T02615](../../zones/northkarana/t-northkarana.md#t02615). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02850

**Romella** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Romella.lua)

NPC candidates 13069

**Inputs** · hail

Source text matches [T02616](../../zones/northkarana/t-northkarana.md#t02616). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02851

**Watchman Dexlin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Watchman_Dexlin.lua)

NPC candidates 13112

**Inputs** · hail / pesky skeletons / brave fighter

Source text matches [T02617](../../zones/northkarana/t-northkarana.md#t02617). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02855

**withered treant** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/withered_treant.lua)

NPC candidates 13274

**Inputs** · hail / dark god / sickness

Source text matches [T02621](../../zones/northkarana/t-northkarana.md#t02621). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02852

**Xanuusus** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Xanuusus.lua)

NPC candidates 13061

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Xanuusus.lua#L6) Xanuusus, Stormreapers, branches, beneath, welcome, mighty, small · greeting |
| event\_trade · 13 | player.Level \>= 46 and Refined Mithril Blade #20483 + Shattered Emerald of Corruption #20484 | [L14 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Xanuusus.lua#L14) Thus, Innoruuk, Through, Continue, corruption, remembered, channels, creature, nature's • QuestReward Earthcaller #20488 · XP 2500000 · coin 0c 0s 0g 0p |
| event\_trade · 16 | player.Level \>= 46 and Cleansed Spirit of Kunark #20699 + Cleansed Spirit of Faydwer #20697 + Cleansed Spirit of Antonica #20698 + Elaborate Scimitar #20440 | [L17 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Xanuusus.lua#L17) Through, corruption, dedication, blessings, continue, possible · request · variable • QuestReward Nature Walker's Scimitar #20490 · XP 2500000 · coin 0c 0s 0g 0p |
| event\_trade · 19 | player:GetFactionValue(NPC) \>= 100 and Case of Jumjum Juice #13411 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Xanuusus.lua#L20) Heh, Excellent, Tagglefoots, longing, trouble, jumjum, fresh, juice · request, gratitude • QuestReward pool Carrot #13977 \| Fishing Pole #13100 \| Pine Needles #13083 · XP 500 · coin 0c 1s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02853

**Zahal the Vile** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/northkarana/Zahal_the_Vile.lua)

NPC candidates 13078, 13006

Source text matches [T02619](../../zones/northkarana/t-northkarana.md#t02619). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

