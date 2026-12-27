# The Burning Wood · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a crippled wurm](#i00582) · [a sarnak champion](#i00593) · [a sarnak imitator](#i00594) · [Asmodin Jru-dac](#i00583) · [Atheling Plague](#i00584) · [Azdalin](#i00585) · [Clerk Doval](#i00586) · [Entalon](#i00587) · [Faelin Bloodbriar](#i00588) · [Gylton](#i00589) · [Naxot Deepwater](#i00590) · [player](#i00595) · [Slixin Klex](#i00591) · [Telin Darkforest](#i00592)

## I00582

**a crippled wurm** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/%2523a_crippled_wurm.lua)

NPC candidates 87155

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | set\_timer "kickthatface", 1000 |
| event\_timer · 13>14 | e.timer=="kickthatface" → NPC:CombatRange(NPC.Target) and kick\_avail==1 | set\_timer "resetkick", 8\*1000 |

## I00593

**a sarnak champion** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/a_sarnak_champion.lua)

NPC candidates 87004, 87089, 87042, 87003, 87077

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5788) → math.random(100) \<= 20 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/a_sarnak_champion.lua#L9) impression, pattern, perfect, search, bags · directions |

## I00594

**a sarnak imitator** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/a_sarnak_imitator.lua)

NPC candidates 87065

**Inputs** · are you jeb lumsed / serpent / masters / modani / mizzle / nadia / polzin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("are you jeb lumsed") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/a_sarnak_imitator.lua#L7) Use, enlightened, magic, truth, done, most · directions |
| event\_say · 8 | e.message:findi("serpent") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/a_sarnak_imitator.lua#L9) Krilan, Pedin, Serpent, Four, practitioners, enchanter, five-step, crafting, powerful |
| event\_say · 10 | e.message:findi("masters") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/a_sarnak_imitator.lua#L11) Modani, Loni, Mizzle, Gepple, Nadia, Starfeast, Polzin, Mrid, understanding, enchanters, crafters, masters, plateau |
| event\_say · 12 | e.message:findi("modani") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/a_sarnak_imitator.lua#L13) Modani, illusions, location, careful, excited, outpost · directions, warning |
| event\_say · 14 | e.message:findi("mizzle") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/a_sarnak_imitator.lua#L15) Mizzle, Modani, enlightened, mastered, spoken, travel, gnome · directions |
| event\_say · 16 | e.message:findi("nadia") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/a_sarnak_imitator.lua#L17) Nadia, beautiful, explorers, relatives, arriving, defended |
| event\_say · 18 | e.message:findi("polzin") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/a_sarnak_imitator.lua#L19) Master, Phantasms, Hmm, Polzin, Erudin, Paineel, incident, however, native, heard, hope · directions |
| event\_trade · 26 | Copy of Notes #10603 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/a_sarnak_imitator.lua#L27) Stofo, Seek, Serpent, enchantment, collected, excellent, combine, journey · request, directions • SummonItem Jeb's Seal #10604 • AddEXP 5000 |
| event\_trade · 30 | Bundle of Staves #10639 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/a_sarnak_imitator.lua#L31) Serpent, Use, worthy, bear, hard, path, trod · standing • Faction Truespirit #404 30 • AddEXP 1500000 • SummonItem Staff of the Serpent #10650 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00583

**Asmodin Jru-dac** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Asmodin_Jru-dac.lua)

Empty file. No dialogue inferred.

## I00584

**Atheling Plague** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Atheling_Plague.lua)

NPC candidates 87101

