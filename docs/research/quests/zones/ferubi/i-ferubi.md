# ferubi · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a kyv eyecollector](#i01813) · [a kyv heartpiercer](#i01814) · [a kyv shadowhunter](#i01815) · [a mastruq battlemaster](#i01816) · [a mastruq bloodluster](#i01817) · [a mastruq fiend](#i01818) · [a mastruq surgeon](#i01819) · [a mastruq warfiend](#i01820) · [a mastruq weaver](#i01821) · [a noc cadavor](#i01822) · [a noc darklurch](#i01823) · [a ra-tuk bonebreaker](#i01824) · [a ra-tuk decapitator](#i01825) · [a ra-tuk screambringer](#i01826) · [an aneuk bone binder](#i01827) · [an aneuk darkarchon](#i01828) · [an aneuk seer](#i01829) · [an aneuk spiritskin](#i01830) · [an ukun bloodbeast](#i01831) · [an ukun boneretriever](#i01832) · [an ukun fleshound](#i01833) · [an ukun marrowbeast](#i01834) · [Event Spawner](#i01804) · [Hexxt Gkon](#i01805) · [Hexxt Pzik Shziaak](#i01806) · [mage trap](#i01799) · [Master\`s Apprentice](#i01800) · [Master\`s Apprentice](#i01801) · [Master\`s Apprentice](#i01802) · [Master\`s Apprentice](#i01803) · [Packmaster Skoiat Pizak](#i01807) · [Pixtt Votal](#i01808) · [Pixtt Votal](#i01809) · [player](#i01835) · [Pxet Vzanki Kzan](#i01796) · [Shade of Reiya the Pained](#i01810) · [Smith Rondo](#i01798) · [Smith-s Spectral Memory](#i01797) · [Weapon Master Vtiink Vzaan](#i01811) · [Zun-Muram Votal](#i01812)

## I01813

**a kyv eyecollector** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_kyv_eyecollector.lua)

NPC candidates 284025, 284052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_kyv_eyecollector.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_death\_complete · 57 | NPC.Sp2 == 287784 or NPC.Sp2 == 38637 | signal Event\_Spawner · 284110, 4 |
| event\_death\_complete · 60 | NPC.Sp2 == 287783 | signal Event\_Spawner · 284110, 3 |

## I01814

**a kyv heartpiercer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_kyv_heartpiercer.lua)

NPC candidates 284027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_kyv_heartpiercer.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I01815

**a kyv shadowhunter** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_kyv_shadowhunter.lua)

NPC candidates 284049, 284001

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_kyv_shadowhunter.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I01816

**a mastruq battlemaster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_mastruq_battlemaster.lua)

NPC candidates 284057, 284048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287784 or NPC.Sp2 == 38637 | signal Event\_Spawner · 284110, 4 |
| event\_death\_complete · 5 | NPC.Sp2 == 287783 | signal Event\_Spawner · 284110, 3 |

## I01817

**a mastruq bloodluster** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_mastruq_bloodluster.lua)

NPC candidates 284000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287784 or NPC.Sp2 == 38637 | signal Event\_Spawner · 284110, 4 |
| event\_death\_complete · 5 | NPC.Sp2 == 287783 | signal Event\_Spawner · 284110, 3 |

## I01818

**a mastruq fiend** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_mastruq_fiend.lua)

NPC candidates 284017, 284026, 284004, 284015

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287779 or NPC.Sp2 == 287826 | signal Event\_Spawner · 284110, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 287782 | signal Event\_Spawner · 284110, 2 |

## I01819

**a mastruq surgeon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_mastruq_surgeon.lua)

NPC candidates 284023, 284031

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287779 or NPC.Sp2 == 287826 | signal Event\_Spawner · 284110, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 287782 | signal Event\_Spawner · 284110, 2 |

## I01820

**a mastruq warfiend** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_mastruq_warfiend.lua)

