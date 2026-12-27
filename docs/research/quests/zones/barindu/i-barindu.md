# barindu · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a kyv eyecollector](#i00486) · [a kyv heartpiercer](#i00487) · [A Kyv Runner](#i00483) · [a mastruq warmedic](#i00488) · [Abena Taifa](#i00467) · [Apprentice Udranda](#i00468) · [Chiaka Lerato](#i00469) · [Gamesh](#i00470) · [High Priest Diru Riwirn](#i00471) · [Jomaj Kaiijin](#i00472) · [Kunimi Falade](#i00473) · [Kyv Rux Vhedt](#i00474) · [Njanu Dinari](#i00475) · [player](#i00489) · [Proteri Amari](#i00476) · [Rasnil Sanusel](#i00477) · [Scribe Gurru](#i00484) · [script init](#i00490) · [Taiandao](#i00478) · [Vasha Firaji](#i00479) · [Viarglug](#i00480) · [Viarglug](#i00485) · [Zoner](#i00481) · [zoner vxed tipt](#i00482)

## I00486

**a kyv eyecollector** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/a_kyv_eyecollector.lua)

NPC candidates 283143

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 6 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 9 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 16>18 | e.timer == "casting" → roll \>= 50 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/a_kyv_eyecollector.lua#L19) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 16>18>21 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>23 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>26 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>30 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>35 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>41 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I00487

**a kyv heartpiercer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/a_kyv_heartpiercer.lua)

NPC candidates 283146

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 6 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 9 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 16>18 | e.timer == "casting" → roll \>= 50 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/a_kyv_heartpiercer.lua#L19) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 16>18>21 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>23 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>26 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>30 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>35 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>41 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I00483

**A Kyv Runner** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/A_Kyv_Runner.lua)

NPC candidates 283102

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/A_Kyv_Runner.lua#L4) Commander, Votal |
| event\_death\_complete · - | — | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/A_Kyv_Runner.lua#L9) Muramite, manages, quickly, ground, nearby, picked |

## I00488

**a mastruq warmedic** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/a_mastruq_warmedic.lua)

Empty file. No dialogue inferred.

## I00467

**Abena Taifa** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Abena_Taifa.lua)

NPC candidates 283081

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | ? #64007 | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Abena_Taifa.lua#L4) Proteri, Ixvet, Chiaka, Lerato, yesterday, changing, paranoid, personal, replaced • SummonItem ? #64010 |
| event\_trade · 6 | ? #64009 + ? #64010 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Abena_Taifa.lua#L7) Ixvet, Chiaka, noticeable, anymore, getting, managed, minutes · standing • QuestReward ? #64018 · XP 50000 · coin 0c 0s 0g 0p • start 57 • Faction Nihil #1761 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 16 | e.wp == 9 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Abena_Taifa.lua#L17) Ikaav, Ixvet, Pox, present, humbly, meal • signal #Ikaav\_Ixvet\_Pox · 283050, 1, 6000 |
| event\_signal · 23 | e.signal == 1 | SetAppearance 3 |
| event\_say · 29 | e.message:findi("hail") | [L30 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Abena_Taifa.lua#L30) Britney, Spears, mutters, stares, alone, leave, feet · standing |

## I00468

**Apprentice Udranda** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua)

NPC candidates 283054

