# West Freeport · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a prisoner](#q01432) · [Arinna Trueblade](#q01382) · [Armorer Dellin](#q01383) · [Boomba the Big](#q01384) · [Brena Donyld](#q01385) · [Brina Foxtripper](#q01386) · [Cain Darkmoore](#q01387) · [Captain Hazran](#q01388) · [Dooly Jonkers](#q01389) · [Driana Poxsbourne](#q01390) · [Glyssa Sonshaw](#q01391) · [Guard Alayle](#q01392) · [Guard Lithnon](#q01393) · [Hemia Skemner](#q01394) · [Hollish Tnoops](#q01395) · [Hyrill Pon](#q01396) · [Janam Rekish](#q01397) · [Joshua](#q01398) · [Jyle Windshot](#q01399) · [Klom Jysun](#q01400) · [Krazen Loosh](#q01401) · [Lady Shae](#q01402) · [Larn Brugal](#q01403) · [Linadian](#q01404) · [Lorme Tredore](#q01405) · [Monia Oakstone](#q01406) · [Nusk Treton](#q01407) · [Opal Darkbriar](#q01408) · [Palon Deskeb](#q01409) · [Pandos Flintside](#q01410) · [peasant woman](#q01433) · [Pincia Brownloe](#q01411) · [Ping Fuzzlecutter](#q01412) · [Plagus Ladeson](#q01413) · [Puab Closk](#q01414) · [Raenna Griff](#q01415) · [Ran-un](#q01416) · [Rebby Willend](#q01417) · [Reyia Beslin](#q01418) · [Romiak Jusathorn](#q01419) · [Shana Liskia](#q01420) · [Shintl Lowbrew](#q01421) · [Sir Lucan D-Lere](#q01422) · [Swin Blackeye](#q01423) · [Tara Neklene](#q01424) · [Tarsa Yovar](#q01425) · [Thena Lonnes](#q01426) · [Toala Nehron](#q01427) · [Toxdil](#q01428) · [Ulia Yovar](#q01429) · [Velan Torresk](#q01430) · [Yovik Splegle](#q01431)

## Q01432

**a prisoner** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/a_prisoner.lua)

NPC candidates 9138

**Inputs** · hail / ariska \| zimel / soulfire

Source text matches [T01307](../../zones/freportw/t-freportw.md#t01307). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01382

**Arinna Trueblade** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua)

NPC candidates 9100

