# provinggrounds · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[an elite kyv hunter](#i05383) · [Lightning Warrior Spiritseeker](#i05374) · [Pashia Clouddancer](#i05375) · [player](#i05384) · [Projection of Arcana](#i05377) · [Projection of Body](#i05378) · [Projection of Mind](#i05379) · [Projection of Power](#i05380) · [Projection of Realms](#i05381) · [Projection of Tactics](#i05382) · [Stilled Lightning Warrior](#i05376)

## I05383

**an elite kyv hunter** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/an_elite_kyv_hunter.lua)

NPC candidates 316008, 316049, 316003, 316053, 316021, 316029

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 7 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 10 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 17>19 | e.timer == "casting" → roll \>= 50 | [L20 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/an_elite_kyv_hunter.lua#L20) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 17>19>22 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>24 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>27 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>31 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>36 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 17>19>42 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I05374

**Lightning Warrior Spiritseeker** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/%2523Lightning_Warrior_Spiritseeker.lua)

NPC candidates 316073

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/%2523Lightning_Warrior_Spiritseeker.lua#L3) Norrathian, meddlesome, desperate, animates, presence, attacks • spawn2 #a\_lightning\_warrior\_spiritsapper · 316074, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • spawn2 #a\_lightning\_warrior\_spiritsapper · 316074, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_combat · 6 | otherwise | set\_timer "depop", 15\*60\*1000 |
| event\_timer · 12 | e.timer=="depop" | stop\_timer "depop" • depop\_all 316074 • depop |

## I05375

**Pashia Clouddancer** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/%2523Pashia_Clouddancer.lua)

NPC candidates 316043

**Inputs** · hail / note / duram wants you to come home / follow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8>9 | player:HasItem(69956) → e.message:findi("hail") → arrived | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/%2523Pashia_Clouddancer.lua#L10) \[note\] · gratitude, brother, explain, horrors, friend · request, directions, gratitude · variable • [L10 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/%2523Pashia_Clouddancer.lua#L10) note |
| event\_say · 7>8>11 | player:HasItem(69956) → e.message:findi("hail") → otherwise | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/%2523Pashia_Clouddancer.lua#L12) Uuugh |
| event\_say · 7>14 | player:HasItem(69956) → e.message:findi("note") and arrived | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/%2523Pashia_Clouddancer.lua#L15) note · gratitude • SummonItem ? #69973 • depop\_with\_timer |
| event\_say · 7>18 | player:HasItem(69956) → e.message:findi("duram wants you to come home") and not following | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/%2523Pashia_Clouddancer.lua#L19) Duram, Unbelievable, Defeat, anywhere, earlier, knocked, thought, didn't · request, hunt, standing, question • spawn2 #Diad\_the\_Devourer · 316075, 0, 0, -1919, -756.75, -309.8, 248 |
| event\_say · 7>21 | player:HasItem(69956) → e.message:findi("follow") and player.ID==event\_starter.ID | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/%2523Pashia_Clouddancer.lua#L22) let's • follow event\_starter.ID • set\_timer "check\_dist", 1000 • set\_timer "depop", 30\*60\*1000 |
| event\_trade · 39>40 | player:HasItem(69956) → ? #69974 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/%2523Pashia_Clouddancer.lua#L41) \[follow\] · brought, follow, heroic, ready, sword · gratitude · variable • [L41 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/%2523Pashia_Clouddancer.lua#L41) follow |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 49>51 | e.timer=="check\_dist" → NPC:CalculateDistance(-135.5, -5682.7, -306.1) \<=50 | stop\_timer "check\_dist" • MoveTo NPC.X, NPC.Y, NPC.Z, NPC.Heading, true |
| event\_timer · 49>60 | e.timer=="check\_dist" → NPC:CalculateDistance(event\_starter.X,event\_starter.Y,event\_starter.Z) \>200 | MoveTo NPC.X, NPC.Y, NPC.Z, NPC.Heading, true |
| event\_timer · 49>65 | e.timer=="check\_dist" → NPC:CalculateDistance(event\_starter.X,event\_starter.Y,event\_starter.Z) \<=200 and not arrived | follow event\_starter.ID |
| event\_timer · 70 | e.timer=="depop" | depop\_with\_timer |

## I05384

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 26>28>29 | e.item.ID == 56011 and e.corpse.NPCTypeID == 316031 → qglobals\["cleric20"\] ~= nil and qglobals\["cleric20"\] \>= "2" and NPC:HasItem(56016) → qglobals\["cleric20\_mpg\_chest"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "cleric20\_mpg\_chest", "1", 5, "F" |
| event\_loot · 37>39>40 | e.item.ID == 15825 and e.corpse.NPCTypeID == 316034 → qglobals\["wiz\_epic20"\] ~= nil and qglobals\["wiz\_epic20"\] == "2" → qglobals\["wiz20\_mpg\_chest"\] == nil | spawn2 a\_chest · 893, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "wiz20\_mpg\_chest", "1", 5, "F" |

## I05377

**Projection of Arcana** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Arcana.lua)

