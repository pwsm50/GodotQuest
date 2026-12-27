# Plane of Justice · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[201078](#i04663) · [201434](#i04664) · [A Burning Nemesis](#i04685) · [a dark nemesis](#i04707) · [a fierce nemesis](#i04708) · [a fiery aggressor](#i04656) · [a flickering spirit](#i04657) · [a forgotten spirit](#i04709) · [a harrowing lasher](#i04658) · [a malevolent punisher](#i04659) · [a relentless punisher](#i04710) · [a ruthless grinder](#i04711) · [a savage lasher](#i04660) · [a sentenced prisoner](#i04712) · [a shadow grinder](#i04713) · [a tormented prisoner](#i04661) · [a twisted tormentor](#i04671) · [a twisted tormentor](#i04675) · [a twisted tormentor](#i04679) · [a twisted tormentor](#i04683) · [A violet rose](#i04686) · [Agent of The Tribunal](#i04687) · [Agent of The Tribunal](#i04688) · [an accursed prisoner](#i04714) · [an accursed tormentor](#i04672) · [an accursed tormentor](#i04676) · [an accursed tormentor](#i04680) · [an accursed tormentor](#i04684) · [An Executioner](#i04689) · [Brugga](#i04690) · [Event Burning Control](#i04646) · [Event Execution Control](#i04647) · [Event Hanging Control](#i04648) · [Event Lashing Control](#i04649) · [Event Stoning Control](#i04650) · [Event Torture Control](#i04651) · [Exiled Officer of Marr](#i04691) · [Exiled Soldier of Marr](#i04692) · [Exiled Trooper of Marr](#i04693) · [fiend of flame](#i04715) · [Gallows Master Teion](#i04694) · [Great Bear](#i04652) · [herald of destruction](#i04716) · [Jacosh Steldenn](#i04653) · [Lashman Azakal](#i04654) · [Mavuin](#i04655) · [nemesis of despair](#i04669) · [nemesis of despair](#i04673) · [nemesis of despair](#i04674) · [nemesis of despair](#i04677) · [nemesis of despair](#i04681) · [nemesis of pain](#i04670) · [nemesis of pain](#i04678) · [nemesis of pain](#i04682) · [nemesis of stone](#i04717) · [Norlta Zamish](#i04695) · [player](#i04718) · [priest of doom](#i04719) · [Priest of Tumagal](#i04696) · [Prime Executioner Vathoch](#i04697) · [Punisher of Flame](#i04699) · [Punisher Veshtaq](#i04698) · [Shera Banneth](#i04700) · [spirit of flame](#i04720) · [spirit of suffocation](#i04721) · [Sralm Noramir](#i04701) · [The Seventh Hammer](#i04702) · [The shrill](#i04703) · [The Tribunal](#i04662) · [The Tribunal](#i04665) · [The Tribunal](#i04666) · [The Tribunal](#i04667) · [The Tribunal](#i04668) · [tormented wraith](#i04722) · [wraith of agony](#i04723) · [wraith of retribution](#i04724) · [Yurae Zhaleem](#i04704) · [Zadyr Moralin](#i04705) · [Zenoux](#i04706)

## I04663

**201078** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201078.lua)

Empty file. No dialogue inferred.

## I04664

**201434** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201434.lua)

Empty file. No dialogue inferred.

## I04685

**A Burning Nemesis** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/A_Burning_Nemesis.lua)

Empty file. No dialogue inferred.

## I04707

**a dark nemesis** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/a_dark_nemesis.lua)

Empty file. No dialogue inferred.

## I04708

**a fierce nemesis** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/a_fierce_nemesis.lua)

Empty file. No dialogue inferred.

## I04656

**a fiery aggressor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523a_fiery_aggressor.lua)

Empty file. No dialogue inferred.

## I04657

**a flickering spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523a_flickering_spirit.lua)

NPC candidates 201469

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Lashing\_Control · 201449, 9 |

## I04709

**a forgotten spirit** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/a_forgotten_spirit.lua)

Empty file. No dialogue inferred.

## I04658

**a harrowing lasher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523a_harrowing_lasher.lua)

NPC candidates 201464

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 5>6 | npc.valid → npc:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \< 200 | AddToHateList npc, 1 |

## I04659

**a malevolent punisher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523a_malevolent_punisher.lua)

NPC candidates 201465

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 5>6 | npc.valid → npc:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \< 200 | AddToHateList npc, 1 |

## I04710

**a relentless punisher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/a_relentless_punisher.lua)

NPC candidates 201495

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Stoning\_Control · 201451, 9 |

## I04711

**a ruthless grinder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/a_ruthless_grinder.lua)

NPC candidates 201499

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Stoning\_Control · 201451, 9 |

## I04660

**a savage lasher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523a_savage_lasher.lua)

NPC candidates 201466

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 5>6 | npc.valid → npc:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \< 200 | AddToHateList npc, 1 |

## I04712

**a sentenced prisoner** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/a_sentenced_prisoner.lua)

Empty file. No dialogue inferred.

## I04713

**a shadow grinder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/a_shadow_grinder.lua)

NPC candidates 201496

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Stoning\_Control · 201451, 9 |

## I04661

**a tormented prisoner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523a_tormented_prisoner.lua)

NPC candidates 201463

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Lashing\_Control · 201449, 2 |

## I04671

**a twisted tormentor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201479.lua)

NPC candidates 201479

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 901 |

## I04675

**a twisted tormentor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201483.lua)

NPC candidates 201483

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 902 |

## I04679

**a twisted tormentor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201487.lua)

NPC candidates 201487

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 903 |

## I04683

**a twisted tormentor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201491.lua)

NPC candidates 201491

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 904 |

## I04686

**A violet rose** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/A_violet_rose.lua)

NPC candidates 201039

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/A_violet_rose.lua#L3) explodes, suddenly, whisper, closer, middle • spawn2 Wraith\_of\_Domagr · 201412, 0, 0, NPC.X-10, NPC.Y-10, NPC.Z+5, NPC.Heading • spawn2 Wraith\_of\_Domagr · 201412, 0, 0, NPC.X-5, NPC.Y-10, NPC.Z+5, NPC.Heading • spawn2 Wraith\_of\_Domagr · 201412, 0, 0, NPC.X+10, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 Wraith\_of\_Domagr · 201412, 0, 0, NPC.X+7, NPC.Y+7, NPC.Z+5, NPC.Heading • depop\_with\_timer |

