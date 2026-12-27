# West Freeport · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a prisoner](#t01307) · [Arinna Trueblade](#t01235) · [Armorer Dellin](#t01236) · [Boomba the Big](#t01237) · [Brena Donyld](#t01238) · [Brina Foxtripper](#t01239) · [Cain Darkmoore](#t01240) · [Captain Hazran](#t01241) · [Dooly Jonkers](#t01242) · [Driana Poxsbourne](#t01243) · [Glyssa Sonshaw](#t01244) · [Guard Alayle](#t01245) · [Guard Bonlo](#t01246) · [Guard Corpillius](#t01247) · [Guard Cozak](#t01248) · [Guard Doolin](#t01249) · [Guard Drazden](#t01250) · [Guard Effel](#t01251) · [Guard Fikus](#t01252) · [Guard Fralldo](#t01253) · [Guard Gollus](#t01254) · [Guard Greedin](#t01255) · [Guard Hiron](#t01256) · [Guard Hrakin](#t01257) · [Guard Imillin](#t01258) · [Guard Inofus](#t01259) · [Guard Jacsen](#t01260) · [Guard Jendl](#t01261) · [Guard Jup](#t01262) · [Guard Kroon](#t01263) · [Guard Ledshin](#t01264) · [Guard Lithnon](#t01265) · [Guard Mizraen](#t01266) · [Guard Munden](#t01267) · [Guard Ogo](#t01268) · [Hemia Skemner](#t01269) · [Hollish Tnoops](#t01270) · [Hyrill Pon](#t01271) · [Janam Rekish](#t01272) · [Joshua](#t01273) · [Jyle Windshot](#t01274) · [Klom Jysun](#t01275) · [Krazen Loosh](#t01276) · [Lady Shae](#t01277) · [Larn Brugal](#t01278) · [Linadian](#t01279) · [Lorme Tredore](#t01280) · [Monia Oakstone](#t01281) · [Nusk Treton](#t01282) · [Opal Darkbriar](#t01283) · [Palon Deskeb](#t01284) · [Pandos Flintside](#t01285) · [peasant woman](#t01308) · [Pincia Brownloe](#t01286) · [Ping Fuzzlecutter](#t01287) · [Plagus Ladeson](#t01288) · [Puab Closk](#t01289) · [Raenna Griff](#t01290) · [Ran-un](#t01291) · [Rebby Willend](#t01292) · [Reyia Beslin](#t01293) · [Romiak Jusathorn](#t01294) · [Shana Liskia](#t01295) · [Shintl Lowbrew](#t01296) · [Sir Lucan D-Lere](#t01297) · [Swin Blackeye](#t01298) · [Tara Neklene](#t01299) · [Tarsa Yovar](#t01300) · [Thena Lonnes](#t01301) · [Toala Nehron](#t01302) · [Toxdil](#t01303) · [Ulia Yovar](#t01304) · [Velan Torresk](#t01305) · [Yovik Splegle](#t01306)

## T01307

**a prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/a_prisoner.lua)

NPC candidates 9138

**Inputs** · hail / ariska \| zimel / soulfire

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "goog", 150000 |
| event\_timer · - | — | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/a_prisoner.lua#L6) Biggle, Goggle, Tiggle, Bog, Goo, bumble, ahhhh, unngh, froo · variable |
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/a_prisoner.lua#L11) Aaaarghhh, Buggl, Figgle, fump, gump |
| event\_say · 12 | e.message:findi("ariska") or e.message:findi("zimel") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/a_prisoner.lua#L13) deeply, stares, eerie, eyes |
| event\_say · 14 | e.message:findi("soulfire") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/a_prisoner.lua#L15) Gickle, Grunk, Shoo, Bog, Goo, Freezing, Thirst, Hunger, nnnnn |
| event\_trade · - | — | [L21 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/a_prisoner.lua#L21) Bog, Goo, Blanket |
| event\_trade · 23 | Bunker Cell #1 #12196 + Bog Juice #16581 + Edible Goo #13498 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/a_prisoner.lua#L24) Hide, Travel, Tunaria's, corridor, clue, lerk, safe · directions • Faction Coalition of Tradefolk #229 1 • Faction Knights of Truth #281 1 • Faction Merchants of Qeynos #291 1 • Faction Coalition of Tradefolk Underground #336 1 • QuestReward H. K. 102 #12143 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01235

**Arinna Trueblade** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua)

NPC candidates 9100

**Inputs** · hail / warrior / ready to begin / helm / bracer / armguards / boots / greaves / gauntlets / breastplate / final task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L4) \[warrior\] · Arianna, Trueblade, Warlord, Steel, Warriors, Freeport, Champion, foundation, personally, teaching, training, knowing · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("warrior") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L6) \[ready to begin your testing\] · Freeports, Rest, exercises, rewarded, assured, brought, process · question |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready to begin") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L8) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Steel, Warriors, Mail, Kit, Freeport, Warrior, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, combinations · request · variable • SummonCursorItem Steel Warriors Mail Kit #17262 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L11) Steel, Warrior, Bricks, Crude, Iron, Ore, Rat, Ear, Meat, Pie, Barley, Warriors, Helm, importance • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L14) Bracers, Brick, Crude, Iron, Ore, Rotting, Zombie, Skull, Snake, Bile, Tiny, Dagger, Steel, Warriors · directions • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguards") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L17) Wearing, Bricks, Crude, Iron, Ore, Young, Kodiak, Paws, Plains, Cat, Scalp, Freeport, Stout, Steel • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 2>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boots") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L20) Boots, Being, Bricks, Crude, Iron, Ore, Shadow, Wolf, Tibia, Spiderling, Eyes, Steel, Warriors, especially • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 2>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greaves") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L23) While, Bricks, Crude, Iron, Ore, Giant, Fire, Beetle, Brain, Lion, Tail, Bottle, Young, Puma • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlets") | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L26) Keeping, Suffering, Bricks, Crude, Iron, Ore, Armadillo, Tail, Severed, Orc, Foot, Spider, Legs, Steel · conflict • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L29) \[final task\] · Steel, Warriors, Breastplate, Bricks, Crude, Iron, Ore, Deathfist, Orc, Skull, Woven, Spider, Silk, Armadillo · request · variable • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("final task") | [L32 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L32) However, Pristine, Giant, Scarab, Leg, Lion, Paw, Vial, Smoke, assistance, presenting, graduates, retrieve, training |
| event\_say · 34>35 | otherwise → e.message:findi("hail") | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L36) Arianna, Trueblade, Warlord, Steel, Warriors, Freeport, Champion, foundation, personally, teaching, training, knowing · variable |
| event\_trade · 44 | Pristine Giant Scarab Leg #9919 + Lion Paw #9918 + Vial of Smoke #9923 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Arinna_Trueblade.lua#L45) Luck, Excellent, determination, knowledge, retrieve, training, battles · variable • Faction Steel Warriors #311 25 • Faction Guards of Qeynos #262 5 • Faction Corrupt Qeynos Guards #230 -3 • Faction The Freeport Militia #330 -3 • Faction Knights of Truth #281 5 • QuestReward Jagged Blade of the Steel Warrior #9940 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01236

**Armorer Dellin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Armorer_Dellin.lua)

NPC candidates 9007

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Armorer_Dellin.lua#L3) Militia, Armory, Token, Toll, Gate, Commonlands, Guard, Valon, initiated, reserve, suggest, member, speak · greeting |
| event\_trade · 10 | player:GetFactionValue(NPC) \>= 100 and Militia Armory Token #12273 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Armorer_Dellin.lua#L11) Freeport, Militia, Sir, Lucan, Remember, North, questions, commands, decision, wherever, require · directions, greeting • Faction The Freeport Militia #330 15 • Faction Coalition of Tradefolk Underground #336 2 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 • QuestReward Reserve Militia Tunic #3097 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01237

**Boomba the Big** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Boomba_the_Big.lua)

NPC candidates 9126

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Boomba_the_Big.lua#L8) Goody, sumting, finds |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Boomba_the_Big.lua#L15) Hullo, Boomba, Norrath, halflings, dwarfies, baddies, bestest, dunjuns |

## T01238

**Brena Donyld** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Brena_Donyld.lua)

NPC candidates 9094

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01239

**Brina Foxtripper** · trade, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Brina_Foxtripper.lua)

NPC candidates 9096

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01240

**Cain Darkmoore** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Cain_Darkmoore.lua)

NPC candidates 9092

**Inputs** · hail / clan deathfist / bigger problem / green and blue / bunker battle blade / opal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Cain_Darkmoore.lua#L3) \[Clan Deathfist\] · Steel, Warriors, Freeport, Norrath, Clan, Deathfist, extermination, disciplines, training, created, mission · greeting · variable |
| event\_say · 4 | e.message:findi("clan deathfist") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Cain_Darkmoore.lua#L5) \[the green and blue\] · Commonlands, Clan, Deathfist, Freeport, themselves, committed, destroyed, residents, traveling · hunt, trade |
| event\_say · 6 | e.message:findi("bigger problem") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Cain_Darkmoore.lua#L7) Freeport, Militia, Hall, Truth, Knights, so-called, campaign, already, problem, started · directions |
| event\_say · 8 | e.message:findi("green and blue") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Cain_Darkmoore.lua#L9) warriors, prepare, skilled, battle, blades |
| event\_say · 10 | e.message:findi("bunker battle blade") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Cain_Darkmoore.lua#L11) \[green and blue\] · creatures, enchanted, bestowed, warriors, crafted · standing |
| event\_say · 12 | e.message:findi("opal") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Cain_Darkmoore.lua#L13) Opal, Beautiful, Darkbriar, Academy, Arcane, Science, librarian, creature, deserves, warrior, myself |
| event\_trade · 21 | count \> 0 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Cain_Darkmoore.lua#L23) \[bigger problem\] · commonlands, problem, bigger, fine, move · variable • Faction Steel Warriors #311 5 • Faction Guards of Qeynos #262 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward none · XP 17750 · coin 0c 0s 8g 0p |
| event\_trade · 32 | A tattered note #18748 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Cain_Darkmoore.lua#L33) Steel, Warriors, Freeport, Show, Clan, Deathfist, outskirts, warrior, welcome, bunker, mettle · greeting • Faction Steel Warriors #311 100 • Faction Guards of Qeynos #262 20 • Faction Corrupt Qeynos Guards #230 -15 • Faction The Freeport Militia #330 -15 • Faction Knights of Truth #281 20 • QuestReward Dirty Training Tunic\* #13572 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01241

