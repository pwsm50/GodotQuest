# Drunder, the Fortress of Zek · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Fledgling War Boar](#t03251) · [a Gladiator](#t03252) · [A Planar Projection](#t03234) · [A Planar Projection](#t03235) · [A Planar Projection](#t03236) · [A tortured soul](#t03237) · [An Arrow](#t03238) · [Animated Decorin Blade](#t03239) · [Anival the Blade](#t03227) · [Eriak](#t03240) · [Frana Shimi](#t03241) · [Gindan Blademaster](#t03242) · [Gindan Darkblade](#t03243) · [Gindan Flayer](#t03244) · [Giwin Mirakon](#t03245) · [Glykus Helmir](#t03246) · [Huge spikes](#t03247) · [player](#t03254) · [Rallos](#t03253) · [Rallos Zek](#t03228) · [script init](#t03255) · [Stampede Controller](#t03248) · [Tagrin Maldric](#t03249) · [Tallon Zek](#t03229) · [Vallon Zek](#t03230) · [Vallon Zek](#t03231) · [Vallon Zek](#t03232) · [Vallon Zek](#t03233) · [War Forge Assistant](#t03250)

## T03251

**a Fledgling War Boar** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/a_Fledgling_War_Boar.lua)

NPC candidates 214040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | signal Glykus\_Helmir · 214053, 1 |

## T03252

**a Gladiator** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/a_Gladiator.lua)

NPC candidates 214015, 214017, 214021, 214090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 63 | NPC.SpawnPointID == 0 | set\_timer "depop", 300000 |
| event\_spawn · 65 | otherwise | set\_timer "depop", 600000 • set\_timer "check", 50000 • MoveTo math.random(440, 935), math.random(-380, 405), -291, -1, true |
| event\_timer · 77>78 | e.timer == "check" → NPC.Z \< -270 and NPC.X \> 440 and NPC.Y \< 410 | stop\_timer e.timer |
| event\_timer · 83 | e.timer == "depop" and not NPC:Charmed() and not NPC:IsEngaged() | depop\_with\_timer |

## T03234

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214322.lua)

NPC candidates 214322

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 52 | e.timer == "depop" | depop |
| event\_say · 59>61>66 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 6 | [L67 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214322.lua#L67) Maelin, Starpyre's, Rallos, Cipher, Druzzil, parchment, translate, thoughts, singed, enter · request • [L69 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214322.lua#L69) character, received, flag • set\_global "zeks", "7", 5, "F" |
| event\_say · 59>61>66>72 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 6 → qglobals.cl\_rallos | delete\_global "cl\_rallos" |
| event\_say · 59>61>75 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks \< 6 and not qglobals.cl\_rallos | [L76 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214322.lua#L76) Planar, Projection, Rallos, Zek, existence, impressed, flicker, defeat, seems · hunt • [L78 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214322.lua#L78) checklist, received, flag • set\_global "cl\_rallos", "1", 5, "F" |

## T03235

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214323.lua)

NPC candidates 214323

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 52 | e.timer == "depop" | depop |
| event\_say · 59>61>66 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 3 | [L67 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214323.lua#L67) Maelin, Starpyre's, Tallon, projection, thoughts, closely, possess, realize · request • [L73 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214323.lua#L73) character, received, flag |
| event\_say · 59>61>66>68 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 3 → zeks == 2 | set\_global "zeks", "4", 5, "F" |
| event\_say · 59>61>66>70 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 3 → zeks == 3 | set\_global "zeks", "5", 5, "F" |
| event\_say · 59>61>66>76 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 3 → qglobals.cl\_tallon | delete\_global "cl\_tallon" |
| event\_say · 59>61>79 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks \< 2 and not qglobals.cl\_tallon | [L80 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214323.lua#L80) Planar, Projection, Tallon, Zek, existence, impressed, flicker, defeat, seems · hunt • [L82 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214323.lua#L82) checklist, received, flag • set\_global "cl\_tallon", "1", 5, "F" |

## T03236

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214324.lua)

NPC candidates 214324

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 52 | e.timer == "depop" | depop |
| event\_say · 59>61>66 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 4 | [L67 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214324.lua#L67) Maelin, Starpyre's, Vallon, projection, thoughts, closely, possess, realize · request • [L73 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214324.lua#L73) character, received, flag |
| event\_say · 59>61>66>68 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 4 → zeks == 2 | set\_global "zeks", "3", 5, "F" |
| event\_say · 59>61>66>70 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 4 → zeks == 4 | set\_global "zeks", "5", 5, "F" |
| event\_say · 59>61>66>76 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks == 2 or zeks == 4 → qglobals.cl\_vallon | delete\_global "cl\_vallon" |
| event\_say · 59>61>79 | ClientCanFlag(player) → e.message:findi("hail") and flags \< FLAG\_LIMIT → zeks \< 2 and not qglobals.cl\_vallon | [L80 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214324.lua#L80) Planar, Projection, Vallon, Zek, existence, impressed, flicker, defeat, seems · hunt • [L82 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214324.lua#L82) checklist, received, flag • set\_global "cl\_vallon", "1", 5, "F" |

## T03237

**A tortured soul** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/A_tortured_soul.lua)

NPC candidates 214078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 63 | NPC.SpawnPointID == 0 | set\_timer "depop", 300000 |
| event\_spawn · 65 | otherwise | set\_timer "depop", 600000 • set\_timer "check", 50000 • MoveTo math.random(440, 935), math.random(-380, 405), -291, -1, true |
| event\_timer · 77>78 | e.timer == "check" → NPC.Z \< -270 and NPC.X \> 440 and NPC.Y \< 410 | stop\_timer e.timer |
| event\_timer · 83 | e.timer == "depop" and not NPC:Charmed() and not NPC:IsEngaged() | depop\_with\_timer |

## T03238

**An Arrow** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/An_Arrow.lua)

NPC candidates 214100

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/An_Arrow.lua#L3) screams, toward • depop\_with\_timer |

## T03239

**Animated Decorin Blade** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Animated_Decorin_Blade.lua)

NPC candidates 214310, 214326

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_combat · 10>14>16 | otherwise → mob and mob.valid and mob:IsEngaged() → t and t.valid | AddToHateList t |
| event\_timer · 24 | e.timer == "depop" | depop |

## T03227

**Anival the Blade** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/%23Anival_the_Blade.lua)

