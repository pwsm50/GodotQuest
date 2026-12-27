# Iceclad Ocean · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[110115](#i03058) · [a lost pirate](#i03086) · [Ami](#i03059) · [an agitated snowfang](#i03087) · [Avatar of Below](#i03060) · [Balix Misteyes](#i03061) · [Captain Nalot](#i03062) · [Commander Kvarid](#i03063) · [Commander Vjorik](#i03064) · [Corudoth](#i03065) · [enraged walrus](#i03088) · [Ergrez Shortpaw](#i03066) · [Errgriz](#i03067) · [Fazzle Thumpkin](#i03068) · [General Bragmur](#i03069) · [General Bragmur](#i03070) · [Giligatabbus Igglebix](#i03071) · [Graktar Bluehammer](#i03072) · [Grizlin Bloodfang](#i03073) · [Joshel the Large](#i03074) · [Keref Spiritspear](#i03075) · [Lookout Larithim](#i03076) · [Madan Eflik](#i03077) · [Nelet Durzit](#i03078) · [Nilham the Chef](#i03079) · [Novyak the Lookout](#i03080) · [player](#i03089) · [Polar Kraken](#i03055) · [Ratop](#i03081) · [Ritap](#i03082) · [Snowfang fisher](#i03083) · [Sojan the Sleepless](#i03084) · [Soulbinder Cubnitskin](#i03085) · [Translocator Kurione](#i03056) · [Vas Thorel](#i03057)

## I03058

**110115** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/110115.lua)

Empty file. No dialogue inferred.

## I03086

**a lost pirate** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua)

NPC candidates 110057

**Inputs** · hail / not lost / map / gone / second part / third part / i will find the parts / chapter p

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L11) twitches, growls, little • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L12) Arrr, Grrr, Ahoy, Teep, mate • [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L13) shivers, corner, little, notice, drool • [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L14) ain't, lost · question |
| event\_say · 15 | e.message:findi("not lost") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L16) stares, gleam, grins • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L17) Hehehe, Yah, straight, aren't, ain't, crazy, sound |
| event\_say · 18 | e.message:findi("map") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L19) nods • [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L20) explorin', ourselves, drawin', island, myself • [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L21) Mention, sobered, seems |
| event\_say · 22 | e.message:findi("gone") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L23) Aye, Fore, knowin', started, walkin', bowled, second |
| event\_say · 24 | e.message:findi("second part") | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L25) shivers • [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L26) Bertox, Cold, Soon, Another, somethin', squawkin', feathers, flappin', nothin' |
| event\_say · 27 | e.message:findi("third part") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L28) Huh, Nice, Last, Seems, everythin', couldn't, stumbled, wandered, floated · directions, standing, question |
| event\_say · 29 | e.message:findi("i will find the parts") | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L30) laughs • [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L31) Its, Ami, readable, thinkin', funeral, puttin', cover · request, directions • SummonItem Map Binding #17053 |
| event\_say · 33 | e.message:findi("chapter p") | [L34 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L34) stares, water • [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L35) Yah, Ami's, Thats, Yer, rememberin', wantin', pieces, fifth, looks · directions, question |
| event\_trade · 40 | Pieces of the Iceclad Map #30046 | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L41) widely, grins, slaps • [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L42) Har, You're, Let's, Hold, finished, shuffles, crazier, haven't, pieces • [L43 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/a_lost_pirate.lua#L43) towards, figure, starts, crawl, darts • AddEXP 50000 • SummonItem Completed Map of Iceclad #30047 • spawn2 a\_rabid\_snow\_cougar · 110613, 0, 0, 1002, 6354, -32.09, 130 • AddToHateList NPC, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03059

**Ami** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua)

NPC candidates 110062