**Captain Hazran** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Captain_Hazran.lua)

NPC candidates 9109

**Inputs** · hail / clan deathfist

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Captain_Hazran.lua#L3) \[Clan Deathfist\] · Freeport, Militia, House, Clan, Deathfist, accepted, citizen, command, welcome, assist · greeting |
| event\_say · 4 | e.message:findi("clan deathfist") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Captain_Hazran.lua#L5) Clan, Deathfist, Commonlands, Sir, Lucan, Freeport, extermination, allegiance, nuisance, members, ordered · request, hunt, conflict |
| event\_trade · 13 | count \> 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Captain_Hazran.lua#L15) Beware, performed, material, militia, warrior, though · warning • Faction The Freeport Militia #330 5 • Faction Coalition of Tradefolk Underground #336 1 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 • QuestReward none · XP 9350 · coin 0c 0s math.random(10)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01242

**Dooly Jonkers** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Dooly_Jonkers.lua)

NPC candidates 9076

**Inputs** · hail / retlon brenclog

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Dooly_Jonkers.lua#L3) Academy, Arcane, Science, Nowhere, Norrath, learning, greater, welcome, center · directions, greeting · variable |
| event\_say · 4 | e.message:findi("retlon brenclog") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Dooly_Jonkers.lua#L5) Retlon, Crushbone, kidnapped, haven't, report, since, sorry |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01243

**Driana Poxsbourne** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Driana_Poxsbourne.lua)

NPC candidates 9013

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L2 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Driana_Poxsbourne.lua#L2) Leave, Don't, guard, call · standing · variable |
| event\_trade · 8 | Reagent pouch #1797 + Reagent pouch #1797 + Reagent pouch #1797 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Driana_Poxsbourne.lua#L9) hahahaaahhahehehe, substance, wonderful, heheh, spill · variable • Faction Bloodsabers #221 2 • Faction Guards of Qeynos #262 -1 • Faction Opal Darkbriar #296 1 • Faction Priests of Life #341 -1 • Faction Corrupt Qeynos Guards #230 1 • QuestReward Putrid substance #1793 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01244

**Glyssa Sonshaw** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Glyssa_Sonshaw.lua)

NPC candidates 9067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | [L5 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Glyssa_Sonshaw.lua#L5) Leraena, Odd, Cold, Iron, Necklace, parchment, require |
| event\_trade · 7 | Sealed Parchment #1772 + Odd Cold Iron Necklace #14585 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Glyssa_Sonshaw.lua#L8) Brell, Serilis, Deliver, information, construct, enlighten, reluctant, follower · request • Faction Arcane Scientists #220 10 • Faction Knights of Truth #281 2 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward Odd Cold Iron Necklace #14585 + Sealed Parchment #1779 · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01245

**Guard Alayle** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Alayle.lua)

NPC candidates 9141

**Inputs** · hail / truth is good

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Alayle.lua#L3) Militia, House, restricted, business, citizen, grounds, unless · greeting, standing |
| event\_say · 4 | e.message:findi("truth is good") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Alayle.lua#L5) Ssshhh, Pipe, Kalatrina, Hall, Truth, nothing, others, cover, given, leave · standing |
| event\_trade · 12 | A Sealed Letter #18817 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Alayle.lua#L13) Kala, Sir, Lucan, Lere's, immediately, messenger, d'lere's, quarters, father · request, gratitude, standing • Faction Steel Warriors #311 1 • Faction Guards of Qeynos #262 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • QuestReward A tattered flier #18818 · XP 0 · coin 0c 0s 0g 0p • unique\_spawn Krazen\_Loosh · 9143, 87, 0, -154, -55, -10, 128 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Alayle.lua#L26) Run, late |
| event\_signal · - | — | signal Krazen\_Loosh · 9143, 1, 30000 |

## T01246

**Guard Bonlo** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Bonlo.lua)

NPC candidates 9034

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Bonlo.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Bonlo.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Bonlo.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Bonlo.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Bonlo.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Bonlo.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Bonlo.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Bonlo.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Bonlo.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Bonlo.lua#L21) nonsense, heard, speak, thing · question |

## T01247

**Guard Corpillius** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Corpillius.lua)

NPC candidates 9140

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Corpillius.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Corpillius.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Corpillius.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Corpillius.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Corpillius.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Corpillius.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Corpillius.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Corpillius.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Corpillius.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Corpillius.lua#L21) nonsense, heard, speak, thing · question |

## T01248

**Guard Cozak** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Cozak.lua)

NPC candidates 9134

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Cozak.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Cozak.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Cozak.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Cozak.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Cozak.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Cozak.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Cozak.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Cozak.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Cozak.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Cozak.lua#L21) nonsense, heard, speak, thing · question |

## T01249

**Guard Doolin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Doolin.lua)

NPC candidates 9108

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Doolin.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Doolin.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Doolin.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Doolin.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Doolin.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Doolin.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Doolin.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Doolin.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Doolin.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Doolin.lua#L21) nonsense, heard, speak, thing · question |

## T01250

**Guard Drazden** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Drazden.lua)

NPC candidates 9025

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Drazden.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Drazden.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Drazden.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Drazden.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Drazden.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Drazden.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Drazden.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Drazden.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Drazden.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Drazden.lua#L21) nonsense, heard, speak, thing · question |

## T01251

**Guard Effel** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Effel.lua)

NPC candidates 9030

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Effel.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Effel.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Effel.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Effel.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Effel.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Effel.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Effel.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Effel.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Effel.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Effel.lua#L21) nonsense, heard, speak, thing · question |

## T01252

**Guard Fikus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fikus.lua)

NPC candidates 9023

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fikus.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fikus.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fikus.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fikus.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fikus.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fikus.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fikus.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fikus.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fikus.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fikus.lua#L21) nonsense, heard, speak, thing · question |

## T01253

**Guard Fralldo** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fralldo.lua)

NPC candidates 9032

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fralldo.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fralldo.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fralldo.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fralldo.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fralldo.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fralldo.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fralldo.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fralldo.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fralldo.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Fralldo.lua#L21) nonsense, heard, speak, thing · question |

## T01254

**Guard Gollus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Gollus.lua)

NPC candidates 9107

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Gollus.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Gollus.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Gollus.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Gollus.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Gollus.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Gollus.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Gollus.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Gollus.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Gollus.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Gollus.lua#L21) nonsense, heard, speak, thing · question |

## T01255

**Guard Greedin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Greedin.lua)

NPC candidates 9021

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Greedin.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Greedin.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Greedin.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Greedin.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Greedin.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Greedin.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Greedin.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Greedin.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Greedin.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Greedin.lua#L21) nonsense, heard, speak, thing · question |

## T01256

**Guard Hiron** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hiron.lua)

NPC candidates 9031

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hiron.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hiron.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hiron.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hiron.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hiron.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hiron.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hiron.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hiron.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hiron.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hiron.lua#L21) nonsense, heard, speak, thing · question |

## T01257

**Guard Hrakin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hrakin.lua)

NPC candidates 9019

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hrakin.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hrakin.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hrakin.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hrakin.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hrakin.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hrakin.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hrakin.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hrakin.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hrakin.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Hrakin.lua#L21) nonsense, heard, speak, thing · question |

## T01258

**Guard Imillin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Imillin.lua)

NPC candidates 9017

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Imillin.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Imillin.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Imillin.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Imillin.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Imillin.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Imillin.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Imillin.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Imillin.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Imillin.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Imillin.lua#L21) nonsense, heard, speak, thing · question |

## T01259

**Guard Inofus** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Inofus.lua)

NPC candidates 9016

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Inofus.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Inofus.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Inofus.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Inofus.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Inofus.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Inofus.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Inofus.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Inofus.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Inofus.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Inofus.lua#L21) nonsense, heard, speak, thing · question |

## T01260

**Guard Jacsen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jacsen.lua)

NPC candidates 9125

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jacsen.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jacsen.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jacsen.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jacsen.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jacsen.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jacsen.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jacsen.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jacsen.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jacsen.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jacsen.lua#L21) nonsense, heard, speak, thing · question |

## T01261

**Guard Jendl** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jendl.lua)

NPC candidates 9037

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jendl.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jendl.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jendl.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jendl.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jendl.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jendl.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jendl.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jendl.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jendl.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jendl.lua#L21) nonsense, heard, speak, thing · question |

## T01262

**Guard Jup** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jup.lua)

NPC candidates 9033

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jup.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jup.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jup.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jup.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jup.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jup.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jup.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jup.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jup.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Jup.lua#L21) nonsense, heard, speak, thing · question |

## T01263

**Guard Kroon** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Kroon.lua)

NPC candidates 9014

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Kroon.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Kroon.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Kroon.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Kroon.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Kroon.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Kroon.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Kroon.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Kroon.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Kroon.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Kroon.lua#L21) nonsense, heard, speak, thing · question |

## T01264

**Guard Ledshin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ledshin.lua)

NPC candidates 9029

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ledshin.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ledshin.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ledshin.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ledshin.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ledshin.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ledshin.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ledshin.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ledshin.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ledshin.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ledshin.lua#L21) nonsense, heard, speak, thing · question |

## T01265

**Guard Lithnon** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Lithnon.lua)

NPC candidates 9106

See the source for control flow or shared behavior.

## T01266

