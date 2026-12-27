# Plane of Growth · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a bloodthorned spectre](#i02595) · [a contemplative thifling](#i02596) · [a feral amalgam](#i02597) · [a gale wolf](#i02598) · [a glade stalker](#i02599) · [a gleaming sphere of light](#i02600) · [a guardian power](#i02601) · [a mosscovered treant](#i02602) · [a mumbling totem man](#i02603) · [a phase puma](#i02604) · [a protector of growth](#i02605) · [a reverent treant](#i02606) · [a rolling plains steed](#i02607) · [a sanguine kodiak](#i02608) · [a serene forest spirit](#i02609) · [a skittering forest spirit](#i02610) · [a spirit flux wolf](#i02611) · [a sylvan protector](#i02612) · [a thifling chanter](#i02613) · [a thifling lord](#i02614) · [a thifling orator](#i02615) · [a thifling sprite](#i02616) · [a tranquil treant](#i02617) · [a vigilant convoker](#i02618) · [Ail the Elder](#i02579) · [an agitated forest spirit](#i02619) · [an entoling culler](#i02620) · [an entoling essence channeler](#i02621) · [an entoling essence conduit](#i02622) · [an entoling harvester](#i02623) · [Ancient Totem](#i02580) · [Farstride Unicorn](#i02581) · [Fayl Everstrong](#i02582) · [Flighty Viridian Wisp](#i02583) · [Galiel Spirithoof](#i02584) · [Grahl Strongback](#i02585) · [Guardian of Takish](#i02586) · [keeper of the glades](#i02624) · [Ordro](#i02587) · [Ordros assistant](#i02588) · [player](#i02625) · [Prince Thirneg](#i02589) · [Rumbleroot](#i02590) · [Sarik the Fang](#i02591) · [Treah Greenroot](#i02592) · [Tunare](#i02577) · [Tunare](#i02578) · [Tunarean Earthmelder](#i02593) · [Undogo Digolo](#i02594)

## I02595

**a bloodthorned spectre** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_bloodthorned_spectre.lua)

NPC candidates 127063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02596

**a contemplative thifling** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_contemplative_thifling.lua)

NPC candidates 127038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02597

**a feral amalgam** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_feral_amalgam.lua)

NPC candidates 127062, 127051, 127058, 127048, 127050, 127059, 127049, 127052, 127060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02598

**a gale wolf** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_gale_wolf.lua)

NPC candidates 127089, 127075, 127076, 127094, 127088, 127077, 127087, 127074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02599

**a glade stalker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_glade_stalker.lua)

NPC candidates 127067, 127069, 127068, 127072, 127073, 127070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02600

**a gleaming sphere of light** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_gleaming_sphere_of_light.lua)

NPC candidates 127034