**Inputs** · hail / warrior / ready to begin / helm / bracer / armguards / boots / greaves / gauntlets / breastplate / final task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L4) \[warrior\] · Arianna, Trueblade, Warlord, Steel, Warriors, Freeport, Champion, foundation, personally, teaching, training, knowing · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("warrior") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L6) \[ready to begin your testing\] · Freeports, Rest, exercises, rewarded, assured, brought, process · question |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready to begin") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L8) \[Helms / Bracers / Armguards / Boots / Greaves / Gauntlets / Breastplates\] · Steel, Warriors, Mail, Kit, Freeport, Warrior, Helms, Bracers, Armguards, Boots, Greaves, Gauntlets, Breastplates, combinations · request · variable • SummonCursorItem Steel Warriors Mail Kit #17262 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("helm") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L11) Steel, Warrior, Bricks, Crude, Iron, Ore, Rat, Ear, Meat, Pie, Barley, Warriors, Helm, importance • SummonCursorItem An Enchanted Helm Mold #22610 |
| event\_say · 2>13 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L14) Bracers, Brick, Crude, Iron, Ore, Rotting, Zombie, Skull, Snake, Bile, Tiny, Dagger, Steel, Warriors · directions • SummonCursorItem An Enchanted Bracer Mold #22611 |
| event\_say · 2>16 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("armguards") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L17) Wearing, Bricks, Crude, Iron, Ore, Young, Kodiak, Paws, Plains, Cat, Scalp, Freeport, Stout, Steel • SummonCursorItem An Enchanted Armguard Mold #22613 |
| event\_say · 2>19 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("boots") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L20) Boots, Being, Bricks, Crude, Iron, Ore, Shadow, Wolf, Tibia, Spiderling, Eyes, Steel, Warriors, especially • SummonCursorItem An Enchanted Boot Mold #22612 |
| event\_say · 2>22 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("greaves") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L23) While, Bricks, Crude, Iron, Ore, Giant, Fire, Beetle, Brain, Lion, Tail, Bottle, Young, Puma • SummonCursorItem An Enchanted Greaves Mold #22614 |
| event\_say · 2>25 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("gauntlets") | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L26) Keeping, Suffering, Bricks, Crude, Iron, Ore, Armadillo, Tail, Severed, Orc, Foot, Spider, Legs, Steel · conflict • SummonCursorItem An Enchanted Gauntlet Mold #22615 |
| event\_say · 2>28 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("breastplate") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L29) \[final task\] · Steel, Warriors, Breastplate, Bricks, Crude, Iron, Ore, Deathfist, Orc, Skull, Woven, Spider, Silk, Armadillo · request · variable • SummonCursorItem An Enchanted Breastplate Mold #22616 |
| event\_say · 2>31 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("final task") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L32) However, Pristine, Giant, Scarab, Leg, Lion, Paw, Vial, Smoke, assistance, presenting, graduates, retrieve, training |
| event\_say · 34>35 | otherwise → e.message:findi("hail") | [L36 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L36) Arianna, Trueblade, Warlord, Steel, Warriors, Freeport, Champion, foundation, personally, teaching, training, knowing · variable |
| event\_trade · 44 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Pristine Giant Scarab Leg #9919 + Lion Paw #9918 + Vial of Smoke #9923 | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Arinna_Trueblade.lua#L45) Luck, Excellent, determination, knowledge, retrieve, training, battles · variable • Faction Steel Warriors #311 25 • Faction Guards of Qeynos #262 5 • Faction Corrupt Qeynos Guards #230 -3 • Faction The Freeport Militia #330 -3 • Faction Knights of Truth #281 5 • QuestReward Jagged Blade of the Steel Warrior #9940 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01383

**Armorer Dellin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Armorer_Dellin.lua)

NPC candidates 9007

**Inputs** · hail

Source text matches [T01236](../../zones/freportw/t-freportw.md#t01236). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01384

**Boomba the Big** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Boomba_the_Big.lua)

NPC candidates 9126

**Inputs** · hail

Source text matches [T01237](../../zones/freportw/t-freportw.md#t01237). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01385

**Brena Donyld** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Brena_Donyld.lua)

NPC candidates 9094

Source text matches [T01238](../../zones/freportw/t-freportw.md#t01238). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01386

**Brina Foxtripper** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Brina_Foxtripper.lua)

NPC candidates 9096

Source text matches [T01239](../../zones/freportw/t-freportw.md#t01239). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01387

**Cain Darkmoore** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Cain_Darkmoore.lua)

NPC candidates 9092

**Inputs** · hail / clan deathfist / bigger problem / green and blue / bunker battle blade / opal

Source text matches [T01240](../../zones/freportw/t-freportw.md#t01240). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01388

**Captain Hazran** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Captain_Hazran.lua)

NPC candidates 9109

**Inputs** · hail / clan deathfist

Source text matches [T01241](../../zones/freportw/t-freportw.md#t01241). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01389

**Dooly Jonkers** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Dooly_Jonkers.lua)

NPC candidates 9076

**Inputs** · hail / retlon brenclog

Source text matches [T01242](../../zones/freportw/t-freportw.md#t01242). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01390

**Driana Poxsbourne** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Driana_Poxsbourne.lua)

NPC candidates 9013

Source text matches [T01243](../../zones/freportw/t-freportw.md#t01243). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01391

**Glyssa Sonshaw** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Glyssa_Sonshaw.lua)

