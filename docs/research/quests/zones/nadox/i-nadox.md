# nadox · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i03927) · [a Blackhand guardian](#i03923) · [a Blackhand guardian](#i03928) · [a Broken Skull anchorite](#i03930) · [a Broken Skull initiate](#i03931) · [A Broken Skull Peer](#i03916) · [a Broken Skull Spiritist](#i03929) · [a Broken Skull sycophant](#i03932) · [a Cathedral Protector](#i03933) · [A Cloister Sentinel](#i03917) · [a drenched crewman](#i03936) · [a furious Blackhand](#i03924) · [a furious Blackhand](#i03937) · [a lava etched doombringer](#i03925) · [a luggald abomination](#i03938) · [a Luggald Ambassador](#i03934) · [a luggald apprentice](#i03939) · [a luggald chosen](#i03940) · [a luggald guardian](#i03941) · [a Luggald High Priest](#i03935) · [a luggald initiate](#i03942) · [a luggald overseer](#i03943) · [a resting acolyte](#i03944) · [a sanctuary sentinel](#i03945) · [a sanctum sentinel](#i03946) · [a scorned element](#i03947) · [a shady merchant](#i03948) · [a shady smuggler](#i03949) · [a shrine bruiser](#i03950) · [a soaked crewman](#i03951) · [a sodden crewman](#i03952) · [a soot covered miner](#i03953) · [a treasure sorter](#i03954) · [A Trench Master](#i03918) · [a troll excavator](#i03955) · [a troll quarrier](#i03956) · [a vehement Blackhand](#i03957) · [a war torn spirit](#i03958) · [a water torn crewman](#i03959) · [a waterlogged crewman](#i03960) · [an abhorrent element](#i03961) · [an exhausted prophet](#i03962) · [Bloodspear the Fallen](#i03919) · [Bloodspear the Wretched](#i03920) · [High Priest Bloodspear](#i03921) · [player](#i03963) · [The Luggald Broodmother](#i03922) · [The Luggald Broodmother](#i03926)

## I03927

**** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/_.lua)

Empty file. No dialogue inferred.

## I03923

**a Blackhand guardian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/%2523a_Blackhand_guardian.lua)

Empty file. No dialogue inferred.

## I03928

**a Blackhand guardian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_Blackhand_guardian.lua)

NPC candidates 227013, 227045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #High\_Priest\_Grumsalot · 227314, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03930

**a Broken Skull anchorite** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_Broken_Skull_anchorite.lua)

NPC candidates 227091, 227093, 227105

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #High\_Priest\_Grumsalot · 227314, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03931

**a Broken Skull initiate** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_Broken_Skull_initiate.lua)

NPC candidates 227027, 227071, 227072, 227036

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #Karsonizzak\_Bloodblade · 227315, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03916

**A Broken Skull Peer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/%2523A_Broken_Skull_Peer.lua)

Empty file. No dialogue inferred.

## I03929

**a Broken Skull Spiritist** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_Broken_Skull_Spiritist.lua)

NPC candidates 227100, 227335, 227097

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Bloodspear\_the\_Fallen · 227098, 1 |
| event\_spawn · - | — | set\_timer 'depop', 600 \* 1000 |
| event\_timer · 20 | e.timer == 'depop' | depop\_all 227097 • depop\_all 227095 • depop 227099 • depop 227098 |

## I03932

**a Broken Skull sycophant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_Broken_Skull_sycophant.lua)

NPC candidates 227107, 227079, 227080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #A\_Broken\_Skull\_Peer · 227302, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03933

**a Cathedral Protector** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_Cathedral_Protector.lua)

NPC candidates 227095, 227101, 227096

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Bloodspear\_the\_Fallen · 227098, 1 |
| event\_spawn · - | — | set\_timer 'depop', 600 \* 1000 |
| event\_timer · 20 | e.timer == 'depop' | depop\_all 227097 • depop\_all 227095 • depop 227099 • depop 227098 |

## I03917

