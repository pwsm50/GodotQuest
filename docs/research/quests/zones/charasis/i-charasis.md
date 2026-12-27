# The Howling Stones · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[An Iksar Apparition](#i00845) · [Gandan Tailfist](#i00846) · [Ghost of Mera](#i00847) · [player](#i00849) · [the spirit of Rile](#i00850) · [Venril Sathir](#i00848)

## I00845

**An Iksar Apparition** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/An_Iksar_Apparition.lua)

NPC candidates 105112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Iksar Relics #30994 | unique\_spawn Venril\_Sathir · 105182, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn an\_Arisen\_Disciple · 105186, 0, 0, -13, -658, 8, 100 • unique\_spawn an\_Arisen\_Priest · 105183, 0, 0, 13, -658, 8, 160 • unique\_spawn an\_Arisen\_Necromancer · 105184, 0, 0, 13, -690, 8, 228 • unique\_spawn an\_Arisen\_Acolyte · 105185, 0, 0, -13, -690, 8, 34 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00846

**Gandan Tailfist** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/Gandan_Tailfist.lua)

NPC candidates 105154

**Inputs** · hail \| flayed

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| supplies · 7 | not player:HasItem(18899) | SummonItem Flayed Skin Tome #18899 |
| supplies · 8 | not player:HasItem(17364) and not player:HasItem(8226) | SummonItem Satchel of Flayed Skin #17364 |
| supplies · - | — | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/Gandan_Tailfist.lua#L9) Cazic, Thule, Gandan, Fallen, Monk's, Sebilis, Brother, Balatin, Tynn, Zhaoku, Zan, Annaelia, Feerrott, cazic-thule |
| event\_spawn · - | — | set\_timer "Feign", 5 |
| event\_say · 18 | wf.started(e) | supplies supplies e |
| event\_say · 20 | wf.eligible(e) and wf.has\_shackle(e) and (e.qglobals or {}).iq\_whistling\_fists ~= "complete" | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/Gandan_Tailfist.lua#L21) Seek, Kaesora, Mark, Clarity, complete, findings, shackle, keeper, proven · request, directions |
| event\_trade · 27 | wf.eligible(e) and wf.has\_shackle(e) and not (e.qglobals or {}).iq\_whistling\_fists and Mark of Clarity #7881 | set\_global "iq\_whistling\_fists", "started", 5, "F" • supplies supplies e |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 36 | e.timer == "Feign" | SetAppearance 3 • stop\_timer "Feign" |

## I00847

**Ghost of Mera** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/Ghost_of_Mera.lua)

NPC candidates 105290

**Inputs** · hail / work

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>5>6 | player:Class() == "Ranger" → qglobals\["ranger\_epic15\_pre"\] == "9" → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/Ghost_of_Mera.lua#L7) \[work\] · You're, continue, aren't, alive, can't, leave · greeting, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/Ghost_of_Mera.lua#L7) work |
| event\_say · 3>5>8 | player:Class() == "Ranger" → qglobals\["ranger\_epic15\_pre"\] == "9" → e.message:findi("work") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/Ghost_of_Mera.lua#L9) happiness, sacrifice, wonderful, remember, hearing |
| event\_trade · 19 | (qglobals\["ranger\_epic15\_pre"\] == "9" or qglobals\["ranger\_epic15\_pre"\] == "10") and ? #62637 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/Ghost_of_Mera.lua#L20) gratitude • [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/Ghost_of_Mera.lua#L21) breathes, nothing, seals, hear • [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/Ghost_of_Mera.lua#L22) perfect, spirit, sound, free, wind • set\_global "ranger\_epic15\_pre", "10", 5, "F" • AddToHateList player, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00849

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/player.lua)

Empty file. No dialogue inferred.

## I00850

**the spirit of Rile** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/the_spirit_of_Rile.lua)

NPC candidates 105187

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | The Skull of Rile #30995 + SkyIron Cudgel of the Arisen #5148 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/the_spirit_of_Rile.lua#L9) Use, cudgel, unite, body, soul · variable • [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/the_spirit_of_Rile.lua#L10) Abani, Faintly, Cudgel, incantations, unfamiliar, disappear, ethereal, rightful · variable • QuestReward Skyiron Cudgel of the Ancients #5149 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00848

**Venril Sathir** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/charasis/Venril_Sathir.lua)

NPC candidates 102126, 105182

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn the\_spirit\_of\_Rile · 105187, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