**Inputs** · hail / ye scurvy dog / a bosun / grammar manual / chapter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L10) answering, intently, reading, flips, pages • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L11) colors, gibbet, scurvy, strike, crimp • [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L12) smiles, flips, pages • [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L13) Arrrr |
| event\_say · 14 | e.message:findi("ye scurvy dog") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L15) Nice, pretty, bosun, book, meet |
| event\_say · 16 | e.message:findi("a bosun") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L17) Yup, Cap'n, practice, grammar, protect, charge, manual |
| event\_say · 18 | e.message:findi("grammar manual") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L19) moment, shows, book, nods • [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L20) chapter, missing, usually, though, share |
| event\_say · 21 | e.message:findi("chapter") | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L22) nods • [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L23) Chapter, Walk, memorized, mizenmast, borrowed, batten, guess • [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L24) proudly, looks • [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L25) pirates, best · question |
| event\_trade · 30 | Chapter P #30042 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L31) Pirate, Put, Heh, scratches, intently, platinum, supposed, needing · gratitude, trade · variable • [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ami.lua#L32) reading, grins, goes • SummonItem Pirate Grammar Manual #18962 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03087

**an agitated snowfang** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/an_agitated_snowfang.lua)

NPC candidates 110091

**Inputs** · hail / magic thing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/an_agitated_snowfang.lua#L10) shivers, growls, itself • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/an_agitated_snowfang.lua#L11) Furless, Say, troubles, quickly, attack, shaman, thanks · request, gratitude, conflict, question · variable |
| event\_say · 12 | e.message:findi("magic thing") | SummonItem Chapter P #30042 • stop\_timer "despawn" • depop |
| event\_spawn · - | — | set\_timer "despawn", 40000 |
| event\_timer · 24 | e.timer == "despawn" | stop\_timer "despawn" • depop |

## I03060

**Avatar of Below** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Avatar_of_Below.lua)

Empty file. No dialogue inferred.

## I03061

**Balix Misteyes** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Balix_Misteyes.lua)

NPC candidates 110043

**Inputs** · hail / shaman / listening / dangerous creatures / garou \| hunt it for you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Balix_Misteyes.lua#L10) Outlander, Share, Balix, Shaman, Snowfangs, nothing, little, tribe, fire · greeting |
| event\_say · 11 | e.message:findi("shaman") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Balix_Misteyes.lua#L12) Little, listening, listen, shaman, waters, tribe · request |
| event\_say · 13 | e.message:findi("listening") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Balix_Misteyes.lua#L14) Maybe, Hard, creatures, dangerous, nothing, happen, listen |
| event\_say · 15 | e.message:findi("dangerous creatures") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Balix_Misteyes.lua#L16) breath, growls • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Balix_Misteyes.lua#L17) Most, Garou, Evil, Snowfang, dangerous, islands, spirits, always, magics · hunt |
| event\_say · 18 | e.message:findi("garou") or e.message:findi("hunt it for you") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Balix_Misteyes.lua#L19) Garou, Its, Snowfangs, cleansing, cougar's, powerful, talisman, service · hunt, gratitude |
| event\_trade · 24 | Skin of the Garou #30055 + Bloody Cougar Bone #30032 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Balix_Misteyes.lua#L25) scratches, working, bloody, pulls, bone • [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Balix_Misteyes.lua#L26) Powerful, Snowfang, talisman, hitting, safer, thing, hold · gratitude • SummonItem Garou Bone Club #30056 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03062

**Captain Nalot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Captain_Nalot.lua)

NPC candidates 110069

