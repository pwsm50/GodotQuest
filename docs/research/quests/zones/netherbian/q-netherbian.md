# Netherbian Lair · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Haven Customs Inspector](#q02804) · [A Haven Customs Officer](#q02805) · [A Haven Guard](#q02806) · [A sickly](#q02807) · [Are you](#q02808) · [Bregun Dorey](#q02797) · [Legionnaire Anolami](#q02798) · [Legionnaire Dalini](#q02799) · [Legionnaire Giru](#q02800) · [Legionnaire Hyuni](#q02801) · [Legionnaire Maxos](#q02802) · [Lerin Sardor](#q02796) · [Lerin Sardor](#q02803) · [Lerin Sardor](#q02809) · [Rocks](#q02810) · [Strange](#q02811) · [The air](#q02812) · [This passage](#q02813)

## Q02804

**A Haven Customs Inspector** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/A_Haven_Customs_Inspector.lua)

NPC candidates 161058

Source text matches [T02570](../../zones/netherbian/t-netherbian.md#t02570). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02805

**A Haven Customs Officer** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/A_Haven_Customs_Officer.lua)

NPC candidates 161067

Source text matches [T02571](../../zones/netherbian/t-netherbian.md#t02571). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02806

**A Haven Guard** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/A_Haven_Guard.lua)

NPC candidates 161064

Source text matches [T02572](../../zones/netherbian/t-netherbian.md#t02572). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02807

**A sickly** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/A_sickly.lua)

NPC candidates 161073

Source text matches [T02573](../../zones/netherbian/t-netherbian.md#t02573). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02808

**Are you** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/Are_you.lua)

NPC candidates 161078

Source text matches [T02574](../../zones/netherbian/t-netherbian.md#t02574). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02797

**Bregun Dorey** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Bregun_Dorey.lua)

NPC candidates 161007

**Inputs** · hail / trog / from norrath / bixies around rivervale / rivervale / good

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Bregun_Dorey.lua#L3) Trog · question |
| event\_say · 4 | e.message:findi("trog") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Bregun_Dorey.lua#L5) \[from Norrath\] · Strange, Norrath, talking, closer, minute, thing, wait · question |
| event\_say · 6 | e.message:findi("from norrath") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Bregun_Dorey.lua#L7) \[Rivervale\] · Rivervale, thought, things, armor, found, heard · question |
| event\_say · 8 | e.message:findi("bixies around rivervale") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Bregun_Dorey.lua#L9) Bixies, Bixie, Crunchies, Ooooh, parts, four, hunt · request, hunt |
| event\_say · 10 | e.message:findi("rivervale") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Bregun_Dorey.lua#L11) \[Good\] |
| event\_say · 12 | e.message:findi("good") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Bregun_Dorey.lua#L13) \[bixies around Rivervale\] · Yeah, Trog, Hahaha, Troglodytes, Rivervale, Troglodyte, Bixies, speaking, things, cave · question |
| event\_trade · 20 | Bixie Crunchies #13464 + Bixie Crunchies #13464 + Bixie Crunchies #13464 + Bixie Crunchies #13464 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Bregun_Dorey.lua#L21) See source • [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Bregun_Dorey.lua#L24) Torsten, present, friend, charm · request • RemoveItem Bixie Charm #29852 • QuestReward Bixie Charm #29852 |
| event\_trade · 25 | Sealed Note to Bregun #29853 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Bregun_Dorey.lua#L26) Hahaha, Silly, Torsten, Always, Journal, Haha, Trog, directions, shoulder, snooping, nothing, it's · request, directions • QuestReward Breguns Directions #29854 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02798

**Legionnaire Anolami** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Legionnaire_Anolami.lua)

NPC candidates 161000

**Inputs** · hail / trog / netherbian / recuso

Source text matches [T02564](../../zones/netherbian/t-netherbian.md#t02564). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02799

**Legionnaire Dalini** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Legionnaire_Dalini.lua)

NPC candidates 161032

**Inputs** · hail / bregun dorey / trog / netherbian / recuso

Source text matches [T02565](../../zones/netherbian/t-netherbian.md#t02565). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02800

**Legionnaire Giru** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Legionnaire_Giru.lua)

NPC candidates 161070

**Inputs** · hail / trog / netherbian / recuso

Source text matches [T02566](../../zones/netherbian/t-netherbian.md#t02566). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02801

**Legionnaire Hyuni** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Legionnaire_Hyuni.lua)

NPC candidates 161052

**Inputs** · hail / trog / netherbian / recuso

Source text matches [T02567](../../zones/netherbian/t-netherbian.md#t02567). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02802

**Legionnaire Maxos** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Legionnaire_Maxos.lua)

NPC candidates 161001

**Inputs** · hail / trog / netherbian / recuso

Source text matches [T02568](../../zones/netherbian/t-netherbian.md#t02568). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02796

**Lerin Sardor** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23%23Lerin_Sardor.lua)

NPC candidates 161068

Source text matches [T02562](../../zones/netherbian/t-netherbian.md#t02562). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02803

**Lerin Sardor** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/%23Lerin_Sardor.lua)

NPC candidates 161068

Source text matches [T02569](../../zones/netherbian/t-netherbian.md#t02569). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02809

**Lerin Sardor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/Lerin_Sardor.lua)

NPC candidates 161068

**Inputs** · hail / creatures / safe passage

Source text matches [T02575](../../zones/netherbian/t-netherbian.md#t02575). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02810

**Rocks** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/Rocks.lua)

NPC candidates 161075

Source text matches [T02576](../../zones/netherbian/t-netherbian.md#t02576). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02811

**Strange** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/Strange.lua)

NPC candidates 161005

Source text matches [T02577](../../zones/netherbian/t-netherbian.md#t02577). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02812

**The air** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/The_air.lua)

NPC candidates 161006

Source text matches [T02578](../../zones/netherbian/t-netherbian.md#t02578). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02813

**This passage** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/netherbian/This_passage.lua)

NPC candidates 161076

Source text matches [T02579](../../zones/netherbian/t-netherbian.md#t02579). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

