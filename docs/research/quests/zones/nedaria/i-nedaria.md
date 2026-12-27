# nedaria · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a blacksmith](#i04027) · [a blacksmith](#i04055) · [a boatswain](#i04056) · [a busy boatman](#i04057) · [a carpenter](#i04058) · [A Corrupted Koalindl](#i04022) · [a craftsman](#i04059) · [a focused shipwright](#i04060) · [a foreman](#i04061) · [a navigator](#i04062) · [a shipwright](#i04063) · [a Wayfarers Brotherhood guard](#i04050) · [a Wayfarers Brotherhood officer](#i04051) · [a Wayfarers Brotherhood scout](#i04052) · [a Wayfarers Brotherhood supplier](#i04053) · [a Wayfarers Brotherhood tracker](#i04054) · [Berundd Oreweaver](#i04028) · [Cartographer Tweister](#i04029) · [Carwa Ironbrace](#i04030) · [Duram Firechaser](#i04023) · [Eldros Danmor](#i04024) · [Givvel Ruppug](#i04031) · [Greba Oreweaver](#i04032) · [Hemae Twinebraid](#i04033) · [Historian Finrazel](#i04034) · [Ieandra Pael](#i04035) · [Iggill Jubtob](#i04036) · [Ippledop Cogsmith](#i04037) · [Korezna Orecleaver](#i04038) · [Lirprin, Head of Affairs](#i04039) · [Magus Wenla](#i04040) · [Maixx Yzi](#i04041) · [Oppella Nuanyal](#i04042) · [player](#i04064) · [Priestess Rakhu](#i04025) · [Redis Linrok the Suffering](#i04026) · [Ruanni Annue](#i04043) · [Smith Dandi](#i04044) · [Targen Stonefall](#i04045) · [Tavon Vastsea](#i04046) · [Vdrae Qix-Tki](#i04047) · [Wridarr Ironbrace](#i04048) · [Yizfriz Tockmaker](#i04049)

## I04027

**a blacksmith** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/182047.lua)

NPC candidates 182047

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/182047.lua#L5) deadline, little, tight |

## I04055

**a blacksmith** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_blacksmith.lua)

NPC candidates 182046, 182047

**Inputs** · hail \| warrior\_epic \| 2

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") and qglobals\["warrior\_epic"\] ~= nil and qglobals\["warrior\_epic"\] \>= "2" and player:HasItem(60301) | spawn2 Korezna\_Orecleaver · 182149, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_say · 8 | otherwise | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_blacksmith.lua#L9) Blazing, Whew |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04056

**a boatswain** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_boatswain.lua)

NPC candidates 182055, 182056

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_boatswain.lua#L3) Gotta, Queen, Thorns, maintenance, finished, keeps, nods |

## I04057

**a busy boatman** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_busy_boatman.lua)

NPC candidates 182031

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_busy_boatman.lua#L3) Warms, across, heart, salty, made, seas |

## I04058

**a carpenter** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_carpenter.lua)

NPC candidates 182052

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_carpenter.lua#L3) Nedaria's, Landing, replacement, pummeling, supplies, remain, rough |

## I04022

**A Corrupted Koalindl** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523A_Corrupted_Koalindl.lua)

NPC candidates 69141, 93306, 224432, 182150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800 \* 1000 |
| event\_combat · 6 | e.joined | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523A_Corrupted_Koalindl.lua#L7) frenzy, toward, blood, swims · conflict |
| event\_timer · 12 | e.timer=="depop" | depop |

## I04059

**a craftsman** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_craftsman.lua)

NPC candidates 182051

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_craftsman.lua#L3) Abysmal, Sea, Taelosia, together, between, created, managed, someday · directions |

## I04060

**a focused shipwright** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_focused_shipwright.lua)

NPC candidates 182029

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_focused_shipwright.lua#L3) breath, taking, salty, deep, nods |

## I04061

**a foreman** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_foreman.lua)

NPC candidates 182049

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_foreman.lua#L3) Taelosia, instructed, finished, always, moving, scarce |

## I04062

**a navigator** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_navigator.lua)

NPC candidates 182016

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_navigator.lua#L3) Abysmal, Sea, enterprising, outrageous, fishermen, believed, hardly · greeting · variable |

## I04063

**a shipwright** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_shipwright.lua)

NPC candidates 182028, 182042, 182045

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_shipwright.lua#L3) Queen, Thorns, extensive, riggings, details, easy |

