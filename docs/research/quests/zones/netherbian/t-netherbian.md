# Netherbian Lair · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Haven Customs Inspector](#t02570) · [A Haven Customs Officer](#t02571) · [A Haven Guard](#t02572) · [A sickly](#t02573) · [Are you](#t02574) · [Bregun Dorey](#t02563) · [Legionnaire Anolami](#t02564) · [Legionnaire Dalini](#t02565) · [Legionnaire Giru](#t02566) · [Legionnaire Hyuni](#t02567) · [Legionnaire Maxos](#t02568) · [Lerin Sardor](#t02562) · [Lerin Sardor](#t02569) · [Lerin Sardor](#t02575) · [Rocks](#t02576) · [Strange](#t02577) · [The air](#t02578) · [This passage](#t02579)

## T02570

**A Haven Customs Inspector** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/A_Haven_Customs_Inspector.lua)

NPC candidates 161058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/A_Haven_Customs_Inspector.lua#L3) mistake, made · variable |

## T02571

**A Haven Customs Officer** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/A_Haven_Customs_Officer.lua)

NPC candidates 161067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/A_Haven_Customs_Officer.lua#L3) mistake, made · variable |

## T02572

**A Haven Guard** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/A_Haven_Guard.lua)

NPC candidates 161064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/A_Haven_Guard.lua#L3) mistake, made · variable |

## T02573

**A sickly** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/A_sickly.lua)

NPC candidates 161073

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "emote", math.random(240000,360000) |
| event\_timer · - | — | set\_timer "emote", math.random(240000,360000) |
| event\_timer · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/A_sickly.lua#L7) aroma, fills, sweet |

## T02574

**Are you** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/Are_you.lua)

NPC candidates 161078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "emote", math.random(240000,360000) |
| event\_timer · - | — | set\_timer "emote", math.random(240000,360000) |
| event\_timer · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/Are_you.lua#L7) question |

## T02563

**Bregun Dorey** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Bregun_Dorey.lua)

NPC candidates 161007

**Inputs** · hail / trog / from norrath / bixies around rivervale / rivervale / good

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · 7 | e.timer == "depop" | depop |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Bregun_Dorey.lua#L14) Trog · question |
| event\_say · 15 | e.message:findi("trog") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Bregun_Dorey.lua#L16) \[from Norrath\] · Strange, Norrath, talking, closer, minute, thing, wait · question |
| event\_say · 17 | e.message:findi("from norrath") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Bregun_Dorey.lua#L18) \[Rivervale\] · Rivervale, thought, things, armor, found, heard · question |
| event\_say · 19 | e.message:findi("bixies around rivervale") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Bregun_Dorey.lua#L20) Bixies, Bixie, Crunchies, Ooooh, parts, four, hunt · request, hunt |
| event\_say · 21 | e.message:findi("rivervale") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Bregun_Dorey.lua#L22) \[Good\] |
| event\_say · 23 | e.message:findi("good") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Bregun_Dorey.lua#L24) \[bixies around Rivervale\] · Yeah, Trog, Hahaha, Troglodytes, Rivervale, Troglodyte, Bixies, speaking, things, cave · question |
| event\_trade · 31 | Bixie Crunchies #13464 + Bixie Crunchies #13464 + Bixie Crunchies #13464 + Bixie Crunchies #13464 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Bregun_Dorey.lua#L32) See source • [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Bregun_Dorey.lua#L35) Torsten, present, friend, charm · request • RemoveItem Bixie Charm #29852 • QuestReward Bixie Charm #29852 |
| event\_trade · 36 | Sealed Note to Bregun #29853 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Bregun_Dorey.lua#L37) Hahaha, Silly, Torsten, Always, Journal, Haha, Trog, directions, shoulder, snooping, nothing, it's · request, directions • QuestReward Bregun's Directions #29854 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02564

**Legionnaire Anolami** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Anolami.lua)

NPC candidates 161000

