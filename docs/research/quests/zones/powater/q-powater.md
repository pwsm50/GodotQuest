# Plane of Water · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a swarm](#q03640) · [Coirnav](#q03641) · [Essence of Water](#q03639) · [Fishlords](#q03642) · [script init](#q03644) · [Traps](#q03643)

## Q03640

**a swarm** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/powater/a_swarm.lua)

NPC candidates 216073

Source text matches [T03397](../../zones/powater/t-powater.md#t03397). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03641

**Coirnav** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/powater/encounters/Coirnav.lua)

**Inputs** · ^%d+$

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| RP · - | — | [L89 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/powater/encounters/Coirnav.lua#L89) variable |
| Log · 93 | c.valid and c.GM | [L93 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/powater/encounters/Coirnav.lua#L93) variable |
| Log · 95 | kind=="WARN"or kind=="ERROR"or kind=="FAIL"or kind=="RESET" | set\_data key, trace:sub(1,4000) |
| Notice · 101 | not notices\[key\]or Now()-notices\[key\]\>=30 | Now Now • Log Log kind, text |
| Save · - | — | set\_data stateKey, table.concat({phase,attempt,started,deadline,waves,kills,nextWarning,nextLing,cooldownUntil,bossID,cleanupAt,table.concat(entries,";")},"\|") |
| Load · 116>118 | f\[12\]~="" → not slot or slot~=#restored+1 or id==0 or not ACTORS\[t\] | bad bad "Interrupted or invalid NPC creation" |
| Load · 121>124 | n\[1\]\>=1 and n\[1\]\<=3 → n\[5\]\<1 or n\[10\]==0 or (duration~=EVENT\_SECONDS and duration~=LEGACY\_EVENT\_SECONDS) | bad bad "Invalid active event clock/identity" |
| Load · 121>128 | n\[1\]\>=1 and n\[1\]\<=3 → #restored~=expected or(n\[1\]\>=2 and(n\[5\]~=3 or n\[6\]~=75)) | bad bad "Saved phase does not match completed wave milestones" |
| Load · 121>131>134 | n\[1\]\>=1 and n\[1\]\<=3 → slot\<=n\[5\]\*26 → r.typ~=typ or r.kind~=kind or(kind==1 and r.status==2) | bad bad "Saved wave actor differs from its plan" |
| Load · 121>136 | n\[1\]\>=1 and n\[1\]\<=3 → r.kind~=3 or r.typ~=MINIS\[slot-78\] | bad bad "Saved miniboss identity differs from its plan" |
| Load · 121>138 | n\[1\]\>=1 and n\[1\]\<=3 → count~=n\[6\] | bad bad "Saved fiend kill count differs from confirmed deaths" |
| Load · 139 | #restored~=0 | bad bad "Inactive event retained phase actors" |
| Tag · - | — | SetEntityVariable "coirnav\_attempt", tostring(attempt) • SetEntityVariable "coirnav\_slot", tostring(slot) |
| Tag · - | — | SetEntityVariable "coirnav\_entity", tostring(r.entity) • SetEntityVariable "coirnav\_counted", "0" |
| NativeBoss · - | — | Live Live n |
| Boss · 158 | eq.get\_zone\_guild\_id()==1 | BossPoint BossPoint • NativeBoss NativeBoss n |
| Boss · - | — | BossPoint BossPoint |
| Boss · - | — | NPCIDs NPCIDs |
| RetireBoss · - | — | SetEntityVariable "coirnav\_retired", "1" • Depop false |
| ReconcileBoss · - | — | Boss Boss |
| ReconcileBoss · - | — | NPCIDs NPCIDs |
| ReconcileBoss · 178 | NativeBoss(n)and n.ID~=keep.ID | RetireBoss RetireBoss n • Notice Notice "duplicate-boss", "WARN", "Removed duplicate native Coirnav; retained encounter identity." |
| ReconcileBoss · - | — | BossPoint BossPoint |
| TagBoss · - | — | SetEntityVariable "coirnav\_attempt", tostring(attempt) • SetEntityVariable "coirnav\_entity", tostring(bossID) |
| Cleanup · - | — | NPCIDs NPCIDs |
| Cleanup · 194 | Live(n)and ACTORS\[n.NPCTypeID\]and n.SpawnPointID==0 | Depop |
| Cleanup · - | — | GuardianPoint GuardianPoint |
| Cleanup · 197 | removeBoss | NPCIDs NPCIDs |
| Cleanup · 197>198 | removeBoss → NativeBoss(boss) | RetireBoss RetireBoss boss |
| ApplyCooldown · - | — | BossPoint BossPoint |
| ApplyCooldown · 203 | not p | Notice Notice "boss-point", "ERROR", "Coirnav spawnpoint missing; recovery will retry." |
| ApplyCooldown · - | — | Now Now |
| ApplyCooldown · - | — | SetTimer ms • Now Now |
| ApplyCooldown · - | — | GuardianPoint GuardianPoint |
| ApplyCooldown · 207 | otherwise | Notice Notice "guardian-point", "ERROR", "Guardian spawnpoint missing; recovery will retry." |
| ApplyCooldown · - | — | Notice Notice "cooldown", "RESET", string.format("Coirnav reuse restored; %.1f minutes remain.",ms/60000) |
| Ready · - | — | ReconcileBoss ReconcileBoss |
| Ready · - | — | Cleanup Cleanup false |
| Ready · - | — | ConfigureBoss ConfigureBoss n • GuardianPoint GuardianPoint |
| Ready · 220 | otherwise | Notice Notice "guardian-point", "ERROR", "Guardian spawnpoint missing; ready supervision will retry." |
| Ready · - | — | Save Save |
| Ready · 221 | announce | RP RP "The reef stirs as Coirnav and his Guardian return. Vapor, ice and water gather once more beneath the will of the Triumvirate." • Log Log "READY", "Coirnav and Guardian are ready for a fresh attempt." |
| callback 223 · - | — | Now Now |
| callback 223 · - | — | Now Now • Now Now |
| callback 223 · - | — | Boss Boss • Now Now • Now Now • Save Save |
| callback 223 · - | — | GuardianPoint GuardianPoint |
| callback 223 · - | — | RP RP "Three voices thunder as one through Coirnav. \\"The Triumvirate has spoken! These waters reject you. Be banished from our domain!\\" A crushing surge tears through the reef as his summoned defenders dissolve into water, ice and vapor." |
| callback 223 · 233 | fault | RP RP "\[Server\] The Coirnav event was reset by a server fault, not by your raid: "..reason.." Coirnav and his Guardian return in twenty minutes. Please screenshot this and let a GM know." • set\_data "coirnav-last-fault-"..tostring(eq.get\_zone\_guild\_id()), snapshot |
| callback 223 · - | — | Log Log "FAIL", reason.." Cleanup follows the banishment after two seconds; retry is twenty minutes." |
| callback 223 · 240 | Live(n) | CastSpell 1099, n.ID |
| Expired · 243 | Active()and Now()\>=deadline | Fail Fail "The event deadline expired." |
| EnsureInitialized · 246 | not initialized | Initialize Initialize |
| ArmSupervisor · - | — | set\_timer "watchdog", WATCHDOG\_MS, encounter |
| SpawnRecord · - | — | Save Save |
| SpawnRecord · - | — | spawn2 typ, grid or 0, 0, loc\[1\], loc\[2\], loc\[3\], loc\[4\]or 0 |
| SpawnRecord · 252 | not Live(n) | Fail Fail "Failed to spawn type "..typ.." in slot "..slot |
| SpawnRecord · 253 | r.entity==0 | Tag Tag n, r, slot |
| SpawnRecord · 254 | not Tagged(n,r,slot,false) | Fail Fail "Spawn returned an unverified NPC in slot "..slot |
| SpawnRecord · - | — | Save Save |
| SpawnWave · - | — | Save Save |
| SpawnWave · - | — | RP RP "Coirnav the Avatar of Water shouts, \\"Those that violate my domain will pay. I call upon the power imbued to me by "..name.."! Come forth my minions of "..element.." and destroy these intruders.\\"" |
| SpawnWave · - | — | Save Save • Log Log "WAVE", "Wave "..w.." created: 25 individually tracked fiends and its early miniboss." |
| LingWave · - | — | spawn2 typ, 70, 0, loc\[1\], loc\[2\], loc\[3\], 0 |
| LingWave · 274 | not Live(n) | Fail Fail "Final reinforcement spawn failed." |
| LingWave · - | — | SetEntityVariable "coirnav\_ling\_attempt", tostring(attempt) |
| LingWave · - | — | Now Now |
| LingWave · - | — | Save Save |
| LingWave · - | — | Log Log "WAVE", "Final reinforcements spawned; next wave in "..FINAL\_ADD\_INTERVAL\_SECONDS.." seconds." |
| callback 282 · 284>285>286 | phase==1 and waves==3 and kills==75 → r.kind==2 and r.status==0 → Live(n)and Tagged(n,r,slot,false) | Depop |
| callback 282 · 284 | phase==1 and waves==3 and kills==75 | Save Save • RP RP "The currents wrench across the reef as Pwelon, Nrinda and Vamuil gather before Coirnav. The Triumvirate speaks as one through the Avatar of Water: \\"We will permit no further advance. Pwelon, Nrinda, Vamuil - unite and drive these invaders from the depths!\\"" • ConfigureBoss ConfigureBoss Boss() • Boss Boss • Save Save • Log Log "PHASE", "All 75 fiends confirmed killed; three stronger minibosses summoned and Coirnav made attackable." |
| callback 282 · 292 | phase==2 | Save Save • Boss Boss • RP RP "Water surges, ice fractures and vapor coils through the reef as Coirnav summons the remaining defenders of the depths. The Triumvirate's voices thunder as one: \\"We shall not yield! Defenders of vapor, ice and water - rise! Let the depths claim these invaders!\\"" • LingWave LingWave • Log Log "PHASE", "All three stronger minibosses confirmed killed; final phase active without extending the deadline." |
| callback 282 · 292>294 | phase==2 → not n or not OwnedBoss(n,false) | Fail Fail "Coirnav disappeared during final transition." |
| ActorSpawn · 301>301 | creatingSlot → r and r.typ==NPC.NPCTypeIDand r.entity==0 | Tag Tag NPC, r, creatingSlot |
| ActorSpawn · 302 | creatingLing and LINGS\[NPC.NPCTypeID\] | SetEntityVariable "coirnav\_ling\_attempt", tostring(attempt) |
| ActorSpawn · - | — | EnsureInitialized EnsureInitialized |
| ActorSpawn · 305 | not Active()or not r or r.status~=0 or not Tagged(NPC,r,slot,false) | Depop • Notice Notice "foreign-spawn", "WARN", "Removed an untracked/duplicate event actor." |
| ActorDeath · - | — | EnsureInitialized EnsureInitialized |
| ActorDeath · 309 | not Active()or not r or r.status~=0 or not Tagged(NPC,r,slot,true)or NPC:GetEntityVariable("coirnav\_counted")=="1" | Notice Notice "foreign-death", "WARN", "Ignored stale, duplicate or untracked event death." |
| ActorDeath · - | — | SetEntityVariable "coirnav\_counted", "1" • Save Save |
| ActorDeath · - | — | Log Log "KILL", "Type "..r.typ.." slot "..slot.." entity "..r.entity.." confirmed killed." • Advance Advance |
| BossDeath · - | — | EnsureInitialized EnsureInitialized |
| BossDeath · 315 | (phase~=2 and phase~=3)or not OwnedBoss(NPC,true)or Expired() | Notice Notice "boss-death", "WARN", "Ignored unverified or premature Coirnav death." |
| BossDeath · - | — | Now Now • Save Save |
| BossDeath · - | — | Cleanup Cleanup false • ApplyCooldown ApplyCooldown |
| BossDeath · - | — | RP RP "Coirnav, the Avatar of Water, has fallen! His colossal form collapses, driving a thunderous shockwave through the reef. Ice shatters and currents roar as the voices of the Triumvirate fall silent. The united power of Povar, E\`ci and Tarew Marr has been overcome, and the Essence of Water rises from the depths!" |
| BossDeath · - | — | Log Log "SUCCESS", "Coirnav confirmed killed; successful reuse remains 138 hours." |
| BossSpawn · - | — | ArmSupervisor ArmSupervisor |
| BossSpawn · - | — | EnsureInitialized EnsureInitialized |
| BossSpawn · - | — | ReconcileBoss ReconcileBoss |
| BossSpawn · 327 | eq.get\_zone\_guild\_id()==1 | Ready Ready NPC, false • Log Log "QUAKE", "Native Guild 1 Coirnav repop superseded old state." |
| BossSpawn · 328>328 | Active() → not OwnedBoss(NPC,false) | Fail Fail "Coirnav unexpectedly respawned during an active attempt." |
| BossSpawn · 329>330 | phase==4 or phase==5 → otherwise | RetireBoss RetireBoss NPC • ApplyCooldown ApplyCooldown • Notice Notice "early-boss", "WARN", "Suppressed early Coirnav without extending cooldown." • Ready Ready NPC, true |
| BossSpawn · 331 | otherwise | Ready Ready NPC, false |
| GuardianDeath · - | — | EnsureInitialized EnsureInitialized |
| GuardianDeath · 334 | NPC.SpawnPointID~=GUARDIAN\_SPAWNID | Notice Notice "foreign-guardian", "WARN", "Ignored Guardian death outside the event spawnpoint." |
| GuardianDeath · 335 | phase~=0 | Notice Notice "guardian-death", "WARN", "Ignored Guardian death during an active attempt/cooldown." |
| GuardianDeath · - | — | Boss Boss |
| GuardianDeath · 336 | not n | Notice Notice "boss-missing", "ERROR", "Guardian killed while Coirnav was missing; preserving native boss cooldown." |
| GuardianDeath · 336>338 | not n → ownState and eq.get\_zone\_guild\_id()~=1 | RP RP "\[Server\] Coirnav is not in place to answer his Guardian. The reef will restore them shortly; kill the Guardian again once it returns." |
| GuardianDeath · - | — | Cleanup Cleanup false • Now Now |
| GuardianDeath · - | — | TagBoss TagBoss n • ConfigureBoss ConfigureBoss n • Save Save • SpawnWave SpawnWave 1 • ArmSupervisor ArmSupervisor |
| callback 344 · - | — | Load Load • Boss Boss |
| callback 344 · 347 | n and eq.get\_zone\_guild\_id()==1 and(not saved or not Active()or not OwnedBoss(n,false)) | Ready Ready n, false • Log Log "QUAKE", "Native Guild 1 boss admitted a fresh encounter." |
| callback 344 · 348>349 | saved and Active() → otherwise | Fail Fail "Reload found a missing/replaced Coirnav." • ConfigureBoss ConfigureBoss n • GuardianPoint GuardianPoint • Expired Expired |
| callback 344 · 350>351 | saved and(phase==4 or phase==5) → Now()\>=cooldownUntil and n | Ready Ready n, false |
| callback 344 · 350>352 | saved and(phase==4 or phase==5) → Now()\>=cleanupAt | Cleanup Cleanup true • ApplyCooldown ApplyCooldown |
| callback 344 · 353 | not saved and fallback and(fallback.phase==4 or fallback.phase==5) | Save Save • Log Log "ERROR", why.."; retained recorded terminal cooldown." |
| callback 344 · 353>354 | not saved and fallback and(fallback.phase==4 or fallback.phase==5) → Now()\>=cleanupAt | Ready Ready n, false • Cleanup Cleanup true • ApplyCooldown ApplyCooldown |
| callback 344 · 356 | not saved and fallback and fallback.phase\>=1 and fallback.phase\<=3 | Fail Fail why.."; interrupted attempt cannot be verified.", true |
| callback 344 · 357 | not saved | NPCIDs NPCIDs |
| callback 344 · 357>359 | not saved → why | Fail Fail "Untracked pre-recovery attempt found.", true • Ready Ready n, false • Log Log "ERROR", why.."; preserving unknown native boss cooldown." |
| callback 344 · 360 | n | Ready Ready n, false |
| callback 344 · - | — | Save Save • Log Log "LOAD", "Persistent event deadline and encounter-owned recovery active; red RP and GM-only diagnostics enabled." |
| Watchdog · - | — | EnsureInitialized EnsureInitialized • Boss Boss |
| Watchdog · 365>367 | Active() → not BossPoint() | Fail Fail "Coirnav spawnpoint disappeared." |
| Watchdog · 365>368 | Active() → otherwise | Now Now |
| Watchdog · 365>368>368 | Active() → otherwise → Now()-missing.boss\>=MISSING\_GRACE | Fail Fail "Coirnav disappeared/replaced without a confirmed kill." |
| Watchdog · 365>369>369 | Active() → phase==1 → Active()and waves\<3 and Now()\>=started+300 | SpawnWave SpawnWave 2 • SpawnWave SpawnWave 3 |
| Watchdog · 365 | Active() | [L372 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/powater/encounters/Coirnav.lua#L372) Coirnav, Povar, Tarew, Marr, Triumvirate, throughout, echoing, powers, voices, waters • [L373 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/powater/encounters/Coirnav.lua#L373) Ice, Coirnav's, Struggle, Spend, currents, dwindles, strength, towering, against • [L374 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/powater/encounters/Coirnav.lua#L374) Coirnav's, Finish, Soon, Triumvirate, gathering, resounds, trembles, beneath, depths • Now Now • RP RP warningText\[nextWarning\] • Log Log "WARNING", "Time warning at "..((warningAt\[nextWarning\]-started)/60).." minutes." • Save Save • Advance Advance |
| Watchdog · 365>382>384 | Active() → r.status==0 → otherwise | Now Now |
| Watchdog · 365>382>384>384 | Active() → r.status==0 → otherwise → Now()-missing\[slot\]\>=MISSING\_GRACE | Fail Fail "Actor slot "..slot.." type "..r.typ.." disappeared/replaced without a confirmed kill." |
| Watchdog · 365>386 | Active() → phase==3 and Now()\>=nextLing | LingWave LingWave |
| Watchdog · 387>389 | phase==4 or phase==5 → Now()\<cooldownUntil | Cleanup Cleanup true • BossPoint BossPoint |
| Watchdog · 387>389>391 | phase==4 or phase==5 → Now()\<cooldownUntil → p and(not cooldownArmed or not p:Enabled()) | ApplyCooldown ApplyCooldown |
| Watchdog · 387>392 | phase==4 or phase==5 → otherwise | ReconcileBoss ReconcileBoss |
| Watchdog · 387>392>396 | phase==4 or phase==5 → otherwise → returned | Ready Ready returned, true |
| Watchdog · 387>392>397 | phase==4 or phase==5 → otherwise → not released | ApplyCooldown ApplyCooldown • Now Now |
| Watchdog · 387>392>398 | phase==4 or phase==5 → otherwise → eq.get\_zone\_guild\_id()\>1 | Now Now |
| Watchdog · 387>392>398>400 | phase==4 or phase==5 → otherwise → eq.get\_zone\_guild\_id()\>1 → Now()-missing.retryBoss\>=MISSING\_GRACE | Now Now • ApplyCooldown ApplyCooldown • Notice Notice "retry-boss", "RESET", "Expired reuse had no native Coirnav; rearmed the existing spawnpoint." |
| Watchdog · 387>392>404 | phase==4 or phase==5 → otherwise → otherwise | Notice Notice "boss-wait", "WARN", "Cooldown expired; waiting for native boss spawn/quake policy." |
| Watchdog · 406 | n | GuardianPoint GuardianPoint |
| Watchdog · 406>408 | n → not g | Notice Notice "guardian-point", "ERROR", "Guardian spawnpoint missing; ready supervision will retry." |
| Watchdog · 409 | ownState and eq.get\_zone\_guild\_id()~=1 | Now Now |
| Watchdog · 409>413 | ownState and eq.get\_zone\_guild\_id()~=1 → Now()-missing.readyBoss\>=MISSING\_GRACE | BossPoint BossPoint |
| Watchdog · 409>413>415 | ownState and eq.get\_zone\_guild\_id()~=1 → Now()-missing.readyBoss\>=MISSING\_GRACE → p | Notice Notice "ready-boss", "RESET", "Coirnav missing while Ready; spawnpoint repopped." |
| Watchdog · 409>413>416 | ownState and eq.get\_zone\_guild\_id()~=1 → Now()-missing.readyBoss\>=MISSING\_GRACE → otherwise | Notice Notice "boss-point", "ERROR", "Coirnav spawnpoint missing; ready supervision will retry." |
| Legacy · - | — | Notice Notice "legacy-"..tostring(e.signal or e.timer), "WARN", "Ignored obsolete NPC-owned signal/timer; encounter supervisor owns progress and cleanup." |
| Legacy · 422 | e.timer | stop\_timer e.timer |
| callback 425 · 425 | not ok | Log Log "ERROR", "Lua callback failed: "..tostring(err) • ArmSupervisor ArmSupervisor |
| callback 426 · 425>427 | not ok → phase==4 or phase==5 | Fail Fail "Lua callback error." |
| callback 426 · 425>427>427 | not ok → phase==4 or phase==5 → Now()\>=cleanupAt | Cleanup Cleanup true • Save Save • ApplyCooldown ApplyCooldown |
| callback 425 · 425>428 | not ok → not recovered | Log Log "ERROR", "Recovery also failed: "..tostring(why) |
| event\_timer · 432 | e.timer=="watchdog" | stop\_timer e.timer • Initialize Initialize • Watchdog Watchdog |
| reg · - | — | register\_npc\_event "Coirnav" event t Safe(callback) • Safe Safe callback |
| event\_encounter\_load · - | — | reg reg Event.spawn, COIRNAV\_TYPE, BossSpawn • reg reg Event.death\_complete, COIRNAV\_TYPE, BossDeath • reg reg Event.signal, COIRNAV\_TYPE, Legacy • reg reg Event.timer, COIRNAV\_TYPE, Legacy |
| event\_encounter\_load · - | — | reg reg Event.death\_complete, GUARDIAN\_TYPE, GuardianDeath |
| event\_encounter\_load · - | — | reg reg Event.spawn, t, ActorSpawn |
| event\_encounter\_load · 437 | not LINGS\[t\] | reg reg Event.death\_complete, t, ActorDeath |
| event\_encounter\_load · - | — | reg reg Event.signal, MONSTROUS\_TYPE, Legacy |
| event\_encounter\_load · - | — | set\_timer "initialize", 1000, encounter • ArmSupervisor ArmSupervisor |
| file · - | — | Safe Safe timer |

## Q03639

**Essence of Water** · say, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/powater/Essence_of_Water.lua)

NPC candidates 216266

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 17 | e.timer == "depop" | depop |
| event\_say · 25 | flags \>= FLAG\_LIMIT | depop |
| event\_say · 27>29 | ProjectionEligibility.CanFlag(NPC, player) and e.message:findi("hail") → not player:HasItem(29163) and not player:HasItem(29165) | SummonCursorItem Sphere of Coalesced Water #29163 |
| event\_say · 27>34 | ProjectionEligibility.CanFlag(NPC, player) and e.message:findi("hail") → flags \>= FLAG\_LIMIT | depop |

## Q03642

**Fishlords** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/powater/encounters/Fishlords.lua)

NPC candidates 216020, 216019, 216284, 216283, 216268, 216270, 216269

**Inputs** · hail / dwellers

Source text matches [T03399](../../zones/powater/t-powater.md#t03399). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03644

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/powater/script_init.lua)

Source text matches [T03401](../../zones/powater/t-powater.md#t03401). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03643

**Traps** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/powater/encounters/Traps.lua)

Source text matches [T03400](../../zones/powater/t-powater.md#t03400). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

