# Icewell Keep · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#t05294) · [an Icewell Sentinel](#t05318) · [an Icewell Sentry](#t05319) · [Chamberlain Krystorf](#t05295) · [Coldain Outcast](#t05291) · [Coldain Outcast](#t05292) · [Coldain Outcast](#t05293) · [Councilor Amberfeld](#t05296) · [Councilor Coldember](#t05297) · [Councilor Darakor](#t05298) · [Councilor Darkfrost](#t05299) · [Councilor Deynekn](#t05300) · [Councilor Dirkins](#t05301) · [Councilor Glacierbane](#t05302) · [Councilor Icelok](#t05303) · [Councilor Icepike](#t05304) · [Councilor Juliah Lockheart](#t05305) · [Councilor Thubins](#t05306) · [Councilor Wintershade](#t05307) · [Dain Frostreaver IV](#t05290) · [Grand Huntsman Darral](#t05308) · [krystorf](#t05320) · [Loremaster Solstrin](#t05309) · [Royal Armorer Slade](#t05310) · [Royal Scribe Kaavin](#t05311) · [script init](#t05321) · [Seneschal Aldikar](#t05312) · [Sentinel Paxin](#t05313) · [Sentry Ellison](#t05314) · [Timer](#t05315) · [Watcher Devin](#t05316) · [Watcher Scots](#t05317)

## T05294

**** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/129032.lua)

NPC candidates 129032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_condition "thurgadinb", 5, 0 |

## T05318

**an Icewell Sentinel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/an_Icewell_Sentinel.lua)

NPC candidates 129033

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/an_Icewell_Sentinel.lua#L3) continues, apparent, glances, looking, towards |

## T05319

**an Icewell Sentry** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/an_Icewell_Sentry.lua)

NPC candidates 129059, 129100

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/an_Icewell_Sentry.lua#L3) continues, apparent, glances, looking, towards |

## T05295

**Chamberlain Krystorf** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Chamberlain_Krystorf.lua)

NPC candidates 129028

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Chamberlain_Krystorf.lua#L3) Thurgadin, Chamberlain, Krystorf, Dain, Icewell, Royal, Court, Seneschal, Aldikar, Sword, Shield, management, protecting, interests · greeting · variable |
| event\_trade · - | — | [L9 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Chamberlain_Krystorf.lua#L9) reasons, storage, accept, afraid, bounty |
| event\_trade · 11 | Giant Warrior Helmet #29062 + Giant Warrior Helmet #29062 + Giant Warrior Helmet #29062 + Giant Warrior Helmet #29062 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Chamberlain_Krystorf.lua#L12) Dain, Kael, Drakkel, efforts, pleased, tearing, allies, brave · gratitude · variable • Faction Dain Frostreaver IV #405 50 • Faction Coldain #406 50 • Faction King Tormax #429 -25 • QuestReward pool Coldain Velium Morning Star #30215 \| Coldain Velium Rapier #30219 \| Coldain Velium Short Sword #30212 \| Coldain Velium-Pick #30263 · XP 5000 · coin 0c 0s 0g math.random(20)p |
| event\_trade · 18 | Runed Coldain Prayer Shawl #1199 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Chamberlain_Krystorf.lua#L19) Dain, waiting, moment, shawl, call, show • QuestReward Runed Coldain Prayer Shawl #8895 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 18>21 | Runed Coldain Prayer Shawl #1199 → not player:HasItem(17651) | QuestReward Empty Coldain Issue Kit #17651 |
| event\_trade · 18>24 | Runed Coldain Prayer Shawl #1199 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(129003) == false and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(129101) == false | spawn\_condition "thurgadinb", 3, 0 • spawn\_condition "thurgadinb", 3, 1 |
| event\_trade · 28 | Runed Coldain Prayer Shawl #8895 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Chamberlain_Krystorf.lua#L29) Dain, previously, stated, show • QuestReward Runed Coldain Prayer Shawl #8895 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05291

**Coldain Outcast** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/129005.lua)

NPC candidates 129005

**Inputs** · hail / dishonor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/129005.lua#L3) Brell's, blessing, dishonor, startled, survived, dangers |
| event\_say · 4 | e.message:findi("dishonor") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/129005.lua#L5) Thurgadin, Kromrif, banished, foolish, nothing, thought, trading |