**Guard Mizraen** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Mizraen.lua)

NPC candidates 9015

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Mizraen.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Mizraen.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Mizraen.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Mizraen.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Mizraen.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Mizraen.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Mizraen.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Mizraen.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Mizraen.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Mizraen.lua#L21) nonsense, heard, speak, thing · question |

## T01267

**Guard Munden** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Munden.lua)

NPC candidates 9124

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Munden.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Munden.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Munden.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Munden.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Munden.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Munden.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Munden.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Munden.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Munden.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Munden.lua#L21) nonsense, heard, speak, thing · question |

## T01268

**Guard Ogo** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ogo.lua)

NPC candidates 9022

**Inputs** · where.\* bank \| where.\* vault / where.\* inn \| where.\* sleep / where.\* arena / where.\* weapon / where.\* warrior guild \| where.\* bunker \| who.\* steel warrior / where.\* wizard guild \| where.\* magician guild \| where.\* enchanter guild \| where.\* academy.\* arcane / where.\* rogue guild / where.\* tavern \| where.\* bar / where.\* paladin guild \| where.\* temple.\* marr \| who.\* knight.\* truth / where.\* necromancer guild \| who.\* dismal rage

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("where.\* bank") or e.message:findi("where.\* vault") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ogo.lua#L3) Journey, Freeport, Jade, Tiger, Inn, north, near, side · directions |
| event\_say · 4 | e.message:findi("where.\* inn") or e.message:findi("where.\* sleep") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ogo.lua#L5) Freeport, Hog, Caller's, Inn, Militia, House, personally, suggest, inns, near |
| event\_say · 6 | e.message:findi("where.\* arena") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ogo.lua#L7) Freeport, Its, Steel, Warriors, executions, maintained, mettle, public, arena · directions |
| event\_say · 8 | e.message:findi("where.\* weapon") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ogo.lua#L9) Head, East, Freeport, Hallard's, earned, weapon, waste, gold, hard · directions, gratitude, trade |
| event\_say · 10 | e.message:findi("where.\* warrior guild") or e.message:findi("where.\* bunker") or e.message:findi("who.\* steel warrior") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ogo.lua#L11) Freeport, Steel, Warriors, Militia, headquarters, training, decided, grounds, nothing · directions, greeting |
| event\_say · 12 | e.message:findi("where.\* wizard guild") or e.message:findi("where.\* magician guild") or e.message:findi("where.\* enchanter guild") or e.message:findi("where.\* academy.\* arcane") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ogo.lua#L13) Academy, Arcane, Science, Scientists, Knights, Truth, Freeport, aqueducts, alliance, assist, forced, marvel · directions, standing |
| event\_say · 14 | e.message:findi("where.\* rogue guild") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ogo.lua#L15) Freeport, Use, Militia, elsewhere, activity, tolerate, joining, talents · question |
| event\_say · 16 | e.message:findi("where.\* tavern") or e.message:findi("where.\* bar") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ogo.lua#L17) Fine, Try, Seafarer's, Roost, Freeport, Harbor, Wherever, Grub, Grog, territory, militia, n'grog, tavern, drink |
| event\_say · 18 | e.message:findi("where.\* paladin guild") or e.message:findi("where.\* temple.\* marr") or e.message:findi("who.\* knight.\* truth") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ogo.lua#L19) Hall, Truth, Temple, Marr, Knights, Weak, Sir, Lucan, Bah, Better, brotherhood, patrolling, defenders, northern · directions, greeting |
| event\_say · 20 | e.message:findi("where.\* necromancer guild") or e.message:findi("who.\* dismal rage") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Guard_Ogo.lua#L21) nonsense, heard, speak, thing · question |

## T01269

**Hemia Skemner** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hemia_Skemner.lua)

NPC candidates 9071

**Inputs** · hail / fellow scientist / lydl mastat / teach lydl a lesson

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hemia_Skemner.lua#L3) \[fellow scientist\] · Academy, Arcane, Science, knowledge, scientist, whatever, visitor, welcome · directions, greeting, question |
| event\_say · 4>5 | e.message:findi("fellow scientist") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hemia_Skemner.lua#L6) \[Lydl Mastat\] · Lydl, Mastat, conducting, knowledge, research, science, arcane |
| event\_say · 4>7 | e.message:findi("fellow scientist") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hemia_Skemner.lua#L8) Academy, Arcane, Science, Perform, Tara, Neklene, mouth, prove, tasks, worth, word |
| event\_say · 4>9 | e.message:findi("fellow scientist") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hemia_Skemner.lua#L10) Academy, Arcane, Science, faithful, member, leave, sight, ally · standing |
| event\_say · 12 | e.message:findi("lydl mastat") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hemia_Skemner.lua#L13) \[teach Lydl a lesson\] · Lydl, Mastat, Freeport, Someone, apprentice, breathing, outskirts, boasting, formula |
| event\_say · 14 | e.message:findi("teach lydl a lesson") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hemia_Skemner.lua#L15) Freeport, Nothing, Slay, experimental, spellbook, powerful, appears, locked · request, hunt |
| event\_trade · 22 | A Locked Book #13863 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hemia_Skemner.lua#L23) justice, magic, world, done · variable • Faction Arcane Scientists #220 10 • Faction Knights of Truth #281 2 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward none · XP 500 · coin math.random(10)c math.random(10)s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01270

**Hollish Tnoops** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hollish_Tnoops.lua)

NPC candidates 9144

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · - | — | depop |

## T01271

**Hyrill Pon** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hyrill_Pon.lua)

NPC candidates 9060

**Inputs** · hail / drown.\* sorrow / letter.\* yiz / blasted eye

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hyrill_Pon.lua#L3) Leave, Can't, sorrows, drown, peace · standing, question |
| event\_say · 4 | e.message:findi("drown.\* sorrow") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hyrill_Pon.lua#L5) drinks, alone, leave · gratitude, trade, standing |
| event\_say · 6 | e.message:findi("letter.\* yiz") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hyrill_Pon.lua#L7) \[blasted eyes\] · Yiz, Last, searching, worthless, blasted, brother, heard · question |
| event\_say · 8 | e.message:findi("blasted eye") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hyrill_Pon.lua#L9) business, none |
| event\_trade · 16 | Torn Parchment #18010 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hyrill_Pon.lua#L17) Peh, Wun, Toque, Yiz, Hmm, Lynuga, Yeah, Foreign, Quarter, Neria, Highpass, Hold, Grobb, intelligence • Faction Commons Residents #346 10 • Faction The Freeport Militia #330 2 • Faction Knights of Truth #281 2 • Faction Priests of Marr #362 1 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · 23 | Jeweled Skull #13987 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hyrill_Pon.lua#L24) brother, holding, shivers, found, sends · question • Faction Commons Residents #346 100 • Faction The Freeport Militia #330 25 • Faction Knights of Truth #281 25 • Faction Priests of Marr #362 15 • QuestReward Jeweled Skull #13988 · XP 2000 · coin 0c 0s 0g 0p |
| event\_trade · 30 | Jeweled Skull #13988 | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Hyrill_Pon.lua#L31) Hmmm, Neria, Highpass, Hold, thought, second, price, chum · trade • Faction Commons Residents #346 25 • Faction The Freeport Militia #330 6 • Faction Knights of Truth #281 6 • Faction Priests of Marr #362 3 • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01272

**Janam Rekish** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Janam_Rekish.lua)

NPC candidates 9116

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Janam_Rekish.lua#L3) Rebby, Though, Them's, donations, merchants, nothin', regular, suppose · greeting, trade |
| event\_trade · 10 | Note to Janam #18015 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Janam_Rekish.lua#L11) Harkin, scribbles, heads, both, gets, lose · standing • QuestReward Note to Harkin #18016 · XP 375 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01273

**Joshua** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Joshua.lua)

NPC candidates 9121

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | bucket of water #29008 | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Joshua.lua#L7) Joshua's, collapsed, emaciated, enfolds, glimmer, outside · gratitude • QuestReward bucket of pure water #29009 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01274

**Jyle Windshot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Jyle_Windshot.lua)

NPC candidates 9008

**Inputs** · hail / treant wood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Jyle_Windshot.lua#L5) looking · greeting, question |
| event\_say · 6>7 | e.message:findi("treant wood") → fac \< 6 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Jyle_Windshot.lua#L8) Faydarks, Freeport, Small, Lantern, Treant, Wood, dangerous, courier, require, closer, filled |
| event\_say · 6>9 | e.message:findi("treant wood") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Jyle_Windshot.lua#L10) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · 18 | Small Lantern #13003 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Jyle_Windshot.lua#L19) Mostly, Highkeep, lantern, friend, thanks, night, card · gratitude • Faction Faydarks Champions #246 1 • Faction King Tearis Thex #279 1 • Faction Clerics of Tunare #226 1 • Faction Soldiers of Tunare #310 1 • Faction Crushbone Orcs #234 -1 • QuestReward pool Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| a wooden heart #12334 · XP 50 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01275

**Klom Jysun** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua)

NPC candidates 9085

