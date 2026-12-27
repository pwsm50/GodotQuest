# Southern Plains of Karana · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a hermit](#i06731) · [an adult elephant](#i06732) · [an interrogator](#i06733) · [Azibelle Spavin](#i06715) · [Baenar Swiftsong](#i06724) · [Brother Hayle](#i06716) · [Brother Qwinn](#i06717) · [Finnelzi Springworthy](#i06718) · [Glenfire Telzir](#i06719) · [Kelkim Menkia](#i06725) · [Lord Grimrot](#i06726) · [player](#i06734) · [Rendolf Deathbringer](#i06720) · [Shakrn Meadowgreen](#i06727) · [Tehana Elsent](#i06721) · [Theodore Exanthem](#i06722) · [Triathalon Running Shoes](#i06723) · [Ulan Meadowgreen](#i06728) · [Vhalen Nostrolo](#i06729) · [Yeka Ias](#i06730)

## I06731

**a hermit** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/a_hermit.lua)

NPC candidates 14064

**Inputs** · hail / sheet \| winds of karana / unkempt druids \| will help / will help / flute / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/a_hermit.lua#L8) Huh, devour, house, pets · question |
| event\_say · 9 | e.message:findi("sheet") or e.message:findi("winds of karana") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/a_hermit.lua#L10) Unkempt, Druids, Otherwise, sheets, cause, fight, truly, seek · directions, question |
| event\_say · 11 | e.message:findi("unkempt druids") and not e.message:findi("will help") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/a_hermit.lua#L12) Unkempt, Druids, preservation, sacrificed, vanishing, humanoid, animals |
| event\_say · 13 | e.message:findi("will help") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/a_hermit.lua#L14) Wise, Karana, Seek, Linaya, Sowlin, Fitting, decision, western, called, farmer, plains · request, directions, question |
| event\_say · 15 | e.message:findi("flute") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/a_hermit.lua#L16) Cordelia, favor, flute, named, bard · question |
| event\_say · 17 | e.message:findi("favor") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/a_hermit.lua#L18) Plains, Karana, Talym, Shoontar, Norrath's, creatures, murderer, stopped, search, flute · request, question |
| event\_trade · 25 | Human Heart #13854 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/a_hermit.lua#L26) Unkempt, Druids, Unfortunately, Cordelia, Unless, traveling, believe, friend, plains, sheet · gratitude, question • SummonItem Winds of Karana sheet 1 #13116 • Faction Unkempt Druids #324 10 • Faction Guards of Qeynos #262 -10 • Faction Jaggedpine Treefolk #272 -10 • Faction Surefall Protected Animals #343 10 • AddEXP 1000 |
| event\_trade · 34 | Barbarian Head #13913 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/a_hermit.lua#L35) Norrath's, Unkempt, Druids, senseless, slaughter, beasts, longer, flute · gratitude • SummonItem Cracked Flute #13310 • Faction Unkempt Druids #324 20 • Faction Guards of Qeynos #262 -5 • Faction Jaggedpine Treefolk #272 -15 • Faction Surefall Protected Animals #343 10 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06732

**an adult elephant** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/an_adult_elephant.lua)

NPC candidates 14198

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5785) → math.random(100) \<= 30 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/an_adult_elephant.lua#L9) impression, pattern, perfect, search, bags · directions |

## I06733

**an interrogator** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/an_interrogator.lua)

NPC candidates 14050

**Inputs** · hail / find Theodore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| send · - | — | unique\_spawn #Theodore\_Exanthem · 14146, 0, 0, -2680, -5465, 0, 384 |
| send · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/an_interrogator.lua#L5) Meet, Theodore, Exanthem, Hermit's, Bloodsabers, confession, follow, heads, house, both · request |
| event\_say · 9>10 | e.message:findi("hail") → n==5 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/an_interrogator.lua#L10) Interrogator's, Briefing · request |
| event\_say · 9>11 | e.message:findi("hail") → Q.until\_stage(e,6,7) | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/an_interrogator.lua#L12) Theodore, trail, lose · directions · variable |
| event\_say · 9>13 | e.message:findi("hail") → n==8 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/an_interrogator.lua#L15) Interrogator's, Badge, Velarte, Selire, North, Qeynos, 40, level · directions |
| event\_say · 17 | e.message:findi("find Theodore") and Q.until\_stage(e,6,7) | send send e |
| event\_trade · 21 | n==5 and Interrogator's Briefing #18292 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/an_interrogator.lua#L24) Theodore, Hermit's, confession, house, we're, lead · directions • AddEXP 1000 • unique\_spawn #Theodore\_Exanthem · 14146, 0, 0, -2680, -5465, 0, 384 |
| event\_trade · 25 | n==7 and Head of Markus Cachexia #2390 + Head of Morley Murrain #2391 + Theodore's Confession #2395 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/an_interrogator.lua#L27) Excellent, Interrogator, Badge, Velarte, Selire, North, Qeynos, 40, level, work · directions • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06715

