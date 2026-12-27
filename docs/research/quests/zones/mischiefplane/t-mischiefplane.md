# Plane of Mischief · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dandy pansy](#t02388) · [a grumpy tree](#t02389) · [a lost gnome](#t02390) · [a pretty ugly pansy](#t02391) · [a pristine gate](#t02392) · [a puny pansy](#t02393) · [a white stallion](#t02394) · [an angry pansy](#t02395) · [Ashley](#t02367) · [Bizzznawa](#t02368) · [Bob the painter](#t02369) · [Bombardier Bixie Bernice](#t02370) · [Brittina](#t02371) · [Chuckles](#t02372) · [Chuckles the Great](#t02373) · [Debbis the Fish](#t02374) · [Diana](#t02375) · [Ferjeneror](#t02376) · [foresttreasure](#t02396) · [Gorilla Scholar](#t02377) · [Hall Monitor Willy](#t02378) · [knight](#t02397) · [Life](#t02379) · [Lithiniath](#t02365) · [Lithiniath](#t02380) · [mainhalltreasure](#t02398) · [Mister Malodor](#t02381) · [Peachy D-Vicci](#t02382) · [Pinky Ekkolofezznaboten III](#t02383) · [Posie the Librarian](#t02384) · [Rissa](#t02385) · [Roxxanne](#t02386) · [script init](#t02400) · [Sniffles](#t02366) · [theater](#t02399) · [Vinny V. D-vicci](#t02387)

## T02388

**a dandy pansy** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/a_dandy_pansy.lua)

NPC candidates 126002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · - | — | depop |

## T02389

**a grumpy tree** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/a_grumpy_tree.lua)

NPC candidates 126182

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 65, ex + 65, ey - 65, ey + 65, ez - 10, ez + 20 |
| event\_enter · - | — | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/a_grumpy_tree.lua#L11) pansies, throws, bunch |
| event\_enter · 13 | pansy == 5 | spawn2 eq.ChooseRandom(126002,126001,126003,126000), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(126002,126001,126003,126000), 0, 0, NPC.X-2, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(126002,126001,126003,126000), 0, 0, NPC.X+2, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · 17 | pansy == 3 or pansy == 4 | spawn2 eq.ChooseRandom(126002,126001,126003,126000), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(126002,126001,126003,126000), 0, 0, NPC.X-2, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · 20 | otherwise | spawn2 eq.ChooseRandom(126002,126001,126003,126000), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_enter · - | — | depop\_with\_timer |

## T02390

**a lost gnome** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/a_lost_gnome.lua)

NPC candidates 126179

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/a_lost_gnome.lua#L3) Don't, lost |

## T02391

**a pretty ugly pansy** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/a_pretty_ugly_pansy.lua)

NPC candidates 126001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · - | — | depop |

## T02392

**a pristine gate** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/a_pristine_gate.lua)

NPC candidates 126262

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 65, ex + 65, ey - 65, ey + 65, ez - 10, ez + 20 |
| event\_enter · - | — | CastSpell 2098, player.ID, 0, 1 |

## T02393

**a puny pansy** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/a_puny_pansy.lua)

NPC candidates 126003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 300000 |
| event\_timer · - | — | depop |

## T02394

**a white stallion** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/a_white_stallion.lua)

NPC candidates 126312

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/a_white_stallion.lua#L3) unblinking, colorless, stares, eyes · variable |
| event\_trade · 10 | Lithiniaths Horn #22856 | QuestReward Crest of the Unicorn #24869 · XP 5000 · coin 0c 0s 0g 0p • unique\_spawn #Lithiniath · 126014, 6, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02395

**an angry pansy** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/an_angry_pansy.lua)

NPC candidates 126000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · - | — | depop |

## T02367

**Ashley** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Ashley.lua)

NPC candidates 126207

**Inputs** · hail / see you dance / teach me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Ashley.lua#L7) dancers, dance, maybe, teach · greeting, question |
| event\_say · 8 | e.message:findi("see you dance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Ashley.lua#L9) Yeah, Marinara • [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Ashley.lua#L10) Yeah, Marinara • [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Ashley.lua#L11) Yeah, Marinara • DoAnim 33 • DoAnim 33 • DoAnim 33 • DoAnim 33 |
| event\_say · 16 | e.message:findi("teach me") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Ashley.lua#L18) That's, Don't, looking, little, spirit, dance, tired • CastSpell 806, player.ID |

## T02368

**Bizzznawa** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Bizzznawa.lua)

NPC candidates 126220

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "follow", 1000 |
| event\_timer · 6>9 | e.timer == "follow" → mobtypeID | follow follow\_mob, 0 • stop\_timer "follow" |

## T02369

