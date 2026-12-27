# cshome2 · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a shady smuggler](#q00724) · [Asherah the Torch Bearer](#q00718) · [Free Buffs](#q00719) · [King Mortenson](#q00720) · [Llara the Mysterious](#q00721) · [projection of Druzzil Ro](#q00725) · [Starzin the Sweet One](#q00722) · [Teleportr](#q00723)

## Q00724

**a shady smuggler** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/a_shady_smuggler.lua)

NPC candidates 1501013

**Inputs** · hail / '- \|

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| MLM · - | — | pairsByKeys pairsByKeys t |
| MLM · 21 | v.c == nil or player.GM or v.c(e) or eq.get\_data(player:CharacterID() .. "-" .. k) ~= "" | [L22 say\_link](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/a_shady_smuggler.lua#L22) variable |
| MLM · 27 | i == 5 | [L28 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/a_shady_smuggler.lua#L28) variable |
| MLM · 33 | i \> 0 | [L34 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/a_shady_smuggler.lua#L34) variable |
| callback 40 · - | — | MovePC 55, -35, 47, 4, 0 |
| callback 41 · - | — | MovePC 24, -338, 75, 20, 0 |
| callback 42 · - | — | MovePC 23, 808, 712, 21, 0 |
| callback 43 · - | — | MovePC 61, 94, -25, 3, 0 |
| callback 44 · - | — | MovePC 62, -790, 320, -10, 0 |
| callback 45 · - | — | MovePC 10, -648, -1097, -52.2, 0 |
| callback 46 · - | — | MovePC 8, 211, -296, 4, 0 |
| callback 47 · - | — | MovePC 9, 181, 335, -24, 0 |
| callback 48 · - | — | MovePC 54, -136, -30, 78, 255 |
| callback 49 · - | — | MovePC 52, 0, -100, 3, 0 |
| callback 50 · - | — | MovePC 29, 0, 0, 3, 0 |
| callback 51 · - | — | MovePC 60, -2, -18, 3, 0 |
| callback 52 · - | — | MovePC 67, -267, 414, 3.75, 0 |
| file · - | — | [L53 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/a_shady_smuggler.lua#L53) Neriak, Foreign, Quarter |
| callback 53 · - | — | MovePC 40, 157, -3, 31, 0 |
| callback 54 · - | — | MovePC 41, -500, 3, -10, 0 |
| file · - | — | [L55 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/a_shady_smuggler.lua#L55) Neriak, Gate |
| callback 55 · - | — | MovePC 42, -969, 892, -52, 0 |
| callback 56 · - | — | MovePC 49, -99, -345, 4, 0 |
| callback 57 · - | — | MovePC 75, 200, 800, 3, 0 |
| file · - | — | [L58 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/a_shady_smuggler.lua#L58) Qeynos, Aqueduct, System |
| callback 58 · - | — | MovePC 45, 80, 860, -38, 0 |
| callback 59 · - | — | MovePC 1, 0, 10, 5, 0 |
| callback 60 · - | — | MovePC 2, -74, 428, 3, 0 |
| callback 61 · - | — | MovePC 19, 0, 0, 4, 0 |
| callback 62 · - | — | MovePC 3, 0, 0, 2, 0 |
| file · - | — | [L66 say\_link](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/a_shady_smuggler.lua#L66) \[Ask about Cities..\] · Ask, Cities |
| callback 66 · - | — | MLM MLM e, callbacks.cities |
| event\_say · 71 | e.message:findi("hail") | [L72 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/a_shady_smuggler.lua#L72) Druzzil, She's, You're, certainly, smuggler, whispers, escaped, friend · greeting • pairsByKeys pairsByKeys callbacks.menu |
| event\_say · 71>74 | e.message:findi("hail") → v.c == nil or player.GM or v.c(e) | [L75 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/a_shady_smuggler.lua#L75) variable |

## Q00718

**Asherah the Torch Bearer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Asherah_the_Torch_Bearer.lua)

NPC candidates 26029

**Inputs** · hail / your story

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Asherah_the_Torch_Bearer.lua#L3) Sunset, House, Asherah, Torch, Bearer, patrolling, guardian, provides, friends, grounds · greeting |
| event\_say · 4 | e.message:findi("your story") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Asherah_the_Torch_Bearer.lua#L5) Asherah, While, Grace, Gams, University, Florida, Unfortunately, September, 1999, 25, Guide, June, Rallos, Zek · gratitude |

## Q00719

**Free Buffs** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Free_Buffs.lua)

NPC candidates 1501010

**Inputs** · hail / buffs

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Free_Buffs.lua#L3) \[buffs\] · Free, Buffs, Gods, Seek, smuggler, bidding, escape, forced, she's- · hunt, directions |
| event\_say · 4 | e.message:findi("buffs") | [L6 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Free_Buffs.lua#L6) Free, Buffs, Leave, servitude, smuggler, drained, place, she's · directions, standing |

## Q00720

**King Mortenson** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/King_Mortenson.lua)

NPC candidates 1501012

**Inputs** · hail / Bash hard / who / drinky bit

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/King_Mortenson.lua#L3) \[BASH HARD\] · King, Mortenson, bestest, kerra, moved, bard, bash · question |
| event\_say · 4 | e.message:findi("Bash hard") | [L5 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/King_Mortenson.lua#L5) Mortenson, themselves, continue, bashing, scripts, write • [L6 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/King_Mortenson.lua#L6) \[Who did he used to be?\] · interesting, notice, seems, bard, used · question |
| event\_say · 7 | e.message:findi("who") | [L8 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/King_Mortenson.lua#L8) Intrusive, That's, Mortenson, Project, Quarm, extraplanar, responsible, continuing, eventually, dimension · gratitude • [L9 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/King_Mortenson.lua#L9) \[drinky bit\] · Mortenson, Buuuuurp, drinky, says |
| event\_say · 10 | e.message:findi("drinky bit") | [L11 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/King_Mortenson.lua#L11) Mortenson, drinky, says, yeah, yooz · question • SummonCursorItem Summoned: Ale #8991 |

## Q00721

**Llara the Mysterious** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Llara_the_Mysterious.lua)

NPC candidates 26019

**Inputs** · hail / apprentice / guide / miss you / Valtron / your story

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Llara_the_Mysterious.lua#L3) \[apprentice / guide\] · Llara, apprentice, evilly, grins, guide · question |
| event\_say · 4 | e.message:findi("apprentice") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Llara_the_Mysterious.lua#L5) Guide, Program, apprentice, promotion, welcome, enjoy, place · greeting · variable |
| event\_say · 6 | e.message:findi("guide") | [L7 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Llara_the_Mysterious.lua#L7) 20, direction, cracks, guide, queue, heck · question · variable |
| event\_say · 8 | e.message:findi("miss you") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Llara_the_Mysterious.lua#L9) watching, place, worry, miss · variable |
| event\_say · 10 | e.message:findi("Valtron") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Llara_the_Mysterious.lua#L11) Llara, Erollisi, Marr, Valtron, Norrath, apprentice, beautiful, becoming, memorial, passage · standing |
| event\_say · 12 | e.message:findi("your story") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Llara_the_Mysterious.lua#L13) Llara, Guide, Erollisi, Marr, 6, Ordinator, David, Guides, Sunday, Board, Wednesday, Valtron, While, Heather · conflict |

## Q00725

**projection of Druzzil Ro** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/projection_of_Druzzil_Ro.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · - | — | [L22 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/projection_of_Druzzil_Ro.lua#L22) Probably, character, flag, gain, lack, loot |
| event\_say · 26 | e.message:findi("hail") | [L27 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/projection_of_Druzzil_Ro.lua#L27) Druzzil, Begone, Goddess, Unlikely, Attacking, observing, business, regained, timeline, appears · standing, question • [L28 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/projection_of_Druzzil_Ro.lua#L28) Every, Remember, Quintessence, Time, mortal's, pervades, mortals, enters, filled |
| event\_combat · 33>34 | e.joined → not timer\_on | [L39 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/projection_of_Druzzil_Ro.lua#L39) hahaha, mortal, warned, alone · question • [L40 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/projection_of_Druzzil_Ro.lua#L40) Druzzil, channeling, elemental, attacks, begins, melee • depop\_all 1501009 • set\_timer "SS", 3000 • set\_timer "HC", 3000 |
| event\_timer · 49>50 | NPC:IsEngaged() → e.timer == "SS" | [L63 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/projection_of_Druzzil_Ro.lua#L63) Feel, magic, veins, pure • stop\_timer e.timer • set\_timer "SS", ss\_recast\*1000 |
| event\_timer · 49>67 | NPC:IsEngaged() → e.timer == "HC" | unique\_spawn Verrrriiioouuussssssssssss · 1501009, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 49>67>71 | NPC:IsEngaged() → e.timer == "HC" → target ~= nil | AddToHateList NPC.Target, 1 • stop\_timer e.timer • set\_timer "HC", hc\_recast\*1000 |
| event\_timer · 49>67>71>80 | NPC:IsEngaged() → e.timer == "HC" → target ~= nil → target\_mob.ID == target\_mobtwo.ID and target\_mob ~= nil and deathtouch\_active == 1 | [L81 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/projection_of_Druzzil_Ro.lua#L81) Druzzil, coordinate, combines, strength, bear's, strike |
| event\_timer · 49>67>71>85 | NPC:IsEngaged() → e.timer == "HC" → target ~= nil → math.abs(hp\_targone - hp\_targtwo) \> 10 | [L86 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/projection_of_Druzzil_Ro.lua#L86) Druzzil, strength, uneven, wounds, gains |
| event\_timer · 96 | otherwise | stop\_timer "HC" • stop\_timer "SS" • depop\_all 1501009 |

## Q00722

**Starzin the Sweet One** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Starzin_the_Sweet_One.lua)

NPC candidates 26025

**Inputs** · hail / What queue?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Starzin_the_Sweet_One.lua#L3) \[queue\] · Sunset, Home, yourself, company, fellow, forget, guides · greeting · variable |
| event\_say · 4 | e.message:findi("What queue?") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Starzin_the_Sweet_One.lua#L5) Queue, Starzin, gleefully, stinkin', whispers, giggles, glances · question |

## Q00723

**Teleportr** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Teleportr.lua)

NPC candidates 1501011

**Inputs** · hail / she / home

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Teleportr.lua#L3) \[She / home\] · Teleportr, None, Seek, Though, Mittens, friendly, smuggler, summoned, supposed, control · directions |
| event\_say · 4 | e.message:findi("she") | [L5 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Teleportr.lua#L5) Teleportr, Druzzil, Plane, Time, Quintessence, Though, Norraths, celebration, teleporting, congregate, teleported, realities |
| event\_say · 6 | e.message:findi("home") | [L7 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cshome2/Teleportr.lua#L7) Teleportr, Farewell, Say, Mittens, friend, magic, place, gets, hope • MovePC 36, 0, 0, 0, 0 |

