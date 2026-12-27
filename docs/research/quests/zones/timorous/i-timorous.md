# Timorous Deep · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[#](#i07260) · [# 4](#i07261) · [8](#i07262) · [a dancing skeleton](#i07281) · [Alrik Farsight](#i07263) · [an Iksar master](#i07282) · [Avatar of Water](#i07264) · [Cursed Traveler](#i07265) · [Dolgin Codslayer](#i07266) · [Draz Nurakk](#i07267) · [Drendico Metalbones](#i07268) · [Faydedar](#i07258) · [Faydedar](#i07269) · [Grandmaster Rinmark](#i07270) · [Jhassad Oceanson](#i07271) · [Lheao](#i07272) · [Master Rinmark](#i07273) · [Natasha Whitewater](#i07274) · [Omat Vastsea](#i07275) · [player](#i07283) · [Rinmark](#i07276) · [Scout Sihmoj](#i07277) · [Silithis Sisnta](#i07278) · [The Great Oowomp](#i07279) · [Translocator Deela](#i07259) · [Xiblin Fizzlebik](#i07280)

## I07260

**#** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/%2523_%2523.lua)

NPC candidates 96300

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 35, x + 35, y - 35, y + 35 |

## I07261

**# 4** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/%2523_%2523_4.lua)

NPC candidates 96314

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 65, x + 65, y - 65, y + 65 |

## I07262

**8** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/%2523_8_.lua)

NPC candidates 96315

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 65, x + 65, y - 65, y + 65 |

## I07281

**a dancing skeleton** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/a_dancing_skeleton.lua)

NPC candidates 96088

**Inputs** · hail / gomoz / talon southpaw / return the hand to cabilis

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/a_dancing_skeleton.lua#L7) Teedle, clatter, created, begins, cloud, dance • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/a_dancing_skeleton.lua#L8) skeleton, dancing • [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/a_dancing_skeleton.lua#L9) Dancing |
| event\_say · 10 | e.message:findi("gomoz") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/a_dancing_skeleton.lua#L11) suprise, stops • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/a_dancing_skeleton.lua#L12) Gomoz, Actually, captured, elements, heading, smelly, most • stop\_timer "10" • stop\_timer "11" • stop\_timer "12" • stop\_timer "100" • set\_timer "100", 40000 |
| event\_say · 18 | e.message:findi("talon southpaw") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/a_dancing_skeleton.lua#L19) \[return the hand to Cabilis\] · Master, Talon, Southpaw, Dead, Off, Maybe, Cabilis, adventurer, elements, returned, special, became · request, directions • stop\_timer "100" • set\_timer "100", 30000 |
| event\_say · 22 | e.message:findi("return the hand to cabilis") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/a_dancing_skeleton.lua#L23) Missing, Within, Taken, similar, torture, myself, return, bones · request • SummonItem Hand With Only a Thumb #17037 • set\_timer "100", 4000 |
| event\_signal · 30 | e.signal == 5 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/a_dancing_skeleton.lua#L32) grudingly, shambles, somewhat, begins, feet • set\_timer "10", 2000 |
| event\_timer · 37 | e.timer == "10" | stop\_timer "10" • set\_timer "11", 2000 • DoAnim 58 |
| event\_timer · 41 | e.timer == "11" | stop\_timer "11" • set\_timer "12", 2000 • DoAnim 45 |
| event\_timer · 45 | e.timer == "12" | stop\_timer "12" • set\_timer "13", 2000 • DoAnim 58 |
| event\_timer · 49 | e.timer == "13" | stop\_timer "13" • set\_timer "100", 2000 • DoAnim 16 |
| event\_timer · 53 | e.timer == "100" | stop\_timer "100" • depop\_with\_timer |

## I07263

**Alrik Farsight** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Alrik_Farsight.lua)

NPC candidates 96032

