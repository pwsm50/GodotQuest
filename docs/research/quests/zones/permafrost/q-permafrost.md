# Permafrost Caverns · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Lady Vox](#q03064) · [Scout Janomin](#q03062) · [Scout Janomin](#q03065) · [The Icebound Spirit](#q03063) · [Zehkes the Great Storm](#q03066)

## Q03064

**Lady Vox** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/permafrost/Lady_Vox.lua)

NPC candidates 73057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 14 | e.joined | set\_timer "1", 1000 |
| event\_combat · 16 | otherwise | stop\_timer "1" |
| event\_signal · 31 | e.signal == 1 | [L32 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/permafrost/Lady_Vox.lua#L32) Sleeper, Norrath, glorious, begin, exile, stirs |

## Q03062

**Scout Janomin** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/permafrost/%23Scout_Janomin.lua)

NPC candidates 73083

Source text matches [T02827](../../zones/permafrost/t-permafrost.md#t02827). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03065

**Scout Janomin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/permafrost/Scout_Janomin.lua)

NPC candidates 73083

**Inputs** · hail

Source text matches [T02830](../../zones/permafrost/t-permafrost.md#t02830). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03063

**The Icebound Spirit** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/permafrost/%23The_Icebound_Spirit.lua)

NPC candidates 73107

Source text matches [T02828](../../zones/permafrost/t-permafrost.md#t02828). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03066

**Zehkes the Great Storm** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/permafrost/Zehkes_the_Great_Storm.lua)

NPC candidates 73007

Source text matches [T02831](../../zones/permafrost/t-permafrost.md#t02831). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

