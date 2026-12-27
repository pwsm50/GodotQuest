# Sunset Home · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Asherah the Torch Bearer](#t00584) · [Llara the Mysterious](#t00585) · [Starzin the Sweet One](#t00586)

## T00584

**Asherah the Torch Bearer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Asherah_the_Torch_Bearer.lua)

NPC candidates 26029

**Inputs** · hail / your story

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Asherah_the_Torch_Bearer.lua#L3) Sunset, House, Asherah, Torch, Bearer, patrolling, guardian, provides, friends, grounds · greeting |
| event\_say · 4 | e.message:findi("your story") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Asherah_the_Torch_Bearer.lua#L5) Asherah, While, Grace, Gams, University, Florida, Unfortunately, September, 1999, 25, Guide, June, Rallos, Zek · gratitude |

## T00585

**Llara the Mysterious** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Llara_the_Mysterious.lua)

NPC candidates 26019

**Inputs** · hail / apprentice / guide / miss you / Valtron / your story

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Llara_the_Mysterious.lua#L3) \[apprentice / guide\] · Llara, apprentice, evilly, grins, guide · question |
| event\_say · 4 | e.message:findi("apprentice") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Llara_the_Mysterious.lua#L5) Guide, Program, apprentice, promotion, welcome, enjoy, place · greeting · variable |
| event\_say · 6 | e.message:findi("guide") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Llara_the_Mysterious.lua#L7) 20, direction, cracks, guide, queue, heck · question · variable |
| event\_say · 8 | e.message:findi("miss you") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Llara_the_Mysterious.lua#L9) watching, place, worry, miss · variable |
| event\_say · 10 | e.message:findi("Valtron") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Llara_the_Mysterious.lua#L11) Llara, Erollisi, Marr, Valtron, Norrath, apprentice, beautiful, becoming, memorial, passage · standing |
| event\_say · 12 | e.message:findi("your story") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Llara_the_Mysterious.lua#L13) Llara, Guide, Erollisi, Marr, 6, Ordinator, David, Guides, Sunday, Board, Wednesday, Valtron, While, Heather · conflict |

## T00586

**Starzin the Sweet One** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Starzin_the_Sweet_One.lua)

NPC candidates 26025

**Inputs** · hail / What queue?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Starzin_the_Sweet_One.lua#L3) \[queue\] · Sunset, Home, yourself, company, fellow, forget, guides · greeting · variable |
| event\_say · 4 | e.message:findi("What queue?") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cshome/Starzin_the_Sweet_One.lua#L5) Queue, Starzin, gleefully, stinkin', whispers, giggles, glances · question |

