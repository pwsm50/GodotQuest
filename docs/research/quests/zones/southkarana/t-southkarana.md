# Southern Plains of Karana · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a hermit](#t04639) · [an interrogator](#t04640) · [Baenar Swiftsong](#t04630) · [Brother Drash](#t04631) · [Brother Qwinn](#t04622) · [High Shaman Grisok](#t04623) · [High Shaman Phido](#t04624) · [Kelkim Menkia](#t04632) · [Lord Grimrot](#t04633) · [Ryleen Bladespur](#t04634) · [Sentry Alechin](#t04625) · [Shakrn Meadowgreen](#t04635) · [Shaman Lenrel](#t04626) · [Shaman Ren-Rex](#t04627) · [Theodore Exanthem](#t04628) · [Ulan Meadowgreen](#t04636) · [Vhalen Nostrolo](#t04637) · [Yeka Ias](#t04638) · [Zrithsadioun](#t04629)

## T04639

**a hermit** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/a_hermit.lua)

NPC candidates 14064

**Inputs** · hail / sheet of music / unkempt druids / will help / flute / favor / kill you / join the unkempt

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/a_hermit.lua#L3) Huh, Leave, devour, pets · standing, question |
| event\_say · 4 | e.message:findi("sheet of music") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/a_hermit.lua#L5) Unkempt, Druids, Otherwise, sheets, cause, fight, truly, seek · directions, question |
| event\_say · 6 | e.message:findi("unkempt druids") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/a_hermit.lua#L7) Unkempt, Druids, preservation, sacrificed, vanishing, humanoid, animals |
| event\_say · 8 | e.message:findi("will help") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/a_hermit.lua#L9) Wise, Karana, Seek, Linaya, Sowlin, Fitting, decision, western, called, farmer, plains · request, directions, question |
| event\_say · 10 | e.message:findi("flute") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/a_hermit.lua#L11) Cordelia, favor, flute, named, bard · question |
| event\_say · 12 | e.message:findi("favor") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/a_hermit.lua#L13) Plains, Karana, Talym, Shoontar, Norrath's, creatures, murderer, stopped, search, flute · request, question |
| event\_say · 14 | e.message:findi("kill you") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/a_hermit.lua#L15) Fool · conflict • attack player.Name |
| event\_say · 17 | e.message:findi("join the unkempt") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/a_hermit.lua#L18) Master, Jale, Phlintoes, arriving, outside, soon, wait • unique\_spawn Jale\_Phlintoes · 14172, 16, 0, -3723, -5561, 0, 0 |
| event\_trade · 26 | A Human Heart #13854 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/a_hermit.lua#L27) Unkempt, Druids, Unfortunately, Cordelia, Unless, traveling, believe, friend, plains, sheet · gratitude, question • Faction Unkempt Druids #324 20 • Faction Guards of Qeynos #262 -5 • Faction Jaggedpine Treefolk #272 -15 • Faction QRG Protected Animals #343 10 • QuestReward Winds of Karana sheet 1 #13116 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 34 | Barbarian Head #13913 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/a_hermit.lua#L35) Norrath's, Unkempt, Druids, senseless, slaughter, beasts, longer, flute · gratitude • Faction Unkempt Druids #324 10 • Faction Guards of Qeynos #262 -10 • Faction Jaggedpine Treefolk #272 -10 • Faction QRG Protected Animals #343 10 • QuestReward A Cracked Flute #13310 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04640

**an interrogator** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua)

