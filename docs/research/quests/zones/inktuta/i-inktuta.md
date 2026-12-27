# inktuta · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a brainless cursebearer](#i03181) · [a clay monolith](#i03197) · [a clay monolith](#i03198) · [a clay monolith](#i03199) · [a clay monolith](#i03200) · [a confused exile](#i03182) · [a cursebearer](#i03201) · [a deadened cursebearer](#i03183) · [a loose tile](#i03202) · [a loose tile2](#i03203) · [a loose tile3](#i03204) · [a loose tile4](#i03205) · [a mindless cursebearer](#i03184) · [a mutated stonemite](#i03206) · [a numbed cursebearer](#i03185) · [a pile of bones](#i03192) · [a rambling exile](#i03186) · [a stoic guardian](#i03207) · [a strange noise](#i03193) · [a strange noise](#i03194) · [a tameable stonemite](#i03208) · [a vacuous cursebearer](#i03187) · [An Ancient Sentinel](#i03168) · [an ancient stonemite](#i03209) · [an incoherent exile](#i03188) · [an irrational exile](#i03189) · [an onyx protector](#i03210) · [an unfeeling cursebearer](#i03190) · [curse trigger](#i03191) · [Cursecaller Fhqwhgads](#i03169) · [Cursecaller Kiamquz](#i03170) · [Cursecaller Qibaiz](#i03171) · [Cursecaller Requarak](#i03172) · [Cursecaller Towzaqu](#i03173) · [Cursecaller Xavonique](#i03174) · [Jomica the Unforgiven](#i03175) · [Jomica the Unforgiven](#i03176) · [Jomica the Unforgiven](#i03195) · [Mimezpo the Oracle](#i03177) · [Noqufiel](#i03178) · [player](#i03211) · [script init](#i03212) · [Servant of Kelekdrix](#i03196) · [Usher of Kelekdrix](#i03179) · [Watcher of Kelekdrix](#i03180) · [zone status](#i03213)

## I03181

**a brainless cursebearer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_brainless_cursebearer.lua)

NPC candidates 296059

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check\_target", 2 \* 1000 |
| event\_spawn · - | — | set\_timer "switch\_target", 10 |
| event\_timer · 13>14 | e.timer == "check\_target" → not current\_target.valid | set\_timer "switch\_target", 10 |
| event\_timer · 17 | e.timer == "switch\_target" | stop\_timer e.timer |
| event\_timer · 17>23 | e.timer == "switch\_target" → current\_target ~= nil | [L24 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_brainless_cursebearer.lua#L24) thoughts, attempt, coming, cursed, easily · variable • AddToHateList current\_target, 100000 • set\_timer "switch\_target", 60 \* 1000 • set\_timer "update\_run\_speed", 10 \* 1000 |
| event\_timer · 17>29 | e.timer == "switch\_target" → otherwise | set\_timer "switch\_target", 10 |
| event\_slay · - | — | [L39 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_brainless_cursebearer.lua#L39) Die · conflict |
| event\_slay · - | — | depop |

## I03197

**a clay monolith** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_clay_monolith.lua)

NPC candidates 296069

See the source for control flow or shared behavior.

## I03198

**a clay monolith** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_clay_monolith_.lua)

NPC candidates 296069

See the source for control flow or shared behavior.

## I03199

**a clay monolith** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_clay_monolith__.lua)

NPC candidates 296069

See the source for control flow or shared behavior.

## I03200

**a clay monolith** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_clay_monolith___.lua)

NPC candidates 296069

See the source for control flow or shared behavior.

## I03182

**a confused exile** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_confused_exile.lua)

NPC candidates 296033

**Inputs** · hail / awaken me from this nightmare

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · - | — | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_confused_exile.lua#L10) struggling, convinced, imaginary, grapples, humanoid |
| event\_enter · - | — | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_confused_exile.lua#L11) Raargh, Kelekdrix, You'll, worship, room |
| event\_say · 15>16 | say\_ready == 1 → e.message:findi("hail") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_confused_exile.lua#L17) \[awaken me from this nightmare\] · Isolated, Stay, aaaauuuggh, nightmare, complete, exhibits, horrible · standing |
| event\_say · 15>18 | say\_ready == 1 → e.message:findi("awaken me from this nightmare") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_confused_exile.lua#L19) clearly, returns, strange, blinks, sanity · question • set\_timer "set\_ready", 30 \* 1000 • signal zone\_status · 296070, 296033 |
| event\_say · 15>24 | say\_ready == 1 → otherwise | set\_timer "set\_ready", 30 \* 1000 • exile\_fail exile\_fail e |
| event\_timer · 33 | e.timer == "set\_ready" | stop\_timer "set\_ready" |
| event\_signal · 40 | e.signal == 1 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_confused_exile.lua#L41) Something, Death, Leave, preferable, yourselves, restoring, unsealed, clarity · gratitude, standing, conflict |
| event\_signal · 42 | e.signal == 2 | exile\_fail exile\_fail e |
| exile\_fail · 50 | get\_client.valid | CastSpell 2151, get\_client.ID |

## I03201

**a cursebearer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_cursebearer.lua)

NPC candidates 296079

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · - | — | [L2 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_cursebearer.lua#L2) Jomica, unfortunate, approaches, meets, fate |
| event\_waypoint\_arrive · - | — | signal #Jomica\_the\_Unforgiven\_ · 296037, 2 |
| event\_waypoint\_arrive · - | — | depop |
| event\_death\_complete · - | — | signal #Jomica\_the\_Unforgiven\_ · 296037, 1 |
| event\_spawn · - | — | MoveTo -489, -912, -129.12, 386, true |

## I03183

**a deadened cursebearer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_deadened_cursebearer.lua)

