# The Overthere · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a cliff golem](#t02747) · [a glowing cliff golem](#t02748) · [a skeleton worker](#t02700) · [Alchemist Granika](#t02703) · [an undead foreman](#t02749) · [an undead marine](#t02699) · [an undead marine](#t02750) · [Astral Projection](#t02704) · [Bloated Belly](#t02705) · [Brinaa Darkpact](#t02706) · [Bukuku Wolffeetz](#t02707) · [Captain Rottgrime](#t02708) · [Dom K-Perl](#t02709) · [Dragoon Barber W-Selo](#t02710) · [Dragoon T-Vex](#t02711) · [Dragoon TVem](#t02712) · [Dragoon V-Lask](#t02713) · [Dragoon V-Resh](#t02714) · [DragoonDay](#t02701) · [DragoonNight](#t02702) · [Drixiv Arcut](#t02715) · [Dyth X-Teria](#t02716) · [Finlay Kitoran](#t02717) · [Galdon Vok Nir](#t02718) · [General V-Deers](#t02719) · [Gogu the Smasher](#t02720) · [High Priest I-Xar](#t02697) · [Impaler Tzilug](#t02721) · [Kelsi Q-Grinol](#t02722) · [Kurron Ni](#t02698) · [Kurron Ni](#t02723) · [Lissa T-Born](#t02724) · [Modani Qu-Loni](#t02725) · [Nekexin Virulence](#t02726) · [Siladdarae N-Riese](#t02727) · [Slicia J-Singe](#t02728) · [Soulbinder Kardin](#t02729) · [Tektite](#t02730) · [Tin Banker I](#t02731) · [Tin Merchant I](#t02732) · [Tin Merchant II](#t02733) · [Tin Merchant III](#t02734) · [Tin Merchant IV](#t02735) · [Tin Merchant IX](#t02736) · [Tin Merchant V](#t02737) · [Tin Merchant VI](#t02738) · [Tin Merchant VII](#t02739) · [Tin Merchant VIII](#t02740) · [Tin Merchant X](#t02741) · [Tin Merchant XI](#t02742) · [Utandar Rizndown](#t02743) · [Vaean the Night](#t02744) · [Vizra L-Nizlon](#t02745) · [Xlixinar Arcut](#t02746)

## T02747

**a cliff golem** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/a_cliff_golem.lua)

NPC candidates 93077

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3 | e.signal == 0 | depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02748

**a glowing cliff golem** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/a_glowing_cliff_golem.lua)

NPC candidates 93002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02700

**a skeleton worker** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/93182.lua)

NPC candidates 93182

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 11 | A Spectacle #12848 + Forsaken Pariah Mask #12850 + Evergreen Ivy Ringband #12851 + Green Death Rum #12610 | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/93182.lua#L12) ribcage, guides, metal, takes, feel • QuestReward A Metal Key #12849 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 14 | A Spectacle #12848 | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/93182.lua#L15) Bash, Faces, Pariah, evergreen, creaking, entangle, remember, working • QuestReward A Spectacle #12848 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02703

**Alchemist Granika** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Alchemist_Granika.lua)

NPC candidates 93075

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "sit", 10000 |
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Alchemist_Granika.lua#L8) proof, sight, gone, sent, show |
| event\_trade · 14 | Bottle of Liquid Deklium #3892 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Alchemist_Granika.lua#L15) Heirophant, Oxyn, Prepare, Outlander's, Deklium, Crusader, tynnomium, creature, location, prophecy, smallest · request, directions • stop\_timer "sit" • start 4 • set\_timer "Depop", 8000 • spawn2 a\_glowing\_cliff\_golem · 93002, 46, 0, 2240, 2764, -49, 190 • spawn2 Watch\_Sergeant\_Grolj · 93005, 5, 0, 2240, 2698, -49, 190 • spawn2 #an\_undead\_marine · 93004, 47, 0, 2260, 2794, -49, 190 • spawn2 #an\_undead\_marine · 93004, 48, 0, 2260, 2698, -49, 190 • spawn2 #an\_undead\_marine · 93004, 49, 0, 2280, 2794, -49, 190 • spawn2 #an\_undead\_marine · 93004, 50, 0, 2280, 2698, -49, 190 • signal a\_cliff\_golem · 93077, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 31 | e.timer == "Depop" | stop\_timer "Depop" • depop\_with\_timer |
| event\_timer · 34 | e.timer == "sit" | SetAppearance 1 • stop\_timer "sit" |

## T02749

**an undead foreman** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/an_undead_foreman.lua)

NPC candidates 93082

**Inputs** · hail / new worker

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/an_undead_foreman.lua#L3) \[new worker\] · Huh, Speak, emanating, sockets, vacant, worker, faint · question |
| event\_say · 4>5 | e.message:findi("new worker") → player:GetFaction(NPC) \<= 4 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/an_undead_foreman.lua#L6) Hmmph, sledgehammer, favorite, payment, sockets, flesh |
| event\_say · 4>7 | e.message:findi("new worker") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/an_undead_foreman.lua#L8) Leave, blithering, decide, myself, tongue, wonder · directions, standing, conflict, question |
| event\_trade · 16 | player:GetFaction(NPC) \<= 4 and Jade #10023 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/an_undead_foreman.lua#L17) sledgehammer, hollow, places, socket, within • [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/an_undead_foreman.lua#L18) Scaled, Trident, assigned, decks, lower • QuestReward Worker Sledgemallet #12863 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 22 | returned | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/an_undead_foreman.lua#L23) entrust, item |

