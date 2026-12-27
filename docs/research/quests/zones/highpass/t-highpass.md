# Highpass Hold · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a smuggler](#t01717) · [Alhareen the Just](#t01684) · [Anson McBale](#t01685) · [Barn Bloodstone](#t01686) · [Bartender](#t01687) · [Beef](#t01688) · [Breck Damison](#t01689) · [Bryan McGee](#t01690) · [Captain Ashlan](#t01691) · [Captain Orben](#t01692) · [Cordelia Minster](#t01693) · [Crenn Salbet](#t01694) · [Cyrla Shadowstepper](#t01695) · [Cytodl Krish](#t01696) · [Dalishea](#t01697) · [Dovik Greenbane](#t01698) · [Dyllin Starsine](#t01699) · [Falyn Farreach](#t01700) · [Gornolin](#t01701) · [Guard Stald](#t01702) · [Jovan](#t01703) · [Kaden Gron](#t01704) · [Mardon Smith](#t01705) · [Marlin Shirtov](#t01706) · [Mutt Rootlit](#t01707) · [OrcGnollSpawns](#t01718) · [Prak](#t01708) · [Scar](#t01709) · [script init](#t01719) · [Sir Edwin Motte](#t01710) · [Stanos Herkanor](#t01711) · [Volunteer Delharn](#t01712) · [Volunteer Renlor](#t01713) · [Vranol Blackguard](#t01714) · [Wres Corber](#t01715) · [Wyle Bimlin](#t01716)

## T01717

**a smuggler** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/a_smuggler.lua)

NPC candidates 5019, 5038

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/a_smuggler.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## T01684

**Alhareen the Just** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Alhareen_the_Just.lua)

NPC candidates 5040

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Alhareen_the_Just.lua#L3) Alhareen, Tribunal, Judge, Sent, Realm, Heroes, adjudicator, recognition, bestowing, servant, divine · gratitude, greeting, standing · variable |

## T01685

**Anson McBale** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Anson_McBale.lua)

NPC candidates 5037

**Inputs** · hail / see stanos / stanos / you

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Anson_McBale.lua#L4) Beat, unless · variable |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Anson_McBale.lua#L6) likes · standing |
| event\_say · 8>9 | e.message:findi("see stanos") → player:GetFactionValue(NPC) \>= -100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Anson_McBale.lua#L10) important, better • unique\_spawn Stanos\_Herkanor · 5088, 0, 0, 336, 10, 45, 225 |
| event\_say · 8>12 | e.message:findi("see stanos") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Anson_McBale.lua#L13) likes · standing |
| event\_say · 15>16 | e.message:findi("stanos") → player:GetFactionValue(NPC) \>= -100 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Anson_McBale.lua#L17) Unless, Don't, appreciate, bladebait, snooping, feeling, kingdom · gratitude, standing, question |
| event\_say · 15>18 | e.message:findi("stanos") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Anson_McBale.lua#L19) likes · standing |
| event\_say · 21>22 | e.message:findi("you") → player:GetFactionValue(NPC) \>= -100 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Anson_McBale.lua#L23) Old, themselves, biography, standing, delight, telling · question · variable |
| event\_say · 21>24 | e.message:findi("you") → otherwise | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Anson_McBale.lua#L25) likes · standing |
| event\_signal · 31 | e.signal == 1 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Anson_McBale.lua#L32) boss |
| event\_signal · 31>34 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |
| event\_signal · 38 | e.signal == 2 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Anson_McBale.lua#L39) Vilnius, always, talent, trust · standing • signal Stanos\_Herkanor · 5088, 1 |
| event\_trade · 47 | player:GetFactionValue(NPC) \>= -100 and Stanos' Pouch #28014 | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Anson_McBale.lua#L48) Stanos, expecting, inspect, coins • Faction Highpass Guards #332 50 • Faction Carson McCabe #329 7 • Faction Merchants of Highpass #331 7 • Faction Corrupt Qeynos Guards #230 2 • Faction The Freeport Militia #330 2 • QuestReward none · XP 10000 · coin 0c 0s 100g 25p • unique\_spawn Stanos\_Herkanor · 5088, 0, 0, 336, 10, 45, 225 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01686