NPC candidates 316041

**Inputs** · hail / small / large / efficiency / specialization

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Arcana.lua#L10) Proving, Grounds, Mastery, Efficiency |
| file · - | — | [L18 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Arcana.lua#L18) Proving, Grounds, Mastery, Specialization |
| event\_say · 27 | e.message:findi("hail") | [L28 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Arcana.lua#L28) \[small-scale  /  large-scale  /  Efficiency  /  Specialization\] · Projection, Arcana, Halt, Whosoever, Efficiency, Specialization, consequence, large-scale, participate, small-scale, approaches · greeting, conflict, question · variable • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Arcana.lua#L28) small-scale • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Arcana.lua#L28) large-scale • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Arcana.lua#L28) Efficiency • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Arcana.lua#L28) Specialization |
| event\_say · 29 | e.message:findi('small') | [L30 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Arcana.lua#L30) Projection, Arcana, Every, Violators, participants, guidelines, negotiable, carefully, destroyed |
| event\_say · 31 | e.message:findi("large") | [L32 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Arcana.lua#L32) Projection, Arcana, Every, Violators, participants, completing, fifty-four, guidelines, negotiable |
| event\_say · 33 | e.message:findi("efficiency") | [L34 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Arcana.lua#L34) Projection, Arcana, While, opportunity, opposition, victorious, admirable, condition · hunt, standing |
| event\_say · 40 | e.message:findi("specialization") | [L41 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Arcana.lua#L41) Projection, Arcana, opportunity, companions, abilities, effective, otherwise |

## I05378

**Projection of Body** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Body.lua)

NPC candidates 316040

**Inputs** · hail / weaponry / endurance / small / large

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Body.lua#L10) Proving, Grounds, Mastery, Weaponry |
| file · - | — | [L18 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Body.lua#L18) Proving, Grounds, Mastery, Endurance |
| event\_say · 27 | e.message:findi("hail") | [L28 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Body.lua#L28) \[small-scale  /  large-scale  /  Weaponry  /  Endurance\] · Projection, Body, Halt, Whosoever, Weaponry, Endurance, consequence, large-scale, participate, small-scale, approaches · greeting, conflict, question · variable • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Body.lua#L28) small-scale • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Body.lua#L28) large-scale • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Body.lua#L28) Weaponry • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Body.lua#L28) Endurance |
| event\_say · 29 | e.message:findi("weaponry") | [L30 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Body.lua#L30) Projection, Body, Mastery, alternative, flexibility, opportunity, proficiency, understand |
| event\_say · 36 | e.message:findi("endurance") | [L37 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Body.lua#L37) Projection, Body, inpenetrable, opportunity, engagement, opposition, attrition |
| event\_say · 43 | e.message:findi('small') | [L44 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Body.lua#L44) Projection, Body, Every, Violators, participants, guidelines, negotiable, carefully, destroyed |
| event\_say · 45 | e.message:findi("large") | [L46 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Body.lua#L46) Projection, Body, Every, Violators, participants, completing, fifty-four, guidelines, negotiable |

## I05379

**Projection of Mind** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Mind.lua)

NPC candidates 316039

**Inputs** · hail / fear / hatred / small / large

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L9 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Mind.lua#L9) Proving, Grounds, Mastery, Fear |
| file · - | — | [L17 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Mind.lua#L17) Proving, Grounds, Mastery, Hatred |
| event\_say · 26 | e.message:findi("hail") | [L27 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Mind.lua#L27) \[small-scale  /  large-scale  /  Fear  /  Hatred\] · Projection, Mind, Halt, Whosoever, Fear, Hatred, consequence, large-scale, participate, small-scale, approaches · greeting, conflict, question · variable • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Mind.lua#L27) small-scale • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Mind.lua#L27) large-scale • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Mind.lua#L27) Fear • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Mind.lua#L27) Hatred |
| event\_say · 28 | e.message:findi("fear") | [L29 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Mind.lua#L29) Projection, Mind, Fear, opportunity, defeated, opponent, weakness, ability · hunt |
| event\_say · 35 | e.message:findi("hatred") | [L36 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Mind.lua#L36) Projection, Mind, Anger, Invoking, controllable, opportunity, predictable, advantage, correctly · question |
| event\_say · 42 | e.message:findi('small') | [L43 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Mind.lua#L43) Projection, Mind, Every, Violators, participants, guidelines, negotiable, carefully, destroyed |
| event\_say · 44 | e.message:findi("large") | [L45 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Mind.lua#L45) Projection, Mind, Every, Violators, participants, completing, fifty-four, guidelines, negotiable |

## I05380

**Projection of Power** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Power.lua)

NPC candidates 316036

**Inputs** · hail / destruction / corruption / small / large

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Power.lua#L10) Proving, Grounds, Mastery, Destruction |
| file · - | — | [L18 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Power.lua#L18) Proving, Grounds, Mastery, Corruption |
| event\_say · 28 | e.message:findi("hail") | [L29 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Power.lua#L29) \[small-scale  /  large-scale  /  Destruction  /  Corruption\] · Projection, Power, Halt, Whosoever, Destruction, Corruption, consequence, large-scale, participate, small-scale, approaches · greeting, conflict, question · variable • [L29 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Power.lua#L29) small-scale • [L29 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Power.lua#L29) large-scale • [L29 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Power.lua#L29) Destruction • [L29 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Power.lua#L29) Corruption |
| event\_say · 30 | e.message:findi("destruction") | [L31 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Power.lua#L31) Projection, Power, devastation, opportunity, annihilate, capability, impunity · hunt, question |
| event\_say · 37 | e.message:findi("corruption") | [L38 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Power.lua#L38) Projection, Power, Prepare, Mastery, Corruption, challenge, character, greatest, strength, yourself · question |
| event\_say · 44 | e.message:findi('small') | [L45 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Power.lua#L45) Projection, Power, Every, Violators, participants, guidelines, negotiable, carefully, destroyed |
| event\_say · 46 | e.message:findi("large") | [L47 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Power.lua#L47) Projection, Power, Every, Violators, participants, completing, fifty-four, guidelines, negotiable |

## I05381

**Projection of Realms** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Realms.lua)

NPC candidates 316037

**Inputs** · hail / ingenuity / adaptation / small / large

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L10 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Realms.lua#L10) Proving, Grounds, Mastery, Ingenuity |
| file · - | — | [L18 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Realms.lua#L18) Proving, Grounds, Mastery, Adaptation |
| event\_say · 27 | e.message:findi("hail") | [L28 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Realms.lua#L28) \[small-scale  /  large-scale  /  Ingenuity  /  Adaptation\] · Projection, Realms, Halt, Whosoever, Ingenuity, Adaptation, consequence, large-scale, participate, small-scale, approaches · greeting, conflict, question · variable • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Realms.lua#L28) small-scale • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Realms.lua#L28) large-scale • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Realms.lua#L28) Ingenuity • [L28 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Realms.lua#L28) Adaptation |
| event\_say · 29 | e.message:findi("ingenuity") | [L30 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Realms.lua#L30) Projection, Realms, insurmountable, opportunity, unbeatable, weaknesses, adversary · hunt, question |
| event\_say · 36 | e.message:findi("adaptation") | [L37 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Realms.lua#L37) Projection, Realms, unpredictable, adversities, environment, opportunity, strategy · question |
| event\_say · 43 | e.message:findi('small') | [L44 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Realms.lua#L44) Projection, Realms, Every, Violators, participants, guidelines, negotiable, carefully, destroyed |
| event\_say · 45 | e.message:findi("large") | [L46 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Realms.lua#L46) Projection, Tactics, Every, Violators, participants, completing, fifty-four, guidelines, negotiable |

## I05382

**Projection of Tactics** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Tactics.lua)

NPC candidates 316038

**Inputs** · hail / Subversion / Foresight / small / large

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L9 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Tactics.lua#L9) Proving, Grounds, Mastery, Subversion |
| file · - | — | [L17 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Tactics.lua#L17) Proving, Grounds, Mastery, Foresight |
| event\_say · 26 | e.message:findi("hail") | [L27 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Tactics.lua#L27) \[small-scale  /  large-scale  /  Subversion  /  Foresight\] · Projection, Tactics, Halt, Whosoever, Subversion, Foresight, consequence, large-scale, participate, small-scale, approaches · greeting, conflict, question · variable • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Tactics.lua#L27) small-scale • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Tactics.lua#L27) large-scale • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Tactics.lua#L27) Subversion • [L27 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Tactics.lua#L27) Foresight |
| event\_say · 28 | e.message:findi("Subversion") | [L29 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Tactics.lua#L29) Projection, Tactics, Knowing, Wealth, battlefield, opportunity, unsheathing, overthrown, subversion |
| event\_say · 35 | e.message:findi("Foresight") | [L36 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Tactics.lua#L36) Projection, Tactics, Perception, split-second, battlefield, opportunity, reactions, decisive · conflict, question |
| event\_say · 42 | e.message:findi('small') | [L43 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Tactics.lua#L43) Projection, Tactics, Every, Violators, participants, guidelines, negotiable, carefully, destroyed |
| event\_say · 44 | e.message:findi("large") | [L45 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/Projection_of_Tactics.lua#L45) Projection, Tactics, Every, Violators, participants, completing, fifty-four, guidelines, negotiable |

## I05376

**Stilled Lightning Warrior** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/provinggrounds/%2523Stilled_Lightning_Warrior.lua)

NPC candidates 316042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 11 | qglobals\["shaman\_epic"\] == "11" and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(316073) | spawn2 #Lightning\_Warrior\_Spiritseeker · 316073, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

