# Ocean of Tears · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a buccaneer](#i04337) · [A Corrupted Koalindl](#i04322) · [a lesser spirit](#i04338) · [Assistant Jeyular](#i04326) · [Capt Surestout](#i04327) · [Denken Strongpick](#i04328) · [Doran Vargnus](#i04329) · [Fendlemend Figlefop](#i04330) · [Gubblegrot Smashfist](#i04331) · [Kaiaren](#i04323) · [Marrey McGrannel](#i04324) · [Nerbilik](#i04332) · [Oracle of K-Arnon](#i04333) · [player](#i04339) · [Raotin teawel](#i04334) · [Sentry Xyrin](#i04335) · [Styria Fearnon](#i04336) · [tainted seafury cyclops](#i04340) · [Translocator Narrik](#i04325)

## I04337

**a buccaneer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/a_buccaneer.lua)

NPC candidates 69007, 69097

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/a_buccaneer.lua#L5) Time · conflict · variable |

## I04322

**A Corrupted Koalindl** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523A_Corrupted_Koalindl.lua)

NPC candidates 69141, 93306, 224432, 182150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800 \* 1000 |
| event\_combat · 6 | e.joined | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523A_Corrupted_Koalindl.lua#L7) frenzy, toward, blood, swims · conflict |
| event\_timer · 12 | e.timer=="depop" | depop |

## I04338

**a lesser spirit** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/a_lesser_spirit.lua)

NPC candidates 69149, 68251, 78211, 50306

**Inputs** · hail / yes / disliked \| profit / threatened my life / what are you \| who are you / know more

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 10 \* 60 \* 1000 |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/a_lesser_spirit.lua#L12) person's, shaman, life · request, question |
| event\_say · 13 | e.message:findi("yes") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/a_lesser_spirit.lua#L14) person's, threaten, dislike, profit, death · conflict, question |
| event\_say · 15 | e.message:findi("disliked") or e.message:findi("profit") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/a_lesser_spirit.lua#L16) Farewell |
| event\_say · 17 | e.message:findi("threatened my life") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/a_lesser_spirit.lua#L18) nothingness, another, sadness, become, brings · gratitude, conflict |
| event\_say · 19 | e.message:findi("what are you") or e.message:findi("who are you") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/a_lesser_spirit.lua#L20) important, shaman, isn't, wish · question |
| event\_say · 21 | e.message:findi("know more") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/a_lesser_spirit.lua#L23) grandfather, wonderful, yourself, spirits, clouds · request, directions • SummonItem Tiny Gem #1665 |
| event\_timer · 29 | e.timer == "depop" | depop |

## I04326

**Assistant Jeyular** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Assistant_Jeyular.lua)

Empty file. No dialogue inferred.

## I04327

**Capt Surestout** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Capt_Surestout.lua)

NPC candidates 69100, 69023, 69130

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_lesser\_spirit · 69149, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04328

**Denken Strongpick** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Denken_Strongpick.lua)

NPC candidates 69061

**Inputs** · hail / goblin relics / one thing \| what did you find / buy / use

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Denken_Strongpick.lua#L8) Denken, Strongpick, rebreathers, mainland, gather, goblin, relics · request, greeting · variable |
| event\_say · 9 | e.message:findi("goblin relics") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Denken_Strongpick.lua#L10) Fendlemend, supposedly, underwater, somewhere, paydirt, goblin · directions |
| event\_say · 11 | e.message:findi("one thing") or e.message:findi("what did you find") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Denken_Strongpick.lua#L12) technique, figure, blade, can't, forge · trade, question |
| event\_say · 13 | e.message:findi("buy") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Denken_Strongpick.lua#L14) mainland, useless, fairly, things, though |
| event\_say · 15 | e.message:findi("use") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Denken_Strongpick.lua#L16) Vox, rebreathers, permafrost, operation, underway, willing |
| event\_trade · 22 | Rebreather #16889 + Rebreather #16889 + Block of Permafrost #20665 + Keg of Vox Tail Ale #20664 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Denken_Strongpick.lua#L23) Excellent, already, sword, feel, home • SummonItem Ancient Sword Blade #20667 • AddEXP 50000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04329

**Doran Vargnus** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Doran_Vargnus.lua)

NPC candidates 69074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Doran_Vargnus.lua#L7) Doran, Vargnus, Kaladim, armor, chief, court, smith, ello |
| event\_trade · 13 | Knight #13995 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Doran_Vargnus.lua#L14) Beno, Stormguard, Hmm, Let's, wondering, possibly, playing, return, reward · request, gratitude, question • SummonItem pool Blackened Iron Armplates #3047 \| Blackened Iron Bracers #3048 \| Blackened Iron Collar #3042 \| Blackened Iron Coif #3040 \| Blackened Iron Legplates #3050 \| Blackened Iron Mail #3043 \| Blackened Iron Waistband #3046 \| Supple Black Cloak #3604 \| Bloodstone Eyepatch #1410 \| Bronze Gauntlets #4210 \| Bronze Bracers #420 • Faction Storm Guard #312 10 • Faction Kazon Stormhammer #274 1 • Faction Miners Guild 249 #293 1 • Faction Merchants of Kaladim #290 1 • Faction Craknek Warriors #232 -1 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04330

