# Akheva Ruins · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A mind worm](#i00442) · [A rock](#i00443) · [A shade golem](#i00444) · [A shadow reaver](#i00445) · [A shimmering presence](#i00433) · [Sacrificed Remains](#i00446) · [Scurrying](#i00447) · [Shadows](#i00448) · [Shei Vinitras](#i00434) · [Shei Vinitras](#i00435) · [The Insanity Crawler](#i00436) · [The Insanity Crawler](#i00437) · [The Insanity Crawler](#i00441) · [The Itraer Vius](#i00438) · [The Spirit of Akelha-Ra](#i00439) · [The stones](#i00449) · [The temple](#i00450) · [The Va\`Dyn](#i00440) · [Xin-Xakra](#i00451) · [Xin-Xakre](#i00452) · [Xin-Xakri](#i00453) · [Xin-Xakru](#i00454) · [You can feel](#i00455) · [You feel](#i00456) · [You trip](#i00457)

## I00442

**A mind worm** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/A_mind_worm.lua)

NPC candidates 179136

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 90 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00443

**A rock** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/A_rock.lua)

NPC candidates 179148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/A_rock.lua#L3) ceiling, falls • spawn2 A\_shade\_golem · 179139, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## I00444

**A shade golem** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/A_shade_golem.lua)

NPC candidates 179139

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 90 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00445

**A shadow reaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/A_shadow_reaver.lua)

NPC candidates 179138, 179137

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'depop', 90 \* 1000 |
| event\_timer · 16 | e.timer == 'depop' | depop |

## I00433

**A shimmering presence** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523A_shimmering_presence.lua)

NPC candidates 179165

**Inputs** · hail / memories / great temple / ornate robes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523A_shimmering_presence.lua#L4) \[memories\] · recognize, memories, perverse, spirit's, together |
| event\_say · 6 | e.message:findi("memories") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523A_shimmering_presence.lua#L7) \[great temple\] · Luclin, lightning, brighter, creeping, entrance, standing |
| event\_say · 9 | e.message:findi("great temple") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523A_shimmering_presence.lua#L10) \[ornate robes\] · You're, beautiful, continues, obviously, compared, creature |
| event\_say · 12 | e.message:findi("ornate robes") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523A_shimmering_presence.lua#L13) disappears, dissipates, unfamiliar, continues, seemingly |
| event\_trade · 19 | Summoned: Wisp Stone #10294 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523A_shimmering_presence.lua#L20) Fear, impenetrable, accommodate, surrounded, disregard, complete · request, directions • spawn2 #The\_Spirit\_of\_Akelha\`Ra · 179144, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • AddEXP 10000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00446

**Sacrificed Remains** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/Sacrificed_Remains.lua)

NPC candidates 179025

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(1,100) \<= 10 | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/Sacrificed_Remains.lua#L3) coalescing, shimmering, disolves, presence, energy • unique\_spawn #A\_shimmering\_presence · 179165, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · 5 | otherwise | [L6 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/Sacrificed_Remains.lua#L6) explodes, shower, green, slime • spawn2 The\_temple · 179145, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## I00447

**Scurrying** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/Scurrying.lua)

NPC candidates 179168

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/Scurrying.lua#L3) scratch, across, floor, stone, feet • spawn2 A\_shadow\_reaver · 179137, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • spawn2 A\_shadow\_reaver · 179137, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## I00448

**Shadows** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/Shadows.lua)

NPC candidates 179172

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 #The\_Itraer\_Vius\_ · 179154, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## I00434

**Shei Vinitras** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523Shei_Vinitras.lua)

NPC candidates 179157

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 600 \* 1000 |
| event\_spawn · - | — | spawn2 Xaui\_Tatrua · 179044, 0, 0, -1807, 1029, 17.85, 128 |
| event\_spawn · - | — | spawn2 Vius\_Tatrua · 179045, 0, 0, -1804, 1136, 17.85, 128 |
| event\_spawn · - | — | spawn2 Sheleric\_Vis · 179046, 0, 0, -1715, 1034, 19.73, 0 |
| event\_spawn · - | — | spawn2 Sheleric\_Vis · 179046, 0, 0, -1714, 1128, 19.73, 256 |
| event\_combat · 10 | e.joined | stop\_timer 'Depop' • set\_timer 'repopadds', 300 \* 1000 |
| event\_combat · 13 | otherwise | set\_timer 'Depop', 600 \* 1000 • stop\_timer 'repopadds' |
| event\_timer · 20 | e.timer == 'Depop' | depop |
| event\_timer · 22 | e.timer == 'repopadds' | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523Shei_Vinitras.lua#L23) Sivuelaeus, Rulour, Rashan |
| event\_timer · 22>24 | e.timer == 'repopadds' → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(179174) | AddToHateList NPC.HateRandom, 1 • spawn2 #Diabo\_Tatrua · 179174, 0, 0, -1769, 1038, 17.13, 126 |
| event\_timer · 22>27 | e.timer == 'repopadds' → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(179181) | AddToHateList NPC.HateRandom, 1 • spawn2 #Tavuel\_Tatrua · 179181, 0, 0, -1769, 1056, 17.13, 126 |
| event\_timer · 22>30 | e.timer == 'repopadds' → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(179164) | AddToHateList NPC.HateRandom, 1 • spawn2 #Thall\_Tatrua · 179164, 0, 0, -1769, 1084, 17.42, 126 |
| event\_timer · 22>33 | e.timer == 'repopadds' → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(179173) | AddToHateList NPC.HateRandom, 1 • spawn2 #Va\_Tatrua · 179173, 0, 0, -1769, 1116, 17.13, 126 |
| event\_slay · - | — | spawn2 a, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00435

**Shei Vinitras** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523Shei_Vinitras_.lua)