**Inputs** · hail / monk / interested / various components / cap / bracer / sleeve / sandal / trouser / glove / robe / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L4) \[monk\] · Pleasure, Klom, Jysun, Grandmaster, Ashen, Order, Freeport, Nowadays, Fist, sometime, training, members, watched, change · question · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("monk") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L6) \[interested\] · navigational, interested, gathering, crafting, disciple |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("interested") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L8) \[various components / want\] · Ashen, Order, First, Fistfighters, Sewing, Kit, Inside, Loom, appropriate, components, component, materials, crafting • SummonCursorItem Fistfighters Sewing Kit #17261 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("various components") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L11) \[Cap / Bracers / Sleeves / Sandals / Trousers / Gloves / Robes / want to craft\] · Freeport, Stonehand, Cap, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes, challenge, component, crafting, monsters, patterns · request |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L13) 2, Matted, Lion, Pelts, 1, Malachite, Snake, Scales, Cloth, Cap, Loom, Stonehand, certainly, important • SummonCursorItem An Enchanted Cap Pattern #22583 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L16) 1, Matted, Lion, Pelt, 2, Rat, Ears, Coyote, Cloth, Wristband, Loom, Bracer, Stonehand, seriously • SummonCursorItem An Enchanted Bracer Pattern #22584 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L19) 2, Matted, Lion, Pelts, Tails, Cloth, Sleeves, Loom, Stonehand, representation, especially, assembly, material, bruises • SummonCursorItem An Enchanted Sleeves Pattern #22586 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sandal") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L22) Lightweight, Sandals, Stoenhand, 3, Matted, Lion, Pelts, 1, Giant, Spider, Egg, Sack, 2, Severed · request • SummonCursorItem An Enchanted Sandals Pattern #22585 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("trouser") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L25) Trousers, Initiate, Ashen, Fist, 4, Matted, Lion, Pelts, 1, Cutthroat, Insignia, Ring, Spider, Venom • SummonCursorItem An Enchanted Trousers Pattern #22587 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L28) 3, Matted, Lion, Pelts, 1, Giant, Scarab, Eye, Rat, Whisker, Ale, Armadillo, Carapace, Loom • SummonCursorItem An Enchanted Gloves Pattern #22588 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("robe") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L31) \[favor\] · 5, Matted, Lion, Pelts, 1, High, Quality, Cat, Pelt, Mane, Leaf, Scarab, Carapace, Giant • SummonCursorItem An Enchanted Robe Pattern #22589 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("favor") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L34) Grandmaster, Hall, Truth, Firansad, Orc, Toes, presented, becoming, headband, insisted, intended · request, directions, gratitude |
| event\_say · 36>37 | otherwise → e.message:findi("hail") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L38) Pleasure, Klom, Jysun, Grandmaster, Ashen, Order, Freeport, Nowadays, Fist, sometime, training, members, watched, change · variable |
| event\_trade · 46 | Kloms Blessed Headband #9934 + Orc Toes #9920 + Orc Toes #9920 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Klom_Jysun.lua#L47) Ashen, Fist, unquestioned, willingness, dedication, gratitude, assigned · request • Faction Ashen Order #361 25 • Faction Knights of Truth #281 3 • Faction Silent Fist Clan #309 1 • QuestReward Kloms Brass Knuckles #9939 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01276

**Krazen Loosh** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Krazen_Loosh.lua)

NPC candidates 9143

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Krazen_Loosh.lua#L7) collection, unmovable, energies, towering, clearly |
| event\_waypoint\_arrive · 12 | e.wp == 8 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Krazen_Loosh.lua#L13) Alayle, Qeynos, message · greeting • signal Guard\_Alayle · 9141, 1 |
| event\_signal · - | — | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Krazen_Loosh.lua#L20) penetrate, powerful, clearly, force, place |
| event\_signal · - | — | signal Guard\_Lithnon · 9106, 1 |

## T01277

**Lady Shae** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua)

NPC candidates 9058

**Inputs** · hail / no house / wine / steel warriors sent me / shintl / house of pancakes / house of style / house of pain / dyllin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L3) \[house\] · Lady, Shae, House, Dumas, someone, always, meet · greeting, question |
| event\_say · 4 | e.message:findi("no house") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L5) evening, snobs, care, hang, kind · trade, question |
| event\_say · 6 | e.message:findi("wine") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L7) Pandos, bodyguard, telling, drink, keeps, white |
| event\_say · 8 | e.message:findi("steel warriors sent me") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L9) \[Shintl\] · Militia, Shintl, Lowbrew, checking, appears, ignored, leaving, coming · gratitude, trade |
| event\_say · 10 | e.message:findi("shintl") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L11) Teir, Dal, Mail, Let's, delivered, innkeeper, nightmare, teir'dal, mention |
| event\_say · 12 | e.message:findi("house of pancakes") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L13) pancakes, house |
| event\_say · 14 | e.message:findi("house of style") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L15) guessed |
| event\_say · 16 | e.message:findi("house of pain") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L17) interest, warriors, jesters, droll |
| event\_say · 18>19 | e.message:findi("dyllin") → not eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L20) Dyllin, Qeynos, Antonius, Highpass, Hold, yesterday, holding, guard, heard, sweet |
| event\_trade · - | — | [L27 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L27) spilling, secrets · gratitude |
| event\_trade · 29 | White Wine #13031 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L30) \[need the mail for room two\] · Pandos, Pardon, Anyway, 2, Dark, Elf, Innkeeper, receiving, forever, getting, telling, usually · gratitude • Faction FelGuard #156 2 • QuestReward none · XP 5 · coin 0c 0s 0g 0p |
| event\_trade · 33 | not eq.is\_content\_flag\_enabled("Classic\_OldWorldDrops") and Red Wine #13030 + Red Wine #13030 + Red Wine #13030 + Red Wine #13030 | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L34) \[Dyllin\] · Antonius, Bayle, Mister, Dyllin, Oooooh, relationship, committed, riddance, another, someone · directions, standing • Faction FelGuard #156 2 • QuestReward none · XP 240 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 42 | e.wp == 12 | [L43 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lady_Shae.lua#L43) Pandos, keep, room, soon • signal Pandos\_Flintside · 9057, 3, 3000 |

## T01278

**Larn Brugal** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Larn_Brugal.lua)

NPC candidates 9113

**Inputs** · hail / war / clan deathfist / shipment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Larn_Brugal.lua#L3) \[war\] · Steel, Warrior, Bunker, continue, recruits, become, yearn, hope · variable |
| event\_say · 4 | e.message:findi("war") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Larn_Brugal.lua#L5) \[Clan Deathfist / get our shipment\] · Steel, Warriors, Clan, Deathfist, Commonlands, Groflahs, Forge, Maybe, expecting, shipment, agianst, require, warrior |
| event\_say · 6 | e.message:findi("clan deathfist") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Larn_Brugal.lua#L7) Clan, Deathfist, Cain, fight, sign |
| event\_say · 8>9 | e.message:findi("shipment") → player:GetFactionValue(NPC) \>= 100 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Larn_Brugal.lua#L10) Groflah, Groflahs, Forge, North, Freeport, shipment, thankful, service, voucher, weapons · request, directions • SummonCursorItem A Sealed Letter #18820 |
| event\_say · 8>12 | e.message:findi("shipment") → player:GetFaction(NPC) == 5 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Larn_Brugal.lua#L13) Steel, Warriors, dislike, cause, guild, prove, truly |
| event\_say · 8>14 | e.message:findi("shipment") → otherwise | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Larn_Brugal.lua#L15) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · - | — | [L22 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Larn_Brugal.lua#L22) altogether, requested, payment, fourth, sword |
| event\_trade · 24 | player:GetFactionValue(NPC) \>= 100 and Raw Short Sword 1 #12241 + Raw Short Sword 2 #12242 + Raw Short Sword 3 #12243 + Raw Short Sword 4 #12244 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Larn_Brugal.lua#L25) Groflah, formidable, sharpen, stocked, bunker, friend · request · variable • Faction Steel Warriors #311 20 • Faction Guards of Qeynos #262 4 • Faction Corrupt Qeynos Guards #230 -3 • Faction The Freeport Militia #330 -3 • Faction Knights of Truth #281 4 • QuestReward Reward Raw Short Sword #13919 · XP 1000 · coin 0c math.random(10)s math.random(10)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01279

**Linadian** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Linadian.lua)

NPC candidates 9011

**Inputs** · hail / Banded Orc Vests

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Linadian.lua#L3) \[banded orc vests\] · Tunare, practicing, merchants, tailoring, compete, finally · request, greeting |
| event\_say · 4>5 | e.message:findi("Banded Orc Vests") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Linadian.lua#L6) Glad, Deathfist, Crushbone, Clan, legionnaire, interested, protection, materials, repelling · trade |
| event\_say · 4>7 | e.message:findi("Banded Orc Vests") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Linadian.lua#L8) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · 16 | player:GetFactionValue(NPC) \>= 0 and Deathfist Shoulderpads #13917 + Deathfist Shoulderpads #13917 + Deathfist Slashed Belt #13916 + gold 10 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Linadian.lua#L17) Grand, Hold, Orc, merchants, business, stench, vests, nose · trade • Faction Kelethin Merchants #276 5 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • Faction Anti-mage #5002 1 • QuestReward Banded Orc Vest #12187 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · 23 | player:GetFactionValue(NPC) \>= 0 and Crushbone Shoulderpads #13319 + Crushbone Shoulderpads #13319 + Crushbone Belt #13318 + Silk Swatch #16482 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Linadian.lua#L24) Grand, Hold, Orc, merchants, business, stench, vests, nose · trade • Faction Kelethin Merchants #276 5 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • Faction Anti-mage #5002 1 • QuestReward Banded Orc Vest #12187 · XP 150 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01280

**Lorme Tredore** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lorme_Tredore.lua)

NPC candidates 9078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A tattered note #18740 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lorme_Tredore.lua#L5) Academy, Arcane, Sciences, Lorme, Tredore, Master, Magician, represent, welcome, guild, let's, pride · greeting · variable • Faction Arcane Scientists #220 100 • Faction Knights of Truth #281 25 • Faction Opal Darkbriar #296 -15 • Faction The Freeport Militia #330 -15 • QuestReward Used Violet Robe\* #13559 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 11 | Fleshy Orb #13951 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Lorme_Tredore.lua#L12) Guard, Jenkins, Tsk, appreciation, yesterday, bringing, training, require · request, gratitude • QuestReward pool Fine Steel Long Sword #5350 \| Fine Steel Two Handed Sword #5351 \| Fine Steel Short Sword #5352 \| Fine Steel Scimitar #5353 \| Fine Steel Warhammer #6350 \| Fine Steel Morning Star #6351 \| Fine Steel Great Staff #6352 \| Fine Steel Dagger #7350 \| Fine Steel Spear #7351 \| Fine Steel Rapier #7352 · XP 3000 · coin 0c mat |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01281

