# dreadspire · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a servant](#i01236) · [a skeletal musician](#i01237) · [an underling](#i01238) · [Ariahn Teller](#i01229) · [Arturos, Trainer of Bats](#i01222) · [Doorman](#i01223) · [Elizabeth Duncan](#i01224) · [Funerary Curate](#i01225) · [Gaelic the Small](#i01230) · [Irrissa the Seer](#i01231) · [Katina Duncan](#i01226) · [Leavor L\`Eriat](#i01227) · [Melion Pell, Minor Functionary](#i01228) · [Mr. Smotts](#i01232) · [Shadowmane Sage](#i01233) · [Shiliskin Councilor](#i01234) · [Ur-Koraag](#i01235)

## I01236

**a servant** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/a_servant.lua)

NPC candidates 351003

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/a_servant.lua#L3) allowed, mumbles, ground, guests, stares |

## I01237

**a skeletal musician** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/a_skeletal_musician.lua)

NPC candidates 351154, 351153, 351152, 351069

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/a_skeletal_musician.lua#L3) performing, speak, busy · directions |

## I01238

**an underling** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/an_underling.lua)

NPC candidates 351011

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/an_underling.lua#L3) allowed, mumbles, ground, guests, stares |

## I01229

**Ariahn Teller** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ariahn_Teller.lua)

NPC candidates 351087

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ariahn_Teller.lua#L3) Shhh, Silence, Quartet, selection, speaking, against, welcome, advise · greeting · variable |

## I01222

**Arturos, Trainer of Bats** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua)

NPC candidates 351015

**Inputs** · hail / children / Redfang / mere accident / beauty / strength / control or destroy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") and player:HasItem(52522) | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L4) Redfang, approach, favorite, happened, sniffs, eyes · request, question |
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L6) \[children\] · Probard, Cedric, Hanna, Ellis, Maximillion, Etrias, disappearance, children, swallows, alights, extends · standing |
| event\_say · 7 | e.message:findi("children") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L8) \[Redfang\] · Redfang, vermilion-hued, whereabouts, extended, covered, largest · standing |
| event\_say · 9 | e.message:findi("Redfang") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L10) Redfang, beautiful, creature, return, wonder, sighs · request, question |
| event\_say · 11 | e.message:findi("mere accident") | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L12) decision, sometime, affect, future, judged • [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L13) Demi, Plane, Blood, demi-plane, accident, consider, beliefs, fallacy · directions, conflict · variable |
| event\_say · 14 | e.message:findi("beauty") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L15) decision, sometime, affect, future, judged • [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L16) Master, meticulously, thoughtfully, reflection, tragically, attracted · variable |
| event\_say · 17 | e.message:findi("strength") | [L18 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L18) decision, sometime, affect, future, judged • [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L19) Master, thoughtfully, omnipotence, comparison, consider, possible · variable |
| event\_say · 20 | e.message:findi("control or destroy") | [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L21) decision, sometime, affect, future, judged • [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L22) Rumor, Hah, Demi, Plane, None, delightfully, thoughtfully, demi-plane, attention, cherished · hunt · variable |
| event\_trade · 28 | ? #52522 | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Arturos%252C_Trainer_of_Bats.lua#L29) \[mere accident / beauty / strength / control or destroy\] · Redfang's, Redfang, Demi, Plane, Blood, Master, individuals, demi-plane, recognized, dangerous, potential · hunt, directions, conflict, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01223

**Doorman** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Doorman.lua)

NPC candidates 351108

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Doorman.lua#L3) satisfaction, everything, honored, guest, hope · greeting |

## I01224

**Elizabeth Duncan** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Elizabeth_Duncan.lua)

NPC candidates 351020

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Elizabeth_Duncan.lua#L3) Bah, illumination, threatening, upstairs, visitors, purpose · question |

## I01225

**Funerary Curate** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Funerary_Curate.lua)

NPC candidates 351040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 75 |
| event\_hp · 6 | e.hp\_event == 75 | spawn2 a\_charred\_visitant · 351134, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 50 |
| event\_hp · 9 | e.hp\_event == 50 | spawn2 a\_repentant\_slave · 351135, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 25 |
| event\_hp · 12 | e.hp\_event == 25 | spawn2 a\_blood-soaked\_visitant · 351136, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I01230

**Gaelic the Small** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Gaelic_the_Small.lua)

NPC candidates 351000

**Inputs** · hail / invitation / unknown

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Gaelic_the_Small.lua#L3) \[invitation / unknown\] · Dreadspire, Either, Whatever, accommodating, inhabitants, motivations, invitation, character · greeting, standing · variable |
| event\_say · 4 | e.message:findi("invitation") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Gaelic_the_Small.lua#L5) Master, Stay, invitation, accepting, choosing, convey, guests · gratitude |
| event\_say · 6 | e.message:findi("unknown") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Gaelic_the_Small.lua#L7) Master's, bravery, circles, invited, suggest, suicide · request |

## I01231

**Irrissa the Seer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Irrissa_the_Seer.lua)

NPC candidates 351030

