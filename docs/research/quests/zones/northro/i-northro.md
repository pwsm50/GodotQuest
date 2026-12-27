# northro · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[# 5](#i04225) · [a Dervish Cutthroat](#i04235) · [a guardian tormentor](#i04236) · [a haunt](#i04237) · [a lamented knight](#i04238) · [a madman](#i04226) · [a spirit](#i04239) · [Dorn B-Dynn](#i04227) · [Guard Brendyl](#i04228) · [Guard Fintran](#i04229) · [Guard Stoutman](#i04230) · [Magus Arindri](#i04231) · [player](#i04240) · [Ruanya Windleaf](#i04232) · [Shelie Dikop](#i04233) · [Soulbinder Ragni](#i04234) · [Translocator Ionie](#i04223) · [Verrell Cogswin](#i04224)

## I04225

**# 5** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523_%2523_5.lua)

Empty file. No dialogue inferred.

## I04235

**a Dervish Cutthroat** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/a_Dervish_Cutthroat.lua)

NPC candidates 392047, 392052, 392051, 392092, 392093

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>3 | e.joined → NPC.Race == 54 | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/a_Dervish_Cutthroat.lua#L4) Orc, weapons, blood, spill, stomp, kill · hunt, conflict |
| event\_combat · 2>5 | e.joined → otherwise | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/a_Dervish_Cutthroat.lua#L6) Time · conflict · variable |
| event\_death\_complete · 12 | NPC.Race ~= 54 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/a_Dervish_Cutthroat.lua#L13) comrades, avenge, death · hunt, conflict |

## I04236

**a guardian tormentor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/a_guardian_tormentor.lua)

NPC candidates 392106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_lamented\_knight · 392107, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04237

**a haunt** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/a_haunt.lua)

NPC candidates 392104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_spirit · 392105, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04238

**a lamented knight** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/a_lamented_knight.lua)

NPC candidates 392107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #a\_madman · 392057, 0 |

## I04226

**a madman** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523a_madman.lua)

NPC candidates 392057

**Inputs** · Geadin \| druid\_epic \| 3 / soul binding \| druid\_epic \| 3 / curse \| druid\_epic \| 3 / free \| druid\_epic \| 3 / will do \| druid\_epic \| 3 / still desire it \| druid\_epic \| 3

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | qglobals\["druid\_epic"\] == "3" and e.message:findi("Geadin") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523a_madman.lua#L6) concentration, features, crinkle, looks, down |
| event\_say · 7 | qglobals\["druid\_epic"\] == "3" and e.message:findi("soul binding") | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523a_madman.lua#L8) \[Curse\] · Geadin, Something, Curse, concentration, personality, continues, features, laughter · question · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523a_madman.lua#L8) Curse |
| event\_say · 9 | qglobals\["druid\_epic"\] == "3" and e.message:findi("curse") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523a_madman.lua#L10) \[free\] · overwhelmed, condition, anything, appears, looking · request · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523a_madman.lua#L10) free |
| event\_say · 11 | qglobals\["druid\_epic"\] == "3" and e.message:findi("free") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523a_madman.lua#L12) tormentors, struggles, control, destroy, defeat · hunt, question |
| event\_say · 13 | qglobals\["druid\_epic"\] == "3" and e.message:findi("will do") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523a_madman.lua#L14) destroy, quickly, invade, moment, force · hunt, gratitude • set\_timer "start", 5000 |
| event\_say · 16 | qglobals\["druid\_epic"\] == "3" and e.message:findi("still desire it") and eventcomplete==1 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523a_madman.lua#L17) dementia, evident, killed, laughs, owner • SummonItem ? #62836 • SetLevel 65 • CastSpell 36, 0 • set\_timer "gate", 3000 |
| event\_timer · 28 | e.timer=="start" | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523a_madman.lua#L31) tormentors, tightens, muscles, exerts, body • stop\_timer "start" • spawn2 a\_haunt · 392104, 0, 0, NPC.X-15, NPC.Y-15, NPC.Z, NPC.Heading |
| event\_timer · 33 | e.timer=="gate" | depop\_with\_timer |
| event\_signal · - | — | [L40 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523a_madman.lua#L40) \[still desire it\] · outrageously, embarrassed, converse, outburst, somewhat · gratitude · variable • [L40 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523a_madman.lua#L40) desire |

## I04239

**a spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/a_spirit.lua)

