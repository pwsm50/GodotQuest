# West Freeport · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a prisoner](#i02250) · [Arinna Trueblade](#i02196) · [Armorer Dellin](#i02197) · [Brena Donyld](#i02198) · [Brina Foxtripper](#i02199) · [Cain Darkmoore](#i02200) · [Captain Hazran](#i02201) · [Dooly Jonkers](#i02202) · [Driana Poxsbourne](#i02203) · [Exterminator Qalantir](#i02204) · [Ginehl Wiquar](#i02205) · [Glyssa Sonshaw](#i02206) · [Guard Alayle](#i02207) · [Guard Lithnon](#i02208) · [Hemia Skemner](#i02209) · [Hollish Tnoops](#i02210) · [Hyrill Pon](#i02211) · [Janam Rekish](#i02212) · [Joffin Sinclay](#i02213) · [Joshua](#i02214) · [Jyle Windshot](#i02215) · [Klom Jysun](#i02216) · [Krazen Loosh](#i02217) · [Lady Shae](#i02218) · [Larn Brugal](#i02219) · [Linadian](#i02220) · [Lorme Tredore](#i02221) · [Lythe Songbird](#i02222) · [Nusk Treton](#i02223) · [Opal Darkbriar](#i02224) · [Palon Deskeb](#i02225) · [Pandos Flintside](#i02226) · [peasant woman](#i02251) · [Pincia Brownloe](#i02227) · [Ping Fuzzlecutter](#i02228) · [Plagus Ladeson](#i02229) · [Puab Closk](#i02230) · [Raenna Griff](#i02231) · [Ran-un](#i02232) · [Rebby Willend](#i02233) · [Reyia Beslin](#i02234) · [Romiak Jusathorn](#i02235) · [Shana Liskia](#i02236) · [Shintl Lowbrew](#i02237) · [Sir Lucan D-Lere](#i02238) · [Swin Blackeye](#i02239) · [Tara Neklene](#i02240) · [Tarsa Yovar](#i02241) · [Taxonomist Darwin Grisk](#i02242) · [Thena Lonnes](#i02243) · [Toala Nehron](#i02244) · [Toxdil](#i02245) · [Trithalis Leredar](#i02246) · [Ulia Yovar](#i02247) · [Velan Torresk](#i02248) · [Yovik Splegle](#i02249)

## I02250

**a prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/a_prisoner.lua)

NPC candidates 9138, 9035

**Inputs** · hail / ariska zimel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "goog", 150000 |
| event\_timer · - | — | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/a_prisoner.lua#L8) Biggle, Goggle, Tiggle, Bog, Goo, bumble, ahhhh, unngh, froo · variable |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/a_prisoner.lua#L13) Aaaarghhh, Buggl, Figgle, fump, gump |
| event\_say · 14 | e.message:findi("ariska zimel") | [L15 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/a_prisoner.lua#L15) deeply, stares, eerie, eyes |
| event\_trade · 22 | Bunker Cell #1 #12196 + Bog Juice #16581 + Edible Goo #13498 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/a_prisoner.lua#L23) Bog, Goo, Blanket • [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/a_prisoner.lua#L24) Bog, Goo, Blanket • [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/a_prisoner.lua#L25) Hide, Travel, Tunaria's, corridor, clue, lerk, safe · directions • SummonItem H. K. 102 #12143 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02196

**Arinna Trueblade** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua)

NPC candidates 9100

**Inputs** · hail / warrior / ready to begin / helm / bracer / armguards / boots / greaves / gauntlets / breastplate / final task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua#L6) \[warrior\] · Arianna, Trueblade, Warlord, Steel, Warriors, Freeport, Champion, foundation, personally, teaching, training, knowing · variable |
| event\_say · 7>8 | player:Class() == "Warrior" → e.message:findi("warrior") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua#L9) \[ready to begin your testing\] · Freeports, Rest, exercises, rewarded, assured, brought, process · question |
| event\_say · 7>10 | player:Class() == "Warrior" → e.message:findi("ready to begin") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua#L11) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Steel, Warriors, Mail, Kit, Freeport, Warrior, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, combinations · request · variable • SummonItem Steel Warriors Mail Kit #17262 |
| event\_say · 7>13 | player:Class() == "Warrior" → e.message:findi("helm") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua#L14) Steel, Warrior, Bricks, Crude, Iron, Ore, Rat, Ear, Meat, Pie, Barley, Warriors, Helm, importance • SummonItem Enchanted Helm Mold #22610 |
| event\_say · 7>16 | player:Class() == "Warrior" → e.message:findi("bracer") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua#L17) Bracers, Brick, Crude, Iron, Ore, Rotting, Zombie, Skull, Snake, Bile, Tiny, Dagger, Steel, Warriors · directions • SummonItem Enchanted Bracer Mold #22611 |
| event\_say · 7>19 | player:Class() == "Warrior" → e.message:findi("armguards") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua#L20) Wearing, Bricks, Crude, Iron, Ore, Young, Kodiak, Paws, Plains, Cat, Scalp, Freeport, Stout, Steel • SummonItem Enchanted Armguard Mold #22613 |
| event\_say · 7>22 | player:Class() == "Warrior" → e.message:findi("boots") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua#L23) Boots, Being, Bricks, Crude, Iron, Ore, Shadow, Wolf, Tibia, Spiderling, Eyes, Steel, Warriors, especially • SummonItem Enchanted Boot Mold #22612 |
| event\_say · 7>25 | player:Class() == "Warrior" → e.message:findi("greaves") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua#L26) While, Bricks, Crude, Iron, Ore, Giant, Fire, Beetle, Brain, Lion, Tail, Bottle, Young, Puma • SummonItem Enchanted Greaves Mold #22614 |
| event\_say · 7>28 | player:Class() == "Warrior" → e.message:findi("gauntlets") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua#L29) Keeping, Suffering, Bricks, Crude, Iron, Ore, Armadillo, Tail, Severed, Orc, Foot, Spider, Legs, Steel · conflict • SummonItem Enchanted Gauntlet Mold #22615 |
| event\_say · 7>31 | player:Class() == "Warrior" → e.message:findi("breastplate") | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua#L32) \[final task\] · Steel, Warriors, Breastplate, Bricks, Crude, Iron, Ore, Deathfist, Orc, Skull, Woven, Spider, Silk, Armadillo · request · variable • SummonItem Enchanted Breastplate Mold #22616 |
| event\_say · 7>34 | player:Class() == "Warrior" → e.message:findi("final task") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua#L35) However, Pristine, Giant, Scarab, Leg, Lion, Paw, Vial, Smoke, assistance, presenting, graduates, retrieve, training |
| event\_trade · 43>44 | player:Class() == "Warrior" → Pristine Giant Scarab Leg #9919 + Greater Cat Paw #9918 + Vial of Smoke #9923 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Arinna_Trueblade.lua#L45) Steel, Warriors, creatures, couldn't, magical, normal, proven · hunt · variable • SummonItem Jagged Blade of the Steel Warrior #9940 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02197

**Armorer Dellin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Armorer_Dellin.lua)

NPC candidates 9007

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Armorer_Dellin.lua#L8) Militia, Armory, Token, Toll, Gate, Commonlands, Guard, Valon, initiated, reserve, suggest, member, speak · greeting |
| event\_trade · 15 | player:GetFaction(NPC) \> 4 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Armorer_Dellin.lua#L16) Freeport, Militia, reserves, yourself, proven, join |
| event\_trade · 17 | Militia Armory Token #12273 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Armorer_Dellin.lua#L18) Freeport, Militia, Sir, Lucan, Remember, North, questions, commands, decision, wherever, require · directions, greeting • SummonItem Reserve Militia Tunic #3097 • Faction The Freeport Militia #330 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Knights of Truth #281 -30 • Faction Priests of Marr #362 -30 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02198

**Brena Donyld** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Brena_Donyld.lua)

NPC candidates 9094

Source text matches [T01238](../../zones/freportw/t-freportw.md#t01238). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02199

**Brina Foxtripper** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Brina_Foxtripper.lua)

NPC candidates 9096

Source text matches [T01239](../../zones/freportw/t-freportw.md#t01239). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02200

**Cain Darkmoore** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Cain_Darkmoore.lua)

NPC candidates 9092