**Monia Oakstone** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Monia_Oakstone.lua)

NPC candidates 9097

**Inputs** · hail / prisoner / on.\* end

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Monia_Oakstone.lua#L3) Pay, Freeport, Vile, authorities, powerful, mind · trade |
| event\_say · 4 | e.message:findi("prisoner") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Monia_Oakstone.lua#L5) \[one on the end\] · Stay, prisoners, beggars, brought, militia, mostly |
| event\_say · 6 | e.message:findi("on.\* end") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Monia_Oakstone.lua#L7) Pietro, community, accident, stitches, terrible, brought |

## T01282

**Nusk Treton** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Nusk_Treton.lua)

NPC candidates 9063

**Inputs** · hail / arcane scientist / locked journal / seek out Lenka / arcane scientist \| locked journal \| seek out Lenka

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Nusk_Treton.lua#L5) \[arcane scientist\] · Freeport, Norrath, scientist, wondrous, arcane, place, trade · question |
| event\_say · 6>7 | fac \< 5 → e.message:findi("arcane scientist") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Nusk_Treton.lua#L8) \[locked journal\] · Grand, Freeport, Alas, awaiting, compiled, remember, research, academy · request |
| event\_say · 6>9 | fac \< 5 → e.message:findi("locked journal") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Nusk_Treton.lua#L10) \[seek out Lenka\] · Anon, Lenka, Stoutheart, colleague, counting, ak'anon, already, private · request, directions |
| event\_say · 6>11 | fac \< 5 → e.message:findi("seek out Lenka") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Nusk_Treton.lua#L12) Lenka, Stoutheart, Freeport, appreciative, strongbox, forward, inquire, journal · request, directions |
| event\_say · 14>15 | fac == 5 → e.message:findi("arcane scientist") or e.message:findi("locked journal") or e.message:findi("seek out Lenka") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Nusk_Treton.lua#L16) Academy, Arcane, Science, Perform, Tara, Neklene, mouth, prove, tasks, worth, word |
| event\_say · 18>19 | fac \> 5 → e.message:findi("arcane scientist") or e.message:findi("locked journal") or e.message:findi("seek out Lenka") | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Nusk_Treton.lua#L20) Academy, Arcane, Science, faithful, member, leave, sight, ally · standing |
| event\_trade · 28 | player:GetFaction(NPC) \< 5 and A Strongbox #13860 | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Nusk_Treton.lua#L29) Grand, Most, fantastic, complete, research, little, money · gratitude • Faction Arcane Scientists #220 10 • Faction Knights of Truth #281 2 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward none · XP 100 · coin math.random(10)c math.random(10)s math.random(5)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01283

**Opal Darkbriar** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Opal_Darkbriar.lua)

NPC candidates 9073

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A tattered note #18739 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Opal_Darkbriar.lua#L5) Academy, Arcane, Sciences, Here's, welcome, guild, let's, robes, wear · greeting • Faction Arcane Scientists #220 100 • Faction Knights of Truth #281 25 • Faction Opal Darkbriar #296 -15 • Faction The Freeport Militia #330 -15 • QuestReward Patched Violet Robe\* #13558 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01284

**Palon Deskeb** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Palon_Deskeb.lua)

NPC candidates 9072

**Inputs** · hail / marr minnow / get the minnow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Palon_Deskeb.lua#L3) \[Marr Minnows\] · Pleased, Academy, Marr, Minnows, underneath, flourish, clear, shame, sorts · question · variable |
| event\_say · 4 | e.message:findi("marr minnow") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Palon_Deskeb.lua#L5) \[get the minnow\] · Marr, Minnow, Temple, someone, swims, dead, live, near |
| event\_say · 6>7 | e.message:findi("get the minnow") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Palon_Deskeb.lua#L8) Offer, Maybe, minnows, swim · request • SummonCursorItem A Jar of Liquid #13861 |
| event\_say · 6>10 | e.message:findi("get the minnow") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Palon_Deskeb.lua#L11) Academy, Arcane, Science, Perform, Tara, Neklene, mouth, prove, tasks, worth, word |
| event\_say · 6>12 | e.message:findi("get the minnow") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Palon_Deskeb.lua#L13) Academy, Arcane, Science, faithful, member, leave, sight, ally · standing |
| event\_trade · 21 | player:GetFactionValue(NPC) \>= 100 and Fish in a Jar #13862 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Palon_Deskeb.lua#L22) Marr, Minnow, Academy, Arcane, Science, beautiful, aquarium, friend, reward, grand · gratitude • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward pool Torch #13002 \| Ration #13007 · XP 100 · coin math.random(10)c math.random(5)s math.random(0,2)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01285

**Pandos Flintside** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Pandos_Flintside.lua)

NPC candidates 9057

**Inputs** · hail / brownloe bakery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | Bakery == 0 → e.message:findi("hail") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Pandos_Flintside.lua#L6) strangers, converse, course, muffin, unless · greeting, question |
| event\_say · 4>7 | Bakery == 0 → e.message:findi("brownloe bakery") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Pandos_Flintside.lua#L8) Lady, Shae, friend, minute, thanks, close, fine · gratitude • start 85 • set\_timer "Pandos", 5000 |
| event\_trade · 20 | muffin \> 0 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Pandos_Flintside.lua#L22) Mmmm, Don't, Lady, Shae, delicious, bakery, myself, smells, sense · question • Faction Faydarks Champions #246 1 • Faction King Tearis Thex #279 1 • Faction Clerics of Tunare #226 1 • Faction Soldiers of Tunare #310 1 • Faction Crushbone Orcs #234 -1 • QuestReward none · XP 5 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 39 | xloc == -693 and yloc == -279 and Bakery == 1 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Pandos_Flintside.lua#L42) muffins, famous • signal Pincia\_Brownloe · 9088, 1, 10000 |
| event\_timer · 44 | xloc == -497 and yloc == -204 and Bakery == 2 | stop\_timer "Pandos" |
| event\_signal · 52 | e.signal == 1 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Pandos_Flintside.lua#L53) delicious, tomorrow, duty, i'll · gratitude • signal Pincia\_Brownloe · 9088, 2, 10000 |
| event\_signal · 57 | e.signal == 3 | [L58 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Pandos_Flintside.lua#L58) Lady, Shae • signal Lady\_Shae · 9058, 3 |

## T01308

**peasant woman** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/peasant_woman.lua)

NPC candidates 9122

**Inputs** · take / water

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "help", 3000000 |
| event\_timer · 7>9 | e.timer == "help" → endicRandom \< 50 | [L10 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/peasant_woman.lua#L10) \[water\] · buckets, grunts, strain, fills, frail |
| event\_say · 18 | e.message:findi("take") | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/peasant_woman.lua#L19) Surely, shallowly, grateful, breathe, brother, forever · request • SummonCursorItem bucket of water #29008 |
| event\_say · 21 | e.message:findi("water") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/peasant_woman.lua#L22) \[take this water to him\] · Aye, brother, burnin', needin', little, m'lord · request |

## T01286

**Pincia Brownloe** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Pincia_Brownloe.lua)

NPC candidates 9088

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Pincia_Brownloe.lua#L3) Brownloe, Bakery, Nothing, Muffin, compares, muffins, welcome, taste, yearn · greeting |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · 13 | e.signal == 1 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Pincia_Brownloe.lua#L14) batch, fresh, came, luck, oven • signal Pandos\_Flintside · 9057, 1, 10000 |
| event\_signal · 16 | e.signal == 2 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Pincia_Brownloe.lua#L17) Farewell, tomorrow, ready • signal Pandos\_Flintside · 9057, 2, 10000 |

## T01287

**Ping Fuzzlecutter** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua)

NPC candidates 9133

