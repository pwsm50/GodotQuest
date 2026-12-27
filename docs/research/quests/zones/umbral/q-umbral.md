# The Umbral Plains · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a corrupted elysian elder](#q05724) · [an ancient whisperling](#q05725) · [Binkl Dirkwafer](#q05718) · [disturbed elysian remains](#q05726) · [doomshade](#q05727) · [Radir Fireshower](#q05719) · [remains of Vah Kerrath](#q05729) · [script init](#q05730) · [Shak Dathor](#q05720) · [Spirit of Radir](#q05721) · [Spirit of Tawro](#q05722) · [swarmcaller](#q05728) · [Tawro Icequake](#q05723)

## Q05724

**a corrupted elysian elder** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/a_corrupted_elysian_elder.lua)

NPC candidates 176021

Source text matches [T05420](../../zones/umbral/t-umbral.md#t05420). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05725

**an ancient whisperling** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/an_ancient_whisperling.lua)

NPC candidates 176109

**Inputs** · hail / worthy of vah kerrath

Source text matches [T05421](../../zones/umbral/t-umbral.md#t05421). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05718

**Binkl Dirkwafer** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/%23Binkl_Dirkwafer.lua)

NPC candidates 176061

**Inputs** · hail / pleasantries / home

Source text matches [T05414](../../zones/umbral/t-umbral.md#t05414). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05726

**disturbed elysian remains** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/disturbed_elysian_remains.lua)

NPC candidates 176078

Source text matches [T05422](../../zones/umbral/t-umbral.md#t05422). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05727

**doomshade** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/encounters/doomshade.lua)