## I04687

**Agent of The Tribunal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Agent_of_The_Tribunal.lua)

Empty file. No dialogue inferred.

## I04688

**Agent of The Tribunal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Agent_of_The_Tribunal_.lua)

Empty file. No dialogue inferred.

## I04714

**an accursed prisoner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/an_accursed_prisoner.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Stoning\_Control · 201451, 2 |

## I04672

**an accursed tormentor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201480.lua)

NPC candidates 201480

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 12 | signal #Event\_Torture\_Control · 201450, 5 |
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 901 |

## I04676

**an accursed tormentor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201484.lua)

NPC candidates 201484

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 902 |

## I04680

**an accursed tormentor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201488.lua)

NPC candidates 201488

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 903 |

## I04684

**an accursed tormentor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201492.lua)

NPC candidates 201492

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 904 |

## I04689

**An Executioner** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/An_Executioner.lua)

Empty file. No dialogue inferred.

## I04690

**Brugga** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Brugga.lua)

Empty file. No dialogue inferred.

## I04646

**Event Burning Control** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Burning_Control.lua)

Empty file. No dialogue inferred.

## I04647

**Event Execution Control** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Execution_Control.lua)

Empty file. No dialogue inferred.

## I04648

**Event Hanging Control** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Hanging_Control.lua)

