# The Umbral Plains · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a corrupted elysian elder](#t05420) · [an ancient whisperling](#t05421) · [Binkl Dirkwafer](#t05414) · [disturbed elysian remains](#t05422) · [doomshade](#t05423) · [Radir Fireshower](#t05415) · [remains of Vah Kerrath](#t05425) · [script init](#t05426) · [Shak Dathor](#t05416) · [Spirit of Radir](#t05417) · [Spirit of Tawro](#t05418) · [swarmcaller](#t05424) · [Tawro Icequake](#t05419)

## T05420

**a corrupted elysian elder** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/a_corrupted_elysian_elder.lua)

NPC candidates 176021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp \>= 0 | SetAppearance 3 |

## T05421

**an ancient whisperling** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/an_ancient_whisperling.lua)

NPC candidates 176109

**Inputs** · hail / worthy of vah kerrath

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "proxsay", 2000 |
| event\_timer · - | — | set\_proximity xloc - 45, xloc + 45, yloc - 45, yloc + 45 |
| event\_timer · - | — | stop\_timer "proxsay" |
| event\_proximity\_say · 21 | e.message:findi("hail") and player.GM | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/an_ancient_whisperling.lua#L22) variable |
| event\_proximity\_say · 25 | e.message:findi("worthy of vah kerrath") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/an_ancient_whisperling.lua#L26) Elysian, Vex, Thal, fleshling, releasing, freedom, rejoice, spirits |

## T05414

**Binkl Dirkwafer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/%23Binkl_Dirkwafer.lua)

NPC candidates 176061

**Inputs** · hail / pleasantries / home

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/%23Binkl_Dirkwafer.lua#L3) What're, Shoo, What's, pleasantries, horselike, abnormal, rotting, worried · standing, conflict, question |
| event\_say · 4 | e.message:findi("pleasantries") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/%23Binkl_Dirkwafer.lua#L5) blinks, moment, stares, daft · question |
| event\_say · 6 | e.message:findi("home") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/%23Binkl_Dirkwafer.lua#L7) Fleh, Don't, Away, home, it's · standing |

## T05422

**disturbed elysian remains** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/disturbed_elysian_remains.lua)

NPC candidates 176078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 2 | e.wp \>= 0 | SetAppearance 3 |

## T05423

**doomshade** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/encounters/doomshade.lua)

NPC candidates 176087, 176105, 176042, 176017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| DoomSpawn · - | — | set\_timer "start", 1000 |
| DoomTimer · 9 | e.timer == "start" | signal an\_unearthly\_wail · 176105, 1 • stop\_timer "start" |
| MasterSignal · 18 | e.signal == 1 | [L19 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/encounters/doomshade.lua#L19) Dark, Masters, unearthly, chanting, coming, begin, fills • set\_timer "hours", 10800000 • set\_timer "minutes", 1800000 |
| MasterSignal · 22 | e.signal == 2 | stop\_timer "minutes" |
| MasterSignal · 24 | e.signal == 3 | set\_timer "minutes", 1800000 |
| MasterSignal · 26 | e.signal == 4 | set\_timer "Timing", 1200000 |
| MasterSignal · 29 | e.signal == 5 | set\_timer "Doomshade", math.random(30000,300000) • stop\_timer "Timing" |
| MasterTimer · 36 | e.timer == "hours" | [L37 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/encounters/doomshade.lua#L37) Dark, Masters, unearthly, chanting, coming, begin, fills |
| MasterTimer · 38 | e.timer == "minutes" | signal A\_Dark\_Master · 176042, 1 |
| MasterTimer · 40 | e.timer == "Timing" | stop\_timer "Timing" |
| MasterTimer · 44 | e.timer == "Doomshade" | [L48 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/encounters/doomshade.lua#L48) throughout, tormented, released, tortured, echoes • stop\_timer "Doomshade" • stop\_timer "hours" • stop\_timer "minutes" • depop\_with\_timer 176087 • unique\_spawn #Doomshade · 176017, 0, 0, 120, -298, 5, 0 |
| DarkMasterSignal · 57 | e.signal == 1 | [L58 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/encounters/doomshade.lua#L58) chants, coming, doom |
| DarkMasterCombat · 63>64 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(176087) → e.joined | signal an\_unearthly\_wail · 176105, 2 |
| DarkMasterCombat · 63>66 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(176087) → otherwise | signal an\_unearthly\_wail · 176105, 3 |
| DarkMasterDeath · 73>76 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(176087) → master == 1 | signal an\_unearthly\_wail · 176105, 4 |
| DarkMasterDeath · 73>78 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(176087) → master == 4 and mastertimer == 1 | signal an\_unearthly\_wail · 176105, 5 |
| DoomShadeSpawn · - | — | set\_timer "depop", 3600000 |
| DoomShadeTimer · 89 | e.timer == "depop" | depop |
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

## T05415

**Radir Fireshower** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/Radir_Fireshower.lua)

NPC candidates 176005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn Spirit\_of\_Radir · 176019, 0, 0, -2037, -765, -17, 0 |

## T05425

**remains of Vah Kerrath** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/remains_of_Vah_Kerrath.lua)

NPC candidates 176013

**Inputs** · hail / vex thal \| dark prophet / vex thal / dark prophet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/remains_of_Vah_Kerrath.lua#L3) Fleshy, anguish, eternal, cursed, mortal, live · directions, question |
| event\_say · 4>5>6 | e.message:findi("vex thal") or e.message:findi("dark prophet") → player:GetFactionValue(NPC) \>= 1000 → e.message:findi("vex thal") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/remains_of_Vah_Kerrath.lua#L7) Akelha, throughout, powerful, prophets, talisman, possess |
| event\_say · 4>5>8 | e.message:findi("vex thal") or e.message:findi("dark prophet") → player:GetFactionValue(NPC) \>= 1000 → e.message:findi("dark prophet") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/remains_of_Vah_Kerrath.lua#L9) Vex, Thal, circulated, eternally, prophets, ancient, leading · request, hunt, directions, gratitude |
| event\_say · 4>11 | e.message:findi("vex thal") or e.message:findi("dark prophet") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/remains_of_Vah_Kerrath.lua#L12) Since, Elysian, Destroy, discoveries, whisperling, discovered, protection, releasing · request, hunt, standing |
| event\_say · 4>13 | e.message:findi("vex thal") or e.message:findi("dark prophet") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/remains_of_Vah_Kerrath.lua#L14) Begone, corruptor, spirits, allies, sight · standing |
| event\_trade · 22 | Soul Essence of Aten Ha Ra #8365 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/remains_of_Vah_Kerrath.lua#L23) blessing, expected, always, done · request · variable • QuestReward Talisman of Vah Kerrath #8364 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 25 | Elysian Skull #28102 + Elysian Skull #28102 + Elysian Skull #28102 + Elysian Skull #28102 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/remains_of_Vah_Kerrath.lua#L26) Clear, distractions, whisperlings, knowledge, worthy, done · standing • Faction Whisperling #1520 5 • Faction Akheva #1521 -1 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05426

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "swarmcaller" |
| file · - | — | load\_encounter "doomshade" |

## T05416

**Shak Dathor** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/Shak_Dathor.lua)

NPC candidates 176018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(100) \< 3 | spawn2 Shak\_Dathor\_Warlord · 176100, 77, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T05417

**Spirit of Radir** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/Spirit_of_Radir.lua)