NPC candidates 284008, 284010, 284003, 284020, 284012

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287779 or NPC.Sp2 == 287826 | signal Event\_Spawner · 284110, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 287782 | signal Event\_Spawner · 284110, 2 |

## I01821

**a mastruq weaver** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_mastruq_weaver.lua)

NPC candidates 284055

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287784 or NPC.Sp2 == 38637 | signal Event\_Spawner · 284110, 4 |
| event\_death\_complete · 5 | NPC.Sp2 == 287783 | signal Event\_Spawner · 284110, 3 |

## I01822

**a noc cadavor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_noc_cadavor.lua)

NPC candidates 284071, 284006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287779 or NPC.Sp2 == 287826 | signal Event\_Spawner · 284110, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 287782 | signal Event\_Spawner · 284110, 2 |

## I01823

**a noc darklurch** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_noc_darklurch.lua)

NPC candidates 284019

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287779 or NPC.Sp2 == 287826 | signal Event\_Spawner · 284110, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 287782 | signal Event\_Spawner · 284110, 2 |

## I01824

**a ra-tuk bonebreaker** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_ra-tuk_bonebreaker.lua)

NPC candidates 284032, 284043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287779 or NPC.Sp2 == 287826 | signal Event\_Spawner · 284110, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 287782 | signal Event\_Spawner · 284110, 2 |

## I01825

**a ra-tuk decapitator** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_ra-tuk_decapitator.lua)

NPC candidates 284056

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287784 or NPC.Sp2 == 38637 | signal Event\_Spawner · 284110, 4 |
| event\_death\_complete · 5 | NPC.Sp2 == 287783 | signal Event\_Spawner · 284110, 3 |

## I01826

**a ra-tuk screambringer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/a_ra-tuk_screambringer.lua)

NPC candidates 284030, 284065

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287779 or NPC.Sp2 == 287826 | signal Event\_Spawner · 284110, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 287782 | signal Event\_Spawner · 284110, 2 |

## I01827

**an aneuk bone binder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/an_aneuk_bone_binder.lua)

NPC candidates 284035, 284029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287779 or NPC.Sp2 == 287826 | signal Event\_Spawner · 284110, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 287782 | signal Event\_Spawner · 284110, 2 |

## I01828

**an aneuk darkarchon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/an_aneuk_darkarchon.lua)

NPC candidates 284051

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287784 or NPC.Sp2 == 38637 | signal Event\_Spawner · 284110, 4 |
| event\_death\_complete · 5 | NPC.Sp2 == 287783 | signal Event\_Spawner · 284110, 3 |

## I01829

**an aneuk seer** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/an_aneuk_seer.lua)

NPC candidates 284070, 284061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287784 or NPC.Sp2 == 38637 | signal Event\_Spawner · 284110, 4 |
| event\_death\_complete · 5 | NPC.Sp2 == 287783 | signal Event\_Spawner · 284110, 3 |

## I01830

**an aneuk spiritskin** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/an_aneuk_spiritskin.lua)

NPC candidates 284087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287779 or NPC.Sp2 == 287826 | signal Event\_Spawner · 284110, 1 |
| event\_death\_complete · 5 | NPC.Sp2 == 287782 | signal Event\_Spawner · 284110, 2 |

## I01831

**an ukun bloodbeast** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/an_ukun_bloodbeast.lua)

NPC candidates 284007, 284041, 284045, 284009, 284014

See the source for control flow or shared behavior.

## I01832

**an ukun boneretriever** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/an_ukun_boneretriever.lua)

NPC candidates 284083, 284060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287784 or NPC.Sp2 == 38637 | signal Event\_Spawner · 284110, 4 |
| event\_death\_complete · 5 | NPC.Sp2 == 287783 | signal Event\_Spawner · 284110, 3 |

## I01833

**an ukun fleshound** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/an_ukun_fleshound.lua)

NPC candidates 284024, 284005, 284046, 284036

See the source for control flow or shared behavior.

## I01834

