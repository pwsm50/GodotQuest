# Highpass Hold · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a smuggler](#q01867) · [Alhareen the Just](#q01834) · [Anson McBale](#q01835) · [Barn Bloodstone](#q01836) · [Bartender](#q01837) · [Beef](#q01838) · [Breck Damison](#q01839) · [Bryan McGee](#q01840) · [Captain Ashlan](#q01841) · [Captain Orben](#q01842) · [Cordelia Minster](#q01843) · [Crenn Salbet](#q01844) · [Cyrla Shadowstepper](#q01845) · [Cytodl Krish](#q01846) · [Dalishea](#q01847) · [Dovik Greenbane](#q01848) · [Dyllin Starsine](#q01849) · [Falyn Farreach](#q01850) · [Gornolin](#q01851) · [Guard Stald](#q01852) · [Jovan](#q01853) · [Kaden Gron](#q01854) · [Mardon Smith](#q01855) · [Marlin Shirtov](#q01856) · [Mutt Rootlit](#q01857) · [OrcGnollSpawns](#q01868) · [Prak](#q01858) · [Scar](#q01859) · [script init](#q01869) · [Sir Edwin Motte](#q01860) · [Stanos Herkanor](#q01861) · [Volunteer Delharn](#q01862) · [Volunteer Renlor](#q01863) · [Vranol Blackguard](#q01864) · [Wres Corber](#q01865) · [Wyle Bimlin](#q01866)

## Q01867

**a smuggler** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/a_smuggler.lua)

NPC candidates 5019, 5038

Source text matches [T01717](../../zones/highpass/t-highpass.md#t01717). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01834

**Alhareen the Just** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Alhareen_the_Just.lua)

NPC candidates 5040

**Inputs** · hail

Source text matches [T01684](../../zones/highpass/t-highpass.md#t01684). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01835

**Anson McBale** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Anson_McBale.lua)

NPC candidates 5037

**Inputs** · hail / see stanos / stanos / you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Anson_McBale.lua#L4) Beat, unless · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Anson_McBale.lua#L6) likes · standing |
| event\_say · 8>9 | e.message:findi("see stanos") → player:GetFactionValue(NPC) \>= -100 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Anson_McBale.lua#L10) important, better • unique\_spawn Stanos\_Herkanor · 5088, 0, 0, 336, 10, 45, 225 |
| event\_say · 8>12 | e.message:findi("see stanos") → otherwise | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Anson_McBale.lua#L13) likes · standing |
| event\_say · 15>16 | e.message:findi("stanos") → player:GetFactionValue(NPC) \>= -100 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Anson_McBale.lua#L17) Unless, Don't, appreciate, bladebait, snooping, feeling, kingdom · gratitude, standing, question |
| event\_say · 15>18 | e.message:findi("stanos") → otherwise | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Anson_McBale.lua#L19) likes · standing |
| event\_say · 21>22 | e.message:findi("you") → player:GetFactionValue(NPC) \>= -100 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Anson_McBale.lua#L23) Old, themselves, biography, standing, delight, telling · question · variable |
| event\_say · 21>24 | e.message:findi("you") → otherwise | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Anson_McBale.lua#L25) likes · standing |
| event\_signal · 31 | e.signal == 1 | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Anson_McBale.lua#L32) boss |
| event\_signal · 31>34 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |
| event\_signal · 38 | e.signal == 2 | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Anson_McBale.lua#L39) Vilnius, always, talent, trust · standing • signal Stanos\_Herkanor · 5088, 1 |
| event\_trade · 47 | player:GetFactionValue(NPC) \>= -100 and Stanos' Pouch #28014 | [L48 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Anson_McBale.lua#L48) Stanos, expecting, inspect, coins • Faction Highpass Guards #332 50 • Faction Carson McCabe #329 7 • Faction Merchants of Highpass #331 7 • Faction Corrupt Qeynos Guards #230 2 • Faction The Freeport Militia #330 2 • QuestReward none · XP 0 · coin 0c 0s 0g 0p • unique\_spawn Stanos\_Herkanor · 5088, 0, 0, 336, 10, 45, 225 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01836

