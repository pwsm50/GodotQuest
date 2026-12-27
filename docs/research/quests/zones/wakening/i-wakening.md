# The Wakening Land · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a phase puma](#i07910) · [a sifaye defender](#i07911) · [a storm giant architect](#i07884) · [a storm giant foreman](#i07885) · [a tar goo](#i07886) · [a tigeraptor](#i07912) · [a tigesaurous](#i07913) · [a troll mercenary](#i07914) · [accolyte of Zek](#i07915) · [Alaurin](#i07877) · [barbarian mercenary](#i07916) · [Berzerker Dolvad](#i07888) · [Berzerker Voldak](#i07889) · [Bloodpriest Ioukond](#i07890) · [Corporal Hlash](#i07891) · [Countess Silveana](#i07892) · [Dark Disciple Master](#i07893) · [Disciple Atharm](#i07894) · [Eysa Florawhisper](#i07895) · [Geonid Procession Walker](#i07896) · [Gnome Mercenary](#i07897) · [human mercenary](#i07917) · [Korzak Stonehammer](#i07898) · [Lady Gelistial](#i07899) · [Lantaric-Dar](#i07878) · [Lieutenant Krofer](#i07879) · [Lieutenant Krofer](#i07900) · [Lord Gossimerwind](#i07880) · [Lord Prismwing](#i07881) · [mist panther](#i07918) · [Ogre Mercenary](#i07901) · [Phenocryst](#i07902) · [Phenocryst Procession Leader](#i07903) · [player](#i07919) · [Rapticor](#i07882) · [Rolandal](#i07904) · [Scout Leader Plavo](#i07905) · [Shamus Aghllsews](#i07906) · [Teir-Dal Mercenary](#i07907) · [The Fabled Rapticor](#i07883) · [Tomekeeper Bjordnessin](#i07908) · [troll mercenary](#i07887) · [Troll Mercenary](#i07909)

## I07910

**a phase puma** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/a_phase_puma.lua)

NPC candidates 990540

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "leave", 300000 |
| event\_spawn · - | — | attack player.Name |
| event\_timer · - | — | stop\_timer "leave" |
| event\_timer · - | — | depop |

## I07911

**a sifaye defender** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/a_sifaye_defender.lua)

NPC candidates 119174

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "leave", 300000 |
| event\_timer · - | — | stop\_timer "leave" |
| event\_timer · - | — | depop |

## I07884

**a storm giant architect** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523a_storm_giant_architect.lua)

NPC candidates 119138

**Inputs** · hail / make myself useful

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523a_storm_giant_architect.lua#L10) Hmmm, planning, possible, yourself, didn't, latter · standing, question |
| event\_say · 11 | e.message:findi("make myself useful") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523a_storm_giant_architect.lua#L12) Kromzek, Kael, expansion, worthless, creature, resource, yourself · request, directions |
| event\_trade · 17 | Block of Living Granite #24872 + Block of Living Granite #24872 + Block of Living Granite #24872 + Block of Living Granite #24872 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523a_storm_giant_architect.lua#L18) Don't, proved, value, head, work · request, directions • AddEXP 25000 • SummonItem Gigantic Kromzek Pick #24877 • Faction Kromzek #448 10 • Faction Kromrif #419 10 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07885

**a storm giant foreman** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523a_storm_giant_foreman.lua)

NPC candidates 119159

**Inputs** · hail / task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523a_storm_giant_foreman.lua#L11) Kael, Drakkel, creature, laborers, yourself, scrawny, finest |
| event\_say · 12 | e.message:findi("task") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523a_storm_giant_foreman.lua#L13) Tunarean, Court, Lord, Gossimerwind, Prismwing, certainly, nuisance, become, deaths, dragon · request |
| event\_trade · 18 | Gossamer Wing #24870 + Prismatic Wing #24871 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523a_storm_giant_foreman.lua#L19) You've, Maybe, Kael, expansion, foolish, impeded, court, learn • SummonItem Holgresh Mojo Stick #24887 • AddEXP 25000 • Faction Kromzek #448 10 • Faction Kromrif #419 10 • Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07886

**a tar goo** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/119017.lua)

NPC candidates 119017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_tar\_goo · 119122, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 a\_tar\_goo · 119122, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07912

**a tigeraptor** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/a_tigeraptor.lua)

NPC candidates 119028, 119035, 119034, 119001, 119000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/a_tigeraptor.lua#L7) pounces, deadly, flurry, claws, teeth · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07913

**a tigesaurous** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/a_tigesaurous.lua)

NPC candidates 119105, 119032, 119033, 119002, 119036

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/a_tigesaurous.lua#L7) pounces, deadly, flurry, claws, teeth · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07914

**a troll mercenary** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/a_troll_mercenary.lua)

NPC candidates 119054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/a_troll_mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Claws of Veeshan #430 -30 • Faction Kromrif #419 3 • Faction Kromzek #448 8 • AddMoneyToPP 5, 5, 2, 1, true • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07915

**accolyte of Zek** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/accolyte_of_Zek.lua)

NPC candidates 119158

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "velium\_focus\_approach", 1000 |
| event\_spawn · - | — | set\_timer "velium\_focus\_expire", 3600000 |
| event\_timer · 13 | e.timer == "velium\_focus\_approach" | stop\_timer e.timer • MoveTo 170, -1700, 15.260165, 374, true |
| event\_timer · 16>18 | e.timer == "velium\_focus\_expire" → NPC:IsCombatReserved() | set\_timer e.timer, 5000 |
| event\_timer · 16 | e.timer == "velium\_focus\_expire" | stop\_timer "velium\_focus\_expire" • Depop |

