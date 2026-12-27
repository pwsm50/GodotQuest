# oceanoftears · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a buccaneer](#i04284) · [a lesser spirit](#i04285) · [Assistant Jeyular](#i04273) · [Capt Surestout](#i04274) · [Denken Strongpick](#i04275) · [Doran Vargnus](#i04276) · [Fendlemend Figlefop](#i04277) · [Kaiaren](#i04278) · [Marrey McGrannel](#i04271) · [Nerbilik](#i04279) · [Oracle of K-Arnon](#i04280) · [player](#i04286) · [Raotin teawel](#i04281) · [Sentry Xyrin](#i04282) · [Styria Fearnon](#i04283) · [tainted seafury cyclops](#i04287) · [Translocator Narrik](#i04272)

## I04284

**a buccaneer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/a_buccaneer.lua)

Empty file. No dialogue inferred.

## I04285

**a lesser spirit** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/a_lesser_spirit.lua)

NPC candidates 69149, 68251, 78211, 50306

**Inputs** · hail / yes / disliked \| profit / threatened my life / what are you / know more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 10 \* 60 \* 1000 |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/a_lesser_spirit.lua#L12) person's, shaman, life · request, question |
| event\_say · 13 | e.message:findi("yes") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/a_lesser_spirit.lua#L14) person's, threaten, dislike, profit, death · conflict, question |
| event\_say · 15 | e.message:findi("disliked") or e.message:findi("profit") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/a_lesser_spirit.lua#L16) Farewell |
| event\_say · 17 | e.message:findi("threatened my life") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/a_lesser_spirit.lua#L18) nothingness, another, sadness, become, brings · gratitude, conflict |
| event\_say · 19 | e.message:findi("what are you") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/a_lesser_spirit.lua#L20) important, shaman, isn't, wish · question |
| event\_say · 21 | e.message:findi("know more") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/a_lesser_spirit.lua#L23) grandfather, wonderful, yourself, spirits, clouds · request, directions • SummonItem Tiny Gem #1665 • depop |
| event\_timer · 30 | e.timer == "depop" | depop |

## I04273

**Assistant Jeyular** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Assistant_Jeyular.lua)

Empty file. No dialogue inferred.

## I04274

**Capt Surestout** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Capt_Surestout.lua)

Empty file. No dialogue inferred.

## I04275

**Denken Strongpick** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Denken_Strongpick.lua)

NPC candidates 409135

**Inputs** · hail / goblin relics / one thing \| what did you find / buy / use

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Denken_Strongpick.lua#L8) Denken, Strongpick, rebreathers, mainland, gather, goblin, relics · request, greeting · variable |
| event\_say · 9 | e.message:findi("goblin relics") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Denken_Strongpick.lua#L10) Fendlemend, supposedly, underwater, somewhere, paydirt, goblin · directions |
| event\_say · 11 | e.message:findi("one thing") or e.message:findi("what did you find") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Denken_Strongpick.lua#L12) technique, figure, blade, can't, forge · trade, question |
| event\_say · 13 | e.message:findi("buy") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Denken_Strongpick.lua#L14) mainland, useless, fairly, things, though |
| event\_say · 15 | e.message:findi("use") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Denken_Strongpick.lua#L16) Vox, rebreathers, permafrost, operation, underway, willing |
| event\_trade · 22 | Rebreather #16889 + Rebreather #16889 + Block of Permafrost #20665 + Keg of Vox Tail Ale #20664 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Denken_Strongpick.lua#L23) Excellent, already, sword, feel, home • SummonItem Ancient Sword Blade #20667 • AddEXP 50000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04276

**Doran Vargnus** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Doran_Vargnus.lua)

Empty file. No dialogue inferred.

## I04277

**Fendlemend Figlefop** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Fendlemend_Figlefop.lua)

Empty file. No dialogue inferred.

## I04278

**Kaiaren** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua)

NPC candidates 409128

