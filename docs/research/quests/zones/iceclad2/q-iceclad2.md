# iceclad2 · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a lost pirate](#q02000) · [Adinel Jailbar](#q01967) · [Ami](#q01968) · [an agitated snowfang](#q02001) · [Avatar of Below](#q01969) · [Balix Misteyes](#q01970) · [Bilf](#q01971) · [Captain Nalot](#q01972) · [Corudoth](#q01973) · [enraged walrus](#q02004) · [Ergrez Shortpaw](#q01974) · [Errgriz](#q01975) · [Garou](#q01976) · [General Bragmur](#q01964) · [General Bragmur](#q01977) · [Graktar Bluehammer](#q01978) · [Grizlin Bloodfang](#q01979) · [Joshel the Large](#q01980) · [Keref Spiritspear](#q01981) · [Lodizal](#q01982) · [Madan Eflik](#q01983) · [Masurt Dok](#q01984) · [Nelet Durzit](#q01985) · [Nilham the Chef](#q01986) · [Novyak the Lookout](#q01987) · [pirate runners skiff](#q02005) · [player](#q02006) · [rabid snow cougar](#q02007) · [Ratop](#q01988) · [Relit](#q01989) · [Rendap](#q01990) · [Ritap](#q01991) · [script init](#q02008) · [shawleight](#q02002) · [Snowfang fisher](#q01965) · [Snowfang fisher](#q01992) · [Snowfang icehunter](#q01966) · [Snowfang spearguard](#q01993) · [Sojan the Sleepless](#q01994) · [Soulbinder Cubnitskin](#q01995) · [stormfeather](#q02003) · [Traboh](#q01996) · [Translocator Remina](#q01997) · [Tsilos the Swabby](#q01998) · [Xorbinasticalus Zimralicus](#q01999)

## Q02000

**a lost pirate** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/a_lost_pirate.lua)

NPC candidates 110057

**Inputs** · hail / not lost / map / gone / second part / third part / find the part / chapter p

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/a_lost_pirate.lua#L3) Arrr, Grrr, Ahoy, Teep, twitches, shivers, corner, growls, little · question |
| event\_say · 4 | e.message:findi("not lost") | [L5 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/a_lost_pirate.lua#L5) Hehehe, Yah, straight, aren't, stares, ain't, crazy |
| event\_say · 6 | e.message:findi("map") | [L7 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/a_lost_pirate.lua#L7) Mention, explorin', ourselves, drawin', sobered, island |
| event\_say · 8 | e.message:findi("gone") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/a_lost_pirate.lua#L9) Aye, Fore, knowin', started, walkin', bowled, second |
| event\_say · 10 | e.message:findi("second part") | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/a_lost_pirate.lua#L11) Bertox, Cold, Soon, Another, somethin', squawkin', feathers, flappin', nothin' |
| event\_say · 12 | e.message:findi("third part") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/a_lost_pirate.lua#L13) Huh, Nice, Last, Seems, everythin', couldn't, stumbled, wandered, floated · directions, standing, question |
| event\_say · 14 | e.message:findi("find the part") | [L15 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/a_lost_pirate.lua#L15) Its, Ami, readable, thinkin', funeral, puttin', laughs · request, directions • SummonCursorItem Map Binding #17053 |
| event\_say · 17 | e.message:findi("chapter p") | [L18 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/a_lost_pirate.lua#L18) Yah, Ami's, Thats, Yer, rememberin', wantin', pieces, stares, fifth · directions, question |
| event\_trade · 25 | Pieces of the Iceclad Map #30046 | [L26 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/a_lost_pirate.lua#L26) Har, You're, Let's, Hold, finished, shuffles, crazier, haven't, towards • QuestReward Completed Map of Iceclad #30047 · XP 50000 · coin 0c 0s 0g 0p • spawn2 rabid\_snow\_cougar · 110012, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01967

**Adinel Jailbar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Adinel_Jailbar.lua)

NPC candidates 110074

**Inputs** · hail / yes / stuff \| where

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Adinel_Jailbar.lua#L3) collection, machinery, supplies, trousers, leaving · question |
| event\_say · 4 | e.message:findi("yes") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Adinel_Jailbar.lua#L5) anywhere, lookin', pegleg, canna, stuff |
| event\_say · 6 | e.message:findi("stuff") or e.message:findi("where") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Adinel_Jailbar.lua#L7) You're, questions, startin' |

## Q01968

**Ami** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ami.lua)

NPC candidates 110062

**Inputs** · hail / scurvy dog / bosun / grammar manual / chapter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ami.lua#L3) Arrrr, answering, intently, reading, colors, gibbet |
| event\_say · 4 | e.message:findi("scurvy dog") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ami.lua#L5) Nice, pretty, bosun, book, meet |
| event\_say · 6 | e.message:findi("bosun") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ami.lua#L7) Yup, Cap'n, practice, grammar, protect, charge, manual |
| event\_say · 8 | e.message:findi("grammar manual") | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ami.lua#L9) chapter, missing, usually, moment, though |
| event\_say · 10 | e.message:findi("chapter") | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ami.lua#L11) Chapter, Walk, memorized, mizenmast, borrowed, pirates, proudly · question |
| event\_trade · 18 | Chapter P #30042 | [L19 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ami.lua#L19) Pirate, Put, Heh, excitedly, scratches, intently, platinum, supposed · gratitude, trade · variable • QuestReward Pirate Grammar Manual #18962 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02001

**an agitated snowfang** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/an_agitated_snowfang.lua)

NPC candidates 110015

**Inputs** · hail / magic thing

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 90000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/an_agitated_snowfang.lua#L7) Furless, Say, troubles, quickly, shivers, attack, growls · request, gratitude, conflict, question · variable |
| event\_say · 8 | e.message:findi("magic thing") | QuestReward Chapter P #30042 · XP 0 · coin 0c 0s 0g 0p • stop\_timer "depop" • depop |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## Q01969

**Avatar of Below** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Avatar_of_Below.lua)

