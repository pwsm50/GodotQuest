# Akheva Ruins · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A mind worm](#t00220) · [A rock](#t00221) · [A shade golem](#t00222) · [A shadow reaver](#t00223) · [A shimmering presence](#t00215) · [ItraerVius](#t00233) · [Sacrificed Remains](#t00224) · [script init](#t00235) · [Scurrying](#t00225) · [Shadows](#t00226) · [SheiVinitras](#t00234) · [The Insanity Crawler](#t00216) · [The Insanity Crawler](#t00227) · [The Itraer Vius](#t00217) · [The Spirit of Akelha-Ra](#t00218) · [The stones](#t00228) · [The temple](#t00229) · [The Va-Dyn](#t00219) · [You can feel](#t00230) · [You feel](#t00231) · [You trip](#t00232)

## T00220

**A mind worm** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/A_mind_worm.lua)

NPC candidates 179003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 75000 |
| event\_timer · 16 | e.timer == "depop" | depop |

## T00221

**A rock** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/A_rock.lua)

NPC candidates 179148

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/A_rock.lua#L3) ceiling, falls • spawn2 A\_shade\_golem · 179015, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## T00222

**A shade golem** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/A_shade_golem.lua)

NPC candidates 179015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 75000 |
| event\_timer · 16 | e.timer == "depop" | depop |

## T00223

**A shadow reaver** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/A_shadow_reaver.lua)

NPC candidates 179346

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 75000 |
| event\_timer · 16 | e.timer == "depop" | depop |

## T00215

**A shimmering presence** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23A_shimmering_presence.lua)

NPC candidates 179018

**Inputs** · hail / memories / great temple / ornate robes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23A_shimmering_presence.lua#L3) \[memories\] · recognize, memories, perverse, spirit's, together |
| event\_say · 4 | e.message:findi("memories") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23A_shimmering_presence.lua#L5) \[great temple\] · Luclin, lightning, brighter, creeping, entrance, standing |
| event\_say · 6 | e.message:findi("great temple") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23A_shimmering_presence.lua#L7) \[ornate robes\] · You're, beautiful, continues, obviously, compared, creature |
| event\_say · 8 | e.message:findi("ornate robes") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23A_shimmering_presence.lua#L9) disappears, dissipates, unfamiliar, continues, seemingly |
| event\_trade · 15 | Summoned: Wisp Stone #10294 | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23A_shimmering_presence.lua#L16) Fear, impenetrable, accommodate, surrounded, disregard, complete · request, directions • spawn2 #The\_Spirit\_of\_Akelha\`Ra · 179019, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • QuestReward none · XP 10000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00233

**ItraerVius** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/encounters/ItraerVius.lua)

NPC candidates 179037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ItraerViusSpawn · - | — | spawn\_condition "akheva", 1, 1 |
| ItraerViusDeath · - | — | spawn\_condition "akheva", 1, 0 |
| event\_encounter\_load · - | — | register\_npc\_event "ItraerVius" Event.spawn 179037 ItraerViusSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ItraerVius" Event.death 179037 ItraerViusDeath |

## T00224

**Sacrificed Remains** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/Sacrificed_Remains.lua)

NPC candidates 179025

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(1,100) \<= 10 | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/Sacrificed_Remains.lua#L3) coalescing, shimmering, disolves, presence, energy • spawn2 #A\_shimmering\_presence · 179018, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · 5 | otherwise | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/Sacrificed_Remains.lua#L6) explodes, shower, green, slime • spawn2 The\_temple · 179029, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## T00235

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "ItraerVius" |
| file · - | — | load\_encounter "SheiVinitras" |

## T00225

**Scurrying** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/Scurrying.lua)

NPC candidates 179168

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/Scurrying.lua#L3) scratch, across, floor, stone, feet • spawn2 A\_shadow\_reaver · 179346, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |
| event\_combat · 2>5 | e.joined → math.random(1,2) == 2 | spawn2 A\_shadow\_reaver · 179346, 0, 0, NPC.X+8, NPC.Y+8, NPC.Z, 0 |

## T00226

**Shadows** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/Shadows.lua)

NPC candidates 179172

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 #The\_Itraer\_Vius · 179033, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## T00234

**SheiVinitras** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/encounters/SheiVinitras.lua)

