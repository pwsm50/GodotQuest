# Erud's Crossing · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a greater spirit](#i01670) · [a zombie guardian](#i01671) · [a zombie sailor](#i01672) · [Abe the Abandoned](#i01662) · [Dillon the Drowned](#i01663) · [Froham the Forgotten](#i01664) · [Nifta](#i01665) · [Ooglyn](#i01666) · [Srafen the Soaked](#i01667) · [Translocator Jempar](#i01661) · [Yelesom Paust](#i01668) · [Yun Assistant Maldok](#i01669)

## I01670

**a greater spirit** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/a_greater_spirit.lua)

NPC candidates 98052

**Inputs** · hail / next path

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/a_greater_spirit.lua#L4) \[next path\] · Timing, cultivated, everything, everywhere, sensitive, patience · question |
| event\_say · 5 | e.message:findi("next path") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/a_greater_spirit.lua#L6) understanding, instructions, longevity, patience, remember · request, directions, standing • SummonItem Small Gem #1667 • depop |

## I01671

**a zombie guardian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/a_zombie_guardian.lua)

NPC candidates 98043

See the source for control flow or shared behavior.

## I01672

**a zombie sailor** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/a_zombie_sailor.lua)

NPC candidates 98013, 98000, 98012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 9 | e.joined | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/a_zombie_sailor.lua#L10) Join, Glug, Tombor, watery, grave |
| event\_death\_complete · - | — | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/a_zombie_sailor.lua#L15) See source |

## I01662

**Abe the Abandoned** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua)

NPC candidates 98050

**Inputs** · hail / Abe / eyes / combine / broken arrow / give them the arrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "letbegin", 240000 |
| event\_say · 12 | e.message:findi("hail") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua#L13) \[ABE\] · hooookaaaheeeeyyyy, suddenly, looking, behind, shouts · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua#L13) See source |
| event\_say · 14 | e.message:findi("Abe") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua#L15) \[eyes\] · Nothing, Don't, discernible, looking, hidden, angry, can't · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua#L15) eyes |
| event\_say · 16 | e.message:findi("eyes") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua#L17) \[combine\] · approvingly, fingernails, abandoned, fulfilled, landscape · question · variable • [L17 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua#L17) combine |
| event\_say · 18 | e.message:findi("combine") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua#L19) Heheheh, amusement, wouldn't, shakes, guess, you'd · question |
| event\_say · 20 | e.message:findi("broken arrow") | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua#L21) breaking, everyone, hallowed, preserve, suddenly · request, gratitude, conflict |
| event\_say · 22 | e.message:findi("give them the arrow") | [L23 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua#L23) shoulder, solemnly, removes, across, quiver • SummonItem Broken Arrow #1680 |
| event\_timer · 33 | counting == 1 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua#L34) \[give them the arrow\] · Shaman, obligation, friends, broken, arrow, given · request, question · variable • [L34 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua#L34) arrow · request |
| event\_timer · 35 | counting == 2 | [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Abe_the_Abandoned.lua#L36) Eyes, Finally, Follow, Shaman, everywhere, centuries, knowledeg, everyone, hahahaha |
| event\_timer · 38 | counting == 3 | spawn2 a\_greater\_spirit · 98052, 0, 0, 4176.4, -1563.6, -291.4, 230.6 • depop • stop\_timer "letbegin" |

## I01663

**Dillon the Drowned** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Dillon_the_Drowned.lua)

NPC candidates 98051

**Inputs** · hail / bore / magical enhancements / disastrous

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Dillon_the_Drowned.lua#L4) Srafen, goes · question |
| event\_spawn · - | — | signal Srafen\_the\_Soaked · 98046, 0 |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Dillon_the_Drowned.lua#L10) Srafen, Froham, illusions, another, talking, weirdo, funny · question • signal Srafen\_the\_Soaked · 98046, 1 |
| event\_say · 12 | e.message:findi("bore") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Dillon_the_Drowned.lua#L13) \[magical enhancements\] · While, enhancements, commotion, couldn't, fighting, floating · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Dillon_the_Drowned.lua#L13) enhancements, magical |
| event\_say · 14 | e.message:findi("magical enhancements") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Dillon_the_Drowned.lua#L15) \[disastrous\] · multicolored, constructed, completely, disastrous, eventually · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Dillon_the_Drowned.lua#L15) disastrous |
| event\_say · 16 | e.message:findi("disastrous") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Dillon_the_Drowned.lua#L17) particularly, afterwards, screeching, tremendous, happening |
| event\_timer · 22 | e.timer == "DillonDepop" | depop • stop\_timer "DillonDepop" |
| event\_signal · 29 | e.signal == 0 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Dillon_the_Drowned.lua#L30) \[bore\] · Srafen, illusion, company, bore · question |
| event\_signal · 31 | e.signal == 1 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Dillon_the_Drowned.lua#L32) Whatever |
| event\_signal · 33 | e.signal == 2 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Dillon_the_Drowned.lua#L34) coming, wait • set\_timer "DillonDepop", 20000 |

## I01664

**Froham the Forgotten** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Froham_the_Forgotten.lua)