**A Cloister Sentinel** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/%2523A_Cloister_Sentinel.lua)

Empty file. No dialogue inferred.

## I03936

**a drenched crewman** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_drenched_crewman.lua)

NPC candidates 227062, 227064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #First\_Mate\_Bresanev · 227311, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03924

**a furious Blackhand** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/%2523a_furious_Blackhand.lua)

Empty file. No dialogue inferred.

## I03937

**a furious Blackhand** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_furious_Blackhand.lua)

NPC candidates 227016, 227024, 227035

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #High\_Priest\_Grumsalot · 227314, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03925

**a lava etched doombringer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/%2523a_lava_etched_doombringer.lua)

Empty file. No dialogue inferred.

## I03938

**a luggald abomination** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_luggald_abomination.lua)

NPC candidates 227022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #Garodizan\_Razorfin · 227313, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03934

**a Luggald Ambassador** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_Luggald_Ambassador.lua)

NPC candidates 227120

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | spawn2 The\_Luggald\_Broodmother · 227001, 50, 0, 1554, 668, -88, 383 |
| event\_death · - | — | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_Luggald_Ambassador.lua#L3) question, covered, explore, begins, ground · conflict |

## I03939

**a luggald apprentice** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_luggald_apprentice.lua)

Empty file. No dialogue inferred.

## I03940

**a luggald chosen** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_luggald_chosen.lua)

NPC candidates 227020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #Garodizan\_Razorfin · 227313, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03941

**a luggald guardian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_luggald_guardian.lua)

NPC candidates 227021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #Garodizan\_Razorfin · 227313, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03935

**a Luggald High Priest** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_Luggald_High_Priest.lua)

Empty file. No dialogue inferred.

## I03942

**a luggald initiate** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_luggald_initiate.lua)

NPC candidates 227040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #Garodizan\_Razorfin · 227313, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03943

**a luggald overseer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_luggald_overseer.lua)

NPC candidates 227019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #Garodizan\_Razorfin · 227313, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03944

**a resting acolyte** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_resting_acolyte.lua)

NPC candidates 227030, 227032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #High\_Priest\_Grumsalot · 227314, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03945

**a sanctuary sentinel** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_sanctuary_sentinel.lua)

NPC candidates 227031, 227117, 227033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #Captain\_Krakskull · 227297, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03946

**a sanctum sentinel** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_sanctum_sentinel.lua)

NPC candidates 227028, 227119, 227102

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #Captain\_Krakskull · 227297, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03947

**a scorned element** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_scorned_element.lua)

NPC candidates 227010, 227104, 227012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #a\_lava\_etched\_doombringer · 227304, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03948

**a shady merchant** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_shady_merchant.lua)

Empty file. No dialogue inferred.

## I03949

**a shady smuggler** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_shady_smuggler.lua)

Empty file. No dialogue inferred.

## I03950

**a shrine bruiser** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_shrine_bruiser.lua)

NPC candidates 227007, 227008, 227009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #Karsonizzak\_Bloodblade · 227315, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03951

**a soaked crewman** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_soaked_crewman.lua)

NPC candidates 227065, 227041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #First\_Mate\_Bresanev · 227311, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03952

**a sodden crewman** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_sodden_crewman.lua)

NPC candidates 227066, 227060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #First\_Mate\_Bresanev · 227311, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03953

**a soot covered miner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_soot_covered_miner.lua)

NPC candidates 227069, 227054, 227046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #Crew\_Chief\_Hanriesaf · 227308, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03954

**a treasure sorter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_treasure_sorter.lua)

NPC candidates 227068, 227076, 227042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #First\_Mate\_Bresanev · 227311, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03918

**A Trench Master** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/%2523A_Trench_Master.lua)

Empty file. No dialogue inferred.

## I03955

**a troll excavator** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_troll_excavator.lua)

NPC candidates 227023

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #High\_Priest\_Grumsalot · 227314, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03956

**a troll quarrier** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_troll_quarrier.lua)

NPC candidates 227070, 227048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #Crew\_Chief\_Hanriesaf · 227308, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03957