NPC candidates 214033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | NPC.SpawnPointID == 0 | set\_timer "depop", 360000 |
| event\_timer · 10>12>13 | e.timer == "checkhp" → NPC.HPRatio \< 50 → math.random(100) \< 25 | stop\_timer e.timer |
| event\_timer · 10>12>15 | e.timer == "checkhp" → NPC.HPRatio \< 50 → otherwise | spawn2 #Anival\_the\_Blade · 214033, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • spawn2 #Anival\_the\_Blade · 214033, 0, 0, NPC.X, NPC.Y - 10, NPC.Z, 0 • depop\_with\_timer |
| event\_timer · 22 | e.timer == "depop" | depop |
| event\_combat · 28>30 | e.joined → NPC.SpawnPointID \> 0 | set\_timer "checkhp", 5000 |
| event\_combat · 33 | otherwise | stop\_timer "checkhp" |

## T03240

**Eriak** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Eriak.lua)

NPC candidates 214073

**Inputs** · hail / weapons / blood / dark courage / order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>7 | e.message:findi("hail") → zeks \> 4 | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Eriak.lua#L8) Rallos, Drunder, Face, Warlord, uncertainty, challenge, acolytes, bleeding, courage |
| event\_say · 5>9 | e.message:findi("hail") → otherwise | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Eriak.lua#L10) Foolish, Prove, blackened, yourself, meaning, suppose, glares · conflict |
| event\_say · 13 | e.message:findi("weapons") and zeks \> 4 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Eriak.lua#L14) Though, Warlord, Temper, Torment, Saryn, Insanity, You'll, manipulated, effective, against, suspend, weapons · conflict |
| event\_say · 16 | e.message:findi("blood") and zeks \> 4 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Eriak.lua#L17) Eriak's, calloused, gauntlet, silently, forearm, staring · conflict • SummonCursorItem A vial of black blood #28592 |
| event\_say · 20 | e.message:findi("dark courage") and zeks \> 4 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Eriak.lua#L21) Deep, Narikor, Zekarian, Shame, Drunder, Tempered, Order, Zek, Valor, Myrist, Search, New, Tanaan, crystalline |
| event\_say · 23 | e.message:findi("order") and zeks \> 4 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Eriak.lua#L24) While, Tranquility, Marr, impossible, combining, malleable, sometimes, children |

## T03241

**Frana Shimi** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Frana_Shimi.lua)

NPC candidates 214063

**Inputs** · hail / need them

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Frana_Shimi.lua#L4) Were, schematics, attention, blankness, finished, shackles · question |
| event\_say · 6 | e.message:findi("need them") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Frana_Shimi.lua#L7) Fine, Zeks, Rallos, considered, finally, mention, release, desire • SummonCursorItem Advanced Glazeworking #18636 |

## T03242

**Gindan Blademaster** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Gindan_Blademaster.lua)

