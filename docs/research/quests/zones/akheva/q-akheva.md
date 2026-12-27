# Akheva Ruins · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A mind worm](#q00339) · [A rock](#q00340) · [A shade golem](#q00341) · [A shadow reaver](#q00342) · [A shimmering presence](#q00334) · [Sacrificed Remains](#q00343) · [script init](#q00353) · [Scurrying](#q00344) · [Shadows](#q00345) · [SheiVinitras](#q00352) · [The Insanity Crawler](#q00335) · [The Insanity Crawler](#q00346) · [The Itraer Vius](#q00336) · [The Spirit of Akelha-Ra](#q00337) · [The stones](#q00347) · [The temple](#q00348) · [The Va-Dyn](#q00338) · [You can feel](#q00349) · [You feel](#q00350) · [You trip](#q00351)

## Q00339

**A mind worm** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/A_mind_worm.lua)

NPC candidates 179003

Source text matches [T00220](../../zones/akheva/t-akheva.md#t00220). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00340

**A rock** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/A_rock.lua)

NPC candidates 179148

Source text matches [T00221](../../zones/akheva/t-akheva.md#t00221). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00341

**A shade golem** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/A_shade_golem.lua)

NPC candidates 179015

Source text matches [T00222](../../zones/akheva/t-akheva.md#t00222). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00342

**A shadow reaver** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/A_shadow_reaver.lua)

NPC candidates 179346

Source text matches [T00223](../../zones/akheva/t-akheva.md#t00223). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00334

**A shimmering presence** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23A_shimmering_presence.lua)

NPC candidates 179018

**Inputs** · hail / memories / great temple / ornate robes

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23A_shimmering_presence.lua#L3) \[memories\] · recognize, memories, perverse, spirit's, together |
| event\_say · 4 | e.message:findi("memories") | [L5 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23A_shimmering_presence.lua#L5) \[great temple\] · Luclin, lightning, brighter, creeping, entrance, standing |
| event\_say · 6 | e.message:findi("great temple") | [L7 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23A_shimmering_presence.lua#L7) \[ornate robes\] · You're, beautiful, continues, obviously, compared, creature |
| event\_say · 8 | e.message:findi("ornate robes") | [L9 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23A_shimmering_presence.lua#L9) disappears, dissipates, unfamiliar, continues, seemingly |
| event\_trade · 15 | Summoned: Wisp Stone #10294 | [L16 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23A_shimmering_presence.lua#L16) Fear, impenetrable, accommodate, surrounded, disregard, complete · request, directions • spawn2 #The\_Spirit\_of\_Akelha\`Ra · 179019, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • QuestReward none · XP 10000 · coin 0c 0s 0g 0p • depop |
| event\_trade · 20 | player:IsSelfFound() \>= 1 and Fire Emerald #10033 | [L21 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23A_shimmering_presence.lua#L21) Fear, impenetrable, accommodate, surrounded, disregard, complete · request, directions • spawn2 #The\_Spirit\_of\_Akelha\`Ra · 179019, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 • QuestReward none · XP 10000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00343

**Sacrificed Remains** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/Sacrificed_Remains.lua)

NPC candidates 179025

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | math.random(1,100) \<= 50 | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/Sacrificed_Remains.lua#L3) coalescing, shimmering, disolves, presence, energy • spawn2 #A\_shimmering\_presence · 179018, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · 5 | otherwise | [L6 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/Sacrificed_Remains.lua#L6) explodes, shower, green, slime • spawn2 The\_temple · 179029, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |

## Q00353

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/script_init.lua)

Source text matches [T00235](../../zones/akheva/t-akheva.md#t00235). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00344

**Scurrying** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/Scurrying.lua)

NPC candidates 179168

Source text matches [T00225](../../zones/akheva/t-akheva.md#t00225). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00345

**Shadows** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/Shadows.lua)

NPC candidates 179172

Source text matches [T00226](../../zones/akheva/t-akheva.md#t00226). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00352

**SheiVinitras** · dialogue, encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/encounters/SheiVinitras.lua)

NPC candidates 179032, 179017

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| SpawnTatrua · - | — | unique\_spawn Diabo\_Tatrua · DIABO\_TATRUA\_TYPE, 0, 1, -1778, 1128, 19.7, 64 |
| SpawnTatrua · - | — | unique\_spawn Thall\_Tatrua · THALL\_TATRUA\_TYPE, 0, 1, -1778, 1108, 19.7, 64 |
| SpawnTatrua · - | — | unique\_spawn Tavuel\_Tatrua · TAVUEL\_TATRUA\_TYPE, 0, 1, -1778, 1058, 18.2, 64 |
| SpawnTatrua · - | — | unique\_spawn Va\_Tatrua · VA\_TATRUA\_TYPE, 0, 1, -1778, 1038, 18.2, 64 |
| FakeCombatEvent · 38 | e.joined | SpawnTatrua SpawnTatrua • set\_timer "aggro", 320000 |
| FakeCombatEvent · 41 | otherwise | stop\_timer "aggro" |
| TimerEvent · 47 | e.timer == "aggro" | [L48 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/encounters/SheiVinitras.lua#L48) Sivuelaeus, Rulour, Rashan • SpawnTatrua SpawnTatrua |
| TimerEvent · 50 | e.timer == "depop" | depop |
| FakeDeathEvent · - | — | unique\_spawn Shei\_Vinitras\_ · REAL\_SHEI\_TYPE, 0, 1, -1736, 1082, 22.6, 63 |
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

## Q00335

**The Insanity Crawler** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Insanity_Crawler.lua)

NPC candidates 179001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Insanity_Crawler.lua#L2) Centi, Something, Akheva, frightened, squealing, wondering, hallways, possibly · directions, question |
| event\_spawn · - | — | set\_timer "depop", 7200000 |
| event\_timer · 7 | e.timer == "depop" | depop\_with\_timer |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X - 5, NPC.Y, NPC.Z, NPC.Heading |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X + 5, NPC.Y, NPC.Z, NPC.Heading |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X, NPC.Y - 5, NPC.Z, NPC.Heading |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X, NPC.Y + 5, NPC.Z, NPC.Heading |
| event\_slay · - | — | spawn2 A\_mind\_worm · 179003, 0, 0, NPC.X, NPC.Y + 10, NPC.Z, NPC.Heading |

## Q00346

**The Insanity Crawler** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/The_Insanity_Crawler.lua)

