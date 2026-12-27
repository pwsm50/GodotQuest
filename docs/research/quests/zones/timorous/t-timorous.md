# Timorous Deep · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dancing skeleton](#t05352) · [Alrik Farsight](#t05324) · [an Iksar master](#t05353) · [Avatar of Water](#t05325) · [Barrel Barge](#t05326) · [Bloated Belly](#t05327) · [Captains Skiff](#t05328) · [Cursed Traveler](#t05329) · [Dolgin Codslayer](#t05330) · [Draz Nurakk](#t05331) · [Draz Nurakks Image](#t05332) · [Drendico Metalbones](#t05333) · [Faydedar](#t05322) · [Faydedar](#t05334) · [Grandmaster Rinmark](#t05335) · [Island Shuttle](#t05336) · [Jhassad Oceanson](#t05337) · [Lheao](#t05338) · [Maidens Voyage](#t05339) · [Master Rinmark](#t05340) · [Muckskimmer](#t05341) · [Natasha Whitewater](#t05342) · [Omat Vastsea](#t05343) · [player](#t05354) · [Rinmark](#t05344) · [Scout Sihmoj](#t05323) · [Scout Sihmoj](#t05345) · [Shuttle I](#t05346) · [Shuttle II](#t05347) · [Shuttle III](#t05348) · [Shuttle IV](#t05349) · [The Great Oowomp](#t05350) · [Xiblin Fizzlebik](#t05351)

## T05352

**a dancing skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/a_dancing_skeleton.lua)

NPC candidates 96088

**Inputs** · gomoz / talon southpaw / return the hand to cabilis

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("gomoz") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/a_dancing_skeleton.lua#L3) suprise, stops • [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/a_dancing_skeleton.lua#L4) Gomoz, Actually, captured, elements, heading, smelly, most • stop\_timer 10 • stop\_timer 11 • stop\_timer 12 • stop\_timer 100 • set\_timer 100, 40000 |
| event\_say · 10 | e.message:findi("talon southpaw") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/a_dancing_skeleton.lua#L11) \[return the hand to Cabilis\] · Master, Talon, Southpaw, Dead, Off, Maybe, Cabilis, adventurer, elements, returned, special, became · request, directions • stop\_timer 100 • set\_timer 100, 30000 |
| event\_say · 14 | e.message:findi("return the hand to cabilis") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/a_dancing_skeleton.lua#L15) Missing, Within, Taken, similar, torture, myself, return, bones · request • SummonCursorItem hand with one only a thumb #17037 • set\_timer 100, 4000 |
| event\_signal · 22 | e.signal == 5 | [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/a_dancing_skeleton.lua#L24) grudingly, shambles, somewhat, begins, feet • set\_timer 10, 2000 |
| event\_timer · 29 | e.timer == 10 | stop\_timer 10 • set\_timer 11, 2000 • DoAnim 58 |
| event\_timer · 35 | e.timer == 11 | stop\_timer 11 • set\_timer 12, 2000 • DoAnim 45 |
| event\_timer · 41 | e.timer == 12 | stop\_timer 12 • set\_timer 13, 2000 • DoAnim 58 |
| event\_timer · 47 | e.timer == 13 | stop\_timer 13 • set\_timer 100, 2000 • DoAnim 16 |
| event\_timer · 53 | e.timer == 100 | stop\_timer 100 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05324

**Alrik Farsight** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Alrik_Farsight.lua)

NPC candidates 96032

