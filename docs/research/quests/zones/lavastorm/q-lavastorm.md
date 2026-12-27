# Lavastorm Mountains · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a fire sprite](#q02526) · [Agent of Druzzil](#q02523) · [Eejag](#q02524) · [goblin runner](#q02527) · [goblin scout](#q02528) · [Ruathey](#q02522) · [Tizina](#q02525)

## Q02526

**a fire sprite** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lavastorm/a_fire_sprite.lua)

NPC candidates 27113

**Inputs** · hail / challenge eejag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lavastorm/a_fire_sprite.lua#L3) ignores |
| event\_say · 4 | e.message:findi("challenge eejag") | unique\_spawn Eejag · 27119, 0, 0, 298, 1037, -60, 0 |

## Q02523

**Agent of Druzzil** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lavastorm/Agent_of_Druzzil.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lavastorm/Agent_of_Druzzil.lua#L13) mortal · greeting |

## Q02524

**Eejag** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lavastorm/Eejag.lua)

NPC candidates 27119

Source text matches [T02314](../../zones/lavastorm/t-lavastorm.md#t02314). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02527

**goblin runner** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lavastorm/goblin_runner.lua)

NPC candidates 27129

Source text matches [T02317](../../zones/lavastorm/t-lavastorm.md#t02317). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02528

**goblin scout** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lavastorm/goblin_scout.lua)

NPC candidates 27003

Source text matches [T02318](../../zones/lavastorm/t-lavastorm.md#t02318). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02522

**Ruathey** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lavastorm/%23Ruathey.lua)

NPC candidates 27063

**Inputs** · hail / sword / bag

Source text matches [T02313](../../zones/lavastorm/t-lavastorm.md#t02313). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02525

**Tizina** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lavastorm/Tizina.lua)

NPC candidates 27018

Source text matches [T02315](../../zones/lavastorm/t-lavastorm.md#t02315). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