**Barn Bloodstone** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Barn_Bloodstone.lua)

NPC candidates 5031

**Inputs** · hail / blackburrow stout / golden rooster

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Barn_Bloodstone.lua#L3) \[Golden Rooster\] · Golden, Rooster, village, little, alive, place, came |
| event\_say · 4 | e.message:findi("blackburrow stout") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Barn_Bloodstone.lua#L5) Blackburrow, Stout, Rooster, available, another, special, finest, gnolls |
| event\_say · 6 | e.message:findi("golden rooster") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Barn_Bloodstone.lua#L7) \[Blackburrow Stout\] · Golden, Rooster, Highpass, Blackburrow, Stout, gambling, happens, finest, serves, house |
| event\_trade · 13 | player:GetFaction(NPC) \< 5 and Blackburrow Stout #13130 | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Barn_Bloodstone.lua#L14) Mutt, Kane, Freeport, Opal, Quite, Arcane, Scientists, spreading, citizen, disease, package, called · request, directions, gratitude • Faction Coalition of Tradefolk Underground #336 20 • Faction Aviak #63 20 • Faction Carson McCabe #329 2 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 3 • QuestReward Bayle List I #18808 · XP 100 · coin 0c math.random(5)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01837

**Bartender** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Bartender.lua)

NPC candidates 5069, 5136

Source text matches [T01687](../../zones/highpass/t-highpass.md#t01687). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01838

**Beef** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Beef.lua)

NPC candidates 5055

**Inputs** · hail

Source text matches [T01688](../../zones/highpass/t-highpass.md#t01688). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01839

**Breck Damison** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Breck_Damison.lua)

NPC candidates 5051

Source text matches [T01689](../../zones/highpass/t-highpass.md#t01689). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01840

**Bryan McGee** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Bryan_McGee.lua)

NPC candidates 5056

**Inputs** · hail / oblong bottle / never stop chopping

Source text matches [T01690](../../zones/highpass/t-highpass.md#t01690). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01841

**Captain Ashlan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua)

NPC candidates 5013

**Inputs** · hail / job / volunteer / orc / hold / carson

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -350 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L4) \[volunteers / job / orc raids\] · Captain, Ashlan, Highpass, Guards, East, Gate, volunteers, traveler, lately, raids, watch · directions, greeting |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("job") → player:GetFactionValue(NPC) \>= -350 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L10) \[Volunteer Watch\] · Volunteer, Watch, short-handed, usual, we're · question |
| event\_say · 8>11 | e.message:findi("job") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("volunteer") → player:GetFactionValue(NPC) \>= -350 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L16) \[orc raids / orcs\] · Volunteer, Watch, Highpass, Since, depending, becoming, frequent, guards, entry · hunt, trade |
| event\_say · 14>17 | e.message:findi("volunteer") → otherwise | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20>21 | e.message:findi("orc") → player:GetFactionValue(NPC) \>= -350 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L22) \[Volunteer Watch\] · Kithicor, Woods, Small, East, Gate, Without, Volunteer, Watch, Highpass, frequently, territory, probably, helping, overrun · directions |
| event\_say · 20>23 | e.message:findi("orc") → otherwise | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 26>27 | e.message:findi("hold") → player:GetFactionValue(NPC) \>= -350 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L28) \[Carson McCabe\] · Highpass, Hold, Carson, easily, mccabe, lives, place, quick |
| event\_say · 26>29 | e.message:findi("hold") → otherwise | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L30) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 32>33 | e.message:findi("carson") → player:GetFactionValue(NPC) \>= -350 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L34) Carson, Antonica, connections, ruthless, wouldn't, pretty, cross |
| event\_say · 32>35 | e.message:findi("carson") → otherwise | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L36) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 45 | Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 |  |
| event\_trade · 47 | Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 |  |
| event\_trade · 49 | Orc Scalp #13791 + Orc Scalp #13791 |  |
| event\_trade · 51 | Orc Scalp #13791 |  |
| event\_trade · 55>56 | scalp \> 0 → player:GetFactionValue(NPC) \>= -350 | [L58 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L58) Maybe, sometime, work · question • Faction Highpass Guards #332 1 • Faction Carson McCabe #329 1 • Faction Merchants of Highpass #331 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • QuestReward none · XP 2000 · coin math.random(0,8)c math.random(0,6)s math.random(0,6)g 0p |
| event\_trade · 55>67 | scalp \> 0 → otherwise | [L68 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Ashlan.lua#L68) beings |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01842

**Captain Orben** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua)