**Inputs** · hail / ancient artifacts / ancient bowl \| ancient type of bowl / take the artifact

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | player:GetFaction(NPC) \< 5 → e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Alrik_Farsight.lua#L7) Fizzlebik, adventurer, artifacts, ancient, myself, search · greeting, question |
| event\_say · 5>8 | player:GetFaction(NPC) \< 5 → e.message:findi("ancient artifacts") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Alrik_Farsight.lua#L9) artifacts, starting, pattern, remains, things |
| event\_say · 5>10 | player:GetFaction(NPC) \< 5 → e.message:findi("ancient bowl") or e.message:findi("ancient type of bowl") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Alrik_Farsight.lua#L11) Interesting, Looks, Part, Felwithe, paraphernalia, enchanters, interested, exploring, artifact · request, trade, question |
| event\_say · 5>12 | player:GetFaction(NPC) \< 5 → e.message:findi("take the artifact") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Alrik_Farsight.lua#L13) Hah, Okay, Farios, Elianos, Felwithe, receipt · request • SummonCursorItem Crushed Pot #20457 |
| event\_say · 16>18 | player:GetFaction(NPC) \> 4 → random == 1 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Alrik_Farsight.lua#L19) Slime, common, didn't, temper, sewer, speak |
| event\_say · 16>20 | player:GetFaction(NPC) \> 4 → random == 2 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Alrik_Farsight.lua#L21) breath · standing, conflict, question |
| event\_say · 16>22 | player:GetFaction(NPC) \> 4 → random == 3 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Alrik_Farsight.lua#L23) Leave, blithering, decide, myself, tongue, wonder · directions, standing, conflict, question |
| event\_trade · 31>32 | player:GetFaction(NPC) \< 5 → Receipt #20474 | [L33 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Alrik_Farsight.lua#L33) Excellent, That's, discovered, answering, searching, artifact, position · question • QuestReward Ancient Pattern #18960 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 42 | e.wp == 8 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Alrik_Farsight.lua#L43) Xib, Still, isn't · question • signal Xiblin\_Fizzlebik · 96035, 1, 30 |
| event\_waypoint\_arrive · 46 | e.wp == 14 | [L47 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Alrik_Farsight.lua#L47) Feels, universe, mumbles, little, grins, place |
| event\_waypoint\_arrive · 49 | inrange == 1 and e.wp \>= 3 and e.wp \<= 10 | signal Xiblin\_Fizzlebik · 96035, 2, 30 |
| event\_signal · - | — | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Alrik_Farsight.lua#L56) Xib · question |
| event\_signal · - | — | signal Xiblin\_Fizzlebik · 96035, 3, 30 |

## T05353

**an Iksar master** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua)

NPC candidates 96002

**Inputs** · hail / master rinmark / talon southpaw / Gomoz / return the hand to Cabilis / assist old Rinmark in completing his rock garden / whistling fists / student / test of patience \| trial of patience

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L4) oblivious, chanting, presence, humming, softly |
| event\_say · 5 | e.message:findi("master rinmark") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L6) meditation, returns, squints, open |
| event\_say · 7 | e.message:findi("talon southpaw") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L8) \[Gomoz / return the hand to Cabilis\] · Norrath, Another, Gomoz, Cabilis, meditation, lightning, finished, traveled, strikes · request, directions |
| event\_say · 9 | e.message:findi("Gomoz") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L10) Disciple, Gomoz, Talon, Southpaw's, Unfortunately, Kurn's, Tower, sciences, mystery, raiders, rumored, studied |
| event\_say · 11 | e.message:findi("return the hand to Cabilis") | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L12) Prove, Combined, allegiance, excavator, brutling, mandible, skulking · standing • SummonCursorItem Tattered Sack from Rinmark #17036 |
| event\_say · 14 | e.message:findi("assist old Rinmark in completing his rock garden") | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L15) Fill, Rile's, coldstone, following, meteorite, petrified, fragment · request, gratitude, trade, conflict • SummonCursorItem Empty Tin Box #17039 |
| event\_say · 17 | e.message:findi("whistling fists") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L18) Whistling, Fists, Supreme, Master, Tynn, Marthor, Trog, Brew, destruction, instruments, consider, flagons, founder |
| event\_say · 19 | e.message:findi("student") and eq.is\_the\_scars\_of\_velious\_enabled() | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L20) Veltar, Whistling, Fists, accompanying, collapsed, delivered, legendary, questing · directions • SummonCursorItem Part of a Large Key #17040 |
| event\_say · 22 | (e.message:findi("test of patience") or e.message:findi("trial of patience")) and eq.is\_the\_shadows\_of\_luclin\_enabled() | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L23) Strike, patience, strategy, finally, insight, gained • unique\_spawn Grandmaster\_Rinmark · 96318, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · 32 | Full Sack for Master #12815 | [L33 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L33) Cabilis, mummified, reunited, wrinkled, within, pouch • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 • QuestReward Iksar Right Hand =\|- #12797 · exp 20000 |
| event\_trade · 37 | A Tin Box #12829 | [L38 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L38) \[assist old Rinmark in completing his rock garden\] · Hmmm, Rinmark, completing, complete, continue, familiar, pebbles · question • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 • QuestReward none · XP 30000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | A Pebble Filled Box #12836 | [L43 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/an_Iksar_master.lua#L43) \[student\] · Alas, celebration, graciously, completed, precious, rescuing · gratitude · variable • Faction Swift Tails #444 20 • Faction Legion of Cabilis #441 10 • QuestReward Shackle of Bronze #4195 · XP 30000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05325

