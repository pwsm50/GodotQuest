# Plane of Earth · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Myrmidon of Stone](#q03120) · [A Rathe Councilman](#q03121) · [A Rock Studded Champion](#q03122) · [A Stonefist Clansman](#q03123) · [Avatar of Earth](#q03115) · [Essence of Earth](#q03124) · [player](#q03127) · [RatheCouncil](#q03126) · [script init](#q03128) · [The](#q03125) · [War Chieftan Awisano](#q03116) · [War Chieftan Birak](#q03117) · [War Chieftan Galronar](#q03118) · [Warlord Gintolaken](#q03119)

## Q03120

**A Myrmidon of Stone** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/A_Myrmidon_of_Stone.lua)

NPC candidates 222008

Source text matches [T02884](../../zones/poearthb/t-poearthb.md#t02884). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03121

**A Rathe Councilman** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/A_Rathe_Councilman.lua)

NPC candidates 222003, 222039

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| TeleportClient · - | — | MovePC 222, rollX, rollY, -255, math.random(0, 510) |
| event\_spawn · - | — | SetEntityVariable "rathe\_damage\_stage", "1" |
| event\_spawn · - | — | SetEntityVariable "rathe\_mez\_since", "" |
| event\_combat · 35 | e.joined | set\_timer "teleport", 60000 |
| event\_combat · 35>37 | e.joined → NPC.NPCTypeID == MEZABLE\_TYPE | set\_timer "check\_mez", 1000 |
| event\_combat · 35>39 | e.joined → otherwise | set\_timer "checkhp", 3000 |
| event\_combat · 42 | otherwise | stop\_timer "teleport" • stop\_timer "check\_mez" • stop\_timer "check\_unmez" • stop\_timer "ten\_min" • SetEntityVariable "rathe\_mez\_since", "" |
| event\_timer · 53>59>61 | e.timer == "checkhp" → not NPC:IsEngaged() → myState \> 1 and ratio \> THRESHOLDS\[1\] | SetEntityVariable "rathe\_damage\_stage", "1" • stop\_timer e.timer |
| event\_timer · 53>59>72 | e.timer == "checkhp" → not NPC:IsEngaged() → myState == 1 and ratio \> THRESHOLDS\[1\] | stop\_timer e.timer |
| event\_timer · 53>79 | e.timer == "checkhp" → ratio \< THRESHOLDS\[myState\] | [L109 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/A_Rathe_Councilman.lua#L109) Rathe, shudders, beneath, flecks, ground, stone · standing • SetEntityVariable "rathe\_damage\_stage", tostring(myState) |
| event\_timer · 113>132 | e.timer == "teleport" → c and c.valid | TeleportClient TeleportClient c |
| event\_timer · 136>142 | e.timer == "ten\_min" → otherwise | stop\_timer e.timer |
| event\_timer · 146>148 | e.timer == "check\_mez" → NPC:IsMezzed() | stop\_timer e.timer • SetEntityVariable "rathe\_mez\_since", tostring(since) • set\_timer "ten\_min", math.max(1, 600000 - math.max(0, os.time() - since) \* 1000) • set\_timer "check\_unmez", 1000 |
| event\_timer · 157>159 | e.timer == "check\_unmez" → not NPC:IsMezzed() | stop\_timer e.timer • stop\_timer "ten\_min" • SetEntityVariable "rathe\_mez\_since", "" • set\_timer "check\_mez", 1000 |

## Q03122

**A Rock Studded Champion** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/A_Rock_Studded_Champion.lua)

NPC candidates 222010

Source text matches [T02886](../../zones/poearthb/t-poearthb.md#t02886). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03123

**A Stonefist Clansman** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/A_Stonefist_Clansman.lua)

NPC candidates 222009

Source text matches [T02887](../../zones/poearthb/t-poearthb.md#t02887). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03115

**Avatar of Earth** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/%23Avatar_of_Earth.lua)

NPC candidates 222040

See the source for control flow or shared behavior.

## Q03124

