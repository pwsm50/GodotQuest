# Warsliks Woods · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a shady goblin](#t05531) · [an Iksar knight](#t05532) · [Captain Gideen](#t05519) · [Ssolet Dnaas](#t05520) · [Trooper Agash](#t05521) · [Trooper Gepwyz](#t05522) · [Trooper Kroniz](#t05523) · [Trooper Lunmiz](#t05524) · [Trooper Melzok](#t05525) · [Trooper Olon](#t05526) · [Trooper Roklon](#t05527) · [Trooper Syldon](#t05528) · [Trooper Walrun](#t05529) · [Warlord Vyzer](#t05530)

## T05531

**a shady goblin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/a_shady_goblin.lua)

NPC candidates 79056

**Inputs** · hail / contact

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | player:HasItem(5728) → e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/a_shady_goblin.lua#L8) contact, movin', waste, best |
| event\_say · 6>9 | player:HasItem(5728) → e.message:findi("contact") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/a_shady_goblin.lua#L10) Hum, Skargus, insignia, gave, note · question |
| event\_trade · 18 | Drogan Warlord's Insignia #6475 + Forged Note to Courier #6471 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/a_shady_goblin.lua#L19) Errm, Skargus, Ooooh, Gah, puzzlement, concerned, obviously, courier, finally · request • QuestReward Report to Skargus #6474 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05532

**an Iksar knight** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/an_Iksar_knight.lua)

NPC candidates 79112

**Inputs** · hail / chalp diagram / retrieve some spells / flarefire seeds

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/an_Iksar_knight.lua#L4) Whew, Cabilis, Gate, flarefire, forehead, troopers, protect, ground |
| event\_say · 5 | e.message:findi("chalp diagram") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/an_Iksar_knight.lua#L6) \[retrieve some spells\] · Sent, Chalp, incorrectly, nonetheless, flarefire, retrieve, diagram · request |
| event\_say · 7 | e.message:findi("retrieve some spells") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/an_Iksar_knight.lua#L8) Oops, Sorry, Yeah, Chalp, incorrectly, flarefire, crossing, probably, drifted · request, directions |
| event\_say · 9 | e.message:findi("flarefire seeds") | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/an_Iksar_knight.lua#L10) Interested, flarefire, seeds, spits, face · question |
| event\_trade · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/an_Iksar_knight.lua#L16) Fear, Lifetap, Gate, misscribed, flarefire, listen, shovel, spells · question |
| event\_trade · 18 | Misscribed Lifetap #12492 + Misscribed Gate #12493 + Scroll in a Bottle #12494 + Shovel #6026 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/an_Iksar_knight.lua#L19) Chalp, accidently, flarefire, mouthful, swallows, believe • Faction Crusaders of Greenmist #442 5 • Faction Legion of Cabilis #441 1 • QuestReward Chalp Diagram #12496 · XP 1000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05519

**Captain Gideen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Captain_Gideen.lua)

NPC candidates 79083

**Inputs** · hail / goblin watchers

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Captain_Gideen.lua#L3) \[goblin watchers\] · assaults, numerous, watchers, defense, goblins |
| event\_say · 4 | e.message:findi("goblin watchers") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Captain_Gideen.lua#L5) Goblin, Watchers, Watcher, Signal, Torches, communication, outposts, between, patrols, rumored · request, gratitude |
| event\_trade · 12>13 | player:GetFaction(NPC) \< 6 → Watcher Signal Torch #12441 + Watcher Signal Torch #12441 + Watcher Signal Torch #12441 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Captain_Gideen.lua#L14) Iksar, Empire, respected, becoming, reward, ally, done · request, gratitude · variable • Faction Legion of Cabilis #441 3 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Aloe Swatch #12357 · XP 10 · coin 0c math.random(5)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05520

**Ssolet Dnaas** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Ssolet_Dnaas.lua)

NPC candidates 79098

**Inputs** · hail / search

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Ssolet_Dnaas.lua#L4) Greetingss, Unlesss, contemplate, closssure, ssearch, thingss, leave · request, standing · variable |
| event\_say · 5 | e.message:findi("search") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Ssolet_Dnaas.lua#L6) Ssssss, quessstion, burnished, massster, sssearch, trinket · request, directions |
| event\_trade · 12 | player:GetFactionValue(NPC) \>= -500 and Burnished Wooden Stave #6353 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Ssolet_Dnaas.lua#L13) Sssss, Thisss, thanksss, maybe, thiss, ussse · directions • QuestReward Piece of a medallion #19958 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05521

