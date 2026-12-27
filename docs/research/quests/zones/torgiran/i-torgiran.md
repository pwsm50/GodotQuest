# torgiran · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Broken Skull bloodguard](#i07311) · [a Broken Skull deathguard](#i07312) · [a Broken Skull dreadguard](#i07313) · [a crazed miner](#i07301) · [a crazed miner](#i07302) · [a luggald abomination](#i07314) · [a luggald arcanist](#i07315) · [a luggald occultist](#i07316) · [a luggald reaver](#i07317) · [a resistance miner](#i07318) · [a water spirit](#i07319) · [An ancient spirit](#i07306) · [Captain Flang](#i07296) · [Captain Lkai](#i07297) · [Captain Lung](#i07298) · [Captain Nago](#i07299) · [Gandak Whisperwind](#i07307) · [Overlord Ngrub Brokenskull](#i07308) · [overlord trigger](#i07303) · [Overseer Wrank](#i07300) · [player](#i07320) · [Taskmaster Lugald Brokenskull](#i07309) · [the Crazed Halfling Lunatic](#i07304) · [The room](#i07310) · [wrank trigger](#i07305)

## I07311

**a Broken Skull bloodguard** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_Broken_Skull_bloodguard.lua)

NPC candidates 226069, 226073, 226001, 226077, 226000, 226061, 226093, 226031, 226074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 46864 or NPC.Sp2 == 282503 | signal The\_room · 226211, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 282505 | signal #overlord\_trigger · 226204, 1 |

## I07312

**a Broken Skull deathguard** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_Broken_Skull_deathguard.lua)

NPC candidates 226025, 226027, 226079, 226030, 226026, 226029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 282505 | signal #overlord\_trigger · 226204, 1 |

## I07313

**a Broken Skull dreadguard** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_Broken_Skull_dreadguard.lua)

Empty file. No dialogue inferred.

## I07301

**a crazed miner** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/%2523a_crazed_miner.lua)

Empty file. No dialogue inferred.

## I07302

**a crazed miner** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/%2523a_crazed_miner_.lua)

Empty file. No dialogue inferred.

## I07314

**a luggald abomination** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_luggald_abomination.lua)

NPC candidates 226051, 226056, 226054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 29975 or NPC.Sp2 == 29976 or NPC.Sp2 == 29977 or NPC.Sp2 == 29978 | signal An\_ancient\_spirit · 226213, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 282505 | signal #overlord\_trigger · 226204, 1 |
| event\_death\_complete · 8 | NPC.Sp2 == 46865 or NPC.Sp2 == 29967 or NPC.Sp2 == 46868 or NPC.Sp2 == 29968 or NPC.Sp2 == 46869 | signal A\_hate · 226218, 1 |

## I07315

**a luggald arcanist** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_luggald_arcanist.lua)

NPC candidates 226057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 282505 | signal #overlord\_trigger · 226204, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 46865 or NPC.Sp2 == 29967 or NPC.Sp2 == 46868 or NPC.Sp2 == 29968 or NPC.Sp2 == 46869 | signal A\_hate · 226218, 1 |

## I07316

**a luggald occultist** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_luggald_occultist.lua)

NPC candidates 226052, 226055, 226053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 29975 or NPC.Sp2 == 29976 or NPC.Sp2 == 29977 or NPC.Sp2 == 29978 | signal An\_ancient\_spirit · 226213, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 46865 or NPC.Sp2 == 29967 or NPC.Sp2 == 46868 or NPC.Sp2 == 29968 or NPC.Sp2 == 46869 | signal A\_hate · 226218, 1 |

## I07317

**a luggald reaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_luggald_reaver.lua)

NPC candidates 226050, 226080, 226062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 29975 or NPC.Sp2 == 29976 or NPC.Sp2 == 29977 or NPC.Sp2 == 29978 | signal An\_ancient\_spirit · 226213, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 282505 | signal #overlord\_trigger · 226204, 1 |

## I07318

**a resistance miner** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_resistance_miner.lua)

Empty file. No dialogue inferred.

## I07319

**a water spirit** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_water_spirit.lua)

NPC candidates 226212