**Avatar of Water** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Avatar_of_Water.lua)

NPC candidates 96086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_trade · 9 | Orb of the Triumvirate #28023 | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Avatar_of_Water.lua#L10) determined, avatar, worthy, takes · standing • QuestReward Water Sprinkler of Nem Ankh #5532 · XP 200000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## T05326

**Barrel Barge** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Barrel_Barge.lua)

NPC candidates 840

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 17 · 14 | e.wp == 49 | MovePC 37, -1185, 1568, -4, 0 |

## T05327

**Bloated Belly** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Bloated_Belly.lua)

NPC candidates 839

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 17 · 14 | e.wp == 65 | MovePC 93, 1589, 4846, -161, 0 |

## T05328

**Captains Skiff** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Captains_Skiff.lua)

NPC candidates 842

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | start 4 |
| callback 15 · 11 | e.wp == 2 | Signal 2 |
| callback 27 · 11 | e.wp == 2 | MovePC 68, 3658, 476, -13, 0 |

## T05329

**Cursed Traveler** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Cursed_Traveler.lua)

NPC candidates 96056

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Cursed_Traveler.lua#L4) direction, immediate, alluding, overtake, overtook |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05330

**Dolgin Codslayer** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Dolgin_Codslayer.lua)

NPC candidates 96018

**Inputs** · hail / beast / faydedar / risk it

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Dolgin_Codslayer.lua#L3) Dangit, Tread, There's, cautiously, lurkin', puddle, scared, ain't |
| event\_say · 4 | e.message:findi("beast") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Dolgin_Codslayer.lua#L5) Aye, Fayde, Fayred, Hrmm, adventurers, countless, assuming, fightin', remember · question |
| event\_say · 6 | e.message:findi("faydedar") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Dolgin_Codslayer.lua#L7) That's, Course, cornered, position, bleedin, critter, suggest · directions, question |
| event\_say · 8 | e.message:findi("risk it") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Dolgin_Codslayer.lua#L9) adventurers, wandering, critters, frogloks, already · standing |
| event\_trade · 15 | Froglok Essence #20696 and player.Class == 6 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Dolgin_Codslayer.lua#L16) What's, Egads, Dolgin, intently, essence, perfect, watches, little · question • QuestReward Froglok Essence #20696 · XP 0 · coin 0c 0s 0g 0p • AddToHateList player, 1 • spawn2 #Faydedar · 96073, 0, 0, -2178, -11745, -0.63, 63 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05331

**Draz Nurakk** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Draz_Nurakk.lua)

NPC candidates 96003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · 6 | e.timer == "depop" | stop\_timer "depop" • depop |
| event\_death\_complete · - | — | spawn2 Draz\_Nurakks\_Image · 96010, 0, 0, 1985, -9170, 10, 0 |
| event\_death\_complete · - | — | spawn2 Draz\_Nurakks\_Image · 96010, 0, 0, 1986, -9204, 10, 0 |
| event\_death\_complete · - | — | spawn2 Draz\_Nurakks\_Image · 96010, 0, 0, 1958, -9204, 10, 0 |
| event\_death\_complete · - | — | spawn2 Draz\_Nurakks\_Image · 96010, 0, 0, 1975, -9218, 10, 0 |
| event\_death\_complete · - | — | spawn2 Draz\_Nurakks\_Image · 96010, 0, 0, 2009, -9214, 11, 0 |
| event\_death\_complete · - | — | spawn2 Draz\_Nurakks\_Image · 96010, 0, 0, 2004, -9181, 10, 0 |