**Inputs** · hail / Disgusted / sorrowful / furious / apathetic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Irrissa_the_Seer.lua#L4) Graniteclaw, Allow, Rune, Etched, Stone, understanding, unpredictable, rune-etched, introduced, reflecting · directions · variable |
| event\_say · 5 | e.message:findi("Disgusted") | [L6 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Irrissa_the_Seer.lua#L6) decision, sometime, affect, future, judged • [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Irrissa_the_Seer.lua#L7) Master, Even, understandable, deplorable, disgusting, disposable, guardians |
| event\_say · 8 | e.message:findi("sorrowful") | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Irrissa_the_Seer.lua#L9) decision, sometime, affect, future, judged • [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Irrissa_the_Seer.lua#L10) Master's, understandable, predicament, another's, existence, horrible |
| event\_say · 11 | e.message:findi("furious") | [L12 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Irrissa_the_Seer.lua#L12) decision, sometime, affect, future, judged • [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Irrissa_the_Seer.lua#L13) Master, understandable, aberration, attempted, succeeded, response · hunt |
| event\_say · 14 | e.message:findi("apathetic") | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Irrissa_the_Seer.lua#L15) decision, sometime, affect, future, judged • [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Irrissa_the_Seer.lua#L16) convictions, decision, apathy, better, making · variable |
| event\_trade · 22 | ? #52523 | [L23 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Irrissa_the_Seer.lua#L23) \[Disgusted / sorrowful / furious / apathetic\] · Irrissa, Without, Disgusted, consequence, full-length, immortality, opportunity, realization · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01226

**Katina Duncan** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Katina_Duncan.lua)

NPC candidates 351017

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Katina_Duncan.lua#L3) Bah, illumination, threatening, upstairs, visitors, purpose · question |

## I01227

**Leavor L\`Eriat** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Leavor_L%2560Eriat.lua)

NPC candidates 351042

**Inputs** · hail / usual customer / know what you mean / supplies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Leavor_L%2560Eriat.lua#L3) \[usual customer\] · interesting, inventory, customer, welcome, aren't · directions, greeting, question |
| event\_say · 4 | e.message:findi("usual customer") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Leavor_L%2560Eriat.lua#L5) \[know what I mean\] · Folks, drachnid, vampires, yourself, allowed, aren't |
| event\_say · 6 | e.message:findi("know what you mean") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Leavor_L%2560Eriat.lua#L7) \[supplies\] · customers, encourage, potential, shouldn't, customer |
| event\_say · 8 | e.message:findi("supplies") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Leavor_L%2560Eriat.lua#L9) Nothing, Chef, Ioan, That's, Eventually, individuals, individual, customers, generally, specialty |

## I01228

**Melion Pell, Minor Functionary** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Melion_Pell%252C_Minor_Functionary.lua)

NPC candidates 351107

**Inputs** · hail / they / hunger / task / purchasable

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Melion_Pell%252C_Minor_Functionary.lua#L5) \[they\] · intrusions, needless, quarters, question, chamber · question |
| event\_say · 6 | e.message:findi("they") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Melion_Pell%252C_Minor_Functionary.lua#L7) \[hunger\] · Magnificent, Melion, Erudin, Fine, wet-behind-the-ears, information, completely, everything, bothering · hunt, question |
| event\_say · 8 | e.message:findi("hunger") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Melion_Pell%252C_Minor_Functionary.lua#L9) \[tasks\] · Master, Quartet, Erudin, Norrath, administering, opportunity, activities, knowledge, stupidest · directions, conflict |
| event\_say · 10 | e.message:findi("task") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Melion_Pell%252C_Minor_Functionary.lua#L11) \[purchasable\] · Hah, Melion, overestimate, information, purchasable, evaluating, everything · request, standing, question |
| event\_say · 12 | e.message:findi("purchasable") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/%2523Melion_Pell%252C_Minor_Functionary.lua#L13) authority, occupants, pleasing, whatever, station · directions, gratitude |

## I01232

**Mr. Smotts** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Mr%252E_Smotts.lua)

NPC candidates 351064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Mr%252E_Smotts.lua#L3) Mildly, Master, completely, destroyed, encourage, fortunate, minstrels · question |

## I01233

**Shadowmane Sage** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Shadowmane_Sage.lua)

NPC candidates 351109

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Shadowmane_Sage.lua#L3) curtly, nods |

## I01234

**Shiliskin Councilor** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Shiliskin_Councilor.lua)

NPC candidates 351106

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Shiliskin_Councilor.lua#L3) Speak, Melion, believe, someone, station, bother, moment |

## I01235

**Ur-Koraag** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ur-Koraag.lua)

NPC candidates 351072

**Inputs** · hail / forget / superiority / mortals is food / angry

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") and player:HasItem(52524) | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ur-Koraag.lua#L4) Shrunken, Head, Hatchet, Means, Koraag, Strong, ur-koraag, respect, trophy, share, tale · variable |
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ur-Koraag.lua#L6) Hatchet's, playthings, strangers, hurt · standing |
| event\_say · 7 | e.message:findi("forget") | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ur-Koraag.lua#L8) decision, sometime, affect, future, judged • [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ur-Koraag.lua#L9) Maybe, squinches, thousands, hundreds, distant, thought |
| event\_say · 10 | e.message:findi("superiority") | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ur-Koraag.lua#L11) decision, sometime, affect, future, judged • [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ur-Koraag.lua#L12) Life, Fighting, Blood, Underlings, Mortals, understand, squinches, contempt, drinkers, standing · conflict |
| event\_say · 13 | e.message:findi("mortals is food") | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ur-Koraag.lua#L14) decision, sometime, affect, future, judged • [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ur-Koraag.lua#L15) Maybe, indifference, squinches, drinkers, respect, thought · conflict |
| event\_say · 16 | e.message:findi("angry") | [L17 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ur-Koraag.lua#L17) decision, sometime, affect, future, judged • [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ur-Koraag.lua#L18) malicious, squinches, drinkers, selfish, thought · conflict · variable |
| event\_trade · 24 | ? #52524 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/dreadspire/Ur-Koraag.lua#L25) \[forget / superiority / mortals is food / angry\] · Shrunken, Head, Trophy, Mortal, Dreadspire, Lives, Thrown, Maybe, superiority, drinkers, follows, further, mortals · standing, conflict, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