**Inputs** · hail / artifacts / ancient bowl \| ancient type of bowl / take the artifact

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Alrik_Farsight.lua#L8) Fizzlebik, adventurer, artifacts, ancient, myself, search · greeting, question |
| event\_say · 9 | e.message:findi("artifacts") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Alrik_Farsight.lua#L10) artifacts, starting, pattern, remains, things |
| event\_say · 11 | e.message:findi("ancient bowl") or e.message:findi("ancient type of bowl") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Alrik_Farsight.lua#L12) Interesting, Looks, Part, Felwithe, paraphernalia, enchanters, interested, exploring, artifact · request, trade, question |
| event\_say · 13 | e.message:findi("take the artifact") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Alrik_Farsight.lua#L14) Hah, Okay, Farios, Elianos, Felwithe, receipt · request • SummonItem Crushed Pot #20457 |
| event\_trade · 21 | Receipt #20474 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Alrik_Farsight.lua#L22) happily, grins • SummonItem Ancient Pattern #18960 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07282

**an Iksar master** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua)

NPC candidates 96002

**Inputs** · hail / master rinmark / talon southpaw / Gomoz / return the hand to Cabilis / assist old Rinmark in completing his rock garden / student / test of patience / whistling fists

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| monk\_faction · - | — | Faction Swift Tails #444 20 |
| monk\_faction · - | — | Faction Legion of Cabilis #441 10 |
| event\_say · 11 | e.message:findi("hail") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua#L12) oblivious, chanting, presence, humming, softly |
| event\_say · 13 | e.message:findi("master rinmark") | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua#L14) meditation, returns, squints, open |
| event\_say · 15 | e.message:findi("talon southpaw") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua#L16) \[Gomoz / return the hand to Cabilis\] · Norrath, Another, Gomoz, Cabilis, meditation, lightning, finished, traveled, strikes · request, directions |
| event\_say · 17 | e.message:findi("Gomoz") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua#L18) Disciple, Gomoz, Talon, Southpaw's, Unfortunately, Kurn's, Tower, sciences, mystery, raiders, rumored, studied |
| event\_say · 19 | e.message:findi("return the hand to Cabilis") | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua#L20) Prove, Combined, allegiance, excavator, brutling, mandible, skulking · standing • SummonItem Tattered Sack from Rinmark #17036 |
| event\_say · 22 | e.message:findi("assist old Rinmark in completing his rock garden") | [L23 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua#L23) Fill, Rile's, coldstone, following, meteorite, petrified, fragment · request, gratitude, trade, conflict • SummonItem Empty Tin Box #17039 |
| event\_say · 25 | e.message:findi("student") | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua#L26) Veltar, Whistling, Fists, accompanying, collapsed, delivered, legendary, questing · directions • SummonItem Part of a Large Key #17040 |
| event\_say · 29 | false and e.message:findi("test of patience") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua#L30) Strike, patience, strategy, finally, insight, gained • spawn2 Grandmaster\_Rinmark · 96318, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_say · 33 | e.message:findi("whistling fists") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua#L34) Whistling, Fists, Supreme, Master, Tynn, Marthor, Trog, Brew, destruction, instruments, consider, flagons, founder |
| event\_trade · 40 | Full Sack for Master #12815 | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua#L41) Cabilis, mummified, reunited, wrinkled, within, pouch • SummonItem Iksar Right Hand '=\\\|-' #12797 • AddEXP 20000 • monk\_faction monk\_faction e |
| event\_trade · 46 | Tin Box #12829 | [L47 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua#L47) \[assist old Rinmark in completing his rock garden\] · Hmmm, Rinmark, completing, complete, continue, familiar, pebbles · question • AddEXP 30000 • monk\_faction monk\_faction e |
| event\_trade · 51 | Pebble Filled Box #12836 | [L52 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/an_Iksar_master.lua#L52) \[student\] · Alas, celebration, graciously, completed, precious, rescuing · gratitude · variable • SummonItem Shackle of Bronze #4195 • AddEXP 30000 • monk\_faction monk\_faction e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07264

**Avatar of Water** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Avatar_of_Water.lua)

NPC candidates 96086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Orb of the Triumvirate #28023 | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Avatar_of_Water.lua#L9) determined, avatar, worthy, takes · standing • SummonItem Water Sprinkler of Nem Ankh #5532 • AddEXP 200000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07265