**Inputs** · hail / clan deathfist / bigger problem / green and blue

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Cain_Darkmoore.lua#L5) \[Clan Deathfist\] · Steel, Warriors, Freeport, Norrath, Clan, Deathfist, extermination, disciplines, training, created, mission · greeting · variable |
| event\_say · 6 | e.message:findi("clan deathfist") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Cain_Darkmoore.lua#L7) \[the green and blue\] · Commonlands, Clan, Deathfist, Freeport, themselves, committed, destroyed, residents, traveling · hunt, trade |
| event\_say · 8 | e.message:findi("bigger problem") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Cain_Darkmoore.lua#L9) Freeport, Militia, Hall, Truth, Knights, so-called, campaign, already, problem, started · directions |
| event\_say · 10>11 | player:Class() == "Warrior" → e.message:findi("green and blue") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Cain_Darkmoore.lua#L12) warriors, prepare, skilled, battle, blades |
| event\_trade · 20 | Deathfist Slashed Belt #13916 + Deathfist Slashed Belt #13916 + Deathfist Slashed Belt #13916 + Deathfist Slashed Belt #13916 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Cain_Darkmoore.lua#L21) \[bigger problem\] · commonlands, problem, bigger, fine, move · variable • Faction The Freeport Militia #330 -1 • Faction Steel Warriors #311 1 • Faction Guards of Qeynos #262 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction Knights of Truth #281 1 • AddEXP 100 • GiveCash 0, 0, 8, 0 |
| event\_trade · 30 | Deathfist Slashed Belt #13916 + Deathfist Slashed Belt #13916 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Cain_Darkmoore.lua#L31) \[bigger problem\] · commonlands, problem, bigger, fine, move · variable • Faction The Freeport Militia #330 -1 • Faction Steel Warriors #311 1 • Faction Guards of Qeynos #262 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction Knights of Truth #281 1 • AddEXP 100 • GiveCash 0, 0, 8, 0 |
| event\_trade · 40 | Tattered Note #18748 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Cain_Darkmoore.lua#L41) Steel, Warriors, Freeport, Show, Clan, Deathfist, outskirts, warrior, welcome, bunker, mettle · greeting • SummonItem Dirty Training Tunic\* #13572 • Faction Steel Warriors #311 100 • Faction Guards of Qeynos #262 20 • Faction Corrupt Qeynos Guards #230 -15 • Faction The Freeport Militia #330 -15 • Faction Knights of Truth #281 20 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02201

**Captain Hazran** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Captain_Hazran.lua)

NPC candidates 9109

**Inputs** · hail / clan deathfist / bigger problem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Captain_Hazran.lua#L5) \[Clan Deathfist\] · Freeport, Militia, House, Clan, Deathfist, accepted, citizen, command, welcome, assist · greeting |
| event\_say · 6 | e.message:findi("clan deathfist") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Captain_Hazran.lua#L7) Clan, Deathfist, Commonlands, Sir, Lucan, Deathfits, Belt, Freeport, extermination, allegiance, nuisance, ordered, receive · request, hunt, conflict |
| event\_say · 8 | e.message:findi("bigger problem") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Captain_Hazran.lua#L9) Knights, Truth, so-called, campaign, already, problem, started |
| reward\_belts · - | — | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Captain_Hazran.lua#L14) Militia, Beware, performed, material, warrior, though, call · warning |
| reward\_belts · - | — | Faction The Freeport Militia #330 5 \* count |
| reward\_belts · - | — | Faction Priests of Marr #362 -1 \* count |
| reward\_belts · - | — | Faction Knights of Truth #281 -1 \* count |
| reward\_belts · - | — | Faction Coalition of Tradefolk Underground #336 1 \* count |
| reward\_belts · - | — | AddEXP 14000 \* count |
| reward\_belts · - | — | GiveCash 0, 0, 3 \* count, 0 |
| event\_trade · 27 | Deathfist Slashed Belt #13916 + Deathfist Slashed Belt #13916 + Deathfist Slashed Belt #13916 + Deathfist Slashed Belt #13916 | reward\_belts reward\_belts e, 4 |
| event\_trade · 29 | Deathfist Slashed Belt #13916 + Deathfist Slashed Belt #13916 + Deathfist Slashed Belt #13916 | reward\_belts reward\_belts e, 3 |
| event\_trade · 31 | Deathfist Slashed Belt #13916 + Deathfist Slashed Belt #13916 | reward\_belts reward\_belts e, 2 |
| event\_trade · 33 | Deathfist Slashed Belt #13916 | reward\_belts reward\_belts e, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02202

**Dooly Jonkers** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Dooly_Jonkers.lua)

NPC candidates 9076

**Inputs** · hail / retlon

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Dooly_Jonkers.lua#L3) Academy, Arcane, Science, Nowhere, Norrath, learning, greater, welcome, center · directions, greeting · variable |
| event\_say · 4 | e.message:findi("retlon") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Dooly_Jonkers.lua#L5) Retlon, Crushbone, kidnapped, haven't, report, since, sorry |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02203

**Driana Poxsbourne** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Driana_Poxsbourne.lua)

NPC candidates 9013

**Inputs** · hail / reagent

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Driana_Poxsbourne.lua#L4) Najena, associating, yourself, likes, best · greeting · variable |
| event\_say · 5 | e.message:findi("reagent") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Driana_Poxsbourne.lua#L6) Mage, Najena, 3, Mages, apprentices, substance, infamous, reagents, employs · request, question |
| event\_trade · 13 | Reagent pouch #1797 + Reagent pouch #1797 + Reagent pouch #1797 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Driana_Poxsbourne.lua#L14) hahahaaahhahehehe, substance, wonderful, heheh, spill · variable • SummonItem Putrid substance #1793 • Faction Bloodsabers #221 1 • Faction Opal Darkbriar #296 1 • Faction Corrupt Qeynos Guards #230 1 • Faction Guards of Qeynos #262 -1 • Faction Priests of Life #341 -1 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02204

**Exterminator Qalantir** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Exterminator_Qalantir.lua)

NPC candidates 9128

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Exterminator_Qalantir.lua#L4) Pleased, Freeport, interested, newcomer, whiskers, clearly, granted · request, gratitude, trade |
| event\_trade · 11 | Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 + Rat Whiskers #13071 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Exterminator_Qalantir.lua#L12) thanks, isn't, offer, work · gratitude • Faction Coalition of Tradefolk Underground #336 1 • Faction The Freeport Militia #330 1 • Faction Knights of Truth #281 -1 • Faction Priests of Marr #362 -1 • AddEXP 50 • GiveCash 1, 2, 1, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02205

**Ginehl Wiquar** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ginehl_Wiquar.lua)

Empty file. No dialogue inferred.

## I02206

**Glyssa Sonshaw** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Glyssa_Sonshaw.lua)

NPC candidates 9067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Sealed Parchment #1772 + Odd Cold Iron Necklace #14585 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Glyssa_Sonshaw.lua#L8) Brell, Serilis, Deliver, information, construct, enlighten, reluctant, follower · request • SummonItem Odd Cold Iron Necklace #14585 • SummonItem Sealed Parchment #1779 • Faction Arcane Scientists #220 10 • Faction Knights of Truth #281 2 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02207

**Guard Alayle** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Guard_Alayle.lua)

NPC candidates 9141

**Inputs** · hail / truth is good \| Paladin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Guard_Alayle.lua#L4) Militia, House, restricted, business, citizen, grounds, unless · greeting, standing |
| event\_say · 5 | e.message:findi("truth is good") and player:Class() == "Paladin" | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Guard_Alayle.lua#L6) Ssshhh, Pipe, Kalatrina, Hall, Truth, nothing, others, cover, given, leave · standing |
| event\_trade · 13>14 | player:Class() == "Paladin" → Sealed Letter #18817 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Guard_Alayle.lua#L15) Kala, Sir, Lucan, Lere's, immediately, messenger, d'lere's, quarters, father · request, gratitude, standing • SummonItem Tattered Flier #18818 • Faction Steel Warriors #311 1 • Faction Guards of Qeynos #262 1 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • Faction Knights of Truth #281 1 • unique\_spawn Krazen\_Loosh · 9143, 87, 0, -154, -55, -10, 256 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Guard_Alayle.lua#L30) Run, late |
| event\_signal · - | — | signal Krazen\_Loosh · 9143, 1, 30000 |

## I02208

**Guard Lithnon** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Guard_Lithnon.lua)

NPC candidates 9106

Source text matches [T01265](../../zones/freportw/t-freportw.md#t01265). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02209

**Hemia Skemner** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Hemia_Skemner.lua)

NPC candidates 9071

**Inputs** · hail / fellow scientist / lydl mastat / teach lydl a lesson

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Hemia_Skemner.lua#L11) \[fellow scientist\] · Academy, Arcane, Science, knowledge, scientist, whatever, visitor, welcome · directions, greeting, question |
| event\_say · 12 | e.message:findi("fellow scientist") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Hemia_Skemner.lua#L13) \[Lydl Mastat\] · Lydl, Mastat, conducting, knowledge, research, science, arcane |
| event\_say · 14 | e.message:findi("lydl mastat") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Hemia_Skemner.lua#L15) \[teach Lydl a lesson\] · Lydl, Mastat, Freeport, Someone, apprentice, breathing, outskirts, boasting, formula |
| event\_say · 16>17 | e.message:findi("teach lydl a lesson") → faction\_allows\_quest(e) | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Hemia_Skemner.lua#L18) Freeport, Nothing, Slay, experimental, spellbook, powerful, appears, locked · request, hunt |
| event\_say · 16>19 | e.message:findi("teach lydl a lesson") → otherwise | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Hemia_Skemner.lua#L20) Academy, Arcane, Science, matters, trust · standing |
| event\_trade · 28 | Locked Book #13863 |  |
| event\_trade · 28>29 | Locked Book #13863 → faction\_allows\_quest(e) | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Hemia_Skemner.lua#L30) justice, magic, world, done · variable • Faction Arcane Scientists #220 10 • Faction Knights of Truth #281 2 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • AddEXP 500 • GiveCash 9, 9, 5, 0 |
| event\_trade · 28>38 | Locked Book #13863 → otherwise | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Hemia_Skemner.lua#L39) Academy, Arcane, Science, matters, trust · standing • SummonItem Locked Book #13863 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02210

