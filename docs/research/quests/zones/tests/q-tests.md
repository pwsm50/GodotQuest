# tests · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[air ring recovery test](#q05430) · [air spawn audit](#q05442) · [air travel trash test](#q05431) · [arbitor persistence test](#q05432) · [baraguj entry respawn test](#q05433) · [bertox recovery test](#q05434) · [coirnav recovery test](#q05435) · [dust boss add recovery test](#q05436) · [earth controller recovery test](#q05437) · [earth ring failure message test](#q05438) · [earth ring guard test](#q05439) · [earth ring late cleanup test](#q05440) · [fennin recovery test](#q05441) · [flagger test fixture](#q05443) · [flagging travel test](#q05444) · [grimror alternate access test](#q05445) · [karana claims test](#q05446) · [library mounted teleport test](#q05447) · [maze routing test](#q05448) · [mud ring recovery test](#q05449) · [pok library teleports test](#q05450) · [pok spell turnins](#q05451) · [pop internal access test](#q05452) · [pop level access test](#q05453) · [pop raid willing test](#q05454) · [potime phase1 resume test](#q05455) · [projection eligibility test](#q05456) · [quintessence progression test](#q05457) · [rahlgon event spawn test](#q05458) · [rallos copy leash test](#q05459) · [rallos recovery test](#q05460) · [rathe recovery test](#q05461) · [solro chamber raid willing test](#q05462) · [torment horror corpse washout test](#q05463)

## Q05430

**air ring recovery test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/air_ring_recovery_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| world · - | — | read read root.."/poair/encounters/"..name..".lua" |
| w:dispatch · 26 | cb | cb cb e |
| n:MoveTo · - | — | check check x~=nil and y~=nil and z~=nil, "movement coordinates are defined" |
| n:GetHateList · - | — | iterator iterator {} |
| elist:GetNPCList · - | — | iterator iterator w.npcs |
| callback 146 · - | — | check check owner==name, "callbacks belong to the correct encounter" |
| callback 153 · - | — | check check module=="air\_ring\_recovery" or module=="air\_trash\_retention" or module=="air\_trash\_spawns", "only Air dependencies loaded" |
| callback 153 · - | — | setfenv setfenv assert(loadfile(root.."/lua\_modules/"..module..".lua")), env • loadfile loadfile root.."/lua\_modules/"..module..".lua" |
| w:load · - | — | setfenv setfenv assert(loadfile(root.."/poair/encounters/"..name..".lua")), env • loadfile loadfile root.."/poair/encounters/"..name..".lua" |
| to\_boss · - | — | check check w:phase()=="boss", w.name.." reaches its boss after confirmed wave deaths" |
| file · - | — | world world name |
| file · - | — | check check tonumber(w:state()\[4\])==deadline, name.." partial clearing deadline survives quest reload" |
| file · - | — | check check w:state()\[13\]~="", name.." native kill credit survives quest reload" |
| file · - | — | check check w:phase()==w.c.first, name.." starts the correct first wave" |
| file · - | — | check check finish-w.now==237600, "66-hour window unchanged" |
| file · - | — | check check w:phase()==w.c.first and tonumber(w:state()\[4\])==finish, name.." living wave and original deadline survive quest reload" |
| file · - | — | to\_boss to\_boss w |
| file · - | — | check check w:phase()=="avatar" and w.consumes==0, name.." failed Avatar spawn retains the marker" |
| file · - | — | check check w:find(w.c.marker).valid, name.." marker remains alive while spawn fails" |
| file · - | — | check check w.consumes==0, name.." duplicate boss death does not consume marker" |
| file · - | — | check check w:phase()=="avatar" and w.consumes==0, name.." failed handoff survives unload" |
| file · - | — | check check avatar~=nil and w.consumes==1, name.." recovered Avatar consumes marker exactly once" |
| file · - | — | check check w.spawned\[w.c.avatar\]==spawned and w.consumes==1, name.." reload keeps a living Avatar without duplicating it" |
| file · - | — | check check tonumber(w:state()\[7\])==remaining, name.." Avatar combat pauses its idle budget" |
| file · - | — | check check tonumber(w:state()\[7\])==remaining, name.." quest reload preserves an engaged Avatar's pause" |
| file · - | — | check check tonumber(w:state()\[7\])==remaining-60, name.." idle budget resumes after combat" |
| file · - | — | check check tonumber(w:state()\[7\])==remaining-120, name.." unloaded time counts against idle budget" |
| file · - | — | check check w.consumes==1, name.." restoring an earned Avatar does not restart marker cooldown" |
| file · - | — | check check w:phase()=="cooldown", name.." confirmed Avatar death finishes the ring" |
| file · - | — | check check not w:role("avatar"), name.." killed Avatar is never restored" |
| file · - | — | check check tonumber(w:state()\[4\])==finish, name.." completion keeps original island deadline" |
| file · - | — | check check w:phase()=="island", name.." original deadline permits next island cycle" |
| file · - | — | check check tonumber(w:state()\[4\])==finish+3600, name.." new clearing window starts at one hour" |
| file · - | — | check check w.points\[id\].npc.valid and w.points\[id\].npc.hp\>0, name.." island repopped" |
| file · - | — | world world name |
| file · - | — | check check w:phase()==w.c.first, name.." missing enemy does not advance the wave" |
| file · - | — | check check w:role(role)~=nil, name.." missing enemy retries" |
| file · - | — | check check not w:role(role), name.." confirmed wave death stays dead across quest reload" |
| file · - | — | world world "Dust" |
| file · - | — | check check tonumber(w:state()\[6\])==end\_at, "Dust one-hour timer is not restarted by quest reload" |
| file · - | — | check check w:phase()=="failed" and not w:role("arch1"), "Dust expired attempt cleans up" |
| file · - | — | check check not w.points\[id\].enabled, "Dust disables erratic spawnpoints on expiry" |
| file · - | — | check check tonumber(w:state()\[4\])==end\_at+900, "Dust failure retries after 15 minutes" |
| file · - | — | check check w:phase()=="failed", "unloading preserves the failed Dust cooldown" |
| file · - | — | world world "Smoke" • check check n and n.abilities\[24\]~=0, "early champion remains locked" |
| file · - | — | check check w:state()\[13\]==before, "duplicate native death does not add a kill" |
| file · - | — | check check w:role("champ5")~=nil, "partial Smoke champion survives quest reload" |
| file · - | — | check check w:phase()=="island", "unrelated elemental does not count" |
| file · - | — | check check w:role("champ"..i).abilities\[24\]==0, "all champions unlock after island completion" |
| file · - | — | world world "Smoke" |
| file · - | — | check check not p.npc.valid, "protected native is suppressed on spawn" |
| file · - | — | check check w:phase()=="champions", "saved native deaths allow normal completion" |
| file · - | — | world world name, 1 |
| file · - | — | check check w.reads==0 and w.writes==0, "Guild 1 has no recovery bucket access" |
| file · - | — | check check w.reads==0 and w.writes==0, "closed Guild 1 quake window remains blocked" |
| file · - | — | world world name • world world name, 73 |
| file · - | — | check check other:phase()=="island", "saved progress is isolated to its guild" |
| file · - | — | world world name |
| file · - | — | check check w:phase()==w.c.first and w:state()\[2\]~=old\_cycle, name.." unload restarts waves with cleared trash" |
| file · - | — | check check w:state()\[13\]~="" and w:state()\[14\]=="", name.." fresh attempt retains native deaths only" |
| file · - | — | check check tonumber(w:state()\[4\])==w.now+237600, name.." restarted waves retain the existing event cycle" |
| file · - | — | check check w:find(w.c.marker).valid and w.consumes==0, name.." reset does not consume availability" |
| file · - | — | check check not w.points\[id\].NPC.valid, name.." cleared native remains absent after unload" |
| file · - | — | to\_boss to\_boss w |
| file · - | — | check check w:role("avatar")~=nil, name.." reset ring can complete normally" |
| file · - | — | world world name |
| file · - | — | check check w:phase()==w.c.first, name.." controller replacement restarts waves without cleared trash" |
| file · - | — | to\_boss to\_boss w |
| file · - | — | check check w:phase()=="cooldown" and not avatar.valid, name.." idle expiry depops Avatar without restoring it" |
| file · - | — | check check not w:role("avatar"), name.." expired Avatar stays expired after unload" |
| file · - | — | world world name |
| file · - | — | check check w:phase()~="failed", name.." not failed before deadline" |
| file · - | — | check check w:phase()=="failed", name.." attempt times out" |
| file · - | — | check check tonumber(w:state()\[4\])==started+limit+900, name.." retry is 15 minutes after timeout" |
| file · - | — | check check w.consumes==0, name.." failed attempt does not consume Avatar marker" |
| file · - | — | check check not w:role("boss") and not w:role(w.c.first), name.." failed encounter cleaned up" |
| file · - | — | check check w:phase()=="failed" and tonumber(w:state()\[4\])==started+limit+900, name.." reload preserves failure deadline" |
| file · - | — | check check w:phase()=="failed", name.." zone unload does not bypass cooldown" |
| file · - | — | check check w:phase()=="failed", name.." no early retry" |
| file · - | — | check check w:phase()==w.c.first, name.." retry available without another trash clear at exact boundary" |
| file · - | — | to\_boss to\_boss w |
| file · - | — | check check w:phase()=="cooldown", name.." retry can succeed" |
| file · - | — | check check tonumber(w:state()\[4\])==w.now+237600, name.." successful retry retains 66h" |
| file · - | — | check check w:phase()=="cooldown", name.." success survives reload" |
| file · - | — | world world name |
| file · - | — | check check late:phase()==late.c.first, name.." late callback does not extend retry" |
| file · - | — | world world name • to\_boss to\_boss stale |
| file · - | — | check check stale:phase()=="failed" and stale.consumes==0, name.." late boss kill cannot bypass timeout" |
| file · - | — | world world name • to\_boss to\_boss earned |
| file · - | — | check check earned:phase()=="avatar", name.." attempt timer does not depop earned Avatar" |
| file · - | — | check check tonumber(earned:state()\[4\])==finish, name.." earned Avatar success deadline unchanged" |
| file · - | — | world world name, guild |
| file · - | — | check check public.env.CheckIsland(), name.." public island cleared" |
| file · - | — | check check public.timers\[repop..":0"\]==(guild==1 and 237600000 or 900000), name.." public failure/Guild 1 timer" |
| file · - | — | world world name, 0 |
| file · - | — | check check long, name.." public success keeps 66h" |
| file · - | — | world world "Dust", 0 |
| file · - | — | check check publicDust.timers\["spider\_repop:0"\]==900000, "public Dust wave failure retries after 15m" |
| file · - | — | check check not publicDust:find(215400).valid and not publicDust:find(215375).valid, "public Dust failure removes waves and unfinished boss" |
| file · - | — | check check publicDust:find(215375).valid, "public Dust retry restores unearned boss" |
| file · - | — | check check publicDust.points\[id\].NPC.valid, "public Dust retry restores island" |
| file · - | — | world world "Dust" |
| file · - | — | check check tonumber(old:state()\[4\])==old.now+800, "old failed save capped at failure plus 15m" |
| file · - | — | check check tonumber(old:state()\[4\])==old.now+700, "old failed migration is idempotent" |
| file · - | — | world world name |
| file · - | — | check check tonumber(w:state()\[4\])\>=w.now+3600, name.." initial clear has one hour" |
| file · - | — | check check tonumber(w:state()\[4\])==first+3600+2700, name.." first kill adds 45m to one-hour base" |
| file · - | — | check check deadline==first+3600+2\*2700, name.." second kill adds time instead of refreshing from now" |
| file · - | — | check check w.buckets\[w.key.."-trash"\]==saved, name.." duplicate death cannot extend clear" |
| file · - | — | check check w.buckets\[w.key.."-trash"\]==saved, name.." unrelated native cannot extend clear" |
| file · - | — | check check tonumber(w:state()\[4\])==deadline, name.." partial clear retains exact deadline after unload" |
| file · - | — | check check not point.npc.valid, name.." native Spawn2 repop remains suppressed" |
| file · - | — | check check w.points\[w.island\[3\]\].NPC.valid, name.." unearned trash remains alive" |
| file · - | — | check check w.buckets\[w.key.."-trash"\]==saved, name.." reload never grants extra time" |
| file · - | — | check check w:state()\[13\]~="", name.." saved deaths remain until expiry" |
| file · - | — | check check w:phase()=="island" and w:state()\[13\]=="", name.." exact expiry starts a fresh clear" |
| file · - | — | check check w.points\[id\].NPC.valid, name.." expired clear repops native trash" |
| file · - | — | check check tonumber(w:state()\[4\])==w.now+6300, name.." next clear gets its own first-kill anchor" |
| file · - | — | world world name |
| file · - | — | check check deadline==first+64800, name.." many distinct kills cap at exactly 18 hours" |
| file · - | — | check check tonumber(w:state()\[4\])==deadline, name.." capped clear survives fresh zone" |
| file · - | — | check check w:phase()=="island", name.." cap does not auto-complete uncleared island" |
| file · - | — | check check w:state()\[13\]=="", name.." cap expires even with one mob left" |
| file · - | — | world world name |
| file · - | — | check check tonumber(w:state()\[4\])\<=w.now+1080, "restored partial clear uses original 18 minutes" |
| file · - | — | check check tonumber(w:state()\[4\])==w.now+1080, "normal native death refreshes 18-minute clear window" |
| file · - | — | check check t.deadline==0, "normal ring does not save extended hold" |
| file · - | — | to\_boss to\_boss w |
| file · - | — | check check w:phase()==phase and w:state()\[4\]==deadline, "restore leaves active boss and success deadline intact" |
| file · - | — | check check boss and boss.valid, "restoration leaves existing boss alive" |
| file · - | — | check check w:role("boss")==boss, "slowing does not duplicate boss" |
| file · - | — | world world name |
| file · - | — | check check t.deadline\>w.now+1080, "slowed ring has extended clear" |
| file · - | — | check check tonumber(w:state()\[4\])\<=w.now+1080 and w:state()\[13\]=="", "restore discards partial extended trash credit" |
| file · - | — | check check w.points\[w.island\[1\]\].normal\_timer==1080000, "native ring trash receives normal countdown" |
| file · - | — | check check w.timer\_updates==writes, "ring quest reload cannot refresh countdown" |
| file · - | — | check check w.env.require("air\_trash\_retention").new(name:lower()).deadline==0, "slowing does not resurrect ring clear" |

## Q05442

**air spawn audit** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/fixtures/air_spawn_audit.lua)

See the source for control flow or shared behavior.

## Q05431

**air travel trash test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/air_travel_trash_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | loadfile loadfile root.."/tests/fixtures/air\_spawn\_audit.lua" |
| file · - | — | loadfile loadfile root.."/lua\_modules/air\_trash\_spawns.lua" |
| w:dispatch · 23 | cb | cb cb e |
| callback 76 · - | — | setfenv setfenv assert(loadfile(root.."/lua\_modules/"..name..".lua")), e • loadfile loadfile root.."/lua\_modules/"..name..".lua" |
| w:load · - | — | env env • setfenv setfenv assert(loadfile(root.."/poair/"..name..".lua")), e • loadfile loadfile root.."/poair/"..name..".lua" |
| w:load · - | — | env env • setfenv setfenv assert(loadfile(root.."/poair/encounters/TravelTrash.lua")), e • loadfile loadfile root.."/poair/encounters/TravelTrash.lua" |
| file · - | — | check check fixture\[id\]~=nil, "allowlisted point exists" • check check not covered\[id\], "one timer group per point" |
| file · - | — | check check covered\[id\]==group, "extra point shares its declared group" |
| file · - | — | check check extra\_count==219, "all 204 travel points plus 15 Castellans are covered" |
| file · - | — | read read "poair/encounters/Xegony.lua" |
| file · - | — | check check not covered\[tonumber(id)\], "Xegony defender/add point excluded" |
| file · 102 | npc==215056 or npc==215375 or npc==215024 or npc==215003 or npc==215034 or npc==215011 or npc==215054 or npc==215402 | check check not covered\[id\], "boss or scripted erratic point excluded" |
| file · - | — | world world |
| file · - | — | check check t:Held(id), "qualifying travel death retained" |
| file · - | — | check check not w.points\[id\].npc.valid, "natural respawn suppressed" |
| file · - | — | check check t.deadline\<=first+64800, "all groups respect 18-hour cap" |
| file · - | — | check check not w.points\[id\].NPC.valid, "all cleared travel stays absent after full zone load" |
| file · - | — | check check w:find(215056).valid and w:find(215375).valid, "Xegony and Sigismond remain present" |
| file · - | — | check check w.consumes==0, "travel clear never consumes a boss loot marker" |
| file · - | — | world world |
| file · - | — | check check t.deadline==first+6300, "first kill earns 1h45m" |
| file · - | — | check check dead.valid, "corpse is not depopped" |
| file · - | — | check check t.deadline==first+9000, "second kill adds 45m, not now plus 45m" |
| file · - | — | check check w:tracker("lower\_west").deadline==deadline, "duplicate death grants no time" |
| file · - | — | check check w:tracker("upper\_west").deadline==0, "other island not extended" |
| file · - | — | check check not w.points\[ids\[1\]\].NPC.valid, "protected to exact boundary" |
| file · - | — | check check w.points\[ids\[1\]\].NPC.valid, "expired suppressed point respawns" |
| file · - | — | check check w.points\[ids\[1\]\].npc==n, "expiry repop occurs once" |
| file · - | — | check check w:tracker("lower\_west").deadline==w.now+6300, "new clear starts after expiry" |
| file · - | — | world world 73 • check check other:tracker("lower\_west").deadline==0, "guilds isolated" |
| file · - | — | world world |
| file · - | — | check check w.points\[ids\[1\]\].NPC.valid, "new kill releases old expired suppression before replacing saved deaths" |
| file · - | — | check check w:tracker("lower\_west").deadline==w.now+6300, "late kill begins a fresh capped clear" |
| file · - | — | world world |
| file · - | — | check check t.deadline==first+9000, "ring and nearby travel share additive deadline" |
| file · - | — | world world |
| file · - | — | check check w:find(215383).valid, "fifth Castellan earns first constable" |
| file · - | — | check check w.points\[ids\[1\]\].npc.hp==0, "old 18m timer cannot repop retained Castellan" |
| file · - | — | check check not w:find(215383).valid, "defeated constable never recreated on reload" |
| file · - | — | check check w:find(215384).valid, "partial clear resumes at second constable" |
| file · - | — | check check w:find(215384).valid, "earned undefeated constable restored" |
| file · - | — | check check w:find(215385).valid, "fifteenth Castellan earns third constable" |
| file · - | — | check check w:find(215411).valid, "three constables earn Chamberlain" |
| file · - | — | check check w.consumes==0, "trash and constables leave armor marker unchanged" |
| file · - | — | check check w:find(215411).valid, "undefeated final NPC survives unload" |
| file · - | — | check check w.consumes==1, "only actual boss death consumes original marker" |
| file · - | — | check check not w:find(215411).valid, "defeated Chamberlain never restored" |
| file · - | — | world world guild |
| file · - | — | check check w.reads==0 and w.writes==before, "public/Guild 1 perform no trash persistence writes" |
| file · - | — | check check w.points\[id\].npc.valid, "public/Guild 1 trash unaffected" |
| file · - | — | world world |
| file · - | — | check check not t.active and not t:Held(id) and t.deadline==0, "restored travel has no extended hold" |
| file · - | — | check check w.points\[id\].npc.valid, "restored travel uses native respawn" |
| file · - | — | check check (w.timer\_updates or 0)==0, "normal kills do not rewrite native timers" |
| file · - | — | world world |
| file · - | — | check check updates==2, "only previously held dead spawns get normal countdowns" |
| file · - | — | check check w.points\[ids\[1\]\].normal\_timer==1080000, "normal interval begins at restoration" |
| file · - | — | check check corpse.valid and corpse.hp==0, "restoration preserves corpses" |
| file · - | — | check check not w:tracker("lower\_west"):Held(ids\[1\]), "restoration removes saved hold" |
| file · - | — | check check w.timer\_updates==updates, "pulse/reload do not restart restored timers" |
| file · - | — | check check w:tracker("lower\_west").deadline==0, "slowing again cannot revive old clear" |
| file · - | — | check check w:tracker("lower\_west").deadline==w.now+6300, "new slowed death starts a fresh clear" |
| file · - | — | check check w:tracker("lower\_west").deadline==0, "offline restore/slow invalidates old saved clear" |
| file · - | — | check check w.points\[ids\[3\]\].normal\_timer==960000, "offline time is deducted from normal countdown" |
| file · - | — | check check w:find(215056).valid and w:find(215375).valid, "mode changes leave bosses present" |
| file · - | — | check check w.consumes==0, "mode changes never consume loot markers" |
| file · - | — | world world |
| file · - | — | check check (w.timer\_updates or 0)==0, "missing spawn cleanup remains pending" |
| file · - | — | check check w.points\[id\].normal\_timer==1020000, "pending cleanup retains its original restoration timestamp" |
| file · - | — | check check w.timer\_updates==writes, "legacy hold cleared once" |
| file · - | — | check check w:tracker("upper\_west").active, "admin-disabled controls match forced slowed server mode" |
| file · - | — | world world |
| file · - | — | setfenv setfenv assert(loadfile(root.."/potranquility/Timekeeper\_of\_Druzzil\_Ro.lua")), e • loadfile loadfile root.."/potranquility/Timekeeper\_of\_Druzzil\_Ro.lua" |
| file · - | — | check check not w.buckets\[revision\], "rejected restore leaves Air state intact" |
| file · - | — | check check w.buckets\[revision\]=="1\|"..w.now, "successful restore records revision" |
| file · - | — | check check w.buckets\[revision\]=="2\|"..w.now, "same-second changes have distinct revisions" |
| file · - | — | world world |
| file · - | — | check check constable.valid, "constable baseline before mode switch" |
| file · - | — | check check w.timers.castellan\_repop==1080000, "Castellan extended timer replaced with normal 18 minutes" |
| file · - | — | check check w:find(215383)==constable and constable.valid, "restoring does not replace or remove earned constable" |
| file · - | — | check check w.timer\_updates==writes, "mode polling does not restart countdown" |
| file · - | — | check check w.consumes==0, "Castellan restore does not touch armor loot marker" |

## Q05432