NPC candidates 201448

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_prisoners spawn\_prisoners |
| event\_spawn · - | — | set\_timer "next\_wave", 20000 |
| event\_signal · 60 | e.signal == 7 | [L62 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Hanging_Control.lua#L62) Success • depop\_prisoners depop\_prisoners • signal The\_Tribunal · 201436, 1 • depop |
| event\_signal · 70 | e.signal == 201460 or e.signal == 201474 | [L76 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Hanging_Control.lua#L76) Prisoner, disappears, invisible, coughing, breaths, grasps • stop\_timer "failtimer\_" .. prisoner • stop\_timer "fdtimer\_" .. prisoner • SetAppearance 0 |
| event\_signal · 70>90 | e.signal == 201460 or e.signal == 201474 → spirits\_killed \>= 8 | spawn\_boss spawn\_boss |
| event\_signal · 70>92 | e.signal == 201460 or e.signal == 201474 → spirits\_killed % 2 == 0 | set\_timer "next\_wave", 30000 |
| event\_timer · 101 | e.timer == "next\_wave" | [L105 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Hanging_Control.lua#L105) invisible, prisoner, tightens, begins, choke • stop\_timer e.timer • spawn\_mobs spawn\_mobs • spawn\_spirit spawn\_spirit 201460 • set\_timer "next\_spirit", 40000 |
| event\_timer · 110 | e.timer == "next\_spirit" | [L113 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Hanging_Control.lua#L113) invisible, prisoner, tightens, begins, choke • stop\_timer e.timer • spawn\_spirit spawn\_spirit 201474 |
| event\_timer · 115 | e.timer == "fdtimer\_201471" or e.timer == "fdtimer\_201472" or e.timer == "fdtimer\_201473" | [L125 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Hanging_Control.lua#L125) Prisoner, desperately, clutches, breathe, throat, trying • stop\_timer e.timer • SetAppearance 3 |
| event\_timer · 127 | e.timer == "failtimer\_201471" or e.timer == "failtimer\_201472" or e.timer == "failtimer\_201473" | [L133 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Hanging_Control.lua#L133) flailing, prisoner, suddenly, becomes, failed • stop\_timer "failtimer\_201471" • stop\_timer "failtimer\_201472" • stop\_timer "failtimer\_201473" • signal The\_Tribunal · 201436, 2 • depop\_prisoners depop\_prisoners • depop\_list depop\_list • depop |
| spawn\_spirit · - | — | SetAppearance 4 |
| spawn\_spirit · - | — | set\_timer "failtimer\_" .. prisoners\_list\[steps\], 60000 |
| spawn\_spirit · - | — | set\_timer "fdtimer\_" .. prisoners\_list\[steps\], 25000 |
| spawn\_spirit · - | — | spawn2 spirit\_id, 0, 0, 490 + spirit\_x\[steps\], -1139, 73, 250 |
| spawn\_mobs · - | — | spawn2 eq.ChooseRandom( 201456, 201457, 201458, 201459, 201503), 0, 0, 440, -1093, 73, 248 |
| spawn\_mobs · - | — | spawn2 eq.ChooseRandom( 201456, 201457, 201458, 201459), 0, 0, 536, -1093, 73, 248 |
| spawn\_boss · - | — | spawn2 Gallows\_Master\_Teion · 201461, 0, 0, 488, -1068, 73, 250 |
| spawn\_boss · - | — | signal Agent\_of\_The\_Tribunal · 201075, 3 |
| spawn\_prisoners · - | — | spawn2 a\_sentenced\_prisoner · 201471, 0, 0, 440, -1175, 80, 510 |
| spawn\_prisoners · - | — | spawn2 a\_sentenced\_prisoner · 201472, 0, 0, 490, -1175, 80, 510 |
| spawn\_prisoners · - | — | spawn2 a\_sentenced\_prisoner · 201473, 0, 0, 540, -1175, 80, 510 |
| depop\_list · - | — | depop\_all v |
| depop\_prisoners · - | — | depop\_all v |
| MoveGroup · 212>218>221>223 | trial\_group ~= nil → mob\_v ~= nil and mob\_v.valid and mob\_v:IsClient() → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance | MovePC 201, tgt\_x, tgt\_y, tgt\_z, tgt\_h |

## I04649

**Event Lashing Control** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Lashing_Control.lua)

NPC candidates 201449

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_prisoners spawn\_prisoners |
| event\_spawn · - | — | set\_timer "next\_wave", first\_wave |
| event\_signal · 27 | e.signal == 1 | [L28 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Lashing_Control.lua#L28) Success • signal The\_Tribunal · 201435, 1 • despawn\_mobs despawn\_mobs • depop |
| event\_signal · 35 | e.signal == 2 | [L37 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Lashing_Control.lua#L37) Tribunal, defendants, pronounced, unnatural, justice, lacking • despawn\_prisoners despawn\_prisoners • signal The\_Tribunal · 201435, 2 • depop\_all 201467 • depop |
| event\_signal · 47>50 | e.signal == 9 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(201469) | depop\_all 201467 |
| event\_signal · 47>50>53 | e.signal == 9 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(201469) → trial\_wave \< 4 | set\_timer "next\_wave", 60000 |
| event\_signal · 47>50>55 | e.signal == 9 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(201469) → trial\_wave == 4 | set\_timer "next\_wave", 1000 |
| event\_timer · 66 | e.timer == "next\_wave" | stop\_timer e.timer • spawn\_mobs spawn\_mobs trial\_wave |
| event\_timer · 72 | e.timer == "spirit\_timer" | stop\_timer e.timer • spawn\_spirits spawn\_spirits |
| spawn\_spirits · - | — | spawn2 #a\_flickering\_spirit · 201469, 0, 0, 1298, -1169, -13, 126 |
| spawn\_spirits · - | — | spawn2 #a\_flickering\_spirit · 201469, 0, 0, 1153, -1119, 88, 126 |
| spawn\_spirits · - | — | spawn2 #a\_flickering\_spirit · 201469, 0, 0, 1298, -1072, -13, 126 |
| spawn\_spirits · - | — | spawn2 #A\_Scourge\_of\_Honor · 201467, 0, 0, 1350, -1127, 2, 124 |
| spawn\_mobs · 90 | wave \< 5 | spawn2 eq.ChooseRandom( 201464, 201465, 201466, 201470, 201465, 201466, 201465, 201466 ), 0, 0, 1395, -1169, 1, 128 • spawn2 eq.ChooseRandom( 201464, 201465, 201466, 201470, 201465, 201466, 201465, 201466 ), 0, 0, 1378, -1169, 1, 128 • spawn2 eq.ChooseRandom( 201464, 201465, 201466, 201470, 201465, 201466, 201465, 201466 ), 0, 0, 1395, -1070, 1, 128 • spawn2 eq.ChooseRandom( 201464, 201465, 201466, 201470, 201465, 201466, 201465, 201466 ), 0, 0, 1378, -1070, 1, 128 • set\_timer "spirit\_timer", 30000 |
| spawn\_mobs · 98 | wave == 5 | spawn2 #Lashman\_Azakal · 201468, 0, 0, 1350, -1127, 2, 124 |
| spawn\_prisoners · - | — | spawn2 #a\_tormented\_prisoner · 201463, 0, 0, 1417, -1168, 1, 392 |
| spawn\_prisoners · - | — | spawn2 #a\_tormented\_prisoner · 201463, 0, 0, 1417, -1120, 1, 392 |
| spawn\_prisoners · - | — | spawn2 #a\_tormented\_prisoner · 201463, 0, 0, 1417, -1072, 1, 392 |
| despawn\_prisoners · - | — | depop\_all v |
| despawn\_mobs · - | — | depop\_all v |

## I04650

**Event Stoning Control** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Stoning_Control.lua)

NPC candidates 201451

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_prisoners spawn\_prisoners |
| event\_spawn · - | — | set\_timer "next\_wave", first\_wave |
| event\_signal · 30 | e.signal == 1 | [L31 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Stoning_Control.lua#L31) Success • signal The\_Tribunal · 201437, 1 • despawn\_mobs despawn\_mobs • depop |
| event\_signal · 38 | e.signal == 2 | [L40 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Stoning_Control.lua#L40) Tribunal, defendants, pronounced, unnatural, justice, lacking • despawn\_prisoners despawn\_prisoners • signal The\_Tribunal · 201437, 2 • depop |
| event\_signal · 47>60 | e.signal == 9 → despawn\_archers == 1 | depop\_all 201494 |
| event\_signal · 47>64 | e.signal == 9 → mobs\_killed == 16 | spawn2 Yurae\_Zhaleem · 201498, 0, 0, -122, -1134, 74, 508 |
| event\_timer · 73 | e.timer == "next\_wave" | stop\_timer e.timer • spawn\_mobs spawn\_mobs trial\_wave |
| event\_timer · 73>79 | e.timer == "next\_wave" → trial\_wave \< 4 | set\_timer "next\_wave", next\_wave |
| spawn\_mobs · 91 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(201494) | spawn2 a\_pitiless\_avenger · 201494, 0, 0, -177, -1188, 73, 2 • spawn2 a\_pitiless\_avenger · 201494, 0, 0, -82, -1188, 73, 2 |
| spawn\_mobs · 96>102 | wave \< 5 → spawn\_at == 1 | spawn2 eq.ChooseRandom( 201495, 201496, 201497, 201499 ), 52, 0, -130, -1233, 73, 0 |
| spawn\_mobs · 96>104 | wave \< 5 → spawn\_at == 2 | spawn2 eq.ChooseRandom( 201495, 201496, 201497, 201499 ), 53, 0, -241, -1120, 73, 128 |
| spawn\_mobs · 96>106 | wave \< 5 → spawn\_at == 3 | spawn2 eq.ChooseRandom( 201495, 201496, 201497, 201499 ), 54, 0, -21, -1121, 73, 380 |
| spawn\_prisoners · - | — | spawn2 an\_accused\_prisoner · 201493, 0, 0, -88, -1046, 73, 250 |
| spawn\_prisoners · - | — | spawn2 an\_accused\_prisoner · 201493, 0, 0, -129, -1046, 73, 250 |
| spawn\_prisoners · - | — | spawn2 an\_accused\_prisoner · 201493, 0, 0, -171, -1046, 73, 250 |
| despawn\_prisoners · - | — | depop\_all v |
| despawn\_mobs · - | — | depop\_all v |

## I04651

**Event Torture Control** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Torture_Control.lua)

NPC candidates 201450

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_prisoners spawn\_prisoners |
| event\_spawn · - | — | set\_timer "wave1", first\_wave |
| event\_signal · 81 | e.signal == 1 | [L82 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Torture_Control.lua#L82) Success • despawn\_mobs despawn\_mobs • depop |
| event\_signal · 87 | e.signal == 5 | set\_timer "has\_trial\_started", 300000 |
| event\_signal · 96 | e.signal == 7 | stop\_timer "wraith\_timer" • heal\_trial heal\_trial |
| event\_signal · 102 | e.signal == 8 | stop\_timer "wraith\_timer" |
| event\_signal · 106>113 | e.signal == 901 → wave2\_spawned ~= 1 | set\_timer "wave2", wave\_timer |
| event\_signal · 106>116 | e.signal == 901 → wave1\_clear == 1 and wave1\_wraith == 1 | spawn\_wraith spawn\_wraith |
| event\_signal · 120>127 | e.signal == 902 → wave3\_spawned ~= 1 | set\_timer "wave3", wave\_timer |
| event\_signal · 120>130 | e.signal == 902 → wave2\_clear == 1 and wave2\_wraith == 1 | spawn\_wraith spawn\_wraith |
| event\_signal · 134>141 | e.signal == 903 → wave4\_spawned ~= 1 | set\_timer "wave4", wave\_timer |
| event\_signal · 134>144 | e.signal == 903 → wave3\_clear == 1 and wave3\_wraith == 1 | spawn\_wraith spawn\_wraith |
| event\_signal · 148>155 | e.signal == 904 → wave4\_clear == 1 and wave4\_wraith == 1 | spawn\_wraith spawn\_wraith |
| event\_signal · 160 | e.signal == 901 or e.signal == 902 or e.signal == 903 or e.signal == 904 | stop\_timer "has\_trial\_started" |
| event\_signal · 160>168 | e.signal == 901 or e.signal == 902 or e.signal == 903 or e.signal == 904 → wave1\_clear == 1 and wave2\_clear == 1 and wave3\_clear == 1 and wave4\_clear == 1 | set\_timer "boss\_timer", 1000 |
| event\_timer · 178 | e.timer == "wave1" | stop\_timer e.timer • spawn\_mobs spawn\_mobs 1 |
| event\_timer · 182 | e.timer == "wave2" | stop\_timer e.timer • spawn\_mobs spawn\_mobs 2 |
| event\_timer · 186 | e.timer == "wave3" | stop\_timer e.timer • spawn\_mobs spawn\_mobs 3 |
| event\_timer · 190 | e.timer == "wave4" | stop\_timer e.timer • spawn\_mobs spawn\_mobs 4 |
| event\_timer · 194>197 | e.timer == "boss\_timer" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(201452) | stop\_timer "boss\_timer" • spawn2 Punisher\_Veshtaq · 201455, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 202 | e.timer == "wraith\_timer" or e.timer == "has\_trial\_started" | [L205 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Torture_Control.lua#L205) publicly, unworthy, flogged, failed, shamed · standing • stop\_timer e.timer • signal The\_Tribunal · 201438, 2 • despawn\_prisoners despawn\_prisoners • depop |
| event\_timer · 213 | e.timer == "wave1\_timer" | stop\_timer e.timer |
| event\_timer · 216 | e.timer == "wave2\_timer" | stop\_timer e.timer |
| event\_timer · 219 | e.timer == "wave3\_timer" | stop\_timer e.timer |
| event\_timer · 222 | e.timer == "wave4\_timer" | stop\_timer e.timer |
| spawn\_wraith · 231 | location == 1 | spawn2 wraith\_of\_agony · 201452, 51, 0, 723, -1120, 88, 136 |
| spawn\_wraith · 233 | otherwise | spawn2 wraith\_of\_agony · 201452, 0, 0, 915, -1120, 58, 388 |
| spawn\_wraith · - | — | set\_timer "wraith\_timer", 60000 |
| spawn\_mobs · - | — | set\_timer "wave" .. wave .. "\_timer", 90000 |
| spawn\_mobs · - | — | spawn2 mob1, 49, 0, 857, -1220, 73, 510 |
| spawn\_mobs · - | — | spawn2 mob1+1, 49, 0, 882, -1220, 73, 510 |
| spawn\_mobs · - | — | spawn2 mob1+2, 50, 0, 857, -1015, 73, 260 |
| spawn\_mobs · - | — | spawn2 mob1+3, 50, 0, 882, -1015, 73, 260 |
| spawn\_prisoners · - | — | spawn2 a tortured prisoner · 201476, 0, 0, 907, -1157, 58, 444 |
| spawn\_prisoners · - | — | spawn2 a tortured prisoner · 201476, 0, 0, 831, -1157, 58, 62 |
| spawn\_prisoners · - | — | spawn2 a tortured prisoner · 201476, 0, 0, 831, -1084, 58, 180 |
| spawn\_prisoners · - | — | spawn2 a tortured prisoner · 201476, 0, 0, 906, -1084, 58, 312 |
| spawn\_prisoners · - | — | spawn2 Pain\_and\_Suffering · 201475, 0, 0, 912, -1161, 60, 444 |
| spawn\_prisoners · - | — | spawn2 Pain\_and\_Suffering · 201475, 0, 0, 824, -1161, 60, 70 |
| spawn\_prisoners · - | — | spawn2 Pain\_and\_Suffering · 201475, 0, 0, 824, -1078, 60, 180 |
| spawn\_prisoners · - | — | spawn2 Pain\_and\_Suffering · 201475, 0, 0, 910, -1078, 60, 324 |
| despawn\_prisoners · - | — | depop\_all v |
| despawn\_mobs · - | — | depop\_all v |
| heal\_trial · 302>304>306 | v ~= 201475 → npc.valid → npc:CalculateDistance(772, -1148, 76) \< 175 | [L308 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Event_Torture_Control.lua#L308) shivers, wounds, fade • SetHP npc.MaxHP |

## I04691

**Exiled Officer of Marr** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Exiled_Officer_of_Marr.lua)

Empty file. No dialogue inferred.

## I04692

**Exiled Soldier of Marr** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Exiled_Soldier_of_Marr.lua)

Empty file. No dialogue inferred.

## I04693

**Exiled Trooper of Marr** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Exiled_Trooper_of_Marr.lua)

Empty file. No dialogue inferred.

## I04715

**fiend of flame** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/fiend_of_flame.lua)

Empty file. No dialogue inferred.

## I04694

**Gallows Master Teion** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Gallows_Master_Teion.lua)

NPC candidates 201461

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Hanging\_Control · 201448, 7, 0 |
| event\_death\_complete · - | — | signal Agent\_of\_The\_Tribunal · 201075, 13, 0 |

## I04652

**Great Bear** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Great_Bear.lua)

NPC candidates 201234

**Inputs** · hail / What about the Tribe of the Dawn?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | qglobals\["druid\_epic"\] == "4" and player:GetFaction(NPC) \< 5 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Great_Bear.lua#L7) Were, important, better, called, druid, torso · question |
| event\_say · 5>8 | qglobals\["druid\_epic"\] == "4" and player:GetFaction(NPC) \< 5 → e.message:findi("What about the Tribe of the Dawn?") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Great_Bear.lua#L9) Dawn, creatures, territory, entered, justice, killing · question |
| event\_trade · 17 | qglobals\["druid\_epic"\] == "4" and player:GetFaction(NPC) \< 5 and ? #62843 | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Great_Bear.lua#L18) Two, understand, indicate, casting, disease, natural • SummonItem ? #62844 • SummonItem ? #62845 • set\_timer "poof", 6000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 27 | e.timer=="poof" | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Great_Bear.lua#L29) freedom, growls, loudly • stop\_timer "poof" • depop\_with\_timer |

## I04716

**herald of destruction** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/herald_of_destruction.lua)

Empty file. No dialogue inferred.

## I04653

**Jacosh Steldenn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Jacosh_Steldenn.lua)

NPC candidates 201080

**Inputs** · Hail / audience with the Tribunal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Jacosh_Steldenn.lua#L3) \[audience with the Tribunal\] · Tribunal, burrowing, audience, business, casual, prison · directions, question · variable • [L3 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Jacosh_Steldenn.lua#L3) Tribunal, audience |
| event\_say · 4 | e.message:findi("audience with the Tribunal") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Jacosh_Steldenn.lua#L5) knowledge, slightly, fitting, gateway, justice · directions, standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04654

**Lashman Azakal** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Lashman_Azakal.lua)

NPC candidates 201468

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Lashing\_Control · 201449, 1 |

## I04655

**Mavuin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/%2523Mavuin.lua)