**Azibelle Spavin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Azibelle_Spavin.lua)

NPC candidates 14196

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "gate", 6\*60\*1000 |
| event\_timer · 10 | e.timer=="gate" | CastSpell 36, 0 • set\_timer "depop", 3000 |
| event\_timer · 13 | e.timer=="gate" | stop\_timer "gate" • CastSpell 36, 0 • set\_timer "depop", 3000 |
| event\_timer · 17 | e.timer=="depop" | stop\_timer "depop" • depop\_with\_timer |
| event\_timer · 20 | e.timer=="dialog1" | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Azibelle_Spavin.lua#L22) That's, Let's, doesn't, fate, it's, show, soon • stop\_timer "dialog1" |
| event\_signal · 27 | e.signal == 1 | set\_timer "dialog1", 5\*60\*1000 |

## I06724

**Baenar Swiftsong** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua)

NPC candidates 14046

**Inputs** · hail / request / history / realm / gnome / face / ghouls / seen a child's ghost / doll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua#L13) horrible, mountain, bother, trying, write |
| event\_say · 14 | e.message:findi("request") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua#L15) \[history\] · history, request, tale · question |
| event\_say · 16 | e.message:findi("history") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua#L17) \[realm\] · earthly, torment, clears, strums, throat |
| event\_say · 18 | e.message:findi("realm") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua#L19) \[gnome\] · Estate, Unrest, Garanel, Rucksif, Quellious, Open, Fier, Dal, Koada, occasional, koada'dal, fier'dal, herself, anyone |
| event\_say · 20 | e.message:findi("gnome") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua#L21) \[face\] · Quellious, Faydwer, Garanel, Upon, Within, Eyes, tranquility, bloodshed, homelands, morning's, children · conflict |
| event\_say · 22 | e.message:findi("face") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua#L23) \[ghouls\] · Quellious, Garanel, Undead, Legend, Unrest, slaughter, continue, guarding, monsters, violence |
| event\_say · 24 | e.message:findi("ghouls") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua#L25) \[seen a child's ghost\] · children, haunting, child's, estate, ghosts · question |
| event\_say · 26 | e.message:findi("seen a child's ghost") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua#L27) \[doll\] · Curse, Baenar's, Pardon, cutthroat's, unfortunate, sometimes, accursed, birthday · request, directions, question |
| event\_say · 28 | e.message:findi("doll") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua#L29) What's, Whatever, Bah, Nevermind, Marfen, Binkdirple, sometimes, beating, further, invoice, forget · request, question • SummonItem Solusek Mining Company Invoice #20372 |
| event\_trade · 37 | Letter of Introduction #20373 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua#L38) \[request\] · Belious, Naliedin, Baenar, introduction, immortalize, audience, request, battle · directions, question |
| event\_trade · 39 | Note for Baenar #20371 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua#L40) Unless, Cyrah, Forgive, Unfortunately, Qeynos, Maligar, Serra, appearance, betrothed, innocent, marrying, merchant · conflict, question • SummonItem Note to Maligar #20368 |
| event\_trade · 43 | Maligar's Head #20367 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Baenar_Swiftsong.lua#L44) Even, Serra, Leave, instrument, overwhelms, contempt, daughter, everyone · standing • SummonItem Mahlin's Mystical Bongos #20366 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06716

**Brother Hayle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Hayle.lua)

NPC candidates 14173

