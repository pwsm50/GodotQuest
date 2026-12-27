# highpasshold · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a shady Highpass citizen](#i02955) · [a smuggler](#i02956) · [Alhareen the Just](#i02927) · [Anson McBale](#i02928) · [Barn Bloodstone](#i02929) · [Bartender](#i02930) · [Beef](#i02931) · [Breck Damison](#i02932) · [Bryan McGee](#i02933) · [Captain Ashlan](#i02934) · [Captain Orben](#i02935) · [Crenn Salbet](#i02936) · [Cyrla Shadowstepper](#i02937) · [Dalishea](#i02938) · [Dovik Greenbane](#i02939) · [Dyllin Starsine](#i02940) · [Falyn Farreach](#i02941) · [Guard Becker](#i02942) · [Guard Ranlem](#i02943) · [Guard Stald](#i02944) · [Jovan](#i02926) · [Kaden Gron](#i02945) · [Mardon Smith](#i02946) · [Marlin Shirtov](#i02947) · [Mutt Rootlit](#i02948) · [Prak](#i02949) · [Scar](#i02950) · [Shumpi Wimahnn](#i02951) · [Stanos Herkanor](#i02952) · [Volunteer Delharn](#i02953) · [Wres Corber](#i02954)

## I02955

**a shady Highpass citizen** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/a_shady_Highpass_citizen.lua)

NPC candidates 407074

**Inputs** · hail / one / two / three

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>4 | player:Class() == "Rogue" → e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/a_shady_Highpass_citizen.lua#L5) \[done / One / two / three\] · Tiger's, Roar, Antonica, Best, Norrath, Stanos, ingratiate, interested, completed, business, gorgeous · question · variable |
| event\_say · 2>6 | player:Class() == "Rogue" → e.message:findi("one") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/a_shady_Highpass_citizen.lua#L7) However, Casino, Trade, Play, Everybody, Act, Don't, perpetrators, trustworthy', influential, mercenaries, shoulders · request, gratitude, trade, standing, question |
| event\_say · 2>8 | player:Class() == "Rogue" → e.message:findi("two") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/a_shady_Highpass_citizen.lua#L9) Fabulous, There's, Nichols, Luclinite, Stanos, Right, That's, incarcerated, continues, probably, reliable, shipment · request, directions |
| event\_say · 2>10 | player:Class() == "Rogue" → e.message:findi("three") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/a_shady_Highpass_citizen.lua#L11) Crow, Qeynos, Fortunately, Highpass, That's, heightened, understand, deliverer, expecting, increased · question · variable • SummonItem Sealed Silver Package #9816 |
| event\_spawn · - | — | set\_timer "timecheck", 30 \* 1000 |
| event\_spawn · - | — | set\_timer "additem", 1 \* 1000 |
| event\_timer · 24>27 | e.timer == "timecheck" → zone\_time\["zone\_hour"\] == 19 | depop\_with\_timer |
| event\_timer · 31 | e.timer == "additem" | stop\_timer "additem" |

## I02956

**a smuggler** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/a_smuggler.lua)

NPC candidates 407007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/a_smuggler.lua#L3) Time · conflict · variable |
| event\_signal · 8 | e.signal == 1 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/a_smuggler.lua#L9) boss |
| event\_signal · 8>11 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## I02927

**Alhareen the Just** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Alhareen_the_Just.lua)

NPC candidates 407081

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Alhareen_the_Just.lua#L3) Alhareen, Tribunal, Judge, Sent, Realm, Heroes, adjudicator, recognition, bestowing, servant, divine · gratitude, greeting, standing · variable |

## I02928

**Anson McBale** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Anson_McBale.lua)

NPC candidates 407060

