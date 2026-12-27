# Dagnor's Cauldron · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a cauldron rat](#i00747) · [an aqua goblin mariner](#i00762) · [an undertow skeleton](#i00748) · [aqua goblin mariner](#i00749) · [aqua goblin shaman](#i00750) · [Bilge Farfathom](#i00743) · [Captain Klunga](#i00744) · [Conium Darkblade](#i00751) · [Elmion Hendrys](#i00752) · [Ghilanbiddle Nylwadil](#i00753) · [Grimpl Rustedcog](#i00754) · [Henai Silentwalker](#i00755) · [Jinalis Andir](#i00756) · [Llara](#i00745) · [Nyrien Lyrdarniel](#i00757) · [Praklion of the Cauldron](#i00758) · [Sigan Ilbirkun](#i00759) · [Symperbell Moor](#i00760) · [The Fabled Bilge Farfathom](#i00746) · [Treanik Ireblade](#i00761)

## I00747

**a cauldron rat** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523a_cauldron_rat.lua)

Empty file. No dialogue inferred.

## I00762

**an aqua goblin mariner** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/an_aqua_goblin_mariner.lua)

Empty file. No dialogue inferred.

## I00748

**an undertow skeleton** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523an_undertow_skeleton.lua)

NPC candidates 70023, 70029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 5 | math.random(100) \<= 90 | spawn2 an\_aqua\_goblin\_mariner · 70060, 6, 0, -974.5, 436.4, -343.8, 58 |
| event\_death\_complete · 7 | otherwise | spawn2 #Bilge\_Farfathom · 70059, 4, 0, -1123.30, -1194.57, -98.32, 244 |

## I00749

**aqua goblin mariner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523aqua_goblin_mariner.lua)

NPC candidates 70004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 7 | mdied ~= 1 | spawn2 an\_aqua\_goblin\_mariner · 70060, 5, 0, -296.37, -122.31, -349.32, 244 |

## I00750

**aqua goblin shaman** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523aqua_goblin_shaman.lua)

Empty file. No dialogue inferred.

## I00743

**Bilge Farfathom** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523Bilge_Farfathom.lua)

NPC candidates 70059

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 6 | random\_result \< 25 | spawn2 an\_aqua\_goblin\_mariner · 70060, 5, 0, -296.37, -122.31, -349.32, 244 |
| event\_death\_complete · 8 | random\_result \< 50 | spawn2 #an\_undertow\_skeleton · 70062, 6, 0, -974.5, 436.4, -343.8, 58 |
| event\_death\_complete · 10 | random\_result \< 75 | spawn2 #aqua\_goblin\_shaman · 70061, 7, 0, -848.3, -184.8, 216.3, 74.6 |
| event\_death\_complete · 12 | otherwise | spawn2 #a\_cauldron\_rat · 70063, 8, 0, 612.6, 625.2, 209.0, 351.2 |

## I00744

**Captain Klunga** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523Captain_Klunga.lua)

NPC candidates 70072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | SetAppearance 1 |
| event\_trade · 11 | Abandoned Orc Shovel #12278 | SetAppearance 0 • set\_proximity -405.87, -385.87, 797.04, 817.04, 61.78, 81.78 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00751

**Conium Darkblade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Conium_Darkblade.lua)

NPC candidates 70002

**Inputs** · hail / wasp poison / who once owned it / top of the world

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Conium_Darkblade.lua#L6) \[Wasp Poison\] · Cinium, Darkblade, Often, Wasp, Poison, Less, Aqua, Gobs, treasure, shadows, leader, guild, rogue · directions, question |
| event\_say · 7 | e.message:findi("wasp poison") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Conium_Darkblade.lua#L8) Giant, Wasp, Venom, Sacs, 30, Gold, interest, precious, provide, supreme, insect · trade, question |
| event\_say · 9 | e.message:findi("who once owned it") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Conium_Darkblade.lua#L10) Top, World, separated, nameless, printed, remains, battle · trade |
| event\_say · 11 | e.message:findi("top of the world") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Conium_Darkblade.lua#L12) High, Top, World, adventuring, specializes, additions, community, imported · directions |
| event\_trade · 19 | Giant Wasp Venom Sac #13260 + Giant Wasp Venom Sac #13260 + Giant Wasp Venom Sac #13260 + gold 30 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Conium_Darkblade.lua#L20) didn't • SummonItem Giant Wasp Venom #14024 • AddEXP 100 |
| event\_trade · 24 | Sealed Note #18955 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Conium_Darkblade.lua#L25) \[one who once owned it\] · Lon, Unfortunately, allegiance, dungeon, skilled, middle, temple · request, conflict • SummonItem Never Stop Chopping #12366 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00752

