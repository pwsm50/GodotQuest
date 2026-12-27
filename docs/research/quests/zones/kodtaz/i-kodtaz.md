# kodtaz · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[293222](#i03694) · [293223](#i03695) · [a commanded guardian](#i03708) · [a compulsed umbrabasher](#i03709) · [a constrained aggressor](#i03710) · [a kyv eyegorger](#i03711) · [a kyv sightstalker](#i03712) · [a mastruq battlebrute](#i03713) · [a mastruq spiritscourge](#i03714) · [a noc bloodluster](#i03715) · [Ageless Relic Protector](#i03696) · [an enslaved spiritcrusher](#i03716) · [an ikaav binder](#i03717) · [an ikaav captor](#i03718) · [an ikaav detainer](#i03719) · [an ukun boneretriever](#i03720) · [Constrained Spiritscourge](#i03675) · [Controlled Spirithunter](#i03676) · [Gazak Klelkek](#i03697) · [Hexxt Deathaim](#i03677) · [Hexxt Markmaker](#i03678) · [Hexxt Spiritpillager](#i03679) · [Hexxt Warmonger](#i03680) · [Kenra Kalekkio](#i03698) · [Kevren Nalavat](#i03699) · [Maroley Nazuey](#i03700) · [Pixtt Airstrangler](#i03681) · [Pixtt Grand Summoner](#i03701) · [Pixtt High Summoner](#i03702) · [Pixtt Nemis](#i03703) · [Pixtt Neuromancer](#i03682) · [Pixtt Priest Summoner](#i03704) · [Pixtt Willbreaker](#i03683) · [player](#i03721) · [Rav Deathfang](#i03684) · [Rav Priest Guardian](#i03693) · [script init](#i03722) · [Sentinel of the Altar](#i03705) · [Subservient Punisher](#i03706) · [Tublik Narwethar](#i03707) · [Undari Perunea](#i03685) · [Zoner1](#i03686) · [Zoner2](#i03687) · [Zoner3](#i03688) · [Zoner4](#i03689) · [Zoner5](#i03690) · [Zoner6](#i03691) · [Zoner7](#i03692)

## I03694

**293222** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/293222.lua)

Empty file. No dialogue inferred.

## I03695

**293223** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/293223.lua)

Empty file. No dialogue inferred.

## I03708

**a commanded guardian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/a_commanded_guardian.lua)

NPC candidates 293017, 293086, 293133, 293101, 293004

See the source for control flow or shared behavior.

## I03709

**a compulsed umbrabasher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/a_compulsed_umbrabasher.lua)

NPC candidates 293096, 293093, 293149

See the source for control flow or shared behavior.

## I03710

**a constrained aggressor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/a_constrained_aggressor.lua)

NPC candidates 293084, 293016, 293018, 293100, 293014

See the source for control flow or shared behavior.

## I03711

**a kyv eyegorger** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/a_kyv_eyegorger.lua)

NPC candidates 293000, 293041, 293027, 293042, 293032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/a_kyv_eyegorger.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I03712

**a kyv sightstalker** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/a_kyv_sightstalker.lua)

NPC candidates 293006, 293097, 293099, 293003, 293038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/a_kyv_sightstalker.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I03713

**a mastruq battlebrute** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/a_mastruq_battlebrute.lua)

NPC candidates 293034, 293029, 293056

See the source for control flow or shared behavior.

## I03714

**a mastruq spiritscourge** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/a_mastruq_spiritscourge.lua)

NPC candidates 293064, 293136, 293009

See the source for control flow or shared behavior.

## I03715

**a noc bloodluster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/a_noc_bloodluster.lua)

NPC candidates 293053, 293048, 293036

See the source for control flow or shared behavior.

## I03696

**Ageless Relic Protector** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Ageless_Relic_Protector.lua)

Empty file. No dialogue inferred.

## I03716

**an enslaved spiritcrusher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/an_enslaved_spiritcrusher.lua)

NPC candidates 293021, 293087, 293137, 293005

See the source for control flow or shared behavior.

## I03717

**an ikaav binder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/an_ikaav_binder.lua)

NPC candidates 293013, 293039, 293025, 293045

See the source for control flow or shared behavior.

## I03718

**an ikaav captor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/an_ikaav_captor.lua)

