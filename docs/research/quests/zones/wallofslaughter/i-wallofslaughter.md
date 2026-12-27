# wallofslaughter · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a broken egg](#i07942) · [a mangled muramite captain](#i07930) · [a murk hatchling](#i07943) · [a nervous guardian](#i07931) · [a portal crystal](#i07932) · [a portal crystal](#i07944) · [a quivering egg](#i07945) · [a spiritbound feran](#i07933) · [an elite kyv hunter](#i07946) · [default](#i07947) · [Discordling Spiritcaller](#i07920) · [Discordling Warfiend](#i07921) · [druid trap](#i07934) · [Durunal the Cursebearer](#i07922) · [Herrian Warfrost](#i07923) · [Hudar Trittan](#i07924) · [Hulcror](#i07925) · [Jarekiv](#i07936) · [Korshawn](#i07937) · [Lightning Lord](#i07926) · [player](#i07948) · [rng trap](#i07935) · [Sandak](#i07938) · [script init](#i07949) · [Shadowhunter](#i07927) · [Tarn Icewind](#i07928) · [Tarn Icewind Spawner](#i07939) · [The Murkglider Hivequeen](#i07929) · [Trelak](#i07940) · [Verow](#i07941)

## I07942

**a broken egg** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/a_broken_egg.lua)

NPC candidates 300104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800 \* 1000 |
| event\_timer · 6 | e.timer == "depop" | depop |

## I07930

**a mangled muramite captain** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523a_mangled_muramite_captain.lua)

NPC candidates 300069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| event\_timer · 6 | e.timer=="depop" | depop |

## I07943

**a murk hatchling** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/a_murk_hatchling.lua)

NPC candidates 300084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600 \* 1000 |
| event\_spawn · - | — | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/a_murk_hatchling.lua#L3) approaches, poison, drips, green |
| event\_combat · 7 | e.joined | stop\_timer "depop" |
| event\_combat · 9 | otherwise | set\_timer "depop", 600 \* 1000 |
| event\_timer · 15 | e.timer == "depop" | depop |

## I07931

**a nervous guardian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523a_nervous_guardian.lua)

NPC candidates 300097

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(300097) | depop\_all 300096 • spawn2 #Lightning\_Lord · 300098, 0, 0, 414.8, 311, 128.6, 256 |

## I07932

**a portal crystal** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523a_portal_crystal.lua)

NPC candidates 300086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | signal #Tarn\_Icewind · 300063, 80 |

## I07944

**a portal crystal** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/a_portal_crystal.lua)

NPC candidates 300023

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | ? #77645 | signal Tarn\_Icewind\_Spawner · 300085, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07945

**a quivering egg** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/a_quivering_egg.lua)

NPC candidates 300083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "hatch", 30 \* 1000 |
| event\_timer · 6 | e.timer == "hatch" | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/a_quivering_egg.lua#L7) murkgliders, shatters, several, emerge, small • spawn2 a\_murk\_hatchling · 300084, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • spawn2 a\_murk\_hatchling · 300084, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • spawn2 a\_broken\_egg · 300104, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop |

## I07933

**a spiritbound feran** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523a_spiritbound_feran.lua)

NPC candidates 300092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #a\_spiritbound\_chimera · 300093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 #a\_spiritbound\_chimera · 300093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 #a\_spiritbound\_chimera · 300093, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07946

**an elite kyv hunter** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/an_elite_kyv_hunter.lua)

NPC candidates 300025, 300026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/an_elite_kyv_hunter.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I07947

**default** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/default.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 2>5>6 | NPC.SpawnPointY \> 250 and player:Class() == "Cleric" → qglobals\["cleric20\_darkdisciples"\] ~= nil and qglobals\[NPC.ID .. "\_darkdisciple"\] == nil and qglobals\["cleric20\_robedropped"\] == nil → math.random(10) == 1 | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/default.lua#L7) medallion, disciple, illusion, falters, hiding • spawn2 eq.ChooseRandom(300072, 300073, 300074, 300080), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global NPC.ID .. "\_darkdisciple", "1", 3, "S30" |
| event\_killed\_merit · 2>5>6>9 | NPC.SpawnPointY \> 250 and player:Class() == "Cleric" → qglobals\["cleric20\_darkdisciples"\] ~= nil and qglobals\[NPC.ID .. "\_darkdisciple"\] == nil and qglobals\["cleric20\_robedropped"\] == nil → math.random(10) == 1 → mob.valid and math.random(4) == 1 | AddItem Dark Red Robe #12433 · 1 • set\_global "cleric20\_robedropped", "1", 1, "H1" |

## I07920

**Discordling Spiritcaller** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Discordling_Spiritcaller.lua)

NPC candidates 300091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| event\_spawn · - | — | spawn2 #a\_spiritbound\_feran · 300092, 0, 0, NPC.X, NPC.Y+15, NPC.Z, NPC.Heading |
| event\_spawn · - | — | spawn2 #a\_spiritbound\_feran · 300092, 0, 0, NPC.X, NPC.Y-15, NPC.Z, NPC.Heading |
| event\_combat · 9 | e.joined | set\_timer "symbol", math.random(3,30) \* 1000 • set\_timer "chant", math.random(3,18) \* 1000 • set\_timer "grip", math.random(3,45) \* 1000 |
| event\_combat · 13 | otherwise | stop\_timer "symbol" • stop\_timer "chant" • stop\_timer "grip" |
| event\_timer · 21 | e.timer=="depop" | stop\_timer "depop" • depop\_all 300093 • depop\_all 300092 • depop |
| event\_timer · 26 | e.timer=="symbol" | CastSpell 1155, NPC.Target.ID • set\_timer "symbol", 60 \* 1000 |
| event\_timer · 29 | e.timer=="chant" | CastSpell 2046, NPC.Target.ID • set\_timer "chant", 18 \* 1000 |
| event\_timer · 32 | e.timer=="grip" | CastSpell 3644, NPC.Target.ID • set\_timer "grip", 60 \* 1000 |