Empty file. No dialogue inferred.

## I04669

**nemesis of despair** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201477.lua)

NPC candidates 201477

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 901 |

## I04673

**nemesis of despair** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201481.lua)

NPC candidates 201481

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 902 |

## I04674

**nemesis of despair** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201482.lua)

NPC candidates 201482

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 902 |

## I04677

**nemesis of despair** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201485.lua)

NPC candidates 201485

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 903 |

## I04681

**nemesis of despair** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201489.lua)

NPC candidates 201489

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 904 |

## I04670

**nemesis of pain** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201478.lua)

NPC candidates 201478

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 901 |

## I04678

**nemesis of pain** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201486.lua)

NPC candidates 201486

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 903 |

## I04682

**nemesis of pain** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201490.lua)

NPC candidates 201490

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 904 |

## I04717

**nemesis of stone** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/nemesis_of_stone.lua)

NPC candidates 201497

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Stoning\_Control · 201451, 9 |

## I04695

**Norlta Zamish** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Norlta_Zamish.lua)

Empty file. No dialogue inferred.

## I04718

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 10 | door\_id \>= 8 and door\_id \<= 13 | MovePC 201, 456, 825, 9, 360 |
| event\_click\_door · 12>13 | door\_id \>= 1 and door\_id \<= 6 → NPC:GetItemIDAt(Slot.Cursor) == 31599 | MoveGroup MoveGroup NPC.X, NPC.Y, NPC.Z, 75, 65, 1308, 7, 121 |
| event\_click\_door · 12>13>39 | door\_id \>= 1 and door\_id \<= 6 → NPC:GetItemIDAt(Slot.Cursor) == 31599 → qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "5" and qglobals\["monk\_7thhammer"\] == nil and not el:IsMobSpawnedByNpcTypeID(201074) | unique\_spawn The\_Seventh\_Hammer · 201074, 0, 0, 71, 1218, 9, 0 • signal The\_Seventh\_Hammer · 201074, 999 • set\_global "monk\_7thhammer", "1", 3, "H2" |
| event\_click\_door · 12>44 | door\_id \>= 1 and door\_id \<= 6 → otherwise | MovePC 201, 156, 470, -48, 360 |
| MoveGroup · 51>54>56>58>60 | player\_list ~= nil → mob\_v ~= nil and mob\_v.valid and mob\_v:IsClient() → client\_v.valid → raid\_group == nil or client\_v.ID == clicker.ID or (raid\_group ~= -1 and player\_list:GetGroupNumber(i) == raid\_group) → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance | MovePC 201, tgt\_x, tgt\_y, tgt\_z, tgt\_h |

