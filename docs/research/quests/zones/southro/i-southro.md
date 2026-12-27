# southro · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Dervish Cutthroat](#i06751) · [Andad Filla](#i06738) · [Bratoq Jiplup](#i06735) · [Dahdd Jonne](#i06739) · [Dible Hedledrap](#i06740) · [Farwein Windrun](#i06741) · [Gargantula](#i06736) · [Magus Jerira](#i06742) · [Ortallius](#i06743) · [player](#i06752) · [Rathmana Allin](#i06744) · [Ruwakka](#i06745) · [Saeko L-Vinec](#i06737) · [Selephra Giztral](#i06746) · [Smith Tv-ysa](#i06747) · [Soulbinder Silandra](#i06748) · [Taldrik Stumpystout](#i06749) · [Terrorantula](#i06750)

## I06751

**a Dervish Cutthroat** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/a_Dervish_Cutthroat.lua)

NPC candidates 393055, 393096, 393098, 393052, 393057, 393051, 393097, 393105, 393106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4>5 | e.joined → NPC.Race == 54 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/a_Dervish_Cutthroat.lua#L6) Orc, weapons, blood, spill, stomp, kill · hunt, conflict |
| event\_combat · 4>7 | e.joined → otherwise | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/a_Dervish_Cutthroat.lua#L8) Time · conflict · variable |
| event\_death\_complete · 14 | NPC.Race == 54 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/a_Dervish_Cutthroat.lua#L15) comrades, avenge, death · hunt, conflict |

## I06738

**Andad Filla** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Andad_Filla.lua)

NPC candidates 393023

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Andad_Filla.lua#L13) traveler, someone, waiting, bother · greeting |
| event\_trade · 19 | Torch of Ro #20533 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Andad_Filla.lua#L20) Seek, Misty, Tekcihta, Lake, Rathe, Run, arena, near, ways, wind · directions • SummonItem Torch of Rathe #20534 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06735

**Bratoq Jiplup** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/%2523Bratoq_Jiplup.lua)

Empty file. No dialogue inferred.

## I06739

**Dahdd Jonne** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Dahdd_Jonne.lua)

Empty file. No dialogue inferred.

## I06740

**Dible Hedledrap** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Dible_Hedledrap.lua)

Empty file. No dialogue inferred.

## I06741

**Farwein Windrun** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Farwein_Windrun.lua)

Empty file. No dialogue inferred.

## I06736

**Gargantula** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/%2523Gargantula.lua)

Empty file. No dialogue inferred.

## I06742

**Magus Jerira** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Magus_Jerira.lua)

NPC candidates 393037

**Inputs** · hail / everfrost / nedaria / butcherblock / north ro / commonlands

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Magus_Jerira.lua#L7) \[Butcherblock Butcherblock  /  Commonlands Commonlands  /  Everfrost Everfrost  /  Nedaria's Landing Nedaria's Landing  /  North Ro North Ro\] · Nice, There's, Frightful, Honestly, Butcherblock, Commonlands, Everfrost, Nedaria's, Landing, North, adventurers, unfortunate, concerned, willingly · directions, warning, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Magus_Jerira.lua#L7) Butcherblock • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Magus_Jerira.lua#L7) Commonlands • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Magus_Jerira.lua#L7) Everfrost • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Magus_Jerira.lua#L7) Nedaria's, Landing • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Magus_Jerira.lua#L7) North · directions |
| event\_say · 5>9 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("everfrost") | CastSpell 4180, player.ID, 0, 1 |
| event\_say · 5>11 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("nedaria") | CastSpell 4580, player.ID, 0, 1 |
| event\_say · 5>14 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("butcherblock") | CastSpell 4179, player.ID, 0, 1 |
| event\_say · 5>17 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("north ro") | MovePC 34, -914, 2679, -25, 20 |
| event\_say · 5>21 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("commonlands") | MovePC 22, -140, -1520, 3, 280 |
| event\_say · 25>26 | otherwise → e.message:findi("hail") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Magus_Jerira.lua#L27) \[Nedaria's Landing\] · Farstone, Wayfarer, Nedaria's, Landing, possibility, studying, excuse, inside, stored · variable • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Magus_Jerira.lua#L27) Nedaria's, Landing |
| event\_say · 25>28 | otherwise → e.message:findi("nedaria") | CastSpell 4580, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06743

