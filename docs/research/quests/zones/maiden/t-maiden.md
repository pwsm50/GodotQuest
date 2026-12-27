# The Maiden's Eye · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a mind burrower](#t02362) · [a reanimated drudge](#t02363) · [A skeletal drudge](#t02360) · [a vampyre bat](#t02359) · [A vampyre bat](#t02361) · [The ground](#t02364)

## T02362

**a mind burrower** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/maiden/%23a_mind_burrower.lua)

NPC candidates 173002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 140000 |
| event\_timer · 16 | e.timer == "depop" | depop |

## T02363

**a reanimated drudge** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/maiden/%23a_reanimated_drudge.lua)

NPC candidates 173106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 140000 |
| event\_timer · 16 | e.timer == "depop" | depop |

## T02360

**A skeletal drudge** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/maiden/%23A_skeletal_drudge.lua)

NPC candidates 173359

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/maiden/%23A_skeletal_drudge.lua#L3) reanimates, itself • spawn2 #a\_reanimated\_drudge · 173005, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T02359

**a vampyre bat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/maiden/%23%23a_vampyre_bat.lua)

NPC candidates 173033, 173366

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 140000 |
| event\_timer · 16 | e.timer == "depop" | depop |

## T02361

**A vampyre bat** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/maiden/%23A_vampyre_bat.lua)

NPC candidates 173033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/maiden/%23A_vampyre_bat.lua#L3) swoops • spawn2 ##a\_vampyre\_bat · 173007, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T02364

**The ground** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/maiden/The_ground.lua)

NPC candidates 173034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/maiden/The_ground.lua#L3) beneath, begins, open • spawn2 #a\_mind\_burrower · 173003, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