NPC candidates 296060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check\_target", 2 \* 1000 |
| event\_spawn · - | — | set\_timer "switch\_target", 10 |
| event\_timer · 13>14 | e.timer == "check\_target" → not current\_target.valid | set\_timer "switch\_target", 10 |
| event\_timer · 17 | e.timer == "switch\_target" | stop\_timer e.timer |
| event\_timer · 17>23 | e.timer == "switch\_target" → current\_target ~= nil | [L24 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_deadened_cursebearer.lua#L24) thoughts, attempt, coming, cursed, easily · variable • AddToHateList current\_target, 100000 • set\_timer "switch\_target", 60 \* 1000 • set\_timer "update\_run\_speed", 10 \* 1000 |
| event\_timer · 17>29 | e.timer == "switch\_target" → otherwise | set\_timer "switch\_target", 10 |
| event\_slay · - | — | [L39 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_deadened_cursebearer.lua#L39) Die · conflict |
| event\_slay · - | — | depop |

## I03202

**a loose tile** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_loose_tile.lua)

NPC candidates 296020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 30, xloc + 30, yloc - 30, yloc + 30 |
| event\_enter · - | — | [L8 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_loose_tile.lua#L8) Amidst, grinding, stirring, ancient, beneath, complex · conflict |
| event\_enter · - | — | signal a\_clay\_monolith · 296002, 1 |
| event\_enter · - | — | set\_data "inktuta\_status-"..eq.get\_zone\_instance\_id(), "5", tostring(eq.seconds("6h")) |
| event\_enter · - | — | depop |

## I03203

**a loose tile2** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_loose_tile2.lua)

NPC candidates 296045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 30, xloc + 30, yloc - 30, yloc + 30 |
| event\_enter · - | — | [L8 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_loose_tile2.lua#L8) Amidst, grinding, stirring, ancient, beneath, complex · conflict |
| event\_enter · - | — | signal a\_clay\_monolith\_ · 296049, 1 |
| event\_enter · - | — | set\_data "inktuta\_status-"..eq.get\_zone\_instance\_id(), "6", tostring(eq.seconds("6h")) |
| event\_enter · - | — | depop |

## I03204

**a loose tile3** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_loose_tile3.lua)

NPC candidates 296046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 30, xloc + 30, yloc - 30, yloc + 30 |
| event\_enter · - | — | [L8 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_loose_tile3.lua#L8) Amidst, grinding, stirring, ancient, beneath, complex · conflict |
| event\_enter · - | — | signal a\_clay\_monolith\_\_ · 296050, 1 |
| event\_enter · - | — | spawn2 a\_cursebearer · 296079, 0, 0, -243.20, -911.59, -129.12, 384 |
| event\_enter · - | — | set\_data "inktuta\_status-"..eq.get\_zone\_instance\_id(), "7", tostring(eq.seconds("6h")) |
| event\_enter · - | — | depop |

## I03205

**a loose tile4** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_loose_tile4.lua)

NPC candidates 296047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 30, xloc + 30, yloc - 30, yloc + 30 |
| event\_enter · - | — | [L8 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_loose_tile4.lua#L8) Amidst, grinding, stirring, ancient, beneath, complex · conflict |
| event\_enter · - | — | signal a\_clay\_monolith\_\_\_ · 296051, 1 |
| event\_enter · - | — | signal zone\_status · 296070, 296070 |
| event\_enter · - | — | set\_data "inktuta\_status-"..eq.get\_zone\_instance\_id(), "8", tostring(eq.seconds("6h")) |
| event\_enter · - | — | depop |

## I03184

**a mindless cursebearer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_mindless_cursebearer.lua)

NPC candidates 296061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check\_target", 2 \* 1000 |
| event\_spawn · - | — | set\_timer "switch\_target", 10 |
| event\_timer · 13>14 | e.timer == "check\_target" → not current\_target.valid | set\_timer "switch\_target", 10 |
| event\_timer · 17 | e.timer == "switch\_target" | stop\_timer e.timer |
| event\_timer · 17>23 | e.timer == "switch\_target" → current\_target ~= nil | [L24 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_mindless_cursebearer.lua#L24) thoughts, attempt, coming, cursed, easily · variable • AddToHateList current\_target, 100000 • set\_timer "switch\_target", 60 \* 1000 • set\_timer "update\_run\_speed", 10 \* 1000 |
| event\_timer · 17>29 | e.timer == "switch\_target" → otherwise | set\_timer "switch\_target", 10 |
| event\_slay · - | — | [L39 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_mindless_cursebearer.lua#L39) Die · conflict |
| event\_slay · - | — | depop |

## I03206

**a mutated stonemite** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_mutated_stonemite.lua)

NPC candidates 296038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600 \* 1000 |
| event\_timer · 8 | e.timer == "depop" | stop\_timer "depop" • depop |

## I03185

**a numbed cursebearer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_numbed_cursebearer.lua)

NPC candidates 296062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check\_target", 2 \* 1000 |
| event\_spawn · - | — | set\_timer "switch\_target", 10 |
| event\_timer · 13>14 | e.timer == "check\_target" → not current\_target.valid | set\_timer "switch\_target", 10 |
| event\_timer · 17 | e.timer == "switch\_target" | stop\_timer e.timer |
| event\_timer · 17>23 | e.timer == "switch\_target" → current\_target ~= nil | [L24 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_numbed_cursebearer.lua#L24) thoughts, attempt, coming, cursed, easily · variable • AddToHateList current\_target, 100000 • set\_timer "switch\_target", 60 \* 1000 • set\_timer "update\_run\_speed", 10 \* 1000 |
| event\_timer · 17>29 | e.timer == "switch\_target" → otherwise | set\_timer "switch\_target", 10 |
| event\_slay · - | — | [L39 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_numbed_cursebearer.lua#L39) Die · conflict |
| event\_slay · - | — | depop |

## I03192

**a pile of bones** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/296029.lua)

NPC candidates 296029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 35 | inktuta\_bonus\_loot == 21 | AddItem ? #68943 · 1 |
| event\_spawn · 37 | inktuta\_bonus\_loot == 22 | AddItem ? #68941 · 1 |
| event\_spawn · 39 | inktuta\_bonus\_loot == 25 | AddItem ? #68953 · 1 |
| event\_spawn · 41 | inktuta\_bonus\_loot == 26 | AddItem ? #68950 · 1 |
| event\_spawn · 43 | inktuta\_bonus\_loot == 37 | AddItem ? #68952 · 1 |
| event\_spawn · 45 | inktuta\_bonus\_loot == 38 | AddItem ? #68951 · 1 |
| event\_spawn · 47 | inktuta\_bonus\_loot == 41 | AddItem ? #68958 · 1 |
| event\_spawn · 49 | inktuta\_bonus\_loot == 42 | AddItem ? #68954 · 1 |
| event\_spawn · 51 | inktuta\_bonus\_loot == 69 | AddItem ? #68226 · 1 |
| event\_spawn · 53 | inktuta\_bonus\_loot == 70 | AddItem ? #68225 · 1 |
| event\_spawn · 55 | inktuta\_bonus\_loot == 73 | AddItem ? #68948 · 1 |
| event\_spawn · 57 | inktuta\_bonus\_loot == 74 | AddItem ? #68945 · 1 |
| event\_spawn · 59 | otherwise | AddItem pool ? #68943 \| ? #68941 \| ? #68953 \| ? #68950 \| ? #68952 \| ? #68951 \| ? #68958 \| ? #68954 \| ? #68226 \| ? #68225 \| ? #68948 \| ? #68945 · 1 |

## I03186

**a rambling exile** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_rambling_exile.lua)

NPC candidates 296030

**Inputs** · hail / awaken me from this nightmare

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 30, xloc + 30, yloc - 30, yloc + 30 |
| event\_spawn · - | — | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_rambling_exile.lua#L7) auto, pull, work · question |
| event\_enter · - | — | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_rambling_exile.lua#L11) distance, points |
| event\_enter · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_rambling_exile.lua#L12) maddening, strangely, formless, skulking, designs |
| event\_say · 16>17 | say\_ready == 1 → e.message:findi("hail") | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_rambling_exile.lua#L18) \[awaken me from this nightmare\] · Isolated, Stay, aaaauuuggh, nightmare, complete, exhibits, horrible · standing |
| event\_say · 16>19 | say\_ready == 1 → e.message:findi("awaken me from this nightmare") | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_rambling_exile.lua#L20) clearly, returns, strange, blinks, sanity · question • set\_timer "set\_ready", 30 \* 1000 • signal zone\_status · 296070, 296030 |
| event\_say · 16>25 | say\_ready == 1 → otherwise | set\_timer "set\_ready", 30 \* 1000 |
| event\_timer · 34 | e.timer == "set\_ready" | stop\_timer "set\_ready" |
| event\_timer · 37 | e.timer == "charm" | stop\_timer "charm" |
| event\_timer · 37>41 | e.timer == "charm" → get\_client.valid | CastSpell 2151, get\_client.ID |
| event\_signal · 48 | e.signal == 1 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_rambling_exile.lua#L49) Something, Death, Leave, preferable, yourselves, restoring, unsealed, clarity · gratitude, standing, conflict |
| event\_signal · 50 | e.signal == 2 | set\_timer "charm", 1 \* 1000 |

## I03207

**a stoic guardian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_stoic_guardian.lua)