**Hollish Tnoops** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Hollish_Tnoops.lua)

NPC candidates 9144

See the source for control flow or shared behavior.

## I02211

**Hyrill Pon** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Hyrill_Pon.lua)

NPC candidates 9060

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Hyrill_Pon.lua#L4) Leave, Can't, sorrows, drown, peace · standing, question |
| event\_trade · 11>12 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Necromancer" or player:Class() == "Wizard" → Torn Parchment #18010 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Hyrill_Pon.lua#L13) Peh, Wun, Toque, Yiz, Hmm, Lynuga, Yeah, Foreign, Quarter, Neria, Highpass, Hold, Grobb, intelligence • Faction Commons Residents #346 3 • Faction The Freeport Militia #330 3 • Faction Knights of Truth #281 3 • Faction Priests of Marr #362 3 • Faction NoFaction #0 0 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02212

**Janam Rekish** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Janam_Rekish.lua)

NPC candidates 9116

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Janam_Rekish.lua#L4) Rebby, Though, Them's, donations, merchants, nothin', regular, suppose · greeting, trade |
| event\_trade · 11 | Note to Janam #18015 | [L12 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Janam_Rekish.lua#L12) Harkin, scribbles, heads, both, gets, lose · standing • SummonItem Note to Harkin #18016 • AddEXP 375 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02213

**Joffin Sinclay** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Joffin_Sinclay.lua)

Empty file. No dialogue inferred.

## I02214

**Joshua** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Joshua.lua)

NPC candidates 9121

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Bucket of Water #29008 | [L8 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Joshua.lua#L8) Joshua's, collapsed, emaciated, enfolds, glimmer, outside · gratitude • SummonItem Bucket of Pure Water #29009 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02215

**Jyle Windshot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Jyle_Windshot.lua)

NPC candidates 9008

**Inputs** · hail / treant wood

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Jyle_Windshot.lua#L6) looking · greeting, question |
| event\_say · 7>8 | e.message:findi("treant wood") → fac \< 6 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Jyle_Windshot.lua#L9) Faydarks, Freeport, Small, Lantern, Treant, Wood, dangerous, courier, require, closer, filled |
| event\_say · 7>10 | e.message:findi("treant wood") → otherwise | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Jyle_Windshot.lua#L11) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · 19 | Small Lantern #13003 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Jyle_Windshot.lua#L20) Mostly, Highkeep, lantern, friend, thanks, night, card · gratitude • SummonItem pool Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Shards #13824 \| Wooden Heart #12334 • Faction Faydarks Champions #246 1 • Faction King Tearis Thex #279 1 • Faction Clerics of Tunare #226 1 • Faction Soldiers of Tunare #310 1 • Faction Crushbone Orcs #234 -1 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02216

**Klom Jysun** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua)

NPC candidates 9085

**Inputs** · hail / monk / interested / various components / cap / bracer / sleeve / sandal / trouser / glove / robe / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L6) \[monk\] · Pleasure, Klom, Jysun, Grandmaster, Ashen, Order, Freeport, Nowadays, Fist, sometime, training, members, watched, change · question · variable |
| event\_say · 7>8 | player:Class() == "Monk" → e.message:findi("monk") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L9) \[interested\] · navigational, interested, gathering, crafting, disciple |
| event\_say · 7>10 | player:Class() == "Monk" → e.message:findi("interested") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L11) \[various components / want\] · Ashen, Order, First, Fistfighters, Sewing, Kit, Inside, Loom, appropriate, components, component, materials, crafting • SummonItem Fistfighters Sewing Kit #17261 |
| event\_say · 7>13 | player:Class() == "Monk" → e.message:findi("various components") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L14) \[Cap / Bracers / Sleeves / Sandals / Trousers / Gloves / Robes / want to craft\] · Freeport, Stonehand, Cap, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes, challenge, component, crafting, monsters, patterns · request |
| event\_say · 7>15 | player:Class() == "Monk" → e.message:findi("cap") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L16) 2, Matted, Lion, Pelts, 1, Malachite, Snake, Scales, Cloth, Cap, Loom, Stonehand, certainly, important • SummonItem Enchanted Cap Pattern #22583 |
| event\_say · 7>18 | player:Class() == "Monk" → e.message:findi("bracer") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L19) 1, Matted, Lion, Pelt, 2, Rat, Ears, Coyote, Cloth, Wristband, Loom, Bracer, Stonehand, seriously • SummonItem Enchanted Bracer Pattern #22584 |
| event\_say · 7>21 | player:Class() == "Monk" → e.message:findi("sleeve") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L22) 2, Matted, Lion, Pelts, Tails, Cloth, Sleeves, Loom, Stonehand, representation, especially, assembly, material, bruises • SummonItem Enchanted Sleeves Pattern #22586 |
| event\_say · 7>24 | player:Class() == "Monk" → e.message:findi("sandal") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L25) Lightweight, Sandals, Stoenhand, 3, Matted, Lion, Pelts, 1, Giant, Spider, Egg, Sack, 2, Severed · request • SummonItem Enchanted Sandals Pattern #22585 |
| event\_say · 7>27 | player:Class() == "Monk" → e.message:findi("trouser") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L28) Trousers, Initiate, Ashen, Fist, 4, Matted, Lion, Pelts, 1, Cutthroat, Insignia, Ring, Spider, Venom • SummonItem Enchanted Trousers Pattern #22587 |
| event\_say · 7>30 | player:Class() == "Monk" → e.message:findi("glove") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L31) 3, Matted, Lion, Pelts, 1, Giant, Scarab, Eye, Rat, Whisker, Ale, Armadillo, Carapace, Loom • SummonItem Enchanted Gloves Pattern #22588 |
| event\_say · 7>33 | player:Class() == "Monk" → e.message:findi("robe") | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L34) \[favor\] · 5, Matted, Lion, Pelts, 1, High, Quality, Cat, Pelt, Mane, Leaf, Scarab, Carapace, Giant • SummonItem Enchanted Robe Pattern #22589 |
| event\_say · 7>36 | player:Class() == "Monk" → e.message:findi("favor") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L37) Grandmaster, Hall, Truth, Firansad, Orc, Toes, presented, becoming, headband, insisted, intended · request, directions, gratitude |
| event\_trade · 45>46 | player:Class() == "Monk" → Kloms Blessed Headband #9934 + Orc Toes #9920 + Orc Toes #9920 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Klom_Jysun.lua#L47) knuckles, work · variable • SummonItem Kloms Brass Knuckles #9939 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02217

**Krazen Loosh** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Krazen_Loosh.lua)

NPC candidates 382245, 9143

**Inputs** · hail

Source text matches [T01276](../../zones/freportw/t-freportw.md#t01276). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02218

**Lady Shae** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lady_Shae.lua)

NPC candidates 9058

**Inputs** · hail / no house / steel warriors sent me / shintl / house of pancakes / house of style / dyllin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lady_Shae.lua#L4) \[house\] · Lady, Shae, House, Dumas, someone, always, meet · greeting, question |
| event\_say · 5 | e.message:findi("no house") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lady_Shae.lua#L6) evening, snobs, care, hang, kind · trade, question |
| event\_say · 7 | e.message:findi("steel warriors sent me") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lady_Shae.lua#L8) \[Shintl\] · Militia, Shintl, Lowbrew, checking, appears, ignored, leaving, coming · gratitude, trade |
| event\_say · 9 | e.message:findi("shintl") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lady_Shae.lua#L10) Teir, Dal, Mail, Let's, delivered, innkeeper, nightmare, teir'dal, mention |
| event\_say · 11 | e.message:findi("house of pancakes") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lady_Shae.lua#L12) pancakes, house |
| event\_say · 13 | e.message:findi("house of style") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lady_Shae.lua#L14) guessed |
| event\_say · 15 | e.message:findi("dyllin") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lady_Shae.lua#L16) Dyllin, Qeynos, Antonius, Highpass, Hold, yesterday, holding, guard, heard, sweet |
| event\_trade · 25 | White Wine #13031 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lady_Shae.lua#L26) \[need the mail for room two\] · Pandos, Pardon, Anyway, 2, Dark, Elf, Innkeeper, receiving, forever, getting, telling, usually · gratitude • Faction Faydarks Champions #246 2 • AddEXP 150 |
| event\_trade · 30 | Red Wine #13030 + Red Wine #13030 + Red Wine #13030 + Red Wine #13030 |  |
| event\_trade · 33 | Red Wine #13030 + Red Wine #13030 + Red Wine #13030 |  |
| event\_trade · 35 | Red Wine #13030 + Red Wine #13030 |  |
| event\_trade · 37 | Red Wine #13030 |  |
| event\_trade · 41 | wine \> 0 | [L43 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lady_Shae.lua#L43) spilling, secrets · gratitude |
| event\_trade · 48 | morewine == 1 | [L49 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lady_Shae.lua#L49) \[Dyllin\] · Antonius, Bayle, Mister, Dyllin, Oooooh, relationship, committed, riddance, another, someone · directions, standing • Faction Fel Guard #156 2 • AddEXP 165 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 59 | e.wp == 12 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lady_Shae.lua#L60) Pandos, keep, room, soon • signal Pandos\_Flintside · 9057, 3, 3000 |

## I02219

**Larn Brugal** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Larn_Brugal.lua)

NPC candidates 9113

**Inputs** · hail / war / clan deathfist / shipment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Larn_Brugal.lua#L9) \[war\] · Steel, Warrior, Bunker, continue, recruits, become, yearn, hope · variable |
| event\_say · 10 | e.message:findi("war") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Larn_Brugal.lua#L11) \[Clan Deathfist / get our shipment\] · Steel, Warriors, Clan, Deathfist, Commonlands, Groflah's, Forge, Maybe, expecting, shipment, against, require, weapons |
| event\_say · 12 | e.message:findi("clan deathfist") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Larn_Brugal.lua#L13) Clan, Deathfist, Cain, fight, sign |
| event\_say · 14>15 | e.message:findi("shipment") → fac \< 5 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Larn_Brugal.lua#L16) Groflah, Groflah's, Forge, shipment, thankful, service, voucher, weapons · request • SummonItem Sealed Letter #18820 |
| event\_say · 14>18 | e.message:findi("shipment") → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Larn_Brugal.lua#L19) Steel, Warriors, shipment, trust · standing |
| event\_trade · 28 | Raw Short Sword 1 #12241 + Raw Short Sword 2 #12242 + Raw Short Sword 3 #12243 + Raw Short Sword 4 #12244 |  |
| event\_trade · 28>29 | Raw Short Sword 1 #12241 + Raw Short Sword 2 #12242 + Raw Short Sword 3 #12243 + Raw Short Sword 4 #12244 → fac \< 5 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Larn_Brugal.lua#L30) Groflah, formidable, sharpen, stocked, bunker, friend · request · variable • SummonItem Reward Raw Short Sword #13919 • GiveCash 0, 0, 4, 0 • Faction Steel Warriors #311 10 • Faction Guards of Qeynos #262 10 • Faction Corrupt Qeynos Guards #230 -10 • Faction The Freeport Militia #330 -10 • Faction Knights of Truth #281 10 • AddEXP 500 |
| event\_trade · 28>40 | Raw Short Sword 1 #12241 + Raw Short Sword 2 #12242 + Raw Short Sword 3 #12243 + Raw Short Sword 4 #12244 → otherwise | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Larn_Brugal.lua#L41) Steel, Warriors, shipment, trust · standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02220

**Linadian** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Linadian.lua)