**Barn Bloodstone** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Barn_Bloodstone.lua)

NPC candidates 5031

**Inputs** · hail / blackburrow stout / golden rooster

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Barn_Bloodstone.lua#L4) \[Golden Rooster\] · Golden, Rooster, village, little, alive, place, came |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Barn_Bloodstone.lua#L6) Word, pincushion, grapevine, consider, speaking, yourself |
| event\_say · 8 | e.message:findi("blackburrow stout") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Barn_Bloodstone.lua#L9) Blackburrow, Stout, Rooster, available, another, special, finest, gnolls |
| event\_say · 10 | e.message:findi("golden rooster") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Barn_Bloodstone.lua#L11) \[Blackburrow Stout\] · Golden, Rooster, Highpass, Blackburrow, Stout, gambling, happens, finest, serves, house |
| event\_trade · 17 | player:GetFaction(NPC) \< 5 and Blackburrow Stout #13130 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Barn_Bloodstone.lua#L18) Mutt, Kane, Freeport, Opal, Quite, Arcane, Scientists, spreading, citizen, disease, package, called · request, directions, gratitude • Faction Coalition of Tradefolk Underground #336 20 • Faction Aviak #63 20 • Faction Carson McCabe #329 2 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 3 • QuestReward Bayle List I #18808 · XP 100 · coin 0c math.random(5)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01687

**Bartender** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Bartender.lua)

NPC candidates 5069, 5136

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Bartender.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## T01688

**Beef** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Beef.lua)

NPC candidates 5055

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Beef.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |
| event\_signal · 8 | e.signal == 2 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Beef.lua#L9) Gets, moving, smash, pulp |
| event\_signal · 10 | e.signal == 3 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Beef.lua#L11) Yoo, Mister, Axe, Hehehe, bwahaha, werk |
| event\_say · 16 | e.message:findi("hail") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Beef.lua#L17) Dis, getting, boss', table |

## T01689

**Breck Damison** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Breck_Damison.lua)

NPC candidates 5051

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Breck_Damison.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## T01690

**Bryan McGee** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Bryan_McGee.lua)

NPC candidates 5056

**Inputs** · hail / oblong bottle / never stop chopping

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Bryan_McGee.lua#L3) atmosphere, downstairs, return, enjoy, busy · request • signal Beef · 5055, 2 |
| event\_say · 5 | e.message:findi("oblong bottle") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Bryan_McGee.lua#L6) Turgin, Swillfod, Freeport, memories, oblivion, spouting, bottle, finest |
| event\_say · 7 | e.message:findi("never stop chopping") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Bryan_McGee.lua#L8) Funny, Let's, shorter, thought, return, traded · request, question |
| event\_signal · 13 | e.signal == 1 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Bryan_McGee.lua#L14) boss |
| event\_signal · 13>16 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |
| event\_trade · 25 | never stop chopping #12366 | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Bryan_McGee.lua#L26) \[Oblong Bottle\] · Inside, Lendel's, Grand, Lager, Gator, Gulp, Ale, Blackburrow, Swig, Tunare's, Finest, Underfoot, Triple, Bock · request, directions, conflict • Faction Coalition of Tradefolk Underground #336 10 • Faction Coalition of Tradefolk #229 10 • Faction Carson McCabe #329 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • QuestReward Bottle Crate #17984 · XP 15000 · coin 0c 0s 0g 0p • signal Beef · 5055, 3 |
| event\_trade · 35 | Case of Spirits #12365 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Bryan_McGee.lua#L36) Don't, Axe, acquired, actually, promised, believe, doesn't • Faction Coalition of Tradefolk Underground #336 25 • Faction Coalition of Tradefolk #229 25 • Faction Carson McCabe #329 2 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 3 • QuestReward Gem of Stamina #12348 · XP 15000 · coin 0c 0s 0g math.random(10)p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01691

**Captain Ashlan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua)

NPC candidates 5013

