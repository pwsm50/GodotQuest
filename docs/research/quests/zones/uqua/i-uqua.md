# uqua · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a coercing spirit](#i07591) · [a coercing spirit](#i07623) · [a construct of fury](#i07624) · [a construct of rage](#i07625) · [a destructive channeler](#i07592) · [a destructive channeler](#i07593) · [a disciple of destruction](#i07626) · [a disciple of fury](#i07594) · [a disciple of rage](#i07595) · [a fury behemoth](#i07596) · [a fury behemoth](#i07627) · [a jet flame](#i07628) · [a malevolent spirit](#i07597) · [a malevolent spirit](#i07629) · [a rage behemoth](#i07598) · [a rage behemoth](#i07630) · [a slighted spirit](#i07599) · [a slighted spirit](#i07631) · [a spectral guide](#i07632) · [a spirit guardian](#i07633) · [a spiteful spirit](#i07600) · [A summoner of destruction](#i07616) · [A summoner of destruction](#i07617) · [A summoner of destruction](#i07618) · [a trusik anchorite](#i07601) · [a trusik anchorite](#i07614) · [a trusik ascetic](#i07602) · [a trusik ascetic](#i07610) · [a trusik ascetic](#i07615) · [a trusik ritualist](#i07603) · [a trusik ritualist](#i07612) · [a trusik stalker](#i07604) · [a trusik stalker](#i07613) · [a trusik summoner](#i07605) · [a trusik summoner](#i07611) · [a vengeful spirit](#i07606) · [a vindictive spirit](#i07607) · [an anchorite of destruction](#i07634) · [an avenging spirit](#i07608) · [an infuriated spirit](#i07609) · [an infuriated spirit](#i07635) · [Aura of Destruction](#i07569) · [Devastating Construct](#i07570) · [Gas Chamber 1](#i07571) · [Gas Chamber 2](#i07572) · [Gas Chamber Cheater](#i07573) · [Gas Chamber Cheater 2](#i07574) · [Guardian of Destruction](#i07575) · [Guardian of Destruction](#i07619) · [lockout uqua](#i07636) · [player](#i07637) · [Preshna the Lost](#i07576) · [Specter of Barxt](#i07577) · [Specter of Fury](#i07578) · [Specter of Rage](#i07579) · [Spectral Trushar Worshipper](#i07620) · [Tqiv Araxt the Enraged](#i07580) · [Tqiv Araxt the Enraged](#i07621) · [Tqiv Qukret the Furious](#i07581) · [Tqiv Qukret the Furious](#i07622) · [Trap Uqua 1](#i07582) · [Trap Uqua 2](#i07583) · [Trap Uqua 3](#i07584) · [Trap Uqua 4](#i07585) · [Trap Uqua 5](#i07586) · [Trap Uqua 6](#i07587) · [Trap Uqua 7](#i07588) · [Trap Uqua 8](#i07589) · [Vrex Barxt Qurat](#i07590)

## I07591

**a coercing spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_coercing_spirit.lua)

NPC candidates 292043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", math.random(30,60) \* 1000 |
| event\_timer · - | — | depop |
| event\_slay · 10 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07623

**a coercing spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_coercing_spirit.lua)

NPC candidates 292063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07624

**a construct of fury** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_construct_of_fury.lua)

NPC candidates 292018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Tqiv\_Qukret\_the\_Furious · 292021, 1 |
| event\_slay · 6 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07625

**a construct of rage** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_construct_of_rage.lua)

NPC candidates 292015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Tqiv\_Araxt\_the\_Enraged · 292022, 1 |
| event\_slay · 6 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07592

**a destructive channeler** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_destructive_channeler.lua)

NPC candidates 292074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 10 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 10>12 | e.timer=="OOBcheck" → NPC.Y \< -184 | CastSpell 3791, NPC.ID |
| event\_timer · 10>16 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 19>22 | e.timer == "aoe" → get\_client.valid | CastSpell 5055, get\_client.ID |
| event\_spawn · - | — | set\_timer "aoe", 195 \* 1000 |

## I07593

**a destructive channeler** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_destructive_channeler_.lua)

NPC candidates 292075

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 4 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 10 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 10>12 | e.timer=="OOBcheck" → NPC.Y \< -184 | CastSpell 3791, NPC.ID |
| event\_timer · 10>16 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |
| event\_timer · 19>22 | e.timer == "aoe" → get\_client.valid | CastSpell 5056, get\_client.ID |
| event\_spawn · - | — | set\_timer "aoe", 195 \* 1000 |

## I07626

**a disciple of destruction** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_disciple_of_destruction_.lua)

NPC candidates 292023, 292038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Vrex\_Barxt\_Qurat · 292069, 1 |
| event\_death\_complete · - | — | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_disciple_of_destruction_.lua#L3) Barxt, destructive, dissipates, causing, damage, energy |
| event\_combat · 7 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 9 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 28 | e.timer == "OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 28>30 | e.timer == "OOBcheck" → NPC.Y \< -184 | CastSpell 3791, NPC.ID |
| event\_timer · 28>34 | e.timer == "OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I07594

**a disciple of fury** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_disciple_of_fury.lua)

NPC candidates 292036, 292035, 292017, 292016, 292037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07595

**a disciple of rage** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_disciple_of_rage.lua)

NPC candidates 292013, 292034, 292014, 292033, 292032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07596

**a fury behemoth** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_fury_behemoth.lua)

NPC candidates 292019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07627

**a fury behemoth** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_fury_behemoth.lua)

NPC candidates 292019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_fury_behemoth.lua#L2) enemies, forward, strides, deal |
| event\_death\_complete · - | — | set\_global instance\_id.."\_uquafurydoor", "1", 3, "H6" |
| event\_slay · 11 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07628

**a jet flame** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_jet_flame.lua)

NPC candidates 292084

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_timer · 3 | e.timer == "aoe" | stop\_timer "aoe" • CastSpell 2490, NPC.ID • set\_timer "aoetwo", 8 \* 1000 |
| event\_timer · 7 | e.timer == "aoetwo" | stop\_timer "aoetwo" • CastSpell 2490, NPC.ID • set\_timer "aoethree", 8 \* 1000 |
| event\_timer · 11 | e.timer == "aoethree" | stop\_timer "aoethree" • CastSpell 2490, NPC.ID • depop |
| event\_spawn · - | — | set\_timer "aoe", 1 \* 1000 |
| event\_slay · 23 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07597

**a malevolent spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_malevolent_spirit.lua)

NPC candidates 292044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", math.random(30,60) \* 1000 |
| event\_timer · - | — | depop |
| event\_slay · 10 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07629

**a malevolent spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_malevolent_spirit.lua)

NPC candidates 292062

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07598

**a rage behemoth** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_rage_behemoth.lua)

NPC candidates 292020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07630

**a rage behemoth** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_rage_behemoth.lua)

NPC candidates 292020

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_rage_behemoth.lua#L2) enemies, forward, strides, deal |
| event\_death\_complete · - | — | set\_global instance\_id.."\_uquaragedoor", "1", 3, "H6" |
| event\_slay · 11 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07599

**a slighted spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_slighted_spirit.lua)

NPC candidates 292045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", math.random(30,60) \* 1000 |
| event\_timer · - | — | depop |
| event\_slay · 10 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07631

**a slighted spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_slighted_spirit.lua)

NPC candidates 292064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07632

**a spectral guide** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_spectral_guide.lua)

NPC candidates 292039

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_spectral_guide.lua#L3) destruction, vengeance, hesitate, meddling, spirits · request, directions |

## I07633

**a spirit guardian** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_spirit_guardian.lua)

NPC candidates 292008

