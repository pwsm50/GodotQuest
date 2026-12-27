# Plane of Fear · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a boogeyman](#i01726) · [a broken golem](#i01727) · [a decrepit warder](#i01728) · [a dracoliche](#i01729) · [a fetid fiend](#i01730) · [a frightfinger](#i01731) · [a glare lord](#i01732) · [a gorgon](#i01733) · [a nightmare](#i01734) · [a phantasm](#i01735) · [a samhain](#i01736) · [a scareling](#i01737) · [a shiverback](#i01738) · [a spinechiller spider](#i01739) · [a tentacle tormentor](#i01740) · [a turmoil toad](#i01741) · [a worry wraith](#i01742) · [Amygdalan knight](#i01716) · [Amygdalan warrior](#i01717) · [Cazic Thule](#i01718) · [Dread](#i01719) · [Enraged Imp](#i01720) · [Fright](#i01721) · [Irak Altil](#i01722) · [Ireblind Imp](#i01723) · [phoboplasm](#i01743) · [Terror](#i01724) · [Wraith of a Shissar](#i01725)

## I01726

**a boogeyman** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_boogeyman.lua)

NPC candidates 72036, 72062, 72042, 72054, 72037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_boogeyman.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01727

**a broken golem** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_broken_golem.lua)

NPC candidates 72074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Golem Sprocket #14319 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_broken_golem.lua#L6) Error, Malfunction, Destroy · hunt • [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_broken_golem.lua#L7) always, worst · request · variable • spawn2 an\_enraged\_golem · 72106, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01728

**a decrepit warder** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_decrepit_warder.lua)

NPC candidates 72103, 72016, 72041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_decrepit_warder.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01729

**a dracoliche** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_dracoliche.lua)

NPC candidates 72090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_dracoliche.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01730

**a fetid fiend** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_fetid_fiend.lua)

NPC candidates 72008, 72066, 72064, 72065, 72084, 72059, 72073, 72017, 72072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_fetid_fiend.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01731

**a frightfinger** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_frightfinger.lua)

NPC candidates 72088, 72030, 72096, 72040, 72081

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_frightfinger.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01732

**a glare lord** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_glare_lord.lua)

NPC candidates 72020, 72027, 72026, 72024, 72076

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_glare_lord.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01733

**a gorgon** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_gorgon.lua)

NPC candidates 72043, 72025, 72033, 72031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_gorgon.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01734

**a nightmare** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_nightmare.lua)

NPC candidates 72087, 72086, 72083

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_nightmare.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01735

**a phantasm** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_phantasm.lua)

NPC candidates 72102

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_phantasm.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01736

**a samhain** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_samhain.lua)

NPC candidates 72021, 72028, 72053, 72032, 72052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_samhain.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01737

**a scareling** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_scareling.lua)

NPC candidates 72005, 72051, 72094, 72048, 72047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_scareling.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |
| event\_death\_complete · 19 | spawn \> 90 | spawn2 Enraged\_Imp · 72108, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## I01738

**a shiverback** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_shiverback.lua)

NPC candidates 72007, 72050, 72067, 72063, 72006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_shiverback.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01739

**a spinechiller spider** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_spinechiller_spider.lua)

NPC candidates 72095, 72010, 72011, 72058, 72009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_spinechiller_spider.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01740

**a tentacle tormentor** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_tentacle_tormentor.lua)

NPC candidates 72056, 72080, 72061, 72057, 72060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_tentacle_tormentor.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01741

**a turmoil toad** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_turmoil_toad.lua)

NPC candidates 72038, 72018, 72055, 72044, 72014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_turmoil_toad.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01742

**a worry wraith** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_worry_wraith.lua)

NPC candidates 72035, 72046, 72093, 72013, 72022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/a_worry_wraith.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01716

**Amygdalan knight** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Amygdalan_knight.lua)

NPC candidates 72029, 72091, 72034, 72019, 72085, 72023, 72049, 72092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Amygdalan_knight.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01717

**Amygdalan warrior** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Amygdalan_warrior.lua)

NPC candidates 72039, 72070, 72015, 72075, 72045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Amygdalan_warrior.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01718

