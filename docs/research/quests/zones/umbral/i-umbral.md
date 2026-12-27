# The Umbral Plains · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a corrupted elysian elder](#i07544) · [A Dark Assassin](#i07531) · [A Dark Master](#i07532) · [a fallen soldier](#i07545) · [a gargantuan zelniak](#i07546) · [a netherbian flesheater](#i07528) · [a netherbian hive fiend](#i07529) · [a netherbian ravager](#i07530) · [a netherbian ravager](#i07547) · [A Shadowy Assassin](#i07533) · [an ancient whisperling](#i07548) · [an unearthly wail](#i07549) · [disturbed elysian remains](#i07550) · [Doomshade](#i07527) · [Fallen Sergeant](#i07534) · [Netherbian Swarmcaller](#i07535) · [Netherbian Swarmlord](#i07536) · [player](#i07551) · [Radir Fireshower](#i07537) · [remains of Vah Kerrath](#i07552) · [Shak Dathor](#i07538) · [Shak Dathor Warlord](#i07539) · [Spirit of Radir](#i07540) · [Spirit of Tawro](#i07541) · [Swarmcontroller](#i07542) · [Tawro Icequake](#i07543)

## I07544

**a corrupted elysian elder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/a_corrupted_elysian_elder.lua)

NPC candidates 176071

See the source for control flow or shared behavior.

## I07531

**A Dark Assassin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/A_Dark_Assassin.lua)

NPC candidates 176041

See the source for control flow or shared behavior.

## I07532

**A Dark Master** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/A_Dark_Master.lua)

NPC candidates 176042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(176042) and eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(176105) | [L4 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/A_Dark_Master.lua#L4) throughout, tormented, released, tortured, echoes • spawn2 #Doomshade · 176088, 0, 0, 120, -297.5, 5, 127 • depop\_with\_timer 176105 |

## I07545

**a fallen soldier** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/a_fallen_soldier.lua)

NPC candidates 176025, 176000, 176026, 176024, 176023

See the source for control flow or shared behavior.

## I07546

**a gargantuan zelniak** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/a_gargantuan_zelniak.lua)

NPC candidates 176073, 176058, 176067, 176060, 176064, 176074, 176075, 176059

See the source for control flow or shared behavior.

## I07528

**a netherbian flesheater** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/%2523a_netherbian_flesheater.lua)

NPC candidates 176068

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 600 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 600 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07529

**a netherbian hive fiend** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/%2523a_netherbian_hive_fiend.lua)

NPC candidates 176030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 600 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 600 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07530

**a netherbian ravager** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/%2523a_netherbian_ravager.lua)

NPC candidates 176032, 176054, 176117, 176029, 176028, 176031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 600 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 600 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07547

**a netherbian ravager** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/a_netherbian_ravager.lua)

NPC candidates 176032, 176054, 176029, 176028, 176031

See the source for control flow or shared behavior.

## I07533

**A Shadowy Assassin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/A_Shadowy_Assassin.lua)

NPC candidates 176091

See the source for control flow or shared behavior.

## I07548

**an ancient whisperling** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/an_ancient_whisperling.lua)

NPC candidates 176109

**Inputs** · am i worthy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "delay", 2000 |
| event\_timer · - | — | stop\_timer "delay" |
| event\_timer · - | — | set\_proximity NPC.X-45, NPC.X+45, NPC.Y-45, NPC.Y+45, -999999, 999999, true |
| event\_proximity\_say · 12 | e.message:findi("am i worthy") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/an_ancient_whisperling.lua#L13) Elysian, Vex, Thal, fleshling, releasing, freedom, rejoice, spirits |

## I07549

**an unearthly wail** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/an_unearthly_wail.lua)

NPC candidates 176105

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/an_unearthly_wail.lua#L2) Dark, Masters, unearthly, chanting, coming, begin, fills |
| event\_spawn · - | — | set\_timer "emote", 10800000 |
| event\_timer · - | — | [L7 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/an_unearthly_wail.lua#L7) Dark, Masters, unearthly, chanting, coming, begin, fills |

## I07550

**disturbed elysian remains** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/disturbed_elysian_remains.lua)

NPC candidates 176079, 176080, 176015, 176076, 176001, 176017, 176078, 176077, 176014, 176016

See the source for control flow or shared behavior.

## I07527

**Doomshade** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/%2523Doomshade.lua)

NPC candidates 176088

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 3600 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I07534

**Fallen Sergeant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/Fallen_Sergeant.lua)

NPC candidates 176027

See the source for control flow or shared behavior.

## I07535

**Netherbian Swarmcaller** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/Netherbian_Swarmcaller.lua)

Empty file. No dialogue inferred.

## I07536

**Netherbian Swarmlord** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/Netherbian_Swarmlord.lua)

NPC candidates 176093

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 600 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 600 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07551

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 3>5 | NPC.ClassName == "Shaman" and e.item.ID == 57087 → qglobals\["shaman\_epic"\] ~= nil and qglobals\["shaman\_epic"\] \>= "3" and qglobals\["shaman\_epic\_umbralchest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "shaman\_epic\_umbralchest", "1", 5, "F" |

## I07537

**Radir Fireshower** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/Radir_Fireshower.lua)

Empty file. No dialogue inferred.

## I07552

**remains of Vah Kerrath** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/remains_of_Vah_Kerrath.lua)

Empty file. No dialogue inferred.

## I07538

**Shak Dathor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/Shak_Dathor.lua)

NPC candidates 176021, 176020, 176018, 176019, 176022

See the source for control flow or shared behavior.

## I07539

**Shak Dathor Warlord** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/Shak_Dathor_Warlord.lua)

NPC candidates 176100

See the source for control flow or shared behavior.

## I07540

**Spirit of Radir** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/Spirit_of_Radir.lua)

NPC candidates 176085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 2700 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 2700 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07541

**Spirit of Tawro** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/Spirit_of_Tawro.lua)

NPC candidates 176101

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 2700 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 2700 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07542

**Swarmcontroller** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/Swarmcontroller.lua)

Empty file. No dialogue inferred.

## I07543

**Tawro Icequake** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/umbral/Tawro_Icequake.lua)

Empty file. No dialogue inferred.