**Inputs** · hail / bad fish / boat / mean / funny / map / real member of your crew

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Captain_Nalot.lua#L11) eyepatch, metallic, covered, squints • [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Captain_Nalot.lua#L12) Garrr, Another, someones, blubber, yellied, beller, didn't · question |
| event\_say · 13 | e.message:findi("bad fish") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Captain_Nalot.lua#L14) Yer, blubber, smellin, treadin, aren't, callin · question · variable |
| event\_say · 15 | e.message:findi("boat") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Captain_Nalot.lua#L16) Arrrr, What's, dangerous, anythin', yerself, aren't, crusty · question |
| event\_say · 17 | e.message:findi("mean") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Captain_Nalot.lua#L18) Thats, Arrr, remember, anyhin', devious, always, either · gratitude |
| event\_say · 19 | e.message:findi("funny") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Captain_Nalot.lua#L20) Think, everyone, asked, dunno, funny, guess · question |
| event\_say · 21 | e.message:findi("map") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Captain_Nalot.lua#L22) adventure, wantin', member, thing, we've · question |
| event\_say · 23 | e.message:findi("real member of your crew") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Captain_Nalot.lua#L24) Anyways, blubbing, hoistin', gettin', yellied, beller · directions |
| event\_trade · 29 | Rum Box Key #30040 + Locked Rum Box #30039 | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Captain_Nalot.lua#L30) Land, Gimme, nevermind, unlocked, tonight, things, havin · question • SummonItem Capt. Nalot's Triple Strength Rum #30034 |
| event\_trade · 32 | Completed Map of Iceclad #30047 | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Captain_Nalot.lua#L33) Arrr, Har, adjustment, plunderin', pillagin', plannin', perfect · variable • [L34 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Captain_Nalot.lua#L34) Being, accidentally, conveniently, eyepatch, mention, forget • AddEXP 50000 • SummonItem Eyepatch of Plunder #30008 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03063

**Commander Kvarid** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Commander_Kvarid.lua)

Empty file. No dialogue inferred.

## I03064

**Commander Vjorik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Commander_Vjorik.lua)

Empty file. No dialogue inferred.

## I03065

**Corudoth** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Corudoth.lua)

NPC candidates 110037

**Inputs** · hail / owes helssen \| owe helssen / great foes / abrams / key / petcas

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Corudoth.lua#L10) examination, completely, actually, creature, ignore |
| event\_say · 11 | e.message:findi("owes helssen") or e.message:findi("owe helssen") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Corudoth.lua#L12) Nothing, Bah, didn't, leave, proof, sent · standing, question · variable |
| event\_say · 13 | e.message:findi("great foes") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Corudoth.lua#L14) Rosh, Poor, Abrams, Tower, Frozen, Shadow, anti-morality, depravtity, researched, defeated, destined · hunt |
| event\_say · 15 | e.message:findi("abrams") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Corudoth.lua#L16) Abrams, Arcanum, sacrificed, possesion, suffering, tormented, grievous · request, hunt, directions, question |
| event\_say · 17 | e.message:findi("key") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Corudoth.lua#L18) Rosh, Tower, Abrams, Arcanum, Petcas, Coldbeard, Coldain, transformation, expedition, lightning, underwent, ambushed |
| event\_say · 19 | e.message:findi("petcas") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Corudoth.lua#L20) Petcas, Helssen, Veeshan, Coldain, Thurgadin, adventurer, comraderie, friendship, horrendous, stronger · hunt, standing, conflict · variable |
| event\_trade · 25 | Inscribed Velium Tablet #1710 | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Corudoth.lua#L27) Fine, Helssen, Years, Icy, Mugs, During, frustration, adventures, mercenary, traveled, ancient · directions • AddEXP 1000 • SummonItem Lock of Dwarven Hair #1711 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03088

**enraged walrus** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/enraged_walrus.lua)

NPC candidates 110093

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 an\_agitated\_snowfang · 110091, 0, 0, 2049, 852, -31.8, 264 |

## I03066

**Ergrez Shortpaw** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua)

NPC candidates 110010

