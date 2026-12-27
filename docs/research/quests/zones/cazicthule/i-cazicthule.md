# Accursed Temple of CazicThule · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[48030](#i00804) · [48057](#i00807) · [a boiling ooze](#i00797) · [a bubbling ooze](#i00798) · [a horror construct](#i00819) · [a lifestealer mosquito](#i00820) · [a living void](#i00821) · [a sickly mosquito](#i00822) · [a swirling ooze](#i00799) · [a Tae Ew defender](#i00806) · [a Tae Ew disciple](#i00803) · [a Tae Ew Justicar](#i00794) · [a Tae Ew proselyte](#i00802) · [a Tae Ew warrior](#i00808) · [a Thul Tae Ew bloodcaller](#i00812) · [a Thul Tae Ew defender](#i00813) · [a Thul Tae Ew fanatic](#i00814) · [a Thul Tae Ew High Priest](#i00795) · [a Thul Tae Ew judicator](#i00815) · [a Thul Tae Ew justicar](#i00816) · [a Thul Tae Ew protector](#i00817) · [a Thul Tae Ew Tracker](#i00796) · [a Thul Tae Ew Warder](#i00811) · [a Thul Tae Ew zealot](#i00818) · [an acidic mass](#i00800) · [an unstable rift](#i00801) · [Avatar of Dread](#i00786) · [Avatar of Fear](#i00787) · [Avatar of Fright](#i00788) · [Avatar of Terror](#i00789) · [Gimlik Cogboggle](#i00805) · [Gimlik Cogboggle](#i00809) · [Gimlik Cogboggle](#i00810) · [Guard Khataruss](#i00790) · [Guard Scithiss](#i00791) · [Guard Thrasciss](#i00792) · [Ikpug Giblod](#i00793) · [trap def](#i00823) · [trap disc](#i00824) · [trap pros](#i00825) · [trap war](#i00826)

## I00804

**48030** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48030.lua)

Empty file. No dialogue inferred.

## I00807

**48057** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48057.lua)

Empty file. No dialogue inferred.

## I00797

**a boiling ooze** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523a_boiling_ooze.lua)

Empty file. No dialogue inferred.

## I00798

**a bubbling ooze** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523a_bubbling_ooze.lua)

Empty file. No dialogue inferred.

## I00819

**a horror construct** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_horror_construct.lua)

NPC candidates 48214

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 1800 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00820

**a lifestealer mosquito** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_lifestealer_mosquito.lua)

NPC candidates 48003, 48068, 48065, 48000, 48112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_aggro · 5 | math.random(2) == 1 | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_lifestealer_mosquito.lua#L6) attacks, hovers, moment |
| event\_aggro · 7 | otherwise | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_lifestealer_mosquito.lua#L8) horrific, towards, buzzes, speed |
| event\_death\_complete · 13 | math.random(2) == 1 | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_lifestealer_mosquito.lua#L14) explodes, plasma, blood, fine, mist · conflict |
| event\_death\_complete · 15 | otherwise | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_lifestealer_mosquito.lua#L16) begins, ground, blood, large, form · conflict |

## I00821

**a living void** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_living_void.lua)

NPC candidates 48043, 48095

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Phobonomicon of Thul Tae Ew #8720 | spawn2 a\_horror\_construct · 48214, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00822

**a sickly mosquito** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_sickly_mosquito.lua)

NPC candidates 48231

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_next\_hp\_event 25 |
| callback 13 · 10>11>14>15>17 | e.timer == "check" → math.random(4) == 1 → ent:IsClient() → ent:CastToMob().Class == Class.RANGER and damage \> 0 → currclient:GetItemIDAt(Slot.Primary) == 62646 | SummonItem ? #62642 • depop\_with\_timer |
| event\_hp · - | — | set\_timer "check", 15 \* 1000 |
| event\_death · - | — | CastSpell 5688, NPC.HateRandom.ID |

## I00799

**a swirling ooze** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523a_swirling_ooze.lua)

Empty file. No dialogue inferred.

## I00806

**a Tae Ew defender** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48047.lua)

