# Plane of Air · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Castellan of Air](#q03075) · [A Marauding Stormrider](#q03076) · [A Phoenix Breezewing](#q03077) · [A Phoenix Gustlet](#q03078) · [A Phoenix Scorchlet](#q03079) · [A Phoenix Searedwing](#q03080) · [A Vengeful Airspirit](#q03081) · [Arch Mage Alchtonion](#q03082) · [Baltaldor the Cursed](#q03067) · [Chamberlain Escalardian](#q03068) · [Constable Alranderisan](#q03069) · [Constable Belecohen](#q03070) · [Constable Ferabalen](#q03071) · [Dust](#q03085) · [Essence of Air](#q03083) · [Gakamenial Fir\`Disralsi](#q03072) · [Mist](#q03086) · [player](#q03091) · [POACastellanController](#q03084) · [Queen Silandria](#q03073) · [Rinturion Windblade](#q03074) · [script init](#q03092) · [Smoke](#q03087) · [storm ent](#q03093) · [TravelTrash](#q03088) · [Wind](#q03089) · [Xegony](#q03090)

## Q03075

**A Castellan of Air** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/A_Castellan_of_Air.lua)

NPC candidates 215000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal POACastellanController · CONTROLLER\_TYPE, 1 |
| event\_death\_complete · - | — | signal #Constable\_Alranderisan · 215383, e.killer.ID, 1000 |
| event\_death\_complete · - | — | signal #Constable\_Belecohen · 215384, e.killer.ID, 1000 |
| event\_death\_complete · - | — | signal #Constable\_Ferabalen · 215385, e.killer.ID, 1000 |
| event\_death\_complete · 16 | roll \< 6 and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(INLOKHER\_TYPE) | spawn2 #Inlokher\_the\_Warlord · INLOKHER\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | spawn2 A\_Vengeful\_Airspirit · 215413, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## Q03076

**A Marauding Stormrider** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/A_Marauding_Stormrider.lua)

NPC candidates 215426

Source text matches [T02841](../../zones/poair/t-poair.md#t02841). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03077

**A Phoenix Breezewing** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/A_Phoenix_Breezewing.lua)

NPC candidates 215058

Source text matches [T02842](../../zones/poair/t-poair.md#t02842). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03078

**A Phoenix Gustlet** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/A_Phoenix_Gustlet.lua)

NPC candidates 215412

Source text matches [T02843](../../zones/poair/t-poair.md#t02843). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03079

**A Phoenix Scorchlet** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/A_Phoenix_Scorchlet.lua)

NPC candidates 215431

Source text matches [T02844](../../zones/poair/t-poair.md#t02844). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03080

**A Phoenix Searedwing** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/A_Phoenix_Searedwing.lua)

NPC candidates 215028

Source text matches [T02845](../../zones/poair/t-poair.md#t02845). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03081

**A Vengeful Airspirit** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/A_Vengeful_Airspirit.lua)

NPC candidates 215413

Source text matches [T02846](../../zones/poair/t-poair.md#t02846). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03082

**Arch Mage Alchtonion** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/Arch_Mage_Alchtonion.lua)

NPC candidates 215011

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| event\_combat · 4 | otherwise | stop\_timer "drophate" |
| event\_combat · 4>12 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| event\_timer · 21 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |

## Q03067

**Baltaldor the Cursed** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/%23Baltaldor_the_Cursed.lua)

NPC candidates 215054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| event\_combat · 4 | otherwise | stop\_timer "drophate" |
| event\_combat · 4>12 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| event\_timer · 21 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |

## Q03068

**Chamberlain Escalardian** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/%23Chamberlain_Escalardian.lua)

NPC candidates 215411

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | depop\_with\_timer 215418 |
| event\_signal · 7 | client and client.valid | AddToHateList client, 1 |
| event\_combat · 13 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| event\_combat · 15 | otherwise | stop\_timer "drophate" |
| event\_combat · 15>23 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| event\_timer · 32 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |

## Q03069

**Constable Alranderisan** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/%23Constable_Alranderisan.lua)

NPC candidates 215383

Source text matches [T02834](../../zones/poair/t-poair.md#t02834). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03070

**Constable Belecohen** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/%23Constable_Belecohen.lua)

NPC candidates 215384

Source text matches [T02835](../../zones/poair/t-poair.md#t02835). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03071

**Constable Ferabalen** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/%23Constable_Ferabalen.lua)

NPC candidates 215385

Source text matches [T02836](../../zones/poair/t-poair.md#t02836). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03085

**Dust** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/encounters/Dust.lua)