**Elmion Hendrys** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Elmion_Hendrys.lua)

NPC candidates 70005

**Inputs** · hail / wounded by the beast / faldor hendrys

Source text matches [T00445](../../zones/cauldron/t-cauldron.md#t00445). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00753

**Ghilanbiddle Nylwadil** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Ghilanbiddle_Nylwadil.lua)

NPC candidates 70007

**Inputs** · hail / chalice of conquest / lost soul / raise klunga

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7>8 | fac \< 7 → e.message:findi("hail") → random\_result \<= 50 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Ghilanbiddle_Nylwadil.lua#L9) welcome, rest · greeting • signal Ghilanbiddle\_Nylwadil · 70007, 5 |
| event\_say · 6>7>11 | fac \< 7 → e.message:findi("hail") → otherwise | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Ghilanbiddle_Nylwadil.lua#L12) Trying, Expecting, Bah, business, battles, fight, keep, safe · question |
| event\_say · 6>14 | fac \< 7 → e.message:findi("chalice of conquest") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Ghilanbiddle_Nylwadil.lua#L15) \[lost soul\] · Looking, chalice, weather, ground, can't, taste · question |
| event\_say · 6>16 | fac \< 7 → e.message:findi("lost soul") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Ghilanbiddle_Nylwadil.lua#L17) \[raise Klunga\] · Captain, Klunga, Unfortunately, Norrath, somewhere, territory, chalice, buried, happen |
| event\_say · 6>18 | fac \< 7 → e.message:findi("raise klunga") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Ghilanbiddle_Nylwadil.lua#L19) Captain, Klunga, 100, Hehe, important, gnome's, portion, living, blood · trade, conflict, question |
| event\_say · 21 | otherwise | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Ghilanbiddle_Nylwadil.lua#L22) Eldritch, Collective, displaced, member, leave, speak, best · directions, standing |
| event\_trade · 29 | Klunga's Bracelet #12280 + Bloodstained Note #18946 + gold 100 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Ghilanbiddle_Nylwadil.lua#L30) Biggily, Raise, Bamm, Okay, somewhere, mention, didn't, shovel, stinky · request, directions, question • Faction Eldritch Collective #245 5 • Faction Dark Reflection #238 -1 • Faction The Dead #239 -1 • Faction Gem Choppers #255 1 • Faction King Ak\`Anon #333 1 • AddEXP 18000 • spawn2 #Captain Klunga · 70072, 0, 0, -2133.49, -727.05, 154.86, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Ghilanbiddle_Nylwadil.lua#L44) goblins, chance, stands, within, alive |
| event\_signal · - | — | signal Elmion\_Hendrys · 70005, 5 |

## I00754

**Grimpl Rustedcog** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Grimpl_Rustedcog.lua)

Empty file. No dialogue inferred.

## I00755

**Henai Silentwalker** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Henai_Silentwalker.lua)

Empty file. No dialogue inferred.

## I00756

**Jinalis Andir** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Jinalis_Andir.lua)

NPC candidates 70028

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Jinalis_Andir.lua#L4) Jinalis, Elements, Element, Water, Air, Earth, Fire, Prime, Magi'kot, Staff, Elemental, Mastery, Kedge, Tears · request, conflict · variable |
| event\_trade · 11 | Staff of Elemental Mastery: Water #11569 + Tears of Erollisi #28040 + Rain of Karana #28041 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Jinalis_Andir.lua#L12) Element, manipulate, surrounds, control, needed, guard · request • SummonItem Element of Water #28006 • AddEXP 3000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00745

**Llara** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523Llara.lua)

NPC candidates 70043