**Inputs** · hail / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | rage\_fury == 0 → e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_spirit_guardian.lua#L8) \[ready\] · Behind, Trushar, Defeating, Chamber, Rites, Barxt, simultaneously, destruction, corruption, harbingers, successful · request, directions, standing |
| event\_say · 6>9>10 | rage\_fury == 0 → e.message:findi("ready") → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(292054) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(292053) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(292042) | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_spirit_guardian.lua#L12) protect, trials, begin, gods • depop 292019 • depop 292020 • spawn2 a\_rage\_behemoth · 292056, 0, 0, -822, -1249, 8, 376 • spawn2 a\_fury\_behemoth · 292055, 0, 0, -917, -1251, 8, 122 • set\_timer "fail", 90 \* 60 \* 1000 |
| event\_say · 6>9>19 | rage\_fury == 0 → e.message:findi("ready") → otherwise | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_spirit_guardian.lua#L20) Trusik, proceeding, bypassed, entrance, passages, further |
| event\_timer · 30 | e.timer == "fail" | [L33 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_spirit_guardian.lua#L33) punishment, elapsed, failure, nothing, suffer • stop\_timer "fail\_timer" • set\_global instance\_id.."\_destper", "1", 3, "H6" |
| event\_timer · 34 | e.timer == "orb" | stop\_timer "orb" • set\_global instance\_id.."\_spectre\_door", "1", 3, "H6" • spawn2 a\_coercing\_spirit · 292063, 0, 0, -836, -692, 25, 510 • spawn2 a\_coercing\_spirit · 292063, 0, 0, -906, -636, 25, 26 • spawn2 eq.ChooseRandom(292062,292064,292085), 0, 0, -869, -691, 25, 508 • spawn2 eq.ChooseRandom(292062,292064,292085), 0, 0, -836, -637, 26, 254 • spawn2 eq.ChooseRandom(292062,292064,292085), 0, 0, -906, -692, 25, 26 • spawn2 eq.ChooseRandom(292062,292064,292085), 0, 0, -883, -636, 26, 266 • spawn2 eq.ChooseRandom(292062,292064,292085), 0, 0, -850, -637, 26, 254 • spawn2 #Devastating\_Construct · 292065, 5, 0, -871, -209, 59, 250 • spawn2 #Preshna\_the\_Lost · 292066, 0, 0, -871, -209, 59, 250 • spawn2 #Guardian\_of\_Destruction · 292067, 0, 0, -866, -43, 61, 260 • spawn2 Vrex\_Barxt\_Qurat · 292068, 0, 0, -869, -16, 65, 250 • spawn2 A\_summoner\_of\_destruction · 292086, 0, 0, -813, -74, 59, 472 • spawn2 A\_summoner\_of\_destruction · 292086, 0, 0, -902, -83, 59, 26 • spawn2 A\_summoner\_of\_destruction · 292086, 0, 0, -904, 109, 59, 226 • spawn2 A\_summoner\_of\_destruction · 292086, 0, 0, -827, 110, 59, 270 • spawn2 A\_summoner\_of\_destruction · 292087, 0, 0, -822, -77, 59, 474 • spawn2 A\_summoner\_of\_destruction · 292087, 0, 0, -911, -79, 59, 22 • spawn2 A\_summoner\_of\_destruction · 292087, 0, 0, -895, 112, 59, 228 • spawn2 A\_summoner\_of\_destruction · 292087, 0, 0, -817, 106, 59, 282 • spawn2 A\_summoner\_of\_destruction · 292088, 0, 0, -830, -83, 59, 478 • spawn2 A\_summoner\_of\_destruction · 292088, 0, 0, -921, -76, 59, 32 • spawn2 A\_summoner\_of\_destruction · 292088, 0, 0, -886, 117, 59, 226 • spawn2 A\_summoner\_of\_destruction · 292088, 0, 0, -808, 102, 59, 290 • depop |
| event\_signal · 83>85 | counter == 2 → qglobals\[instance\_id.. '\_destper'\] == nil | [L87 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_spirit_guardian.lua#L87) Altar, Fury, Rage, Aura, Destruction, illuminates, momentarily, dissipate, tendrils, causing · standing • set\_global instance\_id.."\_destoff", "1", 3, "H6" |
| event\_signal · 83 | counter == 2 | [L89 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/a_spirit_guardian.lua#L89) While, Trushar, transferring, chambers, continue, guardian, prevent · conflict • stop\_timer "fail\_timer" • set\_timer "orb", 20 \* 1000 |

## I07600

**a spiteful spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_spiteful_spirit.lua)

NPC candidates 292046

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", math.random(30,60) \* 1000 |
| event\_timer · - | — | depop |
| event\_slay · 10 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07616

**A summoner of destruction** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/292086.lua)

NPC candidates 292086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | SetAppearance 3 |
| event\_signal · 6 | otherwise | SetAppearance 0 |

## I07617

**A summoner of destruction** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/292087.lua)

NPC candidates 292087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | SetAppearance 3 |
| event\_signal · 6 | otherwise | SetAppearance 0 |

## I07618

**A summoner of destruction** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/292088.lua)

NPC candidates 292088

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 4 | e.signal == 1 | SetAppearance 3 |
| event\_signal · 6 | otherwise | SetAppearance 0 |

## I07601

**a trusik anchorite** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_trusik_anchorite.lua)

NPC candidates 292009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07614

**a trusik anchorite** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/292029.lua)

NPC candidates 292029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 4 | NPC.Grid == 1 and e.wp == 7 | signal #Trap\_Uqua\_1 · 292042, 1 |
| event\_waypoint\_arrive · 7 | NPC.Grid == 2 and e.wp == 12 | signal #Trap\_Uqua\_2 · 292053, 1 |
| event\_waypoint\_arrive · 10 | NPC.Grid == 3 and e.wp == 14 | signal #Trap\_Uqua\_3 · 292054, 1 |
| event\_waypoint\_arrive · 13 | NPC.Grid == 4 and e.wp == 22 | signal #Trap\_Uqua\_4 · 292060, 1 |
| event\_waypoint\_arrive · 16 | NPC.Grid == 6 and e.wp == 22 | signal #Trap\_Uqua\_5 · 292059, 1 |
| event\_waypoint\_arrive · 19 | NPC.Grid == 7 and e.wp == 22 | signal #Trap\_Uqua\_6 · 292058, 1 |
| event\_waypoint\_arrive · 22 | NPC.Grid == 8 and e.wp == 22 | signal #Trap\_Uqua\_7 · 292057, 1 |
| event\_waypoint\_arrive · 25 | NPC.Grid == 9 and e.wp == 9 | signal #Trap\_Uqua\_8 · 292061, 1 |
| event\_death\_complete · 33 | NPC:CastToNPC().Grid == 1 | signal #Trap\_Uqua\_1 · 292042, 2 |
| event\_death\_complete · 35 | NPC:CastToNPC().Grid == 2 | signal #Trap\_Uqua\_2 · 292053, 2 |
| event\_death\_complete · 37 | NPC:CastToNPC().Grid == 3 | signal #Trap\_Uqua\_3 · 292054, 2 |
| event\_death\_complete · 39 | NPC:CastToNPC().Grid == 4 | signal #Trap\_Uqua\_4 · 292060, 2 |
| event\_death\_complete · 41 | NPC:CastToNPC().Grid == 6 | signal #Trap\_Uqua\_5 · 292059, 2 |
| event\_death\_complete · 43 | NPC:CastToNPC().Grid == 7 | signal #Trap\_Uqua\_6 · 292058, 2 |
| event\_death\_complete · 45 | NPC:CastToNPC().Grid == 8 | signal #Trap\_Uqua\_7 · 292057, 2 |
| event\_death\_complete · 47 | NPC:CastToNPC().Grid == 9 | signal #Trap\_Uqua\_8 · 292061, 2 |
| event\_signal · 53 | NPC.Grid == 1 and e.signal == 1 | depop |
| event\_signal · 55 | NPC.Grid == 2 and e.signal == 2 | depop |
| event\_signal · 57 | NPC.Grid == 3 and e.signal == 3 | depop |
| event\_signal · 59 | NPC.Grid == 4 and e.signal == 4 | depop |
| event\_signal · 61 | NPC.Grid == 6 and e.signal == 5 | depop |
| event\_signal · 63 | NPC.Grid == 7 and e.signal == 6 | depop |
| event\_signal · 65 | NPC.Grid == 8 and e.signal == 7 | depop |
| event\_signal · 67 | NPC.Grid == 9 and e.signal == 8 | depop |
| event\_slay · 73 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07602

**a trusik ascetic** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_trusik_ascetic.lua)

NPC candidates 292012, 292027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07610

**a trusik ascetic** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/292001.lua)

NPC candidates 292001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 4 | NPC.Grid == 1 and e.wp == 7 | signal #Trap\_Uqua\_1 · 292042, 1 |
| event\_waypoint\_arrive · 7 | NPC.Grid == 2 and e.wp == 12 | signal #Trap\_Uqua\_2 · 292053, 1 |
| event\_waypoint\_arrive · 10 | NPC.Grid == 3 and e.wp == 14 | signal #Trap\_Uqua\_3 · 292054, 1 |
| event\_waypoint\_arrive · 13 | NPC.Grid == 4 and e.wp == 22 | signal #Trap\_Uqua\_4 · 292060, 1 |
| event\_waypoint\_arrive · 16 | NPC.Grid == 6 and e.wp == 22 | signal #Trap\_Uqua\_5 · 292059, 1 |
| event\_waypoint\_arrive · 19 | NPC.Grid == 7 and e.wp == 22 | signal #Trap\_Uqua\_6 · 292058, 1 |
| event\_waypoint\_arrive · 22 | NPC.Grid == 8 and e.wp == 22 | signal #Trap\_Uqua\_7 · 292057, 1 |
| event\_waypoint\_arrive · 25 | NPC.Grid == 9 and e.wp == 9 | signal #Trap\_Uqua\_8 · 292061, 1 |
| event\_death\_complete · 33 | NPC:CastToNPC().Grid == 1 | signal #Trap\_Uqua\_1 · 292042, 2 |
| event\_death\_complete · 35 | NPC:CastToNPC().Grid == 2 | signal #Trap\_Uqua\_2 · 292053, 2 |
| event\_death\_complete · 37 | NPC:CastToNPC().Grid == 3 | signal #Trap\_Uqua\_3 · 292054, 2 |
| event\_death\_complete · 39 | NPC:CastToNPC().Grid == 4 | signal #Trap\_Uqua\_4 · 292060, 2 |
| event\_death\_complete · 41 | NPC:CastToNPC().Grid == 6 | signal #Trap\_Uqua\_5 · 292059, 2 |
| event\_death\_complete · 43 | NPC:CastToNPC().Grid == 7 | signal #Trap\_Uqua\_6 · 292058, 2 |
| event\_death\_complete · 45 | NPC:CastToNPC().Grid == 8 | signal #Trap\_Uqua\_7 · 292057, 2 |
| event\_death\_complete · 47 | NPC:CastToNPC().Grid == 9 | signal #Trap\_Uqua\_8 · 292061, 2 |
| event\_signal · 53 | NPC.Grid == 1 and e.signal == 1 | depop |
| event\_signal · 55 | NPC.Grid == 2 and e.signal == 2 | depop |
| event\_signal · 57 | NPC.Grid == 3 and e.signal == 3 | depop |
| event\_signal · 59 | NPC.Grid == 4 and e.signal == 4 | depop |
| event\_signal · 61 | NPC.Grid == 6 and e.signal == 5 | depop |
| event\_signal · 63 | NPC.Grid == 7 and e.signal == 6 | depop |
| event\_signal · 65 | NPC.Grid == 8 and e.signal == 7 | depop |
| event\_signal · 67 | NPC.Grid == 9 and e.signal == 8 | depop |
| event\_slay · 73 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07615