## T05292

**Coldain Outcast** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/129006.lua)

NPC candidates 129006

**Inputs** · hail / tizmak

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/129006.lua#L3) Yer, Tizmak, disgrace, escaped, choose, below, caves · conflict |
| event\_say · 4 | e.message:findi("tizmak") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/129006.lua#L5) Tizmak, Yakmen, They're, Kromrif, Brell, themselves, brightest, exchange, peaceful, provoked · request |

## T05293

**Coldain Outcast** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/129008.lua)

NPC candidates 129008

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/129008.lua#L3) Coldain, Outcast, horrible, sobbing, sorrows, breaks, either · request, trade, standing |

## T05296

**Councilor Amberfeld** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Amberfeld.lua)

NPC candidates 129073

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Amberfeld.lua#L3) Amberfeld's, Snowchippers, representative, politicians, warmongers, council, weapons · request, greeting · variable |

## T05297

**Councilor Coldember** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Coldember.lua)

NPC candidates 129075

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Coldember.lua#L3) Watch, Icewell, punishment, creatures, resemble, dropped, waiting · variable |

## T05298

**Councilor Darakor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Darakor.lua)

NPC candidates 129043

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Darakor.lua#L3) Hmmph, Dain, Coldain, Kromrif, accomplished, endlessly, actually, luxuries, politics |

## T05299

**Councilor Darkfrost** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Darkfrost.lua)

NPC candidates 129078

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Darkfrost.lua#L3) Tormax, Sure, honorable, specially, assasins, wouldn't, bastard |

## T05300

**Councilor Deynekn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Deynekn.lua)

NPC candidates 129074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Deynekn.lua#L3) Councilor, Deynekn, Leave, important, startled, strongly, smells, tired · standing |

## T05301

**Councilor Dirkins** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Dirkins.lua)

NPC candidates 129077

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Dirkins.lua#L3) Thats, Dain's, Dain, Frostreaver, councilors, decisions, listened, opinions, decides · standing |

## T05302

**Councilor Glacierbane** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Glacierbane.lua)

NPC candidates 129076

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Glacierbane.lua#L3) Them, Rygorr, Orcs, Garadain, wouldn't, problem, almost, aren't, giants · question |

## T05303

**Councilor Icelok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Icelok.lua)

NPC candidates 129038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Icelok.lua#L3) Isn't, Icewell, Thurgadin, attractions, remembrance, sculptures, beautiful, artistic · directions, question |

## T05304

**Councilor Icepike** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Icepike.lua)

NPC candidates 129072

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Icepike.lua#L3) King, Tormax, stopped, matter, cost |

## T05305

**Councilor Juliah Lockheart** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Juliah_Lockheart.lua)

NPC candidates 129045

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Juliah_Lockheart.lua#L6) Councilor, Lockheart, Thurgadin, Dain, representing, presenting, interest, peoples', looking · greeting · variable |
| event\_trade · 13 | Ring of the Coldain Council #1464 | AddToHateList player, 1 • unique\_spawn #Councilor\_Juliah\_Lockheart · 129063, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05306

**Councilor Thubins** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Thubins.lua)

NPC candidates 129080

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Thubins.lua#L3) Dain, fascinating, absolutely, excitement, ordinance, disposal · question |

## T05307

**Councilor Wintershade** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Wintershade.lua)

NPC candidates 129079

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Councilor_Wintershade.lua#L3) Councilor, Darakor, Kael, unreasonable, senseless, conflict, tommorow, believe · conflict |

## T05290

**Dain Frostreaver IV** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua)

NPC candidates 129003, 129101

