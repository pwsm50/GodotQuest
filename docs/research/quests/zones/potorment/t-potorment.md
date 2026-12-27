# Torment, the Plane of Pain · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A blurry image](#t03276) · [A cloudy image](#t03277) · [A construct seedling](#t03278) · [A faint rattle](#t03279) · [A Horrifying Vision](#t03274) · [a minion of Maareq](#t03300) · [A parylyx hatchling](#t03280) · [A parylyx hookcaster](#t03281) · [A parylyx limb binder](#t03282) · [A parylyx painweaver](#t03283) · [A parylyx widow](#t03284) · [A Planar Projection](#t03275) · [a summoned servant](#t03301) · [a twisted spirit](#t03302) · [A warm](#t03285) · [An acidic mist](#t03287) · [An Unimaginable Horror](#t03286) · [An unseen entity](#t03288) · [Argan Milek](#t03271) · [Argan Milek](#t03289) · [Baraguj Szuul](#t03272) · [Maareq the Prophet](#t03290) · [Salczek the Fleshgrinder](#t03291) · [Saryrn](#t03292) · [Something dark](#t03293) · [Sorrowsong](#t03294) · [The Acolyte of Affliction](#t03295) · [The Keeper of Sorrows](#t03296) · [The shadows](#t03297) · [Tylis Newleaf](#t03273) · [Tylis Newleaf](#t03298) · [You hear](#t03299)

## T03276

**A blurry image** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_blurry_image.lua)

NPC candidates 207000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | spawn2 A\_shadow · 207304, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_combat · - | — | depop\_with\_timer |

## T03277

**A cloudy image** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_cloudy_image.lua)

NPC candidates 207048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | spawn2 A\_shadow · 207304, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_combat · - | — | depop\_with\_timer |

## T03278

**A construct seedling** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_construct_seedling.lua)

NPC candidates 207295

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 100000 |
| event\_spawn · - | — | set\_timer "move", 1 |
| event\_timer · 8 | e.timer == "move" and not NPC:IsEngaged() | set\_timer "move", 6000 • MoveTo boss.X, boss.Y, boss.Z - 5.5, -1, true |
| event\_timer · 8>12 | e.timer == "move" and not NPC:IsEngaged() → not boss or not boss.valid | depop |
| event\_timer · 17 | e.timer == "depop" | depop |

## T03279

**A faint rattle** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_faint_rattle.lua)

NPC candidates 207062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_faint_rattle.lua#L2) attention, movement, chains, sudden, above |
| event\_combat · - | — | spawn2 A\_parylyx\_hatchling · 207299, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_combat · - | — | depop\_with\_timer |

## T03274

**A Horrifying Vision** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_Horrifying_Vision.lua)

NPC candidates 207047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Argan\_Milek · 207322, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T03300

**a minion of Maareq** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/a_minion_of_Maareq.lua)

NPC candidates 207297

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check", 1000 |
| event\_timer · 9 | not boss or not boss.valid | depop |
| event\_timer · 13>14 | e.timer == "check" → NPC:CalculateDistance(boss.X, boss.Y, boss.Z) \< 10 | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/a_minion_of_Maareq.lua#L16) Maareq's, absorbed, adheres, quickly, flesh • signal Maareq\_the\_Prophet · 207004, 1 • depop |
| event\_timer · 20 | e.timer == "move" | MoveTo boss.X, boss.Y, boss.Z, -1, true |

## T03280

**A parylyx hatchling** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_parylyx_hatchling.lua)

NPC candidates 207299

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T03281

**A parylyx hookcaster** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_parylyx_hookcaster.lua)

NPC candidates 207300

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T03282

**A parylyx limb binder** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_parylyx_limb_binder.lua)

NPC candidates 207301

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T03283

**A parylyx painweaver** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_parylyx_painweaver.lua)

NPC candidates 207302

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T03284

**A parylyx widow** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_parylyx_widow.lua)

NPC candidates 207320

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T03275

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_Planar_Projection.lua)