NPC candidates 9067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | [L9 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Glyssa_Sonshaw.lua#L9) Leraena, Odd, Cold, Iron, Necklace, parchment, require |
| event\_trade · 11 | Sealed Parchment #1772 + Odd Cold Iron Necklace #14585 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Glyssa_Sonshaw.lua#L12) Brell, Serilis, Deliver, information, construct, enlighten, reluctant, follower · request • Faction Arcane Scientists #220 10 • Faction Knights of Truth #281 2 • Faction Opal Darkbriar #296 -1 • Faction The Freeport Militia #330 -1 • QuestReward Odd Cold Iron Necklace #14585 + Sealed Parchment #1779 · exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01392

**Guard Alayle** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Guard_Alayle.lua)

NPC candidates 9141

**Inputs** · hail / truth is good

Source text matches [T01245](../../zones/freportw/t-freportw.md#t01245). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01393

**Guard Lithnon** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Guard_Lithnon.lua)

NPC candidates 9106

Source text matches [T01265](../../zones/freportw/t-freportw.md#t01265). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01394

**Hemia Skemner** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Hemia_Skemner.lua)

NPC candidates 9071

**Inputs** · hail / fellow scientist / lydl mastat / teach lydl a lesson

Source text matches [T01269](../../zones/freportw/t-freportw.md#t01269). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01395

**Hollish Tnoops** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Hollish_Tnoops.lua)

NPC candidates 9144

Source text matches [T01270](../../zones/freportw/t-freportw.md#t01270). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01396

**Hyrill Pon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Hyrill_Pon.lua)

NPC candidates 9060

**Inputs** · hail / drown.\* sorrow / letter.\* yiz / blasted eye

Source text matches [T01271](../../zones/freportw/t-freportw.md#t01271). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01397

**Janam Rekish** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Janam_Rekish.lua)

NPC candidates 9116

**Inputs** · hail

Source text matches [T01272](../../zones/freportw/t-freportw.md#t01272). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01398

**Joshua** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Joshua.lua)

NPC candidates 9121

Source text matches [T01273](../../zones/freportw/t-freportw.md#t01273). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01399

**Jyle Windshot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Jyle_Windshot.lua)

NPC candidates 9008

**Inputs** · hail / treant wood

Source text matches [T01274](../../zones/freportw/t-freportw.md#t01274). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01400

**Klom Jysun** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua)

NPC candidates 9085

**Inputs** · hail / monk / interested / various components / cap / bracer / sleeve / sandal / trouser / glove / robe / favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L4) \[monk\] · Pleasure, Klom, Jysun, Grandmaster, Ashen, Order, Freeport, Nowadays, Fist, sometime, training, members, watched, change · question · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("monk") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L6) \[interested\] · navigational, interested, gathering, crafting, disciple |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("interested") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L8) \[various components / want\] · Ashen, Order, First, Fistfighters, Sewing, Kit, Inside, Loom, appropriate, components, component, materials, crafting • SummonCursorItem Fistfighters Sewing Kit #17261 |
| event\_say · 2>10 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("various components") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L11) \[Cap / Bracers / Sleeves / Sandals / Trousers / Gloves / Robes / want to craft\] · Freeport, Stonehand, Cap, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes, challenge, component, crafting, monsters, patterns · request |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L13) 2, Matted, Lion, Pelts, 1, Malachite, Snake, Scales, Cloth, Cap, Loom, Stonehand, certainly, important • SummonCursorItem An Enchanted Cap Pattern #22583 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L16) 1, Matted, Lion, Pelt, 2, Rat, Ears, Coyote, Cloth, Wristband, Loom, Bracer, Stonehand, seriously • SummonCursorItem An Enchanted Bracer Pattern #22584 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L19) 2, Matted, Lion, Pelts, Tails, Cloth, Sleeves, Loom, Stonehand, representation, especially, assembly, material, bruises • SummonCursorItem An Enchanted Sleeves Pattern #22586 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sandal") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L22) Lightweight, Sandals, Stoenhand, 3, Matted, Lion, Pelts, 1, Giant, Spider, Egg, Sack, 2, Severed · request • SummonCursorItem An Enchanted Sandals Pattern #22585 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("trouser") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L25) Trousers, Initiate, Ashen, Fist, 4, Matted, Lion, Pelts, 1, Cutthroat, Insignia, Ring, Spider, Venom • SummonCursorItem An Enchanted Trousers Pattern #22587 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L28) 3, Matted, Lion, Pelts, 1, Giant, Scarab, Eye, Rat, Whisker, Ale, Armadillo, Carapace, Loom • SummonCursorItem An Enchanted Gloves Pattern #22588 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("robe") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L31) \[favor\] · 5, Matted, Lion, Pelts, 1, High, Quality, Cat, Pelt, Mane, Leaf, Scarab, Carapace, Giant • SummonCursorItem An Enchanted Robe Pattern #22589 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("favor") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L34) Grandmaster, Hall, Truth, Firansad, Orc, Toes, presented, becoming, headband, insisted, intended · request, directions, gratitude |
| event\_say · 36>37 | otherwise → e.message:findi("hail") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L38) Pleasure, Klom, Jysun, Grandmaster, Ashen, Order, Freeport, Nowadays, Fist, sometime, training, members, watched, change · variable |
| event\_trade · 46 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Kloms Blessed Headband #9934 + Orc Toes #9920 + Orc Toes #9920 | [L47 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Klom_Jysun.lua#L47) Ashen, Fist, unquestioned, willingness, dedication, gratitude, assigned · request • Faction Ashen Order #361 25 • Faction Knights of Truth #281 3 • Faction Silent Fist Clan #309 1 • QuestReward Kloms Brass Knuckles #9939 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01401