**Inputs** · hail / take heed / ready to pass / tipt / vxed

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L8 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L8) Vxed, Crumbling, Caverns |
| file · - | — | [L16 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L16) Tipt, Treacherous, Crags |
| file · - | — | [L24 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L24) Vxed, Crumbling, Caverns |
| event\_say · 49>50 | e.message:findi("hail") → player.Class == Class.PALADIN and player:HasItem(69933) | [L51 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L51) Reiya, Vxed, Noble, Knight, investigate, responsible, creatures, gathering, muramites · variable • create\_expedition create\_expedition player, paladin\_epic |
| event\_say · 49>53 | e.message:findi("hail") → sewers\_flag == 4 and not has\_tipt\_access | [L55 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L55) \[take heed\] · Udranda, sheepishly, messenger, mountains, allowing, believe · gratitude, greeting · variable • [L55 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L55) heed |
| event\_say · 49>56 | e.message:findi("hail") → otherwise | [L57 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L57) \[Tipt  /  Vxed\] · Udranda, Muramites, Tipt, Vxed, High, Priest, Diru, listening, mountains, mountain, progress, whispers · greeting · variable • [L57 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L57) Tipt • [L57 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L57) Vxed |
| event\_say · 59>60 | e.message:findi("take heed") and not has\_tipt\_access → sewers\_flag == 4 or has\_vxed\_access | [L61 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L61) \[ready to pass\] · Udranda, Muramites, Vxed, Stonespiritist, Ekikoa, mountain, created, passage, secrets, mentor · directions, standing · variable • [L61 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L61) ready, pass • create\_expedition create\_expedition player, vxed |
| event\_say · 59>63 | e.message:findi("take heed") and not has\_tipt\_access → otherwise | [L64 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L64) \[Tipt  /  Vxed\] · Udranda, Muramites, Tipt, Vxed, High, Priest, Diru, listening, mountains, mountain, progress, whispers · greeting · variable • [L64 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L64) Tipt • [L64 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L64) Vxed |
| event\_say · 66 | e.message:findi("ready to pass") and not has\_tipt\_access | [L68 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L68) Udranda, High, Priest, Diru, Vxed, stonespiritist, companions, mountain, heroic, allow |
| event\_say · 69 | e.message:findi("tipt") and (is\_gm or has\_tipt\_access) | [L70 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L70) commands, invaders, passage, notice, subtly · variable • create\_expedition create\_expedition player, tipt |
| event\_say · 72 | e.message:findi("vxed") and (is\_gm or has\_vxed\_access) | [L73 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Apprentice_Udranda.lua#L73) commands, invaders, passage, notice, subtly · variable • create\_expedition create\_expedition player, vxed |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00469

**Chiaka Lerato** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Chiaka_Lerato.lua)

NPC candidates 283078

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | ? #64010 | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Chiaka_Lerato.lua#L4) dangerous, interest, getting, anyone, guards • SummonItem ? #64010 |
| event\_trade · 6 | ? #64008 | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Chiaka_Lerato.lua#L7) Mother, Fortunately, Hamisi, anywhere, brother, escaped, haven't, thought · request • QuestReward ? #64009 · XP 10000 · coin 0c 0s 0g 0p • start 56 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_say · 15 | e.message:findi("hail") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Chiaka_Lerato.lua#L16) attempts, ignores, talk |

## I00470

**Gamesh** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Gamesh.lua)

NPC candidates 283113, 283055