**Inputs** · hail / coffin / components / special fire emerald / repair the toupee / what is the mane attraction / make the mane attraction / certain mermaid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua#L8) Lucky, Someone, Freeport, merchandise, littered |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua#L15) Step, Ping, Fuzzlecutter, Norrath, Felwithe, Kaladim, Moggok, Oggok, alchemist, products, yourself, groomer, tangles · directions, question |
| event\_say · 16>17 | e.message:findi("coffin") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua#L18) \[components\] · You're, Ping, Fizzlecutter, Freeport, Valeron, components, craftsman, discussed, traipsing, details · question |
| event\_say · 20>21 | e.message:findi("components") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua#L22) \[special fire emerald\] · enchanted, platinum, sapphire, combine, diamond · request, trade • SummonCursorItem Empty Gem Bag #17512 |
| event\_say · 26>27 | e.message:findi("special fire emerald") → eq.is\_the\_ruins\_of\_kunark\_enabled() | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua#L28) Last, emeralds, jewelers, traveled, emerald, jeweler |
| event\_say · 30 | e.message:findi("repair the toupee") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua#L31) \[Mane Attraction / make the Mane Attraction\] · Mane, Attraction, Seeing, 100, 5, warranty, created, seasons, suppose, always |
| event\_say · 32 | e.message:findi("what is the mane attraction") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua#L33) Mane, Attraction, Gnome, Charismatic, Unfortunately, attention, catching, warranty, another, created |
| event\_say · 34 | e.message:findi("make the mane attraction") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua#L35) \[certain mermaid\] · Hulking, Gorilla, original, tattered, certain, mermaid, require · request |
| event\_say · 36 | e.message:findi("certain mermaid") | [L37 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua#L37) Mane, Attraction, Faydwer, encountered, particular, beautiful, mermaid, tresses |
| event\_trade · - | — | [L43 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua#L43) Mane, Attraction, tattered, certain, gorilla, mermaid, clumps · question |
| event\_trade · 45 | Full Gem Bag #6710 | [L46 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua#L46) Bout, promised, broadly, coffin, rifles, smiles • QuestReward Gem Encrusted Casket #17080 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 49 | A Clump of Gorilla Hair #12335 + A Clump of Gorilla Hair #12335 + A Lock of Hair #12338 + A Tattered Toupee #12337 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ping_Fuzzlecutter.lua#L50) Mane, Attraction, Guaranteed, Err, 1000, charismatic, warranty, forever, genuine, helper • Faction Coalition of Tradefolk #229 5 • Faction Knights of Truth #281 5 • Faction Merchants of Qeynos #291 3 • Faction Coalition of Tradefolk Underground #336 5 • QuestReward Mane Attraction #12254 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01288

**Plagus Ladeson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua)

NPC candidates 9112

**Inputs** · hail / Milea / Toala / in east karana / new warrior / seek deeds / crave battle / veteran / new warrior \| seek deeds \| crave battle \| veteran

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L5) \[new warrior / veteran\] · Bunker, veteran, warrior, welcome · greeting, question · variable |
| event\_say · 6 | e.message:findi("Milea") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L7) \[Toala\] · Milea, Clothspinner, Steel, Warrior, Qeynos, Freeport, Toala, adventure, attracted, probably, transfer, another · directions |
| event\_say · 8 | e.message:findi("Toala") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L9) Toala, Cain, Darkmoore, Qeynos, Norrath, strong-hearted, beautiful, romantic, chooses, mystery · question |
| event\_say · 10 | e.message:findi("in east karana") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L11) Milea, Clothspinner, Cain, immediately, command, master, travel, allow · request, directions • SummonCursorItem Sealed Note #18934 |
| event\_say · 13>14 | fac \< 5 → e.message:findi("new warrior") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L15) \[seek deeds / crave battle\] · Bunker, Steel, Warriors, strengths, battles, further, battle, growth · directions, question |
| event\_say · 13>16 | fac \< 5 → e.message:findi("seek deeds") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L17) \[Steel Warriors sent you\] · Steel, Warriors, Recently, Hog, Caller's, Inn, Freeport, Lady, Shae, Militia, frequent, involved, probably, matters · request, directions, question |
| event\_say · 13>18 | fac \< 5 → e.message:findi("crave battle") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L19) Aye, Ask, Cain, Darkmoore, Clan, Deathfist, shoulders, underhand, shoulder, striking, contact |
| event\_say · 13>20 | fac \< 5 → e.message:findi("veteran") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L21) \[Milea\] · Bunker, Hall, Steel, Qeynos, Milea, weaponmasters, apologize, bunker's, instead, joining |
| event\_say · 23>24 | fac == 5 → e.message:findi("new warrior") or e.message:findi("seek deeds") or e.message:findi("crave battle") or e.message:findi("veteran") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L25) Steel, Warriors, dislike, cause, guild, prove, worth |
| event\_say · 27>28 | fac \> 5 → e.message:findi("new warrior") or e.message:findi("seek deeds") or e.message:findi("crave battle") or e.message:findi("veteran") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L29) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · 38 | fac \< 5 and A Sealed Letter #18814 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L39) Opal, Neriak, Acedemy's, Cain, Show, Toala, information, providing, regarding, furious, secrets · question • QuestReward A Sealed Letter #18814 |
| event\_trade · 41 | fac == 5 and A Sealed Letter #18814 | [L42 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L42) Steel, Warriors, dislike, cause, guild, prove, worth |
| event\_trade · 43 | fac \> 5 and A Sealed Letter #18814 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Plagus_Ladeson.lua#L44) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01289

**Puab Closk** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua)

NPC candidates 9086

**Inputs** · hail / treant fist / who.\* clawfist / where.\* clawfist / skilled monk.\* ashen house

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L3) Puab, Closk, Master, Ashen, Order, Feel, Learn, friend, strike, cobra, fight, goals · greeting |
| event\_say · 4 | e.message:findi("treant fist") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L5) \[skilled monk of the Ashen House\] · Ashen, House, skilled, desire, treant, fists, offer · question |
| event\_say · 6>7 | e.message:findi("who.\* clawfist") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L8) Clawfist, Kerran, Norrath, Ashen, Order, knowledge, disiples, dangers, learned, braved |
| event\_say · 6>9 | e.message:findi("who.\* clawfist") → player:GetFactionValue(NPC) \>= 0 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L10) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 6>11 | e.message:findi("who.\* clawfist") → otherwise | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L12) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 14>15 | e.message:findi("where.\* clawfist") → player:GetFactionValue(NPC) \>= 100 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L16) Clawfist, Kerrans, Odus, banished, unsure, sent |
| event\_say · 14>17 | e.message:findi("where.\* clawfist") → player:GetFactionValue(NPC) \>= 0 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L18) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 14>19 | e.message:findi("where.\* clawfist") → otherwise | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L20) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 22>23 | e.message:findi("skilled monk.\* ashen house") → player:GetFactionValue(NPC) \>= 100 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L24) \[Clawfist\] · Clawfist, expecting, banished, family, former, origin · directions • SummonCursorItem Puab's Token #12369 |
| event\_say · 22>26 | e.message:findi("skilled monk.\* ashen house") → player:GetFactionValue(NPC) \>= 0 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L27) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 22>28 | e.message:findi("skilled monk.\* ashen house") → otherwise | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L29) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 37 | A tattered note #18746 | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L38) Ashen, Order, Brother, Torresk, potential, physical, refining, training, devoted · greeting · variable • Faction Ashen Order #361 100 • Faction Knights of Truth #281 15 • Faction Silent Fist Clan #309 5 • QuestReward Torn Cloth Tunic\* #13507 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · 43 | player:GetFactionValue(NPC) \>= 100 and a pawprint #12370 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Puab_Closk.lua#L44) performed, brightly, brother, loyalty, service • Faction Ashen Order #361 20 • Faction Knights of Truth #281 3 • Faction Silent Fist Clan #309 1 • QuestReward Treant Fists #12344 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01290

**Raenna Griff** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Raenna_Griff.lua)

NPC candidates 9118

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Raenna_Griff.lua#L3) Qeynos, Sentries, Passion, Knights, Truth, Marr, Dismal, Rage, corrupting, suggest, refuge, along, faith · directions, greeting · variable |

## T01291

**Ran-un** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ran-un.lua)

NPC candidates 9027

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "spar1", 5000 |
| event\_timer · 6 | e.timer == "spar1" | DoAnim eq.ChooseRandom(1,5,6,7,11,30,45,46,47) |

## T01292

**Rebby Willend** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Rebby_Willend.lua)

NPC candidates 9115

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Rebby_Willend.lua#L3) Bet, friend, wallet, fulla, money, quick · question |
| event\_trade · 10 | Message to Rebby #18923 | QuestReward Rebby's Rat Whiskers #13158 · XP 50 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01293

**Reyia Beslin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua)

NPC candidates 9084

**Inputs** · hail / orange sash / red sash / marnek jaull / task / legend \| tell you the legend / kenox \| tell you about Kenox / toran / wand / sapphire of souls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L3) \[orange sash / red sash\] · Reyia, Beslin, Ashen, Order, Sashes, handing, members, charge, orange, maybe · greeting, question · variable |
| event\_say · 4>5 | e.message:findi("orange sash") → player:GetFactionValue(NPC) \>= 225 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L6) Sash, Order, legionnaire's, lightstone, cutthroat, following, insignia · request, standing · variable |
| event\_say · 4>7 | e.message:findi("orange sash") → player:GetFaction(NPC) == 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L8) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 4>9 | e.message:findi("orange sash") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L10) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 12>13 | e.message:findi("red sash") → player:GetFactionValue(NPC) \>= 275 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L14) \[task / Marnek Jaull\] · Sash, Order, Norrath, Freeport, Told, Marnek, Jaull, challenge, travelers, children, frighten, toughest · question · variable |
| event\_say · 12>15 | e.message:findi("red sash") → player:GetFaction(NPC) == 5 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L16) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 12>17 | e.message:findi("red sash") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20 | e.message:findi("marnek jaull") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L21) Marnek, Jaull, Burning, Prince, Solusek, Dead, Antonica, Over, Prexus, Oceanlord, Though, Legends, Marnek's, necromancers · request, hunt, standing |
| event\_say · 22 | e.message:findi("task") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L23) \[tell you the legend / Marnek's wand / Sapphire of Souls\] · Marnek, Burning, Dead, Marnek's, Sapphire, Souls, Ashen, Order, assembled, receiving, creation, differed, energies · request, standing |
| event\_say · 24 | e.message:findi("legend") or e.message:findi("tell you the legend") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L25) \[tell you about Kenox\] · Burning, Dead, Marnek, Prexus, Solusek, Sapphire, Souls, Prince's, Wand, Antonica, Years, Kenox, Sensing, Marnek's · hunt, question |
| event\_say · 26 | e.message:findi("kenox") or e.message:findi("tell you about Kenox") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L27) \[what happened to Toran\] · Kenox, Marnek, Erud's, Crossing, Sir, Toran, Neshal, Solusek, Imagine, Kenox's, 25, Erudin, immediately, considered · question |
| event\_say · 28 | e.message:findi("toran") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L29) Below, Toran, Kenox, Marnek, Solusek, Marnek's, Burning, Prince, Sir, Prexus, Years, Dead, incinerating, questioned · hunt |
| event\_say · 30 | e.message:findi("wand") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L31) Marnek's, Wand, Befallen, Burning, Dead, Probably, Marnek, Antonica, throughout, believing, currently, destroyed, followers · standing |
| event\_say · 32 | e.message:findi("sapphire of souls") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L33) Sapphire, Souls, Najena, Befallen, Apparently, Sadly, currently, obtained, bargain, believe, holding · conflict |
| event\_trade · - | — | [L39 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L39) Sash, Order, earning, orange |
| event\_trade · 43 | player:GetFactionValue(NPC) \>= 225 and Greater Lightstone #10400 + Cutthroat Insignia Ring #1903 + Legionnaire's Bracer #2299 + Yellow Sash of Order #10131 | [L44 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L44) Sash, Order, yourself, honored, present, warrior, mighty · variable • Faction Ashen Order #361 50 • Faction Knights of Truth #281 7 • Faction Silent Fist Clan #309 2 • QuestReward Orange Sash of Order #10132 · XP 300 · coin 0c 0s 0g 0p |
| event\_trade · 50 | player:GetFactionValue(NPC) \>= 275 and Blackened Wand #13237 + Blackened Sapphire #13238 + Orange Sash of Order #10132 | [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Reyia_Beslin.lua#L51) Congratulations, Burning, Dead, Norrath, Master, Closk, Ashen, Order, Quellious, destruction, present, always, anyone, behalf · request · variable • Faction Ashen Order #361 75 • Faction Knights of Truth #281 11 • Faction Silent Fist Clan #309 3 • QuestReward Red Sash of Order #10133 · XP 400 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01294