## T02699

**an undead marine** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/%23an_undead_marine.lua)

NPC candidates 93126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02750

**an undead marine** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/an_undead_marine.lua)

NPC candidates 93126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | (x==2146 and NPC.Y==2445) or (NPC.X==2151 and NPC.Y==2440) or (NPC.X==2136 and NPC.Y==2453) or (NPC.X==2124 and NPC.Y==2465) or (NPC.X==2130 and NPC.Y==2459) or (NPC.X==2142 and NPC.Y==2448) | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/an_undead_marine.lua#L3) Sir |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02704

**Astral Projection** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Astral_Projection.lua)

NPC candidates 93154

**Inputs** · hail / yes / i am the one

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Astral_Projection.lua#L4) ignores |
| event\_say · 5 | e.message:findi("yes") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Astral_Projection.lua#L6) Kaiaren, Since, Unfortunately, demonstrate, techniques, thereafter, influence, destroy · hunt, standing, conflict, question · variable |
| event\_say · 7 | e.message:findi("i am the one") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Astral_Projection.lua#L8) chuckles • [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Astral_Projection.lua#L9) Thats, However, nothingness, needlessly, discarded, sentience, decision · request, standing, question · variable • depop\_with\_timer |
| event\_trade · 17 | Trunt's Head #1686 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Astral_Projection.lua#L18) looks, down • [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Astral_Projection.lua#L19) Hmmm, impressive, interfere, students, removed, failed · question • QuestReward Eye of Kaiaren #1687 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02705

**Bloated Belly** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Bloated_Belly.lua)

NPC candidates 839

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 17 · 14 | e.wp == 29 | MovePC 96, 1159, -1479, 18, 0 |

## T02706

**Brinaa Darkpact** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Brinaa_Darkpact.lua)

NPC candidates 93114

**Inputs** · Hail / help in the search

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Brinaa_Darkpact.lua#L3) \[help in the search\] · dungeons, evidence, interest, supposed, already · request, greeting, trade · variable |
| event\_say · 4 | e.message:findi("help in the search") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Brinaa_Darkpact.lua#L5) Excellent, Death, Pact, Upheaval, Yaulp, Reckoning, release, scrolls, seeking, return, i'll · request, conflict |
| event\_trade · 12 | count \> 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Brinaa_Darkpact.lua#L14) Farewell, knowledge, business, promised, gained, scroll • QuestReward pool Spell: Unswerving Hammer #19210 \| Spell: Heroic Bond #19224 \| Spell: Sunskin #19420 \| Spell: Word of Vigor #19206 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02707

**Bukuku Wolffeetz** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Bukuku_Wolffeetz.lua)

NPC candidates 93111

**Inputs** · Hail / smarty writin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Bukuku_Wolffeetz.lua#L3) \[smarty writin's\] · Har, Oooo, writin's, lukking, smarty, doze, funy · question |
| event\_say · 4 | e.message:findi("smarty writin") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Bukuku_Wolffeetz.lua#L5) Dem, Umm, Taaalisman, Jasinth, Dat's, Spirited, Scaley, Dis, Kripple, Den, Canaabaalize, Yep, favorite, painful · request, question |
| event\_trade · 12 | count \> 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Bukuku_Wolffeetz.lua#L14) Farewell, knowledge, business, promised, gained, scroll • QuestReward pool Spell: Talisman of Shadoo #19267 \| Spell: Shroud of the Spirits #19271 \| Spell: Torrent of Poison #19274 \| Spell: Insidious Decay #19266 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02708

**Captain Rottgrime** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Captain_Rottgrime.lua)

NPC candidates 93085

**Inputs** · hail / shall not allow those sarnak to overtake the danak shipyards

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Captain_Rottgrime.lua#L3) \[shall not allow those sarnak to overtake the Danak shipyards\] · Attention, Danak, shipyards, numerous, overtake, battles, nothing · question |
| event\_say · 4 | e.message:findi("shall not allow those sarnak to overtake the danak shipyards") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Captain_Rottgrime.lua#L5) Stand, Head, Kill, Move, berzerkers, frontlines, shipyards, overtake, straight · request, hunt |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Captain_Rottgrime.lua#L11) marine, keep, work |
| event\_trade · 14 | A Sarnak War Braid #12982 + A Sarnak War Braid #12982 + A Sarnak War Braid #12982 + A Sarnak War Braid #12982 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Captain_Rottgrime.lua#L15) Word, Admiral, Move, Danak, cockatrice, frontlines, heroics, pushing, marine • Faction Venril Sathir #318 8 • QuestReward Guard of the Marines #12981 · XP 10 · coin 0c 0s math.random(1,4)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 23 | e.wp==2 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Captain_Rottgrime.lua#L24) Atteeennntion • signal an\_undead\_marine · 93126 |

