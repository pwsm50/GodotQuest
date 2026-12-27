# Plane of Earth · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Deadly Earth Armadillo](#q03103) · [A Mystical Arbitor of Earth](#q03104) · [A Planar Projection](#q03105) · [arbitor guy](#q03107) · [DustRing](#q03108) · [MudRing](#q03109) · [player](#q03113) · [script init](#q03114) · [StoneRing](#q03110) · [Tantisala Jaggedtooth](#q03106) · [Traps](#q03111) · [VineRing](#q03112)

## Q03103

**A Deadly Earth Armadillo** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/A_Deadly_Earth_Armadillo.lua)

NPC candidates 218007

Source text matches [T02867](../../zones/poeartha/t-poeartha.md#t02867). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03104

**A Mystical Arbitor of Earth** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/A_Mystical_Arbitor_of_Earth.lua)

NPC candidates 218375

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 7200000 |
| event\_combat · 10 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| event\_combat · 12 | otherwise | stop\_timer "drophate" |
| event\_combat · 12>20 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| event\_timer · 28 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| event\_timer · 40 | e.timer == "depop" | depop |

## Q03105

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/A_Planar_Projection.lua)

NPC candidates 205156, 221042, 208207, 200269, 214322, 214323, 214324, 220025, 207317, 212420, 218398

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · - | — | depop |
| event\_say · 34>36>38 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") → not qglobals.earthb\_key and keys \< MAX\_KEYS | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/A_Planar_Projection.lua#L40) Seek, council, strong, twelve, wish · directions · variable • [L42 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/A_Planar_Projection.lua#L42) character, received, flag • set\_global "earthb\_key", "1", 5, "F" |
| event\_say · 34>36>38>45 | ProjectionEligibility.CanFlag(NPC, player) → e.message:findi("hail") → not qglobals.earthb\_key and keys \< MAX\_KEYS → keys == MAX\_KEYS | depop |

## Q03107

**arbitor guy** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/arbitor_guy.lua)

NPC candidates 218393

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SaveProgress · 39 | stateKey | set\_data stateKey, table.concat(values, "\|"), tostring(WINDOW + 1) |
| TrySpawn · 51>52 | not timestamp or timestamp \< now - WINDOW or timestamp \> now → retryPending | stop\_timer RETRY\_TIMER |
| TrySpawn · - | — | unique\_spawn A\_Mystical\_Arbitor\_of\_Earth · 218375, 0, 0, 1530, -2739, 28, 192 |
| TrySpawn · 62>63 | not mob or not mob.valid or mob.ID == 0 or mob.HP \<= 0 or mob:IsCorpse() → not retryPending | set\_timer RETRY\_TIMER, 30000 |
| TrySpawn · - | — | stop\_timer RETRY\_TIMER |
| TrySpawn · - | — | depop\_with\_timer |
| event\_spawn · - | — | stop\_timer RETRY\_TIMER |
| event\_spawn · - | — | LoadProgress LoadProgress |
| event\_spawn · - | — | TrySpawn TrySpawn |
| event\_signal · - | — | LoadProgress LoadProgress |
| event\_signal · - | — | SaveProgress SaveProgress now |
| event\_signal · - | — | TrySpawn TrySpawn |
| event\_timer · 106 | e.timer == RETRY\_TIMER | LoadProgress LoadProgress • TrySpawn TrySpawn |

## Q03108

**DustRing** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua)

NPC candidates 218022, 218366, 218367, 218421, 218413, 218415, 218397

