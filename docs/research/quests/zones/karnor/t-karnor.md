# Karnor's Castle · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a human skeleton](#t02089) · [Spirit of Venril Sathir](#t02086) · [Venril Sathir](#t02085) · [Venril Sathir](#t02087) · [Venril Sathirs remains](#t02088)

## T02089

**a human skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/karnor/a_human_skeleton.lua)

NPC candidates 102016

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/karnor/a_human_skeleton.lua#L4) Save, Soul, Wizard, Desp · directions |
| event\_trade · 11 | an Ornate Bottle #12964 | QuestReward bottle of swirling smoke #12967 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02086

**Spirit of Venril Sathir** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/karnor/Spirit_of_Venril_Sathir.lua)

NPC candidates 102019

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/karnor/Spirit_of_Venril_Sathir.lua#L9) Tunare's, resurrection, foolishness, knowledge, children, tainting · request, directions, conflict, question |
| event\_trade · 15 | Spell: Resurrection #15392 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/karnor/Spirit_of_Venril_Sathir.lua#L16) preserving, wilderness, carcass, forests, norrath · gratitude · variable • AddToHateList player, 1 • spawn2 #Venril\_Sathir · 102021, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## T02085

**Venril Sathir** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/karnor/%23Venril_Sathir.lua)

NPC candidates 102010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · - | — | depop |

## T02087

**Venril Sathir** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/karnor/Venril_Sathir.lua)

NPC candidates 102010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 3 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(102099) | depop\_with\_timer 102099 |

## T02088

**Venril Sathirs remains** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/karnor/Venril_Sathirs_remains.lua)

NPC candidates 102099

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 3 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(102010) | depop\_with\_timer |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/karnor/Venril_Sathirs_remains.lua#L10) living, fires, fire, life, seek · request, directions |
| event\_trade · 16 | Summoned: Firefly Globe #10295 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/karnor/Venril_Sathirs_remains.lua#L17) Tendrils, Venril, Sathir, coalescing, fireflies, mystical, fingers, glowing • spawn2 Spirit\_of\_Venril\_Sathir · 102019, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