## I04050

**a Wayfarers Brotherhood guard** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_guard.lua)

NPC candidates 182018

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_guard.lua#L3) You'd, Terrible, business, across, you've, along, stuff |

## I04051

**a Wayfarers Brotherhood officer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_officer.lua)

NPC candidates 182017

**Inputs** · hail \| ranger\_epic \| 5

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") and qglobals\["ranger\_epic"\] == "5" | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_officer.lua#L5) Muramite, adventurers, information, appreciate, particular, elemental · directions, gratitude, greeting • set\_global "ranger\_epic", "6", 5, "F" |
| event\_say · 7 | otherwise | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_officer.lua#L8) Queen, Thorns, attention, planning, arrives, heading, stands · greeting, question · variable |
| event\_trade · 15 | qglobals\["ranger\_epic"\] == "6" and ? #62629 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_officer.lua#L16) discovering, unfortunate, unpleasant, families, efforts · gratitude • [L18 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_officer.lua#L18) Heartwood, Blade, Siflu, Muramite, Earthcaller, Swiftwind, Earth, Air, Fire, Water, Without, container, destroyed, difficult · hunt, directions • set\_global "ranger\_epic", "7", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04052

**a Wayfarers Brotherhood scout** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_scout.lua)

NPC candidates 182022, 182023

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_scout.lua#L3) interest, eyes, mild, nods |

## I04053

**a Wayfarers Brotherhood supplier** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_supplier.lua)

NPC candidates 182019

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_supplier.lua#L3) Abysmal, Sea, There's, continue, everyone, supplies, gather, needed · request |

## I04054

**a Wayfarers Brotherhood tracker** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_tracker.lua)

NPC candidates 182024

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/a_Wayfarers_Brotherhood_tracker.lua#L3) Queen, Thorns, Taelosia, Antonica, creatures, traveling, between, careful, enslave · directions, warning |

## I04028

**Berundd Oreweaver** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Berundd_Oreweaver.lua)

NPC candidates 182066

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Berundd_Oreweaver.lua#L3) Aye, That's, brotherhood, replacement, anything, working, metal · variable |

## I04029

**Cartographer Tweister** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Cartographer_Tweister.lua)

NPC candidates 182145

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Cartographer_Tweister.lua#L6) Hand, navigated, already, mapped, sort · greeting, question |
| event\_trade · 13 | qglobals\["cleric\_epic"\] ~= nil and qglobals\["cleric\_epic"\] \>= "3" and ? #56015 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Cartographer_Tweister.lua#L14) South, Western, Lesser, Faydark, triangulating, coordinates, location, compass, begins · directions • set\_global "cleric\_epic", "4", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04030

**Carwa Ironbrace** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Carwa_Ironbrace.lua)

NPC candidates 182039

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Carwa_Ironbrace.lua#L3) Greba, Berundd, Wridarr, Nothing, waterfront, pleasure, supplies, sending, agreed |

## I04023

**Duram Firechaser** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Duram_Firechaser.lua)

NPC candidates 182148

**Inputs** · hail / quest of truth / deep trouble

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:HasItem(69956) → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Duram_Firechaser.lua#L6) \[quest of truth\] · happen, knight, quest, truth · greeting, question · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Duram_Firechaser.lua#L6) quest, truth |
| event\_say · 4>7 | player:HasItem(69956) → e.message:findi("quest of truth") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Duram_Firechaser.lua#L8) \[deep trouble\] · Pashia, Wayfarer, getting, herself, however, trouble, anyone · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Duram_Firechaser.lua#L8) trouble, deep |
| event\_say · 4>9 | player:HasItem(69956) → e.message:findi("deep trouble") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Duram_Firechaser.lua#L10) \[Duram wants you to come home\] · Reports, Wayfarer, Discord, Pashia, Duram, frustrating, dangerous, feelings, reckless, wandered · directions, gratitude, warning |
| event\_trade · 17>18 | player:HasItem(69956) → ? #69973 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Duram_Firechaser.lua#L19) Keelee, appreciation, chivalrous, brooch, knight, saved · request, gratitude, question • SummonItem ? #69955 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04024

**Eldros Danmor** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Eldros_Danmor.lua)

NPC candidates 182138