NPC candidates 176019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_timer · 8 | e.timer == "depop" | depop |

## T05418

**Spirit of Tawro** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/Spirit_of_Tawro.lua)

NPC candidates 176020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 900000 |
| event\_timer · 8 | e.timer == "depop" | depop |

## T05424

**swarmcaller** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/encounters/swarmcaller.lua)

NPC candidates 176007, 176009, 176000, 176001, 176008, 176004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CallerDeath · - | — | signal Swarmcontroller · 176009, 1 |
| CallerSignal · 8 | e.signal == 1 | set\_timer "counting", 90000 |
| CallerTimer · - | — | set\_timer "counting", 300000 |
| CallerTimer · 16 | count == 1 | spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 487, 2281, 302, 135 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 455, 2253, 305, 64 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 475, 2229, 305, 14 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 504, 2258, 304, 184 |
| CallerTimer · 21 | count == 2 | spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 487, 2281, 302, 135 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 455, 2253, 305, 64 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 475, 2229, 305, 14 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 504, 2258, 304, 184 |
| CallerTimer · 26 | count == 3 | spawn2 eq.ChooseRandom(176001,176008,176004), 0, 0, 487, 2281, 302, 135 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 455, 2253, 305, 64 • spawn2 eq.ChooseRandom(176001,176008,176004), 0, 0, 475, 2229, 305, 14 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 504, 2258, 304, 184 |
| CallerTimer · 31 | count == 4 | spawn2 eq.ChooseRandom(176001,176008,176004), 0, 0, 487, 2281, 302, 135 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 455, 2253, 305, 64 • spawn2 eq.ChooseRandom(176001,176008,176004), 0, 0, 475, 2229, 305, 14 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 504, 2258, 304, 184 |
| CallerTimer · 36 | count == 5 | spawn2 eq.ChooseRandom(176001,176008,176004), 0, 0, 487, 2281, 302, 135 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 455, 2253, 305, 64 • spawn2 eq.ChooseRandom(176001,176008,176004), 0, 0, 475, 2229, 305, 14 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 504, 2258, 304, 184 |
| CallerTimer · 41 | count == 6 | spawn2 Netherbian\_Swarmlord · 176000, 0, 0, 482, 2254, 306, 128 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 455, 2253, 305, 64 • spawn2 #a\_netherbian\_ravager · 176001, 0, 0, 475, 2229, 305, 14 • spawn2 eq.ChooseRandom(176001,176008,176004), 0, 0, 504, 2258, 304, 184 • stop\_timer "counting" |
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

## T05419

**Tawro Icequake** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/umbral/Tawro_Icequake.lua)

NPC candidates 176006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn Spirit\_of\_Tawro · 176020, 0, 0, 60, 2899, 352, 128 |

