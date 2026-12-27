# Karnor's Castle · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a human skeleton](#i03473) · [Spirit of Venril Sathir](#i03470) · [Venril Sathir](#i03469) · [Venril Sathir](#i03471) · [Venril Sathirs remains](#i03472)

## I03473

**a human skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/karnor/a_human_skeleton.lua)

NPC candidates 102097

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/karnor/a_human_skeleton.lua#L7) Save, Soul, Wizard, Desp · directions |
| event\_trade · 13 | Ornate Bottle #12964 | SummonItem Bottle of Swirling Smoke #12967 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03470

**Spirit of Venril Sathir** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/karnor/Spirit_of_Venril_Sathir.lua)

NPC candidates 102123

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/karnor/Spirit_of_Venril_Sathir.lua#L8) Tunare's, resurrection, foolishness, knowledge, children, tainting · request, directions, conflict, question |
| event\_trade · 14 | Spell: Resurrection #15392 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/karnor/Spirit_of_Venril_Sathir.lua#L16) preserving, wilderness, carcass, forests, norrath · gratitude · variable • AddToHateList player, 1 • spawn2 Venril\_Sathir · 102126, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03469

**Venril Sathir** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/karnor/%2523Venril_Sathir.lua)

NPC candidates 102112

See the source for control flow or shared behavior.

## I03471

**Venril Sathir** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/karnor/Venril_Sathir.lua)

NPC candidates 102112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "despawn", 1200000 |
| event\_timer · 8 | e.timer == "despawn" | stop\_timer e.timer • depop |

## I03472

**Venril Sathirs remains** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/karnor/Venril_Sathirs_remains.lua)

NPC candidates 102099

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/karnor/Venril_Sathirs_remains.lua#L8) living, fires, fire, life, seek · request, directions |
| event\_trade · 14 | Summoned: Firefly Globe #10295 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/karnor/Venril_Sathirs_remains.lua#L15) fireflies, glowing, grasps, sphere, hands • spawn2 Spirit\_of\_Venril\_Sathir · 102123, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

