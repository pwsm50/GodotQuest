# Liberated Citadel of Runnyeye · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A layer](#t03915) · [a pile of mold](#t03926) · [a Runnyeye Conscript](#t03924) · [a Runnyeye Trustee](#t03925) · [A sharp rock](#t03916) · [If the](#t03917) · [Lord Pickclaw](#t03913) · [Perhaps](#t03918) · [Progressing](#t03919) · [The constant](#t03920) · [The Sporali Moldmaster](#t03914) · [Thoughts](#t03921) · [You are](#t03922) · [You feel](#t03923)

## T03915

**A layer** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/A_layer.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/A_layer.lua#L9) smelling, floors, coats, slime, feet |
| event\_enter · - | — | depop\_with\_timer |

## T03926

**a pile of mold** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/a_pile_of_mold.lua)

NPC candidates 11154

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/a_pile_of_mold.lua#L9) erupts, spores, cloud |
| event\_enter · - | — | spawn2 a\_sporeling · 11000, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · - | — | depop\_with\_timer |

## T03924

**a Runnyeye Conscript** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/a_Runnyeye_Conscript.lua)

NPC candidates 11028, 11174

See the source for control flow or shared behavior.

## T03925

**a Runnyeye Trustee** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/a_Runnyeye_Trustee.lua)

NPC candidates 11134

See the source for control flow or shared behavior.

## T03916

**A sharp rock** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/A_sharp_rock.lua)

NPC candidates 11176

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/A_sharp_rock.lua#L9) banging, ceiling, falls, head · question |
| event\_enter · - | — | depop\_with\_timer |

## T03917

**If the** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/If_the.lua)

NPC candidates 11158

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/If_the.lua#L9) Rivervale, Probably, Wall, foolish, goblins, indeed, people, simply · question |
| event\_enter · - | — | depop\_with\_timer |

## T03913

**Lord Pickclaw** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/%23Lord_Pickclaw.lua)

NPC candidates 11017

**Inputs** · hail / xorbb / ritual

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · - | — | depop\_with\_timer |
| event\_say · 20 | e.message:findi("hail") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/%23Lord_Pickclaw.lua#L21) Xorbb, challenges, attempts, hesitate, subjects, command · hunt, greeting, question · variable |
| event\_say · 22 | e.message:findi("xorbb") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/%23Lord_Pickclaw.lua#L23) Surely, Xorbb, Beholder, Gorge, Mark, controlling, advantage, ancestral, enslaving, subjected · question |
| event\_say · 24 | e.message:findi("ritual") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/%23Lord_Pickclaw.lua#L25) Pickclaw, Runnyeye, Xorbb, Serpent's, Spine, Xorbb's, High, Pickclaws, complacent, themselves, corrupted, captured, careless · request, conflict |

## T03918

**Perhaps** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/Perhaps.lua)

NPC candidates 11160

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/Perhaps.lua#L9) storytellers, bards, death, sing, song · conflict |
| event\_enter · - | — | depop\_with\_timer |

## T03919

**Progressing** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/Progressing.lua)

NPC candidates 11175

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/Progressing.lua#L9) citadel, further, prove, idea |
| event\_enter · - | — | depop\_with\_timer |

## T03920

**The constant** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/The_constant.lua)

NPC candidates 11152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/The_constant.lua#L9) passageways, throughout, gibberish, goblins, yowling |
| event\_enter · - | — | depop\_with\_timer |

## T03914

**The Sporali Moldmaster** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/%23The_Sporali_Moldmaster.lua)

NPC candidates 11124

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_sporeling · 11000, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T03921

**Thoughts** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/Thoughts.lua)

NPC candidates 11163

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/Thoughts.lua#L9) Thoughts, treasures, certain, painful, death, deter · conflict |
| event\_enter · - | — | depop\_with\_timer |

## T03922

**You are** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/You_are.lua)

NPC candidates 11148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/You_are.lua#L9) moldmaster, alone, quite, dark, meet |
| event\_enter · - | — | depop\_with\_timer |

## T03923

**You feel** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/You_feel.lua)

NPC candidates 11161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 25, xloc + 25, yloc - 25, yloc + 25, zloc - 3, zloc + 6 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/runnyeye/You_feel.lua#L9) Goblin, Lord, Brave, challenge, foolish, lair · question |
| event\_enter · - | — | depop\_with\_timer |