**Inputs** · hail / expecting / simple task / delicacies / menace / sunless nectar / ancient creature / choose to continue \| mnk\_epic20 \| 2 / final task \| mnk\_epic20 \| 4 / ready to begin \| mnk\_epic20 \| 4

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 16>17 | qglobals\["monk\_epic"\] == "9" → e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L18) \[expecting\] · expecting · greeting · variable • [L18 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L18) expecting |
| event\_say · 16>19 | qglobals\["monk\_epic"\] == "9" → e.message:findi("expecting") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L20) \[simple task\] · completing, continue, strength, choose, myself · variable • [L20 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L20) simple, task |
| event\_say · 16>21 | qglobals\["monk\_epic"\] == "9" → e.message:findi("simple task") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L22) \[delicacies  /  menace\] · Order, delicacies, possible, strength, combat, feeble · request · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L22) delicacies • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L22) menace |
| event\_say · 16>23 | qglobals\["monk\_epic"\] == "9" → e.message:findi("delicacies") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L24) \[sunless nectar  /  ancient creature\] · creature, ancient, sunless, gather, nectar · request · variable • [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L24) sunless, nectar • [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L24) creature, ancient |
| event\_say · 16>25 | qglobals\["monk\_epic"\] == "9" → e.message:findi("menace") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L26) Vortix, Order's, existence, mentioned, forsight, destroy, nothing · hunt, question |
| event\_say · 16>25>27 | qglobals\["monk\_epic"\] == "9" → e.message:findi("menace") → qglobals\['mnk\_epic20'\] == nil | set\_global "mnk\_epic20", "1", 5, "F" |
| event\_say · 16>30 | qglobals\["monk\_epic"\] == "9" → e.message:findi("sunless nectar") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L31) Norrath, Sugar, Spice, Nectar, Pie, combine, darkest, sunless, return, spices · request, directions |
| event\_say · 16>32 | qglobals\["monk\_epic"\] == "9" → e.message:findi("ancient creature") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L33) Grilled, Aged, Meat, Cheese, Sandwich, surrounded, creature, grilling, remember, combine · request, directions |
| event\_say · 16>34>35 | qglobals\["monk\_epic"\] == "9" → qglobals\["mnk\_epic20"\] ~= nil → e.message:findi("choose to continue") and qglobals\["mnk\_epic20"\] \>= "2" | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L36) Disciple, Focus, Tranquility, diligently, mountains, calmness, clearing, training · request, directions • set\_global "mnk\_epic20", "3", 5, "F" |
| event\_say · 16>34>35>38 | qglobals\["monk\_epic"\] == "9" → qglobals\["mnk\_epic20"\] ~= nil → e.message:findi("choose to continue") and qglobals\["mnk\_epic20"\] \>= "2" → not player:HasItem(48127) and qglobals\["mnk\_epic20"\] == "2" | SummonItem Initiate's Sash of the Celestial Order #48127 |
| event\_say · 16>34>42 | qglobals\["monk\_epic"\] == "9" → qglobals\["mnk\_epic20"\] ~= nil → e.message:findi("final task") and qglobals\["mnk\_epic20"\] \>= "4" | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L43) \[ready to begin\] · Without, Order, enlightened, immortality, continue, balance, however · hunt · variable • [L43 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L43) begin, ready |
| event\_say · 16>34>44 | qglobals\["monk\_epic"\] == "9" → qglobals\["mnk\_epic20"\] ~= nil → e.message:findi("ready to begin") and qglobals\["mnk\_epic20"\] \>= "4" | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L45) Stand, prove, ready, worth, fast · variable • attack player.Name |
| event\_trade · 66>67 | qglobals\["mnk\_epic20"\] ~= nil and qglobals\["mnk\_epic20"\] \>= "1" → Sugar and Spice Nectar Pie #48119 + Aged Meat and Cheese Sandwich #48120 | [L68 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L68) \[choose to continue\] · Disciples, transcendence, continue, strength, greatly, afraid · gratitude · variable • [L68 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L68) continue, choose • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • set\_global "mnk\_epic20", "2", 5, "F" |
| event\_trade · 66>71 | qglobals\["mnk\_epic20"\] ~= nil and qglobals\["mnk\_epic20"\] \>= "1" → qglobals\["mnk\_epic20"\] \>= "3" and Polished Symbol of Focus #48129 + Polished Symbol of Tranquility #48130 + Initiate's Sash of the Celestial Order #48127 | [L72 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L72) \[final task\] · Dark, Foe, forever, assume, change, facing, final · variable • [L72 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Kaiaren.lua#L72) final, task • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • set\_global "mnk\_epic20", "4", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_combat · 82 | not e.joined | set\_timer "reset", 900000 |
| event\_death\_complete · 101 | spawn\_chest | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04271

**Marrey McGrannel** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/%2523Marrey_McGrannel.lua)

Empty file. No dialogue inferred.