**Fendlemend Figlefop** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Fendlemend_Figlefop.lua)

NPC candidates 69062

**Inputs** · hail / found / silly sword blade

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Fendlemend_Figlefop.lua#L6) looks, sighs • [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Fendlemend_Figlefop.lua#L7) expedition, horrible • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Fendlemend_Figlefop.lua#L8) \[found\] · goblinempires, rebreather, broken, dishes, goblin |
| event\_say · 9 | e.message:findi("found") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Fendlemend_Figlefop.lua#L10) looking, moment, huffs, quite, upset • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Fendlemend_Figlefop.lua#L11) \[silly sword blade\] · definitely, goblins, useless, goblin, insign |
| event\_say · 12 | e.message:findi("silly sword blade") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Fendlemend_Figlefop.lua#L13) Denken, blade, gave |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04331

**Gubblegrot Smashfist** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Gubblegrot_Smashfist.lua)

NPC candidates 69140

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → qglobals\["shadowknight\_epic"\] == "6" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Gubblegrot_Smashfist.lua#L7) smasshh • SetLevel 66 • AddToHateList player, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04323

**Kaiaren** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua)

NPC candidates 69152

**Inputs** · hail / expecting / simple task / delicacies / menace / sunless nectar / ancient creature / choose to continue \| mnk\_epic20 \| 2 / final task \| mnk\_epic20 \| 4 / ready to begin \| mnk\_epic20 \| 4

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 19>20 | qglobals\["monk\_epic"\] == "9" → e.message:findi("hail") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L21) \[expecting\] · expecting · greeting · variable • [L21 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L21) expecting |
| event\_say · 19>22 | qglobals\["monk\_epic"\] == "9" → e.message:findi("expecting") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L23) \[simple task\] · completing, continue, strength, choose, myself · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L23) simple, task |
| event\_say · 19>24 | qglobals\["monk\_epic"\] == "9" → e.message:findi("simple task") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L25) \[delicacies  /  menace\] · Order, delicacies, possible, strength, combat, feeble · request · variable • [L25 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L25) delicacies • [L25 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L25) menace |
| event\_say · 19>26 | qglobals\["monk\_epic"\] == "9" → e.message:findi("delicacies") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L27) \[sunless nectar  /  ancient creature\] · creature, ancient, sunless, gather, nectar · request · variable • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L27) sunless, nectar • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L27) creature, ancient |
| event\_say · 19>28 | qglobals\["monk\_epic"\] == "9" → e.message:findi("menace") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L29) Vortix, Order's, existence, mentioned, forsight, destroy, nothing · hunt, question |
| event\_say · 19>28>30 | qglobals\["monk\_epic"\] == "9" → e.message:findi("menace") → qglobals\['mnk\_epic20'\] == nil | set\_global "mnk\_epic20", "1", 5, "F" |
| event\_say · 19>33 | qglobals\["monk\_epic"\] == "9" → e.message:findi("sunless nectar") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L34) Norrath, Sugar, Spice, Nectar, Pie, combine, darkest, sunless, return, spices · request, directions |
| event\_say · 19>35 | qglobals\["monk\_epic"\] == "9" → e.message:findi("ancient creature") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L36) Grilled, Aged, Meat, Cheese, Sandwich, surrounded, creature, grilling, remember, combine · request, directions |
| event\_say · 19>37>38 | qglobals\["monk\_epic"\] == "9" → qglobals\["mnk\_epic20"\] ~= nil → e.message:findi("choose to continue") and qglobals\["mnk\_epic20"\] \>= "2" | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L39) Disciple, Focus, Tranquility, diligently, mountains, calmness, clearing, training · request, directions • set\_global "mnk\_epic20", "3", 5, "F" |
| event\_say · 19>37>38>41 | qglobals\["monk\_epic"\] == "9" → qglobals\["mnk\_epic20"\] ~= nil → e.message:findi("choose to continue") and qglobals\["mnk\_epic20"\] \>= "2" → not player:HasItem(48127) and qglobals\["mnk\_epic20"\] == "2" | SummonItem Initiate's Sash of the Celestial Order #48127 |
| event\_say · 19>37>45 | qglobals\["monk\_epic"\] == "9" → qglobals\["mnk\_epic20"\] ~= nil → e.message:findi("final task") and qglobals\["mnk\_epic20"\] \>= "4" | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L46) \[ready to begin\] · Without, Order, enlightened, immortality, continue, balance, however · hunt · variable • [L46 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L46) begin, ready |
| event\_say · 19>37>47 | qglobals\["monk\_epic"\] == "9" → qglobals\["mnk\_epic20"\] ~= nil → e.message:findi("ready to begin") and qglobals\["mnk\_epic20"\] \>= "4" | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L48) Stand, prove, ready, worth, fast · variable • attack player.Name |
| event\_trade · 69>70 | qglobals\["mnk\_epic20"\] ~= nil and qglobals\["mnk\_epic20"\] \>= "1" → Sugar and Spice Nectar Pie #48119 + Aged Meat and Cheese Sandwich #48120 | [L71 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L71) \[choose to continue\] · Disciples, transcendence, continue, strength, greatly, afraid · gratitude · variable • [L71 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L71) continue, choose • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • set\_global "mnk\_epic20", "2", 5, "F" |
| event\_trade · 69>74 | qglobals\["mnk\_epic20"\] ~= nil and qglobals\["mnk\_epic20"\] \>= "1" → qglobals\["mnk\_epic20"\] \>= "3" and Polished Symbol of Focus #48129 + Polished Symbol of Tranquility #48130 + Initiate's Sash of the Celestial Order #48127 | [L75 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L75) \[final task\] · Dark, Foe, forever, assume, change, facing, final · variable • [L75 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Kaiaren.lua#L75) final, task • QuestReward none · XP 1000 · coin 0c 0s 0g 0p • set\_global "mnk\_epic20", "4", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_combat · 85 | not e.joined | set\_timer "reset", 900000 |
| event\_death\_complete · 104 | spawn\_chest | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04324