## I04719

**priest of doom** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/priest_of_doom.lua)

Empty file. No dialogue inferred.

## I04696

**Priest of Tumagal** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Priest_of_Tumagal.lua)

Empty file. No dialogue inferred.

## I04697

**Prime Executioner Vathoch** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Prime_Executioner_Vathoch.lua)

Empty file. No dialogue inferred.

## I04699

**Punisher of Flame** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Punisher_of_Flame.lua)

Empty file. No dialogue inferred.

## I04698

**Punisher Veshtaq** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Punisher_Veshtaq.lua)

NPC candidates 201455

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 1 |
| event\_death\_complete · - | — | signal The\_Tribunal · 201438, 1 |

## I04700

**Shera Banneth** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Shera_Banneth.lua)

Empty file. No dialogue inferred.

## I04720

**spirit of flame** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/spirit_of_flame.lua)

Empty file. No dialogue inferred.

## I04721

**spirit of suffocation** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/spirit_of_suffocation.lua)

NPC candidates 201474, 201460

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Hanging\_Control · 201448, NPC.NPCTypeID |

## I04701

**Sralm Noramir** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Sralm_Noramir.lua)

Empty file. No dialogue inferred.

## I04702

**The Seventh Hammer** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/The_Seventh_Hammer.lua)

NPC candidates 201074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "tremor", 10 \* 1000 • set\_timer "verdict", 85 \* 1000 |
| event\_timer · 10 | e.timer=="tremor" | stop\_timer "tremor" • CastSpell 1107, NPC.Target.ID • set\_timer "tremor", 150 \* 1000 |
| event\_timer · 10>14>15 | e.timer=="tremor" → npc.valid → npc:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \< 200 | signal #The\_Tribunal · 201077, 1 |
| event\_timer · 20 | e.timer=="verdict" | stop\_timer "verdict" • CastSpell 1108, NPC.Target.ID • set\_timer "verdict", 150 \* 1000 |
| event\_timer · 20>24>25 | e.timer=="verdict" → npc.valid → npc:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \< 200 | signal #The\_Tribunal · 201077, 1 |
| event\_timer · 30 | e.timer=="depop" | depop |
| event\_signal · 37 | e.signal == 999 | AddItem Symbol of Order #48113 · 1 • set\_timer "depop", 2700 \* 1000 |

## I04703

**The shrill** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/The_shrill.lua)