**Inputs** · hail / what armor / what favor / medium quality dire wolf fur / low quality dire wolf fur / medium quality cougarskin / high quality cougarskin / skinning / important / low quality cougarskin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L11) cleaning, skinning, works, furs |
| event\_say · 12 | e.message:findi("what armor") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L13) islands, wanting, animal, armors, armor |
| event\_say · 14 | e.message:findi("what favor") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L15) Snowfangs, materials, stronger, wanting, cougar, lately · request |
| event\_say · 16 | e.message:findi("medium quality dire wolf fur") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L17) skinning, though, cloak, rocks, rock |
| event\_say · 18 | e.message:findi("low quality dire wolf fur") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L19) Bad, Bindings, furless, sewing, skull, small, bark · request |
| event\_say · 20 | e.message:findi("medium quality cougarskin") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L21) Grrrrr, cutting, shells |
| event\_say · 22 | e.message:findi("high quality cougarskin") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L23) Smells, mammoth, making, things, hurts, meats · request |
| event\_say · 24 | e.message:findi("skinning") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L25) important, hunters, animal, things, catch |
| event\_say · 26 | e.message:findi("important") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L27) Life, important, knowledge, anymore, clothes, covers |
| event\_say · 28 | e.message:findi("low quality cougarskin") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L29) Keeps, healthy, gnolls, walrus, winter, fatty · request |
| event\_trade · 34 | Medium Quality Cougarskin #30064 + Cutting Shells #30065 + Cutting Shells #30065 | [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L35) skinning, awhile, sewing, works • SummonItem Cougarskin Boots #30020 |
| event\_trade · 37 | High Quality Cougarskin #30030 + Mammoth Meat #13407 + Mammoth Meat #13407 | [L38 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L38) skinning, awhile, sewing, works • SummonItem Cougarskin Mask #30027 |
| event\_trade · 40 | Medium Quality Dire Wolf Fur #30025 + Skinning Rock #30062 + Skinning Rock #30062 | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L41) skinning, awhile, sewing, works • SummonItem Direwolf Fur Cloak #30018 |
| event\_trade · 43 | Low Quality Dire Wolf Fur #30024 + Bark Bindings #30063 + Bark Bindings #30063 | [L44 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L44) skinning, awhile, sewing, works • SummonItem Direwolf Fur Hood #30029 |
| event\_trade · 46 | Low Quality Cougarskin #30031 + Fatty Walrus Meat #30097 | [L47 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ergrez_Shortpaw.lua#L47) skinning, awhile, sewing, works • SummonItem Cougarskin Sleeves #30028 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03067

**Errgriz** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Errgriz.lua)

NPC candidates 110084, 110009

**Inputs** · hail / learning / clean / things

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Errgriz.lua#L8) \[learning\] · Errrr, learning, master · question |
| event\_say · 9 | e.message:findi("learning") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Errgriz.lua#L10) \[clean the furs\] · None, tailoring, learning, skinning, master, clean |
| event\_say · 11 | e.message:findi("clean") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Errgriz.lua#L12) \[makes things\] · master, things, clean, makes, furs |
| event\_say · 13 | e.message:findi("things") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Errgriz.lua#L14) Headcoverings, Master, training, hunting, quality, strong, things · directions |
| event\_trade · 20 | High Quality Dire Wolf Fur #30023 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Errgriz.lua#L21) progress, watches, growls, master, scrape • [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Errgriz.lua#L22) Grrr, Sorry, Maybe, ready, small, waste, fail, made · directions • SummonItem Wolf Fur Earcovers #30037 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03068

**Fazzle Thumpkin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Fazzle_Thumpkin.lua)

NPC candidates 110103

**Inputs** · hail / map \| warrior\_epic \| 18

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7>8 | player:Class() == "Warrior" → e.message:findi("hail") → qglobals\["warrior\_epic"\] == "17" | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Fazzle_Thumpkin.lua#L9) Damnable, Can't, Drat, Woe, interruptions, somewhere, surveying, blasted, haven't · directions, standing, question |
| event\_say · 6>12 | player:Class() == "Warrior" → e.message:findi("map") and qglobals\["warrior\_epic"\] == "18" | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Fazzle_Thumpkin.lua#L13) ice-covered, following, dreadful, remember, eastern • SummonItem ? #60324 |
| event\_trade · 22 | qglobals\["warrior\_epic"\] == "17" and ? #60323 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Fazzle_Thumpkin.lua#L23) \[map\] · Hooray, Hah, grateful, knapsack, special, pestle, found · question · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Fazzle_Thumpkin.lua#L23) See source • set\_global "warrior\_epic", "18", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03069