## T02709

**Dom K-Perl** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dom_K-Perl.lua)

NPC candidates 93148

**Inputs** · hail / rare finds / purchase / scribed tome pages / spectacle / binder

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dom_K-Perl.lua#L3) \[rare finds\] · Norrath, Strain, lighting, occasion, passage, reading, welcome · directions, greeting |
| event\_say · 4 | e.message:findi("rare finds") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dom_K-Perl.lua#L5) rummaging, scrolls, starts, books, pile • [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dom_K-Perl.lua#L6) \[purchase\] · Rare, Ahhh, Green, Sounds, occasionally, purchase, fiction, books, title · question |
| event\_say · 7 | e.message:findi("purchase") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dom_K-Perl.lua#L8) monocle, begins, book, puts • [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dom_K-Perl.lua#L9) Hmmmm, Looks, valuable, bargain, emerald, book's, fairly |
| event\_say · 10 | e.message:findi("scribed tome pages") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dom_K-Perl.lua#L11) 2, parchment, illweed, scribed, special, create · trade |
| event\_say · 12 | e.message:findi("spectacle") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dom_K-Perl.lua#L13) \[tome binder\] · spectacles, buggers, dropped, froglok, hopping |
| event\_say · 14 | e.message:findi("binder") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dom_K-Perl.lua#L15) Origins, Pain, Sounds, Cabilis, spectacles, appears, missing, reading, binder · request, conflict |
| event\_trade · 20 | Emerald #10029 | QuestReward Before Green #18068 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02710

**Dragoon Barber W-Selo** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dragoon_Barber_W-Selo.lua)

NPC candidates 93124

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | MoveTo 2864, 2997, -49, 35, true |
| event\_signal · 5 | e.signal==2 | MoveTo 2733, 2490, -49, 195, true |
| event\_signal · 7 | e.signal==3 | start 13 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02711

**Dragoon T-Vex** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dragoon_T-Vex.lua)

NPC candidates 93084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | MoveTo 2723, 2366, -49, 198, true |
| event\_signal · 5 | e.signal==2 | MoveTo 2734, 2476, -49, 195, true |
| event\_signal · 7 | e.signal==3 | start 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02712

**Dragoon TVem** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dragoon_TVem.lua)

NPC candidates 93024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | MoveTo 2390, 2527, -49, 137, true |
| event\_signal · 5 | e.signal==2 | MoveTo 2733, 2470, -49, 195, true |
| event\_signal · 7 | e.signal==3 | start 9 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02713

**Dragoon V-Lask** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dragoon_V-Lask.lua)

NPC candidates 93125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | MoveTo 2710, 3141, -49, 52, true |
| event\_signal · 5 | e.signal==2 | MoveTo 2733, 2480, -49, 195, true |
| event\_signal · 7 | e.signal==3 | start 11 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02714

**Dragoon V-Resh** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dragoon_V-Resh.lua)

NPC candidates 93086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | MoveTo 2063, 2798, -49, 132, true |
| event\_signal · 5 | e.signal==2 | MoveTo 2734, 2464, -49, 195, true |
| event\_signal · 7 | e.signal==3 | start 12 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02701

**DragoonDay** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/93304.lua)

