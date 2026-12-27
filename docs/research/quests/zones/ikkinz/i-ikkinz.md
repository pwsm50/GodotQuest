# ikkinz · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Altar Adherent](#i03092) · [Altar Adherent](#i03093) · [Altar Adherent](#i03094) · [Altar Adherent](#i03095) · [Altar Adherent](#i03096) · [Altar Assailant](#i03134) · [Altar Construct](#i03097) · [Altar Monument](#i03135) · [Altar Overseer](#i03136) · [Altar Sentry](#i03098) · [Altar Sentry](#i03137) · [Altar Sustainer](#i03099) · [Altar Warden](#i03100) · [Altar Warden](#i03138) · [an enthralled listener](#i03161) · [Constrained Servitor](#i03139) · [Crumbling Monolith](#i03101) · [Crumbling Monolith](#i03140) · [Crumbling Monument](#i03126) · [Curate Firetender](#i03102) · [Custodian of Righteousness](#i03141) · [Defender of Righteousness](#i03103) · [Defender of Righteousness](#i03142) · [Diabolic Destroyer](#i03143) · [Dire Illusion](#i03144) · [doorman](#i03162) · [Flesh Hunter](#i03104) · [Flesh Hunter](#i03145) · [Flesh Hunter](#i03146) · [Glorified Bolsterer](#i03127) · [Glorified Bolsterer](#i03128) · [Glorified Bolsterer](#i03129) · [Guardian of Glorification](#i03090) · [Guardian of Glorification](#i03105) · [Guardian of Glorification](#i03106) · [Guardian of Glorification](#i03147) · [Guardian of Righteousness](#i03148) · [Guardian of Transcendence](#i03149) · [Hexxt Sightsliverer](#i03150) · [Lesser Altar Construct](#i03107) · [lockout ikkinz](#i03163) · [Malevolent Priest](#i03108) · [Malevolent Priest](#i03109) · [Oracle of the Altar](#i03110) · [Phantasmal Priest](#i03111) · [Phantasmal Priest Guardian](#i03112) · [Phantasmal Priest Guardian](#i03151) · [Pixtt Annihilator](#i03152) · [Pixtt Annuller](#i03153) · [player](#i03164) · [Priest of Righteousness](#i03113) · [Priest of Righteousness](#i03154) · [Rav Interceptor](#i03155) · [script init](#i03165) · [Spirit of Tunik Tamuik](#i03114) · [Spirit of Tunik Tamuik](#i03156) · [Stalwart Caretaker](#i03115) · [Transcendent Acolyte](#i03091) · [Transcendent Acolyte](#i03116) · [Transcendent Acolyte](#i03117) · [Transcendent Acolyte](#i03157) · [Transcendent Acolyte](#i03158) · [Trigger Ikkinz 1](#i03118) · [Trigger Ikkinz 2](#i03119) · [Trigger Ikkinz 3](#i03120) · [Trigger Ikkinz 4](#i03121) · [Trigger Ikkinz 5](#i03122) · [Visionary of Glory](#i03123) · [Visionary of Glory](#i03124) · [Visionary of Glory](#i03159) · [Vrex Xalkak Nixki](#i03125) · [Vrex Xalkak-s Marauder](#i03160) · [Vrex Xalkak\`s Sentinel](#i03130) · [Vrex Xalkak\`s Sentinel](#i03131) · [Vrex Xalkak\`s Sentinel](#i03132) · [Vrex Xalkak\`s Sentinel](#i03133)

## I03092

**Altar Adherent** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Adherent.lua)

Empty file. No dialogue inferred.

## I03093

**Altar Adherent** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Adherent_.lua)

Empty file. No dialogue inferred.

## I03094

**Altar Adherent** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Adherent__.lua)

Empty file. No dialogue inferred.

## I03095

**Altar Adherent** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Adherent___.lua)

Empty file. No dialogue inferred.

## I03096

**Altar Adherent** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Adherent____.lua)

Empty file. No dialogue inferred.

## I03134

**Altar Assailant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Assailant.lua)

NPC candidates 294622

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "deactivate", 15 \* 1000 |
| event\_timer · 6 | e.timer == "deactivate" | stop\_timer "deactivate" • SetAppearance 3 • set\_timer "depop", 5 \* 1000 |
| event\_timer · 14 | e.timer == "depop" | depop |
| event\_timer · 16 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 16>18 | e.timer=="OOBcheck" → NPC.Y \< -70 | CastSpell 3791, NPC.ID |
| event\_timer · 16>22 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 29 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 32 | otherwise | stop\_timer "OOBcheck" |

## I03097

**Altar Construct** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Construct.lua)

NPC candidates 294618

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | set\_timer "OOBcheck", 3 \* 1000 • set\_timer "crumbling", math.random(1,3) \* 1000 • set\_timer "earthen", math.random(1,3) \* 1000 • set\_timer "cataclysm", math.random(1,3) \* 1000 • set\_timer "random", 5 \* 1000 |
| event\_combat · 10 | otherwise | stop\_timer "OOBcheck" • stop\_timer "crumbling" • stop\_timer "earthen" • stop\_timer "cataclysm" • stop\_timer "random" |
| event\_timer · 21 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 21>23 | e.timer=="OOBcheck" → NPC.X \< 500 or NPC.X \> 700 or NPC.Y \> -120 or NPC.Y \< -300 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_timer · 21>28 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 31 | e.timer=="crumbling" | stop\_timer "crumbling" • CastedSpellFinished 4662, NPC.HateRandom • set\_timer "crumbling", math.random(30,32) \* 1000 |
| event\_timer · 35 | e.timer=="earthen" | stop\_timer "earthen" • CastedSpellFinished 4188, NPC.HateRandom • set\_timer "earthen", math.random(30,32) \* 1000 |
| event\_timer · 39 | e.timer=="cataclysm" | stop\_timer "cataclysm" • CastedSpellFinished 4661, NPC.HateRandom • set\_timer "cataclysm", math.random(30,32) \* 1000 |
| event\_timer · 43>45 | e.timer == "random" → rand \>= 85 | [L46 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Construct.lua#L46) constructs, violently, trembles, emerge, ground • spawn2 #Lesser\_Altar\_Construct · 294616, 0, 0, 534, -261, -50, 127 • spawn2 #Lesser\_Altar\_Construct · 294616, 0, 0, 553, -239, -50, 127 • spawn2 #Lesser\_Altar\_Construct · 294616, 0, 0, 554, -189, -50, 127 • spawn2 #Lesser\_Altar\_Construct · 294616, 0, 0, 536, -167, -50, 127 |
| event\_death\_complete · - | — | unique\_spawn #Keeper\_of\_the\_Altar · 294620, 0, 0, 815, 139, -72, 256 |
| event\_death\_complete · - | — | [L57 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Construct.lua#L57) construct, protector, powerful, waiting, altar |

## I03135

**Altar Monument** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Monument.lua)

NPC candidates 294607

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5>6 | e.signal == 1 → NPC.SpawnPointID == 137515 | set\_timer "deactivate1", 15 \* 1000 |
| event\_signal · 11>12 | e.signal == 2 → NPC.SpawnPointID == 137516 | set\_timer "deactivate2", 15 \* 1000 |
| event\_signal · 17>18 | e.signal == 3 → NPC.SpawnPointID == 137518 | set\_timer "deactivate3", 15 \* 1000 |
| event\_signal · 23>24 | e.signal == 4 → NPC.SpawnPointID == 137519 | set\_timer "deactivate4", 15 \* 1000 |
| event\_signal · 29>30 | e.signal == 5 → NPC.SpawnPointID == 137520 | set\_timer "deactivate5", 15 \* 1000 |
| event\_signal · 35>36 | e.signal == 6 → NPC.SpawnPointID == 137521 | set\_timer "deactivate6", 15 \* 1000 |
| event\_signal · 41>42 | e.signal == 7 → NPC.SpawnPointID == 137522 | set\_timer "deactivate7", 15 \* 1000 |
| event\_signal · 47>48 | e.signal == 8 → NPC.SpawnPointID == 137523 | set\_timer "deactivate8", 15 \* 1000 |
| event\_timer · 57>58 | e.timer == "deactivate1" → NPC.SpawnPointID == 137515 | stop\_timer "deactivate1" |
| event\_timer · 64>65 | e.timer == "deactivate2" → NPC.SpawnPointID == 137516 | stop\_timer "deactivate2" |
| event\_timer · 71>72 | e.timer == "deactivate3" → NPC.SpawnPointID == 137518 | stop\_timer "deactivate3" |
| event\_timer · 78>79 | e.timer == "deactivate4" → NPC.SpawnPointID == 137519 | stop\_timer "deactivate4" |
| event\_timer · 85>86 | e.timer == "deactivate5" → NPC.SpawnPointID == 137520 | stop\_timer "deactivate5" |
| event\_timer · 92>93 | e.timer == "deactivate6" → NPC.SpawnPointID == 137521 | stop\_timer "deactivate6" |
| event\_timer · 99>100 | e.timer == "deactivate7" → NPC.SpawnPointID == 137522 | stop\_timer "deactivate7" |
| event\_timer · 106>107 | e.timer == "deactivate8" → NPC.SpawnPointID == 137523 | stop\_timer "deactivate8" |

## I03136

**Altar Overseer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Overseer.lua)

