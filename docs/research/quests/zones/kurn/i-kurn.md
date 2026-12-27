# Kurn's Tower · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a skeletal cook](#i03723)

## I03723

**a skeletal cook** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kurn/a_skeletal_cook.lua)

NPC candidates 97062

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kurn/a_skeletal_cook.lua#L8) Throw, Kurn's, delightful, delicious, cracked, delight, behind |
| event\_trade · 14 | Glowing Skull #12401 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kurn/a_skeletal_cook.lua#L15) collapsing, dreadful, lifeless, reaches, longer · request, gratitude, standing • SummonItem Glowing Skull #12401 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