NPC candidates 201504

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/The_shrill.lua#L3) banshees, croon, fills, room • spawn2 wraith\_of\_retribution · 201287, 0, 0, 223, -494, -26, 176 • depop\_with\_timer |

## I04662

**The Tribunal** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201077.lua)

NPC candidates 201077

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | DoAnim 3 |

## I04665

**The Tribunal** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201435.lua)

NPC candidates 201435

**Inputs** · hail / prepared / ready to begin the trial of lashing / what evidence of mavuin / i seek knowledge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 22>23 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("hail") | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201435.lua#L24) \[prepared prepared\] · peircing, prepared, mortal, fixes, dark · question · variable • [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201435.lua#L24) prepared |
| event\_say · 22>26 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("prepared") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201435.lua#L27) \[ready to begin the trial of lashing begin the trial of lashing\] · tormentors, directly, destroy, lashing, protect · hunt, directions · variable • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201435.lua#L27) lashing, begin, ready, trial |
| event\_say · 22>29>30 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("ready to begin the trial of lashing") → lashing\_flag == 0 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201435.lua#L31) begin • spawn2 #Event\_Lashing\_Control · 201449, 0, 0, trial\_x, trial\_y, trial\_z, trial\_h • set\_timer "proximitycheck", 60000 |
| event\_say · 22>29>30>35 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("ready to begin the trial of lashing") → lashing\_flag == 0 → trial\_group ~= nil and trial\_group.valid | MoveGroup MoveGroup trial\_group, NPC.X, NPC.Y, NPC.Z, 75, trial\_x, trial\_y, trial\_z, trial\_h |
| event\_say · 22>29>30>38 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("ready to begin the trial of lashing") → lashing\_flag == 0 → otherwise | MovePC 201, trial\_x, trial\_y, trial\_z, trial\_h |
| event\_say · 22>29>51 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("ready to begin the trial of lashing") → otherwise | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201435.lua#L52) Trial, Lashing, unavilable, currently, sorry |
| event\_say · 22>54>55 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("what evidence of mavuin") → player:HasItem(31960) | [L58 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201435.lua#L58) character, receive, flag • set\_global "pop\_poj\_tribunal", "1", 5, "F" • set\_global "pop\_poj\_lashing", "1", 5, "F" |
| event\_say · 22>60>69>70 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("i seek knowledge") → has\_six == 1 → not player:HasItem(31599) | SummonItem The Mark of Justice #31599 |
| event\_say · 22>60>74 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("i seek knowledge") → has\_six == 0 | [L75 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201435.lua#L75) complete, mortal, trials, done |
| event\_timer · 82 | e.timer == "ejecttimer" | stop\_timer e.timer • despawn\_trial\_mobs despawn\_trial\_mobs • HandleCorpses HandleCorpses trial\_x, trial\_y, trial\_z, 200 • stop\_timer "proximitycheck" |
| event\_timer · 82>87 | e.timer == "ejecttimer" → trial\_group ~= nil and trial\_group.valid | MoveGroup MoveGroup trial\_group, trial\_x, trial\_y, trial\_z, 250, 456, 825, 9, 180, "A mysterious force translocates you." |
| event\_timer · 82>89>91 | e.timer == "ejecttimer" → otherwise → client\_e ~= nil and client\_e.valid | [L93 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201435.lua#L93) translocates, mysterious, force • MovePC 201, 456, 825, 9, 360 |
| event\_timer · 100 | e.timer == "cooldown" | [L110 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201435.lua#L110) Trial, Lashing, Available • stop\_timer e.timer • despawn\_trial\_mobs despawn\_trial\_mobs • stop\_timer "proximitycheck" |
| event\_timer · 112>120 | e.timer == "proximitycheck" → not ProximityCheck(trial\_x, trial\_y, trial\_z, 250) | stop\_timer e.timer • stop\_timer "cooldown" • stop\_timer "ejecttimer" • set\_timer "ejecttimer", 100 • set\_timer "cooldown", 200 |
| event\_signal · 134 | e.signal == 1 | set\_timer "ejecttimer", eject\_timer • set\_timer "cooldown", cooldown\_timer • stop\_timer "proximitycheck" |
| event\_signal · 143 | e.signal == 2 | set\_timer "ejecttimer", fail\_timer • set\_timer "cooldown", fail\_timer • stop\_timer "proximitycheck" • set\_timer "proximitycheck", 10000 |
| MoveGroup · 156>162>165>167 | trial\_group ~= nil → mob\_v ~= nil and mob\_v.valid and mob\_v:IsClient() → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance | MovePC 201, tgt\_x, tgt\_y, tgt\_z, tgt\_h |
| MoveGroup · 156>162>165>167>171 | trial\_group ~= nil → mob\_v ~= nil and mob\_v.valid and mob\_v:IsClient() → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance → msg | [L172 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201435.lua#L172) variable |
| despawn\_trial\_mobs · - | — | depop\_all v |

## I04666

**The Tribunal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua)

NPC candidates 201436

**Inputs** · hail / prepared / begin the trial of hanging / what evidence of mavuin / i seek knowledge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 22>23 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("hail") | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua#L24) \[prepared prepared\] · peircing, prepared, mortal, fixes, dark · question · variable • [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua#L24) prepared |
| event\_say · 22>25 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("prepared") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua#L26) \[begin the trial of hanging begin the trial of hanging\] · Act, suffocation, destroy, hanging, quickly, spirits · hunt · variable • [L26 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua#L26) hanging, begin, trial |
| event\_say · 22>28>29 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("begin the trial of hanging") → hanging\_flag == 0 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua#L30) begin • spawn2 #Event\_Hanging\_Control · 201448, 0, 0, 490, -1094, 73, 360 |
| event\_say · 22>28>29>34 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("begin the trial of hanging") → hanging\_flag == 0 → trial\_group ~= nil and trial\_group.valid | MoveGroup MoveGroup trial\_group, NPC.X, NPC.Y, NPC.Z, 75, 490, -1094, 73, 180 |
| event\_say · 22>28>29>37 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("begin the trial of hanging") → hanging\_flag == 0 → otherwise | MovePC 201, 490, -1094, 73, 360 |
| event\_say · 22>28>47 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("begin the trial of hanging") → otherwise | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua#L48) Trial, Hanging, unavilable, currently, sorry |
| event\_say · 22>50>51 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("what evidence of mavuin") → player:HasItem(31846) | [L54 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua#L54) character, receive, flag • set\_global "pop\_poj\_tribunal", "1", 5, "F" • set\_global "pop\_poj\_hanging", "1", 5, "F" |
| event\_say · 22>56>65>66 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("i seek knowledge") → has\_six == 1 → not player:HasItem(31599) | SummonItem The Mark of Justice #31599 |
| event\_say · 22>56>70 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("i seek knowledge") → has\_six == 0 | [L71 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua#L71) complete, mortal, trials, done |
| event\_timer · 79 | e.timer == "ejecttimer" | stop\_timer e.timer • HandleCorpses HandleCorpses 450, -1120, 72, 120 • stop\_timer "proximitycheck" |
| event\_timer · 79>82 | e.timer == "ejecttimer" → trial\_group ~= nil and trial\_group.valid | MoveGroup MoveGroup trial\_group, 490, -1094, 73, 140, 456, 825, 9, 180 |
| event\_timer · 79>84>86 | e.timer == "ejecttimer" → otherwise → client\_e ~= nil and client\_e.valid | [L88 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua#L88) translocates, mysterious, force • MovePC 201, 456, 825, 9, 360 |
| event\_timer · 96 | e.timer == "cooldown" | [L104 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua#L104) Trial, Hanging, Available • stop\_timer e.timer • stop\_timer "proximitycheck" |
| event\_timer · 106 | e.timer == "proximitycheck" | stop\_timer e.timer |
| event\_timer · 106>115 | e.timer == "proximitycheck" → not ProximityCheck(490, -1094, 73, 120) | stop\_timer "cooldown" • stop\_timer "ejecttimer" • set\_timer "ejecttimer", 100 • set\_timer "cooldown", 200 |
| event\_signal · 127 | e.signal == 1 | set\_timer "ejecttimer", eject\_timer • set\_timer "cooldown", cooldown\_timer |
| event\_signal · 134 | e.signal == 2 | set\_timer "ejecttimer", eject\_timer • set\_timer "cooldown", eject\_timer • set\_timer "proximitycheck", 10000 |
| event\_trade · 147 | Mark of Suffocation #31846 | [L150 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua#L150) character, receive, flag • set\_global "pop\_poj\_tribunal", "1", 5, "F" • set\_global "pop\_poj\_hanging", "1", 5, "F" • SummonItem Mark of Suffocation #31846 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| MoveGroup · 158>164>167>169 | trial\_group ~= nil → mob\_v ~= nil and mob\_v.valid and mob\_v:IsClient() → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance | MovePC 201, tgt\_x, tgt\_y, tgt\_z, tgt\_h |
| MoveGroup · 158>164>167>169>173 | trial\_group ~= nil → mob\_v ~= nil and mob\_v.valid and mob\_v:IsClient() → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance → msg | [L174 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201436.lua#L174) variable |

## I04667

**The Tribunal** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201437.lua)

NPC candidates 201437

**Inputs** · hail / prepared / ready to begin the trial of stoning / what evidence of mavuin / i seek knowledge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 22>23 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("hail") | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201437.lua#L24) \[prepared prepared\] · peircing, prepared, mortal, fixes, dark · question · variable • [L24 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201437.lua#L24) prepared |
| event\_say · 22>26 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("prepared") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201437.lua#L27) \[ready to begin the trial of stoning begin the trial of stoning\] · punishment, prisoners, archers, nothing, stoning · variable • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201437.lua#L27) stoning, begin, ready, trial |
| event\_say · 22>29>30 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("ready to begin the trial of stoning") → stoning\_flag == 0 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201437.lua#L31) begin • spawn2 #Event\_Stoning\_Control · 201451, 0, 0, trial\_x, trial\_y, trial\_z, trial\_h • set\_timer "proximitycheck", 60000 |
| event\_say · 22>29>30>35 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("ready to begin the trial of stoning") → stoning\_flag == 0 → trial\_group ~= nil and trial\_group.valid | MoveGroup MoveGroup trial\_group, NPC.X, NPC.Y, NPC.Z, 75, trial\_x, trial\_y, trial\_z, trial\_h |
| event\_say · 22>29>30>38 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("ready to begin the trial of stoning") → stoning\_flag == 0 → otherwise | MovePC 201, trial\_x, trial\_y, trial\_z, trial\_h |
| event\_say · 22>29>51 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("ready to begin the trial of stoning") → otherwise | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201437.lua#L52) Trial, Stoning, unavilable, currently, sorry |
| event\_say · 22>54>55 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("what evidence of mavuin") → player:HasItem(31845) | [L58 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201437.lua#L58) character, receive, flag • set\_global "pop\_poj\_tribunal", "1", 5, "F" • set\_global "pop\_poj\_stoning", "1", 5, "F" |
| event\_say · 22>61>70>71 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("i seek knowledge") → has\_six == 1 → not player:HasItem(31599) | SummonItem The Mark of Justice #31599 |
| event\_say · 22>61>75 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("i seek knowledge") → has\_six == 0 | [L76 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201437.lua#L76) complete, mortal, trials, done |
| event\_timer · 83 | e.timer == "ejecttimer" | stop\_timer e.timer • despawn\_trial\_mobs despawn\_trial\_mobs • HandleCorpses HandleCorpses trial\_x, trial\_y, trial\_z, 200 • stop\_timer "proximitycheck" |
| event\_timer · 83>88 | e.timer == "ejecttimer" → trial\_group ~= nil and trial\_group.valid | MoveGroup MoveGroup trial\_group, trial\_x, trial\_y, trial\_z, 250, 456, 825, 9, 180, "A mysterious force translocates you." |
| event\_timer · 83>90>92 | e.timer == "ejecttimer" → otherwise → client\_e ~= nil and client\_e.valid | [L94 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201437.lua#L94) translocates, mysterious, force • MovePC 201, 456, 825, 9, 360 |
| event\_timer · 101 | e.timer == "cooldown" | [L111 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201437.lua#L111) Trial, Stoning, Available • stop\_timer e.timer • despawn\_trial\_mobs despawn\_trial\_mobs • stop\_timer "proximitycheck" |
| event\_timer · 113>121 | e.timer == "proximitycheck" → not ProximityCheck(trial\_x, trial\_y, trial\_z, 250) | stop\_timer e.timer • stop\_timer "cooldown" • stop\_timer "ejecttimer" • set\_timer "ejecttimer", 100 • set\_timer "cooldown", 200 |
| event\_signal · 135 | e.signal == 1 | set\_timer "ejecttimer", eject\_timer • set\_timer "cooldown", cooldown\_timer • stop\_timer "proximitycheck" |
| event\_signal · 144 | e.signal == 2 | set\_timer "ejecttimer", fail\_timer • set\_timer "cooldown", fail\_timer • stop\_timer "proximitycheck" • set\_timer "proximitycheck", 10000 |
| MoveGroup · 157>163>166>168 | trial\_group ~= nil → mob\_v ~= nil and mob\_v.valid and mob\_v:IsClient() → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance | MovePC 201, tgt\_x, tgt\_y, tgt\_z, tgt\_h |
| MoveGroup · 157>163>166>168>172 | trial\_group ~= nil → mob\_v ~= nil and mob\_v.valid and mob\_v:IsClient() → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance → msg | [L173 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201437.lua#L173) variable |
| despawn\_trial\_mobs · - | — | depop\_all v |

## I04668

**The Tribunal** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201438.lua)

NPC candidates 201438

**Inputs** · hail / prepared / ready to begin the trial of torture / what evidence of mavuin / i seek knowledge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 17>18 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("hail") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201438.lua#L19) \[prepared prepared\] · peircing, prepared, mortal, fixes, dark · question · variable • [L19 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201438.lua#L19) prepared |
| event\_say · 17>21 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("prepared") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201438.lua#L22) \[ready to begin the trial of torture begin the trial of torture\] · prisoners, overcome, quickly, success, torment · hunt, directions · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201438.lua#L22) torture, begin, ready, trial |
| event\_say · 17>24>25 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("ready to begin the trial of torture") → torture\_flag == 0 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201438.lua#L26) begin • spawn2 #Event\_Torture\_Control · 201450, 0, 0, 878, -1128, 58, 360 • set\_timer "proximitycheck", 60000 |
| event\_say · 17>24>25>30 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("ready to begin the trial of torture") → torture\_flag == 0 → trial\_group ~= nil and trial\_group.valid | MoveGroup MoveGroup trial\_group, NPC.X, NPC.Y, NPC.Z, 75, 729, -1119, 88, 64 |
| event\_say · 17>24>25>33 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("ready to begin the trial of torture") → torture\_flag == 0 → otherwise | MovePC 201, 729, -1119, 88, 128 |
| event\_say · 17>24>46 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("ready to begin the trial of torture") → otherwise | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201438.lua#L47) Trial, Torture, unavilable, currently, sorry |
| event\_say · 17>49>50 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("what evidence of mavuin") → player:HasItem(31844) | [L53 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201438.lua#L53) character, receive, flag • set\_global "pop\_poj\_tribunal", "1", 5, "F" • set\_global "pop\_poj\_torture", "1", 5, "F" |
| event\_say · 17>55>64>65 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("i seek knowledge") → has\_six == 1 → not player:HasItem(31599) | SummonItem The Mark of Justice #31599 |
| event\_say · 17>55>69 | qglobals\["pop\_poj\_mavuin"\] ~= nil → e.message:findi("i seek knowledge") → has\_six == 0 | [L70 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201438.lua#L70) complete, mortal, trials, done |
| event\_timer · 77 | e.timer == "ejecttimer" | stop\_timer e.timer • despawn\_trial\_mobs despawn\_trial\_mobs • HandleCorpses HandleCorpses 772, -1148, 76, 175 • stop\_timer "proximitycheck" |
| event\_timer · 77>82 | e.timer == "ejecttimer" → trial\_group ~= nil and trial\_group.valid | MoveGroup MoveGroup trial\_group, 772, -1148, 76, 175, 456, 825, 9, 180, "A mysterious force translocates you." |
| event\_timer · 77>84>86 | e.timer == "ejecttimer" → otherwise → client\_e ~= nil and client\_e.valid | [L88 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201438.lua#L88) translocates, mysterious, force • MovePC 201, 456, 825, 9, 360 |
| event\_timer · 95 | e.timer == "cooldown" | [L105 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201438.lua#L105) Trial, Torture, Available • stop\_timer e.timer • despawn\_trial\_mobs despawn\_trial\_mobs • stop\_timer "proximitycheck" |
| event\_timer · 107>115 | e.timer == "proximitycheck" → not ProximityCheck(772, -1148, 76, 175) | stop\_timer e.timer • set\_timer "ejecttimer", 100 • set\_timer "cooldown", 200 |
| event\_signal · 128 | e.signal == 1 | set\_timer "ejecttimer", eject\_timer • set\_timer "cooldown", cooldown\_timer • stop\_timer "proximitycheck" |
| event\_signal · 137 | e.signal == 2 | set\_timer "ejecttimer", eject\_timer • set\_timer "cooldown", eject\_timer • set\_timer "proximitycheck", 10000 |
| MoveGroup · 149>155>158>160 | trial\_group ~= nil → mob\_v ~= nil and mob\_v.valid and mob\_v:IsClient() → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance | MovePC 201, tgt\_x, tgt\_y, tgt\_z, tgt\_h |
| MoveGroup · 149>155>158>160>164 | trial\_group ~= nil → mob\_v ~= nil and mob\_v.valid and mob\_v:IsClient() → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance → msg | [L165 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/201438.lua#L165) variable |
| despawn\_trial\_mobs · - | — | depop\_all v |

## I04722

**tormented wraith** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/tormented_wraith.lua)

Empty file. No dialogue inferred.

## I04723

**wraith of agony** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/wraith_of_agony.lua)

NPC candidates 201452

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | signal #Event\_Torture\_Control · 201450, 8 |
| event\_death\_complete · - | — | signal #Event\_Torture\_Control · 201450, 8 |

## I04724

**wraith of retribution** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/wraith_of_retribution.lua)

NPC candidates 201287

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 120 \* 1000 |
| event\_timer · 7 | e.timer == 'depop' | stop\_timer 'depop' • depop |

## I04704

**Yurae Zhaleem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Yurae_Zhaleem.lua)

NPC candidates 201498

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Event\_Stoning\_Control · 201451, 1 |

## I04705

**Zadyr Moralin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Zadyr_Moralin.lua)

Empty file. No dialogue inferred.

## I04706

**Zenoux** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/pojustice/Zenoux.lua)

Empty file. No dialogue inferred.