## I07921

**Discordling Warfiend** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Discordling_Warfiend.lua)

NPC candidates 300052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2700 \* 1000 |
| event\_timer · 9 | e.timer == "depop" | depop\_with\_timer |

## I07934

**druid trap** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523druid_trap.lua)

NPC candidates 300095

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 100, NPC.X + 100, NPC.Y - 100, NPC.Y + 100 |
| event\_enter · 6>8 | player:Class() == "Druid" → qglobals\["druid\_epic"\] == "10" and qglobals\["druid\_wos"\]==nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(300096) | spawn2 #Retired\_Soldier · 300096, 0, 0, 414.8, 311, 128.6, 256 • spawn2 #a\_nervous\_guardian · 300097, 0, 0, 396.7, 198, 129, 256 • spawn2 #a\_nervous\_guardian · 300097, 0, 0, 436.6, 198, 129, 256 • set\_timer "depop", 30\*60\*1000 • set\_global "druid\_wos", "1", 3, "M20" |
| event\_timer · 19 | e.timer=="depop" | stop\_timer "depop" • depop\_all 300096 • depop\_all 300097 • depop\_all 300098 • depop\_all 300099 |

## I07922

**Durunal the Cursebearer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Durunal_the_Cursebearer.lua)

NPC candidates 300087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Durunal_the_Cursebearer.lua#L2) Redis, Rithnok, Drema, Reiya, presence, returned, souls, feel |
| event\_spawn · - | — | set\_timer "depop", 3600 \* 1000 |
| event\_combat · 7 | e.joined | CastSpell 13536, NPC.Target.ID • set\_timer "adds", 120\*1000 • set\_timer "epoch", 9\*1000 • set\_timer "gyro", 3\*1000 • set\_timer "thunder", 15\*1000 |
| event\_combat · 14 | otherwise | stop\_timer "adds" • stop\_timer "epoch" • stop\_timer "gyro" • stop\_timer "thunder" |
| event\_timer · 24 | e.timer=="depop" | depop • depop\_all 300088 • depop\_all 300089 • depop\_all 300090 |
| event\_timer · 29 | e.timer=="adds" | spawn2 #Furious\_Lightning\_Elemental · 300088, 0, 0, NPC.X-15, NPC.Y-15, NPC.Z, NPC.Heading • spawn2 #Enraged Lightning Elemental · 300089, 0, 0, NPC.X+15, NPC.Y-15, NPC.Z, NPC.Heading • spawn2 #Vicious\_Lightning\_Elemental · 300090, 0, 0, NPC.X-15, NPC.Y+15, NPC.Z, NPC.Heading |
| event\_timer · 33 | e.timer=="epoch" | CastSpell 3779, NPC.Target.ID • stop\_timer "epoch" • set\_timer "epoch", 60\*1000 |
| event\_timer · 38 | e.timer=="gyro" | CastSpell 1078, NPC.Target.ID • stop\_timer "gyro" • set\_timer "gyro", 60\*1000 |
| event\_timer · 43 | e.timer=="thunder" | CastSpell 1026, NPC.Target.ID • stop\_timer "thunder" • set\_timer "thunder", 90\*1000 |

## I07923

**Herrian Warfrost** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Herrian_Warfrost.lua)

NPC candidates 300057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 30 \* 60 \* 1000 |
| event\_combat · 6 | e.joined | set\_timer "freeze", math.random(3,15) \* 1000 • set\_timer "hoar", math.random(3,15) \* 1000 • stop\_timer "depop" |
| event\_combat · 10 | otherwise | stop\_timer "freeze" • stop\_timer "hoar" • set\_timer "depop", 5 \* 60 \* 1000 |
| event\_timer · 18 | e.timer == "freeze" | CastSpell 5819, NPC.Target.ID • set\_timer "freeze", 20 \* 1000 |
| event\_timer · 21 | e.timer == "hoar" | CastSpell 5818, NPC.Target.ID • set\_timer "hoar", 20 \* 1000 |
| event\_timer · 24 | e.timer == "depop" | depop\_all 300058 • depop |

## I07924

**Hudar Trittan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Hudar_Trittan.lua)

NPC candidates 300038

**Inputs** · hail \| shaman\_epic \| 12 / caller \| shaman\_epic \| 12 / fooled \| shaman\_epic \| 12

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") and qglobals\["shaman\_epic"\] == "12" | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Hudar_Trittan.lua#L6) \[caller\] · business, speaking, caller, looks, side · question · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Hudar_Trittan.lua#L6) caller |
| event\_say · 7 | e.message:findi("caller") and qglobals\["shaman\_epic"\] == "12" | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Hudar_Trittan.lua#L8) \[fooled\] · spiritcaller, upsetting, creature, fortress, harmless · directions, warning · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Hudar_Trittan.lua#L8) fooled |
| event\_say · 9 | e.message:findi("fooled") and qglobals\["shaman\_epic"\] == "12" and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(300091) | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Hudar_Trittan.lua#L10) creature, overcome, patient, moment, alone · directions, standing • spawn2 #Discordling\_Spiritcaller · 300091, 0, 0, 734, 265.8, 129.5, 384 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07925

