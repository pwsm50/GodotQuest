# lua\_modules · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[air ring recovery](#q02558) · [air trash retention](#q02559) · [air trash spawns](#q02560) · [client ext](#q02561) · [command](#q02562) · [directional](#q02563) · [earth ring guard](#q02564) · [earth ring progress](#q02565) · [entity list ext](#q02566) · [flagging travel](#q02567) · [general ext](#q02568) · [items](#q02569) · [knowledge protection trade](#q02570) · [mob ext](#q02571) · [newgameplus](#q02572) · [npc ext](#q02573) · [pop internal access](#q02574) · [pop raid willing](#q02575) · [pop spell turnins](#q02576) · [potime cycle](#q02577) · [projection eligibility](#q02578) · [quintessence progression](#q02579) · [self found enchant bars](#q02580) · [self found imbue gems](#q02581) · [self found mind melt](#q02582) · [self found rebreathers](#q02583) · [string ext](#q02584) · [thread manager](#q02585) · [title manager](#q02586) · [velious quest helper](#q02587)

## Q02558

**air ring recovery** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/air_ring_recovery.lua)

**Inputs** · ^\[%w\_\]+$ / ^%-?%d+,%-?%d+;%-?%d+,%-?%d+;%-?%d+,%-?%d+;%-?%d+,%-?%d+$ / ^arch \| ^adds / ^arch / ^adds / c.boss \| c.marker / ^trap\[1-4\]$

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| save · - | — | list list s.island • list list s.dead |
| save · - | — | set\_data key, table.concat(fields,"\|"), "604800" |
| load · - | — | parse\_list parse\_list f\[13\], true |
| load · - | — | parse\_list parse\_list f\[14\], false |
| load · 117>122 | valid → s.phase=="failed" and s.deadline\>s.stage\_at+RETRY | save save |
| load · 117>127 | valid → s.phase=="avatar" | find find c.avatar • save save |
| load · 117 | valid | debug debug "restored "..s.phase.."; island reset remaining "..math.max(0,s.deadline-os.time()).." seconds" |
| load · 138>139 | otherwise → raw~="" | debug debug "invalid saved state; using a fresh island cycle" |
| load · 138 | otherwise | new\_state new\_state os.time(), clear\_base()+c.offset • clear\_base clear\_base • save save |
| sync\_trash\_mode · 147>150 | previous~=trash.epoch or (not trash.active and s.phase=="island" and s.deadline\>os.time()+Trash.NORMAL) → s.phase=="island" | save save |
| sync\_trash\_mode · 147 | previous~=trash.epoch or (not trash.active and s.phase=="island" and s.deadline\>os.time()+Trash.NORMAL) | set\_data reset\_key, tostring(trash.epoch) |
| enable\_erratics · - | — | point point id |
| enable\_erratics · 165 | not on | depop\_all 215402 |
| transition · 176 | phase=="boss" | live live find(c.marker) • find find c.marker |
| transition · 176>178 | phase=="boss" → name=="Dust" | live live find(c.boss) • find find c.boss |
| transition · - | — | save save • debug debug "stage "..phase |
| expected · 194>195>198 | s.phase=="island" or s.phase=="champions" → name=="Smoke" → count(s.island)\>=threshold | add add "champ"..threshold, v\[1\], {v\[2\],v\[3\],v\[4\],v\[5\]}, "champ" |
| expected · 201 | s.phase=="priest" | add add "priest", 215387, {-259,-677,115,211} • add add "menacing"..i, 215386, {v\[1\],v\[2\],v\[3\],0}, i |
| expected · 204>210 | s.phase=="traps" → s.dead\["trap"..i\] | add add "sporadic"..i, 215388, loc |
| expected · 204>211 | s.phase=="traps" → otherwise | add add "trap"..i, 215424, loc |
| expected · 213 | s.phase=="fire" or s.phase=="wind" | add add s.phase..i, s.phase=="fire" and 215397 or 215398, loc |
| expected · 215 | s.phase:match("^arch") | add add s.phase, 215400, {-452,640,437.576,10} |
| expected · 217 | s.phase:match("^adds") | add add s.phase.."\_"..i, 215401, parse\_position(s.add\_loc) • parse\_position parse\_position s.add\_loc |
| expected · 219>220 | s.phase=="boss" → name=="Wind" and s.real==1 | add add i==s.position and "boss" or ("fake"..i), i==s.position and c.boss or 215389, loc |
| expected · 219>222 | s.phase=="boss" → otherwise | add add "boss", s.real==1 and c.boss or c.ph, name=="Wind" and c.ph\_loc or c.boss\_loc, name=="Dust" and s.real==1 and "native" or nil |
| expected · 226 | s.phase=="avatar" and s.remaining\>0 | add add "avatar", c.avatar, c.avatar\_loc |
| cleanup · - | — | owned\_npcs owned\_npcs |
| cleanup · 242 | not wanted\[n:GetEntityVariable(tag.."\_role")\] | Depop false |
| reset\_island · - | — | cleanup cleanup {} • enable\_erratics enable\_erratics false |
| reset\_island · - | — | point point id |
| reset\_island · 254 | name=="Dust" and (live(find(c.boss)) or live(find(c.marker))) | point point c.boss\_point |
| reset\_island · - | — | new\_state new\_state math.max(os.time(),s.cycle+1), clear\_base() • clear\_base clear\_base |
| reset\_island · - | — | save save |
| reset\_island · - | — | debug debug "ring reset; retained unexpired trash clear" |
| ensure · - | — | load load • avatar\_clock avatar\_clock • sync\_trash\_mode sync\_trash\_mode |
| ensure · 269 | s.phase=="island" and os.time()\>=s.deadline and trash.first\>=s.deadline | reset\_island reset\_island |
| ensure · 275 | check\_zone\_restore | live live controller |
| ensure · 275>281 | check\_zone\_restore → not same\_zone and s.phase~="island" and s.phase~="avatar" and s.phase~="cooldown" and s.phase~="failed" | reset\_island reset\_island • debug debug "zone unload interrupted the ring; reset for a fresh attempt" |
| ensure · 286 | s.phase=="avatar" and s.remaining\<=0 | transition transition "cooldown" |
| ensure · 289>292 | s.phase~="island" and s.phase~="avatar" and s.phase~="cooldown" and s.phase~="failed" → os.time()\>=expires | transition transition "failed" • debug debug "attempt expired; island retries after 15 minutes" |
| ensure · 298 | os.time()\>=s.deadline and s.phase~="avatar" | reset\_island reset\_island |
| ensure · - | — | point point id |
| ensure · 301 | p and p.valid | suppress\_trash suppress\_trash p.NPC |
| ensure · 305 | s.phase=="island" | point point id |
| ensure · 305>311>313 | s.phase=="island" → cleared → name=="Wind" | transition transition "priest" |
| ensure · 305>311>314 | s.phase=="island" → cleared → name=="Smoke" | transition transition "champions" |
| ensure · 305>311>315 | s.phase=="island" → cleared → name=="Mist" | transition transition "fire" |
| ensure · 305>311>316 | s.phase=="island" → cleared → otherwise | transition transition "arch1" |
| ensure · - | — | expected expected • cleanup cleanup rows |
| ensure · - | — | enable\_erratics enable\_erratics active\_dust() • active\_dust active\_dust |
| ensure · - | — | owned\_npcs owned\_npcs |
| ensure · 324>326>327 | not s.dead\[row.role\] → not live(n) → row.extra=="native" | find find c.boss |
| ensure · 324>326>327>329 | not s.dead\[row.role\] → not live(n) → row.extra=="native" → not live(n) | point point c.boss\_point |
| ensure · 324>326>333 | not s.dead\[row.role\] → not live(n) → row.role=="avatar" | unique\_spawn row.npc\_type, 0, 0, unpack(row.loc) |
| ensure · 324>326>335 | not s.dead\[row.role\] → not live(n) → otherwise | spawn2 row.npc\_type, 0, 0, unpack(row.loc) |
| ensure · 324>326 | not s.dead\[row.role\] → not live(n) | live live n |
| ensure · 324>326>339 | not s.dead\[row.role\] → not live(n) → fresh | SetEntityVariable tag.."\_cycle", tostring(s.cycle) • SetEntityVariable tag.."\_role", row.role |
| ensure · 324>344>346 | not s.dead\[row.role\] → live(n) → row.extra=="champ" and s.phase=="champions" | unlock unlock n |
| ensure · 324>344>347 | not s.dead\[row.role\] → live(n) → row.extra=="native" | unlock unlock n, 21 |
| ensure · 324>344>348 | not s.dead\[row.role\] → live(n) → fresh and s.phase=="priest" and type(row.extra)=="number" | MoveTo v\[4\], v\[5\], v\[6\], v\[7\], true • set\_timer "wake", math.max(1,(s.stage\_at+math.ceil(row.extra/2)\*60-os.time())\*1000), n |
| ensure · 324>344>352>353 | not s.dead\[row.role\] → live(n) → fresh and row.npc\_type==215401 → client.valid | AddToHateList client, 1 |
| ensure · 324>344>355>356 | not s.dead\[row.role\] → live(n) → row.role=="avatar" → s.consumed==0 | find find c.marker • save save • debug debug "Avatar confirmed; availability marker consumed" |
| ensure · 324>344>355>356>358 | not s.dead\[row.role\] → live(n) → row.role=="avatar" → s.consumed==0 → live(marker) | depop\_with\_timer c.marker |
| ensure · 324>344>355>362 | not s.dead\[row.role\] → live(n) → row.role=="avatar" → fresh | set\_timer "depop", math.max(1,s.remaining\*1000), n |
| ensure · 324>367 | not s.dead\[row.role\] → not missing\[row.role\] | debug debug "spawn missing for "..row.role.."; retrying without advancing" |
| ensure · 372 | name=="Dust" and s.phase=="island" | find find c.boss |
| ensure · 372>374 | name=="Dust" and s.phase=="island" → live(n) | count count s.island |
| ensure · 376 | s.phase=="avatar" | save save |
| ensure · 377 | live(controller) | SetEntityVariable tag.."\_controller\_cycle", tostring(s.cycle) |
| start · - | — | find find c.controller |
| start · - | — | load load |
| start · 383 | live(controller) | set\_timer PULSE, 1000, controller |
| timer · - | — | ensure ensure |
| timer · - | — | set\_timer PULSE, math.max(1,delay\*1000), controller |
| island\_death · - | — | load load • sync\_trash\_mode sync\_trash\_mode |
| island\_death · 410 | s.phase=="island" and os.time()\>=s.deadline and trash.first\>=s.deadline | ensure ensure |
| island\_death · 415 | os.time()\>=s.deadline | ensure ensure |
| island\_death · - | — | SetEntityVariable tag.."\_native\_counted", tostring(s.cycle) |
| island\_death · - | — | point point pid |
| island\_death · 427>429 | cleared → name=="Wind" | transition transition "priest" |
| island\_death · 427>430 | cleared → name=="Smoke" | transition transition "champions" |
| island\_death · 427>431 | cleared → name=="Mist" | transition transition "fire" |
| island\_death · 427>432 | cleared → otherwise | transition transition "arch1" |
| island\_death · 433 | otherwise | save save |
| island\_death · - | — | ensure ensure |
| stage\_death · - | — | load load |
| stage\_death · 438>441 | s.phase~="island" and s.phase~="avatar" and s.phase~="cooldown" and s.phase~="failed" → os.time()\>=expires | ensure ensure |
| stage\_death · - | — | expected expected |
| stage\_death · 450 | s.phase=="priest" and role=="priest" | transition transition "traps" |
| stage\_death · 451 | s.phase=="traps" and all\_dead("sporadic",4) | transition transition "boss" |
| stage\_death · 452 | s.phase=="champions" and s.dead.champ5 and s.dead.champ10 and s.dead.champ15 and s.dead.champ21 | transition transition "boss" |
| stage\_death · 453 | s.phase=="fire" and all\_dead("fire",4) | transition transition "wind" |
| stage\_death · 454 | s.phase=="wind" and all\_dead("wind",4) | transition transition "boss" |
| stage\_death · 455 | s.phase:match("^arch") and role==s.phase | transition transition "adds"..s.phase:sub(-1) |
| stage\_death · 458>460 | s.phase:match("^adds") and all\_dead(s.phase.."\_",3) → otherwise | transition transition "arch"..(round+1) • transition transition "boss" |
| stage\_death · 461 | s.phase=="boss" and role=="boss" | transition transition s.real==1 and "avatar" or "cooldown" |
| stage\_death · 463 | s.phase=="avatar" and role=="avatar" | transition transition "cooldown" |
| stage\_death · 464 | otherwise | save save |
| stage\_death · - | — | ensure ensure |
| trap\_combat · - | — | load load |
| trap\_combat · - | — | save save • ensure ensure |
| avatar\_combat · - | — | load load |
| avatar\_combat · 477 | NPC.NPCTypeID==c.avatar and s.phase=="avatar" and tagged(NPC) | avatar\_clock avatar\_clock • save save |
| avatar\_timer · 483 | e.timer=="depop" | load load |
| avatar\_timer · 483>485 | e.timer=="depop" → s.phase=="avatar" and tagged(NPC) | transition transition "cooldown" |
| menacing\_timer · 490 | e.timer=="wake" | stop\_timer "wake" • unlock unlock NPC • set\_timer "move", 10000 |
| menacing\_timer · 493 | not NPC:IsEngaged() | find find 215387 • MoveTo loc\[1\], loc\[2\], loc\[3\], -1, false |
| erratic\_spawn · - | — | MoveTo move\[1\], move\[2\], move\[3\], -1, false • set\_timer "move", 10000 |
| erratic\_timer · - | — | load load |
| erratic\_timer · 505 | not active\_dust() | Depop false |
| erratic\_timer · 506 | not NPC:IsEngaged() | find find s.phase=="boss" and c.boss or 215400 |
| erratic\_timer · 506>508 | not NPC:IsEngaged() → live(boss) and boss:IsEngaged() | MoveTo boss.X, boss.Y, boss.Z-3, -1, false |
| reg · - | — | register\_npc\_event name event npc callback |
| M.install · - | — | reg reg Event.spawn, c.controller, start • reg reg Event.timer, c.controller, timer |
| M.install · - | — | reg reg Event.signal, c.controller, callback |
| M.install · 519 | not (name=="Mist" and npc==215450) | reg reg Event.death, npc, callback |
| M.install · - | — | reg reg Event.spawn, npc, callback |
| callback 520 · - | — | suppress\_trash suppress\_trash NPC |
| M.install · - | — | reg reg Event.death\_complete, npc, island\_death |
| M.install · - | — | reg reg Event.death, npc, callback • reg reg Event.death\_complete, npc, stage\_death |
| M.install · - | — | reg reg Event.combat, c.avatar, avatar\_combat • reg reg Event.timer, c.avatar, avatar\_timer |
| M.install · 527 | name=="Wind" | reg reg Event.combat, 215424, trap\_combat • reg reg Event.timer, 215386, menacing\_timer |
| M.install · 528 | name=="Dust" | reg reg Event.death, 215400, callback • reg reg Event.spawn, 215402, erratic\_spawn • reg reg Event.timer, 215402, erratic\_timer • reg reg Event.spawn, c.marker, callback |
| callback 536 · 528 | name=="Dust" | load load |
| callback 536 · 528>538 | name=="Dust" → s.phase~="avatar" and s.phase~="boss" | point point c.boss\_point |
| M.install · - | — | start {self=find(c.controller)} • find find c.controller |

