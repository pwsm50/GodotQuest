# Grieg's End · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A chill](#i02510) · [a dark practicioner](#i02506) · [a shadow master](#i02504) · [a shadow master](#i02505) · [a shadowy figure](#i02509) · [a soldier of madness](#i02507) · [Horrifying](#i02511) · [player](#i02526) · [Screaming](#i02512) · [Screeching](#i02513) · [Scribblings](#i02514) · [servant of the magistrate](#i02508) · [The air](#i02515) · [Trapman](#i02516) · [Trapman two](#i02517) · [You break](#i02518) · [You feel](#i02519) · [You look](#i02520) · [You nearly](#i02521) · [You walk](#i02522) · [Your feet](#i02523) · [Your mind](#i02524) · [Your progress](#i02525)

## I02510

**A chill** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/A_chill.lua)

NPC candidates 163179

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/A_chill.lua#L3) spine, runs • depop\_with\_timer |

## I02506

**a dark practicioner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/163047.lua)

NPC candidates 163047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I02504

**a shadow master** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/163045.lua)

NPC candidates 163045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(163046) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(163045) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(163097) | unique\_spawn #Grieg\_Veneficus · 163075, 0, 0, 2340, 503, 161, 256 • depop\_with\_timer 163097 |

## I02505

**a shadow master** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/163046.lua)

NPC candidates 163046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(163046) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(163045) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(163097) | unique\_spawn #Grieg\_Veneficus · 163075, 0, 0, 2340, 503, 161, 256 • depop\_with\_timer 163097 |

## I02509

**a shadowy figure** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/163190.lua)

NPC candidates 163190

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I02507

**a soldier of madness** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/163185.lua)

NPC candidates 163185

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I02511

**Horrifying** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Horrifying.lua)

NPC candidates 163181

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Horrifying.lua#L3) visions, random, enter, mind • depop\_with\_timer |

## I02526

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>4>5 | NPC:Class() == "Berserker" and e.item.ID == 17137 and e.corpse.NPCTypeID == 163052 → qglobals\["berserk\_epic"\] == "9" → qglobals\["ber\_epic\_ge"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "ber\_epic\_ge", "1", 5, "F" |

## I02512

**Screaming** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Screaming.lua)

NPC candidates 163174

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Screaming.lua#L3) distance, shoulder, check, heard • depop\_with\_timer |

## I02513

**Screeching** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Screeching.lua)

NPC candidates 163187

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Screeching.lua#L3) distance, blade, heard, seems • depop\_with\_timer |

## I02514

**Scribblings** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Scribblings.lua)

NPC candidates 163180

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Scribblings.lua#L3) pictures, random, cover, walls • depop\_with\_timer |

## I02508

**servant of the magistrate** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/163189.lua)

NPC candidates 163189

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I02515

**The air** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/The_air.lua)

NPC candidates 163176

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/The_air.lua#L3) difficult, breathe, grows, thin · directions • depop\_with\_timer |

## I02516

**Trapman** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Trapman.lua)

NPC candidates 163084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 eq.ChooseRandom(163047,163185), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I02517

**Trapman two** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Trapman_two.lua)

NPC candidates 163188

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 eq.ChooseRandom(163190,163189), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I02518

**You break** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/You_break.lua)

NPC candidates 163184

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/You_break.lua#L3) anything, glance, unable, focus, sweat • depop\_with\_timer |

## I02519

**You feel** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/You_feel.lua)

NPC candidates 163175

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/You_feel.lua#L3) towards, unclear, force, push, wall • depop\_with\_timer |

## I02520

**You look** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/You_look.lua)

NPC candidates 163178

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/You_look.lua#L3) wonder, chose, enter, place • depop\_with\_timer |

## I02521

**You nearly** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/You_nearly.lua)

NPC candidates 163182

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/You_nearly.lua#L3) accidentally, balance, bones, lose, pile • depop\_with\_timer |

## I02522

**You walk** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/You_walk.lua)

NPC candidates 163173

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/You_walk.lua#L3) scattered, thousands, across, bones, seems • depop\_with\_timer |

## I02523

**Your feet** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Your_feet.lua)

NPC candidates 163183

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Your_feet.lua#L3) difficult, heavy, grow, walk · directions • depop\_with\_timer |

## I02524

**Your mind** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Your_mind.lua)

NPC candidates 163177

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Your_mind.lua#L3) nightmare, wanderers, deeper, travel, seems · directions • depop\_with\_timer |

## I02525

**Your progress** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Your_progress.lua)

NPC candidates 163186

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/griegsend/Your_progress.lua#L3) ground, halted, litter, blood, pools · conflict • depop\_with\_timer |

