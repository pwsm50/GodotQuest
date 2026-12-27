# Liberated Citadel of Runnyeye · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A layer](#i06007) · [a pile of mold](#i06017) · [A sharp rock](#i06008) · [a sporeling](#i06018) · [An unbelievable](#i06009) · [default](#i06019) · [If the](#i06010) · [Lord Pickclaw](#i06005) · [Perhaps](#i06011) · [Progressing](#i06012) · [The constant](#i06013) · [The Sporali Moldmaster](#i06006) · [Thoughts](#i06014) · [You are](#i06015) · [You feel](#i06016)

## I06007

**A layer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/A_layer.lua)

NPC candidates 11156

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/A_layer.lua#L3) smelling, floors, coats, slime, feet • depop\_with\_timer |

## I06017

**a pile of mold** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/a_pile_of_mold.lua)

NPC candidates 11154

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L2 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/a_pile_of_mold.lua#L2) erupts, spores, cloud |
| event\_combat · - | — | spawn2 a\_sporeling · 11164, 0, 0, NPC.X + math.random (-5,5), NPC.Y + math.random(-5,5), NPC.Z, NPC.Heading |
| event\_combat · - | — | depop\_with\_timer |

## I06008

**A sharp rock** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/A_sharp_rock.lua)

NPC candidates 11159

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/A_sharp_rock.lua#L3) banging, ceiling, falls, head · question • depop\_with\_timer |

## I06018

**a sporeling** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/a_sporeling.lua)

NPC candidates 11164

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 180 \* 1000 |
| event\_timer · 8 | e.timer == "depop" | stop\_timer "depop" • depop |

## I06009

**An unbelievable** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/An_unbelievable.lua)

NPC candidates 11153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/An_unbelievable.lua#L3) stench, fills • depop\_with\_timer |

## I06019

**default** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/default.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 6>16>17>20 | player:IsTaskActive(5784) → quest\_npc → math.random(100) \<= 30 → otherwise | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/default.lua#L21) impression, pattern, perfect, search, bags · directions |

## I06010

**If the** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/If_the.lua)

NPC candidates 11158

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/If_the.lua#L3) Rivervale, Probably, Wall, foolish, goblins, indeed, people, simply · question • depop\_with\_timer |

## I06005

**Lord Pickclaw** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/%2523Lord_Pickclaw.lua)

NPC candidates 11017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · - | — | depop\_with\_timer |

## I06011

**Perhaps** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/Perhaps.lua)

NPC candidates 11160

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/Perhaps.lua#L3) storytellers, bards, death, sing, song · conflict • depop\_with\_timer |

## I06012

**Progressing** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/Progressing.lua)

NPC candidates 11151

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/Progressing.lua#L3) citadel, further, prove, idea • depop\_with\_timer |

## I06013

**The constant** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/The_constant.lua)

NPC candidates 11152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/The_constant.lua#L3) passageways, throughout, gibberish, goblins, yowling • depop\_with\_timer |

## I06006

**The Sporali Moldmaster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/%2523The_Sporali_Moldmaster.lua)

NPC candidates 11124

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_sporeling · 11164, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_sporeling · 11164, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_sporeling · 11164, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I06014

**Thoughts** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/Thoughts.lua)

NPC candidates 11163

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/Thoughts.lua#L3) Thoughts, treasures, certain, painful, death, deter · conflict • depop\_with\_timer |

## I06015

**You are** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/You_are.lua)

NPC candidates 11148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/You_are.lua#L3) moldmaster, alone, quite, dark, meet • depop\_with\_timer |

## I06016

**You feel** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/You_feel.lua)

NPC candidates 11161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/runnyeye/You_feel.lua#L3) Goblin, Lord, Brave, challenge, foolish, lair · question • depop\_with\_timer |