**Krazen Loosh** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Krazen_Loosh.lua)

NPC candidates 9143

**Inputs** · hail

Source text matches [T01276](../../zones/freportw/t-freportw.md#t01276). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01402

**Lady Shae** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua)

NPC candidates 9058

**Inputs** · hail / no house / wine / steel warriors sent me / shintl / house of pancakes / house of style / house of pain / dyllin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L3) \[house\] · Lady, Shae, House, Dumas, someone, always, meet · greeting, question |
| event\_say · 4 | e.message:findi("no house") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L5) evening, snobs, care, hang, kind · trade, question |
| event\_say · 6 | e.message:findi("wine") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L7) Pandos, bodyguard, telling, drink, keeps, white |
| event\_say · 8 | e.message:findi("steel warriors sent me") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L9) \[Shintl\] · Militia, Shintl, Lowbrew, checking, appears, ignored, leaving, coming · gratitude, trade |
| event\_say · 10 | e.message:findi("shintl") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L11) Teir, Dal, Mail, Let's, delivered, innkeeper, nightmare, teir'dal, mention |
| event\_say · 12 | e.message:findi("house of pancakes") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L13) pancakes, house |
| event\_say · 14 | e.message:findi("house of style") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L15) guessed |
| event\_say · 16 | e.message:findi("house of pain") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L17) interest, warriors, jesters, droll |
| event\_say · 18 | e.message:findi("dyllin") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L19) Dyllin, Qeynos, Antonius, Highpass, Hold, yesterday, holding, guard, heard, sweet |
| event\_trade · - | — | [L25 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L25) spilling, secrets · gratitude |
| event\_trade · 27 | White Wine #13031 | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L28) \[need the mail for room two\] · Pandos, Pardon, Anyway, 2, Dark, Elf, Innkeeper, receiving, forever, getting, telling, usually · gratitude • Faction FelGuard #156 2 • QuestReward none · XP 5 · coin 0c 0s 0g 0p |
| event\_trade · 31 | Red Wine #13030 + Red Wine #13030 + Red Wine #13030 + Red Wine #13030 | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L32) \[Dyllin\] · Antonius, Bayle, Mister, Dyllin, Oooooh, relationship, committed, riddance, another, someone · directions, standing • Faction FelGuard #156 2 • QuestReward none · XP 240 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 40 | e.wp == 12 | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lady_Shae.lua#L41) Pandos, keep, room, soon • signal Pandos\_Flintside · 9057, 3, 3000 |

## Q01403

**Larn Brugal** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Larn_Brugal.lua)

NPC candidates 9113

**Inputs** · hail / war / clan deathfist / shipment

