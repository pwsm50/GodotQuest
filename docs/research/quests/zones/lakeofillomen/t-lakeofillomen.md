# Lake of Ill Omen · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Astral Projection](#t02272) · [Bruiser Noz](#t02273) · [Klok Foob](#t02274) · [Klok Sargin](#t02275) · [Professor Akabao](#t02276) · [tainted barracuda](#t02271) · [Trooper Curlish](#t02277) · [Trooper Digdul](#t02278) · [Trooper Eshzik](#t02279) · [Trooper Frogzin](#t02280) · [Trooper Hegwez](#t02281) · [Trooper Kylpog](#t02282) · [Trooper Larrin](#t02283) · [Trooper Selbat](#t02284) · [Trooper Vaurk](#t02285) · [Vorash](#t02286) · [Warlord Geot](#t02287)

## T02272

**Astral Projection** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Astral_Projection.lua)

NPC candidates 85153

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Astral_Projection.lua#L3) ignores |
| event\_trade · 10 | Eye of Kaiaren #1687 | depop\_with\_timer • AddToHateList player, 1 • spawn2 Vorash · 85211, 0, 0, NPC.X+5, NPC.Y, NPC.Z, NPC.Heading • AddToHateList player, 1 • spawn2 Deep · 85223, 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02273

**Bruiser Noz** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Bruiser_Noz.lua)

NPC candidates 85226

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Bruiser_Noz.lua#L3) Stay, Klok, 30, pestered, seasons, didn't, legion, little · question |
| event\_spawn · - | — | signal Klok\_Sargin · 85140, 50000 |
| event\_signal · - | — | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Bruiser_Noz.lua#L8) Bruiser's, dares, swamp, mush |
| event\_signal · - | — | attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02274

**Klok Foob** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Klok_Foob.lua)

NPC candidates 85141

**Inputs** · hail / munch break favorite / fetch.\*sandwich / how.\*sandwich

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Klok_Foob.lua#L4) \[munch break favorite\] · Buy, Cabilis, Foob, Ooh, starvings, favorite, purchase, ahead, armor · directions, trade |
| event\_say · 5 | e.message:findi("munch break favorite") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Klok_Foob.lua#L7) \[fetch the catfish croak sandwich\] · Catfish, Haggle, Baron, Foob, broodling, favorite, sandwich, standing, break · request |
| event\_say · 8 | e.message:findi("fetch.\*sandwich") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Klok_Foob.lua#L10) \[how to make sandwich\] · Foob, Gets, sandwiches, sandwich, troubles, trouble, break · trade, question |
| event\_say · 11 | e.message:findi("how.\*sandwich") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Klok_Foob.lua#L13) Cabilis, disbelief, chortles, sandwich, catfish, froglok · directions, question |
| event\_trade · - | — | [L19 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Klok_Foob.lua#L19) Foob, sandwiches, makes, needs |
| event\_trade · 22 | Catfish Croak Sandwich #12451 + Catfish Croak Sandwich #12451 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Klok_Foob.lua#L24) Foob, Foobscale, grumbles, toughest, bashing, special, called · gratitude • Faction Cabilis Residents #440 15 • Faction Legion of Cabilis #441 3 • QuestReward Foobscale Coif #12448 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02275

**Klok Sargin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Klok_Sargin.lua)

NPC candidates 85140

**Inputs** · Sisters of Scale / slight favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("Sisters of Scale") and player:GetFaction(NPC) \<= 5 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Klok_Sargin.lua#L5) \[slight favor\] · Looking, champion, staunch, afraid, gladly, lizard · request, question |
| event\_say · 3>6 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("slight favor") and player:GetFaction(NPC) \<= 5 | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Klok_Sargin.lua#L7) purchased, requested, dragoons, garrison, examine |
| event\_trade · 15>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → player:GetFaction(NPC) \<= 5 and Sarnak Dragoon Helm #12761 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Klok_Sargin.lua#L17) Uhh, Bruiser, asking, bought, lizard, thanks, kinda · gratitude · variable • unique\_spawn Bruiser\_Noz · 85226, 0, 0, NPC.X + 5, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Klok_Sargin.lua#L25) Bruiser |
| event\_signal · - | — | signal Bruiser\_Noz · 85226, 51 |

## T02276

**Professor Akabao** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Professor_Akabao.lua)

NPC candidates 85138

**Inputs** · hail / tribes / kylong / medallion

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Professor_Akabao.lua#L4) Salutations, Iksar, isolated, traveler, visitors, ancient, regions · question |
| event\_say · 5 | e.message:findi("tribes") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Professor_Akabao.lua#L6) Iksars, Shissar, Empire, Kunark, Three, Kunzar, Iksar, Kylong, extinguished, descendant, continent, kingdoms, learning |
| event\_say · 7 | e.message:findi("kylong") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Professor_Akabao.lua#L8) Kylong, Iksar, Shissar, Kunzar, Medallion, reassembling, documented, understand, knowledge, libraries |
| event\_say · 9 | e.message:findi("medallion") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Professor_Akabao.lua#L10) Kylong, Iksar, Sarnak, Medallion, destinations, indications, attempting, fortresses, necromancy · request |
| event\_trade · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Professor_Akabao.lua#L16) Kylong, reconstruct, medallion, pieces, three, daft · question |
| event\_trade · 18 | Piece of a medallion #19962 + Piece of a medallion #19963 + Piece of a medallion #19964 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Professor_Akabao.lua#L19) Iksar, Norrath, inhospitable, rebuilding, medallion, scattered, artifact • QuestReward Medallion of the Kylong #19955 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02271