NPC candidates 110026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Runed Coldain Prayer Shawl #1199 or Runed Coldain Prayer Shawl #8895 | [L5 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Avatar_of_Below.lua#L5) Avatar, Shawl, Brell, dissipated, shimmering, blessing, emanate, infused · variable • [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Avatar_of_Below.lua#L7) Dain, immediately, events • [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Avatar_of_Below.lua#L8) Yar, Coldain, crazy • QuestReward Blessed Coldain Prayer Shawl #1200 · XP 100000 · coin 0c 0s 0g 0p • depop 110019 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01970

**Balix Misteyes** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Balix_Misteyes.lua)

NPC candidates 110043

**Inputs** · hail / shaman / listening / dangerous creatures / hunt

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Balix_Misteyes.lua#L3) Outlander, Share, Balix, Shaman, Snowfangs, nothing, little, tribe, fire · greeting |
| event\_say · 4 | e.message:findi("shaman") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Balix_Misteyes.lua#L5) Little, listening, listen, shaman, waters, tribe · request |
| event\_say · 6 | e.message:findi("listening") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Balix_Misteyes.lua#L7) Maybe, Hard, creatures, dangerous, nothing, happen, listen |
| event\_say · 8 | e.message:findi("dangerous creatures") | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Balix_Misteyes.lua#L9) Most, Garou, Evil, Snowfang, dangerous, islands, spirits, always, breath · hunt |
| event\_say · 10 | e.message:findi("hunt") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Balix_Misteyes.lua#L11) Garou, Its, Snowfangs, cleansing, cougar's, powerful, talisman, service · hunt, gratitude |
| event\_trade · 18 | Skin of the Garou #30055 + Bloody Cougar Bone #30032 | [L19 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Balix_Misteyes.lua#L19) Powerful, Snowfang, scratches, talisman, hitting, working, bloody · gratitude • QuestReward Garou Bone Club #30056 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01971

**Bilf** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Bilf.lua)

NPC candidates 110056

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "roll", 70000 |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Bilf.lua#L9) Shove, Can't, Hehehe, scoutin', we're, busy, mate · question |
| event\_say · 8>10 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110054) | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Bilf.lua#L11) Har, Scoutin, Yah, scoutin', doin', thats |
| event\_say · 8>13 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110055) | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Bilf.lua#L14) Har, Scoutin, Yah, scoutin', doin', thats |
| event\_timer · 21 | count == 1 | [L22 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Bilf.lua#L22) Har, handcarved, favorin', bones, rolls, today |
| event\_timer · 23 | count == 2 | [L24 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Bilf.lua#L24) Bah, handcarved, loaded, rolls, dice, pair |
| event\_timer · 23>25 | count == 2 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110055) | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Bilf.lua#L26) Har, nothin', loaded, ain't, chips, lose |
| event\_timer · 28 | count == 3 | [L29 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Bilf.lua#L29) Time, feelin', strange, couple, throws, chips |

## Q01972

**Captain Nalot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Captain_Nalot.lua)

NPC candidates 110069

**Inputs** · hail / bad fish / boat / mean / funny / map / member of your crew

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Captain_Nalot.lua#L3) Garrr, Another, eyepatch, metallic, someones, blubber, covered · question |
| event\_say · 4 | e.message:findi("bad fish") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Captain_Nalot.lua#L5) Yer, blubber, smellin, treadin, aren't, callin · question · variable |
| event\_say · 6 | e.message:findi("boat") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Captain_Nalot.lua#L7) Arrrr, What's, dangerous, anythin', yerself, aren't, crusty · question |
| event\_say · 8 | e.message:findi("mean") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Captain_Nalot.lua#L9) Thats, Arrr, remember, anyhin', devious, always, either · gratitude |
| event\_say · 10 | e.message:findi("funny") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Captain_Nalot.lua#L11) Think, everyone, asked, dunno, funny, guess · question |
| event\_say · 12 | e.message:findi("map") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Captain_Nalot.lua#L13) adventure, wantin', member, thing, we've · question |
| event\_say · 14 | e.message:findi("member of your crew") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Captain_Nalot.lua#L15) Anyways, blubbing, hoistin', gettin', yellied, beller · directions |
| event\_trade · 22 | Completed Map of Iceclad #30047 | [L23 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Captain_Nalot.lua#L23) Arrr, Har, Captain, Nalot, Being, accidentally, conveniently, adjustment, plunderin', pillagin' · variable • QuestReward Eyepatch of Plunder #30008 · XP 50000 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Rum Box Key #30040 + Locked Rum Box #30039 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Captain_Nalot.lua#L26) Land, Gimme, nevermind, unlocked, tonight, things, havin · question • QuestReward Capt. Nalot's Triple Strength Rum #30034 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01973

**Corudoth** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Corudoth.lua)