**Marrey McGrannel** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Marrey_McGrannel.lua)

Empty file. No dialogue inferred.

## I04332

**Nerbilik** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Nerbilik.lua)

NPC candidates 69064

**Inputs** · hail / grub locker

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Nerbilik.lua#L7) \[grub locker\] · Face, Smell, Wish, hungry, locker, scare, sniff, fish · standing, question |
| event\_say · 8 | e.message:findi("grub locker") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Nerbilik.lua#L9) \[deliver grub locker\] · Gobbler, Neriak, deliver, dwarves, locker, wants, fall · request, directions, trade |
| event\_trade · 15 | Grub Locker #12203 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Nerbilik.lua#L16) Oooh, Grub, pickles, unwraps, wrapper, hungry, little · request, question • Faction DaBashers #235 10 • Faction Broken Skull Clan #222 -10 • AddEXP 150 • GiveCash 0, 0, 0, 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04333

**Oracle of K-Arnon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua)

NPC candidates 69044

**Inputs** · hail / knowledge / seek / tome of ages / dal / books \| book of ages / enlightenment / scale / turmoil / monuments / elders / blood / lost

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L7) Oracle, Arnon, knowledge, yourself, k'arnon, offer, quest · directions, greeting, question · variable |
| event\_say · 8 | e.message:findi("knowledge") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L9) charity, despise, insight, matters, learn · request, directions |
| event\_say · 10 | e.message:findi("seek") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L11) Tome, Ages, contained, knowledge, superior, greater, things · directions |
| event\_say · 12 | e.message:findi("tome of ages") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L13) Tome, Ages, Scribes, Dal, knowledge, millennia, compiled, distinct, divided |
| event\_say · 14 | e.message:findi("dal") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L15) Teir, Dal, Tome, Ages, teir'dal, greater, written, elves, tomes |
| event\_say · 16 | e.message:findi("books") or e.message:findi("book of ages") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L17) Tome, Ages, Enlightenment, Scale, Turmoil, Monuments, Elders, Blood, Lost, books, seven · conflict |
| event\_say · 18 | e.message:findi("enlightenment") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L19) Book, Enlightenment, future, seek · directions |
| event\_say · 20 | e.message:findi("scale") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L21) Book, Scale, artifact, interest, wondrous, procure, recover · request |
| event\_say · 22 | e.message:findi("turmoil") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L23) Book, Turmoil, knowledge, return, reward, secret, seek · request, directions, gratitude |
| event\_say · 24 | e.message:findi("monuments") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L25) Book, Monuments, future, seek · directions |
| event\_say · 26 | e.message:findi("elders") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L27) Book, Elders, future, seek · directions |
| event\_say · 28 | e.message:findi("blood") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L29) Book, Blood, future, seek · directions, conflict |
| event\_say · 30 | e.message:findi("lost") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L31) Lost, Book, future, seek · directions |
| event\_trade · 37 | Book of Scale #18302 | SummonItem Miragul's Phylactery #19072 |
| event\_trade · 39 | Book of Turmoil #18202 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Oracle_of_K-Arnon.lua#L40) another, check, later, task, thee · gratitude • SummonItem Glowing Torch #10071 • Faction Oracle of K\`Arnon #402 5 • Faction Oracle of Marud #403 -10 • AddEXP 72900 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04339

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 8 | qglobals\["strongbox"\] ~= nil | delete\_global "strongbox" |

