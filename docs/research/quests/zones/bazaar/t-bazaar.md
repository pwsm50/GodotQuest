# The Bazaar · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Aldo Amondson](#t00237) · [Faeroi](#t00238) · [Galic Amondson](#t00239) · [Gearo](#t00240) · [Gliblixl Rocktok](#t00241) · [Hiklo Amondson](#t00242) · [Jolum](#t00243) · [Sateal Deirosap](#t00244) · [Wendal Amondson](#t00245)

## T00237

**Aldo Amondson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Aldo_Amondson.lua)

NPC candidates 151205

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Aldo_Amondson.lua#L3) different, brothers, looking, you've, brown · request, greeting, trade · variable |
| event\_trade · 9 | Brown Rope Bridle #21815 | QuestReward Bag of Platinum Pieces #21820 |
| event\_trade · 12 | Brown Leather Bridle #21816 | QuestReward Heavy Bag of Platinum #21821 |
| event\_trade · 15 | Brown Silken Bridle #21817 | QuestReward Big Bag of Platinum #21822 |
| event\_trade · 18 | Brown Chain Bridle #21818 | QuestReward Huge Bag of Platinum #21823 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00238

**Faeroi** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Faeroi.lua)

NPC candidates 151202

**Inputs** · hail / piece

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Faeroi.lua#L3) myself, deals, today, it's, meet · variable |
| event\_say · 4 | e.message:findi("piece") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Faeroi.lua#L5) Hardam's, delivered, beetles, present, waiting, beetle · request |
| event\_trade · 11 | Hardams Box of Goods #4757 | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Faeroi.lua#L12) \[piece\] · Hardam, Fair, possible, certain, selling, goods, piece • Faction House of Stout #1512 5 • Faction Traders of the Haven #1508 1 • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Rhino Beetle Horn #5985 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Faeroi.lua#L18) Its, Hardams, finished, assist, return, booth, leave · request, standing · variable • Faction House of Stout #1512 5 • Faction Traders of the Haven #1508 1 • QuestReward Hardams Custom Helm #5986 · XP 550 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00239

**Galic Amondson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Galic_Amondson.lua)

NPC candidates 151207

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Galic_Amondson.lua#L3) different, brothers, looking, you've, color · request, greeting, trade · variable |
| event\_trade · 9 | White Rope Bridle #21805 | QuestReward Bag of Platinum Pieces #21820 |
| event\_trade · 12 | White Leather Bridle #21806 | QuestReward Heavy Bag of Platinum #21821 |
| event\_trade · 15 | White Silken Bridle #21807 | QuestReward Big Bag of Platinum #21822 |
| event\_trade · 18 | White Chain Bridle #21808 | QuestReward Huge Bag of Platinum #21823 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00240

**Gearo** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Gearo.lua)

NPC candidates 151201

**Inputs** · hail / take the gem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Gearo.lua#L3) Gearo, Gnome, friend · greeting, question |
| event\_say · 4 | e.message:findi("take the gem") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Gearo.lua#L5) gargantuan, barbarian, raise, hard, work · variable • SummonCursorItem Bag of Assorted Gems #4767 |
| event\_trade · 12 | Assorted Tailoring Supplies #4766 | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Gearo.lua#L13) \[take the gems\] · Steaon, delivering, supplies, suppose, trusted, picked · request, question • Faction Traders of the Haven #1508 25 • Faction House of Fordel #1510 2 • Faction House of Midst #1511 2 • Faction House of Stout #1512 2 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00241

**Gliblixl Rocktok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Gliblixl_Rocktok.lua)

NPC candidates 151204