**Ortallius** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ortallius.lua)

NPC candidates 393063

**Inputs** · hail / dervish cutthroats / join the crusade

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ortallius.lua#L7) \[dervish cutthroats\] · Stand, Solusek, Death, cutthroats, dervish, reclaim, welcome, desert · greeting, conflict |
| event\_say · 8 | e.message:findi("dervish cutthroats") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ortallius.lua#L9) \[join the crusade\] · Solusek, extermination, cutthroats, commanded, travelers, assault · question |
| event\_say · 10 | e.message:findi("join the crusade") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ortallius.lua#L11) Hunt, enthusiastically, insignia, deaths, rarely, reward · request, hunt, gratitude |
| event\_trade · 18 | Gem of Stamina #12348 + Sparkling Sapphire #12349 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ortallius.lua#L19) Burning, Prince, Redeemed, Practice, Evil, Long, approaches, completion, instructed, yourself, prepare · request, gratitude • SummonItem Burning Rapier #7041 • Faction Temple Of Sol Ro #5029 10 • Faction Shadowed Men #416 -1 • GiveCash 0, 0, 0, 4 |
| event\_trade · 25 | Cutthroat Insignia Ring #1903 + Cutthroat Insignia Ring #1903 + Cutthroat Insignia Ring #1903 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ortallius.lua#L26) Continue, Defenders, righteousness, challenge, cleansing, addition, paladins • AddEXP 250 • Faction Temple Of Sol Ro #5029 5 • Faction Shadowed Men #416 -1 • GiveCash 8, 4, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06752

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 4 | client.valid | MovePC 35, 1033, -1447, -25, 152 |

## I06744

**Rathmana Allin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Rathmana_Allin.lua)

NPC candidates 393068

**Inputs** · hail / business / traveling / offer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Rathmana_Allin.lua#L9) \[traveling traveling  /  business business\] · Company, Won't, necessary, traveling, business, pleasant, supplies · trade, question · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Rathmana_Allin.lua#L9) traveling • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Rathmana_Allin.lua#L9) business |
| event\_say · 10 | e.message:findi("business") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Rathmana_Allin.lua#L11) Someone, Rathmana, adventurer, traveling, merchant, course, metals · request, trade |
| event\_say · 12 | e.message:findi("traveling") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Rathmana_Allin.lua#L13) \[offer offer\] · Ortallius, merchandise, wonderful, approach, bandits, believe · directions · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Rathmana_Allin.lua#L13) offer |
| event\_say · 14 | e.message:findi("offer") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Rathmana_Allin.lua#L15) Rathmana, beforehand, knowledge, exchange, retrieve, another · request, trade, question |
| event\_trade · 22 | Bayle List I #18808 + Bayle List II #18809 + Bayle List III #18810 + gold 20 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Rathmana_Allin.lua#L24) translate, always, gold, knew · trade • [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Rathmana_Allin.lua#L25) translation • SummonItem Bayle List #18825 |
| event\_trade · 27 | gold 30 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Rathmana_Allin.lua#L28) Solusek, friend, guide, hand, luck • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • AddEXP 100 • SummonItem pool Spell: Force Snap #15022 \| Spell: Bind Affinity #15035 \| Spell: Lightning Bolt #15038 \| Spell: Quickness #15039 \| Spell: Whirl till you hurl #15303 \| Spell: Column of Fire #15328 \| Spell: Engulfing Darkness #15355 \| Spell: Banshee Aura #15364 \| Spell: Lifedraw #15445 \| Spell: Charm #16425 \| Rotted Illegible Scroll |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06745

**Ruwakka** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ruwakka.lua)

NPC candidates 393026

**Inputs** · hail / problem / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ruwakka.lua#L2) Deepest, Guk, Curse, Reborn |
| event\_say · 12 | e.message:findi("hail") | [L13 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ruwakka.lua#L13) \[problem\] · Ruwakka, Wayfarers, Brotherhood, adventurers, recruiting, fighters, froggies, friends · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ruwakka.lua#L13) problem |
| event\_say · 14 | e.message:findi("problem") | [L15 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ruwakka.lua#L15) \[interested\] · Ruwakka, First, Witness, Cauldron, Hate, Deepest, Guk, interested, followers, strongest, amassing, harness · question · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ruwakka.lua#L15) interested |
| event\_say · 16 | e.message:findi("interested") | [L17 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Ruwakka.lua#L17) Ruwakka, Crush, First, Witness, followers, smashes, effect, fist, left |

## I06737

**Saeko L-Vinec** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/%2523Saeko_L-Vinec.lua)

Empty file. No dialogue inferred.

## I06746

**Selephra Giztral** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Selephra_Giztral.lua)

Empty file. No dialogue inferred.

## I06747

**Smith Tv-ysa** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Smith_Tv-ysa.lua)