NPC candidates 14050

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Interrogator's Briefing #18292 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L9) interrogator, sometimes, requires, become, heart • QuestReward Confession Document #2344 · XP 1000 · coin 0c 0s 0g 0p • set\_timer "brief", 10000 |
| event\_trade · 14 | Head of Markus Cachexia #2390 + Head of Morley Murrain #2391 + Theodore's Confession #2395 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L15) Excellent, You'll, Talk, Vegalys, interrogator, advancing, further, today, fine • QuestReward Interrogator's Badge #2387 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 25 | brief == 1 | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L26) coughs, little, muscle, guess |
| event\_timer · 27 | brief == 2 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L28) Nevertheless, Theodore, Exanthem, Bloodsaber, Qeynos, important, member, known, since, cult |
| event\_timer · 29 | brief == 3 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L30) However, Theodore, individuals, whereabouts, suspected, location, tracked |
| event\_timer · 31 | brief == 4 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L32) Sadly, Surefall, Glade, Though, Two, Holly, Windstalker, Cros, Treewind, neutralize, protectors, seriously, grievous, poisoned |
| event\_timer · 33 | brief == 5 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L34) Holly, Cros, Hills, During, Bloodsabers, themselves, materials, spreading, complete, sickened |
| event\_timer · 35 | brief == 6 | [L36 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L36) Tragically, Cros, Treewind, creatures, attacked, maddened, weakened, defiled |
| event\_timer · 37 | brief == 7 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L38) Theodore, Exanthem, Theodore's, information, confession, fugitives, collect, getting · request |
| event\_timer · 39 | brief == 8 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L40) follow · variable • start 4 • stop\_timer "brief" |
| event\_waypoint\_arrive · 47 | e.wp == 1 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L49) Theodore, Exanthem, Council, Qeynos, Antonius, Bayle, immediately, lordship, order • unique\_spawn #Theodore\_Exanthem · 14146, 0, 0, -2680, -5465, 0, 192 |
| event\_waypoint\_arrive · 51 | e.wp == 2 | signal #Theodore\_Exanthem · 14146, 6, 5000 |
| event\_waypoint\_arrive · 53 | e.wp == 3 | unique\_spawn #Morley\_Murrain · 14147, 0, 0, -3287, -6040, 0, 28 • unique\_spawn #Markus\_Cachexia · 14127, 0, 0, -3280, -6050, 0, 31 • spawn2 Skeletal\_Servant · 14140, 0, 0, -3285, -6075, 0, 78 • spawn2 Skeletal\_Servant · 14140, 0, 0, -3333, -6055, 0, 0 • spawn2 Ghoul · 14148, 0, 0, -3306, -6056, 0, 66 • signal #Theodore\_Exanthem · 14146, 7, 2000 |
| event\_signal · 64 | e.signal == 1 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L65) \[take us to the location\] · Theodore, Exanthem, Marcus, Cachexia, Morley, Murrain, immediately, location • signal #Theodore\_Exanthem · 14146, 1, 5000 |
| event\_signal · 67 | e.signal == 2 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L68) Vile, Qeynos, Cros, Treewind, Interrogator, information, withholding, atrocities, authorized, necessary · conflict • signal #Theodore\_Exanthem · 14146, 2, 5000 |
| event\_signal · 70 | e.signal == 3 | [L71 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L71) \[Take us to the location\] · Markus, Cachexia, Morley, Murrain, location • signal #Theodore\_Exanthem · 14146, 3, 5000 |
| event\_signal · 73 | e.signal == 4 | [L74 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L74) Markus, Chachexia, Morley, Murrain, stronger, appears, instant, friend, i'll • signal #Theodore\_Exanthem · 14146, 4, 5000 |
| event\_signal · 76 | e.signal == 5 | [L77 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L77) Maybe, convincing, getting, smiles, tired, says • signal #Theodore\_Exanthem · 14146, 5, 5000 |
| event\_signal · 79 | e.signal == 6 | [L80 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L80) \[Take us to the location\] · Markus, Cachexia, Morley, Murrain, location |
| event\_signal · 84 | e.signal == 8 | [L85 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L85) immediately, confession, freedom, fast, sign |
| event\_signal · 86 | e.signal == 9 | [L87 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/an_interrogator.lua#L87) return, deed, done · request · variable • depop\_with\_timer |

## T04630

**Baenar Swiftsong** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua)

NPC candidates 14046

