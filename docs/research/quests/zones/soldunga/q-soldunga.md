# Solusek's Eye · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Marfen Binkdirple](#q04813) · [player](#q04814) · [safetynet](#q04812)

## Q04813

**Marfen Binkdirple** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldunga/Marfen_Binkdirple.lua)

NPC candidates 31080

Source text matches [T04566](../../zones/soldunga/t-soldunga.md#t04566). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04814

**player** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldunga/player.lua)

Source text matches [T04567](../../zones/soldunga/t-soldunga.md#t04567). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04812

**safetynet** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldunga/%23safetynet.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 5, xloc + 5, yloc - 5, yloc + 5 |
| event\_enter · - | — | MovePC 31, -485, -476, 73 |

