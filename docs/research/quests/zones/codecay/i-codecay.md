# The Crypt of Decay · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[218068](#i00911) · [a fly swarm](#i00922) · [A maddening howl](#i00912) · [A musty smell](#i00913) · [A sense of fear](#i00914) · [a swarming fly](#i00923) · [An overwhelming](#i00915) · [Barban Cryptwalker](#i00916) · [Chanting echoes](#i00917) · [COD Trigger](#i00906) · [Evil emanates](#i00918) · [mage trap](#i00908) · [Overlord Banord Paffa](#i00907) · [player](#i00924) · [script init](#i00925) · [Summoner of Bertoxxulous](#i00909) · [Summoner of Bertoxxulous](#i00910) · [Tarkil Adan](#i00919) · [The remains](#i00920) · [You hear](#i00921)

## I00911

**218068** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/218068.lua)

Empty file. No dialogue inferred.

## I00922

**a fly swarm** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/a_fly_swarm.lua)

NPC candidates 200078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/a_fly_swarm.lua#L3) bloody, erupts, flesh, pile • spawn2 a\_swarming\_fly · 200079, 0, 0, NPC.X, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 a\_swarming\_fly · 200079, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_swarming\_fly · 200079, 0, 0, NPC.X, NPC.Y-5, NPC.Z+5, NPC.Heading • spawn2 a\_swarming\_fly · 200079, 0, 0, NPC.X+5, NPC.Y, NPC.Z+5, NPC.Heading • depop\_with\_timer |

## I00912

**A maddening howl** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/A_maddening_howl.lua)

NPC candidates 200081

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/A_maddening_howl.lua#L3) surrounding, passages, echoes, down • depop\_with\_timer |

## I00913

**A musty smell** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/A_musty_smell.lua)

NPC candidates 200082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/A_musty_smell.lua#L3) surrounds, darkened, depths, crypt, enter • depop\_with\_timer |

## I00914

**A sense of fear** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/A_sense_of_fear.lua)

NPC candidates 200083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/A_sense_of_fear.lua#L3) deeper, travel, comes, crypt · directions • depop\_with\_timer |

## I00923

**a swarming fly** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/a_swarming_fly.lua)

NPC candidates 200079

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 900 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 900 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I00915

**An overwhelming** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/An_overwhelming.lua)

NPC candidates 200080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/An_overwhelming.lua#L3) assaults, closer, senses, stench, doom • depop\_with\_timer |

## I00916

**Barban Cryptwalker** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/Barban_Cryptwalker.lua)

Empty file. No dialogue inferred.

## I00917

**Chanting echoes** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/Chanting_echoes.lua)

NPC candidates 200085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/Chanting_echoes.lua#L3) carried, beyond, ritual, dark, room • depop\_with\_timer |

## I00906

**COD Trigger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/%2523COD_Trigger.lua)

Empty file. No dialogue inferred.

## I00918

**Evil emanates** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/Evil_emanates.lua)

NPC candidates 200084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/Evil_emanates.lua#L3) chapel, ahead • depop\_with\_timer |

## I00908

**mage trap** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/%2523mage_trap.lua)

NPC candidates 200061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 100, NPC.X + 100, NPC.Y - 100, NPC.Y + 100 |
| event\_enter · 6>8>9 | player:Class() == "Magician" → qglobals\["mage\_epic"\] == "10" and qglobals\["mage\_epic\_cod"\] == nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(200060) → NPC.Y==310 | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/%2523mage_trap.lua#L10) emanates, breeze, purple, staff, soft • set\_global "mage\_epic\_cod", "1", 3, "H2" • set\_timer "mage\_epic\_depop", 30\*60\*1000 • spawn2 #Spirit\_Elemental · 200060, 0, 0, 483, 256, -80, 427 |
| event\_enter · 6>8>14 | player:Class() == "Magician" → qglobals\["mage\_epic"\] == "10" and qglobals\["mage\_epic\_cod"\] == nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(200060) → otherwise | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/%2523mage_trap.lua#L15) purple, glows, staff |
| event\_timer · 22 | e.timer=="mage\_epic\_depop" | stop\_timer "mage\_epic\_depop" • depop\_all 200060 |

## I00907

**Overlord Banord Paffa** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/%2523Overlord_Banord_Paffa.lua)

Empty file. No dialogue inferred.

## I00924

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 5 | qglobals\["mage\_epic"\] == "10" and qglobals\["mage\_epic\_cod"\] == nil | [L6 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/player.lua#L6) begins, staff, glow |
| event\_click\_door · 13>14 | e.door.DoorID == 7 → qglobals\["pop\_cod\_preflag"\] == "1" or NPC.GM | MovePC 200, 0, -16, -289, 256 |
| event\_click\_door · 13>16 | e.door.DoorID == 7 → otherwise | [L18 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/player.lua#L18) done, work |

## I00925

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'Bert' |
| file · - | — | load\_encounter 'Carp' |

## I00909

**Summoner of Bertoxxulous** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/200024.lua)

NPC candidates 200024

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn\_condition "codecay", 0, 1, 0 |

## I00910

**Summoner of Bertoxxulous** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/200056.lua)

NPC candidates 200056

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | set\_timer "Fail", 7200000 |
| event\_signal · - | — | set\_timer "Start", 45000 |
| event\_timer · 7 | e.timer == "Start" | [L9 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/200056.lua#L9) Suddenly, throughout, thunderous, footsteps, shuffling, carrying · conflict • stop\_timer 'Start' • spawn\_condition "codecay", 0, 1, 1 |
| event\_timer · 12 | e.timer == "Fail" | stop\_timer "Fail" • depop\_all 200043 • depop\_all 200042 • depop\_all 200062 • depop\_all 200063 • depop\_all 200064 • depop\_all 200065 • depop\_all 200046 • depop\_all 200045 • depop\_all 200044 • depop\_all 200047 • depop\_all 200049 • depop\_all 200048 • depop\_all 200050 • depop\_all 200051 • depop\_all 200054 • depop\_all 200053 • depop\_all 200052 • depop\_all 200022 • depop\_all 200055 • depop\_all 200056 • depop\_all 200024 • spawn\_condition "codecay", 0, 1, 0 |

## I00919

**Tarkil Adan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/Tarkil_Adan.lua)

Empty file. No dialogue inferred.

## I00920

**The remains** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/The_remains.lua)

NPC candidates 200086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/The_remains.lua#L3) sacrifice, littered, across, altar, fresh • depop\_with\_timer |

## I00921

**You hear** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/You_hear.lua)

NPC candidates 200087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/codecay/You_hear.lua#L3) chittering, maddened, rapid, near, rats • depop\_with\_timer |