**Inputs** · kanthuk / amstaf / unusual / learn / see / ruathey

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | qglobals\["Llara"\] ~= nil → e.message:findi("kanthuk") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523Llara.lua#L9) \[Amstaf\] · Amstaf · directions |
| event\_say · 7>10 | qglobals\["Llara"\] ~= nil → e.message:findi("amstaf") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523Llara.lua#L11) \[unusual\] · Amstaf, Ever, together, unusual, always, child, known |
| event\_say · 7>12 | qglobals\["Llara"\] ~= nil → e.message:findi("unusual") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523Llara.lua#L13) \[learned\] · Amstaf, encounter, wandering, dismiss, growing, learned |
| event\_say · 7>14 | qglobals\["Llara"\] ~= nil → e.message:findi("learn") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523Llara.lua#L15) \[seen\] · Amstaf, Its, Amstaf's, snowstorm, remember, younger, dreamt, friend |
| event\_say · 7>16 | qglobals\["Llara"\] ~= nil → e.message:findi("see") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523Llara.lua#L17) \[Ruathey\] · Amstaf, Walnan, Orb, Magi, Ruathey, desperation, understand, situation, anything, rambling · directions |
| event\_say · 7>18 | qglobals\["Llara"\] ~= nil → e.message:findi("ruathey") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523Llara.lua#L19) Ruathey, Though, Amstaf, people's, ability, believe, finding, recover · request, directions • SummonItem Note to Ruathey #2417 • delete\_global "Llara" |
| event\_trade · 29 | Pendant #2414 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523Llara.lua#L30) Amstaf, belongs · question • AddEXP 500 • set\_global "Llara", "ghoul", 0, "D30" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00757

**Nyrien Lyrdarniel** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Nyrien_Lyrdarniel.lua)

NPC candidates 70006

**Inputs** · hail / healed

Source text matches [T00448](../../zones/cauldron/t-cauldron.md#t00448). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I00758

**Praklion of the Cauldron** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Praklion_of_the_Cauldron.lua)

NPC candidates 70000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 70 |
| event\_hp · 10 | e.hp\_event == 70 | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Praklion_of_the_Cauldron.lua#L11) location, attempt, defend, itself, secure • set\_next\_hp\_event 30 • set\_timer "activate", 6 \* 1000 • MoveTo -1475, 372, -336, 130, true |
| event\_hp · 19 | e.hp\_event == 30 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Praklion_of_the_Cauldron.lua#L20) location, attempt, defend, itself, secure • set\_timer "activate", 6 \* 1000 • MoveTo -437, 279, -337, 130, true • AddItem ? #60200 · 1 |
| event\_timer · - | — | stop\_timer "activate" |

## I00759

**Sigan Ilbirkun** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Sigan_Ilbirkun.lua)

NPC candidates 70008

**Inputs** · hail / escort

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | fac \< 7 → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Sigan_Ilbirkun.lua#L6) welcome, rest · greeting • signal Ghilanbiddle\_Nylwadil · 70007, 5 |
| event\_say · 4>8 | fac \< 7 → e.message:findi("escort") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Sigan_Ilbirkun.lua#L9) Follow, closely • move\_to -141.75, 1201.45, 141.42, 0 |
| event\_say · 12 | otherwise | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Sigan_Ilbirkun.lua#L13) Stormguard, shifty, ally, eyes |

## I00760

**Symperbell Moor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Symperbell_Moor.lua)

Empty file. No dialogue inferred.

## I00746

**The Fabled Bilge Farfathom** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/%2523The_Fabled_Bilge_Farfathom.lua)

Empty file. No dialogue inferred.

## I00761

**Treanik Ireblade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Treanik_Ireblade.lua)

NPC candidates 70032

**Inputs** · beast fights / strategy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7>8 | player.Class == Class.BERSERKER or player.GM → player.Level \>= 45 → e.message:findi("beast fights") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Treanik_Ireblade.lua#L9) \[sense of strategy\] · Praklion, Cauldron, Course, Dat, traveling, strategy, ability, decided, sometin · hunt |
| event\_say · 6>7>10 | player.Class == Class.BERSERKER or player.GM → player.Level \>= 45 → e.message:findi("strategy") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Treanik_Ireblade.lua#L11) Plus, abilities, creature, stragegy, usually, killed · request, hunt, question |
| event\_say · 6>14 | player.Class == Class.BERSERKER or player.GM → otherwise | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Treanik_Ireblade.lua#L15) youngling, nothing |
| event\_say · 17 | otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Treanik_Ireblade.lua#L18) berserker, talk · standing |
| event\_trade · 25 | ? #60199 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Treanik_Ireblade.lua#L26) \[beast fights\] · Pesky, Treanik, Dere, Don't, creature, average, goblins, smarter, younger · variable |
| event\_trade · 27 | ? #60200 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cauldron/Treanik_Ireblade.lua#L28) feathers, fluffing, pleased, rekoned, trinket · variable • SummonItem ? #60201 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_spawn · - | — | set\_timer "timecheck", 30 \* 1000 |
| event\_timer · 42>48 | zone\_time\["zone\_hour"\] \<= 13 or zone\_time\["zone\_hour"\] \>= 23 → otherwise | spawn\_condition "cauldron", 0, 1, 1 |
| event\_timer · 53 | otherwise | spawn\_condition "cauldron", 0, 1, 0 |

