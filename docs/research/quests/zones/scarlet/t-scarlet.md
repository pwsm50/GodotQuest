# Scarlet Desert · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a grol baku seer](#t03927)

## T03927

**a grol baku seer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/scarlet/a_grol_baku_seer.lua)

NPC candidates 175075

**Inputs** · hail / shamu eku

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/scarlet/a_grol_baku_seer.lua#L3) \[shamu eku\] · Gobu, bakula, erila, shamu · question |
| event\_say · 2>4 | e.message:findi("hail") → math.random(100) \> 50 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/scarlet/a_grol_baku_seer.lua#L5) Weeee, Shamiku |
| event\_say · 7 | e.message:findi("shamu eku") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/scarlet/a_grol_baku_seer.lua#L8) Weeee, Shamiku • CastSpell 2063, player.ID |