**tainted barracuda** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/%23tainted_barracuda.lua)

NPC candidates 85217

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_barracuda · 85224, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02277

**Trooper Curlish** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Curlish.lua)

NPC candidates 85146

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Curlish.lua#L3) Kloks, Water, Extractor, venturing, poisoned, purchase, drink, tried · directions, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02278

**Trooper Digdul** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Digdul.lua)

NPC candidates 85150

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Digdul.lua#L3) Lake, Ill, Omen, Strange, disappearing, fishermen, sightings, abound, rumors |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02279

**Trooper Eshzik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Eshzik.lua)

NPC candidates 85147

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Eshzik.lua#L3) Sabertooth, Cats, piercing, troopers, glances, lookout, wounded |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02280

**Trooper Frogzin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Frogzin.lua)

NPC candidates 85149

**Inputs** · hail / sign the restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Frogzin.lua#L3) Mind, Stay, yourself, dangers, parts, water, whats · standing |
| event\_say · 4 | e.message:findi("sign the restraining order") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Frogzin.lua#L5) Cabilis, Hand, enjoyment, believe, mention, banned, legion · request |
| event\_trade · 11 | Legion Order #18240 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Frogzin.lua#L12) threatening, unpleasant, mumbles, vaguely, signed • QuestReward Legion Order #18241 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02281

**Trooper Hegwez** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Hegwez.lua)

NPC candidates 85151

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Hegwez.lua#L3) Stay, Lake, Ill, Omen, adventurer, aptly, close, gates, named · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02282

**Trooper Kylpog** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Kylpog.lua)

NPC candidates 85148

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Kylpog.lua#L3) structures, reported, standing, treasure, dangers |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02283

**Trooper Larrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Larrin.lua)

NPC candidates 85007

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Larrin.lua#L3) surrounding, appearance, hatchlings, gatehouse, babble · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02284

**Trooper Selbat** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Selbat.lua)

NPC candidates 85001

**Inputs** · hail / sign the restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Selbat.lua#L3) dangerous, citizen, evening, stroll, night |
| event\_say · 4 | e.message:findi("sign the restraining order") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Selbat.lua#L5) Hand, bringing, officers, angry, order, best · request, hunt |
| event\_trade · 11 | Legion Order #18248 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Selbat.lua#L12) messenger, choose, hands, signs, note · hunt • QuestReward Legion Order #18249 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02285

**Trooper Vaurk** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Vaurk.lua)

NPC candidates 85158

**Inputs** · hail / assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Vaurk.lua#L3) \[assist\] · War, Baron, Firiona, Vie, explorers, assist, closer, draw, sent · question |
| event\_say · 4 | e.message:findi("assist") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Vaurk.lua#L5) Head, Prove, Legion, Cabilis, trespassers, allegiance, advances, survival, destroy · request, hunt |
| event\_trade · 12 | Explorer Survival Knife #8004 + Explorer Survival Knife #8004 + Explorer Survival Knife #8004 + Explorer Survival Knife #8004 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Trooper_Vaurk.lua#L13) Legion, Cabilis, trespassers, dedication, forget, dealt, soon • Faction Legion of Cabilis #441 100 • Faction Cabilis Residents #440 25 • Faction Scaled Mystics #445 25 • Faction Crusaders of Greenmist #442 25 • Faction Swift Tails #444 25 • QuestReward none · XP 25 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02286

**Vorash** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Vorash.lua)

NPC candidates 85211

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Vorash.lua#L3) Foolish, Rallos, Zek, defeated, witness, mortal, power, true · question |
| event\_death\_complete · - | — | AddToHateList player, 1 • spawn2 Xenevorash · 85208, 0, 0, -542, -807, 79.12, 0 |

## T02287

**Warlord Geot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Warlord_Geot.lua)

NPC candidates 85152

**Inputs** · hail / trooper reporting for duty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Warlord_Geot.lua#L3) exterminated, adventurer, hatchlings, problem, reports · request, gratitude, greeting |
| event\_say · 4 | e.message:findi("trooper reporting for duty") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Warlord_Geot.lua#L5) Trooper, Fill, legionnaires, attacking, promotion, caravans, consider · request, directions · variable • SummonCursorItem Lake Garrison Pack #17044 |
| event\_trade · 13 | Four Sarnak Heads #12914 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Warlord_Geot.lua#L14) War, Baron, promotion, recommend, patrols, trooper, warrior • Faction Legion of Cabilis #441 1 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Legionnaire Recommendation #18074 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 22 | Sarnak Hatchling Brain #12408 + Sarnak Hatchling Brain #12408 + Sarnak Hatchling Brain #12408 + Sarnak Hatchling Brain #12408 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lakeofillomen/Warlord_Geot.lua#L23) Bravo, greater, service, empire, reward, small · gratitude • Faction Legion of Cabilis #441 1 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • GiveCash 0, 0, 1, 0 • QuestReward Dried Froglok Leg #12614 · XP 3000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