**Inputs** · hail / plant / crematory / pool / lair

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L4 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Gamesh.lua#L4) Sewers, Nihilia, Purifying, Plant |
| file · - | — | [L9 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Gamesh.lua#L9) Sewers, Nihilia, Crematory |
| file · - | — | [L14 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Gamesh.lua#L14) Sewers, Nihilia, Lair, Trapped, Ones |
| file · - | — | [L19 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Gamesh.lua#L19) Sewers, Nihilia, Pool, Sludge |
| create\_sewer\_expedition · - | — | [L31 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Gamesh.lua#L31) Gamesh, Okay, closely, whisper, listen, leans |
| event\_say · 39 | e.message:findi("hail") | [L40 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Gamesh.lua#L40) \[plant  /  crematory  /  pools  /  lair\] · Gamesh, crematory, different, treatment, trapped, sewers · variable • [L40 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Gamesh.lua#L40) plant • [L40 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Gamesh.lua#L40) crematory • [L40 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Gamesh.lua#L40) pools • [L40 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Gamesh.lua#L40) lair |
| event\_say · 41 | e.message:findi("plant") | create\_sewer\_expedition create\_sewer\_expedition e, sewers.snplant |
| event\_say · 43 | e.message:findi("crematory") | create\_sewer\_expedition create\_sewer\_expedition e, sewers.sncrematory |
| event\_say · 45 | e.message:findi("pool") | create\_sewer\_expedition create\_sewer\_expedition e, sewers.snpool |
| event\_say · 47 | e.message:findi("lair") | create\_sewer\_expedition create\_sewer\_expedition e, sewers.snlair |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00471

**High Priest Diru Riwirn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua)

NPC candidates 283056, 283114

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L5 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L5) Sewers, Nihilia, Purifying, Plant |
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L10) Sewers, Nihilia, Crematory |
| file · - | — | [L15 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L15) Sewers, Nihilia, Lair, Trapped, Ones |
| file · - | — | [L20 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L20) Sewers, Nihilia, Pool, Sludge |
| event\_say · 52>53 | e.message:findi("hail") → sewers\_flag == 0 | [L54 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L54) High, Priest, Diru, everything, stonemites, underneath, terminate, breeding · standing • set\_data sewer\_flag\_key, "1" |
| event\_say · 52>56 | e.message:findi("hail") → sewers\_flag == 1 and not snplant\_complete | [L57 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L57) High, Priest, Diru, Ansharu, infestation, researching, mountains, stonemite, behavior · directions • create\_sewer\_expedition create\_sewer\_expedition player, sewers.snplant |
| event\_say · 52>59 | e.message:findi("hail") → sewers\_flag == 1 | [L60 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L60) High, Priest, Diru, Kayserops, Taelosians, Spiritstone, However, information, crematory, mountains, separated, ceremony · request, standing, conflict, question • set\_data sewer\_flag\_key, "2" |
| event\_say · 52>62 | e.message:findi("hail") → sewers\_flag == 2 and not sncrematory\_complete | [L63 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L63) High, Priest, Diru, Seek, Ngozi, Mabiki, Talokoi, Yogundi, themselves, continent, crematory, furnace, present · directions • create\_sewer\_expedition create\_sewer\_expedition player, sewers.sncrematory |
| event\_say · 52>65 | e.message:findi("hail") → sewers\_flag == 2 | [L66 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L66) High, Priest, Diru, purification, information, reputation, crematory, emergency · request • set\_data sewer\_flag\_key, "3" |
| event\_say · 52>68 | e.message:findi("hail") → sewers\_flag == 3 and not snlair\_complete | [L69 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L69) High, Priest, Diru, Taelosians, Alej, creatures, explosion, processes, cave-ins, deserted · request, warning • SummonItem ? #68298 • create\_sewer\_expedition create\_sewer\_expedition player, sewers.snlair |
| event\_say · 52>72 | e.message:findi("hail") → sewers\_flag == 3 | [L73 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L73) High, Priest, Diru, Muramites, Talk, information, machinery, banished, insisted, mountain · request, directions, gratitude • set\_data sewer\_flag\_key, "4" |
| event\_say · 52>75 | e.message:findi("hail") → sewers\_flag == 4 and not snpool\_complete | [L76 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L76) High, Priest, Diru, Utandi, apologize, wonderful, invaders, together, advance • create\_sewer\_expedition create\_sewer\_expedition player, sewers.snpool |
| event\_say · 52>78 | e.message:findi("hail") → sewers\_flag \>= 4 | [L79 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523High_Priest_Diru_Riwirn.lua#L79) High, Priest, Diru, Barindu, Udranda, Gamesh, stonespiritists, information, apprentice, excellent, knowledge · directions, gratitude • set\_global "god\_vxed\_access", "1", 5, "F" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00472

**Jomaj Kaiijin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Jomaj_Kaiijin.lua)

NPC candidates 283009

**Inputs** · hail \| cleric\_epic \| 1 / Wayfarers \| cleric\_epic \| 1 / note \| cleric\_epic \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") and qglobals\["cleric\_epic"\] == "1" | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Jomaj_Kaiijin.lua#L6) \[Wayfarers\] · Wayfarers, aren't, spoke, hurt · question |
| event\_say · 7 | e.message:findi("Wayfarers") and qglobals\["cleric\_epic"\] == "1" | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Jomaj_Kaiijin.lua#L8) \[note\] · Legion, Brotherhood, Anything, information, infiltrate, creatures, situation, honestly · request |
| event\_say · 9 | e.message:findi("note") and qglobals\["cleric\_epic"\] == "1" | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Jomaj_Kaiijin.lua#L10) tattered, impaled, reaches, shadows, begins • spawn2 A\_Kyv\_Runner · 283102, 0, 0, -665.7, 133.5, -121.3, 78 • depop\_with\_timer |

## I00473

**Kunimi Falade** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Kunimi_Falade.lua)

Empty file. No dialogue inferred.

## I00474

**Kyv Rux Vhedt** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Kyv_Rux_Vhedt.lua)

