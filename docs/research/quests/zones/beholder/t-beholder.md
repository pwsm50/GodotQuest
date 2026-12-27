# Gorge of King Xorbb · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Diggs Duggun](#t00255)

## T00255

**Diggs Duggun** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/beholder/Diggs_Duggun.lua)

NPC candidates 16013

**Inputs** · hail / boon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/beholder/Diggs_Duggun.lua#L9) \[boon\] · Ain'tcha, strangers, knows, sight, we're, boon · question |
| event\_say · 10 | e.message:findi("boon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/beholder/Diggs_Duggun.lua#L11) dangerously, supplies, awfully, blunted, bottles |
| event\_trade · 17 | Pick #5018 + Dwarven Ale #13036 + Dwarven Ale #13036 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/beholder/Diggs_Duggun.lua#L18) Brell's, Beard, Yer, Looks, Freeport's, Marr's, Holy, Knights, Valeron, lifesaver, interest, tattered, closest, temples • QuestReward A Dusty Old Leg Bone #6701 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