**a trusik ascetic** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/292030.lua)

NPC candidates 292030

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 4 | NPC.Grid == 1 and e.wp == 7 | signal #Trap\_Uqua\_1 · 292042, 1 |
| event\_waypoint\_arrive · 7 | NPC.Grid == 2 and e.wp == 12 | signal #Trap\_Uqua\_2 · 292053, 1 |
| event\_waypoint\_arrive · 10 | NPC.Grid == 3 and e.wp == 14 | signal #Trap\_Uqua\_3 · 292054, 1 |
| event\_waypoint\_arrive · 13 | NPC.Grid == 4 and e.wp == 22 | signal #Trap\_Uqua\_4 · 292060, 1 |
| event\_waypoint\_arrive · 16 | NPC.Grid == 6 and e.wp == 22 | signal #Trap\_Uqua\_5 · 292059, 1 |
| event\_waypoint\_arrive · 19 | NPC.Grid == 7 and e.wp == 22 | signal #Trap\_Uqua\_6 · 292058, 1 |
| event\_waypoint\_arrive · 22 | NPC.Grid == 8 and e.wp == 22 | signal #Trap\_Uqua\_7 · 292057, 1 |
| event\_waypoint\_arrive · 25 | NPC.Grid == 9 and e.wp == 9 | signal #Trap\_Uqua\_8 · 292061, 1 |
| event\_death\_complete · 33 | NPC:CastToNPC().Grid == 1 | signal #Trap\_Uqua\_1 · 292042, 2 |
| event\_death\_complete · 35 | NPC:CastToNPC().Grid == 2 | signal #Trap\_Uqua\_2 · 292053, 2 |
| event\_death\_complete · 37 | NPC:CastToNPC().Grid == 3 | signal #Trap\_Uqua\_3 · 292054, 2 |
| event\_death\_complete · 39 | NPC:CastToNPC().Grid == 4 | signal #Trap\_Uqua\_4 · 292060, 2 |
| event\_death\_complete · 41 | NPC:CastToNPC().Grid == 6 | signal #Trap\_Uqua\_5 · 292059, 2 |
| event\_death\_complete · 43 | NPC:CastToNPC().Grid == 7 | signal #Trap\_Uqua\_6 · 292058, 2 |
| event\_death\_complete · 45 | NPC:CastToNPC().Grid == 8 | signal #Trap\_Uqua\_7 · 292057, 2 |
| event\_death\_complete · 47 | NPC:CastToNPC().Grid == 9 | signal #Trap\_Uqua\_8 · 292061, 2 |
| event\_signal · 53 | NPC.Grid == 1 and e.signal == 1 | depop |
| event\_signal · 55 | NPC.Grid == 2 and e.signal == 2 | depop |
| event\_signal · 57 | NPC.Grid == 3 and e.signal == 3 | depop |
| event\_signal · 59 | NPC.Grid == 4 and e.signal == 4 | depop |
| event\_signal · 61 | NPC.Grid == 6 and e.signal == 5 | depop |
| event\_signal · 63 | NPC.Grid == 7 and e.signal == 6 | depop |
| event\_signal · 65 | NPC.Grid == 8 and e.signal == 7 | depop |
| event\_signal · 67 | NPC.Grid == 9 and e.signal == 8 | depop |
| event\_slay · 73 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07603

**a trusik ritualist** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_trusik_ritualist.lua)

NPC candidates 292010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07612

**a trusik ritualist** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/292005.lua)

NPC candidates 292005

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 4 | NPC.Grid == 1 and e.wp == 7 | signal #Trap\_Uqua\_1 · 292042, 1 |
| event\_waypoint\_arrive · 7 | NPC.Grid == 2 and e.wp == 12 | signal #Trap\_Uqua\_2 · 292053, 1 |
| event\_waypoint\_arrive · 10 | NPC.Grid == 3 and e.wp == 14 | signal #Trap\_Uqua\_3 · 292054, 1 |
| event\_waypoint\_arrive · 13 | NPC.Grid == 4 and e.wp == 22 | signal #Trap\_Uqua\_4 · 292060, 1 |
| event\_waypoint\_arrive · 16 | NPC.Grid == 6 and e.wp == 22 | signal #Trap\_Uqua\_5 · 292059, 1 |
| event\_waypoint\_arrive · 19 | NPC.Grid == 7 and e.wp == 22 | signal #Trap\_Uqua\_6 · 292058, 1 |
| event\_waypoint\_arrive · 22 | NPC.Grid == 8 and e.wp == 22 | signal #Trap\_Uqua\_7 · 292057, 1 |
| event\_waypoint\_arrive · 25 | NPC.Grid == 9 and e.wp == 9 | signal #Trap\_Uqua\_8 · 292061, 1 |
| event\_death\_complete · 33 | NPC:CastToNPC().Grid == 1 | signal #Trap\_Uqua\_1 · 292042, 2 |
| event\_death\_complete · 35 | NPC:CastToNPC().Grid == 2 | signal #Trap\_Uqua\_2 · 292053, 2 |
| event\_death\_complete · 37 | NPC:CastToNPC().Grid == 3 | signal #Trap\_Uqua\_3 · 292054, 2 |
| event\_death\_complete · 39 | NPC:CastToNPC().Grid == 4 | signal #Trap\_Uqua\_4 · 292060, 2 |
| event\_death\_complete · 41 | NPC:CastToNPC().Grid == 6 | signal #Trap\_Uqua\_5 · 292059, 2 |
| event\_death\_complete · 43 | NPC:CastToNPC().Grid == 7 | signal #Trap\_Uqua\_6 · 292058, 2 |
| event\_death\_complete · 45 | NPC:CastToNPC().Grid == 8 | signal #Trap\_Uqua\_7 · 292057, 2 |
| event\_death\_complete · 47 | NPC:CastToNPC().Grid == 9 | signal #Trap\_Uqua\_8 · 292061, 2 |
| event\_signal · 53 | NPC.Grid == 1 and e.signal == 1 | depop |
| event\_signal · 55 | NPC.Grid == 2 and e.signal == 2 | depop |
| event\_signal · 57 | NPC.Grid == 3 and e.signal == 3 | depop |
| event\_signal · 59 | NPC.Grid == 4 and e.signal == 4 | depop |
| event\_signal · 61 | NPC.Grid == 6 and e.signal == 5 | depop |
| event\_signal · 63 | NPC.Grid == 7 and e.signal == 6 | depop |
| event\_signal · 65 | NPC.Grid == 8 and e.signal == 7 | depop |
| event\_signal · 67 | NPC.Grid == 9 and e.signal == 8 | depop |
| event\_slay · 73 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07604

**a trusik stalker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_trusik_stalker.lua)

NPC candidates 292007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07613

**a trusik stalker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/292006.lua)

NPC candidates 292006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 4 | NPC.Grid == 1 and e.wp == 7 | signal #Trap\_Uqua\_1 · 292042, 1 |
| event\_waypoint\_arrive · 7 | NPC.Grid == 2 and e.wp == 12 | signal #Trap\_Uqua\_2 · 292053, 1 |
| event\_waypoint\_arrive · 10 | NPC.Grid == 3 and e.wp == 14 | signal #Trap\_Uqua\_3 · 292054, 1 |
| event\_waypoint\_arrive · 13 | NPC.Grid == 4 and e.wp == 22 | signal #Trap\_Uqua\_4 · 292060, 1 |
| event\_waypoint\_arrive · 16 | NPC.Grid == 6 and e.wp == 22 | signal #Trap\_Uqua\_5 · 292059, 1 |
| event\_waypoint\_arrive · 19 | NPC.Grid == 7 and e.wp == 22 | signal #Trap\_Uqua\_6 · 292058, 1 |
| event\_waypoint\_arrive · 22 | NPC.Grid == 8 and e.wp == 22 | signal #Trap\_Uqua\_7 · 292057, 1 |
| event\_waypoint\_arrive · 25 | NPC.Grid == 9 and e.wp == 9 | signal #Trap\_Uqua\_8 · 292061, 1 |
| event\_death\_complete · 33 | NPC:CastToNPC().Grid == 1 | signal #Trap\_Uqua\_1 · 292042, 2 |
| event\_death\_complete · 35 | NPC:CastToNPC().Grid == 2 | signal #Trap\_Uqua\_2 · 292053, 2 |
| event\_death\_complete · 37 | NPC:CastToNPC().Grid == 3 | signal #Trap\_Uqua\_3 · 292054, 2 |
| event\_death\_complete · 39 | NPC:CastToNPC().Grid == 4 | signal #Trap\_Uqua\_4 · 292060, 2 |
| event\_death\_complete · 41 | NPC:CastToNPC().Grid == 6 | signal #Trap\_Uqua\_5 · 292059, 2 |
| event\_death\_complete · 43 | NPC:CastToNPC().Grid == 7 | signal #Trap\_Uqua\_6 · 292058, 2 |
| event\_death\_complete · 45 | NPC:CastToNPC().Grid == 8 | signal #Trap\_Uqua\_7 · 292057, 2 |
| event\_death\_complete · 47 | NPC:CastToNPC().Grid == 9 | signal #Trap\_Uqua\_8 · 292061, 2 |
| event\_signal · 53 | NPC.Grid == 1 and e.signal == 1 | depop |
| event\_signal · 55 | NPC.Grid == 2 and e.signal == 2 | depop |
| event\_signal · 57 | NPC.Grid == 3 and e.signal == 3 | depop |
| event\_signal · 59 | NPC.Grid == 4 and e.signal == 4 | depop |
| event\_signal · 61 | NPC.Grid == 6 and e.signal == 5 | depop |
| event\_signal · 63 | NPC.Grid == 7 and e.signal == 6 | depop |
| event\_signal · 65 | NPC.Grid == 8 and e.signal == 7 | depop |
| event\_signal · 67 | NPC.Grid == 9 and e.signal == 8 | depop |
| event\_slay · 73 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07605