## Q02559

**air trash retention** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/air_trash_retention.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| M.restore\_guild · - | — | set\_data key, (revision+1).."\|"..os.time() |
| t:Save · - | — | set\_data self.key, table.concat({"2",self.epoch,self.active and 1 or 0, self.first,self.deadline,ids\_text(self.dead),self.reset\_at,ids\_text(self.pending)},"\|"), "172800" |
| t:Save · - | — | ids\_text ids\_text self.dead • ids\_text ids\_text self.pending |
| t:Refresh · 49 | fields\[1\]=="1" and #fields==4 | parse\_ids parse\_ids fields\[4\] |
| t:Refresh · 51 | fields\[1\]=="2" and #fields==8 | parse\_ids parse\_ids fields\[6\] • parse\_ids parse\_ids fields\[8\] |
| t:Suppress · 84 | live(n) and self:Held(n.SpawnPointID) | Depop false |

## Q02560

**air trash spawns** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/air_trash_spawns.lua)

See the source for control flow or shared behavior.

## Q02561

**client ext** · dialogue, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/client_ext.lua)

Source text matches [T02348](../../zones/lua_modules/t-lua_modules.md#t02348). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02562

**command** · dialogue, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/command.lua)

Source text matches [T02349](../../zones/lua_modules/t-lua_modules.md#t02349). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02563

**directional** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/directional.lua)

