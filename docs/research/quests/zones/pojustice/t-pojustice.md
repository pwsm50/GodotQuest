# Plane of Justice · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#t02975) · [](#t02976) · [a forgotten spirit](#t02977) · [A violet rose](#t02911) · [Agent of The Tribunal](#t02912) · [Al-Corisalm](#t02913) · [Alkus McNeeson](#t02914) · [Aneya Mallar](#t02915) · [Archpriest Del-Maque](#t02916) · [Baxo Numbalin](#t02917) · [Bimlee Mellswar](#t02918) · [Brugga](#t02919) · [BurningTrial](#t02978) · [Captain Nyra](#t02920) · [Drazl](#t02921) · [Dremekal](#t02922) · [Dumann the Quick](#t02923) · [Elzabetha Ianthe](#t02924) · [Evia N-Cizai](#t02925) · [ExecutionTrial](#t02979) · [Exiled Officer of Marr](#t02926) · [Exiled Soldier of Marr](#t02927) · [Exiled Trooper of Marr](#t02928) · [Genni Dulzane](#t02929) · [Golikan](#t02930) · [Grum](#t02931) · [Guardian Ionew](#t02932) · [Gubkuk](#t02933) · [HangingTrial](#t02980) · [High Shaman Dannal](#t02934) · [Iyalinaoukh](#t02935) · [Jacosh Steldenn](#t02909) · [Jhyric Kan Voth](#t02936) · [Kimry Joolimel](#t02937) · [Klaren Dunn](#t02938) · [Kuraal Nem Azmih](#t02939) · [LashingTrial](#t02981) · [Lasiya](#t02940) · [Librarian Rushal](#t02941) · [Master Vhezar](#t02942) · [Mavuin](#t02910) · [Moobik](#t02943) · [Mublok](#t02944) · [Nemli](#t02945) · [Norlta Zamish](#t02946) · [player](#t02984) · [Priest of Tumagal](#t02947) · [Quillon](#t02948) · [Ra-Silyas](#t02949) · [Rhionn Leafsblade](#t02950) · [Royal Guardian Finro](#t02951) · [script init](#t02985) · [Shaldyn Thunderhoof](#t02952) · [Shera Banneth](#t02953) · [Sheyna D-Leen](#t02954) · [Sister Tomyn](#t02955) · [Sralm Noramir](#t02956) · [StoningTrial](#t02982) · [Tamsin](#t02957) · [Tamyna Willowsong](#t02958) · [The Seventh Hammer](#t02959) · [The Tribunal](#t02960) · [Thrak Riftwing](#t02961) · [tormented wraith](#t02986) · [TortureTrial](#t02983) · [Trader Sha-Deno](#t02962) · [Trazin D-Feyl](#t02963) · [Trisha Pettals](#t02964) · [Vulur Stonehold](#t02965) · [Welas Hollander](#t02966) · [wraith of agony](#t02987) · [Wraith of Domagr](#t02967) · [Wurgoz](#t02968) · [Yalaki](#t02969) · [Yventa Va-Ssula](#t02970) · [Zadyr Moralin](#t02971) · [Zakis Var Sl-tad](#t02972) · [Zayenaekk](#t02973) · [Zenoux](#t02974)

## T02975

**** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/_.lua)

NPC candidates 201518

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 zone\_emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/_.lua#L2) Tribunal, defendants, pronounced, unnatural, justice, lacking |
| event\_spawn · - | — | depop\_with\_timer |

## T02976

**** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/__.lua)

NPC candidates 201033

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/__.lua#L2) banshees, shrill, croon, fills, room |
| event\_combat · 3 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(201287) | spawn2 wraith\_of\_retribution · 201287, 0, 0, 223, -494, -26, 0 |
| event\_combat · - | — | depop\_with\_timer |

## T02977

**a forgotten spirit** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/a_forgotten_spirit.lua)

NPC candidates 201133

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("") | [L8 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/a_forgotten_spirit.lua#L8) reason, can't |

## T02911

**A violet rose** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/A_violet_rose.lua)

NPC candidates 201195

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/A_violet_rose.lua#L2) explodes, suddenly, whisper, closer, middle |
| event\_combat · - | — | spawn2 Wraith\_of\_Domagr · 201517, 0, 0, 116, -308, -0.259, 33 |
| event\_combat · - | — | spawn2 Wraith\_of\_Domagr · 201517, 0, 0, 107, -274, -0.259, 81 |
| event\_combat · - | — | spawn2 Wraith\_of\_Domagr · 201517, 0, 0, 158, -274, -0.259, 164 |
| event\_combat · - | — | spawn2 Wraith\_of\_Domagr · 201517, 0, 0, 164, -306, -0.259, 213 |
| event\_combat · - | — | depop\_with\_timer |

## T02912

**Agent of The Tribunal** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Agent_of_The_Tribunal.lua)

NPC candidates 201075

**Inputs** · hail / return

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Agent_of_The_Tribunal.lua#L8) \[return\] · return, ready · request, question |
| event\_say · 10>11 | e.message:findi("return") → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(CONTROLLER\_IDS\[trialNum\]) | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Agent_of_The_Tribunal.lua#L12) underway, trial, wait |
| event\_say · 10>13 | e.message:findi("return") → otherwise | MovePC 201, 473, 685, 10, 0 |

## T02913

**Al-Corisalm** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Al-Corisalm.lua)

NPC candidates 201419

**Inputs** · Hail / escaped / tell / audience / plight / agree / location / natural powers / undoing / chaos

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Al-Corisalm.lua#L9) \[escaped\] · Hah, Steldenn, disembodied, cell-floor, chuckles, delight, escaped · question · variable |
| event\_say · 7>10 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("escaped") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Al-Corisalm.lua#L11) \[tell\] · Corisalm, particularly, opportunity, detailed, anxious, forever · standing |
| event\_say · 7>12 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("tell") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Al-Corisalm.lua#L13) \[audience\] · Advisor, Corisalm, Erud, Whether, theologian, collector, audience, renowned, sorcerer |
| event\_say · 7>14 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("audience") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Al-Corisalm.lua#L15) \[plight\] · Corisalm, accountable, responsible, mountains, nurtures, imagine · question |
| event\_say · 7>16 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("plight") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Al-Corisalm.lua#L17) \[agree\] · Being, Low, Men, Wide, Sea, conclusions, information, quantity, veracity, collect · request |
| event\_say · 7>18 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("agree") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Al-Corisalm.lua#L19) \[location\] · Erud, Corisalm, construction, requirements, al'corisalm, consulting, foundation · request |
| event\_say · 7>20 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("location") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Al-Corisalm.lua#L21) \[natural powers\] · Erud's, Low, Men, purification, surroundings, disembodied, inventions, pin-point |
| event\_say · 7>22 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("natural powers") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Al-Corisalm.lua#L23) \[undoing\] · Geomancers, Druids, Low, Men, Yet, Erud, Shadalis, Dark, Ones, Believing, geomancer's, information, motivation, collected |
| event\_say · 7>24 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("undoing") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Al-Corisalm.lua#L25) \[chaos\] · Corisalm, Erud, Dark, Ones, construction, throughout, according, believing, existence · standing |
| event\_say · 7>26 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("chaos") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Al-Corisalm.lua#L27) Erud, Low, Men, Tribunal, Judges, Which, Always, Been, responsibility, apportioned, banished, describe, settled |
| event\_say · 29 | otherwise | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Al-Corisalm.lua#L30) understand, appear |

## T02914

**Alkus McNeeson** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Alkus_McNeeson.lua)

NPC candidates 201347

**Inputs** · hail / they / punishment / killers / shadows / what did you do / protect / location

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Alkus_McNeeson.lua#L3) \[they\] · clothing, produces, dagger, scowls, folds · question |
| event\_say · 4 | e.message:findi("they") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Alkus_McNeeson.lua#L5) \[punishment\] · Don't, punishment, killers, death, ended, means · conflict, question |
| event\_say · 6 | e.message:findi("punishment") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Alkus_McNeeson.lua#L7) \[killers\] · Hmm, killers, judges, warily |
| event\_say · 8 | e.message:findi("killers") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Alkus_McNeeson.lua#L9) \[shadows\] · Norrath, reasons, secrecy, shadows, bound, honor |
| event\_say · 10 | e.message:findi("shadows") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Alkus_McNeeson.lua#L11) \[what I did\] · Eternal, Slumber, assassin, failure, granted, release, circle · conflict |
| event\_say · 12 | e.message:findi("what did you do") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Alkus_McNeeson.lua#L13) \[protect\] · afterworld, assignment, successful, ascension, protected · conflict |
| event\_say · 14 | e.message:findi("protect") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Alkus_McNeeson.lua#L15) \[location\] · Instead, infuriated, betrayal, location, example, killing · conflict |
| event\_say · 16 | e.message:findi("location") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Alkus_McNeeson.lua#L17) eternity, perceive, remember, council, decided · conflict |

## T02915

**Aneya Mallar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Aneya_Mallar.lua)

NPC candidates 201291

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Aneya_Mallar.lua#L7) respond, glares |

## T02916

**Archpriest Del-Maque** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Archpriest_Del-Maque.lua)

NPC candidates 201333

**Inputs** · Hail / understand / Mistress / eyes / found out

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 17 and player:GetLanguageSkill(17) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Archpriest_Del-Maque.lua#L9) \[understand\] · Hmmm, expression, understand, followers, weakness, ancient · request |
| event\_say · 7>10 | e.language == 17 and player:GetLanguageSkill(17) \>= 100 → e.message:findi("understand") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Archpriest_Del-Maque.lua#L11) \[Mistress\] · Tis, Even, Mistress, nourishment, vermin-feed, malicious, yellowing, bringing · question |
| event\_say · 7>12 | e.language == 17 and player:GetLanguageSkill(17) \>= 100 → e.message:findi("Mistress") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Archpriest_Del-Maque.lua#L13) \[eyes\] · Fool, Trying, Nothing, Del, Maque, arrogance, sniggers, crystal, herself, reveals · conflict |
| event\_say · 7>14 | e.language == 17 and player:GetLanguageSkill(17) \>= 100 → e.message:findi("eyes") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Archpriest_Del-Maque.lua#L15) \[found out\] · Try, Lavastorm, Mountains, King, everywhere, amusement, couldn't, suddenly, advance |
| event\_say · 7>16 | e.language == 17 and player:GetLanguageSkill(17) \>= 100 → e.message:findi("found out") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Archpriest_Del-Maque.lua#L17) Guess, Tis, Del, Maque, Poor, Najena, reasonable, treachery, crushing, downfall, replaces · question |
| event\_say · 19 | otherwise | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Archpriest_Del-Maque.lua#L20) understand, appear |

## T02917

**Baxo Numbalin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Baxo_Numbalin.lua)

NPC candidates 201282

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Baxo_Numbalin.lua#L8) unfathomable, unvarnished, apparent, deadened, boredom · standing |

## T02918