NPC candidates 214031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | NPC.SpawnPointID == 0 | set\_timer "depop", 360000 |
| event\_timer · 10>12>13 | e.timer == "checkhp" → NPC.HPRatio \< 50 → math.random(100) \< 25 | stop\_timer e.timer |
| event\_timer · 10>12>15 | e.timer == "checkhp" → NPC.HPRatio \< 50 → otherwise | spawn2 Gindan\_Blademaster · 214031, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • spawn2 Gindan\_Blademaster · 214031, 0, 0, NPC.X, NPC.Y - 10, NPC.Z, 0 • depop\_with\_timer |
| event\_timer · 22 | e.timer == "depop" | depop |
| event\_combat · 28>30 | e.joined → NPC.SpawnPointID \> 0 | set\_timer "checkhp", 5000 |
| event\_combat · 33 | otherwise | stop\_timer "checkhp" |

## T03243

**Gindan Darkblade** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Gindan_Darkblade.lua)

NPC candidates 214032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | NPC.SpawnPointID == 0 | set\_timer "depop", 360000 |
| event\_timer · 10>12>13 | e.timer == "checkhp" → NPC.HPRatio \< 50 → math.random(100) \< 25 | stop\_timer e.timer |
| event\_timer · 10>12>15 | e.timer == "checkhp" → NPC.HPRatio \< 50 → otherwise | spawn2 Gindan\_Darkblade · 214032, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • spawn2 Gindan\_Darkblade · 214032, 0, 0, NPC.X, NPC.Y - 10, NPC.Z, 0 • depop\_with\_timer |
| event\_timer · 22 | e.timer == "depop" | depop |
| event\_combat · 28>30 | e.joined → NPC.SpawnPointID \> 0 | set\_timer "checkhp", 5000 |
| event\_combat · 33 | otherwise | stop\_timer "checkhp" |

## T03244

**Gindan Flayer** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Gindan_Flayer.lua)

NPC candidates 214084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 2 | NPC.SpawnPointID == 0 | set\_timer "depop", 360000 |
| event\_timer · 10>12>13 | e.timer == "checkhp" → NPC.HPRatio \< 50 → math.random(100) \< 25 | stop\_timer e.timer |
| event\_timer · 10>12>15 | e.timer == "checkhp" → NPC.HPRatio \< 50 → otherwise | spawn2 Gindan\_Flayer · 214084, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • spawn2 Gindan\_Flayer · 214084, 0, 0, NPC.X, NPC.Y - 10, NPC.Z, 0 • depop\_with\_timer |
| event\_timer · 22 | e.timer == "depop" | depop |
| event\_combat · 28>30 | e.joined → NPC.SpawnPointID \> 0 | set\_timer "checkhp", 5000 |
| event\_combat · 28>36>39>43>47 | e.joined → NPC.Z \> 156 and NPC.X \> 0 → t and t.valid and t.Z \< 100 and t.X \< 600 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(id) → t:IsClient() | MovePC 214, mob.X, mob.Y, mob.Z, 0 |
| event\_signal · 62 | e.signal == NPC.ID | set\_timer "checkhp", 5000 • stop\_timer "depop" |

## T03245

**Giwin Mirakon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Giwin_Mirakon.lua)