**Inputs** · hail / evil / outcast / abilities / tomes / code / language

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") and player.Level \>= 50 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_gleaming_sphere_of_light.lua#L12) Recently, demeanour, another, brother, rending, spirits · variable |
| event\_say · 13 | e.message:findi("evil") and player.Level \>= 50 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_gleaming_sphere_of_light.lua#L14) Somewhere, phantasmists, thoughts, harvest, horrors, masters |
| event\_say · 15 | e.message:findi("outcast") and player.Level \>= 50 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_gleaming_sphere_of_light.lua#L16) mindbending, abilities, knowledge, outcasts, believe |
| event\_say · 17 | e.message:findi("abilities") and player.Level \>= 50 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_gleaming_sphere_of_light.lua#L18) weaknesses, beguilers, ancient, capable, stopped · directions, conflict |
| event\_say · 19 | e.message:findi("tomes") and player.Level \>= 50 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_gleaming_sphere_of_light.lua#L20) Legend, understand, possessed, believed, stumbled, yourself |
| event\_say · 21 | e.message:findi("code") and player.Level \>= 50 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_gleaming_sphere_of_light.lua#L22) abilities, described, language, powerful, ancient |
| event\_say · 23 | e.message:findi("language") and player.Level \>= 50 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_gleaming_sphere_of_light.lua#L24) distinctly, understood, abilities, recovered, altering |
| event\_trade · 29 | player.Level \>= 50 and First Half of Vin\`Pekir's Tome #31445 + Second Half of Vin\`Pekir's Tome #31446 + First Half of Al\`Tarlkal's Tome #31443 + Second Half of Al\`Tarlkal's Tome #31444 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_gleaming_sphere_of_light.lua#L30) gratitude, teachings, reminder, against, control · gratitude • SummonItem Wreath of Nature #1325 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02601

**a guardian power** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_guardian_power.lua)

NPC candidates 127037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02602

**a mosscovered treant** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_mosscovered_treant.lua)

NPC candidates 127014

**Inputs** · hail / searching / knowledge / wrong / answer / i will look / journey

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") and player.Level \>= 55 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_mosscovered_treant.lua#L12) incantations, searching, tireless, endless, welcome · greeting, question · variable |
| event\_say · 13 | e.message:findi("searching") and player.Level \>= 55 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_mosscovered_treant.lua#L14) Conjurers, Summoners, enlightenment, knowledge, scribings, teachings, absolute |
| event\_say · 15 | e.message:findi("knowledge") and player.Level \>= 55 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_mosscovered_treant.lua#L16) During, contributors, spectacular, contained, magicians, summoning |
| event\_say · 17 | e.message:findi("wrong") and player.Level \>= 55 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_mosscovered_treant.lua#L18) Innoruuk, Dark, Intellectual, Arch, Magi, selfishness, attendance, intentions, arch-magi, conflicts |
| event\_say · 19 | e.message:findi("answer") and player.Level \>= 55 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_mosscovered_treant.lua#L20) Elementalists, Skyshrine, progressed, continued, searching, decended, discover |
| event\_say · 21 | e.message:findi("i will look") and player.Level \>= 55 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_mosscovered_treant.lua#L22) assembled, unearthed, gesture, journey, waiting · directions |
| event\_say · 23 | e.message:findi("journey") and player.Level \>= 55 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_mosscovered_treant.lua#L24) Search, Arch-mages, Enlightenment, Arcane, Mastery, construct, teachings, remains, closer, myself · request · variable |
| event\_trade · 29 | player.Level \>= 55 and Tome of Elemental Understanding #31435 + Tome of Elemental Cognizance #31436 + Tome of Elemental Contemplation #31437 + Tome of Elemental Thought #31438 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_mosscovered_treant.lua#L30) Tunare's, blessing, wisely, item, thee · request • SummonItem Chord of Vines #1224 • AddEXP 2500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 41 | e.signal == 1 | follow follow\_mob |

## I02603

**a mumbling totem man** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_mumbling_totem_man.lua)

NPC candidates 127046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02604

**a phase puma** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_phase_puma.lua)

NPC candidates 127029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02605

**a protector of growth** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_protector_of_growth.lua)

NPC candidates 127003, 127002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02606

**a reverent treant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_reverent_treant.lua)

NPC candidates 127013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02607

**a rolling plains steed** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_rolling_plains_steed.lua)

NPC candidates 127086, 127091, 127092, 127095, 127080, 127084, 127090, 127079, 127081, 127085, 127083, 127082, 127078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02608

**a sanguine kodiak** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_sanguine_kodiak.lua)

NPC candidates 127064, 127065, 127066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02609

**a serene forest spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_serene_forest_spirit.lua)

NPC candidates 127024, 127025

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02610

**a skittering forest spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_skittering_forest_spirit.lua)

NPC candidates 127032, 127033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02611

**a spirit flux wolf** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_spirit_flux_wolf.lua)

NPC candidates 127010, 127008, 127011, 127009, 127012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02612

**a sylvan protector** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_sylvan_protector.lua)

NPC candidates 127055, 127054, 127056, 127053, 127061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02613

**a thifling chanter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_thifling_chanter.lua)

NPC candidates 127044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02614

**a thifling lord** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_thifling_lord.lua)

NPC candidates 127043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02615

**a thifling orator** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_thifling_orator.lua)

NPC candidates 127041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02616

**a thifling sprite** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_thifling_sprite.lua)

NPC candidates 127000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02617

**a tranquil treant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_tranquil_treant.lua)

NPC candidates 127030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02618

**a vigilant convoker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/a_vigilant_convoker.lua)

NPC candidates 127045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 1 | follow follow\_mob |

## I02579

**Ail the Elder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Ail_the_Elder.lua)

NPC candidates 127020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 8 | e.joined | set\_timer "come", 300000 |
| event\_combat · 11 | otherwise | stop\_timer "come" |

## I02619

**an agitated forest spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/an_agitated_forest_spirit.lua)

NPC candidates 127031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02620

**an entoling culler** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/an_entoling_culler.lua)

NPC candidates 127027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02621

**an entoling essence channeler** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/an_entoling_essence_channeler.lua)

NPC candidates 127103, 127028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02622

**an entoling essence conduit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/an_entoling_essence_conduit.lua)

NPC candidates 127057, 127102

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02623

**an entoling harvester** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/an_entoling_harvester.lua)

NPC candidates 127026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02580

**Ancient Totem** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Ancient_Totem.lua)

NPC candidates 127047

**Inputs** · hail / magic / scroll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") and player.Level \>= 55 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Ancient_Totem.lua#L12) infestation, necessary, offensive, strangers, enemies · greeting |
| event\_say · 13 | e.message:findi("magic") and player.Level \>= 55 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Ancient_Totem.lua#L14) Since, enlightenment, channelers, describing, knowledge, necessary |
| event\_say · 15 | e.message:findi("scroll") and player.Level \>= 55 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Ancient_Totem.lua#L16) Tome, Dragon, Necropolis, Lel, Farthok, incantations, channeler, teachings, complete, ancient |
| event\_trade · 21 | player.Level \>= 55 and Scroll of Enlightenment #31440 + Scroll of Insight #31442 + Scroll of Knowledge #31441 + Scroll of Power #31439 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Ancient_Totem.lua#L22) gratitude, scrolls, friend, future, serve · request, gratitude • SummonItem Visage of Life #1324 • AddEXP 2500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 33 | e.signal == 1 | follow follow\_mob |

## I02581

**Farstride Unicorn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Farstride_Unicorn.lua)

NPC candidates 127093

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02582

**Fayl Everstrong** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Fayl_Everstrong.lua)

NPC candidates 127018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 8 | e.joined | set\_timer "come", 300000 |
| event\_combat · 11 | otherwise | stop\_timer "come" |
| event\_timer · 16 | e.timer == "come" | [L20 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Fayl_Everstrong.lua#L20) Entoling, hordes |

## I02583

**Flighty Viridian Wisp** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Flighty_Viridian_Wisp.lua)

Empty file. No dialogue inferred.

## I02584

**Galiel Spirithoof** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Galiel_Spirithoof.lua)

NPC candidates 127023

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02585

**Grahl Strongback** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Grahl_Strongback.lua)

NPC candidates 127022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02586

**Guardian of Takish** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Guardian_of_Takish.lua)

NPC candidates 127035

**Inputs** · hail / knight / assist / templar / aid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") and player.Level \>= 46 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Guardian_of_Takish.lua#L12) Tunare, templars, wondrous, knights, serving, indeed · variable |
| event\_say · 13 | e.message:findi("knight") and player.Level \>= 46 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Guardian_of_Takish.lua#L14) Fortune, Prince, Hate, corruption, continent, corrupter, spreading, assist · question |
| event\_say · 15 | e.message:findi("assist") and player.Level \>= 46 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Guardian_of_Takish.lua#L16) Seek, Wakening, Lands, performing, corrupter, evidence, reported, wildlife · request, hunt, directions |
| event\_say · 17 | e.message:findi("templar") and player.Level \>= 55 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Guardian_of_Takish.lua#L18) Wakening, Lands, Templar, corruption, warbringer, defoliate, followers, supplied · question |
| event\_say · 19 | e.message:findi("aid") and player.Level \>= 55 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Guardian_of_Takish.lua#L20) Excellent, Gather, Kael, creations, properly, dispose, return, idols · request |
| event\_trade · 25 | player.Level \>= 46 and Fleshless Skull #31427 + Corrupted Fauns Skin #31430 + Corrupted Panther Skin #31429 + Corrupted Unicorns Skin #31428 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Guardian_of_Takish.lua#L26) Tunare's, blessing, wisely, item, thee · request • SummonItem Natures Defender #1209 • AddEXP 2500 |
| event\_trade · 29 | player.Level \>= 55 and Idol of Corruption #31432 + Idol of Decay #31434 + Idol of Disease #31431 + Idol of Erosion #31433 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Guardian_of_Takish.lua#L30) Tunare's, blessing, wisely, item, thee · request • SummonItem Symbol of Tunarian Worship #1223 • AddEXP 2500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 41 | e.signal == 1 | follow follow\_mob |

## I02624

**keeper of the glades** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/keeper_of_the_glades.lua)

NPC candidates 127016

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 8 | e.joined | set\_timer "come", 300000 |
| event\_combat · 11 | otherwise | stop\_timer "come" |
| event\_timer · 16 | e.timer == "come" | [L20 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/keeper_of_the_glades.lua#L20) Invaders, Kill, Drive, crush, tooth, claw · hunt |

## I02587

**Ordro** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Ordro.lua)

NPC candidates 127040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02588

**Ordros assistant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Ordros_assistant.lua)

NPC candidates 127039

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02625

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/player.lua)

Empty file. No dialogue inferred.

## I02589

**Prince Thirneg** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Prince_Thirneg.lua)

NPC candidates 127096

**Inputs** · hail / lady gelistial / lithiniath / phat lewt

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Prince_Thirneg.lua#L3) Salutations, Prince, Tunarean, Court, Tunares, creations, blessed, brings, sacred, most · question |
| event\_say · 4 | e.message:findi("lady gelistial") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Prince_Thirneg.lua#L5) Gelistial, Lady, Unfortunately, responsibility, prevents, meeting, duties, people |
| event\_say · 6 | e.message:findi("lithiniath") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Prince_Thirneg.lua#L7) Lithiniath, Fizzlethorpe, Bristlebane, Lithiniaths, reflection, delusions, physical, replaced, unicorns · conflict |
| event\_say · 8 | e.message:findi("phat lewt") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Prince_Thirneg.lua#L10) selfishness, downfall, lewtz', phat · directions • CastSpell 982, player.ID, 0, 1 |

## I02590

**Rumbleroot** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Rumbleroot.lua)

NPC candidates 127019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 8 | e.joined | set\_timer "come", 300000 |
| event\_combat · 11 | otherwise | stop\_timer "come" |
| event\_timer · 16 | e.timer == "come" | [L20 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Rumbleroot.lua#L20) Spirits, groves, needed |

## I02591

**Sarik the Fang** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Sarik_the_Fang.lua)

NPC candidates 127017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

## I02592

**Treah Greenroot** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Treah_Greenroot.lua)

NPC candidates 127021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 8 | e.joined | set\_timer "come", 300000 |
| event\_combat · 11 | otherwise | stop\_timer "come" |
| event\_timer · 16 | e.timer == "come" | [L20 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Treah_Greenroot.lua#L20) Sylvan, protectors, glades, call |

## I02577

**Tunare** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/%2523Tunare.lua)

NPC candidates 127098

See the source for control flow or shared behavior.

## I02578

**Tunare** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/%2523_Tunare.lua)

NPC candidates 127098

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 8 | e.joined | spawn2 #Tunare · 127098, 0, 0, -247, 1609, -40, 424 • AddToHateList player, 1 • depop\_with\_timer |

## I02593

**Tunarean Earthmelder** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Tunarean_Earthmelder.lua)

NPC candidates 127042

**Inputs** · hail / giants / preserver / outrider

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") and player.Level \>= 46 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Tunarean_Earthmelder.lua#L12) Unfortunately, friend, giants, dealt, talk · greeting |
| event\_say · 13 | e.message:findi("giants") and player.Level \>= 46 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Tunarean_Earthmelder.lua#L14) Tunare, continuing, continued, preserver, encroach, outrider |
| event\_say · 15 | e.message:findi("preserver") and player.Level \>= 46 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Tunarean_Earthmelder.lua#L16) Noble, Scouts, Wakening, Lands, Seek, warbringer, preserver, wandering, involved, reported · request, hunt, directions |
| event\_say · 17 | e.message:findi("outrider") and player.Level \>= 46 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Tunarean_Earthmelder.lua#L18) Wakening, Land, construction, responsible, building, overseer, disrupt · request, hunt, directions |
| event\_trade · 23 | player.Level \>= 46 and Grenk's Head #31424 + Delar's Head #31425 + Bjek's Head #31426 + Derakor's Head #31423 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Tunarean_Earthmelder.lua#L24) Tunare's, blessing, wisely, item, thee · request • SummonItem Gloves of Earthcrafting #1208 • AddEXP 2500 |
| event\_trade · 27 | player.Level \>= 46 and Frostgiant Overseers Head #31419 + Kallis' Head #31420 + Bloody Protector of Zek's Head #31421 + Smashed Protector of Zek's Head #31422 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Tunarean_Earthmelder.lua#L28) Tunare's, blessing, wisely, item, thee · request • SummonItem Helm of the Tracker #1207 • AddEXP 2500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_spawn · - | — | set\_timer "hum", 90000 |
| event\_timer · - | — | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Tunarean_Earthmelder.lua#L41) ground, pulse, roots, seems |
| event\_signal · 47 | e.signal == 1 | follow follow\_mob |

## I02594

**Undogo Digolo** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/growthplane/Undogo_Digolo.lua)

NPC candidates 127015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | follow follow\_mob |

