# Oasis of Marr · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[# 2](#i04264) · [a Dervish Cutthroat](#i04266) · [a Dervish Thug](#i04267) · [a wayward kiraikuei](#i04268) · [player](#i04269) · [script init](#i04270) · [Taldrik Stumpystout](#i04265) · [Translocator Tradil](#i04263)

## I04264

**# 2** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/%2523_%2523_2.lua)

NPC candidates 37158

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 50, x + 50, y - 50, y + 50 |

## I04266

**a Dervish Cutthroat** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/a_Dervish_Cutthroat.lua)

NPC candidates 37144, 37076, 37117, 37011, 37139, 37143, 37110, 37116, 37132, 37051, 37141, 37145, 37084, 37127, 37140, 37131, 37090, 37133, 37050, 37134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4>5 | e.joined → NPC.Race == 54 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/a_Dervish_Cutthroat.lua#L6) Orc, weapons, blood, spill, stomp, kill · hunt, conflict |
| event\_combat · 4>7 | e.joined → otherwise | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/a_Dervish_Cutthroat.lua#L8) Time · conflict · variable |
| event\_death\_complete · 14 | NPC.Race == 54 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/a_Dervish_Cutthroat.lua#L15) comrades, avenge, death · hunt, conflict |

## I04267

**a Dervish Thug** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/a_Dervish_Thug.lua)

NPC candidates 37044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/a_Dervish_Thug.lua#L5) Time · conflict · variable |

## I04268

**a wayward kiraikuei** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/a_wayward_kiraikuei.lua)

NPC candidates 37159

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/a_wayward_kiraikuei.lua#L12) Leave, wandering, weakling, arrives, desert, scour · standing |
| event\_trade · 20 | qglobals\["Fatestealer"\] == "1" and Pulsating Blue Metal Sphere #9599 | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/a_wayward_kiraikuei.lua#L21) electricity, churning, crackles, overhead, feeling · request |
| event\_trade · 20>23 | qglobals\["Fatestealer"\] == "1" and Pulsating Blue Metal Sphere #9599 → not dz.valid | SummonItem Pulsating Blue Metal Sphere #9599 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04269

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/player.lua)

See the source for control flow or shared behavior.

## I04270

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'paladin\_epic' |

## I04265

**Taldrik Stumpystout** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/Taldrik_Stumpystout.lua)

NPC candidates 37061

**Inputs** · hail / recipe / components / cask

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/Taldrik_Stumpystout.lua#L6) Move, blocking, friend, along, await, fetch · request |
| event\_say · 7 | e.message:findi("recipe") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/Taldrik_Stumpystout.lua#L8) Its, ingredients, components, recently, ancient, holiest · directions, question |
| event\_say · 9 | e.message:findi("components") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/Taldrik_Stumpystout.lua#L10) Excellent, Preserved, Battleworn, Torklar, However, ingredients, adventured, correctly, remember, returned |
| event\_say · 11 | e.message:findi("cask") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/Taldrik_Stumpystout.lua#L12) Kithicor, Brells, Blessed, Stout, Rat, Initiate, ingredients, sandwich, summoned, yourself, combine · request, directions, gratitude • SummonItem Holy Cask #17070 |
| event\_trade · 19 | Freeport Stout #13943 + Dwarven Ale #13036 + Elven Wine #13035 + Note To Taldrik #2429 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/Taldrik_Stumpystout.lua#L20) Bronlor's, Yep, Arg, drinker, chosen, recipe, brews, thing · question • AddEXP 100 |
| event\_trade · 23 | Keg of Brells Blessed Stout #2440 + Rat Sandwich #13474 + Initiate Symbol of Brell Serilis #1430 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/Taldrik_Stumpystout.lua#L24) Priest, Brell, Serillis, Initiate, Symbol, blessed, crafted, earned, enable, drink · request, gratitude • SummonItem Disciple Symbol of Brell Serilis #1431 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04263

**Translocator Tradil** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oasis/%2523Translocator_Tradil.lua)

Empty file. No dialogue inferred.

