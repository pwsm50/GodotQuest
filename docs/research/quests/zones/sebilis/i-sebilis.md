# Ruins of Sebilis · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a fallen monk](#i06030) · [An Undead Bard](#i06029) · [froglok krup knight](#i06028) · [script init](#i06031)

## I06030

**a fallen monk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/a_fallen_monk.lua)

NPC candidates 89102

**Inputs** · hail / prove your strength

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/a_fallen_monk.lua#L8) \[prove your strength\] · strength, carry, prove, fist, seek · directions |
| event\_say · 9 | e.message:findi("prove your strength") | AddToHateList player, 1 • unique\_spawn a\_fallen\_monk\_master · 89183, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06029

**An Undead Bard** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/An_Undead_Bard.lua)

NPC candidates 89168

**Inputs** · hail / i am a minstrel / trakanon / new instrument / magical lute / i am on a similar quest / last request / i will kill it for you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/An_Undead_Bard.lua#L10) perchance, minstrel · greeting, question · variable |
| event\_say · 11 | e.message:findi("i am a minstrel") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/An_Undead_Bard.lua#L12) Trakanon, blasted, cursed, itself, rather, bones |
| event\_say · 13 | e.message:findi("trakanon") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/An_Undead_Bard.lua#L14) instrument, seeking, strings, dragon, undead |
| event\_say · 15 | e.message:findi("new instrument") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/An_Undead_Bard.lua#L16) Magical, Lute, create, sought |
| event\_say · 17 | e.message:findi("magical lute") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/An_Undead_Bard.lua#L18) greatest, similar, lands, quest, bard · question |
| event\_say · 19 | e.message:findi("i am on a similar quest") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/An_Undead_Bard.lua#L20) Excellent, eternal, request, slumber, stayed, last · directions |
| event\_say · 21 | e.message:findi("last request") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/An_Undead_Bard.lua#L22) cursed, dragon, kill · request, hunt, question |
| event\_say · 23 | e.message:findi("i will kill it for you") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/An_Undead_Bard.lua#L24) Mystical, Lute, Body, instrument, return, leave, worry, hold · request, standing |
| event\_trade · 30 | Mystical Lute Body #20536 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/An_Undead_Bard.lua#L31) overcoming, powerful, feeling, strange, feel • SummonItem Mystical Lute Body #20536 • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · 40 | spawn\_trakanon | spawn2 #Trakanon · 89181, 0, 0, -693, -2103, -140.62, 0 |

## I06028

**froglok krup knight** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/%2523froglok_krup_knight.lua)

NPC candidates 89010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #Froglok\_Krup\_Watcher · 89182, 0, 0, 546, -592, -50, 128 |

## I06031

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sebilis/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'berserkerepic\_1\_5' |