## T05332

**Draz Nurakks Image** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Draz_Nurakks_Image.lua)

NPC candidates 96010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · 6 | e.timer == "depop" | stop\_timer "depop" • depop |

## T05333

**Drendico Metalbones** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Drendico_Metalbones.lua)

NPC candidates 96034

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Drendico_Metalbones.lua#L4) Twisting, Teach, floating, spinning, islands, wonders, horses · request |
| event\_trade · 10 | Symbol of Insanity #20648 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Drendico_Metalbones.lua#L11) Seek, Kazen, Read, Talk, Drendico, gibberish, reagents, shoulder, between, mumbles · request, directions, conflict • QuestReward Journal of Drendico #18086 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 14 | Cloak of Spiroc Feathers #1278 + Eye of Innoruuk #20656 + Slime Blood of Cazic Thule #20655 + Journal of Drendico #18086 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Drendico_Metalbones.lua#L15) Kazen, Drendico, components, amazement, actually, searched, correct · request, directions · variable • QuestReward Prepared Reagent Box #20653 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05322

**Faydedar** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/%23Faydedar.lua)

NPC candidates 96089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | depop 96089 |
| event\_spawn · - | — | MoveTo -1855, -11821, -0.13, -1, true |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05334

**Faydedar** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Faydedar.lua)

NPC candidates 96089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(96073) | depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05335

**Grandmaster Rinmark** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Grandmaster_Rinmark.lua)

NPC candidates 96318

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Depop1", 90000 |
| event\_timer · 7 | e.timer == "Depop1" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Grandmaster_Rinmark.lua#L8) concentration, amount, seems, small, lose • unique\_spawn Master\_Rinmark · 96319, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • stop\_timer "Depop1" • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05336

**Island Shuttle** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Island_Shuttle.lua)

NPC candidates 96075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | start 3 |

## T05337

**Jhassad Oceanson** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Jhassad_Oceanson.lua)

NPC candidates 96074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Orb of Clear Water #28048 + Orb of Frozen Water #28049 + Orb of Vapor #28050 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Jhassad_Oceanson.lua#L5) Jhassad, Oceanson, Orb, Triumvirate, releasing, surrounds, contents, abalone, glowing • [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Jhassad_Oceanson.lua#L6) Avatar, Water, Orb, Triumvirate, Nem, Ankh, Sprinkler, approaches, decided, destiny, wield, hand • QuestReward Orb of the Triumvirate #28023 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn Avatar\_of\_Water · 96086, 21, 0, -1886, -11661, 1, 192 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05338

**Lheao** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Lheao.lua)

NPC candidates 96001

**Inputs** · hail / immortals / responsibility / celestial fists

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Lheao.lua#L3) Hehehe, Its, Heheh, Friend, skittishness, beautiful, everyone, laughing, visitors · gratitude, greeting |
| event\_say · 4 | e.message:findi("immortals") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Lheao.lua#L6) \[responsibility\] · Immortals, Nevermind, Its, responsibility, astonishment, unimaginable, individuals, unimportant · request, directions, question |
| event\_say · 7 | e.message:findi("responsibility") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Lheao.lua#L9) \[Celestial Fists\] · Whistling, Fists, Order, Danls, Celestial, reference, addition, unlikely, charge, master · request · variable |
| event\_say · 10 | e.message:findi("celestial fists") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Lheao.lua#L12) Celestial, Fists, Its, biographical, interesting, standpoint, community, dangerous · directions |
| event\_trade · 19 | Robe of the Whistling Fists #12970 + Danl's Reference #1682 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Lheao.lua#L21) Astonishing, Forgive, responsibility, disatrous, watching, believe, earlier · standing • QuestReward Celestial Fists #1683 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05339

**Maidens Voyage** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Maidens_Voyage.lua)

