# Toxxulia Forest · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[38016](#i07325) · [a heretic prophet](#i07345) · [A Mystic Voice](#i07327) · [a pie flinger](#i07346) · [a pie hurler](#i07347) · [a pie thrower](#i07348) · [a skeleton](#i07349) · [abandoned heretic pet](#i07326) · [abandoned heretic pet](#i07350) · [Assistant T-os](#i07328) · [Dovon Traical](#i07329) · [Emil Parsini](#i07330) · [Fleshless Servant](#i07321) · [Fuzz Selppa](#i07331) · [Ilanics skeleton](#i07332) · [Ilisiv Gantrau](#i07333) · [Jalen Goldsinger](#i07334) · [Knarthenne Skurl](#i07335) · [Lanivon Baxer](#i07336) · [Marta Stalwart](#i07337) · [Phaeril Nightshire](#i07322) · [player](#i07351) · [Rungupp](#i07338) · [Sentinel Creot](#i07339) · [Sentinel Drom](#i07340) · [Sentinel Flavius](#i07341) · [Shintar Vinlail](#i07342) · [Talrigar Eklorin](#i07343) · [The Norrath Spires](#i07344) · [Veisha Fathomwalker](#i07323) · [wall echo](#i07324)

## I07325

**38016** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/38016.lua)

Empty file. No dialogue inferred.

## I07345

**a heretic prophet** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/a_heretic_prophet.lua)

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/a_heretic_prophet.lua#L6) Haha, Another, Cazic, Thule, dread-inspiring, cazic-thule, victory, corpse, forest · directions |

## I07327

**A Mystic Voice** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/A_Mystic_Voice.lua)

NPC candidates 38163

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "tox15min", 10 \* 60 \* 1000 |
| event\_timer · 6 | e.timer == "tox15min" | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/A_Mystic_Voice.lua#L8) Luclin, Spires, gathering, minutes, active, become, portal · directions • stop\_timer "tox15min" • set\_timer "tox5min", 2 \* 60 \* 1000 |
| event\_timer · 10 | e.timer == "tox5min" | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/A_Mystic_Voice.lua#L12) reminder, minutes, active, become, portal • stop\_timer "tox5min" • set\_timer "tox3min", 60 \* 1000 |
| event\_timer · 14 | e.timer == "tox3min" | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/A_Mystic_Voice.lua#L16) Two, Spires, teleportation, prepared, minutes, circle, inside • stop\_timer "tox3min" • set\_timer "tox2min", 60 \* 1000 |
| event\_timer · 18 | e.timer == "tox2min" | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/A_Mystic_Voice.lua#L20) Spires, teleportation, prepared, circle, inside, minute • stop\_timer "tox2min" • set\_timer "tox1min", 60 \* 1000 |
| event\_timer · 22 | e.timer == "tox1min" | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/A_Mystic_Voice.lua#L24) Luclin, Spires, active, become, circle, inside, person • stop\_timer "tox1min" • set\_global "nexus\_tox", "1", 3, "S60" • set\_timer "tox15min", 10 \* 60 \* 1000 |

## I07346

**a pie flinger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/a_pie_flinger.lua)

Empty file. No dialogue inferred.

## I07347

**a pie hurler** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/a_pie_hurler.lua)

Empty file. No dialogue inferred.

## I07348

**a pie thrower** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/a_pie_thrower.lua)

Empty file. No dialogue inferred.

## I07349

**a skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/a_skeleton.lua)

