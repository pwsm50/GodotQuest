# The Hole · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i03018) · [a spirit of the old city](#i03019) · [a spirit of the ruins](#i03020) · [a templebound spirit](#i03021) · [Caradon](#i03008) · [Ghost of Glohnor](#i03003) · [Guardian of the Seal](#i03004) · [High Scale Kirn](#i03005) · [High Scale Kirn](#i03006) · [Jaeil the Wretched](#i03009) · [Julei Direaxe](#i03010) · [Kejar the Mighty](#i03011) · [Kyrenna](#i03012) · [Pellillo Cogswin](#i03007) · [player](#i03022) · [Polzin Mrid](#i03013) · [Protector of the ruins](#i03014) · [The banners](#i03015) · [The home](#i03016) · [The summoned](#i03017)

## I03018

**** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/_.lua)

NPC candidates 39097, 39103, 39104, 39123

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "appearance", 1000 |
| event\_timer · 9 | e.timer == "appearance" | stop\_timer "appearance" • SetAppearance 3 |

## I03019

**a spirit of the old city** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_old_city.lua)

NPC candidates 39016, 39052, 39093, 39085, 39095, 39044, 39068, 39094, 39015, 39084, 39053, 39092, 39018, 39034, 39111, 39030, 39066, 39096

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | class\_gender class\_gender e |
| event\_aggro · 10 | class == 1 and gender == 0 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_old_city.lua#L11) understand, devotion, ruined, city, fail |
| event\_aggro · 12 | class == 3 and gender == 0 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_old_city.lua#L13) alive, leave · standing |
| event\_aggro · 14 | class == 3 and gender == 1 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_old_city.lua#L15) ferocious, forward, glides, hiss |
| event\_aggro · 16 | class == 1 and gender == 1 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_old_city.lua#L17) invitations, city |
| event\_aggro · 18 | otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_old_city.lua#L19) protect, costs, city |
| event\_death\_complete · - | — | class\_gender class\_gender e |
| event\_death\_complete · 25 | class == 1 and gender == 0 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_old_city.lua#L26) translucent, ground, slowly, drops, heap |
| event\_death\_complete · 27 | class == 3 and gender == 0 | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_old_city.lua#L28) dissipates, drifts, ground |
| event\_death\_complete · 29 | class == 3 and gender == 1 | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_old_city.lua#L30) disappears, echoing |
| event\_death\_complete · 31 | class == 1 and gender == 1 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_old_city.lua#L32) fights, mortal, fails, realm, keep |
| event\_death\_complete · 33 | otherwise | [L34 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_old_city.lua#L34) nothingness, attempts, ghostly, throat, fades |

## I03020

**a spirit of the ruins** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_ruins.lua)

NPC candidates 39026, 39121, 39125, 39036, 39122, 39022, 39029, 39035, 39060, 39112, 39113, 39028, 39039, 39040, 39054, 39081, 39059

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | class\_gender class\_gender e |
| event\_aggro · 10 | class == 1 and gender == 0 | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_ruins.lua#L11) invaders, soulful, glares, hatred, ruins |
| event\_aggro · 12 | class == 3 and gender == 0 | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_ruins.lua#L13) deadly, victim, touch, aims, harm |
| event\_aggro · 14 | class == 3 and gender == 1 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_ruins.lua#L15) awakens, magic, used |
| event\_aggro · 16 | class == 1 and gender == 1 | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_ruins.lua#L17) spectral, attacks, raises, arms |
| event\_aggro · 18 | otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_ruins.lua#L19) heretics, yourself, prepare, best, fury |
| event\_death\_complete · - | — | class\_gender class\_gender e |
| event\_death\_complete · 25 | class == 1 and gender == 0 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_ruins.lua#L26) ghostly, shrieks, gently, ground, hollow |
| event\_death\_complete · 27 | class == 3 and gender == 0 | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_ruins.lua#L28) comfortably, impending, laughs, death · conflict |
| event\_death\_complete · 29 | class == 3 and gender == 1 | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_ruins.lua#L30) releases, mana, soul |
| event\_death\_complete · 31 | class == 1 and gender == 1 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_ruins.lua#L32) escapes, spirit, bound, dazed, looks |
| event\_death\_complete · 33 | otherwise | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_spirit_of_the_ruins.lua#L34) Even, death, city · conflict |