**Bob the painter** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Bob_the_painter.lua)

NPC candidates 126268

**Inputs** · hail / library

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Bob_the_painter.lua#L3) Ever, Say, libraries, mischief, chapter, missin, wealth · request, directions, trade, question |
| event\_say · 4 | e.message:findi("library") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Bob_the_painter.lua#L5) Every, Say, especially, mischief, freakin, library, monkeys |
| event\_trade · 12 | Words of Wealth #18008 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Bob_the_painter.lua#L13) Vinny, brother, poifect, moment, empty, he'll · request, trade • QuestReward An Empty Pot of Gold #17326 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02370

**Bombardier Bixie Bernice** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Bombardier_Bixie_Bernice.lua)

NPC candidates 126039

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Bombardier_Bixie_Bernice.lua#L4) People, trying, quiet, study, keep, shut • CastSpell 907, player.ID |

## T02371

**Brittina** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Brittina.lua)

NPC candidates 126213

**Inputs** · hail / see you dance / teach me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Brittina.lua#L7) dancers, dance, maybe, teach · greeting, question |
| event\_say · 8 | e.message:findi("see you dance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Brittina.lua#L9) Yeah, Marinara • [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Brittina.lua#L10) Yeah, Marinara • [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Brittina.lua#L11) Yeah, Marinara • DoAnim 33 • DoAnim 33 • DoAnim 33 • DoAnim 33 |
| event\_say · 16 | e.message:findi("teach me") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Brittina.lua#L18) That's, Don't, looking, little, spirit, dance, tired • CastSpell 806, player.ID |

## T02372

**Chuckles** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Chuckles.lua)

NPC candidates 126190

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "dance", 1000 |
| event\_timer · 6 | e.timer == "dance" | DoAnim 34 |

## T02373

**Chuckles the Great** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Chuckles_the_Great.lua)

NPC candidates 126281

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "dance", 1000 |
| event\_timer · 6 | e.timer == "dance" | DoAnim 34 |

## T02374

**Debbis the Fish** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Debbis_the_Fish.lua)

NPC candidates 126232

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Debbis_the_Fish.lua#L3) somebody, elses, shoes, skunk, easy |
| event\_trade · 10 | a rabbit foot #6883 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Debbis_the_Fish.lua#L11) rabbits, smelly, thing, won't, foot · request, gratitude • Faction Denizens of Mischief #437 1 • QuestReward a lucky skunk foot #6876 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02375

**Diana** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Diana.lua)

NPC candidates 126187

**Inputs** · hail / see you dance / teach me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Diana.lua#L7) dancers, dance, maybe, teach · greeting, question |
| event\_say · 8 | e.message:findi("see you dance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Diana.lua#L9) Yeah, Marinara • [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Diana.lua#L10) Yeah, Marinara • [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Diana.lua#L11) Yeah, Marinara • DoAnim 33 • DoAnim 33 • DoAnim 33 • DoAnim 33 |
| event\_say · 16 | e.message:findi("teach me") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Diana.lua#L18) That's, Don't, looking, little, spirit, dance, tired • CastSpell 806, player.ID |

## T02376

**Ferjeneror** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Ferjeneror.lua)

NPC candidates 126296

**Inputs** · hail / yes / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Ferjeneror.lua#L3) ferjeneror · question |
| event\_say · 4 | e.message:findi("yes") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Ferjeneror.lua#L5) request |
| event\_say · 6 | e.message:findi("no") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Ferjeneror.lua#L7) conflict • attack player.Name |
| event\_trade · 15 | a king cod card #1791 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Ferjeneror.lua#L16) Indeed, Inside, blackened, darkest, knight, throne, chill · request • QuestReward Deck of Spontaneous Generation #17054 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02396

**foresttreasure** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/foresttreasure.lua)