NPC candidates 9011

**Inputs** · hail / banded orc vests

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Linadian.lua#L9) \[Banded Orc Vests\] · Tunare, Banded, Orc, Vests, practicing, merchants, tailoring, compete, finally · request, greeting |
| event\_say · 10>11 | e.message:findi("banded orc vests") → fac \< 6 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Linadian.lua#L12) Glad, Banded, Orc, Vest, Deathfist, Shoulderpads, Clan, Slashed, Belt, Crushbone, interested, protection, materials, repelling · trade |
| event\_say · 10>13 | e.message:findi("banded orc vests") → otherwise | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Linadian.lua#L14) Faydark's, Champions, Leave, considered, overcomes, restraint, rage, vile · standing |
| event\_trade · 22 | Deathfist Shoulderpads #13917 + Deathfist Shoulderpads #13917 + Deathfist Slashed Belt #13916 + gold 10 or Crushbone Shoulderpads #13319 + Crushbone Shoulderpads #13319 + Crushbone Belt #13318 + gold 10 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Linadian.lua#L24) Grand, Hold, Orc, merchants, business, stench, vests, nose · trade • SummonItem Banded Orc Vest #12187 • Faction Kelethin Merchants #276 5 • Faction Faydarks Champions #246 1 • Faction Emerald Warriors #326 1 • Faction Anti-mage #5001 1 • AddEXP 150 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02221

**Lorme Tredore** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lorme_Tredore.lua)

NPC candidates 9078

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| arcane\_newbie\_note · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lorme_Tredore.lua#L6) Academy, Arcane, Sciences, Lorme, Tredore, Master, Magician, represent, welcome, guild, let's, pride · greeting · variable |
| arcane\_newbie\_note · - | — | SummonItem Used Violet Robe\* #13559 |
| arcane\_newbie\_note · - | — | Faction Arcane Scientists #220 100 |
| arcane\_newbie\_note · - | — | Faction Knights of Truth #281 25 |
| arcane\_newbie\_note · - | — | Faction Opal Darkbriar #296 -15 |
| arcane\_newbie\_note · - | — | Faction The Freeport Militia #330 -15 |
| arcane\_newbie\_note · - | — | AddEXP 100 |
| fleshy\_orb\_reward · - | — | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lorme_Tredore.lua#L17) Guard, Jenkins, appreciation, yesterday, bringing, training, require · request, gratitude |
| fleshy\_orb\_reward · - | — | SummonItem Fine Steel Scimitar #5353 |
| fleshy\_orb\_reward · - | — | Faction Priests of Life #341 5 |
| fleshy\_orb\_reward · - | — | Faction Knights of Thunder #280 1 |
| fleshy\_orb\_reward · - | — | Faction Guards of Qeynos #262 2 |
| fleshy\_orb\_reward · - | — | Faction Antonius Bayle #219 1 |
| fleshy\_orb\_reward · - | — | GiveCash 0, 12, 5, 0 |
| fleshy\_orb\_reward · - | — | AddEXP 100 |
| event\_trade · 31 | Tattered Note #18740 | arcane\_newbie\_note arcane\_newbie\_note e |
| event\_trade · 33 | Fleshy Orb #13951 |  |
| event\_trade · 33>34 | Fleshy Orb #13951 → player:GetFaction(NPC) \< 5 | fleshy\_orb\_reward fleshy\_orb\_reward e |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02222

**Lythe Songbird** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lythe_Songbird.lua)

NPC candidates 382253

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lythe_Songbird.lua#L6) Don't, beautiful, music, tales · greeting, question · variable |
| event\_trade · 13 | Notice to Cease and Desist #9590 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Lythe_Songbird.lua#L14) What's, Stanos, Freeport, Haven't, Guards, swashbuckler, performing, fledgling, spreading, protect · question • set\_timer 'gate', 16 \* 1000 • set\_timer 'guard', 10 \* 1000 • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 27 | e.timer == 'guard' | spawn2 eq.ChooseRandom(382255,382256), 0, 0, NPC.X-5, NPC.Y-5, NPC.Z, NPC.Heading |
| event\_timer · 27>33 | e.timer == 'guard' → npc.valid and (npc.NPCTypeID == 382255 or npc.NPCTypeID == 382256) | AddToHateList NPC.HateTop, 1 |

## I02223

**Nusk Treton** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Nusk_Treton.lua)

NPC candidates 9063

**Inputs** · hail / arcane scientist / locked journal / seek out Lenka / arcane scientist \| locked journal \| seek out Lenka

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Nusk_Treton.lua#L6) \[arcane scientist\] · Freeport, Norrath, scientist, wondrous, arcane, place, trade · question |
| event\_say · 7>8 | fac \< 5 → e.message:findi("arcane scientist") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Nusk_Treton.lua#L9) \[locked journal\] · Grand, Freeport, Alas, awaiting, compiled, remember, research, academy · request |
| event\_say · 7>10 | fac \< 5 → e.message:findi("locked journal") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Nusk_Treton.lua#L11) \[seek out Lenka\] · Anon, Lenka, Stoutheart, colleague, counting, ak'anon, already, private · request, directions |
| event\_say · 7>12 | fac \< 5 → e.message:findi("seek out Lenka") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Nusk_Treton.lua#L13) Lenka, Stoutheart, Freeport, appreciative, strongbox, forward, inquire, journal · request, directions |
| event\_say · 15>16 | fac == 5 → e.message:findi("arcane scientist") or e.message:findi("locked journal") or e.message:findi("seek out Lenka") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Nusk_Treton.lua#L17) Academy, Arcane, Science, Perform, Tara, Neklene, mouth, prove, tasks, worth, word |
| event\_say · 19>20 | fac \> 5 → e.message:findi("arcane scientist") or e.message:findi("locked journal") or e.message:findi("seek out Lenka") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Nusk_Treton.lua#L21) Academy, Arcane, Science, faithful, member, leave, sight, ally · standing |
| event\_trade · 30>31 | fac \< 5 → Strongbox #13860 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Nusk_Treton.lua#L32) Grand, Most, fantastic, complete, research, little, money · gratitude • Faction Arcane Scientists #220 3 • Faction Arcane Scientists #220 1 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -5 • Faction The Freeport Militia #330 -5 • AddEXP 100 • GiveCash 2, 10, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02224

**Opal Darkbriar** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Opal_Darkbriar.lua)

NPC candidates 9073

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Tattered Note #18739 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Opal_Darkbriar.lua#L6) Academy, Arcane, Sciences, Here's, welcome, guild, let's, robes, wear · greeting • SummonItem Patched Violet Robe\* #13558 • Faction Arcane Scientists #220 100 • Faction Knights of Truth #281 25 • Faction Opal Darkbriar #296 -15 • Faction The Freeport Militia #330 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02225

**Palon Deskeb** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Palon_Deskeb.lua)

NPC candidates 9072

