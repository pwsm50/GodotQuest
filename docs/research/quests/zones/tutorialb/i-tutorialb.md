# tutorialb · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[189119](#i07429) · [189120](#i07430) · [a garroted kobold](#i07450) · [A Priest of Luclin](#i07431) · [a trampled kobold](#i07451) · [a trampled slave](#i07452) · [Absor](#i07432) · [an exhausted goblin](#i07453) · [Arias](#i07417) · [Basher Alga](#i07418) · [default](#i07454) · [Elegist](#i07419) · [Flutterwing](#i07433) · [Frizznik](#i07434) · [Guard Hobart](#i07435) · [Guard Maddoc](#i07436) · [Guard Rahtiz](#i07437) · [Guard Vyrinn](#i07438) · [kobold siege supplies](#i07455) · [Lyndroh](#i07439) · [McKenzie the Younger](#i07420) · [Nura](#i07440) · [player](#i07456) · [Pox](#i07421) · [Poxan](#i07441) · [Prathun](#i07442) · [Queen Gloomfang](#i07422) · [Rashere](#i07443) · [Ratasaurus](#i07423) · [Revolt Scout Kaikachi](#i07444) · [Revolt Scout Zajeer](#i07445) · [Rookfynn](#i07424) · [Rytan](#i07446) · [Scribe Farquard](#i07425) · [Selandoor](#i07426) · [Slavemaster Ruga](#i07427) · [Spider Tamer Gugan](#i07428) · [Vahlara](#i07447) · [Wijdan](#i07448) · [Xenaida](#i07449)

## I07429

**189119** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/189119.lua)

Empty file. No dialogue inferred.

## I07430

**189120** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/189120.lua)

Empty file. No dialogue inferred.

## I07450

**a garroted kobold** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/a_garroted_kobold.lua)

Empty file. No dialogue inferred.

## I07431

**A Priest of Luclin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/A_Priest_of_Luclin.lua)

Empty file. No dialogue inferred.

## I07451

**a trampled kobold** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/a_trampled_kobold.lua)

Empty file. No dialogue inferred.

## I07452

**a trampled slave** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/a_trampled_slave.lua)

Empty file. No dialogue inferred.

## I07432

**Absor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Absor.lua)

Empty file. No dialogue inferred.

## I07453

**an exhausted goblin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/an_exhausted_goblin.lua)

Empty file. No dialogue inferred.

## I07417

**Arias** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523Arias.lua)

Empty file. No dialogue inferred.

## I07418

**Basher Alga** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523Basher_Alga.lua)

NPC candidates 189008

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 popup](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523Basher_Alga.lua#L12) Hotbars, Hotkeys, Click, advancement, pre-defined, abilities, alternate, different |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07454

**default** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/default.lua)

Empty file. No dialogue inferred.

## I07419

**Elegist** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523Elegist.lua)

Empty file. No dialogue inferred.

## I07433

**Flutterwing** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Flutterwing.lua)

Empty file. No dialogue inferred.

## I07434

**Frizznik** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Frizznik.lua)

NPC candidates 189017

**Inputs** · hail / rat steaks

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 15 | e.message:findi("hail") | [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Frizznik.lua#L16) steaks • [L17 popup](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Frizznik.lua#L17) Tradeskills, Norrath, Frizznik, Ask, tradeskill, character, different, equipment, continue |
| event\_say · 18 | e.message:findi("rat steaks") | [L22 popup](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Frizznik.lua#L22) Tradeskills, Frizznik, Place, Tradeskill, Window, Search, Recipes, Scroll, Rat, Steaks, Combine, Click, different, inventory • SummonItem ? #59946 • SummonItem ? #59947 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07435

**Guard Hobart** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Guard_Hobart.lua)

Empty file. No dialogue inferred.

## I07436

**Guard Maddoc** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Guard_Maddoc.lua)

Empty file. No dialogue inferred.

## I07437

**Guard Rahtiz** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Guard_Rahtiz.lua)

Empty file. No dialogue inferred.

## I07438

**Guard Vyrinn** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Guard_Vyrinn.lua)

Empty file. No dialogue inferred.

## I07455

**kobold siege supplies** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/kobold_siege_supplies.lua)

Empty file. No dialogue inferred.

## I07439

**Lyndroh** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Lyndroh.lua)

Empty file. No dialogue inferred.

## I07420

**McKenzie the Younger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523McKenzie_the_Younger.lua)

Empty file. No dialogue inferred.

## I07440

**Nura** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Nura.lua)

Empty file. No dialogue inferred.

## I07456

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/player.lua)

Empty file. No dialogue inferred.

## I07421

**Pox** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523Pox.lua)

Empty file. No dialogue inferred.

## I07441

**Poxan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Poxan.lua)

NPC candidates 189007

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L12 popup](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Poxan.lua#L12) Swimming, Jump, Poxan's, character, continue, normally, bridge, arrow |
| event\_trade · 19 | ? #59968 | QuestReward ? #59969 • update\_task\_activity 1448, 14, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07442

**Prathun** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Prathun.lua)

Empty file. No dialogue inferred.

## I07422

**Queen Gloomfang** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523Queen_Gloomfang.lua)

Empty file. No dialogue inferred.

## I07443

**Rashere** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Rashere.lua)

Empty file. No dialogue inferred.

## I07423

**Ratasaurus** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523Ratasaurus.lua)

Empty file. No dialogue inferred.

## I07444

**Revolt Scout Kaikachi** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Revolt_Scout_Kaikachi.lua)

Empty file. No dialogue inferred.

## I07445

**Revolt Scout Zajeer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Revolt_Scout_Zajeer.lua)

Empty file. No dialogue inferred.

## I07424

**Rookfynn** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523Rookfynn.lua)

Empty file. No dialogue inferred.

## I07446

**Rytan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Rytan.lua)

Empty file. No dialogue inferred.

## I07425

**Scribe Farquard** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523Scribe_Farquard.lua)

Empty file. No dialogue inferred.

## I07426

**Selandoor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523Selandoor.lua)

Empty file. No dialogue inferred.

## I07427

**Slavemaster Ruga** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523Slavemaster_Ruga.lua)

Empty file. No dialogue inferred.

## I07428

**Spider Tamer Gugan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/%2523Spider_Tamer_Gugan.lua)

Empty file. No dialogue inferred.

## I07447

**Vahlara** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Vahlara.lua)

Empty file. No dialogue inferred.

## I07448

**Wijdan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Wijdan.lua)

Empty file. No dialogue inferred.

## I07449

**Xenaida** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tutorialb/Xenaida.lua)

Empty file. No dialogue inferred.