NPC candidates 296001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer 'Hardblur', 40 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer 'Hardblur' |
| event\_timer · 11 | e.timer == 'Hardblur' | stop\_timer 'Hardblur' |

## I03193

**a strange noise** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/296080.lua)

NPC candidates 296080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | rand == 1 | spawn2 a\_tameable\_stonemite · 296082, 537952, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 13 | rand \< 6 and rand \> 1 | spawn2 a\_mutated\_stonemite · 296038, 537952, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 20 | rand \>= 6 | spawn2 an\_ancient\_stonemite · 296044, 537952, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I03194

**a strange noise** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/296081.lua)

NPC candidates 296081

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | rand == 1 | spawn2 a\_tameable\_stonemite · 296082, 537951, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 13 | rand \< 6 and rand \> 1 | spawn2 a\_mutated\_stonemite · 296038, 537951, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 20 | rand \>= 6 | spawn2 an\_ancient\_stonemite · 296044, 537951, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I03208

**a tameable stonemite** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/a_tameable_stonemite.lua)

NPC candidates 296082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600 \* 1000 |
| event\_timer · 8 | e.timer == "depop" | stop\_timer "depop" • depop |

## I03187

**a vacuous cursebearer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_vacuous_cursebearer.lua)

NPC candidates 296063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check\_target", 2 \* 1000 |
| event\_spawn · - | — | set\_timer "switch\_target", 10 |
| event\_timer · 13>14 | e.timer == "check\_target" → not current\_target.valid | set\_timer "switch\_target", 10 |
| event\_timer · 17 | e.timer == "switch\_target" | stop\_timer e.timer |
| event\_timer · 17>23 | e.timer == "switch\_target" → current\_target ~= nil | [L24 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_vacuous_cursebearer.lua#L24) thoughts, attempt, coming, cursed, easily · variable • AddToHateList current\_target, 100000 • set\_timer "switch\_target", 60 \* 1000 • set\_timer "update\_run\_speed", 10 \* 1000 |
| event\_timer · 17>29 | e.timer == "switch\_target" → otherwise | set\_timer "switch\_target", 10 |
| event\_slay · - | — | [L39 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523a_vacuous_cursebearer.lua#L39) Die · conflict |
| event\_slay · - | — | depop |

## I03168

**An Ancient Sentinel** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523An_Ancient_Sentinel.lua)

NPC candidates 296067

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") and can\_get\_key | [L6 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523An_Ancient_Sentinel.lua#L6) possession, clenched, sentinel, solemnly, splinter • SummonItem ? #60253 • set\_global "ink\_final", "1", 0, "F" |

## I03209

**an ancient stonemite** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/an_ancient_stonemite.lua)

