# qinimi · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[281030](#i05739) · [281098](#i05740) · [a broken ritesdancer](#i05744) · [a chamber guardian](#i05745) · [a haunting earthsculptor](#i05746) · [a kyv heartpiercer](#i05747) · [a mastruq warfiend](#i05734) · [a noc havocblade](#i05735) · [a ra-tuk skullstriker](#i05736) · [a tired custodian](#i05748) · [an ikaav warmagus](#i05749) · [an ukun battlehound](#i05737) · [Besana the Gravedigger](#i05741) · [Councilman Sislono Nislan](#i05727) · [Councilman Tentric](#i05728) · [druid trap](#i05738) · [Kabeka Kret](#i05742) · [Mastruq Commander Gorlakt](#i05729) · [Pixtt Xictic Krvne](#i05743) · [player](#i05750) · [script init](#i05751) · [Spiritlord Body](#i05730) · [Spiritlord Mind](#i05731) · [Trigger Qinimi 1](#i05732) · [Trigger Qinimi 2](#i05733)

## I05739

**281030** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/281030.lua)

Empty file. No dialogue inferred.

## I05740

**281098** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/281098.lua)

Empty file. No dialogue inferred.

## I05744

**a broken ritesdancer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/a_broken_ritesdancer.lua)

NPC candidates 281040, 281055, 281058, 281107, 281078

**Inputs** · What about the rune fragments?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("What about the rune fragments?") → player:GetFaction(NPC) \<=2 | [L5 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/a_broken_ritesdancer.lua#L5) Taelosian, Whatever, defiantly, clothing, judgment, quickly, reaches • SummonItem ? #62867 |
| event\_say · 3>7 | e.message:findi("What about the rune fragments?") → otherwise | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/a_broken_ritesdancer.lua#L8) Taelosian, discretely, directly, physical, proceeds, appears · standing • SummonItem ? #62890 • SummonItem ? #62864 |
| event\_trade · 17 | ? #62891 | [L18 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/a_broken_ritesdancer.lua#L18) Taelosian, Whatever, defiantly, clothing, judgment, quickly, reaches • SummonItem ? #62867 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I05745

**a chamber guardian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/a_chamber_guardian.lua)

Empty file. No dialogue inferred.

## I05746

**a haunting earthsculptor** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/a_haunting_earthsculptor.lua)

Empty file. No dialogue inferred.

## I05747

**a kyv heartpiercer** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/a_kyv_heartpiercer.lua)

NPC candidates 281105, 281066, 281010, 281006, 281087, 281088, 281104

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 6 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 9 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 16>18 | e.timer == "casting" → roll \>= 50 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/a_kyv_heartpiercer.lua#L19) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 16>18>21 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>23 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>26 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>30 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>35 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>41 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I05734

**a mastruq warfiend** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/%2523a_mastruq_warfiend.lua)

Empty file. No dialogue inferred.

## I05735

**a noc havocblade** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/%2523a_noc_havocblade.lua)

Empty file. No dialogue inferred.

## I05736

**a ra-tuk skullstriker** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/%2523a_ra-tuk_skullstriker.lua)

Empty file. No dialogue inferred.

## I05748

**a tired custodian** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/a_tired_custodian.lua)

Empty file. No dialogue inferred.

## I05749

**an ikaav warmagus** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/an_ikaav_warmagus.lua)

Empty file. No dialogue inferred.

## I05737

**an ukun battlehound** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/%2523an_ukun_battlehound.lua)

Empty file. No dialogue inferred.

## I05741

**Besana the Gravedigger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/Besana_the_Gravedigger.lua)

Empty file. No dialogue inferred.

## I05727

**Councilman Sislono Nislan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/%2523Councilman_Sislono_Nislan.lua)

Empty file. No dialogue inferred.

## I05728

**Councilman Tentric** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/%2523Councilman_Tentric.lua)

Empty file. No dialogue inferred.

## I05738

**druid trap** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/%2523druid_trap.lua)