NPC candidates 179032, 179017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnTatrua · - | — | unique\_spawn Diabo\_Tatrua · DIABO\_TATRUA\_TYPE, 0, 0, -1778, 1128, 19.7, 64 |
| SpawnTatrua · - | — | unique\_spawn Thall\_Tatrua · THALL\_TATRUA\_TYPE, 0, 0, -1778, 1108, 19.7, 64 |
| SpawnTatrua · - | — | unique\_spawn Tavuel\_Tatrua · TAVUEL\_TATRUA\_TYPE, 0, 0, -1778, 1058, 18.2, 64 |
| SpawnTatrua · - | — | unique\_spawn Va\_Tatrua · VA\_TATRUA\_TYPE, 0, 0, -1778, 1038, 18.2, 64 |
| FakeCombatEvent · 38 | e.joined | SpawnTatrua SpawnTatrua • set\_timer "aggro", 320000 |
| FakeCombatEvent · 41 | otherwise | stop\_timer "aggro" |
| TimerEvent · 47 | e.timer == "aggro" | [L48 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/encounters/SheiVinitras.lua#L48) Sivuelaeus, Rulour, Rashan • SpawnTatrua SpawnTatrua |
| TimerEvent · 50 | e.timer == "depop" | depop |
| FakeDeathEvent · - | — | unique\_spawn Shei\_Vinitras\_ · REAL\_SHEI\_TYPE, 0, 0, -1736, 1082, 22.6, 63 |
| RealCombatEvent · 60 | e.joined | SpawnTatrua SpawnTatrua • set\_timer "aggro", 320000 |
| RealCombatEvent · 66 | otherwise | stop\_timer "aggro" |
| SlayEvent · 73 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(REAL\_SHEI\_TYPE) or eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(FAKE\_SHEI\_TYPE) | spawn2 eq.ChooseRandom(XIN\_XAKRA\_TYPE, XIN\_XAKRE\_TYPE, XIN\_XAKRI\_TYPE, XIN\_XAKRU\_TYPE, eq.ChooseRandom(XIN\_XUKRA\_TYPE, XIN\_XIKRA\_TYPE, XIN\_XEKRA\_TYPE, XIN\_XOKRA\_TYPE, XIN\_XAKRA\_\_TYPE) ), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| SpawnEvent · - | — | set\_timer "depop", DEPOP\_TIMER |
| event\_encounter\_load · - | — | register\_npc\_event "SheiVinitras" Event.slay id SlayEvent |
| event\_encounter\_load · - | — | register\_npc\_event "SheiVinitras" Event.spawn id SpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "SheiVinitras" Event.combat id TrashCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "SheiVinitras" Event.timer id TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "SheiVinitras" Event.combat FAKE\_SHEI\_TYPE FakeCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "SheiVinitras" Event.death FAKE\_SHEI\_TYPE FakeDeathEvent |
| event\_encounter\_load · - | — | register\_npc\_event "SheiVinitras" Event.slay FAKE\_SHEI\_TYPE SlayEvent |
| event\_encounter\_load · - | — | register\_npc\_event "SheiVinitras" Event.spawn REAL\_SHEI\_TYPE SpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "SheiVinitras" Event.combat REAL\_SHEI\_TYPE RealCombatEvent |
| event\_encounter\_load · - | — | register\_npc\_event "SheiVinitras" Event.timer REAL\_SHEI\_TYPE TimerEvent |
| event\_encounter\_load · - | — | register\_npc\_event "SheiVinitras" Event.slay REAL\_SHEI\_TYPE SlayEvent |

## T00216

**The Insanity Crawler** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23The_Insanity_Crawler.lua)

NPC candidates 179001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23The_Insanity_Crawler.lua#L2) Centi, Something, Akheva, frightened, squealing, wondering, hallways, possibly · directions, question |
| event\_spawn · - | — | set\_timer "depop", 2940000 |
| event\_timer · 7 | e.timer == "depop" | depop\_with\_timer |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X - 5, NPC.Y, NPC.Z, NPC.Heading |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X + 5, NPC.Y, NPC.Z, NPC.Heading |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X, NPC.Y - 5, NPC.Z, NPC.Heading |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X, NPC.Y + 5, NPC.Z, NPC.Heading |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X, NPC.Y + 10, NPC.Z, NPC.Heading |

## T00227

**The Insanity Crawler** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/The_Insanity_Crawler.lua)

