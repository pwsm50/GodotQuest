# Erud's Crossing · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#t00876) · [a greater spirit](#t00886) · [Abe the Abandoned](#t00877) · [Dillon the Drowned](#t00878) · [Froham the Forgotten](#t00879) · [Golden Maiden](#t00880) · [Nifta](#t00881) · [Ooglyn](#t00882) · [player](#t00887) · [Sea King](#t00883) · [Srafen the Soaked](#t00884) · [Yelesom Paust](#t00885)

## T00876

**** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/98000.lua)

NPC candidates 98000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_condition "erudsxing", 1, 0 |
| event\_spawn · - | — | spawn\_condition "erudsxing", 2, 0 |

## T00886

**a greater spirit** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/a_greater_spirit.lua)

NPC candidates 8117, 98052

**Inputs** · hail / next path

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/a_greater_spirit.lua#L7) \[next path\] · Timing, cultivated, everything, everywhere, sensitive, patience · question |
| event\_say · 8 | e.message:findi("next path") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/a_greater_spirit.lua#L9) understanding, instructions, longevity, patience, remember · request, directions, standing • QuestReward A Small Gem #1667 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_timer · - | — | depop |

## T00877

**Abe the Abandoned** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Abe_the_Abandoned.lua)

NPC candidates 98050

**Inputs** · hail / Abe / eyes / combine / broken arrow / give them the arrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "letbegin", 60000 |
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Abe_the_Abandoned.lua#L10) \[ABE\] · hooookaaaheeeeyyyy, suddenly, looking, behind, shouts |
| event\_say · 11 | e.message:findi("Abe") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Abe_the_Abandoned.lua#L12) \[eyes\] · Nothing, Don't, discernible, looking, hidden, angry, can't |
| event\_say · 13 | e.message:findi("eyes") | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Abe_the_Abandoned.lua#L14) \[Combine\] · Combine, approvingly, fingernails, abandoned, fulfilled, landscape · question |
| event\_say · 15 | e.message:findi("combine") | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Abe_the_Abandoned.lua#L16) Heheheh, amusement, wouldn't, shakes, guess, you'd · question |
| event\_say · 17 | e.message:findi("broken arrow") | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Abe_the_Abandoned.lua#L18) breaking, everyone, hallowed, preserve, suddenly · request, gratitude, conflict |
| event\_say · 19 | e.message:findi("give them the arrow") | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Abe_the_Abandoned.lua#L20) shoulder, solemnly, removes, across, quiver • SummonCursorItem A Broken Arrow #1680 |
| event\_timer · 30 | counting == 1 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Abe_the_Abandoned.lua#L31) \[give them the arrow\] · Shaman, obligation, friends, broken, arrow, given · request, question |
| event\_timer · 32 | counting == 2 | [L33 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Abe_the_Abandoned.lua#L33) Eyes, Finally, Follow, Shaman, everywhere, centuries, knowledeg, everyone, hahahaha • start 34 |
| event\_timer · 35 | counting == 3 | spawn2 a\_greater\_spirit · 98052, 0, 0, 4175, -1587, -280, 115.3 • depop • stop\_timer "letbegin" |

## T00878

**Dillon the Drowned** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Dillon_the_Drowned.lua)

NPC candidates 98051

**Inputs** · hail / bore / magical enhancements / disastrous

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Dillon_the_Drowned.lua#L2) Srafen, goes · question |
| event\_spawn · - | — | signal Srafen\_the\_Soaked · 98046, 0 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Dillon_the_Drowned.lua#L8) Srafen, Froham, illusions, another, talking, weirdo, funny · question • signal Srafen\_the\_Soaked · 98046, 1 |
| event\_say · 10 | e.message:findi("bore") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Dillon_the_Drowned.lua#L11) \[magical enhancements\] · While, enhancements, commotion, couldn't, fighting, floating |
| event\_say · 12 | e.message:findi("magical enhancements") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Dillon_the_Drowned.lua#L13) \[disastrous\] · multicolored, constructed, completely, disastrous, eventually |
| event\_say · 14 | e.message:findi("disastrous") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Dillon_the_Drowned.lua#L15) particularly, afterwards, screeching, tremendous, happening |
| event\_timer · 20 | e.timer == "DillonDepop" | depop • stop\_timer "DillonDepop" |
| event\_signal · 27 | e.signal == 0 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Dillon_the_Drowned.lua#L28) \[bore\] · Srafen, illusion, company, bore · question |
| event\_signal · 29 | e.signal == 1 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Dillon_the_Drowned.lua#L30) Whatever |
| event\_signal · 31 | e.signal == 2 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Dillon_the_Drowned.lua#L32) coming, wait • start 34 • set\_timer "DillonDepop", 20000 |