NPC candidates 200269, 205156, 207317, 208207, 212420, 214322, 214323, 214324, 218398, 220025, 221042

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 50 | e.timer == "depop" | depop |
| event\_say · 58>60>62 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT and not qglobals.saryrn and not qglobals.cipher → qglobals.tylis and qglobals.tylis == "2" | [L64 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_Planar_Projection.lua#L64) Planar, Projection's, Saryrn, Suddenly, unintelligible, knowledge, sensation, terrible, thoughts • [L66 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_Planar_Projection.lua#L66) character, received, flag • set\_global "saryrn", "1", 5, "F" |
| event\_say · 58>60>62>69 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT and not qglobals.saryrn and not qglobals.cipher → qglobals.tylis and qglobals.tylis == "2" → qglobals.cl\_saryrn | delete\_global "cl\_saryrn" |
| event\_say · 58>60>73 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT and not qglobals.saryrn and not qglobals.cipher → not qglobals.cl\_saryrn | [L74 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_Planar_Projection.lua#L74) Planar, Projection, Saryrn, existence, impressed, grateful, flicker, death · conflict • [L76 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_Planar_Projection.lua#L76) checklist, received, flag • set\_global "cl\_saryrn", "1", 5, "F" |

## T03301

**a summoned servant** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/a_summoned_servant.lua)

NPC candidates 207306

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T03302

**a twisted spirit** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/a_twisted_spirit.lua)

NPC candidates 207308

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## T03285

**A warm** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_warm.lua)

NPC candidates 207278

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/A_warm.lua#L2) substance, absorbed, hungrily, surface, settle |
| event\_combat · - | — | depop\_with\_timer |

## T03287

**An acidic mist** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/An_acidic_mist.lua)

NPC candidates 207061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/An_acidic_mist.lua#L2) surround, squirts, porous, walls |
| event\_combat · - | — | depop\_with\_timer |

## T03286

**An Unimaginable Horror** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/An_Unimaginable_Horror.lua)

NPC candidates 207031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | depop\_with\_timer 207028 |
| event\_death · - | — | unique\_spawn #Baraguj\_Szuul · 207319, 0, 0, 5, -1041, -26.25, 0 |
| event\_death · - | — | spawn2 An\_unseen\_entity · 207321, 0, 0, -805, 962, -1644, 0 |

## T03288

**An unseen entity** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/An_unseen_entity.lua)

NPC candidates 207321

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2000000 |
| event\_timer · - | — | depop |
| event\_combat · 10 | e.joined | CastSpell 1133, player.ID |

## T03271

**Argan Milek** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/%23Argan_Milek.lua)

NPC candidates 207309

**Inputs** · hail / suffering / here to aid you / save \| memories

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 3 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(207047) | depop\_with\_timer |
| event\_say · 10 | e.message:findi("hail") | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/%23Argan_Milek.lua#L11) Back, ascertain, suffering, clutches, location, current · standing, question |
| event\_say · 13 | e.message:findi("suffering") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/%23Argan_Milek.lua#L14) question |
| event\_say · 16 | e.message:findi("here to aid you") | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/%23Argan_Milek.lua#L17) Foul, Mistress, loathsome, memories, relieved, replaced, distant · question |
| event\_say · 19 | e.message:findi("save") and e.message:findi("memories") | CastSpell 1135, player.ID |

## T03289

**Argan Milek** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Argan_Milek.lua)

NPC candidates 207309

**Inputs** · hail / information / saryrn / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · - | — | depop |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Argan_Milek.lua#L12) Friends, Druzzil, information, returned, chaotic, afraid, canvas · request, directions, gratitude, standing |
| event\_say · 14 | e.message:findi("information") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Argan_Milek.lua#L15) While, Druzzil, Saryrn's, Citadel, Saryrn, inscription, creatures, depicted, distinct, spitting |
| event\_say · 17 | e.message:findi("saryrn") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Argan_Milek.lua#L18) Druzzil, Saryrn, Seek, Avatars, transforming, dissolving, inception, entities, insanity · request, directions, standing, question |
| event\_say · 20 | e.message:findi("ready") | MovePC 207, -257, 1711, -481, 0 |

## T03272

**Baraguj Szuul** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/%23Baraguj_Szuul.lua)

NPC candidates 207028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 43200000 |
| event\_timer · - | — | depop |

## T03290

**Maareq the Prophet** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Maareq_the_Prophet.lua)