**Inputs** · hail / job / volunteer / orc / hold / carson

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -350 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L4) \[volunteers / job / orc raids\] · Captain, Ashlan, Highpass, Guards, East, Gate, volunteers, traveler, lately, raids, watch · directions, greeting |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("job") → player:GetFactionValue(NPC) \>= -350 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L10) \[Volunteer Watch\] · Volunteer, Watch, short-handed, usual, we're · question |
| event\_say · 8>11 | e.message:findi("job") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("volunteer") → player:GetFactionValue(NPC) \>= -350 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L16) \[orc raids / orcs\] · Volunteer, Watch, Highpass, Since, depending, becoming, frequent, guards, entry · hunt, trade |
| event\_say · 14>17 | e.message:findi("volunteer") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20>21 | e.message:findi("orc") → player:GetFactionValue(NPC) \>= -350 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L22) \[Volunteer Watch\] · Kithicor, Woods, Small, East, Gate, Without, Volunteer, Watch, Highpass, frequently, territory, probably, helping, overrun · directions |
| event\_say · 20>23 | e.message:findi("orc") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 26>27 | e.message:findi("hold") → player:GetFactionValue(NPC) \>= -350 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L28) \[Carson McCabe\] · Highpass, Hold, Carson, easily, mccabe, lives, place, quick |
| event\_say · 26>29 | e.message:findi("hold") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L30) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 32>33 | e.message:findi("carson") → player:GetFactionValue(NPC) \>= -350 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L34) Carson, Antonica, connections, ruthless, wouldn't, pretty, cross |
| event\_say · 32>35 | e.message:findi("carson") → otherwise | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L36) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 45 | Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 |  |
| event\_trade · 47 | Orc Scalp #13791 + Orc Scalp #13791 + Orc Scalp #13791 |  |
| event\_trade · 49 | Orc Scalp #13791 + Orc Scalp #13791 |  |
| event\_trade · 51 | Orc Scalp #13791 |  |
| event\_trade · 55>56 | scalp \> 0 → player:GetFactionValue(NPC) \>= -350 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L58) Maybe, sometime, work · question • Faction Highpass Guards #332 1 • Faction Carson McCabe #329 1 • Faction Merchants of Highpass #331 1 • Faction Corrupt Qeynos Guards #230 1 • Faction The Freeport Militia #330 1 • QuestReward none · XP 25 · coin math.random(1,5)c math.random(1,5)s math.random(1,5)g 0p |
| event\_trade · 55>67 | scalp \> 0 → otherwise | [L68 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Ashlan.lua#L68) beings |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01692

**Captain Orben** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua)

NPC candidates 5036

**Inputs** · hail / job / volunteer / gnoll / hold / carson / keep

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -350 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L4) \[volunteers / job / gnoll raids\] · Captain, Orben, Highpass, Guards, West, Gate, volunteers, traveler, lately, gnoll, raids · directions, greeting |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("job") → player:GetFactionValue(NPC) \>= -350 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L10) \[Volunteer Watch\] · Volunteer, Watch, short-handed, usual, we're · question |
| event\_say · 8>11 | e.message:findi("job") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("volunteer") → player:GetFactionValue(NPC) \>= -350 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L16) \[gnoll raids / gnolls\] · Volunteer, Watch, Highpass, Since, depending, becoming, frequent, gnolls, guards · hunt, trade |
| event\_say · 14>17 | e.message:findi("volunteer") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20>21 | e.message:findi("gnoll") → player:GetFactionValue(NPC) \>= -350 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L22) \[Volunteer Watch\] · Mucktail, Gnolls, Karanas, Small, West, Gate, Without, Volunteer, Watch, Highpass, frequently, territory, probably, helping · directions |
| event\_say · 20>23 | e.message:findi("gnoll") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 26>27 | e.message:findi("hold") → player:GetFactionValue(NPC) \>= -350 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L28) \[Carson McCabe\] · Highpass, Hold, Carson, easily, mccabe, lives, place, quick |
| event\_say · 26>29 | e.message:findi("hold") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L30) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 32>33 | e.message:findi("carson") → player:GetFactionValue(NPC) \>= -350 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L34) Carson, Antonica, connections, ruthless, wouldn't, pretty, cross |
| event\_say · 32>35 | e.message:findi("carson") → otherwise | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L36) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 38>39 | e.message:findi("keep") → player:GetFactionValue(NPC) \>= -350 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L40) Highpass, Hold, currently, expanded, beneath, natural, adding |
| event\_say · 38>41 | e.message:findi("keep") → otherwise | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L42) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 51 | Gnoll Scalp #13792 + Gnoll Scalp #13792 + Gnoll Scalp #13792 + Gnoll Scalp #13792 |  |
| event\_trade · 53 | Gnoll Scalp #13792 + Gnoll Scalp #13792 + Gnoll Scalp #13792 |  |
| event\_trade · 55 | Gnoll Scalp #13792 + Gnoll Scalp #13792 |  |
| event\_trade · 57 | Gnoll Scalp #13792 |  |
| event\_trade · 61>62 | scalp \> 0 → player:GetFactionValue(NPC) \>= -350 | [L64 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L64) Maybe, sometime, work · question • Faction Highpass Guards #332 5 • Faction Carson McCabe #329 2 • Faction Merchants of Highpass #331 2 • Faction Corrupt Qeynos Guards #230 2 • Faction The Freeport Militia #330 2 • QuestReward none · XP 25 · coin math.random(0,10)c math.random(0,10)s math.random(0,5)g math.random(0,1)p |
| event\_trade · 61>73 | scalp \> 0 → otherwise | [L74 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Captain_Orben.lua#L74) beings |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01693

**Cordelia Minster** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Cordelia_Minster.lua)