Source text matches [T01278](../../zones/freportw/t-freportw.md#t01278). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01404

**Linadian** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Linadian.lua)

NPC candidates 9011

**Inputs** · hail / Banded Orc Vests

Source text matches [T01279](../../zones/freportw/t-freportw.md#t01279). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01405

**Lorme Tredore** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Lorme_Tredore.lua)

NPC candidates 9078

Source text matches [T01280](../../zones/freportw/t-freportw.md#t01280). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01406

**Monia Oakstone** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Monia_Oakstone.lua)

NPC candidates 9097

**Inputs** · hail / prisoner / on.\* end

Source text matches [T01281](../../zones/freportw/t-freportw.md#t01281). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01407

**Nusk Treton** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Nusk_Treton.lua)

NPC candidates 9063

**Inputs** · hail / arcane scientist / locked journal / seek out Lenka / arcane scientist \| locked journal \| seek out Lenka

Source text matches [T01282](../../zones/freportw/t-freportw.md#t01282). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01408

**Opal Darkbriar** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Opal_Darkbriar.lua)

NPC candidates 9073

Source text matches [T01283](../../zones/freportw/t-freportw.md#t01283). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01409

**Palon Deskeb** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Palon_Deskeb.lua)

NPC candidates 9072

**Inputs** · hail / marr minnow / get the minnow

Source text matches [T01284](../../zones/freportw/t-freportw.md#t01284). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01410

**Pandos Flintside** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Pandos_Flintside.lua)

NPC candidates 9057

**Inputs** · hail / brownloe bakery

Source text matches [T01285](../../zones/freportw/t-freportw.md#t01285). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01433

**peasant woman** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/peasant_woman.lua)

NPC candidates 9122

**Inputs** · take / water

Source text matches [T01308](../../zones/freportw/t-freportw.md#t01308). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01411

**Pincia Brownloe** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Pincia_Brownloe.lua)

NPC candidates 9088

**Inputs** · hail

Source text matches [T01286](../../zones/freportw/t-freportw.md#t01286). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01412

**Ping Fuzzlecutter** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua)

NPC candidates 9133

**Inputs** · hail / coffin / components / special fire emerald / repair the toupee / what is the mane attraction / make the mane attraction / certain mermaid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "pick\_up", 2000 |
| event\_timer · 6 | e.timer == "pick\_up" | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua#L8) Lucky, Someone, Freeport, merchandise, littered |
| event\_say · 14 | e.message:findi("hail") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua#L15) Step, Ping, Fuzzlecutter, Norrath, Felwithe, Kaladim, Moggok, Oggok, alchemist, products, yourself, groomer, tangles · directions, question |
| event\_say · 16 | e.message:findi("coffin") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua#L17) \[components\] · You're, Ping, Fizzlecutter, Freeport, Valeron, components, craftsman, discussed, traipsing, details · question |
| event\_say · 18 | e.message:findi("components") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua#L19) \[special fire emerald\] · enchanted, platinum, sapphire, combine, diamond · request, trade • SummonCursorItem Empty Gem Bag #17512 |
| event\_say · 22 | e.message:findi("special fire emerald") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua#L23) Last, emeralds, jewelers, traveled, emerald, jeweler |
| event\_say · 24 | e.message:findi("repair the toupee") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua#L25) \[Mane Attraction / make the Mane Attraction\] · Mane, Attraction, Seeing, 100, 5, warranty, created, seasons, suppose, always |
| event\_say · 26 | e.message:findi("what is the mane attraction") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua#L27) Mane, Attraction, Gnome, Charismatic, Unfortunately, attention, catching, warranty, another, created |
| event\_say · 28 | e.message:findi("make the mane attraction") | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua#L29) \[certain mermaid\] · Hulking, Gorilla, original, tattered, certain, mermaid, require · request |
| event\_say · 30 | e.message:findi("certain mermaid") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua#L31) Mane, Attraction, Faydwer, encountered, particular, beautiful, mermaid, tresses |
| event\_trade · - | — | [L37 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua#L37) Mane, Attraction, tattered, certain, gorilla, mermaid, clumps · question |
| event\_trade · 39 | Full Gem Bag #6710 | [L40 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua#L40) Bout, promised, broadly, coffin, rifles, smiles • QuestReward Gem Encrusted Casket #17080 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 43 | A Clump of Gorilla Hair #12335 + A Clump of Gorilla Hair #12335 + A Lock of Hair #12338 + A Tattered Toupee #12337 | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ping_Fuzzlecutter.lua#L44) Mane, Attraction, Guaranteed, Err, 1000, charismatic, warranty, forever, genuine, helper • Faction Coalition of Tradefolk #229 5 • Faction Knights of Truth #281 5 • Faction Merchants of Qeynos #291 3 • Faction Coalition of Tradefolk Underground #336 5 • QuestReward Mane Attraction #12254 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01413

**Plagus Ladeson** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Plagus_Ladeson.lua)

