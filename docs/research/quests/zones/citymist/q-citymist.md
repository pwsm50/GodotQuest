# The City of Mist · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a black reaver](#q00619) · [a black reaver](#q00620) · [a black reaver](#q00621) · [a black reaver](#q00622) · [a human skeleton](#q00625) · [Lhranc](#q00615) · [Lhranc](#q00623) · [Lord Rak-Ashiir](#q00616) · [Marl Kastane](#q00617) · [Neh-Ashiir](#q00618) · [Wraith of Jaxion](#q00624)

## Q00619

**a black reaver** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/90005.lua)

NPC candidates 90005

Source text matches [T00488](../../zones/citymist/t-citymist.md#t00488). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00620

**a black reaver** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/90007.lua)

NPC candidates 90007

Source text matches [T00489](../../zones/citymist/t-citymist.md#t00489). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00621

**a black reaver** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/90008.lua)

NPC candidates 90008

Source text matches [T00490](../../zones/citymist/t-citymist.md#t00490). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00622

**a black reaver** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/90009.lua)

NPC candidates 90009

Source text matches [T00491](../../zones/citymist/t-citymist.md#t00491). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00625

**a human skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/a_human_skeleton.lua)

NPC candidates 90000

**Inputs** · Hail

Source text matches [T00494](../../zones/citymist/t-citymist.md#t00494). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00615

**Lhranc** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/%23Lhranc.lua)

NPC candidates 90002

Source text matches [T00484](../../zones/citymist/t-citymist.md#t00484). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00623

**Lhranc** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/Lhranc.lua)

NPC candidates 90002

**Inputs** · hail / curse / cure

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:GetFaction(NPC) \< 7 → e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/Lhranc.lua#L5) finally, curse, waste, lift, sent |
| event\_say · 3>6 | player:GetFaction(NPC) \< 7 → e.message:findi("curse") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/Lhranc.lua#L7) condition, sentenced, eternity, exchange, powerful · standing |
| event\_say · 3>8 | player:GetFaction(NPC) \< 7 → e.message:findi("cure") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/Lhranc.lua#L9) Innoruuk, Norrath, innocent, require, valiant, lifted, shadow · request |
| event\_say · 11 | otherwise | [L12 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/Lhranc.lua#L12) ignore, seems |
| event\_trade · 18>19 | player:GetFactionValue(NPC) \>= -58 → player.Level \>= 46 and Corrupted Ghoulbane #14367 + Heart of the Innocent #14368 + Head of the Valiant #14369 + Will of Innoruuk #14370 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/Lhranc.lua#L20) Centuries, Soon, components, deafening, mortality, suspended, chanting • Faction Truespirit #404 10 • QuestReward Lhranc's Token #14384 · XP 0 · coin 0c 0s 0g 0p • spawn2 #Lhranc · 90015, 0, 0, 85.1, 0.9, 7.8, 192 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00616

**Lord Rak-Ashiir** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/%23Lord_Rak-Ashiir.lua)

NPC candidates 90013, 90014

Source text matches [T00485](../../zones/citymist/t-citymist.md#t00485). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00617

**Marl Kastane** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/%23Marl_Kastane.lua)

NPC candidates 90016

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 4800000 |
| event\_say · 8>9 | e.message:findi("hail") → player:GetFaction(NPC) \< 7 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/%23Marl_Kastane.lua#L10) Alas, Lhanrc's, possess, worries, others, people, simple · hunt, question |
| event\_trade · 18 | player.Level \>= 46 and Lhranc's Token #14384 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/%23Marl_Kastane.lua#L19) deliver · request, standing • Faction Truespirit #404 -53 • QuestReward Innoruuk's Curse #14383 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## Q00618

**Neh-Ashiir** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/%23Neh-Ashiir.lua)

NPC candidates 90011, 90012

Source text matches [T00487](../../zones/citymist/t-citymist.md#t00487). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00624

**Wraith of Jaxion** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/citymist/Wraith_of_Jaxion.lua)

NPC candidates 90004

Source text matches [T00493](../../zones/citymist/t-citymist.md#t00493). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

