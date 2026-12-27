# The Burning Wood · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a sarnak imitator](#t00301) · [Atheling Plague](#t00295) · [Entalon](#t00296) · [Faelin Bloodbriar](#t00297) · [Naxot Deepwater](#t00298) · [Slixin Klex](#t00299) · [Telin Darkforest](#t00300)

## T00301

**a sarnak imitator** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/a_sarnak_imitator.lua)

NPC candidates 87001

**Inputs** · hail / jeb lumsed / serpent / enchantment \| masters / modani / mizzle / nadia / polzin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/a_sarnak_imitator.lua#L6) hisses |
| event\_say · 7 | e.message:findi("jeb lumsed") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/a_sarnak_imitator.lua#L8) Use, enlightened, magic, truth, done, most · directions |
| event\_say · 9 | e.message:findi("serpent") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/a_sarnak_imitator.lua#L10) Krilan, Pedin, Serpent, Four, practitioners, enchanter, five-step, crafting, powerful |
| event\_say · 11 | e.message:findi("enchantment") or e.message:findi("masters") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/a_sarnak_imitator.lua#L12) Modani, Loni, Mizzle, Gepple, Nadia, Starfeast, Polzin, Mrid, understanding, enchanters, crafters, masters, plateau |
| event\_say · 13 | e.message:findi("modani") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/a_sarnak_imitator.lua#L14) Modani, illusions, location, careful, excited, outpost · directions, warning |
| event\_say · 15 | e.message:findi("mizzle") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/a_sarnak_imitator.lua#L16) Mizzle, Modani, enlightened, mastered, spoken, travel, gnome · directions |
| event\_say · 17 | e.message:findi("nadia") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/a_sarnak_imitator.lua#L18) Nadia, beautiful, explorers, relatives, arriving, defended |
| event\_say · 19 | e.message:findi("polzin") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/a_sarnak_imitator.lua#L20) Master, Phantasms, Hmm, Polzin, Erudin, Paineel, incident, however, native, heard, hope · directions |
| event\_trade · 26 | Copy of Notes #10603 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/a_sarnak_imitator.lua#L27) Stofo, Seek, Serpent, enchantment, collected, excellent, combine, journey · request, directions • [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/a_sarnak_imitator.lua#L28) collected, complete, combine, masters, provide · request, directions • QuestReward Jeb's Seal #10604 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 30 | player:GetFaction(NPC) \< 5 and A Bundle of Staves #10639 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/a_sarnak_imitator.lua#L31) Serpent, Use, worthy, bear, hard, path, trod · standing • QuestReward Staff of the Serpent #10650 · XP 15000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00295

**Atheling Plague** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Atheling_Plague.lua)

NPC candidates 87101

**Inputs** · hail / sisters of scale / obtain the skull

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Atheling_Plague.lua#L6) conversationalist, emboldened, brought, minions, weaker · hunt · variable |
| event\_say · 7 | e.message:findi("sisters of scale") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Atheling_Plague.lua#L8) \[obtain the skull\] · coincidence, desire, obtain, skull, seek · directions |
| event\_say · 9 | e.message:findi("obtain the skull") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Atheling_Plague.lua#L10) Iksar, Digalis, complete, removing, mounted, called, mystic · request, directions |
| event\_trade · 17 | Iksar Skull #12764 | [L18 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Atheling_Plague.lua#L18) Excellent, Iksar, Sister, Scale, Say, Doval, already, another, departs, slayer, given · greeting • unique\_spawn Clerk\_Doval · 87154, 0, 0, NPC.X + 5, NPC.Y, NPC.Z • set\_timer "heal", 20000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 26 | e.timer == "heal" | CastSpell 12, 87154 |
| event\_signal · 32 | e.signal == 1 | stop\_timer "heal" |
| event\_death\_complete · - | — | stop\_timer "heal" |

## T00296

**Entalon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Entalon.lua)

NPC candidates 87004

**Inputs** · hail / quest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Entalon.lua#L3) \[quest\] · Fortunately, opportunity, preoccupied, approach, master's, smiles · request |
| event\_say · 4 | e.message:findi("quest") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Entalon.lua#L5) Jarldyn, Fier, Dal, scribblings, forewarned, rightfully, illegible, audience · request, directions |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Entalon.lua#L11) Jarldyn's, scribblings, emerald, master, plume |
| event\_trade · 12 | Scribblings #12990 + Stoneleer Emerald Plume #12755 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Entalon.lua#L13) Fool, audience, granted, master, sarnak, noble · standing, conflict • QuestReward none · XP 5000 · coin 0c 0s 0g 0p • MovePC 87, -4039, 6280, -53, 275 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00297

**Faelin Bloodbriar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Faelin_Bloodbriar.lua)

