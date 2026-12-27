# Accursed Temple of CazicThule · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a horror construct](#t00451) · [a living void](#t00452) · [a lizard herald](#t00453) · [a lizard protector](#t00454) · [a lizard sentinel](#t00455) · [BlackOoze](#t00456) · [Gimlik Cogboggle](#t00450) · [GnomeEscort](#t00457) · [RingOfFear](#t00458) · [RingOfSlime](#t00459) · [script init](#t00460)

## T00451

**a horror construct** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/a_horror_construct.lua)

NPC candidates 48376

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 500000 |
| event\_timer · - | — | depop |

## T00452

**a living void** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/a_living_void.lua)

NPC candidates 48095

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Phobonomicon of Thul Tae Ew #8720 | [L5 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/a_living_void.lua#L5) Matter, solidifies, explosion, substance, followed, pounding • spawn2 a\_horror\_construct · 48376, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00453

**a lizard herald** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/a_lizard_herald.lua)

NPC candidates 48020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_depart · 12 | NPC.Grid == 105 and (e.wp == waypointid or e.wp == waypointid2) | start 193 |
| event\_waypoint\_depart · 15 | NPC.Grid == 193 and e.wp == 64 | start 105 |
| event\_waypoint\_depart · 20>22 | NPC.Grid == 112 and e.wp == 1 → passtogrid == 1 | start 194 |
| event\_waypoint\_depart · 26>28 | NPC.Grid == 194 and e.wp == 1 → passtogrid == 1 | start 112 |

## T00454

**a lizard protector** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/a_lizard_protector.lua)

NPC candidates 48021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_depart · 12 | NPC.Grid == 105 and (e.wp == waypointid or e.wp == waypointid2) | start 193 |
| event\_waypoint\_depart · 15 | NPC.Grid == 193 and e.wp == 64 | start 105 |
| event\_waypoint\_depart · 20>22 | NPC.Grid == 112 and e.wp == 1 → passtogrid == 1 | start 194 |
| event\_waypoint\_depart · 26>28 | NPC.Grid == 194 and e.wp == 1 → passtogrid == 1 | start 112 |

## T00455

**a lizard sentinel** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/a_lizard_sentinel.lua)

NPC candidates 48018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_depart · 12 | NPC.Grid == 105 and (e.wp == waypointid or e.wp == waypointid2) | start 193 |
| event\_waypoint\_depart · 15 | NPC.Grid == 193 and e.wp == 64 | start 105 |
| event\_waypoint\_depart · 20>22 | NPC.Grid == 112 and e.wp == 1 → passtogrid == 1 | start 194 |
| event\_waypoint\_depart · 26>28 | NPC.Grid == 194 and e.wp == 1 → passtogrid == 1 | start 112 |

## T00456

**BlackOoze** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/BlackOoze.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_encounter\_load · - | — | register\_npc\_event "BlackOoze" Event.death id callback |
| callback 17 · 18 | math.random(1, 2) == 1 | spawn2 a\_pool\_of\_black\_ooze · 48371, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T00450

**Gimlik Cogboggle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/Gimlik_Cogboggle.lua)

NPC candidates 48040

**Inputs** · hail / I am ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/Gimlik_Cogboggle.lua#L3) Gimlik, Cogboggle, opportunity, adventurer, assistance, important, complete |
| event\_say · 4 | e.message:findi("I am ready") | spawn2 #Gimlik\_Cogboggle · 48402, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T00457

**GnomeEscort** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua)