NPC candidates 98047

**Inputs** · hail / who are you / waitin / be ere soon \| be here soon / long time / abe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "FrohamDepart", 330000 |
| event\_say · 11 | e.message:findi("hail") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Froham_the_Forgotten.lua#L12) uncomfortable, greeting, appears, mumbles, others |
| event\_say · 13 | e.message:findi("who are you") | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Froham_the_Forgotten.lua#L14) \[waitin\] · Mmmm, Froham, fiddling, fingers, glances, mumbles, waitin · variable • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Froham_the_Forgotten.lua#L14) waitin |
| event\_say · 15 | e.message:findi("waitin") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Froham_the_Forgotten.lua#L16) \[be ere soon\] · waitin', s'pose, it'll, soon |
| event\_say · 18 | e.message:findi("be ere soon") or e.message:findi("be here soon") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Froham_the_Forgotten.lua#L19) \[long time\] · communicating, uncomfortably, important, obviously, trouble · variable • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Froham_the_Forgotten.lua#L19) See source |
| event\_say · 20 | e.message:findi("long time") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Froham_the_Forgotten.lua#L21) \[Abe\] · Been, Erud, Though, Maybe, Abe, Abe's, longer'n, thinkin', friends, needed, sailed · variable • [L21 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Froham_the_Forgotten.lua#L21) Abe |
| event\_say · 22 | e.message:findi("abe") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Froham_the_Forgotten.lua#L23) \[a broken arrow\] · Yeah, Abe's, straight, together, talkin', beyond, broken · request · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Froham_the_Forgotten.lua#L23) broken, arrow |
| event\_timer · 32 | counting == 1 | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Froham_the_Forgotten.lua#L33) Looks, Abe, Dillon, fifty-fifty, treasure, guarded, heavily, always · standing, question |
| event\_timer · 35 | counting == 2 | spawn2 Abe\_the\_Abandoned · 98050, 0, 0, 4209.4, -1575.5, -289.4, 362 • depop • stop\_timer "FrohamDepart" |

## I01665

**Nifta** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Nifta.lua)

NPC candidates 98037

**Inputs** · lights glory / bad news

Source text matches [T00881](../../zones/erudsxing/t-erudsxing.md#t00881). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I01666

**Ooglyn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Ooglyn.lua)

NPC candidates 98009

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Ooglyn.lua#L6) Ooooh, Hmm, Ooglyn, waiting, forget, waitin, comin, frenz · question · variable |
| event\_trade · 13 | Opaque Gem #1666 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Ooglyn.lua#L14) Ahhh, 1600, 4200, location, friends, bottom, missed, ocean · directions · variable • [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Ooglyn.lua#L18) Stay, waiting, others, shaman, leave, place · directions, standing • Faction Truespirit #404 50 • AddEXP 1000 • set\_timer "depop", 360000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | spawn2 Srafen\_the\_Soaked · 98046, 0, 0, 4209.4, -1575.5, -289.4, 362 |
| event\_timer · - | — | depop\_with\_timer |

## I01667

**Srafen the Soaked** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua)

NPC candidates 98046

**Inputs** · hail / here / \[^%a\]us\[^%a\] \| / wait / else / an illusion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "DillonSpawn", 170000 |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L12) \[here  /  wait  /  us\] · splendid, getting, boring, lately, you've · greeting, question · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L12) See source • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L12) wait • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L12) See source |
| event\_say · 13 | e.message:findi("here") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L14) \[we wait\] · Dillon, Although, mermaid, waiting, called, hehehe, longer · variable • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L14) wait |
| event\_say · 16 | (" " .. e.message:lower() .. " "):find("\[^%a\]us\[^%a\]") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L17) \[else\] · Srafen, Although, Dillon, Erud, Hmmmm, condition, happened, probably, remember, clothes · question · variable • [L17 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L17) See source |
| event\_say · 18 | e.message:findi("wait") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L19) Heheheh, Heh, Ummm, hehehhaahahah, question, boredom, doesn't, obvious · standing, question |
| event\_say · 20 | e.message:findi("else") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L21) Froham, Whew, Mostly, Dillon, Erud, Combine, Empire, apparently, mention, mumbles, across, couple |
| event\_say · 22 | e.message:findi("an illusion") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L23) Awww, Although, Dillon, different, illusions, company, people, times · question • signal Dillon\_the\_Drowned · 98051, 1 |
| event\_signal · 29 | e.signal == 0 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L30) Dillon |
| event\_signal · 31 | e.signal == 1 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L32) \[an illusion\] · Ohhh, Hehehe, Isn't, Dillon, Say, frantically, exciting, illusion, friend, laughs · question · variable • [L32 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L32) illusion |
| event\_timer · 40 | counting == 1 | spawn2 Dillon\_the\_Drowned · 98051, 0, 0, 4198.4, -1563.4, -291.5, 304 |
| event\_timer · 42 | counting == 5 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L43) Dillon, happened, ground, blew, hole · question • signal Dillon\_the\_Drowned · 98051, 0 |
| event\_timer · 45 | counting == 6 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Srafen_the_Soaked.lua#L47) Okay, Yet, Sometimes, Fairwell, Dillon, obviously, nothing, spirits, really, shaman · directions • signal Dillon\_the\_Drowned · 98051, 2 |
| event\_timer · 49 | counting == 7 | spawn2 Froham\_the\_Forgotten · 98047, 0, 0, 4208.8, -1588.6, -291.7, 410 • stop\_timer "DillonSpawn" • depop |