**Hulcror** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Hulcror.lua)

NPC candidates 300066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "plague", 2 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "plague" |
| event\_timer · 10 | e.timer == "plague" | stop\_timer "plague" • CastSpell 5713, NPC.Target.ID |

## I07936

**Jarekiv** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Jarekiv.lua)

Empty file. No dialogue inferred.

## I07937

**Korshawn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua)

NPC candidates 300039

**Inputs** · hail / bones / heirloom / head / arm / wrist / hand / chest / leg / feet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFaction(NPC) \<= 2 → e.message:findi("hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L6) \[bones\] · Muramites, Hmm, Half, Kuua's, Mata, Muram, allegiance, speaking, warriors, already, dragorn · question |
| event\_say · 4>7 | player:GetFaction(NPC) \<= 2 → e.message:findi("bones") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L8) \[heirlooms\] · Muramites, Dranik's, Consumed, responsibility, continuing, abandoned, anonymity, heirlooms · directions, conflict |
| event\_say · 4>9 | player:GetFaction(NPC) \<= 2 → e.message:findi("heirloom") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L10) \[hands / wrists / arms / head / chest / legs / feet\] · Dranik's, Dranik, interested, chaplains, dressings, children, interest · request, question |
| event\_say · 4>11 | player:GetFaction(NPC) \<= 2 → e.message:findi("head") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L12) Muramites, High, Council, Eight, Dranik, Jelvan, Eldest, Mata, Muram, Kuuan, scepters, trophies, ancient, candles · request, gratitude |
| event\_say · 4>13 | player:GetFaction(NPC) \<= 2 → e.message:findi("arm") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L14) Mata, Muram, Discord's, Darkening, Kuua, Old, Discord, Muramites, willingness, ancestors, landmarks, landscape, denizens · request, directions, gratitude |
| event\_say · 4>15 | player:GetFaction(NPC) \<= 2 → e.message:findi("wrist") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L16) Dranik, Among, Dranik's, Muramites, Blood, Standard, Sons, creations, firstborn, artifact, fearsome, fighting · request, standing, conflict |
| event\_say · 4>17 | player:GetFaction(NPC) \<= 2 → e.message:findi("hand") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L18) Harbinger's, Spire, Muramites, Mata, Muram, Muramite, communication, discordlings, discordling, captains, chaplain · request |
| event\_say · 4>19 | player:GetFaction(NPC) \<= 2 → e.message:findi("chest") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L20) Jayruk, Jayruk's, Vrenlar, communications, ceremonial, expecting, important, receiving · request, directions |
| event\_say · 4>21 | player:GetFaction(NPC) \<= 2 → e.message:findi("leg") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L22) Kuua, Discord, Muramites, Discord-ravaged, Others, Discord's, Regardless, Mata, Muram, Dragorn, Muramite, conquests, honorable, lingering · request, gratitude |
| event\_say · 4>23 | player:GetFaction(NPC) \<= 2 → e.message:findi("feet") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L24) Discord, Kuua, Muramite, Kuuan, Mata, Muram's, Muramites, Dranik, conspired, descended, determine, remaining, traitors' · request, hunt, gratitude |
| event\_say · 26 | otherwise | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L27) hisses |
| event\_trade · 36>38 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51446 + ? #51474 + ? #51474 | [L39 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L39) Muramites, You've, construction, discordlings, information, responsible, promised · gratitude · variable |
| event\_trade · 36>38>40 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51446 + ? #51474 + ? #51474 → class == "Enchanter" or player.GM | QuestReward ? #70835 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>38>43 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51446 + ? #51474 + ? #51474 → class == "Wizard" or player.GM | QuestReward ? #70821 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>38>46 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51446 + ? #51474 + ? #51474 → class == "Magician" or player.GM | QuestReward ? #70828 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>38>49 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51446 + ? #51474 + ? #51474 → class == "Necromancer" or player.GM | QuestReward ? #70814 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>54 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51445 + ? #51473 + ? #51473 | [L55 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L55) You've, Muramite, recovered, promised, rekindle, dragorn, spirits · gratitude |
| event\_trade · 36>54>56 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51445 + ? #51473 + ? #51473 → class == "Enchanter" or player.GM | QuestReward ? #70834 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>54>59 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51445 + ? #51473 + ? #51473 → class == "Wizard" or player.GM | QuestReward ? #70820 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>54>62 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51445 + ? #51473 + ? #51473 → class == "Magician" or player.GM | QuestReward ? #70827 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>54>65 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51445 + ? #51473 + ? #51473 → class == "Necromancer" or player.GM | QuestReward ? #70813 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>68 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51444 + ? #51472 + ? #51472 | [L69 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L69) You've, Old, Kuua, Hopefully, Muramites, ancestors, recovered, promised, grounds, pillage · directions, gratitude |
| event\_trade · 36>68>70 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51444 + ? #51472 + ? #51472 → class == "Enchanter" or player.GM | QuestReward ? #70833 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>68>73 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51444 + ? #51472 + ? #51472 → class == "Wizard" or player.GM | QuestReward ? #70819 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>68>76 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51444 + ? #51472 + ? #51472 → class == "Magician" or player.GM | QuestReward ? #70826 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>68>79 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51444 + ? #51472 + ? #51472 → class == "Necromancer" or player.GM | QuestReward ? #70812 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>82 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51440 + ? #51468 + ? #51468 | [L83 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L83) You've, Duskfall, Chronicles, Discord, recovered, promised, against, dragorn, battle · gratitude, conflict |
| event\_trade · 36>82>84 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51440 + ? #51468 + ? #51468 → class == "Enchanter" or player.GM | QuestReward ? #70832 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>82>87 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51440 + ? #51468 + ? #51468 → class == "Wizard" or player.GM | QuestReward ? #70818 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>82>90 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51440 + ? #51468 + ? #51468 → class == "Magician" or player.GM | QuestReward ? #70825 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>82>93 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51440 + ? #51468 + ? #51468 → class == "Necromancer" or player.GM | QuestReward ? #70811 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>96 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51441 + ? #51469 + ? #51469 + ? #51469 | [L97 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L97) Yumall, Alas, Dranik, otherwise, recognize, markings, promised, prepare |
| event\_trade · 36>96>98 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51441 + ? #51469 + ? #51469 + ? #51469 → class == "Enchanter" or player.GM | QuestReward ? #70837 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>96>101 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51441 + ? #51469 + ? #51469 + ? #51469 → class == "Wizard" or player.GM | QuestReward ? #70823 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>96>104 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51441 + ? #51469 + ? #51469 + ? #51469 → class == "Magician" or player.GM | QuestReward ? #70830 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>96>107 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51441 + ? #51469 + ? #51469 + ? #51469 → class == "Necromancer" or player.GM | QuestReward ? #70816 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>110 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51442 + ? #51470 + ? #51470 + ? #51470 | [L111 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L111) You've, Dragorn, City, Ember, Hopefully, Muramites, ancestors, recovered, leggings, promised, grounds · directions, gratitude · variable |
| event\_trade · 36>110>112 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51442 + ? #51470 + ? #51470 + ? #51470 → class == "Enchanter" or player.GM | QuestReward ? #70838 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>110>115 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51442 + ? #51470 + ? #51470 + ? #51470 → class == "Wizard" or player.GM | QuestReward ? #70824 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>110>118 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51442 + ? #51470 + ? #51470 + ? #51470 → class == "Magician" or player.GM | QuestReward ? #70831 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>110>121 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51442 + ? #51470 + ? #51470 + ? #51470 → class == "Necromancer" or player.GM | QuestReward ? #70817 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>124 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51443 + ? #51471 + ? #51471 | [L125 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Korshawn.lua#L125) Excellent, nonetheless, promised, slippers, efforts, shudder · gratitude · variable |
| event\_trade · 36>124>126 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51443 + ? #51471 + ? #51471 → class == "Enchanter" or player.GM | QuestReward ? #70836 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>124>129 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51443 + ? #51471 + ? #51471 → class == "Wizard" or player.GM | QuestReward ? #70822 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>124>132 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51443 + ? #51471 + ? #51471 → class == "Magician" or player.GM | QuestReward ? #70829 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 36>124>135 | player:GetFaction(NPC) \<= 2 or player.GM and (class == "Magician" or class == "Enchanter" or class == "Wizard" or class == "Necromancer" or player.GM) → ? #51443 + ? #51471 + ? #51471 → class == "Necromancer" or player.GM | QuestReward ? #70815 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07926