NPC candidates 215428, 215422, 215043, 215044, 215045, 215060, 215402, 215400, 215401, 215375, 215417, 215394

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| FinishAttempt · 37 | controller.valid | stop\_timer "air\_attempt\_end", controller |
| FailAttempt · - | — | stop\_timer "air\_attempt\_end" |
| FailAttempt · - | — | stop\_timer "1h\_despawn" |
| FailAttempt · - | — | ToggleErraticSpawns ToggleErraticSpawns false |
| FailAttempt · - | — | depop\_all ERRATIC\_TYPE |
| FailAttempt · - | — | depop\_all ARCHWALKER\_TYPE |
| FailAttempt · - | — | depop\_all SPAWN\_TYPE |
| FailAttempt · - | — | depop\_all PH\_TYPE |
| FailAttempt · - | — | depop\_all SIGISMOND\_TYPE |
| FailAttempt · - | — | set\_timer TIMER, math.max(1, expires + 900 - os.time()) \* 1000 |
| CheckIsland · 66 | elist:GetSpawnByID(id).NPC.valid | set\_timer TIMER, 1080000 |
| CheckIsland · 72 | eq.get\_zone\_guild\_id() ~= 1 and attemptEnds == 0 and not retryPending | set\_timer "air\_attempt\_end", 10800000 |
| CheckIsland · - | — | set\_timer TIMER, 237600000 |
| ControllerSpawn · - | — | set\_timer TIMER, 1084000 |
| ControllerTimer · 86>87 | e.timer == "air\_attempt\_end" → attemptEnds \> 0 | FailAttempt FailAttempt attemptEnds |
| ControllerTimer · 90>92 | e.timer == TIMER → eventActive | depop\_all ERRATIC\_TYPE • depop\_all ARCHWALKER\_TYPE • depop\_all SPAWN\_TYPE • depop\_all PH\_TYPE • ToggleErraticSpawns ToggleErraticSpawns false • set\_timer TIMER, 1080000 |
| ControllerTimer · 90 | e.timer == TIMER | RepopIsland RepopIsland ISLAND\_SPAWNIDS |
| ControllerTimer · 112>113>114 | e.timer == "1h\_despawn" → eq.get\_zone\_guild\_id() ~= 1 → dustEnds \> 0 | FailAttempt FailAttempt dustEnds |
| ControllerTimer · 112 | e.timer == "1h\_despawn" | depop\_all ERRATIC\_TYPE • depop\_all ARCHWALKER\_TYPE • depop\_all SPAWN\_TYPE • stop\_timer e.timer |
| SpawnArchwalker · - | — | spawn2 A\_Vorladien\_Archwalker · ARCHWALKER\_TYPE, 0, 0, -452, 640, 437.576, 10 |
| ControllerSignal · 149>171 | e.signal == 1 → CheckIsland() | SpawnArchwalker SpawnArchwalker • ToggleErraticSpawns ToggleErraticSpawns true • set\_timer "1h\_despawn", 3600000 |
| ControllerSignal · 180>182>183 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(SPAWN\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(ARCHWALKER\_TYPE) → archwalkerKills \< 3 | SpawnArchwalker SpawnArchwalker |
| ControllerSignal · 180>182>185>194 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(SPAWN\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(ARCHWALKER\_TYPE) → otherwise → otherwise | unique\_spawn An\_Ominous\_Recluse · PH\_TYPE, 0, 0, -400, 889, 433.6, 131 • ToggleErraticSpawns ToggleErraticSpawns false |
| ControllerSignal · 180>182>185 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(SPAWN\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(ARCHWALKER\_TYPE) → otherwise | stop\_timer "1h\_despawn" |
| IslandDeath · - | — | signal POASpiderController · CONTROLLER\_TYPE, 1 |
| ErraticSpawn · - | — | MoveTo moveX, moveY, moveZ, -1, false |
| ErraticSpawn · - | — | set\_timer "move", 10000 |
| ErraticTimer · 215>223 | not NPC:IsEngaged() → boss.valid and boss:IsEngaged() | MoveTo boss.X, boss.Y, boss.Z - 3, -1, false |
| ArchwalkerDeath · 236 | archwalkerKills \< 4 | spawn2 A\_Vorladien\_Spawn · SPAWN\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| ArchwalkerDeath · 236>241 | archwalkerKills \< 4 → ent.ent:IsClient() | AddToHateList ent.ent, 1 |
| SpawnDeath · - | — | signal POASpiderController · CONTROLLER\_TYPE, 2 |
| BossDeathComplete · - | — | FinishAttempt FinishAttempt e |
| BossDeathComplete · - | — | ToggleErraticSpawns ToggleErraticSpawns false |
| BossDeathComplete · - | — | unique\_spawn #Avatar\_of\_Dust · AVATAR\_TYPE, 0, 0, 1671, 527, 344, 192 |
| BossDeathComplete · - | — | depop\_with\_timer GUY\_TYPE |
| AvatarSpawn · - | — | [L262 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/encounters/Dust.lua#L262) Elementals, Air, Dust, defense, call, land |
| AvatarSpawn · - | — | set\_timer "depop", 9000000 |
| AvatarCombat · 267 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| AvatarCombat · 270 | otherwise | stop\_timer "drophate" |
| AvatarCombat · 270>279 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| AvatarTimer · 287 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| AvatarTimer · 300 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.death\_complete PH\_TYPE FinishAttempt |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.spawn CONTROLLER\_TYPE ControllerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.signal CONTROLLER\_TYPE ControllerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.death CRYSTALLINE\_TYPE IslandDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.death PRISTINE\_TYPE IslandDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.death WEBSPINNER\_TYPE IslandDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.death LOSSENMACHAR\_TYPE IslandDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.spawn ERRATIC\_TYPE ErraticSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.timer ERRATIC\_TYPE ErraticTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.death ARCHWALKER\_TYPE ArchwalkerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.death SPAWN\_TYPE SpawnDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.death\_complete SIGISMOND\_TYPE BossDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.combat SIGISMOND\_TYPE AvatarCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.timer SIGISMOND\_TYPE AvatarTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.spawn GUY\_TYPE GuySpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.spawn AVATAR\_TYPE AvatarSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.combat AVATAR\_TYPE AvatarCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.timer AVATAR\_TYPE AvatarTimer |

## Q03083

**Essence of Air** · say, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/Essence_of_Air.lua)

NPC candidates 215432

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 26 | e.timer == "depop" | depop |
| event\_say · 34 | flags \>= FLAG\_LIMIT | depop |
| event\_say · 36>38 | ProjectionEligibility.CanFlag(NPC, player) and e.message:findi("hail") → not player:HasItem(29164) and not player:HasItem(29165) | SummonCursorItem Amorphous Cloud of Air #29164 |
| event\_say · 36>43 | ProjectionEligibility.CanFlag(NPC, player) and e.message:findi("hail") → flags \>= FLAG\_LIMIT | depop |

## Q03072

**Gakamenial Fir\`Disralsi** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/%23Gakamenial_Fir%60Disralsi.lua)

NPC candidates 215024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| event\_combat · 4 | otherwise | stop\_timer "drophate" |
| event\_combat · 4>12 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| event\_timer · 21 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |

## Q03086

**Mist** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/encounters/Mist.lua)

NPC candidates 215429, 215423, 215026, 215450, 215027, 215058, 215028, 215324, 215397, 215398, 215399, 215393

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| FinishAttempt · 36 | controller.valid | stop\_timer "air\_attempt\_end", controller |
| FailAttempt · - | — | stop\_timer "air\_attempt\_end" |
| FailAttempt · - | — | depop\_all FIRESURGER\_TYPE |
| FailAttempt · - | — | depop\_all WINDSURGER\_TYPE |
| FailAttempt · - | — | depop\_all BOSS\_TYPE |
| FailAttempt · - | — | depop\_all PH\_TYPE |
| FailAttempt · - | — | set\_timer TIMER, math.max(1, expires + 900 - os.time()) \* 1000 |
| CheckIsland · 62 | elist:GetSpawnByID(id).NPC.valid | set\_timer TIMER, 1080000 |
| CheckIsland · 68 | eq.get\_zone\_guild\_id() ~= 1 and attemptEnds == 0 and not retryPending | set\_timer "air\_attempt\_end", 10800000 |
| CheckIsland · - | — | set\_timer TIMER, 237600000 |
| ControllerSpawn · - | — | set\_timer TIMER, 1083000 |
| ControllerTimer · 81>82 | e.timer == "air\_attempt\_end" → attemptEnds \> 0 | FailAttempt FailAttempt attemptEnds |
| ControllerTimer · 85>87 | e.timer == TIMER → eventActive | depop\_all FIRESURGER\_TYPE • depop\_all WINDSURGER\_TYPE • depop\_all BOSS\_TYPE • depop\_all PH\_TYPE • set\_timer TIMER, 1080000 |
| ControllerTimer · 85 | e.timer == TIMER | RepopIsland RepopIsland ISLAND\_SPAWNIDS |
| ControllerSignal · 107>112 | e.signal == 1 → CheckIsland() | spawn2 A\_Phoenix\_Firesurger · FIRESURGER\_TYPE, 0, 0, locs\[1\], locs\[2\], locs\[3\], locs\[4\] |
| ControllerSignal · 122>125 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(FIRESURGER\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(WINDSURGER\_TYPE) | spawn2 A\_Phoenix\_Windsurger · WINDSURGER\_TYPE, 0, 0, locs\[1\], locs\[2\], locs\[3\], locs\[4\] |
| ControllerSignal · 132>135>137 | e.signal == 3 → not elist:IsMobSpawnedByNpcTypeID(WINDSURGER\_TYPE) → elist:IsMobSpawnedByNpcTypeID(GUY\_TYPE) | unique\_spawn Melernil\_Faal\`Armanna · BOSS\_TYPE, 0, 0, 326, -718, 441, 128 |
| ControllerSignal · 132>135>139 | e.signal == 3 → not elist:IsMobSpawnedByNpcTypeID(WINDSURGER\_TYPE) → otherwise | unique\_spawn A\_Firewing\_Imitor · PH\_TYPE, 0, 0, 326, -718, 441, 128 |
| IslandDeath · - | — | signal POAPhoenixController · CONTROLLER\_TYPE, 1 |
| WizWindDeath · - | — | spawn2 Ardent\_Phoenix\_of\_Xegony · ARDENT\_TYPE, 0, 0, 592, -655, 440.817, 32 |
| WizWindDeath · - | — | spawn2 Ardent\_Phoenix\_of\_Xegony · ARDENT\_TYPE, 0, 0, 618, -667, 442.988, 0 |
| FiresurgerDeath · - | — | signal POAPhoenixController · CONTROLLER\_TYPE, 2 |
| WindsurgerDeath · - | — | signal POAPhoenixController · CONTROLLER\_TYPE, 3 |
| BossDeathComplete · - | — | FinishAttempt FinishAttempt e |
| BossDeathComplete · - | — | unique\_spawn #Avatar\_of\_Mist · AVATAR\_TYPE, 0, 0, -1573, -570, 356.125, 192 |
| BossDeathComplete · - | — | depop\_with\_timer GUY\_TYPE |
| AvatarSpawn · - | — | [L171 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/encounters/Mist.lua#L171) Leave, understand, possibly, foolish, events, mortal · standing |
| AvatarSpawn · - | — | set\_timer "depop", 9000000 |
| AvatarCombat · 176 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| AvatarCombat · 179 | otherwise | stop\_timer "drophate" |
| AvatarCombat · 179>188 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| AvatarTimer · 196 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| AvatarTimer · 209 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.death\_complete PH\_TYPE FinishAttempt |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.spawn CONTROLLER\_TYPE ControllerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.signal CONTROLLER\_TYPE ControllerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.death WIND\_TYPE IslandDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.death WIZ\_WIND\_TYPE WizWindDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.death SERVITOR\_TYPE IslandDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.death BREEZEWING\_TYPE IslandDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.death SEAREDWING\_TYPE IslandDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.death CALEBGROTHIEL\_TYPE IslandDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.death FIRESURGER\_TYPE FiresurgerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.death WINDSURGER\_TYPE WindsurgerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.death\_complete BOSS\_TYPE BossDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.combat BOSS\_TYPE AvatarCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.timer BOSS\_TYPE AvatarTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.spawn AVATAR\_TYPE AvatarSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.combat AVATAR\_TYPE AvatarCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.timer AVATAR\_TYPE AvatarTimer |

## Q03091

**player** · quest lead, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Authorize · - | — | GetAuthorizationKey GetAuthorizationKey client |
| HasAuthorization · - | — | GetAuthorizationKey GetAuthorizationKey client |
| SpawnRainbowRecluses · - | — | spawn2 A\_Prismatic\_Recluse · PRISMATIC\_RECLUSE, 0, 0, loc\[1\], loc\[2\], loc\[3\], 130 |
| SpawnRainbowRecluses · 62 | npc and npc.valid | SetEntityVariable RAINBOW\_RECLUSE\_TAG, "1" |
| MoveGroup · 72>76>77 | group and group:GroupCount() \> 0 → member.valid → member:CalculateDistance(client.X, client.Y, client.Z) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 91>97>99 | raid and raid.valid → member and member.valid and raid:GetGroup(member.Name) == raidGroupID → member:CalculateDistance(client.X, client.Y, client.Z) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 112 | otherwise | MovePC zone, x, y, z, h\*2 |
| event\_click\_door · 137 | has\_key and not client.GM and not client:KeyRingCheck(WIND\_ETCHED\_KEY) | KeyRingAdd WIND\_ETCHED\_KEY |
| event\_click\_door · 142 | has\_key or has\_keyring\_key | Authorize Authorize client, grants, duration |
| event\_click\_door · 146 | has\_key or has\_keyring\_key or HasAuthorization(client, grants) or client.GM | MovePC 215, -617, 5, 1450, 64 \* 2 |
| event\_click\_door · 159 | is\_mini\_rainbow | SpawnRainbowRecluses SpawnRainbowRecluses |

## Q03084

**POACastellanController** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/POACastellanController.lua)

NPC candidates 215419

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SaveProgress · - | — | set\_data ProgressKey(), table.concat({t.first,kills,spawns\[1\],spawns\[2\],spawns\[3\], signals\[2\] or 0,signals\[3\] or 0,signals\[4\] or 0,final\_type,final\_dead and 1 or 0},"\|"), "172800" • ProgressKey ProgressKey |
| LoadProgress · - | — | ProgressKey ProgressKey |
| TrashState · - | — | LoadProgress LoadProgress t |
| RestorePending · - | — | TrashState TrashState |
| RestorePending · 61 | kills\>=i\*5 and not signals\[death\_signal\[id\]\] | unique\_spawn id, 0, 0, loc\[1\], loc\[2\], loc\[3\], 0 |
| RestorePending · 65 | final\_type~=0 and not final\_dead | unique\_spawn final\_type, 0, 0, 457, 412, -88.622, 0 |
| RepopIsland · - | — | TrashState TrashState |
| RepopIsland · 70 | t and os.time()\<t.deadline | set\_timer "castellan\_repop", math.max(1,t.deadline-os.time())\*1000 |
| RepopIsland · - | — | SaveProgress SaveProgress t |
| CheckMode · 111 | mode\_epoch~=nil and (mode\_epoch~=t.epoch or (mode\_active and not t.active)) | set\_timer "castellan\_repop", Trash.NORMAL\*1000 |
| event\_spawn · 119 | RaidContentEnabled() | TrashState TrashState • set\_timer "castellan\_repop", t and math.max(1,t.deadline\>os.time() and t.deadline-os.time() or Trash.BASE)\*1000 or 1080000 |
| event\_spawn · 119>121 | RaidContentEnabled() → eq.get\_zone\_guild\_id()\>1 | CheckMode CheckMode • set\_timer "castellan\_mode", 30000 |
| event\_spawn · 119>123 | RaidContentEnabled() → t | set\_timer "castellan\_restore", 1000 |
| event\_timer · 128 | not RaidContentEnabled() | stop\_timer e.timer |
| event\_timer · 133 | e.timer=="castellan\_mode" | CheckMode CheckMode |
| event\_timer · 134 | e.timer=="castellan\_restore" | stop\_timer e.timer • RestorePending RestorePending |
| event\_timer · 135 | e.timer == "castellan\_repop" | RepopIsland RepopIsland |
| event\_signal · - | — | TrashState TrashState |
| event\_signal · 146>147 | e.signal==5 → t | SaveProgress SaveProgress t |
| event\_signal · 150>152 | e.signal == 1 → t and os.time()\<t.deadline | set\_timer "castellan\_repop", math.max(1,t.deadline-os.time())\*1000 |
| event\_signal · 150>154 | e.signal == 1 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(CASTELLAN\_TYPE) | set\_timer "castellan\_repop", 1080000 |
| event\_signal · 150>156 | e.signal == 1 → otherwise | set\_timer "castellan\_repop", 10800000 |
| event\_signal · 150>175 | e.signal == 1 → t | unique\_spawn t, 0, 0, LOCS\[t\]\[1\], LOCS\[t\]\[2\], LOCS\[t\]\[3\], 0 |
| event\_signal · 183>186>191>193 | otherwise → signals\[2\] and signals\[3\] and signals\[4\] and (not t or final\_type==0) → not elist:IsMobSpawnedByNpcTypeID(CHAMBERLAIN\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(APPRENTICE\_TYPE) → elist:IsMobSpawnedByNpcTypeID(ARMOR\_GUY\_TYPE) | spawn2 #Chamberlain\_Escalardian · CHAMBERLAIN\_TYPE, 0, 0, 457, 412, -88.622, 0 |
| event\_signal · 183>186>191>196 | otherwise → signals\[2\] and signals\[3\] and signals\[4\] and (not t or final\_type==0) → not elist:IsMobSpawnedByNpcTypeID(CHAMBERLAIN\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(APPRENTICE\_TYPE) → otherwise | spawn2 #A\_Chamberlain\`s\_Apprentice · APPRENTICE\_TYPE, 0, 0, 457, 412, -88.622, 0 |
| event\_signal · - | — | SaveProgress SaveProgress t |

## Q03073

**Queen Silandria** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/%23Queen_Silandria.lua)

NPC candidates 215003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| event\_combat · 4 | otherwise | stop\_timer "drophate" |
| event\_combat · 4>12 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| event\_timer · 21 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |

## Q03074

**Rinturion Windblade** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/%23Rinturion_Windblade.lua)

NPC candidates 215034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| event\_combat · 4 | otherwise | stop\_timer "drophate" |
| event\_combat · 4>12 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| event\_timer · 21 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |

## Q03092

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · 4 | guild\_id \> 1 or (guild\_id == 1 and eq.guild\_one\_raid\_window\_open()) | load\_encounter "Wind" |
| file · 4 | guild\_id \> 1 or (guild\_id == 1 and eq.guild\_one\_raid\_window\_open()) | load\_encounter "Smoke" |
| file · 4 | guild\_id \> 1 or (guild\_id == 1 and eq.guild\_one\_raid\_window\_open()) | load\_encounter "Mist" |
| file · 4 | guild\_id \> 1 or (guild\_id == 1 and eq.guild\_one\_raid\_window\_open()) | load\_encounter "Dust" |
| file · 4 | guild\_id \> 1 or (guild\_id == 1 and eq.guild\_one\_raid\_window\_open()) | load\_encounter "Xegony" |
| file · 13 | guild\_id \> 1 | load\_encounter "TravelTrash" |

## Q03087

**Smoke** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/encounters/Smoke.lua)

NPC candidates 215427, 215421, 215012, 215039, 215395, 215447, 215448, 215449, 215396, 215392

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| FinishAttempt · 35 | controller.valid | stop\_timer "air\_attempt\_end", controller |
| FailAttempt · - | — | stop\_timer "air\_attempt\_end" |
| FailAttempt · - | — | depop\_all CHAMPION1\_TYPE |
| FailAttempt · - | — | depop\_all CHAMPION2\_TYPE |
| FailAttempt · - | — | depop\_all CHAMPION3\_TYPE |
| FailAttempt · - | — | depop\_all CHAMPION4\_TYPE |
| FailAttempt · - | — | depop\_all BOSS\_TYPE |
| FailAttempt · - | — | depop\_all PH\_TYPE |
| FailAttempt · - | — | set\_timer TIMER, math.max(1, expires + 900 - os.time()) \* 1000 |
| CheckIsland · 63 | elist:GetSpawnByID(id).NPC.valid | set\_timer TIMER, 1080000 |
| CheckIsland · 69 | eq.get\_zone\_guild\_id() ~= 1 and attemptEnds == 0 and not retryPending | set\_timer "air\_attempt\_end", 10800000 |
| CheckIsland · - | — | set\_timer TIMER, 237600000 |
| ControllerSpawn · - | — | set\_timer TIMER, 1082000 |
| ControllerTimer · 82>83 | e.timer == "air\_attempt\_end" → attemptEnds \> 0 | FailAttempt FailAttempt attemptEnds |
| ControllerTimer · 86 | e.timer == TIMER | depop\_all CHAMPION1\_TYPE • depop\_all CHAMPION2\_TYPE • depop\_all CHAMPION3\_TYPE • depop\_all CHAMPION4\_TYPE • depop\_all BOSS\_TYPE • depop\_all PH\_TYPE • set\_timer TIMER, 1080000 • RepopIsland RepopIsland ISLAND\_SPAWNIDS |
| ControllerSignal · 108>111 | e.signal == 1 → CHAMP\_LOCS\[kills\] | spawn2 CHAMP\_LOCS\[kills\]\[1\], 0, 0, CHAMP\_LOCS\[kills\]\[2\], CHAMP\_LOCS\[kills\]\[3\], CHAMP\_LOCS\[kills\]\[4\], CHAMP\_LOCS\[kills\]\[5\] |
| ControllerSignal · 108 | e.signal == 1 | CheckIsland CheckIsland |
| ControllerSignal · 137>140>144 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(CHAMPION1\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(CHAMPION2\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(CHAMPION3\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(CHAMPION4\_TYPE) → elist:IsMobSpawnedByNpcTypeID(GUY\_TYPE) | unique\_spawn An\_Elemental\_Masterpiece · BOSS\_TYPE, 0, 0, -445, -1284, 323, 0 |
| ControllerSignal · 137>140>153 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(CHAMPION1\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(CHAMPION2\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(CHAMPION3\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(CHAMPION4\_TYPE) → otherwise | unique\_spawn An\_Elemental\_Anomaly · PH\_TYPE, 0, 0, -445, -1284, 323, 0 |
| ConfusedDeath · - | — | signal POAElementalController · CONTROLLER\_TYPE, 1 |
| SwirlingDeath · - | — | signal POAElementalController · CONTROLLER\_TYPE, 1 |
| ChampionDeath · - | — | signal POAElementalController · CONTROLLER\_TYPE, 2 |
| BossDeathComplete · - | — | FinishAttempt FinishAttempt e |
| BossDeathComplete · - | — | unique\_spawn #Avatar\_of\_Smoke · AVATAR\_TYPE, 0, 0, 1396, -680, 18, 0 |
| BossDeathComplete · - | — | depop\_with\_timer GUY\_TYPE |
| AvatarSpawn · - | — | [L194 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/encounters/Smoke.lua#L194) intruders, pillage, longer, tested, allow |
| AvatarSpawn · - | — | set\_timer "depop", 9000000 |
| AvatarCombat · 199 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| AvatarCombat · 202 | otherwise | stop\_timer "drophate" |
| BossTimer · 209 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| AvatarTimer · 225 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| AvatarTimer · 238 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.death\_complete PH\_TYPE FinishAttempt |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.spawn CONTROLLER\_TYPE ControllerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.signal CONTROLLER\_TYPE ControllerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.death CONFUSED\_TYPE ConfusedDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.death SWIRLING\_TYPE SwirlingDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.death CHAMPION1\_TYPE ChampionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.death CHAMPION2\_TYPE ChampionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.death CHAMPION3\_TYPE ChampionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.death CHAMPION4\_TYPE ChampionDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.death\_complete BOSS\_TYPE BossDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.combat BOSS\_TYPE AvatarCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.timer BOSS\_TYPE BossTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.spawn AVATAR\_TYPE AvatarSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.combat AVATAR\_TYPE AvatarCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Smoke" Event.timer AVATAR\_TYPE AvatarTimer |

## Q03093

**storm ent** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/storm_ent.lua)

NPC candidates 215025

Source text matches [T02857](../../zones/poair/t-poair.md#t02857). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03088

**TravelTrash** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/encounters/TravelTrash.lua)

NPC candidates 215419

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| pulse · - | — | tracker tracker group |
| start · - | — | set\_timer TIMER, 1000, NPC |
| spawned · 25 | group | tracker tracker group |
| died · 30 | group and group~="castellan" | tracker tracker group |
| event\_encounter\_load · - | — | register\_npc\_event "TravelTrash" Event.spawn id spawned |
| event\_encounter\_load · - | — | register\_npc\_event "TravelTrash" Event.death\_complete id died |
| event\_encounter\_load · - | — | register\_npc\_event "TravelTrash" Event.spawn CONTROLLER start |
| event\_encounter\_load · - | — | register\_npc\_event "TravelTrash" Event.timer CONTROLLER callback |
| callback 42 · 43 | e.timer==TIMER | pulse pulse • set\_timer TIMER, 30000, NPC |
| event\_encounter\_load · - | — | register\_npc\_event "TravelTrash" Event.death\_complete id callback |
| callback 46 · - | — | signal POACastellanController · CONTROLLER, 5 |
| event\_encounter\_load · 49 | controller and controller.valid | start {self=controller} |

## Q03089

**Wind** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/encounters/Wind.lua)

NPC candidates 215425, 215420, 215013, 215002, 215014, 215386, 215387, 215424, 215388, 215390, 215391

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| FinishAttempt · 47 | controller.valid | stop\_timer "air\_attempt\_end", controller |
| FailAttempt · - | — | stop\_timer "air\_attempt\_end" |
| FailAttempt · - | — | depop\_all MENACING\_TYPE |
| FailAttempt · - | — | depop\_all PRIEST\_TYPE |
| FailAttempt · - | — | depop\_all SPORADIC\_TYPE |
| FailAttempt · - | — | depop\_all FAKE\_BOSS\_TYPE |
| FailAttempt · - | — | depop\_all BOSS\_TYPE |
| FailAttempt · - | — | depop\_all TRAP\_TYPE |
| FailAttempt · - | — | depop\_all PH\_TYPE |
| FailAttempt · - | — | set\_timer TIMER, math.max(1, expires + 900 - os.time()) \* 1000 |
| CheckIsland · 76 | elist:GetSpawnByID(id).NPC.valid | set\_timer TIMER, 1080000 |
| CheckIsland · 82 | eq.get\_zone\_guild\_id() ~= 1 and attemptEnds == 0 and not retryPending | set\_timer "air\_attempt\_end", 10800000 |
| CheckIsland · - | — | set\_timer TIMER, 237600000 |
| ControllerSpawn · - | — | set\_timer TIMER, 1081000 |
| ControllerTimer · 95>96 | e.timer == "air\_attempt\_end" → attemptEnds \> 0 | FailAttempt FailAttempt attemptEnds |
| ControllerTimer · 99>101 | e.timer == TIMER → eventActive | depop\_all MENACING\_TYPE • depop\_all PRIEST\_TYPE • depop\_all SPORADIC\_TYPE • depop\_all FAKE\_BOSS\_TYPE • depop\_all BOSS\_TYPE • depop\_all TRAP\_TYPE • depop\_all PH\_TYPE • set\_timer TIMER, 1080000 |
| ControllerTimer · 99 | e.timer == TIMER | RepopIsland RepopIsland |
| ControllerSignal · 124>130 | e.signal == 1 → CheckIsland() | spawn2 A\_Menacing\_Stormrider · MENACING\_TYPE, 0, 0, locs\[1\], locs\[2\], locs\[3\], 0 • MoveTo locs\[4\], locs\[5\], locs\[6\], locs\[7\], true • set\_timer "wake", t, mob • spawn2 Stormrider\_Priest\_of\_Destruction · PRIEST\_TYPE, 0, 0, -259, -677, 115, 211 |
| ControllerSignal · 155>158>163 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(SPORADIC\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(TRAP\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(BOSS\_TYPE) → elist:IsMobSpawnedByNpcTypeID(GUY\_TYPE) | spawn2 t, 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| ControllerSignal · 155>158>175 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(SPORADIC\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(TRAP\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(BOSS\_TYPE) → otherwise | spawn2 A\_Loathesome\_Stormclaw · PH\_TYPE, 0, 0, -369, -627, 105.75, 201 |
| IslandDeath · - | — | signal POAStormriderController · CONTROLLER\_TYPE, 1 |
| MenacingTimer · 188 | e.timer == "wake" | stop\_timer e.timer • set\_timer "move", 10000 |
| MenacingTimer · 188>198 | e.timer == "wake" → priest.valid and priest:IsEngaged() | MoveTo priest.X, priest.Y, priest.Z, -1, false |
| MenacingTimer · 188>200 | e.timer == "wake" → moveX | MoveTo moveX, moveY, moveZ, -1, false |
| MenacingTimer · 206>208>211 | e.timer == "move" → not NPC:IsEngaged() → priest.valid and priest:IsEngaged() | MoveTo priest.X, priest.Y, priest.Z, -1, false |
| PriestDeathComplete · - | — | depop\_all MENACING\_TYPE |
| PriestDeathComplete · - | — | spawn2 storm\_boss\_inv · TRAP\_TYPE, 0, 0, rollX, rollY, 115, 0 |
| TrapCombat · 230 | e.joined | spawn2 A\_Sporadic\_Stormrider · SPORADIC\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop |
| SporadicDeath · - | — | signal POAStormriderController · CONTROLLER\_TYPE, 2 |
| BossDeath · - | — | FinishAttempt FinishAttempt e |
| BossDeath · - | — | unique\_spawn #Avatar\_of\_Wind · AVATAR\_TYPE, 0, 0, -1591, 484, 15, 192 |
| BossDeath · - | — | depop\_with\_timer GUY\_TYPE |
| BossDeath · - | — | depop\_all FAKE\_BOSS\_TYPE |
| AvatarSpawn · - | — | [L248 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/encounters/Wind.lua#L248) certainly, allowed, defile, mortal, sacred |
| AvatarSpawn · - | — | set\_timer "depop", 9000000 |
| AvatarCombat · 253 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| AvatarCombat · 256 | otherwise | stop\_timer "drophate" |
| AvatarCombat · 256>265 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| AvatarTimer · 273 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| AvatarTimer · 286 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.death\_complete PH\_TYPE FinishAttempt |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.spawn CONTROLLER\_TYPE ControllerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.signal CONTROLLER\_TYPE ControllerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.death LIGHTNINGCLAW\_TYPE IslandDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.death MISCHIEVOUS\_TYPE IslandDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.death FEARSOME\_TYPE IslandDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.timer MENACING\_TYPE MenacingTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.death\_complete PRIEST\_TYPE PriestDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.combat TRAP\_TYPE TrapCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.death\_complete SPORADIC\_TYPE SporadicDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.death\_complete BOSS\_TYPE BossDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.combat BOSS\_TYPE AvatarCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.timer BOSS\_TYPE AvatarTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.spawn AVATAR\_TYPE AvatarSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.combat AVATAR\_TYPE AvatarCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Wind" Event.timer AVATAR\_TYPE AvatarTimer |

## Q03090

**Xegony** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poair/encounters/Xegony.lua)

NPC candidates 215056, 215004, 215005, 215053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| RepopEverything · - | — | depop\_all ARBITOR\_TYPE |
| RepopEverything · - | — | depop\_all HURIDAF\_TYPE |
| RepopEverything · - | — | depop\_all NUQUERNAL\_TYPE |
| RepopEverything · - | — | depop\_all RINDALER\_TYPE |
| RepopEverything · - | — | depop\_all WERUIS\_TYPE |
| RepopEverything · - | — | depop\_all WESREH\_TYPE |
| SpawnWave · 66>76 | not waves\[roll\] → npc.valid and npc.NPCTypeID == unnamedType | MoveTo xegony.X, xegony.Y, xegony.Z, -1, false |
| SpawnWave · 66 | not waves\[roll\] | spawn2 namedType, 0, 0, x, y, z, 0 • MoveTo xegony.X, xegony.Y, xegony.Z, -1, false |
| XegonySpawn · - | — | RepopEverything RepopEverything |
| XegonyCombat · 109 | e.joined | set\_timer "check\_hp", 6000 |
| XegonyCombat · 116 | otherwise | stop\_timer "check\_hp" • RepopEverything RepopEverything |
| XegonyTimer · 126>132 | e.timer == "check\_hp" → (HP\_TRIGGERS\[trigger\] == 99 and NPC.HP \< NPC.MaxHP) or NPC.HPRatio \<= HP\_TRIGGERS\[trigger\] | SpawnWave SpawnWave |
| AddCombat · 144 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| AddCombat · 146 | otherwise | stop\_timer "drophate" |
| AddTimer · 152 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.spawn XEGONY\_TYPE XegonySpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.combat XEGONY\_TYPE XegonyCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.timer XEGONY\_TYPE XegonyTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.death\_complete XEGONY\_TYPE XegonyDeathComplete |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.combat t\[1\] AddCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.timer t\[1\] AddTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.combat t\[2\] AddCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.timer t\[2\] AddTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.combat PRISMATIC\_TYPE AddCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.timer PRISMATIC\_TYPE AddTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.combat HIGH\_COUNCILMAN\_TYPE AddCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.timer HIGH\_COUNCILMAN\_TYPE AddTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.combat MUZLAKH\_TYPE AddCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Xegony" Event.timer MUZLAKH\_TYPE AddTimer |