NPC candidates 5036

**Inputs** · hail / job / volunteer / gnoll / hold / carson / keep

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -350 | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L4) \[volunteers / job / gnoll raids\] · Captain, Orben, Highpass, Guards, West, Gate, volunteers, traveler, lately, gnoll, raids · directions, greeting |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("job") → player:GetFactionValue(NPC) \>= -350 | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L10) \[Volunteer Watch\] · Volunteer, Watch, short-handed, usual, we're · question |
| event\_say · 8>11 | e.message:findi("job") → otherwise | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("volunteer") → player:GetFactionValue(NPC) \>= -350 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L16) \[gnoll raids / gnolls\] · Volunteer, Watch, Highpass, Since, depending, becoming, frequent, gnolls, guards · hunt, trade |
| event\_say · 14>17 | e.message:findi("volunteer") → otherwise | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20>21 | e.message:findi("gnoll") → player:GetFactionValue(NPC) \>= -350 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L22) \[Volunteer Watch\] · Mucktail, Gnolls, Karanas, Small, West, Gate, Without, Volunteer, Watch, Highpass, frequently, territory, probably, helping · directions |
| event\_say · 20>23 | e.message:findi("gnoll") → otherwise | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 26>27 | e.message:findi("hold") → player:GetFactionValue(NPC) \>= -350 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L28) \[Carson McCabe\] · Highpass, Hold, Carson, easily, mccabe, lives, place, quick |
| event\_say · 26>29 | e.message:findi("hold") → otherwise | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L30) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 32>33 | e.message:findi("carson") → player:GetFactionValue(NPC) \>= -350 | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L34) Carson, Antonica, connections, ruthless, wouldn't, pretty, cross |
| event\_say · 32>35 | e.message:findi("carson") → otherwise | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L36) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 38>39 | e.message:findi("keep") → player:GetFactionValue(NPC) \>= -350 | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L40) Highpass, Hold, currently, expanded, beneath, natural, adding |
| event\_say · 38>41 | e.message:findi("keep") → otherwise | [L42 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L42) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 51 | Gnoll Scalp #13792 + Gnoll Scalp #13792 + Gnoll Scalp #13792 + Gnoll Scalp #13792 |  |
| event\_trade · 53 | Gnoll Scalp #13792 + Gnoll Scalp #13792 + Gnoll Scalp #13792 |  |
| event\_trade · 55 | Gnoll Scalp #13792 + Gnoll Scalp #13792 |  |
| event\_trade · 57 | Gnoll Scalp #13792 |  |
| event\_trade · 61>62 | scalp \> 0 → player:GetFactionValue(NPC) \>= -350 | [L64 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L64) Maybe, sometime, work · question • Faction Highpass Guards #332 5 • Faction Carson McCabe #329 2 • Faction Merchants of Highpass #331 2 • Faction Corrupt Qeynos Guards #230 2 • Faction The Freeport Militia #330 2 • QuestReward none · XP 2500 · coin math.random(0,10)c math.random(0,10)s math.random(0,5)g math.random(0,1)p |
| event\_trade · 61>73 | scalp \> 0 → otherwise | [L74 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Captain_Orben.lua#L74) beings |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01843

**Cordelia Minster** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Cordelia_Minster.lua)