**Inputs** · greetings and good fortune to you, honored dain frostreaver iv / accept / mission / factor / count on my help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("greetings and good fortune to you, honored dain frostreaver iv") → player:GetFaction(NPC) \>= 5 | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L4) chill, seems, spine, stare, down |
| event\_say · 2>5 | e.message:findi("greetings and good fortune to you, honored dain frostreaver iv") → player:GetFaction(NPC) \>= 3 | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L6) indicating, progress, pleased, smiles, head |
| event\_say · 2>7 | e.message:findi("greetings and good fortune to you, honored dain frostreaver iv") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L8) Greetin's, Chamberlain, Krystorf, King, challenge, dangerous, performed, fortune, welcome · greeting, question · variable • DoAnim 48 |
| event\_say · 11>12 | e.message:findi("accept") → player:GetFaction(NPC) \< 3 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L13) Something, King, Tormax, Tormax's, Dain, Frostreaver, Third, Kael, Drakkel, Therefore, Kill, assassinating, companions, unleashed · request, hunt · variable |
| event\_say · 15>16 | e.message:findi("mission") → player:GetFaction(NPC) \< 3 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L17) \[factor\] · General, Bragmur, Gnomes, Antonica, Brell, Bristlebane, Iceclad, reinforcements, ancestors, important, diplomat, equipped · request |
| event\_say · 19>20 | e.message:findi("factor") → player:GetFaction(NPC) \< 3 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L21) General, Kromrif, Brell, efforts, gnomish, allies, ambush, assist · variable |
| event\_say · 23 | e.message:findi("count on my help") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L24) Several, Yesterwinter, Gather, Sentry, Badian, Brell, assembling, including, parchment, penetrate, greatest · request · variable • SummonCursorItem Declaration of War #1567 |
| event\_trade · 32 | Coldain Standard Issue Kit #8886 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L33) \[mission\] · Excellent, General, Bragmur, Iceclad, Thurgadin, Giants, successfully, artisans, against, forward, mission · variable • QuestReward Approved Issue Kit #8898 + Expedition Orders #8897 |
| event\_trade · 35 | Runed Coldain Prayer Shawl #1199 or Runed Coldain Prayer Shawl #8895 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L36) Armory, Kromzek, Field, Plate, Loremaster, Solstrin, Hall, Ancestors, Standard, Issue, Kit, completed, execution, overtaxed · request · variable • QuestReward Runed Coldain Prayer Shawl #8895 + Royal Coldain Orders #8896 |
| event\_trade · 38 | Dirk of the Dain #1465 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L39) Kromrif, anticipated, retaliation, dissention, population, outlander · conflict, question · variable • QuestReward Dirk of the Dain #1465 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 41 | King Tormax's Head #30516 |  |
| event\_trade · 41>42 | King Tormax's Head #30516 → player:GetFaction(NPC) \<= 2 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L43) Coldain, Tri-plated, Golden, Hackle, Hammer, Its, invaluable, glorious, people's, powerful, history · request · variable • [L44 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L44) Heros, Coldain, Kingdom, King, Tormax, celebration, companions, unfilled, tankard, forth · variable • Faction Dain Frostreaver IV #405 100 • Faction Coldain #406 100 • Faction King Tormax #429 -50 • QuestReward Tri-Plated Golden Hackle Hammer #30502 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 50 | Ring of Dain Frostreaver IV #30385 |  |
| event\_trade · 50>51 | Ring of Dain Frostreaver IV #30385 → player:GetFaction(NPC) \<= 1 | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L52) Colin, Dain, Accept, selflessly, gratitude, sacrifice, blessing, changed · variable • QuestReward Protection of the Dain #1747 + Ring of Dain Frostreaver IV #30385 |
| event\_trade · 55 | Box of the Guilty #1500 + Velium Coldain Insignia Ring #30164 | [L56 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/%23Dain_Frostreaver_IV.lua#L56) Thurgadin, Coldain, Hero's, Ring, Until, Brell, interested, assisting, gratitude, against, further · directions · variable • QuestReward Dirk of the Dain #1465 + Coldain Hero's Insignia Ring #30369 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05308

**Grand Huntsman Darral** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Grand_Huntsman_Darral.lua)

NPC candidates 129022

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Grand_Huntsman_Darral.lua#L3) Dain's, Frostreaver, Eastern, Wastes, handiwork, including, manticore, critters, examples · directions, greeting |

## T05320

**krystorf** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/encounters/krystorf.lua)