NPC candidates 38016, 38017, 38020

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 22 | e.message:findi("hail") | npc\_type\_id npc\_type\_id e |
| event\_say · 22>24 | e.message:findi("hail") → left\_miners\[id\] | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/a_skeleton.lua#L25) Can't, we're, busy · question |
| event\_say · 22>26 | e.message:findi("hail") → right\_miners\[id\] | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/a_skeleton.lua#L27) Grab, hand, pick · request |
| event\_trade · 34 | Useless Cloth Cap #13894 | npc\_type\_id npc\_type\_id e |
| event\_trade · 34>36 | Useless Cloth Cap #13894 → left\_miners\[id\] | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/a_skeleton.lua#L37) Talrigar, operation, tunneling, instead, running, fellow · gratitude • AddEXP 100 • SummonItem pool Carnelian #10011 \| Malachite #10015 \| Lapis Lazuli #10016 \| Hematite #10018 \| Jasper #10020 \| Amber #10022 \| Jade #10023 \| Emerald #10029 |
| event\_trade · 34>40 | Useless Cloth Cap #13894 → right\_miners\[id\] | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/a_skeleton.lua#L41) Aye, middleman, anything, meself, reward, crack · gratitude, question • AddEXP 100 • SummonItem pool Bone Shield #9304 \| Fractured Femur #12195 \| Bone Chips #13073 \| Zombie Skin #13074 |
| event\_trade · 34>44 | Useless Cloth Cap #13894 → otherwise | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/a_skeleton.lua#L45) skeleton, mining • SummonItem Useless Cloth Cap #13894 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07326

**abandoned heretic pet** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/38139.lua)

NPC candidates 38139

**Inputs** · i am on the job

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 14>15 | e.message:findi("i am on the job") and askresponse == 1 and beenonjob == 1 → player:HasItem(62829) | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/38139.lua#L16) Alright, Don't, sensibilities, delicate, strain, break, druid |
| event\_trade · 24 | Useless Cloth Cap #13894 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/38139.lua#L25) Talrigar, operation, tunneling, instead, running, fellow · gratitude • SummonItem pool Malachite #10015 \| Lapis Lazuli #10016 \| Turquoise #10017 \| Hematite #10018 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 32>33 | e.wp == 5 → eventstart == 0 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/38139.lua#L34) Speed, digging, pets • signal a\_skeleton · 38016, 9 |
| event\_waypoint\_arrive · 32>36 | e.wp == 5 → otherwise | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/38139.lua#L37) Bertoxxulous, bertoxxulous', blistered, backside, fools · question • set\_timer "1", 5000 |
| event\_timer · 46 | e.timer == "1" | stop\_timer "1" |
| event\_timer · 46>55 | e.timer == "1" → numresponse \>= 3 | signal a\_skeleton · 38016, 1 |
| event\_signal · 67 | e.signal == 1 | set\_timer "wallecho", 5000 |
| event\_signal · 70 | e.signal == 5 | set\_timer "2", 1200000 |

## I07350

**abandoned heretic pet** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/abandoned_heretic_pet.lua)

NPC candidates 38037, 38139, 38018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Useless Cloth Cap #13894 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/abandoned_heretic_pet.lua#L8) Talrigar, operation, tunneling, instead, running, fellow · gratitude • AddEXP 100 • SummonItem pool Carnelian #10011 \| Malachite #10015 \| Lapis Lazuli #10016 \| Hematite #10018 \| Jasper #10020 \| Amber #10022 \| Jade #10023 \| Emerald #10029 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07328

**Assistant T-os** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Assistant_T-os.lua)

NPC candidates 38077

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → e.qglobals.tsoma == "2" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Assistant_T-os.lua#L7) You're, Prepare, constructed, yourself, magics, trust, late · standing |
| event\_say · 5>8 | e.message:findi("hail") → otherwise | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Assistant_T-os.lua#L9) Hmm, Prepare, familiar, yourself, aren't, happen, matter |
| event\_say · 5 | e.message:findi("hail") | spawn2 #Fleshless\_Servant · 38173, 0, 0, 1630, 2137, -54, 270 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07329

**Dovon Traical** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Dovon_Traical.lua)

Empty file. No dialogue inferred.

## I07330

**Emil Parsini** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Emil_Parsini.lua)

NPC candidates 38074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| erudin\_reward · - | — | Faction Merchants of Erudin #289 10 |
| erudin\_reward · - | — | Faction High Council of Erudin #266 10 |
| erudin\_reward · - | — | Faction High Guard of Erudin #267 10 |
| erudin\_reward · - | — | AddEXP 2432 |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Emil_Parsini.lua#L14) Parsini, woodworker, family, master, offer, meet · variable |
| event\_trade · 20 | Sealed Letter #18833 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Emil_Parsini.lua#L21) Odus, Maybe, Qeynos, woodworker, retrieve, another, cobbler, combine · directions • SummonItem Peacekeeper Staff #17917 • erudin\_reward erudin\_reward e |
| event\_trade · 24 | Wooden Shards #13824 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Emil_Parsini.lua#L25) Wonderful, treants, flasks, having, nicely, shards · hunt, gratitude • SummonItem Treant Resin #13822 • erudin\_reward erudin\_reward e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07321