**Inputs** · Hail / Taelosian / temple / visiting

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L4 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Eldros_Danmor.lua#L4) Forgotten, Halls |
| event\_say · 12 | e.message:findi("Hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Eldros_Danmor.lua#L13) \[Taelosian\] · Taelosians, Norrathian, Taelosian, ambassador, intentions, appointed, bountiful, undertake · directions, standing · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Eldros_Danmor.lua#L13) Taelosian |
| event\_say · 14 | e.message:findi("Taelosian") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Eldros_Danmor.lua#L15) \[temple\] · Nideno, Eliagy, Undari, Taelosia, community, mountains, transport, brought, others · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Eldros_Danmor.lua#L15) temple |
| event\_say · 16 | e.message:findi("temple") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Eldros_Danmor.lua#L17) \[interested in visiting\] · Nideno, Forgotten, Halls, Harindi, Taelosian, Muramites, interested, unscathed, blessing, geomancy, interest · request, directions · variable • [L17 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Eldros_Danmor.lua#L17) interested, visiting |
| event\_say · 18 | e.message:findi("visiting") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Eldros_Danmor.lua#L19) Nideno, Forgotten, Halls, enlightening, structures, surrounded, blessing, journey · directions |

## I04031

**Givvel Ruppug** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Givvel_Ruppug.lua)

NPC candidates 182065

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Givvel_Ruppug.lua#L3) halflling, halfling, anyone, moving, strong · question |

## I04032

**Greba Oreweaver** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Greba_Oreweaver.lua)

NPC candidates 182040

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Greba_Oreweaver.lua#L3) Aye, Berundd, husband, keeps, down, mind, work |

## I04033

**Hemae Twinebraid** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Hemae_Twinebraid.lua)

NPC candidates 182064

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Hemae_Twinebraid.lua#L3) Norrath, accomplished, dark-hearted, shipwrights, carpenters, reputation |

## I04034

**Historian Finrazel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Historian_Finrazel.lua)

NPC candidates 182143

**Inputs** · plan to find \| druid\_epic \| 10

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("plan to find") and qglobals\["druid\_epic"\] == "10" | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Historian_Finrazel.lua#L5) Rescuing, Norrath, exactly, greater, holding, magical, potions • SummonItem ? #62884 |
| event\_say · 7 | otherwise | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Historian_Finrazel.lua#L8) friend, hope · greeting |
| event\_trade · 14 | ? #62868 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Historian_Finrazel.lua#L15) \[plan to find\] · Yuisaha, Taelosians, Muramites, Talosia, Plane, Discord, manifested, historian, shattered, captured, greatest · directions, question · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Historian_Finrazel.lua#L15) plan · directions • set\_global "druid\_epic", "10", 5, "F" |
| event\_trade · 18 | ? #62885 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Historian_Finrazel.lua#L19) Muramite, particularly, knowledge, examines, exceeded, grateful · directions • set\_global "druid\_epic", "11", 5, "F" • SummonItem ? #62885 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04035

**Ieandra Pael** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Ieandra_Pael.lua)

Empty file. No dialogue inferred.

## I04036

**Iggill Jubtob** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Iggill_Jubtob.lua)

Empty file. No dialogue inferred.

## I04037

**Ippledop Cogsmith** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Ippledop_Cogsmith.lua)

NPC candidates 182062

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Ippledop_Cogsmith.lua#L3) Cogs, Morden, There's, clockworks, working, friend, gears, needs |

## I04038

**Korezna Orecleaver** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Korezna_Orecleaver.lua)

NPC candidates 182149

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Korezna_Orecleaver.lua#L5) Ugh, anything, cooled, gotten, really, can't · question |
| event\_trade · 11 | Water Flask #13006 + Water Flask #13006 + Water Flask #13006 + Water Flask #13006 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Korezna_Orecleaver.lua#L12) helps, water • set\_global "warrior\_epic\_korezna", "1", 5, "F" |
| event\_trade · 15 | qglobals\["warrior\_epic\_korezna"\] == "1" and Water Flask #13006 + Water Flask #13006 + Water Flask #13006 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Korezna_Orecleaver.lua#L16) Phew, helping, realize, working, anyway, thanks · gratitude, question • set\_global "warrior\_epic\_korezna", "2", 5, "F" |
| event\_trade · 19 | qglobals\["warrior\_epic\_korezna"\] == "2" and ? #60301 + ? #60302 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Korezna_Orecleaver.lua#L20) Ooh, Don't, Seems, Alrighty, interesting, anything, already, friend, minute · request, question • [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Korezna_Orecleaver.lua#L22) Nice, stopping, looking, results, whoever, thanks · gratitude • delete\_global "warrior\_epic\_korezna" • SummonItem ? #60303 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04039