**Inputs** · hail / request / history / realm / gnome / face / ghouls / seen.\* ghost / marfen / doll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L12) horrible, mountain, bother, trying, write |
| event\_say · 13 | e.message:findi("request") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L14) \[history\] · history, request, tale · question |
| event\_say · 15 | e.message:findi("history") | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L16) \[realm\] · earthly, torment, clears, strums, throat |
| event\_say · 17 | e.message:findi("realm") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L18) \[gnome\] · Estate, Unrest, Garanel, Rucksif, Quellious, Open, Fier, Dal, Koada, occasional, koada'dal, fier'dal, herself, anyone |
| event\_say · 19 | e.message:findi("gnome") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L20) \[face\] · Quellious, Faydwer, Garanel, Upon, Within, Eyes, tranquility, bloodshed, homelands, morning's, children · conflict |
| event\_say · 21 | e.message:findi("face") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L22) \[ghouls\] · Quellious, Garanel, Undead, Legend, Unrest, slaughter, continue, guarding, monsters, violence |
| event\_say · 23 | e.message:findi("ghouls") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L24) \[seen a child's ghost\] · children, haunting, child's, estate, ghosts · question |
| event\_say · 25 | e.message:findi("seen.\* ghost") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L26) \[doll\] · Curse, Baenar's, Pardon, cutthroat's, unfortunate, sometimes, accursed, birthday · request, directions, question |
| event\_say · 27 | e.message:findi("marfen") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L28) Solusek's, Eye, That's, There's, Baeran, machinations, audience, farewell, memories, merchant · request, question |
| event\_say · 29 | e.message:findi("doll") | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L30) What's, Whatever, Bah, Nevermind, Marfen, Binkdirple, sometimes, beating, further, invoice, forget · request, question • SummonCursorItem Solusek Mining Company Invoice #20372 |
| event\_trade · 38 | Letter of Introduction #20373 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L39) \[request\] · Belious, Naliedin, Baenar, introduction, immortalize, audience, request, battle · directions, question |
| event\_trade · 40 | Note for Baenar #20371 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L41) Unless, Cyrah, Forgive, Unfortunately, Qeynos, Maligar, Serra, appearance, betrothed, innocent, marrying, merchant · conflict, question • QuestReward Note to Maligar #20368 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 43 | Maligar's Head #20367 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Baenar_Swiftsong.lua#L44) Even, Serra, Leave, instrument, overwhelms, contempt, daughter, everyone · standing • QuestReward Mahlin's Mystical Bongos #20366 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04631

**Brother Drash** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Brother_Drash.lua)

NPC candidates 14089

**Inputs** · hail / hayle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Brother_Drash.lua#L4) Follow, Rodcet, Nife, life, path, true |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Brother_Drash.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("hayle") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Brother_Drash.lua#L10) Paw, master, cages, light, saved, taken · question |
| event\_say · 8>11 | e.message:findi("hayle") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Brother_Drash.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T04622

**Brother Qwinn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Brother_Qwinn.lua)

NPC candidates 14054