**Inputs** · hail / see stanos \| Rogue

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8>9 | fac \<= 5 → e.message:findi("hail") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Anson_McBale.lua#L10) Yeah, Whacha, suspiciously, looks · question |
| event\_say · 8>11 | fac \<= 5 → e.message:findi("see stanos") and class == "Rogue" | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Anson_McBale.lua#L12) important, better • unique\_spawn Stanos\_Herkanor · 5088, 0, 0, 336, 10, 45, 450 |
| event\_say · 15 | otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Anson_McBale.lua#L16) likes · standing |
| event\_trade · 22 | player:Class() == "Rogue" and Stanos' Pouch #28014 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Anson_McBale.lua#L23) Stanos, expecting, inspect, coins • [L31 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Anson_McBale.lua#L31) 35, Anson, platinum, receive, mcbale · trade • Faction Highpass Guards #332 50 • Faction Carson McCabe #329 7 • Faction Merchants of Highpass #331 7 • Faction Corrupt Qeynos Guards #230 2 • Faction The Freeport Militia #330 2 • AddEXP 500 • AddMoneyToPP 0, 0, 0, 35, true • spawn2 Stanos\_Herkanor · 5088, 0, 0, 336, 10, 45, 450 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 39 | e.signal == 1 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Anson_McBale.lua#L40) boss |
| event\_signal · 39>42 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |
| event\_signal · 45 | e.signal == 2 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Anson_McBale.lua#L46) Vilnius, always, talent, wonder, knows, trust · standing, question • signal Stanos\_Herkanor · 5088, 1 |

## I02929

**Barn Bloodstone** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Barn_Bloodstone.lua)

NPC candidates 407061

**Inputs** · hail / blackburrow stout / golden rooster

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Barn_Bloodstone.lua#L3) \[Golden Rooster\] · Golden, Rooster, village, little, alive, place, came |
| event\_say · 4 | e.message:findi("blackburrow stout") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Barn_Bloodstone.lua#L5) Blackburrow, Stout, Rooster, available, another, special, finest, gnolls |
| event\_say · 6 | e.message:findi("golden rooster") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Barn_Bloodstone.lua#L7) \[Blackburrow Stout\] · Golden, Rooster, Highpass, Blackburrow, Stout, gambling, happens, finest, serves, house |

## I02930

**Bartender** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Bartender.lua)

NPC candidates 407052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Bartender.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## I02931

**Beef** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Beef.lua)

NPC candidates 407027

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Beef.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |
| event\_signal · 8 | e.signal == 2 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Beef.lua#L9) Gets, moving, smash, pulp |
| event\_signal · 10 | e.signal == 3 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Beef.lua#L11) Yoo, Mister, Axe, Hehehe, bwahaha, werk |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Beef.lua#L17) Dis, getting, boss', table |

## I02932

**Breck Damison** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Breck_Damison.lua)

NPC candidates 407056

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Breck_Damison.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## I02933

**Bryan McGee** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Bryan_McGee.lua)

NPC candidates 407025

**Inputs** · hail / oblong bottle / never stop chopping

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Bryan_McGee.lua#L4) atmosphere, downstairs, return, enjoy, busy · request • signal Beef · 407027, 2 |
| event\_say · 6 | e.message:findi("oblong bottle") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Bryan_McGee.lua#L7) Turgin, Swillfod, Freeport, memories, oblivion, spouting, bottle, finest |
| event\_say · 8 | e.message:findi("never stop chopping") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Bryan_McGee.lua#L9) Funny, shorter, thought, return, traded, let's · request |
| event\_trade · 16 | Never Stop Chopping #12366 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Bryan_McGee.lua#L17) \[Oblong Bottle\] · Inside, Lendel's, Grand, Lager, Gator, Gulp, Ale, Blackburrow, Swig, Tunare's, Finest, Underfoot, Triple, Bock · request, directions, conflict • SummonItem Bottle Crate #17984 • Faction Coalition of Tradefolk Underground #336 10 • Faction Coalition of Tradefolk #229 10 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • AddEXP 15000 • signal Beef · 407027, 3 |
| event\_trade · 28 | Case of Spirits #12365 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Bryan_McGee.lua#L29) Don't, Axe, acquired, actually, promised, believe, doesn't • SummonItem Gem of Stamina #12348 • Faction Coalition of Tradefolk Underground #336 25 • Faction Coalition of Tradefolk #229 25 • Faction Carson McCabe #329 2 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 3 • AddEXP 15000 • GiveCash 0, 0, 0, 7 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 44 | e.signal == 1 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Bryan_McGee.lua#L45) boss |
| event\_signal · 44>47 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## I02934