NPC candidates 126343, 126271, 126164, 126237, 126267

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TreasureSpawn · - | — | set\_timer "rotate", 47000 |
| TreasureTimer · 24>26 | e.timer == "rotate" → switch == 1 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/foresttreasure.lua#L27) First • MoveTo 697, -410, 94, 166, true • MoveTo 721, -383, 94, 237, true • MoveTo 735, -404, 94, 33, true • MoveTo 715, -422, 94, 93, true |
| TreasureTimer · 24>32 | e.timer == "rotate" → switch == 2 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/foresttreasure.lua#L33) Two • MoveTo 715, -422, 94, 93, true • MoveTo 697, -410, 94, 166, true • MoveTo 721, -383, 94, 237, true • MoveTo 735, -404, 94, 33, true |
| TreasureTimer · 24>38 | e.timer == "rotate" → switch == 3 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/foresttreasure.lua#L39) Three • MoveTo 721, -383, 94, 237, true • MoveTo 735, -404, 94, 33, true • MoveTo 715, -422, 94, 93, true • MoveTo 697, -410, 94, 166, true |
| PelaSay · 50>51 | e.message:findi("hail") → math.random(100) \< 40 | AddToHateList player, 1 |
| KliaSay · 58>59 | e.message:findi("hail") → math.random(100) \< 40 | AddToHateList player, 1 |
| XnylSay · 66>67 | e.message:findi("hail") → math.random(100) \< 40 | AddToHateList player, 1 |
| MnyupSay · 74>75 | e.message:findi("hail") → math.random(100) \< 40 | AddToHateList player, 1 |
| event\_encounter\_load · - | — | register\_npc\_event "foresttreasure" Event.spawn 126343 TreasureSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "foresttreasure" Event.combat 126343 TreasureCombat |
| event\_encounter\_load · - | — | register\_npc\_event "foresttreasure" Event.timer 126343 TreasureTimer |
| event\_encounter\_load · - | — | register\_npc\_event "foresttreasure" Event.say 126271 PelaSay |
| event\_encounter\_load · - | — | register\_npc\_event "foresttreasure" Event.say 126164 KliaSay |
| event\_encounter\_load · - | — | register\_npc\_event "foresttreasure" Event.say 126237 XnylSay |
| event\_encounter\_load · - | — | register\_npc\_event "foresttreasure" Event.say 126267 MnyupSay |

## T02377

**Gorilla Scholar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Gorilla_Scholar.lua)

NPC candidates 126244

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>4 | e.message:findi("hail") → gorlib \< 48 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Gorilla_Scholar.lua#L5) Secrets, Universe, Volume, 8, enthralled, appears, titled, tears, book |
| event\_say · 2>6 | e.message:findi("hail") → gorlib \< 98 | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Gorilla_Scholar.lua#L7) contentment, mystical, ancient, covered, corner · trade |
| event\_say · 2>8 | e.message:findi("hail") → otherwise | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Gorilla_Scholar.lua#L9) attacks, chewing, ground, throws, book • attack player.Name |

## T02378

**Hall Monitor Willy** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Hall_Monitor_Willy.lua)

NPC candidates 126348

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Hall_Monitor_Willy.lua#L3) People, trying, quiet, study, keep, shut • attack player.Name |

## T02397

**knight** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/knight.lua)

NPC candidates 126022, 126180, 126379

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| KnightSpawn · - | — | RandomKnight RandomKnight |
| RandomKnight · - | — | spawn2 knight, 0, 0, -237, 116, 74, 0 |
| KnightSignal · - | — | set\_timer "spawn", 780000 |
| KnightTimer · - | — | RandomKnight RandomKnight |
| KnightTimer · - | — | stop\_timer "spawn" |
| WhiteDeath · - | — | signal knightspawner · 126022, 1 |
| BlackDeath · - | — | signal knightspawner · 126022, 1 |
| WhiteSay · 28 | e.message:findi("hail") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/knight.lua#L29) Judging, Especially, Say, Shove, communicate, comprehend, knighthood, traveling, commoner · directions, greeting |
| BlackSay · 34 | e.message:findi("hail") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/knight.lua#L35) Squire, Curse, intelligent, friendly, goodness, pathetic, friends · directions, greeting, conflict · variable • spawn2 #a\_jovial\_white\_knight · 126180, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| WhiteTrade · 44 | a white squire #24565 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/knight.lua#L45) Tunare, Fizzlethorpe, apologize, behaviour, thoughts, playing, tunnels · gratitude • QuestReward Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 + Bone Chips #13073 · exp 10000 • spawn2 #a\_maniacal\_dark\_knight · 126379, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| WhiteTrade · - | — | return\_items NPC, player, e.trade |
| BlackTrade · 56 | a black squire #24553 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/knight.lua#L57) Tunare, Fizzlethorpe, apologize, behaviour, thoughts, playing, tunnels · gratitude • QuestReward Peridot #10028 + Peridot #10028 + Peridot #10028 + Peridot #10028 · exp 10000 • spawn2 #a\_jovial\_white\_knight · 126180, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| BlackTrade · - | — | return\_items NPC, player, e.trade |
| event\_encounter\_load · - | — | register\_npc\_event "knight" Event.spawn 126022 KnightSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "knight" Event.signal 126022 KnightSignal |
| event\_encounter\_load · - | — | register\_npc\_event "knight" Event.timer 126022 KnightTimer |
| event\_encounter\_load · - | — | register\_npc\_event "knight" Event.death\_complete 126180 WhiteDeath |
| event\_encounter\_load · - | — | register\_npc\_event "knight" Event.death\_complete 126379 BlackDeath |
| event\_encounter\_load · - | — | register\_npc\_event "knight" Event.say 126180 WhiteSay |
| event\_encounter\_load · - | — | register\_npc\_event "knight" Event.say 126379 BlackSay |
| event\_encounter\_load · - | — | register\_npc\_event "knight" Event.trade 126180 WhiteTrade |
| event\_encounter\_load · - | — | register\_npc\_event "knight" Event.trade 126379 BlackTrade |