NPC candidates 48047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 60 \* 10 \* 1000 |
| event\_timer · - | — | depop |

## I00803

**a Tae Ew disciple** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48026.lua)

NPC candidates 48026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 60 \* 10 \* 1000 |
| event\_timer · - | — | depop |

## I00794

**a Tae Ew Justicar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523a_Tae_Ew_Justicar.lua)

Empty file. No dialogue inferred.

## I00802

**a Tae Ew proselyte** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48007.lua)

NPC candidates 48007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 60 \* 10 \* 1000 |
| event\_timer · - | — | depop |

## I00808

**a Tae Ew warrior** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48076.lua)

NPC candidates 48076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 60 \* 10 \* 1000 |
| event\_timer · - | — | depop |

## I00812

**a Thul Tae Ew bloodcaller** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_Thul_Tae_Ew_bloodcaller.lua)

Empty file. No dialogue inferred.

## I00813

**a Thul Tae Ew defender** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_Thul_Tae_Ew_defender.lua)

Empty file. No dialogue inferred.

## I00814

**a Thul Tae Ew fanatic** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_Thul_Tae_Ew_fanatic.lua)

Empty file. No dialogue inferred.

## I00795

**a Thul Tae Ew High Priest** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523a_Thul_Tae_Ew_High_Priest.lua)

NPC candidates 48041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Tahia\_Felwah · 48057, 1, 5 |
| spawn\_guards · 13 | not Khataruss.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • unique\_spawn #Guard\_Khataruss · 48250, 0, 0, 595, 960, -84, 0 |
| spawn\_guards · 17 | not Thrasciss.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • unique\_spawn #Guard\_Thrasciss · 48249, 0, 0, 595, 932, -65, 0 |
| spawn\_guards · 21 | not Scithiss.valid | MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • unique\_spawn #Guard\_Scithiss · 48251, 0, 0, 595, 916, -60, 0 |
| event\_spawn · - | — | unique\_spawn Tahia\_Felwah · 48057, 0, 0, 589, 1071, -93, 0 |
| event\_spawn · - | — | spawn2 #a\_Tae\_Ew\_Justicar · 48029, 0, 0, 587, 1055, -94, 0 |
| event\_spawn · - | — | spawn2 #a\_Tae\_Ew\_Justicar · 48029, 0, 0, 550, 1090, -94, 130 |
| event\_spawn · - | — | spawn2 #a\_Tae\_Ew\_Justicar · 48029, 0, 0, 587, 1128, -94, 254 |
| event\_spawn · - | — | spawn2 #a\_Tae\_Ew\_Justicar · 48029, 0, 0, 625, 1090, -94, 388 |
| event\_spawn · - | — | spawn2 a\_Thul\_Tae\_Ew\_Warder · 48099, 0, 0, 539, 972, -38, 390 |
| event\_spawn · - | — | spawn2 a\_Thul\_Tae\_Ew\_Warder · 48099, 0, 0, 483, 904, -10, 257 |
| event\_spawn · - | — | spawn2 a\_Thul\_Tae\_Ew\_Warder · 48099, 0, 0, 484, 927, -10, 257 |
| event\_spawn · - | — | spawn2 a\_Thul\_Tae\_Ew\_Warder · 48099, 0, 0, 539, 1024, -38, 259 |
| event\_combat · 39 | e.joined | set\_timer "guards", 1000 |
| event\_combat · 41 | otherwise | stop\_timer "guards" |
| event\_timer · 47 | e.timer == "guards" | spawn\_guards spawn\_guards e • stop\_timer "guards" |

## I00815

**a Thul Tae Ew judicator** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_Thul_Tae_Ew_judicator.lua)

Empty file. No dialogue inferred.

## I00816

**a Thul Tae Ew justicar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_Thul_Tae_Ew_justicar.lua)

Empty file. No dialogue inferred.

## I00817

**a Thul Tae Ew protector** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_Thul_Tae_Ew_protector.lua)

Empty file. No dialogue inferred.

## I00796

**a Thul Tae Ew Tracker** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523a_Thul_Tae_Ew_Tracker.lua)

Empty file. No dialogue inferred.