## I03021

**a templebound spirit** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_templebound_spirit.lua)

NPC candidates 39090, 39120, 39091, 39012, 39076, 39077, 39011, 39071, 39079, 39072, 39119, 39064, 39078, 39130, 39073, 39075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · - | — | class\_gender class\_gender e |
| event\_aggro · 10 | class == 1 and gender == 0 | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_templebound_spirit.lua#L11) intrusion, claws, peel, skin |
| event\_aggro · 12 | class == 3 and gender == 0 | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_templebound_spirit.lua#L13) threateningly, enemies, drifts, toward |
| event\_aggro · 14 | class == 3 and gender == 1 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_templebound_spirit.lua#L15) enveloped, death, arms · conflict |
| event\_aggro · 16 | class == 1 and gender == 1 | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_templebound_spirit.lua#L17) outstretched, attacks, arms |
| event\_death\_complete · - | — | class\_gender class\_gender e |
| event\_death\_complete · 23 | class == 1 and gender == 0 | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_templebound_spirit.lua#L24) perishes, floats, spirit, floor |
| event\_death\_complete · 25 | class == 3 and gender == 0 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_templebound_spirit.lua#L26) corpse, wails, free, torn |
| event\_death\_complete · 27 | class == 3 and gender == 1 | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_templebound_spirit.lua#L28) passes, twists, rolls, dark, soul |
| event\_death\_complete · 29 | class == 1 and gender == 1 | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/a_templebound_spirit.lua#L30) shrieks, ebbing, spirit, feels, fear |

## I03008

**Caradon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Caradon.lua)

NPC candidates 39069

**Inputs** · hail / Who is Kyrenna / Where is Kyrenna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8>9 | faction \>= 44 → e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Caradon.lua#L10) Kyrenna, companion, hellish, trapped, place |
| event\_say · 8>11 | faction \>= 44 → e.message:findi("Who is Kyrenna") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Caradon.lua#L12) Kyrenna, Glohnor, Valiant, attempted, corpse, revive |
| event\_say · 8>13 | faction \>= 44 → e.message:findi("Where is Kyrenna") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Caradon.lua#L14) freedom, betray, close · request |
| event\_trade · 22 | faction \>= 44 and Cell Key #14373 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Caradon.lua#L23) Kyrenna, free • spawn2 Kyrenna · 39155, 0, 0, -195.8, 426.6, -213.9, 230 • Faction Truespirit #404 7 • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03003

**Ghost of Glohnor** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/%2523Ghost_of_Glohnor.lua)

NPC candidates 39082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Dark Shroud #14377 | spawn2 Mummy\_of\_Glohnor · 39165, 0, 0, 464.4, 819, -678, 250 • Faction Truespirit #404 7 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03004

**Guardian of the Seal** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/%2523Guardian_of_the_Seal.lua)

NPC candidates 39115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_next\_hp\_event 30 |
| event\_combat · 4 | otherwise | stop\_timer "blow" • stop\_timer "shrapnel" |
| event\_hp · 11 | e.hp\_event == 30 | CastSpell 4187, NPC.Target.ID • set\_timer "blow", 3 \* 1000 • set\_timer "shrapnel", 5 \* 1000 |
| event\_timer · 19 | e.timer == "blow" | stop\_timer "blow" • CastSpell 4186, NPC.Target.ID • set\_timer "blow", 20 \* 1000 |
| event\_timer · 23 | e.timer == "shrapnel" | stop\_timer "shrapnel" • CastSpell 4189, NPC.Target.ID • set\_timer "shrapnel", 20 \* 1000 |

## I03005

**High Scale Kirn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/%2523High_Scale_Kirn.lua)

NPC candidates 39161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 8 | player.ClassName == "Shaman" | attack player.Name |

## I03006

**High Scale Kirn** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/%2523High_Scale_Kirn_.lua)

NPC candidates 39161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Icon of the High Scale #1671 | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/%2523High_Scale_Kirn_.lua#L9) speaking, moment, hands, looks, down • [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/%2523High_Scale_Kirn_.lua#L10) Defend, remember, yourself, queen, ring, show · request, question • AddEXP 100000 • spawn2 #High\_Scale\_Kirn · 39083, 0, 0, x, y, z, h • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03009