NPC candidates 283159

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 6 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 9 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 16>18 | e.timer == "casting" → roll \>= 50 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Kyv_Rux_Vhedt.lua#L19) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 16>18>21 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>23 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>26 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>30 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>35 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>41 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I00475

**Njanu Dinari** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Njanu_Dinari.lua)

NPC candidates 283126, 283141, 283087

**Inputs** · hail / friend / being kept

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | ? #64015 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Njanu_Dinari.lua#L6) Kayin, That's, Proteri, Amari, wonderful, already, escaped, father, feared · request, gratitude, question • QuestReward ? #64016 · XP 25000 · coin 0c 0s 0g 0p • Faction Nihil #1761 5 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_say · 14 | e.message:findi("hail") | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Njanu_Dinari.lua#L15) \[friend\] · listening, strength, glances, someone, friend |
| event\_say · 16 | e.message:findi("friend") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Njanu_Dinari.lua#L17) \[being kept\] · Kayin, Wanjala, hot-headed, remember, shoulder, dragged, figured |
| event\_say · 18 | e.message:findi("being kept") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Njanu_Dinari.lua#L19) coliseum, deserve, doesn't, fodder, friend · gratitude |

## I00489

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/player.lua)

Empty file. No dialogue inferred.

## I00476

**Proteri Amari** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Proteri_Amari.lua)

Empty file. No dialogue inferred.

## I00477

**Rasnil Sanusel** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Rasnil_Sanusel.lua)

NPC candidates 283103

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | ? #67408 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Rasnil_Sanusel.lua#L6) Tears, Rasnil's, Placing, bringing, happen, begin, clump, forms · request, gratitude, question • SummonItem ? #67409 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00484

**Scribe Gurru** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/Scribe_Gurru.lua)

NPC candidates 283052

