# Highpass Hold · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a smuggler](#i02925) · [Alhareen the Just](#i02906) · [Anson McBale](#i02907) · [Barn Bloodstone](#i02908) · [Bryan McGee](#i02909) · [Captain Ashlan](#i02910) · [Captain Orben](#i02911) · [Cyrla Shadowstepper](#i02912) · [Dyllin Starsine](#i02913) · [Falyn Farreach](#i02914) · [Guard Becker](#i02915) · [Guard Ranlem](#i02916) · [Guard Stald](#i02917) · [Jovan](#i02918) · [Marlin Shirtov](#i02919) · [Mutt Rootlit](#i02920) · [Prak](#i02921) · [Shumpi Wimahnn](#i02922) · [Stanos Herkanor](#i02923) · [Volunteer Delharn](#i02924)

## I02925

**a smuggler** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/a_smuggler.lua)

NPC candidates 5019, 5041, 5038, 5018, 5017, 5098, 5042

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/a_smuggler.lua#L3) Time · conflict · variable |
| event\_signal · 8 | e.signal == 1 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/a_smuggler.lua#L9) boss • move\_to 336, 10, 45 |

## I02906

**Alhareen the Just** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Alhareen_the_Just.lua)

NPC candidates 5040

**Inputs** · hail

Source text matches [T01684](../../zones/highpass/t-highpass.md#t01684). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02907

**Anson McBale** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Anson_McBale.lua)

NPC candidates 5037

**Inputs** · hail / see stanos \| Rogue

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9>10 | fac \<= 5 → e.message:findi("hail") | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Anson_McBale.lua#L11) Yeah, Whacha, suspiciously, looks · question |
| event\_say · 9>12 | fac \<= 5 → e.message:findi("see stanos") and class == "Rogue" | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Anson_McBale.lua#L13) important, better • spawn2 Stanos\_Herkanor · 5088, 0, 0, 336, 10, 45, 450 |
| event\_say · 16 | otherwise | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Anson_McBale.lua#L17) likes · standing |
| event\_trade · 23 | player:Class() == "Rogue" and Stanos' Pouch #28014 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Anson_McBale.lua#L24) Stanos, expecting, inspect, coins • [L32 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Anson_McBale.lua#L32) 35, Anson, platinum, receive, mcbale · trade • Faction Highpass Guards #332 50 • Faction Carson McCabe #329 7 • Faction Merchants of Highpass #331 7 • Faction Corrupt Qeynos Guards #230 2 • Faction The Freeport Militia #330 2 • AddEXP 500 • AddMoneyToPP 0, 0, 0, 35, true • spawn2 Stanos\_Herkanor · 5088, 0, 0, 336, 10, 45, 450 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Anson_McBale.lua#L40) Vilnius, always, talent, wonder, knows, trust · standing, question |
| event\_signal · - | — | signal Stanos\_Herkanor · 5088, 0 |

## I02908

**Barn Bloodstone** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Barn_Bloodstone.lua)

NPC candidates 5031

**Inputs** · hail / blackburrow stout / golden rooster

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Barn_Bloodstone.lua#L5) \[Golden Rooster\] · Golden, Rooster, village, little, alive, place, came |
| event\_say · 6 | e.message:findi("blackburrow stout") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Barn_Bloodstone.lua#L7) Blackburrow, Stout, Rooster, available, another, special, finest, gnolls |
| event\_say · 8 | e.message:findi("golden rooster") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Barn_Bloodstone.lua#L9) \[Blackburrow Stout\] · Golden, Rooster, Highpass, Blackburrow, Stout, gambling, happens, finest, serves, house |
| event\_trade · 15 | player:GetFaction(NPC) \< 6 and Blackburrow Stout #13130 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Barn_Bloodstone.lua#L16) Commander, Kane, finally, someone, quick, stout, list · request • SummonItem Bayle List I #18808 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02909