NPC candidates 281136

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 100, NPC.X + 100, NPC.Y - 100, NPC.Y + 100 |
| event\_enter · 6>8 | player:Class() == "Druid" → qglobals\["druid\_epic"\] == "10" and qglobals\["druid\_qin"\] == nil and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(281089) | spawn2 #Mastruq\_Commander\_Gorlakt · 281089, 0, 0, -886, -733, 27.2, 0 • spawn2 #Spiritlord\_Body · 281091, 0, 0, -873, -719.5, 28.5, 0 • spawn2 #Spiritlord\_Mind · 281090, 0, 0, -901, -719.5, 28.5, 0 • set\_timer "depop", 30\*60\*1000 • set\_global "druid\_qin", "1", 3, "H2" |
| event\_timer · 19 | e.timer=="depop" | stop\_timer "depop" • depop\_all 281089 • depop\_all 281091 • depop\_all 281090 |

## I05742

**Kabeka Kret** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/Kabeka_Kret.lua)

NPC candidates 281125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal #Trigger\_Qinimi\_2 · 281127, 1, 0 |
| event\_death\_complete · - | — | signal #Trigger\_Qinimi\_2 · 281127, 2, 5 |
| event\_combat · 7 | e.joined | set\_timer "casting", 20 \* 1000 |
| event\_combat · 9 | otherwise | stop\_timer "casting" |
| event\_spawn · - | — | set\_next\_hp\_event 5 |
| event\_hp · 19 | e.hp\_event == 5 | [L21 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/Kabeka_Kret.lua#L21) muscles, twitch, grins, power • CastSpell 4663, NPC.ID • set\_next\_inc\_hp\_event 5 |
| event\_hp · 23 | e.inc\_hp\_event == 5 | set\_next\_hp\_event 5 |
| event\_timer · 29>31 | e.timer == "casting" → roll \>= 50 | [L32 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/Kabeka_Kret.lua#L32) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 29>31>34 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished 4664, NPC.HateRandom |
| event\_timer · 29>31>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom |
| event\_timer · 29>31>39 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom |
| event\_timer · 29>31>43 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom |
| event\_timer · 29>31>48 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom |
| event\_timer · 29>31>54 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom |
| event\_timer · 29>31>61 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) \> 6 | CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom • CastedSpellFinished 4664, NPC.HateRandom |

## I05729

**Mastruq Commander Gorlakt** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/%2523Mastruq_Commander_Gorlakt.lua)

NPC candidates 281089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | set\_timer "mind", math.random(5,15) \* 1000 • set\_timer "body", math.random(5,20) \* 1000 |
| event\_combat · 8 | otherwise | stop\_timer "mind" • stop\_timer "body" |
| event\_timer · 15 | e.timer=="mind" | CastSpell 5808, NPC.Target.ID • set\_timer "mind", 30 \* 1000 |
| event\_timer · 18 | e.timer=="body" | CastSpell 5809, NPC.Target.ID • set\_timer "body", 45 \* 1000 |

## I05743

**Pixtt Xictic Krvne** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/Pixtt_Xictic_Krvne.lua)

Empty file. No dialogue inferred.

## I05750

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 2>4>5 | NPC:Class() == "Druid" and e.item.ID == 62870 → qglobals\["druid\_epic"\] == "10" → qglobals\["druid\_epic\_qin"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "druid\_epic\_qin", "1", 5, "F" |

## I05751

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'execution' |

## I05730

**Spiritlord Body** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/%2523Spiritlord_Body.lua)

NPC candidates 281091

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | set\_timer "body", math.random(5,20) \* 1000 |
| event\_combat · 7 | otherwise | stop\_timer "body" |
| event\_timer · 13 | e.timer=="body" | CastSpell 5809, NPC.Target.ID • set\_timer "body", 45 \* 1000 |

## I05731

**Spiritlord Mind** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/%2523Spiritlord_Mind.lua)

NPC candidates 281090

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | set\_timer "mind", math.random(5,15) \* 1000 |
| event\_combat · 7 | otherwise | stop\_timer "mind" |
| event\_timer · 13 | e.timer=="mind" | CastSpell 5808, NPC.Target.ID • set\_timer "mind", 30 \* 1000 |

## I05732

**Trigger Qinimi 1** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/%2523Trigger_Qinimi_1.lua)

Empty file. No dialogue inferred.

## I05733

**Trigger Qinimi 2** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/qinimi/%2523Trigger_Qinimi_2.lua)

Empty file. No dialogue inferred.

