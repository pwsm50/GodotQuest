# Plane of Hate (Instanced) · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A blood](#q01733) · [a Champion of Innoruuk](#q01742) · [a Disciple of Innoruuk](#q01743) · [a Knight of Innoruuk](#q01744) · [a Sage of Innoruuk](#q01745) · [a scorn banshee](#q01746) · [A Very Unpleasant Hand](#q01732) · [A wise](#q01734) · [an Agent of Innoruuk](#q01747) · [an Evangelist of Hate](#q01748) · [an evil little imp](#q01749) · [Filled](#q01735) · [Hand of the Maestro](#q01731) · [Little eggs of evil](#q01736) · [ShowEQ Users Are Lame](#q01737) · [Suddenly](#q01738) · [The stench](#q01739) · [thought destroyer](#q01750) · [You really](#q01740) · [You would](#q01741)

## Q01733

**A blood** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/A_blood.lua)

NPC candidates 76046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/A_blood.lua#L9) chilling, darkened, streets, echoes |
| event\_enter · - | — | depop\_with\_timer |

## Q01742

**a Champion of Innoruuk** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/a_Champion_of_Innoruuk.lua)

NPC candidates 76087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3>8 | event.signal == 1 → evangelist:CalculateDistance(event.self.X, event.self.Y, event.self.Z) \< 60 | [L9 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/a_Champion_of_Innoruuk.lua#L9) Innoruuk, creator, praise, lord |

## Q01743

**a Disciple of Innoruuk** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/a_Disciple_of_Innoruuk.lua)

NPC candidates 76215

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3>8 | event.signal == 1 → evangelist:CalculateDistance(event.self.X, event.self.Y, event.self.Z) \< 60 | [L9 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/a_Disciple_of_Innoruuk.lua#L9) Innoruuk, creator, praise, lord |

## Q01744

**a Knight of Innoruuk** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/a_Knight_of_Innoruuk.lua)

NPC candidates 76021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3>8 | event.signal == 1 → evangelist:CalculateDistance(event.self.X, event.self.Y, event.self.Z) \< 60 | [L9 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/a_Knight_of_Innoruuk.lua#L9) Innoruuk, creator, praise, lord |

## Q01745

**a Sage of Innoruuk** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/a_Sage_of_Innoruuk.lua)

NPC candidates 76346

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3>8 | event.signal == 1 → evangelist:CalculateDistance(event.self.X, event.self.Y, event.self.Z) \< 60 | [L9 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/a_Sage_of_Innoruuk.lua#L9) Innoruuk, creator, praise, lord |

## Q01746

**a scorn banshee** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/a_scorn_banshee.lua)

NPC candidates 76302

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | math.random(100) \<= 15 | spawn2 thought\_destroyer · 76387, 0, 0, event.self.X, event.self.Y, event.self.Z, event.self.Heading |

## Q01732

**A Very Unpleasant Hand** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/A_Very_Unpleasant_Hand.lua)

NPC candidates 76388

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2700000 |
| event\_timer · 7 | event.self:IsEngaged() | set\_timer "depop", 10000 |
| event\_timer · 9 | otherwise | depop • stop\_timer "depop" |

## Q01734

**A wise** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/A_wise.lua)

NPC candidates 76061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/A_wise.lua#L9) Innoruuk, invading, realm · directions |
| event\_enter · - | — | depop\_with\_timer |

## Q01747

**an Agent of Innoruuk** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/an_Agent_of_Innoruuk.lua)

NPC candidates 76383

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3>8 | event.signal == 1 → evangelist:CalculateDistance(event.self.X, event.self.Y, event.self.Z) \< 60 | [L9 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/an_Agent_of_Innoruuk.lua#L9) Innoruuk, creator, praise, lord |

## Q01748

**an Evangelist of Hate** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/an_Evangelist_of_Hate.lua)

NPC candidates 76026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "spam", 1800000 |
| event\_timer · 7 | client\_list ~= nil | signal an\_Agent\_of\_Innoruuk · 76383, 1 • signal a\_Disciple\_of\_Innoruuk · 76215, 1 • signal a\_Knight\_of\_Innoruuk · 76021, 1 • signal a\_Sage\_of\_Innoruuk · 76346, 1 • signal a\_Champion\_of\_Innoruuk · 76087, 1 |

## Q01749

**an evil little imp** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/an_evil_little_imp.lua)

NPC candidates 76386

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 7 | event.self:IsEngaged() | set\_timer "depop", 10000 |
| event\_timer · 9 | otherwise | depop • stop\_timer "depop" |

## Q01735

**Filled** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/Filled.lua)

NPC candidates 76053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | set\_timer "depop", 300000 |
| event\_timer · 28 | clientCount \>= 2 | [L29 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/Filled.lua#L29) hardly, looked, person, blood, spill · conflict |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop\_with\_timer |

## Q01731

**Hand of the Maestro** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/%23Hand_of_the_Maestro.lua)

NPC candidates 76382

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Very\_Unpleasant\_Hand · 76388, 0, 0, event.self.X, event.self.Y, event.self.Z, event.self.Heading |

## Q01736

**Little eggs of evil** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/Little_eggs_of_evil.lua)

NPC candidates 76049

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 45, xloc + 45, yloc - 45, yloc + 45, zloc - 45, zloc + 45 |
| event\_enter · - | — | spawn2 an\_evil\_little\_imp · 76386, 0, 0, event.self.X+math.random(-5,5), event.self.Y+math.random(-5,5), event.self.Z, math.random(0, 250) |
| event\_enter · - | — | depop\_with\_timer |

## Q01737

**ShowEQ Users Are Lame** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/ShowEQ_Users_Are_Lame.lua)

NPC candidates 76048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 45, xloc + 45, yloc - 45, yloc + 45, zloc - 45, zloc + 45 |
| event\_enter · - | — | depop\_with\_timer |

## Q01738

**Suddenly** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/Suddenly.lua)

NPC candidates 76391

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | set\_timer "depop", 300000 |
| event\_timer · 28 | clientCount \>= 3 | [L29 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/Suddenly.lua#L29) Which, corrupted, paranoid, members, party, fail · conflict, question |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop\_with\_timer |

## Q01739

**The stench** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/The_stench.lua)

NPC candidates 76390

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/The_stench.lua#L9) overpowering, decay |
| event\_enter · - | — | depop\_with\_timer |

## Q01750

**thought destroyer** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/thought_destroyer.lua)

NPC candidates 76387

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 7 | event.self:IsEngaged() | set\_timer "depop", 10000 |
| event\_timer · 9 | otherwise | depop • stop\_timer "depop" |

## Q01740

**You really** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/You_really.lua)

NPC candidates 76389

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/You_really.lua#L9) place, hate |
| event\_enter · - | — | depop\_with\_timer |

## Q01741

**You would** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/You_would.lua)

NPC candidates 76058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hate_instanced/You_would.lua#L9) dimension, hellish, rather, safe, warm |
| event\_enter · - | — | depop\_with\_timer |