**Inputs** · hail / marr minnow / get the minnow

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | e.message:findi("hail") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Palon_Deskeb.lua#L11) \[Marr Minnows\] · Pleased, Academy, Marr, Minnows, underneath, flourish, clear, shame, sorts · question · variable |
| event\_say · 12 | e.message:findi("marr minnow") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Palon_Deskeb.lua#L13) \[get the minnow\] · Marr, Minnow, Temple, someone, swims, dead, live, near |
| event\_say · 14>15 | e.message:findi("get the minnow") → academy\_trusts\_player(e) | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Palon_Deskeb.lua#L16) Offer, Maybe, minnows, swim · request • SummonItem Jar of Liquid #13861 |
| event\_say · 14>18 | e.message:findi("get the minnow") → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Palon_Deskeb.lua#L19) Academy, Arcane, Science, Perform, Tara, Neklene, proven, return, tasks, trust, worth · request, standing |
| event\_trade · 27 | Fish in a Jar #13862 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Palon_Deskeb.lua#L28) Marr, Minnow, Academy, Arcane, Science, beautiful, aquarium, friend, reward, grand · gratitude • SummonItem pool Torch #13002 \| Ration #13007 • Faction Arcane Scientists #220 5 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • AddEXP 100 • GiveCash 6, 10, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02226

**Pandos Flintside** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Pandos_Flintside.lua)

NPC candidates 9057

**Inputs** · hail / brownloe bakery

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | Bakery == 0 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Pandos_Flintside.lua#L7) strangers, converse, course, muffin, unless · greeting, question |
| event\_say · 5>8 | Bakery == 0 → e.message:findi("brownloe bakery") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Pandos_Flintside.lua#L9) Lady, Shae, friend, minute, thanks, close, fine · gratitude • start 85 • set\_timer "Pandos", 5000 |
| event\_trade · 21 | Muffin #13014 + Muffin #13014 + Muffin #13014 + Muffin #13014 |  |
| event\_trade · 23 | Muffin #13014 + Muffin #13014 + Muffin #13014 |  |
| event\_trade · 25 | Muffin #13014 + Muffin #13014 |  |
| event\_trade · 27 | Muffin #13014 |  |
| event\_trade · 31 | muffin \> 0 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Pandos_Flintside.lua#L33) Mmmm, Don't, Lady, Shae, delicious, bakery, myself, smells, sense · question • Faction Clerics of Tunare #226 1 • Faction Faydarks Champions #246 1 • Faction King Tearis Thex #279 1 • Faction Soldiers of Tunare #310 1 • Faction Crushbone Orcs #234 -1 • AddEXP 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · 51 | xloc == -693 and yloc == -279 and Bakery == 1 | [L54 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Pandos_Flintside.lua#L54) muffins, famous • signal Pincia\_Brownloe · 9088, 1, 10000 |
| event\_timer · 56 | xloc == -497 and yloc == -204 and Bakery == 2 | stop\_timer "Pandos" |
| event\_signal · 64 | e.signal == 1 | [L65 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Pandos_Flintside.lua#L65) delicious, tomorrow, duty, i'll · gratitude • signal Pincia\_Brownloe · 9088, 2, 10000 |
| event\_signal · 69 | e.signal == 3 | [L70 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Pandos_Flintside.lua#L70) Lady, Shae • signal Lady\_Shae · 9058, 3 |

## I02251

**peasant woman** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/peasant_woman.lua)

NPC candidates 9122

**Inputs** · hail / i will take it \| take this water to him / water

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/peasant_woman.lua#L5) \[water\] · buckets, grunts, strain, fills, frail |
| event\_say · 6>7 | player:Class() == "Paladin" → e.message:findi("i will take it") or e.message:findi("take this water to him") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/peasant_woman.lua#L8) Surely, shallowly, grateful, breathe, brother, forever · request • SummonItem Bucket of Water #29008 |
| event\_say · 6>10 | player:Class() == "Paladin" → e.message:findi("water") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/peasant_woman.lua#L11) \[take this water to him\] · Aye, brother, burnin', needin', little, m'lord · request |

## I02227

**Pincia Brownloe** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Pincia_Brownloe.lua)

NPC candidates 9088

**Inputs** · hail

Source text matches [T01286](../../zones/freportw/t-freportw.md#t01286). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02228

**Ping Fuzzlecutter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ping_Fuzzlecutter.lua)

NPC candidates 9133

**Inputs** · coffin / components / special fire emerald / repair the toupee / mane attraction \| make the mane attraction / make the mane attraction / certain mermaid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("coffin") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ping_Fuzzlecutter.lua#L4) \[components\] · You're, Ping, Fizzlecutter, Freeport, Valeron, components, craftsman, discussed, traipsing, details · question |
| event\_say · 5 | e.message:findi("components") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ping_Fuzzlecutter.lua#L6) \[special fire emerald\] · enchanted, platinum, sapphire, combine, diamond · request, trade • SummonItem Empty Gem Bag #17512 |
| event\_say · 9 | e.message:findi("special fire emerald") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ping_Fuzzlecutter.lua#L10) Last, emeralds, jewelers, traveled, emerald, jeweler |
| event\_say · 11 | e.message:findi("repair the toupee") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ping_Fuzzlecutter.lua#L12) \[Mane Attraction / make the Mane Attraction\] · Mane, Attraction, Seeing, 100, 5, warranty, created, seasons, suppose, always |
| event\_say · 13 | e.message:findi("mane attraction") and not e.message:findi("make the mane attraction") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ping_Fuzzlecutter.lua#L14) Mane, Attraction, Gnome, Charismatic, Unfortunately, attention, catching, warranty, another, created |
| event\_say · 15 | e.message:findi("make the mane attraction") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ping_Fuzzlecutter.lua#L16) \[certain mermaid\] · Hulking, Gorilla, original, tattered, certain, mermaid, require · request |
| event\_say · 17 | e.message:findi("certain mermaid") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ping_Fuzzlecutter.lua#L18) Mane, Attraction, Faydwer, encountered, particular, beautiful, mermaid, tresses |
| event\_trade · 25 | Full Gem Bag #6710 | [L26 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ping_Fuzzlecutter.lua#L26) Bout, promised, broadly, coffin, rifles, smiles • SummonItem Gem Encrusted Casket #17080 |
| event\_trade · 30 | Clump of Gorilla Hair #12335 + Clump of Gorilla Hair #12335 + Lock of Hair #12338 + Tattered Toupee #12337 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ping_Fuzzlecutter.lua#L31) Mane, Attraction, Guaranteed, Err, 1000, charismatic, warranty, forever, genuine, helper • SummonItem Mane Attraction #12254 • Faction Coalition of Tradefolk #229 3 • Faction Knights of Truth #281 3 • Faction Merchants of Qeynos #291 3 • Faction Coalition of TradeFolk III #5015 3 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02229

**Plagus Ladeson** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua)

NPC candidates 9112

**Inputs** · hail / Milea \| milea is in east karana / Toala / milea is in east karana / new warrior / seek deeds / crave battle / veteran / new warrior \| seek deeds \| crave battle \| veteran

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L6) \[new warrior / veteran\] · Bunker, veteran, warrior, welcome · greeting, question · variable |
| event\_say · 7 | e.message:findi("Milea") and not e.message:findi("milea is in east karana") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L8) \[Toala\] · Milea, Clothspinner, Steel, Warrior, Qeynos, Freeport, Toala, adventure, attracted, probably, transfer, another · directions |
| event\_say · 9 | e.message:findi("Toala") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L10) Toala, Cain, Darkmoore, Qeynos, Norrath, strong-hearted, beautiful, romantic, chooses, mystery · question |
| event\_say · 11 | e.message:findi("milea is in east karana") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L12) Milea, Clothspinner, Cain, immediately, command, master, travel, allow · request, directions • SummonItem Sealed Note #18934 |
| event\_say · 14>15 | fac \< 5 → e.message:findi("new warrior") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L16) \[seek deeds / crave battle\] · Bunker, Steel, Warriors, strengths, battles, further, battle, growth · directions, question |
| event\_say · 14>17 | fac \< 5 → e.message:findi("seek deeds") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L18) \[Steel Warriors sent you\] · Steel, Warriors, Recently, Hog, Caller's, Inn, Freeport, Lady, Shae, Militia, frequent, involved, probably, matters · request, directions, question |
| event\_say · 14>19 | fac \< 5 → e.message:findi("crave battle") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L20) Aye, Ask, Cain, Darkmoore, Clan, Deathfist, shoulders, underhand, shoulder, striking, contact |
| event\_say · 14>21 | fac \< 5 → e.message:findi("veteran") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L22) \[Milea\] · Bunker, Hall, Steel, Qeynos, Milea, weaponmasters, apologize, bunker's, instead, joining |
| event\_say · 24>25 | fac == 5 → e.message:findi("new warrior") or e.message:findi("seek deeds") or e.message:findi("crave battle") or e.message:findi("veteran") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L26) Steel, Warriors, dislike, cause, guild, prove, worth |
| event\_say · 28>29 | fac \> 5 → e.message:findi("new warrior") or e.message:findi("seek deeds") or e.message:findi("crave battle") or e.message:findi("veteran") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L30) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · 39>40 | fac \< 5 → Sealed Letter #18814 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L41) Opal, Neriak, Acedemy's, Cain, Show, Toala, information, providing, regarding, furious, secrets · question • SummonItem Sealed Letter #18814 |
| event\_trade · 44>45 | fac == 5 → Sealed Letter #18814 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L46) Steel, Warriors, dislike, cause, guild, prove, worth |
| event\_trade · 48>49 | fac \> 5 → Sealed Letter #18814 | [L50 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Plagus_Ladeson.lua#L50) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02230