NPC candidates 293081, 293070, 293085, 293054, 293129

See the source for control flow or shared behavior.

## I03719

**an ikaav detainer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/an_ikaav_detainer.lua)

NPC candidates 293108, 293063, 293023, 293007, 293127

See the source for control flow or shared behavior.

## I03720

**an ukun boneretriever** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/an_ukun_boneretriever.lua)

NPC candidates 293055, 293033, 293015

See the source for control flow or shared behavior.

## I03675

**Constrained Spiritscourge** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Constrained_Spiritscourge.lua)

NPC candidates 293190

See the source for control flow or shared behavior.

## I03676

**Controlled Spirithunter** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Controlled_Spirithunter.lua)

NPC candidates 293191

See the source for control flow or shared behavior.

## I03697

**Gazak Klelkek** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua)

NPC candidates 293117

**Inputs** · hail / undo(.\*)attention / Diabolic(.\*)Destroyer / eradicate(.\*)beast / ready(.\*)proceed

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L10) Ikkinz, Chambers, Singular |
| event\_say · 32>33 | e.message:findi("hail") → not has\_kevren\_flag | [L34 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L34) Gazak, Klelkek, Kevren, Nalavat, adventurer, assistance, proceeding, anything, speaking · directions, question |
| event\_say · 32>35 | e.message:findi("hail") → not finished\_first\_trial | [L36 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L36) \[undo attention\] · Gazak, Klelkek, Temple, Singular, Legion, Mata, Muram, Kevren, information, collecting, attention, ourselves, already · variable • [L36 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L36) attention, undo |
| event\_say · 32>37 | e.message:findi("hail") → otherwise | [L38 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L38) \[eradicate the beast\] · Gazak, Klelkek, Though, Kevren, Nalavat, completed, eradicate, ferocious, anything, already · request · variable • [L38 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L38) eradicate, beast |
| event\_say · 40>41 | e.message:findi("undo(.\*)attention") → not has\_kevren\_flag | [L42 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L42) Gazak, Klelkek, Kevren, Nalavat, probably, doesn't, suppose, matter, can't · directions, question |
| event\_say · 40>43 | e.message:findi("undo(.\*)attention") → otherwise | [L44 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L44) \[Diabolic Destroyer\] · Gazak, Klelkek, Certainly, Muramites, Diabolic, Destroyer, abominations, artifacts, spiritual, assigned, controls · request, question · variable • [L44 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L44) Diabolic, Destroyer |
| event\_say · 46>47 | e.message:findi("Diabolic(.\*)Destroyer") → not has\_kevren\_flag | [L48 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L48) Gazak, Klelkek, Kevren, Nalavat, information, probably, learn, north, speak · directions, standing |
| event\_say · 46>49 | e.message:findi("Diabolic(.\*)Destroyer") → otherwise | [L50 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L50) \[eradicate the beast\] · Gazak, Klelkek, Muramites, collective, artifacts, eradicate, reinforce, artifact · request · variable • [L50 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L50) eradicate, beast |
| event\_say · 52>53 | e.message:findi("eradicate(.\*)beast") → not has\_kevren\_flag | [L54 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L54) Gazak, Klelkek, You're, Kevren, Nalavat, interested, eradicate, trials, beast, ready · directions |
| event\_say · 52>55 | e.message:findi("eradicate(.\*)beast") → otherwise | [L56 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L56) \[ready to proceed\] · Gazak, Klelkek, Temple, Singular, Diabolic, Destroyer, artifact, chambers, entrance, powerful, allowed · request, hunt, directions · variable • [L56 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L56) proceed, ready • set\_data preflag\_key, "1" |
| event\_say · 59>60 | e.message:findi("ready(.\*)proceed") → not is\_gm and not has\_kevren\_flag | [L61 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L61) Gazak, Klelkek, Kevren, Nalavat, anything, believe, proceed, really, return · request, directions |
| event\_say · 59>62 | e.message:findi("ready(.\*)proceed") → not is\_gm and eq.get\_data(preflag\_key) == "" | [L63 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L63) \[Diabolic Destroyer\] · Gazak, Klelkek, Ready, Diabolic, Destroyer, haven't, proceed, spoken, can't, says · question · variable • [L63 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L63) Diabolic, Destroyer |
| event\_say · 59>64 | e.message:findi("ready(.\*)proceed") → not is\_gm and player.GroupMemberCount \< 2 | [L65 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L65) dangerous, comrades, perilous, friends, journey · directions |
| event\_say · 59>66 | e.message:findi("ready(.\*)proceed") → not is\_gm and player:DoesAnyPartyMemberHaveLockout(expedition\_name, "Replay Timer", 6) | [L67 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L67) Gazak, Klelkek, expedition, recently, someone, afraid, allow |
| event\_say · 59>68 | e.message:findi("ready(.\*)proceed") → otherwise | [L69 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L69) Gazak, Klelkek, brotherhood, journey, awaits, temple, meets · directions · variable |
| event\_trade · 84 | ? #60152 |  |
| event\_trade · 84>85 | ? #60152 → has\_kevren\_flag | [L86 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L86) Gazak, Klelkek, Though, Nicely, Kevren, information, adventurer, aggressor, continue, against · request · variable |
| event\_trade · 84>85>87 | ? #60152 → has\_kevren\_flag → not finished\_first\_trial | set\_global "ikky", "2", 5, "F" • AddEXP 1 |
| event\_trade · 84>91 | ? #60152 → otherwise | [L92 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Gazak_Klelkek.lua#L92) Gazak, Klelkek, Kevren, Nalavat, appreciate, actually, received, present, accept · gratitude • SummonItem ? #60152 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03677