NPC candidates 48402

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua#L2) difficult, journal, genius, moment, second · request |
| file · - | — | [L3 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua#L3) continue, scribble, better, minute, paying · request |
| file · - | — | [L4 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua#L4) Shheeesh, hallway, nothing, follow, moment, handy |
| file · - | — | [L5 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua#L5) Lean, breather, against, haven't, journal, little · standing |
| file · - | — | [L6 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua#L6) You're, Feel, attention, monster, behind, defend, moment |
| file · - | — | [L7 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua#L7) Tae, beautifully, sacrificial, splendid, example, carved · conflict |
| file · - | — | [L8 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua#L8) favorite, dropped, payment, chance, didn't · question |
| GnomeSpawn · - | — | [L117 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua#L117) Follow, confidence, memorized, complete, ability, seconds · warning |
| GnomeWaypointArrive · 126 | e.wp == GRIDS\[ROUTES\[route\]\[segment\]\].endWp | [L128 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua#L128) variable |
| GnomeWaypointArrive · 126>130 | e.wp == GRIDS\[ROUTES\[route\]\[segment\]\].endWp → segment == 7 | set\_timer "depop", 1800000 |
| GnomeWaypointArrive · 126>134 | e.wp == GRIDS\[ROUTES\[route\]\[segment\]\].endWp → otherwise | set\_timer "pause", PAUSE\_TIMER |
| GnomeWaypointArrive · 126>134>140 | e.wp == GRIDS\[ROUTES\[route\]\[segment\]\].endWp → otherwise → ambushType == 1 | spawn2 a\_Thul\_Tae\_Ew\_Hunter · BROWN1\_TYPE, ambush.g, 0, ambush.x, ambush.y, ambush.z, 0 |
| GnomeWaypointArrive · 126>134>140>142 | e.wp == GRIDS\[ROUTES\[route\]\[segment\]\].endWp → otherwise → ambushType == 1 → math.random(100) \> 50 | spawn2 a\_Thul\_Tae\_Ew\_Hunter · BROWN1\_TYPE, ambush.g, 0, ambush.x, ambush.y, ambush.z, 0 |
| GnomeWaypointArrive · 126>134>145 | e.wp == GRIDS\[ROUTES\[route\]\[segment\]\].endWp → otherwise → ambushType == 2 | spawn2 a\_Thul\_Tae\_Ew\_Hunter · BROWN2\_TYPE, ambush.g, 0, ambush.x, ambush.y, ambush.z, 0 |
| GnomeWaypointArrive · 126>134>145>147 | e.wp == GRIDS\[ROUTES\[route\]\[segment\]\].endWp → otherwise → ambushType == 2 → math.random(100) \> 50 | spawn2 a\_Thul\_Tae\_Ew\_Hunter · BROWN2\_TYPE, ambush.g, 0, ambush.x, ambush.y, ambush.z, 0 |
| GnomeWaypointArrive · 126>134>150 | e.wp == GRIDS\[ROUTES\[route\]\[segment\]\].endWp → otherwise → ambushType == 3 | spawn2 a\_Tae\_Ew\_Hunter · GREEN1\_TYPE, ambush.g, 0, ambush.x + math.random(-2, 2), ambush.y + math.random(-2, 2), ambush.z + math.random(-2, 2), 0 |
| GnomeWaypointArrive · 126>134>155 | e.wp == GRIDS\[ROUTES\[route\]\[segment\]\].endWp → otherwise → ambushType == 4 | spawn2 a\_Tae\_Ew\_Hunter · GREEN2\_TYPE, ambush.g, 0, ambush.x + math.random(-2, 2), ambush.y + math.random(-2, 2), ambush.z + math.random(-2, 2), 0 |
| GnomeTimer · 166 | e.timer == "pause" | [L167 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua#L167) Alrighty • stop\_timer "pause" |
| GnomeTimer · 166>169 | e.timer == "pause" → segment == 6 and not spawnedTracker | [L170 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua#L170) Ack, Eat • spawn2 a\_Thul\_Tae\_Ew\_Tracker · TRACKER\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • set\_timer "pause", PAUSE\_TIMER |
| GnomeTimer · 180 | e.timer == "depop" | depop |
| GnomeTrade · 188 | eventComplete and A Tiny Metal Quill #8723 | [L189 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/GnomeEscort.lua#L189) Gimlik, returning, begins, you've, gates, quill · gratitude • QuestReward pool Tiny Gear Shaped Earring #8726 \| Rough Steel Cog Earring #8727 \| Iron Cog Earring #8728 \| Shiny Cog Earring #8729 \| Cogboggle's Clockwork Contraption #8730 · XP 0 · coin 0c 0s 0g 0p • GiveCash 0, 0, 0, math.random(2, 7) \* 5 • depop |
| GnomeTrade · - | — | return\_items NPC, player, e.trade |
| LizardSpawn · - | — | set\_timer "depop", 600000 |
| LizardTimer · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "GnomeEscort" Event.waypoint\_arrive GNOME\_TYPE GnomeWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "GnomeEscort" Event.spawn GNOME\_TYPE GnomeSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "GnomeEscort" Event.timer GNOME\_TYPE GnomeTimer |
| event\_encounter\_load · - | — | register\_npc\_event "GnomeEscort" Event.trade GNOME\_TYPE GnomeTrade |
| event\_encounter\_load · - | — | register\_npc\_event "GnomeEscort" Event.spawn typeId LizardSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "GnomeEscort" Event.timer typeId LizardTimer |
| event\_encounter\_load · - | — | register\_npc\_event "GnomeEscort" Event.combat typeId LizardCombat |

## T00458

**RingOfFear** · dialogue, quest lead, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua)

NPC candidates 48129, 48001, 48057, 48093, 48405, 48391, 48392, 48393, 48394, 48395, 48397, 48396

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| GovernorSignalEvent · 41>44 | e.signal == 1 → tahia.valid | SetAppearance 0 • MoveTo 570, 1000, -94, 0, true • set\_timer "pause1", 18000, tahia • set\_timer "pause1", 63000 |
| GovernorTimerEvent · 54 | e.timer == "pause1" | [L56 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L56) violently, beneath, ground, shakes, temple • stop\_timer "pause1" • set\_timer "pause2", 47000 |
| GovernorTimerEvent · 59 | e.timer == "pause2" | stop\_timer "pause2" • set\_timer "pause3", 47000 |
| GovernorTimerEvent · 59>64>68 | e.timer == "pause2" → npcList → npc.valid and JUSTICAR\_SPAWNIDS\[npc.SpawnPointID\] | [L69 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L69) panicked, forces, planar, looks, shoot • CastSpell 2127, npc.ID • set\_timer "die", 15100, npc |
| GovernorTimerEvent · 76 | e.timer == "pause3" | [L80 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L80) dissipates, glows • [L81 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L81) uncontrollably, disembodied, piercing, tremble, begins • stop\_timer "pause3" • set\_timer "pause4", 10000 • spawn2 an\_unstable\_rift · UNSTABLE\_RIFT\_TYPE, 0, 0, SPHERE\_SPAWN.x, SPHERE\_SPAWN.y, SPHERE\_SPAWN.z + 5, SPHERE\_SPAWN.h • CastSpell 2128, mob.ID • spawn2 a\_Thul\_Tae\_Ew\_Warder · WARDER\_TYPE, 0, 0, 575, 875, -66.2, 21 |
| GovernorTimerEvent · 85 | e.timer == "pause4" | stop\_timer "pause4" • depop\_all UNSTABLE\_RIFT\_TYPE • spawn2 #Avatar\_of\_Fear · FAKE\_FEAR\_TYPE, 0, 0, SPHERE\_SPAWN.x, SPHERE\_SPAWN.y, SPHERE\_SPAWN.z, SPHERE\_SPAWN.h • set\_timer "pause1", 3000, fakeCazic |
| JusticarTimerEvent · 94 | e.timer == "die" | depop\_with\_timer |
| TahiaTimerEvent · 100 | e.timer == "pause1" | [L102 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L102) Brave, Tahia, Felwah, adventurers, carefully, sacrifice, faceless, listen • stop\_timer "pause1" • set\_timer "pause2", 47000 |
| TahiaTimerEvent · 105 | e.timer == "pause2" | [L107 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L107) Faceless, Norrath, complicated, interrupted, appointed, lizards', newfound · request • stop\_timer "pause2" • set\_timer "pause3", 47000 |
| TahiaTimerEvent · 110 | e.timer == "pause3" | [L112 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L112) Recover, desperately, opportunity, companions, replenish, faceless · request • stop\_timer "pause3" • set\_timer "pause4", 47000 |
| TahiaTimerEvent · 115 | e.timer == "pause4" | [L117 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L117) Prepare, Fear, yourselves, fulfilled, denizens, itself, remain • stop\_timer "pause4" • SetAppearance 1 |
| TahiaTimerEvent · 124 | e.timer == "lie" | stop\_timer "lie" • SetAppearance 3 |
| TahiaTimerEvent · 128 | e.timer == "rejuv" | stop\_timer "rejuv" • CastSpell 2093, NPC.ID • SetAppearance 1 |
| TahiaTimerEvent · 133 | e.timer == "depop" | [L134 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L134) corruption, recovered, depleted, rescuers, against · standing • depop\_with\_timer |
| TahiaTradeEvent · 142 | Rune of the Faceless #8234 | [L144 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L144) Wonderful, precisely, seeking, magic, body, heal • SetAppearance 0 • set\_timer "rejuv", 1000 |
| TahiaTradeEvent · 142>148 | Rune of the Faceless #8234 → runes \> 2 | set\_timer "depop", 10000 |
| TahiaTradeEvent · - | — | return\_items NPC, player, e.trade |
| HighPriestSpawnEvent · - | — | SetTimer 1 |
| HighPriestSpawnEvent · - | — | SetTimer 1 |
| HighPriestCombatEvent · - | — | SetAppearance 3 |
| HighPriestCombatEvent · 171 | not guardSpawn and e.joined | unique\_spawn Guard\_Khataruss · GUARD\_KHATARUSS\_TYPE, 0, 0, 595, 960, -84, 0 • unique\_spawn Guard\_Thrasciss · GUARD\_THRASCISS\_TYPE, 0, 0, 595, 932, -65, 0 • unique\_spawn Guard\_Scithiss · GUARD\_SCITHISS\_TYPE, 0, 0, 595, 916, -60, 0 |
| HighPriestCombatEvent · 171>175 | not guardSpawn and e.joined → mob | MoveTo 594, 1020, -94, 0, true |
| HighPriestCombatEvent · 171>180 | not guardSpawn and e.joined → mob | MoveTo 594, 1020, -94, 0, true |
| HighPriestCombatEvent · 171>185 | not guardSpawn and e.joined → mob | MoveTo 594, 1020, -94, 0, true |
| HighPriestCombatEvent · 189 | not e.joined | depop GUARD\_KHATARUSS\_TYPE • depop GUARD\_THRASCISS\_TYPE • depop GUARD\_SCITHISS\_TYPE |
| HighPriestTimerEvent · 197 | e.timer == "guards" | stop\_timer "guards" |
| HighPriestDeathEvent · - | — | signal InterpreterZero · GOVERNOR\_TYPE, 1 |
| GuardDeath · 208 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(HIGH\_PRIEST\_TYPE) | set\_timer "guards", 1800000, eq.get\_entity\_list():GetMobByNpcTypeID(HIGH\_PRIEST\_TYPE) |
| FearAvatarTimerEvent · 215>230 | e.timer == "movenext" → wave \> 0 and currentMove == 1 | SpawnWave SpawnWave |
| FearAvatarTimerEvent · 215>230>234 | e.timer == "movenext" → wave \> 0 and currentMove == 1 → wave == 2 or wave == 5 or wave == 8 or wave == 11 | set\_timer "boss", 9000 |
| FearAvatarTimerEvent · 215>230>234>237 | e.timer == "movenext" → wave \> 0 and currentMove == 1 → wave == 2 or wave == 5 or wave == 8 or wave == 11 → wave ~= 11 | stop\_timer "movenext" |
| FearAvatarTimerEvent · 215 | e.timer == "movenext" | MoveTo coords.x, coords.y, coords.z, coords.h, true • set\_timer "movenext", pause |
| FearAvatarTimerEvent · 247 | e.timer == "boss" | stop\_timer "boss" |
| FearAvatarTimerEvent · 247>250 | e.timer == "boss" → wave == 2 or wave == 5 or wave == 8 | MoveTo SPHERE\_SPAWN.x, SPHERE\_SPAWN.y, SPHERE\_SPAWN.z, SPHERE\_SPAWN.h, true |
| FearAvatarTimerEvent · 247>255 | e.timer == "boss" → wave == 11 | ActivateAvatar ActivateAvatar FAKE\_DREAD\_TYPE, REAL\_DREAD\_TYPE |
| FearAvatarTimerEvent · 259 | e.timer == "pause1" | stop\_timer "pause1" • set\_timer "pause2", 60000 |
| FearAvatarTimerEvent · 264 | e.timer == "pause2" | [L266 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L266) Minions, Cazic, Thule, cazic-thule, cleansing, defiled, assist, summon • stop\_timer "pause2" • set\_timer "movenext", 100 |
| FearAvatarWaypointArrived · 277>280 | doFear → wave == 2 | [L281 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L281) Lord, Cazic, enemies, enstill, grant, power, fear |
| FearAvatarWaypointArrived · 277>282 | doFear → wave == 5 | [L283 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L283) Lord, Cazic, unbelievers, destroy, empower · hunt |
| FearAvatarWaypointArrived · 277>284 | doFear → wave == 8 | [L285 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L285) Lord, Cazic, infidels, temple, blood · conflict |
| FearAvatarWaypointArrived · 277 | doFear | CastSpell 2128, NPC.ID |
| FearAvatarWaypointArrived · 292 | spawnBoss | set\_timer "movenext", 1000 |
| FearAvatarWaypointArrived · 292>300 | spawnBoss → wave == 2 | [L302 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L302) fearful, abyss, dread, forth, call • spawn2 #Avatar\_of\_Dread · FAKE\_DREAD\_TYPE, 0, 0, SPHERE\_SPAWN.x, SPHERE\_SPAWN.y, SPHERE\_SPAWN.z, SPHERE\_SPAWN.h • MoveTo 655, 1090, -89, 192, true |
| FearAvatarWaypointArrived · 292>306 | spawnBoss → wave == 5 | [L308 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L308) fearful, fright, abyss, forth, call • spawn2 #Avatar\_of\_Fright · FAKE\_FRIGHT\_TYPE, 0, 0, SPHERE\_SPAWN.x, SPHERE\_SPAWN.y, SPHERE\_SPAWN.z, SPHERE\_SPAWN.h • MoveTo 589, 1160, -89, 128, true |
| FearAvatarWaypointArrived · 292>312 | spawnBoss → wave == 8 | [L314 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L314) fearful, terror, abyss, forth, call • spawn2 #Avatar\_of\_Terror · FAKE\_TERROR\_TYPE, 0, 0, SPHERE\_SPAWN.x, SPHERE\_SPAWN.y, SPHERE\_SPAWN.z, SPHERE\_SPAWN.h • MoveTo 522, 1090, -89, 64, true |
| SpawnWave · - | — | [L324 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfFear.lua#L324) faceless, command, minions, arise, fear |
| SpawnWave · 327 | roll \<= 12 | spawn2 a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 547, 1135, -93, 128 • spawn2 a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 630, 1090, -93, 128 • spawn2 a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 630, 1135, -93, 128 • spawn2 a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 590, 1150, -93, 128 • spawn2 a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 530, 1090, -93, 128 • spawn2 a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 630, 1050, -93, 128 • spawn2 a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 547, 1050, -93, 128 • spawn2 a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 590, 1035, -93, 128 |
| SpawnWave · 336 | roll \<= 23 | spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 566, 1088, -93, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 587, 1114, -93, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 608, 1091, -93, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 590, 1092, -97, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 588, 1067, -93, 128 |
| SpawnWave · 342 | roll \<= 34 | spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 608, 1090, -92, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 565, 1090, -92, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 600, 1107, -92, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 580, 1073, -92, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 600, 1073, -92, 128 |
| SpawnWave · 348 | roll \<= 52 | spawn2 a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 623, 1130, -93, 128 • spawn2 a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 590, 1130, -93, 128 • spawn2 a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 638, 1093, -93, 128 • spawn2 a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 552, 1130, -93, 128 • spawn2 a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 537, 1097, -93, 128 |
| SpawnWave · 354 | roll \<= 56 | spawn2 a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 590, 1150, -93, 128 • spawn2 a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 565, 1015, -93, 128 • spawn2 a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 610, 1015, -93, 128 |
| SpawnWave · 358 | roll \<= 74 | spawn2 Amygdalan\_knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 580, 1055, -91.7, 128 • spawn2 Amygdalan\_knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 595, 1055, -91.7, 128 • spawn2 Amygdalan\_knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 565, 1055, -91.7, 128 • spawn2 Amygdalan\_knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 610, 1055, -91.7, 128 |
| SpawnWave · 363 | roll \<= 78 | spawn2 Amygdalan\_knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 645, 1090, -93, 128 • spawn2 Amygdalan\_knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 540, 1090, -93, 128 • spawn2 Amygdalan\_knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 590, 1150, -93, 128 |
| SpawnWave · 367 | roll \<= 96 | spawn2 a\_Gorgon · GORGON\_TYPE, 0, 0, 629, 1132, -93, 128 • spawn2 a\_Gorgon · GORGON\_TYPE, 0, 0, 543, 1132, -93, 128 • spawn2 a\_Gorgon · GORGON\_TYPE, 0, 0, 546, 1050, -93, 128 • spawn2 a\_Gorgon · GORGON\_TYPE, 0, 0, 590, 1025, -93, 128 • spawn2 a\_Gorgon · GORGON\_TYPE, 0, 0, 632, 1050, -93, 128 |
| SpawnWave · 373 | otherwise | spawn2 a\_Gorgon · GORGON\_TYPE, 0, 0, 630, 1050, -93, 128 • spawn2 a\_Gorgon · GORGON\_TYPE, 0, 0, 547, 1050, -93, 128 • spawn2 a\_Gorgon · GORGON\_TYPE, 0, 0, 590, 1035, -93, 128 |
| ActivateAvatar · 383 | npc | spawn2 realId, 0, 0, npc.X, npc.Y, npc.Z, npc.Heading • depop fakeId |
| DespawnerSpawnEvent · - | — | set\_timer "depop", 74000 |
| DespawnerTimerEvent · - | — | depop\_all FAKE\_DREAD\_TYPE |
| DespawnerTimerEvent · - | — | depop\_all FAKE\_FEAR\_TYPE |
| DespawnerTimerEvent · - | — | depop\_all FAKE\_FRIGHT\_TYPE |
| DespawnerTimerEvent · - | — | depop\_all FAKE\_TERROR\_TYPE |
| DespawnerTimerEvent · - | — | depop\_with\_timer TAHIA\_TYPE |
| DespawnerTimerEvent · 400 | warder and warder.valid | Depop |
| DespawnerTimerEvent · - | — | depop GUARD\_KHATARUSS\_TYPE |
| DespawnerTimerEvent · - | — | depop GUARD\_THRASCISS\_TYPE |
| DespawnerTimerEvent · - | — | depop GUARD\_SCITHISS\_TYPE |
| DespawnerTimerEvent · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.timer GOVERNOR\_TYPE GovernorTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.signal GOVERNOR\_TYPE GovernorSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.timer JUSTICAR\_TYPE JusticarTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.timer TAHIA\_TYPE TahiaTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.trade TAHIA\_TYPE TahiaTradeEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.spawn TAHIA\_TYPE callback |
| callback 426 · - | — | set\_timer "lie", 2000 |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.combat HIGH\_PRIEST\_TYPE HighPriestCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.timer HIGH\_PRIEST\_TYPE HighPriestTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.spawn HIGH\_PRIEST\_TYPE HighPriestSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.death HIGH\_PRIEST\_TYPE HighPriestDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.timer FAKE\_FEAR\_TYPE FearAvatarTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.waypoint\_arrive FAKE\_FEAR\_TYPE FearAvatarWaypointArrived |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.death REAL\_DREAD\_TYPE callback |
| callback 436 · - | — | ActivateAvatar ActivateAvatar FAKE\_FRIGHT\_TYPE, REAL\_FRIGHT\_TYPE |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.death REAL\_FRIGHT\_TYPE callback |
| callback 437 · - | — | ActivateAvatar ActivateAvatar FAKE\_TERROR\_TYPE, REAL\_TERROR\_TYPE |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.death REAL\_TERROR\_TYPE callback |
| callback 438 · - | — | ActivateAvatar ActivateAvatar FAKE\_FEAR\_TYPE, REAL\_FEAR\_TYPE |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.death REAL\_FEAR\_TYPE callback |
| callback 439 · - | — | depop\_all TAHIA\_TYPE |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.death GUARD\_KHATARUSS\_TYPE GuardDeath |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.death GUARD\_THRASCISS\_TYPE GuardDeath |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.death GUARD\_SCITHISS\_TYPE GuardDeath |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.spawn typeId DespawnerSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.timer typeId DespawnerTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfFear" Event.combat typeId DespawnerCombatEvent |

## T00459

**RingOfSlime** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/encounters/RingOfSlime.lua)

NPC candidates 48041, 48374, 48373, 48389, 48390

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| AcidicMassSpawnEvent · - | — | set\_timer "depop", 1800000 |
| AcidicMassSpawnEvent · - | — | set\_timer "add", 180000 |
| AcidicMassSpawnEvent · - | — | spawn2 an\_acidic\_ooze · 48390, 0, 0, -333, 148, -272, 0 |
| AcidicMassTimerEvent · 8 | e.timer == "add" | spawn2 an\_acidic\_ooze · 48390, 0, 0, -333, 148, -272, 0 |
| AcidicMassTimerEvent · 10 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfSlime" Event.death 48041 callback |
| callback 24 · - | — | spawn2 a\_bubbling\_ooze · 48374, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfSlime" Event.death 48374 callback |
| callback 27 · - | — | spawn2 a\_boiling\_ooze · 48373, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfSlime" Event.death 48373 callback |
| callback 30 · - | — | spawn2 an\_acidic\_mass · 48389, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfSlime" Event.spawn 48389 AcidicMassSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfSlime" Event.timer 48389 AcidicMassTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfSlime" Event.combat 48389 AcidicMassCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfSlime" Event.spawn 48390 callback |
| callback 40 · - | — | set\_timer "depop", 1800000 |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfSlime" Event.timer 48390 AcidicMassTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "RingOfSlime" Event.combat 48390 AcidicMassCombatEvent |

## T00460

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cazicthule/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "BlackOoze" |
| file · - | — | load\_encounter "GnomeEscort" |
| file · - | — | load\_encounter "RingOfSlime" |
| file · - | — | load\_encounter "RingOfFear" |