NPC candidates 129028, 129098, 129097

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| krystorfDayAnnoucement · - | — | [L5 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/encounters/krystorf.lua#L5) Royal, Court, Dain, Frostreaver, advisors, business, citizens, official, council |
| krystorfDayAnnoucement · 10 | dain1.valid | MoveTo 5, 690, 69, 128, true |
| krystorfDayAnnoucement · 13 | dain2.valid | MoveTo 5, 690, 69, 128, true |
| krystorfDayAnnoucement · 17 | Aldikar.valid | MoveTo -3, 693, 69, 126, true |
| krystorfDayAnnoucement · 21 | Amberfeld.valid | MoveTo 25, 542, 65, 0, true |
| krystorfDayAnnoucement · 25 | Coldember.valid | MoveTo 15, 543, 66, 0, true |
| krystorfDayAnnoucement · 29 | Darakor.valid | MoveTo -15, 544, 66, 0, true |
| krystorfDayAnnoucement · 33 | Darkfrost.valid | MoveTo -5, 543, 66, 0, true |
| krystorfDayAnnoucement · 37 | Deynekn.valid | MoveTo 20, 534, 68, 0, true |
| krystorfDayAnnoucement · 41 | Dirkins.valid | MoveTo 0, 535, 68, 0, true |
| krystorfDayAnnoucement · 45 | Glacierbane.valid | MoveTo 5, 545, 66, 0, true |
| krystorfDayAnnoucement · 49 | Icelok.valid | MoveTo 10, 535, 68, 0, true |
| krystorfDayAnnoucement · 53 | Icepike.valid | MoveTo 30, 533, 68, 0, true |
| krystorfDayAnnoucement · 57 | Lockheart.valid | MoveTo -25, 542, 65, 0, true |
| krystorfDayAnnoucement · 61 | Thubins.valid | MoveTo -20, 535, 68, 0, true |
| krystorfDayAnnoucement · 65 | Wintershade.valid | MoveTo -10, 534, 67, 0, true |
| krystorfNightAnnouncement · - | — | [L71 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/encounters/krystorf.lua#L71) Royal, Court, Dain, Frostreaver, business, official, morning, closed, return · request |
| krystorfNightAnnouncement · 74 | dain.valid | MoveTo 5, 769, 66, 128, true |
| krystorfNightAnnouncement · 78 | Amberfeld.valid | MoveTo 108, 665, 38, 63, true |
| krystorfNightAnnouncement · 82 | Coldember.valid | MoveTo 90, 664, 39, 248, true |
| krystorfNightAnnouncement · 86 | Darakor.valid | MoveTo -80, 666, 39, 0, true |
| krystorfNightAnnouncement · 90 | Darkfrost.valid | MoveTo -2, 878, -1, 40, true |
| krystorfNightAnnouncement · 94 | Deynekn.valid | MoveTo 91, 697, 39, 133, true |
| krystorfNightAnnouncement · 98 | Dirkins.valid | MoveTo -104, 695, 39, 134, true |
| krystorfNightAnnouncement · 102 | Glacierbane.valid | MoveTo 65, 661, 39, 259, true |
| krystorfNightAnnouncement · 106 | Icelok.valid | MoveTo 66, 694, 39, 136, true |
| krystorfNightAnnouncement · 110 | Icepike.valid | MoveTo 117, 691, 39, 130, true |
| krystorfNightAnnouncement · 114 | Lockheart.valid | MoveTo 13, 875, -2, 236, true |
| krystorfNightAnnouncement · 118 | Thubins.valid | MoveTo -54, 695, 39, 131, true |
| krystorfNightAnnouncement · 122 | Wintershade.valid | MoveTo 5, 887, -2, 130, true |
| krystorfNightAnnouncement · 129 | Aldikar.valid | MoveTo 6, 772, 38, 130, true |
| krystorfSpawn · - | — | set\_timer "krystorf\_hb", 10000 |
| event\_encounter\_load · - | — | register\_npc\_event "krystorf" Event.timer 129028 krystorfHeartbeat |
| event\_encounter\_load · - | — | register\_npc\_event "krystorf" Event.spawn 129028 krystorfSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "krystorf" Event.spawn 129098 daySpawn |
| event\_encounter\_load · - | — | register\_npc\_event "krystorf" Event.spawn 129097 nightSpawn |

## T05309

**Loremaster Solstrin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua)

NPC candidates 129054

**Inputs** · hail / heroes / nicmar / dain frostreaver i / dain frostreaver ii / dain frostreaver iii / sacred tomb / working with gemstone / issue kit

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L3) Hall, Ancestors, Brell's, interested, recently, bravest, honored, tribute · greeting, trade · variable • DoAnim 70 |
| event\_say · 5>6 | e.message:findi("heroes") → player:GetFactionValue(NPC) \>= 100 | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L7) Dain, Frostreavers, Grand, Historian, Nicmar, obviously, awaiting, contains, interest, pleased |
| event\_say · 5>8 | e.message:findi("heroes") → player:GetFactionValue(NPC) \>= 0 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L9) instincts, knowledge, greatest, yourself, almost · directions, standing |
| event\_say · 5>10 | e.message:findi("heroes") → otherwise | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L11) Therefore, knowledge, yourself, sharing, heroes, people · variable |
| event\_say · 13>14 | e.message:findi("nicmar") → player:GetFactionValue(NPC) \>= 100 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L16) Grand, Historian, Nicmar, Dain, Frostreaver, Coldain, War, Yesterwinter, Thurgadin, Hall, Ancestors, Remembrance, Park, architect • move\_to 244, 746, -41, 0, false |
| event\_say · 13>17 | e.message:findi("nicmar") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L18) instincts, knowledge, greatest, yourself, almost · directions, standing |
| event\_say · 13>19 | e.message:findi("nicmar") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L20) Therefore, knowledge, yourself, sharing, heroes, people · variable |
| event\_say · 22>23 | e.message:findi("dain frostreaver i") → player:GetFactionValue(NPC) \>= 100 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L25) Dain, Frostreaver, Colin, Kromrif, Original, Glight, Snowchipper, dispatching, engineering, expedition, corrupted, bloated · conflict • move\_to 244, 714, -41, 128, false |
| event\_say · 22>26 | e.message:findi("dain frostreaver i") → player:GetFactionValue(NPC) \>= 0 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L27) instincts, knowledge, greatest, yourself, almost · directions, standing |
| event\_say · 22>28 | e.message:findi("dain frostreaver i") → otherwise | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L29) Therefore, knowledge, yourself, sharing, heroes, people · variable |
| event\_say · 31>32 | e.message:findi("dain frostreaver ii") → player:GetFactionValue(NPC) \>= 100 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L34) Dain, Frostreaver, Known, Priest, King, Crystal, Caves, Thurgadin, defensively, architects, discovered, loremaster, centuries • move\_to 214, 714, -41, 128, false |
| event\_say · 31>35 | e.message:findi("dain frostreaver ii") → player:GetFactionValue(NPC) \>= 0 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L36) instincts, knowledge, greatest, yourself, almost · directions, standing |
| event\_say · 31>37 | e.message:findi("dain frostreaver ii") → otherwise | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L38) Therefore, knowledge, yourself, sharing, heroes, people · variable |
| event\_say · 40>41 | e.message:findi("dain frostreaver iii") → player:GetFactionValue(NPC) \>= 100 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L43) Dain, Frostreaver, Known, War, King, Divide, Eastern, Wastes, Eventually, Kromzek, Kromrif, Tormax, Yesterwinter, overwhelming • move\_to 214, 746, -41, 0, false |
| event\_say · 40>44 | e.message:findi("dain frostreaver iii") → player:GetFactionValue(NPC) \>= 0 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L45) instincts, knowledge, greatest, yourself, almost · directions, standing |
| event\_say · 40>46 | e.message:findi("dain frostreaver iii") → otherwise | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L47) Therefore, knowledge, yourself, sharing, heroes, people · variable |
| event\_say · 49 | e.message:findi("sacred tomb") | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L50) Colin, Dain, While, Froststone, Without, Coldain, Amidst, Colin's, breastplate, destruction, realization, dispatched, volunteers · standing |
| event\_say · 51 | e.message:findi("working with gemstone") | [L52 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L52) Aye, Brell, Etching, Tools, Meg, Tucter, combination, produces, pleased, fusion, laying |
| event\_say · 53 | e.message:findi("issue kit") | [L54 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L54) Standard, Issue, Kit, Runed, Coldain, Prayer, Shawl, beginning, soldiers, mission, skilled, empty · request, question |
| event\_trade · 61 | Royal Coldain Orders #8896 | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L62) \[working with gemstones / Issue Kit\] · Dain, Field, Plate, Issue, Kit, Brell, assistance, gemstones, creation, details, working · standing • QuestReward Forge of Icewell Arms #18611 + Forge of Icewell Arms #18610 |
| event\_trade · 64 | Runed Coldain Prayer Shawl #1199 | [L65 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L65) Incredible, Dain's, Dain, Show, Runed, Prayer, Shawl, Chamberlain, Krystorf, immediately, determined, outlander, audience, perilous · request, directions, standing • QuestReward Runed Coldain Prayer Shawl #1199 + Empty Coldain Issue Kit #17651 |
| event\_trade · 67 | Runed Coldain Prayer Shawl #8895 | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Loremaster_Solstrin.lua#L68) Incredible, Dain's, Dain, Show, Runed, Prayer, Shawl, Chamberlain, Krystorf, immediately, determined, outlander, audience, perilous · request, directions, standing • QuestReward Runed Coldain Prayer Shawl #8895 + Empty Coldain Issue Kit #17651 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05310