**Trooper Agash** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Agash.lua)

NPC candidates 79084

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Agash.lua#L3) broodlings, broodling, troopers, goblins, protect |

## T05522

**Trooper Gepwyz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Gepwyz.lua)

NPC candidates 79087

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Gepwyz.lua#L3) Among, Dalnir, Haggle, Baron, regarding, searching, denizens, entrance, raiders |

## T05523

**Trooper Kroniz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Kroniz.lua)

NPC candidates 79092

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Kroniz.lua#L3) Dragonslayer, Sebilis, committed, babble, battle, retake, surely |

## T05524

**Trooper Lunmiz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Lunmiz.lua)

NPC candidates 79085

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Lunmiz.lua#L3) Warsliks, Woods, assault, goblins, terrain, giants, place |

## T05525

**Trooper Melzok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Melzok.lua)

NPC candidates 79089

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Melzok.lua#L3) Back, Cabilis, broodling, protect, close, parts, won't |

## T05526

**Trooper Olon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Olon.lua)

NPC candidates 79086

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Olon.lua#L3) Kromdul, venturing, outpost, fronts, built, woods |

## T05527

**Trooper Roklon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Roklon.lua)

NPC candidates 79090

**Inputs** · hail / sign the restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Roklon.lua#L3) Beware, Leave, somewhere, dwelling, fighting, stumble, giants · warning, greeting, standing |
| event\_say · 4 | e.message:findi("sign the restraining order") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Roklon.lua#L5) despicable, instructed, counters, goblin, ratted · request |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Roklon.lua#L11) goblin, legion, beads, order, scout |
| event\_trade · 13 | Legion Order #18247 + Goblin Scout Beads #12672 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Roklon.lua#L14) goblin, legion, beads, order, scout • QuestReward Legion Order #18248 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05528

**Trooper Syldon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Syldon.lua)

NPC candidates 79088

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Syldon.lua#L3) Warsliks, Woods, Kromdul, assaulting, travelers, traveling, careful, goblins · warning |

## T05529

**Trooper Walrun** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Walrun.lua)

NPC candidates 79091

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Trooper_Walrun.lua#L3) Kromdul, wristband, bested, course, alter, found |

## T05530

**Warlord Vyzer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Warlord_Vyzer.lua)

NPC candidates 79078

**Inputs** · hail / thieves / trooper reporting for duty

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Warlord_Vyzer.lua#L3) Become, Iksar, troopers', greater, patrols, stripes, battle · greeting |
| event\_say · 4 | e.message:findi("thieves") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Warlord_Vyzer.lua#L5) thieves, goblin, taken, book, deed · directions |
| event\_say · 6 | e.message:findi("trooper reporting for duty") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Warlord_Vyzer.lua#L7) Trooper, Lucky, Combine, garrison, inferior, troopers, warbeads, warlord · request, greeting · variable • SummonCursorItem Woods Garrison Pack #17042 |
| event\_trade · 14 | Note to Iksar Lord #18210 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Warlord_Vyzer.lua#L15) \[thieves\] · weak-minded, magically, certain, combine, destroy · request, hunt, directions • QuestReward Book Binder #17995 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 17 | magically locked poem #12667 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Warlord_Vyzer.lua#L18) Cabils, Iksar, disgrace, warriors, cabils', geozite, purpose · directions, gratitude • Faction Cabilis Residents #440 5 • Faction Legion of Cabilis #441 1 • Faction Scaled Mystics #445 1 • Faction Swift Tails #444 1 • Faction Crusaders of Greenmist #442 1 • QuestReward Geozite Tool #12657 · XP 1000 · coin 0c 0s 1g 0p |
| event\_trade · 25 | Four Warbeads #12912 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/warslikswood/Warlord_Vyzer.lua#L26) Trooper, legionnaire, recommend, warrior, better, empire · variable • Faction Cabilis Residents #440 2 • Faction Legion of Cabilis #441 2 • Faction Scaled Mystics #445 2 • Faction Swift Tails #444 2 • Faction Crusaders of Greenmist #442 2 • QuestReward Legionnaire Recommendation #18072 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

