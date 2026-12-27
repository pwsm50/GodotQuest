# Southern Desert of Ro · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Dervish Cutthroat](#i06814) · [Andad Filla](#i06802) · [Bratoq Jiplup](#i06797) · [Dible Hedledrap](#i06803) · [Farwein Windrun](#i06804) · [Friggal Bribbitz](#i06805) · [Gargantula](#i06798) · [Gilfal](#i06799) · [Instructor Maerceci](#i06800) · [Ortallius](#i06806) · [player](#i06815) · [Rathmana Allin](#i06807) · [Ruwakka](#i06808) · [Saeko L-Vinec](#i06801) · [Scout Miigle](#i06809) · [Selephra Giztral](#i06810) · [Smith Tv-ysa](#i06811) · [Soulbinder Silandra](#i06812) · [Terrorantula](#i06813)

## I06814

**a Dervish Cutthroat** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/a_Dervish_Cutthroat.lua)

NPC candidates 35120, 35121, 35130, 35136, 35083, 35102, 35090, 35132, 35073, 35012, 35015, 35040, 35098, 35048, 35099, 35072, 35125, 35016, 35085, 35133, 35074, 35100

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4>5 | e.joined → NPC.Race == 54 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/a_Dervish_Cutthroat.lua#L6) Orc, weapons, blood, spill, stomp, kill · hunt, conflict |
| event\_combat · 4>7 | e.joined → otherwise | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/a_Dervish_Cutthroat.lua#L8) Time · conflict · variable |
| event\_death\_complete · 14 | NPC.Race == 54 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/a_Dervish_Cutthroat.lua#L15) comrades, avenge, death · hunt, conflict |

## I06802

**Andad Filla** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Andad_Filla.lua)

NPC candidates 35030

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Andad_Filla.lua#L13) traveler, someone, waiting, bother · greeting |
| event\_trade · 19 | Torch of Ro #20533 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Andad_Filla.lua#L20) Seek, Misty, Tekcihta, Lake, Rathe, Run, arena, near, ways, wind · directions • SummonItem Torch of Rathe #20534 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06797

**Bratoq Jiplup** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/%2523Bratoq_Jiplup.lua)

Empty file. No dialogue inferred.

## I06803

**Dible Hedledrap** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Dible_Hedledrap.lua)

Empty file. No dialogue inferred.

## I06804

**Farwein Windrun** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Farwein_Windrun.lua)

Empty file. No dialogue inferred.

## I06805

**Friggal Bribbitz** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Friggal_Bribbitz.lua)

NPC candidates 35058

**Inputs** · hail / problem / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Friggal_Bribbitz.lua#L2) Deepest, Guk, Ritualist, Hate |
| event\_say · 12 | e.message:findi("hail") | [L13 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Friggal_Bribbitz.lua#L13) \[problem\] · Friggal, Bribbitz, Wayfarer's, Brotherhood, Witnesses, Hate, Deepest, Guk, adventurers, completing, cursing, entered, friends · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Friggal_Bribbitz.lua#L13) problem |
| event\_say · 14 | e.message:findi("problem") | [L15 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Friggal_Bribbitz.lua#L15) \[interested\] · Friggal, Bribbitz, Witnesses, Hate, Lich, Rtrangi, Frogloks, Deepest, Guk, Rtangi's, infiltrating, disfiguring, interested, sacrifices · question · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Friggal_Bribbitz.lua#L15) interested |
| event\_say · 16 | e.message:findi("interested") | [L17 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Friggal_Bribbitz.lua#L17) Friggal, Bribbitz, Deepest, Guk, inside, scout, meet, safe, says · variable |

## I06798

**Gargantula** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/%2523Gargantula.lua)

Empty file. No dialogue inferred.

## I06799

**Gilfal** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/%2523Gilfal.lua)

NPC candidates 35155

**Inputs** · hail / I am willing to help you rebuild Couragebringer \| pre\_pal \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 16 | qglobals\["pre\_pal"\] == "1" and ? #69901 | set\_global "pre\_pal", "2", 5, "F" • SummonItem ? #69902 |
| event\_trade · 20 | qglobals\["pre\_pal"\] == "3" and ? #69911 | SummonItem ? #69912 • set\_global "pre\_pal", "4", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06800

**Instructor Maerceci** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/%2523Instructor_Maerceci.lua)