**Fleshless Servant** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/%2523Fleshless_Servant.lua)

NPC candidates 38173

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | set\_global "grisk", "1", 5, "f" |

## I07331

**Fuzz Selppa** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Fuzz_Selppa.lua)

Empty file. No dialogue inferred.

## I07332

**Ilanics skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Ilanics_skeleton.lua)

NPC candidates 38150

**Inputs** · hail / scroll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Ilanics_skeleton.lua#L5) See source |
| event\_say · 6 | e.message:findi("scroll") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Ilanics_skeleton.lua#L7) Kobold • unique\_spawn a\_kobold\_caster · 38172, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07333

**Ilisiv Gantrau** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Ilisiv_Gantrau.lua)

Empty file. No dialogue inferred.

## I07334

**Jalen Goldsinger** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Jalen_Goldsinger.lua)

NPC candidates 38066

**Inputs** · hail / crystal of capturing / potion of sorrow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Jalen_Goldsinger.lua#L6) Quite, fortunes, filled, murky, quiet, fine · question |
| event\_say · 7 | e.message:findi("crystal of capturing") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Jalen_Goldsinger.lua#L8) \[Potion of Sorrow\] · Hrm, Aye, Provided, Potion, Sorrow, 1000, components, capturing, crystal, however, require · request, trade, question |
| event\_say · 9 | e.message:findi("potion of sorrow") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Jalen_Goldsinger.lua#L10) Gorth, Bearsoul, Loud, Halas, interesting, concoction, alchemist, barbarian, unusual |
| event\_trade · 16 | Potion of Sorrow #7113 + gold 1000 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Jalen_Goldsinger.lua#L17) surprise, bargain, intend, dark, item • SummonItem Empty Crystal Sphere #7112 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07335

**Knarthenne Skurl** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Knarthenne_Skurl.lua)

NPC candidates 38058

**Inputs** · hail / heart of an innocent

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Knarthenne_Skurl.lua#L7) innocent, possess, heart, gone |
| event\_say · 8 | e.message:findi("heart of an innocent") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Knarthenne_Skurl.lua#L9) What's, Heart, Innocent, Ages, Few, commanded, combine, hollow, indeed, mortal · request, directions, question • SummonItem Soulcase #17051 |

## I07336

**Lanivon Baxer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Lanivon_Baxer.lua)

NPC candidates 38064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Lanivon_Baxer.lua#L7) Safe, travels · greeting · variable |
| event\_trade · 13 | Packaged Research Notes #6069 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Lanivon_Baxer.lua#L14) Excellent, High, Council, Ring, Messenger, delivering, insignia, possible, service, city · request, gratitude • AddEXP 85000 • SummonItem Ring of the Messenger #1573 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07337

**Marta Stalwart** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Marta_Stalwart.lua)

Empty file. No dialogue inferred.

## I07322

**Phaeril Nightshire** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/%2523Phaeril_Nightshire.lua)

NPC candidates 38081

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/%2523Phaeril_Nightshire.lua#L6) patrolling, currently, disturbed, patrol, comes · greeting · variable |

## I07351

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/player.lua)

**Inputs** · 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · - | — | set\_timer "spires", 10 \* 1000 |
| event\_timer · 9 | qglobals.nexus\_tox ~= nil and qglobals.spire\_tox ~= nil and qglobals.spire\_tox == "1" and NPC:HasItem(19720) | set\_global "spire\_tox", "0", 1, "F" • NukeItem Spire Stone #19720 |
| event\_timer · 14 | qglobals.nexus\_tox ~= nil and qglobals.spire\_tox ~= nil and qglobals.spire\_tox == "1" and qglobals.message\_tox == nil and not NPC:HasItem(19720) | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/player.lua#L15) Luclin, component, correct, travel · directions • set\_global "message\_tox", "1", 1, "M20" |
| event\_signal · 23 | e.signal == "667" | NukeItem ? #80038 |

## I07338