## I04334

**Raotin teawel** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Raotin_teawel.lua)

Empty file. No dialogue inferred.

## I04335

**Sentry Xyrin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Sentry_Xyrin.lua)

NPC candidates 69132

**Inputs** · hail / boat disaster / potion of marr

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Sentry_Xyrin.lua#L15) \[boat disaster\] · Shhhh, inhabited, disaster, island, undead, fight · question |
| event\_say · 16 | e.message:findi("boat disaster") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Sentry_Xyrin.lua#L17) \[Potion of Marr\] · Freeport, Marr, Potion, shipwrecked, returning, destroy, beings, island · hunt |
| event\_say · 18 | e.message:findi("potion of marr") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Sentry_Xyrin.lua#L19) Potion, Marr, Sentries, Passion, Serna, Tasknon, Temple, Freeport, distributed, energetic, created, myself, alert |
| event\_trade · 26 | escort\_stage == 0 and Last of Potion of Marr #12134 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Sentry_Xyrin.lua#L30) Ahhhh, Erollisi, Marr, Serna, Tasknon, Freeport, energized, greatness, bottle, return, undead · request • stop\_timer "depop" • set\_timer "escort\_complete", 360000 • SummonItem Empty Potion of Marr #12135 • Faction Priests of Marr #362 1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • start 62 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 43 | e.wp == 4 | [L44 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Sentry_Xyrin.lua#L44) Long, Marr, live |
| event\_timer · 50 | e.timer == "escort\_complete" and escort\_stage == 1 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Sentry_Xyrin.lua#L54) Erudite, Marr, paladin, battle, thanks, weapon, aided · gratitude • stop\_timer "escort\_complete" • stop\_timer "depop" • depop |
| event\_timer · 59 | e.timer == "depop" and escort\_stage == 0 | stop\_timer "depop" • depop |

## I04336

**Styria Fearnon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Styria_Fearnon.lua)

NPC candidates 69008

**Inputs** · hail / pirates of gunthak / adventurer \| hunt the pirates / sentry xyrin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Styria_Fearnon.lua#L4) \[Pirates of Gunthak\] · Pirates, Gunthak, sometimes, visitors, warriors, lookout, tempted · greeting |
| event\_say · 5 | e.message:findi("pirates of gunthak") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Styria_Fearnon.lua#L6) \[adventurers\] · Pirates, Gunthak, adventurers, commandeer, encounter, stranded, attempt · hunt, question |
| event\_say · 7 | e.message:findi("adventurer") or e.message:findi("hunt the pirates") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Styria_Fearnon.lua#L8) Pirates, Gunthak, Bracers, Erollisi, appreciative, earring, island, leader, nearby · request, directions, gratitude |
| event\_say · 9 | e.message:findi("sentry xyrin") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Styria_Fearnon.lua#L10) Sentry, Xyrin, Freeport, Right, shipwrecked, concerned, returned, drowned, islands · directions, question • unique\_spawn Sentry\_Xyrin · 69132, 0, 0, -7332, -612, 1, 180 |
| event\_trade · 18 | Bracers of Erollisi #13337 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Styria_Fearnon.lua#L19) Bracers, Erollisi, returning, grateful, sisters, return · request, gratitude • SummonItem pool Aviak Feather #13339 \| Conch Shell #13342 \| Fishing Spear #7017 \| Kiola Nut #13340 • Faction Faydarks Champions #246 5 • Faction King Tearis Thex #279 5 • Faction Soldiers of Tunare #310 5 • Faction Clerics of Tunare #226 5 • Faction Crushbone Orcs #234 -10 • AddEXP 250 • GiveCash 0, 5, 5, 0 |
| event\_trade · 29 | Pirate's Earring #13336 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/Styria_Fearnon.lua#L30) payment, pirate, worry, less, work · request • SummonItem pool Aviak Feather #13339 \| Conch Shell #13342 \| Fishing Spear #7017 \| Kiola Nut #13340 • Faction Faydarks Champions #246 5 • Faction King Tearis Thex #279 5 • Faction Soldiers of Tunare #310 5 • Faction Clerics of Tunare #226 5 • Faction Crushbone Orcs #234 -10 • AddEXP 100 • GiveCash 0, 1, 4, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04340

**tainted seafury cyclops** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/tainted_seafury_cyclops.lua)

NPC candidates 69096

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 corrupted\_seafury\_cyclops · 69142, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04325

**Translocator Narrik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/oot/%2523Translocator_Narrik.lua)

Empty file. No dialogue inferred.