**Lirprin, Head of Affairs** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua)

NPC candidates 182141

**Inputs** · hail \| Fatestealer \| 1 \| Fatestealer\_bard / favor / hail / Lairyn / Wren / Longarm / Durgin / foolish / Keetra / bronze breastplate / know

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L3) Miragul's, Menagerie, Frozen, Nightmare |
| event\_say · 12 | qglobals\["Fatestealer"\] == "1" and qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L13) \[favor\] · Word, Dandi, Teir, organization, specifically, surrounding, directions, acquiesce · question · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L13) favor |
| event\_say · 14 | e.message:findi("favor") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L15) Let's, Stanos, repaying, straight, suggest, change, matter · variable |
| event\_say · 16>17 | player:HasItem(52347) → e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L18) Stanos, Dragorn, Wayfarer's, Bah, Realms, Discord, Haven't, embarrassed, information, disturbing, deserter', scoundrel · directions • [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L19) \[bronze breastplate  /  Lairyn Debeian  /  Wren Simsy  /  Longarm Larithim  /  Durgin Skell  /  Keetra the Lost  /  know who is guilty\] · Lairyn, Debeian, Wren, Simsy, Longarm, Larithim, Durgin, Skell, Keetra, Lost, breastplate, bronze, either, guilty · variable • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L19) breastplate, bronze • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L19) Lairyn, Debeian • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L19) Wren, Simsy • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L19) Longarm, Larithim • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L19) Durgin, Skell • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L19) Keetra, Lost • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L19) guilty • set\_global "Fatestealer", "3", 5, "F" |
| event\_say · 16>21 | player:HasItem(52347) → e.message:findi("Lairyn") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L22) Lairyn, Debeian, Nedaria's, Something, Don't, Fyredragn, Nedaria, Lirprin, corresponding, appearance, desperate, behavior, familiar · directions, conflict, question |
| event\_say · 16>23 | player:HasItem(52347) → e.message:findi("Wren") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L24) Wren, Mistress, Brotherhood, Wayfarer, Lirprin, impressionable, disappearance, begrudgingly, disappeared, opportunity · directions, standing |
| event\_say · 16>25 | player:HasItem(52347) → e.message:findi("Longarm") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L26) Bah, Kuaa, Larithim, Someone, Norrath, Starting, Dragorn, Larithim's, Lirprin, fainthearted, environment, three-foot, dangerous, desertion · directions, conflict |
| event\_say · 16>27 | player:HasItem(52347) → e.message:findi("Durgin") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L28) \[some foolish expedition\] · Sharalla, However, Durgin, Skell, Wayfarer's, Last, Norrath, There's, Lirprin, charismatic, appearance, dedication, expedition, beastlord · directions, trade, standing |
| event\_say · 16>29 | player:HasItem(52347) → e.message:findi("foolish") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L30) Everfrost, They're, credibility, nightmarish, underground, mentioning, creatures · request |
| event\_say · 16>32 | player:HasItem(52347) → e.message:findi("Keetra") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L33) Keetra, Lost, Having, Lirprin, disorientation, absent-minded, discovered, ignorance, couldn't · directions, warning, question |
| event\_say · 16>34 | player:HasItem(52347) → e.message:findi("bronze breastplate") | [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L35) That's, breastplate, speech', wearing, bronze, figure · variable |
| event\_say · 16>36>37 | player:HasItem(52347) → e.message:findi("know") → qglobals\["Fatestealer\_lairyn"\] | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L38) placeholder |
| event\_say · 16>36>39 | player:HasItem(52347) → e.message:findi("know") → otherwise | [L40 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L40) \[Lairyn Debeian  /  Wren Simsy  /  Longarm Larithim  /  Durgin Skell  /  Keetra the Lost\] · There's, Lairyn, Debeian, Wren, Simsy, Longarm, Larithim, Durgin, Skell, Keetra, Lost, impatiently, research, looking · variable • [L40 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L40) Lairyn, Debeian • [L40 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L40) Wren, Simsy • [L40 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L40) Longarm, Larithim • [L40 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L40) Durgin, Skell • [L40 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L40) Keetra, Lost |
| event\_trade · 50 | qglobals\["Fatestealer\_bard"\] == "1" and qglobals\["Fatestealer\_page"\] == "1" and qglobals\["Fatestealer\_forge"\] == "1" and ? #52337 | [L51 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L51) Dandi, Best, Unfortunately, Velixite, Based, documentation, measurements, description, immediately, recommended · standing • [L55 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L55) 5, ability, gained, points • SummonItem ? #52347 • set\_global "Fatestealer", "2", 5, "F" |
| event\_trade · 58 | qglobals\["Fatestealer"\] == "3" and Globe of Discordant Energy #47100 + ? #52342 + Wren's Fatestealer #21346 + ? #52347 | [L61 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Lirprin%252C_Head_of_Affairs.lua#L61) 10, ability, gained, points • QuestReward ? #52348 · exp 50000 • set\_global "Fatestealer", "4", 5, "F" • delete\_global "Fatestealer\_bard" • delete\_global "Fatestealer\_page" • delete\_global "Fatestealer\_forge" • delete\_global "Fatestealer\_nk" • delete\_global "Fatestealer\_sv" • delete\_global "Fatestealer\_hl" • delete\_global "Fatestealer\_pl" • delete\_global "Fatestealer\_rv" • delete\_global "rogue\_epic\_keetra" • delete\_global "rogue\_epic\_lairyn" • delete\_global "rogue\_epic\_durgin" • delete\_global "rogue\_epic\_larithim" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04040