NPC candidates 9112

**Inputs** · hail / Milea / Toala / in east karana / new warrior / seek deeds / crave battle / veteran / new warrior \| seek deeds \| crave battle \| veteran

Source text matches [T01288](../../zones/freportw/t-freportw.md#t01288). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01414

**Puab Closk** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Puab_Closk.lua)

NPC candidates 9086

**Inputs** · hail / treant fist / who.\* clawfist / where.\* clawfist / skilled monk.\* ashen house

Source text matches [T01289](../../zones/freportw/t-freportw.md#t01289). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01415

**Raenna Griff** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Raenna_Griff.lua)

NPC candidates 9118

**Inputs** · hail

Source text matches [T01290](../../zones/freportw/t-freportw.md#t01290). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01416

**Ran-un** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ran-un.lua)

NPC candidates 9027

Source text matches [T01291](../../zones/freportw/t-freportw.md#t01291). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01417

**Rebby Willend** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Rebby_Willend.lua)

NPC candidates 9115

**Inputs** · hail

Source text matches [T01292](../../zones/freportw/t-freportw.md#t01292). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01418

**Reyia Beslin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Reyia_Beslin.lua)

NPC candidates 9084

**Inputs** · hail / orange sash / red sash / marnek jaull / task / legend \| tell you the legend / kenox \| tell you about Kenox / toran / wand / sapphire of souls

Source text matches [T01293](../../zones/freportw/t-freportw.md#t01293). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01419

**Romiak Jusathorn** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Romiak_Jusathorn.lua)

NPC candidates 9069

Source text matches [T01294](../../zones/freportw/t-freportw.md#t01294). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01420

**Shana Liskia** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua)

NPC candidates 9068

