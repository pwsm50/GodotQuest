# Kithicor Forest · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#q02465) · [Adjutant D-kan](#q02458) · [Advisor C-zatl](#q02459) · [Brigadier G-tav](#q02460) · [Brollus Hoost](#q02466) · [Coercer Q-ioul](#q02461) · [Eenot](#q02467) · [Gandari](#q02468) · [Ged Twigborn](#q02469) · [General V-ghera](#q02470) · [Giz X-Tin](#q02471) · [Grim Oakfist](#q02472) · [Ioltos V-ghera](#q02462) · [Kithicor](#q02473) · [Kobb](#q02474) · [Leaf Falldim](#q02475) · [Morin Shadowbane](#q02476) · [Reggit](#q02477) · [Tasi V-ghera](#q02463) · [War Priestess T-zan](#q02464)

## Q02465

**** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/20024.lua)

NPC candidates 20024

See the source for control flow or shared behavior.

## Q02458

**Adjutant D-kan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/%23Adjutant_D-kan.lua)

NPC candidates 20065

Source text matches [T02251](../../zones/kithicor/t-kithicor.md#t02251). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02459

**Advisor C-zatl** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/%23Advisor_C-zatl.lua)

NPC candidates 20055

Source text matches [T02252](../../zones/kithicor/t-kithicor.md#t02252). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02460

**Brigadier G-tav** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/%23Brigadier_G-tav.lua)

NPC candidates 20061

Source text matches [T02253](../../zones/kithicor/t-kithicor.md#t02253). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02466

**Brollus Hoost** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/Brollus_Hoost.lua)

NPC candidates 20502

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/Brollus_Hoost.lua#L3) friend · greeting |

## Q02461

**Coercer Q-ioul** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/%23Coercer_Q-ioul.lua)

NPC candidates 20054

Source text matches [T02254](../../zones/kithicor/t-kithicor.md#t02254). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02467

**Eenot** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/Eenot.lua)

NPC candidates 20276

Source text matches [T02259](../../zones/kithicor/t-kithicor.md#t02259). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02468

**Gandari** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/Gandari.lua)

NPC candidates 20085

**Inputs** · hail / ivy armor / bracer / helm / sleeve / tunic

Source text matches [T02260](../../zones/kithicor/t-kithicor.md#t02260). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02469

**Ged Twigborn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/Ged_Twigborn.lua)

NPC candidates 20081

**Inputs** · hail / garment / wolfskin glove / bearskin glove / lionskin glove / ratskin glove

Source text matches [T02261](../../zones/kithicor/t-kithicor.md#t02261). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02470

**General V-ghera** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/General_V-ghera.lua)

NPC candidates 20205

**Inputs** · Stanos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 6000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/General_V-ghera.lua#L8) ground, picks |
| event\_say · 14 | e.message:findi("Stanos") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/General_V-ghera.lua#L15) Stanos, Outcast, forgiving, forsaken, position, stripped, struggle · conflict, question · variable |
| event\_trade · 22 | Head of Stanos #28058 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/General_V-ghera.lua#L23) Life, Stanos, Innoruuk, blessing, minions, service, course, indeed · request, gratitude, standing · variable • Faction Fallen of Bloody Kithicor #420 500 • QuestReward Guise of the Coercer #2475 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02471

**Giz X-Tin** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/Giz_X-Tin.lua)

NPC candidates 20058

Source text matches [T02263](../../zones/kithicor/t-kithicor.md#t02263). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02472

**Grim Oakfist** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/Grim_Oakfist.lua)

NPC candidates 20220

**Inputs** · hail / mission in the wood / fellow monk / treant fist

Source text matches [T02264](../../zones/kithicor/t-kithicor.md#t02264). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02462

**Ioltos V-ghera** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/%23Ioltos_V-ghera.lua)

NPC candidates 20062

Source text matches [T02255](../../zones/kithicor/t-kithicor.md#t02255). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02473

**Kithicor** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/Kithicor.lua)

NPC candidates 20074

Source text matches [T02265](../../zones/kithicor/t-kithicor.md#t02265). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02474

**Kobb** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/Kobb.lua)

NPC candidates 20000

Source text matches [T02266](../../zones/kithicor/t-kithicor.md#t02266). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02475

**Leaf Falldim** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/Leaf_Falldim.lua)

NPC candidates 20066

**Inputs** · hail / maldyn greenburn / bow of kithicor / retrieve the bow / ivy etched legging / small item / ivy etched boot

Source text matches [T02267](../../zones/kithicor/t-kithicor.md#t02267). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02476

**Morin Shadowbane** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/Morin_Shadowbane.lua)

NPC candidates 20071

**Inputs** · hail / darkness / acquire some information / fine weapons / another service

Source text matches [T02268](../../zones/kithicor/t-kithicor.md#t02268). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02477

**Reggit** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/Reggit.lua)

NPC candidates 20277

Source text matches [T02269](../../zones/kithicor/t-kithicor.md#t02269). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02463

**Tasi V-ghera** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/%23Tasi_V-ghera.lua)

NPC candidates 20063

Source text matches [T02256](../../zones/kithicor/t-kithicor.md#t02256). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02464

**War Priestess T-zan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kithicor/%23War_Priestess_T-zan.lua)

NPC candidates 20064

Source text matches [T02257](../../zones/kithicor/t-kithicor.md#t02257). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