**arbitor persistence test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/arbitor_persistence_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 34 · - | — | check check id == 218375 and grid == 0 and unused == 0 and x == 1530 and y == -2739 and z == 28 and heading == 192, "original Arbitor and spawn location preserved" |
| w:load · - | — | setfenv setfenv assert(loadstring(source, "arbitor\_guy.lua")), env • loadstring loadstring source, "arbitor\_guy.lua" |
| controller:retry · - | — | check check timers.arbitor\_spawn\_retry == 30000, "retry is armed for 30 seconds" |
| finish · - | — | signal ring |
| file · 74 | a ~= b and a ~= c and a ~= d and b ~= c and b ~= d and c ~= d | world world |
| file · 74 | a ~= b and a ~= c and a ~= d and b ~= c and b ~= d and c ~= d | signal ring |
| file · 74 | a ~= b and a ~= c and a ~= d and b ~= c and b ~= d and c ~= d | check check w.spawns == 1 and w.depops == 1, "all ring orders survive unloads" |
| file · 74 | a ~= b and a ~= c and a ~= d and b ~= c and b ~= d and c ~= d | check check w.buckets\[key(72)\] == nil, "successful spawn consumes saved progress" • key key 72 |
| file · 74 | a ~= b and a ~= c and a ~= d and b ~= c and b ~= d and c ~= d | check check w.attempts == 1, "fresh controller cannot reuse consumed progress" |
| file · - | — | world world |
| file · - | — | signal 1 |
| file · - | — | finish finish w:load(72), {2, 3, 4} |
| file · - | — | check check w.spawns == 1, tostring(hours).."-hour visit gap survives unload without redoing rings" |
| file · - | — | world world |
| file · - | — | signal 1 |
| file · - | — | finish finish w:load(73), {2, 3, 4} |
| file · - | — | check check w.spawns == 0, "guilds cannot combine ring credit" |
| file · - | — | finish finish w:load(72), {2, 3, 4} |
| file · - | — | check check w.spawns == 1 and w.buckets\[key(73)\] ~= nil, "one guild's success preserves another's credit" • key key 73 |
| file · - | — | signal 1 |
| file · - | — | check check w.spawns == 2, "each guild can complete independently" |
| file · - | — | world world |
| file · - | — | signal 1 |
| file · - | — | finish finish w:load(72), {2, 3, 4} |
| file · - | — | check check w.spawns == 1, "exact 48-hour boundary remains eligible" |
| file · - | — | world world |
| file · - | — | signal 1 |
| file · - | — | finish finish w:load(72), {2, 3, 4} |
| file · - | — | check check w.spawns == 0, "expired bucket cannot supply old credit" |
| file · - | — | signal 1 |
| file · - | — | check check w.spawns == 1, "fresh completion replaces expired credit" |
| file · - | — | world world |
| file · - | — | signal 1 |
| file · - | — | signal 2 |
| file · - | — | check check w.buckets\[key(72)\].value == "1000000\|1169200\|0\|0", "later kill preserves earlier timestamp" • key key 72 |
| file · - | — | finish finish w:load(72), {3, 4} |
| file · - | — | check check w.spawns == 0, "refreshing bucket expiry does not extend earlier ring credit" |
| file · - | — | world world |
| file · - | — | key key 72 |
| file · - | — | finish finish w:load(72), {2, 3, 4} |
| file · - | — | check check w.spawns == 0, "malformed saved progress cannot unlock Arbitor" |
| file · - | — | world world |
| file · - | — | key key 72 |
| file · - | — | check check w.spawns == 0, "future or expired saved timestamp cannot unlock Arbitor" |
| file · - | — | world world |
| file · - | — | signal signal |
| file · - | — | check check w.reads == 0 and w.writes == 0 and w.spawns == 0, "invalid signals do not load or alter progress" |
| file · - | — | signal 1 |
| file · - | — | check check w.reads == 1 and w.writes == 1, "first signal lazily loads after a quest reload" |
| file · - | — | finish finish w:load(72, true), {2, 3, 4} |
| file · - | — | check check w.spawns == 1, "quest reload without spawn event restores progress" |
| file · - | — | world world |
| file · - | — | finish finish controller |
| file · - | — | check check w.depops == 0 and w.buckets\[key(72)\] ~= nil and controller:hasRetry(), "failed spawn retains all progress and controller" • key key 72 |
| file · - | — | check check #w.logs == logCount, "repeated spawn failures do not flood logs" |
| file · - | — | check check w.spawns == 1 and w.depops == 1 and not controller:hasRetry(), "retry succeeds without another ring kill" |
| file · - | — | finish finish controller |
| file · - | — | check check w.spawns == 1 and w.depops == 1, "late duplicate signals cannot spawn or reset again" |
| file · - | — | world world |
| file · - | — | finish finish w:load(72) |
| file · - | — | check check w.spawns == 1 and w.depops == 1, "unload during failed spawn recovers from saved completions" |
| file · - | — | world world |
| file · - | — | finish finish controller |
| file · - | — | check check w.attempts == 1 and not controller:hasRetry() and w.depops == 0, "retry stops when original completion window expires" |
| file · - | — | world world |
| file · - | — | finish finish controller |
| file · - | — | key key 72 |
| file · - | — | check check w.spawns == 1 and w.npcs\[72\].born == born, "existing Arbitor is not duplicated or given a fresh lifetime" |
| file · - | — | world world • finish finish w:load(72) |
| file · - | — | key key 72 |
| file · - | — | check check w.depops == 1 and w.buckets\[key(72)\] ~= nil and controller:hasRetry(), "nonliving NPC does not consume completions" • key key 72 |
| file · - | — | world world • signal 1 |
| file · - | — | finish finish controller, {2, 3, 4} |
| file · - | — | check check w.spawns == 0 and w.reads == 0 and w.writes == 0, "Guild 1/open-world persistence is unchanged" |
| file · - | — | signal 1 |
| file · - | — | check check w.spawns == 1 and w.deletes == 0, "original same-session behavior still works without persistence" |
| file · - | — | world world |
| file · - | — | finish finish controller |
| file · - | — | check check w.spawns == 1, "normal controller respawn cannot reuse old completions" |
| file · - | — | finish finish controller |
| file · - | — | check check w.spawns == 2 and w.depops == 2, "second event cycle works without unloading the Lua context" |
| file · - | — | world world |
| file · - | — | signal 1 • signal 2 |
| file · - | — | finish finish controller, {3, 4} |
| file · - | — | check check w.spawns == 1, "fresh controller reloads durable partial credit" |
| file · - | — | world world |
| file · - | — | signal 1 |
| file · - | — | check check w.reads == reads and w.writes == writes and not controller:hasRetry(), "incomplete progress does not poll the database" |

## Q05433

**baraguj entry respawn test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/baraguj_entry_respawn_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| script · - | — | loadfile loadfile root .. "/" .. path |
| script · - | — | setfenv setfenv chunk, env • chunk chunk |
| fixture · - | — | script script "potorment/Baraguj\_Szuul.lua" |
| fixture · - | — | script script "potorment/#Baraguj\_Szuul.lua" |
| file · - | — | fixture fixture |
| file · - | — | check check normal.entry and #normal.depops == 0, "Normal entry spawn remains available" |
| file · - | — | check check not normal.entry and normal.reward, "Reward spawn removes an existing entry form" |
| file · - | — | check check normal.depops\[1\] == 207028, "Reward spawn restarts only the entry NPC's native timer" |
| file · - | — | check check normal.timers.depop == 43200000, "Keep the reward's original 12-hour lifetime" |
| file · - | — | check check not normal.entry and normal.reward, "Entry expiry cannot overlap the living reward" |
| file · - | — | check check normal.depops\[2\] == "self", "Blocked entry uses its native timer, not a scripted override" |
| file · - | — | check check not normal.entry and normal.reward, "Repeated entry expiry leaves the reward intact" |
| file · - | — | check check normal.entry and normal.reward\_corpse, "After reward death, allow entry and retain its corpse" |
| file · - | — | fixture fixture |
| file · - | — | check check expired.entry and not expired.reward, "Reward timeout releases the entry gate" |
| file · - | — | fixture fixture |
| file · - | — | check check #unrelated.depops == 0, "Entry script cannot suppress another NPC type" |
| file · - | — | fixture fixture • fixture fixture |
| file · - | — | check check not first.entry and second.entry, "Reward presence is local to its zone instance" |

## Q05434

**bertox recovery test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/bertox_recovery_test.lua)

**Inputs** · true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | loadfile loadfile (arg\[1\] or ".") .. "/tests/flagger\_test\_fixture.lua" |
| callback 15 · - | — | collectgarbage collectgarbage "collect" |
| callback 15 · - | — | nextEntry nextEntry ... |
| w:invoke · - | — | fn fn args |
| w:kill · - | — | Depop |
| Spawn:Disable · 66 | self.npc | Depop |
| el:GetNPCList · - | — | guardedList guardedList {entries=function()i=i+1;return list\[i\]end} |
| el:GetClientList · - | — | guardedList guardedList {entries=function()i=i+1;return list\[i\]end} |
| w:load · - | — | InstallProjectionFixture InstallProjectionFixture env, arg\[1\] or "." • loadstring loadstring source • setfenv setfenv chunk, env • chunk chunk |
| file · - | — | test test 'fresh load disables boot-enabled event trash without starting the encounter', callback |
| callback 112 · - | — | world world |
| file · - | — | test test 'preparation stays closed for 350 seconds and restores its remaining delay on reload', callback |
| callback 115 · - | — | world world |
| file · - | — | test test 'all event trash uses the explicit 350-second respawn in guild instances', callback |
| callback 118 · - | — | world world |
| file · - | — | test test 'idle and foreign trash kills cannot advance counters', callback |
| callback 121 · - | — | world world |
| file · - | — | test test 'trash death is credited only once even when the callback repeats', callback |
| callback 125 · - | — | world world |
| file · - | — | test test 'kill thresholds summon each of the first eight kings once', callback |
| callback 128 · - | — | world world |
| file · - | — | test test 'final four require all eight distinct tracked kings and Bertox requires all twelve', callback |
| callback 132 · - | — | world world |
| file · - | — | test test 'duplicate and old-attempt king deaths do not replace distinct kills', callback |
| callback 137 · - | — | world world |
| callback 137 · - | — | SetEntityVariable 'bertox\_attempt', '0' • SetEntityVariable 'bertox\_entity', tostring(ghost.id) |
| file · - | — | test test 'failure removes all kings and prevents the reported eight-Adan overlap on retry', callback |
| callback 142 · - | — | world world • Depop • reset reset w |
| file · - | — | test test 'reload preserves trash milestones, king deaths, and expected live bosses', callback |
| callback 148 · - | — | world world |
| file · - | — | test test 'missing controller cannot strand timers or progression', callback |
| callback 152 · - | — | world world • Depop |
| file · - | — | test test 'missing boss or summoner triggers five-minute recovery instead of progress', callback |
| callback 155 · - | — | world world • Depop • reset reset w |
| callback 155 · - | — | world world • Depop • reset reset s |
| file · - | — | test test 'spawn failures roll back instead of silently losing a milestone', callback |
| callback 159 · - | — | world world • reset reset w |
| callback 159 · - | — | world world • reset reset f |
| file · - | — | test test 'Bertox spawn failure cleans the final kings and starts recovery', callback |
| callback 163 · - | — | world world • reset reset w |
| file · - | — | test test 'repeated Spectre deaths and old controller signals cannot restart an active attempt', callback |
| callback 166 · - | — | world world |
| file · - | — | test test 'warning occurs once and the absolute 123-minute deadline wins over a late kill', callback |
| callback 170 · - | — | world world |
| callback 170 · - | — | reset reset w |
| file · - | — | test test 'success awards the projection and preserves the 66-hour cooldown on reload', callback |
| callback 174 · - | — | world world |
| file · - | — | test test 'projection failure cannot turn success into a short retry', callback |
| callback 178 · - | — | world world |
| file · - | — | test test 'early Spectre spawns preserve the original retry deadline and elapsed death can start immediately', callback |
| callback 181 · - | — | world world • Depop • reset reset w |
| file · - | — | test test 'zone restart without the saved NPCs recovers instead of adopting an unverified run', callback |
| callback 186 · - | — | world world • world world • reset reset r |
| file · - | — | test test 'old orphan kings are cleared without shortening an unknown Spectre cooldown', callback |
| callback 189 · - | — | world world |
| file · - | — | test test 'repop clearing timers is repaired by spawned controller activity', callback |
| callback 192 · - | — | world world • Depop |
| callback 192 · - | — | reset reset w |
| file · - | — | test test 'missing trash spawnpoints produce recovery rather than partial waves', callback |
| callback 196 · - | — | world world • reset reset w |
| file · - | — | test test 'RP stays red and technical diagnostics remain GM-only and in server logs', callback |
| callback 199 · - | — | world world |
| file · - | — | test test 'untracked old active encounters recover with all Adans removed', callback |
| callback 204 · - | — | world world • reset reset w |
| file · - | — | test test 'a replacement with a recycled entity ID cannot impersonate a tracked king', callback |
| callback 207 · - | — | world world • Depop |
| callback 207 · - | — | reset reset w |
| file · - | — | test test 'a Spectre killed after cooldown expiry starts even before the spawn ready callback', callback |
| callback 211 · - | — | world world • Depop • reset reset w |
| file · - | — | test test 'Guild 1 native Spectre repops supersede Lua success cooldown while other guilds retain it', callback |
| callback 215 · - | — | world world 1 |
| callback 215 · - | — | world world 2 |
| file · - | — | test test 'Guild 1 quake/fresh-zone trigger interrupts old progress without stranding the trigger', callback |
| callback 219 · - | — | world world 1 |
| callback 219 · - | — | world world 1 |
| file · - | — | test test 'runtime callback errors are logged and recover active attempts', callback |
| callback 224 · - | — | world world |

## Q05435

**coirnav recovery test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/coirnav_recovery_test.lua)

**Inputs** · true \| true \| true / true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | loadfile loadfile (arg\[1\] or ".") .. "/tests/flagger\_test\_fixture.lua" |
| file · - | — | rawget rawget \_G, "COIRNAV\_TEST\_SOURCE" |
| world · - | — | client client true, 9001 • client client false, 9002 |
| p:Repop · 29 | live(self.npc) | Depop |
| p:Disable · 30 | depop~=false and live(self.npc) | Depop |
| p:NPCPointerValid · - | — | live live self.npc |
| world · - | — | point point GUARDIAN, 216053, true, 496800 |
| world · - | — | point point 365647, 216048, true, options.nativeDelay or 496800 |
| s:dispatch · - | — | callback callback e |
| s:spawnNative · - | — | npc npc p.typ, id |
| world · 69 | options.boss~=false | npc npc 216048, 365647 |
| world · 70 | options.guardian~=false | npc npc 216053, GUARDIAN |
| world · 71 | options.controller~=false | npc npc 216072, 0 |
| scopedList · 73 | not options.strictLists | iterator iterator list |
| callback 75 · - | — | collectgarbage collectgarbage "collect" |
| callback 78 · - | — | collectgarbage collectgarbage "collect" |
| callback 81 · 81 | type(value)=="function" | value value native, ... |
| elist:GetNPCList · - | — | scopedList scopedList a |
| elist:GetClientList · - | — | scopedList scopedList s.clients |
| elist:GetNPCByID · - | — | live live n |
| callback 101 · - | — | key key owner, name |
| callback 102 · - | — | key key owner or s.owner, name |
| callback 105 · - | — | npc npc typ, 0, x, y, z, h |
| s:load · - | — | InstallProjectionFixture InstallProjectionFixture env, root |
| s:load · - | — | loadstring loadstring source • setfenv setfenv chunk, env • chunk chunk |
| file · - | — | world world • start • check check s:phase()==1 and #s:fiends()==25 and #s:minis()==1, "first wave starts with 25 tracked fiends and Pwelon" |
| file · - | — | check check s:boss().abilities\[35\]==1 and s:boss().body==11, "Coirnav remains protected during fiend waves" |
| file · - | — | check check s:state()\[6\]==credit, "duplicate corpse-producing kill cannot count twice" |
| file · - | — | check check s:state()\[6\]=="25" and s:phase()==1, "first wave alone cannot unlock boss" |
| file · - | — | check check #s:fiends()==0, "ice wave is not early" • check check #s:fiends()==25 and #s:minis()==2, "ice wave arrives after three minutes" |
| file · - | — | check check #s:fiends()==25 and #s:minis()==3, "water wave arrives after five minutes" |
| file · - | — | check check s:phase()==2 and s:state()\[6\]=="75" and #s:minis()==3, "75 confirmed deaths summon the three stronger minibosses" |
| file · - | — | check check s:boss().abilities\[35\]==0 and s:boss().body==1, "Coirnav becomes attackable at the original stage" |
| file · - | — | check check hp\[216236\]==130000 and hp\[216245\]==120000 and hp\[216247\]==155000, "stronger miniboss base HP values retained" |
| file · - | — | check check s:phase()==3 and s:boss().baseHP==250000 and s:boss().faded, "confirmed miniboss deaths trigger original final boss reset" |
| file · - | — | check check #s:actors()==25, "first final reinforcement wave appears immediately" • check check #s:actors()==25, "repeat wave is not early" • check check #s:actors()==50, "reinforcements repeat every 49 seconds" |
| file · - | — | check check s:phase()==5 and s.projection==1, "boss death records success and projection" |
| file · - | — | check check s.updates\[365647\]==496800000 and s.updates\[GUARDIAN\]==496800000, "success aligns boss and Guardian at 138 hours" |
| file · - | — | check check #s:actors()==0 and first.valid and first.corpse, "success removes living adds and preserves corpses" |
| file · - | — | check check #s.gm\>0 and #s.player==0, "technical messages are GM-only" • check check e.color==13, "player RP is red" |
| file · - | — | check check e.color==15, "GM debug is yellow" |
| file · - | — | check check s:phase()==5 and s:state()\[9\]==untilTime and s.projection==1, "success reload preserves cooldown without another projection" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==1 and s:state()\[6\]=="25" and s:state()\[3\]==started and s:state()\[4\]==deadline, "reload preserves fiend count and absolute deadline" |
| file · - | — | check check #s:fiends()==25, "scheduled wave remains aligned with original start after reload" |
| file · - | — | world world • start • Depop • check check s:state()\[6\]=="24", "depop is not a kill" |
| file · - | — | check check s:phase()==4 and #s:actors()==0 and s.banish\[1\]==1099, "missing fiend triggers banishment and independent cleanup" |
| file · - | — | check check s.updates\[365647\]\<=1200000 and s.updates\[365647\]\>1190000, "failed attempt schedules twenty-minute recovery" |
| file · - | — | check check s:state()\[9\]==untilTime, "retry deadline survives reload without restarting" |
| file · - | — | check check s:phase()==4 and not s:boss()and not s.points\[GUARDIAN\].npc, "Coirnav and Guardian do not return at the old ten-minute boundary" |
| file · - | — | check check s:phase()==4 and not s:boss(), "retry stays closed until the twenty-minute deadline" |
| file · - | — | check check s:phase()==0 and s:boss()and s.points\[GUARDIAN\].npc, "Coirnav and Guardian return after twenty-minute failure reuse" |
| file · - | — | check check s:phase()==1 and s:state()\[2\]=="2", "returned Guardian starts a fresh attempt" |
| file · - | — | check check s:state()\[6\]=="0", "old death cannot count in new attempt" |
| file · - | — | world world {controller=false} • start • check check s:phase()==4, "deadline expires without The\_monstrous" |
| file · - | — | check check #s:actors()\>0, "banishment retains its original two-second cleanup grace" • check check #s:actors()==0 and not s:boss(), "cleanup follows banishment without an NPC signal" |
| file · - | — | check check #s:warnings()==3, "all three countdown warnings fire once" |
| file · - | — | world world • start • check check s:phase()==4 and #s:actors()==0, "combat does not pause original fifteen-minute deadline" |
| file · - | — | world world • start • Depop |
| file · - | — | check check s:phase()==2, "missing miniboss cannot satisfy final-stage completion" • check check s:phase()==4, "missing miniboss recovers instead of stalling or advancing" |
| file · - | — | world world • start • check check s:phase()==5 and s.projection==1, "original attackable-stage boss victory remains allowed before miniboss clear" |
| file · - | — | world world • start • check check s:phase()==5 and s.updates\[365647\]==496800000, "projection fault cannot shorten successful reuse" |
| file · - | — | world world • start • check check s:phase()==4 and #s:actors()==0, "failed wave creation cleans partial setup and recovers" |
| file · - | — | world world • start • Depop |
| file · - | — | check check not clone.valid, "replaced NPC with copied tags is rejected" • check check s:phase()==4, "replacement cannot satisfy progress" |
| file · - | — | world world • start • Depop • check check s:phase()==4, "unexpected boss depop has independent recovery" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==3 and s:state()\[8\]==nextWave, "final reinforcement schedule survives reload" |
| file · - | — | world world {strictLists=true} • start • check check s:phase()==1 and #s:fiends()==25, "forced collection cannot invalidate watchdog NPC/client lists" |
| file · - | — | Depop • check check s:phase()==4 and #s:actors()==0, "forced-collection cleanup remains safe" |
| file · - | — | world world {guild=1} • start • Depop |
| file · - | — | check check s:phase()==0 and s:boss()and s.points\[GUARDIAN\].npc, "native Guild 1 quake boss supersedes old retry state" |
| file · - | — | world world {boss=false,guardian=false,nativeDelay=400000} |
| file · - | — | check check s.points\[365647\].deadline==nativeDeadline and s.updates\[365647\]==nil, "unknown native boss reuse is preserved" |
| file · - | — | world world • start • Depop • Depop |
| file · - | — | check check s:phase()==4, "zone restart cannot adopt unverified progress or remove original deadline" |
| file · - | — | world world |
| file · - | — | check check s:state()\[5\]=="2", "Guardian death re-arms supervisor after forced repop clears timers" |
| file · - | — | check check s:state()\[5\]=="3", "third wave still spawns at five minutes after cleared load timers" |
| file · - | — | check check #s:warnings()==1, "ten-minute warning survives forced-repop timer clearing" |
| file · - | — | check check #s:warnings()==2, "twelve-minute warning survives forced-repop timer clearing" |
| file · - | — | check check #s:warnings()==3, "fourteen-minute warning survives forced-repop timer clearing" |
| file · - | — | check check s:phase()==4, "fifteen-minute failure survives forced-repop timer clearing" |
| file · - | — | check check #s:actors()==0 and not s:boss(), "independent cleanup follows expiry after forced repop" |
| file · - | — | world world • start • Depop |
| file · - | — | check check s:phase()==4 and rpHas(s,"\[Server\] The Coirnav event was reset by a server fault"), "non-deadline failure tells players it was a server fault" • rpHas rpHas s, "\[Server\] The Coirnav event was reset by a server fault" |
| file · - | — | check check s.saved\["coirnav-last-fault-66"\]:find("phase=Waves",1,true) and s.saved\["coirnav-last-fault-66"\]:find("records=26",1,true), "fault snapshot keeps pre-reset state" |
| file · - | — | check check s.saved\["coirnav-trace-66"\]:find("\[FAIL\]",1,true)~=nil, "fault trace persists independently of logging" |
| file · - | — | world world • start • check check s:phase()==4 and not rpHas(s,"\[Server\]") and (s.saved\["coirnav-last-fault-66"\]or"")=="", "deadline expiry stays a normal raid failure" • rpHas rpHas s, "\[Server\]" |
| file · - | — | world world • check check s:phase()==0 and s:boss(), "ready baseline" |
| file · - | — | Depop |
| file · - | — | check check s:phase()==0 and rpHas(s,"\[Server\] Coirnav is not in place"), "Guardian kill without Coirnav is announced, not silently ignored" • rpHas rpHas s, "\[Server\] Coirnav is not in place" |
| file · - | — | check check s:boss() and s.points\[GUARDIAN\].npc and s.points\[GUARDIAN\].npc.valid, "Coirnav and Guardian are restored after the grace period" |
| file · - | — | check check s:phase()==1 and #s:fiends()==25, "restored Guardian starts a normal attempt" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==4, "completed waves can still time out" |
| file · - | — | check check s:phase()==0 and s:boss() and s.points\[GUARDIAN\].npc, "expired retry repairs native wakeup without zone repop" |
| file · - | — | check check s:phase()==1 and tonumber(s:state()\[2\])==attempt+1, "recovered Guardian starts next attempt" |
| file · - | — | world world • start |
| file · - | — | check check fresh.valid and s:boss()==fresh and s:phase()==0, "overdue native spawn survives saved retry initialization" |
| file · - | — | world world • start |
| file · - | — | check check original.valid and not duplicate.valid and s:boss()==original, "duplicate native Coirnav removed and canonical pointer repaired" |
| file · - | — | check check s:phase()==1 and s:state()\[2\]==attempt, "duplicate cannot reset an active attempt" |
| file · - | — | world world {guild=1} • start |
| file · - | — | check check s:phase()==4 and not s:boss(), "Guild 1 expired retry still waits for native quake admission" |
| file · - | — | world world {deferredDepop=true} • start |
| file · - | — | check check s:boss()==original and original.valid and duplicate.vars.coirnav\_retired=="1", "pending duplicate cannot steal native identity" |
| file · - | — | check check not duplicate.valid and s:phase()==1, "asynchronous retirement leaves active event intact" |
| file · - | — | check check s:phase()==0 and s:boss() and s.points\[GUARDIAN\].npc, "asynchronous failure cleanup returns exactly one ready encounter" |
| file · - | — | check check count==1, "recovery has exactly one living native Coirnav" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==5 and not s:boss() and tonumber(s:state()\[9\])==untilTime, "early native spawn cannot bypass 138-hour success reuse" |
| file · - | — | check check s:phase()==0 and s:boss() and s.projection==1, "success reuse repairs only after expiry and never duplicates reward" |
| file · - | — | world world {guild=1,deferredDepop=true} • start • Depop |
| file · - | — | check check s:phase()==0 and s:boss()==quakeBoss and quakeBoss.valid, "Guild 1 quake admission supersedes asynchronously retiring boss" |

