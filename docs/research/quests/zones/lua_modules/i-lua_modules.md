# lua\_modules · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[bloody shank](#i08025) · [coldain ring war](#i08026) · [fangnash astray](#i08027) · [items](#i08028) · [qeynos badge](#i08029) · [whistling fists](#i08030) · [zone assistance](#i08031)

## I08025

**bloody shank** · module · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/bloody_shank.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| bloody\_shank.call\_bodyguard · 6 | math.random(5) == 1 | unique\_spawn a\_halfling\_bodyguard · 990756, 0, 0, NPC.X + 4, NPC.Y, NPC.Z, NPC.Heading |
| bloody\_shank.bodyguard\_spawn · - | — | set\_timer "bodyguard\_depart", 120000 |
| bloody\_shank.bodyguard\_spawn · - | — | attack player.Name |
| bloody\_shank.bodyguard\_timer · 17 | e.timer == "bodyguard\_depart" | stop\_timer "bodyguard\_depart" • depop |

## I08026

**coldain ring war** · dialogue, quest lead, module · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua)

**Inputs** · true \| hail / true \| for the dain attack / true \| churn protect me / true \| corbin attack / true \| true \| for the dain attack

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) Narandi's, Dain, unsheathes, gracious, certain, present, require • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) Narandi, Thurgadin, Honor, praises, battle, crown, grace, halls • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) Narandi's, Hmm, earring, glowing, special, unhooks, earned · gratitude • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) Selia, Rather, New, Tanaan, collectively, enchantments, comprising, confidence, crusaders · greeting • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) Congratulations, Brell, Farewell, couldn't, friends, protect, removes, returns • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) Bastard, Hope, dismembered, knocking, brother, killed, socket • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) Thurgadin, Kromrif, offensive, citizens, marching, towards, danger · request, warning • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) Dain, Frostreaver, Fourth, Coldain, Children, immediately, unseasoned, authority, travelers, disabled · conflict • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) Hero, Dain, alongside, outlander, endeavor, newcomer, soldiers · request, gratitude • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) Brell, Nor, Colin, Dain, Through, slaughtered, forefather, centuries, sacrifice, heathens • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) Kromrif, Coldain, Brell, shackled, together, promise, beasts, better · standing, conflict, question • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) positions, troops • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) garadain, side • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) assist, dobbin • [L3 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L3) protect, churn |
| clear\_pools · - | — | spawn\_condition "greatdivide", 0, group.condition, 0 |
| clear\_pools · - | — | spawn\_condition "greatdivide", 0, data.spearmanCondition, 0 |
| clear\_outcomes · - | — | spawn\_condition "greatdivide", 0, data.boss.condition, 0 |
| clear\_outcomes · - | — | spawn\_condition "greatdivide", 0, data.boss.aldikar.condition, 0 |
| clear\_outcomes · - | — | spawn\_condition "greatdivide", 0, role.condition, 0 |
| clear\_defenders · - | — | spawn\_condition "greatdivide", 0, id, 0 |
| war.fail · - | — | set\_global "coldainWarPhase", "failed", 3, "F" |
| war.fail · - | — | clear\_pools clear\_pools |
| war.fail · - | — | clear\_outcomes clear\_outcomes |
| war.fail · - | — | clear\_defenders clear\_defenders |
| war.fail · - | — | spawn\_condition "greatdivide", 0, id, 0 |
| war.fail · - | — | set\_timer "war\_reset", data.failureResetMs |
| war.fail · - | — | [L30 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L30) Thurgadin, defense, failed |
| war.begin · - | — | stop\_timer "staging\_deadline" |
| war.begin · - | — | set\_global "coldainWarStarted", "1", 3, "F" |
| war.begin · - | — | set\_global "coldainWarWave", "0", 3, "F" |
| war.begin · - | — | spawn\_condition "greatdivide", 0, data.defenders.conditions.commander, 1 |
| war.begin · - | — | spawn\_condition "greatdivide", 0, data.defenders.stageCommanderCondition, 0 |
| war.begin · - | — | set\_global "coldainWarDeployment", "0", 3, "F" |
| war.begin · - | — | set\_timer "war\_deploy", data.defenders.intervalMs |
| war.begin · - | — | set\_timer "war\_wave", data.preparationMs |
| war.timer · 44 | e.timer=="war\_reset" | clear\_pools clear\_pools • clear\_outcomes clear\_outcomes • clear\_defenders clear\_defenders • spawn\_condition "greatdivide", 0, data.towerCondition, 1 |
| war.timer · 51>53 | e.timer=="war\_guard" → e.qglobals.coldainWarPhase=="won" | stop\_timer e.timer • set\_timer "war\_reset", data.boss.rewardResetMs |
| war.timer · 51>56 | e.timer=="war\_guard" → not active(e) | stop\_timer e.timer |
| war.timer · 61>63 | e.timer=="war\_deploy" → not active(e) | stop\_timer e.timer |
| war.timer · 61>66 | e.timer=="war\_deploy" → step\<=6 | [L69 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L69) variable |
| war.timer · 61>66>70 | e.timer=="war\_deploy" → step\<=6 → step==1 | set\_timer "war\_guard", data.publicationTickMs |
| war.timer · 61>73 | e.timer=="war\_deploy" → step\<=5 | spawn\_condition "greatdivide", 0, data.defenders.conditions\[groups\[step\]\], 1 |
| war.timer · 61>74 | e.timer=="war\_deploy" → step==6 | spawn\_condition "greatdivide", 0, data.defenders.conditions.leaders, 1 • spawn\_condition "greatdivide", 0, 23, 0 • set\_timer "war\_defender\_launch", data.publicationTickMs |
| war.timer · 61>78 | e.timer=="war\_deploy" → otherwise | spawn\_condition "greatdivide", 0, data.spearmanCondition, 1 • stop\_timer e.timer |
| war.timer · 61 | e.timer=="war\_deploy" | set\_global "coldainWarDeployment", tostring(step), 3, "F" |
| war.timer · 84>85 | e.timer=="war\_defender\_launch" → not active(e) | stop\_timer e.timer |
| war.timer · 84 | e.timer=="war\_defender\_launch" | Signal 1 • stop\_timer e.timer |
| war.timer · 97 | e.timer=="war\_wave" | stop\_timer e.timer • set\_global "coldainWarPhase", "war", 3, "F" • set\_global "coldainWarWave", tostring(number), 3, "F" • set\_global "coldainWarPending", tostring(number)..":"..tostring(group), 3, "F" • spawn\_condition "greatdivide", 0, data.waves\[number\].groups\[group\].condition, 1 • set\_timer "war\_launch", data.publicationTickMs • set\_timer "war\_wave", data.waves\[number\].intervalMs |
| war.timer · 97>101 | e.timer=="war\_wave" → number\>#data.waves | set\_global "coldainWarPhase", "boss", 3, "F" • spawn\_condition "greatdivide", 0, data.boss.condition, 1 • set\_timer "war\_boss\_launch", data.publicationTickMs |
| war.timer · 97>101>105 | e.timer=="war\_wave" → number\>#data.waves → name~="leaders" and name~="commander" | spawn\_condition "greatdivide", 0, id, 0 |
| war.timer · 118>119 | e.timer=="war\_boss\_launch" → e.qglobals.coldainWarPhase~="boss" | stop\_timer e.timer |
| war.timer · 118 | e.timer=="war\_boss\_launch" | Signal 1 • stop\_timer e.timer |
| war.timer · 124>125 | e.timer=="war\_launch" → not active(e) | stop\_timer e.timer |
| war.timer · 124>132 | e.timer=="war\_launch" → npc.valid | Signal 1 |
| war.timer · 124 | e.timer=="war\_launch" | stop\_timer e.timer |
| war.defender\_start · - | — | MoveTo role.guard\[1\], role.guard\[2\], role.guard\[3\], role.guard\[4\], true |
| war.defender\_death · 153 | active(e) and NPC.NPCTypeID==data.defenders.commander | set\_global "coldainWarPhase", "lost", 3, "F" |
| war.scout\_order · 162 | message:find("hail",1,true) | [L163 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L163) \[Garadain to my side / Dobbin assist me / Churn protect me / Corbin attack / For the Dain, attack\] · Garadain, Dobbin, Churn, Corbin, Dain, protect, assist, attack, orders, side · conflict |
| war.scout\_order · 168 | message:find("for the dain attack",1,true) | [L169 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L169) Coldain |
| war.scout\_order · 170 | message:find("churn protect me",1,true) | [L171 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L171) Churn, c'mere, double, needs · variable |
| war.scout\_order · 172 | message:find("corbin attack",1,true) | [L173 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L173) Corbin · request · variable |
| war.scout\_order · 182 | npc.valid and chosen\[npc.NPCTypeID\] | MoveTo NPC.X, NPC.Y, NPC.Z, 0, false |
| war.start\_boss · - | — | start data.boss.grid |
| war.boss\_waypoint · 194 | e.wp==3 | [L194 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L194) Meddling, Engage, warned, fools, likes, match, peril |
| war.boss\_waypoint · 195 | e.wp==8 | signal data.controller, 3 |
| war.boss\_combat · - | — | set\_global "coldainWarSurvivor"..role.stage, living and "1" or "0", 3, "F" |
| war.boss\_combat · - | — | set\_global "coldainWarSurvivorsSaved", "1", 3, "F" |
| war.boss\_combat · - | — | spawn\_condition "greatdivide", 0, id, 0 |
| war.boss\_combat · - | — | spawn\_condition "greatdivide", 0, data.defenders.conditions.leaders, 0 |
| war.boss\_death · - | — | clear\_pools clear\_pools • clear\_outcomes clear\_outcomes • clear\_defenders clear\_defenders |
| war.boss\_death · 212 | tonumber(e.killer\_npc\_id or 0)\>0 | set\_global "coldainWarPhase", "lost", 3, "F" |
| war.boss\_death · - | — | set\_global "coldainWarPhase", "won", 3, "F" |
| war.boss\_death · - | — | spawn\_condition "greatdivide", 0, data.boss.aldikar.condition, 1 |
| war.boss\_death · 220 | e.qglobals\["coldainWarSurvivor"..role.stage\]=="1" | spawn\_condition "greatdivide", 0, role.condition, 1 |
| war.reward\_trade · 228>230 | role and e.qglobals.coldainWarPhase=="won" and eq.get\_spawn\_condition("greatdivide",0,role.condition)==1 → item\_lib.check\_turn\_in(e.trade,required) | [L231 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/coldain_ring_war.lua#L231) variable • SummonItem Shorn Head of Narandi #1741 • SummonItem variable role.reward or 30385 • Faction Coldain #406 100 • Faction Dain Frostreaver IV #405 25 • Faction Kromzek #448 -10 • Faction Kromrif #419 -50 • AddEXP 5000 • spawn\_condition "greatdivide", 0, role.condition, 0 |
| war.reward\_trade · - | — | return\_items NPC, player, e.trade |
| war.start\_actor · - | — | start route |
| war.actor\_waypoint · 255 | e.wp==8 | signal data.controller, 3 |

## I08027

**fangnash astray** · module · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/fangnash_astray.lua)

