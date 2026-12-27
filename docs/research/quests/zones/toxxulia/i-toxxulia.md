# toxxulia · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a heretic prophet](#i07371) · [A Mystic Voice](#i07355) · [a pie flinger](#i07372) · [a pie hurler](#i07373) · [a pie thrower](#i07374) · [a skeleton](#i07375) · [abandoned heretic pet](#i07376) · [Assistant T-os](#i07356) · [Dovon Traical](#i07357) · [Emil Parsini](#i07358) · [Fleshless Servant](#i07352) · [Fuzz Selppa](#i07359) · [Ilanics skeleton](#i07360) · [Ilisiv Gantrau](#i07361) · [Knarthenne Skurl](#i07362) · [Lanivon Baxer](#i07363) · [Marta Stalwart](#i07364) · [Odus Spires](#i07365) · [Phaeril Nightshire](#i07353) · [player](#i07377) · [Rungupp](#i07366) · [Sentinel Creot](#i07367) · [Sentinel Drom](#i07368) · [Sentinel Flavius](#i07369) · [Shintar Vinlail](#i07370) · [Veisha Fathomwalker](#i07354)

## I07371

**a heretic prophet** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/a_heretic_prophet.lua)

Empty file. No dialogue inferred.

## I07355

**A Mystic Voice** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/A_Mystic_Voice.lua)

Empty file. No dialogue inferred.

## I07372

**a pie flinger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/a_pie_flinger.lua)

Empty file. No dialogue inferred.

## I07373

**a pie hurler** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/a_pie_hurler.lua)

Empty file. No dialogue inferred.

## I07374

**a pie thrower** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/a_pie_thrower.lua)

Empty file. No dialogue inferred.

## I07375

**a skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/a_skeleton.lua)

NPC candidates 414067, 414104, 414020, 414103

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 21 | e.message:findi("hail") | npc\_type\_id npc\_type\_id e |
| event\_say · 21>23 | e.message:findi("hail") → left\_miners\[id\] | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/a_skeleton.lua#L24) Can't, we're, busy · question |
| event\_say · 21>25 | e.message:findi("hail") → right\_miners\[id\] | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/a_skeleton.lua#L26) Grab, hand, pick · request |
| event\_trade · 33 | Useless Cloth Cap #13894 | npc\_type\_id npc\_type\_id e |
| event\_trade · 33>35 | Useless Cloth Cap #13894 → left\_miners\[id\] | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/a_skeleton.lua#L36) Talrigar, operation, tunneling, instead, running, fellow · gratitude • AddEXP 100 • SummonItem pool Carnelian #10011 \| Malachite #10015 \| Lapis Lazuli #10016 \| Hematite #10018 \| Jasper #10020 \| Amber #10022 \| Jade #10023 \| Emerald #10029 |
| event\_trade · 33>39 | Useless Cloth Cap #13894 → right\_miners\[id\] | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/a_skeleton.lua#L40) Aye, middleman, anything, meself, reward, crack · gratitude, question • AddEXP 100 • SummonItem pool Bone Shield #9304 \| Fractured Femur #12195 \| Bone Chips #13073 \| Zombie Skin #13074 |
| event\_trade · 33>43 | Useless Cloth Cap #13894 → otherwise | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/a_skeleton.lua#L44) skeleton, mining • SummonItem Useless Cloth Cap #13894 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07376

**abandoned heretic pet** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/abandoned_heretic_pet.lua)

NPC candidates 414011, 414013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Useless Cloth Cap #13894 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/abandoned_heretic_pet.lua#L8) Talrigar, operation, tunneling, instead, running, fellow · gratitude • AddEXP 100 • SummonItem pool Carnelian #10011 \| Malachite #10015 \| Lapis Lazuli #10016 \| Hematite #10018 \| Jasper #10020 \| Amber #10022 \| Jade #10023 \| Emerald #10029 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07356

**Assistant T-os** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Assistant_T-os.lua)

Empty file. No dialogue inferred.

## I07357

**Dovon Traical** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Dovon_Traical.lua)

Empty file. No dialogue inferred.

## I07358

**Emil Parsini** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Emil_Parsini.lua)

Empty file. No dialogue inferred.

## I07352

**Fleshless Servant** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/%2523Fleshless_Servant.lua)

Empty file. No dialogue inferred.

## I07359

**Fuzz Selppa** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Fuzz_Selppa.lua)

Empty file. No dialogue inferred.

## I07360

**Ilanics skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Ilanics_skeleton.lua)

NPC candidates 414193

**Inputs** · hail / scroll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Ilanics_skeleton.lua#L5) See source |
| event\_say · 6 | e.message:findi("scroll") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Ilanics_skeleton.lua#L7) Kobold • unique\_spawn a\_kobold\_caster · 414192, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07361

**Ilisiv Gantrau** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Ilisiv_Gantrau.lua)

Empty file. No dialogue inferred.

## I07362

**Knarthenne Skurl** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Knarthenne_Skurl.lua)

Empty file. No dialogue inferred.

## I07363

**Lanivon Baxer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Lanivon_Baxer.lua)

Empty file. No dialogue inferred.

## I07364

**Marta Stalwart** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Marta_Stalwart.lua)

Empty file. No dialogue inferred.

## I07365

**Odus Spires** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Odus_Spires.lua)

Empty file. No dialogue inferred.

## I07353

**Phaeril Nightshire** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/%2523Phaeril_Nightshire.lua)

Empty file. No dialogue inferred.

## I07377

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/player.lua)

Empty file. No dialogue inferred.

## I07366

**Rungupp** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Rungupp.lua)

Empty file. No dialogue inferred.

## I07367

**Sentinel Creot** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Sentinel_Creot.lua)

Empty file. No dialogue inferred.

## I07368

**Sentinel Drom** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Sentinel_Drom.lua)

Empty file. No dialogue inferred.

## I07369

**Sentinel Flavius** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Sentinel_Flavius.lua)

Empty file. No dialogue inferred.

## I07370

**Shintar Vinlail** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/Shintar_Vinlail.lua)

Empty file. No dialogue inferred.

## I07354

**Veisha Fathomwalker** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/toxxulia/%2523Veisha_Fathomwalker.lua)

Empty file. No dialogue inferred.

