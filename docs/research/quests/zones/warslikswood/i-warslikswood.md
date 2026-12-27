# Warsliks Woods · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[79127](#i07958) · [a frantic goblin](#i07965) · [a shady goblin](#i07966) · [an Iksar knight](#i07967) · [an injured traveller](#i07956) · [Captain Gideen](#i07959) · [daynight](#i07968) · [Ferocious Goblin](#i07960) · [Lurking Hopeful](#i07961) · [Raving Goblinmaster](#i07957) · [Ssolet Dnaas](#i07962) · [Trooper Roklon](#i07963) · [Warlord Vyzer](#i07964)

## I07958

**79127** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/79127.lua)

Empty file. No dialogue inferred.

## I07965

**a frantic goblin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/a_frantic_goblin.lua)

NPC candidates 79129

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "signal\_master", 60000 |
| event\_timer · 12 | e.timer == "signal\_master" | stop\_timer "signal\_master" • signal Raving\_Goblinmaster · 79127, 1 |
| event\_death\_complete · - | — | signal Raving\_Goblinmaster · 79127, 2 |
| event\_signal · - | — | depop |

## I07966

**a shady goblin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/a_shady_goblin.lua)

NPC candidates 79056

**Inputs** · hail / I am your contact

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/a_shady_goblin.lua#L16) contact, movin', waste, best |
| event\_say · 17 | e.message:findi("I am your contact") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/a_shady_goblin.lua#L18) Hum, Skargus, insignia, gave, note · question |
| event\_trade · 24 | has\_bathezid\_global(e) and Drogan Warlord's Insignia #6475 + Forged Note to Courier #6471 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/a_shady_goblin.lua#L25) puzzlement, concerned, obviously, courier, minute • [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/a_shady_goblin.lua#L26) Errm, Skargus, Ooooh, Gah, finally, warlord, writin', graarr, report · request • SummonItem Report to Skargus #6474 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07967

**an Iksar knight** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/an_Iksar_knight.lua)

NPC candidates 79112

**Inputs** · hail / chalp diagram / retrieve some spells / flarefire seeds

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/an_Iksar_knight.lua#L7) Whew, Cabilis, Gate, flarefire, forehead, troopers, protect, ground |
| event\_say · 8 | e.message:findi("chalp diagram") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/an_Iksar_knight.lua#L9) \[retrieve some spells\] · Sent, Chalp, incorrectly, nonetheless, flarefire, retrieve, diagram · request |
| event\_say · 10 | e.message:findi("retrieve some spells") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/an_Iksar_knight.lua#L11) Oops, Sorry, Yeah, Chalp, incorrectly, flarefire, crossing, probably, drifted · request, directions |
| event\_say · 12 | e.message:findi("flarefire seeds") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/an_Iksar_knight.lua#L13) Interested, flarefire, seeds, spits, face · question |
| event\_trade · 19 | Misscribed Lifetap #12492 + Misscribed Gate #12493 + Scroll in a Bottle #12494 + Shovel #6026 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/an_Iksar_knight.lua#L20) Chalp, accidently, flarefire, mouthful, swallows, believe • SummonItem Chalp Diagram #12496 • AddEXP 1000 • Faction Crusaders of Greenmist #442 20 • Faction Legion of Cabilis #441 10 • depop\_with\_timer |
| event\_trade · 27 | otherwise | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/an_Iksar_knight.lua#L28) Fear, Lifetap, Gate, misscribed, flarefire, listen, shovel, spells |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07956

**an injured traveller** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/%2523an_injured_traveller.lua)

NPC candidates 79130

**Inputs** · ixthal sent me / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("ixthal sent me") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/%2523an_injured_traveller.lua#L9) \[help\] · strength, return, though, can't · request, question |
| event\_say · 10 | e.message:findi("help") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/%2523an_injured_traveller.lua#L11) Legion, Lager, Noodles, journey, eaten · directions |
| event\_trade · 17 | Legion Lager #12463 + Noodles #8175 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/%2523an_injured_traveller.lua#L18) Ixthal, returned, making, return, asked, note · request • SummonItem Welgaz's Note #48051 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07959

**Captain Gideen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Captain_Gideen.lua)

NPC candidates 79083

**Inputs** · hail / goblin watchers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Captain_Gideen.lua#L7) \[goblin watchers\] · assaults, numerous, watchers, defense, goblins |
| event\_say · 8 | e.message:findi("goblin watchers") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Captain_Gideen.lua#L9) Goblin, Watchers, Watcher, Signal, Torches, communication, outposts, between, patrols, rumored · request, gratitude |
| event\_trade · 15 | Watcher Signal Torch #12441 + Watcher Signal Torch #12441 + Watcher Signal Torch #12441 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Captain_Gideen.lua#L16) Iksar, Empire, respected, becoming, reward, ally, done · request, gratitude · variable • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 5 • Faction Scaled Mystics #445 5 • Faction Crusaders of Greenmist #442 5 • Faction Swift Tails #444 5 • SummonItem Aloe Swatch #12357 • GiveCash 0, 7, 0, 0 • AddEXP 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07968

