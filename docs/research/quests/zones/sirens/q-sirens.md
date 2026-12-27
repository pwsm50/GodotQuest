# Siren's Grotto · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Agent of Druzzil](#q04721)

## Q04721

**Agent of Druzzil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/sirens/Agent_of_Druzzil.lua)

NPC candidates 1200021

**Inputs** · Hail / bod

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/sirens/Agent_of_Druzzil.lua#L5) \[bodies\] · Dragons, Western, Wastes, Dragon, Sea, Cobalt, Scar, distribution, preventing, encounter, specific, temporal · greeting · variable |
| event\_say · 6 | e.message:findi("bod") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/sirens/Agent_of_Druzzil.lua#L7) Allow, can't, body · directions, question • CastSpell 982, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

