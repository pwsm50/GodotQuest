# harbingers · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a dragorn sycophant](#i02810) · [Attendant of Light](#i02805) · [Attendant Spawner](#i02807) · [druid epic trap](#i02806) · [Guardian of the Beacon](#i02808) · [player](#i02811) · [Windrush](#i02809)

## I02810

**a dragorn sycophant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/a_dragorn_sycophant.lua)

NPC candidates 335023

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Attendant\_Spawner · 335062, 10 |
| event\_death\_complete · 3 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(335051) | spawn2 #Attendant\_of\_Light · 335051, 0, 0, -1403, 391.99, 570.58, 269.2 • spawn2 a\_discordling\_harasser · 335014, 0, 0, -1388, 374, 570.58, 269.2 • spawn2 a\_discordling\_harasser · 335014, 0, 0, -1383, 407, 570.58, 269.2 • spawn2 a\_discordling\_harasser · 335014, 0, 0, -1415, 408, 570.58, 269.2 • spawn2 a\_discordling\_harasser · 335014, 0, 0, -1422, 383, 570.58, 269.2 |

## I02805

**Attendant of Light** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/%2523Attendant_of_Light.lua)

NPC candidates 335051

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(335063) | [L4 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/%2523Attendant_of_Light.lua#L4) highest, beacon, flares, levels, signal • spawn2 Guardian\_of\_the\_Beacon · 335063, 0, 0, -1403, 391.99, 570.58, 269.2 |

## I02807

**Attendant Spawner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/Attendant_Spawner.lua)

NPC candidates 335062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 a\_dragorn\_sycophant · 335023, 0, 0, -1534, 177.59, 533.82, 102.2 |
| event\_spawn · - | — | spawn2 a\_dragorn\_sycophant · 335023, 0, 0, -1527.29, 243.01, 533.62, 170 |
| event\_spawn · - | — | spawn2 a\_dragorn\_sycophant · 335023, 0, 0, -1482.08, 283, 533.07, 226.8 |
| event\_spawn · - | — | spawn2 a\_dragorn\_sycophant · 335023, 0, 0, -1420.82, 285.91, 533.89, 284.2 |
| event\_spawn · - | — | spawn2 a\_dragorn\_sycophant · 335023, 0, 0, -1373.5, 244.64, 534.46, 343.6 |
| event\_spawn · - | — | spawn2 a\_dragorn\_sycophant · 335023, 0, 0, -1371.02, 176.37, 533.16, 410.4 |
| event\_spawn · - | — | spawn2 a\_dragorn\_sycophant · 335023, 0, 0, -1417.62, 127.29, 533.18, 474.4 |
| event\_spawn · - | — | spawn2 a\_dragorn\_sycophant · 335023, 0, 0, -1486.03, 128.07, 533.11, 32 |
| event\_signal · 18 | atten\_spawn == 8 | depop\_with\_timer |

## I02806

**druid epic trap** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/%2523druid_epic_trap.lua)

NPC candidates 335066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 50, NPC.X + 50, NPC.Y - 50, NPC.Y + 50 |
| event\_enter · 7 | qglobals\["druid\_epic"\] == "5" and qglobals\["druid\_epic\_harb"\] == nil | set\_global "druid\_epic\_harb", "1", 2, "H2" • set\_timer "depop", 15\*60\*1000 • spawn2 #Azibelle Spavin · 335064, 0, 0, -1006.29, 391.65, -93.02, 217.2 • spawn2 #Glenfire\_Telzir · 335065, 0, 0, -993.86, 397.86, -92.92, 210.8 |
| event\_timer · 16 | e.timer=="depop" | stop\_timer "depop" • depop\_all 335064 • depop\_all 335065 |

## I02808

**Guardian of the Beacon** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/Guardian_of_the_Beacon.lua)

NPC candidates 335063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · - | — | [L2 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/Guardian_of_the_Beacon.lua#L2) Energy, explodes, guardian, crystal, fragile, trapped |
| event\_death · - | — | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/Guardian_of_the_Beacon.lua#L3) thunderous, explosion, shatters, beacon, rocks |

## I02811

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>4 | NPC:Class() == "Monk" and e.item.ID == 48138 → qglobals\["monk\_epic"\] \>= "7" and qglobals\["monk\_epic\_harbinger"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "monk\_epic\_harbinger", "1", 5, "F" |

## I02809

**Windrush** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/Windrush.lua)

NPC candidates 335022

**Inputs** · hail \| monk\_epic \| 7 / body \| monk\_epic \| 7

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "7" and e.message:findi("hail") | [L4 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/Windrush.lua#L4) \[I am of the body\] · Windrush's, Speak, Master, common, faint, share, voice, words · variable • [L4 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/Windrush.lua#L4) body • [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/Windrush.lua#L5) Leave, send · standing |
| event\_say · 6 | qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "7" and e.message:findi("body") | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/Windrush.lua#L7) creature, stirred, within, speak • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/Windrush.lua#L8) disturb, change, teach • AddToHateList player, 1 |
| event\_combat · 18 | e.joined | set\_timer "depop", 1800 \* 1000 • set\_next\_hp\_event 70 |
| event\_hp · 25 | e.hp\_event == 70 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/Windrush.lua#L26) Kaiaren's, power, hold, mind, seek · directions • set\_next\_hp\_event 40 • set\_timer "stun", 1 \* 1000 |
| event\_hp · 29 | e.hp\_event == 40 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/harbingers/Windrush.lua#L30) Fools, enlightened, fathom, power, mind • set\_timer "spectrum", 1 \* 1000 |
| event\_timer · 36 | e.timer=="depop" | depop\_with\_timer |
| event\_timer · 38 | e.timer=="spectrum" | stop\_timer "spectrum" • CastSpell 3908, NPC.Target.ID • set\_timer "spectrum", 15 \* 1000 |
| event\_timer · 42 | e.timer=="stun" | stop\_timer "stun" • CastSpell 1968, NPC.Target.ID • set\_timer "stun", 20 \* 1000 |