NPC candidates 838

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 12 | e.wp == 4 | signal Island\_Shuttle · 96075, 1 |
| event\_waypoint\_arrive · 15 | e.wp == 5 | signal Island\_Shuttle · 96075, 2 |
| event\_waypoint\_arrive · 17 | e.wp == 17 | signal Shuttle\_I · 846, 1 • signal Shuttle\_II · 847, 1 • signal Shuttle\_III · 848, 1 • signal Shuttle\_IV · 849, 1 |
| callback 26 · 23 | e.wp == 30 | Signal 1 |
| callback 44 · 23 | e.wp == 30 | MovePC 84, 4421, -5685, -67, 0 |
| event\_waypoint\_depart · 58 | e.wp == 5 | signal Glisse\_Bluesea · 68236, 2 |

## T05340

**Master Rinmark** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Master_Rinmark.lua)

NPC candidates 96319

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Depop2", 90000 |
| event\_timer · 7 | e.timer == "Depop2" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Master_Rinmark.lua#L8) thoughts, horizon, stares, lost • unique\_spawn Rinmark · 96320, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • stop\_timer "Depop2" • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05341

**Muckskimmer** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Muckskimmer.lua)

NPC candidates 841

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 17 · 14 | e.wp == 49 | MovePC 37, -1185, 1568, -4, 0 |

## T05342

**Natasha Whitewater** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Natasha_Whitewater.lua)

NPC candidates 96080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "NatashaDepop", 600000 |
| event\_timer · 7 | e.timer == "NatashaDepop" | depop |
| event\_trade · 14 | Lord Gimblox's Signet Ring #28018 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Natasha_Whitewater.lua#L15) Triumvirate, However, Plasmatic, Priesthood, Norrath, Iksar, Chardok, Ixilblat, Fer, Naxot, Deepwater, Burning, Woods, Sceptre · request, gratitude · variable • QuestReward Ornate Sea Shell #28056 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_trade · 18 | Message to Natasha #28052 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Natasha_Whitewater.lua#L19) Priestess, Naxot, Ixiblat, Norrath, Naxot's, Triumvirate, Zordak, Ragefire, enchantments, background, delivering, reflection, sacrificed · request, directions, gratitude • QuestReward Shimmering Pearl #28054 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05343

**Omat Vastsea** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Omat_Vastsea.lua)

NPC candidates 96033

**Inputs** · hail / Triumvirate / Fennin Ro / plasmatic priesthood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Omat_Vastsea.lua#L3) High, Priest, Omat, Vastsea, Triumvirate, missionaries, expecting, foretold, solitude, arrival · variable |
| event\_say · 4 | e.message:findi("Triumvirate") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Omat_Vastsea.lua#L5) Triumvirate, Water, Tarew, Marr, Povar, Norrath, Tyrant, Fire, Fennin, missionaries, divinatory, devotion, formless, mistress |
| event\_say · 6 | e.message:findi("Fennin Ro") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Omat_Vastsea.lua#L7) Tyrant, Fire, Fennin, Triumvirate, Oasis, Marr, Lifire, River, Plasmatic, Priesthood, replenished, surrounding, maintained, themselves |
| event\_say · 8 | e.message:findi("plasmatic priesthood") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Omat_Vastsea.lua#L9) Plasmatic, Priesthood, Tyrant, Fire, fanaticism, importance, worshipers, forgotten, lifeless |
| event\_trade · 16 | Ornate Sea Shell #28047 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Omat_Vastsea.lua#L17) Natasha's, Riptide, Plasmatic, Priesthood, Riptides, Fire, Peak, Although, Lord, Gimblox, Temple, Solusek, Locate, Priest · request, question • QuestReward Coral Statue of Tarew #28051 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 19 | Blood Soaked Plasmatic Priest Robe #1299 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Omat_Vastsea.lua#L20) Lord, Gimblox, Plasmatic, Priest, Riptides, Priestess, Natasha, Gimblox's, responsibility, advancement, incursion, faithful, yourself · hunt • QuestReward Orb of Frozen Water #28049 · XP 100000 · coin 0c 0s 0g 0p • unique\_spawn Natasha\_Whitewater · 96080, 0, 0, -2198, -11601, 76, 192 |
| event\_trade · 23 | A Singed Scroll #18170 + Sceptre of Ixiblat Fer #28017 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Omat_Vastsea.lua#L24) Ixiblat, Fer, Plasmatic, Priesthood, Fennin, Zordak, Ragefire, Iksar, High, Priest, Orb, Triumvirate, abominations, divinations · request, directions • QuestReward Orb of Clear Water #28048 · XP 100000 · coin 0c 0s 0g 0p • unique\_spawn Natasha\_Whitewater · 96080, 0, 0, -2198, -11601, 76, 192 |
| event\_trade · 27 | Zordak Ragefire's Heart #28019 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Omat_Vastsea.lua#L28) Zordak, Ragefire, Zordakalicus, Triumvirate, Jhassad, Oceanson, Orb, Plane, Water, Present, Avatar, represents, unraveled, attempts • QuestReward Orb of Vapor #28050 · XP 100000 · coin 0c 0s 0g 0p • unique\_spawn Jhassad\_Oceanson · 96074, 0, 0, -1781, -11959, 14.3, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05354

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/player.lua)