NPC candidates 179157

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 #Shei\_Vinitras · 179032, 0, 0, -1736, 1082, 22.6, 126 |
| event\_death\_complete · - | — | spawn2 #Diabo\_Tatrua · 179174, 0, 0, -1769, 1038, 17.13, 126 |
| event\_death\_complete · - | — | spawn2 #Tavuel\_Tatrua · 179181, 0, 0, -1769, 1056, 17.13, 126 |
| event\_death\_complete · - | — | spawn2 #Thall\_Tatrua · 179164, 0, 0, -1769, 1084, 17.42, 126 |
| event\_death\_complete · - | — | spawn2 #Va\_Tatrua · 179173, 0, 0, -1769, 1116, 17.13, 126 |

## I00436

**The Insanity Crawler** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523The_Insanity_Crawler.lua)

NPC candidates 179180

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · - | — | spawn2 A\_mind\_worm · 179136, 0, 0, NPC.X - 10, NPC.Y, NPC.Z, NPC.Heading |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179136, 0, 0, NPC.X + 10, NPC.Y, NPC.Z, NPC.Heading |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179136, 0, 0, NPC.X, NPC.Y - 10, NPC.Z, NPC.Heading |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179136, 0, 0, NPC.X, NPC.Y + 10, NPC.Z, NPC.Heading |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179136, 0, 0, NPC.X, NPC.Y + 15, NPC.Z, NPC.Heading |

## I00437

**The Insanity Crawler** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523The_Insanity_Crawler_.lua)

NPC candidates 179158

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | CastSpell 2817, 0 • depop\_with\_timer |

## I00441

**The Insanity Crawler** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/179184.lua)

NPC candidates 179184

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | CastSpell 2817, 0 • depop\_with\_timer |

## I00438

**The Itraer Vius** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523The_Itraer_Vius_.lua)

NPC candidates 179154, 179152

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | CastSpell 2818, 0 • depop\_with\_timer |

## I00439

**The Spirit of Akelha-Ra** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523The_Spirit_of_Akelha-Ra.lua)

NPC candidates 179144

**Inputs** · hail / tormented prison / spirits / atenha\`ra / vex thal / frame \| scepter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 240\*1000 |
| event\_timer · 7 | e.timer == "depop" | depop |
| event\_say · 13 | e.message:findi("hail") | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523The_Spirit_of_Akelha-Ra.lua#L14) \[tormented prison\] · impression, releasing, tormented, distinct, darkest · gratitude, greeting |
| event\_say · 15 | e.message:findi("tormented prison") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523The_Spirit_of_Akelha-Ra.lua#L16) \[spirits\] · Akelha, Luclin, Akheva, imprisonment, existence, priestess, spirit's, appears · directions |
| event\_say · 17 | e.message:findi("spirits") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523The_Spirit_of_Akelha-Ra.lua#L18) \[Atenha\`Ra\] · Akheva, Death, Atenha, imprisonment, seperation, creation, entities, followed · hunt, directions, conflict |
| event\_say · 19 | e.message:findi("atenha\`ra") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523The_Spirit_of_Akelha-Ra.lua#L20) \[Vex Thal\] · Atenha, Vex, Thal, Orb, Luclinite, Shissar, consciousness, reassembled, manipulate, reflection, celestial · directions |
| event\_say · 21 | e.message:findi("vex thal") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523The_Spirit_of_Akelha-Ra.lua#L22) Vex, Thal, Akheva, Luclin's, Akelha, disappears, existence, directly, entirely, silently · directions · variable |
| event\_say · 23 | e.message:findi("frame") or e.message:findi("scepter") | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523The_Spirit_of_Akelha-Ra.lua#L24) evaporates, creature, disrupts, audible, forward |
| event\_trade · 30 | Essence Emerald #9963 | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/%2523The_Spirit_of_Akelha-Ra.lua#L31) Akhevan, Vyanemis, Tuis, disappears, absorbed, directly, suddenly, flicker · variable • SummonItem Shadowed Scepter Frame #17323 • AddEXP 20000 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00449

**The stones** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/The_stones.lua)

NPC candidates 179149

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 #The\_Va\`Dyn\_ · 179169, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## I00450

**The temple** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/The_temple.lua)

NPC candidates 179145

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "cast", 500 |
| event\_spawn · - | — | set\_timer "depop", 2000 |
| event\_timer · 7 | e.timer == "cast" | stop\_timer "cast" • CastSpell 2815, NPC.ID, 0, 1 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |

## I00440

**The Va\`Dyn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/179169.lua)

NPC candidates 179169

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | CastSpell 2816, 0 • depop |

## I00451

**Xin-Xakra** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/Xin-Xakra.lua)

NPC candidates 179052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · - | — | spawn2 a, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00452

**Xin-Xakre** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/Xin-Xakre.lua)

NPC candidates 179147

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · - | — | spawn2 a, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00453

**Xin-Xakri** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/Xin-Xakri.lua)

NPC candidates 179160

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · - | — | spawn2 a, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00454

**Xin-Xakru** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/Xin-Xakru.lua)

NPC candidates 179142

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · - | — | spawn2 a, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I00455

**You can feel** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/You_can_feel.lua)

NPC candidates 179170

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 #The\_Insanity\_Crawler\_ · 179141, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## I00456

**You feel** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/You_feel.lua)

NPC candidates 179185

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/You_feel.lua#L3) crawling • spawn2 A\_mind\_worm · 179136, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • spawn2 A\_mind\_worm · 179136, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • spawn2 A\_mind\_worm · 179136, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • spawn2 A\_mind\_worm · 179136, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## I00457

**You trip** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/You_trip.lua)

NPC candidates 179162

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/akheva/You_trip.lua#L3) crack, floor • depop\_with\_timer |