NPC candidates 179001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "cast", 1000 |
| event\_spawn · - | — | set\_timer "depop", 3000 |
| event\_timer · 7 | e.timer == "cast" | stop\_timer "cast" • CastSpell 2817, NPC.ID, 0, 1 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |

## T00217

**The Itraer Vius** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23The_Itraer_Vius.lua)

NPC candidates 179037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "cast", 1000 |
| event\_spawn · - | — | set\_timer "depop", 3000 |
| event\_timer · 7 | e.timer == "cast" | stop\_timer "cast" • CastSpell 2818, NPC.ID, 0, 1 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |

## T00218

**The Spirit of Akelha-Ra** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23The_Spirit_of_Akelha-Ra.lua)

NPC candidates 179019

**Inputs** · hail / tormented prison / spirits / atenha\`ra / vex thal / frame \| scepter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · 6 | e.timer == "depop" | depop |
| event\_say · 12 | e.message:findi("hail") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23The_Spirit_of_Akelha-Ra.lua#L13) \[tormented prison\] · impression, releasing, tormented, distinct, darkest · gratitude, greeting |
| event\_say · 14 | e.message:findi("tormented prison") | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23The_Spirit_of_Akelha-Ra.lua#L15) \[spirits\] · Akelha, Luclin, Akheva, imprisonment, existence, priestess, spirit's, appears · directions |
| event\_say · 16 | e.message:findi("spirits") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23The_Spirit_of_Akelha-Ra.lua#L17) \[Atenha\`Ra\] · Akheva, Death, Atenha, imprisonment, seperation, creation, entities, followed · hunt, directions, conflict |
| event\_say · 18 | e.message:findi("atenha\`ra") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23The_Spirit_of_Akelha-Ra.lua#L19) \[Vex Thal\] · Atenha, Vex, Thal, Orb, Luclinite, Shissar, consciousness, reassembled, manipulate, reflection, celestial · directions |
| event\_say · 20 | e.message:findi("vex thal") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23The_Spirit_of_Akelha-Ra.lua#L21) Vex, Thal, Akheva, Luclin's, Akelha, disappears, existence, directly, entirely, silently · directions · variable |
| event\_say · 22 | e.message:findi("frame") or e.message:findi("scepter") | [L23 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23The_Spirit_of_Akelha-Ra.lua#L23) evaporates, creature, disrupts, audible, forward |
| event\_trade · 29 | Essence Emerald #9963 | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23The_Spirit_of_Akelha-Ra.lua#L30) Akhevan, Vyanemis, Tuis, disappears, absorbed, directly, suddenly, flicker · variable • QuestReward Shadowed Scepter Frame #17323 · XP 20000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00228

**The stones** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/The_stones.lua)

NPC candidates 179149

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 #The\_Va\`Dyn · 179034, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## T00229

**The temple** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/The_temple.lua)

NPC candidates 179029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "cast", 1000 |
| event\_spawn · - | — | set\_timer "depop", 3000 |
| event\_timer · 7 | e.timer == "cast" | stop\_timer "cast" • CastSpell 2815, NPC.ID, 0, 1 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |

## T00219

**The Va-Dyn** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/%23The_Va-Dyn.lua)

NPC candidates 179178

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "cast", 1000 |
| event\_spawn · - | — | set\_timer "depop", 3000 |
| event\_timer · 7 | e.timer == "cast" | stop\_timer "cast" • CastSpell 2816, NPC.ID, 0, 1 |
| event\_timer · 10 | e.timer == "depop" | stop\_timer "depop" • depop |

## T00230

**You can feel** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/You_can_feel.lua)

NPC candidates 179170

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 The\_Insanity\_Crawler · 179016, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • depop\_with\_timer |

## T00231

**You feel** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/You_feel.lua)

NPC candidates 179339

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/You_feel.lua#L3) crawling • spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X+4, NPC.Y-11, NPC.Z, NPC.Heading • spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X+11, NPC.Y-9, NPC.Z, NPC.Heading • spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X-5, NPC.Y+13, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_combat · 2>8 | e.joined → math.random(1,2) == 2 | spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X-14, NPC.Y+8, NPC.Z, NPC.Heading |

## T00232

**You trip** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/You_trip.lua)

NPC candidates 179162

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/akheva/You_trip.lua#L3) crack, floor • depop\_with\_timer |