See the source for control flow or shared behavior.

## I08028

**items** · module · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/items.lua)

**Inputs** · item

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| items.return\_bot\_items · 108 | money | AddMoneyToPP trade.copper, trade.silver, trade.gold, trade.platinum, true |
| items.check\_bot\_turn\_in · 134>138 | trade\_check\[key\] ~= nil and trade\_check\[key\] ~= 0 → inst.valid and trade\_check\[key\] == inst.ID | ItemInst ItemInst |

## I08029

**qeynos badge** · dialogue, quest lead, module · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/qeynos_badge.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| M.set · - | — | set\_global "qeynos\_badge\_stage", tostring(n), 5, "F" |
| M.link · - | — | [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/qeynos_badge.lua#L12) variable |
| M.give · 15 | not player:HasItem(id) | SummonItem variable id |
| M.show · - | — | [L67 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/qeynos_badge.lua#L67) Rows, Choose, diseased, numbered, healthy, linked, empty · request |
| M.show · - | — | [L74 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/qeynos_badge.lua#L74) variable |

## I08030

**whistling fists** · module · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/whistling_fists.lua)

See the source for control flow or shared behavior.

## I08031

**zone assistance** · module · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/maintained/modules/zone_assistance.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| M.call · 10 | npc.valid and not excluded\[npc.NPCTypeID\] and (not included or included\[npc.NPCTypeID\]) and not npc:IsCombatReserved() | AddToHateList attacker, 1 |