**Inputs** · hail / proof of nobility / xicotl

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Hayle.lua#L8) Splitpaws, Rodcet, Nife, behind, fierce, cells, guide, light |
| event\_say · 9 | e.message:findi("proof of nobility") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Hayle.lua#L10) \[Xicotl\] · Testimony, Truth, Sword, Faith, Soulfire, Hall, Xicotl, returned, finally, require, battle, earned · gratitude |
| event\_say · 11 | e.message:findi("xicotl") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Hayle.lua#L12) Xicotl, Soulfire, Temple, Life, Mistmoore, Woe, Rodcet, Nife, shadowknight, frequently, attempted, attempt, invited |
| event\_trade · 20 | Temple Summons #18927 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Hayle.lua#L21) Temple, Life, Prime, Healer, Rodcet, Nife, Turn, Tyokan, Safe, strength, commune, journey, finish, needed · request, directions, gratitude, question • SummonItem T.O.L. 2020 #13306 • Faction Priests of Life #341 5 • Faction Knights of Thunder #280 5 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 5 • Faction Antonius Bayle #219 5 • AddEXP 200 |
| event\_trade · 30 | Sealed Note #18936 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Hayle.lua#L31) \[proof of nobility\] · Finally, Ariska, Soulfire, Per, Ariska's, Temple, Life, Hall, Truth, nobility, retrieve, degree, knight, orders · request • SummonItem Note #18937 • Faction Priests of Life #341 5 • Faction Knights of Thunder #280 5 • Faction Guards of Qeynos #262 5 • Faction Bloodsabers #221 -5 • Faction Antonius Bayle #219 5 • AddEXP 200 |
| event\_trade · 40 | Note #18937 + Brilliant Sword of Faith #13947 + Testimony #18828 + Glowing Sword Hilt #12197 |  |
| event\_trade · 40>41 | Note #18937 + Brilliant Sword of Faith #13947 + Testimony #18828 + Glowing Sword Hilt #12197 → fac \< 3 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Hayle.lua#L42) Soulfire, Rodcet, Nife, Marr, shadowknights, necromancers, yourself, trapped, called · standing • SummonItem SoulFire #5504 |
| event\_trade · 40>45 | Note #18937 + Brilliant Sword of Faith #13947 + Testimony #18828 + Glowing Sword Hilt #12197 → otherwise | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Hayle.lua#L46) Soulfire, yourself, proven, worthy, hold · standing • SummonItem Note #18937 • SummonItem Brilliant Sword of Faith #13947 • SummonItem Testimony #18828 • SummonItem Glowing Sword Hilt #12197 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06717

**Brother Qwinn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Qwinn.lua)

NPC candidates 14054

**Inputs** · hail / brotherhood of the lost circle / monks of the whistling fist / code of zan fi / interested monk / brother zephyl / idol of zan fi / return the headband

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Qwinn.lua#L4) \[Brotherhood of the Lost Circle\] · Brotherhood, Lost, Circle, greet |
| event\_say · 5 | e.message:findi("brotherhood of the lost circle") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Qwinn.lua#L6) \[monks of the Whistling Fist / Brother Zephyl / Code of Zan Fi\] · Whistling, Fist, Lost, Circle, Within, Brother, Zephyl, Code, Zan, forgotten, ancient, extinct, called, league · directions |
| event\_say · 7 | e.message:findi("monks of the whistling fist") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Qwinn.lua#L8) Whistling, Zan, Combine, Empire, brotherhood, destroyed, followed, reigned, supreme |
| event\_say · 9 | e.message:findi("code of zan fi") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Qwinn.lua#L10) \[interested monk\] · Code, Whistling, Fist, Thankfully, Zan, brotherhood, interested, pertaining, magically, contains · question |
| event\_say · 11 | e.message:findi("interested monk") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Qwinn.lua#L12) Solusek, Mining, Company, Targin, Rock, Silent, Fist, reappearance, brotherhood, headband, joining, kobolds · request, gratitude |
| event\_say · 13 | e.message:findi("brother zephyl") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Qwinn.lua#L14) \[idol of Zan Fi\] · Brother, Zephyl, Zan, Rathe, Mountains, searching, somewhere, vicinity, believe, return · request |
| event\_say · 15 | e.message:findi("idol of zan fi") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Qwinn.lua#L16) \[Brother Zephyl\] · Zan, Brother, Zephyl, brotherhood, secrets, return, reward, sacred · request, gratitude |
| event\_say · 17 | e.message:findi("return the headband") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Qwinn.lua#L18) earned, return, robe · request, gratitude |
| event\_trade · 25 | Code of Zan Fi #12316 + Purple Headband #10114 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Qwinn.lua#L26) Code, Whistling, Fist, agreement, headband, skilled, purple, proof • [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Brother_Qwinn.lua#L27) \[Brother Zephyl / return the headband\] · Code, Whistling, Fist, Brother, Zephyl, Jonathan's, Warsong, Into, brotherhood, containing, headband, needle, return · request, directions, gratitude • SummonItem Needle of the Void #12314 • AddEXP 2000 |
| event\_trade · 31 | Needle of the Void #12314 | SummonItem Purple Headband #10114 |
| event\_trade · 34 | Robe of the Lost Circle #12256 | SummonItem Purple Headband #10114 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06718