**Hexxt Deathaim** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Hexxt_Deathaim.lua)

NPC candidates 293195

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Hexxt_Deathaim.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I03678

**Hexxt Markmaker** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Hexxt_Markmaker.lua)

NPC candidates 293196

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Hexxt_Markmaker.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I03679

**Hexxt Spiritpillager** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Hexxt_Spiritpillager.lua)

NPC candidates 293197

See the source for control flow or shared behavior.

## I03680

**Hexxt Warmonger** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Hexxt_Warmonger.lua)

NPC candidates 293198

See the source for control flow or shared behavior.

## I03698

**Kenra Kalekkio** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua)

NPC candidates 293118

**Inputs** · hail / final(.\*)test / three(.\*)beast / prove / recover(.\*)relic / ready(.\*)begin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L4 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L4) Ikkinz, Chambers, Tri, Fates, tri-fates |
| event\_say · 26>27 | e.message:findi("hail") → not has\_kevren\_flag | [L28 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L28) Kenra, Kalekkio, Kevren, adventurer, fearsome, invaders, another, looking · directions, question · variable |
| event\_say · 26>29 | e.message:findi("hail") → not finished\_first\_trial | [L30 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L30) Kenra, Kalekkio, Gazak, Klelkek, understand, important, business, complete, startled · directions, question |
| event\_say · 26>31 | e.message:findi("hail") → not finished\_second\_trial | [L32 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L32) Kenra, Kalekkio, Maroley, Nazuey, understand, important, business, complete, startled · directions, question |
| event\_say · 26>33 | e.message:findi("hail") → not finished\_third\_trial | [L34 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L34) \[final test\] · Kenra, Kalekkio, Temple, Tri, Fates, completing, considered, expecting, tri-fates, complete · variable • [L34 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L34) final, test |
| event\_say · 26>35 | e.message:findi("hail") → otherwise | [L36 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L36) \[prove yourself\] · Kenra, Kalekkio, Though, preparations, abilities, completed, continue, yourself · variable • [L36 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L36) yourself, prove |
| event\_say · 38>39 | e.message:findi("final(.\*)test") → not has\_kevren\_flag | [L40 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L40) Kenra, Kalekkio, Impossible, You're, Kevren, Nalavat, preparations, simpleminded, incredibly, attempt, correct · directions, question |
| event\_say · 38>41 | e.message:findi("final(.\*)test") → not finished\_first\_trial | [L42 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L42) Kenra, Kalekkio, Gazak, Klelkek, Temple, Singular, information, finished, possibly, haven't, can't |
| event\_say · 38>43 | e.message:findi("final(.\*)test") → not finished\_second\_trial | [L44 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L44) Kenra, Kalekkio, Temple, Twin, Struggles, Maroley, Nazuey, completing, completed, believe, haven't, second |
| event\_say · 38>45 | e.message:findi("final(.\*)test") → otherwise | [L46 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L46) \[three beasts\] · Kenra, Kalekkio, Time, Temple, Tri, Fates, combination, creatures, dangerous, encounter, tri-fates · conflict · variable • [L46 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L46) beasts, three |
| event\_say · 48>49 | e.message:findi("three(.\*)beast") → not has\_kevren\_flag | [L50 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L50) Kenra, Kalekkio, Kevren, Nalavat, preparations, seriously, anything, wouldn't, haven't · directions |
| event\_say · 48>51 | e.message:findi("three(.\*)beast") → not finished\_first\_trial | [L52 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L52) Kenra, Kalekkio, Three, Gazak, Klelkek, Temple, Singular, anything, complete, thinking, haven't, beasts · directions, question |
| event\_say · 48>53 | e.message:findi("three(.\*)beast") → not finished\_second\_trial | [L54 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L54) Kenra, Kalekkio, Slow, You're, Maroley, Nazuey, Temple, Twin, Struggles, talking, finish, moment, second, beast · directions |
| event\_say · 48>55 | e.message:findi("three(.\*)beast") → otherwise | [L56 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L56) \[prove yourself\] · Kenra, Kalekkio, Tri, Fates, Wayfarers, Brotherhood, tri-fates, recruits, victims', yourself, ability · hunt, standing, conflict, question · variable • [L56 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L56) yourself, prove |
| event\_say · 58>59 | e.message:findi("prove") → not has\_kevren\_flag | [L60 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L60) Kenra, Kalekkio, Kevren, Nalavat, information, yourself, reason, trials, allow · directions |
| event\_say · 58>61 | e.message:findi("prove") → not finished\_first\_trial | [L62 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L62) Kenra, Kalekkio, Gazak, Klelkek, Temple, Singular, completing, completed, anything, yourself, haven't · directions |
| event\_say · 58>63 | e.message:findi("prove") → not finished\_second\_trial | [L64 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L64) Kenra, Kalekkio, Maroley, Nazuey, Temple, Twin, Struggles, anything, capable, finding, willing, finish |
| event\_say · 58>65 | e.message:findi("prove") → otherwise | [L66 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L66) \[recover the relics\] · Kenra, Kalekkio, Wayfarers, Brotherhood, unstoppable, extremely, accuracy, guarding, allowed · request · variable • [L66 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L66) recover, relics · request |
| event\_say · 68>69 | e.message:findi("recover(.\*)relic") → not has\_kevren\_flag | [L70 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L70) Kenra, Kalekkio, Kevren, Nalavat, information, collecting, recovering, artifacts, important · directions |
| event\_say · 68>71 | e.message:findi("recover(.\*)relic") → not finished\_first\_trial | [L72 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L72) Kenra, Kalekkio, Gazak, Klelkek, Temple, Singular, exciting, finished, haven't, recover, relics · request |
| event\_say · 68>73 | e.message:findi("recover(.\*)relic") → not finished\_second\_trial | [L74 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L74) Kenra, Kalekkio, Maroley, Nazuey, Temple, Twin, Struggles, information, complete, recover, relics, second · request, directions |
| event\_say · 68>75 | e.message:findi("recover(.\*)relic") → otherwise | [L76 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L76) \[ready to begin\] · Kenra, Kalekkio, Muramites, Temple, Tri, Fates, concerning, tri-fates, chambers, entrance, capable · request, hunt · variable • [L76 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L76) begin, ready • set\_data preflag\_key, "1" |
| event\_say · 79>80 | e.message:findi("ready(.\*)begin") → not has\_kevren\_flag | [L81 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L81) Kenra, Kalekkio, You're, Kevren, Nalavat, preparations, anything, haven't, talking, trials · request, directions |
| event\_say · 79>82 | e.message:findi("ready(.\*)begin") → not finished\_first\_trial | [L83 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L83) Kenra, Kalekkio, That's, Gazak, Klelkek, Temple, Singular, anything, except, begin, guide, ready · directions |
| event\_say · 79>84 | e.message:findi("ready(.\*)begin") → not finished\_second\_trial | [L85 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L85) Kenra, Kalekkio, Maroley, Nazuey, Temple, Twin, Struggles, information, anything, believe, finish, second · request, directions, question |
| event\_say · 79>86 | e.message:findi("ready(.\*)begin") → not is\_gm and eq.get\_data(preflag\_key) == "" | [L87 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L87) \[final test\] · Kenra, Kalekkio, anything, begin, final, ready, says · question · variable • [L87 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L87) final, test |
| event\_say · 79>88 | e.message:findi("ready(.\*)begin") → not is\_gm and player.GroupMemberCount \< 2 | [L89 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L89) dangerous, comrades, perilous, friends, journey · directions |
| event\_say · 79>90 | e.message:findi("ready(.\*)begin") → not is\_gm and player:DoesAnyPartyMemberHaveLockout(expedition\_name, "Replay Timer", 6) | [L91 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L91) Kenra, Kalekkio, expedition, recently, someone, afraid, allow |
| event\_say · 79>92 | e.message:findi("ready(.\*)begin") → otherwise | [L93 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L93) Kenra, Kalekkio, hopefully, recovered, journeys, passed, relics · variable |
| event\_trade · 112 | ? #60154 |  |
| event\_trade · 112>113 | ? #60154 → not has\_kevren\_flag | [L114 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L114) Kenra, Kalekkio, Kevren, Nalavat, According, adventurer, abilities, complete, finished, previous · request • SummonItem ? #60154 |
| event\_trade · 112>116 | ? #60154 → not finished\_first\_trial | [L117 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L117) Kenra, Kalekkio, Gazak, Klelkek, abilities, finishing, complete, inquire, accept • SummonItem ? #60154 |
| event\_trade · 112>119 | ? #60154 → not finished\_second\_trial | [L120 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L120) Kenra, Kalekkio, Maroley, Nazuey, however, accept, fought, proven, second · directions • SummonItem ? #60154 |
| event\_trade · 112>122 | ? #60154 → otherwise | [L123 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kenra_Kalekkio.lua#L123) Kenra, Kalekkio, Congratulations, Kevren, expectations, astounded, completed, continue, beyond · request · variable |
| event\_trade · 112>122>124 | ? #60154 → otherwise → not finished\_third\_trial | set\_global "ikky", "4", 5, "F" • AddEXP 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03699