**a trusik summoner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_trusik_summoner.lua)

NPC candidates 292031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07611

**a trusik summoner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/292002.lua)

NPC candidates 292002

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 4 | NPC.Grid == 1 and e.wp == 7 | signal #Trap\_Uqua\_1 · 292042, 1 |
| event\_waypoint\_arrive · 7 | NPC.Grid == 2 and e.wp == 12 | signal #Trap\_Uqua\_2 · 292053, 1 |
| event\_waypoint\_arrive · 10 | NPC.Grid == 3 and e.wp == 14 | signal #Trap\_Uqua\_3 · 292054, 1 |
| event\_waypoint\_arrive · 13 | NPC.Grid == 4 and e.wp == 22 | signal #Trap\_Uqua\_4 · 292060, 1 |
| event\_waypoint\_arrive · 16 | NPC.Grid == 6 and e.wp == 22 | signal #Trap\_Uqua\_5 · 292059, 1 |
| event\_waypoint\_arrive · 19 | NPC.Grid == 7 and e.wp == 22 | signal #Trap\_Uqua\_6 · 292058, 1 |
| event\_waypoint\_arrive · 22 | NPC.Grid == 8 and e.wp == 22 | signal #Trap\_Uqua\_7 · 292057, 1 |
| event\_waypoint\_arrive · 25 | NPC.Grid == 9 and e.wp == 9 | signal #Trap\_Uqua\_8 · 292061, 1 |
| event\_death\_complete · 33 | NPC:CastToNPC().Grid == 1 | signal #Trap\_Uqua\_1 · 292042, 2 |
| event\_death\_complete · 35 | NPC:CastToNPC().Grid == 2 | signal #Trap\_Uqua\_2 · 292053, 2 |
| event\_death\_complete · 37 | NPC:CastToNPC().Grid == 3 | signal #Trap\_Uqua\_3 · 292054, 2 |
| event\_death\_complete · 39 | NPC:CastToNPC().Grid == 4 | signal #Trap\_Uqua\_4 · 292060, 2 |
| event\_death\_complete · 41 | NPC:CastToNPC().Grid == 6 | signal #Trap\_Uqua\_5 · 292059, 2 |
| event\_death\_complete · 43 | NPC:CastToNPC().Grid == 7 | signal #Trap\_Uqua\_6 · 292058, 2 |
| event\_death\_complete · 45 | NPC:CastToNPC().Grid == 8 | signal #Trap\_Uqua\_7 · 292057, 2 |
| event\_death\_complete · 47 | NPC:CastToNPC().Grid == 9 | signal #Trap\_Uqua\_8 · 292061, 2 |
| event\_signal · 53 | NPC.Grid == 1 and e.signal == 1 | depop |
| event\_signal · 55 | NPC.Grid == 2 and e.signal == 2 | depop |
| event\_signal · 57 | NPC.Grid == 3 and e.signal == 3 | depop |
| event\_signal · 59 | NPC.Grid == 4 and e.signal == 4 | depop |
| event\_signal · 61 | NPC.Grid == 6 and e.signal == 5 | depop |
| event\_signal · 63 | NPC.Grid == 7 and e.signal == 6 | depop |
| event\_signal · 65 | NPC.Grid == 8 and e.signal == 7 | depop |
| event\_signal · 67 | NPC.Grid == 9 and e.signal == 8 | depop |
| event\_slay · 73 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07606

**a vengeful spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_vengeful_spirit.lua)

NPC candidates 292047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", math.random(30,60) \* 1000 |
| event\_timer · - | — | depop |
| event\_slay · 10 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07607

**a vindictive spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523a_vindictive_spirit.lua)

NPC candidates 292048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", math.random(30,60) \* 1000 |
| event\_timer · - | — | depop |
| event\_slay · 10 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07634

**an anchorite of destruction** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/an_anchorite_of_destruction.lua)

NPC candidates 292072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Vrex\_Barxt\_Qurat · 292069, 1 |
| event\_death\_complete · - | — | [L3 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/an_anchorite_of_destruction.lua#L3) Barxt, destructive, dissipates, causing, damage, energy |
| event\_combat · 7 | e.joined | set\_timer "OOBcheck", 3 \* 1000 |
| event\_combat · 9 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 28 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 28>30 | e.timer=="OOBcheck" → NPC.Y \< -184 | CastSpell 3791, NPC.ID |
| event\_timer · 28>34 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 3 \* 1000 |

## I07608

**an avenging spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523an_avenging_spirit.lua)

NPC candidates 292049

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", math.random(30,60) \* 1000 |
| event\_timer · - | — | depop |
| event\_slay · 10 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07609

**an infuriated spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523an_infuriated_spirit.lua)

NPC candidates 292050

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", math.random(30,60) \* 1000 |
| event\_timer · - | — | depop |
| event\_slay · 10 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07635

**an infuriated spirit** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/an_infuriated_spirit.lua)

NPC candidates 292085

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07569

**Aura of Destruction** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Aura_of_Destruction.lua)

NPC candidates 292028

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "aoe", 60 \* 1000 |
| event\_spawn · - | — | set\_timer "checkstuff", 60 \* 1000 |
| event\_timer · 9>12 | e.timer == "aoe" → get\_client.valid | CastSpell 5120, get\_client.ID |
| event\_timer · 15>16 | e.timer == "checkstuff" → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(292067) | [L18 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Aura_of_Destruction.lua#L18) Trushar, creatures, guardian, destroy, course, energy · request, hunt • signal #Guardian\_of\_Destruction · 292067, 1 |
| event\_timer · 15>19 | e.timer == "checkstuff" → otherwise | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Aura_of_Destruction.lua#L21) Regardless, completed, destroyed, remaining, guardian, transfer • signal #Vrex\_Barxt\_Qurat · 292069, 2 |

## I07570

**Devastating Construct** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Devastating_Construct.lua)

NPC candidates 292065

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal lockout\_uqua · 292079, 2 |
| event\_slay · 8 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07571

**Gas Chamber 1** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua)

NPC candidates 292051

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_timer · 22 | e.timer == "gaschamber" | [L25 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L25) somewhere, rumbling, behind, walls, deep |
| event\_timer · 22>27>28 | e.timer == "gaschamber" → rand\_emote == 1 → emote\_pc\_1.valid | [L29 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L29) Within, counter-clockwise, mechanical, recession, educated, fraction • [L30 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L30) Cracked, Key, unlock, door, next, room |
| event\_timer · 22>27>32 | e.timer == "gaschamber" → rand\_emote == 1 → emote\_pc\_2.valid | [L33 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L33) Amidst, repetitive, grinding, rotating, suddenly, ambient • [L34 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L34) Cracked, Key, Dusty, unlocks, either, door, next, room |
| event\_timer · 22>27 | e.timer == "gaschamber" → rand\_emote == 1 | set\_global instance\_id.."\_gaschmb1", "67707", 3, "M5" |
| event\_timer · 22>37>38 | e.timer == "gaschamber" → rand\_emote == 2 → emote\_pc\_1.valid | [L39 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L39) Within, counter-clockwise, mechanical, recession, educated, fraction • [L40 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L40) Dusty, Key, unlock, door, next, room |
| event\_timer · 22>37>42 | e.timer == "gaschamber" → rand\_emote == 2 → emote\_pc\_2.valid | [L43 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L43) Amidst, repetitive, grinding, rotating, suddenly, ambient • [L44 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L44) Polished, Key, Dusty, unlocks, either, door, next, room |
| event\_timer · 22>37 | e.timer == "gaschamber" → rand\_emote == 2 | set\_global instance\_id.."\_gaschmb1", "67708", 3, "M5" |
| event\_timer · 22>47>48 | e.timer == "gaschamber" → rand\_emote == 3 → emote\_pc\_1.valid | [L49 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L49) Within, counter-clockwise, mechanical, recession, educated, fraction • [L50 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L50) Polished, Key, unlock, door, next, room |
| event\_timer · 22>47>52 | e.timer == "gaschamber" → rand\_emote == 3 → emote\_pc\_2.valid | [L53 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L53) Amidst, repetitive, grinding, rotating, suddenly, ambient • [L54 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L54) Cracked, Key, Jagged, unlocks, either, door, next, room |
| event\_timer · 22>47 | e.timer == "gaschamber" → rand\_emote == 3 | set\_global instance\_id.."\_gaschmb1", "67709", 3, "M5" |
| event\_timer · 22>57>58 | e.timer == "gaschamber" → rand\_emote == 4 → emote\_pc\_1.valid | [L59 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L59) Within, counter-clockwise, mechanical, recession, educated, fraction • [L60 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L60) Jagged, Key, unlock, door, next, room |
| event\_timer · 22>57>62 | e.timer == "gaschamber" → rand\_emote == 4 → emote\_pc\_2.valid | [L63 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L63) Amidst, repetitive, grinding, rotating, suddenly, ambient • [L64 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L64) Cracked, Key, Polished, unlocks, either, door, next, room |
| event\_timer · 22>57 | e.timer == "gaschamber" → rand\_emote == 4 | set\_global instance\_id.."\_gaschmb1", "67710", 3, "M5" |
| event\_timer · 22>68 | e.timer == "gaschamber" → count == 99 | signal #Gas\_Chamber\_1 · 292051, 1 • signal #Gas\_Chamber\_1 · 292051, 1 • signal #Gas\_Chamber\_1 · 292051, 1 • signal #Gas\_Chamber\_1 · 292051, 1 • signal #Gas\_Chamber\_1 · 292051, 1 • set\_timer "restart", 1 \* 60 \* 1000 • stop\_timer "gaschamber" |
| event\_timer · 79 | e.timer == "restart" | [L80 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_1.lua#L80) intricate, indicate, clicks, series, reset • stop\_timer "restart" |
| event\_enter · 88 | completed | signal #Gas\_Chamber\_Cheater · 292080, 1 |
| event\_enter · 92 | not started | set\_timer "gaschamber", 20 \* 1000 |
| event\_signal · 98 | e.signal == 1 | spawn2 a\_jet\_flame · 292084, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "restart", 1 \* 60 \* 1000 • stop\_timer "gaschamber" |
| event\_signal · 102 | e.signal == 2 | stop\_timer "gaschamber" • spawn2 a\_trusik\_ritualist · 292010, 0, 0, -288, -940, -24, 130 • spawn2 a\_trusik\_stalker · 292007, 0, 0, -264, -940, -24, 386 |

## I07572

**Gas Chamber 2** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua)