**Bimlee Mellswar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Bimlee_Mellswar.lua)

NPC candidates 201387

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Bimlee_Mellswar.lua#L7) respond, glares |

## T02919

**Brugga** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Brugga.lua)

NPC candidates 201364

**Inputs** · Hail / rare disease

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3>4 | e.language == 19 and player:GetLanguageSkill(19) \>= 100 → player:GetFaction(NPC) \< 5 → e.message:findi("Hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Brugga.lua#L5) Ragh, Indigo, Gharol, Paid, maliciously, treachery, against, bowels, hatred |
| event\_say · 2>3>6 | e.language == 19 and player:GetLanguageSkill(19) \>= 100 → player:GetFaction(NPC) \< 5 → e.message:findi("rare disease") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Brugga.lua#L7) Brugga, disease, killing, someone, matter, saving · request, question |
| event\_say · 2>9 | e.language == 19 and player:GetLanguageSkill(19) \>= 100 → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Brugga.lua#L10) deal, wont |
| event\_say · 12 | otherwise | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Brugga.lua#L13) understand, appear |
| event\_trade · 20 | player:GetFaction(NPC) \< 5 and Purified Bubonian Bile #29302 | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Brugga.lua#L21) Hmm, Brugga, Terror, Matriarch, Nettling, Wraith, crawlerpoison, stronger, already, nothing, someone • QuestReward Purified Bubonian Bile #29302 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 23 | player:GetFaction(NPC) \< 5 and Mechanical Clockwork Venom #29297 + Terror Matriarch Venom Sack #29298 + Nettling Wraith Stinger #29299 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Brugga.lua#L24) Brugga, finished, gestures, objects, strange, talking · request • QuestReward Vial of Opaque Fluid #29295 · XP 100000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02978

**BurningTrial** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/BurningTrial.lua)

NPC candidates 201510, 201486

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ControllerSpawn · - | — | set\_timer "wave", 26000 |
| ControllerSpawn · - | — | set\_timer "flame", 28000 |
| ControllerSpawn · - | — | spawn2 The\_flame · THE\_FLAME\_TYPE, 0, 0, 880, -727, 55.753, 0 |
| ControllerTimer · 38>41 | e.timer == "wave" → wave == 4 | stop\_timer "wave" |
| ControllerTimer · 38>43 | e.timer == "wave" → otherwise | set\_timer "wave", WAVE\_TIMER |
| ControllerTimer · 38 | e.timer == "wave" | SpawnWave SpawnWave |
| ControllerTimer · 48>49 | e.timer == "flame" → spell == 1 | CastSpell 1281, NPC.ID |
| ControllerTimer · 48>52 | e.timer == "flame" → otherwise | CastSpell 1131, NPC.ID |
| SpawnWave · 85 | spawns\[i\] | spawn2 spawns\[i\], 0, 0, WAVE\_SPAWN\_COORDS\[i\].x, WAVE\_SPAWN\_COORDS\[i\].y, 56, 0 • MoveTo 880, -730, 56.37, -1, true |
| MobSpawn · - | — | set\_timer "depop", 60000 |
| MobTimer · 97 | wave \> 0 | TrialFail TrialFail |
| MobTimer · - | — | depop |
| MobDeath · 114 | wave == 4 and killed \>= 16 | unique\_spawn #Punisher\_of\_Flame · BOSS\_TYPE, 0, 0, 885, -725, 58.251, 0 |
| WaypointArrive · - | — | CastSpell 3610, NPC.ID |
| WaypointArrive · - | — | [L121 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/BurningTrial.lua#L121) Flames, burst, forth, stake |
| BossDeath · - | — | signal The\_Tribunal · TRIBUNAL\_TYPE, 12 |
| BossDeath · - | — | depop\_all CONTROLLER\_TYPE |
| BossDeath · - | — | depop\_all THE\_FLAME\_TYPE |
| TrialFail · - | — | signal The\_Tribunal · TRIBUNAL\_TYPE, 6 |
| TrialFail · - | — | depop\_all CONTROLLER\_TYPE |
| TrialFail · - | — | depop\_all THE\_FLAME\_TYPE |
| event\_encounter\_load · - | — | register\_npc\_event "BurningTrial" Event.spawn CONTROLLER\_TYPE ControllerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "BurningTrial" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "BurningTrial" Event.death BOSS\_TYPE BossDeath |
| event\_encounter\_load · - | — | register\_npc\_event "BurningTrial" Event.spawn id MobSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "BurningTrial" Event.timer id MobTimer |
| event\_encounter\_load · - | — | register\_npc\_event "BurningTrial" Event.combat id MobCombat |
| event\_encounter\_load · 150 | id ~= BOSS\_TYPE | register\_npc\_event "BurningTrial" Event.death id MobDeath • register\_npc\_event "BurningTrial" Event.waypoint\_arrive id WaypointArrive |

## T02920

**Captain Nyra** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Captain_Nyra.lua)

NPC candidates 201350

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Captain_Nyra.lua#L8) Move, Stay, resurrected, interests, prisoners, seemingly, deadened · variable |

## T02921

**Drazl** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Drazl.lua)

NPC candidates 201304

**Inputs** · Hail / Those days / revolution / wheels / resource

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 13 and player:GetLanguageSkill(13) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Drazl.lua#L9) \[Those days\] · Drazl, ventured, wouldn't, badness, afraid, assure · variable |
| event\_say · 7>10 | e.language == 13 and player:GetLanguageSkill(13) \>= 100 → e.message:findi("Those days") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Drazl.lua#L11) \[revolution\] · King, Though, Soon, comfortably, revolution, guarantee, blindly, captive |
| event\_say · 7>12 | e.language == 13 and player:GetLanguageSkill(13) \>= 100 → e.message:findi("revolution") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Drazl.lua#L13) \[wheels\] · Fool, None, King, Dergzl, revolutions, overthrew, position, blindly, feeling · conflict |
| event\_say · 7>14 | e.language == 13 and player:GetLanguageSkill(13) \>= 100 → e.message:findi("wheels") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Drazl.lua#L15) \[resource\] · suffocating, absolute, resource, subjects, amongst |
| event\_say · 7>16 | e.language == 13 and player:GetLanguageSkill(13) \>= 100 → e.message:findi("resource") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Drazl.lua#L17) Dergzl, Instead, Merely, Lead, Guk, disappointed, colleagues, punishment, ancestors, bargains · hunt |
| event\_say · 19 | otherwise | [L20 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Drazl.lua#L20) understand, appear |

## T02922

**Dremekal** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Dremekal.lua)

NPC candidates 201306

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Dremekal.lua#L7) Tribunal, Begone, Seek, disgustingly, camaraderie, convictions, recognition, yourselves · directions, standing, question |

## T02923

**Dumann the Quick** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Dumann_the_Quick.lua)

NPC candidates 201210

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Dumann_the_Quick.lua#L8) Justice, Hah, Specially, imbecile, crosses, distant, rancid, ain't · conflict, question |

## T02924

**Elzabetha Ianthe** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Elzabetha_Ianthe.lua)

NPC candidates 201353

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Elzabetha_Ianthe.lua#L8) Tribunal, Tribunal's, capabilities, unfathomably, confinement, punishment, committed · warning · variable |

## T02925

**Evia N-Cizai** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Evia_N-Cizai.lua)

NPC candidates 201307

**Inputs** · Hail / Dark Paths / Perronium

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Evia_N-Cizai.lua#L9) \[Dark Paths\] · Though, Age, Dark, Paths, continue, heritage, interred, darkest, despoil |
| event\_say · 7>10 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("Dark Paths") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Evia_N-Cizai.lua#L11) \[Perronium\] · Perronium, unadulterated, slaughter, families, animals, foolish · conflict · variable |
| event\_say · 7>12 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("Perronium") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Evia_N-Cizai.lua#L13) regards, malice, grins |
| event\_say · 15 | otherwise | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Evia_N-Cizai.lua#L16) understand, appear |

## T02979

**ExecutionTrial** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/ExecutionTrial.lua)

NPC candidates 201511, 201501, 201485, 201500

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ControllerSpawn · - | — | set\_timer "wave", 26000 |
| ControllerSpawn · - | — | spawn2 a\_sentenced\_prisoner · PRISONER\_TYPE, 0, 0, 171, -1167, 81.6, 0 |
| ControllerTimer · 47>51 | e.timer == "wave" → wave == 4 | stop\_timer "wave" |
| ControllerTimer · 47>53 | e.timer == "wave" → otherwise | set\_timer "wave", WAVE\_TIMER |
| ControllerTimer · 47 | e.timer == "wave" | set\_timer "executioner", 60000 • SpawnWave SpawnWave |
| ControllerTimer · 59 | e.timer == "executioner" | stop\_timer "executioner" |
| ControllerTimer · 59>61 | e.timer == "executioner" → executioner and prisoner | [L62 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/ExecutionTrial.lua#L62) See source • CastSpell 982, prisoner.ID |
| ControllerTimer · 66 | e.timer == "prisoner" | stop\_timer "prisoner" |
| ControllerTimer · 66>68 | e.timer == "prisoner" → prisoner | [L69 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/ExecutionTrial.lua#L69) nothing, bows, head, says |
| ControllerTimer · 72 | e.timer == "fail" | stop\_timer "fail" • TrialFail TrialFail |
| SpawnWave · - | — | spawn2 t, 0, 0, coords.x, coords.y, 75, 128 |
| SpawnWave · 103 | not executioner | spawn2 an\_executioner · EXECUTIONER\_TYPE, 42, 0, 265, -1051, 75, 192 |
| SpawnWave · - | — | set\_timer "executioner", 40000, controller |
| MobDeath · 116 | killed \< 4 | set\_timer "executioner", 34000, controller • stop\_timer "prisoner", controller |
| MobDeath · 124>125 | otherwise → executioner | Depop |
| MobDeath · 124 | otherwise | stop\_timer "executioner", controller |
| MobDeath · 124>130 | otherwise → wave == 4 | depop\_all PRISONER\_TYPE • spawn2 #Prime\_Executioner\_Vathoch · BOSS\_TYPE, 0, 0, 195, -1157, 82, 0 |
| WaypointArrive · 139 | e.wp == 3 | [L141 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/ExecutionTrial.lua#L141) sentence, carried, intones, final, words · question • set\_timer "prisoner", 3500, controller |
| BossDeath · - | — | signal The\_Tribunal · TRIBUNAL\_TYPE, 8 |
| BossDeath · - | — | depop\_all CONTROLLER\_TYPE |
| PrisonerDeath · - | — | set\_timer "fail", 2500, controller |
| PrisonerDeath · - | — | [L154 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/ExecutionTrial.lua#L154) prisoners, crumples, failed, ground, body |
| TrialFail · - | — | signal The\_Tribunal · TRIBUNAL\_TYPE, 2 |
| TrialFail · - | — | depop\_all PRISONER\_TYPE |
| TrialFail · - | — | depop\_all EXECUTIONER\_TYPE |
| TrialFail · - | — | depop\_all CONTROLLER\_TYPE |
| MobSpawn · - | — | set\_timer "depop", 60000 |
| MobTimer · 172 | wave \> 0 | TrialFail TrialFail |
| MobTimer · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "ExecutionTrial" Event.spawn CONTROLLER\_TYPE ControllerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ExecutionTrial" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ExecutionTrial" Event.waypoint\_arrive EXECUTIONER\_TYPE WaypointArrive |
| event\_encounter\_load · - | — | register\_npc\_event "ExecutionTrial" Event.death BOSS\_TYPE BossDeath |
| event\_encounter\_load · - | — | register\_npc\_event "ExecutionTrial" Event.death\_complete PRISONER\_TYPE PrisonerDeath |
| event\_encounter\_load · - | — | register\_npc\_event "ExecutionTrial" Event.spawn id MobSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "ExecutionTrial" Event.timer id MobTimer |
| event\_encounter\_load · - | — | register\_npc\_event "ExecutionTrial" Event.combat id MobCombat |
| event\_encounter\_load · 201 | id ~= BOSS\_TYPE | register\_npc\_event "ExecutionTrial" Event.death id MobDeath |

## T02926

**Exiled Officer of Marr** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Exiled_Officer_of_Marr.lua)

NPC candidates 201441

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_spawn · - | — | set\_timer "fd", 100 |
| event\_timer · 7 | e.timer == "depop" | depop |
| event\_timer · 9 | e.timer == "fd" | stop\_timer "fd" • SetAppearance 3 |
| event\_trade · 18 | Box of Souls #29281 | QuestReward Soul Sphere #29294 + Box of Souls #29281 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02927

**Exiled Soldier of Marr** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Exiled_Soldier_of_Marr.lua)

NPC candidates 201336

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_spawn · - | — | set\_timer "fd", 100 |
| event\_timer · 7 | e.timer == "depop" | depop |
| event\_timer · 9 | e.timer == "fd" | stop\_timer "fd" • SetAppearance 3 |
| event\_trade · 18 | Box of Souls #29281 | QuestReward Soul Sphere #29293 + Box of Souls #29281 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02928

**Exiled Trooper of Marr** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Exiled_Trooper_of_Marr.lua)

NPC candidates 201440

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 120000 |
| event\_spawn · - | — | set\_timer "fd", 100 |
| event\_timer · 7 | e.timer == "depop" | depop |
| event\_timer · 9 | e.timer == "fd" | stop\_timer "fd" • SetAppearance 3 |
| event\_trade · 18 | Box of Souls #29281 | QuestReward Soul Sphere #29292 + Box of Souls #29281 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02929

**Genni Dulzane** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Genni_Dulzane.lua)