NPC candidates 214014

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>7 | e.message:findi("hail") → zeks \> 1 | [L8 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Giwin_Mirakon.lua#L8) Giwin, Mirakon, Zeks, Press, challenge, quarters, arrival, minions, retired · directions, greeting |
| event\_say · 5>9 | e.message:findi("hail") → otherwise | [L10 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Giwin_Mirakon.lua#L10) Giwin, Mirakon, Warrior, Rallos, Maybe, angry, leave, tells, talk · standing, question |
| event\_trade · 23 | itemInst and itemInst.valid | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Giwin_Mirakon.lua#L26) thanks · gratitude · variable |
| event\_trade · 23>28 | itemInst and itemInst.valid → item:NoDrop() == 255 and NPC:CountLoot() \< 30 | RemoveItem variable itemInst.ID • AddItem variable itemInst.ID · itemInst.Charges, true |

## T03246

**Glykus Helmir** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Glykus_Helmir.lua)

NPC candidates 214053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| EvolveBoar · 17>21>36 | entityId and entityId \> 0 → mob and mob.valid → newType | spawn2 newType, 0, 0, mob.X, mob.Y, mob.Z, mob.Heading • Depop |
| DepopBoars · 67>69>72 | npc.valid → typeId == ENRAGED\_TYPE or typeId == FIERCE\_TYPE or typeId == GREATER\_TYPE or typeId == ENCHANTED\_TYPE → npc.HP \> 0 | Depop |
| event\_combat · 81 | e.joined | [L85 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Glykus_Helmir.lua#L85) Glykus, Helmir, Zek, Grow, battle, carved, enfuse, blows, power • GetBoarIDs GetBoarIDs • set\_timer "evolve", 59000 • set\_timer "respawn", 6000 |
| event\_combat · 86 | otherwise | stop\_timer "respawn" • set\_timer "poof", 90000 |
| event\_timer · 94>106 | e.timer == "evolve" → not spawn.NPC.valid | SetTimer 1200000 |
| event\_timer · 94>111>114 | e.timer == "evolve" → entityId \> 0 → mob and mob.valid | EvolveBoar EvolveBoar spawnId |
| event\_timer · 94>125>127 | e.timer == "evolve" → npc.valid → typeId == FLEDGLING\_TYPE or typeId == ENRAGED\_TYPE or typeId == FIERCE\_TYPE or typeId == GREATER\_TYPE or typeId == ENCHANTED\_TYPE | MoveTo NPC.X, NPC.Y, NPC.Z, -1, true |
| event\_timer · 94>135 | e.timer == "evolve" → not NPC:IsEngaged() | stop\_timer e.timer |
| event\_timer · 139>148>151 | e.timer == "respawn" → entityId \> 0 → not mob or not mob.valid | SetTimer 1 |
| event\_timer · 139>155 | e.timer == "respawn" → otherwise | SetTimer 1 |
| event\_timer · 160 | e.timer == "poof" | stop\_timer e.timer |
| event\_timer · 160>163 | e.timer == "poof" → not NPC:IsEngaged() | DepopBoars DepopBoars |
| event\_signal · 170 | e.signal == 1 | GetBoarIDs GetBoarIDs |
| event\_death\_complete · - | — | DepopBoars DepopBoars |

## T03247

**Huge spikes** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Huge_spikes.lua)

NPC candidates 214107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Huge_spikes.lua#L3) angrily, explode, walls • depop\_with\_timer |

## T03254

**player** · dialogue, shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 16>18 | id == 2 or id == 3 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214316) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214317) | MovePC 214, 279, 182, 5, 128\*2 |
| event\_click\_door · 16>26 | id == 2 or id == 3 → otherwise | [L27 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/player.lua#L27) magical, forces, doors, held, shut |
| event\_click\_door · 30>32 | id == 4 or id == 5 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214026) | MovePC 214, 279, 182, 5, 128\*2 |
| event\_click\_door · 30>38 | id == 4 or id == 5 → otherwise | [L39 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/player.lua#L39) magical, forces, doors, held, shut |
| event\_click\_door · 42>45 | id == 24 → rz and rz.valid and rz:IsEngaged() | MovePC 214, rz.X, rz.Y, rz.Z, rz.Heading\*2 |
| event\_click\_door · 42 | id == 24 | MovePC 203, -4, -191, -628, 149 |
| event\_click\_door · 52 | id == 25 and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214053) | MovePC 203, -4, -191, -628, 149 |
| event\_click\_door · 55 | id == 26 and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214054) | MovePC 203, -4, -191, -628, 149 |

## T03253

**Rallos** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/encounters/Rallos.lua)

