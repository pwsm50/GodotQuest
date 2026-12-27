# Kedge Keep · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a shimmering sailfin](#i03603) · [a swirlspine seahorse](#i03604) · [Phinigel Autropos](#i03601) · [Swirlspine Guardian](#i03602) · [tainted seahorse](#i03605)

## I03603

**a shimmering sailfin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kedge/a_shimmering_sailfin.lua)

NPC candidates 64043, 64075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | CastSpell 1017, NPC.ID |

## I03604

**a swirlspine seahorse** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kedge/a_swirlspine_seahorse.lua)

NPC candidates 64049, 64051, 64024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 45 | spawn2 Swirlspine\_Guardian · 64092, 0, 0, 133, -22, -283, 0 |

## I03601

**Phinigel Autropos** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kedge/Phinigel_Autropos.lua)

NPC candidates 64001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "help", 5 \* 60 \* 1000 • HelpMe HelpMe e |
| event\_combat · 5 | otherwise | stop\_timer "help" |
| event\_timer · 11 | e.timer == "help" | HelpMe HelpMe e |
| HelpMe · 19 | npc.valid and (npc.NPCTypeID == 64092) | MoveTo NPC.X, NPC.Y, NPC.Z, 0, true |

## I03602

**Swirlspine Guardian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kedge/Swirlspine_Guardian.lua)

NPC candidates 64092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1500000 |
| event\_timer · - | — | depop |

## I03605

**tainted seahorse** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kedge/tainted_seahorse.lua)

NPC candidates 64048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_seahorse · 64050, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

