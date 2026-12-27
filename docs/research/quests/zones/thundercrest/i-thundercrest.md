# thundercrest · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a strong sentinel](#i07141) · [Clayforged Protector](#i07132) · [Guardian of the Past](#i07133) · [Invis Storm Chaser](#i07127) · [Ironforged Protector](#i07134) · [Large event control](#i07135) · [Lore Warden](#i07128) · [Messenger Drake](#i07136) · [Muligiwa the Toxic](#i07137) · [Raging Thunderhead](#i07129) · [script init](#i07142) · [Sentinel of Antiquity](#i07138) · [Shadowspitter](#i07139) · [Storm Chaser](#i07140) · [Stormfront](#i07130) · [Thunderhead](#i07131)

## I07141

**a strong sentinel** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/a_strong_sentinel.lua)

NPC candidates 340093, 340113, 340066, 340069, 340100, 340106, 340064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 2>3>6 | player:IsTaskActive(5791) → math.random(100) \<= 30 → otherwise | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/a_strong_sentinel.lua#L7) impression, pattern, perfect, search, bags · directions |

## I07132

**Clayforged Protector** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/Clayforged_Protector.lua)

NPC candidates 340389

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | stop\_timer 'depop' • AddToHateList player, 1 • AddToHateList player, 1 • AddToHateList player, 1 |
| event\_combat · 7 | otherwise | set\_timer 'depop', 10 \* 1000 |
| event\_timer · 13 | e.timer == 'depop' | stop\_timer 'depop' • signal Large\_event\_control · 340390, 1 |
| event\_death\_complete · 20 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340389) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340388) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340387) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340386) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340390) | spawn2 a\_chest · 340032, 0, 0, -2844, 3143, 307, 385 • depop\_with\_timer 340390 |

## I07133

**Guardian of the Past** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/Guardian_of_the_Past.lua)

NPC candidates 340413

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340413) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340412) | signal #Lore\_Warden · 340395, 1 • signal Messenger\_Drake · 340391, 1 |
| event\_combat · 9 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 11 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 18 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 18>20 | e.timer=="OOBcheck" → NPC.X \< 1712 and NPC.Y \< 2433 | CastSpell 3230, NPC.ID |
| event\_timer · 18>24 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I07127

**Invis Storm Chaser** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Invis_Storm_Chaser.lua)

NPC candidates 340396

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'spawn', 6 \* 1000 |
| event\_timer · 6 | e.timer == 'spawn' | stop\_timer 'spawn' • spawn2 Storm\_Chaser · 340382, 0, 0, 221, 1293, -19, 8 • spawn2 Storm\_Chaser · 340383, 0, 0, 770, -1172, 18.5, 227 • spawn2 Storm\_Chaser · 340384, 0, 0, 1014, 80, 38.875, 93 |

## I07134

**Ironforged Protector** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/Ironforged_Protector.lua)

NPC candidates 340388

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | stop\_timer 'depop' • AddToHateList player, 1 • AddToHateList player, 1 • AddToHateList player, 1 |
| event\_combat · 7 | otherwise | set\_timer 'depop', 10 \* 1000 |
| event\_timer · 13 | e.timer == 'depop' | stop\_timer 'depop' • signal Large\_event\_control · 340390, 1 |
| event\_death\_complete · 20 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340389) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340388) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340387) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340386) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340390) | spawn2 a\_chest · 340032, 0, 0, -2844, 3143, 307, 385 • depop\_with\_timer 340390 |

## I07135

**Large event control** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/Large_event_control.lua)

NPC candidates 340390

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'spawn', 6 \* 1000 |
| event\_timer · 6 | e.timer == 'spawn' | stop\_timer 'spawn' • spawn2 Clayforged\_Protector · 340389, 0, 0, -2969, 3380, 275, 199 • spawn2 Ironforged\_Protector · 340388, 0, 0, -2970, 3002, 272, 61 • spawn2 Shadowspitter · 340387, 0, 0, -2715, 3002, 275, 457 • spawn2 Muligiwa\_the\_Toxic · 340386, 0, 0, -2715, 3380, 272, 325 |
| event\_timer · 12 | e.timer == 'repop' | stop\_timer 'repop' • unique\_spawn Clayforged\_Protector · 340389, 0, 0, -2969, 3380, 275, 199 • unique\_spawn Ironforged\_Protector · 340388, 0, 0, -2970, 3002, 272, 61 • unique\_spawn Shadowspitter · 340387, 0, 0, -2715, 3002, 275, 457 • unique\_spawn Muligiwa\_the\_Toxic · 340386, 0, 0, -2715, 3380, 272, 325 |
| event\_signal · 22 | e.signal==1 | depop\_all 340389 • depop\_all 340388 • depop\_all 340387 • depop\_all 340386 • set\_timer 'repop', 10 \* 1000 |