**Inputs** · hail / lost circle / whistling fist / code of zan fi / interested monk / zephyl / idol of zan fi / return the headband

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Brother_Qwinn.lua#L3) \[Brotherhood of the Lost Circle\] · Brotherhood, Lost, Circle, greet |
| event\_say · 4 | e.message:findi("lost circle") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Brother_Qwinn.lua#L5) \[monks of the Whistling Fist / Brother Zephyl / Code of Zan Fi\] · Whistling, Fist, Lost, Circle, Within, Brother, Zephyl, Code, Zan, forgotten, ancient, extinct, called, league · directions |
| event\_say · 6 | e.message:findi("whistling fist") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Brother_Qwinn.lua#L7) Whistling, Zan, Combine, Empire, brotherhood, destroyed, followed, reigned, supreme |
| event\_say · 8 | e.message:findi("code of zan fi") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Brother_Qwinn.lua#L9) \[interested monk\] · Code, Whistling, Fist, Thankfully, Zan, brotherhood, interested, pertaining, magically, contains · question |
| event\_say · 10 | e.message:findi("interested monk") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Brother_Qwinn.lua#L11) Solusek, Mining, Company, Targin, Rock, Silent, Fist, reappearance, brotherhood, headband, joining, kobolds · request, gratitude |
| event\_say · 12 | e.message:findi("zephyl") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Brother_Qwinn.lua#L13) \[idol of Zan Fi\] · Brother, Zephyl, Zan, Rathe, Mountains, searching, somewhere, vicinity, believe, return · request |
| event\_say · 14 | e.message:findi("idol of zan fi") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Brother_Qwinn.lua#L15) \[Brother Zephyl\] · Zan, Brother, Zephyl, brotherhood, secrets, return, reward, sacred · request, gratitude |
| event\_say · 16 | e.message:findi("return the headband") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Brother_Qwinn.lua#L17) earned, return, robe · request, gratitude |
| event\_trade · - | — | [L23 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Brother_Qwinn.lua#L23) Code, Whistling, Fist, agreement, headband, skilled, purple, proof |
| event\_trade · 25 | Code of Zan Fi #12316 + Purple Headband #10114 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Brother_Qwinn.lua#L26) \[Brother Zephyl / return the headband\] · Code, Whistling, Fist, Brother, Zephyl, Jonathan's, Warsong, Into, brotherhood, containing, headband, needle, return · request, directions, gratitude • QuestReward Needle of the Void #12314 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Needle of the Void #12314 | QuestReward Purple Headband #10114 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Robe of the Lost Circle #12256 | QuestReward Purple Headband #10114 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04623

**High Shaman Grisok** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23High_Shaman_Grisok.lua)

NPC candidates 14011

See the source for control flow or shared behavior.

## T04624

**High Shaman Phido** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23High_Shaman_Phido.lua)

NPC candidates 14124

See the source for control flow or shared behavior.

## T04632

**Kelkim Menkia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Kelkim_Menkia.lua)

NPC candidates 14082

**Inputs** · hail / rare / wurms and drakes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Kelkim_Menkia.lua#L5) damnable, mangled, strings, gnolls, looks |
| event\_say · 6 | e.message:findi("rare") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Kelkim_Menkia.lua#L7) Zendrik, Wurmslayer, implies, strings, across, drakes, finest |
| event\_say · 8 | e.message:findi("wurms and drakes") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Kelkim_Menkia.lua#L9) Kelkim, chromodrac, wonderful, angrily, horizon, looking · hunt |
| event\_trade · 16 | Chromodrac Gut #20527 + Red Wurm Gut #20528 + Onyx Drake Gut #20529 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Kelkim_Menkia.lua#L17) Safe, immediately, wonderful, snatches, strings, travels · request · variable • QuestReward Maestro's Symphony Page 25 #20377 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04633

**Lord Grimrot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Lord_Grimrot.lua)

NPC candidates 14134, 14143