NPC candidates 214104, 214052, 214056, 214057, 214313, 214320, 214311, 214289, 214312, 214288, 214287

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ControllerTimerEvent · 58 | e.timer == "wraiths" | SpawnPitWave SpawnPitWave |
| ControllerTimerEvent · 61 | e.timer == "respawn" | RespawnArena RespawnArena |
| ControllerTimerEvent · 64>75>80 | e.timer == "poofadds" → roomSpawns\[i\] → not mob:IsEngaged() | Depop |
| ControllerTimerEvent · 64>88 | e.timer == "poofadds" → #roomSpawns == 0 | stop\_timer e.timer |
| ControllerTimerEvent · 95>97>99 | e.timer == "doors" → phase == 0 and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(UNTARGETABLE\_TYPE) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(BERIK\_TYPE) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(GRUNHORK\_TYPE) | [L104 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/encounters/Rallos.lua#L104) Drunder, Warlord, fortress', strangely, rumble, shakes, grows • unique\_spawn Tallon\_Zek · TALLON\_TYPE, 31, 0, 621, -560, 158, 192 • unique\_spawn Vallon\_Zek · VALLON\_TYPE, 30, 0, 594, 581, 158, 192 • CheckFloorSpawns CheckFloorSpawns |
| ControllerTimerEvent · 115>117>118 | e.timer == "brothers\_killed" → phase == 1 and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(UNTARGETABLE\_TYPE) → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(VALLON\_TYPE) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TALLON\_TYPE) | [L122 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/encounters/Rallos.lua#L122) Drunder, Terror, struggle, footing, rumbles, inside, tremor • unique\_spawn Rallos\_Zek · RALLOS\_ZEK\_TYPE, 0, 0, mob.X, mob.Y, mob.Z, mob.Heading • depop\_with\_timer UNTARGETABLE\_TYPE |
| ControllerTimerEvent · 115 | e.timer == "brothers\_killed" | CheckFloorSpawns CheckFloorSpawns |
| ControllerTimerEvent · 132>134 | e.timer == "brothers\_depop" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(TALLON\_TYPE) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(VALLON\_TYPE) | signal General\_Invisible\_Man · CONTROLLER\_TYPE, 4 • RespawnDoorGuards RespawnDoorGuards |
| ControllerTimerEvent · - | — | stop\_timer e.timer |
| ControllerSignalEvent · 147 | e.signal == 1 | spawn2 A\_Decorin\_Elite · ELITE\_TYPE, 0, 0, 1060, 581, 124, 192 • spawn2 A\_Decorin\_Elite · ELITE\_TYPE, 0, 0, 1060, -560, 124, 192 |
| ControllerSignalEvent · 151 | e.signal == 2 | set\_timer "wraiths", 10000 |
| ControllerSignalEvent · 154 | e.signal == 3 | set\_timer "respawn", 1800000 |
| ControllerSignalEvent · 157 | e.signal == 4 | set\_timer "poofadds", 60000 |
| ControllerSignalEvent · 160 | e.signal == 5 | set\_timer "doors", 3000 |
| ControllerSignalEvent · 163 | e.signal == 6 | set\_timer "brothers\_killed", 3000 |
| ControllerSignalEvent · 166 | e.signal == 7 | set\_timer "brothers\_depop", 3000 |
| DoorGuardDeathEvent · - | — | signal General\_Invisible\_Man · CONTROLLER\_TYPE, 5 |
| BrotherDeathEvent · - | — | signal General\_Invisible\_Man · CONTROLLER\_TYPE, 6 |
| SpawnRoomAdd · - | — | spawn2 t, 0, 0, x, y, 178, h |
| VallonWaypointArrive · 193 | e.wp == 3 | SpawnRoomAdd SpawnRoomAdd t, x\[i\], y, h • signal Gindan\_Flayer · 214084, mob.ID |
| TallonWaypointArrive · 207 | e.wp == 3 | SpawnRoomAdd SpawnRoomAdd t, x\[i\], y, h |
| BrotherSpawnEvent · - | — | set\_timer "depop", 1200000 |
| BrotherSpawnEvent · - | — | set\_timer "bounds", 5000 |
| BrotherSpawnEvent · - | — | set\_next\_hp\_event 50 |
| BrotherTimerEvent · 243 | e.timer == "depop" | signal General\_Invisible\_Man · CONTROLLER\_TYPE, 7 • depop |
| VallonHPEvent · 250 | e.hp\_event == 50 | spawn2 Vallon\_Zek · VALLON\_SPAWN\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 Vallon\_Zek · VALLON\_SPAWN\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • CheckFloorSpawns CheckFloorSpawns |
| RallosSpawnEvent · - | — | set\_timer "depop", 1170000 |
| RallosSpawnEvent · - | — | set\_timer "bounds", 6000 |
| RallosSpawnEvent · - | — | set\_next\_hp\_event 98 |
| RallosCombatEvent · 283 | e.joined | set\_timer "elites", 20000 |
| RallosCombatEvent · 283>285 | e.joined → NPC.HPRatio \> 98 | set\_next\_hp\_event 98 |
| RallosCombatEvent · 288 | otherwise | stop\_timer "elites" |
| RallosTimerEvent · 296>297>299>301 | e.timer == "bounds" → NPC.Z \< 115 → NPC:IsEngaged() → target and target.valid | [L302 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/encounters/Rallos.lua#L302) Rallos, foolishness, causing, mortals, warlord, begins • CastSpell 982, target.ID |
| RallosTimerEvent · 296>297 | e.timer == "bounds" → NPC.Z \< 115 | CastSpell 3230, NPC.ID |
| RallosTimerEvent · 312 | e.timer == "elites" | set\_timer e.timer, 50000 • signal General\_Invisible\_Man · CONTROLLER\_TYPE, 1 |
| RallosTimerEvent · 316 | e.timer == "depop" | signal General\_Invisible\_Man · CONTROLLER\_TYPE, 4 • RespawnDoorGuards RespawnDoorGuards • RespawnArena RespawnArena • depop |
| RallosHPEvent · 326 | e.hp\_event == 98 | set\_next\_hp\_event 75 • CheckFloorSpawns CheckFloorSpawns |
| RallosHPEvent · 331 | e.hp\_event == 75 | set\_next\_hp\_event 50 • DespawnArena DespawnArena • CheckFloorSpawns CheckFloorSpawns |
| RallosHPEvent · 336 | e.hp\_event == 50 | [L337 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/encounters/Rallos.lua#L337) Rallos, Zek, platform, against, sending, shivers, across • unique\_spawn Rallos\_Zek\_the\_Warlord · WARLORD\_TYPE, 0, 0, 705, 0, -290, 0 • signal General\_Invisible\_Man · CONTROLLER\_TYPE, 4 • depop |
| DespawnArena · - | — | [L351 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/encounters/Rallos.lua#L351) Drunder, creatures, impending, across, echoes, arena · conflict |
| WarlordSpawnEvent · - | — | set\_timer "depop", 1200000 |
| WarlordSpawnEvent · - | — | set\_timer "bounds", 6000 |
| WarlordCombatEvent · 377 | e.joined | set\_timer "twitch", 55000 • stop\_timer "checkhp" |
| WarlordCombatEvent · 381 | otherwise | stop\_timer "twitch" |
| WarlordCombatEvent · 381>385 | otherwise → NPC.HPRatio \< 99 | set\_timer "checkhp", 3000 |
| WarlordTimerEvent · 393>394>396>398 | e.timer == "bounds" → NPC.X \> 940 or NPC.X \< 439 or NPC.Y \< -400 or NPC.Y \> 410 or NPC.Z \> -250 → NPC:IsEngaged() → target and target.valid | [L399 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/encounters/Rallos.lua#L399) Rallos, foolishness, causing, mortals, warlord, begins • CastSpell 982, target.ID |
| WarlordTimerEvent · 393>394 | e.timer == "bounds" → NPC.X \> 940 or NPC.X \< 439 or NPC.Y \< -400 or NPC.Y \> 410 or NPC.Z \> -250 | CastSpell 3230, NPC.ID |
| WarlordTimerEvent · 409>410 | e.timer == "checkhp" → NPC.HP == NPC.MaxHP | stop\_timer e.timer • depop\_all BOAR\_TYPE • depop\_all WRAITH\_TYPE |
| WarlordTimerEvent · 416 | e.timer == "twitch" | [L417 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/encounters/Rallos.lua#L417) Warlord, corpses, grounds, across, brings, twitch • signal General\_Invisible\_Man · CONTROLLER\_TYPE, 2 |
| WarlordTimerEvent · 420 | e.timer == "depop" | RespawnArena RespawnArena • RespawnDoorGuards RespawnDoorGuards • depop |
| WarlordDeathEvent · - | — | spawn2 A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| WarlordDeathEvent · - | — | signal A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, e.killer.ID |
| WarlordDeathEvent · - | — | RespawnDoorGuards RespawnDoorGuards |
| WarlordDeathEvent · - | — | signal General\_Invisible\_Man · CONTROLLER\_TYPE, 3 |
| WarlordHateListEvent · 438>449 | e.joined and player:IsClient() → not raid.valid or raid:RaidCount() \< 20 | MovePC 202, 1008, -44, 390, 0 |
| WarlordHateListEvent · 438>453 | e.joined and player:IsClient() → raidID ~= 0 and raidID ~= id | MovePC 202, 1008, -44, 390, 0 |
| EliteSpawnEvent · - | — | set\_timer "depop", 1200000 |
| EliteSpawnEvent · - | — | set\_timer "aggro", 10000 |
| EliteSpawnEvent · - | — | set\_timer "check", 10000 |
| EliteTimerEvent · 471 | e.timer == "aggro" | stop\_timer e.timer |
| EliteTimerEvent · 471>479 | e.timer == "aggro" → rz and rz.valid | MoveTo rz.X, rz.Y, rz.Z, -1, true |
| EliteTimerEvent · 471>479>485 | e.timer == "aggro" → rz and rz.valid → t and t.valid | AddToHateList t, 20 |
| EliteTimerEvent · 500 | e.timer == "depop" | depop |
| SpawnPitWave · - | — | spawn2 A\_Chaos\_Boar · BOAR\_TYPE, 0, 0, 705, 0, -290, 0 |
| SpawnPitWave · 528>530 | npc.valid → typesMap\[npc.NPCTypeID\] | spawn2 A\_Chaos\_Wraith · WRAITH\_TYPE, 0, 0, npc.X, npc.Y, npc.Z+5, math.random(1, 255) • Depop true |
| PitAddSpawnEvent · - | — | set\_timer "depop", 600000 |
| PitAddSpawnEvent · - | — | set\_timer "move", 10 |
| PitAddSpawnEvent · - | — | set\_timer "bounds", 6000 |
| PitAddTimerEvent · 549 | e.timer == "move" and not NPC:IsEngaged() | set\_timer e.timer, 6000 |
| PitAddTimerEvent · 549>553 | e.timer == "move" and not NPC:IsEngaged() → rz and rz.valid | MoveTo rz.X, rz.Y, rz.Z, -1, true |
| PitAddTimerEvent · 557>559 | e.timer == "bounds" → NPC.X \> 940 or NPC.X \< 439 or NPC.Y \< -400 or NPC.Y \> 410 or NPC.Z \> -250 | CastSpell 3230, NPC.ID • set\_timer "move", 10 |
| PitAddTimerEvent · 567 | e.timer == "depop" | depop |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer CONTROLLER\_TYPE ControllerTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.signal CONTROLLER\_TYPE ControllerSignalEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn UNTARGETABLE\_TYPE UntargetableSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.death\_complete BERIK\_TYPE DoorGuardDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.death\_complete GRUNHORK\_TYPE DoorGuardDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.death\_complete TALLON\_TYPE BrotherDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.death\_complete VALLON\_TYPE BrotherDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn TALLON\_TYPE BrotherSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer TALLON\_TYPE BrotherTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat TALLON\_TYPE DepopCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn VALLON\_TYPE BrotherSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer VALLON\_TYPE BrotherTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat VALLON\_TYPE DepopCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.hp VALLON\_TYPE VallonHPEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.waypoint\_arrive TALLON\_TYPE TallonWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.waypoint\_arrive VALLON\_TYPE VallonWaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn RALLOS\_ZEK\_TYPE RallosSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer RALLOS\_ZEK\_TYPE RallosTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat RALLOS\_ZEK\_TYPE RallosCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.hp RALLOS\_ZEK\_TYPE RallosHPEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn ELITE\_TYPE EliteSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer ELITE\_TYPE EliteTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat ELITE\_TYPE DepopCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn WARLORD\_TYPE WarlordSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer WARLORD\_TYPE WarlordTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat WARLORD\_TYPE WarlordCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.hate\_list WARLORD\_TYPE WarlordHateListEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.death\_complete WARLORD\_TYPE WarlordDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn WRAITH\_TYPE PitAddSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer WRAITH\_TYPE PitAddTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat WRAITH\_TYPE DepopCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.spawn BOAR\_TYPE PitAddSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.timer BOAR\_TYPE PitAddTimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "Rallos" Event.combat BOAR\_TYPE DepopCombatEvent |

## T03228

**Rallos Zek** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/%23Rallos_Zek_.lua)

NPC candidates 214052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| DepopCorpses · 22>24 | npc.valid → CORPSE\_TYPES\[npc.NPCTypeID\] | Depop true |
| event\_spawn · - | — | set\_timer "corpses", 60000 |
| event\_timer · 53>58 | e.timer == "corpses" → roll \< 60 | GetCorpse GetCorpse |
| event\_timer · 53>58>60 | e.timer == "corpses" → roll \< 60 → corpse and corpse.valid | [L61 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/%23Rallos_Zek_.lua#L61) Rallos, eternal, renewed, battle, corpse, power • spawn2 eq.ChooseRandom(214015, 214017, 214021, 214090), 29, 0, corpse.X, corpse.Y, corpse.Z, 0 • set\_timer "depop", 300000, spawn • Depop true |
| event\_timer · 53>68 | e.timer == "corpses" → roll \< 85 | GetCorpse GetCorpse |
| event\_timer · 53>68>70 | e.timer == "corpses" → roll \< 85 → corpse and corpse.valid | [L71 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/%23Rallos_Zek_.lua#L71) Zek, lacking, corpse, found, power, rent • spawn2 A\_tortured\_soul · 214078, 29, 0, corpse.X, corpse.Y, corpse.Z, 0 • set\_timer "depop", 300000, spawn • Depop true |
| event\_timer · 53>77 | e.timer == "corpses" → otherwise | GetWraith GetWraith • DepopCorpses DepopCorpses |
| event\_timer · 53>77>79 | e.timer == "corpses" → otherwise → corpse and corpse.valid | [L80 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/%23Rallos_Zek_.lua#L80) War, Wraith, Zek, judgement, consumes, asunder, begins, bodies |
| event\_timer · 53 | e.timer == "corpses" | set\_timer e.timer, math.random(15, 180) \* 1000 |

## T03255

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Rallos" |

## T03248

**Stampede Controller** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Stampede_Controller.lua)

NPC candidates 214327

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnBoars · 38 | j == 4 | spawn2 #a\_Stampeding\_Piglet · PIGLET\_TYPE, 0, 0, x, y, z, 0 |
| SpawnBoars · 44 | otherwise | spawn2 eq.ChooseRandom(BOAR1\_TYPE, BOAR2\_TYPE), 0, 0, x, y, z, 0 |
| event\_spawn · - | — | set\_timer "stamp", math.random(40, 120) \* 60000 |
| event\_timer · 68 | e.timer == "stamp" | set\_timer "stamp", math.random(40, 120) \* 60000 |
| event\_timer · 68>71 | e.timer == "stamp" → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(214312) | [L72 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Stampede_Controller.lua#L72) pounding, hooves, hear • set\_timer "spawn", 15000 |
| event\_timer · 76 | e.timer == "spawn" | stop\_timer e.timer • SpawnBoars SpawnBoars |

## T03249

**Tagrin Maldric** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/Tagrin_Maldric.lua)

NPC candidates 214054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnBlades · - | — | spawn2 typ, 0, 0, loc\[1\], loc\[2\], loc\[3\], 0 |
| SpawnBlades · 42 | tar and tar.valid | AddToHateList tar, 20 |
| AggroBlades · 56>61 | npc.valid and (npc.NPCTypeID == BLADE\_TYPE1 or npc.NPCTypeID == BLADE\_TYPE2) → tar and tar.valid | AddToHateList tar, 20 |
| event\_combat · 73 | e.joined | set\_timer "tick", 6000 • AggroBlades AggroBlades NPC |
| event\_combat · 76 | otherwise | stop\_timer "tick" |
| event\_timer · 83>85 | e.timer == "tick" → NPC.Y \< 1685 | CastSpell 3230, NPC.ID |
| event\_timer · 83 | e.timer == "tick" | CountBlades CountBlades |
| event\_timer · 83>93 | e.timer == "tick" → blades \< 3 | SpawnBlades SpawnBlades 3 - blades, NPC |
| event\_timer · 83>95 | e.timer == "tick" → blades \< 5 | SpawnBlades SpawnBlades 1, NPC |

## T03229

**Tallon Zek** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214026.lua)

NPC candidates 214026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | signal A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, e.killer.ID |
| event\_combat · 15 | e.joined | set\_timer "shadowstep", 20000 |
| event\_timer · 22>24 | e.timer == "shadowstep" → not NPC:IsEngaged() | stop\_timer e.timer |
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | signal A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, e.killer.ID |

## T03230

**Vallon Zek** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214316.lua)

NPC candidates 214316

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_hp · 9>19 | e.hp\_event == 50 → i == rng | spawn2 Vallon\_Zek · 214317, 0, 0, x, y, 204.5, 64 |
| event\_hp · 9>21 | e.hp\_event == 50 → otherwise | spawn2 eq.ChooseRandom(214318, 214319), 0, 0, x, y, 204.5, 64 |
| event\_hp · 9 | e.hp\_event == 50 | [L27 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214316.lua#L27) figures, shadows, fades, shape, five • signal Vallon\_Zek · 214317, 1 • depop\_with\_timer |
| event\_combat · 33 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 35 | otherwise | stop\_timer "bounds" |

## T03231

**Vallon Zek** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214317.lua)

NPC candidates 214317

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_hp · 18>30 | e.hp\_event == 50 → i == rng | spawn2 Vallon\_Zek · 214317, 0, 0, x, y, 204.5, 64 |
| event\_hp · 18>32 | e.hp\_event == 50 → otherwise | spawn2 eq.ChooseRandom(214318, 214319), 0, 0, x, y, 204.5, 64 |
| event\_hp · 18 | e.hp\_event == 50 | [L38 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214317.lua#L38) figures, shadows, fades, shape, five • signal Vallon\_Zek · 214317, wave + 1 • depop |
| event\_combat · 44 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 47 | otherwise | stop\_timer "bounds" |
| event\_timer · 55 | e.timer == "depop" | depop |
| event\_death\_complete · - | — | spawn2 A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | signal A\_Planar\_Projection · PLANAR\_PROJECTION\_TYPE, e.killer.ID |

## T03232

**Vallon Zek** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214318.lua)

NPC candidates 214318

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_combat · 8 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 11 | otherwise | stop\_timer "bounds" |
| event\_timer · 19 | e.timer == "depop" | depop |

## T03233

**Vallon Zek** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/214319.lua)

NPC candidates 214319

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_combat · 8 | e.joined | set\_timer "bounds", 6000 |
| event\_combat · 11 | otherwise | stop\_timer "bounds" |
| event\_timer · 19 | e.timer == "depop" | depop |

## T03250

**War Forge Assistant** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/potactics/War_Forge_Assistant.lua)

NPC candidates 214058

See the source for control flow or shared behavior.

