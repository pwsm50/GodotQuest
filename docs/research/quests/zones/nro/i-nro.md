# Northern Desert of Ro · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[# 5](#i04243) · [a Dervish Cutthroat](#i04255) · [a guardian tormentor](#i04256) · [a haunt](#i04257) · [a lamented knight](#i04258) · [a madman](#i04244) · [a spirit](#i04259) · [Dizzl Nulzik](#i04245) · [Dorn B-Dynn](#i04246) · [Efrelle Treiui](#i04247) · [Guard Brendyl](#i04248) · [Guard Fintran](#i04249) · [Guard Stoutman](#i04250) · [player](#i04260) · [Ruanya Windleaf](#i04251) · [Shelie Dikop](#i04252) · [Soulbinder Ragni](#i04253) · [Tarakix V-Rasym](#i04254) · [Translocator Ionie](#i04241) · [Verrell Cogswin](#i04242)

## I04243

**# 5** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523_%2523_5.lua)

Empty file. No dialogue inferred.

## I04255

**a Dervish Cutthroat** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/a_Dervish_Cutthroat.lua)

NPC candidates 34117, 34019, 34041, 34098, 34099, 34119, 34037, 34097, 34030, 34036, 34118, 34115, 34018, 34024, 34023, 34114, 34001, 34029, 34095

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>3 | e.joined → NPC.Race == 54 | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/a_Dervish_Cutthroat.lua#L4) Orc, weapons, blood, spill, stomp, kill · hunt, conflict |
| event\_combat · 2>5 | e.joined → otherwise | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/a_Dervish_Cutthroat.lua#L6) Time · conflict · variable |
| event\_death\_complete · 12 | NPC.Race == 54 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/a_Dervish_Cutthroat.lua#L13) comrades, avenge, death · hunt, conflict |

## I04256

**a guardian tormentor** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/a_guardian_tormentor.lua)

NPC candidates 392106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_lamented\_knight · 392107, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_spawn · - | — | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/a_guardian_tormentor.lua#L9) dangerous, creature, prevent, work |

## I04257

**a haunt** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/a_haunt.lua)

NPC candidates 392104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_spirit · 392105, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_spawn · - | — | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/a_haunt.lua#L9) continue, return, allow, ways, work · request |

## I04258

**a lamented knight** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/a_lamented_knight.lua)

NPC candidates 392107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #a\_madman · 392057, 0 |
| event\_spawn · - | — | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/a_lamented_knight.lua#L9) Destroy, heavily, others, allow, alone, blame · hunt, directions |

## I04244

**a madman** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523a_madman.lua)

NPC candidates 392057

**Inputs** · Geadin \| druid\_epic \| 3 / soul binding \| druid\_epic \| 3 / curse \| druid\_epic \| 3 / free \| druid\_epic \| 3 / will do \| druid\_epic \| 3 / still desire it \| druid\_epic \| 3

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | qglobals\["druid\_epic"\] == "3" and e.message:findi("Geadin") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523a_madman.lua#L6) concentration, features, crinkle, looks, down |
| event\_say · 7 | qglobals\["druid\_epic"\] == "3" and e.message:findi("soul binding") | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523a_madman.lua#L8) \[Curse\] · Geadin, Something, Curse, concentration, personality, continues, features, laughter · question · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523a_madman.lua#L8) Curse |
| event\_say · 9 | qglobals\["druid\_epic"\] == "3" and e.message:findi("curse") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523a_madman.lua#L10) \[free\] · overwhelmed, condition, anything, appears, looking · request · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523a_madman.lua#L10) free |
| event\_say · 11 | qglobals\["druid\_epic"\] == "3" and e.message:findi("free") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523a_madman.lua#L12) tormentors, struggles, control, destroy, defeat · hunt, question |
| event\_say · 13 | qglobals\["druid\_epic"\] == "3" and e.message:findi("will do") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523a_madman.lua#L14) destroy, quickly, invade, moment, force · hunt, gratitude • set\_timer "start", 5000 |
| event\_say · 16 | qglobals\["druid\_epic"\] == "3" and e.message:findi("still desire it") and eventcomplete==1 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523a_madman.lua#L17) dementia, evident, killed, laughs, owner • SummonItem ? #62836 • SetLevel 65 • CastSpell 36, 0 • set\_timer "gate", 3000 |
| event\_timer · 28 | e.timer=="start" | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523a_madman.lua#L31) tormentors, tightens, muscles, exerts, body • stop\_timer "start" • spawn2 a\_haunt · 392104, 0, 0, NPC.X-15, NPC.Y-15, NPC.Z, NPC.Heading |
| event\_timer · 33 | e.timer=="gate" | depop\_with\_timer |
| event\_signal · - | — | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523a_madman.lua#L41) \[still desire it\] · outrageously, embarrassed, converse, outburst, somewhat · gratitude · variable • [L41 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523a_madman.lua#L41) desire |