**Lightning Lord** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Lightning_Lord.lua)

NPC candidates 300098

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 90 |
| event\_spawn · - | — | set\_timer "check\_hp", 1000 |
| event\_spawn · - | — | set\_timer "eshock", 30\*1000 |
| event\_spawn · - | — | CastSpell 5810, NPC.ID |
| event\_hp · 9 | e.hp\_event == 90 | AddToHateList NPC.HateRandom, 1 • spawn2 #Lightning\_Loyalist · 300099, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 75 |
| event\_hp · 12 | e.hp\_event == 75 | AddToHateList NPC.HateRandom, 1 • spawn2 #Lightning\_Loyalist · 300099, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 60 |
| event\_hp · 15 | e.hp\_event == 60 | AddToHateList NPC.HateRandom, 1 • spawn2 #Lightning\_Loyalist · 300099, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 45 |
| event\_hp · 18 | e.hp\_event == 45 | AddToHateList NPC.HateRandom, 1 • spawn2 #Lightning\_Loyalist · 300099, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 30 |
| event\_hp · 21 | e.hp\_event == 30 | AddToHateList NPC.HateRandom, 1 • spawn2 #Lightning\_Loyalist · 300099, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_next\_hp\_event 15 |
| event\_hp · 24 | e.hp\_event == 15 | AddToHateList NPC.HateRandom, 1 • spawn2 #Lightning\_Loyalist · 300099, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 30>31>33 | e.timer=="check\_hp" → NPC.HPRatio \< 15 → npc.valid | SetHP NPC.MaxHP |
| event\_timer · 38 | e.timer=="eshock" | CastSpell 5810, NPC.ID |