**Inputs** · hail / assistance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Gliblixl_Rocktok.lua#L3) \[assistance\] · Norrath, assistance, restocking, available, difficult, imported · greeting, trade · variable |
| event\_say · 5 | e.message:findi("assistance") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Gliblixl_Rocktok.lua#L6) Hooray, Fill, Bricks, Norrath, assistance, unrefined, business, keeping, either · trade • SummonCursorItem Empty Ore Crate #17814 |
| event\_trade · 13 | Large Shipment of High Quality Ore #10953 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Gliblixl_Rocktok.lua#L14) momentarily, business, services, payment, prepare · gratitude · variable • Faction Traders of the Haven #1508 4 • Faction House of Fordel #1510 1 • Faction House of Midst #1511 1 • Faction House of Stout #1512 1 • QuestReward none · XP 5000 · coin 0c 0s 0g 44p • depop\_with\_timer |
| event\_trade · 21 | Small Shipment of High Quality Ore #10952 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Gliblixl_Rocktok.lua#L22) momentarily, business, services, payment, prepare · gratitude · variable • Faction Traders of the Haven #1508 4 • Faction House of Fordel #1510 1 • Faction House of Midst #1511 1 • Faction House of Stout #1512 1 • QuestReward none · XP 5000 · coin 0c 0s 0g 14p • depop\_with\_timer |

## T00242

**Hiklo Amondson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Hiklo_Amondson.lua)

NPC candidates 151208

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Hiklo_Amondson.lua#L3) different, brothers, looking, you've, color · request, greeting, trade · variable |
| event\_trade · 9 | Tan Rope Bridle #21800 | QuestReward Bag of Platinum Pieces #21820 |
| event\_trade · 12 | Tan Leather Bridle #21801 | QuestReward Heavy Bag of Platinum #21821 |
| event\_trade · 15 | Tan Silken Bridle #21802 | QuestReward Big Bag of Platinum #21822 |
| event\_trade · 18 | Tan Chain Bridle #21803 | QuestReward Huge Bag of Platinum #21823 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00243

**Jolum** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Jolum.lua)

NPC candidates 151252

**Inputs** · hail / upgrade / bag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Jolum.lua#L3) \[upgrade / Grandmaster's Medicine Bag\] · Nice, Grandmaster, Trade, Still, Grandmaster's, Medicine, Bag, interested, selection, spankin', upgrade, create · greeting, question |
| event\_say · 4 | e.message:findi("upgrade") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Jolum.lua#L5) \[Grandmaster Baker's Spoon / Grandmaster Brewer's Corker / Grandmaster Fletcher's Knife / Grandmaster Jeweler's Eyeglass / Grandmaster Potter's Sculpter / Grandmaster Smith's Hammer / Grandmaster Tailor's Needle / Grandmaster Tinker's Spanner / bag\] · Grandmaster, Trade, Baker's, Spoon, Brewer's, Corker, Fletcher's, Knife, Jeweler's, Eyeglass, Potter's, Sculpter, Smith's, Hammer · question |
| event\_say · 6 | e.message:findi("bag") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Jolum.lua#L7) Its, permanent, temporary, summoned, afraid, sturdy · request |
| event\_trade · 13 | Grandmaster's Satchel #17900 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Jolum.lua#L14) Here's, permanent • QuestReward Grandmaster's Carry-All #17138 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00244

**Sateal Deirosap** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Sateal_Deirosap.lua)

NPC candidates 151200

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Sateal_Deirosap.lua#L3) Nice, Bazaar, smithing, supplies, assist, happy, made · variable |
| event\_trade · 9 | Tattered Newsletter #26055 | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Sateal_Deirosap.lua#L10) Trade, Commissioner, Henry, meaning, waiting, report, return, thanks · request, gratitude • QuestReward Sateals Economy Report #26056 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00245

**Wendal Amondson** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Wendal_Amondson.lua)

NPC candidates 151206

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/bazaar/Wendal_Amondson.lua#L3) different, brothers, looking, you've, black · request, greeting, trade · variable |
| event\_trade · 9 | Black Rope Bridle #21810 | QuestReward Bag of Platinum Pieces #21820 |
| event\_trade · 12 | Black Leather Bridle #21811 | QuestReward Heavy Bag of Platinum #21821 |
| event\_trade · 15 | Black Silken Bridle #21812 | QuestReward Big Bag of Platinum #21822 |
| event\_trade · 18 | Black Chain Bridle #21813 | QuestReward Huge Bag of Platinum #21823 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