**Puab Closk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Puab_Closk.lua)

NPC candidates 9086

**Inputs** · hail / treant fist / who is clawfist / where is clawfist / skilled monk of the Ashen House \| monk of great skill

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 9 | player:HasItem(18746) | [L10 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Puab_Closk.lua#L10) Puab, Closk, Ashen, Order, incredible, inventory, traveller, bearings, training · greeting |
| event\_say · 17 | e.message:findi("hail") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Puab_Closk.lua#L18) \[treant fist\] · Puab, Closk, Master, Ashen, Order, Feel, Learn, Cough, cough-, friend, strike, treant, cobra · greeting |
| event\_say · 19>20 | fac \< 4 → e.message:findi("treant fist") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Puab_Closk.lua#L21) \[skilled monk of the Ashen House\] · Ashen, House, skilled, desire, treant, fists, offer · question |
| event\_say · 19>22 | fac \< 4 → e.message:findi("who is clawfist") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Puab_Closk.lua#L23) Clawfist, Kerran, Norrath, Ashen, Order, knowledge, disiples, dangers, learned, braved |
| event\_say · 19>24 | fac \< 4 → e.message:findi("where is clawfist") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Puab_Closk.lua#L25) Clawfist, Kerrans, Odus, banished, unsure, sent |
| event\_say · 19>26 | fac \< 4 → e.message:findi("skilled monk of the Ashen House") or e.message:findi("monk of great skill") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Puab_Closk.lua#L27) \[Clawfist\] · Clawfist, expecting, banished, family, former, origin · directions • SummonItem Puab's Token #12369 |
| event\_trade · 36 | Tattered Note #18746 | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Puab_Closk.lua#L37) Ashen, Order, Brother, Torresk, potential, physical, refining, training, devoted · greeting · variable • SummonItem Torn Cloth Tunic\* #13507 • Faction Ashen Order #361 100 • Faction Knights of Truth #281 15 • Faction Silent Fist Clan #309 5 • AddEXP 100 |
| event\_trade · 44 | Tattered Parchment #28055 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Puab_Closk.lua#L45) performed, brightly, brother, loyalty, service • SummonItem Treant Fists #12344 • Faction Ashen Order #361 10 • Faction Knights of Truth #281 5 • Faction Silent Fist Clan #309 5 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02231

**Raenna Griff** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Raenna_Griff.lua)

NPC candidates 9118

**Inputs** · hail

Source text matches [T01290](../../zones/freportw/t-freportw.md#t01290). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02232

**Ran-un** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ran-un.lua)

NPC candidates 9027

Source text matches [T01291](../../zones/freportw/t-freportw.md#t01291). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02233

**Rebby Willend** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Rebby_Willend.lua)

NPC candidates 9115

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Rebby_Willend.lua#L4) Bet, friend, wallet, fulla, money, quick · question |
| event\_trade · 11 | Message to Rebby #18923 | SummonItem Rebby's Rat Whiskers #13158 • AddEXP 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02234

**Reyia Beslin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua)

NPC candidates 9084

**Inputs** · hail / orange sash / red sash / Marnek Jaull \| Marnek Jauli / task / tell me the legend \| tell you the legend / tell me about Kenox \| tell you about Kenox / what happened to Toran / Marnek's wand / Sapphire of Souls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| say\_low\_faction · - | — | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L10) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L15) \[orange sash / red sash\] · Reyia, Beslin, Ashen, Order, Sashes, handing, members, charge, orange, maybe · greeting, question · variable |
| event\_say · 16>17 | e.message:findi("orange sash") → has\_sash\_faction(e) | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L18) Sash, Order, legionnaire's, lightstone, cutthroat, following, insignia · request, standing · variable |
| event\_say · 16>19 | e.message:findi("orange sash") → otherwise | say\_low\_faction say\_low\_faction e |
| event\_say · 22>23 | e.message:findi("red sash") → has\_sash\_faction(e) | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L24) \[task / Marnek Jaull\] · Sash, Order, Norrath, Freeport, Told, Marnek, Jaull, challenge, travelers, children, frighten, toughest · question · variable |
| event\_say · 22>25 | e.message:findi("red sash") → otherwise | say\_low\_faction say\_low\_faction e |
| event\_say · 28 | e.message:findi("Marnek Jaull") or e.message:findi("Marnek Jauli") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L29) Marnek, Jaull, Burning, Prince, Solusek, Dead, Antonica, Over, Prexus, Oceanlord, Though, Legends, Marnek's, necromancers · request, hunt, standing |
| event\_say · 30 | e.message:findi("task") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L31) \[tell you the legend / Marnek's wand / Sapphire of Souls\] · Marnek, Burning, Dead, Marnek's, Sapphire, Souls, Ashen, Order, assembled, receiving, creation, differed, energies · request, standing |
| event\_say · 32 | e.message:findi("tell me the legend") or e.message:findi("tell you the legend") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L33) \[tell you about Kenox\] · Burning, Dead, Marnek, Prexus, Solusek, Sapphire, Souls, Prince's, Antonica, Years, Kenox, Sensing, Marnek's, Odus · hunt, question |
| event\_say · 34 | e.message:findi("tell me about Kenox") or e.message:findi("tell you about Kenox") | [L35 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L35) \[tell you what happened to Toran\] · Kenox, Marnek, Erud's, Crossing, Sir, Toran, Neshal, Solusek, Imagine, Kenox's, 25, Erudin, immediately, considered · question |
| event\_say · 36 | e.message:findi("what happened to Toran") | [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L37) Below, Toran, Kenox, Marnek, Solusek, Marnek's, Burning, Prince, Sir, Prexus, Years, Dead, incinerating, questioned · hunt |
| event\_say · 38 | e.message:findi("Marnek's wand") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L39) Marnek's, Wand, Befallen, Burning, Dead, Probably, Marnek, Antonica, throughout, believing, currently, destroyed, followers · standing |
| event\_say · 40 | e.message:findi("Sapphire of Souls") | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L41) Sapphire, Souls, Najena, Befallen, Apparently, Sadly, currently, obtained, bargain, believe, holding · conflict |
| event\_trade · 48 | not has\_sash\_faction(e) | say\_low\_faction say\_low\_faction e • return\_items NPC, player, e.trade |
| event\_trade · 54 | Greater Lightstone #10400 + Cutthroat Insignia Ring #1903 + Legionnaire's Bracer #2299 + Yellow Sash of Order #10131 | [L56 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L56) Sash, Order, yourself, honored, present, warrior, mighty · variable • SummonItem Orange Sash of Order #10132 • Faction Ashen Order #361 3 • Faction Knights of Truth #281 3 • Faction Silent Fist Clan #309 3 • AddEXP 300 |
| event\_trade · 62 | Blackened Wand #13237 + Blackened Sapphire #13238 + Orange Sash of Order #10132 | [L64 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Reyia_Beslin.lua#L64) Congratulations, Burning, Dead, Norrath, Master, Closk, Ashen, Order, Quellious, destruction, present, always, anyone, behalf · request · variable • SummonItem Red Sash of Order #10133 • Faction Ashen Order #361 4 • Faction Knights of Truth #281 4 • Faction Silent Fist Clan #309 4 • AddEXP 400 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02235

**Romiak Jusathorn** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Romiak_Jusathorn.lua)

NPC candidates 9069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 5 | Tattered Note #18741 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Romiak_Jusathorn.lua#L6) Romiak, Jusathorn, Master, Enchanter, Academy, environment, protect, guild, harsh, let's · request, greeting • SummonItem Old Violet Robe\* #13560 • Faction Arcane Scientists #220 100 • Faction Knights of Truth #281 25 • Faction Opal Darkbriar #296 -15 • Faction The Freeport Militia #330 -15 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02236

**Shana Liskia** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua)

NPC candidates 9068