NPC candidates 5145

**Inputs** · hail / flute

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Cordelia_Minster.lua#L4) \[flute\] · Cordelia, traveling, however, afraid, flute, piper · greeting |
| event\_say · 5 | e.message:findi("flute") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Cordelia_Minster.lua#L6) Karana, appreciative, southern, bandits, hermit, plains · directions |
| event\_trade · 13 | A Cracked Flute #13310 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Cordelia_Minster.lua#L14) adventurer, practice, little, belly, food · gratitude • Faction League of Antonican Bards #284 5 • Faction Knights of Truth #281 1 • Faction Guards of Qeynos #262 1 • Faction Ring of Scale #304 -1 • Faction Mayong Mistmoore #285 -1 • QuestReward Winds of Karana sheet 2 #13119 · XP 1000 · coin 0c math.random(5)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_spawn · - | — | set\_timer "timecheck", 60000 |
| event\_timer · 30>34 | e.timer == "timecheck" and not NPC:IsEngaged() → zoneTime \< 19 and zoneTime \> 6 | depop\_with\_timer |

## T01694

**Crenn Salbet** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Crenn_Salbet.lua)

NPC candidates 5053

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Crenn_Salbet.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## T01695

**Cyrla Shadowstepper** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Cyrla_Shadowstepper.lua)

NPC candidates 5107

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Cyrla_Shadowstepper.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## T01696

**Cytodl Krish** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Cytodl_Krish.lua)

NPC candidates 5005

**Inputs** · hail / where / guild master

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Cytodl_Krish.lua#L4) reason, likes, waste · question |
| event\_say · 5 | e.message:findi("where") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Cytodl_Krish.lua#L6) \[guild master\] · Highpass, investigate, drained, murders, reports, victims · conflict |
| event\_say · 7>8 | e.message:findi("guild master") → player:GetFaction(NPC) \<= 4 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Cytodl_Krish.lua#L9) Noxhil, Sek, Dead, Neriak, shadowknights, necromancers, v'sek, sent |
| event\_say · 7>10 | e.message:findi("guild master") → player:GetFaction(NPC) == 5 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Cytodl_Krish.lua#L11) Dead, things, learn, serve, speak · directions |
| event\_say · 7>12 | e.message:findi("guild master") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Cytodl_Krish.lua#L13) Dead, presence, strike, enter, dare, down · question |
| event\_spawn · - | — | set\_timer "timecheck", 60000 |
| event\_timer · 23>27 | e.timer == "timecheck" and not NPC:IsEngaged() → zoneTime \> 18 or zoneTime \< 8 | depop\_with\_timer |

## T01697

**Dalishea** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Dalishea.lua)

NPC candidates 5009

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Dalishea.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## T01698

**Dovik Greenbane** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Dovik_Greenbane.lua)

NPC candidates 5061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Dovik_Greenbane.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## T01699

**Dyllin Starsine** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Dyllin_Starsine.lua)

NPC candidates 5015