**Royal Armorer Slade** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua)

NPC candidates 129004

**Inputs** · hail / service

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 750 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L6) \[services\] · Slade, Royal, Armorer, Dain, apparently, guardsmen, personal, services, respect · gratitude, greeting · variable |
| event\_say · 4>7 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L8) services, yerself, people, things, you've · variable |
| event\_say · 4>9 | e.message:findi("hail") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L10) Leave, reason, trust · standing · variable |
| event\_say · 12>13 | e.message:findi("service") → player:GetFactionValue(NPC) \>= 750 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L14) Dark, Runed, Crown, Protector's, Helm, Resonant, Forbidden, Rites, Kromzek, Kings, Frostreaver's, Velium, Cowl, Mortality · request · variable |
| event\_say · 12>15 | e.message:findi("service") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L16) services, yerself, people, things, you've · variable |
| event\_say · 12>17 | e.message:findi("service") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L18) Leave, reason, trust · standing · variable |
| event\_trade · 26>27 | player:GetFaction(NPC) \<= 3 → Champion's Crown #31084 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L28) perfect, serve · variable • QuestReward Custom Champion's Crown #31519 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 26>30 | player:GetFaction(NPC) \<= 3 → Cowl of Mortality #26025 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L31) perfect, serve · variable • QuestReward Custom Cowl of Mortality #2612 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 26>33 | player:GetFaction(NPC) \<= 3 → Crown of Forbidden Rites #31042 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L34) perfect, serve · variable • QuestReward Custom Crown of Forbidden Rites #31518 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 26>36 | player:GetFaction(NPC) \<= 3 → Crown of the Kromzek Kings #25194 | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L37) perfect, serve · variable • QuestReward Custom Crown of the Kromzek Kings #2611 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 26>39 | player:GetFaction(NPC) \<= 3 → Dark Runed Crown #31000 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L40) perfect, serve · variable • QuestReward Custom Dark Runed Crown #31515 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 26>42 | player:GetFaction(NPC) \<= 3 → Frostreaver's Velium Crown #30507 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L43) perfect, serve · variable • QuestReward Custom Frostreaver's Velium Crown #2610 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 26>45 | player:GetFaction(NPC) \<= 3 → Resonant Helm #31035 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L46) perfect, serve · variable • QuestReward Custom Resonant Helm #31517 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 26>48 | player:GetFaction(NPC) \<= 3 → Runed Protector's Helm #31021 | [L49 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Armorer_Slade.lua#L49) perfect, serve · variable • QuestReward Custom Runed Protector's Helm #31516 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05311