## T00879

**Froham the Forgotten** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Froham_the_Forgotten.lua)

NPC candidates 98047

**Inputs** · hail / who are you / waitin / be here soon / long time / abe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "FrohamDepart", 140000 |
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Froham_the_Forgotten.lua#L10) uncomfortable, greeting, appears, mumbles, others |
| event\_say · 11 | e.message:findi("who are you") | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Froham_the_Forgotten.lua#L12) \[waitin\] · Mmmm, Froham, fiddling, fingers, glances, mumbles, waitin |
| event\_say · 13 | e.message:findi("waitin") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Froham_the_Forgotten.lua#L14) \[be ere soon\] · waitin', s'pose, it'll, soon |
| event\_say · 15 | e.message:findi("be here soon") | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Froham_the_Forgotten.lua#L16) \[long time\] · communicating, uncomfortably, important, obviously, trouble |
| event\_say · 17 | e.message:findi("long time") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Froham_the_Forgotten.lua#L18) \[Abe\] · Been, Erud, Though, Maybe, Abe, Abe's, longer'n, thinkin', friends, needed, sailed |
| event\_say · 19 | e.message:findi("abe") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Froham_the_Forgotten.lua#L20) \[a broken arrow\] · Yeah, Abe's, straight, together, talkin', beyond, broken · request |
| event\_timer · 29 | counting == 2 | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Froham_the_Forgotten.lua#L30) Looks, Abe, Dillon, fifty-fifty, treasure, guarded, heavily, always · standing, question • start 34 |
| event\_timer · 32 | counting == 5 | spawn2 Abe\_the\_Abandoned · 98050, 0, 0, 4169, -1585, -284, 181 • depop • stop\_timer "FrohamDepart" |

## T00880

**Golden Maiden** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Golden_Maiden.lua)

NPC candidates 773

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 16 · 13 | NPC.Grid == 5 and e.wp == 3 | MovePC 1, 775, 260, 22, 192 |
| callback 30 · 27 | NPC.Grid == 7 and e.wp == 20 | MovePC 24, -1606, -584, 0, 513 |

## T00881

**Nifta** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Nifta.lua)

NPC candidates 98037

**Inputs** · lights glory / bad news

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("lights glory") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Nifta.lua#L3) \[Bad news\] · Light's, Glory, Erudin, Bad, however, stories, ocean, ships, tales · question |
| event\_say · 4 | e.message:findi("bad news") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Nifta.lua#L5) Erudites, overboard, attacked, captured, watched, almost · standing |

## T00882

**Ooglyn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Ooglyn.lua)

NPC candidates 98009

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Ooglyn.lua#L3) Ooooh, Hmm, Ooglyn, waiting, forget, waitin, comin, frenz · question · variable |
| event\_trade · 10 | player:GetFactionValue(NPC) \>= 0 and Opaque Gem #1666 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Ooglyn.lua#L11) Ahhh, Follow, missed, sorry, goin, show, sign · variable • [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Ooglyn.lua#L14) shaman • Faction Truespirit #404 100 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • start 4 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 21 | e.wp == 17 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Ooglyn.lua#L22) Hab, waiting, shaman, place • set\_timer "depop", 60000 |
| event\_timer · - | — | spawn2 Srafen\_the\_Soaked · 98046, 0, 0, 4196, -1586, -280, 181 |
| event\_timer · - | — | depop\_with\_timer |

