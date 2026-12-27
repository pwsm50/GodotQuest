# Sunset Home · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Asherah the Torch Bearer](#i01085) · [Llara the Mysterious](#i01086) · [Starzin the Sweet One](#i01087)

## I01085

**Asherah the Torch Bearer** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Asherah_the_Torch_Bearer.lua)

NPC candidates 26029

**Inputs** · hail / your story

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Asherah_the_Torch_Bearer.lua#L6) Sunset, House, Asherah, Torch, Bearer, patrolling, guardian, provides, friends, grounds · greeting |
| event\_say · 7 | e.message:findi("your story") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Asherah_the_Torch_Bearer.lua#L8) Asherah, While, Grace, Gams, University, Florida, Unfortunately, September, 1999, 25, Guide, June, Rallos, Zek · directions, gratitude |

## I01086

**Llara the Mysterious** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Llara_the_Mysterious.lua)

NPC candidates 26019

**Inputs** · hail / apprentice / guide / miss you / Valtron / your story

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Llara_the_Mysterious.lua#L6) \[apprentice / guide\] · Llara, apprentice, evilly, grins, guide · question |
| event\_say · 7 | e.message:findi("apprentice") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Llara_the_Mysterious.lua#L8) Guide, Program, apprentice, promotion, welcome, enjoy, place · greeting · variable |
| event\_say · 9 | e.message:findi("guide") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Llara_the_Mysterious.lua#L10) 20, direction, cracks, guide, queue, heck · question · variable |
| event\_say · 11 | e.message:findi("miss you") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Llara_the_Mysterious.lua#L12) watching, place, worry, miss · variable |
| event\_say · 13 | e.message:findi("Valtron") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Llara_the_Mysterious.lua#L14) Llara, Erollisi, Marr, Valtron, Norrath, apprentice, beautiful, becoming, memorial, passage · standing |
| event\_say · 15 | e.message:findi("your story") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Llara_the_Mysterious.lua#L16) Llara, Guide, Erollisi, Marr, 6, Ordinator, David, Guides, Sunday, Board, Wednesday, Valtron, While, Heather · conflict |

## I01087

**Starzin the Sweet One** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Starzin_the_Sweet_One.lua)

NPC candidates 26025

**Inputs** · Hail / What queue?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Starzin_the_Sweet_One.lua#L6) \[queue\] · Sunset, Home, yourself, company, fellow, forget, guides · greeting · variable |
| event\_say · 7 | e.message:findi("What queue?") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cshome/Starzin_the_Sweet_One.lua#L8) Queue, Starzin, gleefully, stinkin', whispers, giggles, glances · question |

