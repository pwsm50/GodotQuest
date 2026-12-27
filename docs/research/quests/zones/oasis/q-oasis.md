# Oasis of Marr · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Barrel Barge](#q02861) · [Muckskimmer](#q02862) · [player](#q02866) · [Synthan](#q02863) · [Taldrik Stumpystout](#q02864) · [Translocator Tradil](#q02865)

## Q02861

**Barrel Barge** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Barrel_Barge.lua)

NPC candidates 840

Source text matches [T02626](../../zones/oasis/t-oasis.md#t02626). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02862

**Muckskimmer** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Muckskimmer.lua)

NPC candidates 841

Source text matches [T02627](../../zones/oasis/t-oasis.md#t02627). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02866

**player** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/player.lua)

Source text matches [T02630](../../zones/oasis/t-oasis.md#t02630). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02863

**Synthan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Synthan.lua)

NPC candidates 37065

**Inputs** · hail / concordance of research / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Synthan.lua#L4) \[Concordance of Research\] · Mrysila, Concordance, Research, custodian |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Synthan.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("concordance of research") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Synthan.lua#L10) \[interested\] · Concordance, Research, Runes, researching, interested, research', academia, volumes |
| event\_say · 8>11 | e.message:findi("concordance of research") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Synthan.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("interested") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Synthan.lua#L16) Runes, Research, Concordance, lightstone, research', whichever, greater, several · request |
| event\_say · 14>17 | e.message:findi("interested") → otherwise | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Synthan.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= 0 and (ls \> 0) | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Synthan.lua#L30) Runes, Research, lightstone, research', copy · gratitude, question • QuestReward pool Runes and Research Volume I #18175 \| Runes and Research Volume II #18176 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 0 and (gls \> 0) | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Synthan.lua#L38) Concordance, Research, lightstone, research', greater · gratitude, question • QuestReward Concordance of Research #17504 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02864

**Taldrik Stumpystout** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Taldrik_Stumpystout.lua)

NPC candidates 37061

**Inputs** · hail / recipe / components / cask

Source text matches [T02629](../../zones/oasis/t-oasis.md#t02629). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02865

**Translocator Tradil** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Translocator_Tradil.lua)

NPC candidates 1501021

**Inputs** · Hail / timorous deep / I am cis / I am trans / I am nonbinary

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Translocator_Tradil.lua#L3) \[travel to Timorous Deep\] · Academy, Arcane, Sciences, Timorous, Deep, investigate, companion, transport, meantime, problems · directions, greeting · variable |
| event\_say · 4 | e.message:findi("timorous deep") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Translocator_Tradil.lua#L6) Off • CastSpell 2291, player.ID |
| event\_say · 7 | e.message:findi("I am cis") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Translocator_Tradil.lua#L8) Cislocator, brother, instead, needing, close |
| event\_say · 9 | e.message:findi("I am trans") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Translocator_Tradil.lua#L10) \[travel to Timorous Deep\] · Timorous, Deep, companion, travel, place, trans, came · directions |
| event\_say · 11 | e.message:findi("I am nonbinary") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/oasis/Translocator_Tradil.lua#L12) communicating · question |

