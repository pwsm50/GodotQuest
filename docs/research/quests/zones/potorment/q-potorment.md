# Torment, the Plane of Pain · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A blurry image](#q03516) · [A cloudy image](#q03517) · [A construct seedling](#q03518) · [A faint rattle](#q03519) · [A Horrifying Vision](#q03514) · [a minion of Maareq](#q03541) · [A parylyx hatchling](#q03520) · [A parylyx hookcaster](#q03521) · [A parylyx limb binder](#q03522) · [A parylyx painweaver](#q03523) · [A parylyx widow](#q03524) · [A Planar Projection](#q03515) · [a summoned servant](#q03542) · [a twisted spirit](#q03543) · [A warm](#q03525) · [An acidic mist](#q03527) · [An Unimaginable Horror](#q03526) · [An unseen entity](#q03528) · [Argan Milek](#q03511) · [Argan Milek](#q03529) · [Baraguj Szuul](#q03512) · [Baraguj Szuul](#q03530) · [Maareq the Prophet](#q03531) · [Salczek the Fleshgrinder](#q03532) · [Saryrn](#q03533) · [Something dark](#q03534) · [Sorrowsong](#q03535) · [The Acolyte of Affliction](#q03536) · [The Keeper of Sorrows](#q03537) · [The shadows](#q03538) · [Tylis Newleaf](#q03513) · [Tylis Newleaf](#q03539) · [You hear](#q03540)

## Q03516

**A blurry image** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_blurry_image.lua)

NPC candidates 207000

Source text matches [T03276](../../zones/potorment/t-potorment.md#t03276). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03517

**A cloudy image** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_cloudy_image.lua)

NPC candidates 207048

Source text matches [T03277](../../zones/potorment/t-potorment.md#t03277). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03518

**A construct seedling** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_construct_seedling.lua)

NPC candidates 207295

Source text matches [T03278](../../zones/potorment/t-potorment.md#t03278). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03519

**A faint rattle** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_faint_rattle.lua)

NPC candidates 207062

Source text matches [T03279](../../zones/potorment/t-potorment.md#t03279). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03514

**A Horrifying Vision** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_Horrifying_Vision.lua)

NPC candidates 207047

Source text matches [T03274](../../zones/potorment/t-potorment.md#t03274). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03541

**a minion of Maareq** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/a_minion_of_Maareq.lua)

NPC candidates 207297

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check", 1000 |
| event\_timer · 9 | not boss or not boss.valid | depop |
| event\_timer · 14>15 | e.timer == "check" → NPC:CalculateDistance(boss.X, boss.Y, boss.Z) \< 10 | [L17 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/a_minion_of_Maareq.lua#L17) Maareq's, absorbed, adheres, quickly, flesh • signal Maareq\_the\_Prophet · 207004, 1 • depop |
| event\_timer · 21 | e.timer == "move" | MoveTo boss.X, boss.Y, boss.Z, -1, true |

## Q03520

**A parylyx hatchling** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_parylyx_hatchling.lua)

NPC candidates 207299

Source text matches [T03280](../../zones/potorment/t-potorment.md#t03280). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03521

**A parylyx hookcaster** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_parylyx_hookcaster.lua)

NPC candidates 207300

Source text matches [T03281](../../zones/potorment/t-potorment.md#t03281). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03522

**A parylyx limb binder** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_parylyx_limb_binder.lua)

NPC candidates 207301

Source text matches [T03282](../../zones/potorment/t-potorment.md#t03282). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03523

**A parylyx painweaver** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_parylyx_painweaver.lua)

NPC candidates 207302

Source text matches [T03283](../../zones/potorment/t-potorment.md#t03283). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03524

**A parylyx widow** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_parylyx_widow.lua)

NPC candidates 207320

Source text matches [T03284](../../zones/potorment/t-potorment.md#t03284). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03515

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_Planar_Projection.lua)

