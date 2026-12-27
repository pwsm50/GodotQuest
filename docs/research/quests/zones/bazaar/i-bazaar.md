# The Bazaar · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Aediles Thrall](#i00492) · [Aldo Amondson](#i00493) · [Aspen](#i00494) · [Caerlyna](#i00495) · [Eryke Stremstin](#i00496) · [Faeroi](#i00497) · [Galic Amondson](#i00498) · [Gearo](#i00499) · [Gliblixl Rocktok](#i00491) · [Gliblixl Rocktok](#i00500) · [Hiklo Amondson](#i00501) · [Jolum](#i00502) · [Sateal Deirosap](#i00503) · [Stable Hand Brack](#i00504) · [Stable Hand Kaye](#i00505) · [Wendal Amondson](#i00506)

## I00492

**Aediles Thrall** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Aediles_Thrall.lua)

Empty file. No dialogue inferred.

## I00493

**Aldo Amondson** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Aldo_Amondson.lua)

NPC candidates 151205, 151005

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Aldo_Amondson.lua#L4) different, brothers, looking, you've, brown · request, greeting, trade · variable |
| event\_trade · 10 | Brown Rope Bridle #21815 | SummonItem ? #21820 |
| event\_trade · 13 | Brown Leather Bridle #21816 | SummonItem ? #21821 |
| event\_trade · 16 | Brown Silken Bridle #21817 | SummonItem ? #21822 |
| event\_trade · 19 | Brown Chain Bridle #21818 | SummonItem ? #21823 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00494

**Aspen** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Aspen.lua)

Empty file. No dialogue inferred.

## I00495

**Caerlyna** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Caerlyna.lua)

Empty file. No dialogue inferred.

## I00496

**Eryke Stremstin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Eryke_Stremstin.lua)

NPC candidates 151053

**Inputs** · hail / price \| monk\_epic \| 6 / polished \| monk\_epic \| 6

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Eryke_Stremstin.lua#L5) accommodations', charming, nothing, moving, offer · greeting · variable |
| event\_say · 6 | qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "6" and e.message:findi("price") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Eryke_Stremstin.lua#L7) 1000, information, platinum, willing, amount, meager · trade |
| event\_say · 8 | qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "6" and e.message:findi("polished") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Eryke_Stremstin.lua#L9) Divine, Crystalline, Glaze, everything, polished, haven't, success, polish · question |
| event\_trade · 17 | Letter to Stremstin #48128 | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Eryke_Stremstin.lua#L18) \[price\] · What's, Vortix, materials, anything, required, yourself, garment · trade, question · variable • [L18 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Eryke_Stremstin.lua#L18) price · trade • set\_global "monk\_epic", "6", 5, "F" |
| event\_trade · 20 | qglobals\["monk\_epic"\] ~= nil and qglobals\["monk\_epic"\] \>= "6" and platinum 1000 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Eryke_Stremstin.lua#L21) \[polished\] · Celestial, Thread, Belt, Pattern, polished, symbols, handed, sewing, three · variable • [L21 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Eryke_Stremstin.lua#L21) polished • SummonItem Celestial Thread #48123 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00497

**Faeroi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Faeroi.lua)

NPC candidates 151202, 151003

**Inputs** · hail / piece

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Faeroi.lua#L4) myself, deals, today, it's, meet · variable |
| event\_say · 5 | e.message:findi("piece") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Faeroi.lua#L6) Hardam's, delivered, beetles, present, waiting, beetle · request |
| event\_trade · 12 | Hardams Box of Goods #4757 | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Faeroi.lua#L13) \[piece\] · Hardam, Fair, possible, certain, selling, goods, piece • Faction House of Stout #1512 1 • Faction Traders of the Haven #1508 1 • AddEXP 50 |
| event\_trade · 19 | Rhino Beetle Horn #5985 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Faeroi.lua#L20) Its, Hardams, finished, assist, return, booth, leave · request, standing · variable • SummonItem Hardams Custom Helm #5986 • Faction House of Stout #1512 1 • Faction Traders of the Haven #1508 1 • AddEXP 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00498

**Galic Amondson** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Galic_Amondson.lua)