**Royal Scribe Kaavin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Scribe_Kaavin.lua)

NPC candidates 129021

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Royal_Scribe_Kaavin.lua#L3) Royal, Scribe, Dain, Frostreaver, 11, 982, Anyhow, everything, currently, detailing, posterity, business · directions, greeting · variable |

## T05321

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "krystorf" |

## T05312

**Seneschal Aldikar** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Seneschal_Aldikar.lua)

NPC candidates 129000

**Inputs** · hail / accept this task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Seneschal_Aldikar.lua#L3) Seneschal, Aldikar, Commander, Armies, Thurgadin, Sword, Dain, Kael, Drakkel, temperatures, undergoing, continent, currently, impressed · variable |
| event\_say · 4 | e.message:findi("accept this task") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Seneschal_Aldikar.lua#L5) Rodrick, Dain, Coldain, Brell, accursed, directly, insignia, combine, dispose · request, gratitude • SummonCursorItem Traitor's Bane Box #17055 |
| event\_trade · 13 | Velium Coldain Insignia Ring #30164 |  |
| event\_trade · 13>14 | Velium Coldain Insignia Ring #30164 → NPC.X == -3 and NPC.Y == 693 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Seneschal_Aldikar.lua#L15) Gorr, further, victory, willing, assist, follow · gratitude · variable • QuestReward Velium Coldain Insignia Ring #30164 |
| event\_trade · 13>18 | Velium Coldain Insignia Ring #30164 → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Seneschal_Aldikar.lua#L19) Dain, instruct, further, session, court, royal · directions · variable • QuestReward Velium Coldain Insignia Ring #30164 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 27 | e.wp == 15 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Seneschal_Aldikar.lua#L28) overheard, behind, share, door, shut |
| event\_waypoint\_arrive · 29 | e.wp == 16 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Seneschal_Aldikar.lua#L30) Kael, completed, prepared, assault, happen, itself |
| event\_waypoint\_arrive · 31 | e.wp == 17 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Seneschal_Aldikar.lua#L32) Rodrick, Coldain, Kromrif, hostilities, impossible, treachery, believe, faction |
| event\_waypoint\_arrive · 33 | e.wp == 18 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Seneschal_Aldikar.lua#L34) Dain, masterminds, outlander, poisoning, promising, citizens |
| event\_waypoint\_arrive · 35 | e.wp == 19 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Seneschal_Aldikar.lua#L36) outlander, accept, task · question |
| event\_waypoint\_arrive · 37 | e.wp == 20 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Seneschal_Aldikar.lua#L38) Farewell |