**Romiak Jusathorn** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Romiak_Jusathorn.lua)

NPC candidates 9069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A tattered note #18741 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Romiak_Jusathorn.lua#L5) Romiak, Jusathorn, Master, Enchanter, Academy, environment, protect, guild, harsh, let's · request, greeting • Faction Arcane Scientists #220 100 • Faction Knights of Truth #281 25 • Faction Opal Darkbriar #296 -15 • Faction The Freeport Militia #330 -15 • QuestReward Old Violet Robe\* #13560 · XP 20 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01295

**Shana Liskia** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua)

NPC candidates 9068

**Inputs** · hail / magician \| enchanter \| wizard / special sewing kit / ready to begin / sleeve / bracer / cap / glove / sandal / trouser / robe / final assignment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L4) \[Magician / Enchanter / Wizard\] · Shana, Liskia, Enchantress, Freeport, Beguiling, Magician, Enchanter, Wizard, delighted, knowledge, newcomers, specialty, wonderful · greeting, question · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("magician") or e.message:findi("enchanter") or e.message:findi("wizard") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L6) \[special sewing kit\] · Wonderful, willingness, enchanter, gathering, initiates, training |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("special sewing kit") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L8) \[ready to begin\] · Arcane, Scientists, Armor, Freeport, Enchanted, Sewing, Kit, components, collected, different, magically, materials |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready to begin") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L10) \[want / I want to craft a cap / Caps / Bracers / Sleeves / Sandals / Trousers / Gloves / Robes\] · Arcane, Scientists, Caps, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes, collecting, components, component, difficult, mentioned · variable • SummonCursorItem Enchanted Sewing Kit #17260 |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L13) Sleeves, 2, Woven, Spider, Silks, Bone, Chips, 1, Legs, Cloth, Arcane, Scientists, necessary, addition • SummonCursorItem An Enchanted Sleeves Pattern #22586 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L16) 1, Woven, Spider, Silk, Desert, Tarantula, Chitin, Armadillo, Tooth, Cloth, Arcane, Scientists, Bracer, channeling • SummonCursorItem An Enchanted Bracer Pattern #22584 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L19) 2, Woven, Spider, Silks, 1, Snake, Fang, Chunk, Meat, Cloth, Cap, Arcane, Scientists, attackers • SummonCursorItem An Enchanted Cap Pattern #22583 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L22) Gloves, Isola, While, 3, Woven, Spider, Silks, 1, Giant, Scarab, Brain, High, Quality, Cat • SummonCursorItem An Enchanted Gloves Pattern #22588 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sandal") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L25) Sandals, 3, Woven, Spider, Silks, 1, Coyote, Pelt, 2, Black, Bear, Paws, Urticating, Hairs • SummonCursorItem An Enchanted Sandals Pattern #22585 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("trouser") | [L28 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L28) 4, Woven, Spider, Silks, 1, Embalming, Dust, Rotting, Zombie, Skull, Armadillo, Tail, Arcane, Scientists • SummonCursorItem An Enchanted Trousers Pattern #22587 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("robe") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L31) \[final assignment\] · 5, Woven, Spider, Silks, 1, Snake, Bile, Cutthroat, Golden, Tooth, Shadow, Wolf, Tibia, Orc • SummonCursorItem An Enchanted Robe Pattern #22589 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("final assignment") | [L34 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L34) Recently, Fearing, Teridsan, 2, Lion, Teeth, confiscated, permission, anything, appeared, necklace · request, hunt, directions |
| event\_say · 36>37 | otherwise → e.message:findi("hail") | [L38 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L38) Shana, Liskia, Enchantress, Freeport, delighted, knowledge, wonderful, academy, studied · greeting · variable |
| event\_trade · 46 | Lion Tooth #9917 + Lion Tooth #9917 + Shanas Necklace #9933 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shana_Liskia.lua#L47) presented, necklace, teaching, academy, sincere · request, directions, gratitude · variable • Faction Arcane Scientists #220 25 • Faction Knights of Truth #281 6 • Faction Opal Darkbriar #296 -3 • Faction The Freeport Militia #330 -3 • QuestReward Dagger of the Academy #9938 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01296

**Shintl Lowbrew** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shintl_Lowbrew.lua)

NPC candidates 9056

**Inputs** · hail / hollish / opal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shintl_Lowbrew.lua#L3) nothing, slaying, beasts, mighty, city · directions, greeting, question |
| event\_say · 4 | e.message:findi("hollish") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shintl_Lowbrew.lua#L5) Hollish, character, confusing, someone, heard, speak |
| event\_say · 6 | e.message:findi("opal") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shintl_Lowbrew.lua#L7) Opal, Freeport, Academy, Arcane, Science, friend, works |
| event\_waypoint\_arrive · 14 | e.wp == 7 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Shintl_Lowbrew.lua#L15) number, mail, room · question • signal Swin\_Blackeye · 9103, 1 |
| event\_death\_complete · - | — | unique\_spawn Hollish\_Tnoops · 9144, 86, 0, 704, -554, -24, 0 |

## T01297

**Sir Lucan D-Lere** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Sir_Lucan_D-Lere.lua)

NPC candidates 9018

**Inputs** · hail / shrine of innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Sir_Lucan_D-Lere.lua#L3) City, Hall, Unless, complaints, interested, business, personal, citizen · greeting |
| event\_say · 4 | e.message:findi("shrine of innoruuk") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Sir_Lucan_D-Lere.lua#L5) Pietro, Commonlands, Qeynos, Hall, Truth, Dismal, Rage, information, messenger, business, carrying, reported · request |
| event\_death\_complete · - | — | spawn2 #Sir\_Lucan\_D\`Lere · 9147, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · 16 | A Note #18816 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Sir_Lucan_D-Lere.lua#L17) Antonius, Bayle, Knights, Truth, Freeport, Try, bloodstained, allegiance, alliance, messages, staining · request, hunt, directions, conflict • Faction The Freeport Militia #330 25 • Faction Coalition of Tradefolk Underground #336 3 • Faction Knights of Truth #281 -2 • Faction Priests of Marr #362 -2 • QuestReward none · XP 5000 · coin 0c math.random(10)s 0g 0p |
| event\_trade · 24 | Slashed Militia Tunic #13926 | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Sir_Lucan_D-Lere.lua#L25) Alayle, Freeport, Militia, Unfortunately, Knights, Truth, North, importance, assisting, nothing, suggest, spend · directions, gratitude, question • Faction The Freeport Militia #330 25 • Faction Coalition of Tradefolk Underground #336 3 • Faction Knights of Truth #281 -2 • Faction Priests of Marr #362 -2 • QuestReward none · XP 7500 · coin 0c 0s math.random(10)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01298

**Swin Blackeye** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Swin_Blackeye.lua)

NPC candidates 9103

**Inputs** · hail / mail for room two

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Swin_Blackeye.lua#L3) Hog, Caller's, Inn, Don't, Freeport, establishment, usually, welcome, finest, friend · greeting, standing, conflict |
| event\_say · 4 | e.message:findi("mail for room two") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Swin_Blackeye.lua#L5) Hmmph, mail, room, show |
| event\_trade · 12 | Hog Key # 2 #12147 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Swin_Blackeye.lua#L13) See source • QuestReward A Sealed Letter #18814 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Swin_Blackeye.lua#L20) Hmmph, mail, room, show |

## T01299

**Tara Neklene** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Tara_Neklene.lua)

NPC candidates 9077

**Inputs** · hail / deathfist orcs / assist with the research / test the might of the orc oracles

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Tara_Neklene.lua#L3) \[Deathfist orcs\] · Deathfist, territory, pleasure, academy, always, travel · directions |
| event\_say · 4 | e.message:findi("deathfist orcs") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Tara_Neklene.lua#L5) \[assist with the research\] · Deathfist, powerful, research, services, circles, limited · trade, question |
| event\_say · 6 | e.message:findi("assist with the research") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Tara_Neklene.lua#L7) Freeport, Deathfist, apprentices, encounter, surround, yourself, cantrip · request, trade |
| event\_say · 8>9 | e.message:findi("test the might of the orc oracles") → player:GetFactionValue(NPC) \>= 200 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Tara_Neklene.lua#L10) Deathfist, appropriate, elementals, heightened, challenge, knowledge · request |
| event\_say · 8>11 | e.message:findi("test the might of the orc oracles") → player:GetFactionValue(NPC) \>= 0 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Tara_Neklene.lua#L12) Academy, Arcane, Science, Perform, Tara, Neklene, mouth, prove, tasks, worth, word |
| event\_say · 8>13 | e.message:findi("test the might of the orc oracles") → otherwise | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Tara_Neklene.lua#L14) Academy, Arcane, Science, faithful, member, leave, sight, ally · standing |
| event\_trade · 22 | Illegible Cantrip #13845 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Tara_Neklene.lua#L23) \[test the might of the orc oracles\] · Bah, Continue, Soon, understanding, apprentice, decipher, frequent, advance • Faction Arcane Scientists #220 10 • Faction Knights of Truth #281 2 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward pool Iron Ration #13005 \| Ration #13007 \| Torch #13002 \| Water Flask #13006 · XP 250 · coin math.random(15)c math.random(15)s 0g 0p |
| event\_trade · 29 | player:GetFactionValue(NPC) \>= 200 and Illegible Scroll #13225 | [L30 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Tara_Neklene.lua#L30) Wonderful, experiments, continue, survived, teaching, oracle • Faction Arcane Scientists #220 15 • Faction Knights of Truth #281 3 • Faction Opal Darkbriar #296 -2 • Faction The Freeport Militia #330 -2 • QuestReward pool Spell: Elementalkin: Air #15317 \| Spell: Elementalkin: Earth #15058 \| Spell: Elementalkin: Fire #15316 \| Spell: Elementalkin: Water #15315 · XP 500 · coin math.random(15)c math.random(15)s math.random(2)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01300