NPC candidates 110037

**Inputs** · hail / owes helssen / great foes / abrams / key / halldor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Corudoth.lua#L3) examination, completely, actually, creature, ignore |
| event\_say · 4 | e.message:findi("owes helssen") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Corudoth.lua#L5) Nothing, Bah, didn't, leave, proof, race, sent · standing, question |
| event\_say · 6 | e.message:findi("great foes") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Corudoth.lua#L7) Rosh, Poor, Abrams, Tower, Frozen, Shadow, anti-morality, depravtity, researched, defeated, destined · hunt |
| event\_say · 8 | e.message:findi("abrams") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Corudoth.lua#L9) Abrams, Arcanum, sacrificed, possesion, suffering, tormented, grievous · request, hunt, directions, question |
| event\_say · 10 | e.message:findi("key") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Corudoth.lua#L11) Rosh, Tower, Abrams, Arcanum, Halldor, Coldain, transformation, expedition, lightning, underwent, ambushed |
| event\_say · 12 | e.message:findi("halldor") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Corudoth.lua#L13) Halldor, Helssen, Veeshan, Thurgadin, adventurer, comraderie, friendship, horrendous, stronger · hunt, standing, conflict |
| event\_trade · 20 | Inscribed Velium Tablet #1710 | [L21 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Corudoth.lua#L21) Fine, Helssen, Years, Icy, Mugs, During, frustration, adventures, mercenary, traveled, ancient · directions • QuestReward Lock of Dwarven Hair #1711 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02004

**enraged walrus** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/enraged_walrus.lua)

NPC candidates 110014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | depop\_with\_timer 110013 |
| event\_death\_complete · - | — | spawn2 an\_agitated\_snowfang · 110015, 0, 0, 2049, 852, -31.80, 0 |

## Q01974

**Ergrez Shortpaw** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua)

NPC candidates 110010

**Inputs** · skinning / important / armor / favor / low quality cougarskin / medium quality cougarskin / high quality cougarskin / low quality dire wolf fur / medium quality dire wolf fur

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "skin", 120000 |
| event\_timer · - | — | [L6 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L6) cleaning, skinning, works, furs |
| event\_say · 10 | e.message:findi("skinning") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L11) important, hunters, animal, things, catch |
| event\_say · 12 | e.message:findi("important") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L13) Life, important, knowledge, anymore, clothes, covers |
| event\_say · 14 | e.message:findi("armor") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L15) islands, wanting, animal, armors, armor |
| event\_say · 16 | e.message:findi("favor") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L17) Snowfangs, materials, stronger, wanting, cougar, lately · request |
| event\_say · 18 | e.message:findi("low quality cougarskin") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L19) Keeps, healthy, gnolls, walrus, meat, skin · request |
| event\_say · 20 | e.message:findi("medium quality cougarskin") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L21) Grrrrr, cutting, shells |
| event\_say · 22 | e.message:findi("high quality cougarskin") | [L23 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L23) Smells, mammoth, growls, loudly, making, things · request |
| event\_say · 24 | e.message:findi("low quality dire wolf fur") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L25) Bad, Bindings, furless, sewing, skull, small, bark · request |
| event\_say · 26 | e.message:findi("medium quality dire wolf fur") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L27) skinning, though, cloak, rocks, rock |
| event\_trade · 34 | Medium Quality Cougarskin #30064 + Cutting Shells #30065 + Cutting Shells #30065 | [L35 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L35) skinning, awhile, sewing, works • QuestReward Cougarskin Boots #30020 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 37 | High Quality Cougarskin #30030 + Mammoth Meat #13407 + Mammoth Meat #13407 | [L38 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L38) skinning, awhile, sewing, works • QuestReward Cougarskin Mask #30027 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Low Quality Cougarskin #30031 + Walrus Meat #30097 + Walrus Meat #30097 | [L41 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L41) skinning, awhile, sewing, works • QuestReward Cougarskin Sleeves #30028 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 43 | Medium Quality Dire Wolf Fur #30025 + Skinning Rock #30062 + Skinning Rock #30062 | [L44 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L44) skinning, awhile, sewing, works • QuestReward Dire Wolf-Hide Cloak #25019 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 46 | Low Quality Dire Wolf Fur #30024 + Bark Bindings #30063 + Bark Bindings #30063 | [L47 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ergrez_Shortpaw.lua#L47) skinning, awhile, sewing, works • QuestReward Direwolf Fur Hood #30029 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01975

**Errgriz** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Errgriz.lua)

NPC candidates 110084