**Inputs** · hail / testament of vanear \| page 30 / bayle list

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Dyllin_Starsine.lua#L3) change, spare, okay · question |
| event\_say · 4 | e.message:findi("testament of vanear") or e.message:findi("page 30") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Dyllin_Starsine.lua#L5) Guard, Dyllin, 30, Testament, Vanear, Over, heard, body, dead, lost, page · question |
| event\_say · 6 | e.message:findi("bayle list") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Dyllin_Starsine.lua#L7) Excuse, irritated, slightest, speaking, idea, lost |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01700

**Falyn Farreach** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Falyn_Farreach.lua)

NPC candidates 5024

**Inputs** · hail / never stop chopping

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Falyn_Farreach.lua#L3) Top, World, welcome, newest, pass, shop · greeting |
| event\_say · 4 | e.message:findi("never stop chopping") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Falyn_Farreach.lua#L5) Highpass, Lumberjack, Pale, Ale, chopping, engraved, remember, citizen, special · question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01701

**Gornolin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Gornolin.lua)

NPC candidates 5006

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 7 | e.timer == "pick\_up" | [L9 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Gornolin.lua#L9) Another, rubbish, trailer, ground, found, lucky |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Gornolin.lua#L16) Gornolin, Zot, traveling, merchant, traveler, fellow, offer · greeting |

## T01702

**Guard Stald** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Guard_Stald.lua)

NPC candidates 5119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · - | — | depop |

## T01703

**Jovan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Jovan.lua)

NPC candidates 5049

**Inputs** · hail / tumpy.\* tonic

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Jovan.lua#L3) Tumpy's, Tonic, spinning, wouldn't, always, gnoll, thing · request |
| event\_say · 4 | e.message:findi("tumpy.\* tonic") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Jovan.lua#L5) Tumpy, Irontoe, Kaladim, King's, Court, anything, special, you've, brews, drink · request |
| event\_trade · 12 | Tumpy Tonic #12114 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Jovan.lua#L13) thhhhat'thh, betterr, thithhh, slurp, burp • QuestReward Icon of the Fervent #19006 · XP 1000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01704

**Kaden Gron** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Kaden_Gron.lua)

NPC candidates 5050

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Kaden_Gron.lua#L3) boss • move\_to 336, 10, 45 |

## T01705

**Mardon Smith** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Mardon_Smith.lua)

NPC candidates 5060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Mardon_Smith.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## T01706

**Marlin Shirtov** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Marlin_Shirtov.lua)

NPC candidates 5016

**Inputs** · hail / anna / princess lenya

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Marlin_Shirtov.lua#L3) Mistress, Anna, requested, quickly, service, comes, leave · standing, question |
| event\_say · 4 | e.message:findi("anna") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Marlin_Shirtov.lua#L5) Mistress, Anna, Until, 9, 6, continue, ex-lover, mourning, assures, always |
| event\_say · 6 | e.message:findi("princess lenya") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Marlin_Shirtov.lua#L7) Princess, Lenya, Maybe, Qeynos, Mistress, Anna, Lenya's, shackles, courage, evening, special, venture · request, trade, question |
| event\_trade · 14 | Silk Evening Tunic #13352 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Marlin_Shirtov.lua#L15) Mistress, Anna, Princess, Lenya's, stunning, evening, tunic, cell, hero • Faction Merchants of Highpass #331 5 • Faction Highpass Guards #332 5 • Faction Carson McCabe #329 5 • QuestReward Brass Key #20008 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01707

**Mutt Rootlit** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Mutt_Rootlit.lua)

NPC candidates 5026

**Inputs** · hail / Barn

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Mutt_Rootlit.lua#L3) \[Barn\] · Barn, instructed, strangers, converse, stranger, talk · greeting |
| event\_say · 4 | e.message:findi("Barn") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Mutt_Rootlit.lua#L5) Barn, Freeport, streets, saved, evil, hero, life |

## T01718