**Captain Ashlan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Ashlan.lua)

NPC candidates 407069

**Inputs** · hail / job / volunteer / orc

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Ashlan.lua#L6) \[volunteers / job / orc raids\] · Captain, Ashlan, Highpass, Guards, East, Gate, volunteers, traveler, lately, raids, watch · directions, greeting |
| event\_say · 7>8 | fac \< 7 → e.message:findi("job") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Ashlan.lua#L9) \[Volunteer Watch\] · Volunteer, Watch, short-handed, usual, we're · question |
| event\_say · 7>10 | fac \< 7 → e.message:findi("volunteer") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Ashlan.lua#L11) \[orc raids / orcs\] · Volunteer, Watch, Highpass, Since, depending, becoming, frequent, guards, entry · hunt, trade |
| event\_say · 7>12 | fac \< 7 → e.message:findi("orc") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Ashlan.lua#L13) \[Volunteer Watch\] · Kithicor, Woods, Small, East, Gate, Without, Volunteer, Watch, Highpass, frequently, territory, probably, helping, overrun · directions |
| event\_say · 15 | otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Ashlan.lua#L16) deal |
| event\_trade · 29 | Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 |  |
| event\_trade · 31 | Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 |  |
| event\_trade · 33 | Orc Scalp #13791 + Orc Scalp #13791 |  |
| event\_trade · 35 | Orc Scalp #13791 |  |
| event\_trade · 39>40 | scalp \> 0 → fac \< 7 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Ashlan.lua#L46) Maybe, sometime, work · question • Faction Highpass Guards #332 2 • Faction Carson McCabe #329 1 • Faction Merchants of Highpass #331 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • AddEXP 30 • GiveCash random\_copper, random\_silver, random\_gold, random\_plat |
| event\_trade · 39>57 | scalp \> 0 → otherwise | [L58 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Ashlan.lua#L58) beings |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02935

**Captain Orben** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Orben.lua)

NPC candidates 407096

**Inputs** · hail / job / volunteer / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Orben.lua#L6) \[volunteers / job / gnoll raids\] · Captain, Orben, Highpass, Guards, West, Gate, volunteers, traveler, lately, gnoll, raids · directions, greeting |
| event\_say · 7>8 | fac \< 7 → e.message:findi("job") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Orben.lua#L9) \[Volunteer Watch\] · Volunteer, Watch, short-handed, usual, we're · question |
| event\_say · 7>10 | fac \< 7 → e.message:findi("volunteer") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Orben.lua#L11) \[gnoll raids / gnolls\] · Volunteer, Watch, Highpass, Since, depending, becoming, frequent, gnolls, guards · hunt, trade |
| event\_say · 7>12 | fac \< 7 → e.message:findi("gnoll") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Orben.lua#L13) \[Volunteer Watch\] · Mucktail, Gnolls, Karanas, Small, West, Gate, Without, Volunteer, Watch, Highpass, frequently, territory, probably, helping · directions |
| event\_say · 15 | otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Orben.lua#L16) deal |
| event\_trade · 26 | fac \>= 7 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Orben.lua#L27) beings • return\_items NPC, player, e.trade |
| event\_trade · 32 | Gnoll Scalp #13792 + Gnoll Scalp #13792 + Gnoll Scalp #13792 + Gnoll Scalp #13792 |  |
| event\_trade · 34 | Gnoll Scalp #13792 + Gnoll Scalp #13792 + Gnoll Scalp #13792 |  |
| event\_trade · 36 | Gnoll Scalp #13792 + Gnoll Scalp #13792 |  |
| event\_trade · 38 | Gnoll Scalp #13792 |  |
| event\_trade · 42>43 | scalp \> 0 → fac \< 7 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Orben.lua#L49) Maybe, sometime, work · question • Faction Highpass Guards #332 1 • Faction Carson McCabe #329 1 • Faction Merchants of Highpass #331 1 • Faction Corrupt Qeynos Guards #230 2 • Faction The Freeport Militia #330 1 • AddEXP 1000 • GiveCash random\_copper, random\_silver, random\_gold, random\_plat |
| event\_trade · 42>60 | scalp \> 0 → otherwise | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Captain_Orben.lua#L61) beings |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02936