**Cursed Traveler** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Cursed_Traveler.lua)

NPC candidates 96056

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Cursed_Traveler.lua#L6) direction, immediate, alluding, overtake, overtook |

## I07266

**Dolgin Codslayer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Dolgin_Codslayer.lua)

NPC candidates 96018

**Inputs** · hail / a beast / Faydedar / i will risk it

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Dolgin_Codslayer.lua#L8) Dangit, Tread, There's, cautiously, friendly, lurkin', friend, puddle |
| event\_say · 9 | e.message:findi("a beast") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Dolgin_Codslayer.lua#L10) Aye, Fayde, Fayred, Hrmm, adventurers, countless, assuming, fightin', remember · question |
| event\_say · 11 | e.message:findi("Faydedar") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Dolgin_Codslayer.lua#L12) That's, Course, cornered, position, bleedin, critter, legends · directions, question |
| event\_say · 13 | e.message:findi("i will risk it") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Dolgin_Codslayer.lua#L14) adventurers, wandering, frogloks, chasin', essence |
| event\_trade · 20 | Froglok Essence #20696 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Dolgin_Codslayer.lua#L21) What's, Egads, Dolgin, intently, essence, perfect, watches, little · question • SummonItem Froglok Essence #20696 • spawn2 #Faydedar · 96073, 0, 0, -2178, -11745, -0.63, 126 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07267

**Draz Nurakk** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Draz_Nurakk.lua)

NPC candidates 157116, 96321

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Draz\_Nurakks\_Image · 96322, 0, 0, 1988, -9203, 10, 0 |
| event\_death\_complete · - | — | spawn2 Draz\_Nurakks\_Image · 96322, 0, 0, 1995, -9219, 10, 0 |
| event\_death\_complete · - | — | spawn2 Draz\_Nurakks\_Image · 96322, 0, 0, 2013, -9198, 10, 0 |
| event\_death\_complete · - | — | spawn2 Draz\_Nurakks\_Image · 96322, 0, 0, 1990, -9179, 10, 0 |
| event\_death\_complete · - | — | spawn2 Draz\_Nurakks\_Image · 96322, 0, 0, 1965, -9202, 11, 0 |
| event\_death\_complete · - | — | spawn2 Draz\_Nurakks\_Image · 96322, 0, 0, 2001, -9181, 10, 0 |

## I07268

**Drendico Metalbones** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Drendico_Metalbones.lua)

NPC candidates 96034

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Drendico_Metalbones.lua#L8) Twisting, Teach, floating, spinning, islands, wonders, horses · request |
| event\_trade · 14 | Symbol of Insanity #20648 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Drendico_Metalbones.lua#L15) reagents, shoulder, throws, three, book · request • AddEXP 1000 • SummonItem Journal of Drendico #18086 |
| event\_trade · 19 | Cloak of Spiroc Feathers #1278 + Eye of Innoruuk #20656 + Slime Blood of Cazic-Thule #20655 + Journal of Drendico #18086 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Drendico_Metalbones.lua#L20) Kazen, components, fiddles, quickly, return, hands · request • SummonItem Prepared Reagent Box #20653 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07258

**Faydedar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/%2523Faydedar.lua)

NPC candidates 96089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | depop 96089 |
| event\_spawn · - | — | MoveTo -1855, -11821, -0.13 |

## I07269

**Faydedar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Faydedar.lua)

NPC candidates 96089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 5 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(96073) | depop |

## I07270

**Grandmaster Rinmark** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Grandmaster_Rinmark.lua)

NPC candidates 96318

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Depop1", 90000 |
| event\_timer · 12 | e.timer == "Depop1" | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Grandmaster_Rinmark.lua#L13) concentration, amount, seems, small, lose • spawn2 Master\_Rinmark · 96319, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • stop\_timer "Depop1" • depop |
| event\_combat · 21 | e.joined | stop\_timer "Depop1" |
| event\_combat · 23 | otherwise | set\_timer "Depop1", 90000 |

## I07271

