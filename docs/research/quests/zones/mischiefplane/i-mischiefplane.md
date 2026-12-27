# Plane of Mischief · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a white stallion](#i03851) · [Bob the painter](#i03839) · [Bristlebane](#i03837) · [Debbis the Fish](#i03840) · [Ferjeneror](#i03841) · [Gorilla Scholar](#i03842) · [Leea Brumplefoot](#i03843) · [Life](#i03844) · [Lithiniath](#i03838) · [Lithiniath](#i03845) · [Peachy D-Vicci](#i03846) · [player](#i03852) · [Posie the Librarian](#i03847) · [Ronald Brumplefoot](#i03848) · [Sniffles](#i03849) · [Vinny V. D-vicci](#i03850)

## I03851

**a white stallion** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/a_white_stallion.lua)

NPC candidates 126312

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/a_white_stallion.lua#L11) unblinking, colorless, stares, eyes · variable |
| event\_trade · 16 | Lithiniaths Horn #22856 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/a_white_stallion.lua#L17) Gelistial, inflicted, madness, regards, leave, place · request, standing • SummonItem Crest of the Unicorn #24869 • AddEXP 100 • spawn2 #Lithiniath · 126612, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_spawn · - | — | depop 126612 |

## I03839

**Bob the painter** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Bob_the_painter.lua)

NPC candidates 126268

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Words of Wealth #18008 | QuestReward Empty Pot of Gold #17326 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03837

**Bristlebane** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/%2523Bristlebane.lua)

Empty file. No dialogue inferred.

## I03840

**Debbis the Fish** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Debbis_the_Fish.lua)

NPC candidates 126232

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Debbis_the_Fish.lua#L3) somebody, elses, shoes, sighs, skunk |
| event\_trade · 16 | Rabbit Foot #6883 | QuestReward Lucky Skunk Foot #6876 · XP 100 · coin 0c 0s 0g 0p • Faction Denizens of Mischief #437 51 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03841

**Ferjeneror** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Ferjeneror.lua)

NPC candidates 126296

**Inputs** · Hail / No

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 10 | King Cod Card #1791 or Red Cod Card #1787 + White Cod Card #1788 + Black Cod Card #1789 + Blue Cod Card #1790 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Ferjeneror.lua#L11) Indeed, Inside, blackened, darkest, knight, throne, chill · request • QuestReward Deck of Spontaneous Generation #17054 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_say · 19 | e.message:findi("Hail") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Ferjeneror.lua#L20) gift · greeting, question · variable |
| event\_say · 21 | e.message:findi("No") | AddToHateList player |

## I03842

**Gorilla Scholar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Gorilla_Scholar.lua)

NPC candidates 126244

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("Hail") and chance \<= 5 | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Gorilla_Scholar.lua#L9) attacks, chewing, ground, throws, book • AddToHateList player |
| event\_say · 11 | e.message:findi("Hail") and chance \<= 50 | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Gorilla_Scholar.lua#L12) Secrets, Universe, Volume, 8, enthralled, appears, titled, tears, book |
| event\_say · 13 | otherwise | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Gorilla_Scholar.lua#L14) contentment, mystical, ancient, covered, corner · trade |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03843

**Leea Brumplefoot** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Leea_Brumplefoot.lua)

NPC candidates 126015

**Inputs** · blue orb \| Fatestealer\_shak \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | ((qglobals\["Fatestealer\_shak"\] ~= nil and qglobals\["Fatestealer\_shak"\] == "1") or player:HasItem(52355) or player:HasItem(52356)) and e.message:findi("blue orb") | SummonItem Shard of Blue Metal #9822 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03844

**Life** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Life.lua)

NPC candidates 126365

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L5 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Life.lua#L5) library, silence |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03838

**Lithiniath** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/%2523Lithiniath.lua)

NPC candidates 126208

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/%2523Lithiniath.lua#L7) Gelistial, inflicted, madness, regards, leave, place · request, standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03845

**Lithiniath** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Lithiniath.lua)

NPC candidates 126208