**Essence of Earth** · say, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/Essence_of_Earth.lua)

NPC candidates 222041

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 26 | e.timer == "depop" | depop |
| event\_say · 34 | flags \>= FLAG\_LIMIT | depop |
| event\_say · 36>38 | ProjectionEligibility.CanFlag(NPC, player) and e.message:findi("hail") → not player:HasItem(29146) and not player:HasItem(29165) | SummonCursorItem Mound of Living Stone #29146 |
| event\_say · 36>43 | ProjectionEligibility.CanFlag(NPC, player) and e.message:findi("hail") → flags \>= FLAG\_LIMIT | depop |

## Q03127

**player** · dialogue, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/player.lua)

Source text matches [T02890](../../zones/poearthb/t-poearthb.md#t02890). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03126

**RatheCouncil** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/encounters/RatheCouncil.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| RP · - | — | [L24 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/encounters/RatheCouncil.lua#L24) variable |
| Log · 29 | client.valid and client.GM | [L29 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/encounters/RatheCouncil.lua#L29) variable |
| Notice · 32 | not notices\[key\]or Now()-notices\[key\]\>=30 | Now Now • Log Log kind, text |
| Save · - | — | set\_data stateKey, table.concat({phase,attempt,remaining,clockAt,paused and 1 or 0,cooldownUntil,avatarID,nextWarning,councilStarted,table.concat(rows,";")},"\|") • Now Now |
| ArmSupervisor · - | — | set\_timer "watchdog", WATCHDOG\_MS, encounter |
| Tag · - | — | SetEntityVariable "rathe\_attempt", tostring(attempt) • SetEntityVariable "rathe\_point", tostring(point) • SetEntityVariable "rathe\_entity", tostring(n.ID) |
| Cleanup · - | — | NPCIDs NPCIDs |
| Cleanup · 91 | Live(n)and(n.NPCTypeID==AVATAR or n.NPCTypeID==MEZABLE or n.NPCTypeID==UNMEZABLE) | Depop |
| CleanupAvatar · - | — | NPCIDs NPCIDs |
| CleanupAvatar · 94 | Live(n)and n.NPCTypeID==AVATAR | Depop |
| ApplyCooldown · - | — | Now Now |
| ApplyCooldown · - | — | Point Point id |
| ApplyCooldown · 99 | not p | Notice Notice "point-"..id, "ERROR", "Missing Council spawnpoint "..id.."; recovery will retry." |
| ApplyCooldown · 100 | not GuildOne() | SetTimer ms |
| ApplyCooldown · - | — | Notice Notice "cooldown-reset", "RESET", GuildOne()and"Council cleanup complete; native Guild 1 earthquake admission remains in control."or string.format("All Council spawnpoints enabled; recovery remaining %.1f minutes.",math.max(0,cooldownUntil-Now())/60) • GuildOne GuildOne • Now Now |
| callback 104 · 105 | not InInstance() | Notice Notice "outside", "WARN", "Ignored recovery outside a guild instance." |
| callback 104 · - | — | Now Now • Save Save true • Cleanup Cleanup • ApplyCooldown ApplyCooldown • ArmSupervisor ArmSupervisor |
| callback 104 · - | — | RP RP "The ground shifts as the Rathe Council speaks with one unwavering voice. \\"Your advance cannot be allowed to continue, Norrathians. We shall rise again and preserve the balance of these planes.\\" Stone gathers once more beneath the halls of Ragrax." |
| callback 104 · - | — | Log Log "FAIL", reason.."; recorded deaths cleared when a fresh Council returns. Retry remains fifteen minutes." |
| StartReady · - | — | Now Now • EmptyRecords EmptyRecords • Save Save true |
| StartReady · 113 | announce | Log Log "RETURN", "Native Council has begun returning; waiting for all twelve." |
| Adopt · 119 | r.entity~=n.IDor not Tagged(n,id,r.entity,false) | Tag Tag n, id • Save Save true |
| Adopt · 119>121 | r.entity~=n.IDor not Tagged(n,id,r.entity,false) → wasDead | RP RP "Stone knits together as a fallen Councilman rises anew. The Council speaks as one: \\"We stand together, Norrathians. We shall not yield because one has fallen.\\"" • Log Log "RETURN", "Councilman "..id.." returned; its old death no longer counts." |
| AllPresent · - | — | Point Point id |
| ReconcileCouncil · - | — | Point Point id |
| ReconcileCouncil · 138 | not p | Fail Fail "Council spawnpoint "..id.." disappeared" |
| ReconcileCouncil · 140>141 | Live(n) → TYPES\[id\]~=n.NPCTypeID | Fail Fail "Council spawnpoint "..id.." contains the wrong NPC type" |
| ReconcileCouncil · 140>142 | Live(n) → r.status==0 and r.entity~=0 and not Tagged(n,id,r.entity,false) | Fail Fail "Live Councilman "..id.." was replaced without a recorded death" |
| ReconcileCouncil · 140 | Live(n) | Adopt Adopt n |
| ReconcileCouncil · 144 | r.status==0 and r.entity~=0 | Now Now |
| ReconcileCouncil · 144>145 | r.status==0 and r.entity~=0 → Now()-missing\[id\]\>=MISSING\_GRACE | Fail Fail "Councilman "..id.." disappeared without a confirmed kill" |
| ReconcileCouncil · 146 | r.status==1 and not GuildOne()and Now()\>=r.deathAt+COUNCIL\_RESPAWN | Save Save true • SetTimer 1 • Log Log "EXPIRE", "Seven-minute kill credit expired for Councilman "..id.."; waiting for its return." |
| Clock · - | — | Now Now |
| ArmCombat · 160 | n.NPCTypeID==UNMEZABLE | set\_timer "checkhp", 3000, n |
| ArmCombat · 161 | n:IsEngaged() | set\_timer "teleport", 60000, n |
| ArmCombat · 161>163 | n:IsEngaged() → n.NPCTypeID==MEZABLE | set\_timer "check\_mez", 1000, n |
| HoldCouncil · - | — | Point Point id |
| SpawnAvatar · - | — | NPCIDs NPCIDs |
| SpawnAvatar · 173 | Live(n)and(n.NPCTypeID==MEZABLE or n.NPCTypeID==UNMEZABLE or n.NPCTypeID==AVATAR) | Fail Fail "Unexpected live Council/Avatar prevented the final transition" |
| SpawnAvatar · - | — | Now Now • Save Save true |
| SpawnAvatar · 175 | not HoldCouncil() | Fail Fail "Cannot hold every Council spawnpoint for the Avatar phase" |
| SpawnAvatar · 177 | not ok or not Live(n)or n.NPCTypeID~=AVATAR or not Tagged(n,0,n.ID,false) | Fail Fail "Avatar spawn failed or returned an untracked NPC" |
| SpawnAvatar · - | — | Save Save true • ArmSupervisor ArmSupervisor |
| SpawnAvatar · - | — | RP RP "The Rathe speak through the towering Avatar of Earth: \\"We remain as one while battle is joined. We shall tolerate thirty-five minutes of hesitation. No more.\\"" |
| SpawnAvatar · - | — | Log Log "PHASE", "All twelve current Council deaths confirmed; Avatar spawned. Its idle budget is 35 minutes, paused during combat and resumed without refilling after disengagement." |
| CouncilSpawn · - | — | ArmSupervisor ArmSupervisor |
| CouncilSpawn · 184 | not initialized | Initialize Initialize |
| CouncilSpawn · 185 | TYPES\[NPC.SpawnPointID\]~=NPC.NPCTypeID | Depop • Notice Notice "foreign-council", "WARN", "Suppressed Council NPC outside its native spawnpoint." |
| CouncilSpawn · 186 | GuildOne()and phase~=0 and not Tagged(NPC,NPC.SpawnPointID,NPC.ID,false) | CleanupAvatar CleanupAvatar • StartReady StartReady true • Log Log "QUAKE", "Native Guild 1 Council spawn admitted a new round." |
| CouncilSpawn · 190>191 | phase==3 or phase==4 → Now()\<cooldownUntil | Depop • ApplyCooldown ApplyCooldown • Notice Notice "early-council", "WARN", "Suppressed an early Council spawn without extending the deadline." |
| CouncilSpawn · 190 | phase==3 or phase==4 | StartReady StartReady true |
| CouncilSpawn · 193 | phase==2 | Depop • HoldCouncil HoldCouncil • Notice Notice "active-council", "WARN", "Suppressed Council respawn during the Avatar phase." |
| CouncilSpawn · 195>196 | r.entity~=0 and r.status==0 and not Tagged(NPC,id,r.entity,false) → otherwise | StartReady StartReady false • Fail Fail "Councilman "..id.." was replaced during an active round" |
| CouncilSpawn · - | — | Adopt Adopt NPC • ArmCombat ArmCombat NPC |
| CouncilCombat · - | — | ArmSupervisor ArmSupervisor |
| CouncilCombat · 201 | not initialized | Initialize Initialize |
| CouncilCombat · 203 | phase==0 and e.joined and AllKnown() | Now Now • Save Save true • RP RP "The stone beneath Ragrax trembles as the Rathe Council speaks as one: \\"We stand together against you, Norrathians. The balance must be restored.\\"" • Log Log "ENGAGE", "Council round engaged; no overall time limit. Confirmed deaths share one counter." |
| CouncilDeath · - | — | ArmSupervisor ArmSupervisor |
| CouncilDeath · 206 | not initialized | Initialize Initialize |
| CouncilDeath · 208 | phase~=0 and phase~=1 | Notice Notice "late-death", "WARN", "Ignored Council death outside the Council phase." |
| CouncilDeath · 209 | not r or r.status~=0 or not Tagged(NPC,id,r.entity,true)or NPC.NPCTypeID~=TYPES\[id\] | Notice Notice "stale-death", "WARN", "Ignored duplicate/stale/untracked Council death." |
| CouncilDeath · 210 | not AllKnown() | Fail Fail "Council killed before all twelve members were admitted" |
| CouncilDeath · 211 | phase==0 | Now Now • Log Log "ENGAGE", "Council round started by first confirmed death; no overall time limit." |
| CouncilDeath · - | — | Now Now • Save Save true |
| CouncilDeath · - | — | Point Point id |
| CouncilDeath · 213 | p and not GuildOne() | SetTimer COUNCIL\_RESPAWN\*1000 |
| CouncilDeath · - | — | ReconcileCouncil ReconcileCouncil |
| CouncilDeath · - | — | CountDeaths CountDeaths • Log Log "KILL", string.format("Councilman %d confirmed killed; %d/12 current deaths.",id,count) |
| CouncilDeath · 216 | count==1 | RP RP "One of the Rathe Council crumbles into lifeless stone. The remaining voices answer without hesitation: \\"We remain united. We shall rise again. You will not unravel the balance through the fall of one.\\"" |
| CouncilDeath · 217 | count==6 | RP RP "Half of the Rathe Council lies broken upon the earth. The remaining Councilmen speak with grave resolve: \\"We must stand together. We shall maintain the balance, whatever this defense demands.\\"" |
| CouncilDeath · 218 | count==12 | SpawnAvatar SpawnAvatar |
| AvatarSpawn · - | — | ArmSupervisor ArmSupervisor |
| AvatarSpawn · 221 | not InInstance() | Depop • Notice Notice "outside-avatar", "WARN", "Rejected Avatar spawn outside a guild instance." |
| AvatarSpawn · 222 | creatingAvatar and phase==2 and avatarID==0 | Tag Tag NPC, 0 • Save Save true |
| AvatarSpawn · 223 | not initialized | Initialize Initialize |
| AvatarSpawn · 224 | not Live(Avatar())or NPC.ID~=avatarID | Depop |
| AvatarSpawn · 224>224 | not Live(Avatar())or NPC.ID~=avatarID → otherwise | Fail Fail "Untracked or duplicate Avatar appeared" • Notice Notice "foreign-avatar", "WARN", "Suppressed Avatar during recorded cooldown." |
| AvatarCombat · - | — | ArmSupervisor ArmSupervisor |
| AvatarCombat · 227 | not initialized | Initialize Initialize |
| AvatarCombat · - | — | Clock Clock |
| AvatarCombat · 229 | remaining==0 | Fail Fail "Avatar's 35-minute idle budget expired" |
| AvatarCombat · - | — | SetAvatarCombat SetAvatarCombat e.joined • Save Save true |
| AvatarCombat · - | — | Log Log paused and"ENGAGE"or"DISENGAGE", string.format("Avatar idle clock %s; %.1f minutes remain.",paused and"paused"or"running",remaining/60) |
| AvatarCombat · 232 | paused | RP RP "The Avatar of Earth plants its feet upon the stone of Ragrax. The Rathe speak as one through its towering form: \\"We stand as one, Norrathians. We cannot permit your ambition to unravel what we are sworn to preserve. Your advance ends here.\\"" |
| AvatarDeath · - | — | ArmSupervisor ArmSupervisor |
| AvatarDeath · 235 | not initialized | Initialize Initialize |
| AvatarDeath · 236 | phase~=2 or not Tagged(NPC,0,avatarID,true) | Notice Notice "stale-avatar-death", "WARN", "Ignored untracked/duplicate Avatar death." |
| AvatarDeath · - | — | Clock Clock |
| AvatarDeath · 237 | remaining==0 | Fail Fail "Avatar idle budget expired before the confirmed death" |
| AvatarDeath · - | — | Now Now • Save Save true • Cleanup Cleanup • ApplyCooldown ApplyCooldown |
| AvatarDeath · - | — | RP RP "The Avatar of Earth's colossal form fractures and crashes to the ground, shaking Ragrax to its foundations. The voices of the Rathe Council fall silent. Their united power has been overcome, and the Essence of Earth rises from the shattered stone." |
| AvatarDeath · - | — | Log Log "SUCCESS", "Avatar confirmed killed; Council successful reuse and Avatar loot lockout remain 138 hours." |
| AvatarDeath · 242 | not ok or not Live(projection) | Log Log "ERROR", "Essence of Earth initialization failed; recorded success/cooldown retained." |
| callback 244 · 246 | not InInstance() | EmptyRecords EmptyRecords • Notice Notice "outside", "WARN", "Recovery and Avatar progression are disabled outside guild instances." |
| callback 244 · - | — | Load Load |
| callback 244 · 248 | GuildOne() | Point Point id |
| callback 244 · 248>250 | GuildOne() → Live(n)and TYPES\[id\]==n.NPCTypeIDand(not r or not Tagged(n,id,r.entity,false)) | CleanupAvatar CleanupAvatar • StartReady StartReady true • Log Log "QUAKE", "Native Guild 1 Council admitted before stale cooldown cleanup." |
| callback 244 · 256>257 | not loaded → fallback and(fallback.phase==3 or fallback.phase==4) | EmptyRecords EmptyRecords • Save Save true • Cleanup Cleanup • ApplyCooldown ApplyCooldown • Log Log "ERROR", why.."; retained terminal cooldown." |
| callback 244 · 256>258 | not loaded → why | EmptyRecords EmptyRecords • Fail Fail why.."; unsafe saved progress reset" |
| callback 244 · 256>259 | not loaded → otherwise | StartReady StartReady false • NPCIDs NPCIDs |
| callback 244 · 256>259>259 | not loaded → otherwise → Live(n)and n.NPCTypeID==AVATAR | Fail Fail "Untracked pre-recovery Avatar found" |
| callback 244 · 263 | loaded and GuildOne()and phase~=0 | Point Point id |
| callback 244 · 263>265 | loaded and GuildOne()and phase~=0 → Live(n)and TYPES\[id\]==n.NPCTypeIDand not Tagged(n,id,r.entity,false) | CleanupAvatar CleanupAvatar • StartReady StartReady true • Log Log "QUAKE", "Fresh native Guild 1 Council admitted after reload." |
| callback 244 · 271 | phase==0 or phase==1 | Point Point id |
| callback 244 · 271>273>274 | phase==0 or phase==1 → Live(n)and TYPES\[id\]==n.NPCTypeID → r.status==0 and r.entity~=0 and not Tagged(n,id,r.entity,false) | Fail Fail "Reload found replaced Councilman "..id |
| callback 244 · 271>273 | phase==0 or phase==1 → Live(n)and TYPES\[id\]==n.NPCTypeID | Adopt Adopt n • ArmCombat ArmCombat n |
| callback 244 · 271>276 | phase==0 or phase==1 → p and not GuildOne()and r.status~=0 | Now Now • SetTimer ms |
| callback 244 · 281>282 | phase==2 → otherwise | Fail Fail "Reload found missing/replaced Avatar" • Clock Clock • HoldCouncil HoldCouncil |
| callback 244 · 281>282>282 | phase==2 → otherwise → otherwise | Fail Fail "Avatar idle budget expired across reload" • SetAvatarCombat SetAvatarCombat Avatar():IsEngaged() • Avatar Avatar • Save Save true |
| callback 244 · 283 | phase==3 or phase==4 | Cleanup Cleanup • ApplyCooldown ApplyCooldown |
| callback 244 · - | — | ArmSupervisor ArmSupervisor • Log Log "LOAD", "Shared Council deaths, Avatar idle clock and cooldowns persist; encounter supervision is independent of NPC timers." |
| callback 286 · 287 | not InInstance() | Initialize Initialize |
| callback 286 · 288 | phase==0 or phase==1 | ReconcileCouncil ReconcileCouncil |
| callback 286 · 288>290 | phase==0 or phase==1 → phase==0 and AllPresent()and not readyAnnounced | RP RP "The Rathe Council stands once more within Ragrax. Their voices rise as one: \\"We stand united again. We shall not abandon what we are sworn to preserve. The balance of these planes shall be preserved.\\"" • Log Log "READY", "All twelve native Council members are present; a fresh round can begin." |
| callback 286 · 291>292 | phase==2 → remaining==0 | Fail Fail "Avatar's 35-minute idle budget expired" |
| callback 286 · 291>293 | phase==2 → not n | Now Now |
| callback 286 · 291>293>293 | phase==2 → not n → Now()-missing.avatar\>=MISSING\_GRACE | Fail Fail "Avatar disappeared/replaced without a confirmed kill" |
| callback 286 · 291>294 | phase==2 → otherwise | SetAvatarCombat SetAvatarCombat n:IsEngaged() |
| callback 286 · 291 | phase==2 | [L296 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/encounters/RatheCouncil.lua#L296) Ragrax, Rathe, Council, Avatar, Earth, Norrathians, comprehend, preserve, trembles, advance, balance · request, directions • [L297 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/encounters/RatheCouncil.lua#L297) Ragrax, Rathe, Council, Avatar, Earth, Norrathians, Face, stronghold, ambition, dwindles, trembles, exposed · standing • [L298 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/encounters/RatheCouncil.lua#L298) Ragrax, Rathe, Council, Avatar, Earth, Norrathians, together, trembles, chance, speaks, final • Clock Clock • Avatar Avatar • RP RP texts\[nextWarning\] • Log Log "WARNING", "Avatar idle time elapsed "..thresholds\[nextWarning\]/60 .." minutes." • Save Save true • Point Point id • Save Save false |
| callback 286 · 291>301 | phase==2 → Live(c) | Fail Fail "Council spawnpoint disappeared during Avatar phase" • Depop • HoldCouncil HoldCouncil • Notice Notice "active-return", "WARN", "Suppressed Council return during Avatar without changing its clock." |
| callback 286 · 303 | phase==3 or phase==4 | Point Point id |
| callback 286 · 303>306 | phase==3 or phase==4 → needsRepair | Cleanup Cleanup • ApplyCooldown ApplyCooldown |
| callback 286 · 303>307 | phase==3 or phase==4 → Now()\>=cooldownUntil | Notice Notice "waiting", "WARN", GuildOne()and"Cooldown elapsed; awaiting native Guild 1 earthquake admission."or"Cooldown elapsed; awaiting native Council spawns. Spawn conditions may still block them." • GuildOne GuildOne |
| LegacySignal · - | — | Notice Notice "legacy", "WARN", "Ignored legacy Council kill signal; only confirmed current-generation deaths count." |
| callback 312 · 312 | not ok | Log Log "ERROR", "Lua callback failed: "..tostring(err) |
| callback 313 · 312>314 | not ok → otherwise | Cleanup Cleanup • Save Save true • ApplyCooldown ApplyCooldown • Fail Fail "Lua callback error" |
| callback 313 · 312 | not ok | ArmSupervisor ArmSupervisor |
| callback 312 · 312>315 | not ok → not restored | Log Log "ERROR", "Recovery also failed: "..tostring(why) |
| event\_timer · 319 | e.timer=="watchdog" | stop\_timer e.timer • Initialize Initialize • Watchdog Watchdog |
| reg · - | — | register\_npc\_event "RatheCouncil" event typ Safe(callback) • Safe Safe callback |
| event\_encounter\_load · - | — | reg reg Event.spawn, typ, CouncilSpawn • reg reg Event.combat, typ, CouncilCombat • reg reg Event.death\_complete, typ, CouncilDeath • reg reg Event.signal, typ, LegacySignal |
| event\_encounter\_load · - | — | reg reg Event.spawn, AVATAR, AvatarSpawn • reg reg Event.combat, AVATAR, AvatarCombat • reg reg Event.death\_complete, AVATAR, AvatarDeath |
| event\_encounter\_load · - | — | set\_timer "initialize", 1000, encounter • ArmSupervisor ArmSupervisor |
| file · - | — | Safe Safe timer |

## Q03128

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "RatheCouncil" |

## Q03125

**The** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/The.lua)

NPC candidates 222034

Source text matches [T02889](../../zones/poearthb/t-poearthb.md#t02889). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03116

**War Chieftan Awisano** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/%23War_Chieftan_Awisano.lua)

NPC candidates 222037

Source text matches [T02880](../../zones/poearthb/t-poearthb.md#t02880). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03117

**War Chieftan Birak** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/%23War_Chieftan_Birak.lua)

NPC candidates 222035

Source text matches [T02881](../../zones/poearthb/t-poearthb.md#t02881). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03118

**War Chieftan Galronar** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/%23War_Chieftan_Galronar.lua)

NPC candidates 222036

Source text matches [T02882](../../zones/poearthb/t-poearthb.md#t02882). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03119

**Warlord Gintolaken** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/poearthb/%23Warlord_Gintolaken.lua)

NPC candidates 222038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check", 1000 |
| event\_combat · 8 | e.joined | set\_timer "drophate", math.random(45000, 60000) |
| event\_combat · 10 | otherwise | stop\_timer "drophate" |
| event\_combat · 10>18 | otherwise → ratio \< 50 or math.random(100) \> ratio | SetHP NPC.HP + math.floor(NPC.MaxHP \* 0.3) |
| event\_timer · 26 | e.timer == "drophate" | set\_timer "drophate", math.random(45000, 60000) |
| event\_timer · 26>29 | e.timer == "drophate" → NPC.X \< -137 | CastSpell 3230, NPC.ID |
| event\_timer · 46 | e.timer == "check" | stop\_timer e.timer |
| event\_timer · 46>52 | e.timer == "check" → elist:IsMobSpawnedByNpcTypeID(id) | depop\_with\_timer |
| event\_death\_complete · - | — | Depop true |
| event\_death\_complete · - | — | SetTimer 302400000 |