NPC candidates 176087, 176105, 176042, 176017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| DoomSpawn · - | — | set\_timer "start", 1000 |
| DoomTimer · 9 | e.timer == "start" | signal an\_unearthly\_wail · 176105, 1 • stop\_timer "start" |
| MasterSignal · 17 | e.signal == 5 | set\_timer "Doomshade", math.random(30000,60000) • stop\_timer "Timing" |
| MasterTimer · 24 | e.timer == "Doomshade" | [L28 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/encounters/doomshade.lua#L28) throughout, tormented, released, tortured, echoes • stop\_timer "Doomshade" • stop\_timer "hours" • stop\_timer "minutes" • depop\_with\_timer 176087 • unique\_spawn #Doomshade · 176017, 0, 1, 120, -298, 5, 0 |
| DarkMasterSignal · 37 | e.signal == 1 | [L38 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/encounters/doomshade.lua#L38) chants, coming, doom |
| DarkMasterDeath · 43>46 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(176087) → master == 4 | signal an\_unearthly\_wail · 176105, 5 |
| DoomShadeSpawn · - | — | set\_timer "depop", 3600000 |
| DoomShadeTimer · 57 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "doomshade" Event.spawn 176087 DoomSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "doomshade" Event.timer 176087 DoomTimer |
| event\_encounter\_load · - | — | register\_npc\_event "doomshade" Event.signal 176105 MasterSignal |
| event\_encounter\_load · - | — | register\_npc\_event "doomshade" Event.timer 176105 MasterTimer |
| event\_encounter\_load · - | — | register\_npc\_event "doomshade" Event.signal 176042 DarkMasterSignal |
| event\_encounter\_load · - | — | register\_npc\_event "doomshade" Event.combat 176042 DarkMasterCombat |
| event\_encounter\_load · - | — | register\_npc\_event "doomshade" Event.death 176042 DarkMasterDeath |
| event\_encounter\_load · - | — | register\_npc\_event "doomshade" Event.spawn 176017 DoomShadeSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "doomshade" Event.timer 176017 DoomShadeTimer |
| event\_encounter\_load · - | — | register\_npc\_event "doomshade" Event.combat 176017 DoomShadeCombat |

## Q05719

**Radir Fireshower** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/Radir_Fireshower.lua)

NPC candidates 176005

Source text matches [T05415](../../zones/umbral/t-umbral.md#t05415). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05729

**remains of Vah Kerrath** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/remains_of_Vah_Kerrath.lua)

NPC candidates 176013

**Inputs** · hail / vex thal \| dark prophet / vex thal / dark prophet

Source text matches [T05425](../../zones/umbral/t-umbral.md#t05425). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05730

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/script_init.lua)

Source text matches [T05426](../../zones/umbral/t-umbral.md#t05426). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05720

**Shak Dathor** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/Shak_Dathor.lua)

NPC candidates 176018

Source text matches [T05416](../../zones/umbral/t-umbral.md#t05416). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05721

**Spirit of Radir** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/Spirit_of_Radir.lua)

NPC candidates 176019

Source text matches [T05417](../../zones/umbral/t-umbral.md#t05417). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05722

**Spirit of Tawro** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/Spirit_of_Tawro.lua)

NPC candidates 176020

Source text matches [T05418](../../zones/umbral/t-umbral.md#t05418). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05728

**swarmcaller** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/encounters/swarmcaller.lua)

NPC candidates 176007, 176009, 176000, 176001, 176008, 176004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CallerDeath · - | — | signal Swarmcontroller · 176009, 1 |
| CallerSignal · 8 | e.signal == 1 | set\_timer "counting", 90000 |
| CallerTimer · - | — | set\_timer "counting", 300000 |
| CallerTimer · 16 | count == 1 | spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 487, 2281, 302, 135 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 455, 2253, 305, 64 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 475, 2229, 305, 14 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 504, 2258, 304, 184 |
| CallerTimer · 21 | count == 2 | spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 487, 2281, 302, 135 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 455, 2253, 305, 64 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 475, 2229, 305, 14 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 504, 2258, 304, 184 |
| CallerTimer · 26 | count == 3 | spawn2 eq.ChooseRandom(176001,176008,176004), 0, 1, 487, 2281, 302, 135 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 455, 2253, 305, 64 • spawn2 eq.ChooseRandom(176001,176008,176004), 0, 1, 475, 2229, 305, 14 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 504, 2258, 304, 184 |
| CallerTimer · 31 | count == 4 | spawn2 eq.ChooseRandom(176001,176008,176004), 0, 1, 487, 2281, 302, 135 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 455, 2253, 305, 64 • spawn2 eq.ChooseRandom(176001,176008,176004), 0, 1, 475, 2229, 305, 14 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 504, 2258, 304, 184 |
| CallerTimer · 36 | count == 5 | spawn2 eq.ChooseRandom(176001,176008,176004), 0, 1, 487, 2281, 302, 135 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 455, 2253, 305, 64 • spawn2 eq.ChooseRandom(176001,176008,176004), 0, 1, 475, 2229, 305, 14 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 504, 2258, 304, 184 |
| CallerTimer · 41 | count == 6 | spawn2 Netherbian\_Swarmlord · 176000, 0, 1, 482, 2254, 306, 128 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 455, 2253, 305, 64 • spawn2 #a\_netherbian\_ravager · 176001, 0, 1, 475, 2229, 305, 14 • spawn2 eq.ChooseRandom(176001,176008,176004), 0, 1, 504, 2258, 304, 184 • stop\_timer "counting" |
| LordSpawn · - | — | set\_timer "depop", 1800000 |
| LordTimer · 56 | e.timer == "depop" | depop |
| RavagerSpawn · - | — | set\_timer "depop", 1800000 |
| RavagerTimer · 76 | e.timer == "depop" | depop |
| FleshSpawn · - | — | set\_timer "depop", 1800000 |
| FleshTimer · 96 | e.timer == "depop" | depop |
| HiveSpawn · - | — | set\_timer "depop", 1800000 |
| HiveTimer · 116 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.death\_complete 176007 CallerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.signal 176009 CallerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.timer 176009 CallerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.spawn 176000 LordSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.timer 176000 LordTimer |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.combat 176000 LordCombat |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.spawn 176001 RavagerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.timer 176001 RavagerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.combat 176001 RavagerCombat |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.spawn 176008 FleshSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.timer 176008 FleshTimer |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.combat 176008 FleshCombat |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.spawn 176004 HiveSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.timer 176004 HiveTimer |
| event\_encounter\_load · - | — | register\_npc\_event "swarmcaller" Event.combat 176004 HiveCombat |

## Q05723

**Tawro Icequake** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/umbral/Tawro_Icequake.lua)

NPC candidates 176006

Source text matches [T05419](../../zones/umbral/t-umbral.md#t05419). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