NPC candidates 35151

**Inputs** · hail / happened

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:HasItem(69953) → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/%2523Instructor_Maerceci.lua#L6) \[happened\] · Something, Keelee, Rayin, happened, stundent, grave, glad · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/%2523Instructor_Maerceci.lua#L6) happened |
| event\_say · 4>7 | player:HasItem(69953) → e.message:findi("happened") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/%2523Instructor_Maerceci.lua#L8) Keelee, Deeper, Guk, Rujarkian, Oasis, Orcs, components, currently, different, gathering, locations · request · variable |
| event\_trade · 15>16 | player:HasItem(69953) → ? #69982 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/%2523Instructor_Maerceci.lua#L17) Keelee, appreciation, chivalrous, brooch, knight, saved · request, gratitude, question • SummonItem ? #69954 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06806

**Ortallius** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ortallius.lua)

NPC candidates 35036

**Inputs** · hail / dervish cutthroats / join the crusade

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ortallius.lua#L7) \[dervish cutthroats\] · Stand, Solusek, Death, cutthroats, dervish, reclaim, welcome, desert · greeting, conflict |
| event\_say · 8 | e.message:findi("dervish cutthroats") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ortallius.lua#L9) \[join the crusade\] · Solusek, extermination, cutthroats, commanded, travelers, assault · question |
| event\_say · 10 | e.message:findi("join the crusade") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ortallius.lua#L11) Hunt, enthusiastically, insignia, deaths, rarely, reward · request, hunt, gratitude |
| event\_trade · 18 | Gem of Stamina #12348 + Sparkling Sapphire #12349 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ortallius.lua#L19) Burning, Prince, Redeemed, Practice, Evil, Long, approaches, completion, instructed, yourself, prepare · request, gratitude • SummonItem Burning Rapier #7041 • Faction Temple Of Sol Ro #5029 10 • Faction Shadowed Men #416 -1 • GiveCash 0, 0, 0, 4 |
| event\_trade · 25 | Cutthroat Insignia Ring #1903 + Cutthroat Insignia Ring #1903 + Cutthroat Insignia Ring #1903 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ortallius.lua#L26) Continue, Defenders, righteousness, challenge, cleansing, addition, paladins • AddEXP 250 • Faction Temple Of Sol Ro #5029 5 • Faction Shadowed Men #416 -1 • GiveCash 8, 4, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06815

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/player.lua)

See the source for control flow or shared behavior.

## I06807

**Rathmana Allin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Rathmana_Allin.lua)

NPC candidates 35056

**Inputs** · hail / business / traveling / offer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Rathmana_Allin.lua#L9) \[traveling / business\] · Company, Won't, necessary, traveling, business, pleasant, supplies · trade, question |
| event\_say · 10 | e.message:findi("business") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Rathmana_Allin.lua#L11) Someone, Rathmana, adventurer, traveling, merchant, course, metals · request, trade |
| event\_say · 12 | e.message:findi("traveling") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Rathmana_Allin.lua#L13) \[offer\] · Ortallius, merchandise, wonderful, approach, bandits, believe · directions |
| event\_say · 14 | e.message:findi("offer") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Rathmana_Allin.lua#L15) Rathmana, beforehand, knowledge, exchange, retrieve, another · request, trade, question |
| event\_trade · 22 | Bayle List I #18808 + Bayle List II #18809 + Bayle List III #18810 + gold 20 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Rathmana_Allin.lua#L24) translate, always, gold, knew · trade • [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Rathmana_Allin.lua#L25) translation • SummonItem Bayle List #18825 |
| event\_trade · 27 | gold 30 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Rathmana_Allin.lua#L28) Solusek, friend, guide, hand, luck • Faction Temple of Solusek Ro #415 5 • Faction Shadowed Men #416 -1 • AddEXP 100 • SummonItem pool Spell: Force Snap #15022 \| Spell: Bind Affinity #15035 \| Spell: Lightning Bolt #15038 \| Spell: Quickness #15039 \| Spell: Whirl till you hurl #15303 \| Spell: Column of Fire #15328 \| Spell: Engulfing Darkness #15355 \| Spell: Banshee Aura #15364 \| Spell: Lifedraw #15445 \| Spell: Charm #16425 \| Rotted Illegible Scroll |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06808