**daynight** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/daynight.lua)

NPC candidates 79131

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "timecheck", 30 \* 1000 |
| event\_timer · 8>14 | zone\_time\["zone\_hour"\] \<= 6 or zone\_time\["zone\_hour"\] \>= 22 → otherwise | spawn\_condition "warslikswood", 0, 1, 1 |
| event\_timer · 19 | otherwise | spawn\_condition "warslikswood", 0, 1, 0 |

## I07960

**Ferocious Goblin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Ferocious_Goblin.lua)

NPC candidates 79128

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "signal\_master", 60000 |
| event\_timer · 12 | e.timer == "signal\_master" | stop\_timer "signal\_master" • signal Raving\_Goblinmaster · 79127, 1 |
| event\_death\_complete · - | — | signal Raving\_Goblinmaster · 79127, 2 |
| event\_signal · - | — | depop |

## I07961

**Lurking Hopeful** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Lurking_Hopeful.lua)

Empty file. No dialogue inferred.

## I07957

**Raving Goblinmaster** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/79126.lua)

NPC candidates 79126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 9 | e.timer == "depop" | [L11 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/79126.lua#L11) Because, thought, chance, dawdle, fight, lazy • stop\_timer "depop" • depop |
| event\_death\_complete · - | — | stop\_timer "depop" |

## I07962

**Ssolet Dnaas** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Ssolet_Dnaas.lua)

NPC candidates 79098

**Inputs** · hail / search

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Ssolet_Dnaas.lua#L7) Greetingss, Unlesss, contemplate, closssure, ssearch, thingss, leave · request, standing · variable |
| event\_say · 8 | e.message:findi("search") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Ssolet_Dnaas.lua#L9) Ssssss, quessstion, burnished, massster, sssearch, trinket · request, directions |
| event\_trade · 15 | Burnished Wooden Stave #6353 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Ssolet_Dnaas.lua#L16) Sssss, Thisss, thanksss, maybe, thiss, ussse · directions • SummonItem Piece of a medallion #19958 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07963

**Trooper Roklon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Trooper_Roklon.lua)

NPC candidates 79090

**Inputs** · hail / sign the restraining order \| sign this restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Trooper_Roklon.lua#L7) Beware, Leave, somewhere, dwelling, fighting, stumble, giants · warning, greeting, standing |
| event\_say · 8 | e.message:findi("sign the restraining order") or e.message:findi("sign this restraining order") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Trooper_Roklon.lua#L9) despicable, instructed, counters, goblin, ratted · request |
| event\_trade · 15 | Legion Order #18247 + Goblin Scout Beads #12672 | SummonItem Legion Order #18248 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07964

**Warlord Vyzer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Warlord_Vyzer.lua)

NPC candidates 79078

**Inputs** · hail / thieves / trooper reporting for duty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| legion\_faction · - | — | Faction Cabilis Residents #440 2 |
| legion\_faction · - | — | Faction Legion of Cabilis #441 2 |
| legion\_faction · - | — | Faction Scaled Mystics #445 2 |
| legion\_faction · - | — | Faction Swift Tails #444 2 |
| legion\_faction · - | — | Faction Crusaders of Greenmist #442 2 |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Warlord_Vyzer.lua#L15) Become, Iksar, troopers', greater, patrols, stripes, battle · greeting |
| event\_say · 16 | e.message:findi("thieves") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Warlord_Vyzer.lua#L17) thieves, goblin, taken, book, deed · directions |
| event\_say · 18 | e.message:findi("trooper reporting for duty") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Warlord_Vyzer.lua#L19) Trooper, Lucky, Combine, garrison, inferior, troopers, warbeads, warlord · request, greeting · variable • SummonItem Woods Garrison Pack #17042 |
| event\_trade · 26 | Note to Iksar Lord #18210 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Warlord_Vyzer.lua#L27) \[thieves\] · weak-minded, magically, certain, combine, destroy · request, hunt, directions • SummonItem Book Binder #17995 |
| event\_trade · 29 | Magically Locked Poem #12667 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Warlord_Vyzer.lua#L30) Cabils, Iksar, disgrace, warriors, cabils', geozite, purpose · directions, gratitude • SummonItem Geozite Tool #12657 • AddEXP 1000 • legion\_faction legion\_faction e |
| event\_trade · 35 | Four Warbeads #12912 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/warslikswood/Warlord_Vyzer.lua#L36) Trooper, legionnaire, recommend, warrior, better, empire · variable • SummonItem Legionnaire Recommendation #18072 • AddEXP 2000 • legion\_faction legion\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