NPC candidates 201410

**Inputs** · Hail / talk a while / cheated / crimes / improper hands / mortal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Genni_Dulzane.lua#L8) \[talk a while\] · Tis, Quellious, tranquility, compassion, expression, fearful, wouldst · greeting, conflict, question · variable |
| event\_say · 9 | e.message:findi("talk a while") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Genni_Dulzane.lua#L10) \[cheated\] · Learn, Together, Ours, Fate, librarians, chuckles, innocent, brought, carried · standing, question |
| event\_say · 11 | e.message:findi("cheated") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Genni_Dulzane.lua#L12) \[crimes\] · Aye, Waiting, Judgment, Law, Absolute, imprisonment, surroundings, tranquility, petulant, resigned |
| event\_say · 13 | e.message:findi("crimes") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Genni_Dulzane.lua#L14) \[improper hands\] · Foolish, Little, consequence, everything, expected, improper, judgment |
| event\_say · 15 | e.message:findi("improper hands") | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Genni_Dulzane.lua#L16) \[mortal\] · Improper, Armed, Terrible, judgment, slightly, justice, returns, vicious |
| event\_say · 17 | e.message:findi("mortal") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Genni_Dulzane.lua#L18) Tribunal, transgressions, tranquility, judiciary, certain, forgive · question |

## T02930

**Golikan** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Golikan.lua)

NPC candidates 201339

**Inputs** · Hail / murdered

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Golikan.lua#L8) \[murdered\] · Pure, Justice, Judgment, indifference, conflicting, murdered, friends, regards · greeting |
| event\_say · 9 | e.message:findi("murdered") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Golikan.lua#L10) Aye, Revenge, unfaltering, accusing, yourself, regards, resting |

## T02931

**Grum** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Grum.lua)

NPC candidates 201327

**Inputs** · Hail / trouble

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 7 and player:GetLanguageSkill(7) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Grum.lua#L9) \[trouble\] · Huh, Whoz, Mez, expression, expectin, visitors, trouble, blank · question |
| event\_say · 7>10 | e.language == 7 and player:GetLanguageSkill(7) \>= 100 → e.message:findi("trouble") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Grum.lua#L11) Real, Stupid, Grum, Mez, trouble, wilting, alwayz, behind, during |
| event\_say · 13 | otherwise | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Grum.lua#L14) understand, appear |

## T02932

**Guardian Ionew** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Guardian_Ionew.lua)

NPC candidates 201355

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Guardian_Ionew.lua#L7) Tribunal's, curiosity, inanimate, absolute, creature, entirely |

## T02933

**Gubkuk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Gubkuk.lua)

NPC candidates 201404

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 6 and player:GetLanguageSkill(6) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Gubkuk.lua#L9) Nalikor, bite-size, allowed, outside, hungry, wanted · question |
| event\_say · 11 | otherwise | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Gubkuk.lua#L12) understand, appear |

## T02980

**HangingTrial** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua)

NPC candidates 201515, 201497, 201498, 201499, 201477

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L32 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L32) invisible, prisoner, tightens, begins, choke |
| file · - | — | [L33 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L33) desperately, clutches, prisoner, breathe, throat |
| file · - | — | [L34 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L34) prisoner, clawing, fingers, kicking, ground |
| file · - | — | [L35 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L35) flailing, prisoner, suddenly, becomes, failed |
| file · - | — | [L38 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L38) invisible, prisoner, tightens, begins, choke |
| file · - | — | [L39 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L39) desperately, clutches, prisoner, breathe, throat |
| file · - | — | [L40 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L40) prisoner, clawing, fingers, kicking, ground |
| file · - | — | [L41 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L41) flailing, prisoner, suddenly, becomes, failed |
| file · - | — | [L44 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L44) invisible, prisoner, tightens, begins, choke |
| file · - | — | [L45 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L45) desperately, clutches, prisoner, breathe, throat |
| file · - | — | [L46 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L46) prisoner, clawing, fingers, kicking, ground |
| file · - | — | [L47 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L47) flailing, prisoner, suddenly, becomes, failed |
| ControllerSpawn · - | — | set\_timer "wave", 26000 |
| ControllerTimer · 64>67 | e.timer == "wave" → wave == 4 | stop\_timer "wave" |
| ControllerTimer · 64>69 | e.timer == "wave" → otherwise | set\_timer "wave", WAVE\_TIMER |
| ControllerTimer · 64>69>72 | e.timer == "wave" → otherwise → wave == 1 | spawn2 a\_sentenced\_prisoner · PRISONER1\_TYPE, 0, 0, 440, -1175, 80.751, 0 • spawn2 a\_sentenced\_prisoner · PRISONER2\_TYPE, 0, 0, 489, -1175, 80.126, 0 • spawn2 a\_sentenced\_prisoner · PRISONER3\_TYPE, 0, 0, 540, -1175, 81.376, 0 |
| ControllerTimer · 64 | e.timer == "wave" | SpawnWave SpawnWave • SpawnSpirit SpawnSpirit • set\_timer "spirit", 47000 |
| ControllerTimer · 82 | e.timer == "spirit" | stop\_timer "spirit" • SpawnSpirit SpawnSpirit |
| SpawnWave · - | — | spawn2 t, 0, 0, coords.x, coords.y, 73, 128 |
| SpawnSpirit · 125 | not prisoners\[roll\].spiritId | spawn2 spritType, 0, 0, SPIRIT\_SPAWN\_COORDS\[roll\].x, SPIRIT\_SPAWN\_COORDS\[roll\].y, 73, 128 |
| SpawnSpirit · 125>133 | not prisoners\[roll\].spiritId → prisoner and prisoner.valid | [L134 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L134) variable • set\_timer "noose", 17000, prisoner |
| PrisonerTimer · 145>150>152 | e.timer == "noose" → prisoners\[i\].type == myType → prisoners\[i\].timer == 1 | [L153 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L153) variable |
| PrisonerTimer · 145>150>155 | e.timer == "noose" → prisoners\[i\].type == myType → prisoners\[i\].timer == 2 | [L156 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L156) variable • SetAppearance 3 |
| PrisonerTimer · 145>150>159 | e.timer == "noose" → prisoners\[i\].type == myType → prisoners\[i\].timer == 3 | [L160 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L160) variable • TrialFail TrialFail |
| MobSpawn · - | — | set\_timer "depop", 60000 |
| MobTimer · 175 | wave \> 0 | TrialFail TrialFail |
| MobTimer · - | — | depop |
| MobDeath · 194>197>200 | myType == SPIRIT1\_TYPE or myType == SPIRIT2\_TYPE or myType == SPIRIT3\_TYPE or myType == PHANTOM\_TYPE → prisoners\[i\].spiritId == NPC.ID → prisoner and prisoner.valid | [L201 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/HangingTrial.lua#L201) disappears, invisible, coughing, breaths, taking • SetAppearance 0 • stop\_timer "noose", prisoner |
| MobDeath · 211 | wave == 4 and killed \>= 16 | unique\_spawn #Gallows\_Master\_Teion · BOSS\_TYPE, 0, 0, 490, -1052, 76.251, 128 |
| BossDeath · - | — | signal The\_Tribunal · TRIBUNAL\_TYPE, 11 |
| BossDeath · - | — | depop\_all CONTROLLER\_TYPE |
| BossDeath · - | — | depop\_all PRISONER1\_TYPE |
| BossDeath · - | — | depop\_all PRISONER2\_TYPE |
| BossDeath · - | — | depop\_all PRISONER3\_TYPE |
| TrialFail · - | — | signal The\_Tribunal · TRIBUNAL\_TYPE, 5 |
| TrialFail · - | — | depop\_all CONTROLLER\_TYPE |
| TrialFail · - | — | depop\_all PRISONER1\_TYPE |
| TrialFail · - | — | depop\_all PRISONER2\_TYPE |
| TrialFail · - | — | depop\_all PRISONER3\_TYPE |
| event\_encounter\_load · - | — | register\_npc\_event "HangingTrial" Event.spawn CONTROLLER\_TYPE ControllerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "HangingTrial" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "HangingTrial" Event.timer PRISONER1\_TYPE PrisonerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "HangingTrial" Event.timer PRISONER2\_TYPE PrisonerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "HangingTrial" Event.timer PRISONER3\_TYPE PrisonerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "HangingTrial" Event.death BOSS\_TYPE BossDeath |
| event\_encounter\_load · - | — | register\_npc\_event "HangingTrial" Event.spawn id MobSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "HangingTrial" Event.timer id MobTimer |
| event\_encounter\_load · - | — | register\_npc\_event "HangingTrial" Event.combat id MobCombat |
| event\_encounter\_load · 250 | id ~= BOSS\_TYPE | register\_npc\_event "HangingTrial" Event.death id MobDeath |

## T02934

**High Shaman Dannal** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/High_Shaman_Dannal.lua)