**Ruwakka** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ruwakka.lua)

NPC candidates 35061

**Inputs** · hail / problem / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ruwakka.lua#L2) Deepest, Guk, Curse, Reborn |
| event\_say · 12 | e.message:findi("hail") | [L13 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ruwakka.lua#L13) \[problem\] · Ruwakka, Wayfarers, Brotherhood, adventurers, recruiting, fighters, froggies, friends · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ruwakka.lua#L13) problem |
| event\_say · 14 | e.message:findi("problem") | [L15 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ruwakka.lua#L15) \[interested\] · Ruwakka, First, Witness, Cauldron, Hate, Deepest, Guk, interested, followers, strongest, amassing, harness · question · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ruwakka.lua#L15) interested |
| event\_say · 16 | e.message:findi("interested") | [L17 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Ruwakka.lua#L17) Ruwakka, Crush, First, Witness, followers, smashes, effect, fist, left |

## I06801

**Saeko L-Vinec** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/%2523Saeko_L-Vinec.lua)

Empty file. No dialogue inferred.

## I06809

**Scout Miigle** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Scout_Miigle.lua)

NPC candidates 35057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Scout_Miigle.lua#L2) Deepest, Guk, Rescue |

## I06810

**Selephra Giztral** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Selephra_Giztral.lua)

Empty file. No dialogue inferred.

## I06811

**Smith Tv-ysa** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Smith_Tv-ysa.lua)

NPC candidates 35032

**Inputs** · hail / Concordance of Research / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Smith_Tv-ysa.lua#L8) \[Concordance of Research\] · Concordance, Research, guardian |
| event\_say · 9 | e.message:findi("Concordance of Research") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Smith_Tv-ysa.lua#L10) \[interested\] · Concordance, Research, Runes, researching, interested, research', academia, volumes |
| event\_say · 11 | e.message:findi("interested") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Smith_Tv-ysa.lua#L12) Runes, Research, Concordance, lightstone, research', whichever, greater, several · request |
| event\_trade · 18 | Lightstone #10300 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Smith_Tv-ysa.lua#L19) Runes, Research, lightstone, research', copy · gratitude, question • SummonItem pool Runes and Research Volume I #18175 \| Runes and Research Volume II #18176 • Faction Dreadguard Inner #370 10 • Faction Dreadguard Outer #334 10 • Faction Dark Bargainers #236 10 • AddEXP 137200 |
| event\_trade · 27 | Greater Lightstone #10400 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Smith_Tv-ysa.lua#L28) Concordance, Research, lightstone, research', greater · gratitude, question • SummonItem Concordance of Research #17504 • Faction Dreadguard Inner #370 10 • Faction Dreadguard Outer #334 10 • Faction Dark Bargainers #236 10 • AddEXP 274400 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06812

**Soulbinder Silandra** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Soulbinder_Silandra.lua)

NPC candidates 35068

See the source for control flow or shared behavior.

## I06813

**Terrorantula** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sro/Terrorantula.lua)

NPC candidates 35144

Source text matches [T04646](../../zones/sro/t-sro.md#t04646). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