**General Bragmur** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/General_Bragmur.lua)

Empty file. No dialogue inferred.

## I03070

**General Bragmur** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/General_Bragmur_.lua)

Empty file. No dialogue inferred.

## I03071

**Giligatabbus Igglebix** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Giligatabbus_Igglebix.lua)

NPC candidates 110104

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → qglobals\["shadowknight\_epic"\] == "6" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Giligatabbus_Igglebix.lua#L7) arggg • SetLevel 66 • AddToHateList player, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03072

**Graktar Bluehammer** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Graktar_Bluehammer.lua)

NPC candidates 110076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 10 | Large Note #25102 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Graktar_Bluehammer.lua#L11) Vkjor, Felkak, Eastern, Wastes, Tower, Frozen, Shadows, fortnight, mercenary, traveling, fighting, possible · request, hunt, question • AddEXP 10000 • SummonItem Graktar's Signet Ring #25192 |
| event\_trade · 14 | Signet Ring #25193 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Graktar_Bluehammer.lua#L15) outstretched, swipes, hand, ring • [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Graktar_Bluehammer.lua#L16) Felkak's, Though, delivering, willingly, passing, saddens, become · request, gratitude • Faction Kromzek #448 5 • Faction Kromrif #419 5 • Faction King Tormax #429 5 • Faction Claws of Veeshan #430 -10 • Faction Coldain #406 -10 • AddEXP 25000 • AddMoneyToPP 0, 0, 0, 5, true |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03073

**Grizlin Bloodfang** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Grizlin_Bloodfang.lua)

NPC candidates 110008

**Inputs** · hail / harpoon / strong staff / bone / strong rope

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Grizlin_Bloodfang.lua#L10) Grizlin, Keref, Maybe, weaponsmaker, important, outlander, friend, hunter · request, directions, question |
| event\_say · 11 | e.message:findi("harpoon") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Grizlin_Bloodfang.lua#L12) Harpoon, Grizlin, strong, staff, thing, bone, hard |
| event\_say · 13 | e.message:findi("strong staff") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Grizlin_Bloodfang.lua#L14) Strong, plentiful, properly, harpoon, outland, always · directions |
| event\_say · 15 | e.message:findi("bone") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Grizlin_Bloodfang.lua#L16) Mightiest, powerful, harpoon, mighty, strong, blade |
| event\_say · 17 | e.message:findi("strong rope") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Grizlin_Bloodfang.lua#L18) Maybe, furless, harpoon, mighty, strong, break · directions |
| event\_trade · 23 | Runed Totem Staff #6310 + Whale Bone #30050 + Tinkered Rope #30049 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Grizlin_Bloodfang.lua#L24) See source • [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Grizlin_Bloodfang.lua#L25) Grizlin, inspects, crafted, harpoon, finely, forges • [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Grizlin_Bloodfang.lua#L26) Groumshak, furless, harpoon, weapon, fine, food · request • [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Grizlin_Bloodfang.lua#L27) harpoon, hands, head • SummonItem Rune Shafted Harpoon #30052 • Faction Snowfang Gnolls #439 30 • Faction Ulthork #431 -30 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03074

**Joshel the Large** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Joshel_the_Large.lua)

NPC candidates 110038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Joshel_the_Large.lua#L9) That's, Large, Icebreaker, wantin', island, cause, gonna, best |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03075

**Keref Spiritspear** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Keref_Spiritspear.lua)

NPC candidates 110050