**Magus Wenla** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Magus_Wenla.lua)

NPC candidates 182117

**Inputs** · hail / butcherblock / everfrost / natimbi / north ro / south ro / commonlands / abysmal sea

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Magus_Wenla.lua#L5) \[Butcherblock Butcherblock  /  Commonlands Commonlands  /  Everfrost Everfrost  /  North Ro North Ro  /  South Ro South Ro  /  Natimbi Natimbi  /  Abysmal Sea Abysmal Sea\] · Butcherblock, Commonlands, Everfrost, North, South, Natimbi, Taelosia, Queen, Thorns, Abysmal, Sea, provide, shores, travel · directions, greeting · variable • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Magus_Wenla.lua#L5) Butcherblock • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Magus_Wenla.lua#L5) Commonlands • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Magus_Wenla.lua#L5) Everfrost • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Magus_Wenla.lua#L5) North · directions • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Magus_Wenla.lua#L5) South · directions • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Magus_Wenla.lua#L5) Natimbi • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Magus_Wenla.lua#L5) Abysmal, Sea |
| event\_say · 6 | e.message:findi("butcherblock") | CastSpell 4179, player.ID, 0, 1 |
| event\_say · 9 | e.message:findi("everfrost") | CastSpell 4180, player.ID, 0, 1 |
| event\_say · 12 | e.message:findi("natimbi") | MovePC 280, -1557, -853, 241, 180 |
| event\_say · 15 | e.message:findi("north ro") | MovePC 34, 914, 2679, -25, 20 |
| event\_say · 19 | e.message:findi("south ro") | MovePC 35, 1033, -1447, -23, 166 |
| event\_say · 23 | e.message:findi("commonlands") | MovePC 22, -140, -1520, 3, 280 |
| event\_say · 27 | e.message:findi("abysmal sea") | MovePC 279, 39, -150, 141, 180 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04041

**Maixx Yzi** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Maixx_Yzi.lua)

Empty file. No dialogue inferred.

## I04042

**Oppella Nuanyal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Oppella_Nuanyal.lua)

Empty file. No dialogue inferred.

## I04064

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_fish\_success · 12>14 | e.item.ID == 69914 → qglobals\["paladin\_epic"\] == "3" | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/player.lua#L15) fish's, notice, large, scale, water • depop\_all 182150 • spawn2 #A\_Corrupted\_Koalindl · 182150, 0, 0, 1781, 1033, 38.6, 400 |

## I04025

**Priestess Rakhu** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Priestess_Rakhu.lua)

NPC candidates 182146

**Inputs** · hail \| ench\_epic \| 9

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") and qglobals\["ench\_epic"\] == "9" | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Priestess_Rakhu.lua#L5) Discord, Cipheron, Reguardless, purification, incantation, unfortunate, murkglider, expecting · request, directions |
| event\_trade · 12 | qglobals\["ench\_epic"\] == "9" and ? #57919 + ? #52951 | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Priestess_Rakhu.lua#L13) Perfect, Channel, consecrated, incantation, channeling, different, encounter · request • SummonItem ? #57920 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04026

**Redis Linrok the Suffering** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Redis_Linrok_the_Suffering.lua)

