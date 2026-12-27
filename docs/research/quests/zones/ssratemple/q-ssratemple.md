# Ssraeshza Temple · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#q05260) · [a diseased slave](#q05264) · [an Iksar foreman](#q05265) · [an Iksar slave](#q05266) · [Arch Lich Rhag-Zadune](#q05257) · [ArchTormentor](#q05267) · [CurseCycle](#q05268) · [Elder Glanoxx](#q05261) · [Emperor](#q05269) · [High Priest of Ssraeshza](#q05262) · [PrimeEducator](#q05270) · [Rhag-Mozdezh](#q05258) · [Rhag-Zhezum](#q05259) · [script init](#q05271) · [Warden Mekuzh](#q05263)

## Q05260

**** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/162007.lua)

NPC candidates 162007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ssra", 1000 |
| event\_timer · 12>14 | e.timer == "ssra" → qglobals\[rhagName\] and qglobals\[rhagName\] == "1" | unique\_spawn #Rhag\`Mozdezh · 162192, 0, 1, 644, -280, 152, 196 • unique\_spawn #Rhag\`Hilath · 162194, 0, 1, 660, -310, 149.5, 218 • unique\_spawn #Rhag\`Rithal · 162196, 0, 1, 561, -324, 142, 0 • unique\_spawn #Rhag\`Vithil · 162193, 0, 1, 561, -236, 142, 130 • unique\_spawn #Rhag\`Zerath · 162195, 0, 1, 660, -247, 149.5, 165 |
| event\_timer · 12>22 | e.timer == "ssra" → qglobals\[lichName\] and qglobals\[lichName\] == "1" | unique\_spawn #Arch\_Lich\_Rhag\`Zadune · 162030, 0, 1, 420, -144, 270.1, 0 • unique\_spawn #Rhag\`Reshkazh · 162498, 0, 1, 449, -163, 268, 224 • unique\_spawn #Rath\`Zihold · 162495, 0, 1, 377, -71, 261, 64 • unique\_spawn #Rath\`Giloth · 162496, 0, 1, 465, -71, 261, 192 • unique\_spawn #Rhag\`Vezozh · 162497, 0, 1, 389, -163, 268, 32 |
| event\_timer · - | — | stop\_timer "ssra" |

## Q05264

**a diseased slave** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/a_diseased_slave.lua)

NPC candidates 162143

Source text matches [T05015](../../zones/ssratemple/t-ssratemple.md#t05015). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05265

**an Iksar foreman** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/an_Iksar_foreman.lua)

NPC candidates 162134

**Inputs** · glanoxx sent me / weakness / tainted metal

Source text matches [T05016](../../zones/ssratemple/t-ssratemple.md#t05016). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05266

**an Iksar slave** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/an_Iksar_slave.lua)

NPC candidates 162140, 162484, 162000

**Inputs** · hail

Source text matches [T05017](../../zones/ssratemple/t-ssratemple.md#t05017). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05257

**Arch Lich Rhag-Zadune** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/%23Arch_Lich_Rhag-Zadune.lua)

NPC candidates 162244

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | delete\_global lichName |

## Q05267

**ArchTormentor** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/encounters/ArchTormentor.lua)

NPC candidates 162165

Source text matches [T05018](../../zones/ssratemple/t-ssratemple.md#t05018). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05268

**CurseCycle** · dialogue, quest lead, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/encounters/CurseCycle.lua)