NPC candidates 201338

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/High_Shaman_Dannal.lua#L8) Tribunal, convictions, undefeated, vanquished, committed, condemned · directions · variable |

## T02935

**Iyalinaoukh** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Iyalinaoukh.lua)

NPC candidates 201409

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Iyalinaoukh.lua#L7) Iyalinaoukh, Truly, Move, Norrath's, Even, understanding, amusement, creatures, presence, sapphire · standing, question |

## T02909

**Jacosh Steldenn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/%23Jacosh_Steldenn.lua)

NPC candidates 201080

**Inputs** · Hail / audience with the Tribunal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/%23Jacosh_Steldenn.lua#L8) Tribunal, burrowing, audience, business, casual, prison · directions, question · variable |
| event\_say · 9 | e.message:findi("audience with the Tribunal") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/%23Jacosh_Steldenn.lua#L10) knowledge, slightly, fitting, gateway, justice · directions, standing |

## T02936

**Jhyric Kan Voth** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Jhyric_Kan_Voth.lua)

NPC candidates 201377

**Inputs** · Hail / Prison / great unification / Explorers / prosperity / veteran / true nature / witchcraft

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 24 and player:GetLanguageSkill(24) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Jhyric_Kan_Voth.lua#L9) \[prison\] · Jhyric, business, freedom, thought, prison, looks · greeting, question |
| event\_say · 7>10 | e.language == 24 and player:GetLanguageSkill(24) \>= 100 → e.message:findi("Prison") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Jhyric_Kan_Voth.lua#L11) \[Great Unification\] · Since, Taruun, Ever, Unification, Crown, Norrath, constrained, affronts, measures, nobility, quantify · question |
| event\_say · 7>12 | e.language == 24 and player:GetLanguageSkill(24) \>= 100 → e.message:findi("great unification") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Jhyric_Kan_Voth.lua#L13) \[Explorers\] · Explorers, Norrath, Spires, clumsiness, discovered, captivity, centuries, eagerness · variable |
| event\_say · 7>14 | e.language == 24 and player:GetLanguageSkill(24) \>= 100 → e.message:findi("Explorers") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Jhyric_Kan_Voth.lua#L15) \[prosperity\] · Below, Nexus, Fordels, Midsts, King, History, Norrath, Men, Elves, citizenship, commodities, prosperity, settlement, appearing |
| event\_say · 7>16 | e.language == 24 and player:GetLanguageSkill(24) \>= 100 → e.message:findi("prosperity") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Jhyric_Kan_Voth.lua#L17) \[veteran\] · Aye, Walls, Though, Norrathians, Kingdom, King, Surely, thrice-blessed, primitives, trade-ways, extremely, foresight · greeting, question |
| event\_say · 7>18 | e.language == 24 and player:GetLanguageSkill(24) \>= 100 → e.message:findi("veteran") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Jhyric_Kan_Voth.lua#L19) \[true nature\] · Unification, Dalh, Shir, Taruun, Shar, Vahl, imprisonment, expression, wondering, chuckle, despite |
| event\_say · 7>20 | e.language == 24 and player:GetLanguageSkill(24) \>= 100 → e.message:findi("true nature") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Jhyric_Kan_Voth.lua#L21) \[witchcraft\] · Time, Wherever, Ancients, information, witchcraft, centuries, determine, different · directions, question |
| event\_say · 7>22 | e.language == 24 and player:GetLanguageSkill(24) \>= 100 → e.message:findi("witchcraft") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Jhyric_Kan_Voth.lua#L23) Surely, evidently, muttering, captives, nonsense, believe · standing, question |
| event\_say · 25 | otherwise | [L26 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Jhyric_Kan_Voth.lua#L26) understand, appear |

## T02937

**Kimry Joolimel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Kimry_Joolimel.lua)

NPC candidates 201363

**Inputs** · Hail / finer things / good stuff

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Kimry_Joolimel.lua#L9) \[finer things\] · Partaking, invisible, anxious, radiant, raising, shallow · question · variable |
| event\_say · 7>10 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("finer things") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Kimry_Joolimel.lua#L11) \[good stuff\] · Mmmm, Spirits, Kimry, broadens, appears, talking, wailing, boring · question |
| event\_say · 7>12 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("good stuff") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Kimry_Joolimel.lua#L13) Don't, already, tremble, little, mother, smiles · request, question |
| event\_say · 15 | otherwise | [L16 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Kimry_Joolimel.lua#L16) understand, appear |

## T02938

**Klaren Dunn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Klaren_Dunn.lua)

NPC candidates 201295

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 5 and player:GetLanguageSkill(5) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Klaren_Dunn.lua#L9) Allfather's, Surrilis, blessings, bursting, interest, brought, friends · question · variable |
| event\_say · 11 | otherwise | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Klaren_Dunn.lua#L12) understand, appear |

## T02939

**Kuraal Nem Azmih** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Kuraal_Nem_Azmih.lua)

NPC candidates 201354

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Kuraal_Nem_Azmih.lua#L7) respond, glares |

## T02981

**LashingTrial** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/LashingTrial.lua)

NPC candidates 201512, 201502, 201516, 201479

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ControllerSpawn · - | — | set\_timer "wave", 26000 |
| ControllerSpawn · - | — | spawn2 a\_tormented\_prisoner · OGRE\_TYPE, 0, 0, OGRE\_COORDS\[i\].x, OGRE\_COORDS\[i\].y, OGRE\_COORDS\[i\].z, 192 |
| ControllerTimer · 52>55 | e.timer == "wave" → wave == 4 | stop\_timer "wave" |
| ControllerTimer · 52>57 | e.timer == "wave" → otherwise | set\_timer "wave", WAVE\_TIMER |
| ControllerTimer · 52 | e.timer == "wave" | set\_timer "scourge", math.random(30, 60)\*1000 • SpawnWave SpawnWave |
| ControllerTimer · 63 | e.timer == "scourge" | stop\_timer "scourge" • SpawnScourge SpawnScourge |
| SpawnWave · - | — | spawn2 t, 0, 0, coords.x, coords.y, coords.z, 0 |
| SpawnWave · - | — | MoveTo coords.moveX, coords.moveY, coords.moveZ, -1, true |
| SpawnScourge · 105 | i == 1 | spawn2 a\_flickering\_spirit · SPIRIT2\_TYPE, 0, 0, SPIRIT\_COORDS\[loc\].x, SPIRIT\_COORDS\[loc\].y, SPIRIT\_COORDS\[loc\].z, 0 • spawn2 a\_scourge\_of\_honor · SCOURGE\_TYPE, 0, 0, 1334, -1119, 1.126, 64 |
| SpawnScourge · 109 | otherwise | spawn2 a\_flickering\_spirit · SPIRIT1\_TYPE, 0, 0, SPIRIT\_COORDS\[loc\].x, SPIRIT\_COORDS\[loc\].y, SPIRIT\_COORDS\[loc\].z, 0 |
| TrialFail · - | — | signal The\_Tribunal · TRIBUNAL\_TYPE, 1 |
| TrialFail · - | — | depop\_all CONTROLLER\_TYPE |
| TrialFail · - | — | depop\_all OGRE\_TYPE |
| TrialFail · - | — | depop\_all SPIRIT1\_TYPE |
| TrialFail · - | — | depop\_all SPIRIT2\_TYPE |
| Spirit2Death · 130>133 | depopIds → mob.NPCTypeID == SCOURGE\_TYPE or mob.NPCTypeID == SPIRIT1\_TYPE | Depop |
| Spirit2Death · - | — | depop\_all SCOURGE\_TYPE |
| Spirit2Death · 142 | wave == 4 and scourges == 0 | unique\_spawn #Lashman\_Azakal · BOSS\_TYPE, 0, 0, 1334, -1119, 1.126, 64 |
| BossDeath · - | — | signal The\_Tribunal · TRIBUNAL\_TYPE, 7 |
| BossDeath · - | — | depop\_all CONTROLLER\_TYPE |
| BossDeath · - | — | depop\_all OGRE\_TYPE |
| BossDeath · - | — | depop\_all SPIRIT1\_TYPE |
| BossDeath · - | — | depop\_all SPIRIT2\_TYPE |
| BossDeath · - | — | depop\_all SCOURGE\_TYPE |
| OgreDeath · - | — | [L161 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/LashingTrial.lua#L161) prisoner's, suddenly, screams, topples, failed |
| OgreDeath · - | — | TrialFail TrialFail |
| MobSpawn · - | — | set\_timer "depop", 60000 |
| MobTimer · 170 | wave \> 0 | TrialFail TrialFail |
| MobTimer · - | — | depop |
| event\_encounter\_load · - | — | register\_npc\_event "LashingTrial" Event.spawn CONTROLLER\_TYPE ControllerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "LashingTrial" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "LashingTrial" Event.death OGRE\_TYPE OgreDeath |
| event\_encounter\_load · - | — | register\_npc\_event "LashingTrial" Event.death SPIRIT2\_TYPE Spirit2Death |
| event\_encounter\_load · - | — | register\_npc\_event "LashingTrial" Event.death BOSS\_TYPE BossDeath |
| event\_encounter\_load · - | — | register\_npc\_event "LashingTrial" Event.spawn id MobSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "LashingTrial" Event.timer id MobTimer |
| event\_encounter\_load · - | — | register\_npc\_event "LashingTrial" Event.combat id MobCombat |
| event\_encounter\_load · 201 | id ~= SCOURGE\_TYPE and id ~= BOSS\_TYPE | register\_npc\_event "LashingTrial" Event.death id MobDeath |

## T02940

**Lasiya** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Lasiya.lua)

NPC candidates 201362

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 23 and player:GetLanguageSkill(23) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Lasiya.lua#L9) Dark, Tower, Lasiya, beautiful, guarantee, eternity, yourself, always · conflict, question · variable |
| event\_say · 11 | otherwise | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Lasiya.lua#L12) understand, appear |

## T02941

**Librarian Rushal** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua)

NPC candidates 201226