## I04259

**a spirit** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/a_spirit.lua)

NPC candidates 392105

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_guardian\_tormentor · 392106, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_spawn · - | — | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/a_spirit.lua#L9) understand, free |

## I04245

**Dizzl Nulzik** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Dizzl_Nulzik.lua)

NPC candidates 34147

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Dizzl_Nulzik.lua#L2) Takish, Hiz, Palace, Grounds, takish-hiz |

## I04246

**Dorn B-Dynn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Dorn_B-Dynn.lua)

NPC candidates 34082

**Inputs** · hail / business / zimbittle sent me / mukk / goonda

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Dorn_B-Dynn.lua#L6) \[business\] · Either, courteous, business, chitchat, greeting, shelter · directions, question |
| event\_say · 7 | e.message:findi("business") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Dorn_B-Dynn.lua#L8) business, mission, sent · question |
| event\_say · 9 | e.message:findi("zimbittle sent me") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Dorn_B-Dynn.lua#L10) Grobb, Zimbittle, certainly, although, passwrod, stench, though · standing, question |
| event\_say · 11 | e.message:findi("mukk") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Dorn_B-Dynn.lua#L12) \[Goonda\] · Zimbittle, Kraagia, Bashers, Grobb, Goonda, disrupted, tolerate, longer, stench, hands · request, standing • SummonItem Sealed Letter #18886 |
| event\_say · 14 | e.message:findi("goonda") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Dorn_B-Dynn.lua#L15) Karana, Goonda, Ogre, western, charge, planes, shaman, seems · directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04247

**Efrelle Treiui** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Efrelle_Treiui.lua)

NPC candidates 34146

**Inputs** · hail / problem / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L4 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Efrelle_Treiui.lua#L4) Takish, Hiz, Within, Compact, takish-hiz |
| event\_say · 14 | e.message:findi("hail") | [L15 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Efrelle_Treiui.lua#L15) \[problem\] · Efrelle, Treiui, Takish, Hiz, takish-hiz, ancestors, darkness, brought, friends · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Efrelle_Treiui.lua#L15) problem |
| event\_say · 16 | e.message:findi("problem") | [L17 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Efrelle_Treiui.lua#L17) \[interested\] · Efrelle, Treiui, Takish, Hiz, Jeweled, Guard, That's, interested, takish-hiz, themselves, intruder, organize · conflict, question · variable • [L17 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Efrelle_Treiui.lua#L17) interested |
| event\_say · 18 | e.message:findi("interested") | [L19 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Efrelle_Treiui.lua#L19) Efrelle, Treiui, Jeweled, Guard, necessary, progress, afford, impede, allow · variable |

## I04248

**Guard Brendyl** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Guard_Brendyl.lua)

NPC candidates 34042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Guard_Brendyl.lua#L3) Time · conflict · variable |

## I04249

**Guard Fintran** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Guard_Fintran.lua)

NPC candidates 34043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Guard_Fintran.lua#L3) Time · conflict · variable |

## I04250

**Guard Stoutman** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Guard_Stoutman.lua)

NPC candidates 34045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Guard_Stoutman.lua#L3) Time · conflict · variable |

## I04260

**player** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/player.lua)

See the source for control flow or shared behavior.

## I04251

**Ruanya Windleaf** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Ruanya_Windleaf.lua)

Empty file. No dialogue inferred.

## I04252

**Shelie Dikop** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Shelie_Dikop.lua)

Empty file. No dialogue inferred.

## I04253

**Soulbinder Ragni** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Soulbinder_Ragni.lua)

NPC candidates 34125

See the source for control flow or shared behavior.

## I04254

**Tarakix V-Rasym** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Tarakix_V-Rasym.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/Tarakix_V-Rasym.lua#L2) Takish, Hiz, Sunken, Library, takish-hiz |

## I04241

**Translocator Ionie** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523Translocator_Ionie.lua)

Empty file. No dialogue inferred.

## I04242

**Verrell Cogswin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nro/%2523Verrell_Cogswin.lua)

Empty file. No dialogue inferred.