NPC candidates 182147

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Redis_Linrok_the_Suffering.lua#L2) Catacombs, Dranik |
| event\_say · 12 | qglobals\["paladin\_epic"\] ~= nil and qglobals\["paladin\_epic"\] \>= "6" | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Redis_Linrok_the_Suffering.lua#L13) Auuugh, catacombs, essence · variable • [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Redis_Linrok_the_Suffering.lua#L14) Redis, investigate, disappears, unfamiliar, entrance, occurs • depop\_with\_timer |
| event\_say · 17 | otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/%2523Redis_Linrok_the_Suffering.lua#L18) business, nothing |

## I04043

**Ruanni Annue** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Ruanni_Annue.lua)

Empty file. No dialogue inferred.

## I04044

**Smith Dandi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua)

NPC candidates 182142

**Inputs** · hail \| Fatestealer\_bard \| 1 / hail \| Fatestealer \| 3

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L5) Smith, Dandi, Lirprin, handshake, approval, broadly, fingers, smiling • [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L6) Smith, Dandi, Rondo, Lirprin, Let's, understand, horrible, incident, trained, bless · question |
| event\_say · 4>8 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → qglobals\["Fatestealer\_nk"\] == "1" | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L9) Kaladim, Dwarven, Metallurgy, construction, coerced, sharing, rogues, secret |
| event\_say · 4>10 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → otherwise | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L11) Dwarven, revealing, coerced, rogues, secret |
| event\_say · 4>13 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → qglobals\["Fatestealer\_sv"\] == "1" | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L14) Shar, Vahl, Vah, Shir, Blade, Form, construction, majestic, coerced, sharing, palace |
| event\_say · 4>15 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → otherwise | [L16 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L16) Vah, Shir, revealing, coerced, rogues, secret |
| event\_say · 4>18 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → qglobals\["Fatestealer\_hl"\] == "1" | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L19) Halas, Barbarian, Grip, construction, northern, coerced, sharing, frigid |
| event\_say · 4>20 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → otherwise | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L21) Barbarian, revealing, coerced, rogues, secret |
| event\_say · 4>23 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → qglobals\["Fatestealer\_pl"\] == "1" | [L24 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L24) Paludal, Human, Endless, Poison, construction, caverns, coerced, sharing, rogues |
| event\_say · 4>25 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → otherwise | [L26 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L26) Human, revealing, coerced, rogues, secret |
| event\_say · 4>28 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → qglobals\["Fatestealer\_rv"\] == "1" | [L29 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L29) Rivervale, Halfling, Perfect, Balance, construction, coerced, sharing, rogues, secret |
| event\_say · 4>30 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → otherwise | [L31 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L31) Halfling, revealing, coerced, rogues, secret |
| event\_say · 4>33 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → qglobals\["Fatestealer\_forge"\] == "1" | [L34 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L34) Smith, Dandi's, Solusek's, Embers, furnace, fueled • delete\_global "Fatestealer\_culth" |
| event\_say · 4>36 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → otherwise | [L37 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L37) Smith, Dandi's, blade, craft, forge • set\_global "Fatestealer\_culth", "1", 5, "F" |
| event\_say · 4>40 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → qglobals\["Fatestealer\_page"\] == "1" | [L41 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L41) Wresting, Lanys, Vyl, Teir, Dark, Enchantments, construction, information, obtained, secret, blade |
| event\_say · 4>42 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → otherwise | [L43 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L43) Teir, construction, secret, blade, lack |
| event\_say · 4>46 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → qglobals\["Fatestealer\_nk"\] == "1" and qglobals\["Fatestealer\_sv"\] == "1" and qglobals\["Fatestealer\_hl"\] == "1" and qglobals\["Fatestealer\_pl"\] == "1" and qglobals\["Fatestealer\_rv"\] == "1" and qglobals\["Fatestealer\_forge"\] == "1" and qglobals\["Fatestealer\_page"\] == "1" | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L48) Seems, Lirprin, instructions, soulstone, provided, started, you've |
| event\_say · 4>49 | qglobals\["Fatestealer\_bard"\] == "1" and e.message:findi("hail") → otherwise | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L50) Hmm, missing, things, keep · variable |
| event\_say · 53 | qglobals\["Fatestealer"\] == "3" and e.message:findi("hail") | [L54 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L54) Smith, Dandi, Fantastic, Wayfarers, Lirprin, Let's, personally, clearing, improved, innocent, services |
| event\_say · 53>55 | qglobals\["Fatestealer"\] == "3" and e.message:findi("hail") → player:HasItem(47100) | [L56 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L56) Mata, Muram, discordant, recovered, deadly, energy, source |
| event\_say · 53>57 | qglobals\["Fatestealer"\] == "3" and e.message:findi("hail") → otherwise | [L58 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L58) Smith, Dandi, Wren's, enchantments, discordant, duplicate, energy, source |
| event\_say · 53>60 | qglobals\["Fatestealer"\] == "3" and e.message:findi("hail") → player:HasItem(52342) | [L61 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L61) Iceclad, Velixite, recovered, freezing, depths, alloy, lump |
| event\_say · 53>62 | qglobals\["Fatestealer"\] == "3" and e.message:findi("hail") → otherwise | [L63 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L63) Smith, Dandi, special, unable, alloy, blade, craft |
| event\_say · 53>65 | qglobals\["Fatestealer"\] == "3" and e.message:findi("hail") → player:HasItem(21346) | [L66 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L66) Wren, Simsy, discordant, recovered, courses, energy, blade |
| event\_say · 53>67 | qglobals\["Fatestealer"\] == "3" and e.message:findi("hail") → otherwise | [L68 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L68) Smith, Dandi, discordant, requires, touched, energy, blade |
| event\_say · 53>70 | qglobals\["Fatestealer"\] == "3" and e.message:findi("hail") → player:HasItem(47100) and player:HasItem(52342) and player:HasItem(21346) | [L71 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L71) Seems, Velixite, Show, Lirprin, discordant, reference, crafted, example, someone |
| event\_trade · 80 | qglobals\["Fatestealer\_bard"\] == "1" and ? #52346 | [L81 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L81) Gods, Solusek, Immediately, Yep, cheerfully, incredible, positively, smoldering, amazement · question • [L83 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Smith_Dandi.lua#L83) Smith, Dandi's, Solusek's, Embers, furnace, fueled • set\_global "Fatestealer\_forge", "1", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04045

