# The Grey · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a boulder fiend](#t05195) · [a boulderling](#t05196) · [a creature](#t05197) · [A foreboding](#t05187) · [A plain](#t05188) · [a stone beast](#t05198) · [a Xakra Sei](#t05193) · [a Xakra Shah](#t05194) · [An airless](#t05189) · [Boulder](#t05185) · [Stonehand](#t05186) · [The sand](#t05190) · [The skin](#t05191) · [Your breath](#t05192)

## T05195

**a boulder fiend** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/a_boulder_fiend.lua)

NPC candidates 171006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T05196

**a boulderling** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/a_boulderling.lua)

NPC candidates 171004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T05197

**a creature** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/a_creature.lua)

NPC candidates 171062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 65, ex + 65, ey - 65, ey + 65, ez - 60, ez + 60 |
| event\_enter · - | — | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/a_creature.lua#L11) amongst, living, leaps, rocks, stone |
| event\_enter · 13 | creature \< 30 | spawn2 a\_boulderling · 171004, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_boulderling · 171004, 0, 0, NPC.X+ 5, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_boulderling · 171004, 0, 0, NPC.X, NPC.Y + 5, NPC.Z, NPC.Heading |
| event\_enter · 17 | creature \< 60 | spawn2 a\_boulder\_fiend · 171006, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_boulder\_fiend · 171006, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · 20 | creature \< 80 | spawn2 a\_stone\_beast · 171007, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · 22 | creature \< 90 | spawn2 #Boulder · 171008, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · 24 | otherwise | spawn2 #Stonehand · 171009, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · - | — | depop\_with\_timer |

## T05187

**A foreboding** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/A_foreboding.lua)

NPC candidates 171066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/A_foreboding.lua#L9) foreboding, pyramid, deeper, tunnel, seems |

## T05188

**A plain** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/A_plain.lua)

NPC candidates 171070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/A_plain.lua#L9) distance, extends, plain, grey, void |

## T05198

**a stone beast** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/a_stone_beast.lua)

NPC candidates 171007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T05193

**a Xakra Sei** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/a_Xakra_Sei.lua)

NPC candidates 171001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T05194

**a Xakra Shah** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/a_Xakra_Shah.lua)

NPC candidates 171003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T05189

**An airless** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/An_airless.lua)

NPC candidates 171072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/An_airless.lua#L9) seemingly, stretches, airless, devoid, front |

## T05185

**Boulder** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/%23Boulder.lua)

NPC candidates 171008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T05186

**Stonehand** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/%23Stonehand.lua)

NPC candidates 171009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T05190

**The sand** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/The_sand.lua)

NPC candidates 171005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/The_sand.lua#L5) explodes, violent, motion, feet • spawn2 eq.ChooseRandom(171001,171003), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T05191

**The skin** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/The_skin.lua)

NPC candidates 171011

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/The_skin.lua#L9) reaction, tightens, vacuum, eyes, skin |

## T05192

**Your breath** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/Your_breath.lua)

NPC candidates 171061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thegrey/Your_breath.lua#L9) airless, catches, breath, space, step |

