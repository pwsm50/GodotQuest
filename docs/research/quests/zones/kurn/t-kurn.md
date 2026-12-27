# Kurn's Tower · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a skeletal cook](#t02270)

## T02270

**a skeletal cook** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kurn/a_skeletal_cook.lua)

NPC candidates 97002

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kurn/a_skeletal_cook.lua#L3) Throw, Kurn's, delightful, delicious, cracked, delight, behind |
| event\_trade · 9 | A Glowing Skull #12401 | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kurn/a_skeletal_cook.lua#L10) collapsing, dreadful, lifeless, reaches, bone's · request, gratitude, standing • QuestReward The Skull of Torture #1115 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