**Bryan McGee** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Bryan_McGee.lua)

NPC candidates 5056

**Inputs** · hail / oblong bottle / never stop chopping

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Bryan_McGee.lua#L4) atmosphere, downstairs, return, enjoy, busy · request |
| event\_say · 5 | e.message:findi("oblong bottle") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Bryan_McGee.lua#L6) Turgin, Swillfod, Freeport, memories, oblivion, spouting, bottle, finest |
| event\_say · 7 | e.message:findi("never stop chopping") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Bryan_McGee.lua#L8) Funny, shorter, thought, return, traded, let's · request |
| event\_trade · 15 | Never Stop Chopping #12366 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Bryan_McGee.lua#L16) \[Oblong Bottle\] · Inside, Lendel's, Grand, Lager, Gator, Gulp, Ale, Blackburrow, Swig, Tunare's, Finest, Underfoot, Triple, Bock · request, directions, conflict • SummonItem Bottle Crate #17984 • Faction Coalition of Tradefolk Underground #336 10 • Faction Coalition of Tradefolk #229 10 • Faction Carson McCabe #329 10 • Faction Corrupt Qeynos Guards #230 10 • Faction The Freeport Militia #330 10 • AddEXP 15000 |
| event\_trade · 25 | Case of Spirits #12365 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Bryan_McGee.lua#L26) Don't, Axe, acquired, actually, promised, believe, doesn't • SummonItem Gem of Stamina #12348 • Faction Coalition of Tradefolk Underground #336 10 • Faction Coalition of Tradefolk #229 10 • Faction Carson McCabe #329 10 • Faction Corrupt Qeynos Guards #230 10 • Faction The Freeport Militia #330 10 • AddEXP 15000 • GiveCash 0, 0, 0, 7 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02910

**Captain Ashlan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Ashlan.lua)

NPC candidates 5013

**Inputs** · hail / job / volunteer / orc

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Ashlan.lua#L6) \[volunteers / job / orc raids\] · Captain, Ashlan, Highpass, Guards, East, Gate, volunteers, traveler, lately, raids, watch · directions, greeting |
| event\_say · 7>8 | fac \< 7 → e.message:findi("job") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Ashlan.lua#L9) \[Volunteer Watch\] · Volunteer, Watch, short-handed, usual, we're · question |
| event\_say · 7>10 | fac \< 7 → e.message:findi("volunteer") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Ashlan.lua#L11) \[orc raids / orcs\] · Volunteer, Watch, Highpass, Since, depending, becoming, frequent, guards, entry · hunt, trade |
| event\_say · 7>12 | fac \< 7 → e.message:findi("orc") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Ashlan.lua#L13) \[Volunteer Watch\] · Kithicor, Woods, Small, East, Gate, Without, Volunteer, Watch, Highpass, frequently, territory, probably, helping, overrun · directions |
| event\_say · 15 | otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Ashlan.lua#L16) deal |
| event\_trade · 25 | Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 |  |
| event\_trade · 27 | Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 |  |
| event\_trade · 29 | Orc Scalp #13791 + Orc Scalp #13791 |  |
| event\_trade · 31 | Orc Scalp #13791 |  |
| event\_trade · 35>36 | scalp \> 0 → fac \< 7 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Ashlan.lua#L42) Maybe, sometime, work · question • Faction Highpass Guards #332 2 • Faction Carson McCabe #329 1 • Faction Merchants of Highpass #331 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • AddEXP 30 • GiveCash random\_copper, random\_silver, random\_gold, random\_plat |
| event\_trade · 35>53 | scalp \> 0 → otherwise | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Ashlan.lua#L54) beings |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02911

**Captain Orben** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Orben.lua)

NPC candidates 5036

