# Plane of Air · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Castellan of Air](#t02840) · [A Marauding Stormrider](#t02841) · [A Phoenix Breezewing](#t02842) · [A Phoenix Gustlet](#t02843) · [A Phoenix Scorchlet](#t02844) · [A Phoenix Searedwing](#t02845) · [A Vengeful Airspirit](#t02846) · [Arch Mage Alchtonion](#t02847) · [Baltaldor the Cursed](#t02832) · [Chamberlain Escalardian](#t02833) · [Constable Alranderisan](#t02834) · [Constable Belecohen](#t02835) · [Constable Ferabalen](#t02836) · [Dust](#t02850) · [Essence of Air](#t02848) · [Gakamenial Fir\`Disralsi](#t02837) · [Mist](#t02851) · [player](#t02855) · [POACastellanController](#t02849) · [Queen Silandria](#t02838) · [Rinturion Windblade](#t02839) · [script init](#t02856) · [Smoke](#t02852) · [storm ent](#t02857) · [Wind](#t02853) · [Xegony](#t02854)

## T02840

**A Castellan of Air** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/A_Castellan_of_Air.lua)

NPC candidates 215000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal POACastellanController · CONTROLLER\_TYPE, 1 |
| event\_death\_complete · - | — | signal #Constable\_Alranderisan · 215383, e.killer.ID, 1000 |
| event\_death\_complete · - | — | signal #Constable\_Belecohen · 215384, e.killer.ID, 1000 |
| event\_death\_complete · - | — | signal #Constable\_Ferabalen · 215385, e.killer.ID, 1000 |
| event\_death\_complete · 13 | roll \< 6 and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(INLOKHER\_TYPE) | spawn2 #Inlokher\_the\_Warlord · INLOKHER\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | spawn2 A\_Vengeful\_Airspirit · 215413, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T02841

**A Marauding Stormrider** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/A_Marauding_Stormrider.lua)

NPC candidates 215426

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 12000 |
| event\_timer · - | — | depop |

## T02842

**A Phoenix Breezewing** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/A_Phoenix_Breezewing.lua)

NPC candidates 215058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Phoenix\_Gustlet · 215412, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T02843

**A Phoenix Gustlet** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/A_Phoenix_Gustlet.lua)

NPC candidates 215412

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 14 | e.timer == "depop" and not NPC:Charmed() | depop |

## T02844

**A Phoenix Scorchlet** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/A_Phoenix_Scorchlet.lua)

NPC candidates 215431

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 14 | e.timer == "depop" and not NPC:Charmed() | depop |

## T02845

**A Phoenix Searedwing** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/A_Phoenix_Searedwing.lua)

NPC candidates 215028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Phoenix\_Scorchlet · 215431, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T02846

**A Vengeful Airspirit** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/A_Vengeful_Airspirit.lua)

NPC candidates 215413

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 14 | e.timer == "depop" and not NPC:Charmed() | depop |

## T02847

**Arch Mage Alchtonion** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/Arch_Mage_Alchtonion.lua)

NPC candidates 215011

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "drophate", 1000 |
| event\_combat · 4 | otherwise | stop\_timer "drophate" |
| event\_combat · 4>12 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |

## T02832

**Baltaldor the Cursed** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/%23Baltaldor_the_Cursed.lua)

NPC candidates 215054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "drophate", 1000 |
| event\_combat · 4 | otherwise | stop\_timer "drophate" |
| event\_combat · 4>12 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |

## T02833

**Chamberlain Escalardian** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/%23Chamberlain_Escalardian.lua)

NPC candidates 215411

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | depop\_with\_timer 215418 |
| event\_signal · 7 | client and client.valid | AddToHateList client, 1 |
| event\_combat · 13 | e.joined | set\_timer "drophate", 1000 |
| event\_combat · 15 | otherwise | stop\_timer "drophate" |
| event\_combat · 15>23 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |

## T02834

**Constable Alranderisan** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/%23Constable_Alranderisan.lua)

NPC candidates 215383

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3 | client and client.valid | AddToHateList client, 1 |
| event\_death\_complete · - | — | signal POACastellanController · 215419, 2 |
| event\_death\_complete · - | — | signal #Chamberlain\_Escalardian · 215411, e.killer.ID, 1000 |
| event\_death\_complete · - | — | signal #A\_Chamberlain\`s\_Apprentice · 215410, e.killer.ID, 1000 |

## T02835

**Constable Belecohen** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/%23Constable_Belecohen.lua)