NPC candidates 294604

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | set\_timer "rain", 30 \* 1000 • set\_timer "random", 5 \* 1000 • set\_timer "bury", 15 \* 1000 |
| event\_combat · 7 | otherwise | stop\_timer "random" • stop\_timer "bury" • stop\_timer "rain" |
| callback 20 · 15>17>21 | e.timer == "random" → rand \>= 70 → ent:IsClient() and ent.Y \> -466 or ent.Y \< -825 | [L23 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Overseer.lua#L23) evade · variable • MovePCInstance 294, instance\_id, NPC.X + math.random(-15,15), NPC.Y + math.random(-15,15), NPC.Z, 0 |
| event\_timer · 15>17 | e.timer == "random" → rand \>= 70 | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Overseer.lua#L28) attackers, motions, throws, toward, wildly |
| event\_timer · 15>17>30 | e.timer == "random" → rand \>= 70 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished 4185, NPC.HateTop |
| event\_timer · 15>17>32 | e.timer == "random" → rand \>= 70 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished 4185, NPC.HateTop • CastedSpellFinished 4185, NPC.HateRandom |
| event\_timer · 15>17>36 | e.timer == "random" → rand \>= 70 → hate\_list ~= nil and tonumber(hate\_list) \>= 3 | CastedSpellFinished 4185, NPC.HateTop • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom |
| event\_timer · 15>41 | e.timer == "random" → (rand \> 40) and (rand \< 70) | [L42 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Overseer.lua#L42) monuments, motions, altar |
| event\_timer · 15>41>44 | e.timer == "random" → (rand \> 40) and (rand \< 70) → rand == 1 | signal Altar\_Monument · 294607, 1 |
| event\_timer · 15>41>46 | e.timer == "random" → (rand \> 40) and (rand \< 70) → rand == 2 | signal Altar\_Monument · 294607, 2 |
| event\_timer · 15>41>48 | e.timer == "random" → (rand \> 40) and (rand \< 70) → rand == 3 | signal Altar\_Monument · 294607, 3 |
| event\_timer · 15>41>50 | e.timer == "random" → (rand \> 40) and (rand \< 70) → rand == 4 | signal Altar\_Monument · 294607, 4 |
| event\_timer · 15>41>52 | e.timer == "random" → (rand \> 40) and (rand \< 70) → rand == 5 | signal Altar\_Monument · 294607, 5 |
| event\_timer · 15>41>54 | e.timer == "random" → (rand \> 40) and (rand \< 70) → rand == 6 | signal Altar\_Monument · 294607, 6 |
| event\_timer · 15>41>56 | e.timer == "random" → (rand \> 40) and (rand \< 70) → rand == 7 | signal Altar\_Monument · 294607, 7 |
| event\_timer · 15>41>58 | e.timer == "random" → (rand \> 40) and (rand \< 70) → rand == 8 | signal Altar\_Monument · 294607, 8 |
| event\_timer · 62 | e.timer == "bury" | [L63 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Overseer.lua#L63) opponent, ground, crush, finds • CastedSpellFinished 5001, NPC.HateRandom |
| event\_timer · 65 | e.timer == "rain" | CastedSpellFinished 4481, NPC.HateTop |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_4 · 294614, 1 |
| event\_death\_complete · - | — | [L72 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Overseer.lua#L72) Whatever, instantly, siphoning, creature, crumbles, driving |

## I03098

**Altar Sentry** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Sentry.lua)

Empty file. No dialogue inferred.

## I03137

**Altar Sentry** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Sentry.lua)

Empty file. No dialogue inferred.

## I03099

**Altar Sustainer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Sustainer.lua)

NPC candidates 294617

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Oracle\_of\_the\_Altar · 294613, 1 |
| event\_death\_complete · - | — | signal #Oracle\_of\_the\_Altar · 294613, 2 |

## I03100

**Altar Warden** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Warden.lua)

NPC candidates 294592

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | set\_timer "OOBcheck", 3 \* 1000 • set\_timer "fling", math.random(5,20) \* 1000 • set\_timer "throw", math.random(5,20) \* 1000 • set\_timer "bury", math.random(5,20) \* 1000 |
| event\_combat · 9 | otherwise | stop\_timer "OOBcheck" • stop\_timer "fling" • stop\_timer "bury" • stop\_timer "throw" |
| event\_timer · 19 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 19>21 | e.timer=="OOBcheck" → NPC.X \< -35 or NPC.X \> 120 or NPC.Y \> -100 or NPC.Y \< -310 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_timer · 19>26 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 29 | e.timer=="fling" | stop\_timer "fling" • CastedSpellFinished 2167, NPC • set\_timer "fling", 45 \* 1000 |
| event\_timer · 33 | e.timer=="bury" | [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Warden.lua#L35) opponent, buries, stone, fury • [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Warden.lua#L36) attention, focuses, someone • stop\_timer "bury" • CastedSpellFinished 5001, NPC.HateTop • set\_timer "bury", 30 \* 1000 |
| event\_timer · 39 | e.timer=="throw" | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Warden.lua#L41) violently, throws, enemy · standing • stop\_timer "throw" • CastedSpellFinished 4185, NPC.HateRandom • set\_timer "throw", 40 \* 1000 |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_4 · 294614, 1 |
| event\_death\_complete · - | — | [L49 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Altar_Warden.lua#L49) Alter, Warden's, Whatever, instantly, siphoning, creature, crumbles, driving |

## I03138

**Altar Warden** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Warden.lua)

NPC candidates 294591

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | set\_timer "OOBcheck", 3 \* 1000 • set\_timer "fling", math.random(5,20) \* 1000 • set\_timer "throw", math.random(5,20) \* 1000 • set\_timer "bury", math.random(5,20) \* 1000 |
| event\_combat · 9 | otherwise | stop\_timer "OOBcheck" • stop\_timer "fling" • stop\_timer "bury" • stop\_timer "throw" |
| event\_timer · 19 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 19>21 | e.timer=="OOBcheck" → NPC.X \< 200 or NPC.X \> 500 or NPC.Y \> -30 or NPC.Y \< -250 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_timer · 19>26 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 29 | e.timer=="fling" | stop\_timer "fling" • CastedSpellFinished 2167, NPC • set\_timer "fling", 45 \* 1000 |
| event\_timer · 33 | e.timer=="bury" | [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Warden.lua#L35) opponent, buries, stone, fury • [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Warden.lua#L36) attention, focuses, someone • stop\_timer "bury" • CastedSpellFinished 5001, NPC.HateTop • set\_timer "bury", 30 \* 1000 |
| event\_timer · 39 | e.timer=="throw" | [L41 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Warden.lua#L41) violently, throws, enemy · standing • stop\_timer "throw" • CastedSpellFinished 4185, NPC.HateRandom • set\_timer "throw", 40 \* 1000 |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_4 · 294614, 1 |
| event\_death\_complete · - | — | [L49 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Altar_Warden.lua#L49) Alter, Warden's, Whatever, instantly, siphoning, creature, crumbles, driving |

## I03161

**an enthralled listener** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/an_enthralled_listener.lua)

NPC candidates 294469, 294467, 294466, 294465

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 3 | e.signal == 1 | CastedSpellFinished 2167, NPC |

## I03139

**Constrained Servitor** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Constrained_Servitor.lua)

NPC candidates 294089, 294088, 294086, 294090, 294087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "wipe", 10 \* 1000 |
| event\_timer · 11 | e.timer=="wipe" | stop\_timer "wipe" |
| event\_death\_complete · - | — | [L19 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Constrained_Servitor.lua#L19) constrained, servitor, weakened, allowed, priests · conflict |
| event\_death\_complete · - | — | signal #Malevolent\_Priest · 294138, 1 |
| event\_death\_complete · - | — | signal #Malevolent\_Priest\_ · 294629, 1 |

## I03101

**Crumbling Monolith** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Crumbling_Monolith.lua)

NPC candidates 294342

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal lockout\_ikkinz · 294631, 2 |

## I03140

**Crumbling Monolith** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Crumbling_Monolith.lua)

NPC candidates 294342

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | spawn2 #Crumbling\_Monolith · 294576, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |

## I03126

**Crumbling Monument** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294344.lua)

NPC candidates 294344

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5>6 | e.signal == 1 → NPC.Sp2 == 98734 | set\_timer "deactivate1", 15 \* 1000 |
| event\_signal · 11>12 | e.signal == 2 → NPC.Sp2 == 98735 | set\_timer "deactivate2", 15 \* 1000 |
| event\_signal · 17>18 | e.signal == 3 → NPC.Sp2 == 98736 | set\_timer "deactivate3", 15 \* 1000 |
| event\_signal · 23>24 | e.signal == 4 → NPC.Sp2 == 98737 | set\_timer "deactivate4", 15 \* 1000 |
| event\_signal · 29>30 | e.signal == 5 → NPC.Sp2 == 98738 | set\_timer "deactivate5", 15 \* 1000 |
| event\_signal · 35>36 | e.signal == 6 → NPC.Sp2 == 98739 | set\_timer "deactivate6", 15 \* 1000 |
| event\_signal · 41>42 | e.signal == 7 → NPC.Sp2 == 98740 | set\_timer "deactivate7", 15 \* 1000 |
| event\_signal · 47>48 | e.signal == 8 → NPC.Sp2 == 98741 | set\_timer "deactivate8", 15 \* 1000 |
| event\_timer · 57>58 | e.timer == "deactivate1" → NPC.Sp2 == 98734 | stop\_timer "deactivate1" |
| event\_timer · 64>65 | e.timer == "deactivate2" → NPC.Sp2 == 98735 | stop\_timer "deactivate2" |
| event\_timer · 71>72 | e.timer == "deactivate3" → NPC.Sp2 == 98736 | stop\_timer "deactivate3" |
| event\_timer · 78>79 | e.timer == "deactivate4" → NPC.Sp2 == 98737 | stop\_timer "deactivate4" |
| event\_timer · 85>86 | e.timer == "deactivate5" → NPC.Sp2 == 98738 | stop\_timer "deactivate5" |
| event\_timer · 92>93 | e.timer == "deactivate6" → NPC.Sp2 == 98739 | stop\_timer "deactivate6" |
| event\_timer · 99>100 | e.timer == "deactivate7" → NPC.Sp2 == 98740 | stop\_timer "deactivate7" |
| event\_timer · 106>107 | e.timer == "deactivate8" → NPC.Sp2 == 98741 | stop\_timer "deactivate8" |

## I03102

**Curate Firetender** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Curate_Firetender.lua)

NPC candidates 294612

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 7 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 14 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 14>16 | e.timer=="OOBcheck" → NPC.X \< 693 or NPC.Y \> -665 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_timer · 14>21 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_death\_complete · - | — | [L27 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Curate_Firetender.lua#L27) Curate, Firetender's, finally, burned, corpse, embers, ground |

## I03141

**Custodian of Righteousness** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Custodian_of_Righteousness.lua)