**Inputs** · true / true \| true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 68 · - | — | FailRing FailRing reason |
| FailureMessage · 73 | text:find("98-minute", 1, true) | [L74 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L74) Rathe's, guardians, withdrawn, allotted, temple's, summons |
| FailureMessage · 75 | text:find("orphaned", 1, true) or text:find("untracked", 1, true) | [L76 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L76) interrupted, guardians, drifting, releases, temple's |
| FailureMessage · 77 | text:find("timeout controller", 1, true) or text:find("type=218397", 1, true) | [L78 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L78) Its, sustaining, guardians, temple's, ancient, command |
| FailureMessage · 79 | text:find("failed to spawn", 1, true) or text:find("spawn failed", 1, true) or text == "incomplete red wave" | [L80 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L80) continue, guardian, temple's, ancient, summons |
| FailureMessage · 81 | text:find("missing", 1, true) or text == "red mudwalker expired without a kill" | [L82 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L82) scattering, continue, guardian, defeat, temple · hunt |
| FailureMessage · 83 | otherwise | [L84 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L84) Its, unexpectedly, sustaining, guardians, temple's, ancient |
| callback 89 · - | — | depop\_all typ |
| callback 89 · - | — | [L102 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L102) variable • FailureMessage FailureMessage reason |
| WarderDeath · - | — | start |
| WarderDeath · - | — | MoveTo moveX\[i\], moveY\[i\], -33, 0, true |
| WarderDeath · - | — | [L141 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L141) Three, Rathe, remaining, devotees, ancient, command, streams |
| DevoteeDeath · 151>158 | devoteeKills == 37 → npc.valid and npc.NPCTypeID == TRIUMVIRATE\_TYPE | MoveTo x, y, z, -1, true |
| DevoteeDeath · 151 | devoteeKills == 37 | [L169 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L169) Bound, Rathe's, Triumvirate, Soil, advances, judgment, devotee, breaks, apart |
| TriumvirateDeath · 179 | triKills == 3 | [L191 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L191) Triumvirate, defender, trembles, ancient, beneath, command • MoveTo x, y, z, -1, true |
| TriumvirateSpawn · 196 | triKills \< 3 | set\_timer "invis", 60000 |
| TriumvirateCombat · 203 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| TriumvirateCombat · 206 | otherwise | stop\_timer "drophate" |
| TriumvirateCombat · 206>209 | otherwise → NPC.Race == 233 | SetRace 209 |
| TriumvirateTimer · 217 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| TriumvirateTimer · 229>230 | e.timer == "invis" → NPC.Race == 209 | SetRace 233 |
| TriumvirateTimer · 229>233 | e.timer == "invis" → otherwise | SetRace 209 |
| BossSpawn · - | — | set\_timer bossTimer, 60000 |
| BossCombat · 254 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| BossCombat · 260 | otherwise | stop\_timer "drophate" |
| BossCombat · 260>269 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| BossTimer · 279 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| BossTimer · 279>293 | e.timer == "drophate" → NPC.HPRatio \< 49 and bossTriumvirates \> 0 | SetHP NPC.MaxHP / 2 |
| BossTimer · 297 | e.timer == "protectors" | MoveTo x, y, z, -1, true • spawn2 A\_Triumvirate\_Protector · PROTECTOR\_TYPE, 0, 0, x + xOffset\[j\], y + yOffset\[j\], z+5, 0 |
| BossTimer · 314>319 | e.timer == "triumvirates" → bossWave == 1 | [L326 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L326) Three, defender's, judgment, temple's, advance, ancient • MoveTo x, y, z, -1, true |
| BossTimer · 314>328>333 | e.timer == "triumvirates" → otherwise → npc.valid and npc.NPCTypeID == TRIUMVIRATE2\_TYPE and not npc:IsEngaged() | MoveTo x, y, z, -1, true |
| BossTriumvirateDeath · 347 | bossTriumvirates == 0 | [L348 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L348) crumbles, defender, guardian, settling, strength · standing |
| EventSuccess · 354 | bossTriumvirates \> 0 | FailRing FailRing "required boss Triumvirate kills missing when final guardian died" |
| EventSuccess · - | — | depop\_all PROTECTOR\_TYPE |
| EventSuccess · - | — | depop\_all TRIUMVIRATE2\_TYPE |
| EventSuccess · - | — | depop\_all ELEMDESPAWN\_TYPE |
| EventSuccess · 366 | NPC.NPCTypeID == PERFECTED\_TYPE | depop\_with\_timer POEELEM3DAY\_TYPE |
| EventSuccess · - | — | signal arbitor\_guy · ARBITOR\_GUY\_TYPE, 4 |
| EventSuccess · - | — | [L371 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/DustRing.lua#L371) Dust, Ring, complete, defender, temple's, ancient, binding |
| DespawnSpawn · - | — | set\_timer "depop", 5880000 |
| DespawnTimer · 379 | e.timer == "depop" and (not guard.active or guard:owns(NPC)) | FailRing FailRing "98-minute controller timeout" • depop |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.death\_complete WARDER\_TYPE guard:wrap(WarderDeath) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.death\_complete DEVOTEE\_TYPE guard:wrap(DevoteeDeath) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.death\_complete TRIUMVIRATE\_TYPE guard:wrap(TriumvirateDeath) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.spawn TRIUMVIRATE\_TYPE guard:wrap(TriumvirateSpawn) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.combat TRIUMVIRATE\_TYPE guard:wrap(TriumvirateCombat) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.timer TRIUMVIRATE\_TYPE guard:wrap(TriumvirateTimer) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.death\_complete TRIUMVIRATE2\_TYPE guard:wrap(BossTriumvirateDeath) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.spawn PERFECTED\_TYPE guard:wrap(BossSpawn) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.combat PERFECTED\_TYPE guard:wrap(BossCombat) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.timer PERFECTED\_TYPE guard:wrap(BossTimer) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.death\_complete PERFECTED\_TYPE guard:wrap(EventSuccess) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.spawn FOLLOWER\_TYPE guard:wrap(BossSpawn) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.combat FOLLOWER\_TYPE guard:wrap(BossCombat) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.timer FOLLOWER\_TYPE guard:wrap(BossTimer) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.death\_complete FOLLOWER\_TYPE guard:wrap(EventSuccess) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.spawn ELEMDESPAWN\_TYPE guard:wrap(DespawnSpawn) |
| event\_encounter\_load · - | — | register\_npc\_event "DustRing" Event.timer ELEMDESPAWN\_TYPE guard:wrap(DespawnTimer) |

## Q03109

**MudRing** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua)