**Crenn Salbet** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Crenn_Salbet.lua)

NPC candidates 407051

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Crenn_Salbet.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## I02937

**Cyrla Shadowstepper** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Cyrla_Shadowstepper.lua)

NPC candidates 407063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Cyrla_Shadowstepper.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## I02938

**Dalishea** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Dalishea.lua)

NPC candidates 407032

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Dalishea.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## I02939

**Dovik Greenbane** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Dovik_Greenbane.lua)

NPC candidates 407057

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Dovik_Greenbane.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## I02940

**Dyllin Starsine** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Dyllin_Starsine.lua)

NPC candidates 407018

**Inputs** · hail / testament of vanear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Dyllin_Starsine.lua#L3) change, spare, okay · question |
| event\_say · 4 | e.message:findi("testament of vanear") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Dyllin_Starsine.lua#L5) Guard, Dyllin, 30, Testament, Vanear, Over, heard, body, dead, lost, page · question • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02941

**Falyn Farreach** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Falyn_Farreach.lua)

NPC candidates 407088

**Inputs** · hail / never stop chopping

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Falyn_Farreach.lua#L3) Top, World, welcome, newest, pass, shop · greeting |
| event\_say · 4 | e.message:findi("never stop chopping") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Falyn_Farreach.lua#L5) Highpass, Lumberjack, Pale, Ale, chopping, engraved, remember, citizen, special · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02942

**Guard Becker** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Guard_Becker.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Guard_Becker.lua#L3) Time · conflict · variable |

## I02943

**Guard Ranlem** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Guard_Ranlem.lua)

NPC candidates 407010

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Guard_Ranlem.lua#L3) Time · conflict · variable |

## I02944

**Guard Stald** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Guard_Stald.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Guard_Stald.lua#L3) Time · conflict · variable |

## I02926

**Jovan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/%2523Jovan.lua)

NPC candidates 407013

**Inputs** · hail / tonic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/%2523Jovan.lua#L4) Tumpy's, Tonic, spinning, wouldn't, always, gnoll, thing · request |
| event\_say · 5 | e.message:findi("tonic") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/%2523Jovan.lua#L6) Tumpy, Irontoe, Kaladim, King's, Court, anything, special, you've, brews, drink · request |
| event\_trade · 13 | Tumpy Tonic #12114 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/%2523Jovan.lua#L14) thhhhat'thh, betterr, thithhh, slurp, burp • SummonItem Icon of the Fervent #19006 • AddEXP 1000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02945

**Kaden Gron** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Kaden_Gron.lua)

NPC candidates 407048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Kaden_Gron.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## I02946

**Mardon Smith** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Mardon_Smith.lua)

NPC candidates 407058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Mardon_Smith.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## I02947

**Marlin Shirtov** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Marlin_Shirtov.lua)

NPC candidates 407107

**Inputs** · hail / mistress anna / princess lenya thex

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Marlin_Shirtov.lua#L4) Mistress, Anna, requested, quickly, service, comes, leave · standing, question |
| event\_say · 5 | e.message:findi("mistress anna") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Marlin_Shirtov.lua#L6) Mistress, Anna, Until, 9, 6, continue, ex-lover, mourning, assures, always |
| event\_say · 7 | e.message:findi("princess lenya thex") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Marlin_Shirtov.lua#L8) Princess, Lenya, Maybe, Qeynos, Mistress, Anna, Lenya's, shackles, courage, evening, special, venture · request, trade, question |
| event\_trade · 15 | Silk Evening Tunic #13352 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Marlin_Shirtov.lua#L16) Mistress, Anna, Princess, Lenya's, stunning, evening, tunic, cell, hero • SummonItem Brass Key #20008 • Faction Merchants of Highpass #331 10 • Faction Highpass Guards #332 10 • Faction Carson McCabe #329 10 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02948

