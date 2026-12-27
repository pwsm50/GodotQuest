# Guk · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a saltwater croc](#q01681) · [an ancient croc](#q01682) · [an old froglok](#q01683) · [croc trigger](#q01684)

## Q01681

**a saltwater croc** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/guktop/a_saltwater_croc.lua)

NPC candidates 65134

Source text matches [T01551](../../zones/guktop/t-guktop.md#t01551). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01682

**an ancient croc** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/guktop/an_ancient_croc.lua)

NPC candidates 65139

Source text matches [T01552](../../zones/guktop/t-guktop.md#t01552). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01683

**an old froglok** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/guktop/an_old_froglok.lua)

NPC candidates 65002

**Inputs** · hail / mask / help

Source text matches [T01553](../../zones/guktop/t-guktop.md#t01553). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01684

**croc trigger** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/guktop/croc_trigger.lua)

NPC candidates 65150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | croc\_spawns croc\_spawns |
| croc\_spawns · 12 | RandomNumber \<=45 | spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 470, 1661, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 462, 1653, -70, 66 |
| croc\_spawns · 16 | RandomNumber \> 45 and RandomNumber \<= 73 | spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 470, 1661, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 462, 1653, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 450, 1661, -70, 66 |
| croc\_spawns · 21 | RandomNumber \> 73 and RandomNumber \<= 85 | spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 470, 1661, -70, 66 |
| croc\_spawns · 24 | RandomNumber \> 85 and RandomNumber \<= 95 | spawn2 an\_ancient\_croc · 65139, 0, 0, 462, 1653, -70, 66 |
| croc\_spawns · 27 | RandomNumber \> 95 and RandomNumber \<= 98 | spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 470, 1661, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 462, 1653, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 450, 1661, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 459, 1671, -70, 66 |
| croc\_spawns · 33 | RandomNumber \> 98 | spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 470, 1661, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 462, 1653, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 450, 1661, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 459, 1671, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 480, 1667, -70, 66 |
| event\_signal · 45 | CrocUp == 0 | set\_timer "spawn timer", 487500 |
| event\_timer · 51 | e.timer == "spawn timer" | croc\_spawns croc\_spawns • stop\_timer "spawn timer" |