**Inputs** · Hail / planes / resources / talent / work / knowledge / passion / this place / Judges / Justice / crime

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua#L9) \[planes\] · ssssurprise, accusssed, placesss, pleasant, watches · request, question · variable |
| event\_say · 7>10 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("planes") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua#L11) \[resources\] · authority, mattersss, posssible, resources, ssstudent |
| event\_say · 7>12 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("resources") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua#L13) \[talent\] · Long, Ral, Zehta, Knowing, Dark, Chelsith, Proctor, Library, Hall, Green, Scaled, Ones, Mine, green-scaled |
| event\_say · 7>14 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("talent") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua#L15) \[work\] · Fearsome, Himssself, Green, Scaled, Ones, Scales, Pleased, conquessssts, green-scaled, green-scales, particularly, intelligent |
| event\_say · 7>16 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("work") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua#L17) \[knowledge\] · Library, cataloguing, nourishment, asssisting, contained, corridors |
| event\_say · 7>18 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("knowledge") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua#L19) \[passion\] · Green, Scales, Library, green-scales, plunderersss, themselvesss, glittering, bargained |
| event\_say · 7>20 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("passion") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua#L21) \[this place\] · dimensions, knowledge, planesss, aligned, forever |
| event\_say · 7>22 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("this place") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua#L23) \[Judges\] · According, Ever, Plane, Jussstice, Books, Order, Until, Judges, embodiment, everything, existence, springing, itssself |
| event\_say · 7>24 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("Judges") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua#L25) \[Justice\] · Lizardman, Judges, Court, Trial, Judgesss, Tribunal, Executioner, Justice, absssolute, accusssed, fairessst, impartial, jussstice · request |
| event\_say · 7>26 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("Justice") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua#L27) \[crime\] · Bookssss, Jussstice, accountable, confesssed, according, accusssed, different · conflict · variable |
| event\_say · 7>28 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("crime") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua#L29) Green, Scalesss, Library, Were, Sssso, Ssssometimes, green-scalesss, brothersss, revolution, fellowsss, inssstead · directions, standing · variable |
| event\_say · 31 | otherwise | [L32 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Librarian_Rushal.lua#L32) understand, appear |

## T02942

**Master Vhezar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Master_Vhezar.lua)

NPC candidates 201378

**Inputs** · Hail / forces / prisoners / faith

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Master_Vhezar.lua#L9) \[forces\] · Peace, Unrest, Focused, Alert, imprisonment, attentive, unrestful, command, appear · greeting · variable |
| event\_say · 7>10 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("forces") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Master_Vhezar.lua#L11) \[prisoners\] · True, Justice, Warden, representatives, dispensing, judgments, overheard, prisoners |
| event\_say · 7>12 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("prisoners") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Master_Vhezar.lua#L13) \[faith\] · conversation, overcharging, background, definition, according |
| event\_say · 7>14 | e.language == 18 and player:GetLanguageSkill(18) \>= 100 → e.message:findi("faith") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Master_Vhezar.lua#L15) Grandmaster, Fearsome, Even, Cazic, Thule, cazic-thule, accusation, wristband, adjusts, glances · variable |
| event\_say · 17 | otherwise | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Master_Vhezar.lua#L18) understand, appear |

## T02910

**Mavuin** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/%23Mavuin.lua)

NPC candidates 201081

**Inputs** · hail / information

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>7 | e.message:findi("hail") → mavuinFlag \>= 2 | [L8 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/%23Mavuin.lua#L8) Mavuin, Tribunal, Plane, Tranquility, Zebuxoruk, Karana, Mithaniel, Marr, information, understand, followers, knowledge, returning · directions, gratitude • [L12 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/%23Mavuin.lua#L12) character, received, flag |
| event\_say · 5>7>9 | e.message:findi("hail") → mavuinFlag \>= 2 → mavuinFlag == 2 | set\_global "mavuin", "3", 5, "F" |
| event\_say · 5>14 | e.message:findi("hail") → mavuinFlag == 0 | [L15 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/%23Mavuin.lua#L15) \[information\] · Mavuin, Tribunal, information, disbelief, sentenced, eternity, implore |
| event\_say · 5>17 | e.message:findi("hail") → mavuinFlag == 1 | [L18 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/%23Mavuin.lua#L18) Mavuin, Deliever, Tribunal, desire, horrid, plead, tells, case |
| event\_say · 21 | mavuinFlag \<= 1 and e.message:findi("information") | [L22 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/%23Mavuin.lua#L22) Mavuin, apologize, desperate, knowledge, released, tribunal • [L26 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/%23Mavuin.lua#L26) character, received, flag |
| event\_say · 21>23 | mavuinFlag \<= 1 and e.message:findi("information") → mavuinFlag == 0 | set\_global "mavuin", "1", 5, "F" |

## T02943

**Moobik** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Moobik.lua)

NPC candidates 201297

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 7 and player:GetLanguageSkill(7) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Moobik.lua#L9) Vengeance, Avatar, God, Gods, misplaced, bellows, victors, battle, weapon |
| event\_say · 11 | otherwise | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Moobik.lua#L12) understand, appear |

## T02944

**Mublok** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Mublok.lua)

NPC candidates 201290

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Mublok.lua#L7) Begone, Move, understanding, screeching, themselves, creatures, revealing · standing |

## T02945

**Nemli** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Nemli.lua)

NPC candidates 201357

**Inputs** · Hail / Nammy / job / offer / book / caught / games

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 5 and player:GetLanguageSkill(5) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Nemli.lua#L9) \[Nammy\] · Nammy, excitement, friendly, extends, nearly, floor · request, greeting, standing, question · variable |
| event\_say · 7>10 | e.language == 5 and player:GetLanguageSkill(5) \>= 100 → e.message:findi("Nammy") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Nemli.lua#L11) \[job\] · Aye, Nammy, enthusiastically, brother, heard, since, dear · question |
| event\_say · 7>12 | e.language == 5 and player:GetLanguageSkill(5) \>= 100 → e.message:findi("job") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Nemli.lua#L13) \[offer\] · King, Butcherblock's, Dressed, King's, enterprising, chamberlain, opportunity, ourselves, brought · directions, standing, question |
| event\_say · 7>14 | e.language == 5 and player:GetLanguageSkill(5) \>= 100 → e.message:findi("offer") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Nemli.lua#L15) \[book\] · Aye, King, Brell, stealing, whatever, managed, mansion, payment |
| event\_say · 7>16 | e.language == 5 and player:GetLanguageSkill(5) \>= 100 → e.message:findi("book") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Nemli.lua#L17) \[caught\] · Nammy, Being, thereabouts, directions, following, obstacle, shudders · question |
| event\_say · 7>18 | e.language == 5 and player:GetLanguageSkill(5) \>= 100 → e.message:findi("caught") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Nemli.lua#L19) \[games\] · Aye, Stout, Kaladim, expecting, mansion's, weirdest, dressed, dwarven |
| event\_say · 7>20 | e.language == 5 and player:GetLanguageSkill(5) \>= 100 → e.message:findi("games") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Nemli.lua#L21) Games, Little, Nammy, chamberlain, directions, followed, managed, chains |
| event\_say · 23 | otherwise | [L24 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Nemli.lua#L24) understand, appear |

## T02946

**Norlta Zamish** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Norlta_Zamish.lua)

NPC candidates 201416

**Inputs** · hail / wrongfully imprisoned / white lie / know what happened / Varkon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Norlta_Zamish.lua#L3) \[wrongfully imprisoned\] · Hmm, Brell, imprisoned, wrongfully, someone, waiting, appeal · question |
| event\_say · 4 | e.message:findi("wrongfully imprisoned") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Norlta_Zamish.lua#L5) \[white lie\] · Plane, Injustice, Unfarity, justice, little, white · question |
| event\_say · 6 | e.message:findi("white lie") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Norlta_Zamish.lua#L7) \[know what happened\] · murderers, happened, blushes, deserve, little · gratitude, question |
| event\_say · 8 | e.message:findi("know what happened") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Norlta_Zamish.lua#L9) \[Varkon\] · Varkon, Theardor, Anon, Steamfont, Next, apprentice, beautiful, minotaur, ak'anon, halfway |
| event\_say · 10 | e.message:findi("Varkon") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Norlta_Zamish.lua#L11) Varkon, Hours, Larkon, Varkon's, Tribunal, responsible, minotaur, planning, squished, thinking · conflict |
| event\_waypoint\_arrive · 16 | e.wp == 2 | SetAppearance 1 |

## T02984

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 4 | (NPC.Y \< -900 and NPC.X \> -300) or (NPC.Y \< -600 and NPC.X \> 700) | MovePC 201, 473, 685, 10, 0 |
| event\_timer · 11 | e.timer == "seventh" | stop\_timer "seventh" • MovePC 201, 76, 1310, 10, 256 |
| event\_click\_door · 26 | id \>= 1 and id \<= 6 and NPC:GetItemIDAt(0) == 31599 | set\_timer "seventh", 1 |

## T02947

**Priest of Tumagal** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Priest_of_Tumagal.lua)

NPC candidates 201298

**Inputs** · hail / tunnels

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Priest_of_Tumagal.lua#L4) \[tunnels\] · Seek, Justice, Time, Walk, dematerialises, materialises, millennia, attempts, eternity · directions, question · variable |
| event\_say · 6 | e.message:findi("tunnels") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Priest_of_Tumagal.lua#L7) Justice, inhabitants, countless, clutches, combined, laughter |

## T02948

**Quillon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Quillon.lua)

NPC candidates 201407

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Quillon.lua#L7) Hate, Without, creature's, gargoyle's, off-guard, creature, gargoyle |

## T02949

**Ra-Silyas** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Ra-Silyas.lua)

NPC candidates 201330

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Ra-Silyas.lua#L8) Move, informative, prisoners, receptive, willingly, business · directions, greeting, question · variable |

## T02950

**Rhionn Leafsblade** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Rhionn_Leafsblade.lua)

NPC candidates 201293

**Inputs** · hail / murderer / wife / filland / hero / slay her killer / centaur

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Rhionn_Leafsblade.lua#L3) \[murderer\] · Murderer, appears, weeping, raises, hands, head |
| event\_say · 4 | e.message:findi("murderer") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Rhionn_Leafsblade.lua#L5) \[wife\] · Karana, guessed, heavily, husband, serving, entire |
| event\_say · 6 | e.message:findi("wife") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Rhionn_Leafsblade.lua#L7) \[Filland\] · Filland, Rallis, God's, heartbroken, beautiful, ruffians, paladin, bandit |
| event\_say · 8 | e.message:findi("filland") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Rhionn_Leafsblade.lua#L9) \[hero\] · Filland, committed, performed, stealing, ignoble, shocked |
| event\_say · 10 | e.message:findi("hero") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Rhionn_Leafsblade.lua#L11) \[slay her killer\] · Without, investigation, legendary, accurate, heirloom, renowned · hunt, conflict |
| event\_say · 12 | e.message:findi("slay her killer") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Rhionn_Leafsblade.lua#L13) \[centaur\] · Filland's, bowmanship, business, piercing, quarters, capable |
| event\_say · 14 | e.message:findi("centaur") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Rhionn_Leafsblade.lua#L15) \[kill Filland\] · Shaldyn, Thunderhoof, Norrath, Filland, components, assembled, fletcher, greatest, returned · request, hunt |