## I07877

**Alaurin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Alaurin.lua)

NPC candidates 119175

**Inputs** · hail \| Enchanter / crystal / deal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") and player:Class()=="Enchanter" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Alaurin.lua#L7) disturbed, coercer · greeting, question |
| event\_say · 8 | e.message:findi("crystal") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Alaurin.lua#L9) Actually, beautiful, occasion, believe, crystal, however · question |
| event\_say · 10 | e.message:findi("deal") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Alaurin.lua#L11) Taelosia, stoneservant, interesting, continent, infested, invaders · request, directions |
| event\_trade · 17 | ? #54239 and player:HasItem(52952) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(119184) | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Alaurin.lua#L18) Destroy, interesting, fragment, coveted, shining, beauty · request, hunt • AddEXP 10000 • spawn2 #a\_luminescent\_geonid · 119184, 0, 0, -16, -2730, -4, 48 |
| event\_trade · 22 | ? #52949 and player:HasItem(52952) | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Alaurin.lua#L23) beautiful, fragment, sparkles, close, leave · standing • AddEXP 10000 • SummonItem ? #52955 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07916

**barbarian mercenary** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/barbarian_mercenary.lua)

NPC candidates 119022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/barbarian_mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Claws of Veeshan #430 -30 • Faction Kromrif #419 3 • Faction Kromzek #448 8 • Faction King Tormax #429 1 • AddMoneyToPP 5, 5, 2, 1, true • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07888

**Berzerker Dolvad** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Berzerker_Dolvad.lua)

NPC candidates 119166

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "regiment\_leave", 1500000 |
| event\_spawn · - | — | set\_timer "onset2", 55000 |
| event\_timer · 13 | e.timer == "regiment\_leave" | stop\_timer "regiment\_leave" • depop |
| event\_timer · - | — | MoveTo -4310, -741, -183, -2, true |
| event\_timer · - | — | stop\_timer "onset2" |
| event\_signal · 23 | e.signal == 1 | start 25 |

## I07889

**Berzerker Voldak** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Berzerker_Voldak.lua)

NPC candidates 119167

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "regiment\_leave", 1500000 |
| event\_spawn · - | — | set\_timer "onset1", 58000 |
| event\_timer · 13 | e.timer == "regiment\_leave" | stop\_timer "regiment\_leave" • depop |
| event\_timer · - | — | MoveTo -4311, -720, -183, -2, true |
| event\_timer · - | — | stop\_timer "onset1" |
| event\_signal · 23 | e.signal == 1 | start 24 • signal Corporal\_Hlash · 119168, 1, 300 |
| event\_signal · 26 | e.signal == 2 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Berzerker_Voldak.lua#L27) Woah, ambushed, we're • signal Corporal\_Hlash · 119168, 2, 300 |

## I07890

**Bloodpriest Ioukond** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Bloodpriest_Ioukond.lua)

NPC candidates 119164

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "velium\_focus\_approach", 1000 |
| event\_spawn · - | — | set\_timer "velium\_focus\_expire", 3600000 |
| event\_timer · 14 | e.timer == "velium\_focus\_approach" | stop\_timer e.timer • MoveTo 170, -1700, 15.260165, 374, true |
| event\_timer · 17>19 | e.timer == "velium\_focus\_expire" or e.timer == "velium\_focus\_cave\_wait" → NPC:IsCombatReserved() | set\_timer e.timer, 5000 |
| event\_timer · 17 | e.timer == "velium\_focus\_expire" or e.timer == "velium\_focus\_cave\_wait" | stop\_timer "velium\_focus\_expire" • stop\_timer "velium\_focus\_cave\_wait" • Depop |
| event\_waypoint\_arrive · - | — | set\_timer "velium\_focus\_cave\_wait", 60000 |

## I07891

**Corporal Hlash** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Corporal_Hlash.lua)

NPC candidates 119168

**Inputs** · hail / troop attack

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| begin\_march · - | — | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Corporal_Hlash.lua#L14) Onward, Zek, eyes |
| begin\_march · - | — | signal Berzerker\_Voldak · 119167, 1, 300 |
| begin\_march · - | — | signal Berzerker\_Dolvad · 119166, 1, 300 |
| begin\_march · - | — | signal Disciple\_Atharm · 119169, 1, 300 |
| event\_spawn · - | — | set\_timer "regiment\_leave", 1500000 |
| event\_spawn · - | — | set\_timer "onset", 60000 |
| event\_spawn · - | — | set\_timer "readygo", 150000 |
| event\_timer · 25 | e.timer == "regiment\_leave" | stop\_timer "regiment\_leave" • depop |
| event\_timer · 30 | e.timer == "onset" | MoveTo -4341, -748, -183, -2, true • stop\_timer "onset" |
| event\_timer · 33 | e.timer == "readygo" | stop\_timer "readygo" • begin\_march begin\_march e |
| event\_waypoint\_arrive · 40 | e.wp == -2 | begin\_march begin\_march e |
| event\_waypoint\_arrive · 43 | e.wp == 5 and stage.route\_started and not stage.staged | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Corporal_Hlash.lua#L45) Hold, squad • signal Lieutenant\_Krofer · 119050, 0, 300 |
| event\_say · 50 | e.message:findi("hail") and stage.staged and not stage.attack | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Corporal_Hlash.lua#L51) \[troop attack\] · formation, attack, order, ready, squad · request, conflict |
| event\_say · 52 | e.message:findi("troop attack") and stage.staged and not stage.attack | [L54 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Corporal_Hlash.lua#L54) Destroy · hunt • [L55 message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Corporal_Hlash.lua#L55) Suddenly, Sifaye, Kromzek, Lieutenant, understand, existence, obviously, divinity, withdraw • signal Berzerker\_Voldak · 119167, 2, 300 |
| event\_signal · 60 | e.signal == 1 and stage.marching and not stage.route\_started | start 23 |
| event\_signal · 63 | e.signal == 2 and stage.attack and not stage.ambushed | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Corporal_Hlash.lua#L65) Grraaaggh, Die, ambush · conflict • spawn2 a\_sifaye\_defender · 119174, 0, 0, -146, 1703, -192, 374 • spawn2 a\_sifaye\_defender · 119174, 0, 0, -149, 1731, -192, 374 • spawn2 a\_sifaye\_defender · 119174, 0, 0, -162, 1738, -192, 374 • spawn2 a\_sifaye\_defender · 119174, 0, 0, -172, 1758, -192, 364 • spawn2 a\_phase\_puma · 990540, 0, 0, -223, 1759, -190, 374 • spawn2 a\_phase\_puma · 990540, 0, 0, -266, 1761, -190, 364 |

## I07892

**Countess Silveana** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Countess_Silveana.lua)