## T02379

**Life** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Life.lua)

NPC candidates 126365

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Life.lua#L3) People, trying, quiet, study, keep, shut |

## T02365

**Lithiniath** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/%23Lithiniath.lua)

NPC candidates 126222

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 1 | [L3 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/%23Lithiniath.lua#L3) Gelistial, inflicted, madness, regards, leave, place · request, standing |

## T02380

**Lithiniath** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Lithiniath.lua)

NPC candidates 126222

**Inputs** · hail / loot / bristlebane / white stallion / tunarean court / forest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Lithiniath.lua#L3) disoriented, lithiniath, different, immense, towards · directions, question · variable |
| event\_say · 4 | e.message:findi("loot") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Lithiniath.lua#L5) Prince, Thirneg, Tunarean, Court, amassed, supply, lewts, phat, vast |
| event\_say · 6 | e.message:findi("bristlebane") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Lithiniath.lua#L7) Trust, hahahahhhhaaaahhaahahahahhhahahaahahahhhhahah, individual, exposing, rumbling, yellowed · standing |
| event\_say · 8 | e.message:findi("white stallion") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Lithiniath.lua#L9) bristlebane, creatures, stallions, creature, everyone · question |
| event\_say · 10 | e.message:findi("tunarean court") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Lithiniath.lua#L11) affiliated, antithesis, particular, magical, society · greeting |
| event\_say · 12 | e.message:findi("forest") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Lithiniath.lua#L13) forest, it's |

## T02398

**mainhalltreasure** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/mainhalltreasure.lua)

NPC candidates 126004, 126006, 126007, 126008, 126009, 126010, 126011, 126012, 126013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TreasureCombat · 2>3 | e.joined → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126268) | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/mainhalltreasure.lua#L4) You've, angry, outta, done, gone, made • depop\_with\_timer 126268 |
| TreasureCombat · 2 | e.joined | spawnhaflings spawnhaflings e |
| spawnhaflings · - | — | unique\_spawn #Dupple · 126007, 0, 0, -301, 152, 118, 194 |
| spawnhaflings · - | — | unique\_spawn #Snitch · 126012, 0, 0, -441, 186, 118, 128 |
| spawnhaflings · - | — | unique\_spawn #Blich · 126006, 0, 0, -480, 147, 118, 62 |
| spawnhaflings · - | — | unique\_spawn #Stitch · 126013, 0, 0, -479, 44, 118, 62 |
| spawnhaflings · - | — | unique\_spawn #Kitch · 126008, 0, 0, -437, 9, 118, 0 |
| spawnhaflings · - | — | unique\_spawn #Plupple · 126011, 0, 0, -340, 6, 118, 0 |
| spawnhaflings · - | — | unique\_spawn #Krupple · 126009, 0, 0, -300, 48, 118, 194 |
| spawnhaflings · - | — | unique\_spawn #Nupple · 126010, 0, 0, -341, 186, 118, 128 |
| Half1Spawn · - | — | set\_timer "depop", 300000 |
| Half2Spawn · - | — | set\_timer "depop", 300000 |
| Half3Spawn · - | — | set\_timer "depop", 300000 |
| Half4Spawn · - | — | set\_timer "depop", 300000 |
| Half5Spawn · - | — | set\_timer "depop", 300000 |
| Half6Spawn · - | — | set\_timer "depop", 300000 |
| Half7Spawn · - | — | set\_timer "depop", 300000 |
| Half8Spawn · - | — | set\_timer "depop", 300000 |
| Half1Timer · - | — | depop |
| Half2Timer · - | — | depop |
| Half3Timer · - | — | depop |
| Half4Timer · - | — | depop |
| Half5Timer · - | — | depop |
| Half6Timer · - | — | depop |
| Half7Timer · - | — | depop |
| Half8Timer · - | — | depop |
| Half1Combat · - | — | combat combat e |
| Half2Combat · - | — | combat combat e |
| Half3Combat · - | — | combat combat e |
| Half4Combat · - | — | combat combat e |
| Half5Combat · - | — | combat combat e |
| Half6Combat · - | — | combat combat e |
| Half7Combat · - | — | combat combat e |
| Half8Combat · - | — | combat combat e |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.combat 126004 TreasureCombat |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.spawn 126006 Half1Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.spawn 126007 Half2Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.spawn 126008 Half3Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.spawn 126009 Half4Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.spawn 126010 Half5Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.spawn 126011 Half6Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.spawn 126012 Half7Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.spawn 126013 Half8Spawn |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.timer 126006 Half1Timer |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.timer 126007 Half2Timer |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.timer 126008 Half3Timer |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.timer 126009 Half4Timer |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.timer 126010 Half5Timer |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.timer 126011 Half6Timer |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.timer 126012 Half7Timer |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.timer 126013 Half8Timer |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.combat 126006 Half1Combat |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.combat 126007 Half2Combat |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.combat 126008 Half3Combat |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.combat 126009 Half4Combat |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.combat 126010 Half5Combat |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.combat 126011 Half6Combat |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.combat 126012 Half7Combat |
| event\_encounter\_load · - | — | register\_npc\_event "mainhalltreasure" Event.combat 126013 Half8Combat |