**Rungupp** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Rungupp.lua)

NPC candidates 38134, 38023

See the source for control flow or shared behavior.

## I07339

**Sentinel Creot** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Sentinel_Creot.lua)

NPC candidates 38053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 5 | e.wp == 1 or e.wp == 3 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Sentinel_Creot.lua#L6) Sentinel, Creot, High, Guard, citizens, watch · greeting |

## I07340

**Sentinel Drom** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Sentinel_Drom.lua)

NPC candidates 38076

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Sentinel_Drom.lua#L6) Toxxulia, Forest, creatures, venomous, careful, things, threat · warning, greeting · variable |

## I07341

**Sentinel Flavius** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Sentinel_Flavius.lua)

NPC candidates 38075

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Sentinel_Flavius.lua#L6) High, Guard, Feel, recuperate, sentinel, citizen, free, near · greeting |

## I07342

**Shintar Vinlail** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Shintar_Vinlail.lua)

NPC candidates 38067

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Shintar_Vinlail.lua#L6) questions, answer, death, finds, leave · standing, conflict |

## I07343

**Talrigar Eklorin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Talrigar_Eklorin.lua)

NPC candidates 38572

**Inputs** · hail / practitioner of the black arts / two mining caps \| seek out the mining caps

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Talrigar_Eklorin.lua#L8) \[practitioner of the black arts\] · practitioner, adventurers, unless, black, place |
| event\_say · 9 | e.message:findi("practitioner of the black arts") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Talrigar_Eklorin.lua#L10) \[seek out two mining caps\] · apprentice, skeletons, mining, caps, seek · directions |
| event\_say · 11 | e.message:findi("two mining caps") or e.message:findi("seek out the mining caps") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Talrigar_Eklorin.lua#L12) Kobold, skeletons, together, whining, scouts, cloth · request |
| event\_trade · 18 | Useless Cloth Cap #13894 + Useless Cloth Cap #13894 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/Talrigar_Eklorin.lua#L19) apprentice, knowledge, skeletons, digging, trouble • Faction Heretics #265 5 • Faction High Council of Erudin #266 -1 • Faction Craftkeepers #231 -1 • Faction Crimson Hands #233 -1 • Faction Gate Callers #254 -1 • SummonItem Spell: Grim Aura #15346 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07344

**The Norrath Spires** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/The_Norrath_Spires.lua)

NPC candidates 38149

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 120, xloc + 120, yloc - 120, yloc + 120 |
| event\_enter · - | — | set\_global "spire\_tox", "1", 1, "F" |

## I07323

**Veisha Fathomwalker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/%2523Veisha_Fathomwalker.lua)

NPC candidates 38021

**Inputs** · hail / Phaeril / position

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/%2523Veisha_Fathomwalker.lua#L7) contact, working, later, shift, speak · greeting · variable |
| event\_say · 8 | e.message:findi("Phaeril") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/%2523Veisha_Fathomwalker.lua#L9) \[position\] · Phaeril, Nightshire, Davorre, belonged, hardship, position, comfort, during |
| event\_say · 10 | e.message:findi("position") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/%2523Veisha_Fathomwalker.lua#L11) Davorre, Captain, Erudin's, disappeared, relieved, knowing, shortly, tonight · gratitude |
| event\_trade · 17 | Rolled up Note #12998 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/%2523Veisha_Fathomwalker.lua#L18) \[Phaeril\] · Davorre, Phaeril, actions, promise, regrets, sincere, thought · request • SummonItem Veisha's Engagement Ring #12997 • AddEXP 1000 |
| event\_trade · 21 | Locked Chest #12995 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/%2523Veisha_Fathomwalker.lua#L22) Vile, Child, creature, avenged, heresy, love's, death · request, conflict |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07324

**wall echo** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/%2523wall_echo.lua)

NPC candidates 38179

**Inputs** · yo ho. no sun!! / a skeleton's day is never done.

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 25, x + 25, y - 25, y + 25, -999999, 999999 |
| event\_proximity\_say · 16 | e.message:findi("a skeleton's day is never done.") and partone == 1 | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tox/%2523wall_echo.lua#L17) echoes, nicely, voice, walls • signal abandoned\_heretic\_pet · 38139, 1 |