**Mutt Rootlit** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Mutt_Rootlit.lua)

NPC candidates 407062

**Inputs** · hail / Barn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Mutt_Rootlit.lua#L3) \[Barn\] · Barn, instructed, strangers, converse, stranger, talk · greeting |
| event\_say · 4 | e.message:findi("Barn") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Mutt_Rootlit.lua#L5) Barn, Freeport, streets, saved, evil, hero, life |

## I02949

**Prak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Prak.lua)

NPC candidates 407049

**Inputs** · hail / rid of stald

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Prak.lua#L4) Yeah, Prak, Golden, Rooster, King's, Court, excitement, co-owner, imported, looking, thirsty · greeting |
| event\_say · 5 | e.message:findi("rid of stald") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Prak.lua#L6) Zannsin, Stald, anything, special, chance, follow, patrol · request, standing, question |
| event\_trade · 13 | Letter for Prak #18795 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Prak.lua#L14) \[you could get rid of Stald\] · Hmm, Carson's, Stald, Carson, eliminating, possible, doesn't, quickly, quietly · question • Faction Carson McCabe #329 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Ring of Scale #304 -10 • Faction Highpass Guards #332 10 • Faction Merchants of Highpass #331 10 • AddEXP 500 |
| event\_trade · 22 | Stald's Badge #13793 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Prak.lua#L23) Zannsin, assistance, problem', return, reward, taking · request, gratitude · variable • SummonItem Message to Zannsin #18028 • Faction Carson McCabe #329 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Ring of Scale #304 -10 • Faction Highpass Guards #332 10 • Faction Merchants of Highpass #331 10 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 37 | e.signal == 1 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Prak.lua#L38) boss |
| event\_signal · 37>40 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## I02950

**Scar** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Scar.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Scar.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## I02951

**Shumpi Wimahnn** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Shumpi_Wimahnn.lua)

Empty file. No dialogue inferred.

## I02952

**Stanos Herkanor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua)

NPC candidates 5088