**Inputs** · hail / job / volunteer / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Orben.lua#L6) \[volunteers / job / gnoll raids\] · Captain, Orben, Highpass, Guards, West, Gate, volunteers, traveler, lately, gnoll, raids · directions, greeting |
| event\_say · 7>8 | fac \< 7 → e.message:findi("job") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Orben.lua#L9) \[Volunteer Watch\] · Volunteer, Watch, short-handed, usual, we're · question |
| event\_say · 7>10 | fac \< 7 → e.message:findi("volunteer") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Orben.lua#L11) \[gnoll raids / gnolls\] · Volunteer, Watch, Highpass, Since, depending, becoming, frequent, gnolls, guards · hunt, trade |
| event\_say · 7>12 | fac \< 7 → e.message:findi("gnoll") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Orben.lua#L13) \[Volunteer Watch\] · Mucktail, Gnolls, Karanas, Small, West, Gate, Without, Volunteer, Watch, Highpass, frequently, territory, probably, helping · directions |
| event\_say · 15 | otherwise | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Orben.lua#L16) deal |
| event\_trade · 26 | fac \>= 7 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Orben.lua#L27) beings • return\_items NPC, player, e.trade |
| event\_trade · 32 | Gnoll Scalp #13792 + Gnoll Scalp #13792 + Gnoll Scalp #13792 + Gnoll Scalp #13792 |  |
| event\_trade · 34 | Gnoll Scalp #13792 + Gnoll Scalp #13792 + Gnoll Scalp #13792 |  |
| event\_trade · 36 | Gnoll Scalp #13792 + Gnoll Scalp #13792 |  |
| event\_trade · 38 | Gnoll Scalp #13792 |  |
| event\_trade · 42>43 | scalp \> 0 → fac \< 7 | [L52 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Orben.lua#L52) Maybe, sometime, work · question • Faction Highpass Guards #332 1 • Faction Carson McCabe #329 1 • Faction Merchants of Highpass #331 1 • Faction Corrupt Qeynos Guards #230 2 • Faction The Freeport Militia #330 1 • AddEXP 25 • GiveCash copper, silver, gold, platinum |
| event\_trade · 42>63 | scalp \> 0 → otherwise | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Captain_Orben.lua#L64) beings |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02912

**Cyrla Shadowstepper** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Cyrla_Shadowstepper.lua)

NPC candidates 5107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Cyrla_Shadowstepper.lua#L3) boss • move\_to 336, 10, 45 |

## I02913

**Dyllin Starsine** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Dyllin_Starsine.lua)

NPC candidates 5015

**Inputs** · hail / testament of vanear

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Dyllin_Starsine.lua#L3) change, spare, okay · question |
| event\_say · 4 | e.message:findi("testament of vanear") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Dyllin_Starsine.lua#L5) Guard, Dyllin, 30, Testament, Vanear, Over, heard, body, dead, lost, page · question • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02914

**Falyn Farreach** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Falyn_Farreach.lua)

NPC candidates 5024

**Inputs** · hail / never stop chopping

Source text matches [T01700](../../zones/highpass/t-highpass.md#t01700). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02915

**Guard Becker** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Guard_Becker.lua)

NPC candidates 5125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Guard_Becker.lua#L3) Time · conflict · variable |

## I02916

**Guard Ranlem** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Guard_Ranlem.lua)

NPC candidates 5000

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Guard_Ranlem.lua#L3) Time · conflict · variable |

## I02917

**Guard Stald** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Guard_Stald.lua)

NPC candidates 5119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Guard_Stald.lua#L3) Time · conflict · variable |

## I02918

**Jovan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Jovan.lua)

NPC candidates 5049

**Inputs** · hail / tonic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Jovan.lua#L4) Tumpy's, Tonic, spinning, wouldn't, always, gnoll, thing · request |
| event\_say · 5 | e.message:findi("tonic") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Jovan.lua#L6) Tumpy, Irontoe, Kaladim, King's, Court, anything, special, you've, brews, drink · request |
| event\_trade · 13 | Tumpy Tonic #12114 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Jovan.lua#L14) thhhhat'thh, betterr, thithhh, slurp, burp • SummonItem Icon of the Fervent #19006 • AddEXP 1000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02919

