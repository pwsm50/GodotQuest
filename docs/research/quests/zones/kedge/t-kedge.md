# Kedge Keep · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a golden haired mermaid](#t02228) · [a shimmering sailfin](#t02229) · [a swirlspine seahorse](#t02230) · [Phinigel Autropos](#t02226) · [Swirlspine Guardian](#t02227) · [tainted seahorse](#t02231)

## T02228

**a golden haired mermaid** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kedge/a_golden_haired_mermaid.lua)

NPC candidates 64096

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_timer · - | — | depop\_with\_timer |

## T02229

**a shimmering sailfin** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kedge/a_shimmering_sailfin.lua)

NPC candidates 64075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · 2 | math.random(100) \< 75 | CastSpell 1017, player.ID |

## T02230

**a swirlspine seahorse** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kedge/a_swirlspine_seahorse.lua)

NPC candidates 64049

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 45 | spawn2 Swirlspine\_Guardian · 64092, 0, 0, 133, -22, -283, 0 |

## T02226

**Phinigel Autropos** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kedge/Phinigel_Autropos.lua)

NPC candidates 64001

See the source for control flow or shared behavior.

## T02227

**Swirlspine Guardian** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kedge/Swirlspine_Guardian.lua)

NPC candidates 64092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1500000 |
| event\_timer · - | — | depop |

## T02231

**tainted seahorse** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kedge/tainted_seahorse.lua)

NPC candidates 64048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_seahorse · 64050, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