NPC candidates 119091

**Inputs** · hail / court / giants

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Countess_Silveana.lua#L10) curtsies, politely • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Countess_Silveana.lua#L11) Countess, Silveana, Tunarean, Court, welcome, home · greeting |
| event\_say · 12 | e.message:findi("court") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Countess_Silveana.lua#L13) Tunarean, Court, Tunare's, Sifaye, creatures, consists, invading, wakening, blessed · directions |
| event\_say · 14 | e.message:findi("giants") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Countess_Silveana.lua#L15) Sifaye, eliminate, squashes, carries, further, largest |
| event\_trade · 20 | Kromzek Surveyor Scope #30221 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Countess_Silveana.lua#L21) boisterously, claps • [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Countess_Silveana.lua#L22) Sifaye, squashings, monster's, murderous, putting, people • SummonItem Crest of the Sifaye #24866 • Faction Tunarean Court #449 30 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07893

**Dark Disciple Master** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Dark_Disciple_Master.lua)

NPC candidates 119176

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Dark_Disciple_Master.lua#L6) Fool, Plavo, jeopardized, recognition, everything, fingers, glances · trade, conflict, question |
| event\_spawn · - | — | set\_next\_hp\_event addspawn |
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_hp · 13 | e.hp\_event == addspawn | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Dark_Disciple_Master.lua#L14) Flee, actually, expect, lives, spare · question • spawn2 Plavo\`s Remains · 119177, 0, 0, NPC.X + math.random(-15,15), NPC.Y + math.random(-15,15), NPC.Z, NPC.Heading • set\_next\_hp\_event 30 |
| event\_hp · 17 | e.hp\_event == 30 | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Dark_Disciple_Master.lua#L18) animating, soldiers, chants, fallen, ground • spawn2 Minion of the Master · 119178, 0, 0, NPC.X + math.random(-15,15), NPC.Y + math.random(-15,15), NPC.Z, NPC.Heading • spawn2 Minion of the Master · 119178, 0, 0, NPC.X + math.random(-15,15), NPC.Y + math.random(-15,15), NPC.Z, NPC.Heading • spawn2 Minion of the Master · 119178, 0, 0, NPC.X + math.random(-15,15), NPC.Y + math.random(-15,15), NPC.Z, NPC.Heading • set\_next\_hp\_event 20 |
| event\_hp · 23 | e.hp\_event == 20 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Dark_Disciple_Master.lua#L27) underestimated, fall • spawn2 Minion of the Master · 119178, 0, 0, NPC.X + math.random(-15,15), NPC.Y + math.random(-15,15), NPC.Z, NPC.Heading • spawn2 Minion of the Master · 119178, 0, 0, NPC.X + math.random(-15,15), NPC.Y + math.random(-15,15), NPC.Z, NPC.Heading • spawn2 Minion of the Master · 119178, 0, 0, NPC.X + math.random(-15,15), NPC.Y + math.random(-15,15), NPC.Z, NPC.Heading • CastSpell 1248, NPC.ID • set\_next\_hp\_event 19 |
| event\_hp · 30 | e.hp\_event == 19 | CastSpell 4746, NPC.ID |
| event\_death\_complete · - | — | [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Dark_Disciple_Master.lua#L36) screams, fall, pain |
| event\_death\_complete · - | — | spawn2 a\_gilded\_chest · 119179, 0, 0, xloc, yloc, zloc, heading |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop\_all 119178 |
| event\_timer · - | — | depop\_all 119177 |
| event\_timer · - | — | depop |

## I07894

**Disciple Atharm** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Disciple_Atharm.lua)

NPC candidates 119169

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "regiment\_leave", 1500000 |
| event\_spawn · - | — | set\_timer "onset3", 90000 |
| event\_timer · 13 | e.timer == "regiment\_leave" | stop\_timer "regiment\_leave" • depop |
| event\_timer · - | — | MoveTo -4357, -715, -183, -2, true |
| event\_timer · - | — | stop\_timer "onset3" |
| event\_signal · 23 | e.signal == 1 | start 26 |

## I07895

**Eysa Florawhisper** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Eysa_Florawhisper.lua)

NPC candidates 119081