NPC candidates 292052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_timer · 22 | e.timer == "gaschamber" | [L25 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L25) somewhere, rumbling, behind, walls, deep |
| event\_timer · 22>27>28 | e.timer == "gaschamber" → rand\_emote == 1 → emote\_pc\_1.valid | [L29 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L29) Within, counter-clockwise, mechanical, recession, educated, fraction • [L30 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L30) Cracked, Key, unlock, door, next, room |
| event\_timer · 22>27>32 | e.timer == "gaschamber" → rand\_emote == 1 → emote\_pc\_2.valid | [L33 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L33) Amidst, repetitive, grinding, rotating, suddenly, ambient • [L34 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L34) Cracked, Key, Dusty, unlocks, either, door, next, room |
| event\_timer · 22>27 | e.timer == "gaschamber" → rand\_emote == 1 | set\_global instance\_id.."\_gaschmb2", "67707", 3, "M5" |
| event\_timer · 22>37>38 | e.timer == "gaschamber" → rand\_emote == 2 → emote\_pc\_1.valid | [L39 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L39) Within, counter-clockwise, mechanical, recession, educated, fraction • [L40 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L40) Dusty, Key, unlock, door, next, room |
| event\_timer · 22>37>42 | e.timer == "gaschamber" → rand\_emote == 2 → emote\_pc\_2.valid | [L43 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L43) Amidst, repetitive, grinding, rotating, suddenly, ambient • [L44 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L44) Polished, Key, Dusty, unlocks, either, door, next, room |
| event\_timer · 22>37 | e.timer == "gaschamber" → rand\_emote == 2 | set\_global instance\_id.."\_gaschmb2", "67708", 3, "M5" |
| event\_timer · 22>47>48 | e.timer == "gaschamber" → rand\_emote == 3 → emote\_pc\_1.valid | [L49 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L49) Within, counter-clockwise, mechanical, recession, educated, fraction • [L50 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L50) Polished, Key, unlock, door, next, room |
| event\_timer · 22>47>52 | e.timer == "gaschamber" → rand\_emote == 3 → emote\_pc\_2.valid | [L53 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L53) Amidst, repetitive, grinding, rotating, suddenly, ambient • [L54 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L54) Cracked, Key, Jagged, unlocks, either, door, next, room |
| event\_timer · 22>47 | e.timer == "gaschamber" → rand\_emote == 3 | set\_global instance\_id.."\_gaschmb2", "67709", 3, "M5" |
| event\_timer · 22>57>58 | e.timer == "gaschamber" → rand\_emote == 4 → emote\_pc\_1.valid | [L59 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L59) Within, counter-clockwise, mechanical, recession, educated, fraction • [L60 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L60) Jagged, Key, unlock, door, next, room |
| event\_timer · 22>57>62 | e.timer == "gaschamber" → rand\_emote == 4 → emote\_pc\_2.valid | [L63 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L63) Amidst, repetitive, grinding, rotating, suddenly, ambient • [L64 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L64) Cracked, Key, Polished, unlocks, either, door, next, room |
| event\_timer · 22>57 | e.timer == "gaschamber" → rand\_emote == 4 | set\_global instance\_id.."\_gaschmb2", "67710", 3, "M5" |
| event\_timer · 22>68 | e.timer == "gaschamber" → count == 99 | signal #Gas\_Chamber\_2 · 292052, 1 • signal #Gas\_Chamber\_2 · 292052, 1 • signal #Gas\_Chamber\_2 · 292052, 1 • signal #Gas\_Chamber\_2 · 292052, 1 • signal #Gas\_Chamber\_2 · 292052, 1 • set\_timer "restart", 1 \* 60 \* 1000 • stop\_timer "gaschamber" |
| event\_timer · 79 | e.timer == "restart" | [L80 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_2.lua#L80) intricate, indicate, clicks, series, reset • stop\_timer "restart" |
| event\_enter · 88 | completed | signal #Gas\_Chamber\_Cheater\_2 · 292081, 1 |
| event\_enter · 92 | not started | set\_timer "gaschamber", 20 \* 1000 |
| event\_signal · 98 | e.signal == 1 | spawn2 a\_jet\_flame · 292084, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_timer "restart", 1 \* 60 \* 1000 • stop\_timer "gaschamber" |
| event\_signal · 102 | e.signal == 2 | stop\_timer "gaschamber" |

## I07573

**Gas Chamber Cheater** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_Cheater.lua)

NPC candidates 292080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 7 | is\_complete | depop |
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_signal · 19 | e.signal == 1 | depop |
| event\_slay · 25 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07574

**Gas Chamber Cheater 2** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Gas_Chamber_Cheater_2.lua)

NPC candidates 292081

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 7 | is\_complete | depop |
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_signal · 19 | e.signal == 1 | depop |
| event\_slay · 25 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07575

**Guardian of Destruction** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Guardian_of_Destruction.lua)

NPC candidates 292067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "anim", 3 \* 1000 |
| event\_spawn · - | — | set\_timer "tether", 3 \* 1000 |
| event\_spawn · - | — | set\_next\_hp\_event 70 |
| event\_combat · 18 | e.joined | unique\_spawn #Aura\_of\_Destruction · 292028, 0, 0, -867, 178, 60, 266 |
| event\_timer · 24>25 | e.timer == "tether" → NPC.Y \< -184 | CastSpell 3230, NPC.ID |
| event\_timer · 30 | e.timer == "anim" | SetAppearance 3 • stop\_timer "anim" |
| event\_hp · 37 | e.hp\_event == 70 | [L40 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Guardian_of_Destruction.lua#L40) Realizing, Barxt, Trushar's, destruction, construct, indicates, entrance, fighting · conflict • depop 292068 • spawn2 #Vrex\_Barxt\_Qurat · 292069, 0, 0, -869, -16, 65, 250 |
| event\_signal · 45>47>50>52 | e.signal == 1 → npc\_list ~= nil → npc.NPCTypeID == 292074 or npc.NPCTypeID == 292075 → NPC.HPRatio \<= 99 | SetHP NPC.HP + 7500 |
| event\_signal · 58 | e.signal == 2 | SetAppearance 3 |

## I07619

**Guardian of Destruction** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/Guardian_of_Destruction.lua)

NPC candidates 292070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "anim", 1 \* 1000 |
| event\_timer · 6 | e.timer == "anim" | SetAppearance 3 • stop\_timer "anim" |

## I07636

**lockout uqua** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/lockout_uqua.lua)

