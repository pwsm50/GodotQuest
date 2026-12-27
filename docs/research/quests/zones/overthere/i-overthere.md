# The Overthere · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[# 6](#i04346) · [a cliff golem](#i04383) · [A Corrupted Koalindl](#i04341) · [a glowing cliff golem](#i04384) · [a skeleton worker](#i04348) · [Alchemist Granika](#i04351) · [an undead foreman](#i04385) · [an undead marine](#i04347) · [an undead marine](#i04386) · [Astral Projection](#i04352) · [Brinaa Darkpact](#i04353) · [Bukuku Wolffeetz](#i04354) · [Captain Rottgrime](#i04355) · [daytrigger](#i04349) · [Dom K-Perl](#i04356) · [Dragoon Barber W-Selo](#i04357) · [Dragoon T-Vem](#i04358) · [Dragoon T-Vex](#i04359) · [Dragoon V-Lask](#i04360) · [Dragoon V-Resh](#i04361) · [Drixiv Arcut](#i04362) · [Dyth X-Teria](#i04363) · [Galdon Vok Nir](#i04364) · [General V-Deers](#i04365) · [Gogu the Smasher](#i04366) · [High Priest I-Xar](#i04342) · [Impaler Tzilug](#i04367) · [Irionu Bastun](#i04343) · [Ixpacan](#i04368) · [Kurron Ni](#i04369) · [Modani Qu-Loni](#i04370) · [Nekexin Virulence](#i04371) · [nighttrigger](#i04350) · [Osvima K-Matim](#i04372) · [player](#i04387) · [Pungub Brawlum](#i04373) · [Siladdarae N-Riese](#i04374) · [Slicia J-Singe](#i04375) · [Soulbinder Kardin](#i04376) · [Tektite](#i04377) · [Tin Banker Assistant](#i04378) · [Translocator Breya](#i04344) · [Utandar Rizndown](#i04379) · [Vaean the Night](#i04380) · [Vaxxim T-Quoren](#i04381) · [Xlixinar Arcut](#i04382) · [Yiln Darksly](#i04345)

## I04346

**# 6** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/%2523_%2523_6.lua)

NPC candidates 93300

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 75, x + 75, y - 75, y + 75 |

## I04383

**a cliff golem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/a_cliff_golem.lua)

NPC candidates 93077

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 0 | depop\_with\_timer |

## I04341

**A Corrupted Koalindl** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/%2523A_Corrupted_Koalindl.lua)

NPC candidates 69141, 93306, 224432, 182150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800 \* 1000 |
| event\_combat · 6 | e.joined | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/%2523A_Corrupted_Koalindl.lua#L7) frenzy, toward, blood, swims · conflict |
| event\_timer · 12 | e.timer=="depop" | depop |

## I04384

**a glowing cliff golem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/a_glowing_cliff_golem.lua)

NPC candidates 93190

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2700000 |
| event\_spawn · - | — | start 274 |
| event\_timer · 17 | e.timer == "depop" | depop |

## I04348

**a skeleton worker** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/93182.lua)

NPC candidates 93182

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | player.Level \> 20 and Spectacle #12848 + Forsaken Pariah Mask #12850 + Evergreen Ivy Ringband #12851 + Green Death Rum #12610 | SummonItem Metal Key #12849 |
| event\_trade · 9 | Spectacle #12848 | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/93182.lua#L10) creaking, skeleton, working, begins, worker • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/93182.lua#L11) Bash, Faces, Pariah, evergreen, entangle, remember, myself, quench • SummonItem Spectacle #12848 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04351

**Alchemist Granika** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Alchemist_Granika.lua)

NPC candidates 93075

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "sit", 10000 |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Alchemist_Granika.lua#L11) proof, sight, gone, sent, show |
| event\_trade · 17 | Bottle of Liquid Deklium #3892 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Alchemist_Granika.lua#L18) Heirophant, Oxyn, Prepare, Outlander's, Deklium, Crusader, tynnomium, creature, location, prophecy, smallest · request, directions • stop\_timer "sit" • start 273 • set\_timer "Depop", 8000 • spawn2 a\_glowing\_cliff\_golem · 93190, 0, 0, 1955, 2825, -49, 380 • spawn2 #an\_undead\_marine · 93303, 0, 0, 1955, 2794, -49, 380 • spawn2 #an\_undead\_marine · 93303, 0, 0, 1954, 2855, -49, 380 • spawn2 #an\_undead\_marine · 93303, 0, 0, 1915, 2825, -49, 380 • spawn2 #an\_undead\_marine · 93303, 0, 0, 1915, 2794, -49, 380 • spawn2 #an\_undead\_marine · 93303, 0, 0, 1915, 2855, -49, 380 • signal a\_cliff\_golem · 93077, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 36 | e.timer == "Depop" | stop\_timer "Depop" • depop\_with\_timer |
| event\_timer · 39 | e.timer == "sit" | SetAppearance 1 • stop\_timer "sit" |

