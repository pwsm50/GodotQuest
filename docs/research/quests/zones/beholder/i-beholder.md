# Gorge of King Xorbb · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Diggs Duggun](#i00519)

## I00519

**Diggs Duggun** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/beholder/Diggs_Duggun.lua)

NPC candidates 16013

**Inputs** · hail / boon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/beholder/Diggs_Duggun.lua#L3) \[boon\] · Ain'tcha, strangers, knows, sight, we're, boon · question |
| event\_say · 4 | e.message:findi("boon") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/beholder/Diggs_Duggun.lua#L5) dangerously, supplies, awfully, blunted, bottles |
| event\_trade · 11 | Pick #5018 + Dwarven Ale #13036 + Dwarven Ale #13036 | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/beholder/Diggs_Duggun.lua#L12) Brell's, Beard, Yer, Looks, Freeport's, Marr's, Holy, Knights, Valeron, lifesaver, interest, tattered, closest, temples • QuestReward Dusty Old Leg Bone #6701 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