**Jhassad Oceanson** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Jhassad_Oceanson.lua)

NPC candidates 96074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Orb of Clear Water #28048 + Orb of Frozen Water #28049 + Orb of Vapor #28050 | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Jhassad_Oceanson.lua#L9) surrounds, abalone, resting, kneels, places • [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Jhassad_Oceanson.lua#L10) Avatar, Water, Orb, Triumvirate, Nem, Ankh, Sprinkler, approaches, decided, destiny, wield, hand • SummonItem Orb of the Triumvirate #28023 • unique\_spawn Avatar\_of\_Water · 96086, 21, 0, -1886, -11661, 1, 384 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07272

**Lheao** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Lheao.lua)

NPC candidates 96001

**Inputs** · hail / i have found the book of immortals \| found \| immortals / responsibility / celestial fists

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Lheao.lua#L8) skittishness, laughing, begins, jumps, voice • [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Lheao.lua#L9) Hehehe, Heheh, beautiful, everyone, visitors, telling, friend · gratitude, greeting |
| event\_say · 10 | e.message:findi("i have found the book of immortals") or (e.message:findi("found") and e.message:findi("immortals")) | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Lheao.lua#L11) astonishment, looks, eyes, wide • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Lheao.lua#L12) \[take this responsibility\] · Immortals, Its, responsibility, unimaginable, individuals, unimportant, immortals' · request, directions, question |
| event\_say · 13 | e.message:findi("responsibility") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Lheao.lua#L14) Whistling, Fists, Order, Unless, Danl's, Celestial, reference, addition, charge, master, member · request · variable |
| event\_say · 15 | e.message:findi("celestial fists") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Lheao.lua#L16) Celestial, Fists, Its, biographical, interesting, standpoint, community, dangerous · hunt, directions |
| event\_trade · 22 | Robe of the Whistling Fists #12970 + Danl's Reference #1682 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Lheao.lua#L23) Astonishing, Forgive, responsibility, disastrous, watching, believe, earlier · standing • SummonItem Celestial Fists #1683 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07273

**Master Rinmark** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Master_Rinmark.lua)

NPC candidates 96319

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Depop2", 90000 |
| event\_combat · 12 | e.joined | stop\_timer "Depop2" |
| event\_combat · 14 | otherwise | set\_timer "Depop2", 90000 |
| event\_timer · 20 | e.timer == "Depop2" | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Master_Rinmark.lua#L21) thoughts, horizon, stares, lost • spawn2 Rinmark · 96320, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • stop\_timer "Depop2" • depop |

## I07274

**Natasha Whitewater** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Natasha_Whitewater.lua)

NPC candidates 52079, 96080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "NatashaDepop", 300000 |
| event\_timer · 11 | e.timer == "NatashaDepop" | depop |
| event\_trade · 19 | Lord Gimblox's Signet Ring #28018 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Natasha_Whitewater.lua#L21) Triumvirate, However, Plasmatic, Priesthood, Norrath, Iksar, Chardok, Ixilblat, Fer, Naxot, Deepwater, Burning, Woods, Sceptre · request, gratitude · variable • SummonItem Ornate Sea Shell #28056 • depop |
| event\_trade · 26 | Message to Natasha #28052 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Natasha_Whitewater.lua#L28) Priestess, Naxot, Ixiblat, Norrath, Naxot's, Triumvirate, Zordak, Ragefire, enchantments, background, delivering, reflection, sacrificed · request, directions, gratitude • SummonItem Shimmering Pearl #28054 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07275

**Omat Vastsea** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Omat_Vastsea.lua)

NPC candidates 96033