## T02951

**Royal Guardian Finro** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Royal_Guardian_Finro.lua)

NPC candidates 201415

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 12 and player:GetLanguageSkill(12) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Royal_Guardian_Finro.lua#L9) Leave, whoever, passed, words · standing |
| event\_say · 11 | otherwise | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Royal_Guardian_Finro.lua#L12) understand, appear |

## T02985

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "LashingTrial" |
| file · - | — | load\_encounter "ExecutionTrial" |
| file · - | — | load\_encounter "StoningTrial" |
| file · - | — | load\_encounter "TortureTrial" |
| file · - | — | load\_encounter "HangingTrial" |
| file · - | — | load\_encounter "BurningTrial" |

## T02952

**Shaldyn Thunderhoof** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Shaldyn_Thunderhoof.lua)

NPC candidates 201349

**Inputs** · hail / story / ranger / challenge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Shaldyn_Thunderhoof.lua#L3) curious, visitor, gleam, looks, story · question |
| event\_say · 4 | e.message:findi("story") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Shaldyn_Thunderhoof.lua#L5) \[ranger\] · 20, straighter, couldn't, fletcher, farther, griffon |
| event\_say · 6 | e.message:findi("ranger") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Shaldyn_Thunderhoof.lua#L7) \[challenge\] · Rhionn, Leafsblade, breastplate, challenge, honorable, strongest, believed |
| event\_say · 8 | e.message:findi("challenge") | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Shaldyn_Thunderhoof.lua#L9) \[use it for\] · Mundane, Rhionn, Spiroc, Lord, enchantments, sufficient, dracolich, materials, necessary · request |

## T02953

**Shera Banneth** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Shera_Banneth.lua)

NPC candidates 201345

**Inputs** · hail / why / husband

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "sit", 100000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Shera_Banneth.lua#L7) \[why\] · Dun, anyone, wanna, talk · standing |
| event\_say · 8 | e.message:findi("why") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Shera_Banneth.lua#L9) \[husband\] · Aren't, husband, afraid, expect, canna, dense · question · variable |
| event\_say · 10 | e.message:findi("husband") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Shera_Banneth.lua#L11) Suili, Banneth, Suili's, petitioned, hemlock, husband, family, aboot |
| event\_timer · 16 | e.timer == "sit" | SetAppearance 1 • set\_timer "stand", 2000 |
| event\_timer · 19 | e.timer == "stand" | stop\_timer "stand" • SetAppearance 0 • set\_timer "sit", 100000 |

## T02954

**Sheyna D-Leen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sheyna_D-Leen.lua)

NPC candidates 201386

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sheyna_D-Leen.lua#L7) respond, glares |

## T02955

**Sister Tomyn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sister_Tomyn.lua)

NPC candidates 201352

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sister_Tomyn.lua#L7) respond, glares |

## T02956

**Sralm Noramir** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua)

NPC candidates 201000

**Inputs** · hail / no one.\* sent me / .\* sent me / such as i / thief / Emperor Sllanar / wealthy / emperor / relieve / caught / Sebilis / trakanon.\* dragon \| dragon.\* trakanon / who am i

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L3) grabbing, pounces, throat, sent · question |
| event\_say · 4 | e.message:findi("no one.\* sent me") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L5) Tribunal, Even, prisoner, punishes, actions, harshly, escape |
| event\_say · 6 | e.message:findi(".\* sent me") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L7) Hmm, Begone, familiar, myself, place, wrong, hide · standing |
| event\_say · 8 | e.message:findi("such as i") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L9) Allow, Sralm, Noramir, introduce, warrior, choice, myself, birth |
| event\_say · 10 | e.message:findi("thief") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L11) Aye, Ever, Emperor, Sllanar, warriors, hands, ladys, steal, sword · question |
| event\_say · 12 | e.message:findi("Emperor Sllanar") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L13) \[wealthy\] · Sebilis, surprise, however, wealthy, little, heard |
| event\_say · 14 | e.message:findi("wealthy") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L15) \[relieve\] · Quite, Emperor, possibly, imagine, relieve, thought, wealthy |
| event\_say · 16 | e.message:findi("emperor") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L17) \[Sebilis\] · Sebilis, banishment, definition, imprisoned, committed, generally · warning, question |
| event\_say · 18 | e.message:findi("relieve") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L19) \[caught\] · Though, Literally, Unfortunately, accumulated, details, guarded, nothing, caught |
| event\_say · 20 | e.message:findi("caught") | [L21 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L21) \[Emperor\] · Emperor, Stealing, Sebilis, contingency, precautions, enchanted, paranoid, tracking |
| event\_say · 22 | e.message:findi("Sebilis") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L23) Sebilis, Iksar, Kunark, greatest, guess, city, home, news |
| event\_say · 24 | e.message:findi("trakanon.\* dragon") or e.message:findi("dragon.\* trakanon") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L25) Sebilis, dragon, tastes, humor, foul, lies |
| event\_say · 26 | e.message:findi("who am i") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Sralm_Noramir.lua#L27) assuming, question, sounds, silly · variable |

## T02982

**StoningTrial** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/StoningTrial.lua)

NPC candidates 201513, 201504, 201496

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ControllerSpawn · - | — | set\_timer "wave", 26000 |
| ControllerSpawn · - | — | spawn2 an\_accused\_prisoner · ACCUSED\_TYPE, 0, 0, ACCUSED\_COORDS\[i\].x, ACCUSED\_COORDS\[i\].y, 72.19, 128 |
| ControllerTimer · 51>54 | e.timer == "wave" → wave == 4 | stop\_timer "wave" |
| ControllerTimer · 51>56 | e.timer == "wave" → otherwise | set\_timer "wave", WAVE\_TIMER |
| ControllerTimer · 51 | e.timer == "wave" | SpawnWave SpawnWave |
| SpawnWave · 67 | not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(PITILESS\_TYPE) | spawn2 a\_pitiless\_avenger · PITILESS\_TYPE, 0, 0, -74, -1183, 73.31, 0 • AddToHateList accusedNpcs\[i\], 20 • spawn2 a\_pitiless\_avenger · PITILESS\_TYPE, 0, 0, -184, -1183, 73.31, 0 • AddToHateList accusedNpcs\[i\], 20 |
| SpawnWave · - | — | spawn2 t, 0, 0, coords.x, coords.y, 73.75, 0 |
| SpawnWave · - | — | MoveTo -130, -1120, 73.75, -1, true |
| MobSpawn · - | — | set\_timer "depop", 60000 |
| MobTimer · 112 | wave \> 0 | TrialFail TrialFail |
| MobTimer · - | — | depop |
| MobDeath · 129 | killed == spawned | depop\_all PITILESS\_TYPE |
| MobDeath · 129>131 | killed == spawned → wave == 4 | unique\_spawn #Yurae\_Zhaleem · BOSS\_TYPE, 0, 0, -130, -1120, 75, 128 |
| BossDeath · - | — | signal The\_Tribunal · TRIBUNAL\_TYPE, 9 |
| BossDeath · - | — | depop\_all CONTROLLER\_TYPE |
| BossDeath · - | — | depop\_all PITILESS\_TYPE |
| BossDeath · - | — | depop\_all ACCUSED\_TYPE |
| TrialFail · - | — | signal The\_Tribunal · TRIBUNAL\_TYPE, 3 |
| TrialFail · - | — | depop\_all CONTROLLER\_TYPE |
| TrialFail · - | — | depop\_all PITILESS\_TYPE |
| TrialFail · - | — | depop\_all ACCUSED\_TYPE |
| AccusedDeath · - | — | [L156 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/StoningTrial.lua#L156) collapses, shielding, prisoner, herself, failed |
| AccusedDeath · - | — | TrialFail TrialFail |
| event\_encounter\_load · - | — | register\_npc\_event "StoningTrial" Event.spawn CONTROLLER\_TYPE ControllerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "StoningTrial" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "StoningTrial" Event.death ACCUSED\_TYPE AccusedDeath |
| event\_encounter\_load · - | — | register\_npc\_event "StoningTrial" Event.death BOSS\_TYPE BossDeath |
| event\_encounter\_load · - | — | register\_npc\_event "StoningTrial" Event.spawn id MobSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "StoningTrial" Event.timer id MobTimer |
| event\_encounter\_load · - | — | register\_npc\_event "StoningTrial" Event.combat id MobCombat |
| event\_encounter\_load · 171 | id ~= BOSS\_TYPE | register\_npc\_event "StoningTrial" Event.death id MobDeath |

## T02957

**Tamsin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamsin.lua)

NPC candidates 201401

**Inputs** · Hail / prosper / love / devotion / Dark Reflection / meet / previous life / trial / end / glad

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamsin.lua#L9) \[prosper\] · Sit, Were, hospitality, ak'anon, prosper, little, offer · greeting, question · variable |
| event\_say · 7>10 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("prosper") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamsin.lua#L11) \[love\] · otherwise, features, graceful, perceive, crosses · standing, question |
| event\_say · 7>12 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("love") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamsin.lua#L13) \[devotion\] · Aebriolle, devotion, smooth', course, famous, carry |
| event\_say · 7>14 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("devotion") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamsin.lua#L15) \[Dark Reflection\] · Eldrith, Collective, Shadow, Foolish, Dark, Reflection, adolescence, inevitable, beautiful, phenomena, overcome · conflict |
| event\_say · 7>16 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("Dark Reflection") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamsin.lua#L17) \[meet\] · Dark, Books, Curious, afterworlds, conquered, womanhood, mistress, produces · conflict · variable |
| event\_say · 7>18 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("meet") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamsin.lua#L19) \[previous life\] · Rainkeeper, invocation, blackroot, dandelion, existence, forgotten · standing, conflict, question · variable |
| event\_say · 7>20 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("previous life") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamsin.lua#L21) \[trial\] · Dark, Reflection, Scryer, disappearance, hand-in-hand, expression, becoming, delicate |
| event\_say · 7>22 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("trial") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamsin.lua#L23) \[end\] · Dark, Studies, Evazan, Reflection's, Provost, Awaiting, unburdened, entreated, betrayal, defiant, turning · directions, conflict, question |
| event\_say · 7>24 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("end") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamsin.lua#L25) \[glad\] · Cry, illusions, blessed, harbour, draws, heart · variable |
| event\_say · 7>26 | e.language == 8 and player:GetLanguageSkill(8) \>= 100 → e.message:findi("glad") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamsin.lua#L27) Glad, Love, unfettered, between, comfort, smiles, dance |
| event\_say · 29 | otherwise | [L30 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamsin.lua#L30) understand, appear |

## T02958

**Tamyna Willowsong** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamyna_Willowsong.lua)

NPC candidates 201325

