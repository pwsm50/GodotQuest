# The Arena · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[AE Death](#i00465) · [DPS Machine](#i00464) · [Soulbinder Gendal](#i00466)

## I00465

**AE Death** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/arena/AE_Death.lua)

NPC candidates 77026

**Inputs** · killusall

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("killusall") | CastSpell 17234, player.ID, 0, 1 |

## I00464

**DPS Machine** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/arena/77005.lua)

NPC candidates 77005

**Inputs** · hail / low / medium / hard / add flurry / remove flurry / add rampage / remove rampage / add ae rampage / remove ae rampage / hit slower / hit faster / mitigate more slow / mitigate less slow / repop

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/arena/77005.lua#L3) \[low / medium / hard / add flurry / remove flurry / add rampage / remove rampage / add ae rampage / remove ae rampage / hit slower / hit faster / mitigate more slow / mitigate less slow / repop\] · difficulty, offensive, mitigate, settings, rampage |
| event\_say · 33 | e.message:findi("repop") | depop\_with\_timer |

## I00466

**Soulbinder Gendal** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/arena/Soulbinder_Gendal.lua)

NPC candidates 77000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