**Finnelzi Springworthy** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Finnelzi_Springworthy.lua)

NPC candidates 14190

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "gate", 6\*60\*1000 |
| event\_spawn · - | — | set\_timer "dialog1", 2\*1000 |
| event\_timer · 11 | e.timer=="gate" | stop\_timer "gate" • CastSpell 36, 0 • set\_timer "depop", 3000 |
| event\_timer · 15 | e.timer=="depop" | stop\_timer "depop" • depop\_with\_timer |
| event\_timer · 18 | e.timer=="dialog1" | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Finnelzi_Springworthy.lua#L20) unreliable, believe, waiting, can't, coven • stop\_timer "dialog1" • set\_timer "dialog2", 6\*1000 |
| event\_timer · 22 | e.timer=="dialog2" | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Finnelzi_Springworthy.lua#L24) mutters, breath • stop\_timer "dialog2" • signal #Glenfire\_Telzir · 14189, 1 |
| event\_timer · 26 | e.timer=="dialog3" | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Finnelzi_Springworthy.lua#L28) importaint, it's • stop\_timer "dialog3" • signal #Glenfire\_Telzir · 14189, 3 |
| event\_signal · 34 | e.signal == 2 | set\_timer "dialog2", 6\*1000 |
| event\_signal · 36 | e.signal == 3 | set\_timer "dialog3", 6\*1000 |

## I06719

**Glenfire Telzir** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Glenfire_Telzir.lua)

NPC candidates 14189

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "gate", 6\*60\*1000 |
| event\_timer · 9 | e.timer=="dialog1" | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Glenfire_Telzir.lua#L11) Finnelzi, glares • stop\_timer "dialog1" • signal #Rendolf\_Deathbringer · 14188, 1 |
| event\_timer · 13 | e.timer=="dialog2" | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Glenfire_Telzir.lua#L15) matter, weeks, none • stop\_timer "dialog2" • signal #Tehana\_Elsent · 14191, 2 |
| event\_timer · 17 | e.timer=="dialog3" | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Glenfire_Telzir.lua#L19) Shut, Fin • stop\_timer "dialog3" • signal #Azibelle\_Spavin · 14196, 1 |
| event\_timer · 21 | e.timer=="gate" | stop\_timer "gate" • CastSpell 36, 0 • set\_timer "depop", 3000 |
| event\_timer · 25 | e.timer=="depop" | stop\_timer "depop" • depop\_with\_timer |
| event\_signal · 32 | e.signal == 1 | set\_timer "dialog1", 6\*1000 |
| event\_signal · 34 | e.signal == 2 | set\_timer "dialog2", 6\*1000 |
| event\_signal · 36 | e.signal == 3 | set\_timer "dialog3", 6\*1000 |

## I06725

**Kelkim Menkia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Kelkim_Menkia.lua)

NPC candidates 14082

**Inputs** · hail / rare / wurms and drakes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Kelkim_Menkia.lua#L6) damnable, mangled, strings, gnolls, looks |
| event\_say · 7 | e.message:findi("rare") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Kelkim_Menkia.lua#L8) Zendrik, Wurmslayer, implies, strings, across, drakes, finest |
| event\_say · 9 | e.message:findi("wurms and drakes") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Kelkim_Menkia.lua#L10) Kelkim, chromodrac, wonderful, angrily, horizon, looking · hunt |
| event\_trade · 17 | Chromodrac Gut #20527 + Red Wurm Gut #20528 + Onyx Drake Gut #20529 | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Kelkim_Menkia.lua#L18) Safe, immediately, wonderful, snatches, strings, travels · request · variable • SummonItem Maestro's Symphony Page 25 #20377 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06726