## Q05436

**dust boss add recovery test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/dust_boss_add_recovery_test.lua)

**Inputs** · true \| Ring has reset; / true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| w:dispatch · 20 | cb | cb cb e |
| callback 72 · - | — | Depop |
| callback 73 · - | — | Depop |
| callback 74 · 74 | owner | Depop |
| callback 81 · - | — | setfenv setfenv assert(loadstring(source("lua\_modules/"..name..".lua"))), env • loadstring loadstring source("lua\_modules/"..name..".lua") • source source "lua\_modules/"..name..".lua" |
| world · - | — | setfenv setfenv assert(loadstring(source("poeartha/encounters/DustRing.lua"))), env • loadstring loadstring source("poeartha/encounters/DustRing.lua") • source source "poeartha/encounters/DustRing.lua" |
| w:failed · - | — | check check #self.writes==1 and self.writes\[1\].id==366233 and self.writes\[1\].ms==900000 and self.enabled, "failure saves only 15-minute warder retry" |
| w:failed · - | — | check check #self.signals==0, "failure grants no Arbitor credit" |
| w:failed · - | — | check check #self.messages==1 and self.messages\[1\]:find("15 minutes",1,true), "failure emits one RP retry announcement" |
| w:failed · - | — | check check not self.messages\[1\]:find("type=",1,true) and not self.messages\[1\]:find("Phase:",1,true), "technical debug stays out of public chat" |
| w:failed · - | — | check check self.logs\[#self.logs\]:find("Boss Triumvirates awaiting kills:",1,true), "server debug records pending required add kills" |
| w:failed · - | — | check check not self:one(ADD) and not self:one(CONTROLLER) and not self:one(BOSS) and not self:one(FOLLOWER), "failure cleans encounter NPCs" |
| w:succeeded · - | — | check check #self.writes==1 and self.writes\[1\].ms==237600000, "success retains 66-hour cooldown" |
| w:succeeded · - | — | check check #self.signals==1 and self.signals\[1\].typ==218393 and self.signals\[1\].value==4, "success grants exactly one Dust credit" |
| w:succeeded · - | — | check check #self.messages==0, "success emits no failure RP" |
| w:succeeded · - | — | check check last and last.text:find("trial of the Dust Ring is complete",1,true) and last.writes==1 and last.signals==1, "victory RP follows successful cooldown and credit" |
| file · - | — | world world realBoss |
| file · - | — | check check w:rpCount("Three earthen forms rise")==0 and w:rpCount("The last earthen guardian crumbles")==0, "partial boss add spawn cannot announce a successful wave or its completion" |
| file · - | — | check check w.addAttempts==failAt and #w.writes==1 and #w.messages==1, "late boss callbacks cannot spawn adds or grant success after failure" |
| file · - | — | world world realBoss • check check #w:list(ADD)==3, "normal boss wave spawns all three required adds" |
| file · - | — | check check w:rpCount("Three earthen forms rise")==1, "required boss add wave announced after all three spawns" |
| file · - | — | Depop |
| file · - | — | check check w.addAttempts==3, "re-engaging cannot replace an unconfirmed missing add" |
| file · - | — | check check w.boss.hp==50, "boss remains HP-gated while a missing add lacks a confirmed death" |
| file · - | — | check check #w.writes==0, "missing add gets normal watchdog grace" |
| file · - | — | check check w:rpCount("Two of the three earthen guardians break apart")==1 and w:rpCount("The last earthen guardian crumbles")==0, "missing add allows only earned midpoint RP and never completion" |
| file · - | — | world world realBoss • Depop |
| file · - | — | check check w.logs\[#w.logs\]:find("required boss Triumvirate kills missing",1,true), "boss kill during missing-add grace cannot grant free progress" |
| file · - | — | world world realBoss |
| file · - | — | check check w:rpCount("Two of the three earthen guardians break apart")==0, "one unique boss add kill is below midpoint" |
| file · - | — | check check w:rpCount("Two of the three earthen guardians break apart")==1 and w:rpCount("The last earthen guardian crumbles")==0, "second unique boss add kill announces midpoint once" |
| file · - | — | check check w.boss.hp==50, "duplicate add death cannot satisfy last required kill" |
| file · - | — | check check w.boss.hp==40, "three confirmed deaths release boss HP gate" |
| file · - | — | check check w:rpCount("Two of the three earthen guardians break apart")==1 and w:rpCount("The last earthen guardian crumbles")==1, "third unique kill emits completion without duplicate 90-percent RP" |
| file · - | — | check check #w.writes==1, "completed wave cannot fail later" |
| file · - | — | world world realBoss |
| file · - | — | check check #w:list(ADD)==3 and w.addAttempts==6, "normal wipe after cleared adds can summon a fresh wave" |
| file · - | — | check check w.boss.hp==50, "previous-wave death callbacks cannot clear fresh wave" |
| file · - | — | check check w:rpCount("Three earthen forms rise")==2 and w:rpCount("Two of the three earthen guardians break apart")==2 and w:rpCount("The last earthen guardian crumbles")==2, "fresh required add waves each receive their own phase and checkpoint RP" |
| file · - | — | world world realBoss |
| file · - | — | check check #w.rp==before, "optional protector spawns do not announce a required progress wave" |
| file · - | — | check check #w:list(218414)==3, "optional protector behavior unchanged" |

## Q05437

**earth controller recovery test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_controller_recovery_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 7 · - | — | setfenv setfenv assert(loadfile(root.."/lua\_modules/"..name..".lua")), env • loadfile loadfile root.."/lua\_modules/"..name..".lua" |
| loadScript · - | — | setfenv setfenv assert(loadfile(root.."/"..path)), env • loadfile loadfile root.."/"..path |
| marker:Depop · - | — | check check repop == true, "marker starts its normal respawn on depop" |
| elist:GetSpawnByID · - | — | check check id == 369490, "only Council-access marker is changed" |
| callback 37 · - | — | check check id == 369490 and ms == 302400000, "saved window stays exactly 84 hours" |
| file · - | — | loadScript loadScript "poearthb/#Warlord\_Gintolaken.lua", env |
| file · - | — | check check depops == 1 and liveDeadline == now + 84 \* 3600, "loaded-zone Council access is unchanged" |
| file · 45 | guild \> 1 | check check writes == 1 and savedDeadline == liveDeadline, "guild instance saves the same deadline" |
| file · 45 | guild \> 1 | check check liveDeadline - now == 72 \* 3600, "unload does not shorten or restart Council access" |
| file · 50 | otherwise | check check writes == 0, "Guild 1/open world native timer behavior is unchanged" |
| file · - | — | loadScript loadScript "poeartha/encounters/MudRing.lua", env |
| file · - | — | check check entry.owner == "MudRing", "all Mud Ring callbacks belong to their own encounter" |
| file · - | — | check check spawn ~= nil and timeout ~= nil, "Mud timeout survives Stone encounter unload" |
| file · - | — | spawn spawn {} |
| file · - | — | check check timers.depop == 5880000, "original 98-minute Mud deadline preserved" |
| file · - | — | timeout timeout {timer = "depop"} |
| file · - | — | check check ms == 900000 and enabled\[id\], "failure saves and enables the original 15-minute retry" |
| file · - | — | check check count == 16 and depopped, "all 16 Mud triggers recover on timeout" |
| file · - | — | check check #announcements == 1 and announcements\[1\]:find("15 minutes"), "players receive one RP retry message" |
| file · - | — | check check announcements\[1\]:find("The allotted time has passed.", 1, true) and not announcements\[1\]:find("Phase:"), "public RP explains timeout without diagnostics" |
| file · - | — | check check failureLog and failureLog:find("reason=98%-minute event timeout"), "debug records actual failure reason" |
| file · - | — | timeout timeout {timer = "depop"} |
| file · - | — | check check #announcements == 1, "duplicate failure does not repeat announcement" |
| file · - | — | check check removed\[218360\] and removed\[218365\] and removed\[218419\], "timeout cleans up bosses and runners" |

## Q05438

**earth ring failure message test** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | loadstring loadstring helper.."\\nreturn FailureMessage" |
| file · - | — | [L12 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L12) 98, controller, timeout, minute • [L12 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L12) allotted, passed |
| file · - | — | [L13 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L13) 98, attempt, expired, minute • [L13 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L13) allotted, passed |
| file · - | — | [L14 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L14) orphaned, script, event, load • [L14 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L14) interrupted, resumed, trial |
| file · - | — | [L15 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L15) encounter, untracked, reload, npcs • [L15 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L15) interrupted, resumed, trial |
| file · - | — | [L16 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L16) faded, trial |
| file · - | — | [L17 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L17) controller, timeout, failed, spawn • [L17 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L17) faded, trial |
| file · - | — | [L18 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L18) 123456, 4108, confirmed, required, missing, entity, kill · hunt • [L18 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L18) defeat · hunt |
| file · - | — | [L19 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L19) 123, encounter, callback, required, failed, spawn • [L19 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L19) continue, trial |
| file · - | — | [L20 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L20) required, gorgers, failed, spawn • [L20 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L20) continue, trial |
| file · - | — | [L21 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L21) 123, unexpected, callback, error, value, file |
| file · 23 | ring == "Mud" | [L24 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L24) required, expired, mudlet, kill · hunt • [L24 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L24) unchallenged, remained |
| file · 23 | ring == "Mud" | [L25 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L25) required, lurker, split, waves, died • [L25 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_failure_message_test.lua#L25) transformations, complete |
| file · - | — | format format case\[1\] |
| file · - | — | check check text:find(case\[2\], 1, true), ring.." explains actual failure category" |
| file · - | — | check check text:find("The "..ring.." Ring has reset; you may attempt it again in 15 minutes.", 1, true), "retry notice retained" |
| file · - | — | check check not text:find("type=") and not text:find("entity=") and not text:find("file.lua", 1, true) and not text:find("Phase:"), "technical details remain private" |

## Q05439

**earth ring guard test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_guard_test.lua)

**Inputs** · true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | setfenv setfenv assert(loadstring(source("lua\_modules/earth\_ring\_progress.lua"))), env • loadstring loadstring source("lua\_modules/earth\_ring\_progress.lua") • source source "lua\_modules/earth\_ring\_progress.lua" |
| file · - | — | check check #messages==(expected and 1 or 0), "checkpoint emits only at the intended whole-kill threshold for total "..total.." count "..count |
| file · 18 | expected | check check messages\[1\].color==13 and messages\[1\].text==expected, "checkpoint is red RP in zone chat" |
| w:dispatch · 30 | cb | cb cb e |
| callback 71 · - | — | Depop |
| callback 72 · 72 | owner | Depop |
| callback 73 · - | — | Depop |
| callback 80 · - | — | setfenv setfenv assert(loadstring(source("lua\_modules/"..name..".lua"))), env • loadstring loadstring source("lua\_modules/"..name..".lua") • source source "lua\_modules/"..name..".lua" |
| callback 85 · 83 | name=="earth\_ring\_progress" | announce announce count, total, halfText, nearText |
| w:load · - | — | setfenv setfenv assert(loadstring(source("poeartha/encounters/"..ring.."Ring.lua"))), env • loadstring loadstring source("poeartha/encounters/"..ring.."Ring.lua") • source source "poeartha/encounters/"..ring.."Ring.lua" |
| w:failed · - | — | check check #self.announcements==1, "failure emits one RP message" |
| w:failed · - | — | check check self.announcements\[1\]:find("15 minutes"), "public message preserves retry duration" |
| w:failed · - | — | check check not self.announcements\[1\]:find("Phase:") and not self.announcements\[1\]:find("type="), "public RP excludes diagnostics" |
| w:failed · - | — | check check #self.announcements==1, "later watchdog ticks do not repeat failure messages" |
| w:failed · - | — | check check #self.writes\>0, "failure writes retry timers" |
| w:failed · - | — | check check r.ms==900000 and self.points\[r.id\].enabled, "15-minute retry saved and enabled" |
| w:failed · - | — | check check #self.signals==0, "failure never grants Arbitor credit" |
| file · - | — | world world "Dust" • check check #w:list(218366)==37 and #w:list(218367)==3, "Dust initial waves unchanged" |
| file · - | — | check check w:one(218367).body==24, "all 37 devotee deaths unlock Triumvirates" |
| file · - | — | check check w:checkpointCount(19,37)==1 and w:checkpointCount(34,37)==1, "Dust devotee wave reaches both rounded checkpoints once" |
| file · - | — | check check w:rpCount("The last dust devotee breaks apart.")==1, "Dust devotee completion reaches zone chat once" |
| file · - | — | check check not w:one(218413), "duplicate Triumvirate kill cannot advance" |
| file · - | — | check check w:one(218413), "three real Triumvirate deaths spawn real boss" |
| file · - | — | check check w:checkpointCount(2,3)==1 and w:checkpointCount(3,3)==0, "three-mob initial Triumvirate uses midpoint and one completion" |
| file · - | — | check check #w.signals==1 and w.writes\[1\].ms==237600000, "Dust success exactly once with 66-hour lockout" |
| file · - | — | check check not w:one(218414)and not w:one(218421)and not w:one(218397), "Dust success cleans leftover adds and controller" |
| file · - | — | check check w:rpCount("trial of the Dust Ring is complete")==1 and w.rp\[#w.rp\].writes==1 and w.rp\[#w.rp\].signals==1, "Dust victory RP follows one saved cooldown and credit" |
| file · - | — | check check #w.writes==1, "completed run cannot later fail" |
| file · - | — | world world "Dust" • Depop • check check w:one(218367).body==11, "missing devotee does not count as kill" |
| file · - | — | check check w:rpCount("The last dust devotee breaks apart.")==0, "missing devotee cannot announce completed wave" |
| file · - | — | world world "Dust" • Depop • check check not w:one(218415), "missing Triumvirate cannot grant boss" |
| file · - | — | check check w:rpCount("its final defender takes form")==0, "missing initial Triumvirate cannot announce boss emergence" |
| file · - | — | world world "Dust" |
| file · - | — | check check w:rpCount("its final defender takes form")==0, "failed Dust boss spawn never announces completed transition" |
| file · - | — | world world "Dust" |
| file · - | — | check check w:checkpointCount(19,37)==(i\>=19 and 1 or 0), "Dust midpoint waits for nineteenth distinct death" |
| file · - | — | check check w:checkpointCount(34,37)==(i\>=34 and 1 or 0), "Dust near-completion waits for thirty-fourth distinct death" |
| file · - | — | check check w:rpCount("The last dust devotee breaks apart.")==1, "duplicate final devotee death cannot repeat completion" |
| file · - | — | world world "Vine" • check check #w:list(218362)==10 and w:one(218362).body==25, "Vine spawns and unlocks ten Bloodthirsties" |
| file · - | — | check check w:checkpointCount(15,30)==1 and w:checkpointCount(27,30)==1, "Vine tainted wave announces both checkpoints" |
| file · - | — | check check w:one(218363), "ten confirmed kills spawn Derugoak" |
| file · - | — | check check #w.signals==1 and #w.writes==30, "Vine success occurs once" |
| file · - | — | check check r.ms==237600000, "Vine success remains 66 hours" |
| file · - | — | check check not w:one(218420)and not w:one(218396), "Vine success cleans adds and controller" |
| file · - | — | check check w:checkpointCount(5,10)==1 and w:checkpointCount(9,10)==1, "Vine bloodthirsty wave announces both checkpoints once" |
| file · - | — | check check w:rpCount("trial of the Vine Ring is complete")==1 and w.rp\[#w.rp\].writes==30 and w.rp\[#w.rp\].signals==1, "Vine victory RP follows saved cooldowns and credit" |
| file · - | — | world world "Vine" • Depop • check check not w:one(218364), "missing Bloodthirsty cannot count as kill" |
| file · - | — | check check w:rpCount("final defender emerges")==0, "missing Bloodthirsty cannot announce completed wave" |
| file · - | — | world world "Vine" |
| file · - | — | check check #w:list(218362)==1, "duplicate tainted deaths cannot spawn extra waves" • Depop • check check w:one(218362).body==11, "missing native trigger cannot unlock wave" |
| file · - | — | check check w:rpCount("The last tainted rock beast crashes down.")==0, "missing tainted mob cannot announce completed wave" |
| file · - | — | world world "Vine" |
| file · - | — | check check w:rpCount("final defender emerges")==0, "failed Vine boss spawn never announces completed transition" |
| file · - | — | world world "Vine" |
| file · - | — | check check w:checkpointCount(15,30)==(i\>=15 and 1 or 0), "Vine tainted midpoint counts only distinct deaths" |
| file · - | — | check check w:checkpointCount(27,30)==(i\>=27 and 1 or 0), "Vine tainted near-completion counts only distinct deaths" |
| file · - | — | check check w:checkpointCount(5,10)==(i\>=5 and 1 or 0), "Vine bloodthirsty midpoint counts only distinct deaths" |
| file · - | — | check check w:checkpointCount(9,10)==(i\>=9 and 1 or 0), "Vine bloodthirsty near-completion counts only distinct deaths" |
| file · - | — | check check w:rpCount("final defender emerges")==1, "Vine boss emergence announced exactly once" |
| rubbleWorld · - | — | world world "Stone" • check check #s:list(218369)==43, "all 43 fortifications required" |
| rubbleWorld · - | — | check check #s:list(218370)==4, "43 unique deaths spawn four rubbles" |
| rubbleWorld · - | — | check check s:checkpointCount(22,43)==1 and s:checkpointCount(39,43)==1, "Stone fortification checkpoints count distinct kills once" |
| file · - | — | rubbleWorld rubbleWorld |
| file · - | — | check check not w:one(218371), "three weakened rubbles never advance" |
| file · - | — | check check w:checkpointCount(2,4)==1, "four rubble weakenings announce midpoint without duplicate HP credit" |
| file · - | — | check check not w:one(218371), "return path gets full grace" • check check #w:list(218371)==1 and #w:list(218370)==0, "stuck returns recover after all four weakenings" |
| file · - | — | check check #w:list(218371)==1, "late arrivals cannot duplicate Monstrosity" |
| file · - | — | check check #w:list(218372)==4, "Monstrosity death starts heaps" |
| file · - | — | check check w:checkpointCount(2,4)==i+1, "each four-heap wave resets its midpoint without duplicate death announcements" |
| file · - | — | check check w:one(218373) and not w:one(218374), "24 unique heap deaths replace placeholder with nonloot boss when marker absent" |
| file · - | — | check check #w.signals==1 and #w.writes==9, "Stone success saved once for all native points" |
| file · - | — | check check r.ms==237600000, "Stone success remains 66 hours" |
| file · - | — | check check w:rpCount("trial of the Stone Ring is complete")==1 and w.rp\[#w.rp\].writes==9 and w.rp\[#w.rp\].signals==1, "Stone victory RP follows saved cooldowns and credit" |
| file · - | — | rubbleWorld rubbleWorld |
| file · - | — | check check w:one(218371), "normal home arrival advances immediately" |
| file · - | — | rubbleWorld rubbleWorld • Depop |
| file · - | — | rubbleWorld rubbleWorld • Depop • check check w:one(218371), "disappeared cosmetic rubble after four weakenings cannot stall transition" |
| file · - | — | world world ring • Depop • check check #w.writes==0, "missing controller gets grace" |
| file · - | — | check check #w.writes==writes, "failure is idempotent" |
| file · - | — | world world ring |
| file · - | — | world world ring |
| file · - | — | world world ring |
| file · - | — | world world ring |
| file · - | — | world world ring • Depop |
| file · - | — | world world ring |
| file · - | — | check check #w.writes==0 and w:one(controller), "new attempt ignores stale controller/death callbacks" |

## Q05440

**earth ring late cleanup test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/earth_ring_late_cleanup_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | loadstring loadstring fixture.."\\nreturn world;" |
| empty · - | — | check check #w:list(typ)==0, "cleanup removed type "..typ |
| vineBoss · - | — | world world "Vine" |
| file · - | — | vineBoss vineBoss |
| file · - | — | check check #w:list(218420)==2, "first legitimate Vine add wave is unchanged" |
| file · - | — | check check w.nextid==nextid, "late Vine adds timer cannot spawn after failure" |
| file · - | — | flush flush w • empty empty w, vineTypes |
| file · - | — | check check otherRing.valid and not otherRing.pending, "Vine failure preserves another ring's NPC" |
| file · - | — | check check marker.valid and not marker.pending and anchor.valid and not anchor.pending, "Vine preserves completion marker and permanent emote anchor" |
| file · - | — | vineBoss vineBoss |
| file · - | — | check check w.nextid==nextid, "late Vine adds timer cannot spawn after success" |
| file · - | — | flush flush w • empty empty w, vineTypes |
| file · - | — | check check #w.signals==1, "Vine success grants its original single Arbitor signal" |
| file · - | — | check check write.ms==237600000, "Vine success retains 66-hour lockout" |
| file · - | — | world world "Vine" |
| file · - | — | check check w.nextid==nextid and #w.writes==writes, "late tainted deaths do not restart or fail twice" |
| file · - | — | flush flush w • empty empty w, vineTypes |
| file · - | — | check check #w:list(218362)==10, "fresh native mobs still start the next Vine attempt" |
| file · - | — | check check w:one(218364), "legitimate tracked corpse-ID-zero deaths still advance Vine" |
| file · - | — | world world "Stone" |
| file · - | — | check check w.nextid==nextid and #w.writes==writes, "late Stone native deaths cannot restart failed trial" |
| file · - | — | flush flush w • empty empty w, stoneTypes |
| file · - | — | check check otherRing.valid and not otherRing.pending, "Stone failure preserves another ring's NPC" |
| file · - | — | check check marker.valid and not marker.pending and anchor.valid and not anchor.pending, "Stone preserves completion marker and permanent emote anchor" |
| file · - | — | check check #w:list(218369)==43, "fresh Stone triggers still produce exactly 43 fortifications" |
| file · - | — | check check #w:list(218370)==4, "legitimate tracked corpse-ID-zero deaths still advance Stone" |
| file · - | — | vineBoss vineBoss |
| callback 95 · - | — | set\_timer name, ... |
| file · - | — | check check adds==1, "nested optional add failure aborts remaining raw spawn loop" |
| file · - | — | flush flush w • empty empty w, vineTypes |
| file · - | — | world world "Stone" |
| file · - | — | check check forts==1, "nested spawn failure aborts remaining fortification spawn loop" |
| file · - | — | flush flush w • empty empty w, stoneTypes |

## Q05441

**fennin recovery test** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/fennin_recovery_test.lua)

**Inputs** · true \| true \| true \| true \| true \| true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | loadfile loadfile (arg\[1\] or ".") .. "/tests/flagger\_test\_fixture.lua" |
| file · - | — | rawget rawget \_G, "FENNIN\_TEST\_SOURCE" |
| file · - | — | [L12 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/fennin_recovery_test.lua#L12) Doomfire, Fennin, trembles, booms, voice |
| world · - | — | client client true, 9001 • client client false, 9002 |
| p:Disable · 30 | depop~=false and live(self.npc) | Depop |
| p:NPCPointerValid · - | — | live live self.npc |
| world · - | — | point point GUARDIAN, 217050, true, options.nativeDelay or 496800 |
| world · - | — | point point id, 217430, false, 360 |
| s:dispatch · - | — | callback callback e |
| s:spawnNative · - | — | npc npc p.typ, id |
| world · 57 | options.guardian~=false | npc npc 217050, GUARDIAN |
| world · - | — | npc npc 217068, 0 |
| scopedList · 60 | not options.strictLists | iterator iterator list |
| callback 62 · - | — | collectgarbage collectgarbage "collect" |
| callback 65 · - | — | collectgarbage collectgarbage "collect" |
| callback 68 · 68 | type(value)=="function" | value value native, ... |
| elist:GetNPCList · - | — | scopedList scopedList a |
| elist:GetClientList · - | — | scopedList scopedList s.clients |
| elist:GetNPCByID · - | — | live live n |
| callback 88 · - | — | key key owner, name |
| callback 89 · - | — | key key owner or s.owner, name |
| callback 92 · - | — | npc npc typ, 0, x, y, z, h |
| s:load · - | — | InstallProjectionFixture InstallProjectionFixture env, root |
| s:load · - | — | loadstring loadstring source • setfenv setfenv chunk, env • chunk chunk |
| file · - | — | world world • start • check check s:phase()==1 and #s:actors()==41, "first army has 41 individually tracked NPCs" |
| file · - | — | check check tonumber(s:state()\[3\])==17500, "original shared clock begins once" |
| file · - | — | check check s:state()\[8\]==kills and s:phase()==1, "duplicate death cannot count twice" |
| file · - | — | check check s:state()\[8\]==kills, "untracked kill cannot advance" • Depop |
| file · - | — | check check s:phase()==2 and #s:actors()==20, "second army has 20 NPCs including its four commanders" |
| file · - | — | check check s:phase()==3 and #s:actors()==4, "confirmed second-wave deaths summon the Council" |
| file · - | — | check check s:phase()==4 and #s:actors()==1, "all four Council deaths summon Fennin" |
| file · - | — | check check tonumber(s:state()\[3\])==17500, "phase changes and Fennin spawn do not extend budget" |
| file · - | — | check check elites==10, "Fennin stage enables all ten elite spawnpoints" |
| file · - | — | check check tonumber(s:state()\[3\])==combatBudget-3600, "Fennin combat consumes the shared clock" |
| file · - | — | check check s:phase()==6 and s:state()\[8\]=="66", "final kill durably records success and all 66 confirmed deaths" |
| file · - | — | check check s.updates\[GUARDIAN\]==496800000 and s.projection==1, "success retains 138-hour Guardian reuse and projection" |
| file · - | — | check check #s:actors()==0 and not s.points\[369529\].enabled, "success cleans living event mobs and disables elites" |
| file · - | — | check check first.valid and first.corpse, "cleanup preserves loot corpses" |
| file · - | — | check check e.color==13, "all player RP must be red" • check check not e.text:lower():find("mortals",1,true), "RP uses Norrathians" • check check not e.text:find('\\\\',1,true), "RP must not expose string escapes" |
| file · - | — | check check #s.gm\>0 and #s.player==0, "technical messages go only to GMs" • check check e.color==15, "GM diagnostics must be yellow" |
| file · - | — | check check s:phase()==6 and s.projection==1 and #s.rp==rpCount, "success reload does not replay victory or projection" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==1 and s:state()\[8\]=="1" and #s:actors()==40, "quest reload restores phase and confirmed deaths" |
| file · - | — | check check tonumber(s:state()\[3\])\<=tonumber(budget), "reload cannot reset the attempt budget" |
| file · - | — | check check s:state()\[8\]=="1", "reload retains duplicate-kill protection" • check check s:phase()==2, "reloaded wave advances only after remaining confirmed deaths" |
| file · - | — | world world • start • Depop • check check s:phase()==1, "a disappeared actor cannot be counted as killed" |
| file · - | — | check check s:phase()==5 and #s:actors()==0, "missing NPC causes cleanup and failure after grace" |
| file · - | — | check check s.updates\[GUARDIAN\]\<=64800000 and s.updates\[GUARDIAN\]\>64700000, "failure retains the 18-hour recovery window" |
| file · - | — | check check s:state()\[7\]==deadline and not s.points\[GUARDIAN\].npc, "early Guardian cannot bypass or extend cooldown" |
| file · - | — | check check s.points\[GUARDIAN\].enabled and s:state()\[7\]==deadline, "disabled Guardian spawnpoint is repaired without extending cooldown" |
| file · - | — | check check s:phase()==5 and s:state()\[7\]==deadline, "failure cooldown survives quest reload" |
| file · - | — | check check s:phase()==0 and s.points\[GUARDIAN\].npc, "cooldown expiry returns a native Guardian and readiness" |
| file · - | — | check check s:phase()==1 and s:state()\[2\]=="2", "next Guardian kill begins a fresh attempt" |
| file · - | — | check check s:state()\[8\]=="0", "old attempt death cannot count in the new attempt" |
| file · - | — | world world • start • Depop |
| file · - | — | check check s:phase()==1 and tonumber(s:state()\[3\])\<17500, "controller depop cannot stop supervision or deadline" |
| file · - | — | world world • start • Depop |
| file · - | — | check check not clone.valid, "replacement with copied tags is rejected by entity identity" • check check s:phase()==5, "replacement cannot rescue unconfirmed progress" |
| file · - | — | world world • start • check check s:phase()==5 and #s:actors()==0, "spawn failure rolls back the partial phase and schedules recovery" |
| file · - | — | world world • start • check check s:phase()==5, "missing Guardian spawnpoint fails safely" |
| file · - | — | check check s.points\[GUARDIAN\].enabled and s:state()\[7\]==untilTime, "restored Guardian spawnpoint resumes original recovery deadline" |
| file · - | — | world world • start • check check #s:warnings()==0, "first warning is not early" • check check #s:warnings()==1, "first warning fires at 45 minutes" |
| file · - | — | check check #s:warnings()==i, "six warnings follow the shared clock" |
| file · - | — | check check s:warnings()\[4\].text:find("Flame and Chaos answer to me!",1,true), "approved fourth warning retained" |
| file · - | — | check check s:warnings()\[6\].text:find("Soon the flames of Doomfire shall consume you!",1,true), "approved final warning retained" |
| file · - | — | check check s:phase()==5, "clock expires at 4h 51m 40s" • check check #s:warnings()==rpCount, "no warnings continue during cooldown" |
| file · - | — | world world • start |
| file · - | — | check check tonumber(s:state()\[3\])==combatBudget-7200 and #s:warnings()==3, "Fennin combat consumes budget and emits scheduled warnings" |
| file · - | — | check check s:phase()==4 and tonumber(s:state()\[3\])==beforeReload-6 and s:state()\[5\]=="0", "combat reload continues the same running clock" |
| file · - | — | check check tonumber(s:state()\[3\])==beforeReload-11, "leaving combat never extends the budget" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==4 and tonumber(s:state()\[3\])==tonumber(legacy\[3\])-61 and s:state()\[5\]=="0", "old paused saves migrate without stopping or resetting the clock" |
| file · - | — | world world • start |
| file · - | — | check check #s:warnings()==1 and s:state()\[5\]=="0", "army combat cannot pause warnings or event clock" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==5 and s:state()\[3\]=="0" and #s:actors()==0, "clock expiry fails and cleans up even during Fennin combat" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==5 and s.projection==0, "a killing blow at expiry cannot bypass the hard deadline before the watchdog runs" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==6 and s.projection==1, "a killing blow before the deadline still awards victory" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==6 and s.updates\[GUARDIAN\]==496800000, "projection error cannot replace successful reuse with short failure cooldown" |
| file · - | — | check check s:phase()==6, "durable final kill survives callback fault and reload" |
| file · - | — | world world {guild=1} • start • Depop • check check s:phase()==5, "Guild 1 failure initially records recovery" |
| file · - | — | check check s:phase()==0 and s.points\[GUARDIAN\].npc, "native Guild 1 quake Guardian supersedes old cooldown" |
| file · - | — | world world {guardian=false,nativeDelay=400000} |
| file · - | — | check check s:phase()==0 and s.points\[GUARDIAN\].deadline==oldDeadline and s.updates\[GUARDIAN\]==nil, "unknown native Guardian countdown is preserved" |
| file · - | — | world world {guardian=false,nativeDelay=400000} |
| file · - | — | check check s.points\[GUARDIAN\].deadline==oldDeadline and s.updates\[GUARDIAN\]==nil, "malformed state cannot shorten an unknown native cooldown" |
| file · - | — | world world • start |
| file · - | — | check check #s:warnings()==warningsBefore, "reload cannot repeat an already emitted warning" |
| file · - | — | world world • start |
| file · - | — | Depop |
| file · - | — | check check s:phase()==5, "zone restart cannot silently rebuild or skip an unverified army" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==1 and not s.points\[GUARDIAN\].enabled and s.updates\[GUARDIAN\]==nil, "duplicate Guardian death cannot rearm or restart active encounter" |
| file · - | — | check check first.x==-588 and first.y==-1621, "original Y/X spawn coordinates are preserved" |
| file · - | — | check check math.abs(first.h-329.0625\*0.7)\<0.00001, "original spawn heading conversion is preserved" |
| file · - | — | world world • start |
| file · - | — | Depop |
| file · - | — | check check s:phase()==5 and s.points\[GUARDIAN\].enabled, "interrupted zero-entity phase cannot strand a disabled Guardian" |
| file · - | — | check check s.updates\[GUARDIAN\]\<=64800000, "interrupted phase uses the existing failure recovery" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==6 and s:state()\[7\]==terminalUntil, "valid success header preserves full cooldown despite damaged phase records" |
| file · - | — | check check s.projection==1, "terminal recovery does not create duplicate projection" |
| file · - | — | world world • start • Depop |
| file · - | — | check check s:phase()==5, "missing Fennin still triggers failure recovery" |
| file · - | — | check check tonumber(s:state()\[3\])\<tonumber(missingBudget), "clock keeps running while missing Fennin is investigated" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==5 and #s:actors()==0, "missing elite spawnpoint recovers instead of leaving an incomplete final stage" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==1 and s:state()\[2\]=="1", "foreign Guardian cannot advance or reset the actual encounter" |
| file · - | — | world world {guild=1} |
| file · - | — | check check s:phase()==0 and s.points\[GUARDIAN\].npc, "fresh Guild 1 native Guardian remains admitted without a saved bucket" |
| file · - | — | check check not legacy.valid and s.updates\[GUARDIAN\]==nil, "legacy actors cannot convert a native Guild 1 quake into a failure cooldown" |
| file · - | — | world world • start |
| file · - | — | check check first.ID==0 and first:GetEntityVariable("fennin\_entity")==tostring(originalEntity), "death fixture matches cleared live ID with retained spawn tag" |
| file · - | — | check check s:state()\[8\]=="1", "zero-ID completed death is credited exactly once" |
| file · - | — | check check s:phase()==1, "a valid corpse-producing kill cannot trigger missing-NPC recovery" |
| file · - | — | check check s:state()\[8\]==beforeKills, "a different live entity with copied tags remains rejected" • Depop |
| file · - | — | world world {strictLists=true} • start • collectgarbage collectgarbage "collect" |
| file · - | — | check check s:phase()==1 and #s:actors()==41, "forced garbage collection cannot invalidate NPC list iteration or watchdog handles" |
| file · - | — | check check s:phase()==2 and #s:actors()==20, "phase transition survives borrowed-list lifetime stress" |
| file · - | — | Depop |
| file · - | — | check check s:phase()==5 and #s:actors()==0, "failure cleanup survives forced list garbage collection" |
| file · - | — | check check #s.gm\>0 and #s.player==0, "GM-only logging safely retains its client list owner" |

## Q05443

**flagger test fixture** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagger_test_fixture.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| entity:GetClientList · - | — | originalList originalList self |
| callback 23 · - | — | Enrich Enrich iterator(...) • iterator iterator ... |
| callback 36 · 37 | name ~= "projection\_eligibility" | originalRequire originalRequire name |
| callback 36 · - | — | loadstring loadstring source • setfenv setfenv chunk, env |
| callback 36 · - | — | chunk chunk |
| callback 42 · - | — | spawn spawn typ, grid, unused, x, y, z, heading, Enrich(killer), seconds • Enrich Enrich killer |

## Q05444

**flagging travel test** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| load · - | — | loadfile loadfile root.."/"..file • setfenv setfenv f, env • f f |
| entity:GetClientList · - | — | list list w.clients |
| entity:GetNPCList · - | — | list list values |
| eq.depop · - | — | Depop |
| eq.depop\_with\_timer · 58 | n.valid | Depop true |
| eq.depop\_all · 61 | n.typ==typ and n.valid | Depop |
| eq.unique\_spawn · - | — | spawn2 typ, ... |
| callback 76 · 77 | not w.modules\[name\] | load load 'lua\_modules/'..name..'.lua', w.env |
| w:loadNPC · 81 | files\[n.typ\] | load load files\[n.typ\], n.env |
| c:GetRaid · - | — | affiliation affiliation self, 'raid' |
| c:GetGroup · - | — | affiliation affiliation self, 'group' |
| w:player · - | — | load load 'bothunder/player.lua', env |
| file · - | — | world world |
| file · - | — | [L166 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L166) ready • check check not entrance.lastCast, 'Tylis prerequisite still required' |
| file · - | — | [L168 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L168) ready • check check not entrance.lastCast, 'Screaming Sphere still required before Keeper dies' |
| file · - | — | [L169 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L169) ready • check check entrance.lastCast\[1\]==1134, 'raid key holder still admits qualified alt' |
| file · - | — | check check not w:get(207318).valid, 'no freed Tylis before Keeper kill' |
| file · - | — | check check #w.respawns==1 and w.respawns\[1\].npc==entrance and w.respawns\[1\].at==keeperDiedAt, 'native Tylis cooldown starts at Keeper death' |
| file · - | — | check check copy.valid and copy~=entrance and copy.x==8 and copy.y==9 and copy.z==10 and copy.h==11 and copy.bodytype==1, 'temporary entrance retains earned location and targetability' |
| file · - | — | check check copy.vars.flagging\_travel\_fixed\_deadline==deadline and freed.vars.flagging\_travel\_fixed\_deadline==deadline, 'both Tylis copies share exactly thirty minutes from Keeper death' |
| file · - | — | check check not copy.vars.flagging\_travel\_final\_type and not freed.vars.flagging\_travel\_final\_type, 'Tylis has no final-flagger dependency' |
| file · - | — | [L179 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L179) ready • check check copy.lastCast and copy.lastCast\[1\]==1134, 'post-Keeper entrance admits preflagged alt without any sphere holder' |
| file · - | — | [L180 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L180) assist • check check copy.lastSay and copy.lastSay:find('Please tell me when you are ready',1,true), 'post-Keeper assist dialogue waives only the sphere' |
| file · - | — | [L182 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L182) ready • check check copy.lastCast and copy.lastCast\[2\]==solo.id, 'solo preflagged alt needs no sphere or credited raid for entry' |
| file · - | — | [L184 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L184) ready • check check not copy.lastCast and not unflagged.globals.tylis, 'post-Keeper sphere holder without preflag is refused' |
| file · - | — | [L185 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L185) assist • check check not copy.lastSay, 'assist dialogue still requires personal preflag' |
| file · - | — | [L186 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L186) ready • check check not copy.lastCast, 'missing both sphere and preflag is refused' |
| file · - | — | [L187 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L187) ready • check check copy.lastCast and copy.lastCast\[2\]==alt.id and copy.vars.flagging\_travel\_fixed\_deadline==deadline, 'reload preserves earned sphere waiver and original deadline' |
| file · - | — | check check copy.valid and freed.valid, 'both Tylis copies outlast the original ten-minute rescue window' |
| file · - | — | [L189 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L189) greeting • check check alt.globals.tylis=='2', 'rescue flag still upgrades the existing Tylis preflag' |
| file · - | — | [L190 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L190) greeting • check check pending.globals.cl\_keeper=='1' and not pending.globals.tylis, 'missing rescue prerequisite retains checklist behavior' |
| file · - | — | [L191 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L191) greeting • check check freed.vars.keeper\_flags==count, 'rescue count survives reload and repeat hail' |
| file · - | — | [L192 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L192) return, ready · request • check check freed.lastCast and freed.lastCast\[1\]==1136, 'rescued Tylis still provides return teleport' |
| file · - | — | check check projection.vars.flagger\_v1\_expires==tostring(w.now+1800), 'Saryrn has its own thirty-minute eligibility window' |
| file · - | — | check check w.timers\[projection.id..':depop'\].ms==1800000, 'Saryrn projection timer is thirty minutes' |
| file · - | — | check check copy.vars.flagging\_travel\_fixed\_deadline==deadline and freed.vars.flagging\_travel\_fixed\_deadline==deadline, 'Saryrn spawning does not extend either Tylis deadline' |
| file · - | — | [L198 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L198) ready • check check copy.lastCast and copy.lastCast\[2\]==late.id, 'late alt without sphere can enter during remaining Keeper window' |
| file · - | — | [L199 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L199) ready • check check not copy.lastCast, 'Saryrn projection does not waive Tylis preflag' |
| file · - | — | [L200 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L200) greeting • check check alt.globals.saryrn=='1', 'credited raid alt with prerequisites earns Saryrn flag' |
| file · - | — | [L201 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L201) greeting • check check pending.globals.cl\_saryrn=='1' and not pending.globals.saryrn, 'Saryrn prerequisite retains checklist behavior' |
| file · - | — | [L202 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L202) greeting • check check not stranger.globals.saryrn and not stranger.globals.cl\_saryrn, 'unrelated raid cannot claim Saryrn' |
| file · - | — | [L203 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L203) greeting • SetEntityVariable 'keeper\_flags', '73' • check check capped.globals.tylis=='1', 'existing rescue allowance remains capped after reload' |
| file · - | — | [L204 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L204) ready |
| file · - | — | check check copy.valid and freed.valid and copy.lastCast and copy.vars.flagging\_travel\_fixed\_deadline==deadline, 'both copies remain usable at Keeper plus 29m59s without extending on reload' |
| file · - | — | [L206 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L206) ready • [L206 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L206) return, ready · request |
| file · - | — | check check not copy.valid and not freed.valid and not copy.lastCast and not freed.lastCast, 'both Tylis routes expire at Keeper plus thirty minutes' |
| file · - | — | check check projection.valid, 'Saryrn projection remains alive after the independent Tylis window ends' |
| file · - | — | [L209 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L209) ready • check check not copy.lastCast, 'sphere cannot reopen expired temporary entrance' |
| file · - | — | check check #w.respawns==1, 'temporary cleanup does not restart native Tylis cooldown' |
| file · - | — | [L211 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L211) greeting • check check late.globals.saryrn=='1', 'Saryrn reward remains usable after Tylis depops' |
| file · - | — | check check not projection.valid, 'Saryrn projection ends thirty minutes after its own spawn' |
| file · - | — | world world |
| file · - | — | check check copy.valid and freed.valid, 'Keeper-only rescue window remains open at 29m59s' |
| file · - | — | check check not copy.valid and not freed.valid, 'both copies expire without Saryrn ever spawning' |
| file · - | — | world world |
| file · - | — | [L220 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L220) ready • Depop |
| file · - | — | check check copy.valid and freed.valid and copy.lastCast, 'removing Saryrn projection does not close Tylis travel' |
| file · - | — | check check copy.vars.flagging\_travel\_fixed\_deadline==deadline and freed.vars.flagging\_travel\_fixed\_deadline==deadline, 'replacement Saryrn projection does not restart rescue window' |
| file · - | — | check check copy.vars.flagging\_travel\_fixed\_deadline==deadline, 'repeated setup cannot extend a fixed window' |
| file · - | — | check check not copy.valid and not freed.valid, 'projection replacement and repeated setup still expire at original Keeper deadline' |
| file · - | — | world world |
| file · - | — | [L228 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L228) ready • check check not entrance.lastCast, 'fresh zone does not inherit a previous Keeper sphere waiver' |
| file · - | — | [L229 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L229) ready • check check not entrance.lastCast, 'projection alone cannot unlock entrance without Keeper death' |
| file · - | — | [L230 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L230) ready • check check entrance.lastCast and entrance.lastCast\[1\]==1134, 'ordinary entrance still accepts preflag plus personal sphere' |
| file · - | — | world world |
| file · - | — | check check freed.vars.flagging\_travel\_fixed\_deadline==deadline, 'spawn fallback cannot extend Keeper-supplied shared deadline' |
| file · - | — | check check not freed.valid, 'fixed fallback deadline is respected' |
| file · - | — | world world |
| file · - | — | check check not w:get(209156).valid and not w:get(209157).valid and not w:get(209158).valid, 'tower route absent before prerequisite kills' |
| file · - | — | check check lower.valid and not w:get(209157).valid, 'Evynd opens only his own travel stage' |
| file · - | — | [L242 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L242) transport • check check alt.lastMove\[4\]==1729, 'lower Askr transports to Emmerik floor' |
| file · - | — | check check lower.valid and upper.valid, 'Emmerik leaves lower Askr available' |
| file · - | — | [L244 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L244) storm • check check vortex.valid, 'upper Askr still requires dialogue to create vortex' |
| file · - | — | check check lower.valid and upper.valid and vortex.valid, 'tower route survives a long encounter before Karana' |
| file · - | — | check check lower.valid and upper.valid and vortex.valid, 'Askr and vortex must survive Karana event\_spawn before entity-list registration' |
| file · - | — | check check karana.valid and lower.vars.flagging\_travel\_deadline==tostring(w.now+1200), 'Karana starts twenty-minute travel window' |
| file · - | — | check check w.timers\[karana.id..':depop'\].ms==1200000, 'Karana despawn matches the twenty-minute travel deadline' |
| file · - | — | [L250 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L250) transport • check check lower.valid and alt.lastMove and alt.lastMove\[4\]==1729, 'late alt can use lower Askr immediately after Karana spawns' |
| file · - | — | [L251 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L251) Fallen, follow, path • check check alt.globals.karana=='4', 'late raid alt can still earn Karana flag' |
| file · - | — | [L252 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L252) Fallen, follow, path • check check noquest.globals.cl\_karana=='1' and not noquest.globals.karana, 'Karana quest prerequisite preserved' |
| file · - | — | [L254 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L254) Fallen, follow, path |
| file · - | — | check check #w.messages==messagesBeforeRepeat, 'repeated Karana checklist requests do not grant more flags during travel window' |
| file · - | — | [L256 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L256) Fallen, follow, path |
| file · - | — | check check nextAlt.globals.karana=='4', 'another eligible alt still flags after one character repeats Karana dialogue one hundred times' |
| file · - | — | [L258 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L258) Fallen, follow, path • check check stranger.globals.karana=='3', 'unrelated raid still cannot earn Karana flag' |
| file · - | — | check check not alt.lastMove, 'tower key requirement not removed' |
| file · - | — | check check alt.lastMove and alt.lastMove\[4\]==1270, 'original keyed raid tower admission still works' |
| file · - | — | [L263 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L263) storm • Depop |
| file · - | — | check check vortex.vars.flagging\_travel\_deadline==karana.vars.flagging\_travel\_deadline, 'late-created vortex inherits only remaining five minutes' |
| file · - | — | check check alt.lastMove\[4\]==2251, 'merchant event works with real API type ID, without player' |
| file · - | — | [L266 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L266) storm • check check upper.valid and lower.valid and vortex.valid, 'entire route available at 19m59s' |
| file · - | — | [L268 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L268) transport • [L268 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/flagging_travel_test.lua#L268) storm |
| file · - | — | check check not alt.lastMove and not lower.valid and not upper.valid and not vortex.valid and not karana.valid, 'all tower transport closes with Karana' |
| file · - | — | world world |
| file · - | — | Depop • check check not lower.valid, 'removed final flagger cleans up its route' |
| file · - | — | world world • check check not fresh:get(209156).valid, 'new zone has no persistent route bypass' |
| file · - | — | check check w.env.require('flagging\_travel').CanUse(nil)==false, 'missing merchant is rejected safely' |

## Q05445

**grimror alternate access test** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/grimror_alternate_access_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 26 · - | — | setfenv setfenv assert(loadfile("lua\_modules/"..name..".lua")), env • loadfile loadfile "lua\_modules/"..name..".lua" |
| world · - | — | setfenv setfenv assert(loadfile("podisease/Grimror\_Plaguebringer.lua")), env • loadfile loadfile "podisease/Grimror\_Plaguebringer.lua" |
| file · - | — | [L38 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/grimror_alternate_access_test.lua#L38) greeting • world world true • check check w.messages\[1\]:find("\[stuffs:stuff\]",1,true), "enabled hail exposes next dialogue step" |
| file · - | — | [L39 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/grimror_alternate_access_test.lua#L39) variable • check check #w.messages\>n, "dialogue path responds: "..phrase |
| file · - | — | check check #w.rewards==1 and w.rewards\[1\].itemid==9294, "four components still award bracer" |
| file · - | — | check check w.keys\[9294\] and w.flags\[200\] and w.writes==2, "completion immediately registers alternate Crypt access" |
| file · - | — | check check not w.flags\[207\] and not w.flags\[219\], "no unrelated zones granted" |
| file · - | — | check check w.writes==writes, "repeated completion does not duplicate access writes" |
| file · - | — | world world true |
| file · - | — | check check #w.rewards==0 and w.writes==0, "incomplete hand-in never grants access" |
| file · - | — | [L48 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/grimror_alternate_access_test.lua#L48) greeting • world world false • check check w.messages\[1\]:find("come back",1,true), "disabled alternate quest remains unavailable" |
| file · - | — | check check w.writes==0 and #w.rewards==0 and #w.returned==4, "disabled quest returns all components" |
| file · - | — | world world true • check check #w.returned==1 and w.returned\[1\]==1234 and w.writes==0, "unrelated item returned" |

## Q05446

**karana claims test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/karana_claims_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| world · - | — | loadstring loadstring source • setfenv setfenv chunk, env • chunk chunk |
| w:remaining · - | — | check check c.q.karana=="4", "eligible character "..id.." denied a remaining claim" |
| file · - | — | world world |
| file · - | — | check check c.q.cl\_karana=="1" and #w.writes==1, "pending repeated requests must grant only once" |
| file · - | — | check check extra.q.karana=="3", "72-claim limit must remain enforced" |
| file · - | — | world world |
| file · - | — | check check #w.writes==0, "pre-existing checklist must consume no claim" |
| file · - | — | world world |
| file · - | — | check check c.q.karana=="4" and not c.q.cl\_karana and #w.writes==1, "ready prerequisite must still upgrade and clear pending flag once" |
| file · - | — | world world • check check #w.writes==0, "completed progression must not get a new checklist" |
| file · - | — | check check #w.writes==0, "completed Karana flag must not be awarded again" |
| file · - | — | check check outsider.q.karana=="3", "unrelated raid must remain ineligible" |

## Q05447

**library mounted teleport test** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/library_mounted_teleport_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | loadfile loadfile root .. "/poknowledge/" .. case.file |
| file · - | — | setfenv setfenv chunk, env • chunk chunk |
| file · - | — | [L26 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/library_mounted_teleport_test.lua#L26) variable |
| file · - | — | check check #client.moves==0, case.name .. " must not move a mounted player" |
| file · - | — | check check #client.messages==1 and client.messages\[1\]:find("horse",1,true), case.name .. " explains dismount requirement privately" |
| file · - | — | check check client.messages\[1\]:find("\["..case.word:upper().."\]",1,true), case.name .. " gives the retry keyword" |
| file · - | — | check check client.messages\[1\]:find(case.name..' says, "',1,true)==1, case.name .. " preserves private NPC reply format" |
| file · - | — | [L31 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/library_mounted_teleport_test.lua#L31) greeting |
| file · - | — | check check #client.messages\>0 and #client.moves==0, case.name .. " still responds to mounted hails without moving" |
| file · - | — | [L33 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/library_mounted_teleport_test.lua#L33) variable |
| file · - | — | check check #client.messages==1 and #client.moves==0, case.name .. " still explains the opposite direction" |
| file · - | — | [L35 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/library_mounted_teleport_test.lua#L35) variable |
| file · - | — | check check #client.moves==1, case.name .. " allows the retry after dismount" |
| file · - | — | check check client.moves\[1\]\[i\]==value, case.name .. " preserves destination component "..i |
| file · - | — | [L40 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/library_mounted_teleport_test.lua#L40) variable |
| file · - | — | check check #client.moves==1 and #client.messages==0, case.name .. " still ignores distant requests" |

## Q05448

**maze routing test** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/maze_routing_test.lua)

**Inputs** · true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 7 · - | — | collectgarbage collectgarbage "collect" |
| callback 7 · - | — | nextEntry nextEntry ... |
| el:GetClientList · - | — | guardedList guardedList {entries=function()i=i+1;return w.clients\[i\]end} |
| w:load · - | — | loadstring loadstring source • setfenv setfenv f, env • f f |
| file · - | — | test test '24 raid members in four groups all enter the same maze', callback |
| callback 90 · - | — | world world • maze1 maze1 w |
| file · - | — | test test 'duplicate ready calls before packet completion consume no extra seats or moves', callback |
| callback 93 · - | — | world world 24, true |
| callback 93 · - | — | maze1 maze1 w |
| file · - | — | test test 'first group starting early cannot redirect the other 18 raid members', callback |
| callback 97 · - | — | world world |
| file · - | — | test test 'group leaders cannot start while admitted companions are still arriving', callback |
| callback 101 · - | — | world world 24, true |
| file · - | — | test test 'a governor check before arrival retains the raid reservation', callback |
| callback 105 · - | — | world world 24, true |
| callback 105 · - | — | maze1 maze1 w |
| file · - | — | test test 'uncompleted requests expire without permanently reserving an empty maze', callback |
| callback 109 · - | — | world world 24, true |
| file · - | — | test test 'reload restores reservations while members are in transit', callback |
| callback 113 · - | — | world world 24, true |
| callback 113 · - | — | maze1 maze1 w |
| file · - | — | test test 'reload after first group arrives does not send later groups to another maze', callback |
| callback 117 · - | — | world world • maze1 maze1 w |
| file · - | — | test test 'reload preserves sealed state and denies late entry', callback |
| callback 120 · - | — | world world |
| file · - | — | test test '48 and 72 member raids can still fill separate 24-player mazes', callback |
| callback 123 · - | — | world world count |
| file · - | — | test test 'separate raids do not share ownership', callback |
| callback 129 · - | — | world world |
| file · - | — | test test 'non-raid groups may share a staging maze without double counting', callback |
| callback 133 · - | — | world world • maze1 maze1 w |
| file · - | — | test test 'ungrouped raid members port individually rather than all ungrouped members', callback |
| callback 136 · - | — | world world |
| file · - | — | test test 're-entry before sealing does not accumulate old seats', callback |
| callback 139 · - | — | world world |
| callback 139 · - | — | maze1 maze1 w |
| file · - | — | test test 'players cannot start a room where they were not admitted', callback |
| callback 144 · - | — | world world |
| file · - | — | test test 'missing inside Thelin prevents porting into an empty broken maze', callback |
| callback 147 · - | — | world world |
| file · - | — | test test 'five-minute staging deadline survives reload without resetting', callback |
| callback 150 · - | — | world world |
| file · - | — | test test 'an admitted GM can test alone without governor clearing the room', callback |
| callback 154 · - | — | world world 1 |
| file · - | — | test test 'ordinary players never receive technical routing diagnostics', callback |
| callback 157 · - | — | world world |
| file · - | — | test test 'legacy occupied rooms retain the raid and refuse to redirect late groups', callback |
| callback 161 · - | — | world world |
| file · - | — | test test 'characters already reserved in conflicting rooms cannot be combined and split again', callback |
| callback 166 · - | — | world world 24, true |
| file · - | — | test test 'red RP cues reach only the participants of the matching maze', callback |
| callback 172 · - | — | world world |
| file · - | — | test test 'dagger and final-guardian milestones emit red RP and preserve spawns', callback |
| callback 176 · - | — | world world 6 |
| callback 176 · - | — | [L179 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/maze_routing_test.lua#L179) Thelin, recovers, dagger, hilt • [L179 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/maze_routing_test.lua#L179) guardian, last |
| file · - | — | test test 'success and Thelin death have red cues without exposing technical logs', callback |
| callback 183 · - | — | world world 6 |
| callback 183 · - | — | world world 6 |

## Q05449

**mud ring recovery test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/mud_ring_recovery_test.lua)

**Inputs** · true \| Ring has reset; / true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| w:dispatch · 15 | cb | cb cb e |
| callback 65 · - | — | check check group=="MudRing", "registrations remain MudRing-owned" |
| callback 72 · - | — | Depop |
| callback 73 · 73 | owner and owner.Depop | Depop |
| callback 74 · - | — | Depop |
| callback 83 · - | — | setfenv setfenv assert(loadfile(root.."/lua\_modules/"..name..".lua")), env • loadfile loadfile root.."/lua\_modules/"..name..".lua" |
| callback 86 · - | — | announce announce count, total, halfText, nearText |
| w:load · - | — | setfenv setfenv assert(loadstring(source)), env • loadstring loadstring source |
| w:cooldown · - | — | check check r.ms==ms, "cooldown duration unchanged" |
| w:cooldown · - | — | check check self.points\[id\].enabled, "trigger re-enabled" |
| w:cooldown · - | — | check check count==16, "exactly sixteen trigger spawnpoints updated" |
| file · - | — | world world • start • check check boss and boss.body==11, "Lurker initially protected" |
| file · - | — | check check w:checkpointCount(8,16)==1 and w:checkpointCount(15,16)==1, "opening blue wave announces its midpoint and near-completion once" |
| file · - | — | check check #reds==16 and #w:list(RUNNER)==64, "sixteen red kills create normal64-runner animation" |
| file · - | — | check check w:checkpointCount(8,16)==2 and w:checkpointCount(15,16)==2, "red wave has independent midpoint and near-completion checkpoints" |
| file · - | — | check check w:rpCount("The Sludge Lurker heaves free")==0, "red completion RP waits for actual Lurker activation" |
| file · - | — | check check boss.body==24 and boss.abilities\[35\]==0, "normal arrivals unlock immediately" |
| file · - | — | check check w:rpCount("The Sludge Lurker heaves free")==1, "normal arrivals announce Lurker activation once" |
| file · - | — | check check w:checkpointCount(8,16)==2 and w:checkpointCount(15,16)==2 and w:rpCount("The Sludge Lurker heaves free")==1, "duplicate red deaths and runner arrivals do not repeat progress RP" |
| file · - | — | check check #w.signals==0, "activation does not depend on queued signal" • check check #w:list(RUNNER)==0, "runners cleaned after activation" |
| file · - | — | world world • start |
| file · - | — | check check boss.body==11, "no early fallback before grace" |
| file · - | — | check check boss.body==24 and #w:list(RUNNER)==0, "missing/stuck runner fallback unlocks and cleans animation" |
| file · - | — | check check #w.writes==0, "fallback does not award loot cooldown or clear event" |
| file · - | — | check check w:rpCount("The Sludge Lurker heaves free")==1, "runner recovery announces the actual phase advance without reset RP" |
| file · - | — | world world • start |
| file · - | — | check check boss.body==11, "duplicate arrivals cannot bypass living sixteenth red" |
| file · - | — | check check boss.body==11, "duplicate red deaths cannot forge completion" |
| file · - | — | check check boss.body==24, "last genuine kill allows fallback" |
| file · - | — | world world • start • Depop |
| file · - | — | check check not boss.valid and #w:list(RUNNER)==0, "missing required red fails instead of unlocking" |
| file · - | — | check check w:rpCount("The Sludge Lurker heaves free")==0, "missing red never announces a completed red wave" |
| file · - | — | check check #w.writes==writes, "failure is idempotent and never extends cooldown" |
| file · - | — | start • check check boss.body==11 and #w:list(RED)==16, "old generation cannot advance retry" • check check boss.body==24, "new attempt starts with clean counters" |
| file · - | — | world world • start • check check not w:one(LURKER)and #w:list(RED)==0, "failed required spawn cleans attempt" |
| file · - | — | check check w:rpCount("a great mound of sludge swells")==0, "failed required opening spawn cannot announce a completed transition" |
| file · - | — | world world • start • Depop • check check not boss.valid, "missing timeout controller cannot leave a permanent event" |
| file · - | — | world world • start • check check not boss.valid, "original98-minute timeout cleans event" |
| file · - | — | world world • start • check check not boss.valid and #w:list(RUNNER)==0, "reload of active event safely retries instead of granting progress" |
| file · - | — | world world • start |
| file · - | — | check check #w:list(218358)==10, "Lurker split still produces10 mudlets" |
| file · - | — | check check boss and boss.hp==100-i\*20, "Lurker returns at next HP stage" |
| file · - | — | check check w:checkpointCount(5,10)==i and w:checkpointCount(9,10)==i, "each fresh mudlet wave announces both milestones once despite duplicate deaths" |
| file · - | — | check check w:rpCount("The final mudlet splatters across the ground.")==i, "each completed mudlet wave announces its actual return once" |
| file · - | — | check check #w:list(218359)==4, "Lurker death still produces4 gorgers" |
| file · - | — | check check final~=nil, "normal loot boss still requires gorger kills" |
| file · - | — | check check w:checkpointCount(2,4)==1 and w:checkpointCount(4,4)==0, "four-gorger wave announces midpoint without a duplicate 90-percent completion message" |
| file · - | — | check check #w:list(CONTROL)==0 and #w:list(218361)==0, "success cleans controller and leftover adds" |
| file · - | — | check check #w.writes==writes, "duplicate final death cannot extend success cooldown" |
| file · - | — | check check #w.signals==1 and w.signals\[1\]\[1\]==218393 and w.signals\[1\]\[2\]==2, "only normal victory signals Arbitor" |
| file · - | — | check check victory.text:find("trial of the Mud Ring is complete",1,true) and victory.writes==16 and victory.signals==1, "victory RP follows saved success cooldown and Arbitor credit" |
| file · - | — | check check w:rpCount("trial of the Mud Ring is complete")==1, "duplicate final death cannot repeat victory RP" |
| file · - | — | world world • check check #w:list(RED)==1 and not w:one(LURKER), "duplicate blue death cannot create another required red" |
| unlocked · - | — | world world • start |
| gorgers · - | — | unlocked unlocked |
| gorgers · - | — | split split w, boss |
| missing\_retry · - | — | check check not w:one(CONTROL) and not w:one(LURKER), "missing required mob cleans encounter" |
| missing\_retry · - | — | check check #w.signals==0, "failure never awards Arbitor progression" |
| file · - | — | unlocked unlocked • Depop • missing\_retry missing\_retry w |
| file · - | — | unlocked unlocked • split split w, boss • Depop |
| file · - | — | check check not w:one(LURKER), "nine kills plus missing mudlet cannot advance" • missing\_retry missing\_retry w |
| file · - | — | check check w:checkpointCount(5,10)==1 and w:checkpointCount(9,10)==1 and w:rpCount("The final mudlet splatters across the ground.")==0, "missing mudlet preserves genuine kill milestones but never emits completion" |
| file · - | — | unlocked unlocked • split split w, boss |
| file · - | — | check check #w:list(LURKER)==1, "all ten confirmed kills produce one lurker" |
| file · - | — | check check #w:list(LURKER)==1, "duplicate mudlet death cannot duplicate lurker" |
| file · - | — | check check #w:list(218358)==0, "stale lurker HP event ignored" |
| file · - | — | unlocked unlocked • split split w, boss |
| file · - | — | check check paused, "mudlet combat handler is registered and pauses its idle timer" |
| file · - | — | check check not w:one(218358), "expired required mudlet cleans entire wave for retry" |
| file · - | — | unlocked unlocked |
| file · - | — | check check not w:one(LURKER) and not w:one(218358), "failed mudlet spawn cleanly retries" |
| file · - | — | unlocked unlocked • split split w, boss |
| file · - | — | check check not w:one(LURKER), "failed reformed lurker cleanly retries" |
| file · - | — | check check w:rpCount("The final mudlet splatters across the ground.")==0, "failed reformed Lurker never announces successful phase completion" |
| file · - | — | gorgers gorgers • Depop |
| file · - | — | check check not w:one(218365), "three kills plus missing gorger cannot advance" • missing\_retry missing\_retry w |
| file · - | — | gorgers gorgers |
| file · - | — | check check #w:list(218365)==1, "four confirmed gorgers produce one final boss" |
| file · - | — | check check #w:list(218365)==1, "duplicate gorger death cannot duplicate final boss" |
| file · - | — | Depop • missing\_retry missing\_retry w |
| file · - | — | unlocked unlocked • split split w, boss |
| file · - | — | check check not w:one(218359), "failed gorger spawn cleanly retries" |
| file · - | — | gorgers gorgers |
| file · - | — | check check not w:one(218365), "failed final spawn cleanly retries" |
| file · - | — | check check w:rpCount("The last filth gorger bursts,")==0, "failed final spawn never announces successful gorger transition" |
| file · - | — | unlocked unlocked |
| file · - | — | check check not w:one(218359), "premature lurker death cannot bypass split waves" |
| file · - | — | unlocked unlocked |
| file · - | — | check check #w.writes==0 and #w.signals==0, "untracked final death cannot award progression" |
| opening · - | — | world world |
| file · - | — | world world • check check #w.writes==0, "idle zone does not start a retry or shorten a saved lockout" |
| file · - | — | opening opening 15 • check check #w.writes==0, "incomplete opening wave gets disappearance grace" |
| file · - | — | check check not w:one(LURKER), "fifteen native kills cannot start Lurker" |
| file · - | — | check check #w.signals==0, "incomplete opening wave grants no completion" |
| file · - | — | opening opening • Depop |
| file · - | — | check check not w:one(CONTROL), "missing native blue never starts encounter controller" • missing\_retry missing\_retry w |
| file · - | — | opening opening • Depop |
| file · - | — | check check not w:one(LURKER), "replacement at same spawn point cannot substitute for missing kill" • missing\_retry missing\_retry w |
| file · - | — | check check #w.writes==saved and not w:one(RED), "late cleaned blue callback cannot restart or extend retry" |
| file · - | — | opening opening 15 |
| file · - | — | check check #w:list(RED)==0, "foreign blue cannot start the ring" • missing\_retry missing\_retry w |
| file · - | — | opening opening • Depop • missing\_retry missing\_retry w |
| file · - | — | opening opening |
| file · - | — | check check #w:list(RED)==0 and #w:list(BLUE)==0, "partial opening red expiry cleans the whole attempt" |
| file · - | — | opening opening |
| file · - | — | check check not w:one(RED), "reload of partial opening retries cleanly" |
| file · - | — | opening opening • Depop |
| file · - | — | check check #w:list(BLUE)==0, "reload recovers tagged opening blues even when every red is already gone" |
| file · - | — | opening opening |
| file · - | — | check check #w.writes==0 and not w:one(CONTROL), "opening phase does not start the 98-minute red-wave deadline early" |
| file · - | — | check check controller~=nil, "sixteen native kills still start normal encounter" |
| file · - | — | check check #w.writes==0, "full 98-minute event budget starts after opening wave" |
| file · - | — | check check w.logs\[#w.logs\]:find("Blue kills: 16/16",1,true), "failure debug retains completed blue-wave credit" |
| file · - | — | gorgers gorgers |
| file · - | — | check check final~=nil, "deferred cleanup test reaches either final boss" |
| file · - | — | check check final.valid and final.pending\_depop and add.pending\_depop, "failure marks final and existing adds for deferred removal" |
| file · - | — | check check w.timers\[tostring(final).."drophate"\]==dropTimer, "late combat cannot restart final boss timers after cleanup" |
| file · - | — | check check w.nextid==afterFailure, "late callbacks cannot spawn any mobs after failure cleanup" |
| file · - | — | check check #w.writes==failureWrites and #w.signals==0 and #w.rp==failureRp, "late callbacks cannot extend retry, award credit, or announce progress" |
| file · - | — | check check #w:list(typ)==0, "failed Mud trial leaves no live ring mobs after deferred removal" |
| file · - | — | check check #w:list(218361)==0 and #w.writes==failureWrites, "idle watchdog cannot recreate adds or extend retry" |
| file · - | — | opening opening |
| file · - | — | check check w.nextid==beforeSpawn+1, "opening red spawn failure cannot create later trial mobs" |
| file · - | — | check check #w:list(BLUE)==0 and #w:list(RED)==0, "nested opening spawn failure washes out both waves" |
| file · - | — | unlocked unlocked |
| file · - | — | check check w.nextid==beforeSpawn+1, "nested mudlet spawn failure stops the ten-mob loop immediately" |
| file · - | — | check check #w:list(218358)==0 and not w:one(LURKER) and not w:one(CONTROL), "nested mudlet failure leaves no trial mobs" |
| file · - | — | check check #w.signals==0 and w:rpCount("The Sludge Lurker ruptures in a heavy splash,")==0, "nested spawn failure grants no progress or transition RP" |
| file · - | — | world world • start |
| file · - | — | check check w.nextid==beforeSpawn+1, "runner callback failure stops the four-runner spawn loop immediately" |
| file · - | — | check check failedRunner and failedRunner.pending\_depop, "runner missed by nested cleanup is explicitly marked for removal" |
| file · - | — | check check #w:list(typ)==0, "runner callback failure washes out every live trial mob" |
| file · - | — | check check #w.signals==0 and w:rpCount("The Sludge Lurker heaves free")==0, "failed runner callback grants no phase advance or progression" |

## Q05450

**pok library teleports test** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/pok_library_teleports_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| npc · - | — | client client x, y, z |
| file · - | — | loadfile loadfile root .. "/poknowledge/" .. d.file .. ".lua" |
| file · - | — | setfenv setfenv chunk, environment |
| file · - | — | chunk chunk |
| file · - | — | npc npc d.x, d.y, d.z |
| file · - | — | client client d.x, d.y, d.z |
| file · - | — | client client d.x, d.y-8, d.z |
| file · - | — | [L57 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/pok_library_teleports_test.lua#L57) variable |
| file · - | — | check check #c.moves==1, d.name .. " exact command must teleport once" |
| file · - | — | check check c.moves\[1\]\[i\]==value, d.name .. " wrong destination component " .. i |
| file · - | — | check check #c.messages==1, "travel reply must be private and singular" |
| file · - | — | client client d.x, d.y, d.z |
| file · - | — | [L66 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/pok_library_teleports_test.lua#L66) variable |
| file · - | — | check check #c.moves==0 and #c.messages\>0, "dialogue must not move player" |
| file · - | — | check check line:sub(1,#d.name+8)==d.name .. ' says, "' and line:sub(-1)=='"', "private quoted prefix" |
| file · - | — | check check not line:find("\\018",1,true), "no clickable saylink payload" |
| file · - | — | [L73 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/pok_library_teleports_test.lua#L73) down |
| file · - | — | client client d.x, d.y, d.z |
| file · - | — | [L75 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/pok_library_teleports_test.lua#L75) variable |
| file · - | — | check check #c.moves==0, "substring must not activate teleport" |
| file · - | — | client client unpack(position) |
| file · - | — | [L80 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/pok_library_teleports_test.lua#L80) variable |
| file · - | — | check check #c.moves==0 and #c.messages==0, "distant or other-floor interaction must be ignored" |
| file · - | — | client client d.x, d.y, d.z |
| file · - | — | check check #c.returned==1 and c.returned\[1\]\[1\]==29132 and c.returned\[1\]\[2\]==3 and c.returned\[1\]\[4\]==true, "return the full original item stack" |
| file · - | — | check check c.coins\[1\]==4 and c.coins\[2\]==3 and c.coins\[3\]==2 and c.coins\[4\]==1, "return all coins" |
| file · - | — | check check #c.messages==1 and #c.moves==0, "trade produces only a private acknowledgement" |
| file · - | — | check check #bystander.messages==0 and #bystander.moves==0, "bystander must not receive messages or move" |
| file · - | — | client client 949, 17, 3.4 |
| file · - | — | loadfile loadfile root .. "/poknowledge/" .. d.file .. ".lua" |
| file · - | — | setfenv setfenv chunk, env • chunk chunk |
| file · - | — | npc npc d.x, d.y, d.z |
| file · - | — | check check #c.moves==2 and c.x==949 and c.y==17 and c.z==3.4, "round trip returns to supplied downstairs landing" |

## Q05451

**pok spell turnins** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/pok_spell_turnins.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/pok_spell_turnins.lua#L2-L47) \[k / id / slot / i / 'item'..i / 1 / 2 / 'pop\_spell\_pending:'..character\] · 1, 8, 4000000000, 0, Size, 22, 21, Audit, Message, 29, Claim, Say, Emote, Elementalist · request, directions, gratitude, greeting, trade |
| boot · - | — | loadstring loadstring setup |
| boot · - | — | loadfile loadfile root..'/poknowledge/'..name |
| file · - | — | boot boot name |
| file · - | — | event\_with event\_with {{id,1}} • event\_trade event\_trade e |
| file · - | — | pending pending |
| file · - | — | event\_say event\_say e |
| file · - | — | boot boot name |
| file · - | — | event\_with event\_with {{id,1}} • event\_trade event\_trade e |
| file · - | — | pending pending |
| file · - | — | event\_say event\_say e • event\_say event\_say e |
| file · - | — | pending pending |
| file · - | — | boot boot name |
| file · - | — | event\_with event\_with {{id,1}} • event\_trade event\_trade e |
| file · - | — | pending pending |
| file · - | — | event\_say event\_say e |
| file · - | — | raw\_pending raw\_pending |
| file · - | — | boot boot name |
| file · - | — | event\_with event\_with {{id,20}} • event\_trade event\_trade e |
| file · - | — | pending pending |
| file · - | — | event\_say event\_say e |
| file · - | — | pending pending |
| file · - | — | boot boot name • event\_with event\_with {{29112,1},{29131,1},{29132,1}} • event\_trade event\_trade e |
| file · - | — | event\_say event\_say e • event\_say event\_say e |
| file · - | — | pending pending |
| file · - | — | boot boot name • event\_with event\_with {{29132,20}} |
| file · - | — | pending pending |
| file · - | — | event\_say event\_say e • pending pending |
| file · - | — | boot boot name • loadstring loadstring fault • event\_with event\_with {{29112,1}} |
| file · - | — | event\_say event\_say e • event\_say event\_say e |
| file · - | — | boot boot name • event\_with event\_with {{29112,2}} |
| file · - | — | event\_trade event\_trade e • pending pending |
| file · - | — | pending pending |
| file · - | — | boot boot name • event\_with event\_with {{29112,1}} |

## Q05452

**pop internal access test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/pop_internal_access_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reset · - | — | person person "Visitor" |
| reset · - | — | person person "Member" .. i |
| script · - | — | setfenv setfenv assert(loadfile(path)), env • loadfile loadfile path |
| file · - | — | reset reset gate, size, required, pct |
| file · - | — | check check access.CanRaidWill(visitor, gate), gate .. " threshold denied" |
| file · - | — | reset reset gate, size, required - 1, pct |
| file · - | — | check check not access.CanRaidWill(visitor, gate), gate .. " under threshold admitted" |
| file · - | — | reset reset gate |
| file · - | — | check check not access.CanRaidWill(visitor, gate), gate .. " disabled access admitted" |
| file · - | — | reset reset gate |
| file · - | — | check check not access.CanRaidWill(visitor, gate), gate .. " absent member counted" |
| file · - | — | reset reset gate |
| file · - | — | check check not access.CanRaidWill(visitor, gate), gate .. " nonraid admitted" |
| file · - | — | reset reset gate |
| file · - | — | check check not access.CanRaidWill(visitor, "invalid"), "unknown gate admitted" |
| file · - | — | script script "codecay/player.lua" |
| file · - | — | reset reset "crypt" • door door 7 |
| file · - | — | check check visitor.move and visitor.move\[1\] == 200 and removed, "borrowed crypt entry failed" |
| file · - | — | check check writes == 0 and not visitor.flags.bertox\_key, "crypt granted personal flag" |
| file · - | — | reset reset "crypt", 40, 33 • door door 7 |
| file · - | — | check check visitor.moves == 0, "crypt ratio bypass" |
| file · - | — | reset reset "crypt" |
| file · - | — | door door 7 |
| file · - | — | check check visitor.moves == 1, "normal crypt flag changed" |
| file · - | — | reset reset "crypt" • door door 6 |
| file · - | — | check check visitor.moves == 0, "unrelated crypt door changed" |
| file · - | — | script script "pojustice/player.lua" |
| file · - | — | script script "pojustice/The\_Tribunal.lua" |
| file · - | — | reset reset "seventh" • door door id |
| file · - | — | check check not timers.seventh, "ordinary trial portal redirected" |
| file · - | — | request request |
| file · - | — | check check visitor.vars\[access.SeventhRequest\] and writes == 0 and not visitor.items\[31599\], "borrowed request granted permanent key/flag" |
| file · - | — | door door id |
| file · - | — | check check timers.seventh, "borrowed portal timer missing" |
| file · - | — | check check visitor.move and visitor.move\[1\] == 201 and visitor.move\[3\] == 1310, "Seventh teleport failed" |
| file · - | — | check check visitor.vars\[access.SeventhRequest\] == "", "one-shot request not cleared" |
| file · - | — | reset reset "seventh" • request request |
| file · - | — | door door 1 |
| file · - | — | check check visitor.moves == 0, "engaged Seventh guard bypassed" |
| file · - | — | reset reset "seventh" • request request |
| file · - | — | door door 1 |
| file · - | — | check check not timers.seventh, "expired request used" |
| file · - | — | reset reset "seventh" • request request • door door 1 |
| file · - | — | check check visitor.moves == 0, "ratio not rechecked at teleport" |
| file · - | — | reset reset "seventh" • request request • door door 1 |
| file · - | — | check check not timers.seventh, "request bypassed disabled setting" |
| file · - | — | reset reset "seventh" |
| file · - | — | door door 1 |
| file · - | — | check check visitor.moves == 1, "normal Mark of Justice entry changed" |
| file · - | — | reset reset "seventh" • request request |
| file · - | — | check check visitor.items\[31599\], "normal Tribunal key recovery changed" |
| file · - | — | reset reset "seventh" |
| file · - | — | request request • check check visitor.flags.seventh == "1" and visitor.items\[31599\], "normal six-trial completion changed" |
| file · - | — | script script "potorment/Tylis\_Newleaf.lua" |
| file · - | — | reset reset "tylis" • npc npc • ready ready n |
| file · - | — | check check n.casts == 0, "raid willing bypassed Screaming Sphere" |
| file · - | — | ready ready n, "will assist you" |
| file · - | — | check check n.message and n.casts == 0, "Tylis assist dialogue failed" |
| file · - | — | ready ready n • check check n.casts == 1 and n.spell == 1134 and writes == 0 and not visitor.flags.tylis, "borrowed Tylis entry failed" |
| file · - | — | reset reset "tylis" • npc npc os.time() + 300 • ready ready n |
| file · - | — | check check n.casts == 1, "active Keeper window failed" |
| file · - | — | reset reset "tylis" • npc npc os.time() - 1 • ready ready n |
| file · - | — | check check n.casts == 0 and not n.valid, "expired Keeper window bypassed" |
| file · - | — | reset reset "tylis", 40, 33 • npc npc os.time() + 300 • ready ready n |
| file · - | — | check check n.casts == 0, "Keeper window bypassed ratio" |
| file · - | — | reset reset "tylis" • npc npc • ready ready n |
| file · - | — | check check n.casts == 1, "normal Tylis access changed" |
| file · - | — | reset reset "tylis" • npc npc os.time()+300 • ready ready n |
| file · - | — | check check n.casts == 0, "Tylis disabled access admitted" |

## Q05453

**pop level access test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/pop_level_access_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 17 · - | — | setfenv setfenv assert(loadfile("lua\_modules/"..name..".lua")), env • loadfile loadfile "lua\_modules/"..name..".lua" |
| portal · - | — | setfenv setfenv assert(loadfile("potranquility/player.lua")), env • loadfile loadfile "potranquility/player.lua" |
| file · - | — | portal portal row\[1\], level, enabled |
| file · - | — | check check (flags\[row\[2\]\] or false)==admitted, "level/toggle boundary for zone "..row\[2\].." level "..level |
| file · - | — | check check #messages==(admitted and 0 or 1), "level admission feedback" |
| file · - | — | portal portal row\[1\], 65, true |
| file · - | — | check check not next(flags) and #messages==1, "level alone cannot open higher planes/Time" |
| file · - | — | portal portal row\[1\], 46, true, nil, {\[row\[3\]\]=true} • check check flags\[row\[2\]\], "quest key works below level bypass threshold" |
| file · - | — | portal portal row\[1\], 46, false, nil, {\[row\[3\]\]=true} • check check not disabled\[row\[2\]\], "toggle still controls alternate key access" |
| file · - | — | portal portal 16, 46, false, {mavuin="3"} • check check flags\[208\] and flags\[210\], "normal Justice progression works while alternatives disabled" |
| file · - | — | portal portal 93, 46, false, {fuirstel="5",thelin="4"} • check check flags\[207\], "normal Torment progression retained" |

## Q05454

**pop raid willing test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/pop_raid_willing_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| click · - | — | loadfile loadfile file • setfenv setfenv f, env • f f |
| file · - | — | reset reset |
| file · - | — | click click p\[1\], p\[2\] |
| file · - | — | check check writes==0, p\[1\].." borrowed entry wrote a permanent flag" |
| file · - | — | check check globals.time\_instance=="55001" and globals.time\_instance\_generation=="55001:1234", "lockouts changed" |
| file · 54 | state~="old\_binary" | check check #requests==1 and requests\[1\]==p\[3\], "wrong destination sent to native policy" |
| file · - | — | check check #messages==(success and (time and 1 or 0) or 1), p\[1\].." wrong admission message" |
| file · 58 | p\[3\]==222 | check check #moves==(success and 1 or 0), "Earth B movement did not follow native policy" |
| file · 58>60 | p\[3\]==222 → success | check check moves\[1\]\[1\]==222 and moves\[1\]\[2\]==-764 and moves\[1\]\[3\]==333, "Earth B destination changed" |
| file · - | — | reset reset • click click p\[1\], p\[2\] |
| file · - | — | check check zones\[p\[3\]\], p\[1\].." failed to award earned zone access" |
| file · - | — | check check #requests==0, "borrowed access displaced a normal flag award" |
| file · - | — | reset reset • click click "potranquility/player.lua", p\[1\] |
| file · - | — | check check zones\[p\[2\]\] and keyring\[p\[3\]\], "alternate key path changed" |
| file · - | — | reset reset • click click "poeartha/player.lua", 9 |
| file · - | — | check check #moves==1 and writes==0 and #requests==0, "existing Earth B flag not honored" |
| file · - | — | reset reset • click click "potranquility/player.lua", 18 |
| file · - | — | check check #messages==1 and messages\[1\]:find("lack the will",1,true) and writes==0, "Time level gate bypassed" |
| file · - | — | reset reset • click click "potranquility/player.lua", 18 |
| file · - | — | check check #messages==1 and messages\[1\]:find("ages begin",1,true) and #requests==0, "permanent Time access changed" |
| file · - | — | reset reset • click click file, 999 |
| file · - | — | check check writes==0 and #requests==0 and #moves==0 and #messages==0, "unrelated door changed" |

## Q05455

**potime phase1 resume test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/potime_phase1_resume_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| fixture · - | — | loadfile loadfile source |
| fixture · - | — | setfenv setfenv chunk, env |
| file · - | — | fixture fixture "11111", checkpoint and "11111" or nil, checkpoint and string.rep("1",18) or nil, nil, checkpoint |
| file · - | — | fixture fixture flags |
| file · - | — | fixture fixture "11111", nil, nil, NOW-100 |
| file · - | — | fixture fixture p1, "11111", string.rep("1",18), deadline, true, p4, p5, "0" |
| file · - | — | fixture fixture "00000", nil, nil, 0 |
| file · - | — | timer\_values timer\_values g |
| file · - | — | fixture fixture "11000", nil, nil, deadline, false, nil, nil, nil, {legacy=true} |
| file · - | — | timer\_values timer\_values g |
| file · - | — | fixture fixture "00000", nil, nil, nil, false, nil, nil, nil, {saved=g} |
| file · - | — | fixture fixture "11000", nil, nil, NOW+1000, false, nil, nil, nil, {legacy=true,started=started} |
| file · - | — | timer\_values timer\_values g |
| file · - | — | fixture fixture "00000", nil, nil, 0, false, nil, nil, nil, {started=started} |
| file · - | — | timer\_values timer\_values g |
| file · - | — | fixture fixture "11111", nil, nil, NOW+1000, false, nil, nil, nil, {legacy=true} |
| file · - | — | fixture fixture "00000", nil, nil, 0, false, nil, nil, nil, {legacy=true} |
| file · - | — | timer\_values timer\_values g |
| enter\_p2 · - | — | fixture fixture "11111" |
| file · - | — | enter\_p2 enter\_p2 |
| file · - | — | fixture fixture "00000", nil, nil, nil, false, nil, nil, nil, {saved=g} |
| file · - | — | fixture fixture p1, "11111", "11"..string.rep("0",16), deadline, false, nil, nil, nil, {p3marker=tostring(NOW)} |
| file · - | — | fixture fixture "00000", "00000", nil, nil, true, nil, nil, nil, {p3marker=tostring(NOW)} |
| file · - | — | fixture fixture "11111", "11111", nil, nil, false, nil, nil, nil, {p3marker=tostring(NOW)} |
| file · 224 | failure=="wrongphase" | fixture fixture "00000" |
| file · 225 | otherwise | enter\_p2 enter\_p2 |
| file · - | — | fixture fixture "00000", "11111", nil, nil, false, nil, nil, nil, {p3marker=marker} |

## Q05456

**projection eligibility test** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/projection_eligibility_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | read read "lua\_modules/projection\_eligibility.lua" |
| c:GetRaid · - | — | affiliation affiliation self.raid |
| c:GetGroup · - | — | affiliation affiliation self.group |
| callback 48 · - | — | collectgarbage collectgarbage "collect" |
| eq.depop · - | — | Depop |
| w:loadHelper · - | — | loadstring loadstring helper • setfenv setfenv f, self.env • f f |
| callback 80 · - | — | loadstring loadstring read("lua\_modules/"..name..".lua") • read read "lua\_modules/"..name..".lua" • setfenv setfenv chunk, w.env • chunk chunk |
| w:handler · - | — | loadstring loadstring read(file), file • read read file • setfenv setfenv f, scriptEnv • f f |
| file · - | — | world world |
| file · - | — | check check w.module.CanFlag(n,killer), "kill-credit client eligible" |
| file · - | — | check check w.module.CanFlag(n,earner), "raid member snapshot eligible" |
| file · - | — | check check not w.module.CanFlag(n,stranger), "unrelated raid refused" |
| file · - | — | check check w.module.CanFlag(n,late), "late alt allowed through original raid" |
| file · - | — | check check not w.module.CanFlag(n,guildOnly), "same guild alone grants no eligibility" |
| file · - | — | check check w.module.CanFlag(n,earner), "saved member allowed after changing raid" |
| file · - | — | check check w.module.CanFlag(n,earner), "camped member's new entity ID retains character eligibility" |
| file · - | — | check check w.module.CanFlag(n,late), "invalid late signal cannot erase binding" |
| file · - | — | check check not w.module.CanFlag(n,stranger), "another raid's signal cannot take over initialized projection" |
| file · - | — | check check msg.gm and msg.color==15, "diagnostics are yellow and GM-only" |
| file · - | — | check check w.module.Count(n)==71, "flag cap counter survives helper/script reload" |
| file · - | — | check check w.module.CanFlag(n,earner), "eligibility survives script reload" |
| file · - | — | check check w.timers\[n.id..":depop"\]==1100000, "reload rearms only original lifetime remainder" |
| file · - | — | check check not w.module.CanFlag(n,late)and n.depopped, "late alt refused at original expiration" |
| file · - | — | world world |
| file · - | — | check check w.module.CanFlag(n,earner), "captured context survives recipient disappearing during spawn" |
| file · - | — | world world |
| file · - | — | check check w.module.CanFlag(n,late), "late group alt admitted" |
| file · - | — | check check w.module.CanFlag(n,earner), "saved group member retains credit after disband" |
| file · - | — | world world • check check w.module.CanFlag(n,killer), "solo reconnect uses character ID" |
| file · - | — | check check not w.module.CanFlag(n,stranger), "character IDs cannot match substrings" |
| file · - | — | world world |
| file · - | — | check check w.module.CanFlag(n,killer), "pet kill rights resolve owner" |
| file · - | — | check check not w.module.CanFlag(n,killer), "NPC kill recipient fails closed" |
| file · - | — | check check w.module.CanFlag(old,killer), "legacy signal initializes new handler" |
| file · - | — | check check not w.module.CanFlag(second,killer)and w.module.CanFlag(old,killer), "two same-type projections keep independent ownership" |
| file · - | — | check check not w.module.Spawn(2,0,0,0,0,0,0,killer).valid, "failed spawn handled" |
| file · - | — | world world |
| file · - | — | check check w.module.CanFlag(n,killer), "combat pause preserves existing essence behavior" |
| file · - | — | check check w.timers\[n.id..":depop"\]==1100000, "reload during combat resumes remaining lifetime" |
| file · - | — | check check not w.module.CanFlag(n,killer), "resumed lifetime expires" |
| file · - | — | world world |
| file · - | — | check check n.vars.flagger\_v1\_expires==tostring(1000+(spec\[6\]or 1200)), spec\[1\].." lifetime preserved" |
| file · - | — | prerequisites prerequisites earner, spec • check check rewarded(earner,spec), spec\[1\].." snapshot reward" • rewarded rewarded earner, spec |
| file · - | — | check check w.module.Count(n)==firstCount, spec\[1\].." 100 repeat hails consume no extra claims" |
| file · - | — | prerequisites prerequisites late, spec • check check rewarded(late,spec), spec\[1\].." late raid alt reward after reload" • rewarded rewarded late, spec |
| file · - | — | prerequisites prerequisites stranger, spec • check check not rewarded(stranger,spec), spec\[1\].." unrelated character refused" • rewarded rewarded stranger, spec |
| file · - | — | prerequisites prerequisites capped, spec |
| file · - | — | check check not rewarded(capped,spec), spec\[1\].." existing reward cap cannot reset on reload" • rewarded rewarded capped, spec |
| file · - | — | world world |
| file · - | — | check check killer.globals.fuirstel=="4", "Bertox grants earned credit without the borrowed entrance key" |
| file · - | — | check check not killer.globals.bertox\_key, "Bertox reward does not grant the missing entrance key" |
| file · - | — | check check w.module.Count(n)==before, "duplicate Bertox hail consumes no additional credit" |
| file · - | — | world world |
| file · - | — | check check w.module.Count(n)==spec\[3\], spec\[1\].." pending credit consumes only new flags" |
| file · - | — | check check w.module.Count(n)==spec\[3\], spec\[1\].." 100 pending-repeat hails consume no extra claims" |
| file · - | — | check check w.module.Count(n)==spec\[3\], spec\[1\].." pending-repeat hail after reload consumes no extra claims" |
| file · - | — | world world |
| file · - | — | check check stranger.globals.pofire=="1" and not stranger.globals.cl\_solusek, "Sol Ro rejects unrelated raid with "..mini.." mini flags" |
| file · - | — | check check w.module.Count(n)==0, "ineligible Sol Ro hail consumes no claim" |
| file · - | — | check check earner.globals.pofire=="2", "eligible Sol Ro entrant earns Fire with "..mini.." mini flags" |
| file · - | — | check check earner.globals.sol\_room==(mini~="absent" and mini or nil), "Sol Ro does not fabricate mini flags" |
| file · - | — | check check w.module.Count(n)==1, "repeated Sol Ro success consumes no extra claim" |
| file · - | — | check check capped.globals.pofire=="1", "Sol Ro refuses exactly at 72 claims" |
| file · - | — | check check capped.globals.pofire=="1", "expired Sol Ro projection grants no Fire flag" |
| file · - | — | world world |
| file · - | — | check check killer.globals.pofire~="2" and killer.globals.cl\_solusek=="1", "missing Miak/Rallos prerequisites retain pending Sol Ro credit" |
| file · - | — | check check w.module.Count(n)==1, "pending Sol Ro credit remains idempotent without minis" |
| file · - | — | world world |
| file · - | — | check check not stranger.globals\[spec\[4\]\] and w.module.Count(n)==0, label.." unrelated raid refused" |
| file · - | — | check check earner.globals\[spec\[4\]\]=="1", label.." pending kill credit recorded" |
| file · - | — | check check earner.globals\[spec\[2\]\]==(spec\[3\]or nil), label.." earlier progression unchanged" |
| file · - | — | check check earner.globals\[spec\[6\]\]~=spec\[7\], label.." no completed boss flag before prerequisites" |
| file · - | — | check check w.module.Count(n)==1, label.." pending credit uses one claim" |
| file · - | — | check check w.module.Count(n)==1, label.." repeat/reload does not consume claims" |
| file · - | — | check check earner.globals\[spec\[6\]\]==spec\[7\] and not earner.globals\[spec\[4\]\], label.." normal progression completes and clears pending credit" |
| file · - | — | check check w.module.Count(n)==used, label.." completed flag is idempotent" |
| file · - | — | check check not capped.globals\[spec\[4\]\] and w.module.Count(n)==72, label.." pending credit respects exact cap" |
| file · - | — | check check capped.globals\[spec\[6\]\]~=spec\[7\], label.." normal reward respects exact cap" |
| file · - | — | check check not capped.globals\[spec\[4\]\], label.." expired projection refuses pending credit" |
| file · - | — | world world |
| file · - | — | check check not killer.globals\[spec\[4\]\] and w.module.Count(n)==0, spec\[1\].." completed player receives no new checklist claim" |
| file · - | — | world world |
| file · - | — | check check stranger.globals\[spec\[3\]\]~=spec\[4\] and not stranger.globals\[spec\[5\]\], "optional event does not waive kill eligibility" |
| file · - | — | check check earner.globals\[spec\[3\]\]==spec\[4\] and not earner.globals\[spec\[5\]\], "preflag/event path completes boss and clears pending credit" |
| file · 274 | spec\[2\]=="tylis" | check check earner.globals.tylis==pre, "Saryrn does not invent Keeper rescue" |
| file · - | — | check check w.module.Count(n)==1, "optional event path remains idempotent after reload" |
| file · - | — | check check last.globals\[spec\[3\]\]==spec\[4\] and w.module.Count(n)==72, "72nd eligible claim succeeds" |
| file · - | — | check check over.globals\[spec\[3\]\]~=spec\[4\] and w.module.Count(n)==72, "73rd claim refused" |
| file · - | — | check check over.globals\[spec\[3\]\]~=spec\[4\] and not over.globals\[spec\[5\]\], "expired projection refuses optional-event path" |
| file · - | — | world world |
| file · - | — | [L297 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/projection_eligibility_test.lua#L297) memories, unlock |
| file · - | — | check check (earner.globals\[spec\[3\]\]==spec\[4\])==not not expected, "Seer requires earned boss credit and preflag" |
| file · 300 | pending | check check (earner.globals\[spec\[2\]\]==nil)==not not expected, "Seer only consumes reconciled credit" |
| file · - | — | [L301 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/projection_eligibility_test.lua#L301) memories, unlock |
| file · - | — | check check earner.globals\[spec\[3\]\]==completed, "repeat Seer reconciliation is stable" |
| file · - | — | world world |
| file · - | — | [L312 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/projection_eligibility_test.lua#L312) Shi, poknowledge, memories, nae-shi, unlock, seer · variable |
| file · - | — | check check flags.thelin==beforeThelin and flags.saryrn==beforeSaryrn and not flags.cl\_terris and not flags.cl\_saryrn, "stale checklist cleanup preserves completed progress" |
| file · - | — | world world |
| file · - | — | [L319 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/projection_eligibility_test.lua#L319) memories, unlock • check check not earner.globals.thelin and not earner.globals.saryrn, "missing preflags block pending bosses" |
| file · - | — | [L320 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/projection_eligibility_test.lua#L320) potranquility, nightmares, tortured, adroha, jezith · variable |
| file · - | — | check check earner.globals.thelin=="1", "Adroha preflag still required and available" |
| file · - | — | [L322 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/projection_eligibility_test.lua#L322) memories, unlock • check check earner.globals.thelin=="3", "pending Terris reconciles without maze" |
| file · - | — | check check earner.globals.thelin=="4", "Elder final hail still completes Thelin" |
| file · - | — | [L324 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/projection_eligibility_test.lua#L324) potranquility, shadyglade, fahlia · variable • check check earner.globals.tylis=="1", "Fahlia grants preflag after completed earlier chains" |
| file · - | — | [L325 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/projection_eligibility_test.lua#L325) memories, unlock • check check earner.globals.saryrn=="1" and earner.globals.tylis=="1", "pending Saryrn reconciles without Keeper rescue" |
| file · - | — | check check earner.globals.cipher=="1" and not earner.globals.mmarr and not earner.globals.saryrn, "Maelin combines earned halves normally" |
| file · - | — | check check not earner.globals.time and not earner.globals.zebuxoruk and not earner.globals.zeks, "optional events grant no unrelated progression" |
| file · - | — | world world |
| file · - | — | [L332 say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/projection_eligibility_test.lua#L332) potranquility, shadyglade, fahlia · variable |
| file · - | — | check check not earner.globals.tylis, "Fahlia's earlier progression requirements remain intact" |
| file · - | — | world world |
| file · - | — | check check w.module.ShowStatus(status,144), "staff can inspect while GM mode is off" |
| file · - | — | check check w.messages\[#w.messages\].text:find("Claims used: 4/144; remaining: 140",1,true), "status reports actual grants rather than characters" |
| file · - | — | check check w.module.Count(n)==4 and #w.logs==logs, "status consumes no claims and produces no server log" |
| file · - | — | check check not w.module.ShowStatus(status,144)and #w.messages==messages, "ordinary players cannot read technical status" |
| file · - | — | check check w.messages\[#w.messages\].text:find("No saved helper state",1,true), "old flaggers do not misleadingly report a zero counter" |
| file · - | — | check check w.module.Count(n)==4, "actual Marr status handler leaves claims unchanged" |

## Q05457

**quintessence progression test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/quintessence_progression_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| load\_say · - | — | loadfile loadfile path • event\_say event\_say {self=npc,other=client,message=phrase} |
| click · - | — | loadfile loadfile "poinnovation/player.lua" |
| click · - | — | event\_click\_door event\_click\_door {self=client,door={GetDoorID=function() return id; end}} |
| file · - | — | reset reset |
| file · - | — | load\_say load\_say "poknowledge/Grand\_Librarian\_Maelin.lua", "hail" |
| file · - | — | load\_say load\_say "poinnovation/#Chronographer\_Muon.lua", "yes" |
| file · - | — | click click 145 |
| file · - | — | reset reset |
| file · - | — | complete complete • no\_time no\_time |
| file · - | — | reset reset |
| file · - | — | complete complete |
| file · - | — | reset reset |
| file · - | — | load\_say load\_say "poknowledge/Grand\_Librarian\_Maelin.lua", "hail" • complete complete • no\_time no\_time |
| file · - | — | reset reset |
| file · - | — | load\_say load\_say "poinnovation/#Chronographer\_Muon.lua", "hail" • complete complete • no\_time no\_time |
| file · - | — | load\_say load\_say "poinnovation/#Chronographer\_Muon.lua", "yes" |
| file · - | — | reset reset • click click 145 • complete complete |
| file · - | — | reset reset • click click 999 |
| file · - | — | reset reset |
| file · - | — | load\_say load\_say "poknowledge/Grand\_Librarian\_Maelin.lua", "hail" |
| file · - | — | reset reset |
| file · - | — | load\_say load\_say "poinnovation/#Chronographer\_Muon.lua", "yes" |
| callback 127 · - | — | original original who, ... |
| door · - | — | loadfile loadfile file |
| door · - | — | event\_click\_door event\_click\_door {self=client,door={GetDoorID=function() return id; end}} |
| file · - | — | reset reset • travel\_setup travel\_setup |
| file · - | — | load\_say load\_say "poknowledge/Grand\_Librarian\_Maelin.lua", "hail" |
| file · - | — | door door "potranquility/player.lua", id |
| file · - | — | door door "potranquility/player.lua", 18 |
| file · - | — | door door spec\[1\], spec\[2\] |
| file · - | — | loadfile loadfile "poknowledge/Seer\_Mal\_Nae-Shi.lua" |
| file · - | — | GuidedMeditation GuidedMeditation client • UnlockMemories UnlockMemories client |
| file · - | — | complete complete • no\_time no\_time |
| file · - | — | load\_say load\_say "poinnovation/#Chronographer\_Muon.lua", "yes" |
| file · - | — | click click 145 |
| file · - | — | door door "potranquility/player.lua", 18 |
| file · - | — | door door "potranquility/player.lua", 18 |
| file · - | — | door door "potimea/player.lua", 8 |
| file · - | — | door door "potimea/player.lua", 8 |
| file · - | — | door door "potimea/player.lua", 8 |
| file · - | — | door door "potimea/player.lua", 8 |
| file · - | — | door door "potimea/player.lua", 8 |
| file · - | — | reset reset |
| file · - | — | bits bits h, 3 • bits bits sol, 5 |
| file · - | — | complete complete • no\_time no\_time |
| file · - | — | loadfile loadfile "poknowledge/Seer\_Mal\_Nae-Shi.lua" |
| file · - | — | GuidedMeditation GuidedMeditation client • UnlockMemories UnlockMemories client |

## Q05458

**rahlgon event spawn test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rahlgon_event_spawn_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 38 · - | — | loadfile loadfile root.."/lua\_modules/projection\_eligibility.lua" • setfenv setfenv m, env • m m |
| script · - | — | loadfile loadfile root.."/"..path • setfenv setfenv chunk, env • chunk chunk |
| file · - | — | script script "povalor/#Aerin-Dar.lua" • script script "povalor/Rahlgon.lua" |
| file · - | — | check check not p.alive, "disabled default must not spawn Rahlgon" |
| file · - | — | check check p.enabled and p.timer==1, "Aerin spawn restores Rahlgon" |
| file · - | — | check check points\[id\].timer==1, "other minion restoration remains intact" |
| file · - | — | check check p.alive and p.hp==100, "restored add starts full health" |
| file · - | — | check check not p.enabled and not p.depop, "death disables native respawn and preserves corpse" |
| file · - | — | check check not p.alive, "native expiry cannot respawn add mid-attempt" |
| file · - | — | check check p.enabled and p.timer==1, "Aerin reset restores Rahlgon" |
| file · - | — | check check p.alive and p.hp==100, "retry receives fresh add" |
| file · - | — | check check p.enabled, "foreign death cannot disable real event spawn" |
| file · - | — | check check not p.enabled and not p.alive, "Aerin victory removes and disables add" |
| file · - | — | check check projections==1 and signals==0 and projection:GetEntityVariable("flagger\_v1\_ready")=="1", "projection binds directly without queued signal" |

## Q05459

**rallos copy leash test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_copy_leash_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| load · - | — | loadstring loadstring source • setfenv setfenv chunk, env • chunk chunk |
| file · - | — | load load • npc npc 319, 110, 181.6 • npc npc -625, 1980, 204.5 |
| file · - | — | load load |
| file · - | — | load load • npc npc -625, 1980, 204.5 • npc npc 319, 110, 181.6 |

## Q05460

**rallos recovery test** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua)

**Inputs** · true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | loadfile loadfile (arg\[1\] or ".") .. "/tests/flagger\_test\_fixture.lua" |
| callback 12 · - | — | collectgarbage collectgarbage "collect" |
| callback 12 · - | — | nextEntry nextEntry ... |
| NPC:GetCleanName · - | — | [L26 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua#L26) Rallos, Zek, Warlord |
| w:dispatch · - | — | cb cb args |
| w:kill · - | — | Depop |
| Spawn:Disable · 110 | self.npc | Depop |
| el:GetNPCList · - | — | guardedList guardedList {entries=function()i=i+1;return list\[i\]end} |
| el:GetClientList · - | — | guardedList guardedList {entries=function()i=i+1;return list\[i\]end} |
| callback 149 · 149 | n | Depop |
| callback 150 · - | — | Depop |
| callback 151 · - | — | Depop |
| w:load · - | — | InstallProjectionFixture InstallProjectionFixture env, arg\[1\] or "." • loadstring loadstring source • setfenv setfenv chunk, env • chunk chunk |
| file · - | — | test test 'two confirmed kills advance, timeout restored to 150 minutes', callback |
| callback 176 · - | — | world world • start |
| file · - | — | test test 'kill VZ, timeout TZ resets once', callback |
| callback 179 · - | — | world world • start • reset reset w |
| file · - | — | test test 'timeout first prevents subsequent kill advancement', callback |
| callback 183 · - | — | world world • start • reset reset w |
| file · - | — | test test 'queued success cannot beat timeout failure', callback |
| callback 186 · - | — | world world • start • reset reset w |
| file · - | — | test test 'missing brother recovered without controller signals', callback |
| callback 189 · - | — | world world • start • Depop • reset reset w |
| file · - | — | test test 'failed brother spawn rolls back', callback |
| callback 192 · - | — | world world • reset reset w |
| file · - | — | test test 'failed upstairs spawn rolls back', callback |
| callback 195 · - | — | world world • start • reset reset w |
| file · - | — | test test 'failed Warlord spawn rolls back arena', callback |
| callback 198 · - | — | world world • start • reset reset w |
| file · - | — | test test 'zero-based waypoint 2 is hallway, waypoint 3 spawns adds only once', callback |
| callback 201 · - | — | world world 1 • start |
| file · - | — | test test 'brother hallway leash clears aggro, heals and self casts 3230', callback |
| callback 204 · - | — | world world • start |
| file · - | — | test test 'upstairs reengage below 98 stops idle timer and leashes', callback |
| callback 207 · - | — | world world • start |
| file · - | — | test test 'reload preserves killed brother and remaining idle budget', callback |
| callback 210 · - | — | world world • start |
| file · - | — | test test 'reload while engaged does not consume paused budget', callback |
| callback 213 · - | — | world world • start |
| file · - | — | test test 'success preserves 66h cooldown through stale events and reload', callback |
| callback 216 · - | — | world world • start |
| file · - | — | test test 'retry reenable does not restart ten minute cooldown', callback |
| callback 219 · - | — | world world • start |
| file · - | — | test test 'arena preserves preexisting disabled spawnpoints', callback |
| callback 222 · - | — | world world • start |
| file · - | — | test test 'pending pit wave canceled on disengage', callback |
| callback 225 · - | — | world world • start |
| file · - | — | test test 'pit movement timer slows even when engaged', callback |
| callback 228 · - | — | world world • start |
| file · - | — | test test 'runtime callback error emits zone error and recovers', callback |
| callback 231 · - | — | world world • start |
| file · - | — | test test 'disabled orphan guards recovered on initialization', callback |
| callback 234 · - | — | world world • reset reset w |
| file · - | — | test test 'retry completes after deadline without retaining kill flags', callback |
| callback 237 · - | — | world world • start |
| file · - | — | test test 'missing guard spawnpoint logged and retried without restarting deadline', callback |
| callback 240 · - | — | world world • start |
| file · - | — | test test 'success arena restore after 30 minutes does not shorten guard cooldown', callback |
| callback 243 · - | — | world world • start |
| file · - | — | test test 'hallway samples leash; all four supplied balcony corners remain safe', callback |
| callback 246 · - | — | world world • start |
| file · - | — | test test 'engaging a traveling brother outside the room resets it home', callback |
| callback 254 · - | — | world world • start |
| file · - | — | test test 'Vallon copies use council room leash and are removed at pit transition', callback |
| callback 257 · - | — | world world • start |
| file · - | — | test test 'repop after initialization rearms watchdog through guard spawns', callback |
| callback 260 · - | — | world world • Depop • Depop |
| callback 260 · - | — | Depop |
| callback 260 · - | — | reset reset w |
| file · - | — | test test 'repop before initialization restores both initialization and watchdog', callback |
| callback 267 · - | — | world world • Depop • Depop |
| callback 267 · - | — | Depop |
| callback 267 · - | — | reset reset w |
| file · - | — | test test 'guard deaths restore watchdog after timers were externally cleared', callback |
| callback 274 · - | — | world world |
| callback 274 · - | — | Depop • reset reset w |
| file · - | — | test test 'guild 66 natural idle expiry uses 150 minutes and ten minute guard recovery', callback |
| callback 279 · - | — | world world 66 • start |
| callback 279 · - | — | reset reset w |
| file · - | — | test test 'guild 2 normal idle budget pauses throughout combat', callback |
| callback 284 · - | — | world world 2 • start |
| file · - | — | test test 'leash applies 3230 directly to self instead of NPC group cast routing', callback |
| callback 288 · - | — | world world • start |
| file · - | — | test test 'leash reports known debuffs remaining if explicit cleanup fails', callback |
| callback 293 · - | — | world world • start |
| file · - | — | test test 'leash reports rejected direct 3230 application', callback |
| callback 299 · - | — | world world • start |
| file · - | — | test test 'pit Warlord leash uses full reset and direct self spell 3230', callback |
| callback 304 · - | — | world world • start |
| file · - | — | test test 'pit Warlord stays in place inside arena boundary', callback |
| callback 309 · - | — | world world • start |
| file · - | — | test test 'leash clears buffs and debuffs even when 3230 leaves them intact', callback |
| callback 313 · - | — | world world • start |
| file · - | — | test test 'leash clears effects even if 3230 application is rejected', callback |
| callback 317 · - | — | world world • start |
| file · - | — | test test 'guild 2 normal retry remains ten minutes and reload does not restart it', callback |
| callback 321 · - | — | world world 2 • start • reset reset w |
| file · - | — | test test 'upstairs transition removes untargetable Rallos from encounter timer context', callback |
| callback 327 · - | — | world world • start |
| file · - | — | test test 'placeholder cannot respawn during upstairs or pit phases and returns on failure', callback |
| callback 330 · - | — | world world • start |
| callback 330 · - | — | world world • start |
| file · - | — | test test 'reload removes an existing placeholder during an active upstairs fight', callback |
| callback 334 · - | — | world world • start |
| file · - | — | test test 'encounter emotes accompany guards brothers leash pit and corpse wave', callback |
| callback 337 · - | — | world world • start |
| callback 337 · - | — | [L339 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua#L339) unbothered, death · conflict • [L339 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua#L339) notice, death, takes · conflict • [L339 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua#L339) Tallon, Zek, booms, voice, mind • [L339 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua#L339) Rallos, Zek, shouts • [L339 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua#L339) champions, fallen, rise |
| file · - | — | test test 'original Drunder emotes pair with new RP and every RP line is red', callback |
| callback 343 · - | — | world world • start |
| callback 343 · - | — | [L349 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua#L349) Drunder, strangely, grows, cold • [L349 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua#L349) Drunder, rumbles, tremor, halls • [L349 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua#L349) Drunder, warriors, blades, clash, hear |
| file · - | — | test test 'failure recovery and ready milestones have red RP cues', callback |
| callback 353 · - | — | world world • start |
| callback 353 · - | — | [L355 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua#L355) challenge, withdrawn • [L355 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua#L355) War, Room, silent, falls • [L355 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rallos_recovery_test.lua#L355) Decorins, return, posts · request |
| file · - | — | test test 'technical diagnostics reach GMs and server logs but never the zone broadcast', callback |
| callback 359 · - | — | world world • start |
| file · - | — | test test 'a respawned guard loses its old kill while the other guard kill still counts', callback |
| callback 365 · - | — | world world |
| file · - | — | test test 'guard respawn invalidates queued start and persists across quest reload', callback |
| callback 372 · - | — | world world |
| file · - | — | test test 'pit Warlord losing all aggro resets home effects and health before another wave', callback |
| callback 378 · - | — | world world • start |
| file · - | — | test test 'pit boundary reset applies Balance once despite nested combat callbacks and preserves idle budget', callback |
| callback 387 · - | — | world world • start |
| callback 389 · - | — | original original self, id, target |
| file · - | — | test test 'dying pit Warlord is not healed by the final disengage callback and still records success', callback |
| callback 393 · - | — | world world • start |
| file · - | — | test test 'Guild 1 quake guards supersede the old success cooldown and restore the arena', callback |
| callback 405 · - | — | world world 1 • start |
| callback 405 · - | — | assertFreshGuildOne assertFreshGuildOne w |
| file · - | — | test test 'Guild 1 quake guards supersede retry without forcing new native timers', callback |
| callback 413 · - | — | world world 1 • start |
| callback 413 · - | — | assertFreshGuildOne assertFreshGuildOne w |
| file · - | — | test test 'Guild 1 native reset during the pit removes old bosses and event adds', callback |
| callback 418 · - | — | world world 1 • start |
| callback 418 · - | — | assertFreshGuildOne assertFreshGuildOne w |
| file · - | — | test test 'Guild 1 initialization admits already returned guards before restoring success or retry', callback |
| callback 423 · - | — | world world 1 • start |
| callback 423 · - | — | assertFreshGuildOne assertFreshGuildOne w |
| file · - | — | test test 'Guild 1 reload restores active-round arena state before admitting native guards', callback |
| callback 430 · - | — | world world 1 • start |
| callback 430 · - | — | assertFreshGuildOne assertFreshGuildOne w |
| file · - | — | test test 'Guild 1 watchdog admits returned guards even when their spawn callbacks were missed', callback |
| callback 434 · - | — | world world 1 • start |
| callback 434 · - | — | assertFreshGuildOne assertFreshGuildOne w |
| file · - | — | test test 'ordinary guild early guards retain the existing success and retry cooldowns', callback |
| callback 439 · - | — | world world 66 • start |
| file · - | — | test test 'Guild 1 summoned guards outside the native spawnpoints cannot clear success', callback |
| callback 447 · - | — | world world 1 • start |

## Q05461

**rathe recovery test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/rathe_recovery_test.lua)

**Inputs** · ^%d+:%d+:%d+:1:%d+$

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | loadfile loadfile (arg\[1\] or ".") .. "/tests/flagger\_test\_fixture.lua" |
| file · - | — | rawget rawget \_G, "RATHE\_TEST\_SOURCE" • read read "poearthb/encounters/RatheCouncil.lua" |
| file · - | — | rawget rawget \_G, "RATHE\_COUNCIL\_SOURCE" • read read "poearthb/A\_Rathe\_Councilman.lua" |
| world · - | — | client client true, 9001 • client client false, 9002 |
| p:Disable · 40 | depop~=false and self.npc | Depop |
| world · - | — | npc npc TYPES\[id\], id |
| callback 46 · - | — | collectgarbage collectgarbage "collect" |
| callback 50 · 50 | type(value)=="function" | value value n, ... |
| el:GetClientList · - | — | list list s.clients |
| el:GetNPCList · - | — | list list a |
| el:GetNPCByID · - | — | live live n |
| callback 66 · - | — | key key owner, name |
| callback 67 · - | — | key key owner or s.owner, name |
| callback 70 · - | — | npc npc typ, 0, x, y, z |
| callback 75 · - | — | npc npc typ, 0, x, y, z |
| loadMechanics · - | — | loadstring loadstring mechanics • setfenv setfenv chunk, e • chunk chunk |
| world · - | — | loadMechanics loadMechanics |
| s:dispatch · 88 | own | own own args |
| s:dispatch · 89 | handler | handler handler args |
| s:load · - | — | loadMechanics loadMechanics |
| s:load · - | — | InstallProjectionFixture InstallProjectionFixture env, arg\[1\] or "." • loadstring loadstring source • setfenv setfenv chunk, env • chunk chunk |
| s:spawnNative · - | — | npc npc TYPES\[id\], id |
| file · - | — | world world • start • check check s:phase()==0 and s:liveCouncil()==12, "all native Council members admitted" |
| file · - | — | check check s:countDeaths()==1, "mezable Council confirmed death with cleared entity ID counts" |
| file · - | — | check check s:countDeaths()==2, "unmezable death shares the same persisted counter" |
| file · - | — | check check s:countDeaths()==2, "duplicate death does not count twice" |
| file · - | — | check check s:countDeaths()==2, "legacy signals cannot forge Council deaths" |
| file · - | — | check check s:phase()==2 and s:avatar(), "all twelve confirmed current deaths spawn one Avatar" |
| file · - | — | check check s:liveCouncil()==0, "Council remains absent during Avatar phase" |
| file · - | — | check check not s.points\[id\].enabled, "Council held while Avatar is active" |
| file · - | — | check check s:phase()==2 and tonumber(s:state()\[3\])==2100, "Avatar combat alone pauses shared idle budget" |
| file · - | — | check check tonumber(s:state()\[3\])==1980, "remaining thirty-five-minute clock counts down after disengagement" |
| file · - | — | check check s:phase()==4 and tonumber(s:state()\[6\])-s.now==496800, "confirmed Avatar death preserves138-hour success" |
| file · - | — | check check s.projection==1 and essence:GetEntityVariable("flagger\_v1\_ready")=="1" and essence:GetEntityVariable("flagger\_v1\_characters")=="\|9001\|", "Essence binds directly to kill rights" |
| file · - | — | check check s:phase()==4 and s:state()\[6\]==deadline, "success deadline survives reload" |
| file · - | — | check check s.projection==1, "duplicate Avatar death cannot duplicate rewards" |
| file · - | — | check check entry.color==13, "player RP is red" |
| file · - | — | check check entry.color==15, "GM technical debug is yellow" |
| file · - | — | check check #s.player==0, "technical debug never reaches ordinary clients" |
| file · - | — | world world • start • check check s:countDeaths()==5, "Council kill progress survives quest reload" • check check s:phase()==2, "remaining deaths after reload advance normally" |
| file · - | — | world world • start • check check s:countDeaths()==0 and s:liveCouncil()==12, "returned Councilman clears stale death credit at seven minutes" |
| file · - | — | check check s:countDeaths()==0, "old corpse event after return cannot count" |
| file · - | — | world world • start • check check s:countDeaths()==0, "expired credit clears even if native spawn conditions block return" • check check not s:avatar()and s:countDeaths()==11, "eleven fresh deaths plus expired credit cannot spawn Avatar" |
| file · - | — | world world • start • Depop • check check s:phase()==3 and s:liveCouncil()==0, "Council disappearance without a kill fails independently" |
| file · - | — | check check tonumber(s:state()\[6\])-s.now\<=900, "Council failure has fifteen-minute retry" • check check s:phase()==0 and s:liveCouncil()==12, "all twelve return after retry" |
| file · - | — | world world • start • Depop • check check s:phase()==3, "replaced alive Councilman cannot silently carry progress" |
| file · - | — | world world • start • check check s:phase()==3, "missing spawnpoint fails without nil dereference" |
| file · - | — | check check repaired.enabled, "recovery retries a restored missing spawnpoint" |
| file · - | — | world world • start • check check s:phase()==3, "attempt start re-arms supervisor after forced repop clears timers" |
| file · - | — | check check s:liveCouncil()==0 and not s:avatar(), "expiry cleans Council/Avatar without NPC-owned timer" |
| file · - | — | world world • start • Depop • check check s:phase()==3, "Avatar depop triggers independent recovery" |
| file · - | — | world world • start • check check s:state()\[8\]=="2", "first Avatar warning at15 idle minutes" • check check s:state()\[8\]=="3", "second warning at25 idle minutes" • check check s:state()\[8\]=="4", "third warning at30 idle minutes" • check check s:phase()==3, "Avatar idle deadline is35 minutes" |
| file · - | — | world world • start • check check s:phase()==2 and tonumber(s:state()\[3\])\<=tonumber(before), "Avatar reload does not reset idle budget" |
| file · - | — | world world • start • check check s:phase()==3, "Avatar spawn failure rolls back to recovery" |
| file · - | — | world world • start • check check s:phase()==4, "projection exception cannot downgrade a confirmed victory" |
| file · - | — | world world • start • check check s:phase()==4 and s.projection==1, "legacy signal failure cannot affect direct eligibility handoff" |
| file · - | — | world world • start • check check s:phase()==4 and s:state()\[6\]==deadline, "damaged terminal records retain full successful cooldown" |
| file · - | — | world world • start • check check s:phase()==4 and s:state()\[6\]==deadline, "damaged clock metadata cannot shorten a valid success header" |
| file · - | — | world world {guild=-1} • start • check check not s:avatar()and s.saved\["rathe-recovery-v1--1"\]==nil, "open-world Council cannot produce Avatar or write guild progress" |
| file · - | — | world world {guild=1} • start • check check s:phase()==2, "native Guild1 Council can complete its admitted encounter" • check check s:phase()==3 and #s.updates==0, "Guild1 failure never forces timed Council resurrection" • check check s:liveCouncil()==0, "Guild1 remains absent until native quake admission" • check check s:phase()==0 and s:liveCouncil()==12, "new native quake admits fresh Guild1 Council without losing its NPCs" |
| file · - | — | world world • start • Depop • check check s:phase()==0 and s:liveCouncil()==12, "forced repop before engagement admits a full fresh Council" • check check s:phase()==2, "fresh round after forced repop retains scheduled supervision" |
| file · - | — | world world • start • Depop • check check s:phase()==3 and s:state()\[6\]==deadline and s:liveCouncil()==0, "early cooldown spawn suppressed without extending retry" • check check s.points\[POINTS\[2\]\].enabled, "supervisor repairs a disabled Council point during cooldown" |
| file · - | — | world world • start • check check s:state()\[6\]==deadline, "successful cooldown remains absolute after elapsed time and reload" |
| file · - | — | world world {guild=1} • start • check check s:phase()==0 and s:liveCouncil()==12 and #s.updates==0, "fresh Guild1 native Council survives damaged old cooldown records" |
| file · - | — | world world • start • check check s:state()\[3\]=="100", "100 idle seconds remain before pull" |
| file · - | — | check check s:phase()==2 and s:state()\[3\]=="100", "long combat preserves remaining idle time" |
| file · - | — | check check s:state()\[3\]=="100", "wipe resumes remaining budget" |
| file · - | — | check check s:state()\[3\]=="70", "duplicate disengage cannot refill timer" |
| file · - | — | check check s:state()\[3\]=="69", "idle reload preserves countdown" |
| file · - | — | check check s:state()\[3\]==preserved, "engaged reload preserves paused clock" |
| file · - | — | check check s:state()\[3\]==preserved, "second wipe also cannot refill" • check check s:phase()==2, "last idle second remains" • check check s:phase()==3, "expires at 35 cumulative idle minutes" |
| file · - | — | world world • start • check check s:state()\[3\]=="1980", "watchdog resumes missed disengage without refill" • check check s:state()\[3\]=="1920", "watchdog continues counting down" |
| file · - | — | world world • start • check check s:phase()==2 and s:state()\[3\]=="1980", "reload reconciles disengage without refill" |
| file · - | — | world world • start • check check s:state()\[3\]==terminal\[3\] and s:state()\[5\]==terminal\[5\], "dying Avatar does not change clock" • check check s:phase()==4, "normal death still records success" |
| file · - | — | world world • start • check check s:phase()==2 and s:state()\[3\]=="2100", "existing 50-minute save is capped without failing the Avatar" |
| file · - | — | world world • start • check check s:phase()==2 and s:state()\[3\]=="2000", "saved shorter budget is not refilled by timer change" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==oldPhase and s:countDeaths()==deaths, "legacy timer does not reset Ready/Council progress" |
| file · - | — | check check s:phase()==2 and s:state()\[3\]=="2100", "legacy Council advances to a fresh 35-minute Avatar" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==4 and s:state()\[6\]==deadline, "legacy full timer preserves successful cooldown" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==2 and tonumber(s:state()\[3\])==1979, "legacy idle reload still charges elapsed time after capping" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==3, "budget above the legacy maximum still fails validation" |
| file · - | — | world world {guild=guild} • start |
| file · - | — | check check s:phase()==1 and s:liveCouncil()==12, "Council remains active without an elapsed-time cutoff" |
| file · - | — | check check #s.rp==messages, "Council no longer emits deadline warnings" |
| file · - | — | check check s:phase()==1 and s:state()\[9\]==started, "old start-time metadata survives reload without expiring the round" |
| file · - | — | check check s:phase()==2 and s:avatar() and s:state()\[3\]=="2100", "Council clears after more than a day; Avatar retains its separate idle budget" |
| file · - | — | world world • start • check check s:phase()==2 and s:avatar(), "kills after the former deadline succeed between watchdog ticks" |
| file · - | — | world world • start |
| file · - | — | check check s:phase()==1 and s:countDeaths()==deathCount, "old warning metadata and current deaths survive an overdue Council reload" |
| file · - | — | check check s:phase()==1 and s:countDeaths()==0 and s:liveCouncil()==12, "seven-minute Council respawn remains active after an extended attempt" |
| file · - | — | world world • start • check check n.stats.min\_hit==185 and n.stats.max\_hit==850 and n.stats.accuracy==0 and n.stats.atk==0, "unmezable weakening thresholds remain intact" |
| file · - | — | check check s.port==nil, "Council teleport is suppressed below11 percent HP" • check check n.stats.min\_hit==623 and n.stats.max\_hit==2964, "unmezable stats recover after deaggro/heal" • check check s.port and s.port\[1\]==222 and s.port\[4\]==-255, "Council still teleports within Earth B" |
| file · - | — | world world • start • check check (n.wiped or 0)\>0, "ten-minute mezzed hate wipe preserved" |
| file · - | — | world world • start • check check n.stats.min\_hit==185, "Councilman weakened before reload" |
| file · - | — | check check n.stats.min\_hit==185 and n.stats.max\_hit==850, "reload must not temporarily strengthen a weakened Councilman" |
| file · - | — | world world • start • check check not n.wiped, "mez hate wipe has not happened before ten minutes" |
| file · - | — | check check (n.wiped or 0)\>0, "reload must retain elapsed mez time instead of restarting ten minutes" |

## Q05462

**solro chamber raid willing test** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/solro_chamber_raid_willing_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | reset reset size, required, percent |
| file · - | — | check check access.CanRaidWill(client, "solro"), "exact threshold denied" |
| file · - | — | reset reset size, required - 1, percent |
| file · - | — | check check not access.CanRaidWill(client, "solro"), "below threshold admitted" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check not access.CanRaidWill(client, "solro"), "disabled access admitted" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check not access.CanRaidWill(client, "solro"), "no raid admitted" |
| file · - | — | reset reset 0, 0 |
| file · - | — | check check not access.CanRaidWill(client, "solro"), "empty raid admitted" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check not access.CanRaidWill(outsider, "solro"), "nonmember admitted" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check access.CanRaidWill(client, "solro"), "native percentage parsing mismatch" |
| file · - | — | check check not access.CanRaidWill(client, "solro"), "invalid percentage default mismatch" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check not access.CanRaidWill(client, "solro"), "absent member supplied flags" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check not access.CanRaidWill(client, "solro"), "incomplete member counted" |
| script · - | — | setfenv setfenv assert(loadfile(path)), env • loadfile loadfile path |
| file · - | — | script script "solrotower/player.lua" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check moved and moved\[1\] == 212 and moved\[3\] == -847, "borrowed chamber teleport missing" |
| file · - | — | check check writes == 0 and not globals.sol\_room and not globals.zeks, "door granted permanent flags" |
| file · - | — | reset reset 40, 33 |
| file · - | — | check check not moved, "door ignored ratio" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check not moved, "door ignored disabled setting" |
| file · - | — | reset reset 0, 0 |
| file · - | — | check check moved and writes == 0, "normal personal access changed" |
| file · - | — | script script "solrotower/A\_Planar\_Projection.lua" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check not globals.cl\_solusek and globals.pofire == "2" and not globals.sol\_room, "eligible entrant did not earn Fire without minis" |
| file · - | — | check check claims == 1, "Fire flag did not consume claim" |
| file · - | — | check check claims == 1 and writes == 1, "repeated hail duplicate claim" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check globals.pofire == "2" and not globals.cl\_solusek, "normal completion failed" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check writes == 0 and claims == 0, "ineligible player received reward" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check writes == 0 and claims == 72, "flag cap bypassed" |
| file · - | — | reset reset 40, 34 |
| file · - | — | check check globals.cl\_solusek == "1" and globals.pofire == "1", "missing Rallos completion bypass" |

## Q05463

**torment horror corpse washout test** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 33 · - | — | collectgarbage collectgarbage "collect" |
| load · - | — | loadfile loadfile root.."/potorment/An\_Unimaginable\_Horror.lua" |
| load · - | — | setfenv setfenv fn, env • fn fn |
| file · - | — | corpse corpse -788, 997, -1633 |
| file · - | — | corpse corpse -821, 953, -1440 |
| file · - | — | corpse corpse -1040, 973, -1238 |
| file · - | — | corpse corpse -1106, 970, -1046 |
| file · - | — | corpse corpse -1073, 959, -744 |
| file · - | — | [L52 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua#L52) Map, corner, pocket • corpse corpse -1258, 846, -672 |
| file · - | — | [L53 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua#L53) Opposite, corner • corpse corpse -598, 1074, -1656 |
| file · - | — | [L54 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua#L54) Corpse, stomach, fallen, below • corpse corpse -800, 950, -2000 |
| file · - | — | [L55 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua#L55) Inclusive, horizontal, bounds, lower • corpse corpse -1300, 800, -601 |
| file · - | — | [L56 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua#L56) Inclusive, horizontal, bounds, upper • corpse corpse -550, 1120, -601 |
| file · - | — | [L57 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua#L57) Outside, bound, west · directions • corpse corpse -1301, 950, -1000 |
| file · - | — | [L58 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua#L58) Outside, bound, east · directions • corpse corpse -549, 950, -1000 |
| file · - | — | [L59 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua#L59) Outside, bound, south · directions • corpse corpse -800, 799, -1000 |
| file · - | — | [L60 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua#L60) Outside, bound, north · directions • corpse corpse -800, 1121, -1000 |
| file · - | — | [L61 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua#L61) Above, cutoff, pocket • corpse corpse -800, 950, -600 |
| file · - | — | corpse corpse -800, 950, -490 |
| file · - | — | corpse corpse -175, 915, -830 |
| file · - | — | [L64 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua#L64) Other, pocket, lower • corpse corpse 434, 1950, -698 |
| file · - | — | [L65 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tests/torment_horror_corpse_washout_test.lua#L65) Already, zone-in • corpse corpse -341, 1706, -491 |
| file · - | — | corpse corpse -788, 997, -1633, false |
| file · - | — | corpse corpse -788, 997, -1633, true, false |
| file · - | — | load load all |
| file · - | — | check check reads()==0, "Transition callback must remain independent of corpse washout" • reads reads |
| file · - | — | check check #progress==3, "Preserve the three existing transition actions" |
| file · - | — | check check progress\[1\]\[1\]=="depop" and progress\[1\]\[2\]==207028, "Depop original Baraguj" |
| file · - | — | check check progress\[2\]\[1\]=="unique" and progress\[2\]\[2\]==207319 and progress\[2\]\[5\]==5 and progress\[2\]\[6\]==-1041, "Spawn reward Baraguj at original position" |
| file · - | — | check check progress\[3\]\[1\]=="spawn" and progress\[3\]\[2\]==207321 and progress\[3\]\[5\]==-805 and progress\[3\]\[7\]==-1644, "Preserve exit entity" |
| file · - | — | check check reads()==1, "Only one local corpse-list scan per completion" • reads reads |
| file · - | — | check check v\[1\].moved==(v\[2\] and 1 or 0), v\[3\] |
| file · - | — | check check #progress==3, "Washout must not replay event progression" |
| file · - | — | load load {} • check check empty\_reads()==1, "Empty zone completes safely" • empty\_reads empty\_reads |
| file · - | — | load load nil • check check missing\_reads()==1, "Missing corpse list completes safely" • missing\_reads missing\_reads |