**Inputs** · hail / pestilence / Arlena / Mistmoore Castle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -300 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Lord_Grimrot.lua#L4) \[Pestilence\] · Won't, Try, Pestilence, diseased, welcome, attack, bodies, legion · greeting, conflict, question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Lord_Grimrot.lua#L6) diseased, believe, undead, bones, army |
| event\_say · 8>9 | e.message:findi("pestilence") → player:GetFactionValue(NPC) \>= -300 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Lord_Grimrot.lua#L10) Upon, beloved, scythe, within, death, live · conflict |
| event\_say · 8>11 | e.message:findi("pestilence") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Lord_Grimrot.lua#L12) diseased, believe, undead, bones, army |
| event\_say · 14>15 | e.message:findi("Arlena") → player:GetFactionValue(NPC) \>= -300 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Lord_Grimrot.lua#L16) \[Mistmoore Castle\] · Arlena, Mistmoore, Castle, creation, returned, beloved, created, perfect · request, directions, standing |
| event\_say · 14>17 | e.message:findi("Arlena") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Lord_Grimrot.lua#L18) diseased, believe, undead, bones, army |
| event\_say · 20>21 | e.message:findi("Mistmoore Castle") → player:GetFactionValue(NPC) \>= -300 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Lord_Grimrot.lua#L22) Faydwer, continent, stands |
| event\_say · 20>23 | e.message:findi("Mistmoore Castle") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Lord_Grimrot.lua#L24) diseased, believe, undead, bones, army |
| event\_trade · 32 | Dwarf Skull #12137 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Lord_Grimrot.lua#L33) \[Arlena\] · Hahahaha, Arlena, commander, believe, beloved, ready, body · request, directions • Faction Bloodsabers #221 15 • Faction Guards of Qeynos #262 -2 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -3 • Faction Corrupt Qeynos Guards #230 1 • QuestReward none · XP 0 · coin 0c 0s 0g 0p • QuestReward gold math.random(1,10) · pool Raw-hide Skullcap #2137 \| Raw-hide Mask #2138 \| Raw-hide Gorget #2139 \| Raw-hide Tunic #2140 \| Raw-hide Shoulderpads #2141 \| Raw-hide Cloak #2142 \| Raw-hide Belt #2143 \| Raw-hide Sleeves #2144 \| Raw-hide Wristbands #2145 \| Raw-hide Gloves #2146 \| Raw-hide Leggings #2147 \| Raw-hide Boots #2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04634

**Ryleen Bladespur** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ryleen_Bladespur.lua)

NPC candidates 14051

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ryleen_Bladespur.lua#L3) indifferent, completely, chuckles, cruelly, studies · standing |

## T04625

**Sentry Alechin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Sentry_Alechin.lua)

NPC candidates 14036

**Inputs** · hail / joanna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Sentry_Alechin.lua#L3) Begone, nightfall, warning, beasts, evil, heed · warning, standing |
| event\_say · 4 | e.message:findi("joanna") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Sentry_Alechin.lua#L5) During, Erollisi, people, temple, night, serve, late |

## T04635

**Shakrn Meadowgreen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua)

NPC candidates 14075

**Inputs** · hail / armor / qualify / prove / helm / gauntlets / boots / vambraces / ruby / star rubies / fire emerald / sapphire

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L7) \[armor / qualify\] · Shakrn, Meadowgreen, Warrior, Master, Armorer, extraordinaire, warriors, bravest, brother, qualify · greeting, question |
| event\_say · 8 | e.message:findi("armor") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L9) \[Helms / Gauntlets / Boots / Vambraces\] · Helms, Gauntlets, Boots, Vambraces, Ulan, Bracers, Greaves, Pauldruns, Breastplates, brother, smiths, smith |
| event\_say · 10 | e.message:findi("qualify") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L11) \[Prove / armor\] · Prove, befitting, exalted, station, warrior, renown · question |
| event\_say · 12 | e.message:findi("prove") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L13) Bah, fashioned, bringing, yourself, killing, things · question |
| event\_say · 14 | e.message:findi("helm") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L15) \[Ruby\] · Fire, Totems, Goblin, High, Shaman, Solusek's, Eye, Centaur, Totem, Ruby, Crafted, Helmet, properties, brethren · request, gratitude |
| event\_say · 16 | e.message:findi("gauntlets") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L17) \[star rubies\] · Crafted, distinguished, twice-cursed, gauntlets, merchant, mischief · request, gratitude |
| event\_say · 18 | e.message:findi("boots") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L19) \[Sapphire\] · Frost, Totems, Goblin, High, Shamans, Permafrost, Centaur's, Prove, Totem, Sapphire, Crafted, Boots, properties, sniveling · request, gratitude |
| event\_say · 20 | e.message:findi("vambraces") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L21) \[fire emeralds\] · ancestors, emeralds, strength, vambrace, crafted · request, directions |
| event\_say · 22 | e.message:findi("ruby") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L23) creating, brother, jewelry, piece, ruby |
| event\_say · 24 | e.message:findi("star rubies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L25) creating, brother, jewelry, piece, ruby |
| event\_say · 26 | e.message:findi("fire emerald") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L27) creating, brother, emerald, jewelry, piece |
| event\_say · 28 | e.message:findi("sapphire") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L29) creating, sapphire, brother, jewelry, piece |
| event\_trade · 37 | Goblin Fire Totem #13743 + Ruby #10035 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L38) Wear, warrior's, crafted, warrior, goblin, helmet · gratitude • QuestReward Crafted Helm #4173 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 40 | Aviak Charm #13737 + Star Ruby #10032 + Star Ruby #10032 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L41) gauntlets, therefore, yourself, crafted, deserve · gratitude • QuestReward Crafted Gauntlets #4178 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 43 | Goblin Frost Totem #13744 + Sapphire #10034 + Sapphire #10034 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L44) surprised, strength, crafted, earned, goblin · request, gratitude • QuestReward Crafted Plate Boots #4180 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 46 | Griffon Eye #13739 + Fire Emerald #10033 + Fire Emerald #10033 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Shakrn_Meadowgreen.lua#L47) ancestors, vambraces, crafted, griffon, tonight • QuestReward Crafted Vambraces #4176 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04626