## I04385

**an undead foreman** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/an_undead_foreman.lua)

NPC candidates 93082

**Inputs** · hail / new worker

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/an_undead_foreman.lua#L7) emanating, foreman, sockets, undead, vacant • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/an_undead_foreman.lua#L8) \[new worker\] · Huh, Speak, worker · question |
| event\_say · 9 | e.message:findi("new worker") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/an_undead_foreman.lua#L10) Hmmph, sledgehammer, favorite, payment, sockets, flesh |
| event\_trade · 16 | Jade #10023 | [L17 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/an_undead_foreman.lua#L17) sledgehammer, foreman, hollow, places, socket • [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/an_undead_foreman.lua#L18) Scaled, Trident, assigned, decks, lower • SummonItem Worker Sledgemallet #12863 |
| event\_trade · 20 | otherwise | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/an_undead_foreman.lua#L21) entrust, item |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04347

**an undead marine** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/%2523an_undead_marine.lua)

NPC candidates 93126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2700000 |
| event\_timer · 10 | e.timer == "depop" | depop |

## I04386

**an undead marine** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/an_undead_marine.lua)

NPC candidates 93126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 7 | (x == 2146 and y == 2445) or (x == 2151 and y == 2440) or (x == 2136 and y == 2453) or (x == 2124 and y == 2465) or (x == 2130 and y == 2459) or (x == 2142 and y == 2448) | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/an_undead_marine.lua#L8) Sir |

## I04352

**Astral Projection** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Astral_Projection.lua)

NPC candidates 93154

**Inputs** · yes / i am the one

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9>10 | player:HasItem(1687) → e.message:findi("yes") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Astral_Projection.lua#L11) Kaiaren, Since, Unfortunately, demonstrate, techniques, thereafter, influence, destroy · hunt, standing, conflict, question |
| event\_say · 9>12 | player:HasItem(1687) → e.message:findi("i am the one") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Astral_Projection.lua#L13) chuckles • [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Astral_Projection.lua#L14) That's, However, nothingness, needlessly, discarded, sentience, decision · request, standing, question • depop\_with\_timer |
| event\_say · 17 | otherwise | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Astral_Projection.lua#L18) ignores |
| event\_trade · 24 | Trunt's Head #1686 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Astral_Projection.lua#L25) looks, down • [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Astral_Projection.lua#L26) Hmmm, impressive, interfere, students, removed, failed · question • SummonItem Eye of Kaiaren #1687 • delete\_global "Trunt" |
| event\_trade · 29 | otherwise | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Astral_Projection.lua#L30) variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04353

**Brinaa Darkpact** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Brinaa_Darkpact.lua)

NPC candidates 93114

**Inputs** · hail / help in the search

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Brinaa_Darkpact.lua#L7) \[help in the search\] · dungeons, evidence, interest, supposed, already · request, greeting, trade · variable |
| event\_say · 8 | e.message:findi("help in the search") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Brinaa_Darkpact.lua#L9) Excellent, Death, Pact, Upheaval, Yaulp, Reckoning, release, scrolls, seeking, return, i'll · request, conflict |
| event\_trade · 15 | Spell: Death Pact #19203 or Spell: Upheaval #19205 or Spell: Yaulp IV #19209 or Spell: Reckoning #19212 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Brinaa_Darkpact.lua#L16) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Unswerving Hammer #19210 \| Spell: Heroic Bond #19224 \| Spell: Sunskin #19420 \| Spell: Word of Vigor #19206 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04354

**Bukuku Wolffeetz** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Bukuku_Wolffeetz.lua)

NPC candidates 93111

**Inputs** · hail / smarty writin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Bukuku_Wolffeetz.lua#L7) \[smarty writin's\] · Har, Oooo, writin's, lukking, smarty, doze, funy · question |
| event\_say · 8 | e.message:findi("smarty writin") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Bukuku_Wolffeetz.lua#L9) Dem, Umm, Taaalisman, Jasinth, Dat's, Spirited, Scaley, Dis, Kripple, Den, Canaabaalize, Yep, favorite, painful · request, question |
| event\_trade · 15 | Spell: Cripple #19269 or Spell: Spirit of Scale #19238 or Spell: Talisman of Jasinth #19264 or Spell: Cannibalize III #19272 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Bukuku_Wolffeetz.lua#L16) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Talisman of Shadoo #19267 \| Spell: Shroud of the Spirits #19271 \| Spell: Torrent of Poison #19274 \| Spell: Insidious Decay #19266 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04355

**Captain Rottgrime** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Captain_Rottgrime.lua)

NPC candidates 93085