**Inputs** · hail / vengeful winter / new home / groumshak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Keref_Spiritspear.lua#L10) Bark, Snowfang, vengeful, furless, mighty, people, winter |
| event\_say · 11 | e.message:findi("vengeful winter") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Keref_Spiritspear.lua#L12) Tribe, snowfang, vengeful, strong, winter, leave · directions, standing, conflict |
| event\_say · 13 | e.message:findi("new home") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Keref_Spiritspear.lua#L14) Keref, Aroooooooo, Someday, Groumshak, become, family, mighty, brave, north · directions |
| event\_say · 15 | e.message:findi("groumshak") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Keref_Spiritspear.lua#L16) Groumshak, Keref, protection, snowfang, vengeful, furless, harpoon · request, gratitude |
| event\_trade · 21 | Rune Shafted Harpoon #30052 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Keref_Spiritspear.lua#L22) astonishment, gasps • [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Keref_Spiritspear.lua#L23) Groumshak, Snowfang, harpoon, protect, danger, family, friend · request, directions, gratitude, warning • [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Keref_Spiritspear.lua#L24) intricately, feeling, carved, places, safety • SummonItem Icy Totem of Protection #30051 • Faction Snowfang Gnolls #439 30 • Faction Ulthork #431 -30 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03076

**Lookout Larithim** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Lookout_Larithim.lua)

NPC candidates 110102

**Inputs** · lirprin sent me \| Fatestealer \| 3 / hear the tale \| Fatestealer \| 3 / what happened then \| Fatestealer \| 3

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("lirprin sent me") and qglobals\["Fatestealer"\] == "3" | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Lookout_Larithim.lua#L5) \[hear the tale\] · Lirprin, Tis, Cap'n, Discord, Plane, Larithim, Arrrr, dramatically, continuing, guaranteed, landlubber, barnacles · request, standing, question · variable • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Lookout_Larithim.lua#L5) hear, tale |
| event\_say · 6 | e.message:findi("hear the tale") and qglobals\["Fatestealer"\] == "3" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Lookout_Larithim.lua#L7) \[what happened then\] · Allow, Sanam, Twasn't, Glaciersmash, Waves, Hoist, That's, Guess, frightenin', unrelentin', plunderin', followin', fortnight · request, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Lookout_Larithim.lua#L7) happened |
| event\_say · 8>9 | e.message:findi("what happened then") and qglobals\["Fatestealer"\] == "3" → qglobals\["rogue\_epic\_iceclad"\] == nil | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Lookout_Larithim.lua#L11) Arrr, Sanam, overboard, backside, barnacle, bucklin', capsized · request, question • set\_global "rogue\_epic\_iceclad", "1", 3, "H2" • SummonItem ? #52339 • depop\_all 110131 • depop\_all 110132 • spawn2 #Polar\_Kraken · 110131, 0, 0, 752, 2876, -85, 0 |
| event\_say · 8>16 | e.message:findi("what happened then") and qglobals\["Fatestealer"\] == "3" → otherwise | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Lookout_Larithim.lua#L17) Hrm, Had, Arrr, monstrosity, kraken'll, tentacled, hapless, sailors · standing |
| event\_trade · 24 | ? #52341 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Lookout_Larithim.lua#L25) Yar, Heres, matey, half • [L28 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Lookout_Larithim.lua#L28) Larithim's, confirmed, innocence • SummonItem ? #52342 • set\_global "rogue\_epic\_larithim", "1", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03077

**Madan Eflik** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Madan_Eflik.lua)

Empty file. No dialogue inferred.

## I03078

**Nelet Durzit** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Nelet_Durzit.lua)

NPC candidates 110059

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Capt. Nalot's Triple Strength Rum #30034 | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Nelet_Durzit.lua#L8) Rendap, Nelet, clockwork, greedily, doubles, trinket, drinks · trade • SummonItem Rough Silver Chain #30033 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03079

**Nilham the Chef** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Nilham_the_Chef.lua)