**Inputs** · Hail / ph4t l3wt / phat lewt / bristlebane / fizzlethorp / I seek madness / white stallion / Tunarean Court / there are flying monkeys / Forest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("Hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Lithiniath.lua#L10) disoriented, lithiniath, different, immense, towards · directions, question · variable |
| event\_say · 11 | e.message:findi("ph4t l3wt") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Lithiniath.lua#L12) Prince, Thirneg, Tunarean, Court, amassed, supply, lewts, phat, vast |
| event\_say · 13 | e.message:findi("phat lewt") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Lithiniath.lua#L14) Prince, Thirneg, Tunarean, Court, amassed, supply, lewts, phat, vast |
| event\_say · 15 | e.message:findi("bristlebane") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Lithiniath.lua#L16) Trust, hahahahhhhaaaahhaahahahahhhahahaahahahhhhahah, individual, exposing, rumbling, yellowed · standing |
| event\_say · 17 | e.message:findi("fizzlethorp") | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Lithiniath.lua#L18) Trust, hahahahhhhaaaahhaahahahahhhahahaahahahhhhahah, individual, exposing, rumbling, yellowed · standing |
| event\_say · 19 | e.message:findi("I seek madness") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Lithiniath.lua#L20) ssendam, skees, kees |
| event\_say · 21 | e.message:findi("white stallion") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Lithiniath.lua#L22) non-existent, bristlebane, creatures, stallions, creature · question |
| event\_say · 23 | e.message:findi("Tunarean Court") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Lithiniath.lua#L24) affiliated, antithesis, particular, magical, society · greeting |
| event\_say · 25 | e.message:findi("there are flying monkeys") | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Lithiniath.lua#L26) Suuuuuure, butterscotch, disbelief, elephants, gorillas, forest |
| event\_say · 27 | e.message:findi("Forest") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Lithiniath.lua#L28) forest, it's |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03846

**Peachy D-Vicci** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Peachy_D-Vicci.lua)

NPC candidates 126171

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 11 | Funny Money #9504 + Funny Money #9504 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Peachy_D-Vicci.lua#L14) reaches, satchel, pulls, small • QuestReward variable gift · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03852

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>4 | NPC:Class() == "Enchanter" and e.item.ID == 54293 → qglobals\["ench\_epic"\] \>= "3" and qglobals\["ench\_epic\_pom"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "ench\_epic\_pom", "1", 5, "F" |

## I03847

**Posie the Librarian** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Posie_the_Librarian.lua)

NPC candidates 126215

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("Hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Posie_the_Librarian.lua#L10) disturb, library, ruined, books, won't · variable |
| event\_trade · 18 | Library Card #9510 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Posie_the_Librarian.lua#L19) Let's, Here's, 11, Enjoy, completely, excellent, invisible, clothing, brought · question · variable • QuestReward Book of Mischief #17325 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03848

**Ronald Brumplefoot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Ronald_Brumplefoot.lua)

NPC candidates 126014

**Inputs** · blue orb \| Fatestealer\_shak \| 1 / hail / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | ((qglobals\["Fatestealer\_shak"\] ~= nil and qglobals\["Fatestealer\_shak"\] == "1") or player:HasItem(52355) or player:HasItem(52356)) and e.message:findi("blue orb") | SummonItem Shard of Blue Metal #9822 |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Ronald_Brumplefoot.lua#L9) counter, better, game, move · question |
| event\_say · 10 | e.message:findi("help") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Ronald_Brumplefoot.lua#L11) However, checkmate, opponent, defense, willing, bishop · request, question |
| event\_trade · 18 | ? #62331 + ? #62333 + ? #62332 + ? #62334 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Ronald_Brumplefoot.lua#L20) checkmate, expected, almost, better, pieces • QuestReward exp 1000 |
| event\_trade · 22 | ? #62330 + ? #62330 + ? #62330 + ? #62330 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Ronald_Brumplefoot.lua#L24) Excellent, reward, four, gone, move · request, gratitude • QuestReward exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03849

**Sniffles** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Sniffles.lua)

NPC candidates 126364

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Stomples · 126366, 0, 0, x, y, z, h |

## I03850

**Vinny V. D-vicci** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Vinny_V%252E_D-vicci.lua)

NPC candidates 126277

**Inputs** · hail / pot of gold / man

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "fishing", 5 \* 60 \* 1000 |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Vinny_V%252E_D-vicci.lua#L15) Yooz, Pod, entertainment, amooze, bother, farkin, fishin · greeting, question |
| event\_say · 16 | e.message:findi("pot of gold") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Vinny_V%252E_D-vicci.lua#L17) Pot, Bwahahahaha, Gotta, badabing, wouldn't, careful, clothes, dropped · warning, trade, question |
| event\_say · 18 | e.message:findi("man") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Vinny_V%252E_D-vicci.lua#L19) Foist, Bob, Getcherself, Den, Watcha, standin, brudda, gawkin, talkin, wealth · directions, question |
| event\_timer · 24 | e.timer == "fishing" | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Vinny_V%252E_D-vicci.lua#L25) fishing, always, whole, fish, it's |
| event\_trade · 32 | Lucky Skunk Foot #6876 | [L33 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mischiefplane/Vinny_V%252E_D-vicci.lua#L33) Man • Faction Denizens of Mischief #437 1 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