**Inputs** · hail / friend of the court / gather

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Eysa_Florawhisper.lua#L11) Countess, Eysa, Florawhisper, Tunarean, Court, pleasure, friend, meet · question |
| event\_say · 12 | e.message:findi("friend of the court") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Eysa_Florawhisper.lua#L13) creature, preserve, returned, wakening, foreign · request, question |
| event\_say · 14 | e.message:findi("gather") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Eysa_Florawhisper.lua#L15) vineclinger, heartfruit, flarefire, following, cherries · directions • SummonItem Empty Seed Collection Bag #17864 |
| event\_trade · 21 | Note to Tunare's Court #29067 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Eysa_Florawhisper.lua#L22) Zek, Otherwise, acceptance, children, grateful, survival, together · request, gratitude • SummonItem Eysa's Token #29623 • Faction Tunarean Court #449 10 • AddEXP 5000 |
| event\_trade · 26 | Bag of Seeds #24863 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Eysa_Florawhisper.lua#L27) Ohhhh, You're, Tunarean, Court, botanical, recognize, brethren, sweetest, friend · variable • Faction Tunarean Court #449 20 • AddEXP 5000 • SummonItem Crest of the Wood Nymphs #24864 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07896

**Geonid Procession Walker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Geonid_Procession_Walker.lua)

NPC candidates 2002211

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "procession\_depart", NPC.X \> -450 and 10000 or 15000 |
| event\_spawn · - | — | set\_timer "procession\_timeout", 600000 |
| event\_timer · 10 | e.timer == "procession\_depart" | stop\_timer e.timer • MoveTo 170, -1700, 15.260165, 374, true |
| event\_timer · 15 | e.timer == "procession\_timeout" | stop\_timer e.timer • Depop |
| event\_waypoint\_arrive · - | — | Depop |

## I07897

**Gnome Mercenary** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Gnome_Mercenary.lua)

NPC candidates 119114, 119140, 119139

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Gnome_Mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Claws of Veeshan #430 -30 • Faction Kromrif #419 3 • Faction Kromzek #448 8 • Faction King Tormax #429 1 • AddMoneyToPP 5, 5, 2, 1, true • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07917

**human mercenary** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/human_mercenary.lua)

NPC candidates 119038, 119157, 119004, 119056, 119136

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/human_mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Claws of Veeshan #430 -30 • Faction Kromrif #419 3 • Faction Kromzek #448 8 • Faction King Tormax #429 1 • AddMoneyToPP 5, 5, 2, 1, true • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07898

**Korzak Stonehammer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Korzak_Stonehammer.lua)

NPC candidates 119149, 119127, 119145, 119053

**Inputs** · missing helmet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("missing helmet") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Korzak_Stonehammer.lua#L10) Recently, Having, reported, helmets, workers, wreched, across · request, gratitude |
| event\_trade · 15 | Giant Sack of Supplies #25266 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Korzak_Stonehammer.lua#L16) Kael, Payment, Wenglawks, Don't, supplies, already, helmets, missing, ordered · request, question • Faction Kromzek #448 10 • Faction Kromrif #419 10 • Faction Coldain #406 -30 • Faction Claws of Veeshan #430 -30 • AddEXP 250 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07899

**Lady Gelistial** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lady_Gelistial.lua)

NPC candidates 119084

**Inputs** · hail / friend / Prince Thirneg / lithiniath

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lady_Gelistial.lua#L8) \[friend\] · Lady, Gelistial, Tunare, Tunarean, Unicorns, Court, baroness, whispers, carried, passing, towards · question · variable |
| event\_say · 10 | e.message:findi("friend") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lady_Gelistial.lua#L11) \[Prince Thirneg\] · Lithiniath, Prince, Thirneg, fascination, bloodline, delusions, inspired, pressing · directions |
| event\_say · 13 | e.message:findi("Prince Thirneg") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lady_Gelistial.lua#L14) Prince, Thirneg, Tunarean, Court, Plane, Growth, constant, contact, herself, resides, mother |
| event\_say · 16 | e.message:findi("lithiniath") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lady_Gelistial.lua#L17) Lithiniath, Unicorn, Fizzlethorpe, Bristlebane, delusions, mischief, stumbled, unicorns, blacker |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07878

**Lantaric-Dar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua)

NPC candidates 119165