**an ukun marrowbeast** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/an_ukun_marrowbeast.lua)

NPC candidates 284059, 284058, 284082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 2 | NPC.Sp2 == 287784 or NPC.Sp2 == 38637 | signal Event\_Spawner · 284110, 4 |
| event\_death\_complete · 4 | NPC.Sp2 == 287783 | signal Event\_Spawner · 284110, 3 |

## I01804

**Event Spawner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/Event_Spawner.lua)

NPC candidates 284110

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 14 | e.signal == 1 | set\_data "ferubi-blademaster-count", tostring(blademaster\_counter) |
| event\_signal · 14>20 | e.signal == 1 → blademaster\_counter == 100 | unique\_spawn Pxet\_Elite\_Blademaster · 284039, 0, 0, 443, 428, 102.5, 0 • set\_timer "resetblade", 3 \* 1000 |
| event\_signal · 24 | e.signal == 2 | set\_data "ferubi-spearmaster-count", tostring(spearmaster\_counter) |
| event\_signal · 24>29 | e.signal == 2 → spearmaster\_counter == 100 | unique\_spawn Pxet\_Elite\_Spearmaster · 284091, 0, 0, -771, 354, 98, 240 • set\_timer "resetspear", 3 \* 1000 |
| event\_signal · 33 | e.signal == 3 | set\_data "ferubi-hammermaster-count", tostring(hammermaster\_counter) |
| event\_signal · 33>38 | e.signal == 3 → hammermaster\_counter == 100 | unique\_spawn Pxet\_Elite\_Hammermaster · 284090, 0, 0, 570, -486, 4, 404 • set\_timer "resethammer", 3 \* 1000 |
| event\_signal · 42 | e.signal == 4 | set\_data "ferubi-brawler-count", tostring(brawler\_counter) |
| event\_signal · 42>47 | e.signal == 4 → brawler\_counter == 100 | unique\_spawn Pxet\_Elite\_Brawler · 284088, 0, 0, -723, -643, 27, 508 • set\_timer "resetbrawler", 3 \* 1000 |
| event\_timer · 55 | e.timer == "resetblade" | stop\_timer "resetblade" • set\_data "ferubi-blademaster-count", tostring(blademaster\_counter) |
| event\_timer · 59 | e.timer == "resetspear" | stop\_timer "resetspear" • set\_data "ferubi-spearmaster-count", tostring(spearmaster\_counter) |
| event\_timer · 63 | e.timer == "resethammer" | stop\_timer "resethammer" • set\_data "ferubi-hammermaster-count", tostring(hammermaster\_counter) |
| event\_timer · 67 | e.timer == "resetbrawler" | stop\_timer "resetbrawler" • set\_data "ferubi-brawler-count", tostring(brawler\_counter) |

## I01805

**Hexxt Gkon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/Hexxt_Gkon.lua)

NPC candidates 284044

See the source for control flow or shared behavior.

## I01806

**Hexxt Pzik Shziaak** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/Hexxt_Pzik_Shziaak.lua)

NPC candidates 284086

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17 | e.timer == "casting" | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/Hexxt_Pzik_Shziaak.lua#L20) releases, arrows, volley • CastSpell eq.ChooseRandom(4850, 4849, 4851), NPC.Target.ID • set\_timer "casting", 10 \* math.random(1, 3) \* 1000 |

## I01799

**mage trap** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523mage_trap.lua)

NPC candidates 284106

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 100, NPC.X + 100, NPC.Y - 100, NPC.Y + 100 |
| event\_enter · 6>8>9 | player:Class() == "Magician" → qglobals\["mage\_epic"\] == "10" and qglobals\["mage\_epic\_ferubi"\] == nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(284105) → NPC.Y==-810 | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523mage_trap.lua#L10) Body, manifestation, appears, ground, shakes • set\_global "mage\_epic\_ferubi", "1", 3, "H2" • set\_timer "mage\_epic\_depop", 30\*60\*1000 • spawn2 #Body\_Elemental · 284105, 0, 0, 595.4, -810.5, 1.2, 0 |
| event\_enter · 6>8>14 | player:Class() == "Magician" → qglobals\["mage\_epic"\] == "10" and qglobals\["mage\_epic\_ferubi"\] == nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(284105) → otherwise | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523mage_trap.lua#L15) yellow, glows, staff |
| event\_timer · 22 | e.timer=="mage\_epic\_depop" | stop\_timer "mage\_epic\_depop" • depop\_all 284105 |