**Inputs** · hail / learning / furs / things do you make

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Errgriz.lua#L3) Errrr, learning, master · question |
| event\_say · 4 | e.message:findi("learning") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Errgriz.lua#L5) None, tailoring, learning, skinning, master, clean |
| event\_say · 6 | e.message:findi("furs") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Errgriz.lua#L7) master, things, clean, makes, furs |
| event\_say · 8 | e.message:findi("things do you make") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Errgriz.lua#L9) Headcoverings, Master, training, hunting, quality, strong, things · directions |
| event\_trade · 16 | High Quality Dire Wolf Fur #30023 | [L17 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Errgriz.lua#L17) Grrr, Sorry, Maybe, progress, watches, growls, master, scrape · directions • QuestReward Wolf Fur Earcovers #30037 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01976

**Garou** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Garou.lua)

NPC candidates 110002

See the source for control flow or shared behavior.

## Q01964

**General Bragmur** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/%23General_Bragmur.lua)

NPC candidates 110033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Expedition Orders #8897 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/%23General_Bragmur.lua#L5) Kromrif, closely, learned, allign, follow, gnomes • spawn2 #General\_Bragmur\_ · 110019, 64, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01977

**General Bragmur** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/General_Bragmur.lua)

NPC candidates 110033

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/General_Bragmur.lua#L3) kindly, leave, voice, busy, down · standing |
| event\_trade · 10 | Approved Issue Kit #8898 | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/General_Bragmur.lua#L11) Finally, Dain, proceeding, arrival, begins, gotten, orders • spawn2 #General\_Bragmur · 110017, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01978

**Graktar Bluehammer** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Graktar_Bluehammer.lua)

NPC candidates 110078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Large Note #25102 | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Graktar_Bluehammer.lua#L5) Vkjor, Felkak, Eastern, Wastes, Tower, Frozen, Shadows, fortnight, mercenary, traveling, fighting, possible · request, hunt, question • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 7 | Signet Ring #25193 | [L8 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Graktar_Bluehammer.lua#L8) Felkak's, Though, outstretched, delivering, willingly, passing, saddens · request, gratitude • Faction Kromrif #419 1 • Faction Kromzek #448 1 • Faction Coldain #406 -1 • Faction Claws of Veeshan #430 -1 • QuestReward none · XP 15000 · coin 0c 0s 0g 5p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01979

**Grizlin Bloodfang** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Grizlin_Bloodfang.lua)

NPC candidates 110008

**Inputs** · hail / harpoon / strong staff / bone / strong rope

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Grizlin_Bloodfang.lua#L3) Grizlin, Keref, Maybe, weaponsmaker, important, outlander, friend, hunter · request, directions, question |
| event\_say · 4 | e.message:findi("harpoon") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Grizlin_Bloodfang.lua#L5) Harpoon, Grizlin, strong, staff, thing, bone, hard |
| event\_say · 6 | e.message:findi("strong staff") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Grizlin_Bloodfang.lua#L7) Strong, plentiful, properly, harpoon, outland, always · directions |
| event\_say · 8 | e.message:findi("bone") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Grizlin_Bloodfang.lua#L9) Mightiest, powerful, harpoon, mighty, strong, blade |
| event\_say · 10 | e.message:findi("strong rope") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Grizlin_Bloodfang.lua#L11) Maybe, furless, harpoon, mighty, strong, break · directions |
| event\_trade · 18 | Runed Totem Staff #6310 + Whale Bone #30050 + Tinkered Rope #30049 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Grizlin_Bloodfang.lua#L19) Grizlin, Groumshak, inspects, crafted, furless, harpoon, finely · request • Faction Snowfang Gnolls #439 1 • Faction Ulthork #431 -1 • QuestReward Rune Shafted Harpoon #30052 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01980

**Joshel the Large** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Joshel_the_Large.lua)

NPC candidates 110038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Joshel_the_Large.lua#L3) That's, Large, Icebreaker, wantin', island, cause, gonna, best |

## Q01981

**Keref Spiritspear** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Keref_Spiritspear.lua)

NPC candidates 110050

**Inputs** · hail / vengeful winter / new home / groumshak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Keref_Spiritspear.lua#L3) Bark, Snowfang, vengeful, furless, mighty, people, winter |
| event\_say · 4 | e.message:findi("vengeful winter") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Keref_Spiritspear.lua#L5) Tribe, snowfang, vengeful, strong, winter, leave · directions, standing, conflict |
| event\_say · 6 | e.message:findi("new home") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Keref_Spiritspear.lua#L7) Keref, Aroooooooo, Someday, Groumshak, become, family, mighty, brave, north · directions |
| event\_say · 8 | e.message:findi("groumshak") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Keref_Spiritspear.lua#L9) Groumshak, Keref, protection, snowfang, vengeful, furless, harpoon · request, gratitude |
| event\_trade · 16 | Rune Shafted Harpoon #30052 | [L17 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Keref_Spiritspear.lua#L17) Groumshak, Snowfang, astonishment, intricately, feeling, harpoon, protect · request, directions, gratitude, warning • Faction Snowfang Gnolls #439 3 • Faction Ulthork #431 -1 • QuestReward Icy Totem of Protection #30051 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01982

**Lodizal** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Lodizal.lua)