NPC candidates 218317, 218418, 218419, 218357, 218358, 218359, 218360, 218365, 218394

**Inputs** · true / true \| true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnRequired · 75>76 | terminal or (not active and phase ~= "blue") → ok and mob and mob.valid | Depop |
| Track · 87 | not Live(mob) | FailRing FailRing "required "..tostring(phase).." spawn failed" |
| Track · - | — | SetEntityVariable "mud\_required\_id", tostring(id) |
| Track · - | — | SetEntityVariable "mud\_required\_token", token |
| SpawnTracked · - | — | Track Track SpawnRequired(typ, x, y, z, h) • SpawnRequired SpawnRequired typ, x, y, z, h |
| Cleanup · - | — | depop\_all typ |
| FailureMessage · 130 | text:find("98-minute", 1, true) | [L131 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L131) motionless, guardians, allotted, temple's, binding |
| FailureMessage · 132 | text:find("orphaned", 1, true) or text:find("untracked", 1, true) | [L133 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L133) Its, interrupted, guardians, temple's, muddite, resumed |
| FailureMessage · 134 | text:find("timeout controller", 1, true) or text:find("type=218394", 1, true) | [L135 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L135) Its, sustaining, guardians, temple's, muddite, faded |
| FailureMessage · 136 | text == "required mudlet expired without a kill" | [L137 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L137) unchallenged, scattered, lifeless, remained, temple's |
| FailureMessage · 138 | text == "lurker died before required split waves" | [L139 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L139) Sludge, Lurker, Its, transformations, unfinished, scattered, complete, muddite |
| FailureMessage · 140 | text:find("failed to spawn", 1, true) or text:find("spawn failed", 1, true) or text == "incomplete red wave" | [L141 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L141) Muck, continue, guardian, summoned, bubbles, muddite |
| FailureMessage · 142 | text:find("missing", 1, true) or text == "red mudwalker expired without a kill" | [L143 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L143) continue, draining, guardian, muddite, defeat · hunt, standing |
| FailureMessage · 144 | otherwise | [L145 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L145) Its, unexpectedly, guardians, collapse, temple's, binding |
| callback 150 · - | — | [L152 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L152) Opening, mudwalkers, blue |
| callback 150 · - | — | Cleanup Cleanup |
| callback 150 · - | — | [L162 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L162) variable • FailureMessage FailureMessage reason |
| TryUnlock · 172 | not Live(lurker) | FailRing FailRing "Sludge Lurker missing after the red wave" |
| TryUnlock · - | — | BeginPhase BeginPhase "lurker" |
| TryUnlock · - | — | Track Track lurker |
| TryUnlock · - | — | LurkerSignal LurkerSignal {self=lurker, signal=1} |
| TryUnlock · - | — | depop\_all RUNNER\_TYPE |
| TryUnlock · - | — | [L180 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L180) Sludge, Lurker, mudwalker, dragging, bursts, heaves, filth |
| event\_timer · 186>189>192 | not initialized → not active and blueKills == 0 → elist:IsMobSpawnedByNpcTypeID(typ) | FailRing FailRing "orphaned event after script load" |
| event\_timer · 186>189>196 | not initialized → not active and blueKills == 0 → Live(mob) and mob.NPCTypeID == BLUE\_MUDWALKER\_TYPE and mob:GetEntityVariable("mud\_required\_token") ~= "" | FailRing FailRing "orphaned opening wave after script load" |
| event\_timer · 225>227 | missing → os.time() - missingSince \>= RUNNER\_GRACE | FailRing FailRing "NPC missing without confirmed kill: "..tostring(missingDetail) |
| event\_timer · - | — | TryUnlock TryUnlock |
| BlueDeath · - | — | set\_timer "mud\_watchdog", 5000, encounter |
| BlueDeath · 238 | blueKills == 0 | BeginPhase BeginPhase "blue" |
| BlueDeath · 238>249>251 | blueKills == 0 → Live(mob) and mob.ID ~= 0 and mob.NPCTypeID == BLUE\_MUDWALKER\_TYPE → blueSpawnPoints\[spawnID\] and not seen\[spawnID\] | Track Track mob |
| BlueDeath · - | — | SetEntityVariable "mud\_blue\_counted", "1" |
| BlueDeath · 268 | not reds\[i\] | SpawnRequired SpawnRequired RED\_MUDWALKER\_TYPE, loc\[1\], loc\[2\], loc\[3\], loc\[4\] • SetEntityVariable "mud\_red\_id", tostring(reds\[i\]) • SetEntityVariable "mud\_generation", session..":"..generation |
| BlueDeath · 268>271 | not reds\[i\] → not Live(mob) | FailRing FailRing "red mudwalker failed to spawn" |
| BlueDeath · 283>288 | blueKills == 16 and not incompleteBlueWave and next(required) == nil and not elist:IsMobSpawnedByNpcTypeID(BLUE\_MUDWALKER\_TYPE) → not reds\[i\] or not Live(elist:GetMob(reds\[i\])) | FailRing FailRing "incomplete red wave" |
| BlueDeath · 283>294 | blueKills == 16 and not incompleteBlueWave and next(required) == nil and not elist:IsMobSpawnedByNpcTypeID(BLUE\_MUDWALKER\_TYPE) → not Live(mob) | FailRing FailRing "timeout controller failed to spawn" |
| BlueDeath · 283>297 | blueKills == 16 and not incompleteBlueWave and next(required) == nil and not elist:IsMobSpawnedByNpcTypeID(BLUE\_MUDWALKER\_TYPE) → not Live(mob) | FailRing FailRing "Sludge Lurker failed to spawn" |
| BlueDeath · 283 | blueKills == 16 and not incompleteBlueWave and next(required) == nil and not elist:IsMobSpawnedByNpcTypeID(BLUE\_MUDWALKER\_TYPE) | [L317 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L317) Within, Sludge, Lurker, surrounding, mudwalkers, mudwalker, hulking, bursts • SpawnRequired SpawnRequired MUDESPAWN\_TYPE, 338, 88, 68.625, 0 • SpawnRequired SpawnRequired SLUDGE\_LURKER\_TYPE, 339, 92, 81.751, 0 • SetTimer 7200000 • stop\_timer "depop", mob |
| RedSpawn · - | — | set\_timer "depop", 7200000 |
| RedTimer · 337>338 | e.timer == "depop" → (active or phase == "blue") and NPC:GetEntityVariable("mud\_generation") == session..":"..generation | FailRing FailRing "red mudwalker expired without a kill" |
| RedTimer · 337 | e.timer == "depop" | RemoveFromReds RemoveFromReds NPC.ID • depop |
| RedDeath · 358>359 | not active → ok and mob and mob.valid | Depop |
| RedDeath · - | — | TryUnlock TryUnlock |
| RunnerSpawn · 369 | not active | Depop |
| RunnerSpawn · - | — | SetEntityVariable "mud\_generation", session..":"..generation |
| RunnerSpawn · - | — | MoveTo 339, 92, 81.751, -1, true |
| RunnerWaypointArrive · - | — | SetEntityVariable "mud\_arrived", "1" |
| RunnerWaypointArrive · - | — | Depop |
| RunnerWaypointArrive · - | — | TryUnlock TryUnlock |
| LurkerSpawn · 385 | lurkerState == 0 | set\_next\_hp\_event 80 |
| LurkerSpawn · 388 | lurkerState == 1 | SetHP math.floor(NPC.MaxHP \* 0.80) • set\_next\_hp\_event 60 |
| LurkerSpawn · 392 | lurkerState == 2 | SetHP math.floor(NPC.MaxHP \* 0.60) • set\_next\_hp\_event 40 |
| LurkerSpawn · 396 | lurkerState == 3 | SetHP math.floor(NPC.MaxHP \* 0.40) • set\_next\_hp\_event 20 |
| LurkerSpawn · 400 | lurkerState == 4 | SetHP math.floor(NPC.MaxHP \* 0.20) |
| LurkerSignal · 406 | e.signal == 1 and phase == "lurker" and Owns(NPC) | MoveTo runX, runY, runZ, -1, true |
| LurkerHpEvent · - | — | BeginPhase BeginPhase "mudlets" |
| LurkerHpEvent · - | — | [L428 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L428) Sludge, Lurker, Quivering, themselves, grasping, ruptures, spraying, mudlets |
| LurkerHpEvent · - | — | depop |
| MudletSpawn · - | — | set\_timer "depop", 300000 |
| MudletTimer · 445 | e.timer == "depop" and phase == "mudlets" and Owns(NPC) | FailRing FailRing "required mudlet expired without a kill" |
| MudletDeath · 457 | next(required) == nil | [L461 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L461) Pools, Sludge, Lurker's, restoring, splatters, together, hulking, across • BeginPhase BeginPhase "lurker" |
| LurkerDeath · 467 | lurkerState ~= 4 | FailRing FailRing "lurker died before required split waves" |
| LurkerDeath · - | — | BeginPhase BeginPhase "gorgers" |
| LurkerDeath · - | — | SpawnTracked SpawnTracked FILTH\_GORGER\_TYPE, loc\[1\], loc\[2\], loc\[3\], 0 |
| LurkerDeath · - | — | MoveTo runX, runY, runZ, -1, true |
| LurkerDeath · - | — | [L478 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L478) Sludge, Lurker, Four, themselves, collapses, churning, dripping, bloated |
| GorgerDeath · 490 | next(required) == nil | [L504 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L504) drenching, misshapen, scattered, guardian, towering • BeginPhase BeginPhase "final" • SpawnTracked SpawnTracked t, 339, 92, 77, 0 • MoveTo runX, runY, runZ, -1, true |
| MonsterousSpawn · - | — | set\_timer "adds", 60000 |
| MonsterousCombat · 515 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| MonsterousCombat · 518 | otherwise | stop\_timer "drophate" |
| MonsterousCombat · 518>527 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| MonsterousTimer · 537 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| MonsterousTimer · 549 | e.timer == "adds" | spawn2 A\_Muddite\_Mudling · MUDDITE\_MUDLING\_TYPE, 0, 0, x + math.random(-50, 50), y + math.random(-50, 50), z, 0 |
| EventSuccess · - | — | Cleanup Cleanup |
| EventSuccess · - | — | depop\_all MUDESPAWN\_TYPE |
| EventSuccess · 565 | NPC.NPCTypeID == MONSTEROUS\_MUDWALKER\_TYPE | depop\_with\_timer MUDDITE\_GUY\_TYPE |
| EventSuccess · - | — | signal arbitor\_guy · ARBITOR\_GUY\_TYPE, 2 |
| EventSuccess · - | — | [L581 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/MudRing.lua#L581) Mud, Ring, motionless, thunderous, complete, guardian, ruptures |
| DespawnSpawn · - | — | set\_timer "depop", 5880000 |
| DespawnTimer · 589 | e.timer == "depop" | FailRing FailRing "98-minute event timeout" • depop |
| callback 596 · 598 | not ok | FailRing FailRing "callback error: "..tostring(err) |
| event\_encounter\_load · - | — | set\_timer "mud\_watchdog", 5000, encounter |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete BLUE\_MUDWALKER\_TYPE Safe(BlueDeath) • Safe Safe BlueDeath |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn RED\_MUDWALKER\_TYPE Safe(RedSpawn) • Safe Safe RedSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.timer RED\_MUDWALKER\_TYPE Safe(RedTimer) • Safe Safe RedTimer |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete RED\_MUDWALKER\_TYPE Safe(RedDeath) • Safe Safe RedDeath |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn RUNNER\_TYPE Safe(RunnerSpawn) • Safe Safe RunnerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.waypoint\_arrive RUNNER\_TYPE Safe(RunnerWaypointArrive) • Safe Safe RunnerWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn SLUDGE\_LURKER\_TYPE Safe(LurkerSpawn) • Safe Safe LurkerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.signal SLUDGE\_LURKER\_TYPE Safe(LurkerSignal) • Safe Safe LurkerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.hp SLUDGE\_LURKER\_TYPE Safe(LurkerHpEvent) • Safe Safe LurkerHpEvent |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete SLUDGE\_LURKER\_TYPE Safe(LurkerDeath) • Safe Safe LurkerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn MUCK\_MUDLET\_TYPE Safe(MudletSpawn) • Safe Safe MudletSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.timer MUCK\_MUDLET\_TYPE Safe(MudletTimer) • Safe Safe MudletTimer |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.combat MUCK\_MUDLET\_TYPE Safe(MudletCombat) • Safe Safe MudletCombat |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete MUCK\_MUDLET\_TYPE Safe(MudletDeath) • Safe Safe MudletDeath |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete FILTH\_GORGER\_TYPE Safe(GorgerDeath) • Safe Safe GorgerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn MONSTEROUS\_MUDWALKER\_TYPE Safe(MonsterousSpawn) • Safe Safe MonsterousSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.combat MONSTEROUS\_MUDWALKER\_TYPE Safe(MonsterousCombat) • Safe Safe MonsterousCombat |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.timer MONSTEROUS\_MUDWALKER\_TYPE Safe(MonsterousTimer) • Safe Safe MonsterousTimer |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete MONSTEROUS\_MUDWALKER\_TYPE Safe(EventSuccess) • Safe Safe EventSuccess |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn MERCILESS\_MUDSLINGER\_TYPE Safe(MonsterousSpawn) • Safe Safe MonsterousSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.combat MERCILESS\_MUDSLINGER\_TYPE Safe(MonsterousCombat) • Safe Safe MonsterousCombat |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.timer MERCILESS\_MUDSLINGER\_TYPE Safe(MonsterousTimer) • Safe Safe MonsterousTimer |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.death\_complete MERCILESS\_MUDSLINGER\_TYPE Safe(EventSuccess) • Safe Safe EventSuccess |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.spawn MUDESPAWN\_TYPE Safe(DespawnSpawn) • Safe Safe DespawnSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "MudRing" Event.timer MUDESPAWN\_TYPE Safe(DespawnTimer) • Safe Safe DespawnTimer |

## Q03113

**player** · dialogue, quest lead, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 6>8>9 | door\_id \>= 9 and door\_id \<= 11 → eq.get\_qglobals(NPC).earthb\_key → NPC:HasZoneFlag(222) == false | SetZoneFlag 222 |
| event\_click\_door · 6>8 | door\_id \>= 9 and door\_id \<= 11 → eq.get\_qglobals(NPC).earthb\_key | MovePC 222, -764, 333, -59, 132 |
| event\_click\_door · 6>13 | door\_id \>= 9 and door\_id \<= 11 → NPC:HasZoneFlag(222) or RaidWilling.CanEnter(NPC, 222) | MovePC 222, -764, 333, -59, 132 |
| event\_click\_door · 6>16 | door\_id \>= 9 and door\_id \<= 11 → otherwise | [L17 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/player.lua#L17) portal, safely, lack, pass |

## Q03114

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · 5 | guild\_id \> 1 or (guild\_id == 1 and eq.guild\_one\_raid\_window\_open()) | load\_encounter "StoneRing" |
| file · 5 | guild\_id \> 1 or (guild\_id == 1 and eq.guild\_one\_raid\_window\_open()) | load\_encounter "MudRing" |
| file · 5 | guild\_id \> 1 or (guild\_id == 1 and eq.guild\_one\_raid\_window\_open()) | load\_encounter "VineRing" |
| file · 5 | guild\_id \> 1 or (guild\_id == 1 and eq.guild\_one\_raid\_window\_open()) | load\_encounter "DustRing" |
| file · - | — | load\_encounter "Traps" |

## Q03110

**StoneRing** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua)

NPC candidates 218369, 218370, 218395, 218371, 218372, 218373, 218374

**Inputs** · true / true \| true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 105 · - | — | FailRing FailRing reason |
| FailureMessage · 110 | text:find("98-minute", 1, true) | [L111 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L111) motionless, guardians, allotted, strength, temple's |
| FailureMessage · 112 | text:find("orphaned", 1, true) or text:find("untracked", 1, true) | [L113 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L113) interrupted, guardians, temple's, failing, leaving |
| FailureMessage · 114 | text:find("timeout controller", 1, true) or text:find("type=218395", 1, true) | [L115 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L115) Its, sustaining, guardians, lifeless, strength, temple's · request |
| FailureMessage · 116 | text:find("failed to spawn", 1, true) or text:find("spawn failed", 1, true) or text == "incomplete red wave" | [L117 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L117) Stone, shattered, continue, guardian, summoned, beneath |
| FailureMessage · 118 | text:find("missing", 1, true) or text == "red mudwalker expired without a kill" | [L119 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L119) continue, guardian, strength, binding, breaks · hunt |
| FailureMessage · 120 | otherwise | [L121 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L121) unexpectedly, guardians, strength, temple's, binding |
| callback 126 · - | — | depop\_all typ |
| callback 126 · - | — | [L140 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L140) variable • FailureMessage FailureMessage reason |
| TriggerDeath · 155>157 | not elist:IsMobSpawnedByNpcTypeID(myType) → not guard.active | start {ROCK\_CREATION\_TYPE, CRUMBLING\_STONE\_MASS\_TYPE, PILE\_OF\_BOULDERS\_TYPE, BOULDER\_THROWER\_TYPE} |
| TriggerDeath · 155 | not elist:IsMobSpawnedByNpcTypeID(myType) | [L178 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L178) Massive, fortifications, themselves, crushing, grinding, together |
| FortDeath · 189 | fortKills == 43 | [L195 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L195) Rock, Monstrosity's, fortification, thunderous, grinding, shatters, strength |
| RubbleSpawnEvent · - | — | set\_next\_hp\_event 20 |
| RubbleHpEvent · 204 | e.hp\_event == 20 and guard:owns(NPC) and rubbleIds\[NPC.ID\] and not weakened\[NPC.ID\] | set\_timer "wipe", 5000 • MoveTo loc\[1\], loc\[2\], loc\[3\], loc\[4\], true |
| RubbleWaypointArrive · 247 | runX and runY and runZ | MoveTo runX, runY, runZ, -1, false |
| RubbleWaypointArrive · - | — | depop\_all MOUND\_OF\_RUBBLE\_TYPE |
| RubbleWaypointArrive · - | — | [L250 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L250) Rock, Monstrosity, gathered, grinding, strength, together, bearing |
| MonstrosityDeath · - | — | SpawnHeaps SpawnHeaps e |
| SpawnHeaps · 266 | runX and runY and runZ | MoveTo runX, runY, runZ, -1, true |
| SpawnHeaps · 271 | heapKills == 0 | [L280 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L280) Rock, Monstrosity, intruders, stillness, towering, crashes, forward • set\_timer "lie", 1000, mob |
| SpawnHeaps · 281 | otherwise | [L283 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L283) Fresh, themselves, crushing, temple's, together, bearing |
| HeapDeath · 294 | heapKills == 4 or heapKills == 8 or heapKills == 12 or heapKills == 16 or heapKills == 20 | SpawnHeaps SpawnHeaps |
| HeapDeath · 297 | heapKills == 24 | [L311 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L311) remaining, advances, defender, grinding, shatters • depop\_all PEREGRIN\_ROCKSKULL\_TYPE • MoveTo runX, runY, runZ, -1, false |
| BossCombat · 316 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| BossCombat · 318 | otherwise | stop\_timer "drophate" |
| BossCombat · 318>326 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| BossTimer · 334 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| BossTimer · 346 | e.timer == "lie" | SetAppearance 3 • stop\_timer e.timer |
| EventSuccess · - | — | depop\_all STONEDESPAWN\_TYPE |
| EventSuccess · 366 | NPC.NPCTypeID == PEREGRIN\_ROCKSKULL\_TYPE | depop\_with\_timer STONE\_GUY\_TYPE |
| EventSuccess · - | — | signal arbitor\_guy · ARBITOR\_GUY\_TYPE, 1 |
| EventSuccess · - | — | [L371 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/StoneRing.lua#L371) Its, Stone, Ring, collapses, complete, guardian, strength, temple's |
| DespawnSpawn · - | — | set\_timer "depop", 5880000 |
| DespawnTimer · 379 | e.timer == "depop" and (not guard.active or guard:owns(NPC)) | FailRing FailRing "98-minute controller timeout" • depop |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.death\_complete id guard:wrap(TriggerDeath) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.death\_complete FORTIFICATION\_TYPE guard:wrap(FortDeath) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.spawn MOUND\_OF\_RUBBLE\_TYPE guard:wrap(RubbleSpawnEvent) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.hp MOUND\_OF\_RUBBLE\_TYPE guard:wrap(RubbleHpEvent) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.timer MOUND\_OF\_RUBBLE\_TYPE guard:wrap(RubbleTimerEvent) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.waypoint\_arrive MOUND\_OF\_RUBBLE\_TYPE guard:wrap(RubbleWaypointArrive) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.spawn STONEDESPAWN\_TYPE guard:wrap(DespawnSpawn) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.timer STONEDESPAWN\_TYPE guard:wrap(DespawnTimer) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.death\_complete ROCK\_MONSTROSITY\_TYPE guard:wrap(MonstrosityDeath) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.death\_complete STONE\_HEAP\_TYPE guard:wrap(HeapDeath) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.death\_complete ENCRUSTED\_DIRT\_CLOUD\_TYPE guard:wrap(EventSuccess) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.death\_complete PEREGRIN\_ROCKSKULL\_TYPE guard:wrap(EventSuccess) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.combat ENCRUSTED\_DIRT\_CLOUD\_TYPE guard:wrap(BossCombat) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.combat PEREGRIN\_ROCKSKULL\_TYPE guard:wrap(BossCombat) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.timer ENCRUSTED\_DIRT\_CLOUD\_TYPE guard:wrap(BossTimer) |
| event\_encounter\_load · - | — | register\_npc\_event "StoneRing" Event.timer PEREGRIN\_ROCKSKULL\_TYPE guard:wrap(BossTimer) |

## Q03106

**Tantisala Jaggedtooth** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/Tantisala_Jaggedtooth.lua)

NPC candidates 218038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| event\_combat · 4 | otherwise | stop\_timer "drophate" |
| event\_combat · 4>12 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| event\_timer · 21 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |

## Q03111

**Traps** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/Traps.lua)

