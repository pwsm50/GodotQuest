# Lake Rathetear · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a bone golem](#t02310) · [a failed apprentice](#t02311) · [a royal fish](#t02312) · [Brother Drash](#t02290) · [Cyanelle](#t02291) · [Deep](#t02292) · [Derg](#t02293) · [Eldreth](#t02294) · [Emkel Kabae](#t02295) · [Grud](#t02296) · [Kazen Fecae](#t02297) · [Kyralynn](#t02298) · [Misty Tekcihta](#t02299) · [Natasha Whitewater](#t02288) · [Princess Lenya Thex](#t02300) · [Punga](#t02301) · [Rondel](#t02302) · [Rykas](#t02303) · [Shmendrik Lavawalker](#t02304) · [Srynda](#t02305) · [Taia Lyfol](#t02306) · [tainted aquagoblin](#t02289) · [Trug](#t02307) · [Turgan](#t02308) · [Vrynn](#t02309)

## T02310

**a bone golem** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/a_bone_golem.lua)

NPC candidates 51153

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | AddToHateList player, 1 • spawn2 a\_failed\_apprentice · 51152, 0, 0, -1518.9, 347.6, 53, 98.9 |

## T02311

**a failed apprentice** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/a_failed_apprentice.lua)

NPC candidates 51152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | AddToHateList player, 1 • spawn2 a\_tortured\_soul · 51144, 0, 0, -1518.9, 347.6, 53, 31 |

## T02312

**a royal fish** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/a_royal_fish.lua)

NPC candidates 51011

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/a_royal_fish.lua#L3) understanding, flutters, thoughts, reading, staring |
| event\_trade · 9 | Fish Food #12271 | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/a_royal_fish.lua#L10) transforms, mixture, gladly, gulps • unique\_spawn Princess\_Lenya\_Thex · 51176, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • Faction Clerics of Tunare #226 10 • Faction King Tearis Thex #279 10 • Faction Anti-mage #5002 10 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02290

**Brother Drash** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Brother_Drash.lua)

NPC candidates 51000

**Inputs** · hail / hayle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Brother_Drash.lua#L4) Follow, Rodcet, Nife, life, path, true |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Brother_Drash.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("hayle") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Brother_Drash.lua#L10) Paw, master, cages, light, saved, taken · question |
| event\_say · 8>11 | e.message:findi("hayle") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Brother_Drash.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T02291

**Cyanelle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Cyanelle.lua)

NPC candidates 51093

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Cyanelle.lua#L3) greeting · variable |

## T02292

**Deep** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Deep.lua)

NPC candidates 51044

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Deep.lua#L5) ignores |
| event\_trade · 11 | Trunt's Head #1686 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Deep.lua#L12) closes, lowers, slowly, stares, looks • [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Deep.lua#L13) Overthere, audience, projects, brother, discuss, granted · directions, conflict · variable • QuestReward Trunt's Head #1686 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02293

**Derg** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Derg.lua)

NPC candidates 51046

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Derg.lua#L3) Yesterday, Jumping, Down, platform, always, bottom, breath, jumped · directions, question |

## T02294

**Eldreth** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Eldreth.lua)

NPC candidates 51025

**Inputs** · hail / that was scary / stanos sent me / translate / pay

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Eldreth.lua#L5) Leave, scoundrels, powerful, wizards, alone, annoy · standing, question |
| event\_say · 6 | e.message:findi("that was scary") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Eldreth.lua#L7) Everyone, Fish, trembling, powerful, always, detest, nobody · question · variable |
| event\_say · 8 | e.message:findi("stanos sent me") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Eldreth.lua#L9) Stanos, Herkanor, thought, killed, nearly, case, dead · conflict, question |
| event\_say · 10 | e.message:findi("translate") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Eldreth.lua#L11) Circle, Hanns, Fox, translated, specialty, nothing, codes, wants · trade |
| event\_say · 12 | e.message:findi("pay") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Eldreth.lua#L13) Aye, 100, translate, anything, bearable, platinum, bottles · request, trade |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Eldreth.lua#L19) expecting, obviously, forget, looks, milk · question |
| event\_trade · 21 | Bottle of Milk #13087 + Bottle of Milk #13087 + Combined Parchment #28012 + platinum 100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Eldreth.lua#L22) Hmm, Teir, Dal, Yendar, encountered, interesting, translate, document, language · request, directions • Faction Order of Three #342 400 • Faction Bloodsabers #221 -100 • Faction Guards of Qeynos #262 60 • Faction Opal Darkbriar #296 -60 • QuestReward Scribbled Parchment #28053 · XP 500 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02295

