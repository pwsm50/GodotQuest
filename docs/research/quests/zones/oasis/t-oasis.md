# Oasis of Marr · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Barrel Barge](#t02626) · [Muckskimmer](#t02627) · [player](#t02630) · [Synthan](#t02628) · [Taldrik Stumpystout](#t02629)

## T02626

**Barrel Barge** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Barrel_Barge.lua)

NPC candidates 840

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 17 · 14 | e.wp == 11 | MovePC 96, 5359, 7581, -2, 0 |

## T02627

**Muckskimmer** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Muckskimmer.lua)

NPC candidates 841

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| callback 17 · 14 | e.wp == 11 | MovePC 96, 5359, 7581, -2, 0 |

## T02630

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/player.lua)

See the source for control flow or shared behavior.

## T02628

**Synthan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Synthan.lua)

NPC candidates 37065

**Inputs** · hail / concordance of research / interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Synthan.lua#L4) \[Concordance of Research\] · Mrysila, Concordance, Research, custodian |
| event\_say · 2>5 | e.message:findi("hail") → otherwise | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Synthan.lua#L6) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 8>9 | e.message:findi("concordance of research") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Synthan.lua#L10) \[interested\] · Concordance, Research, Runes, researching, interested, research', academia, volumes |
| event\_say · 8>11 | e.message:findi("concordance of research") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Synthan.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("interested") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Synthan.lua#L16) Runes, Research, Concordance, lightstone, research', whichever, greater, several · request |
| event\_say · 14>17 | e.message:findi("interested") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Synthan.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 28 | player:GetFactionValue(NPC) \>= 0 and (ls \> 0) | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Synthan.lua#L30) Runes, Research, lightstone, research', copy · gratitude, question • QuestReward pool Runes and Research Volume I #18175 \| Runes and Research Volume II #18176 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · 36 | player:GetFactionValue(NPC) \>= 0 and (gls \> 0) | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Synthan.lua#L38) Concordance, Research, lightstone, research', greater · gratitude, question • QuestReward Concordance of Research #17504 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02629

**Taldrik Stumpystout** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Taldrik_Stumpystout.lua)

NPC candidates 37061

**Inputs** · hail / recipe / components / cask

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Taldrik_Stumpystout.lua#L5) Move, blocking, friend, along, await, fetch · request |
| event\_say · 6 | e.message:findi("recipe") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Taldrik_Stumpystout.lua#L7) Its, ingredients, components, recently, ancient, holiest · directions, question |
| event\_say · 8 | e.message:findi("components") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Taldrik_Stumpystout.lua#L9) Excellent, Preserved, Battleworn, Torklar, However, ingredients, adventured, correctly, remember, returned |
| event\_say · 10 | e.message:findi("cask") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Taldrik_Stumpystout.lua#L11) Kithicor, Brells, Blessed, Stout, Rat, Initiate, ingredients, sandwich, summoned, yourself, combine · request, directions, gratitude • SummonCursorItem Holy Cask #17070 |
| event\_trade · 18 | Freeport Stout #13943 + Dwarven Ale #13036 + Elven Wine #13035 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Taldrik_Stumpystout.lua#L19) Bronlor's, Yep, Arg, drinker, chosen, recipe, brews, thing · question • QuestReward none · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 21 | A Keg of Brells Blessed Stout #2440 + Rat Sandwich #13474 + Initiate Symbol of Brell Serilis #1430 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/oasis/Taldrik_Stumpystout.lua#L22) Priest, Brell, Serillis, Initiate, Symbol, blessed, crafted, earned, enable, drink · request, gratitude • QuestReward Disciple Symbol of Brell Serilis #1431 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