NPC candidates 162210, 162023, 162258, 162089, 162266, 162037, 162038, 162039, 162040, 162042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SsrakezhSpawn · - | — | set\_timer "SpawnSsrakezh", 1000 |
| SsrakezhTimer · 8 | e.timer == "SpawnSsrakezh" | stop\_timer "SpawnSsrakezh" • unique\_spawn #Rhozth\_Ssrakezh · 162258, 0, 0, -211, 131, -183, 134 |
| KavamezhDeath · 15>16 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 1 |
| KavamezhDeath · 15>20 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 2 |
| KeuzozhDeath · 29>30 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 1 |
| KeuzozhDeath · 29>34 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 2 |
| MikazhaDeath · 43>44 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 1 |
| MikazhaDeath · 43>48 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 2 |
| RevanDeath · 57>58 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 1 |
| RevanDeath · 57>62 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 2 |
| VezhkahDeath · 71>72 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 1 |
| VezhkahDeath · 71>76 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 2 |
| ZerumazDeath · 85>86 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 1 |
| ZerumazDeath · 85>90 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 2 |
| ZheDeath · 99>100 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 1 |
| ZheDeath · 99>104 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 2 |
| WardenDeath · 113>114 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 1 |
| WardenDeath · 113>118 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 2 |
| SsrakezhDeath · 127>128 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 1 |
| SsrakezhDeath · 127>132 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162089) | signal EventInit · 162266, 2 |
| SsrakezhDeath · 127 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) | signal EventInit · 162266, 3 |
| SsravizhDeath · 141>142 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) | signal EventInit · 162266, 1 |
| SsravizhDeath · 141>146 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162210) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(162258) | signal EventInit · 162266, 2 |
| EventSignal · 155 | e.signal == 1 | set\_timer "eventstart", 3600000 |
| EventSignal · 158>159 | e.signal == 2 → StartEvent == 1 | set\_timer "spawnGlyph", 46000 |
| EventSignal · 162 | e.signal == 3 | set\_timer "SpawnSsrakezh", 300000 |
| EventSignal · 164 | e.signal == 4 | stop\_timer "SpawnSsrakezh" |
| EventTimer · 174 | e.timer == "eventstart" | stop\_timer "eventstart" |
| EventTimer · 177 | e.timer == "spawnGlyph" | [L179 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/encounters/CurseCycle.lua#L179) burning, temple, decay, fills, halls • stop\_timer "spawnGlyph" |
| EventTimer · 177>180 | e.timer == "spawnGlyph" → eq.get\_qglobals()\[glyphed\_deadName\] ~= nil | unique\_spawn #a\_rune\_covered\_serpent · 162038, 0, 1, -51, -9, -218, 63 |
| EventTimer · 177>182 | e.timer == "spawnGlyph" → otherwise | unique\_spawn #a\_glyph\_covered\_serpent · 162037, 0, 1, -51, -9, -218, 63 |
| EventTimer · 185 | e.timer == "SpawnSsrakezh" | stop\_timer "SpawnSsrakezh" • unique\_spawn #Rhozth\_Ssrakezh · 162258, 0, 1, -211, 131, -183, 134 |
| GlyphSpawn · - | — | set\_timer "depop", 1800000 |
| GlyphTimer · 196 | e.timer == "depop" | depop |
| GlyphDeath · - | — | set\_global glyphed\_deadName, "1", 3, "D5" |
| GlyphDeath · 217 | eq.get\_qglobals()\[exiled\_deadName\] ~= nil | unique\_spawn #Vyzh\`dra\_the\_Banished · 162040, 0, 1, -51, -9, -218, 63 |
| GlyphDeath · 219 | otherwise | unique\_spawn #Vyzh\`dra\_the\_Exiled · 162039, 0, 1, -51, -9, -218, 63 |
| RuneSpawn · - | — | set\_timer "depop", 1800000 |
| RuneTimer · 229 | e.timer == "depop" | depop |
| RuneDeath · 249 | eq.get\_qglobals()\[exiled\_deadName\] ~= nil | unique\_spawn #Vyzh\`dra\_the\_Banished · 162040, 0, 1, -51, -9, -218, 63 |
| RuneDeath · 251 | otherwise | unique\_spawn #Vyzh\`dra\_the\_Exiled · 162039, 0, 1, -51, -9, -218, 63 |
| ExileSpawn · - | — | set\_timer "depop", 1500000 |
| ExileTimer · 261 | e.timer == "depop" | depop |
| ExileDeath · - | — | set\_global "exiled\_dead", "1", 3, "D5" |
| ExileDeath · - | — | unique\_spawn #Vyzh\`dra\_the\_Cursed · 162042, 0, 1, -51, -9, -218, 63 |
| BanishSpawn · - | — | set\_timer "depop", 1500000 |
| BanishTimer · 286 | e.timer == "depop" | depop |
| BanishDeath · - | — | unique\_spawn #Vyzh\`dra\_the\_Cursed · 162042, 0, 1, -51, -9, -218, 63 |
| CurseSpawn · - | — | set\_timer "depop", 3600000 |
| CurseTimer · 310 | e.timer == "depop" | depop |
| CurseDeath · - | — | delete\_global glyphed\_deadName |
| CurseDeath · - | — | delete\_global exiled\_deadName |
| CurseDeath · - | — | signal EventInit · 162266, 4 |
| CurseDeath · - | — | depop\_with\_timer 162210 |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.spawn 162210 SsrakezhSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162210 SsrakezhTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162023 WardenDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162258 SsrakezhDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162089 SsravizhDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.signal 162266 EventSignal |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162266 EventTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.spawn 162037 GlyphSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162037 GlyphTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.combat 162037 GlyphCombat |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162037 GlyphDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.spawn 162038 RuneSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162038 RuneTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.combat 162038 RuneCombat |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162038 RuneDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.spawn 162039 ExileSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162039 ExileTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.combat 162039 ExileCombat |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162039 ExileDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.spawn 162040 BanishSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162040 BanishTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.combat 162040 BanishCombat |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162040 BanishDeath |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.spawn 162042 CurseSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.timer 162042 CurseTimer |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.combat 162042 CurseCombat |
| event\_encounter\_load · - | — | register\_npc\_event "CurseCycle" Event.death 162042 CurseDeath |

## Q05261

**Elder Glanoxx** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/Elder_Glanoxx.lua)