NPC candidates 207004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 10 | e.joined | set\_timer "minion", 5000 • stop\_timer "revert" |
| event\_combat · 13 | otherwise | stop\_timer "minion" • stop\_timer "upgrade" |
| event\_combat · 13>16 | otherwise → state \> 0 | set\_timer "revert", 480000 |
| event\_timer · 24 | e.timer == "minion" | spawn2 a\_minion\_of\_Maareq · 207297, 0, 0, -25, 0, 451, 128 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true |
| event\_timer · 37 | e.timer == "upgrade" | stop\_timer e.timer |
| event\_timer · 37>40 | e.timer == "upgrade" → state == 0 | [L41 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Maareq_the_Prophet.lua#L41) creatures, beneath, exposed, screams, surface • [L42 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Maareq_the_Prophet.lua#L42) Saryrn, fulfilled, fruition, obedient, prophecy, forward |
| event\_timer · 37>47 | e.timer == "upgrade" → state == 1 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Maareq_the_Prophet.lua#L48) inevitable, dripping, prolongs, properly, assault · request • [L49 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Maareq_the_Prophet.lua#L49) Every, reverberates, throughout, violently, horrific, surface • SetRace 281 • SetGender 2 |
| event\_timer · 37>58 | e.timer == "upgrade" → state == 2 | [L59 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Maareq_the_Prophet.lua#L59) dramatically, increases, ferocity, radiates, attacks |
| event\_timer · 65 | e.timer == "revert" | stop\_timer e.timer • SetRace 1 • SetGender 0 |
| event\_signal · 81>84 | e.signal == 1 → (state \< 3 and power \>= 40) or (state \< 2 and power \>=20) or (state == 0 and power \>= 10) | set\_timer "upgrade", 3000 |
| event\_death\_complete · - | — | depop\_all 207297 |

## T03291

**Salczek the Fleshgrinder** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Salczek_the_Fleshgrinder.lua)

NPC candidates 207027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |

## T03292

**Saryrn** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Saryrn.lua)

NPC candidates 207001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Spawn · 23 | spawns\[i\] == 0 or not elist:GetMob(spawns\[i\]).valid | spawn2 eq.ChooseRandom(207023, 207284, 207024, 207291), 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| Despawn · 35>39 | spawns\[i\] ~= 0 → npc.valid and npc.ID == spawns\[i\] | Depop |
| event\_spawn · - | — | SetTimer 1 |
| event\_spawn · - | — | set\_next\_hp\_event HP\_EVENTS\[event\] |
| event\_combat · 56 | e.joined | stop\_timer "checkup" • set\_timer "bounds", 5000 |
| event\_combat · 59 | otherwise | set\_timer "checkhp", 5000 • stop\_timer "bounds" • Despawn Despawn |
| event\_timer · 69>71 | e.timer == "bounds" → NPC.Z \< 575 | CastSpell 3230, NPC.ID |
| event\_timer · 76>78 | e.timer == "checkhp" → NPC.HPRatio == 100 | stop\_timer e.timer • signal Sorrowsong · SORROWSONG\_TYPEID, 3 • set\_next\_hp\_event HP\_EVENTS\[event\] |
| event\_hp · 91 | HP\_EVENTS\[event\] | set\_next\_hp\_event HP\_EVENTS\[event\] |
| event\_hp · 95 | e.hp\_event == 99 | [L96 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Saryrn.lua#L96) Sorrowsong, wretches, enjoy, sing, stay · question • signal Sorrowsong · SORROWSONG\_TYPEID, 1 • Spawn Spawn |
| event\_hp · 101 | e.hp\_event == 25 | [L102 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Saryrn.lua#L102) Sorrowsong, challenge, mortals, proving, attack, filth · conflict • signal Sorrowsong · SORROWSONG\_TYPEID, 2 |
| event\_hp · - | — | spawn2 eq.ChooseRandom(207306, 207308), 0, 0, math.random(-30, 30), math.random(-105, -55), 580, 0 |
| event\_death\_complete · - | — | Despawn Despawn |
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | signal A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, e.killer.ID |

## T03293

**Something dark** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Something_dark.lua)

NPC candidates 207063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Something_dark.lua#L2) metallic, drops, mist |
| event\_combat · - | — | spawn2 eq.ChooseRandom(207302, 207301), 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_combat · - | — | depop\_with\_timer |

## T03294

**Sorrowsong** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Sorrowsong.lua)