**Inputs** · hail / Baldric Slezaf / children of Zek / spy / proof / continue to aid \| bardPQ \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8>10>11 | player:Class() == "Bard" → e.message:findi("hail") → qglobals\["bard15"\] == "1" | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L12) Journey, Veeshan, mercenaries, necropolis, protect, stop · directions · variable |
| event\_say · 8>10>13 | player:Class() == "Bard" → e.message:findi("hail") → qglobals\["bard15"\] == "2" | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L14) Journey, Hsagra's, necropolis, spirit, hurry, rest · directions |
| event\_say · 8>10>15 | player:Class() == "Bard" → e.message:findi("hail") → qglobals\["bard15"\] == "3" | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L16) Vesthon, necropolis, return, late, stop · request · variable |
| event\_say · 8>10>17 | player:Class() == "Bard" → e.message:findi("hail") → qglobals\["bard15"\] ~= nil and qglobals\["bard15"\] \>= "4" | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L18) Hsagra, Veeshan, destruction, efforts, saving, spirit, guide · gratitude |
| event\_say · 8>10>19 | player:Class() == "Bard" → e.message:findi("hail") → player:HasItem(20542) | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L20) Baldric, inquisitive, surprised, approach, familiar, glint · question · variable |
| event\_say · 8>10>21 | player:Class() == "Bard" → e.message:findi("hail") → otherwise | [L23 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L23) \[children of Zek\] · Small, Zek, indifference, considering, significant, palatable, children · hunt, standing · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L23) Zek, children |
| event\_say · 8>25>26 | player:Class() == "Bard" → e.message:findi("Baldric Slezaf") → player:HasItem(20542) | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L27) Baldric's, Name, Baldric, exceptional, bequeath, mistaken, yourself, brought · variable • [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L28) King, Tormax, Journey, mercenaries, necropolis, possession, described, anything · request, directions |
| event\_say · 8>25>26>29 | player:Class() == "Bard" → e.message:findi("Baldric Slezaf") → player:HasItem(20542) → qglobals\["bard15"\] == nil | set\_global "bard15", "1", 5, "F" |
| event\_say · 8>33 | player:Class() == "Bard" → e.message:findi("children of Zek") | [L34 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L34) \[spy\] · Zek, Tormax, impossible, children, question, weakness, angered · directions · variable • [L34 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L34) See source |
| event\_say · 8>35 | player:Class() == "Bard" → e.message:findi("spy") | [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L36) completely, emanating, presence, slightly, thoughts · directions, standing • [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L37) \[proof\] · yourself, lightly, provide, mortal, given · standing · variable • [L37 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L37) proof |
| event\_say · 8>38 | player:Class() == "Bard" → e.message:findi("proof") | [L39 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L39) Lantaric, Dar's, Tormax, draconic, features, smallest, crosses, flicker · request, hunt, directions |
| event\_say · 8>40 | player:Class() == "Bard" → e.message:findi("continue to aid") and qglobals\["bardPQ"\] == "1" | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L41) Excellent, Zek, While, Kael, Drakkel, information, certainly, strangely, children, couriers · variable |
| event\_trade · 49 | qglobals\["bard15"\] == "1" and ? #77608 | [L51 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L51) Hsagra, Yelinak, Veeshan, Tormax, Necropolis, Hsagra's, mercenaries, manipulate, certainly, recovered, deceased · request · variable • [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L52) Hsagra, Hurry, Kromzek, Mercenaries, complete, broken, marked, relics, spirit · request, directions · variable • set\_global "bard15", "2", 5, "F" • QuestReward ? #77608 · XP 1 · coin 0c 0s 0g 0p |
| event\_trade · 54 | qglobals\["bard15"\] == "2" and ? #77612 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L56) Kromzek's, Hsagra, Hsagra's, Tormax, abomination, encountered, necromancer, connection, sufficient • [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L57) Vesthon, Necropolis, Hsagra, Gather, Hurry, assistance, certainly, skyshrine, capture, haven't · request · variable • set\_global "bard15", "3", 5, "F" • QuestReward none · XP 1 · coin 0c 0s 0g 0p |
| event\_trade · 59 | qglobals\["bard15"\] == "3" and ? #77613 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L61) Vesthon, considerable, destroyed, potential, artifact, allowed · hunt · variable • set\_global "bard15", "4", 5, "F" • QuestReward ? #77613 · XP 1 · coin 0c 0s 0g 0p |
| event\_trade · 64 | ? #77600 + ? #77600 + ? #77600 | [L66 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L66) surprised, continue, impress, portion, almost · standing · variable • [L67 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L67) \[continue to aid\] · Lantaric, Dar, continue, dripping, forehead, increase, mystical · variable • [L67 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L67) continue • set\_global "bardPQ", "1", 5, "F" |
| event\_trade · 68 | qglobals\["bardPQ"\] == "1" and ? #77601 | [L70 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L70) Kromzek, Tormax's, mercenaries, conscripts, recruiting, creatures, equipment · directions, gratitude · variable • set\_global "bardPQ", "2", 5, "F" • spawn2 Cristoc\_Bonethug · 119182, 0, 0, 480, -2445, -6, 188 • spawn2 a\_Bonethug\_mercenary · 119183, 0, 0, 491, -2461, -6, 450 • spawn2 a\_Bonethug\_mercenary · 119183, 0, 0, 473, -2481, -6, 13 • spawn2 a\_Bonethug\_mercenary · 119183, 0, 0, 451, -2459, -6, 91 • spawn2 a\_Bonethug\_mercenary · 119183, 0, 0, 416, -2469, -6, 100 • spawn2 a\_Bonethug\_mercenary · 119183, 0, 0, 422, -2493, -6, 98 |
| event\_trade · 77 | qglobals\["bardPQ"\] == "2" and ? #77602 | [L79 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L79) Rarely, Baldric, expectations, encountered, exceeded, digress, talents · request, standing · variable • [L80 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L80) comfortable, methodical, movements, familiar, forehead • [L81 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L81) Travel, Iceclad, Ocean, Kael, Drakkel, Vas, Thorel, investigate, mercenaries, emissaries, protection, discovery · directions · variable • set\_global "bardPQ", "3", 5, "F" |
| event\_trade · 82 | qglobals\["bardPQ"\] == "4" and ? #77604 + ? #77605 + ? #77606 + ? #77607 | [L84 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L84) Necropolis, strengthening, necromancers, enchantment, necromancy, ancestors · directions · variable • [L85 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lantaric-Dar.lua#L85) confidence, confident, familiar, feeling, motions • set\_global "bard15", "1", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07879

**Lieutenant Krofer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lieutenant_Krofer.lua)

NPC candidates 119050

**Inputs** · mission report \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "leave", 1500000 |
| event\_say · 11 | e.message:findi("mission report") and (e.qglobals or {}).regiment\_report\_due == "1" and not player:HasItem(1708) | SummonItem Mission Report #1708 |
| event\_trade · 16 | (e.qglobals or {}).regiment\_report\_due == "1" and Mission Report #1708 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lieutenant_Krofer.lua#L18) Failure, Incompetence, Drioc, anihilated, mercenary, worthless, happen, report · request • delete\_global "regiment\_report\_due" • AddEXP 1000 • SummonItem Report of Failure #1709 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer "leave" |
| event\_timer · - | — | depop |

## I07900

**Lieutenant Krofer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lieutenant_Krofer.lua)