NPC candidates 296044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600 \* 1000 |
| event\_timer · 8 | e.timer == "depop" | stop\_timer "depop" • depop |

## I03188

**an incoherent exile** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_incoherent_exile.lua)

NPC candidates 296035

**Inputs** · hail / awaken me from this nightmare

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 30, xloc + 30, yloc - 30, yloc + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_incoherent_exile.lua#L10) nervously, stammers, darting, eyes |
| event\_enter · - | — | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_incoherent_exile.lua#L11) Thousands, skittering, literally, multitude, swarming, chamber |
| event\_say · 15>16 | say\_ready == 1 → e.message:findi("hail") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_incoherent_exile.lua#L17) \[awaken me from this nightmare\] · Isolated, Stay, aaaauuuggh, nightmare, complete, exhibits, horrible · standing |
| event\_say · 15>18 | say\_ready == 1 → e.message:findi("awaken me from this nightmare") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_incoherent_exile.lua#L19) clearly, returns, strange, blinks, sanity · question • set\_timer "set\_ready", 30 \* 1000 • signal zone\_status · 296070, 296035 |
| event\_say · 15>24 | say\_ready == 1 → otherwise | set\_timer "set\_ready", 30 \* 1000 • exile\_fail exile\_fail e |
| event\_timer · 33 | e.timer == "set\_ready" | stop\_timer "set\_ready" |
| event\_signal · 40 | e.signal == 1 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_incoherent_exile.lua#L41) Something, Death, Leave, preferable, yourselves, restoring, unsealed, clarity · gratitude, standing, conflict |
| event\_signal · 42 | e.signal == 2 | exile\_fail exile\_fail e |
| exile\_fail · 50 | get\_client.valid | CastSpell 2151, get\_client.ID |

## I03189

**an irrational exile** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_irrational_exile.lua)

NPC candidates 296036

**Inputs** · hail / awaken me from this nightmare

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 30, xloc + 30, yloc - 30, yloc + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_irrational_exile.lua#L10) nervously, stammers, darting, eyes |
| event\_enter · - | — | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_irrational_exile.lua#L11) Thousands, skittering, literally, multitude, swarming, chamber |
| event\_say · 15>16 | say\_ready == 1 → e.message:findi("hail") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_irrational_exile.lua#L17) \[awaken me from this nightmare\] · Isolated, Stay, aaaauuuggh, nightmare, complete, exhibits, horrible · standing |
| event\_say · 15>18 | say\_ready == 1 → e.message:findi("awaken me from this nightmare") | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_irrational_exile.lua#L19) clearly, returns, strange, blinks, sanity · question • set\_timer "set\_ready", 30 \* 1000 • signal zone\_status · 296070, 296036 |
| event\_say · 15>24 | say\_ready == 1 → otherwise | set\_timer "set\_ready", 30 \* 1000 • exile\_fail exile\_fail e |
| event\_timer · 33 | e.timer == "set\_ready" | stop\_timer "set\_ready" |
| event\_signal · 40 | e.signal == 1 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_irrational_exile.lua#L41) Something, Death, Leave, preferable, yourselves, restoring, unsealed, clarity · gratitude, standing, conflict |
| event\_signal · 42 | e.signal == 2 | exile\_fail exile\_fail e |
| exile\_fail · 50 | get\_client.valid | CastSpell 2151, get\_client.ID |

## I03210

**an onyx protector** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/an_onyx_protector.lua)

NPC candidates 296004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer 'Hardblur', 40 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer 'Hardblur' |
| event\_timer · 11 | e.timer == 'Hardblur' | stop\_timer 'Hardblur' |

## I03190

**an unfeeling cursebearer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_unfeeling_cursebearer.lua)