**Lord Grimrot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Lord_Grimrot.lua)

NPC candidates 14134, 14143

**Inputs** · hail / pestilence / Arlena / mistmoore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Lord_Grimrot.lua#L7) \[Pestilence\] · Won't, Try, Pestilence, diseased, welcome, attack, bodies, legion · greeting, conflict, question |
| event\_say · 8 | e.message:findi("pestilence") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Lord_Grimrot.lua#L9) Upon, beloved, scythe, death, withn, live · conflict |
| event\_say · 10 | e.message:findi("Arlena") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Lord_Grimrot.lua#L11) \[Mistmoore Castle\] · Arlena, Mistmoore, Castle, creation, returned, beloved, created, perfect · request, directions, standing |
| event\_say · 12 | e.message:findi("mistmoore") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Lord_Grimrot.lua#L13) Faydwer, continent, stands |
| event\_trade · 19 | Dwarf Skull #12137 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Lord_Grimrot.lua#L20) \[Arlena\] · Hahahaha, Arlena, commander, believe, beloved, ready, body · request, directions • Faction Bloodsabers #221 15 • Faction Guards of Qeynos #262 -2 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -3 • Faction Corrupt Qeynos Guards #230 1 • GiveCash 0, 0, 2, 0 • AddEXP 250 |
| event\_trade · 19>29 | Dwarf Skull #12137 → math.random(4) == 1 | SummonItem pool Raw-hide Skullcap #2137 \| Raw-hide Mask #2138 \| Raw-hide Gorget #2139 \| Raw-hide Tunic #2140 \| Raw-hide Shoulderpads #2141 \| Raw-hide Cloak #2142 \| Raw-hide Belt #2143 \| Raw-hide Sleeves #2144 \| Raw-hide Wristbands #2145 \| Raw-hide Gloves #2146 \| Raw-hide Leggings #2147 \| Raw-hide Boots #2148 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06734

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 5 | e.item.ID == 22892 and NPC:HasItem(26896) and NPC:HasItem(14344) and NPC:HasItem(11430) | [L6 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/player.lua#L6) Natimbi, destroy, paladin, breath, staff, fled · hunt |

## I06720

**Rendolf Deathbringer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Rendolf_Deathbringer.lua)

NPC candidates 14188

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "gate", 6\*60\*1000 |
| event\_timer · 9 | e.timer=="dialog1" | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Rendolf_Deathbringer.lua#L11) Haven't, Erudite, Paineel, Silly, Animating, already, cohorts, heads, heard, done · question • stop\_timer "dialog1" • signal #Tehana\_Elsent · 14191, 1 |
| event\_timer · 13 | e.timer=="gate" | stop\_timer "gate" • CastSpell 36, 0 • set\_timer "depop", 3000 |
| event\_timer · 17 | e.timer=="depop" | stop\_timer "depop" • depop\_with\_timer |
| event\_signal · 24 | e.signal == 1 | set\_timer "dialog1", 6\*1000 |

## I06727

**Shakrn Meadowgreen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua)

NPC candidates 14075