**Cazic Thule** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Cazic_Thule.lua)

NPC candidates 72003

**Inputs** · hail / gandan has failed in his task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "Shout", 600000 |
| event\_spawn · - | — | set\_timer "RepopZone", 5000 |
| event\_say · 16>17 | e.message:findi("hail") → player:HasItem(18898) | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Cazic_Thule.lua#L18) recovered, satchel, filled, tomes, both · request |
| event\_say · 16>19 | e.message:findi("hail") → otherwise | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Cazic_Thule.lua#L20-L21) \[Gandan has failed in his task Gandan has failed in his task\] · Gandan, servant, become, failed, carry, task · question · variable • [L21 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Cazic_Thule.lua#L21) Gandan, failed, task |
| event\_say · 23 | not player:HasItem(18898) and e.message:findi("gandan has failed in his task") | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Cazic_Thule.lua#L24) becoming, pressure, thoughts, dropped, explode • SummonItem Flayed Skin Tome #18898 |
| event\_death\_complete · - | — | send\_signal\_to\_all\_npc\_in\_zone send\_signal\_to\_all\_npc\_in\_zone 3, {72078,72074,72012} |
| event\_trade · 36 | wf.started(e) and not player:HasItem(7836) and Satchel of Cazic-Thule #8226 + Flayed Skin Tome #18898 + Flayed Skin Tome #18899 | [L38 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Cazic_Thule.lua#L38) Cazic, Thule, flowing, inflict, pleased, weapons, amount • SummonItem Whistling Fists #7836 • set\_global "iq\_whistling\_fists", "complete", 5, "F" • AddEXP 100000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_combat · 48 | e.joined | [L50 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Cazic_Thule.lua#L50) Denizens, Fear, commands, master, forth • send\_signal\_to\_all\_npc\_in\_zone send\_signal\_to\_all\_npc\_in\_zone 2, {72078,72074,72012} • stop\_timer "Shout" |
| event\_combat · 54 | otherwise | send\_signal\_to\_all\_npc\_in\_zone send\_signal\_to\_all\_npc\_in\_zone 3, {72078,72074,72012} • set\_timer "Shout", 600000 |
| event\_timer · 62 | e.timer == "Shout" | [L63 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Cazic_Thule.lua#L63) Beware, infidels, fright, terror, dread, minds · warning • send\_signal\_to\_all\_npc\_in\_zone send\_signal\_to\_all\_npc\_in\_zone 1, {72078,72074,72012} |
| event\_timer · 67 | e.timer == "RepopZone" | spawn\_condition "fearplane", 0, 1, 0 • spawn\_condition "fearplane", 0, 1, 1 • stop\_timer "RepopZone" |
| send\_signal\_to\_all\_npc\_in\_zone · - | — | Set Set exclude\_table |
| send\_signal\_to\_all\_npc\_in\_zone · 86>88>90>91 | npc\_list ~= nil → exclude\_npc\_list\[npc.NPCTypeID\] == nil and signal\_sent\_to\[npc.NPCTypeID\] == nil → npc.valid → show\_debug | [L91 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Cazic_Thule.lua#L91) signal, npcid, sent · variable |
| send\_signal\_to\_all\_npc\_in\_zone · 86>88>90 | npc\_list ~= nil → exclude\_npc\_list\[npc.NPCTypeID\] == nil and signal\_sent\_to\[npc.NPCTypeID\] == nil → npc.valid | signal npc.NPCTypeID, signal\_to\_send |
| send\_signal\_to\_all\_npc\_in\_zone · 86>97>98 | npc\_list ~= nil → signal\_sent\_to\[npc.NPCTypeID\] → show\_debug | [L98 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Cazic_Thule.lua#L98) already, signal, npcid, sent · variable |
| send\_signal\_to\_all\_npc\_in\_zone · 86>99>100 | npc\_list ~= nil → exclude\_npc\_list\[npc.NPCTypeID\] → show\_debug | [L100 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Cazic_Thule.lua#L100) excluded, signal, npcid, sent · variable |

## I01719

**Dread** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Dread.lua)

NPC candidates 72000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Dread.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |
| event\_death\_complete · - | — | spawn2 a, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I01720

**Enraged Imp** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Enraged_Imp.lua)

NPC candidates 72108

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 Ireblind\_Imp · 72069, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## I01721

**Fright** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Fright.lua)

NPC candidates 72004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Fright.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |
| event\_death\_complete · - | — | spawn2 a, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I01722

**Irak Altil** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Irak_Altil.lua)