NPC candidates 93304

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal General\_V\`Deers · 93087, 1 |
| event\_spawn · - | — | signal Dragoon\_TVem · 93024, 1 |
| event\_spawn · - | — | signal Dragoon\_T\`Vex · 93084, 1 |
| event\_spawn · - | — | signal Dragoon\_V\`Lask · 93125, 1 |
| event\_spawn · - | — | signal Dragoon\_V\`Resh · 93086, 1 |
| event\_spawn · - | — | signal Dragoon\_Barber\_W\`Selo · 93124, 1 |
| event\_spawn · - | — | signal 93186, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02702

**DragoonNight** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/93305.lua)

NPC candidates 93305

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal General\_V\`Deers · 93087, 2 |
| event\_spawn · - | — | signal 93186, 2 |
| event\_spawn · - | — | signal Dragoon\_Barber\_W\`Selo · 93124, 2 |
| event\_spawn · - | — | signal Dragoon\_TVem · 93024, 2 |
| event\_spawn · - | — | signal Dragoon\_T\`Vex · 93084, 2 |
| event\_spawn · - | — | signal Dragoon\_V\`Lask · 93125, 2 |
| event\_spawn · - | — | signal Dragoon\_V\`Resh · 93086, 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02715

**Drixiv Arcut** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua)

NPC candidates 93091

**Inputs** · hail / curse / redemption / armor / virtue / boots / bracer / guantlets / greaves

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L3) Leave, damnation, eternal, heavily, sighs, says · standing · variable |
| event\_say · 4 | e.message:findi("curse") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L5) \[redemption\] · redemption, details, explain, written, bother · variable |
| event\_say · 6 | e.message:findi("redemption") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L7) \[ancient armor\] · Howling, Stones, Whether, redemption, brothers', providing, salvation, relieved · directions · variable |
| event\_say · 8 | e.message:findi("armor") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L9) \[virtue\] · Guard, Chosen, ancestors, reflects, strength, balance, learned · question |
| event\_say · 10 | e.message:findi("virtue") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L11) \[boots / greaves / gauntlets / bracers\] · Banded, righteousness, appropriate, confidence, symbolized, gauntlets · request, directions · variable |
| event\_say · 12>13 | e.message:findi("boots") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L14) Harbinger, Cabilis, confidence, confident, ancients, brothers, control · request, question • SummonCursorItem Illegible Note: Boots #14794 |
| event\_say · 12>16 | e.message:findi("boots") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L17) dedication, discuss, matters, cause, prove |
| event\_say · 12>18 | e.message:findi("boots") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L19) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 21>22 | e.message:findi("bracer") → player:GetFactionValue(NPC) \>= 100 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L23) Else, Archduke, Cabilis, righteousness, ancestors, forearms, bracers, enemies · request, directions, conflict • SummonCursorItem Illegible Note: Bracer #14791 |
| event\_say · 21>25 | e.message:findi("bracer") → player:GetFactionValue(NPC) \>= 0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L26) dedication, discuss, matters, cause, prove |
| event\_say · 21>27 | e.message:findi("bracer") → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L28) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 30>31 | e.message:findi("guantlets") → player:GetFactionValue(NPC) \>= 100 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L32) Without, Chosen, Crusaders, Greenmist, Archduke, righteousness, instruments, intimately, ancestors, recognize · request • SummonCursorItem Illegible Note: Gauntlets #14792 |
| event\_say · 30>34 | e.message:findi("guantlets") → player:GetFactionValue(NPC) \>= 0 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L35) dedication, discuss, matters, cause, prove |
| event\_say · 30>36 | e.message:findi("guantlets") → otherwise | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L37) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 39>40 | e.message:findi("greaves") → player:GetFactionValue(NPC) \>= 100 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L41) Brood, Kotiz, Harbinger, instructions, confidence, hesitance, instantly, exposed · request, standing • SummonCursorItem Illegible Note: Greaves #14793 |
| event\_say · 39>43 | e.message:findi("greaves") → player:GetFactionValue(NPC) \>= 0 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L44) dedication, discuss, matters, cause, prove |
| event\_say · 39>45 | e.message:findi("greaves") → otherwise | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Drixiv_Arcut.lua#L46) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 52 | Glosk's Reference: Boots #14813 + Banded Boots #3064 | QuestReward Trooper Scale Boots #4983 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 55 | Xog's Reference: Bracer #14808 + Banded Bracer #3061 | QuestReward Trooper Scale Bracers #4980 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 58 | Glosk's Reference: Greaves #14831 + Banded Leggings #3063 | QuestReward Trooper Scale Greaves #4982 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 61 | Xog's Reference: Gauntlet #14809 + Banded Gauntlets #3062 | QuestReward Trooper Scale Gauntlets #4981 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02716

**Dyth X-Teria** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua)

NPC candidates 93116

**Inputs** · Hail / new spells / brain bite / gather a few souls / interlopers / take the bottles

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L6) Neriak, wizardry, appears, clearly, emblem, master • [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L7) \[new spells\] · Speak, Neriak, Kunark, adventuring, information, dispatched, knowledge, research |
| event\_say · 8 | e.message:findi("new spells") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L9) \[Brain Bite\] · Within, Neriak, Brain, Bite, civilizations, discovered, knowledge, extinct, ordered · directions |
| event\_say · 10 | e.message:findi("brain bite") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L11) \[gather a few souls\] · Brain, Bite, gather, souls, spell, copy, glad · request |
| event\_say · 12 | e.message:findi("gather a few souls") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L13) bottles, reveals, ornate, three • [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L14) \[interlopers / take the bottles\] · While, Brain, Bite, Unfortunately, encountered, interlopers, dispatch, finished, garrison · question |
| event\_say · 15 | e.message:findi("interlopers") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L16) Hampton, Mardon, Ryla, fortress, garrison, infested, informed, ancient |
| event\_say · 17 | e.message:findi("take the bottles") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L18) bottles, peridot, prepare, require, finish · request |
| event\_trade · - | — | [L24 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L24) knowledge, wizard, souls, three |
| event\_trade · 26 | Onyx #10027 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L27) Identify, Ryla's, prison, comes • QuestReward an Ornate Bottle #12964 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 29 | Peridot #10028 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L30) Hampton, bottle, called • QuestReward an Ornate Bottle #12962 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 32 | Star Rose Quartz #10021 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L33) Mardon, identify, bottle • QuestReward an Ornate Bottle #12963 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 35 | bottle of swirling smoke #12965 + bottle of swirling smoke #12966 + bottle of swirling smoke #12967 | [L36 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Dyth_X-Teria.lua#L36) hopefully, bottle's, swirling, thousand, tortured · gratitude • Faction Venril Sathir #318 30 • QuestReward Scroll of Brain Bite #12968 · XP 3322176 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02717

**Finlay Kitoran** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Finlay_Kitoran.lua)

NPC candidates 93119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Finlay_Kitoran.lua#L8) throwing, clutter, adding, ground, people |

## T02718

**Galdon Vok Nir** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Galdon_Vok_Nir.lua)

NPC candidates 93147

**Inputs** · Hail / di nozok / open.\* canopic / sealed / key

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Galdon_Vok_Nir.lua#L3) outsiders, innocent, brought, deserve, people · request, gratitude |
| event\_say · 4 | e.message:findi("di nozok") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Galdon_Vok_Nir.lua#L5) \[open the Nozok canopic\] · Nozok, particular, legendary, canopics, family's, canopic · trade |
| event\_say · 6 | e.message:findi("open.\* canopic") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Galdon_Vok_Nir.lua#L7) \[keys of Dai\] · Dai, 400, canopic, opened, coins, skull, gold · trade, question |
| event\_say · 8 | e.message:findi("sealed") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Galdon_Vok_Nir.lua#L9) Vok, Nir, ancestors, craftsmen, canopics, stumbled, ancient |
| event\_say · 10 | e.message:findi("key") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Galdon_Vok_Nir.lua#L11) Dai, grandfather, together, ceramic, crafted, warrior |
| event\_trade · - | — | [L17 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Galdon_Vok_Nir.lua#L17) Dai, 400, canopic, require, coins, skull, gold · trade |
| event\_trade · 20 | Ton Warrior Totem #12743 + Ton Warrior Totem #12744 + Dai Nozok skull canopic #12742 + gold 400 | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Galdon_Vok_Nir.lua#L21) Dai, Suddenly, canopic, inserts, looking, hidden, twists • QuestReward Iksar Skull #12740 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02719

**General V-Deers** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/General_V-Deers.lua)

NPC candidates 93087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/General_V-Deers.lua#L3) Fall, report, guard, posts • MoveTo 2139, 2675, -49, 72, true |
| event\_signal · 6 | e.signal==2 | MoveTo 2717, 2500, -49, 65, true • set\_timer "getset", 525000 |
| event\_timer · 13 | e.timer == "getset" | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/General_V-Deers.lua#L15) Dragoons, Attention, Right, face • stop\_timer "getset" • start 8 |
| event\_waypoint\_arrive · 21 | e.wp==1 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/General_V-Deers.lua#L22) Forward, Eighty, Pick, dragoon, soldier, follow, second, weapon • signal 93186, 3 • signal Dragoon\_Barber\_W\`Selo · 93124, 3 • signal Dragoon\_TVem · 93024, 3 • signal Dragoon\_T\`Vex · 93084, 3 • signal Dragoon\_V\`Lask · 93125, 3 • signal Dragoon\_V\`Resh · 93086, 3 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02720

**Gogu the Smasher** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Gogu_the_Smasher.lua)

NPC candidates 93155

**Inputs** · what realm of heroes / who cazic / who kizrak the tyrant

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("what realm of heroes") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Gogu_the_Smasher.lua#L3) \[Cazic / Kizrak the Tyrant\] · Cazic, Der, Norrath, Kizrak, Tyrant, heroes, strong, things, xactly, cause · directions |
| event\_say · 4 | e.message:findi("who cazic") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Gogu_the_Smasher.lua#L5) Cazic, Thule, Faceless, Lord, Fear, Oggok, cazic-thule, basher, befoor, nobody, others · directions |
| event\_say · 6 | e.message:findi("who kizrak the tyrant") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Gogu_the_Smasher.lua#L7) Kisrak, Tyrant, Realm, Oggok, lookin', heroes, nother, smart, smash |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02697

**High Priest I-Xar** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/%23High_Priest_I-Xar.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | depop\_with\_timer |
| event\_signal · 5 | e.signal==2 | MoveTo 2734, 2476, -49, 195, 1 |
| event\_signal · 8 | e.signal==3 | start 14 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02721

**Impaler Tzilug** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Impaler_Tzilug.lua)

NPC candidates 93149

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | player:GetFaction(NPC) \< 5 and Dull Emerald #10634 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Impaler_Tzilug.lua#L6) bidding, return, leave, done, land · request, standing • QuestReward Enchanted Emerald #10621 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 9 | player:GetFaction(NPC) \> 4 | attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02722

**Kelsi Q-Grinol** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Kelsi_Q-Grinol.lua)

NPC candidates 93118

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Kelsi_Q-Grinol.lua#L8) throwing, clutter, adding, ground, people |

## T02698

**Kurron Ni** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/%23Kurron_Ni.lua)

NPC candidates 93083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 3600000 |
| event\_timer · - | — | depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02723

**Kurron Ni** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Kurron_Ni.lua)

NPC candidates 93083

**Inputs** · Hail / seek / i am worthy / agreed / mission

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Kurron_Ni.lua#L4) Bother, interfere, delicate, stranger, mission, relieve |
| event\_say · 5 | e.message:findi("seek") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Kurron_Ni.lua#L6) completing, assisting, traveled, finding, mission · standing |
| event\_say · 7 | e.message:findi("i am worthy") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Kurron_Ni.lua#L8) Agreed, worthiness, details, however, mission, doubt · question |
| event\_say · 9 | e.message:findi("agreed") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Kurron_Ni.lua#L10) Darkforge, Armor, 900, Show, Innoruuk, acquaintance, immeasurable, completion, fulfilling, complete · request, gratitude, trade |
| event\_say · 11>12 | e.message:findi("mission") → player:GetFaction(NPC) \< 7 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Kurron_Ni.lua#L13) concern, mission, pitiful, fool, none · conflict • attack player.Name |
| event\_say · 11>15 | e.message:findi("mission") → otherwise | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Kurron_Ni.lua#L16) Innoruuk, Teir, Dal, shadowknight, volunteered, exercising, persuasion, complete · request, directions, gratitude, trade, standing, question • attack player.Name |
| event\_trade · 25 | Darkforge Breastplate #3141 + Darkforge Greaves #3145 + Darkforge Helm #3140 + platinum 900 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Kurron_Ni.lua#L26) complete, honestly, mission, perfect, didn't · gratitude · variable • Faction Truespirit #404 3 • unique\_spawn #Kurron\_Ni · 93006, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02724

**Lissa T-Born** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Lissa_T-Born.lua)

NPC candidates 93123

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Lissa_T-Born.lua#L8) throwing, clutter, adding, ground, people |

## T02725

**Modani Qu-Loni** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Modani_Qu-Loni.lua)

NPC candidates 93001

**Inputs** · hail / ready / chalice of kings / xolion rod / snow blossoms / innoruuks word / sack

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Modani_Qu-Loni.lua#L4) hidden, inside, myriad, softly, magic · directions |
| event\_say · 5 | e.message:findi("ready") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Modani_Qu-Loni.lua#L6) Scattered, Xolion, Rod, Innoruuk's, Word, Chalice, Kings, throughout, blossoms, collect, various, return · request |
| event\_say · 7 | e.message:findi("chalice of kings") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Modani_Qu-Loni.lua#L8) Chalice, Kings, Previously, discovered, recently, magical, thought, create |
| event\_say · 9 | e.message:findi("xolion rod") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Modani_Qu-Loni.lua#L10) Nothing, civilization, discovered, continent, ancient, scaled |
| event\_say · 11 | e.message:findi("snow blossoms") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Modani_Qu-Loni.lua#L12) widespread, creation, flowers, process, places |
| event\_say · 13 | e.message:findi("innoruuks word") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Modani_Qu-Loni.lua#L14) Innoruuk, underestimated, component, crafting, doctrine, material |
| event\_say · 15 | e.message:findi("sack") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Modani_Qu-Loni.lua#L16) Jeb, provide, spoken, item, show |
| event\_trade · 23 | Jeb's Seal #10604 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Modani_Qu-Loni.lua#L24) Jeb's, Serpent, components, collected, collect, combine, provide · request, question • QuestReward An Enchanters Sack #17861 + Jeb's Seal #10604 |
| event\_trade · 26 | A Sack For Modani #10635 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Modani_Qu-Loni.lua#L27) Excellent, master, second, clear, piece, staff · directions • Faction Truespirit #404 100 • QuestReward 1st Piece of Staff #10610 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02726

**Nekexin Virulence** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Nekexin_Virulence.lua)

NPC candidates 93043

**Inputs** · corruption

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "1", 1800000 |
| event\_timer · - | — | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Nekexin_Virulence.lua#L6) disintegrate, chuckles, watching, beneath, notices |
| event\_say · 10 | e.message:findi("corruption") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Nekexin_Virulence.lua#L11) Corruption, nothing, staring, grins, water, goes · question |
| event\_trade · 17 | Froglok Essence #20696 + Green Tree Bark #20686 + Pure Lakewater #20685 + Pod of Seawater #20687 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Nekexin_Virulence.lua#L18) dissolves, retrieved, floating, realizes, swirling • QuestReward Cleansed Spirit of Kunark #20699 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02727

**Siladdarae N-Riese** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Siladdarae_N-Riese.lua)

NPC candidates 93109

**Inputs** · Hail / missing scrolls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Siladdarae_N-Riese.lua#L3) \[missing scrolls\] · collecting, formidable, comforts, finished, dangers · greeting, standing · variable |
| event\_say · 4 | e.message:findi("missing scrolls") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Siladdarae_N-Riese.lua#L5) Travelers, Outlands, Theft, Thoughts, Color, Slant, Cripple, Dementia, knowledge, bringing, darkness, numerous, specific · request, directions, gratitude |
| event\_trade · 12 | count \> 0 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Siladdarae_N-Riese.lua#L14) Farewell, knowledge, business, promised, gained, scroll • QuestReward pool Spell: Boon of the Clear Mind #19386 \| Spell: Clarity II #19379 \| Spell: Recant Magic #19381 \| Spell: Wake of Tranquility #19215 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02728

**Slicia J-Singe** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Slicia_J-Singe.lua)

NPC candidates 93110

**Inputs** · Hail / magical scrolls / i have something you need

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Slicia_J-Singe.lua#L3) \[magical scrolls\] · everything, so-called, magical, scrolls, thought · question |
| event\_say · 4 | e.message:findi("magical scrolls") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Slicia_J-Singe.lua#L5) \[have something I need\] · Unless, failing, hearing, gone · question |
| event\_say · 6 | e.message:findi("i have something you need") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Slicia_J-Singe.lua#L7) Gift, Xev, Bristlebane's, Bundle, Quiver, Marr, Scars, Sigil, scrolls, leave, sight, trade, fair · standing |
| event\_trade · 14 | count \> 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Slicia_J-Singe.lua#L16) Farewell, knowledge, business, promised, gained, scroll • QuestReward pool Spell: Boon of Immolation #19368 \| Spell: Scintillation #19346 \| Spell: Vocarate: Fire #19355 \| Spell: Vocarate: Air #19357 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02729

**Soulbinder Kardin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Soulbinder_Kardin.lua)

NPC candidates 93156

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Soulbinder_Kardin.lua#L4) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 5 | e.message:findi("bind my soul") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Soulbinder_Kardin.lua#L6) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02730

**Tektite** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tektite.lua)

NPC candidates 93143

**Inputs** · tektite

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("tektite") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tektite.lua#L4) uncontrollably, grinding, creates, cloud, cough · directions, question |
| event\_trade · 10 | Carnelian #10011 + Carnelian #10011 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tektite.lua#L11) carnelian, towards, places, plains, socket • [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tektite.lua#L12) carnelian, brightly, fragment, scarlet, tektite • QuestReward Tektite #12831 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02731

**Tin Banker I** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Banker_I.lua)

NPC candidates 93128

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Banker_I.lua#L4) Insert, Metal, Key, whirrrr |
| event\_trade · 10 | A Metal Key #12849 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Banker_I.lua#L11) Whirrrr • QuestReward A Journal #18065 · XP 0 · coin 0c 0s 0g 0p |

## T02732

**Tin Merchant I** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_I.lua)

NPC candidates 93139

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_I.lua#L8) Klick, Danak, Law, 9055, Littering, Item, Shipyards, termination, chestplate, destroyed, violator, emerges · greeting |

## T02733

**Tin Merchant II** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_II.lua)

NPC candidates 93138

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_II.lua#L8) Klick, Danak, Law, 9055, Littering, Item, Shipyards, termination, chestplate, destroyed, violator, emerges · greeting |

## T02734

**Tin Merchant III** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_III.lua)

NPC candidates 93137

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_III.lua#L8) Klick, Danak, Law, 9055, Littering, Item, Shipyards, termination, chestplate, destroyed, violator, emerges · greeting |

## T02735

**Tin Merchant IV** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_IV.lua)

NPC candidates 93136

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_IV.lua#L8) Klick, Danak, Law, 9055, Littering, Item, Shipyards, termination, chestplate, destroyed, violator, emerges · greeting |

## T02736

**Tin Merchant IX** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_IX.lua)

NPC candidates 93131

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_IX.lua#L8) Klick, Danak, Law, 9055, Littering, Item, Shipyards, termination, chestplate, destroyed, violator, emerges · greeting |

## T02737

**Tin Merchant V** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_V.lua)

NPC candidates 93135

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_V.lua#L8) Klick, Danak, Law, 9055, Littering, Item, Shipyards, termination, chestplate, destroyed, violator, emerges · greeting |

## T02738

**Tin Merchant VI** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_VI.lua)

NPC candidates 93134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_VI.lua#L8) Klick, Danak, Law, 9055, Littering, Item, Shipyards, termination, chestplate, destroyed, violator, emerges · greeting |

## T02739

**Tin Merchant VII** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_VII.lua)

NPC candidates 93133

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_VII.lua#L8) Klick, Danak, Law, 9055, Littering, Item, Shipyards, termination, chestplate, destroyed, violator, emerges · greeting |

## T02740

**Tin Merchant VIII** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_VIII.lua)

NPC candidates 93132

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_VIII.lua#L8) Klick, Danak, Law, 9055, Littering, Item, Shipyards, termination, chestplate, destroyed, violator, emerges · greeting |

## T02741

**Tin Merchant X** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_X.lua)

NPC candidates 93130

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_X.lua#L8) Klick, Danak, Law, 9055, Littering, Item, Shipyards, termination, chestplate, destroyed, violator, emerges · greeting |

## T02742

**Tin Merchant XI** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_XI.lua)

NPC candidates 93129

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Tin_Merchant_XI.lua#L8) Klick, Danak, Law, 9055, Littering, Item, Shipyards, termination, chestplate, destroyed, violator, emerges · greeting |

## T02743

**Utandar Rizndown** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Utandar_Rizndown.lua)

NPC candidates 93112

**Inputs** · Hail / new powers / lacking

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Utandar_Rizndown.lua#L3) \[new powers\] · prosperous, growing, numbers, travels, welcome · greeting |
| event\_say · 4 | e.message:findi("new powers") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Utandar_Rizndown.lua#L5) \[lacking\] · collection, complete, homeland, powerful, lacking · request |
| event\_say · 6 | e.message:findi("lacking") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Utandar_Rizndown.lua#L7) Atol's, Spectral, Shackles, Tears, Druzzil, Inferno, Pillar, Frost, al'kabor, exchange, another, missing, perform · request |
| event\_trade · 14 | count \> 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Utandar_Rizndown.lua#L16) Farewell, knowledge, business, promised, gained, scroll • QuestReward pool Spell: Tears of Solusek #19329 \| Spell: Abscond #19320 \| Spell: Thunderbold #19324 \| Spell: Tishan\`s Discord #19317 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02744

**Vaean the Night** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Vaean_the_Night.lua)

NPC candidates 93113

**Inputs** · Hail / mortal bidding

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Vaean_the_Night.lua#L5) \[mortal bidding\] · Outlands, inhabitants, perished, stronger, bidding, succumb · greeting |
| event\_say · 6 | e.message:findi("mortal bidding") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Vaean_the_Night.lua#L7) Thus, Splurt, Defoliation, Covergence, Thrall, Bones, knowledge, returning, situation, addition, another · request |
| event\_trade · 14 | count \> 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Vaean_the_Night.lua#L16) Farewell, knowledge, business, promised, gained, scroll • QuestReward pool Spell: Minion of Shadows #19297 \| Spell: Sacrifice #19421 \| Spell: Scent of Terris #19408 \| Spell: Shadowbond #19409 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02745

**Vizra L-Nizlon** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Vizra_L-Nizlon.lua)

NPC candidates 93121

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Vizra_L-Nizlon.lua#L8) throwing, clutter, adding, ground, people |

## T02746

**Xlixinar Arcut** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua)

NPC candidates 93090

**Inputs** · hail / curse / redemption / armor / virtue / breastplate / helm / vambraces / pauldrons

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L3) Leave, damnation, eternal, heavily, sighs, says · standing · variable |
| event\_say · 4 | e.message:findi("curse") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L5) \[redemption\] · redemption, details, explain, written, bother · variable |
| event\_say · 6 | e.message:findi("redemption") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L7) \[ancient armor\] · Howling, Stones, Whether, redemption, brothers', providing, salvation, relieved · directions · variable |
| event\_say · 8 | e.message:findi("armor") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L9) \[virtue\] · Guard, Chosen, ancestors, reflects, strength, balance, learned · question |
| event\_say · 10 | e.message:findi("virtue") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L11) \[helm / pauldrons / vambraces / breastplate\] · Banded, perseverence, breastplate, attaining, pauldrons, sacrifice · request |
| event\_say · 12>13 | e.message:findi("breastplate") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L14) Lastly, righteousness, perseverance, shadowknight, confidence, frustrated · standing • SummonCursorItem Illegible Note: Breastplate #14789 |
| event\_say · 12>16 | e.message:findi("breastplate") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L17) dedication, discuss, matters, cause, prove |
| event\_say · 12>18 | e.message:findi("breastplate") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L19) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 21>22 | e.message:findi("helm") → player:GetFactionValue(NPC) \>= 100 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L23) Swifttails, Grand, Master, Court, Whoever, instruction, legionnaire, awarded, learned, masters · request • SummonCursorItem Illegible Note: Helm #14788 |
| event\_say · 21>25 | e.message:findi("helm") → player:GetFactionValue(NPC) \>= 0 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L26) dedication, discuss, matters, cause, prove |
| event\_say · 21>27 | e.message:findi("helm") → otherwise | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L28) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 30>31 | e.message:findi("vambraces") → player:GetFactionValue(NPC) \>= 100 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L32) Unless, Chosen, Cabilis, obligations, abilities, sacrifice, strength, mystics · request • SummonCursorItem Illegible Note: Vambraces #14790 |
| event\_say · 30>34 | e.message:findi("vambraces") → player:GetFactionValue(NPC) \>= 0 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L35) dedication, discuss, matters, cause, prove |
| event\_say · 30>36 | e.message:findi("vambraces") → otherwise | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L37) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 39>40 | e.message:findi("pauldrons") → player:GetFactionValue(NPC) \>= 100 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L41) Upon, Lord, Pain, Without, ancestors, authority, recognize, sacrifice, shoulders · request, directions • SummonCursorItem Illegible Note: Pauldron #14795 |
| event\_say · 39>43 | e.message:findi("pauldrons") → player:GetFactionValue(NPC) \>= 0 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L44) dedication, discuss, matters, cause, prove |
| event\_say · 39>45 | e.message:findi("pauldrons") → otherwise | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L46) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 53 | Glox Reference #14783 + Banded Helm #3053 | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L54) done · gratitude • QuestReward Trooper Scale Helm #4976 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 57 | Vek's Reference: Vambraces #14786 + Banded Sleeves #3060 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L58) done · gratitude • QuestReward Trooper Scale Vambraces #4979 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 61 | Grik's Reference #14816 + Banded Mail #3056 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L62) done · gratitude • QuestReward Trooper Scale Breastplate #4977 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 65 | Vek's Reference: Pauldrons #14787 + Banded Mantle #3057 | [L66 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/overthere/Xlixinar_Arcut.lua#L66) done · gratitude • QuestReward Trooper Scale Pauldron #4978 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

