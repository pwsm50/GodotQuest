# Lake of Ill Omen · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Astral Projection](#q02480) · [Bruiser Noz](#q02481) · [Klok Foob](#q02482) · [Klok Sargin](#q02483) · [Professor Akabao](#q02484) · [Soulbinder Shakar](#q02485) · [tainted barracuda](#q02479) · [Trooper Curlish](#q02486) · [Trooper Digdul](#q02487) · [Trooper Eshzik](#q02488) · [Trooper Frogzin](#q02489) · [Trooper Hegwez](#q02490) · [Trooper Kylpog](#q02491) · [Trooper Larrin](#q02492) · [Trooper Selbat](#q02493) · [Trooper Vaurk](#q02494) · [Vorash](#q02495) · [Warlord Geot](#q02496)

## Q02480

**Astral Projection** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Astral_Projection.lua)

NPC candidates 85153

**Inputs** · hail

Source text matches [T02272](../../zones/lakeofillomen/t-lakeofillomen.md#t02272). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02481

**Bruiser Noz** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Bruiser_Noz.lua)

NPC candidates 85226

Source text matches [T02273](../../zones/lakeofillomen/t-lakeofillomen.md#t02273). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02482

**Klok Foob** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Klok_Foob.lua)

NPC candidates 85141

**Inputs** · hail / munch break favorite / fetch.\*sandwich / how.\*sandwich

Source text matches [T02274](../../zones/lakeofillomen/t-lakeofillomen.md#t02274). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02483

**Klok Sargin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Klok_Sargin.lua)

NPC candidates 85140

**Inputs** · Sisters of Scale / slight favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("Sisters of Scale") and player:GetFaction(NPC) \<= 5 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Klok_Sargin.lua#L5) \[slight favor\] · Looking, champion, staunch, afraid, gladly, lizard · request, question |
| event\_say · 3>6 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("slight favor") and player:GetFaction(NPC) \<= 5 | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Klok_Sargin.lua#L7) purchased, requested, dragoons, garrison, examine |
| event\_trade · 15>16 | eq.is\_the\_ruins\_of\_kunark\_enabled() → player:GetFaction(NPC) \<= 5 and Sarnak Dragoon Helm #12761 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Klok_Sargin.lua#L17) Uhh, Bruiser, asking, bought, lizard, thanks, kinda · gratitude · variable • unique\_spawn Bruiser\_Noz · 85226, 0, 0, NPC.X + 5, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Klok_Sargin.lua#L25) Bruiser |
| event\_signal · - | — | signal Bruiser\_Noz · 85226, 51 |

## Q02484

**Professor Akabao** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Professor_Akabao.lua)

NPC candidates 85138

**Inputs** · hail / tribes / kylong / medallion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Professor_Akabao.lua#L4) Salutations, Iksar, isolated, traveler, visitors, ancient, regions · question |
| event\_say · 5 | e.message:findi("tribes") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Professor_Akabao.lua#L6) Iksars, Shissar, Empire, Kunark, Three, Kunzar, Iksar, Kylong, extinguished, descendant, continent, kingdoms, learning |
| event\_say · 7 | e.message:findi("kylong") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Professor_Akabao.lua#L8) Kylong, Iksar, Shissar, Kunzar, Medallion, reassembling, documented, understand, knowledge, libraries |
| event\_say · 9 | e.message:findi("medallion") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Professor_Akabao.lua#L10) Kylong, Iksar, Sarnak, Medallion, destinations, indications, attempting, fortresses, necromancy · request |
| event\_trade · - | — | [L16 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Professor_Akabao.lua#L16) Kylong, reconstruct, medallion, pieces, three, daft · question |
| event\_trade · 18 | Piece of a medallion #19962 + Piece of a medallion #19963 + Piece of a medallion #19964 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Professor_Akabao.lua#L19) Iksar, Norrath, inhospitable, rebuilding, medallion, scattered, artifact • QuestReward Medallion of the Kylong #19955 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02485

**Soulbinder Shakar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Soulbinder_Shakar.lua)

NPC candidates 1501016

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Soulbinder_Shakar.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Soulbinder_Shakar.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02479

**tainted barracuda** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/%23tainted_barracuda.lua)

NPC candidates 85217

Source text matches [T02271](../../zones/lakeofillomen/t-lakeofillomen.md#t02271). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02486

**Trooper Curlish** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Trooper_Curlish.lua)

NPC candidates 85146

**Inputs** · Hail

Source text matches [T02277](../../zones/lakeofillomen/t-lakeofillomen.md#t02277). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02487

**Trooper Digdul** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Trooper_Digdul.lua)

NPC candidates 85150

**Inputs** · Hail

Source text matches [T02278](../../zones/lakeofillomen/t-lakeofillomen.md#t02278). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02488

**Trooper Eshzik** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Trooper_Eshzik.lua)

NPC candidates 85147

**Inputs** · Hail

Source text matches [T02279](../../zones/lakeofillomen/t-lakeofillomen.md#t02279). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02489

**Trooper Frogzin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Trooper_Frogzin.lua)

NPC candidates 85149

**Inputs** · hail / sign the restraining order

Source text matches [T02280](../../zones/lakeofillomen/t-lakeofillomen.md#t02280). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02490

**Trooper Hegwez** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Trooper_Hegwez.lua)

NPC candidates 85151

**Inputs** · Hail

Source text matches [T02281](../../zones/lakeofillomen/t-lakeofillomen.md#t02281). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02491

**Trooper Kylpog** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Trooper_Kylpog.lua)

NPC candidates 85148

**Inputs** · Hail

Source text matches [T02282](../../zones/lakeofillomen/t-lakeofillomen.md#t02282). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02492

**Trooper Larrin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Trooper_Larrin.lua)

NPC candidates 85007

**Inputs** · Hail

Source text matches [T02283](../../zones/lakeofillomen/t-lakeofillomen.md#t02283). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02493

**Trooper Selbat** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Trooper_Selbat.lua)

NPC candidates 85001

**Inputs** · hail / sign the restraining order

Source text matches [T02284](../../zones/lakeofillomen/t-lakeofillomen.md#t02284). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02494

**Trooper Vaurk** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Trooper_Vaurk.lua)

NPC candidates 85158

**Inputs** · hail / assist

Source text matches [T02285](../../zones/lakeofillomen/t-lakeofillomen.md#t02285). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02495

**Vorash** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Vorash.lua)

NPC candidates 85211

Source text matches [T02286](../../zones/lakeofillomen/t-lakeofillomen.md#t02286). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02496

**Warlord Geot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lakeofillomen/Warlord_Geot.lua)

NPC candidates 85152

**Inputs** · hail / trooper reporting for duty

Source text matches [T02287](../../zones/lakeofillomen/t-lakeofillomen.md#t02287). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