NPC candidates 151007, 151207

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Galic_Amondson.lua#L4) different, brothers, looking, you've, color · request, greeting, trade · variable |
| event\_trade · 10 | White Rope Bridle #21805 | SummonItem ? #21820 |
| event\_trade · 13 | White Leather Bridle #21806 | SummonItem ? #21821 |
| event\_trade · 16 | White Silken Bridle #21807 | SummonItem ? #21822 |
| event\_trade · 19 | White Chain Bridle #21808 | SummonItem ? #21823 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00499

**Gearo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Gearo.lua)

NPC candidates 151002, 151201

**Inputs** · hail / take the gem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Gearo.lua#L6) Gearo, Gnome, friend · greeting, question |
| event\_say · 7>8 | qglobals\["DeliveredToGearo"\] == "1" → e.message:findi("take the gem") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Gearo.lua#L9) gargantuan, barbarian, raise, hard, work · variable • SummonItem Bag of Assorted Gems #4767 • delete\_global "DeliveredToGearo" |
| event\_trade · 19 | Assorted Tailoring Supplies #4766 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Gearo.lua#L20) \[take the gems\] · Steaon, delivering, supplies, suppose, trusted, picked · request, question • Faction Traders of the Haven #1508 100 • Faction House of Fordel #1510 5 • Faction House of Midst #1511 15 • Faction House of Stout #1512 15 • AddEXP 1000 • set\_global "DeliveredToGearo", "1", 0, "D30" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00491

**Gliblixl Rocktok** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/%2523Gliblixl_Rocktok.lua)

NPC candidates 151000

**Inputs** · hail / assistance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/%2523Gliblixl_Rocktok.lua#L4) \[assistance\] · Norrath, assistance, restocking, available, difficult, imported · greeting, trade · variable |
| event\_say · 5 | e.message:findi("assistance") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/%2523Gliblixl_Rocktok.lua#L6) Hooray, Fill, Bricks, Norrath, assistance, unrefined, business, keeping, either · trade • SummonItem Empty Ore Crate #17814 |
| event\_trade · 14 | Large Shipment of High Quality Ore #10953 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/%2523Gliblixl_Rocktok.lua#L15) momentarily, business, services, payment, prepare · gratitude · variable • Faction House of Fordel #1510 10 • Faction House of Midst #1511 10 • Faction House of Stout #1512 10 • Faction Traders of the Haven #1508 10 • AddEXP 250 • GiveCash 0, 0, 0, 44 • spawn2 Gliblixl\_Rocktok · 151057, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · 26 | Small Shipment of High Quality Ore #10952 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/%2523Gliblixl_Rocktok.lua#L27) momentarily, business, services, payment, prepare · gratitude · variable • Faction House of Fordel #1510 10 • Faction House of Midst #1511 10 • Faction House of Stout #1512 10 • Faction Traders of the Haven #1508 10 • AddEXP 250 • GiveCash 0, 0, 0, 14 • spawn2 Gliblixl\_Rocktok · 151057, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00500

**Gliblixl Rocktok** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Gliblixl_Rocktok.lua)

NPC candidates 151204

**Inputs** · hail / assistance

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "warning", 21480000 |
| event\_spawn · - | — | set\_timer "despawn", 21600000 |
| event\_timer · 8 | e.timer == "warning" | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Gliblixl_Rocktok.lua#L9) Running, soon • stop\_timer "warning" |
| event\_timer · 12 | e.timer == "despawn" | depop\_with\_timer • stop\_timer "despawn" |
| event\_say · 20 | e.message:findi("hail") | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Gliblixl_Rocktok.lua#L21) \[assistance\] · Norrath, assistance, restocking, available, difficult, imported · greeting, trade · variable |
| event\_say · 23 | e.message:findi("assistance") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Gliblixl_Rocktok.lua#L24) Hooray, Fill, Bricks, Norrath, assistance, unrefined, business, keeping, either · trade • SummonItem Empty Ore Crate #17814 |
| event\_trade · 31 | Large Shipment of High Quality Ore #10953 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Gliblixl_Rocktok.lua#L32) momentarily, business, services, payment, prepare · gratitude · variable • AddEXP 250 • Faction House of Fordel #1510 10 • Faction House of Midst #1511 10 • Faction House of Stout #1512 10 • Faction Traders of the Haven #1508 10 • GiveCash 0, 0, 0, 44 • spawn2 Gliblixl\_Rocktok · 151057, 0, 0, x, y, z, h • depop\_with\_timer |
| event\_trade · 45 | Small Shipment of High Quality Ore #10952 | [L46 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Gliblixl_Rocktok.lua#L46) momentarily, business, services, payment, prepare · gratitude · variable • AddEXP 250 • Faction House of Fordel #1510 10 • Faction House of Midst #1511 10 • Faction House of Stout #1512 10 • Faction Traders of the Haven #1508 10 • GiveCash 0, 0, 0, 14 • spawn2 Gliblixl\_Rocktok · 151057, 0, 0, x, y, z, h • depop\_with\_timer |