NPC candidates 87019

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Faelin_Bloodbriar.lua#L12) Didn't, finishing, strength, closer, thanks, trial · gratitude, question |
| event\_trade · 18 | Refined Ancient Sword #20481 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Faelin_Bloodbriar.lua#L19) Nature's, Balance, Innoruuk's, Xanuusus, crossguard, exhaustion, collapses, shattered, weakening · request, gratitude · variable • QuestReward Swiftwind #20487 · XP 1000000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00298

**Naxot Deepwater** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Naxot_Deepwater.lua)

NPC candidates 87002

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Naxot_Deepwater.lua#L3) Beware, creatures, beneath, burning, foliage, sarnak · warning |
| event\_trade · 9 | Ornate Sea Shell #28056 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Naxot_Deepwater.lua#L10) Praise, Triumvirate, Natasha, Ixiblat, Fer, Norrath, reflections, summoners, summoning, survive, twisted · request • QuestReward Message to Natasha #28052 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn Ixiblat\_Fer · 87014, 0, 0, 1500, -2000, -300 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00299

**Slixin Klex** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Slixin_Klex.lua)

NPC candidates 87047

**Inputs** · hail / burning / tribe / medallion / pieces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Slixin_Klex.lua#L4) burning, land · question |
| event\_say · 5 | e.message:findi("burning") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Slixin_Klex.lua#L6) Fiery, Rock, Death, destruction, splintering, weakened, burning, crushed · conflict |
| event\_say · 7 | e.message:findi("tribe") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Slixin_Klex.lua#L8) Obulus, medallion, forests, people, symbol, hills |
| event\_say · 9 | e.message:findi("medallion") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Slixin_Klex.lua#L10) Medallion, Obulus, Symbol, Broken, together, forests, longer, people, pieces · request, directions |
| event\_say · 11 | e.message:findi("pieces") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Slixin_Klex.lua#L12) Hhhhh, Three, Sselot, Another, Trakanons, Dreadlands, skeleton, purpose, torment, pieces, rotted · request |
| event\_trade · 18 | Piece of a medallion #19956 + Piece of a medallion #19957 + Piece of a medallion #19958 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Slixin_Klex.lua#L19) Ssssss, Maybe, suffered, peoples, thought, torment, useless · directions, conflict • QuestReward Medallion of the Obulus #19953 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00300

**Telin Darkforest** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua)

NPC candidates 87082

**Inputs** · hail / what are you doing \| demon / answers / evil / suspect / innoruuk / action

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:GetFaction(NPC) \< 5 → e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua#L5) serenely, wanderer, looks · greeting |
| event\_say · 3>6 | player:GetFaction(NPC) \< 5 → e.message:findi("what are you doing") or e.message:findi("demon") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua#L7) Mighty, understood, suffering, problems, answers, scarred |
| event\_say · 3>8 | player:GetFaction(NPC) \< 5 → e.message:findi("answers") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua#L9) considers, polluting, speaking, twisting, forests |
| event\_say · 3>10 | player:GetFaction(NPC) \< 5 → e.message:findi("evil") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua#L11) elsewhere, solutions, wouldn't, answers, looking |
| event\_say · 3>12 | player:GetFaction(NPC) \< 5 → e.message:findi("suspect") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua#L13) Beasts, Druids, Karana, Tunare, worshippers, throughout, changing, peaceful, reported |
| event\_say · 3>14 | player:GetFaction(NPC) \< 5 → e.message:findi("innoruuk") | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua#L15) Innoruuk, Aye, possibility, consider, slightly, surprise, eyebrow · question |
| event\_say · 3>16 | player:GetFaction(NPC) \< 5 → e.message:findi("action") | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua#L17) Deliver, Faelin, Bloodbriar, Seek, consideringly, scribbles, nature's, powerful, wanderer · request, directions • SummonCursorItem Worn Note #20472 |
| event\_say · 20 | otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua#L21) information, important, trust · standing |
| event\_trade · 27>28 | player:GetFaction(NPC) \< 5 → Dark Metal Coin #20447 | [L29 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua#L29) Faelin, Giz, Surprising, Innoruuk's, Arch, Druid, Althele, Karanas, involvement, different, discussed, scratches, stranger · request, directions, trade, question • QuestReward Worn Dark Metal Coin #20448 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 27>31 | player:GetFaction(NPC) \< 5 → Warmly Glowing Stone #20468 | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua#L32) Innoruuk, Its, pleasantries, preparation, containing, corruption, inevitable · request • QuestReward Ancient Longsword #20477 · XP 1000000 · coin 0c 0s 0g 0p |
| event\_trade · 27>34 | player:GetFaction(NPC) \< 5 → Refined Ancient Sword #20481 | [L35 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/burningwood/Telin_Darkforest.lua#L35) ancient, enchant, smithed, blades, friend · request · variable • QuestReward Refined Ancient Sword #20481 · XP 0 · coin 0c 0s 0g 0p • spawn2 Faelin\_Bloodbriar · 87019, 0, 0, 2852, 3239, -155, 109.5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