**Inputs** · hail / frenzy / berserk / fury / rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 600 \* 1000 |
| event\_timer · 6 | e.timer == 'depop' | depop |
| event\_say · 13 | e.message:findi("hail") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_water_spirit.lua#L14) forewarned, creatures, fearsome, powerful, berserk · conflict, question |
| event\_say · 15 | e.message:findi("frenzy") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_water_spirit.lua#L16) creature, frenzied, summoned, glowing, magical · standing • unique\_spawn a\_frenzied\_luggald\_abomination · 226214, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_say · 19 | e.message:findi("berserk") | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_water_spirit.lua#L20) creature, summoned, berserk, glowing, magical · standing • unique\_spawn a\_berserk\_luggald\_abomination · 226215, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_say · 23 | e.message:findi("fury") | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_water_spirit.lua#L24) creature, summoned, furious, glowing, magical · standing • unique\_spawn a\_furious\_luggald\_abomination · 226216, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_say · 27 | e.message:findi("rage") | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/a_water_spirit.lua#L28) creature, summoned, enraged, glowing, magical · standing • unique\_spawn an\_enraged\_luggald\_abomination · 226217, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |

## I07306

**An ancient spirit** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/An_ancient_spirit.lua)

NPC candidates 226213

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 11 | wave\_counter == 5 | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/An_ancient_spirit.lua#L12) glowing, magical, stands, power, pool • unique\_spawn a\_water\_spirit · 226212, 0, 0, -726, 1448, -73, 131 • depop\_with\_timer |

## I07296

**Captain Flang** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/%2523Captain_Flang.lua)

Empty file. No dialogue inferred.

## I07297

**Captain Lkai** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/%2523Captain_Lkai.lua)

Empty file. No dialogue inferred.

## I07298

**Captain Lung** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/%2523Captain_Lung.lua)

Empty file. No dialogue inferred.

## I07299

**Captain Nago** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/%2523Captain_Nago.lua)

Empty file. No dialogue inferred.

## I07307

**Gandak Whisperwind** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/Gandak_Whisperwind.lua)

Empty file. No dialogue inferred.

## I07308

**Overlord Ngrub Brokenskull** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/Overlord_Ngrub_Brokenskull.lua)

NPC candidates 226206

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 3600 \* 1000 |
| event\_timer · 6 | e.timer == 'depop' | stop\_timer 'depop' • unique\_spawn #Taskmaster\_Luga · 226072, 0, 0, -1276, 1085, -141.62, 0 • unique\_spawn #Overlord\_Ngrub · 226071, 0, 0, -1316, 1073, -144.1, 0 • depop |
| event\_death\_complete · - | — | depop\_with\_timer 226204 |

## I07303

**overlord trigger** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/%2523overlord_trigger.lua)

NPC candidates 226204

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'event', 6 \* 1000 |
| event\_timer · 9 | e.timer == 'event' | stop\_timer 'event' • unique\_spawn #Taskmaster\_Luga · 226072, 0, 0, -1276, 1085, -141.62, 0 • unique\_spawn #Overlord\_Ngrub · 226071, 0, 0, -1316, 1073, -144.1, 0 |
| event\_signal · 17>19 | e.signal == 1 → wave\_counter == 21 and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(226207) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(226206) | unique\_spawn Taskmaster\_Lugald\_Brokenskull · 226207, 0, 0, -1276, 1085, -141.62, 0 • depop 226072 |

## I07300

**Overseer Wrank** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/%2523Overseer_Wrank.lua)

Empty file. No dialogue inferred.

## I07320

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>4 | NPC:Class() == "Ranger" and e.item.ID == 62631 and e.corpse.NPCTypeID == 226193 → qglobals\["ranger\_epic15\_pre"\] == "7" | set\_global "ranger\_epic15\_pre", "8", 5, "F" |

## I07309

**Taskmaster Lugald Brokenskull** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/Taskmaster_Lugald_Brokenskull.lua)

NPC candidates 226207

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn Overlord\_Ngrub\_Brokenskull · 226206, 0, 0, -1316, 1073, -144.1, 0 |
| event\_death\_complete · - | — | depop 226071 |

## I07304

**the Crazed Halfling Lunatic** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/%2523the_Crazed_Halfling_Lunatic.lua)

Empty file. No dialogue inferred.

## I07310

**The room** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/The_room.lua)

NPC candidates 226211

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 11 | wave\_counter == 25 | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/The_room.lua#L12) filled, grunts, trolls, hard, work • spawn2 a\_Broken\_Skull\_hoarder · 226210, 0, 0, -422, 1748, -49, 264 • spawn2 a\_Broken\_Skull\_hoarder · 226210, 0, 0, -518, 1728, -49, 132 • spawn2 eq.ChooseRandom(226210,226208), 0, 0, -456, 1770, -49, 272 • depop\_with\_timer |

## I07305

**wrank trigger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/torgiran/%2523wrank_trigger.lua)

Empty file. No dialogue inferred.