**Inputs** · Hail / hear your tale / circumstance / life / choice / decision / done / truth / answer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamyna_Willowsong.lua#L8) Shhh, Nevertheless, Feir, Dal's, unfathomable, confinement, recognition, comforting, feir'dal's · question · variable |
| event\_say · 9 | e.message:findi("hear your tale") | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamyna_Willowsong.lua#L10) Erollisi, Marr, Norrath, During, Erollisi's, circumstance, unfortunate, spreading, citizens, features |
| event\_say · 11 | e.message:findi("circumstance") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamyna_Willowsong.lua#L12) Freeport, Theatre, Tranquil, Commonlands, Seemingly, Norrath's, immediately, approached, delivering, half-elven, throughout |
| event\_say · 13 | e.message:findi("life") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamyna_Willowsong.lua#L14) Tarraul, Freeport, Erollisi, Ocean, Tears, passionately, condition, fantasies, believed, feelings · request |
| event\_say · 15 | e.message:findi("choice") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamyna_Willowsong.lua#L16) Tarraul, Erollisi, Freeport, Norrath, obligations, questioning, dedication, eventually, separation · question |
| event\_say · 17 | e.message:findi("decision") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamyna_Willowsong.lua#L18) Erollisi, Queen, Love, Freeport, Tarraul's, denouncing, understand, followers, following, performed |
| event\_say · 19 | e.message:findi("done") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamyna_Willowsong.lua#L20) Tarraul, Temple, Marr, Surprised, discovered, questioned, exclaimed, expressed, reasoning |
| event\_say · 21 | e.message:findi("truth") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamyna_Willowsong.lua#L22) Tarraul, Frantically, immeasurable, immediately, incantation, questioned, concerned · conflict |
| event\_say · 23 | e.message:findi("answer") | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Tamyna_Willowsong.lua#L24) Teir, Dal, Dismal, Rage, Sir, Lucan, Lere, Temple, Marr, disappeared, half-elven, enchanter, existence, intrigued · request |

## T02959

**The Seventh Hammer** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Seventh_Hammer.lua)

NPC candidates 201074

**Inputs** · hail / ready to face

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| AnimateTribunal · 9>11 | npcList → npc.valid and npc.NPCTypeID == VIS\_TRIBUNAL\_TYPE | DoAnim animationId |
| event\_say · 19 | e.message:findi("hail") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Seventh_Hammer.lua#L20) challenge, judgement, council, deemed, mortal · greeting, standing, question |
| event\_say · 22 | e.message:findi("ready to face") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Seventh_Hammer.lua#L23) mortals, begins, souls, test • AddToHateList player |
| event\_combat · 30>31 | e.joined → not skipAggroText | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Seventh_Hammer.lua#L32) Prepare, judgement, mortals |
| event\_combat · 30 | e.joined | set\_timer "verdict", math.random(181, 190) \* 1000 • set\_timer "tremor", math.random(86, 95) \* 1000 • stop\_timer "stop" |
| event\_combat · 37 | otherwise | set\_timer "stop", 600000 |
| event\_timer · 45 | e.timer == "verdict" | set\_timer "verdict", 187000 • AnimateTribunal AnimateTribunal 42 • CastSpell 1108, NPC.ID |
| event\_timer · 50 | e.timer == "tremor" | set\_timer "tremor", 187000 • AnimateTribunal AnimateTribunal 1 • CastSpell 1107, NPC.ID |
| event\_timer · 55 | e.timer == "stop" | stop\_timer "stop" • stop\_timer "verdict" • stop\_timer "tremor" |

## T02960

**The Tribunal** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua)

NPC candidates 201427, 201508

**Inputs** · hail / mavuin / prove / prepared / "ready to begin the "..TRIAL\_TEXT\[trialNum\] \| ready to begin the / knowledge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L2 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L2) tormentors, directly, slightly, destroy, lashing · hunt, directions |
| file · - | — | [L3 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L3) Its, executioner, accompany, execution, slightly, nemeses |
| file · - | — | [L4 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L4) punishment, prisoners, slightly, archers, nothing |
| file · - | — | [L5 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L5) prisoners, overcome, slightly, quickly, success · hunt, directions |
| file · - | — | [L6 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L6) Act, suffocation, slightly, destroy, hanging, quickly · hunt |
| file · - | — | [L7 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L7) creatures, slightly, success, center, endure |
| file · - | — | [L10 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L10) Trial, Lashing |
| file · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L11) Trial, Execution |
| file · - | — | [L12 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L12) Trial, Stoning |
| file · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L13) Trial, Torture |
| file · - | — | [L14 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L14) Trial, Hanging |
| file · - | — | [L15 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L15) Trial, Flame |
| MoveGroup · 103>107>108 | group and group:GroupCount() \> 0 → member.valid → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 122>128>130 | raid and raid.valid → member and member.valid and raid:GetGroup(member.Name) == raidGroupID → member:CalculateDistance(sourceX, sourceY, sourceZ) \< dist | MovePC zone, x, y, z, h\*2 |
| MoveGroup · 143 | otherwise | MovePC zone, x, y, z, h\*2 |
| event\_signal · 160 | e.signal == trialNum | set\_timer "delay"..trialNum, 60000 |
| event\_signal · 164 | e.signal == (trialNum + 6) | set\_timer "delay"..trialNum, 1800000 |
| event\_timer · 172 | #e.timer == 6 | stop\_timer e.timer |
| event\_timer · 172>175 | #e.timer == 6 → num | MoveCorpses MoveCorpses num |
| event\_say · 187 | e.message:findi("hail") | [L188 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L188) piercing, mortal, fixes, dark, gaze · question |
| event\_say · 192>194>196 | e.message:findi("mavuin") → qglobals.mavuin → (qglobals.mavuin == "1" and FindMarks(player) \> 0) or qglobals.mavuin == "2" | [L197 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L197) Tribunal, Mavuin, impressive, completed, mortals, befits, tells · directions • [L201 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L201) character, received, flag |
| event\_say · 192>194>196>198 | e.message:findi("mavuin") → qglobals.mavuin → (qglobals.mavuin == "1" and FindMarks(player) \> 0) or qglobals.mavuin == "2" → qglobals.mavuin == "1" | set\_global "mavuin", "2", 5, "F" |
| event\_say · 192>194>205 | e.message:findi("mavuin") → qglobals.mavuin → qglobals.mavuin == "1" | [L206 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L206) Tribunal, interests, prisioner, consider, yourself, hearing · question |
| event\_say · 192>194>208 | e.message:findi("mavuin") → qglobals.mavuin → qglobals.mavuin == "3" | [L209 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L209) Tribunal, Mavuin, Pantheon's, interference, accusations, currently, reviewing, plans |
| event\_say · 213 | e.message:findi("prove") | [L214 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L214) Tribunal, prepared, severely, affair, ordeal, trials · question |
| event\_say · 216 | e.message:findi("prepared") | [L217 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L217) variable |
| event\_say · 219>221 | e.message:findi("ready to begin the "..TRIAL\_TEXT\[trialNum\]) → trialsUnderway\[trialNum\] or MobInTrial(trialNum) | [L222 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L222) underway, already, trial, wait |
| event\_say · 219>223 | e.message:findi("ready to begin the "..TRIAL\_TEXT\[trialNum\]) → otherwise | [L225 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L225) begin • spawn2 CONTROLLER\_IDS\[trialNum\], 0, 0, CONTROLLER\_COORDS\[trialNum\]\[1\], CONTROLLER\_COORDS\[trialNum\]\[2\], CONTROLLER\_COORDS\[trialNum\]\[3\], 0 • MoveGroup MoveGroup 201, player, 50, TELEPORT\_COORDS\[trialNum\]\[1\], TELEPORT\_COORDS\[trialNum\]\[2\], TELEPORT\_COORDS\[trialNum\]\[3\], TELEPORT\_COORDS\[trialNum\]\[4\] |
| event\_say · 234 | e.message:findi("knowledge") | FindMarks FindMarks player |
| event\_say · 234>237 | e.message:findi("knowledge") → qglobals.seventh or marks == 6 | [L238 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L238) Tribunal, Most, Hold, Mark, Justice, impressive, considers, judgement, gleaming, appears • [L243 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L243) character, received, flag |
| event\_say · 234>237>240 | e.message:findi("knowledge") → qglobals.seventh or marks == 6 → not qglobals.seventh | set\_global "seventh", "1", 5, "F" |
| event\_say · 234>237>245 | e.message:findi("knowledge") → qglobals.seventh or marks == 6 → not player:HasItem(31599) | SummonItem The Mark of Justice #31599 |
| event\_say · 234>248 | e.message:findi("knowledge") → marks \> 0 | [L249 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L249) Tribunal, complete, mortal, trials, tells, done |
| event\_say · 234>250 | e.message:findi("knowledge") → otherwise | [L251 Message](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/The_Tribunal.lua#L251) Tribunal, considers, knowledge, unproven, easily, moment |

## T02961

**Thrak Riftwing** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Thrak_Riftwing.lua)

NPC candidates 201343

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Thrak_Riftwing.lua#L7) respond, glares |

## T02986

**tormented wraith** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/tormented_wraith.lua)