See the source for control flow or shared behavior.

## T05344

**Rinmark** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Rinmark.lua)

NPC candidates 96320

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Depop3", 90000 |
| event\_timer · - | — | depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05323

**Scout Sihmoj** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/%23Scout_Sihmoj.lua)

NPC candidates 96000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 5400000 |
| event\_timer · 6 | e.timer == "depop" | depop |
| event\_trade · 14 | Sack of Broken Glass #9047 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/%23Scout_Sihmoj.lua#L15) Elder, Dumul, comprehension, creature, explain, beyond, return · request, question • QuestReward Sack of Broken Glass #9048 · XP 0 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05345

**Scout Sihmoj** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Scout_Sihmoj.lua)

NPC candidates 96000

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Scout_Sihmoj.lua#L3) Seal, Elder, Dumul, situation, friend, brief, show · greeting |
| event\_trade · 9 | Seal of Elder Dumul #9045 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Scout_Sihmoj.lua#L10) magic-user, building, surprise, capable, staying • QuestReward Black Silk Sack #17360 · XP 0 · coin 0c 0s 0g 0p • spawn2 Draz\_Nurakk · 96003, 0, 0, 1988, -9203, 10, 0 • unique\_spawn #Scout\_Sihmoj · 96011, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05346

**Shuttle I** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Shuttle_I.lua)

NPC candidates 846

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 9 | e.signal == 1 | start 16 |
| event\_waypoint\_arrive · 18 | e.gridid == 16 and e.wp == 3 | spawn\_condition "butcher", 3, 1 • spawn\_condition "timorous", 5, 0 |
| callback 23 · 18 | e.gridid == 16 and e.wp == 3 | Signal 2 |
| callback 41 · 18 | e.gridid == 16 and e.wp == 3 | MovePC 68, 3595, 491, 19, 0 |

## T05347

**Shuttle II** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Shuttle_II.lua)

NPC candidates 847

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 9 | e.signal == 1 | start 17 |
| event\_waypoint\_arrive · 18 | e.gridid == 17 and e.wp == 8 | spawn\_condition "butcher", 4, 1 • spawn\_condition "timorous", 6, 0 |
| callback 23 · 18 | e.gridid == 17 and e.wp == 8 | Signal 3 |
| callback 41 · 18 | e.gridid == 17 and e.wp == 8 | MovePC 68, 3595, 452, 19, 0 |

## T05348

**Shuttle III** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Shuttle_III.lua)

NPC candidates 848

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 9 | e.signal == 1 | start 18 |
| event\_waypoint\_arrive · 18 | e.gridid == 18 and e.wp == 9 | spawn\_condition "butcher", 5, 1 • spawn\_condition "timorous", 7, 0 |
| callback 23 · 18 | e.gridid == 18 and e.wp == 9 | Signal 4 |
| callback 41 · 18 | e.gridid == 18 and e.wp == 9 | MovePC 68, 3595, 413, 19, 0 |

## T05349

**Shuttle IV** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Shuttle_IV.lua)

NPC candidates 849

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 9 | e.signal == 1 | start 19 |
| event\_waypoint\_arrive · 18 | e.gridid == 19 and e.wp == 4 | spawn\_condition "butcher", 6, 1 • spawn\_condition "timorous", 8, 0 |
| callback 23 · 18 | e.gridid == 19 and e.wp == 4 | Signal 5 |
| callback 41 · 18 | e.gridid == 19 and e.wp == 4 | MovePC 68, 3595, 530, 19, 0 |