NPC candidates 5145

**Inputs** · hail / flute

Source text matches [T01693](../../zones/highpass/t-highpass.md#t01693). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01844

**Crenn Salbet** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Crenn_Salbet.lua)

NPC candidates 5053

Source text matches [T01694](../../zones/highpass/t-highpass.md#t01694). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01845

**Cyrla Shadowstepper** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Cyrla_Shadowstepper.lua)

NPC candidates 5107

Source text matches [T01695](../../zones/highpass/t-highpass.md#t01695). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01846

**Cytodl Krish** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Cytodl_Krish.lua)

NPC candidates 5005

**Inputs** · hail / where / guild master

Source text matches [T01696](../../zones/highpass/t-highpass.md#t01696). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01847

**Dalishea** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Dalishea.lua)

NPC candidates 5009

Source text matches [T01697](../../zones/highpass/t-highpass.md#t01697). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01848

**Dovik Greenbane** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Dovik_Greenbane.lua)

NPC candidates 5061

Source text matches [T01698](../../zones/highpass/t-highpass.md#t01698). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01849

**Dyllin Starsine** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Dyllin_Starsine.lua)

NPC candidates 5015

**Inputs** · hail / testament of vanear \| page 30 / bayle list

Source text matches [T01699](../../zones/highpass/t-highpass.md#t01699). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01850

**Falyn Farreach** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Falyn_Farreach.lua)

NPC candidates 5024

**Inputs** · hail / never stop chopping

Source text matches [T01700](../../zones/highpass/t-highpass.md#t01700). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01851

**Gornolin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Gornolin.lua)

NPC candidates 5006

**Inputs** · hail

Source text matches [T01701](../../zones/highpass/t-highpass.md#t01701). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01852

**Guard Stald** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Guard_Stald.lua)

NPC candidates 5119

Source text matches [T01702](../../zones/highpass/t-highpass.md#t01702). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01853

**Jovan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Jovan.lua)

NPC candidates 5049

**Inputs** · hail / tumpy.\* tonic

Source text matches [T01703](../../zones/highpass/t-highpass.md#t01703). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01854

**Kaden Gron** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Kaden_Gron.lua)

NPC candidates 5050

Source text matches [T01704](../../zones/highpass/t-highpass.md#t01704). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01855

**Mardon Smith** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Mardon_Smith.lua)

NPC candidates 5060

Source text matches [T01705](../../zones/highpass/t-highpass.md#t01705). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01856

**Marlin Shirtov** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Marlin_Shirtov.lua)

NPC candidates 5016

**Inputs** · hail / anna / princess lenya

Source text matches [T01706](../../zones/highpass/t-highpass.md#t01706). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01857

**Mutt Rootlit** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Mutt_Rootlit.lua)

NPC candidates 5026

**Inputs** · hail / Barn

Source text matches [T01707](../../zones/highpass/t-highpass.md#t01707). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01868

**OrcGnollSpawns** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/encounters/OrcGnollSpawns.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| OrcSpawnEvent · 57 | NPC.SpawnPointID == 336266 | SetTimer 1 |
| GnollSpawnEvent · 90 | NPC.SpawnPointID == 368619 | SetTimer 1 |
| event\_encounter\_load · - | — | register\_npc\_event "OrcGnollSpawns" Event.spawn id OrcSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "OrcGnollSpawns" Event.spawn id GnollSpawnEvent |

## Q01858

**Prak** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Prak.lua)

NPC candidates 5054