**Emkel Kabae** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Emkel_Kabae.lua)

NPC candidates 51047

**Inputs** · hail / symbol of the serpent / symbol of testing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Emkel_Kabae.lua#L5) Emkel, Kabae, Kazen, apprentice, symbol |
| event\_say · 6 | e.message:findi("symbol of the serpent") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Emkel_Kabae.lua#L7) Travel, Kunark, Ssessthrass, Iksar, Master, Kazen, ascension, herbalist, consider, endeavor, gathered · directions, warning |
| event\_say · 8 | e.message:findi("symbol of testing") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Emkel_Kabae.lua#L9) interpret, conduct, testing, breach, master |
| event\_trade · 15 | Twisted Symbol of the Apprentice #20643 + Rolling Stone Moss #20649 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Emkel_Kabae.lua#L16) Emkel, reaches, floats, master, reward, symbol · request, gratitude · variable • QuestReward Symbol of the Serpent #20644 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 18 | Refined Manisi Herb #20650 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Emkel_Kabae.lua#L19) Bear, Ask, Emkel, contemplate, grievous, shoulder, studying, explain · standing • QuestReward Symbol of Testing #20647 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02296

**Grud** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Grud.lua)

NPC candidates 51073

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Grud.lua#L3) Gimme, duffynitey, crushem, rocks, guud |
| event\_trade · 9 | Dufrenite #10073 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Grud.lua#L10) crush • QuestReward Crushed Dufrenite #19050 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02297

**Kazen Fecae** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua)

NPC candidates 51048

**Inputs** · hail / dark arts / prove / advance / apprentice / reagents / testing / insanity

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua#L6) Leave, mortal, reason, turns, eyes, glow · standing |
| event\_say · 7 | e.message:findi("dark arts") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua#L8) coldhearted, yourself, glowing, servant, twisted · question |
| event\_say · 9 | e.message:findi("prove") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua#L10) Sir, Edwin, Motte, Separate, pretending, plaything, wandering, recently, servants · request, conflict |
| event\_say · 11 | e.message:findi("advance") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua#L12) instruct, powerful, question, servants, secrets · request |
| event\_say · 13 | e.message:findi("apprentice") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua#L14) Visit, Venenzi, Oberendi, Nektulos, Forest, Retrieve, Emkel, Kabae, experiments, collecting, assistant, reagents, secrets · request, directions, conflict |
| event\_say · 15 | e.message:findi("reagents") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua#L16) Miragul, Kazen's, aspirations, reagents, sorcerer, forever, greater · conflict |
| event\_say · 17 | e.message:findi("testing") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua#L18) Show, Gather, mercenaries, manipulate, creations, obstacles, promising · request, hunt |
| event\_say · 19 | e.message:findi("insanity") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua#L20) Drendico, Metalbones, Show, knowledge, rantings, partner, assure, fright |
| event\_trade · 27 | Head of Sir Edwin Motte #20641 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua#L28) Excellent, Kazen, apprentice, emanating, darkness, terrible, advance · request, conflict • QuestReward Symbol of the Apprentice #20642 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Symbol of Testing #20647 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua#L32) Kazen, incantation, themselves, creatures, directly, finishes • AddToHateList player, 1 • spawn2 a\_bone\_golem · 51153, 0, 0, -1498.9, 283.8, 58.4, 57.6 |
| event\_trade · 35 | Prepared Reagent Box #20653 | [L36 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua#L36) Kazen, Kazen's, Miragul, apprentice, gracefully, shimmering, displayed, creation · request • QuestReward Tome of Instruction #18087 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Gkzzallk in a Box #20652 | [L40 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kazen_Fecae.lua#L40) Enjoy, promised, servant, scythe, wildly, flare • QuestReward Scythe of the Shadowed Soul #20544 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02298

**Kyralynn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kyralynn.lua)

NPC candidates 51058