**Shaman Lenrel** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Shaman_Lenrel.lua)

NPC candidates 14133

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 50 | unique\_spawn #High\_Shaman\_Phido · 14124, 0, 0, 2038, -4821, 20, 0 |
| event\_death\_complete · 4 | otherwise | unique\_spawn #High\_Shaman\_Phido · 14124, 0, 0, 2050, -1545, 0, 0 |

## T04627

**Shaman Ren-Rex** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Shaman_Ren-Rex.lua)

NPC candidates 14119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 50 | unique\_spawn #High\_Shaman\_Grisok · 14011, 0, 0, -2482, -7426, 53, 0 |
| event\_death\_complete · 4 | otherwise | unique\_spawn #High\_Shaman\_Grisok · 14011, 0, 0, -258, -6483, 3, 0 |

## T04628

**Theodore Exanthem** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Theodore_Exanthem.lua)

NPC candidates 14146

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal an\_interrogator · 14050, 1, 5000 |
| event\_signal · 7 | e.signal == 1 | move\_to -2750, -5465, 00, 192, true • signal an\_interrogator · 14050, 2, 5000 |
| event\_signal · 10 | e.signal == 2 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Theodore_Exanthem.lua#L11) telling, afraid, scare, snake, thing • signal an\_interrogator · 14050, 3, 5000 |
| event\_signal · 13 | e.signal == 3 | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Theodore_Exanthem.lua#L14) nervously, reels, shock, eyes, says • signal an\_interrogator · 14050, 4, 5000 |
| event\_signal · 16 | e.signal == 4 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Theodore_Exanthem.lua#L17) Yeah, Theodore, nervously, glances, afraid, winces, moron • signal an\_interrogator · 14050, 5, 5000 |
| event\_signal · 19 | e.signal == 5 | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Theodore_Exanthem.lua#L20) nervously, gulps |
| event\_signal · 21 | e.signal == 6 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Theodore_Exanthem.lua#L22) Fine, creeps, follow • move\_to -3098, -5872, 94, 160, true |
| event\_signal · 25 | e.signal == 7 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Theodore_Exanthem.lua#L26) release, hiding, down, hill • signal an\_interrogator · 14050, 8, 5000 |
| event\_combat · 32 | e.joined == true | set\_timer "defeat", 3000 |
| event\_timer · 38 | e.timer == "defeat" | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Theodore_Exanthem.lua#L39) Sweet, already, alright, hitting, father, stop • stop\_timer "defeat" • signal an\_interrogator · 14050, 6, 5000 |
| event\_trade · 51 | Confession Document #2344 and (xloc == -3098 and yloc == -5872) | [L52 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Theodore_Exanthem.lua#L52) worthless, document, bottom, saying, bunch • QuestReward Theodore's Confession #2395 · XP 0 · coin 0c 0s 0g 0p • signal an\_interrogator · 14050, 9, 5000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04636