NPC candidates 296064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check\_target", 2 \* 1000 |
| event\_spawn · - | — | set\_timer "switch\_target", 10 |
| event\_timer · 13>14 | e.timer == "check\_target" → not current\_target.valid | set\_timer "switch\_target", 10 |
| event\_timer · 17 | e.timer == "switch\_target" | stop\_timer e.timer |
| event\_timer · 17>23 | e.timer == "switch\_target" → current\_target ~= nil | [L24 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_unfeeling_cursebearer.lua#L24) thoughts, attempt, coming, cursed, easily · variable • AddToHateList current\_target, 100000 • set\_timer "switch\_target", 60 \* 1000 • set\_timer "update\_run\_speed", 10 \* 1000 |
| event\_timer · 17>29 | e.timer == "switch\_target" → otherwise | set\_timer "switch\_target", 10 |
| event\_slay · - | — | [L39 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523an_unfeeling_cursebearer.lua#L39) Die · conflict |
| event\_slay · - | — | depop |

## I03191

**curse trigger** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523curse_trigger.lua)

NPC candidates 296017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "win\_check", 5 \* 1000 |
| event\_spawn · - | — | set\_timer "initial\_bearers", 15 \* 1000 |
| event\_signal · 15>24 | e.signal == "2" → hate\_count == 0 | depop\_all v • depop\_all v • spawn2 #Noqufiel · 296052, 0, 0, -166, -911, -127, 388 • depop |
| event\_timer · 40 | e.timer == "initial\_bearers" | spawn2 v, 0, 0, 42, -912, -126, 390 • stop\_timer "initial\_bearers" • set\_timer "spawn\_cursebearer", 15 \* 1000 |
| event\_timer · 46>48>49 | e.timer == "spawn\_cursebearer" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(curse\_callers\[i\]) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(curse\_bearers\[i\]) | spawn2 curse\_bearers\[i\], 0, 0, 42, -912, -126, 390 |
| event\_timer · 46>52 | e.timer == "spawn\_cursebearer" → otherwise | depop\_all curse\_bearers\[i\] |
| event\_timer · 56>57 | e.timer == "win\_check" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(296053) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(296054) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(296055) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(296056) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(296057) and not eq.get\_enti | depop\_all v • signal zone\_status · 296070, 296017 • depop |

## I03169

**Cursecaller Fhqwhgads** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Cursecaller_Fhqwhgads.lua)

NPC candidates 296053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | not e.joined | signal #curse\_trigger · 296017, 2 |

## I03170

**Cursecaller Kiamquz** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Cursecaller_Kiamquz.lua)

NPC candidates 296054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | not e.joined | signal #curse\_trigger · 296017, 2 |

## I03171

**Cursecaller Qibaiz** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Cursecaller_Qibaiz.lua)

NPC candidates 296055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | not e.joined | signal #curse\_trigger · 296017, 2 |

## I03172

**Cursecaller Requarak** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Cursecaller_Requarak.lua)

NPC candidates 296056

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | not e.joined | signal #curse\_trigger · 296017, 2 |

## I03173

**Cursecaller Towzaqu** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Cursecaller_Towzaqu.lua)

NPC candidates 296057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | not e.joined | signal #curse\_trigger · 296017, 2 |

## I03174

**Cursecaller Xavonique** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Cursecaller_Xavonique.lua)

NPC candidates 296058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | not e.joined | signal #curse\_trigger · 296017, 2 |

## I03175

**Jomica the Unforgiven** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Jomica_the_Unforgiven.lua)

NPC candidates 296000

**Inputs** · hail / receive the reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Jomica_the_Unforgiven.lua#L5) knowledge, realizing, furthest, illusion, lucidity · standing • [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Jomica_the_Unforgiven.lua#L6) \[receive the reward receive the reward\] · consequences, non-violent, recipient, possible, solution · gratitude · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Jomica_the_Unforgiven.lua#L6) receive, reward · gratitude |
| event\_say · 7>9 | e.message:findi("receive the reward") → inktuta\_status == 9 and not bones\_spawned | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Jomica_the_Unforgiven.lua#L12) materializes, solemnly, bones, dusty, floor • signal zone\_status · 296070, 296071 |
| event\_say · 7>13 | e.message:findi("receive the reward") → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Jomica_the_Unforgiven.lua#L14) sentinel, already, nothing, afraid, offer |

## I03176

**Jomica the Unforgiven** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Jomica_the_Unforgiven_.lua)

NPC candidates 296000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L2 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Jomica_the_Unforgiven_.lua#L2) Watch, indescribable, yourself, beasts, curse, power · variable |
| event\_signal · 7 | e.signal == 1 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Jomica_the_Unforgiven_.lua#L8) saving, close · gratitude • set\_data "inktuta\_bonus\_loot-"..eq.get\_zone\_instance\_id(), bonus\_loot\_value, tostring(eq.seconds("6h")) • depop |
| event\_signal · 12 | e.signal == 2 | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Jomica_the_Unforgiven_.lua#L13) Auugh, screams, nooooo, terror • [L14 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Jomica_the_Unforgiven_.lua#L14) Jomica, Within, ear-piercing, cursebearer, transitions, unleashes, crackled · conflict • set\_data "inktuta\_bonus\_loot-"..eq.get\_zone\_instance\_id(), bonus\_loot\_value, tostring(eq.seconds("6h")) • depop |

## I03195

**Jomica the Unforgiven** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/Jomica_the_Unforgiven.lua)

NPC candidates 296000

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/Jomica_the_Unforgiven.lua#L3) quivering, dementia, cackles, body, fear • [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/Jomica_the_Unforgiven.lua#L4) Muramites, damnation, rewarded, efforts, eternal, cursed • [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/Jomica_the_Unforgiven.lua#L5) Stories, Word, Rumors, Even, destruction, generation, dismissed, salvation, skeptical · question • [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/Jomica_the_Unforgiven.lua#L6) snickers, softly • [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/Jomica_the_Unforgiven.lua#L7) sentinel, descend, reaches, always, depths · request, question • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/Jomica_the_Unforgiven.lua#L8) Inktu'ta, formulating, everything, threshold, heathens, whatever |

## I03177

**Mimezpo the Oracle** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Mimezpo_the_Oracle.lua)