NPC candidates 205156, 221042, 208207, 200269, 214322, 214323, 214324, 220025, 207317, 212420, 218398

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · 17 | e.timer == "depop" | depop |
| event\_say · 27>29>32 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT and not qglobals.saryrn and not qglobals.cipher → qglobals.tylis == "1" or qglobals.tylis == "2" | [L34 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_Planar_Projection.lua#L34) Planar, Projection's, Saryrn, Suddenly, unintelligible, knowledge, sensation, terrible, thoughts • [L36 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_Planar_Projection.lua#L36) character, received, flag • set\_global "saryrn", "1", 5, "F" |
| event\_say · 27>29>32>39 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT and not qglobals.saryrn and not qglobals.cipher → qglobals.tylis == "1" or qglobals.tylis == "2" → qglobals.cl\_saryrn | delete\_global "cl\_saryrn" |
| event\_say · 27>29>43 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") and flags \< FLAG\_LIMIT and not qglobals.saryrn and not qglobals.cipher → not qglobals.cl\_saryrn | [L44 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_Planar_Projection.lua#L44) Planar, Projection, Saryrn, existence, impressed, grateful, flicker, death · conflict • [L46 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_Planar_Projection.lua#L46) checklist, received, flag • set\_global "cl\_saryrn", "1", 5, "F" |

## Q03542

**a summoned servant** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/a_summoned_servant.lua)

NPC candidates 207306

Source text matches [T03301](../../zones/potorment/t-potorment.md#t03301). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03543

**a twisted spirit** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/a_twisted_spirit.lua)

NPC candidates 207308

Source text matches [T03302](../../zones/potorment/t-potorment.md#t03302). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03525

**A warm** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/A_warm.lua)

NPC candidates 207278

Source text matches [T03285](../../zones/potorment/t-potorment.md#t03285). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03527

**An acidic mist** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/An_acidic_mist.lua)

NPC candidates 207061

Source text matches [T03287](../../zones/potorment/t-potorment.md#t03287). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03526

**An Unimaginable Horror** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/An_Unimaginable_Horror.lua)

NPC candidates 207031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | depop\_with\_timer 207028 |
| event\_death · - | — | unique\_spawn #Baraguj\_Szuul · 207319, 0, 0, 5, -1041, -26.25, 0 |
| event\_death · - | — | spawn2 An\_unseen\_entity · 207321, 0, 0, -805, 962, -1644, 0 |

## Q03528

**An unseen entity** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/An_unseen_entity.lua)

NPC candidates 207321

Source text matches [T03288](../../zones/potorment/t-potorment.md#t03288). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03511

**Argan Milek** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/%23Argan_Milek.lua)

NPC candidates 207309

**Inputs** · hail / suffering / here to aid you / save \| memories

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 4 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(207047) | depop\_with\_timer |
| event\_say · 11 | e.message:findi("hail") | [L12 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/%23Argan_Milek.lua#L12) Back, ascertain, suffering, clutches, location, current · standing, question |
| event\_say · 14 | e.message:findi("suffering") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/%23Argan_Milek.lua#L15) question |
| event\_say · 17 | e.message:findi("here to aid you") | [L18 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/%23Argan_Milek.lua#L18) Foul, Mistress, loathsome, memories, relieved, replaced, distant · question |
| event\_say · 20 | e.message:findi("save") and e.message:findi("memories") | CastSpell 1135, player.ID |

## Q03529

**Argan Milek** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Argan_Milek.lua)

NPC candidates 207309

**Inputs** · hail / information / saryrn / ready

Source text matches [T03289](../../zones/potorment/t-potorment.md#t03289). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03512

**Baraguj Szuul** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/%23Baraguj_Szuul.lua)

NPC candidates 207028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | depop\_with\_timer 207028 |
| event\_spawn · - | — | set\_timer "depop", 43200000 |
| event\_timer · - | — | depop |

## Q03530

**Baraguj Szuul** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Baraguj_Szuul.lua)

NPC candidates 207028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 8 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(207319) | depop\_with\_timer |

## Q03531

**Maareq the Prophet** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Maareq_the_Prophet.lua)