**Inputs** · hail / trog / netherbian / recuso

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Anolami.lua#L3) greeting |
| event\_say · 4 | e.message:findi("trog") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Anolami.lua#L5) Trogs, Troglodytes, Cave, Dwellers, Stinky, Netherbians, organized, anything, confused, nuisance, present |
| event\_say · 6 | e.message:findi("netherbian") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Anolami.lua#L7) Ugh, Nasty, Big, Eat, Lets, including, anything, keeping, problem, acting |
| event\_say · 8 | e.message:findi("recuso") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Anolami.lua#L9) Recuso, Refused, Question, Sanctus, Seru, Though, Netherbians, Trogs, themselves, forbidden, closest, letting, shelter · request, directions, standing, question |

## T02565

**Legionnaire Dalini** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Dalini.lua)

NPC candidates 161032

**Inputs** · hail / bregun dorey / trog / netherbian / recuso

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Dalini.lua#L5) loitering |
| event\_say · 6 | e.message:findi("bregun dorey") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Dalini.lua#L7) Yeah, Bregun, Dawnshroud, Cider, anything, remember, thirsty, fetch, guard · request |
| event\_say · 8 | e.message:findi("trog") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Dalini.lua#L9) Trogs, Troglodytes, Cave, Dwellers, Stinky, Netherbians, organized, anything, confused, nuisance, present |
| event\_say · 10 | e.message:findi("netherbian") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Dalini.lua#L11) Ugh, Nasty, Big, Eat, Lets, including, anything, keeping, problem, acting |
| event\_say · 12 | e.message:findi("recuso") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Dalini.lua#L13) Recuso, Refused, Question, Sanctus, Seru, Though, Netherbians, Trogs, themselves, forbidden, closest, letting, shelter · request, directions, standing, question |
| event\_trade · 20 | Dawnshroud Cider #29851 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Dalini.lua#L21) Dorey, troglodyte, usually, caves, roams · directions • unique\_spawn #Bregun\_Dorey · 161007, 0, 0, -365, -89, 2.1, 88 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02566

**Legionnaire Giru** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Giru.lua)

NPC candidates 161070

**Inputs** · hail / trog / netherbian / recuso

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Giru.lua#L3) Yeah, Don't, Sanctus, Seru, Trogs, Haven, whatever, trouble, guards, along, cause |
| event\_say · 4 | e.message:findi("trog") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Giru.lua#L5) Trogs, Troglodytes, Cave, Dwellers, Stinky, Netherbians, organized, anything, confused, nuisance, present |
| event\_say · 6 | e.message:findi("netherbian") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Giru.lua#L7) Ugh, Nasty, Big, Eat, Lets, including, anything, keeping, problem, acting |
| event\_say · 8 | e.message:findi("recuso") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Giru.lua#L9) Recuso, Refused, Question, Sanctus, Seru, Though, Netherbians, Trogs, themselves, forbidden, closest, letting, shelter · request, directions, standing, question |

## T02567

**Legionnaire Hyuni** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Hyuni.lua)

NPC candidates 161052

**Inputs** · hail / trog / netherbian / recuso

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Hyuni.lua#L3) Move, talkative, along, type · variable |
| event\_say · 4 | e.message:findi("trog") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Hyuni.lua#L5) Trogs, Troglodytes, Cave, Dwellers, Stinky, Netherbians, organized, anything, confused, nuisance, present |
| event\_say · 6 | e.message:findi("netherbian") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Hyuni.lua#L7) Ugh, Nasty, Big, Eat, Lets, including, anything, keeping, problem, acting |
| event\_say · 8 | e.message:findi("recuso") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Hyuni.lua#L9) Recuso, Refused, Question, Sanctus, Seru, Though, Netherbians, Trogs, themselves, forbidden, closest, letting, shelter · request, directions, standing, question |

## T02568

**Legionnaire Maxos** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Maxos.lua)

NPC candidates 161001

**Inputs** · hail / trog / netherbian / recuso

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Maxos.lua#L3) hear · question · variable |
| event\_say · 4 | e.message:findi("trog") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Maxos.lua#L5) Trogs, Troglodytes, Cave, Dwellers, Stinky, Netherbians, organized, anything, confused, nuisance, present |
| event\_say · 6 | e.message:findi("netherbian") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Maxos.lua#L7) Ugh, Nasty, Big, Eat, Lets, including, anything, keeping, problem, acting |
| event\_say · 8 | e.message:findi("recuso") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Legionnaire_Maxos.lua#L9) Recuso, Refused, Question, Sanctus, Seru, Though, Netherbians, Trogs, themselves, forbidden, closest, letting, shelter · request, directions, standing, question |