NPC candidates 296027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 eq.ChooseRandom(296031,296032,296034), 0, 0, 82, -468, -27, 506 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(296031,296032,296034), 0, 0, -21, -454, -27, 252 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(296031,296032,296034), 0, 0, 38, -452, -27, 390 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(296031,296032,296034), 0, 0, 118, -530, -27, 76 |
| event\_spawn · - | — | spawn2 eq.ChooseRandom(296031,296032,296034), 0, 0, 38, -515, -27, 162 |
| event\_aggro · - | — | [L10 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Mimezpo_the_Oracle.lua#L10) Trushar, already, destroy, imagine, cursed, doomed · hunt, question |
| event\_death\_complete · - | — | set\_data "inktuta\_status-"..eq.get\_zone\_instance\_id(), "3", tostring(eq.seconds("6h")) |

## I03178

**Noqufiel** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Noqufiel.lua)

NPC candidates 296065, 296066, 296052

**Inputs** · hail / truly understand / keeping me alive / we plan to kill you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 10, xloc + 10, yloc - 10, yloc + 10 |
| event\_enter · 10 | not entered | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Noqufiel.lua#L11) impressed, made, most · variable |
| event\_say · 21 | e.message:findi("hail") | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Noqufiel.lua#L22) Shhh, indicate, sentinel, already, assured, silence · directions • [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Noqufiel.lua#L23) \[plan to kill me / keeping me alive / truly understand\] · Noqufiel, Which, assistance, interested, understand, continues, garnering · hunt, question |
| event\_say · 24 | e.message:findi("truly understand") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Noqufiel.lua#L25) Hugh, companions, impressed, continue, decrepit, vengeful · gratitude • [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Noqufiel.lua#L26) Kelekdrix, Others, companions, starvation, understand, embracing, harnessed · standing, question • signal #Noqufiel · 296052, 1, 5 \* 1000 |
| event\_say · 24>27 | e.message:findi("truly understand") → inktuta\_noq\_bonus\_flag == 0 | set\_data "inktuta\_bonus\_loot-"..eq.get\_zone\_instance\_id(), bonus\_loot\_value, tostring(eq.seconds("6h")) • set\_data "inktuta\_noq\_bonus\_flag-"..eq.get\_zone\_instance\_id(), "1", tostring(eq.seconds("6h")) |
| event\_say · 33 | e.message:findi("keeping me alive") | [L34 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Noqufiel.lua#L34) That's, Were, benevolent, terribly, gesture, realize, longer · request · variable • signal #Noqufiel · 296052, 1, 5 \* 1000 |
| event\_say · 33>35 | e.message:findi("keeping me alive") → inktuta\_noq\_bonus\_flag == 0 | set\_data "inktuta\_bonus\_loot-"..eq.get\_zone\_instance\_id(), bonus\_loot\_value, tostring(eq.seconds("6h")) • set\_data "inktuta\_noq\_bonus\_flag-"..eq.get\_zone\_instance\_id(), "1", tostring(eq.seconds("6h")) |
| event\_say · 41 | e.message:findi("we plan to kill you") | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Noqufiel.lua#L42) Kelekdrix, Others, companions, starvation, understand, embracing, harnessed · standing, question • signal #Noqufiel · 296052, 1, 5 \* 1000 |
| event\_say · 41>43 | e.message:findi("we plan to kill you") → inktuta\_noq\_bonus\_flag == 0 | set\_data "inktuta\_bonus\_loot-"..eq.get\_zone\_instance\_id(), bonus\_loot\_value, tostring(eq.seconds("6h")) • set\_data "inktuta\_noq\_bonus\_flag-"..eq.get\_zone\_instance\_id(), "1", tostring(eq.seconds("6h")) |
| event\_signal · - | — | [L55 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Noqufiel.lua#L55) understand, clenches, you've, curse, doubt · question |
| event\_signal · - | — | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Noqufiel.lua#L56) curse |
| event\_signal · - | — | [L57 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Noqufiel.lua#L57) vanishes, flames, steps |
| event\_signal · - | — | spawn2 #Cursecaller\_Fhqwhgads · 296053, 0, 0, -2, -961, -127, 498 |
| event\_signal · - | — | spawn2 #Cursecaller\_Kiamquz · 296054, 0, 0, -7, -852, -127, 254 |
| event\_signal · - | — | spawn2 #Cursecaller\_Qibaiz · 296055, 0, 0, -209, -970, -127, 0 |
| event\_signal · - | — | spawn2 #Cursecaller\_Requarak · 296056, 0, 0, -146, -994, -127, 2 |
| event\_signal · - | — | spawn2 #Cursecaller\_Towzaqu · 296057, 0, 0, -145, -828, -127, 248 |
| event\_signal · - | — | spawn2 #Cursecaller\_Xavonique · 296058, 0, 0, -218, -853, -127, 258 |
| event\_signal · - | — | spawn2 #curse\_trigger · 296017, 0, 0, x, y, z, h |
| event\_signal · - | — | depop |

## I03211

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 5 | door\_id == 41 | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L7) slides, click, stone, slab · standing |
| event\_click\_door · 5>10>14 | door\_id == 41 → npc\_list ~= nil → npc.NPCTypeID == 296069 and not NPC.GM | [L16 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L16) guardians, mechanism, standing, ancient, awakens · conflict • AddToHateList NPC, 1 |
| event\_click\_door · 23>25 | door\_id == 42 → entity\_list:FindDoor(42).LockPick == 0 | [L28 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L28) shudder, doors, heave, stone · request • signal #noqufiel\_trigger · 296075, 5 |
| event\_click\_door · 23>29>30 | door\_id == 42 → otherwise → NPC.Y \> -800 | set\_timer "door", 10 \* 1000 |
| event\_click\_door · 23>29>38>39 | door\_id == 42 → otherwise → otherwise → math.random(100) \> 80 | [L40 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L40) budge, doors, heave, stone • [L41 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L41) scalding, stone • CastSpell 2315, NPC.ID |
| event\_click\_door · 23>29>38>43 | door\_id == 42 → otherwise → otherwise → otherwise | [L44 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L44) shudder, doors, heave, stone · request • [L45 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L45) scalding, stone • CastSpell 2315, NPC.ID |
| event\_click\_door · 51>53 | door\_id == 43 → entity\_list:FindDoor(43).LockPick == 0 | [L56 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L56) shudder, doors, heave, stone · request • signal #noqufiel\_trigger · 296075, 5 |
| event\_click\_door · 51>57>58 | door\_id == 43 → otherwise → NPC.Y \> -800 | set\_timer "door", 10 \* 1000 |
| event\_click\_door · 51>57>66>67 | door\_id == 43 → otherwise → otherwise → math.random(100) \> 80 | [L68 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L68) budge, doors, heave, stone • [L69 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L69) scalding, stone • CastSpell 2315, NPC.ID |
| event\_click\_door · 51>57>66>71 | door\_id == 43 → otherwise → otherwise → otherwise | [L72 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L72) shudder, doors, heave, stone · request • [L73 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L73) scalding, stone • CastSpell 2315, NPC.ID |
| event\_click\_door · 81>83 | door\_id == 20 → entity\_list:FindDoor(20).LockPick == -1 | [L84 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L84) closed |
| event\_click\_door · 81>85 | door\_id == 20 → otherwise | [L86 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/player.lua#L86) slides, click, stone, slab · standing |

## I03212

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "kelekdrix" |
| file · - | — | load\_encounter "noqufiel" |

## I03196

**Servant of Kelekdrix** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/Servant_of_Kelekdrix.lua)

NPC candidates 296023

**Inputs** · Hail / who Kelekdrix / consequences

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | inktuta\_status \<= 1 → e.message:findi("Hail") | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/Servant_of_Kelekdrix.lua#L6) screams • [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/Servant_of_Kelekdrix.lua#L7) \[who Kelekdrix / consequences\] · Kelekdrix, Leave, consequences, afflicted, slightly, destroy, relaxes · hunt, standing, question |
| event\_say · 4>8 | inktuta\_status \<= 1 → e.message:findi("who Kelekdrix") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/Servant_of_Kelekdrix.lua#L9) Don't, existence, forgotten, destroys, protects, trespass • spawn2 #Kelekdrix,\_Herald\_of\_Trushar · 296024, 0, 0, 565, -495, 6, 0 • set\_data "inktuta\_status-"..eq.get\_zone\_instance\_id(), "1", tostring(eq.seconds("6h")) • set\_data "inktuta\_bonus\_loot-"..eq.get\_zone\_instance\_id(), bonus\_loot\_value, tostring(eq.seconds("6h")) • depop\_with\_timer |
| event\_say · 4>16 | inktuta\_status \<= 1 → e.message:findi("consequences") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/Servant_of_Kelekdrix.lua#L17) yourself, brought · variable • spawn2 #Kelekdrix,\_Herald\_of\_Trushar · 296024, 0, 0, 565, -495, 6, 0 • set\_data "inktuta\_status-"..eq.get\_zone\_instance\_id(), "1", tostring(eq.seconds("6h")) • set\_data "inktuta\_bonus\_loot-"..eq.get\_zone\_instance\_id(), bonus\_loot\_value, tostring(eq.seconds("6h")) • depop\_with\_timer |

## I03179

**Usher of Kelekdrix** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Usher_of_Kelekdrix.lua)

NPC candidates 296026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 18 | e.joined | set\_timer "shadowstep", 40 \* 1000 • stop\_timer "reset" |
| event\_combat · 21 | otherwise | set\_timer "reset", 30 \* 1000 • stop\_timer "shadowstep" |
| event\_timer · 28 | e.timer == "shadowstep" | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Usher_of_Kelekdrix.lua#L31) Usher, Kelekdrix, elsewhere, existence, appears, blinks |
| event\_timer · 33 | e.timer == "reset" | stop\_timer "reset" |

## I03180

**Watcher of Kelekdrix** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Watcher_of_Kelekdrix.lua)