**Inputs** · Hail / bracer / helm / cloak / mail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kyralynn.lua#L5) \[bracer / mail / helm / cloak\] · Kyralynn, Vrynn, reagents, husband, banded, bracer, ritual · greeting · variable |
| event\_say · 6 | e.message:findi("bracer") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kyralynn.lua#L7) 1, Dagnor's, Cauldron, dufrenite, elephant, requires, banded, bracer |
| event\_say · 8 | e.message:findi("helm") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kyralynn.lua#L9) 1, dufrenite, ogreskin, requires, chamois, glacier |
| event\_say · 10 | e.message:findi("cloak") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kyralynn.lua#L11) 1, chieftain, driftwood, dufrenite, powdered, requires |
| event\_say · 12 | e.message:findi("mail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kyralynn.lua#L13) 1, Grizzleknot, dufrenite, swordfish, requires, crushed, banded |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kyralynn.lua#L19) Impressive, rest · question |
| event\_trade · 21 | Banded Bracer #3061 + Dufrenite #10073 + Cauldron Shell #19031 + Bull Elephant Tooth #19033 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kyralynn.lua#L22) Wear · variable • QuestReward Totemic Bracers #4945 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Banded Helm #3053 + Ground Dufrenite #19051 + Glacier Bear Pelt #19042 + Ogreskin Chamois #19040 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kyralynn.lua#L25) Wear · variable • QuestReward Totemic Helm #4947 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Banded Cloak #3058 + Powdered Dufrenite #19052 + Basalt Drake Scales #19032 + Driftwood Pipe #19035 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kyralynn.lua#L28) Wear · variable • QuestReward Totemic Cloak #4948 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Banded Mail #3056 + Crushed Dufrenite #19050 + Lancer Swordfish Fin #19036 + Grizzleknot Bark #19044 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Kyralynn.lua#L31) Wear · variable • QuestReward Totemic Breastplate #4946 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02299

**Misty Tekcihta** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Misty_Tekcihta.lua)

NPC candidates 51052

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Misty_Tekcihta.lua#L3) smiles, foot, taps |
| event\_trade · 9 | Torch of Rathe #20534 | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Misty_Tekcihta.lua#L10) hands, small, ring • QuestReward Proof of Speed #20379 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02288

**Natasha Whitewater** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/%23Natasha_Whitewater.lua)

NPC candidates 51138

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L4 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/%23Natasha_Whitewater.lua#L4) Triumvirate, Water, Shmendrik, Lavawalker, decreed, deliver, fate · request |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/%23Natasha_Whitewater.lua#L9) Riptide, Hopefully, returned, capable, goblins, reaches, damage · request |
| event\_trade · 15 | Damaged Goblin Crown #28046 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/%23Natasha_Whitewater.lua#L16) Riptide, Goblins, Erudite, Omat, Vastsea, Norrath, immediately, awareness, returned, shimmer, across · request • QuestReward Ornate Sea Shell #28047 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 24 | e.signal == 1 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/%23Natasha_Whitewater.lua#L25) existence • signal Shmendrik\_Lavawalker · 51012, 2, 2000 |
| event\_signal · 27 | e.signal == 2 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/%23Natasha_Whitewater.lua#L28) Triumvirate, conflict, destined, waters |
| event\_waypoint\_arrive · 33 | e.wp == 4 and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(51012) | signal Shmendrik\_Lavawalker · 51012, 1, 2000 |

## T02300

**Princess Lenya Thex** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Princess_Lenya_Thex.lua)

NPC candidates 51176

