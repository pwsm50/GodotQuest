# kedge\_tryout · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a golden haired mermaid](#q02435) · [a shimmering sailfin](#q02436) · [a swirlspine seahorse](#q02437) · [Swirlspine Guardian](#q02434) · [tainted seahorse](#q02438)

## Q02435

**a golden haired mermaid** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kedge_tryout/a_golden_haired_mermaid.lua)

NPC candidates 64596

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_timer · - | — | depop\_with\_timer |

## Q02436

**a shimmering sailfin** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kedge_tryout/a_shimmering_sailfin.lua)

NPC candidates 64575

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · 2 | math.random(100) \< 75 | CastSpell 1017, player.ID |

## Q02437

**a swirlspine seahorse** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kedge_tryout/a_swirlspine_seahorse.lua)

NPC candidates 64549

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 45 | spawn2 Swirlspine\_Guardian · 64592, 0, 0, 133, -22, -283, 0 |

## Q02434

**Swirlspine Guardian** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kedge_tryout/Swirlspine_Guardian.lua)

NPC candidates 64092, 64592

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1500000 |
| event\_timer · - | — | depop |

## Q02438

**tainted seahorse** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/kedge_tryout/tainted_seahorse.lua)

NPC candidates 64548

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_seahorse · 64550, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