NPC candidates 110003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 1 | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Lodizal.lua#L3) swinging, slowly, sniffs, looks, turns |
| event\_waypoint\_arrive · 4 | e.wp == 4 | [L5 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Lodizal.lua#L5) destruction, stretching, angrily, village, behind |
| event\_waypoint\_arrive · 6 | e.wp == 6 | [L7 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Lodizal.lua#L7) quenched, satiated, bellows, feeding, towards |
| event\_waypoint\_arrive · 6>8 | e.wp == 6 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110050) | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Lodizal.lua#L9) distrust, horrible, realizes, monster, relaxes |
| event\_waypoint\_arrive · 6>11 | e.wp == 6 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110008) | [L12 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Lodizal.lua#L12) distrust, horrible, realizes, monster, relaxes |
| event\_waypoint\_arrive · 6>14 | e.wp == 6 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110010) | [L15 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Lodizal.lua#L15) distrust, horrible, realizes, monster, relaxes |
| event\_waypoint\_arrive · 17 | e.wp == 7 | [L18 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Lodizal.lua#L18) flippers, thrashes, bellows, promise, death · conflict |

## Q01983

**Madan Eflik** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Madan_Eflik.lua)

NPC candidates 110040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "rub", 3000000 |
| event\_timer · - | — | [L6 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Madan_Eflik.lua#L6) Stay, Sojan, clockwork, shouldn't, violently, biscuits, imbecile · directions, question · variable |
| event\_timer · 7 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110066) | [L8 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Madan_Eflik.lua#L8) solemnly, ground, stares, sighs |

## Q01984

**Masurt Dok** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Masurt_Dok.lua)

NPC candidates 110058

**Inputs** · hail / triple strength / ingredient

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Masurt_Dok.lua#L3) That's, Masert, Course, Captain, Nalot's, Triple, Strength, weren't, called, bosun, drunk, dock |
| event\_say · 4 | e.message:findi("triple strength") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Masurt_Dok.lua#L5) Aye, Warms, Captain, Nalot, Can't, ingredients, stomach, better, brings, leader · directions |
| event\_say · 6 | e.message:findi("ingredient") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Masurt_Dok.lua#L7) Best, Captain, brewer, mate |

## Q01985

**Nelet Durzit** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nelet_Durzit.lua)

NPC candidates 110059

**Inputs** · hail / cold

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nelet_Durzit.lua#L3) h-h-h-i, sneezes, across, wipes, hand • DoAnim 52 |
| event\_say · 2>5 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110060) | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nelet_Durzit.lua#L6) Nelet, anymore, really, cold, gets, talk |
| event\_say · 8 | e.message:findi("cold") | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nelet_Durzit.lua#L9) Rendap, chattering, n-n-nilham, sh-sh-shot, c-cursed, clenched |
| event\_trade · 16 | Capt. Nalot's Triple Strength Rum #30034 | [L17 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nelet_Durzit.lua#L17) Rendap, Nelet, clockwork, greedily, doubles, trinket, drinks · trade • QuestReward Rough Silver Chain #30033 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 16>18 | Capt. Nalot's Triple Strength Rum #30034 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110060) | [L19 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nelet_Durzit.lua#L19) Nelet, That'll, Suck, Least, shiverin', anymore, laughs, points, ain't · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01986

**Nilham the Chef** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nilham_the_Chef.lua)

NPC candidates 110065

**Inputs** · hail / cat / crate / stay / piratism / bad thing / learn more words

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nilham_the_Chef.lua#L3) Ahoy, piratisms, guessin', visitin', section, welcome · greeting, question · variable |
| event\_say · 4 | e.message:findi("cat") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nilham_the_Chef.lua#L5) anythin', thinkin', ghostly, glimmer, knocked · standing |
| event\_say · 6 | e.message:findi("crate") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nilham_the_Chef.lua#L7) Prexus, Cap'n, thrilled, anyone, remind, cause, crate |
| event\_say · 8 | e.message:findi("stay") | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nilham_the_Chef.lua#L9) There's, Don't, excitement, starin', yerself, grins, hurt |
| event\_say · 10 | e.message:findi("piratism") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nilham_the_Chef.lua#L11) Aye, Cap'n, Nalot, That's, supposed, grammar, pirates, manual, pirate |
| event\_say · 12 | e.message:findi("bad thing") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nilham_the_Chef.lua#L13) somethin', anythin', anymore, books, cause |
| event\_say · 14 | e.message:findi("learn more words") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nilham_the_Chef.lua#L15) That's, Cause, Thats, Arrr, Avast, Ahoy, section, decide, pirate, pretty, things |
| event\_trade · 22 | Pirate Grammar Manual #18962 | [L23 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Nilham_the_Chef.lua#L23) Wow, Bilgewater, Barnacle, Blast, Nilham, blunderhead, actually, startin', ballast, brained · gratitude • QuestReward Ice Forged Shackles #30041 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01987

**Novyak the Lookout** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Novyak_the_Lookout.lua)

NPC candidates 110070

**Inputs** · hail / staring / Lookout

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "guys", 2400000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Novyak_the_Lookout.lua#L7) staring, can't, gotta, water, keep · question |
| event\_say · 8 | e.message:findi("staring") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Novyak_the_Lookout.lua#L9) Yup, That's, Erm, lookout, matey, mean |
| event\_say · 10 | e.message:findi("Lookout") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Novyak_the_Lookout.lua#L11) Aye, Someone's, accident, everyone, pretty, things, gotta |
| event\_timer · - | — | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Novyak_the_Lookout.lua#L16) Guys, down · question |