NPC candidates 292079

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 80, x + 80, y - 80, y + 80 |
| event\_enter · 10 | text\_trigger == 0 | [L11 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/lockout_uqua.lua#L11) Trushar, involuntarily, concentrate, affecting, constrict, maddening |

## I07637

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 13 | qglobals\[instance\_id.. '\_destoff'\] == nil | auracast auracast e • set\_timer "aura", 90 \* 1000 |
| auracast · 29 | rangeditem or secondaryitem or hasbuff | [L30 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L30) Tendrils, trinket, shadow, toward, carry, creep |
| event\_timer · 40 | qglobals\[instance\_id.. '\_destoff'\] == nil | auracast auracast e |
| event\_timer · 42 | otherwise | stop\_timer "aura" |
| event\_click\_door · 54>73>74>75 | door == 9 → count \>= player\_minimum or is\_gm → keycheck == 67707 and NPC:HasItem(67707) → NPC:HasItem(67708) or NPC:HasItem(67709) or NPC:HasItem(67710) | [L76 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L76) dramatically, possession, recession, slightly, audible · directions • signal #Gas\_Chamber\_1 · 292051, 1 |
| event\_click\_door · 54>73>74>78 | door == 9 → count \>= player\_minimum or is\_gm → keycheck == 67707 and NPC:HasItem(67707) → otherwise | [L84 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L84) Oddly, companions, possession, stragglers, recession, threshold · standing • set\_global instance\_id.."\_gaschmb1complete", "1", 3, "H6" • signal #Gas\_Chamber\_1 · 292051, 2 • signal #Gas\_Chamber\_Cheater · 292080, 1 |
| event\_click\_door · 54>73>86>87 | door == 9 → count \>= player\_minimum or is\_gm → keycheck == 67708 and NPC:HasItem(67708) → NPC:HasItem(67707) or NPC:HasItem(67709) or NPC:HasItem(67710) | [L88 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L88) dramatically, possession, recession, slightly, audible · directions • signal #Gas\_Chamber\_1 · 292051, 1 |
| event\_click\_door · 54>73>86>90 | door == 9 → count \>= player\_minimum or is\_gm → keycheck == 67708 and NPC:HasItem(67708) → otherwise | [L96 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L96) Oddly, companions, possession, stragglers, recession, threshold · standing • set\_global instance\_id.."\_gaschmb1complete", "1", 3, "H6" • signal #Gas\_Chamber\_1 · 292051, 2 • signal #Gas\_Chamber\_Cheater · 292080, 1 |
| event\_click\_door · 54>73>98>99 | door == 9 → count \>= player\_minimum or is\_gm → keycheck == 67709 and NPC:HasItem(67709) → NPC:HasItem(67708) or NPC:HasItem(67707) or NPC:HasItem(67710) | [L100 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L100) dramatically, possession, recession, slightly, audible · directions • signal #Gas\_Chamber\_1 · 292051, 1 |
| event\_click\_door · 54>73>98>102 | door == 9 → count \>= player\_minimum or is\_gm → keycheck == 67709 and NPC:HasItem(67709) → otherwise | [L108 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L108) Oddly, companions, possession, stragglers, recession, threshold · standing • set\_global instance\_id.."\_gaschmb1complete", "1", 3, "H6" • signal #Gas\_Chamber\_1 · 292051, 2 • signal #Gas\_Chamber\_Cheater · 292080, 1 |
| event\_click\_door · 54>73>110>111 | door == 9 → count \>= player\_minimum or is\_gm → keycheck == 67710 and NPC:HasItem(67710) → NPC:HasItem(67708) or NPC:HasItem(67709) or NPC:HasItem(67707) | [L112 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L112) dramatically, possession, recession, slightly, audible · directions • signal #Gas\_Chamber\_1 · 292051, 1 |
| event\_click\_door · 54>73>110>114 | door == 9 → count \>= player\_minimum or is\_gm → keycheck == 67710 and NPC:HasItem(67710) → otherwise | [L120 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L120) Oddly, companions, possession, stragglers, recession, threshold · standing • set\_global instance\_id.."\_gaschmb1complete", "1", 3, "H6" • signal #Gas\_Chamber\_1 · 292051, 2 • signal #Gas\_Chamber\_Cheater · 292080, 1 |
| event\_click\_door · 54>73>122 | door == 9 → count \>= player\_minimum or is\_gm → otherwise | signal #Gas\_Chamber\_1 · 292051, 1 |
| event\_click\_door · 54>125 | door == 9 → otherwise | [L126 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L126) Without, impossible, assist, people, budge, heave |
| event\_click\_door · 128>147>148>149 | door == 12 → count \>= player\_minimum or is\_gm → keycheck == 67707 and NPC:HasItem(67707) → NPC:HasItem(67708) or NPC:HasItem(67709) or NPC:HasItem(67710) | [L151 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L151) dramatically, possession, recession, slightly, audible · directions • signal #Gas\_Chamber\_2 · 292052, 1 |
| event\_click\_door · 128>147>148>152 | door == 12 → count \>= player\_minimum or is\_gm → keycheck == 67707 and NPC:HasItem(67707) → otherwise | [L158 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L158) Oddly, companions, possession, stragglers, recession, threshold · standing • set\_global instance\_id.."\_gaschmb2complete", "1", 3, "H6" • signal #Gas\_Chamber\_2 · 292052, 2 • signal #Gas\_Chamber\_Cheater\_2 · 292081, 1 |
| event\_click\_door · 128>147>160>161 | door == 12 → count \>= player\_minimum or is\_gm → keycheck == 67708 and NPC:HasItem(67708) → NPC:HasItem(67707) or NPC:HasItem(67709) or NPC:HasItem(67710) | [L163 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L163) dramatically, possession, recession, slightly, audible · directions • signal #Gas\_Chamber\_2 · 292052, 1 |
| event\_click\_door · 128>147>160>164 | door == 12 → count \>= player\_minimum or is\_gm → keycheck == 67708 and NPC:HasItem(67708) → otherwise | [L170 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L170) Oddly, companions, possession, stragglers, recession, threshold · standing • set\_global instance\_id.."\_gaschmb2complete", "1", 3, "H6" • signal #Gas\_Chamber\_2 · 292052, 2 • signal #Gas\_Chamber\_Cheater\_2 · 292081, 1 |
| event\_click\_door · 128>147>172>173 | door == 12 → count \>= player\_minimum or is\_gm → keycheck == 67709 and NPC:HasItem(67709) → NPC:HasItem(67708) or NPC:HasItem(67707) or NPC:HasItem(67710) | [L175 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L175) dramatically, possession, recession, slightly, audible · directions • signal #Gas\_Chamber\_2 · 292052, 1 |
| event\_click\_door · 128>147>172>176 | door == 12 → count \>= player\_minimum or is\_gm → keycheck == 67709 and NPC:HasItem(67709) → otherwise | [L182 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L182) Oddly, companions, possession, stragglers, recession, threshold · standing • set\_global instance\_id.."\_gaschmb2complete", "1", 3, "H6" • signal #Gas\_Chamber\_2 · 292052, 2 • signal #Gas\_Chamber\_Cheater\_2 · 292081, 1 |
| event\_click\_door · 128>147>184>185 | door == 12 → count \>= player\_minimum or is\_gm → keycheck == 67710 and NPC:HasItem(67710) → NPC:HasItem(67708) or NPC:HasItem(67709) or NPC:HasItem(67707) | [L187 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L187) dramatically, possession, recession, slightly, audible · directions • signal #Gas\_Chamber\_2 · 292052, 1 |
| event\_click\_door · 128>147>184>188 | door == 12 → count \>= player\_minimum or is\_gm → keycheck == 67710 and NPC:HasItem(67710) → otherwise | [L194 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L194) Oddly, companions, possession, stragglers, recession, threshold · standing • set\_global instance\_id.."\_gaschmb2complete", "1", 3, "H6" • signal #Gas\_Chamber\_2 · 292052, 2 • signal #Gas\_Chamber\_Cheater\_2 · 292081, 1 |
| event\_click\_door · 128>147>196 | door == 12 → count \>= player\_minimum or is\_gm → otherwise | signal #Gas\_Chamber\_2 · 292052, 1 |
| event\_click\_door · 128>199 | door == 12 → otherwise | [L200 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L200) Without, impossible, assist, people, budge, heave |
| event\_click\_door · 202>203>204 | door == 4 → qglobals\[instance\_id.. '\_spectre\_door'\] ~= nil → dz.valid and not dz:IsLocked() | [L206 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/player.lua#L206) additional, expedition, nearing, people, close · request |

## I07576

**Preshna the Lost** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Preshna_the_Lost.lua)

NPC candidates 292066

**Inputs** · hail / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Preshna_the_Lost.lua#L3) \[ready\] · Tiv, Barxt, Qurat, Altar, Destruction, Guardian, However, destructive, disrupting, completed, destroyed, different · hunt, conflict |
| event\_say · 4 | e.message:findi("ready") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Preshna_the_Lost.lua#L5) removed, luck, seal • [L7 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Preshna_the_Lost.lua#L7) Within, Trushar, Defilers, Rise, Guardian, Destruction, interference, destructive, annoyance, disrupted, geomantic · hunt • [L8 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Preshna_the_Lost.lua#L8) Trushar, creatures, guardian, destroy, course, energy · request, hunt |

## I07577

**Specter of Barxt** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Specter_of_Barxt.lua)

NPC candidates 292076

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | e.message:findi("hail") → has\_failed | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Specter_of_Barxt.lua#L8) Guardian, Destruction, surrounded, destroyed, existence, interfere, eternity · conflict, question |
| event\_say · 6>9>10 | e.message:findi("hail") → otherwise → not player:HasItem(60252) | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Specter_of_Barxt.lua#L11) High, Temple, Qvic, Txevu, Muramites, Taelosia, challenges, destroying, construct, fragments, defacing · directions, gratitude • SummonItem ? #60252 |

## I07578

**Specter of Fury** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Specter_of_Fury.lua)

NPC candidates 292025

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | ? #67706 | [L4 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Specter_of_Fury.lua#L4) Specter, Fury, accepts, slight, gives • signal a\_spirit\_guardian · 292008, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07579

**Specter of Rage** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Specter_of_Rage.lua)

NPC candidates 292026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | ? #67705 | [L4 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Specter_of_Rage.lua#L4) Specter, Rage, accepts, slight, gives • signal a\_spirit\_guardian · 292008, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07620

**Spectral Trushar Worshipper** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/Spectral_Trushar_Worshipper.lua)

NPC candidates 292003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · 2 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07580

**Tqiv Araxt the Enraged** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Tqiv_Araxt_the_Enraged.lua)