NPC candidates 215384

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3 | client and client.valid | AddToHateList client, 1 |
| event\_death\_complete · - | — | signal POACastellanController · 215419, 3 |
| event\_death\_complete · - | — | signal #Chamberlain\_Escalardian · 215411, e.killer.ID, 1000 |
| event\_death\_complete · - | — | signal #A\_Chamberlain\`s\_Apprentice · 215410, e.killer.ID, 1000 |

## T02836

**Constable Ferabalen** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/%23Constable_Ferabalen.lua)

NPC candidates 215385

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3 | client and client.valid | AddToHateList client, 1 |
| event\_death\_complete · - | — | signal POACastellanController · 215419, 4 |
| event\_death\_complete · - | — | signal #Chamberlain\_Escalardian · 215411, e.killer.ID, 1000 |
| event\_death\_complete · - | — | signal #A\_Chamberlain\`s\_Apprentice · 215410, e.killer.ID, 1000 |

## T02850

**Dust** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/encounters/Dust.lua)

NPC candidates 215422, 215043, 215044, 215045, 215060, 215402, 215400, 215401, 215375, 215417, 215394

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CheckIsland · 40 | elist:GetSpawnByID(id).NPC.valid | set\_timer TIMER, 1080000 |
| CheckIsland · - | — | set\_timer TIMER, 10800000 |
| ControllerSpawn · - | — | set\_timer TIMER, 1084000 |
| ControllerTimer · 55>57 | e.timer == TIMER → eventActive | depop\_all ERRATIC\_TYPE • depop\_all ARCHWALKER\_TYPE • depop\_all SPAWN\_TYPE • depop\_all PH\_TYPE • ToggleErraticSpawns ToggleErraticSpawns false • set\_timer TIMER, 1080000 |
| ControllerTimer · 55 | e.timer == TIMER | RepopIsland RepopIsland ISLAND\_SPAWNIDS |
| ControllerTimer · 76 | e.timer == "1h\_despawn" | depop\_all ERRATIC\_TYPE • depop\_all ARCHWALKER\_TYPE • depop\_all SPAWN\_TYPE • stop\_timer e.timer |
| SpawnArchwalker · - | — | spawn2 A\_Vorladien\_Archwalker · ARCHWALKER\_TYPE, 0, 0, -452, 640, 437.576, 10 |
| ControllerSignal · 104>126 | e.signal == 1 → CheckIsland() | SpawnArchwalker SpawnArchwalker • ToggleErraticSpawns ToggleErraticSpawns true • set\_timer "1h\_despawn", 3600000 |
| ControllerSignal · 135>137>138 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(SPAWN\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(ARCHWALKER\_TYPE) → archwalkerKills \< 3 | SpawnArchwalker SpawnArchwalker |
| ControllerSignal · 135>137>140>149 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(SPAWN\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(ARCHWALKER\_TYPE) → otherwise → otherwise | unique\_spawn An\_Ominous\_Recluse · PH\_TYPE, 0, 0, -400, 889, 433.6, 131 • ToggleErraticSpawns ToggleErraticSpawns false |
| ControllerSignal · 135>137>140 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(SPAWN\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(ARCHWALKER\_TYPE) → otherwise | stop\_timer "1h\_despawn" |
| IslandDeath · - | — | signal POASpiderController · CONTROLLER\_TYPE, 1 |
| ErraticSpawn · - | — | MoveTo moveX, moveY, moveZ, -1, false |
| ErraticSpawn · - | — | set\_timer "move", 10000 |
| ErraticTimer · 170>178 | not NPC:IsEngaged() → boss.valid and boss:IsEngaged() | MoveTo boss.X, boss.Y, boss.Z - 3, -1, false |
| ArchwalkerDeath · 191 | archwalkerKills \< 4 | spawn2 A\_Vorladien\_Spawn · SPAWN\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| ArchwalkerDeath · 191>196 | archwalkerKills \< 4 → ent.ent:IsClient() | AddToHateList ent.ent, 1 |
| SpawnDeath · - | — | signal POASpiderController · CONTROLLER\_TYPE, 2 |
| BossDeathComplete · - | — | ToggleErraticSpawns ToggleErraticSpawns false |
| BossDeathComplete · - | — | unique\_spawn #Avatar\_of\_Dust · AVATAR\_TYPE, 0, 0, 1671, 527, 344, 192 |
| BossDeathComplete · - | — | depop\_with\_timer GUY\_TYPE |
| AvatarSpawn · - | — | [L216 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/encounters/Dust.lua#L216) Elementals, Air, Dust, defense, call, land |
| AvatarSpawn · - | — | set\_timer "depop", 2700000 |
| AvatarCombat · 221 | e.joined | set\_timer "drophate", 1000 |
| AvatarCombat · 224 | otherwise | stop\_timer "drophate" |
| AvatarCombat · 224>233 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| AvatarTimer · 251 | e.timer == "depop" | depop |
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
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.combat SIGISMOND\_TYPE AvatarCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Mist" Event.timer SIGISMOND\_TYPE AvatarTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.spawn GUY\_TYPE GuySpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.spawn AVATAR\_TYPE AvatarSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.combat AVATAR\_TYPE AvatarCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Dust" Event.timer AVATAR\_TYPE AvatarTimer |

## T02848

**Essence of Air** · say, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/Essence_of_Air.lua)

NPC candidates 215432

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 58 | e.timer == "depop" | depop |
| event\_say · 65>67 | ClientCanFlag(player) and e.message:findi("hail") → not player:HasItem(29164) and not player:HasItem(29165) | SummonCursorItem Amorphous Cloud of Air #29164 |
| event\_say · 65>72 | ClientCanFlag(player) and e.message:findi("hail") → flags \>= FLAG\_LIMIT | depop |

## T02837

**Gakamenial Fir\`Disralsi** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/%23Gakamenial_Fir%60Disralsi.lua)

NPC candidates 215024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "drophate", 1000 |
| event\_combat · 4 | otherwise | stop\_timer "drophate" |
| event\_combat · 4>12 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |

## T02851

**Mist** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/encounters/Mist.lua)

NPC candidates 215423, 215026, 215450, 215027, 215058, 215028, 215324, 215397, 215398, 215399, 215393

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CheckIsland · 41 | elist:GetSpawnByID(id).NPC.valid | set\_timer TIMER, 1080000 |
| CheckIsland · - | — | set\_timer TIMER, 10800000 |
| ControllerSpawn · - | — | set\_timer TIMER, 1083000 |
| ControllerTimer · 56>58 | e.timer == TIMER → eventActive | depop\_all FIRESURGER\_TYPE • depop\_all WINDSURGER\_TYPE • depop\_all BOSS\_TYPE • depop\_all PH\_TYPE • set\_timer TIMER, 1080000 |
| ControllerTimer · 56 | e.timer == TIMER | RepopIsland RepopIsland ISLAND\_SPAWNIDS |
| ControllerSignal · 72>77 | e.signal == 1 → CheckIsland() | spawn2 A\_Phoenix\_Firesurger · FIRESURGER\_TYPE, 0, 0, locs\[1\], locs\[2\], locs\[3\], locs\[4\] |
| ControllerSignal · 87>90 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(FIRESURGER\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(WINDSURGER\_TYPE) | spawn2 A\_Phoenix\_Windsurger · WINDSURGER\_TYPE, 0, 0, locs\[1\], locs\[2\], locs\[3\], locs\[4\] |
| ControllerSignal · 97>100>102 | e.signal == 3 → not elist:IsMobSpawnedByNpcTypeID(WINDSURGER\_TYPE) → elist:IsMobSpawnedByNpcTypeID(GUY\_TYPE) | unique\_spawn Melernil\_Faal\`Armanna · BOSS\_TYPE, 0, 0, 326, -718, 441, 128 |
| ControllerSignal · 97>100>104 | e.signal == 3 → not elist:IsMobSpawnedByNpcTypeID(WINDSURGER\_TYPE) → otherwise | unique\_spawn A\_Firewing\_Imitor · PH\_TYPE, 0, 0, 326, -718, 441, 128 |
| IslandDeath · - | — | signal POAPhoenixController · CONTROLLER\_TYPE, 1 |
| WizWindDeath · - | — | spawn2 Ardent\_Phoenix\_of\_Xegony · ARDENT\_TYPE, 0, 0, 592, -655, 440.817, 32 |
| WizWindDeath · - | — | spawn2 Ardent\_Phoenix\_of\_Xegony · ARDENT\_TYPE, 0, 0, 618, -667, 442.988, 0 |
| FiresurgerDeath · - | — | signal POAPhoenixController · CONTROLLER\_TYPE, 2 |
| WindsurgerDeath · - | — | signal POAPhoenixController · CONTROLLER\_TYPE, 3 |
| BossDeathComplete · - | — | unique\_spawn #Avatar\_of\_Mist · AVATAR\_TYPE, 0, 0, -1573, -570, 356.125, 192 |
| BossDeathComplete · - | — | depop\_with\_timer GUY\_TYPE |
| AvatarSpawn · - | — | [L135 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/encounters/Mist.lua#L135) Leave, understand, possibly, foolish, events, mortal · standing |
| AvatarSpawn · - | — | set\_timer "depop", 2700000 |
| AvatarCombat · 140 | e.joined | set\_timer "drophate", 1000 |
| AvatarCombat · 143 | otherwise | stop\_timer "drophate" |
| AvatarCombat · 143>152 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| AvatarTimer · 170 | e.timer == "depop" | depop |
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

## T02855

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| MoveGroup · 6>10>11 | group and group:GroupCount() \> 0 → member.valid → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 25>31>33 | raid and raid.valid → member and member.valid and raid:GetGroup(member.Name) == raidGroupID → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 46 | otherwise | MovePC zone, x, y, z, h\*2 |
| event\_click\_door · 63 | door\_id == 1 and NPC:GetItemIDAt(0) == 28638 | MoveGroup MoveGroup 215, NPC, 100, -617, 5, 1450, 64 |

## T02849

**POACastellanController** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/POACastellanController.lua)

NPC candidates 215419

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "castellan\_repop", 1080000 |
| event\_timer · 57 | e.timer == "castellan\_repop" | RepopIsland RepopIsland |
| event\_signal · 64>66 | e.signal == 1 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(CASTELLAN\_TYPE) | set\_timer "castellan\_repop", 1080000 |
| event\_signal · 64>68 | e.signal == 1 → otherwise | set\_timer "castellan\_repop", 10800000 |
| event\_signal · 64>83 | e.signal == 1 → t | unique\_spawn t, 0, 0, LOCS\[t\]\[1\], LOCS\[t\]\[2\], LOCS\[t\]\[3\], 0 |
| event\_signal · 91>94>99>101 | otherwise → signals\[2\] and signals\[3\] and signals\[4\] → not elist:IsMobSpawnedByNpcTypeID(CHAMBERLAIN\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(APPRENTICE\_TYPE) → elist:IsMobSpawnedByNpcTypeID(ARMOR\_GUY\_TYPE) | spawn2 #Chamberlain\_Escalardian · CHAMBERLAIN\_TYPE, 0, 0, 457, 412, -88.622, 0 |
| event\_signal · 91>94>99>103 | otherwise → signals\[2\] and signals\[3\] and signals\[4\] → not elist:IsMobSpawnedByNpcTypeID(CHAMBERLAIN\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(APPRENTICE\_TYPE) → otherwise | spawn2 #A\_Chamberlain\`s\_Apprentice · APPRENTICE\_TYPE, 0, 0, 457, 412, -88.622, 0 |

## T02838

**Queen Silandria** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/%23Queen_Silandria.lua)

NPC candidates 215003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "drophate", 1000 |
| event\_combat · 4 | otherwise | stop\_timer "drophate" |
| event\_combat · 4>12 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |

## T02839

**Rinturion Windblade** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/%23Rinturion_Windblade.lua)

NPC candidates 215034

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "drophate", 1000 |
| event\_combat · 4 | otherwise | stop\_timer "drophate" |
| event\_combat · 4>12 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |

## T02856

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Wind" |
| file · - | — | load\_encounter "Smoke" |
| file · - | — | load\_encounter "Mist" |
| file · - | — | load\_encounter "Dust" |
| file · - | — | load\_encounter "Xegony" |

## T02852

**Smoke** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/encounters/Smoke.lua)

NPC candidates 215421, 215012, 215039, 215395, 215447, 215448, 215449, 215396, 215392

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CheckIsland · 40 | elist:GetSpawnByID(id).NPC.valid | set\_timer TIMER, 1080000 |
| CheckIsland · - | — | set\_timer TIMER, 10800000 |
| ControllerSpawn · - | — | set\_timer TIMER, 1082000 |
| ControllerTimer · 55 | e.timer == TIMER | depop\_all CHAMPION1\_TYPE • depop\_all CHAMPION2\_TYPE • depop\_all CHAMPION3\_TYPE • depop\_all CHAMPION4\_TYPE • depop\_all BOSS\_TYPE • depop\_all PH\_TYPE • set\_timer TIMER, 1080000 • RepopIsland RepopIsland ISLAND\_SPAWNIDS |
| ControllerSignal · 71>74 | e.signal == 1 → CHAMP\_LOCS\[kills\] | spawn2 CHAMP\_LOCS\[kills\]\[1\], 0, 0, CHAMP\_LOCS\[kills\]\[2\], CHAMP\_LOCS\[kills\]\[3\], CHAMP\_LOCS\[kills\]\[4\], CHAMP\_LOCS\[kills\]\[5\] |
| ControllerSignal · 71 | e.signal == 1 | CheckIsland CheckIsland |
| ControllerSignal · 100>103>107 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(CHAMPION1\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(CHAMPION2\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(CHAMPION3\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(CHAMPION4\_TYPE) → elist:IsMobSpawnedByNpcTypeID(GUY\_TYPE) | unique\_spawn An\_Elemental\_Masterpiece · BOSS\_TYPE, 0, 0, -445, -1284, 323, 0 |
| ControllerSignal · 100>103>116 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(CHAMPION1\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(CHAMPION2\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(CHAMPION3\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(CHAMPION4\_TYPE) → otherwise | unique\_spawn An\_Elemental\_Anomaly · PH\_TYPE, 0, 0, -445, -1284, 323, 0 |
| ConfusedDeath · - | — | signal POAElementalController · CONTROLLER\_TYPE, 1 |
| SwirlingDeath · - | — | signal POAElementalController · CONTROLLER\_TYPE, 1 |
| ChampionDeath · - | — | signal POAElementalController · CONTROLLER\_TYPE, 2 |
| BossDeathComplete · - | — | unique\_spawn #Avatar\_of\_Smoke · AVATAR\_TYPE, 0, 0, 1396, -680, 18, 0 |
| BossDeathComplete · - | — | depop\_with\_timer GUY\_TYPE |
| AvatarSpawn · - | — | [L156 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/encounters/Smoke.lua#L156) intruders, pillage, longer, tested, allow |
| AvatarSpawn · - | — | set\_timer "depop", 2700000 |
| AvatarCombat · 161 | e.joined | set\_timer "drophate", 1000 |
| AvatarCombat · 164 | otherwise | stop\_timer "drophate" |
| AvatarTimer · 191 | e.timer == "depop" | depop |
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

## T02857

**storm ent** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/storm_ent.lua)

NPC candidates 215025

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2>6 | e.joined → NPC.Y \> -500 | spawn2 A\_Marauding\_Stormrider · 215426, 0, 0, x, y, 110, 0 • MoveTo -455, -272, 80, -1, true |
| event\_combat · 2>13 | e.joined → otherwise | spawn2 A\_Marauding\_Stormrider · 215426, 0, 0, x, y, 108, 0 • MoveTo -821, -701, 138, -1, true |
| event\_combat · 2 | e.joined | depop\_with\_timer |

## T02853

**Wind** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/encounters/Wind.lua)

NPC candidates 215420, 215013, 215002, 215014, 215386, 215387, 215424, 215388, 215390, 215391

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| CheckIsland · 52 | elist:GetSpawnByID(id).NPC.valid | set\_timer TIMER, 1080000 |
| CheckIsland · - | — | set\_timer TIMER, 10800000 |
| ControllerSpawn · - | — | set\_timer TIMER, 1081000 |
| ControllerTimer · 67>69 | e.timer == TIMER → eventActive | depop\_all MENACING\_TYPE • depop\_all PRIEST\_TYPE • depop\_all SPORADIC\_TYPE • depop\_all FAKE\_BOSS\_TYPE • depop\_all BOSS\_TYPE • depop\_all TRAP\_TYPE • depop\_all PH\_TYPE • set\_timer TIMER, 1080000 |
| ControllerTimer · 67 | e.timer == TIMER | RepopIsland RepopIsland |
| ControllerSignal · 86>92 | e.signal == 1 → CheckIsland() | spawn2 A\_Menacing\_Stormrider · MENACING\_TYPE, 0, 0, locs\[1\], locs\[2\], locs\[3\], 0 • MoveTo locs\[4\], locs\[5\], locs\[6\], locs\[7\], true • set\_timer "wake", t, mob • spawn2 Stormrider\_Priest\_of\_Destruction · PRIEST\_TYPE, 0, 0, -259, -677, 115, 211 |
| ControllerSignal · 117>120>125 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(SPORADIC\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(TRAP\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(BOSS\_TYPE) → elist:IsMobSpawnedByNpcTypeID(GUY\_TYPE) | spawn2 t, 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\] |
| ControllerSignal · 117>120>137 | e.signal == 2 → not elist:IsMobSpawnedByNpcTypeID(SPORADIC\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(TRAP\_TYPE) and not elist:IsMobSpawnedByNpcTypeID(BOSS\_TYPE) → otherwise | spawn2 A\_Loathesome\_Stormclaw · PH\_TYPE, 0, 0, -369, -627, 105.75, 201 |
| IslandDeath · - | — | signal POAStormriderController · CONTROLLER\_TYPE, 1 |
| MenacingTimer · 150 | e.timer == "wake" | stop\_timer e.timer • set\_timer "move", 10000 |
| MenacingTimer · 150>160 | e.timer == "wake" → priest.valid and priest:IsEngaged() | MoveTo priest.X, priest.Y, priest.Z, -1, false |
| MenacingTimer · 150>162 | e.timer == "wake" → moveX | MoveTo moveX, moveY, moveZ, -1, false |
| MenacingTimer · 168>170>173 | e.timer == "move" → not NPC:IsEngaged() → priest.valid and priest:IsEngaged() | MoveTo priest.X, priest.Y, priest.Z, -1, false |
| PriestDeathComplete · - | — | depop\_all MENACING\_TYPE |
| PriestDeathComplete · - | — | spawn2 storm\_boss\_inv · TRAP\_TYPE, 0, 0, rollX, rollY, 115, 0 |
| TrapCombat · 192 | e.joined | spawn2 A\_Sporadic\_Stormrider · SPORADIC\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop |
| SporadicDeath · - | — | signal POAStormriderController · CONTROLLER\_TYPE, 2 |
| BossDeath · - | — | unique\_spawn #Avatar\_of\_Wind · AVATAR\_TYPE, 0, 0, -1591, 484, 15, 192 |
| BossDeath · - | — | depop\_with\_timer GUY\_TYPE |
| BossDeath · - | — | depop\_all FAKE\_BOSS\_TYPE |
| AvatarSpawn · - | — | [L209 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/encounters/Wind.lua#L209) certainly, allowed, defile, mortal, sacred |
| AvatarSpawn · - | — | set\_timer "depop", 2700000 |
| AvatarCombat · 214 | e.joined | set\_timer "drophate", 1000 |
| AvatarCombat · 217 | otherwise | stop\_timer "drophate" |
| AvatarCombat · 217>226 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| AvatarTimer · 244 | e.timer == "depop" | depop |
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

## T02854

**Xegony** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/poair/encounters/Xegony.lua)

NPC candidates 215056, 215004, 215005, 215053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| RepopEverything · - | — | depop\_all ARBITOR\_TYPE |
| RepopEverything · - | — | depop\_all HURIDAF\_TYPE |
| RepopEverything · - | — | depop\_all NUQUERNAL\_TYPE |
| RepopEverything · - | — | depop\_all RINDALER\_TYPE |
| RepopEverything · - | — | depop\_all WERUIS\_TYPE |
| RepopEverything · - | — | depop\_all WESREH\_TYPE |
| SpawnWave · 64>74 | not waves\[roll\] → npc.valid and npc.NPCTypeID == unnamedType | MoveTo xegony.X, xegony.Y, xegony.Z, -1, false |
| SpawnWave · 64 | not waves\[roll\] | spawn2 namedType, 0, 0, x, y, z, 0 • MoveTo xegony.X, xegony.Y, xegony.Z, -1, false |
| XegonySpawn · - | — | RepopEverything RepopEverything |
| XegonyCombat · 107 | e.joined | set\_timer "check\_hp", 6000 |
| XegonyCombat · 114 | otherwise | stop\_timer "check\_hp" • RepopEverything RepopEverything |
| XegonyTimer · 124>130 | e.timer == "check\_hp" → (HP\_TRIGGERS\[trigger\] == 99 and NPC.HP \< NPC.MaxHP) or NPC.HPRatio \<= HP\_TRIGGERS\[trigger\] | SpawnWave SpawnWave |
| XegonyDeathComplete · - | — | spawn2 Essence\_of\_Air · PLANAR\_PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| XegonyDeathComplete · - | — | signal Essence\_of\_Air · PLANAR\_PROJECTION\_TYPE, e.killer.ID |
| AddCombat · 143 | e.joined | set\_timer "drophate", 1000 |
| AddCombat · 145 | otherwise | stop\_timer "drophate" |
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