**Marlin Shirtov** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Marlin_Shirtov.lua)

NPC candidates 5131

**Inputs** · hail / mistress anna / princess lenya thex

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Marlin_Shirtov.lua#L4) Mistress, Anna, requested, quickly, service, comes, leave · standing, question |
| event\_say · 5 | e.message:findi("mistress anna") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Marlin_Shirtov.lua#L6) Mistress, Anna, Until, 9, 6, continue, ex-lover, mourning, assures, always |
| event\_say · 7 | e.message:findi("princess lenya thex") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Marlin_Shirtov.lua#L8) Princess, Lenya, Maybe, Qeynos, Mistress, Anna, Lenya's, shackles, courage, evening, special, venture · request, trade, question |
| event\_trade · 15 | Silk Evening Tunic #13352 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Marlin_Shirtov.lua#L16) Mistress, Anna, Princess, Lenya's, stunning, evening, tunic, cell, hero • SummonItem Brass Key #20008 • Faction Merchants of Highpass #331 10 • Faction Highpass Guards #332 10 • Faction Carson McCabe #329 10 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02920

**Mutt Rootlit** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Mutt_Rootlit.lua)

NPC candidates 5026

**Inputs** · hail / Barn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Mutt_Rootlit.lua#L3) \[Barn\] · Barn, instructed, strangers, converse, stranger, talk · greeting |
| event\_say · 4 | e.message:findi("Barn") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Mutt_Rootlit.lua#L5) Barn, Freeport, streets, saved, evil, hero, life |

## I02921

**Prak** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Prak.lua)

NPC candidates 5054

**Inputs** · hail / rid of stald

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Prak.lua#L4) Yeah, Prak, Golden, Rooster, King's, Court, excitement, co-owner, imported, looking, thirsty · greeting |
| event\_say · 5 | e.message:findi("rid of stald") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Prak.lua#L6) Zannsin, Stald, anything, special, chance, follow, patrol · request, standing, question |
| event\_trade · 13 | Letter for Prak #18795 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Prak.lua#L14) \[you could get rid of Stald\] · Hmm, Carson's, Stald, Carson, eliminating, possible, doesn't, quickly, quietly · question • Faction Carson McCabe #329 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Ring of Scale #304 -10 • Faction Highpass Guards #332 10 • Faction Merchants of Highpass #331 10 • AddEXP 500 |
| event\_trade · 22 | Stald's Badge #13793 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Prak.lua#L23) Zannsin, assistance, problem', return, reward, taking · request, gratitude · variable • SummonItem Message to Zannsin #18028 • Faction Carson McCabe #329 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Ring of Scale #304 -10 • Faction Highpass Guards #332 10 • Faction Merchants of Highpass #331 10 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02922

**Shumpi Wimahnn** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Shumpi_Wimahnn.lua)

Empty file. No dialogue inferred.

## I02923

**Stanos Herkanor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua)

NPC candidates 5088