**Inputs** · hail / armor / qualify / prove / helm / gauntlets / boots / vambraces / ruby / star rubies / fire emerald / sapphire

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L8) \[armor / qualify\] · Shakrn, Meadowgreen, Warrior, Master, Armorer, extraordinaire, warriors, bravest, brother, qualify · greeting, question |
| event\_say · 9 | e.message:findi("armor") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L10) \[Helms / Gauntlets / Boots / Vambraces\] · Helms, Gauntlets, Boots, Vambraces, Ulan, Bracers, Greaves, Pauldruns, Breastplates, brother, smiths, smith |
| event\_say · 11 | e.message:findi("qualify") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L12) \[Prove / armor\] · Prove, befitting, exalted, station, warrior, renown · question |
| event\_say · 13 | e.message:findi("prove") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L14) Bah, fashioned, bringing, yourself, killing, things · question |
| event\_say · 15 | e.message:findi("helm") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L16) \[Ruby\] · Fire, Totems, Goblin, High, Shaman, Solusek's, Eye, Centaur, Totem, Ruby, Crafted, Helmet, properties, brethren · request, gratitude |
| event\_say · 17 | e.message:findi("gauntlets") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L18) \[Star Rubies\] · Crafted, Gauntlets, Aviaks, Aviak, Avocet, Charm, Star, Rubies, distinguished, twice-cursed, merchant, mischief, personal · request, gratitude |
| event\_say · 19 | e.message:findi("boots") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L20) \[Sapphire\] · Frost, Totems, Goblin, High, Shamans, Permafrost, Centaur's, Prove, Totem, Sapphire, Crafted, Boots, properties, sniveling · request, gratitude |
| event\_say · 21 | e.message:findi("vambraces") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L22) \[Fire Emeralds\] · Warrior, Eye, Griffon, Fire, Emeralds, Crafted, Vambrace, ancestors, strength, fashion, speak, gift · request, directions |
| event\_say · 23 | e.message:findi("ruby") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L24) creating, brother, jewelry, piece, ruby |
| event\_say · 25 | e.message:findi("star rubies") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L26) creating, brother, jewelry, piece, ruby |
| event\_say · 27 | e.message:findi("fire emerald") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L28) creating, brother, emerald, jewelry, piece |
| event\_say · 29 | e.message:findi("sapphire") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L30) creating, sapphire, brother, jewelry, piece |
| event\_trade · 37 | Goblin Fire Totem #13743 + Ruby #10035 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L38) Excellent, earned, reward · gratitude • SummonItem Crafted Helm #4173 • AddEXP 25000 |
| event\_trade · 42 | Aviak Charm #13737 + Star Ruby #10032 + Star Ruby #10032 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L43) Excellent, earned, reward · gratitude • SummonItem Crafted Gauntlets #4178 • AddEXP 25000 |
| event\_trade · 47 | Goblin Frost Totem #13744 + Sapphire #10034 + Sapphire #10034 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L48) Excellent, earned, reward · gratitude • SummonItem Crafted Plate Boots #4180 • AddEXP 25000 |
| event\_trade · 52 | Griffon Eye #13739 + Fire Emerald #10033 + Fire Emerald #10033 | [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Shakrn_Meadowgreen.lua#L53) Excellent, earned, reward · gratitude • SummonItem Crafted Vambraces #4176 • AddEXP 25000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06721

**Tehana Elsent** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Tehana_Elsent.lua)

NPC candidates 14191

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "gate", 6\*60\*1000 |
| event\_timer · 9 | e.timer=="dialog1" | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Tehana_Elsent.lua#L11) animated, majority, properly, ability, animate • stop\_timer "dialog1" • signal #Glenfire\_Telzir · 14189, 2 |
| event\_timer · 13 | e.timer=="dialog2" | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Tehana_Elsent.lua#L15) That's, true • stop\_timer "dialog2" • signal #Finnelzi\_Springworthy · 14190, 3 |
| event\_timer · 17 | e.timer=="gate" | stop\_timer "gate" • CastSpell 36, 0 • set\_timer "depop", 3000 |
| event\_timer · 21 | e.timer=="depop" | stop\_timer "depop" • depop\_with\_timer |
| event\_signal · 28 | e.signal == 1 | set\_timer "dialog1", 6\*1000 |
| event\_signal · 30 | e.signal == 2 | set\_timer "dialog2", 6\*1000 |

## I06722

**Theodore Exanthem** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Theodore_Exanthem.lua)

NPC candidates 14146