**Inputs** · hail / proof of allegiance / dark shackles / silent watch

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "yay", 600000 |
| event\_spawn · - | — | [L3 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Princess_Lenya_Thex.lua#L3) beautiful, princess, changes, royal, fish |
| event\_spawn · - | — | [L4 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Princess_Lenya_Thex.lua#L4) free |
| event\_spawn · - | — | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Princess_Lenya_Thex.lua#L5) motions, follow, shore, glug |
| event\_timer · 9 | e.timer=="yay" | depop |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Princess_Lenya_Thex.lua#L16) \[proof of allegiance / dark shackles\] · Teir, Dal, Show, allegiance, grateful, shackles, teir'dal, rescued · gratitude |
| event\_say · 17 | e.message:findi("proof of allegiance") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Princess_Lenya_Thex.lua#L18) \[Silent Watch\] · Silent, Watch, allegiance, proof, speak, sent |
| event\_say · 19 | e.message:findi("dark shackles") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Princess_Lenya_Thex.lua#L20) Teir, Dal, Lake, Rathetear, Highkeep, transport, shackles, teir'dal, captors, magical |
| event\_say · 21 | e.message:findi("silent watch") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Princess_Lenya_Thex.lua#L22) Silent, Watch, Royal, Family's, guardians, lesson, he'll, maybe, teach |
| event\_trade · - | — | [L28 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Princess_Lenya_Thex.lua#L28) allegiance, shackles, require, shackle, proof |
| event\_trade · 30 | Brass Key #20008 + Tearon's Bracer #13108 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Princess_Lenya_Thex.lua#L31) Tearon, Highkeep, Farewell, transport, swimming, amulet, powers, reward · gratitude · variable • Faction Clerics of Tunare #226 75 • Faction King Tearis Thex #279 75 • Faction Anti-mage #5002 75 • QuestReward Royal Amulet of Thex #13109 · XP 500 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02301

**Punga** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Punga.lua)

NPC candidates 51072

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Punga.lua#L3) Gimme, duffynitey, grindem, rocks, guud |
| event\_trade · 9 | Dufrenite #10073 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Punga.lua#L10) grind • QuestReward Ground Dufrenite #19051 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02302

**Rondel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Rondel.lua)

NPC candidates 51109

**Inputs** · Hail / adventurer / what.\* other day

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Rondel.lua#L3) adventurer, stranger · greeting, question |
| event\_say · 4 | e.message:findi("adventurer") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Rondel.lua#L5) Nothing, fisherman, explore, happens, except, though |
| event\_say · 6 | e.message:findi("what.\* other day") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Rondel.lua#L7) construction, spearfishing, happened, spearing, amazing · directions |

## T02303

**Rykas** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Rykas.lua)

NPC candidates 51045