**Inputs** · hail / Triumvirate / Fennin Ro / plasmatic priesthood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Omat_Vastsea.lua#L8) High, Priest, Omat, Vastsea, Triumvirate, missionaries, expecting, foretold, solitude, arrival · variable |
| event\_say · 9 | e.message:findi("Triumvirate") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Omat_Vastsea.lua#L10) Triumvirate, Water, Tarew, Marr, Povar, e'ci |
| event\_say · 11 | e.message:findi("Fennin Ro") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Omat_Vastsea.lua#L12) Tyrant, Fire, Fennin, merciless, forms, lord |
| event\_say · 13 | e.message:findi("plasmatic priesthood") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Omat_Vastsea.lua#L14) Plasmatic, Priesthood, Tyrant, Fire, worshipers |
| event\_trade · 20 | Ornate Sea Shell #28047 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Omat_Vastsea.lua#L21) Natasha's, Locate, Plasmatic, Priest, eliminate, friend, hinder, powers, statue · request, question • SummonItem Coral Statue of Tarew #28051 |
| event\_trade · 23 | Blood Soaked Plasmatic Priest Robe #1299 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Omat_Vastsea.lua#L24) Priestess, Natasha, Lord, Gimblox's, responsibility, yourself, actions, willing, awaits • SummonItem Orb of Frozen Water #28049 • AddEXP 100000 • unique\_spawn Natasha\_Whitewater · 96080, 0, 0, -2198, -11601, 76, 0 |
| event\_trade · 28 | Singed Scroll #18170 + Sceptre of Ixiblat Fer #28017 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Omat_Vastsea.lua#L29) Ixiblat, Fer, Seek, Zordak, Ragefire, elemental, commend, success, heart, fire · request, directions • SummonItem Orb of Clear Water #28048 • AddEXP 100000 • unique\_spawn Natasha\_Whitewater · 96080, 0, 0, -2198, -11601, 76, 0 |
| event\_trade · 33 | Zordak Ragefire's Heart #28019 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Omat_Vastsea.lua#L34) Jhassad, Oceanson, Orb, Triumvirate, Plane, Water, perform, avatar, awaits, ritual, single • SummonItem Orb of Vapor #28050 • AddEXP 100000 • unique\_spawn Jhassad\_Oceanson · 96074, 0, 0, -1781, -11959, 14.3, 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07283

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 4>6>7 | e.item.ID == 56014 and e.corpse.NPCTypeID == 96368 → qglobals\["cleric20"\] ~= nil and qglobals\["cleric20"\] \>= "3" → qglobals\["cleric20\_td\_chest"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "cleric20\_td\_chest", "1", 5, "F" |

## I07276

**Rinmark** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Rinmark.lua)

NPC candidates 96320

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Depop3", 90000 |
| event\_combat · 12 | e.joined | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Rinmark.lua#L14) Show, training, correct, timing, wasted, begin • stop\_timer "Depop3" |
| event\_combat · 15 | otherwise | set\_timer "Depop3", 90000 |
| event\_timer · 21 | e.timer == "Depop3" | stop\_timer "Depop3" • depop |
| event\_death\_complete · - | — | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Rinmark.lua#L28) Cazic, Thule, ability, strong, serve |

## I07277

**Scout Sihmoj** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Scout_Sihmoj.lua)

NPC candidates 96078

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Scout_Sihmoj.lua#L9) Seal, Elder, Dumul, situation, friend, brief, show · greeting |
| event\_trade · 15 | Seal of Elder Dumul #9045 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Scout_Sihmoj.lua#L16) magic-user, building, surprise, capable, staying • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Scout_Sihmoj.lua#L17) dispatched, evidence, direct, finish, watch · request • SummonItem Black Silk Sack #17360 • spawn2 Draz\_Nurakk · 96321, 0, 0, 1988, -9203, 10, 0 |
| event\_trade · 20 | Sack of Broken Glass #9047 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Scout_Sihmoj.lua#L21) Elder, Dumul, comprehension, creature, explain, beyond, return · request, question • SummonItem Sack of Broken Glass #9048 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07278

**Silithis Sisnta** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Silithis_Sisnta.lua)

NPC candidates 96362

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → qglobals\["shadowknight\_epic"\] == "6" | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Silithis_Sisnta.lua#L5) furiously, hisses • SetLevel 66 • AddToHateList player, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07279

**The Great Oowomp** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/The_Great_Oowomp.lua)

NPC candidates 96004

