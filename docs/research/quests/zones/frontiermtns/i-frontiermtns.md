# Frontier Mountains · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a goblin traitor](#i02260) · [a goblin whipcracker](#i02252) · [a human skeleton](#i02261) · [a sarnak spy](#i02262) · [an angry goblin](#i02263) · [an enslaved iksar](#i02264) · [an Iksar slave](#i02253) · [Cenobite Pakclaw](#i02254) · [Digmaster Duggert](#i02255) · [Finrin Talister](#i02256) · [Mentrax Mountainbone](#i02257) · [Rock Shaper Dritam](#i02258) · [script init](#i02265) · [Warlord Skargus](#i02259)

## I02260

**a goblin traitor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_goblin_traitor.lua)

NPC candidates 92067

**Inputs** · hail / plan / evidence

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_goblin_traitor.lua#L12) Serve, Sarnak, Humm, believe, token, ring, send, show · question |
| event\_say · 13 | has\_bathezid\_global(e) and e.message:findi("plan") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_goblin_traitor.lua#L14) \[evidence\] · Alrighty, Skargus, Gragbar, treachery, evidence, position, rankin', trouble · hunt |
| event\_say · 15 | has\_bathezid\_global(e) and e.message:findi("evidence") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_goblin_traitor.lua#L16) continuing, terrible, ground, makes, spits • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_goblin_traitor.lua#L17) Gragbar, Iksar, Cabilis, Skargus, Frontier, Sarnak, Off, mountains, evidence, sellin', workin', battle · request, hunt, directions • SummonItem Traitor's note #6472 |
| event\_trade · 24 | Di'zok Signet of Service #5728 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_goblin_traitor.lua#L25) relieved, respect, service, signet, looks • [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_goblin_traitor.lua#L26) \[plan\] · Skargus, though, can't, happy, plan, sits · question • SummonItem Di'zok Signet of Service #5728 • set\_global "RegalBandBathezid", "1", 5, "Y1" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02252

**a goblin whipcracker** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/%2523a_goblin_whipcracker.lua)

NPC candidates 92203

**Inputs** · start the contest / testquestfile

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 14 and player:GetLanguageSkill(14) \>= 100 and zone\_time\["zone\_hour"\]==19 and player:FindBuff(5574) → e.message:findi("start the contest") | [L9 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/%2523a_goblin_whipcracker.lua#L9) Start, King, Dronan, contest, prize • unique\_spawn #Goblin\_King\_Dronan · 92198, 0, 0, 2436, 3546, 320, 188 • unique\_spawn #Whip\_Cracker\_Garzul · 92199, 0, 0, 2404, 3541, 322, 206 • unique\_spawn #Earth\_Seer\_Hunknort · 92200, 0, 0, 2470, 3551, 313, 176 |
| event\_say · 16 | e.message:findi("testquestfile") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/%2523a_goblin_whipcracker.lua#L17) lang · variable • [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/%2523a_goblin_whipcracker.lua#L18) skill · variable • [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/%2523a_goblin_whipcracker.lua#L19) hour, zone · variable |
| event\_say · 16>20 | e.message:findi("testquestfile") → player:FindBuff(5574) | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/%2523a_goblin_whipcracker.lua#L21) hasbuff |

## I02261

**a human skeleton** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_human_skeleton.lua)

NPC candidates 92084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Wood Painting #20475 | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_human_skeleton.lua#L8) disintegrate, collapsing, scatters, begins, ground • SummonItem Silver Chained Locket #20476 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02262

**a sarnak spy** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_sarnak_spy.lua)

NPC candidates 92107

**Inputs** · proceed / get the report

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 15 | e.message:findi("proceed") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_sarnak_spy.lua#L16) \[get the report\] · Skargus, Iksar, Cabilis, Droga, outskirts, actually, finished, troubles, courier · directions, question |
| event\_say · 17 | e.message:findi("get the report") | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_sarnak_spy.lua#L18) Okay, Droga, Warslik's, Skargus, Gragbar, unimpressed, warlord's, insignia, believe, clearly · request, directions, conflict, question • SummonItem Forged Note to Courier #6471 |
| event\_trade · 25 | Traitor's note #6472 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/a_sarnak_spy.lua#L26) \[proceed\] · completing, dependable, penmanship, illegible, situation · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02263

**an angry goblin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/an_angry_goblin.lua)

NPC candidates 92186

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | has\_bathezid\_global(e) and e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/an_angry_goblin.lua#L12) miserable, evidence, promised, closely, fading · request, standing, question |
| event\_trade · 18 | has\_bathezid\_global(e) and Report to Skargus #6474 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/an_angry_goblin.lua#L19) Skargus, Follow, Skargus's, chamber, triumph, needed, report, chief · request, conflict • [L20 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/an_angry_goblin.lua#L20) Skargus, Even, slave-trading, traitor, report, taking, chief • depop\_with\_timer • unique\_spawn Warlord\_Skargus · 92185, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02264

**an enslaved iksar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/an_enslaved_iksar.lua)

NPC candidates 92195