NPC candidates 207004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 10 | e.joined | set\_timer "minion", 5000 • stop\_timer "revert" |
| event\_combat · 13 | otherwise | stop\_timer "minion" • stop\_timer "upgrade" |
| event\_combat · 13>16 | otherwise → state \> 0 | set\_timer "revert", 480000 |
| event\_timer · 24 | e.timer == "minion" | spawn2 a\_minion\_of\_Maareq · 207297, 0, 0, -25, 0, 451, 128 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true |
| event\_timer · 37 | e.timer == "upgrade" | stop\_timer e.timer |
| event\_timer · 37>40 | e.timer == "upgrade" → state == 0 | [L41 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Maareq_the_Prophet.lua#L41) creatures, beneath, exposed, screams, surface • [L42 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Maareq_the_Prophet.lua#L42) Saryrn, fulfilled, fruition, obedient, prophecy, forward |
| event\_timer · 37>47 | e.timer == "upgrade" → state == 1 | [L48 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Maareq_the_Prophet.lua#L48) inevitable, dripping, prolongs, properly, assault · request • [L49 MessageClose](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Maareq_the_Prophet.lua#L49) Every, reverberates, throughout, violently, horrific, surface • SetRace 281 • SetGender 2 |
| event\_timer · 37>58 | e.timer == "upgrade" → state == 2 | [L59 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Maareq_the_Prophet.lua#L59) dramatically, increases, ferocity, radiates, attacks |
| event\_timer · 65 | e.timer == "revert" | stop\_timer e.timer • SetRace 1 • SetGender 0 |
| event\_signal · 81>84 | e.signal == 1 → (state \< 3 and power \>= 40) or (state \< 2 and power \>=20) or (state == 0 and power \>= 10) | set\_timer "upgrade", 3000 |
| event\_death\_complete · - | — | depop\_all 207297 |
| event\_death\_complete · 94 | tylis and tylis.valid | [L96 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Maareq_the_Prophet.lua#L96) Maareq's, Tylis, tormented, prisoner, begins, within, fades |

## Q03532

**Salczek the Fleshgrinder** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Salczek_the_Fleshgrinder.lua)

NPC candidates 207027

Source text matches [T03291](../../zones/potorment/t-potorment.md#t03291). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03533

**Saryrn** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Saryrn.lua)

NPC candidates 207001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Spawn · 25 | spawns\[i\] == 0 or not elist:GetMob(spawns\[i\]).valid | spawn2 eq.ChooseRandom(207023, 207284, 207024, 207291), 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| Despawn · 37>41 | spawns\[i\] ~= 0 → npc.valid and npc.ID == spawns\[i\] | Depop |
| event\_spawn · - | — | SetTimer 1 |
| event\_spawn · - | — | set\_next\_hp\_event HP\_EVENTS\[event\] |
| event\_combat · 58 | e.joined | stop\_timer "checkhp" • set\_timer "bounds", 5000 |
| event\_combat · 61 | otherwise | set\_timer "checkhp", 5000 • stop\_timer "bounds" • Despawn Despawn |
| event\_timer · 71>73 | e.timer == "bounds" → NPC.Z \< 575 | CastSpell 3230, NPC.ID |
| event\_timer · 79>81 | e.timer == "checkhp" → NPC.HPRatio == 100 | stop\_timer e.timer • signal Sorrowsong · SORROWSONG\_TYPEID, 3 • set\_next\_hp\_event HP\_EVENTS\[event\] |
| event\_hp · 94 | HP\_EVENTS\[event\] | set\_next\_hp\_event HP\_EVENTS\[event\] |
| event\_hp · 98 | e.hp\_event == 99 | [L99 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Saryrn.lua#L99) Sorrowsong, wretches, enjoy, sing, stay · question • signal Sorrowsong · SORROWSONG\_TYPEID, 1 • Spawn Spawn |
| event\_hp · 104 | e.hp\_event == 25 | [L105 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Saryrn.lua#L105) Sorrowsong, challenge, mortals, proving, attack, filth · conflict • signal Sorrowsong · SORROWSONG\_TYPEID, 2 |
| event\_hp · - | — | spawn2 eq.ChooseRandom(207306, 207308), 0, 0, math.random(-30, 30), math.random(-105, -55), 580, 0 |
| event\_death\_complete · - | — | Despawn Despawn |

## Q03534

**Something dark** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Something_dark.lua)

NPC candidates 207063

Source text matches [T03293](../../zones/potorment/t-potorment.md#t03293). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03535

**Sorrowsong** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Sorrowsong.lua)

NPC candidates 207052

Source text matches [T03294](../../zones/potorment/t-potorment.md#t03294). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03536

**The Acolyte of Affliction** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/The_Acolyte_of_Affliction.lua)

NPC candidates 207003

Source text matches [T03295](../../zones/potorment/t-potorment.md#t03295). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03537

**The Keeper of Sorrows** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/The_Keeper_of_Sorrows.lua)

NPC candidates 207015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | depop\_with\_timer 207014 |
| event\_death\_complete · 13 | position | spawn2 Tylis\_Newleaf · 207014, 0, 0, unpack(position) |
| event\_death\_complete · - | — | spawn2 #Tylis\_Newleaf · 207318, 0, 0, -176, 368, -764.8, 0 |

## Q03538

**The shadows** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/The_shadows.lua)

NPC candidates 207060

Source text matches [T03297](../../zones/potorment/t-potorment.md#t03297). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03513

**Tylis Newleaf** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/%23Tylis_Newleaf.lua)

NPC candidates 207014

**Inputs** · hail / ready to return

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | SetEntityVariable "keeper\_flags", "0" |
| event\_say · 19>21 | e.message:findi("hail") → qglobals.tylis | [L23 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/%23Tylis_Newleaf.lua#L23) Tylis, Newleaf, yourselves, efforts, friends, suggest, blades · request, gratitude |
| event\_say · 19>21>25 | e.message:findi("hail") → qglobals.tylis → qglobals.tylis == "1" and flags \<= FLAG\_LIMIT | [L27 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/%23Tylis_Newleaf.lua#L27) character, received, flag • set\_global "tylis", "2", 5, "F" • SetEntityVariable "keeper\_flags", tostring(flags) |
| event\_say · 19>21>32 | e.message:findi("hail") → qglobals.tylis → qglobals.cl\_keeper | delete\_global "cl\_keeper" |
| event\_say · 19>36>38 | e.message:findi("hail") → not qglobals.cl\_keeper → flags \<= FLAG\_LIMIT | [L39 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/%23Tylis_Newleaf.lua#L39) \[ready to return\] · Tylis, Newleaf, However, recognize, stranger, claimed, efforts, torment · request, gratitude, standing • [L41 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/%23Tylis_Newleaf.lua#L41) checklist, received, flag • set\_global "cl\_keeper", "1", 5, "F" • SetEntityVariable "keeper\_flags", tostring(flags) |
| event\_say · 47 | e.message:findi("ready to return") | CastSpell 1136, player.ID |

## Q03539

**Tylis Newleaf** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Tylis_Newleaf.lua)

NPC candidates 207014

**Inputs** · hail / will assist you / we are ready \| i am ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 48 | e.message:findi("hail") | [L50 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Tylis_Newleaf.lua#L50) struggles, doesn't, shadows, torment, whisper · question |
| event\_say · 52>61>63 | otherwise → e.message:findi("will assist you") → has\_access and (keeper\_defeated or RaidHasKey(player)) | [L64 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Tylis_Newleaf.lua#L64) channel, energy, ready, pain |
| event\_say · 52>69>71 | otherwise → e.message:findi("we are ready") or e.message:findi("i am ready") → has\_access and (keeper\_defeated or RaidHasKey(player)) | CastSpell 1134, player.ID |
| event\_say · 52>78>79 | otherwise → noflag → has\_access | [L80 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Tylis_Newleaf.lua#L80) Tylis, Newleaf, Screaming, Sphere, carries, channel, shadows, place, tells · request |
| event\_say · 52>78>81 | otherwise → noflag → otherwise | [L82 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/Tylis_Newleaf.lua#L82) Tylis, Newleaf, Fahlia, undertaking, companion, yourself, anguish, possess · directions |

## Q03540

**You hear** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/potorment/You_hear.lua)

NPC candidates 207280

Source text matches [T03299](../../zones/potorment/t-potorment.md#t03299). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