NPC candidates 294340

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_hp · 8 | e.hp\_event == 50 | [L10 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Custodian_of_Righteousness.lua#L10) Custodian, Righteousness, infuriated • set\_next\_hp\_event 40 |
| event\_hp · 12 | e.hp\_event == 40 | [L14 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Custodian_of_Righteousness.lua#L14) Custodian, Righteousness, infuriated, longer • set\_next\_hp\_event 10 |
| event\_hp · 16 | e.hp\_event == 10 | [L18 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Custodian_of_Righteousness.lua#L18) Custodian, Righteousness, infuriated |
| event\_combat · 23 | e.joined | set\_timer "OOBcheck", 3 \* 1000 • set\_timer "blur", 45 \* 1000 |
| event\_combat · 26 | otherwise | stop\_timer "OOBcheck" • stop\_timer "blur" |
| event\_timer · 34 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 34>36 | e.timer=="OOBcheck" → NPC.Y \> -350 | CastSpell 3791, NPC.ID |
| event\_timer · 34>40 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 43 | e.timer=="blur" | [L44 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Custodian_of_Righteousness.lua#L44) attention, someone, shifts, weight, turns |

## I03103

**Defender of Righteousness** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Defender_of_Righteousness.lua)

NPC candidates 294575

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 6 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 13 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 13>15 | e.timer=="OOBcheck" → NPC.X \> 115 or NPC.X \< -180 or NPC.Y \> -360 or NPC.Y \< -470 | CastSpell 3791, NPC.ID |
| event\_timer · 13>19 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_1 · 294141, 2 |

## I03142

**Defender of Righteousness** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Defender_of_Righteousness.lua)

NPC candidates 294339

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 6 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 13 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 13>15 | e.timer=="OOBcheck" → NPC.X \> 475 or NPC.X \< 190 or NPC.Y \> -280 or NPC.Y \< -380 | CastSpell 3791, NPC.ID |
| event\_timer · 13>19 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_1 · 294141, 2 |

## I03143

**Diabolic Destroyer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Diabolic_Destroyer.lua)

NPC candidates 294043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | spawn2 Dire\_Illusion · 294137, 0, 0, 418.5914, -179.3205, 10.502, 384 • spawn2 Dire\_Illusion · 294137, 0, 0, 418.5914, -94.3507, 10.502, 384 • spawn2 Dire\_Illusion · 294137, 0, 0, 379.2154, -186.3592, 1.502002, 512 • set\_timer "OOBcheck", 3 \* 1000 • set\_timer "checkdisc", 5 \* 1000 • set\_timer "checkhate", 3 \* 1000 |
| event\_combat · 14 | otherwise | depop\_all 294137 • stop\_timer "OOBcheck" • stop\_timer "checkdisc" • stop\_timer "checkhate" |
| event\_timer · 23 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 23>25 | e.timer=="OOBcheck" → NPC.X \< 218 or NPC.X \> 500 or NPC.Y \> -30 or NPC.Y \< -250 | CastSpell 3791, NPC.ID |
| event\_timer · 23>29 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 32>35>36>38 | e.timer=="checkdisc" → rand\_hate.valid and rand\_hate:IsClient() and not rand\_hate:IsPet() → rand\_hate:FindBuff(4499) or rand\_hate:FindBuff(4503) or rand\_hate:FindBuff(4688) → rand\_hate\_v.valid | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Diabolic_Destroyer.lua#L39) defenses, friends, instead, batter, stupid · question · variable |
| callback 48 · 45>49 | e.timer=="checkhate" → ent:IsClient() and ent.X \< 218 | [L51 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Diabolic_Destroyer.lua#L51) evade · variable • MovePCInstance 294, instance\_id, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · - | — | depop\_all 294137 |
| event\_death\_complete · - | — | spawn2 Cruel\_Illusion · 294136, 0, 0, 442, -141, 11, 384 |
| event\_death\_complete · - | — | [L72 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Diabolic_Destroyer.lua#L72) Diabolic, Destroyer, Though, Congratulations, replacement, defeated, finished, progress, delayed |

## I03144

**Dire Illusion** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Dire_Illusion.lua)

NPC candidates 294137

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "mezcheck", 5 \* 1000 |
| event\_combat · 6 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 8 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 14 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 14>16 | e.timer=="OOBcheck" → NPC.X \< 200 or NPC.X \> 500 or NPC.Y \> -30 or NPC.Y \< -250 | CastSpell 3791, NPC.ID |
| event\_timer · 14>20 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 23>25>26 | e.timer=="mezcheck" → NPC:IsMezzed() → (NPC.HP - hp ) \> 0 | [L28 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Dire_Illusion.lua#L28) incapacitation, siphons, energy, groans • SetHP NPC.HP - hp |
| event\_timer · 23>25>29 | e.timer=="mezcheck" → NPC:IsMezzed() → otherwise | spawn2 Dire\_Illusion · 294137, 0, 0, NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH • depop |
| event\_death\_complete · 44 | el:IsMobSpawnedByNpcTypeID(294043) | spawn2 Dire\_Illusion · 294137, 0, 0, NPC.SpawnPointX, NPC.SpawnPointY, NPC.SpawnPointZ, NPC.SpawnPointH |

## I03162

**doorman** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/doorman.lua)

NPC candidates 294633, 294634, 294635, 294632, 294636

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X-30, NPC.X+30, NPC.Y-30, NPC.Y+30 |

## I03104

**Flesh Hunter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Flesh_Hunter.lua)

NPC candidates 294624

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_2 · 294142, 1 |

## I03145

**Flesh Hunter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Flesh_Hunter.lua)

NPC candidates 294135

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_2 · 294142, 2 |

## I03146

**Flesh Hunter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Flesh_Hunter_.lua)

NPC candidates 294625

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_2 · 294142, 3 |

## I03127

**Glorified Bolsterer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294474.lua)

NPC candidates 294474

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Guardian\_of\_Glorification · 294582, 1 |
| event\_death\_complete · - | — | signal ##Guardian\_of\_Glorification · 294583, 1 |
| event\_death\_complete · - | — | signal #Guardian\_of\_Glorification\_ · 294584, 1 |

## I03128

**Glorified Bolsterer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294475.lua)

NPC candidates 294475

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Guardian\_of\_Glorification · 294582, 3 |
| event\_death\_complete · - | — | signal ##Guardian\_of\_Glorification · 294583, 3 |
| event\_death\_complete · - | — | signal #Guardian\_of\_Glorification\_ · 294584, 3 |

## I03129

**Glorified Bolsterer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294478.lua)

NPC candidates 294478

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Guardian\_of\_Glorification · 294582, 2 |
| event\_death\_complete · - | — | signal ##Guardian\_of\_Glorification · 294583, 2 |
| event\_death\_complete · - | — | signal #Guardian\_of\_Glorification\_ · 294584, 2 |

## I03090

**Guardian of Glorification** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523%2523Guardian_of_Glorification.lua)