## I00811

**a Thul Tae Ew Warder** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_Thul_Tae_Ew_Warder.lua)

NPC candidates 48099, 48045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 10, ex + 10, ey - 10, ey + 10, ez - 1, ez + 10 |
| event\_enter · - | — | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_Thul_Tae_Ew_Warder.lua#L9) Begone, intruder · standing, conflict |

## I00818

**a Thul Tae Ew zealot** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/a_Thul_Tae_Ew_zealot.lua)

Empty file. No dialogue inferred.

## I00800

**an acidic mass** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523an_acidic_mass.lua)

Empty file. No dialogue inferred.

## I00801

**an unstable rift** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523an_unstable_rift.lua)

Empty file. No dialogue inferred.

## I00786

**Avatar of Dread** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Avatar_of_Dread.lua)

Empty file. No dialogue inferred.

## I00787

**Avatar of Fear** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Avatar_of_Fear.lua)

NPC candidates 48238

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L15 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Avatar_of_Fear.lua#L15) Avatar, Fear, Minions, Cazic, Thule, cleansing, defiled, assist, shouts, summon |
| event\_waypoint\_arrive · 21>23 | e.wp == 5 → wave == 5 | [L24 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Avatar_of_Fear.lua#L24) Avatar, Fear, fearful, shouts, abyss, dread, forth • unique\_spawn #Avatar\_of\_Dread · 48237, 0, 0, 625, 1090, -94, 388 • SpawnWave SpawnWave |
| event\_waypoint\_arrive · 21>28 | e.wp == 5 → wave == 10 | [L29 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Avatar_of_Fear.lua#L29) Avatar, Fear, fearful, fright, shouts, abyss, forth • unique\_spawn #Avatar\_of\_Fright · 48239, 0, 0, 587, 1128, -94, 254 • SpawnWave SpawnWave |
| event\_waypoint\_arrive · 21>33 | e.wp == 5 → wave == 15 | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Avatar_of_Fear.lua#L34) Avatar, Fear, fearful, shouts, terror, abyss, forth • unique\_spawn #Avatar\_of\_Terror · 48240, 0, 0, 550, 1090, -94, 126 • SpawnWave SpawnWave |
| event\_waypoint\_arrive · 21>38 | e.wp == 5 → wave == 20 | signal #Avatar\_of\_Dread · 48237, 1 • SpawnWave SpawnWave |
| event\_waypoint\_arrive · 21>41 | e.wp == 5 → wave == 22 | signal #Avatar\_of\_Fright · 48239, 1 • SpawnWave SpawnWave |
| event\_waypoint\_arrive · 21>44 | e.wp == 5 → wave == 24 | signal #Avatar\_of\_Terror · 48240, 1 • SpawnWave SpawnWave |
| event\_waypoint\_arrive · 21>52 | e.wp == 5 → otherwise | [L53 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Avatar_of_Fear.lua#L53) Avatar, Fear, faceless, command, minions, shouts, arise • SpawnWave SpawnWave |
| SpawnWave · 63 | roll \<= 12 | spawn2 #a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 547, 1135, -93, 128 • spawn2 #a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 630, 1090, -93, 128 • spawn2 #a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 630, 1135, -93, 128 • spawn2 #a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 590, 1150, -93, 128 • spawn2 #a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 530, 1090, -93, 128 • spawn2 #a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 630, 1050, -93, 128 • spawn2 #a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 547, 1050, -93, 128 • spawn2 #a\_Spinechill\_Spider · SPINECHILLER\_TYPE, 0, 0, 590, 1035, -93, 128 |
| SpawnWave · 72 | roll \<= 23 | spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 566, 1088, -93, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 587, 1114, -93, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 608, 1091, -93, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 590, 1092, -97, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 588, 1067, -93, 128 |
| SpawnWave · 78 | roll \<= 34 | spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 608, 1090, -92, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 565, 1090, -92, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 600, 1107, -92, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 580, 1073, -92, 128 • spawn2 a\_Tentacle\_Terror · TENTACLE\_TYPE, 0, 0, 600, 1073, -92, 128 |
| SpawnWave · 84 | roll \<= 52 | spawn2 #a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 623, 1130, -93, 128 • spawn2 #a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 590, 1130, -93, 128 • spawn2 #a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 638, 1093, -93, 128 • spawn2 #a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 552, 1130, -93, 128 • spawn2 #a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 537, 1097, -93, 128 |
| SpawnWave · 90 | roll \<= 56 | spawn2 #a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 590, 1150, -93, 128 • spawn2 #a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 565, 1015, -93, 128 • spawn2 #a\_Shiverback · SHIVERBACK\_TYPE, 0, 0, 610, 1015, -93, 128 |
| SpawnWave · 94 | roll \<= 74 | spawn2 #Amygdalan\_Knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 580, 1055, -91.7, 128 • spawn2 #Amygdalan\_Knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 595, 1055, -91.7, 128 • spawn2 #Amygdalan\_Knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 565, 1055, -91.7, 128 • spawn2 #Amygdalan\_Knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 610, 1055, -91.7, 128 |
| SpawnWave · 99 | roll \<= 78 | spawn2 #Amygdalan\_Knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 645, 1090, -93, 128 • spawn2 #Amygdalan\_Knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 540, 1090, -93, 128 • spawn2 #Amygdalan\_Knight · AMYGDALAN\_KNIGHT\_TYPE, 0, 0, 590, 1150, -93, 128 |
| SpawnWave · 103 | roll \<= 96 | spawn2 #a\_Gorgon · GORGON\_TYPE, 0, 0, 629, 1132, -93, 128 • spawn2 #a\_Gorgon · GORGON\_TYPE, 0, 0, 543, 1132, -93, 128 • spawn2 #a\_Gorgon · GORGON\_TYPE, 0, 0, 546, 1050, -93, 128 • spawn2 #a\_Gorgon · GORGON\_TYPE, 0, 0, 590, 1025, -93, 128 • spawn2 #a\_Gorgon · GORGON\_TYPE, 0, 0, 632, 1050, -93, 128 |
| SpawnWave · 109 | otherwise | spawn2 #a\_Gorgon · GORGON\_TYPE, 0, 0, 630, 1050, -93, 128 • spawn2 #a\_Gorgon · GORGON\_TYPE, 0, 0, 547, 1050, -93, 128 • spawn2 #a\_Gorgon · GORGON\_TYPE, 0, 0, 590, 1035, -93, 128 |
| event\_death\_complete · - | — | signal Tahia\_Felwah · 48030, 1 |
| event\_death\_complete · - | — | depop\_all 48253 |

## I00788

**Avatar of Fright** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Avatar_of_Fright.lua)

Empty file. No dialogue inferred.

## I00789

**Avatar of Terror** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Avatar_of_Terror.lua)

Empty file. No dialogue inferred.

## I00805

**Gimlik Cogboggle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48040.lua)