## T05350

**The Great Oowomp** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/The_Great_Oowomp.lua)

NPC candidates 96004

**Inputs** · hail / see the dancing skeleton / McMerin clan / gather components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/The_Great_Oowomp.lua#L4) \[see the dancing skeleton\] · Oowomp, tap-dancing, adventurer, clattering, powerfull, gestures · request • DoAnim 43 |
| event\_say · 6 | e.message:findi("see the dancing skeleton") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/The_Great_Oowomp.lua#L7) \[McMerin clan\] · Oowomp, Norrath, twinkling, skeleton, implies, mcmerin, perform · trade • DoAnim 49 |
| event\_say · 9 | e.message:findi("McMerin clan") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/The_Great_Oowomp.lua#L10) \[help gather components\] · Clan, North, Feast, components, mcmerin's, communed, allowed, learned · request, directions • DoAnim 48 |
| event\_say · 12 | e.message:findi("gather components") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/The_Great_Oowomp.lua#L13) Actually, Kunark, Ghiosk, Yun, Bath, Obulus, Feast, gathering, mcmerin's, crushed, diamond, touched · request, directions • DoAnim 65 |
| event\_trade · 20 | gold 5 | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/The_Great_Oowomp.lua#L21) Tink, Gaze, Allakabam, oversized, arcane, awsome, flings, neatly · trade · variable • unique\_spawn a\_dancing\_skeleton · 96088, 0, 0, 3122.8, 5725.2, 7.9, 13.0 • set\_timer "dance", 3000 |
| event\_trade · 24 | Strange Ochre Clay #12942 + Crushed Diamonds #12945 + Yun Shaman Powder #12944 + Greyish Bone Chips #12943 | [L25 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/The_Great_Oowomp.lua#L25) Grand, Feast, Scribe, mcmerin's, trembles, begins, ground, secret • QuestReward Spell: Cannibalize II #12941 · XP 45000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 32 | e.timer == "dance" | signal a\_dancing\_skeleton · 96088, 5, 0 • stop\_timer "dance" |

## T05351

**Xiblin Fizzlebik** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Xiblin_Fizzlebik.lua)

NPC candidates 96035

**Inputs** · hail / Jarsath tribe / looking for / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "sit", 10000 |
| event\_timer · 7 | e.timer == "sit" | SetAppearance 1 |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Xiblin_Fizzlebik.lua#L14) \[Jarsath tribe\] · Xiblin, Fizzlebik, Anon, Iksar, Jarsath, archeologist, artifacts, currently, historian, anything · request, greeting · variable |
| event\_say · 15 | e.message:findi("Jarsath tribe") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Xiblin_Fizzlebik.lua#L16) Iksar, Kunark, Jarsath, Often, cannibalistic, significance, co-existed, excavating, structures · directions |
| event\_say · 17 | e.message:findi("looking for") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Xiblin_Fizzlebik.lua#L18) Jarsath, Salthir, Iksar, Sebilis, Kunark, specifically, represented, continent, medallion, searching · question |
| event\_say · 19 | e.message:findi("help") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Xiblin_Fizzlebik.lua#L20) Jarsath, medallion, together, learned, regions, hidden · request, directions |
| event\_trade · - | — | [L26 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Xiblin_Fizzlebik.lua#L26) medallion, rest · question |
| event\_trade · 28 | Piece of a medallion #19959 + Piece of a medallion #19960 + Piece of a medallion #19961 | [L29 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Xiblin_Fizzlebik.lua#L29) Wow, You've, medallion, suddenly, together, strange, tinkers • QuestReward Medallion of the Jarsath #19954 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 36 | e.signal == 1 | [L37 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Xiblin_Fizzlebik.lua#L37) resignation, annoyance, continues, obvious, sighs |
| event\_signal · 39 | e.signal == 2 | [L40 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Xiblin_Fizzlebik.lua#L40) Yeah, anything, mutters, goblin, headed, moron • signal Alrik\_Farsight · 96032, 30 |
| event\_signal · 43 | e.signal == 3 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/timorous/Xiblin_Fizzlebik.lua#L44) anything, getting, didn't, island, dirt |