## I07128

**Lore Warden** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Lore_Warden.lua)

NPC candidates 340395

**Inputs** · hail / how am i disturbing you \| i will not leave

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'spawndrakes', 6 \* 1000 |
| event\_spawn · - | — | set\_timer 'depopevent', 7200 \* 1000 |
| event\_spawn · - | — | set\_timer 'flavor', 240 \* 1000 |
| event\_timer · 8 | e.timer == 'spawndrakes' | stop\_timer 'spawndrakes' • spawn2 Messenger\_Drake · 340391, 0, 0, 1848, 2365, -51.625, 442 • spawn2 Messenger\_Drake · 340391, 0, 0, 1830, 2380, -51.625, 442 • spawn2 Messenger\_Drake · 340391, 0, 0, 1870, 2390, -51.625, 442 • spawn2 Messenger\_Drake · 340391, 0, 0, 1843, 2397, -51.625, 442 |
| event\_timer · 14 | e.timer == 'depopevent' | stop\_timer 'depopevent' • depop\_all 340391 • depop\_with\_timer |
| event\_timer · 18>19 | e.timer == 'flavor' → math.random(100)\<=12 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Lore_Warden.lua#L20) Unbelievable, incompetent, mistress, mutters, better, expect · request |
| event\_timer · 18>21 | e.timer == 'flavor' → math.random(100)\>12 and math.random(100)\<=24 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Lore_Warden.lua#L22) glares, room |
| event\_timer · 18>23 | e.timer == 'flavor' → math.random(100)\>24 and math.random(100)\<=36 | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Lore_Warden.lua#L24) Incompetent, says |
| event\_timer · 18>25 | e.timer == 'flavor' → math.random(100)\>36 and math.random(100)\<=48 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Lore_Warden.lua#L26) says, told |
| event\_timer · 18>27 | e.timer == 'flavor' → math.random(100)\>48 and math.random(100)\<=60 | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Lore_Warden.lua#L28) frustration, bites |
| event\_timer · 18>29 | e.timer == 'flavor' → math.random(100)\>60 and math.random(100)\<=72 | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Lore_Warden.lua#L30) growls |
| event\_timer · 18>31 | e.timer == 'flavor' → math.random(100)\>72 and math.random(100)\<=84 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Lore_Warden.lua#L32) angrily, flaps, wings |
| event\_timer · 18>33 | e.timer == 'flavor' → math.random(100)\>84 and math.random(100)\<=100 | [L34 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Lore_Warden.lua#L34) Worthless, spits |
| event\_timer · 36 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 36>38 | e.timer=="OOBcheck" → NPC.X \< 1712 and NPC.Y \< 2433 | CastSpell 3230, NPC.ID |
| event\_timer · 36>42 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_say · 49 | e.message:findi("hail") | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Lore_Warden.lua#L50) Leave, Hall, tolerated, disturb, didn't, return, voice · request, standing |
| event\_say · 51 | e.message:findi("how am i disturbing you") or e.message:find("i will not leave") and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340412) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340413) | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Lore_Warden.lua#L52) Unbelievable, Even, Destroy, instructions, incompetent, intruders, whistle, appear · hunt • spawn2 Guardian\_of\_the\_Past · 340413, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 Guardian\_of\_the\_Past · 340413, 0, 0, NPC.X+5, NPC.Y+5, NPC.Z, NPC.Heading • spawn2 Sentinel\_of\_Antiquity · 340412, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_signal · 60 | e.signal==1 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Lore_Warden.lua#L63) Its, successful, tremendous, building, creature, servants · directions |
| event\_combat · 69 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 71 | otherwise | stop\_timer "OOBcheck" |

## I07136

**Messenger Drake** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/Messenger_Drake.lua)

NPC candidates 340394, 340391, 340393, 340392

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 9 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 11 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 18 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 18>20 | e.timer=="OOBcheck" → NPC.X \< 1712 and NPC.Y \< 2433 | CastSpell 3230, NPC.ID |
| event\_timer · 18>24 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I07137

**Muligiwa the Toxic** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/Muligiwa_the_Toxic.lua)

NPC candidates 340386

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | stop\_timer 'depop' • AddToHateList player, 1 • AddToHateList player, 1 • AddToHateList player, 1 |
| event\_combat · 7 | otherwise | set\_timer 'depop', 10 \* 1000 |
| event\_timer · 13 | e.timer == 'depop' | stop\_timer 'depop' • signal Large\_event\_control · 340390, 1 |
| event\_death\_complete · 20 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340389) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340388) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340387) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340386) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340390) | spawn2 a\_chest · 340032, 0, 0, -2844, 3143, 307, 385 • depop\_with\_timer 340390 |

## I07129