**Inputs** · hail / sisters of scale / obtain the skull

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9>10 | player:HasItem(5145) → e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Atheling_Plague.lua#L11) conversationalist, emboldened, brought, minions, weaker · hunt · variable |
| event\_say · 9>12 | player:HasItem(5145) → e.message:findi("sisters of scale") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Atheling_Plague.lua#L13) \[obtain the skull\] · coincidence, desire, obtain, skull, seek · directions |
| event\_say · 9>14 | player:HasItem(5145) → e.message:findi("obtain the skull") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Atheling_Plague.lua#L15) Iksar, Digalis, complete, removing, mounted, called, mystic · request, directions |
| event\_trade · 23>24 | player:HasItem(5145) → Iksar Skull #12764 | [L26 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Atheling_Plague.lua#L26) Excellent, Iksar, Sister, Scale, Say, Doval, already, another, departs, slayer, given · greeting • QuestReward Iksar Skull #12750 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn Clerk\_Doval · 87154, 0, 0, -4067, 6351, -53, 0 • set\_timer "heal", 20000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 35>38 | e.timer == "heal" → doval.valid | CastSpell 12, doval.ID |
| event\_signal · 45 | e.signal == 1 | stop\_timer "heal" |
| event\_death\_complete · - | — | stop\_timer "heal" |

## I00585

**Azdalin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Azdalin.lua)

NPC candidates 87152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Azdalin.lua#L5) Foolish, Azdalin, adventurer, nothing · conflict |
| event\_combat · 4>6 | e.joined → random\_result \<=20 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Azdalin.lua#L7) always, worst · request · variable |
| event\_combat · 4>8 | e.joined → random\_result \<=40 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Azdalin.lua#L9) really, hate · variable |
| event\_combat · 4>10 | e.joined → otherwise | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Azdalin.lua#L11) affront, senses · variable |

## I00586

**Clerk Doval** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Clerk_Doval.lua)

NPC candidates 87154

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Clerk_Doval.lua#L5) Iksar, Ungghh, residents, demise, learn |
| event\_death\_complete · - | — | signal Atheling\_Plague · 87101, 1 |

## I00587

**Entalon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Entalon.lua)

NPC candidates 87146, 87143

**Inputs** · hail / quest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Entalon.lua#L4) \[quest\] · Fortunately, opportunity, preoccupied, approach, master's, smiles · request |
| event\_say · 5 | e.message:findi("quest") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Entalon.lua#L6) Jarldyn, Fier, Dal, scribblings, forewarned, rightfully, illegible, audience · request, directions |
| event\_trade · 12 | Scribblings #12990 + Stoneleer Emerald Plume #12755 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Entalon.lua#L13) Fool, audience, granted, master, sarnak, noble · standing, conflict • AddEXP 5000 • MovePC 87, -4039, 6280, -53 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00588

**Faelin Bloodbriar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Faelin_Bloodbriar.lua)

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Faelin_Bloodbriar.lua#L4) Didn't, finishing, strength, closer, thanks, trial · gratitude, question |
| event\_trade · 10 | Refined Ancient Sword #20481 | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Faelin_Bloodbriar.lua#L11) Nature's, Balance, Innoruuk's, Xanuusus, crossguard, exhaustion, collapses, shattered, weakening · request, gratitude · variable • SummonItem Swiftwind #20487 • AddEXP 1000000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00589

**Gylton** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Gylton.lua)

NPC candidates 87070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Gylton.lua#L3) perish, realm, kept, weak • [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Gylton.lua#L4) affront, always, really, senses, worst · request · variable |
| event\_death\_complete · - | — | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Gylton.lua#L9) Xyl, blasphemous, trembles, brother, ground, slams · hunt |

## I00590

**Naxot Deepwater** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Naxot_Deepwater.lua)

NPC candidates 87002

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Naxot_Deepwater.lua#L4) Beware, creatures, beneath, burning, foliage, sarnak · warning |
| event\_trade · 10 | Ornate Sea Shell #28056 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Naxot_Deepwater.lua#L11) Praise, Triumvirate, Natasha, Ixiblat, Fer, Norrath, reflections, summoners, summoning, survive, twisted · request • SummonItem Message to Natasha #28052 • unique\_spawn Ixiblat\_Fer · 87151, 0, 0, 1500, -2000, -375, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00595

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 6 | qglobals\["druid\_epic"\] == "12" and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(87155) | unique\_spawn #a\_crippled\_wurm · 87155, 0, 0, 0, 3000, -259, 0 |