**Inputs** · hail / magician \| enchanter \| wizard / diseases of the mind / special sewing kit / ready to begin / sleeve / bracer / cap / glove / sandal / trouser / robe / final assignment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L6) \[Magician  /  Enchanter  /  Wizard\] · Shana, Liskia, Enchantress, Freeport, Beguiling, Magician, Enchanter, Wizard, delighted, knowledge, newcomers, specialty, wonderful · greeting, question · variable • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L6) Magician • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L6) Enchanter • [L6 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L6) Wizard |
| event\_say · 7 | e.message:findi("magician") or e.message:findi("enchanter") or e.message:findi("wizard") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L8) \[special sewing kit\] · Wonderful, willingness, enchanter, gathering, initiates, training · variable • [L8 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L8) special, sewing |
| event\_say · 9 | e.message:findi("diseases of the mind") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L10) Unless, conversations, research, specific, discuss, random |
| event\_say · 11>12 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("special sewing kit") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L13) \[ready to begin\] · Arcane, Scientists, Armor, Freeport, Enchanted, Sewing, Kit, components, collected, different, magically, materials |
| event\_say · 11>14 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("ready to begin") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L15) \[want / I want to craft a cap / Caps / Bracers / Sleeves / Sandals / Trousers / Gloves / Robes\] · Arcane, Scientists, Caps, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes, collecting, components, component, difficult, mentioned · variable • SummonItem Enchanted Sewing Kit #17260 |
| event\_say · 11>17 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("sleeve") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L18) Sleeves, 2, Woven, Spider, Silks, Bone, Chips, 1, Legs, Cloth, Arcane, Scientists, necessary, addition • SummonItem Enchanted Sleeves Pattern #22586 |
| event\_say · 11>20 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("bracer") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L21) 1, Woven, Spider, Silk, Desert, Tarantula, Chitin, Armadillo, Tooth, Cloth, Arcane, Scientists, Bracer, channeling • SummonItem Enchanted Bracer Pattern #22584 |
| event\_say · 11>23 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("cap") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L24) 2, Woven, Spider, Silks, 1, Snake, Fang, Chunk, Meat, Cloth, Cap, Arcane, Scientists, attackers • SummonItem Enchanted Cap Pattern #22583 |
| event\_say · 11>26 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("glove") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L27) Gloves, Isola, While, 3, Woven, Spider, Silks, 1, Giant, Scarab, Brain, High, Quality, Cat • SummonItem Enchanted Gloves Pattern #22588 |
| event\_say · 11>29 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("sandal") | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L30) Sandals, 3, Woven, Spider, Silks, 1, Coyote, Pelt, 2, Black, Bear, Paws, Urticating, Hairs • SummonItem Enchanted Sandals Pattern #22585 |
| event\_say · 11>32 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("trouser") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L33) 4, Woven, Spider, Silks, 1, Embalming, Dust, Rotting, Zombie, Skull, Armadillo, Tail, Arcane, Scientists • SummonItem Enchanted Trousers Pattern #22587 |
| event\_say · 11>35 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("robe") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L36) \[final assignment\] · 5, Woven, Spider, Silks, 1, Snake, Bile, Cutthroat, Golden, Tooth, Shadow, Wolf, Tibia, Orc • SummonItem Enchanted Robe Pattern #22589 |
| event\_say · 11>38 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → e.message:findi("final assignment") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L39) Recently, Fearing, Teridsan, 2, Lion, Teeth, confiscated, permission, anything, appeared, necklace · request, hunt, directions |
| event\_say · 11>40 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → otherwise | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L41) Academy, casters, rewards, earn |
| event\_trade · 49>50 | player:Class() == "Enchanter" or player:Class() == "Magician" or player:Class() == "Wizard" → Greater Cat Tooth #9917 + Greater Cat Tooth #9917 + Shanas Necklace #9933 | [L51 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shana_Liskia.lua#L51) Dagger, Academy, possesion, bringing, yourself, proven, valued · gratitude, standing • SummonItem Dagger of the Academy #9938 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02237

**Shintl Lowbrew** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shintl_Lowbrew.lua)

NPC candidates 9056

**Inputs** · hail / hollish / opal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shintl_Lowbrew.lua#L3) nothing, slaying, beasts, mighty, city · directions, greeting, question |
| event\_say · 4 | e.message:findi("hollish") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shintl_Lowbrew.lua#L5) Hollish, character, confusing, someone, heard, speak |
| event\_say · 6 | e.message:findi("opal") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shintl_Lowbrew.lua#L7) Opal, Freeport, Academy, Arcane, Science, friend, works |
| event\_waypoint\_arrive · 14 | e.wp == 7 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Shintl_Lowbrew.lua#L15) number, mail, room · question • signal Swin\_Blackeye · 9103, 1 |

## I02238

**Sir Lucan D-Lere** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Sir_Lucan_D-Lere.lua)

NPC candidates 9018

**Inputs** · hail / shrine of innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Sir_Lucan_D-Lere.lua#L6) City, Hall, Unless, complaints, interested, business, personal, citizen · greeting |
| event\_say · 7 | e.message:findi("shrine of innoruuk") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Sir_Lucan_D-Lere.lua#L8) Pietro, Commonlands, Qeynos, Hall, Truth, Dismal, Rage, information, messenger, business, carrying, reported · request |
| event\_death\_complete · - | — | spawn2 #Sir\_Lucan\_D\`Lere · 9147, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · 19 | Note #18822 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Sir_Lucan_D-Lere.lua#L20) Antonius, Bayle, Knights, Truth, Freeport, Try, bloodstained, allegiance, alliance, messages, staining · request, hunt, directions, conflict • Faction The Freeport Militia #330 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Knights of Truth #281 -20 • Faction Priests of Marr #362 -20 • AddEXP 5000 • GiveCash 0, 10, 0, 0 |
| event\_trade · 28 | Slashed Militia Tunic #13926 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Sir_Lucan_D-Lere.lua#L29) Alayle, Freeport, Militia, Unfortunately, Knights, Truth, North, importance, assisting, nothing, suggest, spend · directions, gratitude, question • Faction The Freeport Militia #330 10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Knights of Truth #281 -40 • Faction Priests of Marr #362 -40 • AddEXP 7500 • GiveCash 0, 0, 7, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02239

**Swin Blackeye** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Swin_Blackeye.lua)

NPC candidates 9103

**Inputs** · hail / mail for room two

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Swin_Blackeye.lua#L4) Hog, Caller's, Inn, Don't, Freeport, establishment, usually, welcome, finest, friend · greeting, standing, conflict |
| event\_say · 5 | e.message:findi("mail for room two") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Swin_Blackeye.lua#L6) Hmmph, mail, room, show |
| event\_trade · 13 | Hog Key # 2 #12147 | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Swin_Blackeye.lua#L14) See source • SummonItem Sealed Letter #18814 • Faction Coalition of Tradefolk #229 1 • Faction Knights of Truth #281 1 • Faction Merchants of Qeynos #291 1 • Faction Coalition of TradeFolk III #5015 1 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_signal · - | — | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Swin_Blackeye.lua#L27) Hmmph, mail, room, show |

## I02240

**Tara Neklene** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Tara_Neklene.lua)

NPC candidates 9077

**Inputs** · hail / deathfist orcs / assist with the research / test the might of the orc oracles

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8 | e.message:findi("hail") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Tara_Neklene.lua#L9) \[Deathfist orcs\] · Deathfist, territory, pleasure, academy, always, travel · directions |
| event\_say · 10 | e.message:findi("deathfist orcs") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Tara_Neklene.lua#L11) \[assist with the research\] · Deathfist, powerful, research, services, circles, limited · trade, question |
| event\_say · 12 | e.message:findi("assist with the research") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Tara_Neklene.lua#L13) Freeport, Deathfist, apprentices, encounter, surround, yourself, cantrip · request, trade |
| event\_say · 14>15 | e.message:findi("test the might of the orc oracles") → fac \<= 3 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Tara_Neklene.lua#L16) Deathfish, appropriate, elementals, heightened, challenge, knowledge · request |
| event\_say · 14>17 | e.message:findi("test the might of the orc oracles") → otherwise | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Tara_Neklene.lua#L18) Academy, Arcane, Science, Perform, Tara, Neklene, mouth, prove, tasks, worth, word |
| event\_trade · 27 | Illegible Cantrip #13845 | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Tara_Neklene.lua#L28) \[test the might of the orc oracles\] · Bah, Continue, Soon, understanding, apprentice, decipher, frequent, advance • Faction Arcane Scientists #220 1 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • AddEXP 25 • GiveCash 3, 12, 0, 0 • SummonItem pool Ration #13007 \| Iron Ration #13005 \| Torch #13002 \| Cracked Staff #6018 |
| event\_trade · 37 | fac \<= 3 and Illegible Scroll #13225 | [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Tara_Neklene.lua#L38) Wonderful, experiments, continue, survived, teaching, oracle • Faction Arcane Scientists #220 1 • Faction Knights of Truth #281 1 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • AddEXP 100 • SummonItem pool Spell: Elementalkin: Air #15317 \| Spell: Elementalkin: Earth #15058 \| Spell: Elementalkin: Fire #15316 \| Spell: Elementalkin: Water #15315 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02241

**Tarsa Yovar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Tarsa_Yovar.lua)

NPC candidates 9120

**Inputs** · hail

Source text matches [T01300](../../zones/freportw/t-freportw.md#t01300). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02242

**Taxonomist Darwin Grisk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Taxonomist_Darwin_Grisk.lua)

NPC candidates 9055