**Jaeil the Wretched** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Jaeil_the_Wretched.lua)

NPC candidates 39041

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Jaeil_the_Wretched.lua#L8) pathetically, reflection, pitifully, whimpers, catches |
| event\_trade · 14 | Shiny Tin Bowl #17860 | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Jaeil_the_Wretched.lua#L15) reflection, fiercely, seeming, bundle, energy • AddToHateList player, 1 • spawn2 Jaeil\_the\_Insane · 39154, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03010

**Julei Direaxe** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Julei_Direaxe.lua)

NPC candidates 39167

**Inputs** · hail \| berserk\_epic \| 8

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | qglobals\["berserk\_epic"\] == "8" and e.message:findi("hail") and ignoresay==0 → ignoreplayer==0 | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Julei_Direaxe.lua#L10) continues, forward, ignores, move • DoAnim 27 • MoveTo -174.5, 497.5, -235.5, 64, true • set\_timer "warp", 10000 |
| event\_say · 7>15 | qglobals\["berserk\_epic"\] == "8" and e.message:findi("hail") and ignoresay==0 → otherwise | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Julei_Direaxe.lua#L17) Keras, berserker, thanks, honor, proof, fine · request, gratitude • SummonItem Julei's Twilight Pendant #17200 |
| event\_timer · 25 | e.timer=="warp" | stop\_timer "warp" • MoveTo 211, 832, -893, 0, true • set\_timer "warpback", 5\*60\*1000 |
| event\_timer · 30 | e.timer=="warpback" | stop\_timer "warpback" • MoveTo -233.7, 486, -219.3, 29, true |

## I03011

**Kejar the Mighty** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Kejar_the_Mighty.lua)

NPC candidates 39131

**Inputs** · hail / lost

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Kejar_the_Mighty.lua#L9) \[lost\] · looking, lost, talk |
| event\_say · 10 | e.message:findi("lost") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Kejar_the_Mighty.lua#L11) missing, reward, robes, lost · request, gratitude |
| event\_trade · 17 | Shining Metallic Robes #1360 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Kejar_the_Mighty.lua#L18) pleased, reward, found · gratitude • SummonItem pool Shiny Hunk of Metal #8961 \| Shiny Hunk of Metal #8961 \| Shiny Hunk of Metal #8961 \| Shiny Robe of the Underfoot #8960 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03012

**Kyrenna** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Kyrenna.lua)

NPC candidates 39155

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |

## I03007

**Pellillo Cogswin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/%2523Pellillo_Cogswin.lua)

Empty file. No dialogue inferred.

## I03022

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 3 | qglobals\["ranger\_epic15\_pre"\] == "3" and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(39168) | spawn2 Stone\_Collector · 39168, 0, 0, 420, 110, -347, 120 |
| event\_loot · 9>11 | NPC:Class() == "Ranger" and e.item.ID == 62653 and e.corpse.NPCTypeID == 39168 → qglobals\["ranger\_epic15\_pre"\] == "3" | set\_global "ranger\_epic15\_pre", "4", 5, "F" |

## I03013

**Polzin Mrid** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Polzin_Mrid.lua)

NPC candidates 39063

**Inputs** · hail / i am ready for the test of the phantasm / head of a serpent / essence of a ghost / essence of a vampire / sands of the mystic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Polzin_Mrid.lua#L9) young · question |
| event\_say · 10 | e.message:findi("i am ready for the test of the phantasm") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Polzin_Mrid.lua#L11) Head, collect, combine, essence, mystics, provide · request |
| event\_say · 12 | e.message:findi("head of a serpent") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Polzin_Mrid.lua#L13) Serpent, Iksar, Shissar, eradicated, creatures, accurate, actually, probably · request, directions |
| event\_say · 14 | e.message:findi("essence of a ghost") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Polzin_Mrid.lua#L15) Kindle, particular, succumbed, meaning, roaming, spirits · directions |
| event\_say · 16 | e.message:findi("essence of a vampire") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Polzin_Mrid.lua#L17) creatures, powerful, essence, possess, vampire |
| event\_say · 18 | e.message:findi("sands of the mystic") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Polzin_Mrid.lua#L19) Mystics, involving, powerful, magical, create, imbued · conflict |
| event\_trade · 25 | Jeb's Seal #10604 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Polzin_Mrid.lua#L26) Jeb, excellent, phantasm, already, spoken, ready · question • SummonItem Jeb's Seal #10604 • SummonItem Enchanters Sack #17861 |
| event\_trade · 29 | Sack For Polzin #10638 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Polzin_Mrid.lua#L30) Jeb, complete, crafting, return, final, piece · request • Faction Truespirit #404 30 • AddEXP 100000 • SummonItem 4th Piece of Staff #10613 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03014