NPC candidates 292022

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box -480, -810, -600, -470 |
| event\_spawn · - | — | set\_timer "tether", 3 \* 1000 |
| event\_timer · 22 | e.timer == "fail" | spawn2 a\_construct\_of\_rage · 292015, 0, 0, -567, -875, 9, 134 • spawn2 a\_construct\_of\_rage · 292015, 0, 0, -572, -911, 9, 128 • spawn2 a\_construct\_of\_rage · 292015, 0, 0, -514, -911, 9, 390 • spawn2 a\_construct\_of\_rage · 292015, 0, 0, -514, -875, 9, 384 • stop\_timer "fail" |
| event\_timer · 30 | e.timer == "absorb\_twin" | [L32 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Tqiv_Araxt_the_Enraged.lua#L32) Sensing, Qukret, Furious's, Araxt, Enraged, inadvertently, bristles, stronger, become, forces · conflict • SetHP NPC.MaxHP • stop\_timer "absorb\_twin" |
| event\_signal · 61>62 | e.signal == 1 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(292015) | set\_timer "fail", 30 \* 60 \* 1000 |
| event\_signal · 70 | e.signal == 3 | set\_timer "absorb\_twin", 30 \* 1000 |
| event\_death\_complete · - | — | signal #Tqiv\_Qukret\_the\_Furious · 292021, 3 |
| event\_death\_complete · - | — | signal lockout\_uqua · 292079, 1 |
| event\_slay · 82 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07621

**Tqiv Araxt the Enraged** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/Tqiv_Araxt_the_Enraged.lua)

NPC candidates 292022

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check\_named", 5 \* 1000 |
| event\_timer · 7 | is\_name\_spawned | spawn2 #Tqiv\_Araxt\_the\_Enraged · 292022, 0, 0, -537, -620, -5, 4 • depop\_with\_timer |

## I07581

**Tqiv Qukret the Furious** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Tqiv_Qukret_the_Furious.lua)

NPC candidates 292021

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box -480, -810, -1290, -1160 |
| event\_spawn · - | — | set\_timer "tether", 3 \* 1000 |
| event\_timer · 21 | e.timer == "fail" | spawn2 a\_construct\_of\_fury · 292018, 0, 0, -1252, -911, 8, 134 • spawn2 a\_construct\_of\_fury · 292018, 0, 0, -1250, -878, 8, 128 • spawn2 a\_construct\_of\_fury · 292018, 0, 0, -1193, -911, 8, 378 • spawn2 a\_construct\_of\_fury · 292018, 0, 0, -1190, -878, 8, 386 • stop\_timer "fail" |
| event\_timer · 29 | e.timer == "absorb\_twin" | [L31 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Tqiv_Qukret_the_Furious.lua#L31) Sensing, Araxt, Enraged's, Qukret, Furious, inadvertently, bristles, stronger, become, forces · conflict • SetHP NPC.MaxHP • stop\_timer "absorb\_twin" |
| event\_signal · 60>61 | e.signal == 1 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(292018) | set\_timer "fail", 30 \* 60 \* 1000 |
| event\_signal · 69 | e.signal == 3 | set\_timer "absorb\_twin", 30 \* 1000 |
| event\_death\_complete · - | — | signal #Tqiv\_Araxt\_the\_Enraged · 292022, 3 |
| event\_death\_complete · - | — | signal lockout\_uqua · 292079, 1 |
| event\_slay · 81 | player:IsClient() or player:IsPet() | spawn2 eq.ChooseRandom(292043,292044,292045,292046,292047,292048,292049,292050), 0, 0, x, y, z, h |

## I07622

**Tqiv Qukret the Furious** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/Tqiv_Qukret_the_Furious.lua)

NPC candidates 292021

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check\_named", 5 \* 1000 |
| event\_timer · 7 | is\_name\_spawned | spawn2 #Tqiv\_Qukret\_the\_Furious · 292021, 0, 0, -1227, -628, -5, 0 • depop\_with\_timer |

## I07582

**Trap Uqua 1** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_1.lua)

NPC candidates 292042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_enter · 16 | trap\_triggered == 0 | [L22 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_1.lua#L22) Trespassers, echoing, further, temple, among, dusty • [L23 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_1.lua#L23) Trusik, assistance, forgotten, activity, complete, frenzied • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 1, 0, -348, -308, -23, 0 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 1, 0, -348, -308, -23, 0 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 1, 0, -348, -308, -23, 0 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 1, 0, -348, -308, -23, 0 |
| event\_signal · 28>29 | e.signal == 1 → reset\_trap == 0 | set\_timer "reset", 10 \* 1000 |
| event\_signal · 33>35 | e.signal == 2 → num\_dead == 4 | depop\_with\_timer |
| event\_timer · 42 | e.timer == "reset" | stop\_timer "reset" • signal #a\_trusik\_anchorite · 292029, 1 • signal #a\_trusik\_ascetic · 292030, 1 • signal #a\_trusik\_ritualist · 292005, 1 • signal #a\_trusik\_ascetic · 292001, 1 • signal #a\_trusik\_stalker · 292006, 1 • signal #a\_trusik\_summoner · 292002, 1 |

## I07583

**Trap Uqua 2** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_2.lua)

NPC candidates 292053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_enter · 16 | trap\_triggered == 0 | [L23 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_2.lua#L23) Crush, trespassing, infidels, severed, return, shouts · request • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 2, 0, -494, -1123, -51, 127 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 2, 0, -494, -1123, -51, 127 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 2, 0, -494, -1123, -51, 127 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 2, 0, -494, -1123, -51, 127 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 2, 0, -494, -1123, -51, 127 |
| event\_signal · 28>29 | e.signal == 1 → reset\_trap == 0 | set\_timer "reset", 10 \* 1000 |
| event\_signal · 33>35 | e.signal == 2 → num\_dead == 5 | depop\_with\_timer |
| event\_timer · 42 | e.timer == "reset" | stop\_timer "reset" • signal #a\_trusik\_anchorite · 292029, 2 • signal #a\_trusik\_ascetic · 292030, 2 • signal #a\_trusik\_ritualist · 292005, 2 • signal #a\_trusik\_ascetic · 292001, 2 • signal #a\_trusik\_stalker · 292006, 2 • signal #a\_trusik\_summoner · 292002, 2 |

## I07584

**Trap Uqua 3** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_3.lua)

NPC candidates 292054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_enter · 16 | trap\_triggered == 0 | [L23 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_3.lua#L23) Crush, trespassing, infidels, severed, return, shouts · request • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 3, 0, -495, -1280, -24, 2 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 3, 0, -494, -1220, -52, 2 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 3, 0, -506, -1220, -52, 2 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 3, 0, -484, -1221, -52, 2 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 3, 0, -497, -1195, -52, 2 |
| event\_signal · 28>29 | e.signal == 1 → reset\_trap == 0 | set\_timer "reset", 10 \* 1000 |
| event\_signal · 33>35 | e.signal == 2 → num\_dead == 5 | depop\_with\_timer |
| event\_timer · 42 | e.timer == "reset" | stop\_timer "reset" • signal #a\_trusik\_anchorite · 292029, 3 • signal #a\_trusik\_ascetic · 292030, 3 • signal #a\_trusik\_ritualist · 292005, 3 • signal #a\_trusik\_ascetic · 292001, 3 • signal #a\_trusik\_stalker · 292006, 3 • signal #a\_trusik\_summoner · 292002, 3 |

## I07585

**Trap Uqua 4** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_4.lua)

NPC candidates 292060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_enter · 16 | trap\_triggered == 0 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_4.lua#L21) Temple, Rage, Attack, distance, possible, located, shouts, trusik · conflict • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 4, 0, -691, -1209, 3, 258 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 4, 0, -691, -1209, 3, 258 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 4, 0, -691, -1209, 3, 258 |
| event\_signal · 26>27 | e.signal == 1 → reset\_trap == 0 | set\_timer "reset", 10 \* 1000 |
| event\_signal · 31>33 | e.signal == 2 → num\_dead == 3 | depop\_with\_timer |
| event\_timer · 40 | e.timer == "reset" | stop\_timer "reset" • signal #a\_trusik\_anchorite · 292029, 4 • signal #a\_trusik\_ascetic · 292030, 4 • signal #a\_trusik\_ritualist · 292005, 4 • signal #a\_trusik\_ascetic · 292001, 4 • signal #a\_trusik\_stalker · 292006, 4 • signal #a\_trusik\_summoner · 292002, 4 |

## I07586

**Trap Uqua 5** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_5.lua)

NPC candidates 292059

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_enter · 16 | trap\_triggered == 0 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_5.lua#L21) They've, Chamber, Rage, Ambush, low-pitched, trespassers, threshold, reached, rumbles • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 6, 0, -694, -1006, 32, 256 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 6, 0, -694, -1006, 32, 256 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 6, 0, -694, -1006, 32, 256 |
| event\_signal · 26>27 | e.signal == 1 → reset\_trap == 0 | set\_timer "reset", 10 \* 1000 |
| event\_signal · 31>33 | e.signal == 2 → num\_dead == 3 | depop\_with\_timer |
| event\_timer · 40 | e.timer == "reset" | stop\_timer "reset" • signal #a\_trusik\_anchorite · 292029, 5 • signal #a\_trusik\_ascetic · 292030, 5 • signal #a\_trusik\_ritualist · 292005, 5 • signal #a\_trusik\_ascetic · 292001, 5 • signal #a\_trusik\_stalker · 292006, 5 • signal #a\_trusik\_summoner · 292002, 5 |

## I07587

**Trap Uqua 6** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_6.lua)

NPC candidates 292058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_enter · 16 | trap\_triggered == 0 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_6.lua#L21) They've, Temple, Fury, Attack, crossing, regret, shouts, trusik, angry · conflict • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 7, 0, -1073, -1190, 5, 254 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 7, 0, -1073, -1190, 5, 254 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 7, 0, -1073, -1190, 5, 254 |
| event\_signal · 26>27 | e.signal == 1 → reset\_trap == 0 | set\_timer "reset", 10 \* 1000 |
| event\_signal · 31>33 | e.signal == 2 → num\_dead == 3 | depop\_with\_timer |
| event\_timer · 40 | e.timer == "reset" | stop\_timer "reset" • signal #a\_trusik\_anchorite · 292029, 6 • signal #a\_trusik\_ascetic · 292030, 6 • signal #a\_trusik\_ritualist · 292005, 6 • signal #a\_trusik\_ascetic · 292001, 6 • signal #a\_trusik\_stalker · 292006, 6 • signal #a\_trusik\_summoner · 292002, 6 |