NPC candidates 119050

**Inputs** · hail / next assignment / mission report \| 1 / prepared

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| faction\_reward · - | — | Faction Kromzek #448 10 • Faction Kromrif #419 10 |
| faction\_reward · - | — | Faction King Tormax #429 10 • Faction Claws of Veeshan #430 -30 |
| event\_say · 18 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lieutenant_Krofer.lua#L18) Unless, reinforcements, intestines, mercenary, decorate, presence |
| event\_say · 19 | e.message:findi("next assignment") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lieutenant_Krofer.lua#L19) successful, messenger, revealed, attacks, decided · request, directions |
| event\_say · 20>21 | e.message:findi("mission report") and (e.qglobals or {}).regiment\_report\_due == "1" → not player:HasItem(1708) | SummonItem Mission Report #1708 |
| event\_say · 20 | e.message:findi("mission report") and (e.qglobals or {}).regiment\_report\_due == "1" | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lieutenant_Krofer.lua#L22) mission, observe, report, return, squad · request |
| event\_say · 23 | e.message:findi("prepared") and not (e.qglobals or {}).regiment\_report\_due | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lieutenant_Krofer.lua#L24) Sifaye, Kael, Drakkel, Drioc, assistance, coordinate, assembled, northeast, decided · request, conflict |
| event\_say · 23>25 | e.message:findi("prepared") and not (e.qglobals or {}).regiment\_report\_due → not player:HasItem(1706) and not player:HasItem(1707) | SummonItem Krofer's Requisition #1706 |
| event\_trade · 30 | Mercenary Assignment #1702 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lieutenant_Krofer.lua#L31) Drioc, assignment, mercenary, annoying, forest's, panthers · request, question · variable • AddEXP 1000 • set\_global "krofer\_assignment", "1", 0, "F" |
| event\_trade · 34 | qglobals.krofer\_assignment and Panther Meat #22851 + Panther Meat #22851 + Raptor Meat #22852 + Tar goo strands #1703 | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lieutenant_Krofer.lua#L35) Speak, assignment, payment, suppose, fodder, ready · directions • faction\_reward faction\_reward e • AddEXP 1000 • GiveCash 1, 0, 2, 10 • delete\_global "krofer\_assignment" • set\_global "tunarean\_regiment", "1", 0, "F" |
| event\_trade · 40 | Sifaye messenger's report #1704 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lieutenant_Krofer.lua#L41) Excellent, Rest, undergrowth, accomplish, dangerous, actually, prepared · gratitude, conflict · variable • faction\_reward faction\_reward e • AddEXP 1000 • GiveCash 0, 5, 4, 11 • SummonItem Velium Studded Cloak #1705 |
| event\_trade · 45 | qglobals.regiment\_report\_due == "1" and Mission Report #1708 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lieutenant_Krofer.lua#L46) Report, Failure, Drioc, Kael, answer, squad · request • delete\_global "regiment\_report\_due" • AddEXP 1000 • SummonItem Report of Failure #1709 |
| event\_trade · 49 | not qglobals.regiment\_report\_due and Signed Requisition #1707 | [L50 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lieutenant_Krofer.lua#L50) Sifaye, destroyed, formation, satisfied, corporal, observe · request, conflict • [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Lieutenant_Krofer.lua#L53) Hlash, Otherwise, assault, mission, follow, report, return · request • set\_global "regiment\_report\_due", "1", 5, "F" • AddEXP 1000 • SummonItem Mission Report #1708 • unique\_spawn Corporal\_Hlash · 119168, 0, 0, -4975, -699, -182, 126 • unique\_spawn Berzerker\_Dolvad · 119166, 0, 0, -4954, -697, -182, 126 • unique\_spawn Berzerker\_Voldak · 119167, 0, 0, -4954, -671, -182, 126 • unique\_spawn Disciple\_Atharm · 119169, 0, 0, -4976, -672, -182, 126 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | unique\_spawn #Lieutenant\_Krofer · 119173, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_signal · - | — | depop\_with\_timer |

## I07880

**Lord Gossimerwind** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lord_Gossimerwind.lua)

NPC candidates 119155

**Inputs** · hail / assist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lord_Gossimerwind.lua#L10) Tunarean, Faerie, Dragons, strangely, draconic, musical, azzizt, blinks · question |
| event\_say · 11 | e.message:findi("assist") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lord_Gossimerwind.lua#L12) Kromzek, Foreman, continuing, deztroy, azzizt, proof, helm · request |
| event\_trade · 17 | Kromzek Foreman Helm #24873 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lord_Gossimerwind.lua#L18) Yeez, reezpect, dragons, peoplez, faerie, crezt • SummonItem Crest of the Faerie Dragons #24868 • Faction Tunarean Court #449 30 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07881

**Lord Prismwing** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lord_Prismwing.lua)

NPC candidates 119156

**Inputs** · hail / friend

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lord_Prismwing.lua#L10) Although, Count, Tunarean, Drixies, Court, shimmering, understand, flutters, meaning, pitched · greeting, question · variable |
| event\_say · 11 | e.message:findi("friend") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lord_Prismwing.lua#L12) Othmir, Cobalt, Scar, direction, returned, attempt, deliver, heralds · request, directions |
| event\_trade · 17 | Drixie Remains #24876 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Lord_Prismwing.lua#L18) Tunares, returned, court, body, laid, land • SummonItem Crest of the Drixie #24867 • Faction Tunarean Court #449 30 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07918

**mist panther** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/mist_panther.lua)