**a vehement Blackhand** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_vehement_Blackhand.lua)

NPC candidates 227043, 227044, 227034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #Crew\_Chief\_Hanriesaf · 227308, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03958

**a war torn spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_war_torn_spirit.lua)

NPC candidates 227056

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #First\_Mate\_Bresanev · 227311, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03959

**a water torn crewman** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_water_torn_crewman.lua)

NPC candidates 227057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #First\_Mate\_Bresanev · 227311, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03960

**a waterlogged crewman** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/a_waterlogged_crewman.lua)

NPC candidates 227067, 227061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #First\_Mate\_Bresanev · 227311, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03961

**an abhorrent element** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/an_abhorrent_element.lua)

NPC candidates 227103, 227011, 227015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #a\_lava\_etched\_doombringer · 227304, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03962

**an exhausted prophet** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/an_exhausted_prophet.lua)

NPC candidates 227029, 227118

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | which \<= 2 | unique\_spawn #High\_Priest\_Grumsalot · 227314, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03919

**Bloodspear the Fallen** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/%2523Bloodspear_the_Fallen.lua)

NPC candidates 227098

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | SetAppearance 3 |
| event\_signal · 9>11 | e.signal == 1 → wave\_counter == 3 | spawn2 a\_Broken\_Skull\_Spiritist · 227097, 0, 0, -552, -110, 51, 385 • spawn2 a\_Broken\_Skull\_Spiritist · 227097, 0, 0, -552, -96, 51, 385 • spawn2 a\_Broken\_Skull\_Spiritist · 227097, 0, 0, -552, -79, 51, 385 • spawn2 a\_Cathedral\_Protector · 227095, 0, 0, -537, -121, 51, 385 • spawn2 a\_Cathedral\_Protector · 227095, 0, 0, -537, -103, 51, 385 • spawn2 a\_Cathedral\_Protector · 227095, 0, 0, -537, -89, 51, 385 • spawn2 a\_Cathedral\_Protector · 227095, 0, 0, -537, -71, 51, 385 |
| event\_signal · 9>19 | e.signal == 1 → wave\_counter == 10 | spawn2 a\_Broken\_Skull\_Spiritist · 227097, 0, 0, -552, -110, 51, 385 • spawn2 a\_Broken\_Skull\_Spiritist · 227097, 0, 0, -552, -96, 51, 385 • spawn2 a\_Broken\_Skull\_Spiritist · 227097, 0, 0, -552, -79, 51, 385 • spawn2 a\_Broken\_Skull\_Spiritist · 227097, 0, 0, -537, -121, 51, 385 • spawn2 a\_Cathedral\_Protector · 227095, 0, 0, -537, -103, 51, 385 • spawn2 a\_Cathedral\_Protector · 227095, 0, 0, -537, -89, 51, 385 • spawn2 a\_Cathedral\_Protector · 227095, 0, 0, -537, -71, 51, 385 • spawn2 a\_Cathedral\_Protector · 227095, 0, 0, -519, -77, 51, 385 • spawn2 a\_Cathedral\_Protector · 227095, 0, 0, -519, -95, 51, 385 • spawn2 a\_Cathedral\_Protector · 227095, 0, 0, -519, -113, 51, 385 |
| event\_signal · 9>30 | e.signal == 1 → wave\_counter == 20 | spawn2 #Bloodspear\_the\_Wretched · 227336, 0, 0, -527, -95, 51, 385 • depop 227099 • depop |

## I03920

**Bloodspear the Wretched** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/%2523Bloodspear_the_Wretched.lua)

NPC candidates 227336

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 600 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I03921

**High Priest Bloodspear** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/%2523High_Priest_Bloodspear.lua)