**Kevren Nalavat** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Kevren_Nalavat.lua)

Empty file. No dialogue inferred.

## I03700

**Maroley Nazuey** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua)

NPC candidates 293116

**Inputs** · hail / store / test(.\*)mettle / priest / recover(.\*)artifact / ready(.\*)enter(.\*)temple

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L4 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L4) Ikkinz, Chambers, Twin, Struggles |
| event\_say · 25>26 | e.message:findi("hail") → not has\_kevren\_flag | [L27 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L27) Maroley, Nazuey, Kevren, Nalavat, wandering, business, invaders, mountain, speaking · question |
| event\_say · 25>28 | e.message:findi("hail") → not finished\_first\_trial | [L29 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L29) Maroley, Nazuey, Gah, Muramites, Gazak, investigate, wandering, attempt, causing, doesn't · directions, question |
| event\_say · 25>30 | e.message:findi("hail") → not finished\_second\_trial | [L31 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L31) \[what's in store\] · Maroley, Nazuey, Temple, Singular, congratulate, achievement, difficult, exterior, problems · question · variable • [L31 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L31) store |
| event\_say · 25>32 | e.message:findi("hail") → otherwise | [L33 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L33) \[test your mettle\] · Maroley, Nazuey, Though, preparations, completed, continue, strength, against · variable • [L33 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L33) mettle, test |
| event\_say · 35>36 | e.message:findi("store") → not has\_kevren\_flag | [L37 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L37) Maroley, Nazuey, You're, Kevren, Nalavat, definitely, prepared, nowhere, coming, trials · directions |
| event\_say · 35>38 | e.message:findi("store") → not finished\_first\_trial | [L39 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L39) Maroley, Nazuey, You'll, complete, insight, second, ready, store · request |
| event\_say · 35>40 | e.message:findi("store") → otherwise | [L41 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L41) \[test your mettle\] · Maroley, Muramites, artifacts, summoning, horrific, ordinary, singular · request · variable • [L41 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L41) mettle, test |
| event\_say · 43>44 | e.message:findi("test(.\*)mettle") → not has\_kevren\_flag | [L45 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L45) Maroley, Nazuey, Kevren, Nalavat, beginning, miserably, simplest, failing, decide · directions |
| event\_say · 43>46 | e.message:findi("test(.\*)mettle") → not finished\_first\_trial | [L47 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L47) Maroley, Nazuey, Gazak, Klelkek, Temple, Singular, waiting, finish, mettle, ready, speak |
| event\_say · 43>48 | e.message:findi("test(.\*)mettle") → otherwise | [L49 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L49) \[priests\] · Maroley, Nazuey, Muramite, investigating, destructive, artifacts, corporeal, gathering · variable • [L49 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L49) priests |
| event\_say · 51>52 | e.message:findi("priest") → not has\_kevren\_flag | [L53 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L53) Maroley, Nazuey, You're, Kevren, Nalavat, attempting, prepared, probably, spouting, starting · directions, question |
| event\_say · 51>54 | e.message:findi("priest") → not finished\_first\_trial | [L55 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L55) Maroley, Nazuey, What's, Don't, Gazak, Klelkek, Temple, Singular, information, priests, visions, finish, he'll · directions, question |
| event\_say · 51>56 | e.message:findi("priest") → otherwise | [L57 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L57) \[recover the artifacts\] · Maroley, Nazuey, Temple, Twin, Struggles, Malevolent, Priests, cooperatively, unpleasant, artifacts, gathering, referring · request, directions · variable • [L57 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L57) artifacts, recover · request |
| event\_say · 59>60 | e.message:findi("recover(.\*)artifact") → not has\_kevren\_flag | [L61 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L61) Maroley, Nazuey, You're, Kevren, Nalavat, preparations, recovering, artifacts, position, collect · request, directions |
| event\_say · 59>62 | e.message:findi("recover(.\*)artifact") → not finished\_first\_trial | [L63 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L63) Maroley, Nazuey, Gazak, Klelkek, Maybe, artifacts, completed, finished, attempt, recover · request, directions |
| event\_say · 59>64 | e.message:findi("recover(.\*)artifact") → otherwise | [L65 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L65) \[ready to enter the temple\] · Maroley, Nazuey, brotherhood, strength, moment, return, second · request · variable • [L65 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L65) temple, enter, ready • set\_data preflag\_key, "1" |
| event\_say · 68>69 | e.message:findi("ready(.\*)enter(.\*)temple") → not has\_kevren\_flag | [L70 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L70) Maroley, Nazuey, Kevren, Nalavat, preparations, believe, haven't, temple, trials · directions |
| event\_say · 68>71 | e.message:findi("ready(.\*)enter(.\*)temple") → not finished\_first\_trial | [L72 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L72) Maroley, Nazuey, Seek, Gazak, Klelkek, Temple, Singular, information, complete, entrance, allowed, imagine · directions |
| event\_say · 68>73 | e.message:findi("ready(.\*)enter(.\*)temple") → not is\_gm and eq.get\_data(preflag\_key) == "" | [L74 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L74) \[what's in store\] · Maroley, Nazuey, What's, You're, remember, speaking, temple, enter, ready · question · variable • [L74 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L74) store |
| event\_say · 68>75 | e.message:findi("ready(.\*)enter(.\*)temple") → not is\_gm and player.GroupMemberCount \< 2 | [L76 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L76) dangerous, comrades, perilous, friends, journey · directions |
| event\_say · 68>77 | e.message:findi("ready(.\*)enter(.\*)temple") → not is\_gm and player:DoesAnyPartyMemberHaveLockout(expedition\_name, "Replay Timer", 6) | [L78 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L78) Maroley, Nazuey, expedition, recently, someone, afraid, allow |
| event\_say · 68>79 | e.message:findi("ready(.\*)enter(.\*)temple") → otherwise | [L80 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L80) Maroley, Nazuey, possession, artifact, hope, luck, says · variable |
| event\_trade · 98 | ? #60153 |  |
| event\_trade · 98>99 | ? #60153 → not has\_kevren\_flag | [L100 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L100) Maroley, Nazuey, Kevren, Nalavat, appropriately, willingness, understand, completed, rewarding • SummonItem ? #60153 |
| event\_trade · 98>102 | ? #60153 → not finished\_first\_trial | [L103 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L103) Maroley, Nazuey, Gazak, Klelkek, completed, normally, proceed, accept, afraid • SummonItem ? #60153 |
| event\_trade · 98>105 | ? #60153 → otherwise | [L106 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Maroley_Nazuey.lua#L106) Maroley, Nazuey, You've, Kevren, information, difficult, believed, complete, despite · request · variable |
| event\_trade · 98>105>107 | ? #60153 → otherwise → not finished\_second\_trial | set\_global "ikky", "3", 5, "F" • AddEXP 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03681

**Pixtt Airstrangler** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Pixtt_Airstrangler.lua)

NPC candidates 293200

See the source for control flow or shared behavior.

## I03701

**Pixtt Grand Summoner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Pixtt_Grand_Summoner.lua)