Source text matches [T02350](../../zones/lua_modules/t-lua_modules.md#t02350). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02564

**earth ring guard** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/earth_ring_guard.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| g:arm · - | — | set\_timer "earth\_guard", 5000, self.owner |
| g:track · - | — | live live n |
| g:track · - | — | SetEntityVariable key, token |
| g:spawn · - | — | spawn2 ... |
| g:spawn · 42>43 | not self.active → n and n.valid | Depop |
| g:once · - | — | SetEntityVariable key.."\_dead", "1" |
| g:tick · 82>85 | not self.checked → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(typ) | fail fail "untracked encounter NPCs after reload" |
| g:tick · 91 | os.time()\>=self.deadline | fail fail "98-minute attempt expired" |
| g:tick · 96>98 | otherwise → os.time()-r.missing\>=30 | fail fail "required NPC type="..r.typ.." entity="..r.id.." missing without a confirmed kill" |
| callback 105 · 107 | not ok | fail fail "encounter callback failed: "..tostring(err) |

## Q02565

**earth ring progress** · dialogue, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/earth_ring_progress.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| M.announce · 7 | count == math.ceil(total \* 0.5) | [L8 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/earth_ring_progress.lua#L8) variable |
| M.announce · 9 | nearlyDone and count == math.ceil(total \* 0.9) | [L10 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/earth_ring_progress.lua#L10) variable |

## Q02566

**entity list ext** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/entity_list_ext.lua)

Source text matches [T02351](../../zones/lua_modules/t-lua_modules.md#t02351). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02567

**flagging travel** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/flagging_travel.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Set · - | — | SetEntityVariable PREFIX .. key, tostring(value) |
| Bind · - | — | Get Get flagger, "deadline" |
| Bind · - | — | Set Set npc, "deadline", deadline |
| Bind · - | — | Set Set npc, "flagger", flagger.ID |
| M.CanUse · - | — | Get Get npc, "fixed\_deadline" |
| M.CanUse · 19>21 | fixed\_deadline → remaining \<= 0 | Depop |
| M.CanUse · 19 | fixed\_deadline | set\_timer TIMER, math.min(10000, remaining \* 1000), npc |
| M.CanUse · - | — | Get Get npc, "deadline" |
| M.CanUse · 30 | deadline | Get Get npc, "flagger" |
| M.CanUse · 30>32 | deadline → os.time() \>= deadline or not Live(flagger) or flagger.NPCTypeID ~= tonumber(Get(npc, "final\_type")) or tonumber(Get(flagger, "deadline")) ~= deadline | Depop |
| M.CanUse · - | — | set\_timer TIMER, 10000, npc |
| M.StartFixed · - | — | Get Get npc, "fixed\_deadline" |
| M.StartFixed · 47 | not current or deadline \< current | Set Set npc, "fixed\_deadline", deadline |
| M.StartFixed · - | — | stop\_timer "depop", npc |
| M.Start · 53 | Get(npc, "final\_type") == "" | Set Set npc, "final\_type", final\_type |
| M.Start · - | — | stop\_timer "depop", npc |
| M.Start · 56>58 | Get(npc, "deadline") == "" → Live(flagger) | Bind Bind npc, flagger |
| M.OpenWindow · 63 | Get(flagger, "deadline") == "" | Set Set flagger, "deadline", os.time() + seconds |
| M.OpenWindow · 66 | Live(npc) and types\[npc.NPCTypeID\] and tonumber(Get(npc, "final\_type")) == flagger.NPCTypeID | Bind Bind npc, flagger • set\_timer TIMER, 10000, npc |

## Q02568

**general ext** · dialogue, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/general_ext.lua)

**Inputs** · warrior / cleric / paladin / ranger / shadowknight \| shadow knight / druid / monk / bard / rogue / shaman / necro / wizard / mage \| magician / enchanter / beastlord / human / barbarian / erudite / wood elf \| wood-elf / high elf \| high-elf / dark elf \| dark-elf / half elf \| half-elf / dwarf / troll / ogre / halfling / gnome / iksar / vah shir \| vahshir / female / male / agnostic / bertox / brell / cazic / erollisi / fizzle / innoruuk / karana / mithaniel / prexus / quellious / rallos / rodect / solusek / tribunal / tunare / veeshan / paineel \| erudin / qeynos / halas / rivervale / freeport / neriak \| grobb / oggok / kaladim / kelethin / felwithe / akanon / cabilis / sharvahl \| shar vahl / class / race / gender / deity / city / stats

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| eq.SelfCast · - | — | Spell Spell spell\_id |
| eq.FindRebornData · 241>243 | has\_data or warn\_on\_empty → class == -1 and required\_fields:findi("class") | [L245 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/general_ext.lua#L245) \[class\] · choose, class |
| eq.FindRebornData · 241>247 | has\_data or warn\_on\_empty → race == -1 and required\_fields:findi("race") | [L249 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/general_ext.lua#L249) \[race\] · choose, race |
| eq.FindRebornData · 241>251 | has\_data or warn\_on\_empty → gender == -1 and required\_fields:findi("gender") | [L253 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/general_ext.lua#L253) \[gender\] · choose, gender |
| eq.FindRebornData · 241>255 | has\_data or warn\_on\_empty → deity == -1 and required\_fields:findi("deity") | [L257 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/general_ext.lua#L257) \[deity\] · choose, deity |
| eq.FindRebornData · 241>259 | has\_data or warn\_on\_empty → city == -1 and required\_fields:findi("city") | [L261 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/general_ext.lua#L261) \[home city\] · choose, city, home |
| eq.FindRebornData · 241>263 | has\_data or warn\_on\_empty → stats\_total == 0 and required\_fields:findi("stats") | [L265 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/general_ext.lua#L265) \[attribute points\] · Example, 10, attribute, choose, points |

## Q02569

**items** · dialogue, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/items.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| items.check\_turn\_in · 30>39>40 | keepitems == 1 → add ~= nil and add.valid and trade\_check\[curkey\] ~= nil and trade\_check\[curkey\] ~= 0 → trade\_check\[curkey\] == add.ID | AddQuestLoot add.ID, add.Charges |
| items.check\_turn\_in · 30>39>40>49>51>52 | keepitems == 1 → add ~= nil and add.valid and trade\_check\[curkey\] ~= nil and trade\_check\[curkey\] ~= 0 → trade\_check\[curkey\] == add.ID → text ~= nil or emote ~= nil → required\_items ~= 0 → text ~= nil | [L53 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/items.lua#L53) variable |
| items.check\_turn\_in · 30>39>40>49>51>54 | keepitems == 1 → add ~= nil and add.valid and trade\_check\[curkey\] ~= nil and trade\_check\[curkey\] ~= 0 → trade\_check\[curkey\] == add.ID → text ~= nil or emote ~= nil → required\_items ~= 0 → emote ~= nil | [L55 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/items.lua#L55) variable |
| items.check\_turn\_in · 85>90>93>94 | trade\_check\[key\] ~= nil and trade\_check\[key\] ~= 0 → inst ~= nil and inst.valid → trade\_check\[key\] == itemid → keepitems == 0 | ItemInst ItemInst |
| items.check\_turn\_in · 85>90>93>99>101 | trade\_check\[key\] ~= nil and trade\_check\[key\] ~= 0 → inst ~= nil and inst.valid → trade\_check\[key\] == itemid → keepitems == 0 and text ~= nil → required\_items ~= 0 | [L102 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/items.lua#L102) variable |
| items.check\_turn\_in · 191 | keepitems == 1 | DeleteQuestLoot item1, item2, item3, item4 |
| items.check\_turn\_in\_nomq · 234>243>244 | keepitems == 1 → add ~= nil and add.valid and trade\_check\[curkey\] ~= nil and trade\_check\[curkey\] ~= 0 → trade\_check\[curkey\] == add.ID | AddQuestLoot add.ID, add.Charges |
| items.check\_turn\_in\_nomq · 234>243>244>252>254>255 | keepitems == 1 → add ~= nil and add.valid and trade\_check\[curkey\] ~= nil and trade\_check\[curkey\] ~= 0 → trade\_check\[curkey\] == add.ID → text ~= nil or emote ~= nil → required\_items ~= 0 → text ~= nil | [L256 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/items.lua#L256) variable |
| items.check\_turn\_in\_nomq · 234>243>244>252>254>257 | keepitems == 1 → add ~= nil and add.valid and trade\_check\[curkey\] ~= nil and trade\_check\[curkey\] ~= 0 → trade\_check\[curkey\] == add.ID → text ~= nil or emote ~= nil → required\_items ~= 0 → emote ~= nil | [L258 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/items.lua#L258) variable |
| items.check\_turn\_in\_nomq · 288>293>296>297 | trade\_check\[key\] ~= nil and trade\_check\[key\] ~= 0 → inst ~= nil and inst.valid → trade\_check\[key\] == itemid → keepitems == 0 | ItemInst ItemInst |
| items.check\_turn\_in\_nomq · 288>293>296>302>304 | trade\_check\[key\] ~= nil and trade\_check\[key\] ~= 0 → inst ~= nil and inst.valid → trade\_check\[key\] == itemid → keepitems == 0 and text ~= nil → required\_items ~= 0 | [L305 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/items.lua#L305) variable |
| items.check\_turn\_in\_nomq · 394 | keepitems == 1 | DeleteQuestLoot item1, item2, item3, item4 |
| items.return\_items · 420>425>432 | inst ~= nil and inst.valid → not npc:GetQuestLoot(itemid) → otherwise | SummonItem none · charges, 9999, true |
| items.return\_items · 420>425>432>435>436 | inst ~= nil and inst.valid → not npc:GetQuestLoot(itemid) → otherwise → npc:CanTalk() → not text | [L437 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/items.lua#L437) item · variable |
| items.return\_items · 420>425>432>435>438 | inst ~= nil and inst.valid → not npc:GetQuestLoot(itemid) → otherwise → npc:CanTalk() → text ~= "" | [L439 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/items.lua#L439) variable |
| items.return\_items · 475 | money == true | AddMoneyToPP trade.copper, trade.silver, trade.gold, trade.platinum, true |
| items.count\_handed\_item · 501>502>511>514>515 | inst ~= nil and inst.valid → inst.ID \> 0 and (itemid1 == inst.ID or itemid2 == inst.ID or itemid3 == inst.ID or itemid4 == inst.ID or itemid5 == inst.ID or itemid6 == inst.ID or itemid7 == inst.ID or itemid8 == inst.ID) → min\_count \> 1 → count \< min\_count and (text ~= nil or emote ~= nil) → text ~= nil | [L516 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/items.lua#L516) variable |
| items.count\_handed\_item · 501>502>511>514>517 | inst ~= nil and inst.valid → inst.ID \> 0 and (itemid1 == inst.ID or itemid2 == inst.ID or itemid3 == inst.ID or itemid4 == inst.ID or itemid5 == inst.ID or itemid6 == inst.ID or itemid7 == inst.ID or itemid8 == inst.ID) → min\_count \> 1 → count \< min\_count and (text ~= nil or emote ~= nil) → emote ~= nil | [L518 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/items.lua#L518) variable |
| items.count\_handed\_item · 534>537>539>541 | min\_count \> 1 → remainder \<= 1 and remainder ~= 0 → mq\_loot\["item" .. i\] ~= nil → mqitem ~= nil and mqitem.valid | AddQuestLoot mqitem.ID, mqitem.Charges |
| items.count\_handed\_item · 565 | clear\_loot | DeleteQuestLoot itemid1, itemid2, itemid3, itemid4 |
| items.count\_handed\_item · 565>569 | clear\_loot → itemid5 \> 0 | DeleteQuestLoot itemid5, itemid6, itemid7, itemid8 |

## Q02570

**knowledge protection trade** · dialogue, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/knowledge_protection_trade.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| module.ReturnProtectedItems · 40 | returned | [L41 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/knowledge_protection_trade.lua#L41) supposed, someone, things, knows · question |

## Q02571

**mob ext** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/mob_ext.lua)

Source text matches [T02354](../../zones/lua_modules/t-lua_modules.md#t02354). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02572

**newgameplus** · dialogue, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua)

**Inputs** · warrior / cleric / paladin / ranger / shadowknight \| shadow knight / druid / monk / bard / rogue / shaman / necro / wizard / mage \| magician / enchanter / beastlord / human / barbarian / erudite / wood elf \| wood-elf / high elf \| high-elf / dark elf \| dark-elf / half elf \| half-elf / dwarf / troll / ogre / halfling / gnome / iksar / vah shir \| vahshir / female / male / agnostic / bertox / brell / cazic / erollisi / fizzle / innoruuk / karana / mithaniel / prexus / quellious / rallos / rodcet / solusek / tribunal / tunare / veeshan / paineel \| erudin / qeynos / halas / rivervale / freeport / neriak \| grobb / oggok / kaladim / kelethin / felwithe / akanon / cabilis / sharvahl \| shar vahl

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ng.ValidateInput · 232>234 | data.class == -1 → has\_input and warn and not data.class\_warned | [L236 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L236) \[class\] · choose, class |
| ng.ValidateInput · 240>242 | data.race == -1 → has\_input and warn and not data.race\_warned | [L244 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L244) \[race\] · choose, race |
| ng.ValidateInput · 248>250 | data.gender == -1 → has\_input and warn and not data.gender\_warned | [L252 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L252) \[gender\] · choose, gender |
| ng.ValidateInput · 256>258 | data.deity == -1 → has\_input and warn and not data.deity\_warned | [L260 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L260) \[deity\] · choose, deity |
| ng.ValidateInput · 264>266 | data.city == -1 → has\_input and warn and not data.city\_warned | [L268 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L268) \[home city\] · choose, city, home |
| ng.ValidateInput · 272>274 | data.stats\_total == 0 → has\_input and warn and not data.stats\_warned | [L276 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L276) \[attribute points\] · Example, 10, attribute, choose, points |
| ng.PrintModes · - | — | [L298 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L298) Plus, Options, newgame |
| ng.PrintModes · 301 | is\_match | [L302 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L302) \[Unlocked\] · Unlocked · variable |
| ng.PrintModes · 303 | otherwise | [L304 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L304) \[Locked\] · Locked · variable |
| ng.HandleReborn · 413 | not ng.HasAnyOptions(e, definitions) | [L414 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L414) Begone, experience, reborn, lack · standing |
| ng.HandleReborn · - | — | [L420 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L420) gender, class, deity, stats, city |
| ng.HandleReborn · 423 | not has\_input | [L425 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L425) \[reborn / race / class / gender / deity / home city / attribute points\] · Through, Discord, Fear, Reborn, Speak, perseverance, attribute, beginning, equipment, sacrifice · directions · variable |
| ng.HandleReborn · 423>427 | not has\_input → player.NGRespecsRemaining \> 0 | [L428 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L428) Upon, performing, location, faction, intact, remain |
| ng.HandleReborn · 423>429 | not has\_input → otherwise | [L430 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L430) 10, location, faction, intact, remain, spells |
| ng.HandleReborn · 423>433 | not has\_input → player.Level \>= rebirthTitleLevel | [L434 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L434) Norrathian, indicating, surname's, possible, changed, numeral |
| ng.HandleReborn · 423>435 | not has\_input → otherwise | [L436 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L436) changed, process, surname, result • [L437 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L437) Reborn, ineligible, currently, increment, numeral, perform · variable |
| ng.HandleReborn · - | — | [L453 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/newgameplus.lua#L453) combination, available, reborn |

## Q02573

**npc ext** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/npc_ext.lua)

Source text matches [T02355](../../zones/lua_modules/t-lua_modules.md#t02355). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02574

**pop internal access** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/pop_internal_access.lua)

See the source for control flow or shared behavior.

## Q02575

**pop raid willing** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/pop_raid_willing.lua)

See the source for control flow or shared behavior.

## Q02576

**pop spell turnins** · dialogue, quest lead, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/pop_spell_turnins.lua)

**Inputs** · ^\[PIR\]\|

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| review · - | — | [L9 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/pop_spell_turnins.lua#L9) parchment, uncertain, delivery, contact, hailing |
| callback 14 · - | — | set\_data name, value |
| hold · - | — | key key client |
| hold · 31 | not save(name, pending .. id .. ":" .. charges .. ";") | review review client |
| module.Claim · - | — | key key player |
| module.Claim · 43 | pending:sub(1, 2) ~= "P\|" | review review player |
| module.Claim · 45 | pending == "" or pending:gsub("%d+:%d+;", "") ~= "" | review review player |
| module.Claim · - | — | ItemInst ItemInst id, charges |
| module.Claim · 58 | not save(name, "I\|" .. pending) | review review player |
| module.Claim · - | — | SummonItem variable id · charges, slot, true |
| module.Claim · 61 | not delivered.valid or delivered.ID ~= id or delivered.Charges ~= charges | review review player |
| module.Claim · 62 | eq.get\_data(name) ~= "I\|" .. pending | review review player |
| module.Claim · 63 | not save(name, rest ~= "" and "P\|" .. rest or "") | review review player |
| module.Claim · - | — | [L65 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/pop_spell_turnins.lua#L65) receive · variable |
| module.Claim · 67 | pending ~= "" | [L68 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/pop_spell_turnins.lua#L68) parchment, collect, turn-in, planar, vendor · request, greeting |
| module.ReturnProtectedItems · 77 | item and item.valid and turn\_ins\[item.ID\] | hold hold player, item.ID, math.max(1, item.Charges) |
| module.RejectMultipleTurnIns · - | — | [L96 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/pop_spell_turnins.lua#L96) parchment, hand, rune · request |
| module.Reward · - | — | ItemInst ItemInst reward\_id, 1 |
| module.Reward · 113 | not reward.valid | [L115 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/pop_spell_turnins.lua#L115) parchment, prepare, return, saved, spell · request |
| module.Reward · - | — | hold hold player, reward\_id, 1 |
| module.Reward · - | — | QuestReward none · XP 0 · coin 0c 0s 0g 0p |

## Q02577

**potime cycle** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/potime_cycle.lua)

See the source for control flow or shared behavior.

## Q02578

**projection eligibility** · dialogue, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/projection_eligibility.lua)

**Inputs** · flagstatus / true

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| Set · - | — | SetEntityVariable PREFIX .. key, tostring(value) |
| Number · - | — | Get Get npc, key |
| M.Notice · - | — | Set Set npc, "notice\_" .. key, 1 |
| M.Notice · 32 | client.valid and client.GM | [L32 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/projection_eligibility.lua#L32) variable |
| Capture · - | — | Client Client mob |
| Capture · - | — | Add Add client |
| Capture · 55>57 | c.valid → (context.rid \> 0 and r.valid and r.ID == context.rid) or (context.gid \> 0 and g.valid and g.ID == context.gid) | Add Add c |
| Bind · - | — | Set Set npc, "raid", context.rid • Set Set npc, "group", context.gid • Set Set npc, "solo", context.cid |
| Bind · - | — | Set Set npc, "characters", "\|" .. table.concat(context.characters, "\|") .. "\|" |
| Bind · - | — | Set Set npc, "ready", 1 |
| M.OnSpawn · 76 | Get(npc, "expires") == "" | Set Set npc, "expires", os.time() + seconds • Set Set npc, "paused", 0 |
| M.OnSpawn · 79 | Get(npc, "count") == "" | Set Set npc, "count", 0 |
| M.Spawn · - | — | Capture Capture killer |
| M.Spawn · - | — | spawn2 npc\_type, grid, unused, x, y, z, heading |
| M.Spawn · - | — | Bind Bind npc, context |
| M.OnSignal · - | — | Bind Bind NPC, Capture(eq.get\_entity\_list():GetMob(e.signal)) • Capture Capture eq.get\_entity\_list():GetMob(e.signal) |
| M.Count · - | — | Number Number npc, "count" |
| M.ShowStatus · 104 | Get(NPC, "count") == "" | [L105 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/projection_eligibility.lua#L105) \[Flagger\] · Flagger, Use, projection, loading, helper, fresh, saved |
| M.ShowStatus · - | — | Get Get NPC, "paused" |
| M.ShowStatus · - | — | Number Number NPC, "remaining" |
| M.ShowStatus · - | — | Number Number NPC, "expires" |
| M.ShowStatus · - | — | [L112 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/projection_eligibility.lua#L112-L115) \[Flagger %d\] · Flagger, Bound, Claims, Lifetime, 1, remaining, seconds, paused, ready, used · variable |
| M.ShowStatus · - | — | Get Get NPC, "ready" |
| M.SaveCount · - | — | Set Set npc, "count", count |
| M.OnCombat · 120 | joined and Get(npc, "paused") ~= "1" | Set Set npc, "remaining", math.max(0, Number(npc, "expires") - os.time()) • Number Number npc, "expires" • Set Set npc, "paused", 1 |
| M.OnCombat · 123 | not joined and Get(npc, "paused") == "1" | Set Set npc, "expires", os.time() + Number(npc, "remaining") • Number Number npc, "remaining" • Set Set npc, "paused", 0 • set\_timer "depop", Number(npc, "remaining") \* 1000, npc • Number Number npc, "remaining" |
| M.CanFlag · - | — | Client Client mob |
| M.CanFlag · - | — | Get Get npc, "paused" • Number Number npc, "remaining" |
| M.CanFlag · - | — | Number Number npc, "expires" |
| M.CanFlag · 133 | remaining \<= 0 | Depop |
| M.CanFlag · 134 | Get(npc, "paused") ~= "1" | set\_timer "depop", remaining \* 1000, npc |
| M.CanFlag · - | — | Get Get npc, "characters" |

## Q02579

**quintessence progression** · dialogue, quest lead, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/quintessence_progression.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| M.Complete · 39 | qglobals\[flag\[1\]\] ~= flag\[2\] | set\_global flag\[1\], flag\[2\], 5, "F" |
| M.Complete · 46 | qglobals\[name\] | delete\_global name |
| M.Complete · 53 | not client:HasZoneFlag(zone) | SetZoneFlag zone |
| M.Complete · 58 | changed | [L59 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/quintessence_progression.lua#L59) Quintessence, Elements, Activate, Plane, Innovation, Time, progression, completes, yourself, earlier, machine |

## Q02580

**self found enchant bars** · dialogue, quest lead, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua)

**Inputs** · Hail / enchantments / metal / mana vials / bar\_data.bar\_name \| Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| enchant\_bars.\_check\_bar\_type · 10>15>16 | other.Level \>= required\_level → plat\_remaining \>= plat\_cost and reagent\_count \> 0 → require\_cast | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L17) Behold, Use, transformation, enchantment, intellect, testament, complete · directions • CastSpell 667, self.ID |
| enchant\_bars.\_check\_bar\_type · 10>15>19 | other.Level \>= required\_level → plat\_remaining \>= plat\_cost and reagent\_count \> 0 → otherwise | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L20) See source |
| enchant\_bars.\_check\_bar\_type · 10>15 | other.Level \>= required\_level → plat\_remaining \>= plat\_cost and reagent\_count \> 0 | QuestReward variable reward\_id · XP 0 · coin 0c 0s 0g 0p |
| enchant\_bars.\_check\_bar\_type · 10 | other.Level \>= required\_level | SummonItem variable bar\_id · 1, 9999, true |
| enchant\_bars.\_get\_bar\_data · - | — | [L91 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L91) Large, Block, Clay |
| enchant\_bars.\_get\_bar\_data · - | — | [L100 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L100) Large, Brick, Mithril |
| enchant\_bars.\_get\_bar\_data · - | — | [L109 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L109) Large, Brick, Adamantite |
| enchant\_bars.\_get\_bar\_data · - | — | [L118 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L118) Large, Brick, High, Quality, Ore |
| enchant\_bars.\_get\_bar\_data · - | — | [L127 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L127) Large, Brick, Brellium |
| enchant\_bars.check\_bars\_quest\_dialogue · 184>193 | is\_self\_found → message:findi("Hail") | [L194 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L194) \[enchantments\] · enchantments · question |
| enchant\_bars.check\_bars\_quest\_dialogue · 184>195 | is\_self\_found → message:findi("enchantments") | [L196 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L196) \[metal and ore / mana vials\] · enchantments, enchanted, looking, seeking, metal · question |
| enchant\_bars.check\_bars\_quest\_dialogue · 184>197 | is\_self\_found → message:findi("metal") | [L198 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L198) \[silver / electrum / gold / platinum / velium / clay / mithril / adamantite / steel / brellium\] · Which, enchantment, adamantite, metallurgy, mysteries, brellium · directions, trade, question |
| enchant\_bars.check\_bars\_quest\_dialogue · 184>199>200 | is\_self\_found → message:findi("mana vials") → eq.is\_the\_scars\_of\_velious\_enabled() | [L201 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L201) \[viscous mana / cloudy mana / clear mana / distilled mana / purified mana\] · Enchanted, Which, transformation, concentrated, formulations, distilled, substance · directions, question |
| enchant\_bars.check\_bars\_quest\_dialogue · 184>199>202 | is\_self\_found → message:findi("mana vials") → otherwise | [L203 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L203) \[viscous mana / cloudy mana / clear mana / distilled mana\] · Enchanted, Which, transformation, concentrated, formulations, distilled, substance · directions, question |
| enchant\_bars.check\_bar\_quest\_dialogue · 211>212 | message:findi(bar\_data.bar\_name) and not message:findi("Hail") → other.Level \>= bar\_data.required\_level | [L216 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L216) variable |
| enchant\_bars.check\_bar\_quest\_dialogue · 211>217 | message:findi(bar\_data.bar\_name) and not message:findi("Hail") → otherwise | [L218 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_enchant_bars.lua#L218) inexperienced, dabbling, aren't, magic · question |

## Q02581

**self found imbue gems** · dialogue, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua)

**Inputs** · Hail / subject:gsub("(%W)", "%%%1") \| (%W) \| %%%1 / quest\_datum.keyword

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| module.hail\_dialog · 10>11 | message:findi("Hail") and (not quests.is\_pop\_content or eq.is\_the\_planes\_of\_power\_enabled()) → quests.is\_agnostic | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L12) essence, search · question · variable |
| module.hail\_dialog · 10>13 | message:findi("Hail") and (not quests.is\_pop\_content or eq.is\_the\_planes\_of\_power\_enabled()) → otherwise | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L14) follower · question · variable |
| module.check\_dialog · 28>35 | message:findi(subject:gsub("(%W)", "%%%1")) → #keywords ~= 0 | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L36) essence, rituals, imbued · variable |
| module.check\_dialog · 42 | message:findi(quest\_datum.keyword) and (not quest\_datum.is\_pop\_content or eq.is\_the\_planes\_of\_power\_enabled()) | [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L47) platinum, essence, imbue · request, trade · variable |
| module.check\_turn\_in · 66 | (not quest\_datum.is\_pop\_content or eq.is\_the\_planes\_of\_power\_enabled()) and platinum quest\_datum.plat\_cost | [L68 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L68) essence, imbued · request · variable • SummonCursorItem variable quest\_datum.reward\_id · 1 • CastSpell 667, self.ID |
| file · - | — | [L116 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L116) Storm, Rider, Blood · conflict |
| file · - | — | [L145 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L145) Alkaline, Etched, Stone |
| file · - | — | [L188 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L188) Nightmare, Mephit, Blood · conflict |
| file · - | — | [L264 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L264) War, Wraith, Blood · conflict |
| file · - | — | [L395 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L395) diamond, water |
| file · - | — | [L405 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L405) Water, Mephit, Blood · conflict |
| file · - | — | [L411 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L411) diamond, fire |
| file · - | — | [L421 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L421) Fire, Mephit, Blood · conflict |
| file · - | — | [L427 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L427) diamond |
| file · - | — | [L437 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L437) Air, Mephit, Blood · conflict |
| file · - | — | [L443 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L443) diamond, earth |
| file · - | — | [L453 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_imbue_gems.lua#L453) Earth, Mephit, Blood · conflict |

## Q02582

**self found mind melt** · dialogue, quest lead, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_mind_melt.lua)

**Inputs** · mind melt / fair trade

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| module.check\_dialog · 14 | message:findi("mind melt") and is\_level\_requirement\_met | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_mind_melt.lua#L15) \[fair trade\] · Mind, Rogue, Extraordinaire, hibernal, journey, poison, trade, fair · directions, question |
| module.check\_dialog · 17 | message:findi("mind melt") and not is\_level\_requirement\_met | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_mind_melt.lua#L18) Mind, Extras, poison, melt, seek, weak · directions, question |
| module.check\_dialog · 20 | message:findi("fair trade") and is\_level\_requirement\_met | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_mind_melt.lua#L21) Death, Mineral, Salts, Drop, Mercury, Othmir, Fur, Cap, Velium, Mastodon, Gold, 5555, Coins, poison · trade, conflict |
| module.check\_turn\_in · 43 | Mt. Death Mineral Salts #16972 + Drop of Mercury #22517 + Othmir Fur Cap #24989 + Velium Mastodon Fur #26998 + gold 5555 | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_mind_melt.lua#L44) bother, poison, trade, poor, warm · request • QuestReward Mind Melt #14098 · XP 0 · coin 0c 0s 0g 0p |

## Q02583

**self found rebreathers** · dialogue, quest lead, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_rebreathers.lua)

**Inputs** · rebreather

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| module.check\_dialog · 6>7>8 | is\_self\_found → message:findi("rebreather") → is\_warrior and other.Level \>= 46 | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_rebreathers.lua#L9) Rebreathers, Extras, Platinum, 5750, Coins, trade, call, seek · directions, trade, question |
| module.check\_dialog · 6>7>10 | is\_self\_found → message:findi("rebreather") → otherwise | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_rebreathers.lua#L11) Rebreathers, Extras, seek, weak · directions, question |
| module.check\_turn\_in · 24>25>26 | is\_self\_found → is\_warrior and other.Level \>= 46 → platinum 5750 | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/self_found_rebreathers.lua#L27) rebreather, trade, deep, poor, rich · request • QuestReward Rebreather #16889 · XP 0 · coin 0c 0s 0g 0p |

## Q02584

**string ext** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/string_ext.lua)

**Inputs** · %a

Source text matches [T02356](../../zones/lua_modules/t-lua_modules.md#t02356). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02585

**thread manager** · module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/thread_manager.lua)

Source text matches [T02357](../../zones/lua_modules/t-lua_modules.md#t02357). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02586

**title manager** · dialogue, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua)

**Inputs** · set lastname / remove surname / correct

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| t.HandleName · 60>61 | e.message:findi("remove surname") → e.message:findi("correct") | [L63 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L63) removed, surname |
| t.HandleName · 60>64 | e.message:findi("remove surname") → otherwise | [L65 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L65) Repeat, 7, cooldown, correct', between, confirm, message · question |
| t.PrintOptions · 89 | has\_titles | [L90 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L90) Decide, titles, adorn, suit · variable |
| t.PrintOptions · 91 | otherwise | [L92 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L92) Venture, challenges, define, legacy, renown, titles · variable |
| t.PrintOptions · 98 | count == 0 | [L99 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L99) Available, None, components |
| t.PrintOptions · 98>100 | count == 0 → cur\_lastname and cur\_lastname:len() \> 0 | [L101 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L101) lastname', lastname, current, clear • [L102 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L102) applied, confirm, chance, choice |
| t.PrintOptions · 104 | otherwise | [L105 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L105) combinations, following, choose, create, words • [L107 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L107) variable • [L122 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L122) applied, confirm, chance, choice |
| t.PrintOptions · 104>109 | otherwise → count \> 1 | [L110 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L110) combinations, certain, orders, words, used |
| t.PrintOptions · 104>112 | otherwise → cur\_lastname and cur\_lastname:len() \> 0 | [L113 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L113) Say, lastname', followed, choose, empty, order |
| t.PrintOptions · 104>114 | otherwise → otherwise | [L115 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L115) Say, lastname', followed, choose, order, words |
| t.PrintOptions · 104>117 | otherwise → not cur\_profile\_lastname or cur\_profile\_lastname:len() == 0 | [L118 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L118) 7, combination, cooldown, between, surname, create |
| t.PrintOptions · 104>119 | otherwise → otherwise | [L120 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L120) Say, 7, cooldown, surname', between, surname, choose |
| t.TryApply · 146>151 | state.names\[word\] → tag == blocked\_tag | [L152 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L152) position, allowed, used · variable |
| t.TryApply · 167 | not t.ignored\_words\[word\] | [L168 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L168) Unknown, keyword, used · variable |
| t.TryApply · 173 | builder:len() \> 31 | [L174 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L174) shorter, pick |
| t.TryApply · 179 | not confirmed | [L180 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L180) Repeat, continue, correct', message, become, full · question · variable |
| t.TryApply · 181 | otherwise | [L187 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/title_manager.lua#L187) variable |

## Q02587

**velious quest helper** · dialogue, quest lead, module · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/velious_quest_helper.lua)

**Inputs** · trigger

Source text matches [T02358](../../zones/lua_modules/t-lua_modules.md#t02358). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