NPC candidates 296025

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 18 | e.joined | set\_timer "shadowstep", 40 \* 1000 • stop\_timer "reset" |
| event\_combat · 21 | otherwise | set\_timer "reset", 30 \* 1000 • stop\_timer "shadowstep" |
| event\_timer · 28 | e.timer == "shadowstep" | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/%2523Watcher_of_Kelekdrix.lua#L31) Usher, Kelekdrix, elsewhere, existence, appears, blinks |
| event\_timer · 33 | e.timer == "reset" | stop\_timer "reset" |

## I03213

**zone status** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/zone_status.lua)

NPC candidates 296070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L66 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/zone_status.lua#L66) Kelekdrix, Herald, Trushar |
| setup\_event · - | — | seconds seconds '20h' |
| setup\_event · - | — | seconds seconds '108h' |
| setup\_event · - | — | seconds seconds '108h' |
| setup\_event · - | — | seconds seconds '108h' |
| setup\_event · - | — | seconds seconds '108h' |
| setup\_event · - | — | seconds seconds '1h' |
| event\_spawn · 94 | expedition.valid | setup\_event setup\_event |
| event\_spawn · 101>102 | otherwise → v == 296024 | OPEN\_DOOR OPEN\_DOOR 1 |
| event\_spawn · 101>104 | otherwise → v == 296033 | OPEN\_DOOR OPEN\_DOOR 2 |
| event\_spawn · 101>106 | otherwise → v == 296017 | OPEN\_DOOR OPEN\_DOOR 3 |
| Spawn\_Kelekdrix · 114 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(296023) | spawn2 Servant\_of\_Kelekdrix · 296023, 0, 0, 353, -656, -2, 388 |
| Spawn\_Stonemites · - | — | spawn2 #a\_rambling\_exile · 296030, 0, 0, -274, -531, -52, 250 |
| Spawn\_Stonemites · - | — | spawn2 #a\_confused\_exile · 296033, 0, 0, -557, -237, -2, 126 |
| Spawn\_Stonemites · - | — | spawn2 #an\_incoherent\_exile · 296035, 0, 0, -385, -562, -76, 305 |
| Spawn\_Stonemites · - | — | spawn2 #an\_irrational\_exile · 296036, 0, 0, -305, -310, -51, 380 |
| Spawn\_Golems · - | — | spawn2 a\_loose\_tile · 296020, 0, 0, -494, -479, -85, 0 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith · 296002, 0, 0, -454, -500, -72, 384 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith · 296002, 0, 0, -494, -401, -72, 256 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith · 296002, 0, 0, -533, -500, -72, 108 |
| Spawn\_Golems · - | — | spawn2 a\_loose\_tile2 · 296045, 0, 0, -494, -623, -102, 0 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith\_ · 296049, 0, 0, -533, -580, -97, 128 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith\_ · 296049, 0, 0, -454, -649, -97, 384 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith\_ · 296049, 0, 0, -533, -649, -97, 128 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith\_ · 296049, 0, 0, -454, -580, -97, 384 |
| Spawn\_Golems · - | — | spawn2 a\_loose\_tile3 · 296046, 0, 0, -494, -776, -120, 0 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith\_\_ · 296050, 0, 0, -533, -737, -122, 128 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith\_\_ · 296050, 0, 0, -533, -798, -122, 128 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith\_\_ · 296050, 0, 0, -454, -798, -122, 384 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith\_\_ · 296050, 0, 0, -454, -737, -122, 384 |
| Spawn\_Golems · - | — | spawn2 a\_loose\_tile4 · 296047, 0, 0, -312, -911, -127, 0 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith\_\_\_ · 296051, 0, 0, -371, -953, -122, 0 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith\_\_\_ · 296051, 0, 0, -296, -953, -122, 0 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith\_\_\_ · 296051, 0, 0, -296, -869, -122, 256 |
| Spawn\_Golems · - | — | spawn2 a\_clay\_monolith\_\_\_ · 296051, 0, 0, -371, -869, -122, 256 |
| Spawn\_Cursecaller · - | — | spawn2 #Noqufiel · 296052, 0, 0, -166, -911, -127, 388 |
| Spawn\_Noqufiel · - | — | spawn2 #noqufiel\_trigger · 296075, 0, 0, -79, -635, -126, 0 |
| OPEN\_DOOR · - | — | [L163 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/inktuta/zone_status.lua#L163) reverberates, throughout, grinding, unlocked, moving |
| AddLockout · 204 | Inktuta\_Lockouts\[lockout\_id\] ~= nil | AddLockout2 AddLockout2 Inktuta\_Lockouts\[lockout\_id\] |
| event\_signal · 211>212 | e.signal == 296033 or e.signal == 296030 or e.signal == 296035 or e.signal == 296036 → not confused\_say and not rambling\_say and not incoherent\_say and not irrational\_say | set\_timer "stonemite", 20 \* 1000 |
| event\_signal · 227 | e.signal == 296024 | spawn2 #Jomica\_the\_Unforgiven\_ · 296037, 0, 0, -496, -912, -129.12, 512 • OPEN\_DOOR OPEN\_DOOR 1 |
| event\_signal · 238 | e.signal == 296017 | OPEN\_DOOR OPEN\_DOOR 3 • spawn2 #a\_pile\_of\_bones · 296072, 0, 0, -198, -908, -126, 0 |
| event\_signal · 247 | e.signal == 296065 | depop\_all 296066 • depop\_all 296074 • depop\_all 296075 • spawn2 #Jomica\_the\_Unforgiven · 296071, 0, 0, -89, -615, -127, 168 • spawn2 #An\_Ancient\_Sentinel · 296067, 0, 0, -63, -600, -127, 256 • spawn2 #The\_Bones\_of\_Noqufiel · 296068, 0, 0, -127, -652, -127, 242 • set\_data "inktuta\_status-"..eq.get\_zone\_instance\_id(), "9", tostring(eq.seconds("6h")) |
| event\_signal · 259 | e.signal == 296071 | unique\_spawn #a\_pile\_of\_bones · 296029, 0, 0, 5, -654, -127, 350 |
| event\_timer · 265>266 | e.timer == "stonemite" → confused\_say and rambling\_say and incoherent\_say and irrational\_say | stop\_timer "stonemite" • signal #an\_incoherent\_exile · 296035, 1 • signal #an\_irrational\_exile · 296036, 1 • signal #a\_confused\_exile · 296033, 1 • signal #a\_rambling\_exile · 296030, 1 • depop\_all 296035 • depop\_all 296036 • depop\_all 296033 • depop\_all 296030 • OPEN\_DOOR OPEN\_DOOR 2 • spawn2 #a\_pile\_of\_bones\_ · 296073, 0, 0, -383, -536, -76, 0 • set\_data "inktuta\_status-"..eq.get\_zone\_instance\_id(), "4", tostring(eq.seconds("6h")) |
| event\_timer · 265>285 | e.timer == "stonemite" → otherwise | stop\_timer "stonemite" • signal #an\_incoherent\_exile · 296035, 2 • signal #an\_irrational\_exile · 296036, 2 • signal #a\_confused\_exile · 296033, 2 • signal #a\_rambling\_exile · 296030, 2 |

