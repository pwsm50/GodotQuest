# Skyfire Mountains · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Felia Goldenwing](#t04473) · [Jennus Lyklobar](#t04474) · [Warder Cecilia](#t04475) · [Zordak Ragefire](#t04476)

## T04473

**Felia Goldenwing** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyfire/Felia_Goldenwing.lua)

NPC candidates 91081

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Dull Sapphire #10632 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyfire/Felia_Goldenwing.lua#L5) wished, leave, done · standing • QuestReward Enchanted Sapphire #10619 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04474

**Jennus Lyklobar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyfire/Jennus_Lyklobar.lua)

NPC candidates 91007

**Inputs** · hail / i have come for the element of fire

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyfire/Jennus_Lyklobar.lua#L3) Fire, Master, Hahahaha, Trilith, Magi'kot, surround, consume, digress, element, possess · greeting, question · variable |
| event\_say · 4 | e.message:findi("i have come for the element of fire") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyfire/Jennus_Lyklobar.lua#L5) Element, Fire, Torch, Elements, Rykas, Hahahahahahah, merchants, surrender, familiar, wurmkind, blazing · request, directions |
| event\_trade · 11 | Power of the Orb #18958 + Torch of the Elements #28007 + Blazing Wand #10376 + Burning Embers #28008 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyfire/Jennus_Lyklobar.lua#L12) Fire, Indeed, Orb, Mastery, Magi'kot, Succeed, Watch, hahahahahaha, magi'kot's, remembered, elements, element · request, warning, question · variable • QuestReward Element of Fire #28009 · XP 3000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04475

**Warder Cecilia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyfire/Warder_Cecilia.lua)

NPC candidates 91037

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyfire/Warder_Cecilia.lua#L3) Zordak, Scattered, Pearlescent, Shards, Box, Binding, Seal, Swirling, Pearl, Zordak's, intentions, throughout, excellent, gathering · greeting |
| event\_trade · 11 | An Assembled Pearlescent Shard #24996 | QuestReward Pearlescent Seal #24997 · XP 0 · coin 0c 0s 0g 0p • AddToHateList player, 1 • unique\_spawn Zordak\_Ragefire · 91005, 0, 0, NPC.X, NPC.Y, NPC.Z • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04476

**Zordak Ragefire** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/skyfire/Zordak_Ragefire.lua)

NPC candidates 91005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Zordakalicus\_Ragefire · 91006, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