NPC candidates 207052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | set\_timer "move", 10000 • CastSpell 3011, NPC.ID • set\_timer "song", 5000 |
| event\_signal · 10 | e.signal == 2 | stop\_timer "move" |
| event\_signal · 10>18 | e.signal == 2 → boss and boss.valid | MoveTo boss.X, boss.Y, boss.Z, -1, true |
| event\_signal · 22 | e.signal == 3 | stop\_timer "move" • MoveTo 1, -1, 580, 128, true |
| event\_timer · 35>37 | e.timer == "move" → loc == 1 | set\_timer "move", 20000 • MoveTo -62, -134, 580, 0, true |
| event\_timer · 35>41 | e.timer == "move" → loc == 2 | set\_timer "move", 20000 • MoveTo 64, -167, 580, 0, true |
| event\_timer · 35>45 | e.timer == "move" → otherwise | set\_timer "move", 25000 • MoveTo 1, -1, 580, 128, true |
| event\_timer · 51 | e.timer == "song" | stop\_timer e.timer • CastSpell 3011, NPC.ID |
| event\_waypoint\_arrive · 58 | not NPC:IsEngaged() | CastSpell 3011, NPC.ID • set\_timer "song", 5000 |
| event\_combat · 65 | not e.joined | MoveTo 1, -1, 580, 128, true |

## T03295

**The Acolyte of Affliction** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/The_Acolyte_of_Affliction.lua)

NPC candidates 207003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "adds", 50000 |
| event\_combat · 4 | otherwise | stop\_timer "adds" |
| event\_timer · 11 | e.timer == "adds" | spawn2 A\_construct\_seedling · 207295, 0, 0, math.random(-32, 32), math.random(-175, -153), 194, 0 |
| event\_death\_complete · - | — | depop\_all 207295 |

## T03296

**The Keeper of Sorrows** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/The_Keeper_of_Sorrows.lua)

NPC candidates 207015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | depop\_with\_timer 207014 |
| event\_death\_complete · - | — | spawn2 #Tylis\_Newleaf · 207318, 0, 0, -176, 368, -764.8, 0 |

## T03297

**The shadows** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/The_shadows.lua)

NPC candidates 207060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/The_shadows.lua#L2) activity, erupt |
| event\_combat · - | — | spawn2 A\_parylyx\_widow · typeid, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_combat · - | — | depop\_with\_timer |

## T03273

**Tylis Newleaf** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/%23Tylis_Newleaf.lua)

NPC candidates 207014

**Inputs** · hail / ready to return

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 9 | e.timer == "depop" | depop |
| event\_say · 17>19 | e.message:findi("hail") → qglobals.tylis | [L21 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/%23Tylis_Newleaf.lua#L21) Tylis, Newleaf, yourselves, efforts, friends, suggest, blades · request, gratitude |
| event\_say · 17>19>23 | e.message:findi("hail") → qglobals.tylis → qglobals.tylis == "1" and flags \<= FLAG\_LIMIT | [L25 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/%23Tylis_Newleaf.lua#L25) character, received, flag • set\_global "tylis", "2", 5, "F" |
| event\_say · 17>19>29 | e.message:findi("hail") → qglobals.tylis → qglobals.cl\_keeper | delete\_global "cl\_keeper" |
| event\_say · 17>33>35 | e.message:findi("hail") → not qglobals.cl\_keeper → flags \<= FLAG\_LIMIT | [L36 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/%23Tylis_Newleaf.lua#L36) \[ready to return\] · Tylis, Newleaf, However, recognize, stranger, claimed, efforts, torment · request, gratitude, standing • [L38 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/%23Tylis_Newleaf.lua#L38) checklist, received, flag • set\_global "cl\_keeper", "1", 5, "F" |
| event\_say · 43 | e.message:findi("ready to return") | CastSpell 1136, player.ID |

## T03298

**Tylis Newleaf** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Tylis_Newleaf.lua)

NPC candidates 207014

**Inputs** · hail / will assist you / we are ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 40 | e.message:findi("hail") | [L42 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Tylis_Newleaf.lua#L42) struggles, doesn't, shadows, torment, whisper · question |
| event\_say · 44>49>51 | otherwise → e.message:findi("will assist you") → qglobals.tylis and RaidHasKey(player) | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Tylis_Newleaf.lua#L52) channel, energy, ready, pain |
| event\_say · 44>57>59 | otherwise → e.message:findi("we are ready") → qglobals.tylis and RaidHasKey(player) | CastSpell 1134, player.ID |
| event\_say · 44>66 | otherwise → noflag | [L67 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/Tylis_Newleaf.lua#L67) Tylis, Newleaf, Fahlia, undertaking, companion, yourself, anguish, possess · directions |

## T03299

**You hear** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/You_hear.lua)

NPC candidates 207280

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potorment/You_hear.lua#L2) traveling, darkness, prevents, another, extends |
| event\_combat · - | — | depop\_with\_timer |

