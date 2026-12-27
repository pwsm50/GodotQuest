# Drunder, the Fortress of Zek · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i05088) · [a Fierce War Boar](#i05089) · [a Fledgling War Boar](#i05090) · [a Greater War Boar](#i05091) · [a Stampeding Boar](#i05092) · [a Stampeding Piglet](#i05076) · [an Enchanted War Boar](#i05093) · [an Enraged War Boar](#i05077) · [Animated Decorin Blade](#i05079) · [Anival the Blade](#i05071) · [Anival the Blade](#i05072) · [Anival the Blade](#i05073) · [Elemental Essence of Fire](#i05080) · [Eriak](#i05081) · [Gindan Blademaster](#i05074) · [Gindan Blademaster](#i05082) · [Gindan Darkblade](#i05083) · [Gindan Flayer](#i05084) · [Glykus Helmir](#i05085) · [Gnaap Guinders](#i05086) · [Hendin Shadow Master](#i05075) · [player](#i05094) · [script init](#i05095) · [stampede controller](#i05078) · [Tagrin Maldric](#i05087)

## I05088

**** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/_.lua)

Empty file. No dialogue inferred.

## I05089

**a Fierce War Boar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/a_Fierce_War_Boar.lua)

NPC candidates 214132

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "upgrade", 50 \* 1000 |
| event\_timer · 6 | e.timer=="upgrade" | spawn2 a\_Greater\_War\_Boar · 214133, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_death\_complete · 14 | Glykus.valid and Glykus:IsEngaged() | spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1386, -926, -296, 70 |

## I05090

**a Fledgling War Boar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/a_Fledgling_War_Boar.lua)

NPC candidates 214040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | spawn2 #an\_Enraged\_War\_Boar · 214131, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I05091

**a Greater War Boar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/a_Greater_War_Boar.lua)

NPC candidates 214133

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "upgrade", 50 \* 1000 |
| event\_timer · 6 | e.timer=="upgrade" | spawn2 an\_Enchanted\_War\_Boar · 214134, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_death\_complete · 14 | Glykus.valid and Glykus:IsEngaged() | spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1386, -926, -296, 70 |

## I05092

**a Stampeding Boar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/a_Stampeding_Boar.lua)

NPC candidates 214097

See the source for control flow or shared behavior.

## I05076

**a Stampeding Piglet** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/%2523a_Stampeding_Piglet.lua)

NPC candidates 214101

See the source for control flow or shared behavior.

## I05093

**an Enchanted War Boar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/an_Enchanted_War_Boar.lua)

NPC candidates 214134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 5 \* 60 \* 1000 |
| event\_spawn · - | — | set\_timer 'timetomove', 50 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |
| event\_timer · 19 | e.timer == 'timetomove' | move\_to glykus.X, glykus.Y, glykus.Z, glykus.Heading, true |
| event\_death\_complete · 28 | Glykus.valid and Glykus:IsEngaged() | spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1386, -926, -296, 70 |

## I05077

**an Enraged War Boar** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/%2523an_Enraged_War_Boar.lua)

NPC candidates 214122

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "upgrade", 50 \* 1000 |
| event\_timer · 6 | e.timer=="upgrade" | spawn2 a\_Fierce\_War\_Boar · 214132, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_death\_complete · 14 | Glykus.valid and Glykus:IsEngaged() | spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1386, -926, -296, 70 |

## I05079

**Animated Decorin Blade** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Animated_Decorin_Blade.lua)

NPC candidates 214119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | move\_to tagrin.X, tagrin.Y, tagrin.Z, tagrin.Heading, true |
| event\_spawn · - | — | set\_timer 'depop', 120 \* 1000 |
| event\_death\_complete · 9>11 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214054) → which == 1 | spawn2 Animated\_Decorin\_Blade · 214119, 0, 0, 1643, 1966, -328, 387 |
| event\_death\_complete · 9>13 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214054) → which == 2 | spawn2 Animated\_Decorin\_Blade · 214119, 0, 0, 1163, 1786, -328, 131 |
| event\_timer · 32 | e.timer == 'depop' | depop |

## I05071

**Anival the Blade** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/%2523%2523Anival_the_Blade.lua)

NPC candidates 214033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 150 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I05072

**Anival the Blade** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/%2523%2523Anival_the_Blade_.lua)

NPC candidates 214033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 150 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I05073

**Anival the Blade** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/%2523Anival_the_Blade.lua)

NPC candidates 214033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 51 |
| event\_hp · 7 | e.hp\_event == 51 | spawn2 ##Anival\_the\_Blade\_ · 214139, 0, 0, NPC.X+ 5, NPC.Y, NPC.Z, NPC.Heading • spawn2 ##Anival\_the\_Blade · 214138, 0, 0, NPC.X- 5, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I05080

