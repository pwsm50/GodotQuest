# Torment, the Plane of Pain · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[207031](#i05249) · [207032](#i05250) · [207033](#i05251) · [218068](#i05252) · [a bruised woman](#i05247) · [A faint rattle](#i05253) · [a minion of Maareq](#i05266) · [a summoned servant](#i05267) · [a twisted crawler](#i05248) · [a twisted spirit](#i05268) · [A warm](#i05254) · [An acidic mist](#i05255) · [Baraguj Szuul](#i05256) · [its a trap](#i05269) · [Maareq the Prophet](#i05257) · [mouth trigger](#i05270) · [player](#i05271) · [Salczek the Fleshgrinder](#i05258) · [Saryrn](#i05259) · [Something dark](#i05260) · [Sorrowsong](#i05261) · [The Acolyte of Affliction](#i05262) · [The Keeper of Sorrows](#i05263) · [The shadows](#i05264) · [Tylis Newleaf](#i05246) · [Tylis Newleaf](#i05265)

## I05249

**207031** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/207031.lua)

Empty file. No dialogue inferred.

## I05250

**207032** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/207032.lua)

Empty file. No dialogue inferred.

## I05251

**207033** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/207033.lua)

Empty file. No dialogue inferred.

## I05252

**218068** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/218068.lua)

Empty file. No dialogue inferred.

## I05247

**a bruised woman** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/%2523a_bruised_woman.lua)

NPC candidates 207083

**Inputs** · metala

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("metala") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/%2523a_bruised_woman.lua#L4) continues, forgotten, semblance, silently, slightly |
| event\_trade · 11 | qglobals\["bard15"\] == "5" and ? #77629 | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/%2523a_bruised_woman.lua#L13) Vahlen, recognition, expression, screeching, quizzical, eyebrows · conflict • [L14 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/%2523a_bruised_woman.lua#L14) Black, Hsagra, Beware, distinct, tendrils, change, inside, notice · warning • [L15 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/%2523a_bruised_woman.lua#L15) Black, Metala's, violently, twitches, begins, spasms, float · variable • [L16 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/%2523a_bruised_woman.lua#L16) Metala's, Bones, equilibrium, stretching, horrific, snapping, struggle • spawn2 #Metala\_Von\_Korach · 207084, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • QuestReward ? #77629 · XP 1 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05253

**A faint rattle** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/A_faint_rattle.lua)

NPC candidates 207062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/A_faint_rattle.lua#L3) attention, movement, chains, sudden, above • spawn2 a\_parylyx\_hatchling · 207073, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## I05266

**a minion of Maareq** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/a_minion_of_Maareq.lua)

NPC candidates 207069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "attach", 1000 |
| event\_timer · 10 | e.timer == "attach" | MoveTo maareq.X, maareq.Y, maareq.Z, maareq.Heading, true |

## I05267

**a summoned servant** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/a_summoned_servant.lua)

NPC candidates 207085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'depop' |
| event\_combat · 8 | otherwise | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 14 | e.timer == 'depop' | depop |

## I05248

**a twisted crawler** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/%2523a_twisted_crawler.lua)

Empty file. No dialogue inferred.

## I05268

**a twisted spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/a_twisted_spirit.lua)

NPC candidates 207086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 300 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'depop' |
| event\_combat · 8 | otherwise | set\_timer 'depop', 300 \* 1000 |
| event\_timer · 14 | e.timer == 'depop' | depop |

## I05254

**A warm** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/A_warm.lua)

NPC candidates 207089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/A_warm.lua#L3) substance, absorbed, hungrily, surface, settle • depop\_with\_timer |

## I05255

**An acidic mist** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/An_acidic_mist.lua)

NPC candidates 207061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/An_acidic_mist.lua#L3) surround, squirts, porous, walls • depop\_with\_timer |

## I05256

**Baraguj Szuul** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Baraguj_Szuul.lua)

Empty file. No dialogue inferred.

## I05269

**its a trap** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/its_a_trap.lua)

Empty file. No dialogue inferred.

## I05257

**Maareq the Prophet** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Maareq_the_Prophet.lua)