NPC candidates 72078

**Inputs** · Hail / what are you mumbling about / disgraced / duties / sword / shield / breastplate / cleansed

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Irak_Altil.lua#L8) continues, cracked, staring, rictus, dried |
| event\_say · 10 | e.message:findi("what are you mumbling about") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Irak_Altil.lua#L11) Fallen, Left, Twisted, eyesockets, disgraced, stripped, towards, failed |
| event\_say · 13 | e.message:findi("disgraced") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Irak_Altil.lua#L14) Disgrace, brethren, failing, duties, soul |
| event\_say · 16 | e.message:findi("duties") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Irak_Altil.lua#L17) Sword, Twisted, Innoruuks, breastplate, retrieved, breathes, cleansed, skeletal |
| event\_say · 19 | e.message:findi("sword") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Irak_Altil.lua#L20) Hands, brother, twisted, living, longer |
| event\_say · 22 | e.message:findi("shield") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Irak_Altil.lua#L23) Earthly, Keeping, brothers, children, sisters, stand, dark |
| event\_say · 25 | e.message:findi("breastplate") | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Irak_Altil.lua#L26) Upon, Painful, corruption, unearthly, festers, gleams, hatred |
| event\_say · 28 | e.message:findi("cleansed") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Irak_Altil.lua#L29) Light, breastplate, separately, artifacts, atonement, cleansed |
| event\_trade · 36 | Mark of Atonement #29010 + Fiery Avenger #11050 | [L37 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Irak_Altil.lua#L37) Remember, selflessness, strengthened, corruption, sacrificed, cleansing • SummonItem Fiery Defender #10099 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I01723

**Ireblind Imp** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Ireblind_Imp.lua)

NPC candidates 72069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 76 |
| event\_hp · 16 | e.hp\_event == 76 | spawn2 Essence\_of\_Rage · 72068, 0, 0, x\_loc, y\_loc, z\_loc, 0 • spawn2 Essence\_of\_Rage · 72068, 0, 0, x\_loc, y\_loc, z\_loc, 0 • spawn2 Essence\_of\_Rage · 72068, 0, 0, x\_loc, y\_loc, z\_loc, 0 • set\_next\_hp\_event 51 |
| event\_hp · 24 | e.hp\_event == 51 | spawn2 Essence\_of\_Rage · 72068, 0, 0, x\_loc, y\_loc, z\_loc, 0 • spawn2 Essence\_of\_Rage · 72068, 0, 0, x\_loc, y\_loc, z\_loc, 0 • spawn2 Essence\_of\_Rage · 72068, 0, 0, x\_loc, y\_loc, z\_loc, 0 • set\_next\_hp\_event 26 |
| event\_hp · 32 | e.hp\_event == 26 | spawn2 Essence\_of\_Rage · 72068, 0, 0, x\_loc, y\_loc, z\_loc, 0 • spawn2 Essence\_of\_Rage · 72068, 0, 0, x\_loc, y\_loc, z\_loc, 0 • spawn2 Essence\_of\_Rage · 72068, 0, 0, x\_loc, y\_loc, z\_loc, 0 |

## I01743

**phoboplasm** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/phoboplasm.lua)

NPC candidates 72079, 72077, 72089, 72082, 72071

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/phoboplasm.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

## I01724

**Terror** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Terror.lua)

NPC candidates 72002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Terror.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |
| event\_death\_complete · - | — | spawn2 a, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I01725

**Wraith of a Shissar** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Wraith_of_a_Shissar.lua)

NPC candidates 72001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/fearplane/Wraith_of_a_Shissar.lua#L5) Cazic, Thule, cazic-thule |
| event\_signal · 6 | e.signal == 2 | follow follow\_mob |