**Inputs** · hail / help / willing / aid / hail \| grisk \| 1

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Taxonomist_Darwin_Grisk.lua#L6) \[help\] · wasted, gone · question |
| event\_say · 7 | e.message:findi("help") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Taxonomist_Darwin_Grisk.lua#L8) \[willing\] · Recently, Luggalds, appearance, involved, surfaced, dangers, suspect · directions, question |
| event\_say · 9 | e.message:findi("willing") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Taxonomist_Darwin_Grisk.lua#L10) Academy, Warded, Satchel, Luggald, Flesh, existence, definite, examples, retrieve, believe · request • SummonItem Warded Satchel #17590 |
| event\_say · 12 | e.message:findi("aid") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Taxonomist_Darwin_Grisk.lua#L13) Travel, Crypt, Nadox, Luggalds, Combine, Warded, Chest, information, examples, compare, efforts, samples · request, hunt, directions • SummonItem Warded Chest #17591 |
| event\_say · 15 | e.message:findi("hail") and qglobals\["grisk"\] == "1" | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Taxonomist_Darwin_Grisk.lua#L16) informational, anything, returned, battle, chance · directions, gratitude, question • delete\_global "grisk" |
| event\_trade · 24 | ? #63009 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Taxonomist_Darwin_Grisk.lua#L25) \[aid\] · However, Deep, Crypt, Nadox, Luggalds, consensus, uncovered, convince, further, nothing |
| event\_trade · 26 | ? #63010 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Taxonomist_Darwin_Grisk.lua#L27) Alas, Luggalds, Toxxulia, Forest, Talk, attempting, performing, expecting, received, becomes · directions |
| event\_trade · 28 | ? #63015 | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Taxonomist_Darwin_Grisk.lua#L29) continue, personal, averted, benefit, imagine · request, gratitude |
| event\_trade · 28>30 | ? #63015 → (player:Class() == "bard") or (player:Class() == "beastlord") or (player:Class() == "paladin") or (player:Class() == "ranger") or (player:Class() == "rogue") or (player:Class() == "shadowknight") or (player:Class() == "warrior") | SummonItem ? #63050 • AddEXP 5000 |
| event\_trade · 28>34 | ? #63015 → otherwise | SummonItem ? #63051 • AddEXP 5000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02243

**Thena Lonnes** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Thena_Lonnes.lua)

NPC candidates 9087

Source text matches [T01301](../../zones/freportw/t-freportw.md#t01301). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02244

**Toala Nehron** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toala_Nehron.lua)

NPC candidates 9091

**Inputs** · hail / opal / cain darkmoore / have time / lenka stoutheart / have time \| lenka stoutheart

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toala_Nehron.lua#L12) \[have time\] · Toala, Nehron, Steel, Warriors, aspiring, another, warrior, welcome, friend · greeting |
| event\_say · 13 | e.message:findi("opal") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toala_Nehron.lua#L14) \[Cain Darkmoore\] · Opal, Darkbriar, Cain, Darkmoore, Academy, Arcane, Science, knowledge, librarian, happened, hearted, nothing · question |
| event\_say · 15 | e.message:findi("cain darkmoore") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toala_Nehron.lua#L16) Cain, Darkmoore, Steel, Warriors, guildmaster, mightiest, strongest, handsome, manliest |
| event\_say · 17>18 | fac \< 5 → e.message:findi("have time") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toala_Nehron.lua#L19) \[Lenka Stoutheart\] · Lenka, Stoutheart, Toala, Bronto, navigator, mountain, reported, someone, walking · gratitude, trade, question |
| event\_say · 17>20 | fac \< 5 → e.message:findi("lenka stoutheart") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toala_Nehron.lua#L21) Lenka, Stoutheart, Steel, Warriors, Wolves, North, Halas, Blue, Beast, adventurer, barbarian, continent, trained, travels · directions |
| event\_say · 23>24 | fac == 5 → e.message:findi("have time") or e.message:findi("lenka stoutheart") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toala_Nehron.lua#L25) Steel, Warriors, dislike, cause, guild, prove, worth |
| event\_say · 27>28 | fac \> 5 → e.message:findi("have time") or e.message:findi("lenka stoutheart") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toala_Nehron.lua#L29) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · 38>39 | fac \< 5 → Sealed Letter #18814 | [L40 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toala_Nehron.lua#L40) Cain, Neither, Academy, Arcane, Science, Shintl, Hollish, Put, believe, combine, command, courier, faction · request, hunt, question • SummonItem Toala's Box for heads #17971 • AddEXP 500 |
| event\_trade · 38>44 | fac \< 5 → Box with Two Heads #12246 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toala_Nehron.lua#L45) Opal, Shintl, formulate, complete, halfling, killing, started · request, gratitude • Faction Steel Warriors #311 10 • Faction Guards of Qeynos #262 2 • Faction Knights of Truth #281 2 • Faction Corrupt Qeynos Guards #230 -1 • Faction The Freeport Militia #330 -1 • AddEXP 2000 • GiveCash 0, 10, 2, 0 |
| event\_trade · 55>56 | fac == 5 → Sealed Letter #18814 | [L57 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toala_Nehron.lua#L57) Steel, Warriors, dislike, cause, guild, prove, truly |
| event\_trade · 59>60 | fac \> 5 → Sealed Letter #18814 | [L61 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toala_Nehron.lua#L61) Steel, Warriors, Arena, mounted, grand, head, wall |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02245

**Toxdil** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toxdil.lua)

NPC candidates 9123

**Inputs** · hail / gem of righteousness / deadly liquid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toxdil.lua#L4) \[deadly liquid\] · Correct, Toxdil, Whatever, allegiance, militia, reasons, brings, deadly · directions, question |
| event\_say · 5 | e.message:findi("gem of righteousness") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toxdil.lua#L6) Imagine, Worthless, merchant, remember, crystal, looking, bother |
| event\_say · 7>8 | player:Class() == "Rogue" → e.message:findi("deadly liquid") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toxdil.lua#L9) 20, Commonlands, called, deadly, liquid, pieces, rogues · directions, trade |
| event\_trade · 18 | Sparkling Sapphire #12353 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Toxdil.lua#L19) worthless, anywhere, believe, handing, sparkle · conflict • SummonItem Tiny Key #12352 • AddEXP 15000 |
| event\_trade · 23 | Snake Venom Sac #14017 + Snake Venom Sac #14017 + gold 20 | SummonItem Snake Venom #14016 • AddEXP 100 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02246

**Trithalis Leredar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Trithalis_Leredar.lua)

NPC candidates 9114

**Inputs** · hail / robe pattern

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Trithalis_Leredar.lua#L3) Trithalis, Leredar, Using, detailing, tailoring, mystical, patterns, powerful · request, greeting |
| event\_say · 4>5 | e.message:findi("robe pattern") → player.RaceName == "Human" | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Trithalis_Leredar.lua#L6) pattern, tailor, robe, wish |
| event\_say · 4>7 | e.message:findi("robe pattern") → otherwise | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Trithalis_Leredar.lua#L8) Begone, amongst, deserve, pattern, share, truly · gratitude, standing |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02247

**Ulia Yovar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Ulia_Yovar.lua)

NPC candidates 9119

**Inputs** · hail

Source text matches [T01304](../../zones/freportw/t-freportw.md#t01304). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02248

**Velan Torresk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Velan_Torresk.lua)

NPC candidates 9065

**Inputs** · hail / orcs / white training sash / yellow sash of order / sash

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Velan_Torresk.lua#L6) \[sash\] · Velan, Torresk, Ashen, Order, training, advance, awarded, certain, helping · greeting · variable |
| event\_say · 7 | e.message:findi("orcs") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Velan_Torresk.lua#L8) Deathfist, Orcs, Freeport, constantly, citizens, parties, raiding, sending · conflict |
| event\_say · 9>10 | e.message:findi("white training sash") → fac \< 4 | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Velan_Torresk.lua#L11) \[orcs / Deathfist orcs\] · Ashen, Order, Freeport, Militia, Deathfist, completing, relatively, represent, citizens, constant · request, conflict · variable |
| event\_say · 9>12 | e.message:findi("white training sash") → otherwise | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Velan_Torresk.lua#L13) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 15>16 | e.message:findi("yellow sash of order") → fac \< 4 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Velan_Torresk.lua#L17) Freeport, Deathfist, Sash, Order, eliminating, surrounding, practicing, creatures, dangerous · request, directions, gratitude · variable |
| event\_say · 15>18 | e.message:findi("yellow sash of order") → otherwise | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Velan_Torresk.lua#L19) Ashen, Order, appreciate, brothers, watching, members, sisters · gratitude |
| event\_say · 21 | e.message:findi("sash") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Velan_Torresk.lua#L22) \[white training sash / yellow Sash of Order / Reyia / orange and red sashes\] · Sashes, Order, Sash, Reyia, trainers, training, various, charge, orange · request |
| event\_trade · 31>32 | fac \< 4 → Deathfist Pawn Scalp #13794 + Deathfist Pawn Scalp #13794 + Snake Fang #13067 + Bone Chips #13073 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Velan_Torresk.lua#L33) Ashen, Order, Here's, addition, valuable, yourself, proven, worked · variable • SummonItem White Training Sash #10130 • Faction Ashen Order #361 25 • Faction Knights of Truth #281 3 • Faction Silent Fist Clan #309 1 • AddEXP 500 |
| event\_trade · 31>41 | fac \< 4 → White Training Sash #10130 + Giant Snake Rattle #13058 + Deathfist Slashed Belt #13916 + Desert Tarantula Chitin #20901 | [L42 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Velan_Torresk.lua#L42) Ashen, Order, Master, Closk, Quellious, Sash, skillful, watchful, fighter, present, behalf · gratitude · variable • SummonItem Yellow Sash of Order #10131 • Faction Ashen Order #361 50 • Faction Knights of Truth #281 7 • Faction Silent Fist Clan #309 2 • AddEXP 750 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02249

**Yovik Splegle** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/freportw/Yovik_Splegle.lua)

NPC candidates 9117

**Inputs** · hail

Source text matches [T01306](../../zones/freportw/t-freportw.md#t01306). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