## I07948

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 3 | NPC:HasItem(12080) and qglobals\["cleric20\_darkdisciples"\] ~= nil | [L4 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/player.lua#L4) Enchanted, Signet, Disciples, begins, glow |
| event\_enter\_zone · 7>8 | NPC:HasItem(69941) and NPC:HasItem(69952) and NPC:HasItem(69942) and NPC:HasItem(69983) → qglobals\["paladin\_wos"\] == nil | spawn2 #Durunal\_the\_Cursebearer · 300087, 0, 0, -1118.76, 1007, 13.45, 226 • set\_global "paladin\_wos", "1", 3, "H2" |
| event\_enter\_zone · 14 | qglobals\["ranger\_epic"\] == "8" and qglobals\["rng\_spawn\_wos"\] == nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(300057) | unique\_spawn #Herrian\_Warfrost · 300057, 0, 0, -1491, 2015, 51.2, 192 • spawn2 an\_excited\_builder · 300058, 0, 0, -1495, 1965, 51.2, 160 • spawn2 an\_excited\_builder · 300058, 0, 0, -1447, 2014, 51.2, 220 • spawn2 an\_excited\_builder · 300058, 0, 0, -1454, 1976, 51.2, 192 |
| event\_loot · 24>26>27 | NPC:Class() == "Warrior" and e.item.ID == 60312 → qglobals\["warrior\_epic"\] == "10" → qglobals\["warr\_epic\_wos"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "warr\_epic\_wos", "1", 5, "F" |
| event\_loot · 34>36>37 | NPC:Class() == "Wizard" and e.item.ID == 11445 → qglobals\["wiz\_epic"\] == "1" → qglobals\["wiz\_wos\_chest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "wiz\_wos\_chest", "1", 5, "F" |
| event\_loot · 44>46 | NPC:Class() == "Paladin" and e.item.ID == 69971 → qglobals\["paladin\_epic"\] == "6" and qglobals\["paladin\_epic\_wos"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "paladin\_epic\_wos", "1", 5, "F" |
| event\_loot · 44 | NPC:Class() == "Paladin" and e.item.ID == 69971 | [L50 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/player.lua#L50) Irak, Altil, instrument, soulstones, seconds, cursed, misery · request, standing |
| event\_loot · 51>53 | NPC:Class() == "Cleric" and e.item.ID == 12433 → qglobals\["cleric20\_robedropped"\] ~= nil | DelGlobal "cleric20\_robedropped" • DelGlobal "cleric20\_darkdisciples" |
| event\_loot · 59>61>62 | NPC:Class() == "Shaman" and e.item.ID == 57404 → qglobals\["shaman\_epic"\] == "12" → qglobals\["shaman\_epic\_wos"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "shaman\_epic\_wos", "1", 5, "F" |
| event\_loot · 69>71>72 | NPC:Class() == "Druid" and e.item.ID == 62872 → qglobals\["druid\_epic"\] == "10" → qglobals\["druid\_epic\_wos"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "druid\_epic\_wos", "1", 5, "F" |
| event\_loot · 79>81>82 | NPC:Class() == "Ranger" and e.item.ID == 76999 → qglobals\["ranger\_epic"\] == "8" → qglobals\["rng\_wos\_chest"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "rng\_wos\_chest", "1", 5, "F" |
| event\_loot · 89>91>92 | NPC:Class() == "Enchanter" and e.item.ID == 57919 → qglobals\["ench\_epic"\] == "9" → qglobals\["ench\_wos\_chest"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "ench\_wos\_chest", "1", 5, "F" |
| file · - | — | [L103 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/player.lua#L103) Anguish, Fallen, Palace |
| event\_click\_door · 116>134 | door\_id == 3 → not is\_gm and is\_anguish\_door\_on\_cooldown | [L135 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/player.lua#L135) Anguish, underneath, opening, door, feel, hand |
| event\_click\_door · 116>136 | door\_id == 3 → not is\_gm and not has\_trials | [L137 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/player.lua#L137) Muramite, Proving, Grounds, complete, trials, raid |
| event\_click\_door · 116>138 | door\_id == 3 → not is\_gm and not has\_signets | [L139 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/player.lua#L139) Though, Anguish, Fallen, Palace, Discord, environment, yourself, asunder, protect, venture · directions |
| event\_click\_door · 116>140>144 | door\_id == 3 → otherwise → not dz.valid | [L145 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/player.lua#L145) Anguish, Fallen, Palace, entrance, allows, swings, door, wide |

## I07935

**rng trap** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523rng_trap.lua)

NPC candidates 300100

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 75, NPC.X + 75, NPC.Y - 75, NPC.Y + 75 |
| event\_enter · 6>8 | player:Class() == "Ranger" → qglobals\["ranger\_epic"\] == "6" and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(300069) and player:HasItem(62628) | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523rng_trap.lua#L9) Heated, Loadstone, moment, gets, warm • spawn2 #a\_mangled\_muramite\_captain · 300069, 0, 0, 234, -1196, -8.3, 380 • spawn2 aged\_ukun · 300070, 0, 0, 248, -1176, -8.3, 380 • spawn2 aged\_ukun · 300070, 0, 0, 234, -1216, -8.3, 380 • depop\_with\_timer |

## I07938

**Sandak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua)

NPC candidates 300044

**Inputs** · hail / mementos / statue / final disagreement / portal / explosion / sword / friends

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFaction(NPC) \<= 2 → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L6) \[friends / mementos\] · Muramites, Legions, Mata, Muram, Kuua, childhood, destroyed, included, mementos, stranger · greeting |
| event\_say · 4>7 | player:GetFaction(NPC) \<= 2 → e.message:findi("mementos") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L8) \[statue\] · Jayruk, Hunter, Makyah, Fierce, Mata, Muram, Muramite, accompanied, inspiration, sacrifice, defiance, glorious |
| event\_say · 4>9 | player:GetFaction(NPC) \<= 2 → e.message:findi("statue") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L10) Makyah, Muramites, apparently, appreciate, reassemble, terrifying, destroyed · request, directions, gratitude |
| event\_say · 4>11 | player:GetFaction(NPC) \<= 2 → e.message:findi("final disagreement") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L12) \[portal\] · Legion, Mata, Muram, Zakariv, Rather, achieve, dragorn, fateful, greater, refused · standing |
| event\_say · 4>13 | player:GetFaction(NPC) \<= 2 → e.message:findi("portal") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L14) \[explosion\] · Muramites, Rurof, Negotiator, Zakariv, Shortly, riftseekers, grievously, horrendous, struggling, agreement |
| event\_say · 4>15 | player:GetFaction(NPC) \<= 2 → e.message:findi("explosion") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L16) \[sword\] · Rurof's, Muramites, Still, discrimination, battlefield, riftseekers, destroying, traitorous · trade, conflict |
| event\_say · 4>17 | player:GetFaction(NPC) \<= 2 → e.message:findi("sword") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L18) Zakariv's, scavengers, beautiful, shattered, turning, battle · request, directions, gratitude |
| event\_say · 4>19 | player:GetFaction(NPC) \<= 2 → e.message:findi("friends") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L20) \[final disagreement\] · While, Zakariv, Darkening, comrades-in-arms, disagreement, degenerated, differences, particular |
| event\_say · 22 | otherwise | [L23 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L23) approach, attack, hisses · conflict |
| event\_trade · 31>32 | player:GetFaction(NPC) \<= 2 and (class == "Warrior" or class == "Paladin" or class == "Shadowknight" or class == "Bard" or class == "Monk" or class == "Beastlord" or class == "Berserker" or class == "Ranger" or class == "Rogue") → Dragorn Head Statue Piece #36504 + Dragorn Torso Statue Piece #36505 + Dragorn Leg Statue Piece #36506 + Dragorn Feet Statue Piece #36507 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L33) You've, Muramite, generations, inspiration, darkness, together, protect · request, directions, question • QuestReward ? #71135 · XP 100000 · coin 0c 0s 0g 0p • Faction Dranik Loyalists #1016 5 • Faction Overlord Mata Muram #1013 -1 |
| event\_trade · 31>37 | player:GetFaction(NPC) \<= 2 and (class == "Warrior" or class == "Paladin" or class == "Shadowknight" or class == "Bard" or class == "Monk" or class == "Beastlord" or class == "Berserker" or class == "Ranger" or class == "Rogue") → Ornate Dragorn Sword Hilt #36500 + Broken Dragorn Sword Tip #36501 + Shattered Half of a Dragorn Sword #36502 + Bent Half of a Dragorn Sword #36503 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L38) Zakariv, enchantments, returning, anything, reforged, remember · request, gratitude • QuestReward ? #71151 · XP 100000 · coin 0c 0s 0g 0p • Faction Dranik Loyalists #1016 5 • Faction Overlord Mata Muram #1013 -1 |
| event\_trade · 43>44 | player:GetFaction(NPC) \<= 2 and (class == "Magician" or class == "Wizard" or class == "Enchanter" or class == "Cleric" or class == "Druid" or class == "Shaman" or class == "Necromancer") → Dragorn Head Statue Piece #36504 + Dragorn Torso Statue Piece #36505 + Dragorn Leg Statue Piece #36506 + Dragorn Feet Statue Piece #36507 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L45) You've, Muramite, generations, inspiration, darkness, together, protect · request, directions, question • QuestReward ? #71136 · XP 100000 · coin 0c 0s 0g 0p • Faction Dranik Loyalists #1016 5 • Faction Overlord Mata Muram #1013 -1 |
| event\_trade · 43>49 | player:GetFaction(NPC) \<= 2 and (class == "Magician" or class == "Wizard" or class == "Enchanter" or class == "Cleric" or class == "Druid" or class == "Shaman" or class == "Necromancer") → Ornate Dragorn Sword Hilt #36500 + Broken Dragorn Sword Tip #36501 + Shattered Half of a Dragorn Sword #36502 + Bent Half of a Dragorn Sword #36503 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Sandak.lua#L50) Zakariv, enchantments, returning, anything, reforged, remember · request, gratitude • QuestReward ? #71152 · XP 100000 · coin 0c 0s 0g 0p • Faction Dranik Loyalists #1016 5 • Faction Overlord Mata Muram #1013 -1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07949

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'redwing' |

## I07927

**Shadowhunter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Shadowhunter.lua)

NPC candidates 300050

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2700 \* 1000 |
| event\_timer · 9 | e.timer == "depop" | depop\_with\_timer |

## I07928

**Tarn Icewind** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523Tarn_Icewind.lua)

NPC candidates 300063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'reset', 600 \* 1000 |
| event\_combat · 8 | e.joined | set\_timer 'Tadds', 60 \* 1000 • stop\_timer 'reset' |
| event\_combat · 11 | otherwise | stop\_timer 'Tadds' • set\_timer 'reset', 600 \* 1000 |
| event\_timer · 18 | e.timer == 'Tadds' | spawn2 a\_raging\_feran · 300065, 0, 0, 559, 136, -4, 39 • spawn2 a\_snarling\_feran · 300062, 0, 0, 559, 136, -4, 39 |
| event\_timer · 26 | e.timer == 'reset' | stop\_timer 'reset' • signal Tarn\_Icewind\_Spawner · 300085, 3 |
| event\_death\_complete · - | — | signal Tarn\_Icewind\_Spawner · 300085, 2 |

## I07939

**Tarn Icewind Spawner** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Tarn_Icewind_Spawner.lua)

NPC candidates 300085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "spawnevent", 3 \* 1000 |
| event\_signal · 8>11 | e.signal == 1 → ice\_crystal == 4 | [L13 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Tarn_Icewind_Spawner.lua#L13) creature, crystals, energy, portal, pulse • depop\_all 300023 • unique\_spawn #Tarn\_Icewind · 300063, 0, 0, 554, 138, -6, 510 • spawn2 #a\_portal\_crystal · 300086, 0, 0, 634, 64, 4.22, 0 • spawn2 #a\_portal\_crystal · 300086, 0, 0, 631, 216, 4.22, 0 • spawn2 #a\_portal\_crystal · 300086, 0, 0, 483, 211, 4.22, 0 • spawn2 #a\_portal\_crystal · 300086, 0, 0, 487, 69, 4.22, 0 |
| event\_signal · 22 | e.signal == 2 | depop\_with\_timer |
| event\_signal · 24 | e.signal == 3 | set\_timer "spawnevent", 5 \* 1000 |
| event\_timer · 31 | e.timer == "spawnevent" | stop\_timer "spawnevent" • depop\_all 300063 • depop\_all 300086 • spawn2 a\_portal\_crystal · 300023, 0, 0, 634, 64, 4.22, 0 • spawn2 a\_portal\_crystal · 300023, 0, 0, 631, 216, 4.22, 0 • spawn2 a\_portal\_crystal · 300023, 0, 0, 483, 211, 4.22, 0 • spawn2 a\_portal\_crystal · 300023, 0, 0, 487, 69, 4.22, 0 |

## I07929

**The Murkglider Hivequeen** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523The_Murkglider_Hivequeen.lua)

NPC candidates 300042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "adds", 40 \* 1000 • set\_timer "hate", 5 \* 1000 |
| event\_combat · 5 | otherwise | stop\_timer "adds" • stop\_timer "hate" |
| event\_timer · 12 | e.timer == "adds" | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/%2523The_Murkglider_Hivequeen.lua#L13) immediately, several, almost, ground, quiver • spawn2 a\_quivering\_egg · 300083, 0, 0, NPC.X, NPC.Y-5, NPC.Z+5, 0 • spawn2 a\_quivering\_egg · 300083, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z+5, 0 • spawn2 a\_quivering\_egg · 300083, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z+5, 0 |
| event\_timer · 17>21 | e.timer=="hate" → npc.valid and not npc:IsEngaged() and (npc.NPCTypeID == 300084 or npc.NPCTypeID == 300035) | AddToHateList NPC.HateRandom, 1 |

## I07940

**Trelak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua)