**Inputs** · hail / who are you / the circle / deal / story / joren / general / hanns / father's murder / your head / tools / clear your name / I killed Renux

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → player:HasItem(11057) and rogue\_epic.Fatestealer == nil | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L7) consider, company, prodigy, returns, always · variable • [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L9) Seek, associates, handshake, speaking, yourself, another · directions, warning · variable • set\_global "Fatestealer", "1", 5, "F" |
| event\_say · 5>10 | e.message:findi("hail") → rogue\_epic.Fatestealer ~= nil | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L11) Seek, associates, handshake, speaking, yourself, another · directions, warning · variable |
| event\_say · 5>12 | e.message:findi("hail") → otherwise | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L13) Circle, Hanns, Vilnius, anymore, daggers, furious, looking, course · standing • signal Anson\_McBale · 407060, 2 |
| event\_say · 16 | e.message:findi("who are you") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L17) \[the Circle\] · Circle, Qeynos, 30, chuckle, answer, aren't, isn't, story · question · variable • [L17 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L17) Circle |
| event\_say · 18 | e.message:findi("the circle") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L19) Circle, Unseen, Hands, collection, murderers, anywhere, artists, largest |
| event\_say · 20 | e.message:findi("deal") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L21) \[story\] · Aye, Vilnius, anymore, daggers, looking, course, decide · variable • [L21 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L21) story |
| event\_say · 22 | e.message:findi("story") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L23) \[General  /  Joren  /  tools\] · Johann, Krieghor, Circle, Teir, Dal, General, Joren, Qeynos, Had, second-in-command, assassinate, ambassador, alliance, deterred · hunt · variable • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L23) General • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L23) Joren • [L23 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L23) tools |
| event\_say · 24 | e.message:findi("joren") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L25) \[tools\] · Joren, King, Felwithe, Teir'dal, General, companion, possible, abandon, certain, crafted · hunt, conflict · variable • [L25 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L25) tools |
| event\_say · 26 | e.message:findi("general") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L27) General, Generalship, Knowing, identity, smallest, greatly, learned, amount · conflict, question |
| event\_say · 28 | e.message:findi("hanns") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L29) \[Johann /  father's murder  /  your head my head\] · Hanns, Krieghor, Johann, Circle, Qeynos, father's, talented, control, killers, revenge · conflict · variable • [L29 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L29) father's, murder • [L29 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L29) head |
| event\_say · 30 | e.message:findi("father's murder") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L31) \[your head my head\] · Johann, Krieghor, Hanns, Krieghor's, Circle, responsible, discover, became, father, killed · conflict · variable • [L31 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L31) head |
| event\_say · 32 | e.message:findi("your head") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L33) Aye, Hanns, personally, foolish, wasting, facing, naught · variable |
| event\_say · 34 | e.message:findi("tools") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L35) \[clear your name clear my name\] · Aided, Teir, Dal, Hanns, enchantments, assassin, fearsome, teir'dal, appears · hunt · variable • [L35 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L35) clear |
| event\_say · 36 | e.message:findi("clear your name") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L37) Johann, Hanns, First, Kaladim, Neriak, Founy, Tani, Steal, Anson, guildmasters, importance, entrusted, recovered, document · request, directions, standing • DoAnim 64 |
| event\_say · 39 | e.message:findi("I killed Renux") | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L40) Renux, Ravens, Hanns, matchless, reckoning, believed, evidence, imagine · request, question • Faction Highpass Guards #332 -500 |
| event\_trade · 48 | Stained Parchment Top #28010 + Stained Parchment Bottom #28011 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L49) Excellent, Damnation, Curse, Seek, Eldreth, Erudite, Erudin, parchment, complete, decipher, document, language · request, directions • SummonItem Combined Parchment #28012 • Faction Highpass Guards #332 5 • Faction Carson McCabe #329 10 • Faction Merchants of Highpass #331 5 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • AddEXP 500 • depop |
| event\_trade · 59 | General's Pouch #28013 + Jagged Diamond Dagger #7506 + Cazic Quill #7505 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L60) Hanns, Even, Bristlebane, Innoruuk's, Ironic, confront, evidence, grateful, redeemed, wretched · request, gratitude, standing, question · variable • SummonItem Ragebringer #11057 • Faction Highpass Guards #332 5 • Faction Carson McCabe #329 10 • Faction Merchants of Highpass #331 5 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • AddEXP 10000 • depop |
| event\_trade · 70 | Translated Parchment #18961 | [L71 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L71) Aha, General, Anson's, Kithicor, Hanns, Vilnius, assassination, interesting, investigate, originator, documents · request, hunt, directions • SummonItem Sealed Box #28057 • Faction Highpass Guards #332 5 • Faction Carson McCabe #329 10 • Faction Merchants of Highpass #331 5 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • AddEXP 500 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 86 | e.signal == 1 | [L87 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L87) \[deal  /  story\] · Anson, Vilnius, anymore, daggers, looking, course, decide · variable • [L87 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L87) deal • [L87 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Stanos_Herkanor.lua#L87) story |
| event\_spawn · - | — | set\_timer "depop", 10 \* 60 \* 1000 |
| event\_timer · 96 | e.timer == "depop" | depop |
| event\_timer · 99 | e.timer == "call\_help" | CallHelp CallHelp |
| CallHelp · - | — | signal StanosFriends\[i\], 1 |
| event\_combat · 115 | e.joined | CallHelp CallHelp • set\_timer "call\_help", 330000 |
| event\_combat · 119 | otherwise | stop\_timer "call\_help" |

## I02953

**Volunteer Delharn** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Volunteer_Delharn.lua)

NPC candidates 407067

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Volunteer_Delharn.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Volunteer_Delharn.lua#L9) \[Freeport\] · Delharn, Freeport, Highpass, honorable, passing, figure, pretty, trying · greeting, trade |

## I02954

**Wres Corber** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Wres_Corber.lua)

NPC candidates 407040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpasshold/Wres_Corber.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