NPC candidates 294471

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_spawn · - | — | set\_timer "checknpc", 1 \* 1000 |
| event\_hp · 11 | e.hp\_event == 50 | [L12 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523%2523Guardian_of_Glorification.lua#L12) Guardian, Glorification, smaller, workers, splits, stone • spawn2 #Guardian\_of\_Glorification\_ · 294584, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 #Guardian\_of\_Glorification\_ · 294584, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_combat · 20 | e.joined | set\_timer "random", 5 \* 1000 • set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 23 | otherwise | stop\_timer "random" • stop\_timer "OOBcheck" |
| callback 35 · 30>32>36 | e.timer == "random" → rand \>= 85 → ent:IsClient() and ent.X \< 868 | [L38 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523%2523Guardian_of_Glorification.lua#L38) evade · variable • MovePCInstance 294, instance\_id, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_timer · 30>32 | e.timer == "random" → rand \>= 85 | [L43 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523%2523Guardian_of_Glorification.lua#L43) tosses, wildly, foes · standing • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom |
| event\_timer · 30>47 | e.timer == "random" → (rand \< 85) and (rand \>= 70) | [L48 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523%2523Guardian_of_Glorification.lua#L48) energy, toward, enemy, loose, bolt • CastedSpellFinished 1046, NPC.HateRandom |
| event\_timer · 30>50>54>56 | e.timer == "random" → (rand \< 70) and (rand \>= 55) → npc1.valid and npc2.valid → npc1:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \< npc2:CalculateDistance(NPC.X, NPC.Y, NPC.Z) | signal an\_enthralled\_listener · 294466, 1 |
| event\_timer · 30>50>54>59 | e.timer == "random" → (rand \< 70) and (rand \>= 55) → npc1.valid and npc2.valid → otherwise | signal an\_enthralled\_listener · 294469, 1 |
| event\_timer · 65 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 65>67 | e.timer=="OOBcheck" → NPC.X \< 868 | CastSpell 3791, NPC.ID |
| event\_timer · 65>71 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 74 | e.timer=="checknpc" | stop\_timer "checknpc" |

## I03105

**Guardian of Glorification** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Guardian_of_Glorification.lua)

NPC candidates 294471

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 90 |
| event\_hp · 15 | e.hp\_event == 90 | signal Glorified\_Bolsterer · 294474, 1 • signal Glorified\_Bolsterer · 294475, 1 • signal Glorified\_Bolsterer · 294478, 1 • set\_next\_hp\_event 50 |
| event\_hp · 20 | e.hp\_event == 50 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Guardian_of_Glorification.lua#L21) Guardian, Glorification, smaller, workers, splits, stone • spawn2 ##Guardian\_of\_Glorification · 294583, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 ##Guardian\_of\_Glorification · 294583, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_combat · 53 | e.joined | set\_timer "random", 5 \* 1000 |
| event\_combat · 55 | otherwise | stop\_timer "random" |
| callback 66 · 61>63>67 | e.timer == "random" → rand \>= 85 → ent:IsClient() and ent.X \< 868 | [L69 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Guardian_of_Glorification.lua#L69) evade · variable • MovePCInstance 294, instance\_id, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_timer · 61>63 | e.timer == "random" → rand \>= 85 | [L74 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Guardian_of_Glorification.lua#L74) tosses, wildly, foes · standing • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom |
| event\_timer · 61>78 | e.timer == "random" → (rand \< 85) and (rand \>= 70) | [L79 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Guardian_of_Glorification.lua#L79) energy, toward, enemy, loose, bolt • CastedSpellFinished 1046, NPC.HateRandom |
| event\_timer · 61>81>85>87 | e.timer == "random" → (rand \< 70) and (rand \>= 55) → npc1.valid and npc2.valid → npc1:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \< npc2:CalculateDistance(NPC.X, NPC.Y, NPC.Z) | signal an\_enthralled\_listener · 294466, 1 |
| event\_timer · 61>81>85>90 | e.timer == "random" → (rand \< 70) and (rand \>= 55) → npc1.valid and npc2.valid → otherwise | signal an\_enthralled\_listener · 294469, 1 |

## I03106

**Guardian of Glorification** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Guardian_of_Glorification_.lua)

NPC candidates 294471

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "checknpc", 1 \* 1000 |
| event\_combat · 10 | e.joined | set\_timer "random", 5 \* 1000 • set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 13 | otherwise | stop\_timer "random" • stop\_timer "OOBcheck" |
| callback 25 · 20>22>26 | e.timer == "random" → rand \>= 85 → ent:IsClient() and ent.X \< 868 | [L28 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Guardian_of_Glorification_.lua#L28) evade · variable • MovePCInstance 294, instance\_id, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_timer · 20>22 | e.timer == "random" → rand \>= 85 | [L33 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Guardian_of_Glorification_.lua#L33) tosses, wildly, foes · standing • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom |
| event\_timer · 20>37 | e.timer == "random" → (rand \< 85) and (rand \>= 70) | [L38 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Guardian_of_Glorification_.lua#L38) energy, toward, enemy, loose, bolt • CastedSpellFinished 1046, NPC.HateRandom |
| event\_timer · 20>40>44>46 | e.timer == "random" → (rand \< 70) and (rand \>= 55) → npc1.valid and npc2.valid → npc1:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \< npc2:CalculateDistance(NPC.X, NPC.Y, NPC.Z) | signal an\_enthralled\_listener · 294466, 1 |
| event\_timer · 20>40>44>49 | e.timer == "random" → (rand \< 70) and (rand \>= 55) → npc1.valid and npc2.valid → otherwise | signal an\_enthralled\_listener · 294469, 1 |
| event\_timer · 55 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 55>57 | e.timer=="OOBcheck" → NPC.X \< 845 | CastSpell 3791, NPC.ID |
| event\_timer · 55>61 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 64 | e.timer=="checknpc" | stop\_timer "checknpc" |
| event\_death\_complete · - | — | signal lockout\_ikkinz · 294631, 4 |
| event\_death\_complete · - | — | spawn2 a\_pile\_of\_bones · 294585, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I03147

**Guardian of Glorification** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Guardian_of_Glorification.lua)

NPC candidates 294471

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Guardian_of_Glorification.lua#L5) life-force, ignores, awaken, needed, lacks · greeting • [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Guardian_of_Glorification.lua#L6) Slime, common, didn't, temper, sewer, speak |
| event\_trade · 12 | ? #60227 | [L13 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Guardian_of_Glorification.lua#L13) Guardian, Glorification, Kruxilitek, alive, comes, power • unique\_spawn #Guardian\_of\_Glorification · 294582, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03148

**Guardian of Righteousness** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Guardian_of_Righteousness.lua)

NPC candidates 294341

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | set\_timer "random", 5 \* 1000 • set\_timer "bury", 70 \* 1000 |
| event\_combat · 7 | otherwise | stop\_timer "random" • stop\_timer "bury" |
| callback 19 · 14>16>20 | e.timer == "random" → rand \>= 85 → ent:IsClient() and NPC:CalculateDistance(ent.X, ent.Y, ent.Z) \>= 150 | MovePCInstance 294, instance\_id, NPC.X + math.random(-15,15), NPC.Y + math.random(-15,15), NPC.Z, 0 |
| event\_timer · 14>16 | e.timer == "random" → rand \>= 85 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Guardian_of_Righteousness.lua#L26) attackers, motions, throws, toward, wildly |
| event\_timer · 14>16>28 | e.timer == "random" → rand \>= 85 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished 4185, NPC.HateTop |
| event\_timer · 14>16>30 | e.timer == "random" → rand \>= 85 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished 4185, NPC.HateTop • CastedSpellFinished 4185, NPC.HateRandom |
| event\_timer · 14>16>34 | e.timer == "random" → rand \>= 85 → hate\_list ~= nil and tonumber(hate\_list) \>= 3 | CastedSpellFinished 4185, NPC.HateTop • CastedSpellFinished 4185, NPC.HateRandom • CastedSpellFinished 4185, NPC.HateRandom |
| event\_timer · 14>39 | e.timer == "random" → (rand \> 55) and (rand \< 85) | [L40 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Guardian_of_Righteousness.lua#L40) crumbling, monuments, motions, attack · conflict |
| event\_timer · 14>39>42 | e.timer == "random" → (rand \> 55) and (rand \< 85) → rand == 1 | signal Crumbling\_Monument · 294344, 1 |
| event\_timer · 14>39>44 | e.timer == "random" → (rand \> 55) and (rand \< 85) → rand == 2 | signal Crumbling\_Monument · 294344, 2 |
| event\_timer · 14>39>46 | e.timer == "random" → (rand \> 55) and (rand \< 85) → rand == 3 | signal Crumbling\_Monument · 294344, 3 |
| event\_timer · 14>39>48 | e.timer == "random" → (rand \> 55) and (rand \< 85) → rand == 4 | signal Crumbling\_Monument · 294344, 4 |
| event\_timer · 14>39>50 | e.timer == "random" → (rand \> 55) and (rand \< 85) → rand == 5 | signal Crumbling\_Monument · 294344, 5 |
| event\_timer · 14>39>52 | e.timer == "random" → (rand \> 55) and (rand \< 85) → rand == 6 | signal Crumbling\_Monument · 294344, 6 |
| event\_timer · 14>39>54 | e.timer == "random" → (rand \> 55) and (rand \< 85) → rand == 7 | signal Crumbling\_Monument · 294344, 7 |
| event\_timer · 14>39>56 | e.timer == "random" → (rand \> 55) and (rand \< 85) → rand == 8 | signal Crumbling\_Monument · 294344, 8 |
| event\_timer · 60 | e.timer == "bury" | [L61 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Guardian_of_Righteousness.lua#L61) opponent, burying, slams, down, fist • CastedSpellFinished 5001, NPC.HateRandom |
| event\_death\_complete · - | — | signal Crumbling\_Monolith · 294342, 1 |
| event\_death\_complete · - | — | signal lockout\_ikkinz · 294631, 1 |

## I03149

**Guardian of Transcendence** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Guardian_of_Transcendence.lua)

Empty file. No dialogue inferred.

## I03150

**Hexxt Sightsliverer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Hexxt_Sightsliverer.lua)

NPC candidates 294623

See the source for control flow or shared behavior.

## I03107

**Lesser Altar Construct** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Lesser_Altar_Construct.lua)

NPC candidates 294616

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 5 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 12 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 12>14 | e.timer=="OOBcheck" → NPC.X \< 500 or NPC.X \> 750 or NPC.Y \> -120 or NPC.Y \< -300 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_timer · 12>19 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I03163

**lockout ikkinz** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/lockout_ikkinz.lua)

NPC candidates 294631

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 30>35 | e.signal == 4 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294584) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294583) | [L36 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/lockout_ikkinz.lua#L36) Guardian, Glorification, Congratulations, completing, difficult, testament, defeated, geomancy · hunt |

## I03108

**Malevolent Priest** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Malevolent_Priest.lua)

NPC candidates 294138

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter · - | — | set\_timer "nukes", 5 \* 1000 |
| event\_combat · 7 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 9 | otherwise | stop\_timer "OOBcheck" |
| event\_spawn · - | — | set\_timer "regen", 3 \* 1000 |
| event\_timer · 19 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 19>21 | e.timer=="OOBcheck" → NPC.X \< -40 or NPC.X \> 32 | CastSpell 3791, NPC.ID |
| event\_timer · 19>25 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 28 | e.timer=="regen" | stop\_timer "regen" • set\_proximity ex - 60, ex + 60, ey - 60, ey + 60, ez - 10, ez + 20 |
| event\_timer · 36>41>43 | e.timer=="nukes" → get\_client.valid → rand == 1 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Malevolent_Priest.lua#L45) malevolent, distress, against, assault, defend • CastSpell 4992, get\_client.ID |
| event\_timer · 36>41>46 | e.timer=="nukes" → get\_client.valid → rand == 2 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Malevolent_Priest.lua#L48) combined, destroy, powers · hunt • CastSpell 4991, get\_client.ID |
| event\_timer · 36>41>49 | e.timer=="nukes" → get\_client.valid → rand == 3 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Malevolent_Priest.lua#L51) spiteful, vexer, soul, torn • CastSpell 4993, get\_client.ID |
| event\_signal · 60 | (NPC.HP - hp ) \> 0 | SetHP NPC.HP - hp |
| event\_death\_complete · 74 | not el:IsMobSpawnedByNpcTypeID(294629) | Instance\_Win Instance\_Win |
| Instance\_Win · 82 | dz.valid | [L88 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Malevolent_Priest.lua#L88) additional, expedition, nearing, people, close · request • [L89 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Malevolent_Priest.lua#L89) Malevolent, Priests, Though, Congratulations, replacements, defeated, finished, progress, delayed • spawn2 a\_pile\_of\_bones · 294140, 0, 0, -18, -139, -2, 384 • spawn2 a\_pile\_of\_bones · 294139, 0, 0, -18, -271, -2, 128 |

## I03109

**Malevolent Priest** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Malevolent_Priest_.lua)

NPC candidates 294629

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter · - | — | set\_timer "nukes", 5 \* 1000 |
| event\_combat · 7 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 9 | otherwise | stop\_timer "OOBcheck" |
| event\_spawn · - | — | set\_timer "regen", 3 \* 1000 |
| event\_timer · 19 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 19>21 | e.timer=="OOBcheck" → NPC.X \< -40 or NPC.X \> 32 | CastSpell 3791, NPC.ID |
| event\_timer · 19>25 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 28 | e.timer=="regen" | stop\_timer "regen" • set\_proximity ex - 60, ex + 60, ey - 60, ey + 60, ez - 10, ez + 20 |
| event\_timer · 36>41>43 | e.timer=="nukes" → get\_client.valid → rand == 1 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Malevolent_Priest_.lua#L45) malevolent, distress, against, assault, defend • CastSpell 4992, get\_client.ID |
| event\_timer · 36>41>46 | e.timer=="nukes" → get\_client.valid → rand == 2 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Malevolent_Priest_.lua#L48) combined, destroy, powers · hunt • CastSpell 4991, get\_client.ID |
| event\_timer · 36>41>49 | e.timer=="nukes" → get\_client.valid → rand == 3 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Malevolent_Priest_.lua#L51) spiteful, vexer, soul, torn • CastSpell 4993, get\_client.ID |
| event\_signal · 60 | (NPC.HP - hp ) \> 0 | SetHP NPC.HP - hp |
| event\_death\_complete · 74 | not el:IsMobSpawnedByNpcTypeID(294138) | Instance\_Win Instance\_Win |
| Instance\_Win · 83 | dz.valid | [L89 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Malevolent_Priest_.lua#L89) additional, expedition, nearing, people, close · request • [L90 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Malevolent_Priest_.lua#L90) Malevolent, Priests, Though, Congratulations, replacements, defeated, finished, progress, delayed • spawn2 a\_pile\_of\_bones · 294140, 0, 0, -18, -139, -2, 384 • spawn2 a\_pile\_of\_bones · 294139, 0, 0, -18, -271, -2, 128 |

## I03110

**Oracle of the Altar** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Oracle_of_the_Altar.lua)