NPC candidates 119066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Fresh Chunk of Wooly Rhino #30066 + Fresh Chunk of Wooly Rhino #30066 + Fresh Chunk of Wooly Rhino #30066 + Fresh Chunk of Wooly Rhino #30066 | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/mist_panther.lua#L8) snatches, feasts, notice, object, jumps · standing • SummonItem Golden Broken Key #30057 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07901

**Ogre Mercenary** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Ogre_Mercenary.lua)

NPC candidates 119042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Ogre_Mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Claws of Veeshan #430 -30 • Faction Kromrif #419 3 • Faction Kromzek #448 8 • Faction King Tormax #429 1 • AddMoneyToPP 5, 5, 2, 1, true • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07902

**Phenocryst** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Phenocryst.lua)

NPC candidates 119024

**Inputs** · hail / help you / find what / gather these stones for you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 15 | e.message:findi("hail") | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Phenocryst.lua#L15) communication, attempting, understand, soundless, language |
| event\_say · 16 | e.message:findi("help you") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Phenocryst.lua#L16) empathically, experiences, asscention, harbringer, language · request, directions |
| event\_say · 17 | e.message:findi("find what") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Phenocryst.lua#L17) constructed, harbinger, ourselves, thoughts, whispers · request, standing |
| event\_say · 18 | e.message:findi("gather these stones for you") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Phenocryst.lua#L19) Harbinger, 3, Beryl, Stibnite, Iron, Focus, Menhir, relatively, construct, crystals, minerals, prophecy · request, gratitude • Faction Geonid Collective #458 10 • SummonItem Elbaite Focus #1694 |
| event\_trade · 25 | Velium Focus #1692 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Phenocryst.lua#L26) fullfillment, asscention, harbringer, wonderful, prophecy • SummonItem Velium Focus #1693 • Faction Geonid Collective #458 15 |
| event\_trade · 29 | Velium Focus #1701 | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Phenocryst.lua#L30) disappointment, themselves, direction, ourselves, questions · directions • Faction Geonid Collective #458 15 |
| event\_trade · 32 | not (e.qglobals or {}).velium\_focus\_approach and Elbaite Focus #1694 + Reddish Crystal #1695 + Heavy Metallic Crystal #1697 + Bent Metallic Crystal #1696 | [L34 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Phenocryst.lua#L34) knowledge, questions, wonderful, happened, memories • [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Phenocryst.lua#L35) Harbinger, Focus, Menhir, Ones, 3, distruction, asscention, friendship, construct, familiar · request • Faction Geonid Collective #458 15 • SummonItem Azurite Focus #1698 • set\_global "velium\_focus\_approach", "active", 5, "H2" • set\_timer "velium\_focus\_acolytes", 187000 • set\_timer "velium\_focus\_priest", 247000 |
| event\_trade · 42 | Azurite Focus #1698 + Holy Symbol of Zek #1699 + Holy Symbol of Zek #1699 + Holy Symbol of Zek #1699 | [L43 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Phenocryst.lua#L43) Because, Menhir, overwhelms, construct, sentience, thoughts, feeling • [L51 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Phenocryst.lua#L51) Phenocryst, Menhir, resonate, geonids, gather, stones, begin · request • Faction Geonid Collective #458 10 • SummonItem Phenocryst's Focus #1700 • stop\_timer "velium\_focus\_acolytes" • stop\_timer "velium\_focus\_priest" • delete\_global "velium\_focus\_approach" • spawn2 Phenocryst\_Procession\_Leader · 2002210, 0, 0, -385, -3255, -9.620278, 79 • spawn2 Geonid\_Procession\_Walker · 2002211, 0, 0, -424, -3190, -9.600006, 76 • spawn2 Geonid\_Procession\_Walker · 2002211, 0, 0, -515, -3148, -9.600006, 19 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | stop\_timer e.timer |
| event\_timer · 62 | e.timer == "velium\_focus\_acolytes" | spawn2 accolyte\_of\_Zek · 119158, 0, 0, 408.10, -690.21, -201.55, 374 • spawn2 accolyte\_of\_Zek · 119158, 0, 0, -564.04, -985.80, -191.31, 374 |
| event\_timer · 65 | otherwise | spawn2 Bloodpriest\_Ioukond · 119164, 0, 0, 303.02, 254.44, -201.54, 374 |

## I07903

**Phenocryst Procession Leader** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Phenocryst_Procession_Leader.lua)

NPC candidates 2002210

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "procession\_depart", 5000 |
| event\_spawn · - | — | set\_timer "procession\_timeout", 600000 |
| event\_timer · 9 | e.timer == "procession\_depart" | stop\_timer e.timer • MoveTo 170, -1700, 15.260165, 374, true |
| event\_timer · 14 | e.timer == "procession\_timeout" | stop\_timer e.timer • Depop |
| event\_waypoint\_arrive · - | — | Depop |

## I07919

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 3>5 | NPC.Class == Class.CLERIC and e.item.ID == 9954 → qglobals\["cleric\_epic"\] ~= nil and qglobals\["cleric\_epic"\] \>= "5" and qglobals\["cleric\_epic\_wakeningchest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "cleric\_epic\_wakeningchest", "1", 5, "F" |

## I07882

**Rapticor** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Rapticor.lua)

NPC candidates 119116

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523Rapticor.lua#L7) pounces, deadly, flurry, claws, teeth · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07904

**Rolandal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Rolandal.lua)

NPC candidates 119104

