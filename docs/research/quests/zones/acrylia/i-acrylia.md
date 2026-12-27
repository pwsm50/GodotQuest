# Acrylia Caverns · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a diseased grimling](#i00246) · [a diseased grimling](#i00250) · [a sacrifice](#i00256) · [A Spell Jammer](#i00251) · [A Spiritual Arcanist](#i00247) · [A Spiritual Arcanist](#i00248) · [Defiled Minion](#i00252) · [EvInvis](#i00241) · [Khati Sha the Twisted](#i00253) · [player](#i00257) · [Raidman](#i00242) · [Spiritist Andro Shimi](#i00254) · [Spiritist Kama Resan](#i00245) · [Spiritist Kama Resan](#i00249) · [Ward of Death](#i00243) · [Ward of Life](#i00244) · [WDTrpMn](#i00255)

## I00246

**a diseased grimling** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154129.lua)

NPC candidates 154129

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal A\_Spiritual\_Arcanist · 154151, 9, 10 |

## I00250

**a diseased grimling** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154159.lua)

NPC candidates 154159

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal A\_Spiritual\_Arcanist · 154152, 8, 10 |

## I00256

**a sacrifice** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/a_sacrifice.lua)

NPC candidates 154148, 154149, 154150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 6>9 | e.wp == 2 → ward.valid | CastSpell 6974, ward.ID |
| event\_waypoint\_arrive · 6 | e.wp == 2 | depop |

## I00251

**A Spell Jammer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/A_Spell_Jammer.lua)

NPC candidates 154147, 154146

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal WDTrpMn · 154130, 1, 10 |

## I00247

**A Spiritual Arcanist** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154151.lua)

NPC candidates 154151

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal WDTrpMn · 154130, 4, 10 |
| event\_signal · 18>22 | e.signal == 9 → event\_counter == 5 | signal WDTrpMn · 154130, 3, 20 |
| event\_signal · 27 | e.signal == 6 | DoAnim 16 |
| event\_signal · 31 | e.signal == 7 | depop |

## I00248

**A Spiritual Arcanist** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154152.lua)

NPC candidates 154152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 10>14 | e.signal == 8 → event\_counter == 5 | signal WDTrpMn · 154130, 4, 20 |
| event\_signal · 17 | e.signal == 7 | depop |
| event\_death\_complete · - | — | signal WDTrpMn · 154130, 4, 10 |

## I00252

**Defiled Minion** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/Defiled_Minion.lua)

NPC candidates 154054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | depop |

## I00241

**EvInvis** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/%2523EvInvis.lua)

NPC candidates 154095

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 A\_Spiritual\_Arcanist · 154151, 0, 0, 631.00, -395.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 A\_Spiritual\_Arcanist · 154152, 0, 0, 631.00, -357.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 614.00, -406.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 614.00, -381.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 645.00, -406.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 645.00, -381.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 614.00, -345.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 614.00, -368.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 645.00, -345.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 645.00, -368.00, -23.00, 374 |
| event\_spawn · - | — | depop |

## I00253

**Khati Sha the Twisted** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/Khati_Sha_the_Twisted.lua)

NPC candidates 154145

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "1", 1000 |
| event\_combat · 10 | e.joined | spawn2 Defiled\_Minion · 154054, 0, 0, 972.00, -556.00, -41.00, 370 • spawn2 Defiled\_Minion · 154054, 0, 0, 970.00, -602.00, -41.00, 450 • spawn2 Defiled\_Minion · 154054, 0, 0, 910.00, -602.00, -41.00, 60 • spawn2 Defiled\_Minion · 154054, 0, 0, 905.00, -556.00, -41.00, 120 • set\_timer "2", 120000 |
| event\_timer · 23 | e.timer == "2" | spawn2 Defiled\_Minion · 154054, 0, 0, 972.00, -556.00, -41.00, 370 • spawn2 Defiled\_Minion · 154054, 0, 0, 970.00, -602.00, -41.00, 450 • spawn2 Defiled\_Minion · 154054, 0, 0, 910.00, -602.00, -41.00, 60 • spawn2 Defiled\_Minion · 154054, 0, 0, 905.00, -556.00, -41.00, 120 |
| event\_timer · 30 | e.timer == "1" and yloc \> -545 | [L31 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/Khati_Sha_the_Twisted.lua#L31) chamber, remove • depop • spawn2 Khati\_Sha\_the\_Twisted · 154145, 0, 0, 940.00, -610.00, -41.00, 0 • signal Defiled\_Minion · 154054 • stop\_timer "2" |
| event\_timer · 38 | e.timer == "3" | depop |
| event\_signal · - | — | [L45 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/Khati_Sha_the_Twisted.lua#L45) sanctum, defile, break, crush, dares · question |
| event\_signal · - | — | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/Khati_Sha_the_Twisted.lua#L46) grimlings, solidify, broken, enters, seals |
| event\_signal · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 684.93, -380.15, -23.94, 260 |
| event\_signal · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 684.93, -368.50, -23.94, 260 |
| event\_signal · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 670.74, -358.34, -23.94, 260 |
| event\_signal · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 670.74, -391.97, -23.94, 260 |
| event\_signal · - | — | set\_timer "3", 7200000 |

## I00257

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/player.lua)

Empty file. No dialogue inferred.

## I00242

**Raidman** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/%2523Raidman.lua)

