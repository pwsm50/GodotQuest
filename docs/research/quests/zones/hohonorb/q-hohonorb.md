# Temple of Marr · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Planar Projection](#q01888) · [Edium, Guardian of Marr](#q01889) · [Halon of Marr](#q01890) · [Lord Mithaniel Marr](#q01891) · [Ralthazor, Champion of Marr](#q01892)

## Q01888

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonorb/A_Planar_Projection.lua)

NPC candidates 205156, 221042, 208207, 200269, 214322, 214323, 214324, 220025, 207317, 212420, 218398

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 17 | e.timer == "depop" | depop |
| event\_say · 27>29>31 | e.message:findi("hail") and ProjectionEligibility.CanFlag(NPC, player) and flags \<= FLAG\_LIMIT → not qglobals.mmarr and not qglobals.cipher → qglobals.hohtrials and qglobals.hohtrials == "111" | [L32 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonorb/A_Planar_Projection.lua#L32) Planar, Projection's, Mithaniel, Marr, Suddenly, Maelin, unintelligible, possessions, knowledge, recognize, sensation · directions • [L34 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonorb/A_Planar_Projection.lua#L34) character, received, flag • set\_global "mmarr", "1", 5, "F" |
| event\_say · 27>29>31>37 | e.message:findi("hail") and ProjectionEligibility.CanFlag(NPC, player) and flags \<= FLAG\_LIMIT → not qglobals.mmarr and not qglobals.cipher → qglobals.hohtrials and qglobals.hohtrials == "111" → qglobals.cl\_mmarr | delete\_global "cl\_mmarr" |
| event\_say · 27>29>40 | e.message:findi("hail") and ProjectionEligibility.CanFlag(NPC, player) and flags \<= FLAG\_LIMIT → not qglobals.mmarr and not qglobals.cipher → not qglobals.cl\_mmarr | [L41 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonorb/A_Planar_Projection.lua#L41) Planar, Projection's, Knowledge, Mithaniel, Marr, understand, defeating, revealed, thoughts, however • [L43 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonorb/A_Planar_Projection.lua#L43) checklist, received, flag • set\_global "cl\_mmarr", "1", 5, "F" |
| event\_say · 27>48>50 | e.message:findi("hail") and ProjectionEligibility.CanFlag(NPC, player) and flags \<= FLAG\_LIMIT → not qglobals.zebuxoruk and not qglobals.mmarr\_book → qglobals.hohtrials and qglobals.hohtrials == "111" | set\_global "mmarr\_book", "1", 5, "F" |
| event\_say · 27>48>50>54 | e.message:findi("hail") and ProjectionEligibility.CanFlag(NPC, player) and flags \<= FLAG\_LIMIT → not qglobals.zebuxoruk and not qglobals.mmarr\_book → qglobals.hohtrials and qglobals.hohtrials == "111" → qglobals.cl\_mmarr\_book | delete\_global "cl\_mmarr\_book" |
| event\_say · 27>48>57 | e.message:findi("hail") and ProjectionEligibility.CanFlag(NPC, player) and flags \<= FLAG\_LIMIT → not qglobals.zebuxoruk and not qglobals.mmarr\_book → not qglobals.cl\_mmarr\_book | set\_global "cl\_mmarr\_book", "1", 5, "F" |

## Q01889

**Edium, Guardian of Marr** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonorb/Edium%2C_Guardian_of_Marr.lua)

NPC candidates 220021

Source text matches [T01739](../../zones/hohonorb/t-hohonorb.md#t01739). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01890

**Halon of Marr** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonorb/Halon_of_Marr.lua)

NPC candidates 220022

Source text matches [T01740](../../zones/hohonorb/t-hohonorb.md#t01740). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01891

**Lord Mithaniel Marr** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonorb/Lord_Mithaniel_Marr.lua)

NPC candidates 220020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | SetTimer 1 |
| event\_signal · 21 | e.signal == 1 | set\_timer "check", 3000 |
| event\_combat · 32 | e.joined | set\_timer "bounds", 5000 |
| event\_combat · 34 | otherwise | stop\_timer "bounds" |
| event\_timer · 41>42 | e.timer == "bounds" → NPC.X \< 2200 | CastSpell 3230, NPC.ID |
| event\_timer · 48 | e.timer == "check" | stop\_timer e.timer |

## Q01892

**Ralthazor, Champion of Marr** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hohonorb/Ralthazor%2C_Champion_of_Marr.lua)

NPC candidates 220012

Source text matches [T01742](../../zones/hohonorb/t-hohonorb.md#t01742). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