**Inputs** · hail / knowledge / Magi'kot

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Rykas.lua#L3) Rykas, Norrath, encountered, chronicler, throughout, adventure, journeyed · greeting, question · variable |
| event\_say · 4 | e.message:findi("knowledge") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Rykas.lua#L5) Magi'kot, needed, learn, small, tale, task · question |
| event\_say · 6 | e.message:findi("Magi'kot") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Rykas.lua#L7) Trilith, Magi'kot, Commonlands, Search, Jahsohn, Aksot, Mastery, Words, Power, Elements, knowledge, bestowed, further, journey · request, directions • SummonCursorItem Token of Mastery #28035 |
| event\_trade · 14 | Words of Magi\`kot #28003 + Words of Mastery #28004 + Power of the Elements #28031 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Rykas.lua#L15) Study, dedication, completed, journey, realize, speaks · directions • QuestReward Power of the Orb #18958 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02304

**Shmendrik Lavawalker** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Shmendrik_Lavawalker.lua)

NPC candidates 51012

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Shmendrik_Lavawalker.lua#L5) Lake, Rathe, Riptide, Lord, Bergurgle, commanding, subjects, greatly, minions, seeking · request, gratitude, greeting, conflict · variable |
| event\_trade · 12 | Lord Bergurgle's Crown #28044 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Shmendrik_Lavawalker.lua#L13) Riptides, Without, None, Tyrant, uncontrollably, settlements, surrounding, remainder, slaughter · request · variable • QuestReward Oil of Fennin Ro #28045 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn #Natasha\_Whitewater · 51138, 32, 0, 160, 3630.3, 51, 192.4 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 21 | e.signal == 1 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Shmendrik_Lavawalker.lua#L22) Triumvirate, Tyrant, missionaries, slaughtered, follower, decide, fellow · hunt • signal #Natasha\_Whitewater · 51138, 1, 2000 |
| event\_signal · 24 | e.signal == 2 | signal #Natasha\_Whitewater · 51138, 2, 2000 |
| event\_death\_complete · - | — | spawn2 a\_spirit\_of\_flame · 51145, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T02305

**Srynda** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Srynda.lua)

NPC candidates 51070

**Inputs** · hail / concordance of research / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Srynda.lua#L4) \[Concordance of Research\] · Mrysila, Concordance, Research, custodian |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Srynda.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("concordance of research") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Srynda.lua#L10) \[interested\] · Concordance, Research, Runes, researching, interested, research', academia, volumes |
| event\_say · 8>11 | e.message:findi("concordance of research") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Srynda.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("interested") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Srynda.lua#L16) Runes, Research, Concordance, lightstone, research', whichever, greater, several · request |
| event\_say · 14>17 | e.message:findi("interested") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Srynda.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= 0 and (ls \> 0) | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Srynda.lua#L30) Runes, Research, lightstone, research', copy · gratitude, question • QuestReward pool Runes and Research Volume I #18175 \| Runes and Research Volume II #18176 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 0 and (gls \> 0) | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Srynda.lua#L38) Concordance, Research, lightstone, research', greater · gratitude, question • QuestReward Concordance of Research #17504 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02306

**Taia Lyfol** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Taia_Lyfol.lua)

NPC candidates 51095

**Inputs** · Hail / enlightenment / happened

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Taia_Lyfol.lua#L3) \[enlightenment\] · Rathetear, enlightenment, brings, watery, lands, seek · directions, greeting, question · variable |
| event\_say · 4 | e.message:findi("enlightenment") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Taia_Lyfol.lua#L5) \[happened\] · Norrath, During, throughout, inaudible, crusades, happened, powerful |
| event\_say · 6 | e.message:findi("happened") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Taia_Lyfol.lua#L7) Death, against, brushes, forward, lightly, cheek · conflict |

## T02289

**tainted aquagoblin** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/%23tainted_aquagoblin.lua)

NPC candidates 51151

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn corrupted\_shaman · 51002, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T02307

**Trug** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Trug.lua)

NPC candidates 51071

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Trug.lua#L3) Gimme, duffynitey, powdrem, rocks, guud |
| event\_trade · 9 | Dufrenite #10073 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Trug.lua#L10) See source • QuestReward Powdered Dufrenite #19052 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02308

**Turgan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Turgan.lua)

NPC candidates 51092

**Inputs** · Hail / reliant

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Turgan.lua#L5) brings · greeting, question |
| event\_say · 6 | e.message:findi("reliant") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Turgan.lua#L7) Begone, Back, Kithicor, talking, hear · standing |
| event\_trade · 14 | Turgan's Note #18145 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Turgan.lua#L15) Turgan, steward, become, better, longer, worthy · request, standing • QuestReward Icon of the Reliant #19002 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02309

**Vrynn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Vrynn.lua)

NPC candidates 51059

**Inputs** · hail / boots / gauntlets / sleeves / leggings

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Vrynn.lua#L5) \[boots / gauntlets / sleeves / leggings\] · Vrynn, Kyralynn, spiritwalker, gauntlets, leggings, reagents, sleeves · greeting |
| event\_say · 6 | e.message:findi("boots") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Vrynn.lua#L7) 1, Lesser, Faydark, Najena, dufrenite, tentacle, chief's, require, banded |
| event\_say · 8 | e.message:findi("gauntlets") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Vrynn.lua#L9) 1, downfeather, dufrenite, gauntlets, griffenne, crushed |
| event\_say · 10 | e.message:findi("sleeves") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Vrynn.lua#L11) 1, Estate, Unrest, dufrenite, carrion, charger, require, sleeves |
| event\_say · 12 | e.message:findi("leggings") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Vrynn.lua#L13) 1, Permafrost, Estate, Unrest, dufrenite, leggings, powdered, snowball, require |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Vrynn.lua#L19) Impressive, rest · question |
| event\_trade · 21 | Banded Boots #3064 + Dufrenite #10073 + Chief's Tongue #19039 + Terror Spines #19041 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Vrynn.lua#L22) Wear · variable • QuestReward Totemic Boots #4941 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Banded Gauntlets #3062 + Crushed Dufrenite #19050 + Mammoth Rib Bone #19043 + Griffenne Downfeather #19046 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Vrynn.lua#L25) Wear · variable • QuestReward Totemic Gauntlets #4942 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 27 | Banded Sleeves #3060 + Ground Dufrenite #19051 + Ghoul Carrion #19038 + Charger Hoof Chips #19045 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Vrynn.lua#L28) Wear · variable • QuestReward Totemic Vambraces #4943 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Banded Leggings #3063 + Powdered Dufrenite #19052 + Permafrost Snowball #19034 + Bone Barbs #19037 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakerathe/Vrynn.lua#L31) Wear · variable • QuestReward Totemic Greaves #4944 · XP 200 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