## T00887

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 2 | NPC.BoatID == 772 or NPC.BoatID == 773 | signal Monala · 98036, 1 |
| event\_enter\_zone · 4 | otherwise | signal Monala · 98036, 2 |

## T00883

**Sea King** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Sea_King.lua)

NPC candidates 772

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 16 · 13 | NPC.Grid == 5 and e.wp == 3 | MovePC 1, 775, 260, 22, 192 |
| callback 30 · 27 | NPC.Grid == 7 and e.wp == 20 | MovePC 24, -1606, -584, 0, 513 |

## T00884

**Srafen the Soaked** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Srafen_the_Soaked.lua)

NPC candidates 98046

**Inputs** · hail / here / us / wait / else / an illusion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "DillonSpawn", 170000 |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Srafen_the_Soaked.lua#L10) \[here / wait / us\] · splendid, getting, boring, lately, you've · greeting, question |
| event\_say · 11 | e.message:findi("here") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Srafen_the_Soaked.lua#L12) \[we wait\] · Dillon, Although, mermaid, waiting, called, hehehe, longer |
| event\_say · 13 | e.message:findi("us") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Srafen_the_Soaked.lua#L14) \[else\] · Srafen, Although, Dillon, Erud, Hmmmm, condition, happened, probably, remember, clothes · question |
| event\_say · 15 | e.message:findi("wait") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Srafen_the_Soaked.lua#L16) Heheheh, Heh, Ummm, hehehhaahahah, question, boredom, doesn't, obvious · standing, question |
| event\_say · 17 | e.message:findi("else") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Srafen_the_Soaked.lua#L18) Froham, Whew, Mostly, Dillon, Erud, Combine, Empire, apparently, mention, mumbles, across, couple |
| event\_say · 19 | e.message:findi("an illusion") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Srafen_the_Soaked.lua#L20) Awww, Although, Dillon, different, illusions, company, people, times · question • signal Dillon\_the\_Drowned · 98051, 1 |
| event\_signal · 26 | e.signal == 0 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Srafen_the_Soaked.lua#L27) Dillon |
| event\_signal · 28 | e.signal == 1 | [L29 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Srafen_the_Soaked.lua#L29) \[an illusion\] · Ohhh, Hehehe, Isn't, Dillon, Say, frantically, exciting, illusion, friend, laughs · question |
| event\_timer · 37 | counting == 1 | spawn2 Dillon\_the\_Drowned · 98051, 0, 0, 4186, -1562, -280, 152 |
| event\_timer · 39 | counting == 4 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Srafen_the_Soaked.lua#L40) Dillon, happened, ground, blew, hole · question • signal Dillon\_the\_Drowned · 98051, 0 |
| event\_timer · 42 | counting == 5 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Srafen_the_Soaked.lua#L44) Okay, Yet, Sometimes, Fairwell, Dillon, obviously, nothing, spirits, really, shaman · directions • start 33 • signal Dillon\_the\_Drowned · 98051, 2 |
| event\_timer · 46 | counting == 7 | spawn2 Froham\_the\_Forgotten · 98047, 0, 0, 4170, -1584, -286, 205 • stop\_timer "DillonSpawn" • depop |

## T00885

**Yelesom Paust** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Yelesom_Paust.lua)

NPC candidates 98044

**Inputs** · hail / help / camp

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Yelesom_Paust.lua#L3) Farewell, salutations, adventurer, studying, young, chat |
| event\_say · 4 | e.message:findi("help") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Yelesom_Paust.lua#L5) \[camp\] · Wonderful, Kerran, Swim, frantically, direction, couldn't, paddling, straight |
| event\_say · 6 | e.message:findi("camp") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Yelesom_Paust.lua#L7) Kerran, complete, brother, dropped, eastern, portion · request |
| event\_trade · 14 | Gans's note to Yelesom #18173 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Yelesom_Paust.lua#L15) \[help me\] · Gans, Kerrans, Anyway, constantly, impossible, primitives, surveying, furballs · question • QuestReward none · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Yelesom's Tools #1768 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/erudsxing/Yelesom_Paust.lua#L18) recovering, brother, reward, tools · request, gratitude • QuestReward Yelesom's Reports #1771 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