**OrcGnollSpawns** · encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/encounters/OrcGnollSpawns.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| OrcSpawnEvent · 194 | math.random(2) == 2 | GetRandomOrcSpawnLoc GetRandomOrcSpawnLoc • spawn2 NPC.NPCTypeID, 14, 0, x, y, z, 0 |
| OrcSpawnEvent · 194>198 | math.random(2) == 2 → y == NPC.Y and x == NPC.X | GetRandomOrcSpawnLoc GetRandomOrcSpawnLoc |
| GnollSpawnEvent · - | — | GetClosestGnollLoc GetClosestGnollLoc NPC |
| GnollSpawnEvent · 268 | math.random(6) == 1 and #t \> 12 and GetGnollCount() \< 8 | GetRandomGnollSpawnLoc GetRandomGnollSpawnLoc t • spawn2 NPC.NPCTypeID, 0, 0, x, y, z, 0 |
| GnollSpawnEvent · 268>272 | math.random(6) == 1 and #t \> 12 and GetGnollCount() \< 8 → y == NPC.Y and x == NPC.X | GetRandomGnollSpawnLoc GetRandomGnollSpawnLoc t |
| event\_timer · - | — | stop\_timer e.timer |
| event\_encounter\_load · - | — | register\_npc\_event "OrcGnollSpawns" Event.spawn id OrcSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "OrcGnollSpawns" Event.spawn id GnollSpawnEvent |
| event\_encounter\_load · - | — | register\_npc\_event "OrcGnollSpawns" Event.waypoint\_arrive id GnollWaypointArrive |
| event\_encounter\_load · - | — | set\_timer "getlocs", 3000 |

## T01708

**Prak** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Prak.lua)

NPC candidates 5054

**Inputs** · hail / rid of stald

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Prak.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Prak.lua#L13) Yeah, Prak, Golden, Rooster, King's, Court, excitement, co-owner, imported, looking, thirsty · greeting |
| event\_say · 14 | e.message:findi("rid of stald") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Prak.lua#L15) Zannsin, Stald, anything, special, chance, follow, patrol · request, standing, question |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 100 and Letter for Prak #18795 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Prak.lua#L23) \[you could get rid of Stald\] · Hmm, Carson's, Stald, Carson, eliminating, possible, doesn't, quickly, quietly · question • Faction Carson McCabe #329 50 • Faction Coalition of Tradefolk Underground #336 37 • Faction Ring of Scale #304 -12 • Faction Highpass Guards #332 50 • Faction Merchants of Highpass #331 50 • unique\_spawn Guard\_Stald · 5119, 0, 0, 464, 127, 31.75, 47 • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 31 | player:GetFactionValue(NPC) \>= 200 and Stald's Badge #13793 | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Prak.lua#L32) Looks, Kaden, Zan, Carson, impressed, thought, friend, fumble, you've · request • Faction Carson McCabe #329 50 • Faction Coalition of Tradefolk Underground #336 37 • Faction Ring of Scale #304 -12 • Faction Highpass Guards #332 50 • Faction Merchants of Highpass #331 50 • QuestReward Message to Zannsin #18028 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01709

**Scar** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Scar.lua)

NPC candidates 5134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Scar.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## T01719

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "OrcGnollSpawns" |

## T01710

**Sir Edwin Motte** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Sir_Edwin_Motte.lua)

NPC candidates 5144

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Sir_Edwin_Motte.lua#L4) Sir, Edwin, Motte, Freeport, championship, eradicator, creatures, encounter, greatness · greeting · variable |
| event\_spawn · - | — | set\_timer "timecheck", 60000 |
| event\_timer · 13>17 | e.timer == "timecheck" and not NPC:IsEngaged() → zoneTime \< 19 and zoneTime \> 6 | depop\_with\_timer |

## T01711

**Stanos Herkanor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua)

NPC candidates 5088

