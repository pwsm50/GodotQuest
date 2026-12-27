# Acrylia Caverns · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a grimling warder](#q00002) · [Archmage](#q00003) · [Burrower](#q00004) · [Foreman](#q00005) · [HighPriest](#q00006) · [player](#q00010) · [RingOfFire](#q00007) · [script init](#q00011) · [the vile statue](#q00012) · [Trondol](#q00008) · [Trondol Shir](#q00001) · [Witchdoctor](#q00009)

## Q00002

**a grimling warder** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/a_grimling_warder.lua)

NPC candidates 154111

Source text matches [T00002](../../zones/acrylia/t-acrylia.md#t00002). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00003

**Archmage** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Archmage.lua)

NPC candidates 154349, 154099, 154040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L28 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Archmage.lua#L28) Master, interrupted, intruders, minions, sacred, send |
| file · - | — | [L29 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Archmage.lua#L29) intruders, cleanse, minions, master, summon |
| file · - | — | [L30 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Archmage.lua#L30) tresspassers, interrupt, legion, needed, summon · question |
| file · - | — | [L31 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Archmage.lua#L31) Master, intruders, cleanse, needed, palace, people · trade |
| file · - | — | [L32 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Archmage.lua#L32) understand, fruitless, efforts, remains, fools · conflict |
| file · - | — | [L33 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Archmage.lua#L33) Master, intruders, humility, persist, defeat, teach · hunt |
| file · - | — | [L34 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Archmage.lua#L34) Leave, resistance, petty, worse · standing, conflict |
| file · - | — | [L35 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Archmage.lua#L35) Master, weakening, finish |
| file · - | — | [L36 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Archmage.lua#L36) Master, intruders, overcome, persist, sacred, altar · request |
| TriggerNPCSpawnEvent · - | — | set\_proximity 216, 264, -30, 16, -10, 50 |
| TriggerNPCEnterEvent · - | — | TryStartEvent TryStartEvent |
| TryStartEvent · 85 | not eventActive and not scriptFailCooldown and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(ARCHMAGE\_TYPE) | set\_timer "wave", 100000 • set\_timer "text", 3000 • set\_timer "proximity", PROXIMITY\_TIMER |
| EndEvent · 100 | not victory | depop\_all GORRAFERG\_TYPE |
| EndEvent · - | — | Depop |
| EndEvent · 112 | scriptFailCooldown | signal AMTrigger · TRIGGER\_NPC\_TYPE, 2 |
| TriggerNPCTimerEvent · 144 | e.timer == "fail" | stop\_timer "fail" |
| TriggerNPCTimerEvent · 150 | not eventActive | stop\_timer "wave" • stop\_timer "text" • stop\_timer "proximity" • stop\_timer "end" • stop\_timer "pit" |
| TriggerNPCTimerEvent · 159>163 | e.timer == "wave" → WAVE\_TIMES\[wave\] | set\_timer "wave", WAVE\_TIMES\[wave\] |
| TriggerNPCTimerEvent · 159 | e.timer == "wave" | SpawnWave SpawnWave |
| TriggerNPCTimerEvent · 169>171 | e.timer == "text" → text == 0 | spawn2 a\_grimling\_warder · WARDER\_TYPE, 0, 1, 207, -69, -5, 0 |
| TriggerNPCTimerEvent · 169>177 | e.timer == "text" → ARCHMAGE\_TEXT\[text\] | set\_timer "text", ARCHMAGE\_TEXT\_TIMES\[text\] |
| TriggerNPCTimerEvent · 169>177>181 | e.timer == "text" → ARCHMAGE\_TEXT\[text\] → text == 1 or text == #ARCHMAGE\_TEXT | [L182 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Archmage.lua#L182) variable |
| TriggerNPCTimerEvent · 169>177>183 | e.timer == "text" → ARCHMAGE\_TEXT\[text\] → otherwise | [L184 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Archmage.lua#L184) variable |
| TriggerNPCTimerEvent · 188>190>192 | e.timer == "proximity" → CountClientsInRing() == 0 → proxTimer == false | set\_timer "end", 180000 |
| TriggerNPCTimerEvent · 188>196 | e.timer == "proximity" → otherwise | stop\_timer "end" |
| TriggerNPCTimerEvent · 201>205 | e.timer == "pit" → gorraferg and gorraferg.X \> 345 | EndEvent EndEvent |
| TriggerNPCTimerEvent · 210>212>213 | e.timer == "end" → wave \< #WAVE\_TIMES → CountClientsInRing() == 0 | EndEvent EndEvent |
| SpawnWave · 225 | wave \< #WAVE\_TIMES | spawn2 mobType, 0, 1, TRASH\_COORDS\[spawn\].x, TRASH\_COORDS\[spawn\].y, TRASH\_COORDS\[spawn\].z, TRASH\_COORDS\[spawn\].h |
| SpawnWave · 247 | wave == #WAVE\_TIMES | spawn2 Archmage\_Gorraferg · GORRAFERG\_TYPE, 0, 1, 239, -7, 0, 192 • depop\_with\_timer ARCHMAGE\_TYPE • set\_timer "pit", 5000 |
| SpawnWave · 251 | otherwise | EndEvent EndEvent |
| TrashEventSpawn · - | — | set\_timer "depop", 600000 |
| TrashEventTimer · 272 | e.timer == "depop" | depop |
| TriggerNPCSignalEvent · 278 | e.signal == 1 | TryStartEvent TryStartEvent |
| TriggerNPCSignalEvent · 280 | e.signal == 2 | set\_timer "fail", 2700000 |
| EliteGuardCombatEvent · 286 | e.joined | signal AMTrigger · TRIGGER\_NPC\_TYPE, 1 |
| event\_encounter\_load · - | — | register\_npc\_event "Archmage" Event.spawn TRIGGER\_NPC\_TYPE TriggerNPCSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Archmage" Event.enter TRIGGER\_NPC\_TYPE TriggerNPCEnterEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Archmage" Event.timer TRIGGER\_NPC\_TYPE TriggerNPCTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Archmage" Event.signal TRIGGER\_NPC\_TYPE TriggerNPCSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Archmage" Event.combat id TrashEventCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Archmage" Event.timer id TrashEventTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Archmage" Event.spawn id TrashEventSpawn |
| event\_encounter\_load · 307 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TRIGGER\_NPC\_TYPE) | depop\_with\_timer TRIGGER\_NPC\_TYPE |
| event\_encounter\_load · - | — | register\_npc\_event "Archmage" Event.combat ELITE\_GUARD\_TYPE EliteGuardCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Archmage" Event.death\_complete GORRAFERG\_TYPE callback |
| callback 313 · - | — | EndEvent EndEvent true |

## Q00004

**Burrower** · quest lead, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Burrower.lua)

NPC candidates 154097, 154015, 154016, 154017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| HatchlingSpawn · - | — | set\_timer "Cycle", 300000 |
| HatchlingSpawn · - | — | set\_timer "Burrow", 1000 |
| HatchlingTimer · 13>15 | e.timer == "Cycle" → Phase == 1 | unique\_spawn #a\_summoned\_larva · 154011, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • delete\_global burrowerName • set\_global burrowerName, "1", 7, "F" |
| HatchlingTimer · 13>19 | e.timer == "Cycle" → Phase == 2 | unique\_spawn #a\_summoned\_pupa · 154012, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • delete\_global burrowerName • set\_global burrowerName, "2", 7, "F" |
| HatchlingTimer · 13>23 | e.timer == "Cycle" → Phase == 3 | unique\_spawn #a\_summoned\_worm · 154013, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • delete\_global burrowerName • set\_global burrowerName, "3", 7, "F" |
| HatchlingTimer · 13>27 | e.timer == "Cycle" → Phase == 4 | unique\_spawn #a\_summoned\_crawler · 154014, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • delete\_global burrowerName • set\_global burrowerName, "4", 7, "F" |
| HatchlingTimer · 13>31 | e.timer == "Cycle" → Phase == 5 | unique\_spawn #a\_summoned\_burrower · 154015, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • delete\_global burrowerName • set\_global burrowerName, "5", 7, "F" |
| HatchlingTimer · 13>35 | e.timer == "Cycle" → Phase == 6 | unique\_spawn #a\_restless\_burrower · 154016, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • delete\_global burrowerName • set\_global burrowerName, "6", 7, "F" • set\_timer "Cycle", 3600000 |
| HatchlingTimer · 13>40 | e.timer == "Cycle" → Phase == 7 | depop 154016 • unique\_spawn #an\_escaped\_burrower · 154017, 0, 1, -796, -161, -9, 111 • delete\_global burrowerName • set\_global burrowerName, "7", 7, "F" • stop\_timer "Cycle" |
| HatchlingTimer · 47>48>49 | e.timer == "Burrow" → qglobals\[burrowerName\] and qglobals\[burrowerName\] ~= nil → qglobals\[burrowerName\] == "1" | unique\_spawn #a\_summoned\_larva · 154011, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| HatchlingTimer · 47>48>52 | e.timer == "Burrow" → qglobals\[burrowerName\] and qglobals\[burrowerName\] ~= nil → qglobals\[burrowerName\] == "2" | unique\_spawn #a\_summoned\_larva · 154011, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_pupa · 154012, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| HatchlingTimer · 47>48>56 | e.timer == "Burrow" → qglobals\[burrowerName\] and qglobals\[burrowerName\] ~= nil → qglobals\[burrowerName\] == "3" | unique\_spawn #a\_summoned\_larva · 154011, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_pupa · 154012, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_worm · 154013, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| HatchlingTimer · 47>48>61 | e.timer == "Burrow" → qglobals\[burrowerName\] and qglobals\[burrowerName\] ~= nil → qglobals\[burrowerName\] == "4" | unique\_spawn #a\_summoned\_larva · 154011, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_pupa · 154012, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_worm · 154013, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_crawler · 154014, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| HatchlingTimer · 47>48>67 | e.timer == "Burrow" → qglobals\[burrowerName\] and qglobals\[burrowerName\] ~= nil → qglobals\[burrowerName\] == "5" | unique\_spawn #a\_summoned\_larva · 154011, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_pupa · 154012, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_worm · 154013, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_crawler · 154014, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_burrower · 154015, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| HatchlingTimer · 47>48>74 | e.timer == "Burrow" → qglobals\[burrowerName\] and qglobals\[burrowerName\] ~= nil → qglobals\[burrowerName\] == "6" | set\_timer "Cycle", 3600000 • unique\_spawn #a\_summoned\_larva · 154011, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_pupa · 154012, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_worm · 154013, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_crawler · 154014, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_burrower · 154015, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_restless\_burrower · 154016, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| HatchlingTimer · 47>48>83 | e.timer == "Burrow" → qglobals\[burrowerName\] and qglobals\[burrowerName\] ~= nil → qglobals\[burrowerName\] == "7" | stop\_timer "Cycle" • unique\_spawn #a\_summoned\_larva · 154011, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_pupa · 154012, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_worm · 154013, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_crawler · 154014, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_summoned\_burrower · 154015, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #a\_restless\_burrower · 154016, 0, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • unique\_spawn #an\_escaped\_burrower · 154017, 0, 1, -796, -161, -9, 111 |
| HatchlingTimer · 47 | e.timer == "Burrow" | stop\_timer "Burrow" |
| HatchlingTimer · 95 | e.timer == "EscapedSpawn" | stop\_timer "EscapedSpawn" • unique\_spawn #an\_escaped\_burrower · 154017, 0, 1, -796, -161, -9, 111 |
| HatchlingSignal · 102 | e.signal == 1 | set\_timer "EscapedSpawn", math.random(7200000,9200000) |
| HatchlingSignal · 104 | e.signal == 2 | stop\_timer "Cycle" • stop\_timer "EscapedSpawn" |
| BurrowerDeath · 111 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(154016) == false | RestartCycle RestartCycle e |
| RestlessDeath · - | — | RestartCycle RestartCycle e |
| EscapedCombat · 121 | e.joined | set\_timer "depop", 5000 |
| Escapedtimer · 132 | e.timer == "depop" | signal #a\_summoned\_hatchling · 154097, 1 • depop |
| Escapeddeath · - | — | signal #a\_summoned\_hatchling · 154097, 1 |
| RestartCycle · - | — | signal #a\_summoned\_hatchling · 154097, 2 |
| RestartCycle · - | — | depop 154017 |
| RestartCycle · - | — | depop 154014 |
| RestartCycle · - | — | depop 154013 |
| RestartCycle · - | — | depop 154012 |
| RestartCycle · - | — | depop 154011 |
| RestartCycle · - | — | depop\_with\_timer 154097 |
| RestartCycle · - | — | delete\_global burrowerName |
| event\_encounter\_load · 159 | eq.get\_rule("World:AdjustRespawnTimes") == "true" | delete\_global burrowerName |
| event\_encounter\_load · - | — | register\_npc\_event "Burrower" Event.spawn 154097 HatchlingSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "Burrower" Event.timer 154097 HatchlingTimer |
| event\_encounter\_load · - | — | register\_npc\_event "Burrower" Event.signal 154097 HatchlingSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Burrower" Event.death 154015 BurrowerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Burrower" Event.death 154016 RestlessDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Burrower" Event.combat 154017 EscapedCombat |
| event\_encounter\_load · - | — | register\_npc\_event "Burrower" Event.death 154017 Escapeddeath |
| event\_encounter\_load · - | — | register\_npc\_event "Burrower" Event.timer 154017 Escapedtimer |

## Q00005

**Foreman** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Foreman.lua)

NPC candidates 154170, 154366, 154048, 154118, 154337

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| GrimDeathguardDeathEvent · - | — | signal Foreman\_Gworknop · NON\_TARGET\_FOREMAN\_TYPE, 1 |
| SpawnEvent · - | — | set\_timer "depop", 7200000 |
| DepopTimerEvent · 16 | e.timer == "depop" | depop |
| FakeForemanTimerEvent · 23>25 | e.timer == "check" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(GRIMLING\_DEATHGUARD\_TYPE) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(NON\_TARGET\_FOREMAN\_TYPE) | spawn2 Foreman\_Gworknop · FOREMAN\_TYPE, 0, 1, fake.X, fake.Y, fake.Z, fake.Heading • depop\_with\_timer NON\_TARGET\_FOREMAN\_TYPE • signal \_ · BONES\_TYPE, 1 |
| FakeForemanTimerEvent · 23>25>38 | e.timer == "check" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(GRIMLING\_DEATHGUARD\_TYPE) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(NON\_TARGET\_FOREMAN\_TYPE) → npc.valid and npc.NPCTypeID == BONES\_TYPE and npc.X \> 300 and npc.Y \< -200 | spawn2 a\_deathguard · SKELETAL\_DEATHGUARD\_TYPE, 0, 1, npc.X, npc.Y, npc.Z, npc.Heading |
| FakeForemanTimerEvent · 23 | e.timer == "check" | stop\_timer "check" |
| FakeForemanSignalEvent · 51 | e.signal == 1 | set\_timer "check", 1000 |
| BonesSignalEvent · 57 | e.signal == 1 and NPC.X \> 300 and NPC.Y \< -200 | depop\_with\_timer |
| event\_encounter\_load · - | — | register\_npc\_event "Foreman" Event.death GRIMLING\_DEATHGUARD\_TYPE GrimDeathguardDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Foreman" Event.spawn FOREMAN\_TYPE SpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Foreman" Event.timer FOREMAN\_TYPE DepopTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Foreman" Event.spawn SKELETAL\_DEATHGUARD\_TYPE SpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Foreman" Event.timer SKELETAL\_DEATHGUARD\_TYPE DepopTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Foreman" Event.timer NON\_TARGET\_FOREMAN\_TYPE FakeForemanTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Foreman" Event.signal NON\_TARGET\_FOREMAN\_TYPE FakeForemanSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Foreman" Event.signal BONES\_TYPE BonesSignalEvent |

## Q00006

**HighPriest** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/HighPriest.lua)

NPC candidates 154108, 154019, 154020, 154021, 154022, 154023

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ShackleSpawn · - | — | set\_proximity NPC.X-5, NPC.X+5, NPC.Y-5, NPC.Y+5, NPC.Z-5, NPC.Z+10 |
| ShackleEnter · 11 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(154107) and client\_number \< 1 | CastSpell 2860, NPC.ID • set\_timer "root", 12000 • set\_timer "waves", 45000 |
| ShackleTimer · 22>23 | client\_number \> 0 → e.timer == "root" | CastSpell 2860, NPC.ID |
| ShackleTimer · 22>25>27>28 | client\_number \> 0 → e.timer == "waves" → wave \< 16 → wave == 1 | [L29 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/HighPriest.lua#L29) Master, intruders, sacrifice, wandered, sacred, worthy · standing |
| ShackleTimer · 22>25>27>32 | client\_number \> 0 → e.timer == "waves" → wave \< 16 → rand == 2 | spawn2 a\_possessed\_corpse · 154019, 9, 1, 150, -690, 2, 0 • spawn2 a\_possessed\_corpse · 154019, 9, 1, 153, -695, 2, 0 |
| ShackleTimer · 22>25>27>35 | client\_number \> 0 → e.timer == "waves" → wave \< 16 → otherwise | spawn2 a\_possessed\_corpse · 154019, 9, 1, 150, -690, 2, 0 |
| ShackleTimer · 22>25>38>39 | client\_number \> 0 → e.timer == "waves" → wave \< 31 → wave == 16 | [L40 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/HighPriest.lua#L40) Master, intruders, powerful, stronger, minions, send |
| ShackleTimer · 22>25>38>43 | client\_number \> 0 → e.timer == "waves" → wave \< 31 → rand == 2 | spawn2 a\_possessed\_corpse · 154020, 9, 1, 150, -690, 2, 0 • spawn2 a\_possessed\_corpse · 154020, 9, 1, 153, -695, 2, 0 |
| ShackleTimer · 22>25>38>46 | client\_number \> 0 → e.timer == "waves" → wave \< 31 → otherwise | spawn2 a\_possessed\_corpse · 154020, 9, 1, 150, -690, 2, 0 |
| ShackleTimer · 22>25>49>50 | client\_number \> 0 → e.timer == "waves" → wave \< 46 → wave == 31 | [L51 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/HighPriest.lua#L51) Master, tresspassers, foolishness, persist · trade |
| ShackleTimer · 22>25>49>53 | client\_number \> 0 → e.timer == "waves" → wave \< 46 → rand == 2 | spawn2 a\_possessed\_corpse · 154021, 9, 1, 150, -690, 2, 0 • spawn2 a\_possessed\_corpse · 154021, 9, 1, 153, -695, 2, 0 |
| ShackleTimer · 22>25>49>56 | client\_number \> 0 → e.timer == "waves" → wave \< 46 → otherwise | spawn2 a\_possessed\_corpse · 154021, 9, 1, 150, -690, 2, 0 |
| ShackleTimer · 22>25>59 | client\_number \> 0 → e.timer == "waves" → wave == 46 | [L60 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/HighPriest.lua#L60) Master, unbelievers, empower, minions, failed, realm • MovePC 154, 142, -690, 3, 0 • depop\_with\_timer 154107 |
| ShackleTimer · 22>25>59>63 | client\_number \> 0 → e.timer == "waves" → wave == 46 → math.random(100) \> 20 | unique\_spawn a\_grimling\_high\_priest · 154022, 0, 1, 142, -690, 3, 66 |
| ShackleTimer · 22>25>59>65 | client\_number \> 0 → e.timer == "waves" → wave == 46 → otherwise | unique\_spawn High\_Priest\_Gakkernog · 154023, 0, 1, 142, -690, 3, 66 |
| ShackleExit · 76 | client\_number \< 1 | stop\_timer "root" • stop\_timer "waves" |
| Possess1waypoint · 86 | e.wp == 3 and client\_target \> 0 | CastSpell 2858, client\_target |
| Possess1waypoint · 88>90 | e.wp == 5 → client\_number \< 1 | stop\_timer "root" • stop\_timer "waves" |
| Possess2waypoint · 101 | e.wp == 3 and client\_target \> 0 | CastSpell 2858, client\_target |
| Possess2waypoint · 103>105 | e.wp == 5 → client\_number \< 1 | stop\_timer "root" • stop\_timer "waves" |
| Possess3waypoint · 116 | e.wp == 3 and client\_target \> 0 | CastSpell 2858, client\_target |
| Possess3waypoint · 118>120 | e.wp == 5 → client\_number \< 1 | stop\_timer "root" • stop\_timer "waves" |
| HighPriestSpawn · - | — | set\_timer "depop", 1200000 |
| HighPriestTimer · 135 | e.timer == "depop" | depop |
| GakkernogSpawn · - | — | set\_timer "depop", 1200000 |
| GakkernogTimer · 145 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "HighPriest" Event.spawn 154108 ShackleSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "HighPriest" Event.enter 154108 ShackleEnter |
| event\_encounter\_load · - | — | register\_npc\_event "HighPriest" Event.exit 154108 ShackleExit |
| event\_encounter\_load · - | — | register\_npc\_event "HighPriest" Event.timer 154108 ShackleTimer |
| event\_encounter\_load · - | — | register\_npc\_event "HighPriest" Event.waypoint\_arrive 154019 Possess1waypoint |
| event\_encounter\_load · - | — | register\_npc\_event "HighPriest" Event.waypoint\_arrive 154020 Possess2waypoint |
| event\_encounter\_load · - | — | register\_npc\_event "HighPriest" Event.waypoint\_arrive 154021 Possess3waypoint |
| event\_encounter\_load · - | — | register\_npc\_event "HighPriest" Event.spawn 154022 HighPriestSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "HighPriest" Event.timer 154022 HighPriestTimer |
| event\_encounter\_load · - | — | register\_npc\_event "HighPriest" Event.spawn 154023 GakkernogSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "HighPriest" Event.timer 154023 GakkernogTimer |

## Q00010

**player** · quest lead, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 4>5 | door\_id == 17 → not NPC:KeyRingCheck(5972) and NPC:HasItem(5972) | KeyRingAdd 5972 |
| event\_click\_door · 4>8 | door\_id == 17 → NPC:KeyRingCheck(5972) | MoveGroup MoveGroup NPC.Group, NPC, NPC.X, NPC.Y, NPC.Z, 125, 225, -275, 10, 128 |
| MoveGroup · 15>21>23 | ac\_group.valid → client\_v.valid → client\_v:CalculateDistance(src\_x, src\_y, src\_z) \<= distance | MovePC 154, tgt\_x, tgt\_y, tgt\_z, tgt\_h |
| MoveGroup · 29 | otherwise | MovePC 154, tgt\_x, tgt\_y, tgt\_z, tgt\_h |

## Q00007

**RingOfFire** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/RingOfFire.lua)

NPC candidates 154091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TriggerNPCSpawnEvent · - | — | set\_proximity -126, -108, 74, 91, -40, 100 |
| TriggerNPCEnterEvent · 39 | not ringActive | [L44 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/RingOfFire.lua#L44) grimling's, chanting, constant, swirling, begins • spawn2 a\_grimling\_warder · WARDER\_TYPE, 0, 1, -98, -20, -25, 0 • spawn2 \_ · UNTARGETABLE\_GRIMLING\_TYPE, 0, 1, -78, 93, -26, 182 • spawn2 \_ · UNTARGETABLE\_GRIMLING\_TYPE, 0, 1, -82, 56, -29, 210 • spawn2 \_ · UNTARGETABLE\_GRIMLING\_TYPE, 0, 1, -124, 120, -29, 121 • spawn2 \_ · UNTARGETABLE\_GRIMLING\_TYPE, 0, 1, -149, 80, -27, 61 • spawn2 \_ · UNTARGETABLE\_GRIMLING\_TYPE, 0, 1, -133, 53, -29, 23 • set\_timer "wave", 70000 + math.random(10000) • set\_timer "proximity", RING\_CLIENT\_CHECK\_TIMER • set\_timer "spam", 1200000 + math.random(600000) |
| EndRingEvent · - | — | depop\_all id |
| EndRingEvent · - | — | Depop |
| EndRingEvent · - | — | [L72 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/RingOfFire.lua#L72) Master, trespassers, cleansed, sacred, fire, ring |
| EndRingEvent · - | — | Depop |
| TriggerNPCTimerEvent · 102 | not ringActive | stop\_timer "wave" • stop\_timer "spam" • stop\_timer "proximity" |
| TriggerNPCTimerEvent · 109>113 | e.timer == "wave" → waveToggle | set\_timer "wave", 90000 + math.random(10000) |
| TriggerNPCTimerEvent · 109>116 | e.timer == "wave" → otherwise | set\_timer "wave", 70000 + math.random(10000) |
| TriggerNPCTimerEvent · 109 | e.timer == "wave" | SpawnWave SpawnWave |
| TriggerNPCTimerEvent · 123>125 | e.timer == "proximity" → CountClientsInRing() == 0 | EndRingEvent EndRingEvent |
| TriggerNPCTimerEvent · 129 | e.timer == "spam" and warder | [L131 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/RingOfFire.lua#L131) Approach, tresspassers, boiling, master, bathe, power • set\_timer "spam", 1200000 + math.random(600000) |
| SpawnWave · 141 | wave \> 9 and wave % 10 == 0 | spawn2 BOSS\_TYPES\[boss\], 12, 1, -89, 5, -25, 250 |
| SpawnWave · 154>155 | otherwise → roll \<= 7 | spawn2 MINIBOSS\_TYPES\[2\], 0, 1, -116, 81, -25, math.random(255) |
| SpawnWave · 154>158 | otherwise → roll \<= 15 | spawn2 MINIBOSS\_TYPES\[1\], 0, 1, -116, 81, -25, math.random(255) |
| SpawnWave · 154>161 | otherwise → otherwise | spawn2 TRASH\_TYPES\[math.random(3)\], 0, 1, math.random(-126, -108), math.random(74, 91), -25, math.random(255) |
| SpawnWave · 154 | otherwise | spawn2 TRASH\_TYPES\[1\], 0, 1, math.random(-126, -108), math.random(74, 91), -25, math.random(255) • spawn2 TRASH\_TYPES\[math.random(3)\], 0, 1, math.random(-126, -108), math.random(74, 91), -25, math.random(255) |
| TrashEventSpawn · - | — | set\_timer "depop", 60000 |
| TrashEventTimer · 185 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.spawn TRIGGER\_NPC\_TYPE TriggerNPCSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.enter TRIGGER\_NPC\_TYPE TriggerNPCEnterEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.timer TRIGGER\_NPC\_TYPE TriggerNPCTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.combat id TrashEventCombat |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.timer id TrashEventTimer |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.spawn id TrashEventSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.combat id TrashEventCombat |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.timer id TrashEventTimer |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFire" Event.spawn id TrashEventSpawn |
| event\_encounter\_load · 210 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TRIGGER\_NPC\_TYPE) | depop\_with\_timer TRIGGER\_NPC\_TYPE |

## Q00011

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/script_init.lua)

Source text matches [T00010](../../zones/acrylia/t-acrylia.md#t00010). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00012

**the vile statue** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/the_vile_statue.lua)

NPC candidates 154119

Source text matches [T00011](../../zones/acrylia/t-acrylia.md#t00011). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00008

**Trondol** · dialogue, quest lead, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Trondol.lua)

NPC candidates 154125, 154031, 154039

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TrondolTrade · 16 | Grimling Shackle Key #6554 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Trondol.lua#L17) bother, escape, warned, best, fear • spawn2 a\_possessed\_corpse · 154346, 0, 1, -191, -703, 2, 99 • spawn2 a\_possessed\_corpse · 154346, 0, 1, -219, -709, 2, 68 • spawn2 a\_possessed\_corpse · 154346, 0, 1, -186, -730, 2, 231 • spawn2 #Trondol\_Shir · 154031, 10, 1, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| TrondolTrade · - | — | return\_items NPC, player, e.trade |
| TrondolWaypoint · 28 | e.wp == 4 | signal TronMan · 154039, 1 • SetAppearance 3 |
| Trondol2Trade · 37 | Grimling Soulgem #6711 | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Trondol.lua#L38) eternity, shackles, plucked, slavery, listen • QuestReward Shackles of a Vah Shir Captive #6513 · XP 5000 · coin 0c 1s 0g 0p • depop |
| Trondol2Trade · - | — | return\_items NPC, player, e.trade |
| TronSignal · 46>47 | e.signal == 1 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(154031) | [L48 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Trondol.lua#L48) Save, yourselves, gratitude, another, efforts, eternal |
| TronSignal · 46 | e.signal == 1 | set\_timer "march", 5000 • set\_timer "chant", 45000 |
| TronTimer · 56>58 | e.timer == "march" → march == 1 | spawn2 ##a\_grimling\_soulstealer · 154036, 0, 1, -38, -271, -29, 128 |
| TronTimer · 56>60 | e.timer == "march" → march == 2 | MoveTo -40, -330, -31, 128, true • spawn2 ##a\_grimling\_dreamspinner · 154033, 0, 1, -13, -243, -31, 131 |
| TronTimer · 56>63 | e.timer == "march" → march == 3 | MoveTo -30, -330, -31, 128, true • spawn2 ##a\_grimling\_manacrafter · 154034, 0, 1, -136, -385, -31, 62 |
| TronTimer · 56>66 | e.timer == "march" → march == 4 | MoveTo -90, -375, -31, 64, true • spawn2 ##a\_grimling\_manacrafter · 154034, 0, 1, 20, -260, -31, 133 |
| TronTimer · 56>69 | e.timer == "march" → march == 5 | MoveTo 8, -375, -31, 194, true • spawn2 ##a\_grimling\_skullcracker · 154038, 0, 1, -130, -259, -31, 91 |
| TronTimer · 56>72 | e.timer == "march" → march == 6 | MoveTo -50, -330, -31, 128, true • spawn2 ##a\_grimling\_priest · 154035, 0, 1, -183, -384, -31, 66 |
| TronTimer · 56>75 | e.timer == "march" → march == 7 | MoveTo -90, -385, -31, 64, true • spawn2 ##a\_grimling\_cadaverist · 154032, 0, 1, 77, -332, -31, 175 |
| TronTimer · 56>78 | e.timer == "march" → march == 8 | MoveTo 8, -385, -31, 194, true • spawn2 ##a\_runed\_grimling · 154037, 0, 1, -134, -326, -31, 70 |
| TronTimer · 56>81 | e.timer == "march" → march == 9 | MoveTo -90, -365, -31, 64, true • spawn2 ##a\_grimling\_priest · 154035, 0, 1, 1, -199, -31, 127 |
| TronTimer · 56>84 | e.timer == "march" → march == 10 | MoveTo 8, -365, -31, 194, true • stop\_timer "march" |
| TronTimer · 89>91 | e.timer == "chant" → chant == 1 | [L92 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Trondol.lua#L92) forever, laughs, spirit, leave, stay · standing, question |
| TronTimer · 89>93>94 | e.timer == "chant" → chant == 2 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(154031) | [L95 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Trondol.lua#L95) Noo, Friends, Run, sharing, master, rather, gasps, serve · conflict |
| TronTimer · 89>97 | e.timer == "chant" → chant == 3 | [L98 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Trondol.lua#L98) leaves, master, weapon, draws, power · conflict |
| TronTimer · 89>99 | e.timer == "chant" → chant == 4 | [L100 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Trondol.lua#L100) Attack · conflict • GrimlingAttack GrimlingAttack e |
| TronTimer · 89>102 | e.timer == "chant" → chant == 5 | depop 154031 • stop\_timer "chant" |
| GrimlingAttack · - | — | spawn2 #a\_grimling\_soulstealer · 154024, 11, 1, -40, -330, -31, 128 |
| GrimlingAttack · - | — | depop 154036 |
| GrimlingAttack · - | — | spawn2 #a\_grimling\_cadaverist · 154028, 11, 1, 8, -385, -31, 194 |
| GrimlingAttack · - | — | depop 154032 |
| GrimlingAttack · - | — | spawn2 #a\_grimling\_manacrafter · 154026, 11, 1, 8, -375, -31, 194 |
| GrimlingAttack · - | — | spawn2 #a\_grimling\_manacrafter · 154026, 11, 1, -90, -375, -31, 64 |
| GrimlingAttack · - | — | depop\_all 154034 |
| GrimlingAttack · - | — | spawn2 #a\_grimling\_priest · 154025, 11, 1, 8, -365, -31, 194 |
| GrimlingAttack · - | — | spawn2 #a\_grimling\_priest · 154025, 11, 1, -90, -385, -31, 64 |
| GrimlingAttack · - | — | depop\_all 154035 |
| GrimlingAttack · - | — | spawn2 #a\_grimling\_dreamspinner · 154027, 11, 1, -30, -330, -31, 128 |
| GrimlingAttack · - | — | depop 154033 |
| GrimlingAttack · - | — | spawn2 #a\_grimling\_skullcracker · 154030, 11, 1, -50, -330, -31, 128 |
| GrimlingAttack · - | — | depop 154038 |
| GrimlingAttack · - | — | spawn2 #a\_runed\_grimling · 154029, 11, 1, -90, -365, -31, 64 |
| GrimlingAttack · - | — | depop 154037 |
| event\_encounter\_load · - | — | register\_npc\_event "Trondol" Event.trade 154125 TrondolTrade |
| event\_encounter\_load · - | — | register\_npc\_event "Trondol" Event.trade 154031 Trondol2Trade |
| event\_encounter\_load · - | — | register\_npc\_event "Trondol" Event.waypoint\_arrive 154031 TrondolWaypoint |
| event\_encounter\_load · - | — | register\_npc\_event "Trondol" Event.signal 154039 TronSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Trondol" Event.timer 154039 TronTimer |

## Q00001

**Trondol Shir** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/Trondol_Shir.lua)

NPC candidates 154125

**Inputs** · hail / help you / key / high priest

Source text matches [T00001](../../zones/acrylia/t-acrylia.md#t00001). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00009

**Witchdoctor** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/acrylia/encounters/Witchdoctor.lua)

NPC candidates 154130, 154041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TriggerNPCSpawnEvent · - | — | set\_proximity 383, 460, -378, -205, 30, 60 |
| TriggerNPCEnterEvent · - | — | TryStartEvent TryStartEvent |
| TryStartEvent · 28 | not eventActive and not scriptRestartCooldown | set\_timer "warder", 15000 • set\_timer "proximity", 2000 • SummonedGrimlingDeathEvent SummonedGrimlingDeathEvent |
| EndEvent · - | — | Depop |
| EndEvent · - | — | depop\_all id |
| EndEvent · - | — | signal WDTrpMn · TRIGGER\_NPC\_TYPE, 1 |
| TriggerNPCTimerEvent · 78 | e.timer == "restart" | stop\_timer "restart" |
| TriggerNPCTimerEvent · 84 | not eventActive | stop\_timer "proximity" • stop\_timer "end" • depop\_all WITCHDOCTOR\_TYPE |
| TriggerNPCTimerEvent · 91>93>95 | e.timer == "proximity" → CountClientsInRing() == 0 → proxTimer == false | set\_timer "end", 180000 |
| TriggerNPCTimerEvent · 91>99 | e.timer == "proximity" → otherwise | stop\_timer "end" |
| TriggerNPCTimerEvent · 104>106 | e.timer == "end" → CountClientsInRing() == 0 | EndEvent EndEvent |
| TriggerNPCTimerEvent · 112 | e.timer == "warder" | spawn2 a\_grimling\_warder · WARDER\_TYPE, 0, 1, 441, -401, 28, 192 • stop\_timer "warder" |
| WitchdoctorDeathEvent · - | — | EndEvent EndEvent |
| TriggerNPCSignalEvent · 125 | e.signal == 1 | set\_timer "restart", cooldownTime |
| SummonedGrimlingDeathEvent · 135 | roll \<= 25 | spawn2 #Witchdoctor\_Gnorgtarg · WITCHDOCTOR\_TYPE, 0, 1, x, y, z, h |
| SummonedGrimlingDeathEvent · 137 | roll \<= 50 | spawn2 SUMMONED\_GRIMLINGS\[1\], 0, 1, x, y, z, h |
| SummonedGrimlingDeathEvent · 139 | roll \<= 75 | spawn2 SUMMONED\_GRIMLINGS\[2\], 0, 1, x, y, z, h |
| SummonedGrimlingDeathEvent · 141 | otherwise | spawn2 SUMMONED\_GRIMLINGS\[3\], 0, 1, x, y, z, h |
| event\_encounter\_load · - | — | register\_npc\_event "Witchdoctor" Event.spawn TRIGGER\_NPC\_TYPE TriggerNPCSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Witchdoctor" Event.enter TRIGGER\_NPC\_TYPE TriggerNPCEnterEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Witchdoctor" Event.timer TRIGGER\_NPC\_TYPE TriggerNPCTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Witchdoctor" Event.signal TRIGGER\_NPC\_TYPE TriggerNPCSignalEvent |
| event\_encounter\_load · 155 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TRIGGER\_NPC\_TYPE) | depop\_with\_timer TRIGGER\_NPC\_TYPE |
| event\_encounter\_load · - | — | register\_npc\_event "Witchdoctor" Event.death WITCHDOCTOR\_TYPE WitchdoctorDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Witchdoctor" Event.death id SummonedGrimlingDeathEvent |