## T02562

**Lerin Sardor** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23%23Lerin_Sardor.lua)

NPC candidates 161068

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |
| event\_trade · 12 | Signed Agreement #5983 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23%23Lerin_Sardor.lua#L13) appreciation, promised, small, token · gratitude • QuestReward Jasper Kundan Earring #5984 · XP 10000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02569

**Lerin Sardor** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Lerin_Sardor.lua)

NPC candidates 161068

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 1 or e.wp == 2 | AddToHateList NPC, 1 • spawn2 A\_Troglodyte · 161020, 0, 0, -50, -308, 10, 0 |
| event\_waypoint\_arrive · 4 | e.wp == 3 or e.wp == 4 | AddToHateList NPC, 1 • spawn2 A\_Fungoid\_Sporeling · 161015, 0, 0, -41, -93, 7, 0 |
| event\_waypoint\_arrive · 6 | e.wp == 5 or e.wp == 6 | AddToHateList NPC, 1 • spawn2 A\_Troglodyte · 161020, 0, 0, -38, 206, 11, 0 |
| event\_waypoint\_arrive · 8 | e.wp == 9 | AddToHateList NPC, 1 • spawn2 A\_Netherbian\_Drone · 161004, 0, 0, -114, 467, 2, 0 • AddToHateList NPC, 1 • spawn2 A\_Netherbian\_Drone · 161004, 0, 0, -116, 469, 2, 0 |
| event\_waypoint\_arrive · 11 | e.wp == 10 | AddToHateList NPC, 1 • spawn2 A\_Netherbian\_Drone · 161004, 0, 0, -114, 467, 2, 0 |
| event\_waypoint\_arrive · 13 | e.wp == 14 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/%23Lerin_Sardor.lua#L15) Whew, contract, bargain, finally, keep, part · request • unique\_spawn ##Lerin\_Sardor · 161009, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |

## T02575

**Lerin Sardor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/Lerin_Sardor.lua)

NPC candidates 161068

**Inputs** · hail / creatures / safe passage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/Lerin_Sardor.lua#L3) \[creatures\] · Sanctus, Seru, Shadowhaven, Hand, unprotected, creatures, dealings, terrible, lurking · greeting, standing · variable |
| event\_say · 4 | e.message:findi("creatures") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/Lerin_Sardor.lua#L5) \[help by providing safe passage\] · creatures, providing, horrible, passage, filled · question |
| event\_say · 6 | e.message:findi("safe passage") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/Lerin_Sardor.lua#L7) Getting, Surely, conditions, passage, payment, trinket, across · request, trade • SummonCursorItem Unsigned Agreement #5982 |
| event\_trade · 15 | Unsigned Agreement #5982 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/Lerin_Sardor.lua#L16) throughout, agreement, payment, cavern, safely · request • QuestReward Signed Agreement #5983 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn #Lerin\_Sardor · 161008, 43, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02576

**Rocks** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/Rocks.lua)

NPC candidates 161075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "emote", math.random(240000,360000) |
| event\_timer · - | — | set\_timer "emote", math.random(240000,360000) |
| event\_timer · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/Rocks.lua#L7) occasionally, tunnel, fall, roof |

## T02577

**Strange** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/Strange.lua)

NPC candidates 161005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "emote", math.random(240000,360000) |
| event\_timer · - | — | set\_timer "emote", math.random(240000,360000) |
| event\_timer · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/Strange.lua#L7) chittering, faintly, tunnels, noises, echo |

## T02578

**The air** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/The_air.lua)

NPC candidates 161006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "emote", math.random(240000,360000) |
| event\_timer · - | — | set\_timer "emote", math.random(240000,360000) |
| event\_timer · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/The_air.lua#L7) seems, foul, less |

## T02579

**This passage** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/This_passage.lua)

NPC candidates 161076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "emote", math.random(240000,360000) |
| event\_timer · - | — | set\_timer "emote", math.random(240000,360000) |
| event\_timer · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/netherbian/This_passage.lua#L7) obviously, traffic, deal, seen |