NPC candidates 201055, 201451

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | NPC.NPCTypeID == 201055 | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/tormented_wraith.lua#L5) respond, glares |
| event\_say · 6 | otherwise | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/tormented_wraith.lua#L7) throughout, sending, bones, chill, wails |
| event\_death\_complete · 13>26 | NPC.NPCTypeID == 201055 → roll \< 50 | [L27 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/tormented_wraith.lua#L27) receives, weakened, killing, ground, falls • unique\_spawn Exiled\_Officer\_of\_Marr · t, 0, 0, NPC.X, NPC.Y, NPC.Z, 0 |
| event\_death\_complete · 13>29 | NPC.NPCTypeID == 201055 → otherwise | [L30 MessageClose](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/tormented_wraith.lua#L30) maintain, receives, weakened, killing, moment · standing |

## T02983

**TortureTrial** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/encounters/TortureTrial.lua)

NPC candidates 201514, 201505, 201487, 201495

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ControllerSpawn · - | — | set\_timer "wave", 26000 |
| ControllerTimer · 57>61 | e.timer == "wave" → wave == 4 | stop\_timer "wave" |
| ControllerTimer · 57>63 | e.timer == "wave" → otherwise | set\_timer "wave", WAVE\_TIMER |
| ControllerTimer · 57>63>66 | e.timer == "wave" → otherwise → wave == 1 | spawn2 Relief · RELIEF\_TYPE, 0, 0, 871, -1123, 58.751, 0 • spawn2 a\_tortured\_prisoner · PRISONER\_TYPE, 0, 0, PRISONER\_SPAWN\_COORDS\[i\].x, PRISONER\_SPAWN\_COORDS\[i\].y, 58.126, PRISONER\_SPAWN\_COORDS\[i\].h • spawn2 Pain\_and\_Suffering · PAIN\_AND\_SUFFERING\_TYPE, 0, 0, PAIN\_SPAWN\_COORDS\[i\].x, PAIN\_SPAWN\_COORDS\[i\].y, 58.751, 0 • SetSkill 10, 10 • SetSkill 30, 10 |
| ControllerTimer · 57>84 | e.timer == "wave" → prisoner and prisoner.valid | AddToHateList prisoner |
| ControllerTimer · 57 | e.timer == "wave" | SpawnWave SpawnWave |
| SpawnWave · - | — | spawn2 t, 0, 0, coords.x, coords.y, 73.75, coords.h |
| SpawnWave · - | — | MoveTo 875, -1120, 60, -1, true |
| MobSpawn · - | — | set\_timer "depop", 60000 |
| MobTimer · 123 | wave \> 0 | TrialFail TrialFail |
| MobTimer · - | — | depop |
| MobDeath · 142>145 | NPC.NPCTypeID == WRAITH\_TYPE → relief.valid | CastSpell 1130, relief.ID |
| MobDeath · 150 | wave == 4 and killed \>= 19 | depop\_all RELIEF\_TYPE • depop\_all PRISONER\_TYPE • depop\_all PAIN\_AND\_SUFFERING\_TYPE • unique\_spawn #Punisher\_Veshtaq · BOSS\_TYPE, 0, 0, 887, -1121, 60, 64 |
| MobDeath · 157>169>171>172 | not isWraith and wave \< 4 and wave \> 0 → inWave → not waveSpawnIds\[i\]\[1\] and not waveSpawnIds\[i\]\[2\] and not waveSpawnIds\[i\]\[3\] and not waveSpawnIds\[i\]\[4\] → math.random(0, 99) \< 50 | spawn2 wraith\_of\_agony · WRAITH\_TYPE, 0, 0, 887, -1121, 58, 64 |
| MobDeath · 157>169>171>174 | not isWraith and wave \< 4 and wave \> 0 → inWave → not waveSpawnIds\[i\]\[1\] and not waveSpawnIds\[i\]\[2\] and not waveSpawnIds\[i\]\[3\] and not waveSpawnIds\[i\]\[4\] → otherwise | spawn2 wraith\_of\_agony · WRAITH\_TYPE, 0, 0, 723, -1119, 88, 64 |
| BossDeath · - | — | signal The\_Tribunal · TRIBUNAL\_TYPE, 10 |
| BossDeath · - | — | depop\_all CONTROLLER\_TYPE |
| TrialFail · - | — | signal The\_Tribunal · TRIBUNAL\_TYPE, 4 |
| TrialFail · - | — | depop\_all CONTROLLER\_TYPE |
| TrialFail · - | — | depop\_all RELIEF\_TYPE |
| TrialFail · - | — | depop\_all PRISONER\_TYPE |
| TrialFail · - | — | depop\_all PAIN\_AND\_SUFFERING\_TYPE |
| event\_encounter\_load · - | — | register\_npc\_event "TortureTrial" Event.spawn CONTROLLER\_TYPE ControllerSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "TortureTrial" Event.timer CONTROLLER\_TYPE ControllerTimer |
| event\_encounter\_load · - | — | register\_npc\_event "TortureTrial" Event.death PRISONER\_TYPE TrialFail |
| event\_encounter\_load · - | — | register\_npc\_event "TortureTrial" Event.death BOSS\_TYPE BossDeath |
| event\_encounter\_load · - | — | register\_npc\_event "TortureTrial" Event.death WRAITH\_TYPE WraithDeath |
| event\_encounter\_load · - | — | register\_npc\_event "TortureTrial" Event.spawn id MobSpawn |
| event\_encounter\_load · - | — | register\_npc\_event "TortureTrial" Event.timer id MobTimer |
| event\_encounter\_load · - | — | register\_npc\_event "TortureTrial" Event.combat id MobCombat |
| event\_encounter\_load · 213 | id ~= BOSS\_TYPE | register\_npc\_event "TortureTrial" Event.death id MobDeath |

## T02962

**Trader Sha-Deno** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Trader_Sha-Deno.lua)

NPC candidates 201408

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Trader_Sha-Deno.lua#L7) Aaaah, Continue, fascination, degenerate, intriguing, amusement, avoidance · directions, greeting, question |

## T02963

**Trazin D-Feyl** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Trazin_D-Feyl.lua)

NPC candidates 201196

**Inputs** · Hail / martyr / pact / General

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 4 and player:GetLanguageSkill(4) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Trazin_D-Feyl.lua#L9) \[martyr\] · momentous, martyr, stand, times · greeting · variable |
| event\_say · 7>10 | e.language == 4 and player:GetLanguageSkill(4) \>= 100 → e.message:findi("martyr") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Trazin_D-Feyl.lua#L11) \[pact\] · Dark, Prince, Unlike, blasphemous, eternity, faithful, waiting, welcome · request, greeting, conflict |
| event\_say · 7>12 | e.language == 4 and player:GetLanguageSkill(4) \>= 100 → e.message:findi("pact") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Trazin_D-Feyl.lua#L13) \[General\] · Kiera'loal, General, Dark, Prince, Allegiance, distant, oversee, insane, pledge, temple |
| event\_say · 7>14 | e.language == 4 and player:GetLanguageSkill(4) \>= 100 → e.message:findi("General") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Trazin_D-Feyl.lua#L15) Walker, Burner, Gods, Dark, Regent, Vhan, Geltah, Lord, Judgment, themselves, spreading, uncounted, redeemed, battles · conflict |
| event\_say · 17 | otherwise | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Trazin_D-Feyl.lua#L18) understand, appear |

## T02964

**Trisha Pettals** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Trisha_Pettals.lua)

NPC candidates 201264

**Inputs** · Hail / foul misfortune

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 9 and player:GetLanguageSkill(9) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Trisha_Pettals.lua#L9) \[foul misfortune\] · misfortune, descended, covers, listen, hands · question |
| event\_say · 7>10 | e.language == 9 and player:GetLanguageSkill(9) \>= 100 → e.message:findi("foul misfortune") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Trisha_Pettals.lua#L11) Vanim, Dear, Rainkeeper, susceptible, believing, redoubles, duration, infinite · request, conflict, question |
| event\_say · 13 | otherwise | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Trisha_Pettals.lua#L14) understand, appear |

## T02965

**Vulur Stonehold** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Vulur_Stonehold.lua)

NPC candidates 201411

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Vulur_Stonehold.lua#L8) dwellin', interest, presence, prisoner, snivlin' · question |

## T02966

**Welas Hollander** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Welas_Hollander.lua)

NPC candidates 201326

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7>8 | e.language == 11 and player:GetLanguageSkill(11) \>= 100 → e.message:findi("Hail") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Welas_Hollander.lua#L9) Unnnn, Ware, Careful, Watch, rematerializes, causing, talking, effort, waking · directions, warning, greeting, standing · variable |
| event\_say · 11 | otherwise | [L12 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Welas_Hollander.lua#L12) understand, appear |

## T02987

**wraith of agony** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/wraith_of_agony.lua)

NPC candidates 201495

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | signal #a\_burning\_nemesis · 201450, 8 |
| event\_death\_complete · - | — | signal #a\_burning\_nemesis · 201450, 8 |

## T02967

**Wraith of Domagr** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Wraith_of_Domagr.lua)

NPC candidates 201517

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 200000 |
| event\_timer · - | — | depop |

## T02968

**Wurgoz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Wurgoz.lua)

NPC candidates 201337

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Wurgoz.lua#L8) Interesting, Maybe, observation, conscience, suffering, prisoner, listen · request, question · variable |

## T02969

**Yalaki** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Yalaki.lua)

NPC candidates 201356

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Yalaki.lua#L7) presentation, offensive, sniffing, twitches, disdain · request, directions, standing |

## T02970

**Yventa Va-Ssula** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Yventa_Va-Ssula.lua)

NPC candidates 201328

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Yventa_Va-Ssula.lua#L8) Learn, assumptions, convictions, degenerate, understand, condemned · directions, question |

## T02971

**Zadyr Moralin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zadyr_Moralin.lua)

NPC candidates 201402

**Inputs** · hail / free / experiments / slaves / rituals / victories / justice

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.language == 17 and player:GetLanguageSkill(17) \>= 100 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zadyr_Moralin.lua#L4) \[free\] · Prince, place, free · question |
| event\_say · 2>5 | e.language == 17 and player:GetLanguageSkill(17) \>= 100 → e.message:findi("free") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zadyr_Moralin.lua#L6) \[experiments\] · Time, approaching, experiments, reprieve, running, chance · directions |
| event\_say · 2>7 | e.language == 17 and player:GetLanguageSkill(17) \>= 100 → e.message:findi("experiments") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zadyr_Moralin.lua#L8) \[slaves\] · Prince, traitor-elves, experimented, experiments, opportunity, underground · hunt, standing |
| event\_say · 2>9 | e.language == 17 and player:GetLanguageSkill(17) \>= 100 → e.message:findi("slaves") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zadyr_Moralin.lua#L10) \[rituals\] · House, hard-working, incantations, opportunity, harnessed, proceeded |
| event\_say · 2>11 | e.language == 17 and player:GetLanguageSkill(17) \>= 100 → e.message:findi("rituals") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zadyr_Moralin.lua#L12) \[victories\] · Upon, decisiveness, captivation, preparation, separation, subject's · trade |
| event\_say · 2>13 | e.language == 17 and player:GetLanguageSkill(17) \>= 100 → e.message:findi("victories") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zadyr_Moralin.lua#L14) \[justice\] · Against, Yet, Prince's, Elves, traitor-elves, foolishness, life-force, new-found, energies · request |
| event\_say · 2>15 | e.language == 17 and player:GetLanguageSkill(17) \>= 100 → e.message:findi("justice") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zadyr_Moralin.lua#L16) Banished, Without, Even, incantations, constantly, underworld, criminal, reminded |
| event\_say · 18 | otherwise | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zadyr_Moralin.lua#L19) understand, appear |

## T02972

**Zakis Var Sl-tad** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zakis_Var_Sl-tad.lua)

NPC candidates 201340

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zakis_Var_Sl-tad.lua#L8) Iksar, surprisingly, amusement, seemingly, suffering, constant · directions, question · variable |

## T02973

**Zayenaekk** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zayenaekk.lua)

NPC candidates 201281

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("Hail") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zayenaekk.lua#L8) Zayenaekk, Murdunk, Tribunal, Move, formerly, prisoner, crossed, nothing, servant · variable |

## T02974

**Zenoux** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zenoux.lua)

NPC candidates 201348

**Inputs** · hail / distant one

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.language == 22 and player:GetLanguageSkill(22) == 100 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zenoux.lua#L4) \[distant ones\] · Mortal, understand, grimoire, against, distant, silence |
| event\_say · 2>5 | e.language == 22 and player:GetLanguageSkill(22) == 100 → e.message:findi("distant one") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zenoux.lua#L6) Limbo, Fetch, Hurry, existence, reckoning, grimoire, learning, bidding · request, gratitude · variable |
| event\_say · 8 | otherwise | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/pojustice/Zenoux.lua#L9) understand, appear |