**Targen Stonefall** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua)

NPC candidates 182151

**Inputs** · hail / interesting stones / native stones / bloodfields \| ranger\_epic15\_pre \| 2 / odus \| ranger\_epic15\_pre \| 2 / impurities \| ranger\_epic15\_pre \| 5

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | player:Class() ~= "Ranger" | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L5) business, nothing |
| event\_say · 6>8>9 | otherwise → qglobals\["ranger\_epic15\_pre"\] == nil → e.message:findi('hail') | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L10) \[interesting stones\] · interesting, certainly, decided, discord, travels · directions, greeting · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L10) interesting, stones |
| event\_say · 6>8>12 | otherwise → qglobals\["ranger\_epic15\_pre"\] == nil → e.message:findi('interesting stones') | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L13) \[native stones\] · augmentation, formation, geologist, inherent, calling · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L13) native, stones |
| event\_say · 6>8>15 | otherwise → qglobals\["ranger\_epic15\_pre"\] == nil → e.message:findi('native stones') | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L16) Best, interesting, anything, friend, really, found · directions • set\_global "ranger\_epic15\_pre", "1", 5, "F" |
| event\_say · 6>20 | otherwise → qglobals\["ranger\_epic15\_pre"\] == "2" and e.message:findi('bloodfields') | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L21) \[Odus\] · Targen, Maybe, Gather, Odus, investigation, someplace, emulsion, blasted, brought · request, directions, question · variable • [L21 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L21) Odus • SummonItem ? #62639 • SummonItem ? #62640 |
| event\_say · 6>26 | otherwise → qglobals\["ranger\_epic15\_pre"\] == "2" and e.message:findi('odus') | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L27) obvious, little, pretty, stone, it's • set\_global "ranger\_epic15\_pre", "3", 5, "F" |
| event\_say · 6>30 | otherwise → qglobals\["ranger\_epic15\_pre"\] == "5" and e.message:findi('impurities') | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L31) Taelosia, impurities, material, ancient, infused, portion · directions • SummonItem ? #62603 • set\_global "ranger\_epic15\_pre", "6", 5, "F" |
| event\_trade · 42 | qglobals\["ranger\_epic15\_pre"\] == "1" and ? #62601 | [L43 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L43) thoroughly, carefully, liquid, cloth, looks • [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L44) Norrath, anything, probably, suppose, better, didn't · request, directions, question • SummonItem ? #62602 • set\_global "ranger\_epic15\_pre", "2", 5, "F" |
| event\_trade · 50 | qglobals\["ranger\_epic15\_pre"\] == "4" and ? #62641 | [L51 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L51) Targen, Stonefall, appears, stones, cloth, peers, prism • [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L52) \[impurities\] · Plane, Discord, Norrath, Taelosians, Taelosia, amalgamation, disruption, impurities, properties, understand · variable • [L52 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Targen_Stonefall.lua#L52) impurities • set\_global "ranger\_epic15\_pre", "5", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04046