**Inputs** · hail / magician \| enchanter \| wizard / special sewing kit / ready to begin / sleeve / bracer / cap / glove / sandal / trouser / robe / final assignment

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L4) \[Magician / Enchanter / Wizard\] · Shana, Liskia, Enchantress, Freeport, Beguiling, Magician, Enchanter, Wizard, delighted, knowledge, newcomers, specialty, wonderful · greeting, question · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("magician") or e.message:findi("enchanter") or e.message:findi("wizard") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L6) \[special sewing kit\] · Wonderful, willingness, enchanter, gathering, initiates, training |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("special sewing kit") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L8) \[ready to begin\] · Arcane, Scientists, Armor, Freeport, Enchanted, Sewing, Kit, components, collected, different, magically, materials |
| event\_say · 2>9 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("ready to begin") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L10) \[want / I want to craft a cap / Caps / Bracers / Sleeves / Sandals / Trousers / Gloves / Robes\] · Arcane, Scientists, Caps, Bracers, Sleeves, Sandals, Trousers, Gloves, Robes, collecting, components, component, difficult, mentioned · variable • SummonCursorItem Enchanted Sewing Kit #17260 |
| event\_say · 2>12 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sleeve") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L13) Sleeves, 2, Woven, Spider, Silks, Bone, Chips, 1, Legs, Cloth, Arcane, Scientists, necessary, addition • SummonCursorItem An Enchanted Sleeves Pattern #22586 |
| event\_say · 2>15 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("bracer") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L16) 1, Woven, Spider, Silk, Desert, Tarantula, Chitin, Armadillo, Tooth, Cloth, Arcane, Scientists, Bracer, channeling • SummonCursorItem An Enchanted Bracer Pattern #22584 |
| event\_say · 2>18 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("cap") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L19) 2, Woven, Spider, Silks, 1, Snake, Fang, Chunk, Meat, Cloth, Cap, Arcane, Scientists, attackers • SummonCursorItem An Enchanted Cap Pattern #22583 |
| event\_say · 2>21 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("glove") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L22) Gloves, Isola, While, 3, Woven, Spider, Silks, 1, Giant, Scarab, Brain, High, Quality, Cat • SummonCursorItem An Enchanted Gloves Pattern #22588 |
| event\_say · 2>24 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("sandal") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L25) Sandals, 3, Woven, Spider, Silks, 1, Coyote, Pelt, 2, Black, Bear, Paws, Urticating, Hairs • SummonCursorItem An Enchanted Sandals Pattern #22585 |
| event\_say · 2>27 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("trouser") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L28) 4, Woven, Spider, Silks, 1, Embalming, Dust, Rotting, Zombie, Skull, Armadillo, Tail, Arcane, Scientists • SummonCursorItem An Enchanted Trousers Pattern #22587 |
| event\_say · 2>30 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("robe") | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L31) \[final assignment\] · 5, Woven, Spider, Silks, 1, Snake, Bile, Cutthroat, Golden, Tooth, Shadow, Wolf, Tibia, Orc • SummonCursorItem An Enchanted Robe Pattern #22589 |
| event\_say · 2>33 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("final assignment") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L34) Recently, Fearing, Teridsan, 2, Lion, Teeth, confiscated, permission, anything, appeared, necklace · request, hunt, directions |
| event\_say · 36>37 | otherwise → e.message:findi("hail") | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L38) Shana, Liskia, Enchantress, Freeport, delighted, knowledge, wonderful, academy, studied · greeting · variable |
| event\_trade · 45 | eq.is\_the\_shadows\_of\_luclin\_enabled() and Lion Tooth #9917 + Lion Tooth #9917 + Shanas Necklace #9933 | [L46 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shana_Liskia.lua#L46) Reveree, presented, necklace, teaching, academy, sincere · request, directions, gratitude • Faction Arcane Scientists #220 25 • Faction Knights of Truth #281 6 • Faction Opal Darkbriar #296 -3 • Faction The Freeport Militia #330 -3 • QuestReward Dagger of the Academy #9938 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01421

**Shintl Lowbrew** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shintl_Lowbrew.lua)

NPC candidates 9056

**Inputs** · hail / hollish / opal

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shintl_Lowbrew.lua#L3) nothing, slaying, beasts, mighty, city · directions, greeting, question |
| event\_say · 4 | e.message:findi("hollish") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shintl_Lowbrew.lua#L5) Hollish, character, confusing, someone, heard, speak |
| event\_say · 6 | e.message:findi("opal") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shintl_Lowbrew.lua#L7) Opal, Freeport, Academy, Arcane, Science, friend, works |
| event\_waypoint\_arrive · 14 | e.wp == 7 | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Shintl_Lowbrew.lua#L15) number, mail, room · question • signal Swin\_Blackeye · 9103, 1 |

## Q01422

**Sir Lucan D-Lere** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Sir_Lucan_D-Lere.lua)

NPC candidates 9018