**Ulan Meadowgreen** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua)

NPC candidates 14073

**Inputs** · hail / armor / labors / bracers / greaves / circlet / pauldron / rune of dwarves / breastplate / mayong / star rubies / sapphire / ^rubies$ / fire emerald

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L5) \[armor / labors\] · Ulan, Meadowgreen, Armorers, Norrath, Warrior, interested, warriors, attempt, bravest, brother · greeting |
| event\_say · 6 | e.message:findi("armor") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L7) \[Bracers / Greaves / Pauldrons / Breastplates\] · Bracers, Greaves, Pauldrons, Breastplates, Shakrn, Helms, Gauntlets, Boots, Vambraces, brother, smiths, smith |
| event\_say · 8 | e.message:findi("labors") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L9) While, themselves, trophies, warriors, brother, crafted · directions, gratitude |
| event\_say · 10 | e.message:findi("bracers") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L11) \[Sapphire\] · Crafted, Armor, Optic, Nerves, Evil, Eye, Sapphire, Bracer, produced, squeezed, berries, handful, mixture · request |
| event\_say · 12 | e.message:findi("greaves") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L13) \[circlet / Star Rubies\] · Years, Necromancer, Karanas, Najena, Star, Rubies, Crafted, Greaves, terrorized, recognize, breaking, smithing, circlet · request, gratitude, trade |
| event\_say · 14 | e.message:findi("circlet") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L15) enchanted, circlet, cousins, magical, chance · trade |
| event\_say · 16 | e.message:findi("pauldron") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L17) \[Rune of Dwarves / Fire Emerald\] · Caverns, Clan, Runny, Eye, Evil, Eyes, Split, Rune, Dwarves, Fire, Emerald, Pauldren, prestigious, assembled · request, standing |
| event\_say · 18 | e.message:findi("rune of dwarves") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L19) Rune, Dwarves, Kaladim, Years, Clan, Runnyeye, goblins, however, broken, rested, spoken |
| event\_say · 20 | e.message:findi("breastplate") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L21) \[Mayong / rubies\] · Deep, Castle, Mistmoore, Mayong, 3, enchantments, particularly, breastplate, werewolves, enchanted · request |
| event\_say · 22 | e.message:findi("mayong") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L23) Mayong, Mistmoore, Castle, centuries, likely, ruled, ruler, most |
| event\_say · 24 | e.message:findi("star rubies") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L25) creating, brother, jewelry, piece, ruby |
| event\_say · 26 | e.message:findi("sapphire") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L27) crafting, sapphire, brother, jewelry, piece |
| event\_say · 28 | e.message:findi("^rubies$") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L29) crafting, brother, jewelry, rubies, piece |
| event\_say · 30 | e.message:findi("fire emerald") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L31) crafting, brother, emerald, jewelry, piece |
| event\_trade · 39 | A Bunch of Optic Nerves #14019 + Sapphire #10034 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L40) crafted, always, bracer, nerves, thanks · request, gratitude • QuestReward Crafted Bracers #4177 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 42 | Dark Circlet #13742 + Star Ruby #10032 + Star Ruby #10032 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L43) enchanted, recognize, circlet, crafted, greaves · gratitude • QuestReward Crafted Greaves #4179 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 45 | Bottom of a Fractured Rune #13698 + Middle of a Fractured Rune #13699 + Top of a Fractured Rune #13738 + Fire Emerald #10033 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L46) Most, impressive, gratitude, pauldron, crafted, dwarven · request • QuestReward Crafted Pauldron #4175 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · 48 | Werewolf Talon #13746 + Ruby #10035 + Ruby #10035 + Ruby #10035 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Ulan_Meadowgreen.lua#L49) Castle, Mistmoore, breastplate, impressed, returned, werewolf, crafted · gratitude • QuestReward Crafted Breastplate #4174 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04637