## Q02005

**pirate runners skiff** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/pirate_runners_skiff.lua)

NPC candidates 843

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 17 · 14 | e.wp == 9 | MovePC 34, -1116, 525, -6, 0 |

## Q02006

**player** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/player.lua)

See the source for control flow or shared behavior.

## Q02007

**rabid snow cougar** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/rabid_snow_cougar.lua)

NPC candidates 110012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "attack", 1000 |
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_timer · 7 | e.timer == "attack" | stop\_timer "attack" |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |

## Q01988

**Ratop** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ratop.lua)

NPC candidates 110052

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ratop.lua#L3) Squawk, Pieces, eight |
| event\_say · 2>4 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110053) | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ratop.lua#L5) knucklehead, tinkered, parrots, pirates, raider · question • [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ratop.lua#L6) Youll, Arg, needin |

## Q01989

**Relit** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Relit.lua)

NPC candidates 110063

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Relit.lua#L3) Oooerrrr, Avast, Traboh, bilge, brain · question |

## Q01990

**Rendap** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Rendap.lua)

NPC candidates 110060

**Inputs** · hail / sight / coast

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Rendap.lua#L3) Arrr, Swab, Another, Arr, Plenty, mainlander, starboards, frostbite, stomach, better · question |
| event\_say · 4 | e.message:findi("sight") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Rendap.lua#L5) \[stick to the coast\] · Sights, Yar, Lots, Snow, Har, friendly', provided, hearing, island, pumas' · question |
| event\_say · 6 | e.message:findi("coast") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Rendap.lua#L7) Yar, anythin', remember, shoulder, findin', pirates · standing |

## Q01991

**Ritap** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ritap.lua)

NPC candidates 110053

**Inputs** · hail / tinkered rope

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ritap.lua#L3) Avast, raiders, messin, pirate, shovin, likes |
| event\_say · 2>4 | e.message:findi("hail") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110052) | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ritap.lua#L5) Squawk, Pieces, eight • [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ritap.lua#L6) knucklehead, tinkered, parrots, pirates, raider · question • [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ritap.lua#L7) Youll, Arg, needin |
| event\_say · 9 | e.message:findi("tinkered rope") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ritap.lua#L10) Batten, Ahl, needin, ransom, talkin, yapper, beard · request |
| event\_trade · 17 | Frost Giant Scout Beard #30048 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Ritap.lua#L18) Arg, blubberbeards, prisoners, captured, together, nostril · request • Faction Pirates of Iceclad #447 1 • QuestReward Tinkered Rope #30049 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02008

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "shawleight" |
| file · - | — | load\_encounter "stormfeather" |

## Q02002

**shawleight** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua)

NPC candidates 110017, 110019, 110026, 110069