## I07588

**Trap Uqua 7** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_7.lua)

NPC candidates 292057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_enter · 16 | trap\_triggered == 0 | [L21 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_7.lua#L21) Within, Send, strongest, continue, distance, fighters, advance · directions, question • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 8, 0, -1107, -1011, 32, 125 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 8, 0, -1107, -1011, 32, 125 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 8, 0, -1107, -1011, 32, 125 |
| event\_signal · 26>27 | e.signal == 1 → reset\_trap == 0 | set\_timer "reset", 10 \* 1000 |
| event\_signal · 31>33 | e.signal == 2 → num\_dead == 3 | depop\_with\_timer |
| event\_timer · 40 | e.timer == "reset" | stop\_timer "reset" • signal #a\_trusik\_anchorite · 292029, 7 • signal #a\_trusik\_ascetic · 292030, 7 • signal #a\_trusik\_ritualist · 292005, 7 • signal #a\_trusik\_ascetic · 292001, 7 • signal #a\_trusik\_stalker · 292006, 7 • signal #a\_trusik\_summoner · 292002, 7 |

## I07589

**Trap Uqua 8** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_8.lua)

NPC candidates 292061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 20, x + 20, y - 20, y + 20 |
| event\_enter · 16 | trap\_triggered == 0 | [L24 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Trap_Uqua_8.lua#L24) Someone, Assault, trespassing, ascension, distance, infidels, entered · request • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 9, 0, -870, -833, 32, 255 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 9, 0, -870, -833, 32, 255 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 9, 0, -870, -833, 32, 255 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 9, 0, -870, -833, 32, 255 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 9, 0, -870, -833, 32, 255 • spawn2 eq.ChooseRandom(292029,292005,292030,292001,292006,292002), 9, 0, -870, -833, 32, 255 |
| event\_signal · 29>30 | e.signal == 1 → reset\_trap == 0 | set\_timer "reset", 10 \* 1000 |
| event\_signal · 34>36 | e.signal == 2 → num\_dead == 6 | depop\_with\_timer |
| event\_timer · 43 | e.timer == "reset" | stop\_timer "reset" • signal #a\_trusik\_anchorite · 292029, 8 • signal #a\_trusik\_ascetic · 292030, 8 • signal #a\_trusik\_ritualist · 292005, 8 • signal #a\_trusik\_ascetic · 292001, 8 • signal #a\_trusik\_stalker · 292006, 8 • signal #a\_trusik\_summoner · 292002, 8 |

## I07590

**Vrex Barxt Qurat** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Vrex_Barxt_Qurat.lua)

NPC candidates 292069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "add\_phase\_1", 1 \* 60 \* 1000 |
| event\_spawn · - | — | set\_timer "tether", 3 \* 1000 |
| event\_spawn · - | — | set\_next\_hp\_event 40 |
| event\_spawn · - | — | spawn2 #a\_destructive\_channeler · 292074, 0, 0, -748, 16, 60, 382 |
| event\_spawn · - | — | spawn2 #a\_destructive\_channeler\_ · 292075, 0, 0, -985, 15, 60, 124 |
| event\_timer · 18>19 | e.timer == "tether" → NPC.Y \< -184 | CastSpell 3230, NPC.ID |
| event\_timer · 24 | e.timer == "add\_phase\_1" | stop\_timer "add\_phase\_1" • set\_timer "add\_phase\_2", 1 \* 60 \* 1000 • signal A\_summoner\_of\_destruction · 292086, 1 • AddToHateList NPC.HateRandom • spawn2 eq.ChooseRandom(292072,292083), 0, 0, -813, -74, 59, 472 • AddToHateList NPC.HateRandom • spawn2 eq.ChooseRandom(292072,292083), 0, 0, -902, -83, 59, 26 • AddToHateList NPC.HateRandom • spawn2 eq.ChooseRandom(292072,292083), 0, 0, -904, 109, 59, 226 • AddToHateList NPC.HateRandom • spawn2 eq.ChooseRandom(292072,292083), 0, 0, -827, 110, 59, 270 |
| event\_timer · 36 | e.timer == "add\_phase\_2" | stop\_timer "add\_phase\_2" • set\_timer "add\_phase\_3", 1 \* 60 \* 1000 • signal A\_summoner\_of\_destruction · 292087, 1 • AddToHateList NPC.HateRandom • spawn2 eq.ChooseRandom(292072,292083), 0, 0, -822, -77, 59, 474 • AddToHateList NPC.HateRandom • spawn2 eq.ChooseRandom(292072,292083), 0, 0, -911, -79, 59, 22 • AddToHateList NPC.HateRandom • spawn2 eq.ChooseRandom(292072,292083), 0, 0, -895, 112, 59, 228 • AddToHateList NPC.HateRandom • spawn2 eq.ChooseRandom(292072,292083), 0, 0, -817, 106, 59, 282 |
| event\_timer · 48 | e.timer == "add\_phase\_3" | [L72 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Vrex_Barxt_Qurat.lua#L72) Completing, destructive, collapse, appears, spirit, trusik • stop\_timer "add\_phase\_3" • signal A\_summoner\_of\_destruction · 292088, 1 • AddToHateList NPC.HateRandom • spawn2 eq.ChooseRandom(292072,292083), 0, 0, -830, -83, 59, 478 • AddToHateList NPC.HateRandom • spawn2 eq.ChooseRandom(292072,292083), 0, 0, -921, -76, 59, 32 • AddToHateList NPC.HateRandom • spawn2 eq.ChooseRandom(292072,292083), 0, 0, -886, 117, 59, 226 • AddToHateList NPC.HateRandom • spawn2 eq.ChooseRandom(292072,292083), 0, 0, -808, 102, 59, 290 • signal #Guardian\_of\_Destruction · 292067, 2 • signal an\_anchorite\_of\_destruction · 292072, 1 • signal a\_disciple\_of\_destruction\_ · 292083, 1 |
| event\_timer · 73 | e.timer == "anim" | SetAppearance 3 • stop\_timer "anim" |
| event\_hp · 80 | e.hp\_event == 40 | [L81 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Vrex_Barxt_Qurat.lua#L81) Barxt's, Guardian, Destruction, continue, devilish, beckons, causes, cracks • set\_next\_hp\_event 10 • stop\_timer "add\_phase\_1" • stop\_timer "add\_phase\_2" • stop\_timer "add\_phase\_3" |
| event\_hp · 80>97 | e.hp\_event == 40 → npc.valid and (npc.NPCTypeID == 292074 or npc.NPCTypeID == 292075) | AddToHateList NPC.HateRandom, 1 |
| event\_hp · 104 | e.hp\_event == 10 | [L105 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Vrex_Barxt_Qurat.lua#L105) Barxt's, resistance, attention, offensive, newfound, reveling |
| event\_hp · 104>121 | e.hp\_event == 10 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(292073) | [L122 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Vrex_Barxt_Qurat.lua#L122) Preshna, Lost, Barxt's, destroy, spirit, golem, rings, voice · hunt |
| event\_signal · 128>129 | e.signal == 1 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(292070) | depop 292070 • spawn2 #Guardian\_of\_Destruction\_ · 292073, 0, 0, -866, -43, 61, 260 |
| event\_signal · 128>138 | e.signal == 1 → NPC.HP \> hp\_one\_percent | SetHP NPC.HP - hp\_one\_percent |
| event\_signal · 128>142 | e.signal == 1 → mob\_count == 0 | set\_timer "add\_phase\_1", 1 \* 60 \* 1000 • signal #Guardian\_of\_Destruction · 292067, 3 • signal A\_summoner\_of\_destruction · 292086, 2 • signal A\_summoner\_of\_destruction · 292087, 2 • signal A\_summoner\_of\_destruction · 292088, 2 |
| event\_signal · 152>154>158>160 | e.signal == 2 → npc\_list ~= nil → npc.NPCTypeID == 292074 or npc.NPCTypeID == 292075 → NPC.HPRatio \<= 99 | SetHP NPC.HP + 7500 |
| event\_death\_complete · - | — | depop\_all 292086 |
| event\_death\_complete · - | — | depop\_all 292087 |
| event\_death\_complete · - | — | depop\_all 292088 |
| event\_death\_complete · - | — | depop\_all 292028 |
| event\_death\_complete · 181 | eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(292073) | [L197 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/uqua/%2523Vrex_Barxt_Qurat.lua#L197) messed, award, mercy, boys, done • set\_global instance\_id.."\_vrexguardianfail", "1", 3, "H6" • RemoveItem ? #68740 • RemoveItem ? #68741 • RemoveItem ? #68742 • RemoveItem ? #68743 • RemoveItem ? #68748 • RemoveItem ? #68749 • RemoveItem ? #68750 • RemoveItem ? #68751 • RemoveItem ? #68752 • RemoveItem ? #68753 • RemoveItem ? #68754 • RemoveItem ? #68755 • RemoveItem ? #68756 • RemoveItem ? #68757 |
| event\_death\_complete · - | — | spawn2 #Specter\_of\_Barxt · 292076, 0, 0, x, y, z, h |
| event\_death\_complete · - | — | signal lockout\_uqua · 292079, 3 |