**Inputs** · hail / see the dancing skeleton / McMerin clan / help gather components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/The_Great_Oowomp.lua#L7) gestures, powerful, casting, spell • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/The_Great_Oowomp.lua#L8) \[see the dancing skeleton\] · Oowomp, tap-dancing, adventurer, clattering, powerfull, operatic · request |
| event\_say · 9 | e.message:findi("see the dancing skeleton") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/The_Great_Oowomp.lua#L10) \[McMerin clan\] · Oowomp, Norrath, twinkling, skeleton, implies, mcmerin, perform · trade |
| event\_say · 11 | e.message:findi("McMerin clan") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/The_Great_Oowomp.lua#L12) \[help gather components\] · Clan, North, Feast, components, mcmerin's, communed, allowed, learned · request, directions |
| event\_say · 13 | e.message:findi("help gather components") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/The_Great_Oowomp.lua#L14) Actually, Kunark, Ghiosk, Yun, Bath, Obulus, Feast, gathering, mcmerin's, crushed, diamond, touched · request, directions |
| pay\_for\_skeleton · 29 | change \> 0 | GiveCash cp, sp, gp, pp |
| event\_trade · 41 | pay\_for\_skeleton(e, item\_lib) | [L42 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/The_Great_Oowomp.lua#L42) Tink, oversized, flings, neatly, coins, pouch · trade • [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/The_Great_Oowomp.lua#L43) Gaze, Allakabam, arcane, awsome, powers, power • spawn2 a\_dancing\_skeleton · 96088, 0, 0, 3122.8, 5725.2, 7.9, 13.0 • set\_timer "1", 3000 |
| event\_trade · 46 | Strange Ochre Clay #12942 + Crushed Diamonds #12945 + Yun Shaman Powder #12944 + Greyish Bone Chips #12943 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/The_Great_Oowomp.lua#L47) Feast, components, mcmerin's, priceless, gathered, promised • SummonItem Spell: Cannibalize II #12941 • AddEXP 45000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 55 | e.timer == "1" | signal a\_dancing\_skeleton · 96088, 5 • stop\_timer "1" |

## I07259

**Translocator Deela** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/%2523Translocator_Deela.lua)

Empty file. No dialogue inferred.

## I07280

**Xiblin Fizzlebik** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Xiblin_Fizzlebik.lua)

NPC candidates 96035

**Inputs** · hail / Jarsath tribe / looking for / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "sit", 10000 |
| event\_timer · 10 | e.timer == "sit" | SetAppearance 1 |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Xiblin_Fizzlebik.lua#L17) \[Jarsath tribe\] · Xiblin, Fizzlebik, Anon, Iksar, Jarsath, archeologist, artifacts, currently, historian, anything · request, greeting · variable |
| event\_say · 18 | e.message:findi("Jarsath tribe") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Xiblin_Fizzlebik.lua#L19) Iksar, Kunark, Jarsath, Often, cannibalistic, significance, co-existed, excavating, structures · directions |
| event\_say · 20 | e.message:findi("looking for") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Xiblin_Fizzlebik.lua#L21) Jarsath, Salthir, Iksar, Sebilis, Kunark, specifically, represented, continent, medallion, searching · question |
| event\_say · 22 | e.message:findi("help") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Xiblin_Fizzlebik.lua#L23) Jarsath, medallion, together, learned, regions, hidden · request, directions |
| event\_trade · 29 | Piece of a medallion #19959 + Piece of a medallion #19960 + Piece of a medallion #19961 | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Xiblin_Fizzlebik.lua#L30) Wow, You've, medallion, suddenly, together, strange, tinkers • SummonItem Medallion of the Jarsath #19954 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 38 | e.signal == 1 | [L39 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Xiblin_Fizzlebik.lua#L39) resignation, annoyance, continues, obvious, sighs |
| event\_signal · 40 | e.signal == 2 | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Xiblin_Fizzlebik.lua#L41) Yeah, anything, mutters, goblin, headed, moron • signal Alrik\_Farsight · 96032, 30 |
| event\_signal · 43 | e.signal == 3 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/timorous/Xiblin_Fizzlebik.lua#L44) anything, getting, didn't, island, dirt |