NPC candidates 294613

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 24 | e.joined | set\_timer "random", 5 \* 1000 • set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 27 | otherwise | stop\_timer "random" • stop\_timer "OOBcheck" |
| event\_timer · 34>36 | e.timer == "random" → rand \>= 85 | [L37 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Oracle_of_the_Altar.lua#L37) adversary, knocks, wildly • CastedSpellFinished 4185, NPC.HateRandom |
| event\_timer · 40 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 40>42 | e.timer=="OOBcheck" → NPC.X \< 845 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_timer · 40>47 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_death\_complete · - | — | signal lockout\_ikkinz · 294631, 7 |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_4 · 294614, 1 |
| event\_death\_complete · - | — | [L56 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Oracle_of_the_Altar.lua#L56) Whatever, instantly, siphoning, creature, crumbles, driving |

## I03111

**Phantasmal Priest** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Phantasmal_Priest.lua)

Empty file. No dialogue inferred.

## I03112

**Phantasmal Priest Guardian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Phantasmal_Priest_Guardian.lua)

Empty file. No dialogue inferred.

## I03151

**Phantasmal Priest Guardian** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Phantasmal_Priest_Guardian.lua)

NPC candidates 294611

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_4 · 294614, 1 |
| event\_death\_complete · - | — | [L6 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Phantasmal_Priest_Guardian.lua#L6) Phantasmal, Priest, Guardian's, anymore, crashes, sustain, corpse, ground |

## I03152

**Pixtt Annihilator** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Pixtt_Annihilator.lua)

NPC candidates 294042

See the source for control flow or shared behavior.

## I03153

**Pixtt Annuller** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Pixtt_Annuller.lua)

NPC candidates 294149, 294148, 294147

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "nuke", 5 \* 1000 |
| event\_spawn · - | — | set\_timer "depop", 22 \* 1000 |
| event\_timer · 8>13 | e.timer=="nuke" → get\_client.valid | CastSpell 2648, get\_client.ID |
| event\_timer · 16 | e.timer=="depop" | depop |