**Inputs** · hail / press Theodore / take you to the location

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | n==6 and e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Theodore_Exanthem.lua#L6) Theodore, afraid, press, thing · variable |
| event\_say · 7 | n==6 and e.message:findi("press Theodore") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Theodore_Exanthem.lua#L9) confession, document, i'll, sign, stop · request • set\_global "qeynos\_badge\_theodore\_pressed", "1", 5, "F" |
| event\_say · 10 | n==7 and e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Theodore_Exanthem.lua#L12) Morley, Markus, location · variable |
| event\_say · 13 | n==7 and e.message:findi("take you to the location") and not walking | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Theodore_Exanthem.lua#L15) Fine, Follow, ring • MoveTo -3098, -5872, 94, 160, true |
| event\_trade · 20 | Q.stage(e)==6 and e.qglobals.qeynos\_badge\_theodore\_pressed=="1" and Confession Document #2344 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Theodore_Exanthem.lua#L22) location, signed, i've · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 29 | not player:HasItem(2391) | unique\_spawn #Morley\_Murrain · 14147, 0, 0, -3287, -6040, 0, 56 |
| event\_waypoint\_arrive · 30 | not player:HasItem(2390) | unique\_spawn #Markus\_Cachexia · 14127, 0, 0, -3280, -6050, 0, 62 |
| event\_waypoint\_arrive · - | — | unique\_spawn Skeletal\_Servant · 14140, 0, 0, -3285, -6075, 0, 156 |
| event\_waypoint\_arrive · - | — | unique\_spawn Ghoul · 14148, 0, 0, -3306, -6056, 0, 132 |
| event\_waypoint\_arrive · - | — | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Theodore_Exanthem.lua#L33) Bloodsabers, hiding, leave, down, hill, i'll · standing |
| event\_waypoint\_arrive · - | — | Depop |

## I06723

**Triathalon Running Shoes** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Triathalon_Running_Shoes.lua)

NPC candidates 14169

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Triathalon_Running_Shoes.lua#L9) Congratulations, journey, horse, rest, turn · directions · variable |
| event\_trade · 16 | Tan Rope Bridle #21800 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/%2523Triathalon_Running_Shoes.lua#L17) Perfect, Remember, completing, receive, finish, friend, proof · request • SummonItem Journeyman's Boots #2300 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06728

**Ulan Meadowgreen** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua)

NPC candidates 14073

**Inputs** · hail / armor / labors / bracers / greaves / circlet / pauldron / rune of dwarves / breastplate / mayong / star rubies / sapphire / ^rubies$ / fire emerald

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L8) \[armor / labors\] · Ulan, Meadowgreen, Armorers, Norrath, Warrior, interested, warriors, attempt, bravest, brother · greeting |
| event\_say · 9 | e.message:findi("armor") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L10) \[Bracers / Greaves / Pauldrons / Breastplates\] · Bracers, Greaves, Pauldrons, Breastplates, Shakrn, Helms, Gauntlets, Boots, Vambraces, brother, smiths, smith |
| event\_say · 11 | e.message:findi("labors") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L12) While, themselves, trophies, warriors, brother, crafted · directions, gratitude |
| event\_say · 13 | e.message:findi("bracers") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L14) \[Sapphire\] · Crafted, Armor, Optic, Nerves, Evil, Eye, Sapphire, Bracer, produced, squeezed, berries, handful, mixture · request |
| event\_say · 15 | e.message:findi("greaves") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L16) \[circlet / Star Rubies\] · Years, Necromancer, Karanas, Najena, Star, Rubies, Crafted, Greaves, terrorized, recognize, breaking, smithing, circlet · request, gratitude, trade |
| event\_say · 17 | e.message:findi("circlet") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L18) enchanted, circlet, cousins, magical, chance · trade |
| event\_say · 19 | e.message:findi("pauldron") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L20) \[Rune of Dwarves / Fire Emerald\] · Caverns, Clan, Runny, Eye, Evil, Eyes, Split, Rune, Dwarves, Fire, Emerald, Pauldren, prestigious, assembled · request, standing |
| event\_say · 21 | e.message:findi("rune of dwarves") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L22) Rune, Dwarves, Kaladim, Years, Clan, Runnyeye, goblins, however, broken, rested, spoken |
| event\_say · 23 | e.message:findi("breastplate") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L24) \[Mayong / Rubies\] · Deep, Castle, Mistmoore, Werewolves, Mayong, Crafted, Armor, Werewolf, Rubies, Breastplate, enchantments, particularly, enchanted, ferocious · request |
| event\_say · 25 | e.message:findi("mayong") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L26) Mayong, Mistmoore, Castle, centuries, likely, ruled, ruler, most |
| event\_say · 27 | e.message:findi("star rubies") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L28) creating, brother, jewelry, piece, ruby |
| event\_say · 29 | e.message:findi("sapphire") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L30) crafting, sapphire, brother, jewelry, piece |
| event\_say · 31 | e.message:findi("^rubies$") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L32) crafting, brother, jewelry, rubies, piece |
| event\_say · 33 | e.message:findi("fire emerald") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L34) crafting, brother, emerald, jewelry, piece |
| event\_trade · 41 | Bunch of Optic Nerves #14019 + Sapphire #10034 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L42) crafted, always, bracer, nerves, thanks · request, gratitude • SummonItem Crafted Bracers #4177 • AddEXP 25000 |
| event\_trade · 46 | Dark Circlet #13742 + Star Ruby #10032 + Star Ruby #10032 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L47) Excellent, earned, reward · gratitude • SummonItem Crafted Greaves #4179 • AddEXP 25000 |
| event\_trade · 51 | Bottom of a Fractured Rune #13698 + Middle of a Fractured Rune #13699 + Top of a Fractured Rune #13738 + Fire Emerald #10033 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L52) Excellent, earned, reward · gratitude • SummonItem Crafted Pauldron #4175 • AddEXP 25000 |
| event\_trade · 56 | Werewolf Talon #13746 + Ruby #10035 + Ruby #10035 + Ruby #10035 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Ulan_Meadowgreen.lua#L57) Excellent, earned, reward · gratitude • SummonItem Crafted Breastplate #4174 • AddEXP 25000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06729