NPC candidates 393077

**Inputs** · hail / Concordance of Research / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Smith_Tv-ysa.lua#L8) \[Concordance of Research Concordance of Research\] · Concordance, Research, guardian · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Smith_Tv-ysa.lua#L8) Concordance, Research |
| event\_say · 9 | e.message:findi("Concordance of Research") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Smith_Tv-ysa.lua#L10) \[interested interested\] · Concordance, Research, Runes, researching, interested, research', academia, volumes · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Smith_Tv-ysa.lua#L10) interested |
| event\_say · 11 | e.message:findi("interested") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Smith_Tv-ysa.lua#L12) Runes, Research, Concordance, lightstone, research', whichever, greater, several · request |
| event\_trade · 18 | Lightstone #10300 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Smith_Tv-ysa.lua#L19) Runes, Research, lightstone, research', copy · gratitude, question • SummonItem pool Runes and Research Volume I #18175 \| Runes and Research Volume II #18176 • Faction Dreadguard Inner #370 10 • Faction Dreadguard Outer #334 10 • Faction Dark Bargainers #236 10 • AddEXP 137200 |
| event\_trade · 27 | Greater Lightstone #10400 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Smith_Tv-ysa.lua#L28) Concordance, Research, lightstone, research', greater · gratitude, question • SummonItem Concordance of Research #17504 • Faction Dreadguard Inner #370 10 • Faction Dreadguard Outer #334 10 • Faction Dark Bargainers #236 10 • AddEXP 274400 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06748

**Soulbinder Silandra** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Soulbinder_Silandra.lua)

Empty file. No dialogue inferred.

## I06749

**Taldrik Stumpystout** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Taldrik_Stumpystout.lua)

NPC candidates 393103

**Inputs** · hail / recipe / components / cask

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Taldrik_Stumpystout.lua#L6) Move, blocking, friend, along, await, fetch · request |
| event\_say · 7 | e.message:findi("recipe") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Taldrik_Stumpystout.lua#L8) Its, ingredients, components, recently, ancient, holiest · directions, question |
| event\_say · 9 | e.message:findi("components") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Taldrik_Stumpystout.lua#L10) Excellent, Preserved, Battleworn, Torklar, However, ingredients, adventured, correctly, remember, returned |
| event\_say · 11 | e.message:findi("cask") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Taldrik_Stumpystout.lua#L12) Kithicor, Brells, Blessed, Stout, Rat, Initiate, ingredients, sandwich, summoned, yourself, combine · request, directions, gratitude • SummonItem Holy Cask #17070 |
| event\_trade · 19 | Freeport Stout #13943 + Dwarven Ale #13036 + Elven Wine #13035 + Note To Taldrik #2429 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Taldrik_Stumpystout.lua#L20) Bronlor's, Yep, Arg, drinker, chosen, recipe, brews, thing · question • AddEXP 100 |
| event\_trade · 23 | Keg of Brells Blessed Stout #2440 + Rat Sandwich #13474 + Initiate Symbol of Brell Serilis #1430 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Taldrik_Stumpystout.lua#L24) Priest, Brell, Serillis, Initiate, Symbol, blessed, crafted, earned, enable, drink · request, gratitude • SummonItem Disciple Symbol of Brell Serilis #1431 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06750

**Terrorantula** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southro/Terrorantula.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_terrorantuling · 35069, 15, 0, xloc + 5, yloc, zloc, myheading |
| event\_death\_complete · - | — | spawn2 a\_terrorantuling · 35069, 15, 0, xloc - 5, yloc, zloc, myheading |
| event\_death\_complete · - | — | spawn2 a\_terrorantuling · 35069, 15, 0, xloc, yloc + 5, zloc, myheading |
| event\_death\_complete · - | — | spawn2 a\_terrorantuling · 35069, 15, 0, xloc, yloc - 5, zloc, myheading |