NPC candidates 154122, 167527

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 A\_Spiritual\_Arcanist · 154151, 0, 0, 631.00, -395.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 A\_Spiritual\_Arcanist · 154152, 0, 0, 631.00, -357.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 614.00, -406.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 614.00, -381.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 645.00, -406.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 645.00, -381.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 614.00, -345.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 614.00, -368.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 645.00, -345.00, -23.00, 374 |
| event\_spawn · - | — | spawn2 a\_diseased\_grimling · 154129, 0, 0, 645.00, -368.00, -23.00, 374 |
| event\_spawn · - | — | depop |

## I00254

**Spiritist Andro Shimi** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/Spiritist_Andro_Shimi.lua)

NPC candidates 154053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal WDTrpMn · 154130, 5, 10 |

## I00245

**Spiritist Kama Resan** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154052.lua)

NPC candidates 154052

**Inputs** · hail / seals / warder / situation / spell / casting / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154052.lua#L7) \[seals\] · Andro, 3, captured, chambers, arrived, brought, learned · gratitude |
| event\_say · 8 | e.message:findi("seals") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154052.lua#L9) \[Warder\] · Interesting, 3, Life, Death, Spirit, Warder, Destroy, principles, existence, grimlings, embodies, enclosed · hunt, conflict |
| event\_say · 10 | e.message:findi("warder") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154052.lua#L11) \[situation\] · Life, Ward, Death, complicated, discovered, situation, somewhere, location · directions, conflict |
| event\_say · 12 | e.message:findi("situation") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154052.lua#L13) \[spell\] · Wards, Life, Ward, Death, Starting, by-product, completely, protecting, completed, grimlings · hunt, conflict |
| event\_say · 14 | e.message:findi("spell") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154052.lua#L15) \[casting\] · Even, Wards, Life, Death, completion, complete, casting, shields, shortly · conflict |
| event\_say · 16 | e.message:findi("casting") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154052.lua#L17) \[ready / begin our spell.\] · While, concentrate, perfecting, destroyed, grimlings, resurrect · conflict |
| event\_say · 18 | e.message:findi("ready") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154052.lua#L19) begins, chant • signal WDTrpMn · 154130, 1, 0 • spawn2 Spiritist\_Kama\_Resan · 154156, 0, 0, 342.75, -232.48, -7.94, 374 • depop |

## I00249

**Spiritist Kama Resan** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/154156.lua)

NPC candidates 154156

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal WDTrpMn · 154130, 5, 10 |

## I00243

**Ward of Death** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/%2523Ward_of_Death.lua)

NPC candidates 154155

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "7", 60000 |
| event\_spawn · - | — | set\_timer "8", 2100000 |
| event\_spawn · - | — | spawn2 a\_sacrifice · 154150, 462018, 0, 433.60, -357.44, 36.13, 260 |
| event\_spawn · - | — | spawn2 a\_sacrifice · 154149, 462019, 0, 385.78, -298.13, 36.13, 260 |
| event\_spawn · - | — | spawn2 a\_sacrifice · 154148, 462020, 0, 433.60, -236.54, 36.13, 260 |
| event\_timer · 14 | e.timer == "7" | spawn2 a\_sacrifice · 154150, 462018, 0, 433.60, -357.44, 36.13, 260 • spawn2 a\_sacrifice · 154149, 462019, 0, 385.78, -298.13, 36.13, 260 • spawn2 a\_sacrifice · 154148, 462020, 0, 433.60, -236.54, 36.13, 260 |
| event\_timer · 18 | e.timer == "8" | stop\_timer "7" • stop\_timer "8" • signal WDTrpMn · 154130, 5, 10 • depop |
| event\_death\_complete · - | — | stop\_timer 7 |
| event\_death\_complete · - | — | stop\_timer 8 |
| event\_death\_complete · - | — | signal WDTrpMn · 154130, 1, 10 |

## I00244

**Ward of Life** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/%2523Ward_of_Life.lua)