## I00501

**Hiklo Amondson** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Hiklo_Amondson.lua)

NPC candidates 151208, 151008

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Hiklo_Amondson.lua#L4) different, brothers, looking, you've, color · request, greeting, trade · variable |
| event\_trade · 10 | Tan Rope Bridle #21800 | SummonItem ? #21820 |
| event\_trade · 13 | Tan Leather Bridle #21801 | SummonItem ? #21821 |
| event\_trade · 16 | Tan Silken Bridle #21802 | SummonItem ? #21822 |
| event\_trade · 19 | Tan Chain Bridle #21803 | SummonItem ? #21823 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00502

**Jolum** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Jolum.lua)

NPC candidates 151252, 151054

**Inputs** · hail / upgrade / bag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Jolum.lua#L4) \[upgrade / Grandmaster's Medicine Bag\] · Nice, Grandmaster, Trade, Still, Grandmaster's, Medicine, Bag, interested, selection, spankin', upgrade, create · greeting, question |
| event\_say · 6 | e.message:findi("upgrade") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Jolum.lua#L7) \[Grandmaster Baker's Spoon / Grandmaster Brewer's Corker / Grandmaster Fletcher's Knife / Grandmaster Jeweler's Eyeglass / Grandmaster Potter's Sculpter / Grandmaster Smith's Hammer / Grandmaster Tailor's Needle / Grandmaster Tinker's Spanner / bag\] · Grandmaster, Trade, Baker's, Spoon, Brewer's, Corker, Fletcher's, Knife, Jeweler's, Eyeglass, Potter's, Sculpter, Smith's, Hammer · question |
| event\_say · 9 | e.message:findi("bag") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Jolum.lua#L10) Its, permanent, temporary, summoned, afraid, sturdy · request |
| event\_trade · 16 | Grandmaster's Satchel #17900 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Jolum.lua#L17) Here's, permanent • SummonItem Grandmaster's Carry-All #17138 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00503

**Sateal Deirosap** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Sateal_Deirosap.lua)

NPC candidates 151200, 151001

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Sateal_Deirosap.lua#L4) understand, traveler, someone, though, goods · greeting, trade |
| event\_trade · 11 | Tattered Newsletter #26055 | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Sateal_Deirosap.lua#L12) Trade, Commissioner, Henry, meaning, waiting, report, return, thanks · request, gratitude • [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Sateal_Deirosap.lua#L13) Sales, Report, gives • SummonItem Sateals Economy Report #26056 • Faction Traders of the Haven #1508 5 • Faction House of Fordel #1510 5 • Faction House of Midst #1511 5 • Faction House of Stout #1512 5 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00504

**Stable Hand Brack** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Stable_Hand_Brack.lua)

NPC candidates 151043, 151243

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00505

**Stable Hand Kaye** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Stable_Hand_Kaye.lua)

NPC candidates 151042, 151242

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00506

**Wendal Amondson** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Wendal_Amondson.lua)

NPC candidates 151006, 151206

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/bazaar/Wendal_Amondson.lua#L4) different, brothers, looking, you've, black · request, greeting, trade · variable |
| event\_trade · 10 | Black Rope Bridle #21810 | SummonItem ? #21820 |
| event\_trade · 13 | Black Leather Bridle #21811 | SummonItem ? #21821 |
| event\_trade · 16 | Black Silken Bridle #21812 | SummonItem ? #21822 |
| event\_trade · 19 | Black Chain Bridle #21813 | SummonItem ? #21823 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