**Inputs** · runed coldain prayer shawl

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| FirstGeneralSpawn · - | — | set\_timer "depop", 1800000 |
| FirstGeneraltimer · - | — | depop |
| GeneralWaypoint · 10 | e.wp == 2 | [L11 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua#L11) Coldain, South, West, Charge, tracking, wolves, found · directions • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 Kromrif\_dire\_wolf · 110025, 0, 0, 7518, -3524, 163, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 Kromrif\_tracking\_wolf · 110020, 0, 0, 7594, -3558, 164, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 Kromrif\_tracking\_wolf · 110020, 0, 0, 7606, -3552, 160, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 Kromrif\_tracking\_wolf · 110020, 0, 0, 7583, -3566, 162, 0 |
| GeneralWaypoint · 16 | e.wp == 4 | AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 frost\_giant\_skirmisher · 110022, 0, 0, 7221, -2243, 175, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 frost\_giant\_skirmisher · 110022, 0, 0, 7237, -2238, 176, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 frost\_giant\_skirmisher · 110022, 0, 0, 7208, -2254, 168, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 frost\_giant\_skirmisher · 110022, 0, 0, 7228, -2231, 176, 0 |
| GeneralWaypoint · 21 | e.wp == 6 | AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 Commander\_Kvarid · 110023, 0, 0, 5837, -1053, 193, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 frost\_giant\_skirmisher · 110022, 0, 0, 5894, -1128, 190, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 frost\_giant\_skirmisher · 110022, 0, 0, 5905, -1122, 191, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 frost\_giant\_skirmisher · 110022, 0, 0, 5884, -1139, 184, 0 |
| GeneralWaypoint · 26 | e.wp == 15 | AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 Kromrif\_tracking\_wolf · 110020, 0, 0, 2216, 1502, 50, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 Kromrif\_tracking\_wolf · 110020, 0, 0, 2232, 1512, 54, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 Kromrif\_tracking\_wolf · 110020, 0, 0, 2206, 1495, 48, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 Kromrif\_tracking\_wolf · 110020, 0, 0, 2224, 1514, 54, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 Kromrif\_tracking\_wolf · 110020, 0, 0, 2205, 1487, 51, 0 |
| GeneralWaypoint · 32 | e.wp == 18 | AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 Commander\_Vjorik · 110024, 0, 0, 2654, 3753, 273, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 frost\_giant\_skirmisher · 110022, 0, 0, 2610, 3759, 265, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 frost\_giant\_skirmisher · 110022, 0, 0, 2624, 3722, 272, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 frost\_giant\_skirmisher · 110022, 0, 0, 2508, 3766, 264, 0 • AddToHateList eq.get\_entity\_list():GetMobByNpcTypeID(110019), 1 • spawn2 frost\_giant\_skirmisher · 110022, 0, 0, 2599, 3748, 263, 0 |
| GeneralWaypoint · 38 | e.wp == 24 | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua#L39) located, gnomes, nearby, camp · question • [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua#L40) Yar, bearded, scruvy, dwarf, hill • [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua#L41) Arrrrrrrrrrr |
| GeneralWaypoint · 42 | e.wp == 28 | MoveTo 1305, 4590, 75, 64, true • signal Captain\_Nalot · 110069, 1 |
| GeneralWaypoint · 45 | e.wp == 29 | [L46 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua#L46) Hrm, scuffin' · question • [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua#L47) Captian, Nalot, proposition · greeting |
| GeneralWaypoint · 48 | e.wp == 30 | [L49 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua#L49) Arrrrrr · question • [L50 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua#L50) Velium, tinkerin', sharing, surplus, return, favor · request |
| GeneralWaypoint · 51 | e.wp == 31 | [L52 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua#L52) Velium, matey, hear, lets · question • [L53 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua#L53) Dain, Icebreaker, Antonica, Kromrif, reinforcements, preparing, represent, against, needin' · request |
| GeneralWaypoint · 54 | e.wp == 32 | [L55 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua#L55) Coldain, Iceclad, Giants, Zek, impressive, continue, increase, overtake, shoulder · request, question • unique\_spawn Avatar\_of\_Below · 110026, 0, 0, 1310, 4573, 84, 0 |
| AvatarSpawn · - | — | set\_timer "depop", 1800000 |
| AvatarTimer · - | — | depop |
| AvatarSay · 68 | e.message:findi("runed coldain prayer shawl") | [L69 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/shawleight.lua#L69) Coldain, closer, sacred, rune |
| NalotSignal · - | — | set\_timer "return", 300000 |
| NalotTimer · - | — | move\_to 1325, 4639, 74, 126, true |
| NalotTimer · - | — | stop\_timer "return" |
| event\_encounter\_load · - | — | register\_npc\_event "shawleight" Event.spawn 110017 FirstGeneralSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "shawleight" Event.timer 110017 FirstGeneraltimer |
| event\_encounter\_load · - | — | register\_npc\_event "shawleight" Event.waypoint\_arrive 110019 GeneralWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "shawleight" Event.spawn 110026 AvatarSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "shawleight" Event.timer 110026 AvatarTimer |
| event\_encounter\_load · - | — | register\_npc\_event "shawleight" Event.say 110026 AvatarSay |
| event\_encounter\_load · - | — | register\_npc\_event "shawleight" Event.signal 110069 NalotSignal |
| event\_encounter\_load · - | — | register\_npc\_event "shawleight" Event.timer 110069 NalotTimer |

## Q01965

**Snowfang fisher** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/%23Snowfang_fisher.lua)

NPC candidates 110013

**Inputs** · hail / curse / bad magic / offering

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/%23Snowfang_fisher.lua#L3) Furless, snowfang, curse, wants · question |
| event\_say · 4 | e.message:findi("curse") | [L5 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/%23Snowfang_fisher.lua#L5) Ever, Rest, fisher-gnolls, scribbles, snowfang, stretchy, believe |
| event\_say · 6 | e.message:findi("bad magic") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/%23Snowfang_fisher.lua#L7) Snowfang, Offering, badness, believe, broken, friend, giving · request, standing |
| event\_say · 8 | e.message:findi("offering") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/%23Snowfang_fisher.lua#L9) Offering, anything, spirits, insult, string, strong · request, directions |
| event\_trade · 16 | Strong Wooden Branch #30295 + Strong Raptor Gut #30296 | [L17 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/%23Snowfang_fisher.lua#L17) parchment, explodes, gigantic, offering, broken · request, standing • spawn2 enraged\_walrus · 110014, 0, 0, NPC.X, NPC.Y, NPC.Z, 128 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01992

**Snowfang fisher** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Snowfang_fisher.lua)

NPC candidates 110047

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "fishing", math.random(90000,150000) |
| event\_timer · 6 | e.timer == "fishing" | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Snowfang_fisher.lua#L8) growls, little, barks, hooks, pulls • stop\_timer "fishing" • set\_timer "fishing", math.random(90000,150000) |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Snowfang_fisher.lua#L15) Quiet, Maybe, vengeful, furless, spirits, spirit, anger · standing |

## Q01966

**Snowfang icehunter** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/%23Snowfang_icehunter.lua)

NPC candidates 110007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "fish", 600000 |
| event\_timer · 6 | e.timer == "fish" | [L8 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/%23Snowfang_icehunter.lua#L8) variable |

## Q01993

**Snowfang spearguard** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Snowfang_spearguard.lua)

NPC candidates 110046

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Snowfang_spearguard.lua#L3) Another, Strange, furless, looking, sniffs, though, chase · standing |

## Q01994

**Sojan the Sleepless** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Sojan_the_Sleepless.lua)

NPC candidates 110066

**Inputs** · hail / conversation

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Sojan_the_Sleepless.lua#L3) Otherwise, conversation, biscuits, bleary, stares, alone · trade, standing |
| event\_say · 4 | e.message:findi("conversation") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Sojan_the_Sleepless.lua#L5) Since, earmuffs, talkin', listen, favor, gotta · question |
| event\_trade · 12 | Coldain Toolset #25104 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Sojan_the_Sleepless.lua#L13) Uhhh, fixing, ground, moment, things, drops · gratitude • QuestReward Receipt #20474 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 15 | Wolf Fur Earcovers #30037 | [L16 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Sojan_the_Sleepless.lua#L16) blissfully, protected, earmuffs, familiar, another · directions • QuestReward Fine Gold Chain #30038 |
| event\_trade · 18 | Golden Broken Key #30057 + Fine Gold Chain #30038 | [L19 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Sojan_the_Sleepless.lua#L19) Aye, Gimme, Don't, anythin', eyeglass, perfect, studies, minute · variable • QuestReward Rum Box Key #30040 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01995

**Soulbinder Cubnitskin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Soulbinder_Cubnitskin.lua)

NPC candidates 110072

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Soulbinder_Cubnitskin.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Soulbinder_Cubnitskin.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02003

**stormfeather** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/encounters/stormfeather.lua)

NPC candidates 110214, 110005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| StormfeatherSpawn · - | — | set\_timer "chance", 1000 |
| Stormfeathertimer · 6 | e.timer == "chance" | stop\_timer "chance" |
| Stormfeathertimer · 6>8 | e.timer == "chance" → math.random(100) \< 50 | unique\_spawn Stormfeather · 110005, 48, 0, 850, 6042, 194, 193 |
| Stormfeathertimer · 6>10 | e.timer == "chance" → otherwise | depop\_with\_timer |
| StormfeatherDeath · - | — | depop\_with\_timer 110214 |
| event\_encounter\_load · - | — | register\_npc\_event "stormfeather" Event.spawn 110214 StormfeatherSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "stormfeather" Event.timer 110214 Stormfeathertimer |
| event\_encounter\_load · - | — | register\_npc\_event "stormfeather" Event.death\_complete 110005 StormfeatherDeath |

## Q01996

**Traboh** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Traboh.lua)