NPC candidates 154154

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "9", 60 |
| event\_spawn · - | — | set\_timer "10", 2100 |
| event\_spawn · - | — | spawn2 Reanimated\_Prisoner · 154157, 0, 0, 356.00, -250.00, -7.00, 260 |
| event\_spawn · - | — | spawn2 Reanimated\_Prisoner · 154157, 0, 0, 328.00, -250.00, -7.00, 260 |
| event\_spawn · - | — | spawn2 Reanimated\_Prisoner · 154157, 0, 0, 356.00, -219.00, -7.00, 260 |
| event\_spawn · - | — | spawn2 Reanimated\_Prisoner · 154157, 0, 0, 328.00, -219.00, -7.00, 260 |
| event\_spawn · - | — | spawn2 Reanimated\_Prisoner · 154157, 0, 0, 356.00, -337.00, -7.00, 260 |
| event\_spawn · - | — | spawn2 Reanimated\_Prisoner · 154157, 0, 0, 329.00, -337.00, -7.00, 260 |
| event\_spawn · - | — | spawn2 Reanimated\_Prisoner · 154157, 0, 0, 329.00, -305.00, -7.00, 260 |
| event\_spawn · - | — | spawn2 Reanimated\_Prisoner · 154157, 0, 0, 356.00, -305.00, -7.00, 260 |
| event\_timer · 21 | e.timer == "9" | spawn2 Reanimated\_Prisoner · 154157, 0, 0, 356.00, -250.00, -7.00, 260 • spawn2 Reanimated\_Prisoner · 154157, 0, 0, 328.00, -250.00, -7.00, 260 • spawn2 Reanimated\_Prisoner · 154157, 0, 0, 356.00, -219.00, -7.00, 260 • spawn2 Reanimated\_Prisoner · 154157, 0, 0, 328.00, -219.00, -7.00, 260 • spawn2 Reanimated\_Prisoner · 154157, 0, 0, 356.00, -337.00, -7.00, 260 • spawn2 Reanimated\_Prisoner · 154157, 0, 0, 329.00, -337.00, -7.00, 260 • spawn2 Reanimated\_Prisoner · 154157, 0, 0, 329.00, -305.00, -7.00, 260 • spawn2 Reanimated\_Prisoner · 154157, 0, 0, 356.00, -305.00, -7.00, 260 |
| event\_timer · 34 | e.timer == "10" | stop\_timer "9" • stop\_timer "10" • signal WDTrpMn · 154130, 5, 10 • depop |
| event\_death\_complete · - | — | stop\_timer 9 |
| event\_death\_complete · - | — | stop\_timer 10 |
| event\_death\_complete · - | — | signal WDTrpMn · 154130, 1, 10 |

## I00255

**WDTrpMn** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/WDTrpMn.lua)

NPC candidates 154130

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 Spiritist\_Andro\_Shimi · 154053, 0, 0, 344.07, -323.49, -7.94, 374 |
| event\_spawn · - | — | spawn2 Spiritist\_Kama\_Resan · 154052, 0, 0, 342.75, -232.48, -7.94, 374 |
| event\_signal · 15>19 | e.signal == 1 → event\_counter == 1 | spawn2 A\_Spell\_Jammer · 154147, 0, 0, 356.00, -250.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 328.00, -250.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 356.00, -219.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 328.00, -219.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 356.00, -337.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 329.00, -337.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 329.00, -305.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 356.00, -305.00, -7.00, 260 |
| event\_signal · 15>30 | e.signal == 1 → event\_counter== 9 | spawn2 A\_Spell\_Jammer · 154147, 0, 0, 356.00, -250.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 328.00, -250.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 356.00, -219.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 328.00, -219.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 356.00, -337.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 329.00, -337.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 329.00, -305.00, -7.00, 260 • spawn2 A\_Spell\_Jammer · 154147, 0, 0, 356.00, -305.00, -7.00, 260 • spawn2 #Ward\_of\_Death · 154155, 0, 0, 403.10, -239.98, 37.06, 260 |
| event\_signal · 15>42 | e.signal == 1 → event\_counter == 17 | spawn2 #Ward\_of\_Life · 154154, 0, 0, 345.00, -277.00, -6.00, 260 |
| event\_signal · 15>44 | e.signal == 1 → event\_counter == 19 | spawn2 eq.ChooseRandom(154095,154122), 0, 0, 614.00, -345.00, -23.00, 374 |
| event\_signal · 48 | e.signal == 3 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/WDTrpMn.lua#L54) Fare, strength, vanquish, warriors, doorway, possess • [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/acrylia/WDTrpMn.lua#L55) protective, violently, caverns, broken, rumble • spawn2 Khati\_Sha\_the\_Twisted · 154145, 0, 0, 940.00, -610.00, -41.00, 0 • signal Khati\_Sha\_the\_Twisted · 154145, 100 • signal a\_diseased\_grimling · 154129, 5, 20 • signal A\_Spiritual\_Arcanist · 154151, 6, 10 • signal A\_Spiritual\_Arcanist · 154151, 7, 500 • depop |
| event\_signal · 59 | e.signal == 4 | signal a\_diseased\_grimling · 154129, 5, 20 • signal A\_Spiritual\_Arcanist · 154152, 7, 500 • spawn2 A\_Spiritual\_Arcanist · 154153, 0, 0, 539.10, -374.98, -24.44, 0 • depop |
| event\_signal · 64 | e.signal == 5 | depop |