## T02381

**Mister Malodor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Mister_Malodor.lua)

NPC candidates 126301

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Mister_Malodor.lua#L4) People, trying, quiet, study, keep, shut • CastSpell 906, player.ID, 0, 5 |

## T02382

**Peachy D-Vicci** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Peachy_D-Vicci.lua)

NPC candidates 126171

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Peachy_D-Vicci.lua#L3) Wanna, Sometimes, funnies, mystery, nothing, satchel, filled · request, question |
| event\_trade · 10 | Funny Money #9504 + Funny Money #9504 + Funny Money #9504 + Funny Money #9504 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Peachy_D-Vicci.lua#L11) Enjoy, everyone, already, reaches, satchel, warning · request, warning • QuestReward pool a red gift box #9505 \| a blue gift box #9506 \| A Green Gift Box #9507 \| A Black Gift Box #9508 \| a purple gift box #9509 \| a white gift box #9511 \| A Silver Gift Box #9512 \| A Grey Gift Box #9513 \| Frostmaidens Idol #6877 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02383

**Pinky Ekkolofezznaboten III** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Pinky_Ekkolofezznaboten_III.lua)

NPC candidates 126181

**Inputs** · hail / whos there \| who there \| there / will who / knock knock joke

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Pinky_Ekkolofezznaboten_III.lua#L3) Knock |
| event\_say · 4 | e.message:findi("whos there") or e.message:findi("who there") or e.message:findi("there") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Pinky_Ekkolofezznaboten_III.lua#L5) See source |
| event\_say · 6 | e.message:findi("will who") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Pinky_Ekkolofezznaboten_III.lua#L7) knock, joke · question |
| event\_say · 8 | e.message:findi("knock knock joke") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Pinky_Ekkolofezznaboten_III.lua#L9) Har, haaaarrr, knock • CastSpell 904, player.ID |

## T02384

**Posie the Librarian** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Posie_the_Librarian.lua)

NPC candidates 126215

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Posie_the_Librarian.lua#L3) You'll, library, ruined, shhhhh, books, enter · variable |
| event\_trade · 10 | a library card #9510 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Posie_the_Librarian.lua#L11) Let's, Here's, 11, Enjoy, completely, excellent, invisible, clothing, brought · question · variable • QuestReward Book of Mischief #17325 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02385

**Rissa** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Rissa.lua)

NPC candidates 126235

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 6 | e.wp == 1 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Rissa.lua#L7) Ahhhhhh, Someone, Bixie, chasing, crazy |
| event\_waypoint\_arrive · 8 | e.wp == 9 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Rissa.lua#L9) Its, Someone, almost |
| event\_waypoint\_arrive · 10 | e.wp == 12 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Rissa.lua#L11) Won't, Ahhh, anyone |
| event\_waypoint\_arrive · 12 | e.wp == 16 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Rissa.lua#L13) Bixie, running, crazed, catch, keep |
| event\_waypoint\_arrive · 14 | e.wp == 21 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Rissa.lua#L15) Someone, Bixie, salvation, carry, legs |
| event\_waypoint\_arrive · 16 | e.wp == 24 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Rissa.lua#L17) Maybe, rains, wings |
| event\_waypoint\_arrive · 18 | e.wp == 28 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Rissa.lua#L19) Blast, ahhhhhh, anyone |

## T02386

**Roxxanne** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Roxxanne.lua)

NPC candidates 126184

**Inputs** · hail / see you dance / teach me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Roxxanne.lua#L7) dancers, dance, maybe, teach · greeting, question |
| event\_say · 8 | e.message:findi("see you dance") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Roxxanne.lua#L9) Yeah, Marinara • [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Roxxanne.lua#L10) Yeah, Marinara • [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Roxxanne.lua#L11) Yeah, Marinara • DoAnim 33 • DoAnim 33 • DoAnim 33 • DoAnim 33 |
| event\_say · 16 | e.message:findi("teach me") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Roxxanne.lua#L18) That's, Don't, looking, little, spirit, dance, tired • CastSpell 806, player.ID |