## I03164

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 2 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(227074) | spawn2 lockout\_ikkinz · 294631, 0, 0, 0, 0, 0, 0 |
| event\_click\_door · 34>35 | first\_door\[door\_id\] → is\_group\_trial | [L36 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua#L36) cracks, freely, falls, gives, door |
| event\_click\_door · 38>39 | second\_door\[door\_id\] → is\_group\_trial | [L40 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua#L40) Magic, against, charge, opens, rocks, stone |
| event\_click\_door · 42>43 | third\_door\[door\_id\] → is\_group\_trial | [L44 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua#L44) Magic, against, charge, opens, rocks, stone |
| event\_click\_door · 46>47 | fourth\_door\[door\_id\] → is\_group\_trial | [L48 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua#L48) impossible, damaged, telling, caused, closed |
| event\_click\_door · 50>51 | fifth\_door\[door\_id\] → zone\_version == group\_trial\_1 or zone\_version == group\_trial\_2 | [L52 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua#L52) appears, sealed, unable, door, open |
| event\_click\_door · 50>53 | fifth\_door\[door\_id\] → zone\_version == group\_trial\_3 | [L54 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua#L54) shudders, massive, nearby, doors, stone |
| event\_click\_door · 50>55 | fifth\_door\[door\_id\] → zone\_version == raid\_trial\_2 and NPC:HasItem(60225) | [L56 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua#L56) Axtekilitek, momentarily, glyphs, doors, slide, door |
| event\_click\_door · 50>57 | fifth\_door\[door\_id\] → zone\_version == raid\_trial\_4 and NPC:HasItem(60240) | [L58 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua#L58) Overseer's, Geostone, markings, rumbles, opens, door, life |
| event\_click\_door · 60>61 | sixth\_door\[door\_id\] → zone\_version == group\_trial\_3 | [L62 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua#L62) magically, beyond, sealed, halls, door |
| event\_click\_door · 60>63 | sixth\_door\[door\_id\] → zone\_version == raid\_trial\_2 and NPC:HasItem(60227) | [L64 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua#L64) Kruxilitek, seemingly, falling, melds, opens, door |
| event\_click\_door · 66>67 | seventh\_door\[door\_id\] → zone\_version == raid\_trial\_3 and NPC:HasItem(60233) | [L68 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua#L68) essence, glyphed, instant, opening, recedes |
| event\_click\_door · 66>69 | seventh\_door\[door\_id\] → zone\_version == raid\_trial\_4 and NPC:HasItem(60249) | [L70 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/player.lua#L70) signet's, trembles, ground, reacts, opens |

## I03113

**Priest of Righteousness** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Priest_of_Righteousness.lua)

NPC candidates 294574

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_hp · 7 | e.hp\_event == 50 | [L9 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Priest_of_Righteousness.lua#L9) Priest, Righteousness, infuriated • set\_next\_hp\_event 40 |
| event\_hp · 11 | e.hp\_event == 40 | [L13 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Priest_of_Righteousness.lua#L13) Priest, Righteousness, infuriated, longer • set\_next\_hp\_event 10 |
| event\_hp · 15 | e.hp\_event == 10 | [L17 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Priest_of_Righteousness.lua#L17) Priest, Righteousness, infuriated |
| event\_combat · 22 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 25 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 32 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 32>34 | e.timer=="OOBcheck" → NPC.X \< 200 or NPC.X \> 500 or NPC.Y \> -30 or NPC.Y \< -250 | CastSpell 3791, NPC.ID |
| event\_timer · 32>38 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_1 · 294141, 1 |

## I03154

**Priest of Righteousness** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Priest_of_Righteousness.lua)

NPC candidates 294338

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_hp · 7 | e.hp\_event == 50 | [L9 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Priest_of_Righteousness.lua#L9) Priest, Righteousness, infuriated • set\_next\_hp\_event 40 |
| event\_hp · 11 | e.hp\_event == 40 | [L13 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Priest_of_Righteousness.lua#L13) Priest, Righteousness, infuriated, longer • set\_next\_hp\_event 10 |
| event\_hp · 15 | e.hp\_event == 10 | [L17 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Priest_of_Righteousness.lua#L17) Priest, Righteousness, infuriated |
| event\_combat · 22 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 25 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 32 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 32>34 | e.timer=="OOBcheck" → NPC.X \< -35 or NPC.X \> 120 or NPC.Y \> -100 or NPC.Y \< -310 | CastSpell 3791, NPC.ID |
| event\_timer · 32>38 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_1 · 294141, 1 |

## I03155

**Rav Interceptor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Rav_Interceptor.lua)

NPC candidates 294626

See the source for control flow or shared behavior.

## I03165

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "keeper" |

## I03114

**Spirit of Tunik Tamuik** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Spirit_of_Tunik_Tamuik.lua)

NPC candidates 294343

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_pile\_of\_bones · 294579, 0, 0, -126, -919, -3, 508 |
| event\_death\_complete · - | — | spawn2 a\_pile\_of\_bones · 294579, 0, 0, -124, -855, -3, 260 |
| event\_death\_complete · - | — | spawn2 a\_pile\_of\_bones · 294579, 0, 0, -187, -853, -3, 254 |
| event\_death\_complete · - | — | spawn2 a\_pile\_of\_bones · 294579, 0, 0, -182, -922, -3, 496 |
| event\_death\_complete · - | — | signal lockout\_ikkinz · 294631, 3 |
| event\_combat · 21 | e.joined | set\_timer "random", 5 \* 1000 • set\_timer "memwipe", 60 \* 1000 |
| event\_combat · 24 | otherwise | stop\_timer "random" • stop\_timer "memwipe" |
| event\_timer · 31>34 | e.timer == "random" → check\_type.valid and check\_type:IsClient() and not check\_type:IsPet() | SetRace check\_type\_v |
| event\_timer · 31>48>50 | e.timer == "random" → spell\_set == 1 → rand \>= 85 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Spirit_of_Tunik_Tamuik.lua#L52) force, life • CastedSpellFinished 993, NPC.HateRandom |
| event\_timer · 31>48>53 | e.timer == "random" → spell\_set == 1 → (rand \< 85) and (rand \>= 70) | [L55 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Spirit_of_Tunik_Tamuik.lua#L55) instills, presence, ghastly, fright • CastedSpellFinished 5005, NPC.HateRandom |
| event\_timer · 31>48>56 | e.timer == "random" → spell\_set == 1 → (rand \< 70) and (rand \>= 55) | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Spirit_of_Tunik_Tamuik.lua#L58) Time, meaning, ghost, live • CastedSpellFinished 5006, NPC.HateRandom |
| event\_timer · 31>60>62 | e.timer == "random" → spell\_set == 2 → rand \>= 85 | [L64 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Spirit_of_Tunik_Tamuik.lua#L64) Unleashes, opponent, barrage, unholy • CastedSpellFinished 5009, NPC.HateRandom |
| event\_timer · 31>60>65 | e.timer == "random" → spell\_set == 2 → (rand \< 85) and (rand \>= 70) | [L67 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Spirit_of_Tunik_Tamuik.lua#L67) existence, baleful, suffer • CastedSpellFinished 5007, NPC.HateRandom |
| event\_timer · 31>60>68 | e.timer == "random" → spell\_set == 2 → (rand \< 70) and (rand \>= 55) | [L70 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Spirit_of_Tunik_Tamuik.lua#L70) existence, baleful, suffer • CastedSpellFinished 5008, NPC.HateRandom |
| event\_timer · 31>72>74 | e.timer == "random" → spell\_set == 3 → rand \>= 85 | [L76 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Spirit_of_Tunik_Tamuik.lua#L76) Assaults, blood-reaping, blast, magic · conflict • CastedSpellFinished 5003, NPC.HateRandom |
| event\_timer · 31>72>77 | e.timer == "random" → spell\_set == 3 → (rand \< 85) and (rand \>= 70) | [L79 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Spirit_of_Tunik_Tamuik.lua#L79) Assaults, tainted, blast, mana • CastedSpellFinished 5002, NPC.HateRandom |
| event\_timer · 31>72>80 | e.timer == "random" → spell\_set == 3 → (rand \< 70) and (rand \>= 55) | [L82 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Spirit_of_Tunik_Tamuik.lua#L82) You're, control • CastedSpellFinished 5004, NPC.HateRandom |

## I03156

**Spirit of Tunik Tamuik** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Spirit_of_Tunik_Tamuik.lua)

NPC candidates 294343

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>6 | e.message:findi("hail") → not el:IsMobSpawnedByNpcTypeID(294574) and not el:IsMobSpawnedByNpcTypeID(294575) and not el:IsMobSpawnedByNpcTypeID(294339) and not el:IsMobSpawnedByNpcTypeID(294338) and not el:IsMobSpawnedByNpcTypeID(294341) | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Spirit_of_Tunik_Tamuik.lua#L7) Guardian, Righteousness, Vrex, Hand, forevermore, creations, sanctuary, creation, talented · standing, question |
| event\_say · 4>8 | e.message:findi("hail") → otherwise | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Spirit_of_Tunik_Tamuik.lua#L9) See source |
| event\_trade · 16 | ? #60220 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Spirit_of_Tunik_Tamuik.lua#L17) expected, finally, rest, stop • unique\_spawn #Spirit\_of\_Tunik\_Tamuik · 294577, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03115

**Stalwart Caretaker** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Stalwart_Caretaker.lua)

NPC candidates 294601

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Stalwart_Caretaker.lua#L3) purpose, almost, behind, blocks, worker |
| event\_trade · 8 | ? #60234 | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Stalwart_Caretaker.lua#L9) motions, towards, behind, passed, door • [L10 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Stalwart_Caretaker.lua#L10) research, mystery, glyphs, runed, solve • [L12 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Stalwart_Caretaker.lua#L12) Stone, against, grinds, slides, door, open |

## I03091

**Transcendent Acolyte** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523%2523Transcendent_Acolyte.lua)

NPC candidates 294590

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_combat · 9 | e.joined | set\_timer 'leash', 3 \* 1000 |
| event\_combat · 11 | otherwise | stop\_timer 'leash' |
| event\_hp · 17 | e.hp\_event == 50 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523%2523Transcendent_Acolyte.lua#L21) infuriated · variable • set\_timer 'infurate', 5 \* 1000 |
| event\_hp · 22 | e.hp\_event == 10 | [L26 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523%2523Transcendent_Acolyte.lua#L26) infuriated · variable • set\_timer 'infurate', 5 \* 1000 |
| event\_timer · 31 | e.timer == 'infurate' | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523%2523Transcendent_Acolyte.lua#L34) infuriated, longer · variable • stop\_timer e.timer |
| event\_timer · 35>36 | e.timer == 'leash' → NPC.X \< 460 or NPC.X \> 690 or NPC.Y \< -760 or NPC.Y \> -440 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_3 · 294597, 9 |

## I03116

**Transcendent Acolyte** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Transcendent_Acolyte.lua)

NPC candidates 294587

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_combat · 9 | e.joined | set\_timer 'leash', 3 \* 1000 |
| event\_combat · 11 | otherwise | stop\_timer 'leash' |
| event\_hp · 17 | e.hp\_event == 50 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Transcendent_Acolyte.lua#L21) infuriated · variable • set\_timer 'infurate', 5 \* 1000 |
| event\_hp · 22 | e.hp\_event == 10 | [L26 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Transcendent_Acolyte.lua#L26) infuriated · variable • set\_timer 'infurate', 5 \* 1000 |
| event\_timer · 31 | e.timer == 'infurate' | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Transcendent_Acolyte.lua#L34) infuriated, longer · variable • stop\_timer e.timer |
| event\_timer · 35>36 | e.timer == 'leash' → NPC.X \< 200 or NPC.X \> 500 or NPC.Y \> -30 or NPC.Y \< -250 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_3 · 294597, 9 |

## I03117

**Transcendent Acolyte** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Transcendent_Acolyte_.lua)

NPC candidates 294588

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_combat · 9 | e.joined | set\_timer 'leash', 3 \* 1000 |
| event\_combat · 11 | otherwise | stop\_timer 'leash' |
| event\_hp · 17 | e.hp\_event == 50 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Transcendent_Acolyte_.lua#L21) infuriated · variable • set\_timer 'infurate', 5 \* 1000 |
| event\_hp · 22 | e.hp\_event == 10 | [L26 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Transcendent_Acolyte_.lua#L26) infuriated · variable • set\_timer 'infurate', 5 \* 1000 |
| event\_timer · 31 | e.timer == 'infurate' | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Transcendent_Acolyte_.lua#L34) infuriated, longer · variable • stop\_timer e.timer |
| event\_timer · 35>36 | e.timer == 'leash' → NPC.X \< 460 or NPC.X \> 690 or NPC.Y \< -760 or NPC.Y \> -440 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_3 · 294597, 9 |

## I03157

**Transcendent Acolyte** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Transcendent_Acolyte.lua)

NPC candidates 294509

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_combat · 9 | e.joined | set\_timer 'leash', 3 \* 1000 |
| event\_combat · 11 | otherwise | stop\_timer 'leash' |
| event\_hp · 17 | e.hp\_event == 50 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Transcendent_Acolyte.lua#L21) infuriated · variable • set\_timer 'infurate', 5 \* 1000 |
| event\_hp · 22 | e.hp\_event == 10 | [L26 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Transcendent_Acolyte.lua#L26) infuriated · variable • set\_timer 'infurate', 5 \* 1000 |
| event\_timer · 31 | e.timer == 'infurate' | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Transcendent_Acolyte.lua#L34) infuriated, longer · variable • stop\_timer e.timer |
| event\_timer · 35>36 | e.timer == 'leash' → NPC.X \< -35 or NPC.X \> 120 or NPC.Y \> -100 or NPC.Y \< -310 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_3 · 294597, 9 |

## I03158

**Transcendent Acolyte** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Transcendent_Acolyte_.lua)

NPC candidates 294589

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_combat · 9 | e.joined | set\_timer 'leash', 3 \* 1000 |
| event\_combat · 11 | otherwise | stop\_timer 'leash' |
| event\_hp · 17 | e.hp\_event == 50 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Transcendent_Acolyte_.lua#L21) infuriated · variable • set\_timer 'infurate', 5 \* 1000 |
| event\_hp · 22 | e.hp\_event == 10 | [L26 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Transcendent_Acolyte_.lua#L26) infuriated · variable • set\_timer 'infurate', 5 \* 1000 |
| event\_timer · 31 | e.timer == 'infurate' | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Transcendent_Acolyte_.lua#L34) infuriated, longer · variable • stop\_timer e.timer |
| event\_timer · 35>36 | e.timer == 'leash' → NPC.X \< 460 or NPC.X \> 690 or NPC.Y \< -760 or NPC.Y \> -440 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_death\_complete · - | — | signal #Trigger\_Ikkinz\_3 · 294597, 9 |
| event\_death\_complete · - | — | [L48 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Transcendent_Acolyte_.lua#L48) Guardian, Transcendence, nonetheless, mysterious, diversion, important, glimpses |

## I03118

**Trigger Ikkinz 1** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Trigger_Ikkinz_1.lua)

NPC candidates 294141

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 doorman · 294632, 0, 0, 218, -336, -2.77, 0.00 |
| event\_spawn · - | — | spawn2 doorman · 294632, 0, 0, 90, -412, -2.77, 0.00 |
| event\_spawn · - | — | spawn2 doorman · 294633, 0, 0, 240, -496, -2.87, 0.00 |
| event\_spawn · - | — | set\_timer "checkdoors", 5 \* 1000 |
| event\_timer · 23 | e.timer == "checkdoors" | stop\_timer e.timer • signal #Trigger\_Ikkinz\_1 · 294141, 1 |
| event\_signal · 30 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294574) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294338) | depop\_all 294632 |
| event\_signal · 40 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294339) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294575) | depop\_all 294633 |

## I03119

**Trigger Ikkinz 2** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Trigger_Ikkinz_2.lua)

NPC candidates 294142

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 5 | e.signal == 1 | set\_timer "kyv1", math.random(450,630) \* 1000 • set\_timer "pixtt1", math.random(60,360) \* 1000 |
| event\_signal · 9 | e.signal == 2 | set\_timer "kyv2", math.random(450,630) \* 1000 • set\_timer "pixtt2", math.random(60,360) \* 1000 |
| event\_signal · 13 | e.signal == 3 | set\_timer "kyv3", math.random(450,630) \* 1000 • set\_timer "pixtt3", math.random(60,360) \* 1000 |
| event\_signal · 19 | counter == 3 | stop\_timer "kyv1" • stop\_timer "kyv2" • stop\_timer "kyv3" • stop\_timer "pixtt1" • stop\_timer "pixtt2" • stop\_timer "pixtt3" |
| event\_signal · 19>27 | counter == 3 → dz.valid | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Trigger_Ikkinz_2.lua#L34) Tri, Fate, Hunters, Though, Congratulations, replacements, defeated, finished, progress, tri-fate • spawn2 a\_pile\_of\_bones · 294143, 0, 0, 477, -593, -50, 256 • spawn2 a\_pile\_of\_bones · 294144, 0, 0, 477, -638, -50, 256 |
| event\_timer · - | — | [L41 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Trigger_Ikkinz_2.lua#L41) Sensing, Flesh, Hunter, reinforcement, opportunity, location, unseen, calls |
| event\_timer · 42 | e.timer=="kyv1" | stop\_timer "kyv1" • stop\_timer "pixtt1" • spawn2 #Flesh\_Hunter · 294624, 0, 0, 623, -559, -46, 384 |
| event\_timer · 47 | e.timer=="kyv2" | stop\_timer "kyv2" • stop\_timer "pixtt2" • spawn2 Flesh\_Hunter · 294135, 0, 0, 623, -483, -46, 384 |
| event\_timer · 52 | e.timer=="kyv3" | stop\_timer "kyv3" • stop\_timer "pixtt3" • spawn2 Flesh\_Hunter\_ · 294625, 0, 0, 623, -634, -46, 384 |
| event\_timer · 57 | e.timer=="pixtt1" | spawn2 Pixtt\_Annuller · 294148, 0, 0, 485, -560, -50, 126 |
| event\_timer · 59 | e.timer=="pixtt2" | spawn2 Pixtt\_Annuller · 294149, 0, 0, 485, -481, -50, 126 |
| event\_timer · 61 | e.timer=="pixtt3" | spawn2 Pixtt\_Annuller · 294147, 0, 0, 485, -636, -50, 126 |

## I03120

**Trigger Ikkinz 3** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Trigger_Ikkinz_3.lua)

NPC candidates 294597

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 doorman · 294632, 0, 0, 726, -713, -50, 386 |
| event\_spawn · - | — | spawn2 doorman · 294632, 0, 0, 659, -213, -50, 120 |
| event\_spawn · - | — | set\_timer "checkdoors", 5 \* 1000 |
| event\_signal · 18>21 | e.signal == 9 → not el:IsMobSpawnedByNpcTypeID(294590) and not el:IsMobSpawnedByNpcTypeID(294587) and not el:IsMobSpawnedByNpcTypeID(294588) and not el:IsMobSpawnedByNpcTypeID(294509) and not el:IsMobSpawnedByNpcTypeID(294589) | depop\_all 294632 |
| event\_signal · 30 | counter == 4 | spawn2 Vrex\_Xalkak\`s\_Marauder · 294594, 0, 0, 534, -210, -50, 144 |
| event\_timer · 36 | e.timer == "checkdoors" | stop\_timer e.timer |

## I03121

**Trigger Ikkinz 4** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Trigger_Ikkinz_4.lua)

NPC candidates 294614

**Inputs** · return

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | spawn2 doorman · 294632, 0, 0, 218, -336, -2.77, 0.00 |
| event\_spawn · - | — | spawn2 doorman · 294632, 0, 0, 90, -412, -2.77, 0.00 |
| event\_spawn · - | — | spawn2 doorman · 294633, 0, 0, 240, -496, -2.87, 0.00 |
| event\_spawn · - | — | spawn2 doorman · 294634, 0, 0, 496, -501, -50, 0.00 |
| event\_spawn · - | — | spawn2 doorman · 294634, 0, 0, 499, -478, -50, 0.00 |
| event\_spawn · - | — | spawn2 doorman · 294635, 0, 0, 656, -237, -50, 0.00 |
| event\_spawn · - | — | spawn2 doorman · 294635, 0, 0, 656, -187, -50, 0.00 |
| event\_spawn · - | — | spawn2 doorman · 294636, 0, 0, 719, -730, -50, 376 |
| event\_spawn · - | — | spawn2 doorman · 294636, 0, 0, 719, -700, -50, 376 |
| event\_spawn · - | — | set\_timer "checkdoors", 5 \* 1000 |
| event\_timer · 44 | e.timer == "checkdoors" | stop\_timer e.timer • signal #Trigger\_Ikkinz\_4 · 294614, 1 |
| event\_signal · 54 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294591) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294592) | depop\_all 294632 |
| event\_signal · 60 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294602) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294603) | depop\_all 294633 |
| event\_signal · 66 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294604) | depop\_all 294634 • set\_proximity NPC.X-50, NPC.X+50, NPC.Y-70, NPC.Y+70, -999999, 999999, true |
| event\_signal · 74 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294613) | depop\_all 294635 |
| event\_signal · 78 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294610) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(294611) | depop\_all 294636 |
| event\_proximity\_say · 89 | e.message:findi("return") | MovePCInstance 294, instance\_id, 500, -615, -50, 286 |

## I03122

**Trigger Ikkinz 5** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Trigger_Ikkinz_5.lua)

Empty file. No dialogue inferred.

## I03123

**Visionary of Glory** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Visionary_of_Glory.lua)

NPC candidates 294580

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_hp · 7 | e.hp\_event == 50 | [L9 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Visionary_of_Glory.lua#L9) Visionary, Glory, infuriated • set\_next\_hp\_event 40 |
| event\_hp · 11 | e.hp\_event == 40 | [L13 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Visionary_of_Glory.lua#L13) Visionary, Glory, infuriated, longer • set\_next\_hp\_event 10 |
| event\_hp · 15 | e.hp\_event == 10 | [L17 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Visionary_of_Glory.lua#L17) Visionary, Glory, infuriated |
| event\_combat · 22 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 25 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 32 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 32>34 | e.timer=="OOBcheck" → NPC.X \< -35 or NPC.X \> 120 or NPC.Y \> -100 or NPC.Y \< -310 | CastSpell 3791, NPC.ID |
| event\_timer · 32>38 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I03124

**Visionary of Glory** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Visionary_of_Glory_.lua)

NPC candidates 294581

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_hp · 7 | e.hp\_event == 50 | [L9 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Visionary_of_Glory_.lua#L9) Visionary, Glory, infuriated • set\_next\_hp\_event 40 |
| event\_hp · 11 | e.hp\_event == 40 | [L13 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Visionary_of_Glory_.lua#L13) Visionary, Glory, infuriated, longer • set\_next\_hp\_event 10 |
| event\_hp · 15 | e.hp\_event == 10 | [L17 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Visionary_of_Glory_.lua#L17) Visionary, Glory, infuriated |
| event\_combat · 22 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 25 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 32 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 32>34 | e.timer=="OOBcheck" → NPC.X \< 200 or NPC.X \> 500 or NPC.Y \> -30 or NPC.Y \< -250 | CastSpell 3791, NPC.ID |
| event\_timer · 32>38 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I03159

**Visionary of Glory** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Visionary_of_Glory.lua)

NPC candidates 294404

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 50 |
| event\_hp · 7 | e.hp\_event == 50 | [L9 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Visionary_of_Glory.lua#L9) Visionary, Glory, infuriated • set\_next\_hp\_event 40 |
| event\_hp · 11 | e.hp\_event == 40 | [L13 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Visionary_of_Glory.lua#L13) Visionary, Glory, infuriated, longer • set\_next\_hp\_event 10 |
| event\_hp · 15 | e.hp\_event == 10 | [L17 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Visionary_of_Glory.lua#L17) Visionary, Glory, infuriated |
| event\_combat · 22 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 25 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 32 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 32>34 | e.timer=="OOBcheck" → NPC.X \< -35 or NPC.X \> 120 or NPC.Y \> -100 or NPC.Y \< -310 | CastSpell 3791, NPC.ID |
| event\_timer · 32>38 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I03125

**Vrex Xalkak Nixki** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Vrex_Xalkak_Nixki.lua)

NPC candidates 294595

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "hpflux", 5 \* 1000 |
| event\_spawn · - | — | set\_next\_hp\_event 4 |
| event\_hp · 9 | e.hp\_event == 4 | [L11 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Vrex_Xalkak_Nixki.lua#L11) infuriated · variable • set\_timer "removeae", 5 \* 1000 |
| event\_combat · 17 | e.joined | set\_timer "OOBcheck", 3 \* 1000 • stop\_timer "hpflux" |
| event\_combat · 20 | otherwise | stop\_timer "OOBcheck" • set\_timer "hpflux", 5 \* 1000 |
| event\_timer · 28 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 28>30 | e.timer=="OOBcheck" → NPC.X \< 500 or NPC.X \> 700 or NPC.Y \> -120 or NPC.Y \< -300 | CastSpell 3791, NPC.ID |
| event\_timer · 28>34 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 37>38 | e.timer=="hpflux" → NPC.HPRatio \< 10 | SetHP 3300000 |
| event\_timer · 37>40 | e.timer=="hpflux" → otherwise | SetHP 165000 |
| event\_timer · 43 | e.timer=="removeae" | [L45 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Vrex_Xalkak_Nixki.lua#L45) infuriated, longer · variable • stop\_timer "removeae" |
| event\_death\_complete · - | — | spawn2 a\_pile\_of\_bones · 294596, 0, 0, 519, -247, -50, 70 |
| event\_death\_complete · - | — | spawn2 a\_pile\_of\_bones · 294596, 0, 0, 521, -156, -50, 170 |
| event\_death\_complete · - | — | spawn2 a\_pile\_of\_bones · 294596, 0, 0, 556, -266, -50, 486 |
| event\_death\_complete · - | — | spawn2 a\_pile\_of\_bones · 294596, 0, 0, 618, -232, -50, 4 |
| event\_death\_complete · - | — | signal lockout\_ikkinz · 294631, 6 |
| event\_death\_complete · - | — | [L57 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/%2523Vrex_Xalkak_Nixki.lua#L57) Vrex, Xalkak, Nixki, Congratulations, difficult, defeated, guardian, sentinel, another |

## I03160

**Vrex Xalkak-s Marauder** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/Vrex_Xalkak-s_Marauder.lua)

Empty file. No dialogue inferred.

## I03130

**Vrex Xalkak\`s Sentinel** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua)

NPC candidates 294593

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 25 | qglobals\[instance\_id .. "vrexkill1"\] ==nil | pick\_class pick\_class • set\_global instance\_id .. "vrexkill1", tostring(random\_class), 3, "H6" |
| event\_death\_complete · 33 | qglobals\[instance\_id .. "vrexkill1"\] == tostring(player.Class) | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L34) sentinel's, defeated, ground, rubble, drops • signal #Trigger\_Ikkinz\_3 · 294597, 1, 0 |
| event\_death\_complete · 36 | otherwise | [L37 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L37) insufficient, sentinel, defeat, skills · hunt • [L71 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L71) reforming • spawn2 Vrex\_Xalkak\`s\_Sentinel · 294593, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 36>38 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "1" | [L39 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L39) creature, brawn, brute, fears, force |
| event\_death\_complete · 36>40 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "2" | [L41 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L41) celestial, creature, spirits, dread |
| event\_death\_complete · 36>42 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "3" | [L43 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L43) creature, daunts, blade, holy |
| event\_death\_complete · 36>44 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "4" | [L45 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L45) creature, blades, fears, shots, fast |
| event\_death\_complete · 36>46 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "5" | [L47 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L47) creature, appears, dreads, strike, death · conflict |
| event\_death\_complete · 36>48 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "6" | [L49 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L49) creature, nature, power, seems, face |
| event\_death\_complete · 36>50 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "7" | [L51 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L51) tranquility, creature, focused, fears |
| event\_death\_complete · 36>52 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "8" | [L53 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L53) foreboding, creature, melody, fears |
| event\_death\_complete · 36>54 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "9" | [L55 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L55) anything, creature, ignores, behind |
| event\_death\_complete · 36>56 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "10" | [L57 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L57) appearance, talismans, creature, cringe, sense |
| event\_death\_complete · 36>58 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "11" | [L59 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L59) creature, cowers, death, doom · conflict |
| event\_death\_complete · 36>60 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "12" | [L61 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L61) elements, falters, struck, power |
| event\_death\_complete · 36>62 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "13" | [L63 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L63) vulnerable, creature, elements, summoned, appears |
| event\_death\_complete · 36>64 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "14" | [L65 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L65) creature's, vulnerable, body, mind |
| event\_death\_complete · 36>66 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "15" | [L67 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L67) creature, savagery, gashes, fears, feral |
| event\_death\_complete · 36>68 | otherwise → qglobals\[instance\_id .. "vrexkill1"\] == "16" | [L69 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294593.lua#L69) creature, blades, heavy, shies |
| event\_timer · 97 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 97>99 | e.timer=="OOBcheck" → NPC.X \< 500 or NPC.X \> 700 or NPC.Y \> -120 or NPC.Y \< -300 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_timer · 97>104 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 111 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 113 | otherwise | stop\_timer "OOBcheck" |

## I03131

**Vrex Xalkak\`s Sentinel** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua)

NPC candidates 294598

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 25 | qglobals\[instance\_id .. "vrexkill2"\] ==nil | pick\_class pick\_class • set\_global instance\_id .. "vrexkill2", tostring(random\_class), 3, "H6" |
| event\_death\_complete · 33 | qglobals\[instance\_id .. "vrexkill2"\] == tostring(player.Class) | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L34) sentinel's, defeated, ground, rubble, drops • signal #Trigger\_Ikkinz\_3 · 294597, 1, 0 |
| event\_death\_complete · 36 | otherwise | [L37 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L37) insufficient, sentinel, defeat, skills · hunt • [L71 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L71) reforming • spawn2 Vrex\_Xalkak\`s\_Sentinel · 294593, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 36>38 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "1" | [L39 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L39) creature, brawn, brute, fears, force |
| event\_death\_complete · 36>40 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "2" | [L41 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L41) celestial, creature, spirits, dread |
| event\_death\_complete · 36>42 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "3" | [L43 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L43) creature, daunts, blade, holy |
| event\_death\_complete · 36>44 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "4" | [L45 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L45) creature, blades, fears, shots, fast |
| event\_death\_complete · 36>46 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "5" | [L47 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L47) creature, appears, dreads, strike, death · conflict |
| event\_death\_complete · 36>48 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "6" | [L49 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L49) creature, nature, power, seems, face |
| event\_death\_complete · 36>50 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "7" | [L51 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L51) tranquility, creature, focused, fears |
| event\_death\_complete · 36>52 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "8" | [L53 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L53) foreboding, creature, melody, fears |
| event\_death\_complete · 36>54 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "9" | [L55 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L55) anything, creature, ignores, behind |
| event\_death\_complete · 36>56 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "10" | [L57 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L57) appearance, talismans, creature, cringe, sense |
| event\_death\_complete · 36>58 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "11" | [L59 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L59) creature, cowers, death, doom · conflict |
| event\_death\_complete · 36>60 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "12" | [L61 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L61) elements, falters, struck, power |
| event\_death\_complete · 36>62 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "13" | [L63 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L63) vulnerable, creature, elements, summoned, appears |
| event\_death\_complete · 36>64 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "14" | [L65 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L65) creature's, vulnerable, body, mind |
| event\_death\_complete · 36>66 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "15" | [L67 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L67) creature, savagery, gashes, fears, feral |
| event\_death\_complete · 36>68 | otherwise → qglobals\[instance\_id .. "vrexkill2"\] == "16" | [L69 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294598.lua#L69) creature, blades, heavy, shies |
| event\_timer · 97 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 97>99 | e.timer=="OOBcheck" → NPC.X \< 500 or NPC.X \> 700 or NPC.Y \> -120 or NPC.Y \< -300 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_timer · 97>104 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 111 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 113 | otherwise | stop\_timer "OOBcheck" |

## I03132

**Vrex Xalkak\`s Sentinel** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua)

NPC candidates 294599

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 25 | qglobals\[instance\_id .. "vrexkill4"\] ==nil | pick\_class pick\_class • set\_global instance\_id .. "vrexkill4", tostring(random\_class), 3, "H6" |
| event\_death\_complete · 33 | qglobals\[instance\_id .. "vrexkill4"\] == tostring(player.Class) | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L34) sentinel's, defeated, ground, rubble, drops • signal #Trigger\_Ikkinz\_3 · 294597, 1, 0 |
| event\_death\_complete · 36 | otherwise | [L37 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L37) insufficient, sentinel, defeat, skills · hunt • [L71 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L71) reforming • spawn2 Vrex\_Xalkak\`s\_Sentinel · 294593, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 36>38 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "1" | [L39 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L39) creature, brawn, brute, fears, force |
| event\_death\_complete · 36>40 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "2" | [L41 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L41) celestial, creature, spirits, dread |
| event\_death\_complete · 36>42 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "3" | [L43 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L43) creature, daunts, blade, holy |
| event\_death\_complete · 36>44 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "4" | [L45 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L45) creature, blades, fears, shots, fast |
| event\_death\_complete · 36>46 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "5" | [L47 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L47) creature, appears, dreads, strike, death · conflict |
| event\_death\_complete · 36>48 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "6" | [L49 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L49) creature, nature, power, seems, face |
| event\_death\_complete · 36>50 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "7" | [L51 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L51) tranquility, creature, focused, fears |
| event\_death\_complete · 36>52 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "8" | [L53 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L53) foreboding, creature, melody, fears |
| event\_death\_complete · 36>54 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "9" | [L55 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L55) anything, creature, ignores, behind |
| event\_death\_complete · 36>56 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "10" | [L57 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L57) appearance, talismans, creature, cringe, sense |
| event\_death\_complete · 36>58 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "11" | [L59 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L59) creature, cowers, death, doom · conflict |
| event\_death\_complete · 36>60 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "12" | [L61 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L61) elements, falters, struck, power |
| event\_death\_complete · 36>62 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "13" | [L63 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L63) vulnerable, creature, elements, summoned, appears |
| event\_death\_complete · 36>64 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "14" | [L65 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L65) creature's, vulnerable, body, mind |
| event\_death\_complete · 36>66 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "15" | [L67 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L67) creature, savagery, gashes, fears, feral |
| event\_death\_complete · 36>68 | otherwise → qglobals\[instance\_id .. "vrexkill4"\] == "16" | [L69 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294599.lua#L69) creature, blades, heavy, shies |
| event\_timer · 97 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 97>99 | e.timer=="OOBcheck" → NPC.X \< 500 or NPC.X \> 700 or NPC.Y \> -120 or NPC.Y \< -300 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_timer · 97>104 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 111 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 113 | otherwise | stop\_timer "OOBcheck" |

## I03133

**Vrex Xalkak\`s Sentinel** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua)

NPC candidates 294600

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 25 | qglobals\[instance\_id .. "vrexkill3"\] ==nil | pick\_class pick\_class • set\_global instance\_id .. "vrexkill3", tostring(random\_class), 3, "H6" |
| event\_death\_complete · 33 | qglobals\[instance\_id .. "vrexkill3"\] == tostring(player.Class) | [L34 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L34) sentinel's, defeated, ground, rubble, drops • signal #Trigger\_Ikkinz\_3 · 294597, 1, 0 |
| event\_death\_complete · 36 | otherwise | [L37 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L37) insufficient, sentinel, defeat, skills · hunt • [L71 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L71) reforming • spawn2 Vrex\_Xalkak\`s\_Sentinel · 294593, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · 36>38 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "1" | [L39 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L39) creature, brawn, brute, fears, force |
| event\_death\_complete · 36>40 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "2" | [L41 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L41) celestial, creature, spirits, dread |
| event\_death\_complete · 36>42 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "3" | [L43 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L43) creature, daunts, blade, holy |
| event\_death\_complete · 36>44 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "4" | [L45 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L45) creature, blades, fears, shots, fast |
| event\_death\_complete · 36>46 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "5" | [L47 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L47) creature, appears, dreads, strike, death · conflict |
| event\_death\_complete · 36>48 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "6" | [L49 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L49) creature, nature, power, seems, face |
| event\_death\_complete · 36>50 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "7" | [L51 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L51) tranquility, creature, focused, fears |
| event\_death\_complete · 36>52 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "8" | [L53 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L53) foreboding, creature, melody, fears |
| event\_death\_complete · 36>54 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "9" | [L55 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L55) anything, creature, ignores, behind |
| event\_death\_complete · 36>56 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "10" | [L57 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L57) appearance, talismans, creature, cringe, sense |
| event\_death\_complete · 36>58 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "11" | [L59 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L59) creature, cowers, death, doom · conflict |
| event\_death\_complete · 36>60 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "12" | [L61 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L61) elements, falters, struck, power |
| event\_death\_complete · 36>62 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "13" | [L63 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L63) vulnerable, creature, elements, summoned, appears |
| event\_death\_complete · 36>64 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "14" | [L65 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L65) creature's, vulnerable, body, mind |
| event\_death\_complete · 36>66 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "15" | [L67 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L67) creature, savagery, gashes, fears, feral |
| event\_death\_complete · 36>68 | otherwise → qglobals\[instance\_id .. "vrexkill3"\] == "16" | [L69 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ikkinz/294600.lua#L69) creature, blades, heavy, shies |
| event\_timer · 97 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 97>99 | e.timer=="OOBcheck" → NPC.X \< 500 or NPC.X \> 700 or NPC.Y \> -120 or NPC.Y \< -300 | CastSpell 3791, NPC.ID • SetHP NPC.MaxHP |
| event\_timer · 97>104 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 111 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 113 | otherwise | stop\_timer "OOBcheck" |