NPC candidates 300040

**Inputs** · hail / willing / helm / sleeve / bracer / glove / breastplate / legging / walking stick / boot / muramite

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | player:GetFaction(NPC) \<= 1 → e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L6) \[willing\] · Trelak, Surely, prestigious, qualities, recapture, strangers, officers · request, greeting, question |
| event\_say · 4>7 | player:GetFaction(NPC) \<= 1 → e.message:findi("willing") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L8) \[helm / sleeves / bracers / gloves / breastplate / leggings / boots\] · Darkening, breastplate, viciousness, mightiest, preparing, ferocity · hunt |
| event\_say · 4>9 | player:GetFaction(NPC) \<= 1 → e.message:findi("helm") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L10) \[walking stick\] · Makyah, Patorav, Wherever, sustenance, continue, archers, carried, certain · request, standing |
| event\_say · 4>11 | player:GetFaction(NPC) \<= 1 → e.message:findi("sleeve") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L12) Though, Muramites, Which, possessions, enchanted, embossed, probably, retrieve · request, hunt |
| event\_say · 4>13 | player:GetFaction(NPC) \<= 1 → e.message:findi("bracer") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L14) Muramites, Kuuan, Ore, riftseeker's, riftseekers, techniques, important, materials · request, directions |
| event\_say · 4>15 | player:GetFaction(NPC) \<= 1 → e.message:findi("glove") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L16) Makyah, Fierce, Enemies, Makyah's, enchantments, momentarily, interested, techniques, recovered · request, directions |
| event\_say · 4>17 | player:GetFaction(NPC) \<= 1 → e.message:findi("breastplate") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L18) Jayruk, Simply, breastplate, expeditions, murkgliders, ceremonial, protecting · request, trade, conflict |
| event\_say · 4>19 | player:GetFaction(NPC) \<= 1 → e.message:findi("legging") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L20) Muramites, discordling, accomplish, destroying, instrument, particular · request, directions |
| event\_say · 4>21 | player:GetFaction(NPC) \<= 1 → e.message:findi("walking stick") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L22) Patorav, Thus, Though, enchantments, encountered, beneficial, interested, whispering · request, directions, gratitude |
| event\_say · 4>23 | player:GetFaction(NPC) \<= 1 → e.message:findi("boot") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L24) \[Muramite\] · Though, Muramites, Proving, Grounds, Dranik's, Ethask, Thrown, Seriously, Muramite, Mortally, discordlings, tranquility, customers, inhabited · directions |
| event\_say · 4>25 | player:GetFaction(NPC) \<= 1 → e.message:findi("muramite") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L26) Muramite, Ethask, Cruelty, Medal, Ethask's, particular, celebrate, dastardly, victories, received · request, hunt, directions |
| event\_say · 28 | otherwise | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L29) hisses |
| event\_trade · 38>40 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51475 + ? #51482 + ? #51482 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L41) Patorav's, Wear, fascinating, appearance, graciously, reflecting, honorably · gratitude |
| event\_trade · 38>40>42 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51475 + ? #51482 + ? #51482 → class == "Warrior" or player.GM | QuestReward ? #70853 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>40>45 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51475 + ? #51482 + ? #51482 → class == "Paladin" or player.GM | QuestReward ? #70867 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>40>48 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51475 + ? #51482 + ? #51482 → class == "Shadow Knight" or player.GM | QuestReward ? #70881 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>40>51 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51475 + ? #51482 + ? #51482 → class == "Bard" or player.GM | QuestReward ? #70902 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>40>54 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51475 + ? #51482 + ? #51482 → class == "Cleric" or player.GM | QuestReward ? #70860 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>59 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51479 + ? #51486 + ? #51486 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L60) armplates, handing, items, takes |
| event\_trade · 38>59>61 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51479 + ? #51486 + ? #51486 → class == "Warrior" or player.GM | QuestReward ? #70854 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>59>64 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51479 + ? #51486 + ? #51486 → class == "Paladin" or player.GM | QuestReward ? #70868 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>59>67 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51479 + ? #51486 + ? #51486 → class == "Shadow Knight" or player.GM | QuestReward ? #70882 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>59>70 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51479 + ? #51486 + ? #51486 → class == "Bard" or player.GM | QuestReward ? #70903 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>59>73 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51479 + ? #51486 + ? #51486 → class == "Cleric" or player.GM | QuestReward ? #70861 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>76 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51480 + ? #51487 + ? #51487 | [L77 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L77) riftseeker, replenish, earlier, pulsing, bracer |
| event\_trade · 38>76>78 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51480 + ? #51487 + ? #51487 → class == "Warrior" or player.GM | QuestReward ? #70855 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>76>81 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51480 + ? #51487 + ? #51487 → class == "Paladin" or player.GM | QuestReward ? #70869 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>76>84 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51480 + ? #51487 + ? #51487 → class == "Shadow Knight" or player.GM | QuestReward ? #70883 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>76>87 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51480 + ? #51487 + ? #51487 → class == "Bard" or player.GM | QuestReward ? #70904 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>76>90 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51480 + ? #51487 + ? #51487 → class == "Cleric" or player.GM | QuestReward ? #70862 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>93 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51481 + ? #51488 + ? #51488 | [L94 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L94) enchantments, crystals, designs, earlier, begins |
| event\_trade · 38>93>95 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51481 + ? #51488 + ? #51488 → class == "Warrior" or player.GM | QuestReward ? #70856 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>93>98 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51481 + ? #51488 + ? #51488 → class == "Paladin" or player.GM | QuestReward ? #70870 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>93>101 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51481 + ? #51488 + ? #51488 → class == "Shadow Knight" or player.GM | QuestReward ? #70884 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>93>104 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51481 + ? #51488 + ? #51488 → class == "Bard" or player.GM | QuestReward ? #70905 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>93>107 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51481 + ? #51488 + ? #51488 → class == "Cleric" or player.GM | QuestReward ? #70863 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>110 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51476 + ? #51483 + ? #51483 + ? #51483 | [L111 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L111) Jayruk, breastplate, pretending, returning, brighter, confirms · gratitude, trade |
| event\_trade · 38>110>112 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51476 + ? #51483 + ? #51483 + ? #51483 → class == "Warrior" or player.GM | QuestReward ? #70858 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>110>115 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51476 + ? #51483 + ? #51483 + ? #51483 → class == "Paladin" or player.GM | QuestReward ? #70872 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>110>118 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51476 + ? #51483 + ? #51483 + ? #51483 → class == "Shadow Knight" or player.GM | QuestReward ? #70886 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>110>121 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51476 + ? #51483 + ? #51483 + ? #51483 → class == "Bard" or player.GM | QuestReward ? #70907 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>110>124 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51476 + ? #51483 + ? #51483 + ? #51483 → class == "Cleric" or player.GM | QuestReward ? #70865 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>127 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51477 + ? #51484 + ? #51484 + ? #51484 | [L128 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L128) Muramite, discordlings, approvingly, developed, technique, fiendish · request, hunt, question |
| event\_trade · 38>127>129 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51477 + ? #51484 + ? #51484 + ? #51484 → class == "Warrior" or player.GM | QuestReward ? #70859 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>127>132 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51477 + ? #51484 + ? #51484 + ? #51484 → class == "Paladin" or player.GM | QuestReward ? #70873 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>127>135 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51477 + ? #51484 + ? #51484 + ? #51484 → class == "Shadow Knight" or player.GM | QuestReward ? #70887 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>127>138 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51477 + ? #51484 + ? #51484 + ? #51484 → class == "Bard" or player.GM | QuestReward ? #70908 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>127>141 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51477 + ? #51484 + ? #51484 + ? #51484 → class == "Cleric" or player.GM | QuestReward ? #70866 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>144 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51478 + ? #51485 + ? #51485 | [L145 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Trelak.lua#L145) Ethask's, Ethask, Wear, accomplishing, celebrate, displayed, victories, courage · request |
| event\_trade · 38>144>146 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51478 + ? #51485 + ? #51485 → class == "Warrior" or player.GM | QuestReward ? #70857 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>144>149 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51478 + ? #51485 + ? #51485 → class == "Paladin" or player.GM | QuestReward ? #70871 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>144>152 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51478 + ? #51485 + ? #51485 → class == "Shadow Knight" or player.GM | QuestReward ? #70885 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>144>155 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51478 + ? #51485 + ? #51485 → class == "Bard" or player.GM | QuestReward ? #70906 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · 38>144>158 | player:GetFaction(NPC) \<= 1 or player.GM and (class == "Warrior" or class == "Paladin" or class == "Shadow Knight" or class == "Bard" or class == "Cleric" or player.GM) → ? #51478 + ? #51485 + ? #51485 → class == "Cleric" or player.GM | QuestReward ? #70864 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07941

**Verow** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/wallofslaughter/Verow.lua)

Empty file. No dialogue inferred.