**Inputs** · hail / Vok Na Zov / kaesora library / stupendous contraption / contraption needle / pen keys

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/an_enslaved_iksar.lua#L7) beating, broken, severe, spirit, looks |
| event\_say · 8 | e.message:findi("Vok Na Zov") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/an_enslaved_iksar.lua#L9) \[Kaesora Library / Stupendous Contraption\] · Forget, Kaesora, Library, Stupendous, Contraption, Cabilis, Arch, Duke, decipher, explorer, readable, believe, machine · request |
| event\_say · 10 | e.message:findi("kaesora library") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/an_enslaved_iksar.lua#L11) \[Vok Na Zov\] · Kaesora, Vok, Zov, discovered, dangerous, actually, location, ancient · question |
| event\_say · 12 | e.message:findi("stupendous contraption") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/an_enslaved_iksar.lua#L13) \[Scrolls of Vok Na Zov / contraption needle\] · Droga, Scrolls, Vok, Zov, Luckily, contraption, legendary, decipher, journies, leearned |
| event\_say · 14 | e.message:findi("contraption needle") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/an_enslaved_iksar.lua#L15) \[Stupendous Contraption / pen keys\] · Stupendous, Contraption, machine, operate, needle, piece, won't · request |
| event\_say · 16 | e.message:findi("pen keys") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/an_enslaved_iksar.lua#L17) \[contraption needle\] · Pen, 1, contraption, needle, number, gates, both · request, directions |
| event\_trade · 23 | Stone Key #12708 + Bone Key #12712 + Bone Necklace #12713 | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/an_enslaved_iksar.lua#L24) contraption, escapes, freedom, needle, speaks · request, gratitude • SummonItem Coarse Iron Needle #12714 • AddEXP 2000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02253

**an Iksar slave** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/92118.lua)

NPC candidates 92118

**Inputs** · hail / veltar / master rinmark sent / coppernickel key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/92118.lua#L7) definitely, unfamiliar, different, shackles, design |
| event\_say · 8 | e.message:findi("veltar") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/92118.lua#L9) \[sent\] · shines, soiled, glint, face, hope · directions, question |
| event\_say · 10 | e.message:findi("master rinmark sent") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/92118.lua#L11) \[coppernickel key\] · coppernickel, required, shackles, release, shackle · request, directions, gratitude |
| event\_say · 12 | e.message:findi("coppernickel key") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/92118.lua#L13) Part, chattering, recognized, overheard, remainder, combined |
| event\_trade · 19 | Coppernickel Key #12839 + Shackle of Copper #4194 + Shackle of Bronze #4195 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/92118.lua#L20) coppernickel, darkness, shackles, removes, shackle • SummonItem Shackle of Steel #4196 • AddEXP 50000 • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02254

**Cenobite Pakclaw** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Cenobite_Pakclaw.lua)

Empty file. No dialogue inferred.

## I02255

**Digmaster Duggert** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Digmaster_Duggert.lua)

Empty file. No dialogue inferred.

## I02256

**Finrin Talister** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Finrin_Talister.lua)

NPC candidates 92109

**Inputs** · hail / legendary site / goblins / forgotten / prize / victim

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Finrin_Talister.lua#L3) \[legendary site / goblins\] · legendary, goblins, brings, pesky, hope · question · variable |
| event\_say · 4 | e.message:findi("legendary site") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Finrin_Talister.lua#L5) enchantments, allowing, building, contains, ordinary |
| event\_say · 6 | e.message:findi("goblins") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Finrin_Talister.lua#L7) \[forgotten\] · They've, commotion, forgotten, goodness, contest, problem · gratitude |
| event\_say · 8 | e.message:findi("forgotten") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Finrin_Talister.lua#L9) \[prize\] · Fights, forgotten, remembers, suddenly, already, contest |
| event\_say · 10 | e.message:findi("prize") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Finrin_Talister.lua#L11) \[victim\] · discovered, certain, desire, goblin, victim |
| event\_say · 12 | e.message:findi("victim") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Finrin_Talister.lua#L13) Droga, relative, sneaking, already, contest, learned |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02257

**Mentrax Mountainbone** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Mentrax_Mountainbone.lua)

NPC candidates 92148

**Inputs** · hail / wenden sent me

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Mentrax_Mountainbone.lua#L8) dinner · standing |
| event\_say · 9 | e.message:findi("wenden sent me") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Mentrax_Mountainbone.lua#L10) Rejesiam, Dreadlands, patriarch, monocle, wanders, always, wanted · request, question |
| event\_trade · 16 | Giant Sized Monocle #20678 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Mentrax_Mountainbone.lua#L17) actually, giants, block, found · gratitude · variable • SummonItem Rejesiam Ore #20666 • AddEXP 25000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02258

**Rock Shaper Dritam** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Rock_Shaper_Dritam.lua)

Empty file. No dialogue inferred.

## I02265

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'druid\_1\_5' |

## I02259

**Warlord Skargus** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/frontiermtns/Warlord_Skargus.lua)

NPC candidates 81126, 92185

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 9 | e.timer == "depop" | depop |