NPC candidates 179001

Source text matches [T00227](../../zones/akheva/t-akheva.md#t00227). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00336

**The Itraer Vius** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Itraer_Vius.lua)

NPC candidates 179037

Source text matches [T00217](../../zones/akheva/t-akheva.md#t00217). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00337

**The Spirit of Akelha-Ra** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Spirit_of_Akelha-Ra.lua)

NPC candidates 179019

**Inputs** · hail / tormented prison / spirits / atenha\`ra / vex thal / frame \| scepter

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · 6 | e.timer == "depop" | depop |
| event\_say · 12 | e.message:findi("hail") | [L13 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Spirit_of_Akelha-Ra.lua#L13) \[tormented prison\] · impression, releasing, tormented, distinct, darkest · gratitude, greeting |
| event\_say · 14 | e.message:findi("tormented prison") | [L15 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Spirit_of_Akelha-Ra.lua#L15) \[spirits\] · Akelha, Luclin, Akheva, imprisonment, existence, priestess, spirit's, appears · directions |
| event\_say · 16 | e.message:findi("spirits") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Spirit_of_Akelha-Ra.lua#L17) \[Atenha\`Ra\] · Akheva, Death, Atenha, imprisonment, seperation, creation, entities, followed · hunt, directions, conflict |
| event\_say · 18 | e.message:findi("atenha\`ra") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Spirit_of_Akelha-Ra.lua#L19) \[Vex Thal\] · Atenha, Vex, Thal, Orb, Luclinite, Shissar, consciousness, reassembled, manipulate, reflection, celestial · directions |
| event\_say · 20 | e.message:findi("vex thal") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Spirit_of_Akelha-Ra.lua#L21) Vex, Thal, Akheva, Luclin's, Akelha, disappears, existence, directly, entirely, silently · directions · variable |
| event\_say · 22 | e.message:findi("frame") or e.message:findi("scepter") | [L23 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Spirit_of_Akelha-Ra.lua#L23) evaporates, creature, disrupts, audible, forward |
| event\_trade · 29 | Essence Emerald #9963 | [L30 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Spirit_of_Akelha-Ra.lua#L30) Akhevan, Vyanemis, Tuis, disappears, absorbed, directly, suddenly, flicker · variable • QuestReward Shadowed Scepter Frame #17323 · XP 20000 · coin 0c 0s 0g 0p • depop |
| event\_trade · 33 | player:IsSelfFound() \>= 1 and Ruby #10035 | [L34 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Spirit_of_Akelha-Ra.lua#L34) Akhevan, Vyanemis, Tuis, disappears, absorbed, directly, suddenly, flicker · variable • QuestReward Shadowed Scepter Frame #17323 · XP 20000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00347

**The stones** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/The_stones.lua)

NPC candidates 179149

Source text matches [T00228](../../zones/akheva/t-akheva.md#t00228). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00348

**The temple** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/The_temple.lua)

NPC candidates 179029

Source text matches [T00229](../../zones/akheva/t-akheva.md#t00229). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00338

**The Va-Dyn** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/%23The_Va-Dyn.lua)

NPC candidates 179178

Source text matches [T00219](../../zones/akheva/t-akheva.md#t00219). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00349

**You can feel** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/You_can_feel.lua)

NPC candidates 179170

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | depop\_with\_timer |

## Q00350

**You feel** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/You_feel.lua)

NPC candidates 179339

Source text matches [T00231](../../zones/akheva/t-akheva.md#t00231). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00351

**You trip** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/akheva/You_trip.lua)

NPC candidates 179162

Source text matches [T00232](../../zones/akheva/t-akheva.md#t00232). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