## T02400

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "mainhalltreasure" |
| file · - | — | load\_encounter "foresttreasure" |
| file · - | — | load\_encounter "theater" |
| file · - | — | load\_encounter "knight" |

## T02366

**Sniffles** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/%23Sniffles.lua)

NPC candidates 126364

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/%23Sniffles.lua#L3) Don't, keel |
| event\_death\_complete · - | — | spawn2 #Stomples · 126366, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T02399

**theater** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/theater.lua)

NPC candidates 126193, 126209, 126248, 126252, 126327, 126331, 126324, 126335, 126334, 126342, 126338, 126323, 126254, 126173, 126211, 126295, 126178, 126227, 126251, 126158, 126157, 126200, 126160

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TriggerSpawn · 5 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126209) | depop 126209 |
| TriggerSpawn · - | — | set\_timer "spawn", 1000 |
| TriggerTimer · - | — | spawn2 DancingDirector · 126209, 0, 0, 162, 475, 119, 0 |
| TriggerTimer · - | — | stop\_timer "spawn" |
| TheaterSpawn · - | — | set\_timer "spawn", 47000 |
| TheaterSpawn · 18 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126248) | depop 126248 |
| TheaterSpawn · 21 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126252) | depop 126252 |
| TheaterSpawn · - | — | spawn2 #Geb · 126248, 7, 0, 66, 405, 119, 0 |
| TheaterSpawn · - | — | spawn2 #Selvz · 126252, 8, 0, 258, 405, 119, 0 |
| TheaterTimer · 29>31>32 | e.timer == "spawn" → Spawner == 1 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126327) | depop 126327 |
| TheaterTimer · 29>31>35 | e.timer == "spawn" → Spawner == 1 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126331) | depop 126331 |
| TheaterTimer · 29>31>38 | e.timer == "spawn" → Spawner == 1 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126324) | depop 126324 |
| TheaterTimer · 29>31>41 | e.timer == "spawn" → Spawner == 1 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126335) | depop 126335 |
| TheaterTimer · 29>31 | e.timer == "spawn" → Spawner == 1 | spawn2 #Lelp · 126327, 9, 0, 66, 405, 119, 0 • spawn2 #Brendaine · 126331, 10, 0, 66, 405, 119, 0 • spawn2 #Forlus · 126324, 11, 0, 258, 405, 119, 0 • spawn2 #Terana · 126335, 12, 0, 258, 405, 119, 0 |
| TheaterTimer · 29>48>49 | e.timer == "spawn" → Spawner == 2 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126334) | depop 126334 |
| TheaterTimer · 29>48>52 | e.timer == "spawn" → Spawner == 2 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126342) | depop 126342 |
| TheaterTimer · 29>48>55 | e.timer == "spawn" → Spawner == 2 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126338) | depop 126338 |
| TheaterTimer · 29>48>58 | e.timer == "spawn" → Spawner == 2 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126323) | depop 126323 |
| TheaterTimer · 29>48 | e.timer == "spawn" → Spawner == 2 | spawn2 #Osfof · 126334, 13, 0, 66, 405, 119, 0 • spawn2 #Snide · 126342, 14, 0, 66, 405, 119, 0 • spawn2 #Verna · 126338, 15, 0, 258, 405, 119, 0 • spawn2 #Lelel · 126323, 16, 0, 258, 405, 119, 0 |
| TheaterTimer · 29>65>66 | e.timer == "spawn" → Spawner == 3 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126254) | depop 126254 |
| TheaterTimer · 29>65>69 | e.timer == "spawn" → Spawner == 3 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126173) | depop 126173 |
| TheaterTimer · 29>65>72 | e.timer == "spawn" → Spawner == 3 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126211) | depop 126211 |
| TheaterTimer · 29>65>75 | e.timer == "spawn" → Spawner == 3 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126295) | depop 126295 |
| TheaterTimer · 29>65 | e.timer == "spawn" → Spawner == 3 | spawn2 #Bidalla · 126254, 17, 0, 66, 405, 119, 0 • spawn2 #Kelld · 126173, 18, 0, 66, 405, 119, 0 • spawn2 #Zerna · 126211, 19, 0, 258, 405, 119, 0 • spawn2 #Siris · 126295, 20, 0, 258, 405, 119, 0 |
| TheaterTimer · 29>82>83 | e.timer == "spawn" → Spawner == 4 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126178) | depop 126178 |
| TheaterTimer · 29>82>86 | e.timer == "spawn" → Spawner == 4 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126227) | depop 126227 |
| TheaterTimer · 29>82>89 | e.timer == "spawn" → Spawner == 4 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126251) | depop 126251 |
| TheaterTimer · 29>82>92 | e.timer == "spawn" → Spawner == 4 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126158) | depop 126158 |
| TheaterTimer · 29>82 | e.timer == "spawn" → Spawner == 4 | spawn2 #Jinara · 126178, 21, 0, 66, 405, 119, 0 • spawn2 #Nerzuz · 126227, 22, 0, 66, 405, 119, 0 • spawn2 #Tolas · 126251, 23, 0, 258, 405, 119, 0 • spawn2 #Loplo · 126158, 24, 0, 258, 405, 119, 0 |
| TheaterTimer · 29>99>100 | e.timer == "spawn" → Spawner == 5 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126157) | depop 126157 |
| TheaterTimer · 29>99>103 | e.timer == "spawn" → Spawner == 5 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126200) | depop 126200 |
| TheaterTimer · 29>99 | e.timer == "spawn" → Spawner == 5 | spawn2 #Hiana · 126157, 25, 0, 66, 405, 119, 0 • spawn2 #Uinus · 126200, 26, 0, 258, 405, 119, 0 |
| TheaterTimer · 29>108>109 | e.timer == "spawn" → Spawner == 6 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126016) | depop 126016 |
| TheaterTimer · 29>108>112 | e.timer == "spawn" → Spawner == 6 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126021) | depop 126021 |
| TheaterTimer · 29>108 | e.timer == "spawn" → Spawner == 6 | spawn2 Tunare\_Puppet · 126016, 0, 0, 153, 603, 146, 128 • spawn2 Bristlebane\_Puppet · 126021, 0, 0, 177, 603, 147, 128 |
| TheaterTimer · 29>117>118 | e.timer == "spawn" → Spawner == 7 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126017) | depop\_all 126017 |
| TheaterTimer · 29>117 | e.timer == "spawn" → Spawner == 7 | spawn2 Tribunal\_Puppet · 126017, 0, 0, 151, 624, 146, 128 • spawn2 Tribunal\_Puppet · 126017, 0, 0, 138, 624, 146, 128 |
| TheaterTimer · 29>123>124 | e.timer == "spawn" → Spawner == 8 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126019) | depop 126019 |
| TheaterTimer · 29>123 | e.timer == "spawn" → Spawner == 8 | spawn2 Tribunal\_Puppet · 126017, 0, 0, 145, 624, 146, 128 • spawn2 Erollisi\_Puppet · 126019, 0, 0, 167, 624, 146, 128 |
| TheaterTimer · 29>129>130 | e.timer == "spawn" → Spawner == 9 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126015) | depop 126015 |
| TheaterTimer · 29>129>133 | e.timer == "spawn" → Spawner == 9 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126018) | depop 126018 |
| TheaterTimer · 29>129 | e.timer == "spawn" → Spawner == 9 | spawn2 Innoruuk\_Puppet · 126015, 0, 0, 160, 624, 146, 128 • spawn2 Solusek\_Puppet · 126018, 0, 0, 185, 624, 146, 128 |
| TheaterTimer · 29>138>139 | e.timer == "spawn" → Spawner == 10 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126020) | depop 126020 |
| TheaterTimer · 29>138 | e.timer == "spawn" → Spawner == 10 | spawn2 Rallos\_Puppet · 126020, 0, 0, 174, 624, 146, 128 |
| TheaterTimer · 29>138>144>145 | e.timer == "spawn" → Spawner == 10 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126248) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126160) | depop 126160 |
| TheaterTimer · 29>138>144 | e.timer == "spawn" → Spawner == 10 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(126248) | stop\_timer "spawn" • spawn2 #Bristlebane · 126160, 0, 0, 162, 427, 154, 0 |
| TheaterTimer · 29>138>151 | e.timer == "spawn" → Spawner == 10 → otherwise | stop\_timer "spawn" • depop |
| GebGo · 161 | e.wp == 8 | SetAppearance 1 |
| SelvGo · 167 | e.wp == 8 | SetAppearance 1 |
| LelpGo · 173 | e.wp == 8 | SetAppearance 1 |
| BrendaineGo · 179 | e.wp == 8 | SetAppearance 1 |
| ForlusGo · 185 | e.wp == 8 | SetAppearance 1 |
| TeranaGo · 191 | e.wp == 8 | SetAppearance 1 |
| OsfofGo · 197 | e.wp == 8 | SetAppearance 1 |
| SnideGo · 203 | e.wp == 8 | SetAppearance 1 |
| VernaGo · 209 | e.wp == 8 | SetAppearance 1 |
| LelelGo · 215 | e.wp == 8 | SetAppearance 1 |
| BidallaGo · 221 | e.wp == 8 | SetAppearance 1 |
| KelldGo · 227 | e.wp == 8 | SetAppearance 1 |
| ZernaGo · 233 | e.wp == 8 | SetAppearance 1 |
| SirisGo · 239 | e.wp == 8 | SetAppearance 1 |
| JinaraGo · 245 | e.wp == 8 | SetAppearance 1 |
| NerzuzGo · 251 | e.wp == 8 | SetAppearance 1 |
| TolasGo · 257 | e.wp == 8 | SetAppearance 1 |
| LoploGo · 263 | e.wp == 8 | SetAppearance 1 |
| HianaGo · 269 | e.wp == 8 | SetAppearance 1 |
| UinusGo · 275 | e.wp == 8 | SetAppearance 1 |
| BristleSpawn · - | — | set\_timer "cazic", 47000 |
| BristleTimer · 286 | Where == 1 | [L287 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/theater.lua#L287) Bah, Cazic, Thule, Puppet, Ridiculously, funny |
| BristleTimer · 288 | Where == 2 | [L289 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/encounters/theater.lua#L289) everyone, nothing, home |
| BristleTimer · 290 | Where == 3 | stop\_timer "cazic" • DepopTheater DepopTheater |
| DepopTheater · - | — | depop\_all 126248 |
| DepopTheater · - | — | depop\_all 126252 |
| DepopTheater · - | — | depop\_all 126327 |
| DepopTheater · - | — | depop\_all 126331 |
| DepopTheater · - | — | depop\_all 126324 |
| DepopTheater · - | — | depop\_all 126335 |
| DepopTheater · - | — | depop\_all 126334 |
| DepopTheater · - | — | depop\_all 126342 |
| DepopTheater · - | — | depop\_all 126338 |
| DepopTheater · - | — | depop\_all 126323 |
| DepopTheater · - | — | depop\_all 126254 |
| DepopTheater · - | — | depop\_all 126173 |
| DepopTheater · - | — | depop\_all 126211 |
| DepopTheater · - | — | depop\_all 126295 |
| DepopTheater · - | — | depop\_all 126178 |
| DepopTheater · - | — | depop\_all 126227 |
| DepopTheater · - | — | depop\_all 126251 |
| DepopTheater · - | — | depop\_all 126158 |
| DepopTheater · - | — | depop\_all 126157 |
| DepopTheater · - | — | depop\_all 126200 |
| DepopTheater · - | — | depop\_all 126016 |
| DepopTheater · - | — | depop\_all 126021 |
| DepopTheater · - | — | depop\_all 126017 |
| DepopTheater · - | — | depop\_all 126019 |
| DepopTheater · - | — | depop\_all 126015 |
| DepopTheater · - | — | depop\_all 126018 |
| DepopTheater · - | — | depop\_all 126020 |
| DepopTheater · - | — | depop\_all 126160 |
| DepopTheater · - | — | depop\_all 126209 |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.spawn 126193 TriggerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.timer 126193 TriggerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.spawn 126209 TheaterSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.timer 126209 TheaterTimer |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126248 GebGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126252 SelvGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126327 LelpGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126331 BrendaineGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126324 ForlusGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126335 TeranaGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126334 OsfofGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126342 SnideGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126338 VernaGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126323 LelelGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126254 BidallaGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126173 KelldGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126211 ZernaGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126295 SirisGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126178 JinaraGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126227 NerzuzGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126251 TolasGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126158 LoploGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126157 HianaGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.waypoint\_arrive 126200 UinusGo |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.spawn 126160 BristleSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.combat 126160 BristleCombat |
| event\_encounter\_load · - | — | register\_npc\_event "theater" Event.timer 126160 BristleTimer |

## T02387

**Vinny V. D-vicci** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Vinny_V._D-vicci.lua)

NPC candidates 126277

**Inputs** · pot of gold \| pot o gold

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "fishing", 94000 |
| event\_say · 6 | e.message:findi("pot of gold") or e.message:findi("pot o gold") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Vinny_V._D-vicci.lua#L7) Pot, Bwahahahaha, Gotta, badabing, wouldn't, careful, clothes, dropped · warning, trade, question |
| event\_trade · 14 | a lucky skunk foot #6876 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Vinny_V._D-vicci.lua#L15) Nice, Lemme, Them, Yer, Bristle's, Wadda, Man, resourceful, ourselves, feelin, gettin, cards · question • Faction Denizens of Mischief #437 2 • QuestReward none · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 23 | e.timer == "fishing" | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mischiefplane/Vinny_V._D-vicci.lua#L24) fishing, always, whole, fish, it's |

