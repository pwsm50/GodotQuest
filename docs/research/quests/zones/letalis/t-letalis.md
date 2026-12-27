# Mons Letalis · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Lesser Spire Spirit](#t02319) · [A Lesser Spire Spirit](#t02320) · [A ShikNar Egg Pod](#t02321) · [A thin wind](#t02322) · [Something](#t02323) · [The air](#t02324) · [The area](#t02325) · [The ceaseless](#t02326) · [The clatter](#t02327) · [The deep](#t02328) · [The landscape](#t02329) · [The looming](#t02330) · [The sky](#t02331)

## T02319

**A Lesser Spire Spirit** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/%23A_Lesser_Spire_Spirit.lua)

NPC candidates 169046, 169198

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T02320

**A Lesser Spire Spirit** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/A_Lesser_Spire_Spirit_.lua)

NPC candidates 169046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/A_Lesser_Spire_Spirit_.lua#L9) calesces, ground |
| event\_enter · - | — | spawn2 #A\_Lesser\_Spire\_Spirit · 169002, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_enter · - | — | depop\_with\_timer |

## T02321

**A ShikNar Egg Pod** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/A_ShikNar_Egg_Pod.lua)

NPC candidates 169056

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/A_ShikNar_Egg_Pod.lua#L9) hatchlings, releasing, cracks, hungry, open |
| event\_enter · 11 | rand \< 30 | spawn2 A\_ShikNar\_Hatchling · 169001, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_enter · 13 | rand \< 60 | spawn2 A\_ShikNar\_Hatchling · 169001, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • spawn2 A\_ShikNar\_Hatchling · 169001, 0, 0, NPC.X + 10, NPC.Y + 10, NPC.Z, 0 |
| event\_enter · 16 | otherwise | spawn2 A\_ShikNar\_Hatchling · 169001, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • spawn2 A\_ShikNar\_Hatchling · 169001, 0, 0, NPC.X + 10, NPC.Y + 10, NPC.Z, 0 • spawn2 A\_ShikNar\_Hatchling · 169001, 0, 0, NPC.X - 10, NPC.Y - 10, NPC.Z, 0 |
| event\_enter · - | — | depop\_with\_timer |

## T02322

**A thin wind** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/A_thin_wind.lua)

NPC candidates 169108

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/A_thin_wind.lua#L9) canyons, wails |
| event\_enter · - | — | depop\_with\_timer |

## T02323

**Something** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/Something.lua)

NPC candidates 169121

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/Something.lua#L9) impression, unnatural, though, can't, gives |
| event\_enter · - | — | depop\_with\_timer |

## T02324

**The air** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_air.lua)

NPC candidates 169075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_air.lua#L9) difficult, breath, making, thin |
| event\_enter · - | — | depop\_with\_timer |

## T02325

**The area** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_area.lua)

NPC candidates 169078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_area.lua#L9) expect, warmer |
| event\_enter · - | — | depop\_with\_timer |

## T02326

**The ceaseless** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_ceaseless.lua)

NPC candidates 169102

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_ceaseless.lua#L9) shield, glare, makes, eyes |
| event\_enter · - | — | depop\_with\_timer |

## T02327

**The clatter** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_clatter.lua)

NPC candidates 169077

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_clatter.lua#L9) attention, attracts, gravel, loose · question |
| event\_enter · - | — | depop\_with\_timer |

## T02328

**The deep** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_deep.lua)

NPC candidates 169063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_deep.lua#L9) waterways, gouges, years, land |
| event\_enter · - | — | depop\_with\_timer |

## T02329

**The landscape** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_landscape.lua)

NPC candidates 169060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_landscape.lua#L9) contrast, lowering, between, looming, shadows |
| event\_enter · - | — | depop\_with\_timer |

## T02330

**The looming** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_looming.lua)

NPC candidates 169062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_looming.lua#L9) Fingers, clawing, remind, grave, mound, peaks |
| event\_enter · - | — | depop\_with\_timer |

## T02331

**The sky** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_sky.lua)

NPC candidates 169115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/letalis/The_sky.lua#L9) unusually, north, seems, dark · directions |
| event\_enter · - | — | depop\_with\_timer |