**Tavon Vastsea** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua)

NPC candidates 182144

**Inputs** · hail / call you to duty / dark faction / information / trust

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7>8 | player:Class() == "Cleric" → e.message:findi("hail") → player:HasItem(9955) and qglobals\["cleric20"\] ~= nil | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L9) Wayfarer's, Realm, Discord, Cryssa, Disciple's, description, matching, movement, tracking, someone · directions |
| event\_say · 6>7>8>10 | player:Class() == "Cleric" → e.message:findi("hail") → player:HasItem(9955) and qglobals\["cleric20"\] ~= nil → qglobals\["cleric20"\] == "1" | set\_global "cleric20", "2", 5, "F" |
| event\_say · 6>7>13 | player:Class() == "Cleric" → e.message:findi("hail") → player:HasItem(5532) or qglobals\["cleric15pre"\] == "1" | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L14) \[call you to duty\] · Plasmatic, Priests, Zordak, Ragefire, Norrath, eradicating, eternity, stopping, brother, flames · greeting · variable • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L14) call, duty |
| event\_say · 6>7>13>15 | player:Class() == "Cleric" → e.message:findi("hail") → player:HasItem(5532) or qglobals\["cleric15pre"\] == "1" → qglobals\["cleric\_epic"\] == nil | set\_global "cleric\_epic", "1", 5, "F" |
| event\_say · 6>7>18 | player:Class() == "Cleric" → e.message:findi("hail") → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L19) \[trust\] · someone, afraid, friend, times, trust · greeting, standing · variable |
| event\_say · 6>21 | player:Class() == "Cleric" → e.message:findi("call you to duty") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L22) \[dark faction\] · Norrath, Invaders, Realm, Discord, Muramites, Norrathians, Legion, transversed, existence, incursion, threatens, together · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L22) faction, dark |
| event\_say · 6>23 | player:Class() == "Cleric" → e.message:findi("dark faction") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L24) \[information\] · Legion, Norrath, exterminate, information, assistance, betrayers, hopefully · request, directions · variable • [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L24) information |
| event\_say · 6>25 | player:Class() == "Cleric" → e.message:findi("information") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L26) Travel, Taelosia, Jomaj, Taelosian, Shav, Thorn, brotherhood, information, suspicious, wayfarer's, direction · request, directions |
| event\_say · 6>27 | player:Class() == "Cleric" → e.message:findi("trust") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L28) Hmmm, Speak, Earn, brother, entrust, trust, sent, task · directions, standing |
| event\_say · 30 | otherwise | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L31) Nothing, pleases, breeze, ocean, quite, today · question |
| event\_trade · 39 | Magically Sealed Letter #9585 | [L40 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L40) Until, Disciples, Discord, Legion, Plavo, information, irrefutable, themselves, existence, gathering · request • SummonItem Dark Disciples Notice of Service #9591 |
| event\_trade · 42 | Aegis of Chaotic Worship #9954 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Tavon_Vastsea.lua#L43) Interesting, Disciples, Borik, Darkanvil, Plane, Knowledge, information, anything, meantime, leader, return · request, directions • SummonItem Aegis of Chaotic Worship #9954 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04047

**Vdrae Qix-Tki** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Vdrae_Qix-Tki.lua)

Empty file. No dialogue inferred.

## I04048

**Wridarr Ironbrace** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Wridarr_Ironbrace.lua)

NPC candidates 182058

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Wridarr_Ironbrace.lua#L3) Berundd, Queen, Thorns, Norrath, integrity, strongest, together, repairs, staying |

## I04049

**Yizfriz Tockmaker** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Yizfriz_Tockmaker.lua)

NPC candidates 182057

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nedaria/Yizfriz_Tockmaker.lua#L3) Ippledop, waterwheels, propulsion, operatin', buildin', creatin' |