## I00591

**Slixin Klex** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Slixin_Klex.lua)

NPC candidates 87047

**Inputs** · hail / burning / tribe / medallion / pieces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Slixin_Klex.lua#L6) burning, land · question |
| event\_say · 7 | e.message:findi("burning") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Slixin_Klex.lua#L8) Fiery, Rock, Death, destruction, splintering, weakened, burning, crushed · conflict |
| event\_say · 9 | e.message:findi("tribe") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Slixin_Klex.lua#L10) Obulus, medallion, forests, people, symbol, hills |
| event\_say · 11 | e.message:findi("medallion") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Slixin_Klex.lua#L12) Medallion, Obulus, Symbol, Broken, together, forests, longer, people, pieces · request, directions |
| event\_say · 13 | e.message:findi("pieces") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Slixin_Klex.lua#L14) Hhhhh, Three, Sselot, Another, Trakanons, Dreadlands, skeleton, purpose, torment, pieces, rotted · request |
| event\_trade · 20 | Piece of a medallion #19956 + Piece of a medallion #19957 + Piece of a medallion #19958 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Slixin_Klex.lua#L21) Ssssss, Maybe, suffered, peoples, thought, torment, useless · directions, conflict • SummonItem Medallion of the Obulus #19953 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00592

**Telin Darkforest** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Telin_Darkforest.lua)

NPC candidates 87082

**Inputs** · hail / what are you doing / answers / evil / suspect / innoruuk / action

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9>10 | fac \< 4 → e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Telin_Darkforest.lua#L11) serenely, wanderer, looks · greeting |
| event\_say · 9>12 | fac \< 4 → e.message:findi("what are you doing") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Telin_Darkforest.lua#L13) Mighty, understood, suffering, problems, answers, scarred |
| event\_say · 9>14 | fac \< 4 → e.message:findi("answers") | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Telin_Darkforest.lua#L15) considers, polluting, speaking, twisting, forests |
| event\_say · 9>16 | fac \< 4 → e.message:findi("evil") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Telin_Darkforest.lua#L17) elsewhere, solutions, wouldn't, answers, looking |
| event\_say · 9>18 | fac \< 4 → e.message:findi("suspect") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Telin_Darkforest.lua#L19) Beasts, Druids, Karana, Tunare, worshippers, throughout, changing, peaceful, reported |
| event\_say · 9>20 | fac \< 4 → e.message:findi("innoruuk") | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Telin_Darkforest.lua#L21) Innoruuk, Aye, possibility, consider, slightly, surprise, eyebrow · question |
| event\_say · 9>22 | fac \< 4 → e.message:findi("action") | [L23 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Telin_Darkforest.lua#L23) Deliver, Faelin, Bloodbriar, Seek, consideringly, scribbles, nature's, powerful, wanderer · request, directions • SummonItem Worn Note #20472 |
| event\_say · 26 | otherwise | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Telin_Darkforest.lua#L27) information, important, trust · standing |
| event\_trade · 35>36 | fac \< 4 → Dark Metal Coin #20447 | [L37 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Telin_Darkforest.lua#L37) Faelin, Giz, Surprising, Innoruuk's, Arch, Druid, Althele, Karanas, involvement, different, discussed, scratches, stranger · request, directions, trade, question • SummonItem Worn Dark Metal Coin #20448 |
| event\_trade · 35>40 | fac \< 4 → Warmly Glowing Stone #20468 | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Telin_Darkforest.lua#L41) Innoruuk, Its, pleasantries, preparation, containing, corruption, inevitable · request • AddEXP 1000000 • SummonItem Ancient Longsword #20477 |
| event\_trade · 35>45 | fac \< 4 → Refined Ancient Sword #20481 | [L46 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/burningwood/Telin_Darkforest.lua#L46) ancient, enchant, smithed, blades, friend · request · variable • SummonItem Refined Ancient Sword #20481 • spawn2 Faelin\_Bloodbriar · 54237, 0, 0, 2852, 3239, -155, 219 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