**Vhalen Nostrolo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua)

NPC candidates 14058

**Inputs** · hail / hear a tune / happy tune / new composition / sad tune / Metala / boring / where it went wrong / what I found out / hear the end

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua#L6) \[hear a tune\] · Nice, Karana, opportunity, blessed, abound, plains, truly · question |
| event\_say · 7 | e.message:findi("hear a tune") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua#L8) \[happy tune / sad tune\] · Inside, beautiful, happiness, memories, trapped, attack · conflict, question |
| event\_say · 9 | e.message:findi("happy tune") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua#L10) \[new composition\] · That's, composition, listener, behind, trying, tunes |
| event\_say · 11 | e.message:findi("new composition") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua#L12) Winds, Karana, Alas, While, composition, attended, business, greatest, journeys · request, trade |
| event\_say · 13 | e.message:findi("sad tune") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua#L14) \[Metala / new composition\] · Metala, Maybe, composition, appreciate, presently, complete, enjoyed · gratitude |
| event\_say · 15 | e.message:findi("Metala") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua#L16) \[boring / where it went wrong\] · Metala, Highflit, Lion's, Mane, moonlight, composed, daylight, remember, together · standing, question |
| event\_say · 17 | e.message:findi("boring") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua#L18) composition, understand, audience, overcome, uplifted · directions |
| event\_say · 19 | e.message:findi("where it went wrong") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua#L20) \[what I found out / boring\] · Garuc, Anehm, Temple, Life, attending, functions, practice, evening, started · question |
| event\_say · 21 | e.message:findi("what I found out") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua#L22) \[hear the end\] · Feeling, High, Priestess, Jahnda, Metala, Garuc's, mentioned, neglected, further, learned, nothing |
| event\_say · 23 | e.message:findi("hear the end") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua#L24) Metala, Sorry, Whatever, generation, contorted, confront, friends, further · gratitude, standing |
| event\_trade · 31 | Lisera Lute #13114 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua#L32) Cassius, bringing, cassius', citizen, forgot, myself · request, gratitude • Faction League of Antonican Bards #284 20 • Faction Knights of Truth #281 3 • Faction Guards of Qeynos #262 3 • Faction Ring of Scale #304 -1 • Faction Corrupt Qeynos Guards #230 -1 • QuestReward Note To Cassius #18803 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · 39 | Winds of Karana sheet 1 #13116 + Winds of Karana sheet 2 #13119 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Vhalen_Nostrolo.lua#L40) Practice, composition, completed, required, musical, friend · gratitude • Faction League of Antonican Bards #284 30 • Faction Knights of Truth #281 4 • Faction Guards of Qeynos #262 4 • Faction Ring of Scale #304 -1 • Faction Corrupt Qeynos Guards #230 -1 • QuestReward pool Song: Jaxan\`s Jig o\` Vigor #15722 \| Song: Selo\`s Accelerando #15717 \| Song: Chords of Dissonance #15703 \| Song: Chant of Battle #15700 · XP 5000 · coin 5c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04638

**Yeka Ias** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Yeka_Ias.lua)

NPC candidates 14078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "daydream", 2700000 |
| event\_timer · - | — | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Yeka_Ias.lua#L6) chuckling, oblivious, surrounds, tattered, outside |
| event\_trade · 12 | Warm Pulsing Treant Heart #20695 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/Yeka_Ias.lua#L13) convulses, emanating, realizing, glowing, touches • QuestReward Cleansed Spirit of Antonica #20698 · XP 2000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T04629

**Zrithsadioun** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Zrithsadioun.lua)

NPC candidates 14145

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/southkarana/%23Zrithsadioun.lua#L3) Arching, Zrithsadioun, Zrithsadioun's, Another, agitation, continues, important, monstrous, revealing · request, question · variable |