## I04279

**Nerbilik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Nerbilik.lua)

Empty file. No dialogue inferred.

## I04280

**Oracle of K-Arnon** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Oracle_of_K-Arnon.lua)

Empty file. No dialogue inferred.

## I04286

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/player.lua)

Empty file. No dialogue inferred.

## I04281

**Raotin teawel** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Raotin_teawel.lua)

Empty file. No dialogue inferred.

## I04282

**Sentry Xyrin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Sentry_Xyrin.lua)

NPC candidates 409173

**Inputs** · hail / boat disaster / potion of marr

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Sentry_Xyrin.lua#L6) \[boat disaster\] · Shhhh, inhabited, disaster, island, undead, fight · question • set\_timer "shout", 60000 • set\_timer "depop", 600000 |
| event\_say · 9 | e.message:findi("boat disaster") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Sentry_Xyrin.lua#L10) \[Potion of Marr\] · Freeport, Marr, Potion, shipwrecked, returning, destroy, beings, island · hunt |
| event\_say · 11 | e.message:findi("potion of marr") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Sentry_Xyrin.lua#L12) Potion, Marr, Sentries, Passion, Serna, Tasknon, Temple, Freeport, distributed, energetic, created, myself, alert |
| event\_trade · 19 | Last of Potion of Marr #12134 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Sentry_Xyrin.lua#L20) Marr, elsewhere, summoned, battle, moment, guide · gratitude • SummonItem Empty Potion of Marr #12135 • Faction Priests of Marr #362 5 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 5 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 35 | e.timer == "depop" | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Sentry_Xyrin.lua#L36) Erudite, Marr, paladin, battle, thanks, weapon, aided · gratitude • depop\_with\_timer |
| event\_timer · 39 | e.timer == "shout" | [L40 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Sentry_Xyrin.lua#L40) Long, Marr, live • stop\_timer "shout" |

## I04283

**Styria Fearnon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Styria_Fearnon.lua)

NPC candidates 409234

**Inputs** · hail / pirates of gunthak / adventurer \| hunt the pirates / sentry xyrin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Styria_Fearnon.lua#L4) \[Pirates of Gunthak\] · Pirates, Gunthak, sometimes, visitors, warriors, lookout, tempted · greeting |
| event\_say · 5 | e.message:findi("pirates of gunthak") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Styria_Fearnon.lua#L6) \[adventurers\] · Pirates, Gunthak, adventurers, commandeer, encounter, stranded, attempt · hunt, question |
| event\_say · 7 | e.message:findi("adventurer") or e.message:findi("hunt the pirates") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Styria_Fearnon.lua#L8) Pirates, Gunthak, Bracers, Erollisi, appreciative, earring, island, leader, nearby · request, directions, gratitude |
| event\_say · 9 | e.message:findi("sentry xyrin") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Styria_Fearnon.lua#L10) Sentry, Xyrin, Freeport, Right, shipwrecked, concerned, returned, drowned, islands · directions, question |
| event\_trade · 17 | Bracers of Erollisi #13337 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Styria_Fearnon.lua#L18) removed, retchid, pirate, work • SummonItem pool Aviak Feather #13339 \| Conch Shell #13342 \| Fishing Spear #7017 \| Kiola Nut #13340 • Faction Faydarks Champions #246 5 • Faction King Tearis Thex #279 5 • Faction Soldiers of Tunare #310 5 • Faction Clerics of Tunare #226 5 • Faction Crushbone Orcs #234 -10 • AddEXP 250 • GiveCash 0, 5, 5, 0 |
| event\_trade · 28 | Pirate's Earring #13336 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/Styria_Fearnon.lua#L29) payment, pirate, worry, less, work · request • SummonItem pool Aviak Feather #13339 \| Conch Shell #13342 \| Fishing Spear #7017 \| Kiola Nut #13340 • Faction Faydarks Champions #246 5 • Faction King Tearis Thex #279 5 • Faction Soldiers of Tunare #310 5 • Faction Clerics of Tunare #226 5 • Faction Crushbone Orcs #234 -10 • AddEXP 100 • GiveCash 0, 1, 4, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04287

**tainted seafury cyclops** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/tainted_seafury_cyclops.lua)

Empty file. No dialogue inferred.

## I04272

**Translocator Narrik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oceanoftears/%2523Translocator_Narrik.lua)

Empty file. No dialogue inferred.

