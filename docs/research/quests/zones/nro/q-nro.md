# Northern Desert of Ro · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Dorn B-Dynn](#q02856) · [pirate runners skiff](#q02858) · [player](#q02859) · [Translocator Seranin](#q02857)

## Q02856

**Dorn B-Dynn** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nro/Dorn_B-Dynn.lua)

NPC candidates 34082

**Inputs** · attend to business / shelter / Zimbittle sent me / Mukk / Goonda

Source text matches [T02622](../../zones/nro/t-nro.md#t02622). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02858

**pirate runners skiff** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nro/pirate_runners_skiff.lua)

NPC candidates 843

Source text matches [T02623](../../zones/nro/t-nro.md#t02623). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02859

**player** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nro/player.lua)

Source text matches [T02624](../../zones/nro/t-nro.md#t02624). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02857

**Translocator Seranin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nro/Translocator_Seranin.lua)

NPC candidates 1501022

**Inputs** · hail / Iceclad

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nro/Translocator_Seranin.lua#L3) \[Iceclad\] · Iceclad, malfunctioning, gnomes, boats, seems |
| event\_say · 4 | e.message:findi("Iceclad") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nro/Translocator_Seranin.lua#L5) Teleporting, Iceclad, travels, safe • MovePC 110, 340, 5330, -16.90, 130 |