**Inputs** · hail / shall not allow those sarnak to overtake the danak shipyards \| shall not allow those sarnaks to overtake the danak shipyards

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Captain_Rottgrime.lua#L7) \[shall not allow those sarnak to overtake the Danak shipyards\] · Attention, Danak, shipyards, numerous, overtake, battles, nothing · question |
| event\_say · 8 | e.message:findi("shall not allow those sarnak to overtake the danak shipyards") or e.message:findi("shall not allow those sarnaks to overtake the danak shipyards") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Captain_Rottgrime.lua#L9) Stand, Head, Kill, Move, berzerkers, frontlines, shipyards, overtake, straight · request, hunt |
| event\_trade · 15 | Sarnak War Braid #12982 + Sarnak War Braid #12982 + Sarnak War Braid #12982 + Sarnak War Braid #12982 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Captain_Rottgrime.lua#L16) Word, Admiral, Move, Danak, cockatrice, frontlines, heroics, pushing, marine • SummonItem Guard of the Marines #12981 • Faction Venril Sathir #318 5 • AddEXP 10 • GiveCash 0, 0, eq.ChooseRandom(1, 2, 3), 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 26 | e.wp == 2 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Captain_Rottgrime.lua#L27) Atteeennntion • signal an\_undead\_marine · 93126, 0 |

## I04349

**daytrigger** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/93304.lua)