NPC candidates 227000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'popguards', 3 \* 1000 |
| event\_timer · 6 | e.timer == 'popguards' | stop\_timer 'popguards' • spawn2 a\_Blackblood\_Prophet · 227006, 0, 0, -528, -139, 51, 0 • spawn2 a\_Blackblood\_Prophet · 227006, 0, 0, -557, -126, 51, 68 • spawn2 a\_Blackblood\_Prophet · 227006, 0, 0, -573, -95, 51, 130 • spawn2 a\_Blackblood\_Prophet · 227006, 0, 0, -557, -66, 51, 190 • spawn2 a\_Blackblood\_Prophet · 227006, 0, 0, -528, -50, 51, 254 |
| event\_death\_complete · - | — | spawn2 #Grand\_Spiritist\_Lokfan · 227099, 0, 0, -543, -103, 51, 0 |
| event\_death\_complete · - | — | spawn2 #Bloodspear\_the\_Fallen · 227098, 0, 0, -527, -95, 51, 385 |
| event\_death\_complete · - | — | spawn2 a\_Broken\_Skull\_Spiritist · 227097, 0, 0, -552, -110, 51, 385 |
| event\_death\_complete · - | — | spawn2 a\_Cathedral\_Protector · 227095, 0, 0, -552, -96, 51, 385 |
| event\_death\_complete · - | — | spawn2 a\_Cathedral\_Protector · 227095, 0, 0, -552, -79, 51, 385 |
| event\_death\_complete · - | — | depop\_all 227006 |

## I03963

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 7 | qglobals\["shaman\_epic\_nadox"\] == "1" and qglobals\["shaman\_epic\_nadoxrespawn"\] == nil and not el:IsMobSpawnedByNpcTypeID(227074) | unique\_spawn #Spiritseeker\_Nadox · 227319, 0, 0, -536, -393, 24, 256 • set\_global "shaman\_epic\_nadoxrespawn", "1", 2, "H2" |

## I03922

**The Luggald Broodmother** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/%2523The_Luggald_Broodmother.lua)

NPC candidates 227321

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 3600 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop\_all 227002 • depop\_all 227003 • depop |

## I03926

**The Luggald Broodmother** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nadox/The_Luggald_Broodmother.lua)

NPC candidates 227001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp == 2 | spawn2 Defender\_of\_the\_Broodmother · 227003, 51, 0, 1257, 675, -88, 126 • spawn2 Defender\_of\_the\_Broodmother · 227003, 51, 0, 1257, 665, -88, 126 |
| event\_waypoint\_arrive · 5 | e.wp == 6 | spawn2 Defender\_of\_the\_Broodmother · 227003, 52, 0, 1206, 1000, -74, 254 • spawn2 Defender\_of\_the\_Broodmother · 227003, 52, 0, 1216, 1000, -74, 254 • spawn2 a\_Luggald\_Archseeker · 227002, 52, 0, 1211, 1000, -74, 254 |
| event\_waypoint\_arrive · 9 | e.wp == 13 | spawn2 Defender\_of\_the\_Broodmother · 227003, 53, 0, 820, 977, -74, 254 • spawn2 Defender\_of\_the\_Broodmother · 227003, 53, 0, 825, 977, -74, 254 • spawn2 a\_Luggald\_Archseeker · 227002, 53, 0, 830, 977, -74, 254 • spawn2 a\_Luggald\_Archseeker · 227002, 53, 0, 835, 977, -74, 254 |
| event\_waypoint\_arrive · 14 | e.wp == 16 | spawn2 Defender\_of\_the\_Broodmother · 227003, 0, 0, 861, 675, -88, 126 • spawn2 Defender\_of\_the\_Broodmother · 227003, 0, 0, 861, 665, -88, 126 • spawn2 Defender\_of\_the\_Broodmother · 227003, 0, 0, 861, 660, -88, 126 • spawn2 a\_Luggald\_Archseeker · 227002, 0, 0, 861, 680, -88, 126 • spawn2 a\_Luggald\_Archseeker · 227002, 0, 0, 861, 685, -88, 126 |
| event\_waypoint\_arrive · 20 | e.wp == 18 | spawn2 #The\_Luggald\_Broodmother · 227321, 0, 0, 1060, 549, -88, 0 • depop |