NPC candidates 110065

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Nilham_the_Chef.lua#L11) Ahoy, piratisms, visitin', section, welcome, didn't · greeting, question · variable |
| event\_trade · 16 | Pirate Grammar Manual #18962 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Nilham_the_Chef.lua#L17) Wow, actually, startin', thanks, chafe, cuffs · gratitude • SummonItem Ice Forged Shackles #30041 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03080

**Novyak the Lookout** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Novyak_the_Lookout.lua)

NPC candidates 110070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "1", 2400000 |
| event\_timer · - | — | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Novyak_the_Lookout.lua#L10) Guys, down · question |

## I03089

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>4>5 | NPC:Class() == "Rogue" and e.item.ID == 52340 → qglobals\["Fatestealer"\] == "3" → qglobals\["rogue\_chest\_ice"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "rogue\_chest\_ice", "1", 5, "F" |

## I03055

**Polar Kraken** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/%2523Polar_Kraken.lua)

NPC candidates 110131

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| event\_combat · 6 | e.joined | set\_timer "adds", 45\*1000 • set\_timer "blind", 12\*1000 • set\_next\_hp\_event 50 |
| event\_combat · 10 | otherwise | stop\_timer "adds" |
| event\_timer · 16 | e.timer=="depop" | depop\_all 110132 • depop |
| event\_timer · 19 | e.timer=="blind" | CastSpell 5597, NPC.HateRandom.ID |
| event\_timer · 21 | e.timer=="adds" | AddToHateList NPC.HateRandom, 1 • spawn2 #Krakling · 110132, 0, 0, NPC.X-30, NPC.Y, NPC.Z, NPC.Heading • AddToHateList NPC.HateRandom, 1 • spawn2 #Krakling · 110132, 0, 0, NPC.X+30, NPC.Y, NPC.Z, NPC.Heading • AddToHateList NPC.HateRandom, 1 • spawn2 #Krakling · 110132, 0, 0, NPC.X-30, NPC.Y-30, NPC.Z, NPC.Heading • AddToHateList NPC.HateRandom, 1 • spawn2 #Krakling · 110132, 0, 0, NPC.X-30, NPC.Y+30, NPC.Z, NPC.Heading |

## I03081

**Ratop** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ratop.lua)

Empty file. No dialogue inferred.

## I03082

**Ritap** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ritap.lua)

NPC candidates 110053

**Inputs** · hail / tinkered rope

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ritap.lua#L11) Avast, messing, raiders, shoving, pirate, knows |
| event\_say · 12 | e.message:findi("tinkered rope") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ritap.lua#L13) Batten, Ahl, talking, needin, ransom, yapper, beard · request |
| event\_trade · 18 | Frost Giant Scout Beard #30048 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ritap.lua#L19) Arg, blubberbeards, nostril, done, ye'v • [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ritap.lua#L20) together, braids, sturdy, beard, rope • [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Ritap.lua#L21) prisoners, captured, yerself, cap'n, we've · request • SummonItem Tinkered Rope #30049 • Faction Pirates of Iceclad #447 30 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03083

**Snowfang fisher** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Snowfang_fisher.lua)

NPC candidates 110035, 110036

**Inputs** · hail / what curse / magic / offering

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Snowfang_fisher.lua#L11) Furless, snowfang, curse, wants · question |
| event\_say · 12 | e.message:findi("what curse") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Snowfang_fisher.lua#L13) fisher-gnolls, mention, plagued, growls, curse • [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Snowfang_fisher.lua#L14) Ever, Rest, scribbles, snowfang, stretchy, believe, foolish |
| event\_say · 15 | e.message:findi("magic") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Snowfang_fisher.lua#L16) Snowfang, Offering, badness, believe, broken, friend, giving · request, standing |
| event\_say · 17 | e.message:findi("offering") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Snowfang_fisher.lua#L18) Offering, anything, spirits, insult, string, strong · request, directions |
| event\_trade · 23 | Strong Wooden Branch #30295 + Strong Raptor Gut #30296 | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Snowfang_fisher.lua#L24) offering, sniffs, relax, seems • [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Snowfang_fisher.lua#L25) broken, worthy, magic, maybe, thing · request, standing • [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Snowfang_fisher.lua#L26) parchment, explodes, gigantic, shadow, ocean • spawn2 enraged\_walrus · 110093, 0, 0, 2000, 1000, -31.9, 222.4 • AddToHateList player, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03084

