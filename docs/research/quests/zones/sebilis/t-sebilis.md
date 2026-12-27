# Ruins of Sebilis · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a fallen iksar master](#t03930) · [a fallen monk](#t03931) · [An Undead Bard](#t03929) · [Trakanon](#t03928)

## T03930

**a fallen iksar master** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/a_fallen_iksar_master.lua)

NPC candidates 89183

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · - | — | depop |

## T03931

**a fallen monk** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/a_fallen_monk.lua)

NPC candidates 89102

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/a_fallen_monk.lua#L4) Failed, shackle, final, proof, rest, unto · request, directions |
| event\_trade · 10 | Shackle of Tynnonium #4199 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/a_fallen_monk.lua#L11) Earn, Show, possess, worthy, power, wield · standing • AddToHateList player, 1 • spawn2 a\_fallen\_iksar\_master · 89183, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T03929

**An Undead Bard** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/An_Undead_Bard.lua)

NPC candidates 89168

**Inputs** · hail / minstrel / trakanon / instrument / magical lute / similar quest / last request / kill it for you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/An_Undead_Bard.lua#L8) perchance, minstrel · greeting, question · variable |
| event\_say · 9 | e.message:findi("minstrel") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/An_Undead_Bard.lua#L10) Trakanon, blasted, cursed, itself, rather, bones |
| event\_say · 11 | e.message:findi("trakanon") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/An_Undead_Bard.lua#L12) instrument, seeking, strings, dragon, undead |
| event\_say · 13 | e.message:findi("instrument") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/An_Undead_Bard.lua#L14) Magical, Lute, create, sought |
| event\_say · 15 | e.message:findi("magical lute") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/An_Undead_Bard.lua#L16) greatest, similar, lands, quest, bard · question |
| event\_say · 17 | e.message:findi("similar quest") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/An_Undead_Bard.lua#L18) Excellent, eternal, request, slumber, stayed, last · directions |
| event\_say · 19 | e.message:findi("last request") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/An_Undead_Bard.lua#L20) cursed, dragon, return, favor, kill · request, hunt, question |
| event\_say · 21 | e.message:findi("kill it for you") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/An_Undead_Bard.lua#L22) Mystical, Lute, Body, instrument, return, leave, worry, hold · request, standing |
| event\_trade · 28 | Mystical Lute Body #20536 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/An_Undead_Bard.lua#L29) overcoming, powerful, feeling, strange, feel • QuestReward Mystical Lute Body #20536 · XP 0 · coin 0c 0s 0g 0p • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · 38 | spawn == 1 | AddToHateList player, 1 • spawn2 #Trakanon · 89039, 0, 0, -693, -2103, -140.62, 0 |

## T03928

**Trakanon** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sebilis/%23Trakanon.lua)

NPC candidates 89154

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · - | — | depop |