NPC candidates 110064

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Traboh.lua#L3) Arrr, Blast, Can't, Shove, bilgewater, guardin', unsavory, wharfrat, brain · question |

## Q01997

**Translocator Remina** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Translocator_Remina.lua)

NPC candidates 1501023

**Inputs** · hail / North Ro

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Translocator_Remina.lua#L3) \[North Ro\] · North, malfunctioning, gnomes, boats, seems · directions |
| event\_say · 4 | e.message:findi("North Ro") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Translocator_Remina.lua#L5) Teleporting, North, travels, safe · directions • MovePC 34, -920, 790, 1, 396 |

## Q01998

**Tsilos the Swabby** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Tsilos_the_Swabby.lua)

NPC candidates 110068

**Inputs** · hail / yelling

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Tsilos_the_Swabby.lua#L3) Tsilos, swabbie, yelling, except, places, decks |
| event\_say · 4 | e.message:findi("yelling") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Tsilos_the_Swabby.lua#L5) everyone, ordering, shouting, nervous, yelling |
| event\_say · 4>6 | e.message:findi("yelling") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110069) | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Tsilos_the_Swabby.lua#L7) Codsarnit, matches, batten, pirate, ain't, gonna · question |
| event\_signal · - | — | [L13 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Tsilos_the_Swabby.lua#L13) Cap'n, shivers, t-tough, pirate, tough, y-yes |

## Q01999

**Xorbinasticalus Zimralicus** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Xorbinasticalus_Zimralicus.lua)

NPC candidates 110039

**Inputs** · hail / magic.\* advisor / original member / scroll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Xorbinasticalus_Zimralicus.lua#L3) Finally, Ahoy, Shiver, Ritual, Nice, considers, biscuits, bloomers, horrible, protocol · greeting, standing |
| event\_say · 4 | e.message:findi("magic.\* advisor") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Xorbinasticalus_Zimralicus.lua#L5) encampment, specialty, mystical, original, magical · directions |
| event\_say · 4>6 | e.message:findi("magic.\* advisor") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(110069) | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Xorbinasticalus_Zimralicus.lua#L7) Don't, Arrr, porthole, knowin', pirates, comin', quaint • [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Xorbinasticalus_Zimralicus.lua#L8) Erm, Arrrr, Aye, skipper |
| event\_say · 10 | e.message:findi("original member") | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Xorbinasticalus_Zimralicus.lua#L11) Captain, Nalot, Xorbin, remembering, artifacts, practiced, catching, finishes · trade |
| event\_say · 12 | e.message:findi("scroll") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/iceclad2/Xorbinasticalus_Zimralicus.lua#L13) Scrolls, Because, Marvn, They're, collection, everywhere, unexplored, ice-based, searching · trade, standing |