**Inputs** · hail / you / circle / deal / story \| Johann / tools / general / hanns / murder \| father / head / clear.\* name / Joren / help / lendel / I killed Renux

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2000000 |
| event\_timer · 6 | e.timer == "depop" | depop |
| event\_timer · 9 | e.timer == "call\_help" | CallHelp CallHelp |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L16) Anson, Circle, Hanns, chuckle, furious, having, person, speaks • signal Anson\_McBale · 5037, 2 |
| event\_say · 18 | e.message:findi("you") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L20) \[the Circle\] · Circle, Qeynos, 30, chuckle, answer, aren't, isn't, story · question • DoAnim 63 |
| event\_say · 21 | e.message:findi("circle") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L23) Circle, Unseen, Hands, collection, murderers, anywhere, artists, largest • DoAnim 64 |
| event\_say · 24 | e.message:findi("deal") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L25) \[story\] · Aye, Vilnius, anymore, daggers, looking, course, decide · variable |
| event\_say · 26 | e.message:findi("story") or e.message:findi("Johann") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L27) Johann, Krieghor, Circle, Teir'dal, General, Joren, Qeynos, Had, Teir, Dal, second-in-command, assassinate, ambassador, alliance · hunt |
| event\_say · 28 | e.message:findi("tools") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L29) Aided, Teir, Dal, Hanns, enchantments, assassin, fearsome, teir'dal, appears · hunt |
| event\_say · 30 | e.message:findi("general") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L31) General, Generalship, Knowing, identity, smallest, greatly, learned, amount · conflict, question |
| event\_say · 32 | e.message:findi("hanns") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L33) \[Johann / father's murder / my head\] · Hanns, Krieghor, Johann, Circle, Qeynos, father's, talented, control, killers, revenge · conflict |
| event\_say · 34 | e.message:findi("murder") or e.message:findi("father") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L35) \[my head\] · Johann, Krieghor, Hanns, Krieghor's, Circle, responsible, discover, became, father, killed · conflict |
| event\_say · 36 | e.message:findi("head") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L37) Aye, Hanns, personally, foolish, wasting, facing, naught · variable |
| event\_say · 38 | e.message:findi("clear.\* name") | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L40) Johann, Hanns, First, Kaladim, Neriak, Founy, Tani, Steal, Anson, guildmasters, importance, entrusted, recovered, document · request, directions, standing • DoAnim 64 |
| event\_say · 41 | e.message:findi("Joren") | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L42) \[tools\] · Joren, King, Felwithe, Teir'dal, General, companion, possible, abandon, certain, crafted · hunt, conflict |
| event\_say · 43 | e.message:findi("help") | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L44) suppose, story, hear |
| event\_say · 45 | e.message:findi("lendel") | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L46) Lendel, Vilnius, Qeynos, Karanas, delivery, someone, waiting, fellow, follow · question |
| event\_say · 47 | e.message:findi("I killed Renux") | [L48 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L48) Renux, Ravens, Hanns, matchless, reckoning, believed, evidence, imagine · request, question • Faction Highpass Guards #332 -500 |
| CallHelp · - | — | signal StanosFriends\[i\], 1 |
| event\_combat · 64 | e.joined | CallHelp CallHelp • set\_timer "call\_help", 330000 |
| event\_combat · 68 | otherwise | stop\_timer "call\_help" |
| event\_signal · 75 | e.signal == 1 | [L76 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L76) Anson, Vilnius, anymore, daggers, looking, course, decide |
| event\_trade · - | — | [L82 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L82) forget · question |
| event\_trade · 84 | player:GetFactionValue(NPC) \>= 0 and Stained Parchment Top #28010 + Stained Parchment Bottom #28011 | [L85 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L85) Excellent, Damnation, Curse, Seek, Eldreth, Erudite, Erudin, parchment, complete, decipher, document, language · request, directions • Faction Highpass Guards #332 100 • Faction Carson McCabe #329 15 • Faction Merchants of Highpass #331 15 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • QuestReward Combined Parchment #28012 · XP 500 · coin 0c 0s 0g 0p • depop |
| event\_trade · 93 | player:GetFactionValue(NPC) \>= 0 and General's Pouch #28013 + Jagged Diamond Dagger #7506 + Cazic Quill #7505 | [L94 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L94) Hanns, Even, Bristlebane, Innoruuk's, Ironic, confront, evidence, grateful, redeemed, wretched · request, gratitude, standing, question · variable • Faction Highpass Guards #332 100 • Faction Carson McCabe #329 15 • Faction Merchants of Highpass #331 15 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • QuestReward Ragebringer #11057 · XP 10000 · coin 0c 0s 0g 0p • depop |
| event\_trade · 102 | player:GetFactionValue(NPC) \>= 0 and Translated Parchment #18961 | [L103 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Stanos_Herkanor.lua#L103) Aha, General, Anson's, Kithicor, Hanns, Vilnius, assassination, interesting, investigate, originator, documents · request, hunt, directions • Faction Highpass Guards #332 100 • Faction Carson McCabe #329 15 • Faction Merchants of Highpass #331 15 • Faction Corrupt Qeynos Guards #230 5 • Faction The Freeport Militia #330 5 • QuestReward Sealed Box #28057 · XP 500 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01712