**Elemental Essence of Fire** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Elemental_Essence_of_Fire.lua)

NPC candidates 214127

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 18\*60\*1000 |
| event\_combat · 17 | e.joined | set\_timer "feattack", 6\*1000 • set\_timer "flamewall", 30\*1000 • set\_timer "pyro", 12\*1050 |
| event\_timer · 25 | e.timer=="depop" | depop |
| event\_timer · 27 | e.timer=="flamewall" | CastSpell 1038, NPC.Target.ID |
| event\_timer · 29 | e.timer=="pyro" | CastSpell 2812, NPC.Target.ID |
| event\_timer · 31 | e.timer=="feattack" | CastSpell 893, NPC.Target.ID |

## I05081

**Eriak** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Eriak.lua)

Empty file. No dialogue inferred.

## I05074

**Gindan Blademaster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/%2523Gindan_Blademaster.lua)

NPC candidates 214031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 17 | e.timer == 'depop' | depop |

## I05082

**Gindan Blademaster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Gindan_Blademaster.lua)

NPC candidates 214031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 51 |
| event\_hp · 7 | e.hp\_event == 51 | spawn2 #Gindan\_Blademaster · 214137, 0, 0, NPC.X+ 5, NPC.Y, NPC.Z, NPC.Heading • spawn2 #Gindan\_Blademaster · 214137, 0, 0, NPC.X- 5, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I05083

**Gindan Darkblade** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Gindan_Darkblade.lua)

Empty file. No dialogue inferred.

## I05084

**Gindan Flayer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Gindan_Flayer.lua)

NPC candidates 214037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 11 | e.signal == 1 | set\_timer "depop", 10 \* 60 \* 1000 |
| event\_timer · 18 | e.timer == "depop" | depop\_all 214084 • depop\_all 214128 • stop\_timer "depop" |
| event\_spawn · - | — | set\_next\_hp\_event 51 |
| event\_hp · 31 | e.hp\_event == 51 | spawn2 #Gindan\_Flayer · 214128, 0, 0, NPC.X+ 10, NPC.Y, NPC.Z, NPC.Heading • spawn2 #Gindan\_Flayer · 214128, 0, 0, NPC.X- 10, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I05085

**Glykus Helmir** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Glykus_Helmir.lua)

NPC candidates 214053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Glykus_Helmir.lua#L3) Glykus, Helmir, Zek, Grow, battle, carved, enfuse, blows, power • set\_timer "powerup", 3 \* 1000 • set\_timer "checkadds", 1 \* 1000 |
| event\_combat · 6 | otherwise | stop\_timer "powerup" • stop\_timer "checkadds" |
| event\_timer · 13 | e.timer == "powerup" | signal a\_Fledgling\_War\_Boar · 214040, 1 |
| event\_timer · 15 | e.timer == "checkadds" | stop\_timer "checkadds" |
| event\_timer · 15>25 | e.timer == "checkadds" → num\_alive ==0 | spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1386, -926, -296, 70 • spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1420, -968, -280, 33 • spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1483, -925, -296, 0 • spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1466, -949, -296, 511 • spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1510, -921, -296, 458 |
| event\_timer · 15>32 | e.timer == "checkadds" → num\_alive ==1 | spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1386, -926, -296, 70 • spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1420, -968, -280, 33 • spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1483, -925, -296, 0 • spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1466, -949, -296, 511 |
| event\_timer · 15>38 | e.timer == "checkadds" → num\_alive ==2 | spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1386, -926, -296, 70 • spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1483, -925, -296, 0 • spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1466, -949, -296, 511 |
| event\_timer · 15>43 | e.timer == "checkadds" → num\_alive ==3 | spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1386, -926, -296, 70 • spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1466, -949, -296, 511 |
| event\_timer · 15>47 | e.timer == "checkadds" → num\_alive ==4 | spawn2 a\_Fledgling\_War\_Boar · 214040, 0, 0, 1386, -926, -296, 70 |
| event\_death\_complete · - | — | [L54 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Glykus_Helmir.lua#L54) Glykus, Helmir's, pretties, corpse, shouts |
| event\_death\_complete · - | — | depop\_all 214134 |
| event\_death\_complete · - | — | depop\_all 214133 |
| event\_death\_complete · - | — | depop\_all 214132 |
| event\_death\_complete · - | — | depop\_all 214131 |

## I05086

**Gnaap Guinders** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Gnaap_Guinders.lua)

NPC candidates 214044