**Protector of the ruins** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua)

NPC candidates 39086

**Inputs** · Hail / Continue 1 / Continue 2 / Continue 3 / Continue 4 / Continue 5 / Continue 6 / Continue 7 / Continue 8 / Continue 9 / Continue 10 / Continue 11 / Continue 12 / Continue 13 / Continue 14 / Continue 15 / Continue 16 / Continue 17 / Continue 18 / Continue 19 / Continue 20 / Continue 21 / Continue 22 / Continue 23 / Continue 24 / Continue 25 / Continue 26 / Continue 27 / Continue 28 / Continue 29 / What portals

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L6) \[Continue 1\] · While, Norrath, Continue, 1, discovered, throughout, heretics, traveler, ancient · greeting, question |
| event\_say · 7 | e.message:findi("Continue 1") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L8) \[Continue 2\] · Paineel, Wall, Living, Stone, Underfoot, Giving, Continue, 2, inhabitants, curiosity, intruders, weakening, creating · question |
| event\_say · 9 | e.message:findi("Continue 2") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L10) \[Continue 3\] · Brell, Underfoot, Brell's, Erudites, Continue, 3, brethren, heretics, resulted, actions, hatched · warning, question |
| event\_say · 11 | e.message:findi("Continue 3") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L12) \[Continue 4\] · Brell's, Paineel, Underfoot, Continue, 4, elementals, entrance, heretics, separate, fashion · question |
| event\_say · 13 | e.message:findi("Continue 4") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L14) \[Continue 5\] · Hole, Unfortunately, Continue, 5, water-breathing, unfathomable, accustomed, innovative, underwater · question |
| event\_say · 15 | e.message:findi("Continue 5") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L16) \[Continue 6\] · Brell's, Even, Wall, Living, Stone, Master, Yael, Underfoot, Brell, Serilis, Continue, 6, brell-serilis, elementals · question |
| event\_say · 17 | e.message:findi("Continue 6") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L18) \[Continue 7\] · First, Continue, 7, elementals, creatures, dissipate, prevented, remaining · question |
| event\_say · 19 | e.message:findi("Continue 7") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L20) \[Continue 8\] · Brell's, That's, Old, Paineel, Continue, 8, inhabitants, compensate, constructs, discovered, animation · question |
| event\_say · 21 | e.message:findi("Continue 8") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L22) \[Continue 9\] · Alas, Continue, 9, completely, transpired, oblivious, survivors, brethren · question |
| event\_say · 23 | e.message:findi("Continue 9") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L24) \[Continue 10\] · Continue, 10, diminished, elementals, continued, entrance, lifeless · request, question |
| event\_say · 25 | e.message:findi("Continue 10") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L26) \[Continue 11\] · Decades, Brell's, Continue, 11, interference, brethren, created, figures, finally · request, question |
| event\_say · 27 | e.message:findi("Continue 11") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L28) \[Continue 12\] · Hole, Standing, Continue, 12, elementals, ferocious, intrigued, entrance, phantoms · directions, question |
| event\_say · 29 | e.message:findi("Continue 12") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L30) \[Continue 13\] · Nortlav, Erudites, Seeing, Paineel, Continue, 13, single-handedly, dragon-slayer, employers, surprised, happened · request, directions, question |
| event\_say · 31 | e.message:findi("Continue 13") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L32) \[Continue 14\] · Nortlav, Erudites, Brell, Through, Continue, 14, constructs, knowledge, remaining, summoning, battles · question |
| event\_say · 33 | e.message:findi("Continue 14") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L34) \[Continue 15\] · Strands, Nortlav, Continue, 15, constructs, explosion, smoothly, execute, forming · request, question |
| event\_say · 35 | e.message:findi("Continue 15") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L36) \[Continue 16\] · Winded, Clearly, Instead, Continue, 16, elementals, destroy, hulking, towards, walking · hunt, directions, question |
| event\_say · 37 | e.message:findi("Continue 16") | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L38) \[Continue 17\] · Nortlav, Nortlav's, Continue, 17, impossible, brightly, retrieve, granite, shortly · request, question |
| event\_say · 39 | e.message:findi("Continue 17") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L40) \[Continue 18\] · Master, Yael, Nortlav's, Nortlav, Bloody, Resting, Continue, 18, disappeared, constructs, sculptures, construct, elemental · request, question |
| event\_say · 41 | e.message:findi("Continue 18") | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L42) \[Continue 19\] · Tower, While, Yael's, Moving, Continue, 19, ingredients, commanded, gargoyles, sculpting, crouched · request, directions, question |
| event\_say · 43 | e.message:findi("Continue 19") | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L44) \[Continue 20\] · Yael's, Brell's, Continue, 20, significant, creatures, servants, summoned, brought · question |
| event\_say · 45 | e.message:findi("Continue 20") | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L46) \[Continue 21\] · Realizing, Continue, 21, constructs, elementals, flawlessly, condition, creations · hunt, question |
| event\_say · 47 | e.message:findi("Continue 21") | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L48) \[Continue 22\] · Ever, Nortlav, Master, Yael, Escorted, Feeling, While, Underfoot, Continue, 22, intimidating, confident, lingering, chamber · question |
| event\_say · 49 | e.message:findi("Continue 22") | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L50) \[Continue 23\] · Master, Yael, Nortlav, Yael's, Continue, 23, approached, incoherent, carefully, happened, mindless · question |
| event\_say · 51 | e.message:findi("Continue 23") | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L52) \[Continue 24\] · Norrath, Master, Yael, Nortlav, Continue, 24, extinguishing, alterations, mightiest, possible, reagents · hunt, trade, question |
| event\_say · 53 | e.message:findi("Continue 24") | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L54) \[Continue 25\] · Continue, 25, collapsed, completed, construct, countless, appeared · question |
| event\_say · 55 | e.message:findi("Continue 25") | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L56) \[Continue 26\] · Towering, Master, Yael, Wall, Living, Stone, Continue, 26, destroy, gleamed, nothing, shouted, enters · hunt, question |
| event\_say · 57 | e.message:findi("Continue 26") | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L58) \[Continue 27\] · Master, Yael, Having, Wall, Living, Stone, Underfoot, Continue, 27, constructs, completed, construct, creatures, crumpled · question |
| event\_say · 59 | e.message:findi("Continue 27") | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L60) \[Continue 28\] · Old, Paineel, While, Continue, 28, discovered, searching, vengeance, distract, heretics · request, question |
| event\_say · 61 | e.message:findi("Continue 28") | [L62 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L62) \[Continue 29\] · Continue, 29, constructs, discovered, concerned, construct, fashioned · question |
| event\_say · 63 | e.message:findi("Continue 29") | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L64) \[portals\] · While, Tome, Research, Lexicon, experiments, discovered, collected, construct, remaining · request, directions |
| event\_say · 65 | e.message:findi("What portals") | [L66 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/Protector_of_the_ruins.lua#L66) New, Paineel, Erudin, correctly, heretics, remember, current, behind |

## I03015

**The banners** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/The_banners.lua)

NPC candidates 39170

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/The_banners.lua#L3) tattered, brittle, fabric, pride, rough • depop\_with\_timer |

## I03016

**The home** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/The_home.lua)

NPC candidates 39169

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/The_home.lua#L3) indentations, massive, golems, ground, forms • depop\_with\_timer |

## I03017

**The summoned** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/The_summoned.lua)

NPC candidates 39171

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/hole/The_summoned.lua#L3) creatures, closer, heart, power, city • depop\_with\_timer |

