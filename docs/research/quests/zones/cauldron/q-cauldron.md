# Dagnor's Cauldron · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Agent of Druzzil](#q00571) · [Captain Klunga](#q00572) · [Conium Darkblade](#q00573) · [Elmion Hendrys](#q00574) · [Ghilanbiddle Nylwadil](#q00575) · [Jinalis Andir](#q00576) · [Llara](#q00570) · [Nyrien Lyrdarniel](#q00577) · [Sigan Ilbirkun](#q00578)

## Q00571

**Agent of Druzzil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cauldron/Agent_of_Druzzil.lua)

NPC candidates 1200021

**Inputs** · Hail / bod / else

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cauldron/Agent_of_Druzzil.lua#L5) Estate, Unrest, distribution, competitive, preventing, encounter, specific · directions, greeting · variable |
| event\_say · 6 | e.message:findi("bod") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cauldron/Agent_of_Druzzil.lua#L7) \[else\] · Were, expecting, island, it's, near, ones · question |
| event\_say · 8 | e.message:findi("else") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cauldron/Agent_of_Druzzil.lua#L9) mean · question • CastSpell 982, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00572

**Captain Klunga** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cauldron/Captain_Klunga.lua)

NPC candidates 70072

Source text matches [T00443](../../zones/cauldron/t-cauldron.md#t00443). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00573

**Conium Darkblade** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cauldron/Conium_Darkblade.lua)

NPC candidates 70002

**Inputs** · hail / wasp poison / who once owned it / top of the world

Source text matches [T00444](../../zones/cauldron/t-cauldron.md#t00444). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00574

**Elmion Hendrys** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cauldron/Elmion_Hendrys.lua)

NPC candidates 70005

**Inputs** · hail / wounded by the beast / faldor hendrys

Source text matches [T00445](../../zones/cauldron/t-cauldron.md#t00445). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00575

**Ghilanbiddle Nylwadil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cauldron/Ghilanbiddle_Nylwadil.lua)

NPC candidates 70007

**Inputs** · hail / chalice of conquest / lost soul / raise klunga

Source text matches [T00446](../../zones/cauldron/t-cauldron.md#t00446). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00576

**Jinalis Andir** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cauldron/Jinalis_Andir.lua)

NPC candidates 70028

**Inputs** · hail

Source text matches [T00447](../../zones/cauldron/t-cauldron.md#t00447). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00570

**Llara** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cauldron/%23Llara.lua)

NPC candidates 70043

**Inputs** · kanthuk / amstaf / unusual / learn / see / ruathey

Source text matches [T00442](../../zones/cauldron/t-cauldron.md#t00442). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00577

**Nyrien Lyrdarniel** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cauldron/Nyrien_Lyrdarniel.lua)

NPC candidates 70006

**Inputs** · hail / healed

Source text matches [T00448](../../zones/cauldron/t-cauldron.md#t00448). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00578

**Sigan Ilbirkun** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cauldron/Sigan_Ilbirkun.lua)

NPC candidates 70008

**Inputs** · hail / escort

Source text matches [T00449](../../zones/cauldron/t-cauldron.md#t00449). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