NPC candidates 207004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 7 | e.joined | spawn2 a\_minion\_of\_Maareq · 207069, 0, 0, -34.73, -10.96, 451.13, 255.5 • set\_timer "call\_more", 5000 • set\_timer "check\_adds", 1 • set\_timer "leash", 1000 |
| event\_combat · 12 | otherwise | depop\_all 207069 • SetRace 1 |
| event\_timer · 27>28 | e.timer == "call\_more" → NPC:IsEngaged() | spawn2 a\_minion\_of\_Maareq · 207069, 0, 0, -34.73, -10.96, 451.13, 255.5 |
| event\_timer · 27>30 | e.timer == "call\_more" → otherwise | stop\_timer "call\_more" |
| event\_timer · 33>34 | e.timer == "leash" → NPC.Z \< 330 or NPC.Z \> 520 | [L35 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Maareq_the_Prophet.lua#L35) dissolves, swirling, across, moves, mist • set\_timer "heal", 6000 • set\_timer "leash", 1000 |
| event\_timer · 41>45 | e.timer == "heal" → heal == 3 | stop\_timer "heal" |
| event\_timer · 49>52>54 | e.timer == "check\_adds" → mob\_list ~= nil → mob.NPCTypeID == 207069 and mob:CalculateDistance(NPC.X, NPC.Y, NPC.Z) \<= 5 | [L55 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Maareq_the_Prophet.lua#L55) Maareq's, absorbed, adheres, quickly, flesh • signal Maareq\_the\_Prophet · 207004, 1 • Depop |
| event\_signal · 67 | e.signal == 1 and counter == 10 | [L68 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Maareq_the_Prophet.lua#L68) creatures, beneath, exposed, screams, surface • [L69 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Maareq_the_Prophet.lua#L69) Saryrn, fulfilled, fruition, obedient, prophecy, forward |
| event\_signal · 72 | e.signal == 1 and counter == 21 | [L78 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Maareq_the_Prophet.lua#L78) inevitable, dripping, prolongs, properly, assault · request • [L79 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Maareq_the_Prophet.lua#L79) Every, reverberates, throughout, violently, horrific, surface • SetRace 281 |
| event\_signal · 80 | e.signal == 1 and counter == 42 | [L83 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Maareq_the_Prophet.lua#L83) dramatically, increases, ferocity, radiates, attacks |
| event\_death\_complete · - | — | [L88 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Maareq_the_Prophet.lua#L88) Maareq, happening, happened, presence, bloated, slumped · question |
| event\_death\_complete · - | — | spawn2 Tylis\_Newleaf · 207014, 0, 0, -0.18, -6.62, 466.63, 252.3 |
| event\_death\_complete · - | — | depop\_all 207069 |

## I05270

**mouth trigger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/mouth_trigger.lua)

Empty file. No dialogue inferred.

## I05271

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 3 | qglobals\["pre\_pal"\] == "2" | [L4 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/player.lua#L4) reverberates, attraction, direction, pointed, towards · directions |
| event\_loot · 10>12 | NPC.Class == Class.BARD and e.item.ID == 77630 → NPC:HasItem(77629) and qglobals\["bard15\_metalachest"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "bard15\_metalachest", "1", 5, "F" |

## I05258

**Salczek the Fleshgrinder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Salczek_the_Fleshgrinder.lua)

NPC candidates 207027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 40 |
| event\_hp · 6 | e.hp\_event == 40 | set\_next\_hp\_event 20 |
| event\_combat · 16 | e.joined | stop\_timer 'reset' |
| event\_combat · 18 | otherwise | set\_timer 'reset', 300 \* 1000 |
| event\_timer · 24 | e.timer == 'reset' | set\_next\_hp\_event 40 |

## I05259

**Saryrn** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Saryrn.lua)

NPC candidates 207001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 98 |
| event\_spawn · - | — | set\_timer 'spawnsorrow', 5 \* 1000 |
| event\_hp · 7 | e.hp\_event == 98 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Saryrn.lua#L9) Sorrowsong, wretches, enjoy, sing, stay · question • signal Sorrowsong · 207052, 1 • set\_next\_hp\_event 90 • set\_next\_inc\_hp\_event 99 |
| event\_hp · 12 | e.hp\_event == 90 | spawn2 eq.ChooseRandom(207085,207086), 0, 0, -12, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, -1, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, 10, -72, 579, 1 • set\_next\_hp\_event 80 |
| event\_hp · 17 | e.hp\_event == 80 | spawn2 eq.ChooseRandom(207085,207086), 0, 0, -12, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, -1, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, 10, -72, 579, 1 • set\_next\_hp\_event 70 |
| event\_hp · 22 | e.hp\_event == 70 | spawn2 eq.ChooseRandom(207085,207086), 0, 0, -12, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, -1, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, 10, -72, 579, 1 • set\_next\_hp\_event 60 |
| event\_hp · 27 | e.hp\_event == 60 | spawn2 eq.ChooseRandom(207085,207086), 0, 0, -12, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, -1, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, 10, -72, 579, 1 • set\_next\_hp\_event 50 |
| event\_hp · 32 | e.hp\_event == 50 | spawn2 eq.ChooseRandom(207085,207086), 0, 0, -12, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, -1, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, 10, -72, 579, 1 • set\_next\_hp\_event 40 |
| event\_hp · 37 | e.hp\_event == 40 | spawn2 eq.ChooseRandom(207085,207086), 0, 0, -12, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, -1, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, 10, -72, 579, 1 • set\_next\_hp\_event 30 |
| event\_hp · 42 | e.hp\_event == 30 | spawn2 eq.ChooseRandom(207085,207086), 0, 0, -12, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, -1, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, 10, -72, 579, 1 • set\_next\_hp\_event 25 |
| event\_hp · 47 | e.hp\_event == 25 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Saryrn.lua#L49) Sorrowsong, challenge, mortals, proving, attack, filth · conflict • spawn2 #Sorrowsong · 207065, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop 207052 • set\_next\_hp\_event 20 |
| event\_hp · 52 | e.hp\_event == 20 | spawn2 eq.ChooseRandom(207085,207086), 0, 0, -12, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, -1, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, 10, -72, 579, 1 • set\_next\_hp\_event 10 |
| event\_hp · 57 | e.hp\_event == 10 | spawn2 eq.ChooseRandom(207085,207086), 0, 0, -12, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, -1, -72, 579, 1 • spawn2 eq.ChooseRandom(207085,207086), 0, 0, 10, -72, 579, 1 |
| event\_hp · 63 | e.inc\_hp\_event == 99 | set\_next\_hp\_event 98 |
| event\_combat · 69 | e.joined | stop\_timer 'reset' • set\_timer 'zcheck', 6 \* 1000 |
| event\_combat · 72 | otherwise | set\_timer 'reset', 300 \* 1000 • stop\_timer 'zcheck' |
| event\_timer · 79 | e.timer == 'reset' | stop\_timer 'reset' • set\_next\_inc\_hp\_event 99 • depop 207052 • depop 207065 • set\_timer 'spawnsorrow', 5 \* 1000 |
| event\_timer · 85 | e.timer == 'spawnsorrow' | stop\_timer 'spawnsorrow' • unique\_spawn Sorrowsong · 207052, 0, 0, 1, 2, 579, 247 |
| event\_timer · 88>89 | e.timer == 'zcheck' → NPC.Z \< 520 | [L90 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Saryrn.lua#L90) dissolves, swirling, across, moves, mist |
| event\_death\_complete · - | — | unique\_spawn A\_Planar\_Projection · 218068, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I05260

**Something dark** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Something_dark.lua)

NPC candidates 207063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Something_dark.lua#L3) metallic, drops, mist • spawn2 a\_parylyx\_painweaver · 207079, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## I05261

**Sorrowsong** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Sorrowsong.lua)

NPC candidates 207052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal==1 | start 1 • CastSpell 3011, NPC.ID |
| event\_waypoint\_arrive · 9 | e.wp == 0 | CastSpell 3011, NPC.ID |
| event\_waypoint\_arrive · 11 | e.wp == 1 | CastSpell 3011, NPC.ID |
| event\_waypoint\_arrive · 13 | e.wp == 2 | CastSpell 3011, NPC.ID |
| event\_waypoint\_depart · 19 | e.wp == 0 | CastSpell 3011, NPC.ID |
| event\_waypoint\_depart · 21 | e.wp == 1 | CastSpell 3011, NPC.ID |
| event\_waypoint\_depart · 23 | e.wp == 2 | CastSpell 3011, NPC.ID |

## I05262

**The Acolyte of Affliction** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/The_Acolyte_of_Affliction.lua)

NPC candidates 207003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | stop\_timer 'reset' • set\_timer 'adds', 50 \* 1000 |
| event\_combat · 5 | otherwise | set\_timer 'reset', 300 \* 1000 • stop\_timer 'adds' |
| event\_timer · 12 | e.timer == 'reset' | depop\_all 207068 • stop\_timer 'reset' |
| event\_timer · 15>17 | otherwise → rand == 1 | spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-5, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-2, NPC.Y+3, NPC.Z+5, NPC.Heading |
| event\_timer · 15>22 | otherwise → rand == 2 | spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-5, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-2, NPC.Y+3, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 15>28 | otherwise → rand == 3 | spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-5, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-2, NPC.Y+3, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X+3, NPC.Y, NPC.Z, NPC.Heading |
| event\_timer · 15>35 | otherwise → rand == 4 | spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-5, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X, NPC.Y+5, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-5, NPC.Y, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-2, NPC.Y+3, NPC.Z+5, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X+3, NPC.Y, NPC.Z, NPC.Heading • spawn2 a\_construct\_seedling · 207068, 0, 0, NPC.X-1, NPC.Y+5, NPC.Z+5, NPC.Heading |
| event\_timer · 15 | otherwise | [L44 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/The_Acolyte_of_Affliction.lua#L44) activity, bizarre, begins, splash, churn |
| event\_death\_complete · - | — | depop\_all 207068 |

## I05263

**The Keeper of Sorrows** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/The_Keeper_of_Sorrows.lua)

Empty file. No dialogue inferred.

## I05264

**The shadows** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/The_shadows.lua)

NPC candidates 207060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/The_shadows.lua#L3) activity, erupt • spawn2 a\_parylyx\_hookcaster · 207074, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## I05246

**Tylis Newleaf** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/%2523Tylis_Newleaf.lua)

Empty file. No dialogue inferred.

## I05265

**Tylis Newleaf** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/potorment/Tylis_Newleaf.lua)

Empty file. No dialogue inferred.