**Inputs** · hail / shrine of innoruuk

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Sir_Lucan_D-Lere.lua#L3) City, Hall, Unless, complaints, interested, business, personal, citizen · greeting |
| event\_say · 4 | e.message:findi("shrine of innoruuk") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Sir_Lucan_D-Lere.lua#L5) Pietro, Commonlands, Qeynos, Hall, Truth, Dismal, Rage, information, messenger, business, carrying, reported · request |
| event\_death\_complete · - | — | spawn2 #Sir\_Lucan\_D\`Lere · 9147, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_trade · 16 | A Note #18816 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Sir_Lucan_D-Lere.lua#L17) Antonius, Bayle, Knights, Truth, Freeport, Try, bloodstained, allegiance, alliance, messages, staining · request, hunt, directions, conflict • Faction The Freeport Militia #330 25 • Faction Coalition of Tradefolk Underground #336 3 • Faction Knights of Truth #281 -2 • Faction Priests of Marr #362 -2 • QuestReward none · XP 5000 · coin 0c math.random(10)s 0g 0p |
| event\_trade · 24 | Slashed Militia Tunic #13926 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Sir_Lucan_D-Lere.lua#L25) Alayle, Freeport, Militia, Unfortunately, Knights, Truth, North, importance, assisting, nothing, suggest, spend · directions, gratitude, question • Faction The Freeport Militia #330 25 • Faction Coalition of Tradefolk Underground #336 3 • Faction Knights of Truth #281 -2 • Faction Priests of Marr #362 -2 • QuestReward none · XP 7500 · coin 0c 0s math.random(10)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01423

**Swin Blackeye** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Swin_Blackeye.lua)

NPC candidates 9103

**Inputs** · hail / mail for room two

Source text matches [T01298](../../zones/freportw/t-freportw.md#t01298). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01424

**Tara Neklene** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Tara_Neklene.lua)

NPC candidates 9077

**Inputs** · hail / deathfist orcs / assist with the research / test the might of the orc oracles

Source text matches [T01299](../../zones/freportw/t-freportw.md#t01299). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01425

**Tarsa Yovar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Tarsa_Yovar.lua)

NPC candidates 9120

**Inputs** · hail

Source text matches [T01300](../../zones/freportw/t-freportw.md#t01300). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01426

**Thena Lonnes** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Thena_Lonnes.lua)

NPC candidates 9087

Source text matches [T01301](../../zones/freportw/t-freportw.md#t01301). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01427

**Toala Nehron** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Toala_Nehron.lua)

NPC candidates 9091

**Inputs** · hail / opal / cain darkmoore / have time / lenka stoutheart / have time \| lenka stoutheart

Source text matches [T01302](../../zones/freportw/t-freportw.md#t01302). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01428

**Toxdil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Toxdil.lua)

NPC candidates 9123

**Inputs** · hail / deadly liquid / gem of righteousness

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Toxdil.lua#L3) \[deadly liquid\] · Correct, Toxdil, Whatever, allegiance, militia, reasons, brings, deadly · directions, question |
| event\_say · 4 | e.message:findi("deadly liquid") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Toxdil.lua#L5) 20, Commonlands, called, deadly, liquid, pieces, rogues · directions, trade |
| event\_say · 6 | e.message:findi("gem of righteousness") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Toxdil.lua#L7) Imagine, Worthless, merchant, remember, crystal, looking, bother |
| event\_trade · - | — | [L13 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Toxdil.lua#L13) 20, require, create, coins, snake, venom · trade |
| event\_trade · 15 | A Sparkling Sapphire #12353 | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Toxdil.lua#L16) worthless, anywhere, believe, handing, sparkle · conflict • QuestReward A Tiny Key #12351 · XP 15000 · coin 0c 0s 0g 0p |
| event\_trade · 18 | A Snake Venom Sac #14017 + A Snake Venom Sac #14017 + gold 20 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Toxdil.lua#L19) apply, snake, venom • QuestReward Snake Venom #14016 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01429

**Ulia Yovar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Ulia_Yovar.lua)

NPC candidates 9119

**Inputs** · hail

Source text matches [T01304](../../zones/freportw/t-freportw.md#t01304). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01430

**Velan Torresk** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Velan_Torresk.lua)

NPC candidates 9065

**Inputs** · white training sash / yellow sash of order / hail / sash / orcs / reyia \| orange and red / purple \| blue \| klom / puab \| closk

Source text matches [T01305](../../zones/freportw/t-freportw.md#t01305). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01431

**Yovik Splegle** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/freportw/Yovik_Splegle.lua)

NPC candidates 9117

**Inputs** · hail

Source text matches [T01306](../../zones/freportw/t-freportw.md#t01306). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