NPC candidates 293113

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | SetHP 100000 |
| event\_death\_complete · - | — | signal #Trigger\_Kodtaz\_1 · 293218, 1 |

## I03702

**Pixtt High Summoner** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Pixtt_High_Summoner.lua)

Empty file. No dialogue inferred.

## I03703

**Pixtt Nemis** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Pixtt_Nemis.lua)

NPC candidates 293044

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Pixtt_Nemis.lua#L4) Hmmph, obviously, talking, face, send · question • MovePC 293, -966, 153, -423, 0 |

## I03682

**Pixtt Neuromancer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Pixtt_Neuromancer.lua)

NPC candidates 293203

See the source for control flow or shared behavior.

## I03704

**Pixtt Priest Summoner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Pixtt_Priest_Summoner.lua)

NPC candidates 293120

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | spawn2 #Rav\_Priest\_Guardian · 293219, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death\_complete · - | — | signal #Trigger\_Kodtaz\_1 · 293218, 0 |

## I03683

**Pixtt Willbreaker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Pixtt_Willbreaker.lua)

NPC candidates 293208

See the source for control flow or shared behavior.

## I03721

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 5>7 | door\_id == 25 or door\_id == 26 or door\_id == 27 → NPC:Class() == "Berserker" and qglobals\["kt\_" .. door\_id .. "fern"\] == nil | SummonItem Taelosian Fern Sample #16949 • set\_global "kt\_" .. door\_id .. "fern", "1", 3, "H1" |