NPC candidates 162144

**Inputs** · hail / release / crusaders of prophecy / secret of the key

Source text matches [T05012](../../zones/ssratemple/t-ssratemple.md#t05012). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05269

**Emperor** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/encounters/Emperor.lua)

NPC candidates 162054, 162189, 162065, 162491, 162494, 162478

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| GovernorTimer · 34 | e.timer == "despawntraps" | stop\_timer "traps" • depop\_all TRAP\_TYPE |
| GovernorTimer · 39 | e.timer == "twitchesemote" | [L42 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/encounters/Emperor.lua#L42) Emperor, destruction, twitches, weakened, appears, golem • stop\_timer "twitchesemote" • set\_timer "spawnemp", 120000 |
| GovernorTimer · 44 | e.timer == "spawnemp" | stop\_timer "spawnemp" |
| GovernorTimer · 44>47>50 | e.timer == "spawnemp" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(FAKE\_EMP\_TYPE) → fake and fake.valid | spawn2 Emperor\_Ssraeshza\_ · REAL\_EMP\_TYPE, 0, 1, fake.X, fake.Y, fake.Z, fake.Heading |
| GovernorTimer · 44>47 | e.timer == "spawnemp" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(FAKE\_EMP\_TYPE) | Depop true |
| GovernorTimer · 57>59>61>62>63 | e.timer == "guard\_sploitcheck" → npcList → npc.valid → npc.Z \< 400 or npc.Y \> -180 or npc.Y \< -468 or npc.X \< 695 → ROOM\_GUARDS\[npc.NPCTypeID\] | [L64 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/encounters/Emperor.lua#L64) sploitchecking, range · variable • Depop |
| GovernorTimer · 57>59>61>62>66 | e.timer == "guard\_sploitcheck" → npcList → npc.valid → npc.Z \< 400 or npc.Y \> -180 or npc.Y \< -468 or npc.X \< 695 → npc.NPCTypeID == BLOOD\_TYPE | spawn2 #Blood\_of\_Ssraeshza · BLOOD\_TYPE, 0, 0, 877, -326, 410.7, 196 • Depop |
| ActivateTraps · - | — | stop\_timer "despawntraps" |
| ActivateTraps · 97 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TRAP\_TYPE) | spawn2 Ssraezsha · TRAP\_TYPE, 0, 0, 691, -287, 402, 0 • spawn2 Ssraezsha · TRAP\_TYPE, 0, 0, 690, -354, 402, 0 • spawn2 Ssraezsha · TRAP\_TYPE, 0, 0, 626, -355, 402, 0 • spawn2 Ssraezsha · TRAP\_TYPE, 0, 0, 629, -292, 402, 0 |
| BloodAggro · 111 | e.joined | ActivateTraps ActivateTraps • set\_timer "guard\_sploitcheck", 5000, eq.get\_entity\_list():GetMobByNpcTypeID(GOVERNOR\_TYPE) |
| BloodAggro · 114 | otherwise | set\_timer "despawntraps", 300 \* 1000, eq.get\_entity\_list():GetMobByNpcTypeID(GOVERNOR\_TYPE) |
| BloodDeath · - | — | set\_timer "twitchesemote", 10 \* 1000, eq.get\_entity\_list():GetMobByNpcTypeID(GOVERNOR\_TYPE) |
| BloodDeath · - | — | set\_timer "despawntraps", t \* 1000, eq.get\_entity\_list():GetMobByNpcTypeID(GOVERNOR\_TYPE) |
| EmpDeath · - | — | spawn2 A\_shissar\_wraith · WRAITH\_TYPE, 0, 1, 877, -326, 408, 192 |
| EmpDeath · - | — | spawn2 A\_shissar\_wraith · WRAITH\_TYPE, 0, 1, 953, -293, 404, 176 |
| EmpDeath · - | — | spawn2 A\_shissar\_wraith · WRAITH\_TYPE, 0, 1, 953, -356, 404, 203 |
| EmpDeath · - | — | spawn2 A\_shissar\_wraith · WRAITH\_TYPE, 0, 1, 773, -360, 403, 52 |
| EmpDeath · - | — | spawn2 A\_shissar\_wraith · WRAITH\_TYPE, 0, 1, 770, -289, 403, 72 |
| EmpDeath · 144 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(FAKE\_EMP\_TYPE) | Depop true |
| EmpTimer · 164>166 | e.timer == "sploitcheck" → NPC.Z \< 400 or NPC.Y \> -180 or NPC.Y \< -468 or NPC.X \< 695 | depop |
| EmpTimer · 164>176>178>179 | e.timer == "sploitcheck" → emp and emp.valid and emp:IsEngaged() and npcList → npc.valid and ROOM\_GUARDS\[npc.NPCTypeID\] → not npc:IsEngaged() | AddToHateList emp.HateTop |
| EmpTimer · 186 | e.timer == "depop" | depop |
| TrapCombat · 194 | e.joined and not cursed | set\_timer "blood", 240000 • set\_timer "curse", 1113000 |
| TrapTimer · 203 | e.timer == "curse" | stop\_timer "curse" |
| TrapTimer · 203>206 | e.timer == "curse" → NPC:IsEngaged() | [L207 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/encounters/Emperor.lua#L207) Something, anymore, isn't, tells, room, safe • set\_timer "curse2", 312000 |
| TrapTimer · 211 | e.timer == "curse2" | stop\_timer "curse2" • depop\_with\_timer |
| TrapTimer · 211>214 | e.timer == "curse2" → NPC:IsEngaged() | [L215 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/encounters/Emperor.lua#L215) hissing, echos, ears • CastSpell 2069, NPC.ID, 0, 1 |
| TrapTimer · 220 | e.timer == "blood" | [L222 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/encounters/Emperor.lua#L222) splatter, colored, notice, blood, floor · conflict • stop\_timer "blood" |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.timer GOVERNOR\_TYPE GovernorTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.combat BLOOD\_TYPE BloodAggro |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.death BLOOD\_TYPE BloodDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.spawn FAKE\_EMP\_TYPE FakeEmpSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.death REAL\_EMP\_TYPE EmpDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.spawn REAL\_EMP\_TYPE callback |
| callback 236 · - | — | set\_timer "sploitcheck", 5000 |
| callback 236 · - | — | set\_timer "depop", 10800000 |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.timer REAL\_EMP\_TYPE EmpTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.combat REAL\_EMP\_TYPE EmpAggro |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.combat WRAITH\_TYPE DepopCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.spawn WRAITH\_TYPE callback |
| callback 244 · - | — | set\_timer "depop", 10800000 |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.timer WRAITH\_TYPE callback |
| callback 247 · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.combat CURSE\_TRAP\_TYPE TrapCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.timer CURSE\_TRAP\_TYPE TrapTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Emperor" Event.spawn CURSE\_TRAP\_TYPE callback |

## Q05262

**High Priest of Ssraeshza** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/High_Priest_of_Ssraeshza.lua)

NPC candidates 162076

Source text matches [T05013](../../zones/ssratemple/t-ssratemple.md#t05013). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05270

**PrimeEducator** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/encounters/PrimeEducator.lua)

NPC candidates 162179

Source text matches [T05021](../../zones/ssratemple/t-ssratemple.md#t05021). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05258

**Rhag-Mozdezh** · quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/%23Rhag-Mozdezh.lua)

NPC candidates 162264

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | delete\_global rhagName |
| event\_death\_complete · - | — | set\_global lichName, "1", 7, "F" |
| event\_death\_complete · - | — | unique\_spawn #Arch\_Lich\_Rhag\`Zadune · 162030, 0, 1, 420, -144, 270.1, 0 |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Reshkazh · 162498, 0, 1, 449, -163, 268, 224 |
| event\_death\_complete · - | — | unique\_spawn #Rath\`Zihold · 162495, 0, 1, 377, -71, 261, 64 |
| event\_death\_complete · - | — | unique\_spawn #Rath\`Giloth · 162496, 0, 1, 465, -71, 261, 192 |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Vezozh · 162497, 0, 1, 389, -163, 268, 32 |

## Q05259

**Rhag-Zhezum** · quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/%23Rhag-Zhezum.lua)

NPC candidates 162241, 162178

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | set\_global rhagName, "1", 7, "F" |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Mozdezh · 162192, 0, 1, 644, -280, 152, 196 |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Hilath · 162194, 0, 1, 660, -310, 149.5, 218 |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Rithal · 162196, 0, 1, 561, -324, 142, 0 |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Vithil · 162193, 0, 1, 561, -236, 142, 130 |
| event\_death\_complete · - | — | unique\_spawn #Rhag\`Zerath · 162195, 0, 1, 660, -247, 149.5, 165 |

## Q05271

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/script_init.lua)

Source text matches [T05022](../../zones/ssratemple/t-ssratemple.md#t05022). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05263

**Warden Mekuzh** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ssratemple/Warden_Mekuzh.lua)

NPC candidates 162023

Source text matches [T05014](../../zones/ssratemple/t-ssratemple.md#t05014). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