**Inputs** · hail / rid of stald

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Prak.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Prak.lua#L13) Yeah, Prak, Golden, Rooster, King's, Court, excitement, co-owner, imported, looking, thirsty · greeting |
| event\_say · 14 | e.message:findi("rid of stald") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Prak.lua#L15) Zannsin, Stald, anything, special, chance, follow, patrol · request, standing, question |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 100 and Letter for Prak #18795 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Prak.lua#L23) \[you could get rid of Stald\] · Hmm, Carson's, Stald, Carson, eliminating, possible, doesn't, quickly, quietly · question • Faction Carson McCabe #329 50 • Faction Coalition of Tradefolk Underground #336 37 • Faction Ring of Scale #304 -12 • Faction Highpass Guards #332 50 • Faction Merchants of Highpass #331 50 • unique\_spawn Guard\_Stald · 5119, 0, 0, 464, 127, 31.75, 47 • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 200 and Stald's Badge #13793 | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Prak.lua#L32) Looks, Kaden, Zan, Carson, impressed, thought, friend, fumble, you've · request • Faction Carson McCabe #329 50 • Faction Coalition of Tradefolk Underground #336 37 • Faction Ring of Scale #304 -12 • Faction Highpass Guards #332 50 • Faction Merchants of Highpass #331 50 • QuestReward Message to Zannsin #18028 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01859

**Scar** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Scar.lua)

NPC candidates 5134

Source text matches [T01709](../../zones/highpass/t-highpass.md#t01709). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01869

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/script_init.lua)

Source text matches [T01719](../../zones/highpass/t-highpass.md#t01719). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01860

**Sir Edwin Motte** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Sir_Edwin_Motte.lua)

NPC candidates 5144

**Inputs** · hail

Source text matches [T01710](../../zones/highpass/t-highpass.md#t01710). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01861

**Stanos Herkanor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua)

NPC candidates 5088