**Inputs** · hail / who are you / the circle / deal / story / joren / general / hanns / father's murder / your head / tools / clear your name

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L5) Circle, Hanns, Vilnius, anymore, daggers, furious, looking, course · standing • signal Anson\_McBale · 5037, 0 |
| event\_say · 7 | e.message:findi("who are you") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L8) \[the Circle\] · Circle, Qeynos, 30, chuckle, answer, aren't, isn't, story · question · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L8) Circle |
| event\_say · 9 | e.message:findi("the circle") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L10) Circle, Unseen, Hands, collection, murderers, anywhere, artists, largest |
| event\_say · 11 | e.message:findi("deal") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L12) \[story\] · Aye, Vilnius, anymore, daggers, looking, course, decide · variable • [L12 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L12) story |
| event\_say · 13 | e.message:findi("story") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L14) \[General  /  Joren  /  tools\] · Johann, Krieghor, Circle, Teir, Dal, General, Joren, Qeynos, Had, second-in-command, assassinate, ambassador, alliance, deterred · hunt · variable • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L14) General • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L14) Joren • [L14 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L14) tools |
| event\_say · 15 | e.message:findi("joren") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L16) \[tools\] · Joren, King, Felwithe, Teir'dal, General, companion, possible, abandon, certain, crafted · hunt, conflict · variable • [L16 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L16) tools |
| event\_say · 17 | e.message:findi("general") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L18) General, Generalship, Knowing, identity, smallest, greatly, learned, amount · conflict, question |
| event\_say · 19 | e.message:findi("hanns") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L20) \[Johann /  father's murder  /  your head my head\] · Hanns, Krieghor, Johann, Circle, Qeynos, father's, talented, control, killers, revenge · conflict · variable • [L20 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L20) father's, murder • [L20 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L20) head |
| event\_say · 21 | e.message:findi("father's murder") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L22) \[your head my head\] · Johann, Krieghor, Hanns, Krieghor's, Circle, responsible, discover, became, father, killed · conflict · variable • [L22 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L22) head |
| event\_say · 23 | e.message:findi("your head") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L24) Aye, Hanns, personally, foolish, wasting, facing, naught · variable |
| event\_say · 25 | e.message:findi("tools") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L26) \[clear your name clear my name\] · Aided, Teir, Dal, Hanns, enchantments, assassin, fearsome, teir'dal, appears · hunt · variable • [L26 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L26) clear |
| event\_say · 27 | e.message:findi("clear your name") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L28) Johann, Hanns, First, Kaladim, Neriak, Founy, Tani, Steal, Anson, guildmasters, importance, entrusted, recovered, document · request, directions, standing • depop |
| event\_trade · 36 | Stained Parchment Top #28010 + Stained Parchment Bottom #28011 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L37) Excellent, Damnation, Curse, Seek, Eldreth, Erudite, Erudin, parchment, complete, decipher, document, language · request, directions • SummonItem Combined Parchment #28012 • Faction Highpass Guards #332 5 • Faction Carson McCabe #329 10 • Faction Merchants of Highpass #331 5 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • AddEXP 500 • depop |
| event\_trade · 47 | General's Pouch #28013 + Jagged Diamond Dagger #7506 + Cazic Quill #7505 | [L48 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L48) Hanns, Even, Bristlebane, Innoruuk's, Ironic, confront, evidence, grateful, redeemed, wretched · request, gratitude, standing, question · variable • SummonItem Ragebringer #11057 • Faction Highpass Guards #332 5 • Faction Carson McCabe #329 10 • Faction Merchants of Highpass #331 5 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • AddEXP 10000 • depop |
| event\_trade · 58 | Translated Parchment #18961 | [L59 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L59) Aha, General, Anson's, Kithicor, Hanns, Vilnius, assassination, interesting, investigate, originator, documents · request, hunt, directions • SummonItem Sealed Box #28057 • Faction Highpass Guards #332 5 • Faction Carson McCabe #329 10 • Faction Merchants of Highpass #331 5 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • AddEXP 500 • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L74 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L74) \[deal  /  story\] · Anson, Vilnius, anymore, daggers, looking, course, decide · variable • [L74 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L74) deal • [L74 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L74) story |
| event\_combat · 79 | e.joined | [L80 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Stanos_Herkanor.lua#L80) lickspittle, friends, kill · hunt • signal StanosFriends\[i\], 1 |

## I02924

**Volunteer Delharn** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Volunteer_Delharn.lua)

NPC candidates 5074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Volunteer_Delharn.lua#L3) Time · conflict · variable |
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/highpass/Volunteer_Delharn.lua#L9) \[Freeport\] · Delharn, Freeport, Highpass, honorable, passing, figure, pretty, trying · greeting, trade |