**Volunteer Delharn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Delharn.lua)

NPC candidates 5004

**Inputs** · hail / freeport / orc / keep \| qeynos \| karana

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -350 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Delharn.lua#L4) \[Freeport\] · Delharn, Freeport, Highpass, honorable, passing, figure, pretty, trying · greeting, trade |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Delharn.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("freeport") → player:GetFactionValue(NPC) \>= -350 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Delharn.lua#L10) Freeport, Antonica, Whatever, biggest, looking, peace, quiet, city · directions, question |
| event\_say · 8>11 | e.message:findi("freeport") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Delharn.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("orc") → player:GetFactionValue(NPC) \>= -350 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Delharn.lua#L16) \[Freeport\] · Freeport, Smell, tougher, pesky, worse, hunt, ones · hunt |
| event\_say · 14>17 | e.message:findi("orc") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Delharn.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20>21 | e.message:findi("keep") or e.message:findi("qeynos") or e.message:findi("karana") → player:GetFactionValue(NPC) \>= -350 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Delharn.lua#L22) Sorry, Try, Captain, Ashlan, asking, little, he'll, i've, week |
| event\_say · 20>23 | e.message:findi("keep") or e.message:findi("qeynos") or e.message:findi("karana") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Delharn.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T01713

**Volunteer Renlor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Renlor.lua)

NPC candidates 5003

**Inputs** · hail / hold / carson / keep / gnoll

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -350 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Renlor.lua#L4) \[Highpass Hold\] · Jonso, Renlor, Highpass, Hold, Volunteer, Watch, traveler, pretty, raised, strong, born · greeting, question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Renlor.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("hold") → player:GetFactionValue(NPC) \>= -350 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Renlor.lua#L10) \[Carson McCabe\] · Highpass, Hold, Carson, easily, mccabe, lives, place, quick |
| event\_say · 8>11 | e.message:findi("hold") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Renlor.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("carson") → player:GetFactionValue(NPC) \>= -350 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Renlor.lua#L16) Carson, Antonica, connections, ruthless, wouldn't, pretty, cross |
| event\_say · 14>17 | e.message:findi("carson") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Renlor.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20>21 | e.message:findi("keep") → player:GetFactionValue(NPC) \>= -350 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Renlor.lua#L22) Highpass, Hold, currently, expanded, beneath, natural, adding |
| event\_say · 20>23 | e.message:findi("keep") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Renlor.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 26>27 | e.message:findi("gnoll") → player:GetFactionValue(NPC) \>= -350 | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Renlor.lua#L28) Nothing, Can't, Useless, annoyance, animals, mangy, train, dogs |
| event\_say · 26>29 | e.message:findi("gnoll") → otherwise | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Volunteer_Renlor.lua#L30) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |

## T01714

**Vranol Blackguard** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Vranol_Blackguard.lua)

NPC candidates 5039

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFaction(NPC) \> 5 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Vranol_Blackguard.lua#L4) Leave, blithering, decide, myself, tongue, wonder · directions, standing, conflict, question |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Vranol_Blackguard.lua#L6) Pathetic, Aaaah, silk-embroidered, fingernails, one-by-one, continued, elaborate · request, trade, standing |

## T01715

**Wres Corber** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Wres_Corber.lua)

NPC candidates 5052

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Wres_Corber.lua#L3) boss |
| event\_signal · 2>5 | e.signal == 1 → stanos.valid | MoveTo stanos.X, stanos.Y, stanos.Z, -1, false |

## T01716

**Wyle Bimlin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Wyle_Bimlin.lua)

NPC candidates 5141

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Wyle_Bimlin.lua#L8) Another, rubbish, trailer, ground, found, lucky |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/highpass/Wyle_Bimlin.lua#L15) Feeling, Zap, Doodle, Tonic, Matter, upside-down, footsteps, whichever, minutes, energy · request, greeting, question |