**Inputs** · hail / you / circle / deal / story \| Johann / tools / general / hanns / murder \| father / head / clear.\* name / Joren / help / lendel / I killed Renux

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2000000 |
| event\_timer · 6 | e.timer == "depop" | depop |
| event\_timer · 9 | e.timer == "call\_help" | CallHelp CallHelp |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L16) Anson, Circle, Hanns, chuckle, furious, having, person, speaks • signal Anson\_McBale · 5037, 2 |
| event\_say · 18 | e.message:findi("you") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L20) \[the Circle\] · Circle, Qeynos, 30, chuckle, answer, aren't, isn't, story · question • DoAnim 63 |
| event\_say · 21 | e.message:findi("circle") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L23) Circle, Unseen, Hands, collection, murderers, anywhere, artists, largest • DoAnim 64 |
| event\_say · 24 | e.message:findi("deal") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L25) \[story\] · Aye, Vilnius, anymore, daggers, looking, course, decide · variable |
| event\_say · 26 | e.message:findi("story") or e.message:findi("Johann") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L27) Johann, Krieghor, Circle, Teir'dal, General, Joren, Qeynos, Had, Teir, Dal, second-in-command, assassinate, ambassador, alliance · hunt |
| event\_say · 28 | e.message:findi("tools") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L29) Aided, Teir, Dal, Hanns, enchantments, assassin, fearsome, teir'dal, appears · hunt |
| event\_say · 30 | e.message:findi("general") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L31) General, Generalship, Knowing, identity, smallest, greatly, learned, amount · conflict, question |
| event\_say · 32 | e.message:findi("hanns") | [L33 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L33) \[Johann / father's murder / my head\] · Hanns, Krieghor, Johann, Circle, Qeynos, father's, talented, control, killers, revenge · conflict |
| event\_say · 34 | e.message:findi("murder") or e.message:findi("father") | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L35) \[my head\] · Johann, Krieghor, Hanns, Krieghor's, Circle, responsible, discover, became, father, killed · conflict |
| event\_say · 36 | e.message:findi("head") | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L37) Aye, Hanns, personally, foolish, wasting, facing, naught · variable |
| event\_say · 38 | e.message:findi("clear.\* name") | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L40) Johann, Hanns, First, Kaladim, Neriak, Founy, Tani, Steal, Anson, guildmasters, importance, entrusted, recovered, document · request, directions, standing • DoAnim 64 |
| event\_say · 41 | e.message:findi("Joren") | [L42 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L42) \[tools\] · Joren, King, Felwithe, Teir'dal, General, companion, possible, abandon, certain, crafted · hunt, conflict |
| event\_say · 43 | e.message:findi("help") | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L44) suppose, story, hear |
| event\_say · 45 | e.message:findi("lendel") | [L46 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L46) Lendel, Vilnius, Qeynos, Karanas, delivery, someone, waiting, fellow, follow · question |
| event\_say · 47 | e.message:findi("I killed Renux") | [L48 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L48) Renux, Ravens, Hanns, matchless, reckoning, believed, evidence, imagine · request, question • Faction Highpass Guards #332 -500 |
| CallHelp · - | — | signal StanosFriends\[i\], 1 |
| event\_combat · 64 | e.joined | CallHelp CallHelp • set\_timer "call\_help", 330000 |
| event\_combat · 68 | otherwise | stop\_timer "call\_help" |
| event\_signal · 75 | e.signal == 1 | [L76 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L76) Anson, Vilnius, anymore, daggers, looking, course, decide |
| event\_trade · - | — | [L82 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L82) forget · question |
| event\_trade · 84 | player:GetFactionValue(NPC) \>= 0 and Stained Parchment Top #28010 + Stained Parchment Bottom #28011 | [L85 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L85) Excellent, Damnation, Curse, Seek, Eldreth, Erudite, Erudin, parchment, complete, decipher, document, language · request, directions • Faction Highpass Guards #332 100 • Faction Carson McCabe #329 15 • Faction Merchants of Highpass #331 15 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • QuestReward Combined Parchment #28012 · XP 500 · coin 0c 0s 0g 0p • depop |
| event\_trade · 93 | player.Level \>= 46 and player:GetFactionValue(NPC) \>= 0 and Generals Pouch #28013 + Jagged Diamond Dagger #7506 + Cazic Quill #7505 | [L94 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L94) Hanns, Even, Bristlebane, Innoruuk's, Ironic, confront, evidence, grateful, redeemed, wretched · request, gratitude, standing, question · variable • Faction Highpass Guards #332 100 • Faction Carson McCabe #329 15 • Faction Merchants of Highpass #331 15 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • QuestReward Ragebringer #11057 · XP 10000 · coin 0c 0s 0g 0p • depop |
| event\_trade · 102 | player:GetFactionValue(NPC) \>= 0 and Translated Parchment #18961 | [L103 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Stanos_Herkanor.lua#L103) Aha, General, Anson's, Kithicor, Hanns, Vilnius, assassination, interesting, investigate, originator, documents · request, hunt, directions • Faction Highpass Guards #332 100 • Faction Carson McCabe #329 15 • Faction Merchants of Highpass #331 15 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • QuestReward Sealed Box #28057 · XP 500 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01862

**Volunteer Delharn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Volunteer_Delharn.lua)

NPC candidates 5004

**Inputs** · hail / freeport / orc / keep \| qeynos \| karana

Source text matches [T01712](../../zones/highpass/t-highpass.md#t01712). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01863

**Volunteer Renlor** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Volunteer_Renlor.lua)

NPC candidates 5003

**Inputs** · hail / hold / carson / keep / gnoll

Source text matches [T01713](../../zones/highpass/t-highpass.md#t01713). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01864

**Vranol Blackguard** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Vranol_Blackguard.lua)

NPC candidates 5039

**Inputs** · hail

Source text matches [T01714](../../zones/highpass/t-highpass.md#t01714). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01865

**Wres Corber** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Wres_Corber.lua)

NPC candidates 5052

Source text matches [T01715](../../zones/highpass/t-highpass.md#t01715). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01866

**Wyle Bimlin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/highpass/Wyle_Bimlin.lua)

NPC candidates 5141

**Inputs** · hail

Source text matches [T01716](../../zones/highpass/t-highpass.md#t01716). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