## I03684

**Rav Deathfang** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Rav_Deathfang.lua)

NPC candidates 293209

See the source for control flow or shared behavior.

## I03693

**Rav Priest Guardian** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/293219.lua)

NPC candidates 293219

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | stop\_timer "depop" |
| event\_combat · 4 | otherwise | set\_timer "depop", 150 \* 1000 |
| event\_timer · 10 | e.timer=="depop" | depop |

## I03722

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'summoners' |
| file · - | — | load\_encounter 'totd' |

## I03705

**Sentinel of the Altar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Sentinel_of_the_Altar.lua)

Empty file. No dialogue inferred.

## I03706

**Subservient Punisher** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Subservient_Punisher.lua)

NPC candidates 293235

See the source for control flow or shared behavior.

## I03707

**Tublik Narwethar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/Tublik_Narwethar.lua)

Empty file. No dialogue inferred.

## I03685

**Undari Perunea** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Undari_Perunea.lua)

NPC candidates 293176

**Inputs** · hail \| shaman\_epic \| 9

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") and qglobals\["shaman\_epic"\] == "9" | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Undari_Perunea.lua#L6) necklace, careful, intent, spirit, beast · warning, question • spawn2 #Ikaav\_Spiritstealer · 293233, 0, 0, 182.6, -661.5, -428.8, 144 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03686

**Zoner1** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Zoner1.lua)

NPC candidates 293226

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 10, x + 10, y - 10, y + 10 |

## I03687

**Zoner2** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Zoner2.lua)

NPC candidates 293227

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 10, x + 10, y - 10, y + 10 |

## I03688

**Zoner3** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Zoner3.lua)

NPC candidates 293228

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 10, x + 10, y - 10, y + 10 |

## I03689

**Zoner4** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Zoner4.lua)

Empty file. No dialogue inferred.

## I03690

**Zoner5** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Zoner5.lua)

Empty file. No dialogue inferred.

## I03691

**Zoner6** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Zoner6.lua)

Empty file. No dialogue inferred.

## I03692

**Zoner7** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/kodtaz/%2523Zoner7.lua)

Empty file. No dialogue inferred.