## I01800

**Master\`s Apprentice** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/284093.lua)

NPC candidates 284093

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Weapon\_Master\_Vtiink\_Vzaan · 284092, 1 |

## I01801

**Master\`s Apprentice** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/284094.lua)

NPC candidates 284094

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Weapon\_Master\_Vtiink\_Vzaan · 284092, 2 |

## I01802

**Master\`s Apprentice** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/284095.lua)

NPC candidates 284095

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Weapon\_Master\_Vtiink\_Vzaan · 284092, 3 |

## I01803

**Master\`s Apprentice** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/284096.lua)

NPC candidates 284096

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal Weapon\_Master\_Vtiink\_Vzaan · 284092, 4 |

## I01807

**Packmaster Skoiat Pizak** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/Packmaster_Skoiat_Pizak.lua)

NPC candidates 284067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | aggro\_guards aggro\_guards NPC.HateTop • set\_timer 'aggro\_guards', 30 \* 1000 • set\_timer 'spawnadds', 45 \* 1000 • stop\_timer 'depopadds' |
| event\_combat · 11 | otherwise | stop\_timer 'aggro\_guards' • stop\_timer 'spawnadds' • set\_timer 'depopadds', 60 \* 1000 |
| event\_timer · 19 | e.timer == 'aggro\_guards' | aggro\_guards aggro\_guards NPC.HateTop |
| event\_timer · 21 | e.timer == 'spawnadds' | AddToHateList NPC.HateRandom, 1 • spawn2 eq.ChooseRandom(284098,284107), 0, 0, -170, -884, 3, 114 • AddToHateList NPC.HateRandom, 1 • spawn2 eq.ChooseRandom(284098,284107), 0, 0, -167, -792, 3, 136 • AddToHateList NPC.HateRandom, 1 • spawn2 eq.ChooseRandom(284098,284107), 0, 0, -170, -884, 3, 114 • AddToHateList NPC.HateRandom, 1 • spawn2 eq.ChooseRandom(284098,284107), 0, 0, -167, -792, 3, 136 |
| event\_timer · 26 | e.timer == 'depopadds' | stop\_timer 'depopadds' • depop\_all 284098 • depop\_all 284107 |
| aggro\_guards · 36 | guard\_mob ~= nil | AddToHateList mob |

## I01808

**Pixtt Votal** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/Pixtt_Votal.lua)

NPC candidates 284079

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "OOBcheck", 6 \* 1000 |
| event\_combat · 2>6 | e.joined → npc.valid and (npc.NPCTypeID == 284103 or npc.NPCTypeID == 284080) | AddToHateList NPC.HateRandom, 1 |
| event\_combat · 10 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 17 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 17>22 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |

## I01809

**Pixtt Votal** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/Pixtt_Votal_.lua)

NPC candidates 284103

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | set\_timer "OOBcheck", 6 \* 1000 |
| event\_combat · 2>6 | e.joined → npc.valid and (npc.NPCTypeID == 284079 or npc.NPCTypeID == 284080) | AddToHateList NPC.HateRandom, 1 |
| event\_combat · 10 | otherwise | stop\_timer "OOBcheck" |
| event\_timer · 17 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 17>22 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |

## I01835

**player** · dialogue, quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 5 | NPC:HasItem(69924) and qglobals\["paladin\_epic\_ferubi"\] == nil and not el:IsMobSpawnedByNpcTypeID(284104) | unique\_spawn Shade\_of\_Reiya\_the\_Pained · 284104, 0, 0, 883, 703, 98.5, 64 • set\_global "paladin\_epic\_ferubi", "1", 3, "H2" |
| event\_enter\_zone · 9 | qglobals\["mage\_epic"\] == "10" and qglobals\["mage\_epic\_ferubi"\] == nil | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/player.lua#L10) begins, staff, glow |

## I01796

**Pxet Vzanki Kzan** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523Pxet_Vzanki_Kzan.lua)

NPC candidates 284100

See the source for control flow or shared behavior.

## I01810

**Shade of Reiya the Pained** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/Shade_of_Reiya_the_Pained.lua)

NPC candidates 284104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/Shade_of_Reiya_the_Pained.lua#L2) Fool, Try, defeat, fail · hunt, conflict, question |
| event\_spawn · - | — | set\_timer "depop", 1800 \* 1000 |
| event\_timer · 7 | e.timer=="depop" | depop |
| event\_death · - | — | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/Shade_of_Reiya_the_Pained.lua#L13) Vxed, followers, avenge, master, mortal, death · hunt, conflict |

## I01798

**Smith Rondo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523Smith_Rondo.lua)

NPC candidates 284074

**Inputs** · hail / seek / wish to meet

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523Smith_Rondo.lua#L4) \[seek\] · chamber, fought, secret, hard, seek · directions, greeting, question · variable |
| event\_say · 5 | e.message:findi("seek") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523Smith_Rondo.lua#L6) \[wish to meet\] · Don't, Vtiink, Vzaan, Muramite, weaponmaster, strangers, entering, suggest, trapped · standing, question |
| event\_say · 7 | e.message:findi("wish to meet") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523Smith_Rondo.lua#L8) considers, destroyed, tarnished, knuckles, repaired · request, conflict |
| event\_trade · 14 | ? #67519 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523Smith_Rondo.lua#L15) While, Taminoa, brotherhood, interesting, articulate, inevitable, becoming · request, directions, warning • SummonItem ? #67520 |
| event\_trade · 17 | ? #67521 + ? #67522 + ? #67523 + ? #67524 | [L18 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523Smith_Rondo.lua#L18) Vtiink, Suddenly, Smith, monstrosity, destroyed, intruders, replaced, appears • unique\_spawn Weapon\_Master\_Vtiink\_Vzaan · 284092, 0, 0, 1413.38, -491.76, 106.13, 384 • unique\_spawn Master\`s\_Apprentice · 284093, 0, 0, 1328.82, -608.43, 106.23, 5.2 • unique\_spawn Master\`s\_Apprentice · 284094, 0, 0, 1327.06, -375.38, 106.13, 256 • unique\_spawn Master\`s\_Apprentice · 284095, 0, 0, 1440.70, -421.54, 106.13, 386.4 • unique\_spawn Master\`s\_Apprentice · 284096, 0, 0, 1439.92, -562.61, 106.13, 386.4 • SetAppearance 3 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L31 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523Smith_Rondo.lua#L31) Seeing, Vtiink's, Vtiink, Mata, Muram, Smith, Rondo, unconscious, destroyed, maniacal, suddenly, becomes |
| event\_signal · - | — | set\_timer "eventlocks", 2700 \* 1000 |
| event\_signal · - | — | set\_next\_hp\_event 65 |
| event\_signal · - | — | SetAppearance 0 |
| event\_timer · 40 | e.timer=="eventlocks" | stop\_timer "eventlocks" • start 33 |
| event\_death\_complete · - | — | spawn2 #Smith\`s\_Spectral\_Memory · 284084, 0, 0, 1447, -586, 106, 0 |
| event\_hp · 55 | e.hp\_event == 65 | [L58 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523Smith_Rondo.lua#L58) Prepare, yourselves, contort, control, begins, change |

## I01797

**Smith-s Spectral Memory** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523Smith-s_Spectral_Memory.lua)

NPC candidates 284084

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600 \* 1000 |
| event\_say · 7>8 | e.message:findi("hail") → qglobals\["bic\_fer"\] ~= nil and qglobals\["bic\_fer"\] == "10" | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523Smith-s_Spectral_Memory.lua#L9) Apprentice, Udranda, Barindu, continent, releasing, suffering, eternity, mountain · directions, gratitude • SummonItem ? #67526 • set\_global "bic\_fer", "11", 5, "F" |
| event\_say · 7 | e.message:findi("hail") | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/%2523Smith-s_Spectral_Memory.lua#L14) character, receive, flag • set\_global "god\_vxed\_access", "1", 5, "F" |
| event\_timer · 19 | e.timer=="depop" | depop |

## I01811

**Weapon Master Vtiink Vzaan** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/Weapon_Master_Vtiink_Vzaan.lua)

NPC candidates 284092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 6 | e.joined | aggro\_guards aggro\_guards NPC.HateTop • set\_timer 'aggro\_guards', 6 \* 1000 |
| event\_combat · 9 | otherwise | stop\_timer 'aggro\_guards' |
| event\_timer · 15 | e.timer == 'aggro\_guards' | aggro\_guards aggro\_guards NPC.HateTop |
| event\_timer · 17 | e.timer == 'repop1' | stop\_timer 'repop1' • unique\_spawn Master\`s\_Apprentice · 284093, 0, 0, 1328.82, -608.43, 106.23, 5.2 |
| event\_timer · 20 | e.timer == 'repop2' | stop\_timer 'repop2' • unique\_spawn Master\`s\_Apprentice · 284094, 0, 0, 1327.06, -375.38, 106.13, 256 |
| event\_timer · 23 | e.timer == 'repop3' | stop\_timer 'repop3' • unique\_spawn Master\`s\_Apprentice · 284095, 0, 0, 1440.70, -421.54, 106.13, 386.4 |
| event\_timer · 26 | e.timer == 'repop4' | stop\_timer 'repop4' • unique\_spawn Master\`s\_Apprentice · 284096, 0, 0, 1439.92, -562.61, 106.13, 386.4 |
| aggro\_guards · 35 | guard\_mob ~= nil and not guard\_mob:IsEngaged() | AddToHateList mob |
| event\_death\_complete · - | — | signal #Smith\_Rondo · 284074, 1 |
| event\_signal · 46 | e.signal == 1 | set\_timer 'repop1', 60 \* 1000 |
| event\_signal · 48 | e.signal == 2 | set\_timer 'repop2', 60 \* 1000 |
| event\_signal · 50 | e.signal == 3 | set\_timer 'repop3', 60 \* 1000 |
| event\_signal · 52 | e.signal == 4 | set\_timer 'repop4', 60 \* 1000 |

## I01812

**Zun-Muram Votal** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/ferubi/Zun-Muram_Votal.lua)

NPC candidates 284080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'popadds', 5 \* 1000 |
| event\_combat · 6 | e.joined | set\_timer "OOBcheck", 6 \* 1000 |
| event\_combat · 6>10 | e.joined → npc.valid and (npc.NPCTypeID == 284079 or npc.NPCTypeID == 284103) | AddToHateList NPC.HateRandom, 1 |
| event\_combat · 14 | otherwise | stop\_timer "OOBcheck" • set\_timer 'popadds', 5 \* 60 \* 1000 |
| event\_timer · 22 | e.timer=="OOBcheck" | stop\_timer "OOBcheck" |
| event\_timer · 22>27 | e.timer=="OOBcheck" → otherwise | set\_timer "OOBcheck", 6 \* 1000 |
| event\_timer · 30 | e.timer=='popadds' | stop\_timer 'popadds' • unique\_spawn Pixtt\_Votal · 284079, 0, 0, -794, -1017, 35, 204 • unique\_spawn Pixtt\_Votal\_ · 284103, 0, 0, -685, -1019, 35, 331 |