**Inputs** · hail / rare treasures

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Rolandal.lua#L11) treasures, continue, require, studies, rare |
| event\_say · 12 | e.message:findi("rare treasures") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Rolandal.lua#L13) 3, Kromzek, Gkrean, Cursed, Necropolis, Head, Staff, Sergeant, Present, dedication, musterious, teachings, continue, identify · request, directions |
| event\_trade · 18 | Teachings of Gkrean #1864 + Head of Staff Sergeant Drioc #1865 + Chipped Fang #1863 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Rolandal.lua#L19) Faliana, Ralgyn, Lord, Yelinak, However, Glanitar, assistance, dedication, identified, noteworthy, respected · request, gratitude • SummonItem Glanitar's Imbued Talisman #1866 • Faction Yelinak #436 12 • Faction Claws of Veeshan #430 50 • Faction Kromzek #448 -24 • AddEXP 100000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07905

**Scout Leader Plavo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Scout_Leader_Plavo.lua)

NPC candidates 57156

**Inputs** · aid \| cleric\_epic \| 5

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | qglobals\["cleric\_epic"\] ~= nil and qglobals\["cleric\_epic"\] \>= "5" and e.message:findi("aid") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Scout_Leader_Plavo.lua#L6) Learning, Currently, Shissar, Akhevan, information, assistance, attempting, creatures, arriving · directions, greeting |
| event\_trade · 13 | qglobals\["cleric\_epic"\] ~= nil and qglobals\["cleric\_epic"\] \>= "4" and Dark Disciples Notice of Service #9591 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Scout_Leader_Plavo.lua#L14) \[aid\] · Faydwer, Anyway, Legion, gathering, incursion, familiar, terribly, believe · directions, question • set\_global "cleric\_epic", "5", 5, "F" |
| event\_trade · 16 | qglobals\["cleric\_epic"\] ~= nil and qglobals\["cleric\_epic"\] \>= "5" and Shissar Cerebral Cortex #9945 + Dragon Cerebrum #9948 + Akhevan Brain Stem #9597 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Scout_Leader_Plavo.lua#L17) Excellent, collect, pleased, leader, moment, work · request • spawn2 Dark\_Disciple\_Master · 119176, 0, 0, 861.99, -3016.40, 20, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07906

**Shamus Aghllsews** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Shamus_Aghllsews.lua)

NPC candidates 119080

**Inputs** · hail / pledge friendship

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Shamus_Aghllsews.lua#L12) Duke, Shamus, Aghllsews, Tunarean, Court, Wakening, Lands, friendship, membership, sanctuary, allowed, fiefdom · greeting · variable |
| event\_say · 13 | e.message:findi("pledge friendship") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Shamus_Aghllsews.lua#L14) Tunarean, Court, Kromrif, Laborers, participate, attempting, friendship, intentions, permit · request |
| event\_trade · 19 | Kromrif Laborer Pick #30220 + Kromrif Laborer Pick #30220 + Kromrif Laborer Pick #30220 + Kromrif Laborer Pick #30220 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Shamus_Aghllsews.lua#L20) Kromrif, Kromzek, Kael, Tunare, Tunarean, Court, occasionally, baronesses, blueprints, countesses, membership · directions, standing • SummonItem Empty Crest Case #17865 • AddEXP 35000 • Faction Tunarean Court #449 10 |
| event\_trade · 24 | Kromzek Architect Blueprints #30222 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Shamus_Aghllsews.lua#L25) Fill, Kael, Drakkel, crystallized, blueprints, explosion, gratitude, building · hunt · variable • SummonItem Bag of Crushed Herbs #24860 • SummonItem Empty Sulfur Collection Bag #17862 • AddEXP 35000 • Faction Tunarean Court #449 10 |
| event\_trade · 30 | Pile of Rubble #22855 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Shamus_Aghllsews.lua#L31) Fauns, Tunarean, Court, Kromzeks, destruction, building, progress, supplies, yourself • SummonItem Crest of the Fauns #24865 • AddEXP 35000 • Faction Tunarean Court #449 10 |
| event\_trade · 35 | Case of Tunarean Crests #1095 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Shamus_Aghllsews.lua#L36) Tunarean, Court, membership, welcome, reward, full · gratitude, greeting · variable • SummonItem Tunarean Signet Ring #8950 • Faction Tunarean Court #449 50 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07907

**Teir-Dal Mercenary** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Teir-Dal_Mercenary.lua)

NPC candidates 119030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Teir-Dal_Mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Claws of Veeshan #430 -30 • Faction Kromrif #419 3 • Faction Kromzek #448 8 • Faction King Tormax #429 1 • AddMoneyToPP 5, 5, 2, 1, true • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07883

**The Fabled Rapticor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/%2523The_Fabled_Rapticor.lua)

Empty file. No dialogue inferred.

## I07908

**Tomekeeper Bjordnessin** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Tomekeeper_Bjordnessin.lua)

NPC candidates 119062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 9 | Giant Loyalist Token #1782 | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Tomekeeper_Bjordnessin.lua#L10) Amazing, Simply, Dragon, Sage, Maybe, information, considered, discovered, friendship, discovery · request, standing • SummonItem Giant Scalebound Tome #1783 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07887

**troll mercenary** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/119143.lua)

NPC candidates 119143

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/119143.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Claws of Veeshan #430 -30 • Faction Kromrif #419 3 • Faction Kromzek #448 8 • Faction King Tormax #429 1 • AddMoneyToPP 5, 5, 2, 1, true • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07909

**Troll Mercenary** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Troll_Mercenary.lua)

NPC candidates 119006, 119005, 119003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 10 | Field Supplies #1724 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wakening/Troll_Mercenary.lua#L11) clients, payment, scaring, leave, whelp · standing • Faction Claws of Veeshan #430 -30 • Faction Kromrif #419 3 • Faction Kromzek #448 8 • AddMoneyToPP 5, 5, 2, 1, true • Faction King Tormax #429 1 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