NPC candidates 93304

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal General\_V\`Deers · 93087, 1 |
| event\_spawn · - | — | signal #High\_Priest\_I\`Xar · 93186, 1 |
| event\_spawn · - | — | signal Dragoon\_Barber\_W\`Selo · 93124, 1 |
| event\_spawn · - | — | signal Dragoon\_T\`Vem · 93088, 1 |
| event\_spawn · - | — | signal Dragoon\_T\`Vex · 93084, 1 |
| event\_spawn · - | — | signal Dragoon\_V\`Lask · 93125, 1 |
| event\_spawn · - | — | signal Dragoon\_V\`Resh · 93086, 1 |

## I04356

**Dom K-Perl** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dom_K-Perl.lua)

NPC candidates 93148

**Inputs** · hail / rare finds / purchase / scribed tome pages / spectacle / binder

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dom_K-Perl.lua#L7) \[rare finds\] · Norrath, Strain, lighting, occasion, passage, reading, welcome · directions, greeting |
| event\_say · 8 | e.message:findi("rare finds") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dom_K-Perl.lua#L9) rummaging, scrolls, starts, books, pile • [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dom_K-Perl.lua#L10) \[purchase\] · Rare, Ahhh, Green, Sounds, occasionally, purchase, fiction, books, title · question |
| event\_say · 11 | e.message:findi("purchase") | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dom_K-Perl.lua#L12) monocle, begins, book, puts • [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dom_K-Perl.lua#L13) Hmmmm, Looks, valuable, bargain, emerald, book's, fairly |
| event\_say · 14 | e.message:findi("scribed tome pages") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dom_K-Perl.lua#L15) 2, parchment, illweed, scribed, special, create · trade |
| event\_say · 16 | e.message:findi("spectacle") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dom_K-Perl.lua#L17) \[tome binder\] · spectacles, buggers, dropped, froglok, hopping |
| event\_say · 18 | e.message:findi("binder") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dom_K-Perl.lua#L19) Origins, Pain, Sounds, Cabilis, spectacles, appears, missing, reading, binder · request, conflict |
| event\_trade · 25 | Emerald #10029 | AddEXP 500 • SummonItem Before Green #18068 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04357

**Dragoon Barber W-Selo** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dragoon_Barber_W-Selo.lua)

NPC candidates 93124

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 1 | depop\_with\_timer |
| event\_signal · 7 | e.signal == 2 | MoveTo 2733, 2490, -49, 390, true |
| event\_signal · 9 | e.signal == 3 | start 282 |

## I04358

**Dragoon T-Vem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dragoon_T-Vem.lua)

NPC candidates 93088

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 1 | depop\_with\_timer |
| event\_signal · 7 | e.signal == 2 | MoveTo 2733, 2470, -49, 390, true |
| event\_signal · 9 | e.signal == 3 | start 278 |

## I04359

**Dragoon T-Vex** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dragoon_T-Vex.lua)

NPC candidates 93084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 1 | depop\_with\_timer |
| event\_signal · 7 | e.signal == 2 | MoveTo 2734, 2476, -49, 390, true |
| event\_signal · 9 | e.signal == 3 | start 279 |

## I04360

**Dragoon V-Lask** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dragoon_V-Lask.lua)

NPC candidates 93125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 1 | depop\_with\_timer |
| event\_signal · 7 | e.signal == 2 | MoveTo 2733, 2480, -49, 390, true |
| event\_signal · 9 | e.signal == 3 | start 280 |

## I04361

**Dragoon V-Resh** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dragoon_V-Resh.lua)

NPC candidates 93086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 1 | depop\_with\_timer |
| event\_signal · 7 | e.signal == 2 | MoveTo 2734, 2464, -49, 390, true |
| event\_signal · 9 | e.signal == 3 | start 281 |

## I04362

**Drixiv Arcut** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Drixiv_Arcut.lua)

NPC candidates 93091

**Inputs** · hail / curse / redemption / ancient armor / virtue / trooper / boots / bracer / gauntlets / greaves

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Drixiv_Arcut.lua#L7) \[trooper\] · Begone, trooper, unless, armor, seek · directions, standing |
| event\_say · 8 | e.message:findi("curse") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Drixiv_Arcut.lua#L9) \[redemption\] · Iksar, redemption, details, explain, written, bother |
| event\_say · 10 | e.message:findi("redemption") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Drixiv_Arcut.lua#L11) \[ancient armor\] · Syriash, Howling, Stones, Whether, redemption, brothers', providing, salvation, relieved · directions |
| event\_say · 12 | e.message:findi("ancient armor") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Drixiv_Arcut.lua#L13) \[virtue\] · Guard, Chosen, ancestors, reflects, strength, balance, learned · question |
| event\_say · 14 | e.message:findi("virtue") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Drixiv_Arcut.lua#L15) \[boots / greaves / gauntlets / bracers\] · Banded, Syriash, righteousness, appropriate, confidence, symbolized, gauntlets · request, directions |
| event\_say · 16 | e.message:findi("trooper") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Drixiv_Arcut.lua#L17) \[boots / bracer / gauntlets / greaves\] · gauntlets, greaves, provide, bracer, boots |
| event\_say · 18 | e.message:findi("boots") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Drixiv_Arcut.lua#L19) Harbinger, Cabilis, confidence, confident, ancients, brothers, control · request, question • SummonItem Illegible Note: Boots #14794 |
| event\_say · 21 | e.message:findi("bracer") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Drixiv_Arcut.lua#L22) Else, Archduke, Cabilis, righteousness, ancestors, forearms, bracers, enemies · request, directions, conflict • SummonItem Illegible Note: Bracer #14791 |
| event\_say · 24 | e.message:findi("gauntlets") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Drixiv_Arcut.lua#L25) Without, Chosen, Crusaders, Greenmist, Archduke, righteousness, instruments, intimately, ancestors, recognize · request • SummonItem Illegible Note: Gauntlets #14792 |
| event\_say · 27 | e.message:findi("greaves") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Drixiv_Arcut.lua#L28) Brood, Kotiz, Harbinger, instructions, confidence, hesitance, instantly, exposed · request, standing • SummonItem Illegible Note: Greaves #14793 |
| event\_trade · 35 | Glosk's Reference: Boots #14813 + Banded Boots #3064 | SummonItem Trooper Scale Boots #4983 • AddEXP 10000 |
| event\_trade · 39 | Xog's Reference: Bracer #14808 + Banded Bracer #3061 | SummonItem Trooper Scale Bracers #4980 • AddEXP 10000 |
| event\_trade · 43 | Glosk's Reference: Greaves #14831 + Banded Leggings #3063 | SummonItem Trooper Scale Greaves #4982 • AddEXP 10000 |
| event\_trade · 47 | Xog's Reference: Gauntlet #14809 + Banded Gauntlets #3062 | SummonItem Trooper Scale Gauntlets #4981 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04363

**Dyth X-Teria** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua)

NPC candidates 93116

**Inputs** · hail / new spells / brain bite / gather a few souls / interlopers / take the bottles

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L7) Neriak, wizardry, appears, clearly, emblem, master • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L8) \[new spells\] · Speak, Neriak, Kunark, adventuring, information, dispatched, knowledge, research |
| event\_say · 9 | e.message:findi("new spells") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L10) \[Brain Bite\] · Within, Neriak, Brain, Bite, civilizations, discovered, knowledge, extinct, ordered · directions |
| event\_say · 11 | e.message:findi("brain bite") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L12) \[gather a few souls\] · Brain, Bite, gather, souls, spell, copy, glad · request |
| event\_say · 13 | e.message:findi("gather a few souls") | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L14) bottles, reveals, ornate, three • [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L15) \[interlopers / take the bottles\] · While, Brain, Bite, Unfortunately, encountered, interlopers, dispatch, finished, garrison · question |
| event\_say · 16 | e.message:findi("interlopers") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L17) Hampton, Mardon, Ryla, fortress, garrison, infested, informed, ancient |
| event\_say · 18 | e.message:findi("take the bottles") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L19) bottles, peridot, prepare, require, finish · request |
| event\_trade · 25 | Onyx #10027 + Peridot #10028 + Star Rose Quartz #10021 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L26) Hampton, bottle, called • [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L27) Mardon, identify, bottle • [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L28) Identify, Ryla's, prison, comes • SummonItem Ornate Bottle #12962 • SummonItem Ornate Bottle #12963 • SummonItem Ornate Bottle #12964 |
| event\_trade · 32 | Bottle of Swirling Smoke #12965 + Bottle of Swirling Smoke #12966 + Bottle of Swirling Smoke #12967 | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L33) bottle's, swirling, thousand, tortured, empties • [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Dyth_X-Teria.lua#L34) hopefully, forget, hatred, reward, blast · gratitude • SummonItem Scroll of Brain Bite #12968 • Faction Venril Sathir #318 30 • AddEXP 3322176 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04364

**Galdon Vok Nir** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Galdon_Vok_Nir.lua)

NPC candidates 93147

**Inputs** · Hail / What will you trade for the skull of Di Nozok? / sealed canopic / dai keys

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Galdon_Vok_Nir.lua#L4) outsiders, innocent, brought, deserve, people · request, gratitude |
| event\_say · 5 | e.message:findi("What will you trade for the skull of Di Nozok?") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Galdon_Vok_Nir.lua#L6) 2, Ton, Warrior, Totems, Canopie, Nozok, Overseer, Dlubish, 400, frogloks, bidding, council, goblins, goblin · request, trade, question |
| event\_say · 7 | e.message:findi("sealed canopic") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Galdon_Vok_Nir.lua#L8) Vok, Nir, ancestors, craftsmen, canopics, stumbled, ancient |
| event\_say · 9 | e.message:findi("dai keys") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Galdon_Vok_Nir.lua#L10) Dai, grandfather, together, ceramic, crafted, warrior |
| event\_trade · 17 | Ton Warrior Totem #12743 + Ton Warrior Totem #12744 + Dai Nozok skull canopic #12742 + gold 400 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Galdon_Vok_Nir.lua#L18) Overseer, attempt, suppose, fallen, asked, deal • QuestReward Iksar Skull #12740 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04365

**General V-Deers** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/General_V-Deers.lua)

NPC candidates 93087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 1 | depop\_with\_timer |
| event\_signal · 7 | e.signal == 2 | MoveTo 2717, 2500, -49, 130, true • set\_timer "getset", 525000 |
| event\_timer · 14 | e.timer == "getset" | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/General_V-Deers.lua#L16) Dragoons, Attention, Right, face • stop\_timer "getset" • start 277 |
| event\_waypoint\_arrive · 22 | e.wp == 1 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/General_V-Deers.lua#L23) Forward, Eighty, Pick, dragoon, soldier, follow, second, weapon • signal #High\_Priest\_I\`Xar · 93186, 3 • signal Dragoon\_Barber\_W\`Selo · 93124, 3 • signal Dragoon\_T\`Vem · 93088, 3 • signal Dragoon\_T\`Vex · 93084, 3 • signal Dragoon\_V\`Lask · 93125, 3 • signal Dragoon\_V\`Resh · 93086, 3 |

## I04366

**Gogu the Smasher** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Gogu_the_Smasher.lua)

NPC candidates 93155

**Inputs** · what realm of heroes / who cazic / who kizrak the tyrant

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("what realm of heroes") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Gogu_the_Smasher.lua#L6) \[Cazic / Kizrak the Tyrant\] · Cazic, Der, Norrath, Kizrak, Tyrant, heroes, strong, things, xactly, cause · directions |
| event\_say · 7 | e.message:findi("who cazic") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Gogu_the_Smasher.lua#L8) Cazic, Thule, Faceless, Lord, Fear, Oggok, cazic-thule, basher, befoor, nobody, others · directions |
| event\_say · 9 | e.message:findi("who kizrak the tyrant") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Gogu_the_Smasher.lua#L10) Kisrak, Tyrant, Realm, Oggok, lookin', heroes, nother, smart, smash |

## I04342

**High Priest I-Xar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/%2523High_Priest_I-Xar.lua)

NPC candidates 93186

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 1 | depop\_with\_timer |
| event\_signal · 7 | e.signal == 2 | MoveTo 2734, 2476, -49, 390, true |
| event\_signal · 9 | e.signal == 3 | start 283 |

## I04367

**Impaler Tzilug** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Impaler_Tzilug.lua)

NPC candidates 93149

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Dull Emerald #10634 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Impaler_Tzilug.lua#L9) bidding, return, leave, done, land · request, standing • AddEXP 10000 • SummonItem Enchanted Emerald #10621 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04343

**Irionu Bastun** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/%2523Irionu_Bastun.lua)

Empty file. No dialogue inferred.

## I04368

**Ixpacan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Ixpacan.lua)

NPC candidates 93185

**Inputs** · hail / busy / wish to hear / sages of cabilis / collect these items

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Ixpacan.lua#L14) \[busy\] · Hmm, problems, listen, though, busy · question |
| event\_say · 15 | e.message:findi("busy") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Ixpacan.lua#L16) necromancy, concern, gifted, unless, proof |
| event\_say · 17 | e.message:findi("wish to hear") and has\_skullcap\_global(e) | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Ixpacan.lua#L18) \[sages of Cabilis / collect these items\] · Library, Charasis, Being, Cabilis, summoning, recently, collect, request, minion · request, directions |
| event\_say · 19 | e.message:findi("sages of cabilis") and has\_skullcap\_global(e) | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Ixpacan.lua#L20) Cabilis, greatness, retrieve, greater, welcome, beside · greeting |
| event\_say · 21 | e.message:findi("collect these items") and has\_skullcap\_global(e) | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Ixpacan.lua#L22) Even, Cabilis, Maybe, reincarnations, reflection, broodling, poisoned, probably · request, directions, conflict • SummonItem Ixpacan's Tome #48041 |
| event\_trade · 29 | Child of Charasis Remains #48044 + Necromancer Skullcap #4267 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Ixpacan.lua#L30) Dark, Arts, Maybe, mastering, necessary, continue, yourself, another · gratitude • AddEXP 20000 • SummonItem Demi Lich Skullcap #48043 |
| event\_trade · 33 | Necromancer Skullcap #4267 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Ixpacan.lua#L36) \[wish to hear\] · dilemma, explain, gifted, truly, arts • SummonItem Necromancer Skullcap #4267 • set\_global "skullcap", "1", 5, "F" |
| event\_trade · 37 | Ixpacan's Tome #48042 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Ixpacan.lua#L38) Wonderful, Sages, Step, Charasis, brought, conjure, bright, future, asked • [L39 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Ixpacan.lua#L39) Ixpacan, incantations, shadows, appear, starts, begin • [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Ixpacan.lua#L41) Defeat, destroys, control, both, it's · hunt • spawn2 child\_of\_Charasis · 93189, 0, 0, NPC.X, NPC.Y + 5, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04369

**Kurron Ni** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Kurron_Ni.lua)

NPC candidates 93083

**Inputs** · hail / mission / seek / i am worthy / agreed

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Kurron_Ni.lua#L14) interfere, delicate, stranger, mission, relieve |
| event\_say · 15 | e.message:findi("mission") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Kurron_Ni.lua#L16) Innoruuk, shadowknight, complete, pathetic, foolish, mission · request, directions • attack player.Name |
| event\_say · 18 | e.message:findi("seek") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Kurron_Ni.lua#L19) completing, assisting, traveled, finding, mission · standing |
| event\_say · 20 | e.message:findi("i am worthy") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Kurron_Ni.lua#L21) Agreed, worthiness, details, however, mission, doubt · question |
| event\_say · 22 | e.message:findi("agreed") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Kurron_Ni.lua#L23) Darkforge, 900, breastplate, platinum, greaves, return, helm · request, trade |
| event\_trade · 30 | Darkforge Breastplate #3141 + Darkforge Greaves #3145 + Darkforge Helm #3140 + platinum 900 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Kurron_Ni.lua#L31) complete, honestly, mission, perfect, didn't · gratitude · variable • Faction Truespirit #404 7 |
| event\_trade · 30>33 | Darkforge Breastplate #3141 + Darkforge Greaves #3145 + Darkforge Helm #3140 + platinum 900 → letter == 0 | AddItem Letter to Duriek #18099 · 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04370

**Modani Qu-Loni** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Modani_Qu-Loni.lua)

NPC candidates 93150

**Inputs** · hail / ready / chalice of kings / xolion rod / snow blossoms / innoruuks word

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Modani_Qu-Loni.lua#L9) hidden, inside, myriad, softly, magic · directions |
| event\_say · 10 | e.message:findi("ready") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Modani_Qu-Loni.lua#L11) Scattered, Xolion, Rod, Innoruuk's, Word, Chalice, Kings, throughout, blossoms, collect, various, return · request |
| event\_say · 12 | e.message:findi("chalice of kings") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Modani_Qu-Loni.lua#L13) Chalice, Kings, Previously, discovered, recently, magical, thought, create |
| event\_say · 14 | e.message:findi("xolion rod") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Modani_Qu-Loni.lua#L15) Nothing, civilization, discovered, continent, ancient, scaled |
| event\_say · 16 | e.message:findi("snow blossoms") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Modani_Qu-Loni.lua#L17) widespread, creation, flowers, process, places |
| event\_say · 18 | e.message:findi("innoruuks word") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Modani_Qu-Loni.lua#L19) Innoruuk, underestimated, component, crafting, doctrine, material |
| event\_trade · 25 | Jeb's Seal #10604 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Modani_Qu-Loni.lua#L26) Jeb's, Serpent, components, collected, collect, combine, provide · request, question • SummonItem Jeb's Seal #10604 • SummonItem Enchanters Sack #17861 |
| event\_trade · 29 | Sack For Modani #10635 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Modani_Qu-Loni.lua#L30) Excellent, master, second, clear, piece, staff · directions • Faction Truespirit #404 30 • AddEXP 100000 • SummonItem 1st Piece of Staff #10610 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04371

**Nekexin Virulence** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Nekexin_Virulence.lua)

NPC candidates 93043

**Inputs** · corruption

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "daydream", 1800000 |
| event\_timer · - | — | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Nekexin_Virulence.lua#L11) disintegrate, chuckles, watching, beneath, notices |
| event\_say · 15 | e.message:findi("corruption") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Nekexin_Virulence.lua#L16) Corruption, nothing, staring, grins, water, goes · question |
| event\_trade · 22 | Froglok Essence #20696 + Green Tree Bark #20686 + Pure Lakewater #20685 + Pod of Seawater #20687 | [L23 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Nekexin_Virulence.lua#L23) dissolves, retrieved, floating, realizes, swirling • SummonItem Cleansed Spirit of Kunark #20699 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04350

**nighttrigger** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/93305.lua)

NPC candidates 93305

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal General\_V\`Deers · 93087, 2 |
| event\_spawn · - | — | signal #High\_Priest\_I\`Xar · 93186, 2 |
| event\_spawn · - | — | signal Dragoon\_Barber\_W\`Selo · 93124, 2 |
| event\_spawn · - | — | signal Dragoon\_T\`Vem · 93088, 2 |
| event\_spawn · - | — | signal Dragoon\_T\`Vex · 93084, 2 |
| event\_spawn · - | — | signal Dragoon\_V\`Lask · 93125, 2 |
| event\_spawn · - | — | signal Dragoon\_V\`Resh · 93086, 2 |

## I04372

**Osvima K-Matim** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Osvima_K-Matim.lua)

Empty file. No dialogue inferred.

## I04387

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/player.lua)

Empty file. No dialogue inferred.

## I04373

**Pungub Brawlum** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Pungub_Brawlum.lua)

Empty file. No dialogue inferred.

## I04374

**Siladdarae N-Riese** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Siladdarae_N-Riese.lua)

NPC candidates 93109

**Inputs** · hail / missing scrolls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Siladdarae_N-Riese.lua#L7) \[missing scrolls\] · collecting, formidable, comforts, finished, dangers · greeting, standing · variable |
| event\_say · 8 | e.message:findi("missing scrolls") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Siladdarae_N-Riese.lua#L9) Travelers, Outlands, Theft, Thoughts, Color, Slant, Cripple, Dementia, knowledge, bringing, darkness, numerous, specific · request, directions, gratitude |
| event\_trade · 15 | Spell: Theft of Thought #19374 or Spell: Color Slant #19378 or Spell: Cripple #19269 or Spell: Dementia #19384 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Siladdarae_N-Riese.lua#L16) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Boon of the Clear Mind #19386 \| Spell: Clarity II #19379 \| Spell: Recant Magic #19381 \| Spell: Wake of Tranquility #19215 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04375

**Slicia J-Singe** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Slicia_J-Singe.lua)

NPC candidates 93110

**Inputs** · hail / magical scrolls / have something you need \| have something i need \| something do you need

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Slicia_J-Singe.lua#L7) \[magical scrolls\] · everything, so-called, magical, scrolls, thought · question |
| event\_say · 8 | e.message:findi("magical scrolls") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Slicia_J-Singe.lua#L9) \[have something I need\] · Unless, failing, hearing, gone · question |
| event\_say · 10 | e.message:findi("have something you need") or e.message:findi("have something i need") or e.message:findi("something do you need") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Slicia_J-Singe.lua#L11) Gift, Xev, Bristlebane's, Bundle, Quiver, Marr, Scars, Sigil, scrolls, leave, sight, trade, fair · standing |
| event\_trade · 17 | Spell: Bristlebane\`s Bundle #19351 or Spell: Gift of Xev #19347 or Spell: Quiver of Marr #19354 or Spell: Scars of Sigil #19358 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Slicia_J-Singe.lua#L18) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Boon of Immolation #19368 \| Spell: Scintillation #19346 \| Spell: Vocarate: Fire #19355 \| Spell: Vocarate: Air #19357 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04376

**Soulbinder Kardin** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Soulbinder_Kardin.lua)

NPC candidates 93156

See the source for control flow or shared behavior.

## I04377

**Tektite** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Tektite.lua)

NPC candidates 93143

**Inputs** · tektite

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("tektite") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Tektite.lua#L7) uncontrollably, grinding, creates, cloud, cough · directions, question |
| event\_trade · 13 | Carnelian #10011 + Carnelian #10011 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Tektite.lua#L14) carnelian, towards, places, plains, socket • [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Tektite.lua#L15) carnelian, brightly, fragment, scarlet, tektite • SummonItem Tektite #12831 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04378

**Tin Banker Assistant** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Tin_Banker_Assistant.lua)

NPC candidates 93151

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Tin_Banker_Assistant.lua#L7) Insert, Metal, Key, whirrrr |
| event\_trade · 13 | Metal Key #12849 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Tin_Banker_Assistant.lua#L14) Whirrrr • SummonItem Dusty Tome #55978 • GiveCash 6, 6, 6, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04344

**Translocator Breya** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/%2523Translocator_Breya.lua)

Empty file. No dialogue inferred.

## I04379

**Utandar Rizndown** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Utandar_Rizndown.lua)

NPC candidates 93112

**Inputs** · hail / new powers / lacking

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Utandar_Rizndown.lua#L7) \[new powers\] · prosperous, growing, numbers, travels, welcome · greeting |
| event\_say · 8 | e.message:findi("new powers") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Utandar_Rizndown.lua#L9) \[lacking\] · collection, complete, homeland, powerful, lacking · request |
| event\_say · 10 | e.message:findi("lacking") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Utandar_Rizndown.lua#L11) Atol's, Spectral, Shackles, Tears, Druzzil, Inferno, Pillar, Frost, al'kabor, exchange, another, missing, perform · request |
| event\_trade · 17 | Spell: Atol\`s Spectral Shackles #19315 or Spell: Inferno of Al\`Kabor #19322 or Spell: Pillar of Frost #19318 or Spell: Tears of Druzzil #19319 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Utandar_Rizndown.lua#L18) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Tears of Solusek #19329 \| Spell: Abscond #19320 \| Spell: Thunderbolt #19324 \| Spell: Tishan\`s Discord #19317 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04380

**Vaean the Night** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Vaean_the_Night.lua)

NPC candidates 93113

**Inputs** · hail / mortal bidding

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Vaean_the_Night.lua#L7) \[mortal bidding\] · Outlands, inhabitants, perished, stronger, bidding, succumb · greeting |
| event\_say · 8 | e.message:findi("mortal bidding") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Vaean_the_Night.lua#L9) Thus, Splurt, Defoliation, Covergence, Thrall, Bones, knowledge, returning, situation, addition, another · request |
| event\_trade · 15 | Spell: Convergence #19423 or Spell: Defoliation #19296 or Spell: Splurt #19294 or Spell: Thrall of Bones #19299 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Vaean_the_Night.lua#L16) Farewell, knowledge, business, promised, gained, scroll • SummonItem pool Spell: Minion of Shadows #19297 \| Spell: Sacrifice #19421 \| Spell: Scent of Terris #19408 \| Spell: Shadowbond #19409 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04381

**Vaxxim T-Quoren** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Vaxxim_T-Quoren.lua)

Empty file. No dialogue inferred.

## I04382

**Xlixinar Arcut** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua)

NPC candidates 93090

**Inputs** · hail / curse / redemption / ancient armor / virtue / trooper / breastplate / pauldron / helm / vambraces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L7) \[trooper\] · Begone, trooper, unless, armor, seek · directions, standing |
| event\_say · 8 | e.message:findi("curse") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L9) \[redemption\] · Iksar, redemption, details, explain, written, bother |
| event\_say · 10 | e.message:findi("redemption") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L11) \[ancient armor\] · Syriash, Howling, Stones, Whether, redemption, brothers', providing, salvation, relieved · directions |
| event\_say · 12 | e.message:findi("ancient armor") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L13) \[virtue\] · Guard, Chosen, ancestors, reflects, strength, balance, learned · question |
| event\_say · 14 | e.message:findi("virtue") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L15) \[helm / pauldrons / vambraces / breastplate\] · Banded, perseverence, breastplate, attaining, pauldrons, sacrifice · request |
| event\_say · 16 | e.message:findi("trooper") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L17) \[breastplate / pauldrons / helm / vambraces\] · breastplate, pauldrons, vambraces, provide, helm |
| event\_say · 18 | e.message:findi("breastplate") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L19) Lastly, righteousness, perseverance, shadowknight, confidence, frustrated · standing • SummonItem Illegible Note: Breastplate #14789 |
| event\_say · 21 | e.message:findi("pauldron") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L22) Upon, Lord, Pain, Without, ancestors, authority, recognize, sacrifice, shoulders · request, directions • SummonItem Illegible Note: Pauldron #14795 |
| event\_say · 24 | e.message:findi("helm") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L25) Swifttails, Grand, Master, Court, Whoever, instruction, legionnaire, awarded, learned, masters · request • SummonItem Illegible Note: Helm #14788 |
| event\_say · 27 | e.message:findi("vambraces") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L28) Unless, Chosen, Cabilis, obligations, abilities, sacrifice, strength, mystics · request • SummonItem Illegible Note: Vambraces #14790 |
| event\_trade · 35 | Glox Reference #14783 + Banded Helm #3053 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L36) done · gratitude • SummonItem Trooper Scale Helm #4976 • AddEXP 10000 |
| event\_trade · 40 | Vek's Reference: Vambraces #14786 + Banded Sleeves #3060 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L41) done · gratitude • SummonItem Trooper Scale Vambraces #4979 • AddEXP 10000 |
| event\_trade · 45 | Glox Reference #14783 + Banded Mail #3056 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L46) done · gratitude • SummonItem Trooper Scale Breastplate #4977 • AddEXP 10000 |
| event\_trade · 50 | Vek's Reference: Pauldrons #14787 + Banded Mantle #3057 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/Xlixinar_Arcut.lua#L51) sacrifice, pauldron, learned, trooper, scale • SummonItem Trooper Scale Pauldron #4978 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04345

**Yiln Darksly** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/overthere/%2523Yiln_Darksly.lua)

Empty file. No dialogue inferred.