**Vhalen Nostrolo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua)

NPC candidates 14058

**Inputs** · hail / hear a tune / happy tune / new composition / sad tune / Metala / boring / where it went wrong / what I found out / hear the end

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua#L8) \[hear a tune\] · Nice, Karana, opportunity, blessed, abound, plains, truly · question |
| event\_say · 9 | e.message:findi("hear a tune") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua#L10) \[happy tune / sad tune\] · Inside, beautiful, happiness, memories, trapped, attack · conflict, question |
| event\_say · 11 | e.message:findi("happy tune") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua#L12) \[new composition\] · That's, composition, listener, behind, trying, tunes |
| event\_say · 13 | e.message:findi("new composition") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua#L14) Winds, Karana, Alas, While, composition, attended, business, greatest, journeys · request, trade |
| event\_say · 15 | e.message:findi("sad tune") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua#L16) \[Metala / new composition\] · Metala, Maybe, composition, appreciate, presently, complete, enjoyed · gratitude |
| event\_say · 17 | e.message:findi("Metala") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua#L18) \[boring / where it went wrong\] · Metala, Highflit, Lion's, Mane, moonlight, composed, daylight, remember, together · standing, question |
| event\_say · 19 | e.message:findi("boring") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua#L20) composition, understand, audience, overcome, uplifted · directions |
| event\_say · 21 | e.message:findi("where it went wrong") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua#L22) \[what I found out / boring\] · Garuc, Anehm, Temple, Life, attending, functions, practice, evening, started · question |
| event\_say · 23 | e.message:findi("what I found out") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua#L24) \[hear the end\] · Feeling, High, Priestess, Jahnda, Metala, Garuc's, mentioned, neglected, further, learned, nothing |
| event\_say · 25 | e.message:findi("hear the end") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua#L26) Metala, Sorry, Whatever, generation, contorted, confront, friends, further · gratitude, standing |
| event\_trade · 32 | Lisera Lute #13114 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua#L33) Cassius, bringing, cassius', citizen, forgot, myself · request, gratitude • SummonItem Note To Cassius #18803 • Faction League of Antonican Bards #284 20 • Faction Knights of Truth #281 3 • Faction Guards of Qeynos #262 3 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 5000 |
| event\_trade · 42 | Winds of Karana sheet 1 #13116 + Winds of Karana sheet 2 #13119 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Vhalen_Nostrolo.lua#L43) Practice, composition, completed, required, musical, friend · gratitude • SummonItem Song: Jaxan's Jig o' Vigor #15722 • Faction League of Antonican Bards #284 30 • Faction Knights of Truth #281 4 • Faction Guards of Qeynos #262 4 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06730

**Yeka Ias** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Yeka_Ias.lua)

NPC candidates 14078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "daydream", 2700000 |
| event\_timer · - | — | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Yeka_Ias.lua#L7) chuckling, oblivious, surrounds, tattered, outside |
| event\_trade · 13 | Warm Pulsing Treant Heart #20695 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/southkarana/Yeka_Ias.lua#L14) convulses, emanating, realizing, glowing, touches • SummonItem Cleansed Spirit of Antonica #20698 • AddEXP 2000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