## I01661

**Translocator Jempar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/%2523Translocator_Jempar.lua)

NPC candidates 98045

**Inputs** · hail / travel to erudin / travel to qeynos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/%2523Translocator_Jempar.lua#L3) \[travel to Erudin / travel to Qeynos\] · Academy, Arcane, Sciences, Erudin, Qeynos, investigate, companion, transport, meantime, problems · directions, greeting |

## I01668

**Yelesom Paust** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yelesom_Paust.lua)

NPC candidates 98044

**Inputs** · hail / help / camp

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yelesom_Paust.lua#L4) Farewell, salutations, adventurer, studying, young, chat |
| event\_say · 5 | e.message:findi("help") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yelesom_Paust.lua#L6) \[camp\] · Wonderful, Kerran, Swim, frantically, direction, couldn't, paddling, straight |
| event\_say · 7 | e.message:findi("camp") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yelesom_Paust.lua#L8) Kerran, complete, brother, dropped, eastern, portion · request |
| event\_trade · 15 | Gans's note to Yelesom #18173 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yelesom_Paust.lua#L16) \[help me\] · Gans, Kerrans, Anyway, constantly, impossible, primitives, surveying, furballs · question • AddEXP 150 |
| event\_trade · 19 | Yelesom's Tools #1768 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yelesom_Paust.lua#L20) recovering, brother, reward, tools · request, gratitude • SummonItem Yelesom's Reports #1771 • AddEXP 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01669

**Yun Assistant Maldok** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yun_Assistant_Maldok.lua)

NPC candidates 98008

**Inputs** · hail / help me escape / prepared for an attack

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.message:findi("hail") → rescue == 0 | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yun_Assistant_Maldok.lua#L9) inaudible, whispers, almost · variable • [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yun_Assistant_Maldok.lua#L10) \[help me escape\] · Kintok, attacked, prisoner, supplies, whispers, heavens · gratitude, question |
| event\_say · 7>11 | e.message:findi("hail") → rescue == 1 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yun_Assistant_Maldok.lua#L12) Kerran, afraid, return, docks, least, near · request |
| event\_say · 7>13 | e.message:findi("hail") → rescue == 2 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yun_Assistant_Maldok.lua#L14) assistance, heartily, thanking, appears, rescue · variable • [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yun_Assistant_Maldok.lua#L15) They've, Erudin, Kintok, fortunately, everything, withdrawal, shouldn't, indebted · request, gratitude, standing, question • SummonItem ? #51120 • Depop |
| event\_say · 19>20 | e.message:findi("help me escape") → rescue == 0 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yun_Assistant_Maldok.lua#L21) inaudible, whispers, almost · variable • [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yun_Assistant_Maldok.lua#L22) \[prepared for an attack\] · Erudin, composure, prepared, supplies, thoughts, whispers · request, hunt, conflict |
| event\_say · 19>23 | e.message:findi("help me escape") → rescue == 1 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yun_Assistant_Maldok.lua#L24) Kerran, afraid, return, docks, least, near · request |
| event\_say · 26>27 | e.message:findi("prepared for an attack") → rescue == 0 | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yun_Assistant_Maldok.lua#L28) inaudible, whispers, almost · variable • [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yun_Assistant_Maldok.lua#L29) Marr, whispers, applaud, servant, effort, bless • signal a\_zombie\_guardian · 98043, player.ID • follow player.ID • set\_timer "docks", 2000 |
| event\_say · 26>37 | e.message:findi("prepared for an attack") → rescue == 1 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/erudsxing/Yun_Assistant_Maldok.lua#L38) Kerran, afraid, return, docks, least, near · request |
| event\_timer · 46 | x\_npc \>= (x\_dest - 100) and x\_npc \<= (x\_dest + 100) and y\_npc \>= (y\_dest - 100) and y\_npc \<= (y\_dest + 100) | stop\_timer "docks" |