NPC candidates 48040

**Inputs** · hail / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48040.lua#L5) Gimlik, Cogboggle, opportunity, adventurer, assistance, important, complete |
| event\_say · 6 | e.message:findi("ready") | spawn2 #Gimlik\_Cogboggle · 48254, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00809

**Gimlik Cogboggle** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48254.lua)

NPC candidates 48254

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 6 | e.wp == 10 and tracker \< 1 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48254.lua#L7) Tae, beautifully, sacrificial, splendid, example, carved · conflict • set\_timer "adds", 6 \* 1000 |
| event\_waypoint\_arrive · 10 | e.wp == 26 and tracker == 1 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48254.lua#L11) continue, scribble, better, minute, paying · request • set\_timer "adds", 6 \* 1000 |
| event\_waypoint\_arrive · 14 | e.wp == 40 and tracker == 2 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48254.lua#L15) Lean, breather, against, haven't, journal, little · standing • set\_timer "adds", 6 \* 1000 |
| event\_waypoint\_arrive · 18 | e.wp == 65 and tracker == 3 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48254.lua#L19) Shheeesh, hallway, nothing, follow, moment, handy • set\_timer "adds", 6 \* 1000 |
| event\_waypoint\_arrive · 22 | e.wp == 76 and tracker == 4 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48254.lua#L23) Ack, Eat • set\_timer "adds", 6 \* 1000 • set\_timer "Named", 60 \* 1000 |
| event\_waypoint\_arrive · 27 | e.wp == 96 and tracker == 5 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48254.lua#L28) favorite, dropped, payment, chance, didn't · question • spawn2 Gimlik\_Cogboggle\_ · 48255, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_waypoint\_depart · 35 | e.wp == 10 | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48254.lua#L36) Alrighty |
| event\_waypoint\_depart · 37 | e.wp == 26 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48254.lua#L38) Alrighty |
| event\_waypoint\_depart · 39 | e.wp == 40 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48254.lua#L40) Alrighty |
| event\_waypoint\_depart · 41 | e.wp == 65 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48254.lua#L42) Alrighty |
| event\_waypoint\_depart · 43 | e.wp == 76 | [L44 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48254.lua#L44) Alrighty |
| event\_timer · 49 | e.timer == "adds" | stop\_timer "adds" |
| event\_timer · 49>52 | e.timer == "adds" → which == 1 | spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 49>54 | e.timer == "adds" → which == 2 | spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_timer · 49>57 | e.timer == "adds" → which == 3 | spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_timer · 49>61 | e.timer == "adds" → which == 4 | spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_timer · 49>66 | e.timer == "adds" → which == 5 | spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_timer · 49>72 | e.timer == "adds" → which == 6 | spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading • spawn2 eq.ChooseRandom(48195, 48234), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_timer · 80 | e.timer == "Named" | stop\_timer "Named" • spawn2 #a\_Thul\_Tae\_Ew\_Tracker · 48209, 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_spawn · - | — | start 87 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00810

**Gimlik Cogboggle** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48255.lua)

