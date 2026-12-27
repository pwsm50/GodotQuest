# Plane of Hate · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A blood](#t01602) · [a Champion of Innoruuk](#t01612) · [a Disciple of Innoruuk](#t01613) · [a Knight of Innoruuk](#t01614) · [a Sage of Innoruuk](#t01615) · [a scorn banshee](#t01616) · [A Very Unpleasant Hand](#t01601) · [A wise](#t01603) · [an Agent of Innoruuk](#t01617) · [an Evangelist of Hate](#t01618) · [an evil little imp](#t01619) · [Filled](#t01604) · [Hand of the Maestro](#t01600) · [Little eggs of evil](#t01605) · [Maestro of Rancor](#t01606) · [ShowEQ Users Are Lame](#t01607) · [Suddenly](#t01608) · [The stench](#t01609) · [thought destroyer](#t01620) · [You really](#t01610) · [You would](#t01611)

## T01602

**A blood** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/A_blood.lua)

NPC candidates 76046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/A_blood.lua#L9) chilling, darkened, streets, echoes |
| event\_enter · - | — | depop\_with\_timer |

## T01612

**a Champion of Innoruuk** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/a_Champion_of_Innoruuk.lua)

NPC candidates 76087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3>8 | event.signal == 1 → evangelist:CalculateDistance(event.self.X, event.self.Y, event.self.Z) \< 60 | [L9 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/a_Champion_of_Innoruuk.lua#L9) Innoruuk, creator, praise, lord |

## T01613

**a Disciple of Innoruuk** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/a_Disciple_of_Innoruuk.lua)

NPC candidates 76215

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3>8 | event.signal == 1 → evangelist:CalculateDistance(event.self.X, event.self.Y, event.self.Z) \< 60 | [L9 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/a_Disciple_of_Innoruuk.lua#L9) Innoruuk, creator, praise, lord |

## T01614

**a Knight of Innoruuk** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/a_Knight_of_Innoruuk.lua)

NPC candidates 76021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3>8 | event.signal == 1 → evangelist:CalculateDistance(event.self.X, event.self.Y, event.self.Z) \< 60 | [L9 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/a_Knight_of_Innoruuk.lua#L9) Innoruuk, creator, praise, lord |

## T01615

**a Sage of Innoruuk** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/a_Sage_of_Innoruuk.lua)

NPC candidates 76346

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3>8 | event.signal == 1 → evangelist:CalculateDistance(event.self.X, event.self.Y, event.self.Z) \< 60 | [L9 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/a_Sage_of_Innoruuk.lua#L9) Innoruuk, creator, praise, lord |

## T01616

**a scorn banshee** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/a_scorn_banshee.lua)

NPC candidates 76302

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3>4 | eq.is\_the\_ruins\_of\_kunark\_enabled() → math.random() \< 0.05 | spawn2 thought\_destroyer · 76387, 0, 0, event.self.X, event.self.Y, event.self.Z, event.self.Heading |

## T01601

**A Very Unpleasant Hand** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/A_Very_Unpleasant_Hand.lua)

NPC candidates 76388

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2700000 |
| event\_timer · 7 | event.self:IsEngaged() | set\_timer "depop", 10000 |
| event\_timer · 9 | otherwise | depop • stop\_timer "depop" |

## T01603

**A wise** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/A_wise.lua)

NPC candidates 76061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/A_wise.lua#L9) Innoruuk, invading, realm · directions |
| event\_enter · - | — | depop\_with\_timer |

## T01617

**an Agent of Innoruuk** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/an_Agent_of_Innoruuk.lua)

NPC candidates 76383

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3>8 | event.signal == 1 → evangelist:CalculateDistance(event.self.X, event.self.Y, event.self.Z) \< 60 | [L9 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/an_Agent_of_Innoruuk.lua#L9) Innoruuk, creator, praise, lord |

## T01618

**an Evangelist of Hate** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/an_Evangelist_of_Hate.lua)

NPC candidates 76026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "spam", 1800000 |
| event\_timer · 7 | client\_list ~= nil | signal an\_Agent\_of\_Innoruuk · 76383, 1 • signal a\_Disciple\_of\_Innoruuk · 76215, 1 • signal a\_Knight\_of\_Innoruuk · 76021, 1 • signal a\_Sage\_of\_Innoruuk · 76346, 1 • signal a\_Champion\_of\_Innoruuk · 76087, 1 |

## T01619

**an evil little imp** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/an_evil_little_imp.lua)

NPC candidates 76386

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 7 | event.self:IsEngaged() | set\_timer "depop", 10000 |
| event\_timer · 9 | otherwise | depop • stop\_timer "depop" |

## T01604

**Filled** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/Filled.lua)

NPC candidates 76053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | set\_timer "depop", 300000 |
| event\_timer · 28 | clientCount \>= 2 | [L29 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/Filled.lua#L29) hardly, looked, person, blood, spill · conflict |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop\_with\_timer |

## T01600

**Hand of the Maestro** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/%23Hand_of_the_Maestro.lua)

NPC candidates 76382

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | eq.is\_the\_scars\_of\_velious\_enabled() | spawn2 A\_Very\_Unpleasant\_Hand · 76388, 0, 0, event.self.X, event.self.Y, event.self.Z, event.self.Heading |

## T01605

**Little eggs of evil** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/Little_eggs_of_evil.lua)

NPC candidates 76049

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 45, xloc + 45, yloc - 45, yloc + 45, zloc - 45, zloc + 45 |
| event\_enter · - | — | spawn2 an\_evil\_little\_imp · 76386, 0, 0, event.self.X+math.random(-5,5), event.self.Y+math.random(-5,5), event.self.Z, math.random(0, 250) |
| event\_enter · - | — | depop\_with\_timer |

## T01606

**Maestro of Rancor** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/Maestro_of_Rancor.lua)

NPC candidates 76006, 76011

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | eq.is\_current\_expansion\_the\_ruins\_of\_kunark() | spawn2 #Hand\_of\_the\_Maestro · 76382, 0, 0, event.self.X, event.self.Y, event.self.Z, event.self.Heading |

## T01607

**ShowEQ Users Are Lame** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/ShowEQ_Users_Are_Lame.lua)

NPC candidates 76048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 45, xloc + 45, yloc - 45, yloc + 45, zloc - 45, zloc + 45 |
| event\_enter · - | — | depop\_with\_timer |

## T01608

**Suddenly** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/Suddenly.lua)

NPC candidates 76391

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | set\_timer "depop", 300000 |
| event\_timer · 28 | clientCount \>= 3 | [L29 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/Suddenly.lua#L29) Which, corrupted, paranoid, members, party, fail · conflict, question |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop\_with\_timer |

## T01609

**The stench** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/The_stench.lua)

NPC candidates 76390

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/The_stench.lua#L9) overpowering, decay |
| event\_enter · - | — | depop\_with\_timer |

## T01620

**thought destroyer** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/thought_destroyer.lua)

NPC candidates 76387

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 7 | event.self:IsEngaged() | set\_timer "depop", 10000 |
| event\_timer · 9 | otherwise | depop • stop\_timer "depop" |

## T01610

**You really** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/You_really.lua)

NPC candidates 76389

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/You_really.lua#L9) place, hate |
| event\_enter · - | — | depop\_with\_timer |

## T01611

**You would** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/You_would.lua)

NPC candidates 76058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 25, zloc + 25 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/hateplane/You_would.lua#L9) dimension, hellish, rather, safe, warm |
| event\_enter · - | — | depop\_with\_timer |