**Inputs** · hail \| mage\_epic\_fire1 \| 1 / upgraded \| mage\_epic\_fire1 \| 1 / break Tagrin's steel \| mage\_epic\_fire1 \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") and qglobals\["mage\_epic\_fire1"\] == "1" | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Gnaap_Guinders.lua#L5) \[upgraded\] · Ugh, Tagrin, dreadfully, upgraded, extra, forge, since · variable • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Gnaap_Guinders.lua#L5) upgraded |
| event\_say · 6 | e.message:findi("upgraded") and qglobals\["mage\_epic\_fire1"\] == "1" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Gnaap_Guinders.lua#L7) \[break Tagrin's steel\] · Curious, Tagrin's, hocus-pocus, weapons, chains, unless, break · question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Gnaap_Guinders.lua#L7) Tagrin's, break, steel |
| event\_say · 8 | e.message:findi("break Tagrin's steel") and qglobals\["mage\_epic\_fire1"\] == "1" | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Gnaap_Guinders.lua#L9) Bor, Wharhammer, Tagrin, breaking, haven't, thought, working, friend · request, directions, question • SummonItem Note from Gnapp #15791 |
| event\_trade · 18 | qglobals\["mage\_epic\_fire1"\] == "1" and Corrosive Solution #16148 |  |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 26 | e.wp \>= 4 | spawn2 Elemental\_Essence\_of\_Fire · 214127, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I05075

**Hendin Shadow Master** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/%2523Hendin_Shadow_Master.lua)

NPC candidates 214055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 11 | e.signal == 1 | set\_timer "depop", 10 \* 60 \* 1000 |
| event\_timer · 18 | e.timer == "depop" | depop\_all 214086 |

## I05094

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>5>6 | NPC.Class == Class.MAGICIAN and e.item.ID == 16807 → qglobals\["mage\_epic\_fire1"\] ~= nil and qglobals\["mage\_epic\_fire1"\] == "1" → qglobals\["mage\_epic\_potchest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "mage\_epic\_potchest", "1", 5, "F" |

## I05095

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "rztw\_event" |
| file · - | — | load\_encounter "tallon\_event" |
| file · - | — | load\_encounter "vallon\_event" |

## I05078

**stampede controller** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/%2523stampede_controller.lua)

NPC candidates 214099

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/%2523stampede_controller.lua#L2) pounding, hooves, hear |
| event\_spawn · - | — | set\_timer "wave1", math.random(40, 120) \* 1000 |
| event\_timer · 7 | e.timer == "wave1" | stop\_timer "wave1" • spawn2 a\_Stampeding\_Boar · 214097, 196, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 196, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 196, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 196, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 196, 0, NPC.X-10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 196, 0, NPC.X-10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 196, 0, NPC.X+10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 196, 0, NPC.X+10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 196, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 196, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 #a\_Stampeding\_Piglet · 214101, 196, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "wave2", 2000 |
| event\_timer · 21 | e.timer == "wave2" | stop\_timer "wave2" • spawn2 a\_Stampeding\_Boar · 214097, 195, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 195, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 195, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 195, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 195, 0, NPC.X-10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 195, 0, NPC.X-10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 195, 0, NPC.X+10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 195, 0, NPC.X+10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 195, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 195, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "wave3", 2000 |
| event\_timer · 34 | e.timer == "wave3" | stop\_timer "wave3" • spawn2 a\_Stampeding\_Boar · 214097, 197, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 197, 0, NPC.X-10, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 197, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 197, 0, NPC.X+10, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 197, 0, NPC.X-10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 197, 0, NPC.X-10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 197, 0, NPC.X+10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 197, 0, NPC.X+10, NPC.Y-10, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 197, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_Stampeding\_Boar · 214097, 197, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I05087

**Tagrin Maldric** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Tagrin_Maldric.lua)

NPC candidates 214054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "OOBcheck", 6 \* 1000 • spawn2 Animated\_Decorin\_Blade · 214119, 0, 0, 1643, 1966, -328, 387 • spawn2 Animated\_Decorin\_Blade · 214119, 0, 0, 1163, 1786, -328, 131 • spawn2 Animated\_Decorin\_Blade · 214119, 0, 0, 1643, 1966, -328, 387 • spawn2 Animated\_Decorin\_Blade · 214119, 0, 0, 1163, 1786, -328, 131 • spawn2 Animated\_Decorin\_Blade · 214119, 0, 0, 1163, 1786, -328, 131 |
| event\_combat · 9 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 16 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 16>18 | e.timer=="OOBcheck" → NPC.Y \< 1697 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potactics/Tagrin_Maldric.lua#L19) warriors, return, fight, forge, draw · request • CastSpell 3230, NPC.ID |
| event\_timer · 16>23 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |

