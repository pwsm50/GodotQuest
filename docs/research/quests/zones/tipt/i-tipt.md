# tipt · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a devastating pooka](#i07290) · [a kyv eyecollector](#i07291) · [a kyv heartstriker](#i07292) · [aneuk trigger](#i07289) · [Clockwork Scout Model XIII](#i07284) · [Garjah Zotaki](#i07285) · [Kyv Heartstriker Jhiru](#i07286) · [Master Stonespiritist Okkanu](#i07287) · [player](#i07293) · [Rikabi the Riddler](#i07288) · [script init](#i07294) · [zone status](#i07295)

## I07290

**a devastating pooka** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/a_devastating_pooka.lua)

NPC candidates 289037

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · - | — | [L2 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/a_devastating_pooka.lua#L2) devastating, cackles, ground, falls, pooka |

## I07291

**a kyv eyecollector** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/a_kyv_eyecollector.lua)

NPC candidates 289014

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 6 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 9 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 16>18 | e.timer == "casting" → roll \>= 50 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/a_kyv_eyecollector.lua#L19) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 16>18>21 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>23 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>26 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>30 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>35 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>41 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I07292

**a kyv heartstriker** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/a_kyv_heartstriker.lua)

NPC candidates 289003

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_next\_hp\_event 45 |
| event\_hp · 6 | e.hp\_event == 45 | set\_timer "casting", 20 \* 1000 • set\_next\_inc\_hp\_event 45 |
| event\_hp · 9 | e.inc\_hp\_event == 45 | stop\_timer "casting" • set\_next\_hp\_event 45 |
| event\_timer · 16>18 | e.timer == "casting" → roll \>= 50 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/a_kyv_heartstriker.lua#L19) releases, arrows, volley • set\_timer "casting", 20 \* 1000 |
| event\_timer · 16>18>21 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 1 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>23 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 2 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>26 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 3 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>30 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 4 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>35 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 5 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |
| event\_timer · 16>18>41 | e.timer == "casting" → roll \>= 50 → hate\_list ~= nil and tonumber(hate\_list) == 6 | CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom • CastedSpellFinished eq.ChooseRandom(4850, 4849, 4851), NPC.HateRandom |

## I07289

**aneuk trigger** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523aneuk_trigger.lua)

NPC candidates 289047

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "check\_proximity", 2000 |
| event\_timer · 8 | e.timer == "check\_proximity" and #NPC:GetClientsInProximity(150) \>= 1 | [L9 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523aneuk_trigger.lua#L9) Strange, Utmost, snapping, noises, bones, reach, smoke • depop |

## I07284

**Clockwork Scout Model XIII** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Clockwork_Scout_Model_XIII.lua)

Empty file. No dialogue inferred.

## I07285

**Garjah Zotaki** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Garjah_Zotaki.lua)

NPC candidates 289033

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Garjah_Zotaki.lua#L3) weak-willed, impressed, blessing, courage, eternal · request, directions, standing · variable |

## I07286

**Kyv Heartstriker Jhiru** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Kyv_Heartstriker_Jhiru.lua)

NPC candidates 289000

**Inputs** · e.self:GetY()

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | box box 2400, 2100, 420, 900 |
| event\_combat · 6 | e.joined | set\_timer "check\_leash", 1000 |
| event\_combat · 8 | otherwise | stop\_timer "check\_leash" |
| event\_timer · 17 | not leashed and not leash\_box:contains(NPC.X, NPC.Y) | [L18 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Kyv_Heartstriker_Jhiru.lua#L18) redoubles, efforts, gnashes, anger, teeth · hunt · variable |
| event\_death\_complete · - | — | stop\_timer "check\_leash" |
| event\_death\_complete · - | — | spawn2 #Master\_Stonespiritist\_Okkanu · 289032, 0, 0, 1408, 2111, 731.73, 261 |

## I07287

**Master Stonespiritist Okkanu** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Master_Stonespiritist_Okkanu.lua)