NPC candidates 48255

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Tiny Metal Quill #8723 | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/48255.lua#L9) Gimlik, returning, begins, you've, gates, quill · gratitude • SummonItem pool Cogboggle's Clockwork Contraption #8730 \| Iron Cog Earring #8728 \| Rough Steel Cog Earring #8727 \| Tiny Gear Shaped Earring #8726 \| Shiny Cog Earring #8729 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_spawn · - | — | set\_timer "depop", 600 \* 1000 |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |

## I00790

**Guard Khataruss** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Guard_Khataruss.lua)

NPC candidates 48250

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 600 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00791

**Guard Scithiss** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Guard_Scithiss.lua)

NPC candidates 48251

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 600 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00792

**Guard Thrasciss** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Guard_Thrasciss.lua)

NPC candidates 48249

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 600 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00793

**Ikpug Giblod** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/%2523Ikpug_Giblod.lua)

Empty file. No dialogue inferred.

## I00823

**trap def** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/trap_def.lua)

NPC candidates 48093

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 a\_Tae\_Ew\_defender · 48047, 0, 0, 484, 818, -10, 385 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 a\_Tae\_Ew\_defender · 48047, 0, 0, 484, 818, -10, 385 • depop\_with\_timer |

## I00824

**trap disc** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/trap_disc.lua)

NPC candidates 48097

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 a\_Tae\_Ew\_disciple · 48026, 0, 0, 119, 345, -10, 385 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 a\_Tae\_Ew\_disciple · 48026, 0, 0, 119, 345, -10, 385 • depop\_with\_timer |

## I00825

**trap pros** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/trap_pros.lua)

NPC candidates 48096

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 a\_Tae\_Ew\_proselyte · 48007, 0, 0, 115, 426, -10, 385 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 a\_Tae\_Ew\_proselyte · 48007, 0, 0, 115, 426, -10, 385 • depop\_with\_timer |

## I00826

**trap war** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cazicthule/trap_war.lua)

NPC candidates 48056

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 a\_Tae\_Ew\_warrior · 48076, 0, 0, 484, 818, -10, 385 • MoveTo NPC.X, NPC.Y, NPC.Z, 0, true • spawn2 a\_Tae\_Ew\_warrior · 48076, 0, 0, 484, 818, -10, 385 • depop\_with\_timer |