**Raging Thunderhead** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Raging_Thunderhead.lua)

NPC candidates 340398

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer 'Hardblur', 18 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer 'Hardblur' |
| event\_timer · 12 | e.timer == 'Depop' | depop |
| event\_spawn · - | — | set\_timer 'Depop', 3600 \* 1000 |
| event\_spawn · - | — | [L26 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Raging_Thunderhead.lua#L26) building, strength, devours, lesser, storms · directions |

## I07142

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · 2 | version == instance\_version.thundercrest\_isles\_secret\_of\_the\_storm | load\_encounter "history\_of\_the\_isle" |
| file · 4 | version == instance\_version.thundercrest\_isles\_gilded\_scroll | load\_encounter "the\_gilded\_scroll" |
| file · 6 | version == instance\_version.thundercrest\_isles\_holy\_hour | load\_encounter "holy\_hour" |
| file · 8 | version == instance\_version.thundercrest\_isles\_lair\_unguarded | load\_encounter "lair\_unguarded" |
| file · 10 | version == instance\_version.thundercrest\_isles\_simple\_task | load\_encounter "simple\_task" |
| file · 12 | version == instance\_version.thundercrest\_isles\_the\_creator | load\_encounter "the\_creator" |
| file · 14 | version == instance\_version.thundercrest\_isles\_scions\_of\_thundercrest | load\_encounter "scions\_of\_thundercrest" |
| file · 16 | version == instance\_version.thundercrest\_isles\_splitting\_the\_storm | load\_encounter "splitting\_the\_storm" |
| file · 18 | version == instance\_version.thundercrest\_isles\_throes\_of\_contagion | load\_encounter "throes\_of\_contagion" |
| file · 20 | version == instance\_version.thundercrest\_isles\_behind\_closed\_doors | load\_encounter "behind\_closed\_doors" |
| file · 22 | version == instance\_version.thundercrest\_isles\_house\_of\_the\_autumn\_rose | load\_encounter "house\_of\_the\_autumn\_rose" |
| file · 24 | version == instance\_version.thundercrest\_isles\_plunder\_the\_hoard | load\_encounter "plunder\_the\_hoard" |
| file · 26 | version == instance\_version.thundercrest\_isles\_stormreach\_challenge | load\_encounter "goblin\_dojo" |
| file · 28 | version == instance\_version.thundercrest\_isles\_an\_end\_to\_the\_storms | load\_encounter "an\_end\_to\_the\_storms" |

## I07138

**Sentinel of Antiquity** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/Sentinel_of_Antiquity.lua)

NPC candidates 340412

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340413) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340412) | signal #Lore\_Warden · 340395, 1 • signal Messenger\_Drake · 340391, 1 |
| event\_combat · 9 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 11 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 18 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 18>20 | e.timer=="OOBcheck" → NPC.X \< 1712 and NPC.Y \< 2433 | CastSpell 3230, NPC.ID |
| event\_timer · 18>24 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I07139

**Shadowspitter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/Shadowspitter.lua)

NPC candidates 340387

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | stop\_timer 'depop' • AddToHateList player, 1 • AddToHateList player, 1 • AddToHateList player, 1 |
| event\_combat · 7 | otherwise | set\_timer 'depop', 10 \* 1000 |
| event\_timer · 13 | e.timer == 'depop' | stop\_timer 'depop' • signal Large\_event\_control · 340390, 1 |
| event\_death\_complete · 20 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340389) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340388) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340387) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340386) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340390) | spawn2 a\_chest · 340032, 0, 0, -2844, 3143, 307, 385 • depop\_with\_timer 340390 |

## I07140

**Storm Chaser** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/Storm_Chaser.lua)

NPC candidates 340384, 340383, 340382

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340382) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340383) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340384) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340396) | [L8 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/Storm_Chaser.lua#L8) brewing, smells, ozone, storm • spawn2 #Thunderhead · 340397, 11, 0, 221, 1293, -19, 0 • spawn2 #Thunderhead · 340397, 10, 0, 1014, 80, 39, 0 • spawn2 #Thunderhead · 340397, 9, 0, 770, -1172, 18.6, 0 • spawn2 #Raging\_Thunderhead · 340398, 0, 0, 1033, 667, -2.5, 380 • depop\_with\_timer 340396 |

## I07130

**Stormfront** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Stormfront.lua)

NPC candidates 340399

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340397) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(340399) | signal #Raging\_Thunderhead · 340398, 1 |

## I07131

**Thunderhead** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Thunderhead.lua)

NPC candidates 340397

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #Stormfront · 340399, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 #Stormfront · 340399, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | spawn2 #Stormfront · 340399, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | [L5 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thundercrest/%2523Thunderhead.lua#L5) Raging, Thunderhead, incorporates, strength, another, lesser, grows |