NPC candidates 289032

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8>10 | e.message:findi("hail") → has\_kodtaz\_access | [L11 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Master_Stonespiritist_Okkanu.lua#L11) Okkanu, strength, already, further, afraid, assist |
| event\_say · 8>12 | e.message:findi("hail") → otherwise | [L14 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Master_Stonespiritist_Okkanu.lua#L14) Okkanu, understand, dangerous, ancient, bravery, notable · standing • [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Master_Stonespiritist_Okkanu.lua#L15) Seek, High, Priest's, Scribe, information, character, temporary, gained, flag · directions |
| event\_say · 8>12>17 | e.message:findi("hail") → otherwise → has\_tipt\_access | set\_data tipt\_flag\_key, "1" • set\_global "god\_kodtaz\_access", "1", 5, "F" |
| event\_say · 8>12>20 | e.message:findi("hail") → otherwise → otherwise | set\_data tipt\_flag\_key, "T" |

## I07293

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 3>6 | door\_id == 3 → NPC.Inventory:HasItem(54083, 1, 2) ~= -1 | [L7 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/player.lua#L7) grinding, opens, stone |
| event\_click\_door · 3>8 | door\_id == 3 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/player.lua#L9) Despite, barricade, efforts, solid |
| event\_click\_door · 11>12 | door\_id == 4 → e.door.LockPick == 0 | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/player.lua#L13) grinding, opens, stone |
| event\_click\_door · 11>14 | door\_id == 4 → otherwise | [L15 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/player.lua#L15) Despite, barricade, efforts, solid |
| event\_click\_door · 17>24 | door\_id == 5 → not has\_temp\_flag and not has\_perm\_flag | [L25 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/player.lua#L25) Master, Stonespiritist, Okkanu, strangely, obelisk, glares, runed, touch |
| event\_combine\_success · 32 | e.recipe\_id == 10344 | [L33 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/player.lua#L33) clockwork, scout's, comes, final, light • spawn2 #Clockwork\_Scout\_Model\_XIII · 290059, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I07288

**Rikabi the Riddler** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua)

NPC candidates 289019

**Inputs** · hail \| mountain \| test \| ready / hail / mountain / test / ready

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L6 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L6) neither, makes, buys, feel, uses |
| file · - | — | [L11 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L11) hand, held, left |
| file · - | — | [L16 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L16) Easily, beaten, drive, free, love |
| file · - | — | [L21 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L21) always, finger, hungry, lick, soon |
| file · - | — | [L26 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L26) Thin, Fat, Wind, devoured, measured, hours, quick, serve |
| file · - | — | [L31 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L31) delicious, whiskers, scales, bears, drink |
| file · - | — | [L36 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L36) Lovely, darkness, delight, lady's, grown, light |
| file · - | — | [L41 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L41) resulting, notably, offered, pierce, pricks |
| file · - | — | [L46 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L46) Nothing, filled, within, empty, moves, point |
| file · - | — | [L51 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L51) moistened, worthless, fulfill, purpose, spirits |
| file · - | — | [L56 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L56) mountains, castles, others, blind, build |
| file · - | — | [L61 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L61) middle-aged, valued, happy, sweet, young |
| file · - | — | [L66 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L66) dust-breaker, arrow-aimer, elements, harshest, scribble |
| file · - | — | [L71 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L71) Searing, celebration, imagination, pitch-black, outburst, moments |
| file · - | — | [L76 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L76) thousand, floats, can't, light, water |
| spawn\_devastating\_pookas · - | — | spawn2 a\_devastating\_pooka · 289037, 0, 0, -264, 2105, 635, 336 |
| spawn\_devastating\_pookas · - | — | spawn2 a\_devastating\_pooka · 289037, 0, 0, -243, 2089, 634, 371 |
| spawn\_devastating\_pookas · - | — | spawn2 a\_devastating\_pooka · 289037, 0, 0, -249, 2075, 635, 387 |
| spawn\_devastating\_pookas · - | — | spawn2 a\_devastating\_pooka · 289037, 0, 0, -254, 2053, 635, 434 |
| spawn\_devastating\_pookas · - | — | spawn2 a\_devastating\_pooka · 289037, 0, 0, -230, 2053, 634, 419 |
| spawn\_devastating\_pookas · - | — | spawn2 a\_devastating\_pooka · 289037, 0, 0, -213, 2080, 635, 379 |
| spawn\_devastating\_pookas · - | — | spawn2 a\_devastating\_pooka · 289037, 0, 0, -215, 2104, 634, 355 |
| spawn\_devastating\_pookas · - | — | spawn2 a\_devastating\_pooka · 289037, 0, 0, -233, 2112, 634, 341 |
| check\_bic · 145 | qglobals.bic and qglobals.bic == "11" | [L147 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L147) Rikabi, Riddler, constructs, people's, besides, passage, seeking · request • SummonItem ? #67551 |
| event\_say · 155>156 | e.message:findi("hail") or e.message:findi("mountain") or e.message:findi("test") or e.message:findi("ready") → not does\_any\_client\_have\_key() | [L157 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L157) Rikabi, Riddler, continue, appears, somehow, unfound, return · request |
| event\_say · 162 | e.message:findi("hail") | [L163 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L163) \[mountain\] · Rikabi, Riddler, Alas, Bah, Today, Step, Plan, treasure-seekers, abomination, followed, memories, mountain · question · variable • [L163 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L163) mountain |
| event\_say · 164 | e.message:findi("mountain") | [L165 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L165) \[test\] · Rikabi, Riddler, Everything, Unfortunately, corrupted, inspired, mountain, passage, remains · variable • [L165 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L165) test |
| event\_say · 166 | e.message:findi("test") | [L167 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L167) \[ready\] · Rikabi, Riddler, Bear, consequences, believe, example, riddles, answer · request · variable • [L167 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L167) ready • spawn\_riddle\_items spawn\_riddle\_items |
| event\_say · 169>170 | e.message:findi("ready") → is\_riddle\_given | [L171 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L171) Rikabi, Riddler, responsibility, already, chances, giving, memory |
| event\_say · 169>172 | e.message:findi("ready") → otherwise | [L174 MessageClose](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L174) Rikabi, Riddler, says · variable • [L175 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L175) variable |
| event\_trade · - | — | get\_riddle\_items\_turned\_in get\_riddle\_items\_turned\_in e.trade |
| event\_trade · 189 | riddle\_item\_count \> 0 | [L190 zone\_emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L190) grinding, unlocks, stone, door, hear |
| event\_trade · 189>193>197 | riddle\_item\_count \> 0 → not is\_riddle\_answered → is\_riddle\_given and riddle\_item\_count == 1 and item1 riddle.item | [L200 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/%2523Rikabi_the_Riddler.lua#L200) variable • check\_bic check\_bic player • SummonItem variable riddle.item |
| event\_trade · 189>193>201 | riddle\_item\_count \> 0 → not is\_riddle\_answered → otherwise | spawn\_devastating\_pookas spawn\_devastating\_pookas |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07294

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "cragbeasts" |
| file · - | — | load\_encounter "ghosts" |

## I07295

**zone status** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/tipt/zone_status.lua)

NPC candidates 289044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| spawn\_keyroom · - | — | spawn2 a\_mastruq\_decapitator · 289042, 0, 0, -747.00, 1515.00, 541.27, 284.00 |
| spawn\_keyroom · - | — | spawn2 get\_random\_ikaav(), 0, 0, -677.00, 1558.00, 541.25, 391.00 • get\_random\_ikaav get\_random\_ikaav |
| spawn\_keyroom · - | — | spawn2 a\_ra\`tuk\_decimator · 289004, 0, 0, -671.00, 1595.00, 542.72, 420.00 |
| spawn\_keyroom · - | — | spawn2 a\_mastruq\_decapitator · 289042, 0, 0, -699.00, 1625.00, 540.89, 233.00 |
| spawn\_keyroom · - | — | spawn2 get\_random\_ikaav(), 0, 0, -750.00, 1598.00, 541.06, 34.00 • get\_random\_ikaav get\_random\_ikaav |
| spawn\_keyroom · - | — | spawn2 get\_random\_aneuk(), 0, 0, -804.00, 1577.00, 542.56, 263.00 • get\_random\_aneuk get\_random\_aneuk |
| spawn\_keyroom · - | — | spawn2 get\_random\_ikaav(), 0, 0, -845.00, 1596.00, 541.17, 276.00 • get\_random\_ikaav get\_random\_ikaav |
| spawn\_keyroom · - | — | spawn2 get\_random\_aneuk(), 0, 0, -889.00, 1559.00, 543.13, 271.00 • get\_random\_aneuk get\_random\_aneuk |
| spawn\_keyroom · - | — | spawn2 a\_ra\`tuk\_decimator · 289004, 0, 0, -889.00, 1510.00, 543.29, 504.00 |
| spawn\_keyroom · - | — | spawn2 a\_mastruq\_decapitator · 289042, 0, 0, -876.00, 1647.00, 541.00, 112.00 |
| spawn\_keyroom · - | — | AddItem ? #54083 · 1 |
| event\_spawn · - | — | spawn2 #aemc\_trigger · 289045, 0, 0, -2011.0, 156.0, 250.75, 15.0 |
| event\_spawn · - | — | spawn2 #ghost\_trigger · 289046, 0, 0, -1489.0, 883.0, 395.50, 125.0 |
| event\_spawn · - | — | spawn2 #aneuk\_trigger · 289047, 0, 0, -792.0, 1396.0, 539.50, 15.0 |
| event\_signal · 48 | e.signal == 1 | spawn\_keyroom spawn\_keyroom |