**Inputs** · hail / issues

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| convert\_temp\_flag · - | — | [L6 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/Scribe_Gurru.lua#L6) Gurru, High, Priest, accomplish, anything, audience, friends, helped · directions · variable |
| convert\_temp\_flag · - | — | set\_data string.format("%s-%s", client:CharacterID(), flag\_name), "1" |
| convert\_temp\_flag · - | — | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/Scribe_Gurru.lua#L8) character, converted, permanent, temporary, flag |
| update\_sewers\_flag · 16 | sewers\_flag \< minimum\_flag | set\_data sewer\_flag\_key, tostring(minimum\_flag) |
| event\_say · 22 | e.message:findi("hail") | [L23 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/Scribe_Gurru.lua#L23) \[issues\] · Scribe, Gurru, High, Priest, discuss, bother, issues, petty, mind · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/Scribe_Gurru.lua#L23) issues |
| event\_say · 24>43 | e.message:findi("issues") → snplant == "T" | convert\_temp\_flag convert\_temp\_flag player, "god\_snplant", "the Purifying Plant" • update\_sewers\_flag update\_sewers\_flag char\_id, 1 |
| event\_say · 24>46 | e.message:findi("issues") → sncrematory == "T" and snplant == "1" | convert\_temp\_flag convert\_temp\_flag player, "god\_sncrematory", "the Crematory" • update\_sewers\_flag update\_sewers\_flag char\_id, 2 |
| event\_say · 24>49 | e.message:findi("issues") → snlair == "T" and sncrematory == "1" | convert\_temp\_flag convert\_temp\_flag player, "god\_snlair", "the Lair of Trapped Ones" • update\_sewers\_flag update\_sewers\_flag char\_id, 3 |
| event\_say · 24>52 | e.message:findi("issues") → snpool == "T" and snlair == "1" | convert\_temp\_flag convert\_temp\_flag player, "god\_snpool", "the Pool of Sludge" • update\_sewers\_flag update\_sewers\_flag char\_id, 4 |
| event\_say · 24>55 | e.message:findi("issues") → vxed == "T" and (snpool == "1" or has\_vxed\_access) | convert\_temp\_flag convert\_temp\_flag player, "god\_vxed", "Vxed" • set\_global "god\_tipt\_access", "1", 5, "F" |
| event\_say · 24>58 | e.message:findi("issues") → tipt == "T" and has\_tipt\_access | convert\_temp\_flag convert\_temp\_flag player, "god\_tipt", "Tipt" • set\_global "god\_kodtaz\_access", "1", 5, "F" |
| event\_say · 24>61 | e.message:findi("issues") → otherwise | [L62 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/Scribe_Gurru.lua#L62) Gurru, High, Priest, appreciate, completed, finish, people, though · gratitude |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00490

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'iip' |

## I00478

**Taiandao** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Taiandao.lua)

NPC candidates 283101

**Inputs** · hail / muramite killed whiahdi \| Soulwhisper \| 2

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Taiandao.lua#L6) talking, beaten, seen · question |
| event\_say · 8 | qglobals\["Soulwhisper"\] ~= nil and qglobals\["Soulwhisper"\] == "2" and e.message:findi("muramite killed whiahdi") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Taiandao.lua#L9) Viarglug, miserable, somewhere, forever, making, nearby · hunt • unique\_spawn Viarglug · 283158, 0, 0, -130, 82, -122.5, 360 |

## I00479

**Vasha Firaji** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Vasha_Firaji.lua)

NPC candidates 283136, 283061

**Inputs** · hail / help / revenge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4>5 | player:GetFaction(NPC) \<= 2 → ? #64011 | QuestReward ? #64012 · XP 10000 · coin 0c 0s 0g 0p • Faction Nihil #1761 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_say · 15>16 | player:GetFaction(NPC) \<= 2 → e.message:findi("hail") | [L17 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Vasha_Firaji.lua#L17) \[help\] · Making, intently, judging, stares, though, close |
| event\_say · 15>18 | player:GetFaction(NPC) \<= 2 → e.message:findi("help") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Vasha_Firaji.lua#L19) \[revenge\] · Shortly, Muramites, slaughtered, enslaved, revenge, elders, family |
| event\_say · 15>20 | player:GetFaction(NPC) \<= 2 → e.message:findi("revenge") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Vasha_Firaji.lua#L21) Aneuk, Overseer, creatures, possible, ordered, realize, deaths · request, conflict |
| event\_say · 23 | otherwise | [L24 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Vasha_Firaji.lua#L24) continues, pointedly, ignores |

## I00480

**Viarglug** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Viarglug.lua)

Empty file. No dialogue inferred.

## I00485

**Viarglug** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/Viarglug.lua)

Empty file. No dialogue inferred.

## I00481

**Zoner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523Zoner.lua)

NPC candidates 283155

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 10, x + 10, y - 10, y + 10 |

## I00482

**zoner vxed tipt** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/barindu/%2523zoner_vxed_tipt.lua)

NPC candidates 283164

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 25, x + 25, y - 25, y + 25 |