## T05313

**Sentinel Paxin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Sentinel_Paxin.lua)

NPC candidates 129089

**Inputs** · hail / door / beyond

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Sentinel_Paxin.lua#L3) Dain, Icewell, Enjoy, offlanders, exploring, offlander, permitted, friendly · greeting |
| event\_say · 4 | e.message:findi("door") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Sentinel_Paxin.lua#L5) Dain, permitted, entrance, behind, beyond, chance · variable |
| event\_say · 6 | e.message:findi("beyond") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Sentinel_Paxin.lua#L7) Grand, Historian, magically, wonderous, beyond, sealed, along · variable |

## T05314

**Sentry Ellison** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Sentry_Ellison.lua)

NPC candidates 129001

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Sentry_Ellison.lua#L3) Sentry, Ellison, Whatzi, Jon, Huh, Move, somethin', sleepin', appears, dropped, lookin' · greeting, question |

## T05315

**Timer** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Timer.lua)

NPC candidates 129010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "zonereset", 7200000 |
| event\_timer · - | — | stop\_timer "zonereset" |

## T05316

**Watcher Devin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Watcher_Devin.lua)

NPC candidates 129088

**Inputs** · hail / hall / loremaster

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Watcher_Devin.lua#L3) Down, Brell, ancestors, desecrate, attempt, swiftly, sacred · greeting · variable |
| event\_say · 4 | e.message:findi("hall") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Watcher_Devin.lua#L5) Hall, Ancestors, Thurgadin, Therein, Loremaster, Solstrin, Keeper, greatest, current, leaders, bodies, heroes |
| event\_say · 6 | e.message:findi("loremaster") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Watcher_Devin.lua#L7) Loremaster, Solstrin, Keeper, Hall, current, returns, almost, always, leaves |

## T05317

**Watcher Scots** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Watcher_Scots.lua)

NPC candidates 129087

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadinb/Watcher_Scots.lua#L3) points, shakes, throat, sadly, head |