**Tarsa Yovar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Tarsa_Yovar.lua)

NPC candidates 9120

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Tarsa_Yovar.lua#L3) Dismal, Rage, Freeport, Militia, Militias, corner, friend, placed, unless, wanted · conflict |

## T01301

**Thena Lonnes** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Thena_Lonnes.lua)

NPC candidates 9087

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "spar2", 3000 |
| event\_timer · 6 | e.timer == "spar2" | DoAnim eq.ChooseRandom(1,5,6,7,11,30,45,46,47) |

## T01302

**Toala Nehron** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toala_Nehron.lua)

NPC candidates 9091

**Inputs** · hail / opal / cain darkmoore / have time / lenka stoutheart / have time \| lenka stoutheart

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toala_Nehron.lua#L5) \[have time\] · Toala, Nehron, Steel, Warriors, aspiring, another, warrior, welcome, friend · greeting |
| event\_say · 6 | e.message:findi("opal") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toala_Nehron.lua#L7) \[Cain Darkmoore\] · Opal, Darkbriar, Cain, Darkmoore, Academy, Arcane, Science, knowledge, librarian, happened, hearted, nothing · question |
| event\_say · 8 | e.message:findi("cain darkmoore") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toala_Nehron.lua#L9) Cain, Darkmoore, Steel, Warriors, guildmaster, mightiest, strongest, handsome, manliest |
| event\_say · 10>11 | fac \< 5 → e.message:findi("have time") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toala_Nehron.lua#L12) \[Lenka Stoutheart\] · Lenka, Stoutheart, Toala, Bronto, navigator, mountain, reported, someone, walking · gratitude, trade, question |
| event\_say · 10>13 | fac \< 5 → e.message:findi("lenka stoutheart") | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toala_Nehron.lua#L14) Lenka, Stoutheart, Steel, Warriors, Wolves, North, Halas, Blue, Beast, adventurer, barbarian, continent, travels, younger · directions |
| event\_say · 16>17 | fac == 5 → e.message:findi("have time") or e.message:findi("lenka stoutheart") | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toala_Nehron.lua#L18) Steel, Warriors, dislike, cause, guild, prove, worth |
| event\_say · 20>21 | fac \> 5 → e.message:findi("have time") or e.message:findi("lenka stoutheart") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toala_Nehron.lua#L22) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · 31>32 | fac \< 5 → A Sealed Letter #18814 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toala_Nehron.lua#L33) Cain, Neither, Academy, Arcane, Science, Shintl, Hollish, Put, believe, combine, command, courier, faction · request, hunt, question • QuestReward Toala's Box for heads #17971 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 31>35 | fac \< 5 → Box with Two Heads #12246 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toala_Nehron.lua#L36) Opal, Shintl, formulate, complete, halfling, killing, started · request, gratitude • Faction Steel Warriors #311 10 • Faction Guards of Qeynos #262 2 • Faction Knights of Truth #281 2 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • QuestReward silver math.random(0,10) · gold math.random(0,5) · platinum math.random(0,1) · pool Leather Skullcap #2001 \| Leather Mask #2002 \| Leather Gorget #2003 \| Leather Tunic #2004 \| Leather Shoulderpads #2005 \| Leather Cloak #2006 \| Leather Belt #2007 \| Leather Sleeves #2008 \| Leather Wristbands #2009 \| Leather Gloves #2010 \| |
| event\_trade · 44>45 | fac == 5 → A Sealed Letter #18814 | [L46 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toala_Nehron.lua#L46) Steel, Warriors, dislike, cause, guild, prove, truly |
| event\_trade · 48>49 | fac \> 5 → A Sealed Letter #18814 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toala_Nehron.lua#L50) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01303

**Toxdil** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toxdil.lua)

NPC candidates 9123

**Inputs** · hail / deadly liquid / gem of righteousness

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toxdil.lua#L3) \[deadly liquid\] · Correct, Toxdil, Whatever, allegiance, militia, reasons, brings, deadly · directions, question |
| event\_say · 4 | e.message:findi("deadly liquid") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toxdil.lua#L5) 20, Commonlands, called, deadly, liquid, pieces, rogues · directions, trade |
| event\_say · 6 | e.message:findi("gem of righteousness") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toxdil.lua#L7) Imagine, Worthless, merchant, remember, crystal, looking, bother |
| event\_trade · - | — | [L13 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toxdil.lua#L13) 20, require, create, coins, snake, venom · trade |
| event\_trade · 15 | A Sparkling Sapphire #12353 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toxdil.lua#L16) worthless, anywhere, believe, handing, sparkle · conflict • QuestReward A Tiny Key #12351 · XP 15000 · coin 0c 0s 0g 0p |
| event\_trade · 18 | A Snake Venom Sac #14017 + A Snake Venom Sac #14017 + gold 20 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Toxdil.lua#L19) apply, snake, venom • QuestReward Snake Venom #14016 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01304

**Ulia Yovar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ulia_Yovar.lua)

NPC candidates 9119

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Ulia_Yovar.lua#L3) Temple, Marr, Hall, Honor, North, Freeport, Erollisi, Dismal, Rage, corruption, spreading, kindness, cleanse, growing · directions, greeting · variable |

## T01305

**Velan Torresk** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua)

NPC candidates 9065

**Inputs** · white training sash / yellow sash of order / hail / sash / orcs / reyia \| orange and red / purple \| blue \| klom / puab \| closk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4>5 | e.message:findi("white training sash") → player:GetFactionValue(NPC) \>= 150 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L6) \[orcs / Deathfist orcs\] · Ashen, Order, Freeport, Militia, Deathfist, completing, relatively, represent, citizens, constant · request, conflict · variable |
| event\_say · 4>7 | e.message:findi("white training sash") → player:GetFaction(NPC) == 5 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L8) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 4>9 | e.message:findi("white training sash") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L10) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 12>13 | e.message:findi("yellow sash of order") → player:GetFactionValue(NPC) \>= 175 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L14) Freeport, Deathfist, Sash, Order, eliminating, surrounding, practicing, creatures, dangerous · request, directions, gratitude · variable |
| event\_say · 12>15 | e.message:findi("yellow sash of order") → player:GetFaction(NPC) == 5 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L16) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 12>17 | e.message:findi("yellow sash of order") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L18) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 20>21 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= -100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L22) \[sash\] · Velan, Torresk, Ashen, Order, training, advance, awarded, certain, helping · greeting · variable |
| event\_say · 20>23 | e.message:findi("hail") → otherwise | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L24) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 26 | e.message:findi("sash") | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L27) \[white training sash / yellow Sash of Order / Reyia / orange and red sashes\] · Sashes, Order, Sash, Reyia, trainers, training, various, charge, orange · request |
| event\_say · 28 | e.message:findi("orcs") | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L29) Deathfist, Orcs, Freeport, constantly, citizens, parties, raiding, sending · conflict |
| event\_say · 30 | e.message:findi("reyia") or e.message:findi("orange and red") | [L31 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L31) Reyia, Beslin, Sashes, Order, trainers, improve, members, charge, orange |
| event\_say · 32 | e.message:findi("purple") or e.message:findi("blue") or e.message:findi("klom") | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L33) Brother, Klom, Ashen, Order's, Master, Puab, whenever, absent, charge, second, falls |
| event\_say · 34 | e.message:findi("puab") or e.message:findi("closk") | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L35) Master, Puab, Ashen, Order, Khenur, Closk, Desert, Freeport, grandfather, nomadically, protecting, caravans, bandits |
| event\_trade · - | — | [L41 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L41) earning, white, sash |
| event\_trade · - | — | [L42 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L42) Sash, Order, earning, yellow |
| event\_trade · 45>46 | player:GetFactionValue(NPC) \>= 150 → Deathfist Pawn Scalp #13794 + Deathfist Pawn Scalp #13794 + Snake Fang #13067 + Bone Chips #13073 | [L47 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L47) Ashen, Order, Here's, addition, valuable, yourself, proven, worked · variable • Faction Ashen Order #361 25 • Faction Knights of Truth #281 3 • Faction Silent Fist Clan #309 1 • QuestReward White Training Sash #10130 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 56 | player:GetFactionValue(NPC) \>= 175 and White Training Sash #10130 + Giant Snake Rattle #13058 + Deathfist Slashed Belt #13916 + Desert Tarantula Chitin #20901 | [L57 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Velan_Torresk.lua#L57) Ashen, Order, Master, Closk, Quellious, Sash, skillful, watchful, fighter, present, behalf · gratitude · variable • Faction Ashen Order #361 50 • Faction Knights of Truth #281 7 • Faction Silent Fist Clan #309 2 • QuestReward Yellow Sash of Order #10131 · XP 750 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01306

**Yovik Splegle** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Yovik_Splegle.lua)

NPC candidates 9117

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/freportw/Yovik_Splegle.lua#L3) Beware, Freeport, Even, Arcane, Scientists, Dismal, Rage, Opal, Darkbriar, apprentices, corruption, darkening, infected, hands · warning, greeting · variable |