NPC candidates 392105

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_guardian\_tormentor · 392106, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I04227

**Dorn B-Dynn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Dorn_B-Dynn.lua)

NPC candidates 392072

**Inputs** · hail / business / zimbittle sent me / mukk / goonda

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Dorn_B-Dynn.lua#L6) \[business\] · Either, courteous, business, chitchat, greeting, shelter · directions, question |
| event\_say · 7 | e.message:findi("business") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Dorn_B-Dynn.lua#L8) business, mission, sent · question |
| event\_say · 9 | e.message:findi("zimbittle sent me") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Dorn_B-Dynn.lua#L10) Grobb, Zimbittle, certainly, although, passwrod, stench, though · standing, question |
| event\_say · 11 | e.message:findi("mukk") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Dorn_B-Dynn.lua#L12) \[Goonda\] · Zimbittle, Kraagia, Bashers, Grobb, Goonda, disrupted, tolerate, longer, stench, hands · request, standing • SummonItem Sealed Letter #18886 |
| event\_say · 14 | e.message:findi("goonda") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Dorn_B-Dynn.lua#L15) Karana, Goonda, Ogre, western, charge, planes, shaman, seems · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04228

**Guard Brendyl** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Guard_Brendyl.lua)

NPC candidates 392019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Guard_Brendyl.lua#L3) Time · conflict · variable |

## I04229

**Guard Fintran** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Guard_Fintran.lua)

NPC candidates 392022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Guard_Fintran.lua#L3) Time · conflict · variable |

## I04230

**Guard Stoutman** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Guard_Stoutman.lua)

NPC candidates 392016

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Guard_Stoutman.lua#L3) Time · conflict · variable |

## I04231

**Magus Arindri** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Magus_Arindri.lua)

NPC candidates 392024

**Inputs** · hail / everfrost / nedaria / butcherblock / south ro / commonlands

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Magus_Arindri.lua#L7) \[Butcherblock Butcherblock  /  Commonlands Commonlands  /  Everfrost Everfrost  /  Nedaria's Landing Nedaria's Landing  /  South Ro South Ro\] · Vayzl, Butcherblock, Commonlands, Everfrost, Nedaria's, Landing, South, incorrectly, understand, customers, sometimes, mistakes · directions, warning · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Magus_Arindri.lua#L7) Butcherblock • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Magus_Arindri.lua#L7) Commonlands • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Magus_Arindri.lua#L7) Everfrost • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Magus_Arindri.lua#L7) Nedaria's, Landing • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Magus_Arindri.lua#L7) South · directions |
| event\_say · 5>9 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("everfrost") | CastSpell 4180, player.ID, 0, 1 |
| event\_say · 5>11 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("nedaria") | CastSpell 4580, player.ID, 0, 1 |
| event\_say · 5>13 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("butcherblock") | CastSpell 4179, player.ID, 0, 1 |
| event\_say · 5>16 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("south ro") | MovePC 35, 1033, -1447, -23, 166 |
| event\_say · 5>20 | player:KeyRingCheck(41000) or player:HasItem(41000) → e.message:findi("commonlands") | MovePC 22, -140, -1520, 3, 280 |
| event\_say · 25>26 | otherwise → e.message:findi("hail") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Magus_Arindri.lua#L27) \[Nedaria's Landing\] · Farstone, Wayfarer, Nedaria's, Landing, possibility, studying, excuse, inside, stored · variable • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Magus_Arindri.lua#L27) Nedaria's, Landing |
| event\_say · 25>28 | otherwise → e.message:findi("nedaria") | CastSpell 4580, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04240

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 4 | client.valid | MovePC 34, 923, 2649, -24, 484 |

## I04232

**Ruanya Windleaf** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Ruanya_Windleaf.lua)

Empty file. No dialogue inferred.

## I04233

**Shelie Dikop** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Shelie_Dikop.lua)

Empty file. No dialogue inferred.

## I04234

**Soulbinder Ragni** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/Soulbinder_Ragni.lua)

Empty file. No dialogue inferred.

## I04223

**Translocator Ionie** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523Translocator_Ionie.lua)

Empty file. No dialogue inferred.

## I04224

**Verrell Cogswin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/northro/%2523Verrell_Cogswin.lua)

Empty file. No dialogue inferred.