Source text matches [T02875](../../zones/poeartha/t-poeartha.md#t02875). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03112

**VineRing** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua)

NPC candidates 218019, 218362, 218363, 218364, 218420, 218396

**Inputs** · true / true \| true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 41 · - | — | FailRing FailRing reason |
| FailureMessage · 46 | text:find("98-minute", 1, true) | [L47 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua#L47) Living, guardians, allotted, beneath, drawing, passed |
| FailureMessage · 48 | text:find("orphaned", 1, true) or text:find("untracked", 1, true) | [L49 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua#L49) Writhing, interrupted, guardians, remaining, temple's, beneath |
| FailureMessage · 50 | text:find("timeout controller", 1, true) or text:find("type=218396", 1, true) | [L51 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua#L51) Its, sustaining, guardians, temple's, beneath, living |
| FailureMessage · 52 | text:find("failed to spawn", 1, true) or text:find("spawn failed", 1, true) or text == "incomplete red wave" | [L53 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua#L53) Living, continue, guardian, beneath, strain, temple |
| FailureMessage · 54 | text:find("missing", 1, true) or text == "red mudwalker expired without a kill" | [L55 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua#L55) continue, guardian, beneath, defeat, tangle · hunt |
| FailureMessage · 56 | otherwise | [L57 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua#L57) Coiling, unexpectedly, sustaining, guardians, temple's, beneath |
| callback 62 · - | — | depop\_all typ |
| callback 62 · - | — | [L74 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua#L74) variable • FailureMessage FailureMessage reason |
| TaintedDeath · 88 | taintedKills == 3 | start {TAINTED\_TYPE} |
| TaintedDeath · 98>101 | taintedKills \>= 3 and taintedKills \<= 30 and taintedKills % 3 == 0 → taintedKills \< 30 | [L102 MessageClose](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua#L102) Living, bloodthirsty, creature, knotting, tendrils, remains · variable |
| TaintedDeath · 109 | taintedKills \>= 30 and not elist:IsMobSpawnedByNpcTypeID(TAINTED\_TYPE) | [L124 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua#L124) Living, bloodthirsty, creatures, crashes, remains, tainted |
| BloodthirstyDeath · 138 | bloodKills == 10 | [L150 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua#L150) Thick, bloodthirsty, collapses, creature, defender, temple's • MoveTo runX, runY, runZ, -1, true |
| BossSpawn · - | — | set\_timer "adds", 60000 |
| BossCombat · 161 | e.joined | set\_timer "drophate", math.random(45000, 60000) • stop\_timer "depop\_adds" |
| BossCombat · 166 | otherwise | stop\_timer "drophate" • set\_timer "depop\_adds", 600000 |
| BossCombat · 166>176 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| BossTimer · 185 | not guard:owns(NPC) | stop\_timer e.timer |
| BossTimer · 186 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| BossTimer · 198>212>213 | e.timer == "adds" → not guard.active → add and add.valid | Depop |
| BossTimer · 198 | e.timer == "adds" | [L219 MessageClose](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua#L219) Mangled, creatures, thrashing, defender, temple's, drives • spawn2 A\_Mangled\_Vegerog · MANGLED\_TYPE, 0, 0, x + xOffset, y + yOffset, z+5, 0 |
| BossTimer · 221 | e.timer == "depop\_adds" | stop\_timer e.timer • depop\_all MANGLED\_TYPE |
| EventSuccess · - | — | depop\_all MANGLED\_TYPE |
| EventSuccess · - | — | depop\_all VEGDESPAWN\_TYPE |
| EventSuccess · 241 | NPC.NPCTypeID == BOSS\_TYPE | depop\_with\_timer VEGEROG\_GUY\_TYPE |
| EventSuccess · - | — | signal arbitor\_guy · ARBITOR\_GUY\_TYPE, 3 |
| EventSuccess · - | — | [L246 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poeartha/encounters/VineRing.lua#L246) Vine, Ring, loosening, complete, defender, temple's, twisting |
| MangledSpawn · - | — | set\_timer "depop", 600000 |
| MangledTimer · 262 | e.timer == "depop" | depop |
| DespawnSpawn · - | — | set\_timer "depop", 5880000 |
| DespawnTimer · 272 | e.timer == "depop" and (not guard.active or guard:owns(NPC)) | FailRing FailRing "98-minute controller timeout" • depop |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.death\_complete TAINTED\_TYPE guard:wrap(TaintedDeath) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.death\_complete BLOODTHIRSTY\_TYPE guard:wrap(BloodthirstyDeath) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.spawn BOSS\_TYPE guard:wrap(BossSpawn) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.combat BOSS\_TYPE guard:wrap(BossCombat) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.timer BOSS\_TYPE guard:wrap(BossTimer) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.death\_complete BOSS\_TYPE guard:wrap(EventSuccess) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.spawn FAKE\_BOSS\_TYPE guard:wrap(BossSpawn) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.combat FAKE\_BOSS\_TYPE guard:wrap(BossCombat) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.timer FAKE\_BOSS\_TYPE guard:wrap(BossTimer) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.death\_complete FAKE\_BOSS\_TYPE guard:wrap(EventSuccess) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.spawn MANGLED\_TYPE guard:wrap(MangledSpawn) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.combat MANGLED\_TYPE guard:wrap(MangledCombat) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.timer MANGLED\_TYPE guard:wrap(MangledTimer) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.spawn VEGDESPAWN\_TYPE guard:wrap(DespawnSpawn) |
| event\_encounter\_load · - | — | register\_npc\_event "VineRing" Event.timer VEGDESPAWN\_TYPE guard:wrap(DespawnTimer) |