**Sojan the Sleepless** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Sojan_the_Sleepless.lua)

NPC candidates 110066

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Sojan_the_Sleepless.lua#L11) Otherwise, conversation, biscuits, bleary, stares, alone · trade, standing |
| event\_trade · 16 | Fine Gold Chain #30038 + Golden Broken Key #30057 | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Sojan_the_Sleepless.lua#L17) Aye, Gimmie, Don't, eyeglass, anythin, perfect, studies, minute • SummonItem Rum Box Key #30040 |
| event\_trade · 19 | Wolf Fur Earcovers #30037 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Sojan_the_Sleepless.lua#L20) blissfully, protected, earmuffs, familiar, another · directions • SummonItem Fine Gold Chain #30038 |
| event\_trade · 22 | Coldain Toolset #25104 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Sojan_the_Sleepless.lua#L23) Uhhh, fixing, things, work · gratitude • [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Sojan_the_Sleepless.lua#L24) ground, moment, drops, seems, small |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03085

**Soulbinder Cubnitskin** · trade, say, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/Soulbinder_Cubnitskin.lua)

NPC candidates 110072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03056

**Translocator Kurione** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/%2523Translocator_Kurione.lua)

Empty file. No dialogue inferred.

## I03057

**Vas Thorel** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/%2523Vas_Thorel.lua)

NPC candidates 110108

**Inputs** · hail / Lantaric

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/%2523Vas_Thorel.lua#L5) curiously, brings, frigid, place, eyes · greeting, question · variable |
| event\_say · 6>8 | e.message:findi("Lantaric") → qglobals\["bardPQ"\] == "3" | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/%2523Vas_Thorel.lua#L9) Lantaric, Dar, Several, Kromzek, Although, Vas, Thorel, represented, undertaking, emissaries, attempted, conceived · directions • [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/%2523Vas_Thorel.lua#L10) Tormax, Follow, Kael, Kromzek, Escort, Lantaric, necromancers, information, involvement, mercenaries, dispatched · request, directions • spawn2 #Noble\_Oldencamp · 110123, 0, 0, 8859.7, -4502.8, 225.25, 390 • spawn2 #Amilia\_Verisue · 110128, 0, 0, 8859, -4525.8, 230.25, 390 • spawn2 #Nihilist Xeegarn · 110127, 0, 0, 8859, -4550, 230.25, 390 • spawn2 #Puella\_Opalis · 110126, 0, 0, 8859, -4475, 230.25, 390 • spawn2 #Locis\_V\`Sek · 110125, 0, 0, 8859, -4450, 230.25, 390 • spawn2 #a\_frost\_giant\_escort · 110129, 0, 0, 8879, -4465, 230, 390 • spawn2 #a\_frost\_giant\_escort · 110129, 0, 0, 8879, -4525, 230, 390 • spawn2 #a\_frost\_giant\_escort · 110129, 0, 0, 8879, -4585, 230, 390 • spawn2 #a\_frost\_giant\_warrior · 110130, 0, 0, 8879, -4495, 230, 390 • spawn2 #a\_frost\_giant\_warrior · 110130, 0, 0, 8879, -4555, 230, 390 • spawn2 #a\_frost\_giant\_warrior · 110130, 0, 0, 8879, -4435, 230, 390 |
| event\_trade · 30 | qglobals\["bardPQ"\] == "3" and ? #77603 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/iceclad/%2523Vas_Thorel.lua#L32) Lantaric, necromancers, informed, feeling, tidings, afraid · request, gratitude · variable • set\_global "bardPQ", "4", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

